using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public static class ClassCouncil
    {
        public static void SchoolMeans(string input, string output)
        {
            // dictionnaires pour stocker la somme des notes et le nombre de notes d'une matière
            Dictionary<string, double> sommes = new Dictionary<string, double>();
            Dictionary<string, int> nombres = new Dictionary<string, int>();

            // lecture fichier d'entrée
            foreach (string ligne in File.ReadLines(input))
            {
                //osef champs[0]/nom éleve
                string[] champs = ligne.Split(';');
                string matiere = champs[1];
                double note = double.Parse(champs[2]);

                if (!sommes.ContainsKey(matiere))
                {
                    sommes[matiere] = 0;
                    nombres[matiere] = 0;
                }

                sommes[matiere] = sommes[matiere] + note;
                nombres[matiere] = nombres[matiere] + 1;
            }

            // écriture fichier de sortie
            using (StreamWriter writer = new StreamWriter(output))
            {
                //writer.WriteLine("Matiere;Moyenne");

                foreach (string matiere in sommes.Keys)
                {
                    //Console.WriteLine(matiere);//test
                    double moyenne = sommes[matiere] / nombres[matiere];
                    writer.WriteLine(matiere + ";" + moyenne.ToString("0.0"));
                }
            }
        }
    }
}
