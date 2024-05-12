
using BookingApp.Serializer;
using System;
using System.Collections.Generic;

namespace BookingApp.Model
{
    public enum UserType {GUEST, OWNER, GUIDE, TOURIST, SUPER_GUEST}
    public class User : ISerializable
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public UserType Type { get; set; }
        public bool IsSuperUser { get; set; }
        public bool superGuest { get; set; }
        public int points { get; set; }
        public DateTime startOfSuperGuestTitle { get; set; }
        public User() { }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }
        public void UpdateGuestSuperStatus(List<AccommodationReservation> lastYearReservations, User guest)
        {
            if (lastYearReservations.Count >= 10)
            {
                guest.superGuest = true;
                guest.points = 5;
                guest.startOfSuperGuestTitle = DateTime.Now;
            }
            else
            {
                guest.superGuest = false;
                guest.points = 0;
                guest.startOfSuperGuestTitle = DateTime.MinValue;
            }
        }

        public string[] ToCSV()
        {
            string[] csvValues = { Id.ToString(), Username, Password, Type.ToString(), IsSuperUser.ToString(), superGuest.ToString(), points.ToString(), startOfSuperGuestTitle.ToString()};
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Username = values[1];
            Password = values[2];
            Type = (UserType)Enum.Parse(typeof(UserType), values[3]);
            IsSuperUser = Convert.ToBoolean(values[4]);
            superGuest = Convert.ToBoolean(values[5]);
            points = Convert.ToInt32(values[6]);
            startOfSuperGuestTitle = Convert.ToDateTime(values[7]);
          
        }
    }
}
