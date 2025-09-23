using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Options : MonoBehaviour
{

    public Slider volumeSlider;
    public AudioMixer mixer;
    public string mixerParam = "MasterVolume";

    void Start()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("vol", volumeSlider.value);
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        OnVolumeChanged(volumeSlider.value);

    }

    public void OnVolumeChanged(float value)
    {
        if (mixer != null)
        {
            float v = Mathf.Clamp(value, 0.0001f, 1f);
            float dB = Mathf.Clamp(Mathf.Log10(v) * 20f, -80f, 20f);
            mixer.SetFloat(mixerParam, dB);

        }

        AudioManager.Instance.SetMasterVolume(value);
        PlayerPrefs.SetFloat("vol", value);
    }
}

