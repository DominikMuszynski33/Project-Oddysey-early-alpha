using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DzwiekiStop : MonoBehaviour
{
    public AudioSource DzwiekKrokow;

    private void Update()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
        {
            DzwiekKrokow.enabled = true;
        }
        else
        {
            DzwiekKrokow.enabled = false;
        }
    }
}
