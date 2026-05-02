using Sistema_Repartidores.Logica;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace Interfaz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Logica();
        }

        private void Logica()
        {
            Gestor gestor = new Gestor();
            var repartidor1 = new Repartidor("R1");
            var repartidor2 = new Repartidor("R2");
            var repartidor3 = new Repartidor("R3");
            var repartidor4 = new Repartidor("R4");
            var repartidor5 = new Repartidor("R5");
            var repartidor6 = new Repartidor("R6");

            var combustible = new System.Windows.Forms.Timer();
            combustible.Interval = 1000;
            combustible.Tick += (s, e) =>
            {
                repartidor1.ManejoCombustible();
                labelCombustibleR1.Text = repartidor1.Combustible.ToString();
                repartidor2.ManejoCombustible();
                labelCombustibleR2.Text = repartidor2.Combustible.ToString();
                repartidor3.ManejoCombustible();
                labelCombustibleR3.Text = repartidor3.Combustible.ToString();
                repartidor4.ManejoCombustible();
                labelCombustibleR4.Text = repartidor4.Combustible.ToString();
                repartidor5.ManejoCombustible();
                labelCombustibleR5.Text = repartidor5.Combustible.ToString();
                repartidor6.ManejoCombustible();
                labelCombustibleR6.Text = repartidor6.Combustible.ToString();
            };
            combustible.Start();

            var crearPedido = new System.Windows.Forms.Timer(); 
            crearPedido.Interval = 1000;
            crearPedido.Tick += (s, e) =>
            {
                crearPedido.Interval = 20000;
                if (!gestor.HayPedido)
                {
                    gestor.CrearPedido();
                    labelDistancia.Text = gestor.DistanciaPedido.ToString();
                    labelDestinatario.Text = gestor.Destinatario.ToString();
                 
                    labelEsperando.Visible = false;
                    labelNuevoPedido.Visible = true;
                    labelComplementoRepartidor.Visible = true;
                    labelRepartidor.Visible = true;
                    labelComplementoDestinatario.Visible = true;
                    labelDestinatario.Visible = true;
                    labelComplementoDistancia1.Visible = true;
                    labelComplementoDistancia2.Visible = true;
                    labelDistancia.Visible = true;
                    gestor.HayPedido = true;
                }
                else
                {
                    labelEsperando.Visible = true;
                    labelNuevoPedido.Visible = false;
                    labelComplementoRepartidor.Visible = false;
                    labelRepartidor.Visible = false;
                    labelComplementoDestinatario.Visible = false;
                    labelDestinatario.Visible = false;
                    labelComplementoDistancia1.Visible = false;
                    labelComplementoDistancia2.Visible = false;
                    labelDistancia.Visible = false;
                    gestor.HayPedido = false;
                }

                if (repartidor1.estaDisponible())
                {
                    labelAceptarR1.Visible = true;
                    labelRechazarR1.Visible = false;
                }
                else
                {
                    labelAceptarR1.Visible = false;
                    labelRechazarR1.Visible = true;
                }
                if (repartidor1.estaDisponible())
                {
                    labelAceptarR2.Visible = true;
                    labelRechazarR2.Visible = false;
                }
                else
                {
                    labelAceptarR2.Visible = false;
                    labelRechazarR2.Visible = true;
                }
                if (repartidor1.estaDisponible())
                {
                    labelAceptarR3.Visible = true;
                    labelRechazarR3.Visible = false;
                }
                else
                {
                    labelAceptarR3.Visible = false;
                    labelRechazarR3.Visible = true;
                }
                if (repartidor1.estaDisponible())
                {
                    labelAceptarR4.Visible = true;
                    labelRechazarR4.Visible = false;
                }
                else
                {
                    labelAceptarR4.Visible = false;
                    labelRechazarR4.Visible = true;
                }
                if (repartidor1.estaDisponible())
                {
                    labelAceptarR5.Visible = true;
                    labelRechazarR5.Visible = false;
                }
                else
                {
                    labelAceptarR5.Visible = false;
                    labelRechazarR5.Visible = true;
                }
                if (repartidor1.estaDisponible())
                {
                    labelAceptarR6.Visible = true;
                    labelRechazarR6.Visible = false;
                }
                else
                {
                    labelAceptarR6.Visible = false;
                    labelRechazarR6.Visible = true;
                }
                
            };
            crearPedido.Start();
        }

    }
}
