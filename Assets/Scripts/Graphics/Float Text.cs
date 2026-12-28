using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class FloatText : MonoBehaviour
{
    static FloatText prefab;
    public TextMeshProUGUI text;
    public Vector3 speed;
    public float sizeAdd;
    public float time;
    public float timeMax;
    public float angle;
    public Color colorDamage = Color.red;
    public Color colorXp = Color.purple;
    private void Update()
    {
        float p = time / timeMax;
        float alpha = Mathf.Cos((1 - time / timeMax) * Mathf.PI * 0.5f);
        text.color = Utils.ChangeAlpha(text.color, alpha);
        transform.localScale = new Vector3(p, p, p) * sizeAdd;
        time -= Time.deltaTime;
        transform.position += speed * Time.deltaTime;
        if (time <= 0) Destroy(gameObject);
    }
    public static FloatText Create(Vector3 position, float speed, float time, float sizeAdd, string text)
    {
        if (!prefab) prefab = Resources.Load<FloatText>("Prefabs/Float Text");
        FloatText inst = Instantiate(prefab);
        inst.transform.position = position;
        inst.speed = Utils.GetVector3FromAngle(Random.Range(0, 360)) * speed;
        inst.time = time;
        inst.timeMax = time;
        inst.sizeAdd = sizeAdd;
        inst.text.text = text;
        return inst;
    }
    public static FloatText CreateDamageText(Vector3 position, float damage)
    { 
        damage = Mathf.CeilToInt(damage);
        FloatText inst = Create(
            position + new Vector3(0, 1, 0),
            EnemyParameteres.inst.fTextSpeed,
            EnemyParameteres.inst.fTextTime,
            EnemyParameteres.inst.fTextSizeAdd,
            "-" + damage);
        inst.text.color = inst.colorDamage;
        return inst;
    }
    public static FloatText CreateXpText(Vector3 position, float xp)
    {
        FloatText inst = Create(
            position + new Vector3(0, 1, 0),
            EnemyParameteres.inst.fTextSpeed,
            EnemyParameteres.inst.fTextTime,
            EnemyParameteres.inst.fTextSizeAdd,
            $"+{xp}xp");
        inst.text.color = inst.colorXp;
        return inst;
    }
}
