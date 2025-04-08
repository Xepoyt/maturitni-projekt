using UnityEngine;

public class ParallaxPozadi : MonoBehaviour
{
    public GameObject kamera;
    private float lastFramePosition = 0;
    public float rychlost = 0.1f;

    void Update()
    {
        if(kamera.transform.hasChanged){ //pokud se změní pozice kamery
            for(int i = 0; i < transform.childCount; i++){ //projíždí každou vrstvu pozadí
                transform.GetChild(transform.childCount - i - 1).transform.position += new Vector3((kamera.transform.position.x - lastFramePosition) * (1 - ((i + 1) * rychlost)), 0, 0);
            }
            lastFramePosition = kamera.transform.position.x; //načítá poslední pozici kamery
        }
    }
}
