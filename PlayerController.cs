using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Fyzika")]
    public float rychlostPohybu = 5f;
    public float silaSkoku = 12f;

    [Header("Detekce")]
    public Transform zemCheck;
    public LayerMask vrstvaZeme;
    public LayerMask vrstvaSmrti;

    [Header("Grafika (3 Sprity pro chůzi)")]
    public SpriteRenderer vykreslovac;
    public Sprite sprite1;
    public Sprite sprite2;
    public Sprite sprite3;

    [Header("Záchytné body")]
    public Transform startingPoint;

    private Vector2 vstupPohybu;
    private bool jeNaZemi;
    private float casovacAnimace;
    private int aktualniFrame = 0; // Sleduje, který ze 3 spritů se má zobrazit

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (vykreslovac == null) vykreslovac = GetComponent<SpriteRenderer>();

        // TESTOVACÍ LOG
        Debug.Log("PlayerController: Startuji. Sprity nastaveny: " + (sprite1 != null && sprite2 != null && sprite3 != null));

        TeleportNaStart();
    }

    void OnMove(InputValue value) { vstupPohybu = value.Get<Vector2>(); }
    void OnJump() { if (jeNaZemi) rb.linearVelocity = new Vector2(rb.linearVelocity.x, silaSkoku); }

    void Update()
    {
        rb.linearVelocity = new Vector2(vstupPohybu.x * rychlostPohybu, rb.linearVelocity.y);
        jeNaZemi = Physics2D.OverlapBox(zemCheck.position, new Vector2(0.8f, 0.2f), 0f, vrstvaZeme);

        if (Physics2D.OverlapBox(transform.position, new Vector2(0.7f, 0.7f), 0f, vrstvaSmrti))
        {
            TeleportNaStart();
        }

        if (vstupPohybu.x > 0.1f) vykreslovac.flipX = false;
        else if (vstupPohybu.x < -0.1f) vykreslovac.flipX = true;

        ReseniAnimace();
    }

    void ReseniAnimace()
    {
        if (vykreslovac == null) return;

        // Pokud se hýbeme po zemi, střídáme 1, 2, 3
        if (jeNaZemi && Mathf.Abs(vstupPohybu.x) > 0.1f)
        {
            casovacAnimace += Time.deltaTime;
            if (casovacAnimace >= 0.15f) // Rychlost animace
            {
                aktualniFrame++;
                if (aktualniFrame > 2) aktualniFrame = 0; // Reset zpět na první sprite
                casovacAnimace = 0;
            }

            // Přiřazení spritu podle aktuálního framu
            if (aktualniFrame == 0) vykreslovac.sprite = sprite1;
            else if (aktualniFrame == 1) vykreslovac.sprite = sprite2;
            else if (aktualniFrame == 2) vykreslovac.sprite = sprite3;
        }
        else if (!jeNaZemi)
        {
            // Ve vzduchu necháme sprite 3 (skok)
            vykreslovac.sprite = sprite3;
        }
        else
        {
            // Při stání sprite 1
            vykreslovac.sprite = sprite1;
            aktualniFrame = 0;
        }
    }

    public void TeleportNaStart()
    {
        if (startingPoint != null)
        {
            transform.position = startingPoint.position;
            rb.linearVelocity = Vector2.zero;
        }
    }
}