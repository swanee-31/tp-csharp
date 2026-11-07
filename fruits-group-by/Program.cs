
using System;
using System.Collections.Generic;
using System.Linq;
public class Fruit
{
    public required string Nom { get; set; }
    public required string Couleur { get; set; }
}

public class Program
{
    public static void Main(string[] args)
    {
        List<Fruit> stockFruits = new List<Fruit>
        {
            new Fruit { Nom = "Pomme", Couleur = "Rouge" },
            new() { Nom = "Banane", Couleur = "Jaune" },
            new Fruit { Nom = "Fraise", Couleur = "Rouge" },
            new Fruit { Nom = "Citron", Couleur = "Jaune" },
            new Fruit { Nom = "Pomme", Couleur = "Vert" },
            new Fruit { Nom = "Cerise", Couleur = "Rouge" }
        };

        var fruitsGroupes = stockFruits
            .GroupBy(fruit => fruit.Couleur)
            .Select(groupe => new
            {
                Couleur = groupe.Key,
                Fruits = groupe.Select(f => f.Nom).ToList(),
                Qte = groupe.Count()
            });

        foreach (var groupe in fruitsGroupes)
        {
            Console.WriteLine($"Couleur: {groupe.Couleur}");
            Console.WriteLine($" Nombre: {groupe.Qte}");
            Console.WriteLine(" Fruits: " + string.Join(", ", groupe.Fruits));
        }
    }
}