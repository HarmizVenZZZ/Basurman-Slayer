using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackManager : MonoBehaviour
{
    public const float DIST_RING = 1f;
    public static EnemyAttackManager inst;

    [Header("Slots Config")]
    public int maxSlotsInRing = 8;

    private List<EnemyController> chasers = new List<EnemyController>();
    private Dictionary<EnemyController, int> assignedSlots = new Dictionary<EnemyController, int>();

    void Awake() => inst = this;
    // Chaser
    public void RegisterChaser(EnemyController enemy)
    {
        if (enemy == null) return;
        if (chasers.Contains(enemy)) return;

        chasers.Add(enemy);

        if (!assignedSlots.ContainsKey(enemy))
        {
            int slot = FindFreeSlot();
            if (slot != -1)
            {
                assignedSlots[enemy] = slot;
            }
        }
    }

    public void UnregisterChaser(EnemyController enemy)
    {
        chasers.Remove(enemy);
        assignedSlots.Remove(enemy);
    }

    public int GetChaserIndex(EnemyController enemy) => chasers.IndexOf(enemy);
    // Slot
    public int RequestSlot(EnemyController enemy)
    {
        if (!PlayerController.IsExists()) return -1;
        if (enemy == null || !enemy.stats.IsAlive()) return -1;

        return assignedSlots.TryGetValue(enemy, out int slot) ? slot : -1;
    }

    public void ReleaseSlot(EnemyController enemy)
    {
        assignedSlots.Remove(enemy);
    }

    private int FindFreeSlot()
    {
        HashSet<int> taken = new HashSet<int>(assignedSlots.Values);
        for (int i = 0; i < maxSlotsInRing; i++)
        {
            if (!taken.Contains(i)) return i;
        }
        return -1;
    }
    //
    public Vector3 GetSlotWorldPosition(Vector3 playerPos, int slotIndex, float radius)
    {
        float angle = (360f / maxSlotsInRing) * slotIndex * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
        Vector3 target = playerPos + offset;

        UnityEngine.AI.NavMeshHit hit;
        if (UnityEngine.AI.NavMesh.SamplePosition(target, out hit, 2.0f, UnityEngine.AI.NavMesh.AllAreas))
        {
            return hit.position;
        }
        return target;
    }
}