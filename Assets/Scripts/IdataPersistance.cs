using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IdataPersistance 
{
    void wczytajDane(DataPersistance data);
    void zapiszDane(ref DataPersistance data);
}
