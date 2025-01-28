using Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Repository.Data;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Brand;
using Service.Helpers.DTOs.Color;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class ExcelTransferService : IExcelTransferService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IBrandService _brandService;
        private readonly IColorService _colorService;

        public ExcelTransferService(IWebHostEnvironment env,
                                    IBrandService brandService,
                                    IColorService colorService)
        {
            _env = env;
            _brandService = brandService;
            _colorService = colorService;
        }
        public async Task ImportBrandsFromExcelAsync(IFormFile excel)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            if (excel == null || excel.Length == 0)
            {
                throw new InvalidOperationException("No file uploaded.");
            }

            string fileExtension = Path.GetExtension(excel.FileName).ToLower();
            if (fileExtension != ".xls" && fileExtension != ".xlsx")
            {
                throw new InvalidOperationException("The uploaded file is not a valid Excel file.");
            }

            string uploadsFolderPath = Path.Combine(_env.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolderPath))
            {
                Directory.CreateDirectory(uploadsFolderPath);
            }

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(excel.FileName);
            var excelPath = Path.Combine(uploadsFolderPath, fileName);

            using (FileStream stream = new FileStream(excelPath, FileMode.Create))
            {
                await excel.CopyToAsync(stream);
            }

            using (var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    do
                    {
                        while (reader.Read())
                        {
                            await _brandService.CreateAsync(new BrandCreateDto
                            {
                                Name = reader.GetValue(0).ToString(),
                            });
                        }
                    } while (reader.NextResult());
                }
            }
        }

        public async Task ImportColorsFromExcelAsync(IFormFile excel)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            if (excel == null || excel.Length == 0)
            {
                throw new InvalidOperationException("No file uploaded.");
            }

            string fileExtension = Path.GetExtension(excel.FileName).ToLower();
            if (fileExtension != ".xls" && fileExtension != ".xlsx")
            {
                throw new InvalidOperationException("The uploaded file is not a valid Excel file.");
            }

            string uploadsFolderPath = Path.Combine(_env.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolderPath))
            {
                Directory.CreateDirectory(uploadsFolderPath);
            }

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(excel.FileName);
            var excelPath = Path.Combine(uploadsFolderPath, fileName);

            using (FileStream stream = new FileStream(excelPath, FileMode.Create))
            {
                await excel.CopyToAsync(stream);
            }

            using (var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    do
                    {
                        while (reader.Read())
                        {
                            await _colorService.CreateAsync(new ColorCreateDto
                            {
                                Name = reader.GetValue(0).ToString(),
                                Code = reader.GetValue(1).ToString(),
                            });
                        }
                    } while (reader.NextResult());
                }
            }
        }
    }
}
