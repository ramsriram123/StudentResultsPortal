using System.ComponentModel.DataAnnotations;

namespace StudentResultsPortal.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public string? RollNo { get; set; }

        public string? Name { get; set; }

        public string? Course { get; set; }

        public string? Sem { get; set; }

        public string? Branch { get; set; }
    }
}