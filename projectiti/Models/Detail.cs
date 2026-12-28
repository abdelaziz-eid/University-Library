using System.ComponentModel.DataAnnotations.Schema;

namespace projectiti.Models
{
    public class Detail
    {
        public int DetailId { get; set; }


        //[ForeignKey(nameof(Master))]
        public int MasterId { get; set; } 
        public Master Master { get; set; }

        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }   
        public Book Book { get; set; }





        [ForeignKey(nameof(Master))]
        public DateTime CreationDate { get; set; } 
        public DateTime? ReturnDate { get; set; }  
    }
}
