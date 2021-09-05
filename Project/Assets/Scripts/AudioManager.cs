using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [System.Serializable]
    private class Sound
    {
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)]
        public float volume = 1f;
        [Range(0.1f, 3f)]
        public float pitch = 1f;
        public bool loop;
        [HideInInspector] public AudioSource source;
    }

    [SerializeField] private Sound[] sounds;

    private void Awake()
    {
        GameManager.audio = this;
        
        foreach(var s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.playOnAwake = false;
            s.source.loop = s.loop;
        }
    }

    public void Play(string soundName)
    {
        foreach(var s in sounds)
        {
            if(s.name == soundName)
            {
                s.source.Play();
            }
        }
    }
}
