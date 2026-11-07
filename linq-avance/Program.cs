using System;
using System.Collections.Generic;
using System.Linq;
public class Employe
{
    public required int Id { get; set; }
    public required string Nom { get; set; }
    public required string Departement { get; set; }
}

public class Projet
{
    public required int Id { get; set; }
    public required string NomProjet { get; set; }
    public int ResponsableId { get; set; } // Clé étrangère vers Employe.Id
    public int Budget { get; set; }
}

public class LinqAvance
{
    public static void Main()
    {
        // Données (répétées ici pour la complétude du code exécutable)
        List<Employe> Employes = new List<Employe>
        {
            new Employe { Id = 101, Nom = "Alice Martin", Departement = "Développement" },
            new Employe { Id = 102, Nom = "Bob Dupont", Departement = "Ventes" },
            new Employe { Id = 103, Nom = "Charlie Noel", Departement = "Développement" },
            new Employe { Id = 104, Nom = "Diana Pomp", Departement = "Marketing" }
        };

        List<Projet> Projets = new List<Projet>
        {
            new Projet { Id = 1, NomProjet = "Migration Cloud", ResponsableId = 101, Budget = 50000 },
            new Projet { Id = 2, NomProjet = "Lancement Produit A", ResponsableId = 104, Budget = 120000 },
            new Projet { Id = 3, NomProjet = "Refonte Site Web", ResponsableId = 101, Budget = 80000 },
            new Projet { Id = 4, NomProjet = "Campagne Publicitaire", ResponsableId = 104, Budget = 30000 },
            new Projet { Id = 5, NomProjet = "Optimisation DB", ResponsableId = 103, Budget = 60000 },
            new Projet { Id = 6, NomProjet = "Analyse Marché", ResponsableId = 999, Budget = 40000 } 
        };

        // --- Question 1 & 2 : Jointure, Projection et Filtrage ---
        
        var projetsDevAvecResp = Employes.Join(
            Projets,                                      // Collection interne
            employe => employe.Id,                        // Clé externe (Id Employe)
            projet => projet.ResponsableId,               // Clé interne (Id Responsable du Projet)
            (employe, projet) => new                      // Projection du résultat
            {
                NomProjet = projet.NomProjet,
                NomResponsable = employe.Nom,
                Departement = employe.Departement,
                Budget = projet.Budget
            }
        )
        .Where(p => p.Departement == "Développement") // Filtrage sur le résultat de la jointure (Question 2)
        .ToList();

        Console.WriteLine("--- 1 & 2. Projets du Département 'Développement' ---");
        foreach (var p in projetsDevAvecResp)
        {
            Console.WriteLine($"- Projet: {p.NomProjet} | Responsable: {p.NomResponsable} | Budget: {p.Budget:C}");
        }
        // Le projet "Analyse Marché" (ResponsableId 999) est exclu car il n'y a pas de correspondance dans Employes (INNER JOIN).
        // Le projet "Lancement Produit A" et "Campagne Publicitaire" sont exclus par le filtre 'Développement'.

        Console.WriteLine("\n" + new string('-', 40));

        // --- Question 3 : Groupement et Agrégation (avec double Jointure pour le nom) ---
        
        var budgetParResponsable = Projets
            .GroupBy(p => p.ResponsableId) // Regrouper les projets par Id du responsable
            .Select(g => new
            {
                ResponsableId = g.Key,
                BudgetTotal = g.Sum(p => p.Budget)
            })
            // JOINDRE le résultat du groupement avec la table Employes pour obtenir le nom
            .Join(
                Employes,
                resultat => resultat.ResponsableId, // Clé externe (Id du Responsable du résultat)
                employe => employe.Id,             // Clé interne (Id de l'Employe)
                (resultat, employe) => new
                {
                    NomResponsable = employe.Nom,
                    BudgetTotal = resultat.BudgetTotal
                }
            )
            .OrderByDescending(r => r.BudgetTotal)
            .ToList();

        Console.WriteLine("--- 3. Budget Total Géré par Responsable ---");
        foreach (var r in budgetParResponsable)
        {
            Console.WriteLine($"- {r.NomResponsable,-15} | Total Budgétisé: {r.BudgetTotal:C}");
        }
        // Alice Martin: 130 000 € (50k + 80k)
        // Diana Pomp: 150 000 € (120k + 30k)
        // Charlie Noel: 60 000 €
        // Bob Dupont (Id 102) n'apparaît pas car il n'est responsable d'aucun projet.
        // Le Responsable 999 est exclu de l'affichage final car il ne correspond pas à un Employe connu.
    }
}