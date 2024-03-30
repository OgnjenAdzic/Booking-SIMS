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
using BookingApp.Model;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for RescheduleReservationOverview.xaml
    /// </summary>
    public partial class RescheduleReservationOverview : Window
    {
        public AccommodationReservation SelectedReservation;
        public RescheduleReservationOverview(AccommodationReservation selected)
        {
            InitializeComponent();
            this.DataContext = this;
            SelectedReservation = selected;
        }

        private void Confirme(object sender, RoutedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
