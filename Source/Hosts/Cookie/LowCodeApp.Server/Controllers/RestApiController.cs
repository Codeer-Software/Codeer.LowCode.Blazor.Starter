using Codeer.LowCode.Blazor.Extras.Server.AuditLog;
using Codeer.LowCode.Blazor.Extras.Server.Auth.OAuth;
using Codeer.LowCode.Blazor.Extras.Server.RestApi;
using LowCodeApp.Server.Extras;
using LowCodeApp.Server.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LowCodeApp.Server.Controllers
{
    //REST の API の受け口 (結線は Extras/RestApi.cs)。アクセストークンだけで認証し、Cookie では入れない。
    //アクションを足すときは ReadPolicy / WritePolicy のどちらかを必ず付ける。本文は RestApiService が読むので [FromBody] で受けない
    [EnableRateLimiting(RestApi.RateLimitPolicy)]
    [ApiController]
    [Route("api/v1")]
    public class RestApiController : ControllerBase, IAsyncDisposable
    {
        readonly RestApiService _api;
        readonly DataService _dataService;

        public RestApiController(RestApiService api, DataService dataService)
        {
            _api = api;
            _dataService = dataService;
        }

        public async ValueTask DisposeAsync()
            => await _dataService.DisposeAsync();

        [HttpGet("me"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> MeAsync() => _api.GetMeAsync(HttpContext);

        [HttpGet("modules"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> ModulesAsync() => _api.GetModulesAsync(HttpContext);

        [HttpGet("modules/{module}"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> ModuleAsync(string module) => _api.GetModuleAsync(HttpContext, module);

        [HttpGet("openapi.json"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> OpenApiAsync() => _api.GetOpenApiAsync(HttpContext);

        [HttpGet("records/{module}"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> ListAsync(string module) => _api.GetRecordsAsync(HttpContext, module);

        [HttpPost("records/{module}/query"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> QueryAsync(string module) => _api.QueryRecordsAsync(HttpContext, module);

        [HttpPost("records/{module}/aggregate"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> AggregateAsync(string module) => _api.AggregateAsync(HttpContext, module);

        [HttpGet("records/{module}/{id}"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.DataRead)]
        public Task<IActionResult> GetAsync(string module, string id) => _api.GetRecordAsync(HttpContext, module, id);

        [HttpGet("records/{module}/{id}/files/{field}"), Authorize(Policy = OAuthServer.ReadPolicy), Audit(AuditCategory.Export)]
        public Task<IActionResult> DownloadFileAsync(string module, string id, string field) => _api.DownloadFileAsync(HttpContext, module, id, field);

        [HttpPost("records/{module}"), Authorize(Policy = OAuthServer.WritePolicy), Audit(AuditCategory.DataWrite)]
        public Task<IActionResult> CreateAsync(string module) => _api.CreateRecordAsync(HttpContext, module);

        [HttpPatch("records/{module}/{id}"), Authorize(Policy = OAuthServer.WritePolicy), Audit(AuditCategory.DataWrite)]
        public Task<IActionResult> UpdateAsync(string module, string id) => _api.UpdateRecordAsync(HttpContext, module, id);

        [HttpPut("records/{module}/by/{field}/{value}"), Authorize(Policy = OAuthServer.WritePolicy), Audit(AuditCategory.DataWrite)]
        public Task<IActionResult> UpsertAsync(string module, string field, string value) => _api.UpsertRecordAsync(HttpContext, module, field, value);

        [HttpDelete("records/{module}/{id}"), Authorize(Policy = OAuthServer.WritePolicy), Audit(AuditCategory.DataWrite)]
        public Task<IActionResult> DeleteAsync(string module, string id) => _api.DeleteRecordAsync(HttpContext, module, id);

        [HttpPost("batch"), Authorize(Policy = OAuthServer.WritePolicy), Audit(AuditCategory.DataWrite)]
        public Task<IActionResult> BatchAsync() => _api.BatchAsync(HttpContext);

        [HttpPost("records/{module}/files/{field}"), Authorize(Policy = OAuthServer.WritePolicy), Audit(AuditCategory.DataWrite)]
        public Task<IActionResult> UploadFileAsync(string module, string field) => _api.UploadFileAsync(HttpContext, module, field);
    }
}
