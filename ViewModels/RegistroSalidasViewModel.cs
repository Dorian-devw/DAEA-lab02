using System;
using System.Windows;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class RegistroSalidasViewModel : ViewModelBase
    {
        private Salida _nuevaSalida;
        public Salida NuevaSalida
        {
            get => _nuevaSalida;
            set { _nuevaSalida = value; OnPropertyChanged(); }
        }

        private string _pesoTexto;
        public string PesoTexto
        {
            get => _pesoTexto;
            set { _pesoTexto = value; OnPropertyChanged(); }
        }

        public RelayCommand GuardarCommand { get; }

        public RegistroSalidasViewModel()
        {
            ResetForm();
            GuardarCommand = new RelayCommand(ExecuteGuardar);
        }

        private void ResetForm()
        {
            NuevaSalida = new Salida 
            { 
                FechaHora = DateTime.Now, 
                TipoDocumento = "DNI", 
                Turno = "Mañana",
                NumeroDocumento = string.Empty,
                Placa = string.Empty,
                NombreConductor = string.Empty,
                NombreCliente = string.Empty,
                Producto = string.Empty,
                Transporte = string.Empty
            };
            PesoTexto = string.Empty;
        }

        private void ExecuteGuardar(object parameter)
        {
            if (NuevaSalida == null) return;

            if (string.IsNullOrWhiteSpace(NuevaSalida.Placa))
            {
                MessageBox.Show("Debe ingresar al menos la placa del vehículo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(PesoTexto) && double.TryParse(PesoTexto, out double peso))
            {
                NuevaSalida.PesoSalida = peso;
            }

            DataStore.Salidas.Add(NuevaSalida);
            MessageBox.Show("Salida registrada correctamente en el sistema.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            // Reiniciar formulario para seguir registrando sin cerrar la ventana
            ResetForm();
        }
    }
}
