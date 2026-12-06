using UnityEngine;
using System.Collections;

public class Timer : MonoBehaviour
{
    [SerializeField] GameObject Load_Level;
    [SerializeField] GameObject Lose_Level;
    [SerializeField] GameObject This_Level;
    [SerializeField] float duration = 5f;

    private bool buttonPressed = false;

    void OnEnable()
    {
        buttonPressed = false;
        StartCoroutine(RunTimer());
    }
    
    public void OnButtonPressed()
    {
        buttonPressed = true;
    }

    private IEnumerator RunTimer()
    {
        yield return new WaitForSeconds(duration);

        (buttonPressed ? Load_Level : Lose_Level).SetActive(true);
        This_Level.SetActive(false);
    }
}
