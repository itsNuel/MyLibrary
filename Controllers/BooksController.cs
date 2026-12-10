using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLibrary.Data;
using MyLibrary.Models;

namespace MyLibrary.Controllers
{
    [Authorize(Roles = "Admin,Staff")]
    public class BooksController : Controller
    {
        /*   private static List<Book> _books = new List<Book>
           {
               new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Fiction", Price = 15.99 },
               new Book { Id = 2, Title = "1984", Author = "George Orwell", Genre = "Dystopian", Price = 12.50 }
           };  */

        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            return View(await _context.Books.ToListAsync());
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book newBook)
        {
            if (!ModelState.IsValid)
            {
                return View(newBook);
            }

            _context.Books.Add(newBook);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        /* [HttpPost]
        public IActionResult Create(Book newBook)
        {
            newBook.Id = _books.Count > 0 ? _books.Max(b => b.Id) + 1 : 1;
            _books.Add(newBook);
            return RedirectToAction("Index");
        } */


        /*   [HttpGet]
          public IActionResult Edit(int id)
          {
              Book? bookToEdit = null;
              foreach (var b in _books)
              {
                  if (b.Id == id)
                  {
                      bookToEdit = b;
                      break;
                  }
              }
              if (bookToEdit == null) return NotFound();
              return View(bookToEdit);
          } */
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }


        /*  [HttpPost]
         public IActionResult Edit(Book updatedBook)
         {
             foreach (var b in _books)
             {
                 if (b.Id == updatedBook.Id)
                 {
                     b.Title = updatedBook.Title;
                     b.Author = updatedBook.Author;
                     b.Genre = updatedBook.Genre;
                     b.Price = updatedBook.Price;
                     break;
                 }
             }
             return RedirectToAction("Index");
         } */

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Book updatedBook)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedBook);
            }

            var existingBook = await _context.Books.FindAsync(updatedBook.Id);

            if (existingBook == null)
            {
                return NotFound();
            }

            existingBook.Title = updatedBook.Title;
            existingBook.Author = updatedBook.Author;
            existingBook.Genre = updatedBook.Genre;
            existingBook.Price = updatedBook.Price;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        /* public IActionResult Delete(int id)
        {
            Book? bookToDelete = null;
            foreach (var b in _books)
            {
                if (b.Id == id)
                {
                    bookToDelete = b;
                    break;
                }
            }
            if (bookToDelete != null)
            {
                _books.Remove(bookToDelete);
            }
            return RedirectToAction("Index");
        } */
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            var hasBorrowings = await _context.Borrowings
                .AnyAsync(borrowing => borrowing.BookId == id);

            if (hasBorrowings)
            {
                TempData["ErrorMessage"] =
                    $"\"{book.Title}\" cannot be deleted because it has borrowing history.";

                return RedirectToAction(nameof(Index));
            }


            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}