using System;
using Exiled.API.Features;
using Main.UI.Enum;

namespace Main.UI.Entities
{
	// Token: 0x02000018 RID: 24
	public class Entity : IDisposable
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000091 RID: 145 RVA: 0x000055C3 File Offset: 0x000037C3
		// (set) Token: 0x06000092 RID: 146 RVA: 0x000055CB File Offset: 0x000037CB
		public Guid Id { get; private set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000055D4 File Offset: 0x000037D4
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000055DC File Offset: 0x000037DC
		public Player Player { get; private set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000095 RID: 149 RVA: 0x000055E5 File Offset: 0x000037E5
		// (set) Token: 0x06000096 RID: 150 RVA: 0x000055ED File Offset: 0x000037ED
		public DateTime Endtime { get; private set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000097 RID: 151 RVA: 0x000055F6 File Offset: 0x000037F6
		// (set) Token: 0x06000098 RID: 152 RVA: 0x000055FE File Offset: 0x000037FE
		public long Weight { get; private set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00005607 File Offset: 0x00003807
		// (set) Token: 0x0600009A RID: 154 RVA: 0x0000560F File Offset: 0x0000380F
		public string Text { get; private set; }

		// Token: 0x0600009B RID: 155 RVA: 0x00005618 File Offset: 0x00003818
		public void SetText(string text)
		{
			this.Text = text;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00005622 File Offset: 0x00003822
		// (set) Token: 0x0600009D RID: 157 RVA: 0x0000562A File Offset: 0x0000382A
		public PositionEnum Position { get; private set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00005633 File Offset: 0x00003833
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000563B File Offset: 0x0000383B
		public bool Timer { get; private set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00005644 File Offset: 0x00003844
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000564C File Offset: 0x0000384C
		public ExistType ExistType { get; private set; }

		// Token: 0x060000A2 RID: 162 RVA: 0x00005658 File Offset: 0x00003858
		public Entity(Player player, string text, int existTime, PositionEnum position = PositionEnum.PlayerInfo, bool timer = true, ExistType existType = ExistType.Temporary, long weight = 5L)
		{
			this.Id = Guid.NewGuid();
			this.Endtime = DateTime.Now.AddSeconds((double)existTime);
			this.Weight = weight;
			this.Text = text;
			this.Player = player;
			this.Position = position;
			this.Timer = timer;
			this.ExistType = existType;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000056C3 File Offset: 0x000038C3
		private Entity(PositionEnum position = PositionEnum.PlayerInfo, bool timer = true, ExistType existType = ExistType.Temporary, long weight = 5L)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000056CD File Offset: 0x000038CD
		public void Dispose()
		{
		}

		// Token: 0x02000068 RID: 104
		public class Builder
		{
			// Token: 0x0600028F RID: 655 RVA: 0x0000FA30 File Offset: 0x0000DC30
			public Entity.Builder SetEndTime(double time)
			{
				this._entity.Endtime = DateTime.Now.AddSeconds(time);
				return this;
			}

			// Token: 0x06000290 RID: 656 RVA: 0x0000FA60 File Offset: 0x0000DC60
			public Entity.Builder SetOwner(Player player)
			{
				this._entity.Player = player;
				return this;
			}

			// Token: 0x06000291 RID: 657 RVA: 0x0000FA80 File Offset: 0x0000DC80
			public Entity.Builder SetWeight(int weight)
			{
				this._entity.Weight = (long)weight;
				return this;
			}

			// Token: 0x06000292 RID: 658 RVA: 0x0000FAA4 File Offset: 0x0000DCA4
			public Entity.Builder SetText(string text)
			{
				this._entity.Text = text;
				return this;
			}

			// Token: 0x06000293 RID: 659 RVA: 0x0000FAC4 File Offset: 0x0000DCC4
			public Entity.Builder SetPosition(PositionEnum position)
			{
				this._entity.Position = position;
				return this;
			}

			// Token: 0x06000294 RID: 660 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
			public Entity.Builder IsTimer(bool timer)
			{
				this._entity.Timer = timer;
				return this;
			}

			// Token: 0x06000295 RID: 661 RVA: 0x0000FB04 File Offset: 0x0000DD04
			public Entity.Builder SetType(ExistType type)
			{
				this._entity.ExistType = type;
				return this;
			}

			// Token: 0x06000296 RID: 662 RVA: 0x0000FB24 File Offset: 0x0000DD24
			public Entity Build()
			{
				this._entity.Id = Guid.NewGuid();
				return this._entity;
			}

			// Token: 0x04000172 RID: 370
			private Entity _entity = new Entity(PositionEnum.PlayerInfo, true, ExistType.Temporary, 5L);
		}
	}
}
