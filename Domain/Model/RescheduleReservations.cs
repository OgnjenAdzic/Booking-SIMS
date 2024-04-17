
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
    public class RescheduleReservations :ISerializable
    {
        public int Id { get; set; }
        public AccommodationReservation Reservation { get; set; }
        public StatusOfReschedule Status { get; set; }

        public DateTime NewCheckIn { get; set; }
        public DateTime NewCheckOut { get; set; }
        public string Comment { get; set; }

        public User Owner { get; set; }
        public bool IsDateRangeReserved { get; set; }

        public RescheduleReservations()
        {
            Reservation = new AccommodationReservation();
            Owner = new User();
        }
        public RescheduleReservations(AccommodationReservation reservation, StatusOfReschedule status, DateTime newCheckIn, DateTime newCheckOut, string comment,User owner)
        {
            this.Reservation = new AccommodationReservation();
            this.Status = status;
            this.NewCheckIn = newCheckIn;
            this.NewCheckOut = newCheckOut;
            this.Comment = comment;
            this.Owner = owner;
        }

        public string[] ToCSV()
        {
            string[] csvValues = { Id.ToString(), Reservation.id.ToString(), Status.ToString(), NewCheckIn.ToString("yyyy-MM-dd"), NewCheckOut.ToString("yyyy-MM-dd"), Comment, Owner.Id.ToString(), IsDateRangeReserved.ToString() };
            return csvValues;
           
        }


        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Reservation = new AccommodationReservation() { id = Convert.ToInt32(values[1]) };
            Enum.TryParse(values[2], out StatusOfReschedule StatusTmp);
            Status = StatusTmp;
            NewCheckIn = DateTime.ParseExact(values[3], "yyyy-MM-dd", null);
            NewCheckOut = DateTime.ParseExact(values[4], "yyyy-MM-dd", null);
            Comment =  values[5];
            Owner = new User() { Id = Convert.ToInt32(values[6]) };
            IsDateRangeReserved = Convert.ToBoolean(values[7]);
        }


    }
}
