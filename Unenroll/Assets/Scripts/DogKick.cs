using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DogKick : MonoBehaviour
{

    [SerializeField] GameObject Load_Level;
    [SerializeField] GameObject This_Level;
    [SerializeField] GameObject Dog;
    [SerializeField] GameObject Leg;
    [SerializeField] Sprite[] sprites;
    [SerializeField] AudioSource golfAudio;
    [SerializeField] AudioSource scream;
    [SerializeField] AudioSource sadDog;

    [Header("Fly Off Settings")]
    [SerializeField] Vector2 flyDirection = new Vector2(1f, 0.5f);
    [SerializeField] float flySpeed = 1500f;
    [SerializeField] float spinSpeed = 720f;
    [SerializeField] float legSpinSpeed = 720f;
    [SerializeField] float flyDuration = 1.5f;

    private int numPresses = 0;
    private bool flying = false;

    public void sadderDog()
    {
        if (flying) return;

        if(numPresses == 2)
        {
            scream.Play();
            golfAudio.Play();
            StartCoroutine(FlyOff());
        }
        else
        {
            if (numPresses < sprites.Length)
            {
                sadDog.Play();
                Dog.GetComponent<Image>().sprite = sprites[numPresses];
            }
            numPresses++;
        }
    }

    private IEnumerator FlyOff()
    {
        flying = true;

        RectTransform dogRect = Dog.GetComponent<RectTransform>();
        RectTransform legRect = Leg.GetComponent<RectTransform>();
        Vector2 dir = flyDirection.normalized;
        float elapsed = 0f;

        while (elapsed < flyDuration)
        {
            float dt = Time.deltaTime;
            dogRect.anchoredPosition += dir * flySpeed * dt;
            dogRect.Rotate(0f, 0f, spinSpeed * dt);
            legRect.Rotate(0f, 0f, legSpinSpeed * dt);
            elapsed += dt;
            yield return null;
        }

        Load_Level.SetActive(true);
        This_Level.SetActive(false);
        flying = false;
    }
}
