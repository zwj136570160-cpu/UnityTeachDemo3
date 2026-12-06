using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
    //用于控制面板透明度的组件
    private CanvasGroup canvasGroup;
    //淡入淡出的速度
    private float alphaSpeed = 10;
    //是否需要显示
    public bool isShow = false;

    //当隐藏完毕后需要做的事
    private UnityAction hideCallBack;

    protected virtual void Awake()
    {
        //获取面板上挂载的组件
        canvasGroup = this.GetComponent<CanvasGroup>();
        //如果忘记添加脚本
        if (canvasGroup == null)
            canvasGroup = this.gameObject.AddComponent<CanvasGroup>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        Init();
    }

    /// <summary>
    /// 注册控件事件的方法，所有的子面板都需要去注册控件事件
    /// 写成抽象方法，让子类必须去实现
    /// </summary>
    public abstract void Init();

    /// <summary>
    /// 显示自己时的逻辑
    /// </summary>
    public virtual void ShowMe()
    {
        canvasGroup.alpha = 0;
        isShow = true;
    }

    /// <summary>
    /// 隐藏自己时的逻辑
    /// </summary>
    public virtual void HideMe(UnityAction callBack)
    {
        canvasGroup.alpha = 1;
        isShow = false;

        hideCallBack = callBack;
    }

    // Update is called once per frame
    void Update()
    {
        //当处于显示状态时，如果透明度不为1就会不停加到1过后就停止变化
        //淡入
        if(isShow && canvasGroup.alpha != 1)
        {
            canvasGroup.alpha += alphaSpeed * Time.deltaTime;
            if (canvasGroup.alpha >= 1)
                canvasGroup.alpha = 1;
        }
        //淡出
        else if (!isShow && canvasGroup.alpha != 0)
        {
            canvasGroup.alpha -= alphaSpeed * Time.deltaTime;
            if (canvasGroup.alpha <= 0)
            {
                canvasGroup.alpha = 0;
                //让面板 透明度淡出完成后 再去执行的逻辑
                hideCallBack?.Invoke();
            }
        }
    }
}
