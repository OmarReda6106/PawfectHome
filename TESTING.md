# Pawfect Home – Testing Notes

## Build

```text
dotnet build PawfectHome.sln
Build succeeded.
0 Warning(s)
0 Error(s)
```

Target framework: `net9.0`  
Database provider in the delivered project: SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`)  
EF Core migration included: `InitialCreate`

## End-to-end HTTP checks

The application was run against a temporary SQLite copy **for automated HTTP testing only**
(the delivered project remains SQL Server). The temporary copy changed only the EF provider,
connection string, and database creation call; controllers, Identity, views, validation,
authorization, and JavaScript endpoints were the delivered code.

31 checks passed:

- Home page loads with hero and featured available pets
- Public animal list shows available animals and hides adopted animals
- Server-side search + type + gender filtering
- Animal details page
- About page
- CSS, JavaScript, Bootstrap, and pet image static files return HTTP 200
- Anonymous visitor opening Admin dashboard is redirected to Login
- Register validation errors for invalid email, short password, and mismatched confirmation
- Register creates a normal User and signs in
- Profile shows the User role
- Normal User opening Admin dashboard receives Access Denied
- POST logout works and Profile is protected afterwards
- Wrong password is rejected
- Normal User login works
- Seeded Admin login redirects to the dashboard
- Dashboard counts are 8 total / 6 available / 2 adopted with seed data
- Admin list includes adopted animals
- Admin Create validation rejects age 99 and a non-HTTP/local image URL
- Admin Create adds an animal
- Admin Edit updates the animal and marks it adopted
- Adopted animal disappears from the public list
- AJAX ToggleAvailability marks it available again
- Animal reappears in the public list
- Delete confirmation page loads
- Admin Delete removes the animal
- Deleted animal no longer appears in Admin search

## Still to verify on the target Windows laptop

- SQL Server Express instance name matches `Server=.\SQLEXPRESS`
- First run creates `PawfectHomeDb` in SSMS
- Seeded Admin login works against that SQL Server database

## .NET 9 conversion check

After retargeting to `net9.0` and updating Identity/EF Core packages to 9.0.23:

- `dotnet build PawfectHome.sln` succeeded with 0 warnings and 0 errors using .NET SDK 9.0.321.
- `dotnet ef migrations has-pending-model-changes` reported no model changes since `InitialCreate`.
- The same 31 HTTP checks passed again from a fresh temporary SQLite copy running on .NET 9.
