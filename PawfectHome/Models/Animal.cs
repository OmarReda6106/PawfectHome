using System.ComponentModel.DataAnnotations;

namespace PawfectHome.Models;

public class Animal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the animal's name.")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please choose Cat or Dog.")]
    [RegularExpression("Cat|Dog", ErrorMessage = "Type must be Cat or Dog.")]
    public string Type { get; set; } = "Cat";

    [Required(ErrorMessage = "Please enter the breed.")]
    [StringLength(100, ErrorMessage = "Breed cannot be longer than 100 characters.")]
    public string Breed { get; set; } = string.Empty;

    [Range(0, 30, ErrorMessage = "Age must be between 0 and 30 years.")]
    public int Age { get; set; }

    [Required(ErrorMessage = "Please choose Male or Female.")]
    [RegularExpression("Male|Female", ErrorMessage = "Gender must be Male or Female.")]
    public string Gender { get; set; } = "Female";

    [Required(ErrorMessage = "Please write a short description.")]
    [StringLength(1000, ErrorMessage = "Description cannot be longer than 1000 characters.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Image URL cannot be longer than 1000 characters.")]
    [Display(Name = "Image URL (optional)")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Available for adoption")]
    public bool IsAvailable { get; set; } = true;

    public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
}
