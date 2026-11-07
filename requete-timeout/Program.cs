using System;
using System.Threading;
using System.Threading.Tasks;

public class TacheTimeout
{
    public static async Task Main()
    {
        // Le délai de la tâche est de 4000ms, mais le timeout est de 2500ms.
        const int TIMEOUT_MS = 2500; 
        
        // 1. Configuration du timeout dès la création du CancellationTokenSource
        CancellationTokenSource cts = new CancellationTokenSource(TIMEOUT_MS);
        CancellationToken token = cts.Token;
        
        Console.WriteLine($"Lancement de la requête avec un timeout de {TIMEOUT_MS} ms.");

        try
        {
            // 2. Lancement de la tâche lente avec le jeton de timeout
            await FaireRequeteLenteAsync(token); 
            
            Console.WriteLine("Résultat reçu."); // Ne devrait pas être atteint
        }
        catch (OperationCanceledException)
        {
            // 3. Gestion de l'exception
            if (token.IsCancellationRequested) 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[ERREUR] TIMEOUT DÉPASSÉ ! La requête a été annulée après 2500 ms.");
            }
            else
            {
                // Cas d'annulation par un autre moyen si nous n'avions pas utilisé le timeout
                Console.WriteLine("Opération annulée par un appel externe.");
            }
        }
        finally
        {
            cts.Dispose();
            Console.ResetColor();
        }
    }

    public static async Task FaireRequeteLenteAsync(CancellationToken token)
    {
        Console.WriteLine("[Tâche] Début de l'attente de 4 secondes...");
        
        try
        {
            // La méthode Task.Delay(int, CancellationToken) surveille le jeton.
            await Task.Delay(4000, token); 
            
            Console.WriteLine("[Tâche] Données reçues.");
        }
        catch (OperationCanceledException)
        {
            // Si le jeton est annulé (par le timeout), Task.Delay lève cette exception.
            // On la relance pour que l'appelant (Main) puisse la capturer.
            throw; 
        }
    }
}