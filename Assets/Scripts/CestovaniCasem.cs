using UnityEngine;

public class CestovaniCasem : MonoBehaviour
{
    public GameObject transformy;
    public int zCasu;
    public int doCasu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void presun(int zCasu, int doCasu){
        this.zCasu = zCasu;
        this.doCasu = doCasu;

        if(doCasu > zCasu){
            //TODO: ulozit stav soucasnosti, aby se dal nacist pri ceste dozadu
            //*transformy.transform.GetChild(doCasu).gameObject = transformy.transform.GetChild(zCasu).gameObject;
            for (int i = 0; i < 3 - zCasu; i++)
            {
                transformy.transform.GetChild(transformy.transform.childCount - 1 - i).gameObject.SetActive(true);
                Destroy(transformy.transform.GetChild(transformy.transform.childCount - 1 - i).gameObject);
                Debug.Log("snazim se znicit potomka " + (transformy.transform.childCount - 1 - i));
            }
            for (int i = 0; i < 3 - zCasu; i++)
            {
                GameObject objekt = Instantiate(transformy.transform.GetChild(zCasu).gameObject, new Vector3(0, 0, 0), Quaternion.identity, transformy.transform);
                objekt.SetActive(false);
            }
            Invoke("prepnuti", 0.1f);
        }
        else{
            //TODO: nacist stav ciloveho casu casu
            transformy.transform.GetChild(zCasu).gameObject.SetActive(false);
            transformy.transform.GetChild(doCasu).gameObject.SetActive(true);
        }
    }
    public void prepnuti(){
        transformy.transform.GetChild(zCasu).gameObject.SetActive(false);
        transformy.transform.GetChild(doCasu).gameObject.SetActive(true);
        Debug.Log(transformy.transform.GetChild(doCasu).gameObject);
    }
}
