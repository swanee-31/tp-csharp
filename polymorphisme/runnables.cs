public class runNotifiable
{
    public void Run()
    {
        // Création d'objets (instances)
        NotificationEmail email = new NotificationEmail
        {
            Destinataire = "alice@mail.com",
            Sujet = "Votre Commande"
        };

        NotificationSMS sms = new NotificationSMS
        {
            Destinataire = "+33601020304",
            NumeroExpediteur = "ServiceAlerte"
        };

        // Liste de type INotifiable (Polymorphisme - Une variable peut référencer 
        // plusieurs types différents qui implémentent l'interface)
        List<INotifiable> notifications = new List<INotifiable> { email, sms };

        Console.WriteLine("Traitement Polymorphique des Notifications :\n");

        foreach (var notif in notifications)
        {
            // Le compilateur sait que chaque objet a une méthode Envoyer() grâce à INotifiable.
            // Le CLR détermine quelle version spécifique de FormaterMessage() appeler 
            // au moment de l'exécution (Polymorphisme Dynamique).
            notif.Envoyer();
        }
    }
}

public class runGestionnaireTaches
{
    public void Run()
    {
        var gestionnaire = new GestionnaireTaches();
        gestionnaire.Run();
    }
}

public class runCalculette
{
    public void Run()
    {
        var calculette = new Calculette();
        calculette.Run();
    }
}

public class runAnalyseVentes
{
    public void Run()
    {
        var analyse = new AnalyseVentes();
        analyse.Run();
    }
}