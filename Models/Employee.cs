using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Practice1.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        [Required]
        [DisplayName("Office Email")]
       // [RegularExpression(ErrorMessage ="Please enter valid Email") ]
        public string Email { get; set; }
        public Dept? Department {  get; set; }

       public string PhotoPath {  get; set; }

    }
}
