// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HitSound1130SelfTest.<>c // TypeDefIndex: 1083
{
	// Fields
	public static readonly HitSound1130SelfTest.<>c <>9; // 0x0
	public static Action <>9__20_0; // 0x8
	public static Action <>9__20_1; // 0x10
	public static Action <>9__20_3; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HitSound1130SelfTest___c_o *this;
		Wardraft_Dev_HitSound1130SelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HitSound1130SelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__20_0()
	{
		bool bVar1;
		int iVar2;
		System_String_o **ppSVar3;
		Wardraft_CargoPlane_Destinations_c *pWVar4;
		System_Collections_IEnumerator_o *pSVar5;
		ulong uVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		undefined8 uVar8;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		ppSVar3 = &Wardraft_CargoPlane_Destinations.MatchSession;
		*ppSVar3 = 0x0;
		func_0x026009b8(ppSVar3,0);
		Wardraft_CargoPlane_Destinations.MatchPrivate = false;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar8 = 0;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar8 = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if (__this_00.travelling == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar4 = func_0x02600b6c();
					}
					iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar4);
					if (iVar2 == 4) {
						return;
					}
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar4 = func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar4);
					if ((bVar1) && ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0)) {
						func_0x02600b6c();
					}
				}
				pSVar5 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,4,method_00);
				if (pSVar5 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar7,uVar8,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar6 = (*pcRam0000000005e1aed0)(__this_00);
					if ((uVar6 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(__this_00,pSVar5);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar7,uVar8,0);
				}
				uVar8 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar7,uVar8);
			}
		}
		return;
	}

	internal void <Test>b__20_1()
	{
		bool bVar1;
		int iVar2;
		System_String_o **ppSVar3;
		Wardraft_CargoPlane_Destinations_c *pWVar4;
		System_Collections_IEnumerator_o *pSVar5;
		ulong uVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		undefined8 uVar8;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		ppSVar3 = &Wardraft_CargoPlane_Destinations.MatchSession;
		*ppSVar3 = 0x0;
		func_0x026009b8(ppSVar3,0);
		Wardraft_CargoPlane_Destinations.MatchPrivate = false;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar8 = 0;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar8 = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if (__this_00.travelling == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar4 = func_0x02600b6c();
					}
					iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar4);
					if (iVar2 == 4) {
						return;
					}
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar4 = func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar4);
					if ((bVar1) && ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0)) {
						func_0x02600b6c();
					}
				}
				pSVar5 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,4,method_00);
				if (pSVar5 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar7,uVar8,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar6 = (*pcRam0000000005e1aed0)(__this_00);
					if ((uVar6 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(__this_00,pSVar5);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar7,uVar8,0);
				}
				uVar8 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar7,uVar8);
			}
		}
		return;
	}

	internal void <Test>b__20_3()
	{
		bool bVar1;
		int iVar2;
		System_String_o **ppSVar3;
		Wardraft_CargoPlane_Destinations_c *pWVar4;
		System_Collections_IEnumerator_o *pSVar5;
		ulong uVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		undefined8 uVar8;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		ppSVar3 = &Wardraft_CargoPlane_Destinations.MatchSession;
		*ppSVar3 = 0x0;
		func_0x026009b8(ppSVar3,0);
		Wardraft_CargoPlane_Destinations.MatchPrivate = false;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar8 = 0;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar8 = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if (__this_00.travelling == false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar4 = func_0x02600b6c();
					}
					iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar4);
					if (iVar2 == 4) {
						return;
					}
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Destinations.Switcher != null) {
					pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						pWVar4 = func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar4);
					if ((bVar1) && ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0)) {
						func_0x02600b6c();
					}
				}
				pSVar5 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,4,method_00);
				if (pSVar5 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar7,uVar8,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar6 = (*pcRam0000000005e1aed0)(__this_00);
					if ((uVar6 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(__this_00,pSVar5);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar7,uVar8,0);
				}
				uVar8 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar7,uVar8);
			}
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSound1130SelfTest.<>c__DisplayClass20_0 // TypeDefIndex: 1084
{
	// Fields
	public string code; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__2()
	{
		bool bVar1;
		System_String_o **ppSVar2;
		Wardraft_CargoPlane_Destinations_c *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		ulong uVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		undefined8 uVar7;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_String_o *pSVar8;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		Wardraft_Maps_MapDefinition_o *pWVar9;

		pSVar8 = this.code;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		ppSVar2 = &Wardraft_CargoPlane_Destinations.JoinCode;
		*ppSVar2 = pSVar8;
		func_0x026009b8(ppSVar2,pSVar8);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = 0;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar7 = extraout_x1_01;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar1) {
			return;
		}
		if (__this_00 == null) {
		LAB_02cc02d4:
			ThrowNullReferenceException();
		}
		if (__this_00.travelling != false) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.get_Current(pWVar3);
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar3 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar3);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Maps_MapState._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
				if (bVar1) {
					pWVar9 = Wardraft_Maps_MapState._Current_k__BackingField;
					if (pWVar9 == null) goto LAB_02cc02d4;
					if ((pWVar9.noDamage != false) && (__this_00.waitingForPlace == false)) {
						pSVar4 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_00,3,false,in_x3);
						goto LAB_02cc02a4;
					}
				}
			}
		}
		pSVar4 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,3,method_00);
		LAB_02cc02a4:
		if (pSVar4 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar6,uVar7,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar5 = (*pcRam0000000005e1aed0)(__this_00);
			if ((uVar5 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(__this_00,pSVar4);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar6,uVar7,0);
		}
		uVar7 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar6,uVar7);
	}
}

