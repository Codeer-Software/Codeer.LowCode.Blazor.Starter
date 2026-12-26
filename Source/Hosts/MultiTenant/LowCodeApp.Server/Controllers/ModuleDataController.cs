using LowCodeApp.Server.Extras;
using Codeer.LowCode.Blazor.DataIO;
using Codeer.LowCode.Blazor.Repository.Data;
using Codeer.LowCode.Blazor.Repository.Match;
using Codeer.LowCode.Blazor.RequestInterfaces;
using Codeer.LowCode.Blazor.Utils;
using MessagePack;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using LowCodeApp.Client.Shared.Services;
using LowCodeApp.Server.Infrastructure;
using Codeer.LowCode.Blazor.Extras.Server.BulkFile;
using Codeer.LowCode.Blazor.Extras.Server.FileManagement;
using Codeer.LowCode.Blazor.Extras.Server.Web;

namespace LowCodeApp.Server.Controllers
{
    [Authorize, AutoValidateAntiforgeryToken]
    [ApiController]
    [Route("api/module_data")]
    public class ModuleDataController : ControllerBase, IAsyncDisposable
    {
        readonly DataService _dataService;

        public ModuleDataController(DataService dataService)
            => _dataService = dataService;

        public async ValueTask DisposeAsync()
            => await _dataService.DisposeAsync();

        [HttpGet("config")]
        public SystemConfigForFront GetSystemConfig()
            => SystemConfig.Instance.ForFront();

        [HttpGet("design")]
        public async Task<IActionResult> GetDesignData()
        {
            await _dataService.InitializeAsync();
            await LicenseService.UpdateAsync(Request, _dataService.UserInfo);
            await _dataService.ModuleDataIO.AuthorizationChecker.CheckAppAccessAsync();
            return this.FileWithETag(DesignerService.GetDesignDataForFront(_dataService.TenantKey, await _dataService.ModuleDataIO.AuthorizationChecker.GetCurrentUserAsync()), "application/octet-stream");
        }

        [HttpPost("list")]
        public async Task<IActionResult> GetListAsync(List<GetListRequest> request)
        {
            await _dataService.InitializeAsync();
            var ret = new List<Paging<ModuleData>>();
            foreach (var e in request)
            {
                ret.Add(await _dataService.ModuleDataIO.GetListAsync(e.Condition, e.PageIndex));
            }
            return File(new MemoryStream(MessagePackSerializer.Typeless.Serialize(ret)), "application/octet-stream");
        }

        [HttpPost]
        public async Task<List<ModuleSubmitResult>> SubmitAsync(List<ModuleSubmitData> data)
        {
            await _dataService.InitializeAsync();
            return (await _dataService.ModuleDataIO.SubmitWithTransactionAsync(data)).ToClientMessage(HttpContext);
        }

        [HttpPost("aggregate")]
        public async Task<IActionResult> AggregateAsync(List<AggregateCondition> conditions)
        {
            await _dataService.InitializeAsync();
            var results = await _dataService.ModuleDataIO.AggregateAsync(conditions);
            return File(new MemoryStream(MessagePackSerializer.Typeless.Serialize(results)), "application/octet-stream");
        }

        [HttpPost("list_file")]
        public async Task<IActionResult> GetListFileAsync(SearchCondition? condition)
        {
            await _dataService.InitializeAsync();
            return Ok(await BulkFileTransfer.GetListFileAsync(DesignerService.GetDesignData(_dataService.TenantKey), _dataService.ModuleDataIO, condition!));
        }

        [HttpPost("submit_by_file")]
        public async Task<List<ModuleSubmitResult>> SubmitByFileAsync(string? moduleName)
        {
            await _dataService.InitializeAsync();
            return (await BulkFileTransfer.SubmitByFileAsync(DesignerService.GetDesignData(_dataService.TenantKey), _dataService.ModuleDataIO, moduleName, Request)).ToClientMessage(HttpContext);
        }

        //スクリプトの一括ファイル出力 (BulkFileTransferService.Download) 用
        [HttpPost("list_file_by_data")]
        public async Task<IActionResult> GetListFileByDataAsync(string? moduleName)
        {
            await _dataService.InitializeAsync();
            return Ok(await BulkFileTransfer.GetListFileByDataAsync(DesignerService.GetDesignData(_dataService.TenantKey), _dataService.ModuleDataIO, moduleName, Request.Body));
        }

