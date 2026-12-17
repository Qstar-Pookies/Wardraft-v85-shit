// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public static class PurchaseErrors // TypeDefIndex: 1962
{
	// Fields
	[CompilerGenerated]
	private static string <Last>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastMessage>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <LastCode>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <LastHttp>k__BackingField; // 0x14
	[CompilerGenerated]
	private static bool <LastCancelled>k__BackingField; // 0x18
	[CompilerGenerated]
	private static int <Count>k__BackingField; // 0x1C

	// Properties
	public static string Last { get; set; }
	public static string LastMessage { get; set; }
	public static int LastCode { get; set; }
	public static int LastHttp { get; set; }
	public static bool LastCancelled { get; set; }
	public static int Count { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_Last()
	{
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_PurchaseErrors._Last_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Last(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_PurchaseErrors_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
		}
		Wardraft_Arsenal_PurchaseErrors._Last_k__BackingField = value;
		pWVar4 = Wardraft_Arsenal_PurchaseErrors_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static string get_LastMessage()
	{
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_PurchaseErrors._LastMessage_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastMessage(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Arsenal_PurchaseErrors._LastMessage_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static int get_LastCode()
	{
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_PurchaseErrors._LastCode_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastCode(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
		}
		Wardraft_Arsenal_PurchaseErrors._LastCode_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastHttp()
	{
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_PurchaseErrors._LastHttp_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastHttp(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
		}
		Wardraft_Arsenal_PurchaseErrors._LastHttp_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_LastCancelled()
	{
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_PurchaseErrors._LastCancelled_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastCancelled(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
		}
		Wardraft_Arsenal_PurchaseErrors._LastCancelled_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Count()
	{
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_PurchaseErrors._Count_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Count(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
		}
		Wardraft_Arsenal_PurchaseErrors._Count_k__BackingField = value;
		return;
	}

	public static void Clear()
	{
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		Wardraft_Arsenal_PurchaseErrors_c *pWVar3;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = "";
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_PurchaseErrors._Last_k__BackingField = pSVar1;
		func_0x026009b8(Wardraft_Arsenal_PurchaseErrors_TypeInfo.static_fields,pSVar1);
		pSVar1 = "";
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar2 = &Wardraft_Arsenal_PurchaseErrors._LastMessage_k__BackingField;
		*ppSVar2 = pSVar1;
		func_0x026009b8(ppSVar2,pSVar1);
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
		Wardraft_Arsenal_PurchaseErrors._LastCode_k__BackingField = 0;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
		}
		pWVar3.static_fields._LastHttp_k__BackingField = 0;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
		}
		pWVar3.static_fields._LastCancelled_k__BackingField = false;
		return;
	}

	public static string Set(string what, string sku, int code, int http, string rawMessage)
	{
		int iVar1;
		System_String_o *str0;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o **ppSVar4;
		System_String_array *values;
		System_String_o *pSVar5;
		Wardraft_Arsenal_PurchaseErrors_c *pWVar6;
		System_String_o *str2;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		MethodInfo *method_00;
		char cVar7;
		int iStack_58;
		int iStack_54;

		pSVar3 = sku;
		iStack_58 = http;
		iStack_54 = code;
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar3 = extraout_x1_00;
		}
		pSVar3 = Wardraft_Arsenal_PurchaseErrors.Readable(rawMessage,pSVar3);
		bVar2 = Wardraft_Arsenal_PurchaseErrors.IsCancel(rawMessage,method_00);
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
		Wardraft_Arsenal_PurchaseErrors._LastCancelled_k__BackingField = bVar2;
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar6 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
		}
		ppSVar4 = &pWVar6.static_fields._LastMessage_k__BackingField;
		*ppSVar4 = pSVar3;
		func_0x026009b8(ppSVar4,pSVar3);
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
		Wardraft_Arsenal_PurchaseErrors._LastCode_k__BackingField = code;
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar6 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
		}
		pWVar6.static_fields._LastHttp_k__BackingField = http;
		values = func_0x02600adc(string___TypeInfo,10);
		if ((int)values.Length != 0) {
			values[0] = what;
			func_0x026009b8(values.m_Items,what);
			if (1 < (uint)values.Length) {
				values[1] = " '";
				func_0x026009b8(values.m_Items + 1);
				if (2 < (uint)values.Length) {
					values[2] = sku;
					func_0x026009b8(values.m_Items + 2,sku);
					if (3 < (uint)values.Length) {
						values[3] = "': ";
						func_0x026009b8(values.m_Items + 3);
						if (4 < (uint)values.Length) {
							values[4] = pSVar3;
							func_0x026009b8(values.m_Items + 4,pSVar3);
							if (5 < (uint)values.Length) {
								values[5] = " (code ";
								func_0x026009b8(values.m_Items + 5);
								pSVar5 = System_Int32.ToString((int)&iStack_54);
								if (6 < (uint)values.Length) {
									values[6] = pSVar5;
									func_0x026009b8(values.m_Items + 6,pSVar5);
									if (7 < (uint)values.Length) {
										values[7] = ", http ";
										func_0x026009b8(values.m_Items + 7);
										pSVar5 = System_Int32.ToString((int)&iStack_58);
										if (8 < (uint)values.Length) {
											values[8] = pSVar5;
											func_0x026009b8(values.m_Items + 8,pSVar5);
											if (9 < (uint)values.Length) {
												values[9] = ")";
												func_0x026009b8();
												pSVar5 = System_String.Concat(values);
												if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												Wardraft_Arsenal_PurchaseErrors._Last_k__BackingField = pSVar5;
												func_0x026009b8(Wardraft_Arsenal_PurchaseErrors_TypeInfo.static_fields,pSVar5);
												if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												iVar1 = Wardraft_Arsenal_PurchaseErrors. _Count_k__BackingField;
												if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar6 = Wardraft_Arsenal_PurchaseErrors_TypeInfo;
												Wardraft_Arsenal_PurchaseErrors. _Count_k__BackingField = iVar1 + 1;
												if ((pWVar6._2).cctor_finished == 0) {
													func_0x02600b6c();
													cVar7 = Wardraft_Arsenal_PurchaseErrors. _LastCancelled_k__BackingField;
													if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
												}
												else {
													cVar7 = pWVar6.static_fields._LastCancelled_k__BackingField;
												}
												if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar5 = Wardraft_Arsenal_PurchaseErrors. _Last_k__BackingField;
												if (cVar7 == '\0') {
													bVar2 = System_String.IsNullOrEmpty(rawMessage);
													str0 = "[Store] ";
													str2 = "";
													if ((!bVar2) && (bVar2 = System_String.op_Equality(rawMessage,pSVar3), str2 = "", !bVar2)) {
														str2 = System_String.Concat(" | raw: ",rawMessage);
													}
													pSVar5 = System_String.Concat(str0,pSVar5,str2);
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													UnityEngine_Debug.LogWarning(pSVar5);
												}
												else {
													pSVar5 = System_String.Concat("[Store] ",pSVar5," = cancelled by the player");
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													UnityEngine_Debug.Log(pSVar5);
												}
												return pSVar3;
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
		ThrowIndexOutOfRangeException();
	}

	public static bool IsCancel(string raw)
	{
		bool bVar1;
		int iVar2;

		bVar1 = System_String.IsNullOrEmpty(raw);
		if (bVar1) {
			bVar1 = false;
		}
		else {
			iVar2 = System_String.IndexOf(raw,"cancel",5);
			bVar1 = (bool)((byte)~(byte)((uint)iVar2 >> 0x18) >> 7);
		}
		return bVar1;
	}

	public static string Readable(string raw)
	{
		bool bVar1;
		System_String_o *this;
		System_String_o *value;
		MethodInfo *method_00;

		bVar1 = System_String.IsNullOrEmpty(raw);
		this = "no answer from the store";
		if (!bVar1) {
			method_00 = 0x0;
			bVar1 = System_String.StartsWith(this,"{");
			if (bVar1) {
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				value = Wardraft_Arsenal_PurchaseErrors.Field(this,"displayable_message",method_00);
				bVar1 = System_String.IsNullOrEmpty(value);
				if (bVar1) {
					if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					value = Wardraft_Arsenal_PurchaseErrors.Field(this,"message",method_00);
				}
				bVar1 = System_String.IsNullOrEmpty(value);
				if (!bVar1) {
					return value;
				}
			}
		}
		return this;
	}

	private static string Field(string json, string key)
	{
		bool bVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		System_Text_RegularExpressions_Match_o *this;
		System_Text_RegularExpressions_GroupCollection_o *__this_00;
		System_Text_RegularExpressions_Group_o *__this_01;
		undefined8 uVar4;
		undefined8 uVar5;
		System_Text_StringBuilder_o *__this_02;
		System_Globalization_CultureInfo_o *pSVar6;
		long lVar7;
		int iVar8;
		int index;
		int startIndex;

		pSVar3 = System_String.Concat("\"",key,"\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
		if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Text_RegularExpressions_Regex_TypeInfo);
		}
		this = System_Text_RegularExpressions_Regex.Match(json,pSVar3);
		if (this != null) {
			bVar1 = System_Text_RegularExpressions_Group.get_Success(this);
			if (!bVar1) {
				return 0x0;
			}
			__this_00 =  (**(code **)(*(long *)this + 0x188)) (this,*(undefined8 *)(*(long *)this + 400));
			if ((__this_00 != null) && (__this_01 = System_Text_RegularExpressions_GroupCollection.get_Item(__this_00,1), __this_01 != null)) {
				pSVar3 = System_Text_RegularExpressions_Capture.get_Value(__this_01);
				if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_Text_RegularExpressions_Regex_TypeInfo);
				}
				if (pSVar3 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"str");
					FUN_04a9ebd0(uVar4,uVar5,0);
					uVar5 = func_0x02600a20(&Method_System_Text_RegularExpressions_Regex_Unescape__);
					FUN_02600b5c(uVar4,uVar5);
				}
				if ((System_Text_RegularExpressions_RegexParser_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pSVar3 != null) {
					if (0 < pSVar3._stringLength) {
						index = 0;
						do {
							uVar2 = System_String.get_Chars(pSVar3,index);
							if (uVar2 == 0x5c) {
								__this_02 = FUN_049c1b84(0x10,0);
								if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(System_Globalization_CultureInfo_TypeInfo);
								}
								pSVar6 = System_Globalization_CultureInfo.get_InvariantCulture();
								lVar7 = func_0x02600c80(System_Text_RegularExpressions_RegexParser_TypeInfo);
								FUN_05041c30(lVar7,pSVar6);
								if ((lVar7 != 0) && (FUN_05041d0c(lVar7,pSVar3), __this_02 != null)) {
									System_Text_StringBuilder.Append(__this_02,pSVar3,0,index);
									iVar8 = pSVar3._stringLength;
									do {
										startIndex = index + 1;
										*(int *)(lVar7 + 0x40) = startIndex;
										if (startIndex < iVar8) {
											uVar2 = FUN_0504355c(lVar7);
											System_Text_StringBuilder.Append(__this_02,uVar2);
											startIndex = *(int *)(lVar7 + 0x40);
											iVar8 = pSVar3._stringLength;
										}
										index = startIndex;
										if (startIndex < iVar8) {
											do {
												uVar2 = System_String.get_Chars(pSVar3,index);
												if (uVar2 == 0x5c) break;
												index = index + 1;
											} while (index < pSVar3._stringLength);
										}
										System_Text_StringBuilder.Append(__this_02,pSVar3,startIndex,index - startIndex);
										iVar8 = pSVar3._stringLength;
										if (iVar8 <= index) {
											if (__this_02 != null) {
												pSVar3 =  (*(__this_02.klass.vtable)._3_ToString.methodPtr) (__this_02,(__this_02.klass.vtable)._3_ToString.method);
												FUN_049c1c58(__this_02);
												return pSVar3;
											}
											ThrowNullReferenceException(0,0);
										}
									} while( true );
								}
								goto LAB_05043558;
							}
							index = index + 1;
						} while (index < pSVar3._stringLength);
					}
					return pSVar3;
				}
		LAB_05043558:
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static string Short(int max = 40)
	{
		int iVar1;
		bool bVar2;
		ushort uVar3;
		int iVar4;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o **ppSVar6;
		System_String_o *pSVar7;
		int iStack_44;

		iStack_44 = 0;
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Arsenal_PurchaseErrors._LastCancelled_k__BackingField == false) {
			if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo,method);
			}
			if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_String.IsNullOrEmpty(Wardraft_Arsenal_PurchaseErrors. _Last_k__BackingField);
			if (!bVar2) {
				this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(this);
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Arsenal_PurchaseErrors._LastMessage_k__BackingField;
				pSVar5 = "";
				if (pSVar7 != null) {
					pSVar5 = pSVar7;
				}
				if (pSVar5 != null) {
					pSVar5 = System_String.ToUpperInvariant(pSVar5);
					iStack_44 = 0;
					if (pSVar5 != null) {
						if (0 < pSVar5._stringLength) {
							do {
								iVar1 = iStack_44;
								uVar3 = System_String.get_Chars(pSVar5,iStack_44);
								if (((ushort)(uVar3 - 0x41) < 0x1a) || ((ushort)(uVar3 - 0x30) < 10)) {
		LAB_02c93f6c:
									if (this == null) goto LAB_02c9413c;
		LAB_02c93f78:
									System_Text_StringBuilder.Append(this,uVar3);
								}
								else {
									if (" .,:-()'/!?" == null) goto LAB_02c9413c;
									iVar4 = System_String.IndexOf(" .,:-()'/!?",uVar3);
									if (-1 < iVar4) goto LAB_02c93f6c;
									if (this == null) goto LAB_02c9413c;
									iVar4 = System_Text_StringBuilder.get_Length(this);
									if (0 < iVar4) {
										iVar4 = System_Text_StringBuilder.get_Length(this);
										uVar3 = System_Text_StringBuilder.get_Chars(this,iVar4 + -1);
										if (uVar3 == 0x20) goto LAB_02c93f80;
										uVar3 = 0x20;
										goto LAB_02c93f78;
									}
								}
		LAB_02c93f80:
								iStack_44 = iVar1 + 1;
							} while (iStack_44 < pSVar5._stringLength);
						}
						if ((this != null) && (pSVar5 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method), pSVar5 != null)) {
							pSVar5 = System_String.Trim(pSVar5);
							if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Arsenal_PurchaseErrors_TypeInfo);
							}
							if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar7 = "ERROR: ";
							if (Wardraft_Arsenal_PurchaseErrors._LastCode_k__BackingField != 0) {
								if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iStack_44 = Wardraft_Arsenal_PurchaseErrors. _LastCode_k__BackingField;
								pSVar7 = System_Int32.ToString((int)&iStack_44);
								pSVar7 = System_String.Concat("ERROR ",pSVar7,": ");
							}
							pSVar5 = System_String.Concat(pSVar7,pSVar5);
							if (pSVar5 != null) {
								if (pSVar5._stringLength <= max) {
									return pSVar5;
								}
								pSVar5 = System_String.Substring(pSVar5,0,max - 3U & ((int)(max - 3U) >> 0x1f ^ 0xffffffffU));
								if (pSVar5 != null) {
									pSVar5 = System_String.TrimEnd(pSVar5);
									pSVar5 = System_String.Concat(pSVar5,"...");
									return pSVar5;
								}
							}
						}
					}
				}
		LAB_02c9413c:
				ThrowNullReferenceException();
			}
			ppSVar6 = &"TRY LATER";
		}
		else {
			ppSVar6 = &"CANCELLED";
		}
		return *ppSVar6;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_PurchaseErrors_StaticFields *pWVar4;

		Wardraft_Arsenal_PurchaseErrors._Last_k__BackingField = "";
		pWVar4 = Wardraft_Arsenal_PurchaseErrors_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

