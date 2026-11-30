using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataPersistance 
{
    public int licznikSmierci;
    public Vector3 pozycjaPostaci;
    
    public DataPersistance()
    {
        this.licznikSmierci = 0;
        pozycjaPostaci = Vector3.zero;
        
    }
}
