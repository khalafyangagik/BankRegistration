using Application.Interfaces.IRepositories;
using Domain.Models;
using Infrastructure.DbContextFolder;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class AppointmentRepository : IRepository<Appointment>,IAppointmentRepository
    {
        private readonly BankDbContext _bankDbContext;
        public AppointmentRepository(BankDbContext bankDbContext)
        {
            _bankDbContext = bankDbContext;
        }
        public async Task AddAsync(Appointment entity)
        {
            _bankDbContext.Appointments.Add(entity);
            await _bankDbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Appointment entity)
        {
            _bankDbContext.Appointments.Remove(entity);
            await _bankDbContext.SaveChangesAsync();
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _bankDbContext.Appointments.ToListAsync();
        }

        public async Task<bool> GetAppointment(int branchId, DateTime time)
        {
            return await _bankDbContext.Appointments
                .Include(a => a.Employee) 
                .AnyAsync(a => a.Employee.BranchId == branchId &&
                               a.StartTime <= time &&
                               a.EndTime > time);
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _bankDbContext.Appointments.FindAsync(id);
           
        }

        public async Task UpdateAsync(Appointment entity)
        {
            _bankDbContext.Appointments.Update(entity);
            await _bankDbContext.SaveChangesAsync();

        }
    }
}
