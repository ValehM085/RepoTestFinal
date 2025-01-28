using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Size;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class SizeService : ISizeService
    {
        private readonly ISizeRepository _repo;
        private readonly IMapper _mapper;

        public SizeService(ISizeRepository repo,
                            IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<DataOperationResponse> CreateAsync(SizeCreateDto size)
        {
            var hasData = await _repo.CheckDataWithExpression(x => x.Value.ToLower().Trim() == size.Value.ToLower().Trim());
            if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            var result = _mapper.Map<Size>(size);
            await _repo.CreateAsync(result);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Created"
            };
        }

        public async Task<DataOperationResponse> DeleteAsync(int id)
        {
            var checkProduct = await _repo.CheckProducts(id);
            if (checkProduct)
            {
                return new DataOperationResponse
                {
                    Success = false,
                    Message = "There are products associated with this size, delete them first."
                };
            }
            await _repo.DeleteAsync(id);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Deleted"
            };
        }

        public async Task<DataOperationResponse> EditAsync(int id, SizeEditDto size)
        {
            var data = await _repo.GetByIdAsync(id);
            var hasData = await _repo.CheckDataWithExpression(x => x.Value.ToLower().Trim() == size.Value.ToLower().Trim());
            if (hasData)
                throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            _mapper.Map(size, data);

            await _repo.EditAsync(data);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<SizeDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<SizeDto>>(await _repo.GetAllAsync());
        }

        public async Task<SizeDto> GetByIdAsync(int id)
        {
            return _mapper.Map<SizeDto>(await _repo.GetByIdAsync(id));
        }
    }
}
