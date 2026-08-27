using System;
using System.Collections.ObjectModel;
using System.Linq;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class ReporteIngresosViewModel : ViewModelBase
    {
        public ObservableCollection<Ingreso> TodosLosIngresos => DataStore.Ingresos;

        private ObservableCollection<Ingreso> _ingresosFiltrados;
        public ObservableCollection<Ingreso> IngresosFiltrados
        {
            get => _ingresosFiltrados;
            set { _ingresosFiltrados = value; OnPropertyChanged(); }
        }

        // Filtros
        public DateTime? FiltroFechaInicio { get; set; }
        public DateTime? FiltroFechaFin { get; set; }
        public string FiltroPlaca { get; set; } = string.Empty;
        public string FiltroNombreConductor { get; set; } = string.Empty;
        public string FiltroNombreProducto { get; set; } = string.Empty;

        public RelayCommand BuscarCommand { get; }

        public ReporteIngresosViewModel()
        {
            IngresosFiltrados = new ObservableCollection<Ingreso>(TodosLosIngresos);
            BuscarCommand = new RelayCommand(ExecuteBuscar);
        }

        private void ExecuteBuscar(object parameter)
        {
            var query = TodosLosIngresos.AsEnumerable();

            if (FiltroFechaInicio.HasValue)
                query = query.Where(x => x.FechaHora.Date >= FiltroFechaInicio.Value.Date);

            if (FiltroFechaFin.HasValue)
                query = query.Where(x => x.FechaHora.Date <= FiltroFechaFin.Value.Date);

            if (!string.IsNullOrWhiteSpace(FiltroPlaca))
                query = query.Where(x => !string.IsNullOrEmpty(x.Placa) && x.Placa.IndexOf(FiltroPlaca, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!string.IsNullOrWhiteSpace(FiltroNombreConductor))
                query = query.Where(x => !string.IsNullOrEmpty(x.NombreConductor) && x.NombreConductor.IndexOf(FiltroNombreConductor, StringComparison.OrdinalIgnoreCase) >= 0);

            if (!string.IsNullOrWhiteSpace(FiltroNombreProducto))
                query = query.Where(x => !string.IsNullOrEmpty(x.Producto) && x.Producto.IndexOf(FiltroNombreProducto, StringComparison.OrdinalIgnoreCase) >= 0);

            IngresosFiltrados = new ObservableCollection<Ingreso>(query.ToList());
        }
    }
}
