using BookingApp.Model;
using BookingApp.Doamin.Repository;
using BookingApp.Service;
using BookingApp.WPF.ViewModel;
using System;
using System.Collections.Generic;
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

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RescheduleCommentForm.xaml
    /// </summary>
    public partial class RescheduleCommentForm : Window
    {
        public RescheduleCommentForm(RescheduleReservations rescheduleReservations)
        {
            InitializeComponent();
            Title = "Leave comment";
            DataContext = new RescheduleCommentFormViewModel(rescheduleReservations);
          
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
