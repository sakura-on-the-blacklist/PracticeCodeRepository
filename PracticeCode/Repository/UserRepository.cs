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
    }
}
