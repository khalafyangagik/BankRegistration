using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepositories
{
    public interface IEmployeeRepository
    {
        public  Task<int?> GetAvailableEmployeeId(int branchId, DateTime time);
    }
}
