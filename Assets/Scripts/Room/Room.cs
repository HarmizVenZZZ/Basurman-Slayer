using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform playerStartPosition;
    public void MovePlayerToStart()
    {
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
