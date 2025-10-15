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

        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }

        public List<User> GetUsers()
        {
            return _context.Users.AsNoTracking().ToList();
        }

        public User? GetById(string userId)
        {
            return _context.Users.Find(userId);
        }

        public User? GetByEmail(string email)
        {

            //return _context.Users.Find(Email); -> find is only for ID
            var norm = email.ToLowerInvariant();
            return _context.Users.AsNoTracking().SingleOrDefault(u => u.Email == norm);
        }

        public bool Update(string userId, string name, string email)
        {
            var user = _context.Users.Find(userId);
            if (user == null) return false;

            //we alao want to prevent changing to an existing email
            var norm = email.ToLowerInvariant();
            var emailTaken = _context.Users.Any(u => u.Email == norm && u.UserId != userId);
            if (emailTaken) return false;

            user.Name = name;
            user.Email = email;
            _context.SaveChanges();
            return true;
        }

        //use bool if we need to know either the certain user to edit or delete exists or not
        public bool DeleteUser(string userId)
        {
            var user = _context.Users.Find(userId);
            if (user == null) return false;

            _context.Users.Remove(user);
            _context.SaveChanges();
            return true;
        }

        //Task -> built-in class that represents an asynchronous operation
        public Task<List<User>> GetFemale(CancellationToken ct = default) => _context.Users.AsNoTracking()
            .Where(u => u.IsFemale == true)
            .ToListAsync(ct);

        //one line code
        /*_context.Users.Where(u=>u.IsFemale == true);*/

        public Task<List<User>> SortByAge(bool oldestFirst, CancellationToken ct = default)
        //Task<T>, represents a promise that will eventually produce a result of type T
        //-> ill give you a List of User sorted by Age later
        {
            var q = _context.Users.AsNoTracking();

            return oldestFirst ?
            q.OrderBy(u => u.Birthday ?? DateTime.MaxValue).ToListAsync(ct) : q.OrderByDescending(u => u.Birthday ?? DateTime.MinValue).ToListAsync(ct);
        }
        //one line code
        /*_context.Users.OrderBy(u=>u.Birthday ?? DateTime.MaxValue );
        _context.Users.OrderByDescending(u=>u.Birthday ?? DateTime.MinValue);*/


        
    }

}
