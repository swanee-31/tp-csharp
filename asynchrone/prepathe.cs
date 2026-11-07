

public class PreparationThe
{
    public static async Task Run()
    {
        Console.WriteLine("--- Démarrage de la journée ---");

        // Objectif 1 : Déclaration de la tâche (l'eau)
        Task tacheEau;
        Task tacheCasserole = PrendreCasseroleAsync();

        // ÉTAPE 1: Lancer la tâche asynchrone (l'eau) SANS utiliser 'await'
        tacheEau = FaireBouillirEauAsync(); // Lancement de la tâche sans bloquer (Fire-and-Forget)
       
        // ÉTAPE 2: Laisser le Main continuer avec la tâche synchrone (petit-déjeuner)
        PreparerPetitDejeuner();

        // ÉTAPE 3: Point de synchronisation : Attendre la fin de l'eau
        await Task.WhenAll(tacheCasserole,tacheEau); // Le Main attend ici uniquement si l'eau n'est pas encore prête


        // Finalisation
        Console.WriteLine("\n5. L'eau est prête. Le petit-déjeuner est terminé.");
        Console.WriteLine("6. Le Thé est servi !");
    }

    // [Le reste des méthodes reste inchangé]
    public static async Task FaireBouillirEauAsync()
    {
        Console.WriteLine("  -> 1a. Tâche asynchrone : Lancement de la bouilloire (4s)...");
        await Task.Delay(4000); // 4 secondes
        Console.WriteLine("  <- 1b. Tâche asynchrone : L'eau est bouillante !");
    }

    public static async Task PrendreCasseroleAsync()
    {
        Console.WriteLine("  -> Tâche asynchrone : Prendre une casserole (1s)...");
        await Task.Delay(300); // 0.3 seconde
        Console.WriteLine("  <- Tâche asynchrone : Casserole prise.");
    }
    public static void PreparerPetitDejeuner()
    {
        Console.WriteLine("\n2. Tâche principale : Je commence à préparer mon petit-déjeuner.");

        for (int i = 1; i <= 3; i++)
        {
            Task.Delay(1000).Wait(); // Simule 1 seconde de travail synchrone (bloquant)
            Console.WriteLine($"3. Tâche principale : Préparation en cours ({i}s de 3s)");
        }
        Console.WriteLine("4. Tâche principale : Petit-déjeuner prêt, j'attends le thé.");
    }
}

/*
Résultat Attendu (Explication)
Le résultat illustre bien la concurrence des tâches :

Le Main lance l'eau (démarre les 4s de compte à rebours).

Le Main commence le petit-déjeuner (durée 3s).

Pendant les 3 secondes de la préparation du petit-déjeuner, l'eau bout en arrière-plan.

À la fin des 3 secondes, le petit-déjeuner est prêt. À ce moment, il ne reste qu'environ 1 seconde d'attente pour l'eau.

Le Main arrive à await tacheEau; et n'a plus qu'à attendre la petite seconde restante (le temps économisé est 3 secondes).

Le message "L'eau est bouillante !" s'affiche, suivi immédiatement des messages de finalisation.

Si les tâches avaient duré le même temps (4s chacune), la dernière await n'aurait pas eu à attendre du tout, montrant ainsi l'efficacité d'avoir exécuté les tâches de façon concurrente
*/