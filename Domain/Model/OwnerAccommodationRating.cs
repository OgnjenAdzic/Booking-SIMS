using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class OwnerAccommodationRating : ISerializable
    {
        public int id { get; set; }
        public int cleanliness { get; set; }
        public int hospitality { get; set; }
        public string comment {get; set; }
        public List<string> pictures { get; set; }

        public User owner {get; set; }
        public Accommodation accommodation {get; set; }
        public AccommodationReservation reservations { get; set; }

       

        public OwnerAccommodationRating()
        {
            pictures = new List<string>();
            owner = new User();
            accommodation = new Accommodation();
        }

        public void FromCSV(string[] values)
        {
            id = Convert.ToInt32(values[0]);
            cleanliness = Convert.ToInt32(values[1]);
            hospitality = Convert.ToInt32(values[2]);
            comment = values[3];
            pictures = values[4].Split(',').ToList();
            owner = new User() { Id = Convert.ToInt32(values[5]) };
            accommodation = new Accommodation() { id = Convert.ToInt32(values[6]) };
            reservations = new AccommodationReservation() { id = Convert.ToInt32(values[7]) };
            
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                id.ToString(), cleanliness.ToString(), hospitality.ToString(), comment, string.Join(',', pictures),
                owner.Id.ToString(), accommodation.id.ToString(), reservations.id.ToString()
            };
            return csvValues;
        }
    }
}
