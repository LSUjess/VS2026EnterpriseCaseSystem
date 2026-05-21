using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VS2026EnterpriseCaseSystem.Services;

namespace VS2026EnterpriseCaseSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IFileService _fileService;
    private readonly ILogger<FilesController> _logger;

    public FilesController(IFileService fileService, ILogger<FilesController> logger)
    {
        _fileService = fileService;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Download(int id)
    {
        var file = await _fileService.GetFileAsync(id);

        if (file == null)
        {
            return NotFound();
        }

        _logger.LogInformation("File {AttachmentId} downloaded by user {UserId}", id, User.Identity?.Name);

        return File(file.Value.FileData, file.Value.ContentType, file.Value.FileName);
    }
}
