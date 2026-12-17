// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class WeaponSpawns.<>c // TypeDefIndex: 556
{
	// Fields
	public static readonly WeaponSpawns.<>c <>9; // 0x0
	public static Comparison<WeaponSpawnPoint> <>9__22_0; // 0x8
	public static Action<WeaponSpawnCore.Respawn> <>9__22_1; // 0x10
	public static Action<int> <>9__22_2; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_WeaponSpawns___c_o *this;
		Wardraft_Match_WeaponSpawns___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Match_WeaponSpawns_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Match_WeaponSpawns_<>c.__9 = this;
		pWVar4 = Wardraft_Match_WeaponSpawns_<>c_TypeInfo.static_fields;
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

	internal int <EnsureCore>b__22_0(WeaponSpawnPoint a, WeaponSpawnPoint b)
	{
		long lVar1;
		int iVar2;
		System_String_o *pSVar3;
		uint uVar4;
		System_String_o *pSVar5;
		uint uVar7;
		System_String_o *pSVar8;
		ushort *puVar9;
		int iVar10;
		long lVar11;
		ushort *puVar6;

		if ((a == null) || (this =  UnityEngine_Object.get_name(a), b == null)) {
			ThrowNullReferenceException(this);
		}
		pSVar3 = UnityEngine_Object.get_name(b);
		if (this == pSVar3) {
			return 0;
		}
		if (this == null) {
			return -1;
		}
		if (pSVar3 == null) {
			return 1;
		}
		iVar2 = (uint)(this)._firstChar - (uint)pSVar3._firstChar;
		if (iVar2 != 0) {
			return iVar2;
		}
		iVar2 = (this)._stringLength;
		iVar10 = pSVar3._stringLength;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = System_Math.Min(iVar2,iVar10);
		puVar6 = (ushort *)&(this).field_0x16;
		puVar9 = (ushort *)&pSVar3.field_0x16;
		if (*puVar6 == *puVar9) {
			iVar10 = iVar2 + -2;
			pSVar5 = (this + 1);
			pSVar8 = pSVar3 + 1;
			if (0xb < iVar10) {
				lVar1 = 0;
				iVar2 = iVar2 + 10;
				do {
					iVar10 = iVar2;
					lVar11 = lVar1;
					if (*(long *)((long)&((this + 1)).klass + lVar11) != *(long *)((long)&pSVar3[1].klass + lVar11)) {
		LAB_049af280:
						uVar4 = *(uint *)&pSVar5.klass;
						uVar7 = *(uint *)&pSVar8.klass;
						if (uVar4 == uVar7) {
							pSVar5 = ((long)&pSVar5.klass + 4);
							uVar4 = (uint)*(ushort *)&pSVar5.klass;
							pSVar8 = ((long)&pSVar8.klass + 4);
							uVar7 = (uint)*(ushort *)&pSVar8.klass;
						}
						goto LAB_049af298;
					}
					if (*(long *)((long)&((this + 1)).monitor + lVar11) != *(long *)((long)&pSVar3[1].monitor + lVar11)) {
		LAB_049af278:
						pSVar5 = &pSVar5.monitor;
						pSVar8 = &pSVar8.monitor;
						goto LAB_049af280;
					}
					if (*(long *)((long)&((this + 1))._stringLength + lVar11) != *(long *)((long)&pSVar3[1]._stringLength + lVar11)) {
						pSVar5 = ((long)&((this + 1)).monitor + lVar11);
						pSVar8 = ((long)&pSVar3[1].monitor + lVar11);
						goto LAB_049af278;
					}
					iVar2 = iVar10 + -0xc;
					pSVar5 = ((long)&((this + 2)).klass + lVar11);
					pSVar8 = ((long)&pSVar3[2].klass + lVar11);
					lVar1 = lVar11 + 0x18;
				} while (0x17 < iVar2);
				pSVar5 = ((long)&((this + 2)).klass + lVar11);
				pSVar8 = ((long)&pSVar3[2].klass + lVar11);
				iVar10 = iVar10 + -0x18;
			}
			if (0 < iVar10) {
				iVar10 = iVar10 + 2;
				do {
					uVar4 = *(uint *)&pSVar5.klass;
					uVar7 = *(uint *)&pSVar8.klass;
					if (uVar4 != uVar7) goto LAB_049af298;
					iVar10 = iVar10 + -2;
					pSVar5 = ((long)&pSVar5.klass + 4);
					pSVar8 = ((long)&pSVar8.klass + 4);
				} while (2 < iVar10);
			}
			uVar4 = (this)._stringLength;
			uVar7 = pSVar3._stringLength;
			goto LAB_049af2b4;
		}
		LAB_049af2ac:
		uVar4 = (uint)*puVar6;
		uVar7 = (uint)*puVar9;
		LAB_049af2b4:
		return uVar4 - uVar7;
		LAB_049af298:
		iVar2 = (uVar4 & 0xffff) - (uVar7 & 0xffff);
		if (iVar2 != 0) {
			return iVar2;
		}
		puVar6 = (ushort *)((long)&pSVar5.klass + 2);
		puVar9 = (ushort *)((long)&pSVar8.klass + 2);
		goto LAB_049af2ac;
	}

	internal void <EnsureCore>b__22_1(WeaponSpawnCore.Respawn r)
	{
		System_Action_WeaponSpawnCore_Respawn__o *pSVar1;
		undefined1 uVar2;
		undefined1 uVar4;
		undefined2 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uStack_54;
		undefined4 uStack_50;
		undefined8 uStack_40;
		undefined4 uStack_38;
		undefined4 uStack_34;
		undefined4 uStack_30;
		undefined8 uStack_2c;
		undefined4 uVar3;
		undefined3 uVar5;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Match_WeaponSpawns.TestRespawned;
		if (pSVar1 != null) {
			uStack_2c._0_4_ = r.fromSpot;
			uStack_2c._4_4_ = r.nearestPlayer;
			uVar2 = r.initial;
			uVar4 = r.sniper;
			uVar6 = *(undefined2 *)&r.field_0x12;
			uVar5 = CONCAT21(uVar6,uVar4);
			uVar3 = CONCAT31(uVar5,uVar2);
			uVar7 = r.gun;
			uVar8 = r.rules;
			uStack_40._0_4_ = r.spawner;
			uStack_40._4_4_ = r.spot;
			uStack_34 = uVar8;
			uStack_30 = uVar3;
			uStack_38 = uVar7;
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,&uStack_40,pSVar1.method);
		}
		return;
	}

	internal void <EnsureCore>b__22_2(int i)
	{
		System_Action_int__o *pSVar1;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Match_WeaponSpawns.TestTaken;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,i,pSVar1.method);
			return;
		}
		return;
	}
}

// Namespace: Wardraft.Match
public sealed class WeaponSpawns : MonoBehaviour, IWeaponSpawnWorld // TypeDefIndex: 557
{
	// Fields
	public const int TagBase = 30000;
	private static WeaponSpawns instance; // 0x0
	private WeaponSpawnCore core; // 0x20
	private MapDefinition coreFor; // 0x28
	private MatchDirector director; // 0x30
	private float nextTick; // 0x38
	private readonly List<NetworkedGrabbable> scratch; // 0x40
	public static float TestRespawnSeconds; // 0x8
	[CompilerGenerated]
	private static Action<WeaponSpawnCore.Respawn> TestRespawned; // 0x10
	[CompilerGenerated]
	private static Action<int> TestTaken; // 0x18
	public static readonly List<WeaponSpawnPoint> Points; // 0x20
	private readonly Random gunRng; // 0x48

	// Properties
	public static WeaponSpawnCore Core { get; }
	private static WeaponSpawnSettings W { get; }
	private int Wardraft.Match.IWeaponSpawnWorld.NowMs { get; }

	// Methods

	public static WeaponSpawnCore get_Core()
	{
		bool bVar1;
		Wardraft_Match_WeaponSpawnCore_o *pWVar2;
		Wardraft_Match_WeaponSpawns_o *pWVar3;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Match_WeaponSpawns.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pWVar2 = 0x0;
		if (bVar1) {
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_WeaponSpawns.instance;
			pWVar2 = pWVar3.core;
		}
		return pWVar2;
	}

	[CompilerGenerated]
	public static void add_TestRespawned(Action<WeaponSpawnCore.Respawn> value)
	{
		System_Action_WeaponSpawnCore_Respawn__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_WeaponSpawnCore_Respawn__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_WeaponSpawnCore_Respawn__o *a;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
		}
		a = Wardraft_Match_WeaponSpawns.TestRespawned;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<WeaponSpawnCore_Respawn>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<WeaponSpawnCore_Respawn>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Match_WeaponSpawns.TestRespawned, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_TestRespawned(Action<WeaponSpawnCore.Respawn> value)
	{
		System_Action_WeaponSpawnCore_Respawn__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_WeaponSpawnCore_Respawn__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_WeaponSpawnCore_Respawn__o *source;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
		}
		source = Wardraft_Match_WeaponSpawns.TestRespawned;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<WeaponSpawnCore_Respawn>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<WeaponSpawnCore_Respawn>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Match_WeaponSpawns.TestRespawned, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_TestTaken(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_int__o *a;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
		}
		a = Wardraft_Match_WeaponSpawns.TestTaken;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Match_WeaponSpawns.TestTaken,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_TestTaken(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_int__o *source;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
		}
		source = Wardraft_Match_WeaponSpawns.TestTaken;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Match_WeaponSpawns.TestTaken,lVar4, source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	private static WeaponSpawnSettings get_W()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		Wardraft_Match_WeaponSpawnSettings_o *pWVar3;

