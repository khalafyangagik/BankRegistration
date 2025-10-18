using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public ServiceType Service { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }

    public enum AppointmentStatus
    {
        Booked,
        Completed,
        Canceled
    }

    public enum ServiceType
    {
        CardOpening,        // Կարտի բացում
        LoanConsultation,   // Վարկային խորհրդատվություն
        AccountOpening,     // Հաշվի բացում
        Deposit,            // Վճարում/դեպոզիտ
        Other               // Այլ
    }
}
