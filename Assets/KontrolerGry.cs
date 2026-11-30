using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KontrolerGry : MonoBehaviour
{
    private helt zdrowiePostaci;
    Vector2 PozStart;
    private void Start()
    {
        PozStart = transform.position;
    }
    private void Awake()
    {
        zdrowiePostaci = GetComponent<helt>();

    }

    private void Update()
    {
        if (zdrowiePostaci.currenthealth <= 0)
        {
            Umarnij();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("przeszkoda"))
        {
            Umarnij();
        }
        if (collision.CompareTag("przeciwnik"))
        {
            Umarnij();
        }
    }
    void Umarnij()
    {
        StartCoroutine(Resp(2.0f));
    }

    public void AktuCheck(Vector2 pos)
    {
        PozStart = pos;
    }


    IEnumerator Resp(float trwanie)
    {
        yield return new WaitForSeconds(trwanie);
        transform.position = PozStart;
        zdrowiePostaci.Resp();
    }
}