		pWVar3 = Wardraft_Match_WeaponSpawnSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
			pWVar3 = pWVar2.weaponSpawns;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar1) {
				pWVar3 = pWVar2.weaponSpawns;
			}
			else {
				pWVar3 =  UnityEngine_Resources.Load<object>("DeathmatchWeaponSpawns",  Method_UnityEngine_Resources_Load<WeaponSpawnSettings>__);
			}
			Wardraft_Match_WeaponSpawnSettings.cached = pWVar3;
			func_0x026009b8(Wardraft_Match_WeaponSpawnSettings_TypeInfo.static_fields);
			pWVar3 = Wardraft_Match_WeaponSpawnSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (bVar1) {
				pWVar3 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<WeaponSpawnSettings>__);
				Wardraft_Match_WeaponSpawnSettings.cached = pWVar3;
				func_0x026009b8(Wardraft_Match_WeaponSpawnSettings_TypeInfo.static_fields,pWVar3);
			}
		}
		return Wardraft_Match_WeaponSpawnSettings.cached;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_WeaponSpawns_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
		}
		Wardraft_Match_WeaponSpawns.instance = this;
		pWVar4 = Wardraft_Match_WeaponSpawns_TypeInfo.static_fields;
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

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_WeaponSpawns_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Match_WeaponSpawns_o *x;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = Wardraft_Match_WeaponSpawns.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_WeaponSpawns.instance = 0x0;
			pWVar4 = Wardraft_Match_WeaponSpawns_TypeInfo.static_fields;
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
		return;
	}

	private void Update()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		uint uVar7;
		float fVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		int iVar12;
		int iVar13;
		VirtualInvokeData *pVVar14;
		Il2CppObject *pIVar15;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *__this_00;
		System_Byte_array *pSVar16;
		Wardraft_Match_WeaponSpawns_c *pWVar17;
		Wardraft_Match_WeaponSpawnSettings_o *pWVar18;
		System_IndexOutOfRangeException_o *__this_01;
		System_String_o **ppSVar19;
		System_String_o *message;
		undefined8 uVar20;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar21;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar22;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar23;
		System_Collections_Generic_List_int__o *pSVar24;
		Wardraft_Match_WeaponSpawnPlanner_o *pWVar25;
		System_Object_array *pSVar26;
		System_Boolean_array *pSVar27;
		System_Int32_array *pSVar28;
		float *pfVar29;
		ulong uVar30;
		ulong uVar31;
		int *piVar32;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar33;
		Wardraft_Match_MatchDirector_o *pWVar34;
		Wardraft_Match_WeaponSpawnCore_o *pWVar35;
		System_Action_int__o *pSVar36;
		Il2CppObject *pIVar37;
		int iVar38;
		float fVar39;
		float fVar40;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_98;

		pWVar34 = this.director;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar21 = 0x0;
		bVar10 = UnityEngine_Object.op_Equality(pWVar34,null);
		if (bVar10) {
			return;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar10 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
		if (!bVar10) {
			return;
		}
		if (this.director == null) goto LAB_0281b440;
		bVar10 = Wardraft_Match_MatchDirector.get_Running(this.director);
		if (!bVar10) {
			return;
		}
		fVar39 = UnityEngine_Time.get_unscaledTime();
		if (fVar39 < this.nextTick) {
			return;
		}
		fVar39 = UnityEngine_Time.get_unscaledTime();
		if (this.core == null) {
			fVar40 = 0.5;
			method_03 = extraout_x1_00;
		}
		else {
			if (this.director == null) goto LAB_0281b440;
			bVar10 = Wardraft_Match_MatchDirector.get_IsAuthority(this.director);
			method_03 = method_02;
			fVar40 = 0.5;
			if (bVar10) {
				if (this.core == null) goto LAB_0281b440;
				bVar10 = Wardraft_Match_WeaponSpawnCore.get_HasDue(this.core,method_02);
				method_03 = extraout_x1_01;
				fVar40 = 0.0;
				if (!bVar10) {
					fVar40 = 0.5;
				}
			}
			if (this == null) goto LAB_0281b440;
		}
		this.nextTick = fVar39 + fVar40;
		Wardraft_Match_WeaponSpawns.EnsureCore(this,method_03);
		pWVar35 = this.core;
		if (pWVar35 == null) {
			return;
		}
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			fVar39 = Wardraft_Match_WeaponSpawns.TestRespawnSeconds;
			pWVar17 = Wardraft_Match_WeaponSpawns_TypeInfo;
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				pWVar17 = func_0x02600b6c();
			}
			if (fVar39 <= 0.0) goto LAB_0281b354;
		LAB_0281b310:
			pfVar29 = &Wardraft_Match_WeaponSpawns.TestRespawnSeconds;
		}
		else {
			pWVar17 = Wardraft_Match_WeaponSpawns_TypeInfo;
			if (0.0 < Wardraft_Match_WeaponSpawns.TestRespawnSeconds) goto LAB_0281b310;
		LAB_0281b354:
			pWVar18 = Wardraft_Match_WeaponSpawnSettings.Get(pWVar17);
			if (pWVar18 == null) goto LAB_0281b440;
			pfVar29 = &pWVar18.respawnSeconds;
		}
		pWVar17 = Wardraft_Match_WeaponSpawns_TypeInfo;
		pWVar35.RespawnSeconds = *pfVar29;
		pWVar35 = this.core;
		if ((pWVar17._2).cctor_finished == 0) {
			pWVar17 = func_0x02600b6c();
		}
		pWVar18 = Wardraft_Match_WeaponSpawnSettings.Get(pWVar17);
		if ((pWVar18 == null) || (pWVar35 == null)) goto LAB_0281b440;
		pWVar35.MinPlayerDistance = pWVar18.minPlayerDistance;
		pWVar35 = this.core;
		pWVar18 = Wardraft_Match_WeaponSpawnSettings.Get(pWVar18);
		if ((pWVar18 == null) || (pWVar35 == null)) goto LAB_0281b440;
		pWVar35.TakenDistance = pWVar18.takenDistance;
		pWVar34 = this.director;
		if (pWVar34 == null) goto LAB_0281b440;
		if ((pWVar34._Phase_k__BackingField == 2) && (bVar10 = Wardraft_Match_MatchDirector.get_IsAuthority(pWVar34), bVar10)) {
			if (Wardraft_Network_Items_ItemNetwork._Main_k__BackingField != null) {
				if ((this.director == null) || (pWVar35 = this.core, pWVar35 == null)) goto LAB_0281b440;
				iVar38 = this.director._MatchId_k__BackingField;
				if ((pWVar35.planner == null) || (pSVar22 = pWVar35.planner.spawners, pSVar22 == null)) goto LAB_028180f0;
				if (pSVar22._size == 0) {
					return;
				}
				pWVar33 = pWVar35.world;
				if (pWVar33 == null) goto LAB_028180f0;
				pWVar23 = pWVar33.klass;
				uVar1._0_1_ = (pWVar23._2).rank;
				uVar1._1_1_ = (pWVar23._2).minimumAlignment;
				uVar30 = (ulong)uVar1;
				if (uVar30 != 0) {
					piVar32 = &((pWVar23._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
							pVVar14 = pWVar23.vtable + *piVar32;
							goto LAB_02817b68;
						}
						uVar30 = uVar30 - 1;
						piVar32 = piVar32 + 4;
					} while (uVar30 != 0);
				}
				pMVar21 = 0x0;
				pVVar14 = (VirtualInvokeData *)func_0x025e35b8(pWVar33);
		LAB_02817b68:
				iVar11 = (*pVVar14.methodPtr)(pWVar33,pVVar14.method);
				bVar10 = pWVar35.wasAuthority;
				if (pWVar35._RoundId_k__BackingField == iVar38) {
		LAB_02817b88:
					if (bVar10 == true) {
		LAB_02817d00:
						pSVar24 = pWVar35.dirty;
						if (pSVar24 != null) {
							pSVar24._size = 0;
							pSVar24._version = pSVar24._version + 1;
							pWVar25 = pWVar35.planner;
							if (pWVar25 != null) {
								uVar30 = 0;
								iVar38 = 0;
								while (pSVar22 = pWVar25.spawners, pSVar22 != null)
								{
									if ((long)pSVar22._size <= (long)uVar30) {
										if (pWVar35.dirty != null) {
											if (pWVar35.dirty._size == 0) {
												return;
											}
											pWVar33 = pWVar35.world;
											if (pWVar33 != null) {
												pWVar23 = pWVar33.klass;
												uVar4._0_1_ = (pWVar23._2).rank;
												uVar4._1_1_ = (pWVar23._2).minimumAlignment;
												uVar30 = (ulong)uVar4;
												if (uVar30 == 0) goto LAB_02818008;
												piVar32 = &((pWVar23._1).interfaceOffsets).offset;
												goto LAB_02817ff0;
											}
										}
										break;
									}
									iVar13 = (int)uVar30;
									pIVar15 = System_Collections_Generic_List<object>.get_Item(pSVar22,iVar13,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
									if (pIVar15 == null) break;
									if (*(char *)((long)&pIVar15[1].klass + 1) == '\0') {
										if ((iVar38 < 2) && (-1 < iVar11 - *(int *)&pIVar15[1].monitor)) {
											pSVar27 = pWVar35.initialDue;
											if (pSVar27 == null) break;
											if ((uint)pSVar27.Length <= uVar30) goto LAB_02818168;
											in_x3 = (ulong)pSVar27[uVar30];
											Wardraft_Match_WeaponSpawnCore.Place(pWVar35,iVar13,iVar11,pSVar27[uVar30],in_x4);
											pSVar27 = pWVar35.initialDue;
											if (pSVar27 == null) break;
											if ((uint)pSVar27.Length <= uVar30) goto LAB_02818168;
											pSVar27[uVar30] = false;
											pMVar21 = Method_System_Collections_Generic_List<int>_Add__;
											pSVar24 = pWVar35.dirty;
											if (pSVar24 == null) break;
											pSVar28 = pSVar24._items;
											pSVar24._version = pSVar24._version + 1;
											if (pSVar28 == null) break;
											uVar7 = pSVar24._size;
											iVar38 = iVar38 + 1;
											if (uVar7 < (uint)pSVar28.Length) {
												pSVar24._size = uVar7 + 1;
												pSVar28[(int)uVar7] = iVar13;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(pSVar24,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
									else {
										pSVar26 = pWVar35.handles;
										if (pSVar26 == null) break;
										if ((uint)pSVar26.Length <= uVar30) {
		LAB_02818168:
											ThrowIndexOutOfRangeException();
										}
										pIVar37 = pSVar26[uVar30];
										if (pIVar37 == null) {
											*(undefined1 *)((long)&pIVar15[1].klass + 1) = 0;
										}
										else {
											if ((pWVar35.planner == null) || (__this_00 = pWVar35.planner.spots, __this_00 == null)) break;
											pWVar33 = pWVar35.world;
											System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_98,__this_00,*(int *)((long)&pIVar15[1].klass + 4),  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
											fVar8 = WStack_98.position.z;
											fVar40 = WStack_98.position.y;
											fVar39 = WStack_98.position.x;
											if (pWVar33 == null) break;
											pWVar23 = pWVar33.klass;
											uVar3._0_1_ = (pWVar23._2).rank;
											uVar3._1_1_ = (pWVar23._2).minimumAlignment;
											uVar31 = (ulong)uVar3;
											if (uVar31 != 0) {
												piVar32 = &((pWVar23._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
														pVVar14 = pWVar23.vtable + (*piVar32 + 3);
														goto LAB_02817ebc;
													}
													uVar31 = uVar31 - 1;
													piVar32 = piVar32 + 4;
												} while (uVar31 != 0);
											}
											pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar33,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,3);
		LAB_02817ebc:
											uVar31 = (*pVVar14.methodPtr) (fVar39,fVar40,fVar8,pWVar33,pIVar37,pVVar14.method);
											if ((uVar31 & 1) == 0) goto LAB_02817fb0;
											pSVar26 = pWVar35.handles;
											*(undefined1 *)((long)&pIVar15[1].klass + 1) = 0;
											if (pSVar26 == null) break;
										}
										if ((uint)pSVar26.Length <= uVar30) goto LAB_02818168;
										pSVar26[uVar30] = 0x0;
										pMVar21 = func_0x026009b8(pSVar26.m_Items + uVar30,0);
										iVar12 = Wardraft_Match_WeaponSpawnCore.Ms(pWVar35.RespawnSeconds,pMVar21);
										*(int *)&pIVar15[1].monitor = iVar12 + iVar11;
										pMVar21 = Method_System_Collections_Generic_List<int>_Add__;
										pSVar24 = pWVar35.dirty;
										if (pSVar24 == null) break;
										pSVar28 = pSVar24._items;
										pSVar24._version = pSVar24._version + 1;
										if (pSVar28 == null) break;
										uVar7 = pSVar24._size;
										if (uVar7 < (uint)pSVar28.Length) {
											pSVar24._size = uVar7 + 1;
											pSVar28[(int)uVar7] = iVar13;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(pSVar24,iVar13, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70));
										}
										pSVar36 = pWVar35.GunTaken;
										if (pSVar36 != null) {
											if (pSVar36 == null) break;
											(*(code *)pSVar36.invoke_impl) (pSVar36.method_code,uVar30 & 0xffffffff,pSVar36.method);
										}
									}
		LAB_02817fb0:
									pWVar25 = pWVar35.planner;
									uVar30 = uVar30 + 1;
									if (pWVar25 == null) break;
								}
							}
						}
					}
					else {
						pWVar35.wasAuthority = true;
						Wardraft_Match_WeaponSpawnCore.Adopt(pWVar35,iVar11,pMVar21);
						pWVar33 = pWVar35.world;
						if (pWVar33 != null) {
							pWVar23 = pWVar33.klass;
							uVar2._0_1_ = (pWVar23._2).rank;
							uVar2._1_1_ = (pWVar23._2).minimumAlignment;
							uVar30 = (ulong)uVar2;
							if (uVar30 != 0) {
								piVar32 = &((pWVar23._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
										pVVar14 = pWVar23.vtable + (*piVar32 + 5);
										goto LAB_0281812c;
									}
									uVar30 = uVar30 - 1;
									piVar32 = piVar32 + 4;
								} while (uVar30 != 0);
							}
							pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar33,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,5);
		LAB_0281812c:
							(*pVVar14.methodPtr)(pWVar33,pVVar14.method);
							if ((pWVar35.planner != null) && (pSVar22 = pWVar35.planner.spawners, pSVar22 != null)) {
								iVar38 = pSVar22._size;
								if (0 < iVar38) {
									iVar11 = 0;
									do {
										if (pWVar35.w == null) goto LAB_028186e0;
										Wardraft_Network_Items_NetWriter.Clear(pWVar35.w);
										if (pWVar35.planner == null) goto LAB_028186e0;
										iVar13 = iVar38 - iVar11;
										if (0x13 < iVar13) {
											iVar13 = 0x14;
										}
										Wardraft_Match_WeaponSpawnPlanner.Write(pWVar35.planner,pWVar35.w,pWVar35._RoundId_k__BackingField,iVar11, iVar13,in_x5);
										if (pWVar35.w == null) goto LAB_028186e0;
										pWVar33 = pWVar35.world;
										pSVar16 = Wardraft_Network_Items_NetWriter.ToArray(pWVar35.w);
										if (pWVar33 == null) goto LAB_028186e0;
										pWVar23 = pWVar33.klass;
										uVar6._0_1_ = (pWVar23._2).rank;
										uVar6._1_1_ = (pWVar23._2).minimumAlignment;
										uVar30 = (ulong)uVar6;
										if (uVar30 != 0) {
											piVar32 = &((pWVar23._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
													pVVar14 = pWVar23.vtable + (*piVar32 + 6);
													goto LAB_028186a8;
												}
												uVar30 = uVar30 - 1;
												piVar32 = piVar32 + 4;
											} while (uVar30 != 0);
										}
										pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar33,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,6);
		LAB_028186a8:
										(*pVVar14.methodPtr)(pWVar33,pSVar16,0,pVVar14.method);
										iVar11 = iVar11 + 0x14;
									} while (iVar11 < iVar38);
								}
								return;
							}
		LAB_028186e0:
							ThrowNullReferenceException();
						}
					}
				}
				else {
					if (bVar10 == false) {
						bVar9 = Wardraft_Match_WeaponSpawnCore.AnyLooseTaggedOnSpots(pWVar35,method_00);
						if (pWVar35.planner == null) goto LAB_028180f0;
						Wardraft_Match_WeaponSpawnPlanner.ResetSpawners(pWVar35.planner,method_01);
						pWVar35._RoundId_k__BackingField = iVar38;
						if (bVar9) {
							pSVar27 = pWVar35.initialDue;
							if (pSVar27 == null) goto LAB_028180f0;
							uVar7 = (uint)pSVar27.Length;
							if (0 < (long)((ulong)uVar7 << 0x20)) {
								uVar30 = 0;
								do {
									if (uVar7 <= uVar30) goto LAB_02818168;
									pSVar27[uVar30] = false;
									uVar30 = uVar30 + 1;
								} while ((long)uVar30 < (long)(int)uVar7);
							}
							goto LAB_02817b88;
						}
					}
					else {
						if (pWVar35.planner == null) goto LAB_028180f0;
						Wardraft_Match_WeaponSpawnPlanner.ResetSpawners(pWVar35.planner,method_00);
						pWVar35._RoundId_k__BackingField = iVar38;
					}
					pSVar26 = pWVar35.handles;
					pWVar35.wasAuthority = true;
					if (pSVar26 != null) {
						uVar7 = (uint)pSVar26.Length;
						pMVar21 = (ulong)uVar7;
						in_x3 = 0x0;
						System_Array.Clear(pSVar26,0,uVar7);
						pWVar25 = pWVar35.planner;
						if (pWVar25 != null) {
							uVar30 = 0;
							do {
								pSVar22 = pWVar25.spawners;
								if (pSVar22 == null) break;
								if ((long)pSVar22._size <= (long)uVar30) {
									Wardraft_Match_WeaponSpawnCore.SendAll(pWVar35,0,pMVar21);
									goto LAB_02817d00;
								}
								pMVar21 = Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__;
								pIVar15 = System_Collections_Generic_List<object>.get_Item(pSVar22,(int)uVar30,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
								if (pIVar15 == null) break;
								*(int *)&pIVar15[1].monitor = iVar11;
								pSVar27 = pWVar35.initialDue;
								if (pSVar27 == null) break;
								if ((uint)pSVar27.Length <= uVar30) goto LAB_02818168;
								pSVar27[uVar30] = true;
								pWVar25 = pWVar35.planner;
								uVar30 = uVar30 + 1;
							} while (pWVar25 != null);
						}
					}
				}
		LAB_028180f0:
				ThrowNullReferenceException();
			}
		}
		pWVar35 = this.core;
		if (pWVar35 != null) {
			if (pWVar35.wasAuthority == false) {
				return;
			}
			pSVar26 = pWVar35.handles;
			pWVar35.wasAuthority = false;
			if (pSVar26 != null) {
				iVar38 = (int)pSVar26.Length;
				if (pSVar26 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,iVar38,0);
					__this_01 = func_0x02600c80();
					uVar20 = func_0x02600a20(&"array");
					FUN_04a9ebd0(__this_01,uVar20,0);
				}
				else {
					if (iVar38 < 0) {
						func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo,0,iVar38,0);
						__this_01 = func_0x02600c80();
						ppSVar19 = &"length < 0";
					}
					else {
						iVar11 = func_0x025b41e4(pSVar26,0);
						if (iVar11 < 1) {
							iVar13 = System_Array.get_Length(pSVar26,method_04);
							if (-iVar11 <= iVar13 - iVar38) {
								iVar13 = func_0x0569a350((pSVar26.obj).klass);
								memset((Il2CppObject **)((long)pSVar26.m_Items + (long)iVar13 * (long)-iVar11),0, (long)(iVar13 * iVar38));
								return;
							}
							func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
							__this_01 = func_0x02600c80();
							ppSVar19 = &"index + length > size";
						}
						else {
							func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
							__this_01 = func_0x02600c80();
							ppSVar19 = &"index < lower bound";
						}
					}
					message = func_0x02600a20(ppSVar19);
					System_IndexOutOfRangeException.ctor(__this_01,message);
				}
				uVar20 = func_0x02600a20(&Method_System_Array_Clear__);
				FUN_02600b5c(__this_01,uVar20);
			}
			ThrowNullReferenceException();
		}
		LAB_0281b440:
		ThrowNullReferenceException();
		while( true ) {
			uVar30 = uVar30 - 1;
			piVar32 = piVar32 + 4;
			if (uVar30 == 0) break;
		LAB_02817ff0:
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
				pVVar14 = pWVar23.vtable + (*piVar32 + 5);
				goto LAB_02818028;
			}
		}
		LAB_02818008:
		pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar33,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,5);
		LAB_02818028:
		(*pVVar14.methodPtr)(pWVar33,pVVar14.method);
		pSVar24 = pWVar35.dirty;
		if (pSVar24 != null) {
			iVar38 = 0;
			do {
				iVar11 = pSVar24._size - iVar38;
				if (iVar11 == 0 || pSVar24._size < iVar38) {
					return;
				}
				if (0x13 < iVar11) {
					iVar11 = 0x14;
				}
				Wardraft_Match_WeaponSpawnCore.SliceWrite(pWVar35,iVar38,iVar11,in_x3);
				if (pWVar35.w == null) break;
				pWVar33 = pWVar35.world;
				pSVar16 = Wardraft_Network_Items_NetWriter.ToArray(pWVar35.w);
				if (pWVar33 == null) break;
				pWVar23 = pWVar33.klass;
				uVar5._0_1_ = (pWVar23._2).rank;
				uVar5._1_1_ = (pWVar23._2).minimumAlignment;
				uVar30 = (ulong)uVar5;
				if (uVar30 != 0) {
					piVar32 = &((pWVar23._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
							pVVar14 = pWVar23.vtable + (*piVar32 + 6);
							goto LAB_028180d0;
						}
						uVar30 = uVar30 - 1;
						piVar32 = piVar32 + 4;
					} while (uVar30 != 0);
				}
				pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar33,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,6);
		LAB_028180d0:
				in_x3 = pVVar14.method;
				(*pVVar14.methodPtr)(pWVar33,pSVar16,0);
				pSVar24 = pWVar35.dirty;
				iVar38 = iVar38 + 0x14;
			} while (pSVar24 != null);
		}
		goto LAB_028180f0;
	}

	private void EnsureCore()
	{
		int regular;
		int iVar1;
		bool bVar2;
		uint uVar3;
		uint uVar4;
		Wardraft_Maps_MapDefinition_o *x;
		System_Collections_Generic_List_object__o *pSVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *parent;
		System_Comparison_WeaponSpawnPoint__o **ppSVar7;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *__this_00;
		System_Collections_Generic_List_Quaternion__o *__this_01;
		System_Collections_Generic_List_string__o *buildings;
		System_String_o *pSVar8;
		Wardraft_Match_WeaponSpawns_c *method_00;
		Wardraft_Match_WeaponSpawnSettings_o *pWVar9;
		Wardraft_Match_WeaponSpawnCore_o *pWVar10;
		System_Func_bool__int__int__o *__this_02;
		System_Action_WeaponSpawnCore_Respawn__o **ppSVar11;
		System_Action_int__o **ppSVar12;
		Il2CppObject *pIVar13;
		long lVar14;
		undefined8 uVar15;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar16;
		MethodInfo *in_x3;
		MethodInfo *in_x6;
		System_Collections_Generic_List_WeaponSpawnPoint__o *pSVar17;
		System_Object_array *pSVar18;
		System_String_array *pSVar19;
		UnityEngine_Quaternion_array *pUVar20;
		Wardraft_Match_WeaponSpawnPlanner_Spot_array *pWVar21;
		int iVar22;
		Wardraft_Match_WeaponSpawnCore_o **ppWVar23;
		Wardraft_Maps_MapDefinition_o *y;
		System_Comparison_WeaponSpawnPoint__o *__this_03;
		Wardraft_Match_WeaponSpawns___c_o *pWVar24;
		System_Func_bool__int__int__o **ppSVar25;
		System_Action_WeaponSpawnCore_Respawn__o *__this_04;
		System_Action_int__o *__this_05;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Quaternion_o item;
		int iStack_104;
		int iStack_100;
		int iStack_fc;
		System_Collections_Generic_List_Enumerator_T__o SStack_f8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined2 uStack_a4;
		undefined1 uStack_a2;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		undefined2 uStack_7c;
		undefined1 uStack_7a;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_78;

		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		uStack_a2 = 0;
		uStack_a4 = 0;
		uStack_b0 = 0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._list = 0x0;
		uStack_b8 = 0;
		SStack_d0._current = 0x0;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		x = Wardraft_Match_MatchDirector.get_Map();
		ppWVar23 = &this.core;
		if (*ppWVar23 != null) {
			y = this.coreFor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,y);
			if (bVar2) {
				return;
			}
		}
		this.coreFor = x;
		func_0x026009b8(&this.coreFor,x);
		this.core = 0x0;
		func_0x026009b8(ppWVar23,0);
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_Match_WeaponSpawns.Points;
		if (pSVar17 != null) {
			iVar22 = pSVar17._size;
			pSVar17._size = 0;
			pSVar17._version = pSVar17._version + 1;
			if (0 < iVar22) {
				in_x3 = 0x0;
				System_Array.Clear(pSVar17._items,0,iVar22);
			}
			if ((Wardraft_Maps_WeaponSpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Maps_WeaponSpawnPoint.All;
			if (pSVar5 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_f8,pSVar5,  Method_System_Collections_Generic_List<WeaponSpawnPoint>_GetEnumerator__);
				SStack_a0._list =  CONCAT44(SStack_f8._list._4_4_, CONCAT13(SStack_f8._list._3_1_, CONCAT12(SStack_f8._list._2_1_,SStack_f8._list._0_2_)));
				SStack_a0._index = SStack_f8._index;
				SStack_a0._version = SStack_f8._version;
				SStack_a0._current = SStack_f8._current;
		LAB_0281b7c0:
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPoint>_MoveNext__);
				pIVar13 = SStack_a0._current;
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pIVar13,null);
					if (bVar2) {
						bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pIVar13);
						if (bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar2) {
								pUVar6 = UnityEngine_Component.get_transform(pIVar13);
								parent = UnityEngine_Component.get_transform(x);
								bVar2 = UnityEngine_Transform.IsChildOf(pUVar6,parent);
								if (!bVar2) goto LAB_0281b7c0;
							}
							if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar16 = Method_System_Collections_Generic_List<WeaponSpawnPoint>_Add__;
							pSVar5 =  Wardraft_Match_WeaponSpawns.Points;
							pSVar18 = pSVar5._items;
							pSVar5._version = pSVar5._version + 1;
							uVar3 = pSVar5._size;
							if (uVar3 < (uint)pSVar18.Length) {
								pSVar5._size = uVar3 + 1;
								pSVar18[(int)uVar3] = pIVar13;
								func_0x026009b8(pSVar18.m_Items + (int)uVar3,pIVar13);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar5,pIVar13, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					goto LAB_0281b7c0;
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPoint>_Dispose__);
				if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Match_WeaponSpawns.Points;
				if (pSVar5 != null) {
					if (pSVar5._size == 0) {
						return;
					}
					if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar5 =  Wardraft_Match_WeaponSpawns.Points;
					}
					if ((Wardraft_Match_WeaponSpawns_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_03 = Wardraft_Match_WeaponSpawns_<>c.__9__22_0;
					if (__this_03 == null) {
						if ((Wardraft_Match_WeaponSpawns_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar24 = Wardraft_Match_WeaponSpawns_<>c.__9;
						__this_03 =  func_0x02600c80(System_Comparison<WeaponSpawnPoint>_TypeInfo);
						in_x3 = 0x0;
						System_Comparison<object>.ctor(__this_03,pWVar24, (longlong)Method_Wardraft_Match_WeaponSpawns_<>c_<EnsureCore>b__22_0__, 0x0);
						ppSVar7 = &Wardraft_Match_WeaponSpawns_<>c.__9__22_0;
						*ppSVar7 = __this_03;
						func_0x026009b8(ppSVar7,__this_03);
					}
					if (pSVar5 != null) {
						System_Collections_Generic_List<object>.Sort(pSVar5,__this_03,  Method_System_Collections_Generic_List<WeaponSpawnPoint>_Sort__);
						if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar17 = Wardraft_Match_WeaponSpawns.Points;
						if (pSVar17 != null) {
							iVar22 = pSVar17._size;
							__this_00 =  func_0x02600c80(System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_TypeInfo);
							System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.ctor(__this_00,iVar22,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>__ctor__);
							pSVar17 = Wardraft_Match_WeaponSpawns.Points;
							if (pSVar17 != null) {
								iVar22 = pSVar17._size;
								__this_01 =  func_0x02600c80(System_Collections_Generic_List<Quaternion>_TypeInfo);
								System_Collections_Generic_List<Quaternion>.ctor(__this_01,iVar22,  Method_System_Collections_Generic_List<Quaternion>__ctor__);
								buildings =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
								System_Collections_Generic_List<object>.ctor(buildings,  Method_System_Collections_Generic_List<string>__ctor__);
								pSVar5 =  Wardraft_Match_WeaponSpawns.Points;
								if (pSVar5 != null) {
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_f8,pSVar5,  Method_System_Collections_Generic_List<WeaponSpawnPoint>_GetEnumerator__);
									SStack_a0._list =  CONCAT44(SStack_f8._list._4_4_, CONCAT13(SStack_f8._list._3_1_, CONCAT12(SStack_f8._list._2_1_,SStack_f8._list._0_2_)));
									SStack_a0._index = SStack_f8._index;
									SStack_a0._version = SStack_f8._version;
									SStack_a0._current = SStack_f8._current;
									while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPoint>_MoveNext__), pIVar13 = SStack_a0._current, bVar2) {
										bVar2 = System_String.IsNullOrEmpty( (((long)SStack_a0._current + 0x18)). m_CachedPtr);
										if (bVar2) {
											pSVar8 = UnityEngine_Object.get_name(pIVar13);
										}
										else {
											pSVar8 =  (((long)pIVar13 + 0x18)).m_CachedPtr;
										}
										uVar3 = System_Collections_Generic_List<object>.IndexOf(buildings, pSVar8,  Method_System_Collections_Generic_List<string>_IndexOf__);
										pMVar16 = Method_System_Collections_Generic_List<string>_Add__;
										if ((int)uVar3 < 0) {
											uVar3 = buildings._size;
											pSVar19 = buildings._items;
											buildings._version = buildings._version + 1;
											if (uVar3 < (uint)pSVar19.Length) {
												buildings._size = uVar3 + 1;
												pSVar19[(int)uVar3] = pSVar8;
												func_0x026009b8(pSVar19.m_Items + (int)uVar3,pSVar8);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(buildings, pSVar8, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
											}
										}
										uStack_a2 = 0;
										uStack_a4 = 0;
										pUVar6 = UnityEngine_Component.get_transform(pIVar13);
										UVar26 = UnityEngine_Transform.get_position(pUVar6);
										pMVar16 = Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_Add__;
										bVar2 = *(bool *)&(((long)pIVar13 + 0x18)).monitor;
										SStack_f8._list._0_2_ = uStack_a4;
										SStack_f8._list._2_1_ = uStack_a2;
										uStack_7c = uStack_a4;
										uStack_7a = uStack_a2;
										pWVar21 = __this_00._items;
										__this_00._version = __this_00._version + 1;
										uVar4 = __this_00._size;
										if (uVar4 < (uint)pWVar21.Length) {
											__this_00._size = uVar4 + 1;
											pWVar21[(int)uVar4].position.x = UVar26.x;
											pWVar21[(int)uVar4].position.y = UVar26.y;
											pWVar21[(int)uVar4].position.z = UVar26.z;
											pWVar21[(int)uVar4].building = uVar3;
											pWVar21[(int)uVar4].sniper = bVar2;
											pWVar21[(int)uVar4].field_0x13 = uStack_a2;
											*(undefined2 *)&pWVar21[(int)uVar4].field_0x11 = uStack_a4;
										}
										else {
											WStack_78._19_1_ = uStack_a2;
											WStack_78._17_2_ = uStack_a4;
											WStack_78.position.x = UVar26.x;
											WStack_78.position.y = UVar26.y;
											WStack_78.position.z = UVar26.z;
											WStack_78.building = uVar3;
											WStack_78.sniper = bVar2;
											System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.AddWithResize(__this_00,&WStack_78, *(MethodInfo_36BBE2C **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
										}
										pUVar6 = UnityEngine_Component.get_transform(pIVar13);
										item = UnityEngine_Transform.get_rotation(pUVar6);
										pMVar16 = Method_System_Collections_Generic_List<Quaternion>_Add__;
										pUVar20 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										uVar3 = __this_01._size;
										if (uVar3 < (uint)pUVar20.Length) {
											__this_01._size = uVar3 + 1;
											pUVar20[(int)uVar3].x = item.x;
											pUVar20[(int)uVar3].y = item.y;
											pUVar20[(int)uVar3].z = item.z;
											pUVar20[(int)uVar3].w = item.w;
										}
										else {
											System_Collections_Generic_List<Quaternion>.AddWithResize(__this_01,item, *(MethodInfo_356E0C0 **) (*(long *)(*(long *)(pMVar16 + 0x20) + 0xc0) + 0x70));
										}
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPoint>_Dispose__);
									if (__this_00 != null)
									{
										System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.GetEnumerator(&SStack_f8,__this_00,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_GetEnumerator__);
										SStack_d0._list =  CONCAT44(SStack_f8._list._4_4_, CONCAT13(SStack_f8._list._3_1_, CONCAT12(SStack_f8._list._2_1_,SStack_f8._list._0_2_)));
										iVar22 = 0;
										SStack_d0._index = SStack_f8._index;
										SStack_d0._version = SStack_f8._version;
										uStack_b8 = uStack_e0;
										SStack_d0._current = SStack_f8._current;
										uStack_b0 = uStack_d8;
										while (bVar2 = System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spot>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spot>_MoveNext__), bVar2) {
											iVar22 = iVar22 + ((byte)uStack_b0 & 1);
										}
										System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spot>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<WeaponSpawnPlanner_Spot>_Dispose__);
										method_00 = Wardraft_Match_WeaponSpawns_TypeInfo;
										if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
											method_00 = func_0x02600b6c();
										}
										pWVar9 = Wardraft_Match_WeaponSpawnSettings.Get(method_00);
										if (pWVar9 != null) {
											iVar1 = __this_00._size - iVar22;
											regular = pWVar9.regularSpawners;
											if (iVar1 <= pWVar9.regularSpawners) {
												regular = iVar1;
											}
											pWVar9 = Wardraft_Match_WeaponSpawnSettings.Get(pWVar9);
											if (pWVar9 != null) {
												iVar1 = pWVar9.sniperSpawners;
												if (iVar22 <= pWVar9.sniperSpawners) {
													iVar1 = iVar22;
												}
												uVar3 = System_Environment.get_TickCount();
												uVar4 = UnityEngine_Object.GetInstanceID(this);
												pWVar10 =  func_0x02600c80(Wardraft_Match_WeaponSpawnCore_TypeInfo);
												Wardraft_Match_WeaponSpawnCore.ctor(pWVar10,this,uVar4 ^ uVar3, in_x3);
												this.core = pWVar10;
												func_0x026009b8(ppWVar23,pWVar10);
												pWVar10 = this.core;
												__this_02 =  func_0x02600c80(System_Func<bool,_int,_int>_TypeInfo);
												pMVar16 = Method_Wardraft_Match_WeaponSpawns_PickGun__;
												System_Func<bool,_int,_int>.ctor(__this_02,this, (longlong)Method_Wardraft_Match_WeaponSpawns_PickGun__, 0x0);
												if (pWVar10 != null) {
													ppSVar25 = &pWVar10.PickGun;
													*ppSVar25 = __this_02;
													func_0x026009b8(ppSVar25,__this_02);
													pWVar10 = *ppWVar23;
													if ((Wardraft_Match_WeaponSpawns_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_04 = Wardraft_Match_WeaponSpawns_<>c. __9__22_1;
													if (__this_04 == null) {
														if ((Wardraft_Match_WeaponSpawns_<>c_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pWVar24 = Wardraft_Match_WeaponSpawns_<>c.__9;
														__this_04 =  func_0x02600c80(System_Action<WeaponSpawnCore_Respawn>_TypeInfo);
														pMVar16 = Method_Wardraft_Match_WeaponSpawns_<>c_<EnsureCore>b__22_1__;
														System_Action<WeaponSpawnCore_Respawn>.ctor(__this_04,pWVar24, (longlong) Method_Wardraft_Match_WeaponSpawns_<>c_<EnsureCore>b__22_1__, 0x0);
														ppSVar11 = &Wardraft_Match_WeaponSpawns_<>c. __9__22_1;
														*ppSVar11 = __this_04;
														func_0x026009b8(ppSVar11,__this_04);
													}
													if (pWVar10 != null) {
														Wardraft_Match_WeaponSpawnCore.add_Respawned(pWVar10,__this_04,pMVar16);
														pWVar10 = *ppWVar23;
														if ((Wardraft_Match_WeaponSpawns_<>c_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														__this_05 = Wardraft_Match_WeaponSpawns_<>c. __9__22_2;
														if (__this_05 == null) {
															if ((Wardraft_Match_WeaponSpawns_<>c_TypeInfo._2).cctor_finished == 0)
															{
																func_0x02600b6c();
															}
															pWVar24 = Wardraft_Match_WeaponSpawns_<>c.__9;
															__this_05 =  func_0x02600c80(System_Action<int>_TypeInfo);
															pMVar16 = Method_Wardraft_Match_WeaponSpawns_<>c_<EnsureCore>b__22_2__;
															System_Action<int>.ctor(__this_05,pWVar24, (longlong) Method_Wardraft_Match_WeaponSpawns_<>c_<EnsureCore>b__22_2__, 0x0);
															ppSVar12 = &Wardraft_Match_WeaponSpawns_<>c. __9__22_2;
															*ppSVar12 = __this_05;
															func_0x026009b8(ppSVar12,__this_05);
														}
														if (pWVar10 != null) {
															Wardraft_Match_WeaponSpawnCore.add_GunTaken(pWVar10,__this_05,pMVar16);
															if (*ppWVar23 != null) {
																Wardraft_Match_WeaponSpawnCore.Setup(*ppWVar23,__this_00,__this_01,buildings,regular,iVar1,in_x6);
																pSVar18 = func_0x02600adc(object___TypeInfo,4);
																iVar22 = __this_00._size;
																SStack_f8._list._0_2_ = (undefined2)iVar22;
																SStack_f8._list._2_1_ = (undefined1)((uint)iVar22 >> 0x10);
																SStack_f8._list._3_1_ = (undefined1)((uint)iVar22 >> 0x18);
																pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_f8);
																if (pSVar18 != null) {
																	if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar18.obj).klass)._1). element_class), lVar14 == 0)) goto LAB_0281c174;
																	if ((int)pSVar18.Length == 0) goto LAB_0281c170;
																	pSVar18[0] = pIVar13;
																	func_0x026009b8(pSVar18.m_Items,pIVar13);
																	if (buildings == null) goto LAB_0281c158;
																	iStack_fc = buildings._size;
																	pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_fc);
																	if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar18.obj).klass)._1). element_class), lVar14 == 0)) {
		LAB_0281c174:
																		uVar15 = func_0x02600cac();
																		FUN_02600b5c(uVar15,0);
																	}
																	if (1 < (uint)pSVar18.Length) {
																		pSVar18[1] = pIVar13;
																		func_0x026009b8(pSVar18.m_Items + 1,pIVar13);
																		iStack_100 = regular;
																		pIVar13 =  func_0x02600b74(int_TypeInfo,&iStack_100);
																		if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar18.obj).klass)._1). element_class), lVar14 == 0)) goto LAB_0281c174;
																		if (2 < (uint)pSVar18.Length) {
																			pSVar18[2] = pIVar13;
																			func_0x026009b8(pSVar18.m_Items + 2,pIVar13);
																			iStack_104 = iVar1;
																			pIVar13 =  func_0x02600b74(int_TypeInfo,&iStack_104);
																			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar18.obj).klass)._1).element_class), lVar14 == 0)) goto LAB_0281c174;
																			if (3 < (uint)pSVar18.Length) {
																				pSVar18[3] = pIVar13;
																				func_0x026009b8(pSVar18.m_Items + 3,pIVar13);
																				pSVar8 = System_String.Format("[Match] Weapon spawns: {0} spots in {1} buildings / towers, {2} + {3} sniper spawners.",pSVar18);
																				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																				}
																				UnityEngine_Debug.Log(pSVar8);
																				return;
																			}
																		}
																	}
		LAB_0281c170:
																	ThrowIndexOutOfRangeException();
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
			}
		}
		LAB_0281c158:
		ThrowNullReferenceException();
	}

	private int PickGun(bool sniper, int lastGun)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		Wardraft_Match_WeaponSpawns_c *method_00;
		Wardraft_Match_WeaponSpawnSettings_o *__this_00;
		MethodInfo *in_x4;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar3;
		ulong uVar4;
		System_Random_o *rng;
		System_String_o *pSVar5;

		rng = this.gunRng;
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		pSVar5 = 0x0;
		if ((-1 < lastGun) && (bVar2)) {
			if ((x == null) || (pWVar3 = x.items, pWVar3 == null)) goto LAB_0281c50c;
			uVar1 = (uint)pWVar3.Length;
			if (lastGun < (int)uVar1) {
				if (pWVar3[(uint)lastGun] == null) goto LAB_0281c50c;
				pSVar5 = pWVar3[(uint)lastGun].key;
			}
			else {
				pSVar5 = 0x0;
			}
		}
		method_00 = Wardraft_Match_WeaponSpawns_TypeInfo;
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_WeaponSpawnSettings.Get(method_00);
		if (__this_00 != null) {
			pSVar5 = Wardraft_Match_WeaponSpawnSettings.Pick(__this_00,sniper,pSVar5,rng,in_x4);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				bVar2 = System_String.IsNullOrEmpty(pSVar5);
				if (!bVar2) {
					if (x != null) {
						pWVar3 = x.items;
						if (pWVar3 != null) {
							uVar4 = 0;
							while (uVar1 = (uint)pWVar3.Length, (long)uVar4 < (long)(int)uVar1) {
								if (pWVar3[uVar4] != null)
								{
									bVar2 = System_String.op_Equality(pWVar3[uVar4].key,pSVar5);
									if (bVar2) goto LAB_0279d660;
									pWVar3 = x.items;
								}
								uVar4 = uVar4 + 1;
							}
						}
						uVar4 = 0xffffffff;
		LAB_0279d660:
						return (int)uVar4;
					}
					goto LAB_0281c50c;
				}
			}
			return -1;
		}
		LAB_0281c50c:
		ThrowNullReferenceException();
	}

	public static int RollGun(bool sniper, int lastGun, Random rng)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		Wardraft_Match_WeaponSpawns_c *method_00;
		Wardraft_Match_WeaponSpawnSettings_o *this;
		MethodInfo *in_x4;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar3;
		ulong uVar4;
		System_String_o *pSVar5;

		x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		pSVar5 = 0x0;
		if ((-1 < lastGun) && (bVar2)) {
			if ((x == null) || (pWVar3 = x.items, pWVar3 == null)) goto LAB_0281c50c;
			uVar1 = (uint)pWVar3.Length;
			if (lastGun < (int)uVar1) {
				if (pWVar3[(uint)lastGun] == null) goto LAB_0281c50c;
				pSVar5 = pWVar3[(uint)lastGun].key;
			}
			else {
				pSVar5 = 0x0;
			}
		}
		method_00 = Wardraft_Match_WeaponSpawns_TypeInfo;
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		this = Wardraft_Match_WeaponSpawnSettings.Get(method_00);
		if (this != null) {
			pSVar5 = Wardraft_Match_WeaponSpawnSettings.Pick(this,sniper,pSVar5,rng,in_x4);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				bVar2 = System_String.IsNullOrEmpty(pSVar5);
				if (!bVar2) {
					if (x != null) {
						pWVar3 = x.items;
						if (pWVar3 != null) {
							uVar4 = 0;
							while (uVar1 = (uint)pWVar3.Length, (long)uVar4 < (long)(int)uVar1) {
								if (pWVar3[uVar4] != null)
								{
									bVar2 = System_String.op_Equality(pWVar3[uVar4].key,pSVar5);
									if (bVar2) goto LAB_0279d660;
									pWVar3 = x.items;
								}
								uVar4 = uVar4 + 1;
							}
						}
						uVar4 = 0xffffffff;
		LAB_0279d660:
						return (int)uVar4;
					}
					goto LAB_0281c50c;
				}
			}
			return -1;
		}
		LAB_0281c50c:
		ThrowNullReferenceException();
	}

	private int Wardraft.Match.IWeaponSpawnWorld.get_NowMs()
	{
		int iVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_Match_IMatchTransport_o *pWVar6;
		float fVar7;
		double dVar8;
		double dVar9;
		double dStack_18;

		pWVar6 = Wardraft_Match_MatchNet.Transport;
		if (pWVar6 != null) {
			lVar3 = *(long *)pWVar6;
			uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
			if (uVar4 != 0) {
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar5 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 3) * 0x10 + 0x138);
						goto LAB_027fd65c;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_Match_IMatchTransport_TypeInfo,3);
		LAB_027fd65c:
			iVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
			return iVar1;
		}
		fVar7 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)(fVar7 * 1000.0);
		dVar8 = (double)func_0x05699b50(dVar9,&dStack_18);
		if (0.0 <= fVar7 * 1000.0) {
			if (dVar8 != 0.5) {
				dStack_18 = (double)(long)(dVar9 + 0.5);
				goto LAB_027fd6b0;
			}
			dVar8 = 1.0;
		}
		else {
			if (dVar8 != -0.5) {
				dStack_18 = (double)(long)(dVar9 + -0.5);
				goto LAB_027fd6b0;
			}
			dVar8 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar8;
		}
		LAB_027fd6b0:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return iVar1;
	}

	private void Wardraft.Match.IWeaponSpawnWorld.CollectPlayers(List<Vector3> into)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Match_MatchRoster_o *__this_03;
		Wardraft_Match_RosterEntry_o *pWVar5;
		Wardraft_Match_MatchDirector_o *pWVar6;
		UnityEngine_Vector3_array *pUVar7;
		UnityEngine_Vector3_o item;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o aSStack_80 [2];

		pWVar6 = this.director;
		aSStack_80[0]._dictionary = 0x0;
		aSStack_80[0]._index = 0;
		aSStack_80[0]._version = 0;
		aSStack_80[0]._currentValue = 0x0;
		if (into != null) {
			into._size = 0;
			into._version = into._version + 1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (__this_01 != null) {
				__this_02 =  Wardraft_Combat_CombatNetwork.get_Players(__this_01);
				if (__this_02 == null) goto LAB_027eb55c;
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
				aSStack_80[0]._index = SStack_98._index;
				aSStack_80[0]._version = SStack_98._version;
				aSStack_80[0]._dictionary = SStack_98._dictionary;
				aSStack_80[0]._currentValue = SStack_98._currentValue;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(aSStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), __this_00 = aSStack_80[0]._currentValue, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar3) {
						if (((*(bool *)((long)__this_00 + 0x5c) == false) && (*(bool *)((long)__this_00 + 0x72) == false)) && (*(int *)((long)__this_00 + 0x50) != 0)) {
							pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
							if (!bVar3) {
								__this_03 = pWVar6.Roster;
								pWVar5 = Wardraft_Match_MatchRoster.ByActor(__this_03,*(int *)((long)__this_00 + 0x50));
								if ((pWVar5 == null) || (pWVar5.inMatch != false)) {
									pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
									item = UnityEngine_Transform.get_position(pUVar4);
									pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
									pUVar7 = into._items;
									into._version = into._version + 1;
									uVar1 = into._size;
									if (uVar1 < (uint)pUVar7.Length) {
										into._size = uVar1 + 1;
										pUVar7[(int)uVar1].x = item.x;
										pUVar7[(int)uVar1].y = item.y;
										pUVar7[(int)uVar1].z = item.z;
									}
									else {
										System_Collections_Generic_List<Vector3>.AddWithResize(into,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(aSStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
			}
			return;
		}
		LAB_027eb55c:
		ThrowNullReferenceException();
	}

	private object Wardraft.Match.IWeaponSpawnWorld.SpawnGun(int spawner, int libIndex, Vector3 at, Quaternion spotRot)
	{
		undefined8 uVar1;
		undefined8 uVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_Object_o *x;
		System_String_o *value;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar4;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		System_String_o *key;
		Wardraft_Weapons_Gun_o *gun;
		Wardraft_Weapons_MagazineWell_o *x_00;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Quaternion_o UVar23;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_130;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_100;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_d0;

		WStack_d0.exactPose = false;
		WStack_d0._25_7_ = 0;
		WStack_d0.chambered = false;
		WStack_d0._17_3_ = 0;
		WStack_d0.rounds = 0;
		WStack_d0.reserve = 0;
		WStack_d0._44_4_ = 0;
		WStack_d0.grabWith = 0x0;
		WStack_d0.insertMag = 0x0;
		WStack_d0.holdStill = false;
		WStack_d0._1_3_ = 0;
		WStack_d0.tag = 0;
		__this_01 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if (__this_01 != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
			if ((-1 < libIndex) && (!bVar3)) {
				if ((__this_00 != null) && (pWVar5 = __this_00.items, pWVar5 != null)) {
					if (pWVar5[(uint)libIndex] != null) {
						key = pWVar5[(uint)libIndex].key;
						x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,libIndex);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						gun = 0x0;
						if (bVar3) {
							if (x == null) goto LAB_0281ced4;
							gun =  UnityEngine_GameObject.GetComponent<object>(x, Method_UnityEngine_GameObject_GetComponent<Gun>__);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(gun,null);
						if (bVar3) {
							return 0x0;
						}
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar10 = (pUVar6.upVector).x;
						fVar7 = (pUVar6.upVector).y;
						fVar8 = (pUVar6.upVector).z;
						if (cRam0000000005e09133 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09133 = '\x01';
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						UVar22 = UnityEngine_Quaternion.op_Multiply(spotRot,pUVar6.forwardVector);
						fVar20 = UVar22.z;
						fVar18 = UVar22.y;
						fVar17 = UVar22.x;
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar15 = (pUVar6.upVector).x;
						fVar13 = (pUVar6.upVector).y;
						fVar12 = (pUVar6.upVector).z;
						fVar9 = fVar12 * fVar12 + fVar15 * fVar15 + fVar13 * fVar13;
						if (UnityEngine_Mathf.Epsilon <= fVar9) {
							fVar11 = fVar20 * fVar12 + fVar17 * fVar15 + fVar18 * fVar13;
							fVar17 = fVar17 - (fVar15 * fVar11) / fVar9;
							fVar18 = fVar18 - (fVar13 * fVar11) / fVar9;
							fVar20 = fVar20 - (fVar12 * fVar11) / fVar9;
						}
						if (fVar17 * fVar17 + fVar18 * fVar18 + fVar20 * fVar20 < 0.0001) {
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar17 = (pUVar6.forwardVector).x;
							fVar18 = (pUVar6.forwardVector).y;
							fVar20 = (pUVar6.forwardVector).z;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar12 = SQRT(fVar20 * fVar20 + fVar17 * fVar17 + fVar18 * fVar18);
						if (fVar12 <= 1e-05) {
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar17 = (pUVar6.zeroVector).x;
							fVar18 = (pUVar6.zeroVector).y;
							fVar20 = (pUVar6.zeroVector).z;
						}
						else {
							fVar17 = fVar17 / fVar12;
							fVar18 = fVar18 / fVar12;
							fVar20 = fVar20 / fVar12;
						}
						UVar22.y = fVar18;
						UVar22.x = fVar17;
						UVar22.z = fVar20;
						UVar23 = UnityEngine_Quaternion.LookRotation(UVar22,UnityEngine_Vector3.upVector);
						fVar9 = UVar23.w;
						fVar13 = UVar23.z;
						fVar20 = UVar23.y;
						fVar17 = UVar23.x;
						UVar23 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
						fVar11 = UVar23.w;
						fVar15 = UVar23.z;
						fVar12 = UVar23.y;
						fVar18 = UVar23.x;
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						value = Wardraft_Holster_AmmoPouch.AmmoKeyFor(gun);
						if (gun != null) {
							x_00 = gun.magazineWell;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar10 = at.x + fVar10 * 0.12;
							fVar16 = (fVar20 * fVar15 + fVar9 * fVar18 + fVar17 * fVar11) - fVar13 * fVar12;
							fVar19 = (fVar13 * fVar18 + fVar9 * fVar12 + fVar20 * fVar11) - fVar17 * fVar15;
							fVar21 = ((fVar9 * fVar11 - fVar17 * fVar18) - fVar20 * fVar12) - fVar13 * fVar15;
							fVar14 = at.y + fVar7 * 0.12;
							fVar7 = at.z + fVar8 * 0.12;
							fVar8 = (fVar17 * fVar12 + fVar9 * fVar15 + fVar13 * fVar11) - fVar20 * fVar18;
							bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
							pWVar4 = 0x0;
							if (bVar3) {
								bVar3 = System_String.IsNullOrEmpty(value);
								pWVar4 = 0x0;
								if (!bVar3) {
									WStack_d0.insertMag = 0x0;
									WStack_d0.holdStill = false;
									WStack_d0._1_3_ = 0;
									WStack_d0.tag = 0;
									WStack_d0.reserve = 0;
									WStack_d0._44_4_ = 0;
									WStack_d0.grabWith = 0x0;
									WStack_d0.chambered = false;
									WStack_d0._17_3_ = 0;
									WStack_d0.rounds = -1;
									WStack_d0.exactPose = true;
									WStack_d0._25_7_ = 0;
									WStack_100.exactPose = true;
									WStack_100._25_7_ = 0;
									WStack_100.chambered = false;
									WStack_100._17_3_ = 0;
									WStack_100.rounds = -1;
									WStack_100.reserve = 0;
									WStack_100._44_4_ = 0;
									WStack_100.grabWith = 0x0;
									WStack_100.insertMag = 0x0;
									WStack_100.holdStill = false;
									WStack_100._1_3_ = 0;
									WStack_100.tag = 0;
									position.y = fVar14;
									position.x = fVar10;
									position.z = fVar7;
									UVar23.y = fVar19;
									UVar23.x = fVar16;
									UVar23.w = fVar21;
									UVar23.z = fVar8;
									pWVar4 = Wardraft_Network_Items_ItemNetwork.Spawn(__this_01,value,position,UVar23,&WStack_100);
								}
							}
							WStack_d0.exactPose = false;
							WStack_d0._25_7_ = 0;
							WStack_d0.chambered = false;
							WStack_d0._17_3_ = 0;
							WStack_d0.rounds = 0;
							WStack_d0.reserve = 0;
							WStack_d0._44_4_ = 0;
							WStack_d0.grabWith = 0x0;
							WStack_d0.holdStill = false;
							WStack_d0._1_3_ = 0;
							WStack_d0.tag = 0;
							WStack_d0.insertMag = pWVar4;
							func_0x026009b8((ulong)&WStack_d0 | 8);
							WStack_d0.tag = spawner + 30000;
							uVar1 = WStack_d0._0_8_;
							WStack_d0.rounds = -1;
							uVar2 = WStack_d0._16_8_;
							WStack_130.insertMag = WStack_d0.insertMag;
							WStack_130.holdStill = WStack_d0.holdStill;
							WStack_130._1_3_ = WStack_d0._1_3_;
							WStack_130.tag = spawner + 30000;
							WStack_130.exactPose = WStack_d0.exactPose;
							WStack_130._25_7_ = WStack_d0._25_7_;
							WStack_130.chambered = WStack_d0.chambered;
							WStack_130._17_3_ = WStack_d0._17_3_;
							WStack_130.rounds = -1;
							WStack_130.reserve = WStack_d0.reserve;
							WStack_130._44_4_ = WStack_d0._44_4_;
							WStack_130.grabWith = WStack_d0.grabWith;
							position_00.y = fVar14;
							position_00.x = fVar10;
							position_00.z = fVar7;
							rotation.y = fVar19;
							rotation.x = fVar16;
							rotation.w = fVar21;
							rotation.z = fVar8;
							WStack_d0._0_8_ = uVar1;
							WStack_d0._16_8_ = uVar2;
							pWVar4 = Wardraft_Network_Items_ItemNetwork.Spawn(__this_01,key,position_00,rotation,&WStack_130);
							return pWVar4;
						}
					}
				}
		LAB_0281ced4:
				ThrowNullReferenceException();
			}
		}
		return 0x0;
	}

	private bool Wardraft.Match.IWeaponSpawnWorld.Taken(object handle, Vector3 spot)
	{
		byte bVar1;
		bool bVar2;
		Wardraft_Match_WeaponSpawns_c *method_00;
		Wardraft_Match_WeaponSpawnSettings_o *pWVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Interaction_Grabbable_o *__this_01;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		if (handle != null) {
			bVar1 = (Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).naturalAligment;
			if ((handle.klass._2).naturalAligment < bVar1) {
				handle = 0x0;
			}
			else if ((handle.klass._2).typeHierarchy[(ulong)bVar1 - 1] != Wardraft_Network_Items_NetworkedGrabbable_TypeInfo) {
				handle = 0x0;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(handle,null);
		if (bVar2) {
			return true;
		}
		if ((handle != null) && (__this_01 =  (((long)handle + 0x18)).m_CachedPtr, __this_01 != null)) {
			bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_01);
			if (bVar2) {
				return true;
			}
			if (__this_01._HeldElsewhere_k__BackingField != false) {
				return true;
			}
			if (__this_01._IsStowed_k__BackingField != false) {
				return true;
			}
			if (__this_01._IsAttached_k__BackingField != false) {
				return true;
			}
			method_00 = Wardraft_Match_WeaponSpawns_TypeInfo;
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_WeaponSpawnSettings.Get(method_00);
			if (pWVar3 != null) {
				fVar7 = pWVar3.takenDistance;
				__this_00 = UnityEngine_Component.get_transform(handle);
				if (__this_00 != null) {
					UVar8 = UnityEngine_Transform.get_position(__this_00);
					fVar4 = UVar8.x - spot.x;
					fVar5 = UVar8.y - spot.y;
					fVar6 = UVar8.z - spot.z;
					return fVar7 * fVar7 < fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Wardraft.Match.IWeaponSpawnWorld.FindLooseTagged(int spawner, List<KeyValuePair<object, Vector3>> into)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *__this_00;
		System_Collections_Generic_KeyValuePair_object__Vector3__array *pSVar5;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		Wardraft_Interaction_Grabbable_o *__this_02;
		UnityEngine_Vector3_o value;
		undefined1 auStack_d8 [16];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_c8;
		undefined1 auStack_c0 [16];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_b0;
		System_Collections_Generic_List_T__o *pSStack_a0;
		undefined1 auStack_98 [24];
		undefined1 auStack_80 [16];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_70;

		auStack_c0._0_8_ = 0x0;
		auStack_c0._8_4_ = 0;
		auStack_c0._12_4_ = 0;
		pWStack_b0 = 0x0;
		if (into != null) {
			iVar4 = into._size;
			into._size = 0;
			into._version = into._version + 1;
			if (0 < iVar4) {
				System_Array.Clear(into._items,0,iVar4);
			}
			__this_01 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (__this_01 != null) {
				Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(__this_01,this.scratch);
				if (this.scratch == null) goto LAB_0281d34c;
				System_Collections_Generic_List<object>.GetEnumerator(auStack_80, this.scratch,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				auStack_c0._8_8_ = auStack_80._8_8_;
				auStack_c0._0_8_ = auStack_80._0_8_;
				pWStack_b0 = pWStack_70;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), item = pWStack_b0, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(item,null);
					if (!bVar3) {
						iVar4 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(__this_01,item);
						if (iVar4 == spawner + 30000) {
							__this_02 = item._Grabbable_k__BackingField;
							bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_02);
							if ((((!bVar3) && (__this_02._HeldElsewhere_k__BackingField == false)) && (__this_02._IsStowed_k__BackingField == false)) && (__this_02._IsAttached_k__BackingField == false)) {
								__this_00 = UnityEngine_Component.get_transform(item);
								value = UnityEngine_Transform.get_position(__this_00);
								auStack_d8._0_8_ = 0x0;
								auStack_d8._8_4_ = 0.0;
								auStack_d8._12_4_ = 0.0;
								pWStack_c8 = 0x0;
								System_Collections_Generic_KeyValuePair<object,_Vector3>.ctor(auStack_d8, item,value,  Method_System_Collections_Generic_KeyValuePair<object,_Vector3>__ctor__);
								pMVar2 = Method_System_Collections_Generic_List<KeyValuePair<object,_Vector3>>_Add__;
								auStack_98._0_8_ = auStack_d8._8_8_;
								pSStack_a0 = auStack_d8._0_8_;
								auStack_98._8_8_ = pWStack_c8;
								pSVar5 = into._items;
								into._version = into._version + 1;
								uVar1 = into._size;
								if (uVar1 < (uint)pSVar5.Length) {
									into._size = uVar1 + 1;
									*(Wardraft_Network_Items_NetworkedGrabbable_o **) &pSVar5[(int)uVar1].value.z = pWStack_c8;
									pSVar5[(int)uVar1].value.x = (float)auStack_d8._8_4_;
									pSVar5[(int)uVar1].value.y = (float)auStack_d8._12_4_;
									pSVar5[(int)uVar1].key = auStack_d8._0_8_;
									func_0x026009b8(pSVar5.m_Items + (int)uVar1,0);
								}
								else {
									auStack_80._8_8_ = auStack_d8._8_8_;
									auStack_80._0_8_ = auStack_d8._0_8_;
									pWStack_70 = pWStack_c8;
									System_Collections_Generic_List<KeyValuePair<object,_Vector3>>.AddWithResize(into, auStack_80, *(MethodInfo_33C5558 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			}
			return;
		}
		LAB_0281d34c:
		ThrowNullReferenceException();
	}

	private void Wardraft.Match.IWeaponSpawnWorld.Flush()
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		System_Byte_array *payload;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		Wardraft_Network_Items_NetWriter_o *__this_01;
		Wardraft_Network_Items_IItemTransport_c *pWVar3;
		ulong uVar4;
		int *piVar5;
		System_Collections_Generic_List_KeyValuePair_int__int___o *pSVar6;
		Wardraft_Network_Items_IItemTransport_o *pWVar7;

		__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if (__this_00 == null) {
			return;
		}
		method_00 = 0x0;
		if (__this_00.flushingSpawns == false) {
			__this_01 = __this_00.outSpawns;
			if (__this_01 == null) {
		LAB_02792910:
				ThrowNullReferenceException();
			}
			if (__this_01._Length_k__BackingField == 0) {
				if (__this_00.outHolders == null) goto LAB_02792910;
				if (__this_00.outHolders._size == 0) {
					return;
				}
			}
			__this_00.flushingSpawns = true;
			if (__this_00._Active_k__BackingField == false) {
				__this_01._Length_k__BackingField = 0;
				pSVar6 = __this_00.outHolders;
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
			}
			else {
				pSVar6 = __this_00.outHolders;
				if (0 < pSVar6._size) {
					pWVar7 = __this_00._Transport_k__BackingField;
					pWVar3 = pWVar7.klass;
					uVar1._0_1_ = (pWVar3._2).rank;
					uVar1._1_1_ = (pWVar3._2).minimumAlignment;
					uVar4 = (ulong)uVar1;
					if (uVar4 != 0) {
						piVar5 = &((pWVar3._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
								pVVar2 = pWVar3.vtable + (*piVar5 + 10);
								goto LAB_02792890;
							}
							uVar4 = uVar4 - 1;
							piVar5 = piVar5 + 4;
						} while (uVar4 != 0);
					}
					pVVar2 = (VirtualInvokeData *) func_0x025e35b8(pWVar7,Wardraft_Network_Items_IItemTransport_TypeInfo,10);
		LAB_02792890:
					(*pVVar2.methodPtr)(pWVar7,pSVar6,pVVar2.method);
					pSVar6 = __this_00.outHolders;
					pSVar6._size = 0;
					pSVar6._version = pSVar6._version + 1;
					__this_01 = __this_00.outSpawns;
					method_00 = extraout_x1_00;
				}
				if (0 < __this_01._Length_k__BackingField) {
					payload = Wardraft_Network_Items_NetWriter.ToArray(__this_01,method_00);
					__this_00.outSpawns._Length_k__BackingField = 0;
					Wardraft_Network_Items_ItemNetwork.Send(__this_00,0x9e,payload,true,0,in_x5);
					__this_00._SpawnMessagesSent_k__BackingField = __this_00._SpawnMessagesSent_k__BackingField + 1;
				}
			}
			__this_00.flushingSpawns = false;
		}
		return;
	}

	private void Wardraft.Match.IWeaponSpawnWorld.Send(byte[] payload, int target)
	{
		int iVar1;
		bool bVar2;
		undefined8 *puVar3;
		MethodInfo *method_00;
		Wardraft_Match_MatchNet_StaticFields *pWVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Match_IMatchTransport_o *pWVar8;

		method_00 = 0xbd;
		bVar2 = Wardraft_Match_MatchNet.get_Online(method_00);
		if (!bVar2) {
			return;
		}
		pWVar4 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar1 = pWVar4._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar4 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar8 = pWVar4.Transport;
		pWVar4._Sent_k__BackingField = iVar1 + 1;
		lVar5 = *(long *)pWVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar3)(pWVar8,0xbd,payload,target,puVar3[1]);
		return;
	}

	public static void OnStateMessage(byte[] payload)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_WeaponSpawnCore_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		Wardraft_Match_WeaponSpawns_o *pWVar4;
		bool abStack_24 [4];

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar4 = Wardraft_Match_WeaponSpawns.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar4,null);
		if (bVar1) {
			return;
		}
		method_00 = extraout_x1_01;
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_02;
		}
		pWVar4 = Wardraft_Match_WeaponSpawns.instance;
		if (pWVar4 != null) {
			Wardraft_Match_WeaponSpawns.EnsureCore(pWVar4,method_00);
			pWVar4 = Wardraft_Match_WeaponSpawns.instance;
			if (pWVar4 != null) {
				if (pWVar4.core == null) {
					return;
				}
				bVar1 = Wardraft_Match_MatchNet.get_IsAuthority();
				if (bVar1) {
					return;
				}
				if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Match_WeaponSpawns.instance;
				if ((pWVar4 != null) && (pWVar3 = pWVar4.core, pWVar3 != null)) {
					abStack_24[0] = false;
					Wardraft_Network_Items_NetReader.ctor(&stack0xffffffffffffffe0,payload);
					iVar2 = Wardraft_Match_WeaponSpawnPlanner.Read(pWVar3.planner, &stack0xffffffffffffffe0, pWVar3._RoundId_k__BackingField,abStack_24,in_x4);
					if (iVar2 != -0x80000000) {
						pWVar3._RoundId_k__BackingField = iVar2;
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void SendSnapshot(int target)
	{
		int iVar1;
		ushort uVar2;
		int count;
		bool bVar3;
		System_Byte_array *pSVar4;
		VirtualInvokeData *pVVar5;
		Wardraft_Match_WeaponSpawnCore_o *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x5;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *pSVar7;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Match_WeaponSpawns_o *pWVar11;
		int first;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar12;

		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_WeaponSpawns_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar11 = Wardraft_Match_WeaponSpawns.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (!bVar3) {
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Match_WeaponSpawns.instance;
			if (pWVar11 == null) goto LAB_0281d6bc;
			if (pWVar11.core != null) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (bVar3) {
					if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_Match_WeaponSpawns.instance;
					if ((pWVar11 != null) && (pWVar11.core != null)) {
						if (pWVar11.core._RoundId_k__BackingField == -0x80000000) {
							return;
						}
						if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar11 = Wardraft_Match_WeaponSpawns.instance;
							if (pWVar11 == null) goto LAB_0281d6bc;
						}
						pWVar6 = pWVar11.core;
						if (pWVar6 != null) {
							if ((pWVar6.planner != null) && (pSVar7 = pWVar6.planner.spawners, pSVar7 != null)) {
								iVar1 = pSVar7._size;
								if (0 < iVar1) {
									first = 0;
									do {
										if (pWVar6.w == null) goto LAB_028186e0;
										Wardraft_Network_Items_NetWriter.Clear(pWVar6.w);
										if (pWVar6.planner == null) goto LAB_028186e0;
										count = iVar1 - first;
										if (0x13 < count) {
											count = 0x14;
										}
										Wardraft_Match_WeaponSpawnPlanner.Write(pWVar6.planner,pWVar6.w,pWVar6._RoundId_k__BackingField,first,count, in_x5);
										if (pWVar6.w == null) goto LAB_028186e0;
										pWVar12 = pWVar6.world;
										pSVar4 = Wardraft_Network_Items_NetWriter.ToArray(pWVar6.w);
										if (pWVar12 == null) goto LAB_028186e0;
										pWVar8 = pWVar12.klass;
										uVar2._0_1_ = (pWVar8._2).rank;
										uVar2._1_1_ = (pWVar8._2).minimumAlignment;
										uVar9 = (ulong)uVar2;
										if (uVar9 != 0) {
											piVar10 = &((pWVar8._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) {
													pVVar5 = pWVar8.vtable + (*piVar10 + 6);
													goto LAB_028186a8;
												}
												uVar9 = uVar9 - 1;
												piVar10 = piVar10 + 4;
											} while (uVar9 != 0);
										}
										pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,6);
		LAB_028186a8:
										(*pVVar5.methodPtr)(pWVar12,pSVar4,target,pVVar5.method);
										first = first + 0x14;
									} while (first < iVar1);
								}
								return;
							}
		LAB_028186e0:
							ThrowNullReferenceException();
						}
					}
		LAB_0281d6bc:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	public static bool AtItsPoint(NetworkedGrabbable item, int tag)
	{
		uint index;
		int index_00;
		ushort uVar1;
		ushort uVar2;
		byte bVar3;
		bool bVar4;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spawner__o *this;
		Il2CppObject *pIVar5;
		System_Collections_Generic_List_WeaponSpawnPlanner_Spot__o *pSVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Match_WeaponSpawnCore_o *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Object_array *pSVar9;
		Wardraft_Match_IWeaponSpawnWorld_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Match_IWeaponSpawnWorld_o *pWVar13;
		Wardraft_Match_WeaponSpawns_o *pWVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		Wardraft_Match_WeaponSpawnPlanner_Spot_o WStack_58;

		index = tag - 30000;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(item,null);
		if ((999 < index) || (bVar4)) {
			return false;
		}
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar14 = Wardraft_Match_WeaponSpawns.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(pWVar14,null);
		if (bVar4) {
			return false;
		}
		method_00 = extraout_x1;
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		pWVar14 = Wardraft_Match_WeaponSpawns.instance;
		if (pWVar14 == null) {
		LAB_0281d814:
			ThrowNullReferenceException();
		}
		Wardraft_Match_WeaponSpawns.EnsureCore(pWVar14,method_00);
		pWVar14 = Wardraft_Match_WeaponSpawns.instance;
		if (pWVar14 == null) goto LAB_0281d814;
		if (pWVar14.core == null) {
			return false;
		}
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar14 = Wardraft_Match_WeaponSpawns.instance;
			if (pWVar14 == null) goto LAB_0281d814;
		}
		pWVar8 = pWVar14.core;
		if (pWVar8 == null) goto LAB_0281d814;
		if ((int)index < 0) goto LAB_02819d64;
		if ((pWVar8.planner == null) || (this = pWVar8.planner.spawners, this == null)) goto LAB_02819ea8;
		bVar3 = 0;
		if ((item == null) || (this._size <= (int)index)) goto LAB_02819d68;
		pIVar5 = System_Collections_Generic_List<object>.get_Item(this,index,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spawner>_get_Item__);
		if (pIVar5 == null) goto LAB_02819ea8;
		bVar3 = 0;
		if (*(char *)((long)&pIVar5[1].klass + 1) == '\0') goto LAB_02819d68;
		index_00 = *(int *)((long)&pIVar5[1].klass + 4);
		if (index_00 < 0) {
		LAB_02819d64:
			bVar3 = 0;
			goto LAB_02819d68;
		}
		pSVar9 = pWVar8.handles;
		if (pSVar9 == null) goto LAB_02819ea8;
		if (pSVar9[index] == null) {
			if ((pWVar8.planner == null) || (pSVar6 = pWVar8.planner.spots, pSVar6 == null)) {
		LAB_02819ea8:
				ThrowNullReferenceException();
			}
			pWVar13 = pWVar8.world;
			System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_58,pSVar6,index_00,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
			if (pWVar13 == null) goto LAB_02819ea8;
			pWVar10 = pWVar13.klass;
			uVar1._0_1_ = (pWVar10._2).rank;
			uVar1._1_1_ = (pWVar10._2).minimumAlignment;
			uVar11 = (ulong)uVar1;
			fVar16 = WStack_58.position.y;
			fVar17 = WStack_58.position.x;
			fVar15 = WStack_58.position.z;
			if (uVar11 != 0) {
				piVar12 = &((pWVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) goto LAB_02819e74;
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
		}
		else {
			if (pSVar9[index] != item) goto LAB_02819d64;
			if ((pWVar8.planner == null) || (pSVar6 = pWVar8.planner.spots, pSVar6 == null)) goto LAB_02819ea8;
			pWVar13 = pWVar8.world;
			System_Collections_Generic_List<WeaponSpawnPlanner_Spot>.get_Item(&WStack_58,pSVar6,index_00,  Method_System_Collections_Generic_List<WeaponSpawnPlanner_Spot>_get_Item__);
			if (pWVar13 == null) goto LAB_02819ea8;
			pWVar10 = pWVar13.klass;
			uVar2._0_1_ = (pWVar10._2).rank;
			uVar2._1_1_ = (pWVar10._2).minimumAlignment;
			uVar11 = (ulong)uVar2;
			fVar16 = WStack_58.position.y;
			fVar17 = WStack_58.position.x;
			fVar15 = WStack_58.position.z;
			if (uVar11 != 0) {
				piVar12 = &((pWVar10._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Match_IWeaponSpawnWorld_TypeInfo) goto LAB_02819e74;
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
		}
		pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pWVar13,Wardraft_Match_IWeaponSpawnWorld_TypeInfo,3);
		WStack_58.position.y = fVar16;
		WStack_58.position.x = fVar17;
		WStack_58.position.z = fVar15;
		LAB_02819e84:
		bVar3 = (*pVVar7.methodPtr) (WStack_58.position.x,WStack_58.position.y,WStack_58.position.z,pWVar13,item, pVVar7.method);
		bVar3 = bVar3 ^ 1;
		LAB_02819d68:
		return (bool)(bVar3 & 1);
		LAB_02819e74:
		pVVar7 = pWVar10.vtable + (*piVar12 + 3);
		goto LAB_02819e84;
	}

	public void .ctor()
	{
		int Seed;
		System_Collections_Generic_List_NetworkedGrabbable__o *__this_00;
		System_Random_o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
		this.scratch = __this_00;
		func_0x026009b8(&this.scratch,__this_00);
		Seed = System_Environment.get_TickCount();
		__this_01 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_01,Seed);
		this.gunRng = __this_01;
		func_0x026009b8(&this.gunRng,__this_01);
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
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_WeaponSpawnPoint__o **ppSVar4;

		Wardraft_Match_WeaponSpawns.TestRespawnSeconds = -1.0;
		this =  func_0x02600c80(System_Collections_Generic_List<WeaponSpawnPoint>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<WeaponSpawnPoint>__ctor__);
		ppSVar4 = &Wardraft_Match_WeaponSpawns.Points;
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

