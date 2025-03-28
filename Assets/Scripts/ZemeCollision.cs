using UnityEngine;
using System.Collections;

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

    void Start(){
        //naplnění proměnných
        size = transform.localScale;
        pos = transform.position;
        onGround = false;
        size2 = new Vector3(0, 0, 0);
        pos2 = new Vector3(0, 0, 0);
    }

    void Update(){
        pos = transform.position;
        size = gameObject.GetComponent<SpriteRenderer>().size; //načítá velikost ze spritu, aby se správně opakovala textura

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

        //Modrý raycast na pravé straně kontrolující, jestli není roh ve vzduchu
        Vector2 rayPosRight = new Vector2(pos.x + (size.x / 4f), pos.y - (size.y / 4f) - 0.1f);
        RaycastHit2D hitRight = Physics2D.Raycast(rayPosRight, Vector2.left, odStrany * size.x);

        Vector2 newposRight = new Vector2(rayPosRight.x - odStrany * size.x, rayPosRight.y);
        Debug.DrawLine(rayPosRight, newposRight, Color.blue);

        if (hit.collider != null){  //pokud je něco pod objektem
            if(hitLeft.collider == null || hitRight.collider == null){  //pokud je jedna nebo druhá strana ve vzduchu
                size2 = hit.collider.gameObject.GetComponent<ZemeCollision>().size; //načtení velikosti objektu pod blokem
                pos2 = hit.collider.gameObject.GetComponent<ZemeCollision>().pos; //načtení pozice objektu pod blokem

                if(hitLeft.collider == null)
                    this.transform.position = new Vector3(pos2.x - (size2.x / 4f) - (size.x / 4f), pos2.y, 0);    //přemístění vlevo od objektu pod blokem
                else this.transform.position = new Vector3(pos2.x + (size2.x / 4f) + (size.x / 4f), pos2.y, 0);   //přemístění vpravo od objektu pod blokem
                return;
            }

            onGround = true;

            Vector2 rayPosL = new Vector2(pos.x - (size.x / 4f) - 0.1f, pos.y);
            RaycastHit2D rayCollL = Physics2D.Raycast(rayPosL, Vector2.left, velikostVektoruStrany);    //raycast pro kontrolu blízkosti jiného bloku

            newpos = new Vector2(rayPosL.x - velikostVektoruStrany, pos.y);
            Debug.DrawLine(rayPosL, newpos, Color.green);

            if (rayCollL.collider != null && rayCollL.collider.gameObject.tag == "zeme"){   //pokud je jiný blok v blízkosti
                if(!rayCollL.collider.gameObject.GetComponent<ZemeCollision>().onGround)
                    return;

                size2 = rayCollL.collider.gameObject.GetComponent<ZemeCollision>().size;
                pos2 = rayCollL.collider.gameObject.GetComponent<ZemeCollision>().pos;

                float lowerY = (pos.y < pos2.y)?pos.y:pos2.y;   //proměnná pro vyrovnání neshod Unity fyziky

                zemePrefab.transform.position = new Vector3(0, 0, 0);

                Transform squareChild = zemePrefab.transform.Find("Square");
                squareChild.gameObject.GetComponent<SpriteRenderer>().size = new Vector2(size.x + size2.x, size.y); //nastavení velikosti nového bloku
                squareChild.position = new Vector3(pos.x - (size2.x / 4f), lowerY, 0); //nastavení pozice nového bloku
                squareChild.eulerAngles = Vector3.forward * 0;

                Instantiate(zemePrefab, new Vector3(0, 0, 0), Quaternion.identity, this.transform.parent.parent);   //vytvoření nového jednoho bloku místo dvou blízkých

                Destroy(rayCollL.collider.transform.parent.gameObject); //zničení původních dvou blízkých bloků
                Destroy(this.transform.parent.gameObject);
            }
        }
        else{
            onGround = false;
        }
    }
}
