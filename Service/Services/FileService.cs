using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Service.Services.Interfaces;
using System.Drawing;

namespace Service.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void DeleteImageAsync(string imageName)
        {
            string path = Path.Combine(_env.WebRootPath,"images", imageName);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

		public bool IsValidBigSliderImageFormat(IFormFile file)
		{
			var validExtensions = new[] { ".jpg", ".jpeg", ".png" };
			var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

			if (!validExtensions.Contains(fileExtension))
				return false;

			try
			{
				using (var stream = file.OpenReadStream())
				using (var image = Image.FromStream(stream))
				{
					return image.Width == 1450 && image.Height == 750;
				}
			}
			catch
			{
				return false;
			}
		}

		public bool IsValidImageFormat(IFormFile file)
        {
            var validExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!validExtensions.Contains(fileExtension))
                return false;

            try
            {
                using (var stream = file.OpenReadStream())
                using (var image = Image.FromStream(stream))
                {
                    return image.Width == 400 && image.Height == 400;
                }
            }
            catch
            {
                return false;
            }
        }


        public async Task UploadImageAsync(IFormFile image,string imageName)
        {
            string path = Path.Combine(_env.WebRootPath, "images", imageName);
            using (FileStream stream = new FileStream(path,FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }
        }

        
    }
}
