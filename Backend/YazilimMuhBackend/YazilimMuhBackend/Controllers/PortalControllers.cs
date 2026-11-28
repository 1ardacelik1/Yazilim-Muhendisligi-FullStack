using Microsoft.AspNetCore.Mvc;
using YazilimMuhBackend.DTOs;
using YazilimMuhBackend.Services;

namespace YazilimMuhBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IPortalService _service;

    public CategoriesController(IPortalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        var result = await _service.GetCategoriesAsync();
        return Ok(result);
    }
}

[ApiController]
[Route("api/[controller]")]
public class AnnouncementsController : ControllerBase
{
    private readonly IPortalService _service;

    public AnnouncementsController(IPortalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AnnouncementDto>>> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? search)
    {
        var result = await _service.GetAnnouncementsAsync(category, search);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnnouncementDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Geçerli bir duyuru ID değeri giriniz." });
        }

        var item = await _service.GetAnnouncementByIdAsync(id);
        if (item is null)
        {
            return NotFound(new { message = $"ID={id} olan duyuru bulunamadı." });
        }

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<AnnouncementDto>> Create([FromBody] CreateAnnouncementDto dto)
    {
        var created = await _service.CreateAnnouncementAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAnnouncementDto dto)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Geçerli bir duyuru ID değeri giriniz." });
        }

        var updated = await _service.UpdateAnnouncementAsync(id, dto);
        if (!updated)
        {
            return NotFound(new { message = $"ID={id} olan duyuru bulunamadı." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Geçerli bir duyuru ID değeri giriniz." });
        }

        var deleted = await _service.DeleteAnnouncementAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = $"ID={id} olan duyuru bulunamadı." });
        }

        return NoContent();
    }
}

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IPortalService _service;

    public EventsController(IPortalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AcademicEventDto>>> GetAll([FromQuery] string? type)
    {
        var result = await _service.GetAcademicEventsAsync(type);
        return Ok(result);
    }
}

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IPortalService _service;

    public CoursesController(IPortalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<CoursesSummaryDto>> GetAll([FromQuery] int? semester)
    {
        var result = await _service.GetCoursesAsync(semester);
        return Ok(result);
    }
}

[ApiController]
[Route("api/[controller]")]
public class ContactMessagesController : ControllerBase
{
    private readonly IPortalService _service;

    public ContactMessagesController(IPortalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ContactMessageDto>>> GetAll()
    {
        var result = await _service.GetContactMessagesAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ContactMessageDto>> Create([FromBody] CreateContactMessageDto dto)
    {
        var created = await _service.CreateContactMessageAsync(dto);
        return StatusCode(StatusCodes.Status201Created, created);
    }
}