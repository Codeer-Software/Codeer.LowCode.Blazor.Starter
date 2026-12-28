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
    /// 口は Controllers/RestApiController、認証は ApiAuthorization。
    /// </summary>
    public static class RestApi
    {
        //Controllers/RestApiController のルートと同じにする
        public const string Path = "/api/v1";
        public const string RateLimitPolicy = "RestApi";

        public static void UseRestApi(this WebApplicationBuilder builder)
        {
            var settings = SystemConfig.Instance.RestApi;
            if (!settings.Enabled) return;

            settings.Options.IsUniqueViolation = DbErrors.IsUniqueViolation;
            settings.Options.ApplicationName ??= builder.Environment.ApplicationName;
            settings.Options.ShowServerErrorDetail = builder.Environment.IsDevelopment();
            builder.Services.AddScoped(services =>
            {
                var dataService = services.GetRequiredService<DataService>();
                return new RestApiService(dataService.ModuleDataIO, dataService.TemporaryFileManager, dataService.Design.DesignData, settings.Options,
                    services.GetRequiredService<ILogger<RestApiService>>(), new PageLinkUrlResolver());
            });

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

        //ルーティングの前に呼ぶ (無効のときは Controller に届く前に 404 を返す)
        public static void UseRestApi(this WebApplication app)
        {
            if (!SystemConfig.Instance.RestApi.Enabled) app.Map(Path, api => api.Run(NotFoundAsync));
        }

        //認証・認可の後に呼ぶ (上限をユーザーごとに数える)
        public static void MapRestApi(this WebApplication app)
        {
            if (!SystemConfig.Instance.RestApi.Enabled) return;
            app.UseRateLimiter();
            //無い口には画面 (index.html) ではなく 404 を返す
            app.MapFallback(Path + "/{**path}", NotFoundAsync);
        }

        static Task NotFoundAsync(HttpContext http)
            => Results.Problem(statusCode: StatusCodes.Status404NotFound, extensions: new Dictionary<string, object?> { ["code"] = "not_found" }).ExecuteAsync(http);
    }
}
