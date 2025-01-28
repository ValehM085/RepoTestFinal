using AutoMapper;
using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.BigSlider;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
	public class BigSliderService : IBigSliderService
	{
		private readonly IBigSliderRepository _repo;
		private readonly IFileService _fileService;
		private readonly IMapper _mapper;

		public BigSliderService(IBigSliderRepository repo,
			                    IFileService fileService,
							IMapper mapper)
		{
			_mapper = mapper;
			_repo = repo;
			_fileService = fileService;
		}
		public async Task<DataOperationResponse> CreateAsync(BigSliderCreateDto bigSlider)
		{
			var result = _mapper.Map<BigSlider>(bigSlider);
			if (!_fileService.IsValidBigSliderImageFormat(bigSlider.UploadImage))
			{
				return new DataOperationResponse
				{
					Success = false,
					Message = "Invalid Image Format"
				};
			}

			string imageName = Guid.NewGuid().ToString() + "-" + bigSlider.UploadImage.FileName;
			await _fileService.UploadImageAsync(bigSlider.UploadImage, imageName);
			result.Image = imageName;
            await _repo.CreateAsync(result);

            return new DataOperationResponse
			{
				Success = true,
				Message = "Successfully Created"
			};
		}

		public async Task<DataOperationResponse> DeleteAsync(int id)
		{
			await _repo.DeleteAsync(id);
			return new DataOperationResponse
			{
				Success = true,
				Message = "Successfully Deleted"
			};
		}

		public async Task<DataOperationResponse> EditAsync(int id, BigSliderEditDto bigSlider)
		{
			var data = await _repo.GetByIdAsync(id);
			if(bigSlider.Title == null) bigSlider.Title = data.Title;
			if(bigSlider.Description == null) bigSlider.Description = data.Description;

			_mapper.Map(bigSlider, data);

			if(bigSlider.UploadImage != null)
			{

				if (!_fileService.IsValidBigSliderImageFormat(bigSlider.UploadImage))
				{
					return new DataOperationResponse
					{
						Success = false,
						Message = "Invalid Image Format"
					};
				}
				_fileService.DeleteImageAsync(data.Image);

				string imageName = Guid.NewGuid().ToString() + "-" + bigSlider.UploadImage.FileName;
				await _fileService.UploadImageAsync(bigSlider.UploadImage, imageName);
				data.Image = imageName;
			}

			await _repo.EditAsync(data);
			return new DataOperationResponse
			{
				Success = true,
				Message = "Successfully Updated"
			};
		}

		public async Task<IEnumerable<BigSliderDto>> GetAllAsync()
		{
			return _mapper.Map<IEnumerable<BigSliderDto>>(await _repo.GetAllAsync());
		}

		public async Task<BigSliderDto> GetByIdAsync(int id)
		{
			return _mapper.Map<BigSliderDto>(await _repo.GetByIdAsync(id));
		}
	}
}
