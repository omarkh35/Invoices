using DAL.Entities;

namespace DAL.Interfaces;

public interface IContactRepository
{
    Task<IEnumerable<Contact>> GetAllAsync();
    Task<Contact?> GetByIdAsync(int id);
    Task<Contact?> GetContactWithInvoicesAsync(int id); // For the financial summary
    Task AddAsync(Contact contact);
    void Update(Contact contact);
    void Delete(Contact contact);
    Task<Contact?> GetByNameAsync(string name);

    Task SaveChangesAsync();
}
