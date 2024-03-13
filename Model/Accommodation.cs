using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;

namespace BookingApp.Model
{
    public enum AccommodationType {Apartment, House, Hut}

    public class Accommodation : ISerializable
    {
        public int id { get; set; }
        public string name { get; set; }
        public Location location { get; set; }
        public AccommodationType type { get; set; }
        public int maxGuests { get; set; }
        public int minReservationDays { get; set; }
        public int cancelationDays { get; set; }
        public List<string> images { get; set; }

        public Accommodation() { }

        public Accommodation(string name, string location, AccommodationType type, int maxGuests, int minReservationDays, int cancelationDays, List<string> images)
        {
            this.name = name;
            this.location = new Location(location);
            this.type = type;
            this.maxGuests = maxGuests;
            this.minReservationDays = minReservationDays;
            this.cancelationDays = cancelationDays;
            this.images = images;
        }

        public string[] ToCSV()
        {
            string[] csvValues = {
                id.ToString(),
                name,
                location.city + ", " + location.country,
                type.ToString(),
                maxGuests.ToString(),
                minReservationDays.ToString(),
                cancelationDays.ToString(),
                string.Join(",", images)
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            id = Convert.ToInt32(values[0]);
            name = values[1];
            location = new Location(values[2]);
            type = (AccommodationType)Enum.Parse(typeof(AccommodationType), values[3]); // Promijenjeno mjesto za parsiranje enumeracije
            maxGuests = Convert.ToInt32(values[4]);
            minReservationDays = Convert.ToInt32(values[5]);
            cancelationDays = Convert.ToInt32(values[6]);
            images = new List<string>(values[7].Split(','));
        }
        public string LocationInfo
        {
            get { return $"{location.city} {location.country}"; }
        }



    }
}

