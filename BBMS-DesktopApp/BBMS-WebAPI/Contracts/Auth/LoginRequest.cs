using System.ComponentModel.DataAnnotations;

namespace BBMS_WebAPI.Contracts.Auth;

public class LoginRequest
{
    [Required(ErrorMessage = "Phone number is required")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = "";
}

