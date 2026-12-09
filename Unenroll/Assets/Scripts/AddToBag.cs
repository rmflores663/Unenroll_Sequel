using UnityEngine;
using TMPro;

public class AddToBag : MonoBehaviour
{
    private int count;

    public TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        text.SetText(count.ToString());
    }

    public void increase_Count()
    {
        count++;
    }
}
