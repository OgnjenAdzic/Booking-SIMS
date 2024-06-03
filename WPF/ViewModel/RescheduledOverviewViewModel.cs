using BookingApp.Doamin.Repository;
using BookingApp.Model;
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
using BookingApp.IRepository;
using System.Windows.Input;
using System.Windows.Controls;
using BookingApp.Domain;
using BookingApp.Service;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class RescheduledOverviewViewModel: INotifyPropertyChanged
    {
        public ObservableCollection<RescheduleReservations> rescheduleReservations { get; set; }
        private RescheduleReservations _selectedReservation;

        private IRescheduleReservationsRepository _repository;
        private IAccommodationReservationRepository _accommodationReservationRepository;

        private RescheduleReservationsService _rescheduleReservationsService;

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
        public RescheduleReservations SelectedReservation
        {
            get { return _selectedReservation; }
            set
            {
                _selectedReservation = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<RescheduleReservations> Reservations
        {
            get { return rescheduleReservations; }
            set
            {
                rescheduleReservations = value;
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
        public ICommand GeneratePDFReportCommand { get; }

        public ICommand AnywhereCommand { get; }
        public ICommand ForumCommand { get; }
        public RescheduledOverviewViewModel()
        {

            _repository = Injector.CreateInstance<IRescheduleReservationsRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();

            _rescheduleReservationsService = new RescheduleReservationsService(_repository, _accommodationReservationRepository);

            int logedIn = SignInForm.LoggedUser.Id;
            Reservations = new ObservableCollection<RescheduleReservations>(_repository.GetAllReservationsForReschedule(logedIn));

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
            GeneratePDFReportCommand = new RelayCommand(param => GenerateReport());
            AnywhereCommand = new RelayCommand(param => Anywhere());
            ForumCommand = new RelayCommand(param => OpenForum());
        }
        public RescheduledOverviewViewModel(RescheduleReservations rescheduleReservations) : this()
        {
            SelectedReservation = Reservations.FirstOrDefault(r => r.Id == rescheduleReservations.Id);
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
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();

        }

        public void Home()
        {
            Window1 w1 = new Window1();
            w1.Show();
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();
        }
        private void Anywhere()
        {
            AnywhereOverview anywhere = new AnywhereOverview();
            anywhere.Show();
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();
        }
        private void OpenForum()
        {
            ForumOverview forumOverview = new ForumOverview();
            forumOverview.Show();
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();
        }
        public void Evaluate()
        {
            EvaluateOwnerOverview evaluateOwner = new EvaluateOwnerOverview();
            evaluateOwner.Show();
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();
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
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();
        }

        public void RescheduleReservations()
        {
            RescheduledOverview rescheduled = new RescheduledOverview();
            rescheduled.Show();
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();
        }
        private void Reviews()
        {
            ReviewsOverview reviewsOverview = new ReviewsOverview();
            reviewsOverview.Show();
            Application.Current.Windows.OfType<RescheduledOverview>().FirstOrDefault()?.Close();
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
        public void GenerateReport()
        {
            string filePath = @"C:\Users\Ognjen\Desktop\report.pdf";
            _rescheduleReservationsService.GeneratePendingReservationsReport(SignInForm.LoggedUser.Id, filePath);
            MessageBox.Show($"Report generated at {filePath}");
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
