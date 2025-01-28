using Microsoft.AspNetCore.Http;

namespace Service.Services.Interfaces
{
    public interface IFileService
    {
        Task UploadImageAsync(IFormFile image, string imageName);
        public void DeleteImageAsync(string imageName);
        public bool IsValidImageFormat(IFormFile file);
		public bool IsValidBigSliderImageFormat(IFormFile file);

	}
}
