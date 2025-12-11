using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prueba_F.D.vehiculo;
using static prueba_F.D.camioneta;

namespace prueba_F.D
{
    internal class Program : estacionamiento
    {
        static void Main(string[] args)
        {
            {
                Estacionamiento estacionamiento = new Estacionamiento();

                while (true)
                {
                    Console.WriteLine("\nMenu:");
                    Console.WriteLine("1. Agregar vehículo");
                    Console.WriteLine("2. Listar vehículos estacionados");
                    Console.WriteLine("3. Ver facturación diaria");
                    Console.WriteLine("4. Salir");
                    Console.Write("Seleccione una opción: ");
                    int opcion = int.Parse(Console.ReadLine());

                    if (opcion == 1)
                    {
                        Console.WriteLine("\nTipos de vehículos disponibles: 1. Auto, 2. Camioneta, 3. Moto, 4. Bicicleta, 5. Camión");
                        Console.Write("Seleccione el tipo de vehículo: ");
                        int tipo = int.Parse(Console.ReadLine());

                        Console.Write("Ingrese el ID del vehículo: ");
                        string id = Console.ReadLine();

                        Console.Write("Ingrese el nombre del dueño: ");
                        string dueño = Console.ReadLine();

                        Vehiculo vehiculo = null;

                        if (tipo == 1) vehiculo = new auto(id, dueño);
                        else if (tipo == 2) vehiculo = new Camioneta(id, dueño);
                        else if (tipo == 3) vehiculo = new Moto(id, dueño);
                        else if (tipo == 4) vehiculo = new Bicicleta(id, dueño);
                        else if (tipo == 5) vehiculo = new Camion(id, dueño);

                        if (vehiculo != null)
                        {
                            estacionamiento.AgregarVehiculo(vehiculo);
                            Console.WriteLine("Vehículo agregado con éxito.");
                        }
                        else
                        {
                            Console.WriteLine("Opción no válida.");
                        }
                    }
                    else if (opcion == 2)
                    {
                        estacionamiento.ListarVehiculos();
                    }
                    else if (opcion == 3)
                    {
                        decimal total = estacionamiento.MostrarDatos();
                        Console.WriteLine($"Total facturado por día: {total} unidades monetarias.");
                    }
                    else if (opcion == 4)
                    {
                        Console.WriteLine("salir");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Opción no válida.");
                    }
                }
            }
        }

    }
}
}
