using UnityEngine;
using UnityEngine.UI;

public class TipPanel : BasePanel
{
    public Button btnSure;
    public Text txtInfo;

    public override void Init()
    {
        btnSure.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManger.Instance.HidePanel<TipPanel>();
        });
    }

    /// <summary>
    /// 改变提示内容
    /// </summary>
    /// <param name="str"></param>
    public void ChangeInfo(string str)
    {
        txtInfo.text = str;
    }

    
}
