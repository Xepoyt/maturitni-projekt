using UnityEngine;
using UnityEngine.EventSystems;

public class Grabbable : MonoBehaviour
{
    public bool drzeno = false;
    public bool tedChyceno = false;
    public bool tedPusteno = false;
    public GameObject kamera;

    void Start(){
        kamera = GameObject.Find("Main Camera"); //plnění proměnné kamera
    }

    void Update()
    {
        if(tedChyceno) tedChyceno = false;
        if(tedPusteno) tedPusteno = false;

        if(MouseOverObject() && Input.GetMouseButtonDown(0)){ //pokud je kurzor nad objektem
            drzeno = true;
            kamera.GetComponent<Pokladani>().grabbing = true;
            Debug.Log("čap - " + gameObject);

            tedChyceno = true;
        }

        if(drzeno){ //pokud je objekt držen
            transform.position = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);

            if(Input.GetMouseButtonUp(0)){ //pokud uživatel objekt pustí
                drzeno = false;
                kamera.GetComponent<Pokladani>().grabbing = false;

                tedPusteno = true;
            }
        }

        if(tedChyceno){
            gameObject.GetComponent<Collider2D>().enabled = false;
        }
        if(tedPusteno){
            gameObject.GetComponent<Collider2D>().enabled = true;
        }
    }
    
    
    private bool MouseOverObject(){
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //převádí pozici kurzoru na světové souřadnice

        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero); //Vysílá paprsek na zjištění objektu pod myší.

        return hit.transform == transform;
    }
}
