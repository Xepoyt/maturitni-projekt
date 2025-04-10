using UnityEngine;
using UnityEngine.UI;

public class SliderCasu : MonoBehaviour
{
    public GameObject ovladacCasu;
    public int casCile = 0;
    public int casStartu = 0;

    public void ZmenaCasu(){
        casCile = (int)gameObject.GetComponent<Slider>().value;
        //spustí cestování časem
        ovladacCasu.GetComponent<CestovaniCasem>().Presun(casStartu, casCile);
        casStartu = casCile;
    }
}
