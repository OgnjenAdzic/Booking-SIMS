using BookingApp.Domain.Model;
using BookingApp.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for ReservationsForRatingOverview.xaml
    /// </summary>
    public partial class ReservationsForRatingOverview : Window
    {
        private AccommodationReservationService _accommodationReservationService;
        public ObservableCollection<AccommodationReservation> reservations { get; set; }
        public AccommodationReservation selectedReservation { get; set; }

        public ReservationsForRatingOverview()
        {
            InitializeComponent();
            this.DataContext = this;

            _accommodationReservationService = new AccommodationReservationService();
            int loggedId = SignInForm.LoggedUser.Id;
            reservations = new ObservableCollection<AccommodationReservation>(_accommodationReservationService.GetAllOwnerReservationsForRating(loggedId));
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

        private void Rate_Click(object sender, RoutedEventArgs e)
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
