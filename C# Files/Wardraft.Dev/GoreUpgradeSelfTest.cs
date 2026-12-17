// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GoreUpgradeSelfTest.<>c // TypeDefIndex: 982
{
	// Fields
	public static readonly GoreUpgradeSelfTest.<>c <>9; // 0x0
	public static Func<GunData, bool> <>9__16_0; // 0x8
	public static Func<GunData, bool> <>9__16_1; // 0x10
	public static Func<GunData, bool> <>9__16_2; // 0x18
	public static Func<Hitbox, bool> <>9__16_3; // 0x20
	public static Func<GunData, bool> <>9__16_4; // 0x28

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GoreUpgradeSelfTest___c_o *this;
		Wardraft_Dev_GoreUpgradeSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__16_0(GunData g)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (g == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(g);
		if (pSVar4 == "Harrow12Data") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Harrow12Data" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Harrow12Data"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Harrow12Data"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Test>b__16_1(GunData g)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (g == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(g);
		if (pSVar4 == "Osprey50Data") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Osprey50Data" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Osprey50Data"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Osprey50Data"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Test>b__16_2(GunData g)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (g == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(g);
		if (pSVar4 == "PistolData") {
			return true;
		}
		if (pSVar4 != null) {
			if ("PistolData" == null) {
				return false;
			}
			if (pSVar4._stringLength != "PistolData"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"PistolData"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Test>b__16_3(Hitbox x)
	{
		if (x != null) {
			return x.boneIndex == 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__16_4(GunData g)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (g == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(g);
		if (pSVar4 == "MartenC5Data") {
			return true;
		}
		if (pSVar4 != null) {
			if ("MartenC5Data" == null) {
				return false;
			}
			if (pSVar4._stringLength != "MartenC5Data"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"MartenC5Data"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GoreUpgradeSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 983
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GoreUpgradeSelfTest <>4__this; // 0x20
	private PlayerCombatState <me>5__2; // 0x28
	private WoundMarks <wm>5__3; // 0x30
	private PlayerHitboxes <hb>5__4; // 0x38
	private Nullable<bool> <forceWas>5__5; // 0x40
	private Transform <chest>5__6; // 0x48
	private Vector3 <fwd>5__7; // 0x50
	private BulletHit <h>5__8; // 0x60
	private Knife <knifeGo>5__9; // 0xB8
	private KnifeBlood <blood>5__10; // 0xC0
	private float <wp>5__11; // 0xC8
	private GoreHeadView <gv>5__12; // 0xD0
	private GameObject <standIn>5__13; // 0xD8
	private float <ws>5__14; // 0xE0
	private Rigidbody <lh>5__15; // 0xE8
	private Vector3 <start>5__16; // 0xF0
	private Vector3 <p1>5__17; // 0xFC
	private Vector3 <p2>5__18; // 0x108
	private int <s0>5__19; // 0x114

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
		UnityEngine_Vector3_o *pUVar1;
		Wardraft_Combat_BulletHit_o *hit;
		System_String_o **ppSVar2;
		System_String_o **ppSVar3;
		int iVar4;
		UnityEngine_Vector3_o worldDir;
		UnityEngine_Vector3_o worldDir_00;
		UnityEngine_Vector3_o worldDir_01;
		UnityEngine_Vector3_o worldDir_02;
		UnityEngine_Vector3_o shotDirection;
		UnityEngine_Vector3_o shotDirection_00;
		UnityEngine_Vector3_o worldDir_03;
		UnityEngine_Vector3_o worldDir_04;
		Il2CppType *handle;
		bool bVar5;
		bool bVar6;
		byte bVar7;
		int iVar8;
		System_Text_StringBuilder_o *__this_00;
		Wardraft_Weapons_Knife_o *pWVar9;
		UnityEngine_Rigidbody_o *pUVar10;
		Wardraft_Combat_PlayerCombatState_o *pWVar11;
		Il2CppObject *arg2;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Mesh_o *__this_02;
		UnityEngine_Vector3_array *pUVar12;
		System_Object_array *pSVar13;
		long lVar14;
		UnityEngine_GameObject_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_Transform_o *pUVar17;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar18;
		Il2CppObject *pIVar19;
		Il2CppObject *pIVar20;
		System_String_o *pSVar21;
		longlong lVar22;
		longlong lVar23;
		System_Type_o *pSVar24;
		long lVar25;
		long *plVar26;
		undefined8 *puVar27;
		long *plVar28;
		byte *pbVar29;
		System_Collections_Generic_List_Vector3__o *pSVar30;
		System_Func_GunData__bool__o **ppSVar31;
		Wardraft_Weapons_GunData_o *pWVar32;
		System_Func_Hitbox__bool__o **ppSVar33;
		undefined8 uVar34;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_PlayerHitboxes_o *pWVar35;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *in_x3;
		MethodInfo *pMVar36;
		undefined4 uVar37;
		ulong uVar38;
		UnityEngine_Vector3_StaticFields *pUVar39;
		Wardraft_Combat_CombatNetwork_o *pWVar40;
		undefined4 uVar41;
		int *piVar42;
		uint uVar43;
		UnityEngine_Transform_o **ppUVar44;
		Wardraft_Weapons_Knife_o **ppWVar45;
		Wardraft_Weapons_KnifeBlood_o **ppWVar46;
		Wardraft_Combat_WoundMarks_o **ppWVar47;
		Wardraft_Combat_CorpseView_o *pWVar48;
		UnityEngine_Object_o *pUVar49;
		Wardraft_Combat_WoundMarks_o *pWVar50;
		Wardraft_Combat_Gore_GoreHeadView_o **ppWVar51;
		Wardraft_Weapons_KnifeBlood_o *pWVar52;
		UnityEngine_SkinnedMeshRenderer_o *pUVar53;
		Wardraft_Dev_GoreUpgradeSelfTest_o *__this_03;
		UnityEngine_GameObject_o **ppUVar54;
		Wardraft_Combat_PlayerCombatState_o **ppWVar55;
		System_Func_GunData__bool__o *pSVar56;
		System_Func_Hitbox__bool__o *__this_04;
		ulong uVar57;
		Wardraft_Dev_GoreUpgradeSelfTest___c_o *pWVar58;
		Wardraft_Combat_PlayerHitboxes_o **ppWVar59;
		float *pfVar60;
		Wardraft_Dev_GoreUpgradeSelfTest_o *__this_05;
		System_String_o *pSVar61;
		uint uVar62;
		float fVar63;
		undefined4 uVar64;
		undefined4 uVar65;
		float fVar66;
		undefined4 uVar67;
		undefined4 uVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		undefined4 uVar72;
		undefined4 uVar73;
		float fVar74;
		undefined4 uVar75;
		undefined4 uVar76;
		float fVar77;
		float fVar78;
		float fVar79;
		UnityEngine_Vector3_o UVar80;
		UnityEngine_Vector3_o UVar81;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		ulong uStack_120;
		float fStack_118;
		float fStack_114;
		float fStack_110;
		byte abStack_10c [4];
		float afStack_108 [2];
		Il2CppObject *pIStack_100;
		undefined8 uStack_f8;
		float fStack_f0;
		undefined4 uStack_ec;
		undefined4 uStack_e8;
		float fStack_e4;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		Il2CppObject *pIStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;

		uStack_b0 = 0;
		afStack_108[0] = 0.0;
		afStack_108[1] = 0.0;
		pIStack_c8 = 0x0;
		uStack_d0 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_e8 = 0;
		fStack_e4 = 0.0;
		fStack_f0 = 0.0;
		uStack_ec = 0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		uStack_f8 = 0;
		pIStack_100 = 0x0;
		if (0xb < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_GoreUpgradeSelfTest._Running_k__BackingField = true;
			if (__this_05 != null) {
				__this_05.failures = 0;
				__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_00,"=== overnight_1123 gore upgrade self-test (section 4) ===\n");
				__this_05.r = __this_00;
				func_0x026009b8(&__this_05.r,__this_00);
				pIVar19 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar19,1.0);
				this.__2__current = pIVar19;
				func_0x026009b8(&this.__2__current,pIVar19);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x02966558;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_PlayerCombatState_TypeInfo,method);
			}
			pWVar11 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			ppWVar55 = &this._me_5__2;
			*ppWVar55 = pWVar11;
			func_0x026009b8(ppWVar55,pWVar11);
			pWVar11 = *ppWVar55;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar11,null);
			pWVar50 = 0x0;
			if (bVar6) {
				if (*ppWVar55 == null) goto code_r0x02966558;
				pWVar50 =  UnityEngine_Component.GetComponent<object>(*ppWVar55,  Method_UnityEngine_Component_GetComponent<WoundMarks>__);
			}
			ppWVar47 = &this._wm_5__3;
			*ppWVar47 = pWVar50;
			func_0x026009b8(ppWVar47);
			pWVar11 = this._me_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar11,null);
			pWVar35 = 0x0;
			if (bVar6) {
				if (*ppWVar55 == null) goto code_r0x02966558;
				pWVar35 = (*ppWVar55).hitboxes;
			}
			ppWVar59 = &this._hb_5__4;
			*ppWVar59 = pWVar35;
			func_0x026009b8(ppWVar59);
			pWVar50 = this._wm_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar50,null);
			if (!bVar6) {
				pWVar35 = *ppWVar59;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pWVar35,null);
				if (!bVar6) {
					this._forceWas_5__5 = Wardraft_Arsenal_GorePackEntitlement.ForceActive;
					uStack_120 = uStack_120 & 0xffffffffffff0000;
					System_Nullable<bool>.ctor(&uStack_120,true, Method_System_Nullable<bool>__ctor__);
					Wardraft_Arsenal_GorePackEntitlement.ForceActive = uStack_120._0_2_;
					if (this._hb_5__4 != null) {
						pUVar16 = Wardraft_Combat_PlayerHitboxes.Bone(this._hb_5__4,1);
						if (pUVar16 == null) {
							if (*ppWVar59 == null) goto code_r0x02966558;
							pUVar16 = Wardraft_Combat_PlayerHitboxes.Bone(*ppWVar59,0);
						}
						ppUVar44 = &this._chest_5__6;
						*ppUVar44 = pUVar16;
						func_0x026009b8(ppUVar44);
						if ((this._me_5__2 != null) && (pUVar16 = UnityEngine_Component.get_transform(this._me_5__2), pUVar16 != null)) {
							UVar81 = UnityEngine_Transform.get_forward(pUVar16);
							(this._fwd_5__7).x = UVar81.x;
							(this._fwd_5__7).y = UVar81.y;
							(this._fwd_5__7).z = UVar81.z;
							lVar14 = func_0x02600adc(float___TypeInfo,7);
							handle = Wardraft_Combat_WoundMarks_Kind_var;
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(System_Type_TypeInfo);
							}
							pSVar24 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
							if ((System_Enum_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(System_Enum_TypeInfo);
							}
							lVar25 = FUN_04b850ec(pSVar24,0);
							if (lVar25 != 0) {
								plVar26 = (long *)FUN_04b763b4(lVar25,0);
								do {
									lVar25 = *plVar26;
									uVar57 = (ulong)*(ushort *)(lVar25 + 0x12e);
									if (uVar57 != 0) {
										piVar42 = (int *)(*(long *)(lVar25 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar42 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar27 = (undefined8 *)(lVar25 + (long)*piVar42 * 0x10 + 0x138);
												goto code_r0x02964dfc;
											}
											uVar57 = uVar57 - 1;
											piVar42 = piVar42 + 4;
										} while (uVar57 != 0);
									}
									puVar27 = (undefined8 *) func_0x025e35b8(plVar26,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02964dfc:
									uVar57 = (*(code *)*puVar27)(plVar26,puVar27[1]);
									if ((uVar57 & 1) == 0) {
										plVar26 = (long *)func_0x02600b70(plVar26,System_IDisposable_TypeInfo);
										if (plVar26 == (long *)0x0) goto code_r0x0296592c;
										lVar25 = *plVar26;
										uVar57 = (ulong)*(ushort *)(lVar25 + 0x12e);
										if (uVar57 == 0) goto code_r0x0296543c;
										piVar42 = (int *)(*(long *)(lVar25 + 0xb0) + 8);
										goto code_r0x02965424;
									}
									lVar25 = *plVar26;
									uVar57 = (ulong)*(ushort *)(lVar25 + 0x12e);
									if (uVar57 != 0) {
										piVar42 = (int *)(*(long *)(lVar25 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar42 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar27 = (undefined8 *)(lVar25 + (long)(*piVar42 + 1) * 0x10 + 0x138);
												goto code_r0x02964e5c;
											}
											uVar57 = uVar57 - 1;
											piVar42 = piVar42 + 4;
										} while (uVar57 != 0);
									}
									puVar27 = (undefined8 *) func_0x025e35b8(plVar26,System_Collections_IEnumerator_TypeInfo,1);
		code_r0x02964e5c:
									plVar28 = (long *)(*(code *)*puVar27)(plVar26,puVar27[1]);
									if (*(long *)(*plVar28 + 0x40) != *(long *)(Wardraft_Combat_WoundMarks_Kind_TypeInfo + 0x40)) {
										ThrowInvalidCastException();
									}
									pbVar29 = (byte *)func_0x02600b78();
									bVar7 = *pbVar29;
									if ((ulong)bVar7 != 0) {
										Wardraft_Combat_WoundMarks.Clear(*ppWVar47);
										UVar81 = UnityEngine_Transform.get_position(*ppUVar44);
										fVar63 = (this._fwd_5__7).x;
										fVar70 = (this._fwd_5__7).y;
										fVar69 = (this._fwd_5__7).z;
										pWVar50 = *ppWVar47;
										pUVar16 = *ppUVar44;
										iVar8 = pWVar50.count;
										pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar77 = UVar81.x + fVar63 * 0.12 + (pUVar39.upVector).x * 0.03;
										fVar71 = UVar81.y + fVar70 * 0.12 + (pUVar39.upVector).y * 0.03;
										fVar69 = UVar81.z + fVar69 * 0.12 + (pUVar39.upVector).z * 0.03;
										position.y = fVar71;
										position.x = fVar77;
										position.z = fVar69;
										UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar16,position);
										fVar70 = UVar81.z;
										fVar63 = UVar81.y;
										UVar80 = UnityEngine_Transform.InverseTransformDirection(*ppUVar44,this._fwd_5__7);
										in_x3 = 0x0;
										worldDir_02.y = -(this._fwd_5__7).y;
										worldDir_02.x = -(this._fwd_5__7).x;
										worldDir_02.z = -(this._fwd_5__7).z;
										Wardraft_Combat_WoundMarks.Add(pWVar50,pUVar16,UVar81,UVar80,bVar7,worldDir_02,false);
										pSVar30 = Wardraft_Combat_WoundMarks.WorldPoints(*ppWVar47);
										fVar66 = (float)FUN_0316c14c(pSVar30, Method_System_Linq_Enumerable_FirstOrDefault<Vector3>__);
										fVar74 = (this._fwd_5__7).x;
										fVar79 = (this._fwd_5__7).y;
										fVar78 = (this._fwd_5__7).z;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar66 = fVar66 - fVar77;
										fVar63 = fVar63 - fVar71;
										fVar70 = fVar70 - fVar69;
										fVar69 = fVar70 * fVar79 - fVar63 * fVar78;
										fVar71 = fVar66 * fVar78 - fVar70 * fVar74;
										fVar77 = fVar63 * fVar74 - fVar66 * fVar79;
										fVar77 = SQRT(fVar77 * fVar77 + fVar69 * fVar69 + fVar71 * fVar71);
										fVar71 = (float)((*ppWVar47).count - iVar8);
										fVar69 = 1.4013e-45;
										if (bVar7 == 3) {
											fVar69 = 2.8026e-45;
										}
										fVar74 = 4.2039e-45;
										if (bVar7 != 6) {
											fVar74 = fVar69;
										}
										if ((0.02 <= fVar77) || (fVar70 * fVar70 + fVar66 * fVar66 + fVar63 * fVar63 <= 1e-08)) {
											bVar6 = false;
										}
										else {
											bVar6 = fVar71 == fVar74;
										}
										pSVar13 = func_0x02600adc(object___TypeInfo,6);
										uVar62 = (uint)bVar7;
										abStack_10c[0] = bVar7;
										pIVar19 =  func_0x02600b74(Wardraft_Combat_WoundMarks_Kind_TypeInfo,abStack_10c);
										pSVar13[0] = pIVar19;
										func_0x026009b8(pSVar13.m_Items,pIVar19);
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										uStack_120 = CONCAT44(uStack_120._4_4_, SQRT(fVar70 * fVar70 + fVar66 * fVar66 + fVar63 * fVar63) * 100.0);
										pIVar19 = func_0x02600b74(float_TypeInfo,&uStack_120);
										pSVar13[1] = pIVar19;
										func_0x026009b8(pSVar13.m_Items + 1,pIVar19);
										fStack_110 = fVar77 * 100.0;
										pIVar19 = func_0x02600b74(float_TypeInfo,&fStack_110);
										pSVar13[2] = pIVar19;
										func_0x026009b8(pSVar13.m_Items + 2,pIVar19);
										fStack_114 = fVar71;
										pIVar19 = func_0x02600b74(int_TypeInfo,&fStack_114);
										pSVar13[3] = pIVar19;
										func_0x026009b8(pSVar13.m_Items + 3,pIVar19);
										fStack_118 = fVar74;
										pIVar19 = func_0x02600b74(int_TypeInfo,&fStack_118);
										pSVar13[4] = pIVar19;
										func_0x026009b8(pSVar13.m_Items + 4,pIVar19);
										pSVar21 = "1 {0}: the wound lands ON the skin {1:F1} cm in along the shot line, {2:F1} cm from it (< 2), on the hit frame, {3} mark(s) (want {4}{5})";
										ppSVar2 = &": a cut";
										if (uVar62 != 6) {
											ppSVar2 = &"";
										}
										ppSVar3 = &": entry + EXIT";
										if (uVar62 != 3) {
											ppSVar3 = ppSVar2;
										}
										pSVar61 = *ppSVar3;
										pSVar13[5] = pSVar61;
										func_0x026009b8(pSVar13.m_Items + 5,pSVar61);
										pSVar21 = System_String.Format(pSVar21,pSVar13);
										Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,bVar6,pSVar21,in_x3);
										pWVar50 = *ppWVar47;
										pMVar36 = extraout_x1_04;
										if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
											pMVar36 = extraout_x1_05;
										}
										fVar63 = Wardraft_Dev_GoreUpgradeSelfTest.RadiusOfFirst(pWVar50,pMVar36);
										*(float *)(lVar14 + (ulong)bVar7 * 4 + 0x20) = fVar63;
									}
								} while( true );
							}
						}
					}
					goto code_r0x02966558;
				}
			}
			if (__this_05 == null) goto code_r0x02966558;
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,false,"the local player model with WoundMarks + hitboxes",in_x3);
			pMVar36 = extraout_x1_02;
			goto code_r0x029658d4;
		case 2:
			this.__1__state = -1;
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_GC_TypeInfo,method);
			}
			lVar22 = System_GC.GetAllocatedBytesForCurrentThread();
			pWVar50 = this._wm_5__3;
			pUVar16 = this._chest_5__6;
			uVar34._0_4_ = (this._h_5__8).point.x;
			uVar34._4_4_ = (this._h_5__8).point.y;
			fVar63 = (this._h_5__8).point.z;
			iVar8 = 0;
			do {
				if (pUVar16 == null) goto code_r0x02966558;
				fVar70 = (float)iVar8;
				pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar64 = (pUVar39.upVector).x;
				uVar65 = (pUVar39.upVector).y;
				UVar81.x = (float)uVar34 + (float)uVar64 * 0.01 * fVar70;
				UVar81.z = fVar63 + (pUVar39.upVector).z * 0.01 * fVar70;
				UVar81.y = (float)((ulong)uVar34 >> 0x20) + (float)uVar65 * 0.01 * fVar70;
				UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar16,UVar81);
				if ((this._chest_5__6 == null) || (UVar80 = UnityEngine_Transform.InverseTransformDirection(this._chest_5__6,this._fwd_5__7), pWVar50 == null)) goto code_r0x02966558;
				worldDir.y = -(this._fwd_5__7).y;
				worldDir.x = -(this._fwd_5__7).x;
				worldDir.z = -(this._fwd_5__7).z;
				Wardraft_Combat_WoundMarks.Add(pWVar50,pUVar16,UVar81,UVar80,4,worldDir,false);
				pWVar50 = this._wm_5__3;
				pUVar16 = this._chest_5__6;
				pUVar1 = &(this._h_5__8).point;
				uVar34._0_4_ = pUVar1.x;
				uVar34._4_4_ = pUVar1.y;
				fVar63 = (this._h_5__8).point.z;
				iVar8 = iVar8 + 1;
			} while (iVar8 != 8);
			if (pUVar16 == null) goto code_r0x02966558;
			UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar16,*pUVar1);
			if ((this._chest_5__6 == null) || (UVar80 = UnityEngine_Transform.InverseTransformDirection(this._chest_5__6,this._fwd_5__7), pWVar50 == null)) goto code_r0x02966558;
			pMVar36 = 0x0;
			worldDir_00.y = -(this._fwd_5__7).y;
			worldDir_00.x = -(this._fwd_5__7).x;
			worldDir_00.z = -(this._fwd_5__7).z;
			Wardraft_Combat_WoundMarks.Add(pWVar50,pUVar16,UVar81,UVar80,3,worldDir_00,false);
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar23 = System_GC.GetAllocatedBytesForCurrentThread();
			uStack_120 = lVar23 - lVar22;
			pIVar19 = func_0x02600b74(long_TypeInfo,&uStack_120);
			pSVar21 = System_String.Format("5 wounds: {0} bytes for 9 marks incl. a big exit (no garbage per wound; was ~60-80 KB each)",pIVar19);
			if (__this_05 == null) goto code_r0x02966558;
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,lVar23 - lVar22 < 0x2000,pSVar21,pMVar36);
			if (this._wm_5__3 == null) goto code_r0x02966558;
			Wardraft_Combat_WoundMarks.Clear(this._wm_5__3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<Knife>__);
			pWVar9 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar13, Method_System_Linq_Enumerable_FirstOrDefault<Knife>__);
			ppWVar45 = &this._knifeGo_5__9;
			*ppWVar45 = pWVar9;
			func_0x026009b8(ppWVar45,pWVar9);
			bVar6 = UnityEngine_Object.op_Inequality(*ppWVar45,null);
			pWVar52 = 0x0;
			if (bVar6) {
				if (*ppWVar45 == null) goto code_r0x02966558;
				pWVar52 =  UnityEngine_Component.GetComponent<object>(*ppWVar45,  Method_UnityEngine_Component_GetComponent<KnifeBlood>__);
				if (pWVar52 == null) {
					if ((*ppWVar45 == null) || (pUVar15 = UnityEngine_Component.get_gameObject(*ppWVar45), pUVar15 == null)) goto code_r0x02966558;
					pWVar52 =  UnityEngine_GameObject.AddComponent<object>(pUVar15, Method_UnityEngine_GameObject_AddComponent<KnifeBlood>__);
				}
			}
			ppWVar46 = &this._blood_5__10;
			*ppWVar46 = pWVar52;
			func_0x026009b8(ppWVar46);
			pWVar52 = *ppWVar46;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar52,null);
			if (bVar6) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar8 = 3;
				goto code_r0x02964c24;
			}
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,false,"3 a knife in the scene",pMVar36);
			break;
		case 3:
			this.__1__state = -1;
			if (this._blood_5__10 == null) goto code_r0x02966558;
			Wardraft_Weapons_KnifeBlood.Clear(this._blood_5__10);
			if (((this._knifeGo_5__9 == null) || (pUVar16 = UnityEngine_Component.get_transform(this._knifeGo_5__9), pUVar16 == null)) || (pUVar16 = UnityEngine_Transform.Find(pUVar16,"Blade"), pUVar16 == null)) goto code_r0x02966558;
			pWVar52 = this._blood_5__10;
			UVar81 = UnityEngine_Transform.TransformPoint(pUVar16,0.0,0.0,0.14);
			UVar80 = UnityEngine_Transform.get_forward(pUVar16);
			if (pWVar52 == null) goto code_r0x02966558;
			Wardraft_Weapons_KnifeBlood.Stain(pWVar52,UVar81,UVar80,true,0.06);
			pWVar52 = this._blood_5__10;
			if (pWVar52 == null) goto code_r0x02966558;
			fVar63 = (pWVar52._LastSpan_k__BackingField).x;
			fVar70 = (pWVar52._LastSpan_k__BackingField).y;
			iVar8 = Wardraft_Weapons_KnifeBlood.get_Count(pWVar52);
			if (iVar8 == 1) {
				if (this._blood_5__10 == null) goto code_r0x02966558;
				if (this._blood_5__10._LastSide_k__BackingField != 0) goto code_r0x029635b8;
				if (0.004 <= ABS((0.178 - fVar63) + -0.06)) {
					bVar6 = false;
				}
				else {
					bVar6 = 0.175 <= fVar70;
				}
			}
			else {
		code_r0x029635b8:
				bVar6 = false;
			}
			uStack_120 = CONCAT44(uStack_120._4_4_,(0.178 - fVar63) * 100.0);
			pIVar19 = func_0x02600b74(float_TypeInfo,&uStack_120);
			pSVar21 = System_String.Format("3 STAB: both sides, from the tip back {0:F1} cm (= the 6 cm it went in)",pIVar19);
			if (__this_05 == null) goto code_r0x02966558;
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,bVar6,pSVar21,in_x3);
			pWVar52 = this._blood_5__10;
			UVar81 = UnityEngine_Transform.TransformPoint(pUVar16,0.0,-0.012,0.09);
			UVar80 = UnityEngine_Transform.get_right(pUVar16);
			if (pWVar52 == null) goto code_r0x02966558;
			Wardraft_Weapons_KnifeBlood.Stain(pWVar52,UVar81,UVar80,false,0.0);
			pWVar52 = this._blood_5__10;
			if (pWVar52 == null) goto code_r0x02966558;
			fVar63 = (pWVar52._LastSpan_k__BackingField).x;
			fVar71 = (pWVar52._LastSpan_k__BackingField).y;
			fVar69 = (pWVar52._LastSpan_k__BackingField).z;
			fVar70 = (pWVar52._LastSpan_k__BackingField).w;
			iVar8 = Wardraft_Weapons_KnifeBlood.get_Count(pWVar52);
			__this_03 = __this_05;
			if (iVar8 != 2) {
				__this_03 = 0x0;
			}
			fVar63 = fVar63 + fVar71;
			if (iVar8 != 2) {
		code_r0x02963ba4:
				bVar6 = false;
				__this_03 = __this_05;
			}
			else {
				if (this._blood_5__10 == null) goto code_r0x02966558;
				if (this._blood_5__10._LastSide_k__BackingField != 1) goto code_r0x02963ba4;
				if (0.0 <= fVar70) {
					bVar6 = false;
				}
				else {
					bVar6 = ABS(fVar63 * 0.5 + -0.09) < 0.01;
				}
			}
			uStack_120 = CONCAT44(uStack_120._4_4_,fVar69 * 1000.0);
			pIVar19 = func_0x02600b74(float_TypeInfo,&uStack_120);
			fStack_110 = fVar70 * 1000.0;
			pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_110);
			fStack_114 = fVar63 * 50.0;
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_114);
			pSVar21 = System_String.Format("3 SLASH: one strip along the EDGE (y {0:F0}..{1:F0} mm) on the side that hit, centred at the cut ({2:F1} cm)",pIVar19,pIVar20,arg2);
			if (__this_03 == null) goto code_r0x02966558;
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_03,bVar6,pSVar21,arg2);
			pUVar17 = UnityEngine_Transform.Find(pUVar16,"KnifeBlood");
			if (((pUVar17 == null) || (__this_01 =  UnityEngine_Component.GetComponent<object>(pUVar17,  Method_UnityEngine_Component_GetComponent<MeshFilter>__), __this_01 == null)) || ((__this_02 = UnityEngine_MeshFilter.get_sharedMesh(__this_01), __this_02 == 0x0 || (pUVar12 = UnityEngine_Mesh.get_vertices(__this_02), pUVar12 == null)))) goto code_r0x02966558;
			if ((int)pUVar12.Length < 1) {
				iVar8 = 0;
				fVar63 = 0.0;
			}
			else {
				fVar63 = 0.0;
				iVar8 = 0;
				uVar57 = 0;
				uVar38 = pUVar12.Length & 0xffffffff;
				pfVar60 = &pUVar12[0].z;
				do {
					if (uVar38 <= uVar57) goto code_r0x0296655c;
					fVar71 = ((pfVar60 + -2)).x;
					fVar70 = pfVar60[-1];
					fVar69 = *pfVar60;
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar77 = fVar71 - (pUVar39.zeroVector).x;
					fVar74 = fVar70 - (pUVar39.zeroVector).y;
					fVar66 = fVar69 - (pUVar39.zeroVector).z;
					if (9.9999994e-11 <= fVar66 * fVar66 + fVar77 * fVar77 + fVar74 * fVar74) {
						iVar8 = iVar8 + 1;
						Wardraft_Weapons_KnifeBlood.Outline(fVar69,afStack_108 + 1,afStack_108);
						fVar77 = 1.0;
						if (fVar71 < 0.0) {
							fVar77 = -1.0;
						}
						fVar77 = Wardraft_Weapons_KnifeBlood.HalfThickness(fVar70,fVar69,fVar77);
						fVar63 = (float)((int)fVar63 + (uint)(0.178 < fVar69 || (afStack_108[0] < fVar70 || (fVar70 < afStack_108[1] || 2e-05 < ABS(ABS(fVar71) - (fVar77 + 0.00025))))));
					}
					uVar62 = (uint)pUVar12.Length;
					uVar38 = (ulong)uVar62;
					uVar57 = uVar57 + 1;
					pfVar60 = pfVar60 + 3;
				} while ((long)uVar57 < (long)(int)uVar62);
			}
			uStack_120 = CONCAT44(uStack_120._4_4_,iVar8);
			pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_120);
			fStack_110 = fVar63;
			pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_110);
			pMVar36 = 0x0;
			pSVar21 = System_String.Format("7.3 knife blood follows the blade profile: {0} vertices, {1} off it (0.25 mm over the steel, inside the outline)",pIVar19,pIVar20);
			if (__this_05 == null) goto code_r0x02966558;
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,fVar63 == 0.0 && 0 < iVar8,pSVar21,pMVar36);
			pWVar52 = this._blood_5__10;
			uVar62 = 0;
			do {
				UVar81 = UnityEngine_Transform.TransformPoint(pUVar16,0.0,0.0,0.15);
				UVar80 = UnityEngine_Transform.get_forward(pUVar16);
				if (pWVar52 == null) goto code_r0x02966558;
				Wardraft_Weapons_KnifeBlood.Stain(pWVar52,UVar81,UVar80,(uVar62 & 1) == 0,0.05);
				pWVar52 = this._blood_5__10;
				uVar62 = uVar62 + 1;
			} while (uVar62 != 0x1e);
			if (pWVar52 == null) goto code_r0x02966558;
			iVar8 = Wardraft_Weapons_KnifeBlood.get_Count(pWVar52);
			uStack_120 = CONCAT44(uStack_120._4_4_,8);
			pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_120);
			if (this._blood_5__10 == null) goto code_r0x02966558;
			fStack_110 = (float)Wardraft_Weapons_KnifeBlood.get_Count(this._blood_5__10);
			pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_110);
			pMVar36 = 0x0;
			pSVar21 = System_String.Format("5 knife stains capped at {0} after 30 hits ({1})",pIVar19,pIVar20);
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,iVar8 == 8,pSVar21,pMVar36);
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar22 = System_GC.GetAllocatedBytesForCurrentThread();
			iVar8 = 0x14;
			do {
				pWVar52 = this._blood_5__10;
				UVar81 = UnityEngine_Transform.TransformPoint(pUVar16,0.0,0.0,0.15);
				UVar80 = UnityEngine_Transform.get_forward(pUVar16);
				if (pWVar52 == null) goto code_r0x02966558;
				Wardraft_Weapons_KnifeBlood.Stain(pWVar52,UVar81,UVar80,true,0.05);
				iVar8 = iVar8 + -1;
			} while (iVar8 != 0);
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar23 = System_GC.GetAllocatedBytesForCurrentThread();
			uStack_120 = lVar23 - lVar22;
			pIVar19 = func_0x02600b74(long_TypeInfo,&uStack_120);
			pSVar21 = System_String.Format("5 knife stains: {0} bytes for 20 hits (no garbage)",pIVar19);
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,lVar23 - lVar22 < 0x1000,pSVar21,pMVar36);
			if (this._blood_5__10 == null) goto code_r0x02966558;
			Wardraft_Weapons_KnifeBlood.Clear(this._blood_5__10);
			break;
		case 4:
			this.__1__state = -1;
			goto code_r0x02964b04;
		case 5:
			this.__1__state = -1;
			fVar63 = UnityEngine_Time.get_time();
			this._ws_5__14 = fVar63 + 4.0;
			goto code_r0x029638f8;
		case 6:
			this.__1__state = -1;
		code_r0x029638f8:
			if (this._me_5__2 == null) goto code_r0x02966558;
			pWVar48 = this._me_5__2.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar48,null);
			if (bVar6) {
		code_r0x02963960:
				fVar63 = UnityEngine_Time.get_time();
				if (fVar63 < this._ws_5__14) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 6;
					goto code_r0x02964c24;
				}
			}
			else {
				if ((this._me_5__2 == null) || (pWVar48 = this._me_5__2.corpse, pWVar48 == null)) goto code_r0x02966558;
				if (pWVar48.active == false) goto code_r0x02963960;
				pUVar15 = UnityEngine_Component.get_gameObject(pWVar48);
				if (pUVar15 == null) goto code_r0x02966558;
				bVar6 = UnityEngine_GameObject.get_activeInHierarchy(pUVar15);
				if (!bVar6) goto code_r0x02963960;
			}
			if ((this._me_5__2 == null) || (this._hb_5__4 == null)) goto code_r0x02966558;
			pWVar48 = this._me_5__2.corpse;
			pUVar16 = Wardraft_Combat_PlayerHitboxes.Bone(this._hb_5__4,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar48,null);
			pUVar17 = 0x0;
			if (bVar6) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar16,null);
				pUVar17 = 0x0;
				if (bVar6) {
					if (pWVar48 == null) goto code_r0x02966558;
					pUVar17 = Wardraft_Combat_CorpseView.MapBone(pWVar48,pUVar16);
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar48,null);
			pWVar18 = 0x0;
			if (bVar6) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar17,null);
				pWVar18 = 0x0;
				if (bVar6) {
					if (pWVar48 == null) goto code_r0x02966558;
					pUVar49 = pWVar48.meshRenderer;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
					if (bVar6) {
						pUVar15 = UnityEngine_Component.get_gameObject(pWVar48);
						pUVar53 = pWVar48.meshRenderer;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
						}
						in_x3 = 0xe;
						pWVar18 = Wardraft_Combat_Gore_GoreHeadView.Attach(pUVar15,pUVar53,pUVar17,0xe);
					}
					else {
						pWVar18 = 0x0;
					}
				}
				if (this == null) goto code_r0x02966558;
			}
			this._gv_5__12 = pWVar18;
			func_0x026009b8();
			ppUVar54 = &this._standIn_5__13;
			*ppUVar54 = 0x0;
			func_0x026009b8(ppUVar54,0);
			ppWVar51 = &this._gv_5__12;
			pWVar18 = *ppWVar51;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (bVar6) {
				if (*ppWVar51 == null) goto code_r0x02966558;
				bVar6 = UnityEngine_Behaviour.get_isActiveAndEnabled(*ppWVar51);
				if (!bVar6) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(0x0,null);
					if (bVar6) {
						if ((pWVar48 == null) || (pUVar16 = UnityEngine_Component.get_transform(pWVar48), pUVar16 == null)) goto code_r0x02966558;
						UVar81 = UnityEngine_Transform.get_position(pUVar16);
						pUVar16 = UnityEngine_Component.get_transform(pWVar48);
						if (pUVar16 == null) goto code_r0x02966558;
						rotation = UnityEngine_Transform.get_rotation(pUVar16);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar15 =  UnityEngine_Object.Instantiate<object>(0x0,UVar81,rotation,  Method_UnityEngine_Object_Instantiate<GameObject>__);
						*ppUVar54 = pUVar15;
						func_0x026009b8(ppUVar54,pUVar15);
					}
					pUVar49 = *ppUVar54;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
					pUVar53 = 0x0;
					if (bVar6) {
						if (*ppUVar54 == null) goto code_r0x02966558;
						pUVar53 =  UnityEngine_GameObject.GetComponentInChildren<object>(*ppUVar54,  Method_UnityEngine_GameObject_GetComponentInChildren<SkinnedMeshRenderer>__);
					}
					pUVar49 = *ppUVar54;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
					pUVar16 = 0x0;
					if (bVar6) {
						if ((*ppUVar54 == null) || (pSVar13 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar54,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__), pSVar13 == null)) goto code_r0x02966558;
						uVar62 = (uint)pSVar13.Length;
						if ((int)uVar62 < 1) {
							pUVar16 = 0x0;
						}
						else {
							uVar43 = 0;
							pUVar17 = 0x0;
							do {
								if (uVar62 <= uVar43) goto code_r0x0296655c;
								pUVar16 = pSVar13[(int)uVar43];
								if (pUVar16 == null) goto code_r0x02966558;
								pSVar21 = UnityEngine_Object.get_name(pUVar16);
								bVar6 = System_String.op_Equality(pSVar21,"Bone.032");
								uVar62 = (uint)pSVar13.Length;
								uVar43 = uVar43 + 1;
								if (!bVar6) {
									pUVar16 = pUVar17;
								}
								pUVar17 = pUVar16;
							} while ((int)uVar43 < (int)uVar62);
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar16,null);
					if (bVar6) {
						pUVar15 = *ppUVar54;
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x3 = 0xe;
						pWVar18 = Wardraft_Combat_Gore_GoreHeadView.Attach(pUVar15,pUVar53,pUVar16,0xe);
					}
					else {
						if (this == null) goto code_r0x02966558;
						pWVar18 = 0x0;
					}
					*ppWVar51 = pWVar18;
					func_0x026009b8(ppWVar51);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log("[GoreUpgradeSelfTest] 4: the corpse is not shown here (inactive): the drop is checked on an active stand-in model");
				}
			}
			pWVar18 = *ppWVar51;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (bVar6) {
				if (*ppWVar51 != null) {
					Wardraft_Combat_Gore_GoreHeadView.Apply(*ppWVar51,0x1000000000,true);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 7;
					return true;
				}
			}
			else if (__this_05 != null) {
				Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,false,"4 the local corpse's gore head view",in_x3);
				pMVar36 = extraout_x1_06;
		code_r0x029658b8:
				Wardraft_Arsenal_GorePackEntitlement.ForceActive = this._forceWas_5__5;
				if (__this_05 != null) {
		code_r0x029658d4:
					Wardraft_Dev_GoreUpgradeSelfTest.Finish(__this_05,pMVar36);
					return false;
				}
			}
			goto code_r0x02966558;
		case 7:
			this.__1__state = -1;
			if (this._gv_5__12 != null) {
				pUVar10 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(this._gv_5__12);
				this._lh_5__15 = pUVar10;
				func_0x026009b8(&this._lh_5__15,pUVar10);
				pWVar18 = this._gv_5__12;
				if (pWVar18 != null) {
					fVar63 = (pWVar18.dropFrom).y;
					fVar70 = (pWVar18.dropFrom).z;
					(this._start_5__16).x = (pWVar18.dropFrom).x;
					(this._start_5__16).y = fVar63;
					(this._start_5__16).z = fVar70;
					pIVar19 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar19,1.6);
					this.__2__current = pIVar19;
					func_0x026009b8(&this.__2__current,pIVar19);
					iVar8 = 8;
					goto code_r0x02964c24;
				}
			}
			goto code_r0x02966558;
		case 8:
			this.__1__state = -1;
			pUVar49 = this._lh_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
			if (bVar6) {
				if (this._lh_5__15 == null) goto code_r0x02966558;
				UVar81 = UnityEngine_Rigidbody.get_position(this._lh_5__15);
				fVar69 = UVar81.z;
				fVar70 = UVar81.y;
				fVar63 = UVar81.x;
			}
			else {
				pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar63 = (pUVar39.zeroVector).x;
				fVar70 = (pUVar39.zeroVector).y;
				fVar69 = (pUVar39.zeroVector).z;
			}
			(this._p1_5__17).x = fVar63;
			(this._p1_5__17).y = fVar70;
			(this._p1_5__17).z = fVar69;
			pIVar19 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar19,1.0);
			this.__2__current = pIVar19;
			func_0x026009b8(&this.__2__current,pIVar19);
			iVar8 = 9;
			goto code_r0x02964c24;
		case 9:
			this.__1__state = -1;
			pUVar49 = this._lh_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
			if (bVar6) {
				if (this._lh_5__15 == null) goto code_r0x02966558;
				UVar81 = UnityEngine_Rigidbody.get_position(this._lh_5__15);
				fVar69 = UVar81.z;
				fVar70 = UVar81.y;
				fVar63 = UVar81.x;
			}
			else {
				pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar63 = (pUVar39.zeroVector).x;
				fVar70 = (pUVar39.zeroVector).y;
				fVar69 = (pUVar39.zeroVector).z;
			}
			(this._p2_5__18).x = fVar63;
			(this._p2_5__18).y = fVar70;
			(this._p2_5__18).z = fVar69;
			fVar70 = (this._start_5__16).x;
			fVar71 = (this._start_5__16).z;
			fVar63 = fVar63 - fVar70;
			fVar69 = fVar69 - fVar71;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar49 = this._lh_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar63 = SQRT(fVar63 * fVar63 + fVar69 * fVar69);
			bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
			if (bVar6) {
				if (this._gv_5__12 == null) goto code_r0x02966558;
				if (this._gv_5__12.dropping != false) goto code_r0x02963ea4;
				if (this._lh_5__15 == null) goto code_r0x02966558;
				bVar6 = UnityEngine_Rigidbody.get_isKinematic(this._lh_5__15);
				if (bVar6) {
					fVar70 = (this._p2_5__18).x;
					fVar69 = (this._p1_5__17).x;
					uVar72 = (this._p2_5__18).y;
					uVar73 = (this._p2_5__18).z;
					uVar75 = (this._p1_5__17).y;
					uVar76 = (this._p1_5__17).z;
					fVar70 = fVar70 - fVar69;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (0.002 <= SQRT(fVar70 * fVar70 + ((float)uVar72 - (float)uVar75) * ((float)uVar72 - (float)uVar75) + ((float)uVar73 - (float)uVar76) * ((float)uVar73 - (float)uVar76))) {
						bVar6 = false;
					}
					else {
						if (0.3 <= fVar63) goto code_r0x02963ea4;
						if ((this._lh_5__15 == null) || (pUVar15 = UnityEngine_Component.get_gameObject(this._lh_5__15), pUVar15 == null)) goto code_r0x02966558;
						iVar8 = UnityEngine_GameObject.get_layer(pUVar15);
						bVar6 = iVar8 == 10;
					}
				}
				else {
					bVar6 = false;
				}
			}
			else {
		code_r0x02963ea4:
				bVar6 = false;
			}
			pSVar13 = func_0x02600adc(object___TypeInfo,7);
			uStack_120 = CONCAT44(uStack_120._4_4_,fVar63);
			pIVar19 = func_0x02600b74(float_TypeInfo,&uStack_120);
			if (pSVar13 == null) goto code_r0x02966558;
			if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0))
			{
		code_r0x02966570:
				uVar34 = func_0x02600cac();
				FUN_02600b5c(uVar34,0);
			}
			if ((int)pSVar13.Length == 0) {
		code_r0x0296655c:
				ThrowIndexOutOfRangeException();
			}
			pSVar13[0] = pIVar19;
			func_0x026009b8(pSVar13.m_Items,pIVar19);
			fVar63 = (this._p2_5__18).x;
			fVar69 = (this._p2_5__18).y;
			fVar70 = (this._p2_5__18).z;
			fVar71 = (this._p1_5__17).x;
			fVar77 = (this._p1_5__17).y;
			fVar74 = (this._p1_5__17).z;
			fVar63 = fVar63 - fVar71;
			fVar69 = fVar69 - fVar77;
			fVar70 = fVar70 - fVar74;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_110 = SQRT(fVar63 * fVar63 + fVar69 * fVar69 + fVar70 * fVar70) * 1000.0;
			pIVar19 = func_0x02600b74(float_TypeInfo,&fStack_110);
			if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02966570;
			if ((uint)pSVar13.Length < 2) goto code_r0x0296655c;
			pSVar13[1] = pIVar19;
			func_0x026009b8(pSVar13.m_Items + 1,pIVar19);
			pUVar49 = this._lh_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar49,null);
			fStack_114 = (float)CONCAT31(fStack_114._1_3_,bVar5);
			pIVar19 = func_0x02600b74(bool_TypeInfo,&fStack_114);
			if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02966570;
			if ((uint)pSVar13.Length < 3) goto code_r0x0296655c;
			pSVar13[2] = pIVar19;
			func_0x026009b8(pSVar13.m_Items + 2,pIVar19);
			if (this._gv_5__12 == null) goto code_r0x02966558;
			fStack_118 = (float)CONCAT31(fStack_118._1_3_,this._gv_5__12.dropping);
			pIVar19 = func_0x02600b74(bool_TypeInfo,&fStack_118);
			if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02966570;
			if ((uint)pSVar13.Length < 4) goto code_r0x0296655c;
			pSVar13[3] = pIVar19;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar19);
			if (this._gv_5__12 == null) goto code_r0x02966558;
			abStack_10c[0] = this._gv_5__12.flying;
			pIVar19 = func_0x02600b74(bool_TypeInfo,abStack_10c);
			if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02966570;
			if ((uint)pSVar13.Length < 5) goto code_r0x0296655c;
			pSVar13[4] = pIVar19;
			func_0x026009b8(pSVar13.m_Items + 4,pIVar19);
			bVar5 = UnityEngine_Object.op_Inequality(this._lh_5__15,null);
			pSVar21 = "4 the shot-off head dropped, flopped once and lies STILL {0:F2} m from where it came off (< 0.3, moved {1:F1} mm in the last second), kinematic, Debris layer [loose {2}, dropping {3}, flying {4}, kinematic {5}, layer {6}]";
			if (bVar5) {
				if (this._lh_5__15 == null) goto code_r0x02966558;
				bVar5 = UnityEngine_Rigidbody.get_isKinematic(this._lh_5__15);
			}
			else {
				bVar5 = false;
			}
			uStack_120 = CONCAT71(uStack_120._1_7_,bVar5);
			pIVar19 = func_0x02600b74(bool_TypeInfo,&uStack_120);
			if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02966570;
			if ((uint)pSVar13.Length < 6) goto code_r0x0296655c;
			pSVar13[5] = pIVar19;
			func_0x026009b8(pSVar13.m_Items + 5,pIVar19);
			pUVar49 = this._lh_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar49,null);
			if (bVar5) {
				if ((this._lh_5__15 == null) || (pUVar15 = UnityEngine_Component.get_gameObject(this._lh_5__15), pUVar15 == null)) goto code_r0x02966558;
				iVar8 = UnityEngine_GameObject.get_layer(pUVar15);
			}
			else {
				iVar8 = -1;
			}
			uStack_120 = CONCAT44(uStack_120._4_4_,iVar8);
			pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_120);
			if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02966570;
			if ((uint)pSVar13.Length < 7) goto code_r0x0296655c;
			pSVar13[6] = pIVar19;
			func_0x026009b8(pSVar13.m_Items + 6,pIVar19);
			pSVar21 = System_String.Format(pSVar21,pSVar13);
			if (__this_05 == null) goto code_r0x02966558;
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,bVar6,pSVar21,in_x3);
			pWVar18 = this._gv_5__12;
			if (pWVar18 == null) goto code_r0x02966558;
			this._s0_5__19 = pWVar18._Settles_k__BackingField;
			Wardraft_Combat_Gore_GoreHeadView.SettleAtFinalPose(pWVar18);
			pIVar19 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar19,0.9);
			this.__2__current = pIVar19;
			func_0x026009b8(&this.__2__current,pIVar19);
			iVar8 = 10;
			goto code_r0x02964c24;
		case 10:
			this.__1__state = -1;
			pUVar49 = this._lh_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
			if (bVar6) {
				if (this._lh_5__15 == null) goto code_r0x02966558;
				UVar81 = UnityEngine_Rigidbody.get_position(this._lh_5__15);
				fVar69 = UVar81.z;
				fVar70 = UVar81.y;
				fVar63 = UVar81.x;
			}
			else {
				pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar63 = (pUVar39.zeroVector).x;
				fVar70 = (pUVar39.zeroVector).y;
				fVar69 = (pUVar39.zeroVector).z;
			}
			pUVar49 = this._lh_5__15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
			if (bVar6) {
				if ((this._lh_5__15 == null) || (pUVar15 = UnityEngine_Component.get_gameObject(this._lh_5__15), pUVar15 == null)) goto code_r0x02966558;
				bVar6 = UnityEngine_GameObject.get_activeSelf(pUVar15);
				if (!bVar6) goto code_r0x02964240;
				if (this._gv_5__12 == null) goto code_r0x02966558;
				pUVar16 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this._gv_5__12);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar16,null);
				if (!bVar6) goto code_r0x02964240;
				if ((this._gv_5__12 == null) || (pUVar16 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(this._gv_5__12), pUVar16 == null)) goto code_r0x02966558;
				pUVar16 = UnityEngine_Transform.get_parent(pUVar16);
				if (this._lh_5__15 == null) goto code_r0x02966558;
				pUVar17 = UnityEngine_Component.get_transform(this._lh_5__15);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(pUVar16,pUVar17);
			}
			else {
		code_r0x02964240:
				bVar6 = false;
			}
			if (this._gv_5__12 == null) goto code_r0x02966558;
			if (this._gv_5__12._Settles_k__BackingField == this._s0_5__19 + 1) {
				fVar71 = (this._p2_5__18).x;
				fVar74 = (this._p2_5__18).y;
				fVar77 = (this._p2_5__18).z;
				fVar71 = fVar63 - fVar71;
				fVar74 = fVar70 - fVar74;
				fVar77 = fVar69 - fVar77;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = SQRT(fVar71 * fVar71 + fVar74 * fVar74 + fVar77 * fVar77) < 0.002;
			}
			else {
				bVar5 = false;
			}
			if ((bVar5 & bVar6) == 0) {
				bVar5 = false;
			}
			else {
				if (this._gv_5__12 == null) goto code_r0x02966558;
				bVar5 = this._gv_5__12.dropping == false;
			}
			fVar71 = (this._p2_5__18).x;
			fVar77 = (this._p2_5__18).y;
			fVar74 = (this._p2_5__18).z;
			fVar63 = fVar63 - fVar71;
			fVar70 = fVar70 - fVar77;
			fVar69 = fVar69 - fVar74;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uStack_120 = CONCAT44(uStack_120._4_4_, SQRT(fVar63 * fVar63 + fVar70 * fVar70 + fVar69 * fVar69) * 1000.0);
			pIVar19 = func_0x02600b74(float_TypeInfo,&uStack_120);
			fStack_110 = (float)CONCAT31(fStack_110._1_3_,bVar6);
			pIVar20 = func_0x02600b74(bool_TypeInfo,&fStack_110);
			pMVar36 = 0x0;
			pSVar21 = System_String.Format("4 final pose locked: the head stays exactly where it fell (moved {0:F1} mm, still loose {1}), never back on the neck",pIVar19,pIVar20);
			if (__this_05 == null) goto code_r0x02966558;
			Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,bVar5,pSVar21,pMVar36);
			pUVar49 = this._standIn_5__13;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar49,null);
			if (bVar6) {
				pUVar49 = this._standIn_5__13;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar49);
			}
			fVar63 = UnityEngine_Time.get_time();
			this._ws_5__14 = fVar63 + 20.0;
			goto code_r0x02964634;
		case 0xb:
			this.__1__state = -1;
		code_r0x02964634:
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar40 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (pWVar40 == null) goto code_r0x02966558;
			if ((pWVar40._LocalDead_k__BackingField != false) && (fVar63 = UnityEngine_Time.get_time(), fVar63 < this._ws_5__14)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar8 = 0xb;
				goto code_r0x02964c24;
			}
			this._lh_5__15 = 0x0;
			func_0x026009b8(&this._lh_5__15,0);
			(this._p2_5__18).z = 0.0;
			(this._p2_5__18).x = 0.0;
			(this._p2_5__18).y = 0.0;
			(this._p1_5__17).y = 0.0;
			(this._p1_5__17).z = 0.0;
			*(undefined8 *)&(this._start_5__16).z = 0;
			(this._start_5__16).x = 0.0;
			(this._start_5__16).y = 0.0;
			pMVar36 = extraout_x1_03;
			goto code_r0x029658b8;
		}
		if (this._wm_5__3 != null) {
			Wardraft_Combat_WoundMarks.Clear(this._wm_5__3);
			pWVar50 = this._wm_5__3;
			iVar8 = 0x1e;
			do {
				pUVar16 = this._chest_5__6;
				if (pUVar16 == null) goto code_r0x02966558;
				UVar81 = UnityEngine_Transform.get_position(pUVar16);
				UVar80.x = UVar81.x + (this._fwd_5__7).x * 0.12;
				UVar80.y = UVar81.y + (this._fwd_5__7).y * 0.12;
				UVar80.z = UVar81.z + (this._fwd_5__7).z * 0.12;
				UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar16,UVar80);
				if ((this._chest_5__6 == null) || (UVar80 = UnityEngine_Transform.InverseTransformDirection(this._chest_5__6,this._fwd_5__7), pWVar50 == null)) goto code_r0x02966558;
				worldDir_01.y = -(this._fwd_5__7).y;
				worldDir_01.x = -(this._fwd_5__7).x;
				worldDir_01.z = -(this._fwd_5__7).z;
				Wardraft_Combat_WoundMarks.Add(pWVar50,pUVar16,UVar81,UVar80,2,worldDir_01,false);
				pWVar50 = this._wm_5__3;
				iVar8 = iVar8 + -1;
			} while (iVar8 != 0);
			if (pWVar50 != null) {
				iVar8 = pWVar50.count;
				uStack_120 = CONCAT44(uStack_120._4_4_,8);
				pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_120);
				if (this._wm_5__3 != null) {
					fStack_110 = (float)this._wm_5__3.count;
					pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_110);
					pMVar36 = 0x0;
					pSVar21 = System_String.Format("5 wound marks capped at {0} after 30 hits ({1})",pIVar19,pIVar20);
					if (__this_05 != null) {
						Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,iVar8 == 8,pSVar21,pMVar36);
						if (this._wm_5__3 != null) {
							Wardraft_Combat_WoundMarks.Clear(this._wm_5__3);
							fVar63 = UnityEngine_Time.get_time();
							this._wp_5__11 = fVar63 + 12.0;
		code_r0x02964b04:
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar40 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
							if (pWVar40 != null) {
								bVar6 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar40);
								if ((!bVar6) || (fVar63 = UnityEngine_Time.get_time(), this._wp_5__11 <= fVar63)) {
									if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar40 = Wardraft_Combat_CombatNetwork. _Main_k__BackingField;
									if (pWVar40 == null) goto code_r0x02966558;
									Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar40,500);
									pIVar19 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar19,0.3);
									this.__2__current = pIVar19;
									func_0x026009b8(&this.__2__current,pIVar19);
									iVar8 = 5;
								}
								else {
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar8 = 4;
								}
		code_r0x02964c24:
								this.__1__state = iVar8;
								return true;
							}
						}
					}
				}
			}
		}
		code_r0x02966558:
		ThrowNullReferenceException();
		while( true ) {
			uVar57 = uVar57 - 1;
			piVar42 = piVar42 + 4;
			if (uVar57 == 0) break;
		code_r0x02965424:
			if (*(System_IDisposable_c **)(piVar42 + -2) == System_IDisposable_TypeInfo) {
				puVar27 = (undefined8 *)(lVar25 + (long)*piVar42 * 0x10 + 0x138);
				goto code_r0x02965920;
			}
		}
		code_r0x0296543c:
		puVar27 = (undefined8 *)func_0x025e35b8(plVar26,System_IDisposable_TypeInfo,0);
		code_r0x02965920:
		(*(code *)*puVar27)(plVar26,puVar27[1]);
		code_r0x0296592c:
		if (lVar14 == 0) goto code_r0x02966558;
		if (*(uint *)(lVar14 + 0x18) < 5) goto code_r0x0296655c;
		if ((*(float *)(lVar14 + 0x24) <= *(float *)(lVar14 + 0x30)) || (*(float *)(lVar14 + 0x28) <= *(float *)(lVar14 + 0x24))) {
			bVar6 = false;
		}
		else {
			bVar6 = *(float *)(lVar14 + 0x28) < *(float *)(lVar14 + 0x2c);
		}
		pSVar13 = func_0x02600adc(object___TypeInfo,4);
		if (*(uint *)(lVar14 + 0x18) < 5) goto code_r0x0296655c;
		uStack_120 = CONCAT44(uStack_120._4_4_,*(float *)(lVar14 + 0x30) * 100.0);
		pIVar19 = func_0x02600b74(float_TypeInfo,&uStack_120);
		if (pSVar13 == null) goto code_r0x02966558;
		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02966570;
		if ((int)pSVar13.Length == 0) goto code_r0x0296655c;
		pSVar13[0] = pIVar19;
		func_0x026009b8(pSVar13.m_Items,pIVar19);
		if (*(uint *)(lVar14 + 0x18) < 2) goto code_r0x0296655c;
		fStack_110 = *(float *)(lVar14 + 0x24) * 100.0;
		pIVar19 = func_0x02600b74(float_TypeInfo,&fStack_110);
		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02966570;
		if ((uint)pSVar13.Length < 2) goto code_r0x0296655c;
		pSVar13[1] = pIVar19;
		func_0x026009b8(pSVar13.m_Items + 1,pIVar19);
		if (*(uint *)(lVar14 + 0x18) < 3) goto code_r0x0296655c;
		fStack_114 = *(float *)(lVar14 + 0x28) * 100.0;
		pIVar19 = func_0x02600b74(float_TypeInfo,&fStack_114);
		if ((pIVar19 != null) && (lVar25 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar25 == 0)) goto code_r0x02966570;
		if ((uint)pSVar13.Length < 3) goto code_r0x0296655c;
		pSVar13[2] = pIVar19;
		func_0x026009b8(pSVar13.m_Items + 2,pIVar19);
		if (*(uint *)(lVar14 + 0x18) < 4) goto code_r0x0296655c;
		fStack_118 = *(float *)(lVar14 + 0x2c) * 100.0;
		pIVar19 = func_0x02600b74(float_TypeInfo,&fStack_118);
		if ((pIVar19 != null) && (lVar14 = func_0x02600b70(pIVar19,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02966570;
		if ((uint)pSVar13.Length < 4) goto code_r0x0296655c;
		pSVar13[3] = pIVar19;
		func_0x026009b8(pSVar13.m_Items + 3,pIVar19);
		pSVar21 = System_String.Format("1 sizes per weapon: pellet {0:F1} < pistol {1:F1} < rifle {2:F1} < big {3:F1} cm",pSVar13);
		if (__this_05 == null) goto code_r0x02966558;
		Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,bVar6,pSVar21,in_x3);
		pSVar13 = UnityEngine_Resources.FindObjectsOfTypeAll<object>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<GunData>__);
		if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
		}
		pSVar56 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_0;
		if (pSVar56 == null) {
			if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
			}
			pWVar58 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9;
			pSVar56 = func_0x02600c80(System_Func<GunData,_bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_bool>.ctor(pSVar56,pWVar58, (longlong)Method_Wardraft_Dev_GoreUpgradeSelfTest_<>c_<Test>b__16_0__, 0x0);
			ppSVar31 = &Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_0;
			*ppSVar31 = pSVar56;
			func_0x026009b8(ppSVar31,pSVar56);
		}
		pWVar32 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar13, pSVar56, Method_System_Linq_Enumerable_FirstOrDefault<GunData>__);
		if ((Wardraft_Combat_WoundMarks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_WoundMarks_TypeInfo);
		}
		bVar7 = Wardraft_Combat_WoundMarks.KindOf(pWVar32);
		if (bVar7 == 4) {
			pSVar13 = UnityEngine_Resources.FindObjectsOfTypeAll<object>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<GunData>__);
			if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
			}
			pSVar56 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_1;
			if (pSVar56 == null) {
				if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
				}
				pWVar58 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9;
				pSVar56 = func_0x02600c80(System_Func<GunData,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar56,pWVar58, (longlong)Method_Wardraft_Dev_GoreUpgradeSelfTest_<>c_<Test>b__16_1__, 0x0);
				ppSVar31 = &Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_1;
				*ppSVar31 = pSVar56;
				func_0x026009b8(ppSVar31,pSVar56);
			}
			pWVar32 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar13, pSVar56,  Method_System_Linq_Enumerable_FirstOrDefault<GunData>__);
			if ((Wardraft_Combat_WoundMarks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_WoundMarks_TypeInfo);
			}
			bVar7 = Wardraft_Combat_WoundMarks.KindOf(pWVar32);
			if (bVar7 != 3) goto code_r0x02965de8;
			pSVar13 = UnityEngine_Resources.FindObjectsOfTypeAll<object>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<GunData>__);
			if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
			}
			pSVar56 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_2;
			if (pSVar56 == null) {
				if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
				}
				pWVar58 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9;
				pSVar56 = func_0x02600c80(System_Func<GunData,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar56,pWVar58, (longlong)Method_Wardraft_Dev_GoreUpgradeSelfTest_<>c_<Test>b__16_2__, 0x0);
				ppSVar31 = &Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_2;
				*ppSVar31 = pSVar56;
				func_0x026009b8(ppSVar31,pSVar56);
			}
			pWVar32 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar13, pSVar56,  Method_System_Linq_Enumerable_FirstOrDefault<GunData>__);
			if ((Wardraft_Combat_WoundMarks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_WoundMarks_TypeInfo);
			}
			bVar7 = Wardraft_Combat_WoundMarks.KindOf(pWVar32);
			bVar6 = bVar7 == 1;
		}
		else {
		code_r0x02965de8:
			bVar6 = false;
		}
		Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,bVar6,"1 the weapon -> wound kind table (shotgun pellets, Osprey big, pistol small)",in_x3);
		if (*ppWVar47 == null) goto code_r0x02966558;
		Wardraft_Combat_WoundMarks.Clear(*ppWVar47);
		uStack_b0 = 0;
		pIStack_c8 = 0x0;
		uStack_d0 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_e8 = 0;
		fStack_e4 = 0.0;
		fStack_f0 = 0.0;
		uStack_ec = 0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		uStack_f8 = 0;
		pIStack_100 = 0x0;
		if (*ppWVar59 == null) goto code_r0x02966558;
		pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar59,true,  Method_UnityEngine_Component_GetComponentsInChildren<Hitbox>__);
		if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
		}
		__this_04 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_3;
		if (__this_04 == null) {
			if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
			}
			pWVar58 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9;
			__this_04 = func_0x02600c80(System_Func<Hitbox,_bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_bool>.ctor(__this_04,pWVar58, (longlong)Method_Wardraft_Dev_GoreUpgradeSelfTest_<>c_<Test>b__16_3__, 0x0);
			ppSVar33 = &Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_3;
			*ppSVar33 = __this_04;
			func_0x026009b8(ppSVar33,__this_04);
		}
		pIVar19 = System_Linq_Enumerable.FirstOrDefault<object>(pSVar13, __this_04, Method_System_Linq_Enumerable_FirstOrDefault<Hitbox>__);
		if (pIVar19 == null) {
			if (*ppWVar59 == null) goto code_r0x02966558;
			pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar59,true,  Method_UnityEngine_Component_GetComponentsInChildren<Hitbox>__);
			pIVar19 = System_Linq_Enumerable.First<object>(pSVar13, Method_System_Linq_Enumerable_First<Hitbox>__);
		}
		pIStack_100 = pIVar19;
		func_0x026009b8(&pIStack_100);
		if (*ppUVar44 == null) goto code_r0x02966558;
		UVar81 = UnityEngine_Transform.get_position(*ppUVar44);
		uVar67 = (this._fwd_5__7).x;
		uVar68 = (this._fwd_5__7).y;
		fVar63 = (this._fwd_5__7).z;
		uStack_f8 = CONCAT44(UVar81.y + (float)uVar68 * 0.12,UVar81.x + (float)uVar67 * 0.12);
		fStack_f0 = UVar81.z + fVar63 * 0.12;
		uVar37 = (this._fwd_5__7).x;
		uVar41 = (this._fwd_5__7).y;
		fStack_e4 = (this._fwd_5__7).z;
		uStack_e0 = CONCAT44(-(float)uVar68,-(float)uVar67);
		uStack_d8 = CONCAT44(uStack_d8._4_4_,-fVar63);
		uStack_ec = uVar37;
		uStack_e8 = uVar41;
		pSVar13 = UnityEngine_Resources.FindObjectsOfTypeAll<object>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<GunData>__);
		if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
		}
		pSVar56 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_4;
		if (pSVar56 == null) {
			if ((Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_<>c_TypeInfo);
			}
			pWVar58 = Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9;
			pSVar56 = func_0x02600c80(System_Func<GunData,_bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_bool>.ctor(pSVar56,pWVar58, (longlong)Method_Wardraft_Dev_GoreUpgradeSelfTest_<>c_<Test>b__16_4__, 0x0);
			ppSVar31 = &Wardraft_Dev_GoreUpgradeSelfTest_<>c.__9__16_4;
			*ppSVar31 = pSVar56;
			func_0x026009b8(ppSVar31,pSVar56);
		}
		pIStack_c8 = System_Linq_Enumerable.FirstOrDefault<object>(pSVar13, pSVar56,  Method_System_Linq_Enumerable_FirstOrDefault<GunData>__);
		func_0x026009b8(&pIStack_c8,pIStack_c8);
		hit = &this._h_5__8;
		func_0x05699ae0(hit,&pIStack_100,0x58);
		func_0x026009b8(hit,0);
		if (this._me_5__2 == null) goto code_r0x02966558;
		Wardraft_Combat_PlayerCombatState.LocalPreviewHit(this._me_5__2,hit);
		if (*ppWVar47 == null) goto code_r0x02966558;
		iVar8 = (*ppWVar47).count;
		uStack_120 = CONCAT44(uStack_120._4_4_,iVar8);
		pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_120);
		pSVar21 = System_String.Format("2 the attacker's own hit: the wound is there on THIS frame ({0} mark)",pIVar19);
		Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,iVar8 == 1,pSVar21,in_x3);
		if (*ppWVar55 == null) goto code_r0x02966558;
		pWVar40 = (*ppWVar55)._Network_k__BackingField;
		if (pWVar40 == null) {
			iVar8 = 0;
		}
		else {
			iVar8 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar40);
		}
		if (this._chest_5__6 == null) goto code_r0x02966558;
		UVar81 = UnityEngine_Transform.InverseTransformPoint(this._chest_5__6,(this._h_5__8).point);
		pWVar11 = this._me_5__2;
		if ((pWVar11 == null) || (*ppUVar44 == null)) goto code_r0x02966558;
		iVar4 = pWVar11._Health_k__BackingField;
		UVar80 = UnityEngine_Transform.InverseTransformDirection(*ppUVar44,this._fwd_5__7);
		fVar63 = (this._fwd_5__7).x;
		fVar70 = (this._fwd_5__7).y;
		fVar69 = (this._fwd_5__7).z;
		pWVar32 = (this._h_5__8).gun;
		if ((Wardraft_Combat_WoundMarks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = Wardraft_Combat_WoundMarks.KindOf(pWVar32);
		pMVar36 = 0x0;
		shotDirection.y = -fVar70;
		shotDirection.x = -fVar63;
		shotDirection.z = -fVar69;
		Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar11,iVar4,iVar8,0,1,UVar81,UVar80,false,shotDirection,0, (UnityEngine_Vector3_o)ZEXT812(0),bVar7);
		if (*ppWVar47 == null) goto code_r0x02966558;
		iVar4 = (*ppWVar47).count;
		uStack_120 = CONCAT44(uStack_120._4_4_,iVar4);
		pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_120);
		pSVar21 = System_String.Format("2 the victim's confirmation of our own hit adds no second wound ({0} mark)",pIVar19);
		Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,iVar4 == 1,pSVar21,pMVar36);
		pWVar11 = *ppWVar55;
		if ((pWVar11 == null) || (*ppUVar44 == null)) goto code_r0x02966558;
		iVar4 = pWVar11._Health_k__BackingField;
		UVar80 = UnityEngine_Transform.InverseTransformDirection(*ppUVar44,this._fwd_5__7);
		pMVar36 = 0x0;
		shotDirection_00.y = -(this._fwd_5__7).y;
		shotDirection_00.x = -(this._fwd_5__7).x;
		shotDirection_00.z = -(this._fwd_5__7).z;
		Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar11,iVar4,iVar8 + 0x4d,0,1,UVar81,UVar80,false,shotDirection_00,0, (UnityEngine_Vector3_o)ZEXT812(0),3);
		if (this._wm_5__3 == null) goto code_r0x02966558;
		fVar63 = (float)this._wm_5__3.count;
		fStack_110 = fVar63;
		pIVar19 = func_0x02600b74(int_TypeInfo,&fStack_110);
		pSVar21 = System_String.Format("2 another attacker's confirmed .50 hit is drawn with its kind on every screen ({0} marks)",pIVar19);
		Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,1 < (int)fVar63,pSVar21,pMVar36);
		if (*ppWVar47 == null) goto code_r0x02966558;
		Wardraft_Combat_WoundMarks.Clear(*ppWVar47);
		fStack_114 = (float)((uint)fStack_114 & 0xffff0000);
		System_Nullable<bool>.ctor(&fStack_114,false, Method_System_Nullable<bool>__ctor__);
		Wardraft_Arsenal_GorePackEntitlement.ForceActive = fStack_114._0_2_;
		bVar6 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
		pUVar16 = *ppUVar44;
		if (pUVar16 == null) goto code_r0x02966558;
		pWVar50 = *ppWVar47;
		UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar16,(this._h_5__8).point);
		if ((this._chest_5__6 == null) || (UVar80 = UnityEngine_Transform.InverseTransformDirection(this._chest_5__6,this._fwd_5__7), pWVar50 == null)) goto code_r0x02966558;
		worldDir_03.y = -(this._fwd_5__7).y;
		worldDir_03.x = -(this._fwd_5__7).x;
		worldDir_03.z = -(this._fwd_5__7).z;
		Wardraft_Combat_WoundMarks.Add(pWVar50,pUVar16,UVar81,UVar80,3,worldDir_03,false);
		if (this._wm_5__3 == null) goto code_r0x02966558;
		iVar8 = this._wm_5__3.count;
		fStack_118 = (float)((uint)fStack_118 & 0xffff0000);
		System_Nullable<bool>.ctor(&fStack_118,true, Method_System_Nullable<bool>__ctor__);
		Wardraft_Arsenal_GorePackEntitlement.ForceActive = fStack_118._0_2_;
		uStack_120 = CONCAT44(uStack_120._4_4_,iVar8);
		pIVar19 = func_0x02600b74(int_TypeInfo,&uStack_120);
		fStack_110 = (float)CONCAT31(fStack_110._1_3_,bVar6);
		pIVar20 = func_0x02600b74(bool_TypeInfo,&fStack_110);
		pMVar36 = 0x0;
		pSVar21 = System_String.Format("2 without the Gore Pack a big-gun hit is one plain mark (no exit / spray): {0} (owner on this machine: {1})",pIVar19,pIVar20);
		Wardraft_Dev_GoreUpgradeSelfTest.Check(__this_05,bVar6 || iVar8 == 1,pSVar21,pMVar36);
		if (*ppWVar47 == null) goto code_r0x02966558;
		Wardraft_Combat_WoundMarks.Clear(*ppWVar47);
		iVar8 = 4;
		do {
			pUVar16 = *ppUVar44;
			if (pUVar16 == null) goto code_r0x02966558;
			pWVar50 = *ppWVar47;
			UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar16,(this._h_5__8).point);
			if ((this._chest_5__6 == null) || (UVar80 = UnityEngine_Transform.InverseTransformDirection(this._chest_5__6,this._fwd_5__7), pWVar50 == null)) goto code_r0x02966558;
			worldDir_04.y = -(this._fwd_5__7).y;
			worldDir_04.x = -(this._fwd_5__7).x;
			worldDir_04.z = -(this._fwd_5__7).z;
			Wardraft_Combat_WoundMarks.Add(pWVar50,pUVar16,UVar81,UVar80,4,worldDir_04,false);
			iVar8 = iVar8 + -1;
		} while (iVar8 != 0);
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar8 = 2;
		goto code_r0x02964c24;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GoreUpgradeSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GoreUpgradeSelfTest : MonoBehaviour // TypeDefIndex: 984
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int failures; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreUpgradeSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GoreUpgradeSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreUpgradeSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo.static_fields;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreUpgradeSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreUpgradeSelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreUpgradeSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreUpgradeSelfTest._Running_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_GoreUpgradeSelfTest_StaticFields *pWVar6;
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
				this.failures = this.failures + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GoreUpgradeSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GoreUpgradeSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_GoreUpgradeSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(GoreUpgradeSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GoreUpgradeSelfTest_<Test>d__16_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static float RadiusOfFirst(WoundMarks wm)
	{
		Il2CppType *handle;
		bool bVar1;
		int iVar2;
		System_Type_o *pSVar3;
		System_Reflection_FieldInfo_o *pSVar4;
		System_Array_o *this;
		Il2CppObject *__this_00;
		long *plVar5;
		float *pfVar6;
		MethodInfo *extraout_x1;

		handle = Wardraft_Combat_WoundMarks_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar3 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar3 == null) {
		LAB_02962784:
			ThrowNullReferenceException();
		}
		pSVar4 =  (*(pSVar3.klass.vtable)._87_unknown.methodPtr) (pSVar3,"wounds",0x24,(pSVar3.klass.vtable)._87_unknown.method);
		bVar1 = System_Reflection_FieldInfo.op_Inequality(pSVar4,null);
		if (bVar1) {
			if (pSVar4 == null) goto LAB_02962784;
			this =  (*(pSVar4.klass.vtable)._25_unknown.methodPtr) (pSVar4,wm,(pSVar4.klass.vtable)._25_unknown.method);
			if (this != null) {
				if ((((byte)System_Array_TypeInfo[0x130] <= (byte)*(*(long *)this + 0x130)) && (*(System_Array_c **) (*(long *)(*(long *)this + 200) + (ulong)(byte)System_Array_TypeInfo[0x130] * 8 + -8) == System_Array_TypeInfo)) && (iVar2 = System_Array.get_Length(this), iVar2 != 0)) {
					__this_00 = System_Array.GetValue(this,0);
					if (((__this_00 != null) && (pSVar3 = System_Object.GetType(__this_00), pSVar3 != null)) && ((pSVar4 = System_Type.GetField(pSVar3,"radius"), pSVar4 != 0x0 && (plVar5 = (long *)(*(pSVar4.klass.vtable)._25_unknown.methodPtr) (pSVar4,__this_00,(pSVar4.klass.vtable)._25_unknown.method), plVar5 != (long *)0x0)))) {
						if (*(long *)(*plVar5 + 0x40) == *(long *)(float_TypeInfo + 0x40)) {
							pfVar6 = (float *)func_0x02600b78();
							return *pfVar6;
						}
						ThrowInvalidCastException();
					}
					goto LAB_02962784;
				}
			}
		}
		return 0.0;
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		Wardraft_Dev_GoreUpgradeSelfTest_c *pWVar3;
		System_Text_StringBuilder_o *pSVar4;
		int iStack_24;

		pSVar4 = this.r;
		pSVar2 = "ALL PASSED";
		if (this.failures != 0) {
			iStack_24 = this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar4 != null) {
			System_Text_StringBuilder.AppendLine(pSVar4,pSVar2);
			pSVar4 = this.r;
			if (pSVar4 != null) {
				pSVar2 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GoreUpgradeSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo.static_fields,pSVar2);
				iVar1 = this.failures;
				if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo;
				Wardraft_Dev_GoreUpgradeSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo;
				}
				pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GoreUpgradeSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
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
		Wardraft_Dev_GoreUpgradeSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_GoreUpgradeSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_GoreUpgradeSelfTest_TypeInfo.static_fields;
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

