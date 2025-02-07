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
            Invoke("prepnuti", 0.05f);
        }
        else{
            transformy.transform.GetChild(zCasu).gameObject.SetActive(false);
            transformy.transform.GetChild(doCasu).gameObject.SetActive(true);
        }
    }
    public void prepnuti(){
        transformy.transform.GetChild(zCasu).gameObject.SetActive(false);
        transformy.transform.GetChild(doCasu).gameObject.SetActive(true);
        Debug.Log(transformy.transform.GetChild(doCasu).gameObject);

        if(zCasu < doCasu){
            //spocitani tvoru jednotlivych druhu
            int clovekCount = 0;
            int kravaCount = 0;
            int ptakCount = 0;
            int rybaCount = 0;
            int krtekCount = 0;

            for(int i = 0; i < transformy.transform.GetChild(doCasu).childCount; i++){
                GameObject objekt = transformy.transform.GetChild(doCasu).GetChild(i).gameObject;
                if(objekt.CompareTag("clovek")) clovekCount++;
                else if(objekt.CompareTag("krava")) kravaCount++;
                else if(objekt.CompareTag("ptak")) ptakCount++;
                else if(objekt.CompareTag("ryba")) rybaCount++;
                else if(objekt.CompareTag("krtek")) krtekCount++;
            }
            Debug.Log("clovekCount: " + clovekCount);

            //evoluce
            int pocet = transformy.transform.GetChild(doCasu).childCount;
            for(int i = 0; i < pocet; i++){
                GameObject objekt = transformy.transform.GetChild(doCasu).GetChild(i).gameObject;
                if(objekt.CompareTag("clovek") && clovekCount >= 2){
                    //Debug.Log("mnozim lidi " + (Mathf.Pow(2, (doCasu - zCasu)) - 1) + "krat");
                    for(int j = 0; j < Mathf.Pow(2, (doCasu - zCasu)) - 1; j++){
                        Instantiate(objekt, objekt.transform.position, objekt.transform.rotation, objekt.transform.parent);
                    }
                }
                else if(objekt.CompareTag("clovek")){
                    Destroy(objekt);
                }
                else if(objekt.CompareTag("krava") && kravaCount >= 2){
                    /*
                        30 % - 3 potomci
                        35 % - 2 potomci
                        20 % - 1 potomek
                        15% - zadny potomek
                    */
                    for(int j = 0; j < doCasu - zCasu; j++){
                        int r = Random.Range(0, 100);
                        Debug.Log("šance: " + r);
                        if(r < 30){ //3 potomci
                            Instantiate(objekt, objekt.transform.position, objekt.transform.rotation, objekt.transform.parent);
                            //! dát pozici o trochu nahoru, aby nepadaly ze světa
                            if(j < (doCasu - zCasu) - 1)
                                j--;
                        }
                        if(r < 65){ //2 potomci
                            Instantiate(objekt, objekt.transform.position, objekt.transform.rotation, objekt.transform.parent);
                            if(j < (doCasu - zCasu) - 1)
                                j--;
                        }
                        if(r > 85){ //0 potomku
                            Destroy(objekt);
                        }
                    }
                    
                }
                else if(objekt.CompareTag("krava")){
                    Destroy(objekt);
                }
                else if(objekt.CompareTag("ptak") && ptakCount >= 2){
                    for(int j = 0; j < Mathf.Pow(2, (doCasu - zCasu)) - 1; j++)
                        Instantiate(objekt, objekt.transform.position, objekt.transform.rotation, objekt.transform.parent);
                }
                else if(objekt.CompareTag("ptak")){
                    Destroy(objekt);
                }
                else if(objekt.CompareTag("ryba") && rybaCount >= 2){
                    for(int j = 0; j < Mathf.Pow(2, (doCasu - zCasu)) - 1; j++)
                        Instantiate(objekt, objekt.transform.position, objekt.transform.rotation, objekt.transform.parent);
                }
                else if(objekt.CompareTag("ryba")){
                    Destroy(objekt);
                }
                else if(objekt.CompareTag("krtek") && krtekCount >= 2){
                    for(int j = 0; j < Mathf.Pow(2, (doCasu - zCasu)) - 1; j++)
                        Instantiate(objekt, objekt.transform.position, objekt.transform.rotation, objekt.transform.parent);
                }
                else if(objekt.CompareTag("krtek")){
                    Destroy(objekt);
                }
            }
        }
    }
}
