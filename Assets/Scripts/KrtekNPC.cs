using UnityEngine;
using UnityEditor.Animations;

public class KrtekNPC : NPCParentClass
{
    public AnimatorController[] animators;
    public LayerMask zeme;

    public override Vector2 ZpracujCil(){
        Vector2 bod = new Vector2(cil.x, cil.y - 6);
        return bod;
    }

    public override bool KontrolaZdaVCili(){
        return (Vector2)transform.position == zpracovanyCil;
    }

    public override void NastavSprite(){
        gameObject.GetComponent<Animator>().runtimeAnimatorController = animators[Random.Range(0, animators.Length)]; //nastaveni random animatoru z pole v inspectoru
    }

    public override void PohybKCili(){
        Vector2 bod = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * 50 * Time.deltaTime);
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.75f, nebezpeci);
        if(hit != null){ //naražení na překážku
            prekazka = true;
            return;
        }

        Collider2D hitZeme = Physics2D.OverlapCircle(bod, 0.125f, zeme);
        if(hitZeme == null){ //naražení na vzduch
            prekazka = true;
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime);
    }

    public override bool KontrolaZdaNazivu(){
        Vector2 bod = transform.position;
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.25f, nebezpeci); //kontroluje, jestli je v určitém okruhu nebezpečí
        Collider2D hitZeme = Physics2D.OverlapCircle(bod, 0.5f, zeme); //kontroluje, jestli je v určitém okruhu země

        return hit == null && hitZeme != null;
    }

    public override void PrehrajZvuk(){}
}
