namespace Mangala.Core
{
    // Verwaltet das Speichern und Laden von Spielergebnissen.
    // Die Ergebnisse werden in einer Textdatei gespeichert.
    public class ScoreManager
    {
        private string filePath;

        // Konstruktor: Legt den Pfad der Datei fest
        public ScoreManager(string filePath)
        {
            this.filePath = filePath;
        }

        // Speichert ein Spielergebnis am Ende der Datei
        public void SaveResult(string player1Name, string player2Name,
                               int score1, int score2)
        {
            string winner;
            if (score1 > score2)
            {
                winner = player1Name;
            }
            else if (score2 > score1)
            {
                winner = player2Name;
            }
            else
            {
                winner = "Unentschieden";
            }

            // Eine Zeile mit Datum, Spielern, Punkten und Gewinner
            string line = $"{DateTime.Now:dd.MM.yyyy HH:mm} | " +
                           $"{player1Name} ({score1}) vs " +
                           $"{player2Name} ({score2}) | " +
                           $"Gewinner: {winner}";

            // An die Datei anhängen (erstellt sie, falls nicht vorhanden)
            File.AppendAllText(filePath, line + Environment.NewLine);
        }

        // Liest alle bisherigen Ergebnisse und gibt sie als Liste zurück
        public List<string> LoadResults()
        {
            if (!File.Exists(filePath))
            {
                return new List<string>();
            }

            return new List<string>(File.ReadAllLines(filePath));
        }
    }
}