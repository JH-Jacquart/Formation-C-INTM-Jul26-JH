using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Percolation
{
    public class Percolation
    {
        private readonly bool[,] _open;
        private readonly bool[,] _full;
        private readonly int _size;
        private bool _percolate;

        public Percolation(int size)
        {
            if (size <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(size), size, "Taille de la grille négative ou nulle.");
            }

            _open = new bool[size, size];
            _full = new bool[size, size];
            _size = size;
        }

        //1.a
        public bool IsOpen(int i, int j)
        {
            return _open[i, j];
        }

        private bool IsFull(int i, int j)
        {
            return _full[i, j];
        }

        //1.b
        public bool Percolate()
        {
            return _percolate;
        }

        //2
        private List<KeyValuePair<int, int>> CloseNeighbors(int i, int j)
        {
            List<KeyValuePair<int, int>> voisins = new List<KeyValuePair<int, int>>();

            // Si touche pas le haut
            if (i > 0)
                voisins.Add(new KeyValuePair<int, int>(i - 1, j));

            // Si touche pas le bas
            if (i < _size - 1)
                voisins.Add(new KeyValuePair<int, int>(i + 1, j));

            // Si touche pas la gauche
            if (j > 0)
                voisins.Add(new KeyValuePair<int, int>(i, j - 1));

            // Si touche pas la droite
            if (j < _size - 1)
                voisins.Add(new KeyValuePair<int, int>(i, j + 1));

            return voisins;
        }

        //3.a /4
        public void Open(int i, int j)
        {
            // Si déjà ouverte, on ne fait rien
            if (IsOpen(i, j))
                return;

            // On ouvre la case
            _open[i, j] = true;

            // Si c'est sur la première ligne, alors elle est directement pleine
            if (i == 0)
            {
                Fill(i, j);
            }
            else
            {
                // Si un voisin est plein, elle devient pleine
                foreach (var voisin in CloseNeighbors(i, j))
                {
                    if (_full[voisin.Key, voisin.Value])
                    {
                        Fill(i, j);
                        break;
                    }
                }
            }
        }

        private void Fill(int i, int j)
        {
            // La case est déjà pleine
            if (IsFull(i, j))
                return;

            //On la remplit
            _full[i, j] = true;

            // Si on atteint la dernière ligne, la grille percole
            if (i == _size - 1)
                _percolate = true;

            // Propagation aux voisins ouverts
            foreach (var voisin in CloseNeighbors(i, j))
            {
                int x = voisin.Key;
                int y = voisin.Value;

                if (_open[x, y] && !_full[x, y])
                {
                    Fill(x, y);
                }
            }
        }
//3.b La performance est de n² dans le pire cas
//3.c Cela a peu de chances de se produire car il faudrait que toutes les cases soient déja ouvertes avant notre action, de sorte à ce que que la méthode
// Fill soit appelée pour toutes les remplir. Dans un carré de N par N cela pourrait donc arriver au maximum N² fois. Il faudrait que toutes les cases soient
// préalablement ouvertes, ce qui est peu probable.
//4 
    }
}
