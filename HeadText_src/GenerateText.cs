using System.Collections.Generic;
using System.Linq;
using AdminToys;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Toys;
using MEC;
using Mirror;
using UnityEngine;

namespace Collection.Tools.HeadText;

public class GenerateText
{
    public static Dictionary<Player, Text> AllTexts = new();
    
    // 生成头文字方法(size设定不要超过5!)
    public static void SpawnAText(Player target, string customContent)
    {
        var content = "<b><size=4>" + customContent + "</size></b>";
        
        Text aText = Text.Create(Vector3.zero,content);
        aText.DisplaySize = new Vector2(200, 200);  //随便调大防止莫名其妙自动换行
        aText.MovementSmoothing = 60;
        
        Timing.RunCoroutine(UpdateCoroutine(target, aText));  //启动头牌朝向同步
    }
    
    //文字朝向假同步方法
    private static void SendFakeRotation(
        Player viewer,
        NetworkIdentity identity,
        Quaternion rotation)
    {
        viewer.SendFakeSyncVar(identity,  //向指定客户端发送假同步变量(Rotation)
            typeof(TextToy),
            nameof(Text.Base.NetworkRotation),
            rotation
        );
    }
    
    private static IEnumerator<float> UpdateCoroutine(Player target, Text aText)  //头文字朝向同步协程
    {
        while (target != null && aText != null && target.IsAlive)
        {
            Vector3 headPos = target.CameraTransform.position + new Vector3(0, 0.3f, 0);
            aText.Position = headPos;
            foreach (Player viewer in Player.List.Where(p => p.IsAlive))
            {
                if (!viewer.IsConnected)
                    continue;

                if (viewer == target)
                    continue;

                if (Vector3.Distance(viewer.Position, target.Position) > 17)
                    continue;

                Vector3 dir = (target.Position - viewer.Position).normalized;  //从观察者到名牌玩家的方向向量
                Vector3 faceDir = viewer.CameraTransform.forward;  //观察者面向方向向量
                
                if (Vector3.Dot(dir, faceDir) < 0)
                    continue;

                aText.Position = headPos;

                // 计算该客户端观察者朝向
                var fakeRotation = Quaternion.Euler(0f, viewer.Transform.eulerAngles.y, 0f);
                
                SendFakeRotation(viewer, aText.Base.netIdentity, fakeRotation);  //给该客户端假同步转向变量
            }

            yield return Timing.WaitForOneFrame;
        }
        
        aText?.Destroy();
    }
}