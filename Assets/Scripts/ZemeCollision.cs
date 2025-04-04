using UnityEngine;

public class ZemeCollision : MonoBehaviour
{
    public GameObject zemePrefab;
    public float odStrany = 0.1f;
    public float velikostVektoruStrany = 1f;

    private Vector3 size;
    public Vector3 pos;
    private bool onGround;

    void Start()
    {
        size = GetComponent<SpriteRenderer>().size;
        pos = transform.position;
        onGround = false;
    }

    void Update()
    {
        pos = transform.position;
        size = GetComponent<SpriteRenderer>().size;

        // Raycast pod objekt – červený
        Vector2 rayOrigin = new Vector2(pos.x - (size.x / 4f), pos.y - (size.y / 4f) - 0.05f);
        RaycastHit2D hitDown = Physics2D.Raycast(rayOrigin, Vector2.right, size.x / 2f);
        Debug.DrawLine(rayOrigin, rayOrigin + Vector2.right * (size.x / 2f), Color.red);

        // Levý a pravý dolní roh – modré
        Vector2 rayLeft = new Vector2(pos.x - (size.x / 4f), pos.y - (size.y / 4f) - 0.1f);
        Vector2 rayRight = new Vector2(pos.x + (size.x / 4f), pos.y - (size.y / 4f) - 0.1f);

        RaycastHit2D hitLeft = Physics2D.Raycast(rayLeft, Vector2.right, odStrany * size.x);
        RaycastHit2D hitRight = Physics2D.Raycast(rayRight, Vector2.left, odStrany * size.x);

        Debug.DrawLine(rayLeft, rayLeft + Vector2.right * (odStrany * size.x), Color.blue);
        Debug.DrawLine(rayRight, rayRight + Vector2.left * (odStrany * size.x), Color.blue);

        if (hitDown.collider != null && (hitDown.collider.CompareTag("zeme") || hitDown.collider.gameObject.name == "Podlozi"))
        {
            // Pokud není levý nebo pravý roh podepřen, přisuneme se ke spodnímu bloku
            if (hitLeft.collider == null || hitRight.collider == null)
            {
                var zem = hitDown.collider.GetComponent<ZemeCollision>();
                if (zem == null) return;

                Vector3 size2 = zem.size;
                Vector3 pos2 = zem.pos;

                if (hitLeft.collider == null)
                    transform.position = new Vector3(pos2.x - (size2.x / 4f) - (size.x / 4f), pos2.y, 0);
                else
                    transform.position = new Vector3(pos2.x + (size2.x / 4f) + (size.x / 4f), pos2.y, 0);

                return;
            }

            onGround = true;

            // Zelený raycast doleva pro spojení hlíny
            Vector2 rayMerge = new Vector2(pos.x - (size.x / 4f) - 0.1f, pos.y);
            RaycastHit2D hitMerge = Physics2D.Raycast(rayMerge, Vector2.left, velikostVektoruStrany);
            Debug.DrawLine(rayMerge, rayMerge + Vector2.left * velikostVektoruStrany, Color.green);

            if (hitMerge.collider != null && hitMerge.collider.CompareTag("zeme"))
            {
                try
                {
                    var zem2 = hitMerge.collider.GetComponent<ZemeCollision>();
                    if (!zem2.onGround) return;

                    Vector3 size2 = zem2.size;
                    Vector3 pos2 = zem2.pos;
                    float lowerY = Mathf.Min(pos.y, pos2.y);

                    // Vytvoříme dočasnou instanci prefab objektu
                    GameObject merged = Instantiate(zemePrefab);

                    // Upravit velikost a pozici childa
                    Transform squareChild = merged.transform.Find("Square");
                    squareChild.GetComponent<SpriteRenderer>().size = new Vector2(size.x + size2.x, size.y);
                    squareChild.localPosition = new Vector3(-(size2.x / 4f), 0, 0);
                    squareChild.eulerAngles = Vector3.zero;

                    // Nastavit pozici celé nové hlíny
                    merged.transform.position = new Vector3(pos.x, lowerY, 0);

                    // Přidat do parenta
                    merged.transform.SetParent(transform.parent.parent);

                    Destroy(hitMerge.collider.transform.parent.gameObject);
                    Destroy(transform.parent.gameObject);
                }
                catch
                {
                    Debug.LogWarning("Zeme merge selhal – pravděpodobně chybí komponenty");
                }
            }
        }
        else
        {
            onGround = false;
        }

        // Nastavení těla podle toho, jestli je objekt na zemi
        GetComponent<Rigidbody2D>().bodyType = onGround ? RigidbodyType2D.Static : RigidbodyType2D.Dynamic;
    }
}
