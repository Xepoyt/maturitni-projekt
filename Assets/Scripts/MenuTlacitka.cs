using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuTlacitka : MonoBehaviour
{
    public void HratZmacknuto(){
        SceneManager.LoadScene(1);
    }

    public void DomuZmacknuto(){
        SceneManager.LoadScene(0);
    }

    public void KonecZmacknuto(){
        Application.Quit();
    }
}
