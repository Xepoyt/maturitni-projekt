using UnityEngine;

public class ZemeCollision : MonoBehaviour
{
    public GameObject zemePrefab;
    public bool colide = false;
    public Vector3 size;
    public Vector3 pos;
    public float velikostVektoruDolu = 1;
    public float velikostVektoruStrany = 1;

    void Start(){
        size = transform.localScale;
        pos = transform.position;
        colide = false;
    }

    void Update(){
        pos = transform.position;
        size = transform.localScale;

        Vector2 rayPos = new Vector2(pos.x, pos.y - (size.y / 2f));
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.down, (0.1f));

        Vector2 newpos = new Vector2(pos.x, pos.y - (size.y / 2f) + 0.1f);
        Debug.DrawLine(rayPos, newpos, Color.red);

        if (hit.collider != null){
            if(colide)
                return;

            Vector2 rayPosL = new Vector2(pos.x - 2f, pos.y);
            RaycastHit2D rayCollL = Physics2D.Raycast(rayPosL, Vector2.left, (size.x / 2f));

            newpos = new Vector2(pos.x + Vector2.left.x * size.x, pos.y);
            Debug.DrawLine(rayPosL, newpos, Color.green);


            /*Vector2 rayPosR = new Vector2(pos.x + (size.x / 2), pos.y);
            RaycastHit2D rayCollR = Physics2D.Raycast(rayPosR, Vector2.right, 0.25f * velikostVektoru);

            newpos = new Vector2(pos.x + Vector2.right.x * 0.5f * velikostVektoru, pos.y);
            Debug.DrawLine(rayPosR, newpos, Color.green);*/

            float dir = 0;
            Vector3 size2 = new Vector3(0, 0, 0);
            Vector3 pos2 = new Vector3(0, 0, 0);

            if (rayCollL.collider != null && rayCollL.collider.gameObject.tag == "zeme"){
                colide = true;
                rayCollL.collider.gameObject.GetComponent<ZemeCollision>().colide = true;
                dir = -1;
                size2 = rayCollL.collider.gameObject.GetComponent<ZemeCollision>().size;
                pos2 = rayCollL.collider.gameObject.GetComponent<ZemeCollision>().pos;

                dir *= size2.x;

                zemePrefab.transform.position = new Vector3(0, 0, 0);

                Transform squareChild = zemePrefab.transform.Find("Square");
                squareChild.localScale = new Vector3(size.x + size2.x, size.y, 1);
                squareChild.position = new Vector3(pos.x + (dir / 2), pos.y, 0);

                squareChild.GetComponent<BoxCollider2D>().size = new Vector2(1 + (1 / (squareChild.localScale.x / squareChild.localScale.y)), 0.1f);

                Instantiate(zemePrefab, new Vector3(0, 0, 0), Quaternion.identity);

                Destroy(rayCollL.collider.transform.parent.gameObject);
                Destroy(this.transform.parent.gameObject);
            }

            /*if(rayCollR.collider != null && rayCollR.collider.gameObject.tag == "zeme"){
                colide = true;
                rayCollL.collider.gameObject.GetComponent<ZemeCollision>().colide = true;
                dir = 1;
                size2 = rayCollR.collider.gameObject.GetComponent<ZemeCollision>().size;
                pos2 = rayCollR.collider.gameObject.GetComponent<ZemeCollision>().pos;
                Destroy(rayCollR.collider.transform.parent.gameObject);
            }*/
        }
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if(colide)
            return;


        if (collider.gameObject.tag == "zeme")
        {
            var direction = transform.InverseTransformPoint(collider.transform.position);

            if(direction.y > 0.5 || direction.y < -0.5)
                return;
            
            collider.gameObject.GetComponent<ZemeCollision>().colide = true;
            colide = true;

            Vector3 size2 = collider.gameObject.GetComponent<ZemeCollision>().size;
            Vector3 pos2 = collider.gameObject.GetComponent<ZemeCollision>().pos;

            Vector3 currpos = pos;
            float posuvnik = size2.x;
            if(size2.x > size.x || (size2.x == size.x && pos2.y < pos.y)){
                currpos = pos2;
                posuvnik = size.x;
            }
            else{
                posuvnik *= -1;
            }
            if(direction.x > 0)
                posuvnik *= -1;

            zemePrefab.transform.position = new Vector3(0, 0, 0);

            Transform squareChild = zemePrefab.transform.Find("Square");
            squareChild.localScale = new Vector3(size.x + size2.x, size.y, 1);
            squareChild.position = new Vector3(currpos.x + (posuvnik / 2), currpos.y, 0);

            squareChild.GetComponent<BoxCollider2D>().size = new Vector2(1 + (1 / (squareChild.localScale.x / squareChild.localScale.y)), 0.1f);

            Instantiate(zemePrefab, new Vector3(0, 0, 0), Quaternion.identity);

            Destroy(collider.transform.parent.gameObject);
            Destroy(this.transform.parent.gameObject);
        }
    }
}
