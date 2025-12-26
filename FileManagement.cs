using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Playfair_SHARP
{
    internal class FileManagement
    {
        internal static bool outputIsSet = false;
        public static async Task<string> readFileAsync(string path) {
            return await File.ReadAllTextAsync(path);
        }

        public static void createFile(string path) {
            if (!File.Exists(path))
                File.Create(path).Close();
            return;
        }

        public static async Task writeFileAsync(string path, string content)
        {
            await File.WriteAllTextAsync(path, content);
        }
    }


}
