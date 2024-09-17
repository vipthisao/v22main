using System;
using RxjhServer.DbClss;
using RxjhServer.HelperTools;

namespace RxjhServer
{
	// Token: 0x0200008B RID: 139
	public class MissionClass : IDisposable
	{
		// Token: 0x06000839 RID: 2105 RVA: 0x00004709 File Offset: 0x00002909
		public MissionClass(Players Playr)
		{
			this.Play = Playr;
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00053F44 File Offset: 0x00052144
		~MissionClass()
		{
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0000471A File Offset: 0x0000291A
		public void Dispose()
		{
			this.Play = null;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00004724 File Offset: 0x00002924
		public void NhiemVu(byte[] data, int length)
		{
			this.Play.PacketModification(data, length);
			BitConverter.ToUInt16(data, 10);
			BitConverter.ToUInt16(data, 12);
			BitConverter.ToInt16(data, 14);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00053F70 File Offset: 0x00052170
		public bool NhiemVu1002(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = this.Play.CharacterBeast == null;
			bool flag2;
			if (flag)
			{
				this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				flag2 = false;
			}
			else
			{
				bool flag3 = this.Play.CharacterBeast.FLD_LEVEL >= 15 && this.Play.CharacterBeast.FLD_JOB_LEVEL == 0;
				if (flag3)
				{
					this.Play.SpiritBeastToClass(0, 1);
					this.Play.CharacterBeast.CalculateBasicData();
					this.Play.UpdateSpiritBeastHP_MP_SP();
					this.Play.UpdateSpiritBeastMartialArtsAndStatus();
					this.Play.UpdateTheWeightOfTheBeast();
					this.Play.SummonUpdateShowsEquippedItems(this.Play);
					this.TaskReminder(NhiemVuID, 10, 0);
					this.Play.UpdateCharacterTask();
					flag2 = true;
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00054058 File Offset: 0x00052258
		public bool NhiemVu1003(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = this.Play.CharacterBeast == null;
			bool flag2;
			if (flag)
			{
				this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				flag2 = false;
			}
			else
			{
				bool flag3 = this.Play.CharacterBeast.FLD_LEVEL >= 50 && this.Play.CharacterBeast.FLD_JOB_LEVEL == 1;
				if (flag3)
				{
					this.Play.SpiritBeastToClass(1, 2);
					this.Play.CharacterBeast.CalculateBasicData();
					this.Play.UpdateSpiritBeastHP_MP_SP();
					this.Play.UpdateSpiritBeastMartialArtsAndStatus();
					this.Play.UpdateTheWeightOfTheBeast();
					this.Play.SummonUpdateShowsEquippedItems(this.Play);
					this.TaskReminder(NhiemVuID, 10, 0);
					this.Play.UpdateCharacterTask();
					flag2 = true;
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00054140 File Offset: 0x00052340
		public bool NhiemVu1004(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = this.Play.CharacterBeast == null;
			bool flag2;
			if (flag)
			{
				this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				flag2 = false;
			}
			else
			{
				bool flag3 = this.Play.CharacterBeast.FLD_LEVEL >= 50 && this.Play.CharacterBeast.FLD_JOB_LEVEL == 1;
				if (flag3)
				{
					this.Play.SpiritBeastToClass(2, 2);
					this.Play.CharacterBeast.CalculateBasicData();
					this.Play.UpdateSpiritBeastHP_MP_SP();
					this.Play.UpdateSpiritBeastMartialArtsAndStatus();
					this.Play.UpdateTheWeightOfTheBeast();
					this.Play.SummonUpdateShowsEquippedItems(this.Play);
					this.Play.UpdateCharacterTask();
					flag2 = true;
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x00054220 File Offset: 0x00052420
		public bool NhiemVu1005(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = this.Play.CharacterBeast == null;
			bool flag2;
			if (flag)
			{
				this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				flag2 = false;
			}
			else
			{
				bool flag3 = this.Play.CharacterBeast.FLD_LEVEL >= 75 && this.Play.CharacterBeast.FLD_JOB_LEVEL == 2;
				if (flag3)
				{
					this.Play.SpiritBeastToClass(1, 3);
					this.Play.CharacterBeast.CalculateBasicData();
					this.Play.UpdateSpiritBeastHP_MP_SP();
					this.Play.UpdateSpiritBeastMartialArtsAndStatus();
					this.Play.UpdateTheWeightOfTheBeast();
					this.Play.SummonUpdateShowsEquippedItems(this.Play);
					this.Play.UpdateCharacterTask();
					flag2 = true;
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00054300 File Offset: 0x00052500
		public bool NhiemVu1006(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = this.Play.CharacterBeast == null;
			bool flag2;
			if (flag)
			{
				this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				flag2 = false;
			}
			else
			{
				bool flag3 = this.Play.CharacterBeast.FLD_LEVEL >= 75 && this.Play.CharacterBeast.FLD_JOB_LEVEL == 2;
				if (flag3)
				{
					this.Play.SpiritBeastToClass(2, 3);
					this.Play.CharacterBeast.CalculateBasicData();
					this.Play.UpdateSpiritBeastHP_MP_SP();
					this.Play.UpdateSpiritBeastMartialArtsAndStatus();
					this.Play.UpdateTheWeightOfTheBeast();
					this.Play.SummonUpdateShowsEquippedItems(this.Play);
					this.Play.UpdateCharacterTask();
					flag2 = true;
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000543E0 File Offset: 0x000525E0
		public void TaskReminder(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			byte[] array = Converter.hexStringToByte("AA551400000084000600120033000000000000000000000055AA");
			Buffer.BlockCopy(BitConverter.GetBytes(NhiemVuID), 0, array, 10, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(ThaoTacD), 0, array, 12, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(NhiemVuGiaiDoanID), 0, array, 14, 2);
			Buffer.BlockCopy(BitConverter.GetBytes(this.Play.CharacterFullServerID), 0, array, 4, 2);
			bool flag = this.Play.Client != null;
			if (flag)
			{
				this.Play.Client.Send_Map_Data(array, array.Length);
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00054470 File Offset: 0x00052670
		public void NhiemVu18(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 10 && this.Play.Player_Job_leve < 1;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				this.Play.CharacterToProfession(0, 1);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(5, 0);
				this.Play.KiemSoatGold_SoLuong(1000000L, 1);
				this.Play.UpdateMoneyAndWeight();
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.AddItemOptions(1008000055, num, 10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				this.Play.UpdateCharacterData(this.Play);
				this.Play.UpdateMartialArtsAndStatus();
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag3 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag3)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x000545EC File Offset: 0x000527EC
		public void NhiemVu11(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 35 && this.Play.Player_Job_leve < 2 && this.Play.Player_Zx == 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
				this.Play.CharacterToProfession(1, 2);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(6, 0);
				this.Play.KiemSoatGold_SoLuong(2000000L, 1);
				this.Play.ThanNuVoCongDiemSo += 5;
				this.Play.UpdateMoneyAndWeight();
				this.Play.UpdateCharacterData(this.Play);
				this.Play.UpdateEquipmentEffectTo(this.Play, this.Play, 0);
				this.Play.UpdateMartialArtsAndStatus();
				break;
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag2 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag2)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00054760 File Offset: 0x00052960
		public void NhiemVu12(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 35 && this.Play.Player_Job_leve < 2 && this.Play.Player_Zx == 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
				this.Play.CharacterToProfession(2, 2);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(6, 0);
				this.Play.KiemSoatGold_SoLuong(2000000L, 1);
				this.Play.ThanNuVoCongDiemSo += 5;
				this.Play.UpdateMoneyAndWeight();
				this.Play.UpdateCharacterData(this.Play);
				this.Play.UpdateEquipmentEffectTo(this.Play, this.Play, 0);
				this.Play.UpdateMartialArtsAndStatus();
				break;
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag2 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag2)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000548D4 File Offset: 0x00052AD4
		public void NhiemVu45(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 60 && this.Play.Player_Job_leve < 3 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				this.Play.CharacterToProfession(this.Play.Player_Zx, 3);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(7, 0);
				this.Play.KiemSoatGold_SoLuong(3000000L, 1);
				this.Play.ThanNuVoCongDiemSo += 5;
				this.Play.UpdateMoneyAndWeight();
				this.Play.UpdateMartialArtsAndStatus();
				this.Play.KhoiTaoChungToiDa_TrangBiVatPham();
				this.Play.UpdateCharacterData(this.Play);
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.AddItemOptions(1008000003, num, 8, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num2 = this.Play.Find_Package_Empty(this.Play);
				bool flag3 = num2 != -1;
				if (flag3)
				{
					this.Play.AddItemOptions(1008000055, num2, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag4 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag4)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00054ACC File Offset: 0x00052CCC
		public void NhiemVu46(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 60 && this.Play.Player_Job_leve < 3 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				this.Play.CharacterToProfession(this.Play.Player_Zx, 3);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(7, 0);
				this.Play.KiemSoatGold_SoLuong(3000000L, 1);
				this.Play.ThanNuVoCongDiemSo += 5;
				this.Play.UpdateMoneyAndWeight();
				this.Play.UpdateCharacterData(this.Play);
				this.Play.UpdateMartialArtsAndStatus();
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.AddItemOptions(1008000003, num, 8, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num2 = this.Play.Find_Package_Empty(this.Play);
				bool flag3 = num2 != -1;
				if (flag3)
				{
					this.Play.AddItemOptions(1008000055, num2, 20, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag4 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag4)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00054CB8 File Offset: 0x00052EB8
		public void NhiemVu73(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = ThaoTacD == 1;
			if (flag)
			{
				bool flag2 = this.Play.Player_Level >= 80 && this.Play.Player_Job_leve < 4 && this.Play.Player_Zx != 0;
				if (flag2)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
			}
			switch (ThaoTacD)
			{
			case 2:
			{
				this.Play.CharacterToProfession(this.Play.Player_Zx, 4);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(8, 0);
				this.Play.NewLearningQigong(9, 0);
				this.Play.KiemSoatGold_SoLuong(5000000L, 1);
				this.Play.ThanNuVoCongDiemSo += 5;
				this.Play.UpdateCharacterData(this.Play);
				this.Play.UpdateMoneyAndWeight();
				this.Play.UpdateMartialArtsAndStatus();
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag3 = num != -1;
				if (flag3)
				{
					int num2 = 0;
					bool flag4 = this.Play.Player_Job == 1;
					if (flag4)
					{
						num2 = ((this.Play.Player_Zx != 1) ? 100202028 : 100201027);
					}
					else
					{
						bool flag5 = this.Play.Player_Job == 2;
						if (flag5)
						{
							num2 = ((this.Play.Player_Zx != 1) ? 200202028 : 200201027);
						}
						else
						{
							bool flag6 = this.Play.Player_Job == 3;
							if (flag6)
							{
								num2 = ((this.Play.Player_Zx != 1) ? 300202028 : 300201027);
							}
							else
							{
								bool flag7 = this.Play.Player_Job == 4;
								if (flag7)
								{
									num2 = ((this.Play.Player_Zx != 1) ? 400202028 : 400201027);
								}
								else
								{
									bool flag8 = this.Play.Player_Job == 5;
									if (flag8)
									{
										num2 = ((this.Play.Player_Zx != 1) ? 500202028 : 500201027);
									}
									else
									{
										bool flag9 = this.Play.Player_Job == 6;
										if (flag9)
										{
											num2 = ((this.Play.Player_Zx != 1) ? 700202028 : 700201027);
										}
										else
										{
											bool flag10 = this.Play.Player_Job == 7;
											if (flag10)
											{
												num2 = ((this.Play.Player_Zx != 1) ? 800202028 : 800201027);
											}
											else
											{
												bool flag11 = this.Play.Player_Job == 8;
												if (flag11)
												{
													num2 = 100204005;
												}
												else
												{
													bool flag12 = this.Play.Player_Job == 9;
													if (flag12)
													{
														num2 = 200204005;
													}
													else
													{
														bool flag13 = this.Play.Player_Job == 10;
														if (flag13)
														{
															num2 = ((this.Play.Player_Zx != 1) ? 900202030 : 900201029);
														}
														else
														{
															bool flag14 = this.Play.Player_Job == 11;
															if (flag14)
															{
																num2 = ((this.Play.Player_Zx != 1) ? 400204015 : 400204005);
															}
															else
															{
																bool flag15 = this.Play.Player_Job == 12;
																if (flag15)
																{
																	num2 = 300204005;
																}
																else
																{
																	bool flag16 = this.Play.Player_Job == 13;
																	if (flag16)
																	{
																		num2 = 500204005;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					bool flag17 = this.Play.Player_Job != 4 && this.Play.Player_Job != 6;
					if (flag17)
					{
						this.Play.AddItemOptions(num2, num, 1, 10000007, 70000023, 70000023, 70000023, 70000023, 0, 0, 0, 0, 0, 0);
					}
					else
					{
						this.Play.AddItemOptions(num2, num, 1, 10000007, 10000013, 10000013, 10000013, 10000013, 0, 0, 0, 0, 0, 0);
					}
				}
				int num3 = this.Play.Find_Package_Empty(this.Play);
				bool flag18 = num3 != -1;
				if (flag18)
				{
					this.Play.AddItemOptions(1008000003, num3, 10, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num4 = this.Play.Find_Package_Empty(this.Play);
				bool flag19 = num4 != -1;
				if (flag19)
				{
					this.Play.AddItemOptions(1008000006, num4, 5, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num5 = this.Play.Find_Package_Empty(this.Play);
				bool flag20 = num5 != -1;
				if (flag20)
				{
					this.Play.AddItemOptions(1008000055, num5, 25, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag21 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag21)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00055224 File Offset: 0x00053424
		public void NhiemVu74(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 80 && this.Play.Player_Job_leve < 4 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				this.Play.CharacterToProfession(this.Play.Player_Zx, 4);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(8, 0);
				this.Play.NewLearningQigong(9, 0);
				this.Play.KiemSoatGold_SoLuong(10000000L, 1);
				this.Play.ThanNuVoCongDiemSo += 5;
				this.Play.UpdateCharacterData(this.Play);
				this.Play.UpdateMoneyAndWeight();
				this.Play.UpdateMartialArtsAndStatus();
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					int num2 = 0;
					bool flag3 = this.Play.Player_Job == 1;
					if (flag3)
					{
						num2 = ((this.Play.Player_Zx != 1) ? 100202028 : 100201027);
					}
					else
					{
						bool flag4 = this.Play.Player_Job == 2;
						if (flag4)
						{
							num2 = ((this.Play.Player_Zx != 1) ? 200202028 : 200201027);
						}
						else
						{
							bool flag5 = this.Play.Player_Job == 3;
							if (flag5)
							{
								num2 = ((this.Play.Player_Zx != 1) ? 300202028 : 300201027);
							}
							else
							{
								bool flag6 = this.Play.Player_Job == 4;
								if (flag6)
								{
									num2 = ((this.Play.Player_Zx != 1) ? 400202028 : 400201027);
								}
								else
								{
									bool flag7 = this.Play.Player_Job == 5;
									if (flag7)
									{
										num2 = ((this.Play.Player_Zx != 1) ? 500202028 : 500201027);
									}
									else
									{
										bool flag8 = this.Play.Player_Job == 6;
										if (flag8)
										{
											num2 = ((this.Play.Player_Zx != 1) ? 700202028 : 700201027);
										}
										else
										{
											bool flag9 = this.Play.Player_Job == 7;
											if (flag9)
											{
												num2 = ((this.Play.Player_Zx != 1) ? 800202028 : 800201027);
											}
											else
											{
												bool flag10 = this.Play.Player_Job == 8;
												if (flag10)
												{
													num2 = 100204005;
												}
												else
												{
													bool flag11 = this.Play.Player_Job == 9;
													if (flag11)
													{
														num2 = 200204005;
													}
													else
													{
														bool flag12 = this.Play.Player_Job == 10;
														if (flag12)
														{
															num2 = ((this.Play.Player_Zx != 1) ? 900202030 : 900201029);
														}
														else
														{
															bool flag13 = this.Play.Player_Job == 11;
															if (flag13)
															{
																num2 = ((this.Play.Player_Zx != 1) ? 400204015 : 400204005);
															}
															else
															{
																bool flag14 = this.Play.Player_Job == 12;
																if (flag14)
																{
																	num2 = 300204005;
																}
																else
																{
																	bool flag15 = this.Play.Player_Job == 13;
																	if (flag15)
																	{
																		num2 = 500204005;
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					bool flag16 = this.Play.Player_Job != 4 && this.Play.Player_Job != 6;
					if (flag16)
					{
						this.Play.AddItemOptions(num2, num, 1, 10000007, 70000023, 70000023, 70000023, 70000023, 0, 0, 0, 0, 0, 0);
					}
					else
					{
						this.Play.AddItemOptions(num2, num, 1, 10000007, 10000013, 10000013, 10000013, 10000013, 0, 0, 0, 0, 0, 0);
					}
				}
				int num3 = this.Play.Find_Package_Empty(this.Play);
				bool flag17 = num3 != -1;
				if (flag17)
				{
					this.Play.AddItemOptions(1008000003, num3, 10, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num4 = this.Play.Find_Package_Empty(this.Play);
				bool flag18 = num4 != -1;
				if (flag18)
				{
					this.Play.AddItemOptions(1008000006, num4, 5, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num5 = this.Play.Find_Package_Empty(this.Play);
				bool flag19 = num5 != -1;
				if (flag19)
				{
					this.Play.AddItemOptions(1008000055, num5, 25, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag20 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag20)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x0005578C File Offset: 0x0005398C
		public void NhiemVu178(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 100 && this.Play.Player_Job_leve < 5 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				this.Play.CharacterToProfession(this.Play.Player_Zx, 5);
				this.TaskReminder(NhiemVuID, 21, 1);
				this.method_3(NhiemVuID, 1);
				this.Play.NewLearningQigong(10, 0);
				this.Play.LearningSkills(0, 25, 0);
				this.Play.LearningSkills(0, 26, 0);
				this.Play.LearningSkills(0, 27, 0);
				this.Play.UpdateCharacterData(this.Play);
				this.Play.UpdateKinhNghiemVaTraiNghiem();
				this.Play.KiemSoatGold_SoLuong(20000000L, 1);
				this.Play.ThanNuVoCongDiemSo += 5;
				this.Play.UpdateMoneyAndWeight();
				this.Play.UpdateMartialArtsAndStatus();
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.AddItemOptions(1008000003, num, 15, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num2 = this.Play.Find_Package_Empty(this.Play);
				bool flag3 = num2 != -1;
				if (flag3)
				{
					this.Play.AddItemOptions(1008000006, num2, 5, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				int num3 = this.Play.Find_Package_Empty(this.Play);
				bool flag4 = num3 != -1;
				if (flag4)
				{
					this.Play.AddItemOptions(1008000055, num3, 30, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag5 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag5)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x000559FC File Offset: 0x00053BFC
		public void NhiemVu300(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 115 && this.Play.Player_Job_leve < 6 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.CharacterToProfession(this.Play.Player_Zx, 6);
					this.TaskReminder(NhiemVuID, 21, 1);
					this.method_3(NhiemVuID, 1);
					this.Play.SendThe6TurnSkillBook(num);
					this.Play.UpdateCharacterData(this.Play);
					this.Play.UpdateKinhNghiemVaTraiNghiem();
					this.Play.KhoiTaoChungToiDa_TrangBiVatPham();
					this.Play.KiemSoatGold_SoLuong(30000000L, 1);
					this.Play.ThanNuVoCongDiemSo += 5;
					this.Play.UpdateMoneyAndWeight();
					this.Play.UpdateMartialArtsAndStatus();
					int num2 = this.Play.Find_Package_Empty(this.Play);
					bool flag3 = num2 != -1;
					if (flag3)
					{
						this.Play.AddItemOptions(1008000003, num2, 20, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num3 = this.Play.Find_Package_Empty(this.Play);
					bool flag4 = num3 != -1;
					if (flag4)
					{
						this.Play.AddItemOptions(1008000006, num3, 10, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num4 = this.Play.Find_Package_Empty(this.Play);
					bool flag5 = num4 != -1;
					if (flag5)
					{
						this.Play.AddItemOptions(1008000055, num4, 40, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					this.Play.HeThongNhacNho("Túi không có chỗ trống.");
					this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag6 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag6)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00055C90 File Offset: 0x00053E90
		public void NhiemVu301(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 120 && this.Play.Player_Job_leve < 7 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.CharacterToProfession(this.Play.Player_Zx, 7);
					this.TaskReminder(NhiemVuID, 21, 1);
					this.method_3(NhiemVuID, 1);
					this.Play.SendTheSevenTurnSkillBook(num);
					this.Play.UpdateCharacterData(this.Play);
					this.Play.UpdateKinhNghiemVaTraiNghiem();
					this.Play.KhoiTaoChungToiDa_TrangBiVatPham();
					this.Play.KiemSoatGold_SoLuong(50000000L, 1);
					this.Play.ThanNuVoCongDiemSo += 5;
					this.Play.UpdateMoneyAndWeight();
					this.Play.UpdateMartialArtsAndStatus();
					int num2 = this.Play.Find_Package_Empty(this.Play);
					bool flag3 = num2 != -1;
					if (flag3)
					{
						this.Play.AddItemOptions(1008000003, num2, 20, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num3 = this.Play.Find_Package_Empty(this.Play);
					bool flag4 = num3 != -1;
					if (flag4)
					{
						this.Play.AddItemOptions(1008000006, num3, 10, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num4 = this.Play.Find_Package_Empty(this.Play);
					bool flag5 = num4 != -1;
					if (flag5)
					{
						this.Play.AddItemOptions(1008000055, num4, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					this.Play.HeThongNhacNho("Túi không có chỗ trống.");
					this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag6 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag6)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00055F24 File Offset: 0x00054124
		public void method_0(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 130 && this.Play.Player_Job_leve < 8 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.CharacterToProfession(this.Play.Player_Zx, 8);
					this.TaskReminder(NhiemVuID, 21, 1);
					this.method_3(NhiemVuID, 1);
					this.Play.SendThe8TurnSkillBook(num);
					this.Play.UpdateCharacterData(this.Play);
					this.Play.UpdateKinhNghiemVaTraiNghiem();
					this.Play.KhoiTaoChungToiDa_TrangBiVatPham();
					this.Play.KiemSoatGold_SoLuong(80000000L, 1);
					this.Play.ThanNuVoCongDiemSo += 5;
					this.Play.UpdateMoneyAndWeight();
					this.Play.UpdateMartialArtsAndStatus();
					int num2 = this.Play.Find_Package_Empty(this.Play);
					bool flag3 = num2 != -1;
					if (flag3)
					{
						this.Play.AddItemOptions(1008000003, num2, 30, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num3 = this.Play.Find_Package_Empty(this.Play);
					bool flag4 = num3 != -1;
					if (flag4)
					{
						this.Play.AddItemOptions(1008000006, num3, 20, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num4 = this.Play.Find_Package_Empty(this.Play);
					bool flag5 = num4 != -1;
					if (flag5)
					{
						this.Play.AddItemOptions(1008000055, num4, 100, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					this.Play.HeThongNhacNho("Túi không có chỗ trống.");
					this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag6 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag6)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000561B8 File Offset: 0x000543B8
		public void method_1(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 140 && this.Play.Player_Job_leve < 9 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 10, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.CharacterToProfession(this.Play.Player_Zx, 9);
					this.TaskReminder(NhiemVuID, 21, 1);
					this.method_3(NhiemVuID, 1);
					this.Play.KiemSoatGold_SoLuong(100000000L, 1);
					this.Play.ThanNuVoCongDiemSo += 5;
					this.Play.SendNineTurnSkillBook(num);
					this.Play.UpdateCharacterData(this.Play);
					this.Play.UpdateKinhNghiemVaTraiNghiem();
					this.Play.KhoiTaoChungToiDa_TrangBiVatPham();
					this.Play.UpdateMoneyAndWeight();
					this.Play.UpdateMartialArtsAndStatus();
					int num2 = this.Play.Find_Package_Empty(this.Play);
					bool flag3 = num2 != -1;
					if (flag3)
					{
						this.Play.AddItemOptions(1008000003, num2, 30, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num3 = this.Play.Find_Package_Empty(this.Play);
					bool flag4 = num3 != -1;
					if (flag4)
					{
						this.Play.AddItemOptions(1008000006, num3, 20, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num4 = this.Play.Find_Package_Empty(this.Play);
					bool flag5 = num4 != -1;
					if (flag5)
					{
						this.Play.AddItemOptions(1008000055, num4, 200, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					this.Play.HeThongNhacNho("Túi không có chỗ trống.");
					this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag6 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag6)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00056454 File Offset: 0x00054654
		public void method_2(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			switch (ThaoTacD)
			{
			case 1:
			{
				bool flag = this.Play.Player_Level >= 150 && this.Play.Player_Job_leve < 10 && this.Play.Player_Zx != 0;
				if (flag)
				{
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 10, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 2:
			{
				bool flag2 = this.Play.Find_Package_Empty(this.Play) != -1;
				if (flag2)
				{
					this.Play.CharacterToProfession(this.Play.Player_Zx, 10);
					this.TaskReminder(NhiemVuID, 21, 1);
					this.method_3(NhiemVuID, 1);
					this.Play.KiemSoatGold_SoLuong(200000000L, 1);
					this.Play.ThanNuVoCongDiemSo += 5;
					this.Play.SendThe10TurnSkillBook();
					this.Play.UpdateCharacterData(this.Play);
					this.Play.UpdateKinhNghiemVaTraiNghiem();
					this.Play.KhoiTaoChungToiDa_TrangBiVatPham();
					this.Play.UpdateMoneyAndWeight();
					this.Play.UpdateMartialArtsAndStatus();
					int num = this.Play.Find_Package_Empty(this.Play);
					bool flag3 = num != -1;
					if (flag3)
					{
						this.Play.AddItemOptions(1008000003, num, 30, 0, 2019990000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num2 = this.Play.Find_Package_Empty(this.Play);
					bool flag4 = num2 != -1;
					if (flag4)
					{
						this.Play.AddItemOptions(1008000006, num2, 20, 0, 2016000000, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
					int num3 = this.Play.Find_Package_Empty(this.Play);
					bool flag5 = num3 != -1;
					if (flag5)
					{
						this.Play.AddItemOptions(1008000055, num3, 200, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
					}
				}
				else
				{
					this.Play.HeThongNhacNho("Túi không có chỗ trống.");
					this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				}
				break;
			}
			case 3:
				this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
				break;
			case 4:
			{
				bool flag6 = this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag6)
				{
					this.Play.NhiemVu.Remove(NhiemVuID);
				}
				this.TaskReminder(NhiemVuID, 41, NhiemVuGiaiDoanID);
				break;
			}
			case 5:
				this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
				break;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000566E8 File Offset: 0x000548E8
		public void method_3(int NhiemVuID, int NhiemVuGiaiDoanID)
		{
			X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai;
			bool flag = this.Play.NhiemVu.TryGetValue(NhiemVuID, out x_Nhiem_Vu_Loai);
			if (flag)
			{
				x_Nhiem_Vu_Loai.NhiemVuGiaiDoanID = NhiemVuGiaiDoanID;
			}
			else
			{
				X_Nhiem_Vu_Loai x_Nhiem_Vu_Loai2 = new X_Nhiem_Vu_Loai();
				x_Nhiem_Vu_Loai2.NhiemVuID = NhiemVuID;
				x_Nhiem_Vu_Loai2.NhiemVuGiaiDoanID = NhiemVuGiaiDoanID;
				bool flag2 = !this.Play.NhiemVu.ContainsKey(NhiemVuID);
				if (flag2)
				{
					this.Play.NhiemVu.Add(NhiemVuID, x_Nhiem_Vu_Loai2);
				}
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00056760 File Offset: 0x00054960
		public void NhiemVu9998(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = NhiemVuGiaiDoanID == 0;
			if (flag)
			{
				switch (ThaoTacD)
				{
				case 1:
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
					break;
				case 2:
					this.TaskReminder(NhiemVuID, 21, NhiemVuGiaiDoanID);
					this.method_3(NhiemVuID, 1);
					break;
				case 3:
					this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
					break;
				case 5:
					this.TaskReminder(NhiemVuID, 51, NhiemVuGiaiDoanID);
					break;
				}
			}
			else
			{
				int num = this.Play.Find_Package_Empty(this.Play);
				bool flag2 = num != -1;
				if (flag2)
				{
					this.Play.IncreaseItem2(BitConverter.GetBytes(RxjhClass.GetDBItmeId()), BitConverter.GetBytes(1700101), num, BitConverter.GetBytes(1), new byte[56]);
					this.TaskReminder(NhiemVuID, 11, 2);
					this.method_3(NhiemVuID, 2);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 10, NhiemVuGiaiDoanID);
				}
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00056850 File Offset: 0x00054A50
		public void NhiemVu9202(int NhiemVuID, int ThaoTacD, int NhiemVuGiaiDoanID)
		{
			bool flag = NhiemVuGiaiDoanID == 0;
			if (flag)
			{
				switch (ThaoTacD)
				{
				case 1:
					this.TaskReminder(NhiemVuID, 11, NhiemVuGiaiDoanID);
					break;
				case 2:
					this.TaskReminder(NhiemVuID, 21, NhiemVuGiaiDoanID);
					this.method_3(NhiemVuID, 1);
					break;
				case 3:
					this.TaskReminder(NhiemVuID, 31, NhiemVuGiaiDoanID);
					break;
				}
			}
			else
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				for (int i = 0; i < 36; i++)
				{
					bool flag2 = BitConverter.ToInt32(this.Play.Item_In_Bag[i].VatPham_ID, 0) == 1000000161;
					if (flag2)
					{
						num = 1;
					}
					else
					{
						bool flag3 = BitConverter.ToInt32(this.Play.Item_In_Bag[i].VatPham_ID, 0) == 1000000162;
						if (flag3)
						{
							num2 = 1;
						}
						else
						{
							bool flag4 = BitConverter.ToInt32(this.Play.Item_In_Bag[i].VatPham_ID, 0) == 1000000163;
							if (flag4)
							{
								num3 = 1;
							}
							else
							{
								bool flag5 = BitConverter.ToInt32(this.Play.Item_In_Bag[i].VatPham_ID, 0) == 1000000164;
								if (flag5)
								{
									num4 = 1;
								}
								else
								{
									bool flag6 = BitConverter.ToInt32(this.Play.Item_In_Bag[i].VatPham_ID, 0) == 1000000199;
									if (flag6)
									{
										num5 = 1;
									}
								}
							}
						}
					}
				}
				bool flag7 = num != 0 && num2 != 0 && num3 != 0 && num4 != 0 && num5 != 0;
				if (flag7)
				{
					for (int j = 0; j < 36; j++)
					{
						bool flag8 = BitConverter.ToInt32(this.Play.Item_In_Bag[j].VatPham_ID, 0) == 1000000161;
						if (flag8)
						{
							this.Play.SubtractItems(j, 1);
						}
						else
						{
							bool flag9 = BitConverter.ToInt32(this.Play.Item_In_Bag[j].VatPham_ID, 0) == 1000000162;
							if (flag9)
							{
								this.Play.SubtractItems(j, 1);
							}
							else
							{
								bool flag10 = BitConverter.ToInt32(this.Play.Item_In_Bag[j].VatPham_ID, 0) == 1000000163;
								if (flag10)
								{
									this.Play.SubtractItems(j, 1);
								}
								else
								{
									bool flag11 = BitConverter.ToInt32(this.Play.Item_In_Bag[j].VatPham_ID, 0) == 1000000164;
									if (flag11)
									{
										this.Play.SubtractItems(j, 1);
									}
									else
									{
										bool flag12 = BitConverter.ToInt32(this.Play.Item_In_Bag[j].VatPham_ID, 0) == 1000000199;
										if (flag12)
										{
											this.Play.SubtractItems(j, 1);
										}
									}
								}
							}
						}
					}
					this.Play.AddItems(BitConverter.GetBytes(RxjhClass.GetDBItmeId()), BitConverter.GetBytes(1000000365), this.Play.Find_Package_Empty(this.Play), BitConverter.GetBytes(1), new byte[56]);
					this.TaskReminder(NhiemVuID, 11, 2);
					this.method_3(NhiemVuID, 3);
				}
				else
				{
					this.TaskReminder(NhiemVuID, 12, NhiemVuGiaiDoanID);
				}
			}
		}

		// Token: 0x0400058E RID: 1422
		private Players Play;
	}
}
