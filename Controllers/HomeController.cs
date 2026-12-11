using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLibrary.Data;
using MyLibrary.Models;
using MyLibrary.ViewModels;

namespace MyLibrary.Controllers;

public class HomeController : Controller
{
    private readonly LibraryContext _context;

    public HomeController(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Visitors (and accounts without a library role) see the public welcome page.
        if (!User.IsInRole("Admin") && !User.IsInRole("Staff"))
        {
            return View("Welcome");
        }

        var model = new DashboardViewModel
        {
            TotalBooks = await _context.Books.CountAsync(),
            TotalStudents = await _context.Students.CountAsync(),
            TotalBorrowings = await _context.Borrowings.CountAsync(),

            BorrowedBooks = await _context.Borrowings
                .Where(borrowing => borrowing.ReturnDate == null)
                .Select(borrowing => borrowing.BookId)
                .Distinct()
                .CountAsync(),

            RecentBorrowings = await _context.Borrowings
                .OrderByDescending(borrowing => borrowing.BorrowDate)
                .Take(5)
                .Select(borrowing => new RecentBorrowingItem
                {
                    StudentName = borrowing.Student.FirstName + " " + borrowing.Student.LastName,
                    BookTitle = borrowing.Book.Title,
                    BorrowDate = borrowing.BorrowDate,
                    ReturnDate = borrowing.ReturnDate
                })
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}