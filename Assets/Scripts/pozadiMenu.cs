using UnityEngine;

public class pozadiMenu : MonoBehaviour
{
    public float rychlost;
    float time = 0f;
    public float timeout = 0.05f;
    public GameObject podlaha;
    
    void Start()
    {
        
    }

    void Update()
    {
        if(time == 0f){
            for(int i = 0; i < transform.childCount; i++){
                Transform layer = transform.GetChild(transform.childCount - i - 1);
                layer.transform.position += new Vector3((i + 1) * rychlost, 0, 0);

                if(layer.transform.position.x >= 245)
                    layer.transform.position = new Vector3(0, 0, 0);
            }

            podlaha.transform.position += new Vector3(rychlost * 6, 0, 0);
            if(podlaha.transform.position.x > 100)
                podlaha.transform.position = new Vector3(-100, -8, 2);
        }

        time += Time.deltaTime;
        if(time > timeout)
            time = 0f;
    }
}
