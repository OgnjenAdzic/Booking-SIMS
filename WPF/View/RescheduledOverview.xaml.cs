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

namespace BookingApp.WPF.View
{
    /// <summary>
    /// Interaction logic for RescheduledOverview.xaml
    /// </summary>
    public partial class RescheduledOverview : Window, INotifyPropertyChanged
    {
        public ObservableCollection<RescheduleReservations> rescheduleReservations { get; set; }
        private RescheduleReservationsRepository _repository;
        public RescheduledOverview()
        {
            InitializeComponent();
            this.DataContext = this;
            _repository = new RescheduleReservationsRepository();
            int logedIn = SignInForm.LoggedUser.Id;
            rescheduleReservations = new ObservableCollection<RescheduleReservations>(_repository.GetAllReservationsForReschedule(logedIn));
            
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
