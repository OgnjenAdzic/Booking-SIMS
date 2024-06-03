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
using BookingApp.IRepository;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class ReservationsForRatingOverviewViewModel
    {
        private AccommodationReservationService _accommodationReservationService;
        public ObservableCollection<AccommodationReservation> reservations { get; set; }
        public AccommodationReservation selectedReservation { get; set; }
        public RelayCommand RateClickCommand { get; set; }

        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

        public ReservationsForRatingOverviewViewModel()
        {
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();

            _accommodationReservationService = new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository, _userRepository);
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
