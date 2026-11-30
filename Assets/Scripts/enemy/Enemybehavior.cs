using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemybehavior : MonoBehaviour
{
    [SerializeField] private float OdczekaniePoAtaku;
    [SerializeField] private float zasieg;
    [SerializeField] private float DystansKolizji;
    [SerializeField] private int zadawaneObrazenia;
    private float czasOchlodu = Mathf.Infinity;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private LayerMask WarstwaGracza;
    public Animator anim;
    private helt zdrowiePostaci;
    public int enemihelt = 80;
    int enemicurrenthelth;
    private enemypatrol Enemypatrol;
    private Rigidbody2D rb;
    private void Start()
    {
       
        enemicurrenthelth = enemihelt;
    }

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        Enemypatrol = GetComponentInParent<enemypatrol>();

        // Zamro¿enie osi X i Y, aby przeciwnik nie móg³ byæ pchany przez gracza
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionY;

    }

    private void Update()
    {
        czasOchlodu += Time.deltaTime;
        if(GraczWZasiegu())
        {
            if (czasOchlodu >= OdczekaniePoAtaku)
            {
                czasOchlodu = 0;
                anim.SetTrigger("meeleattack");
            } 
        }
        if (Enemypatrol != null)
            Enemypatrol.enabled = !GraczWZasiegu();
    }
    private bool GraczWZasiegu()
    {
        RaycastHit2D hit = Physics2D.BoxCast(boxCollider.bounds.center + transform.right * zasieg * transform.localScale.x * DystansKolizji, 
            new Vector3(boxCollider.bounds.size.x * zasieg, boxCollider.bounds.size.y, boxCollider.bounds.size.z), 0, Vector2.left, 0, WarstwaGracza);

            if(hit.collider != null)
             zdrowiePostaci = hit.transform.GetComponent<helt>();

        return hit.collider != null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(boxCollider.bounds.center + transform.right * zasieg * transform.localScale.x * DystansKolizji, 
            new Vector3(boxCollider.bounds.size.x * zasieg, boxCollider.bounds.size.y * DystansKolizji, boxCollider.bounds.size.z));
    }

    private void ZadajDMG()
    {

        if (GraczWZasiegu())
        {
            zdrowiePostaci.takedamage(zadawaneObrazenia);

            // Obliczenie kierunku odrzutu
            Vector2 knockbackDirection = (zdrowiePostaci.transform.position - transform.position).normalized;

            // Ustawienie si³y odrzutu
            float knockbackForce = 10f; // Dostosuj si³ê odrzutu

            // Zastosowanie odrzutu na postaæ
            zdrowiePostaci.GetComponent<movementtest>().ApplyKnockback(knockbackDirection, knockbackForce);
        }

    }
    public void OdbiierzDMG(int obrazenia, Vector2 kierunekOdrzutu, float silaOdrzutu)
    {
      
        enemicurrenthelth -= obrazenia;

        anim.SetTrigger("ranny");

        if (enemicurrenthelth <= 0)
        {
            Umieraj();
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.None;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionY;

            // Odrzut przeciwnika z interpolacj¹ prêdkoœci
            Vector2 odrzut = new Vector2(kierunekOdrzutu.x * silaOdrzutu, 0);
            rb.velocity = odrzut; // U¿ycie velocity zamiast AddForce dla p³ynniejszego efektu

            // Przywrócenie blokady osi X po krótkiej chwili
            Invoke(nameof(ResetPositionConstraints), 0.2f); // delikatnie zwiêkszony czas

            float czasOdrzutu = 5.0f; // Czas trwania odrzutu w sekundach
            StartCoroutine(ApplyKnockbackOverTime(czasOdrzutu, kierunekOdrzutu, silaOdrzutu));
        }

        if (kierunekOdrzutu.x > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (kierunekOdrzutu.x < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }
    private void ResetPositionConstraints()
    {
        // Zamro¿enie osi X ponownie, by przeciwnik nie móg³ byæ pchany przez gracza
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionY;
    }

  IEnumerator ApplyKnockbackOverTime(float czas, Vector2 kierunek, float poczatkowaSila)
{
    float timer = 0f;
    while (timer < czas)
    {
        // U¿yj Lerp, aby stopniowo zmniejszaæ si³ê odrzutu od pocz¹tkowej do zera
        float aktualnaSila = Mathf.Lerp(poczatkowaSila, 0, timer / czas);

        // Zastosowanie odrzutu z aktualn¹ si³¹
        rb.velocity = kierunek * aktualnaSila;

        timer += Time.deltaTime;
        yield return null;
    }
    ResetPositionConstraints(); // Zresetowanie constraintów po zakoñczeniu odrzutu
}

    void Umieraj()
    {
        Debug.Log("Enemi umarl");
        anim.SetBool("umar", true);
        GetComponentInParent<enemypatrol>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        this.enabled = false;
    }
}
