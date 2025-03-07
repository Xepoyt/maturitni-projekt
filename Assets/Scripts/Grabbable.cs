using UnityEngine;
using UnityEngine.EventSystems;

public class Grabbable : MonoBehaviour
{
    public bool drzeno = false;
    public GameObject kamera;

    void Start(){
        kamera = GameObject.Find("Main Camera"); //plnění proměnné kamera
    }

    void Update(){
        if(MouseOverObject() && Input.GetMouseButtonDown(0)){ //pokud je kurzor nad objektem
            drzeno = true;
            kamera.GetComponent<Pokladani>().grabbing = true;
        }

        if(drzeno){ //pokud je objekt držen
            transform.position = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);

            if(Input.GetMouseButtonUp(0)){ //pokud uživatel objekt pustí
                drzeno = false;
                kamera.GetComponent<Pokladani>().grabbing = false;
            }
        }
    }
    
    
    private bool MouseOverObject(){
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); //převádí pozici kurzoru na světové souřadnice

        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero); //Vysílá paprsek na zjištění objektu pod myší.

        return hit.transform == transform;
    }
}
