using System;

public class Tram : Vehicule
{
    private int numeroRail;

    public Tram(int numero, int capacite, int puissance, int numeroRail)
        : base(numero, capacite, puissance)
    {
        this.numeroRail = numeroRail;
    }

    public override void Demarrer()
    {
        base.GetMoteur().Demarrer();

        Console.WriteLine($"Tram {Numero} sur rail {numeroRail} - prêt");
    }

    public override string GetTypeVehicule()
    {
        return "Tram";
    }
}