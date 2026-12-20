using PawfectHome.Models;

namespace PawfectHome.ViewModels;

public class HomeViewModel
{
    public List<Animal> FeaturedAnimals { get; set; } = new();
    public int TotalAnimals { get; set; }
    public int AvailableAnimals { get; set; }
    public int AdoptedAnimals { get; set; }
}

public class DashboardViewModel
{
    public int TotalAnimals { get; set; }
    public int AvailableAnimals { get; set; }
    public int AdoptedAnimals { get; set; }
    public int Cats { get; set; }
    public int Dogs { get; set; }
    public List<Animal> RecentAnimals { get; set; } = new();
}
