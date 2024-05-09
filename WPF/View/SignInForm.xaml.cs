using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Model.Enums;
using BookingApp.Service;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for SignInForm.xaml
    /// </summary>
    public partial class SignInForm : Window
    {

        private readonly UserRepository _repository;
        private AccommodationReservationService _accommodationReservationService;
        private RescheduleReservationsRepository _rescheduleReservationsRepository;

        private IAccommodationReservationRepository accommodationReservationRepository;
        private IGuestRatingRepository guestRatingRepository;


        public static User LoggedUser { get; set; } 

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (value != _username)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public SignInForm()
        {
            InitializeComponent();
            DataContext = this;
            _repository = new UserRepository();

            accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            guestRatingRepository = Injector.CreateInstance<IGuestRatingRepository>();

            _accommodationReservationService = new AccommodationReservationService(accommodationReservationRepository, guestRatingRepository);

            _rescheduleReservationsRepository = new RescheduleReservationsRepository();
        }

        private void SignIn(object sender, RoutedEventArgs e)
        {
            User user = _repository.GetByUsername(Username);
            if (user != null)
            {
                if(user.Password == txtPassword.Password)
                {
                    

                    LoggedUser = user;
                   
                    if(user.Type == UserType.GUEST)
                    {

                        //AccommodationOverview accommodationOverview = new AccommodationOverview();
                        //accommodationOverview.Show();
                        Window1 w = new Window1();
                        w.Show();
                        //ReviewsOverview r = new ReviewsOverview();
                        //r.Show();
                        Close();
                        List<RescheduleReservations> rescheduleReservations = _rescheduleReservationsRepository.GetRescheduledAnswers(LoggedUser.Id);
                        Close();
                        if (rescheduleReservations.Count > 0)
                        {
                            MessageBoxResult result = MessageBox.Show("You have " + rescheduleReservations.Count + " answers for reschedule.");
                        }
                        

                    }
                    else if (user.Type == UserType.OWNER)
                    {
                        OwnerHomePage ownerHomePage = new OwnerHomePage();
                        ownerHomePage.Show();
                        List<AccommodationReservation> reservationsForRating = _accommodationReservationService.GetAllOwnerReservationsForRating(LoggedUser.Id);
                        if (reservationsForRating.Count > 0)
                        {
                            MessageBoxResult result = MessageBox.Show("You have " + reservationsForRating.Count + " reservations for rating");
                        }
                    }
                    else if (user.Type == UserType.GUIDE)
                    {

                    }
                    else
                    {

                    }
                    

                    
                } 
                else
                {
                    MessageBox.Show("Wrong password!");
                }
            }
            else
            {
                MessageBox.Show("Wrong username!");
            }
            
        }
    }
}
