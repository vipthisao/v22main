using System;
using System.Collections;
using System.Windows.Forms;

namespace RxjhServer
{
	// Token: 0x0200007E RID: 126
	public class ListViewColumnSorter : IComparer
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x00050B94 File Offset: 0x0004ED94
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x00004577 File Offset: 0x00002777
		public int SortColumn
		{
			get
			{
				return this.ColumnToSort;
			}
			set
			{
				this.ColumnToSort = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x00050BAC File Offset: 0x0004EDAC
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x00004581 File Offset: 0x00002781
		public SortOrder Order
		{
			get
			{
				return this.OrderOfSort;
			}
			set
			{
				this.OrderOfSort = value;
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x0000458B File Offset: 0x0000278B
		public ListViewColumnSorter()
		{
			this.ColumnToSort = 0;
			this.OrderOfSort = SortOrder.None;
			this.ObjectCompare = new CaseInsensitiveComparer();
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00050BC4 File Offset: 0x0004EDC4
		public int Compare(object x, object y)
		{
			int num = this.ObjectCompare.Compare(((ListViewItem)x).SubItems[this.ColumnToSort].Text, ((ListViewItem)y).SubItems[this.ColumnToSort].Text);
			bool flag = this.OrderOfSort == SortOrder.Ascending;
			int num2;
			if (flag)
			{
				num2 = num;
			}
			else
			{
				bool flag2 = this.OrderOfSort == SortOrder.Descending;
				if (flag2)
				{
					num2 = -num;
				}
				else
				{
					num2 = 0;
				}
			}
			return num2;
		}

		// Token: 0x04000571 RID: 1393
		private int ColumnToSort;

		// Token: 0x04000572 RID: 1394
		private SortOrder OrderOfSort;

		// Token: 0x04000573 RID: 1395
		private CaseInsensitiveComparer ObjectCompare;
	}
}
