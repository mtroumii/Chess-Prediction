using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using YourProject.Models;

namespace ConsoleApp13
{
    public static class PgnParser
    {
        // Un bloc = lignes de tags, puis les coups, jusqu'au prochain [Event ou la fin du fichier
        static readonly Regex GameRx = new(
            @"(?<tags>(?:^\[[^\r\n]*\][ \t]*\r?\n)+)\s*(?<moves>.*?)(?=^\[Event |\z)",
            RegexOptions.Multiline | RegexOptions.Singleline);

        static readonly Regex TagRx = new(@"^\[(\w+)\s+""(.*)""\]", RegexOptions.Multiline);

        // "12. Nf3 {[%clk 0:02:30]}  Qd5 {[%clk 0:01:39]}"  (le coup noir est optionnel)
        static readonly Regex MoveRx = new(
            @"(\d+)\.\s+(\S+)\s+\{\[%clk (\d+:\d+:\d+)\]\}(?:\s+(\S+)\s+\{\[%clk (\d+:\d+:\d+)\]\})?");

        public static IEnumerable<PgnGame> ReadFile(string path)
        {
            var text = File.ReadAllText(path);
            foreach (Match m in GameRx.Matches(text))
            {
                var tags = TagRx.Matches(m.Groups["tags"].Value)
                                .ToDictionary(t => t.Groups[1].Value, t => t.Groups[2].Value);

                // TimeControl "180" ou "180+2" (base + incrément)
                string[] tc = new string[tags.Count];
                try
                {
                    tc =   tags["TimeControl"].Split('+');
                }
                   catch
                {

                }
                int baseSec = -1;
                try
                {
                    baseSec = int.Parse(tc[0]);
                }
               catch

                {
                    
                }
                int inc = -1;
                try
                {
                    inc = tc.Length > 1 ? int.Parse(tc[1]) : 0;
                }
                catch
                {
                    
                }

                var clocks = new[] { TimeSpan.FromSeconds(baseSec), TimeSpan.FromSeconds(baseSec) }; // [blanc, noir]
                var moves = new List<MoveInfo>();

                foreach (Match mv in MoveRx.Matches(m.Groups["moves"].Value))
                {
                    int number = int.Parse(mv.Groups[1].Value);
                    AddMove(number, true, mv.Groups[2].Value, mv.Groups[3].Value);
                    if (mv.Groups[4].Success)
                        AddMove(number, false, mv.Groups[4].Value, mv.Groups[5].Value);
                }

                void AddMove(int n, bool white, string san, string clk)
                {
                    int i = white ? 0 : 1;
                    var now = TimeSpan.Parse(clk, CultureInfo.InvariantCulture);
                    var spent = clocks[i] - now + TimeSpan.FromSeconds(inc);
                    clocks[i] = now;
                    moves.Add(new MoveInfo(n, white, san, now, spent));
                }

                yield return new PgnGame { Tags = tags, Moves = moves };
            }
        }
    }
}
