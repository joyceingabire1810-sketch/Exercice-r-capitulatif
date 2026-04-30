using System;

public class Bus : Vehicule, ILocalisable
{
    private bool estEnZonePayante;

    private double latitude;
    private double longitude;

    public double Latitude
    {
        get { return latitude; }
    }

    public double Longitude
    {
        get { return longitude; }
    }

    public Bus(int numero, int capacite, int puissance, bool zonePayante)
        : base(numero, capacite, puissance)
    {
        estEnZonePayante = zonePayante;
    }

    public override void Demarrer()
    {
        GetMoteur().Demarrer();

        string zone = estEnZonePayante ? "payante" : "gratuite";

        Console.WriteLine($"Bus {Numero} prêt - zone {zone}");
    }

    public override string GetTypeVehicule()
    {
        return "Bus";
    }

    public void ActualiserPosition(double lat, double lon)
    {
        latitude = lat;
        longitude = lon;
    }
}
