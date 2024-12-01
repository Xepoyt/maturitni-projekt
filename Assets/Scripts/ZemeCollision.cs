using UnityEngine;

public class ZemeCollision : MonoBehaviour
{
    public GameObject zemePrefab;
    public Vector3 size;
    public Vector3 pos;
    public bool onGround;
    public float velikostVektoruDolu = 1;
    public float velikostVektoruStrany = 1;

    void Start(){
        size = transform.localScale;
        pos = transform.position;
        onGround = false;
    }

    void Update(){
        pos = transform.position;
        size = transform.localScale;

        Vector2 rayPos = new Vector2(pos.x, pos.y - (size.y / 2f));
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.down, velikostVektoruDolu);

        Vector2 newpos = new Vector2(pos.x, rayPos.y - velikostVektoruDolu);
        Debug.DrawLine(rayPos, newpos, Color.red);

        /*Vector2 rayPos = new Vector2(pos.x - (size.x / 2f), pos.y - (size.y / 2f) - velikostVektoruDolu);
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.right, size.x);

        Vector2 newpos = new Vector2(rayPos.x + size.x, rayPos.y);
        Debug.DrawLine(rayPos, newpos, Color.red);*/

        if (hit.collider != null){
            onGround = true;

            Vector2 rayPosL = new Vector2(pos.x - (size.x / 2f) - 0.1f, pos.y);
            RaycastHit2D rayCollL = Physics2D.Raycast(rayPosL, Vector2.left, velikostVektoruStrany);

            newpos = new Vector2(rayPosL.x - velikostVektoruStrany, pos.y);
            Debug.DrawLine(rayPosL, newpos, Color.green);

            Vector3 size2 = new Vector3(0, 0, 0);
            Vector3 pos2 = new Vector3(0, 0, 0);

            if (rayCollL.collider != null && rayCollL.collider.gameObject.tag == "zeme"){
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
                squareChild.localScale = new Vector3(size.x + size2.x, size.y, 1);
                squareChild.position = new Vector3(pos.x - (size2.x / 2f), lowerY, 0);
                squareChild.eulerAngles = Vector3.forward * 0;

                Instantiate(zemePrefab, new Vector3(0, 0, 0), Quaternion.identity);

                Destroy(rayCollL.collider.transform.parent.gameObject);
                Destroy(this.transform.parent.gameObject);
            }
        }
        else{
            onGround = false;
        }
    }

    /*void OnTriggerEnter2D(Collider2D collider)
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
    }*/
}
