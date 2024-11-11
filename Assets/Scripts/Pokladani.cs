using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public Menu menu;
    public GameObject zemePrefab;
    private float time;
    public float timeout = 0.1f;

    private void Start()
    {
        time = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Mouse0))
        {
            if(!MouseOverObject()){
                if(time == 0){
                    switch(menu.zvoleno){
                        case 4: zeme(); break;
                    }
                }

                time += Time.deltaTime;
                if(time > timeout)
                    time = 0;
            }
        }
        else time = 0;
    }

    private bool MouseOverObject()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

        return hit.collider != null;
    }

    void zeme(){
        Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Instantiate(zemePrefab, new Vector2(pos.x, pos.y), Quaternion.identity);
    }
}
