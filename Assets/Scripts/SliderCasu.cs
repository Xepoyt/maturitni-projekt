using UnityEngine;
using UnityEngine.UI;

public class SliderCasu : MonoBehaviour
{
    public int cas = 0;

    public void ZmenaCasu(){
        cas = (int)gameObject.GetComponent<Slider>().value;
        switch (cas)
        {
            case 0:
                Debug.Log("zmena casu - pravek"); break;
            case 1:
                Debug.Log("zmena casu - stredovek"); break;
            case 2:
                Debug.Log("zmena casu - stoleti pary"); break;
            case 3:
                Debug.Log("zmena casu - soucasnost"); break;
        }
    }
}
