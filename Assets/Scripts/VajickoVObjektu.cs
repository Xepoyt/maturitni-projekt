using UnityEngine;

public class VajickoVObjektu : MonoBehaviour
{
    public int casVylihnuti = 2;
    public GameObject rybaPrefab;
    public GameObject krtekPrefab;

    //Pro rybu a krtka je tahle třída

    void Start()
    {
        Invoke("Vylihnout", casVylihnuti);
    }

    void Update()
    {
        
    }

    void Vylihnout(){
        Debug.Log("vyhlihnuti");
        if(KontrolaZdaVeVode())
            Instantiate(rybaPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity/*, transformy.transform.GetChild(herniObdobi).transform*/);
        else if(KontrolaZdaVZemi())
            Instantiate(krtekPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity/*, transformy.transform.GetChild(herniObdobi).transform*/);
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
