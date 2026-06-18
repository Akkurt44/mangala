using Mangala.Core;

namespace Mangala.Tests
{
    [TestClass]
    public class BoardTests
    {
        // Test 1: Spielbrett wird korrekt initialisiert
        [TestMethod]
        public void Board_Init_AllPitsHave4Stones()
        {
            Board board = new Board();

            // Alle Gruben (nicht Speicher) müssen 4 Steine haben
            for (int i = 0; i <= 5; i++)
            {
                Assert.AreEqual(4, board.GetStones(i),
                    $"Grube {i} sollte 4 Steine haben");
            }
            for (int i = 7; i <= 12; i++)
            {
                Assert.AreEqual(4, board.GetStones(i),
                    $"Grube {i} sollte 4 Steine haben");
            }
        }

        // Test 2: Speicher starten leer
        [TestMethod]
        public void Board_Init_StoresAreEmpty()
        {
            Board board = new Board();

            Assert.AreEqual(0, board.GetStones(6), "Speicher 1 sollte leer sein");
            Assert.AreEqual(0, board.GetStones(13), "Speicher 2 sollte leer sein");
        }

        // Test 3: Sow verteilt Steine korrekt
        [TestMethod]
        public void Sow_FromPit2_DistributesCorrectly()
        {
            Board board = new Board();

            // Spieler 1 wählt Grube 3 (Index 2, hat 4 Steine)
            int lastIndex = board.Sow(2, 1);

            // Index 2 sollte leer sein
            Assert.AreEqual(0, board.GetStones(2), "Gewählte Grube sollte leer sein");

            // Index 3, 4, 5 sollten je 5 Steine haben (4 + 1)
            Assert.AreEqual(5, board.GetStones(3));
            Assert.AreEqual(5, board.GetStones(4));
            Assert.AreEqual(5, board.GetStones(5));

            // Index 6 (Speicher Spieler 1) sollte 1 haben
            Assert.AreEqual(1, board.GetStones(6));

            // Letzter Stein landete in Index 6
            Assert.AreEqual(6, lastIndex);
        }

        // Test 4: Gegnerischer Speicher wird übersprungen
        [TestMethod]
        public void Sow_Player1_SkipsEnemyStore()
        {
            Board board = new Board();

            // Spieler 1 wählt Grube 6 (Index 5, hat 4 Steine)
            // Steine gehen auf: Index 6(eigener Speicher), 7, 8, 9
            int lastIndex = board.Sow(5, 1);

            Assert.AreEqual(1, board.GetStones(6), "Eigener Speicher bekommt 1 Stein");
            Assert.AreEqual(5, board.GetStones(7));
            Assert.AreEqual(5, board.GetStones(8));
            Assert.AreEqual(lastIndex, 9);
        }

        // Test 5: Letzter Stein im eigenen Speicher erkennen
        [TestMethod]
        public void LandedInOwnStore_Player1_ReturnsTrue()
        {
            Board board = new Board();

            Assert.IsTrue(board.LandedInOwnStore(6, 1));
            Assert.IsFalse(board.LandedInOwnStore(6, 2));
            Assert.IsTrue(board.LandedInOwnStore(13, 2));
            Assert.IsFalse(board.LandedInOwnStore(13, 1));
        }

        // Test 6: Spielende wird erkannt wenn eine Seite leer ist
        [TestMethod]
        public void IsGameOver_NotAtStart()
        {
            Board board = new Board();

            Assert.IsFalse(board.IsGameOver(),
                "Am Anfang darf das Spiel nicht vorbei sein");
        }

        // Test 7: Gesamte Steinzahl bleibt immer 48
        [TestMethod]
        public void TotalStones_AlwaysRemain48()
        {
            Board board = new Board();

            // Ein paar Züge spielen
            board.Sow(0, 1);
            board.Sow(7, 2);
            board.Sow(3, 1);

            // Alle Steine zählen
            int total = 0;
            for (int i = 0; i < 14; i++)
            {
                total += board.GetStones(i);
            }

            Assert.AreEqual(48, total,
                "Die Gesamtzahl der Steine muss immer 48 sein");
        }

        // Test 8: ScoreManager speichert und liest Ergebnisse
        [TestMethod]
        public void ScoreManager_SaveAndLoad()
        {
            string testFile = "test_scores.txt";

            // Falls alte Testdatei existiert, löschen
            if (File.Exists(testFile))
            {
                File.Delete(testFile);
            }

            ScoreManager manager = new ScoreManager(testFile);

            // Ein Ergebnis speichern
            manager.SaveResult("Alice", "Bob", 30, 18);

            // Ergebnisse laden
            List<string> results = manager.LoadResults();

            Assert.AreEqual(1, results.Count, "Es sollte genau 1 Ergebnis geben");
            Assert.IsTrue(results[0].Contains("Alice"),
                "Das Ergebnis sollte den Spielernamen enthalten");
            Assert.IsTrue(results[0].Contains("Gewinner: Alice"),
                "Alice sollte als Gewinner stehen");

            // Testdatei aufräumen
            File.Delete(testFile);
        }
    }
}