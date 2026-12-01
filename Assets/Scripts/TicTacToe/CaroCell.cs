using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaroCell : MonoBehaviour
{
    public TMP_Text label;
    public int row;
    public int col;

    CaroGame game;

    void Start()
    {
        game = GetComponentInParent<CaroGame>();
    }

    public void OnClick()
    {
        game.OnCellClicked(this);
    }

    public void Play(string player)
    {
        label.text = player;
        GetComponent<Button>().interactable = false;
    }
}