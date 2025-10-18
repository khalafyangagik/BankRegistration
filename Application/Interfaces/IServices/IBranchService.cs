using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.IServices
{
    public interface IBranchService
    {
        Task<List<BankBranch>> GetAllAsync();
        Task<BankBranch?> GetByIdAsync(int id);
        Task AddAsync(BankBranch branch);
        Task UpdateAsync(BankBranch branch);
        Task DeleteAsync(BankBranch branch);
    }
}
