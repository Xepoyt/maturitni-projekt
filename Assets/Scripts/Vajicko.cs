using UnityEngine;

public class Vajicko : MonoBehaviour
{
    public GameObject transformy;
    public GameObject sliderCasu;
    public int herniObdobi = 0;

    public int casVylihnuti = 2;
    public GameObject kravaPrefab;
    public GameObject ptakPrefab;

    //TODO: dodelat herni obdobi, zabugovany kravy
    //Pro krávu a ptáka je tahle třída

    void Start()
    {
        Invoke("Vylihnout", casVylihnuti);
    }

    void Update()
    {
        
    }

    void Vylihnout(){
        herniObdobi = sliderCasu.GetComponent<SliderCasu>().casStartu;
        Debug.Log("vyhlihnuti");
        if(KontrolaZdaNaStrome())
            Instantiate(ptakPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
        else if(KontrolaZdaNaZemi())
            Instantiate(kravaPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
        Destroy(gameObject);
    }

    public bool KontrolaZdaNaStrome(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), Vector2.right, transform.localScale.x);
        if(hit.collider != null){
            return hit.collider.gameObject.CompareTag("seminko");
        }
        return false;
    }

    public bool KontrolaZdaNaZemi(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), Vector2.right, transform.localScale.x);
        if(hit.collider != null){
            return true;
        }
        return false;
    }
}
