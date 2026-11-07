using System;
using System.Collections.Generic;
using System.Linq; // Essentiel pour toutes les méthodes LINQ

public class AnalyseVentes
{
    public void Run()
    {
        // 1. Le Contexte : Liste des montants de vente
        List<int> ventes = new List<int> { 150, 45, 230, 80, 500, 15, 95, 300, 120, 60 };

        Console.WriteLine($"Liste initiale des ventes: {string.Join(", ", ventes)}");
        Console.WriteLine("------------------------------------------");

        // Objectif 1 & 2 & 5 : Filtrage, Tri et Exécution Immédiate (ToList())
        // Trouver les ventes > 100 et les trier par montant croissant.
        List<int> grossesVentesTriees = ventes
            .Where(montant => montant > 100) // Filtrage (Where)
            .OrderBy(montant => montant)     // Tri (OrderBy)
            .ToList();                       // Exécution immédiate (ToList)

        Console.WriteLine("1 & 2. Grosses ventes triées (> 100 €) :");
        Console.WriteLine($"- Résultat: {string.Join(", ", grossesVentesTriees)}");
        Console.WriteLine($"- Nombre d'éléments: {grossesVentesTriees.Count}");

        Console.WriteLine("------------------------------------------");

        // Objectif 3 : Comptage (Count)
        // Les opérateurs d'agrégation déclenchent toujours une exécution immédiate.
        int countPetitesVentes = ventes
            .Count(montant => montant <= 50);

        Console.WriteLine("3. Comptage des petites ventes (<= 50 €) :");
        Console.WriteLine($"- Résultat: {countPetitesVentes} ventes."); 
    
        Console.WriteLine("------------------------------------------");
        
        // Objectif 4 : Projection (Select)
        // Créer une nouvelle liste avec 10% de commission ajoutée.
        List<double> ventesAvecCommission = ventes
            .Select(montant => montant * 1.10) // Projection (Select)
            .ToList();

        Console.WriteLine("4. Ventes majorées de 10% (Commission) :");
        // Formatage pour afficher deux décimales
        Console.WriteLine($"- Résultat: {string.Join(" - ", ventesAvecCommission.Select(m => m.ToString("F2")))}"); // Formatage de float
        Console.WriteLine($"- Nombre d'éléments: {ventesAvecCommission.Count}");
    }
}