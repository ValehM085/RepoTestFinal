using Microsoft.AspNetCore.Http;

namespace Service.Helpers.DTOs.BigSlider
{
	public class BigSliderCreateDto
	{
		public string Title { get; set; }
		public string Description { get; set; }
		public int CategoryId { get; set; }
		public IFormFile UploadImage { get; set; }
	}
}
