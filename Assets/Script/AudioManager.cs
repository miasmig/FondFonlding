using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource _bgMusic;
    [SerializeField] private AudioSource _sfx;
    [SerializeField] private AudioClip _bgm;
    [SerializeField] private AudioClip _iconTap;
    [SerializeField] private AudioClip _Folding;
    [SerializeField] private AudioClip _dropCloth;
    [SerializeField] private AudioClip _closeKoper;
    [SerializeField] private AudioClip _winSFX;
    [SerializeField] private float pitchVariance = 0.5f;

    public static AudioManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _bgMusic.clip = _bgm;
        _bgMusic.Play();

    }

    public void playTapSound()
    {
        _sfx.PlayOneShot(_iconTap);
    }

    public void playFoldingSound()
    {
        float randomPitch = Random.Range(1f - pitchVariance, 1f + pitchVariance);
        _sfx.pitch = randomPitch;
        _sfx.PlayOneShot(_Folding);
    }

    public void playDropSound()
    {
        float randomPitch = Random.Range(1f - pitchVariance, 1f + pitchVariance);
        _sfx.pitch = randomPitch;
        _sfx.PlayOneShot(_dropCloth);
    }

    public void playKoperSound()
    {
        _sfx.PlayOneShot(_closeKoper);
    }

    public void playWinSound()
    {
        _sfx.volume += 0.5f;
        _sfx.PlayOneShot(_winSFX);
    }

    public void stopBGM()
    {
        _bgMusic.volume -= 0.3f;
    }


}
