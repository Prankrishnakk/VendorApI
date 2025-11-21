using Vendor_Management_API.Dtos;

namespace Vendor_Management_API.Interfaces
{
    public interface IContactServices
    {
        Task<IEnumerable<ContactPersonDto>> GetForVendor(int vendorId);
        Task<ContactPersonCreateDto>AddContactPerson(int Vendorid ,ContactPersonCreateDto contactPersonDto);
        Task<bool> Delete(int vendorId, int contactid);
    }
}
