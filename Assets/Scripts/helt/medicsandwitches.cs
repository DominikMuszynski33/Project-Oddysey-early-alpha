using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class medicsandwitches : MonoBehaviour
{
    [SerializeField] private float wartosczdrowia;
 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.GetComponent<helt>().DodajZdrowie(wartosczdrowia);
            gameObject.SetActive(false);
        }
    }
 
}
