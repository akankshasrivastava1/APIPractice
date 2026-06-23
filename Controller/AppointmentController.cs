using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.Data;
using MyWebApi.Model;
using System.Security.Claims;

[ApiController]
[Route("api/appointments")]
[Authorize]
public class AppointmentController : ControllerBase
{
    private readonly AppDbContext _context;

    public AppointmentController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;

        if (role == "Admin")
            return Ok(_context.Appointments.ToList());

        return Ok(_context.Appointments
            .Where(a => a.UserId == userId));
    }

    [HttpPost]
    public IActionResult Create(Appointment appointment)
    {
        appointment.UserId =
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        _context.Appointments.Add(appointment);
        _context.SaveChanges();
        return Ok(appointment);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Appointment updated)
    {
        var appointment = _context.Appointments.Find(id);
        if (appointment == null) return NotFound();

        var role = User.FindFirstValue(ClaimTypes.Role)!;
        var userId =
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (role != "Admin" && appointment.UserId != userId)
            return Forbid();

        appointment.ServiceType = updated.ServiceType;
        appointment.PreferredDate = updated.PreferredDate;
        appointment.PreferredTime = updated.PreferredTime;
        appointment.Notes = updated.Notes;
        appointment.Status = updated.Status;

        _context.SaveChanges();
        return Ok(appointment);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var appt = _context.Appointments.Find(id);
        if (appt == null) return NotFound();

        _context.Appointments.Remove(appt);
        _context.SaveChanges();
        return Ok();
    }
}