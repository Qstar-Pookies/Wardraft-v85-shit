// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum OgBadgeSale.Phase // TypeDefIndex: 1968
{
	// Fields
	public int value__; // 0x0
	public const OgBadgeSale.Phase None = 0;
	public const OgBadgeSale.Phase Counting = 1;
	public const OgBadgeSale.Phase LastDay = 2;
	public const OgBadgeSale.Phase Ended = 3;
}

// Namespace: Wardraft.Arsenal
public static class OgBadgeSale // TypeDefIndex: 1969
{
	// Fields
	public const string TitleKey = "wd_og_badge_end";
	public const string Sku = "og_pack";
	public const string ItemId = "og_badge";
	private static Nullable<DateTime> end; // 0x0
	private static DateTime serverAtSync; // 0x10
	private static readonly Stopwatch mono; // 0x18
	private static bool synced; // 0x20
	public static Nullable<DateTime> TestEnd; // 0x28
	public static Nullable<DateTime> TestNow; // 0x38
	[CompilerGenerated]
	private static int <Changed>k__BackingField; // 0x48

	// Properties
	public static int Changed { get; set; }
	public static Nullable<DateTime> End { get; }
	public static bool HasServerTime { get; }
	public static DateTime ServerNow { get; }
	public static TimeSpan Left { get; }
	public static OgBadgeSale.Phase State { get; }
	public static string Label { get; }

	// Methods

