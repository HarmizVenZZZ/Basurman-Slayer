using UnityEngine;
using UnityEngine.Events;

public class Room : MonoBehaviour
{
    public Transform playerStartPosition;
    public RoomExit[] exits = new RoomExit[0];
    void Start()
    {
    }
    public void MovePlayerToStart()
    {
        if (PlayerController.Instance)
        PlayerController.Instance.agent.Warp(playerStartPosition.position);
    }
    public void Activate()
    {
        gameObject.SetActive(true);
    }
    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
