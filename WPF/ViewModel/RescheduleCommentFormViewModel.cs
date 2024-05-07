using BookingApp.IRepository;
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
        public event PropertyChangedEventHandler PropertyChanged;

        private RescheduleReservations _selectedRescheduleReservation;

        private RescheduleReservationsService _rescheduleReservationsService;
        private string _text;

        private IRescheduleReservationsRepository _rescheduleReservationsRepository;
        private IAccommodationReservationRepository _accommodationReservationRepository;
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

        
        public RelayCommand SaveCommand { get; set; }

        public RelayCommand CancelCommand { get; set; }
        public RescheduleCommentFormViewModel(RescheduleReservations rescheduleReservations)
        {
            _selectedRescheduleReservation = rescheduleReservations;

            _rescheduleReservationsRepository = Injector.CreateInstance<IRescheduleReservationsRepository>();
            _accommodationReservationRepository = Injector.CreateInstance<IAccommodationReservationRepository>();

            _rescheduleReservationsService = new RescheduleReservationsService(_rescheduleReservationsRepository, _accommodationReservationRepository);
            SaveCommand = new RelayCommand(SaveComment, CanSaveComment);
            CancelCommand = new RelayCommand(CancelComment, CanCancelComment);
        }




        private void SaveComment(object sender)
        {

            _selectedRescheduleReservation.Comment = Text;
            _rescheduleReservationsService.DeclineRescheduleReservation(_selectedRescheduleReservation);

            //Close();
        }

        private bool CanSaveComment(object sender)
        {
            return true;
        }

        private void CancelComment(object sender)
        {
            
        }
        private bool CanCancelComment(object sender)
        {
            return true;
        }
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
