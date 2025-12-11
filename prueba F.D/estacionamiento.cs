using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prueba_F.D.vehiculo;

namespace prueba_F.D
{
    internal class estacionamiento
    {
        class Estacionamiento
        {
            private List<Vehiculo> vehiculos = new List<Vehiculo>();

            public void AgregarVehiculo(Vehiculo vehiculo)
            {
                vehiculos.Add(vehiculo);
            }

            public void ListarVehiculos()
            {
                foreach (var vehiculo in vehiculos)
                {
                    Console.WriteLine($"ID: {vehiculo.Id}, Dueño: {vehiculo.Dueno}, Costo Diario: {vehiculo.GetCostoDiario()}");
                }
            }

            public decimal ObtenerFacturacionDiaria()
            {
                decimal total = 0;
                foreach (var vehiculo in vehiculos)
                {
                    total += vehiculo.GetCostoDiario();
                }
                return total;
            }
        }
    }
}
