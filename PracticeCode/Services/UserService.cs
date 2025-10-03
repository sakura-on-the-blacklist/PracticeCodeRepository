using PracticeCode.Models;
using PracticeCode.Repository;

namespace PracticeCode.Services
{
    public class UserService
    {
        public readonly UserRepository _repository;
        public UserService(UserRepository repository)
        {
            _repository = repository;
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

        public string Create(CreateUserDto dto)
        {
            var user = new User
            {
                UserId = Guid.NewGuid().ToString(),
                Name = dto.Name,
                Email = dto.Email,
                IsFemale = dto.IsFemale,
                Birthday = dto.Birthday
            };

            _repository.Add(user);
            return user.UserId;
        }

        public List<User> GetUsers()
        {
            return _repository.GetUsers();
        }

        public User? GetById(string userId) => _repository.GetById(userId);
        public bool Update(string userId, string name, string email)
        {
            return _repository.Update(userId, name, email);
            //email format, maybe notify if same email exists already...?
        }

        public bool DeleteUser(string userId) => _repository.DeleteUser(userId);

        public Task<List<User>> GetFemale(CancellationToken ct = default) => _repository.GetFemale(ct);
        public Task<List<User>> SortByAge(bool oldestFirst, CancellationToken ct = default) =>
        _repository.SortByAge(oldestFirst, ct);
    }
}
