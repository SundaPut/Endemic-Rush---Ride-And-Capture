using System;

public static class AudioEvents
{
    public static Action<string, float> OnMusicLayerChanged;
    public static Action OnStartLevelMusic;
    public static Action OnStopLevelMusic;
    public static Action<int> OnBiomeChanged;
    public static Action OnVolumeChanged;
    public static Action<string> OnPlayOneShotSFX;
}