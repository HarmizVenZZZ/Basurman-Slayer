using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour, IPhysUnit
{
    #region Singleton & Static
    public static PlayerController Instance { get; private set; }
    public static Vector3 scaleFlipLeft = new Vector3(-1, 1, 1);
    public static Vector3 scaleFlipRight = new Vector3(1, 1, 1);
    public static bool isControllable = true;

    #endregion

    #region References
    [Header("Components")]
    public SpriteSortContainer spriteSortContainer;
    public SpriteSortContainer GetSpriteSortContainer() => spriteSortContainer;
    public Animator animator;
    public AnimationEventCollector animEvents;
    public PhysMaskUnit physMask;
    public SoundCollector sounds;
    public ParticleSystem particlesLevel;
    public Transform transformFlip;
    public NavMeshAgent agent;
    public PlayerStats stats;

    [Header("Combat")]
    [SerializeField] private float atkSpeed = 1f;
    [SerializeField] private float prjSpeed = 10f;
    [SerializeField] private float prjDist = 5f;
    [SerializeField] private Projectile prjPrefab;
    #endregion

    #region State
    private bool isAttacking = false;
    bool isMoving = false;
    #endregion
    private void Awake()
    {
        Instance = this;
        // Events
        animEvents.onAttackHit.AddListener(OnAttackHit);
        animEvents.onAttackRelax.AddListener(OnAttackRelax);
        animEvents.onFootstep.AddListener(sounds.PlayFootStep);
        //
        physMask.host = this;
        //
        particlesLevel.Play();
        particlesLevel.Stop();
        //
        PlayerStats.Instance.statDexterity.UpdateAnimatorValue();
    }
    void Update()
    {
        HandleMovement();
        InputAttack();
    }
    #region Movement
    private void HandleMovement()
    {
        Vector3 move = Vector3.zero;
        if (isControllable)
        {
            if (Input.GetKey(KeyCode.A))
            {
                move += Vector3.left;
            }
            if (Input.GetKey(KeyCode.D))
            {
                move += Vector3.right;
            }
            if (Input.GetKey(KeyCode.W))
            {
                move += Vector3.forward;
            }
            if (Input.GetKey(KeyCode.S))
            {
                move += Vector3.back;
            }
        }
        bool isMoving = move != Vector3.zero;

        if (isMoving)
        {
            // Animation
            animator.SetFloat("MoveSpeed", PlayerStats.Instance.moveSpeed / PlayerStatSpeed.ANIMATION_PROP);
            if (move.x > 0) transformFlip.localScale = scaleFlipRight;
            else if (move.x < 0) transformFlip.localScale = scaleFlipLeft;
            // Move
            Vector3 movement = move.normalized * PlayerStats.Instance.moveSpeed * Time.deltaTime;
            agent.Move(movement);
        }
        else
        {
            agent.velocity = Vector3.zero;
            sounds.ZeroingTimeOfFootstep();
        }
        if (this.isMoving != isMoving)
        {
            this.isMoving = isMoving;
            if (isMoving) animator.Play("Walk", 0, EnemyParameteres.inst.animNormTime);
            else animator.Play("Idle", 0, EnemyParameteres.inst.animNormTime);
        }
    }
    #endregion

    #region Combat
    void InputAttack()
    {
        if (isControllable)
        {
            if (!isAttacking)
            {
                if (UI.FreeSpaceController.inst.mouseLeftClicked)
                {
                    if (PlayerStats.Instance.weapon.IsEmpty)
                    {
                        ShowNoWeaponError();
                    }
                    else
                    {
                        isAttacking = true;
                        animator.Play("Attack", 1);
                    }
                }
            }
            else
            {
                // Stop Attack if no weapon
                if (PlayerStats.Instance.weapon.IsEmpty)
                {
                    animator.Play("Attack", 1, 0);
                    animator.Play("NOONE", 1);
                    UI.FreeSpaceController.inst.LeftClickZeroing();
                    isAttacking = false;
                }
            }
        }
    }
    void OnAttackHit()
    {
        Sound.Play3D("Sounds/Attack/Sword Swing 1", 0.37f, transform.position);
        Projectile prj = Projectile.Create(
            transform.position,
            prjSpeed,
            prjDist,
            (
                Utils.Vector3WithoutY(MouseController.position) -
                Utils.Vector3WithoutY(transform.position)
            ).normalized,
            PhysMaskType.Enemy,
            ProjectileID.SwordSwing
            );
        prj.damage = PlayerStats.Instance.GetDamageValueMultiplied();
        //Debug.Log("Damage: "+ prj.damage);    // debug attack value
    }
    void OnAttackRelax()
    {
        isAttacking = false;
    }

    #endregion

    #region UI & Helpers
    private void ShowNoWeaponError()
    {
        UI.FloatText txt = UI.FloatText.Create();
        txt.text.text = "No weapon!";
        txt.text.color = Color.red;

        txt.rectTransform.anchoredPosition = CursorController.inst.rectTransform.anchoredPosition;

        txt.lifeTime = 0.5f;
        txt.lifeTimeMax = 0.5f;

        Sound.Play("Sounds/UI/Error", 1f);

        UI.FreeSpaceController.inst.LeftClickZeroing();
    }
    #endregion

    #region Public Utils
    public static bool IsExists()
        => Instance;
    public static Vector3 GetPosition()
        => Instance.transform.position;
    #endregion
}
