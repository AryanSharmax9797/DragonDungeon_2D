using UnityEngine;
using TMPro;

public class VolumeText : MonoBehaviour
{
    [SerializeField] private string volumeName;
    [SerializeField] private string textIntro; //Sound:  or Music:
    private TMP_Text txt;

    private void Awake()
    {
        txt = GetComponent<TMP_Text>();
        if (txt == null)
            Debug.LogError("VolumeText: no TMP_Text on " + gameObject.name, this);
    }

    private void Update()
    {
        if (txt == null) return;
        float volumeValue = PlayerPrefs.GetFloat(volumeName, 1) * 100;
        txt.text = textIntro + volumeValue.ToString("0");
    }
}