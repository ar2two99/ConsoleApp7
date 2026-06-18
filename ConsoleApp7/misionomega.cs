using System;

public class MisionOmega
{
    private Astronauta jugador;
    private bool explorando = true; // Variable global para controlar el bucle

    public MisionOmega(Astronauta astronauta)
    {
        jugador = astronauta;
    }

    public void IniciarExploracion()
    {
        while (explorando && jugador.Vida > 0 && jugador.Energia > 0)
        {
            Console.WriteLine("\n-- Navegación --");
            Console.WriteLine("1. Ver daños de la nave");
            Console.WriteLine("2. Buscar Robots de ayuda");
            Console.WriteLine("3. Gritar por ayuda");
            Console.Write("Destino: ");

            string opcion = Console.ReadLine() ?? "";

            switch (opcion)
            {
                case "1":
                    EventoDañosNave();
                    break;
                case "2":
                    EventoRobots();
                    break;
                case "3":
                    EventoGritar();
                    break;
                default:
                    Console.WriteLine("Comando Invalido");
                    break;
            }
        }

        // Evaluación final
        if (jugador.Vida <= 0)
        {
            Console.WriteLine("\n>>> GAME OVER: Has muerto en el espacio profundo.");
        }
        else if (jugador.Energia <= 0)
        {
            Console.WriteLine("\n>>> GAME OVER: Te quedaste sin energía y te asfixiaste.");
        }
        else if (!explorando)
        {
            Console.WriteLine($"\n>>> ¡MISIÓN SUPERADA! El astronauta {jugador.Nombre} sobrevivió.");
        }
    }

    private void EventoDañosNave()
    {
        Console.WriteLine("\nInspeccionas la nave... solo suenan sirenas de alerta por todas partes.");
        jugador.GastarEnergia(15);
        jugador.AgregarInventario("Mapa de la nave");

        Console.WriteLine("\nDespliegas el 'Mapa de la nave' en tu pantalla holográfica. Muestra dos posibles rutas de escape antes de que los sistemas colapsen:");
        Console.WriteLine("1. Seguir la ruta mas larga que cruza toda la nave hacia las capsulas de escape (No sabes que puede haber en el camino).");
        Console.WriteLine("2. Tomar un atajo por los conductos de ventilación marcados en rojo para llegar directo a la sala médica (Ruta rápida pero inestable).");
        Console.Write("Decisión (1/2): ");

        string accion = Console.ReadLine() ?? "";

        if (accion == "1")
        {
            Console.WriteLine("\nSigues el mapa cuidadosamente. Aunque es un camino largo, logras esquivar los sectores despresurizados.");
            Console.WriteLine("Llegas a una cápsula de escape intacta, te abrochas el cinturón y te eyectas hacia el espacio seguro como superman. ¡Te has salvado!");
            explorando = false;
        }
        else if (accion == "2")
        {
            Console.WriteLine("\nTe metes a los conductos guiándote por el mapa, pero están llenos de cables pelados y fugas de liquido toxico.");
            Console.WriteLine("Una explosión en la tubería te quema severamente el traje.");
            jugador.RecibirAtaque(95);

            if (jugador.Vida > 0)
            {
                Console.WriteLine("\nCaes del conducto directamente al sector médico, casi muerto y tosiendo.");
                Console.WriteLine("Logras inyectarte un estabilizador celular justo a tiempo y te encierras en una cápsula criogénica. Sobrevives de puro milagro. Pero no sabes si lograran rescatarte");
                explorando = false;
            }
        }
        else
        {
            Console.WriteLine("\nNo logras entender el mapa a tiempo. Los sitemas de la nave se apagan, el oxigeno se acaba. No logras decir tus ultimas palabras por la desesperacion");
            jugador.RecibirAtaque(100);
        }
    }

