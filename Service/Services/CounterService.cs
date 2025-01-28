using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Category;
using Service.Helpers.DTOs.Counter;
using Service.Helpers.Responses;
using Service.Services.Interfaces;
using System.Diagnostics.Metrics;

namespace Service.Services
{
    public class CounterService : ICounterService
    {
        private readonly ICounterRepository _repo;
        private readonly IMapper _mapper;

        public CounterService(ICounterRepository repo,
                            IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }
        public async Task<DataOperationResponse> CreateAsync(CounterCreateDto counter)
        {
            bool checkThree = false;
            var checkOne = await _repo.CheckDataWithExpression(x => x.Name.ToLower().Trim() == counter.Name.ToLower().Trim());
            var checkTwo = await _repo.CheckDataWithExpression(x => x.AddStart.ToLower().Trim() == counter.AddStart.ToLower().Trim());
            if (counter.AddEnd != "")
            {
                checkThree = await _repo.CheckDataWithExpression(x => x.AddEnd.ToLower().Trim() == counter.AddEnd.ToLower().Trim());
            }
            if (checkOne || checkTwo || checkThree) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            var result = _mapper.Map<Counter>(counter);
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

        public async Task<DataOperationResponse> EditAsync(int id, CounterEditDto counter)
        {
            var data = await _repo.GetByIdAsync(id);
            if(counter.AddStart== null) counter.AddStart = data.AddStart;
            if(counter.CounterValue == 0) counter.CounterValue = data.CounterValue;
            if(counter.Step == 0) counter.Step = data.Step;

            _mapper.Map(counter, data);
            if(counter.AddEnd == null) data.AddEnd = string.Empty;
            await _repo.EditAsync(data);
            return new DataOperationResponse
            {
                Success = true,
                Message = "Successfully Updated"
            };
        }

        public async Task<IEnumerable<CounterDto>> GetAllAsync()
        {
            return _mapper.Map<IEnumerable<CounterDto>>(await _repo.GetAllAsync());
        }

        public async Task<CounterDto> GetByIdAsync(int id)
        {
            return _mapper.Map<CounterDto>(await _repo.GetByIdAsync(id));
        }
    }
}
