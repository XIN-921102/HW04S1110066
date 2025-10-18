
using System.ComponentModel.DataAnnotations;

namespace HW04S1110066.Models
{
    public class Food
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Range(0, 10000)]
        public decimal Price { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [Display(Name = "上架日期"), DataType(DataType.Date)]
        public DateTime? LaunchDate { get; set; }
    }
}

