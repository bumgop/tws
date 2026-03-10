using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TWS.Web.Data;
using TWS.Web.Models;

namespace TWS.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin,Editor")]
public class CarouselController : Controller
{
    private readonly ApplicationDbContext _context;

    public CarouselController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> AddStaff([FromBody] StaffMember model)
    {
        if (!ModelState.IsValid) return BadRequest(new { error = "Invalid data" });

        var maxOrder = await _context.StaffMembers.MaxAsync(s => (int?)s.DisplayOrder) ?? 0;
        model.DisplayOrder = maxOrder + 1;
        _context.StaffMembers.Add(model);
        await _context.SaveChangesAsync();
        return Ok(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStaff([FromBody] StaffMember model)
    {
        if (!ModelState.IsValid) return BadRequest(new { error = "Invalid data" });

        var staff = await _context.StaffMembers.FindAsync(model.Id);
        if (staff == null) return NotFound();

        staff.Name = model.Name;
        staff.Role = model.Role;
        staff.Biography = model.Biography;
        staff.ImageUrl = model.ImageUrl;
        await _context.SaveChangesAsync();
        return Ok(staff);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteStaff([FromBody] int id)
    {
        var staff = await _context.StaffMembers.FindAsync(id);
        if (staff == null) return NotFound();

        _context.StaffMembers.Remove(staff);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> AddTestimonial([FromBody] Testimonial model)
    {
        if (!ModelState.IsValid) return BadRequest(new { error = "Invalid data" });

        var maxOrder = await _context.Testimonials.MaxAsync(t => (int?)t.DisplayOrder) ?? 0;
        model.DisplayOrder = maxOrder + 1;
        _context.Testimonials.Add(model);
        await _context.SaveChangesAsync();
        return Ok(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateTestimonial([FromBody] Testimonial model)
    {
        if (!ModelState.IsValid) return BadRequest(new { error = "Invalid data" });

        var testimonial = await _context.Testimonials.FindAsync(model.Id);
        if (testimonial == null) return NotFound();

        testimonial.Quote = model.Quote;
        testimonial.Author = model.Author;
        await _context.SaveChangesAsync();
        return Ok(testimonial);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteTestimonial([FromBody] int id)
    {
        var testimonial = await _context.Testimonials.FindAsync(id);
        if (testimonial == null) return NotFound();

        _context.Testimonials.Remove(testimonial);
        await _context.SaveChangesAsync();
        return Ok();
    }
}
