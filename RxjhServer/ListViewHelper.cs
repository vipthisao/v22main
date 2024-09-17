using System;
using System.Windows.Forms;

namespace RxjhServer
{
	// Token: 0x0200007F RID: 127
	public class ListViewHelper
	{
		// Token: 0x060007AE RID: 1966 RVA: 0x00050C48 File Offset: 0x0004EE48
		public static void ListView_ColumnClick(object sender, ColumnClickEventArgs e)
		{
			ListView listView = sender as ListView;
			bool flag = e.Column == (listView.ListViewItemSorter as ListViewColumnSorter).SortColumn;
			if (flag)
			{
				bool flag2 = (listView.ListViewItemSorter as ListViewColumnSorter).Order == SortOrder.Ascending;
				if (flag2)
				{
					(listView.ListViewItemSorter as ListViewColumnSorter).Order = SortOrder.Descending;
				}
				else
				{
					(listView.ListViewItemSorter as ListViewColumnSorter).Order = SortOrder.Ascending;
				}
			}
			else
			{
				(listView.ListViewItemSorter as ListViewColumnSorter).SortColumn = e.Column;
				(listView.ListViewItemSorter as ListViewColumnSorter).Order = SortOrder.Ascending;
			}
			((ListView)sender).Sort();
		}
	}
}
