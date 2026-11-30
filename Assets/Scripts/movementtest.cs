using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movementtest : MonoBehaviour,IdataPersistance
{ 
    [SerializeField] private float speed;
    [SerializeField] private float jumpHeight; // Dodaj now¹ zmienn¹ kontroluj¹c¹ wysokoœæ skoku
    private Rigidbody2D body;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask warstwasciana;
    private Animator animacja;
    private BoxCollider2D boxColider;
    [SerializeField] public AudioClip DzwiekSkoku;
    public AudioSource DzwiekKrokow;
    private AudioSource audioSource;
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animacja = GetComponent<Animator>();
        boxColider = GetComponent<BoxCollider2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
            if (GetComponent<helt>().det)
        {
            return; 
        }

        float horizontalInput = Input.GetAxis("Horizontal");

        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

        if (horizontalInput > 0.01f)
        
            transform.localScale = Vector3.one;
           
        
            
        else if (horizontalInput < -0.01f )
        
            transform.localScale = new Vector3(-1, 1, 1);
          
        
            

        if (Input.GetKeyDown(KeyCode.Space) && jestuziemiony()) // U¿yj GetKeyDown aby skok móg³ byæ wykonany tylko raz podczas naciœniêcia klawisza
        {
            Skok();
            MenegerDzwieku.instance.MuzyczkaGlowna(DzwiekSkoku);
        }
        animacja.SetBool("chodzenie", horizontalInput != 0);
        animacja.SetBool("uziemiony", jestuziemiony());
    }

    private void Skok()
    {  
        body.velocity = new Vector2(body.velocity.x, speed);
        body.velocity = new Vector2(body.velocity.x, jumpHeight);// U¿yj jumpHeight zamiast sta³ej wartoœci speed
        
        animacja.SetTrigger("skok");
        
    }

    private bool jestuziemiony()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxColider.bounds.center, boxColider.bounds.size, 0, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null ;
    }
    private bool sciana()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxColider.bounds.center, boxColider.bounds.size, 0, new Vector2(transform.localScale.x, 0), 0.1f, warstwasciana);
        return raycastHit.collider != null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
    }
    public void ApplyKnockback(Vector2 knockbackDirection, float knockbackForce)
    {
        body.velocity = new Vector2(0, body.velocity.y);
        body.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
    }
    public void wczytajDane(DataPersistance data)
    {
        this.transform.position = data.pozycjaPostaci;
    }
    public void zapiszDane(ref DataPersistance data)
    {
        data.pozycjaPostaci = this.transform.position;
    }
}