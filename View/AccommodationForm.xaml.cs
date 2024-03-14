using BookingApp.Model;
using BookingApp.Model.Enums;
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

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for AccommodationForm.xaml
    /// </summary>
    public partial class AccommodationForm : Window , INotifyPropertyChanged
    {
        
        private string _name;
        private string _city;
        private string _country;
        private AccommodationType _selectedType;
        private int _maxNumOfGuests;
        private int _minDaysUntilReservation;
        private int _daysUntilCancellation;
        private List<string> _pictures;
        private AccommodationService _accommodationService;

        public ObservableCollection<AccommodationType> AccommodationTypes { get; set; }

        public AccommodationForm()
        {
            InitializeComponent();
            this.DataContext = this;

            Pictures = new List<string>();
            _accommodationService = new AccommodationService();

            AccommodationTypes = new ObservableCollection<AccommodationType>((AccommodationType[])Enum.GetValues(typeof(AccommodationType)));
        }

        public string ApartmentName
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(ApartmentName));
            }
        }
        public List<string> Pictures
        {
            get => _pictures;
            set
            {
                _pictures = value;
                OnPropertyChanged(nameof(Pictures));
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
        public AccommodationType SelectedType 
        {
            get => _selectedType;
            set
            {
                _selectedType = value;
                OnPropertyChanged(nameof(SelectedType));
            }
        }
        public int MaxNumOfGuests
        {
            get => _maxNumOfGuests;
            set
            {
                _maxNumOfGuests = value;
                OnPropertyChanged(nameof(MaxNumOfGuests));
            }
        }
        public int MinDaysUntilReservation
        {
            get => _minDaysUntilReservation;
            set
            {
                _minDaysUntilReservation = value;
                OnPropertyChanged(nameof(MinDaysUntilReservation));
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
        
       
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Potvrdi(object sender, RoutedEventArgs e)
        {
            Accommodation accommodation = new Accommodation();
            accommodation.Name = ApartmentName;

            Location location = new Location();
            location.City = City;
            location.Country = Country;
            accommodation.Location = location;

            accommodation.Type = SelectedType;
            accommodation.MaxGuests = MaxNumOfGuests;
            accommodation.MinReservationDays = MinDaysUntilReservation;
            accommodation.CancelationDays = DaysUntilCancelation;
            accommodation.Owner = SignInForm.LoggedUser;
            accommodation.Pictures = Pictures;

            _accommodationService.Create(accommodation);

            this.Close();
        }

        private void Odustani(object sender, RoutedEventArgs e)
        {
          
            this.Close();
        }

        private void Picture_Add_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Title = "Select a picture";
            op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
              "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
              "Portable Network Graphic (*.png)|*.png";
            if (op.ShowDialog() == true)
            {
                string selectedPicturePath = op.FileName;
//TODO: ne sme da bude apsolutna putanja
                Pictures.Add(selectedPicturePath);
               
            }
        }

        private void Picture_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (Pictures.Count > 0)
            {
                Pictures.RemoveAt(Pictures.Count - 1);
            }
        }
    }
}
