using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TdGenProcedurale.Modele.AlgorithmesGeneration.Realisations.Graphes;
using TdGenProcedurale.Modele.Cartes;

namespace TdGenProcedurale.Modele.AlgorithmesGeneration.Realisations
{
    public class AlgorithmeEliminationSimple
    {
        private List<Sommet> SupprimerSommet(Graphe graphe, List<Sommet> listeDesSommets, Sommet SalleDepart, Sommet SalleBoss, Sommet SalleItem)
        {
            Sommet sommetAEnlever =
            listeDesSommets[GenerateurAleatoire.Next(listeDesSommets.Count)];
            List<Sommet> resultat = listeDesSommets;
            if (sommetAEnlever != SalleDepart)
            {
                List<Sommet> newListeDesSommets = graphe.Parcours(SalleDepart,
                sommetAEnlever);
                if (newListeDesSommets.Contains(SalleBoss) &&
                newListeDesSommets.Contains(SalleItem) && newListeDesSommets.Count > 25)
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