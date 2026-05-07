using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class GradesController : ControllerBase
{
    private readonly IGradeService _gradeService;
    private readonly ILogger<GradesController> _logger;

    public GradesController(IGradeService gradeService, ILogger<GradesController> logger)
    {
        _gradeService = gradeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var response = await _gradeService.GetAllAsync(cancellationToken);
        _logger.LogInformation("Returned {GradeCount} grades.", response.Statistics.TotalCount);

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var grade = await _gradeService.GetByIdAsync(id, cancellationToken);
            return grade is null ? NotFound($"Grade with id {id} was not found.") : Ok(grade);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpGet("active-passing")]
    public async Task<IActionResult> GetFirstActivePassingGrades([FromQuery] int count, CancellationToken cancellationToken)
    {
        try
        {
            var grades = await _gradeService.GetFirstActivePassingGradesAsync(count, cancellationToken);
            return Ok(grades);
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return BadRequest(exception.Message);
        }
    }
}
