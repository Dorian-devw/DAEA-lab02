using System.Windows;

namespace daea_lab02_fso
{
    public partial class App : Application
    {
        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Ocurrió un error en la aplicación:\n\n{e.Exception.Message}\n\nDetalle técnico:\n{e.Exception.StackTrace}", 
                            "Aviso del Sistema", MessageBoxButton.OK, MessageBoxImage.Warning);
            e.Handled = true; // Evita que la aplicación se cierre repentinamente
        }
    }
}

