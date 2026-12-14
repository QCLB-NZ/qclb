using System.Collections.Generic;
using System.Linq;
using AdminToys;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Toys;
using MEC;
using Mirror;
using UnityEngine;

namespace Collection.Tools.HeadText
{
    public class GenerateText
    {
        public static Dictionary<Player, Text> AllTexts = new Dictionary<Player, Text>();

        public static void SpawnAText(Player target, string customContent)
        {
            string content = "<b><size=4>" + customContent + "</size></b>";
            Text aText = Text.Create(Vector3.zero, content);
            aText.DisplaySize = new Vector2(200, 200);
            aText.MovementSmoothing = 60;
            Timing.RunCoroutine(UpdateCoroutine(target, aText));
        }

        public static void RemoveText(Player target)
        {
            Text text;
            if (AllTexts.TryGetValue(target, out text))
            {
                if (text != null) text.Destroy();
                AllTexts.Remove(target);
            }
        }

        private static void SendFakeRotation(Player viewer, NetworkIdentity identity, Quaternion rotation)
        {
            viewer.SendFakeSyncVar(identity, typeof(TextToy), "NetworkRotation", rotation);
        }

        private static IEnumerator<float> UpdateCoroutine(Player target, Text aText)
        {
            while (target != null && aText != null && target.IsAlive)
            {
                Vector3 headPos = target.CameraTransform.position + new Vector3(0, 0.3f, 0);
                aText.Position = headPos;
                foreach (Player viewer in Player.List.Where(delegate(Player p) { return p.IsAlive; }))
                {
                    if (!viewer.IsConnected) continue;
                    if (viewer == target) continue;
                    if (Vector3.Distance(viewer.Position, target.Position) > 17) continue;

                    Vector3 dir = (target.Position - viewer.Position).normalized;
                    Vector3 faceDir = viewer.CameraTransform.forward;
                    if (Vector3.Dot(dir, faceDir) < 0) continue;

                    aText.Position = headPos;
                    Quaternion fakeRotation = Quaternion.Euler(0f, viewer.Transform.eulerAngles.y, 0f);
                    SendFakeRotation(viewer, aText.Base.netIdentity, fakeRotation);
                }
                yield return Timing.WaitForOneFrame;
            }
            if (aText != null) aText.Destroy();
        }
    }
}
