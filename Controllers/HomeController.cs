using MakerChecker.Models.ModelEntities;
using MakerChecker.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MakerChecker.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFileService fileService;

        public HomeController(IFileService fileService)
        {
            this.fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? role)
        {
            ViewBag.SelectedRole = role; // Keeps Checker tab active after actions if needed
            var files = await fileService.GetAllFilesAsync();
            return View(files);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(string userName, IFormFile csvFile)
        {
            try
            {
                await fileService.UploadFileAsync(userName, csvFile);
                TempData["Success"] = "File uploaded successfully and sent for Checker approval.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index), new { role = "maker" });
        }

        [HttpGet]
        public async Task<IActionResult> Download(int fileId)
        {
            var result = await fileService.GetFileDataForDownloadAsync(fileId);
            if (result == null) return NotFound();

            return File(result.FileBytes, result.ContentType, result.FileName);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus([FromBody] StatusUpdateRequest request)
        {
            try
            {
                var updated = await fileService.UpdateFileStatusAsync(request.FileId, request.Status, request.Remark);
                if (!updated) return NotFound(new { message = "File not found." });

                return Ok(new { message = $"File marked as {request.Status}." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
