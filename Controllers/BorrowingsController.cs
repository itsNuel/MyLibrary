using Microsoft.AspNetCore.Authorization;
using MyLibrary.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLibrary.ViewModels;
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
            var model = new BorrowingFormViewModel();
            await LoadOptionsAsync(model);
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowingFormViewModel model)
        {
            if (model.StudentId != null &&
                !await _context.Students.AnyAsync(student => student.StudentId == model.StudentId))
            {
                ModelState.AddModelError(nameof(model.StudentId), "Select a valid student.");
            }

            if (model.BookId != null)
            {
                if (!await _context.Books.AnyAsync(book => book.Id == model.BookId))
                {
                    ModelState.AddModelError(nameof(model.BookId), "Select a valid book.");
                }
                else if (await _context.Borrowings.AnyAsync(borrowing =>
                    borrowing.BookId == model.BookId && borrowing.ReturnDate == null))
                {
                    ModelState.AddModelError(nameof(model.BookId),
                        "This book is already borrowed and has not been returned yet.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadOptionsAsync(model);
                return View(model);
            }

            var borrowing = new Borrowing
            {
                StudentId = model.StudentId!.Value,
                BookId = model.BookId!.Value,
                BorrowDate = DateTime.Now
            };

            _context.Borrowings.Add(borrowing);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        private async Task LoadOptionsAsync(BorrowingFormViewModel model)
        {
            model.Students = await _context.Students
                .OrderBy(student => student.LastName)
                .ThenBy(student => student.FirstName)
                .Select(student => new SelectListItem
                {
                    Value = student.StudentId.ToString(),
                    Text = student.FirstName + " " + student.LastName
                })
                .ToListAsync();

            model.Books = await _context.Books
                .Where(book => !_context.Borrowings.Any(borrowing =>
                    borrowing.BookId == book.Id && borrowing.ReturnDate == null))
                .OrderBy(book => book.Title)
                .Select(book => new SelectListItem
                {
                    Value = book.Id.ToString(),
                    Text = book.Title
                })
                .ToListAsync();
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