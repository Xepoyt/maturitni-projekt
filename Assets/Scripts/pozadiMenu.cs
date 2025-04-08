using UnityEngine;

public class pozadiMenu : MonoBehaviour
{
    public float rychlost;
    float time = 0f;
    public float timeout = 0.05f;
    public GameObject podlaha;

    void Update()
    {
        if(time == 0f){ //zabraňuje, aby se prováděla logika každé volání metody
            for(int i = 0; i < transform.childCount; i++){ //prochází každé dítě (jednotlivé vrstvy pozadí)
                Transform layer = transform.GetChild(transform.childCount - i - 1);
                layer.transform.position += new Vector3((i + 1) * rychlost, 0, 0);

                if(layer.transform.position.x >= 245) //přesunutí pozadí na začátek, aby byl efekt nekonečný
                    layer.transform.position = new Vector3(0, 0, 0);
            }

            podlaha.transform.position += new Vector3(rychlost * 6, 0, 0); //posouvání podlahy
            if(podlaha.transform.position.x > 100) //přesunutí podlahy na začátek, aby byl efekt nekonečný
                podlaha.transform.position = new Vector3(-100, -8, 2);
        }

        time += Time.deltaTime;
        if(time > timeout)
            time = 0f;
    }
}
