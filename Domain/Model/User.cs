
using BookingApp.Serializer;
using System;

namespace BookingApp.Domain.Model
{
    public enum UserType {GUEST, OWNER, GUIDE, TOURIST}
    public class User : ISerializable
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserType Type { get; set; }
        public bool IsSuperUser { get; set; }
        public User() { }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public string[] ToCSV()
        {
            string[] csvValues = { Id.ToString(), Username, Password, Type.ToString(), IsSuperUser.ToString()};
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Username = values[1];
            Password = values[2];
            Type = (UserType)Enum.Parse(typeof(UserType), values[3]);
            IsSuperUser = Convert.ToBoolean(values[4]);
          
        }
    }
}
