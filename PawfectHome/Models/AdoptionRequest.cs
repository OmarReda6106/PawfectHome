using System.ComponentModel.DataAnnotations;

namespace PawfectHome.Models;

public enum AdoptionRequestStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2,
    Cancelled = 3
}

// One row = one user's request to adopt one animal.
// Status starts as Pending; Admin can approve/reject, and the user can cancel
// while it is still Pending.
public class AdoptionRequest
{
    public int Id { get; set; }

    public int AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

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

    public AdoptionRequestStatus Status { get; set; } = AdoptionRequestStatus.Pending;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAtUtc { get; set; }

    [StringLength(1000, ErrorMessage = "Admin note cannot be longer than 1000 characters.")]
    [Display(Name = "Admin note (optional)")]
    public string? AdminNote { get; set; }
}
