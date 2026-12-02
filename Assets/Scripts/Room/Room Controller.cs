using System.Collections.Generic;
using UI;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    public static RoomController Instance { get; private set; }
    public Room[] roomPrefabs = new Room[0];
    public List<Room> roomsCreated = new List<Room>();
    public Room roomActive = null;
    public int[] roomSeq = new int[0];
    public int roomCurrent = -1;
    public bool bake = false;
    private void Update()
    {
        if (bake)
        {
            bake = false;
            roomsCreated[roomsCreated.Count - 1].navMesh.BuildNavMesh();
        }
    }
    // Init
    public GameObject[] prefabsToInit = new GameObject[0];
    void Init()
    {
        RoomExit.onExit.AddListener(OnRoomExit);
        foreach (GameObject obj in prefabsToInit)
        {
            Instantiate(obj);
        }
    }
    //
    public Room CreateRoom(int index)
    {
        Room room = Instantiate(roomPrefabs[index]);
        room.UpdateNavMesh();
        room.DeployMarkers();
        room.Deactivate();
        return room;
    }
    public void DeactivateCurrentRoom()
    {
        if (roomActive)
        {
            roomActive.Deactivate();
            roomActive = null;
        }
    }
    public void ActivateRoom(Room room)
    {
        DeactivateCurrentRoom();
        room.Activate();
        roomActive = room;
    }
    public void CreateNextRoom()
    {
        roomCurrent++;
        if (roomCurrent >= roomSeq.Length) roomCurrent = 0;
        Room room = CreateRoom(roomSeq[roomCurrent]);
        ActivateRoom(room);
        room.MovePlayerToStart();
        if (!CameraController.MoveToPlayer())
        {
            CameraController.startPosition = PlayerController.GetPosition();
        }
        roomsCreated.Add(room);
        if (TransitionController.Instance)
            TransitionController.SetMode(
                TransitionController.Mode.TransitionEnd, 
                0, 
                TransitionController.Instance.timeMax);
    }
    void Start()
    {
        Instance = this;
        Init();
        CreateNextRoom();
        PlayerController.Instance.agent.enabled = true;
        roomsCreated[roomsCreated.Count - 1].MovePlayerToStart();
        if (!CameraController.MoveToPlayer())
        {
            CameraController.startPosition = PlayerController.GetPosition();
        }
    }
    //
    void OnRoomExit()
    {
        DeactivateCurrentRoom();
        CreateNextRoom();
    }
    public static void AttachToActiveRoom(Transform transform)
    {
        transform.SetParent(Instance.roomActive.transform);
    }
}
