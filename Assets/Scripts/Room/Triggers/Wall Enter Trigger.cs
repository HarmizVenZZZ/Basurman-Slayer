using UnityEngine;
using UnityEngine.Events;

public class WallEnterTrigger : MonoBehaviour
{
    public Sprite[] frames;
    public SpriteRenderer sprite;
    public float frameTime = 0.05f;
    public int currentFrame = -1;
    float time;
    public readonly UnityEvent onAnimationEnd = new UnityEvent();
    public bool animationOn = false;
    void CheckTime()
    {
        time += Time.deltaTime;
        if (time >= frameTime)
        {
            time -= frameTime;
            FrameUpdate();
        }
    }

    void FrameUpdate()
    {
        if (currentFrame >= frames.Length - 1)
        {
            animationOn = false;
            onAnimationEnd.Invoke();
            gameObject.SetActive(false);
            RoomController.Instance.roomActive.UpdateNavMesh();
        }
        currentFrame = (int)Mathf.Repeat(currentFrame + 1, frames.Length);
        sprite.sprite = frames[currentFrame];
    }
    
    void Start()
    {
        RoomController.Instance.roomActive.exitCondition.onOpen.AddListener(OnOpen);
    }
    void OnOpen()
    {
        animationOn = true;
    }
    void Update()
    {
        if (animationOn)
        {
            CheckTime();
        }
    }
}
