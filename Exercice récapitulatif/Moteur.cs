using System;

public class Moteur
{
    private int puissance;
    private bool allume;

    private static int puissanceMax = 500;

    public int Puissance
    {
        get { return puissance; }
    }

    public Moteur(int puissance, bool allume = false)
    {
        this.puissance = puissance;
        this.allume = allume;
    }

    public void Demarrer()
    {
        allume = true;
    }

    public void Arreter()
    {
        allume = false;
    }

    public bool EstAllume()
    {
        return allume;
    }

    public int GetPuissance()
    {
        return puissance;
    }

    public static int GetPuissanceMax()
    {
        return puissanceMax;
    }
}
