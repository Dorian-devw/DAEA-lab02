using System;
using System.Collections.ObjectModel;
using System.Linq;
using daea_lab02_fso.Models;

namespace daea_lab02_fso.ViewModels
{
    public class CargaResumen
    {
        public string TipoOperacion { get; set; } // "INGRESO" o "SALIDA"
        public string Placa { get; set; }
        public string Conductor { get; set; }
        public string Cliente { get; set; }
        public string Producto { get; set; }
        public double PesoKg { get; set; }
        public DateTime FechaHora { get; set; }
    }

    public class ReporteCargasViewModel : ViewModelBase
    {
        public ObservableCollection<CargaResumen> ListaCargas { get; set; } = new ObservableCollection<CargaResumen>();

        private double _totalPesoIngresos;
        public double TotalPesoIngresos
        {
            get => _totalPesoIngresos;
            set { _totalPesoIngresos = value; OnPropertyChanged(); }
        }

        private double _totalPesoSalidas;
        public double TotalPesoSalidas
        {
            get => _totalPesoSalidas;
            set { _totalPesoSalidas = value; OnPropertyChanged(); }
        }

        public ReporteCargasViewModel()
        {
            CargarDatos();
        }

        public void CargarDatos()
        {
            ListaCargas.Clear();

            foreach (var ing in DataStore.Ingresos)
            {
                ListaCargas.Add(new CargaResumen
                {
                    TipoOperacion = "INGRESO",
                    Placa = ing.Placa,
                    Conductor = ing.NombreConductor,
                    Cliente = ing.NombreCliente,
                    Producto = string.IsNullOrEmpty(ing.Producto) ? "Carga General" : ing.Producto,
                    PesoKg = ing.PesoIngreso,
                    FechaHora = ing.FechaHora
                });
            }

            foreach (var sal in DataStore.Salidas)
            {
                ListaCargas.Add(new CargaResumen
                {
                    TipoOperacion = "SALIDA",
                    Placa = sal.Placa,
                    Conductor = sal.NombreConductor,
                    Cliente = sal.NombreCliente,
                    Producto = string.IsNullOrEmpty(sal.Producto) ? "Carga General" : sal.Producto,
                    PesoKg = sal.PesoSalida,
                    FechaHora = sal.FechaHora
                });
            }

            TotalPesoIngresos = DataStore.Ingresos.Sum(x => x.PesoIngreso);
            TotalPesoSalidas = DataStore.Salidas.Sum(x => x.PesoSalida);
        }
    }
}
