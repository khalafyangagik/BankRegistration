using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Application.Interfaces.IServices
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAllAsync();
        Task<Appointment?> GetByIdAsync(int id);
        Task AddAsync(Appointment appointment);
        Task UpdateAsync(Appointment appointment);
        Task CancelAsync(int appointmentId);
        Task<List<Appointment>> GetAvailableAppointments(int branchId, DateTime date);
        Task AddApointment(int BranchId, ServiceType service, DateTime time); 
    }
}
