using UnityEngine;
/*
    Класс для хранения глобальных переменных
 */
public class EnemyParameteres : MonoBehaviour
{
    public static EnemyParameteres inst;
    public float animNormTime = 0.015f;
    // Random Walk
    public bool enableRandomWalk;
    public float randomWalkTimerMin = 1f;
    public float randomWalkTimerMax = 1.5f;
    public float randomWalkDistanceMin = 1f;
    public float randomWalkDistanceMax = 4f;
    //
    public float followDistance = 0.5f;
    //
    public float attackDistance = 1f;
    // Aggro
    public float aggroTimerMax = 0.5f;
    public float aggroDistance = 5f;
    public float aggroCancelDistance = 8f;
    // Projectile
    public float prjDistance = 2.5f;
    public float prjSpeed = 5;
    // Float Text
    public float fTextTime = 1;
    public float fTextSpeed = 0.2f;
    public float fTextSizeAdd = 1;
    void Awake()
    {
        inst = this;
    }
}
