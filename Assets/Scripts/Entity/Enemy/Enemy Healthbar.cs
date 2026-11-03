using UnityEngine;
using UnityEngine.UI;
public class EnemyHealthbar : MonoBehaviour
{
    public EnemyStats stats;
    public Image imgFill;
    private void Start()
    {
        stats.onHealthChanged.AddListener(OnHealthChanged);
        OnHealthChanged();
    }
    void OnHealthChanged()
    {
        imgFill.fillAmount = stats.health / stats.healthMax;
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
