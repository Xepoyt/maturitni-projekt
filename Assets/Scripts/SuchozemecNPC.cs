using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Audio;

public class SuchozemecNPC : NPCParentClass
{
    public AnimatorController[] animators;
    public float maxVyskaSchodu = 1;
    public float minDelkaSchodu = 0.2f;
    public float delkaTvora = 1;
    public float vyskaTvora = 1;

    public override bool KontrolaZdaVCili()
    {
        return transform.position.x == cil.x;
    }

    public override void NastavSprite()
    {
        //nastaveni náhodného animatoru z pole v inspectoru
        gameObject.GetComponent<Animator>().runtimeAnimatorController = animators[Random.Range(0, animators.Length)];
    }

    public override void PohybKCili()
    {
        //detekce překážky před NPC
        RaycastHit2D hit;
        //detekce malé překážky před NPC
        RaycastHit2D hitSchod;
        Vector2 bod = Vector2.MoveTowards(transform.position, new Vector2(zpracovanyCil.x, transform.position.y), rychlost * Time.deltaTime);
        bod.y -= vyskaTvora;

        //kontrola zda je pred npc prekazka
        if(bod.x > transform.position.x){ //pokud jde NPC do prava
            hit = Physics2D.Raycast(new Vector2(bod.x + delkaTvora, bod.y), Vector2.right, 0.25f, nebezpeci);
            hitSchod = Physics2D.Raycast(new Vector2(bod.x + delkaTvora, bod.y), Vector2.right, 0.1f, nebezpeci);
            Debug.DrawLine(new Vector2(bod.x + delkaTvora, bod.y), new Vector2(bod.x + delkaTvora + 0.25f, bod.y), Color.green);
            Debug.DrawLine(new Vector2(bod.x + delkaTvora, bod.y), new Vector2(bod.x + delkaTvora + 0.1f, bod.y), Color.red);
        }
        else{ //pokud jde NPC do leva
            hit = Physics2D.Raycast(new Vector2(bod.x - delkaTvora, bod.y), Vector2.left, 0.25f, nebezpeci);
            hitSchod = Physics2D.Raycast(new Vector2(bod.x - delkaTvora, bod.y), Vector2.left, 0.1f, nebezpeci);
            Debug.DrawLine(new Vector2(bod.x - delkaTvora, bod.y), new Vector2(bod.x - delkaTvora - 0.25f, bod.y), Color.green);
            Debug.DrawLine(new Vector2(bod.x - delkaTvora, bod.y), new Vector2(bod.x - delkaTvora - 0.1f, bod.y), Color.red);
        }

        //kontrola zda je prekazka vystoupatelny schod
        if(hit.collider != null){
            RaycastHit2D vodorovno = Physics2D.Raycast(new Vector2(bod.x - minDelkaSchodu - delkaTvora, bod.y + (1.5f * maxVyskaSchodu)), Vector2.right, 2*minDelkaSchodu + 2*delkaTvora, nebezpeci);
            Debug.DrawLine(new Vector2(bod.x - minDelkaSchodu - delkaTvora, bod.y + (1.5f * maxVyskaSchodu)), new Vector2(bod.x + minDelkaSchodu + delkaTvora, bod.y + (1.5f * maxVyskaSchodu)), Color.cyan);
            if(vodorovno.collider != null){
                if(vodorovno.collider.gameObject.CompareTag("zeme")){
                    prekazka = true;
                    return;
                }
            }
            if(hitSchod.collider != null) bod.y += maxVyskaSchodu;
        }
        transform.position = new Vector3(bod.x, bod.y + vyskaTvora, transform.position.z);
    }

    public override Vector2 ZpracujCil()
    {
        return cil;
    }

    public override void Update()
    {
        base.Update(); //zavolání Update z rodičovské třídy
    }
}
