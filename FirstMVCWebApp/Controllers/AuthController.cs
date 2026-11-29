using FirstMVCWebApp.Data;
using FirstMVCWebApp.Dto;
using FirstMVCWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace FirstMVCWebApp.Controllers
{
    public class AuthController(AppDbContext _context) : Controller
    {
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(UserDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password) || string.IsNullOrEmpty(dto.ConfirmPassword))
            {
                ViewBag.ErrorMessage = "All fields are required.";
                return RedirectToAction("Register");
            }

            if (dto.Password != dto.ConfirmPassword)
            {
                ViewBag.ErrorMessage = "Password and confirm password should be matching.";
                return RedirectToAction("Register");
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser == null)
            {
                var user = new User
                {
                    Email = dto.Email,
                    Username = dto.Username,
                };
                user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with this email already exists.";
                return RedirectToAction("Register");

            }
            TempData["SuccessMessage"] = "User created successfully. Please log in.";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> LoginUser(UserDto dto)
        {
            var isUserExists = _context.Users.FirstOrDefault(u => u.Email == dto.Email);

            if (isUserExists == null)
            {
                ViewBag.ErrorMessage = "User does not exist with this email.";
                return RedirectToAction("Login");
            }

            var result = _passwordHasher.VerifyHashedPassword(isUserExists, isUserExists.PasswordHash, dto.Password);


            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.ErrorMessage = "Invalid password.";
                return RedirectToAction("Login");
            }

            var token = GenerateJwtToken(dto);

            Response.Cookies.Append("Jwt_key", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddMinutes(30)
            });

            return RedirectToAction("Index", "Dashboard");
        }

        public IActionResult LogoutUser()
        {
            Response.Cookies.Delete("Jwt_key");
            return RedirectToAction("Login");
        }

        private string GenerateJwtToken(UserDto dto)
        {
            var jwtHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("Xoso98Um07w3QYkGywK14VBJJK7PDi3Xz6bnDOEMBCq");
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, dto.Email),
                }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var token = jwtHandler.CreateToken(tokenDescriptor);
            return jwtHandler.WriteToken(token);
        }
    }
}
