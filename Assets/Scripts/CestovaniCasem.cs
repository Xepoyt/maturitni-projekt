using UnityEngine;
using System.Collections;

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

        StartCoroutine(predPrepnutim());
    }

    public IEnumerator predPrepnutim(){
        if(doCasu > zCasu){

            //zničení všech časů
            for(int i = zCasu + 1; i < 4; i++){
                transformy.transform.GetChild(i).gameObject.SetActive(true);
                Destroy(transformy.transform.GetChild(i).gameObject);
                Debug.Log("snazim se znicit potomka " + (i));
            }

            //postupný vytváření jednotlivých časů
            for (int i = zCasu + 1; i < 4; i++){
                GameObject objektVytvor = Instantiate(transformy.transform.GetChild(i - 1).gameObject, new Vector3(0, 0, 0), Quaternion.identity, transformy.transform);
                //objektVytvor.SetActive(false);

                yield return new WaitForSeconds(0.05f);
                prepnuti(i);
            }

            //deaktivace časů
            for(int i = zCasu; i < 4; i++){
                if(i != doCasu)
                    transformy.transform.GetChild(i).gameObject.SetActive(false);
            }
            //Invoke("prepnuti", 0.05f);
        }
        else{
            transformy.transform.GetChild(zCasu).gameObject.SetActive(false);
            transformy.transform.GetChild(doCasu).gameObject.SetActive(true);
        }
    }


    public void prepnuti(int i){

        //spocitani tvoru jednotlivych druhu
        string[] zvirata = {"clovek", "krava", "ptak", "ryba", "krtek"};
        int[] counts = new int[zvirata.Length];

        for(int j = 0; j < transformy.transform.GetChild(i).childCount; j++){
            GameObject objekt = transformy.transform.GetChild(i).GetChild(j).gameObject;

            for(int k = 0; k < zvirata.Length; k++){
                if(objekt.CompareTag(zvirata[k]))
                    counts[k]++;
            }
        }
        //Debug.Log("clovekCount: " + clovekCount);

        //evoluce
        int pocet = transformy.transform.GetChild(i).childCount;
        for(int j = 0; j < pocet; j++){
            GameObject objekt = transformy.transform.GetChild(i).GetChild(j).gameObject;
            for(int k = 0; k < zvirata.Length; k++){
                if(objekt.CompareTag(zvirata[k]) && counts[k] >= 2){
                    //TODO: pořád mobové propadávaj do země i když se spavnujou výš
                    /*
                        30 % - 3 potomci
                        35 % - 2 potomci
                        20 % - 1 potomek
                        15% - zadny potomek
                    */
                    int r = Random.Range(0, 100);
                    Debug.Log("šance: " + r);
                    if(r < 30){ //3 potomci
                        Instantiate(objekt, new Vector2(objekt.transform.position.x, objekt.transform.position.y + 1), objekt.transform.rotation, objekt.transform.parent);
                    }
                    if(r < 65){ //2 potomci
                        Instantiate(objekt, new Vector2(objekt.transform.position.x, objekt.transform.position.y + 1), objekt.transform.rotation, objekt.transform.parent);
                    }
                    if(r > 85){ //0 potomku
                        Destroy(objekt);
                    }
                    
                }
                else if(objekt.CompareTag(zvirata[k])){
                    Destroy(objekt);
                }
            }
        }
    }
}
