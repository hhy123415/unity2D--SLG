using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 继承mono的脚本，需要挂载到游戏物体上
/// </summary>
public class GameScene : MonoBehaviour
{
    public Texture2D mouseTxt;//鼠标图片
    float dt;
    private void Awake()
    {
        GameApp.Instance.Init();
    }
    // Start is called before the first frame update
    void Start()
    {
        //设置鼠标样式
        Cursor.SetCursor(mouseTxt, Vector2.zero, CursorMode.Auto);
        //播放初始音乐
        GameApp.SoundManager.PlayBGM("跳楼基");
    }

    // Update is called once per frame
    void Update()
    {
        dt = Time.deltaTime;
        GameApp.Instance.Update(dt);
    }
}
