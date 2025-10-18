using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Shared.DTOs
{
    public record AppointmentDto
    {
        public int CustomerId { get; set; }  
        public int? EmployeeId { get; set; }
        public ServiceType Service { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
