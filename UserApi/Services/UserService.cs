using UserApi.Models;

namespace UserApi.Services
{
    public class UserService
    {
        private readonly List<User> _users = new();

        public List<User> GetAll() => _users;

        public User? GetById(string id) =>
            _users.FirstOrDefault(u => u.Id == id);

        public User Create(User user)
        {
            user.Id = Guid.NewGuid().ToString();
            _users.Add(user);
            return user;
        }

        public bool Update(string id, User updated)
        {
            var user = GetById(id);
            if (user == null) return false;

            user.Name = updated.Name;
            user.Email = updated.Email;
            return true;
        }

        public bool Delete(string id)
        {
            var user = GetById(id);
            if (user == null) return false;

            _users.Remove(user);
            return true;
        }
    }
}