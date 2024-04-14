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
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.Service;
using BookingApp.WPF.ViewModels;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for EvaluateOwnerOverview.xaml
    /// </summary>
    public partial class EvaluateOwnerOverview : Window
    {
        public EvaluateOwnerOverview()
        {
            InitializeComponent();
            DataContext = new EvaluateOwnerOverviewViewModel();
        }
        /*
        public OwnerAccommodationRatingRepositroy _ownerAccommodationRatingRepositroy;
        public AccommodationReservation _selectedReservation { set; get; }
        public ObservableCollection<AccommodationReservation> reservations {set; get; }
        public EvaluateOwnerOverview()
        {
            InitializeComponent();
            this.DataContext = this;

            _ownerAccommodationRatingRepositroy = new OwnerAccommodationRatingRepositroy();
            int loginId = SignInForm.LoggedUser.Id;
            reservations = new ObservableCollection<AccommodationReservation>(_ownerAccommodationRatingRepositroy.GetAllReservationsForRating(loginId));
        }

        private void RateOwner_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedReservation == null)
            {
                MessageBoxResult result = MessageBox.Show("Must Select Reservation");
                return;
            }

            RatingOwnerForm ratingOwnerForm = new RatingOwnerForm(_selectedReservation);
            ratingOwnerForm.ShowDialog();
            UpdateWidnow();
        }

        private void UpdateWidnow()
        {
            int loggedId = SignInForm.LoggedUser.Id;
            reservations.Clear();

            foreach (AccommodationReservation reservation in _ownerAccommodationRatingRepositroy.GetAllReservationsForRating(loggedId))
            {
                reservations.Add(reservation);
            }
        }*/
    }
}
