# Pawfect Home – Pet Adoption Website

A complete university Web Design project built with **ASP.NET Core MVC (.NET 9)**,
**ASP.NET Core Identity**, **Entity Framework Core**, **SQL Server**, **Razor Views**,
**Bootstrap 5**, and **JavaScript**.

Pawfect Home connects homeless cats and dogs with people who want to adopt them.
Visitors and normal users can browse available animals and view their details.
Administrators can manage every animal through a protected dashboard and full CRUD pages.

## Default Admin account

```text
Email:    admin@petadoption.com
Password: Admin@12345
```

The Admin account and the `Admin` / `User` roles are created automatically by the
database seeder the first time the application runs.

Every account created from the Register page receives the **User** role automatically.

## How to run

### Requirements

- Visual Studio 2022 or newer, **or** the .NET 9 SDK
- SQL Server Express (recommended for this project setup) or another SQL Server edition
- SQL Server Management Studio (SSMS) if you want to inspect the database

### Steps

1. Unzip the project.
2. Open `PawfectHome.sln` in Visual Studio.
3. Check the connection string in `PawfectHome/appsettings.json`:

   ```json
   "DefaultConnection": "Server=.\\SQLEXPRESS;Database=PawfectHomeDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   ```

   This expects SQL Server Express with the instance name `SQLEXPRESS`.

   If your SQL Server instance is different, change only the server part:

   - SQL Server Developer/default instance: `Server=.;Database=PawfectHomeDb;...`
   - SQL Server LocalDB: `Server=(localdb)\\MSSQLLocalDB;Database=PawfectHomeDb;...`

   In SSMS, the value shown in **Server name** is the value to use after `Server=`.

4. Press **F5** in Visual Studio, or run from a terminal:

   ```bash
   dotnet run --project PawfectHome/PawfectHome.csproj
   ```

5. On first run, EF Core migrations create `PawfectHomeDb`, Identity creates its tables,
   the seeder creates the roles/Admin account, and 8 sample animals are inserted
   (6 available and 2 adopted).

> The project targets **.NET 9** (`net9.0`), and Identity/EF Core packages are on
> version **9.0.23**. A computer with only .NET 8 installed cannot build or run this
> version; install the .NET 9 SDK there.

## Features

### Public pages

- Responsive green-and-white home page with the heading
  **“Give a Pet a Home, Give Yourself Love.”**
- Live database statistics: total, available, and adopted animals
- Featured available pets on the home page
- About page and Privacy page
- Animal listing with server-side search/filtering and instant JavaScript live filtering
- Animal details page with breed, age, gender, type, status, image, and description

### Authentication and authorization

- Register with Email, Password, and Confirm Password
- Login with Email, Password, and Remember Me
- Secure POST logout with anti-forgery protection
- Passwords hashed by ASP.NET Core Identity
- New registrations automatically receive the `User` role
- Seeded `Admin` account
- Role-aware navigation and home-page actions
- User profile page
- Access Denied page for normal users who try to open Admin pages

### Admin dashboard and CRUD

- Dashboard totals: all animals, available, adopted/unavailable, cats, and dogs
- Recently added animals
- View all animals, including adopted animals
- Search/filter by name, breed, type, and status
- Create animal
- View animal details
- Edit animal
- Delete animal with a confirmation page and JavaScript confirmation
- Change availability instantly with an AJAX button, without refreshing the page

### JavaScript interactions

1. **Live search/filter** on the public animal page and Admin animal table
2. **Show/Hide password** buttons on Login and Register
3. **Image URL preview** while creating or editing an animal
4. **Description character counter** in Admin forms
5. **AJAX availability toggle** in the Admin animal table
6. Client-side form validation through jQuery Validation Unobtrusive

## Animal model

