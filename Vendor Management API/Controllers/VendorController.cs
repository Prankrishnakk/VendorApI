using Microsoft.AspNetCore.Mvc;
using Vendor_Management_API.Dtos;
using Vendor_Management_API.Interfaces;
using Vendor_Management_API.Response;

namespace Vendor_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IVendorSevices _vendorService;

        public VendorController(IVendorSevices vendorService)
        {
            _vendorService = vendorService;
        }

  
        [HttpGet]
        public async Task<IActionResult> GetAllVendors()
        {
            var vendors = await _vendorService.GetAllVendors();

            return Ok(new ApiResponse<object>(
                true,
                "Vendors fetched successfully",
                vendors
            ));
        }
        [HttpPost]
        public async Task<IActionResult> CreateVendor(VendorCreateDto vendorDto)
        {
            var vendor = await _vendorService.CreateVendor(vendorDto);

            return Ok(new ApiResponse<object>(
                true,
                "Vendor created successfully",
                vendor
            ));
        }

    
        [HttpPut]
        public async Task<IActionResult> UpdateVendor(int id, VendorUpdateDto vendorDto)
        {
            var result = await _vendorService.UpdateVendor(id, vendorDto);

            if (!result)
            {
                return NotFound(new ApiResponse<string>(
                    false,
                    "Vendor not found",
                    null,
                    404
                ));
            }

            return Ok(new ApiResponse<string>(
                true,
                "Vendor updated successfully",
                null
            ));
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteVendor(int id)
        {
            var result = await _vendorService.DeleteVendor(id);

            if (!result)
            {
                return NotFound(new ApiResponse<string>(
                    false,
                    "Vendor delete failed / not found",
                    null,
                    404
                ));
            }

            return Ok(new ApiResponse<string>(
                true,
                "Vendor deleted successfully",
                null
            ));
        }
    }
}
