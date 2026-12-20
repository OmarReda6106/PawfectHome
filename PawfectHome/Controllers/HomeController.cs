using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawfectHome.Data;
using PawfectHome.Models;
using PawfectHome.ViewModels;

namespace PawfectHome.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            FeaturedAnimals = await _context.Animals
                .Where(a => a.IsAvailable)
                .OrderBy(a => a.Name)
                .Take(6)
                .ToListAsync(),
            TotalAnimals = await _context.Animals.CountAsync(),
            AvailableAnimals = await _context.Animals.CountAsync(a => a.IsAvailable),
            AdoptedAnimals = await _context.Animals.CountAsync(a => !a.IsAvailable)
        };

        return View(model);
    }

    public IActionResult About() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
