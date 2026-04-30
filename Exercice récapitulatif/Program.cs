using System;

class Program
{
    static void Main(string[] args)
    {
        Bus bus1 = new Bus(1, 60, 300, true);
        Bus bus2 = new Bus(2, 60, 300, false);
        Tram tram = new Tram(3, 120, 450, 2);
        MetroAutomatique metro = new MetroAutomatique(4, 200, 500);

        Arret a1 = new Arret("Gare Centrale");
        Arret a2 = new Arret("Université");
        Arret a3 = new Arret("Marché");

        a1.AjouterPassagers(10);
        a2.AjouterPassagers(6);
        a3.AjouterPassagers(8);

        Arret[] arrets = { a1, a2, a3 };
        Vehicule[] flotte = { bus1, bus2, tram, metro };

        Ligne ligne42 = new Ligne(42, arrets, flotte);

        Console.WriteLine("Puissance max : " + Moteur.GetPuissanceMax());

        ligne42.LancerService();

        ligne42.SimulerTour();

        bus1.Accelerer(40);

        try
        {
            bus1.FixerVitesse(-50);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine("Erreur vitesse : " + ex.Message);
        }

        ILocalisable localisable = bus1;
        localisable.ActualiserPosition(50.85, 4.35);

        Console.WriteLine(
            $"Position bus1 : {localisable.Latitude}, {localisable.Longitude}"
        );

        foreach (Vehicule v in flotte)
        {
            Console.WriteLine(v.GetTypeVehicule());
        }

        foreach (Vehicule v in flotte)
        {
            if (v is MetroAutomatique metroAuto)
            {
                metroAuto.SignalerIncident("Porte bloquée");
            }
        }
    }
}