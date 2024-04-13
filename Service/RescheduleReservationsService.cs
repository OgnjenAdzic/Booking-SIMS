using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class RescheduleReservationsService
    {
        private RescheduleReservationsRepository _rescheduleReservationsRepository;
        private AccommodationReservationRepository _accommodationReservationRepository;
        public RescheduleReservationsService()
        {
            _rescheduleReservationsRepository = new RescheduleReservationsRepository();
            _accommodationReservationRepository = new AccommodationReservationRepository();
        }


       public RescheduleReservations DeclineRescheduleReservation(RescheduleReservations rescheduleReservations)
        {
            rescheduleReservations.Status = Model.Enums.StatusOfReschedule.REJECTED;
            _rescheduleReservationsRepository.Update(rescheduleReservations);

            return rescheduleReservations;
        }

        public RescheduleReservations AcceptRescheduleReservation(RescheduleReservations rescheduleReservations)
        {
            if(rescheduleReservations.Reservation == null)
            {
                return null;
            }
            rescheduleReservations.Status = Model.Enums.StatusOfReschedule.APPROVED;
            int reservationId = rescheduleReservations.Reservation.id;
            AccommodationReservation accommodationReservation = _accommodationReservationRepository.GetById(reservationId);
            accommodationReservation.checkIn = rescheduleReservations.NewCheckIn;
            accommodationReservation.checkOut = rescheduleReservations.NewCheckOut;
            _accommodationReservationRepository.Update(accommodationReservation);

            _rescheduleReservationsRepository.Update(rescheduleReservations);
            return rescheduleReservations;
        }
        public List<RescheduleReservations> GetByOwnerAndStatusPending( int ownerId) {
            return _rescheduleReservationsRepository.GetByOwnerAndStatusPending(ownerId);
        }


    }
}
