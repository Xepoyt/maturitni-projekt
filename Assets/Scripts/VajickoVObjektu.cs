using UnityEngine;
using UnityEngine.Audio;

public class VajickoVObjektu : MonoBehaviour
{
    public GameObject kamera;
    public GameObject transformy;
    public GameObject sliderCasu;
    public int herniObdobi;
    public int casVylihnuti = 2;
    public GameObject rybaPrefab;
    public GameObject krtekPrefab;
    public AudioResource SpawnNPC;

    void Start()
    {
        //najde a naplní všechny potřebné atributy
        kamera = GameObject.Find("Main Camera");
        sliderCasu = kamera.GetComponent<Pokladani>().sliderCasu;
        transformy = kamera.GetComponent<Pokladani>().transformy;
        herniObdobi = kamera.GetComponent<Pokladani>().herniObdobi;
        //spouští metodu Vylihnout
        Invoke("Vylihnout", casVylihnuti);

        gameObject.GetComponent<AudioSource>().resource = SpawnNPC;
        gameObject.GetComponent<AudioSource>().Play();
    }

    void Vylihnout(){
        herniObdobi = sliderCasu.GetComponent<SliderCasu>().casStartu;
        if(KontrolaZdaVeVode()) //pokud je vajíčko ve vodě, vylíhne se ryba
            Instantiate(rybaPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
        else if(KontrolaZdaVZemi()){ //pokud je vajíčko v zemi, vylíhne se krtek
            Instantiate(krtekPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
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
