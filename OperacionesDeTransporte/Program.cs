using System.Linq;
bool active = true ;

List<Conductor> conductores = new List<Conductor>();
List<Vehiculo> vehiculos = new List<Vehiculo>();
List<Servicio> servicios = new List<Servicio>();
int idServicio = 0; 
while (active)
{
    Console.WriteLine(@"--- Sistema de Gestión de Transporte ---
1 Registrar conductor
2 Registrar vehículo
3 Registrar servicio de transporte
4 Asignar conductor y vehículo a servicio
5 Iniciar servicio
6 Finalizar servicio
7 Consultar servicios
8 Consultar conductores y vehículos
9 Reportes operativos
10 Salir"); 
    Console.Write("Ingrese una opcion: ");
    if (!int.TryParse(Console.ReadLine(), out int opcion))
    {
        Console.Clear();
        Console.Write("!Opcion no valida!");
    }

    switch (opcion)
    {
        case 1 :
            string estado = "Disponible";
            Console.Write("Numero de documento: ");
            if (!int.TryParse(Console.ReadLine(), out int documento))
            {
                Console.WriteLine("\nLa numero de documento invalido\n");
            }
            var repeat = conductores.FirstOrDefault(u => u.Identificacion == documento);
            if (repeat != null)
            {
                Console.Clear();
                Console.WriteLine("\n  Documento ya registrado anteriormente  \n");
                break;
            }
        
            Console.Write("Nombre del conductor: ");
            string name = Console.ReadLine();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("\n el nombre es requerido  \n ");
                break;
            }
            Console.Write("Licencia del conductor: ");
            string licencia = Console.ReadLine();
            if (string.IsNullOrEmpty(licencia))
            {
                Console.WriteLine("\n La licencia es requerida \n");
                break;
            } 
            var conductor = new Conductor(documento, name,  licencia, estado); 
            conductores.Add(conductor); 
            Console.WriteLine($"Conductor {conductor.Nombre} creado con exito");
            break;
        case 2 :
            String tipoVehiculo = "";
            String estadoVehiculo = "Disponible"; 
            Console.Write("\nNumero de placa: ");
            String placa = Console.ReadLine();
            var placaRepeat = vehiculos.FirstOrDefault(u => u.Placa == placa);
            if (placaRepeat != null)
            {
                Console.WriteLine("\nPlaca ya registrada\n");
                break;
            }
            if (string.IsNullOrWhiteSpace(placa))
            { 
                Console.WriteLine("\n La placa es requerida \n");
                break;
            }
            Console.Write("Seleccione un tipo de vehiculo \n1) carro \n2) camion \n3) moto \nSeleccion:  ");
            if (!int.TryParse(Console.ReadLine(), out int typeVehicle))
            {
                Console.WriteLine("\nel tipo de vehiculo es invalido\n");
                break;
            }

            switch (typeVehicle)
            {
                case 1 :
                    tipoVehiculo = "carro" ; 
                    break;
                case 2 :
                    tipoVehiculo = "Camion" ;
                    break;
                case 3 :
                    tipoVehiculo = "moto";
                    break;
                default:
                    Console.WriteLine("\n El tipo de vehiculo no es valido\n");
                    break; 
            }
            Console.Write("Capacidad del vehiculo: ");
            if (!int.TryParse(Console.ReadLine(), out int capacidad))
            {
                Console.WriteLine("\nCapacidad no valida\n");
                break;
            }

            if (capacidad <= 0)
            {
                Console.WriteLine("\n La capacidad no puede ser menor o igual a 0. \n");
                break;
            }
            var vehiculo = new Vehiculo(placa, tipoVehiculo, capacidad, estadoVehiculo);
            vehiculos.Add(vehiculo);
            Console.WriteLine("\n Vehiculo registrado con exito. \n");
            break;
        case 3 :
            string estadoServicio = "Pendiente";
            int costo = 0; 
            Console.Write("Origen: ");
            String origen = Console.ReadLine();
            if (string.IsNullOrEmpty(origen))
            {
                Console.WriteLine("\nEl origen es obligatorio.\n");
                break;
            }
            Console.Write("Destino: ");
            String destino = Console.ReadLine();
            if (string.IsNullOrEmpty(destino))
            {
                Console.WriteLine("\nEl Destino es obligatorio.\n");
                break;
            } 
            Console.Write("Distancia (km): ");
            if (!int.TryParse(Console.ReadLine(), out int distancia))
            {
                Console.WriteLine("\nDistancia no valida\n");
            }

            if (distancia <= 0)
            {
                Console.WriteLine("\nLa distancia no puede ser menor o igual a 0\n");
            }

            var servicio = new Servicio(idServicio++, origen, destino, distancia, estadoServicio, costo); 
            servicios.Add(servicio);
            Console.WriteLine($"\nServicio con el id {servicio.Id} registrado con exito.\n");
            break;
        case 4 :
            var sinAsignar = servicios.Where(s => s.Estado == "Pendiente").ToList();
            if (sinAsignar.Count == 0)
            {
                Console.WriteLine("No hay servicios pendientes. "); 
                break;
            } 
            Console.WriteLine("Servicios pendientes");
            foreach (var s in sinAsignar)
            {
                Console.WriteLine($"ID: {s.Id} | {s.Origen} ->  {s.Destino} | {s.Distancia} km" +
                                  $"Conductor: {(s.ConductorAsignado?.Nombre ?? " Sin asignar ")} |" +
                                  $"Vehiculo: {(s.VehiculoAsignado?.Placa ?? " Sin asignar ")}" 
                    );
            }            
            Console.Write("Id del servicio: ");
            if (!int.TryParse(Console.ReadLine(), out int idAsignar))
            {
                Console.WriteLine("Id no valido");
                break;
            }
            var servicioAsignar = servicios.FirstOrDefault(s => s.Id == idAsignar &&  s.Estado == "Pendiente");
            if (servicioAsignar == null)
            {
                Console.WriteLine("\nServicio no encontrado.\n");
                break;
            }

            if (servicioAsignar.ConductorAsignado != null)
            {
                Console.WriteLine($"Conductor asignado: {servicioAsignar.ConductorAsignado.Nombre}");
            }
            else
            {
                var condDisponible = conductores.Where(c => c.Estado == "Disponible").ToList();
                Console.WriteLine("\nConductores disponibles");
                foreach (var cond in condDisponible)
                    Console.WriteLine($"Documento: {cond.Identificacion} | nombre : {cond.Nombre} | licencia:  {cond.Licencia}");
                
                Console.WriteLine("\nSeleccione el documento del conductor: ");
                if (!int.TryParse(Console.ReadLine(), out int idConduc))
                {
                  Console.Write("Documento no valido");  
                  break;
                }
                
                var condElegido =  condDisponible.FirstOrDefault(c => c.Identificacion == idConduc );
                if (condElegido == null)
                {
                    Console.WriteLine("Conductor no encontrado. ");
                    return; 
                }
                servicioAsignar.ConductorAsignado = condElegido;
                condElegido.Estado = "En servicio";
            }

            if (servicioAsignar.VehiculoAsignado != null)
            {
                Console.WriteLine($"Vehiculo asignado: {servicioAsignar.VehiculoAsignado.Placa} | Tipo: {servicioAsignar.VehiculoAsignado.TipoVehiculo} | Capacidad: {servicioAsignar.VehiculoAsignado.Capacidad} .");
            }
            else
            {
                var vehcielDisponible = vehiculos.Where(c => c.Estado == "Disponible").ToList();
                Console.WriteLine("\nVehiculos disponibles \n");
                if (vehcielDisponible.Count == 0)
                {
                    Console.WriteLine("Ningun vehiculo disponible.");
                    break;
                }
                
                foreach (var vD in vehcielDisponible)
                    Console.WriteLine($"Placa: {vD.Placa} | Tipo: {vD.TipoVehiculo}  | Capacidad: {vD.Capacidad} .");
                
                Console.Write("Seleccione la placa del vehiculo: ");
                String vehiAsig = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(vehiAsig))
                {
                    Console.WriteLine("El campo no puede estar vacio. ");
                }

                var vehiElegido = vehiculos.FirstOrDefault(v => v.Placa == vehiAsig);
                if (vehiElegido == null)
                {
                    Console.WriteLine("Vehiculo no encontrado.");
                    return; 
                }
                
                servicioAsignar.VehiculoAsignado = vehiElegido;
                vehiElegido.Estado = "En servicio";
            }
            Console.WriteLine($"\nId servicio: {servicioAsignar.Id} | conductor: {servicioAsignar.ConductorAsignado.Nombre} | vehiculo: {servicioAsignar.VehiculoAsignado.Placa} registrados con exito. \n");
            break;
        case 5 :
            var listos = servicios.Where(s=> s.Estado == "Pendiente" && s.VehiculoAsignado != null && s.ConductorAsignado != null).ToList();
            if (listos.Count == 0)
            {
                Console.WriteLine("Ningun servicio registrado.");
                break;
            }
            foreach (var s in listos)
                Console.WriteLine($"ID: {s.Id} | {s.Origen} -> {s.Destino} | Conductor: {s.ConductorAsignado.Nombre} | Vehículo: {s.VehiculoAsignado.Placa}");
            Console.Write("Seleccione un servicio: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Dato no valido.");
                break;
            }
            var inicioServicio = listos.FirstOrDefault(s => s.Id == id);
            if (inicioServicio == null)
            {
                Console.WriteLine("Servicio no encontrado.");
                break;
            }
            inicioServicio.Estado = "En curso";
            Console.WriteLine($"Servicio: {inicioServicio.Id} iniciado | Estado: {inicioServicio.Estado}");
            break;
        case 6 :
            var enCurso =  servicios.Where(s => s.Estado == "En curso").ToList();
            if (enCurso.Count == 0)
            {
                Console.WriteLine("Ningun servicio en curso.");
                break;
            }

            foreach (var s in enCurso)
                Console.WriteLine($"Id: {s.Id}| {s.Origen} -> {s.Destino} | Condunctor: {s.ConductorAsignado} | Vehiculo: {s.VehiculoAsignado.Placa}");
            
            Console.Write($"Selecciona un servicio: ");
            if (!int.TryParse(Console.ReadLine(), out int servicioId))
            {
                Console.WriteLine("Dato no valido.");
                break;
            }
            var servicioElegido = enCurso.FirstOrDefault(s => s.Id == servicioId);
            if (servicioElegido == null)
            {
                Console.WriteLine("Servicio no encontrado.");
                break;
            }

            decimal tarifa = servicioElegido.VehiculoAsignado.TipoVehiculo.ToLower() switch
            {
                "carro" => 1500m,
                "moto" => 2000m,
                "camion" => 2500m,
                _ => 1200m
            };
            servicioElegido.Costo = (decimal)servicioElegido.Distancia * tarifa;  
            servicioElegido.ConductorAsignado.Estado = "Disponible";
            servicioElegido.VehiculoAsignado.Estado = "Disponible"; 
            servicioElegido.Estado = "Finalizado" ;
            
            Console.WriteLine($"\nEL servicio {servicioElegido.Id} ha finalizado| costo total: {servicioElegido.Costo}.\n" );
            break;
        case 7 :
            Console.WriteLine("Registro de servicios: ");
            foreach (var s in servicios)
                Console.WriteLine($"Id: {s.Id} | {s.Origen} -> {s.Destino} | Costo: {s.Costo} | Estado: {s.Estado}| distancia {s.Distancia}km " +
                    $"Conductor: {(s.ConductorAsignado?.Nombre ?? "Sin asignar ")} |" +
                    $" Placa: {(s.VehiculoAsignado?.Placa ?? "Sin asignar")}");
            break;
        case  8 :
            Console.WriteLine("\nLista de conductores\n");
            if (conductores.Count == 0)
                Console.WriteLine("Ningun conductor.");
            foreach (var c in conductores)
            {
                Console.WriteLine($"Indentificacion: {c.Identificacion} | Nombre: {c.Nombre} | Estado: {c.Estado} | Licencia: {c.Licencia} | Estado: {c.Estado}");
            }
            Console.WriteLine("\nLista de vehiculos\n");
            if (vehiculos.Count == 0)
                Console.WriteLine("Ningun vehiculo.");
            foreach (var v in vehiculos)
            {
                Console.WriteLine($"Placa: {v.Placa} | Tipo de vehiculo: {v.TipoVehiculo} | Capacidad: {v.Capacidad} | Estado: {v.Estado}");
            }
            break;
        case 9 :
            int    totalFinalizados  = servicios.Count(s => s.Estado == "Finalizado");
            decimal totalIngresos   = servicios.Where(s => s.Estado == "Finalizado").Sum(s => s.Costo);
            int    enCursoCount     = servicios.Count(s => s.Estado == "EnCurso");
            int    pendienteCount   = servicios.Count(s => s.Estado == "Pendiente");
            int    conductoresOcup  = conductores.Count(c => c.Estado == "En servicio");
            int    vehiculosOcup    = vehiculos.Count(v => v.Estado == "En servicio");

            Console.WriteLine("\n-- Reporte operativo --");
            Console.WriteLine($"Servicios finalizados  : {totalFinalizados}");
            Console.WriteLine($"Servicios en curso     : {enCursoCount}");
            Console.WriteLine($"Servicios pendientes   : {pendienteCount}");
            Console.WriteLine($"Ingresos totales       : ${totalIngresos:N0}");
            Console.WriteLine($"Conductores ocupados   : {conductoresOcup} / {conductores.Count}");
            Console.WriteLine($"Vehículos ocupados     : {vehiculosOcup} / {vehiculos.Count}\n");
            break;
        case 10 :
            active = false;
            break;
        default:
            Console.WriteLine("Opcion no valida. ");
            break;
    }
}

