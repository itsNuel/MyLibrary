# MyLibrary – Library Management System

A web application for library staff to manage books and students, record borrowings and returns, and see the library's status at a glance.

**Live demo:** https://mylibrary-uw0z.onrender.com

> Hosted on Render's free plan: the first visit after a period of inactivity can take up to a minute while the service wakes up, and the database resets to sample data whenever the service restarts.

Built for the **SODV3201 – Web Programming Foundation** final project.

## Features

- **Dashboard** with live counts (total, available and borrowed books, students) and the five most recent borrowings
- **Books and Students** – full create, read, update and delete (admin), searchable and sortable tables
- **Borrowings** – record a borrowing (only available books are offered), mark books as returned, filter by status
- **Roles** – *Admin* manages the catalogue and students; *Staff* can view records and handle borrowings
- **User profiles** – update name, email and phone number, change password
- **Google login** for existing accounts, linked by email
- **Responsive layout** – works on phones, tablets and desktops

## Tech stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Data | Entity Framework Core 10 with SQLite, code-first migrations |
| Authentication | ASP.NET Core Identity, Google OAuth |
| Front end | Razor views, Bootstrap 5, jQuery, jQuery Validation |
| Plugins | jQuery DataTables, BootBox.js |
| Hosting | Docker on Render |

## Project requirements

| Requirement | Where it is implemented |
|---|---|
| Actions and routes | Conventional route `{controller=Home}/{action=Index}/{id?}` in `Program.cs`; separate GET/POST actions in every controller |
| View Models | `ViewModels/` – `BorrowingFormViewModel`, `DashboardViewModel`, `ProfileViewModel`, `ChangePasswordViewModel`, `LoginViewModel` |
| EF Core database (OOP) | `Models/` entities, `Data/LibraryContext.cs` (inherits `IdentityDbContext`), Fluent API relationships with restricted deletes, `Migrations/` |
| Razor views to add and edit | `Views/Books`, `Views/Students`, `Views/Borrowings`, `Views/Profile` with Tag Helpers |
| Data Annotations and server-side validation | `[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`, `[Phone]`, `[Compare]` checked with `ModelState.IsValid`, plus business rules (a borrowed book cannot be borrowed again, a book with history cannot be deleted, emails are unique) |
| Client-side validation | jQuery Unobtrusive Validation via `_ValidationScriptsPartial` |
| CSRF protection | `[ValidateAntiForgeryToken]` on every POST action; forms send the anti-forgery token automatically |
| jQuery DataTables | Applied to every table with the `js-datatable` class in `wwwroot/js/site.js` |
| jQuery BootBox | Confirmation dialogs for deleting and returning, via `data-confirm` attributes in `site.js` |
| Login and authentication | ASP.NET Core Identity, `AccountController` |
| Authorization and roles | `[Authorize(Roles = "Admin,Staff")]` on controllers, `[Authorize(Roles = "Admin")]` on create/edit/delete; role-aware navigation and buttons |
| Third-party authentication | Google login in `AccountController.ExternalLogin` / `ExternalLoginCallback` |
| User data and profiles | `ApplicationUser` (first and last name), `ProfileController`, custom claims factory in `Services/` |
| Navigation, layout, responsiveness | `Views/Shared/_Layout.cshtml`, active-page highlighting, Bootstrap grid, horizontally scrolling tables on small screens |
| Deployment | `Dockerfile`, hosted on Render (see below) |

## Security

- Passwords stored as hashes by ASP.NET Core Identity
- Anti-forgery tokens on all forms that change data
- Protection against over-posting (View Models and explicit property binding)
- Local-only redirects after login to prevent open redirects
- User-supplied text inserted into dialogs as text, not HTML, to prevent XSS
- Secrets kept in User Secrets locally and environment variables in production – never in source control

## Running locally

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

1. Clone the repository:
   ```bash
   git clone https://github.com/itsNuel/MyLibrary.git
   cd MyLibrary
   ```
2. Set passwords for the seeded admin and staff accounts (at least 6 characters with an uppercase letter, a lowercase letter, a digit and a symbol):
   ```bash
   dotnet user-secrets set "SeedUsers:Admin:Password" "<admin password>"
   dotnet user-secrets set "SeedUsers:Staff:Password" "<staff password>"
   ```
3. *(Optional)* Enable Google login with your own OAuth client, using the redirect URI `https://localhost:7024/signin-google`:
   ```bash
   dotnet user-secrets set "Authentication:Google:ClientId" "<client id>"
   dotnet user-secrets set "Authentication:Google:ClientSecret" "<client secret>"
   ```
4. Run the app:
   ```bash
   dotnet run --launch-profile https
   ```
5. Open https://localhost:7024 and log in as `admin` or `staff`.

The SQLite database is created and migrated automatically on first run, and sample books and students are added when the tables are empty.

## Deployment

The app runs in a Docker container on Render. On startup it applies database migrations, creates the roles, and creates the admin and staff accounts from environment variables.

| Environment variable | Purpose |
|---|---|
| `SeedUsers__Admin__Password`, `SeedUsers__Staff__Password` | Passwords for the seeded accounts |
| `SeedUsers__Admin__Email`, `SeedUsers__Staff__Email` | *(Optional)* emails for the seeded accounts, used to link Google logins |
| `Authentication__Google__ClientId`, `Authentication__Google__ClientSecret` | Google OAuth credentials |
| `PORT` | `8080`, the port the container listens on |

## Author

**itsNuel** – [GitHub](https://github.com/itsNuel)