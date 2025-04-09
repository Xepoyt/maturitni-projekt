using UnityEngine;
using UnityEngine.Audio;

public class ClovekNPC : SuchozemecNPC
{
    private Sprite[][] sprites;
    public Sprite[] spritesPravek;
    public Sprite[] spritesStredovek;
    public Sprite[] spritesStoletiPary;
    public Sprite[] spritesSoucasnost;
    public GameObject ovladacCasu;

    public override void NastavSprite(){
        ovladacCasu = GameObject.Find("ovladacCasu"); //naplnění proměnné sliderCasu

        sprites = new Sprite[][]{spritesPravek, spritesStredovek, spritesStoletiPary, spritesSoucasnost}; //naplnění proměnné sprites
        gameObject.GetComponent<SpriteRenderer>().sprite = sprites[ovladacCasu.GetComponent<CestovaniCasem>().momentalniVyvojLidstva][Random.Range(0, sprites[ovladacCasu.GetComponent<CestovaniCasem>().momentalniVyvojLidstva].Length)]; //nastaveni random spritu z pole v inspectoru + vyber pole podle obdobi
    }
}
