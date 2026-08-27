using System.Collections.ObjectModel;
using System.Windows;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class ConductoresViewModel : ViewModelBase
    {
        public ObservableCollection<Conductor> Conductores => DataStore.Conductores;

        private Conductor _nuevoConductor;
        public Conductor NuevoConductor
        {
            get => _nuevoConductor;
            set { _nuevoConductor = value; OnPropertyChanged(); }
        }

        public RelayCommand GuardarCommand { get; }

        public ConductoresViewModel()
        {
            NuevoConductor = new Conductor();
            GuardarCommand = new RelayCommand(ExecuteGuardar);
        }

        private void ExecuteGuardar(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NuevoConductor.Nombre))
            {
                MessageBox.Show("Ingrese un nombre de conductor", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Conductores.Add(NuevoConductor);
            MessageBox.Show("Conductor registrado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            NuevoConductor = new Conductor(); // reset form
        }
    }
}
