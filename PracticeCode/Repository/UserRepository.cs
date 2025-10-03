using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticeCode.Models;

namespace PracticeCode.Repository
{
    public class UserRepository
    {
        private readonly PracticeCodeDBContext _context;
        public UserRepository(PracticeCodeDBContext context)
        {
            _context = context;
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public List<User> GetUsers()
        {
            return _context.Users.AsNoTracking().ToList();
        }

        public User? GetById(string userId)
        {
            return _context.Users.Find(userId);
        }

        public bool Update(string userId, string name, string email)
        {
            var user = _context.Users.Find(userId);
            if (user == null) return false;

            user.Name = name;
            user.Email = email;

            _context.SaveChanges();
            return true;
        }
    }
}
