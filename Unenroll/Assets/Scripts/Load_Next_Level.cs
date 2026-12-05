using UnityEngine;

public class Load_Next_Level : MonoBehaviour
{

    [SerializeField]
    GameObject Load_Level;
    [SerializeField]
    GameObject This_Level;
    [SerializeField]
    int clicksRequired = 1;
    private int clicked = 0;

   public void Load_Next_Level_Invoke()
    {
        clicked++;
        if(clicked >= clicksRequired){
            Load_Level.SetActive(true);
            This_Level.SetActive(false);
        }
    }
}
