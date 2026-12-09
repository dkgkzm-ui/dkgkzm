using NUnit.Framework.Internal;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class TowerManager : MonoBehaviour
{
    public Tilemap buildable;//포트폴리오에서 사용하라고 만든 기능,객체 지향    생각 타워를 건설 할 수 있도록 지정된 위치찾기용

    public GameObject towerPrefab;//건설할 타워의 프리팹

    public GameObject towerLv2Prefab;

    public GameObject towerLv3Prefab; // 3레벨 (서브 주인공)

    public GameObject towerLv4Prefab;

    Dictionary<Vector3Int, GameObject> placedTowers = new Dictionary<Vector3Int, GameObject>(); //타워가 현재 위치해 있는 좌표값, 그 좌표에 있는 타워

    //Ul요소

    public PanelRenderer panelRenderer;

    public Vector3 towerOffset;

    public Vector3 towerLv2Offset;

    public Vector3 towerLv3Offset;

    public Vector3 towerLv4Offset;

    VisualElement panel;

    Label infotext;

    Button upgradeBtn;

    Button sellBtn;

    Button closeBtn;

    Button splashBtn;

    Button electircBtn;
    //타워 선택을 위한 변수
    Vector3Int selectedCellpos;//마지막으로 선택한 타워가 들어있는 타일좌표
    GameObject selectedTower;//마지막으로 선택한 타워

  
   

    void Start()
    {
        panelRenderer.RegisterUIReloadCallback(Play);
    }
    void Play(PanelRenderer renderer, VisualElement root, int version)
    {
        panel = root.Q<VisualElement>("panel");
        infotext = root.Q<Label>("infoText");
        upgradeBtn = root.Q<Button>("UpgradeBtn");
        sellBtn = root.Q<Button>("SellBtn");
        closeBtn = root.Q<Button>("CloseBtn");
        splashBtn = root.Q<Button>("SplashBtn");
        electircBtn = root.Q<Button>("ElectricBtn");

        closeBtn.clicked += ClosePanel;
        sellBtn.clicked += Sell;
        upgradeBtn.clicked += TowerUpgrade;
        if (splashBtn != null) splashBtn.clicked += SplashUpgrade;
        if (electircBtn != null) electircBtn.clicked += ElectricUpgrade;

        ClosePanel();
    }

    //infoText를 갱신하는 메서드
    void InfoText()
    {
        TowerUpgrade upgrade = selectedTower.GetComponent<TowerUpgrade>();
        if (upgrade.level == 1)
        {
            upgradeBtn.style.display = DisplayStyle.Flex;
            if (splashBtn != null) splashBtn.style.display = DisplayStyle.None;
            if (electircBtn != null) electircBtn.style.display = DisplayStyle.None;
            infotext.text = "Tower LV: " + upgrade.level;
        }
        else if (upgrade.level == 2)
        {
            upgradeBtn.style.display = DisplayStyle.None;
            if (splashBtn != null) splashBtn.style.display = DisplayStyle.Flex;
            if (electircBtn != null) electircBtn.style.display = DisplayStyle.None;
            infotext.text = upgrade.towerType + " LV: " + upgrade.level;
        }
        else if (upgrade.level == 3)
        {
            upgradeBtn.style.display = DisplayStyle.None;
            if (splashBtn != null) splashBtn.style.display = DisplayStyle.None;
            if (electircBtn != null) electircBtn.style.display = DisplayStyle.Flex;
            infotext.text = upgrade.towerType + " LV: " + upgrade.level;
        }
        else
        {
            upgradeBtn.style.display = DisplayStyle.None;
            if (splashBtn != null) splashBtn.style.display = DisplayStyle.None;
            if (electircBtn != null) electircBtn.style.display = DisplayStyle.None;
            infotext.text = upgrade.towerType + " LV MAX";
        }
    }

    TowerUpgrade ReplaceSelectedTower(GameObject nextPrefab, Vector3 offset)
    {
        Vector3 center = buildable.GetCellCenterWorld(selectedCellpos);
        Destroy(selectedTower);

        GameObject newTower = Instantiate(nextPrefab, center + offset, nextPrefab.transform.rotation);
        placedTowers[selectedCellpos] = newTower;
        selectedTower = newTower;

        return newTower.GetComponent<TowerUpgrade>();
    }

    void SplashUpgrade()
    {
        if (selectedTower == null) return;

        TowerUpgrade upgrade = selectedTower.GetComponent<TowerUpgrade>();
        if (upgrade.level != 2) return;
        if (!Gamemanager.instance.BuyGold(30)) return;

        if (towerLv3Prefab != null)
        {
            TowerUpgrade newUpgrade = ReplaceSelectedTower(towerLv3Prefab, towerLv3Offset);
            newUpgrade.level = 2;
            newUpgrade.UpgradeSplash();
        }
        else
        {
            upgrade.UpgradeSplash();
        }

        InfoText();
    }

    void ElectricUpgrade()
    {
        if (selectedTower == null) return;

        TowerUpgrade upgrade = selectedTower.GetComponent<TowerUpgrade>();
        if (upgrade.level != 3) return;
        if (!Gamemanager.instance.BuyGold(30)) return;

        if (towerLv4Prefab != null)
        {
            TowerUpgrade newUpgrade = ReplaceSelectedTower(towerLv4Prefab, towerLv4Offset);
            newUpgrade.level = 3;
            newUpgrade.UpgradeElectric();
        }
        else
        {
            upgrade.UpgradeElectric();
        }

        InfoText();
    }

    void TowerUpgrade()
    {
        if (selectedTower == null) return;

        TowerUpgrade upgrade = selectedTower.GetComponent<TowerUpgrade>();

        if (upgrade.level >= upgrade.maxLevel)
        {
            InfoText();
            return;
        }
        if (!Gamemanager.instance.BuyGold(30))
        {
            return;
        }
        if (upgrade.level == 1 && towerLv2Prefab != null)
        {
            TowerUpgrade newUpgrade = ReplaceSelectedTower(towerLv2Prefab, towerLv2Offset);
            newUpgrade.Upgrade();
        }
        else if (upgrade.level == 2 && towerLv3Prefab != null)
        {
            TowerUpgrade newUpgrade = ReplaceSelectedTower(towerLv3Prefab, towerLv3Offset);
            newUpgrade.level = 2; // 2에서 3으로 올라가도록 맞춤!
            newUpgrade.UpgradeSplash();
        }
        else if (upgrade.level == 3 && towerLv4Prefab != null)
        {
            TowerUpgrade newUpgrade = ReplaceSelectedTower(towerLv4Prefab, towerLv4Offset);
            newUpgrade.level = 3;
            newUpgrade.UpgradeElectric();
        }
        else
        {
            upgrade.Upgrade();
        }
        InfoText();

    }
    void ClosePanel()
    {
        panel.style.display = DisplayStyle.None;
    }

    void Sell()
    {
        Gamemanager.instance.AddGold(30);
        placedTowers.Remove(selectedCellpos);
        Destroy(selectedTower);
        selectedTower = null;
        ClosePanel();
        
        
        //화면상의 타워삭제
        //변수상의 타워삭제
    }
    void Update()
    {
        if (Gamemanager.instance != null && Gamemanager.instance.isGameOver) return;

        if (Input.GetMouseButtonDown(0))
        {
            //타워 건설
            PlaceTower();
            

        }
    }
    void PlaceTower()
    {
        
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;       //카메라 표면을 클릭하고 있는 상황이니 지표면으로 바꿔주려면 z값을 0으로 변환
        //마우스 클릭 좌표값을 TileMap을 통해 타일의 좌표값으로 변환
        Vector3Int cellPos = buildable.WorldToCell(mousePos);// 좌표를 보다 편하게 보기 위해서
        bool check = buildable.HasTile(cellPos);
        
        if (buildable.HasTile(cellPos) == false)
        {
            Debug.Log("여기는 타워를 건설할 수 없는 곳입니다.");
            return;
        }
        if (placedTowers.ContainsKey(cellPos) == true)
        {
            
            SelectTower(cellPos, placedTowers[cellPos]);
            return;
            
        }
        if (Gamemanager.instance.BuyGold(60)== false)
        {
            return;
        }
        Vector3 center = buildable.GetCellCenterWorld(cellPos);// 해당 칸이 가지고 있는 중앙 좌표값
        GameObject newTower = Instantiate(towerPrefab, center+towerOffset, towerPrefab.transform.rotation);
        placedTowers.Add(cellPos, newTower);
        
        
    }
    void SelectTower(Vector3Int key, GameObject towerObj)
    {
        selectedCellpos = key;
        selectedTower = towerObj;
        panel.style.display = DisplayStyle.Flex;
        InfoText();
    }

    public bool HasLevel1Tower()
    {
        foreach (GameObject tower in placedTowers.Values)
        {
            if (tower == null) continue;
            TowerUpgrade upgrade = tower.GetComponent<TowerUpgrade>();
            if (upgrade != null && upgrade.level == 1)
            {
                return true;
            }
        }
        return false;
    }

    public Vector3 GetLevel1TowerPosition()
    {
        foreach (GameObject tower in placedTowers.Values)
        {
            if (tower == null) continue;
            TowerUpgrade upgrade = tower.GetComponent<TowerUpgrade>();
            if (upgrade != null && upgrade.level == 1)
            {
                return tower.transform.position;
            }
        }
        return Vector3.zero;
    }
}

