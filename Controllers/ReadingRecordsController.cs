using BookTracker.DTOs;
using BookTracker.Mapping;
using BookTracker.Middleware;
using BookTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
public class ReadingRecordsController : ControllerBase
{
    private readonly IReadingRecordService _service;

    public ReadingRecordsController(IReadingRecordService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ReadingRecordDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReadingRecordDto>>> GetAll(CancellationToken ct)
    {
        var records = await _service.GetAllAsync(ct);
        return Ok(records.Select(r => r.ToDto()));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadingRecordDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadingRecordDto>> GetById(int id, CancellationToken ct)
    {
        var record = await _service.GetByIdAsync(id, ct);
        return Ok(record.ToDto());
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReadingRecordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadingRecordDto>> Create(ReadingRecordRequestDto dto, CancellationToken ct)
    {
        var created = await _service.CreateAsync(dto.ToEntity(), ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDto());
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, ReadingRecordRequestDto dto, CancellationToken ct)
    {
        await _service.UpdateAsync(id, dto.ToEntity(), ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
