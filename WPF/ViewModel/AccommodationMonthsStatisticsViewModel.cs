using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.DTO;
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
    public class AccommodationMonthsStatisticsViewModel
    {
        public ObservableCollection<AccommodationMonthStatistics> AccommodationMonthStatistics { get; set; }

        private AccommodationService _accommodationService;

        public NavigationService NavService { get; set; }
        public AccommodationStatistic SelectedStatistic { get; set; }
        public Accommodation SelectedAccommodation { get; set; }

        public AccommodationMonthsStatisticsViewModel(NavigationService navigation, Accommodation accommodation, AccommodationStatistic yearStatistic)
        {
            _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>(), Injector.CreateInstance<ILocationRepository>());

            SelectedStatistic = yearStatistic;
            SelectedAccommodation = accommodation;
            int loggedId = SignInForm.LoggedUser.Id;
            AccommodationMonthStatistics = new ObservableCollection<AccommodationMonthStatistics>(_accommodationService.GetMonthStatisticsByAccommodation(accommodation.id, SelectedStatistic.Year));
            NavService = navigation;

        }
        
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
