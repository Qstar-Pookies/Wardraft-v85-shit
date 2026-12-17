// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class MenuSelfTest.<>c__DisplayClass16_0 // TypeDefIndex: 1277
{
	// Fields
	public bool ok; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Probe>b__0(bool v)
	{
		this.ok = v;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MenuSelfTest.<Probe>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1278
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MenuSelfTest <>4__this; // 0x20
	private MenuSelfTest.<>c__DisplayClass16_0 <>8__1; // 0x28
	public string label; // 0x30
	private StringBuilder <sb>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		Wardraft_Dev_MenuSelfTest_o *__this_00;
		System_String_o *str0;
		bool bVar1;
		Wardraft_Dev_MenuSelfTest___c__DisplayClass16_0_o *pWVar2;
		System_Text_StringBuilder_o *pSVar3;
		System_Action_bool__o *__this_01;
		System_Collections_IEnumerator_o *pSVar4;
		System_String_o *str2;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar6;
		Wardraft_Dev_MenuSelfTest___c__DisplayClass16_0_o **ppWVar7;

		if (this.__1__state == 1) {
			__this_00 = this.__4__this;
			this.__1__state = -1;
			pSVar5 = ": ";
			if (this.__8__1 != null) {
				bVar1 = this.__8__1.ok;
				str0 = this.label;
				pSVar3 = this._sb_5__2;
				if (pSVar3 == null) {
					str2 = 0x0;
				}
				else {
					str2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				}
				pMVar6 = 0x0;
				pSVar5 = System_String.Concat(str0,pSVar5,str2);
				if (__this_00 != null) {
					Wardraft_Dev_MenuSelfTest.Check(__this_00,bVar1 != false,pSVar5,pMVar6);
					return false;
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar2 =  func_0x02600c80(Wardraft_Dev_MenuSelfTest_<>c__DisplayClass16_0_TypeInfo,method);
			System_Object.ctor(pWVar2);
			ppWVar7 = &this.__8__1;
			*ppWVar7 = pWVar2;
			func_0x026009b8(ppWVar7,pWVar2);
			pSVar3 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar3);
			this._sb_5__2 = pSVar3;
			func_0x026009b8(&this._sb_5__2,pSVar3);
			pWVar2 = *ppWVar7;
			if (pWVar2 != null) {
				pWVar2.ok = false;
				pSVar3 = this._sb_5__2;
				__this_01 = func_0x02600c80(System_Action<bool>_TypeInfo);
				pMVar6 = Method_Wardraft_Dev_MenuSelfTest_<>c__DisplayClass16_0_<Probe>b__0__;
				System_Action<bool>.ctor(__this_01,pWVar2, (longlong)Method_Wardraft_Dev_MenuSelfTest_<>c__DisplayClass16_0_<Probe>b__0__, 0x0);
				pSVar4 = Wardraft_Dev_MenuProbe.Run(pSVar3,__this_01,pMVar6);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				this.__1__state = 1;
				return true;
			}
		}
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuSelfTest_<Probe>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MenuSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1279
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MenuSelfTest <>4__this; // 0x20
	private float <until>5__2; // 0x28
	private CombatNetwork <c>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		System_String_o *str1;
		System_String_o **ppSVar1;
		char cVar2;
		UnityEngine_Vector3_o local;
		UnityEngine_Color_o color;
		bool bVar3;
		bool bVar4;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *parent;
		System_Collections_IEnumerator_o *pSVar5;
		System_Collections_Generic_List_object__o *pSVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		System_String_o *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar9;
		int iVar10;
		Wardraft_Dev_MenuSelfTest_o *__this_00;
		Wardraft_Combat_CombatNetwork_o **ppWVar11;
		System_Text_StringBuilder_o *pSVar12;
		float fVar13;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_MenuSelfTest._Running_k__BackingField = true;
			if (__this_00 == null) goto code_r0x02a6da54;
			__this_00.fails = 0;
			pSVar12 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar12,"=== Menu self-test (cosmetics_1121) ===\n");
			__this_00.r = pSVar12;
			func_0x026009b8(&__this_00.r,pSVar12);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,"menutest_inactive");
			if (obj == null) goto code_r0x02a6da54;
			UnityEngine_GameObject.SetActive(obj,false);
			pSVar8 = "";
			parent = UnityEngine_GameObject.get_transform(obj);
			local = UnityEngine_Vector3.zeroVector;
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar9 = 0x1;
			color.b = 1.0;
			color.a = 1.0;
			color.r = 1.0;
			color.g = 1.0;
			Wardraft_Match_MatchUi.Text(parent,"t",local,(UnityEngine_Vector2_o)0x3ca3d70a3dcccccd,1.0,0.5, color,0x202,true,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(obj);
			bVar4 = System_String.op_Equality(pSVar8,"");
			bVar3 = System_String.op_Equality(pSVar8,"");
			str1 = "no exception";
			if (!bVar3) {
				str1 = pSVar8;
			}
			in_x2 = System_String.Concat("A0 UI text built under an inactive parent: ",str1);
			Wardraft_Dev_MenuSelfTest.Check(__this_00,bVar4,in_x2,pMVar9);
			fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar13 + 20.0;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x02a6d6e8;
		case 3:
			this.__1__state = -1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			ppWVar11 = &this._c_5__3;
			*ppWVar11 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar11);
			if (*ppWVar11 != null) {
				Wardraft_Combat_CombatNetwork.DebugDamageLocal(*ppWVar11,500);
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,1.5);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				iVar10 = 4;
				goto code_r0x02a6d694;
			}
			if (__this_00 == null) goto code_r0x02a6da54;
			Wardraft_Dev_MenuSelfTest.Check(__this_00,false,"no CombatNetwork",in_x3);
			goto code_r0x02a6d6d8;
		case 4:
			this.__1__state = -1;
			if ((this._c_5__3 == null) || (__this_00 == null)) goto code_r0x02a6da54;
			pSVar8 = "C local player dead (death screen up)";
			Wardraft_Dev_MenuSelfTest.Check(__this_00,this._c_5__3._LocalDead_k__BackingField,"C local player dead (death screen up)",in_x3);
			pSVar5 = Wardraft_Dev_MenuSelfTest.Probe(__this_00,"C match menu while DEAD",pSVar8);
			this.__2__current = pSVar5;
			func_0x026009b8(&this.__2__current,pSVar5);
			iVar10 = 5;
			goto code_r0x02a6d694;
		case 5:
			this.__1__state = -1;
			fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar13 + 25.0;
			goto code_r0x02a6d498;
		case 6:
			this.__1__state = -1;
		code_r0x02a6d498:
			if (this._c_5__3 == null) goto code_r0x02a6da54;
			if ((this._c_5__3._LocalDead_k__BackingField == false) || (fVar13 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__2 <= fVar13)) {
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,1.0);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				iVar10 = 7;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar10 = 6;
			}
			goto code_r0x02a6d694;
		case 7:
			this.__1__state = -1;
			if ((this._c_5__3 == null) || (__this_00 == null)) goto code_r0x02a6da54;
			pSVar8 = "D respawned";
			Wardraft_Dev_MenuSelfTest.Check(__this_00,this._c_5__3._LocalDead_k__BackingField == false,"D respawned", in_x3);
			pSVar5 = Wardraft_Dev_MenuSelfTest.Probe(__this_00,"D match menu after the RESPAWN",pSVar8);
			this.__2__current = pSVar5;
			func_0x026009b8(&this.__2__current,pSVar5);
			iVar10 = 8;
			goto code_r0x02a6d694;
		case 8:
			this.__1__state = -1;
		code_r0x02a6d6d8:
			this._c_5__3 = 0x0;
			func_0x026009b8(&this._c_5__3,0);
			method = extraout_x1_04;
		code_r0x02a6d6e8:
			if (__this_00 != null) {
				iVar10 = __this_00.fails;
				if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo,method);
					method = extraout_x1_05;
				}
				if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo,method);
				}
				Wardraft_Dev_MenuSelfTest._Failures_k__BackingField = iVar10;
				pSVar12 = __this_00.r;
				pSVar8 = "ALL PASS";
				if (__this_00.fails != 0) {
					pSVar8 = System_Int32.ToString((int)&__this_00.fails);
					pSVar8 = System_String.Concat(pSVar8," FAIL");
				}
				if (pSVar12 != null) {
					System_Text_StringBuilder.AppendLine(pSVar12,pSVar8);
					pSVar12 = __this_00.r;
					if (pSVar12 != null) {
						pSVar8 =  (*(pSVar12.klass.vtable)._3_ToString.methodPtr) (pSVar12,(pSVar12.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_MenuSelfTest._LastReport_k__BackingField = pSVar8;
						func_0x026009b8(Wardraft_Dev_MenuSelfTest_TypeInfo.static_fields,pSVar8);
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = UnityEngine_Application.get_dataPath();
						if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = System_IO_Path.Combine(pSVar8,"../Logs/menu_selftest.txt");
						if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_IO_File.WriteAllText(pSVar8,Wardraft_Dev_MenuSelfTest. _LastReport_k__BackingField);
						if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar8 = Wardraft_Dev_MenuSelfTest._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar8);
						if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo);
						}
						Wardraft_Dev_MenuSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
			goto code_r0x02a6da54;
		}
		fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
		if (fVar13 < this._until_5__2) {
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 =  Wardraft_Match_Leaderboard.All;
			if (pSVar6 == null) goto code_r0x02a6da54;
			bVar4 = 0 < pSVar6._size;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,pSVar6,  Method_System_Collections_Generic_List<Leaderboard>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_MoveNext__), bVar3) {
				bVar4 = (bool)(bVar4 & *(char *)((long)&SStack_80._current[0x1c].klass + 1) != '\0');
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_Dispose__);
			if (!bVar4) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 =  Wardraft_Match_Leaderboard.All;
		if (pSVar6 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,pSVar6,  Method_System_Collections_Generic_List<Leaderboard>_GetEnumerator__);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_MoveNext__), bVar4) {
				cVar2 = *(char *)((long)&SStack_80._current[0x1c].klass + 1);
				ppSVar1 = &"match";
				if (*(char *)&SStack_80._current[0x15].klass != '\0') {
					ppSVar1 = &"plane";
				}
				pMVar9 = 0x0;
				in_x2 = System_String.Concat("A1 board built (",*ppSVar1,")");
				Wardraft_Dev_MenuSelfTest.Check(__this_00,cVar2 != '\0',in_x2,pMVar9);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Leaderboard>_Dispose__);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (__this_00 != null) {
				if (bVar4) {
					pSVar5 = Wardraft_Dev_MenuSelfTest.Probe(__this_00,"B plane / lobby menu",in_x2);
					this.__2__current = pSVar5;
					func_0x026009b8(&this.__2__current,pSVar5);
					iVar10 = 2;
				}
				else {
					pSVar5 = Wardraft_Dev_MenuSelfTest.Probe(__this_00,"B match menu, alive",in_x2);
					this.__2__current = pSVar5;
					func_0x026009b8(&this.__2__current,pSVar5);
					iVar10 = 3;
				}
		code_r0x02a6d694:
				this.__1__state = iVar10;
				return true;
			}
		}
		code_r0x02a6da54:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MenuSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class MenuSelfTest : MonoBehaviour // TypeDefIndex: 1280
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MenuSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MenuSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MenuSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MenuSelfTest_TypeInfo.static_fields;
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
	public static bool get_Running()
	{
		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MenuSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MenuSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MenuSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MenuSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_MenuSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MenuSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MenuSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_MenuSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MenuSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MenuSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_MenuSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(MenuSelfTest.<Probe>d__16))]
	private IEnumerator Probe(string label)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MenuSelfTest_<Probe>d__16_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[2].klass = label;
		func_0x026009b8(__this_00 + 2,label);
		return __this_00;
	}

	[IteratorStateMachine(typeof(MenuSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MenuSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MenuSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_MenuSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_MenuSelfTest_TypeInfo.static_fields;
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

