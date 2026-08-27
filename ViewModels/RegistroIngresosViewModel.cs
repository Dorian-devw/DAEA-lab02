using System;
using System.Windows;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class RegistroIngresosViewModel : ViewModelBase
    {
        private Ingreso _nuevoIngreso;
        public Ingreso NuevoIngreso
        {
            get => _nuevoIngreso;
            set { _nuevoIngreso = value; OnPropertyChanged(); }
        }

        private string _pesoTexto;
        public string PesoTexto
        {
            get => _pesoTexto;
            set { _pesoTexto = value; OnPropertyChanged(); }
        }

        public RelayCommand GuardarCommand { get; }

        public RegistroIngresosViewModel()
        {
            ResetForm();
            GuardarCommand = new RelayCommand(ExecuteGuardar);
        }

        private void ResetForm()
        {
            NuevoIngreso = new Ingreso 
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
            if (NuevoIngreso == null) return;

            if (string.IsNullOrWhiteSpace(NuevoIngreso.Placa))
            {
                MessageBox.Show("Debe ingresar al menos la placa del vehículo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(PesoTexto) && double.TryParse(PesoTexto, out double peso))
            {
                NuevoIngreso.PesoIngreso = peso;
            }

            DataStore.Ingresos.Add(NuevoIngreso);
            MessageBox.Show("Ingreso registrado correctamente en el sistema.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            // Reiniciar formulario para seguir registrando sin cerrar la ventana
            ResetForm();
        }
    }
}


