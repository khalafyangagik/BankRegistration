using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }

        // AppUser info
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;

        // Branch info
        public int BranchId { get; set; }
        public string BranchName { get; set; } = null!;
        public string BranchAddress { get; set; } = null!;

        public string Position { get; set; } = null!;
    }

}
