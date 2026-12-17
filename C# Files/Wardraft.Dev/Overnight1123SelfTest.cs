// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class Overnight1123SelfTest.FakeTransport : ICombatTransport // TypeDefIndex: 1347
{
	// Fields
	public readonly int actor; // 0x10
	public readonly List<CombatNetwork> peers; // 0x18

	// Properties
	public bool Online { get; }
	public int LocalActor { get; }

	// Methods

	public void .ctor(int a)
	{
		System_Collections_Generic_List_CombatNetwork__o *__this_00;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CombatNetwork>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<CombatNetwork>__ctor__);
		this.peers = __this_00;
		func_0x026009b8(&this.peers,__this_00);
		System_Object.ctor(this);
		this.actor = a;
		return;
	}

	public bool get_Online()
	{
		return true;
	}

	public int get_LocalActor()
	{
		return this.actor;
	}

	public bool IsActorInRoom(int a)
	{
		return true;
	}

	public string GetPlayerName(int a)
	{
		System_String_o *pSVar1;
		int iStack_14;

		iStack_14 = a;
		pSVar1 = System_Int32.ToString((int)&iStack_14);
		pSVar1 = System_String.Concat("P",pSVar1);
		return pSVar1;
	}

	public void Send(CombatMessage kind, byte[] payload, int target = 0)
	{
		Il2CppObject *__this_00;
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.peers,  Method_System_Collections_Generic_List<CombatNetwork>_GetEnumerator__);
		LAB_02ab6334:
		bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_MoveNext__);
		__this_00 = SStack_58._current;
		if (!bVar1) {
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_Dispose__);
			return;
		}
		if (target != 0) goto code_r0x02ab634c;
		goto LAB_02ab636c;
		code_r0x02ab634c:
		iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(SStack_58._current);
		if (iVar2 == target) {
		LAB_02ab636c:
			Wardraft_Combat_CombatNetwork.OnMessage(__this_00,kind,this.actor,payload);
		}
		goto LAB_02ab6334;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Overnight1123SelfTest.<>c__DisplayClass17_0 // TypeDefIndex: 1348
{
	// Fields
	public int fired; // 0x10
	public int gained; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(int g, int hp)
	{
		this.fired = this.fired + 1;
		this.gained = g;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Overnight1123SelfTest.<>c__DisplayClass17_1 // TypeDefIndex: 1349
{
	// Fields
	public int whiz; // 0x10
	public Vector3 lastDir; // 0x14
	public FieldInfo fWhizzed; // 0x20
	public Bullet b; // 0x28
	public FieldInfo fSteps; // 0x30
	public Transform head; // 0x38
	public MethodInfo check; // 0x40

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__1(Vector3 p, Vector3 d, float dist)
	{
		int iVar1;

		iVar1 = this.whiz;
		(this.lastDir).x = d.x;
		(this.lastDir).y = d.y;
		(this.lastDir).z = d.z;
		this.whiz = iVar1 + 1;
		return;
	}

	internal int <Test>g__Shoot|2(Vector3 off, bool own)
	{
		System_Reflection_FieldInfo_o *pSVar1;
		int iVar2;
		Il2CppObject *pIVar3;
		System_Object_array *parameters;
		long lVar4;
		undefined8 uVar5;
		System_Reflection_MethodInfo_o *__this_00;
		Wardraft_Weapons_Bullet_o *pWVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		float fStack_98;
		float fStack_94;
		float fStack_90;
		float fStack_88;
		float fStack_84;
		float fStack_80;
		undefined4 uStack_78;
		undefined1 auStack_74 [4];

		pSVar1 = this.fWhizzed;
		pWVar6 = this.b;
		auStack_74[0] = own;
		pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_74);
		if (pSVar1 != null) {
			System_Reflection_FieldInfo.SetValue(pSVar1,pWVar6,pIVar3);
			pWVar6 = this.b;
			pSVar1 = this.fSteps;
			uStack_78 = 1;
			pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_78);
			if (pSVar1 != null) {
				System_Reflection_FieldInfo.SetValue(pSVar1,pWVar6,pIVar3);
				if (this.head != null) {
					iVar2 = this.whiz;
					UVar7 = UnityEngine_Transform.get_position(this.head);
					__this_00 = this.check;
					pWVar6 = this.b;
					parameters = func_0x02600adc(object___TypeInfo,2);
					if (this.head != null) {
						UVar8 = UnityEngine_Transform.get_forward(this.head);
						fStack_88 = off.x + (UVar7.x - UVar8.x * 6.0);
						fStack_84 = off.y + (UVar7.y - UVar8.y * 6.0);
						fStack_80 = off.z + (UVar7.z - UVar8.z * 6.0);
						pIVar3 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_88);
						if (parameters != null) {
							if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((parameters.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02ab66ec:
								uVar5 = func_0x02600cac();
								FUN_02600b5c(uVar5,0);
							}
							if ((int)parameters.Length == 0) {
		LAB_02ab66e8:
								ThrowIndexOutOfRangeException();
							}
							parameters[0] = pIVar3;
							func_0x026009b8(parameters.m_Items,pIVar3);
							if (this.head != null) {
								UVar8 = UnityEngine_Transform.get_forward(this.head);
								fStack_98 = off.x + UVar7.x + UVar8.x * 6.0;
								fStack_94 = off.y + UVar7.y + UVar8.y * 6.0;
								fStack_90 = off.z + UVar7.z + UVar8.z * 6.0;
								pIVar3 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_98);
								if ((pIVar3 != null) && (lVar4 = func_0x02600b70(pIVar3,(((parameters.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02ab66ec;
								if ((uint)parameters.Length < 2) goto LAB_02ab66e8;
								parameters[1] = pIVar3;
								func_0x026009b8(parameters.m_Items + 1,pIVar3);
								if (__this_00 != null) {
									System_Reflection_MethodBase.Invoke(__this_00,pWVar6, parameters);
									return this.whiz - iVar2;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Overnight1123SelfTest.<>c__DisplayClass17_2 // TypeDefIndex: 1350
{
	// Fields
	public Gun gun; // 0x10
	public int shots; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__3(Gun x)
	{
		bool bVar1;
		Wardraft_Weapons_Gun_o *y;

		y = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,y);
		if (bVar1) {
			this.shots = this.shots + 1;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct Overnight1123SelfTest.<>c__DisplayClass17_3 // TypeDefIndex: 1351
{
	// Fields
	public MethodInfo mi; // 0x0
	public CapsuleCollider cap; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class Overnight1123SelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1352
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Overnight1123SelfTest <>4__this; // 0x20
	private Overnight1123SelfTest.<>c__DisplayClass17_1 <>8__1; // 0x28
	private Overnight1123SelfTest.<>c__DisplayClass17_2 <>8__2; // 0x30
	private float <wl>5__2; // 0x38
	private Action<Vector3, Vector3, float> <rec>5__3; // 0x40
	private GameObject <go>5__4; // 0x48
	private HandGrabber <right>5__5; // 0x50
	private ItemNetwork <net>5__6; // 0x58
	private CombatNetwork <core>5__7; // 0x60
	private NetworkedGrabbable <g>5__8; // 0x68
	private Action<Gun> <on>5__9; // 0x70
	private Player <loco>5__10; // 0x78
	private Rigidbody <rb>5__11; // 0x80
	private CorpseView <c>5__12; // 0x88
	private Vector3[] <p>5__13; // 0x90
	private Quaternion[] <q>5__14; // 0x98
	private float <y0>5__15; // 0xA0
	private bool <took>5__16; // 0xA4
	private int <kept0>5__17; // 0xA8
	private int <locks>5__18; // 0xAC
	private Vector3 <rest>5__19; // 0xB0
	private bool <tookBig>5__20; // 0xBC
	private bool <tookFinal>5__21; // 0xBD
	private float <mid>5__22; // 0xC0
	private float <wr>5__23; // 0xC4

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
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		Il2CppType *pIVar4;
		bool bVar5;
		bool bVar6;
		byte bVar7;
		byte bVar8;
		bool bVar9;
		bool bVar10;
		uint uVar11;
		int iVar12;
		int iVar13;
		int iVar14;
		UnityEngine_Quaternion_array *pUVar15;
		Wardraft_Dev_Overnight1123SelfTest_FakeTransport_o *__this_00;
		Wardraft_Dev_Overnight1123SelfTest_FakeTransport_o *__this_01;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_Collections_Generic_List_CombatNetwork__o *pSVar16;
		longlong lVar17;
		longlong lVar18;
		System_Delegate_o *pSVar19;
		System_Action_Vector3__Vector3__float__o *pSVar20;
		Wardraft_Combat_CorpseView_o *pWVar21;
		Wardraft_Combat_CorpseView_c *pWVar22;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar23;
		UnityEngine_AnimationCurve_o *pUVar24;
		UnityEngine_AnimationCurve_o *pUVar25;
		System_String_o *a;
		System_String_o *a_00;
		System_Action_int__int__o *__this_03;
		System_String_array *values;
		Il2CppObject *pIVar26;
		Il2CppObject *pIVar27;
		System_Object_array *pSVar28;
		long lVar29;
		Wardraft_Match_MatchRoster_o *__this_04;
		Wardraft_Match_RosterEntry_o *pWVar30;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *pSVar31;
		VirtualInvokeData *pVVar32;
		long *plVar33;
		undefined8 *puVar34;
		Wardraft_Match_RosterEntry_o *pWVar35;
		Wardraft_Combat_CombatSettings_o *pWVar36;
		Wardraft_Combat_KillNotice_o *__this_05;
		Wardraft_Dev_Overnight1123SelfTest___c__DisplayClass17_1_o *pWVar37;
		UnityEngine_GameObject_o *__this_06;
		Wardraft_Weapons_Bullet_o *pWVar38;
		System_Reflection_FieldInfo_o *pSVar39;
		System_Reflection_MethodInfo_o *pSVar40;
		Wardraft_Network_Items_NetWriter_o *__this_07;
		Wardraft_Match_MatchRoster_o *__this_08;
		System_Byte_array *data;
		UnityEngine_Object_o *pUVar41;
		UnityEngine_Transform_o *pUVar42;
		System_Type_o *pSVar43;
		Wardraft_Combat_PlayerCombatState_o *pWVar44;
		Il2CppObject *pIVar45;
		System_String_o *pSVar46;
		Wardraft_Dev_Overnight1123SelfTest_c *pWVar47;
		undefined8 uVar48;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		Wardraft_Interaction_HandGrabber_o *__;
		System_String_o *in_x2;
		System_String_o *in_x3;
		MethodInfo *pMVar49;
		MethodInfo *method_00;
		Wardraft_Combat_CombatNetwork_array *pWVar50;
		Wardraft_Network_Items_NetworkedGun_o *pWVar51;
		UnityEngine_Vector3_array *pUVar52;
		UnityEngine_Vector3_StaticFields *pUVar53;
		Wardraft_Combat_CombatNetwork_o *pWVar54;
		Wardraft_Interaction_HandGrabber_o *pWVar55;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar56;
		System_Single_array *pSVar57;
		Wardraft_Effects_NearMissStreaks_StaticFields *pWVar58;
		int *piVar59;
		System_Text_StringBuilder_o *pSVar60;
		Wardraft_Dev_Overnight1123SelfTest_o *__this_09;
		UnityEngine_Vector3_array **ppUVar61;
		Wardraft_Dev_Overnight1123SelfTest___c__DisplayClass17_2_o *pWVar62;
		System_Action_Gun__o **ppSVar63;
		Wardraft_Network_Items_ItemNetwork_o *pWVar64;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar65;
		System_Action_Gun__o *pSVar66;
		GorillaLocomotion_Player_o *pGVar67;
		UnityEngine_Quaternion_array **ppUVar68;
		UnityEngine_Rigidbody_o *pUVar69;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar70;
		Wardraft_Dev_Overnight1123SelfTest___c__DisplayClass17_1_o **ppWVar71;
		GorillaLocomotion_Player_o **ppGVar72;
		Wardraft_Combat_CorpseView_o **ppWVar73;
		ulong uVar74;
		Wardraft_Combat_CombatNetwork_o **ppWVar75;
		UnityEngine_GameObject_o **ppUVar76;
		Wardraft_Weapons_Bullet_o **ppWVar77;
		System_Reflection_FieldInfo_o **ppSVar78;
		System_Reflection_MethodInfo_o **ppSVar79;
		UnityEngine_Transform_o **ppUVar80;
		System_Action_Vector3__Vector3__float__o **ppSVar81;
		System_Action_Vector3__Vector3__float__c *pSVar82;
		char cVar83;
		undefined4 uVar84;
		undefined4 uVar85;
		undefined4 uVar86;
		float fVar87;
		float fVar88;
		undefined4 uVar90;
		undefined4 uVar91;
		undefined4 uVar92;
		double dVar89;
		float fVar93;
		undefined8 in_d1;
		undefined4 uVar94;
		undefined8 in_d2;
		undefined4 uVar95;
		double dVar96;
		float fVar97;
		float fVar98;
		float fVar99;
		float fVar100;
		float fVar101;
		UnityEngine_Vector3_o closest;
		UnityEngine_Vector3_o UVar102;
		UnityEngine_Vector3_o UVar103;
		UnityEngine_Vector3_o closest_00;
		UnityEngine_Vector3_o UVar104;
		UnityEngine_Vector3_o off;
		UnityEngine_Vector3_o off_00;
		UnityEngine_Quaternion_o UVar105;
		undefined1 auStack_1fc [4];
		System_Nullable_HandGrabber_SimulatedInput__o SStack_1f8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1e0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_1b0;
		int iStack_19c;
		bool bStack_198;
		undefined7 uStack_197;
		Wardraft_Interaction_HandGrabber_o *pWStack_190;
		int iStack_188;
		undefined4 uStack_184;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_180;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_150;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		float fStack_114;
		System_Reflection_MethodInfo_o *pSStack_110;
		UnityEngine_Collider_o *pUStack_108;
		Wardraft_Network_Items_NetReader_o WStack_100;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_f0;
		Wardraft_Interaction_HandGrabber_o *pWStack_c0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_b8;

		uVar95 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar94 = (undefined4)((ulong)in_d1 >> 0x20);
		pWStack_c0 = 0x0;
		WStack_100.data = 0x0;
		WStack_100.position = 0;
		WStack_100.failed = false;
		WStack_100._13_3_ = 0;
		WStack_f0.exactPose = false;
		WStack_f0._25_7_ = 0;
		WStack_f0.chambered = false;
		WStack_f0._17_3_ = 0;
		WStack_f0.rounds = 0;
		WStack_f0.reserve = 0;
		WStack_f0._44_4_ = 0;
		WStack_f0.grabWith = 0x0;
		WStack_f0.insertMag = 0x0;
		WStack_f0.holdStill = false;
		WStack_f0._1_3_ = 0;
		WStack_f0.tag = 0;
		pSStack_110 = 0x0;
		pUStack_108 = 0x0;
		if (0x21 < (uint)this.__1__state) {
			return false;
		}
		__this_09 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_Overnight1123SelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_Overnight1123SelfTest_TypeInfo,method);
			}
			Wardraft_Dev_Overnight1123SelfTest._Running_k__BackingField = true;
			if (__this_09 != null) {
				__this_09.failures = 0;
				pSVar60 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar60,"=== overnight_1123 section 1 self-test ===\n");
				__this_09.report = pSVar60;
				func_0x026009b8(&__this_09.report,pSVar60);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar41 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar5 = UnityEngine_Object.op_Inequality(pUVar41,null);
				if (bVar5) {
					if (pUVar41 == null) break;
					UnityEngine_Behaviour.set_enabled(pUVar41,false);
				}
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_SelfKillSelfTest.StopXR();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo,method);
			}
			fVar87 = Wardraft_Match_MatchLocalFlow.VoiceVolumeAt(0.0);
			fVar99 = Wardraft_Match_MatchLocalFlow.VoiceVolumeAt(3.0);
			fVar97 = Wardraft_Match_MatchLocalFlow.VoiceVolumeAt(15.0);
			fVar98 = Wardraft_Match_MatchLocalFlow.VoiceVolumeAt(29.0);
			fVar100 = Wardraft_Match_MatchLocalFlow.VoiceVolumeAt(31.0);
			if ((0.001 <= ABS(fVar87 + -1.0)) || (0.001 <= ABS(fVar99 + -1.0))) {
				bVar5 = false;
			}
			else if (0.01 <= ABS(fVar97 + -0.5555556)) {
				bVar5 = false;
			}
			else if (fVar98 <= 0.0) {
				bVar5 = false;
			}
			else if (0.06 <= fVar98) {
				bVar5 = false;
			}
			else {
				bVar5 = fVar100 == 0.0;
			}
			pSVar28 = func_0x02600adc(object___TypeInfo,5);
			SStack_150._0_4_ = fVar87;
			pIVar45 = func_0x02600b74(float_TypeInfo,&SStack_150);
			if (pSVar28 == null) break;
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((int)pSVar28.Length == 0) goto code_r0x02abc1e8;
			pSVar28[0] = pIVar45;
			func_0x026009b8(pSVar28.m_Items,pIVar45);
			WStack_1b0.grip = fVar99;
			pIVar45 = func_0x02600b74(float_TypeInfo,&WStack_1b0);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((uint)pSVar28.Length < 2) goto code_r0x02abc1e8;
			pSVar28[1] = pIVar45;
			func_0x026009b8(pSVar28.m_Items + 1,pIVar45);
			SStack_1f8._0_4_ = fVar97;
			pIVar45 = func_0x02600b74(float_TypeInfo,&SStack_1f8);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((uint)pSVar28.Length < 3) goto code_r0x02abc1e8;
			pSVar28[2] = pIVar45;
			func_0x026009b8(pSVar28.m_Items + 2,pIVar45);
			WStack_b8.grip = fVar98;
			pIVar45 = func_0x02600b74(float_TypeInfo,&WStack_b8);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((uint)pSVar28.Length < 4) goto code_r0x02abc1e8;
			pSVar28[3] = pIVar45;
			func_0x026009b8(pSVar28.m_Items + 3,pIVar45);
			fStack_114 = fVar100;
			pIVar45 = func_0x02600b74(float_TypeInfo,&fStack_114);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((uint)pSVar28.Length < 5) goto code_r0x02abc1e8;
			pSVar28[4] = pIVar45;
			func_0x026009b8(pSVar28.m_Items + 4,pIVar45);
			pSVar46 = System_String.Format("1.13 voice curve: 0 m {0:F2}, 3 m {1:F2}, 15 m {2:F3} (even fade), 29 m {3:F3}, 31 m {4:F3} (silent)",pSVar28);
			if (__this_09 == null) break;
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar12 = Wardraft_CargoPlane_Destinations.get_Current();
			Wardraft_CargoPlane_Destinations.set_Current(4);
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar24 = Wardraft_Match_MatchLocalFlow.VoiceCurve();
			Wardraft_CargoPlane_Destinations.set_Current(2);
			pUVar25 = Wardraft_Match_MatchLocalFlow.VoiceCurve();
			if (__this_09 == null) break;
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,pUVar24 == pUVar25,"1.13 DEATHMATCH and DRAFT ZONE use the SAME curve object",in_x3);
			Wardraft_CargoPlane_Destinations.set_Current(4);
			pSVar46 = Wardraft_Match_ModeNames.get_Current();
			Wardraft_CargoPlane_Destinations.set_Current(2);
			a = Wardraft_Match_ModeNames.get_Current();
			Wardraft_CargoPlane_Destinations.set_Current(iVar12);
			bVar5 = System_String.op_Equality(pSVar46,"DEATHMATCH");
			if ((bVar5) && (bVar5 = System_String.op_Equality(a,"DRAFT ZONE"), bVar5)) {
				a_00 = Wardraft_CargoPlane_PartyRules.ModeName(1);
				bVar5 = System_String.op_Equality(a_00,"DEATHMATCH");
			}
			else {
				bVar5 = false;
			}
			values = func_0x02600adc(string___TypeInfo,5);
			if (values == null) break;
			if ((int)values.Length == 0) goto code_r0x02abc1e8;
			values[0] = "1.7 mode names: DEATHMATCH session -> '";
			func_0x026009b8(values.m_Items);
			if ((uint)values.Length < 2) goto code_r0x02abc1e8;
			values[1] = pSVar46;
			func_0x026009b8(values.m_Items + 1,pSVar46);
			if ((uint)values.Length < 3) goto code_r0x02abc1e8;
			values[2] = "', DRAFT ZONE session -> '";
			func_0x026009b8(values.m_Items + 2);
			if ((uint)values.Length < 4) goto code_r0x02abc1e8;
			values[3] = a;
			func_0x026009b8(values.m_Items + 3,a);
			if ((uint)values.Length < 5) goto code_r0x02abc1e8;
			values[4] = "'";
			func_0x026009b8();
			pSVar46 = System_String.Concat(values);
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
			pMVar49 = 0x0;
			pSVar46 = Wardraft_Loading_NetMessages.ForFailure("MaxCcuReached",true,false,false);
			bVar5 = System_String.op_Equality(pSVar46,"SERVERS ARE FULL, TRY AGAIN IN A MINUTE");
			if (bVar5) {
				pMVar49 = 0x0;
				pSVar46 = Wardraft_Loading_NetMessages.ForFailure("PhotonCloudTimeout",true,false,false);
				bVar5 = System_String.op_Equality(pSVar46,"NO INTERNET CONNECTION");
				if (bVar5) {
					pMVar49 = 0x0;
					pSVar46 = Wardraft_Loading_NetMessages.ForFailure("Ok",false,false,false);
					bVar5 = System_String.op_Equality(pSVar46,"NO INTERNET CONNECTION");
					if (!bVar5) goto joined_r0x02abc06c;
					pMVar49 = 0x0;
					pSVar46 = Wardraft_Loading_NetMessages.ForFailure("GameNotFound",true,true,false);
					bVar5 = System_String.op_Equality(pSVar46,"UPDATE WARDRAFT TO PLAY ONLINE");
					if (!bVar5) goto joined_r0x02abc06c;
					pMVar49 = 0x0;
					pSVar46 = Wardraft_Loading_NetMessages.ForFailure("IncompatibleConfiguration",true,false,false);
					bVar5 = System_String.op_Equality(pSVar46,"UPDATE WARDRAFT TO PLAY ONLINE");
					if (!bVar5) goto joined_r0x02abc06c;
					pMVar49 = 0x1;
					pSVar46 = Wardraft_Loading_NetMessages.ForFailure("ConnectionTimeout",true,false,true);
					bVar5 = System_String.op_Equality(pSVar46,"CONNECTION LOST");
					if (!bVar5) goto joined_r0x02abc06c;
					iVar12 = Wardraft_Loading_NetMessages.CompareVersions("0.10","0.9");
					if (iVar12 < 1) {
						bVar5 = false;
					}
					else {
						iVar12 = Wardraft_Loading_NetMessages.CompareVersions("0.1","0.1");
						bVar5 = iVar12 == 0;
					}
				}
				else {
		joined_r0x02abc06c:
					bVar5 = false;
				}
				if (__this_09 == null) break;
			}
			else {
				bVar5 = false;
			}
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,"1.10 messages: servers full / no internet / update / connection lost, version compare",pMVar49);
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_NetNotice.Show("TEST NOTICE",1.0);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 2;
			goto code_r0x02abc194;
		case 2:
			this.__1__state = -1;
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo,method);
			}
			pSVar46 = Wardraft_Loading_NetNotice.get_Current();
			bVar5 = System_String.op_Equality(pSVar46,"TEST NOTICE");
			if (__this_09 == null) break;
			in_x2 = "1.9 / 1.10 the notice shows in front of the player";
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,"1.9 / 1.10 the notice shows in front of the player",in_x3);
			fVar87 = UnityEngine_Time.get_realtimeSinceStartup();
			this._wl_5__2 = fVar87 + 30.0;
			goto code_r0x02ab7874;
		case 3:
			this.__1__state = -1;
		code_r0x02ab7874:
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Loading_PlayerReady.get_Frozen();
			if ((bVar5) && (fVar87 = UnityEngine_Time.get_realtimeSinceStartup(), fVar87 < this._wl_5__2)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 3;
				goto code_r0x02abc194;
			}
			pIVar45 =  func_0x02600c80(Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_0_TypeInfo);
			System_Object.ctor(pIVar45);
			__this_00 =  func_0x02600c80(Wardraft_Dev_Overnight1123SelfTest_FakeTransport_TypeInfo);
			Wardraft_Dev_Overnight1123SelfTest_FakeTransport.ctor(__this_00,2,in_x2);
			__this_01 =  func_0x02600c80(Wardraft_Dev_Overnight1123SelfTest_FakeTransport_TypeInfo);
			Wardraft_Dev_Overnight1123SelfTest_FakeTransport.ctor(__this_01,3,in_x2);
			pWVar54 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
			Wardraft_Combat_CombatNetwork.ctor(pWVar54,__this_00,"SiphonShooter");
			__this_02 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
			Wardraft_Combat_CombatNetwork.ctor(__this_02,__this_01,"SiphonVictim");
			pMVar49 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
			if ((__this_00 != null) && (pSVar16 = __this_00.peers, pSVar16 != null)) {
				pWVar50 = pSVar16._items;
				pSVar16._version = pSVar16._version + 1;
				if (pWVar50 != null) {
					uVar11 = pSVar16._size;
					if (uVar11 < (uint)pWVar50.Length) {
						pSVar16._size = uVar11 + 1;
						pWVar50[(int)uVar11] = __this_02;
						func_0x026009b8(pWVar50.m_Items + (int)uVar11,__this_02);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar16,__this_02, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar49 + 0x20) + 0xc0) + 0x70));
					}
					pMVar49 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
					if ((__this_01 != null) && (pSVar16 = __this_01.peers, pSVar16 != null)) {
						pWVar50 = pSVar16._items;
						pSVar16._version = pSVar16._version + 1;
						if (pWVar50 != null) {
							uVar11 = pSVar16._size;
							if (uVar11 < (uint)pWVar50.Length) {
								pSVar16._size = uVar11 + 1;
								pWVar50[(int)uVar11] = pWVar54;
								func_0x026009b8(pWVar50.m_Items + (int)uVar11,pWVar54);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar16, pWVar54, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar49 + 0x20) + 0xc0) + 0x70));
							}
							if (pIVar45 != null) {
								pIVar45[1].klass = 0xffffffff00000000;
								__this_03 =  func_0x02600c80(System_Action<int,_int>_TypeInfo);
								System_Action<int,_int>.ctor(__this_03,pIVar45, (longlong) Method_Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_0_<Test>b__0__,null);
								if (pWVar54 != null) {
									Wardraft_Combat_CombatNetwork.add_SiphonTriggered(pWVar54,__this_03);
									pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
									UVar104 = pUVar53.zeroVector;
									cVar83 = '\x01';
									if (cRam0000000005e09137 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09137 = '\x01';
										pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
										cVar83 = cRam0000000005e09062;
									}
									UVar102 = pUVar53.upVector;
									if (cVar83 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09062 = '\x01';
										pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									if (__this_02 != null) {
										Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_02,200,2,0,1,UVar104,UVar102,pUVar53.zeroVector,0,false, 0x0,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
										iVar12 = *(int *)&pIVar45[1].klass;
										if (iVar12 == 1) {
											if (*(int *)((long)&pIVar45[1].klass + 4) == 0) {
												iVar14 = pWVar54._LocalHealth_k__BackingField;
												pWVar36 = Wardraft_Combat_CombatSettings.Get();
												if (pWVar36 == null) break;
												iVar12 = *(int *)&pIVar45[1].klass;
												bVar5 = iVar14 == pWVar36.maxHealth;
											}
											else {
												bVar5 = false;
												iVar12 = 1;
											}
										}
										else {
											bVar5 = false;
										}
										SStack_150._0_4_ = iVar12;
										pIVar26 = func_0x02600b74(int_TypeInfo,&SStack_150);
										WStack_1b0.grip = *(float *)((long)&pIVar45[1].klass + 4);
										pIVar27 = func_0x02600b74(int_TypeInfo,&WStack_1b0);
										pMVar49 = 0x0;
										pSVar46 = System_String.Format("1.2 a kill at FULL health still triggers the siphon (fired {0}, gained {1})",pIVar26,pIVar27);
										if (__this_09 != null) {
											Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,pMVar49);
											Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar54,0x28);
											Wardraft_Combat_CombatNetwork.LocalRespawn(__this_02,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
											pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
											UVar104 = pUVar53.zeroVector;
											cVar83 = '\x01';
											if (cRam0000000005e09137 == '\0') {
												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
												cRam0000000005e09137 = '\x01';
												pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
												cVar83 = cRam0000000005e09062;
											}
											UVar102 = pUVar53.upVector;
											if (cVar83 == '\0') {
												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
												cRam0000000005e09062 = '\x01';
												pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
											}
											Wardraft_Combat_CombatNetwork.ApplyLocalDamage(__this_02,200,2,1,0,UVar104,UVar102,pUVar53.zeroVector,0,false, 0x0,false,0,(Wardraft_Combat_Gore_GoreHit_o)0x0);
											iVar12 = *(int *)&pIVar45[1].klass;
											iVar14 = *(int *)((long)&pIVar45[1].klass + 4);
											SStack_150._0_4_ = iVar14;
											pIVar45 = func_0x02600b74(int_TypeInfo,&SStack_150);
											pWVar36 = Wardraft_Combat_CombatSettings.Get();
											if (pWVar36 != null) {
												WStack_1b0.grip = (float)pWVar36.siphonAmount;
												pIVar26 = func_0x02600b74(int_TypeInfo,&WStack_1b0);
												pMVar49 = 0x0;
												pSVar46 = System_String.Format("1.2 a kill when hurt: +{0} HP (siphon {1})",pIVar45,pIVar26);
												Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,iVar12 == 2 && iVar14 == 0x19,pSVar46,pMVar49);
												if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												__this_05 = Wardraft_Combat_KillNotice.Get();
												if (__this_05 != null) {
													Wardraft_Combat_KillNotice.Show(__this_05,"TEST KILL");
													Wardraft_Combat_KillNotice.ShowSiphon(__this_05,0x19);
													pSVar46 = Wardraft_Combat_KillNotice.get_SiphonText(__this_05);
													bVar5 = System_String.op_Equality(pSVar46,"+25 HP");
													pSVar46 = Wardraft_Combat_KillNotice.get_SiphonText(__this_05);
													pMVar49 = 0x0;
													pSVar46 = System_String.Concat("1.2 the kill card shows the siphon: '",pSVar46,"'");
													Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,pMVar49);
													Wardraft_Combat_KillNotice.Show(__this_05,"TEST KILL 2");
													Wardraft_Combat_KillNotice.ShowSiphon(__this_05,0);
													pSVar46 = Wardraft_Combat_KillNotice.get_SiphonText(__this_05);
													bVar5 = System_String.op_Equality(pSVar46,"HP FULL");
													pSVar46 = Wardraft_Combat_KillNotice.get_SiphonText(__this_05);
													pMVar49 = 0x0;
													pSVar46 = System_String.Concat("1.2 at full health the card says '",pSVar46,"'");
													Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,pMVar49);
													Wardraft_Combat_KillNotice.HideNow(__this_05);
													pWVar37 =  func_0x02600c80(Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_1_TypeInfo);
													System_Object.ctor(pWVar37);
													ppWVar71 = &this.__8__1;
													*ppWVar71 = pWVar37;
													func_0x026009b8(ppWVar71,pWVar37);
													pWVar37 = *ppWVar71;
													pUVar42 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__, pSVar46);
													if (pWVar37 != null) {
														ppUVar80 = &pWVar37.head;
														*ppUVar80 = pUVar42;
														func_0x026009b8(ppUVar80,pUVar42);
														pWVar37 = *ppWVar71;
														if (pWVar37 != null) {
															pWVar37.whiz = 0;
															pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
															fVar87 = (pUVar53.zeroVector).y;
															fVar99 = (pUVar53.zeroVector).z;
															(pWVar37.lastDir).x = (pUVar53.zeroVector).x;
															(pWVar37.lastDir).y = fVar87;
															(pWVar37.lastDir).z = fVar99;
															pWVar37 = this.__8__1;
															pSVar20 =  func_0x02600c80(System_Action<Vector3,_Vector3,_float>_TypeInfo);
															System_Action<Vector3,_Vector3,_float>.ctor(pSVar20,pWVar37, (longlong) Method_Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_1_<Test>b__1__,null);
															ppSVar81 = &this._rec_5__3;
															*ppSVar81 = pSVar20;
															func_0x026009b8(ppSVar81,pSVar20);
															if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pSVar19 = System_Delegate.Combine( Wardraft_Weapons_Bullet. PassedLocalHeadPath,*ppSVar81);
															pSVar82 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
															if (pSVar19 == null) {
																lVar29 = 0;
																ppSVar81 = &Wardraft_Weapons_Bullet. PassedLocalHeadPath;
																*ppSVar81 = 0x0;
															}
															else {
																pSVar20 =  func_0x02600b70(pSVar19, System_Action<Vector3,_Vector3,_float>_TypeInfo);
																if (pSVar20 == null) {
																	ThrowInvalidCastException(pSVar19,pSVar82);
																}
																ppSVar81 = &Wardraft_Weapons_Bullet. PassedLocalHeadPath;
																*ppSVar81 = pSVar20;
																pSVar82 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
																lVar29 = func_0x02600b70(pSVar19, System_Action<Vector3,_Vector3,_float>_TypeInfo);
																if (lVar29 == 0) {
		code_r0x02abc228:
																	ThrowInvalidCastException(pSVar19,pSVar82);
																}
															}
															func_0x026009b8(ppSVar81,lVar29);
															__this_06 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
															UnityEngine_GameObject.ctor(__this_06,"[TestBullet1123]");
															ppUVar76 = &this._go_5__4;
															*ppUVar76 = __this_06;
															func_0x026009b8(ppUVar76,__this_06);
															if (*ppUVar76 != null) {
																UnityEngine_GameObject.SetActive(*ppUVar76,false);
																if (*ppUVar76 != null) {
																	pWVar37 = *ppWVar71;
																	pWVar38 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar76, 

																										Method_UnityEngine_GameObject_AddComponent<Bullet>__);
																	if (pWVar37 !=  0x0) {
																		ppWVar77 = &pWVar37.b;
																		*ppWVar77 = pWVar38;
																		func_0x026009b8(ppWVar77,pWVar38);
																		pIVar4 = Wardraft_Weapons_Bullet_var;
																		pWVar37 = *ppWVar71;
																		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		pSVar43 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar4);
																		if ((pSVar43 != null) && (pSVar39 =  (*(pSVar43.klass.vtable)._87_unknown.methodPtr) (pSVar43,"whizzed",0x24, (pSVar43.klass.vtable)._87_unknown. method), pWVar37 !=  0x0)) {
																			ppSVar78 = &pWVar37.fWhizzed;
																			*ppSVar78 = pSVar39;
																			func_0x026009b8(ppSVar78,pSVar39);
																			pWVar37 = *ppWVar71;
																			pSVar43 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) Wardraft_Weapons_Bullet_var);
																			if ((pSVar43 != null) && (pSVar39 =  (*(pSVar43.klass.vtable)._87_unknown.methodPtr) (pSVar43,"steps",0x24, (pSVar43.klass.vtable)._87_unknown. method), pWVar37 != null)) {
																				ppSVar78 = &pWVar37.fSteps;
																				*ppSVar78 = pSVar39;
																				func_0x026009b8(ppSVar78,pSVar39);
																				pWVar37 = *ppWVar71;
																				pSVar43 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) Wardraft_Weapons_Bullet_var);
																				if (pSVar43 != null) {
																					pMVar49 = 0x24;
																					method_00 = 0x0;
																					pSVar40 = System_Type.GetMethod(pSVar43,"CheckWhiz",0x24);
																					if (pWVar37 != null) {
																						ppSVar79 = &pWVar37.check;
																						*ppSVar79 = pSVar40;
																						func_0x026009b8(ppSVar79,pSVar40);
																						if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						pWVar37 = *ppWVar71;
																						if ((pWVar37 != null) && (pWVar37.head != null)) {
																							iVar12 = Wardraft_Effects_NearMissStreaks_TypeInfo. static_fields._Started_k__BackingField;
																							UVar104 = UnityEngine_Transform.get_right(pWVar37.head);
																							iVar14 = Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_1.<Test>g__Shoot_2(pWVar37,UVar104,false,pMVar49);
																							pWVar37 = *ppWVar71;
																							if ((pWVar37 != null) && (pWVar37.head != null)) {
																								UVar104 = UnityEngine_Transform.get_right(pWVar37.head);
																								off.x = UVar104.x * 2.9;
																								off.y = UVar104.y * 2.9;
																								off.z = UVar104.z * 2.9;
																								fVar87 = (float) Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_1.<Test>g__Shoot_2(pWVar37,off,false,pMVar49);
																								pWVar37 = *ppWVar71;
																								if ((pWVar37 != null) && (pWVar37.head != null))
																								{
																									UVar104 = UnityEngine_Transform.get_right(pWVar37.head);
																									off_00.x = UVar104.x * 3.4;
																									off_00.y = UVar104.y * 3.4;
																									off_00.z = UVar104.z * 3.4;
																									iVar13 = Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_1.<Test>g__Shoot_2(pWVar37,off_00,false,pMVar49);
																									pWVar37 = *ppWVar71;
																									if ((pWVar37 != null) && (pWVar37.head != null)) {
																										UVar104 = UnityEngine_Transform.get_right(pWVar37.head);
																										fVar99 = (float) Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_1.<Test>g__Shoot_2(pWVar37,UVar104,true,pMVar49);
																										bVar5 = false;
																										if ((iVar14 == 1) && (fVar87 == 1.4013e-45)) {
																											bVar5 = fVar99 == 0.0 && iVar13 == 0;
																										}
																										pSVar28 =  func_0x02600adc(object___TypeInfo,4);
																										SStack_150._0_4_ = iVar14;
																										pIVar45 =  func_0x02600b74(int_TypeInfo,&SStack_150);
																										if (pSVar28 != null) {
																											if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28 .obj).klass)._1).element_class), lVar29 == 0)) {
		code_r0x02abc1ec:
																											uVar48 = func_0x02600cac();
																											FUN_02600b5c(uVar48,0);
																										}
																										if ((int)pSVar28.Length != 0) {
																											pSVar28[0] = pIVar45;
																											func_0x026009b8(pSVar28.m_Items,pIVar45);
																											WStack_1b0.grip = fVar87;
																											pIVar45 =  func_0x02600b74(int_TypeInfo, &WStack_1b0);
																											if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28 .obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
																										if (1 < (uint)pSVar28.Length) {
																											pSVar28[1] = pIVar45;
																											func_0x026009b8(pSVar28.m_Items + 1,pIVar45);
																											SStack_1f8._0_4_ = iVar13;
																											pIVar45 =  func_0x02600b74(int_TypeInfo, &SStack_1f8);
																											if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28 .obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
																										if (2 < (uint)pSVar28.Length) {
																											pSVar28[2] = pIVar45;
																											func_0x026009b8(pSVar28.m_Items + 2,pIVar45);
																											WStack_b8.grip = fVar99;
																											pIVar45 =  func_0x02600b74(int_TypeInfo, &WStack_b8);
																											if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28 .obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
																										if (3 < (uint)pSVar28.Length) {
																											pSVar28[3] = pIVar45;
																											func_0x026009b8(pSVar28.m_Items + 3,pIVar45);
																											pSVar46 = System_String.Format("1.11 whiz + streak: enemy bullet 1.0 m = {0}, 2.9 m = {1}, 3.4 m = {2}, own bullet = {3}", pSVar28);
																											Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,method_00);
																											if ((Wardraft_Effects_NearMissStreaks_TypeInfo. _2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											if (cRam0000000005e09e37 == '\0') {
																												func_0x02600a0c(& Wardraft_Effects_NearMissStreaks_TypeInfo);
																										cRam0000000005e09e37 = '\x01';
																										}
																										if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										if (Wardraft_Effects_NearMissStreaks_TypeInfo. static_fields._Started_k__BackingField == iVar12 + 2) {
																											if ((Wardraft_Effects_NearMissStreaks_TypeInfo. _2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											if (cRam0000000005e0a9cd == '\0') {
																												func_0x02600a0c(& Wardraft_Effects_NearMissStreaks_TypeInfo);
																										cRam0000000005e0a9cd = '\x01';
																										}
																										if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										if ((*ppWVar71 == null) || (pUVar42 = (*ppWVar71).head, pUVar42 == null)) break;
																										pWVar58 = Wardraft_Effects_NearMissStreaks_TypeInfo. static_fields;
																										fVar100 = (pWVar58._LastDir_k__BackingField).x;
																										fVar101 = (pWVar58._LastDir_k__BackingField).y;
																										fVar98 = (pWVar58._LastDir_k__BackingField).z;
																										UVar104 = UnityEngine_Transform.get_forward(pUVar42);
																										fVar97 = UVar104.z;
																										fVar99 = UVar104.y;
																										fVar87 = UVar104.x;
																										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										fVar88 = SQRT((fVar98 * fVar98 + fVar100 * fVar100 + fVar101 * fVar101) * (fVar97 * fVar97 + fVar87 * fVar87 + fVar99 * fVar99));
																										if (fVar88 < 1e-15) {
																											bVar5 = true;
																										}
																										else {
																											fVar88 = (fVar98 * fVar97 + fVar100 * fVar87 + fVar101 * fVar99) / fVar88;
																											fVar87 = fVar88;
																											if (1.0 < fVar88) {
																												fVar87 = 1.0;
																											}
																											if (fVar88 < -1.0) {
																												fVar87 = -1.0;
																											}
																											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											dVar89 = (double)FUN_05699c10((double)fVar87);
																											bVar5 = (float)dVar89 * 57.29578 < 1.0;
																										}
																										}
																										else {
																											bVar5 = false;
																										}
																										if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										if (cRam0000000005e09e37 == '\0') {
																											func_0x02600a0c(& Wardraft_Effects_NearMissStreaks_TypeInfo);
																										cRam0000000005e09e37 = '\x01';
																										}
																										if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										SStack_150._0_4_ = Wardraft_Effects_NearMissStreaks_TypeInfo. static_fields._Started_k__BackingField - iVar12;
																										pIVar45 =  func_0x02600b74(int_TypeInfo,&SStack_150);
																										if (cRam0000000005e0a9cd == '\0') {
																											func_0x02600a0c(& Wardraft_Effects_NearMissStreaks_TypeInfo);
																										cRam0000000005e0a9cd = '\x01';
																										}
																										if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										if ((*ppWVar71 != null) && (pUVar42 = (*ppWVar71).head, pUVar42 != null)) {
																											pWVar58 = Wardraft_Effects_NearMissStreaks_TypeInfo. static_fields;
																										fVar100 = (pWVar58._LastDir_k__BackingField).x;
																										fVar101 = (pWVar58._LastDir_k__BackingField).y;
																										fVar98 = (pWVar58._LastDir_k__BackingField).z;
																										UVar104 = UnityEngine_Transform.get_forward(pUVar42);
																										fVar97 = UVar104.z;
																										fVar99 = UVar104.y;
																										fVar87 = UVar104.x;
																										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										fVar88 = SQRT((fVar98 * fVar98 + fVar100 * fVar100 + fVar101 * fVar101) * (fVar97 * fVar97 + fVar87 * fVar87 + fVar99 * fVar99));
																										fVar93 = 0.0;
																										if (1e-15 <= fVar88) {
																											fVar88 = (fVar98 * fVar97 + fVar100 * fVar87 + fVar101 * fVar99) / fVar88;
																											if (fVar88 < -1.0) {
																												fVar88 = -1.0;
																											}
																											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											dVar89 = (double)FUN_05699c10((double)fVar88);
																											fVar93 = (float)dVar89 * 57.29578;
																										}
																										WStack_1b0.grip = fVar93;
																										pIVar26 =  func_0x02600b74(float_TypeInfo, &WStack_1b0);
																										pMVar49 = 0x0;
																										pSVar46 = System_String.Format("1.11 a streak along the path ({0} started, dir off {1:F1} deg)",pIVar45,pIVar26);
																										Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,pMVar49);
																										this.__2__current = 0x0;
																										func_0x026009b8(&this.__2__current,0);
																										iVar12 = 4;
																										goto code_r0x02abc194;
																										}
																										break;
																										}
																										}
																										}
																										}
		code_r0x02abc1e8:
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
											}
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_NearMissStreaks_TypeInfo,method);
			}
			iVar12 = Wardraft_Effects_NearMissStreaks.get_VisibleNow();
			if (__this_09 != null) {
				Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,0 < iVar12,"1.11 the streak is visible right after",in_x3);
				pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar45,0.15);
				this.__2__current = pIVar45;
				func_0x026009b8(&this.__2__current,pIVar45);
				iVar12 = 5;
				goto code_r0x02abc194;
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_NearMissStreaks_TypeInfo,method);
			}
			iVar12 = Wardraft_Effects_NearMissStreaks.get_VisibleNow();
			if (__this_09 != null) {
				Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,iVar12 == 0,"1.11 ...and gone after ~0.1 s",in_x3);
				iVar12 = 3;
				do {
					if ((this.__8__1 == null) || (pUVar42 = this.__8__1.head, pUVar42 == null)) goto code_r0x02abc118;
					UVar104 = UnityEngine_Transform.get_position(pUVar42);
					if ((this.__8__1 == null) || (pUVar42 = this.__8__1.head, pUVar42 == null)) goto code_r0x02abc118;
					UVar102 = UnityEngine_Transform.get_forward(pUVar42);
					if ((this.__8__1 == null) || (pUVar42 = this.__8__1.head, pUVar42 == null)) goto code_r0x02abc118;
					UVar103 = UnityEngine_Transform.get_right(pUVar42);
					if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					closest.x = UVar104.x + UVar102.x;
					closest.y = UVar104.y + UVar102.y;
					closest.z = UVar104.z + UVar102.z;
					Wardraft_Effects_NearMissStreaks.TestPass(closest,UVar103,1.0);
					iVar12 = iVar12 + -1;
				} while (iVar12 != 0);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 6;
				goto code_r0x02abc194;
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_GC_TypeInfo,method);
			}
			lVar17 = System_GC.GetAllocatedBytesForCurrentThread();
			ppWVar71 = &this.__8__1;
			iVar12 = 0x28;
			do {
				if ((*ppWVar71 == null) || (pUVar42 = (*ppWVar71).head, pUVar42 == null)) goto code_r0x02abc118;
				UVar104 = UnityEngine_Transform.get_position(pUVar42);
				if ((*ppWVar71 == null) || (pUVar42 = (*ppWVar71).head, pUVar42 == null)) goto code_r0x02abc118;
				UVar102 = UnityEngine_Transform.get_forward(pUVar42);
				if ((*ppWVar71 == null) || (pUVar42 = (*ppWVar71).head, pUVar42 == null)) goto code_r0x02abc118;
				UVar103 = UnityEngine_Transform.get_right(pUVar42);
				if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				closest_00.x = UVar104.x + UVar102.x;
				closest_00.y = UVar104.y + UVar102.y;
				closest_00.z = UVar104.z + UVar102.z;
				Wardraft_Effects_NearMissStreaks.TestPass(closest_00,UVar103,1.0);
				iVar12 = iVar12 + -1;
			} while (iVar12 != 0);
			if ((System_GC_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar18 = System_GC.GetAllocatedBytesForCurrentThread();
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_NearMissStreaks_TypeInfo);
			}
			iVar12 = Wardraft_Effects_NearMissStreaks.get_VisibleNow();
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WStack_1b0.grip = (float)Wardraft_Effects_NearMissStreaks.get_VisibleNow();
			pIVar45 = func_0x02600b74(int_TypeInfo,&WStack_1b0);
			SStack_1f8._0_4_ = 4;
			pIVar26 = func_0x02600b74(int_TypeInfo,&SStack_1f8);
			SStack_150._0_8_ = lVar18 - lVar17;
			pIVar27 = func_0x02600b74(long_TypeInfo,&SStack_150);
			pSVar46 = System_String.Format("1.11 pooled ({0} <= {1}) and 0 GC bytes for 40 passes ({2})",pIVar45,pIVar26,pIVar27);
			if (__this_09 == null) break;
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,(double)(lVar18 - lVar17) == 0.0 && iVar12 < 5,pSVar46, pIVar27);
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = System_Delegate.Remove( Wardraft_Weapons_Bullet.PassedLocalHeadPath, this._rec_5__3);
			pSVar82 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
			if (pSVar19 == null) {
				lVar29 = 0;
				ppSVar81 = &Wardraft_Weapons_Bullet.PassedLocalHeadPath;
				*ppSVar81 = 0x0;
			}
			else {
				pSVar20 =  func_0x02600b70(pSVar19,System_Action<Vector3,_Vector3,_float>_TypeInfo);
				if (pSVar20 == null) goto code_r0x02abc228;
				ppSVar81 = &Wardraft_Weapons_Bullet.PassedLocalHeadPath;
				*ppSVar81 = pSVar20;
				pSVar82 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
				lVar29 = func_0x02600b70(pSVar19,System_Action<Vector3,_Vector3,_float>_TypeInfo);
				if (lVar29 == 0) {
					ThrowInvalidCastException(pSVar19,pSVar82);
				}
			}
			func_0x026009b8(ppSVar81,lVar29);
			pUVar41 = this._go_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar41);
			this.__8__1 = 0x0;
			func_0x026009b8(ppWVar71,0);
			this._rec_5__3 = 0x0;
			func_0x026009b8(&this._rec_5__3,0);
			this._go_5__4 = 0x0;
			func_0x026009b8(&this._go_5__4,0);
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&pWStack_c0,&this._right_5__5);
			ppWVar70 = &this._net_5__6;
			*ppWVar70 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar70);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar75 = &this._core_5__7;
			*ppWVar75 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar75);
			bVar5 = UnityEngine_Object.op_Inequality(this._right_5__5,null);
			if (((!bVar5) || (*ppWVar70 == null)) || (*ppWVar75 == null)) {
				Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,false,"1.8 needs the local player's hands",pIVar27);
				goto code_r0x02ab9ca0;
			}
			pWVar62 =  func_0x02600c80(Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_2_TypeInfo);
			System_Object.ctor(pWVar62);
			this.__8__2 = pWVar62;
			func_0x026009b8(&this.__8__2,pWVar62);
			fVar87 = UnityEngine_Time.get_time();
			this._wl_5__2 = fVar87 + 15.0;
			goto code_r0x02ab79c4;
		case 7:
			this.__1__state = -1;
		code_r0x02ab79c4:
			if (this._core_5__7 != null) {
				if ((this._core_5__7._LocalDead_k__BackingField != false) && (fVar87 = UnityEngine_Time.get_time(), fVar87 < this._wl_5__2)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 7;
					goto code_r0x02abc194;
				}
				pWVar55 = this._right_5__5;
				if (pWVar55 != null) {
					if (pWVar55._Held_k__BackingField != null) {
						Wardraft_Interaction_HandGrabber.DropHeld(pWVar55);
						pWVar55 = this._right_5__5;
						if (pWVar55 == null) break;
					}
					pWVar64 = this._net_5__6;
					pUVar42 = UnityEngine_Component.get_transform(pWVar55);
					if (pUVar42 != null) {
						UVar104 = UnityEngine_Transform.get_position(pUVar42);
						if ((this._right_5__5 != null) && (pUVar42 = UnityEngine_Component.get_transform(this._right_5__5), pUVar42 != null)) {
							UVar105 = UnityEngine_Transform.get_rotation(pUVar42);
							WStack_f0.reserve = 0;
							WStack_f0._44_4_ = 0;
							WStack_f0.grabWith = 0x0;
							WStack_f0.insertMag = 0x0;
							WStack_f0.holdStill = false;
							WStack_f0._1_3_ = 0;
							WStack_f0.tag = 0;
							WStack_f0.exactPose = true;
							WStack_f0._25_7_ = 0;
							WStack_f0.chambered = false;
							WStack_f0._17_3_ = 0;
							WStack_f0.rounds = -1;
							SStack_150.value.trigger = 0.0;
							SStack_150.value.primary = false;
							SStack_150.value.secondary = false;
							SStack_150.value._10_2_ = 0;
							SStack_150._0_8_ = 0.0;
							uStack_138 = 1;
							SStack_150.value.stick.x = 0.0;
							SStack_150.value.stick.y = -NAN;
							uStack_128 = 0;
							uStack_130 = 0;
							if (pWVar64 != null) {
								WStack_180.insertMag = 0x0;
								WStack_180.holdStill = false;
								WStack_180._1_3_ = 0;
								WStack_180.tag = 0;
								WStack_180.exactPose = true;
								WStack_180._25_7_ = 0;
								WStack_180.chambered = false;
								WStack_180._17_3_ = 0;
								WStack_180.rounds = -1;
								WStack_180.reserve = 0;
								WStack_180._44_4_ = 0;
								WStack_180.grabWith = 0x0;
								pWVar23 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar64,"GlockMag",UVar104,UVar105,&WStack_180);
								if (this._right_5__5 != null) {
									pWVar64 = this._net_5__6;
									pUVar42 = UnityEngine_Component.get_transform(this._right_5__5);
									if (pUVar42 != null) {
										UVar104 = UnityEngine_Transform.get_position(pUVar42);
										if ((this._right_5__5 != null) && (pUVar42 = UnityEngine_Component.get_transform(this._right_5__5), pUVar42 != null)) {
											UVar105 = UnityEngine_Transform.get_rotation(pUVar42);
											WStack_f0.holdStill = false;
											WStack_f0._1_3_ = 0;
											WStack_f0.tag = 0;
											WStack_f0.chambered = false;
											WStack_f0._17_3_ = 0;
											WStack_f0.rounds = 0;
											WStack_f0.reserve = 0;
											WStack_f0._44_4_ = 0;
											WStack_f0.grabWith = 0x0;
											WStack_f0.exactPose = true;
											WStack_f0._25_7_ = 0;
											WStack_f0.insertMag = pWVar23;
											func_0x026009b8((ulong)&WStack_f0 | 8,pWVar23);
											uVar48 = WStack_f0._16_8_;
											WStack_f0.chambered = true;
											WStack_1b0._8_4_ = SUB84(WStack_f0.insertMag,0);
											WStack_1b0.stick.x = (float)((ulong)WStack_f0.insertMag >> 0x20);
											WStack_1b0.grip = WStack_f0._0_4_;
											WStack_1b0.trigger = WStack_f0.tag;
											bStack_198 = WStack_f0.exactPose;
											uStack_197 = WStack_f0._25_7_;
											WStack_1b0.stick.y = WStack_f0._16_4_;
											iStack_19c = SUB84(uVar48,4);
											iStack_188 = WStack_f0.reserve;
											uStack_184 = WStack_f0._44_4_;
											pWStack_190 = WStack_f0.grabWith;
											if (pWVar64 != null) {
												WStack_1e0.insertMag = WStack_f0.insertMag;
												WStack_1e0.holdStill = WStack_f0.holdStill;
												WStack_1e0._1_3_ = WStack_f0._1_3_;
												WStack_1e0.tag = WStack_f0.tag;
												WStack_1e0.rounds = iStack_19c;
												WStack_1e0._16_4_ = WStack_1b0.stick.y;
												WStack_1e0.exactPose = WStack_f0.exactPose;
												WStack_1e0._25_7_ = WStack_f0._25_7_;
												WStack_1e0.reserve = WStack_f0.reserve;
												WStack_1e0._44_4_ = WStack_f0._44_4_;
												WStack_1e0.grabWith = WStack_f0.grabWith;
												pWVar23 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar64,"Glock",UVar104,UVar105,&WStack_1e0);
												ppWVar65 = &this._g_5__8;
												*ppWVar65 = pWVar23;
												func_0x026009b8(ppWVar65,pWVar23);
												if ((*ppWVar65 != null) && (this._right_5__5 != null)) {
													Wardraft_Interaction_HandGrabber.ForceGrab(this._right_5__5,  (*ppWVar65)._Grabbable_k__BackingField);
													pWVar55 = this._right_5__5;
													SStack_1f8.hasValue = false;
													SStack_1f8._1_3_ = 0;
													SStack_1f8.value.grip = 0.0;
													SStack_1f8.value.trigger = 0.0;
													SStack_1f8.value.primary = false;
													SStack_1f8.value.secondary = false;
													SStack_1f8.value._10_2_ = 0;
													SStack_1f8.value.stick.x = 0.0;
													SStack_1f8.value.stick.y = 0.0;
													WStack_b8.grip = 1.0;
													WStack_b8.stick.x = 0.0;
													WStack_b8.stick.y = 0.0;
													WStack_b8.trigger = 0.0;
													WStack_b8.primary = false;
													WStack_b8.secondary = false;
													WStack_b8._10_2_ = 0;
													System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1f8,&WStack_b8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
													if (pWVar55 != null) {
														(pWVar55._Simulated_k__BackingField).value.stick = SStack_1f8.value.stick;
														(pWVar55._Simulated_k__BackingField).value.trigger = SStack_1f8.value.trigger;
														(pWVar55._Simulated_k__BackingField).value.primary = SStack_1f8.value.primary;
														(pWVar55._Simulated_k__BackingField).value.secondary = SStack_1f8.value.secondary;
														*(undefined2 *)&(pWVar55._Simulated_k__BackingField).value.field_0xa = SStack_1f8.value._10_2_;
														(pWVar55._Simulated_k__BackingField).hasValue = SStack_1f8.hasValue;
														*(undefined3 *)&(pWVar55._Simulated_k__BackingField).field_0x1 = SStack_1f8._1_3_;
														(pWVar55._Simulated_k__BackingField).value.grip = SStack_1f8.value.grip;
														pIVar45 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
														UnityEngine_WaitForSeconds.ctor(pIVar45,0.2);
														this.__2__current = pIVar45;
														func_0x026009b8(&this.__2__current,pIVar45);
														iVar12 = 8;
														goto code_r0x02abc194;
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
			break;
		case 8:
			this.__1__state = -1;
			if (((this._g_5__8 != null) && (pWVar51 = this._g_5__8._Gun_k__BackingField, pWVar51 != null)) && (this.__8__2 != null)) {
				this.__8__2.gun = pWVar51.gun;
				func_0x026009b8();
				pWVar62 = this.__8__2;
				if (pWVar62 != null) {
					pWVar62.shots = 0;
					pSVar66 = func_0x02600c80(System_Action<Gun>_TypeInfo);
					System_Action<object>.ctor(pSVar66,pWVar62, (longlong) Method_Wardraft_Dev_Overnight1123SelfTest_<>c__DisplayClass17_2_<Test>b__3__, 0x0);
					ppSVar63 = &this._on_5__9;
					*ppSVar63 = pSVar66;
					func_0x026009b8(ppSVar63,pSVar66);
					pSVar66 = *ppSVar63;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Gun.add_LocalShotFired(pSVar66);
					if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_FocusGuard.TestSetFocus(false,false);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 9;
					goto code_r0x02abc194;
				}
			}
			break;
		case 9:
			pWVar55 = this._right_5__5;
			this.__1__state = -1;
			SStack_150._0_8_ = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			WStack_1b0.primary = false;
			WStack_1b0.secondary = false;
			WStack_1b0._10_2_ = 0;
			WStack_1b0.stick.x = 0.0;
			WStack_1b0.grip = 0.0;
			WStack_1b0.trigger = 1.0;
			WStack_1b0.stick.y = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,&WStack_1b0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar55 != null) {
				(pWVar55._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
				(pWVar55._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
				(pWVar55._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
				(pWVar55._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
				*(undefined2 *)&(pWVar55._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
				(pWVar55._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
				*(undefined3 *)&(pWVar55._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
				(pWVar55._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 10;
				goto code_r0x02abc194;
			}
			break;
		case 10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xb;
			goto code_r0x02abc194;
		case 0xb:
			this.__1__state = -1;
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
				method = extraout_x1_04;
			}
			if ((Wardraft_Interaction_HandGrabber.focusFrozen == false) || (Wardraft_Player_LocalAvatar.ForceHidden != false)) {
				bVar5 = false;
			}
			else {
				if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Player_FocusHandHold_TypeInfo,method);
				}
				bVar5 = Wardraft_Player_FocusHandHold.get_Holding();
				if (bVar5) {
					if (this._right_5__5 == null) break;
					if (this._right_5__5._Held_k__BackingField == null) {
						bVar5 = false;
					}
					else {
						if (this.__8__2 == null) break;
						bVar5 = this.__8__2.shots == 0;
					}
				}
				else {
					bVar5 = false;
				}
			}
			pSVar28 = func_0x02600adc(object___TypeInfo,4);
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo);
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_150.hasValue = Wardraft_Interaction_HandGrabber.focusFrozen;
			pIVar45 = func_0x02600b74(bool_TypeInfo,&SStack_150);
			if (pSVar28 != null) {
				if ((pIVar45 == null) || (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 != 0)) {
					if ((int)pSVar28.Length != 0) {
						pSVar28[0] = pIVar45;
						func_0x026009b8(pSVar28.m_Items,pIVar45);
						pSVar46 = "1.8 Meta menu: input frozen {0}, (fixes_1126) hands VISIBLE + frozen {1}, gun still held {2}, shots {3} (grip released + trigger pulled = ignored)";
						if (Wardraft_Player_LocalAvatar.ForceHidden == false) {
							if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = Wardraft_Player_FocusHandHold.get_Holding();
						}
						else {
							bVar6 = false;
						}
						WStack_b8.grip = (float)CONCAT31(WStack_b8.grip._1_3_,bVar6);
						pIVar45 = func_0x02600b74(bool_TypeInfo,&WStack_b8);
						if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
						if (1 < (uint)pSVar28.Length) {
							pSVar28[1] = pIVar45;
							func_0x026009b8(pSVar28.m_Items + 1,pIVar45);
							if (this._right_5__5 != null) {
								fStack_114 = (float)CONCAT31(fStack_114._1_3_, this._right_5__5._Held_k__BackingField != null);
								pIVar45 = func_0x02600b74(bool_TypeInfo,&fStack_114);
								if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
								if ((uint)pSVar28.Length < 3) goto code_r0x02abc1e8;
								pSVar28[2] = pIVar45;
								func_0x026009b8(pSVar28.m_Items + 2,pIVar45);
								if (this.__8__2 != null) {
									SStack_1f8._0_4_ = this.__8__2.shots;
									pIVar45 = func_0x02600b74(int_TypeInfo,&SStack_1f8);
									if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
									if ((uint)pSVar28.Length < 4) goto code_r0x02abc1e8;
									pSVar28[3] = pIVar45;
									func_0x026009b8(pSVar28.m_Items + 3,pIVar45);
									pSVar46 = System_String.Format(pSVar46,pSVar28);
									if (__this_09 != null) {
										Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
										pWVar55 = this._right_5__5;
										SStack_150._0_8_ = 0.0;
										SStack_150.value.trigger = 0.0;
										SStack_150.value.primary = false;
										SStack_150.value.secondary = false;
										SStack_150.value._10_2_ = 0;
										SStack_150.value.stick.x = 0.0;
										SStack_150.value.stick.y = 0.0;
										uVar48 = NEON_fmov(0x3f800000,4);
										WStack_1b0.grip = (float)uVar48;
										WStack_1b0.trigger = (float)((ulong)uVar48 >> 0x20);
										WStack_1b0.primary = false;
										WStack_1b0.secondary = false;
										WStack_1b0._10_2_ = 0;
										WStack_1b0.stick.x = 0.0;
										WStack_1b0.stick.y = 0.0;
										System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,&WStack_1b0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
										if (pWVar55 != null) {
											(pWVar55._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
											(pWVar55._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
											(pWVar55._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
											(pWVar55._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
											*(undefined2 *)&(pWVar55._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
											(pWVar55._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
											*(undefined3 *)&(pWVar55._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
											(pWVar55._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
											if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Player_FocusGuard.TestSetFocus(true,false);
											pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar45,0.3);
											this.__2__current = pIVar45;
											func_0x026009b8(&this.__2__current,pIVar45);
											iVar12 = 0xc;
											goto code_r0x02ab9acc;
										}
									}
								}
							}
							break;
						}
					}
					goto code_r0x02abc1e8;
				}
				goto code_r0x02abc1ec;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
				method = extraout_x1_05;
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
				method = extraout_x1_07;
			}
			if ((Wardraft_Interaction_HandGrabber.focusFrozen == false) && (Wardraft_Player_LocalAvatar.ForceHidden == false)) {
				if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Player_FocusHandHold_TypeInfo,method);
				}
				bVar5 = Wardraft_Player_FocusHandHold.get_Holding();
				if (bVar5) {
					bVar5 = false;
				}
				else {
					if (this._right_5__5 == null) break;
					if (this._right_5__5.triggerRearm == false) {
						bVar5 = false;
					}
					else {
						if (this.__8__2 == null) break;
						bVar5 = this.__8__2.shots == 0;
					}
				}
			}
			else {
				bVar5 = false;
			}
			pSVar28 = func_0x02600adc(object___TypeInfo,4);
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo);
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WStack_b8.grip = (float)(CONCAT31(WStack_b8.grip._1_3_, Wardraft_Interaction_HandGrabber.focusFrozen) ^ 1);
			pIVar45 = func_0x02600b74(bool_TypeInfo,&WStack_b8);
			if (pSVar28 != null) {
				if ((pIVar45 == null) || (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 != 0)) {
					if ((int)pSVar28.Length != 0) {
						pSVar28[0] = pIVar45;
						func_0x026009b8(pSVar28.m_Items,pIVar45);
						fStack_114 = (float)(CONCAT31(fStack_114._1_3_, Wardraft_Player_LocalAvatar. ForceHidden) ^ 1);
						pIVar45 = func_0x02600b74(bool_TypeInfo,&fStack_114);
						if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
						if (1 < (uint)pSVar28.Length) {
							pSVar28[1] = pIVar45;
							func_0x026009b8(pSVar28.m_Items + 1,pIVar45);
							if (this.__8__2 != null)
							{
								SStack_1f8._0_4_ = this.__8__2.shots;
								pIVar45 = func_0x02600b74(int_TypeInfo,&SStack_1f8);
								if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
								if ((uint)pSVar28.Length < 3) goto code_r0x02abc1e8;
								pSVar28[2] = pIVar45;
								func_0x026009b8(pSVar28.m_Items + 2,pIVar45);
								if (this._right_5__5 != null) {
									auStack_1fc[0] = this._right_5__5.triggerRearm;
									pIVar45 = func_0x02600b74(bool_TypeInfo,auStack_1fc);
									if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
									if ((uint)pSVar28.Length < 4) goto code_r0x02abc1e8;
									pSVar28[3] = pIVar45;
									func_0x026009b8(pSVar28.m_Items + 3,pIVar45);
									pSVar46 = System_String.Format("1.8 back: restored {0}, hands shown {1}, trigger still held = NO auto-fire (shots {2}, re-arm pending {3})",pSVar28);
									if (__this_09 != null) {
										Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
										pWVar55 = this._right_5__5;
										SStack_150._0_8_ = 0.0;
										SStack_150.value.trigger = 0.0;
										SStack_150.value.primary = false;
										SStack_150.value.secondary = false;
										SStack_150.value._10_2_ = 0;
										SStack_150.value.stick.x = 0.0;
										SStack_150.value.stick.y = 0.0;
										WStack_1b0.stick.x = 0.0;
										WStack_1b0.stick.y = 0.0;
										WStack_1b0.grip = 1.0;
										WStack_1b0.trigger = 0.0;
										WStack_1b0.primary = false;
										WStack_1b0.secondary = false;
										WStack_1b0._10_2_ = 0;
										System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,&WStack_1b0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
										if (pWVar55 != null) {
											(pWVar55._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
											(pWVar55._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
											(pWVar55._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
											(pWVar55._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
											*(undefined2 *)&(pWVar55._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
											(pWVar55._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
											*(undefined3 *)&(pWVar55._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
											(pWVar55._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											iVar12 = 0xd;
											goto code_r0x02abc194;
										}
									}
								}
							}
							break;
						}
					}
					goto code_r0x02abc1e8;
				}
				goto code_r0x02abc1ec;
			}
			break;
		case 0xd:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xe;
			goto code_r0x02abc194;
		case 0xe:
			pWVar55 = this._right_5__5;
			this.__1__state = -1;
			uVar48 = NEON_fmov(0x3f800000,4);
			SStack_150._0_8_ = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			WStack_1b0.grip = (float)uVar48;
			WStack_1b0.trigger = (float)((ulong)uVar48 >> 0x20);
			WStack_1b0.primary = false;
			WStack_1b0.secondary = false;
			WStack_1b0._10_2_ = 0;
			WStack_1b0.stick.x = 0.0;
			WStack_1b0.stick.y = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,&WStack_1b0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar55 != null) {
				(pWVar55._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
				(pWVar55._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
				(pWVar55._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
				(pWVar55._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
				*(undefined2 *)&(pWVar55._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
				(pWVar55._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
				*(undefined3 *)&(pWVar55._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
				(pWVar55._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 0xf;
				goto code_r0x02abc194;
			}
			break;
		case 0xf:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0x10;
		code_r0x02abc194:
			this.__1__state = iVar12;
			return true;
		case 0x10:
			pWVar55 = this._right_5__5;
			this.__1__state = -1;
			SStack_150._0_8_ = 0.0;
			SStack_150.value.trigger = 0.0;
			SStack_150.value.primary = false;
			SStack_150.value.secondary = false;
			SStack_150.value._10_2_ = 0;
			SStack_150.value.stick.x = 0.0;
			SStack_150.value.stick.y = 0.0;
			WStack_1b0.grip = 1.0;
			WStack_1b0.stick.x = 0.0;
			WStack_1b0.stick.y = 0.0;
			WStack_1b0.trigger = 0.0;
			WStack_1b0.primary = false;
			WStack_1b0.secondary = false;
			WStack_1b0._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_150,&WStack_1b0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar55 != null) {
				(pWVar55._Simulated_k__BackingField).value.stick = SStack_150.value.stick;
				(pWVar55._Simulated_k__BackingField).value.trigger = SStack_150.value.trigger;
				(pWVar55._Simulated_k__BackingField).value.primary = SStack_150.value.primary;
				(pWVar55._Simulated_k__BackingField).value.secondary = SStack_150.value.secondary;
				*(undefined2 *)&(pWVar55._Simulated_k__BackingField).value.field_0xa = SStack_150.value._10_2_;
				(pWVar55._Simulated_k__BackingField).hasValue = SStack_150.hasValue;
				*(undefined3 *)&(pWVar55._Simulated_k__BackingField).field_0x1 = SStack_150._1_3_;
				(pWVar55._Simulated_k__BackingField).value.grip = SStack_150.value.grip;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 0x11;
				goto code_r0x02abc194;
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if (this.__8__2 != null) {
				fVar87 = (float)this.__8__2.shots;
				if (fVar87 == 1.4013e-45) {
					if (this._right_5__5 == null) break;
					bVar5 = this._right_5__5.triggerRearm == false;
				}
				else {
					bVar5 = false;
				}
				WStack_1b0.grip = fVar87;
				pIVar45 = func_0x02600b74(int_TypeInfo,&WStack_1b0);
				pSVar46 = System_String.Format("1.8 let go once + pull = fires normally (shots {0})",pIVar45);
				if (__this_09 != null) {
					Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
					pSVar66 = this._on_5__9;
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Gun.remove_LocalShotFired(pSVar66);
					if (this._right_5__5 != null) {
						Wardraft_Interaction_HandGrabber.DropHeld(this._right_5__5);
						pWVar55 = this._right_5__5;
						SStack_150._0_8_ = 0.0;
						SStack_150.value.trigger = 0.0;
						SStack_150.value.primary = false;
						SStack_150.value.secondary = false;
						SStack_150.value._10_2_ = 0;
						SStack_150.value.stick.x = 0.0;
						SStack_150.value.stick.y = 0.0;
						if (pWVar55 != null) {
							(pWVar55._Simulated_k__BackingField).value.stick.x = 0.0;
							(pWVar55._Simulated_k__BackingField).value.stick.y = 0.0;
							(pWVar55._Simulated_k__BackingField).value.trigger = 0.0;
							(pWVar55._Simulated_k__BackingField).value.primary = false;
							(pWVar55._Simulated_k__BackingField).value.secondary = false;
							*(undefined2 *)&(pWVar55._Simulated_k__BackingField).value.field_0xa = 0;
							(pWVar55._Simulated_k__BackingField).hasValue = false;
							*(undefined3 *)&(pWVar55._Simulated_k__BackingField).field_0x1 = 0;
							(pWVar55._Simulated_k__BackingField).value.grip = 0.0;
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar12 = 0x12;
							goto code_r0x02abc194;
						}
					}
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if (this._net_5__6 == null) break;
			Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__6,this._g_5__8);
			this.__8__2 = 0x0;
			func_0x026009b8(&this.__8__2,0);
			this._g_5__8 = 0x0;
			func_0x026009b8(&this._g_5__8,0);
			this._on_5__9 = 0x0;
			func_0x026009b8(&this._on_5__9,0);
		code_r0x02ab9ca0:
			this._right_5__5 = 0x0;
			func_0x026009b8(&this._right_5__5,0);
			this._net_5__6 = 0x0;
			func_0x026009b8(&this._net_5__6,0);
			this._core_5__7 = 0x0;
			func_0x026009b8(&this._core_5__7,0);
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar87 = Wardraft_Match_DzRejoin.get_WindowSeconds();
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar96 = (double)(fVar87 * 1000.0);
			dVar89 = (double)func_0x05699b50(dVar96,&SStack_150);
			if (0.0 <= fVar87 * 1000.0) {
				if (dVar89 == 0.5) {
					dVar89 = 1.0;
					goto code_r0x02ab9d7c;
				}
				dVar96 = (double)(long)(dVar96 + 0.5);
			}
			else if (dVar89 == -0.5) {
				dVar89 = -1.0;
		code_r0x02ab9d7c:
				dVar96 = (double)SStack_150._0_8_;
				if (((long)(double)SStack_150._0_8_ & 1U) != 0) {
					dVar96 = (double)SStack_150._0_8_ + dVar89;
				}
			}
			else {
				dVar96 = (double)(long)(dVar96 + -0.5);
			}
			pMVar49 = 0x0;
			bVar5 = Wardraft_Match_DzRejoin.MayRejoin(true,60000,-1);
			if (bVar5) {
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar49 = 0x0;
				bVar5 = Wardraft_Match_DzRejoin.MayRejoin(true,60000,0x2711);
				if (!bVar5) goto code_r0x02ab9e28;
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar49 = 0x0;
				bVar5 = Wardraft_Match_DzRejoin.MayRejoin(true,60000,9000);
				if (bVar5) {
					bVar5 = false;
				}
				else {
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar12 = -0x7fffffff;
					if (dVar96 != INFINITY) {
						iVar12 = (int)dVar96 + 1;
					}
					pMVar49 = 0x0;
					bVar5 = Wardraft_Match_DzRejoin.MayRejoin(true,iVar12,-1);
					if (bVar5) {
						bVar5 = false;
					}
					else {
						if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar49 = 0x0;
						bVar5 = Wardraft_Match_DzRejoin.MayRejoin(false,60000,-1);
						bVar5 = (bool)(~bVar5 & 1);
					}
				}
			}
			else {
		code_r0x02ab9e28:
				bVar5 = false;
			}
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar87 = Wardraft_Match_DzRejoin.get_WindowSeconds();
			SStack_150._0_4_ = fVar87;
			pIVar45 = func_0x02600b74(float_TypeInfo,&SStack_150);
			pSVar46 = System_String.Format("1.4 rules: calm before 7:00 = yes; damaged 9 s ago = no; after 7:00 ({0:F0} s) = no; not in the field at the 3-2-1 = no",pIVar45);
			if (__this_09 != null) {
				Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,pMVar49);
				pMVar49 = 0x0;
				iVar12 = Wardraft_Match_DzRejoin.RejoinHealth(0x25,false,100);
				bVar5 = false;
				if (iVar12 == 0x25) {
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar49 = 0x0;
					iVar12 = Wardraft_Match_DzRejoin.RejoinHealth(0,true,100);
					bVar5 = iVar12 == 100;
				}
				if (__this_09 != null) {
					Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,"1.4 health kept (37 -> 37); left dead -> a fresh 100",pMVar49);
					__this_04 =  func_0x02600c80(Wardraft_Match_MatchRoster_TypeInfo);
					Wardraft_Match_MatchRoster.ctor(__this_04);
					if (__this_04 != null) {
						Wardraft_Match_MatchRoster.Join(__this_04,0xb,1,"A");
						pSVar46 = "B";
						pWVar30 = Wardraft_Match_MatchRoster.Join(__this_04,0x16,2,"B");
						if (pWVar30 != null) {
							pWVar30.startedIn = true;
							pWVar30.rejoinable = true;
							pWVar30.rejoinHp = 0x25;
							pWVar30.kills = 4;
							pWVar30.actor = 0;
							Wardraft_Match_MatchRoster.Changed(__this_04);
							pSVar31 = Wardraft_Match_MatchRoster.get_Ranked(__this_04);
							if (pSVar31 != null) {
								pSVar56 = pSVar31.klass;
								uVar1._0_1_ = (pSVar56._2).rank;
								uVar1._1_1_ = (pSVar56._2).minimumAlignment;
								uVar74 = (ulong)uVar1;
								if (uVar74 != 0) {
									piVar59 = &((pSVar56._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar59 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
											pVVar32 = pSVar56.vtable + *piVar59;
											goto code_r0x02ab9fec;
										}
										uVar74 = uVar74 - 1;
										piVar59 = piVar59 + 4;
									} while (uVar74 != 0);
								}
								pVVar32 = (VirtualInvokeData *) func_0x025e35b8(pSVar31, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		code_r0x02ab9fec:
								plVar33 = (long *)(*pVVar32.methodPtr)(pSVar31,pVVar32.method);
								bVar5 = false;
								do {
									lVar29 = *plVar33;
									uVar74 = (ulong)*(ushort *)(lVar29 + 0x12e);
									if (uVar74 != 0) {
										piVar59 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
										do {
											if (*(System_Collections_IEnumerator_c **)(piVar59 + -2) == System_Collections_IEnumerator_TypeInfo) {
												puVar34 = (undefined8 *)(lVar29 + (long)*piVar59 * 0x10 + 0x138);
												goto code_r0x02aba060;
											}
											uVar74 = uVar74 - 1;
											piVar59 = piVar59 + 4;
										} while (uVar74 != 0);
									}
									puVar34 = (undefined8 *) func_0x025e35b8(plVar33,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02aba060:
									uVar74 = (*(code *)*puVar34)(plVar33,puVar34[1]);
									if ((uVar74 & 1) == 0) goto code_r0x02aba0d8;
									lVar29 = *plVar33;
									uVar74 = (ulong)*(ushort *)(lVar29 + 0x12e);
									if (uVar74 != 0) {
										piVar59 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
										do {
											if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar59 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
												puVar34 = (undefined8 *)(lVar29 + (long)*piVar59 * 0x10 + 0x138);
												goto code_r0x02aba0bc;
											}
											uVar74 = uVar74 - 1;
											piVar59 = piVar59 + 4;
										} while (uVar74 != 0);
									}
									puVar34 = (undefined8 *) func_0x025e35b8(plVar33, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		code_r0x02aba0bc:
									pWVar35 = (*(code *)*puVar34)(plVar33,puVar34[1]);
									bVar5 = (bool)(bVar5 | pWVar35 == pWVar30);
								} while( true );
							}
						}
					}
				}
			}
			break;
		case 0x13:
			this.__1__state = -1;
			goto code_r0x02abb498;
		case 0x14:
			this.__1__state = -1;
			goto code_r0x02abb5b0;
		case 0x15:
			this.__1__state = -1;
			pGVar67 = this._loco_5__10;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_LocomotionTeleport_TypeInfo,method);
			}
			Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar67,true);
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_FocusGuard.TestSetFocus(true,false);
			pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar45,0.35000002);
			this.__2__current = pIVar45;
			func_0x026009b8(&this.__2__current,pIVar45);
			iVar12 = 0x16;
			goto code_r0x02ab9acc;
		case 0x16:
			this.__1__state = -1;
			if (this._loco_5__10 != null) {
				bVar5 = UnityEngine_Behaviour.get_enabled(this._loco_5__10);
				if (bVar5) {
					bVar5 = false;
				}
				else {
					if (this._rb_5__11 == null) break;
					bVar5 = UnityEngine_Rigidbody.get_isKinematic(this._rb_5__11);
				}
				if (this._loco_5__10 != null) {
					bVar6 = UnityEngine_Behaviour.get_enabled(this._loco_5__10);
					SStack_150.hasValue = bVar6;
					pIVar45 = func_0x02600b74(bool_TypeInfo,&SStack_150);
					pSVar46 = System_String.Format("QA1#1 menu closed while another system froze the body: it STAYS frozen (locomotion on {0})",pIVar45);
					if (__this_09 != null) {
						Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
						pGVar67 = this._loco_5__10;
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar67,false);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar12 = 0x17;
						goto code_r0x02abc194;
					}
				}
			}
			break;
		case 0x17:
			this.__1__state = -1;
			if (this._rb_5__11 != null) {
				UVar104.z = 1.0;
				UVar104.x = 0.0;
				UVar104.y = -3.0;
				UnityEngine_Rigidbody.set_velocity(this._rb_5__11,UVar104);
				if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_FocusGuard.TestSetFocus(false,false);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 0x18;
				goto code_r0x02abc194;
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
			}
			Wardraft_Player_FocusGuard.TestSetFocus(true,false);
			pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar45,0.25);
			this.__2__current = pIVar45;
			func_0x026009b8(&this.__2__current,pIVar45);
			iVar12 = 0x19;
		code_r0x02ab9acc:
			this.__1__state = iVar12;
			return true;
		case 0x19:
			this.__1__state = -1;
			if (this._loco_5__10 == null) break;
			bVar5 = UnityEngine_Behaviour.get_enabled(this._loco_5__10);
			if (bVar5) {
				if (this._rb_5__11 == null) break;
				bVar5 = UnityEngine_Rigidbody.get_isKinematic(this._rb_5__11);
				bVar5 = (bool)(~bVar5 & 1);
			}
			else {
				bVar5 = false;
			}
			if (this._loco_5__10 == null) break;
			bVar6 = UnityEngine_Behaviour.get_enabled(this._loco_5__10);
			SStack_150.hasValue = bVar6;
			pIVar45 = func_0x02600b74(bool_TypeInfo,&SStack_150);
			pSVar46 = System_String.Format("QA1#1 its own freeze is undone (locomotion on {0})",pIVar45);
			if (__this_09 == null) break;
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
			pUVar69 = this._rb_5__11;
			if (pUVar69 == null) break;
			UnityEngine_Rigidbody.set_velocity(pUVar69,UnityEngine_Vector3.zeroVector);
			goto code_r0x02abb678;
		case 0x1a:
			this.__1__state = -1;
		code_r0x02abbc94:
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar54 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (pWVar54 != null) {
				bVar5 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar54);
				if ((!bVar5) || (fVar87 = UnityEngine_Time.get_time(), this._wl_5__2 <= fVar87)) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar54 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					if (pWVar54 == null) break;
					Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar54,500);
					pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar45,1.5);
					this.__2__current = pIVar45;
					func_0x026009b8(&this.__2__current,pIVar45);
					iVar12 = 0x1b;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 0x1a;
				}
				goto code_r0x02abc194;
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			pUVar52 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
			ppUVar61 = &this._p_5__13;
			*ppUVar61 = pUVar52;
			func_0x026009b8(ppUVar61,pUVar52);
			pUVar15 =  func_0x02600adc(UnityEngine_Quaternion___TypeInfo,0x10);
			ppUVar68 = &this._q_5__14;
			*ppUVar68 = pUVar15;
			func_0x026009b8(ppUVar68,pUVar15);
			if (this._c_5__12 != null) {
				uVar11 = Wardraft_Combat_CorpseView.ReadPose(this._c_5__12,*ppUVar61,*ppUVar68);
				if (0 < (int)uVar11) {
					uVar74 = 0;
					lVar29 = 0x20;
					do {
						pUVar52 = *ppUVar61;
						if (pUVar52 == null) goto code_r0x02abc118;
						if ((uint)pUVar52.Length <= uVar74) goto code_r0x02abc1e8;
						puVar34 = (undefined8 *)((long)pUVar52.m_Items + lVar29 + -0x20);
						uVar48 = *puVar34;
						fVar87 = *(float *)(puVar34 + 1);
						uVar74 = uVar74 + 1;
						pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar84 = (pUVar53.upVector).x;
						uVar90 = (pUVar53.upVector).y;
						fVar99 = (pUVar53.upVector).z;
						*(ulong *)((long)pUVar52.m_Items + lVar29 + -0x20) = CONCAT44((float)((ulong)uVar48 >> 0x20) + (float)uVar90 * 0.5, (float)uVar48 + (float)uVar84 * 0.5);
						lVar29 = lVar29 + 0xc;
						*(float *)(puVar34 + 1) = fVar87 + fVar99 * 0.5;
					} while (uVar11 != uVar74);
				}
				if (this._c_5__12 != null) {
					UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
					this._y0_5__15 = UVar104.y;
					if (this._c_5__12 != null) {
						bVar5 = Wardraft_Combat_CorpseView.DriveTo(this._c_5__12,this._p_5__13,this._q_5__14,uVar11,1,false);
						this._took_5__16 = bVar5;
						pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar45,0.3);
						this.__2__current = pIVar45;
						func_0x026009b8(&this.__2__current,pIVar45);
						iVar12 = 0x1c;
						goto code_r0x02ab9acc;
					}
				}
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			if (this._took_5__16 == false) {
				pWVar21 = this._c_5__12;
				if (pWVar21 == null) break;
				if (pWVar21.driven != false) goto code_r0x02ab83fc;
				UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(pWVar21);
				uVar95 = 0;
				bVar5 = UVar104.y < this._y0_5__15 + 0.3;
			}
			else {
		code_r0x02ab83fc:
				bVar5 = false;
			}
			pSVar28 = func_0x02600adc(object___TypeInfo,4);
			SStack_1f8.hasValue = this._took_5__16;
			pIVar45 = func_0x02600b74(bool_TypeInfo,&SStack_1f8);
			if (pSVar28 == null) break;
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((int)pSVar28.Length == 0) goto code_r0x02abc1e8;
			pSVar28[0] = pIVar45;
			func_0x026009b8(pSVar28.m_Items,pIVar45);
			if (this._c_5__12 == null) break;
			WStack_b8.grip = (float)CONCAT31(WStack_b8.grip._1_3_,this._c_5__12.driven);
			pIVar45 = func_0x02600b74(bool_TypeInfo,&WStack_b8);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if (1 < (uint)pSVar28.Length) {
				pSVar28[1] = pIVar45;
				func_0x026009b8(pSVar28.m_Items + 1,pIVar45);
				SStack_150._0_4_ = this._y0_5__15;
				pIVar45 = func_0x02600b74(float_TypeInfo,&SStack_150);
				if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
				if (2 < (uint)pSVar28.Length) {
					pSVar28[2] = pIVar45;
					func_0x026009b8(pSVar28.m_Items + 2,pIVar45);
					if (this._c_5__12 != null) {
						UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
						WStack_1b0.grip = UVar104.y;
						pIVar45 =  func_0x02600b74(UVar104.x,CONCAT44(uVar94,WStack_1b0.grip), CONCAT44(uVar95,UVar104.z),float_TypeInfo,&WStack_1b0);
						if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
						if ((uint)pSVar28.Length < 4) goto code_r0x02abc1e8;
						pSVar28[3] = pIVar45;
						func_0x026009b8(pSVar28.m_Items + 3,pIVar45);
						pSVar46 = System_String.Format("FP7 a mid-fall stream packet is ignored: own physics kept (taken {0}, driven {1}, torso {2:F2} -> {3:F2} m)",pSVar28);
						if (__this_09 != null) {
							Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
							pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar45,1.2);
							this.__2__current = pIVar45;
							func_0x026009b8(&this.__2__current,pIVar45);
							iVar12 = 0x1d;
							goto code_r0x02abc194;
						}
					}
					break;
				}
			}
			goto code_r0x02abc1e8;
		case 0x1d:
			this.__1__state = -1;
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
				method = extraout_x1_11;
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
			}
			pWVar22 = Wardraft_Combat_CorpseView_TypeInfo;
			this._kept0_5__17 = Wardraft_Combat_CorpseView._FinalKeptLocal_k__BackingField;
			if ((pWVar22._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar22 = Wardraft_Combat_CorpseView_TypeInfo;
			}
			this._locks_5__18 = pWVar22.static_fields._FinalLocks_k__BackingField;
			if (this._c_5__12 != null) {
				uVar11 = Wardraft_Combat_CorpseView.ReadPose(this._c_5__12,this._p_5__13,this._q_5__14);
				if (this._c_5__12 != null) {
					UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
					(this._rest_5__19).x = UVar104.x;
					(this._rest_5__19).y = UVar104.y;
					(this._rest_5__19).z = UVar104.z;
					if (0 < (int)uVar11) {
						uVar74 = 0;
						lVar29 = 0x20;
						do {
							pUVar52 = this._p_5__13;
							if (pUVar52 == null) goto code_r0x02abc118;
							if ((uint)pUVar52.Length <= uVar74) goto code_r0x02abc1e8;
							puVar34 = (undefined8 *)((long)pUVar52.m_Items + lVar29 + -0x20);
							uVar48 = *puVar34;
							fVar87 = *(float *)(puVar34 + 1);
							uVar74 = uVar74 + 1;
							pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar85 = (pUVar53.upVector).x;
							uVar91 = (pUVar53.upVector).y;
							fVar99 = (pUVar53.upVector).z;
							*(ulong *)((long)pUVar52.m_Items + lVar29 + -0x20) = CONCAT44((float)((ulong)uVar48 >> 0x20) + (float)uVar91 * 0.5, (float)uVar48 + (float)uVar85 * 0.5);
							lVar29 = lVar29 + 0xc;
							*(float *)(puVar34 + 1) = fVar87 + fVar99 * 0.5;
						} while (uVar11 != uVar74);
					}
					if (this._c_5__12 != null) {
						bVar5 = Wardraft_Combat_CorpseView.DriveTo(this._c_5__12,this._p_5__13,this._q_5__14,uVar11,2,true);
						this._tookBig_5__20 = bVar5;
						pIVar45 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar45,0.8);
						this.__2__current = pIVar45;
						func_0x026009b8(&this.__2__current,pIVar45);
						iVar12 = 0x1e;
						goto code_r0x02ab9acc;
					}
				}
			}
			break;
		case 0x1e:
			this.__1__state = -1;
			if (this._tookBig_5__20 == false) {
		code_r0x02ab9184:
				bVar5 = false;
			}
			else {
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
					method = extraout_x1_08;
				}
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
					method = extraout_x1_10;
				}
				if (Wardraft_Combat_CorpseView._FinalKeptLocal_k__BackingField != this._kept0_5__17 + 1) goto code_r0x02ab9184;
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo,method);
				}
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_CorpseView._FinalLocks_k__BackingField == this._locks_5__18) {
					if (this._c_5__12 == null) break;
					UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
					fVar97 = (this._rest_5__19).x;
					fVar99 = (this._rest_5__19).y;
					fVar87 = (this._rest_5__19).z;
					fVar97 = UVar104.x - fVar97;
					fVar99 = UVar104.y - fVar99;
					fVar87 = UVar104.z - fVar87;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = SQRT(fVar87 * fVar87 + fVar97 * fVar97 + fVar99 * fVar99) < 0.002;
				}
				else {
					bVar5 = false;
				}
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_150._0_4_ = Wardraft_Combat_CorpseView._LastFinalDiff_k__BackingField;
			pIVar45 = func_0x02600b74(float_TypeInfo,&SStack_150);
			WStack_1b0.grip = 0.25;
			pIVar26 = func_0x02600b74(float_TypeInfo,&WStack_1b0);
			if (this._c_5__12 != null) {
				UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
				fVar97 = (this._rest_5__19).x;
				fVar99 = (this._rest_5__19).y;
				fVar87 = (this._rest_5__19).z;
				fVar97 = UVar104.x - fVar97;
				fVar99 = UVar104.y - fVar99;
				fVar87 = UVar104.z - fVar87;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_1f8._0_4_ = SQRT(fVar87 * fVar87 + fVar97 * fVar97 + fVar99 * fVar99) * 1000.0;
				pIVar27 = func_0x02600b74(float_TypeInfo,&SStack_1f8);
				pSVar46 = System_String.Format("FP7 a BIG final-pose difference ({0:F2} m > {1:F2}): the local resting pose is kept, never moved ({2:F1} mm)",pIVar45,pIVar26,pIVar27);
				if (__this_09 != null) {
					Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,pIVar27);
					if (this._c_5__12 != null) {
						uVar11 = Wardraft_Combat_CorpseView.ReadPose(this._c_5__12,this._p_5__13,this._q_5__14);
						if (0 < (int)uVar11) {
							uVar74 = 0;
							lVar29 = 0x20;
							do {
								pUVar52 = this._p_5__13;
								if (pUVar52 == null) goto code_r0x02abc118;
								if ((uint)pUVar52.Length <= uVar74) goto code_r0x02abc1e8;
								puVar34 = (undefined8 *)((long)pUVar52.m_Items + lVar29 + -0x20);
								uVar48 = *puVar34;
								fVar87 = *(float *)(puVar34 + 1);
								uVar74 = uVar74 + 1;
								pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar86 = (pUVar53.upVector).x;
								uVar92 = (pUVar53.upVector).y;
								fVar99 = (pUVar53.upVector).z;
								*(ulong *)((long)pUVar52.m_Items + lVar29 + -0x20) = CONCAT44((float)((ulong)uVar48 >> 0x20) + (float)uVar92 * 0.1, (float)uVar48 + (float)uVar86 * 0.1);
								lVar29 = lVar29 + 0xc;
								*(float *)(puVar34 + 1) = fVar87 + fVar99 * 0.1;
							} while (uVar11 != uVar74);
						}
						if (this._c_5__12 != null) {
							bVar5 = Wardraft_Combat_CorpseView.DriveTo(this._c_5__12,this._p_5__13,this._q_5__14,uVar11,3,true);
							this.__2__current = 0x0;
							this._tookFinal_5__21 = bVar5;
							func_0x026009b8(&this.__2__current,0);
							iVar12 = 0x1f;
							goto code_r0x02ab9acc;
						}
					}
				}
			}
			break;
		case 0x1f:
			this.__1__state = -1;
			if (this._c_5__12 != null) {
				UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
				this._mid_5__22 = UVar104.y;
				pIVar45 =  func_0x02600c80(UVar104.x,CONCAT44(uVar94,UVar104.y),CONCAT44(uVar95,UVar104.z), UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar45,0.8);
				this.__2__current = pIVar45;
				func_0x026009b8(&this.__2__current,pIVar45);
				iVar12 = 0x20;
				goto code_r0x02abc194;
			}
			break;
		case 0x20:
			this.__1__state = -1;
			if (this._tookFinal_5__21 == false) {
		code_r0x02ab93e0:
				bVar5 = false;
			}
			else {
				if (this._c_5__12 == null) break;
				bVar5 = Wardraft_Combat_CorpseView.get_IsLockedFinal(this._c_5__12);
				if (!bVar5) goto code_r0x02ab93e0;
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_CorpseView._FinalLocks_k__BackingField == this._locks_5__18 + 1) {
					if (this._c_5__12 == null) break;
					UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
					pUVar52 = this._p_5__13;
					if (pUVar52 == null) break;
					if ((int)pUVar52.Length == 0) goto code_r0x02abc1e8;
					fVar87 = pUVar52[0].y;
					uVar95 = 0;
					uVar94 = 0;
					if (0.005 <= ABS(UVar104.y - fVar87)) {
						bVar5 = false;
					}
					else {
						uVar94 = 0;
						uVar95 = 0;
						bVar5 = this._mid_5__22 < fVar87 + -0.03;
					}
				}
				else {
					bVar5 = false;
				}
			}
			pSVar28 = func_0x02600adc(object___TypeInfo,4);
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo);
			}
			if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_150._0_4_ = Wardraft_Combat_CorpseView._LastFinalDiff_k__BackingField;
			pIVar45 = func_0x02600b74(float_TypeInfo,&SStack_150);
			if (pSVar28 == null) break;
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((int)pSVar28.Length == 0) goto code_r0x02abc1e8;
			pSVar28[0] = pIVar45;
			func_0x026009b8(pSVar28.m_Items,pIVar45);
			WStack_1b0.grip = this._mid_5__22;
			pIVar45 = func_0x02600b74(float_TypeInfo,&WStack_1b0);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((uint)pSVar28.Length < 2) goto code_r0x02abc1e8;
			pSVar28[1] = pIVar45;
			func_0x026009b8(pSVar28.m_Items + 1,pIVar45);
			if (this._c_5__12 == null) break;
			UVar104 = Wardraft_Combat_CorpseView.get_TorsoPosition(this._c_5__12);
			SStack_1f8._0_4_ = UVar104.y;
			pIVar45 =  func_0x02600b74(UVar104.x,CONCAT44(uVar94,UVar104.y),CONCAT44(uVar95,UVar104.z), float_TypeInfo,&SStack_1f8);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((uint)pSVar28.Length < 3) goto code_r0x02abc1e8;
			pSVar28[2] = pIVar45;
			func_0x026009b8(pSVar28.m_Items + 2,pIVar45);
			pUVar52 = this._p_5__13;
			if (pUVar52 == null) break;
			if ((int)pUVar52.Length == 0) goto code_r0x02abc1e8;
			WStack_b8.grip = pUVar52[0].y;
			pIVar45 = func_0x02600b74(float_TypeInfo,&WStack_b8);
			if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
			if ((uint)pSVar28.Length < 4) goto code_r0x02abc1e8;
			pSVar28[3] = pIVar45;
			func_0x026009b8(pSVar28.m_Items + 3,pIVar45);
			pSVar46 = System_String.Format("FP7 a SMALL final-pose difference ({0:F2} m): glided (first frame {1:F3} m, not snapped) then locked exactly ({2:F3} vs {3:F3} m)",pSVar28);
			if (__this_09 == null) break;
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,pSVar46,in_x3);
			fVar87 = UnityEngine_Time.get_time();
			this._wr_5__23 = fVar87 + 20.0;
			goto code_r0x02ab95e8;
		case 0x21:
			this.__1__state = -1;
		code_r0x02ab95e8:
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar54 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (pWVar54 != null) {
				if ((pWVar54._LocalDead_k__BackingField != false) && (fVar87 = UnityEngine_Time.get_time(), fVar87 < this._wr_5__23)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 0x21;
					goto code_r0x02abc194;
				}
				this._p_5__13 = 0x0;
				func_0x026009b8(&this._p_5__13,0);
				this._q_5__14 = 0x0;
				func_0x026009b8(&this._q_5__14,0);
				(this._rest_5__19).z = 0.0;
				(this._rest_5__19).x = 0.0;
				(this._rest_5__19).y = 0.0;
		code_r0x02abbd3c:
				this._c_5__12 = 0x0;
				func_0x026009b8(&this._c_5__12,0);
				if (__this_09 != null) {
					pSVar60 = __this_09.report;
					pSVar46 = "ALL PASSED";
					if (__this_09.failures != 0) {
						SStack_150._0_4_ = __this_09.failures;
						pIVar45 = func_0x02600b74(int_TypeInfo,&SStack_150);
						pSVar46 = System_String.Format("{0} FAILED",pIVar45);
					}
					if (pSVar60 != null) {
						System_Text_StringBuilder.AppendLine(pSVar60,pSVar46);
						pSVar60 = __this_09.report;
						if (pSVar60 != null) {
							pSVar46 =  (*(pSVar60.klass.vtable)._3_ToString.methodPtr) (pSVar60,(pSVar60.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_Overnight1123SelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_Overnight1123SelfTest._LastReport_k__BackingField = pSVar46;
							func_0x026009b8(Wardraft_Dev_Overnight1123SelfTest_TypeInfo.static_fields,pSVar46);
							iVar12 = __this_09.failures;
							if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar47 = Wardraft_Dev_Overnight1123SelfTest_TypeInfo;
							Wardraft_Dev_Overnight1123SelfTest._Failures_k__BackingField = iVar12;
							if ((pWVar47._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar47 = Wardraft_Dev_Overnight1123SelfTest_TypeInfo;
							}
							pSVar46 = pWVar47.static_fields._LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar46);
							if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_Overnight1123SelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
			}
		}
		code_r0x02abc118:
		ThrowNullReferenceException();
		code_r0x02aba0d8:
		if (plVar33 != (long *)0x0) {
			lVar29 = *plVar33;
			uVar74 = (ulong)*(ushort *)(lVar29 + 0x12e);
			if (uVar74 != 0) {
				piVar59 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar59 + -2) == System_IDisposable_TypeInfo) {
						puVar34 = (undefined8 *)(lVar29 + (long)*piVar59 * 0x10 + 0x138);
						goto code_r0x02aba138;
					}
					uVar74 = uVar74 - 1;
					piVar59 = piVar59 + 4;
				} while (uVar74 != 0);
			}
			puVar34 = (undefined8 *)func_0x025e35b8(plVar33,System_IDisposable_TypeInfo,0);
		code_r0x02aba138:
			(*(code *)*puVar34)(plVar33,puVar34[1]);
		}
		if (bVar5) {
			bVar5 = false;
		}
		else {
			pSVar31 = Wardraft_Match_MatchRoster.get_Ranked(__this_04);
			if (pSVar31 == null) goto code_r0x02abc118;
			pSVar56 = pSVar31.klass;
			uVar2._0_1_ = (pSVar56._2).rank;
			uVar2._1_1_ = (pSVar56._2).minimumAlignment;
			uVar74 = (ulong)uVar2;
			if (uVar74 != 0) {
				piVar59 = &((pSVar56._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar59 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
						pVVar32 = pSVar56.vtable + *piVar59;
						goto code_r0x02abaed0;
					}
					uVar74 = uVar74 - 1;
					piVar59 = piVar59 + 4;
				} while (uVar74 != 0);
			}
			pVVar32 = (VirtualInvokeData *) func_0x025e35b8(pSVar31, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		code_r0x02abaed0:
			iVar12 = (*pVVar32.methodPtr)(pSVar31,pVVar32.method);
			bVar5 = iVar12 == 1;
		}
		if (__this_09 != null) {
			Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,"1.1 a leaver has NO row (the entry stays for a rejoin)",pSVar46);
			__this_07 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
			Wardraft_Network_Items_NetWriter.ctor(__this_07);
			Wardraft_Match_MatchRoster.Write(__this_04,__this_07);
			__this_08 = func_0x02600c80(Wardraft_Match_MatchRoster_TypeInfo);
			Wardraft_Match_MatchRoster.ctor(__this_08);
			if (__this_07 != null) {
				data = Wardraft_Network_Items_NetWriter.ToArray(__this_07);
				Wardraft_Network_Items_NetReader.ctor(&WStack_100,data);
				if (__this_08 != null) {
					bVar5 = Wardraft_Match_MatchRoster.Read(__this_08,&WStack_100);
					if ((bVar5) && (pWVar35 = Wardraft_Match_MatchRoster.ByUid(__this_08,0x16), pWVar35 != null)) {
						pWVar35 = Wardraft_Match_MatchRoster.ByUid(__this_08,0x16);
						if (pWVar35 == null) goto code_r0x02abc118;
						if (pWVar35.rejoinable == false) {
							bVar5 = false;
						}
						else {
							pWVar35 = Wardraft_Match_MatchRoster.ByUid(__this_08,0x16);
							if (pWVar35 == null) goto code_r0x02abc118;
							if (pWVar35.startedIn == false) {
								bVar5 = false;
							}
							else {
								pWVar35 = Wardraft_Match_MatchRoster.ByUid(__this_08,0x16);
								if (pWVar35 == null) goto code_r0x02abc118;
								if (pWVar35.rejoinHp == 0x25) {
									pWVar35 = Wardraft_Match_MatchRoster.ByUid(__this_08,0x16);
									if (pWVar35 == null) goto code_r0x02abc118;
									bVar5 = pWVar35.kills == 4;
								}
								else {
									bVar5 = false;
								}
							}
						}
					}
					else {
						bVar5 = false;
					}
					if (__this_09 != null) {
						Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,"1.4 the roster carries startedIn / rejoinable / the rejoin health over the wire",pSVar46);
						in_x3 = "B";
						Wardraft_Match_MatchRoster.Join(__this_04,0x16,5,"B");
						pSVar31 = Wardraft_Match_MatchRoster.get_Ranked(__this_04);
						if (pSVar31 != null) {
							pSVar56 = pSVar31.klass;
							uVar3._0_1_ = (pSVar56._2).rank;
							uVar3._1_1_ = (pSVar56._2).minimumAlignment;
							uVar74 = (ulong)uVar3;
							if (uVar74 != 0) {
								piVar59 = &((pSVar56._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar59 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
										pVVar32 = pSVar56.vtable + *piVar59;
										goto code_r0x02abb0bc;
									}
									uVar74 = uVar74 - 1;
									piVar59 = piVar59 + 4;
								} while (uVar74 != 0);
							}
							pVVar32 = (VirtualInvokeData *) func_0x025e35b8(pSVar31, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		code_r0x02abb0bc:
							plVar33 = (long *)(*pVVar32.methodPtr)(pSVar31,pVVar32.method);
							bVar5 = false;
							do {
								lVar29 = *plVar33;
								uVar74 = (ulong)*(ushort *)(lVar29 + 0x12e);
								if (uVar74 != 0) {
									piVar59 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar59 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar34 = (undefined8 *)(lVar29 + (long)*piVar59 * 0x10 + 0x138);
											goto code_r0x02abb130;
										}
										uVar74 = uVar74 - 1;
										piVar59 = piVar59 + 4;
									} while (uVar74 != 0);
								}
								puVar34 = (undefined8 *) func_0x025e35b8(plVar33,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02abb130:
								uVar74 = (*(code *)*puVar34)(plVar33,puVar34[1]);
								if ((uVar74 & 1) == 0) goto code_r0x02abb1a8;
								lVar29 = *plVar33;
								uVar74 = (ulong)*(ushort *)(lVar29 + 0x12e);
								if (uVar74 != 0) {
									piVar59 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar59 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
											puVar34 = (undefined8 *)(lVar29 + (long)*piVar59 * 0x10 + 0x138);
											goto code_r0x02abb18c;
										}
										uVar74 = uVar74 - 1;
										piVar59 = piVar59 + 4;
									} while (uVar74 != 0);
								}
								puVar34 = (undefined8 *) func_0x025e35b8(plVar33, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		code_r0x02abb18c:
								pWVar35 = (*(code *)*puVar34)(plVar33,puVar34[1]);
								bVar5 = (bool)(bVar5 | pWVar35 == pWVar30);
							} while( true );
						}
					}
				}
			}
		}
		goto code_r0x02abc118;
		code_r0x02abb1a8:
		if (plVar33 != (long *)0x0) {
			lVar29 = *plVar33;
			uVar74 = (ulong)*(ushort *)(lVar29 + 0x12e);
			if (uVar74 != 0) {
				piVar59 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar59 + -2) == System_IDisposable_TypeInfo) {
						puVar34 = (undefined8 *)(lVar29 + (long)*piVar59 * 0x10 + 0x138);
						goto code_r0x02abb208;
					}
					uVar74 = uVar74 - 1;
					piVar59 = piVar59 + 4;
				} while (uVar74 != 0);
			}
			puVar34 = (undefined8 *)func_0x025e35b8(plVar33,System_IDisposable_TypeInfo,0);
		code_r0x02abb208:
			(*(code *)*puVar34)(plVar33,puVar34[1]);
		}
		if (bVar5) {
			bVar5 = pWVar30.kills == 4;
		}
		else {
			bVar5 = false;
		}
		Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,"1.4 back under a new actor: the row is there again with the kills kept",in_x3);
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar44 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar44,null);
		pWVar21 = 0x0;
		if (bVar5) {
			if (pWVar44 == null) goto code_r0x02abc118;
			pWVar21 = pWVar44.corpse;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar21,null);
		if (bVar5) {
			if (pWVar21 == null) goto code_r0x02abc118;
			bVar5 = Wardraft_Combat_CorpseView.get_IsBuilt(pWVar21);
		}
		else {
			bVar5 = false;
		}
		Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,bVar5,"1.5 the local player's corpse is prebuilt",in_x3);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar21,null);
		if (bVar5) {
			if (pWVar21 == null) goto code_r0x02abc118;
			bVar5 = Wardraft_Combat_CorpseView.get_IsBuilt(pWVar21);
			if (bVar5) {
				pUVar52 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
				pUVar15 =  func_0x02600adc(UnityEngine_Quaternion___TypeInfo,0x10);
				in_x3 = 0x0;
				iVar12 = Wardraft_Combat_CorpseView.ReadPose(pWVar21,pUVar52,pUVar15);
				iVar14 = Wardraft_Combat_CorpseView.get_BodyCount(pWVar21);
				SStack_150._0_4_ = iVar12;
				pIVar45 = func_0x02600b74(int_TypeInfo,&SStack_150);
				pSVar46 = System_String.Format("1.5 the pose has every part ({0})",pIVar45);
				Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,7 < iVar12 && iVar12 == iVar14,pSVar46,in_x3);
			}
		}
		ppGVar72 = &this._loco_5__10;
		*ppGVar72 = GorillaLocomotion_Player._instance;
		func_0x026009b8(ppGVar72);
		pGVar67 = *ppGVar72;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pGVar67,null);
		pUVar69 = 0x0;
		if (bVar5) {
			if (*ppGVar72 == null) goto code_r0x02abc118;
			pUVar69 =  UnityEngine_Component.GetComponent<object>(*ppGVar72,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		}
		this._rb_5__11 = pUVar69;
		func_0x026009b8(&this._rb_5__11);
		fVar87 = UnityEngine_Time.get_time();
		this._wl_5__2 = fVar87 + 15.0;
		code_r0x02abb498:
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_CombatNetwork._Main_k__BackingField != null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar54 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (pWVar54 == null) goto code_r0x02abc118;
			if ((pWVar54._LocalDead_k__BackingField != false) && (fVar87 = UnityEngine_Time.get_time(), fVar87 < this._wl_5__2)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 0x13;
				goto code_r0x02abc194;
			}
		}
		pGVar67 = this._loco_5__10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pGVar67,null);
		if (bVar5) {
			if (this._loco_5__10 == null) goto code_r0x02abc118;
			bVar5 = UnityEngine_Behaviour.get_enabled(this._loco_5__10);
			if (!bVar5) {
				pGVar67 = this._loco_5__10;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar67,false);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 0x14;
				goto code_r0x02abc194;
			}
		}
		code_r0x02abb5b0:
		pGVar67 = this._loco_5__10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pGVar67,null);
		if (bVar5) {
			pUVar41 = this._rb_5__11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar41,null);
			if (bVar5) {
				if (this._loco_5__10 == null) goto code_r0x02abc118;
				bVar5 = UnityEngine_Behaviour.get_enabled(this._loco_5__10);
				if (bVar5) {
					if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_FocusGuard.TestSetFocus(false,false);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 0x15;
					goto code_r0x02abc194;
				}
			}
		}
		if (__this_09 == null) goto code_r0x02abc118;
		Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,false,"QA1#1 needs the local locomotion",in_x3);
		code_r0x02abb678:
		this._loco_5__10 = 0x0;
		func_0x026009b8(&this._loco_5__10,0);
		this._rb_5__11 = 0x0;
		func_0x026009b8(&this._rb_5__11,0);
		pUVar41 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar41,"__ArmProbe");
		if (pUVar41 == null) goto code_r0x02abc118;
		pUStack_108 =  UnityEngine_GameObject.AddComponent<object>(pUVar41,  Method_UnityEngine_GameObject_AddComponent<CapsuleCollider>__);
		func_0x026009b8(&pUStack_108);
		if ((((pUStack_108 == null) || (UnityEngine_Collider.set_isTrigger(pUStack_108,true), pUStack_108 == null)) || (UnityEngine_CapsuleCollider.set_direction(pUStack_108,0), pUStack_108 == null)) || (UnityEngine_CapsuleCollider.set_radius(pUStack_108,0.06), pUStack_108 == null)) goto code_r0x02abc118;
		UnityEngine_CapsuleCollider.set_height(pUStack_108,0.4);
		pUVar42 = UnityEngine_GameObject.get_transform(pUVar41);
		if (pUVar42 == null) goto code_r0x02abc118;
		UnityEngine_Transform.set_position(pUVar42,(UnityEngine_Vector3_o)ZEXT812(0x4248000000000000));
		pIVar4 = Wardraft_Combat_MuzzleBodyHit_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar43 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar4);
		if (pSVar43 == null) goto code_r0x02abc118;
		pSStack_110 = System_Type.GetMethod(pSVar43,"ThroughVisible",0x28);
		func_0x026009b8(&pSStack_110,pSStack_110);
		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = Wardraft_Dev_Overnight1123SelfTest.<Test>g__Through_17_4(0x3d4ccccd,&pSStack_110);
		bVar8 = Wardraft_Dev_Overnight1123SelfTest.<Test>g__Through_17_4(0x3ca3d70a,&pSStack_110);
		bVar5 = System_Reflection_MethodInfo.op_Inequality(pSStack_110,null);
		if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_MuzzleBodyHit_TypeInfo);
		}
		pSVar57 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
		if (pSVar57 == null) goto code_r0x02abc118;
		if ((uint)pSVar57.Length < 3) goto code_r0x02abc1e8;
		SStack_150._0_4_ = pSVar57[2] * 0.06 * 100.0;
		pIVar45 = func_0x02600b74(float_TypeInfo,&SStack_150);
		WStack_1b0.grip = (float)(CONCAT31(WStack_1b0.grip._1_3_,bVar7) & 0xffffff01);
		pIVar26 = func_0x02600b74(bool_TypeInfo,&WStack_1b0);
		SStack_1f8._0_8_ = CONCAT71(SStack_1f8._1_7_,bVar8) & 0xffffffffffffff01;
		pIVar27 = func_0x02600b74(bool_TypeInfo,&SStack_1f8);
		pSVar46 = System_String.Format("QA1#8 a rifle 5 cm from an arm's axis (inside its 6 cm hitbox, outside the {0:F1} cm visible arm) is NOT a hit ({1}); 2 cm = through the arm ({2})",pIVar45,pIVar26,pIVar27);
		Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,(bool)(bVar8 & 1 & bVar5 & (bVar7 ^ 1)),pSVar46,pIVar27);
		pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
		UVar104 = pUVar53.zeroVector;
		if (cRam0000000005e091e6 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e091e6 = '\x01';
			pUVar53 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar102.z = -1.0;
		UVar102.x = 0.5;
		UVar102.y = 1.0;
		UVar103.z._2_2_ = 0x3f80;
		UVar103._0_10_ = (unkuint10)0x3f8000003f000000;
		fVar87 = Wardraft_Combat_MuzzleBodyHit.SegSegDistance(UVar104,pUVar53.rightVector,UVar102,UVar103);
		Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,ABS(fVar87 + -1.0) < 0.0001,"QA1#8 segment distance helper",pIVar27);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pUVar41);
		bVar5 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("User is not entitled to the application");
		bVar6 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("error checking entitlement (500)");
		bVar9 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("Entitlement check failed: network unavailable");
		bVar10 = Wardraft_Backend_EntitlementGate.SaysNotEntitled("Entitlement service exception");
		pSVar28 = func_0x02600adc(object___TypeInfo,4);
		SStack_150.hasValue = bVar5;
		pIVar45 = func_0x02600b74(bool_TypeInfo,&SStack_150);
		if (pSVar28 == null) goto code_r0x02abc118;
		if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
		if ((int)pSVar28.Length == 0) goto code_r0x02abc1e8;
		pSVar28[0] = pIVar45;
		func_0x026009b8(pSVar28.m_Items,pIVar45);
		WStack_1b0.grip = (float)CONCAT31(WStack_1b0.grip._1_3_,bVar6);
		pIVar45 = func_0x02600b74(bool_TypeInfo,&WStack_1b0);
		if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
		if ((uint)pSVar28.Length < 2) goto code_r0x02abc1e8;
		pSVar28[1] = pIVar45;
		func_0x026009b8(pSVar28.m_Items + 1,pIVar45);
		SStack_1f8.hasValue = bVar9;
		pIVar45 = func_0x02600b74(bool_TypeInfo,&SStack_1f8);
		if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
		if ((uint)pSVar28.Length < 3) goto code_r0x02abc1e8;
		pSVar28[2] = pIVar45;
		func_0x026009b8(pSVar28.m_Items + 2,pIVar45);
		WStack_b8.grip = (float)CONCAT31(WStack_b8.grip._1_3_,bVar10);
		pIVar45 = func_0x02600b74(bool_TypeInfo,&WStack_b8);
		if ((pIVar45 != null) && (lVar29 = func_0x02600b70(pIVar45,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02abc1ec;
		if ((uint)pSVar28.Length < 4) goto code_r0x02abc1e8;
		pSVar28[3] = pIVar45;
		func_0x026009b8(pSVar28.m_Items + 3,pIVar45);
		pSVar46 = System_String.Format("QA1#9 quit rule: explicit 'not entitled' = {0}; server error mentioning entitlement = {1}; network = {2}; exception = {3}",pSVar28);
		Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,(bVar5 && (!bVar6 && !bVar9)) && !bVar10,pSVar46,pIVar27);
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar44 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar44,null);
		pWVar21 = 0x0;
		if (bVar5) {
			if (pWVar44 == null) goto code_r0x02abc118;
			pWVar21 = pWVar44.corpse;
		}
		ppWVar73 = &this._c_5__12;
		*ppWVar73 = pWVar21;
		func_0x026009b8(ppWVar73);
		pWVar21 = *ppWVar73;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar21,null);
		if (bVar5) {
			if (*ppWVar73 == null) goto code_r0x02abc118;
			bVar5 = Wardraft_Combat_CorpseView.get_IsBuilt(*ppWVar73);
			if (bVar5) {
				fVar87 = UnityEngine_Time.get_time();
				this._wl_5__2 = fVar87 + 12.0;
				goto code_r0x02abbc94;
			}
		}
		Wardraft_Dev_Overnight1123SelfTest.Check(__this_09,false,"QA1#7 needs the local corpse",pIVar27);
		goto code_r0x02abbd3c;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_Overnight1123SelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class Overnight1123SelfTest : MonoBehaviour // TypeDefIndex: 1353
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Overnight1123SelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_Overnight1123SelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Overnight1123SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Overnight1123SelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_Overnight1123SelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Overnight1123SelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Overnight1123SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Overnight1123SelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_Overnight1123SelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_Overnight1123SelfTest_TypeInfo,method);
		}
		Wardraft_Dev_Overnight1123SelfTest._Failures_k__BackingField = value;
		return;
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

		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_Overnight1123SelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_Overnight1123SelfTest.Test(this,method);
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

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_Overnight1123SelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_Overnight1123SelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_Overnight1123SelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_Overnight1123SelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_Overnight1123SelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(Overnight1123SelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_Overnight1123SelfTest_<Test>d__17_TypeInfo,method);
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
		Wardraft_Dev_Overnight1123SelfTest_StaticFields *pWVar4;

		Wardraft_Dev_Overnight1123SelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_Overnight1123SelfTest_TypeInfo.static_fields;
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
	internal static bool <Test>g__Through|17_4(float off, ref Overnight1123SelfTest.<>c__DisplayClass17_3 )
	{
		bool bVar1;
		System_Object_array *parameters;
		long lVar2;
		char *pcVar3;
		undefined8 uVar4;
		System_Reflection_MethodBase_o *this;
		Il2CppObject *pIVar5;
		undefined4 uStack_50;
		float fStack_4c;
		undefined4 uStack_48;
		undefined4 uStack_40;
		float fStack_3c;
		undefined4 uStack_38;
		undefined4 uStack_34;

		bVar1 = System_Reflection_MethodInfo.op_Inequality(*param_2, 0x0);
		if (!bVar1) {
			return false;
		}
		this = *param_2;
		parameters = func_0x02600adc(object___TypeInfo,4);
		if (parameters == null) {
		LAB_02ab6178:
			ThrowNullReferenceException();
		}
		pIVar5 = param_2[1];
		if ((pIVar5 != null) && (lVar2 = func_0x02600b70(pIVar5,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02ab617c:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)parameters.Length != 0) {
			parameters[0] = pIVar5;
			func_0x026009b8(parameters.m_Items,pIVar5);
			uStack_34 = 2;
			pIVar5 = func_0x02600b74(int_TypeInfo,&uStack_34);
			if ((pIVar5 != null) && (lVar2 = func_0x02600b70(pIVar5,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02ab617c;
			if (1 < (uint)parameters.Length) {
				parameters[1] = pIVar5;
				func_0x026009b8(parameters.m_Items + 1,pIVar5);
				uStack_40 = 0;
				uStack_38 = 0xbe99999a;
				fStack_3c = param_1 + 50.0;
				pIVar5 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_40);
				if ((pIVar5 != null) && (lVar2 = func_0x02600b70(pIVar5,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02ab617c;
				if (2 < (uint)parameters.Length) {
					parameters[2] = pIVar5;
					func_0x026009b8(parameters.m_Items + 2,pIVar5);
					uStack_50 = 0;
					uStack_48 = 0x3e99999a;
					fStack_4c = param_1 + 50.0;
					pIVar5 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_50);
					if ((pIVar5 != null) && (lVar2 = func_0x02600b70(pIVar5,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02ab617c;
					if (3 < (uint)parameters.Length) {
						parameters[3] = pIVar5;
						func_0x026009b8(parameters.m_Items + 3,pIVar5);
						if ((this != null) && (pIVar5 = System_Reflection_MethodBase.Invoke(this,0x0,parameters), pIVar5 != null)) {
							if ((pIVar5.klass._1).element_class == (bool_TypeInfo._1).element_class) {
								pcVar3 = (char *)func_0x02600b78();
								return *pcVar3 != '\0';
							}
							ThrowInvalidCastException();
						}
						goto LAB_02ab6178;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

