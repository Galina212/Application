using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Application.Data;
using Application.Models;

namespace Application.Controllers
{
	public class BorrowingsController : Controller
	{
		private readonly ApplicationDbContext _context;

		public BorrowingsController(ApplicationDbContext context)
		{
			_context = context;
		}

		// 📋 Списък със заемания
		public async Task<IActionResult> Index()
		{
			var borrowings = _context.Borrowings
				.Include(b => b.Book)
				.Include(b => b.Reader);

			return View(await borrowings.ToListAsync());
		}

		// ➕ Създаване на ново заемане
		public IActionResult Create()
		{
			ViewData["BookId"] = new SelectList(_context.Books, "Id", "Title");
			ViewData["ReaderId"] = new SelectList(_context.Readers, "Id", "Name");
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind("BookId,ReaderId,BorrowDate,ReturnDate")] Borrowing borrowing)
		{
			if (ModelState.IsValid)
			{
				// Намаляване на броя налични копия на книгата
				var book = await _context.Books.FindAsync(borrowing.BookId);
				if (book != null && book.AvailableCopies > 0)
				{
					book.AvailableCopies--;
					_context.Add(borrowing);
					await _context.SaveChangesAsync();
					return RedirectToAction(nameof(Index));
				}
				else
				{
					ModelState.AddModelError("", "Няма налични копия на тази книга.");
				}
			}

			ViewData["BookId"] = new SelectList(_context.Books, "Id", "Title", borrowing.BookId);
			ViewData["ReaderId"] = new SelectList(_context.Readers, "Id", "Name", borrowing.ReaderId);
			return View(borrowing);
		}

		// 📘 Връщане на книга
		public async Task<IActionResult> Return(int? id)
		{
			if (id == null)
				return NotFound();

			var borrowing = await _context.Borrowings
				.Include(b => b.Book)
				.Include(b => b.Reader)
				.FirstOrDefaultAsync(m => m.Id == id);

			if (borrowing == null)
				return NotFound();

			return View(borrowing);
		}

		[HttpPost, ActionName("Return")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> ReturnConfirmed(int id)
		{
			var borrowing = await _context.Borrowings
				.Include(b => b.Book)
				.FirstOrDefaultAsync(b => b.Id == id);

			if (borrowing != null)
			{
				// Отбелязваме връщане и освобождаваме копие
				borrowing.ReturnDate = DateTime.Now;

				if (borrowing.Book != null)
					borrowing.Book.AvailableCopies++;

				_context.Update(borrowing);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction(nameof(Index));
		}
	}
}
