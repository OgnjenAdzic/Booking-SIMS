using BookingApp.Model;
using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    public class RescheduleReservationsRepository
    {
        private const string filePath = "../../../Resources/Data/rescheduledReservations.csv";
        private readonly Serializer<RescheduleReservations> _serializer;
        private List<RescheduleReservations> _rescheduleReservations;
        
        public RescheduleReservationsRepository()
        {
            _serializer = new Serializer<RescheduleReservations>();
            _rescheduleReservations = _serializer.FromCSV(filePath);
        }

        public List<RescheduleReservations> BindOwner()
        {
            UserRepository userRepository = new UserRepository();
            _rescheduleReservations.ForEach(acc => { acc.Owner = userRepository.GetById(acc.Owner.Id); } );
            return _rescheduleReservations;
        }

        public List<RescheduleReservations> BindReservations()
        {
            AccommodationReservationRepository accommodationReservationRepository = new AccommodationReservationRepository();
            _rescheduleReservations.ForEach(acc => { acc.Reservation = accommodationReservationRepository.GetById(acc.Reservation.id); });
            return _rescheduleReservations;
        }
        public List<RescheduleReservations> GetAll()
        {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            BindReservations();
            return _rescheduleReservations;
        }

    
        public RescheduleReservations Save(RescheduleReservations rescheduleReservations )
        {
            rescheduleReservations.Id = NextId();
            _rescheduleReservations = _serializer.FromCSV(filePath);
            _rescheduleReservations.Add(rescheduleReservations);
            _serializer.ToCSV(filePath, _rescheduleReservations);
            return rescheduleReservations;
        }



        public int NextId()
        {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            if (_rescheduleReservations.Count < 1)
            {
                return 1;
            }
            return _rescheduleReservations.Max(c => c.Id) + 1;
        }

        public RescheduleReservations GetById(int id)
        {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            return _rescheduleReservations.FirstOrDefault(a => a.Id == id);
        }


        public void Delete(RescheduleReservations rescheduleReservations)
        {
            _rescheduleReservations.Remove(rescheduleReservations);
            _serializer.ToCSV(filePath, _rescheduleReservations);
        }

        public RescheduleReservations Update(RescheduleReservations rescheduleReservations)
        {
            var existingAccommodation = _rescheduleReservations.FirstOrDefault(a => a.Id == rescheduleReservations.Id);
            if (existingAccommodation == null) return rescheduleReservations;
            int index = _rescheduleReservations.IndexOf(existingAccommodation);
            _rescheduleReservations[index] = rescheduleReservations;
            _serializer.ToCSV(filePath, _rescheduleReservations);

            return rescheduleReservations;
        }



        public List<RescheduleReservations> GetByOwnerAndStatusPending(int ownerId)
        {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            return _rescheduleReservations.FindAll(rr => rr.Owner.Id == ownerId && rr.Status == StatusOfReschedule.PENDING);
        }









    }
}
