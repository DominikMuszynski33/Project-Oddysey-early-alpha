using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogTrig : MonoBehaviour
{
    public Menegerdialogow dialogi;
    public void wywolajdialog()
    {
        FindObjectOfType<dialogi>().Zacznijdialog(dialogi);
    }
}
