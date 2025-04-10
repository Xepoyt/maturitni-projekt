using UnityEngine;
using System.Collections;

public class EvoluceCloveka : MonoBehaviour
{
    public GameObject ovladacCasu;
    public UkolManager ukol;
    public int vyvojCloveka;
    public GameObject seminkoPrefab;
    public float seminkoTime = 0;
    public float seminkoTimeOut;
    public GameObject dumPrefab;
    public float dumTime = 0;
    public float dumTimeOut;
    public GameObject autoPrefab;
    public float autoTime = 0;
    public float autoTimeOut;

    private void Start()
    {
        ovladacCasu = GameObject.Find("ovladacCasu"); //naplňuje proměnnou ovladacCasu
        ukol = GameObject.Find("Canvas").transform.Find("ukol").gameObject.GetComponent<UkolManager>(); //naplňuje proměnnou ukol
        NastavSeminkoTimeOut();
        NastavDumTimeOut();
        NastavAutoTimeOut();
    }

    void Update()
    {
        // Získání aktuálního vývoje lidstva z ovladače času
        vyvojCloveka = ovladacCasu.GetComponent<CestovaniCasem>().momentalniVyvojLidstva;

        //Pokud je vývoj člověka větší než 0, může sázet semínka
        if (vyvojCloveka > 0)
        {
            SazeniSeminka();
        }

        //Pokud je vývoj člověka větší než 1, může stavět domy
        if(vyvojCloveka > 1)
        {
            StaveniDomu();
        }

        //Pokud je vývoj člověka větší než 2, může vytvářet auta
        if(vyvojCloveka > 2)
        {
            VytvareniAuta();
        }
    }

    public void SazeniSeminka()
    {
        //Člověk může sázet semínka pouze jednou za časový interval
        if (seminkoTime < seminkoTimeOut)
        {
            seminkoTime += Time.deltaTime;
            return;
        }

        NastavSeminkoTimeOut();
        seminkoTime = 0;

        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - 0.9f), Vector2.down, 0.2f);
        Debug.DrawRay(new Vector2(transform.position.x, transform.position.y - 0.9f), Vector2.down * 0.2f, Color.red);

        //Pokud je pod člověkem zem, zasadí se semínko
        if (hit.collider != null && hit.collider.CompareTag("zeme"))
        {
            GameObject parent = transform.parent.gameObject;
            GameObject seminko = Instantiate(seminkoPrefab, new Vector2(transform.position.x, transform.position.y), Quaternion.identity);
            seminko.transform.SetParent(parent.transform);

            ukol.stromuZasazeno++; //Zvýšení počtu zasazených stromů
        }
    }

    public void StaveniDomu()
    {
        //Člověk může stavět domy pouze jednou za časový interval
        if (dumTime < dumTimeOut)
        {
            dumTime += Time.deltaTime;
            return;
        }

        NastavDumTimeOut();
        dumTime = 0;

        //Stavění domu
        GameObject parent = transform.parent.gameObject;
        GameObject seminko = Instantiate(dumPrefab, new Vector2(transform.position.x, -1.7f), Quaternion.identity);
        seminko.transform.SetParent(parent.transform);
    }

    public void VytvareniAuta()
    {
        //Člověk může vytvářet auta pouze jednou za časový interval
        if (autoTime < autoTimeOut)
        {
            autoTime += Time.deltaTime;
            return;
        }

        NastavAutoTimeOut();
        autoTime = 0;

        //Vytváření auta
        GameObject parent = transform.parent.gameObject;
        GameObject auto = Instantiate(autoPrefab, new Vector2(transform.position.x, -1.7f), Quaternion.identity);
        auto.transform.SetParent(parent.transform);
        ukol.autSestrojeno++; //Zvýšení počtu sestrojených aut
    }

    public void NastavSeminkoTimeOut()
    {
        seminkoTimeOut = Random.Range(500, 1000) / 100.0f;
    }

    public void NastavDumTimeOut()
    {
        dumTimeOut = Random.Range(1500, 3000) / 100.0f;
    }

    public void NastavAutoTimeOut()
    {
        autoTimeOut = Random.Range(2000, 5000) / 100.0f;
    }
}
