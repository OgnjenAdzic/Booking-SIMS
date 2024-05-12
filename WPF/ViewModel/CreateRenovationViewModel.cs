using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BookingApp.Domain.Model;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;

namespace BookingApp.WPF.ViewModel
{
    public class CreateRenovationViewModel : INotifyPropertyChanged
    {
        private DateTime _startDate;
        private DateTime _endDate;
        private int _duration;

        public ObservableCollection<DateRange> AvailableDateRanges { get; set; }

        private readonly RenovationService _renovationService;
        public Accommodation SelectedAccommodation { get; set; }
        private readonly AccommodationReservationService _accommodationReservationService;

        private IAccommodationReservationRepository accommodationReservationRepository;
        private IGuestRatingRepository guestRatingRepository;
        private IUserRepository _userRepository;

        public DateTime StartDate
        {
            get { return _startDate; }
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    OnPropertyChanged(nameof(StartDate));
                }
            }
        }

        public DateTime EndDate
        {
            get { return _endDate; }
            set
            {
                if (_endDate != value)
                {
                    _endDate = value;
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }

        public int Duration
        {
            get { return _duration; }
            set
            {
                if (_duration != value)
                {
                    _duration = value;
                    OnPropertyChanged(nameof(Duration));
                }
            }
        }

        public ICommand MakeReservationCommand { get; set; }
        public ICommand SearchCommand { get; set; }

        public CreateRenovationViewModel(Accommodation accommodation)
        {
            SelectedAccommodation = accommodation;
            accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();


            AvailableDateRanges = new ObservableCollection<DateRange>();
            _renovationService = new RenovationService();
            _accommodationReservationService = new AccommodationReservationService(accommodationReservationRepository, guestRatingRepository, _userRepository);
            StartDate = DateTime.Today;
            EndDate = DateTime.Today;

            MakeReservationCommand = new RelayCommand(MakeReservation);
            SearchCommand = new RelayCommand(Search);
        }

        private void Search(object obj)
        {
            List<DateRange> freeDateRanges = _accommodationReservationService.GetFreeDateRanges(StartDate, EndDate, SelectedAccommodation.id, Duration);

            AvailableDateRanges.Clear();

            foreach (var dateRange in freeDateRanges)
            {
                AvailableDateRanges.Add(dateRange);
            }
        }

        private void MakeReservation(object obj)
        {
            // Implement your logic for making reservation here
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
