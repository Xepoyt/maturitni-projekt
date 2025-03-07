using UnityEngine;
using UnityEngine.UI;

public class SliderCasu : MonoBehaviour
{
    public GameObject ovladacCasu;
    public int casCile = 0;
    public int casStartu = 0;

    public void ZmenaCasu(){
        casCile = (int)gameObject.GetComponent<Slider>().value;
        switch (casCile)
        {
            case 0:
                Debug.Log("zmena casu - pravek"); 
                break;
            case 1:
                Debug.Log("zmena casu - stredovek"); 
                break;
            case 2:
                Debug.Log("zmena casu - stoleti pary"); 
                break;
            case 3:
                Debug.Log("zmena casu - soucasnost"); 
                break;
        }
        ovladacCasu.GetComponent<CestovaniCasem>().Presun(casStartu, casCile);
        casStartu = casCile;
    }
}
