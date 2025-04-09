using UnityEngine;
using UnityEngine.Audio;

public class Vajicko : MonoBehaviour
{
    public GameObject kamera;
    public GameObject transformy;
    public GameObject sliderCasu;
    public int herniObdobi;
    public int casVylihnuti = 2;
    public GameObject kravaPrefab;
    public GameObject ptakPrefab;

    void Start()
    {
        //najde a naplní všechny potřebné atributy
        kamera = GameObject.Find("Main Camera");
        sliderCasu = kamera.GetComponent<Pokladani>().sliderCasu;
        transformy = kamera.GetComponent<Pokladani>().transformy;
        herniObdobi = kamera.GetComponent<Pokladani>().herniObdobi;
        //spouští metodu Vylihnout
        Invoke("Vylihnout", casVylihnuti);
    }

    private void Update()
    {
        Debug.DrawRay(new Vector2(transform.position.x, transform.position.y - 0.2f), Vector2.down * 0.2f, Color.red);
    }

    void Vylihnout(){
        if(KontrolaZdaNaStrome()) //pokud je vajíčko na stromě, vylíhne se pták
            Instantiate(ptakPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
        else if(KontrolaZdaNaZemi()) //pokud je vajíčko na zemi, vylíhne se kráva
            Instantiate(kravaPrefab, new Vector2(transform.position.x, transform.position.y + 1), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
        Destroy(gameObject); //zničení vajíčka
    }

    public bool KontrolaZdaNaStrome(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - 0.2f), Vector2.down, 0.2f);
        if (hit.collider != null){
            return hit.collider.gameObject.CompareTag("seminko");
        }
        return false;
    }

    public bool KontrolaZdaNaZemi(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - 0.2f), Vector2.down, 0.2f);
        
        if (hit.collider != null){
            Debug.Log(hit.collider.gameObject.name);
            return true;
        }
        return false;
    }
}
