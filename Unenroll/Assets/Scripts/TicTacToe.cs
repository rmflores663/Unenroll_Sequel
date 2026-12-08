using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TicTacToe : MonoBehaviour
{
    [SerializeField] Sprite xImage;
    [SerializeField] Sprite oImage;

    Image This_Button;
    List<Image> OtherButtons = new List<Image>();

    void Start()
    {
        This_Button = GetMarkImage(this);
        if (This_Button != null)
        {
            This_Button.sprite = null;
            This_Button.enabled = false;
        }

        TicTacToe[] allButtons = FindObjectsByType<TicTacToe>(FindObjectsSortMode.None);
        foreach (TicTacToe other in allButtons)
        {
            if (other == this) continue;

            Image img = GetMarkImage(other);
            if (img != null) OtherButtons.Add(img);
        }
    }

    static Image GetMarkImage(TicTacToe button)
    {
        foreach (Image img in button.GetComponentsInChildren<Image>(true))
        {
            if (img.gameObject != button.gameObject)
                return img;
        }

        return null;
    }

    bool hasPressed = false;

    public void PlayerClick()
    {
        if(hasPressed) return;
        if(This_Button.sprite != null) return;

        hasPressed = true;
        SetSprite(This_Button, oImage);

        foreach (Image img in OtherButtons)
        {
            if (img.sprite == null)
            {
                SetSprite(img, xImage);
                break;
            }
        }
    }

    void SetSprite(Image target, Sprite sprite)
    {
        target.sprite = sprite;
        target.enabled = true;
    }
}
