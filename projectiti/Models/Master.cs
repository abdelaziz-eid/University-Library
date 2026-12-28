using System.ComponentModel.DataAnnotations.Schema;

namespace projectiti.Models
{
    public class Master
    {
        public int MasterId { get; set; }

        [ForeignKey(nameof(Admin))]
        public int AdminId { get; set; }  
        public Admin Admin { get; set; }

        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }
        public Student Student { get; set; } 
        public DateTime CreationDate { get; set; } 

        public ICollection<Detail> Details { get; set; } 
    }
}
