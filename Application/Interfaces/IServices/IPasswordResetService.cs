using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IServices
{
   
        public interface IPasswordResetService
        {
            Task SendCodeAsync(string phoneNumber);
            Task<bool> VerifyCodeAsync(string phoneNumber, string code);
            Task ResetPasswordAsync(string phoneNumber, string code, string newPassword);
        }
}
