using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.ViewModels;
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
    /// Interaction logic for SeeMyReservationsOverview.xaml
    /// </summary>
    ///
    /*
    public partial class CancelMyReservationsOverview : Window
    {
        public AccommodationReservationRepository _accommodationReservationRepository;
        public AccommodationReservation selectedReservation { set; get; }
        public ObservableCollection<AccommodationReservation> reservations { set; get; }
        public CancelMyReservationsOverview()
        {
            InitializeComponent();
            this.DataContext = this;

            _accommodationReservationRepository = new AccommodationReservationRepository();
            int loginId = SignInForm.LoggedUser.Id;
            reservations = new ObservableCollection<AccommodationReservation>(_accommodationReservationRepository.GetCancellationReservations(loginId));
        }

        private void CancelReservation(object sender, RoutedEventArgs e)
        {
            if (selectedReservation != null)
            {
                _accommodationReservationRepository.RemoveReservation(selectedReservation.id);
                MessageBox.Show("Reservation successfully cancelled.");
                RefreshReservations();
            }
            else
            {
                MessageBox.Show("Please select a reservation to cancel.");
            }
            
            
        }
        private void RefreshReservations()
        {
            int loginId = SignInForm.LoggedUser.Id;
            reservations.Clear();
            foreach (var reservation in _accommodationReservationRepository.GetCancellationReservations(loginId))
            {
                reservations.Add(reservation);
            }
        }
    }*/
    public partial class CancelMyReservationsOverview : Window
    {
        public CancelMyReservationsOverview()
        {
            InitializeComponent();
            DataContext = new CancelMyReservationsOverviewViewModel();
        }
    }
}
