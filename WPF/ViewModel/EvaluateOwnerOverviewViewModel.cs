using BookingApp.Model;
using BookingApp.WPF.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using BookingApp.Service;
using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using System.Linq;
using System.Windows.Controls;
using BookingApp.Domain;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class EvaluateOwnerOverviewViewModel : INotifyPropertyChanged
    {
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepositroy;
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IGuestRatingRepository _guestRatingRepository;
        private IUserRepository _userRepository;

        private OwnerAccommodationRatingService _service;
        private AccommodationReservation _selectedReservation;
        private ObservableCollection<AccommodationReservation> _reservations;

        private string logedIn;
        private string status;
        private int points;
        private bool _superGuest;
        private bool _isSelected;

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
        public ObservableCollection<AccommodationReservation> Reservations
        {
            get { return _reservations; }
            set
            {
                _reservations = value;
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
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }

        public ICommand RateOwnerCommand { get; private set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand ReviewsCommand { get; set; }
        public ICommand OpenOptionsCommand { get; }
        public ICommand OpenShortcutCommand { get; }
        public ICommand FocusFirstCommand { get; }
        public ICommand AnywhereCommand { get; }
        public ICommand ForumCommand { get; }

        public EvaluateOwnerOverviewViewModel()
        {
            _ownerAccommodationRatingRepositroy = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _userRepository = Injector.CreateInstance<IUserRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();

            _service = new OwnerAccommodationRatingService(_ownerAccommodationRatingRepositroy, _accommodationReservationRepository, _guestRatingRepository, _userRepository);

            RateOwnerCommand = new RelayCommand(param => RateOwner());
            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
            OpenOptionsCommand = new RelayCommand(OpenOptions);
            OpenShortcutCommand = new RelayCommand(param => OpenShortcut());
            FocusFirstCommand = new RelayCommand(FocusFirst);
            AnywhereCommand = new RelayCommand(param => Anywhere());
            ForumCommand = new RelayCommand(param => OpenForum());

            LoadReservations();
            LoadUser();
        }

        private void LoadReservations()
        {
            int loginId = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<AccommodationReservation>(_service.GetAllReservationsForRating(loginId));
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

        private void RateOwner()
        {
            if (SelectedReservation == null)
            {
                MessageBoxResult result = MessageBox.Show("Must Select Reservation");
                return;
            }

            RatingOwnerForm ratingOwnerForm = new RatingOwnerForm(SelectedReservation);
            ratingOwnerForm.ShowDialog();
            UpdateWindow();
        }

        private void UpdateWindow()
        {
            int loggedId = SignInForm.LoggedUser.Id;
            Reservations.Clear();

            foreach (AccommodationReservation reservation in _service.GetAllReservationsForRating(loggedId))
            {
                Reservations.Add(reservation);
            }
        }
        public void Logout()
        {
            SignInForm signIn = new SignInForm();
            signIn.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();

        }
        private void Anywhere()
        {
            AnywhereOverview anywhere = new AnywhereOverview();
            anywhere.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }
        private void OpenForum()
        {
            ForumOverview forumOverview = new ForumOverview();
            forumOverview.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }
        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }

        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }



        public void SeeReservations()
        {
            MyReservationsOverview myReservations = new MyReservationsOverview();
            myReservations.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<EvaluateOwnerOverview>().FirstOrDefault()?.Close();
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
        private void FocusFirst(object parameter)
        {
            if (Reservations != null && Reservations.Any())
            {
                SelectedReservation = Reservations.First();
                var mainWindow = Application.Current.MainWindow;
                if (mainWindow != null)
                {
                    var accommodationsListView = mainWindow.FindName("AccommodationsListView") as ListView;
                    if (accommodationsListView != null && accommodationsListView.Items.Count > 0)
                    {
                        var firstItemContainer = accommodationsListView.ItemContainerGenerator.ContainerFromItem(accommodationsListView.Items[0]) as ListViewItem;
                        if (firstItemContainer != null)
                        {
                            firstItemContainer.Focus();
                        }
                    }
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
