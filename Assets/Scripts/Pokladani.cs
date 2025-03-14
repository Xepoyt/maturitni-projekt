using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class Pokladani : MonoBehaviour
{
    public GameObject transformy;
    public GameObject sliderCasu;
    public int herniObdobi = 0;

    public Menu menu;
    public GameObject zemePrefab;
    public GameObject seminkoPrefab;
    public GameObject clovekPrefab;
    public GameObject stromPrefab;
    public GameObject chaluhaPrefab;
    public GameObject vodaPrefab;
    public GameObject vajickoPrefab;
    public GameObject vajickoVObjektuPrefab;
    //TODO: pokladani tvora
        //polozi se vajicko, po 10s se vylihne: jestli bylo na zemi -> krava; jestli bylo na strome -> ptak; jestli bylo ve vode -> ryba; jestli bylo ?v zemi? -> krtek
    private float time;
    public float timeout = 0.3f;
    public bool grabbing = false;

    private void Start()
    {
        time = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
            return;
        if (Input.GetKey(KeyCode.Mouse0))
        {
            herniObdobi = sliderCasu.GetComponent<SliderCasu>().casStartu;
            if(time == 0){
                switch(menu.zvoleno){
                    case 0: seminko(); break;
                    case 1: voda(); break;
                    case 2: tvor(); break;
                    case 3: guma(); break;
                    case 4: zeme(); break;
                    case 5: clovek(); break;
                }
            }

            time += Time.deltaTime;
            if(time > timeout)
                time = 0;
        }
        else time = 0;
    }

    private bool MouseOverObject()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

        return hit.collider != null || EventSystem.current.IsPointerOverGameObject() || grabbing;
    }

    void seminko(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(seminkoPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
    }

    void voda(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(vodaPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
    }

    void tvor(){
        if(grabbing)
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);
        if (hit.collider != null){
            GameObject coll = hit.collider.gameObject;
            if(!coll.CompareTag("zeme") && !coll.CompareTag("voda"))
                return;
                
            Instantiate(vajickoVObjektuPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
            return;
        }
        Instantiate(vajickoPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
    }

    void guma(){
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);
        if (hit.collider != null){
            Debug.Log(hit.collider.gameObject);
            GameObject coll = hit.collider.gameObject;
            if(!coll.CompareTag("zeme") && !coll.CompareTag("seminko") && !coll.CompareTag("voda") && !coll.CompareTag("clovek") && !coll.CompareTag("krava") && !coll.CompareTag("ryba") && !coll.CompareTag("krtek") && !coll.CompareTag("ptak"))
                return;

            Destroy(coll);
        }
    }

    void zeme(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(zemePrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
    }

    void clovek(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(clovekPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
    }
}
