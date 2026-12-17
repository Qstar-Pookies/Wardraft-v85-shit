// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
internal sealed class GoreSystem.Driver : MonoBehaviour // TypeDefIndex: 1738
{
	// Fields
	private static GoreSystem.Driver instance; // 0x0
	[TupleElementNames(new[] { "p", "at" })]
	private readonly List<ValueTuple<PlayerCombatState, float>> later; // 0x20

	// Methods

	public static GoreSystem.Driver Ensure()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Wardraft_Combat_Gore_GoreSystem_Driver_o *pWVar2;

		pWVar2 = Wardraft_Combat_Gore_GoreSystem_Driver.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[GoreDriver]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			pWVar2 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<GoreSystem_Driver>__);
			Wardraft_Combat_Gore_GoreSystem_Driver.instance = pWVar2;
			func_0x026009b8(Wardraft_Combat_Gore_GoreSystem_Driver_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Combat_Gore_GoreSystem_Driver.instance;
	}

	public void Later(PlayerCombatState p, float at)
	{
		uint uVar1;
		System_ValueTuple_object__float__o value;
		MethodInfo *pMVar2;
		bool bVar3;
		System_ValueTuple_PlayerCombatState__float__array *pSVar4;
		int index;
		System_Collections_Generic_List_ValueTuple_PlayerCombatState__float___o *pSVar5;
		System_ValueTuple_object__float__o SVar6;
		System_ValueTuple_object__float__o SStack_60;

		pSVar5 = this.later;
		if (pSVar5 != null) {
			index = 0;
			do {
				if (pSVar5._size <= index) {
					SStack_60.Item1 = 0x0;
					SStack_60.Item2 = 0.0;
					SStack_60._12_4_ = 0;
					System_ValueTuple<object,_float>.ctor(&SStack_60,p,at, Method_System_ValueTuple<PlayerCombatState,_float>__ctor__);
					pMVar2 = Method_System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>_Add__;
					SVar6.Item2 = SStack_60.Item2;
					SVar6._12_4_ = SStack_60._12_4_;
					SVar6.Item1 = SStack_60.Item1;
					pSVar4 = pSVar5._items;
					pSVar5._version = pSVar5._version + 1;
					if (pSVar4 != null) {
						uVar1 = pSVar5._size;
						if (uVar1 < (uint)pSVar4.Length) {
							pSVar5._size = uVar1 + 1;
							pSVar4[(int)uVar1].Item1 = SStack_60.Item1;
							pSVar4[(int)uVar1].Item2 = SStack_60.Item2;
							*(undefined4 *)&pSVar4[(int)uVar1].field_0xc = SStack_60._12_4_;
							func_0x026009b8(pSVar4.m_Items + (int)uVar1,0);
						}
						else {
							System_Collections_Generic_List<ValueTuple<object,_float>>.AddWithResize(pSVar5,SVar6, *(MethodInfo_346260C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						return;
					}
					break;
				}
				SVar6 = System_Collections_Generic_List<ValueTuple<object,_float>>.get_Item(pSVar5,index,  Method_System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,SVar6._8_8_);
				}
				bVar3 = UnityEngine_Object.op_Equality(SVar6.Item1,p);
				if (bVar3) {
					pSVar5 = this.later;
					SStack_60.Item1 = 0x0;
					SStack_60.Item2 = 0.0;
					SStack_60._12_4_ = 0;
					System_ValueTuple<object,_float>.ctor(&SStack_60,p,at, Method_System_ValueTuple<PlayerCombatState,_float>__ctor__);
					if (pSVar5 != null) {
						value.Item2 = SStack_60.Item2;
						value._12_4_ = SStack_60._12_4_;
						value.Item1 = SStack_60.Item1;
						System_Collections_Generic_List<ValueTuple<object,_float>>.set_Item(pSVar5,index,value,  Method_System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>_set_Item__);
						return;
					}
					break;
				}
				pSVar5 = this.later;
				index = index + 1;
			} while (pSVar5 !=  0x0);
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		int index;
		bool bVar1;
		Wardraft_Combat_PlayerCombatState_o *p;
		float fVar2;
		System_ValueTuple_object__float__o SVar3;

		if (this.later != null) {
			index = this.later._size;
			while( true ) {
				do {
					index = index + -1;
					if (index < 0) {
						return;
					}
					fVar2 = UnityEngine_Time.get_time();
					if (this.later == null) goto LAB_02c4906c;
					SVar3 = System_Collections_Generic_List<ValueTuple<object,_float>>.get_Item(this.later,index,  Method_System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>_get_Item__);
				} while (fVar2 < SVar3.Item2);
				if (this.later == null) break;
				SVar3 = System_Collections_Generic_List<ValueTuple<object,_float>>.get_Item(this.later,index,  Method_System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>_get_Item__);
				p = SVar3.Item1;
				if (this.later == null) break;
				System_Collections_Generic_List<ValueTuple<object,_float>>.RemoveAt(this.later,index,  Method_System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>_RemoveAt__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(p,null);
				if (bVar1) {
					if (p == null) break;
					if (p._IsDead_k__BackingField != false) {
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreSystem.Refresh(p);
					}
				}
			}
		}
		LAB_02c4906c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ValueTuple_PlayerCombatState__float___o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>_TypeInfo,method);
		System_Collections_Generic_List<ValueTuple<object,_float>>.ctor(__this_00,  Method_System_Collections_Generic_List<ValueTuple<PlayerCombatState,_float>>__ctor__);
		this.later = __this_00;
		func_0x026009b8(&this.later,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GoreSystem.<>c // TypeDefIndex: 1739
{
	// Fields
	public static readonly GoreSystem.<>c <>9; // 0x0
	public static Action <>9__37_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreSystem___c_o *this;
		Wardraft_Combat_Gore_GoreSystem___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Combat_Gore_GoreSystem_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Combat_Gore_GoreSystem_<>c.__9 = this;
		pWVar4 = Wardraft_Combat_Gore_GoreSystem_<>c_TypeInfo.static_fields;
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

	internal void <Init>b__37_0()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_00;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_01;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_02;
		Wardraft_Combat_Gore_GoreFx_o *__this_01;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *b;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar3;
		Wardraft_Combat_Gore_GoreFx_Gib_o *pWVar4;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *pWVar5;
		Wardraft_Combat_Gore_GoreFx_PendingDecal_array *pWVar6;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar7;
		bool *pbVar8;
		ulong uVar9;
		UnityEngine_Object_o *x;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar10;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar11;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar12;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar13;
		uint uVar14;
		long lVar15;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar16;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo,method);
		}
		bVar2 = Wardraft_Combat_Gore_GoreFx.get_Exists();
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Combat_Gore_GoreFx.instance;
		pWVar3 = __this_01.decals;
		if (pWVar3 != null) {
			uVar9 = 0;
			lVar15 = 0x68;
			do {
				uVar1 = (uint)pWVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar9) {
					pWVar6 = __this_01.pending;
					if (pWVar6 != null) {
						uVar1 = (uint)pWVar6.Length;
						if ((long)((ulong)uVar1 << 0x20) < 1) goto LAB_02c2e5e8;
						uVar9 = 0;
						pbVar8 = &pWVar6[0].live;
						goto LAB_02c2e5d0;
					}
					break;
				}
				if (uVar1 <= uVar9) goto LAB_02c2e804;
				*(undefined1 *)((long)pWVar3.m_Items + lVar15 + -0x20) = 0;
				Wardraft_Combat_Gore_GoreFx.WriteDecal(__this_01,(int)uVar9,in_x2);
				pWVar3 = __this_01.decals;
				uVar9 = uVar9 + 1;
				lVar15 = lVar15 + 0x4c;
			} while (pWVar3 != null);
		}
		goto LAB_02c2e800;
		while( true ) {
			uVar9 = uVar9 + 1;
			*pbVar8 = false;
			pbVar8 = pbVar8 + 0x38;
			if ((long)(int)uVar1 <= (long)uVar9) break;
		LAB_02c2e5d0:
			if (uVar1 <= uVar9) goto LAB_02c2e804;
		}
		LAB_02c2e5e8:
		x = __this_01.hitDrops;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		__this_00 = (ulong)bVar2;
		if (bVar2) {
			if (__this_01.hitDrops == null) goto LAB_02c2e800;
			UnityEngine_ParticleSystem.Clear(__this_01.hitDrops,true);
			if (__this_01.hitPuff == null) goto LAB_02c2e800;
			method_00 = 0x0;
			UnityEngine_ParticleSystem.Clear(__this_01.hitPuff,true);
			__this_00 = extraout_x0;
		}
		pWVar10 = __this_01.gibs;
		__this_01.decalsDirty = true;
		if (pWVar10 != null) {
			uVar1 = (uint)pWVar10.Length;
			if (0 < (int)uVar1) {
				uVar14 = 0;
				do {
					if (uVar1 <= uVar14) goto LAB_02c2e804;
					pWVar4 = pWVar10[(int)uVar14];
					if (pWVar4 == null) goto LAB_02c2e800;
					pWVar4.live = false;
					if (pWVar4.go == null) goto LAB_02c2e800;
					method_00 = 0x0;
					UnityEngine_GameObject.SetActive(pWVar4.go,false);
					uVar1 = (uint)pWVar10.Length;
					uVar14 = uVar14 + 1;
					__this_00 = extraout_x0_00;
				} while ((int)uVar14 < (int)uVar1);
			}
			pWVar11 = __this_01.bursts;
			if (pWVar11 != null) {
				uVar1 = (uint)pWVar11.Length;
				if (0 < (int)uVar1) {
					uVar14 = 0;
					do {
						if (uVar1 <= uVar14) goto LAB_02c2e804;
						pWVar16 = pWVar11[(int)uVar14];
						if ((pWVar16 == null) || (pWVar16.mist == null)) goto LAB_02c2e800;
						UnityEngine_ParticleSystem.Stop(pWVar16.mist,true,0);
						if (pWVar16.drops == null) goto LAB_02c2e800;
						UnityEngine_ParticleSystem.Stop(pWVar16.drops,true,0);
						if (pWVar16.spray == null) goto LAB_02c2e800;
						method_00 = 0x0;
						UnityEngine_ParticleSystem.Stop(pWVar16.spray,true,0);
						uVar1 = (uint)pWVar11.Length;
						uVar14 = uVar14 + 1;
						__this_00 = extraout_x0_01;
					} while ((int)uVar14 < (int)uVar1);
				}
				pWVar12 = __this_01.bleeders;
				if (pWVar12 != null) {
					uVar1 = (uint)pWVar12.Length;
					if (0 < (int)uVar1) {
						uVar14 = 0;
						do {
							if (uVar1 <= uVar14) goto LAB_02c2e804;
							b = pWVar12[(int)uVar14];
							if (b == null) goto LAB_02c2e800;
							if (b.live != false) {
								Wardraft_Combat_Gore_GoreFx.StopBleeder(__this_00,b,method_00);
								__this_00 = extraout_x0_02;
							}
							uVar1 = (uint)pWVar12.Length;
							uVar14 = uVar14 + 1;
						} while ((int)uVar14 < (int)uVar1);
					}
					pWVar13 = __this_01.stuck;
					if (pWVar13 != null) {
						uVar1 = (uint)pWVar13.Length;
						if (0 < (int)uVar1) {
							uVar14 = 0;
							do {
								if (uVar1 <= uVar14) goto LAB_02c2e804;
								pWVar5 = pWVar13[(int)uVar14];
								if (pWVar5 == null) goto LAB_02c2e800;
								pWVar5.live = false;
								if (pWVar5.go == null) goto LAB_02c2e800;
								UnityEngine_GameObject.SetActive(pWVar5.go,false);
								uVar1 = (uint)pWVar13.Length;
								uVar14 = uVar14 + 1;
							} while ((int)uVar14 < (int)uVar1);
						}
						pWVar7 = __this_01.pools;
						if (pWVar7 != null) {
							uVar1 = (uint)pWVar7.Length;
							if (0 < (long)((ulong)uVar1 << 0x20)) {
								uVar9 = 0;
								pbVar8 = &pWVar7[0].live;
								do {
									if (uVar1 <= uVar9) {
		LAB_02c2e804:
										ThrowIndexOutOfRangeException();
									}
									uVar9 = uVar9 + 1;
									*pbVar8 = false;
									pbVar8 = pbVar8 + 0x38;
								} while ((long)uVar9 < (long)(int)uVar1);
							}
							return;
						}
					}
				}
			}
		}
		LAB_02c2e800:
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Combat.Gore
public static class GoreSystem // TypeDefIndex: 1740
{
	// Fields
	public static int Changes; // 0x0
	public static int Predictions; // 0x4
	public static int Undone; // 0x8
	public static int CorpseHitsSent; // 0xC
	public static int CorpseHitsReceived; // 0x10
	public static int LastChangeFrame; // 0x14
	[TupleElementNames(new[] { "frame", "ms", "mask", "shared" })]
	public static readonly Dictionary<int, ValueTuple<int, double, ulong, int>> LastChange; // 0x18
	public static int SilentSyncs; // 0x20
	public static int CorpseReactions; // 0x24
	[TupleElementNames(new[] { "hit", "at" })]
	private static readonly Dictionary<int, ValueTuple<GoreHit, float>> lastHit; // 0x28
	public static int CraterBleeds; // 0x30
	private static bool hooked; // 0x34
	public static bool DisplayNeedsFx; // 0x35
	private static readonly HashSet<int> bodiesShowing; // 0x38
	private static readonly Dictionary<int, float> confirmed; // 0x40
	public static int VictimFlashes; // 0x48
	private static bool halfFaceHooked; // 0x4C

	// Properties
	public static bool Active { get; }

	// Methods

	public static bool get_Active()
	{
		System_Nullable_bool__o SVar1;
		bool bVar2;
		int iVar3;
		MethodInfo *method_00;

		method_00 = 0x0;
		SVar1 = Wardraft_Arsenal_GorePackEntitlement.ForceActive;
		if (((ushort)SVar1 & 0xff) == 0) {
			bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Owned(method_00);
			if (bVar2) {
				iVar3 = UnityEngine_PlayerPrefs.GetInt("wd_gore_on",1);
				return iVar3 == 1;
			}
			bVar2 = false;
		}
		else {
			bVar2 = 0xff < (ushort)SVar1;
		}
		return bVar2;
	}

	internal static Transform HeadBoneOf(PlayerCombatState p)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_array *pUVar2;
		Wardraft_Combat_PlayerHitboxes_o *pWVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(p,null);
		if (!bVar1) {
			return 0x0;
		}
		if (p != null) {
			pWVar3 = p.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (!bVar1) {
				return 0x0;
			}
			pWVar3 = p.hitboxes;
			if (pWVar3 != null) {
				pUVar2 = pWVar3.bones;
				if (pUVar2 == null) {
					ThrowNullReferenceException(pWVar3,0,0);
				}
				return pUVar2[0];
			}
		}
		ThrowNullReferenceException();
	}

	public static GoreHit BulletHit(PlayerCombatState victim, Vector3 point, Vector3 dir, GunData gun, float distance)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		byte bVar9;
		UnityEngine_Transform_o *this;
		Wardraft_Combat_Gore_GoreHit_o WVar10;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		MethodInfo *pMVar12;
		Wardraft_Weapons_GunData_o *extraout_x1;
		Wardraft_Weapons_GunData_o *extraout_x1_00;
		Wardraft_Weapons_GunData_o *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 uVar13;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		undefined8 extraout_x1_05;
		undefined8 extraout_x1_06;
		UnityEngine_Vector3_StaticFields *pUVar14;
		float fVar15;
		double extraout_d0;
		double dVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		double dStack_88;
		Wardraft_Combat_Gore_GoreHit_o WVar11;

		method_00 = gun;
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		this = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(victim,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (bVar2) {
			WVar10.kind = 0;
			WVar10.energy = 0;
			WVar10.px = 0;
			WVar10.py = 0;
			WVar10.pz = 0;
			WVar10.dx = 0;
			WVar10.dy = 0;
			WVar10.dz = 0;
			return WVar10;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar2) {
			WVar11.kind = 0;
			WVar11.energy = 0;
			WVar11.px = 0;
			WVar11.py = 0;
			WVar11.pz = 0;
			WVar11.dx = 0;
			WVar11.dy = 0;
			WVar11.dz = 0;
			return WVar11;
		}
		s = Wardraft_Combat_Gore_GoreSettings.Get();
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
		}
		fVar15 = Wardraft_Combat_Gore_HeadGore.GunEnergy(gun,distance,s);
		pMVar12 = extraout_x1_01;
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar12 = extraout_x1_02;
		}
		bVar3 = Wardraft_Combat_Gore_GoreSystem.KindOf(gun,pMVar12);
		UVar21 = UnityEngine_Transform.InverseTransformPoint(this,point);
		UVar22 = UnityEngine_Transform.InverseTransformDirection(this,dir);
		fVar17 = UVar22.z;
		fVar18 = UVar22.y;
		fVar20 = UVar22.x;
		uVar13 = 0;
		fVar19 = fVar17 * fVar17 + fVar20 * fVar20 + fVar18 * fVar18;
		if (fVar19 <= 1e-08) {
			pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar20 = (pUVar14.forwardVector).x;
			fVar18 = (pUVar14.forwardVector).y;
			fVar17 = (pUVar14.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar13 = extraout_x1_04;
			}
			fVar19 = SQRT(fVar19);
			if (fVar19 <= 1e-05) {
				pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar14.zeroVector).x;
				fVar18 = (pUVar14.zeroVector).y;
				fVar17 = (pUVar14.zeroVector).z;
			}
			else {
				fVar20 = fVar20 / fVar19;
				fVar18 = fVar18 / fVar19;
				fVar17 = fVar17 / fVar19;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar16 = (double)fVar15;
		pMVar12 = func_0x05699b50(dVar16,&dStack_88);
		if (0.0 <= fVar15) {
			if (extraout_d0 != 0.5) {
				dStack_88 = (double)(long)(dVar16 + 0.5);
				goto LAB_02c4a4f0;
			}
			dVar16 = 1.0;
		}
		else {
			if (extraout_d0 != -0.5) {
				dStack_88 = (double)(long)(dVar16 + -0.5);
				goto LAB_02c4a4f0;
			}
			dVar16 = -1.0;
		}
		if (((long)dStack_88 & 1U) != 0) {
			dStack_88 = dStack_88 + dVar16;
		}
		LAB_02c4a4f0:
		uVar1 = 0x80000000;
		if (dStack_88 != INFINITY) {
			uVar1 = (int)dStack_88;
		}
		if (0xfe < (int)uVar1) {
			uVar1 = 0xff;
		}
		bVar4 = Wardraft_Combat_Gore_GoreHit.Q(UVar21.x / 0.002,pMVar12);
		bVar5 = Wardraft_Combat_Gore_GoreHit.Q(UVar21.y / 0.002,(ulong)bVar4);
		bVar6 = Wardraft_Combat_Gore_GoreHit.Q(UVar21.z / 0.002,(ulong)bVar5);
		bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar20 * 127.0,(ulong)bVar6);
		bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar18 * 127.0,(ulong)bVar7);
		bVar9 = Wardraft_Combat_Gore_GoreHit.Q(fVar17 * 127.0,(ulong)bVar8);
		return (Wardraft_Combat_Gore_GoreHit_o) ((ulong)bVar3 | (long)(ulong)bVar4 << 0x10 | (long)(ulong)bVar5 << 0x18 | (long)(ulong)bVar6 << 0x20 | (long)(ulong)bVar7 << 0x28 | (long)(ulong)bVar8 << 0x30 | (ulong)bVar9 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
	}

	public static GoreKind KindOf(GunData gun)
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(gun,null);
		if (bVar1) {
			bVar2 = 6;
			if (gun.pelletsPerShot < 2) {
				bVar2 = 1;
			}
		}
		else {
			bVar2 = 1;
		}
		return bVar2;
	}

	public static GoreHit BulletHitOnFrame(Transform head, Vector3 point, Vector3 dir, float energy)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		Wardraft_Combat_Gore_GoreHit_o WVar9;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		undefined8 uVar10;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		UnityEngine_Vector3_StaticFields *pUVar11;
		double extraout_d0;
		double dVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		double dStack_88;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreSystem_TypeInfo,method);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(head,null);
		if (bVar2) {
			WVar9.kind = 0;
			WVar9.energy = 0;
			WVar9.px = 0;
			WVar9.py = 0;
			WVar9.pz = 0;
			WVar9.dx = 0;
			WVar9.dy = 0;
			WVar9.dz = 0;
			return WVar9;
		}
		UVar17 = UnityEngine_Transform.InverseTransformPoint(head,point);
		UVar18 = UnityEngine_Transform.InverseTransformDirection(head,dir);
		fVar13 = UVar18.z;
		fVar14 = UVar18.y;
		fVar16 = UVar18.x;
		uVar10 = 0;
		fVar15 = fVar13 * fVar13 + fVar16 * fVar16 + fVar14 * fVar14;
		if (fVar15 <= 1e-08) {
			pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar16 = (pUVar11.forwardVector).x;
			fVar14 = (pUVar11.forwardVector).y;
			fVar13 = (pUVar11.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar10 = extraout_x1_01;
			}
			fVar15 = SQRT(fVar15);
			if (fVar15 <= 1e-05) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar16 = (pUVar11.zeroVector).x;
				fVar14 = (pUVar11.zeroVector).y;
				fVar13 = (pUVar11.zeroVector).z;
			}
			else {
				fVar16 = fVar16 / fVar15;
				fVar14 = fVar14 / fVar15;
				fVar13 = fVar13 / fVar15;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar12 = (double)energy;
		method_00 = func_0x05699b50(dVar12,&dStack_88);
		if (0.0 <= energy) {
			if (extraout_d0 != 0.5) {
				dStack_88 = (double)(long)(dVar12 + 0.5);
				goto LAB_02c4a4f0;
			}
			dVar12 = 1.0;
		}
		else {
			if (extraout_d0 != -0.5) {
				dStack_88 = (double)(long)(dVar12 + -0.5);
				goto LAB_02c4a4f0;
			}
			dVar12 = -1.0;
		}
		if (((long)dStack_88 & 1U) != 0) {
			dStack_88 = dStack_88 + dVar12;
		}
		LAB_02c4a4f0:
		uVar1 = 0x80000000;
		if (dStack_88 != INFINITY) {
			uVar1 = (int)dStack_88;
		}
		if (0xfe < (int)uVar1) {
			uVar1 = 0xff;
		}
		bVar3 = Wardraft_Combat_Gore_GoreHit.Q(UVar17.x / 0.002,method_00);
		bVar4 = Wardraft_Combat_Gore_GoreHit.Q(UVar17.y / 0.002,(ulong)bVar3);
		bVar5 = Wardraft_Combat_Gore_GoreHit.Q(UVar17.z / 0.002,(ulong)bVar4);
		bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar16 * 127.0,(ulong)bVar5);
		bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar14 * 127.0,(ulong)bVar6);
		bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar13 * 127.0,(ulong)bVar7);
		return (Wardraft_Combat_Gore_GoreHit_o) ((long)(ulong)bVar3 << 0x10 | 1U | (long)(ulong)bVar4 << 0x18 | (long)(ulong)bVar5 << 0x20 | (long)(ulong)bVar6 << 0x28 | (long)(ulong)bVar7 << 0x30 | (ulong)bVar8 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
	}

	public static GoreHit BulletHitOnFrame(Transform head, Vector3 point, Vector3 dir, float energy, GoreKind kind)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		Wardraft_Combat_Gore_GoreHit_o WVar9;
		MethodInfo *method_00;
		undefined8 uVar10;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		UnityEngine_Vector3_StaticFields *pUVar11;
		double extraout_d0;
		double dVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		double dStack_88;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(head,null);
		if (bVar2) {
			WVar9.kind = 0;
			WVar9.energy = 0;
			WVar9.px = 0;
			WVar9.py = 0;
			WVar9.pz = 0;
			WVar9.dx = 0;
			WVar9.dy = 0;
			WVar9.dz = 0;
			return WVar9;
		}
		UVar17 = UnityEngine_Transform.InverseTransformPoint(head,point);
		UVar18 = UnityEngine_Transform.InverseTransformDirection(head,dir);
		fVar13 = UVar18.z;
		fVar14 = UVar18.y;
		fVar16 = UVar18.x;
		uVar10 = 0;
		fVar15 = fVar13 * fVar13 + fVar16 * fVar16 + fVar14 * fVar14;
		if (fVar15 <= 1e-08) {
			pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar16 = (pUVar11.forwardVector).x;
			fVar14 = (pUVar11.forwardVector).y;
			fVar13 = (pUVar11.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar10 = extraout_x1_00;
			}
			fVar15 = SQRT(fVar15);
			if (fVar15 <= 1e-05) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar16 = (pUVar11.zeroVector).x;
				fVar14 = (pUVar11.zeroVector).y;
				fVar13 = (pUVar11.zeroVector).z;
			}
			else {
				fVar16 = fVar16 / fVar15;
				fVar14 = fVar14 / fVar15;
				fVar13 = fVar13 / fVar15;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar12 = (double)energy;
		method_00 = func_0x05699b50(dVar12,&dStack_88);
		if (0.0 <= energy) {
			if (extraout_d0 != 0.5) {
				dStack_88 = (double)(long)(dVar12 + 0.5);
				goto LAB_02c4a4f0;
			}
			dVar12 = 1.0;
		}
		else {
			if (extraout_d0 != -0.5) {
				dStack_88 = (double)(long)(dVar12 + -0.5);
				goto LAB_02c4a4f0;
			}
			dVar12 = -1.0;
		}
		if (((long)dStack_88 & 1U) != 0) {
			dStack_88 = dStack_88 + dVar12;
		}
		LAB_02c4a4f0:
		uVar1 = 0x80000000;
		if (dStack_88 != INFINITY) {
			uVar1 = (int)dStack_88;
		}
		if (0xfe < (int)uVar1) {
			uVar1 = 0xff;
		}
		bVar3 = Wardraft_Combat_Gore_GoreHit.Q(UVar17.x / 0.002,method_00);
		bVar4 = Wardraft_Combat_Gore_GoreHit.Q(UVar17.y / 0.002,(ulong)bVar3);
		bVar5 = Wardraft_Combat_Gore_GoreHit.Q(UVar17.z / 0.002,(ulong)bVar4);
		bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar16 * 127.0,(ulong)bVar5);
		bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar14 * 127.0,(ulong)bVar6);
		bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar13 * 127.0,(ulong)bVar7);
		return (Wardraft_Combat_Gore_GoreHit_o) ((ulong)kind | (long)(ulong)bVar3 << 0x10 | (long)(ulong)bVar4 << 0x18 | (long)(ulong)bVar5 << 0x20 | (long)(ulong)bVar6 << 0x28 | (long)(ulong)bVar7 << 0x30 | (ulong)bVar8 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
	}

	public static GoreHit StabHit(Transform head, Vector3 point, Vector3 dir)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		Wardraft_Combat_Gore_GoreHit_o WVar9;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar10;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		undefined8 uVar11;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		UnityEngine_Vector3_StaticFields *pUVar12;
		double extraout_d0;
		double dVar13;
		float fVar14;
		int iVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		double dStack_88;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(head,null);
		if (bVar2) {
			WVar9.kind = 0;
			WVar9.energy = 0;
			WVar9.px = 0;
			WVar9.py = 0;
			WVar9.pz = 0;
			WVar9.dx = 0;
			WVar9.dy = 0;
			WVar9.dz = 0;
			return WVar9;
		}
		pWVar10 = Wardraft_Combat_Gore_GoreSettings.Get();
		iVar15 = pWVar10.stabEnergy;
		UVar19 = UnityEngine_Transform.InverseTransformPoint(head,point);
		UVar20 = UnityEngine_Transform.InverseTransformDirection(head,dir);
		fVar14 = UVar20.z;
		fVar16 = UVar20.y;
		fVar18 = UVar20.x;
		uVar11 = 0;
		fVar17 = fVar14 * fVar14 + fVar18 * fVar18 + fVar16 * fVar16;
		if (fVar17 <= 1e-08) {
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar18 = (pUVar12.forwardVector).x;
			fVar16 = (pUVar12.forwardVector).y;
			fVar14 = (pUVar12.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar11 = extraout_x1_01;
			}
			fVar17 = SQRT(fVar17);
			if (fVar17 <= 1e-05) {
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar18 = (pUVar12.zeroVector).x;
				fVar16 = (pUVar12.zeroVector).y;
				fVar14 = (pUVar12.zeroVector).z;
			}
			else {
				fVar18 = fVar18 / fVar17;
				fVar16 = fVar16 / fVar17;
				fVar14 = fVar14 / fVar17;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar13 = (double)iVar15;
		method_00 = func_0x05699b50(dVar13,&dStack_88);
		if (0.0 <= (float)iVar15) {
			if (extraout_d0 != 0.5) {
				dStack_88 = (double)(long)(dVar13 + 0.5);
				goto LAB_02c4a4f0;
			}
			dVar13 = 1.0;
		}
		else {
			if (extraout_d0 != -0.5) {
				dStack_88 = (double)(long)(dVar13 + -0.5);
				goto LAB_02c4a4f0;
			}
			dVar13 = -1.0;
		}
		if (((long)dStack_88 & 1U) != 0) {
			dStack_88 = dStack_88 + dVar13;
		}
		LAB_02c4a4f0:
		uVar1 = 0x80000000;
		if (dStack_88 != INFINITY) {
			uVar1 = (int)dStack_88;
		}
		if (0xfe < (int)uVar1) {
			uVar1 = 0xff;
		}
		bVar3 = Wardraft_Combat_Gore_GoreHit.Q(UVar19.x / 0.002,method_00);
		bVar4 = Wardraft_Combat_Gore_GoreHit.Q(UVar19.y / 0.002,(ulong)bVar3);
		bVar5 = Wardraft_Combat_Gore_GoreHit.Q(UVar19.z / 0.002,(ulong)bVar4);
		bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar18 * 127.0,(ulong)bVar5);
		bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar16 * 127.0,(ulong)bVar6);
		bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar14 * 127.0,(ulong)bVar7);
		return (Wardraft_Combat_Gore_GoreHit_o) ((long)(ulong)bVar3 << 0x10 | 2U | (long)(ulong)bVar4 << 0x18 | (long)(ulong)bVar5 << 0x20 | (long)(ulong)bVar6 << 0x28 | (long)(ulong)bVar7 << 0x30 | (ulong)bVar8 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
	}

	public static GoreHit NeckSliceHit(Transform head, Vector3 point, Vector3 dir)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		Wardraft_Combat_Gore_GoreHit_o WVar9;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		undefined8 uVar10;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		UnityEngine_Vector3_StaticFields *pUVar11;
		double extraout_d0;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		double dStack_88;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(head,null);
		if (!bVar2) {
			if (head != null) {
				UVar16 = UnityEngine_Transform.InverseTransformPoint(head,point);
				UVar17 = UnityEngine_Transform.InverseTransformDirection(head,dir);
				fVar12 = UVar17.z;
				fVar13 = UVar17.y;
				fVar15 = UVar17.x;
				uVar10 = 0;
				fVar14 = fVar12 * fVar12 + fVar15 * fVar15 + fVar13 * fVar13;
				if (fVar14 <= 1e-08) {
					pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar15 = (pUVar11.forwardVector).x;
					fVar13 = (pUVar11.forwardVector).y;
					fVar12 = (pUVar11.forwardVector).z;
				}
				else {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar10 = extraout_x1_01;
					}
					fVar14 = SQRT(fVar14);
					if (fVar14 <= 1e-05) {
						pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar15 = (pUVar11.zeroVector).x;
						fVar13 = (pUVar11.zeroVector).y;
						fVar12 = (pUVar11.zeroVector).z;
					}
					else {
						fVar15 = fVar15 / fVar14;
						fVar13 = fVar13 / fVar14;
						fVar12 = fVar12 / fVar14;
					}
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = func_0x05699b50(0x406fe00000000000,&dStack_88);
				if (extraout_d0 == 0.5) {
					if (((long)dStack_88 & 1U) != 0) {
						dStack_88 = dStack_88 + 1.0;
					}
				}
				else {
					dStack_88 = 1.25986739689518e-321;
				}
				uVar1 = 0x80000000;
				if (dStack_88 != INFINITY) {
					uVar1 = (int)dStack_88;
				}
				if (0xfe < (int)uVar1) {
					uVar1 = 0xff;
				}
				bVar3 = Wardraft_Combat_Gore_GoreHit.Q(UVar16.x / 0.002,method_00);
				bVar4 = Wardraft_Combat_Gore_GoreHit.Q(UVar16.y / 0.002,(ulong)bVar3);
				bVar5 = Wardraft_Combat_Gore_GoreHit.Q(UVar16.z / 0.002,(ulong)bVar4);
				bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar15 * 127.0,(ulong)bVar5);
				bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar13 * 127.0,(ulong)bVar6);
				bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar12 * 127.0,(ulong)bVar7);
				return (Wardraft_Combat_Gore_GoreHit_o) ((long)(ulong)bVar3 << 0x10 | 3U | (long)(ulong)bVar4 << 0x18 | (long)(ulong)bVar5 << 0x20 | (long)(ulong)bVar6 << 0x28 | (long)(ulong)bVar7 << 0x30 | (ulong)bVar8 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
			}
			ThrowNullReferenceException();
		}
		WVar9.kind = 0;
		WVar9.energy = 0;
		WVar9.px = 0;
		WVar9.py = 0;
		WVar9.pz = 0;
		WVar9.dx = 0;
		WVar9.dy = 0;
		WVar9.dz = 0;
		return WVar9;
	}

	public static GoreHit BlastHit(Transform head, Vector3 blast)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		System_Math_c *method_00;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		Wardraft_Combat_Gore_GoreHit_o WVar9;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		undefined8 uVar11;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		float fVar14;
		double extraout_d0;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		double dVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		double adStack_88 [4];
		undefined4 uStack_68;
		float fStack_64;
		Wardraft_Combat_Gore_GoreHit_o WVar10;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(head,null);
		if (bVar2) {
			WVar9.kind = 0;
			WVar9.energy = 0;
			WVar9.px = 0;
			WVar9.py = 0;
			WVar9.pz = 0;
			WVar9.dx = 0;
			WVar9.dy = 0;
			WVar9.dz = 0;
			return WVar9;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		UVar23 = UnityEngine_Transform.TransformPoint(head,(pWVar12.Center).x,(pWVar12.Center).y,(pWVar12.Center).z);
		fVar22 = UVar23.x - blast.x;
		fVar21 = UVar23.y - blast.y;
		fVar20 = UVar23.z - blast.z;
		method_00 = System_Math_TypeInfo;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar15 = fVar20 * fVar20 + fVar22 * fVar22 + fVar21 * fVar21;
		fVar18 = SQRT(fVar15);
		s = Wardraft_Combat_Gore_GoreSettings.Get(method_00);
		fVar14 = Wardraft_Combat_Gore_HeadGore.BlastEnergy(fVar18,s);
		if (fVar14 <= 0.0) {
			WVar10.kind = 0;
			WVar10.energy = 0;
			WVar10.px = 0;
			WVar10.py = 0;
			WVar10.pz = 0;
			WVar10.dx = 0;
			WVar10.dy = 0;
			WVar10.dz = 0;
			return WVar10;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		fVar17 = (pWVar12.Center).y;
		fVar16 = (pWVar12.Center).z;
		_uStack_68 = CONCAT44((pWVar12.Center).x,uStack_68);
		if (fVar15 <= 1e-06) {
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = (pUVar13.downVector).x;
			fVar21 = (pUVar13.downVector).y;
			fVar20 = (pUVar13.downVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar18 <= 1e-05) {
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar22 = (pUVar13.zeroVector).x;
				fVar21 = (pUVar13.zeroVector).y;
				fVar20 = (pUVar13.zeroVector).z;
			}
			else {
				fVar22 = fVar22 / fVar18;
				fVar21 = fVar21 / fVar18;
				fVar20 = fVar20 / fVar18;
			}
		}
		fVar15 = fStack_64;
		UVar23.y = fVar21;
		UVar23.x = fVar22;
		UVar23.z = fVar20;
		UVar23 = UnityEngine_Transform.InverseTransformDirection(head,UVar23);
		fVar18 = UVar23.z;
		fVar20 = UVar23.y;
		fVar22 = UVar23.x;
		uVar11 = 0;
		fVar21 = fVar18 * fVar18 + fVar22 * fVar22 + fVar20 * fVar20;
		if (fVar21 <= 1e-08) {
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = (pUVar13.forwardVector).x;
			fVar20 = (pUVar13.forwardVector).y;
			fVar18 = (pUVar13.forwardVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar11 = extraout_x1_01;
			}
			fVar21 = SQRT(fVar21);
			if (fVar21 <= 1e-05) {
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar22 = (pUVar13.zeroVector).x;
				fVar20 = (pUVar13.zeroVector).y;
				fVar18 = (pUVar13.zeroVector).z;
			}
			else {
				fVar22 = fVar22 / fVar21;
				fVar20 = fVar20 / fVar21;
				fVar18 = fVar18 / fVar21;
			}
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar19 = (double)fVar14;
		method_01 = func_0x05699b50(dVar19,adStack_88);
		if (0.0 <= fVar14) {
			if (extraout_d0 != 0.5) {
				adStack_88[0] = (double)(long)(dVar19 + 0.5);
				goto LAB_02c4a4f0;
			}
			dVar19 = 1.0;
		}
		else {
			if (extraout_d0 != -0.5) {
				adStack_88[0] = (double)(long)(dVar19 + -0.5);
				goto LAB_02c4a4f0;
			}
			dVar19 = -1.0;
		}
		if (((long)adStack_88[0] & 1U) != 0) {
			adStack_88[0] = adStack_88[0] + dVar19;
		}
		LAB_02c4a4f0:
		uVar1 = 0x80000000;
		if (adStack_88[0] != INFINITY) {
			uVar1 = (int)adStack_88[0];
		}
		if (0xfe < (int)uVar1) {
			uVar1 = 0xff;
		}
		bVar3 = Wardraft_Combat_Gore_GoreHit.Q(fVar15 / 0.002,method_01);
		bVar4 = Wardraft_Combat_Gore_GoreHit.Q(fVar17 / 0.002,(ulong)bVar3);
		bVar5 = Wardraft_Combat_Gore_GoreHit.Q(fVar16 / 0.002,(ulong)bVar4);
		bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar22 * 127.0,(ulong)bVar5);
		bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar20 * 127.0,(ulong)bVar6);
		bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar18 * 127.0,(ulong)bVar7);
		return (Wardraft_Combat_Gore_GoreHit_o) ((long)(ulong)bVar3 << 0x10 | 4U | (long)(ulong)bVar4 << 0x18 | (long)(ulong)bVar5 << 0x20 | (long)(ulong)bVar6 << 0x28 | (long)(ulong)bVar7 << 0x30 | (ulong)bVar8 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
	}

	public static GoreHit CrushHitFor(PlayerCombatState p)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		byte bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		UnityEngine_Transform_o *this;
		Wardraft_Combat_Gore_GoreHit_o WVar9;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar10;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		double extraout_d0;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		double dStack_88;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		this = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(p,method);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (bVar2) {
			WVar9.kind = 0;
			WVar9.energy = 0;
			WVar9.px = 0;
			WVar9.py = 0;
			WVar9.pz = 0;
			WVar9.dx = 0;
			WVar9.dy = 0;
			WVar9.dz = 0;
			return WVar9;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar11 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		fVar15 = (pWVar11.Center).x;
		fVar14 = (pWVar11.Center).y;
		fVar13 = (pWVar11.Center).z;
		if (this != null) {
			UVar20 = UnityEngine_Transform.InverseTransformDirection(this,UnityEngine_Vector3.downVector);
			fVar16 = UVar20.z;
			fVar17 = UVar20.y;
			fVar19 = UVar20.x;
			uVar10 = 0;
			fVar18 = fVar16 * fVar16 + fVar19 * fVar19 + fVar17 * fVar17;
			if (fVar18 <= 1e-08) {
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar19 = (pUVar12.forwardVector).x;
				fVar17 = (pUVar12.forwardVector).y;
				fVar16 = (pUVar12.forwardVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar10 = extraout_x1_02;
				}
				fVar18 = SQRT(fVar18);
				if (fVar18 <= 1e-05) {
					pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar19 = (pUVar12.zeroVector).x;
					fVar17 = (pUVar12.zeroVector).y;
					fVar16 = (pUVar12.zeroVector).z;
				}
				else {
					fVar19 = fVar19 / fVar18;
					fVar17 = fVar17 / fVar18;
					fVar16 = fVar16 / fVar18;
				}
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = func_0x05699b50(0x406fe00000000000,&dStack_88);
			if (extraout_d0 == 0.5) {
				if (((long)dStack_88 & 1U) != 0) {
					dStack_88 = dStack_88 + 1.0;
				}
			}
			else {
				dStack_88 = 1.25986739689518e-321;
			}
			uVar1 = 0x80000000;
			if (dStack_88 != INFINITY) {
				uVar1 = (int)dStack_88;
			}
			if (0xfe < (int)uVar1) {
				uVar1 = 0xff;
			}
			bVar3 = Wardraft_Combat_Gore_GoreHit.Q(fVar15 / 0.002,method_00);
			bVar4 = Wardraft_Combat_Gore_GoreHit.Q(fVar14 / 0.002,(ulong)bVar3);
			bVar5 = Wardraft_Combat_Gore_GoreHit.Q(fVar13 / 0.002,(ulong)bVar4);
			bVar6 = Wardraft_Combat_Gore_GoreHit.Q(fVar19 * 127.0,(ulong)bVar5);
			bVar7 = Wardraft_Combat_Gore_GoreHit.Q(fVar17 * 127.0,(ulong)bVar6);
			bVar8 = Wardraft_Combat_Gore_GoreHit.Q(fVar16 * 127.0,(ulong)bVar7);
			return (Wardraft_Combat_Gore_GoreHit_o) ((long)(ulong)bVar3 << 0x10 | 5U | (long)(ulong)bVar4 << 0x18 | (long)(ulong)bVar5 << 0x20 | (long)(ulong)bVar6 << 0x28 | (long)(ulong)bVar7 << 0x30 | (ulong)bVar8 << 0x38 | (ulong)((uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU) & 0xff) << 8));
		}
		ThrowNullReferenceException();
	}

	public static bool IsNeckSlice(PlayerCombatState victim, Vector3 bladePoint, Vector3 motion, float speed, Vector3 bladeAxis)
	{
		bool bVar1;
		Wardraft_Combat_PlayerCombatState_o *method_00;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Combat_PlayerHitboxes_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		fVar7 = motion.z;
		fVar8 = motion.y;
		fVar6 = motion.x;
		method_00 = victim;
		pWVar2 = Wardraft_Combat_Gore_GoreSettings.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(victim,null);
		if (!bVar1) {
			if (victim == null) {
		LAB_02c453a8:
				ThrowNullReferenceException();
			}
			x = victim.hitboxes;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (pWVar2 == null) goto LAB_02c453a8;
				if ((pWVar2.neckSliceSpeed <= speed) && (fVar9 = fVar7 * fVar7 + fVar6 * fVar6 + fVar8 * fVar8, 1e-08 <= fVar9)) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar9 = SQRT(fVar9);
					if (fVar9 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar6 = (pUVar3.zeroVector).x;
						fVar8 = (pUVar3.zeroVector).y;
						fVar7 = (pUVar3.zeroVector).z;
					}
					else {
						fVar6 = fVar6 / fVar9;
						fVar8 = fVar8 / fVar9;
						fVar7 = fVar7 / fVar9;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar9 = SQRT(bladeAxis.z * bladeAxis.z + bladeAxis.x * bladeAxis.x + bladeAxis.y * bladeAxis.y);
					if (fVar9 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar4 = (pUVar3.zeroVector).x;
						fVar5 = (pUVar3.zeroVector).y;
						fVar9 = (pUVar3.zeroVector).z;
					}
					else {
						fVar4 = bladeAxis.x / fVar9;
						fVar5 = bladeAxis.y / fVar9;
						fVar9 = bladeAxis.z / fVar9;
					}
					if (ABS(fVar7 * fVar9 + fVar6 * fVar4 + fVar8 * fVar5) <= 1.0 - pWVar2.neckSliceSideways) {
						if (victim.hitboxes != null) {
							fVar6 = Wardraft_Combat_PlayerHitboxes.NeckDistance(victim.hitboxes,bladePoint);
							return fVar6 <= pWVar2.neckRadius;
						}
						goto LAB_02c453a8;
					}
				}
			}
		}
		return false;
	}

	public static ulong Apply(PlayerCombatState p, in GoreHit hit, long authoritative = -1, bool fx = True)
	{
		System_ValueTuple_GoreHit__float__o value;
		bool bVar1;
		int iVar2;
		int item1;
		int item4;
		ulonglong item3;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar3;
		byte bVar4;
		Wardraft_Combat_Gore_GoreSystem_StaticFields *pWVar5;
		System_Func_int__o *pSVar6;
		ulonglong mask;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__double__ulong__int___o *this;
		System_Collections_Generic_Dictionary_int__ValueTuple_GoreHit__float___o *__this_00;
		Wardraft_Combat_Gore_GoreHit_o item1_00;
		float item2;
		double item2_00;
		Wardraft_Combat_Gore_GoreHit_o WStack_a0;
		double dStack_98;
		ulonglong uStack_90;
		undefined8 uStack_88;
		undefined1 auStack_80 [8];
		float fStack_78;
		undefined4 uStack_74;
		ulonglong uStack_70;
		int iStack_68;
		undefined4 uStack_64;
		Wardraft_Combat_Gore_GoreHit_o WStack_58;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(p,null);
		mask = 0;
		if (!bVar1) {
			if (p == null) {
		LAB_02c457f0:
				ThrowNullReferenceException();
			}
			mask = p._HeadMask_k__BackingField;
			if (authoritative < 0) {
				s = Wardraft_Combat_Gore_GoreSettings.Get();
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
				}
				item3 = Wardraft_Combat_Gore_HeadGore.Apply(mask,hit,s);
			}
			else {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar3 = 0x0;
				item3 = Wardraft_Combat_Gore_HeadGore.Merge(mask,authoritative);
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_GoreSystem_TypeInfo);
				}
				bVar1 = Wardraft_Combat_Gore_GoreSystem.IsSameHit(p,hit,pMVar3);
				fx = !bVar1 && fx;
			}
			WStack_58 = *hit;
			bVar1 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_58);
			if (bVar1) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = p._Actor_k__BackingField;
				item1_00 = *hit;
				__this_00 = Wardraft_Combat_Gore_GoreSystem.lastHit;
				item2 = UnityEngine_Time.get_time();
				fStack_78 = 0.0;
				auStack_80[0] = 0;
				auStack_80[1] = 0;
				auStack_80[2] = 0;
				auStack_80[3] = 0;
				auStack_80[4] = 0;
				auStack_80[5] = 0;
				auStack_80[6] = 0;
				auStack_80[7] = 0;
				System_ValueTuple<GoreHit,_float>.ctor(auStack_80,item1_00,item2, Method_System_ValueTuple<GoreHit,_float>__ctor__);
				if (__this_00 == null) goto LAB_02c457f0;
				value.Item2 = fStack_78;
				value.Item1.kind = auStack_80[0];
				value.Item1.energy = auStack_80[1];
				value.Item1.px = auStack_80[2];
				value.Item1.py = auStack_80[3];
				value.Item1.pz = auStack_80[4];
				value.Item1.dx = auStack_80[5];
				value.Item1.dy = auStack_80[6];
				value.Item1.dz = auStack_80[7];
				System_Collections_Generic_Dictionary<int,_ValueTuple<GoreHit,_float>>.set_Item(__this_00,iVar2,value,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GoreHit,_float>>_set_Item__);
			}
			if (item3 != mask) {
				if (fx == false) {
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreSystem.SilentSyncs = Wardraft_Combat_Gore_GoreSystem.SilentSyncs + 1;
				}
				p._HeadMask_k__BackingField = item3;
				WStack_58 = *hit;
				bVar1 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_58);
				if (bVar1) {
					p._LastGore_k__BackingField = *hit;
				}
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreSystem.Changes = Wardraft_Combat_Gore_GoreSystem.Changes + 1;
				iVar2 = UnityEngine_Time.get_frameCount();
				pWVar5 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
				pWVar5.LastChangeFrame = iVar2;
				this = pWVar5.LastChange;
				iVar2 = p._Actor_k__BackingField;
				item1 = UnityEngine_Time.get_frameCount();
				if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_KillChainLog_TypeInfo);
				}
				item2_00 = Wardraft_Combat_KillChainLog.get_NowMs();
				pSVar6 = Wardraft_Combat_KillChainLog.SharedClockMs;
				if (pSVar6 == null) {
					item4 = -1;
				}
				else {
					if ((Wardraft_Combat_KillChainLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar6 = Wardraft_Combat_KillChainLog.SharedClockMs;
						if (pSVar6 == null) goto LAB_02c457f0;
					}
					item4 = (*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
				}
				dStack_98 = 0.0;
				WStack_a0.kind = 0;
				WStack_a0.energy = 0;
				WStack_a0.px = 0;
				WStack_a0.py = 0;
				WStack_a0.pz = 0;
				WStack_a0.dx = 0;
				WStack_a0.dy = 0;
				WStack_a0.dz = 0;
				uStack_88._0_4_ = 0;
				uStack_88._4_4_ = 0;
				uStack_90 = 0;
				System_ValueTuple<int,_double,_ulong,_int>.ctor(&WStack_a0,item1,item2_00,item3, item4, Method_System_ValueTuple<int,_double,_ulong,_int>__ctor__);
				if (this == null) goto LAB_02c457f0;
				fStack_78 = SUB84(dStack_98,0);
				uStack_74 = (undefined4)((ulong)dStack_98 >> 0x20);
				auStack_80[0] = WStack_a0.kind;
				auStack_80[1] = WStack_a0.energy;
				auStack_80[2] = WStack_a0.px;
				auStack_80[3] = WStack_a0.py;
				auStack_80[4] = WStack_a0.pz;
				auStack_80[5] = WStack_a0.dx;
				auStack_80[6] = WStack_a0.dy;
				auStack_80[7] = WStack_a0.dz;
				iStack_68 = (int)uStack_88;
				uStack_64 = uStack_88._4_4_;
				uStack_70 = uStack_90;
				System_Collections_Generic_Dictionary<int,_ValueTuple<int,_double,_ulong,_int>>.set_Item(this,iVar2,auStack_80,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_double,_ulong,_int>>_set_Item__);
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Combat_Gore_HeadGore.Worsened(mask,item3);
				bVar1 = Wardraft_Combat_Gore_HeadGore.Decapitated(item3);
				if (bVar1) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
					bVar4 = ~bVar1 & 1;
					pMVar3 = extraout_x1_00;
				}
				else {
					bVar4 = 0;
					pMVar3 = extraout_x1;
				}
				if ((fx != false) && (bVar4 != 0 || iVar2 != 0)) {
					p.PendingGoreFx = true;
				}
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_01;
				}
				Wardraft_Combat_Gore_GoreSystem.Refresh(p,pMVar3);
				mask = item3;
			}
		}
		return mask;
	}

	public static void CorpseHitReaction(PlayerCombatState p, in GoreHit hit, Vector3 worldPoint)
	{
		int owner;
		byte bVar1;
		UnityEngine_Vector3_o direction;
		Wardraft_Combat_Gore_GoreSystem_c *pWVar2;
		bool bVar3;
		UnityEngine_Transform_o *this;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Combat_CorpseView_o *x;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o normal;
		float fStack_90;
		float fStack_8c;
		Wardraft_Combat_Gore_GoreHit_o WStack_88;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(p,null);
		if (!bVar3) {
			WStack_88 = *hit;
			bVar3 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_88);
			if (bVar3) {
				if (p == null) {
		LAB_02c46050:
					ThrowNullReferenceException();
				}
				x = p.corpse;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					if (p.corpse == null) goto LAB_02c46050;
					if (p.corpse.active != false) {
						method_00 = extraout_x1;
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_00;
						}
						this = Wardraft_Combat_Gore_GoreSystem.DrawnHeadFrame(p,method_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(this,null);
						if (!bVar3) {
							WStack_88 = *hit;
							UVar11 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_88);
							if (this == null) goto LAB_02c46050;
							UVar11 = UnityEngine_Transform.TransformDirection(this,UVar11.x,UVar11.y,UVar11.z);
							fVar6 = UVar11.z;
							fStack_90 = UVar11.y;
							fStack_8c = UVar11.x;
							fVar10 = fVar6 * fVar6 + fStack_8c * fStack_8c + fStack_90 * fStack_90;
							if (1e-06 <= fVar10) {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar10 = SQRT(fVar10);
								if (fVar10 <= 1e-05) {
									pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
									fStack_8c = (pUVar5.zeroVector).x;
									fStack_90 = (pUVar5.zeroVector).y;
									fVar6 = (pUVar5.zeroVector).z;
								}
								else {
									fStack_8c = fStack_8c / fVar10;
									fStack_90 = fStack_90 / fVar10;
									fVar6 = fVar6 / fVar10;
								}
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar4 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
								UVar11 = UnityEngine_Transform.TransformPoint(this,(pWVar4.Center).x,(pWVar4.Center).y,(pWVar4.Center).z);
								fVar7 = worldPoint.x - UVar11.x;
								fVar8 = worldPoint.y - UVar11.y;
								fVar9 = worldPoint.z - UVar11.z;
								fVar10 = fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8;
								if (fVar10 <= 1e-06) {
									fVar7 = -fStack_8c;
									fVar8 = -fStack_90;
									fVar9 = -fVar6;
								}
								else {
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar10 = SQRT(fVar10);
									if (fVar10 <= 1e-05) {
										pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar7 = (pUVar5.zeroVector).x;
										fVar8 = (pUVar5.zeroVector).y;
										fVar9 = (pUVar5.zeroVector).z;
									}
									else {
										fVar7 = fVar7 / fVar10;
										fVar8 = fVar8 / fVar10;
										fVar9 = fVar9 / fVar10;
									}
								}
								if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar2 = Wardraft_Combat_Gore_GoreSystem_TypeInfo;
								Wardraft_Combat_Gore_GoreSystem.CorpseReactions = Wardraft_Combat_Gore_GoreSystem.CorpseReactions + 1;
								bVar1 = hit.kind;
								if (bVar1 - 2 < 2) {
									if ((pWVar2._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
									if (bVar3) {
										if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = Wardraft_Combat_Gore_GoreFx.get_Exists();
										if (bVar3) {
											if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											__this_00 = Wardraft_Combat_Gore_GoreFx.instance;
											if (__this_00 == null) goto LAB_02c46050;
											UVar11.z = -fVar6;
											UVar11.y = -fStack_90;
											UVar11.x = -fStack_8c;
											Wardraft_Combat_Gore_GoreFx.Burst(__this_00,worldPoint,UVar11,0.55,0,1,p._Actor_k__BackingField);
										}
									}
								}
								else if ((bVar1 == 1) || (bVar1 == 6)) {
									owner = p._Actor_k__BackingField;
									if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									direction.y = fStack_90;
									direction.x = fStack_8c;
									direction.z = fVar6;
									normal.y = fVar8;
									normal.x = fVar7;
									normal.z = fVar9;
									Wardraft_Combat_BloodPuff.Play(worldPoint,normal,direction,owner);
								}
							}
						}
					}
				}
			}
		}
		return;
	}

	public static void CorpseHitReaction(PlayerCombatState p, in GoreHit hit)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar2;
		UnityEngine_Transform_o *this;
		Wardraft_Combat_CorpseView_o *x;
		UnityEngine_Vector3_o UVar3;
		Wardraft_Combat_Gore_GoreHit_o WStack_48;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(p,null);
		this = 0x0;
		if (bVar1) {
			if (p == null) goto LAB_02c463b8;
			x = p.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			this = 0x0;
			if (bVar1) {
				if (p.corpse == null) goto LAB_02c463b8;
				if (p.corpse.active == false) {
					this = 0x0;
				}
				else {
					pMVar2 = extraout_x1;
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar2 = extraout_x1_00;
					}
					this = Wardraft_Combat_Gore_GoreSystem.DrawnHeadFrame(p,pMVar2);
				}
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar2 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar1) {
			WStack_48 = *hit;
			bVar1 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_48);
			if (bVar1) {
				WStack_48 = *hit;
				UVar3 = Wardraft_Combat_Gore_GoreHit.get_Point(&WStack_48);
				if (this == null) {
		LAB_02c463b8:
					ThrowNullReferenceException();
				}
				UVar3 = UnityEngine_Transform.TransformPoint(this,UVar3.x,UVar3.y,UVar3.z);
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreSystem.CorpseHitReaction(p,hit,UVar3,pMVar2);
			}
		}
		return;
	}

	private static Transform DrawnHeadFrame(PlayerCombatState p)
	{
		long lVar1;
		bool bVar2;
		System_String_o *key;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar4;
		Wardraft_Combat_CorpseView_o *x_00;
		UnityEngine_Transform_o *pUVar5;
		System_Collections_Generic_Dictionary_string__Transform__o *this;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		UnityEngine_Transform_o *pUStack_40;
		UnityEngine_Transform_o *pUStack_38;

		if (p != null) {
			x_00 = p.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
			__this_00 = 0x0;
			if (bVar2) {
				if (x_00 == null) goto LAB_02c46214;
				__this_00 =  UnityEngine_Component.GetComponent<object>(x_00,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
			pMVar4 = method_00;
			if (bVar2) {
				if (__this_00 == null) goto LAB_02c46214;
				x =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(__this_00,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				pMVar4 = method_01;
				if (bVar2) {
					pUVar3 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(__this_00,method_01);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
					pMVar4 = extraout_x1_00;
					if (bVar2) {
						pUVar3 = __this_00.headRoot;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
						lVar1 = 0x60;
						if (!bVar2) {
							lVar1 = 0x30;
						}
						return *(UnityEngine_Transform_o **)((long)&__this_00.klass + lVar1);
					}
				}
			}
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_01;
			}
			pUVar3 = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(p,pMVar4);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar2) {
				return 0x0;
			}
			if (x_00 != null) {
				pUStack_40 = 0x0;
				pUStack_38 = 0x0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
				if (!bVar2) {
					pUVar5 = x_00.liveRoot;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (!bVar2) {
						if (x_00.mapCache != null) {
							pMVar4 = &pUStack_38;
							bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( x_00.mapCache,pUVar3,(Il2CppObject **)pMVar4,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_TryGetValue__);
							pUVar5 = pUStack_38;
							if (bVar2) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar4 = 0x0;
								bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (bVar2) {
									return pUStack_38;
								}
							}
							this = x_00.copyByPath;
							pUVar5 = x_00.liveRoot;
							if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							key = Wardraft_Combat_CorpseView.PathOf(pUVar3,pUVar5,pMVar4);
							if (this != null) {
								bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this, key,(Il2CppObject **)&pUStack_40,  Method_System_Collections_Generic_Dictionary<string,_Transform>_TryGetValue__);
								pUVar5 = pUStack_40;
								if (!bVar2) {
									pUVar5 = 0x0;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (!bVar2) {
									return pUVar5;
								}
								if (x_00.mapCache != null) {
									System_Collections_Generic_Dictionary<object,_object>.set_Item(x_00.mapCache,pUVar3,pUVar5,  Method_System_Collections_Generic_Dictionary<Transform,_Transform>_set_Item__);
									return pUVar5;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return 0x0;
			}
		}
		LAB_02c46214:
		ThrowNullReferenceException();
	}

	private static bool IsSameHit(PlayerCombatState p, in GoreHit hit)
	{
		bool bVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_int__ValueTuple_GoreHit__float___o *this;
		float fVar3;
		Wardraft_Combat_Gore_GoreHit_o WStack_38;
		System_ValueTuple_GoreHit__float__o SStack_30;

		SStack_30.Item2 = 0.0;
		WStack_38 = *hit;
		SStack_30.Item1.kind = 0;
		SStack_30.Item1.energy = 0;
		SStack_30.Item1.px = 0;
		SStack_30.Item1.py = 0;
		SStack_30.Item1.pz = 0;
		SStack_30.Item1.dx = 0;
		SStack_30.Item1.dy = 0;
		SStack_30.Item1.dz = 0;
		bVar1 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_38);
		bVar2 = false;
		if (bVar1) {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = System_Collections_Generic_Dictionary<int,_ValueTuple<GoreHit,_float>>.TryGetValue(this,p._Actor_k__BackingField,&SStack_30,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GoreHit,_float>>_TryGetValue__);
			if ((((((!bVar2) || (fVar3 = UnityEngine_Time.get_time(), 6.0 < fVar3 - SStack_30.Item2)) || (SStack_30.Item1.kind != hit.kind)) || ((SStack_30.Item1.energy != hit.energy || (SStack_30.Item1.px != hit.px)))) || ((SStack_30.Item1.py != hit.py || ((SStack_30.Item1.pz != hit.pz || (SStack_30.Item1.dx != hit.dx)))))) || (SStack_30.Item1.dy != hit.dy)) {
				bVar2 = false;
			}
			else {
				bVar2 = SStack_30.Item1.dz == hit.dz;
			}
		}
		return bVar2;
	}

	public static void Predict(PlayerCombatState p, in GoreHit hit)
	{
		bool bVar1;
		MethodInfo *in_x4;
		Wardraft_Combat_Gore_GoreHit_o WStack_28;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(p,null);
		if (!bVar1) {
			WStack_28 = *hit;
			bVar1 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_28);
			if (bVar1) {
				p.HeadMaskBeforePrediction = p._HeadMask_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreSystem.Predictions = Wardraft_Combat_Gore_GoreSystem.Predictions + 1;
				Wardraft_Combat_Gore_GoreSystem.Apply(p,hit,-1,true,in_x4);
			}
		}
		return;
	}

	public static void Undo(PlayerCombatState p)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		bool bVar5;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar6;
		Wardraft_Combat_Gore_GoreFx_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		uint uVar7;
		ulonglong uVar8;
		Wardraft_Combat_CorpseView_o *corpse;
		ulonglong uVar9;
		Wardraft_Combat_Gore_GoreHit_o hit;
		Wardraft_Combat_Gore_GoreHit_o WStack_38;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(p,null);
		if (bVar5) {
			return;
		}
		if (p == null) {
		LAB_02c46610:
			ThrowNullReferenceException();
		}
		uVar8 = p.HeadMaskBeforePrediction;
		uVar9 = p._HeadMask_k__BackingField;
		if (p._HeadMask_k__BackingField != uVar8) {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar8 = p.HeadMaskBeforePrediction;
			}
			Wardraft_Combat_Gore_GoreSystem.Undone = Wardraft_Combat_Gore_GoreSystem.Undone + 1;
			uVar9 = uVar8;
		}
		p._HeadMask_k__BackingField = uVar9;
		p.PendingGoreFx = false;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = Wardraft_Combat_Gore_GoreFx.get_Exists();
		if (bVar5) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Combat_Gore_GoreFx.instance;
			if (this == null) goto LAB_02c46610;
			Wardraft_Combat_Gore_GoreFx.ClearOwner(this,p._Actor_k__BackingField);
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (p != null) {
			corpse = p.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar5 = UnityEngine_Object.op_Inequality(corpse,null);
			if (bVar5) {
				if (corpse == null) goto LAB_02c45b70;
				if (corpse.active != false) {
					bVar5 = p.PendingGoreFx;
					bVar2 = p._IsLocal_k__BackingField;
					p.PendingGoreFx = false;
					if (bVar5 != false) {
						method_00 = extraout_x1;
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_00;
						}
						Wardraft_Combat_Gore_GoreSystem.PlaySounds(p,method_00);
					}
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
					if (bVar4) {
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Combat_Gore_GoreSystem.ViewOf(corpse,p,method_01);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Equality(pWVar6,null);
						if (!bVar4) {
							if (pWVar6 == null) goto LAB_02c45b70;
							pWVar6.HideNearCamera = bVar2;
							bVar3 = p._HalfFace_k__BackingField;
							uVar1 = pWVar6.halfFace;
							uVar7 = (uint)bVar3;
							if (3 < uVar7) {
								uVar7 = 0;
							}
							if (uVar7 != uVar1) {
								pWVar6.halfFace = uVar7;
							}
							WStack_38 = p._LastGore_k__BackingField;
							uVar8 = pWVar6._Shown_k__BackingField;
							Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar6,p._HeadMask_k__BackingField,&WStack_38,uVar1 != bVar3,in_x4);
							if (bVar5 != false) {
								uVar9 = p._HeadMask_k__BackingField;
								hit = p._LastGore_k__BackingField;
								if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_Gore_GoreSystem.Effects(p,pWVar6,uVar8,uVar9,hit,in_x5);
							}
						}
					}
					else {
						pWVar6 =  UnityEngine_Component.GetComponent<object>(corpse,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar5 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (bVar5) {
							if (pWVar6 == null) goto LAB_02c45b70;
							pWVar6.halfFace = 0;
							pWVar6.drawSide = 0;
							pWVar6.slicedBits = 0;
							Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar6,0,true,in_x3);
						}
					}
				}
			}
			return;
		}
		LAB_02c45b70:
		ThrowNullReferenceException();
	}

	public static void Clear(PlayerCombatState p)
	{
		bool decap;
		bool obliterated;
		bool bVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		Wardraft_Combat_Gore_GoreHeadView_c *method_01;
		UnityEngine_GameObject_o *this;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_Dictionary_int__ValueTuple_GoreHit__float___o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar4;
		MethodInfo *in_x6;
		UnityEngine_Mesh_array *pUVar5;
		System_Action_GoreHeadView__ulong__o *pSVar7;
		Wardraft_Combat_CorpseView_o *x;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_02;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Mesh_array **ppUVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(p,null);
		if (bVar2) {
			return;
		}
		if (p == null) {
		LAB_02c46790:
			ThrowNullReferenceException();
		}
		p._HalfFace_k__BackingField = 0;
		p.PendingGoreFx = false;
		p._HeadMask_k__BackingField = 0;
		p.HeadMaskBeforePrediction = 0;
		if (p._IsLocal_k__BackingField != false) {
			Wardraft_Combat_Gore_HalfFace.ResetLocal();
		}
		Wardraft_Combat_Gore_LiveHeadGore.Refresh(p);
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Combat_Gore_GoreSystem.lastHit;
		if (__this_01 == null) goto LAB_02c46790;
		System_Collections_Generic_Dictionary<int,_ValueTuple<GoreHit,_float>>.Remove(__this_01,p._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<GoreHit,_float>>_Remove__);
		x = p.corpse;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		__this_02 = 0x0;
		if (bVar2) {
			if (p.corpse == null) goto LAB_02c46790;
			__this_02 =  UnityEngine_Component.GetComponent<object>(p.corpse,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (!bVar2) {
			return;
		}
		if (__this_02 == null) goto LAB_02c46790;
		__this_02.halfFace = 0;
		__this_02.drawSide = 0;
		__this_02.slicedBits = 0;
		method_00 = __this_02;
		a = Wardraft_Combat_Gore_GoreHeadAsset.Get(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(a,null);
		if (bVar2) {
			return;
		}
		pUVar8 = __this_02.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar4 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar2) {
			return;
		}
		__this_02._Shown_k__BackingField = 0;
		Wardraft_Combat_Gore_GoreHeadView.PickDamagedVariants(__this_02,0,pMVar4);
		iVar3 = __this_02.halfFace;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(0,iVar3);
		__this_02.drawSide = iVar3;
		__this_02._ShotOff_k__BackingField = false;
		__this_02._ShownVisual_k__BackingField = 0;
		__this_02.lastHeadVisual = 0;
		iVar3 = __this_02.drawSide;
		if (iVar3 == 0) {
			bVar2 = false;
		}
		else {
			if (a == null) goto LAB_02c36a68;
			if (iVar3 - 3U < 2) {
				ppUVar6 = &a.halfFront;
		LAB_02c36504:
				pUVar5 = *ppUVar6;
			}
			else {
				if (iVar3 == 1) {
					ppUVar6 = &a.halfLeft;
					goto LAB_02c36504;
				}
				if (iVar3 == 2) {
					ppUVar6 = &a.halfRight;
					goto LAB_02c36504;
				}
				pUVar5 = 0x0;
			}
			bVar2 = pUVar5 != 0x0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		decap = Wardraft_Combat_Gore_HeadGore.Decapitated(0);
		obliterated = Wardraft_Combat_Gore_HeadGore.Obliterated(0);
		if (bVar2) {
			method_01 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				method_01 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Combat_Gore_GoreHeadView.TakeBudget(method_01);
			if (bVar1) goto LAB_02c36574;
			pMVar4 = extraout_x1;
			if (__this_02.visualPending == false) {
				__this_02.visualPending = true;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_01;
				}
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_03;
				}
				iVar3 = Wardraft_Combat_Gore_GoreHeadView. _DeferredVisuals_k__BackingField;
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_05;
				}
				Wardraft_Combat_Gore_GoreHeadView._DeferredVisuals_k__BackingField = iVar3 + 1;
			}
			if (!decap) goto LAB_02c36644;
		LAB_02c36594:
			if (!obliterated) {
				Wardraft_Combat_Gore_GoreHeadView.Detach(__this_02,pMVar4);
				goto LAB_02c366dc;
			}
		}
		else {
		LAB_02c36574:
			Wardraft_Combat_Gore_GoreHeadView.CommitVisual(__this_02,a,0,bVar2,decap,obliterated,in_x6);
			pMVar4 = extraout_x1_00;
			if (decap) goto LAB_02c36594;
		LAB_02c36644:
			Wardraft_Combat_Gore_GoreHeadView.Reattach(__this_02,pMVar4);
			if (!obliterated) goto LAB_02c366dc;
		}
		pUVar8 = __this_02.looseBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (!bVar2) {
		LAB_02c366dc:
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_Gore_GoreHeadView.HeadApplied;
			if (pSVar7 != null) {
				(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,__this_02,0,pSVar7.method);
			}
			return;
		}
		if ((__this_02.looseBody != null) && (this = UnityEngine_Component.get_gameObject(__this_02.looseBody), this != null)) {
			UnityEngine_GameObject.SetActive(this,false);
			__this_02.dropping = false;
			__this_02.flying = false;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Combat_Gore_GoreHeadView.Active;
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.Remove(__this_00,__this_02, Method_System_Collections_Generic_List<GoreHeadView>_Remove__);
				goto LAB_02c366dc;
			}
		}
		LAB_02c36a68:
		ThrowNullReferenceException();
	}

	public static void Refresh(PlayerCombatState p)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		bool bVar5;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		uint uVar7;
		Wardraft_Combat_CorpseView_o *corpse;
		ulonglong before;
		ulonglong after;
		Wardraft_Combat_Gore_GoreHit_o hit;
		Wardraft_Combat_Gore_GoreHit_o WStack_38;

		if (p != null) {
			corpse = p.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			method_01 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(corpse,null);
			if (bVar4) {
				if (corpse == null) goto LAB_02c45b70;
				if (corpse.active != false) {
					bVar4 = p.PendingGoreFx;
					bVar2 = p._IsLocal_k__BackingField;
					p.PendingGoreFx = false;
					if (bVar4 != false) {
						method_00 = extraout_x1_00;
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_01;
						}
						Wardraft_Combat_Gore_GoreSystem.PlaySounds(p,method_00);
					}
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
					if (bVar5) {
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Combat_Gore_GoreSystem.ViewOf(corpse,p,method_01);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar5 = UnityEngine_Object.op_Equality(pWVar6,null);
						if (!bVar5) {
							if (pWVar6 == null) goto LAB_02c45b70;
							pWVar6.HideNearCamera = bVar2;
							bVar3 = p._HalfFace_k__BackingField;
							uVar1 = pWVar6.halfFace;
							uVar7 = (uint)bVar3;
							if (3 < uVar7) {
								uVar7 = 0;
							}
							if (uVar7 != uVar1) {
								pWVar6.halfFace = uVar7;
							}
							WStack_38 = p._LastGore_k__BackingField;
							before = pWVar6._Shown_k__BackingField;
							Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar6,p._HeadMask_k__BackingField,&WStack_38,uVar1 != bVar3,in_x4);
							if (bVar4 != false) {
								after = p._HeadMask_k__BackingField;
								hit = p._LastGore_k__BackingField;
								if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_Gore_GoreSystem.Effects(p,pWVar6,before,after,hit,in_x5);
							}
						}
					}
					else {
						pWVar6 =  UnityEngine_Component.GetComponent<object>(corpse,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Inequality(pWVar6,null);
						if (bVar4) {
							if (pWVar6 == null) goto LAB_02c45b70;
							pWVar6.halfFace = 0;
							pWVar6.drawSide = 0;
							pWVar6.slicedBits = 0;
							Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar6,0,true,in_x3);
						}
					}
				}
			}
			return;
		}
		LAB_02c45b70:
		ThrowNullReferenceException();
	}

	private static GoreHeadView ViewOf(CorpseView corpse, PlayerCombatState p)
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreHeadView_o *this;
		UnityEngine_Transform_o *live;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		UnityEngine_SkinnedMeshRenderer_o *b;
		UnityEngine_Transform_o *head;
		UnityEngine_Object_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(corpse,null);
		if (!bVar1) {
			x = corpse.meshRenderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				method_00 = extraout_x1;
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				live = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(p,method_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(live,null);
				head = 0x0;
				if (bVar1) {
					head = Wardraft_Combat_CorpseView.MapBone(corpse,live);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(head,null);
				if (!bVar1) {
					__this_00 = UnityEngine_Component.get_gameObject(corpse);
					b = corpse.meshRenderer;
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
					}
					if (__this_00 != null) {
						this =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<GoreHeadView>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(this,null);
						if (bVar1) {
							this =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<GoreHeadView>__);
						}
						if (this != null) {
							Wardraft_Combat_Gore_GoreHeadView.Bind(this,b,head,0xe,in_x4);
							return this;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		return 0x0;
	}

	private static void PlaySounds(PlayerCombatState p)
	{
		float strength;
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *pMVar4;
		Wardraft_Audio_GoreAudio_o *x;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Object_o *x_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar5;
		System_Action_AudioSource__SoundSet__o *pSVar6;
		Wardraft_Combat_CorpseView_o *this;
		ulonglong uVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o position;
		float fVar10;
		float fVar11;

		if (p == null) goto LAB_02c469f0;
		this = p.corpse;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			if (this == null) goto LAB_02c469f0;
			if (this.active == false) goto LAB_02c4685c;
			pMVar4 = extraout_x1_00;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_01;
			}
			pUVar3 = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(p,pMVar4);
			pUVar3 = Wardraft_Combat_CorpseView.MapBone(this,pUVar3);
		}
		else {
		LAB_02c4685c:
			pMVar4 = extraout_x1_00;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar4 = extraout_x1_02;
			}
			pUVar3 = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(p,pMVar4);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar3 == null) {
		LAB_02c469f0:
				ThrowNullReferenceException();
			}
			pWVar5 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			UVar12 = UnityEngine_Transform.TransformPoint(pUVar3,(pWVar5.Center).x,(pWVar5.Center).y,(pWVar5.Center).z);
			fVar11 = UVar12.z;
			fVar10 = UVar12.y;
			fVar9 = UVar12.x;
		}
		else {
			pUVar3 = UnityEngine_Component.get_transform(p);
			if (pUVar3 == null) goto LAB_02c469f0;
			UVar12 = UnityEngine_Transform.get_position(pUVar3);
			fVar11 = UVar12.z;
			fVar10 = UVar12.y;
			fVar9 = UVar12.x;
		}
		uVar7 = p._HeadMask_k__BackingField;
		fVar8 = (float)NEON_ucvtf((uint)(p._LastGore_k__BackingField).energy);
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		strength = fVar8 / 150.0;
		if (1.0 < fVar8 / 150.0) {
			strength = 1.0;
		}
		iVar2 = Wardraft_Combat_Gore_HeadGore.GoneCount(uVar7);
		if (iVar2 < 1) {
			uVar7 = p._HeadMask_k__BackingField;
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Combat_Gore_HeadGore.Decapitated(uVar7);
		}
		else {
			bVar1 = true;
		}
		UVar12.y = fVar10;
		UVar12.x = fVar9;
		UVar12.z = fVar11;
		Wardraft_Audio_GoreAudio.PlayHeadBreak(UVar12,strength,bVar1);
		uVar7 = p._HeadMask_k__BackingField;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Combat_Gore_HeadGore.Decapitated(uVar7);
		if (!bVar1) {
			return;
		}
		pMVar4 = 0x0;
		x = Wardraft_Audio_GoreAudio.Get(pMVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar4 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		set = x.neckSpurt;
		position.y = fVar10;
		position.x = fVar9;
		position.z = fVar11;
		x_00 = Wardraft_Audio_SfxPool.Prepare(set,position,1.0,1,pMVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar1) {
			return;
		}
		if (x_00 != null) {
			fVar9 = UnityEngine_AudioSource.get_pitch(x_00);
			UnityEngine_AudioSource.set_pitch(x_00,fVar9 * 1.0);
			UnityEngine_AudioSource.set_rolloffMode(x_00,0);
			if (set != null) {
				UnityEngine_AudioSource.set_minDistance(x_00,set.minDistance);
				UnityEngine_AudioSource.set_maxDistance(x_00,set.maxDistance);
				UnityEngine_AudioSource.Play(x_00);
				pSVar6 = Wardraft_Audio_SfxPool.Played;
				if (pSVar6 == null) {
					return;
				}
				(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,x_00,set,pSVar6.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void Effects(PlayerCombatState p, GoreHeadView view, ulong before, ulong after, GoreHit hit)
	{
		byte bVar1;
		bool bVar2;
		byte bVar3;
		uint uVar4;
		Wardraft_Combat_Gore_GoreFx_o *this;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar8;
		ulong uVar9;
		Wardraft_Combat_Gore_GoreSystem_StaticFields *pWVar10;
		UnityEngine_Transform_o *__this_00;
		int iVar11;
		int iVar12;
		int regionsGone;
		uint r;
		float x;
		float fVar13;
		undefined8 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		undefined8 uVar22;
		float fVar23;
		float fVar24;
		float z;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Color_o UVar28;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o localDir;
		undefined8 uStack_c0;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Combat_Gore_GoreFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (bVar2) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(view,null);
		if (bVar2) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(p,null);
		if (bVar2) {
			iVar11 = p._Actor_k__BackingField;
		}
		else {
			iVar11 = -1;
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_a8 = hit;
		if (view == null) {
		LAB_02c479ec:
			ThrowNullReferenceException();
		}
		__this_00 = view.headBone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar2) {
			return;
		}
		view.FxOwner = iVar11;
		UVar28 = Wardraft_Combat_Gore_GoreHeadView.get_MaskTint(view,method_00);
		if (this == null) goto LAB_02c479ec;
		(this.BurstTint).r = UVar28.r;
		(this.BurstTint).g = UVar28.g;
		(this.BurstTint).b = UVar28.b;
		(this.BurstTint).a = UVar28.a;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar4 = Wardraft_Combat_Gore_HeadGore.Worsened(before,after);
		regionsGone = 0;
		iVar12 = 0;
		r = 0;
		pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
		uStack_c0._0_4_ = (pUVar7.zeroVector).x;
		uStack_c0._4_4_ = (pUVar7.zeroVector).y;
		fVar23 = (pUVar7.zeroVector).z;
		do {
			if ((uVar4 >> (ulong)(r & 0x1f) & 1) != 0) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Combat_Gore_HeadGore.StateOf(after,r);
				if (bVar3 != 2) {
					iVar12 = iVar12 + 1;
				}
				if (bVar3 == 2) {
					regionsGone = regionsGone + 1;
				}
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar25 = Wardraft_Combat_Gore_HeadGore.Axis(r);
				fVar23 = fVar23 + UVar25.z;
				uStack_c0 = CONCAT44((float)((ulong)uStack_c0 >> 0x20) + UVar25.y,(float)uStack_c0 + UVar25.x);
			}
			r = r + 1;
		} while (r != 0x12);
		bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_a8);
		fVar20 = (float)uStack_c0;
		fVar21 = (float)((ulong)uStack_c0 >> 0x20);
		if (bVar2) {
			UVar25 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_a8);
			fVar13 = UVar25.z;
			fVar17 = UVar25.y;
			uVar9 = (ulong)(uint)UVar25.x;
		}
		else {
			fVar17 = fVar20 * fVar20 + fVar21 * fVar21 + fVar23 * fVar23;
			if (fVar17 <= 0.0001) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar9 = (ulong)(uint)(pUVar7.upVector).x;
				fVar17 = (pUVar7.upVector).y;
				fVar13 = (pUVar7.upVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = SQRT(fVar17);
				if (fVar17 <= 1e-05) {
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar9._0_4_ = (pUVar7.zeroVector).x;
					uVar9._4_4_ = (pUVar7.zeroVector).y;
					fVar13 = (pUVar7.zeroVector).z;
				}
				else {
					fVar13 = fVar23 / fVar17;
					uVar9 = CONCAT44(fVar21 / fVar17,fVar20 / fVar17);
				}
				fVar17 = (float)(uVar9 >> 0x20);
			}
		}
		x = (float)uVar9;
		if (WStack_a8.kind == 4) {
			UVar25 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_a8);
			fVar13 = UVar25.z;
			fVar17 = UVar25.y;
			x = UVar25.x;
		}
		fVar24 = fVar20 * fVar20 + fVar21 * fVar21 + fVar23 * fVar23;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		uVar14._0_4_ = (pWVar8.Center).x;
		uVar14._4_4_ = (pWVar8.Center).y;
		z = (pWVar8.Center).z;
		if (0.0001 < fVar24) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar15 = SQRT(fVar24);
			if (fVar15 <= 1e-05) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar22._0_4_ = (pUVar7.zeroVector).x;
				uVar22._4_4_ = (pUVar7.zeroVector).y;
				fVar16 = (pUVar7.zeroVector).z;
			}
			else {
				fVar16 = fVar23 / fVar15;
				uVar22 = CONCAT44(fVar21 / fVar15,fVar20 / fVar15);
			}
			uVar14 = CONCAT44((float)uVar14._4_4_ + (float)((ulong)uVar22 >> 0x20) * 0.12 * 0.85, (float)(undefined4)uVar14 + (float)uVar22 * 0.12 * 0.85);
			z = z + fVar16 * 0.12 * 0.85;
		}
		if (__this_00 == null) goto LAB_02c479ec;
		fVar15 = (float)((ulong)uVar14 >> 0x20);
		UVar25 = UnityEngine_Transform.TransformPoint(__this_00,(float)uVar14,fVar15,z);
		UVar26 = UnityEngine_Transform.TransformDirection(__this_00,x,fVar17,fVar13);
		fVar17 = (float)NEON_ucvtf((uint)WStack_a8.energy);
		fVar13 = (float)iVar12 * 0.15 + (float)regionsGone * 0.35 + fVar17 / 400.0;
		fVar17 = fVar13;
		if (1.0 < fVar13) {
			fVar17 = 1.0;
		}
		if (fVar13 < 0.0) {
			fVar17 = 0.0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(after);
		if (bVar2) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(before);
			bVar3 = ~bVar2 & 1;
		}
		else {
			bVar3 = 0;
		}
		if ((uVar4 != 0) && (WStack_a8.kind == 5)) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			UVar25 = UnityEngine_Transform.TransformPoint(__this_00,(pWVar8.Center).x,(pWVar8.Center).y,(pWVar8.Center).z);
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar26 = UnityEngine_Transform.TransformDirection(__this_00,(pUVar7.forwardVector).x,(pUVar7.forwardVector).y, (pUVar7.forwardVector).z);
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar27.x = UVar26.x + (pUVar7.downVector).x * 0.5;
			UVar27.y = UVar26.y + (pUVar7.downVector).y * 0.5;
			UVar27.z = UVar26.z + (pUVar7.downVector).z * 0.5;
			Wardraft_Combat_Gore_GoreFx.Burst(this,UVar25,UVar27,1.0,regionsGone,iVar12,iVar11);
			UVar25 = UnityEngine_Transform.get_position(__this_00);
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar21 = (pUVar7.downVector).x;
			fVar20 = (pUVar7.downVector).y;
			fVar23 = (pUVar7.downVector).z;
			if (cRam0000000005e09255 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09255 = '\x01';
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar26 = UnityEngine_Transform.TransformDirection(__this_00,(pUVar7.backVector).x,(pUVar7.backVector).y, (pUVar7.backVector).z);
			dir.x = fVar21 + UVar26.x * 0.4;
			dir.y = fVar20 + UVar26.y * 0.4;
			dir.z = fVar23 + UVar26.z * 0.4;
			UVar26.y = UVar25.y + fVar20 * 0.25;
			UVar26.x = UVar25.x + fVar21 * 0.25;
			UVar26.z = UVar25.z + fVar23 * 0.25;
			Wardraft_Combat_Gore_GoreFx.Burst(this,UVar26,dir,0.7,0,0,iVar11);
			Wardraft_Combat_Gore_GoreFx.Bleed(this,__this_00,(UnityEngine_Vector3_o)(ZEXT412(0x3c23d70a) << 0x20), UnityEngine_Vector3.upVector,true,iVar11);
			Wardraft_Combat_Gore_GoreFx.Bleed(this,__this_00,(UnityEngine_Vector3_o)(ZEXT812(0x3ca3d70abe99999a) << 0x20), UnityEngine_Vector3.backVector,false,iVar11);
			return;
		}
		bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_a8);
		if ((bVar2) && ((WStack_a8.kind == 6 || (WStack_a8.kind == 1)))) {
			bVar1 = WStack_a8.energy;
			pWVar5 = Wardraft_Combat_Gore_GoreSettings.Get((ulong)bVar2);
			if (pWVar5 == null) goto LAB_02c479ec;
			bVar2 = pWVar5.bigSprayEnergy <= (int)(uint)bVar1;
		}
		else {
			bVar2 = false;
		}
		if (uVar4 != 0) {
			Wardraft_Combat_Gore_GoreFx.Burst(this,UVar25,UVar26,fVar17,regionsGone,iVar12,iVar11,bVar2);
		}
		if (bVar3 == 0) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(after);
			method_01 = extraout_x1_00;
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(before);
				method_01 = extraout_x1_01;
				if (bVar2) goto LAB_02c47620;
		LAB_02c47664:
				UVar25 = UnityEngine_Transform.get_position(__this_00);
				UVar27 = UnityEngine_Transform.get_up(__this_00);
				dir_00.x = UVar26.x * 0.6 + UVar27.x;
				dir_00.y = UVar26.y * 0.6 + UVar27.y;
				dir_00.z = UVar26.z * 0.6 + UVar27.z;
				Wardraft_Combat_Gore_GoreFx.Burst(this,UVar25,dir_00,0.7,0,0,iVar11);
				Wardraft_Combat_Gore_GoreFx.Bleed(this,__this_00,(UnityEngine_Vector3_o)(ZEXT412(0x3c23d70a) << 0x20), UnityEngine_Vector3.upVector,true,iVar11);
				method_01 = extraout_x1_04;
			}
			else {
		LAB_02c47620:
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_02;
				}
				uVar9 = Wardraft_Combat_Gore_HeadGore.Popped;
				if ((uVar9 & (after ^ 0xffffffffffffffff)) == 0) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar9 = Wardraft_Combat_Gore_HeadGore.Popped;
						method_01 = extraout_x1_03;
					}
					if ((uVar9 & (before ^ 0xffffffffffffffff)) != 0) goto LAB_02c47664;
				}
			}
		}
		else {
			UVar25 = UnityEngine_Transform.get_position(__this_00);
			Wardraft_Combat_Gore_GoreFx.Burst(this,UVar25,UVar26,0.6,0,0,iVar11);
			Wardraft_Combat_Gore_GoreFx.Bleed(this,__this_00,(UnityEngine_Vector3_o)(ZEXT412(0x3c23d70a) << 0x20), UnityEngine_Vector3.upVector,true,iVar11);
			method_01 = extraout_x1;
		}
		if ((uVar4 == 0) || (regionsGone < 1)) {
			if (regionsGone < 1) {
				if (iVar12 < 1) {
					return;
				}
				iVar12 = 0;
				goto LAB_02c47798;
			}
		}
		else {
			pUVar6 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view,method_01);
			if (view._ShownVisual_k__BackingField != 0) {
				after = view._ShownVisual_k__BackingField;
			}
			Wardraft_Combat_Gore_GoreFx.StickBits(this,pUVar6,before,after,iVar11);
			method_01 = extraout_x1_05;
		}
		iVar12 = 1;
		LAB_02c47798:
		if (view._ShotOff_k__BackingField == false) {
			pUVar6 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				__this_00 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view,method_02);
			}
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			uVar18 = (pWVar8.Center).x;
			uVar19 = (pWVar8.Center).y;
			fVar17 = (pWVar8.Center).z;
			UVar25.x = (float)uVar14 * 0.95 + (float)uVar18 * 0.05;
			UVar25.y = fVar15 * 0.95 + (float)uVar19 * 0.05;
			if (fVar24 <= 0.0001) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar7.upVector).x;
				fVar21 = (pUVar7.upVector).y;
				fVar23 = (pUVar7.upVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar24 = SQRT(fVar24);
				if (fVar24 <= 1e-05) {
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar20 = (pUVar7.zeroVector).x;
					fVar21 = (pUVar7.zeroVector).y;
					fVar23 = (pUVar7.zeroVector).z;
				}
				else {
					fVar23 = fVar23 / fVar24;
					fVar20 = fVar20 / fVar24;
					fVar21 = fVar21 / fVar24;
				}
			}
			UVar25.z = z * 0.95 + fVar17 * 0.05;
			localDir.y = fVar21;
			localDir.x = fVar20;
			localDir.z = fVar23;
			Wardraft_Combat_Gore_GoreFx.Bleed(this,__this_00,UVar25,localDir,false,iVar11);
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar10 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
				iVar11 = pWVar10.CraterBleeds;
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar10 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
				}
			}
			else {
				pWVar10 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
				iVar11 = pWVar10.CraterBleeds;
			}
			pWVar10.CraterBleeds = iVar11 + iVar12;
		}
		return;
	}

	public static void PlayBurst(GoreFx fx, GoreHeadView view, ulong before, ulong after, GoreHit hit, int owner)
	{
		byte bVar1;
		bool bVar2;
		byte bVar3;
		uint uVar4;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar8;
		ulong uVar9;
		Wardraft_Combat_Gore_GoreSystem_StaticFields *pWVar10;
		UnityEngine_Transform_o *this;
		int iVar11;
		int iVar12;
		uint r;
		float x;
		float fVar13;
		undefined8 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		float fVar20;
		float fVar21;
		undefined8 uVar22;
		float fVar23;
		float fVar24;
		float z;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Color_o UVar28;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o localDir;
		undefined8 uStack_c0;
		Wardraft_Combat_Gore_GoreHit_o WStack_a8;

		WStack_a8 = hit;
		if (view == null) {
		LAB_02c479ec:
			ThrowNullReferenceException();
		}
		this = view.headBone;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (bVar2) {
			return;
		}
		view.FxOwner = owner;
		UVar28 = Wardraft_Combat_Gore_GoreHeadView.get_MaskTint(view,method_00);
		if (fx == null) goto LAB_02c479ec;
		(fx.BurstTint).r = UVar28.r;
		(fx.BurstTint).g = UVar28.g;
		(fx.BurstTint).b = UVar28.b;
		(fx.BurstTint).a = UVar28.a;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar4 = Wardraft_Combat_Gore_HeadGore.Worsened(before,after);
		iVar12 = 0;
		iVar11 = 0;
		r = 0;
		pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
		uStack_c0._0_4_ = (pUVar7.zeroVector).x;
		uStack_c0._4_4_ = (pUVar7.zeroVector).y;
		fVar23 = (pUVar7.zeroVector).z;
		do {
			if ((uVar4 >> (ulong)(r & 0x1f) & 1) != 0) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Combat_Gore_HeadGore.StateOf(after,r);
				if (bVar3 != 2) {
					iVar11 = iVar11 + 1;
				}
				if (bVar3 == 2) {
					iVar12 = iVar12 + 1;
				}
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar25 = Wardraft_Combat_Gore_HeadGore.Axis(r);
				fVar23 = fVar23 + UVar25.z;
				uStack_c0 = CONCAT44((float)((ulong)uStack_c0 >> 0x20) + UVar25.y,(float)uStack_c0 + UVar25.x);
			}
			r = r + 1;
		} while (r != 0x12);
		bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_a8);
		fVar20 = (float)uStack_c0;
		fVar21 = (float)((ulong)uStack_c0 >> 0x20);
		if (bVar2) {
			UVar25 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_a8);
			fVar13 = UVar25.z;
			fVar17 = UVar25.y;
			uVar9 = (ulong)(uint)UVar25.x;
		}
		else {
			fVar17 = fVar20 * fVar20 + fVar21 * fVar21 + fVar23 * fVar23;
			if (fVar17 <= 0.0001) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar9 = (ulong)(uint)(pUVar7.upVector).x;
				fVar17 = (pUVar7.upVector).y;
				fVar13 = (pUVar7.upVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = SQRT(fVar17);
				if (fVar17 <= 1e-05) {
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar9._0_4_ = (pUVar7.zeroVector).x;
					uVar9._4_4_ = (pUVar7.zeroVector).y;
					fVar13 = (pUVar7.zeroVector).z;
				}
				else {
					fVar13 = fVar23 / fVar17;
					uVar9 = CONCAT44(fVar21 / fVar17,fVar20 / fVar17);
				}
				fVar17 = (float)(uVar9 >> 0x20);
			}
		}
		x = (float)uVar9;
		if (WStack_a8.kind == 4) {
			UVar25 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_a8);
			fVar13 = UVar25.z;
			fVar17 = UVar25.y;
			x = UVar25.x;
		}
		fVar24 = fVar20 * fVar20 + fVar21 * fVar21 + fVar23 * fVar23;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		uVar14._0_4_ = (pWVar8.Center).x;
		uVar14._4_4_ = (pWVar8.Center).y;
		z = (pWVar8.Center).z;
		if (0.0001 < fVar24) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar15 = SQRT(fVar24);
			if (fVar15 <= 1e-05) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar22._0_4_ = (pUVar7.zeroVector).x;
				uVar22._4_4_ = (pUVar7.zeroVector).y;
				fVar16 = (pUVar7.zeroVector).z;
			}
			else {
				fVar16 = fVar23 / fVar15;
				uVar22 = CONCAT44(fVar21 / fVar15,fVar20 / fVar15);
			}
			uVar14 = CONCAT44((float)uVar14._4_4_ + (float)((ulong)uVar22 >> 0x20) * 0.12 * 0.85, (float)(undefined4)uVar14 + (float)uVar22 * 0.12 * 0.85);
			z = z + fVar16 * 0.12 * 0.85;
		}
		if (this == null) goto LAB_02c479ec;
		fVar15 = (float)((ulong)uVar14 >> 0x20);
		UVar25 = UnityEngine_Transform.TransformPoint(this,(float)uVar14,fVar15,z);
		UVar26 = UnityEngine_Transform.TransformDirection(this,x,fVar17,fVar13);
		fVar17 = (float)NEON_ucvtf((uint)WStack_a8.energy);
		fVar13 = (float)iVar11 * 0.15 + (float)iVar12 * 0.35 + fVar17 / 400.0;
		fVar17 = fVar13;
		if (1.0 < fVar13) {
			fVar17 = 1.0;
		}
		if (fVar13 < 0.0) {
			fVar17 = 0.0;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(after);
		if (bVar2) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_HeadGore.Decapitated(before);
			bVar3 = ~bVar2 & 1;
		}
		else {
			bVar3 = 0;
		}
		if ((uVar4 != 0) && (WStack_a8.kind == 5)) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			UVar25 = UnityEngine_Transform.TransformPoint(this,(pWVar8.Center).x,(pWVar8.Center).y,(pWVar8.Center).z);
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar26 = UnityEngine_Transform.TransformDirection(this,(pUVar7.forwardVector).x,(pUVar7.forwardVector).y, (pUVar7.forwardVector).z);
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar27.x = UVar26.x + (pUVar7.downVector).x * 0.5;
			UVar27.y = UVar26.y + (pUVar7.downVector).y * 0.5;
			UVar27.z = UVar26.z + (pUVar7.downVector).z * 0.5;
			Wardraft_Combat_Gore_GoreFx.Burst(fx,UVar25,UVar27,1.0,iVar12,iVar11,owner);
			UVar25 = UnityEngine_Transform.get_position(this);
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar21 = (pUVar7.downVector).x;
			fVar20 = (pUVar7.downVector).y;
			fVar23 = (pUVar7.downVector).z;
			if (cRam0000000005e09255 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09255 = '\x01';
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar26 = UnityEngine_Transform.TransformDirection(this,(pUVar7.backVector).x,(pUVar7.backVector).y,(pUVar7.backVector).z);
			dir.x = fVar21 + UVar26.x * 0.4;
			dir.y = fVar20 + UVar26.y * 0.4;
			dir.z = fVar23 + UVar26.z * 0.4;
			UVar26.y = UVar25.y + fVar20 * 0.25;
			UVar26.x = UVar25.x + fVar21 * 0.25;
			UVar26.z = UVar25.z + fVar23 * 0.25;
			Wardraft_Combat_Gore_GoreFx.Burst(fx,UVar26,dir,0.7,0,0,owner);
			Wardraft_Combat_Gore_GoreFx.Bleed(fx,this,(UnityEngine_Vector3_o)(ZEXT412(0x3c23d70a) << 0x20), UnityEngine_Vector3.upVector,true,owner);
			Wardraft_Combat_Gore_GoreFx.Bleed(fx,this,(UnityEngine_Vector3_o)(ZEXT812(0x3ca3d70abe99999a) << 0x20), UnityEngine_Vector3.backVector,false,owner);
			return;
		}
		bVar2 = Wardraft_Combat_Gore_GoreHit.get_Valid(&WStack_a8);
		if ((bVar2) && ((WStack_a8.kind == 6 || (WStack_a8.kind == 1)))) {
			bVar1 = WStack_a8.energy;
			pWVar5 = Wardraft_Combat_Gore_GoreSettings.Get((ulong)bVar2);
			if (pWVar5 == null) goto LAB_02c479ec;
			bVar2 = pWVar5.bigSprayEnergy <= (int)(uint)bVar1;
		}
		else {
			bVar2 = false;
		}
		if (uVar4 != 0) {
			Wardraft_Combat_Gore_GoreFx.Burst(fx,UVar25,UVar26,fVar17,iVar12,iVar11,owner,bVar2);
		}
		if (bVar3 == 0) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(after);
			method_01 = extraout_x1_00;
			if (bVar2) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_HeadGore.Obliterated(before);
				method_01 = extraout_x1_01;
				if (bVar2) goto LAB_02c47620;
		LAB_02c47664:
				UVar25 = UnityEngine_Transform.get_position(this);
				UVar27 = UnityEngine_Transform.get_up(this);
				dir_00.x = UVar26.x * 0.6 + UVar27.x;
				dir_00.y = UVar26.y * 0.6 + UVar27.y;
				dir_00.z = UVar26.z * 0.6 + UVar27.z;
				Wardraft_Combat_Gore_GoreFx.Burst(fx,UVar25,dir_00,0.7,0,0,owner);
				Wardraft_Combat_Gore_GoreFx.Bleed(fx,this,(UnityEngine_Vector3_o)(ZEXT412(0x3c23d70a) << 0x20), UnityEngine_Vector3.upVector,true,owner);
				method_01 = extraout_x1_04;
			}
			else {
		LAB_02c47620:
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_02;
				}
				uVar9 = Wardraft_Combat_Gore_HeadGore.Popped;
				if ((uVar9 & (after ^ 0xffffffffffffffff)) == 0) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar9 = Wardraft_Combat_Gore_HeadGore.Popped;
						method_01 = extraout_x1_03;
					}
					if ((uVar9 & (before ^ 0xffffffffffffffff)) != 0) goto LAB_02c47664;
				}
			}
		}
		else {
			UVar25 = UnityEngine_Transform.get_position(this);
			Wardraft_Combat_Gore_GoreFx.Burst(fx,UVar25,UVar26,0.6,0,0,owner);
			Wardraft_Combat_Gore_GoreFx.Bleed(fx,this,(UnityEngine_Vector3_o)(ZEXT412(0x3c23d70a) << 0x20), UnityEngine_Vector3.upVector,true,owner);
			method_01 = extraout_x1;
		}
		if ((uVar4 == 0) || (iVar12 < 1)) {
			if (iVar12 < 1) {
				if (iVar11 < 1) {
					return;
				}
				iVar11 = 0;
				goto LAB_02c47798;
			}
		}
		else {
			pUVar6 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view,method_01);
			if (view._ShownVisual_k__BackingField != 0) {
				after = view._ShownVisual_k__BackingField;
			}
			Wardraft_Combat_Gore_GoreFx.StickBits(fx,pUVar6,before,after,owner);
			method_01 = extraout_x1_05;
		}
		iVar11 = 1;
		LAB_02c47798:
		if (view._ShotOff_k__BackingField == false) {
			pUVar6 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				this = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view,method_02);
			}
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			uVar18 = (pWVar8.Center).x;
			uVar19 = (pWVar8.Center).y;
			fVar17 = (pWVar8.Center).z;
			UVar25.x = (float)uVar14 * 0.95 + (float)uVar18 * 0.05;
			UVar25.y = fVar15 * 0.95 + (float)uVar19 * 0.05;
			if (fVar24 <= 0.0001) {
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar7.upVector).x;
				fVar21 = (pUVar7.upVector).y;
				fVar23 = (pUVar7.upVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar24 = SQRT(fVar24);
				if (fVar24 <= 1e-05) {
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar20 = (pUVar7.zeroVector).x;
					fVar21 = (pUVar7.zeroVector).y;
					fVar23 = (pUVar7.zeroVector).z;
				}
				else {
					fVar23 = fVar23 / fVar24;
					fVar20 = fVar20 / fVar24;
					fVar21 = fVar21 / fVar24;
				}
			}
			UVar25.z = z * 0.95 + fVar17 * 0.05;
			localDir.y = fVar21;
			localDir.x = fVar20;
			localDir.z = fVar23;
			Wardraft_Combat_Gore_GoreFx.Bleed(fx,this,UVar25,localDir,false,owner);
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar10 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
				iVar12 = pWVar10.CraterBleeds;
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar10 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
				}
			}
			else {
				pWVar10 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
				iVar12 = pWVar10.CraterBleeds;
			}
			pWVar10.CraterBleeds = iVar12 + iVar11;
		}
		return;
	}

	public static void Init()
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreSystem_c *method_00;
		System_Action_CorpseView__o *pSVar3;
		System_Action_o *pSVar4;
		System_Action_o **ppSVar5;
		Wardraft_Combat_Gore_GoreFx_o *this;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		Wardraft_Combat_Gore_GoreSystem_StaticFields *pWVar9;
		System_Collections_Generic_List_CorpseView__c *pSVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_CorpseView__o *pSVar14;
		Wardraft_Combat_Gore_GoreSystem___c_o *object;
		Wardraft_Combat_PlayerCombatState_o *p;
		UnityEngine_Object_o *x_00;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
		if (pWVar9.hooked != false) {
			return;
		}
		method_00 = Wardraft_Combat_Gore_GoreSystem_TypeInfo;
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
			pWVar9 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
		}
		pWVar9.hooked = true;
		Wardraft_Combat_Gore_GoreSystem.HookHalfFace(method_00);
		pSVar3 = func_0x02600c80(System_Action<CorpseView>_TypeInfo);
		System_Action<object>.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_OnCorpseShown__, 0x0);
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CorpseView.add_Shown(pSVar3);
		pSVar3 = func_0x02600c80(System_Action<CorpseView>_TypeInfo);
		System_Action<object>.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_OnCorpseHidden__, 0x0);
		Wardraft_Combat_CorpseView.add_Hidden(pSVar3);
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,0x0, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_OnEntitlementChanged__);
		Wardraft_Arsenal_GorePackEntitlement.add_Changed(pSVar4);
		if ((Wardraft_Combat_Gore_GoreSystem_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Combat_Gore_GoreSystem_<>c.__9__37_0;
		if (pSVar4 == null) {
			if ((Wardraft_Combat_Gore_GoreSystem_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Combat_Gore_GoreSystem_<>c.__9;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,object, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_<>c_<Init>b__37_0__);
			ppSVar5 = &Wardraft_Combat_Gore_GoreSystem_<>c.__9__37_0;
			*ppSVar5 = pSVar4;
			func_0x026009b8(ppSVar5,pSVar4);
		}
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_ScreenFx.add_EffectsReset(pSVar4);
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
		if (bVar2) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Combat_Gore_GoreFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(this,null);
			if (bVar2) {
				if (this == null) goto LAB_02c48100;
				if (this._Prewarmed_k__BackingField == false) {
					Wardraft_Combat_Gore_GoreFx.Prewarm(this);
				}
			}
		}
		else {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_Gore_GoreSystem.DisplayNeedsFx == false) {
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreFx.Shutdown();
			}
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar14 = Wardraft_Combat_CorpseView.all;
		if (pSVar14 != null) {
			pSVar10 = pSVar14.klass;
			uVar1._0_1_ = (pSVar10._2).rank;
			uVar1._1_1_ = (pSVar10._2).minimumAlignment;
			uVar12 = (ulong)uVar1;
			if (uVar12 != 0) {
				piVar13 = &((pSVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<CorpseView>_TypeInfo) {
						pVVar6 = &(pSVar10.vtable)._0_Equals + *piVar13;
						goto LAB_02c47f24;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar14,System_Collections_Generic_IEnumerable<CorpseView>_TypeInfo,0);
		LAB_02c47f24:
			plVar7 = (long *)(*pVVar6.methodPtr)(pSVar14,pVVar6.method);
			do {
				lVar11 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar8 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_02c47f9c;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c47f9c:
				uVar12 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((uVar12 & 1) == 0) {
					if (plVar7 == (long *)0x0) {
						return;
					}
					lVar11 = *plVar7;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 == 0) goto LAB_02c480b8;
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					goto LAB_02c480a0;
				}
				lVar11 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_CorpseView__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<CorpseView>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_02c47ff8;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *) func_0x025e35b8(plVar7,System_Collections_Generic_IEnumerator<CorpseView>_TypeInfo,0);
		LAB_02c47ff8:
				x = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if (*(char *)((long)&x[5].klass + 4) != '\0') {
						x_00 = x[5].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
						if (bVar2) {
							p = x[5].monitor;
							method_01 = extraout_x1;
							if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_01 = extraout_x1_00;
							}
							Wardraft_Combat_Gore_GoreSystem.Refresh(p,method_01);
						}
					}
				}
			} while( true );
		}
		LAB_02c48100:
		ThrowNullReferenceException();
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_02c480a0:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
				goto LAB_02c480d4;
			}
		}
		LAB_02c480b8:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_02c480d4:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		return;
	}

	private static void OnEntitlementChanged()
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreFx_o *this;
		VirtualInvokeData *pVVar3;
		long *plVar4;
		undefined8 *puVar5;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Collections_Generic_List_CorpseView__c *pSVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		System_Collections_Generic_List_CorpseView__o *pSVar10;
		Wardraft_Combat_PlayerCombatState_o *p;
		UnityEngine_Object_o *x_00;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
		if (bVar2) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Combat_Gore_GoreFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(this,null);
			if (bVar2) {
				if (this == null) goto LAB_02c48100;
				if (this._Prewarmed_k__BackingField == false) {
					Wardraft_Combat_Gore_GoreFx.Prewarm(this);
				}
			}
		}
		else {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_Gore_GoreSystem.DisplayNeedsFx == false) {
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreFx.Shutdown();
			}
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_Combat_CorpseView.all;
		if (pSVar10 != null) {
			pSVar6 = pSVar10.klass;
			uVar1._0_1_ = (pSVar6._2).rank;
			uVar1._1_1_ = (pSVar6._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pSVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IEnumerable<CorpseView>_TypeInfo) {
						pVVar3 = &(pSVar6.vtable)._0_Equals + *piVar9;
						goto LAB_02c47f24;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pSVar10,System_Collections_Generic_IEnumerable<CorpseView>_TypeInfo,0);
		LAB_02c47f24:
			plVar4 = (long *)(*pVVar3.methodPtr)(pSVar10,pVVar3.method);
			do {
				lVar7 = *plVar4;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
							goto LAB_02c47f9c;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c47f9c:
				uVar8 = (*(code *)*puVar5)(plVar4,puVar5[1]);
				if ((uVar8 & 1) == 0) {
					if (plVar4 == (long *)0x0) {
						return;
					}
					lVar7 = *plVar4;
					uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
					if (uVar8 == 0) goto LAB_02c480b8;
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					goto LAB_02c480a0;
				}
				lVar7 = *plVar4;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_CorpseView__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerator<CorpseView>_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
							goto LAB_02c47ff8;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar5 = (undefined8 *) func_0x025e35b8(plVar4,System_Collections_Generic_IEnumerator<CorpseView>_TypeInfo,0);
		LAB_02c47ff8:
				x = (*(code *)*puVar5)(plVar4,puVar5[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if (*(char *)((long)&x[5].klass + 4) != '\0') {
						x_00 = x[5].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
						if (bVar2) {
							p = x[5].monitor;
							method_00 = extraout_x1;
							if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_00 = extraout_x1_00;
							}
							Wardraft_Combat_Gore_GoreSystem.Refresh(p,method_00);
						}
					}
				}
			} while( true );
		}
		LAB_02c48100:
		ThrowNullReferenceException();
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar9 = piVar9 + 4;
			if (uVar8 == 0) break;
		LAB_02c480a0:
			if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
				puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
				goto LAB_02c480d4;
			}
		}
		LAB_02c480b8:
		puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_IDisposable_TypeInfo,0);
		LAB_02c480d4:
		(*(code *)*puVar5)(plVar4,puVar5[1]);
		return;
	}

	public static bool BodyShowing(int actor)
	{
		undefined4 uVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		int iVar5;
		System_Collections_Generic_HashSet_int__o *pSVar6;
		VirtualInvokeData *pVVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar14;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar15;
		int iVar16;
		uint uVar17;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreSystem_TypeInfo,method);
		}
		pMVar4 = Method_System_Collections_Generic_HashSet<int>_Contains__;
		pSVar6 = Wardraft_Combat_Gore_GoreSystem.bodiesShowing;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_04683804(pSVar6,actor, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<int>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar9 = pSVar6._buckets;
			if (pSVar9 == null) {
		LAB_0467f0dc:
				ThrowNullReferenceException();
			}
			uVar17 = (uint)pSVar9.Length;
			iVar16 = 0;
			if (uVar17 != 0) {
				iVar16 = iVar5 / (int)uVar17;
			}
			uVar3 = iVar5 - iVar16 * uVar17;
			if (uVar17 <= uVar3) {
		LAB_0467f09c:
				ThrowIndexOutOfRangeException();
			}
			uVar17 = pSVar9[(int)uVar3] - 1;
			if (-1 < (int)uVar17) {
				pSVar15 = pSVar6._slots;
				if (pSVar15 == null) goto LAB_0467f0dc;
				uVar10 = pSVar15.Length;
				iVar16 = 0;
				do {
					if ((uint)uVar10 <= uVar17) goto LAB_0467f09c;
					if ((&pSVar15[0].hashCode)[(ulong)uVar17 * 3] == iVar5) {
						pSVar14 = pSVar6._comparer;
						if (pSVar14 == null) goto LAB_0467f0dc;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x20);
						uVar1 = *(undefined4 *)((long)&pSVar15[0].value + (ulong)uVar17 * 0xc);
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar11 = pSVar14.klass;
						uVar2._0_1_ = (pSVar11._2).rank;
						uVar2._1_1_ = (pSVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar2;
						if (uVar12 != 0) {
							piVar13 = &((pSVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == pIVar8) {
									pVVar7 = pSVar11.vtable + *piVar13;
									goto LAB_0467f038;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar14,pIVar8,0);
		LAB_0467f038:
						uVar12 = (*pVVar7.methodPtr)(pSVar14,uVar1,actor,pVVar7.method);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = pSVar15.Length;
					}
					if ((int)(uint)uVar10 <= iVar16) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,pMVar4);
					}
					if ((uint)uVar10 <= uVar17) goto LAB_0467f09c;
					uVar17 = (&pSVar15[0].next)[(ulong)uVar17 * 3];
					iVar16 = iVar16 + 1;
				} while (-1 < (int)uVar17);
			}
		}
		return false;
	}

	public static void TestBodyShowing(int actor, bool showing)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		int iVar4;
		MethodInfo *pMVar5;
		int iVar6;
		System_Collections_Generic_HashSet_int__o *pSVar7;
		VirtualInvokeData *pVVar8;
		System_InvalidOperationException_o *pSVar9;
		System_String_o *pSVar10;
		Il2CppClass *pIVar11;
		long lVar12;
		uint uVar13;
		System_Int32_array *pSVar14;
		ulonglong uVar15;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar16;
		ulong uVar17;
		ulong uVar18;
		int *piVar19;
		int *piVar20;
		uint uVar21;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar22;
		uint uVar23;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar24;
		int iVar25;
		ulong uVar26;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar5 = Method_System_Collections_Generic_HashSet<int>_Remove__;
		pSVar7 = Wardraft_Combat_Gore_GoreSystem.bodiesShowing;
		if (!showing) {
			if (pSVar7._buckets != null) {
				iVar6 = FUN_04683804(pSVar7,actor, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<int>_Remove__ + 0x20) + 0xc0) + 0xb0));
				pSVar14 = pSVar7._buckets;
				if (pSVar14 == null) {
		LAB_0467f3a0:
					ThrowNullReferenceException();
				}
				uVar23 = (uint)pSVar14.Length;
				iVar25 = 0;
				if (uVar23 != 0) {
					iVar25 = iVar6 / (int)uVar23;
				}
				uVar21 = iVar6 - iVar25 * uVar23;
				if (uVar23 <= uVar21) {
		LAB_0467f360:
					ThrowIndexOutOfRangeException();
				}
				uVar23 = pSVar14[(int)uVar21] - 1;
				if (-1 < (int)uVar23) {
					pSVar24 = pSVar7._slots;
					if (pSVar24 == null) goto LAB_0467f3a0;
					uVar15 = pSVar24.Length;
					iVar25 = 0;
					uVar18 = 0xffffffff;
					do {
						if ((uint)uVar15 <= uVar23) goto LAB_0467f360;
						piVar20 = &pSVar24[0].hashCode + (ulong)uVar23 * 3;
						uVar26 = (ulong)uVar23;
						if (*piVar20 == iVar6) {
							pSVar22 = pSVar7._comparer;
							if (pSVar22 == null) goto LAB_0467f3a0;
							pIVar11 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x20);
							uVar1 = *(undefined4 *)((long)&pSVar24[0].value + uVar26 * 0xc);
							if (((pIVar11._2).field_0x6d & 1) == 0) {
								pIVar11 = func_0x025e34b4(pIVar11);
							}
							pSVar16 = pSVar22.klass;
							uVar2._0_1_ = (pSVar16._2).rank;
							uVar2._1_1_ = (pSVar16._2).minimumAlignment;
							uVar17 = (ulong)uVar2;
							if (uVar17 != 0) {
								piVar19 = &((pSVar16._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == pIVar11)
									{
										pVVar8 = pSVar16.vtable + *piVar19;
										goto LAB_0467f224;
									}
									uVar17 = uVar17 - 1;
									piVar19 = piVar19 + 4;
								} while (uVar17 != 0);
							}
							pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar22,pIVar11,0);
		LAB_0467f224:
							uVar17 = (*pVVar8.methodPtr)(pSVar22,uVar1,actor,pVVar8.method);
							if ((uVar17 & 1) != 0) {
								if ((int)(uint)uVar18 < 0) {
									uVar13 = (uint)pSVar24.Length;
									if (uVar13 <= uVar23) goto LAB_0467f360;
									pSVar14 = pSVar7._buckets;
									if (pSVar14 == null) goto LAB_0467f3a0;
									if ((uint)pSVar14.Length <= uVar21) goto LAB_0467f360;
									pSVar14[(int)uVar21] = (&pSVar24[0].next)[uVar26 * 3] + 1;
								}
								else {
									uVar13 = (uint)pSVar24.Length;
									if ((uVar13 <= uVar23) || (uVar13 <= (uint)uVar18)) goto LAB_0467f360;
									(&pSVar24[0].next)[uVar18 * 3] = (&pSVar24[0].next)[uVar26 * 3];
								}
								if (uVar23 < uVar13) {
									*piVar20 = -1;
									(&pSVar24[0].next)[uVar26 * 3] = pSVar7._freeList;
									iVar6 = pSVar7._count + -1;
									pSVar7._count = iVar6;
									pSVar7._version = pSVar7._version + 1;
									if (iVar6 == 0) {
										uVar23 = 0xffffffff;
										pSVar7._lastIndex = 0;
									}
									pSVar7._freeList = uVar23;
									return;
								}
								goto LAB_0467f360;
							}
							uVar15 = pSVar24.Length;
						}
						if ((int)(uint)uVar15 <= iVar25) {
							func_0x02600a20(&System_InvalidOperationException_TypeInfo);
							pSVar9 = func_0x02600c80();
							pSVar10 = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
							System_InvalidOperationException.ctor(pSVar9,pSVar10);
							FUN_02600b5c(pSVar9,pMVar5);
						}
						if ((uint)uVar15 <= uVar23) goto LAB_0467f360;
						uVar13 = (&pSVar24[0].next)[uVar26 * 3];
						iVar25 = iVar25 + 1;
						uVar18 = (ulong)uVar23;
						uVar23 = uVar13;
					} while (-1 < (int)uVar13);
				}
			}
			return;
		}
		lVar12 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<int>_Add__ + 0x20) + 0xc0) + 0xa8);
		if (pSVar7._buckets == null) {
			FUN_04681584(pSVar7,0,*(undefined8 *)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0x70));
		}
		iVar6 = FUN_04683804(pSVar7,actor, *(undefined8 *)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0xb0));
		pSVar14 = pSVar7._buckets;
		if (pSVar14 == null) goto LAB_04681b40;
		uVar23 = (uint)pSVar14.Length;
		iVar25 = 0;
		if (uVar23 != 0) {
			iVar25 = iVar6 / (int)uVar23;
		}
		uVar21 = iVar6 - iVar25 * uVar23;
		if (uVar21 < uVar23) {
			pSVar24 = pSVar7._slots;
			uVar23 = pSVar14[(int)uVar21] - 1;
			if (-1 < (int)uVar23) {
				if (pSVar24 == null) goto LAB_04681b40;
				uVar15 = pSVar24.Length;
				iVar25 = 0;
				do {
					if ((uint)uVar15 <= uVar23) goto LAB_04681b00;
					if ((&pSVar24[0].hashCode)[(ulong)uVar23 * 3] == iVar6) {
						pSVar22 = pSVar7._comparer;
						if (pSVar22 == null) goto LAB_04681b40;
						pIVar11 = *(Il2CppClass **)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0x20);
						uVar1 = *(undefined4 *)((long)&pSVar24[0].value + (ulong)uVar23 * 0xc);
						if (((pIVar11._2).field_0x6d & 1) == 0) {
							pIVar11 = func_0x025e34b4(pIVar11);
						}
						pSVar16 = pSVar22.klass;
						uVar3._0_1_ = (pSVar16._2).rank;
						uVar3._1_1_ = (pSVar16._2).minimumAlignment;
						uVar18 = (ulong)uVar3;
						if (uVar18 != 0) {
							piVar20 = &((pSVar16._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == pIVar11) {
									pVVar8 = pSVar16.vtable + *piVar20;
									goto LAB_04681998;
								}
								uVar18 = uVar18 - 1;
								piVar20 = piVar20 + 4;
							} while (uVar18 != 0);
						}
						pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pSVar22,pIVar11,0);
		LAB_04681998:
						uVar18 = (*pVVar8.methodPtr)(pSVar22,uVar1,actor,pVVar8.method);
						if ((uVar18 & 1) != 0) {
							return;
						}
						uVar15 = pSVar24.Length;
					}
					if ((int)(uint)uVar15 <= iVar25) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						pSVar9 = func_0x02600c80();
						pSVar10 = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(pSVar9,pSVar10);
						FUN_02600b5c(pSVar9,lVar12);
					}
					if ((uint)uVar15 <= uVar23) goto LAB_04681b00;
					uVar23 = (&pSVar24[0].next)[(ulong)uVar23 * 3];
					iVar25 = iVar25 + 1;
				} while (-1 < (int)uVar23);
			}
			uVar23 = pSVar7._freeList;
			if ((int)uVar23 < 0) {
				if (pSVar24 == null) goto LAB_04681b40;
				uVar23 = pSVar7._lastIndex;
				if (uVar23 == (uint)pSVar24.Length) {
					FUN_0468165c(pSVar7,*(undefined8 *)(*(long *)(*(long *)(lVar12 + 0x20) + 0xc0) + 0x1a8));
					if (pSVar7._buckets == null) goto LAB_04681b40;
					uVar23 = pSVar7._lastIndex;
					pSVar24 = pSVar7._slots;
					iVar25 = (int)pSVar7._buckets.Length;
					pSVar7._lastIndex = uVar23 + 1;
					if (pSVar24 == null) goto LAB_04681b40;
					iVar4 = 0;
					if (iVar25 != 0) {
						iVar4 = iVar6 / iVar25;
					}
					uVar21 = iVar6 - iVar4 * iVar25;
				}
				else {
					pSVar7._lastIndex = uVar23 + 1;
				}
			}
			else {
				if (pSVar24 == null) goto LAB_04681b40;
				if ((uint)pSVar24.Length <= uVar23) goto LAB_04681b00;
				pSVar7._freeList = (&pSVar24[0].next)[(ulong)uVar23 * 3];
			}
			if (uVar23 < (uint)pSVar24.Length) {
				(&pSVar24[0].hashCode)[(long)(int)uVar23 * 3] = iVar6;
				*(int *)((long)&pSVar24[0].value + (long)(int)uVar23 * 0xc) = actor;
				pSVar14 = pSVar7._buckets;
				if (pSVar14 == null) {
		LAB_04681b40:
					ThrowNullReferenceException();
				}
				if (uVar21 < (uint)pSVar14.Length) {
					(&pSVar24[0].next)[(long)(int)uVar23 * 3] = pSVar14[(int)uVar21] + -1;
					pSVar14[(int)uVar21] = uVar23 + 1;
					pSVar7._count = pSVar7._count + 1;
					pSVar7._version = pSVar7._version + 1;
					return;
				}
			}
		}
		LAB_04681b00:
		ThrowIndexOutOfRangeException();
	}

	private static void OnCorpseShown(CorpseView c)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		bool bVar5;
		System_Collections_Generic_HashSet_int__o *this;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		uint uVar7;
		Wardraft_Combat_PlayerCombatState_o *p;
		Wardraft_Combat_CorpseView_o *corpse;
		ulonglong before;
		ulonglong after;
		Wardraft_Combat_Gore_GoreHit_o hit;
		Wardraft_Combat_Gore_GoreHit_o WStack_38;

		if (c != null) {
			p = c._Owner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar5 = UnityEngine_Object.op_Equality(p,null);
			if (!bVar5) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((p == null) || (this = Wardraft_Combat_Gore_GoreSystem.bodiesShowing, this == null)) goto LAB_02c48470;
				System_Collections_Generic_HashSet<int>.Add(this,p._Actor_k__BackingField, Method_System_Collections_Generic_HashSet<int>_Add__);
				pWVar6 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar6,null);
				if (bVar5) {
					if (pWVar6 == null) goto LAB_02c48470;
					pWVar6.halfFace = 0;
					pWVar6.drawSide = 0;
					pWVar6.slicedBits = 0;
					Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar6,0,true,in_x3);
				}
				if ((p._HeadMask_k__BackingField != 0) || (p._HalfFace_k__BackingField != 0)) {
					if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (p != null) {
						corpse = p.corpse;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_01 = 0x0;
						bVar5 = UnityEngine_Object.op_Inequality(corpse,null);
						if (bVar5) {
							if (corpse == null) goto LAB_02c45b70;
							if (corpse.active != false) {
								bVar5 = p.PendingGoreFx;
								bVar2 = p._IsLocal_k__BackingField;
								p.PendingGoreFx = false;
								if (bVar5 != false) {
									method_00 = extraout_x1;
									if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										method_00 = extraout_x1_00;
									}
									Wardraft_Combat_Gore_GoreSystem.PlaySounds(p,method_00);
								}
								if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
								if (bVar4) {
									if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar6 = Wardraft_Combat_Gore_GoreSystem.ViewOf(corpse,p,method_01);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar4 = UnityEngine_Object.op_Equality(pWVar6,null);
									if (!bVar4) {
										if (pWVar6 == null) goto LAB_02c45b70;
										pWVar6.HideNearCamera = bVar2;
										bVar3 = p._HalfFace_k__BackingField;
										uVar1 = pWVar6.halfFace;
										uVar7 = (uint)bVar3;
										if (3 < uVar7) {
											uVar7 = 0;
										}
										if (uVar7 != uVar1) {
											pWVar6.halfFace = uVar7;
										}
										WStack_38 = p._LastGore_k__BackingField;
										before = pWVar6._Shown_k__BackingField;
										Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar6,p._HeadMask_k__BackingField,&WStack_38,uVar1 != bVar3,in_x4);
										if (bVar5 != false) {
											after = p._HeadMask_k__BackingField;
											hit = p._LastGore_k__BackingField;
											if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Combat_Gore_GoreSystem.Effects(p,pWVar6,before,after,hit,in_x5);
										}
									}
								}
								else {
									pWVar6 =  UnityEngine_Component.GetComponent<object>(corpse,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar5 = UnityEngine_Object.op_Inequality(pWVar6,null);
									if (bVar5) {
										if (pWVar6 == null) goto LAB_02c45b70;
										pWVar6.halfFace = 0;
										pWVar6.drawSide = 0;
										pWVar6.slicedBits = 0;
										Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar6,0,true,in_x3);
									}
								}
							}
						}
						return;
					}
		LAB_02c45b70:
					ThrowNullReferenceException();
				}
			}
			return;
		}
		LAB_02c48470:
		ThrowNullReferenceException();
	}

	private static void OnCorpseHidden(CorpseView c)
	{
		uint uVar1;
		int iVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_00;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_01;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_02;
		Wardraft_Combat_Gore_GoreFx_o *this;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		System_Collections_Generic_HashSet_int__o *__this_01;
		Wardraft_Combat_Gore_GoreFx_o *__this_02;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *b;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar4;
		Wardraft_Combat_Gore_GoreFx_Gib_o *pWVar5;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *pWVar6;
		Wardraft_Combat_Gore_GoreFx_PendingDecal_array *pWVar7;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar8;
		bool *pbVar9;
		Wardraft_Combat_PlayerCombatState_o *pWVar10;
		ulong uVar11;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar12;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar13;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar14;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar15;
		uint uVar16;
		long lVar17;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar18;

		if (c == null) {
		LAB_02c48674:
			ThrowNullReferenceException();
		}
		__this_00 =  UnityEngine_Component.GetComponent<object>(c,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar3) {
			if (__this_00 == null) goto LAB_02c48674;
			__this_00.halfFace = 0;
			__this_00.drawSide = 0;
			__this_00.slicedBits = 0;
			Wardraft_Combat_Gore_GoreHeadView.Apply(__this_00,0,true,in_x3);
		}
		pWVar10 = c._Owner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar3) {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((c._Owner_k__BackingField == null) || (__this_01 = Wardraft_Combat_Gore_GoreSystem.bodiesShowing, __this_01 == null)) goto LAB_02c48674;
			System_Collections_Generic_HashSet<int>.Remove(__this_01,c._Owner_k__BackingField._Actor_k__BackingField, Method_System_Collections_Generic_HashSet<int>_Remove__);
		}
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Combat_Gore_GoreFx.get_Exists();
		if (bVar3) {
			pWVar10 = c._Owner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar3) {
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((c._Owner_k__BackingField != null) && (__this_02 = Wardraft_Combat_Gore_GoreFx.instance, __this_02 != null)) {
					iVar2 = c._Owner_k__BackingField._Actor_k__BackingField;
					method_00 = 0x0;
					pWVar4 = __this_02.decals;
					if (pWVar4 != null) {
						lVar17 = 0;
						uVar11 = 0;
						this = __this_02;
						do {
							uVar1 = (uint)pWVar4.Length;
							if ((long)(int)uVar1 <= (long)uVar11) {
								pWVar7 = __this_02.pending;
								if (pWVar7 != null) {
									uVar1 = (uint)pWVar7.Length;
									if ((long)((ulong)uVar1 << 0x20) < 1) goto LAB_02c2e30c;
									uVar11 = 0;
									pbVar9 = &pWVar7[0].live;
									goto LAB_02c2e2e4;
								}
								break;
							}
							if (uVar1 <= uVar11) goto LAB_02c2e528;
							if (((&pWVar4[0].live)[lVar17] != false) && (*(int *)((long)&pWVar4[0].owner + lVar17) == iVar2)) {
								(&pWVar4[0].live)[lVar17] = false;
								Wardraft_Combat_Gore_GoreFx.WriteDecal(__this_02,(int)uVar11,method_00);
								pWVar4 = __this_02.decals;
								__this_02.decalsDirty = true;
								this = extraout_x0;
							}
							uVar11 = uVar11 + 1;
							lVar17 = lVar17 + 0x4c;
						} while (pWVar4 != null);
					}
					goto LAB_02c2e524;
				}
				goto LAB_02c48674;
			}
		}
		return;
		while( true ) {
			if (*(int *)(pbVar9 + -8) == iVar2) {
				*pbVar9 = false;
			}
			uVar11 = uVar11 + 1;
			pbVar9 = pbVar9 + 0x38;
			if ((long)(int)uVar1 <= (long)uVar11) break;
		LAB_02c2e2e4:
			if (uVar1 <= uVar11) goto LAB_02c2e528;
		}
		LAB_02c2e30c:
		pWVar12 = __this_02.gibs;
		if (pWVar12 != null) {
			uVar1 = (uint)pWVar12.Length;
			if (0 < (int)uVar1) {
				uVar16 = 0;
				do {
					if (uVar1 <= uVar16) goto LAB_02c2e528;
					pWVar5 = pWVar12[(int)uVar16];
					if (pWVar5 == null) goto LAB_02c2e524;
					if ((pWVar5.live != false) && (pWVar5.owner == iVar2)) {
						pWVar5.live = false;
						if (pWVar5.go == null) goto LAB_02c2e524;
						method_00 = 0x0;
						UnityEngine_GameObject.SetActive(pWVar5.go,false);
						this = extraout_x0_00;
					}
					uVar1 = (uint)pWVar12.Length;
					uVar16 = uVar16 + 1;
				} while ((int)uVar16 < (int)uVar1);
			}
			pWVar13 = __this_02.bursts;
			if (pWVar13 != null) {
				uVar1 = (uint)pWVar13.Length;
				if (0 < (int)uVar1) {
					uVar16 = 0;
					do {
						if (uVar1 <= uVar16) goto LAB_02c2e528;
						pWVar18 = pWVar13[(int)uVar16];
						if (pWVar18 == null) goto LAB_02c2e524;
						if (pWVar18.owner == iVar2) {
							if (pWVar18.mist == null) goto LAB_02c2e524;
							UnityEngine_ParticleSystem.Stop(pWVar18.mist,true,0);
							if (pWVar18.drops == null) goto LAB_02c2e524;
							UnityEngine_ParticleSystem.Stop(pWVar18.drops,true,0);
							if (pWVar18.spray == null) goto LAB_02c2e524;
							method_00 = 0x0;
							UnityEngine_ParticleSystem.Stop(pWVar18.spray,true,0);
							this = extraout_x0_01;
						}
						uVar1 = (uint)pWVar13.Length;
						uVar16 = uVar16 + 1;
					} while ((int)uVar16 < (int)uVar1);
				}
				pWVar14 = __this_02.bleeders;
				if (pWVar14 != null) {
					uVar1 = (uint)pWVar14.Length;
					if (0 < (int)uVar1) {
						uVar16 = 0;
						do {
							if (uVar1 <= uVar16) goto LAB_02c2e528;
							b = pWVar14[(int)uVar16];
							if (b == null) goto LAB_02c2e524;
							if ((b.live != false) && (b.owner == iVar2)) {
								Wardraft_Combat_Gore_GoreFx.StopBleeder(this,b,method_00);
								this = extraout_x0_02;
							}
							uVar1 = (uint)pWVar14.Length;
							uVar16 = uVar16 + 1;
						} while ((int)uVar16 < (int)uVar1);
					}
					pWVar15 = __this_02.stuck;
					if (pWVar15 != null) {
						uVar1 = (uint)pWVar15.Length;
						if (0 < (int)uVar1) {
							uVar16 = 0;
							do {
								if (uVar1 <= uVar16) goto LAB_02c2e528;
								pWVar6 = pWVar15[(int)uVar16];
								if (pWVar6 == null) goto LAB_02c2e524;
								if ((pWVar6.live != false) && (pWVar6.owner == iVar2)) {
									pWVar6.live = false;
									if (pWVar6.go == null) goto LAB_02c2e524;
									UnityEngine_GameObject.SetActive(pWVar6.go,false);
								}
								uVar1 = (uint)pWVar15.Length;
								uVar16 = uVar16 + 1;
							} while ((int)uVar16 < (int)uVar1);
						}
						pWVar8 = __this_02.pools;
						if (pWVar8 != null) {
							uVar1 = (uint)pWVar8.Length;
							if (0 < (long)((ulong)uVar1 << 0x20)) {
								uVar11 = 0;
								pbVar9 = &pWVar8[0].live;
								do {
									if (uVar1 <= uVar11) {
		LAB_02c2e528:
										ThrowIndexOutOfRangeException();
									}
									if ((*pbVar9 != false) && (*(int *)(pbVar9 + -0x30) == iVar2)) {
										*pbVar9 = false;
									}
									uVar11 = uVar11 + 1;
									pbVar9 = pbVar9 + 0x38;
								} while ((long)uVar11 < (long)(int)uVar1);
							}
							return;
						}
					}
				}
			}
		}
		LAB_02c2e524:
		ThrowNullReferenceException();
	}

	public static void OnLocalHeadKill(int victim)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_int__float__o *pSVar2;
		MethodInfo *extraout_x1;
		float fVar3;
		float fStack_24;

		fStack_24 = 0.0;
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreSystem_TypeInfo,method);
		}
		pSVar2 = Wardraft_Combat_Gore_GoreSystem.confirmed;
		if (pSVar2 == null) {
		LAB_02c4877c:
			ThrowNullReferenceException();
		}
		bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(pSVar2,victim,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
		if ((!bVar1) || (fVar3 = UnityEngine_Time.get_time(), 4.0 <= fVar3 - fStack_24))
		{
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Combat_Gore_GoreSystem.confirmed;
			fVar3 = UnityEngine_Time.get_time();
			if (pSVar2 == null) goto LAB_02c4877c;
			System_Collections_Generic_Dictionary<int,_float>.set_Item(pSVar2,victim,fVar3,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
			Wardraft_Audio_GoreAudio.PlayHeadshotConfirm();
		}
		return;
	}

	public static void OnLocalHeadDeath()
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar2;
		Wardraft_Combat_ScreenFx_o *this;

		pWVar2 = Wardraft_Combat_Gore_GoreSettings.Get(method);
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ScreenFx_TypeInfo);
		}
		this = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			Wardraft_Combat_ScreenFx.HurtFlash(this,pWVar2.victimFlashStrength,pWVar2.victimFlashSeconds);
		}
		Wardraft_Audio_GoreAudio.PlayVictimRing();
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreSystem.VictimFlashes = Wardraft_Combat_Gore_GoreSystem.VictimFlashes + 1;
		return;
	}

	private static void OnLocalHalfFace(HalfFaceSide side)
	{
		bool bVar1;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar2;
		Wardraft_Combat_ScreenFx_o *this;
		Wardraft_Audio_GoreAudio_o *x;
		float pan;
		float fVar3;

		method_00 = (ulong)side;
		pWVar2 = Wardraft_Combat_Gore_GoreSettings.Get(method_00);
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ScreenFx_TypeInfo);
		}
		this = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			if ((pWVar2 == null) || (this == null)) goto LAB_02c48a04;
			Wardraft_Combat_ScreenFx.HurtFlash(this,pWVar2.victimFlashStrength * 0.8,pWVar2.victimFlashSeconds);
		}
		x = Wardraft_Audio_GoreAudio.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) {
		LAB_02c48a04:
				ThrowNullReferenceException();
			}
			fVar3 = 0.85;
			if (side != 2) {
				fVar3 = 0.0;
			}
			pan = -0.85;
			if (side != 1) {
				pan = fVar3;
			}
			Wardraft_Audio_SfxPool.Play2DPanned(x.victimRing,pan,0.9,2);
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreSystem.VictimFlashes = Wardraft_Combat_Gore_GoreSystem.VictimFlashes + 1;
		return;
	}

	internal static void HookHalfFace()
	{
		System_Action_HalfFaceSide__c *pSVar1;
		bool bVar2;
		System_Action_T__o *this;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HalfFaceSide__o *pSVar5;
		Wardraft_Combat_Gore_GoreSystem_StaticFields *pWVar6;
		System_Action_HalfFaceSide__o *a;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
		if (pWVar6.halfFaceHooked != false) {
			return;
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar6 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
		}
		pWVar6.halfFaceHooked = true;
		this = func_0x02600c80(System_Action<HalfFaceSide>_TypeInfo);
		System_Action<ByteEnum>.ctor(this,0x0, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_OnLocalHalfFace__, 0x0);
		a = Wardraft_Combat_Gore_HalfFace.LocalFeedback;
		do {
			pSVar3 = System_Delegate.Combine(a,this);
			pSVar1 = System_Action<HalfFaceSide>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<HalfFaceSide>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Combat_Gore_HalfFace.LocalFeedback, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		ushort uVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreSystem_c *method_00;
		System_Action_CorpseView__o *pSVar3;
		System_Action_o *pSVar4;
		System_Action_o **ppSVar5;
		Wardraft_Combat_Gore_GoreFx_o *this;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		Wardraft_Combat_Gore_GoreSystem_StaticFields *pWVar9;
		System_Collections_Generic_List_CorpseView__c *pSVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_CorpseView__o *pSVar14;
		Wardraft_Combat_Gore_GoreSystem___c_o *object;
		Wardraft_Combat_PlayerCombatState_o *p;
		UnityEngine_Object_o *x_00;

		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
		if (pWVar9.hooked != false) {
			return;
		}
		method_00 = Wardraft_Combat_Gore_GoreSystem_TypeInfo;
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
			pWVar9 = Wardraft_Combat_Gore_GoreSystem_TypeInfo.static_fields;
		}
		pWVar9.hooked = true;
		Wardraft_Combat_Gore_GoreSystem.HookHalfFace(method_00);
		pSVar3 = func_0x02600c80(System_Action<CorpseView>_TypeInfo);
		System_Action<object>.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_OnCorpseShown__, 0x0);
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_CorpseView.add_Shown(pSVar3);
		pSVar3 = func_0x02600c80(System_Action<CorpseView>_TypeInfo);
		System_Action<object>.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_OnCorpseHidden__, 0x0);
		Wardraft_Combat_CorpseView.add_Hidden(pSVar3);
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,0x0, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_OnEntitlementChanged__);
		Wardraft_Arsenal_GorePackEntitlement.add_Changed(pSVar4);
		if ((Wardraft_Combat_Gore_GoreSystem_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Combat_Gore_GoreSystem_<>c.__9__37_0;
		if (pSVar4 == null) {
			if ((Wardraft_Combat_Gore_GoreSystem_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Combat_Gore_GoreSystem_<>c.__9;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,object, (longlong)Method_Wardraft_Combat_Gore_GoreSystem_<>c_<Init>b__37_0__);
			ppSVar5 = &Wardraft_Combat_Gore_GoreSystem_<>c.__9__37_0;
			*ppSVar5 = pSVar4;
			func_0x026009b8(ppSVar5,pSVar4);
		}
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_ScreenFx.add_EffectsReset(pSVar4);
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Arsenal_GorePackEntitlement.get_Active();
		if (bVar2) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Combat_Gore_GoreFx.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(this,null);
			if (bVar2) {
				if (this == null) goto LAB_02c48100;
				if (this._Prewarmed_k__BackingField == false) {
					Wardraft_Combat_Gore_GoreFx.Prewarm(this);
				}
			}
		}
		else {
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_Gore_GoreSystem.DisplayNeedsFx == false) {
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreFx.Shutdown();
			}
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar14 = Wardraft_Combat_CorpseView.all;
		if (pSVar14 != null) {
			pSVar10 = pSVar14.klass;
			uVar1._0_1_ = (pSVar10._2).rank;
			uVar1._1_1_ = (pSVar10._2).minimumAlignment;
			uVar12 = (ulong)uVar1;
			if (uVar12 != 0) {
				piVar13 = &((pSVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<CorpseView>_TypeInfo) {
						pVVar6 = &(pSVar10.vtable)._0_Equals + *piVar13;
						goto LAB_02c47f24;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar14,System_Collections_Generic_IEnumerable<CorpseView>_TypeInfo,0);
		LAB_02c47f24:
			plVar7 = (long *)(*pVVar6.methodPtr)(pSVar14,pVVar6.method);
			do {
				lVar11 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar8 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_02c47f9c;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c47f9c:
				uVar12 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((uVar12 & 1) == 0) {
					if (plVar7 == (long *)0x0) {
						return;
					}
					lVar11 = *plVar7;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 == 0) goto LAB_02c480b8;
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					goto LAB_02c480a0;
				}
				lVar11 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_CorpseView__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<CorpseView>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_02c47ff8;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *) func_0x025e35b8(plVar7,System_Collections_Generic_IEnumerator<CorpseView>_TypeInfo,0);
		LAB_02c47ff8:
				x = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if (*(char *)((long)&x[5].klass + 4) != '\0') {
						x_00 = x[5].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
						if (bVar2) {
							p = x[5].monitor;
							method_01 = extraout_x1;
							if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method_01 = extraout_x1_00;
							}
							Wardraft_Combat_Gore_GoreSystem.Refresh(p,method_01);
						}
					}
				}
			} while( true );
		}
		LAB_02c48100:
		ThrowNullReferenceException();
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_02c480a0:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
				goto LAB_02c480d4;
			}
		}
		LAB_02c480b8:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_02c480d4:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__double__ulong__int___o *this;
		System_Collections_Generic_Dictionary_int__ValueTuple_int__double__ulong__int___o **ppSVar4;

		Wardraft_Combat_Gore_GoreSystem.LastChangeFrame = -1;
		this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_ValueTuple<int,_double,_ulong,_int>>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_ValueTuple<int,_double,_ulong,_int>>.ctor(this, Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_double,_ulong,_int>>__ctor__);
		ppSVar4 = &Wardraft_Combat_Gore_GoreSystem.LastChange;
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

