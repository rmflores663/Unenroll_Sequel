using UnityEngine;
using TMPro;

public class TicTacToe : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI[] OtherButtons;
    [SerializeField] TextMeshProUGUI This_Button;
    bool hasPressed = false;

    public void PlayerClick()
    {
        if(hasPressed) return;

        hasPressed = true;
        //TextMeshProUGUI This_Button = GetComponent<TextMeshProUGUI>();
        This_Button.text = "O";

        for(int i = 0; i < OtherButtons.Length; i++)
        {
            if(OtherButtons[i].text == "")
            {
                OtherButtons[i].text = "X";
                break;
            }
        }
    }
}
