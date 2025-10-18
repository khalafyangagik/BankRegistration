using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Domain.Models;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System.Text.Json;


namespace Application.Services
{
    public class BranchService : IBranchService
    {
        private readonly IRepository<BankBranch> _repository;
        private readonly IDistributedCache _cache;
        private readonly string cacheKey = "BranchesList";

        public BranchService(IRepository<BankBranch> repository, IDistributedCache cache)
        {
             _repository = repository;
            _cache = cache;
        }
        public async Task AddAsync(BankBranch branch)
        {
            await _repository.AddAsync(branch);
        }

        public async Task DeleteAsync(BankBranch branch)
        {
            await _repository.DeleteAsync(branch);
        }

        public async Task<List<BankBranch>> GetAllAsync()
        {
            var cachedBranches = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedBranches))
            {
                return JsonConvert.DeserializeObject<List<BankBranch>>(cachedBranches);
            }

            // 2. Եթե cache չկա → DB կանչ
            var branches = await _repository.GetAllAsync();

            // 3. Cache-ում պահել
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) // 1 ժամ TTL
            };
            await _cache.SetStringAsync(cacheKey, JsonConvert.SerializeObject(branches), options);

            return branches;
        }        

        public async Task<BankBranch?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(BankBranch branch)
        {
            await _repository.UpdateAsync(branch);
        }
    }
}
