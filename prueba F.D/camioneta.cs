using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prueba_F.D.vehiculo;

namespace prueba_F.D
{
    internal class camioneta
    {
        public class Camioneta : Vehiculo
        {
            public int CapacidadCarga { get; set; }
            public bool Es4x4 { get; set; }

            private const int TARIFA = 1500;

            public Camioneta(int id, string dueno, int carga, bool es4x4)
                : base(id, dueno)
            {
                CapacidadCarga = carga;
                Es4x4 = es4x4;
            }

            public override int GetCostoDiario() => TARIFA;

            public override void MostrarDatos()
            {
                Console.WriteLine($"Camioneta - ID:{Id}, Dueño:{Dueno}, Carga:{CapacidadCarga}kg, 4x4:{Es4x4}, Tarifa:{TARIFA}");
            }
        }

    }
}
