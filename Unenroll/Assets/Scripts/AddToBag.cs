using UnityEngine;
using TMPro;

public class AddToBag : MonoBehaviour
{
    private int count;

    AudioSource audio;

    public TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audio = gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        text.SetText(count.ToString());
    }

    public void increase_Count()
    {
        count++;
        audio.Play();
    }
}
