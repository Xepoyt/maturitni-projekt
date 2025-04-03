using UnityEngine;
using UnityEngine.Audio;

public class ClovekNPC : SuchozemecNPC
{
    private Sprite[][] sprites;
    public Sprite[] spritesPravek;
    public Sprite[] spritesStredovek;
    public Sprite[] spritesStoletiPary;
    public Sprite[] spritesSoucasnost;
    public GameObject sliderCasu;
    public AudioResource clovekSound;

    void Start()
    {
        gameObject.GetComponent<AudioSource>().resource = clovekSound;
        gameObject.GetComponent<AudioSource>().Play();
    }

    public override void NastavSprite(){
        sliderCasu = GameObject.Find("Slider"); //naplnění proměnné sliderCasu

        sprites = new Sprite[][]{spritesPravek, spritesStredovek, spritesStoletiPary, spritesSoucasnost}; //naplnění proměnné sprites
        gameObject.GetComponent<SpriteRenderer>().sprite = sprites[sliderCasu.GetComponent<SliderCasu>().casStartu][Random.Range(0, sprites[sliderCasu.GetComponent<SliderCasu>().casStartu].Length)]; //nastaveni random spritu z pole v inspectoru + vyber pole podle obdobi
    }
}
