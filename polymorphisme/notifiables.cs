using System;
using System.Collections.Generic;

// 1. Interface INotifiable (Contrat d'abstraction)
public interface INotifiable
{
    string Destinataire { get; set; }
    void Envoyer();
}

// 2. Classe Abstraite Notification (Implémentation partielle du contrat)
public abstract class Notification : INotifiable
{
    // Implémentation de la propriété de l'interface
    public required string Destinataire { get; set; }

    // Méthode abstraite : doit être implémentée par toutes les classes non abstraites dérivées
    public abstract void FormaterMessage();

    // Méthode concrète implémentant la méthode de l'interface
    public void Envoyer()
    {
        Console.WriteLine("--- Démarrage de l'envoi ---");
        
        // Appel à la méthode abstraite qui sera résolue au runtime (Polymorphisme)
        FormaterMessage(); 
        
        Console.WriteLine($"Notification envoyée à {Destinataire}.");
        Console.WriteLine("---------------------------\n");
    }
}

// 3. Classe NotificationEmail (Hérite et Implémente le comportement abstrait)
public class NotificationEmail : Notification
{
    public required string Sujet { get; set; }

    // Le mot-clé 'override' est OBLIGATOIRE pour implémenter la méthode abstraite
    public override void FormaterMessage()
    {
        Console.WriteLine($"[Email] Corps formaté pour {Destinataire} avec Sujet : \"{Sujet}\".");
    }
}

// 4. Classe NotificationSMS (Hérite et Implémente un autre comportement)
public class NotificationSMS : Notification
{
    public required string NumeroExpediteur { get; set; }

    public override void FormaterMessage()
    {
        Console.WriteLine($"[SMS] Texte formaté pour {Destinataire} depuis le numéro : {NumeroExpediteur}.");
    }
}
