using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemypatrol : MonoBehaviour
{
    [SerializeField] private Transform LeftEdge;
    [SerializeField] private Transform RightEdge;
    [SerializeField] private Transform Enemi;
    [SerializeField] private float prendkosc;

    private Vector3 initscale;

    private bool movingLeft;

    [SerializeField] private Animator anime;

    [SerializeField] private float czaspostoju;

    private float stoperpostoju;

    private Rigidbody2D rb;

    private void Awake()
    {
        initscale = Enemi.localScale;
        rb = Enemi.GetComponent<Rigidbody2D>();
    }

     private void Update()
        {
        
        
            if (movingLeft)
            {
                if (Enemi.position.x >= LeftEdge.position.x)
                    RuchWkierunku(-1);
                else 
                    ZmianaKierunku();
            }
            else
            {
                if (Enemi.position.x <= RightEdge.position.x)
                    RuchWkierunku(1);
                else
                    ZmianaKierunku();
            }
             
    }
    private void OnDisable()
    {
        anime.SetBool("ruch", false);
    }
    private void ZmianaKierunku()
            {
                stoperpostoju += Time.deltaTime;

                anime.SetBool("ruch", false);
           if(stoperpostoju > czaspostoju)
                movingLeft = !movingLeft;
            }
    private void RuchWkierunku(int _kierunek)
    {
        stoperpostoju = 0;

        anime.SetBool("ruch", true);

        Enemi.localScale = new Vector3(Mathf.Abs(initscale.x) * _kierunek, initscale.y, initscale.z);

        Vector2 newPosition = new Vector2(Enemi.position.x + Time.deltaTime * _kierunek * prendkosc, Enemi.position.y);
        rb.MovePosition(newPosition);

        Enemi.position = new Vector3(Enemi.position.x + Time.deltaTime * _kierunek * prendkosc, Enemi.position.y, Enemi.position.z);
        rb.MovePosition(newPosition);

    }
    
}
