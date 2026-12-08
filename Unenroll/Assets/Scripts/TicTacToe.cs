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
        This_Button = GetComponent<Image>();

        foreach (Transform sibling in transform.parent)
        {
            if (sibling == transform) continue;
            if (sibling.GetComponent<TicTacToe>() == null) continue;

            Image img = sibling.GetComponent<Image>();
            if (img == null)
            {
                continue;
            }

            OtherButtons.Add(img);
        }
    }


    bool hasPressed = false;

    public void PlayerClick()
    {
        if(hasPressed) return;
        if(This_Button.sprite == xImage || This_Button.sprite == oImage) return;

        hasPressed = true;
        SetSprite(This_Button, oImage);

        foreach (Image img in OtherButtons)
        {
            if (img.sprite != xImage && img.sprite != oImage)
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
