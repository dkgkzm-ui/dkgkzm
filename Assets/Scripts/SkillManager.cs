using UnityEngine;
using UnityEngine.UIElements;

public class SkillManager : MonoBehaviour
{
    public PanelRenderer panelRenderer;
    public TowerManager towerManager;

    public float cooldown = 15.0f;
    public float buffDuration = 7.0f;
    public float attackDelayReduction = 0.2f;
    public bool startOnCooldown = false;

    float cooldownTimer = 0f;
    float buffTimer = 0f;
    Button skillBtn;

    void Start()
    {
        TowerAttack.attackDelayReduction = 0f;
        cooldownTimer = startOnCooldown ? cooldown : 0f;
        if (panelRenderer != null)
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }
    }

    void OnDestroy()
    {
        TowerAttack.attackDelayReduction = 0f;
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        skillBtn = root.Q<Button>("SkillBtn");
        if (skillBtn != null)
        {
            skillBtn.clicked += UseSkill;
        }
        UpdateSkillUI();
    }

    void Update()
    {
        if (Gamemanager.instance != null && Gamemanager.instance.isGameOver)
        {
            if (skillBtn != null) skillBtn.SetEnabled(false);
            return;
        }

        if (buffTimer > 0f)
        {
            buffTimer -= Time.deltaTime;
            if (buffTimer <= 0f)
            {
                buffTimer = 0f;
                TowerAttack.attackDelayReduction = 0f;
            }
        }

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer < 0f) cooldownTimer = 0f;
        }

        UpdateSkillUI();
    }

    void UpdateSkillUI()
    {
        if (skillBtn == null) return;

        bool hasLv1Tower = towerManager != null && towerManager.HasLevel1Tower();
        bool isReady = cooldownTimer <= 0f && hasLv1Tower;

        skillBtn.SetEnabled(isReady);

        if (cooldownTimer > 0f)
        {
            skillBtn.text = Mathf.CeilToInt(cooldownTimer) + "s";
        }
        else
        {
            skillBtn.text = "";
        }
    }

    void UseSkill()
    {
        if (cooldownTimer > 0f) return;
        if (towerManager == null || !towerManager.HasLevel1Tower()) return;

        buffTimer = buffDuration;
        TowerAttack.attackDelayReduction = attackDelayReduction;

        cooldownTimer = cooldown;
        UpdateSkillUI();
    }
}
