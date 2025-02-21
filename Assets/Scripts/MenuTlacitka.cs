using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuTlacitka : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void hratZmacknuto(){
        SceneManager.LoadScene(1);
    }

    public void domuZmacknuto(){
        SceneManager.LoadScene(0);
    }

    public void konecZmacknuto(){
        Application.Quit();
    }
}
