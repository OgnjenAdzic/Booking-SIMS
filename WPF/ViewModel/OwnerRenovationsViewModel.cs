using BookingApp.Domain.Model;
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
using System.Windows;
using System.Windows.Navigation;
using BookingApp.Utility;

namespace BookingApp.WPF.ViewModel
{
    public class OwnerRenovationsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Renovation> Renovations { get; set; }

        private RenovationService _renovationService;
        public RelayCommand RenovateClickCommand { get; set; }
        public RelayCommand CancelRenovationCommand { get; set; }
        public Renovation SelectedRenovation { get; set; }
        private Accommodation SelectedAccommodation { get; set; }
        public NavigationService NavService { get; set; }
        public OwnerRenovationsViewModel(NavigationService navService,Accommodation accommodation)
        {
            SelectedAccommodation = accommodation;
            _renovationService = new RenovationService();
            RenovateClickCommand = new RelayCommand(CancelRenovation_Click);

            CancelRenovationCommand = new RelayCommand(CancelRenovation_Click);
            Renovations = new ObservableCollection<Renovation>(_renovationService.GetAllByAccomodationId(SelectedAccommodation.id));
            NavService = navService;
        }
        private void RefreshView()
        {
            Renovations.Clear();

            foreach (Renovation renovation in _renovationService.GetAllByAccomodationId(SelectedAccommodation.id))
            {
                Renovations.Add(renovation);
            }
        }
        private void CancelRenovation_Click(object obj)
        {
            if (obj is Renovation selectedRenovation)
            {
                Renovation renovation = _renovationService.DeclineRenovations(selectedRenovation.Id);
                if (renovation == null)
                {
                    MessageBox.Show("It has been less than 5 days since the end date of the renovation.");
                    return;
                }
                RefreshView();
            }
            
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        
       



    }
}
