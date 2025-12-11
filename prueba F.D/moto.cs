using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prueba_F.D.vehiculo;

namespace prueba_F.D
{
    internal class moto
    {
        class Moto : Vehiculo
        {
            public string tipo { get; set; }
            public int cilindrada { get; set; }

            private const int TARIFA = 200;
            public Moto(int id, string dueno, string tipo, int cilindrada) : base(id,dueno) { }

            public override int GetCostoDiario() => TARIFA;

            public override void MostrarDatos()
            {
                Console.WriteLine($"moto - ID:{Id}, Dueño:{Dueno}, cilindrada:{cilindrada}, tipo:{tipo}, Tarifa:{TARIFA}");
            }
        }
    }
}
