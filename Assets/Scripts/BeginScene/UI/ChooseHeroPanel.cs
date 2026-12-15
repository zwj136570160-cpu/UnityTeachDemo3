using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChooseHeroPanel : BasePanel
{
    //左右切换按钮
    public Button btnLeft;
    public Button btnRight;

    //解锁按钮
    public Button btnUnLock;
    public Text txtUnLock;

    //开始和返回按钮
    public Button btnStart;
    public Button btnBack;

    //拥有的钱
    public Text txtMoney;

    //玩家的名字
    public Text txtName;

    //英雄预设体位置
    private Transform heroPos;

    //当前显示的游戏对象
    private GameObject heroObj;
    //当前使用的数据
    private RoleInfo nowRoleData;
    //当前使用数据的索引
    private int nowIndex;

    public override void Init()
    {
        //找到场景中放置预设体的位置
        heroPos = GameObject.Find("HeroPos").transform;

        //更新玩家拥有的游戏币
        txtMoney.text = GameDataMgr.Instance.playerData.haveMoney.ToString();

        btnLeft.onClick.AddListener(() =>
        {
            --nowIndex;
            if (nowIndex < 0)
                nowIndex = GameDataMgr.Instance.roleInfoList.Count - 1;
            //模型的更新
            ChangeHero();
        });

        btnRight.onClick.AddListener(() =>
        {
            ++nowIndex;
            if (nowIndex >= GameDataMgr.Instance.roleInfoList.Count)
                nowIndex = 0;
            //模型的更新
            ChangeHero();
        });

        btnUnLock.onClick.AddListener(() =>
        {
            //点击解锁按钮
            PlayerData data = GameDataMgr.Instance.playerData;
            //游戏币足够时
            if (data.haveMoney >= nowRoleData.lockMoney)
            {
                //购买逻辑
                //减去花费
                data.haveMoney -= nowRoleData.lockMoney;
                //更新界面显示的游戏币
                txtMoney.text = data.haveMoney.ToString();
                //记录购买的ID
                data.buyHero.Add(nowRoleData.id);
                //保存数据
                GameDataMgr.Instance.SavePlayerData();
                //更新解锁按钮
                UpdateLockBtn();

                //提示面板 显示购买成功
                UIManger.Instance.ShowPanel<TipPanel>().ChangeInfo("购买成功");
            }
            else
            {
                //提示面板 显示游戏币不足
                UIManger.Instance.ShowPanel<TipPanel>().ChangeInfo("金钱不足");
            }
        });

        btnStart.onClick.AddListener(() =>
        {
            //记录当前选择的角色
            GameDataMgr.Instance.nowSelRole = nowRoleData;

            //隐藏自己 显示场景选择界面
            UIManger.Instance.HidePanel<ChooseHeroPanel>();
            UIManger.Instance.ShowPanel<ChooseScenePanel>();
        });

        btnBack.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManger.Instance.HidePanel<ChooseHeroPanel>();

            //切换摄像机动画，需要等摄像机转回后再显示开始界面
            Camera.main.GetComponent<CameraAnimator>().TurnRight(() =>
            {
                UIManger.Instance.ShowPanel<BeginPanel>();
            });
        });

        //更新模型显示
        ChangeHero();
    }

    /// <summary>
    /// 更新场景上要显示的模型和玩家名字
    /// </summary>
    private void ChangeHero()
    {
        if (heroObj != null)
        {
            Destroy(heroObj);
            heroObj = null;
        }

        //根据索引 取出数据
        nowRoleData = GameDataMgr.Instance.roleInfoList[nowIndex];
        //实例化对象 并且记录下来 方便下次切换时 删除
        heroObj =  Instantiate(Resources.Load<GameObject>(nowRoleData.res), heroPos.position, heroPos.rotation);
        //更新玩家名字
        txtName.text = nowRoleData.tips;

        //根据解锁相关数据 决定是否显示解锁按钮
        UpdateLockBtn();
    }

    /// <summary>
    /// 更新解锁按钮显示
    /// </summary>
    private void UpdateLockBtn()
    {
        //如果角色需要解锁并且没有解锁：显示解锁按钮，并且隐藏开始按钮
        if(nowRoleData.lockMoney > 0 && !GameDataMgr.Instance.playerData.buyHero.Contains(nowRoleData.id))
        {
            //更新解锁按钮显示 并更新游戏币
            btnUnLock.gameObject.SetActive(true);
            txtUnLock.text = $"￥{nowRoleData.lockMoney}";
            //隐藏开始按钮 因为角色没有解锁
            btnStart.gameObject.SetActive(false);
        }
        else
        {
            btnUnLock.gameObject.SetActive(false);
            btnStart.gameObject.SetActive(true);
        }
    }

    public override void HideMe(UnityAction callBack)
    {
        base.HideMe(callBack);
        //每次隐藏自己时 要把当前显示的3D模型角色 删除掉
        if(heroObj != null)
        {
            DestroyImmediate(heroObj);
            heroObj = null;
        }
    }

    
}
