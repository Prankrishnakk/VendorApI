using System.ComponentModel.DataAnnotations.Schema;

namespace Vendor_Management_API.Models
{
    public class ContactPerson
    {   
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        [ForeignKey ("Vendor")]
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }
    }
}
