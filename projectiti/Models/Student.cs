using System.ComponentModel.DataAnnotations;

namespace projectiti.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }


        
        public int CollegeId { get; set; } 
    }
}
