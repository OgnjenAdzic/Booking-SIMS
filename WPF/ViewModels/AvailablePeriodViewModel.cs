using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.WPF.ViewModels
{
    public class AvailablePeriodViewModel : INotifyPropertyChanged
    {
        private string _checkIn;
        private string _checkOut;

        public string CheckIn
        {
            get { return _checkIn; }
            set
            {
                _checkIn = value;
                OnPropertyChanged(nameof(CheckIn));
            }
        }

        public string CheckOut
        {
            get { return _checkOut; }
            set
            {
                _checkOut = value;
                OnPropertyChanged(nameof(CheckOut));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
