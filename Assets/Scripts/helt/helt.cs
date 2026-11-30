using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class helt : MonoBehaviour
{
    [SerializeField] private float startinghealth;
    public float currenthealth { get; private set; }
    private Animator animhurt;
    public bool det;
    private void Awake()
    {
        currenthealth = startinghealth;
        animhurt = GetComponent<Animator>();
    }
    public void takedamage(float _damage)
    {
        currenthealth = Mathf.Clamp(currenthealth - _damage, 0, startinghealth);
        if(currenthealth > 0)
        {
            animhurt.SetTrigger("ranny");
        }
        else
        {
            if(!det)
            {
                GetComponent< movementtest >().enabled = false;
                det = true;
                animhurt.SetBool("uziemiony", true);
                animhurt.SetTrigger("niezyje");
            }
            
        }

    }
    public void DodajZdrowie(float _value)
    {
        currenthealth = Mathf.Clamp(currenthealth + _value, 0, startinghealth);
    }

    public void Resp()
    {
        DodajZdrowie(startinghealth);
        animhurt.ResetTrigger("niezyje");
        animhurt.Play("stanie");
        GetComponent<movementtest>().enabled = true;
        det = false;
    }
}
