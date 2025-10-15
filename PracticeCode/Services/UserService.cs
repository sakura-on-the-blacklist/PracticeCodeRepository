using System.Data.Common;
using PracticeCode.Models;
using PracticeCode.Repository;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Net;
using System.Net.Mail;



namespace PracticeCode.Services
{
    public class UserService
    {
        public readonly UserRepository _repository;

        private readonly EmailService _emailService;
        public UserService(UserRepository repository, EmailService emailService)
        {
            _repository = repository;
            _emailService = emailService;
        }

        public void Add()
        {
            var user = new User
            {
                UserId = Guid.NewGuid().ToString(),
                Name = "Kent",
                Email = "sample@mail.com"
            };

            _repository.Add(user);
        }
        public bool Create(SignupDto dto)
        {
            if (_repository.EmailExists(dto.Email))
            {
                return false;
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            var token = Guid.NewGuid().ToString();

            var user = new User
            {
                UserId = Guid.NewGuid().ToString(),
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                IsFemale = dto.IsFemale,
                Birthday = dto.Birthday,
                IsVerified = false,
                VerificationToken = token,
                VerifiedAt = null
            };

            _repository.Add(user);
            _emailService.SendVerificationEmail(user.Email, token);
            return true;
        }

        public User? Login(LoginDto dto)
        {
            var user = _repository.GetByEmail(dto.Email);
            if (user == null)
                return null;

            bool verified = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!verified)
                return null;
            return user;
        } 
        
        public string GenerateJwtToken(User user, IConfiguration config)
        {
            var jwtSettings = config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],

                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpireMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        
        }

        public List<User> GetUsers()
        {
            return _repository.GetUsers();
        }

        public User? GetById(string userId) => _repository.GetById(userId);
        public User? GetByEmail(string Email) => _repository.GetByEmail(Email);
        public bool Update(string userId, string name, string email)
        {
            return _repository.Update(userId, name, email);
            //email format, maybe notify if same email exists already...?
        }

        public bool DeleteUser(string userId) => _repository.DeleteUser(userId);

        public Task<List<User>> GetFemale(CancellationToken ct = default) => _repository.GetFemale(ct);
        public Task<List<User>> SortByAge(bool oldestFirst, CancellationToken ct = default) =>
        _repository.SortByAge(oldestFirst, ct);

        private static UserReadDto? Map(User? u) => u is null ? null : new UserReadDto
    {
        UserId = u.UserId,
        Name = u.Name,
        Email = u.Email,
        IsFemale = u.IsFemale,
        Birthday = u.Birthday,
        Role = u.Role
    };
    }
}
