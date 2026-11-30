using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenedzer : MonoBehaviour
{
    public static GameMenedzer instance;
    [SerializeField] Animator AnimacjeTranzycji;
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void nastepnyPoziom()
    {
        StartCoroutine(ZaladujPoziom());
    }
    IEnumerator ZaladujPoziom()
    {
        AnimacjeTranzycji.SetTrigger("End");
        yield return new WaitForSeconds(3);
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
        AnimacjeTranzycji.SetTrigger("Start");
    }
}
