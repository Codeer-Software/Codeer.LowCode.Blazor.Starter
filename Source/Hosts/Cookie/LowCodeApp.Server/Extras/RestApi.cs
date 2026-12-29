using Codeer.LowCode.Blazor.DbAccess;
using Codeer.LowCode.Blazor.Extras.Server.Auth;
using Codeer.LowCode.Blazor.Extras.Server.Auth.OAuth;
using Codeer.LowCode.Blazor.Extras.Server.RestApi;
using LowCodeApp.Client.Shared.Services;
using LowCodeApp.Server.Infrastructure;
using System.Threading.RateLimiting;

namespace LowCodeApp.Server.Extras
{
    /// <summary>
    /// REST の API (appsettings の RestApi:Enabled で有効化)。ほかのシステムが、アクセストークンのユーザーの権限でレコードを読み書きする。
    /// 口 (ルート・読む口と書く口のスコープ・監査の分類) は Extras.Server の MapRestApi が開く。認証は ApiAuthorization。
    /// </summary>
    public static class RestApi
    {
        public const string Path = "/api/v1";
        const string RateLimitPolicy = "RestApi";

        public static void UseRestApi(this WebApplicationBuilder builder)
        {
            var settings = SystemConfig.Instance.RestApi;
            if (!settings.Enabled) return;

            settings.Options.IsUniqueViolation = DbErrors.IsUniqueViolation;
            settings.Options.ApplicationName ??= builder.Environment.ApplicationName;
            settings.Options.ShowServerErrorDetail = builder.Environment.IsDevelopment();
            //同時に処理する数の上限 (つないだプログラムとユーザーの組ごと)。超えた要求は 429
            builder.Services.AddRateLimiter(options =>
            {
                options.AddPolicy(RateLimitPolicy, http => RateLimitPartition.GetConcurrencyLimiter(
                    (OAuthServer.GetClient(http.User), LoginPrincipal.GetUserId(http.User)),
                    _ => new ConcurrencyLimiterOptions { PermitLimit = settings.MaxConcurrentRequests }));
                options.OnRejected = async (context, _) =>
                {
                    context.HttpContext.Response.Headers.RetryAfter = "1";
                    await Results.Problem(statusCode: StatusCodes.Status429TooManyRequests, extensions: new Dictionary<string, object?> { ["code"] = "too_many_requests" })
                        .ExecuteAsync(context.HttpContext);
                };
            });
        }

        //ルーティングの前に呼ぶ (無効のときは画面 (index.html) ではなく 404 を返す)
        public static void UseRestApi(this WebApplication app)
        {
            if (!SystemConfig.Instance.RestApi.Enabled) app.Map(Path, api => api.Run(NotFoundAsync));
        }

        //認証・認可の後に呼ぶ (上限をユーザーごとに数える)
        public static void MapRestApi(this WebApplication app)
        {
            var settings = SystemConfig.Instance.RestApi;
            if (!settings.Enabled) return;
            app.UseRateLimiter();
            //レコードはアクセストークンのユーザーの権限で読み書きする
            app.MapRestApi(Path, http =>
            {
                var dataService = http.RequestServices.GetRequiredService<DataService>();
                return new RestApiService(dataService.ModuleDataIO, dataService.TemporaryFileManager, dataService.Design.DesignData, settings.Options,
                    http.RequestServices.GetRequiredService<ILogger<RestApiService>>(), new PageLinkUrlResolver());
            }).RequireRateLimiting(RateLimitPolicy);
        }

        static Task NotFoundAsync(HttpContext http)
            => Results.Problem(statusCode: StatusCodes.Status404NotFound, extensions: new Dictionary<string, object?> { ["code"] = "not_found" }).ExecuteAsync(http);
    }
}
