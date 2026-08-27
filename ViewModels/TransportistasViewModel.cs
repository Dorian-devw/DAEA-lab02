using System;
using System.Collections.ObjectModel;
using System.Windows;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class TransportistasViewModel : ViewModelBase
    {
        public ObservableCollection<Transportista> Transportistas => DataStore.Transportistas;

        private Transportista _nuevoTransportista;
        public Transportista NuevoTransportista
        {
            get => _nuevoTransportista;
            set { _nuevoTransportista = value; OnPropertyChanged(); }
        }

        public RelayCommand GuardarCommand { get; }

        public TransportistasViewModel()
        {
            NuevoTransportista = new Transportista();
            GuardarCommand = new RelayCommand(ExecuteGuardar);
        }

        private void ExecuteGuardar(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NuevoTransportista.RazonSocial))
            {
                MessageBox.Show("Ingrese la razón social de la empresa transportista.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataStore.Transportistas.Add(NuevoTransportista);
            MessageBox.Show("Transportista registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            NuevoTransportista = new Transportista();
        }
    }
}
