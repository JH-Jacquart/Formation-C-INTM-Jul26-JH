using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public class Cesar
    {
        private readonly char[,] _cesarTable;

        public Cesar()
        {
            _cesarTable = new char[,]
            {
                { 'A', 'D' },
                { 'B', 'E' },
                { 'C', 'F' },
                { 'D', 'G' },
                { 'E', 'H' },
                { 'F', 'I' },
                { 'G', 'J' },
                { 'H', 'K' },
                { 'I', 'L' },
                { 'J', 'M' },
                { 'K', 'N' },
                { 'L', 'O' },
                { 'M', 'P' },
                { 'N', 'Q' },
                { 'O', 'R' },
                { 'P', 'S' },
                { 'Q', 'T' },
                { 'R', 'U' },
                { 'S', 'V' },
                { 'T', 'W' },
                { 'U', 'X' },
                { 'V', 'Y' },
                { 'W', 'Z' },
                { 'X', 'A' },
                { 'Y', 'B' },
                { 'Z', 'C' }
            };
        }

        public string CesarCode(string line)
        {
            if (line == null || line == string.Empty)
                return line;

            StringBuilder result = new StringBuilder();

            foreach (char c in line)
            {
                bool found = false;

                for (int i = 0; i < _cesarTable.GetLength(0); i++)
                {
                    if (c == _cesarTable[i, 0])
                    {
                        result.Append(_cesarTable[i, 1]);
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        public string DecryptCesarCode(string line)
        {
            if (line == null || line == string.Empty)
                return line;

            StringBuilder result = new StringBuilder();

            foreach (char c in line)
            {
                bool found = false;

                for (int i = 0; i < _cesarTable.GetLength(0); i++)
                {
                    if (c == _cesarTable[i, 1])
                    {
                        result.Append(_cesarTable[i, 0]);
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        public string GeneralCesarCode(string line, int x)
        {
            if (line == null || line == string.Empty)
                return line;

            StringBuilder result = new StringBuilder();

            foreach (char c in line)
            {
                if (c >= 'A' && c <= 'Z')
                    result.Append((char)('A' + (c - 'A' + x) % 26));
                else
                    result.Append(c);
            }

            return result.ToString();
        }

        public string GeneralDecryptCesarCode(string line, int x)
        {
            if (line == null || line == string.Empty)
                return line;

            StringBuilder result = new StringBuilder();

            foreach (char c in line)
            {
                if (c >= 'A' && c <= 'Z')
                    result.Append((char)('A' + (c - 'A' - x) % 26));
                else
                    result.Append(c);
            }

            return result.ToString();
        }
    }
}
