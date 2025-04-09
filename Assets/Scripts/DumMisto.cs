using UnityEngine;

public class DumMisto : MonoBehaviour
{
    void Start()
    {
        //vytovření raycastů
        RaycastHit2D hitLeft = Physics2D.Raycast(new Vector2(transform.position.x - (transform.localScale.x / 2f), transform.position.y), Vector2.left, 1f);
        Debug.DrawRay(new Vector2(transform.position.x - (transform.localScale.x / 2f), transform.position.y), Vector2.left * 2f, Color.red, 5f);
        RaycastHit2D hitRight = Physics2D.Raycast(new Vector2(transform.position.x + (transform.localScale.x / 2f), transform.position.y), Vector2.right, 1f);
        Debug.DrawRay(new Vector2(transform.position.x + (transform.localScale.x / 2f), transform.position.y), Vector2.right * 2f, Color.red, 5f);

        //pokud je v oblasti raycastů dům, zničí se
        if ((hitLeft.collider != null && hitLeft.collider.CompareTag("dum")) || (hitRight.collider != null && hitRight.collider.CompareTag("dum")))
        {
            Destroy(gameObject);
        }
        else{
            UkolManager ukol = GameObject.Find("Canvas").transform.Find("ukol").gameObject.GetComponent<UkolManager>(); //naplňuje proměnnou ukol
            ukol.domuPostaveno++; //zvětšení počtu postavených domů
        }
    }
}
