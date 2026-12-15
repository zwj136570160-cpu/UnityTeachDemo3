using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    //血量、波数、金币
    public Image imgHP;
    public Text txtHP;

    public Text txtWave;
    public Text txtMoney;

    //hp的初始宽
    public float hpW = 500;

    public Button btnQuit;

    //下方造塔组合控件的父对象 用于控制显隐
    public Transform botTrans;

    //管理三个复合控件
    public List<TowerBtn> towerBtns = new List<TowerBtn>();

    public override void Init()
    {
        //监听按钮事件
        btnQuit.onClick.AddListener(() =>
        {
            //隐藏游戏界面
            UIManger.Instance.HidePanel<GamePanel>();
            //返回到开始界面
            SceneManager.LoadScene("BeginScene");
            //其他
        });

        //隐藏下方和造塔相关的ui
        botTrans.gameObject.SetActive(false);
    }

    /// <summary>
    /// 更新安全区域血量
    /// </summary>
    /// <param name="hp">当前血量</param>
    /// <param name="maxHP">最大血量</param>
    public void UpdataTowerHp(int hp, int maxHP)
    {
        txtHP.text = $"{hp}/{maxHP}";
        (imgHP.transform as RectTransform).sizeDelta = new Vector2((float)hp / maxHP * hpW, 38);
    }

    /// <summary>
    /// 更新剩余波束
    /// </summary>
    /// <param name="nowNum">当前波数</param>
    /// <param name="maxNum">最大波数</param>
    public void UpdataWaveNum(int nowNum, int maxNum)
    {
        txtWave.text = $"{nowNum}/{maxNum}";
    }

    /// <summary>
    /// 更新当前拥有的金币
    /// </summary>
    /// <param name="money">当前获得的金币</param>
    public void UpdateMoney(int money)
    {
        txtMoney.text = money.ToString();
    }

    
}
