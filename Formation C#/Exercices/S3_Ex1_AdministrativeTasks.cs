using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public static class AdministrativeTasks
    {
        public static string EliminateSeditiousThoughts(string text, string[] prohibitedTerms)
        {
            if (text == null || text == string.Empty || prohibitedTerms == null || prohibitedTerms.Length == 0)
                return text;

            StringBuilder result = new StringBuilder();

            int i = 0;

            while (i < text.Length)
            {
                if (char.IsLetter(text[i])) //check début mot
                {
                    int start = i; //délimite debut mot

                    while (i < text.Length && char.IsLetter(text[i])) //tant qu'on est dans le mot
                        i++;

                    string word = text.Substring(start, i - start); //délimite l'intervalle du mot

                    bool forbidden = false; //initialisation état mot interdit

                    foreach (string term in prohibitedTerms) //boucle sur la liste des mots, et check chacun, si correspond => état interdit
                    {
                        if (word == term )                                                      //.Equals(term, StringComparison.OrdinalIgnoreCase))
                        {
                            forbidden = true;
                            break;
                        }
                    }

                    if (forbidden) //si interdit ajoute autant de x que la taille du mot
                    {
                        for (int j = 0; j < word.Length; j++)
                            result.Append('X');
                    }
                    else //sinon rajoute juste le mot
                    {
                        result.Append(word);
                    }
                }
                else
                {
                    result.Append(text[i]);
                    i++;
                }
            }

            return result.ToString();
        }

        public static bool ControlFormat(string line)
        {
            if (string.IsNullOrEmpty(line) || line.Length != 30)
                return false;

            // Vérification du titre (4)
            string title = line.Substring(0, 4);

            if (title != "M.  " && title != "Mme " && title != "Mlle")
                return false;

            // Vérification du nom (12)
            string lastName = line.Substring(4, 12).Trim();

            if (lastName.Length == 0)
                return false;

            foreach (char c in lastName)
            {
                if (!char.IsLetter(c))
                    return false;
            }

            // Vérification du prénom (12)
            string firstName = line.Substring(16, 12).Trim();

            if (firstName.Length == 0)
                return false;

            foreach (char c in firstName)
            {
                if (!char.IsLetter(c))
                    return false;
            }

            // Vérification de l'âge (2)
            string age = line.Substring(28, 2);

            if (!char.IsDigit(age[0]) || !char.IsDigit(age[1]))
                return false;

            return true;
        }

        public static string ChangeDate(string report)
        {
            if (report == null || report == string.Empty)
                return report;

            StringBuilder result = new StringBuilder();

            int i = 0;

            while (i < report.Length)
            {
                // Vérifie qu'il reste au moins 10 caractères pour une date AAAA-MM-JJ
                if (i + 10 <= report.Length)
                {
                    string possibleDate = report.Substring(i, 10);

                    if (possibleDate[4] == '-' &&
                        possibleDate[7] == '-' &&
                        char.IsDigit(possibleDate[0]) &&
                        char.IsDigit(possibleDate[1]) &&
                        char.IsDigit(possibleDate[2]) &&
                        char.IsDigit(possibleDate[3]) &&
                        char.IsDigit(possibleDate[5]) &&
                        char.IsDigit(possibleDate[6]) &&
                        char.IsDigit(possibleDate[8]) &&
                        char.IsDigit(possibleDate[9]))
                    {
                        string year = possibleDate.Substring(0, 4);
                        string month = possibleDate.Substring(5, 2);
                        string day = possibleDate.Substring(8, 2);

                        // Nouveau format JJ.MM.AA
                        result.Append(day);
                        result.Append('.');
                        result.Append(month);
                        result.Append('.');
                        result.Append(year.Substring(2, 2));

                        i += 10;
                        continue;
                    }
                }

                // Si ce n'est pas une date, on copie simplement le caractère
                result.Append(report[i]);
                i++;
            }

            return result.ToString();

        }
    }
}
