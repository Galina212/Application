using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Models
{
	public class Borrowing
	{
		public int Id { get; set; }

		[Display(Name = "Дата на заемане")]
		public DateTime BorrowDate { get; set; }

		[Display(Name = "Дата на връщане")]
		public DateTime? ReturnDate { get; set; }

		// 🔹 Връзка към Book
		[Display(Name = "Книга")]
		public int BookId { get; set; }

		[ForeignKey("BookId")]
		public Book? Book { get; set; }

		// 🔹 Връзка към Reader
		[Display(Name = "Читател")]
		public int ReaderId { get; set; }

		[ForeignKey("ReaderId")]
		public Reader? Reader { get; set; }
	}
}
