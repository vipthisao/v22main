using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace RxjhServer
{
	// Token: 0x02000055 RID: 85
	public class FlickerFreePanel : Panel
	{
		// Token: 0x06000491 RID: 1169 RVA: 0x00028818 File Offset: 0x00026A18
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.icontainer_0 != null;
			if (flag)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000371D File Offset: 0x0000191D
		private void method_0()
		{
			this.icontainer_0 = new Container();
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000372B File Offset: 0x0000192B
		public FlickerFreePanel()
		{
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.DoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
		}

		// Token: 0x0400020C RID: 524
		private IContainer icontainer_0;
	}
}
