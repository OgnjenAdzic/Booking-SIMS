using BookingApp.Domain.Model.Enums;
using BookingApp.Domain.Model;
using BookingApp.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Interaction logic for OwnerReservationsOverview.xaml
    /// </summary>
    public partial class OwnerReservationsOverview : Window
    {
        private string _username;
        private string _nameOfAccommodation;
        private string _city;
        
        private string _country;
        private DateTime _checkIn;
        private DateTime _checkOut; 
        private int _numOfGuests;
        private int _daysUntilCancellation;

        private AccommodationReservationService _accommodationReservationService;

        public ObservableCollection<AccommodationReservation> AccommodationReservations { get; set; }

        public OwnerReservationsOverview()
        {
            InitializeComponent();
            this.DataContext = this;
            _accommodationReservationService = new AccommodationReservationService();
            int loggedId = SignInForm.LoggedUser.Id;
            AccommodationReservations = new ObservableCollection<AccommodationReservation>(_accommodationReservationService.GetAllReservationsForOwner(loggedId));
        }

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
            }
        }
        
        public string City
        {
            get => _city;
            set
            {
                _city = value;
                OnPropertyChanged(nameof(City));
            }
        }
        public string Country
        {
            get => _country;
            set
            {
                _country = value;
                OnPropertyChanged(nameof(Country));
            }
        }
        
        public string AccommodationName
        {
            get => _nameOfAccommodation;
            set
            {
                _nameOfAccommodation = value;
                OnPropertyChanged(nameof(AccommodationName));
            }
        }
        public int NumberOfGuests
        {
            get => _numOfGuests;
            set
            {
                _numOfGuests = value;
                OnPropertyChanged(nameof(NumberOfGuests));
            }
        }
        public int DaysUntilCancelation
        {
            get => _daysUntilCancellation;
            set
            {
                _daysUntilCancellation = value;
                OnPropertyChanged(nameof(DaysUntilCancelation));
            }
        }

        public DateTime CheckIn
        {
            get => _checkIn;
            set
            {
                _checkIn = value;
                OnPropertyChanged(nameof(CheckIn));
            }
        }
        public DateTime CheckOut
        {
            get => _checkOut;
            set
            {
                _checkOut = value;
                OnPropertyChanged(nameof(CheckOut));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

       
    }
}
