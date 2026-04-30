using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Invoices.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private readonly IContactService _contactService;

    public ContactsController(IContactService contactService)
    {
        _contactService = contactService;
    }

    // 1. Get all contacts (for the main list)
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _contactService.GetAllContactsAsync();
        return Ok(result);
    }

    // 2. Get financial summary for a specific person (Debt vs. Credit)
    [HttpGet("{id}/summary")]
    public async Task<IActionResult> GetSummary(int id)
    {
        var result = await _contactService.GetContactSummaryAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    // 3. Create a new contact
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] string name, string? phone)
    {
        var result = await _contactService.CreateContactAsync(name, phone);
        return Ok(result);
    }

    // 4. Update contact details
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateContactDto dto)
    {
        await _contactService.UpdateContactAsync(dto);
        return NoContent();
    }

    // 5. Delete a contact
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _contactService.DeleteContactAsync(id);
        return NoContent();
    }
}
