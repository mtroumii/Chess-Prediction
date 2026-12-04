using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    // NuGet requis : dotnet add package ChessDotNet
    // Requis aussi : stockfish.exe (stockfishchess.org)

    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using ChessDotNet;

    public class ChessEngine : IDisposable
    {
        private readonly Process _stockfish;
        private ChessGame _game = new ChessGame();
        public int Depth { get; set; } = 15;

        public ChessEngine(string stockfishPath, int depth = 15)
        {
            Depth = depth;
            _stockfish = Process.Start(new ProcessStartInfo
            {
                FileName = stockfishPath,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }) ?? throw new InvalidOperationException("Impossible de lancer Stockfish.");

            Send("uci");
            WaitFor("uciok");
            Send("isready");
            WaitFor("readyok");
        }

        // ------------------------------------------------------------------
        // API publique
        // ------------------------------------------------------------------

        /// <summary>Remet la partie à zéro.</summary>
        public void NewGame()
        {
            _game = new ChessGame();
            Send("ucinewgame");
            Send("isready");
            WaitFor("readyok");
        }

        /// <summary>FEN de la position actuelle.</summary>
        public string Fen => _game.GetFen();

        /// <summary>Joue un coup SAN (ex : "Nf3", "O-O", "exd5", "e8=Q+").</summary>
        public void Play(string san)
        {
            string wanted = Normalize(san);
            Player side = _game.WhoseTurn;

            foreach (Move move in _game.GetValidMoves(side))
            {
                if (Normalize(ToSan(move)) == wanted)
                {
                    _game.MakeMove(move, true);
                    return;
                }
            }
            throw new ArgumentException($"Coup SAN illégal ou non reconnu : '{san}' (FEN : {Fen})");
        }

        /// <summary>Chance de gagner des Blancs (0..100) dans la position actuelle.</summary>
        public double EvaluateWhiteWinChance()
        {
            if (_game.IsCheckmated(_game.WhoseTurn))
                return _game.WhoseTurn == Player.White ? 0 : 100;
            if (_game.IsStalemated(_game.WhoseTurn) || _game.IsDraw())
                return 50;

            Send("position fen " + Fen);
            Send("go depth " + Depth);

            int? cp = null, mate = null;
            string line;
            while ((line = _stockfish.StandardOutput.ReadLine()) != null)
            {
                if (line.StartsWith("info") && line.Contains(" score "))
                {
                    string[] p = line.Split(' ');
                    int i = Array.IndexOf(p, "score");
                    int value = int.Parse(p[i + 2], CultureInfo.InvariantCulture);
                    if (p[i + 1] == "cp") { cp = value; mate = null; }
                    else if (p[i + 1] == "mate") { mate = value; cp = null; }
                }
                if (line.StartsWith("bestmove")) break;
            }

            // Le score de Stockfish est du point de vue du camp qui doit jouer.
            double sideToMove;
            if (mate.HasValue) sideToMove = mate.Value > 0 ? 100 : 0;
            else sideToMove = CpToWinChance(cp ?? 0);

            return _game.WhoseTurn == Player.White ? sideToMove : 100 - sideToMove;
        }

        /// <summary>Joue un coup SAN puis retourne la chance de gagner des Blancs.</summary>
        public double PlayAndEvaluate(string san)
        {
            Play(san);
            return EvaluateWhiteWinChance();
        }

        /// <summary>
        /// Évalue toute une partie SAN ("Nf3 d5 g3 Nd7 ..." ou "1. Nf3 d5 2. g3 ...").
        /// Retourne une valeur par coup : chance de gagner des Blancs après ce coup.
        /// </summary>
        public List<double> EvaluateGame(string sanMoves)
        {
            NewGame();
            var result = new List<double>();
            foreach (string san in SplitMoves(sanMoves))
                result.Add(PlayAndEvaluate(san));
            return result;
        }

        /// <summary>Formule de Lichess : centipions -> % de victoire (0..100).</summary>
        public static double CpToWinChance(int centipawns)
        {
            return 50 + 50 * (2 / (1 + Math.Exp(-0.00368208 * centipawns)) - 1);
        }

        public void Dispose()
        {
            try
            {
                if (!_stockfish.HasExited)
                {
                    Send("quit");
                    if (!_stockfish.WaitForExit(1000)) _stockfish.Kill();
                }
            }
            catch { /* ignoré */ }
            _stockfish.Dispose();
        }

        // ------------------------------------------------------------------
        // Génération du SAN d'un coup légal (pour comparer avec la chaîne reçue)
        // ------------------------------------------------------------------

        private string ToSan(Move move)
        {
            Piece piece = _game.GetPieceAt(move.OriginalPosition);
            char type = char.ToUpperInvariant(piece.GetFenCharacter());
            string dest = Square(move.NewPosition);

            // Roque
            if (type == 'K' && Math.Abs(move.NewPosition.File - move.OriginalPosition.File) == 2)
                return move.NewPosition.File > move.OriginalPosition.File ? "O-O" : "O-O-O";

            bool isCapture = _game.GetPieceAt(move.NewPosition) != null
                             || (type == 'P' && move.NewPosition.File != move.OriginalPosition.File); // prise en passant

            var sb = new StringBuilder();

            if (type == 'P')
            {
                if (isCapture) sb.Append(FileChar(move.OriginalPosition)).Append('x');
                sb.Append(dest);
                if (move.Promotion.HasValue)
                    sb.Append('=').Append(char.ToUpperInvariant(move.Promotion.Value));
            }
            else
            {
                sb.Append(type);

                // Désambiguïsation : autres pièces du même type pouvant aller sur la même case
                var others = _game.GetValidMoves(move.Player)
                    .Where(m => m.NewPosition.Equals(move.NewPosition)
                                && !m.OriginalPosition.Equals(move.OriginalPosition)
                                && char.ToUpperInvariant(_game.GetPieceAt(m.OriginalPosition).GetFenCharacter()) == type)
                    .ToList();

                if (others.Count > 0)
                {
                    bool fileUnique = others.All(m => m.OriginalPosition.File != move.OriginalPosition.File);
                    bool rankUnique = others.All(m => m.OriginalPosition.Rank != move.OriginalPosition.Rank);
                    if (fileUnique) sb.Append(FileChar(move.OriginalPosition));
                    else if (rankUnique) sb.Append(move.OriginalPosition.Rank);
                    else sb.Append(Square(move.OriginalPosition));
                }

                if (isCapture) sb.Append('x');
                sb.Append(dest);
            }

            return sb.ToString();
        }

        private static char FileChar(Position p) => (char)('a' + (int)p.File);
        private static string Square(Position p) => $"{FileChar(p)}{p.Rank}";

        // Enlève +, #, !, ? et normalise le roque écrit avec des zéros.
        private static string Normalize(string san)
        {
            return san.Trim()
                      .Replace("0-0-0", "O-O-O")
                      .Replace("0-0", "O-O")
                      .TrimEnd('+', '#', '!', '?');
        }

        // Découpe "1. e4 e5 2. Nf3" ou "e4 e5 Nf3" en liste de coups.
        private static IEnumerable<string> SplitMoves(string text)
        {
            foreach (string token in text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string t = token;
                int dot = t.LastIndexOf('.');
                if (dot >= 0) t = t.Substring(dot + 1);          // "1.e4" -> "e4", "1." -> ""
                if (t.Length == 0) continue;
                if (t == "1-0" || t == "0-1" || t == "1/2-1/2" || t == "*") continue;
                yield return t;
            }
        }

        // ------------------------------------------------------------------
        // Communication UCI
        // ------------------------------------------------------------------

        private void Send(string command)
        {
            _stockfish.StandardInput.WriteLine(command);
            _stockfish.StandardInput.Flush();
        }

        private void WaitFor(string token)
        {
            string line;
            while ((line = _stockfish.StandardOutput.ReadLine()) != null)
                if (line.StartsWith(token)) return;
        }
    }

    /* ----------------------------- Exemple -----------------------------

    using (var engine = new ChessEngine(@"C:\stockfish\stockfish.exe", depth: 15))
    {
        string pgn = "Nf3 d5 g3 Nd7 d4 Ngf6 c4 e6 Bg2 Be7 O-O O-O";

        // Toute la partie d'un coup :
        List<double> chances = engine.EvaluateGame(pgn);

        // Ou coup par coup (à brancher dans votre boucle) :
        engine.NewGame();
        double chanceBlancs = engine.PlayAndEvaluate("Nf3");
        double chanceNoirs  = 100 - chanceBlancs;
    }
    ------------------------------------------------------------------- */
}
