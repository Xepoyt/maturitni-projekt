using UnityEngine;
using UnityEditor.Animations;

public class KrtekNPC : NPCParentClass
{
    ////public Sprite[] sprites;
    public AnimatorController[] animators;
    public LayerMask zeme;
    public override Vector2 ZpracujCil()
    {
        Vector2 bod = new Vector2(cil.x, cil.y - 6);
        ////Vector2 bod = cil;
        return bod;
    }

    public override bool KontrolaZdaVCili()
    {
        return (Vector2)transform.position == zpracovanyCil;
    }

    public override void NastavSprite()
    {
        ////gameObject.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)]; //nastaveni random spritu z pole v inspectoru
        gameObject.GetComponent<Animator>().runtimeAnimatorController = animators[Random.Range(0, animators.Length)]; //nastaveni random animatoru z pole v inspectoru
    }

    public override void PohybKCili()
    {
        Vector2 bod = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * 50 * Time.deltaTime);
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.75f, nebezpeci);
        if(hit != null){
            Debug.Log("prekazka");
            prekazka = true;
            return;
        }

        Collider2D hitZeme = Physics2D.OverlapCircle(bod, 0.125f, zeme);
        if(hitZeme == null){
            Debug.Log("vzduch");
            prekazka = true;
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime);
    }

    public override bool KontrolaZdaNazivu()
    {
        Vector2 bod = transform.position;
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.25f, nebezpeci);
        Collider2D hitZeme = Physics2D.OverlapCircle(bod, 0.5f, zeme);
        ////Debug.Log(hitZeme != null);

        return hit == null && hitZeme != null;
    }
}
