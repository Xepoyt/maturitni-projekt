using UnityEngine;
using UnityEditor.Animations;

public class PtakNPC : NPCParentClass
{
    public AnimatorController[] animators;

    public override Vector2 ZpracujCil()
    {
        Vector2 bod = cil;

        return bod;
    }

    public override void PohybKCili()
    {
        Vector2 bod = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime);
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.5f, nebezpeci); //kontroluje nebezpeci v okruhu
        if(hit != null){
            prekazka = true;
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime); //přesouvá se k cíli
    }

    public override bool KontrolaZdaVCili()
    {
        return (Vector2)transform.position == zpracovanyCil;
    }

    public override void NastavSprite()
    {
        gameObject.GetComponent<Animator>().runtimeAnimatorController = animators[Random.Range(0, animators.Length)]; //nastaveni random animatoru z pole v inspectoru
    }
}
