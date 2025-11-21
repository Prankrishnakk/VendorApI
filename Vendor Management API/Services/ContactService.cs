using Microsoft.EntityFrameworkCore;
using Vendor_Management_API.Data;
using Vendor_Management_API.Dtos;
using Vendor_Management_API.Interfaces;

namespace Vendor_Management_API.Services
{
    public class ContactService : IContactServices
    {
        public readonly AppDbContext _context;
        public ContactService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ContactPersonDto>> GetForVendor(int vendorId)
        {
            try
            {
                var VendorExists = await _context.Vendors.AnyAsync(v => v.Id == vendorId);
                if (!VendorExists)
                {
                    return null;
                }
                var contacts = await _context.ContactPersons
                    .Where(c => c.VendorId == vendorId)
                    .ToListAsync();
                return contacts.Select(c => new ContactPersonDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
        
                });
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<ContactPersonCreateDto> AddContactPerson(int vendorId, ContactPersonCreateDto contactPersonDto)
        {
            try
            {
                var VendorExists = await _context.Vendors.AnyAsync(v => v.Id == vendorId);
                if (!VendorExists)
                {
                    return null;
                }
                var contactPerson = new Models.ContactPerson
                {
                    FullName = contactPersonDto.FullName,
                    Email = contactPersonDto.Email,
                    PhoneNumber = contactPersonDto.PhoneNumber,
                    VendorId = vendorId
                };
                _context.ContactPersons.Add(contactPerson);
                await _context.SaveChangesAsync();
                return contactPersonDto;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> Delete(int vendorId, int contactId)
        {
            try
            {
                var contactPerson = await _context.ContactPersons
                    .FirstOrDefaultAsync(c => c.Id == contactId && c.VendorId == vendorId);
                if (contactPerson == null)
                {
                    return false;
                }
                _context.ContactPersons.Remove(contactPerson);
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
