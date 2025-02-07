using UnityEngine;

public class RybaNPC : NPCParentClass
{
    public LayerMask voda;
    public override Vector2 ZpracujCil()
    {
        ////RaycastHit2D hit;
        Vector2 bod = new Vector2(cil.x, cil.y - 6);
        
        /*
        //do{
        //    bod = VybratCil();
        //    hit = Physics2D.Raycast(bod, Vector2.zero);
        //}while((hit.collider == null)?true:(!hit.collider.gameObject.CompareTag("voda")));
        */

        ////Debug.Log(bod);

        return bod;
    }

    public override void PohybKCili()
    {
        Vector2 bod = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime);
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.75f, nebezpeci);
        if(hit != null){
            Debug.Log("prekazka");
            prekazka = true;
            return;
        }

        Collider2D hitVoda = Physics2D.OverlapCircle(bod, 0.125f, voda);
        if(hitVoda == null){
            Debug.Log("sucho");
            prekazka = true;
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime);
    }

    public override bool KontrolaZdaVCili()
    {
        return (Vector2)transform.position == zpracovanyCil;
    }

    public override void NastavSprite()
    {
        gameObject.GetComponent<SpriteRenderer>().color = Color.HSVToRGB(Random.Range(0f, 1f), 0.5f, 1f);
    }

    
    public override bool KontrolaZdaNazivu()
    {
        Vector2 bod = transform.position;
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.25f, nebezpeci);
        Collider2D hitVoda = Physics2D.OverlapCircle(bod, 0.125f, voda);
        ////Debug.Log(hitVoda != null);

        return hit == null && hitVoda != null;
    }
}