	public static void SetEnd(string raw)
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Nullable_DateTime__o SVar2;

		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		SVar2 = Wardraft_Arsenal_OgBadgeSale.Parse(raw,method);
		Wardraft_Arsenal_OgBadgeSale.end = SVar2;
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Arsenal_OgBadgeSale._Changed_k__BackingField;
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_OgBadgeSale._Changed_k__BackingField = iVar1 + 1;
		return;
	}

	public static Nullable<DateTime> Parse(string raw)
	{
		System_Nullable_DateTime__o SVar1;
		bool bVar2;
		System_String_o *s;
		System_Globalization_CultureInfo_o *provider;
		System_DateTime_o SVar3;
		System_DateTime_o SStack_38;
		System_Nullable_DateTime__o SStack_30;

		SStack_38._dateData = 0;
		bVar2 = System_String.IsNullOrWhiteSpace(raw);
		if (!bVar2) {
			s = System_String.Trim(raw);
			if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Globalization_CultureInfo_TypeInfo);
			}
			provider = System_Globalization_CultureInfo.get_InvariantCulture();
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_DateTime_TypeInfo);
			}
			bVar2 = System_DateTime.TryParse(s,provider,0x50,&SStack_38);
			SVar3._dateData = SStack_38._dateData;
			if (bVar2) {
				if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar3 = System_DateTime.SpecifyKind(SVar3,1);
				SStack_30.hasValue = false;
				SStack_30._1_7_ = 0;
				SStack_30.value._dateData = 0;
				System_Nullable<DateTime>.ctor(&SStack_30,SVar3,Method_System_Nullable<DateTime>__ctor__);
				goto LAB_02c95180;
			}
		}
		SStack_30.hasValue = false;
		SStack_30._1_7_ = 0;
		SStack_30.value._dateData = 0;
		LAB_02c95180:
		SVar1.value._dateData = SStack_30.value._dateData;
		SVar1.hasValue = SStack_30.hasValue;
		SVar1._1_7_ = SStack_30._1_7_;
		return SVar1;
	}

	public static void SyncServer(DateTime utc)
	{
		int iVar1;
		System_DateTime_o SVar2;
		System_Diagnostics_Stopwatch_o *this;
		Wardraft_Arsenal_OgBadgeSale_c *pWVar3;
		MethodInfo *extraout_x1;

		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo,method);
		}
		SVar2 = System_DateTime.SpecifyKind(utc,1);
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_OgBadgeSale_TypeInfo);
		}
		pWVar3 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
		(Wardraft_Arsenal_OgBadgeSale.serverAtSync)._dateData = SVar2._dateData;
		this = pWVar3.static_fields.mono;
		if (this != null) {
			System_Diagnostics_Stopwatch.Restart(this);
			pWVar3 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
			Wardraft_Arsenal_OgBadgeSale.synced = true;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
			}
			iVar1 = pWVar3.static_fields._Changed_k__BackingField;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
			}
			pWVar3.static_fields._Changed_k__BackingField = iVar1 + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_Changed()
	{
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_OgBadgeSale._Changed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Changed(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_OgBadgeSale_TypeInfo,method);
		}
		Wardraft_Arsenal_OgBadgeSale._Changed_k__BackingField = value;
		return;
	}

	public static Nullable<DateTime> get_End()
	{
		System_Nullable_DateTime__o *pSVar1;
		ulong uVar2;
		Wardraft_Arsenal_OgBadgeSale_StaticFields *pWVar3;
		System_Nullable_DateTime__o SVar4;

		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Arsenal_OgBadgeSale_TypeInfo.static_fields;
		uVar2 = *(ulong *)&pWVar3.TestEnd;
		if ((uVar2 & 0xff) == 0) {
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Arsenal_OgBadgeSale_TypeInfo.static_fields;
			}
			pSVar1 = &pWVar3.end;
			uVar2 = *(ulong *)&pWVar3.end;
		}
		else {
			pSVar1 = &pWVar3.TestEnd;
		}
		SVar4.value._dateData = (pSVar1.value)._dateData;
		SVar4._0_8_ = uVar2;
		return SVar4;
	}

	public static bool get_HasServerTime()
	{
		bool bVar1;
		Wardraft_Arsenal_OgBadgeSale_StaticFields *pWVar2;

		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo.static_fields;
		if ((pWVar2.TestNow).hasValue == false) {
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo.static_fields;
			}
			bVar1 = pWVar2.synced != false;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	public static DateTime get_ServerNow()
	{
		System_TimeSpan_o SVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		Wardraft_Arsenal_OgBadgeSale_StaticFields *pWVar5;
		ulong uVar6;
		ulong uVar7;

		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Arsenal_OgBadgeSale_TypeInfo.static_fields;
		if ((pWVar5.TestNow).hasValue != false) {
			return (System_DateTime_o)(pWVar5.TestNow).value._dateData;
		}
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_Arsenal_OgBadgeSale_TypeInfo.static_fields;
		}
		uVar6 = (pWVar5.serverAtSync)._dateData;
		SVar1 = System_Diagnostics_Stopwatch.get_Elapsed(pWVar5.mono);
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_DateTime_TypeInfo);
		}
		if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = uVar6 & 0x3fffffffffffffff;
		if ((-SVar1._ticks == uVar7 || (long)-uVar7 < SVar1._ticks) && (SVar1._ticks <= (long)(0x2bca2875f4373fff - uVar7))) {
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return (System_DateTime_o)(uVar7 + SVar1._ticks | uVar6 & 0xc000000000000000);
		}
		func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
		uVar2 = func_0x02600c80();
		uVar3 = func_0x02600a20(&"t");
		uVar4 = func_0x02600a20(&"The added or subtracted value results in an un-representable DateTime.");
		FUN_04aa2428(uVar2,uVar3,uVar4,0);
		uVar3 = func_0x02600a20(&Method_System_DateTime_op_Addition__);
		FUN_02600b5c(uVar2,uVar3);
	}

	public static TimeSpan get_Left()
	{
		bool bVar1;
		Wardraft_Arsenal_OgBadgeSale_c *pWVar2;
		System_DateTime_o d1;
		System_DateTime_o d2;
		System_TimeSpan_o SVar3;
		System_Nullable_DateTime__o SStack_30;

		pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		SStack_30 = Wardraft_Arsenal_OgBadgeSale.get_End(pWVar2);
		if ((SStack_30._0_8_ & 0xff) != 0) {
			pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Arsenal_OgBadgeSale.get_HasServerTime(pWVar2);
			if (bVar1) {
				pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				SStack_30 = Wardraft_Arsenal_OgBadgeSale.get_End(pWVar2);
				d1 = System_Nullable<DateTime>.get_Value(&SStack_30,Method_System_Nullable<DateTime>_get_Value__);
				d2 = Wardraft_Arsenal_OgBadgeSale.get_ServerNow(d1._dateData);
				if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_DateTime_TypeInfo);
				}
				SVar3 = System_DateTime.op_Subtraction(d1,d2);
				return (System_TimeSpan_o)SVar3._ticks;
			}
		}
		if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return (System_TimeSpan_o)(System_TimeSpan.Zero)._ticks;
	}

	public static OgBadgeSale.Phase get_State()
	{
		bool bVar1;
		Wardraft_Arsenal_OgBadgeSale_c *pWVar2;
		System_DateTime_o d1;
		System_DateTime_o d2;
		System_TimeSpan_o t1;
		double dVar3;
		System_Nullable_DateTime__o SVar4;
		System_Nullable_DateTime__o SStack_30;
		System_TimeSpan_o SStack_18;

		SStack_18._ticks = 0;
		pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		SVar4 = Wardraft_Arsenal_OgBadgeSale.get_End(pWVar2);
		if ((SVar4._0_8_ & 0xff) != 0) {
			pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				pWVar2 =  func_0x02600b6c(Wardraft_Arsenal_OgBadgeSale_TypeInfo,SVar4.value._dateData._dateData);
			}
			bVar1 = Wardraft_Arsenal_OgBadgeSale.get_HasServerTime(pWVar2);
			if (bVar1) {
				pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				SStack_30 = Wardraft_Arsenal_OgBadgeSale.get_End(pWVar2);
				d1 = System_Nullable<DateTime>.get_Value(&SStack_30,Method_System_Nullable<DateTime>_get_Value__);
				d2 = Wardraft_Arsenal_OgBadgeSale.get_ServerNow(d1._dateData);
				if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_DateTime_TypeInfo);
				}
				t1 = System_DateTime.op_Subtraction(d1,d2);
				SStack_18 = t1;
				if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_TimeSpan_TypeInfo);
				}
				bVar1 = System_TimeSpan.op_LessThanOrEqual(t1,(System_TimeSpan_o) (System_TimeSpan.Zero)._ticks);
				if (bVar1) {
					return 3;
				}
				if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar3 = System_TimeSpan.get_TotalHours(&SStack_18);
				if (dVar3 < 24.0) {
					return 2;
				}
				return 1;
			}
		}
		return 0;
	}

	public static string get_Label()
	{
		int iVar1;
		Wardraft_Arsenal_OgBadgeSale_c *pWVar2;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar3;
		System_String_o **ppSVar4;
		double dVar5;
		int iStack_3c;
		int iStack_38;
		int iStack_34;
		System_TimeSpan_o SStack_30;
		System_TimeSpan_o SStack_28;

		SStack_30._ticks = 0;
		SStack_28._ticks = 0;
		pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		iVar1 = Wardraft_Arsenal_OgBadgeSale.get_State(pWVar2);
		if (iVar1 == 3) {
			ppSVar4 = &"NO LONGER AVAILABLE";
		LAB_02c95ab8:
			pSVar3 = *ppSVar4;
		}
		else {
			if (iVar1 == 2) {
				pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				SStack_30 = Wardraft_Arsenal_OgBadgeSale.get_Left(pWVar2);
				if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_TimeSpan_TypeInfo);
				}
				dVar5 = System_TimeSpan.get_TotalHours(&SStack_30);
				iStack_34 = -0x80000000;
				if (dVar5 != INFINITY) {
					iStack_34 = (int)dVar5;
				}
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
				iStack_38 = System_TimeSpan.get_Minutes(&SStack_30);
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
				iStack_3c = System_TimeSpan.get_Seconds(&SStack_30);
				arg2 = func_0x02600b74(int_TypeInfo,&iStack_3c);
				ppSVar4 = &"LEAVING IN {0:D2}:{1:D2}:{2:D2}";
			}
			else {
				if (iVar1 != 1) {
					ppSVar4 = &"";
					goto LAB_02c95ab8;
				}
				pWVar2 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				SStack_28 = Wardraft_Arsenal_OgBadgeSale.get_Left(pWVar2);
				if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_TimeSpan_TypeInfo);
				}
				dVar5 = System_TimeSpan.get_TotalDays(&SStack_28);
				iStack_34 = -0x80000000;
				if (dVar5 != INFINITY) {
					iStack_34 = (int)dVar5;
				}
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
				iStack_38 = System_TimeSpan.get_Hours(&SStack_28);
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
				iStack_3c = System_TimeSpan.get_Minutes(&SStack_28);
				arg2 = func_0x02600b74(int_TypeInfo,&iStack_3c);
				ppSVar4 = &"LEAVING IN {0}d {1}h {2:D2}m";
			}
			pSVar3 = System_String.Format(*ppSVar4,arg0,arg1,arg2);
		}
		return pSVar3;
	}

	public static bool IsOgOffer(string skuOrItem)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;

		bVar3 = System_String.op_Equality(skuOrItem,"og_pack");
		if (bVar3) {
			return true;
		}
		if (skuOrItem == "og_badge") {
			return true;
		}
		if (skuOrItem != null) {
			if ("og_badge" == null) {
				return false;
			}
			if (skuOrItem._stringLength != "og_badge"._stringLength) {
				return false;
			}
			puVar1 = &skuOrItem._firstChar;
			puVar2 = &"og_badge"._firstChar;
			lVar8 = (long)skuOrItem._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar8,0);
				uVar5 = FUN_04b9ca60(lVar8,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar8,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	public static bool IsBuyable(string skuOrItem)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Arsenal_OgBadgeSale_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		bVar1 = Wardraft_Arsenal_OgBadgeSale.IsOgOffer(skuOrItem,method);
		if (bVar1) {
			method_00 = Wardraft_Arsenal_OgBadgeSale_TypeInfo;
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar2 = Wardraft_Arsenal_OgBadgeSale.get_State(method_00);
			bVar1 = iVar2 != 3;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Diagnostics_Stopwatch_o *this;
		System_Diagnostics_Stopwatch_o **ppSVar4;

		this = func_0x02600c80(System_Diagnostics_Stopwatch_TypeInfo);
		System_Diagnostics_Stopwatch.ctor(this);
		ppSVar4 = &Wardraft_Arsenal_OgBadgeSale.mono;
		*ppSVar4 = this;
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
}

