using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Cnt_state_city_1523.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        [EmailAddress]

        public string Email { get; set; }
        [Required]
        public Boolean Issubscribe { get; set; }
        [Required]
       public GenderType Gender { get; set; }
       [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public int CityId { get; set; }
        public City? City { get; set; }
        [NotMapped]
        public int StateId { get; set; }
        [NotMapped]
        public int CountryId { get; set; }

    }
}

