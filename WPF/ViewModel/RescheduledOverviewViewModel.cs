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

namespace BookingApp.WPF.ViewModel
{
    public class RescheduledOverviewViewModel: INotifyPropertyChanged
    {
        public ObservableCollection<RescheduleReservations> rescheduleReservations { get; set; }
        private IRescheduleReservationsRepository _repository;
        private string logedIn;
        private string status;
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
        public ICommand LogoutCommand { get; set; }
        public ICommand EvaluateCommand { get; set; }
        public ICommand CancelReservationsCommand { get; set; }
        public ICommand SeeReservationsCommand { get; set; }
        public ICommand RescheduleReservationsCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand ReviewsCommand { get; set; }
        public RescheduledOverviewViewModel()
        {

            _repository = Injector.CreateInstance<IRescheduleReservationsRepository>();
            int logedIn = SignInForm.LoggedUser.Id;
            rescheduleReservations = new ObservableCollection<RescheduleReservations>(_repository.GetAllReservationsForReschedule(logedIn));

            LoadUser();

            LogoutCommand = new RelayCommand(param => Logout());
            EvaluateCommand = new RelayCommand(param => Evaluate());
            CancelReservationsCommand = new RelayCommand(param => CancelReservations());
            SeeReservationsCommand = new RelayCommand(param => SeeReservations());
            RescheduleReservationsCommand = new RelayCommand(param => RescheduleReservations());
            HomeCommand = new RelayCommand(param => Home());
            ReviewsCommand = new RelayCommand(param => Reviews());
        }

        private void LoadUser()
        {
            LogedUser = SignInForm.LoggedUser.Username;
            if (SignInForm.LoggedUser.Type == UserType.OWNER)
            {
                Status = "Owner";
            }
            else if (SignInForm.LoggedUser.Type == UserType.GUEST)
            {
                Status = "Guest";
            }
            else
            {
                Status = "Tourist";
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
        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
