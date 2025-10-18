using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IRepositories;
using Domain.Models;
using global::Infrastructure.DbContextFolder;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories
{
 

    namespace Infrastructure.Repositories
    {
        public class EmployeeRepository : IRepository<Employee>, IEmployeeRepository
        {
            private readonly BankDbContext _context;

            public EmployeeRepository(BankDbContext context)
            {
                _context = context;
            }

            public async Task AddAsync(Employee entity)
            {
                await _context.Employees.AddAsync(entity);
                await _context.SaveChangesAsync();
            }

            public async Task DeleteAsync(Employee entity)
            {
                _context.Employees.Remove(entity);
                await _context.SaveChangesAsync();
            }

            public async Task<List<Employee>> GetAllAsync()
            {
                return await _context.Employees
                    .Include(e => e.AppUser)          // բերում ա login ինֆոն (username, email …)
                    .Include(e => e.Branch)           // բերում ա աշխատողի մասնաճյուղը
                    .Include(e => e.Appointments)     // բերում ա աշխատողի գրանցված բոլոր Appointment-ները
                        .ThenInclude(a => a.Customer) // Appointment-ի մեջ բերում ա նաև Customer
                            .ThenInclude(c => c.AppUser) // Customer-ի user info-ն
                    .ToListAsync();
            }

            public async Task<int?> GetAvailableEmployeeId(int branchId, DateTime time)
            {
                var employee = await _context.Employees
                    .Where(e => e.BranchId == branchId)
                    .ToListAsync();

                foreach (var employe in employee)
                {
                    bool isBusy = await _context.Appointments.AnyAsync(a => a.EmployeeId == employe.Id &&
                    a.StartTime <= time && a.EndTime > time);


                    if (!isBusy)
                    {
                        return employe.Id;
                    }
                }
                return null;
            }

            public async Task<Employee?> GetByIdAsync(int id)
            {
                return await _context.Employees
                    .Include(e => e.AppUser)
                    .Include(e => e.Branch)
                    .Include(e => e.Appointments)
                        .ThenInclude(a => a.Customer)
                            .ThenInclude(c => c.AppUser)
                    .FirstOrDefaultAsync(e => e.Id == id);
            }

            public async Task UpdateAsync(Employee entity)
            {
                _context.Employees.Update(entity);
                await _context.SaveChangesAsync();
            }
        }
    }

}
