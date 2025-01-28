using Microsoft.AspNetCore.Http;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface IExcelTransferService
    {
        Task ImportBrandsFromExcelAsync(IFormFile excel);
        Task ImportColorsFromExcelAsync(IFormFile excel);
    }
}
