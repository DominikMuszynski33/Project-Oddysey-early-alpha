using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class postacCombat : MonoBehaviour
{
    public Animator animator;

    public Transform attackPoint;

    public float attackRange = 0.74f;

    public LayerMask warstwaWroga;

    public float attackCzestotliwosc = 5f;

    public float nastepnyAttack = 2f;
    // Update is called once per frame
    void Update()
    {
        if(Time.time >= nastepnyAttack)
        {
            if(Input.GetKeyDown(KeyCode.LeftShift))
            {
                Attack1();
                nastepnyAttack = Time.time + 10f / attackCzestotliwosc;
            }
 
        }
       
    }
    void Attack1()
     {
         animator.SetTrigger("attack1");
         Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, warstwaWroga);
        
         
         foreach(Collider2D enemy in hitEnemies)
         {
            
            Vector2 kierunekOdrzutu = (enemy.transform.position - transform.position).normalized;
            float silaOdrzutu = 170f;

            enemy.GetComponent<Enemybehavior>().OdbiierzDMG(20, kierunekOdrzutu, silaOdrzutu);
         }      
     }

    void OnDrawGizmosSelected()
    {
        if(attackPoint == null)
        {
            return;
        }

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
