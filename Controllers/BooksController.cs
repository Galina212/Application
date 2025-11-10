using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Application.Data;
using Application.Models;
using Microsoft.AspNetCore.Http;

namespace Application.Controllers
{
	public class BooksController : Controller
	{
		private readonly ApplicationDbContext _context;

		public BooksController(ApplicationDbContext context)
		{
			_context = context;
		}

		// 📘 СПИСЪК С КНИГИ + ТЪРСЕНЕ
		public async Task<IActionResult> Index(string searchTitle, string searchAuthor, string searchGenre)
		{
			// Запазваме текущите филтри, за да ги покажем в полетата
			ViewData["CurrentTitleFilter"] = searchTitle;
			ViewData["CurrentAuthorFilter"] = searchAuthor;
			ViewData["CurrentGenreFilter"] = searchGenre;

			var books = from b in _context.Books select b;

			if (!string.IsNullOrEmpty(searchTitle))
				books = books.Where(b => b.Title.Contains(searchTitle));

			if (!string.IsNullOrEmpty(searchAuthor))
				books = books.Where(b => b.Author.Contains(searchAuthor));

			if (!string.IsNullOrEmpty(searchGenre))
				books = books.Where(b => b.Genre.Contains(searchGenre));

			return View(await books.ToListAsync());
		}

		// 📖 ДЕТАЙЛИ
		public async Task<IActionResult> Details(int? id)
		{
			if (id == null)
				return NotFound();

			var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);
			if (book == null)
				return NotFound();

			return View(book);
		}

		// ➕ ДОБАВЯНЕ НА КНИГА (GET)
		public IActionResult Create()
		{
			return View();
		}

		// ➕ ДОБАВЯНЕ НА КНИГА (POST)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Book book, IFormFile? coverImageFile)
		{
			if (ModelState.IsValid)
			{
				try
				{
					//  Създаване на папка, ако не съществува
					var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
					if (!Directory.Exists(uploadsFolder))
						Directory.CreateDirectory(uploadsFolder);

					//  Ако е качено изображение — записваме го
					if (coverImageFile != null && coverImageFile.Length > 0)
					{
						var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(coverImageFile.FileName);
						var filePath = Path.Combine(uploadsFolder, uniqueFileName);

						using (var stream = new FileStream(filePath, FileMode.Create))
						{
							await coverImageFile.CopyToAsync(stream);
						}

						// 💾 Записваме пътя до файла
						book.CoverImage = "/images/" + uniqueFileName;
					}

					_context.Add(book);
					await _context.SaveChangesAsync();

					TempData["SuccessMessage"] = "✅ Книгата е добавена успешно!";
					return RedirectToAction(nameof(Index));
				}
				catch (Exception ex)
				{
					TempData["ErrorMessage"] = "⚠️ Възникна грешка при добавянето: " + ex.Message;
				}
			}

			return View(book);
		}

		//  РЕДАКТИРАНЕ НА КНИГА (GET)
		public async Task<IActionResult> Edit(int? id)
		{
			if (id == null)
				return NotFound();

			var book = await _context.Books.FindAsync(id);
			if (book == null)
				return NotFound();

			return View(book);
		}

		//  РЕДАКТИРАНЕ НА КНИГА (POST)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Book book, IFormFile? coverImageFile)
		{
			if (id != book.Id)
				return NotFound();

			if (ModelState.IsValid)
			{
				try
				{
					//  Ако потребителят качи нова снимка — записваме новата
					if (coverImageFile != null && coverImageFile.Length > 0)
					{
						var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

						if (!Directory.Exists(uploadsFolder))
							Directory.CreateDirectory(uploadsFolder);

						var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(coverImageFile.FileName);
						var filePath = Path.Combine(uploadsFolder, uniqueFileName);

						using (var stream = new FileStream(filePath, FileMode.Create))
						{
							await coverImageFile.CopyToAsync(stream);
						}

						book.CoverImage = "/images/" + uniqueFileName;
					}

					_context.Update(book);
					await _context.SaveChangesAsync();

					TempData["SuccessMessage"] = "✅ Промените са запазени успешно!";
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!BookExists(book.Id))
						return NotFound();
					else
						throw;
				}

				return RedirectToAction(nameof(Index));
			}

			return View(book);
		}

		//  ИЗТРИВАНЕ НА КНИГА (GET)
		public async Task<IActionResult> Delete(int? id)
		{
			if (id == null)
				return NotFound();

			var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);
			if (book == null)
				return NotFound();

			return View(book);
		}

		//  ИЗТРИВАНЕ НА КНИГА (POST)
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var book = await _context.Books.FindAsync(id);
			if (book != null)
			{
				// 🧹 Изтриване и на файла от wwwroot/images
				if (!string.IsNullOrEmpty(book.CoverImage))
				{
					var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.CoverImage.TrimStart('/'));
					if (System.IO.File.Exists(imagePath))
						System.IO.File.Delete(imagePath);
				}

				_context.Books.Remove(book);
				await _context.SaveChangesAsync();
				TempData["SuccessMessage"] = "🗑️ Книгата беше изтрита успешно.";
			}

			return RedirectToAction(nameof(Index));
		}

		private bool BookExists(int id)
		{
			return _context.Books.Any(e => e.Id == id);
		}
	}
}