 //evento robots
    private void EventoRobots()
    {
        Console.WriteLine("\nLlegas al pasillo central y ves a tres robots de mantenimiento. Sus ojos están en rojo intenso: un golpe desetabilizo su sistema.");
        Console.WriteLine("1. Te escondes bajo una cama, los observas con mucho cuidado.");
        Console.WriteLine("2. Salir de tu escondite e intentar hablarles por el comunicador.");
        Console.Write("Decisión (1/2): ");

        string accion = Console.ReadLine() ?? "";

        if (accion == "1")
        {
            Console.WriteLine("\nLos robots escanean la habitacion completa con un laser");
            Console.WriteLine("¡Han detectado tu posición gracias al laser! Se acercan rápidamente a la cama.");
            Console.WriteLine("A. Salir con los brazos en alto rindiéndote.");
            Console.WriteLine("B. Intentar atacar al primer robot que se acerque.");
            Console.Write("Decisión (A/B): ");

            string subAccion = Console.ReadLine() ?? "";
            subAccion = subAccion.ToUpper();

            if (subAccion == "B")
            {
                Console.WriteLine("\nAtacas al robot, pero su chasis es de titanio. Rebotas y caes al suelo, muriendo bajo los ataques de los otros 2 robots.");
                jugador.RecibirAtaque(100);
            }
            else
            {
                Console.WriteLine("\nLevantas las manos, pero estos robots no entienden que es rendirse. Te identifican como una amenaza letal.");
                jugador.RecibirAtaque(100);
            }
        }
        else if (accion == "2")
        {
            Console.WriteLine("\nDas un paso al frente y enciendes tu radio. Los robots giran sus cabezas hacia ti simultáneamente.");
            Console.WriteLine("Antes de que digas una palabra, la alarma de la estación suena y sellan las puertas magnéticas. Estás atrapado.");
            jugador.RecibirAtaque(100);
        }
        else
        {
            Console.WriteLine("\nPor dudar, un robot patrulla te mata por la espalda.");
            jugador.RecibirAtaque(100);
        }
    }

  //evento gritar
    private void EventoGritar()
    {
        Console.WriteLine("\nEmpiezas a gritar pidiendo ayuda por los pasillos vacíos...");
        Console.WriteLine("1. Seguir gritando y golpear las paredes de metal para hacer más ruido.");
        Console.WriteLine("2. Callarte de golpe porque crees haber escuchado algo respondiendo a tus gritos.");
        Console.Write("Decisión (1/2): ");

        string accion = Console.ReadLine() ?? "";

        if (accion == "1")
        {
            Console.WriteLine("\nTus gritoss resuenan en la estación. De repente, el panel del techo se cae. Un alien que te perseguia cae sobre ti.");
            Console.WriteLine("Nunca debiste hacer tanto ruido en el espacio profundo.");
            jugador.RecibirAtaque(100);
        }
        else if (accion == "2")
        {
            Console.WriteLine("\nTe quedas en silencio total. Escuchas el chasquido de garras contra el piso.");
            Console.WriteLine("De las sombras emerge un alien que se infiltro por los sectores dañados.");
            Console.WriteLine("A. Intentar comunicarte con el alien.");
            Console.WriteLine("B. Correr en dirección contraria con todas tus fuerzas (-50 Energía).");
            Console.Write("Decisión (A/B): ");

            string subAccion = Console.ReadLine() ?? "";
            subAccion = subAccion.ToUpper();

            if (subAccion == "A")
            {
                Console.WriteLine("\nGritas '¡No soy amenaza!'. El alien te mira confundido, no entiende tu idioma.");
                Console.WriteLine("El alien te desgarra el cuerpo.");
                jugador.RecibirAtaque(100);
            }
            else if (subAccion == "B")
            {
                Console.WriteLine("\nEmpiezas a correr desesperadamente por los pasillos chocando con todo a tu paso.");
                jugador.GastarEnergia(50);

                if (jugador.Energia > 0)
                {
                    Console.WriteLine("Logras perderlo al meterte en un conducto de ventilación, pero el conducto cierra el paso al detectar un objeto.");
                    Console.WriteLine("Estás a salvo del alien, pero morirars entre 2 paredes. Te quedas sin oxígeno.");
                    jugador.RecibirAtaque(100);
                }
            }
            else
            {
                Console.WriteLine("\nEl miedo te paraliza. El alien ataca.");
                jugador.RecibirAtaque(100);
            }
        }
        else
        {
            Console.WriteLine("\nEl eco se apaga y las luces se cortan. En la oscuridad total, no tienes ninguna oportunidad.");
            jugador.GastarEnergia(100);
        }
    }
}