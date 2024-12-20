using UnityEngine;

public class RostlinaParentClass : MonoBehaviour
{
    public Sprite[] sprites;
    public LayerMask nebezpeci;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RaycastHit2D sirka = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.45f), Vector2.right, transform.localScale.x);
        if(sirka.collider != null){
            if(sirka.collider.gameObject.CompareTag("zeme")){ //rostlina se nevejde
                Debug.Log("uhhuhhuh je to moc velky😩😩😩😩😩");
                Destroy(gameObject);
            }
        }

        NastavSprite();
    }

    // Update is called once per frame
    void Update()
    {
        if(gameObject.GetComponent<Grabbable>().drzeno) return;
        if(!KontrolaZdaZasypan()){
            Debug.Log("lavina pico");
            Destroy(gameObject);
        }
    }

    public void NastavSprite(){
        gameObject.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)]; //nastaveni random spritu z pole v inspectoru
    }
    public virtual bool KontrolaZdaZasypan(){
        RaycastHit2D zasypani = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y), Vector2.right, transform.localScale.x, nebezpeci);
        return (zasypani.collider == null);
    }
}
