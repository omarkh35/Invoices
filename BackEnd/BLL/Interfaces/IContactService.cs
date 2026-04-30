using BLL.DTOs;

namespace BLL.Interfaces;

public interface IContactService
{
    Task<IEnumerable<ContactDto>> GetAllContactsAsync();
    Task<ContactDto?> GetContactSummaryAsync(int id);
    Task<ContactDto> CreateContactAsync(string name, string? phone);
    Task UpdateContactAsync(UpdateContactDto dto);
    Task DeleteContactAsync(int id);
}