        //スクリプトの一括保存 (BulkFileTransferService.Submit) 用
        [HttpPost("bulk_submit")]
        public async Task<List<ModuleSubmitResult>> BulkSubmitAsync(string? moduleName)
        {
            await _dataService.InitializeAsync();
            return (await BulkFileTransfer.SubmitByDataAsync(_dataService.ModuleDataIO, moduleName, Request.Body)).ToClientMessage(HttpContext);
        }

        //スクリプトの一括ファイル取込 (BulkFileReader) 用。DB には書き込まない
        [HttpPost("parse_file")]
        public async Task<IActionResult> ParseFileAsync(string? moduleName)
        {
            await _dataService.InitializeAsync();
            return Content(Codeer.LowCode.Blazor.Json.JsonConverterEx.SerializeObject(
                await BulkFileTransfer.ParseFileAsync(DesignerService.GetDesignData(_dataService.TenantKey), _dataService.ModuleDataIO, moduleName, Request.Body)),
                "application/json");
        }

        //リソースのフォルダの中のファイルの一覧 (AppMetadataField の「一緒に入れるフォルダ」が使う)
        [HttpGet("resource_paths")]
        public async Task<IReadOnlyList<string>> GetResourcePathsAsync(string? folder)
        {
            await _dataService.InitializeAsync();
            return DesignerService.GetResourcePaths(_dataService.TenantKey, folder ?? string.Empty);
        }

        [HttpGet("resource")]
        public async Task<IActionResult> GetResourceAsync(string? resource)
        {
            await _dataService.InitializeAsync();
            var mem = DesignerService.GetResource(_dataService.TenantKey, resource ?? string.Empty);
            return mem == null ? Ok() : this.FileWithETag(mem.ToArray(), "application/octet-stream");
        }

        //FileField の動画再生 (<video>) もここを読む (Range 要求に対応)
        [HttpGet("download")]
        public async Task<IActionResult> DownloadFileAsync(string? moduleName, string? id, string? fieldName)
        {
            await _dataService.InitializeAsync();
            var location = await _dataService.ModuleDataIO.FileFieldDataIO.GetFileLocation(moduleName!, id!, fieldName!);
            await _dataService.DbAccess.ClearAsync();
            return this.FileWithETag(await StorageAccess.OpenReadAsync(FileStorageTable.Storages, location), location);
        }

        //未保存の添付 (今アップロードした一時ファイル・レコードのコピーの複製) の保存前のプレビュー・ダウンロード
        [HttpGet("download_temporary")]
        public async Task<IActionResult> DownloadTemporaryFileAsync(string? moduleName, string? fieldName, Guid guid, string? fileName)
        {
            await _dataService.InitializeAsync();
            var location = await _dataService.ModuleDataIO.FileFieldDataIO.GetTemporaryFileLocation(moduleName ?? string.Empty, fieldName ?? string.Empty, guid, fileName);
            await _dataService.DbAccess.ClearAsync();
            return this.FileWithETag(await StorageAccess.OpenReadAsync(FileStorageTable.Storages, location), location);
        }

        [HttpPost("upload")]
        public async Task<Codeer.LowCode.Blazor.DataIO.FileInfo> UploadFileAsync(string? moduleName, string? fieldName, string? fileName)
        {
            await _dataService.InitializeAsync();
            var info = await _dataService.ModuleDataIO.FileFieldDataIO.GetFileSaveInfoAsync(moduleName ?? string.Empty, fieldName ?? string.Empty);
            //本文の上限はフィールドの設定 (MaxAllowedSize、無ければ既定) で決まる。本文を読む前に入れる
            var bodySize = HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>();
            if (bodySize != null && !bodySize.IsReadOnly) bodySize.MaxRequestBodySize = info.MaxAllowedSize;
            return await _dataService.TemporaryFileManager.AddFileAsync(info, fileName, Request.Body);
        }

        //レコードのコピー (CopyModule) の添付: 元の行の添付をダウンロードと同じ権限で読み、実体を複製した新しい一時ファイルにする
        [HttpPost("copy_file")]
        public async Task<Codeer.LowCode.Blazor.DataIO.FileInfo> CopyFileAsync(string? moduleName, string? fieldName, string? id)
        {
            await _dataService.InitializeAsync();
            return await _dataService.ModuleDataIO.FileFieldDataIO.CopyFileAsync(moduleName ?? string.Empty, id ?? string.Empty, fieldName ?? string.Empty);
        }
    }
}
