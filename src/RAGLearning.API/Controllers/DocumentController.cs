using Microsoft.AspNetCore.Mvc;
using RAGLearning.API.Pipelines;
using RAGLearning.API.Processing;

namespace RAGLearning.API.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentController : ControllerBase
{
    private readonly DocumentIngestionPipeline _pipeline;

    public DocumentController(DocumentIngestionPipeline pipeline)
    {
        _pipeline = pipeline;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("Please upload a valid file.");
        }

        var result = await _pipeline.ProcessAsync(file);

        return Ok(result);
    }
}