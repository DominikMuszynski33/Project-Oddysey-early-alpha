using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class checkpoint : MonoBehaviour
{
    KontrolerGry kontrolerGry;
    SpriteRenderer sprajt;
    public Sprite pasywny, aktywny;
    Collider2D kol;
    private void Awake()
    {
        kontrolerGry = GameObject.FindGameObjectWithTag("Player").GetComponent<KontrolerGry>();
        sprajt = GetComponent<SpriteRenderer>();
        kol = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            kontrolerGry.AktuCheck(transform.position);
            sprajt.sprite = aktywny;
            kol.enabled = false;
        }
        
    }
}
