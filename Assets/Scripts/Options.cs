using UnityEngine;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;

    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundEffectsSlider;
    
    private void OnEnable()
    {
        masterSlider.value = AudioManager.Instance.GetMasterVolume();
        musicSlider.value = AudioManager.Instance.GetMusicVolume();
        soundEffectsSlider.value = AudioManager.Instance.GetSoundEffectsVolume();
    }

    public void OnMasterSliderChange()
    {
        print("MASTER");
        //if (AudioManager.Instance)
            AudioManager.Instance.SetMasterVolume(masterSlider.value);
    }

    public void OnMusicSliderChange()
    {
        print("MUSIC");
        //if (AudioManager.Instance)
            AudioManager.Instance.SetMusicVolume(musicSlider.value);
    }
    
    public void OnSoundEffectsSliderChange()
    {
        print("SFX");
        //if (AudioManager.Instance)
            AudioManager.Instance.SetSoundEffectsVolume(soundEffectsSlider.value);
    }
    
    public void CloseOptions()
    {
        gameObject.SetActive(false);
        pauseCanvas.SetActive(true);
    }
}
