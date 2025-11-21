using Microsoft.AspNetCore.Mvc;
using Vendor_Management_API.Dtos;
using Vendor_Management_API.Interfaces;
using Vendor_Management_API.Response;

namespace Vendor_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactServices _contactService;

        public ContactController(IContactServices contactService)
        {
            _contactService = contactService;
        }

        [HttpGet]
        public async Task<IActionResult> GetforVendors(int vendorid)
        {
            var contacts = await _contactService.GetForVendor(vendorid);

            return Ok(new ApiResponse<object>(
                true,
                "Contacts fetched successfully",
                contacts
            ));
        }

      
        [HttpPost]
        public async Task<IActionResult> AddContactPerson(int vendorid, ContactPersonCreateDto contactPersonDto)
        {
            var contact = await _contactService.AddContactPerson(vendorid, contactPersonDto);

            return Ok(new ApiResponse<object>(
                true,
                "Contact person added successfully",
                contact
            ));
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteContactPerson(int vendorid, int contactid)
        {
            var result = await _contactService.Delete(vendorid, contactid);

            if (!result)
            {
                return NotFound(new ApiResponse<string>(
                    false,
                    "Contact deletion failed",
                    null,
                    404
                ));
            }

            return Ok(new ApiResponse<string>(
                true,
                "Contact deleted successfully",
                null
            ));
        }
    }
}
