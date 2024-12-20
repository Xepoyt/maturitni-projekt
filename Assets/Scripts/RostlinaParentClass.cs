using Unity.VisualScripting;
using UnityEngine;

public class RostlinaParentClass : MonoBehaviour
{
    public Sprite[] sprites;
    public LayerMask nebezpeci;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RaycastHit2D sirka = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), Vector2.right, transform.localScale.x);
        RaycastHit2D stred = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - transform.localScale.y * 0.5f - 0.25f), Vector2.zero);
        ////Debug.DrawLine(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), new Vector2(transform.position.x + transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), Color.red);
        if(sirka.collider != null && stred.collider == null){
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
        ////Debug.DrawLine(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), new Vector2(transform.position.x + transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), Color.red);
        ////Debug.DrawLine(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y + transform.localScale.y * 0.51f), new Vector2(transform.position.x + transform.localScale.x / 2, transform.position.y + transform.localScale.y * 0.51f), Color.red);
        if(gameObject.GetComponent<Grabbable>().drzeno) return;
    }

    public void NastavSprite(){
        gameObject.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)]; //nastaveni random spritu z pole v inspectoru
    }
    public virtual bool KontrolaZdaZasypan(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y + transform.localScale.y * 0.51f), Vector2.right, transform.localScale.x, nebezpeci);
        return hit.collider == null;
    }

    void OnCollisionEnter2D(Collision2D collision){
        if(gameObject.GetComponent<Grabbable>().drzeno) return;

        if(!KontrolaZdaZasypan()){
            Debug.Log("lavina pico");
            Destroy(gameObject);
        }
        
        if(!KontrolaZdaNaHline()){
            Debug.Log("nejsem na hline :(");
            Destroy(gameObject);
        }        
    }
    public bool KontrolaZdaNaHline(){
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x - transform.localScale.x / 2, transform.position.y - transform.localScale.y * 0.5f - 0.25f), Vector2.right, transform.localScale.x);
        if(hit.collider != null){
            return hit.collider.gameObject.CompareTag("zeme");
        }
        return false;
    }
}
