using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class FileDataHandler
{
    private string dataDirPath = "";
    private string dataFileName = "";
    public FileDataHandler(string dataDirPath, string dataFileName)
    {
        this.dataDirPath = dataDirPath;
        this.dataFileName = dataFileName;
    }
    public DataPersistance load()
    {
        string fullpath = Path.Combine(dataDirPath, dataFileName);
        DataPersistance loadedData = null;
        if (File.Exists(fullpath))
        {
            try
            {
                string datatoload = "";
                using (FileStream stream  = new FileStream(fullpath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        datatoload = reader.ReadToEnd();
                    }
                }
                loadedData = JsonUtility.FromJson<DataPersistance>(datatoload);
            }
            catch (Exception e)
            {
                Debug.LogError("EEEEEEEEEEE222222222222" + e);
            }
        }
        return loadedData;
    }
    public void save(DataPersistance data)
    {
        string fullpath = Path.Combine(dataDirPath, dataFileName);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullpath));

            string dataToStore = JsonUtility.ToJson(data, true);

            using (FileStream stream = new FileStream(fullpath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("EEEEEEEEEEE" + e);
        }
    }
}