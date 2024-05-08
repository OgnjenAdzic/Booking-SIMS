using BookingApp.Model.Enums;
using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Domain.Model.Enums;
using System.Xml.Linq;
using BookingApp.Serializer;

namespace BookingApp.Domain.Model
{
    public class Renovation : ISerializable
    {
        public int Id { get; set; }
        public Accommodation Accommodation { get; set; }
        public User Owner { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public StatusOfRenovation Status { get; set; }
        public string Description { get; set; }

        public Renovation()
        {
            Accommodation = new Accommodation();
        }
        public Renovation(int id, Accommodation accommodation, User owner, DateTime startDate, DateTime endDate, StatusOfRenovation status, string description)
        {
            this.Id = id;
            this.Accommodation = accommodation;
            this.Owner = owner;
            this.StartDate = startDate;
            this.EndDate = endDate;
            this.Status = status;
            this.Description = description;

        }


        public string[] ToCSV()
        {


            string[] csvValues = { Id.ToString(), Accommodation.id.ToString(), Owner.Id.ToString(), StartDate.ToString("yyyy-MM-dd"), EndDate.ToString("yyyy-MM-dd"), Status.ToString(), Description };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {

            Id = Convert.ToInt32(values[0]);
            Accommodation = new Accommodation() { id = Convert.ToInt32(values[1]) };
            Owner = new User() { Id = Convert.ToInt32(values[2]) };
            StartDate = DateTime.ParseExact(values[3], "yyyy-MM-dd", null);
            EndDate = DateTime.ParseExact(values[4], "yyyy-MM-dd", null);
            Enum.TryParse(values[5], out StatusOfRenovation status);
            Status = status;
            Description = values[6];
        }

    }
}
