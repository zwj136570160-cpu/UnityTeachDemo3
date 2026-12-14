using UnityEngine;
using UnityEngine.UI;

public class ChooseScenePanel : BasePanel
{
    //按钮
    public Button btnLeft;
    public Button btnRight;
    public Button btnStart;
    public Button btnBack;

    //用于文本和图片更新
    public Text txtInfo;
    public Image imgScene;

    private int nowIndex;
    private SceneInfo nowSceneInfo;

    public override void Init()
    {
        btnLeft.onClick.AddListener(() =>
        {
            --nowIndex;
            if (nowIndex < 0)
            {
                nowIndex = GameDataMgr.Instance.sceneInfoList.Count - 1;
            }
            ChangeScene();
        });

        btnRight.onClick.AddListener(() =>
        {
            ++nowIndex;
            if (nowIndex >= GameDataMgr.Instance.sceneInfoList.Count)
            {
                nowIndex = 0;
            }
            ChangeScene();
        });

        btnStart.onClick.AddListener(() =>
        {
            //隐藏当前面板
            UIManger.Instance.HidePanel<ChooseScenePanel>();
            //切场景

        });

        btnBack.onClick.AddListener(() =>
        {
            //隐藏当前面板
            UIManger.Instance.HidePanel<ChooseScenePanel>();
            //显示选角面板
            UIManger.Instance.ShowPanel<ChooseHeroPanel>();
        });

        //一打开面板就需要初始化更新数据
        ChangeScene();
    }

    /// <summary>
    /// 切换界面显示的场景信息
    /// </summary>
    public void ChangeScene()
    {
        nowSceneInfo = GameDataMgr.Instance.sceneInfoList[nowIndex];
        //更新图片和文字信息
        imgScene.sprite = Resources.Load<Sprite>(nowSceneInfo.imgRes);
        txtInfo.text = $"名称：\n{nowSceneInfo.name}\n\n描述：\n{nowSceneInfo.tips}";
    }

    
}
