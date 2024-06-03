using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Doamin.Repository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using Microsoft.Win32;
using BookingApp.IRepository;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class RatingOwnerFormViewModel : INotifyPropertyChanged
    {
        private int _cleanliness;
        private int _hospitality;
        private string _comment;
        private string _recommendationForRenovation;
        private int _level;
        private ObservableCollection<string> _pictures;
        private AccommodationReservation _selectedReservation;
        private IOwnerAccommodationRatingRepository _ownerRatingRepository;

        

        public AccommodationReservation SelectedAccommodationReservation
        {
            get { return _selectedReservation; }
            set
            {
                if (value != _selectedReservation)
                {
                    _selectedReservation = value;
                    OnPropertyChanged(nameof(SelectedAccommodationReservation));
                }
            }
        }

        public ObservableCollection<int> Numbers { get; }

        public ObservableCollection<string> Pictures
        {
            get => _pictures;
            set => SetProperty(ref _pictures, value);
        }

        public int Cleanliness
        {
            get => _cleanliness;
            set => SetProperty(ref _cleanliness, value);
        }

        public int Hospitality
        {
            get => _hospitality;
            set => SetProperty(ref _hospitality, value);
        }

        public string Comment
        {
            get => _comment;
            set => SetProperty(ref _comment, value);
        }

        public string RecommendationForRenovation
        {
            get => _recommendationForRenovation;
            set => SetProperty(ref _recommendationForRenovation, value);
        }

        public int Level
        {
            get => _level;
            set => SetProperty(ref _level, value);
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand PictureAddCommand { get; }
        public ICommand PictureDeleteCommand { get; }
        public ICommand RemovePictureCommand { get; }
        public ICommand CloseWindowCommand { get; }
        public ICommand CleanlinessCommand { get;}
        public ICommand AdditionalCommentCommand { get; }
        public RatingOwnerFormViewModel(AccommodationReservation accommodationReservation)
        {
            SelectedAccommodationReservation = accommodationReservation;
            _ownerRatingRepository = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();
            Numbers = new ObservableCollection<int> { 1, 2, 3, 4, 5 };
            Pictures = new ObservableCollection<string>();
            ConfirmCommand = new RelayCommand(Confirm);
            CancelCommand = new RelayCommand(Cancel);
            PictureAddCommand = new RelayCommand(PictureAdd);
            PictureDeleteCommand = new RelayCommand(PictureDelete);
            RemovePictureCommand = new RelayCommand(RemovePicture);
            CloseWindowCommand = new RelayCommand(CloseWindow);
            CleanlinessCommand = new RelayCommand(CleanlinessFocuss);
            AdditionalCommentCommand = new RelayCommand(AdditionalCommentFocus);
        }

        private void CleanlinessFocuss(object obj)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.DataContext == this);
                if (window != null)
                {
                    var cleanlinessComboBox = window.FindName("CleanlinessComboBox") as UIElement;
                    cleanlinessComboBox?.Focus();
                }
            });
        }

        private void AdditionalCommentFocus(object obj)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var window = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.DataContext == this);
                if (window != null)
                {
                    var additionalCommentTextBox = window.FindName("AdditionalCommentTextBox") as UIElement;
                    additionalCommentTextBox?.Focus();
                }
            });
        }

        private void Confirm(object obj)
        {
            OwnerAccommodationRating ownerRating = new OwnerAccommodationRating
            {
                reservations = _selectedReservation,
                cleanliness = _cleanliness,
                hospitality = _hospitality,
                comment = _comment,
                recommendationForRenovation = _recommendationForRenovation,
                level = _level,
                pictures = _pictures.ToList(),
                accommodation = new Accommodation { id = _selectedReservation.accommodation.id },
                owner = new User { Id = _selectedReservation.accommodation.owner.Id }
            };
            _ownerRatingRepository.Create(ownerRating);
            MessageBox.Show("Rating successful");
            Application.Current.Windows.OfType<RatingOwnerForm>().FirstOrDefault()?.Close();
        }

        private void Cancel(object obj)
        {
            ((Window)obj)?.Close();
        }

        private void PictureAdd(object obj)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select a picture",
                Filter = "All supported graphics|*.jpg;*.jpeg;*.png|" +
            "JPEG (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
            "Portable Network Graphic (*.png)|*.png"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                string selectedPicturePath = openFileDialog.FileName;
                string relativePath = MakeRelativePath(selectedPicturePath);
                Pictures.Add(relativePath);
            }
        }

        private string MakeRelativePath(string fullPath)
        {
            string currentDirectory = System.AppDomain.CurrentDomain.BaseDirectory;
            System.Uri fullUri = new System.Uri(fullPath);
            System.Uri relativeUri = new System.Uri(currentDirectory);
            string relativePath = relativeUri.MakeRelativeUri(fullUri).ToString();
            relativePath = relativePath.Replace('/', System.IO.Path.DirectorySeparatorChar);

            return relativePath;
        }

        private void PictureDelete(object obj)
        {
            if (Pictures.Count > 0)
                Pictures.RemoveAt(Pictures.Count - 1);
        }
        private void RemovePicture(object picture)
        {
            if (picture != null && Pictures.Contains(picture))
            {
                Pictures.Remove(picture as string);
            }
        }
        private void CloseWindow(object obj)
        {
            Application.Current.Windows.OfType<RatingOwnerForm>().FirstOrDefault()?.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
