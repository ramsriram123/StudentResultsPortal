using System.ComponentModel.DataAnnotations;
namespace StudentResultsPortal.Models
{

    public class Result
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? RollNo { get; set; }

        [Required]
        public int Year { get; set; }

        public double? Sem1 { get; set; }

        public double? Sem2 { get; set; }

        public double? Sem3 { get; set; }

        public double? Sem4 { get; set; }

        public double? Sem5 { get; set; }

        public double? Sem6 { get; set; }

        public double? Sem7 { get; set; }

        public double? Sem8 { get; set; }

        public double? CGPA { get; set; }
    }
}
