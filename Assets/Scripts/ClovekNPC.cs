using UnityEngine;
using UnityEngine.Audio;
using UnityEditor.Animations;
using NUnit.Framework;

public class ClovekNPC : SuchozemecNPC
{
    private AnimatorController[][] animators;
    public AnimatorController[] animatorsPravek;
    public AnimatorController[] animatorsStredovek;
    public AnimatorController[] animatorsStoletiPary;
    public AnimatorController[] animatorsSoucasnost;
    public GameObject ovladacCasu;
    int vyvojCloveka;
    int puvodniVyvojCloveka = 0;

    public override void NastavSprite(){
        ovladacCasu = GameObject.Find("ovladacCasu"); //naplňuje proměnnou ovladacCasu
        Debug.Log("Vyvoj cloveka: " + vyvojCloveka); //debugování aktuálního vývoje lidstva

        animators = new AnimatorController[][]{animatorsPravek, animatorsStredovek, animatorsStoletiPary, animatorsSoucasnost}; //naplnění proměnné animators
        gameObject.GetComponent<Animator>().runtimeAnimatorController = animators[vyvojCloveka][Random.Range(0, animators[vyvojCloveka].Length)]; //nastaveni random spritu z pole v inspectoru + vyber pole podle obdobi
    }

    public override void Update()
    {
        base.Update();
        vyvojCloveka = ovladacCasu.GetComponent<CestovaniCasem>().momentalniVyvojLidstva; //získání aktuálního vývoje lidstva z ovladace casu

        if(vyvojCloveka != puvodniVyvojCloveka){ //pokud se vyvoj cloveka zmenil, nastavi se novy sprite
            NastavSprite();
            puvodniVyvojCloveka = vyvojCloveka; //nastavení původního vývoje lidstva na aktuální vývoj lidstva
        }
    }
}
