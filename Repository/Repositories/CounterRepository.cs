using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;

namespace Repository.Repositories
{
    public class CounterRepository : BaseRepository<Counter>, ICounterRepository
    {
        private readonly AppDbContext _context;
        public CounterRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<string> GenerateOrderCodeAsync()
        {
            var invoiceCounter = await _context.Counters.FirstOrDefaultAsync(x => x.Name == "Invoice");
            var prefix = invoiceCounter.AddStart;

            var counterValuePadded = invoiceCounter.CounterValue.ToString().PadLeft(5, '0');

            var suffix = invoiceCounter.AddEnd ?? string.Empty;

            invoiceCounter.CounterValue += 1;

            _context.Update(invoiceCounter);
            await _context.SaveChangesAsync();

            return $"{prefix}{counterValuePadded}{suffix}";
        }

        public async Task<string> GenerateStockCodeAsync()
        {
            var productCounter = await _context.Counters.FirstOrDefaultAsync(x => x.Name == "Product");
            var prefix = productCounter.AddStart;

            var counterValuePadded = productCounter.CounterValue.ToString().PadLeft(5, '0');

            var suffix = productCounter.AddEnd ?? string.Empty;

            productCounter.CounterValue += 1;

            _context.Update(productCounter);
            await _context.SaveChangesAsync();

            return $"{prefix}{counterValuePadded}{suffix}";
        }

        public async Task<Counter> GetByNameAsync(string name)
        {
            var data = await _context.Counters.FirstOrDefaultAsync(x=> x.Name.ToLower() == name.ToLower())
                ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            return data;
        }
    }
}
