using System;
using System.ComponentModel.DataAnnotations;

namespace BBMS_WebAPI.Contracts.Auth;

public class RegisterRequest
{

    public string? NationalNo { get; set; }

    [Required(ErrorMessage = "Phone number is required")]
    public string PhoneNumber { get; set; } = "";

    [Required(ErrorMessage = "Password is required")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; } = "";

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? SecondName { get; set; }

    public string? ThirdName { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? Email { get; set; }

    [Obsolete("Blood type is not collected during mobile registration. It will be determined by admin during lab tests.")]
    public string? BloodType { get; set; }

    public string? DateOfBirth { get; set; }

    public string? Address { get; set; }

    public string? ImagePath { get; set; }
}

