using System;
using System.Collections.Generic;
using Main.UI.Entities;

namespace Main.UI.Type
{
	// Token: 0x02000010 RID: 16
	public class Compare : IEqualityComparer<Entity>
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00003E4C File Offset: 0x0000204C
		public bool Equals(Entity x, Entity y)
		{
			return x != null && y != null && x.Text == y.Text;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003E68 File Offset: 0x00002068
		public int GetHashCode(Entity obj)
		{
			return obj.Id.GetHashCode();
		}
	}
}
