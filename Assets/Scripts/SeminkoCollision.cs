using UnityEngine;

public class SeminkoCollision : MonoBehaviour
{
    public GameObject kamera;
    public GameObject transformy;
    public GameObject sliderCasu;
    public int herniObdobi;
    public GameObject stromPrefab;
    public GameObject chaluhaPrefab;

    public Sprite[] sprites;
    public float odStrany = 0.1f;
    public bool roste = false;
    public LayerMask nebezpeci;
    public LayerMask voda;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kamera = GameObject.Find("Main Camera");
        sliderCasu = kamera.GetComponent<Pokladani>().sliderCasu;
        transformy = kamera.GetComponent<Pokladani>().transformy;
        herniObdobi = kamera.GetComponent<Pokladani>().herniObdobi;
        stromPrefab = kamera.GetComponent<Pokladani>().stromPrefab;
        chaluhaPrefab = kamera.GetComponent<Pokladani>().chaluhaPrefab;

        gameObject.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)]; //nastaveni random spritu z pole v inspectoru
    }

    // Update is called once per frame
    void Update()
    {
        if(gameObject.GetComponent<Grabbable>().drzeno) return;
        ////Debug.DrawLine(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y + 0.25f), new Vector2(transform.position.x + transform.localScale.x / 2, transform.position.y + 0.25f), Color.blue);

        //TODO: zaridit aby se kontrola neprovadela kazdy update (kvuli vykonu)
        Kontrola();

        //po 10s od zasazeni znicit seminko, spawnout strom
        //TODO: seminko pod vodou -> ?chaluha?
        if(transform.hasChanged && !roste){
            Debug.Log("rostu");
            roste = true;
            Invoke("Rust", 10);
        }
    }

    void OnCollisionEnter2D(Collision2D col){
        Debug.Log("kolize");

        if(!col.gameObject.CompareTag("zeme")){ //pokud se seminko dotkne neco jineho nez zeme
            Debug.Log("niceni");
            Destroy(gameObject);
            return;
        }
    }

    void Kontrola(){
        Vector3 pos = transform.position;
        Vector3 size = transform.localScale;
        RaycastHit2D vrsek = Physics2D.Raycast(new Vector2(pos.x - 0.15f, pos.y + 0.6f), Vector2.right, 0.15f, nebezpeci); //raycast nad seminkem
        Debug.DrawLine(new Vector2(pos.x - 0.15f, pos.y + 0.6f), new Vector2(pos.x + 0.15f, pos.y + 0.6f), Color.magenta); //vykresleni raycastu ve scene

        while(vrsek.collider != null){
            Debug.Log(vrsek.collider);
            Debug.Log("niceni kvuli zasypani");
            Destroy(gameObject);
            return;
        }


        //*tomasovo kod zkopirovanej z ZemeCollision.cs

        Vector2 rayPos = new Vector2(pos.x - (size.x / 2f), pos.y - (size.y / 2f) - 0.05f);    //startovní pozice raycastu 
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.right, size.x);                   //vytváření raycastu

        Vector2 newpos = new Vector2(rayPos.x + size.x, rayPos.y);              //pozice pro čáru
        Debug.DrawLine(rayPos, newpos, Color.red);                              //čára


        //Modrý raycast na levé straně kontrolující, jestli není roh ve vzduchu
        Vector2 rayPosLeft = new Vector2(pos.x - (size.x / 2f), pos.y - (size.y / 2f) - 0.1f);
        RaycastHit2D hitLeft = Physics2D.Raycast(rayPosLeft, Vector2.right, odStrany);

        Vector2 newposLeft = new Vector2(rayPosLeft.x + odStrany, rayPosLeft.y);
        Debug.DrawLine(rayPosLeft, newposLeft, Color.blue);

        //Druhý modrý raycast na pravé straně
        Vector2 rayPosRight = new Vector2(pos.x + (size.x / 2f), pos.y - (size.y / 2f) - 0.1f);
        RaycastHit2D hitRight = Physics2D.Raycast(rayPosRight, Vector2.left, odStrany);

        Vector2 newposRight = new Vector2(rayPosRight.x - odStrany, rayPosRight.y);
        Debug.DrawLine(rayPosRight, newposRight, Color.blue);

        if (hit.collider != null){  //pokud je něco pod objektem
            if(hitLeft.collider == null || hitRight.collider == null){  //pokud je jedna nebo druhá strana ve vzduchu
                //* tady zacinaji moje upravy
                Vector3 pos2 = hit.collider.gameObject.GetComponent<ZemeCollision>().pos;

                if(hitLeft.collider == null)
                    transform.position = new Vector3(pos2.x - (size.x * 1.5f), pos2.y, 0);    //přemístění vedle spodního blocku
                else transform.position = new Vector3(pos2.x + (size.x * 1.5f), pos2.y, 0);
            }
        }
    }

    void Rust(){

        //v - pokud je seminko pod vodou
        RaycastHit2D podVodou = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y + 0.25f), Vector2.right, transform.localScale.x, voda);
        if(podVodou.collider != null){
            RaycastHit2D hloubka = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y + 1.58f), Vector2.right, transform.localScale.x, voda);
            if(hloubka.collider != null){
                Instantiate(chaluhaPrefab, new Vector3(transform.position.x, transform.position.y + 0.58f, transform.position.z), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
            }
            else{ //voda neni dost hluboka aby se vesla chaluha
                Destroy(gameObject);
            }
        }

        //v - pokud neni
        else Instantiate(stromPrefab, new Vector3(transform.position.x, transform.position.y + 1.58f, transform.position.z), Quaternion.identity, transformy.transform.GetChild(herniObdobi).transform);
        
        Destroy(gameObject);
    }
}
