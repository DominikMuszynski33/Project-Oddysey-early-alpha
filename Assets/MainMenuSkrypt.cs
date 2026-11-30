using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuSkrypt : MonoBehaviour
{
    [SerializeField] private Button nowagra;
    [SerializeField] private Button kontynuacja;
    private void Start()
    {
        if(!DataPersistanceManager.instance.MadaneGry())
        {
            kontynuacja.interactable = false;
        }
    }
    public void RozpocznijGre()
    {
        DataPersistanceManager.instance.NowaGra();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void Kontynuuj()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
