
public class AsyncTest
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Démarrage du programme principal.");

        // 1. Appel de la méthode asynchrone en utilisant 'await'
        string resultat = await TelechargerDonneesAsync("http://example.com");

        Console.WriteLine($"\nRéception du contenu (longueur: {resultat.Length}).");
        Console.WriteLine("Fin du programme principal.");
    }

    // Votre méthode asynchrone (pour référence)
    public static async Task<string> TelechargerDonneesAsync(string url)
    {
        Console.WriteLine($"  -> Tâche asynchrone : Début du téléchargement de {url}...");
        // Simulation d'une tâche longue I/O (réseau)
        await Task.Delay(2000);
        Console.WriteLine("  <- Tâche asynchrone : Téléchargement terminé.");

        return "Contenu simulé très long.";
    }
}