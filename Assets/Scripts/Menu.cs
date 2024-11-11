using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public int zvoleno = -1;

    void Start()
    {
        //menu1.onClick.AddListener(Clicked);
        //menu2.onClick.AddListener(Clicked);
    }

    void Update()
    {
        
    }

    public void klik(int c){
        zvoleno = c;
        switch(c){
            case 0: Debug.Log("Semínka"); break;
            case 1: Debug.Log("Voda"); break;
            case 2: Debug.Log("Tvor"); break;
            case 3: Debug.Log("Guma"); break;
            case 4: Debug.Log("Země"); break;
            case 5: Debug.Log("Člověk"); break;
        }
    }
}
