using BookingApp.Domain.Model;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for OwnerRenovationsView.xaml
    /// </summary>
    public partial class OwnerRenovationsView : Page
    {
        public ObservableCollection<Renovation> Renovations { get; set; }

        private RenovationService _renovationService;
        public RelayCommand RenovateClickCommand { get; set; }
        public Renovation SelectedRenovation { get; set; }
        private Accommodation SelectedAccommodation { get; set; }
        public OwnerRenovationsView(Accommodation accommodation)
        {
            InitializeComponent();

            this.DataContext = new OwnerRenovationsViewModel(this.NavigationService,accommodation);
            
   
        }

        
    }
}
