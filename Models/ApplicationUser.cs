using Microsoft.AspNetCore.Identity;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Cnt_state_city_1523.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string Name { get; set; }
        [Display(Name = "Street Address")]
        public string StreetAddress { get; set; }
        [EmailAddress]
        public string EmailAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        [Display(Name = "Phone Number")]
        public string PhoneNumbers { get; set; }
        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; }
        [Display(Name = "Company")]
        
        public string Role { get; set; }
    }
}