using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace daea_lab02_fso.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private string _usuario;
        public string Usuario
        {
            get => _usuario;
            set { _usuario = value; OnPropertyChanged(); }
        }

        private string _mensajeValidacion;
        public string MensajeValidacion
        {
            get => _mensajeValidacion;
            set { _mensajeValidacion = value; OnPropertyChanged(); }
        }

        public RelayCommand LoginCommand { get; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(ExecuteLogin);
        }

        private void ExecuteLogin(object parameter)
        {
            if (parameter is PasswordBox pwBox)
            {
                var password = pwBox.Password;
                if (Usuario == "admin" && password == "admin")
                {
                    MensajeValidacion = string.Empty;
                    Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;

                    var menuWindow = new daea_lab02_fso.Views.MenuWindow();
                    Application.Current.MainWindow = menuWindow;
                    menuWindow.Show();

                    var loginWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w is daea_lab02_fso.MainWindow);
                    loginWindow?.Close();
                }
                else
                {
                    MensajeValidacion = "Usuario o contraseña incorrectos.";
                }
            }
        }
    }
}
