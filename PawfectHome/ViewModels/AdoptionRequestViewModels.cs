using System.ComponentModel.DataAnnotations;
using PawfectHome.Models;

namespace PawfectHome.ViewModels;

public class CreateAdoptionRequestViewModel
{
    public int AnimalId { get; set; }
    public string AnimalName { get; set; } = string.Empty;
    public string AnimalType { get; set; } = string.Empty;
    public string AnimalBreed { get; set; } = string.Empty;
    public string? AnimalImageUrl { get; set; }

    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(100, ErrorMessage = "Full name cannot be longer than 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [StringLength(30, ErrorMessage = "Phone number cannot be longer than 30 characters.")]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your address.")]
    [StringLength(500, ErrorMessage = "Address cannot be longer than 500 characters.")]
    public string Address { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Message cannot be longer than 1000 characters.")]
    [Display(Name = "Why do you want to adopt this pet? (optional)")]
    public string? Message { get; set; }
}

public class ReviewAdoptionRequestViewModel
{
    public int Id { get; set; }

    [StringLength(1000, ErrorMessage = "Admin note cannot be longer than 1000 characters.")]
    [Display(Name = "Admin note (optional)")]
    public string? AdminNote { get; set; }
}

public class AnimalDetailsViewModel
{
    public Animal Animal { get; set; } = null!;
    public bool HasPendingRequest { get; set; }
}
