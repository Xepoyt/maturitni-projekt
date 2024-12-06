using UnityEngine;

public class parallaxPozadi : MonoBehaviour
{
    public GameObject kamera;
    private float lastFramePosition = 0;
    public float rychlost = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(kamera.transform.hasChanged){
            for(int i = 0; i < transform.childCount; i++){
                transform.GetChild(transform.childCount - i - 1).transform.position += new Vector3((kamera.transform.position.x - lastFramePosition) * (1 - ((i + 1) * rychlost)), 0, 0);

                //Debug.Log(i + ": " + (transform.GetChild(i).transform.position.x - kamera.transform.position.x));
            }
            lastFramePosition = kamera.transform.position.x;
        }
    }
}
