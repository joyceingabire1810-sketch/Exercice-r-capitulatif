using System;

public class Ligne
{
    private int numeroLigne;
    private Arret[] arrets;
    private Vehicule[] vehicules;

    public Ligne(int numeroLigne, Arret[] arrets, Vehicule[] vehicules)
    {
        this.numeroLigne = numeroLigne;
        this.arrets = arrets;
        this.vehicules = vehicules;
    }

    public void LancerService()
    {
        foreach (Vehicule vehicule in vehicules)
        {
            vehicule.Demarrer();
        }
    }

    public void SimulerTour()
    {
        foreach (Vehicule vehicule in vehicules)
        {
            foreach (Arret arret in arrets)
            {
                int montes = arret.FaireMonter(5);

                Console.WriteLine(
                    $"{vehicule.GetTypeVehicule()} {vehicule.Numero} arrive à {arret.Nom} : {montes} passagers montent."
                );

                vehicule.AfficherEtat();
            }
        }
    }

    public Vehicule[] GetVehicules()
    {
        return vehicules;
    }
}