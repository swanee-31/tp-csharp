using System;
using System.Collections.Generic;

public class GestionnaireTaches
{
    public void Run()
    {
        // 1. Liste des tâches à faire (List<string>)
        List<string> tachesAFaire = new List<string>
        {
            "Faire les courses",
            "Coder l'exercice C#",
            "Répondre aux emails",
            "Planifier les vacances"
        };
        Console.WriteLine("--- Tâches initiales ---");
        // Parcours simple de la liste
        foreach (var tache in tachesAFaire)
        {
            Console.WriteLine($"- {tache}");
        }

        // 2. Dictionnaire pour l'état d'achèvement (Dictionary<string, bool>)
        Dictionary<string, bool> etatTaches = new Dictionary<string, bool>();

        // 3. HashSet pour les catégories uniques (HashSet<string>)
        HashSet<string> categories = new HashSet<string>();
        categories.Add("Personnel");
        categories.Add("Travail");
        categories.Add("Coding");
        categories.Add("Personnel"); // Tentative d'ajout doublon (ignoré)

        Console.WriteLine("\n--- Initialisation du Dictionnaire ---");
        
        // Parcours de la liste pour initialiser le dictionnaire
        foreach (string tache in tachesAFaire)
        {
            // Ajout au dictionnaire : la clé est la tâche, la valeur initiale est false
            etatTaches.Add(tache, false);
            Console.WriteLine($"Ajout de '{tache}' à l'état 'En cours'.");
        }

        // 4. Simulation de Mise à Jour (modification)
        string tacheAccomplie = "Coder l'exercice C#";
        if (etatTaches.ContainsKey(tacheAccomplie))
        {
            etatTaches[tacheAccomplie] = true;
            Console.WriteLine($"\nSUCCESS: La tâche '{tacheAccomplie}' est marquée comme complétée.");
        }

        Console.WriteLine("\n--- État Final du Dictionnaire (Parcours) ---");
        
        // Parcours du Dictionnaire avec KeyValuePair
        foreach (KeyValuePair<string, bool> paire in etatTaches)
        {
            // Ternaire pour l'affichage conditionnel
            string statut = paire.Value ? "COMPLÉTÉ" : "EN COURS";
            Console.WriteLine($"- {paire.Key}: {statut}");
        }

        Console.WriteLine($"\nNombre de catégories uniques: {categories.Count}."); // Devrait afficher 3
    }
}