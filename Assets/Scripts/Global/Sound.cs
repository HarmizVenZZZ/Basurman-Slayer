using UnityEngine;

public class Sound : MonoBehaviour
{
    public AudioSource audio;
    void Update()
    {
        if (!audio.isPlaying && Application.isFocused)
        {
            Destroy(gameObject);
        }
    }
    static Sound prefab;
    public static Sound Play(string name, float volume)
    {
        if (!prefab) prefab = Resources.Load<Sound>("Prefabs/Global/Sound");
        Sound sound = Instantiate<Sound>(prefab);
        sound.audio.clip = RM.sounds[name];
        sound.audio.volume = volume;
        sound.audio.Play();
        return null;
    }
    static Sound prefab3D;
    public static Sound Play3D(string name, float volume, Vector3 position)
    {
        if (!prefab3D) prefab3D = Resources.Load<Sound>("Prefabs/Global/Sound 3D");
        Sound sound = Instantiate<Sound>(prefab3D);
        sound.audio.clip = RM.sounds[name];
        sound.audio.volume = volume;
        sound.transform.position = position;
        sound.audio.Play();
        return null;
    }
}
