using UnityEngine;
using UnityEngine.Serialization;
using System;

public enum SoundType
{
    movement,
    Attack,
    playerHurt,
    enemyHurt,
    startMusic,
    battleMusic,
    bakeryMusic
}

[RequireComponent(typeof(AudioSource)), ExecuteInEditMode]

public class SoundManager : MonoBehaviour
{
    [SerializeField] private SoundList[] soundList;
    private static SoundManager instance;
    private AudioSource audioSource;
    private GameManager gameManager;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        gameManager = FindAnyObjectByType<GameManager>();
        if(gameManager != null)
        audioSource.volume = gameManager.volume;
    }

    public static void PlaySound(SoundType sound, float volume)
    {
        AudioClip[] clips = instance.soundList[(int)sound].sounds;
        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
        instance.audioSource.PlayOneShot(randomClip, volume);
    }
#if UNITY_EDITOR
    private void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundList, names.Length);
        for (int i = 0; i < soundList.Length; i++)
        {
            soundList[i].name = names[i];
        }
    }
#endif

    public static void StopSound(SoundType sound)
    {
        instance.audioSource.Stop();
    }

}

[Serializable]
public struct SoundList
{
    public AudioClip[] sounds {get => _sounds;}
    [HideInInspector] public string name;
    [FormerlySerializedAs("sounds")]
    [SerializeField] private AudioClip[] _sounds;
}