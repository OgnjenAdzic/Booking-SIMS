
using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace BookingApp.Model
{
    public class Accommodation : ISerializable
    {
        public int id { get; set; }
        public string name { get; set; }
        public Location location { get; set; }

        public AccommodationType type { get; set; }

        public int maxGuests { get; set; }
        public int minReservationDays { get; set; }
        public int cancelationDays { get; set; }

        public User owner { get; set; }

        public List<string> pictures { get; set; }

        public Accommodation()
        {
            location = new Location();
        }

        public Accommodation(string name, string location, AccommodationType type, int maxGuests, int minReservationDays, int cancelationDays, List<string> images)
        {
            this.name = name;
            this.location = new Location(location);
            this.type = type;
            this.maxGuests = maxGuests;
            this.minReservationDays = minReservationDays;
            this.cancelationDays = cancelationDays;
            this.pictures = images;

        }

        public string[] ToCSV()
        {


            string[] csvValues = { id.ToString(), name, location.id.ToString(), type.ToString(), maxGuests.ToString(), minReservationDays.ToString(), cancelationDays.ToString(), owner.Id.ToString(), string.Join(',', pictures) };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {

            id = Convert.ToInt32(values[0]);
            name = values[1];
            location = new Location() { id = Convert.ToInt32(values[2]) };
            Enum.TryParse(values[3], out AccommodationType Type);
            maxGuests = Convert.ToInt32(values[4]);
            minReservationDays = Convert.ToInt32(values[5]);
            cancelationDays = Convert.ToInt32(values[6]);
            owner = new User() { Id = Convert.ToInt32(values[7]) };
            pictures = values[8].Split(',').ToList();
        }

        public string LocationInfo
        {
            get { return $"{location.city} {location.country}"; }
        }

        public string DisplayImage
        {
            get
            {
                if (this.pictures == null || this.pictures.Count == 0)
                {
                    return null;
                } 
                return this.pictures[0];
            }
        }
    }
}






