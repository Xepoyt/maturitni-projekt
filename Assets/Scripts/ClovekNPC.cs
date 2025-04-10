using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Audio;
using NUnit.Framework;

public class ClovekNPC : SuchozemecNPC
{
    private RuntimeAnimatorController[][] animators;
    public RuntimeAnimatorController[] animatorsPravek;
    public RuntimeAnimatorController[] animatorsStredovek;
    public RuntimeAnimatorController[] animatorsStoletiPary;
    public RuntimeAnimatorController[] animatorsSoucasnost;
    public GameObject ovladacCasu;
    int vyvojCloveka;
    int puvodniVyvojCloveka = 0;

    public override void NastavSprite(){
        ovladacCasu = GameObject.Find("ovladacCasu"); //naplňuje proměnnou ovladacCasu
        vyvojCloveka = ovladacCasu.GetComponent<CestovaniCasem>().momentalniVyvojLidstva; //získání aktuálního vývoje lidstva z ovladace casu

        animators = new RuntimeAnimatorController[][]{animatorsPravek, animatorsStredovek, animatorsStoletiPary, animatorsSoucasnost}; //naplnění proměnné animators
        gameObject.GetComponent<Animator>().runtimeAnimatorController = animators[vyvojCloveka][Random.Range(0, animators[vyvojCloveka].Length)]; //nastaveni random spritu z pole v inspectoru + vyber pole podle obdobi
    }

    public override void Update()
    {
        base.Update();

        if(vyvojCloveka != puvodniVyvojCloveka){ //pokud se vyvoj cloveka zmenil, nastavi se novy sprite
            NastavSprite();
            puvodniVyvojCloveka = vyvojCloveka; //nastavení původního vývoje lidstva na aktuální vývoj lidstva
        }
    }
}
