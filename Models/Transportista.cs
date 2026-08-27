using System;

namespace daea_lab02_fso.Models
{
    public class Transportista
    {
        public string Ruc { get; set; }
        public string RazonSocial { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string Estado { get; set; } = "Activo";
    }
}
