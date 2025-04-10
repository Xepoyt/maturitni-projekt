using UnityEngine;
using System.Collections;
using UnityEngine.Audio;

public class CestovaniCasem : MonoBehaviour
{
    public GameObject transformy;
    public int zCasu;
    public int doCasu;
    public AudioResource minSound;
    public AudioResource budSound;
    public int[] vyvojLidstva;
    public int momentalniVyvojLidstva;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vyvojLidstva = new int[4];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Presun(int zCasu, int doCasu){
        this.zCasu = zCasu;
        this.doCasu = doCasu;

        StartCoroutine(PredPrepnutim());
    }

    public IEnumerator PredPrepnutim(){
        if(doCasu > zCasu){ //Když cestujeme do budoucnosti
            gameObject.GetComponent<AudioSource>().resource = budSound;
            gameObject.GetComponent<AudioSource>().Play();

            //zničení všech budoucích časů
            for(int i = zCasu + 1; i < 4; i++){
                transformy.transform.GetChild(i).gameObject.SetActive(true);
                Destroy(transformy.transform.GetChild(i).gameObject);
            }

            //deaktivace časů
            for (int i = zCasu; i < 4; i++)
            {
                // deaktivace všech časů, ve kterých se momentálně nenacházíme
                transformy.transform.GetChild(i).gameObject.SetActive(false);
            }

            //postupný vytváření jednotlivých časů
            for (int i = zCasu + 1; i < 4; i++){
                GameObject objektVytvor = Instantiate(transformy.transform.GetChild(i - 1).gameObject, new Vector3(0, 0, 0), Quaternion.identity, transformy.transform);

                yield return new WaitForSeconds(0.05f); //čekání 50 milisekund, aby si Unity uvědomilo zničení a vytvoření objektů
                Prepnuti(i); //volání metody prepnuti pro dannou časovou rovinu
            }

            //aktivace časové roviny, do které se cestuje
            transformy.transform.GetChild(doCasu).gameObject.SetActive(true);
        }
        else if(doCasu < zCasu){ //Když cestujeme do minulosti
            gameObject.GetComponent<AudioSource>().resource = minSound;
            gameObject.GetComponent<AudioSource>().Play();

            transformy.transform.GetChild(zCasu).gameObject.SetActive(false);
            transformy.transform.GetChild(doCasu).gameObject.SetActive(true);

            for(int i = doCasu + 1; i < 4; i++)
            {
                vyvojLidstva[i] = 0; //zrušení vývoje lidstva
            }
        }

        momentalniVyvojLidstva = vyvojLidstva[doCasu]; //nastavení momentálního vývoje lidstva na aktuální časovou rovinu
    }


    public void Prepnuti(int i){

        //vytvoření dvou polí pro počítání jednotlivých tvorů
        string[] zvirata = {"clovek", "krava", "ptak", "ryba", "krtek"};
        int[] counts = new int[zvirata.Length];

        //spočítání jednotlivých tvorů
        for(int j = 0; j < transformy.transform.GetChild(i).childCount; j++){
            GameObject objekt = transformy.transform.GetChild(i).GetChild(j).gameObject;

            for(int k = 0; k < zvirata.Length; k++){
                if(objekt.CompareTag(zvirata[k]))
                    counts[k]++;
            }
        }

        //evoluce
        int pocet = transformy.transform.GetChild(i).childCount; //počet všech tvorů
        for(int j = 0; j < pocet; j++){
            GameObject objekt = transformy.transform.GetChild(i).GetChild(j).gameObject;
            for(int k = 0; k < zvirata.Length; k++){
                if(objekt.CompareTag(zvirata[k]) && counts[k] >= 2){
                    /*
                        Pravděpodobnost vytvaření potomků:
                            30 % - 3 potomci
                            35 % - 2 potomci
                            20 % - 1 potomek
                            15% - zadny potomek
                    */
                    int r = Random.Range(0, 100); //procentuální šance
                    if(r < 30){ //3 potomci
                        Instantiate(objekt, new Vector2(objekt.transform.position.x, objekt.transform.position.y + 1), objekt.transform.rotation, objekt.transform.parent);
                    }
                    if(r < 65){ //2 potomci
                        Instantiate(objekt, new Vector2(objekt.transform.position.x, objekt.transform.position.y + 1), objekt.transform.rotation, objekt.transform.parent);
                    }
                    if(r < 85 && doCasu != 0 && vyvojLidstva[doCasu] == 0 && objekt.CompareTag("clovek")){ //změnění vývoje lidstva
                        for(int l = zCasu + 1; l <= doCasu; l++){
                            vyvojLidstva[l] = vyvojLidstva[l - 1] + 1;
                        }
                    }
                    if (r > 85){ //0 potomků
                        Destroy(objekt);
                    }
                    if(k == 1){
                        UkolManager ukol = GameObject.Find("Canvas").transform.Find("ukol").gameObject.GetComponent<UkolManager>();
                        ukol.mnozenyDobytek = true; //zvětšení počtu vygumovaných objektů
                    }
                }
                else if(objekt.CompareTag(zvirata[k])){ //pokud je pouze 1 tvor daného druhu
                    Destroy(objekt);
                }
            }
        }
    }
}
