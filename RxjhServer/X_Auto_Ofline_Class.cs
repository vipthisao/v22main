using System;
using System.Collections.Generic;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x020000EC RID: 236
	internal class X_Auto_Ofline_Class
	{
		// Token: 0x06001493 RID: 5267 RVA: 0x001E7564 File Offset: 0x001E5764
		public static void OffLine_TreoMay(Players player)
		{
			int num = 0;
			try
			{
				bool flag = (int)DateTime.Now.Subtract(player.Auto_DanhQuai_GiamSat_ThoiGian).TotalMilliseconds >= 3600000;
				if (flag)
				{
					Random random = new Random(World.GetRandomSeed());
					Random random2 = new Random(World.GetRandomSeed());
					int num2 = random.Next(469, 531);
					int num3 = random2.Next(1729, 1831);
					player.Auto_DanhQuai_GiamSat_ThoiGian = DateTime.Now;
					player.Mobile((float)num2, (float)num3, player.NhanVatToaDo_Z, 101, 0);
				}
				else
				{
					bool flag2 = (int)DateTime.Now.Subtract(player.Auto_DanhQuai_GiamSat_ThoiGian).TotalMilliseconds >= 2000;
					if (flag2)
					{
						bool flag3 = player.NhanVat_HP <= (int)((double)player.CharacterMax_HP * 0.8);
						if (flag3)
						{
							player.AddBlood(200000);
							player.EffectOfTakingMedicine(1000000102);
							player.CapNhat_HP_MP_SP();
						}
						bool flag4 = player.NhanVat_MP <= (int)((double)player.CharacterMax_MP * 0.8);
						if (flag4)
						{
							player.MagicUse(200000.0);
							player.EffectOfTakingMedicine(1000000104);
							player.CapNhat_HP_MP_SP();
						}
						num = 1;
						long num4 = X_Auto_Ofline_Class.Auto_TuDong_Nhat_VatPham(player);
						num = 2;
						bool flag5 = num4 != 0L && World.ItmeTeM.ContainsKey(num4);
						if (flag5)
						{
							num = 3;
							int parcelVacancyPosition = player.GetParcelVacancyPosition();
							num = 4;
							bool flag6 = player.Auto_DanhQuai_HinhThuc != 1 || parcelVacancyPosition != -1;
							if (flag6)
							{
								num = 5;
								X_Auto_Ofline_Class.TuDong_Nhat_VatPham_Packet(player, num4);
							}
						}
						float num5 = player.NhanVatToaDo_X - (float)player.OffLine_TreoMay_ToaDo_X;
						num = 6;
						float num6 = player.NhanVatToaDo_Y - (float)player.OffLine_TreoMay_ToaDo_Y;
						num = 7;
						double num7 = (double)((int)Math.Sqrt((double)num5 * (double)num5 + (double)num6 * (double)num6));
						num = 8;
						bool flag7 = player.OffLine_TreoMay_BanDo != player.NhanVatToaDo_BanDo;
						if (flag7)
						{
							player.Mobile((float)player.OffLine_TreoMay_ToaDo_X, (float)player.OffLine_TreoMay_ToaDo_Y, player.NhanVatToaDo_Z, player.OffLine_TreoMay_BanDo, 0);
						}
						else
						{
							num = 9;
							bool flag8 = (int)num7 > 100 && (int)DateTime.Now.Subtract(player.Auto_DanhQuai_GiamSat_ThoiGian).TotalMilliseconds >= 12000;
							if (flag8)
							{
								player.OffLine_TreoMay_CongKich_QuaiVat = 0;
								X_Auto_Ofline_Class.Offline_DiChuyen_Packet(player, (float)player.OffLine_TreoMay_ToaDo_X, (float)player.OffLine_TreoMay_ToaDo_Y, (float)num7);
							}
							else
							{
								num = 10;
								bool flag9 = (long)player.NhanVat_HP <= 0L || player.PlayerTuVong;
								if (flag9)
								{
									player.Mobile((float)player.OffLine_TreoMay_ToaDo_X, (float)player.OffLine_TreoMay_ToaDo_Y, player.NhanVatToaDo_Z, player.OffLine_TreoMay_BanDo, 0);
									player.NhanVat_HP = player.CharacterMax_HP;
									player.CapNhat_HP_MP_SP();
									player.PlayerTuVong = false;
								}
								else
								{
									num = 11;
									bool flag10 = DateTime.Now.Subtract(player.CheckTime_AutoDelItem).TotalSeconds >= 30.0 && player.AutoOffline_XoaItem_ViTri1 != -1 && player.AutoOffline_XoaItem_ViTri2 != -1;
									if (flag10)
									{
										player.AutoXoaTuiDo(player.AutoOffline_XoaItem_ViTri1, player.AutoOffline_XoaItem_ViTri2);
										player.CheckTime_AutoDelItem = DateTime.Now;
									}
									num = 12;
									NpcClass npc = MapClass.GetNpc(player.NhanVatToaDo_BanDo, player.OffLine_TreoMay_CongKich_QuaiVat);
									bool flag11 = npc == null || npc.NPCDeath || npc.Rxjh_HP <= 0;
									if (flag11)
									{
										player.OffLine_TreoMay_CongKich_QuaiVat = X_Auto_Ofline_Class.TuDong_CongKich_NPC_MucTieu(player, (float)player.OffLine_TreoMay_ToaDo_X, (float)player.OffLine_TreoMay_ToaDo_Y);
										bool flag12 = player.OffLine_TreoMay_CongKich_QuaiVat <= 10000;
										if (flag12)
										{
											return;
										}
									}
									num = 13;
									NpcClass npc2 = MapClass.GetNpc(player.NhanVatToaDo_BanDo, player.OffLine_TreoMay_CongKich_QuaiVat);
									bool flag13 = npc2 != null;
									if (flag13)
									{
										float num8 = player.NhanVatToaDo_X - npc2.Rxjh_X;
										float num9 = player.NhanVatToaDo_Y - npc2.Rxjh_Y;
										double num10 = (double)((int)Math.Sqrt((double)num8 * (double)num8 + (double)num9 * (double)num9));
										bool flag14 = (int)num10 > 30;
										if (flag14)
										{
											X_Auto_Ofline_Class.Offline_DiChuyen_Packet(player, npc2.Rxjh_X, npc2.Rxjh_Y, (float)num10);
											return;
										}
									}
									num = 14;
									player.Auto_DanhQuai_GiamSat_ThoiGian_Flag = 0;
									num = 15;
									bool flag15 = player.List_BuffOffline_SkillID.Count > 0;
									if (flag15)
									{
										int num11 = player.List_BuffOffline_SkillID[0];
										X_Auto_Ofline_Class.Offline_Buff_Packet(player, num11);
										player.List_BuffOffline_SkillID.Remove(num11);
									}
									else
									{
										X_Auto_Ofline_Class.Offline_CongKich_Packet(player);
									}
									num = 16;
									bool flag16 = (int)DateTime.Now.Subtract(player.Auto_DanhQuai_GiamSat_ThoiGian).TotalMilliseconds >= 1500;
									if (flag16)
									{
										player.Auto_DanhQuai_GiamSat_ThoiGian = DateTime.Now;
									}
									num = 17;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, string.Concat(new object[] { "Offline tự động đánh quái sai lầm : [", num, "]", ex.Message }));
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x0016B0C8 File Offset: 0x001692C8
		public static void TuDong_Nhat_VatPham_Packet(Players player, long dmwpid)
		{
			string text = "AA5517002C010B000800C676600000000000000000000000000055AA";
			byte[] array = Converter.hexStringToByte(text);
			Buffer.BlockCopy(BitConverter.GetBytes(dmwpid), 0, array, 10, 8);
			Buffer.BlockCopy(BitConverter.GetBytes(player.CharacterFullServerID), 0, array, 4, 2);
			player.PickUpItems(array, array.Length);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x0016B114 File Offset: 0x00169314
		public static long Auto_TuDong_Nhat_VatPham(Players player)
		{
			long num = 0L;
			List<X_Mat_Dat_Vat_Pham_Loai> list = new List<X_Mat_Dat_Vat_Pham_Loai>();
			Random random = new Random();
			foreach (X_Mat_Dat_Vat_Pham_Loai x_Mat_Dat_Vat_Pham_Loai in World.ItmeTeM.Values)
			{
				try
				{
					bool flag = player.FindRangeGroundObjects(100, x_Mat_Dat_Vat_Pham_Loai) && x_Mat_Dat_Vat_Pham_Loai.VatPham_QuyenUuTien != null && x_Mat_Dat_Vat_Pham_Loai.VatPham_QuyenUuTien.UserName == player.UserName;
					if (flag)
					{
						list.Add(x_Mat_Dat_Vat_Pham_Loai);
					}
				}
				catch (Exception)
				{
					throw;
				}
			}
			bool flag2 = list.Count > 0;
			long num3;
			if (flag2)
			{
				int num2 = random.Next(0, list.Count);
				num = list[num2].VatPham.GetItemGlobal_ID;
				list.Clear();
				num3 = num;
			}
			else
			{
				list.Clear();
				num3 = num;
			}
			return num3;
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x001E7AB0 File Offset: 0x001E5CB0
		public static void TuDong_UongThuoc(Players player, int PID)
		{
			int viTri_VatPham = player.GetViTri_VatPham(PID);
			bool flag = viTri_VatPham >= 0;
			if (flag)
			{
				string text = "AA5522002C013A001C0001000037DC143C00000000000000000000000000010000000000000055AA";
				byte[] array = Converter.hexStringToByte(text);
				Buffer.BlockCopy(BitConverter.GetBytes(player.CharacterFullServerID), 0, array, 4, 2);
				Buffer.BlockCopy(BitConverter.GetBytes(viTri_VatPham), 0, array, 11, 1);
				Buffer.BlockCopy(BitConverter.GetBytes(PID), 0, array, 14, 4);
				player.OpenItem(array, array.Length);
			}
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x001E7B24 File Offset: 0x001E5D24
		public static void Offline_CongKich_Packet(Players player)
		{
			byte[] array = Converter.hexStringToByte("AA551E002E01090018005828B3C300000000AE705F4300007041B82D35440100000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.CharacterFullServerID), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(player.OffLine_TreoMay_CongKich_QuaiVat), 0, array, 10, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(player.OffLine_TreoMay_VoCong_ID), 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_X), 0, array, 18, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_Z), 0, array, 22, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_Y), 0, array, 26, 4);
			player.Attack(array, array.Length, 0);
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x001E7BCC File Offset: 0x001E5DCC
		public static void Offline_Buff_Packet(Players player, int buff_id)
		{
			byte[] array = Converter.hexStringToByte("AA551E002E01090018005828B3C300000000AE705F4300007041B82D35440100000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.CharacterFullServerID), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(player.CharacterFullServerID), 0, array, 10, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(buff_id), 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_X), 0, array, 18, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_Z), 0, array, 22, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_Y), 0, array, 26, 4);
			player.Attack(array, array.Length, 0);
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x001E7C70 File Offset: 0x001E5E70
		public static void Offline_DiChuyen_Packet(Players player, float x, float y, float jl)
		{
			byte[] array = Converter.hexStringToByte("AA552E002E010700280002000000F91DC7426177ACC3978E3C44F91DC74200007041978E3C4401050000000000005C28000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(player.CharacterFullServerID), 0, array, 4, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(x), 0, array, 14, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(15f), 0, array, 18, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(y), 0, array, 22, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_X), 0, array, 26, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_Z), 0, array, 30, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.NhanVatToaDo_Y), 0, array, 34, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(player.Character_KhinhCong), 0, array, 39, 1);
			Buffer.BlockCopy(BitConverter.GetBytes(jl), 0, array, 42, 4);
			player.CharacterMove(array, array.Length);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x001E7D4C File Offset: 0x001E5F4C
		public static int TuDong_CongKich_NPC_MucTieu(Players player, float float_0, float float_1)
		{
			bool flag = player.NpcList != null;
			if (flag)
			{
				List<NpcClass> list = new List<NpcClass>();
				foreach (NpcClass npcClass in player.NpcList.Values)
				{
					bool flag2 = X_Auto_Ofline_Class.PhamVi_CongKich_NPC(player, 100, npcClass, float_0, float_1) && !npcClass.NPCDeath && npcClass.IsNpc != 1 && (long)npcClass.Rxjh_HP > 1L && !npcClass.NPCDeath;
					if (flag2)
					{
						list.Add(npcClass);
					}
				}
				bool flag3 = list.Count > 0;
				if (flag3)
				{
					int num = 0;
					int num2 = 100;
					foreach (NpcClass npcClass2 in list)
					{
						float num3 = npcClass2.Rxjh_X - player.NhanVatToaDo_X;
						float num4 = npcClass2.Rxjh_Y - player.NhanVatToaDo_Y;
						float num5 = (float)Math.Sqrt((double)(num3 * num3 + num4 * num4));
						bool flag4 = (int)num5 < num2;
						if (flag4)
						{
							num2 = (int)num5;
							num = npcClass2.FLD_INDEX;
						}
					}
					list.Clear();
					return num;
				}
				list.Clear();
			}
			return 0;
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x001E7EBC File Offset: 0x001E60BC
		public static bool PhamVi_CongKich_NPC(Players player, int int_75, NpcClass npcClass_0, float float_0, float float_1)
		{
			bool flag = npcClass_0.Rxjh_Map != player.NhanVatToaDo_BanDo;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = player.NhanVatToaDo_BanDo == 7101;
				if (flag3)
				{
					int_75 = 1000;
				}
				float num = npcClass_0.Rxjh_X - float_0;
				float num2 = npcClass_0.Rxjh_Y - float_1;
				float num3 = (float)((int)Math.Sqrt((double)(num * num + num2 * num2)));
				flag2 = num3 <= (float)int_75;
			}
			return flag2;
		}
	}
}
