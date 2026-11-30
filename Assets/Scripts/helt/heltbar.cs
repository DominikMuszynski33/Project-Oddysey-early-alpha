using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class heltbar : MonoBehaviour
{
    [SerializeField] private helt zdrowiepostaci;
    [SerializeField] private Image zdrowieteraz;
    [SerializeField] private Image calezdrowie;

    private void Start()
    {
        calezdrowie.fillAmount = zdrowiepostaci.currenthealth / 110;
    }

    private void Update()
    {
        zdrowieteraz.fillAmount = zdrowiepostaci.currenthealth / 110;
    }
}
