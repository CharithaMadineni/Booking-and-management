using EventManagement.Data;
using EventManagement.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EventManagement.Controllers

{

    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase

    {

        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<User> _passwordHasher;
        public AuthController(AppDbContext db, IConfiguration config)

        {

            _db = db;
            _config = config;
            _passwordHasher = new PasswordHasher<User>();

        }

        [HttpPost("register")]

        public async Task<IActionResult> Register(RegisterDto dto)

        {

            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _db.Users.AnyAsync(u => u.Email == email))
                return BadRequest(new { error = "Email already registered." });

            var user = new User

            {

                FullName = dto.FullName.Trim(),
                Email = email,
                Role = UserRole.User

            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return Ok(new { message = "Registration successful." });

        }

        [HttpPost("admin-login")]

        public async Task<IActionResult> AdminLogin(LoginDto dto)

        {

            var adminEmail = "admin@gmail.com";

            var adminPassword = "Admin@123"; // You can change this securely later

            // ✅ Ensure admin exists in database

            var admin = await _db.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);

            if (admin == null)

            {

                var newAdmin = new User

                {

                    FullName = "System Admin",

                    Email = adminEmail,

                    Role = UserRole.Admin

                };

                newAdmin.PasswordHash = _passwordHasher.HashPassword(newAdmin, adminPassword);

                _db.Users.Add(newAdmin);

                await _db.SaveChangesAsync();

                admin = newAdmin;

            }

            // ✅ Verify credentials

            if (dto.Email.Trim().ToLowerInvariant() != adminEmail)

                return Unauthorized(new { error = "Invalid admin email." });

            var verify = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, dto.Password);

            if (verify == PasswordVerificationResult.Failed)

                return Unauthorized(new { error = "Invalid password." });

            // ✅ Build JWT token

            var jwt = _config.GetSection("Jwt");

            var key = jwt.GetValue<string>("Key") ?? throw new Exception("JWT Key not configured");

            var issuer = jwt.GetValue<string>("Issuer");

            var audience = jwt.GetValue<string>("Audience");

            var durationMinutes = jwt.GetValue<int?>("DurationMinutes") ?? 60;

            var claims = new List<Claim>

    {

        new Claim(JwtRegisteredClaimNames.Sub, admin.Id.ToString()),

        new Claim(ClaimTypes.Email, admin.Email),

        new Claim(ClaimTypes.Role, admin.Role.ToString()),

        new Claim("name", admin.FullName)

    };

            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor

            {

                Subject = new ClaimsIdentity(claims),

                Expires = DateTime.UtcNow.AddMinutes(durationMinutes),

                Issuer = issuer,

                Audience = audience,

                SigningCredentials = new SigningCredentials(

                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

                    SecurityAlgorithms.HmacSha256Signature)

            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            var tokenString = tokenHandler.WriteToken(token);

            return Ok(new { token = tokenString, expiration = tokenDescriptor.Expires });

        }


        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginDto dto)

        {

            var email = dto.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return Unauthorized(new { error = "Invalid credentials." });

            var verify = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (verify == PasswordVerificationResult.Failed)
                return Unauthorized(new { error = "Invalid credentials." });

            // build JWT

            var jwt = _config.GetSection("Jwt");
            var key = jwt.GetValue<string>("Key") ?? throw new Exception("JWT Key not configured");
            var issuer = jwt.GetValue<string>("Issuer");
            var audience = jwt.GetValue<string>("Audience");
            var durationMinutes = jwt.GetValue<int?>("DurationMinutes") ?? 60;
            var claims = new List<Claim>

            {

                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("name", user.FullName)

            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor

            {

                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(durationMinutes),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

                    SecurityAlgorithms.HmacSha256Signature)

            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);
            return Ok(new { token = tokenString, expiration = tokenDescriptor.Expires });

        }

    }

}
