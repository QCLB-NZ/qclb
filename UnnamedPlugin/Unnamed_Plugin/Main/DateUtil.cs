using System;

namespace Main
{
	// Token: 0x02000007 RID: 7
	public class DateUtil
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000024A4 File Offset: 0x000006A4
		public static bool IsAprilFoolsDay()
		{
			DateTime today = DateTime.Today;
			return today.Month == 4 && today.Day == 1;
		}
	}
}
