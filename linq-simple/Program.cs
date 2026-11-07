using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Liste des montants de vente
        List<int> ventes = new List<int> { 150, 45, 230, 80, 500, 15, 95, 300, 120, 60 };

        // 1. Filtrage : Trouver toutes les ventes > 100 euros
        var grossesVentes = ventes.Where(v => v > 100).OrderBy(v => v).ToList();

        // 2. Tri : Trier les grosses ventes par montant croissant
        List<int> grossesVentesTriees = grossesVentes.OrderBy(v => v).ToList();

        // 3. Comptage : Compter les "petites ventes" (<= 50 euros)
        int petitesVentesCount = ventes.Count(v => v <= 50);

        // 4. Projection : Créer une nouvelle liste avec un montant majoré de 10 %
        var ventesAvecCommission = ventes.Select(v => (int)(v * 1.1)).ToList();

        // Affichage des résultats
        Console.WriteLine("Grosses ventes (> 100€) triées : " + string.Join(", ", grossesVentesTriees));
        Console.WriteLine("Nombre de petites ventes (<= 50€) : " + petitesVentesCount);
        Console.WriteLine("Ventes avec commission (+10%) : " + string.Join(", ", ventesAvecCommission));
    }
}