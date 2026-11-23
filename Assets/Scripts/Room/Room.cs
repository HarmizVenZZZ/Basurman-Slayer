using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Events;

public class Room : MonoBehaviour
{
    public Transform playerStartPosition;
    public RoomExit[] exits = new RoomExit[0];
    public NavMeshSurface navMesh;
    public RoomMarker[] markers = new RoomMarker[0];
    void Start()
    {
    }
    public void DeployMarkers()
    {
        if (markers != null)
        {
            foreach (RoomMarker marker in markers)
            {
                if (marker.gameObject.activeInHierarchy) marker.Deploy();
            }
            markers = null;
        }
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
