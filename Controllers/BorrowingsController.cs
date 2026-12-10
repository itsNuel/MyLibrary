using Microsoft.AspNetCore.Authorization;
using MyLibrary.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLibrary.Data;

namespace MyLibrary.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    public class BorrowingsController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowingsController(LibraryContext context)
        {
            _context = context;
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var borrowing = await _context.Borrowings.FindAsync(id);

            if (borrowing == null)
            {
                return NotFound();
            }

            if (borrowing.ReturnDate == null)
            {
                borrowing.ReturnDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadOptions();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Borrowing borrowing)
        {
            if (!await _context.Students.AnyAsync(student => student.StudentId == borrowing.StudentId))
            {
                ModelState.AddModelError(nameof(borrowing.StudentId), "Select a valid student.");
            }

            if (!await _context.Books.AnyAsync(book => book.Id == borrowing.BookId))
            {
                ModelState.AddModelError(nameof(borrowing.BookId), "Select a valid book.");
            }

            if (!ModelState.IsValid)
            {
                await LoadOptions();
                return View(borrowing);
            }

            borrowing.BorrowDate = DateTime.Now;
            _context.Borrowings.Add(borrowing);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        private async Task LoadOptions()
        {
            var students = await _context.Students
                .Select(student => new
                {
                    student.StudentId,
                    Name = student.FirstName + " " + student.LastName
                })
                .ToListAsync();

            ViewBag.StudentId = new SelectList(students, "StudentId", "Name");

            var books = await _context.Books
                .Select(book => new { book.Id, book.Title })
                .ToListAsync();

            ViewBag.BookId = new SelectList(books, "Id", "Title");
        }

        public async Task<IActionResult> Index()
        {
            var borrowings = await _context.Borrowings
                .Include(borrowing => borrowing.Student)
                .Include(borrowing => borrowing.Book)
                .ToListAsync();

            return View(borrowings);
        }
    }
}