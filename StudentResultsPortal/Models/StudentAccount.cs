using System.ComponentModel.DataAnnotations;
namespace StudentResultsPortal.Models
{
    public class StudentAccount
    {
        [Key] public int Id { get; set; }
        [Required] public string RollNo { get; set; } 
        [Required, EmailAddress] public string Email { get; set; }
        [Required, DataType(DataType.Password)] public string Password { get; set; }
    }
}