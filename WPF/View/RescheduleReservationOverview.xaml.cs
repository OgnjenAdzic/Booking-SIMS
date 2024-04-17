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
using BookingApp.Model.Enums;
using BookingApp.Doamin.Repository;
using BookingApp.WPF.ViewModel;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RescheduleReservationOverview.xaml
    /// </summary>

    public partial class RescheduleReservationOverview : Window
    {
        private readonly RescheduleReservationOverviewViewModel _viewModel;

        public RescheduleReservationOverview(AccommodationReservation selected)
        {
            InitializeComponent();
            _viewModel = new RescheduleReservationOverviewViewModel(selected);
            DataContext = _viewModel;
        }
    }
}
