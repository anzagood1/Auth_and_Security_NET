using System.ComponentModel.DataAnnotations;

namespace UserValidationApp.Web.Models;

public class UserRegistrationViewModel
{
    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;


    public int UserID { get; set; } = 0;
}