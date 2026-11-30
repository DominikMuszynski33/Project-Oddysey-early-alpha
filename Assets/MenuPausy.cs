using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuPausy : MonoBehaviour
{
    public static bool GraJestZapauzowana = false;

    public GameObject MenuPausyUI;
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(GraJestZapauzowana)
            {
                Powrut();
            }
            else
            {
                Pausa();
            }
        }
    }
    void  Powrut()
    {
        MenuPausyUI.SetActive(false);
        Time.timeScale = 1f;
        GraJestZapauzowana = false;
    }
    void Pausa()
    {
        MenuPausyUI.SetActive(true);
        Time.timeScale = 0f;
        GraJestZapauzowana = true;
    }
}
