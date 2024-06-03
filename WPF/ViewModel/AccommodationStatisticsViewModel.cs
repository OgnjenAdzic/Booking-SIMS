using BookingApp.Doamin.Repository;
using BookingApp.IRepository;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.Utility;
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
using System.Windows;
using System.Windows.Navigation;

namespace BookingApp.WPF.ViewModel
{
    public class AccommodationStatisticsViewModel
    {
        public ObservableCollection<AccommodationStatistic> AccommodationStatistics { get; set; }
        public AccommodationStatistic SelectedStatistic { get; set; }



        private AccommodationService _accommodationService;
        
        public NavigationService NavService { get; set; }
        public Accommodation SelectedAccommodation { get; set; }

        public RelayCommand ViewMonthsCommand { get; set; }

        private AccommodationBussynessStatistic _bestYear;
        public AccommodationBussynessStatistic BestYear
        {
            get { return _bestYear; }
            set
            {
                _bestYear = value;
                OnPropertyChanged();
            }
        }


        public AccommodationStatisticsViewModel(NavigationService navigation, Accommodation accommodation)
        {
            _accommodationService = new AccommodationService(Injector.CreateInstance<IAccommodationRepository>(), Injector.CreateInstance<ILocationRepository>());

            SelectedAccommodation = accommodation;
            int loggedId = SignInForm.LoggedUser.Id;
            AccommodationStatistics = new ObservableCollection<AccommodationStatistic>(_accommodationService.GetStatisticsByAccommodation(accommodation.id));
            NavService = navigation;
            ViewMonthsCommand = new RelayCommand(ViewMonths_Click);

            BestYear = _accommodationService.GetBestYear(accommodation.id);
        }

        private void ViewMonths_Click(object sender)
        {
            if (SelectedStatistic == null)
            {
                MessageBox.Show("You have to select ");
                return;
            }
            AccommodationMonthsStatisticsView accommodationMonthStatisticsView = new AccommodationMonthsStatisticsView(NavService,SelectedAccommodation, SelectedStatistic);
            this.NavService.Navigate(accommodationMonthStatisticsView);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
