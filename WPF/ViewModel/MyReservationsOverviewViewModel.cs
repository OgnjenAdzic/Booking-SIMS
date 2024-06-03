using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Doamin.Repository;
using BookingApp.Domain;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.Utility;
using BookingApp.WPF.View;
using BookingApp.WPF.ViewModel;

namespace BookingApp.WPF.ViewModel
{
    public class MyReservationsOverviewViewModel : INotifyPropertyChanged
    {
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;


        private AccommodationReservationService _service;

        private AccommodationReservation _selectedReservation;

        private ObservableCollection<AccommodationReservation> _reservations;

        private string logedIn;
        private string status;
        private int points;
        private bool _superGuest;
        private bool _isSelected;
        private int loginId;





        public ICommand CancelReservationCommand { get; }
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand RescheduleReservationCommand { get; }
        public ICommand ReviewsCommand { get; set; }
        public ICommand FocusReservationsCommand { get; }
        public ICommand OpenOptionsCommand { get; }
        public ICommand OpenShortcutCommand { get; }
        public ICommand AnywhereCommand { get; }
        public ICommand ForumCommand { get; }
        public MyReservationsOverviewViewModel()
        {
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();

            _service = new AccommodationReservationService(_accommodationReservationRepository, _guestRatingRepository, _userRepository);

            loginId = SignInForm.LoggedUser.Id;
            LoadUser();

            Reservations = new ObservableCollection<AccommodationReservation>(_service.GetReservations(loginId));
            

            RescheduleReservationCommand = new RelayCommand(RescheduleReservation);
            CancelReservationCommand = new RelayCommand(CancelReservation);
            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
            FocusReservationsCommand = new RelayCommand(FocusReservations);
            OpenOptionsCommand = new RelayCommand(OpenOptions);
            OpenShortcutCommand = new RelayCommand(param => OpenShortcut());
            AnywhereCommand = new RelayCommand(param => Anywhere());
            ForumCommand = new RelayCommand(param => OpenForum());
        }
        public MyReservationsOverviewViewModel(AccommodationReservation newReservation) : this()
        {
            SelectedReservation = Reservations.FirstOrDefault(r => r.id == newReservation.id);
        }

        public bool SuperGuest
        {
            get { return _superGuest; }
            set
            {
                _superGuest = value;
                OnPropertyChanged();
            }
        }
        public int Points
        {
            get { return points; }
            set
            {
                points = value;
                OnPropertyChanged();
            }
        }
        public string Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged();
            }
        }

        public string LogedUser
        {
            get { return logedIn; }
            set
            {
                logedIn = value;
                OnPropertyChanged();
            }
        }

        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
        public AccommodationReservation SelectedReservation
        {
            get { return _selectedReservation; }
            set
            {
                _selectedReservation = value;
                OnPropertyChanged();
                IsSelected = _selectedReservation != null;
            }
        }

        public ObservableCollection<AccommodationReservation> Reservations
        {
            get { return _reservations; }
            set
            {
                _reservations = value;
                OnPropertyChanged();
            }
        }


        
        public void Logout()
        {
            SignInForm signIn = new SignInForm();
            signIn.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();

        }

        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }

        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }

        private void Anywhere()
        {
            AnywhereOverview anywhere = new AnywhereOverview();
            anywhere.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }
        private void OpenForum()
        {
            ForumOverview forumOverview = new ForumOverview();
            forumOverview.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }

        public void SeeReservations()
        {
            MyReservationsOverview myReservations = new MyReservationsOverview();
            myReservations.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<MyReservationsOverview>().FirstOrDefault()?.Close();
        }
        private void RescheduleReservation(object parameter)
        {
            if (SelectedReservation != null)
            {
                
                RescheduleReservationOverview rescheduleReservation = new RescheduleReservationOverview(SelectedReservation);
                rescheduleReservation.Show();
            }
            else
            {
                MessageBox.Show("First select a reservation");
            }
        }
        private void CancelReservation(object parameter)
        {
            if (SelectedReservation != null)
            {
                List<AccommodationReservation> avalibleForCancelation = _service.GetCancellationReservations(loginId);
                bool canBeCancelled = false;
                foreach (AccommodationReservation reservation in avalibleForCancelation)
                {
                    if (SelectedReservation.id == reservation.id)
                    {
                        canBeCancelled = true;
                        _accommodationReservationRepository.RemoveReservation(SelectedReservation.id);
                        MessageBox.Show("Reservation successfully cancelled.");
                        RefreshReservations();
                        break;
                    }
                    
                }
                if (!canBeCancelled)
                {
                    MessageBox.Show("It is not possible to cancel the selected reservation, u can cancel " + SelectedReservation.accommodation.cancelationDays + " days before reservation starts");
                }

            }
            else
            {
                MessageBox.Show("Please select a reservation to cancel.");
            }
        }

        private void RefreshReservations()
        {
            int loginId = SignInForm.LoggedUser.Id;
            Reservations.Clear();
            foreach (var reservation in _service.GetReservations(loginId))
            {
                Reservations.Add(reservation);
            }
        }

        private void LoadUser()
        {
            LogedUser = SignInForm.LoggedUser.Username;
            int loginId = SignInForm.LoggedUser.Id;
            User guest = new User();
            guest = _service.GetById(loginId);
            Points = guest.points;
            SuperGuest = guest.superGuest;
            if (SuperGuest)
            {
                Status = "Super guest";
            }
            else
            {
                Status = "Guest";
            }
        }

        private void FocusReservations(object parameter)
        {
            if (Reservations != null && Reservations.Any())
            {
                SelectedReservation = Reservations.First();
                var mainWindow = Application.Current.MainWindow;
                if (mainWindow != null)
                {
                    var accommodationsListView = mainWindow.FindName("AccommodationsListView") as IInputElement;
                    if (accommodationsListView != null)
                    {
                        Keyboard.Focus(accommodationsListView);
                    }
                }
            }
        }
        private void OpenShortcut()
        {
            ShortcutOverview shortcutOverview = new ShortcutOverview();
            shortcutOverview.ShowDialog();
        }
        private void OpenOptions(object parameter)
        {
            var mainWindow = Application.Current.MainWindow;
            if (mainWindow != null)
            {
                var optionsMenu = UIHelpr.FindChild<MenuItem>(mainWindow, "OptionsMenu");
                if (optionsMenu != null)
                {
                    optionsMenu.IsSubmenuOpen = true;
                    optionsMenu.Focus();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
