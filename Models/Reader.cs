using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Application.Models
{
	public class Reader
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "Въведете име")]
		[Display(Name = "Име на читателя")]
		public string? Name { get; set; }

		[Required(ErrorMessage = "Въведете имейл адрес")]
		[EmailAddress(ErrorMessage = "Невалиден имейл адрес")]
		[Display(Name = "Имейл адрес")]
		public string Email { get; set; } = string.Empty;

		[Display(Name = "Заета книга (ако има)")]
		public string? BorrowedBook { get; set; }

		[Display(Name = "Заемания")]
		public ICollection<Borrowing>? Borrowings { get; set; }
	}
}
