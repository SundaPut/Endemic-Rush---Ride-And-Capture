using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AnimalAudio : MonoBehaviour
{
    private string basePath = "event:/SFX Hewan/";
    private string animalName;
    private EventInstance angryInstance;
    private bool isAngryPlaying = false;

    private Transform playerTransform;
    private bool hasSpawnSoundPlayed = false;
    private bool isSapi = false;
    [SerializeField] private float soundTriggerDistance = 20f;

    private EventInstance walkInstance;
    private bool isWalkPlaying = false;

    public void InitializeAudio(AnimalType type)
    {
        animalName = type.ToString().ToLower();
        isSapi = (type == AnimalType.Sapi);

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    void Update()
    {
        if (isSapi || hasSpawnSoundPlayed || playerTransform == null) return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance <= soundTriggerDistance)
        {
            PlayNormalSFX();
            hasSpawnSoundPlayed = true;
        }
    }

    public void PlayNormalSFX()
    {
        if (string.IsNullOrEmpty(animalName)) return;
        string eventPath = basePath + animalName + "_normal";
        RuntimeManager.PlayOneShotAttached(eventPath, gameObject);
    }

    public void StartAngrySFX()
    {
        if (isAngryPlaying || string.IsNullOrEmpty(animalName)) return;

        string eventPath = basePath + animalName + "_angry";
        angryInstance = RuntimeManager.CreateInstance(eventPath);
        RuntimeManager.AttachInstanceToGameObject(angryInstance, gameObject);
        angryInstance.start();
        isAngryPlaying = true;
    }

    public bool IsAngrySoundPlaying()
    {
        if (!isAngryPlaying) return false;

        angryInstance.getPlaybackState(out PLAYBACK_STATE state);

        if (state == PLAYBACK_STATE.STOPPED)
        {
            isAngryPlaying = false;
            angryInstance.release();
            return false;
        }
        return true;
    }

    public void StopAngrySFX()
    {
        if (!isAngryPlaying) return;
        angryInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        angryInstance.release();
        isAngryPlaying = false;
    }

    private void OnDestroy()
    {
        if (angryInstance.isValid())
        {
            angryInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            angryInstance.release();
        }

        if (walkInstance.isValid())
        {
            walkInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            walkInstance.release();
        }
    }

    public void StartWalkSFX(bool isHeavy)
    {
        if (isWalkPlaying) return;

        string eventName = isHeavy ? "walk_heavy" : "walk_light";
        string eventPath = basePath + eventName;

        walkInstance = RuntimeManager.CreateInstance(eventPath);
        RuntimeManager.AttachInstanceToGameObject(walkInstance, gameObject);
        walkInstance.start();
        isWalkPlaying = true;
    }

    public void StopWalkSFX()
    {
        if (!isWalkPlaying) return;

        walkInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        walkInstance.release();
        isWalkPlaying = false;
    }

    public void PauseWalkSFX(bool isPaused)
    {
        if (isWalkPlaying && walkInstance.isValid())
        {
            walkInstance.setPaused(isPaused);
        }
    }
}