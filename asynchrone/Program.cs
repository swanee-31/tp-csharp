// Cours IPI : fonctions asynchrones (async, await)


public class Program()
{
    public static async Task Main()
    {
        Console.WriteLine("1. Démarrage du programme principal (Main).");

        // --- Exécution NON BLOQUANTE ("Fire-and-Forget") ---
        // On appelle la méthode asynchrone et on stocke l'objet Task, 
        // mais on n'utilise PAS 'await'.
        Task telechargementTask = TelechargerDonneesAsync(2000);

        Console.WriteLine("\n2. Le Main continue son exécution IMMÉDIATEMENT.");
        Console.WriteLine("   -> Tâche principale : Effectue d'autres travaux...");

        // Simulation d'un travail synchrone pendant que la tâche asynchrone tourne en arrière-plan
        for (int i = 0; i < 3; i++)
        {
            await Task.Delay(300); // Petite pause pour simuler un travail
            Console.WriteLine($"   -> Tâche principale : Progression {i + 1}/3");
        }

        Console.WriteLine("\n3. Le Main a terminé ses autres travaux. Attente du téléchargement...");

        // À la fin, on utilise AWAIT pour garantir que la tâche se termine 
        // avant que l'application console ne se coupe.  
        await telechargementTask; // On attend la fin de la tâche asynchrone
        Console.WriteLine("4. Les données ont été traitées. Fin du programme.");
        
        await PreparationThe.Run();
    }

    public static async Task TelechargerDonneesAsync(int delay)
    {
    Console.WriteLine($"  -> Tâche asynchrone : Début du téléchargement...");
        
        // Tâche asynchrone I/O : Simule un délai de 2 secondes
        await Task.Delay(2000); 
        
        Console.WriteLine("  <- Tâche asynchrone : Données reçues et traitées.");
    }
}


