using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service
{
    public class RescheduleReservationsService
    {
        private IRescheduleReservationsRepository _rescheduleReservationsRepository;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private readonly PDFReportGenerator _pdfReportGenerator = new PDFReportGenerator();
        public RescheduleReservationsService(IRescheduleReservationsRepository rescheduleReservationsRepository, IAccommodationReservationRepository accommodationReservationRepository)
        {
            _rescheduleReservationsRepository = rescheduleReservationsRepository;
            _accommodationReservationRepository = accommodationReservationRepository;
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
        public bool DatesIntertwine(DateTime startDate1, DateTime endDate1, DateTime startDate2, DateTime endDate2)
        {
            if(endDate1.Date < startDate2.Date ||  endDate2.Date < startDate1.Date)
            {
                return false;
            }
            return true;
        }
        public bool ExistsReservationForDateRange(int accommodationId, DateTime startDate, DateTime endDate)
        {
            List<AccommodationReservation> accommodationReservations = _accommodationReservationRepository.GetReservationsForAccommodation(accommodationId);
            return accommodationReservations.Any(ar => DatesIntertwine(ar.checkIn, ar.checkOut, startDate, endDate));
        }
        public bool ExistsReservationForDateRangeExcludeById(int accommodationId, DateTime startDate, DateTime endDate, int reservationId)
        {
            List<AccommodationReservation> accommodationReservations = _accommodationReservationRepository.GetReservationsForAccommodation(accommodationId);
            accommodationReservations.RemoveAll(ar => ar.id ==  reservationId);
            return accommodationReservations.Any(ar => DatesIntertwine(ar.checkIn, ar.checkOut, startDate, endDate));
        }
        public List<RescheduleReservations> GetByOwnerAndStatusPending(int ownerId) {
            List<RescheduleReservations> rescheduleReservations = _rescheduleReservationsRepository.GetByOwnerAndStatusPending(ownerId);

            foreach(RescheduleReservations rescheduleReservation in rescheduleReservations)
            {
                int accommodationId = rescheduleReservation.Reservation.accommodation.id;
                int excludeReservationId = rescheduleReservation.Reservation.id;
                if (ExistsReservationForDateRangeExcludeById(accommodationId, rescheduleReservation.NewCheckIn, rescheduleReservation.NewCheckOut, excludeReservationId))
                {
                    rescheduleReservation.IsDateRangeReserved = true;
                }
                else
                {
                   rescheduleReservation.IsDateRangeReserved = false;
                }
            }
            return rescheduleReservations;
        }
        public List<RescheduleReservations> GetByAccommodationId(int id) {
            List<RescheduleReservations> rescheduleReservations = _rescheduleReservationsRepository.GetByAccommodationId(id);
            return rescheduleReservations;
        }
        public List<RescheduleReservations> GetMonthByAccommodationId(int id, int year) {

            List<RescheduleReservations> rescheduleReservations = _rescheduleReservationsRepository.GetMonthByAccommodationId(id , year);
            return rescheduleReservations;
        }
        public void GeneratePendingReservationsReport(int userId, string filePath)
        {
            var reservations = _rescheduleReservationsRepository.GetAllReservationsForReschedule(userId);
            _pdfReportGenerator.GeneratePDF(reservations, filePath);
        }

    }
}
