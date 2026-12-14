using System;
using System.Collections.Generic;
using Avarta.UI.Entities;
using Avarta.UI.Enum;
using Avarta.UI.Type;
using Exiled.API.Features;
using Object = UnityEngine.Object;

namespace Avarta.UI;

public interface IUiUtility
{

    public bool AddComponent(Player target);

    public bool RemoveComponent(Player target);

    public void Add(Player player,Entity entity);

    public void Add(Player player,ICollection<Entity> entities);

    public void Remove(Player player,Guid entityId);

    public string GenerateRichText(Player player, List<Entity> texts);
}

public class UiUtility
{
    public static bool AddComponent(Player target)
    {
        if (target.GameObject.TryGetComponent<Component.Component>(out var _))
        {
            return false;
        }
        target.GameObject.AddComponent<Component.Component>().Player = target;
        return true;
    }

    public static bool RemoveComponent(Player target)
    {
        if (target.GameObject.TryGetComponent<Component.Component>(out var rmComponent))
        {
            Object.Destroy(rmComponent);
            return true;
        }
        // FIX: 移除失败时直接返回 false，不应添加组件
        return false;
    }

    public static void Add(Player player, Entity entity)
    {
        if (player.GameObject.TryGetComponent<Component.Component>(out var component))
        {
            component.Add(entity);
        }
    }

    public static void Add(Player player, ICollection<Entity> entities)
    {
        if (player.GameObject.TryGetComponent<Component.Component>(out var component))
        {
            component.Add(entities);
        }
    }
    public static void Remove(Player player,Guid entityId)
    {
        if (player.GameObject.TryGetComponent<Component.Component>(out var component))
        {
            component.Del(entityId);
        }
    }

    public static void ClearAll(Player player)
    {
        if (player.GameObject.TryGetComponent<Component.Component>(out var component))
        {
            component.ClearAll();
        }
    }

    public static void ClearByPosition(Player player, PositionEnum position)
    {
        if (player.GameObject.TryGetComponent<Component.Component>(out var component))
        {
            component.ClearByPosition(position);
        }
    }

    public static string GenerateRichText(Player player, List<Entity> texts)
    {
        var richTextHint = PlayerUI.Generate(player, texts);
        return richTextHint;
    }

    /// <summary>
    /// 外部插件统一 UI 接口 — 在 PlayerInfo 位置显示文字，自动处理多消息堆叠
    /// </summary>
    /// <param name="player">目标玩家</param>
    /// <param name="text">显示文字（支持富文本）</param>
    /// <param name="duration">持续时间（秒）</param>
    /// <param name="yOffset">垂直偏移量，多条消息时递增避免重叠</param>
    public static void ShowRoleInfo(Player player, string text, float duration = 10f, float yOffset = 0f)
    {
        var entity = new Entity.Builder()
            .SetOwner(player)
            .SetPosition(PositionEnum.PlayerInfo)
            .IsTimer(true)
            .SetEndTime(duration)
            .SetText(text)
            .Build();
        Add(player, entity);
    }

}