using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CaroGame : MonoBehaviour
{
    public GameObject cellPrefab;
    public GameObject gameOverPanel;
    public TMP_Text resultText;

    public int size = 10;
    public int winLength = 5;

    CaroCell[,] grid;
    int moveCount = 0;
    bool gameOver = false;
    string currentPlayer = "X";

    void Start()
    {
        CreateBoard();
    }

    void CreateBoard()
    {
        GridLayoutGroup layout = GetComponent<GridLayoutGroup>();
        RectTransform rect = GetComponent<RectTransform>();

        float available = Mathf.Min(rect.rect.width, rect.rect.height);
        float cellSize = (available - layout.spacing.x * (size - 1)) / size;

        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = size;
        layout.cellSize = new Vector2(cellSize, cellSize);

        grid = new CaroCell[size, size];

        for (int r = 0; r < size; r++)
        {
            for (int c = 0; c < size; c++)
            {
                GameObject obj = Instantiate(cellPrefab, transform);
                CaroCell cell = obj.GetComponent<CaroCell>();
                cell.row = r;
                cell.col = c;
                grid[r, c] = cell;
            }
        }
    }

    public void OnCellClicked(CaroCell cell)
    {
        cell.Play(currentPlayer);
        moveCount++;

        if (CheckWin(cell))
        {
            resultText.text = currentPlayer + " thắng!";
            gameOverPanel.SetActive(true);
            gameOver = true;
            LockAllCells();
        }
        else if (moveCount == size * size)
        {
            resultText.text = "Hòa!";
            gameOverPanel.SetActive(true);
            gameOver = true;
        }
        else
        {
            if (currentPlayer == "X")
                currentPlayer = "O";
            else
                currentPlayer = "X";
        }
    }

    bool CheckWin(CaroCell cell)
    {
        int[,] directions = { {0, 1}, {1, 0}, {1, 1}, {1, -1} };

        for (int d = 0; d < 4; d++)
        {
            int dr = directions[d, 0];
            int dc = directions[d, 1];

            int count = 1;
            count += CountDirection(cell, dr, dc);
            count += CountDirection(cell, -dr, -dc);

            if (count >= winLength)
            {
                return true;
            }
        }

        return false;
    }

    int CountDirection(CaroCell cell, int dr, int dc)
    {
        string mark = cell.label.text;
        int count = 0;

        int r = cell.row + dr;
        int c = cell.col + dc;

        while (r >= 0 && r < size && c >= 0 && c < size && grid[r, c].label.text == mark)
        {
            count++;
            r += dr;
            c += dc;
        }

        return count;
    }

    void LockAllCells()
    {
        for (int r = 0; r < size; r++)
        {
            for (int c = 0; c < size; c++)
            {
                grid[r, c].GetComponent<Button>().interactable = false;
            }
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}