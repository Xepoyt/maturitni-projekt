using UnityEngine;

public class RybaNPC : NPCParentClass
{
    public LayerMask voda;

    public override Vector2 ZpracujCil()
    {
        Vector2 bod = new Vector2(cil.x, cil.y - 6);
        
        return bod;
    }

    public override void PohybKCili()
    {
        Vector2 bod = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime);
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.75f, nebezpeci);
        if(hit != null){ //zkontroluje, zda se na nové pozici nachází překážka 
            prekazka = true;
            return;
        }

        Collider2D hitVoda = Physics2D.OverlapCircle(bod, 0.125f, voda);
        if(hitVoda == null){ //zkontroluje, zda je v novém bodě voda
            prekazka = true;
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime); //posun k cíli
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
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.25f, nebezpeci); //pokud je v daném rozsahu nebezpečí
        Collider2D hitVoda = Physics2D.OverlapCircle(bod, 0.125f, voda); //pokud je v daném rozsahu voda

        return hit == null && hitVoda != null;
    }

    public override void PrehrajZvuk(){}
}
