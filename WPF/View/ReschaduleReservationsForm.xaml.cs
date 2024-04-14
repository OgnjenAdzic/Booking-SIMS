using BookingApp.Domain.Model;
using BookingApp.Domain.Model.Enums;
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

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for ReschaduleReservationsForm.xaml
    /// </summary>

    public partial class ReschaduleReservationsForm : Window, INotifyPropertyChanged
    {
        private string _name;
        private string _surname;
        private string _nameOfAccommodation;
        private string _city;
        private string _country;
        private DateTime _oldCheckIn;
        private DateTime _oldCheckOut;

        private RescheduleReservationsService _rescheduleReservationsService;
        public ObservableCollection<RescheduleReservations> RescheduleReservations { get; set; }

        public RescheduleReservations SelectedRescheduleReservation{ get; set; }

    public ReschaduleReservationsForm()
        {
            InitializeComponent();
            this.DataContext = this;
            _rescheduleReservationsService = new RescheduleReservationsService();
            int loggedId = SignInForm.LoggedUser.Id; 
            RescheduleReservations = new ObservableCollection<RescheduleReservations>(_rescheduleReservationsService.GetByOwnerAndStatusPending(loggedId));
       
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

        private void Reschedule_Click(object sender, RoutedEventArgs e)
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
        private void Decline_Click (object sender, RoutedEventArgs e) 
        {
            if(SelectedRescheduleReservation == null)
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
