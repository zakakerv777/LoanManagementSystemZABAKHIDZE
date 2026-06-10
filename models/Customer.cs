using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.Models;

public class Customer
{
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string PersonalNumber { get; set; } = "";
    
    public DateTime BirthDate { get; set; }

    public int CreditScore { get; set; }
}