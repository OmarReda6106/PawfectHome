using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawfectHome.Data;
using PawfectHome.Models;
using PawfectHome.ViewModels;

namespace PawfectHome.Controllers;

// Public browsing: visitors and normal users can see available animals.
public class AnimalsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AnimalsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, string? type, string? gender)
    {
        var query = _context.Animals.Where(a => a.IsAvailable);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a =>
                a.Name.Contains(term) ||
                a.Breed.Contains(term) ||
                a.Description.Contains(term));
        }

        if (type is "Cat" or "Dog")
        {
            query = query.Where(a => a.Type == type);
        }

        if (gender is "Male" or "Female")
        {
            query = query.Where(a => a.Gender == gender);
        }

        ViewData["Search"] = search;
        ViewData["Type"] = type;
        ViewData["Gender"] = gender;

        var animals = await query.OrderBy(a => a.Name).ToListAsync();
        return View(animals);
    }

    public async Task<IActionResult> Details(int id)
    {
        var animal = await _context.Animals.FindAsync(id);
        if (animal is null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var hasPendingRequest = userId is not null && await _context.AdoptionRequests.AnyAsync(r =>
            r.AnimalId == animal.Id &&
            r.UserId == userId &&
            r.Status == AdoptionRequestStatus.Pending);

        return View(new AnimalDetailsViewModel
        {
            Animal = animal,
            HasPendingRequest = hasPendingRequest
        });
    }
}
