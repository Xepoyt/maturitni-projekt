using UnityEngine;
using UnityEditor.Animations;

public class PtakNPC : NPCParentClass
{
    
    ////public Sprite[] sprites;
    public AnimatorController[] animators;
    public override Vector2 ZpracujCil()
    {
        ////RaycastHit2D hit;
        Vector2 bod = cil;

        //(!hit.collider.gameObject.CompareTag("zeme") && !hit.collider.gameObject.CompareTag("voda")) - uzitecna podminka
        /*
        //do{
        //    hit = Physics2D.Raycast(bod, Vector2.zero);
        //    bod.y += 0.5f;
        //}while((hit.collider == null)?false:(hit.collider.gameObject.CompareTag("zeme") || hit.collider.gameObject.CompareTag("voda")));
        */

        //Debug.Log(bod);

        return bod;
    }

    public override void PohybKCili()
    {
        Vector2 bod = Vector2.MoveTowards(transform.position, zpracovanyCil, rychlost * Time.deltaTime);
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.5f, nebezpeci);
        if(hit != null){
            Debug.Log("prekazka");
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
        ////gameObject.GetComponent<SpriteRenderer>().sprite = sprites[Random.Range(0, sprites.Length)]; //nastaveni random spritu z pole v inspectoru
        gameObject.GetComponent<Animator>().runtimeAnimatorController = animators[Random.Range(0, animators.Length)]; //nastaveni random animatoru z pole v inspectoru
    }
}
