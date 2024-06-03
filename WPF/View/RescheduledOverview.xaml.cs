using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
using BookingApp.Doamin.Repository;
using BookingApp.WPF.ViewModel;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RescheduledOverview.xaml
    /// </summary>
    public partial class RescheduledOverview : Window
    {
      
        public RescheduledOverview()
        {
            InitializeComponent();
            this.DataContext = new RescheduledOverviewViewModel();



        }
        public RescheduledOverview(RescheduleReservations rescheduleReservations)
        {
            InitializeComponent();
            this.DataContext = new RescheduledOverviewViewModel(rescheduleReservations);
        }

        

    }
}
