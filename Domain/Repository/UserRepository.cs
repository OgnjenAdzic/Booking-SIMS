using BookingApp.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Linq;
using BookingApp.IRepository;

namespace BookingApp.Doamin.Repository
{
    public class UserRepository : IUserRepository
    {
        private const string FilePath = "../../../Resources/Data/users.csv";

        private readonly Serializer<User> _serializer;

        private List<User> _users;

        public UserRepository()
        {
            _serializer = new Serializer<User>();
            _users = _serializer.FromCSV(FilePath);
        }

        public User GetByUsername(string username)
        {
            _users = _serializer.FromCSV(FilePath);
            return _users.FirstOrDefault(u => u.Username == username);

        }
        public User Update(User user)
        {
            var existingUser = _users.FirstOrDefault(a => a.Id == user.Id);
            if (existingUser == null) return user;
            int index = _users.IndexOf(existingUser);
            _users[index] = user;
            _serializer.ToCSV(FilePath, _users);

            return user;
        }
        public User GetById(int id)
        {
            _users = _serializer.FromCSV(FilePath);
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }
}
