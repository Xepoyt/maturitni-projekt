using UnityEngine;

public class VodaCollision : MonoBehaviour
{
    public Vector3 size;            
    public Vector3 pos;
    void Start()
    {
        size = transform.localScale;
        pos = transform.position;
    }

    void Update()
    {
        pos = transform.position;
        size = transform.localScale;

        Vector2 rayPos = new Vector2(pos.x - (size.x / 2f), pos.y);   
        RaycastHit2D hit = Physics2D.Raycast(rayPos, Vector2.left, size.x);        

        Vector2 newpos = new Vector2(rayPos.x - size.x, rayPos.y);     
        Debug.DrawLine(rayPos, newpos, Color.green);     
    }
}
