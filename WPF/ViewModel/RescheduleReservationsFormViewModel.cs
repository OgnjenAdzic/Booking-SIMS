using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BookingApp.Utility;
using System.Windows.Navigation;

namespace BookingApp.WPF.ViewModel
{
    public class RescheduleReservationsFormViewModel : INotifyPropertyChanged
    {
        private string _name;
        private string _surname;
        private string _nameOfAccommodation;
        private string _city;
        private string _country;
        private DateTime _oldCheckIn;
        private DateTime _oldCheckOut;

        private IRescheduleReservationsRepository _rescheduleReservationsRepository;
        private IAccommodationReservationRepository _accommodationReservationRepository;

        private RescheduleReservationsService _rescheduleReservationsService;
        public ObservableCollection<RescheduleReservations> RescheduleReservations { get; set; }

        public RescheduleReservations SelectedRescheduleReservation { get; set; }
        public RelayCommand DeclineClickCommand { get; set; }
        public RelayCommand RescheduleClickCommand { get; set; }
        public NavigationService NavService { get; set; }
        public RescheduleReservationsFormViewModel(NavigationService navService)
        {
            _rescheduleReservationsRepository = Injector.CreateInstance<IRescheduleReservationsRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();

            _rescheduleReservationsService = new RescheduleReservationsService(_rescheduleReservationsRepository, _accommodationReservationRepository);

            int loggedId = SignInForm.LoggedUser.Id;
            RescheduleReservations = new ObservableCollection<RescheduleReservations>(_rescheduleReservationsService.GetByOwnerAndStatusPending(loggedId));
            DeclineClickCommand = new RelayCommand(Decline_Click);
            RescheduleClickCommand = new RelayCommand(Reschedule_Click);
            NavService = navService;
        }

        public string GuestName
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(GuestName));
            }
        }

        public string GuestSurname
        {
            get => _surname;
            set
            {
                _surname = value;
                OnPropertyChanged(nameof(GuestSurname));
            }
        }

        public string ApartmentName
        {
            get => _nameOfAccommodation;
            set
            {
                _nameOfAccommodation = value;
                OnPropertyChanged(nameof(ApartmentName));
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
        public DateTime OldCheckIn
        {
            get => _oldCheckIn;
            set
            {
                _oldCheckIn = value;
                OnPropertyChanged(nameof(OldCheckIn));
            }
        }

        public DateTime OldCheckOut
        {
            get => _oldCheckOut;
            set
            {
                _oldCheckOut = value;
                OnPropertyChanged(nameof(OldCheckOut));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void Reschedule_Click(object sender)
        {
            if (SelectedRescheduleReservation == null)
            {

                return;
            }
            _rescheduleReservationsService.AcceptRescheduleReservation(SelectedRescheduleReservation);

            int loggedId = SignInForm.LoggedUser.Id;
            RefreshView(_rescheduleReservationsService.GetByOwnerAndStatusPending(loggedId));
        }

        private void RefreshView(List<RescheduleReservations> rescheduleReservations)
        {
            RescheduleReservations.Clear();

            foreach (RescheduleReservations rescheduleReservation in rescheduleReservations)
            {
                RescheduleReservations.Add(rescheduleReservation);
            }
        }
        private void Decline_Click(object sender)
        {
            if (SelectedRescheduleReservation == null)
            {
                return;
            }
            RescheduleCommentForm form = new RescheduleCommentForm(SelectedRescheduleReservation);
            form.ShowDialog();

            int loggedId = SignInForm.LoggedUser.Id;
            RefreshView(_rescheduleReservationsService.GetByOwnerAndStatusPending(loggedId));
        }
    }
}
