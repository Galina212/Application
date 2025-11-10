using Application.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
			: base(options)
		{
		}

		// 📚 Таблица с книги
		public DbSet<Book> Books { get; set; }

		// 👤 Таблица с читатели
		public DbSet<Reader> Readers { get; set; }

		// 🔄 Таблица със заемания
		public DbSet<Borrowing> Borrowings { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// 📖 Връзка: една книга може да участва в много заемания
			modelBuilder.Entity<Borrowing>()
				.HasOne(b => b.Book)
				.WithMany() // (ако не искаш обратно свойство в Book)
				.HasForeignKey(b => b.BookId)
				.OnDelete(DeleteBehavior.Restrict);

			// 👥 Връзка: един читател може да има много заемания
			modelBuilder.Entity<Borrowing>()
				.HasOne(b => b.Reader)
				.WithMany(r => r.Borrowings) // навигационно свойство от Reader
				.HasForeignKey(b => b.ReaderId)
				.OnDelete(DeleteBehavior.Cascade);
		}
	}
}
