using System.Collections.Generic;
using UnityEngine;

public class UIManger
{
    //用于存储显示着的面板 每显示一个面板就会存入这个字典
    //隐藏面板时，直接获取字典中的对应面板 进行隐藏
    private Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();

    private static UIManger instance = new UIManger();
    public static UIManger Instance => instance;

    //场景中的Canvas对象 用于设置为面板的父对象
    private Transform canvasTrans;

    private UIManger()
    {
        //得到场景中的Canvas对象
        GameObject canvas = GameObject.Instantiate(Resources.Load<GameObject>("UI/Canvas"));
        canvasTrans = canvas.transform;
        //通过过场景不移除该对象 保证游戏过程中 只有一个Canvas对象
        GameObject.DontDestroyOnLoad(canvas);
    }

    //显示面板
    public T ShowPanel<T>() where T : BasePanel
    {
        //只需要保证泛型T的类型和面板预设体名字一样，就可以非常方便的使用
        string panelName = typeof(T).Name;

        //判断字典中是否有这个面板
        if (panelDic.ContainsKey(panelName))
            return panelDic[panelName] as T;

        //显示面板 根据面板名字 动态的创建预设体 设置父对象
        GameObject panelObj = GameObject.Instantiate(Resources.Load<GameObject>($"UI/{panelName}"));
        //把这个对象放到场景中的Canvas下
        panelObj.transform.SetParent(canvasTrans, false);

        //指向面板上 显示逻辑 并且应该保存到字典中
        T panel = panelObj.GetComponent<T>();
        //把面板脚本存储到字典中，方便后面的获取和隐藏
        panelDic.Add(panelName, panel);
        //调用自己的显示逻辑
        panel.ShowMe();

        return panel;
    }


    /// <summary>
    /// 隐藏面板
    /// </summary>
    /// <typeparam name="T">面板类型</typeparam>
    /// <param name="isFade">是否淡出完毕过后再删除面板 默认事true</param>
    public void HidePanel<T>(bool isFade = true) where T : BasePanel
    {
        //根据泛型得到名字
        string panelName = typeof(T).Name;
        //判断当前显示的面板是否存在需要隐藏的
        if (panelDic.ContainsKey(panelName))
        {
            if (isFade)
            {
                //让面板淡出完毕过后再删除对象和字典里面的面板脚本
                panelDic[panelName].HideMe(() =>
                {
                    //删除对象
                    GameObject.Destroy(panelDic[panelName].gameObject);
                    //删除字典里面存储的面板脚本
                    panelDic.Remove(panelName);
                });
            }
            else
            {
                //删除对象
                GameObject.Destroy(panelDic[panelName].gameObject);
                //删除字典里面存储的面板脚本
                panelDic.Remove(panelName);
            }
        }
    }

    //得到面板
    public T GetPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
            return panelDic[panelName] as T;
        //如果没有对应面板显示null
        else
            return null;
    }
}
