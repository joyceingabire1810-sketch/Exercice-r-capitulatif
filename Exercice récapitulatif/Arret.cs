using System;

public class Arret
{
    private string nom;
    private int passagersEnAttente;

    public string Nom
    {
        get { return nom; }
    }

    public Arret(string nom)
    {
        this.nom = nom;
        passagersEnAttente = 0;
    }

    public void AjouterPassagers(int nb)
    {
        if (nb < 0)
            throw new Exception("Nombre invalide.");

        passagersEnAttente += nb;
    }

    public int FaireMonter(int nb)
    {
        int montes = Math.Min(nb, passagersEnAttente);
        passagersEnAttente -= montes;
        return montes;
    }

    public int GetPassagersEnAttente()
    {
        return passagersEnAttente;
    }
}