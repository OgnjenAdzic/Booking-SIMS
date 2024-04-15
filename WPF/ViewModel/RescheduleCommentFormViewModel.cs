using BookingApp.Model;
using BookingApp.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.WPF.ViewModel
{
    public class RescheduleCommentFormViewModel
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

        public RescheduleCommentFormViewModel(RescheduleReservations rescheduleReservations)
        {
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
