using Bll.DTOs;
using Bll.Services;
using Microsoft.AspNetCore.Mvc;

namespace TaskApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AttendeesController : ControllerBase
    {
        private readonly IAttendeeService _attendeeService;

        public AttendeesController(IAttendeeService attendeeService)
        {
            _attendeeService = attendeeService;
        }

        // GET: api/attendees
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var attendees = await _attendeeService.GetAllAsync();
            return Ok(attendees);
        }

        // GET: api/attendees/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var attendee = await _attendeeService.GetByIdAsync(id);
            if (attendee == null)
                return NotFound(new { message = "Attendee not found" });
            return Ok(attendee);
        }

        // GET: api/attendees/event/5
        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetByEventId(int eventId)
        {
            var attendees = await _attendeeService.GetByEventIdAsync(eventId);
            return Ok(attendees);
        }

        // GET: api/attendees/event/5/count
        [HttpGet("event/{eventId}/count")]
        public async Task<IActionResult> GetAttendeeCount(int eventId)
        {
            var count = await _attendeeService.GetAttendeeCountByEventAsync(eventId);
            return Ok(new { eventId, attendeeCount = count });
        }

        // POST: api/attendees
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAttendeeDto dto)
        {
            try
            {
                var attendee = await _attendeeService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = attendee.Id }, attendee);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/attendees/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateAttendeeDto dto)
        {
            try
            {
                var attendee = await _attendeeService.UpdateAsync(id, dto);
                if (attendee == null)
                    return NotFound(new { message = "Attendee not found" });
                return Ok(attendee);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/attendees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _attendeeService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Attendee not found" });
            return NoContent();
        }
    }
}
