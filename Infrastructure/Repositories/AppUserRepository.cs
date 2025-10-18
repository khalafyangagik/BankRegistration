using Application.Interfaces.IRepositories;
using Domain.Models.Bank.Core.Entities;
using Infrastructure.DbContextFolder;
using Microsoft.EntityFrameworkCore;

public class AppUserRepository : IRepository<AppUser>
{
    private readonly BankDbContext _context;
    public AppUserRepository(BankDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AppUser entity)
    {
        await _context.Users.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(AppUser entity)
    {
        _context.Users.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AppUser>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<AppUser?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task UpdateAsync(AppUser entity)
    {
        _context.Users.Update(entity);
        await _context.SaveChangesAsync();
    }
}

