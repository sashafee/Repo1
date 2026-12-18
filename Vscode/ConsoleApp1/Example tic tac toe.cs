using System.Drawing;
using System.Windows.Forms;

namespace TicTacToe
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new GameForm());
        }
    }

    internal sealed class GameForm : Form
    {
        private readonly char[] spaces = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        private readonly Button[] squareButtons = new Button[9];
        private readonly Label statusLabel = new();
        private int currentPlayer = 1;
        private bool gameOver;

        public GameForm()
        {
            Text = "Tic-Tac-Toe";
            ClientSize = new Size(360, 430);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            statusLabel.Text = "Player 1's turn (X)";
            statusLabel.Font = new Font(Font.FontFamily, 14, FontStyle.Bold);
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            statusLabel.SetBounds(20, 15, 320, 40);
            Controls.Add(statusLabel);

            for (int i = 0; i < squareButtons.Length; i++)
            {
                int position = i;
                var button = new Button
                {
                    Font = new Font(Font.FontFamily, 32, FontStyle.Bold),
                    BackColor = Color.White,
                    UseVisualStyleBackColor = false,
                    TabStop = true
                };
                button.SetBounds(20 + (i % 3) * 107, 70 + (i / 3) * 107, 102, 102);
                button.Click += (_, _) => PlayMove(position);
                squareButtons[i] = button;
                Controls.Add(button);
            }

            var newGameButton = new Button
            {
                Text = "New Game",
                Font = new Font(Font.FontFamily, 11, FontStyle.Bold)
            };
            newGameButton.SetBounds(100, 400, 160, 28);
            newGameButton.Click += (_, _) => ResetGame();
            Controls.Add(newGameButton);

            UpdateBoard();
        }

        private void PlayMove(int position)
        {
            if (gameOver || spaces[position] == 'X' || spaces[position] == 'O')
            {
                return;
            }

            spaces[position] = currentPlayer == 1 ? 'X' : 'O';
            UpdateBoard();

            int result = CheckWin();
            if (result == 1)
            {
                statusLabel.Text = $"Player {currentPlayer} wins!";
                gameOver = true;
                UpdateBoard();
                return;
            }

            if (result == -1)
            {
                statusLabel.Text = "It's a tie!";
                gameOver = true;
                UpdateBoard();
                return;
            }

            currentPlayer = currentPlayer == 1 ? 2 : 1;
            statusLabel.Text = currentPlayer == 1 ? "Player 1's turn (X)" : "Player 2's turn (O)";
        }

        private int CheckWin()
        {
            int[][] winningLines =
            {
                new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
                new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
                new[] { 0, 4, 8 }, new[] { 2, 4, 6 }
            };

            foreach (int[] line in winningLines)
            {
                if (spaces[line[0]] == spaces[line[1]] &&
                    spaces[line[1]] == spaces[line[2]])
                {
                    return 1;
                }
            }

            return spaces.All(space => space == 'X' || space == 'O') ? -1 : 0;
        }

        private void UpdateBoard()
        {
            for (int i = 0; i < squareButtons.Length; i++)
            {
                squareButtons[i].Text = spaces[i].ToString();
                squareButtons[i].Enabled = !gameOver && spaces[i] != 'X' && spaces[i] != 'O';
            }
        }

        private void ResetGame()
        {
            for (int i = 0; i < spaces.Length; i++)
            {
                spaces[i] = (char)('1' + i);
            }

            currentPlayer = 1;
            gameOver = false;
            statusLabel.Text = "Player 1's turn (X)";
            UpdateBoard();

            ///<summary>
            /// this is a test for sourcetree
            /// <summary>/// 
        }
    }
}
