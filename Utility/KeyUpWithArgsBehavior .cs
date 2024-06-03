using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interactivity;

namespace BookingApp.WPF.ViewModel
{
    public class KeyUpWithArgsBehavior : Behavior<UIElement>
    {
        public ICommand KeyUpCommand
        {
            get { return (ICommand)GetValue(KeyUpCommandProperty); }
            set { SetValue(KeyUpCommandProperty, value); }
        }

        public static readonly DependencyProperty KeyUpCommandProperty =
            DependencyProperty.Register("KeyUpCommand", typeof(ICommand), typeof(KeyUpWithArgsBehavior), new UIPropertyMetadata(null));
        
        
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.KeyUp += OnKeyUp;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.KeyUp -= OnKeyUp;
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            
            if (e.Key == Key.L)
            {
                
                if (KeyUpCommand != null && KeyUpCommand.CanExecute(e))
                {
                    KeyUpCommand.Execute(e.Key);
                }
            }
            if (e.Key == Key.Escape)
            {
                Window window = Window.GetWindow(AssociatedObject);
                if (window != null)
                {
                    window.Close();
                }
            }


        }

    }
}
