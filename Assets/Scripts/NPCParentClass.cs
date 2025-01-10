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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rychlost = Random.Range(rychlostMinMax.x, rychlostMinMax.y);
        NastavSprite();
    }

    // Update is called once per frame
    void Update()
    {
        if(gameObject.GetComponent<Grabbable>().drzeno) return;

        if(KontrolaZdaVCili() || prekazka){
            prekazka = false;
            cil = VybratCil();
            zpracovanyCil = ZpracujCil();
        }
        else{
            PohybKCili();
        }

        if(!KontrolaZdaNazivu()){
            Destroy(gameObject);
            Debug.Log("smrt");
        }

        Otaceni();
    }

    public Vector2 VybratCil(){
        return new Vector2(Random.Range(-75, 75), Random.Range(-5.5f, 8.5f));
    }
    public void Otaceni(){
        if(zpracovanyCil.x < transform.position.x){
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
        Collider2D hit = Physics2D.OverlapCircle(bod, 0.25f, nebezpeci);

        return hit == null;
    }
    public abstract void NastavSprite();
}
