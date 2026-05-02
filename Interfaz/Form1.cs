using Sistema_Repartidores.Logica;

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

            var repartidores = new Repartidor[]
            {
                new Repartidor("R1"),
                new Repartidor("R2"),
                new Repartidor("R3"),
                new Repartidor("R4"),
                new Repartidor("R5"),
                new Repartidor("R6"),
            };

            var labelsCombustible = new Label[]
            {
                labelCombustibleR1, labelCombustibleR2, labelCombustibleR3,
                labelCombustibleR4, labelCombustibleR5, labelCombustibleR6
            };
            var labelsAceptar = new Label[]
            {
                labelAceptarR1, labelAceptarR2, labelAceptarR3,
                labelAceptarR4, labelAceptarR5, labelAceptarR6
            };
            var labelsRechazar = new Label[]
            {
                labelRechazarR1, labelRechazarR2, labelRechazarR3,
                labelRechazarR4, labelRechazarR5, labelRechazarR6
            };
            var labelsPedidoActual = new Label[]
            {
                labelPedidoActualR1, labelPedidoActualR2, labelPedidoActualR3,
                labelPedidoActualR4, labelPedidoActualR5, labelPedidoActualR6
            };
            var labelsDistEntAct = new Label[]
            {
                labelDistEntActR1, labelDistEntActR2, labelDistEntActR3,
                labelDistEntActR4, labelDistEntActR5, labelDistEntActR6
            };
            var labelsDistPR = new Label[]
            {
                labelDistPRR1, labelDistPRR2, labelDistPRR3,
                labelDistPRR4, labelDistPRR5, labelDistPRR6
            };

            // ── Timer: combustible (cada 1 segundo) ──────────────────────────
            var timerCombustible = new System.Windows.Forms.Timer();
            timerCombustible.Interval = 5000;
            timerCombustible.Tick += (s, e) =>
            {
                for (int i = 0; i < repartidores.Length; i++)
                {
                    repartidores[i].ManejoCombustible();
                    labelsCombustible[i].Text = repartidores[i].Combustible.ToString();
                }
            };
            timerCombustible.Start();

            // ── Timer: selección del ganador (dispara 10s después del anuncio) ─
            var timerSeleccion = new System.Windows.Forms.Timer();
            timerSeleccion.Interval = 10000;
            timerSeleccion.Tick += (s, e) =>
            {
                // Es de un solo disparo
                timerSeleccion.Stop();

                // — Fase 3: elegir al repartidor de menor distancia al punto de recogida —
                Repartidor ganador = null;
                int menorDistancia = int.MaxValue;

                for (int i = 0; i < repartidores.Length; i++)
                {
                    if (repartidores[i].estaDisponible() &&
                        repartidores[i].DistanciaRecoger < menorDistancia)
                    {
                        menorDistancia = repartidores[i].DistanciaRecoger;
                        ganador = repartidores[i];
                    }
                }

                // Ocultar todos los labels de aceptar/rechazar
                for (int i = 0; i < repartidores.Length; i++)
                {
                    labelsAceptar[i].Visible = false;
                    labelsRechazar[i].Visible = false;
                }

                if (ganador != null)
                {
                    // Asignar pedido al ganador
                    ganador.Disponible = false;
                    ganador.PedidoActual = gestor.Destinatario;
                    // Distancia total = distancia al punto de recogida + distancia al destinatario
                    ganador.DistanciaEntregaActual = ganador.DistanciaRecoger + gestor.DistanciaPedido;
                    gestor.RepartidorElegido = ganador;

                    labelRepartidor.Text = ganador.Nombre;

                    // Actualizar panel del repartidor ganador
                    int idx = Array.IndexOf(repartidores, ganador);
                    labelsPedidoActual[idx].Text = ganador.PedidoActual;
                    labelsDistEntAct[idx].Text = ganador.DistanciaEntregaActual.ToString();
                }
                else
                {
                    labelRepartidor.Text = "Sin disponibles";
                }

                // Resetear distancia al punto de recogida de TODOS a 0
                for (int i = 0; i < repartidores.Length; i++)
                {
                    repartidores[i].DistanciaRecoger = 0;
                    labelsDistPR[i].Text = "0";
                }
            };

            // ── Timer: gestión de pedidos (cada 20 segundos) ─────────────────
            var timerPedido = new System.Windows.Forms.Timer();
            timerPedido.Interval = 1000;
            timerPedido.Tick += (s, e) =>
            {
                timerPedido.Interval = 20000;

                if (!gestor.HayPedido)
                {
                    // — Fase 1: anuncio del pedido —
                    gestor.CrearPedido();
                    labelDistancia.Text = gestor.DistanciaPedido.ToString();
                    labelDestinatario.Text = gestor.Destinatario;

                    // Asignar distancia al punto de recogida aleatoria a cada repartidor
                    var random = new Random();
                    for (int i = 0; i < repartidores.Length; i++)
                    {
                        repartidores[i].DistanciaRecoger = random.Next(1, 16);
                        labelsDistPR[i].Text = repartidores[i].DistanciaRecoger.ToString();
                    }

                    // Mostrar panel del pedido con "Analizando..."
                    labelEsperando.Visible = false;
                    labelNuevoPedido.Visible = true;
                    labelComplementoRepartidor.Visible = true;
                    labelRepartidor.Text = "Analizando...";
                    labelRepartidor.Visible = true;
                    labelComplementoDestinatario.Visible = true;
                    labelDestinatario.Visible = true;
                    labelComplementoDistancia1.Visible = true;
                    labelComplementoDistancia2.Visible = true;
                    labelDistancia.Visible = true;

                    gestor.HayPedido = true;

                    // — Fase 2: cada repartidor indica si puede aceptar —
                    for (int i = 0; i < repartidores.Length; i++)
                    {
                        bool disponible = repartidores[i].estaDisponible();
                        labelsAceptar[i].Visible = disponible;
                        labelsRechazar[i].Visible = !disponible;
                    }

                    // Arrancar el timer de selección (10 segundos de "Analizando...")
                    timerSeleccion.Start();
                }
                else
                {
                    // — Sin pedido pendiente: limpiar UI —
                    labelEsperando.Visible = true;
                    labelNuevoPedido.Visible = false;
                    labelComplementoRepartidor.Visible = false;
                    labelRepartidor.Visible = false;
                    labelComplementoDestinatario.Visible = false;
                    labelDestinatario.Visible = false;
                    labelComplementoDistancia1.Visible = false;
                    labelComplementoDistancia2.Visible = false;
                    labelDistancia.Visible = false;

                    for (int i = 0; i < repartidores.Length; i++)
                    {
                        labelsAceptar[i].Visible = false;
                        labelsRechazar[i].Visible = false;
                    }

                    gestor.HayPedido = false;
                }
            };
            timerPedido.Start();

            var timerEntrega = new System.Windows.Forms.Timer();
            timerEntrega.Interval = 10000;
            timerEntrega.Tick += (s, e) =>
            {
                for (int i = 0; i < repartidores.Length; i++)
                {
                    if (repartidores[i].DistanciaEntregaActual > 0)
                    {
                        repartidores[i].DistanciaEntregaActual--;
                        labelsDistEntAct[i].Text = repartidores[i].DistanciaEntregaActual.ToString();

                        // Si acaba de llegar a 0, liberar al repartidor
                        if (repartidores[i].DistanciaEntregaActual == 0)
                        {
                            repartidores[i].Disponible = true;
                            repartidores[i].PedidoActual = "Ninguno";
                            labelsPedidoActual[i].Text = "Ninguno";
                        }
                    }
                }
            };
            timerEntrega.Start();
        }
    }
}