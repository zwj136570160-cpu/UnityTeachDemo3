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
            //隐藏自己 显示选角面板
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
