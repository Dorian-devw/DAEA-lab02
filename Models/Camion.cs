using System;

namespace daea_lab02_fso.Models
{
    public class Camion
    {
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public double CapacidadToneladas { get; set; }
        public string Estado { get; set; } = "Operativo";
    }
}
