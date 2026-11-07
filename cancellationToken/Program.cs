
public class AnnulationTache
{
    public static async Task Main(string[] args)
    {
        // 1. Création de la source de tokens d'annulation.
        CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken token = cts.Token; // Le jeton à distribuer
        
        // Lancer la tâche asynchrone
        Task longTravailTask = ExecuterLongTravailAsync(token);

        try
        {
            Console.WriteLine("Tâche lancée. Attente de 1,5 seconde avant l'annulation...");
            
            // Simuler un événement qui déclenche l'annulation (ici, un simple délai)
            await Task.Delay(1500); 

            // 2. Annulation : Signaler à toutes les tâches utilisant ce jeton d'arrêter.
            cts.Cancel();
            Console.WriteLine("\n[Main] Le signal d'annulation a été envoyé.");

            // 3. Attendre la fin de la tâche (même si elle a été annulée).
            await longTravailTask; 

            Console.WriteLine("[Main] Tâche terminée normalement (improbable ici).");
        }
        catch (OperationCanceledException ex)
        {
            // 4. Gestion de l'annulation
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n[Main] Tâche interceptée et annulée correctement. Message: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[Main] Erreur inattendue: {ex.Message}");
        }
        finally
        {
            Console.ResetColor();
            // Bonne pratique : Libérer les ressources de la source
            cts.Dispose(); 
        }
    }

    public static async Task ExecuterLongTravailAsync(CancellationToken token)
    {
        Console.WriteLine("\n[Tâche] Début du long travail (5 étapes)...");
        try
        {
            for (int i = 0; i < 5; i++)
            {
                // **Point de contrôle 1 : Vérification explicite**
                if (token.IsCancellationRequested)
                {
                    Console.WriteLine("[Tâche] Annulation demandée : Sortie par break.");
                    break; // Sortie du travail
                }

                Console.WriteLine($"[Tâche] Étape {i + 1} en cours...");
                
                // Simuler un travail asynchrone (important pour ne pas bloquer)
                await Task.Delay(1000, token); // **Point de contrôle 2 : Le Task.Delay prend le token en charge**
            }
            Console.WriteLine("[Tâche] Travail terminé sans annulation.");
        }
        catch (OperationCanceledException)
        {
            // C'est ici que l'exception levée par Task.Delay() est attrapée.
            Console.WriteLine("[Tâche] Le travail a été arrêté par une exception d'annulation.");
            // Important : relancer l'exception pour que l'appelant sache que la tâche n'a pas réussi.
            throw; 
        }
    }
}