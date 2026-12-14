using System;
using System.Collections.Generic;
using System.Linq;
using Avarta.UI.Entities;
using Avarta.UI.Enum;
using Exiled.API.Features;
using UnityEngine;
using Utils.NonAllocLINQ;

namespace Avarta.UI.Component;

public class Component : MonoBehaviour
{
    public Player Player { get; set; }

    private float Counter { get; set; }

    private List<Entity> _msgList = new List<Entity>();

    public void Add(Entity entity)
    {
        if (entity == null) return;
        _msgList.Add(entity);
    }

    public void Add(ICollection<Entity> entities)
    {
        if (entities == null) return;
        _msgList.AddRange(entities);
    }

    public bool Del(Guid guid)
    {
        return _msgList.RemoveAll(x => x.Id == guid) >= 1;
    }

    public void ClearAll()
    {
        _msgList.Clear();
    }

    public void ClearByPosition(PositionEnum position)
    {
        _msgList.RemoveAll(x => x.Position == position);
    }

    private void Update()
    {
        if (Player == null || Player == Server.Host) return;
        Counter += Time.deltaTime;
        if (Counter < 1) return;
        Counter = 0;

        _msgList.RemoveAll(x => x.ExistType != ExistType.Neverexpire && x.Endtime <= DateTime.Now);
        var playerHint = UiUtility.GenerateRichText(Player, _msgList);
        Player.ShowHint(playerHint, 1.5f);
    }
}
