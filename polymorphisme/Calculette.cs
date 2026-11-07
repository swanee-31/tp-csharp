using System;

public class Calculette
{
    public void Run()
    {
        Console.WriteLine("--- Démarrage de la Calculatrice Sûre ---");
        
        try
        {
            // 1. Lecture du premier nombre
            Console.Write("Entrez le dividende (nombre 1) : ");
            string input1 = Console.ReadLine();
            double nombre1 = double.Parse(input1); // Peut lancer FormatException

            // 2. Lecture du second nombre
            Console.Write("Entrez le diviseur (nombre 2) : ");
            string input2 = Console.ReadLine();
            double nombre2 = double.Parse(input2); // Peut lancer FormatException

            // 3. Effectuer la division
            if (nombre2 == 0)
            {
                // Bien que l'opération 'nombre1 / nombre2' puisse gérer la division par zéro avec Infinity,
                // il est souvent préférable de la lancer explicitement pour un comportement clair.
                throw new DivideByZeroException("Le diviseur ne peut être zéro."); 
            }
            
            double resultat = nombre1 / nombre2;
            Console.WriteLine($"\nRésultat de la division : {resultat}");
        }
        catch (FormatException ex)
        {
            // Gestion de l'erreur de conversion
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nERREUR SPÉCIFIQUE : Entrée invalide. {ex.Message}.");
            Console.WriteLine("Veuillez n'entrer que des chiffres.");
        }
        catch (DivideByZeroException ex)
        {
            // Gestion de la division par zéro
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nERREUR SPÉCIFIQUE : {ex.Message}");
        }
        catch (Exception ex)
        {
            // Gestion de toute autre erreur inattendue
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nERREUR INATTENDUE : {ex.Message}");
        }
        finally
        {
            // Le bloc finally est toujours exécuté
            Console.ResetColor(); // Réinitialise la couleur après l'affichage de l'erreur
            Console.WriteLine("\n--- Processus de calcul terminé. ---");
        }
    }
}