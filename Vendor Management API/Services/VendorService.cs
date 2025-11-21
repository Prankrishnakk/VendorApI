using Vendor_Management_API.Data;
using Vendor_Management_API.Dtos;
using Vendor_Management_API.Interfaces;

namespace Vendor_Management_API.Services
{
    public class VendorService : IVendorSevices
    {
        public readonly AppDbContext _context;
        public VendorService(AppDbContext context)
        {
            _context = context;
        }
        public Task<IEnumerable<VendorDto>> GetAllVendors()
        {
            try
            {
                var vendors = _context.Vendors.ToList();
                var vendorDtos = vendors.Select(v => new VendorDto
                {
                    Id = v.Id,
                    Name = v.Name,
                    ContactEmail = v.ContactEmail,
                    PhoneNumber = v.PhoneNumber,
                    Address = v.Address
                });
                return Task.FromResult(vendorDtos);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<VendorCreateDto> CreateVendor(VendorCreateDto vendorDto)
        {
            try
            {
                var vendor = new Models.Vendor
                {
                    Name = vendorDto.Name,
                    ContactEmail = vendorDto.ContactEmail,
                    PhoneNumber = vendorDto.PhoneNumber,
                    Address = vendorDto.Address
                };
                _context.Vendors.Add(vendor);
                await _context.SaveChangesAsync();
                return vendorDto;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public Task<VendorDto> GetVendorById(int id)
        {
            try
            {
                var vendor = _context.Vendors.Find(id);
                if (vendor == null)
                {
                    return Task.FromResult<VendorDto>(null);
                }
                var vendorDto = new VendorDto
                {
                    Id = vendor.Id,
                    Name = vendor.Name,
                    ContactEmail = vendor.ContactEmail,
                    PhoneNumber = vendor.PhoneNumber,
                    Address = vendor.Address
                };
                return Task.FromResult(vendorDto);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> UpdateVendor(int id, VendorUpdateDto vendorDto)
        {
            try
            {
                var vendor = await _context.Vendors.FindAsync(id);
                if (vendor == null)
                {
                    return false;
                }
                vendor.Name = vendorDto.Name;
                vendor.ContactEmail = vendorDto.ContactEmail;
                vendor.PhoneNumber = vendorDto.PhoneNumber;
                vendor.Address = vendorDto.Address;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> DeleteVendor(int id)
        {
            try
            {
                var vendor = await _context.Vendors.FindAsync(id);
                if (vendor == null)
                {
                    return false;
                }
                _context.Vendors.Remove(vendor);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
