using System;

public abstract class Vehicule
{
    private int numero;
    private int vitesse;
    private int capaciteMax;
    private Moteur moteur;

    public int Numero
    {
        get { return numero; }
    }

    public int Vitesse
    {
        get { return vitesse; }
        private set
        {
            if (value < 0 || value > 120)
                throw new ArgumentOutOfRangeException("La vitesse doit être entre 0 et 120.");

            vitesse = value;
        }
    }

    public Vehicule(int numero, int capaciteMax, int puissanceMoteur, int vitesse = 0)
    {
        this.numero = numero;
        this.capaciteMax = capaciteMax;
        moteur = new Moteur(puissanceMoteur);
        this.vitesse = vitesse;
    }

    public void Accelerer(int increment)
    {
        Vitesse += increment;
    }

    public void Freiner(int decrement)
    {
        Vitesse -= decrement;

        if (Vitesse < 0)
            Vitesse = 0;
    }

    protected Moteur GetMoteur()
    {
        return moteur;
    }

    public void FixerVitesse(int nouvelleVitesse)
    {
        Vitesse = nouvelleVitesse;
    }

    public abstract void Demarrer();

    public abstract string GetTypeVehicule();

    public void AfficherEtat()
    {
        Console.WriteLine(
            $"Vehicule {numero} | Type : {GetTypeVehicule()} | Vitesse : {vitesse} km/h | Moteur allumé : {moteur.EstAllume()}"
        );
    }
}