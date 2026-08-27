using System;
using System.Collections.ObjectModel;
using System.Windows;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class CamionesViewModel : ViewModelBase
    {
        public ObservableCollection<Camion> Camiones => DataStore.Camiones;

        private Camion _nuevoCamion;
        public Camion NuevoCamion
        {
            get => _nuevoCamion;
            set { _nuevoCamion = value; OnPropertyChanged(); }
        }

        public RelayCommand GuardarCommand { get; }

        public CamionesViewModel()
        {
            NuevoCamion = new Camion();
            GuardarCommand = new RelayCommand(ExecuteGuardar);
        }

        private void ExecuteGuardar(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NuevoCamion.Placa))
            {
                MessageBox.Show("Ingrese la placa del vehículo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataStore.Camiones.Add(NuevoCamion);
            MessageBox.Show("Camión registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            NuevoCamion = new Camion();
        }
    }
}
