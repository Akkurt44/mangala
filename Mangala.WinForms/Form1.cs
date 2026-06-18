using Mangala.Core;

namespace Mangala.WinForms
{
    public partial class Form1 : Form
    {
        private Board board;
        private int currentPlayer;
        private bool isAnimating;          // Verhindert Klicks während der Animation

        private Button[] pitButtons;
        private Label storeLabel1;
        private Label storeLabel2;
        private Label infoLabel;
        private ScoreManager scoreManager;

        // Animationsgeschwindigkeit in Millisekunden
        private const int ANIMATION_DELAY = 300;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Mangala";
            this.Size = new Size(800, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            board = new Board();
            currentPlayer = 1;
            isAnimating = false;
            scoreManager = new ScoreManager("mangala_scores.txt");

            CreateUI();
            UpdateDisplay();
        }

        private void CreateUI()
        {
            // --- Infolabel oben ---
            infoLabel = new Label
            {
                Text = "Spieler 1 ist am Zug",
                Font = new Font("Arial", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(100, 15),
                Size = new Size(580, 35),
                ForeColor = Color.DarkBlue
            };
            this.Controls.Add(infoLabel);

            // --- Speicher Spieler 2 (links) ---
            storeLabel2 = new Label
            {
                Text = "0",
                Font = new Font("Arial", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 100),
                Size = new Size(70, 160),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightCoral
            };
            this.Controls.Add(storeLabel2);

            // --- Speicher Spieler 1 (rechts) ---
            storeLabel1 = new Label
            {
                Text = "0",
                Font = new Font("Arial", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(690, 100),
                Size = new Size(70, 160),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightBlue
            };
            this.Controls.Add(storeLabel1);

            // --- 12 Gruben-Buttons ---
            pitButtons = new Button[14];

            for (int i = 0; i <= 5; i++)
            {
                pitButtons[i] = new Button
                {
                    Text = "4",
                    Font = new Font("Arial", 16, FontStyle.Bold),
                    Size = new Size(85, 70),
                    Location = new Point(110 + i * 95, 195),
                    Tag = i,
                    BackColor = Color.LightBlue,
                    FlatStyle = FlatStyle.Flat
                };
                pitButtons[i].Click += PitButton_Click;
                this.Controls.Add(pitButtons[i]);
            }

            for (int i = 7; i <= 12; i++)
            {
                int col = 12 - i;
                pitButtons[i] = new Button
                {
                    Text = "4",
                    Font = new Font("Arial", 16, FontStyle.Bold),
                    Size = new Size(85, 70),
                    Location = new Point(110 + col * 95, 95),
                    Tag = i,
                    BackColor = Color.LightCoral,
                    FlatStyle = FlatStyle.Flat
                };
                pitButtons[i].Click += PitButton_Click;
                this.Controls.Add(pitButtons[i]);
            }

            // --- Beschriftung ---
            for (int nr = 1; nr <= 6; nr++)
            {
                Label lbl1 = new Label
                {
                    Text = nr.ToString(),
                    Font = new Font("Arial", 9),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(85, 20),
                    Location = new Point(110 + (nr - 1) * 95, 268)
                };
                this.Controls.Add(lbl1);

                Label lbl2 = new Label
                {
                    Text = (7 - nr).ToString(),
                    Font = new Font("Arial", 9),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Size = new Size(85, 20),
                    Location = new Point(110 + (nr - 1) * 95, 72)
                };
                this.Controls.Add(lbl2);
            }

            Label lblS1 = new Label
            {
                Text = "Spieler 1",
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(70, 20),
                Location = new Point(690, 265),
                ForeColor = Color.Blue
            };
            this.Controls.Add(lblS1);

            Label lblS2 = new Label
            {
                Text = "Spieler 2",
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(70, 20),
                Location = new Point(20, 265),
                ForeColor = Color.Red
            };
            this.Controls.Add(lblS2);
        }

        // Wird aufgerufen, wenn ein Gruben-Button geklickt wird.
        // Async, damit die Animation schrittweise ablaufen kann.
        private async void PitButton_Click(object sender, EventArgs e)
        {
            // Während einer Animation keine weiteren Klicks erlauben
            if (isAnimating) return;

            Button clicked = (Button)sender;
            int index = (int)clicked.Tag;

            // Prüfen: eigene Grube?
            if (currentPlayer == 1 && (index < 0 || index > 5))
            {
                infoLabel.Text = "Spieler 1: Bitte eine eigene Grube waehlen!";
                return;
            }
            if (currentPlayer == 2 && (index < 7 || index > 12))
            {
                infoLabel.Text = "Spieler 2: Bitte eine eigene Grube waehlen!";
                return;
            }

            // Prüfen: leer?
            if (board.GetStones(index) == 0)
            {
                infoLabel.Text = "Diese Grube ist leer!";
                return;
            }

            isAnimating = true;

            // === ANIMIERTES SÄEN ===
            int lastIndex = await AnimateSow(index, currentPlayer);

            // Fangen prüfen (mit Animation)
            int captured = board.Capture(lastIndex, currentPlayer);
            if (captured > 0)
            {
                await AnimateCapture(lastIndex, currentPlayer, captured);
            }

            // Spielende prüfen
            if (board.IsGameOver())
            {
                board.CollectRemaining();
                UpdateDisplay();
                ShowWinner();
                isAnimating = false;
                return;
            }

            // Nochmal ziehen oder Spielerwechsel
            if (board.LandedInOwnStore(lastIndex, currentPlayer))
            {
                infoLabel.Text = $"Spieler {currentPlayer} ist nochmal dran!";
            }
            else
            {
                currentPlayer = (currentPlayer == 1) ? 2 : 1;
                infoLabel.Text = $"Spieler {currentPlayer} ist am Zug";
            }

            UpdateDisplay();
            isAnimating = false;
        }

        // Animiert das Verteilen der Steine Schritt für Schritt
        private async Task<int> AnimateSow(int startIndex, int player)
        {
            // Steine aufnehmen
            int stones = board.PickUpStones(startIndex);
            UpdateDisplay();

            // Die aufgenommene Grube hervorheben (leer, gelb)
            HighlightField(startIndex, Color.Yellow);
            infoLabel.Text = $"{stones} Steine aufgenommen...";
            await Task.Delay(ANIMATION_DELAY);
            ResetHighlight(startIndex);

            // Steine einzeln verteilen
            int current = startIndex;
            for (int s = 0; s < stones; s++)
            {
                current = board.GetNextIndex(current, player);

                // Stein ablegen
                board.PlaceStone(current);

                // Anzeige aktualisieren
                UpdateDisplay();

                // Das Feld kurz hervorheben (grün aufleuchten)
                HighlightField(current, Color.LightGreen);
                infoLabel.Text = $"Stein {s + 1} von {stones} verteilt...";

                await Task.Delay(ANIMATION_DELAY);

                // Hervorhebung zurücksetzen
                ResetHighlight(current);
            }

            return current;
        }

        // Animiert das Fangen von Steinen (kurzes Aufleuchten)
        private async Task AnimateCapture(int capturedIndex, int player, int captured)
        {
            // Das gefangene Feld rot aufleuchten lassen
            HighlightField(capturedIndex, Color.Gold);
            infoLabel.Text = $"Spieler {player} faengt {captured} Steine!";
            await Task.Delay(600);

            UpdateDisplay();

            // Speicher aufleuchten lassen
            if (player == 1)
            {
                storeLabel1.BackColor = Color.Gold;
            }
            else
            {
                storeLabel2.BackColor = Color.Gold;
            }
            await Task.Delay(400);

            // Farben zurücksetzen
            storeLabel1.BackColor = Color.LightBlue;
            storeLabel2.BackColor = Color.LightCoral;
        }

        // Hebt ein Feld farblich hervor
        private void HighlightField(int index, Color color)
        {
            if (index == 6)
            {
                storeLabel1.BackColor = color;
            }
            else if (index == 13)
            {
                storeLabel2.BackColor = color;
            }
            else if (pitButtons[index] != null)
            {
                pitButtons[index].BackColor = color;
            }
        }

        // Setzt die Farbe eines Feldes auf den Originalwert zurück
        private void ResetHighlight(int index)
        {
            if (index == 6)
            {
                storeLabel1.BackColor = Color.LightBlue;
            }
            else if (index == 13)
            {
                storeLabel2.BackColor = Color.LightCoral;
            }
            else if (index >= 0 && index <= 5 && pitButtons[index] != null)
            {
                pitButtons[index].BackColor = Color.LightBlue;
            }
            else if (index >= 7 && index <= 12 && pitButtons[index] != null)
            {
                pitButtons[index].BackColor = Color.LightCoral;
            }
        }

        private void UpdateDisplay()
        {
            for (int i = 0; i <= 5; i++)
            {
                pitButtons[i].Text = board.GetStones(i).ToString();
            }
            for (int i = 7; i <= 12; i++)
            {
                pitButtons[i].Text = board.GetStones(i).ToString();
            }

            storeLabel1.Text = board.GetStore(1).ToString();
            storeLabel2.Text = board.GetStore(2).ToString();
        }

        private void ShowWinner()
        {
            int s1 = board.GetStore(1);
            int s2 = board.GetStore(2);
            string message;

            if (s1 > s2)
                message = $"Spieler 1 gewinnt!\n\n{s1} gegen {s2} Steine.";
            else if (s2 > s1)
                message = $"Spieler 2 gewinnt!\n\n{s2} gegen {s1} Steine.";
            else
                message = $"Unentschieden!\n\nBeide haben {s1} Steine.";

            infoLabel.Text = "Spiel beendet!";
            scoreManager.SaveResult("Spieler 1", "Spieler 2", s1, s2);

            DialogResult result = MessageBox.Show(
                message + "\n\nNeues Spiel starten?",
                "Spiel beendet",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information
            );

            if (result == DialogResult.Yes)
            {
                board = new Board();
                currentPlayer = 1;
                infoLabel.Text = "Spieler 1 ist am Zug";
                UpdateDisplay();
            }
            else
            {
                this.Close();
            }
        }
    }
}