using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Cell : MonoBehaviour
{
    public TMP_Text label;

    Game game;

    void Start()
    {
        game = GetComponentInParent<Game>();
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