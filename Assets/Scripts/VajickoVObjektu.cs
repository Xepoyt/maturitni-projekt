using UnityEngine;

public class VajickoVObjektu : MonoBehaviour
{
    public GameObject kamera;
    public GameObject transformy;
    public GameObject sliderCasu;
    public int herniObdobi;

    public int casVylihnuti = 2;
    public GameObject rybaPrefab;
    public GameObject krtekPrefab;

    //Pro rybu a krtka je tahle třída

    void Start()
    {
        kamera = GameObject.Find("Main Camera");
        sliderCasu = kamera.GetComponent<Pokladani>().sliderCasu;
        transformy = kamera.GetComponent<Pokladani>().transformy;
        herniObdobi = kamera.GetComponent<Pokladani>().herniObdobi;
        Invoke("Vylihnout", casVylihnuti);
    }

    void Update()
    {
        
    }

    void Vylihnout(){
        herniObdobi = sliderCasu.GetComponent<SliderCasu>().casStartu;
        Debug.Log("vyhlihnuti");
        if(KontrolaZdaVeVode())
            Instantiate(rybaPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
        else if(KontrolaZdaVZemi()){
            Instantiate(krtekPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
            // krtci se spawnujou, ale umíraj
        }
        Destroy(gameObject);
    }

    public bool KontrolaZdaVeVode(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - 0.1f, transform.position.y), Vector2.right, 0.1f);
        if(hit.collider != null){
            return hit.collider.gameObject.CompareTag("voda");
        }
        return false;
    }

    public bool KontrolaZdaVZemi(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - 0.1f, transform.position.y), Vector2.right, 0.1f);
        if(hit.collider != null){
            return hit.collider.gameObject.CompareTag("zeme");
        }
        return false;
    }
}
