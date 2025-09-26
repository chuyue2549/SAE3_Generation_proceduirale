using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TdGenProcedurale.Modele.Cartes.Salles;

namespace TdGenProcedurale.Modele.AlgorithmesGeneration.Realisations.Graphes
{
    public class Sommet
    {
        private List<Sommet> voisins;
        private TypeSalle typeSalle;

        public Sommet()
        {
            this.voisins = new List<Sommet>();
            this.typeSalle = TypeSalle.NORMALE;
        }

        public TypeSalle TypeSalle
        {
            get { return typeSalle; }
            set { typeSalle = value; }
        }

        public List<Sommet> Voisins { get => voisins; }

        public void AjouterVoisins(Sommet s)
        {
            Voisins.Add(s);
        }
    }
}
