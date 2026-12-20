using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawfectHome.Data;
using PawfectHome.Models;
using PawfectHome.ViewModels;

namespace PawfectHome.Controllers;

// The whole controller is protected on the server: only Admin can enter.
[Authorize(Roles = DbSeeder.AdminRole)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Dashboard()
    {
        var model = new DashboardViewModel
        {
            TotalAnimals = await _context.Animals.CountAsync(),
            AvailableAnimals = await _context.Animals.CountAsync(a => a.IsAvailable),
            AdoptedAnimals = await _context.Animals.CountAsync(a => !a.IsAvailable),
            Cats = await _context.Animals.CountAsync(a => a.Type == "Cat"),
            Dogs = await _context.Animals.CountAsync(a => a.Type == "Dog"),
            RecentAnimals = await _context.Animals
                .OrderByDescending(a => a.Id)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Animals(string? search, string? type, string? status)
    {
        var query = _context.Animals.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a => a.Name.Contains(term) || a.Breed.Contains(term));
        }

        if (type is "Cat" or "Dog")
        {
            query = query.Where(a => a.Type == type);
        }

        if (status == "available")
        {
            query = query.Where(a => a.IsAvailable);
        }
        else if (status == "adopted")
        {
            query = query.Where(a => !a.IsAvailable);
        }

        ViewData["Search"] = search;
        ViewData["Type"] = type;
        ViewData["Status"] = status;

        return View(await query.OrderBy(a => a.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var animal = await _context.Animals.FindAsync(id);
        return animal is null ? NotFound() : View(animal);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Animal { IsAvailable = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Animal animal)
    {
        NormalizeAndValidateImageUrl(animal);

        if (!ModelState.IsValid)
        {
            return View(animal);
        }

        _context.Animals.Add(animal);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"{animal.Name} was added successfully.";
        return RedirectToAction(nameof(Animals));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var animal = await _context.Animals.FindAsync(id);
        return animal is null ? NotFound() : View(animal);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Animal animal)
    {
        if (id != animal.Id)
        {
            return BadRequest();
        }

        NormalizeAndValidateImageUrl(animal);

        if (!ModelState.IsValid)
        {
            return View(animal);
        }

        try
        {
            _context.Animals.Update(animal);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Animals.AnyAsync(a => a.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        TempData["Success"] = $"{animal.Name} was updated successfully.";
        return RedirectToAction(nameof(Animals));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var animal = await _context.Animals.FindAsync(id);
        return animal is null ? NotFound() : View(animal);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var animal = await _context.Animals.FindAsync(id);
        if (animal is null)
        {
            return NotFound();
        }

        _context.Animals.Remove(animal);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"{animal.Name} was deleted.";
        return RedirectToAction(nameof(Animals));
    }

    // Called by JavaScript (fetch) so availability changes without a page refresh.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAvailability(int id)
    {
        var animal = await _context.Animals.FindAsync(id);
        if (animal is null)
        {
            return NotFound(new { success = false, message = "Animal not found." });
        }

        animal.IsAvailable = !animal.IsAvailable;
        await _context.SaveChangesAsync();

        return Json(new
        {
            success = true,
            isAvailable = animal.IsAvailable,
            label = animal.IsAvailable ? "Available" : "Adopted",
            message = $"{animal.Name} is now {(animal.IsAvailable ? "available" : "adopted")}."
        });
    }

    private void NormalizeAndValidateImageUrl(Animal animal)
    {
        animal.Name = animal.Name.Trim();
        animal.Breed = animal.Breed.Trim();
        animal.Description = animal.Description.Trim();
        animal.ImageUrl = string.IsNullOrWhiteSpace(animal.ImageUrl)
            ? null
            : animal.ImageUrl.Trim();

        if (animal.ImageUrl is null)
        {
            return;
        }

        var isLocalPath = animal.ImageUrl.StartsWith("/", StringComparison.Ordinal)
                          && !animal.ImageUrl.StartsWith("//", StringComparison.Ordinal)
                          && !animal.ImageUrl.Contains('\\');
        var isWebUrl = Uri.TryCreate(animal.ImageUrl, UriKind.Absolute, out var uri)
                       && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

        if (!isLocalPath && !isWebUrl)
        {
            ModelState.AddModelError(nameof(animal.ImageUrl),
                "Image URL must start with http://, https://, or / for a local image.");
        }
    }
}
