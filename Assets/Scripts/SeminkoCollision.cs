using UnityEngine;

public class SeminkoCollision : MonoBehaviour
{
    public Sprite[] sprites;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)]; //nastaveni random spritu z pole v inspectoru
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnCollisionEnter2D(Collision2D col){
        Debug.Log("kolize");

        if(!col.gameObject.CompareTag("zeme")){
            Debug.Log("niceni");
            Destroy(gameObject);
            return;
        }

        Vector3 pos = transform.position;
        //TODO posunout raycast a collider spravne podle spritu seminka
        RaycastHit2D vrsek = Physics2D.Raycast(new Vector2(pos.x - 0.15f, pos.y), Vector2.right, 0.15f); //raycast nad seminkem
        Debug.DrawLine(new Vector2(pos.x - 0.15f, pos.y), new Vector2(pos.x + 0.15f, pos.y), Color.green); //vykresleni raycastu ve scene

        if(vrsek.collider != null){
            Debug.Log("niceni kvuli zasypani");
            Destroy(gameObject);
            return;
        }
    }
}
