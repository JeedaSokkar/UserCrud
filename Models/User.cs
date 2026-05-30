using System.ComponentModel.DataAnnotations;

namespace UserCrud.Models
{
    public class User
    {
        public int Id { get; set; }
        [Display(Name="Full Name",Prompt ="Enter your full name")]
        [MaxLength(20), MinLength(5)]

        public string Name { get; set; }
        [Display(Prompt = "Enter your age")]
        [Range(20,50)]
        public int Age { get; set; }
        [Display(Prompt = "Enter your city")]
        [Required]
        public string City { get; set; }
    }
}
