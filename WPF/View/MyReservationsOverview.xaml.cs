using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
using BookingApp.Model;
using BookingApp.Repository;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for MyReservationsOverview.xaml
    /// </summary>
    public partial class MyReservationsOverview : Window, INotifyPropertyChanged
    {

        public AccommodationReservationRepository _accommodationReservationRepository;
        public AccommodationReservation selectedReservation { set; get; }
        public ObservableCollection<AccommodationReservation> reservations { set; get; }
        public MyReservationsOverview()
        {
            InitializeComponent();
            this.DataContext = this;

            _accommodationReservationRepository = new AccommodationReservationRepository();
            int loginId = SignInForm.LoggedUser.Id;
            reservations = new ObservableCollection<AccommodationReservation>(_accommodationReservationRepository.GetReservations(loginId));
        }


        public AccommodationReservation SelectedReservation
        {
            set
            {
                selectedReservation = value;
                OnPropertyChanged();
            }
            get { return selectedReservation; }
        }

        private void RescheduleReservation(object sender, RoutedEventArgs e)
        {
            if (selectedReservation != null)
            {
                RescheduleReservationOverview rescheduleReservation = new RescheduleReservationOverview(SelectedReservation);
                rescheduleReservation.Show();
            }
            else
            {
                MessageBox.Show("First select reservation");
            }
            
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        
    }
}
