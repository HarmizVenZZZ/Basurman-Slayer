using System.Collections.Generic;
using UnityEngine;

public class RM : MonoBehaviour
{
    public static Dictionary<string, Sprite> sprites;
    public static Dictionary<string, AudioClip> sounds;
    public static void Init(string[] pathesSprites, string[] pathesSounds) {
        sprites = new Dictionary<string, Sprite>();
        foreach (string path in pathesSprites)
        {
            Sprite sprite = Resources.Load<Sprite>(path);
            if (sprite == null) Debug.Log("Error on loading: "+path);
            sprites.Add(path, sprite);
        }
        sounds = new Dictionary<string, AudioClip>();
        foreach (string path in pathesSounds)
        {
            AudioClip sound = Resources.Load<AudioClip>(path);
            sounds.Add(path, sound);
        }
    }
}
