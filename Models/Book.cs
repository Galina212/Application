using System.ComponentModel.DataAnnotations;

namespace Application.Models
{
	public class Book
	{
		public int Id { get; set; }

		// 📘 Заглавие на книгата
		[Required(ErrorMessage = "Въведете заглавие")]
		[Display(Name = "Заглавие")]
		public string? Title { get; set; }

		// ✍ Автор
		[Required(ErrorMessage = "Въведете автор")]
		[Display(Name = "Автор")]
		public string? Author { get; set; }

		//  Жанр
		[Display(Name = "Жанр")]
		public string? Genre { get; set; }

		//  Година на издаване
		[Range(1800, 2100, ErrorMessage = "Годината трябва да е между 1800 и 2100")]
		[Display(Name = "Година на издаване")]
		public int Year { get; set; }

		//  Изображение на корица (ще се пази път до файла)
		[Display(Name = "Изображение на корица")]
		public string? CoverImage { get; set; }

		//  Налични копия (използва се при заемане)
		[Range(0, 100, ErrorMessage = "Броят на копията трябва да е между 0 и 100")]
		[Display(Name = "Налични копия")]
		public int AvailableCopies { get; set; } = 1;
	}
}
