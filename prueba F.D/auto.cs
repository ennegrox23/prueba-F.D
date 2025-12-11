using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prueba_F.D.vehiculo;

namespace prueba_F.D
{
    internal class auto
    {
        public class Auto : Vehiculo
        {
            public int CantidadPuertas { get; set; }
            public string Combustible { get; set; }

            private const int TARIFA = 1000;

            public Auto(int id, string dueno, int puertas, string combustible)
                : base(id, dueno)
            {
                CantidadPuertas = puertas;
                Combustible = combustible;
            }

            public override int GetCostoDiario() => TARIFA;

            public override void MostrarDatos()
            {
                Console.WriteLine($"Auto - ID:{Id}, Dueño:{Dueno}, Puertas:{CantidadPuertas}, Combustible:{Combustible}, Tarifa:{TARIFA}");
            }
        }

    }
}
