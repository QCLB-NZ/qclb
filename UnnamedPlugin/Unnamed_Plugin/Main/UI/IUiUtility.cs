using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Main.UI.Entities;

namespace Main.UI
{
	// Token: 0x0200000E RID: 14
	public interface IUiUtility
	{
		// Token: 0x06000050 RID: 80
		bool AddComponent(Player target);

		// Token: 0x06000051 RID: 81
		bool RemoveComponent(Player target);

		// Token: 0x06000052 RID: 82
		void Add(Player player, Entity entity);

		// Token: 0x06000053 RID: 83
		void Add(Player player, ICollection<Entity> entities);

		// Token: 0x06000054 RID: 84
		void Remove(Player player, Guid entityId);

		// Token: 0x06000055 RID: 85
		string GenerateRichText(Player player, List<Entity> texts);
	}
}
