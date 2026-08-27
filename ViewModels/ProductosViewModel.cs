using System;
using System.Collections.ObjectModel;
using System.Windows;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class ProductosViewModel : ViewModelBase
    {
        public ObservableCollection<Producto> Productos => DataStore.Productos;

        private Producto _nuevoProducto;
        public Producto NuevoProducto
        {
            get => _nuevoProducto;
            set { _nuevoProducto = value; OnPropertyChanged(); }
        }

        public RelayCommand GuardarCommand { get; }

        public ProductosViewModel()
        {
            NuevoProducto = new Producto();
            GuardarCommand = new RelayCommand(ExecuteGuardar);
        }

        private void ExecuteGuardar(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NuevoProducto.Nombre))
            {
                MessageBox.Show("Ingrese el nombre del producto.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataStore.Productos.Add(NuevoProducto);
            MessageBox.Show("Producto registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

            NuevoProducto = new Producto();
        }
    }
}
