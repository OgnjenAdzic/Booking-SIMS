using BookingApp.WPF.ViewModel;
using System.Windows;

namespace BookingApp.WPF.View
{
    public partial class AccommodationOverview : Window
    {
        public AccommodationOverview()
        {
            InitializeComponent();
            DataContext = new AccommodationOverviewViewModel();
        }
    }
}
