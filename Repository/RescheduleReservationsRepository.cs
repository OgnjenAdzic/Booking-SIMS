using BookingApp.Model;
using BookingApp.Model.Enums;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using BookingApp.IRepository;
using System.IO;

namespace BookingApp.Doamin.Repository
{
    public class RescheduleReservationsRepository : IRescheduleReservationsRepository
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
            IUserRepository userRepository = Injector.CreateInstance<IUserRepository>();
            _rescheduleReservations.ForEach(acc => { acc.Owner = userRepository.GetById(acc.Owner.Id); });
            return _rescheduleReservations;
        }

        public List<RescheduleReservations> BindAccommodation()
        {
            IAccommodationRepository accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _rescheduleReservations.ForEach(acc =>
            {
                if (acc.Reservation != null && acc.Reservation.accommodation != null)
                {
                    acc.Reservation.accommodation = accommodationRepository.GetById(acc.Reservation.accommodation.id);
                }
            });
            return _rescheduleReservations;
        }


        public List<RescheduleReservations> BindReservations()
        {
            IAccommodationReservationRepository accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            accommodationReservationRepository.BindAccommodation();
            _rescheduleReservations.ForEach(acc => { acc.Reservation = accommodationReservationRepository.GetById(acc.Reservation.id); });
            return _rescheduleReservations;
        }

        public List<RescheduleReservations> BindLocation()
        {
            ILocationRepository locationRepository = Injector.CreateInstance<ILocationRepository>();
            _rescheduleReservations.ForEach(acc =>
            {
                if (acc.Reservation != null && acc.Reservation.accommodation != null && acc.Reservation.accommodation.location != null)
                {
                    acc.Reservation.accommodation.location = locationRepository.GetById(acc.Reservation.accommodation.location.id);
                }
            });
            return _rescheduleReservations;
        }

        public List<RescheduleReservations> GetAll()
        {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            BindReservations();
            BindAccommodation();
            BindLocation();
            return _rescheduleReservations;
        }


        public RescheduleReservations Save(RescheduleReservations rescheduleReservations)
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
            BindReservations();
            return _rescheduleReservations.FindAll(rr => rr.Owner.Id == ownerId && rr.Status == StatusOfReschedule.PENDING);
        }

        public List<RescheduleReservations> GetRescheduledAnswers(int guestId)
        {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            BindReservations();
            return _rescheduleReservations.FindAll(rr => rr.Reservation != null && rr.Reservation.user != null && rr.Reservation.user.Id == guestId && (rr.Status == StatusOfReschedule.APPROVED || rr.Status == StatusOfReschedule.REJECTED));

        }


        public List<RescheduleReservations> GetAllReservationsForReschedule(int guestId)
        {
            List<RescheduleReservations> rescheduleReservations = GetAll();
            List<RescheduleReservations> myReservationReschedule = new List<RescheduleReservations>();

            foreach (RescheduleReservations reschedule in rescheduleReservations)
            {
                if (reschedule.Reservation != null && reschedule.Reservation.user != null && reschedule.Reservation.user.Id == guestId)
                {
                    myReservationReschedule.Add(reschedule);
                }
            }
            return myReservationReschedule;
        }

        public List<RescheduleReservations> GetByAccommodationId(int accommodationId)
        {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            BindOwner();
            BindAccommodation();
            BindReservations();
            BindLocation();
            return _rescheduleReservations.FindAll(ar => ar.Reservation.accommodation.id == accommodationId);
        }


        public List<RescheduleReservations> GetMonthByAccommodationId(int id, int year) {
            _rescheduleReservations = _serializer.FromCSV(filePath);
            BindOwner();
            BindAccommodation();
            BindReservations();
            BindLocation();
            return _rescheduleReservations.FindAll(ar => ar.Reservation.accommodation.id == id  && ar.Reservation.checkIn.Year == year);
        }

        
    }
}
