using UnityEngine;
using UnityEngine.Audio;

public class SettingButtonHandler : MonoBehaviour
{
    // public void 
    public void SetResolution(int index)
    {
        Resolution_Manager.Instance.SetResolution( index);
    }
    public void SetFullScene(bool isFullscreen)
    {
        Resolution_Manager.Instance.SetFullscreen(isFullscreen);
    }
    public void SetQuality(int index)
    {
        Graphic_Manager.Instance.SetQuality(index);
    }
    public void SetVsync(bool isVsync)
    {
        Graphic_Manager.Instance?.SetVSync(isVsync);
    }
    public void SetBrightness(float value)
    {
        Graphic_Manager.Instance?.SetBrightness(value);
    }
    //public void SetMusicVolume(float sliderValue)
    //{
    //    Audio_Manager.Instance.SetMusicVolume(sliderValue);
    //}
    //public void SetSfxVolume(float sliderValue)
    //{
    //    Audio_Manager.Instance.SetSFXVolume(sliderValue);
    //}
    //public void SetMuteButton(bool muteToggle)
    //{
    //    Audio_Manager.Instance.MuteSound(muteToggle);
    //}
    public void PlayClickSfx()
    {
        Audio_Manager.Instance?.PlayClickSfx();
    }

    public void RefreshAudio()
    {
        Audio_Manager.Instance?.RefreshUI();
    }
    public void RefreshGraphics()
    {
        Graphic_Manager.Instance?.RefreshUI();
        Resolution_Manager.Instance?.RefreshUI();
    }

}
