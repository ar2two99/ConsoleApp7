class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Iniciando simulación...");
        Console.Write("Ingresa tu nombre: ");
        string Nombre = Console.ReadLine() ?? "";

        Astronauta miPersonaje = new Astronauta(Nombre);

        MisionOmega juego = new MisionOmega(miPersonaje);

        juego.IniciarExploracion();

        Console.WriteLine("Simulación terminada. Presiona cualquier tecla para salir.");
        Console.ReadKey();
    }
}