| Property | Type | Rules |
|---|---|---|
| `Id` | `int` | Primary key |
| `Name` | `string` | Required, max 100 characters |
| `Type` | `string` | `Cat` or `Dog` |
| `Breed` | `string` | Required, max 100 characters |
| `Age` | `int` | 0 to 30 |
| `Gender` | `string` | `Male` or `Female` |
| `Description` | `string` | Required, max 1000 characters |
| `ImageUrl` | `string?` | Optional; `http://`, `https://`, or a local `/...` path |
| `IsAvailable` | `bool` | Available or adopted/unavailable |

## Project structure

```text
PawfectHome/
├── Controllers/
│   ├── AccountController.cs   Register, Login, Logout, Profile, AccessDenied
│   ├── AdminController.cs     Dashboard + full Animal CRUD (Admin only)
│   ├── AnimalsController.cs   Public browse/search/details
│   └── HomeController.cs      Home, About, Privacy, Error
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DbSeeder.cs            Roles, Admin account, sample animals
├── Migrations/                EF Core SQL Server migration
├── Models/
│   ├── Animal.cs
│   └── ApplicationUser.cs
├── ViewModels/
│   ├── AuthViewModels.cs
│   └── PageViewModels.cs
├── Views/
│   ├── Account/
│   ├── Admin/
│   ├── Animals/
│   ├── Home/
│   └── Shared/
└── wwwroot/
    ├── css/site.css
    ├── js/site.js
    └── images/pets/           Local sample pet illustrations
```

## Important routes

| Route | Who can access it | Purpose |
|---|---|---|
| `/` | Everyone | Home page |
| `/Animals` | Everyone | Browse available animals |
| `/Animals/Details/{id}` | Everyone | Animal details |
| `/Account/Register` | Everyone | Create a User account |
| `/Account/Login` | Everyone | Log in |
| `/Account/Profile` | Signed-in users | Account page |
| `/Admin/Dashboard` | Admin only | Statistics dashboard |
| `/Admin/Animals` | Admin only | Manage all animals |
| `/Admin/Create` | Admin only | Add animal |
| `/Admin/Edit/{id}` | Admin only | Edit animal |
| `/Admin/Delete/{id}` | Admin only | Delete confirmation |

## How the main pieces work

- `Program.cs` registers MVC, EF Core with SQL Server, and Identity with roles.
  It also runs migrations and seeding before the site starts accepting requests.
- `ApplicationDbContext` inherits from `IdentityDbContext<ApplicationUser>`, so one
  database contains both the Identity tables and the `Animals` table.
- `DbSeeder` creates the `Admin` and `User` roles, creates the default Admin if it
  does not exist, and inserts sample animals only when the Animals table is empty.
- `AdminController` has `[Authorize(Roles = "Admin")]` on the whole controller, so
  protection happens on the server — hiding links in the view is not the security.
- Public listing queries use `Where(a => a.IsAvailable)`, so adopted animals do not
  appear as available pets.
- Create/Edit forms use Data Annotations plus server checks for the image URL.
  Invalid data returns to the same form with clear validation messages.
- Delete uses a GET confirmation page followed by a POST with anti-forgery protection.
  A GET request never deletes data.
- The availability button sends a `fetch` POST to `ToggleAvailability`, which updates
  SQL Server and returns JSON; JavaScript then updates the button without a refresh.

## Troubleshooting

### “A network-related or instance-specific error occurred”

SQL Server is not running, or the instance name in `appsettings.json` does not match
your computer. Open SSMS, copy the **Server name** exactly, and put it after `Server=`.
For SQL Server Express this is usually `.\SQLEXPRESS`.

### The site opens but the database is empty

Stop the site, confirm the connection string points to the SQL Server instance you are
viewing in SSMS, then run the site again. Migrations and seeding run at startup.

### Login says the Admin account is invalid

Make sure you are using `admin@petadoption.com` / `Admin@12345` and that the site
connected to `PawfectHomeDb` successfully at startup. If an older test database with
the same name exists, check its `AspNetUsers` table in SSMS or rename the database in
the connection string to start fresh.

### Port already in use

Close the other running copy of the site, or change the URL in
`PawfectHome/Properties/launchSettings.json`.
