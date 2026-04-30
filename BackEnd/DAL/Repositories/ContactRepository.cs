using DAL.Entities;
using DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly AppDbContext _context;

    public ContactRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Contact>> GetAllAsync() =>
        await _context.Contacts.ToListAsync();

    public async Task<Contact?> GetByIdAsync(int id) =>
        await _context.Contacts.FindAsync(id);

    public async Task<Contact?> GetContactWithInvoicesAsync(int id)
    {
        return await _context.Contacts
            .Include(c => c.Invoices)
                .ThenInclude(i => i.Payments)
            .FirstOrDefaultAsync(c => c.ContactId == id);
    }

    public async Task<Contact?> GetByNameAsync(string name)
    {
        return await _context.Contacts
            .FirstOrDefaultAsync(c => c.FullName.ToLower() == name.ToLower());
    }

    public async Task AddAsync(Contact contact) => await _context.Contacts.AddAsync(contact);

    public void Update(Contact contact) => _context.Contacts.Update(contact);

    public void Delete(Contact contact) => _context.Contacts.Remove(contact);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
