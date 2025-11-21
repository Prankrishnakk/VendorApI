using System.ComponentModel.DataAnnotations;

namespace Vendor_Management_API.Models
{
    public class Vendor
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string ContactEmail { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public ICollection<ContactPerson> ContactPersons { get; set; }
    }
}
