using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static prueba_F.D.vehiculo;

namespace prueba_F.D
{
    internal class camion
    {
        public int numero_de_ejes { get; set; }
        public string peso_maximo_admitido { get; set; }
        private const int TARIFA = 1500;
        class Camion : Vehiculo

        {
            public Camion(int id, string dueno, int numero_de_ejes, string peso_maximo_admitido) 
                : base(id,dueno){}
            public override int GetCostoDiario() => TARIFA;

            public override void MostrarDatos()
            {
                Console.WriteLine($"camion - ID:{Id}, Dueño:{Dueno}, numero_de_ejes:{numero_de_ejes}, peso_maximo_admitido:{peso_maximo_admitido}, Tarifa:{TARIFA}");
            }
        }
    }
}
