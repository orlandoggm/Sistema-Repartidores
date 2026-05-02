using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Repartidores.Logica
{
    internal class Repartidor
    {
        public string Nombre { get; set; }
        public bool Disponible = true;
        public bool AceptarPedido = true;
        public string PedidoActual = "Ninguno";
        public int DistanciaEntregaActual = 0;
        public int DistanciaRecoger = 0;
        public int Combustible = 100;
        private int contador = 0;

        public Repartidor(string Nombre)
        {
            this.Nombre = Nombre;
        }
        public void ManejoCombustible()
        {

            if (Combustible > 10)
            {
                Combustible--;
            }
            else if(Combustible<10 && Disponible == false)
            {
                Combustible--;
            }
            else
            {
                contador++;
                if(contador == 5)
                {
                    Combustible = 100;
                    contador = 0;
                }
            }
        }
        public bool estaDisponible()
        {
            if (Disponible && Combustible > 20)
            {
                return true;
            }
            else if (Disponible && Combustible < 21)
            {
                return false;
            }
            else if (!Disponible)
            {
                return false;
            }
            else
            {
                return false;
            }
        }
    }
}