public class Conductor
{
    public int Identificacion {get; set;} 
    public string Nombre {get; set;} 
    public string Licencia {get; set;} 
    public string  Estado { get; set; }

    public Conductor(int identificacion, string nombre, string licencia, string estado)
    {
        Identificacion = identificacion;
        Nombre = nombre;
        Licencia=  licencia;
        Estado = estado; 
    }
}

public class Vehiculo
{
    public string Placa {get; set;} 
    public string TipoVehiculo {get; set;}
    public int Capacidad {get; set;}
    public string Estado {get; set;}

    public Vehiculo(string placa, string tipoVehiculo, int capacidad, string estado)
    {
        Placa = placa;
        TipoVehiculo = tipoVehiculo;
        Capacidad = capacidad;
        Estado = estado;
    }
}

public class Servicio
{
    public int Id {get; set;}
    public string Origen  {get; set;}
    public string Destino {get; set;} 
    public int Distancia {get; set;}
    public string Estado {get; set;}
    public decimal Costo {get; set;}
    
    public Conductor? ConductorAsignado {get; set;} 
    public Vehiculo? VehiculoAsignado {get; set;}

    public Servicio(int id, string origen, string destino, int distancia, string estado, int costo)
    {
        Id = id;
        Origen = origen;
        Destino = destino;
        Distancia = distancia;
        Estado = estado;
        Costo = costo;
    }
    
}