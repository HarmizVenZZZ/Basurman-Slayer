using UnityEngine;

public class ItemDataSkill : ItemDataEquip
{
    public int damage;
    public float cooldown;  // in seconds;
    public int manaCost;
    public string soundInteract;
    public float soundInteractVolume = 0;
    public void Use()
    {
        //sounds.PlayAttack(atkSpeed);
        Projectile prj = Projectile.Create(
            PlayerController.Instance.transform.position,
            5,
            5,
            (
                Utils.Vector3WithoutY(MouseController.position) -
                Utils.Vector3WithoutY(PlayerController.Instance.transform.position)
            ).normalized,
            PhysMaskType.Enemy,
            ProjectileID.Default
            );
        prj.damage = damage;
        //Debug.Log("Damage: "+ prj.damage);    // debug attack value
    }
    public static new ItemDataSkill LoadFromJson(string text)
    {
        ItemDataSkill data = JsonUtility.FromJson<ItemDataSkill>(text);
        data.actionsEquip = StatusActionApply.GetActionsFromContainer(data.actionsJson);
        return data;
    }
}
