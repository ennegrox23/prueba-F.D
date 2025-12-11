using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prueba_F.D.vehiculo;

namespace prueba_F.D
{
    internal class bicicleta
    {
        class Bicicleta : Vehiculo
        {
            public string tipo { get; set; }
            public string material_de_cuadro { get; set; }
            private const int TARIFA = 1500;
            public Bicicleta(string id, string dueno, string tipo, string material_de_cuadro)
                : base(id, dueno) {}

            public override int GetCostoDiario() => TARIFA;

            public override void MostrarDatos()
            {
                Console.WriteLine($"Bicicleta - ID:{Id}, Dueño:{Dueno}, tipo:{tipo}, material_de_cuadro:{material_de_cuadro}, Tarifa:{TARIFA}");
            }
        }
    }
}
