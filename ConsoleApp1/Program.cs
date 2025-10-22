using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Simulación del Sistema Contra Incendios - Edificio";
            Edificio edificio = new Edificio("Edificio Central", 4); // 4 pisos

            edificio.PanelCentral.InicializarSensores();

            while (true)
            {
                edificio.DibujarEdificio();
                edificio.PanelCentral.Monitorear();
                Thread.Sleep(3000);
            }
        }
    }

    class Edificio
    {
        public string Nombre { get; set; }
        public int Pisos { get; set; }
        public PanelCentral PanelCentral { get; set; }

        public Edificio(string nombre, int pisos)
        {
            Nombre = nombre;
            Pisos = pisos;
            PanelCentral = new PanelCentral(this);
        }

        public void DibujarEdificio()
        {
            Console.Clear();
            Console.WriteLine($"=== {Nombre} ===");
            Console.WriteLine("Simulación de Sistema Contra Incendios\n");

            for (int i = Pisos; i >= 1; i--)
            {
                var estado = PanelCentral.ObtenerEstadoPiso(i);
                Console.ForegroundColor = estado == "FUEGO" ? ConsoleColor.Red : ConsoleColor.Green;
                Console.WriteLine($" Piso {i}  | [{(estado == "FUEGO" ? "🔥" : "✅")}] | Sensores OK ");
                Console.ResetColor();
                Console.WriteLine(" ---------|-----------------|");
            }
            Console.WriteLine("   Planta baja\n");
        }
    }

    class PanelCentral
    {
        private Edificio edificio;
        private List<Sensor> sensores = new List<Sensor>();
        private bool energiaPrincipal = true;
        private bool energiaRespaldo = true;
        private Dictionary<int, bool> fuegoPorPiso = new Dictionary<int, bool>();

        public PanelCentral(Edificio edificio)
        {
            this.edificio = edificio;
        }

        public void InicializarSensores()
        {
            for (int piso = 1; piso <= edificio.Pisos; piso++)
            {
                sensores.Add(new Sensor("Humo", piso));
                sensores.Add(new Sensor("Temperatura", piso));
                fuegoPorPiso[piso] = false;
            }
        }

        public void Monitorear()
        {
            Console.WriteLine($"Energía Principal: {(energiaPrincipal ? "Activa" : "Inactiva")}");
            Console.WriteLine($"Energía de Respaldo: {(energiaRespaldo ? "Disponible" : "Falla")}\n");

            foreach (var s in sensores)
            {
                s.LeerEstado();
                if (s.Activado)
                {
                    fuegoPorPiso[s.Piso] = true;
                    ActivarAlarma(s);
                }
            }

            Console.WriteLine("\nSistema monitoreando edificio...");
        }

        public string ObtenerEstadoPiso(int piso)
        {
            return fuegoPorPiso[piso] ? "FUEGO" : "NORMAL";
        }

        private void ActivarAlarma(Sensor s)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"🚨 ALERTA: FUEGO DETECTADO EN PISO {s.Piso} - Sensor {s.Tipo}");
            Console.ResetColor();
            LucesEstroboscopicas.Encender(s.Piso);
            Sirena.Activar();
        }
    }

    class Sensor
    {
        public string Tipo { get; set; }
        public int Piso { get; set; }
        public bool Activado { get; private set; }
        private Random rnd = new Random();

        public Sensor(string tipo, int piso)
        {
            Tipo = tipo;
            Piso = piso;
        }

        public void LeerEstado()
        {
            Activado = rnd.Next(0, 20) == 1; // probabilidad 1/20
        }
    }

    static class LucesEstroboscopicas
    {
        public static void Encender(int piso)
        {
            Console.WriteLine($"💡 Luces Estroboscópicas encendidas en el piso {piso}.");
        }
    }

    static class Sirena
    {
        public static void Activar()
        {
            Console.WriteLine("🔊 Sirena de alarma activada...");
            // Sonido de alarma (frecuencia y duración)
            for (int i = 0; i < 3; i++)
            {
                Console.Beep(1000, 400); // tono alto
                Console.Beep(800, 400);  // tono bajo
            }
        }
    }
}
 
   
    
   
 
