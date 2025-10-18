using Domain.Models.Bank.Core.Entities;

namespace Domain.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; } = null!;

        public int BranchId { get; set; }
        public BankBranch Branch { get; set; }

        public string Position { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
