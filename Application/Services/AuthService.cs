using Application.Helpers;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Domain.Models;
using Domain.Models.Bank.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<AppUser> _userRepo;
        private readonly IRepository<Customer> _custRepo;
        private readonly IRepository<Employee> _employeesRepo;
        private readonly IPasswordHasher<AppUser> _hasher;
        private readonly IConfiguration _config;

        public AuthService(IRepository<AppUser> userRepo, IPasswordHasher<AppUser> hasher, IConfiguration config, IRepository<Customer> cutRepo, IRepository<Employee> employeesRepo)
        {
            _userRepo = userRepo;
            _hasher = hasher;
            _config = config;
            _custRepo = cutRepo;
            _employeesRepo = employeesRepo;
        }

        public async Task<string> LoginAsync(string username, string password,string Role)
        {
            var user = (await _userRepo.GetAllAsync()).FirstOrDefault(u => u.UserName == username);
            if (user == null) throw new Exception("User not found");

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash!, password);
            if (result == PasswordVerificationResult.Failed) throw new Exception("Invalid password");

            // Create JWT
            return jwtHelper.CreateToken(user, _config);
        }

        public async Task<string> RegisterAsync(string username, string password, string role)
        {
            // Ստեղծում ենք AppUser
            var user = new AppUser { UserName = username };
            user.PasswordHash = _hasher.HashPassword(user, password);

            await _userRepo.AddAsync(user); // Save AppUser to DB first to get user.Id

            // Եթե User-ը Customer է, ստեղծում ենք Customer entity
            if (role == "Customer")
            {
                var customer = new Customer
                {
                    AppUserId = user.Id,   // Հիմնական բանն այս է՝ FK կապը
                    AppUser = user          // navigation property-ով նույնպես կապ
                };

                await _custRepo.AddAsync(customer);
            }

            if (role == "Employee")
            {
                var employee = new Employee
                {
                    AppUserId = user.Id,   
                    AppUser = user,
                    Position = "Teller",
                    BranchId = 1
                };

                await _employeesRepo.AddAsync(employee);
            }

            // Ստեղծում ենք JWT
            var token = jwtHelper.CreateToken(user, _config);
            return token;
        }

    }
}
