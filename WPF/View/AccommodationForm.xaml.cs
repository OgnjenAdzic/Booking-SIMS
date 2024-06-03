using BookingApp.IRepository;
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

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for AccommodationForm.xaml
    /// </summary>
    public partial class AccommodationForm : Window, INotifyPropertyChanged
    {
        private const string PlaceholderImagePath = "/Resources/Images/file_piribv.jpg";

        private string _name;
        private string _city;
        private string _country;
        private AccommodationType _selectedType;
        private int _maxNumOfGuests;
        private int _minDaysUntilReservation;
        private int _daysUntilCancellation;
        private List<string> _pictures;
        private AccommodationService _accommodationService;

        private IAccommodationRepository _accommodationRepository;
        private ILocationRepository _locationRepository;

        public ObservableCollection<AccommodationType> AccommodationTypes { get; set; }

        public AccommodationForm()
        {
            InitializeComponent();
            this.DataContext = this;

            Pictures = new List<string>();
            _accommodationRepository = Injector.CreateInstance<IAccommodationRepository>();
            _locationRepository = Injector.CreateInstance<ILocationRepository>();
            _accommodationService = new AccommodationService(_accommodationRepository, _locationRepository);

            AccommodationTypes = new ObservableCollection<AccommodationType>((AccommodationType[])Enum.GetValues(typeof(AccommodationType)));
            
        }

        private void SetPlaceholder()
        {
            if (Pictures == null || Pictures.Count == 0)
            {
                Pictures = new List<string> { PlaceholderImagePath };
            }
            else
            {
                for (int i = 0; i < Pictures.Count; i++)
                {
                    if (string.IsNullOrEmpty(Pictures[i]))
                    {
                        Pictures[i] = PlaceholderImagePath;
                    }
                }
            }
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
            SetPlaceholder();

            Accommodation accommodation = new Accommodation();
            accommodation.name = ApartmentName;

            Location location = new Location();
            location.city = City;
            location.country = Country;
            accommodation.location = location;

            accommodation.type = SelectedType;
            accommodation.maxGuests = MaxNumOfGuests;
            accommodation.minReservationDays = MinDaysUntilReservation;
            accommodation.cancelationDays = DaysUntilCancelation;
            accommodation.owner = SignInForm.LoggedUser;
            accommodation.pictures = Pictures;

            _accommodationService.Create(accommodation);

            this.Close();
        }

        private void Odustani(object sender, RoutedEventArgs e)
        {

            this.Close();
        }

        private void Picture_Add_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog op = new Microsoft.Win32.OpenFileDialog(); 
            op.Title = "Select a picture";
            op.Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
              "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
              "Portable Network Graphic (*.png)|*.png";
            if (op.ShowDialog() == true)
            {
                string selectedPicturePath = op.FileName;

                // Pretvori apsolutnu putanju u relativnu putanju
                string relativePath = MakeRelativePath(selectedPicturePath);

                Pictures.Add(relativePath);
            }
        }

        private string MakeRelativePath(string fullPath)
        {
            // Dobijemo apsolutnu putanju do trenutnog direktorija aplikacije
            string currentDirectory = System.IO.Directory.GetCurrentDirectory(); 

            // Kreiramo relativnu putanju koristeći relativizaciju između apsolutnih putanja
            System.Uri fullUri = new System.Uri(fullPath);
            System.Uri relativeUri = new System.Uri(currentDirectory + System.IO.Path.DirectorySeparatorChar); 
            string relativePath = relativeUri.MakeRelativeUri(fullUri).ToString();

            // Zamijenimo forward slash (/) s backslashom (\) u Windows putanji
            relativePath = relativePath.Replace('/', System.IO.Path.DirectorySeparatorChar); 

            return relativePath;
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