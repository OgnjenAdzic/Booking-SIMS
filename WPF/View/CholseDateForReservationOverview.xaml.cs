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
using System.Windows.Shapes;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for CholseDateForReservationOverview.xaml
    /// </summary>
    public partial class CholseDateForReservationOverview : Window
    {
        public CholseDateForReservationOverview(Accommodation selectedAccommodation, int userId, DateTime start, DateTime end, int numGuest, int numDays)
        {
            InitializeComponent();
            this.DataContext = new CholseDateForReservationOverviewViewModel(selectedAccommodation, userId, start, end, numGuest, numDays);
        }
        
    }
}
