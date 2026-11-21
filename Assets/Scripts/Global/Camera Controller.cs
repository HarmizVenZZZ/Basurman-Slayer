using UnityEngine;

public class CameraController : MonoBehaviour
{
    //
    public static CameraController Instance { get; private set; }
    public static Vector3 startPosition = Vector3.zero;
    private void Start()
    {
        Instance = this;
        SetPosition(startPosition);
    }
    public static Vector3 GetPosition()
        => Instance.transform.position;
    public static bool SetPosition(Vector3 position)
    {
        if (Instance)
        {
            Instance.transform.position = position;
            return true;
        }
        return false;
    }
    public static bool MoveToPlayer()
    {
        if (!PlayerController.Instance) return false;
        return SetPosition(PlayerController.GetPosition());
    }
    // Follow Target 
    public enum TargetType
    {
        Noone,
        Player,
        Transform
    }
    public TargetType followTarget = TargetType.Player;
    public Vector3 GetTargetVector()
    {
        if (followTarget == TargetType.Player)
        {
            if (PlayerController.Instance) return PlayerController.GetPosition();
        }
        if (followTarget == TargetType.Transform)
        {
            if (followTransform) return followTransform.position;
        }
        return GetPosition();
    }
    public Transform followTransform;
    // Move Mode
    public enum MoveMode
    { 
        Teleport,
        Follow
    }
    public MoveMode moveMode = MoveMode.Teleport;
    void MoveByMode(Vector3 position)
    {
        switch (moveMode)
        {
            case MoveMode.Teleport:
                MoveByTeleport(position);
                break;
            case MoveMode.Follow:
                MoveByFollow(position);
                break;
        }
    }
    void MoveByTeleport(Vector3 position)
    {
        SetPosition(position);
    }
    Vector3 _currentVelocity = Vector3.zero; 
    public float smoothTime = 0.25f;
    public float maxSpeed = Mathf.Infinity;
    void MoveByFollow(Vector3 position)
    {
        SetPosition(
            Vector3.SmoothDamp(
                GetPosition(),
                position,
                ref _currentVelocity,
                smoothTime,
                maxSpeed
                )
            );
    }
    void Update()
    {
        Vector3 target = GetTargetVector();
        MoveByMode(target);
    }
}
