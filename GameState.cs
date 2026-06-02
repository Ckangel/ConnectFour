using System.Linq;

namespace ConnectFour;

public class GameState
{
    static GameState()
    {
        CalculateWinningPlaces();
    }

    public enum WinState
    {
        No_Winner = 0,
        Player1_Wins = 1,
        Player2_Wins = 2,
        Tie = 3
    }

    public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;
    public int CurrentTurn => TheBoard.Count(x => x != 0);

    public static readonly List<int[]> WinningPlaces = new();

    public int[]? WinningLine { get; private set; }
    public int WinningPlayer { get; private set; }

    public List<int> TheBoard { get; private set; } = new(new int[42]);

    public void ResetBoard()
    {
        TheBoard = new(new int[42]);
        WinningLine = null;
        WinningPlayer = 0;
    }

    // ✅ PLAY MOVE (UNCHANGED)
    public (int index, int row, int player) PlayPiece(int column)
    {
        if (CheckForWin() != WinState.No_Winner)
            throw new ArgumentException("Game is over");

        if (TheBoard[column] != 0)
            throw new ArgumentException("Column is full");

        int player = PlayerTurn;
        int landing = column;

        for (int i = column; i < 42; i += 7)
        {
            if (i + 7 >= 42 || TheBoard[i + 7] != 0)
            {
                landing = i;
                break;
            }
        }

        TheBoard[landing] = player;

        return (landing, landing / 7, player);
    }

    // ✅ FIXED — SAFE AI SIMULATION (NO SIDE EFFECTS)
    public bool WouldWin(int column, int player)
    {
        if (TheBoard[column] != 0)
            return false;

        int landing = column;

        for (int i = column; i < 42; i += 7)
        {
            if (i + 7 >= 42 || TheBoard[i + 7] != 0)
            {
                landing = i;
                break;
            }
        }

        // simulate move
        TheBoard[landing] = player;

        bool win = false;

        foreach (var s in WinningPlaces)
        {
            if (TheBoard[s[0]] == player &&
                TheBoard[s[1]] == player &&
                TheBoard[s[2]] == player &&
                TheBoard[s[3]] == player)
            {
                win = true;
                break;
            }
        }

        // restore board (IMPORTANT)
        TheBoard[landing] = 0;

        return win;
    }

    // ✅ OFFICIAL WIN CHECK (STATEFUL — USED ONLY IN REAL GAME)
    public WinState CheckForWin()
    {
        WinningLine = null;
        WinningPlayer = 0;

        if (CurrentTurn < 7)
            return WinState.No_Winner;

        foreach (var s in WinningPlaces)
        {
            if (TheBoard[s[0]] == 0)
                continue;

            if (TheBoard[s[0]] == TheBoard[s[1]] &&
                TheBoard[s[1]] == TheBoard[s[2]] &&
                TheBoard[s[2]] == TheBoard[s[3]])
            {
                WinningLine = s;
                WinningPlayer = TheBoard[s[0]];
                return (WinState)WinningPlayer;
            }
        }

        if (CurrentTurn == 42)
            return WinState.Tie;

        return WinState.No_Winner;
    }

    // ✅ WINNING POSITIONS (UNCHANGED — VERIFIED CORRECT)
    static void CalculateWinningPlaces()
    {
        // ✅ Helper: maps visual row to internal index
        int Index(int row, int col)
        {
            int internalRow = 5 - row; // 🔥 key fix
            return internalRow * 7 + col;
        }

        // Horizontal
        for (int row = 0; row < 6; row++)
            for (int col = 0; col < 4; col++)
                WinningPlaces.Add(new[]
                {
                Index(row, col),
                Index(row, col + 1),
                Index(row, col + 2),
                Index(row, col + 3)
            });

        // Vertical
        for (int col = 0; col < 7; col++)
            for (int row = 0; row < 3; row++)
                WinningPlaces.Add(new[]
                {
                Index(row, col),
                Index(row + 1, col),
                Index(row + 2, col),
                Index(row + 3, col)
            });

        // Diagonal ↘
        for (int row = 0; row < 3; row++)
            for (int col = 0; col < 4; col++)
                WinningPlaces.Add(new[]
                {
                Index(row, col),
                Index(row + 1, col + 1),
                Index(row + 2, col + 2),
                Index(row + 3, col + 3)
            });

        // Diagonal ↗
        for (int row = 3; row < 6; row++)
            for (int col = 0; col < 4; col++)
                WinningPlaces.Add(new[]
                {
                Index(row, col),
                Index(row - 1, col + 1),
                Index(row - 2, col + 2),
                Index(row - 3, col + 3)
            });
    }
}