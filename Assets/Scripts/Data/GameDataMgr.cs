using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 数据管理器
/// </summary>
public class GameDataMgr
{
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance => instance; 

    //所有角色数据
    public List<RoleInfo> roleInfoList = new List<RoleInfo>();

    //记录选择的角色数据 用于后续在游戏场景中创建
    public RoleInfo nowSelRole;

    //场景数据
    public List<SceneInfo> sceneInfoList;

    //音效数据
    public MusicData musicData;

    //玩家数据
    public PlayerData playerData;


    private GameDataMgr()
    {
        //初始化默认数据
        musicData = JsonMgr.Instance.LoadData<MusicData>("MusicData");
        //获取玩家初始化玩家数据
        playerData = JsonMgr.Instance.LoadData<PlayerData>("PlayerData");
        //读取角色数据
        roleInfoList = JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleInfo");
        //读取场景数据
        sceneInfoList = JsonMgr.Instance.LoadData<List<SceneInfo>>("SceneInfo");
    }

    /// <summary>
    /// 存储音效数据
    /// </summary>
    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData, "MusicData");
    }

    /// <summary>
    /// 存储玩家数据
    /// </summary>
    public void SavePlayerData()
    {
        JsonMgr.Instance.SaveData(playerData, "PlayerData");
    }
}
