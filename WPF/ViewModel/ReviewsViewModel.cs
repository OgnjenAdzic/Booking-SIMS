using BookingApp.IRepository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BookingApp.Service;
using BookingApp.Model;
using BookingApp.WPF.View;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using BookingApp.Domain;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class ReviewsViewModel : INotifyPropertyChanged
    {
        private IGuestRatingRepository _guestRatingRepository;
        private IOwnerAccommodationRatingRepository _ownerAccommodationRatingRepository;

        private GuestRatingService guestRatingService;

        public ObservableCollection<GuestRating> GuestRatings { get; set; }

        private string logedIn;
        private string status;
        private int points;
        private bool _superGuest;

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
        public string LogedUser
        {
            get { return logedIn; }
            set
            {
                logedIn = value;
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

        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand CancelReservationsCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand ReviewsCommand { get; set; }
        public ICommand OpenOptionsCommand { get; }
        public ICommand OpenShortcutCommand { get; }
        public ICommand AnywhereCommand { get; }
        public ICommand ForumCommand { get; }
        public ReviewsViewModel()
        {
            _guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();
            _ownerAccommodationRatingRepository = Injector.CreateInstance<IOwnerAccommodationRatingRepository>();

            guestRatingService = new GuestRatingService(_guestRatingRepository, _ownerAccommodationRatingRepository);

            int loggedId = SignInForm.LoggedUser.Id;
            GuestRatings = new ObservableCollection<GuestRating>(guestRatingService.GetGuestRatings(loggedId));
            
            LoadUser();

            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            CancelReservationsCommand = new RelayCommand(param => CancelReservations());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
            OpenOptionsCommand = new RelayCommand(OpenOptions);
            OpenShortcutCommand = new RelayCommand(param => OpenShortcut());
            AnywhereCommand = new RelayCommand(param => Anywhere());
            ForumCommand = new RelayCommand(param => OpenForum());

        }

        private void LoadUser()
        {
            LogedUser = SignInForm.LoggedUser.Username;
            User guest = SignInForm.LoggedUser; 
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
        public void Logout()
        {
            SignInForm signIn = new SignInForm();
            signIn.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();

        }
        private void Anywhere()
        {
            AnywhereOverview anywhere = new AnywhereOverview();
            anywhere.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();
        }
        private void OpenForum()
        {
            ForumOverview forumOverview = new ForumOverview();
            forumOverview.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();
        }
        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();
        }

        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();
        }

        public void CancelReservations()
        {
            CancelMyReservationsOverview seeReservations = new CancelMyReservationsOverview();
            seeReservations.Show();
        }

        public void SeeReservations()
        {
            MyReservationsOverview myReservations = new MyReservationsOverview();
            myReservations.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<ReviewsOverview>().FirstOrDefault()?.Close();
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
