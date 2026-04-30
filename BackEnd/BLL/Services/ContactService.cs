using BLL.DTOs;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _contactRepo;

    public ContactService(IContactRepository contactRepo)
    {
        _contactRepo = contactRepo;
    }

    public async Task<IEnumerable<ContactDto>> GetAllContactsAsync()
    {
        var contacts = await _contactRepo.GetAllAsync();
        return contacts.Select(c => new ContactDto
        {
            ContactId = c.ContactId,
            FullName = c.FullName,
            PhoneNumber = c.PhoneNumber
        });
    }

    public async Task<ContactDto?> GetContactSummaryAsync(int id)
    {
        var contact = await _contactRepo.GetContactWithInvoicesAsync(id);
        if (contact == null) return null;

        // Calculate Totals: (Total Amount - Total Payments)
        var totalOwedToBusiness = contact.Invoices
            .Where(i => i.Direction == 0) // Sales
            .Sum(i => i.TotalAmount - i.Payments.Sum(p => p.AmountPaid));

        var totalBusinessOwesThem = contact.Invoices
            .Where(i => i.Direction == 1) // Purchases
            .Sum(i => i.TotalAmount - i.Payments.Sum(p => p.AmountPaid));

        return new ContactDto
        {
            ContactId = contact.ContactId,
            FullName = contact.FullName,
            PhoneNumber = contact.PhoneNumber,
            TotalOwedToBusiness = totalOwedToBusiness,
            TotalBusinessOwesThem = totalBusinessOwesThem
        };
    }

    public async Task<ContactDto> CreateContactAsync(string name, string? phone)
    {
        var contact = new Contact { FullName = name, PhoneNumber = phone };
        await _contactRepo.AddAsync(contact);
        await _contactRepo.SaveChangesAsync();

        return new ContactDto { ContactId = contact.ContactId, FullName = contact.FullName , PhoneNumber = contact.PhoneNumber };
    }

    public async Task UpdateContactAsync(UpdateContactDto dto)
    {
        var contact = await _contactRepo.GetByIdAsync(dto.ContactId);
        if (contact != null)
        {
            contact.FullName = dto.FullName;
            contact.PhoneNumber = dto.PhoneNumber;
            _contactRepo.Update(contact);
            await _contactRepo.SaveChangesAsync();
        }
    }

    public async Task DeleteContactAsync(int id)
    {
        var contact = await _contactRepo.GetByIdAsync(id);
        if (contact != null)
        {
            _contactRepo.Delete(contact);
            await _contactRepo.SaveChangesAsync();
        }
    }
}
