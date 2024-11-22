using UnityEngine;

public class ZemeCollision : MonoBehaviour
{
    public GameObject zemePrefab;
    public bool colide = false;
    public Vector3 size;
    public Vector3 pos;

    void Start(){
        size = transform.localScale;
        pos = transform.position;
        colide = false;
    }

    void Update(){
        pos = transform.position;

        Vector2 rayPos = new Vector2(transform.position.x, transform.position.y - (transform.localScale.y / 2));
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.down, 0.25f);

        Vector2 newpos = new Vector2(transform.position.x, transform.position.y + Vector2.down.y * 0.5f);
        Debug.DrawLine(rayPos, newpos, Color.red);

        if (hit.collider != null){
            if(colide)
                return;

            Vector2 rayPosL = new Vector2(transform.position.x - (transform.localScale.x / 2), transform.position.y);
            RaycastHit2D rayCollL = Physics2D.Raycast(rayPos, Vector2.left, transform.localScale.x);

            newpos = new Vector2(transform.position.x + Vector2.left.x * (transform.localScale.x / 2), transform.position.y);
            Debug.DrawLine(rayPosL, newpos, Color.green);

            /*if (rayCollL.collider.gameObject.tag == "zeme"){
                Debug.Log("negr");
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
