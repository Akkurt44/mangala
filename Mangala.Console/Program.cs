using Mangala.Core;


// Mangala - Konsolen-Version (Einstiegspunkt)
// Ein neues Spielbrett erstellen
Board board = new Board();

// Spieler 1 beginnt
int currentPlayer = 1;

// Haupt-Spielschleife: läuft, bis das Spiel beendet ist
while (!board.IsGameOver())
{
    DisplayBoard(board);

    // --- Eingabe des aktuellen Spielers einlesen und prüfen ---
    int chosenIndex = -1;
    bool validMove = false;

    while (!validMove)
    {
        Console.Write($"Spieler {currentPlayer}, waehle eine Grube (1-6): ");
        string input = Console.ReadLine();

        int pitNumber;
        bool isNumber = int.TryParse(input, out pitNumber);

        if (!isNumber)
        {
            Console.WriteLine("Bitte eine Zahl eingeben!");
        }
        else if (pitNumber < 1 || pitNumber > 6)
        {
            Console.WriteLine("Die Grube muss zwischen 1 und 6 liegen!");
        }
        else
        {
            if (currentPlayer == 1)
            {
                chosenIndex = pitNumber - 1;
            }
            else
            {
                chosenIndex = pitNumber + 6;
            }

            if (board.GetStones(chosenIndex) == 0)
            {
                Console.WriteLine("Diese Grube ist leer! Waehle eine andere.");
            }
            else
            {
                validMove = true;
            }
        }
    }

    // Die Steine verteilen
    int lastIndex = board.Sow(chosenIndex, currentPlayer);
    Console.WriteLine($"Letzter Stein landete in Feld {lastIndex}.");

    // Steine fangen
    int captured = board.Capture(lastIndex, currentPlayer);
    if (captured > 0)
    {
        Console.WriteLine($"Spieler {currentPlayer} hat {captured} Steine gefangen!");
    }

    // Nochmal ziehen oder Spielerwechsel
    if (board.LandedInOwnStore(lastIndex, currentPlayer))
    {
        Console.WriteLine($"Letzter Stein im eigenen Speicher - Spieler {currentPlayer} ist nochmal dran!");
    }
    else
    {
        if (currentPlayer == 1)
        {
            currentPlayer = 2;
        }
        else
        {
            currentPlayer = 1;
        }
    }
}

// --- Spielende ---
board.CollectRemaining();
DisplayBoard(board);

int storeP1 = board.GetStore(1);
int storeP2 = board.GetStore(2);

Console.WriteLine("=== SPIEL BEENDET ===");
Console.WriteLine($"Spieler 1: {storeP1} Steine");
Console.WriteLine($"Spieler 2: {storeP2} Steine");

if (storeP1 > storeP2)
{
    Console.WriteLine("Spieler 1 gewinnt!");
}
else if (storeP2 > storeP1)
{
    Console.WriteLine("Spieler 2 gewinnt!");
}
else
{
    Console.WriteLine("Unentschieden!");
}

Console.WriteLine("Druecke eine Taste zum Beenden...");
Console.ReadKey();


// Zeigt das Spielbrett in der Konsole an.
// Diese Methode gehört zur Konsolen-Oberfläche, nicht zur Spiellogik.
static void DisplayBoard(Board board)
{
    Console.WriteLine();

    Console.Write("        ");
    for (int nr = 6; nr >= 1; nr--)
    {
        Console.Write($" {nr}  ");
    }
    Console.WriteLine("      <- Spieler 2");

    Console.Write("      ");
    for (int i = 12; i >= 7; i--)
    {
        Console.Write($"[{board.GetStones(i)}] ");
    }
    Console.WriteLine();

    Console.WriteLine($"  ({board.GetStones(13)})                      ({board.GetStones(6)})");

    Console.Write("      ");
    for (int i = 0; i <= 5; i++)
    {
        Console.Write($"[{board.GetStones(i)}] ");
    }
    Console.WriteLine();

    Console.Write("        ");
    for (int nr = 1; nr <= 6; nr++)
    {
        Console.Write($" {nr}  ");
    }
    Console.WriteLine("      <- Spieler 1");
    Console.WriteLine();
}