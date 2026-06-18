using System;
using System.Collections.Generic; 

public class Astronauta
{
    // Datos del astronauta
    public string Nombre { get; private set; }
    public int Vida { get; private set; }
    public int Energia { get; private set; }
    public List<string> Inventario { get; private set; } 

    // Datos al iniciar 
    public Astronauta(string nombrejugador)
    {
        Nombre = nombrejugador; 
        Vida = 100;
        Energia = 100;
        Inventario = new List<string>();
    }

    // Acciones astronauta
    public void RecibirAtaque(int cantidad)
    {
        Vida -= cantidad;
        Console.WriteLine($"{Nombre} recibiste {cantidad} de daño! Salud Disponible: {Vida}");
    }

    public void GastarEnergia(int cantidad)
    {
        Energia -= cantidad;
        Console.WriteLine($"Gastaste {cantidad} de energia.");
    }

    public void AgregarInventario(string item)
    {
        Inventario.Add(item);
        Console.WriteLine($"Obtuviste este item: {item}"); 
    }
}