using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawfectHome.Data;
using PawfectHome.Models;
using PawfectHome.ViewModels;

namespace PawfectHome.Controllers;

// Adoption requests belong to the signed-in user. The UserId always comes
// from the Identity cookie claims, never from a form field.
[Authorize]
public class AdoptionRequestsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdoptionRequestsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var requests = await _context.AdoptionRequests
            .Include(r => r.Animal)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync();

        return View(requests);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int animalId)
    {
        var animal = await _context.Animals.FindAsync(animalId);
        if (animal is null)
        {
            return NotFound();
        }

        if (!animal.IsAvailable)
        {
            TempData["Success"] = $"{animal.Name} has already been adopted.";
            return RedirectToAction("Details", "Animals", new { id = animal.Id });
        }

        if (await HasPendingRequestAsync(animal.Id))
        {
            TempData["Success"] = $"You already have a pending adoption request for {animal.Name}.";
            return RedirectToAction(nameof(Index));
        }

        return View(ToCreateViewModel(animal));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAdoptionRequestViewModel model)
    {
        var animal = await _context.Animals.FindAsync(model.AnimalId);
        if (animal is null)
        {
            return NotFound();
        }

        FillAnimalDisplayFields(model, animal);

        if (!animal.IsAvailable)
        {
            ModelState.AddModelError(string.Empty, $"{animal.Name} has already been adopted.");
        }

        if (await HasPendingRequestAsync(animal.Id))
        {
            ModelState.AddModelError(string.Empty,
                $"You already have a pending adoption request for {animal.Name}.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var request = new AdoptionRequest
        {
            AnimalId = animal.Id,
            UserId = GetUserId(),
            FullName = model.FullName.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(),
            Address = model.Address.Trim(),
            Message = string.IsNullOrWhiteSpace(model.Message) ? null : model.Message.Trim(),
            Status = AdoptionRequestStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.AdoptionRequests.Add(request);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // The filtered unique index also stops a double-submit race.
            ModelState.AddModelError(string.Empty,
                $"You already have a pending adoption request for {animal.Name}.");
            return View(model);
        }

        TempData["Success"] =
            $"Your adoption request for {animal.Name} was sent successfully. The admin will review it soon.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = GetUserId();
        var request = await _context.AdoptionRequests
            .Include(r => r.Animal)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (request is null)
        {
            return NotFound();
        }

        if (request.Status != AdoptionRequestStatus.Pending)
        {
            TempData["Success"] = "Only a pending adoption request can be cancelled.";
            return RedirectToAction(nameof(Index));
        }

        request.Status = AdoptionRequestStatus.Cancelled;
        request.ReviewedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Your adoption request for {request.Animal.Name} was cancelled.";
        return RedirectToAction(nameof(Index));
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Signed-in user id claim is missing.");

    private Task<bool> HasPendingRequestAsync(int animalId)
    {
        var userId = GetUserId();
        return _context.AdoptionRequests.AnyAsync(r =>
            r.AnimalId == animalId &&
            r.UserId == userId &&
            r.Status == AdoptionRequestStatus.Pending);
    }

    private static CreateAdoptionRequestViewModel ToCreateViewModel(Animal animal)
    {
        var model = new CreateAdoptionRequestViewModel { AnimalId = animal.Id };
        FillAnimalDisplayFields(model, animal);
        return model;
    }

    private static void FillAnimalDisplayFields(CreateAdoptionRequestViewModel model, Animal animal)
    {
        model.AnimalName = animal.Name;
        model.AnimalType = animal.Type;
        model.AnimalBreed = animal.Breed;
        model.AnimalImageUrl = animal.ImageUrl;
    }
}
