namespace Mangala.Core
{
    // Die Klasse Board verwaltet die gesamte Spiellogik von Mangala:
    // Erstellung des Spielfelds, Verteilen und Fangen der Steine,
    // sowie die Prüfung auf Spielende. Sie enthält KEINE Anzeige-Logik,
    // damit sie von verschiedenen Oberflächen (Konsole, WinForms) genutzt werden kann.
    public class Board
    {
        // Das Spielbrett mit 14 Feldern
        // Index 0-5  = Gruben von Spieler 1
        // Index 6    = Speicher von Spieler 1
        // Index 7-12 = Gruben von Spieler 2
        // Index 13   = Speicher von Spieler 2
        private int[] fields = new int[14];

        // Konstruktor: wird beim Erstellen eines Board-Objekts aufgerufen
        public Board()
        {
            for (int i = 0; i < fields.Length; i++)
            {
                if (i == 6 || i == 13)
                {
                    fields[i] = 0;   // Speicher starten leer
                }
                else
                {
                    fields[i] = 4;   // Jede Grube startet mit 4 Steinen
                }
            }
        }

        // Gibt die Anzahl der Steine in einem Feld zurück.
        public int GetStones(int index)
        {
            return fields[index];
        }

        // Verteilt die Steine aus einer Grube ("säen").
        // startIndex = Grube, aus der gesät wird
        // player     = aktueller Spieler (1 oder 2)
        // Rückgabe   = Index des Feldes, in dem der letzte Stein landet
        public int Sow(int startIndex, int player)
        {
            int stones = fields[startIndex];
            fields[startIndex] = 0;

            int index = startIndex;

            while (stones > 0)
            {
                index = (index + 1) % 14;

                if (player == 1 && index == 13)
                {
                    continue;
                }
                if (player == 2 && index == 6)
                {
                    continue;
                }

                fields[index]++;
                stones--;
            }

            return index;
        }

        // Prüft nach einem Zug, ob Steine gefangen werden ("schlagen").
        // Gibt die Anzahl der gefangenen Steine zurück.
        public int Capture(int lastIndex, int player)
        {
            int ownStore;
            int ownPitStart, ownPitEnd;
            int enemyPitStart, enemyPitEnd;

            if (player == 1)
            {
                ownStore = 6;
                ownPitStart = 0; ownPitEnd = 5;
                enemyPitStart = 7; enemyPitEnd = 12;
            }
            else
            {
                ownStore = 13;
                ownPitStart = 7; ownPitEnd = 12;
                enemyPitStart = 0; enemyPitEnd = 5;
            }

            int captured = 0;

            // Regel 1: Letzter Stein in einer GEGNERISCHEN Grube und Anzahl ist GERADE
            if (lastIndex >= enemyPitStart && lastIndex <= enemyPitEnd
                && fields[lastIndex] % 2 == 0)
            {
                captured = fields[lastIndex];
                fields[lastIndex] = 0;
                fields[ownStore] += captured;
            }
            // Regel 2: Letzter Stein in einer EIGENEN, vorher leeren Grube
            else if (lastIndex >= ownPitStart && lastIndex <= ownPitEnd
                     && fields[lastIndex] == 1)
            {
                int opposite = 12 - lastIndex;
                int total = fields[lastIndex] + fields[opposite];

                if (fields[opposite] > 0)
                {
                    captured = total;
                    fields[lastIndex] = 0;
                    fields[opposite] = 0;
                    fields[ownStore] += captured;
                }
            }

            return captured;
        }

        // Prüft, ob der letzte Stein im eigenen Speicher gelandet ist.
        public bool LandedInOwnStore(int lastIndex, int player)
        {
            if (player == 1 && lastIndex == 6)
            {
                return true;
            }
            if (player == 2 && lastIndex == 13)
            {
                return true;
            }
            return false;
        }

        // Prüft, ob das Spiel zu Ende ist (alle Gruben einer Seite leer).
        public bool IsGameOver()
        {
            bool player1Empty = true;
            for (int i = 0; i <= 5; i++)
            {
                if (fields[i] > 0)
                {
                    player1Empty = false;
                }
            }

            bool player2Empty = true;
            for (int i = 7; i <= 12; i++)
            {
                if (fields[i] > 0)
                {
                    player2Empty = false;
                }
            }

            return player1Empty || player2Empty;
        }

        // Sammelt am Spielende die restlichen Steine in den jeweiligen Speicher.
        public void CollectRemaining()
        {
            for (int i = 0; i <= 5; i++)
            {
                fields[6] += fields[i];
                fields[i] = 0;
            }

            for (int i = 7; i <= 12; i++)
            {
                fields[13] += fields[i];
                fields[i] = 0;
            }
        }

        // Gibt den Punktestand (Speicherinhalt) eines Spielers zurück.
        public int GetStore(int player)
        {
            if (player == 1)
            {
                return fields[6];
            }
            else
            {
                return fields[13];
            }
        }

        // === Animations-Hilfsmethoden ===
        // Diese Methoden ermöglichen es der Oberfläche,
        // das Säen Schritt für Schritt zu animieren.

        // Nimmt alle Steine aus einer Grube und gibt die Anzahl zurück.
        public int PickUpStones(int index)
        {
            int stones = fields[index];
            fields[index] = 0;
            return stones;
        }

        // Legt einen einzelnen Stein in ein Feld.
        public void PlaceStone(int index)
        {
            fields[index]++;
        }

        // Berechnet den nächsten Index beim Verteilen,
        // wobei der gegnerische Speicher übersprungen wird.
        public int GetNextIndex(int currentIndex, int player)
        {
            int next = (currentIndex + 1) % 14;

            // Gegnerischen Speicher überspringen
            if (player == 1 && next == 13)
            {
                next = 0;
            }
            if (player == 2 && next == 6)
            {
                next = 7;
            }

            return next;
        }

    }
}