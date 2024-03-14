using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BookingApp.Model
{
    public class GuestRating: ISerializable
    {   
        public int Id { get; set; } 
        public AccommodationReservation Reservation { get; set; }
        public int Cleanliness { get; set; }
        public int FollowingRules { get; set; }
        public string Comment { get; set; }

        public GuestRating() { 
        
        }

        public string[] ToCSV()
        {
            string[] csvValues = { Id.ToString(),Reservation.Id.ToString(), Cleanliness.ToString(), FollowingRules.ToString(),Comment };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);    
            Reservation = new AccommodationReservation() { Id = Convert.ToInt32(values[1]) };
            Cleanliness = Convert.ToInt32(values[2]);
            FollowingRules = Convert.ToInt32(values[3]);
            Comment =values[4];
        }


        
    }
}
