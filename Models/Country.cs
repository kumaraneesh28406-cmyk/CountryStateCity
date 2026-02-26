using System.ComponentModel.DataAnnotations;

namespace Cnt_state_city_1523.Models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
