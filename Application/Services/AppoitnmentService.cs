using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Domain.Models;

namespace Application.Services
{
    public class AppoitnmentService : IAppointmentService
    {
        
        private readonly IAppointmentRepository _apprepository;
        private readonly IRepository<Appointment> _app;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IEmployeeService _employeeService;


        public AppoitnmentService(IAppointmentRepository rep, IEmployeeRepository emp,IEmployeeService employeeService, IRepository<Appointment> app)
        {
            _apprepository = rep;
            _employeeRepository = emp;
            _employeeService = employeeService;
            _app = app;
        }

        public async Task AddAsync(Appointment appointment)
        {
            await _app.AddAsync(appointment);
        }

        public async Task CancelAsync(int appointmentId)
        {
            var appoitment = await _app.GetByIdAsync(appointmentId);
            if(appoitment != null)
            {
                appoitment.Status = AppointmentStatus.Canceled;
                await _app.UpdateAsync(appoitment);
            }
        }

        public async Task<List<Appointment>> GetAllAsync()
        {
            return await _app.GetAllAsync();
        }

        public async Task<List<Appointment>> GetAvailableAppointments(int branchId, DateTime date)
        {

            var employees = await _employeeService.GetAllAsync();
            var branchEmployees = employees.Where(e => e.BranchId == branchId).ToList();

            var allAppointments = await _app.GetAllAsync();
            var bookedAppointments = allAppointments
                .Where(a => a.StartTime.Date == date.Date && a.EmployeeId.HasValue)
                .ToList();

            var availableAppointments = new List<Appointment>();
            foreach (var emp in branchEmployees)
            {
                var empAppointments = bookedAppointments.Where(a => a.EmployeeId == emp.Id).ToList();
            }

            return availableAppointments;
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _app.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Appointment appointment)
        {
            await _app.UpdateAsync(appointment);
        }

        public async Task AddApointment(int branchId, ServiceType service, DateTime time)
        {
            bool exists = await _apprepository.GetAppointment(branchId, time);
            if (exists)
            {
                throw new InvalidOperationException("That time is busy, please choose another time");
            }

            var appointment = new Appointment
            {
                EmployeeId = await _employeeRepository.GetAvailableEmployeeId(branchId, time),
                Service  = service,
                StartTime = time,
                EndTime = time.AddMinutes(30)
            };

        }
    }
}
