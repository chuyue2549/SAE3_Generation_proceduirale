using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TdGenProcedurale.Modele.AlgorithmesGeneration.Realisations.Graphes;
using TdGenProcedurale.Modele.Cartes;
using TdGenProcedurale.Modele.Cartes.Salles;
using TdGenProcedurale.Modele.Cartes.Salles.Realisations;

namespace TdGenProcedurale.Modele.AlgorithmesGeneration.Realisations
{
    public class AlgorithmeCarteVide : IAlgorithmeGeneration
    {
        public Carte Generer(string seed)
        {
            Graphe graphe = new Graphe();
            GenerateurAleatoire.SetSeed(seed);
  

            Coordonnees cordonnees = GenerateurAleatoire.NextCoordonnees();
            Coordonnees cordonneesBoss = GenerateurAleatoire.NextCoordonnees();
            Coordonnees cordonneesItem = GenerateurAleatoire.NextCoordonnees();
            while (cordonnees.Distance(cordonneesBoss) < 3 || cordonneesBoss.Distance(cordonneesItem) < 3 || cordonnees.Distance(cordonneesItem) < 3)
            {
                cordonnees = GenerateurAleatoire.NextCoordonnees();
                cordonneesBoss = GenerateurAleatoire.NextCoordonnees();
                cordonneesItem = GenerateurAleatoire.NextCoordonnees();
            }

            Sommet SalleDepart = graphe.GetSommet(cordonnees.Ligne, cordonnees.Colonne);
            SalleDepart.TypeSalle = Cartes.Salles.TypeSalle.START;

            Sommet SalleBoss = graphe.GetSommet(cordonneesBoss.Ligne, cordonneesBoss.Colonne);
            SalleBoss.TypeSalle = Cartes.Salles.TypeSalle.BOSS;

            Sommet SalleItem = graphe.GetSommet(cordonneesItem.Ligne, cordonneesItem.Colonne);
            SalleItem.TypeSalle = Cartes.Salles.TypeSalle.ITEM;

            //Isolement des salles BOSS et Item
            Sommet voisinBoss = SalleBoss.Voisins[GenerateurAleatoire.Next(SalleBoss.Voisins.Count)];
            foreach (Sommet sommet in SalleBoss.Voisins)
            {
                if (sommet != voisinBoss) sommet.TypeSalle = Cartes.Salles.TypeSalle.VIDE;
            }

            Sommet voisinItem = SalleItem.Voisins[GenerateurAleatoire.Next(SalleItem.Voisins.Count)];
            foreach (Sommet sommet in SalleItem.Voisins)
            {
                if (sommet != voisinItem) sommet.TypeSalle = Cartes.Salles.TypeSalle.VIDE;
            }

            List<Sommet> listeDesSommets = graphe.Parcours(SalleDepart, null);
            for (int i = 0; i < 40; i++)
            {
                listeDesSommets = this.SupprimerSommet(graphe, listeDesSommets, SalleDepart, SalleBoss, SalleItem);
            }


            return graphe.ToCarte();
        }

        private List<Sommet> SupprimerSommet(Graphe graphe, List<Sommet> listeDesSommets, Sommet SalleDepart, Sommet SalleBoss, Sommet SalleItem)
        {
            Sommet sommetAEnlever = listeDesSommets[GenerateurAleatoire.Next(listeDesSommets.Count)];
            List<Sommet> resultat = listeDesSommets;
            if (sommetAEnlever != SalleDepart)
            {
                List<Sommet> newListeDesSommets = graphe.Parcours(SalleDepart,
                sommetAEnlever);
                if (newListeDesSommets.Contains(SalleBoss) && newListeDesSommets.Contains(SalleItem) && newListeDesSommets.Count > 25)
                {
                    resultat = newListeDesSommets;
                    for (int i = 0; i < Carte.Taille; i++)
                    {
                        for (int j = 0; j < Carte.Taille; j++)
                        {
                            if (!resultat.Contains(graphe.GetSommet(i, j)))
                            {
                                graphe.GetSommet(i, j).TypeSalle = Cartes.Salles.TypeSalle.VIDE;
                            }
                        }
                    }
                }
            }
            return resultat;
        }



    }
}
