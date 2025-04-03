using UnityEngine;
using System.Collections;
using UnityEngine.Audio;

public class ZemeCollision : MonoBehaviour
{
    public GameObject zemePrefab;  
    public Vector3 size;            
    public Vector3 pos;
    public bool onGround;
    public float odStrany = 0.1f;
    public float velikostVektoruStrany = 1;
    private Vector3 size2;
    private Vector3 pos2;
    public AudioResource HlinaSound;

    void Start(){
        size = transform.localScale;
        pos = transform.position;
        onGround = false;
        size2 = new Vector3(0, 0, 0);
        pos2 = new Vector3(0, 0, 0);

        gameObject.GetComponent<AudioSource>().resource = HlinaSound;
        gameObject.GetComponent<AudioSource>().Play();
    }

    void Update(){
        pos = transform.position;
        size = gameObject.GetComponent<SpriteRenderer>().size; //*bere velikost ze spritu protoze localScale nemenim aby se spravne opakovala textura
        //! z toho plyne, ze vsude, kde se u raycastu pouziva hodnota, ktera plyne z velikosti, musi se velikost jeste navic vydelit dvema (tudiz, kde se uz predtim delila dvema, tak ctyrma)
        // ^ uprimne si nejsem jistej proc, promin, ale funguje to tak a jinak ne
        //spravoval jsem jenom bugy co jsem tu nadelal ja, na tvoje jsem nesahal

        /*Vector2 rayPos = new Vector2(pos.x, pos.y - (size.y / 2f));
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.down, velikostVektoruDolu);

        Vector2 newpos = new Vector2(pos.x, rayPos.y - velikostVektoruDolu);
        Debug.DrawLine(rayPos, newpos, Color.red);*/

        //Červený raycast kontrolující, jestli je něco pod objektem
        Vector2 rayPos = new Vector2(pos.x - (size.x / 4f), pos.y - (size.y / 4f) - 0.05f);    //startovní pozice raycastu 
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.right, size.x / 2f);                   //vytváření raycastu

        Vector2 newpos = new Vector2(rayPos.x + (size.x / 2f), rayPos.y);              //pozice pro čáru
        Debug.DrawLine(rayPos, newpos, Color.red);                              //čára


        //Modrý raycast na levé straně kontrolující, jestli není roh ve vzduchu
        Vector2 rayPosLeft = new Vector2(pos.x - (size.x / 4f), pos.y - (size.y / 4f) - 0.1f);
        RaycastHit2D hitLeft = Physics2D.Raycast(rayPosLeft, Vector2.right, odStrany * size.x);

        Vector2 newposLeft = new Vector2(rayPosLeft.x + odStrany * size.x, rayPosLeft.y);
        Debug.DrawLine(rayPosLeft, newposLeft, Color.blue);

        //Druhý modrý raycast na pravé straně
        Vector2 rayPosRight = new Vector2(pos.x + (size.x / 4f), pos.y - (size.y / 4f) - 0.1f);
        RaycastHit2D hitRight = Physics2D.Raycast(rayPosRight, Vector2.left, odStrany * size.x);

        Vector2 newposRight = new Vector2(rayPosRight.x - odStrany * size.x, rayPosRight.y);
        Debug.DrawLine(rayPosRight, newposRight, Color.blue);

        if (hit.collider != null){  //pokud je něco pod objektem
            if(hitLeft.collider == null || hitRight.collider == null){  //pokud je jedna nebo druhá strana ve vzduchu
                size2 = hit.collider.gameObject.GetComponent<ZemeCollision>().size;
                pos2 = hit.collider.gameObject.GetComponent<ZemeCollision>().pos;

                if(hitLeft.collider == null)
                    this.transform.position = new Vector3(pos2.x - (size2.x / 4f) - (size.x / 4f), pos2.y, 0);    //přemístění vedle spodního blocku
                else this.transform.position = new Vector3(pos2.x + (size2.x / 4f) + (size.x / 4f), pos2.y, 0);
                return;
            }

            onGround = true;

            Vector2 rayPosL = new Vector2(pos.x - (size.x / 4f) - 0.1f, pos.y);
            RaycastHit2D rayCollL = Physics2D.Raycast(rayPosL, Vector2.left, velikostVektoruStrany);

            newpos = new Vector2(rayPosL.x - velikostVektoruStrany, pos.y);
            Debug.DrawLine(rayPosL, newpos, Color.green);

            if (rayCollL.collider != null && rayCollL.collider.gameObject.tag == "zeme"){
                //! hází errory, dát do catche
                if(!rayCollL.collider.gameObject.GetComponent<ZemeCollision>().onGround)
                    return;

                size2 = rayCollL.collider.gameObject.GetComponent<ZemeCollision>().size;
                pos2 = rayCollL.collider.gameObject.GetComponent<ZemeCollision>().pos;

                float lowerY = pos.y;
                if(pos.y > pos2.y){
                    lowerY = pos2.y;
                }

                zemePrefab.transform.position = new Vector3(0, 0, 0);

                Transform squareChild = zemePrefab.transform.Find("Square");
                squareChild.gameObject.GetComponent<SpriteRenderer>().size = new Vector2(size.x + size2.x, size.y);
                squareChild.position = new Vector3(pos.x - (size2.x / 4f), lowerY, 0);
                squareChild.eulerAngles = Vector3.forward * 0;

                Instantiate(zemePrefab, new Vector3(0, 0, 0), Quaternion.identity, this.transform.parent.parent);

                Destroy(rayCollL.collider.transform.parent.gameObject);
                Destroy(this.transform.parent.gameObject);
            }
        }
        else{
            onGround = false;
        }

        if(onGround){ //pokud je země na zemi, změní se na statickou
            gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        }
        else{
            gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        }
    }
}
