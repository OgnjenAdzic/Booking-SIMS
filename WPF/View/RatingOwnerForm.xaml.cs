using BookingApp.Model;
using BookingApp.Service;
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
using BookingApp.Repository;
using Microsoft.Win32;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RatingOwnerForm.xaml
    /// </summary>
    public partial class RatingOwnerForm : Window, INotifyPropertyChanged
    {
        private int _clenliness;
        private int _hospitality;
        private string _comment;
        private List<string> _picutures;

        public ObservableCollection<int> Numbers { get; set; }

        private AccommodationReservation _selectedReservation;
        private OwnerAccommodationRatingRepositroy _ownerRatingRepository;
        private OwnerAccommodationRatingService _ownerAccommodationRatingService;

        public RatingOwnerForm(AccommodationReservation accommodationReservation)
        {
            InitializeComponent();
            this.DataContext = this;
            _selectedReservation = accommodationReservation;
            _ownerRatingRepository = new OwnerAccommodationRatingRepositroy();
            _ownerAccommodationRatingService = new OwnerAccommodationRatingService();
            Numbers = new ObservableCollection<int> { 1, 2, 3, 4, 5 };
            _picutures = new List<string>();
        }

        public int Cleanliness
        {
            get => _clenliness;
            set
            {
                _clenliness = value; 
                OnPropertyChanged(nameof(Cleanliness));
            }
        }
        public int Hospitality
        {
            get => _hospitality;
            set
            {
                _hospitality = value;
                OnPropertyChanged(nameof(Hospitality));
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
        public List<string> Pictures
        {
            get => _picutures;
            set
            {
                _picutures = value;
                OnPropertyChanged(nameof(Pictures));
            }
        }
        private void Confirme(object sender, RoutedEventArgs e)
        {
            OwnerAccommodationRating ownerRating = new OwnerAccommodationRating();
            ownerRating.reservations = _selectedReservation;
            ownerRating.cleanliness = _clenliness;
            ownerRating.hospitality = _hospitality;
            ownerRating.comment = _comment;
            ownerRating.pictures = _picutures;
            ownerRating.accommodation.id = _selectedReservation.accommodation.id;
            ownerRating.owner.Id = _selectedReservation.accommodation.owner.Id;
            _ownerRatingRepository.Create(ownerRating);

            _ownerAccommodationRatingService.UpdateUserSuperStar(ownerRating.owner.Id);
            MessageBox.Show("Rating successful");
            this.Close();
        }

        private void Cancle(object sender, RoutedEventArgs e)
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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
