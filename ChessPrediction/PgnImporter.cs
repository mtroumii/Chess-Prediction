using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public static  class PgnImporter
    {
        private static readonly string _GukeshFolderName = "gukeshGames";
        private static readonly string _SindarovFolderName = "sindarovGames";

        public static IEnumerable<PgnGame> _ImportGukeshGames()
        {
            List<PgnGame> games = new List<PgnGame>();

            string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            string root = Path.Combine(projectRoot, "abstractData" ,  _GukeshFolderName);
            foreach (string file in Directory.EnumerateFiles(root, "*.pgn", SearchOption.AllDirectories))
            {
                games.AddRange(PgnParser.ReadFile(file));
            }
            return games; 
        }




        public static IEnumerable<PgnGame> _ImportSindarovGames()
        {
            List<PgnGame> games = new List<PgnGame>();

            string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            string root = Path.Combine(projectRoot, "abstractData" ,  _SindarovFolderName);
            foreach (string file in Directory.EnumerateFiles(root, "*.pgn", SearchOption.AllDirectories))
            {
                games.AddRange(PgnParser.ReadFile(file));
            }
            return games;
        }


        public  static IEnumerable<PgnGame> _ImportGames()
        {
            List<PgnGame> games = new List<PgnGame>();

            games.AddRange(_ImportGukeshGames());
            games.AddRange(_ImportSindarovGames());

            return games;
        }

    }
}
