using System;
using System.Collections.ObjectModel;

namespace daea_lab02_fso.Models
{
    public static class DataStore
    {
        public static ObservableCollection<Conductor> Conductores { get; set; } = new ObservableCollection<Conductor>();
        public static ObservableCollection<Ingreso> Ingresos { get; set; } = new ObservableCollection<Ingreso>();
        public static ObservableCollection<Salida> Salidas { get; set; } = new ObservableCollection<Salida>();
        public static ObservableCollection<Transportista> Transportistas { get; set; } = new ObservableCollection<Transportista>();
        public static ObservableCollection<Camion> Camiones { get; set; } = new ObservableCollection<Camion>();
        public static ObservableCollection<Producto> Productos { get; set; } = new ObservableCollection<Producto>();

        static DataStore()
        {
            // Carga de Camiones
            Camiones.Add(new Camion { Placa = "V2E-890", Marca = "Volvo", Modelo = "FH16", CapacidadToneladas = 30.0, Estado = "Operativo" });
            Camiones.Add(new Camion { Placa = "F5T-102", Marca = "Scania", Modelo = "R450", CapacidadToneladas = 28.5, Estado = "Operativo" });
            Camiones.Add(new Camion { Placa = "A9X-405", Marca = "Mercedes-Benz", Modelo = "Actros 2645", CapacidadToneladas = 32.0, Estado = "En Mantenimiento" });
            Camiones.Add(new Camion { Placa = "B4V-990", Marca = "International", Modelo = "ProStar", CapacidadToneladas = 26.0, Estado = "Operativo" });

            // Carga de Productos
            Productos.Add(new Producto { Codigo = "PRD-001", Nombre = "Concentrado de Cobre", Categoria = "Minerales", UnidadMedida = "TM", StockTotal = 1540.50 });
            Productos.Add(new Producto { Codigo = "PRD-002", Nombre = "Cemento Portland Tipo I", Categoria = "Construcción", UnidadMedida = "Sacos (42.5kg)", StockTotal = 8500.00 });
            Productos.Add(new Producto { Codigo = "PRD-003", Nombre = "Vigas de Acero H-100", Categoria = "Metalurgica", UnidadMedida = "Unidades", StockTotal = 420.00 });
            Productos.Add(new Producto { Codigo = "PRD-004", Nombre = "Granos de Maíz Seleccionado", Categoria = "Agroindustrial", UnidadMedida = "TM", StockTotal = 2300.75 });

            // Carga de transportistas
            Transportistas.Add(new Transportista { Ruc = "20100145891", RazonSocial = "TransPerú S.A.C.", Telefono = "(01) 458-9000", Direccion = "Av. Argentina 2450, Lima", Estado = "Activo" });
            Transportistas.Add(new Transportista { Ruc = "20548963214", RazonSocial = "Carga Express Norte", Telefono = "(044) 234-567", Direccion = "Panamericana Norte Km 550, Trujillo", Estado = "Activo" });
            Transportistas.Add(new Transportista { Ruc = "20489632517", RazonSocial = "Logística del Sur", Telefono = "(054) 607-890", Direccion = "Av. Parra 110, Arequipa", Estado = "Activo" });
            Transportistas.Add(new Transportista { Ruc = "20601245789", RazonSocial = "Transportes Andes", Telefono = "(064) 345-678", Direccion = "Calle Real 890, Huancayo", Estado = "Activo" });
            Transportistas.Add(new Transportista { Ruc = "20315489762", RazonSocial = "Sol de Oro Logistics", Telefono = "(01) 712-4000", Direccion = "Av. Néstor Gambetta 3400, Callao", Estado = "Activo" });

            // Carga de conductores basada en la lista oficial
            var listaConductores = new[]
            {
                new Conductor { Nombre = "AGUIRRE SAAVEDRA, JUAN ALEXIS", Licencia = "A-IIIc", Transporte = "TransPerú S.A.C." },
                new Conductor { Nombre = "AZAÑERO PILLACA, VIDAL HOTARU", Licencia = "A-IIIa", Transporte = "Carga Express Norte" },
                new Conductor { Nombre = "CARDENAS CUELLAR, ELIAS SALOMON", Licencia = "A-IIb", Transporte = "Logística del Sur" },
                new Conductor { Nombre = "CCAIHUARI TINTAYA, DIEGO ALEXIS", Licencia = "A-IIIb", Transporte = "Transportes Andes" },
                new Conductor { Nombre = "CHIRI RICSE, MANUEL FERNANDO", Licencia = "A-IIIc", Transporte = "Sol de Oro Logistics" },
                new Conductor { Nombre = "CHUMBIRAYCO PELAYO, XIMENA CAROLINA", Licencia = "A-IIa", Transporte = "TransPerú S.A.C." },
                new Conductor { Nombre = "DELGADO GOMEZ, JHEREMY STRONG", Licencia = "A-IIIc", Transporte = "Carga Express Norte" },
                new Conductor { Nombre = "FLORES REVATTA, EMANUEL JOSE JULIAN", Licencia = "A-IIIb", Transporte = "Logística del Sur" },
                new Conductor { Nombre = "FLORES TREJO, KEVIN ANTONIO", Licencia = "A-IIb", Transporte = "Transportes Andes" },
                new Conductor { Nombre = "GARCIA CCENCHO, CRISTIAN RUFINO", Licencia = "A-IIIc", Transporte = "Sol de Oro Logistics" },
                new Conductor { Nombre = "MENDOZA CALDERON, JUAN CARLOS", Licencia = "A-IIIa", Transporte = "TransPerú S.A.C." },
                new Conductor { Nombre = "MEZA PASTRANA, RONALDO ROMARIO", Licencia = "A-IIIb", Transporte = "Carga Express Norte" },
                new Conductor { Nombre = "NAVARRO TEJEDA, ALFREDO FABRIZZIO", Licencia = "A-IIIc", Transporte = "Logística del Sur" },
                new Conductor { Nombre = "RAMOS CHAMORRO, MILAGROS MADELEIN", Licencia = "A-IIa", Transporte = "Transportes Andes" },
                new Conductor { Nombre = "RAMOS ESCARRACHE, ELIENAI ASBEL", Licencia = "A-IIIa", Transporte = "Sol de Oro Logistics" },
                new Conductor { Nombre = "SALAS PEREZ, SANTIAGO AGUSTIN", Licencia = "A-IIIc", Transporte = "TransPerú S.A.C." },
                new Conductor { Nombre = "SANTOS ZUASNABAR, PAULO NICOLAS", Licencia = "A-IIb", Transporte = "Carga Express Norte" },
                new Conductor { Nombre = "SERVA MARIÑO, SERGIO", Licencia = "A-IIIb", Transporte = "Logística del Sur" },
                new Conductor { Nombre = "SINCA OROZCO, FRANK JOEL", Licencia = "A-IIIc", Transporte = "Transportes Andes" },
                new Conductor { Nombre = "TICONA MAMANI, MAYELA MILAGROS", Licencia = "A-IIa", Transporte = "Sol de Oro Logistics" },
                new Conductor { Nombre = "VALERIANO COLAN, CARLOS ALBERTO", Licencia = "A-IIIc", Transporte = "TransPerú S.A.C." }
            };

            foreach (var c in listaConductores)
            {
                Conductores.Add(c);
            }

            // Datos de prueba iniciales para Ingresos usando los datos cargados
            Ingresos.Add(new Ingreso { 
                TipoDocumento = "DNI", 
                NumeroDocumento = "47589632", 
                Placa = "V2E-890", 
                Turno = "Mañana", 
                NombreConductor = "AGUIRRE SAAVEDRA, JUAN ALEXIS", 
                NombreCliente = "Acme Minerals S.A.", 
                FechaHora = DateTime.Now.AddHours(-3), 
                PesoIngreso = 4500.50,
                Producto = "Concentrado de Cobre",
                Transporte = "TransPerú S.A.C."
            });

            Ingresos.Add(new Ingreso { 
                TipoDocumento = "DNI", 
                NumeroDocumento = "71245896", 
                Placa = "F5T-102", 
                Turno = "Mañana", 
                NombreConductor = "CARDENAS CUELLAR, ELIAS SALOMON", 
                NombreCliente = "Constructora del Pacífico", 
                FechaHora = DateTime.Now.AddHours(-1), 
                PesoIngreso = 6200.00,
                Producto = "Cemento Portland",
                Transporte = "Logística del Sur"
            });

            Ingresos.Add(new Ingreso { 
                TipoDocumento = "Carnet de Extranjería", 
                NumeroDocumento = "001254896", 
                Placa = "A9X-405", 
                Turno = "Tarde", 
                NombreConductor = "CHIRI RICSE, MANUEL FERNANDO", 
                NombreCliente = "Corporación Agroindustrial", 
                FechaHora = DateTime.Now, 
                PesoIngreso = 3850.75,
                Producto = "Granos Seleccionados",
                Transporte = "Sol de Oro Logistics"
            });

            // Datos de prueba iniciales para Salidas
            Salidas.Add(new Salida { 
                TipoDocumento = "DNI", 
                NumeroDocumento = "71548963", 
                Placa = "B4V-990", 
                Turno = "Mañana", 
                NombreConductor = "DELGADO GOMEZ, JHEREMY STRONG", 
                NombreCliente = "Aceros del Perú S.A.", 
                FechaHora = DateTime.Now.AddHours(-2), 
                PesoSalida = 5100.20,
                Producto = "Vigas de Acero",
                Transporte = "Carga Express Norte"
            });
        }
    }
}

