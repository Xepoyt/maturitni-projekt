using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PosouvaniKamery : MonoBehaviour
{
    public float okrajL = -61;
    public float okrajP = 61;
    public bool vlevo = false;
    public bool vpravo = false;
    public GameObject effectCamera;
    public GameObject meshZkamery;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        /*if(transform.position.x > okrajL && transform.position.x < okrajP)
        {
            if(Input.mousePosition.x < Screen.width / 5f && Input.mousePosition.x > 0 && Input.mousePosition.y > 0 && Input.mousePosition.y < Screen.height)
            {
                //transform.position += Vector3.left * maxRychlost * Time.deltaTime;
                transform.position += Mathf.Pow(Input.mousePosition.x - Screen.width / 5f, 2) * Vector3.left * Time.deltaTime / 1475f; // kvadratická funkce - max 100, min 0
            }
            else if(Input.mousePosition.x > Screen.width * 4 / 5f && Input.mousePosition.x < Screen.width && Input.mousePosition.y > 0 && Input.mousePosition.y < Screen.height)
            {
                //transform.position += Vector3.right * maxRychlost * Time.deltaTime;
                transform.position += Mathf.Pow(Input.mousePosition.x - (Screen.width * 4 / 5f), 2) * Vector3.right * Time.deltaTime / 1475f; // kvadratická funkce - max 100, min 0
            }
        }*/
        Posun();        
    }

    public void Posun(){
        if(EventSystem.current.IsPointerOverGameObject()){
            return;
        }

        
        if((transform.position.x > okrajL || vpravo) && Input.mousePosition.x < Screen.width / 5f && Input.mousePosition.x > 0 && Input.mousePosition.y > 0 && Input.mousePosition.y < Screen.height){
            transform.position += Mathf.Pow(Input.mousePosition.x - Screen.width / 5f, 2) * Vector3.left * Time.deltaTime / 1475f; // kvadratická funkce - max 100, min 0
            effectCamera.transform.position += Mathf.Pow(Input.mousePosition.x - Screen.width / 5f, 2) * Vector3.left * Time.deltaTime / 1475f;
            meshZkamery.transform.position += Mathf.Pow(Input.mousePosition.x - Screen.width / 5f, 2) * Vector3.left * Time.deltaTime / 1475f;
            vpravo = false;
        }
        else if((transform.position.x < okrajP || vlevo) && Input.mousePosition.x > Screen.width * 4 / 5f && Input.mousePosition.x < Screen.width && Input.mousePosition.y > 0 && Input.mousePosition.y < Screen.height){
            transform.position += Mathf.Pow(Input.mousePosition.x - (Screen.width * 4 / 5f), 2) * Vector3.right * Time.deltaTime / 1475f; // kvadratická funkce - max 100, min 0
            effectCamera.transform.position += Mathf.Pow(Input.mousePosition.x - (Screen.width * 4 / 5f), 2) * Vector3.right * Time.deltaTime / 1475f;
            meshZkamery.transform.position += Mathf.Pow(Input.mousePosition.x - (Screen.width * 4 / 5f), 2) * Vector3.right * Time.deltaTime / 1475f;
            vlevo = false;
        }

        if(transform.position.x <= okrajL){
            vlevo = true;
        }
        else if(transform.position.x >= okrajP){
            vpravo = true;
        }
    }
}
