using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cnt_state_city_1523.Models
{
    public class City
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public int StateId { get; set; }
        [ForeignKey("StateId")]
        public State? State { get; set; }
    }
}

