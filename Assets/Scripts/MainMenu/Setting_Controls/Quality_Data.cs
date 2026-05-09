using UnityEngine;

public  class Quality_Data 
{
   
    public void ApplyLowQuality()
    {
        QualitySettings.SetQualityLevel(0, false);
        QualitySettings.shadows          = ShadowQuality.Disable;
        QualitySettings.antiAliasing     = 0;
        QualitySettings.shadowDistance   = 20f;
        QualitySettings.globalTextureMipmapLimit = 2; // half textures
        QualitySettings.vSyncCount       = 0;
        Application.targetFrameRate      = 30;
    }

    public void ApplyMediumQuality()
    {
        QualitySettings.SetQualityLevel(1, false);
        QualitySettings.shadows          = ShadowQuality.HardOnly;
        QualitySettings.antiAliasing     = 2;
        QualitySettings.shadowDistance   = 50f;
        QualitySettings.globalTextureMipmapLimit = 1;
        QualitySettings.vSyncCount       = 1;
        Application.targetFrameRate      = 60;
    }

    public  void ApplyHighQuality()
    {
        QualitySettings.SetQualityLevel(2, false);
        QualitySettings.shadows          = ShadowQuality.All;
        QualitySettings.antiAliasing     = 4;
        QualitySettings.shadowDistance   = 100f;
        QualitySettings.globalTextureMipmapLimit = 0; // full textures
        QualitySettings.vSyncCount       = 1;
        Application.targetFrameRate      = 60;
    }

    public void ApplyUltraQuality()
    {
        QualitySettings.SetQualityLevel(3, false);
        QualitySettings.shadows          = ShadowQuality.All;
        QualitySettings.antiAliasing     = 8;
        QualitySettings.shadowDistance   = 200f;
        QualitySettings.globalTextureMipmapLimit = 0;
        QualitySettings.vSyncCount       = 1;
        Application.targetFrameRate      = 144;
    }
}
