using UnityEngine;

public class DogKick : MonoBehaviour
{

    [SerializeField] GameObject Load_Level;
    [SerializeField] GameObject This_Level;
    [SerializeField] GameObject Dog;
    [SerializeField] Sprite[] sprites;
    
    private int numPresses = 0;

    public void sadderDog()
    {
        if(numPresses == 4)
        {
            //Make dog fly off

            Load_Level.SetActive(true);
            This_Level.SetActive(false);
        }
        else
        {
            //something like this idk
            //Dog.GetComponent<Sprite>() = sprites[numPresses];
            numPresses++;   
        }
    }
}
