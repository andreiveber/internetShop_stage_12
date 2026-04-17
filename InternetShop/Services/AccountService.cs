using InternetShop.Data;
using InternetShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace InternetShop.Services
{
    public class AccountService
    {
        private readonly ApplicationDbContext _context;

        public AccountService(ApplicationDbContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        public async Task<bool> RegisterAsync(string username, string email, string password)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username || u.Email == email);

            if (existingUser != null)
                return false;

            var user = new User
            {
                Username = username,
                Email = email,
                Password = HashPassword(password),
                Role = "User",
                RegistrationDate = DateTime.Now,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var cart = new Cart { UserId = user.Id };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var hashedPassword = HashPassword(password);  
            return await _context.Users
                .Include(u => u.Cart)
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == hashedPassword);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Cart)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}