using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using TMPro;

public class Game : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TMP_Text resultText;

    Cell[] cells;
    int moveCount = 0;
    bool gameOver = false;

    // 0 = 2 người, 1 = bot dễ, 2 = bot khó
    int mode = 0;
    string currentPlayer = "X";

    int[,] lines = {
        {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
        {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
        {0, 4, 8}, {2, 4, 6}
    };

    void Start()
    {
        cells = GetComponentsInChildren<Cell>();
        mode = MainMenu.mode;
    }

    public void OnCellClicked(Cell cell)
    {
        PlaceMark(cell);

        if (!gameOver && mode != 0)
        {
            AIMove();
        }
    }

    void PlaceMark(Cell cell)
    {
        cell.Play(currentPlayer);
        CheckWin();

        if (currentPlayer == "X")
            currentPlayer = "O";
        else
            currentPlayer = "X";
    }

    void AIMove()
    {
        Cell cell = null;

        if (mode == 2)
        {
            cell = GetBestCell();
        }

        if (cell == null)
        {
            cell = GetRandomEmptyCell();
        }

        PlaceMark(cell);
    }

    Cell GetRandomEmptyCell()
    {
        List<Cell> emptyCells = new List<Cell>();

        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i].label.text == "")
            {
                emptyCells.Add(cells[i]);
            }
        }

        int index = Random.Range(0, emptyCells.Count);
        return emptyCells[index];
    }

    Cell GetBestCell()
    {
        string[] board = new string[9];
        for (int i = 0; i < 9; i++)
        {
            board[i] = cells[i].label.text;
        }

        int bestScore = -100;
        int bestMove = -1;

        for (int i = 0; i < 9; i++)
        {
            if (board[i] == "")
            {
                board[i] = "O";
                int score = Minimax(board, false);
                board[i] = "";

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = i;
                }
            }
        }

        return cells[bestMove];
    }

    int Minimax(string[] board, bool isBotTurn)
    {
        string winner = GetWinner(board);
        if (winner == "O") return 1;
        if (winner == "X") return -1;

        bool hasEmpty = false;
        int bestScore;

        if (isBotTurn)
            bestScore = -100;
        else
            bestScore = 100;

        for (int i = 0; i < 9; i++)
        {
            if (board[i] == "")
            {
                hasEmpty = true;

                if (isBotTurn)
                    board[i] = "O";
                else
                    board[i] = "X";

                int score = Minimax(board, !isBotTurn);
                board[i] = "";

                if (isBotTurn)
                    bestScore = Mathf.Max(bestScore, score);
                else
                    bestScore = Mathf.Min(bestScore, score);
            }
        }

        if (!hasEmpty) return 0;
        return bestScore;
    }

    string GetWinner(string[] board)
    {
        for (int i = 0; i < 8; i++)
        {
            string a = board[lines[i, 0]];
            string b = board[lines[i, 1]];
            string c = board[lines[i, 2]];

            if (a != "" && a == b && b == c)
            {
                return a;
            }
        }

        return "";
    }

    void CheckWin()
    {
        moveCount++;

        for (int i = 0; i < 8; i++)
        {
            string a = cells[lines[i, 0]].label.text;
            string b = cells[lines[i, 1]].label.text;
            string c = cells[lines[i, 2]].label.text;

            if (a != "" && a == b && b == c)
            {
                resultText.text = a + " thắng!";
                gameOverPanel.SetActive(true);
                gameOver = true;
                LockAllCells();
                return;
            }
        }

        if (moveCount == 9)
        {
            resultText.text = "Hòa!";
            gameOverPanel.SetActive(true);
            gameOver = true;
        }
    }

    void LockAllCells()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i].GetComponent<Button>().interactable = false;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}