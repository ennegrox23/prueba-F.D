using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prueba_F.D
{
    internal class vehiculo
    {

public abstract class Vehiculo
    {
        public int Id { get; set; }
        public string Dueno { get; set; }

        public Vehiculo(int id, string dueno)
        {
            Id = id;
            Dueno = dueno;
        }

        public abstract int GetCostoDiario();

        public abstract void MostrarDatos();
    }

}
}
