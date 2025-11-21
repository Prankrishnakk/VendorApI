using Vendor_Management_API.Dtos;

namespace Vendor_Management_API.Interfaces
{
    public interface IVendorSevices
    {
        Task<IEnumerable<VendorDto>> GetAllVendors();
        Task<VendorDto> GetVendorById(int id);
        Task<VendorCreateDto> CreateVendor(VendorCreateDto vendorDto);
        Task<bool> UpdateVendor(int id, VendorUpdateDto vendorDto);
        Task<bool> DeleteVendor(int id);
    }
}
