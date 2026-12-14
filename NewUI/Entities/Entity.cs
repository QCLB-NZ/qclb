using System;
using Avarta.UI.Enum;
using Exiled.API.Features;

namespace Avarta.UI.Entities;

public enum ExistType
{
    Temporary,
    Neverexpire
}
public class Entity : IDisposable
{
    public Guid Id { get; private set; }
    public Player Player { get; private set;}
    public DateTime Endtime { get;private set; }
    public long Weight { get; private set;}
    public string Text { get; private set;}
    public void SetText(string text) => Text = text;
    public PositionEnum Position { get; private set;}
    public bool Timer { get; private set;}
    public ExistType ExistType { get; private set;}
    

    public Entity(Player player,string text,int existTime, PositionEnum position = PositionEnum.PlayerInfo, bool timer = true, ExistType existType = ExistType.Temporary, long weight = 5)
    {
        Id = Guid.NewGuid();
        Endtime = DateTime.Now.AddSeconds(existTime);
        Weight = weight;
        Text = text;
        Player = player;
        Position = position;
        Timer = timer;
        ExistType = existType;
    }

    private Entity(PositionEnum position = PositionEnum.PlayerInfo, bool timer = true, ExistType existType = ExistType.Temporary, long weight = 5)
    {
        
    }
    
    public void Dispose()
    {

    }
    

    public class Builder
    {
        private Entity _entity = new Entity();

        public Builder SetEndTime(double time)
        {
            _entity.Endtime = DateTime.Now.AddSeconds(time);
            return this;
        }

        public Builder SetOwner(Player player)
        {
            _entity.Player = player;
            return this;
        }

        public Builder SetWeight(int weight)
        {
            _entity.Weight = weight;
            return this;
        }

        public Builder SetText(string text)
        {
            _entity.Text = text;
            return this;
        }

        public Builder SetPosition(PositionEnum position)
        {
            _entity.Position = position;
            return this;
        }

        public Builder IsTimer(bool timer)
        {
            _entity.Timer = timer;
            return this;
        }

        public Builder SetType(ExistType type)
        {
            _entity.ExistType = type;
            return this;
        }
        public Entity Build()
        {
            _entity.Id = Guid.NewGuid();
            return _entity;
        }
    }
}