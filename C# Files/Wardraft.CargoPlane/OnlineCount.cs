// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public static class OnlineCount // TypeDefIndex: 353
{
	// Fields
	[CompilerGenerated]
	private static bool <Wanted>k__BackingField; // 0x0
	private static int wantedFrame; // 0x4
	public static int Target; // 0x8
	public static float TargetAt; // 0xC
	private static float shown; // 0x10
	private static int lastTick; // 0x14
	[CompilerGenerated]
	private static int <Shown>k__BackingField; // 0x18

	// Properties
	public static bool Wanted { get; set; }
	public static int Shown { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Wanted()
	{
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_OnlineCount._Wanted_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Wanted(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo,method);
		}
		Wardraft_CargoPlane_OnlineCount._Wanted_k__BackingField = value;
		return;
	}

	public static void Want()
	{
		int iVar1;
		Wardraft_CargoPlane_OnlineCount_c *pWVar2;

		iVar1 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo);
		}
		pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		Wardraft_CargoPlane_OnlineCount.wantedFrame = iVar1;
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		}
		pWVar2.static_fields._Wanted_k__BackingField = true;
		return;
	}

	[CompilerGenerated]
	public static int get_Shown()
	{
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_OnlineCount._Shown_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Shown(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo,method);
		}
		Wardraft_CargoPlane_OnlineCount._Shown_k__BackingField = value;
		return;
	}

	public static void Tick()
	{
		int iVar1;
		int iVar2;
		Wardraft_CargoPlane_OnlineCount_c *pWVar3;
		Wardraft_CargoPlane_OnlineCount_StaticFields *pWVar4;
		float fVar5;
		float fVar6;
		double dVar7;
		float fVar8;
		double dVar9;
		float fVar10;
		float fVar11;
		double dStack_48;

		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_CargoPlane_OnlineCount.lastTick;
		iVar1 = UnityEngine_Time.get_frameCount();
		if (iVar2 == iVar1) {
			return;
		}
		iVar2 = UnityEngine_Time.get_frameCount();
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo);
		}
		Wardraft_CargoPlane_OnlineCount.lastTick = iVar2;
		iVar2 = UnityEngine_Time.get_frameCount();
		pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		if (2 < iVar2 - Wardraft_CargoPlane_OnlineCount.wantedFrame) {
			if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo);
			}
			if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo);
			}
			pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			Wardraft_CargoPlane_OnlineCount._Wanted_k__BackingField = false;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar3);
			pWVar4 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
			iVar2 = pWVar4.Target;
			pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo);
				pWVar4 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
				pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			}
		}
		else {
			pWVar4 = pWVar3.static_fields;
			iVar2 = pWVar4.Target;
		}
		if (iVar2 < 0) {
			pWVar4.shown = -1.0;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar3);
				pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			}
			iVar2 = -1;
			goto LAB_026fb710;
		}
		if (pWVar4.shown < 0.0) {
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar3);
				pWVar4 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
				pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			}
			pWVar4.shown = (float)pWVar4.Target;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar3);
			pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		}
		fVar8 = pWVar3.static_fields.shown;
		fVar10 = (float)pWVar3.static_fields.Target;
		fVar11 = ABS(fVar10 - fVar8);
		fVar5 = fVar11 * 3.5;
		if (fVar5 <= 1.5) {
			fVar5 = 1.5;
		}
		fVar6 = UnityEngine_Time.get_unscaledDeltaTime();
		fVar6 = fVar6 * fVar5;
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
		if (fVar11 <= fVar6) {
			fVar6 = (float)pWVar4.Target;
		}
		else {
			if (fVar10 - fVar8 < 0.0) {
				fVar6 = -fVar6;
			}
			fVar6 = fVar6 + pWVar4.shown;
		}
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
		}
		pWVar4.shown = fVar6;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)fVar6;
		dVar7 = (double)func_0x05699b50(dVar9,&dStack_48);
		if (0.0 <= fVar6) {
			if (dVar7 == 0.5) {
				dVar7 = 1.0;
				goto LAB_026fb680;
			}
			dStack_48 = (double)(long)(dVar9 + 0.5);
		}
		else if (dVar7 == -0.5) {
			dVar7 = -1.0;
		LAB_026fb680:
			if (((long)dStack_48 & 1U) != 0) {
				dStack_48 = dStack_48 + dVar7;
			}
		}
		else {
			dStack_48 = (double)(long)(dVar9 + -0.5);
		}
		iVar2 = -0x80000000;
		if (dStack_48 != INFINITY) {
			iVar2 = (int)dStack_48;
		}
		pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_OnlineCount_TypeInfo);
			pWVar3 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		}
		LAB_026fb710:
		pWVar3.static_fields._Shown_k__BackingField = iVar2;
		return;
	}

	public static void Snap()
	{
		Wardraft_CargoPlane_OnlineCount_c *pWVar1;
		Wardraft_CargoPlane_OnlineCount_StaticFields *pWVar2;
		int iVar3;

		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
		iVar3 = pWVar2.Target;
		if (-1 < iVar3) {
			if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
				iVar3 = pWVar2.Target;
			}
			pWVar1 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			pWVar2.shown = (float)iVar3;
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
			}
			pWVar1.static_fields._Shown_k__BackingField = iVar3;
		}
		return;
	}

	public static string Line(int n)
	{
		System_String_o **ppSVar1;
		System_Globalization_CultureInfo_o *provider;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		int iStack_24;

		iStack_24 = n;
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Globalization_CultureInfo_TypeInfo,method);
		}
		provider = System_Globalization_CultureInfo.get_InvariantCulture();
		pSVar2 = System_Int32.ToString((int)&iStack_24,"N0",provider);
		ppSVar1 = &" DRAFTER ONLINE";
		if (iStack_24 != 1) {
			ppSVar1 = &" DRAFTERS ONLINE";
		}
		pSVar2 = System_String.Concat(pSVar2,*ppSVar1);
		return pSVar2;
	}

	public static void ResetForTests()
	{
		Wardraft_CargoPlane_OnlineCount_c *pWVar1;
		Wardraft_CargoPlane_OnlineCount_StaticFields *pWVar2;

		if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		pWVar2 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
		pWVar2.Target = -1;
		pWVar2.shown = -1.0;
		if ((pWVar1._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar1 = Wardraft_CargoPlane_OnlineCount_TypeInfo;
		}
		pWVar1.static_fields._Shown_k__BackingField = -1;
		return;
	}

	private static void .cctor()
	{
		Wardraft_CargoPlane_OnlineCount_StaticFields *pWVar1;

		pWVar1 = Wardraft_CargoPlane_OnlineCount_TypeInfo.static_fields;
		pWVar1.wantedFrame = -10;
		pWVar1.Target = -1;
		pWVar1.TargetAt = -100.0;
		pWVar1.shown = -1.0;
		pWVar1.lastTick = -1;
		pWVar1._Shown_k__BackingField = -1;
		return;
	}
}

