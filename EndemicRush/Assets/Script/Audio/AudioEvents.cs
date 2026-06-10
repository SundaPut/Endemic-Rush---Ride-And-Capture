using System;

public static class AudioEvents
{
    // Sinyal untuk mengubah layer musik.
    // string = Nama parameter di FMOD, float = Target nilai (0 untuk mati, 1 untuk nyala)
    public static Action<string, float> OnMusicLayerChanged;

    // Sinyal untuk kontrol musik utama
    public static Action OnStartLevelMusic;
    public static Action OnStopLevelMusic;
    public static Action<int> OnBiomeChanged;
    public static Action OnVolumeChanged;
}