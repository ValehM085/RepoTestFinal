using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Tag;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _repo;
        private readonly IMapper _mapper;

        public TagService(ITagRepository repo,
                            IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<DataOperationResponse> CreateAsync(TagCreateDto tag)
        {
            var hasData = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == tag.Name.ToLower().Trim());
            if (hasData) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            var result = _mapper.Map<Tag>(tag);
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

        public async Task<DataOperationResponse> EditAsync(int id, TagEditDto tag)
        {
            var data = await _repo.GetByIdAsync(id);
            var hasData = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == tag.Name.ToLower().Trim());
            if (hasData)
                throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            _mapper.Map(tag, data);

            await _repo.EditAsync(data);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<TagDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<TagDto>>(await _repo.GetAllAsync());
        }

        public async Task<TagDto> GetByIdAsync(int id)
        {
            return _mapper.Map<TagDto>(await _repo.GetByIdAsync(id));
        }
    }
}
