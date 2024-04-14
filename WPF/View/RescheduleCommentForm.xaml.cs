using BookingApp.Domain.Model;
using BookingApp.Repository;
using BookingApp.Service;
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

        private string _text;
        public string Text
        {
            get => _text;
            set
            {
                if (value != _text)
                {
                    _text = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private RescheduleReservations _selectedRescheduleReservation;


        private RescheduleReservationsService _rescheduleReservationsService;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public RescheduleCommentForm(RescheduleReservations rescheduleReservations)
        {
            InitializeComponent();
            Title = "Leave comment";
            DataContext = this;
            _selectedRescheduleReservation = rescheduleReservations;

            _rescheduleReservationsService = new RescheduleReservationsService();
        }

        
        

        private void SaveComment(object sender, RoutedEventArgs e)
        {

            _selectedRescheduleReservation.Comment = Text;
            _rescheduleReservationsService.DeclineRescheduleReservation(_selectedRescheduleReservation);

            Close();
        }

        private void Cancel(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
