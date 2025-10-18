using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IRepositories;
using Domain.Models;
using Infrastructure.DbContextFolder;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class BranchRepository : IRepository<BankBranch>

    {
        private readonly BankDbContext _context;
        public BranchRepository(BankDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(BankBranch entity)
        {
            await _context.BankBranches.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(BankBranch entity)
        {
            _context.BankBranches.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BankBranch>> GetAllAsync()
        {
            return await _context.BankBranches.ToListAsync();
        }

        public async Task<BankBranch?> GetByIdAsync(int id)
        {
            return await _context.BankBranches.FindAsync(id);

        }

        public async Task UpdateAsync(BankBranch entity)
        {
            _context.BankBranches.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
