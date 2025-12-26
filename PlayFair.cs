using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Playfair_SHARP
{
    internal static class PlayFair
    {
        private static readonly char[] alphabet = "ABCDEFGHIKLMNOPQRSTUVWXYZ".ToCharArray();

        private static string key;
        private static string input;
        private static char[,] matrix;

        static PlayFair() {
            key = string.Empty;
            input = string.Empty;
            matrix = createMatrix(key);
        }

        internal static string Key
        {
            get { return key; }
            set {
                string temp = value.Trim().ToUpper();
                if (validKey(temp)) {
                    key = temp;
                    matrix = createMatrix(key);
                    
                }
                else throw new Exception("Invalid key.\nMax length is 25.\nLetters only from A to Z.\nNo spaces.\nNo duplicates.");
            }
        }

        internal static bool validKey(string key) {
            HashSet<char> seen = new HashSet<char>();
            key = key.Trim();
            key = key.ToUpper();
            foreach (char c in key)
            {
                if (!Char.IsLetter(c)) return false;
            }

            int len = 0;
            foreach (char c in key) {
                if (seen.Contains(c)) return false;
                len++;
                seen.Add(c);
            }
            if (len > 25) return false;
            return true;
        }

        internal static string Input {
            get;set;
        }

        internal static char[,] createMatrix(string key) {
            HashSet<char> used = new HashSet<char>();
            key = key.Replace("J", "I");
            char[,] matrix = new char[5,5];
            int row = 0;
            int col = 0;
            foreach (char c in key) {
                if (col > 4) { row++;col = 0; }
                matrix[row, col] = c;
                col++;
                used.Add(c);
            }
            foreach (char c in alphabet) {
                if (used.Contains(c)) continue;
                used.Add(c);
                if (col >= 5) { row++; col = 0; }
                matrix[row, col] = c;
                col++;
            }
            return matrix;
        }



        internal static string Encrypt() {
            if (string.IsNullOrEmpty(Input) || string.IsNullOrEmpty(Input)) return string.Empty;
            string input = sanitizeInput(Input);
            StringBuilder cipher = new StringBuilder();
            List<(char, char)> letterPairs = getLetterPairs(input,true);
            Dictionary<char,(int,int)> letterCoords = getLetterCoords(matrix);
            foreach ((char,char) pair in letterPairs) {
                cipher.Append(encryptPair(pair.Item1,pair.Item2,letterCoords,matrix));
            }
            return cipher.ToString();
        }

        private static string sanitizeInput(string input) {
            if (string.IsNullOrEmpty(input) || string.IsNullOrWhiteSpace(input)) return string.Empty;
            StringBuilder sanitized = new StringBuilder();
            foreach (char c in input) {
                if (!char.IsLetter(c)) continue;
                sanitized.Append(c);
            }
            return sanitized.ToString().ToUpper();
        }

        private static List<(char, char)> getLetterPairs(string input,bool enc=true) {
            
            int n = input.Length;
            bool is_odd = n % 2 != 0;
            List<(char, char)> res = new List<(char, char)>();
            if (!enc) {
                for (int i = 0; i < n - 1; i+=2) {
                    int i1 = i;
                    int i2 = i + 1;
                    res.Add((input[i1], input[i2]));
                }
                return res;
            }
            for(int i = 0; i < n - 1; i+=2)
            {
                int i1 = i;
                int i2 = i + 1;
                char c1 = input[i1];
                char c2 = input[i2];
                if (c1 == c2)
                {
                    res.Add((c1, 'X'));
                    i++;
                    i1 = i;
                    i2 = i + 1;
                    res.Add((input[i1], input[i2]));
                    is_odd = !is_odd;
                }
                else res.Add((c1,c2));
            }
            if (is_odd) {
                int last_idx = n - 1;
                res.Add((input[last_idx], 'X'));
            }
            return res;
        }

        private static Dictionary<char, (int, int)> getLetterCoords(char[,] matrix) {
            Dictionary<char, (int, int)> res = new Dictionary<char, (int, int)>();
            for (int i = 0; i < matrix.GetLength(0); i++) {
                for (int j = 0; j < matrix.GetLength(1); j++) {
                    char c = matrix[i, j];
                    res[c] = (i,j);
                }
            }
            return res;
        }

        private static string encryptPair(char let1, char let2, Dictionary<char, (int, int)> letCoords, char[,] matrix) {
            (int y1,int x1) = letCoords[let1];
            (int y2, int x2) = letCoords[let2];
            char out1, out2;
            if (y1 == y2)
            {
                out1 = matrix[y1, (x1 + 1) % 5];
                out2 = matrix[y2, (x2 + 1) % 5];

            }
            else if (x1 == x2)
            {
                out1 = matrix[(y1 + 1) % 5, x1];
                out2 = matrix[(y2 + 1) % 5, x2];
            }
            else
            {
                out1 = matrix[y1, x2];
                out2 = matrix[y2, x1];
            }

            return string.Concat(out1, out2);
            
        }

        private static string decryptPair(char let1, char let2, Dictionary<char, (int, int)> letCoords, char[,] matrix)
        {
            (int y1,int x1) = letCoords[let1];
            (int y2,int x2) = letCoords[let2];
            char out1, out2;
            if (y1 == y2)
            {
                out1 = matrix[y1, (x1 -1+25) % 5];
                out2 = matrix[y2, (x2 -1+25) % 5];

            }
            else if (x1 == x2)
            {
                out1 = matrix[(y1 -1+25) % 5, x1];
                out2 = matrix[(y2 -1+25) % 5, x2];
            }
            else
            {
                out1 = matrix[y1, x2];
                out2 = matrix[y2, x1];
            }

            return string.Concat(out1, out2);

        }

        internal static string Decrypt() {
            if (string.IsNullOrEmpty(Input) || string.IsNullOrEmpty(Input)) return string.Empty;
            string input = sanitizeInput(Input);
            StringBuilder plain = new StringBuilder();
            List<(char, char)> letterPairs = getLetterPairs(input,false);
            Dictionary<char, (int, int)> letterCoords = getLetterCoords(matrix);
            foreach ((char, char) pair in letterPairs)
            {
                plain.Append(decryptPair(pair.Item1, pair.Item2, letterCoords, matrix));
            }
            return plain.ToString();
        }



    };



}


