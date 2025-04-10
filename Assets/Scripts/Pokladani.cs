using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.Audio;

public class Pokladani : MonoBehaviour
{
    public GameObject transformy;
    public GameObject sliderCasu;
    public int herniObdobi = 0;
    public Menu menu;
    public GameObject ukol;
    public GameObject zemePrefab;
    public GameObject seminkoPrefab;
    public GameObject clovekPrefab;
    public GameObject stromPrefab;
    public GameObject chaluhaPrefab;
    public GameObject vodaPrefab;
    public GameObject vajickoPrefab;
    public GameObject vajickoVObjektuPrefab;
    private float time;
    public float timeout = 0.3f;
    public bool grabbing = false;
    public AudioResource vymazatSound;
    public AudioResource hlinaSound;
    public AudioResource vodaSound;
    public AudioResource seminkoSound;
    public AudioResource spawnNPC;
    public AudioResource clovekSound;

    private void Start()
    {
        time = 0f;
    }

    void Update()
    {
        herniObdobi = sliderCasu.GetComponent<SliderCasu>().casStartu;

        if (EventSystem.current.IsPointerOverGameObject()) //pokud je myš nad herním objektem, tak se metoda neprovede
            return;

        if (Input.GetKey(KeyCode.Mouse0)) //pokud hráč klikne levím tlačítkem myši
        {
            if(time == 0){
                switch(menu.zvoleno){ //Podle aktuálního výběru zavolá odpovídající metodu
                    case 0: Seminko(); break;
                    case 1: Voda(); break;
                    case 2: Tvor(); break;
                    case 3: Guma(); break;
                    case 4: Zeme(); break;
                    case 5: Clovek(); break;
                }
            }

            time += Time.deltaTime; //přídávání času, aby se nepokládali objekty každé volání Updatu
            if(time > timeout)
                time = 0;
        }
        else time = 0;
    }

    private bool MouseOverObject()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //pozice kurozoru
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero); //detekce kolize myši s objekty
        return (hit.collider != null && !hit.collider.CompareTag("dum")) || EventSystem.current.IsPointerOverGameObject() || grabbing;
    }

    void Seminko(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(seminkoPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);

        gameObject.GetComponent<AudioSource>().resource = seminkoSound;
        gameObject.GetComponent<AudioSource>().Play();
    }

    void Voda(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(vodaPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);

        gameObject.GetComponent<AudioSource>().resource = vodaSound;
        gameObject.GetComponent<AudioSource>().Play();
    }

    void Tvor(){
        if(grabbing)
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);

        gameObject.GetComponent<AudioSource>().resource = spawnNPC;
        gameObject.GetComponent<AudioSource>().Play();

        if (hit.collider != null){ //pokud je kurzor nad objektem (země nebo voda)
            GameObject coll = hit.collider.gameObject;
            if(!coll.CompareTag("zeme") && !coll.CompareTag("voda"))
                return;
                
            Instantiate(vajickoVObjektuPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
            return;
        }
        Instantiate(vajickoPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
    }

    void Guma(){
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.zero);
        if (hit.collider != null){ //pokud je kurzor nad objektem
            GameObject coll = hit.collider.gameObject;
            //maže jen určité tagy
            if(!coll.CompareTag("zeme") && !coll.CompareTag("seminko") && !coll.CompareTag("voda") && !coll.CompareTag("clovek") && !coll.CompareTag("krava") && !coll.CompareTag("ryba") && !coll.CompareTag("krtek") && !coll.CompareTag("ptak") && !coll.CompareTag("dum") && !coll.CompareTag("auto"))
                return;

            Destroy(coll);

            gameObject.GetComponent<AudioSource>().resource = vymazatSound;
            gameObject.GetComponent<AudioSource>().Play();

            ukol.GetComponent<UkolManager>().vygumovano++; //zvětšení počtu vygumovaných objektů
        }
    }

    void Zeme(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(zemePrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);

        gameObject.GetComponent<AudioSource>().resource = hlinaSound;
        gameObject.GetComponent<AudioSource>().Play();
    }

    void Clovek(){
        if(MouseOverObject())
            return;
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(clovekPrefab, new Vector2(pos.x, pos.y), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);

        gameObject.GetComponent<AudioSource>().resource = clovekSound;
        gameObject.GetComponent<AudioSource>().Play();
    }
}
