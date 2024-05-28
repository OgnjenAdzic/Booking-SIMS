using BookingApp.Model;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for AccommodationMonthsStatisticsView.xaml
    /// </summary>
    public partial class AccommodationMonthsStatisticsView : Page
    {
        public AccommodationMonthsStatisticsView(NavigationService navigationService, Accommodation accommodation,AccommodationStatistic yearStatistic)
        {
            InitializeComponent();
            DataContext = new AccommodationMonthsStatisticsViewModel(navigationService, accommodation,yearStatistic);
        }
    }
}
