using UnityEngine;
using UnityEngine.UI;

public class SliderCasu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ZmenaCasu(){
        switch (gameObject.GetComponent<Slider>().value)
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
