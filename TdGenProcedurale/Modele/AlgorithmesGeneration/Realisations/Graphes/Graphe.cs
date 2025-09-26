using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TdGenProcedurale.Modele.Cartes;

namespace TdGenProcedurale.Modele.AlgorithmesGeneration.Realisations.Graphes
{
    public class Graphe
    {
        private Dictionary<Coordonnees,Sommet> sommets;

        public Graphe() 
        {
            this.sommets = new Dictionary<Coordonnees, Sommet>();
            for (int ligne = 0; ligne < Carte.Taille; ligne++)
            {
                for (int colonne = 0; colonne < Carte.Taille; colonne++)
                {
                    this.sommets[new Coordonnees(ligne, colonne)] = new Sommet();
                }
            }

            // Voisins du dessous
            for (int ligne = 0; ligne < Carte.Taille - 1; ligne++)
            {
                for (int colonne = 0; colonne < Carte.Taille; colonne++)
                {
                    this.GetSommet(ligne,colonne).AjouterVoisins(this.GetSommet(ligne+1,colonne));
                    this.GetSommet(ligne + 1, colonne).AjouterVoisins(this.GetSommet(ligne, colonne));
                }
            }

            //Voisin du droite
            for (int ligne = 0;ligne < Carte.Taille -1;  ligne++)
            {
                for(int colonne = 0;colonne < Carte.Taille-1;colonne++)
                {
                    this.GetSommet(ligne, colonne).AjouterVoisins(this.GetSommet(ligne, colonne+1));
                    this.GetSommet(ligne, colonne+1).AjouterVoisins(this.GetSommet(ligne, colonne));
                }
            }
        }
        public Sommet GetSommet(int ligne, int colonne)
        {
            Sommet? res = null;
            if (sommets.ContainsKey(new Coordonnees(ligne, colonne)))
            {
                res= this.sommets[new Coordonnees(ligne,colonne)];
            }
            return res;
        }

        public Carte ToCarte()
        {
            // creer carte vide
            Carte carte = new Carte();
            // chaque coordonnée dans dictionney ou tout les keys dans dictionney
            foreach (Coordonnees c in sommets.Keys)
            {
                // placer une salle
                carte.AjouterSalle(c.Ligne, c.Colonne, sommets[c].TypeSalle);
            }
            // c'est quoi type de la salle
            return carte;
        }

        public List<Sommet> Parcours(Sommet depart, Sommet aEnlever)
        {

         

            Dictionary<Sommet, bool> estVisite = new Dictionary<Sommet, bool>();
            foreach (Sommet sommet in sommets.Values)
            {
                estVisite[sommet] = false;
            }

            List<Sommet> aTraiter = new List<Sommet>();
            estVisite[depart] = true;
            aTraiter.Add(depart);

            while (aTraiter.Count > 0)
            {
                Sommet sommetEnCours = aTraiter[0];
                aTraiter.Remove(sommetEnCours);
                foreach (Sommet voisin in sommetEnCours.Voisins)
                {
                    if(voisin != aEnlever && voisin.TypeSalle != Cartes.Salles.TypeSalle.VIDE && !estVisite[voisin])
                    {
                        estVisite[voisin] = true;
                        aTraiter.Add(voisin);
                    }
                }
            }

            List<Sommet> sommetVisite = new List<Sommet>();
            foreach (Sommet sommet in sommets.Values)
            {
                if (estVisite[sommet])
                {
                    sommetVisite.Add(sommet);
                }
            }

            return sommetVisite;

        }

    }
}
