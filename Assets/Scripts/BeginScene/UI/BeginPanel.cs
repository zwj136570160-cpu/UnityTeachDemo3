using UnityEngine;
using UnityEngine.UI;

public class BeginPanel : BasePanel
{
    //开始
    public Button btnStart;
    //设置
    public Button btnSetting;
    //关于
    public Button btnAbout;
    //退出
    public Button btnQuit;

    public override void Init()
    {
        btnStart.onClick.AddListener(() =>
        {
            //播放摄像机左转动画 然后再显示选角面板
            Camera.main.GetComponent<CameraAnimator>().TurnLeft(() =>
            {
                UIManger.Instance.ShowPanel<ChooseHeroPanel>();
            });

            //隐藏开始界面
            UIManger.Instance.HidePanel<BeginPanel>();
        });

        btnSetting.onClick.AddListener(() =>
        {
            //显示设置界面
            UIManger.Instance.ShowPanel<SettingPanel>();
        });

        btnAbout.onClick.AddListener(() =>
        {
            //显示关于界面
        });

        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
