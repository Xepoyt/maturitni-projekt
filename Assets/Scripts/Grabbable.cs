using UnityEngine;
using UnityEngine.EventSystems;

public class Grabbable : MonoBehaviour
{
    public bool drzeno = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(MouseOverObject() && Input.GetMouseButtonDown(0)){
            drzeno = true;
            Debug.Log("čap - " + gameObject);
        }

        if(drzeno){
            transform.position = new Vector3(Camera.main.ScreenToWorldPoint(Input.mousePosition).x, Camera.main.ScreenToWorldPoint(Input.mousePosition).y, 0);

            if(Input.GetMouseButtonUp(0)){
                drzeno = false;
            }
        }
    }
    
    
    private bool MouseOverObject()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

        return hit.transform == transform;
    }
}
