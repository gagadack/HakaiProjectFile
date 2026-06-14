using UnityEngine;
using TMPro;


public class NewSkillButton : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI NameText;
    [SerializeField] TextMeshProUGUI InfoText;
    [SerializeField] UnityEngine.UI.Image IconImage;
    [SerializeField] Sprite[] SkillIcons;


    int thisSkillId;

    GameObject LvUpManagerObject;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // レベルアップのテキストを設定
    public void SetText(int skillId, string name, string info, string upperName, float beforeValue, float afterValue, int newLevel)
    {

        // スキルIDが-1ならゴールド獲得の選択肢として表示
        if (skillId == -1)
        {
            NameText.text = "ゴールド×1000";
            float displayRate = afterValue / beforeValue;
            InfoText.text = "";
            thisSkillId = skillId;
        }
        else
        {
            // スキルの選択肢として表示
            NameText.text = $"{name} Lv.{newLevel}";
            float displayRate = afterValue / beforeValue;
            InfoText.text = $"{info}\n{upperName} <color=#FFFF00>{beforeValue}%</color>➡<color=#FFFF00>{afterValue}%</color>";
            thisSkillId = skillId;
        }

        if (IconImage != null && SkillIcons != null && SkillIcons.Length > thisSkillId)
        {
            IconImage.sprite = SkillIcons[thisSkillId];
        }

    }

    public void SetLvUpManagerObject(GameObject lvUpManagerObject)
    {
        LvUpManagerObject = lvUpManagerObject;
    }
    
    // ボタンがクリックされたときの処理
    public void OnClick()
    {
        LvUpManager lvUpManager = LvUpManagerObject.GetComponent<LvUpManager>();
        lvUpManager.SelectNewSkill(thisSkillId);
        
    }
}
