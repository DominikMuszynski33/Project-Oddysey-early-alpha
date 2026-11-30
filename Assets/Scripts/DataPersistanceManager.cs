using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;
public class DataPersistanceManager : MonoBehaviour
{
    [SerializeField] private string filename;
    private DataPersistance gamedata;
    private List<IdataPersistance> datapersistanceobjects;
    public static DataPersistanceManager instance { get; private set; }
    private FileDataHandler dataHandler;
    private void Awake()
    {
        if(instance == null)
        {
            Debug.LogError("Nie dziala w sumie nawet nie wiem co");
            Destroy(this.gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(this.gameObject);
        this.dataHandler = new FileDataHandler(Application.persistentDataPath,filename);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }
    public void OnSceneLoaded(Scene scena, LoadSceneMode mode)
    {
        this.datapersistanceobjects = FindAllDataPersistanceObjects();
        WczytajGre();
    }

    public void OnSceneUnloaded(Scene scena)
    {
        ZapiszGre();
    }
  
    public void NowaGra()
    {
        this.gamedata = new DataPersistance();
    }
    public void WczytajGre()
    {
        this.gamedata = dataHandler.load();
        if(this.gamedata == null)
        {
            Debug.Log("nic nie ma");
            return;
        }
        foreach (IdataPersistance datapersistanceOBJ in datapersistanceobjects)
        {
            datapersistanceOBJ.wczytajDane(gamedata);
        }
    }
    public void ZapiszGre()
    {
        foreach (IdataPersistance datapersistanceOBJ in datapersistanceobjects)
        {
            datapersistanceOBJ.zapiszDane(ref gamedata);
        }
        dataHandler.save(gamedata);
    }
    private void OnApplicationQuit()
    {
        ZapiszGre();
    }
    private List<IdataPersistance> FindAllDataPersistanceObjects()
    {
        IEnumerable<IdataPersistance> datapersistanceobjects = FindObjectsOfType<MonoBehaviour>().OfType<IdataPersistance>();
        return new List<IdataPersistance>(datapersistanceobjects);
    }
    public bool MadaneGry()
    {
        return gamedata != null;
    }
}
