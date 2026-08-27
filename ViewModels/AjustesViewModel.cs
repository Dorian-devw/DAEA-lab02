using System.Windows;

namespace daea_lab02_fso.ViewModels
{
    public class AjustesViewModel : ViewModelBase
    {
        private string _nombreEmpresa = "Laboratorio 02 - DAEA Systems";
        public string NombreEmpresa
        {
            get => _nombreEmpresa;
            set { _nombreEmpresa = value; OnPropertyChanged(); }
        }

        private string _sucursal = "Planta Principal - Callao";
        public string Sucursal
        {
            get => _sucursal;
            set { _sucursal = value; OnPropertyChanged(); }
        }

        private bool _imprimirTicketAuto = true;
        public bool ImprimirTicketAuto
        {
            get => _imprimirTicketAuto;
            set { _imprimirTicketAuto = value; OnPropertyChanged(); }
        }

        private bool _notificacionesPeso = true;
        public bool NotificacionesPeso
        {
            get => _notificacionesPeso;
            set { _notificacionesPeso = value; OnPropertyChanged(); }
        }

        public RelayCommand GuardarAjustesCommand { get; }

        public AjustesViewModel()
        {
            GuardarAjustesCommand = new RelayCommand(ExecuteGuardarAjustes);
        }

        private void ExecuteGuardarAjustes(object parameter)
        {
            MessageBox.Show("Ajustes del sistema guardados correctamente.", "Configuración", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
