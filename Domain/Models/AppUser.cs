using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
namespace Domain.Models
{
    

    namespace Bank.Core.Entities
    {
        public class AppUser : IdentityUser<int>
        {
            public string Role { get; set; } = "User";
        }
    }
}