// Namespace: 
[CompilerGenerated]
private struct HitSound1130SelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 1085
{
	// Fields
	public Transform parent; // 0x0
	public GameObject go; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class HitSound1130SelfTest.<OneHit>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1086
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StringBuilder res; // 0x20
	private Vector3 <head>5__2; // 0x28
	private Transform <root>5__3; // 0x38
	private PlayerCombatState <victim>5__4; // 0x40
	private int <before>5__5; // 0x48
	private int <landedBefore>5__6; // 0x4C
	private bool <blocked>5__7; // 0x50
	private int <landed>5__8; // 0x54
	private float <t0>5__9; // 0x58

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
		Wardraft_Combat_CombatNetwork_c *pWVar1;
		bool bVar2;
		byte bVar3;
		Wardraft_Combat_PlayerHitboxes_o *pWVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Collider_o *__this_00;
		Wardraft_Dev_HitSoundProbe_c *method_00;
		Wardraft_Dev_HitSoundProbe_Tick_o *__this_01;
		Il2CppObject *pIVar6;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar7;
		System_String_o *str1;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_GameObject_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		int iVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar11;
		System_Func_bool__o *pSVar12;
		Wardraft_Combat_CombatNetwork_o *core;
		Wardraft_Combat_PlayerCombatState_o *pWVar13;
		GorillaLocomotion_Player_o *x;
		System_Text_StringBuilder_o *pSVar14;
		UnityEngine_Transform_o **ppUVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined8 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		float fVar24;
		undefined4 uVar25;
		float fVar26;
		float fVar27;
		undefined8 uVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o at;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o end;
		undefined1 auStack_a0 [4];
		undefined1 auStack_9c [4];
		UnityEngine_Bounds_o UStack_98;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			core = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (core != null) {
				x = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (((x != null) && (x.headCollider != null)) && (pUVar5 = UnityEngine_Component.get_transform(x.headCollider), pUVar5 != null)) {
						UVar31 = UnityEngine_Transform.get_position(pUVar5);
						(this._head_5__2).x = UVar31.x;
						(this._head_5__2).y = UVar31.y;
						(this._head_5__2).z = UVar31.z;
						if ((x.headCollider != null) && (pUVar5 = UnityEngine_Component.get_transform(x.headCollider), pUVar5 != null)) {
							UVar31 = UnityEngine_Transform.get_forward(pUVar5);
							fVar26 = UVar31.z;
							fVar30 = UVar31.y;
							fVar18 = UVar31.x;
							pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar17 = (pUVar10.upVector).x;
							fVar29 = (pUVar10.upVector).y;
							fVar27 = (pUVar10.upVector).z;
							fVar16 = fVar27 * fVar27 + fVar17 * fVar17 + fVar29 * fVar29;
							if (UnityEngine_Mathf.Epsilon <= fVar16) {
								fVar19 = fVar26 * fVar27 + fVar18 * fVar17 + fVar30 * fVar29;
								fVar18 = fVar18 - (fVar17 * fVar19) / fVar16;
								fVar30 = fVar30 - (fVar29 * fVar19) / fVar16;
								fVar26 = fVar26 - (fVar27 * fVar19) / fVar16;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar27 = SQRT(fVar26 * fVar26 + fVar18 * fVar18 + fVar30 * fVar30);
							if (fVar27 <= 1e-05) {
								pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar18 = (pUVar10.zeroVector).x;
								fVar30 = (pUVar10.zeroVector).y;
								fVar26 = (pUVar10.zeroVector).z;
							}
							else {
								fVar18 = fVar18 / fVar27;
								fVar30 = fVar30 / fVar27;
								fVar26 = fVar26 / fVar27;
							}
							if (fVar18 * fVar18 + fVar30 * fVar30 + fVar26 * fVar26 < 0.01) {
								pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar18 = (pUVar10.forwardVector).x;
								fVar30 = (pUVar10.forwardVector).y;
								fVar26 = (pUVar10.forwardVector).z;
							}
							fVar27 = (this._head_5__2).x;
							fVar29 = (this._head_5__2).y;
							fVar17 = (this._head_5__2).z;
							iVar9 = 0;
							do {
								rotation = UnityEngine_Quaternion.AngleAxis((float)iVar9 * 30.0, UnityEngine_Vector3.upVector);
								point.y = fVar30;
								point.x = fVar18;
								point.z = fVar26;
								UVar32 = UnityEngine_Quaternion.op_Multiply(rotation,point);
								fVar16 = (this._head_5__2).x;
								fVar19 = (this._head_5__2).y;
								fVar24 = (this._head_5__2).z;
								UVar31 = this._head_5__2;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar16 = fVar16 + UVar32.x * 2.2;
								fVar19 = fVar19 + UVar32.y * 2.2;
								fVar24 = UVar32.z * 2.2 + fVar24;
								end.y = fVar19;
								end.x = fVar16;
								end.z = fVar24;
								bVar2 = UnityEngine_Physics.Linecast(UVar31,end,1,1);
								if (!bVar2) {
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									position.y = fVar19;
									position.x = fVar16;
									position.z = fVar24;
									bVar2 = UnityEngine_Physics.CheckSphere(position,0.35,1,1);
									if (!bVar2) break;
								}
								iVar9 = iVar9 + 1;
								fVar16 = fVar27 + fVar18 * 2.2;
								fVar19 = fVar30 * 2.2 + fVar29;
								fVar24 = fVar26 * 2.2 + fVar17;
							} while (iVar9 != 0xc);
							__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(__this_02,"__HitSound1130_dummy");
							if (__this_02 != null) {
								pUVar5 = UnityEngine_GameObject.get_transform(__this_02);
								ppUVar15 = &this._root_5__3;
								*ppUVar15 = pUVar5;
								func_0x026009b8(ppUVar15,pUVar5);
								pUVar5 = *ppUVar15;
								pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar18 = (pUVar10.upVector).x;
								fVar30 = (pUVar10.upVector).y;
								fVar26 = (pUVar10.upVector).z;
								if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								at.y = fVar19 - fVar30 * 0.45;
								at.x = fVar16 - fVar18 * 0.45;
								at.z = fVar24 - fVar26 * 0.45;
								pWVar13 = Wardraft_Dev_HitSound1130SelfTest.MakeDummy(core,0x1e15,at,pUVar5,in_x3);
								this._victim_5__4 = pWVar13;
								func_0x026009b8();
								pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar6,0.3);
								this.__2__current = pIVar6;
								func_0x026009b8(&this.__2__current,pIVar6);
								this.__1__state = 1;
								return true;
							}
						}
					}
					goto code_r0x029d4798;
				}
			}
			if (this.res != null) {
				System_Text_StringBuilder.Append(this.res,"no combat core / rig");
				return false;
			}
			goto code_r0x029d4798;
		case 1:
			this.__1__state = -1;
			pWVar13 = this._victim_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar13,null);
			if (bVar2) {
				if (this.res != null) {
					System_Text_StringBuilder.Append(this.res,"no dummy (Player.prefab)");
					if (this._root_5__3 != null) {
						pUVar8 =  UnityEngine_Component.get_gameObject(this._root_5__3);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar8);
						return false;
					}
				}
				goto code_r0x029d4798;
			}
			if ((this._victim_5__4 == null) || (pWVar4 = this._victim_5__4.hitboxes, pWVar4 == null)) goto code_r0x029d4798;
			Wardraft_Combat_PlayerHitboxes.Sync(pWVar4);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			if (((this._victim_5__4 == null) || (pWVar4 = this._victim_5__4.hitboxes, pWVar4 == null)) || (pUVar5 = UnityEngine_Component.get_transform(pWVar4), pUVar5 == null)) goto code_r0x029d4798;
			pUVar5 = UnityEngine_Transform.Find(pUVar5,"Hitboxes/HB_3");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar2) {
				if ((pUVar5 == null) || (__this_00 =  UnityEngine_Component.GetComponent<object>(pUVar5,  Method_UnityEngine_Component_GetComponent<Collider>__), __this_00 == null)) goto code_r0x029d4798;
				UnityEngine_Collider.get_bounds(&UStack_98,__this_00);
				uVar28 = CONCAT71(UStack_98.m_Center._1_7_,UStack_98.m_Center.x._0_1_);
				fVar18 = UStack_98.m_Center.z;
			}
			else {
				if ((this._victim_5__4 == null) || (pUVar5 = UnityEngine_Component.get_transform(this._victim_5__4), pUVar5 == null)) goto code_r0x029d4798;
				UVar31 = UnityEngine_Transform.get_position(pUVar5);
				pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar21 = (pUVar10.upVector).x;
				uVar22 = (pUVar10.upVector).y;
				uVar28 = CONCAT44(UVar31.y + (float)uVar22 * 0.2,UVar31.x + (float)uVar21 * 0.2);
				fVar18 = UVar31.z + (pUVar10.upVector).z * 0.2;
			}
			uVar23 = (this._head_5__2).x;
			uVar25 = (this._head_5__2).y;
			fVar30 = (this._head_5__2).z;
			fVar26 = (float)uVar28 - (float)uVar23;
			fVar29 = (float)((ulong)uVar28 >> 0x20);
			fVar27 = fVar29 - (float)uVar25;
			fVar30 = fVar18 - fVar30;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar17 = SQRT(fVar30 * fVar30 + fVar26 * fVar26 + fVar27 * fVar27);
			if (fVar17 <= 1e-05) {
				pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar20._0_4_ = (pUVar10.zeroVector).x;
				uVar20._4_4_ = (pUVar10.zeroVector).y;
				fVar30 = (pUVar10.zeroVector).z;
			}
			else {
				uVar20 = CONCAT44(fVar27 / fVar17,fVar26 / fVar17);
				fVar30 = fVar30 / fVar17;
			}
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._before_5__5 = Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_Combat_CombatNetwork_TypeInfo;
			pWVar11 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			this._landedBefore_5__6 = pWVar11._LastLandedFrame_k__BackingField;
			pSVar12 = pWVar11.LocalDamageBlocked;
			if (pSVar12 == null) {
				bVar3 = 0;
			}
			else {
				if ((pWVar1._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar12 = Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
					if (pSVar12 == null) goto code_r0x029d4798;
				}
				bVar3 = (*(code *)pSVar12.invoke_impl)(pSVar12.method_code,pSVar12.method);
			}
			this._blocked_5__7 = (bool)(bVar3 & 1);
			UVar31.x = (float)uVar28 - (float)uVar20;
			UVar31.y = fVar29 - (float)((ulong)uVar20 >> 0x20);
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar31.z = fVar18 - fVar30;
			UVar32.z = fVar30;
			UVar32.x = (float)(int)uVar20;
			UVar32.y = (float)(int)((ulong)uVar20 >> 0x20);
			Wardraft_Weapons_Gun.FireTestBullet(0x0,UVar31,UVar32,0);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._landed_5__8 = Wardraft_Combat_CombatNetwork._LastLandedFrame_k__BackingField;
			fVar18 = UnityEngine_Time.get_realtimeSinceStartup();
			this._t0_5__9 = fVar18;
			break;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			this.__1__state = -1;
			return false;
		default:
			return false;
		}
		fVar18 = UnityEngine_Time.get_realtimeSinceStartup();
		if (0.35 <= fVar18 - this._t0_5__9) {
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._before_5__5 < Wardraft_Dev_HitSoundProbe._TickCount_k__BackingField) {
				method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
				if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				__this_01 = Wardraft_Dev_HitSoundProbe.get_LastTick(method_00);
			}
			else {
				__this_01 = 0x0;
			}
			pSVar14 = this.res;
			UStack_98.m_Center.x._0_1_ = this._landed_5__8 != this._landedBefore_5__6;
			pIVar6 = func_0x02600b74(bool_TypeInfo,&UStack_98);
			auStack_9c[0] = this._blocked_5__7;
			arg1 = func_0x02600b74(bool_TypeInfo,auStack_9c);
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_PlayerReady_TypeInfo);
			}
			auStack_a0[0] = Wardraft_Loading_PlayerReady.get_Frozen();
			arg2 = func_0x02600b74(bool_TypeInfo,auStack_a0);
			pSVar7 = System_String.Format("landed={0} damageBlocked={1} frozen={2} ",pIVar6,arg1,arg2);
			if (pSVar14 != null) {
				System_Text_StringBuilder.Append(pSVar14,pSVar7);
				pSVar14 = this.res;
				pSVar7 = "started=False (no hit tick played)";
				if (__this_01 != null) {
					UStack_98.m_Center.x._0_1_ = __this_01.frame == this._landed_5__8;
					pIVar6 = func_0x02600b74(bool_TypeInfo,&UStack_98);
					pSVar7 = System_String.Format("started={0} ",pIVar6);
					str1 = Wardraft_Dev_HitSoundProbe_Tick.Line(__this_01,method_01);
					pSVar7 = System_String.Concat(pSVar7,str1);
				}
				if (pSVar14 != null) {
					System_Text_StringBuilder.Append(pSVar14,pSVar7);
					if (this._root_5__3 != null) {
						pUVar8 =  UnityEngine_Component.get_gameObject(this._root_5__3);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(pUVar8);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar9 = 3;
						goto code_r0x029d4468;
					}
				}
			}
		code_r0x029d4798:
			ThrowNullReferenceException();
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar9 = 2;
		code_r0x029d4468:
		this.__1__state = iVar9;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSound1130SelfTest_<OneHit>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class HitSound1130SelfTest.<Stop>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1087
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HitSound1130SelfTest <>4__this; // 0x20
	public string tag; // 0x28
	public bool hits; // 0x30
	private StringBuilder <slap>5__2; // 0x38
	private int <i>5__3; // 0x40
	private StringBuilder <res>5__4; // 0x48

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
		System_String_o **ppSVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		Wardraft_Dev_HitSoundProbe_c *method_00;
		MethodInfo *pMVar9;
		System_String_o *pSVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		MethodInfo *pMVar13;
		Il2CppObject *pIVar14;
		System_Object_array *pSVar15;
		long lVar16;
		System_Text_StringBuilder_o *pSVar17;
		Wardraft_Dev_HitSound1130SelfTest_o *__this_00;
		System_Collections_IEnumerator_o *pSVar18;
		undefined8 uVar19;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		System_String_o *in_x2;
		int iVar20;
		System_String_array *pSVar21;
		Wardraft_Dev_HitSound1130SelfTest_o *__this_01;
		System_Collections_Generic_List_string__o *pSVar22;
		System_Text_StringBuilder_o **ppSVar23;
		System_String_o *pSVar24;
		ulong uVar25;
		Wardraft_Dev_HitSoundProbe_TapState_o WVar26;
		undefined1 auStack_7c [4];
		byte abStack_78 [4];
		byte abStack_74 [4];
		byte abStack_70 [4];
		int iStack_6c;
		System_String_o *pSStack_68;

		pSStack_68 = 0x0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar17 = __this_01.r;
				pSVar24 = this.tag;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
				}
				iStack_6c = Wardraft_CargoPlane_Destinations.get_Current();
				pIVar14 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_6c);
				pIVar11 = pIVar14;
				if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					pIVar11 = func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo);
				}
				pSVar10 = Wardraft_Dev_HitSound1130SelfTest.MapName(pIVar11);
				pSVar24 = System_String.Format("-- {0}: dest={1} map={2}",pSVar24,pIVar14, pSVar10);
				if (pSVar17 != null) {
					pMVar13 = 0x0;
					System_Text_StringBuilder.AppendLine(pSVar17,pSVar24);
					method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
					if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					WVar26 = Wardraft_Dev_HitSoundProbe.Taps(method_00);
					pSVar21 = func_0x02600adc(string___TypeInfo,6);
					if (pSVar21 != null) {
						if ((int)pSVar21.Length != 0) {
							pSVar21[0] = "state: ";
							func_0x026009b8(pSVar21.m_Items);
							if (1 < (uint)pSVar21.Length) {
								pSVar21[1] = WVar26.line;
								func_0x026009b8(pSVar21.m_Items + 1,WVar26.line);
								if (2 < (uint)pSVar21.Length) {
									pSVar21[2] = " | ";
									pMVar9 = func_0x026009b8(pSVar21.m_Items + 2);
									pSVar24 = Wardraft_Dev_HitSoundProbe.MixerLine(pMVar9);
									if (3 < (uint)pSVar21.Length) {
										pSVar21[3] = pSVar24;
										func_0x026009b8(pSVar21.m_Items + 3,pSVar24);
										if (4 < (uint)pSVar21.Length) {
											pSVar21[4] = " | ";
											pMVar9 = func_0x026009b8(pSVar21.m_Items + 4);
											pSVar24 = Wardraft_Dev_HitSoundProbe.VoicesLine(pMVar9);
											if (5 < (uint)pSVar21.Length) {
												pSVar21[5] = pSVar24;
												func_0x026009b8();
												pSVar24 = System_String.Concat(pSVar21);
												Wardraft_Dev_HitSound1130SelfTest.Note(__this_01,pSVar24,pMVar13);
												pSVar15 = func_0x02600adc(object___TypeInfo,5);
												if (pSVar15 == null) goto code_r0x029d5b8c;
												pSVar24 = this.tag;
												if ((pSVar24 != null) && (lVar16 = func_0x02600b70(pSVar24,(((pSVar15.obj).klass)._1). element_class), lVar16 == 0)) goto code_r0x029d5b90;
												if ((int)pSVar15.Length != 0) {
													pSVar15[0] = pSVar24;
													uVar25 = WVar26._0_8_ & 0x100;
													func_0x026009b8(pSVar15.m_Items,pSVar24);
													iStack_6c = CONCAT31(iStack_6c._1_3_,(char)(uVar25 >> 8));
													pIVar11 = func_0x02600b74(bool_TypeInfo,&iStack_6c);
													if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1). element_class), lVar16 == 0)) goto code_r0x029d5b90;
													if (1 < (uint)pSVar15.Length) {
														pSVar15[1] = pIVar11;
														func_0x026009b8(pSVar15.m_Items + 1,pIVar11);
														abStack_70[0] = WVar26.spectator & 1;
														pIVar11 = func_0x02600b74(bool_TypeInfo,abStack_70);
														if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1). element_class), lVar16 == 0)) goto code_r0x029d5b90;
														if (2 < (uint)pSVar15.Length) {
															pSVar15[2] = pIVar11;
															func_0x026009b8(pSVar15.m_Items + 2,pIVar11);
															abStack_74[0] = WVar26.shown & 1;
															pIVar11 = func_0x02600b74(bool_TypeInfo,abStack_74);
															if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1). element_class), lVar16 == 0)) goto code_r0x029d5b90;
															if (3 < (uint)pSVar15.Length) {
																pSVar15[3] = pIVar11;
																func_0x026009b8(pSVar15.m_Items + 3,pIVar11);
																abStack_78[0] = WVar26.dead & 1;
																pIVar11 = func_0x02600b74(bool_TypeInfo,abStack_78);
																if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1). element_class), lVar16 == 0)) goto code_r0x029d5b90;
																if (4 < (uint)pSVar15.Length) {
																	pSVar15[4] = pIVar11;
																	func_0x026009b8(pSVar15.m_Items + 4,pIVar11);
																	pSVar24 = System_String.Format("{0}: the local hand taps are NOT muted (muted={1} spectator={2} shown={3} dead={4})",pSVar15);
																	Wardraft_Dev_HitSound1130SelfTest.Check(__this_01,(WVar26._0_8_ & 0x101) == 1,pSVar24, pSVar10);
																	pMVar13 = Method_System_Collections_Generic_List<string>_Add__;
																	if (uVar25 == 0) {
		code_r0x029d5998:
																		pSVar17 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
																		System_Text_StringBuilder.ctor(pSVar17);
																		ppSVar23 = &this._slap_5__2;
																		*ppSVar23 = pSVar17;
																		func_0x026009b8(ppSVar23,pSVar17);
																		pSVar17 = *ppSVar23;
																		if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0)
																		{
																			func_0x02600b6c();
																		}
																		pSVar18 = Wardraft_Dev_HitSoundProbe.Slap(false,pSVar17,pSVar24);
																		this.__2__current = pSVar18;
																		func_0x026009b8(&this.__2__current,pSVar18);
																		this.__1__state = 1;
																		return true;
																	}
																	pSVar22 = __this_01.h1;
																	if (pSVar22 != null) {
																		pSVar10 = this.tag;
																		pSVar21 = pSVar22._items;
																		pSVar22._version = pSVar22._version + 1;
																		if (pSVar21 != null) {
																			uVar2 = pSVar22._size;
																			if (uVar2 < (uint)pSVar21.Length) {
																				pSVar22._size = uVar2 + 1;
																				pSVar21[(int)uVar2] = pSVar10;
																				func_0x026009b8(pSVar21.m_Items + (int)uVar2);
																			}
																			else {
																				pSVar24 = *(System_String_o **) (*(long *)(*(long *)(pMVar13 + 0x20) + 0xc0) + 0x70);
																				System_Collections_Generic_List<object>.AddWithResize( pSVar22,pSVar10, pSVar24);
																			}
																			goto code_r0x029d5998;
																		}
																	}
																	goto code_r0x029d5b8c;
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
						goto code_r0x029d5b88;
					}
				}
			}
			goto code_r0x029d5b8c;
		case 1:
			pSVar17 = this._slap_5__2;
			this.__1__state = -1;
			if (pSVar17 == null) goto code_r0x029d5b8c;
			pSVar24 =  (*(pSVar17.klass.vtable)._3_ToString.methodPtr) (pSVar17,(pSVar17.klass.vtable)._3_ToString.method);
			pMVar13 = 0x0;
			pSVar10 = System_String.Concat("slap: ",pSVar24);
			if ((__this_01 == null) || (Wardraft_Dev_HitSound1130SelfTest.Note(__this_01,pSVar10,pMVar13), pSVar24 == null)) goto code_r0x029d5b8c;
			bVar3 = System_String.Contains(pSVar24,"contact=True");
			bVar4 = System_String.Contains(pSVar24,"decision=1");
			pSVar24 = this.tag;
			iStack_6c = CONCAT31(iStack_6c._1_3_,bVar3);
			pIVar11 = func_0x02600b74(bool_TypeInfo,&iStack_6c);
			abStack_70[0] = bVar4;
			pIVar14 = func_0x02600b74(bool_TypeInfo,abStack_70);
			pSVar24 = System_String.Format("{0}: a slap of the right hand onto the floor makes a tap decision (contact {1}, decision {2})",pSVar24,pIVar11,pIVar14);
			Wardraft_Dev_HitSound1130SelfTest.Check(__this_01,bVar3 && bVar4,pSVar24,pIVar14);
			pMVar13 = extraout_x1_00;
			if ((!bVar4) && (bVar3)) {
				if (__this_01.h1 == null) goto code_r0x029d5b8c;
				bVar3 = System_Collections_Generic_List<object>.Contains(__this_01.h1, this.tag,  Method_System_Collections_Generic_List<string>_Contains__);
				pMVar13 = extraout_x1_01;
				if (!bVar3) {
					pSVar22 = __this_01.h1;
					pSVar24 = System_String.Concat(this.tag," (slap)");
					pMVar13 = Method_System_Collections_Generic_List<string>_Add__;
					if (pSVar22 == null) goto code_r0x029d5b8c;
					pSVar21 = pSVar22._items;
					pSVar22._version = pSVar22._version + 1;
					if (pSVar21 == null) goto code_r0x029d5b8c;
					uVar2 = pSVar22._size;
					if (uVar2 < (uint)pSVar21.Length) {
						pSVar22._size = uVar2 + 1;
						pSVar21[(int)uVar2] = pSVar24;
						func_0x026009b8();
						pMVar13 = extraout_x1_02;
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar22,pSVar24, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar13 + 0x20) + 0xc0) + 0x70));
						pMVar13 = extraout_x1_03;
					}
				}
			}
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar13 = extraout_x1_04;
			}
			bVar3 = Wardraft_Dev_HitSoundProbe.MixerAudible(&pSStack_68,pMVar13);
			pSVar24 = ")";
			in_x2 = System_String.Concat(this.tag,": master / UI mixer, listener and load gate audible (",pSStack_68,")");
			Wardraft_Dev_HitSound1130SelfTest.Check(__this_01,bVar3,in_x2,pSVar24);
			if (!bVar3) {
				pSVar22 = __this_01.h3;
				in_x2 = pSStack_68;
				pSVar24 = System_String.Concat(this.tag,": ",pSStack_68);
				pMVar13 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar22 == null) goto code_r0x029d5b8c;
				pSVar21 = pSVar22._items;
				pSVar22._version = pSVar22._version + 1;
				if (pSVar21 == null) goto code_r0x029d5b8c;
				uVar2 = pSVar22._size;
				if (uVar2 < (uint)pSVar21.Length) {
					pSVar22._size = uVar2 + 1;
					pSVar21[(int)uVar2] = pSVar24;
					func_0x026009b8();
				}
				else {
					in_x2 = *(System_String_o **)(*(long *)(*(long *)(pMVar13 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<object>.AddWithResize(pSVar22,pSVar24, in_x2);
				}
			}
			if (this.hits == false) {
				return false;
			}
			this._i_5__3 = 0;
			break;
		case 2:
			pSVar17 = this._res_5__4;
			this.__1__state = -1;
			if (pSVar17 == null) goto code_r0x029d5b8c;
			pSVar10 =  (*(pSVar17.klass.vtable)._3_ToString.methodPtr) (pSVar17,(pSVar17.klass.vtable)._3_ToString.method);
			iStack_6c = this._i_5__3 + 1;
			pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_6c);
			pSVar24 = pSVar10;
			pSVar12 = System_String.Format("hit {0}: {1}",pIVar11,pSVar10);
			if ((__this_01 == null) || (Wardraft_Dev_HitSound1130SelfTest.Note(__this_01,pSVar12,pSVar24), pSVar10 == null)) goto code_r0x029d5b8c;
			bVar3 = System_String.Contains(pSVar10,"started=True");
			bVar4 = System_String.Contains(pSVar10,"playing1=True");
			bVar5 = System_String.Contains(pSVar10,"virtual1=False");
			bVar6 = System_String.Contains(pSVar10,"group=UI");
			pMVar13 = (ulong)bVar6;
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				pMVar13 = func_0x02600b6c(Wardraft_Dev_HitSoundProbe_TypeInfo);
			}
			bVar7 = Wardraft_Dev_HitSoundProbe.get_CanHearOutput(pMVar13);
			if (bVar7) {
				bVar7 = System_String.Contains(pSVar10,"peakOk=True");
			}
			else {
				bVar7 = true;
			}
			pSVar24 = this.tag;
			iStack_6c = this._i_5__3 + 1;
			pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_6c);
			pIVar11 = pIVar14;
			if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
				pIVar11 = func_0x02600b6c(Wardraft_Dev_HitSoundProbe_TypeInfo);
			}
			bVar8 = Wardraft_Dev_HitSoundProbe.get_CanHearOutput(pIVar11);
			ppSVar1 = &", output peak >= 0.02";
			if (!bVar8) {
				ppSVar1 = &"";
			}
			pSVar10 = *ppSVar1;
			pSVar24 = System_String.Format("{0}: hit {1}: the hit tick starts on the hit frame, is playing and not virtual on the next frame, group UI{2} ",pSVar24,pIVar14, pSVar10);
			pSVar15 = func_0x02600adc(object___TypeInfo,5);
			iStack_6c = CONCAT31(iStack_6c._1_3_,bVar3);
			pIVar11 = func_0x02600b74(bool_TypeInfo,&iStack_6c);
			if (pSVar15 == null) goto code_r0x029d5b8c;
			if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
			{
		code_r0x029d5b90:
				uVar19 = func_0x02600cac();
				FUN_02600b5c(uVar19,0);
			}
			if ((int)pSVar15.Length == 0) {
		code_r0x029d5b88:
				ThrowIndexOutOfRangeException();
			}
			pSVar15[0] = pIVar11;
			func_0x026009b8(pSVar15.m_Items,pIVar11);
			abStack_70[0] = bVar4;
			pIVar11 = func_0x02600b74(bool_TypeInfo,abStack_70);
			if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x029d5b90;
			if ((uint)pSVar15.Length < 2) goto code_r0x029d5b88;
			pSVar15[1] = pIVar11;
			func_0x026009b8(pSVar15.m_Items + 1,pIVar11);
			abStack_74[0] = bVar5;
			pIVar11 = func_0x02600b74(bool_TypeInfo,abStack_74);
			if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x029d5b90;
			if ((uint)pSVar15.Length < 3) goto code_r0x029d5b88;
			pSVar15[2] = pIVar11;
			func_0x026009b8(pSVar15.m_Items + 2,pIVar11);
			abStack_78[0] = bVar6;
			pIVar11 = func_0x02600b74(bool_TypeInfo,abStack_78);
			if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x029d5b90;
			if ((uint)pSVar15.Length < 4) goto code_r0x029d5b88;
			pSVar15[3] = pIVar11;
			func_0x026009b8(pSVar15.m_Items + 3,pIVar11);
			auStack_7c[0] = bVar7;
			pIVar11 = func_0x02600b74(bool_TypeInfo,auStack_7c);
			if ((pIVar11 != null) && (lVar16 = func_0x02600b70(pIVar11,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x029d5b90;
			if ((uint)pSVar15.Length < 5) goto code_r0x029d5b88;
			pSVar15[4] = pIVar11;
			bVar7 = (bool)((((bVar3 && bVar4) && bVar5) && bVar6) & bVar7);
			func_0x026009b8(pSVar15.m_Items + 4,pIVar11);
			pSVar12 = System_String.Format("(started {0}, playing {1}, not virtual {2}, UI {3}, peak ok {4})",pSVar15);
			pSVar24 = System_String.Concat(pSVar24,pSVar12);
			Wardraft_Dev_HitSound1130SelfTest.Check(__this_01,bVar7,pSVar24,pSVar10);
			if (bVar7 == false) {
				pSVar22 = __this_01.h2;
				pSVar24 = this.tag;
				iStack_6c = this._i_5__3 + 1;
				pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_6c);
				pSVar24 = System_String.Format("{0} hit {1}",pSVar24,pIVar11);
				pMVar13 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar22 == null) goto code_r0x029d5b8c;
				pSVar21 = pSVar22._items;
				pSVar22._version = pSVar22._version + 1;
				if (pSVar21 == null) goto code_r0x029d5b8c;
				uVar2 = pSVar22._size;
				if (uVar2 < (uint)pSVar21.Length) {
					pSVar22._size = uVar2 + 1;
					pSVar21[(int)uVar2] = pSVar24;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar22,pSVar24, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar13 + 0x20) + 0xc0) + 0x70));
				}
			}
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,1.1);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar20 = 3;
			goto code_r0x029d5b58;
		case 3:
			this._res_5__4 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this._res_5__4,0);
			iVar20 = this._i_5__3 + 1;
			this._i_5__3 = iVar20;
			if (2 < iVar20) {
				return false;
			}
		}
		pSVar17 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar17);
		this._res_5__4 = pSVar17;
		__this_00 = func_0x026009b8(&this._res_5__4,pSVar17);
		if (__this_01 != null) {
			pSVar18 = Wardraft_Dev_HitSound1130SelfTest.OneHit(__this_00,this._res_5__4,in_x2);
			this.__2__current = pSVar18;
			func_0x026009b8(&this.__2__current,pSVar18);
			iVar20 = 2;
		code_r0x029d5b58:
			this.__1__state = iVar20;
			return true;
		}
		code_r0x029d5b8c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSound1130SelfTest_<Stop>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class HitSound1130SelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1088
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HitSound1130SelfTest <>4__this; // 0x20
	private HitSound1130SelfTest.<>c__DisplayClass20_0 <>8__1; // 0x28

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
		bool bVar1;
		int iVar2;
		Wardraft_Dev_HitSoundProbe_c *method_00;
		MethodInfo *method_01;
		Wardraft_Dev_HitSound1130SelfTest_o *__this_00;
		System_Action_o **ppSVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_HitSound1130SelfTest_o *__this_01;
		System_Collections_IEnumerator_o *pSVar5;
		System_String_o *pSVar6;
		System_Action_o *pSVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Collections_Generic_List_string__o *pSVar8;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		Wardraft_Dev_HitSound1130SelfTest_o *__this_02;
		Wardraft_Dev_HitSound1130SelfTest___c__DisplayClass20_0_o *pWVar9;
		System_String_o **ppSVar10;
		System_Text_StringBuilder_o *pSVar11;
		Wardraft_Dev_HitSound1130SelfTest___c_o *pWVar12;
		int iStack_34;

		iStack_34 = 0;
		if (0xf < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar9 =  func_0x02600c80(Wardraft_Dev_HitSound1130SelfTest_<>c__DisplayClass20_0_TypeInfo);
			System_Object.ctor(pWVar9);
			this.__8__1 = pWVar9;
			func_0x026009b8(&this.__8__1,pWVar9);
			if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HitSound1130SelfTest._Running_k__BackingField = true;
			if (__this_02 != null) {
				pSVar8 = __this_02.h1;
				__this_02.fails = 0;
				if (pSVar8 != null) {
					iVar2 = pSVar8._size;
					pSVar8._size = 0;
					pSVar8._version = pSVar8._version + 1;
					if (0 < iVar2) {
						System_Array.Clear(pSVar8._items,0,iVar2);
					}
					pSVar8 = __this_02.h2;
					if (pSVar8 != null) {
						iVar2 = pSVar8._size;
						pSVar8._size = 0;
						pSVar8._version = pSVar8._version + 1;
						if (0 < iVar2) {
							System_Array.Clear(pSVar8._items,0,iVar2);
						}
						pSVar8 = __this_02.h3;
						if (pSVar8 != null) {
							iVar2 = pSVar8._size;
							pSVar8._size = 0;
							pSVar8._version = pSVar8._version + 1;
							if (0 < iVar2) {
								System_Array.Clear(pSVar8._items,0,iVar2);
							}
							pSVar11 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
							System_Text_StringBuilder.ctor(pSVar11,"=== v39 bug g: hit sounds on the first spawn vs after a code (real flow, offline) ===\n");
							__this_02.r = pSVar11;
							func_0x026009b8(&__this_02.r,pSVar11);
							method_00 = Wardraft_Dev_HitSoundProbe_TypeInfo;
							if ((Wardraft_Dev_HitSoundProbe_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							Wardraft_Dev_HitSoundProbe.Arm(method_00);
							pSVar6 = Wardraft_Dev_HitSoundProbe.AudioOut(method_01);
							method_02 = 0x0;
							pSVar6 = System_String.Concat("audio out: ",pSVar6);
							Wardraft_Dev_HitSound1130SelfTest.Note(__this_02,pSVar6,method_02);
							pSVar5 = Wardraft_Dev_HitSound1130SelfTest.WaitSettled(__this_00,"plane",60.0,method_02);
							this.__2__current = pSVar5;
							func_0x026009b8(&this.__2__current,pSVar5);
							this.__1__state = 1;
							return true;
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_02 == null) break;
			pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Stop(__this_02,"1 fresh start: own plane",false,in_x3);
			this.__2__current = pSVar5;
			func_0x026009b8(&this.__2__current,pSVar5);
			iVar2 = 2;
			goto code_r0x029d7f3c;
		case 2:
			this.__1__state = -1;
			if ((Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo,method);
				method = extraout_x1_01;
			}
			pSVar7 = Wardraft_Dev_HitSound1130SelfTest_<>c.__9__20_0;
			if (pSVar7 == null) {
				if ((Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo,method);
				}
				pWVar12 = Wardraft_Dev_HitSound1130SelfTest_<>c.__9;
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar7,pWVar12, (longlong)Method_Wardraft_Dev_HitSound1130SelfTest_<>c_<Test>b__20_0__);
				ppSVar3 = &Wardraft_Dev_HitSound1130SelfTest_<>c.__9__20_0;
				*ppSVar3 = pSVar7;
				func_0x026009b8(ppSVar3,pSVar7);
			}
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Trip(__this_02,pSVar7,"match","2 first match",in_x4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 3;
				goto code_r0x029d7f3c;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Stop(__this_02,"2 first match (first spawn)",true,in_x3);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 4;
		code_r0x029d7858:
				this.__1__state = iVar2;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			pSVar7 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar7,0x0, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_TravelBackToPlane__);
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Trip(__this_02,pSVar7,"plane","3 back to the plane",in_x4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 5;
				goto code_r0x029d7f3c;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Stop(__this_02,"3 plane after the first match",false,in_x3);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 6;
				goto code_r0x029d7f3c;
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo,method);
				method = extraout_x1_02;
			}
			pSVar7 = Wardraft_Dev_HitSound1130SelfTest_<>c.__9__20_1;
			if (pSVar7 == null) {
				if ((Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo,method);
				}
				pWVar12 = Wardraft_Dev_HitSound1130SelfTest_<>c.__9;
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar7,pWVar12, (longlong)Method_Wardraft_Dev_HitSound1130SelfTest_<>c_<Test>b__20_1__);
				ppSVar3 = &Wardraft_Dev_HitSound1130SelfTest_<>c.__9__20_1;
				*ppSVar3 = pSVar7;
				func_0x026009b8(ppSVar3,pSVar7);
			}
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Trip(__this_02,pSVar7,"match","4 second match",in_x4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 7;
				goto code_r0x029d7f3c;
			}
			break;
		case 7:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Stop(__this_02,"4 second match, no code (control)",true,in_x3);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 8;
				goto code_r0x029d7858;
			}
			break;
		case 8:
			this.__1__state = -1;
			pSVar7 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar7,0x0, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_TravelBackToPlane__);
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Trip(__this_02,pSVar7,"plane","5 back to the plane",in_x4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 9;
				goto code_r0x029d7f3c;
			}
			break;
		case 9:
			pWVar9 = this.__8__1;
			this.__1__state = -1;
			iStack_34 = UnityEngine_Random.Range(100,999);
			pSVar6 = System_Int32.ToString((int)&iStack_34);
			pSVar6 = System_String.Concat("V39HS",pSVar6);
			if (pWVar9 != null) {
				ppSVar10 = &pWVar9.code;
				*ppSVar10 = pSVar6;
				func_0x026009b8(ppSVar10,pSVar6);
				pWVar9 = this.__8__1;
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar7,pWVar9, (longlong) Method_Wardraft_Dev_HitSound1130SelfTest_<>c__DisplayClass20_0_<Test>b__2__);
				if ((this.__8__1 != null) && (pSVar6 = System_String.Concat("5 code join ",this.__8__1.code), __this_02 != null)) {
					pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Trip(__this_02,pSVar7,"plane",pSVar6,in_x4);
					this.__2__current = pSVar5;
					func_0x026009b8(&this.__2__current,pSVar5);
					iVar2 = 10;
					goto code_r0x029d7f3c;
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Stop(__this_02,"5 plane after the code join",false,in_x3);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 0xb;
				goto code_r0x029d7f3c;
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if ((Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo,method);
				method = extraout_x1_00;
			}
			pSVar7 = Wardraft_Dev_HitSound1130SelfTest_<>c.__9__20_3;
			if (pSVar7 == null) {
				if ((Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_<>c_TypeInfo,method);
				}
				pWVar12 = Wardraft_Dev_HitSound1130SelfTest_<>c.__9;
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar7,pWVar12, (longlong)Method_Wardraft_Dev_HitSound1130SelfTest_<>c_<Test>b__20_3__);
				ppSVar3 = &Wardraft_Dev_HitSound1130SelfTest_<>c.__9__20_3;
				*ppSVar3 = pSVar7;
				func_0x026009b8(ppSVar3,pSVar7);
			}
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Trip(__this_02,pSVar7,"match","6 match after the code",in_x4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 0xc;
				goto code_r0x029d7f3c;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Stop(__this_02,"6 match after the code join",true,in_x3);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 0xd;
				goto code_r0x029d7858;
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if ((__this_02 == null) || (__this_02.r == null)) break;
			System_Text_StringBuilder.AppendLine(__this_02.r,"SUMMARY (which hypothesis a FAIL points at):");
			pSVar6 = "  H1 hand taps muted at: ";
			pSVar8 = __this_02.h1;
			if (pSVar8 == null) break;
			pSVar11 = __this_02.r;
			pSVar4 = "nowhere";
			if (0 < pSVar8._size) {
				pSVar4 = System_String.Join("; ", pSVar8);
			}
			pSVar6 = System_String.Concat(pSVar6,pSVar4);
			if (pSVar11 == null) break;
			System_Text_StringBuilder.AppendLine(pSVar11,pSVar6);
			pSVar6 = "  H2 hit tick not started / not playing / virtual at: ";
			pSVar8 = __this_02.h2;
			if (pSVar8 == null) break;
			pSVar11 = __this_02.r;
			pSVar4 = "nowhere";
			if (0 < pSVar8._size) {
				pSVar4 = System_String.Join("; ", pSVar8);
			}
			pSVar6 = System_String.Concat(pSVar6,pSVar4);
			if (pSVar11 == null) break;
			System_Text_StringBuilder.AppendLine(pSVar11,pSVar6);
			pSVar6 = "  H3 mixer / listener / load gate off at: ";
			pSVar8 = __this_02.h3;
			if (pSVar8 == null) break;
			pSVar11 = __this_02.r;
			pSVar4 = "nowhere";
			if (0 < pSVar8._size) {
				pSVar4 = System_String.Join("; ", pSVar8);
			}
			pSVar6 = System_String.Concat(pSVar6,pSVar4);
			if (pSVar11 == null) break;
			in_x2 = 0x0;
			System_Text_StringBuilder.AppendLine(pSVar11,pSVar6);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (!bVar1) {
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar7,0x0, (longlong)Method_Wardraft_CargoPlane_PlaneFlow_TravelBackToPlane__);
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.Trip(__this_02,pSVar7,"plane","end: back to the plane",in_x4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 0xe;
				goto code_r0x029d7f3c;
			}
			goto code_r0x029d7be8;
		case 0xe:
			this.__1__state = -1;
		code_r0x029d7be8:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar2 == 3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.LeaveParty();
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.Travel(0);
				if (__this_02 != null) {
					pSVar5 = Wardraft_Dev_HitSound1130SelfTest.WaitSettled(__this_01,"plane",40.0,in_x2);
					this.__2__current = pSVar5;
					func_0x026009b8(&this.__2__current,pSVar5);
					iVar2 = 0xf;
		code_r0x029d7f3c:
					this.__1__state = iVar2;
					return true;
				}
			}
			else {
		code_r0x029d7c80:
				if (__this_02 != null) {
					iVar2 = __this_02.fails;
					if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_HitSound1130SelfTest._Failures_k__BackingField = iVar2;
					pSVar11 = __this_02.r;
					pSVar6 = "ALL PASSED";
					if (__this_02.fails != 0) {
						pSVar6 = System_Int32.ToString((int)&__this_02.fails);
						pSVar6 = System_String.Concat(pSVar6," FAILED");
					}
					if (pSVar11 != null) {
						System_Text_StringBuilder.AppendLine(pSVar11,pSVar6);
						pSVar11 = __this_02.r;
						if (pSVar11 != null) {
							pSVar6 =  (*(pSVar11.klass.vtable)._3_ToString.methodPtr) (pSVar11,(pSVar11.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_HitSound1130SelfTest._LastReport_k__BackingField = pSVar6;
							func_0x026009b8(Wardraft_Dev_HitSound1130SelfTest_TypeInfo.static_fields,pSVar6);
							System_IO_Directory.CreateDirectory("Logs");
							if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_IO_File.WriteAllText("Logs/hitsound_1130.txt", Wardraft_Dev_HitSound1130SelfTest. _LastReport_k__BackingField);
							if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar6 = Wardraft_Dev_HitSound1130SelfTest. _LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar6);
							if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_HitSound1130SelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			goto code_r0x029d7c80;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSound1130SelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class HitSound1130SelfTest.<Trip>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1089
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action go; // 0x20
	public HitSound1130SelfTest <>4__this; // 0x28
	public string want; // 0x30
	public string what; // 0x38
	private float <t0>5__2; // 0x40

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
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Dev_HitSound1130SelfTest__Trip_d__21_o *__this_00;
		System_Collections_IEnumerator_o *pSVar5;
		System_Object_array *args;
		long lVar6;
		Il2CppObject *pIVar7;
		Wardraft_Dev_HitSound1130SelfTest_c *method_00;
		undefined8 uVar8;
		MethodInfo *in_x2;
		MethodInfo *pMVar9;
		System_Action_o *pSVar10;
		Wardraft_Dev_HitSound1130SelfTest_o *__this_01;
		System_String_o *pSVar11;
		System_String_o *pSVar12;
		Wardraft_Network_FusionSession_o *pWVar13;
		float fVar14;
		int iStack_48;
		float fStack_44;

		__this_00 = this;
		if ((uint)this.__1__state < 4) {
			__this_01 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
				pSVar10 = this.go;
				this._t0_5__2 = fVar14;
				if (pSVar10 != null) {
					(*(code *)pSVar10.invoke_impl)(pSVar10.method_code,pSVar10.method);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
		code_r0x029d8944:
				ThrowNullReferenceException();
			case 1:
				this.__2__current = 0x0;
				this.__1__state = -1;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 2;
				break;
			case 2:
				this.__1__state = -1;
				if (__this_01 == null) goto code_r0x029d8944;
				pSVar5 = Wardraft_Dev_HitSound1130SelfTest.WaitSettled(__this_00,this.want,90.0,in_x2);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar4 = 3;
				break;
			case 3:
				this.__1__state = -1;
				bVar2 = System_String.op_Equality(this.want,"plane");
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				if (bVar2) {
					bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane();
				}
				else {
					iVar4 = Wardraft_CargoPlane_Destinations.get_Current();
					bVar2 = Wardraft_CargoPlane_Destinations.IsMatch(iVar4);
				}
				args = func_0x02600adc(object___TypeInfo,6);
				if (args == null) goto code_r0x029d8944;
				pSVar11 = this.what;
				if ((pSVar11 != null) && (lVar6 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		code_r0x029d8948:
					uVar8 = func_0x02600cac();
					FUN_02600b5c(uVar8,0);
				}
				if ((int)args.Length == 0) {
		code_r0x029d8940:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pSVar11;
				func_0x026009b8(args.m_Items,pSVar11);
				pSVar11 = "trip '{0}': {1} after {2:F1} s, dest={3} map={4} sess='{5}'";
				ppSVar1 = &"arrived";
				if (bVar2 == false) {
					ppSVar1 = &"NOT ARRIVED";
				}
				pSVar12 = *ppSVar1;
				if ((pSVar12 != null) && (lVar6 = func_0x02600b70(pSVar12,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029d8948;
				if ((uint)args.Length < 2) goto code_r0x029d8940;
				args[1] = pSVar12;
				func_0x026009b8(args.m_Items + 1,pSVar12);
				fStack_44 = UnityEngine_Time.get_realtimeSinceStartup();
				fStack_44 = fStack_44 - this._t0_5__2;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_44);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029d8948;
				if ((uint)args.Length < 3) goto code_r0x029d8940;
				args[2] = pIVar7;
				func_0x026009b8(args.m_Items + 2,pIVar7);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iStack_48 = Wardraft_CargoPlane_Destinations.get_Current();
				pIVar7 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_48);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029d8948;
				if ((uint)args.Length < 4) goto code_r0x029d8940;
				args[3] = pIVar7;
				func_0x026009b8(args.m_Items + 3,pIVar7);
				method_00 = Wardraft_Dev_HitSound1130SelfTest_TypeInfo;
				if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_HitSound1130SelfTest.MapName(method_00);
				if ((pSVar12 != null) && (lVar6 = func_0x02600b70(pSVar12,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029d8948;
				if ((uint)args.Length < 5) goto code_r0x029d8940;
				args[4] = pSVar12;
				func_0x026009b8(args.m_Items + 4,pSVar12);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar13,null);
				pSVar12 = "";
				if (bVar3) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar13 = Wardraft_Network_FusionSession._Main_k__BackingField;
					if (pWVar13 == null) goto code_r0x029d8944;
					pSVar12 = Wardraft_Network_FusionSession.get_SessionName(pWVar13);
				}
				if ((pSVar12 != null) && (lVar6 = func_0x02600b70(pSVar12,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029d8948;
				if ((uint)args.Length < 6) goto code_r0x029d8940;
				args[5] = pSVar12;
				func_0x026009b8(args.m_Items + 5,pSVar12);
				pMVar9 = 0x0;
				pSVar11 = System_String.Format(pSVar11,args);
				if (__this_01 == null) goto code_r0x029d8944;
				Wardraft_Dev_HitSound1130SelfTest.Note(__this_01,pSVar11,pMVar9);
				if (bVar2 == false) {
					pMVar9 = 0x0;
					pSVar11 = System_String.Concat("trip '",this.what,"' reached its place (environment; the rest of this stop is not meaningful)");
					Wardraft_Dev_HitSound1130SelfTest.Check(__this_01,false,pSVar11,pMVar9);
				}
				goto LAB_029d8924;
			}
			this.__1__state = iVar4;
			bVar2 = true;
		}
		else {
		LAB_029d8924:
			bVar2 = false;
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSound1130SelfTest_<Trip>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class HitSound1130SelfTest.<WaitSettled>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1090
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float max; // 0x20
	public string want; // 0x28
	private float <until>5__2; // 0x30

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
		bool bVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Dev_HitSound1130SelfTest_c *pWVar6;
		System_String_o *a;
		Wardraft_Combat_PlayerCombatState_o *x;
		Il2CppObject *__this_00;
		byte bVar7;
		System_String_o **ppSVar8;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		float fVar9;

		iVar5 = this.__1__state;
		bVar1 = false;
		if (iVar5 == 2) {
			iVar5 = -1;
			goto LAB_029d8d74;
		}
		if (iVar5 == 1) {
			this.__1__state = -1;
		}
		else {
			if (iVar5 != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar9 + this.max;
		}
		fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
		if (fVar9 < this._until_5__2) {
			bVar1 = System_String.op_Equality(this.want,"plane");
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			if (bVar1) {
				bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
				if (bVar1) {
					pWVar6 = Wardraft_Dev_HitSound1130SelfTest_TypeInfo;
					if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					a = Wardraft_Dev_HitSound1130SelfTest.MapName(pWVar6);
					ppSVar8 = &"Menu_Plane";
					goto LAB_029d8b68;
				}
		LAB_029d8b7c:
				bVar1 = false;
			}
			else {
				iVar5 = Wardraft_CargoPlane_Destinations.get_Current();
				bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar5);
				if (!bVar1) goto LAB_029d8b7c;
				pWVar6 = Wardraft_Dev_HitSound1130SelfTest_TypeInfo;
				if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar6 = func_0x02600b6c();
				}
				a = Wardraft_Dev_HitSound1130SelfTest.MapName(pWVar6);
				ppSVar8 = &"Map_Winter";
		LAB_029d8b68:
				bVar1 = System_String.op_Equality(a,*ppSVar8);
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
			}
			bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
			bVar4 = false;
			if (!bVar2) {
				bVar4 = bVar1;
			}
			bVar3 = false;
			if ((!bVar2) && (Wardraft_Maps_MapState.Pending == false)) {
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Loading_LoadingScreen.get_Active();
				bVar1 = bVar4;
				if (bVar2) {
					bVar3 = false;
				}
				else {
					if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Loading_PlayerReady.get_Frozen();
					if (bVar4) {
						bVar3 = false;
					}
					else {
						if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						x = Wardraft_Combat_PlayerCombatState.get_LocalMain();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
					}
				}
			}
			if ((__this_01 == null) || (__this_01._LocalDead_k__BackingField != false)) {
				bVar7 = 0;
			}
			else {
				bVar4 = System_String.op_Equality(this.want,"plane");
				if (bVar4) {
					bVar7 = 1;
				}
				else {
					bVar4 = Wardraft_Combat_CombatNetwork.get_LocalProtected(__this_01);
					bVar7 = ~bVar4 & 1;
				}
			}
			if ((bVar1 & bVar3 & bVar7) == 0) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 1;
				bVar1 = true;
				goto LAB_029d8d74;
			}
		}
		__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
		UnityEngine_WaitForSeconds.ctor(__this_00,1.5);
		this.__2__current = __this_00;
		func_0x026009b8(&this.__2__current,__this_00);
		bVar1 = true;
		iVar5 = 2;
		LAB_029d8d74:
		this.__1__state = iVar5;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitSound1130SelfTest_<WaitSettled>d__23_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HitSound1130SelfTest : MonoBehaviour // TypeDefIndex: 1091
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
	private readonly List<string> h1; // 0x30
	private readonly List<string> h2; // 0x38
	private readonly List<string> h3; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSound1130SelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HitSound1130SelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSound1130SelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HitSound1130SelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSound1130SelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSound1130SelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitSound1130SelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitSound1130SelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_HitSound1130SelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HitSound1130SelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_HitSound1130SelfTest_TypeInfo.static_fields;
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

	private void Note(string what)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_HitSound1130SelfTest_StaticFields *pWVar5;
		System_Text_StringBuilder_o *pSVar6;

		pSVar6 = this.r;
		pSVar4 = System_String.Concat("        ",what);
		if (pSVar6 != null) {
			System_Text_StringBuilder.AppendLine(pSVar6,pSVar4);
			pSVar6 = this.r;
			if (pSVar6 != null) {
				pSVar4 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HitSound1130SelfTest._LastReport_k__BackingField = pSVar4;
				pWVar5 = Wardraft_Dev_HitSound1130SelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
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

		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HitSound1130SelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_HitSound1130SelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(HitSound1130SelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSound1130SelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HitSound1130SelfTest.<Trip>d__21))]
	private IEnumerator Trip(Action go, string want, string what)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSound1130SelfTest_<Trip>d__21_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_HitSound1130SelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = go;
		func_0x026009b8(&__this_00[1].monitor,go);
		__this_00[2].klass = want;
		func_0x026009b8(__this_00 + 2,want);
		__this_00[2].monitor = what;
		func_0x026009b8(&__this_00[2].monitor,what);
		return __this_00;
	}

	private static string MapName()
	{
		bool bVar1;
		UnityEngine_GameObject_o *this;
		System_String_o *pSVar2;
		Wardraft_Maps_MapDefinition_o *pWVar3;
		UnityEngine_SceneManagement_Scene_o aUStack_28 [2];

		pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pSVar2 = "-";
		if (bVar1) {
			pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
			aUStack_28[0] = UnityEngine_GameObject.get_scene(this);
			pSVar2 = UnityEngine_SceneManagement_Scene.get_name(aUStack_28);
		}
		return pSVar2;
	}

	[IteratorStateMachine(typeof(HitSound1130SelfTest.<WaitSettled>d__23))]
	private IEnumerator WaitSettled(string want, float max)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSound1130SelfTest_<WaitSettled>d__23_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(System_String_o **)&__this_00[1].field_0x10 = want;
		func_0x026009b8(&__this_00[1].field_0x10,want);
		*(float *)&__this_00[1].monitor = max;
		return __this_00;
	}

	[IteratorStateMachine(typeof(HitSound1130SelfTest.<Stop>d__24))]
	private IEnumerator Stop(string tag, bool hits)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSound1130SelfTest_<Stop>d__24_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_String_o **)&__this_00[1].field_0x10 = tag;
		func_0x026009b8(&__this_00[1].field_0x10,tag);
		*(bool *)&__this_00[2].klass = hits;
		return __this_00;
	}

	[IteratorStateMachine(typeof(HitSound1130SelfTest.<OneHit>d__25))]
	private IEnumerator OneHit(StringBuilder res)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitSound1130SelfTest_<OneHit>d__25_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = res;
		func_0x026009b8(&__this_00[1].monitor,res);
		return __this_00;
	}

	private static PlayerCombatState MakeDummy(CombatNetwork core, int actor, Vector3 at, Transform parent)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *original;
		System_Object_array *pSVar5;
		System_Type_o *pSVar6;
		System_String_o *pSVar7;
		Il2CppObject *pIVar8;
		Il2CppClass *pIVar9;
		void *pvVar10;
		System_Reflection_FieldInfo_o *left;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *this;
		ulong uVar11;
		ulong uVar12;
		UnityEngine_Transform_o *pUStack_80;
		UnityEngine_Object_o *pUStack_78;

		pUStack_78 = 0x0;
		pUStack_80 = parent;
		func_0x026009b8(&pUStack_80,parent);
		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar2) {
			return 0x0;
		}
		obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(obj,"holder");
		if (obj != null) {
			UnityEngine_GameObject.SetActive(obj,false);
			pUVar4 = UnityEngine_GameObject.get_transform(obj);
			if ((((pUVar4 != null) && (UnityEngine_Transform.SetParent(pUVar4,pUStack_80,false), pUVar3 != null)) && (pUVar4 = UnityEngine_GameObject.get_transform(pUVar3), pUVar4 != null)) && (pUVar4 = UnityEngine_Transform.Find(pUVar4,"PlayerModel"), pUVar4 != null)) {
				original = UnityEngine_Component.get_gameObject(pUVar4);
				pUVar4 = UnityEngine_GameObject.get_transform(obj);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pUStack_78 =  UnityEngine_Object.Instantiate<object>(original,pUVar4,  Method_UnityEngine_Object_Instantiate<GameObject>__);
				func_0x026009b8(&pUStack_78,pUStack_78);
				if (((pUStack_78 != null) && (UnityEngine_Object.set_name(pUStack_78,"HitSound1130_Dummy"), pUStack_78 != null)) && (pSVar5 = UnityEngine_GameObject.GetComponents<object>(pUStack_78,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar5 != null)) {
					if (0 < (int)pSVar5.Length) {
						uVar12 = 0;
						uVar11 = pSVar5.Length & 0xffffffff;
						do {
							pUVar3 = pSVar5[uVar12];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
							if (bVar2) {
								if ((pUVar3 == null) || (pSVar6 = System_Object.GetType(pUVar3), pSVar6 == null)) goto LAB_029d3518;
								pSVar7 =  (*(pSVar6.klass.vtable)._7_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._7_unknown.method);
								bVar2 = System_String.op_Equality(pSVar7,"PlayerModelNetwork");
								if (!bVar2) {
									pSVar6 = System_Object.GetType(pUVar3);
									if (pSVar6 == null) goto LAB_029d3518;
									pSVar7 =  (*(pSVar6.klass.vtable)._7_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._7_unknown.method);
									bVar2 = System_String.op_Equality(pSVar7,"LocalHandInput");
									if (!bVar2) goto LAB_029d3278;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(pUVar3);
							}
		LAB_029d3278:
							uVar1 = (uint)pSVar5.Length;
							uVar11 = (ulong)uVar1;
							uVar12 = uVar12 + 1;
						} while ((long)uVar12 < (long)(int)uVar1);
					}
					if ((((pUStack_78 != null) && (pUVar4 = UnityEngine_GameObject.get_transform(pUStack_78), pUVar4 != null)) && (UnityEngine_Transform.set_position(pUVar4,at), pUStack_78 != null)) && ((pUVar4 = UnityEngine_GameObject.get_transform(pUStack_78), pUVar4 != 0x0 && (UnityEngine_Transform.SetParent(pUVar4,pUStack_80,true), pUStack_78 != null)))) {
						pIVar8 = UnityEngine_GameObject.GetComponent<object>(pUStack_78,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
						if ((Wardraft_Dev_HitSound1130SelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HitSound1130SelfTest_TypeInfo);
						}
						pIVar9 =  Wardraft_Dev_HitSound1130SelfTest.<MakeDummy>g__T_26_0(0,0x3ee66666,0,"Head",&pUStack_80);
						if (pIVar8 != null) {
							pIVar8[2].klass = pIVar9;
							func_0x026009b8();
							pvVar10 = (void *)Wardraft_Dev_HitSound1130SelfTest.<MakeDummy>g__T_26_0(0xbe99999a,0xbd4ccccd,0x3e800000,"LHand", &pUStack_80);
							pIVar8[2].monitor = pvVar10;
							func_0x026009b8();
							pIVar9 =  Wardraft_Dev_HitSound1130SelfTest.<MakeDummy>g__T_26_0(0x3e99999a,0xbd4ccccd,0x3e800000,"RHand",&pUStack_80);
							pIVar8[3].klass = pIVar9;
							func_0x026009b8(pIVar8 + 3,pIVar9);
							handle = Wardraft_Combat_PlayerCombatState_var;
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
							if (pSVar6 != null) {
								left =  (*(pSVar6.klass.vtable)._87_unknown.methodPtr) (pSVar6,"hideWhenDead",0x24, (pSVar6.klass.vtable)._87_unknown.method);
								bVar2 = System_Reflection_FieldInfo.op_Inequality(left,null);
								if (bVar2) {
									if (pUStack_78 == null) goto LAB_029d3518;
									pIVar8 = UnityEngine_GameObject.GetComponent<object>(pUStack_78,  Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
									value = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
									if (left == null) goto LAB_029d3518;
									System_Reflection_FieldInfo.SetValue(left,pIVar8,value);
								}
								UnityEngine_GameObject.SetActive(obj,true);
								if ((pUStack_78 != null) && (pUVar4 = UnityEngine_GameObject.get_transform(pUStack_78), pUVar4 != null)) {
									UnityEngine_Transform.SetParent(pUVar4,pUStack_80,true);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.Destroy(obj);
									if ((pUStack_78 != null) && (this =  UnityEngine_GameObject.GetComponent<object>(pUStack_78,  Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__), this != null)) {
										Wardraft_Combat_PlayerCombatState.Init(this,core,actor,false);
										return this;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029d3518:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_string__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.h1 = pSVar1;
		func_0x026009b8(&this.h1,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.h2 = pSVar1;
		func_0x026009b8(&this.h2,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.h3 = pSVar1;
		func_0x026009b8(&this.h3,pSVar1);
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
		Wardraft_Dev_HitSound1130SelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HitSound1130SelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HitSound1130SelfTest_TypeInfo.static_fields;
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
	internal static Transform <MakeDummy>g__T|26_0(string n, Vector3 l, ref HitSound1130SelfTest.<>c__DisplayClass26_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,*param_5,false);
			if ((param_5[1] != null) && (__this_01 = UnityEngine_GameObject.get_transform(param_5[1]), __this_01 != null)) {
				UVar1 = UnityEngine_Transform.get_position(__this_01);
				value.x = param_1 + UVar1.x;
				value.y = param_2 + UVar1.y;
				value.z = param_3 + UVar1.z;
				UnityEngine_Transform.set_position(__this_00,value);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}
}

