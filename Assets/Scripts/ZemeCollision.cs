using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Rigidbody2D))]
public class ZemeCollision : MonoBehaviour
{
    public GameObject zemePrefab;
    public float odStrany = 0.2f;
    public float velikostVektoruStrany = 0.4f;

    public SpriteRenderer sr;
    private Rigidbody2D rb;
    private Vector2 size;
    public Vector2 pos;
    private bool onGround;
    private static bool mergeLock = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        size = sr.size;
    }

    void Update()
    {
        size = sr.size;
        pos = transform.position;

        // Raycast dolů
        Vector2 rayOrigin = new Vector2(pos.x - size.x / 4f, pos.y - size.y / 4f - 0.05f);
        RaycastHit2D hitDown = Physics2D.Raycast(rayOrigin, Vector2.right, size.x / 2f);
        Debug.DrawLine(rayOrigin, rayOrigin + Vector2.right * (size.x / 2f), Color.red);

        // Levý a pravý spodní roh
        Vector2 rayLeft = new Vector2(pos.x - size.x / 4f, pos.y - size.y / 4f - 0.1f);
        Vector2 rayRight = new Vector2(pos.x + size.x / 4f, pos.y - size.y / 4f - 0.1f);

        RaycastHit2D hitLeft = Physics2D.Raycast(rayLeft, Vector2.right, odStrany * size.x);
        RaycastHit2D hitRight = Physics2D.Raycast(rayRight, Vector2.left, odStrany * size.x);

        Debug.DrawLine(rayLeft, rayLeft + Vector2.right * (odStrany * size.x), Color.blue);
        Debug.DrawLine(rayRight, rayRight + Vector2.left * (odStrany * size.x), Color.blue);

        if (hitDown.collider != null && (hitDown.collider.CompareTag("zeme") || hitDown.collider.name == "Podlozi"))
        {
            if (hitLeft.collider == null || hitRight.collider == null)
            {
                var zem = hitDown.collider.GetComponent<ZemeCollision>();
                if (zem == null) return;

                Vector2 size2 = zem.size;
                Vector2 pos2 = zem.transform.position;

                if (hitLeft.collider == null)
                    transform.position = new Vector3(pos2.x - (size2.x / 4f) - (size.x / 4f), pos2.y, 0);
                else
                    transform.position = new Vector3(pos2.x + (size2.x / 4f) + (size.x / 4f), pos2.y, 0);

                return;
            }

            onGround = true;

            if (mergeLock) return;

            Vector2 rayMerge = new Vector2(pos.x - (size.x / 4f) - 0.1f, pos.y);
            RaycastHit2D hitMerge = Physics2D.Raycast(rayMerge, Vector2.left, velikostVektoruStrany);
            Debug.DrawLine(rayMerge, rayMerge + Vector2.left * velikostVektoruStrany, Color.green);

            if (hitMerge.collider != null && hitMerge.collider.CompareTag("zeme"))
            {
                ZemeCollision zem2 = hitMerge.collider.GetComponent<ZemeCollision>();
                if (zem2 == null || !zem2.onGround) return;

                mergeLock = true;

                Vector2 pos2 = zem2.transform.position;
                Vector2 size2 = zem2.sr.size;

                float lowerY = Mathf.Min(pos.y, pos2.y);

                // Určit, kdo je větší
                bool jaJsemMensi = size.x < size2.x;

                Vector3 poziceVetsiho = jaJsemMensi ? pos2 : pos;
                float sirkaVetsiho = jaJsemMensi ? size2.x : size.x;
                float sirkaMensiho = jaJsemMensi ? size.x : size2.x;

                // Směr spojení – záleží odkud ten menší padl
                float smer = jaJsemMensi ? 1f : -1f; // pokud já jsem menší, jdu zleva → doprava (1), jinak zprava (-1)

                // Nová pozice je pozice většího + půlka menšího směrem
                Vector3 novaPozice = new Vector3(
                    poziceVetsiho.x + smer * (sirkaMensiho / 4f),
                    lowerY,
                    0
                );

                GameObject merged = Instantiate(zemePrefab, novaPozice, Quaternion.identity);
                SpriteRenderer srMerged = merged.GetComponent<SpriteRenderer>();
                srMerged.size = new Vector2(size.x + size2.x, size.y); ;

                merged.transform.SetParent(transform.parent);

                Destroy(zem2.gameObject);
                Destroy(gameObject);

                mergeLock = false;
            }
        }
        else
        {
            onGround = false;
        }

        rb.bodyType = onGround ? RigidbodyType2D.Static : RigidbodyType2D.Dynamic;
    }
}
