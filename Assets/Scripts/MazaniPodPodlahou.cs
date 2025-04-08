using UnityEngine;

public class MazaniPodPodlahou : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //vytvoření raycastu pod mapou
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(-200, transform.position.y - 5), Vector2.right, 400);
        Debug.DrawLine(new Vector2(-200, transform.position.y - 5), new Vector2(200, transform.position.y - 5), Color.red);
        if (hit.collider != null)
        {
            //pokud je pod mapou objek, zničí ji
            Destroy(hit.collider.gameObject);
        }
    }
}
