using System;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;

public class UkolManager : MonoBehaviour
{
    String[] ukoly = {
        "Vyberte hlínu z inventáře", //
        "Položte hlínu do herního pole", //
        "Položte vejce do herního pole", //
        "Zasaďte semínko do hlíny a vypěstujte strom", //
        "Vylíhněte ptáka z vejce na stromě", //
        "Vytvořte hejno ryb", 
        "Vypěstujte chaluhu", //
        "Vygumujte 5 objektů", //
        "Rozšiřte populaci dobytku pomocí posouvání času",
        "Vytvořte 2. generaci lidí",
        "Nechte lidi zasadit 10 stromů",
        "Nechte lidi postavit 5 domů",
        "Nechte lidi sestrojit 3 auta"
    };
    public TextMeshProUGUI text;
    public int ukolIndex = 0;

    public Menu menu;
    public GameObject ovladacCasu;
    public GameObject transformy;

    public bool mnozenyDobytek = false;
    public int vygumovano = 0;
    public int stromuZasazeno = 0;
    public int domuPostaveno = 0;
    public int autSestrojeno = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.text = ukoly[0] + " (" + ukolIndex + "/" + ukoly.Length + ")";

        menu = transform.parent.GetComponent<Menu>();
    }

    // Update is called once per frame
    void Update()
    {
        if(transformy.transform.childCount < 4)
            return;

        switch (ukolIndex){
            case 0:
                if (menu.zvoleno == 4) //Pokud je vybrána hlína, tak se úkol splní
                {
                    zmenUkol();
                }
                break;
            case 1:
                if(transformy.transform.GetChild(ovladacCasu.GetComponent<CestovaniCasem>().doCasu).Find("blokHliny(Clone)") != null){
                    zmenUkol();
                }
                break;
            case 2:
                if(transformy.transform.GetChild(ovladacCasu.GetComponent<CestovaniCasem>().doCasu).Find("vajicko(Clone)") != null){
                    zmenUkol();
                }
                break;
            case 3:
                if(transformy.transform.GetChild(ovladacCasu.GetComponent<CestovaniCasem>().doCasu).Find("strom(Clone)") != null){
                    zmenUkol();
                }
                break;
            case 4:
                if(transformy.transform.GetChild(ovladacCasu.GetComponent<CestovaniCasem>().doCasu).Find("ptak(Clone)") != null){
                    zmenUkol();
                }
                break;
            case 5:
                int ryby = 0;
                for(int i = 0; i < transformy.transform.GetChild(ovladacCasu.GetComponent<CestovaniCasem>().doCasu).childCount; i++){
                    if(transformy.transform.GetChild(ovladacCasu.GetComponent<CestovaniCasem>().doCasu).GetChild(i).CompareTag("ryba"))
                    {
                        ryby++;
                    }
                }
                if(ryby >= 4){ //Pokud je vytvořeno 5 ryb, tak se úkol splní
                    zmenUkol();
                }
                break;
            case 6:
                if(transformy.transform.GetChild(ovladacCasu.GetComponent<CestovaniCasem>().doCasu).Find("chaluha(Clone)") != null){
                    zmenUkol();
                }
                break;
            case 7:
                if(vygumovano >= 5){ //Pokud je vygumováno 5 objektů, tak se úkol splní
                    zmenUkol();
                }
                break;
            case 8:
                if(mnozenyDobytek){ 
                    zmenUkol();
                }
                break;
            case 9:
                if(ovladacCasu.GetComponent<CestovaniCasem>().momentalniVyvojLidstva > 0){ //Pokud je vývoj lidstva větší než 0, tak se úkol splní
                    zmenUkol();
                }
                break;
            case 10:
                if(stromuZasazeno >= 10){ //Pokud je zasazeno 10 stromů, tak se úkol splní
                    zmenUkol();
                }
                break;
            case 11:
                if(domuPostaveno >= 5){ //Pokud je postaveno 5 domů, tak se úkol splní
                    zmenUkol();
                }
                break;
            case 12:
                if(autSestrojeno >= 3){ //Pokud je sestrojeno 3 aut, tak se úkol splní
                    zmenUkol();
                }
                break;
            default:
                break;
                
        }
    }

    public void zmenUkol(){
        if (ukolIndex < ukoly.Length - 1)
        {
            ukolIndex++;
            text.text = ukoly[ukolIndex] + " (" + ukolIndex + "/" + ukoly.Length + ")";
        }
        else
        {
            text.text = "";
        }
    }
}
