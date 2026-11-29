using UnityEngine;

public class ProjectileAnimator : MonoBehaviour
{
    [Header("Components")]
    public SpriteRenderer sprite;
    int currentFrame = -1;

    [Header("Parameters")]
    public float degreeX = 60;
    // Frame
    public Sprite[] frames = new Sprite[0];
    public float frameTime = 0.2f;
    float time = 0;
    void Start()
    {
        if (frames.Length == 0)
        {
            enabled = false;
            return;
        }
        SetNextFrame();

    }
    void CountTime()
    {
        time += Time.deltaTime;
        if (time >= frameTime)
        { 
            time -= frameTime;
            SetNextFrame();
        }
    }
    void Update()
    {
        CountTime();
    }
    void SetNextFrame()
    {
        currentFrame = (int)Mathf.Repeat(currentFrame+1, frames.Length);
        sprite.sprite = frames[currentFrame];
    }
    public void Rotate(Vector3 target)
    {
        Vector2 dir2D = Utils.Vector2FromVector3(target);
        Quaternion targetRotation = Quaternion.FromToRotation(Vector3.right, dir2D);
        Vector3 euler = targetRotation.eulerAngles;

        sprite.transform.rotation = Quaternion.Euler(degreeX, euler.y, euler.z);
    }
}
