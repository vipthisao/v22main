using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Timers;
using RxjhServer.HelperTools;
using RxjhServer.Network;

namespace RxjhServer
{
	// Token: 0x02000047 RID: 71
	[SecureMethod]
	public class Connect
	{
		// Token: 0x060003DC RID: 988 RVA: 0x0001FE30 File Offset: 0x0001E030
		public Connect()
		{
			this.dataReceive = new byte[102400];
			this.timer_0 = new global::System.Timers.Timer(5000.0);
			this.timer_0.Elapsed += this.timer_0_Elapsed;
			this.timer_0.AutoReset = true;
			this.timer_0.Enabled = true;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0001FE9C File Offset: 0x0001E09C
		private void timer_0_Elapsed(object sender, ElapsedEventArgs e)
		{
			bool flag = this.socket_0 != null;
			if (flag)
			{
				bool flag2 = !this.socket_0.Connected;
				if (flag2)
				{
					this.Sestup();
				}
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0001FED4 File Offset: 0x0001E0D4
		public void Sestup()
		{
			try
			{
				IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Parse(World.AccountVerificationServerIP), World.AccountVerificationServerPort);
				this.socket_0 = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				this.socket_0.BeginConnect(ipendPoint, new AsyncCallback(this.method_0), this.socket_0);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(2, string.Concat(new object[]
				{
					"Error connecting to the account verification server      ",
					World.AccountVerificationServerPort,
					"      IP      ",
					World.AccountVerificationServerIP.ToString(),
					"      ",
					ex.Message
				}));
			}
		}

        // Token: 0x060003DF RID: 991 RVA: 0x0001FF8C File Offset: 0x0001E18C
        public void Dispose()
        {
            if (this.timer_0 != null)
            {
                Form1.WriteLine(1, "Disposing timer.");
                this.timer_0.Enabled = false;
                this.timer_0.Close();
                this.timer_0.Dispose();
            }

            try
            {
                if (this.socket_0 != null)
                {
                    Form1.WriteLine(1, "Shutting down socket.");
                    this.socket_0.Shutdown(SocketShutdown.Both);
                    this.socket_0.Close();
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, $"Error shutting down socket: {ex.Message}");
            }
            finally
            {
                this.socket_0 = null;
            }
        }


        // Token: 0x060003E0 RID: 992 RVA: 0x00020018 File Offset: 0x0001E218
        public void ReviewUserLogin()
        {
            try
            {
                StringBuilder stringBuilder = new StringBuilder();
                foreach (NetState netState in World.list.Values)
                {
                    string text = "NULL";
                    int num = 0;
                    if (netState.TreoMay)
                    {
                        num = 1;
                    }
                    int num2 = 0;
                    string text2 = string.Empty;
                    string text3 = string.Empty;
                    int num3 = 0;
                    string text4 = string.Empty;
                    string text5 = string.Empty;
                    Players players = World.KiemTra_PlayerWorld_ID(netState.WorldId);
                    if (players != null)
                    {
                        text = players.UserName;
                        num2 = players.OriginalServerSerialNumber;
                        text2 = players.OriginalServerIP;
                        text3 = players.OriginalServerPort.ToString();
                        num3 = players.OriginalServerID;
                        text4 = players.SilverCoinSquareServerIP;
                        text5 = players.SilverCoinSquareServerPort.ToString();
                    }
                    stringBuilder.Append(netState.Player.Userid);
                    stringBuilder.Append("-");
                    stringBuilder.Append(netState.ToString());
                    stringBuilder.Append("-");
                    stringBuilder.Append(netState.BindAccount);
                    stringBuilder.Append("-");
                    stringBuilder.Append(num);
                    stringBuilder.Append("-");
                    stringBuilder.Append(text);
                    stringBuilder.Append("-");
                    stringBuilder.Append(num2);
                    stringBuilder.Append("-");
                    stringBuilder.Append(text2);
                    stringBuilder.Append("-");
                    stringBuilder.Append(text3);
                    stringBuilder.Append("-");
                    stringBuilder.Append(num3);
                    stringBuilder.Append("-");
                    stringBuilder.Append(text4);
                    stringBuilder.Append("-");
                    stringBuilder.Append(text5);
                    stringBuilder.Append("-");
                    stringBuilder.Append(netState.WorldId);
                    stringBuilder.Append(",");
                }
                if (stringBuilder.Length > 0)
                {
                    stringBuilder.Remove(stringBuilder.Length - 1, 1);
                }
                World.conn.Transmit("复查用户登陆|" + (stringBuilder != null ? stringBuilder.ToString() : null));
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, "Review NguoiChoiDangNhap error" + ex.Message);
            }
        }


        // Token: 0x060003E1 RID: 993 RVA: 0x000202B4 File Offset: 0x0001E4B4
        private void method_0(IAsyncResult iasyncResult_0)
		{
			try
			{
				((Socket)iasyncResult_0.AsyncState).EndConnect(iasyncResult_0);
				try
				{
					this.Transmit(string.Concat(new object[]
					{
						"服务器连接登陆|",
						World.ServerID,
						"|",
						World.MaximumOnline,
						"|",
						CRC32.GetEXECRC32()
					}));
					Form1.WriteLine(2, string.Concat(new object[]
					{
						"Account server connected successfully      port      ",
						World.AccountVerificationServerPort,
						"      IP      ",
						World.AccountVerificationServerIP
					}));
					this.socket_0.BeginReceive(this.dataReceive, 0, this.dataReceive.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), this);
					Thread.Sleep(500);
					Connect connect = this;
					object[] array;
					(array = new object[4])[0] = "更新服务器端口|";
					array[1] = World.ServerID;
					array[2] = "|";
					array[3] = World.GameServerPort2;
					connect.Transmit(string.Concat(array));
					this.ReviewUserLogin();
				}
				catch (Exception ex)
				{
					Form1.WriteLine(1, "Authentication server ConnectCallbackerror：" + ex.Message);
				}
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "Account server connection error：" + ex2.Message);
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00020448 File Offset: 0x0001E648
		public virtual void OnReceiveData(IAsyncResult iasyncResult_0)
		{
			try
			{
				int num = this.socket_0.EndReceive(iasyncResult_0);
				bool flag = num > 0 && this.socket_0.Connected;
				if (flag)
				{
					this.ProcessDataReceived(this.dataReceive, num);
					this.socket_0.BeginReceive(this.dataReceive, 0, this.dataReceive.Length, SocketFlags.None, new AsyncCallback(this.OnReceiveData), this);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Account server      Receive error：" + ex.Message);
			}
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000204E4 File Offset: 0x0001E6E4
		public static byte[] Compress(byte[] byte_0)
		{
			byte[] array2;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Compress, true);
				gzipStream.Write(byte_0, 0, byte_0.Length);
				gzipStream.Close();
				byte[] array = new byte[memoryStream.Length];
				memoryStream.Position = 0L;
				memoryStream.Read(array, 0, array.Length);
				memoryStream.Close();
				array2 = array;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
			return array2;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0002056C File Offset: 0x0001E76C
		public static string CompressString(string string_0)
		{
			return Convert.ToBase64String(Connect.Compress(Encoding.GetEncoding("UTF-8").GetBytes(string_0)));
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00020598 File Offset: 0x0001E798
		public void Transmit(string string_0)
		{
			try
			{
				bool flag = this.socket_0 != null && this.socket_0.Connected;
				if (flag)
				{
					byte[] bytes = Encoding.Default.GetBytes(string_0);
					this.Send(bytes, bytes.Length);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Authentication server Transmiterror：" + string_0 + ex.Message);
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0002060C File Offset: 0x0001E80C
		public virtual void Send(byte[] byte_0, int int_0)
		{
			try
			{
				byte[] array = new byte[int_0 + 6];
				array[0] = 204;
				array[1] = 153;
				Buffer.BlockCopy(Buffer.GetBytes(int_0), 0, array, 2, 4);
				Buffer.BlockCopy(byte_0, 0, array, 6, int_0);
				this.socket_0.BeginSend(array, 0, int_0 + 6, SocketFlags.None, new AsyncCallback(this.OnSended2), this);
			}
			catch (SocketException ex)
			{
				Form1.WriteLine(1, "Account server      Transmiterror：" + ex.Message);
			}
			catch (Exception ex2)
			{
				Form1.WriteLine(1, "Account server      Transmiterror：" + ex2.Message);
			}
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000206C8 File Offset: 0x0001E8C8
		public void OnSended2(IAsyncResult iasyncResult_0)
		{
			try
			{
				this.socket_0.EndSend(iasyncResult_0);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Account server      Transmiterror：" + ex.Message);
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00020714 File Offset: 0x0001E914
		public void ProcessDataReceived(byte[] byte_0, int int_0)
		{
			try
			{
				int num = 0;
				bool flag = 204 == byte_0[0] && 153 == byte_0[1];
				if (flag)
				{
					byte[] array = new byte[4];
					Buffer.BlockCopy(byte_0, 2, array, 0, 4);
					int num2 = Buffer.ToInt32(array, 0);
					bool flag2 = int_0 >= num2 + 6;
					if (flag2)
					{
						for (;;)
						{
							byte[] array2 = new byte[num2];
							Buffer.BlockCopy(byte_0, num + 6, array2, 0, num2);
							num += num2 + 6;
							this.DataReceived(array2, num2);
							bool flag3 = num >= int_0 || byte_0[num] != 204 || byte_0[num + 1] != 153;
							if (flag3)
							{
								break;
							}
							Buffer.BlockCopy(byte_0, num + 2, array, 0, 4);
							num2 = (int)Buffer.ToInt16(array, 0);
						}
					}
				}
				else
				{
					Form1.WriteLine(1, string.Concat(new object[]
					{
						"LoginServer in Chinese. Package：",
						byte_0[0],
						"      ",
						byte_0[1]
					}));
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "error：" + ex.Message);
				Console.WriteLine(ex.Message);
				Console.WriteLine(ex.Source);
				Console.WriteLine(ex.StackTrace);
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00020870 File Offset: 0x0001EA70
		public void DataReceived(byte[] byte_0, int int_0)
		{
			string @string = Encoding.Default.GetString(byte_0);
			try
			{
				string[] array = @string.Split(new char[] { '|' });
				string text = array[0];
				bool flag = text != null;
				if (flag)
				{
					uint num = Class3.smethod_0(text);
					bool flag2 = num <= 2038516028U;
					if (flag2)
					{
						bool flag3 = num <= 1306863018U;
						if (flag3)
						{
							bool flag4 = num <= 935011129U;
							if (flag4)
							{
								bool flag5 = num != 12574353U;
								if (flag5)
								{
									bool flag6 = num != 293814719U;
									if (flag6)
									{
										bool flag7 = num == 935011129U;
										if (flag7)
										{
											bool flag8 = text == "获取服务器列表";
											if (flag8)
											{
												Players players = World.KiemTraNguoiChoi(array[1]);
												bool flag9 = players != null;
												if (flag9)
												{
													for (int i = 2; i < array.Length - 1; i++)
													{
														players.UpdateServerList(array[i]);
													}
												}
											}
										}
									}
									else
									{
										bool flag10 = text == "开启宝盒";
										if (flag10)
										{
											this.MoRa_RuongVatPham(array[1], array[2], array[3]);
										}
									}
								}
								else
								{
									bool flag11 = text == "势力战掉线" && World.TheLucChien_Giam_NguoiChoi != null && !World.TheLucChien_Giam_NguoiChoi.ContainsKey(array[1]);
									if (flag11)
									{
										World.TheLucChien_Giam_NguoiChoi.Add(array[1], array[2]);
									}
								}
							}
							else
							{
								bool flag12 = num != 936733853U;
								if (flag12)
								{
									bool flag13 = num != 1115043000U;
									if (flag13)
									{
										bool flag14 = num != 1306863018U;
										if (flag14)
										{
											goto IL_E23;
										}
										bool flag15 = !(text == "PK提示");
										if (flag15)
										{
											goto IL_E23;
										}
										string string2 = Encoding.GetEncoding(1252).GetString(Converter._StringToByteArray(array[2]));
										using (IEnumerator<Players> enumerator = World.allConnectedChars.Values.GetEnumerator())
										{
											while (enumerator.MoveNext())
											{
												Players players2 = enumerator.Current;
												players2.GameMessage(string2, 1, "");
											}
											goto IL_E23;
										}
									}
									bool flag16 = text == "狮吼功";
									if (flag16)
									{
										this.RoarPower(array[1], array[2], array[3]);
									}
								}
								else
								{
									bool flag17 = text == "狮子吼";
									if (flag17)
									{
										bool flag18 = Buffer.IsEquals(array[1], "OK");
										if (flag18)
										{
											World.SendFullServerLionRoarMessageBroadcastData(int.Parse(array[2]), array[3], int.Parse(array[4]), array[5], int.Parse(array[6]), int.Parse(array[7]), int.Parse(array[8]));
										}
										else
										{
											NetState netState;
											bool flag19 = World.list.TryGetValue(int.Parse(array[2]), out netState);
											if (flag19)
											{
												netState.Player.HeThongNhacNho("Sư tử hống xếp hàng đâ\u0300y xin chờ đợi.....");
											}
										}
									}
								}
							}
						}
						else
						{
							bool flag20 = num <= 1658660851U;
							if (flag20)
							{
								bool flag21 = num != 1409266929U;
								if (flag21)
								{
									bool flag22 = num != 1613984784U;
									if (flag22)
									{
										bool flag23 = num == 1658660851U;
										if (flag23)
										{
											bool flag24 = text == "势力战进程";
											if (flag24)
											{
												World.TheLucChien_Progress = int.Parse(array[1]);
											}
										}
									}
									else
									{
										bool flag25 = text == "移除势力战掉线" && World.TheLucChien_Giam_NguoiChoi != null && World.TheLucChien_Giam_NguoiChoi.ContainsKey(array[1]);
										if (flag25)
										{
											World.TheLucChien_Giam_NguoiChoi.Remove(array[1]);
										}
									}
								}
								else
								{
									bool flag26 = text == "传音消息";
									if (flag26)
									{
										World.GuiDi_TruyenAm_TinTuc(int.Parse(array[1]), array[2], array[3], array[4], int.Parse(array[5]), array[6]);
									}
								}
							}
							else
							{
								bool flag27 = num != 1846846822U;
								if (flag27)
								{
									bool flag28 = num != 1930274563U;
									if (flag28)
									{
										bool flag29 = num != 2038516028U;
										if (flag29)
										{
											goto IL_E23;
										}
										try
										{
											string text2 = array[2];
											int num2 = int.Parse(array[4]);
											string text3 = array[1];
											bool flag30 = num2 != World.ServerID;
											if (flag30)
											{
												GuildSupportSettingsClass guildSupportByCode = GuildSupportSettingsClass.GetGuildSupportByCode2(text2);
												bool flag31 = guildSupportByCode != null;
												if (flag31)
												{
													foreach (Players players3 in World.allConnectedChars.Values)
													{
														bool flag32 = players3.GangName == text3;
														if (flag32)
														{
															players3.KichHoatTroCapBangPhai(guildSupportByCode, 0.0);
														}
													}
												}
											}
											goto IL_E23;
										}
										catch (Exception ex)
										{
											int num3 = 1;
											string text4 = "BangPhaiTroCap Error [] : ";
											Exception ex2 = ex;
											Form1.WriteLine(num3, text4 + ((ex2 != null) ? ex2.ToString() : null));
											goto IL_E23;
										}
									}
									bool flag33 = text == "情侣提示";
									if (flag33)
									{
										this.CoupleTips(array[1], array[2]);
									}
								}
								else
								{
									bool flag34 = text == "更新配置";
									if (flag34)
									{
										this.UpdateConfiguration(array[1], array[2]);
									}
								}
							}
						}
					}
					else
					{
						bool flag35 = num <= 2888238993U;
						if (flag35)
						{
							bool flag36 = num <= 2124471572U;
							if (flag36)
							{
								bool flag37 = num != 2045065696U;
								if (flag37)
								{
									bool flag38 = num != 2048662807U;
									if (flag38)
									{
										bool flag39 = num != 2124471572U;
										if (flag39)
										{
											goto IL_E23;
										}
										bool flag40 = text == "用户踢出" && array[1].Length != 0;
										if (flag40)
										{
											this.UserKicksOut(int.Parse(array[1]));
											goto IL_E23;
										}
										goto IL_E23;
									}
									else
									{
										bool flag41 = text == "势力战人数";
										if (flag41)
										{
											World.TheLucChien_ChinhPhai_SoNguoi = int.Parse(array[1]);
											World.TheLucChien_TaPhai_SoNguoi = int.Parse(array[2]);
											goto IL_E23;
										}
										goto IL_E23;
									}
								}
								else
								{
									bool flag42 = !(text == "帮派消息");
									if (flag42)
									{
										goto IL_E23;
									}
									int num4 = 0;
									try
									{
										string text5 = array[3];
										num4 = 1;
										string text6 = array[2];
										num4 = 2;
										int num5 = int.Parse(array[4]);
										num4 = 3;
										string text7 = array[1];
										num4 = 4;
										bool flag43 = text6 == "KichHoatPhongHoThanDien";
										if (flag43)
										{
											using (IEnumerator<Players> enumerator3 = World.allConnectedChars.Values.GetEnumerator())
											{
												while (enumerator3.MoveNext())
												{
													Players players4 = enumerator3.Current;
													bool flag44 = players4.GangName == text7;
													if (flag44)
													{
														num4 = 6;
														players4.HeThongNhacNho(string.Concat(new object[] { "[", text5, "] đã khởi động phó bản Phòng Hộ Thần Điện tại kênh [", num5, "]" }), 3, "");
														players4.HeThongNhacNho("Các hiệp khách đồng môn nhanh chóng đến tương trợ!!!", 3, "");
													}
												}
												goto IL_84B;
											}
										}
										bool flag45 = text6 == "6317";
										if (flag45)
										{
											using (IEnumerator<Players> enumerator4 = World.allConnectedChars.Values.GetEnumerator())
											{
												while (enumerator4.MoveNext())
												{
													Players players5 = enumerator4.Current;
													bool flag46 = players5.GangName == text7;
													if (flag46)
													{
														num4 = 6;
														players5.GameNotice(1, 6317, string.Concat(World.ServerID), "");
													}
												}
												goto IL_84B;
											}
										}
										bool flag47 = World.ServerID != num5;
										if (flag47)
										{
											num4 = 5;
											foreach (Players players6 in World.allConnectedChars.Values)
											{
												bool flag48 = players6.GangName == text7;
												if (flag48)
												{
													num4 = 6;
													players6.HeThongNhacNho(string.Concat(new object[] { "(", num5, ") ", text6 }), 3, text5);
												}
											}
										}
										IL_84B:
										num4 = 9;
										goto IL_E23;
									}
									catch (Exception ex3)
									{
										Form1.WriteLine(1, string.Concat(new object[] { "ChatGuild Error [", num4, "] : ", ex3 }));
										goto IL_E23;
									}
								}
							}
							bool flag49 = num != 2689145870U;
							if (flag49)
							{
								bool flag50 = num != 2831938062U;
								if (flag50)
								{
									bool flag51 = num != 2888238993U;
									if (flag51)
									{
										goto IL_E23;
									}
									bool flag52 = text == "PVP";
									if (flag52)
									{
										for (int j = 1; j < array.Length; j++)
										{
											Players players7 = World.KiemTra_Ten_NguoiChoi(array[j]);
											bool flag53 = players7 != null;
											if (flag53)
											{
												players7.FLD_VIP = 1;
												players7.UpdateCharacterData(players7);
											}
										}
										goto IL_E23;
									}
									goto IL_E23;
								}
								else
								{
									bool flag54 = text == "刷怪掉宝";
									if (flag54)
									{
										this.DanhQuai_RoiHop(array[1], array[2], array[3]);
										goto IL_E23;
									}
									goto IL_E23;
								}
							}
							else
							{
								bool flag55 = !(text == "ChatAll") || array[1].Length == 0 || !(array[1] == "OK") || World.ChatAllServer_OnOff == 0;
								if (flag55)
								{
									goto IL_E23;
								}
								string text8 = array[3];
								string text9 = array[5];
								int num6 = int.Parse(array[6]);
								bool flag56 = World.ServerID == num6;
								if (flag56)
								{
									goto IL_E23;
								}
								using (IEnumerator<Players> enumerator6 = World.allConnectedChars.Values.GetEnumerator())
								{
									while (enumerator6.MoveNext())
									{
										Players players8 = enumerator6.Current;
										bool flag57 = players8.OnOffChatAll == 1;
										if (flag57)
										{
											players8.GameMessage(string.Concat(new object[] { "(", num6, ") ", text9 }), 24, text8);
										}
									}
									goto IL_E23;
								}
							}
						}
						bool flag58 = num <= 3264094646U;
						if (flag58)
						{
							bool flag59 = num != 2956427845U;
							if (flag59)
							{
								bool flag60 = num != 2978865490U;
								if (flag60)
								{
									bool flag61 = num == 3264094646U;
									if (flag61)
									{
										bool flag62 = text == "帐号服务器断开连接" && this.socket_0 != null;
										if (flag62)
										{
											this.socket_0.Close();
										}
									}
								}
								else
								{
									bool flag63 = text == "用户换线登陆";
									if (flag63)
									{
										Form1.WriteLine(1, "Received LS：" + @string);
										this.UserChangeLogin(int.Parse(array[4]), array[1], array[2], array[3], array[7], array[8], array[9], array[10], array[11], array[12], array[13], array[6], array[14]);
									}
								}
							}
							else
							{
								bool flag64 = text == "用户登陆";
								if (flag64)
								{
									this.NguoiChoiDangNhap(int.Parse(array[2]), array[1], array[3], array[4], array[5], array[6], array[7], array[8], array[9]);
								}
							}
						}
						else
						{
							bool flag65 = num <= 3727864345U;
							if (flag65)
							{
								bool flag66 = num != 3655320413U;
								if (flag66)
								{
									bool flag67 = num != 3727864345U;
									if (flag67)
									{
										goto IL_E23;
									}
									bool flag68 = text == "用户踢出ID" && array[1].Length != 0;
									if (flag68)
									{
										this.UserKicksOutID(array[1]);
										goto IL_E23;
									}
									goto IL_E23;
								}
								else
								{
									try
									{
										string string3 = Encoding.GetEncoding(1252).GetString(Converter._StringToByteArray(array[2]));
										int num7 = int.Parse(array[4]);
										string text10 = array[1];
										foreach (Players players9 in World.allConnectedChars.Values)
										{
											bool flag69 = players9.GangName == text10;
											if (flag69)
											{
												players9.GameMessage(string.Concat(new object[] { "(", num7, ") ", string3 }), 3, "");
											}
										}
										goto IL_E23;
									}
									catch (Exception ex4)
									{
										int num8 = 1;
										string text11 = "ThongBaoBangPhai Error [] : ";
										Exception ex5 = ex4;
										Form1.WriteLine(num8, text11 + ((ex5 != null) ? ex5.ToString() : null));
										goto IL_E23;
									}
								}
							}
							bool flag70 = num != 4014676641U;
							if (flag70)
							{
								bool flag71 = num != 4253856169U;
								if (flag71)
								{
									goto IL_E23;
								}
								bool flag72 = !(text == "OpClient");
								if (flag72)
								{
									goto IL_E23;
								}
								try
								{
									Players players10 = World.KiemTra_PlayerWorld_ID(int.Parse(array[1]));
									bool flag73 = players10 != null;
									if (flag73)
									{
										bool flag74 = players10.Client != null;
										if (flag74)
										{
											players10.OpClient(int.Parse(array[2]));
										}
									}
									else
									{
										NetState netState2;
										bool flag75 = World.list.TryGetValue(int.Parse(array[1]), out netState2);
										if (flag75)
										{
											bool flag76 = netState2.Player != null;
											if (flag76)
											{
												netState2.Player.OpClient(int.Parse(array[2]));
											}
											else
											{
												byte[] array2 = Converter.hexStringToByte("AA5512000100BB00040001000000000000000000000055AA");
												Buffer.BlockCopy(Buffer.GetBytes(int.Parse(array[2])), 0, array2, 10, 2);
												Buffer.BlockCopy(Buffer.GetBytes(int.Parse(array[1])), 0, array2, 4, 2);
												netState2.Send_Map_Data(array2, array2.Length);
											}
										}
									}
									goto IL_E23;
								}
								catch
								{
									goto IL_E23;
								}
							}
							bool flag77 = text == "发送公告";
							if (flag77)
							{
								string string4 = Encoding.GetEncoding(1252).GetString(Converter._StringToByteArray(array[2]));
								Connect.GuiThongBao2(int.Parse(array[1]), string4);
							}
						}
					}
				}
				IL_E23:;
			}
			catch (Exception ex6)
			{
				Form1.WriteLine(1, "Verify that the server receives the error：" + @string + ex6.Message);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x000217E8 File Offset: 0x0001F9E8
		private static byte[] smethod_0(string string_0)
		{
			string_0 = string_0.Replace("      ", string.Empty);
			bool flag = string_0.Length % 2 != 0;
			if (flag)
			{
				string_0 += "      ";
			}
			byte[] array = new byte[string_0.Length / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(string_0.Substring(i * 2, 2), 16);
			}
			return array;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00021864 File Offset: 0x0001FA64
		public void UpdateConfiguration(string string_0, string string_1)
		{
			Players players = World.KiemTraNguoiChoi(string_0);
			bool flag = players != null;
			if (flag)
			{
				bool flag2 = players.ShortcutBar.Contains(1008000044);
				if (flag2)
				{
					players.CharactersToAddMax_HP += 300;
				}
				bool flag3 = players.ShortcutBar.Contains(1008000045);
				if (flag3)
				{
					players.CharactersToAddMax_MP += 200;
				}
				bool flag4 = !players.WhetherToUpdateTheConfiguration;
				if (flag4)
				{
					byte[] array = Converter.hexStringToByte(string_1);
					Buffer.BlockCopy(Buffer.GetBytes(players.CharacterFullServerID), 0, array, 4, 2);
					players.ChangeTheLineToUpdateTheConfiguration(array, array.Length);
				}
				players.ClientSettings = string_1;
				players.CapNhat_HP_MP_SP();
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00021924 File Offset: 0x0001FB24
		public void NguoiChoiDangNhap(int int_0, string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, string string_7)
		{
			try
			{
				NetState netState;
				bool flag = World.list.TryGetValue(int_0, out netState);
				if (flag)
				{
					netState.Player.KetNoi_DangNhap2(string_0, string_1, string_2, string_3, string_4, string_5, string_6, string_7);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Authentication server NguoiChoiDangNhaperror：" + ex.Message);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00021990 File Offset: 0x0001FB90
		public void UserChangeLogin(int int_0, string string_0, string string_1, string string_2, string string_3, string string_4, string string_5, string string_6, string string_7, string string_8, string string_9, string string_10, string string_11)
		{
			try
			{
				NetState netState;
				bool flag = World.list.TryGetValue(int_0, out netState);
				if (flag)
				{
					netState.Player.ChangeLineAccountLogin(string_0, int.Parse(string_1), int.Parse(string_2), int_0, string_3, string_4, string_5, string_6, string_7, string_8, string_9, string_10, string_11);
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "Verify UserChangeLogin:" + ex.Message);
			}
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00021A10 File Offset: 0x0001FC10
		public void RoarPower(string string_0, string string_1, string string_2)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players != null;
					if (flag)
					{
						players.HeThongNhacNho(string_1, 21, string_0 + "：Tuyến đường：" + string_2 + "Tuyến");
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "TransmitRoarPowererror:" + ex.Message);
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00021AB0 File Offset: 0x0001FCB0
		public void DanhQuai_RoiHop(string string_0, string string_1, string string_2)
		{
			try
			{
				World.ToanCucNhacNho("DanhQuai_RoiHop:line:" + string_2 + "line", 22, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "TransmitDanhQuai_RoiHoperror:" + ex.Message);
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00021B08 File Offset: 0x0001FD08
		public void CoupleTips(string string_0, string string_1)
		{
			try
			{
				World.ToanCucNhacNho("Couple NhacNho:", 20, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "TransmitDanhQuai_RoiHoperror:" + ex.Message);
			}
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00021B54 File Offset: 0x0001FD54
		public void PKNhacNho(string string_0, string string_1)
		{
			try
			{
				World.ToanCucNhacNho("PKNhacNho:", 1, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "TransmitDanhQuai_RoiHoperror:" + ex.Message);
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00021BA0 File Offset: 0x0001FDA0
		public void MoRa_RuongVatPham(string string_0, string string_1, string string_2)
		{
			try
			{
				World.ToanCucNhacNho("MoRa_RuongVatPham:line:" + string_2 + "line", 22, string_1);
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "TransmitMoRa_RuongVatPhamerror:" + ex.Message);
			}
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x00021BF8 File Offset: 0x0001FDF8
		public void GuiThongBao(int int_0, string string_0)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players != null;
					if (flag)
					{
						switch (int_0)
						{
						case 0:
							players.SystemNotification(string_0);
							break;
						case 1:
							players.SystemRollingAnnouncement(string_0);
							break;
						case 2:
							players.HeThongNhacNho(string_0, 10, "");
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "GuiThongBaoerror:" + ex.Message);
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00021CC0 File Offset: 0x0001FEC0
		public static void GuiThongBao2(int int_0, string string_0)
		{
			try
			{
				foreach (Players players in World.allConnectedChars.Values)
				{
					bool flag = players != null;
					if (flag)
					{
						switch (int_0)
						{
						case 0:
							players.SystemNotification(string_0);
							break;
						case 1:
							players.SystemRollingAnnouncement(string_0);
							break;
						case 2:
							players.GameMessage(string_0, 10, "Thông báo");
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Form1.WriteLine(1, "GuiThongBaoerror:" + ex.Message);
			}
		}

        // Token: 0x060003F5 RID: 1013 RVA: 0x00021D88 File Offset: 0x0001FF88
        public void UserKicksOut(int int_0)
        {
            try
            {
                Players players = World.KiemTra_PlayerWorld_ID(int_0);
                string text = string.Empty;
                string text2 = string.Empty;
                string text3 = string.Empty;

                if (players != null)
                {
                    text = players.Userid;
                    text2 = players.UserName;
                    text3 = players.Client.ToString();

                    if (players.Client.TreoMay)
                    {
                        players.Client.DisposedOffline();
                        World.OffLine_SoLuong--;
                        if (World.OffLine_SoLuong < 0)
                        {
                            World.OffLine_SoLuong = 0;
                        }
                    }
                    else
                    {
                        players.kickidlog("UserKicksOut()");
                        players.OpClient(1);
                        players.Logout();
                        players.Client.Dispose();
                        Form1.WriteLine(100, "Disconnected![Mã dis 01]");
                        logo.logdis("Disconnected![Mã dis 01]");
                    }

                    // Đảm bảo người chơi bị xóa khỏi danh sách
                    World.list.Remove(int_0);
                }

                NetState netState;
                if (World.list.TryGetValue(int_0, out netState))
                {
                    netState.delWorldIdd(int_0);
                    netState.Dispose();
                }

                Form1.WriteLine(3, $"UserKicksOut [{text}]-[{text2}] {text3}");
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, $"Authentication server UserKicksOuterror: {int_0} - {ex.Message}");
            }
        }


        // Token: 0x060003F6 RID: 1014 RVA: 0x00021F14 File Offset: 0x00020114
        public void UserKicksOutID(string string_0)
        {
            try
            {
                Players players = World.KiemTraNguoiChoi(string_0);
                if (players != null)
                {
                    string userid = players.Userid;
                    string userName = players.UserName;

                    if (players.Client.TreoMay)
                    {
                        players.Client.DisposedOffline();
                        World.OffLine_SoLuong--;
                        if (World.OffLine_SoLuong < 0)
                        {
                            World.OffLine_SoLuong = 0;
                        }
                    }
                    else
                    {
                        players.OpClient(1);
                        players.kickidlog("Player repeats Login - UserKicksOutID()");
                        players.Logout();
                        players.Client.Dispose();
                        Form1.WriteLine(100, "Disconnected![Mã dis 02]");
                        logo.logdis("Disconnected![Mã dis 02]");
                    }

                    World.conn.Transmit($"踢出玩家ID|{World.ServerID}|{string_0}");
                    Form1.WriteLine(3, $"Player repeats Login - UserKicksOutID [{players.Userid}]-[{players.UserName}] {players.Client.ToString()}");

                    // Đảm bảo người chơi bị xóa khỏi danh sách
                    World.list.Remove(players.CharacterFullServerID);
                    ListActiveConnections();
                }
            }
            catch (Exception ex)
            {
                Form1.WriteLine(1, $"Authentication server UserKicksOuterror: {string_0} - {ex.Message}");
            }
        }
        public void ListActiveConnections()
        {
            Form1.WriteLine(3, "Calling ListActiveConnections...");
            foreach (var netState in World.list.Values)
            {
                if (netState != null && netState.WorldId != 101) // Bỏ qua ID khởi động server
                {
                    var socketConnected = netState.Socket != null ? netState.Socket.Connected : false;
                    var playerUserId = netState.Player != null ? netState.Player.Userid : "N/A";
                    var playerUserName = netState.Player != null ? netState.Player.UserName : "N/A";
                    var playerOriginalServerIP = netState.Player != null ? netState.Player.OriginalServerIP : "N/A";
                    var playerOriginalServerPort = netState.Player != null ? netState.Player.OriginalServerPort.ToString() : "N/A";

                    Form1.WriteLine(3, $"Active connection: " +
                                        $"NetState ID: {netState.WorldId}, " +
                                        $"UserID: {playerUserId}, " +
                                        $"UserName: {playerUserName}, " +
                                        $"Socket Connected: {socketConnected}, " +
                                        $"Connection Time: {netState.Ljtime}, " +
                                        $"OffAttack: {netState.OffAttack}, " +
                                        $"TreoMay: {netState.TreoMay}, " +
                                        $"IP Address: {netState.ToStringValue}, " +
                                        $"Port: {netState.port}, " +
                                        $"Original Server IP: {playerOriginalServerIP}, " +
                                        $"Original Server Port: {playerOriginalServerPort}");

                    // Check if Timer has been disposed
                    bool timerDisposed = netState.Timer_0 == null || !netState.Timer_0.Enabled;
                    Form1.WriteLine(3, $"Timer disposed: {timerDisposed}");

                    // Check if NetState has been removed from list
                    bool netStateRemoved = !World.list.ContainsKey(netState.WorldId);
                    Form1.WriteLine(3, $"NetState removed from list: {netStateRemoved}");
                }
                else if (netState == null)
                {
                    Form1.WriteLine(3, "NetState is null.");
                }
            }
        }










        // Token: 0x0400019B RID: 411
        private global::System.Timers.Timer timer_0;

		// Token: 0x0400019C RID: 412
		private Socket socket_0;

		// Token: 0x0400019D RID: 413
		private byte[] dataReceive;
	}
}
