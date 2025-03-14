using UnityEngine;

public abstract class NPCParentClass : MonoBehaviour
{
    public Vector2 cil;
    public Vector2 zpracovanyCil;
    public Vector2 rychlostMinMax;
    public float rychlost;
    public bool prekazka = false;
    public int velikost = 1;
    public LayerMask nebezpeci;

    void Start()
    {
        rychlost = Random.Range(rychlostMinMax.x, rychlostMinMax.y); //náhodné nastavení aktuální rychlosti
        NastavSprite(); //získání správného vzhledu
    }

    void Update()
    {
        if(gameObject.GetComponent<Grabbable>().drzeno) return; //pokud je NPC drženo, nestane se nic

        if(KontrolaZdaVCili() || prekazka){ //pokud NPC v cíli, nastaví se nový cíl
            prekazka = false;
            cil = VybratCil();
            zpracovanyCil = ZpracujCil();
        }
        else{ //jinak jde NPC k cíli
            PohybKCili();
        }

        if(!KontrolaZdaNazivu()){ //Kontroluje zda je NPC naživu
            Destroy(gameObject);
        }

        Otaceni();
    }

    public Vector2 VybratCil(){
        return new Vector2(Random.Range(-75, 75), Random.Range(-5.5f, 8.5f)); //náhodná pozice z celé mapy
    }

    public void Otaceni(){
        if(zpracovanyCil.x < transform.position.x){ //pokud je cíl menší než pozice NPC, překlopí se NPC zrcadlově po ose x
            transform.localScale = new Vector3(-velikost, velikost, 1);
        }
        else{
            transform.localScale = new Vector3(velikost, velikost, 1);
        }
    }

    public abstract Vector2 ZpracujCil();
    public abstract void PohybKCili();
    public abstract bool KontrolaZdaVCili();

    public virtual bool KontrolaZdaNazivu(){
        Vector2 bod = transform.position;
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.25f, nebezpeci); //detekce nebezpečí na aktuální pozici

        return hit == null;
    }
    public abstract void NastavSprite();
}
