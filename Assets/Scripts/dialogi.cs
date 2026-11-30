using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class dialogi : MonoBehaviour
{
    public Text nazwaTextu;
    public Text TextDialogu;
    public Queue<string> sentences; 
    void Start()
    {
        sentences = new Queue<string>();

    }

    public void Zacznijdialog(Menegerdialogow dialogi)
    {
        nazwaTextu.text = dialogi.name;

        sentences.Clear();

        foreach (string sentence in dialogi.sencentes)
        {
            sentences.Enqueue(sentence);
        }

        Wyswietlnastepnydialog();
    }

    public void Wyswietlnastepnydialog()
    {
        if (sentences.Count == 0)
        {
            ZakonczDialog();
            return;
        }
        string sentence = sentences.Dequeue();
        TextDialogu.text = sentence;
    }
    
    void ZakonczDialog()
    {
        Debug.Log("Koniec Dialogu");
    }
}
