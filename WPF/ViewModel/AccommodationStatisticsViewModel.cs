using BookingApp.Doamin.Repository;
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
using System.Windows.Navigation;

namespace BookingApp.WPF.ViewModel
{
    public class AccommodationStatisticsViewModel
    {
        public ObservableCollection<AccommodationStatistic> AccommodationStatistics { get; set; }

        private AccommodationService _accommodationService;
        
        public NavigationService NavService { get; set; }
        public Accommodation SelectedAccommodation { get; set; }
        private IAccommodationReservationRepository _accommodationReservationRepository;
        private IRescheduleReservationsRepository _rescheduleReservationsRepository;

        public AccommodationStatisticsViewModel(NavigationService navigation, Accommodation accommodation)
        {
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();
            _rescheduleReservationsRepository = Injector.CreateInstance<IRescheduleReservationsRepository>();
            _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>(), Injector.CreateInstance<ILocationRepository>());

            SelectedAccommodation = accommodation;
            int loggedId = SignInForm.LoggedUser.Id;
            AccommodationStatistics = new ObservableCollection<AccommodationStatistic>((IEnumerable<AccommodationStatistic>)_accommodationService.GetAllByOwnerId(loggedId));
            NavService = navigation;
          
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
