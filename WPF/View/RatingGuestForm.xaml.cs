using BookingApp.Model.Enums;
using BookingApp.Model;
using BookingApp.Service;
using Microsoft.Win32;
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
using System.Xml.Linq;
using BookingApp.IRepository;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RatingGuestForm.xaml
    /// </summary>
    public partial class RatingGuestForm : Window , INotifyPropertyChanged
    {

        private int _cleanliness;
        private int _followingRules;
        private string _comment;


        public ObservableCollection<int> Numbers { get; set; }

        private AccommodationReservation _selectedReservation;
        private GuestRatingService _guestRatingService;

        private IGuestRatingRepository _guestRatingRepository;
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepository;


        public RatingGuestForm(AccommodationReservation accommodationReservation)
        {
            InitializeComponent();
            this.DataContext = this;
            _selectedReservation = accommodationReservation;

            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _ownerAccommodationRatingRepository = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();
            _guestRatingService = new GuestRatingService(_guestRatingRepository, _ownerAccommodationRatingRepository);

            Numbers = new ObservableCollection<int> { 1, 2, 3, 4, 5 };
      
        }

        public int Cleanliness
        {
            get => _cleanliness;
            set
            {
                _cleanliness = value;
                OnPropertyChanged(nameof(Cleanliness));
            }
        }

        public int FollowingRules
        {
            get => _followingRules;
            set
            {
                _followingRules = value;
                OnPropertyChanged(nameof(FollowingRules));
            }
        }
        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged(nameof(Comment));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private void Potvrdi(object sender, RoutedEventArgs e)
        {

            GuestRating guestRating = new GuestRating();
            guestRating.reservation = _selectedReservation;
            guestRating.cleanliness = _cleanliness;
            guestRating.followingRules= _followingRules;
            guestRating.comment = _comment; 
            _guestRatingService.Create(guestRating);
            MessageBox.Show("Rating successful!");
            this.Close();
        }

        private void Odustani(object sender, RoutedEventArgs e)
        {

            this.Close();
        }

    }

}