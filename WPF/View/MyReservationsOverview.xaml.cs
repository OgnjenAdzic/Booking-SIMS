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
using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.WPF.ViewModels;

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for MyReservationsOverview.xaml
    /// </summary>
    public partial class MyReservationsOverview : Window
    {

       
        public MyReservationsOverview()
        {
            InitializeComponent();
            this.DataContext = new MyReservationsOverviewViewModel();

        }

    }
}
