using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;
public class Ustawieniaskrypt : MonoBehaviour
{
    public AudioMixer mixeraudio;
    public TMP_Dropdown DropRozdzialki;
    Resolution[] resolutions;

    private void Start()
    {
        resolutions = Screen.resolutions;
        DropRozdzialki.ClearOptions();
        List<string> options = new List<string>();
        int indexRozdzialki = 0;
        for(int i = 0; i<resolutions.Length; i++)
        {
            string opcje = resolutions[i].width + "x" + resolutions[i].height;
            options.Add(opcje);

            if (resolutions[i].width == Screen.currentResolution.width &&
            resolutions[i].height == Screen.currentResolution.height)
            {
                indexRozdzialki = i;
            }
        }

        DropRozdzialki.AddOptions(options);
        DropRozdzialki.value = indexRozdzialki;
        DropRozdzialki.RefreshShownValue();
    }
    public void UstawRozdzialki(int indexRozdialki)
    {
        Resolution resolution = resolutions[indexRozdialki];
        //Screen.SetResolution(resolution.width, resolution.height);
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
    public void UstawDzwiek(float dzwieki)
    {
        mixeraudio.SetFloat("Dzwiekmenu", Mathf.Log10(dzwieki)*20);
    }

    public void SetFullscreen (bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
}
