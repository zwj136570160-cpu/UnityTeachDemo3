using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button btnClose;
    public Toggle togMusic;
    public Toggle togSound;
    public Slider slideMusic;
    public Slider sliderSound;

    public override void Init()
    {
        //初始化面板显示内容，根据本地存储的设置数据来初始化
        MusicData data = GameDataMgr.Instance.musicData;

        //初始化开关控件的状态
        togMusic.isOn = data.musicOpen;
        togSound.isOn = data.soundOpen;
        //初始化拖动条控件的大小
        slideMusic.value = data.musicValue;
        sliderSound.value = data.soundValue;

        btnClose.onClick.AddListener(() =>
        {
            //为了节约性能 只有设置完成后 关闭时才会去记录数据
            GameDataMgr.Instance.SaveMusicData();

            //隐藏设置面板
            UIManger.Instance.HidePanel<SettingPanel>();
        });

        togMusic.onValueChanged.AddListener((v) =>
        {
            //背景音乐进行开关
            BKMusic.Instance.SetIsOpen(v);

            //记录开关的数据
            GameDataMgr.Instance.musicData.musicOpen = v;
        });

        togSound.onValueChanged.AddListener((v) =>
        {
            //记录音效开关数据
            GameDataMgr.Instance.musicData.soundOpen = v;
        });

        slideMusic.onValueChanged.AddListener((v) =>
        {
            //让背景音乐大小进行改变
            BKMusic.Instance.ChangeValue(v);

            //记录背景音乐大小数据
            GameDataMgr.Instance.musicData.musicValue = v;
        });

        sliderSound.onValueChanged.AddListener((v) =>
        {
            //记录音效大小数据
            GameDataMgr.Instance.musicData.soundValue = v;
        });
    }
}
