using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.DTOs;

namespace Application.Interfaces.IServices
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(string username, string password, string role);
        Task<string> LoginAsync(string username, string password,string role);
    }
}
