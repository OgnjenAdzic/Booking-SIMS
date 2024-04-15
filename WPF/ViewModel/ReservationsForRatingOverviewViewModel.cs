using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.WPF.ViewModel
{
    public class ReservationsForRatingOverviewViewModel
    {
        private AccommodationReservationService _accommodationReservationService;
        public ObservableCollection<AccommodationReservation> reservations { get; set; }
        public AccommodationReservation selectedReservation { get; set; }
        public RelayCommand RateClickCommand { get; set; }

        public ReservationsForRatingOverviewViewModel()
        {
            _accommodationReservationService = new AccommodationReservationService();
            int loggedId = SignInForm.LoggedUser.Id;
            reservations = new ObservableCollection<AccommodationReservation>(_accommodationReservationService.GetAllOwnerReservationsForRating(loggedId));
            RateClickCommand = new RelayCommand(Rate_Click);
        }

        private void UpdateWidnow()
        {
            int loggedId = SignInForm.LoggedUser.Id;

            reservations.Clear();

            foreach (AccommodationReservation reservation in _accommodationReservationService.GetAllOwnerReservationsForRating(loggedId))
            {
                reservations.Add(reservation);
            }
        }

        private void Rate_Click(object sender)
        {
            if (selectedReservation == null)
            {
                MessageBoxResult result = MessageBox.Show("Must Select Reservation");
                return;
            }

            RatingGuestForm ratingGuestForm = new RatingGuestForm(selectedReservation);
            ratingGuestForm.ShowDialog();
            UpdateWidnow();

        }
    }
}
