// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class MuzzleInsideSelfTest.FakeTransport : ICombatTransport // TypeDefIndex: 1298
{
	// Fields
	public readonly int actor; // 0x10
	public readonly List<CombatNetwork> peers; // 0x18
	public int hitsSent; // 0x20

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
		if (kind == 0xa1) {
			this.hitsSent = this.hitsSent + 1;
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.peers,  Method_System_Collections_Generic_List<CombatNetwork>_GetEnumerator__);
		LAB_02a7e448:
		bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_MoveNext__);
		__this_00 = SStack_58._current;
		if (!bVar1) {
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<CombatNetwork>_Dispose__);
			return;
		}
		if (target != 0) goto code_r0x02a7e460;
		goto LAB_02a7e480;
		code_r0x02a7e460:
		iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(SStack_58._current);
		if (iVar2 == target) {
		LAB_02a7e480:
			Wardraft_Combat_CombatNetwork.OnMessage(__this_00,kind,this.actor,payload);
		}
		goto LAB_02a7e448;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MuzzleInsideSelfTest.<>c // TypeDefIndex: 1299
{
	// Fields
	public static readonly MuzzleInsideSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__26_1; // 0x8
	public static Func<int, GunData> <>9__26_2; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MuzzleInsideSelfTest___c_o *this;
		Wardraft_Dev_MuzzleInsideSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_MuzzleInsideSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_MuzzleInsideSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_MuzzleInsideSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <OtherPlayer>b__26_1(int _)
	{
		return 0x0;
	}

	internal GunData <OtherPlayer>b__26_2(int _)
	{
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private struct MuzzleInsideSelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 1300
{
	// Fields
	public Hitbox[] boxes; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class MuzzleInsideSelfTest.<Aim>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1301
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Gun gun; // 0x28
	public Vector3 dir; // 0x30
	public Vector3 muzzleAt; // 0x3C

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
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Il2CppObject *__this_00;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar15;
		float fVar8;

		bVar1 = false;
		if (this.__1__state == 1) {
			iVar4 = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			iVar4 = 4;
			this.__1__state = -1;
			do {
				if (this.hand == null) {
		LAB_02a7e7dc:
					ThrowNullReferenceException();
				}
				pUVar2 = UnityEngine_Component.get_transform(this.hand);
				if ((this.gun == null) || (pUVar3 = this.gun.muzzle, pUVar3 == null)) goto LAB_02a7e7dc;
				UVar13 = UnityEngine_Transform.get_forward(pUVar3);
				UVar15 = UnityEngine_Quaternion.FromToRotation(UVar13,this.dir);
				fVar8 = UVar15.w;
				fVar12 = UVar15.z;
				fVar11 = UVar15.y;
				fVar10 = UVar15.x;
				if ((this.hand == null) || (pUVar3 = UnityEngine_Component.get_transform(this.hand), pUVar3 == null)) goto LAB_02a7e7dc;
				UVar15 = UnityEngine_Transform.get_rotation(pUVar3);
				fVar9 = UVar15.w;
				fVar7 = UVar15.z;
				fVar6 = UVar15.y;
				fVar5 = UVar15.x;
				if (pUVar2 == null) goto LAB_02a7e7dc;
				UVar15.w = ((fVar8 * fVar9 - fVar10 * fVar5) - fVar11 * fVar6) - fVar12 * fVar7;
				UVar15.z = (fVar10 * fVar6 + fVar8 * fVar7 + fVar12 * fVar9) - fVar11 * fVar5;
				UVar15.y = (fVar12 * fVar5 + fVar8 * fVar6 + fVar11 * fVar9) - fVar10 * fVar7;
				UVar15.x = (fVar11 * fVar7 + fVar8 * fVar5 + fVar10 * fVar9) - fVar12 * fVar6;
				UnityEngine_Transform.set_rotation(pUVar2,UVar15);
				if ((this.hand == null) || (pUVar2 = UnityEngine_Component.get_transform(this.hand), pUVar2 == null)) goto LAB_02a7e7dc;
				UVar13 = UnityEngine_Transform.get_position(pUVar2);
				if ((this.gun == null) || (pUVar3 = this.gun.muzzle, pUVar3 == null)) goto LAB_02a7e7dc;
				fVar10 = (this.muzzleAt).x;
				fVar11 = (this.muzzleAt).y;
				fVar12 = (this.muzzleAt).z;
				UVar14 = UnityEngine_Transform.get_position(pUVar3);
				value.x = UVar13.x + (fVar10 - UVar14.x);
				value.y = UVar13.y + (fVar11 - UVar14.y);
				value.z = UVar13.z + (fVar12 - UVar14.z);
				UnityEngine_Transform.set_position(pUVar2,value);
				iVar4 = iVar4 + -1;
			} while (iVar4 != 0);
			__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_00,0.35);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			iVar4 = 1;
			bVar1 = true;
		}
		this.__1__state = iVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleInsideSelfTest_<Aim>d__31_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleInsideSelfTest.<OtherPlayer>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1302
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleInsideSelfTest <>4__this; // 0x20
	public ItemNetwork net; // 0x28
	public HandGrabber right; // 0x30
	private MuzzleInsideSelfTest.<>c__DisplayClass26_0 <>8__1; // 0x38
	private MuzzleInsideSelfTest.FakeTransport <ts>5__2; // 0x40
	private MuzzleInsideSelfTest.FakeTransport <tv>5__3; // 0x48
	private CombatNetwork <shooterNet>5__4; // 0x50
	private CombatNetwork <victimNet>5__5; // 0x58
	private GameObject <holder>5__6; // 0x60
	private GameObject <remote>5__7; // 0x68
	private Vector3 <headPos>5__8; // 0x70
	private PlayerCombatState <state>5__9; // 0x80
	private GunData <glock>5__10; // 0x88
	private string[] <>7__wrap10; // 0x90
	private int <>7__wrap11; // 0x98
	private string <key>5__13; // 0xA0
	private NetworkedGrabbable <g>5__14; // 0xA8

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
		Wardraft_Dev_MuzzleInsideSelfTest___c__DisplayClass26_0_o *pWVar2;
		long lVar3;
		int iVar4;
		bool bVar5;
		long lVar6;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o muzzle;
		UnityEngine_Vector3_o muzzle_00;
		System_String_o *format;
		Wardraft_Combat_Hitbox_o *pWVar7;
		undefined8 uVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		Wardraft_Dev_MuzzleInsideSelfTest_FakeTransport_o *pWVar12;
		System_Func_int__GunData__o **ppSVar13;
		System_Type_o *pSVar14;
		Wardraft_Combat_Hitbox_array *pWVar15;
		Wardraft_Combat_PlayerCombatState_o *pWVar16;
		UnityEngine_Transform_o *pUVar17;
		System_Object_array *pSVar18;
		long lVar19;
		UnityEngine_Component_o *pUVar20;
		UnityEngine_Collider_o *pUVar21;
		Il2CppObject *pIVar22;
		UnityEngine_Transform_o *pUVar23;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar24;
		System_Collections_Generic_List_CombatNetwork__o *pSVar25;
		Wardraft_Dev_MuzzleInsideSelfTest_c *method_00;
		Il2CppObject *pIVar26;
		UnityEngine_GameObject_o *pUVar27;
		UnityEngine_Behaviour_o *__this_00;
		UnityEngine_Collider_o *__this_01;
		System_String_o *pSVar28;
		System_Random_o *pSVar29;
		undefined8 uVar30;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_01;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_02;
		Wardraft_Interaction_HandGrabber_o *__;
		Wardraft_Combat_CombatNetwork_o *pWVar31;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar32;
		MethodInfo *in_x4;
		uint uVar33;
		int iVar34;
		Wardraft_Network_Items_NetworkedGun_o *pWVar35;
		Wardraft_Combat_CombatNetwork_array *pWVar36;
		Wardraft_Interaction_Grabbable_o *pWVar37;
		ulong uVar38;
		Wardraft_Combat_PlayerHitboxes_o *pWVar39;
		UnityEngine_Vector3_StaticFields *pUVar40;
		System_String_array *pSVar41;
		byte bVar42;
		Wardraft_Dev_MuzzleInsideSelfTest_o *__this_02;
		UnityEngine_GameObject_o **ppUVar43;
		Wardraft_Combat_PlayerCombatState_o **ppWVar44;
		Wardraft_Network_Items_ItemNetwork_o *__this_03;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar45;
		UnityEngine_Object_o *pUVar46;
		Wardraft_Dev_MuzzleInsideSelfTest_FakeTransport_o **ppWVar47;
		System_Func_int__GunData__o *pSVar48;
		Wardraft_Weapons_Gun_o *__this_04;
		System_String_o **ppSVar49;
		int iVar50;
		Wardraft_Dev_MuzzleInsideSelfTest___c_o *pWVar51;
		System_Text_StringBuilder_o *pSVar52;
		uint uVar53;
		UnityEngine_Transform_o *pUVar54;
		System_String_o *pSVar55;
		ulong uVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar63;
		float fVar64;
		double dVar62;
		float fVar65;
		undefined4 uVar66;
		float fVar67;
		float fVar68;
		undefined4 uVar69;
		undefined4 uVar70;
		float fVar71;
		undefined4 uVar72;
		float fVar73;
		float fVar74;
		float fVar75;
		undefined4 uVar76;
		undefined4 uVar77;
		undefined4 uVar78;
		undefined4 uVar79;
		float fVar80;
		float fVar81;
		float fVar82;
		float fVar83;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar84;
		UnityEngine_Vector3_o UVar85;
		UnityEngine_Vector3_o grip;
		UnityEngine_Vector3_o grip_00;
		UnityEngine_Vector3_o grip_01;
		UnityEngine_Vector3_o grip_02;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o grip_03;
		UnityEngine_Vector3_o grip_04;
		UnityEngine_Quaternion_o UVar86;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o muzzle_01;
		UnityEngine_Vector3_o muzzle_02;
		UnityEngine_Vector3_o muzzle_03;
		UnityEngine_Vector3_o upwards;
		UnityEngine_Vector3_o muzzle_04;
		UnityEngine_Vector3_o muzzle_05;
		float fStack_3d4;
		undefined1 auStack_338 [4];
		undefined1 auStack_334 [4];
		int iStack_330;
		undefined1 auStack_32c [4];
		undefined1 auStack_328 [4];
		undefined1 auStack_324 [4];
		undefined1 auStack_320 [4];
		undefined1 auStack_31c [4];
		undefined1 auStack_318 [4];
		undefined1 auStack_314 [4];
		undefined1 auStack_310 [4];
		int iStack_30c;
		undefined1 auStack_308 [4];
		undefined1 auStack_304 [4];
		int iStack_300;
		undefined1 auStack_2fc [4];
		undefined1 auStack_2f8 [4];
		undefined1 auStack_2f4 [4];
		undefined1 auStack_2f0 [4];
		undefined1 auStack_2ec [4];
		undefined1 auStack_2e8 [4];
		undefined1 auStack_2e4 [4];
		undefined8 uStack_2e0;
		undefined8 uStack_2d8;
		undefined8 uStack_2d0;
		undefined8 uStack_2c8;
		undefined8 uStack_2c0;
		undefined8 uStack_2b8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_2b0;
		UnityEngine_Bounds_o UStack_280;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_260;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_230;
		UnityEngine_Vector3_o UStack_200;
		UnityEngine_Vector3_o UStack_1f0;
		Wardraft_Weapons_ShotContext_o WStack_1e0;
		float fStack_1b4;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_1b0;
		float fStack_184;
		UnityEngine_Vector3_o UStack_180;
		UnityEngine_Vector3_o UStack_170;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_160;
		float fStack_134;
		UnityEngine_Vector3_o UStack_130;
		UnityEngine_Vector3_o UStack_120;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_110;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Vector3_o UStack_d0;
		undefined8 uStack_c0;
		undefined7 uStack_b8;
		undefined1 uStack_b1;
		undefined7 uStack_b0;
		long lStack_a8;

		lVar6 = tpidr_el0;
		lStack_a8 = *(long *)(lVar6 + 0x28);
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		WStack_110.normal.z = 0.0;
		WStack_110.muzzleInside = false;
		WStack_110._37_3_ = 0;
		UStack_120.z = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		UStack_130.z = 0.0;
		UStack_130.x = 0.0;
		UStack_130.y = 0.0;
		fStack_134 = 0.0;
		WStack_160.normal.z = 0.0;
		WStack_160.muzzleInside = false;
		WStack_160._37_3_ = 0;
		UStack_170.z = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		UStack_180.z = 0.0;
		UStack_180.x = 0.0;
		UStack_180.y = 0.0;
		fStack_184 = 0.0;
		WStack_1b0.normal.z = 0.0;
		WStack_1b0.muzzleInside = false;
		WStack_1b0._37_3_ = 0;
		fStack_1b4 = 0.0;
		WStack_1e0.canDamage = false;
		WStack_1e0._33_7_ = 0;
		UStack_1f0.z = 0.0;
		UStack_1f0.x = 0.0;
		UStack_1f0.y = 0.0;
		UStack_200.z = 0.0;
		UStack_200.x = 0.0;
		UStack_200.y = 0.0;
		WStack_230.normal.z = 0.0;
		WStack_230.muzzleInside = false;
		WStack_230._37_3_ = 0;
		WStack_260.normal.z = 0.0;
		WStack_260.muzzleInside = false;
		WStack_260._37_3_ = 0;
		WStack_110.ownPart = 0;
		WStack_110.point.x = 0.0;
		WStack_110.hitbox = 0x0;
		WStack_110.normal.x = 0.0;
		WStack_110.normal.y = 0.0;
		WStack_110.point.y = 0.0;
		WStack_110.point.z = 0.0;
		WStack_160.ownPart = 0;
		WStack_160.point.x = 0.0;
		WStack_160.hitbox = 0x0;
		WStack_160.normal.x = 0.0;
		WStack_160.normal.y = 0.0;
		WStack_160.point.y = 0.0;
		WStack_160.point.z = 0.0;
		WStack_1b0.ownPart = 0;
		WStack_1b0.point.x = 0.0;
		WStack_1b0.hitbox = 0x0;
		WStack_1b0.normal.x = 0.0;
		WStack_1b0.normal.y = 0.0;
		WStack_1b0.point.y = 0.0;
		WStack_1b0.point.z = 0.0;
		WStack_1e0.gun = 0x0;
		WStack_1e0.data = 0x0;
		WStack_1e0.origin.y = 0.0;
		WStack_1e0.origin.z = 0.0;
		WStack_1e0.sequence = 0;
		WStack_1e0._18_2_ = 0;
		WStack_1e0.origin.x = 0.0;
		WStack_230.ownPart = 0;
		WStack_230.point.x = 0.0;
		WStack_230.hitbox = 0x0;
		WStack_230.normal.x = 0.0;
		WStack_230.normal.y = 0.0;
		WStack_230.point.y = 0.0;
		WStack_230.point.z = 0.0;
		WStack_260.ownPart = 0;
		WStack_260.point.x = 0.0;
		WStack_260.hitbox = 0x0;
		WStack_260.normal.x = 0.0;
		WStack_260.normal.y = 0.0;
		WStack_260.point.y = 0.0;
		WStack_260.point.z = 0.0;
		if (6 < (uint)this.__1__state) {
			bVar9 = false;
			goto LAB_02a81b84;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar12 =  func_0x02600c80(Wardraft_Dev_MuzzleInsideSelfTest_FakeTransport_TypeInfo);
			Wardraft_Dev_MuzzleInsideSelfTest_FakeTransport.ctor(pWVar12,2,in_x2);
			ppWVar47 = &this._ts_5__2;
			*ppWVar47 = pWVar12;
			func_0x026009b8(ppWVar47,pWVar12);
			pWVar12 =  func_0x02600c80(Wardraft_Dev_MuzzleInsideSelfTest_FakeTransport_TypeInfo);
			Wardraft_Dev_MuzzleInsideSelfTest_FakeTransport.ctor(pWVar12,3,in_x2);
			this._tv_5__3 = pWVar12;
			func_0x026009b8(&this._tv_5__3,pWVar12);
			pWVar12 = *ppWVar47;
			pWVar31 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
			Wardraft_Combat_CombatNetwork.ctor(pWVar31,pWVar12,"MuzzleTestShooter");
			if ((Wardraft_Dev_MuzzleInsideSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar48 = Wardraft_Dev_MuzzleInsideSelfTest_<>c.__9__26_1;
			if (pSVar48 == null) {
				if ((Wardraft_Dev_MuzzleInsideSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar51 = Wardraft_Dev_MuzzleInsideSelfTest_<>c.__9;
				pSVar48 = func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
				System_Func<int,_object>.ctor(pSVar48,pWVar51, (longlong)Method_Wardraft_Dev_MuzzleInsideSelfTest_<>c_<OtherPlayer>b__26_1__, 0x0);
				ppSVar13 = &Wardraft_Dev_MuzzleInsideSelfTest_<>c.__9__26_1;
				*ppSVar13 = pSVar48;
				func_0x026009b8(ppSVar13,pSVar48);
			}
			if (pWVar31 != null) {
				pWVar31.GunLookup = pSVar48;
				func_0x026009b8(&pWVar31.GunLookup,pSVar48);
				this._shooterNet_5__4 = pWVar31;
				func_0x026009b8(&this._shooterNet_5__4,pWVar31);
				pWVar12 = this._tv_5__3;
				pWVar31 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
				Wardraft_Combat_CombatNetwork.ctor(pWVar31,pWVar12,"MuzzleTestVictim");
				if ((Wardraft_Dev_MuzzleInsideSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar48 = Wardraft_Dev_MuzzleInsideSelfTest_<>c.__9__26_2;
				if (pSVar48 == null) {
					if ((Wardraft_Dev_MuzzleInsideSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar51 = Wardraft_Dev_MuzzleInsideSelfTest_<>c.__9;
					pSVar48 = func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
					System_Func<int,_object>.ctor(pSVar48,pWVar51, (longlong)Method_Wardraft_Dev_MuzzleInsideSelfTest_<>c_<OtherPlayer>b__26_2__, 0x0);
					ppSVar13 = &Wardraft_Dev_MuzzleInsideSelfTest_<>c.__9__26_2;
					*ppSVar13 = pSVar48;
					func_0x026009b8(ppSVar13,pSVar48);
				}
				if (pWVar31 != null) {
					pWVar31.GunLookup = pSVar48;
					func_0x026009b8(&pWVar31.GunLookup,pSVar48);
					this._victimNet_5__5 = pWVar31;
					func_0x026009b8(&this._victimNet_5__5,pWVar31);
					pUVar27 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar27,"MuzzleInsideTest_Other");
					ppUVar43 = &this._holder_5__6;
					*ppUVar43 = pUVar27;
					func_0x026009b8(ppUVar43,pUVar27);
					if (*ppUVar43 != null) {
						UnityEngine_GameObject.SetActive(*ppUVar43,false);
						pIVar22 = UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
						if (*ppUVar43 != null) {
							pUVar23 = UnityEngine_GameObject.get_transform(*ppUVar43);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							pUVar27 =  UnityEngine_Object.Instantiate<object>(pIVar22,pUVar23,  Method_UnityEngine_Object_Instantiate<GameObject>__);
							ppUVar43 = &this._remote_5__7;
							*ppUVar43 = pUVar27;
							func_0x026009b8(ppUVar43,pUVar27);
							if ((*ppUVar43 != null) && (pMVar32 = Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__, pSVar18 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar43,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar18 != null)) {
								uVar33 = (uint)pSVar18.Length;
								__ = extraout_x1_00;
								if (0 < (int)uVar33) {
									uVar53 = 0;
									do {
										if (uVar33 <= uVar53) goto code_r0x02a81bcc;
										pUVar46 = pSVar18[(int)uVar53];
										if ((pUVar46 == null) || (pSVar14 = System_Object.GetType(pUVar46), pSVar14 == null)) goto code_r0x02a81bc8;
										pSVar55 =  (*(pSVar14.klass.vtable)._7_unknown.methodPtr) (pSVar14,(pSVar14.klass.vtable)._7_unknown.method);
										pMVar32 = 0x0;
										bVar9 = System_String.op_Equality(pSVar55,"NetworkedPlayer");
										if (bVar9) {
		code_r0x02a7efb0:
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.DestroyImmediate(pUVar46);
											__ = extraout_x1_02;
										}
										else {
											pMVar32 = 0x0;
											bVar9 = System_String.op_Equality(pSVar55,"VoiceNetworkObject");
											if (bVar9) goto code_r0x02a7efb0;
											pMVar32 = 0x0;
											bVar9 = System_String.op_Equality(pSVar55,"PhotonVRPlayerName");
											if (bVar9) goto code_r0x02a7efb0;
											pMVar32 = 0x0;
											bVar9 = System_String.op_Equality(pSVar55,"Speaker");
											if (bVar9) goto code_r0x02a7efb0;
											pMVar32 = 0x0;
											bVar9 = System_String.op_Equality(pSVar55,"VoiceSpeakerSetup");
											if (bVar9) goto code_r0x02a7efb0;
											pMVar32 = 0x0;
											bVar9 = System_String.op_Equality(pSVar55,"PhotonVRPlayerBody");
											__ = extraout_x1_01;
											if (bVar9) goto code_r0x02a7efb0;
										}
										uVar33 = (uint)pSVar18.Length;
										uVar53 = uVar53 + 1;
									} while ((int)uVar53 < (int)uVar33);
								}
								pUVar23 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,pMVar32);
								if (pUVar23 != null) {
									UVar84 = UnityEngine_Transform.get_position(pUVar23);
									pUVar27 = this._holder_5__6;
									uVar30 = NEON_fmov(0x40800000,4);
									pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar70 = (pUVar40.rightVector).x;
									uVar72 = (pUVar40.rightVector).y;
									fVar80 = (pUVar40.rightVector).z;
									(this._headPos_5__8).x = UVar84.x + (float)uVar70 * (float)uVar30;
									(this._headPos_5__8).y = UVar84.y + (float)uVar72 * (float)((ulong)uVar30 >> 0x20);
									(this._headPos_5__8).z = UVar84.z + fVar80 * 4.0;
									if (pUVar27 != null) {
										bVar9 = true;
										UnityEngine_GameObject.SetActive(pUVar27,true);
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										this.__1__state = 1;
										goto LAB_02a81b84;
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x02a81bc8;
		case 1:
			this.__1__state = -1;
			if (this._remote_5__7 == null) goto code_r0x02a81bc8;
			pWVar16 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._remote_5__7,true,  Method_UnityEngine_GameObject_GetComponentInChildren<PlayerCombatState>__);
			ppWVar44 = &this._state_5__9;
			*ppWVar44 = pWVar16;
			func_0x026009b8(ppWVar44,pWVar16);
			if (*ppWVar44 == null) goto code_r0x02a81bc8;
			Wardraft_Combat_PlayerCombatState.Init(*ppWVar44,this._shooterNet_5__4,3,false);
			if ((this._remote_5__7 == null) || (pUVar23 = UnityEngine_GameObject.get_transform(this._remote_5__7), pUVar23 == null)) goto code_r0x02a81bc8;
			pUVar23 = UnityEngine_Transform.Find(pUVar23,"Head");
			if ((this._remote_5__7 == null) || (pUVar54 = UnityEngine_GameObject.get_transform(this._remote_5__7), pUVar54 == null)) goto code_r0x02a81bc8;
			pUVar54 = UnityEngine_Transform.Find(pUVar54,"LeftHand");
			if (((this._remote_5__7 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(this._remote_5__7), pUVar17 == null)) || (pUVar17 = UnityEngine_Transform.Find(pUVar17,"RightHand"), pUVar23 == null)) goto code_r0x02a81bc8;
			UnityEngine_Transform.set_position(pUVar23,this._headPos_5__8);
			UnityEngine_Transform.set_rotation(pUVar23,UnityEngine_Quaternion.identityQuaternion);
			if ((pUVar54 == null) || (value.y = (this._headPos_5__8).y + -0.5, value.z = (this._headPos_5__8).z + 0.3, value.x = (this._headPos_5__8).x + -0.25, UnityEngine_Transform.set_position(pUVar54,value), pUVar17 == null)) goto code_r0x02a81bc8;
			value_00.z = (this._headPos_5__8).z + 0.3;
			value_00.y = (this._headPos_5__8).y + -0.5;
			value_00.x = (this._headPos_5__8).x + 0.25;
			UnityEngine_Transform.set_position(pUVar17,value_00);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 2;
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 3;
			break;
		case 3:
			this.__1__state = -1;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
			}
			UnityEngine_Physics.SyncTransforms();
			if (this._remote_5__7 == null) goto code_r0x02a81bc8;
			pWVar2 = &this.__8__1;
			pWVar15 =  UnityEngine_GameObject.GetComponentsInChildren<object>(this._remote_5__7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Hitbox>__);
			pWVar2.boxes = pWVar15;
			func_0x026009b8(pWVar2,pWVar15);
			if (pWVar2.boxes == null) goto code_r0x02a81bc8;
			if ((int)pWVar2.boxes.Length < 8) {
		code_r0x02a7f638:
				bVar9 = false;
			}
			else {
				if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar46 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(0,pWVar2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar46,null);
				if (!bVar9) goto code_r0x02a7f638;
				if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(0,pWVar2);
				if ((pUVar20 == null) || (pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__), pUVar21 == null)) goto code_r0x02a81bc8;
				bVar9 = UnityEngine_Collider.get_enabled(pUVar21);
			}
			if (pWVar2.boxes == null) goto code_r0x02a81bc8;
			UStack_280.m_Center.x = (float)pWVar2.boxes.Length;
			pIVar22 = func_0x02600b74(int_TypeInfo,&UStack_280);
			pSVar55 = System_String.Format("other player: {0} real hitbox colliders, enabled",pIVar22);
			if (__this_02 == null) goto code_r0x02a81bc8;
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_02,bVar9,pSVar55,in_x3);
			this._glock_5__10 = 0x0;
			func_0x026009b8(&this._glock_5__10,0);
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.__7__wrap10 = Wardraft_Dev_MuzzleInsideSelfTest.Guns;
			func_0x026009b8(&this.__7__wrap10);
			uVar33 = 0;
			this.__7__wrap11 = 0;
			goto code_r0x02a7f6dc;
		case 4:
			this.__1__state = -1;
			if ((this._g_5__14 == null) || (pWVar35 = this._g_5__14._Gun_k__BackingField, pWVar35 == null)) goto code_r0x02a81bc8;
			__this_04 = pWVar35.gun;
			bVar9 = System_String.op_Equality(this._key_5__13,"Glock");
			if (bVar9) {
				if (__this_04 == null) goto code_r0x02a81bc8;
				this._glock_5__10 = __this_04.data;
				func_0x026009b8();
			}
			else if (__this_04 == null) goto code_r0x02a81bc8;
			pUVar23 = UnityEngine_Component.get_transform(__this_04);
			if ((this._g_5__14 == null) || (pWVar37 = this._g_5__14._Grabbable_k__BackingField, pWVar37 == null)) goto code_r0x02a81bc8;
			pUVar54 = pWVar37.snapPoint;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = UnityEngine_Object.op_Inequality(pUVar54,null);
			if (bVar9) {
				if ((this._g_5__14 == null) || (pWVar37 = this._g_5__14._Grabbable_k__BackingField, pWVar37 == null)) goto code_r0x02a81bc8;
				pUVar54 = pWVar37.snapPoint;
			}
			else {
				if (this.right == null) goto code_r0x02a81bc8;
				pUVar54 = UnityEngine_Component.get_transform(this.right);
			}
			if ((pUVar54 == null) || (UVar84 = UnityEngine_Transform.get_position(pUVar54), pUVar23 == null)) goto code_r0x02a81bc8;
			UVar84 = UnityEngine_Transform.InverseTransformPoint(pUVar23,UVar84);
			pUVar23 = UnityEngine_Component.get_transform(__this_04);
			if ((__this_04.muzzle == null) || (UVar85 = UnityEngine_Transform.get_position(__this_04.muzzle), pUVar23 == null)) goto code_r0x02a81bc8;
			UVar85 = UnityEngine_Transform.InverseTransformPoint(pUVar23,UVar85);
			pSVar52 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar52);
			lVar19 = func_0x02600adc(System_ValueTuple<string,_int,_float>___TypeInfo,5);
			UStack_280.m_Center.x = 0.0;
			UStack_280.m_Center.y = 0.0;
			UStack_280.m_Center.z = 0.0;
			UStack_280.m_Extents.x = 0.0;
			FUN_03cd558c(0x3f000000,&UStack_280,"left forearm",3, Method_System_ValueTuple<string,_int,_float>__ctor__);
			if (lVar19 == 0) goto code_r0x02a81bc8;
			if (*(int *)(lVar19 + 0x18) == 0) goto code_r0x02a81bcc;
			*(ulong *)(lVar19 + 0x28) = CONCAT44(UStack_280.m_Extents.x,UStack_280.m_Center.z);
			*(undefined8 *)(lVar19 + 0x20) = CONCAT44(UStack_280.m_Center.y,UStack_280.m_Center.x);
			func_0x026009b8((undefined8 *)(lVar19 + 0x20),0);
			uStack_b8 = 0;
			uStack_b1 = 0;
			uStack_c0 = 0;
			FUN_03cd558c(0x3f000000,&uStack_c0,"left hand",4, Method_System_ValueTuple<string,_int,_float>__ctor__);
			if (*(uint *)(lVar19 + 0x18) < 2) goto code_r0x02a81bcc;
			*(ulong *)(lVar19 + 0x38) = CONCAT17(uStack_b1,uStack_b8);
			*(undefined8 *)(lVar19 + 0x30) = uStack_c0;
			func_0x026009b8((undefined8 *)(lVar19 + 0x30),0);
			uStack_2c0 = 0;
			uStack_2b8 = 0;
			FUN_03cd558c(0x3f59999a,&uStack_2c0,"chest",1, Method_System_ValueTuple<string,_int,_float>__ctor__);
			if (*(uint *)(lVar19 + 0x18) < 3) goto code_r0x02a81bcc;
			*(undefined8 *)(lVar19 + 0x48) = uStack_2b8;
			*(undefined8 *)(lVar19 + 0x40) = uStack_2c0;
			func_0x026009b8((undefined8 *)(lVar19 + 0x40),0);
			uStack_2d0 = 0;
			uStack_2c8 = 0;
			FUN_03cd558c(0x3e19999a,&uStack_2d0,"stomach",1, Method_System_ValueTuple<string,_int,_float>__ctor__);
			if (*(uint *)(lVar19 + 0x18) < 4) goto code_r0x02a81bcc;
			*(undefined8 *)(lVar19 + 0x58) = uStack_2c8;
			*(undefined8 *)(lVar19 + 0x50) = uStack_2d0;
			func_0x026009b8((undefined8 *)(lVar19 + 0x50),0);
			uStack_2e0 = 0;
			uStack_2d8 = 0;
			FUN_03cd558c(0x3f000000,&uStack_2e0,"head",0, Method_System_ValueTuple<string,_int,_float>__ctor__);
			if (*(uint *)(lVar19 + 0x18) < 5) goto code_r0x02a81bcc;
			*(undefined8 *)(lVar19 + 0x68) = uStack_2d8;
			*(undefined8 *)(lVar19 + 0x60) = uStack_2e0;
			func_0x026009b8((undefined8 *)(lVar19 + 0x60),0);
			fVar59 = UVar84.x - UVar85.x;
			fVar80 = UVar84.y - UVar85.y;
			fVar74 = UVar84.z - UVar85.z;
			if ((int)*(ulong *)(lVar19 + 0x18) < 1) {
				bVar42 = 1;
			}
			else {
				uVar56 = 0;
				uVar38 = *(ulong *)(lVar19 + 0x18) & 0xffffffff;
				bVar42 = 1;
				do {
					if (uVar38 <= uVar56) goto code_r0x02a81bcc;
					lVar3 = lVar19 + uVar56 * 0x10;
					pIVar22 = *(Il2CppObject **)(lVar3 + 0x20);
					iVar34 = *(int *)(lVar3 + 0x28);
					fVar64 = *(float *)(lVar3 + 0x2c);
					if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(iVar34,&this.__8__1);
					if (pUVar20 == null) goto code_r0x02a81bc8;
					pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__);
					Wardraft_Dev_MuzzleInsideSelfTest.Shape(pUVar21,&UStack_120,&UStack_130,&fStack_134,in_x4);
					if (fVar64 < 0.0) {
						fVar64 = 0.0;
					}
					if (__this_02 == null) goto code_r0x02a81bc8;
					fVar75 = 0.0;
					fVar65 = UStack_120.x;
					fVar60 = UStack_130.x;
					fVar67 = UStack_130.y;
					fVar68 = UStack_120.y;
					iVar11 = 0;
					iVar50 = 0;
					fVar71 = UStack_120.z + fVar64 * (UStack_130.z - UStack_120.z);
					fVar57 = fStack_134 * 0.6;
					pMVar32 = extraout_x1_03;
					do {
						UVar84 = Wardraft_Dev_MuzzleInsideSelfTest.RandIn(__this_02,fVar57,pMVar32);
						fVar81 = fVar71 + UVar84.z;
						fVar58 = UVar84.x + fVar65 + (fVar60 - fVar65) * fVar64;
						fVar63 = UVar84.y + fVar68 + (fVar67 - fVar68) * fVar64;
						UVar84 = Wardraft_Dev_MuzzleInsideSelfTest.RandDir(__this_02,method_01);
						UVar85 = Wardraft_Dev_MuzzleInsideSelfTest.RandDir(__this_02,method_02);
						UVar86 = UnityEngine_Quaternion.LookRotation(UVar84,UVar85);
						UVar84.y = fVar80;
						UVar84.x = fVar59;
						UVar84.z = fVar74;
						UVar84 = UnityEngine_Quaternion.op_Multiply(UVar86,UVar84);
						fVar73 = fVar81 + UVar84.z;
						UVar85.x = fVar58 + UVar84.x;
						fVar83 = fVar63 + UVar84.y;
						if (iVar34 == 0) {
		code_r0x02a7fd4c:
							UVar84 = UnityEngine_Quaternion.op_Multiply(UVar86,UnityEngine_Vector3.forwardVector);
							if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							grip.y = fVar83;
							grip.x = UVar85.x;
							grip.z = fVar73;
							muzzle_02.y = fVar63;
							muzzle_02.x = fVar58;
							muzzle_02.z = fVar81;
							bVar9 = Wardraft_Combat_MuzzleBodyHit.Find(grip,muzzle_02,UVar84,0x0,0, &WStack_160);
							pWVar7 = WStack_160.hitbox;
							pMVar32 = extraout_x1_05;
							if (bVar9) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar9 = UnityEngine_Object.op_Inequality(pWVar7,null);
								pMVar32 = extraout_x1_06;
								if (bVar9) {
									if (WStack_160.hitbox == null) goto code_r0x02a81bc8;
									if ((WStack_160.hitbox).owner == this._state_5__9) {
										bVar9 = (WStack_160.hitbox).zone == 1;
										if (iVar34 != 0) {
											bVar9 = (WStack_160.hitbox).zone == 0;
										}
										fVar75 = (float)((int)fVar75 + (uint)bVar9);
									}
								}
							}
						}
						else {
							method_00 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo;
							if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							UVar85.y = fVar83;
							UVar85.z = fVar73;
							muzzle_01.y = fVar63;
							muzzle_01.x = fVar58;
							muzzle_01.z = fVar81;
							bVar9 = Wardraft_Dev_MuzzleInsideSelfTest.GunThroughHead(UVar85,muzzle_01,method_00);
							if (!bVar9) goto code_r0x02a7fd4c;
							iVar11 = iVar11 + 1;
							if (2000 < iVar11) break;
							iVar50 = iVar50 + -1;
							pMVar32 = extraout_x1_04;
						}
						iVar50 = iVar50 + 1;
					} while (iVar50 < 100);
					UStack_280.m_Center.x = fVar75;
					pIVar26 = func_0x02600b74(int_TypeInfo,&UStack_280);
					pSVar55 = System_String.Format("{0} {1}/100, ",pIVar22,pIVar26);
					if (pSVar52 == null) goto code_r0x02a81bc8;
					System_Text_StringBuilder.Append(pSVar52,pSVar55);
					uVar38 = (ulong)*(uint *)(lVar19 + 0x18);
					uVar56 = uVar56 + 1;
					bVar42 = bVar42 & fVar75 == 1.4013e-43;
				} while ((long)uVar56 < (long)(int)*(uint *)(lVar19 + 0x18));
			}
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(3,&this.__8__1);
			if (pUVar20 == null) goto code_r0x02a81bc8;
			pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__);
			Wardraft_Dev_MuzzleInsideSelfTest.Shape(pUVar21,&UStack_170,&UStack_180,&fStack_184,in_x4);
			fVar71 = UStack_170.z;
			fVar57 = UStack_180.z;
			fVar64 = UStack_180.x;
			fVar75 = UStack_180.y;
			fVar65 = UStack_170.x;
			fVar68 = UStack_170.y;
			pMVar32 = extraout_x1_07;
			fVar64 = fVar64 - fVar65;
			fVar75 = fVar75 - fVar68;
			fVar57 = fVar57 - fVar71;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar32 = extraout_x1_09;
			}
			fVar60 = SQRT(fVar57 * fVar57 + fVar64 * fVar64 + fVar75 * fVar75);
			if (fVar60 <= 1e-05) {
				pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar58 = (pUVar40.zeroVector).x;
				fVar67 = (pUVar40.zeroVector).y;
				fVar60 = (pUVar40.zeroVector).z;
			}
			else {
				fVar58 = fVar64 / fVar60;
				fVar67 = fVar75 / fVar60;
				fVar60 = fVar57 / fVar60;
			}
			if (__this_02 == null) goto code_r0x02a81bc8;
			fStack_3d4 = 0.0;
			iVar34 = 100;
			fVar63 = fVar60 * fVar60 + fVar58 * fVar58 + fVar67 * fVar67;
			fVar73 = fStack_184 + 0.03;
			do {
				UVar84 = Wardraft_Dev_MuzzleInsideSelfTest.RandDir(__this_02,pMVar32);
				fVar82 = UVar84.z;
				fVar83 = UVar84.y;
				fVar81 = UVar84.x;
				if (UnityEngine_Mathf.Epsilon <= fVar63) {
					fVar61 = fVar60 * fVar82 + fVar58 * fVar81 + fVar67 * fVar83;
					fVar81 = fVar81 - (fVar58 * fVar61) / fVar63;
					fVar83 = fVar83 - (fVar67 * fVar61) / fVar63;
					fVar82 = fVar82 - (fVar60 * fVar61) / fVar63;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar61 = SQRT(fVar82 * fVar82 + fVar81 * fVar81 + fVar83 * fVar83);
				if (fVar61 <= 1e-05) {
					pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar81 = (pUVar40.zeroVector).x;
					fVar83 = (pUVar40.zeroVector).y;
					fVar82 = (pUVar40.zeroVector).z;
				}
				else {
					fVar81 = fVar81 / fVar61;
					fVar83 = fVar83 / fVar61;
					fVar82 = fVar82 / fVar61;
				}
				pSVar29 = __this_02.rnd;
				if (pSVar29 == null) goto code_r0x02a81bc8;
				dVar62 = (double)(*(pSVar29.klass.vtable)._8_NextDouble.methodPtr) (pSVar29,(pSVar29.klass.vtable)._8_NextDouble.method);
				upwards.x = fVar60 * fVar83 - fVar67 * fVar82;
				fVar61 = (float)dVar62 * 0.4 + 0.3;
				upwards.y = fVar58 * fVar82 - fVar60 * fVar81;
				bVar9 = fVar61 < 0.0;
				if (1.0 < fVar61) {
					fVar61 = 1.0;
				}
				if (bVar9) {
					fVar61 = 0.0;
				}
				upwards.z = fVar67 * fVar81 - fVar58 * fVar83;
				forward.y = fVar83;
				forward.x = fVar81;
				forward.z = fVar82;
				UVar86 = UnityEngine_Quaternion.LookRotation(forward,upwards);
				point.y = fVar80;
				point.x = fVar59;
				point.z = fVar74;
				UVar84 = UnityEngine_Quaternion.op_Multiply(UVar86,point);
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				muzzle_04.x = fVar81 * fVar73 + fVar65 + fVar64 * fVar61;
				muzzle_04.y = fVar83 * fVar73 + fVar68 + fVar75 * fVar61;
				muzzle_04.z = fVar82 * fVar73 + fVar71 + fVar57 * fVar61;
				grip_03.x = UVar84.x + muzzle_04.x;
				grip_03.y = UVar84.y + muzzle_04.y;
				grip_03.z = UVar84.z + muzzle_04.z;
				direction.y = fVar83;
				direction.x = fVar81;
				direction.z = fVar82;
				bVar9 = Wardraft_Combat_MuzzleBodyHit.Find(grip_03,muzzle_04,direction,0x0,0, &WStack_1b0);
				pWVar7 = WStack_1b0.hitbox;
				pMVar32 = extraout_x1_11;
				if (bVar9) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar9 = UnityEngine_Object.op_Inequality(pWVar7,null);
					pMVar32 = extraout_x1_12;
					if (bVar9) {
						if (WStack_1b0.hitbox == null) goto code_r0x02a81bc8;
						if ((WStack_1b0.hitbox).owner == this._state_5__9) {
							fStack_3d4 = (float)((int)fStack_3d4 + 1);
						}
					}
				}
				iVar34 = iVar34 + -1;
			} while (iVar34 != 0);
			UStack_280.m_Center.x = fStack_3d4;
			pIVar22 = func_0x02600b74(int_TypeInfo,&UStack_280);
			pSVar55 = System_String.Format("barrel through the forearm {0}/100",pIVar22);
			if (pSVar52 == null) goto code_r0x02a81bc8;
			System_Text_StringBuilder.Append(pSVar52,pSVar55);
			pMVar32 = 0x0;
			pSVar55 = System_String.Format("{0}: {1}",this._key_5__13, pSVar52);
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_02,(bool)(bVar42 & fStack_3d4 == 1.4013e-43),pSVar55,pMVar32);
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(1,&this.__8__1);
			if (pUVar20 == null) goto code_r0x02a81bc8;
			pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__);
			Wardraft_Dev_MuzzleInsideSelfTest.Shape(pUVar21,&UStack_d0,&UStack_e0,&fStack_1b4,in_x4);
			muzzle_05.x = UStack_d0.x + (UStack_e0.x - UStack_d0.x) * 0.7;
			fVar80 = UStack_d0.y + (UStack_e0.y - UStack_d0.y) * 0.7;
			fVar74 = UStack_d0.z + (UStack_e0.z - UStack_d0.z) * 0.7;
			pUVar1 = &UnityEngine_Vector3.forwardVector;
			uVar77 = pUVar1.x;
			uVar79 = pUVar1.y;
			fVar59 = (UnityEngine_Vector3.forwardVector).z;
			UVar84 = *pUVar1;
			grip_04.x = muzzle_05.x + (float)uVar77 * -0.3;
			grip_04.y = fVar80 + (float)uVar79 * -0.3;
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar32 = 0x0;
			grip_04.z = fVar74 - fVar59 * 0.3;
			muzzle_05.y = fVar80;
			muzzle_05.z = fVar74;
			bVar9 = Wardraft_Combat_MuzzleBodyHit.Find(grip_04,muzzle_05,UVar84,0x0,0, &WStack_110);
			if (bVar9) {
				if ((this._ts_5__2 == null) || (__this_04.data == null)) goto code_r0x02a81bc8;
				fVar59 = (float)__this_04.data.pelletsPerShot;
				iVar34 = this._ts_5__2.hitsSent;
				if ((int)fVar59 < 2) {
					fVar59 = 1.4013e-45;
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = Wardraft_Combat_CombatNetwork.PredictKills;
				Wardraft_Combat_CombatNetwork.PredictKills = false;
				UVar84 = UnityEngine_Vector3.forwardVector;
				WStack_1e0.gun = 0x0;
				WStack_1e0.origin.y = 0.0;
				WStack_1e0.origin.z = 0.0;
				WStack_1e0.sequence = 0;
				WStack_1e0._18_2_ = 0;
				WStack_1e0.origin.x = 0.0;
				WStack_1e0.canDamage = false;
				WStack_1e0._33_7_ = 0;
				WStack_1e0.data = __this_04.data;
				func_0x026009b8(&WStack_1e0);
				WStack_1e0.gun = __this_04;
				func_0x026009b8((ulong)&WStack_1e0 | 8,__this_04);
				WStack_1e0.canDamage = true;
				WStack_1e0.origin.x = muzzle_05.x;
				WStack_1e0.origin.y = fVar80;
				WStack_1e0.origin.z = fVar74;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_MuzzleBodyHit.Apply(&WStack_110,(int)fVar59,UVar84,&WStack_1e0);
				Wardraft_Combat_CombatNetwork.PredictKills = bVar9;
				if (this._state_5__9 == null) goto code_r0x02a81bc8;
				Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__9,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
				if (this._ts_5__2 == null) goto code_r0x02a81bc8;
				iVar11 = this._ts_5__2.hitsSent;
				pSVar55 = this._key_5__13;
				UStack_280.m_Center.x = fVar59;
				pIVar22 = func_0x02600b74(int_TypeInfo,&UStack_280);
				if (this._ts_5__2 == null) goto code_r0x02a81bc8;
				uStack_c0 = CONCAT44(uStack_c0._4_4_,this._ts_5__2.hitsSent - iVar34);
				pIVar26 = func_0x02600b74(int_TypeInfo,&uStack_c0);
				pSVar55 = System_String.Format("{0}: {1} bullet(s)/pellet(s) per shot = {2} hit messages",pSVar55,pIVar22,pIVar26);
				Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_02,(float)(iVar11 - iVar34) == fVar59,pSVar55,pIVar26);
			}
			else {
				pSVar55 = System_String.Concat(this._key_5__13,": pellet test spot not found");
				Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_02,false,pSVar55,pMVar32);
			}
			if (this.right == null) goto code_r0x02a81bc8;
			Wardraft_Interaction_HandGrabber.DropHeld(this.right);
			if (this.net == null) goto code_r0x02a81bc8;
			Wardraft_Network_Items_ItemNetwork.Despawn(this.net,this._g_5__14);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 5;
			goto code_r0x02a81b80;
		case 5:
			this.__1__state = -1;
			if (__this_02 == null) goto code_r0x02a81bc8;
			pSVar52 = __this_02.report;
			pSVar18 = func_0x02600adc(object___TypeInfo,5);
			pSVar55 = this._key_5__13;
			if (pSVar18 == null) goto code_r0x02a81bc8;
			if ((pSVar55 != null) && (lVar19 = func_0x02600b70(pSVar55,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((int)pSVar18.Length == 0) goto code_r0x02a81bcc;
			pSVar18[0] = pSVar55;
			func_0x026009b8(pSVar18.m_Items,pSVar55);
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(0,&this.__8__1);
			if ((pUVar20 == null) || (pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__), pUVar21 == null)) goto code_r0x02a81bc8;
			bVar9 = UnityEngine_Collider.get_enabled(pUVar21);
			uStack_c0 = CONCAT71(uStack_c0._1_7_,bVar9);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 2) goto code_r0x02a81bcc;
			pSVar18[1] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 1,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			UStack_280.m_Center.x = (float)this._state_5__9._Health_k__BackingField;
			pIVar22 = func_0x02600b74(int_TypeInfo,&UStack_280);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 3) goto code_r0x02a81bcc;
			pSVar18[2] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 2,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			uStack_2c0 = CONCAT71(uStack_2c0._1_7_,this._state_5__9._IsDead_k__BackingField);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&uStack_2c0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 4) goto code_r0x02a81bcc;
			pSVar18[3] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			uStack_2d0 = CONCAT71(uStack_2d0._1_7_,this._state_5__9._PredictedDead_k__BackingField);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&uStack_2d0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 5) goto code_r0x02a81bcc;
			pSVar18[4] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar22);
			pSVar55 = System_String.Format("    (after {0}: other player's head collider enabled {1}, HP {2}, dead {3}, predicted {4})",pSVar18);
			if (pSVar52 == null) goto code_r0x02a81bc8;
			System_Text_StringBuilder.AppendLine(pSVar52,pSVar55);
			this._g_5__14 = 0x0;
			func_0x026009b8(&this._g_5__14,0);
			this._key_5__13 = 0x0;
			func_0x026009b8(&this._key_5__13,0);
			uVar33 = this.__7__wrap11 + 1;
			this.__7__wrap11 = uVar33;
		code_r0x02a7f6dc:
			pSVar41 = this.__7__wrap10;
			if (pSVar41 == null) goto code_r0x02a81bc8;
			uVar53 = (uint)pSVar41.Length;
			if ((int)uVar33 < (int)uVar53) {
				if (uVar53 <= uVar33) goto code_r0x02a81bcc;
				ppSVar49 = &this._key_5__13;
				*ppSVar49 = pSVar41[(int)uVar33];
				func_0x026009b8(ppSVar49);
				if (this.right == null) goto code_r0x02a81bc8;
				__this_03 = this.net;
				pSVar55 = *ppSVar49;
				pUVar23 = UnityEngine_Component.get_transform(this.right);
				if (pUVar23 == null) goto code_r0x02a81bc8;
				UVar84 = UnityEngine_Transform.get_position(pUVar23);
				if ((this.right == null) || (pUVar23 = UnityEngine_Component.get_transform(this.right), pUVar23 == null)) goto code_r0x02a81bc8;
				UVar86 = UnityEngine_Transform.get_rotation(pUVar23);
				UStack_280.m_Center.z = 0.0;
				UStack_280.m_Extents.x = 0.0;
				UStack_280.m_Extents.y = 0.0;
				UStack_280.m_Extents.z = 0.0;
				UStack_280.m_Center.x = 0.0;
				UStack_280.m_Center.y = 0.0;
				uStack_b8 = 0;
				uStack_c0 = 0;
				uStack_b1 = 0;
				uStack_b0 = 0;
				if (__this_03 == null) goto code_r0x02a81bc8;
				WStack_2b0.insertMag = 0x0;
				WStack_2b0.holdStill = false;
				WStack_2b0._1_3_ = 0;
				WStack_2b0.tag = 0;
				WStack_2b0.chambered = false;
				WStack_2b0._17_3_ = 0;
				WStack_2b0.rounds = 0;
				WStack_2b0.exactPose = true;
				WStack_2b0.grabWith._1_7_ = 0;
				WStack_2b0._25_8_ = 0;
				WStack_2b0.reserve._0_1_ = 0;
				WStack_2b0._41_7_ = 0;
				pWVar24 = Wardraft_Network_Items_ItemNetwork.Spawn(__this_03,pSVar55,UVar84,UVar86,&WStack_2b0);
				ppWVar45 = &this._g_5__14;
				*ppWVar45 = pWVar24;
				func_0x026009b8(ppWVar45,pWVar24);
				if ((*ppWVar45 == null) || (this.right == null)) goto code_r0x02a81bc8;
				Wardraft_Interaction_HandGrabber.ForceGrab(this.right, (*ppWVar45)._Grabbable_k__BackingField);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar34 = 4;
				break;
			}
			this.__7__wrap10 = 0x0;
			func_0x026009b8(&this.__7__wrap10,0);
			pMVar32 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
			if ((this._ts_5__2 == null) || (pSVar25 = this._ts_5__2.peers, pSVar25 == null)) {
		code_r0x02a81bc8:
				ThrowNullReferenceException();
			}
			pWVar31 = this._victimNet_5__5;
			pWVar36 = pSVar25._items;
			pSVar25._version = pSVar25._version + 1;
			if (pWVar36 == null) goto code_r0x02a81bc8;
			uVar33 = pSVar25._size;
			if (uVar33 < (uint)pWVar36.Length) {
				pSVar25._size = uVar33 + 1;
				pWVar36[(int)uVar33] = pWVar31;
				func_0x026009b8(pWVar36.m_Items + (int)uVar33);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar25,pWVar31, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar32 + 0x20) + 0xc0) + 0x70));
			}
			pMVar32 = Method_System_Collections_Generic_List<CombatNetwork>_Add__;
			if ((this._tv_5__3 == null) || (pSVar25 = this._tv_5__3.peers, pSVar25 == null)) goto code_r0x02a81bc8;
			pWVar31 = this._shooterNet_5__4;
			pWVar36 = pSVar25._items;
			pSVar25._version = pSVar25._version + 1;
			if (pWVar36 == null) goto code_r0x02a81bc8;
			uVar33 = pSVar25._size;
			if (uVar33 < (uint)pWVar36.Length) {
				pSVar25._size = uVar33 + 1;
				pWVar36[(int)uVar33] = pWVar31;
				func_0x026009b8(pWVar36.m_Items + (int)uVar33);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar25,pWVar31, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar32 + 0x20) + 0xc0) + 0x70));
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = &this.__8__1;
			bVar9 = Wardraft_Combat_CombatNetwork.PredictKills;
			Wardraft_Combat_CombatNetwork.PredictKills = false;
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(1,pWVar2);
			if (pUVar20 == null) goto code_r0x02a81bc8;
			pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__);
			Wardraft_Dev_MuzzleInsideSelfTest.Shape(pUVar21,&UStack_1f0,&UStack_200,&fStack_1b4,in_x4);
			fVar74 = UStack_1f0.z;
			uVar8 = UStack_1f0._0_8_;
			fVar80 = UStack_200.z;
			uVar30 = UStack_200._0_8_;
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			iVar34 = this._victimNet_5__5._LocalHealth_k__BackingField;
			pSVar18 = func_0x02600adc(object___TypeInfo,6);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,this._state_5__9._Health_k__BackingField);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_c0);
			if (pSVar18 == null) goto code_r0x02a81bc8;
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((int)pSVar18.Length == 0) goto code_r0x02a81bcc;
			pSVar18[0] = pIVar22;
			func_0x026009b8(pSVar18.m_Items,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			iVar11 = Wardraft_Combat_PlayerCombatState.get_PredictedHealth(this._state_5__9);
			uStack_2c0 = CONCAT44(uStack_2c0._4_4_,iVar11);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_2c0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 2) goto code_r0x02a81bcc;
			pSVar18[1] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 1,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_2e4[0] = this._state_5__9._IsDead_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_2e4);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 3) goto code_r0x02a81bcc;
			pSVar18[2] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 2,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_2e8[0] = Wardraft_Combat_PlayerCombatState.get_IsProtected(this._state_5__9);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_2e8);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 4) goto code_r0x02a81bcc;
			pSVar18[3] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_2ec[0] = this._state_5__9._PredictedDead_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_2ec);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0))
			{
		code_r0x02a81bd0:
				uVar30 = func_0x02600cac();
				FUN_02600b5c(uVar30,0);
			}
			if ((uint)pSVar18.Length < 5) {
		code_r0x02a81bcc:
				ThrowIndexOutOfRangeException();
			}
			pSVar18[4] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar22);
			auStack_2f0[0] = Wardraft_Combat_CombatNetwork.PredictKills;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_2f0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 6) goto code_r0x02a81bcc;
			fVar59 = (float)uVar8;
			fVar64 = SUB84(uVar8,4);
			fVar59 = fVar59 + ((float)uVar30 - fVar59) * 0.6;
			fVar64 = fVar64 + (SUB84(uVar30,4) - fVar64) * 0.6;
			pSVar18[5] = pIVar22;
			fVar74 = fVar74 + (fVar80 - fVar74) * 0.6;
			func_0x026009b8(pSVar18.m_Items + 5,pIVar22);
			pSVar55 = System_String.Format("copy before: HP {0} predicted HP {1} dead {2} protected {3} predictedDead {4} PredictKills {5}",pSVar18);
			pUVar1 = &UnityEngine_Vector3.forwardVector;
			uVar76 = pUVar1.x;
			uVar78 = pUVar1.y;
			fVar80 = (UnityEngine_Vector3.forwardVector).z;
			UVar84 = *pUVar1;
			grip_00.x = fVar59 + (float)uVar76 * -0.3;
			grip_00.y = fVar64 + (float)uVar78 * -0.3;
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			grip_00.z = fVar74 - fVar80 * 0.3;
			muzzle_03.y = fVar64;
			muzzle_03.x = fVar59;
			muzzle_03.z = fVar74;
			Wardraft_Combat_MuzzleBodyHit.Find(grip_00,muzzle_03,UVar84,0x0,0,&WStack_230);
			UVar84 = UnityEngine_Vector3.forwardVector;
			WStack_1e0.sequence = 0;
			WStack_1e0._18_2_ = 0;
			WStack_1e0.origin.x = 0.0;
			WStack_1e0.gun = 0x0;
			WStack_1e0.canDamage = false;
			WStack_1e0._33_7_ = 0;
			WStack_1e0.origin.y = 0.0;
			WStack_1e0.origin.z = 0.0;
			WStack_1e0.data = this._glock_5__10;
			func_0x026009b8(&WStack_1e0);
			pMVar32 = 0x0;
			WStack_1e0.canDamage = true;
			WStack_1e0.origin.x = fVar59;
			WStack_1e0.origin.y = fVar64;
			WStack_1e0.origin.z = fVar74;
			Wardraft_Combat_MuzzleBodyHit.Apply(&WStack_230,1,UVar84,&WStack_1e0);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			iVar11 = this._victimNet_5__5._LocalHealth_k__BackingField;
			pSVar18 = func_0x02600adc(object___TypeInfo,7);
			uStack_2d0 = CONCAT44(uStack_2d0._4_4_,iVar34);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_2d0);
			if (pSVar18 == null) goto code_r0x02a81bc8;
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((int)pSVar18.Length == 0) goto code_r0x02a81bcc;
			pSVar18[0] = pIVar22;
			func_0x026009b8(pSVar18.m_Items,pIVar22);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			uStack_2e0 = CONCAT44(uStack_2e0._4_4_,this._victimNet_5__5._LocalHealth_k__BackingField);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_2e0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 2) goto code_r0x02a81bcc;
			pSVar18[1] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 1,pIVar22);
			if ((pSVar55 != null) && (lVar19 = func_0x02600b70(pSVar55,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 3) goto code_r0x02a81bcc;
			pSVar18[2] = pSVar55;
			func_0x026009b8(pSVar18.m_Items + 2,pSVar55);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_2f4[0] = Wardraft_Combat_PlayerCombatState.get_ModelShown(this._state_5__9);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_2f4);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 4) goto code_r0x02a81bcc;
			pSVar18[3] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_2f8[0] = this._state_5__9._IsDead_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_2f8);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 5) goto code_r0x02a81bcc;
			pSVar18[4] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_2fc[0] = this._state_5__9._PredictedDead_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_2fc);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 6) goto code_r0x02a81bcc;
			pSVar18[5] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 5,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			iStack_300 = this._state_5__9._Health_k__BackingField;
			pIVar22 = func_0x02600b74(int_TypeInfo,&iStack_300);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 7) goto code_r0x02a81bcc;
			pSVar18[6] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 6,pIVar22);
			pSVar55 = System_String.Format("the other player takes the hit over the network: HP {0} → {1} ({2}; shooter's copy after: shown {3} dead {4} predicted {5} HP {6})",pSVar18);
			if (__this_02 == null) goto code_r0x02a81bc8;
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_02,iVar11 < iVar34,pSVar55,pMVar32);
			pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(0,pWVar2);
			if (pUVar20 == null) goto code_r0x02a81bc8;
			pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__);
			pSVar18 = func_0x02600adc(object___TypeInfo,0xd);
			if (pUVar21 == null) goto code_r0x02a81bc8;
			auStack_304[0] = UnityEngine_Collider.get_enabled(pUVar21);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_304);
			if (pSVar18 == null) goto code_r0x02a81bc8;
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((int)pSVar18.Length == 0) goto code_r0x02a81bcc;
			pSVar18[0] = pIVar22;
			func_0x026009b8(pSVar18.m_Items,pIVar22);
			pUVar27 = UnityEngine_Component.get_gameObject(pUVar21);
			if (pUVar27 == null) goto code_r0x02a81bc8;
			auStack_308[0] = UnityEngine_GameObject.get_activeInHierarchy(pUVar27);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_308);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 2) goto code_r0x02a81bcc;
			pSVar18[1] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 1,pIVar22);
			pUVar27 = UnityEngine_Component.get_gameObject(pUVar21);
			if (pUVar27 == null) goto code_r0x02a81bc8;
			iStack_30c = UnityEngine_GameObject.get_layer(pUVar27);
			pIVar22 = func_0x02600b74(int_TypeInfo,&iStack_30c);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 3) goto code_r0x02a81bcc;
			pSVar18[2] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 2,pIVar22);
			__this_00 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(0,pWVar2);
			if (__this_00 == null) goto code_r0x02a81bc8;
			auStack_310[0] = UnityEngine_Behaviour.get_isActiveAndEnabled(__this_00);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_310);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 4) goto code_r0x02a81bcc;
			pSVar18[3] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar22);
			pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(1,pWVar2);
			if ((pUVar20 == null) || (__this_01 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__), __this_01 == null)) goto code_r0x02a81bc8;
			auStack_314[0] = UnityEngine_Collider.get_enabled(__this_01);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_314);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 5) goto code_r0x02a81bcc;
			pSVar18[4] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar22);
			if ((this._state_5__9 == null) || (pWVar39 = this._state_5__9.hitboxes, pWVar39 == null)) goto code_r0x02a81bc8;
			auStack_318[0] = pWVar39._Enabled_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_318);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 6) goto code_r0x02a81bcc;
			pSVar18[5] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 5,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_31c[0] = this._state_5__9._Spectator_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_31c);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 7) goto code_r0x02a81bcc;
			pSVar18[6] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 6,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_320[0] = Wardraft_Combat_PlayerCombatState.get_IsProtected(this._state_5__9);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_320);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 8) goto code_r0x02a81bcc;
			pSVar18[7] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 7,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_324[0] = Wardraft_Combat_PlayerCombatState.get_ModelShown(this._state_5__9);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_324);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 9) goto code_r0x02a81bcc;
			pSVar18[8] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 8,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_328[0] = this._state_5__9._IsDead_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_328);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 10) goto code_r0x02a81bcc;
			pSVar18[9] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 9,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_32c[0] = this._state_5__9._PredictedDead_k__BackingField;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_32c);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 0xb) goto code_r0x02a81bcc;
			pSVar18[10] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 10,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			iStack_330 = this._state_5__9._Health_k__BackingField;
			pIVar22 = func_0x02600b74(int_TypeInfo,&iStack_330);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 0xc) goto code_r0x02a81bcc;
			pSVar18[0xb] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 0xb,pIVar22);
			if (this._state_5__9 == null) goto code_r0x02a81bc8;
			auStack_334[0] = this._state_5__9.revealPending;
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_334);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 0xd) goto code_r0x02a81bcc;
			pSVar18[0xc] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 0xc,pIVar22);
			pSVar55 = System_String.Format("head collider enabled {0} active {1} layer {2} hitbox enabled {3}, chest collider enabled {4}, hitboxes.Enabled {5}, spectator {6}, protected {7}, model shown {8}, copy dead {9} predicted {10} copy HP {11} revealPending {12}",pSVar18);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			UnityEngine_Physics.SyncTransforms();
			UnityEngine_Collider.get_bounds(&UStack_280,pUVar21);
			fVar59 = UStack_280.m_Center.z;
			fVar74 = UStack_280.m_Center.y;
			fVar80 = UStack_280.m_Center.x;
			pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar66 = (pUVar40.forwardVector).x;
			uVar69 = (pUVar40.forwardVector).y;
			fVar64 = (pUVar40.forwardVector).z;
			grip_01.y = fVar74 + (float)uVar69 * -0.3;
			grip_01.x = fVar80 + (float)uVar66 * -0.3;
			UnityEngine_Collider.get_bounds(&UStack_280,pUVar21);
			muzzle.y = UStack_280.m_Center.y;
			muzzle.x = UStack_280.m_Center.x;
			muzzle.z = UStack_280.m_Center.z;
			grip_01.z = fVar59 + fVar64 * -0.3;
			auStack_338[0] = Wardraft_Combat_MuzzleBodyHit.Find(grip_01,muzzle,UnityEngine_Vector3.forwardVector, 0x0,0,&WStack_260);
			pIVar22 = func_0x02600b74(bool_TypeInfo,auStack_338);
			pSVar28 = System_String.Format(", Find after a sync in the SAME frame {0}",pIVar22);
			pSVar55 = System_String.Concat(pSVar55,pSVar28);
			pUVar20 =  Wardraft_Dev_MuzzleInsideSelfTest.<OtherPlayer>g__Box_26_0(0,pWVar2);
			if ((pUVar20 == null) || (pUVar21 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__), pUVar21 == null)) goto code_r0x02a81bc8;
			UnityEngine_Collider.get_bounds(&UStack_280,pUVar21);
			fVar59 = UStack_280.m_Center.z;
			fVar74 = UStack_280.m_Center.y;
			fVar80 = UStack_280.m_Center.x;
			pWVar31 = this._victimNet_5__5;
			if ((pWVar31 == null) || (this._ts_5__2 == null)) goto code_r0x02a81bc8;
			muzzle_00.y = UStack_280.m_Center.y;
			muzzle_00.x = UStack_280.m_Center.x;
			muzzle_00.z = UStack_280.m_Center.z;
			iVar34 = pWVar31._BulletHitsReceived_k__BackingField;
			iVar11 = pWVar31._HitsRejected_k__BackingField;
			iVar50 = this._ts_5__2.hitsSent;
			iVar4 = pWVar31._LocalHealth_k__BackingField;
			pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
			grip_02.x = fVar80 - (pUVar40.forwardVector).x * 0.3;
			grip_02.y = fVar74 - (pUVar40.forwardVector).y * 0.3;
			grip_02.z = fVar59 - (pUVar40.forwardVector).z * 0.3;
			bVar10 = Wardraft_Combat_MuzzleBodyHit.Find(grip_02,muzzle_00,pUVar40.forwardVector, 0x0,0,&WStack_230);
			UVar84 = UnityEngine_Vector3.forwardVector;
			WStack_1e0.sequence = 0;
			WStack_1e0._18_2_ = 0;
			WStack_1e0.origin.x = 0.0;
			WStack_1e0.gun = 0x0;
			WStack_1e0.canDamage = false;
			WStack_1e0._33_7_ = 0;
			WStack_1e0.origin.y = 0.0;
			WStack_1e0.origin.z = 0.0;
			WStack_1e0.data = this._glock_5__10;
			func_0x026009b8(&WStack_1e0);
			pMVar32 = 0x0;
			WStack_1e0.origin.x = fVar80;
			WStack_1e0.origin.y = fVar74;
			WStack_1e0.origin.z = fVar59;
			WStack_1e0.canDamage = true;
			Wardraft_Combat_MuzzleBodyHit.Apply(&WStack_230,1,UVar84,&WStack_1e0);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			bVar5 = this._victimNet_5__5._LocalDead_k__BackingField;
			pSVar18 = func_0x02600adc(object___TypeInfo,0xb);
			UStack_280.m_Center.x = (float)CONCAT31(UStack_280.m_Center.x._1_3_,bVar10);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&UStack_280);
			if (pSVar18 == null) goto code_r0x02a81bc8;
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((int)pSVar18.Length == 0) goto code_r0x02a81bcc;
			pSVar18[0] = pIVar22;
			func_0x026009b8(pSVar18.m_Items,pIVar22);
			pWVar7 = WStack_230.hitbox;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar7,null);
			format = "muzzle inside their head: dead (found {0} zone {1} owner ok {2}; sent +{3}, victim received +{4}, rejected +{5} ({6}), HP {7} -> {8}, dead {9}; {10})";
			pSVar28 = "-";
			if (bVar10) {
				if (WStack_230.hitbox == null) goto code_r0x02a81bc8;
				UStack_280.m_Extents.y._0_1_ = (WStack_230.hitbox).zone;
				UStack_280.m_Center.x = SUB84(Wardraft_Combat_HitZone_TypeInfo,0);
				UStack_280.m_Center.y = (float)((ulong)Wardraft_Combat_HitZone_TypeInfo >> 0x20);
				UStack_280.m_Center.z = -NAN;
				UStack_280.m_Extents.x = -NAN;
				pSVar28 = System_Enum.ToString(&UStack_280);
			}
			if ((pSVar28 != null) && (lVar19 = func_0x02600b70(pSVar28,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 2) goto code_r0x02a81bcc;
			pSVar18[1] = pSVar28;
			func_0x026009b8(pSVar18.m_Items + 1,pSVar28);
			pWVar7 = WStack_230.hitbox;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (bVar10) {
				if (WStack_230.hitbox == null) goto code_r0x02a81bc8;
				bVar10 = (WStack_230.hitbox).owner == this._state_5__9;
			}
			else {
				bVar10 = false;
			}
			iStack_300 = CONCAT31(iStack_300._1_3_,bVar10);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&iStack_300);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 3) goto code_r0x02a81bcc;
			pSVar18[2] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 2,pIVar22);
			if (this._ts_5__2 == null) goto code_r0x02a81bc8;
			UStack_280.m_Center.x = (float)(this._ts_5__2.hitsSent - iVar50);
			pIVar22 = func_0x02600b74(int_TypeInfo,&UStack_280);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 4) goto code_r0x02a81bcc;
			pSVar18[3] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar22);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			uStack_c0 = CONCAT44(uStack_c0._4_4_, this._victimNet_5__5._BulletHitsReceived_k__BackingField - iVar34);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_c0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 5) goto code_r0x02a81bcc;
			pSVar18[4] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar22);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			uStack_2c0 = CONCAT44(uStack_2c0._4_4_, this._victimNet_5__5._HitsRejected_k__BackingField - iVar11);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_2c0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 6) goto code_r0x02a81bcc;
			pSVar18[5] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 5,pIVar22);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			pSVar28 = this._victimNet_5__5._LastRejectReason_k__BackingField;
			if ((pSVar28 != null) && (lVar19 = func_0x02600b70(pSVar28,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 7) goto code_r0x02a81bcc;
			pSVar18[6] = pSVar28;
			func_0x026009b8(pSVar18.m_Items + 6,pSVar28);
			uStack_2d0 = CONCAT44(uStack_2d0._4_4_,iVar4);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_2d0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 8) goto code_r0x02a81bcc;
			pSVar18[7] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 7,pIVar22);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			uStack_2e0 = CONCAT44(uStack_2e0._4_4_,this._victimNet_5__5._LocalHealth_k__BackingField);
			pIVar22 = func_0x02600b74(int_TypeInfo,&uStack_2e0);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 9) goto code_r0x02a81bcc;
			pSVar18[8] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 8,pIVar22);
			if (this._victimNet_5__5 == null) goto code_r0x02a81bc8;
			iStack_30c = CONCAT31(iStack_30c._1_3_,this._victimNet_5__5._LocalDead_k__BackingField);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&iStack_30c);
			if ((pIVar22 != null) && (lVar19 = func_0x02600b70(pIVar22,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 10) goto code_r0x02a81bcc;
			pSVar18[9] = pIVar22;
			func_0x026009b8(pSVar18.m_Items + 9,pIVar22);
			if ((pSVar55 != null) && (lVar19 = func_0x02600b70(pSVar55,(((pSVar18.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a81bd0;
			if ((uint)pSVar18.Length < 0xb) goto code_r0x02a81bcc;
			pSVar18[10] = pSVar55;
			func_0x026009b8(pSVar18.m_Items + 10,pSVar55);
			pSVar55 = System_String.Format(format,pSVar18);
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_02,bVar5 != false,pSVar55,pMVar32);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_CombatNetwork.PredictKills = bVar9;
			pUVar46 = this._holder_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar46);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 6;
			goto code_r0x02a81b80;
		case 6:
			bVar9 = false;
			this.__1__state = -1;
			goto LAB_02a81b84;
		}
		this.__1__state = iVar34;
		code_r0x02a81b80:
		bVar9 = true;
		LAB_02a81b84:
		if (*(long *)(lVar6 + 0x28) == lStack_a8) {
			return bVar9;
		}
		FUN_05699c00();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleInsideSelfTest_<OtherPlayer>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleInsideSelfTest.<RealShot>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1303
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatNetwork core; // 0x20
	public ItemNetwork net; // 0x28
	public string magKey; // 0x30
	public HandGrabber right; // 0x38
	public string key; // 0x40
	public PlayerCombatState me; // 0x48
	public int part; // 0x50
	public bool head; // 0x54
	public MuzzleInsideSelfTest <>4__this; // 0x58
	public string what; // 0x60
	private NetworkedGrabbable <g>5__2; // 0x68
	private Gun <gun>5__3; // 0x70
	private int <hp>5__4; // 0x78
	private int <wounds>5__5; // 0x7C
	private int <flesh>5__6; // 0x80
	private int <gore>5__7; // 0x84
	private int <resolved>5__8; // 0x88
	private int <suicides>5__9; // 0x8C
	private bool <inside>5__10; // 0x90
	private MuzzleBodyHit.Result <pre>5__11; // 0x98
	private float <until>5__12; // 0xC0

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
		int iVar1;
		System_String_o *format;
		undefined8 uVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		Wardraft_Combat_MatchStats_Line_o *pWVar7;
		System_String_o *pSVar8;
		Wardraft_Combat_DeathScreenSettings_o *pWVar9;
		UnityEngine_Transform_o *pUVar10;
		Wardraft_Combat_PlayerHitboxes_o *__this_00;
		System_String_o *arg1;
		System_Collections_IEnumerator_o *pSVar11;
		Wardraft_Combat_CombatSettings_o *pWVar12;
		Il2CppObject *pIVar13;
		System_Object_array *args;
		long lVar14;
		undefined8 uVar15;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		UnityEngine_Vector3_o *a;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		Wardraft_Network_Items_NetworkedGun_o *pWVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		Wardraft_Dev_MuzzleInsideSelfTest_o *__this_01;
		Wardraft_Combat_MatchStats_o *pWVar18;
		Wardraft_Network_Items_ItemNetwork_o *pWVar19;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar20;
		Wardraft_Combat_WoundMarks_o *pWVar21;
		Wardraft_Interaction_HandGrabber_o *pWVar22;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar23;
		Wardraft_Interaction_Grabbable_o *x;
		Wardraft_Combat_LocalPlayerLife_o *__this_02;
		Wardraft_Combat_PlayerCombatState_o *me;
		Wardraft_Weapons_Gun_o *pWVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o muzzleAt;
		UnityEngine_Quaternion_o UVar36;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_1e8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1d0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_1a0;
		int iStack_18c;
		bool bStack_188;
		undefined7 uStack_187;
		Wardraft_Interaction_HandGrabber_o *pWStack_180;
		int iStack_178;
		undefined4 uStack_174;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_170;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_140;
		undefined8 uStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		float fStack_104;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_100;
		UnityEngine_Vector3_o UStack_c8;
		UnityEngine_Vector3_o UStack_b8;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_a8;

		UStack_b8.z = 0.0;
		UStack_b8.x = 0.0;
		UStack_b8.y = 0.0;
		UStack_c8.z = 0.0;
		UStack_c8.x = 0.0;
		UStack_c8.y = 0.0;
		WStack_100.exactPose = false;
		WStack_100._25_7_ = 0;
		WStack_100.chambered = false;
		WStack_100._17_3_ = 0;
		WStack_100.rounds = 0;
		WStack_100.reserve = 0;
		WStack_100._44_4_ = 0;
		WStack_100.grabWith = 0x0;
		WStack_100.insertMag = 0x0;
		WStack_100.holdStill = false;
		WStack_100._1_3_ = 0;
		WStack_100.tag = 0;
		fStack_104 = 0.0;
		if (10 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		default:
			pWVar6 = this.core;
			this.__1__state = -1;
			if (pWVar6 == null) goto code_r0x02a82db0;
			if (pWVar6._LocalDead_k__BackingField != false) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar6);
			pWVar6 = this.core;
			if (pWVar6 == null) goto code_r0x02a82db0;
			if (pWVar6._LocalHealth_k__BackingField < 100) {
				Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar6,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 2;
				goto code_r0x02a82d40;
			}
			break;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			this.__1__state = -1;
			if (this.core != null) {
				this._hp_5__4 = this.core._LocalHealth_k__BackingField;
				if (this.me != null) {
					pWVar21 = this.me.wounds;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
					}
					bVar4 = UnityEngine_Object.op_Inequality(pWVar21,null);
					if (bVar4) {
						if ((this.me == null) || (pWVar21 = this.me.wounds, pWVar21 == null)) goto code_r0x02a82db0;
						iVar5 = pWVar21.count;
					}
					else {
						iVar5 = 0;
					}
					this._wounds_5__5 = iVar5;
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this._flesh_5__6 = Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField;
					this._gore_5__7 = Wardraft_Audio_GoreAudio._SelfHeadshotsPlayed_k__BackingField;
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = this.core;
					this._resolved_5__8 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField;
					if (pWVar6 != null) {
						pWVar18 = pWVar6.Stats;
						iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar6);
						if ((pWVar18 != null) && (pWVar7 = Wardraft_Combat_MatchStats.Of(pWVar18,iVar5), pWVar7 != null)) {
							this._suicides_5__9 = pWVar7.suicides;
							pWVar24 = this._gun_5__3;
							pWVar22 = this.right;
							me = this.me;
							if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = Wardraft_Dev_MuzzleInsideSelfTest.FindNow(pWVar24,pWVar22,me,&this._pre_5__11,in_x4);
							pWVar22 = this.right;
							this._inside_5__10 = bVar4;
							uVar15 = NEON_fmov(0x3f800000,4);
							SStack_140.hasValue = false;
							SStack_140._1_3_ = 0;
							SStack_140.value.grip = 0.0;
							SStack_140.value.trigger = 0.0;
							SStack_140.value.primary = false;
							SStack_140.value.secondary = false;
							SStack_140.value._10_2_ = 0;
							SStack_140.value.stick.x = 0.0;
							SStack_140.value.stick.y = 0.0;
							WStack_1a0.grip = (float)uVar15;
							WStack_1a0.trigger = (float)((ulong)uVar15 >> 0x20);
							WStack_1a0.primary = false;
							WStack_1a0.secondary = false;
							WStack_1a0._10_2_ = 0;
							WStack_1a0.stick.x = 0.0;
							WStack_1a0.stick.y = 0.0;
							System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_140,&WStack_1a0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
							if (pWVar22 != null) {
								(pWVar22._Simulated_k__BackingField).value.stick = SStack_140.value.stick;
								(pWVar22._Simulated_k__BackingField).value.trigger = SStack_140.value.trigger;
								(pWVar22._Simulated_k__BackingField).value.primary = SStack_140.value.primary;
								(pWVar22._Simulated_k__BackingField).value.secondary = SStack_140.value.secondary;
								*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = SStack_140.value._10_2_;
								(pWVar22._Simulated_k__BackingField).hasValue = SStack_140.hasValue;
								*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = SStack_140._1_3_;
								(pWVar22._Simulated_k__BackingField).value.grip = SStack_140.value.grip;
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar5 = 4;
								goto code_r0x02a82d40;
							}
						}
					}
				}
			}
			goto code_r0x02a82db0;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 5;
			goto code_r0x02a82d40;
		case 5:
			pWVar22 = this.right;
			this.__1__state = -1;
			SStack_140.hasValue = false;
			SStack_140._1_3_ = 0;
			SStack_140.value.grip = 0.0;
			SStack_140.value.trigger = 0.0;
			SStack_140.value.primary = false;
			SStack_140.value.secondary = false;
			SStack_140.value._10_2_ = 0;
			SStack_140.value.stick.x = 0.0;
			SStack_140.value.stick.y = 0.0;
			WStack_1a0.grip = 1.0;
			WStack_1a0.stick.x = 0.0;
			WStack_1a0.stick.y = 0.0;
			WStack_1a0.trigger = 0.0;
			WStack_1a0.primary = false;
			WStack_1a0.secondary = false;
			WStack_1a0._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_140,&WStack_1a0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar22 == null) goto code_r0x02a82db0;
			(pWVar22._Simulated_k__BackingField).value.stick = SStack_140.value.stick;
			(pWVar22._Simulated_k__BackingField).value.trigger = SStack_140.value.trigger;
			(pWVar22._Simulated_k__BackingField).value.primary = SStack_140.value.primary;
			(pWVar22._Simulated_k__BackingField).value.secondary = SStack_140.value.secondary;
			*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = SStack_140.value._10_2_;
			(pWVar22._Simulated_k__BackingField).hasValue = SStack_140.hasValue;
			*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = SStack_140._1_3_;
			(pWVar22._Simulated_k__BackingField).value.grip = SStack_140.value.grip;
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.25);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar5 = 6;
			goto code_r0x02a82d40;
		case 6:
			this.__1__state = -1;
			if (this.head != false) {
				pWVar12 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar12 == null) goto code_r0x02a82db0;
				fVar26 = pWVar12.fadeTime;
				pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar13,fVar26 + 0.3);
				this.__2__current = pIVar13;
				func_0x026009b8(&this.__2__current,pIVar13);
				iVar5 = 7;
				goto code_r0x02a82d40;
			}
			if (this.core == null) goto code_r0x02a82db0;
			if (this._inside_5__10 == false) {
		code_r0x02a82aec:
				bVar4 = false;
			}
			else {
				iVar5 = this._hp_5__4;
				iVar1 = this.core._LocalHealth_k__BackingField;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_MuzzleBodyHit_TypeInfo,method);
					method = extraout_x1_03;
				}
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_MuzzleBodyHit_TypeInfo,method);
					method = extraout_x1_05;
				}
				if (Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField != this._resolved_5__8 + 1) goto code_r0x02a82aec;
				if (iVar5 - iVar1 < 1) {
					bVar4 = false;
				}
				else {
					if (this.me == null) goto code_r0x02a82db0;
					pWVar21 = this.me.wounds;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar21,null);
					if (!bVar4) {
						if ((this.me == null) || (pWVar21 = this.me.wounds, pWVar21 == null)) goto code_r0x02a82db0;
						if (pWVar21.count <= this._wounds_5__5) {
							bVar4 = false;
							goto code_r0x02a82af0;
						}
					}
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = this._flesh_5__6 < Wardraft_Audio_SurfaceAudio. _FleshImpactsPlayed_k__BackingField;
				}
			}
		code_r0x02a82af0:
			args = func_0x02600adc(object___TypeInfo,4);
			if (args == null) goto code_r0x02a82db0;
			pSVar8 = this.what;
			if ((pSVar8 != null) && (lVar14 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar14 == 0)) {
		code_r0x02a82db8:
				uVar15 = func_0x02600cac();
				FUN_02600b5c(uVar15,0);
			}
			if ((int)args.Length == 0) {
		code_r0x02a82db4:
				ThrowIndexOutOfRangeException();
			}
			args[0] = pSVar8;
			func_0x026009b8(args.m_Items,pSVar8);
			SStack_140._0_4_ = this._hp_5__4;
			pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_140);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a82db8;
			if ((uint)args.Length < 2) goto code_r0x02a82db4;
			args[1] = pIVar13;
			func_0x026009b8(args.m_Items + 1,pIVar13);
			if (this.core == null) goto code_r0x02a82db0;
			WStack_1a0.grip = (float)this.core._LocalHealth_k__BackingField;
			pIVar13 = func_0x02600b74(int_TypeInfo,&WStack_1a0);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a82db8;
			if ((uint)args.Length < 3) goto code_r0x02a82db4;
			args[2] = pIVar13;
			func_0x026009b8(args.m_Items + 2,pIVar13);
			SStack_1e8._0_4_ = (this._pre_5__11).ownPart;
			pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_1e8);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a82db8;
			if ((uint)args.Length < 4) goto code_r0x02a82db4;
			args[3] = pIVar13;
			func_0x026009b8(args.m_Items + 3,pIVar13);
			pSVar8 = System_String.Format("{0}: HP {1} → {2}, wound + flesh sound (pre-check part {3})",args);
			if (__this_01 == null) goto code_r0x02a82db0;
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_01,bVar4,pSVar8,in_x3);
			if (this.right == null) goto code_r0x02a82db0;
			Wardraft_Interaction_HandGrabber.DropHeld(this.right);
			goto code_r0x02a82c70;
		case 7:
			this.__1__state = -1;
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
				method = extraout_x1_02;
			}
			__this_02 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
			if (this._inside_5__10 == false) {
		code_r0x02a82560:
				bVar4 = false;
			}
			else {
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_MuzzleBodyHit_TypeInfo,method);
				}
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField <= this._resolved_5__8) goto code_r0x02a82560;
				pWVar6 = this.core;
				if (pWVar6 == null) goto code_r0x02a82db0;
				if (pWVar6._LocalDead_k__BackingField == false) {
		code_r0x02a82d74:
					bVar4 = false;
				}
				else if (pWVar6._LocalKilledSelf_k__BackingField == false) {
					bVar4 = false;
				}
				else {
					pWVar18 = pWVar6.Stats;
					iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar6);
					if ((pWVar18 == null) || (pWVar7 = Wardraft_Combat_MatchStats.Of(pWVar18,iVar5), pWVar7 == null)) goto code_r0x02a82db0;
					if (pWVar7.suicides == this._suicides_5__9 + 1) {
						if ((Wardraft_Audio_GoreAudio. _SelfHeadshotsPlayed_k__BackingField <= this._gore_5__7) && (bVar4 = Wardraft_Arsenal_GorePackEntitlement.get_Active(), !bVar4)) goto code_r0x02a82560;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(__this_02,null);
						if (!bVar4) goto code_r0x02a82d74;
						if (__this_02 == null) goto code_r0x02a82db0;
						pSVar8 = Wardraft_Combat_LocalPlayerLife.get_DeathUiText(__this_02);
						pWVar9 = Wardraft_Combat_DeathScreenSettings.Get();
						if ((pWVar9 == null) || (pSVar8 == null)) goto code_r0x02a82db0;
						iVar5 = System_String.IndexOf(pSVar8,pWVar9.deathSelfShot,5);
						bVar4 = (bool)((byte)~(byte)((uint)iVar5 >> 0x18) >> 7);
					}
					else {
						bVar4 = false;
					}
				}
			}
			pSVar8 = this.what;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(__this_02,null);
			format = "{0}: dead, suicide, gore sound, \"{1}\" (pre-check part {2})";
			arg1 = "";
			if (bVar3) {
				if (__this_02 == null) goto code_r0x02a82db0;
				arg1 = Wardraft_Combat_LocalPlayerLife.get_DeathUiText(__this_02);
			}
			SStack_140._0_4_ = (this._pre_5__11).ownPart;
			pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_140);
			pSVar8 = System_String.Format(format,pSVar8,arg1,pIVar13);
			if (__this_01 == null) goto code_r0x02a82db0;
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_01,bVar4,pSVar8,pIVar13);
			fVar26 = UnityEngine_Time.get_time();
			pWVar12 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar12 == null) goto code_r0x02a82db0;
			this._until_5__12 = fVar26 + pWVar12.respawnDelay + 3.0;
			goto code_r0x02a82724;
		case 8:
			this.__1__state = -1;
		code_r0x02a82724:
			if (this.core == null) goto code_r0x02a82db0;
			if ((this.core._LocalDead_k__BackingField == false) || (fVar26 = UnityEngine_Time.get_time(), this._until_5__12 <= fVar26)) {
				pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar13,0.5);
				this.__2__current = pIVar13;
				func_0x026009b8(&this.__2__current,pIVar13);
				iVar5 = 9;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 8;
			}
			goto code_r0x02a82d40;
		case 9:
			this.__1__state = -1;
		code_r0x02a82c70:
			pWVar22 = this.right;
			SStack_140.hasValue = false;
			SStack_140._1_3_ = 0;
			SStack_140.value.grip = 0.0;
			SStack_140.value.trigger = 0.0;
			SStack_140.value.primary = false;
			SStack_140.value.secondary = false;
			SStack_140.value._10_2_ = 0;
			SStack_140.value.stick.x = 0.0;
			SStack_140.value.stick.y = 0.0;
			WStack_1a0.stick.x = 0.0;
			WStack_1a0.stick.y = 0.0;
			WStack_1a0.grip = 1.0;
			WStack_1a0.trigger = 0.0;
			WStack_1a0.primary = false;
			WStack_1a0.secondary = false;
			WStack_1a0._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_140,&WStack_1a0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar22 == null) goto code_r0x02a82db0;
			(pWVar22._Simulated_k__BackingField).value.stick = SStack_140.value.stick;
			(pWVar22._Simulated_k__BackingField).value.trigger = SStack_140.value.trigger;
			(pWVar22._Simulated_k__BackingField).value.primary = SStack_140.value.primary;
			(pWVar22._Simulated_k__BackingField).value.secondary = SStack_140.value.secondary;
			*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = SStack_140.value._10_2_;
			(pWVar22._Simulated_k__BackingField).hasValue = SStack_140.hasValue;
			*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = SStack_140._1_3_;
			(pWVar22._Simulated_k__BackingField).value.grip = SStack_140.value.grip;
			pWVar23 = this._g_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar23,null);
			if (bVar4) {
				if (this._g_5__2 == null) goto code_r0x02a82db0;
				x = this._g_5__2._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar4) {
					if (this.net == null) goto code_r0x02a82db0;
					Wardraft_Network_Items_ItemNetwork.Despawn(this.net,this._g_5__2);
				}
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 10;
			goto code_r0x02a82d40;
		case 10:
			this.__1__state = -1;
			return false;
		}
		if (this.right != null) {
			pWVar19 = this.net;
			pSVar8 = this.magKey;
			pUVar10 = UnityEngine_Component.get_transform(this.right);
			if (pUVar10 != null) {
				UVar35 = UnityEngine_Transform.get_position(pUVar10);
				if ((this.right != null) && (pUVar10 = UnityEngine_Component.get_transform(this.right), pUVar10 != null)) {
					UVar36 = UnityEngine_Transform.get_rotation(pUVar10);
					WStack_100.reserve = 0;
					WStack_100._44_4_ = 0;
					WStack_100.grabWith = 0x0;
					WStack_100.insertMag = 0x0;
					WStack_100.holdStill = false;
					WStack_100._1_3_ = 0;
					WStack_100.tag = 0;
					WStack_100.exactPose = true;
					WStack_100._25_7_ = 0;
					WStack_100.chambered = false;
					WStack_100._17_3_ = 0;
					WStack_100.rounds = -1;
					SStack_140.value.trigger = 0.0;
					SStack_140.value.primary = false;
					SStack_140.value.secondary = false;
					SStack_140.value._10_2_ = 0;
					SStack_140.hasValue = false;
					SStack_140._1_3_ = 0;
					SStack_140.value.grip = 0.0;
					uStack_128 = 1;
					SStack_140.value.stick.x = 0.0;
					SStack_140.value.stick.y = -NAN;
					uStack_118 = 0;
					uStack_120 = 0;
					if (pWVar19 != null) {
						WStack_170.insertMag = 0x0;
						WStack_170.holdStill = false;
						WStack_170._1_3_ = 0;
						WStack_170.tag = 0;
						WStack_170.exactPose = true;
						WStack_170._25_7_ = 0;
						WStack_170.chambered = false;
						WStack_170._17_3_ = 0;
						WStack_170.rounds = -1;
						WStack_170.reserve = 0;
						WStack_170._44_4_ = 0;
						WStack_170.grabWith = 0x0;
						pWVar23 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar19,pSVar8,UVar35,UVar36,&WStack_170);
						if (this.right != null) {
							pWVar19 = this.net;
							pSVar8 = this.key;
							pUVar10 = UnityEngine_Component.get_transform(this.right);
							if (pUVar10 != null) {
								UVar35 = UnityEngine_Transform.get_position(pUVar10);
								if ((this.right != null) && (pUVar10 = UnityEngine_Component.get_transform(this.right), pUVar10 != null)) {
									UVar36 = UnityEngine_Transform.get_rotation(pUVar10);
									WStack_100.holdStill = false;
									WStack_100._1_3_ = 0;
									WStack_100.tag = 0;
									WStack_100.chambered = false;
									WStack_100._17_3_ = 0;
									WStack_100.rounds = 0;
									WStack_100.reserve = 0;
									WStack_100._44_4_ = 0;
									WStack_100.grabWith = 0x0;
									WStack_100.exactPose = true;
									WStack_100._25_7_ = 0;
									WStack_100.insertMag = pWVar23;
									func_0x026009b8((ulong)&WStack_100 | 8,pWVar23);
									uVar15 = WStack_100._16_8_;
									WStack_100.chambered = true;
									WStack_1a0._8_4_ = SUB84(WStack_100.insertMag,0);
									WStack_1a0.stick.x = (float)((ulong)WStack_100.insertMag >> 0x20);
									WStack_1a0.grip = WStack_100._0_4_;
									WStack_1a0.trigger = WStack_100.tag;
									bStack_188 = WStack_100.exactPose;
									uStack_187 = WStack_100._25_7_;
									WStack_1a0.stick.y = WStack_100._16_4_;
									iStack_18c = SUB84(uVar15,4);
									iStack_178 = WStack_100.reserve;
									uStack_174 = WStack_100._44_4_;
									pWStack_180 = WStack_100.grabWith;
									if (pWVar19 != null) {
										WStack_1d0.insertMag = WStack_100.insertMag;
										WStack_1d0.holdStill = WStack_100.holdStill;
										WStack_1d0._1_3_ = WStack_100._1_3_;
										WStack_1d0.tag = WStack_100.tag;
										WStack_1d0.rounds = iStack_18c;
										WStack_1d0._16_4_ = WStack_1a0.stick.y;
										WStack_1d0.exactPose = WStack_100.exactPose;
										WStack_1d0._25_7_ = WStack_100._25_7_;
										WStack_1d0.reserve = WStack_100.reserve;
										WStack_1d0._44_4_ = WStack_100._44_4_;
										WStack_1d0.grabWith = WStack_100.grabWith;
										pWVar23 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar19,pSVar8,UVar35,UVar36,&WStack_1d0);
										ppWVar20 = &this._g_5__2;
										*ppWVar20 = pWVar23;
										func_0x026009b8(ppWVar20,pWVar23);
										if ((*ppWVar20 != null) && (this.right != null)) {
											Wardraft_Interaction_HandGrabber.ForceGrab(this.right,  (*ppWVar20)._Grabbable_k__BackingField);
											pWVar22 = this.right;
											SStack_1e8.hasValue = false;
											SStack_1e8._1_3_ = 0;
											SStack_1e8.value.grip = 0.0;
											SStack_1e8.value.trigger = 0.0;
											SStack_1e8.value.primary = false;
											SStack_1e8.value.secondary = false;
											SStack_1e8.value._10_2_ = 0;
											SStack_1e8.value.stick.x = 0.0;
											SStack_1e8.value.stick.y = 0.0;
											WStack_a8.grip = 1.0;
											WStack_a8.stick.x = 0.0;
											WStack_a8.stick.y = 0.0;
											WStack_a8.trigger = 0.0;
											WStack_a8.primary = false;
											WStack_a8.secondary = false;
											WStack_a8._10_2_ = 0;
											System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1e8,&WStack_a8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
											if (pWVar22 != null) {
												(pWVar22._Simulated_k__BackingField).value.stick = SStack_1e8.value.stick;
												(pWVar22._Simulated_k__BackingField).value.trigger = SStack_1e8.value.trigger;
												(pWVar22._Simulated_k__BackingField).value.primary = SStack_1e8.value.primary;
												(pWVar22._Simulated_k__BackingField).value.secondary = SStack_1e8.value.secondary;
												*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = SStack_1e8.value._10_2_;
												(pWVar22._Simulated_k__BackingField).hasValue = SStack_1e8.hasValue;
												*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = SStack_1e8._1_3_;
												(pWVar22._Simulated_k__BackingField).value.grip = SStack_1e8.value.grip;
												if ((*ppWVar20 != null) && (pWVar16 = (*ppWVar20)._Gun_k__BackingField, pWVar16 != null)) {
													this._gun_5__3 = pWVar16.gun;
													func_0x026009b8(&this._gun_5__3);
													if ((this.me != null) && (__this_00 = this.me.hitboxes, __this_00 != null)) {
														a = &UStack_b8;
														Wardraft_Combat_PlayerHitboxes.GetPart(__this_00,this.part,a,&UStack_c8,&fStack_104);
														fVar29 = UStack_b8.z;
														uVar2 = UStack_b8._0_8_;
														fVar33 = UStack_c8.z;
														uVar15 = UStack_c8._0_8_;
														fVar26 = 0.8;
														if (this.part != 1) {
															fVar26 = 0.5;
														}
														pUVar10 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__, a);
														if (pUVar10 != null) {
															fVar34 = (float)uVar2;
															fVar27 = SUB84(uVar2,4);
															muzzleAt.x = fVar34 + ((float)uVar15 - fVar34) * fVar26;
															fVar27 = fVar27 + (SUB84(uVar15,4) - fVar27) * fVar26;
															UVar35 = UnityEngine_Transform.get_position(pUVar10);
															fVar29 = fVar29 + (fVar33 - fVar29) * fVar26;
															pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
															fVar34 = (pUVar17.upVector).x;
															fVar33 = (pUVar17.upVector).y;
															fVar26 = (pUVar17.upVector).z;
															fVar25 = fVar26 * fVar26 + fVar34 * fVar34 + fVar33 * fVar33;
															fVar30 = muzzleAt.x - UVar35.x;
															fVar31 = fVar27 - UVar35.y;
															fVar32 = fVar29 - UVar35.z;
															if (UnityEngine_Mathf.Epsilon <= fVar25) {
																fVar28 = fVar32 * fVar26 + fVar30 * fVar34 + fVar31 * fVar33;
																fVar30 = fVar30 - (fVar34 * fVar28) / fVar25;
																fVar31 = fVar31 - (fVar33 * fVar28) / fVar25;
																fVar32 = fVar32 - (fVar26 * fVar28) / fVar25;
															}
															if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															fVar26 = SQRT(fVar32 * fVar32 + fVar30 * fVar30 + fVar31 * fVar31);
															if (fVar26 <= 1e-05) {
																pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
																fVar30 = (pUVar17.zeroVector).x;
																fVar31 = (pUVar17.zeroVector).y;
																fVar32 = (pUVar17.zeroVector).z;
															}
															else {
																fVar30 = fVar30 / fVar26;
																fVar31 = fVar31 / fVar26;
																fVar32 = fVar32 / fVar26;
															}
															if (fVar30 * fVar30 + fVar31 * fVar31 + fVar32 * fVar32 < 0.01) {
																pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
																fVar30 = (pUVar17.forwardVector).x;
																fVar31 = (pUVar17.forwardVector).y;
																fVar32 = (pUVar17.forwardVector).z;
															}
															pWVar22 = this.right;
															pWVar24 = this._gun_5__3;
															if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															muzzleAt.y = fVar27;
															muzzleAt.z = fVar29;
															UVar35.y = fVar31;
															UVar35.x = fVar30;
															UVar35.z = fVar32;
															pSVar11 = Wardraft_Dev_MuzzleInsideSelfTest.Aim(pWVar22,pWVar24,muzzleAt,UVar35,a);
															this.__2__current = pSVar11;
															func_0x026009b8(&this.__2__current,pSVar11);
															iVar5 = 3;
		code_r0x02a82d40:
															this.__1__state = iVar5;
															return true;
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
		code_r0x02a82db0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleInsideSelfTest_<RealShot>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class MuzzleInsideSelfTest.<Test>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1304
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MuzzleInsideSelfTest <>4__this; // 0x20
	private CombatNetwork <core>5__2; // 0x28
	private PlayerCombatState <me>5__3; // 0x30
	private Transform <head>5__4; // 0x38
	private HandGrabber <left>5__5; // 0x40
	private HandGrabber <right>5__6; // 0x48
	private ItemNetwork <net>5__7; // 0x50
	private Transform <cam>5__8; // 0x58
	private Vector3 <fwd>5__9; // 0x60
	private Vector3 <rt>5__10; // 0x6C
	private string[] <>7__wrap10; // 0x78
	private int <>7__wrap11; // 0x80
	private string <key>5__13; // 0x88
	private NetworkedGrabbable <g>5__14; // 0x90
	private Gun <gun>5__15; // 0x98
	private int <bad>5__16; // 0xA0
	private int <n>5__17; // 0xA4
	private string <what>5__18; // 0xA8
	[TupleElementNames(new[] { "pos", "aim" })]
	private ValueTuple<Vector3, Vector3>[] <poses>5__19; // 0xB0
	private float <reach>5__20; // 0xB8
	private IHandInteractable <support>5__21; // 0xC0
	[TupleElementNames(new[] { "pos", "aim" })]
	private ValueTuple<Vector3, Vector3>[] <>7__wrap21; // 0xC8
	private int <>7__wrap22; // 0xD0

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
		uint uVar2;
		long lVar3;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector2_o UVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		System_Collections_IEnumerator_o *pSVar9;
		UnityEngine_Transform_o *pUVar10;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar11;
		System_ValueTuple_Vector3__Vector3__array *pSVar12;
		Wardraft_Dev_MuzzleInsideSelfTest_c *pWVar13;
		UnityEngine_Transform_o *pUVar14;
		Wardraft_Combat_PlayerHitboxes_o *pWVar15;
		Il2CppObject *arg1;
		System_Random_o *pSVar16;
		System_Object_array *args;
		long lVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *in_x2;
		Wardraft_Combat_PlayerCombatState_o *pWVar18;
		MethodInfo *pMVar19;
		Wardraft_Combat_PlayerCombatState_o *in_x3;
		Wardraft_Combat_MuzzleBodyHit_Result_o *res;
		MethodInfo *in_x4;
		Wardraft_Dev_MuzzleInsideSelfTest_StaticFields *pWVar20;
		Wardraft_Network_Items_NetworkedGun_o *pWVar21;
		long lVar22;
		System_Single_array *pSVar23;
		UnityEngine_Vector3_StaticFields *pUVar24;
		Wardraft_Interaction_Grabbable_o *pWVar25;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar26;
		System_String_array *pSVar27;
		byte bVar28;
		System_Text_StringBuilder_o *pSVar29;
		System_String_array **ppSVar30;
		Wardraft_Dev_MuzzleInsideSelfTest_o *__this_01;
		int iVar31;
		System_String_o **ppSVar32;
		System_String_o **ppSVar33;
		Wardraft_Interaction_HandGrabber_o *pWVar34;
		Wardraft_Network_Items_ItemNetwork_o *pWVar35;
		Wardraft_Weapons_Gun_o **ppWVar36;
		System_ValueTuple_Vector3__Vector3__array **ppSVar37;
		Wardraft_Weapons_Gun_o *pWVar38;
		uint uVar39;
		int iVar40;
		System_String_o *pSVar41;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar42;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar43;
		Wardraft_Interaction_IHandInteractable_o **ppWVar44;
		int iVar45;
		Wardraft_Weapons_GunSlide_o *pWVar46;
		UnityEngine_Transform_o **ppUVar47;
		System_String_o *pSVar48;
		Wardraft_Combat_PlayerCombatState_o **ppWVar49;
		System_String_o *arg1_00;
		int iVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		float fVar55;
		undefined8 uVar56;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined8 uVar57;
		double dVar58;
		undefined4 uVar61;
		undefined4 uVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		float fVar65;
		undefined4 uVar66;
		undefined4 uVar69;
		undefined4 uVar70;
		undefined8 uVar67;
		undefined8 uVar68;
		undefined4 uVar71;
		undefined4 uVar72;
		undefined4 uVar73;
		undefined4 uVar74;
		undefined4 uVar75;
		undefined4 uVar76;
		undefined4 uVar78;
		undefined4 uVar79;
		undefined4 uVar80;
		undefined4 uVar81;
		undefined4 uVar82;
		undefined8 uVar77;
		undefined4 uVar83;
		undefined4 uVar84;
		undefined4 uVar89;
		ulong uVar85;
		ulong uVar86;
		ulong uVar87;
		undefined4 uVar90;
		ulong uVar88;
		float fVar91;
		undefined8 uVar92;
		float fVar93;
		undefined4 uVar94;
		float fVar95;
		undefined4 uVar96;
		undefined4 uVar97;
		undefined4 uVar98;
		undefined4 uVar99;
		undefined4 uVar100;
		float fVar101;
		float fVar102;
		float fVar104;
		undefined8 uVar103;
		float fVar105;
		undefined4 uVar106;
		float fVar107;
		undefined8 uVar108;
		undefined4 uVar109;
		undefined4 uVar110;
		undefined4 uVar111;
		undefined4 uVar112;
		undefined4 uVar113;
		undefined4 uVar114;
		undefined4 uVar115;
		undefined4 uVar116;
		float fVar117;
		undefined4 uVar118;
		undefined4 uVar119;
		undefined4 uVar120;
		undefined4 uVar121;
		undefined8 uVar122;
		undefined4 uVar123;
		UnityEngine_Vector3_o UVar124;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar125;
		UnityEngine_Vector3_o UVar126;
		UnityEngine_Vector3_o grip;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o grip_00;
		UnityEngine_Vector3_o item1;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o grip_01;
		UnityEngine_Vector3_o item1_00;
		UnityEngine_Vector3_o item1_01;
		UnityEngine_Vector3_o item1_02;
		UnityEngine_Vector3_o item1_03;
		UnityEngine_Vector3_o UVar127;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o muzzleAt;
		UnityEngine_Vector3_o muzzleAt_00;
		UnityEngine_Vector3_o muzzleAt_01;
		UnityEngine_Quaternion_o UVar128;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o muzzle;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o muzzle_00;
		UnityEngine_Vector3_o item2;
		UnityEngine_Vector3_o item2_00;
		UnityEngine_Vector3_o upwards;
		UnityEngine_Vector3_o muzzle_01;
		UnityEngine_Vector3_o item2_01;
		UnityEngine_Vector3_o item2_02;
		UnityEngine_Vector3_o item2_03;
		UnityEngine_Vector3_o dir;
		MethodInfo *in_stack_fffffffffffffac0;
		float fStack_4a4;
		System_ValueTuple_Vector3__Vector3__o SStack_448;
		UnityEngine_Vector3_o aUStack_430 [2];
		System_ValueTuple_Vector3__Vector3__o SStack_418;
		UnityEngine_Vector3_o aUStack_400 [2];
		UnityEngine_Vector3_o aUStack_3e0 [2];
		UnityEngine_Vector3_o UStack_3c0;
		float fStack_3b4;
		ulong uStack_3b0;
		undefined8 uStack_3a0;
		undefined8 uStack_398;
		undefined8 uStack_390;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_380;
		UnityEngine_Vector3_o aUStack_350 [2];
		System_ValueTuple_Vector3__Vector3__o SStack_338;
		UnityEngine_Vector3_o aUStack_320 [2];
		System_ValueTuple_Vector3__Vector3__o SStack_308;
		UnityEngine_Vector3_o UStack_2f0;
		float fStack_2e4;
		ulong uStack_2e0;
		System_ValueTuple_Vector3__Vector3__o SStack_2d8;
		undefined8 uStack_2c0;
		undefined8 uStack_2b8;
		undefined8 uStack_2b0;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_2a0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_280;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_248;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_230;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_200;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_1d0;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_1a0;
		float fStack_174;
		UnityEngine_Vector3_o UStack_170;
		UnityEngine_Vector3_o UStack_160;
		undefined1 auStack_150 [8];
		undefined8 uStack_148;
		Wardraft_Combat_MuzzleBodyHit_Result_o WStack_140;
		float fStack_10c;
		UnityEngine_Vector3_o UStack_108;
		UnityEngine_Vector3_o UStack_f8;
		UnityEngine_Vector3_o UStack_e8;
		undefined8 uStack_d8;
		undefined7 uStack_d0;
		undefined1 uStack_c9;
		undefined7 uStack_c8;
		System_ValueTuple_Vector3__Vector3__o SStack_c0;
		long lStack_a8;

		lVar3 = tpidr_el0;
		lStack_a8 = *(long *)(lVar3 + 0x28);
		UStack_e8.z = 0.0;
		UStack_e8.x = 0.0;
		UStack_e8.y = 0.0;
		UStack_f8.z = 0.0;
		UStack_f8.x = 0.0;
		UStack_f8.y = 0.0;
		UStack_108.z = 0.0;
		UStack_108.x = 0.0;
		UStack_108.y = 0.0;
		fStack_10c = 0.0;
		WStack_140.normal.z = 0.0;
		WStack_140.muzzleInside = false;
		WStack_140._37_3_ = 0;
		uStack_148 = 0;
		auStack_150._0_4_ = 0.0;
		auStack_150._4_4_ = 0.0;
		UStack_160.z = 0.0;
		UStack_160.x = 0.0;
		UStack_160.y = 0.0;
		UStack_170.z = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		fStack_174 = 0.0;
		WStack_1a0.normal.z = 0.0;
		WStack_1a0.muzzleInside = false;
		WStack_1a0._37_3_ = 0;
		WStack_1d0.normal.z = 0.0;
		WStack_1d0.muzzleInside = false;
		WStack_1d0._37_3_ = 0;
		WStack_200.normal.z = 0.0;
		WStack_200.muzzleInside = false;
		WStack_200._37_3_ = 0;
		WStack_230.normal.z = 0.0;
		WStack_230.muzzleInside = false;
		WStack_230._37_3_ = 0;
		WStack_140.normal.x = 0.0;
		WStack_140.normal.y = 0.0;
		WStack_140.point.y = 0.0;
		WStack_140.point.z = 0.0;
		WStack_140.ownPart = 0;
		WStack_140.point.x = 0.0;
		WStack_140.hitbox = 0x0;
		WStack_1a0.ownPart = 0;
		WStack_1a0.point.x = 0.0;
		WStack_1a0.hitbox = 0x0;
		WStack_1a0.normal.x = 0.0;
		WStack_1a0.normal.y = 0.0;
		WStack_1a0.point.y = 0.0;
		WStack_1a0.point.z = 0.0;
		WStack_1d0.ownPart = 0;
		WStack_1d0.point.x = 0.0;
		WStack_1d0.hitbox = 0x0;
		WStack_1d0.normal.x = 0.0;
		WStack_1d0.normal.y = 0.0;
		WStack_1d0.point.y = 0.0;
		WStack_1d0.point.z = 0.0;
		WStack_200.ownPart = 0;
		WStack_200.point.x = 0.0;
		WStack_200.hitbox = 0x0;
		WStack_200.normal.x = 0.0;
		WStack_200.normal.y = 0.0;
		WStack_200.point.y = 0.0;
		WStack_200.point.z = 0.0;
		WStack_230.ownPart = 0;
		WStack_230.point.x = 0.0;
		WStack_230.hitbox = 0x0;
		WStack_230.normal.x = 0.0;
		WStack_230.normal.y = 0.0;
		WStack_230.point.y = 0.0;
		WStack_230.point.z = 0.0;
		if (0x10 < (uint)this.__1__state) {
			bVar5 = false;
			goto LAB_02a86628;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
				method = extraout_x1_02;
			}
			pWVar20 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo.static_fields;
			pWVar20._Running_k__BackingField = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				pWVar20 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo.static_fields;
			}
			pWVar26 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			pWVar20.keepSanity = pWVar26.HitSanityChecks;
			pWVar26.HitSanityChecks = false;
			if (__this_01 != null) {
				__this_01.failures = 0;
				pSVar29 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar29,"=== Muzzle inside a body self-test ===\n");
				__this_01.report = pSVar29;
				func_0x026009b8(&__this_01.report,pSVar29);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					if (x == null) goto code_r0x02a863c0;
					UnityEngine_Behaviour.set_enabled(x,false);
				}
				if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_SelfKillSelfTest.StopXR();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar5 = true;
				this.__1__state = 1;
				goto LAB_02a86628;
			}
			goto code_r0x02a863c0;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_03;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			this._core_5__2 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8();
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar18 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			ppWVar49 = &this._me_5__3;
			*ppWVar49 = pWVar18;
			func_0x026009b8(ppWVar49,pWVar18);
			pUVar10 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,in_x2);
			ppUVar47 = &this._head_5__4;
			*ppUVar47 = pUVar10;
			func_0x026009b8(ppUVar47,pUVar10);
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__5,&this._right_5__6);
			ppWVar42 = &this._net_5__7;
			*ppWVar42 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar42);
			if (this._core_5__2 != null) {
				pWVar18 = *ppWVar49;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pWVar18,null);
				if (!bVar5) {
					pUVar10 = *ppUVar47;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(pUVar10,null);
					if (!bVar5) {
						pWVar34 = this._left_5__5;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Equality(pWVar34,null);
						if (!bVar5) {
							pWVar34 = this._right_5__6;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Equality(pWVar34,null);
							if ((!bVar5) && (*ppWVar42 != null)) goto code_r0x02a83a00;
						}
					}
				}
			}
			if (__this_01 == null) goto code_r0x02a863c0;
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_01,false,"needs the spawned local player (+ hands)",in_x3);
			goto code_r0x02a83904;
		case 2:
			this.__1__state = -1;
		code_r0x02a83a00:
			__this_00 = this._core_5__2;
			if (__this_00 == null) goto code_r0x02a863c0;
			if (__this_00._LocalDead_k__BackingField == false) {
				Wardraft_Combat_CombatNetwork.EndLocalProtection(__this_00);
				pWVar34 = this._left_5__5;
				if (pWVar34 == null) goto code_r0x02a863c0;
				if (pWVar34._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar34);
				}
				pWVar34 = this._right_5__6;
				if (pWVar34 == null) goto code_r0x02a863c0;
				if (pWVar34._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar34);
					pWVar34 = this._right_5__6;
				}
				SStack_248.value.trigger = 0.0;
				SStack_248.value.primary = false;
				SStack_248.value.secondary = false;
				SStack_248.value._10_2_ = 0;
				SStack_248.hasValue = false;
				SStack_248._1_3_ = 0;
				SStack_248.value.grip = 0.0;
				SStack_248.value.stick.x = 0.0;
				SStack_248.value.stick.y = 0.0;
				SStack_c0.Item1.x = 1.0;
				SStack_c0.Item2.x = 0.0;
				SStack_c0.Item2.y = 0.0;
				SStack_c0.Item1.y = 0.0;
				SStack_c0.Item1.z = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_248,&SStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar34 == null) goto code_r0x02a863c0;
				(pWVar34._Simulated_k__BackingField).value.stick = SStack_248.value.stick;
				(pWVar34._Simulated_k__BackingField).value.trigger = SStack_248.value.trigger;
				(pWVar34._Simulated_k__BackingField).value.primary = SStack_248.value.primary;
				(pWVar34._Simulated_k__BackingField).value.secondary = SStack_248.value.secondary;
				*(undefined2 *)&(pWVar34._Simulated_k__BackingField).value.field_0xa = SStack_248.value._10_2_;
				(pWVar34._Simulated_k__BackingField).hasValue = SStack_248.hasValue;
				*(undefined3 *)&(pWVar34._Simulated_k__BackingField).field_0x1 = SStack_248._1_3_;
				(pWVar34._Simulated_k__BackingField).value.grip = SStack_248.value.grip;
				pWVar34 = this._left_5__5;
				SStack_c0.Item1.z = 0.0;
				SStack_c0.Item2.x = 0.0;
				SStack_c0.Item1.x = 0.0;
				SStack_c0.Item1.y = 0.0;
				SStack_c0.Item2.y = 0.0;
				SStack_c0.Item2.z = 0.0;
				SStack_2d8.Item1.z = 0.0;
				SStack_2d8.Item2.x = 0.0;
				SStack_2d8.Item1.x = 0.0;
				SStack_2d8.Item1.y = 0.0;
				SStack_2d8.Item2._4_8_ = SStack_2d8.Item2._4_8_ & 0xffffffff00000000;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_c0, &SStack_2d8, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar34 == null) goto code_r0x02a863c0;
				UVar4.y = SStack_c0.Item2.z;
				UVar4.x = SStack_c0.Item2.y;
				(pWVar34._Simulated_k__BackingField).value.stick = UVar4;
				(pWVar34._Simulated_k__BackingField).value.trigger = SStack_c0.Item1.z;
				(pWVar34._Simulated_k__BackingField).value.primary = (bool)SUB41(SStack_c0.Item2.x,0);
				(pWVar34._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)SStack_c0.Item2.x >> 8);
				*(short *)&(pWVar34._Simulated_k__BackingField).value.field_0xa = (short)((uint)SStack_c0.Item2.x >> 0x10);
				(pWVar34._Simulated_k__BackingField).hasValue = (bool)SUB41(SStack_c0.Item1.x,0);
				*(int3 *)&(pWVar34._Simulated_k__BackingField).field_0x1 = (int3)((uint)SStack_c0.Item1.x >> 8);
				(pWVar34._Simulated_k__BackingField).value.grip = SStack_c0.Item1.y;
				ppUVar47 = &this._cam_5__8;
				*ppUVar47 = this._head_5__4;
				func_0x026009b8(ppUVar47);
				if (*ppUVar47 == null) goto code_r0x02a863c0;
				UVar124 = UnityEngine_Transform.get_forward(*ppUVar47);
				fVar101 = UVar124.z;
				fVar93 = UVar124.y;
				fVar65 = UVar124.x;
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar95 = (pUVar24.upVector).x;
				fVar105 = (pUVar24.upVector).y;
				fVar104 = (pUVar24.upVector).z;
				fVar91 = fVar104 * fVar104 + fVar95 * fVar95 + fVar105 * fVar105;
				if (UnityEngine_Mathf.Epsilon <= fVar91) {
					fVar102 = fVar101 * fVar104 + fVar65 * fVar95 + fVar93 * fVar105;
					fVar65 = fVar65 - (fVar95 * fVar102) / fVar91;
					fVar93 = fVar93 - (fVar105 * fVar102) / fVar91;
					fVar101 = fVar101 - (fVar104 * fVar102) / fVar91;
				}
				UStack_e8.y = fVar93;
				UStack_e8.x = fVar65;
				UStack_e8.z = fVar101;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar104 = SQRT(fVar101 * fVar101 + fVar65 * fVar65 + fVar93 * fVar93);
				if (fVar104 <= 1e-05) {
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar65 = (pUVar24.zeroVector).x;
					fVar93 = (pUVar24.zeroVector).y;
					fVar101 = (pUVar24.zeroVector).z;
				}
				else {
					fVar65 = fVar65 / fVar104;
					fVar93 = fVar93 / fVar104;
					fVar101 = fVar101 / fVar104;
				}
				(this._fwd_5__9).x = fVar65;
				(this._fwd_5__9).y = fVar93;
				(this._fwd_5__9).z = fVar101;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					fVar65 = (this._fwd_5__9).x;
					fVar93 = (this._fwd_5__9).y;
					fVar101 = (this._fwd_5__9).z;
				}
				pWVar34 = this._left_5__5;
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar104 = (pUVar24.upVector).y;
				fVar105 = (pUVar24.upVector).z;
				fVar95 = (pUVar24.upVector).x;
				(this._rt_5__10).x = fVar104 * fVar101 - fVar105 * fVar93;
				(this._rt_5__10).y = fVar105 * fVar65 - fVar95 * fVar101;
				(this._rt_5__10).z = fVar95 * fVar93 - fVar104 * fVar65;
				if (pWVar34 == null) goto code_r0x02a863c0;
				pUVar10 = UnityEngine_Component.get_transform(pWVar34);
				if (*ppUVar47 == null) goto code_r0x02a863c0;
				UVar124 = UnityEngine_Transform.get_position(*ppUVar47);
				uVar118 = (this._fwd_5__9).x;
				uVar120 = (this._fwd_5__9).y;
				fVar65 = (this._fwd_5__9).z;
				uVar111 = (this._rt_5__10).x;
				uVar114 = (this._rt_5__10).y;
				fVar93 = (this._rt_5__10).z;
				if (pUVar10 == null) goto code_r0x02a863c0;
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar96 = (pUVar24.upVector).x;
				uVar99 = (pUVar24.upVector).y;
				value_00.x = UVar124.x + (float)uVar118 * 0.35 + (float)uVar111 * -0.15 + (float)uVar96 * -0.3;
				value_00.z = UVar124.z + fVar65 * 0.35 + fVar93 * -0.15 + (pUVar24.upVector).z * -0.3;
				value_00.y = UVar124.y + (float)uVar120 * 0.35 + (float)uVar114 * -0.15 + (float)uVar99 * -0.3;
				UnityEngine_Transform.set_position(pUVar10,value_00);
				if (this._right_5__6 == null) goto code_r0x02a863c0;
				pUVar10 = UnityEngine_Component.get_transform(this._right_5__6);
				if (*ppUVar47 == null) goto code_r0x02a863c0;
				UVar124 = UnityEngine_Transform.get_position(*ppUVar47);
				uVar112 = (this._fwd_5__9).x;
				uVar115 = (this._fwd_5__9).y;
				fVar65 = (this._fwd_5__9).z;
				uVar121 = (this._rt_5__10).x;
				uVar123 = (this._rt_5__10).y;
				fVar93 = (this._rt_5__10).z;
				if (pUVar10 == null) goto code_r0x02a863c0;
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar97 = (pUVar24.upVector).x;
				uVar100 = (pUVar24.upVector).y;
				value_01.x = UVar124.x + (float)uVar112 * 0.3 + (float)uVar121 * 0.3 + (float)uVar97 * -0.45;
				value_01.z = UVar124.z + fVar65 * 0.3 + fVar93 * 0.3 + (pUVar24.upVector).z * -0.45;
				value_01.y = UVar124.y + (float)uVar115 * 0.3 + (float)uVar123 * 0.3 + (float)uVar100 * -0.45;
				UnityEngine_Transform.set_position(pUVar10,value_01);
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,0.3);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				iVar6 = 3;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar6 = 2;
			}
			this.__1__state = iVar6;
			goto code_r0x02a86624;
		case 3:
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_01.report,"-- A. muzzle inside your OWN body (100 random spots + directions each)");
				if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.__7__wrap10 = Wardraft_Dev_MuzzleInsideSelfTest.Guns;
				func_0x026009b8(&this.__7__wrap10);
				uVar39 = 0;
				this.__7__wrap11 = 0;
				while( true ) {
					ppSVar30 = &this.__7__wrap10;
					pSVar27 = *ppSVar30;
					if (pSVar27 == null) break;
					uVar2 = (uint)pSVar27.Length;
					if ((int)uVar2 <= (int)uVar39) {
						*ppSVar30 = 0x0;
						func_0x026009b8(ppSVar30,0);
						if ((__this_01 != null) && (__this_01.report != null)) {
							System_Text_StringBuilder.AppendLine(__this_01.report,"-- B. muzzle inside ANOTHER player's body (real hitbox colliders)");
							pSVar9 = Wardraft_Dev_MuzzleInsideSelfTest.OtherPlayer(__this_01,this._net_5__7,this._right_5__6,in_x3,in_x4);
							this.__2__current = pSVar9;
							func_0x026009b8(&this.__2__current,pSVar9);
							iVar6 = 6;
							goto code_r0x02a86620;
						}
						break;
					}
					if (uVar2 <= uVar39) goto code_r0x02a8666c;
					ppSVar32 = &this._key_5__13;
					*ppSVar32 = pSVar27[(int)uVar39];
					func_0x026009b8(ppSVar32);
					if (this._right_5__6 == null) break;
					pWVar35 = this._net_5__7;
					pSVar8 = *ppSVar32;
					pUVar10 = UnityEngine_Component.get_transform(this._right_5__6);
					if (pUVar10 == null) break;
					UVar124 = UnityEngine_Transform.get_position(pUVar10);
					if ((this._right_5__6 == null) || (pUVar10 = UnityEngine_Component.get_transform(this._right_5__6), pUVar10 == null)) break;
					UVar128 = UnityEngine_Transform.get_rotation(pUVar10);
					SStack_248.value.stick.x = 0.0;
					SStack_248.value.stick.y = 0.0;
					SStack_248.hasValue = false;
					SStack_248._1_3_ = 0;
					SStack_248.value.grip = 0.0;
					SStack_248.value.trigger = 0.0;
					SStack_248.value.primary = false;
					SStack_248.value.secondary = false;
					SStack_248.value._10_2_ = 0;
					SStack_c0.Item1.z = 0.0;
					SStack_c0.Item1.x = 0.0;
					SStack_c0.Item1.y = 0.0;
					SStack_c0.Item2.x = 0.0;
					SStack_c0.Item2.y = 0.0;
					SStack_c0.Item2.z = (float)((uint)SStack_c0.Item2.z & 0xff000000);
					if (pWVar35 == null) break;
					WStack_280.grabWith._1_7_ = 0;
					WStack_280._25_8_ = 0;
					WStack_280.exactPose = true;
					WStack_280.insertMag = 0x0;
					WStack_280.holdStill = false;
					WStack_280._1_3_ = 0;
					WStack_280.tag = 0;
					WStack_280.chambered = false;
					WStack_280._17_3_ = 0;
					WStack_280.rounds = 0;
					in_x3 = 0x0;
					WStack_280.reserve._0_1_ = 0;
					WStack_280._41_7_ = 0;
					pWVar11 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar35,pSVar8,UVar124,UVar128,&WStack_280);
					ppWVar43 = &this._g_5__14;
					*ppWVar43 = pWVar11;
					func_0x026009b8(ppWVar43,pWVar11);
					pWVar11 = *ppWVar43;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(pWVar11,null);
					if (!bVar5) {
						if (*ppWVar43 == null) break;
						pWVar21 = (*ppWVar43)._Gun_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Equality(pWVar21,null);
						if (!bVar5) {
							if ((this._g_5__14 != null) && (this._right_5__6 != null)) {
								Wardraft_Interaction_HandGrabber.ForceGrab(this._right_5__6,  this._g_5__14._Grabbable_k__BackingField);
								pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
								this.__2__current = pIVar7;
								func_0x026009b8(&this.__2__current,pIVar7);
								iVar6 = 4;
								goto code_r0x02a86620;
							}
							break;
						}
					}
					pSVar8 = System_String.Concat(*ppSVar32,": spawn");
					if (__this_01 == null) break;
					Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_01,false,pSVar8,in_x3);
		code_r0x02a8654c:
					uVar39 = this.__7__wrap11 + 1;
					this.__7__wrap11 = uVar39;
				}
			}
			goto code_r0x02a863c0;
		case 4:
			this.__1__state = -1;
			if (((this._g_5__14 == null) || (pWVar21 = this._g_5__14._Gun_k__BackingField, pWVar21 == null)) || (pWVar38 = pWVar21.gun, pWVar38 == null)) goto code_r0x02a863c0;
			pUVar10 = UnityEngine_Component.get_transform(pWVar38);
			if ((this._g_5__14 == null) || (pWVar25 = this._g_5__14._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a863c0;
			pUVar14 = pWVar25.snapPoint;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (bVar5) {
				if ((this._g_5__14 == null) || (pWVar25 = this._g_5__14._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a863c0;
				pUVar14 = pWVar25.snapPoint;
			}
			else {
				if (this._right_5__6 == null) goto code_r0x02a863c0;
				pUVar14 = UnityEngine_Component.get_transform(this._right_5__6);
			}
			if ((pUVar14 == null) || (UVar124 = UnityEngine_Transform.get_position(pUVar14), pUVar10 == null)) goto code_r0x02a863c0;
			UVar124 = UnityEngine_Transform.InverseTransformPoint(pUVar10,UVar124);
			pUVar10 = UnityEngine_Component.get_transform(pWVar38);
			if ((pWVar38.muzzle == null) || (UVar127 = UnityEngine_Transform.get_position(pWVar38.muzzle), pUVar10 == null)) goto code_r0x02a863c0;
			UVar127 = UnityEngine_Transform.InverseTransformPoint(pUVar10,UVar127);
			if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Combat_MuzzleBodyHit.HoldingHandMask(pWVar38);
			lVar17 = func_0x02600adc(System_ValueTuple<string,_int,_float,_int>___TypeInfo,5);
			SStack_248.value.trigger = 0.0;
			SStack_248.value.primary = false;
			SStack_248.value.secondary = false;
			SStack_248.value._10_2_ = 0;
			SStack_248.hasValue = false;
			SStack_248._1_3_ = 0;
			SStack_248.value.grip = 0.0;
			SStack_248.value.stick.x = 0.0;
			SStack_248.value.stick.y = 0.0;
			FUN_03cffe30(0x3f000000,&SStack_248,"left forearm",3,3, Method_System_ValueTuple<string,_int,_float,_int>__ctor__);
			if (lVar17 == 0) goto code_r0x02a863c0;
			SStack_2a0.value.trigger = SStack_248.value.trigger;
			SStack_2a0.value.primary = SStack_248.value.primary;
			SStack_2a0.value.secondary = SStack_248.value.secondary;
			SStack_2a0.value._10_2_ = SStack_248.value._10_2_;
			SStack_2a0.hasValue = SStack_248.hasValue;
			SStack_2a0._1_3_ = SStack_248._1_3_;
			SStack_2a0.value.grip = SStack_248.value.grip;
			SStack_2a0.value.stick = SStack_248.value.stick;
			if (*(int *)(lVar17 + 0x18) == 0) goto code_r0x02a8666c;
			*(lVar17 + 0x30) = SStack_248.value.stick;
			*(undefined8 *)(lVar17 + 0x28) = SStack_248.value._4_8_;
			*(undefined8 *)(lVar17 + 0x20) = SStack_248._0_8_;
			func_0x026009b8(lVar17 + 0x20,0);
			SStack_c0.Item1.z = 0.0;
			SStack_c0.Item2.x = 0.0;
			SStack_c0.Item1.x = 0.0;
			SStack_c0.Item1.y = 0.0;
			SStack_c0.Item2.y = 0.0;
			SStack_c0.Item2.z = 0.0;
			FUN_03cffe30(0x3f000000,&SStack_c0,"left hand",4,4, Method_System_ValueTuple<string,_int,_float,_int>__ctor__);
			uStack_2b0 = CONCAT44(SStack_c0.Item2.z,SStack_c0.Item2.y);
			uStack_2b8 = CONCAT44(SStack_c0.Item2.x,SStack_c0.Item1.z);
			uStack_2c0 = CONCAT44(SStack_c0.Item1.y,SStack_c0.Item1.x);
			if (*(uint *)(lVar17 + 0x18) < 2) goto code_r0x02a8666c;
			*(undefined8 *)(lVar17 + 0x48) = uStack_2b0;
			*(undefined8 *)(lVar17 + 0x40) = uStack_2b8;
			*(undefined8 *)(lVar17 + 0x38) = uStack_2c0;
			func_0x026009b8(lVar17 + 0x38,0);
			SStack_2d8.Item1.z = 0.0;
			SStack_2d8.Item2.x = 0.0;
			SStack_2d8.Item1.x = 0.0;
			SStack_2d8.Item1.y = 0.0;
			SStack_2d8.Item2.y = 0.0;
			SStack_2d8.Item2.z = 0.0;
			FUN_03cffe30(0x3f59999a,&SStack_2d8,"chest",1,1, Method_System_ValueTuple<string,_int,_float,_int>__ctor__);
			uStack_2e0._0_4_ = SStack_2d8.Item2.y;
			uStack_2e0._4_4_ = SStack_2d8.Item2.z;
			UStack_2f0.z = SStack_2d8.Item1.z;
			fStack_2e4 = SStack_2d8.Item2.x;
			UStack_2f0.x = SStack_2d8.Item1.x;
			UStack_2f0.y = SStack_2d8.Item1.y;
			if (*(uint *)(lVar17 + 0x18) < 3) goto code_r0x02a8666c;
			*(undefined8 *)(lVar17 + 0x60) = SStack_2d8.Item2._4_8_;
			*(undefined8 *)(lVar17 + 0x58) = SStack_2d8._8_8_;
			*(undefined8 *)(lVar17 + 0x50) = SStack_2d8.Item1._0_8_;
			func_0x026009b8(lVar17 + 0x50,0);
			SStack_308.Item1.z = 0.0;
			SStack_308.Item2.x = 0.0;
			SStack_308.Item1.x = 0.0;
			SStack_308.Item1.y = 0.0;
			SStack_308.Item2.y = 0.0;
			SStack_308.Item2.z = 0.0;
			FUN_03cffe30(0x3e19999a,&SStack_308,"stomach",1,1, Method_System_ValueTuple<string,_int,_float,_int>__ctor__);
			aUStack_320[1].y = SStack_308.Item2.y;
			aUStack_320[1].z = SStack_308.Item2.z;
			aUStack_320[0].z = SStack_308.Item1.z;
			aUStack_320[1].x = SStack_308.Item2.x;
			aUStack_320[0].x = SStack_308.Item1.x;
			aUStack_320[0].y = SStack_308.Item1.y;
			if (*(uint *)(lVar17 + 0x18) < 4) goto code_r0x02a8666c;
			*(undefined8 *)(lVar17 + 0x78) = SStack_308.Item2._4_8_;
			*(undefined8 *)(lVar17 + 0x70) = SStack_308._8_8_;
			*(undefined8 *)(lVar17 + 0x68) = SStack_308.Item1._0_8_;
			func_0x026009b8(lVar17 + 0x68,0);
			SStack_338.Item1.z = 0.0;
			SStack_338.Item2.x = 0.0;
			SStack_338.Item1.x = 0.0;
			SStack_338.Item1.y = 0.0;
			SStack_338.Item2.y = 0.0;
			SStack_338.Item2.z = 0.0;
			FUN_03cffe30(0x3f000000,&SStack_338,"head",0,0, Method_System_ValueTuple<string,_int,_float,_int>__ctor__);
			aUStack_350[1].y = SStack_338.Item2.y;
			aUStack_350[1].z = SStack_338.Item2.z;
			aUStack_350[0].z = SStack_338.Item1.z;
			aUStack_350[1].x = SStack_338.Item2.x;
			aUStack_350[0].x = SStack_338.Item1.x;
			aUStack_350[0].y = SStack_338.Item1.y;
			if (*(uint *)(lVar17 + 0x18) < 5) goto code_r0x02a8666c;
			*(undefined8 *)(lVar17 + 0x90) = SStack_338.Item2._4_8_;
			*(undefined8 *)(lVar17 + 0x88) = SStack_338._8_8_;
			*(undefined8 *)(lVar17 + 0x80) = SStack_338.Item1._0_8_;
			func_0x026009b8(lVar17 + 0x80,0);
			pSVar29 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar29);
			uVar77 = *(undefined8 *)(lVar17 + 0x18);
			if ((int)uVar77 < 1) {
				bVar28 = 1;
			}
			else {
				uVar39 = 0;
				uVar56 = NEON_fmov(0x3fc00000,4);
				bVar28 = 1;
				do {
					if ((uint)uVar77 <= uVar39) goto code_r0x02a8666c;
					lVar22 = lVar17 + (long)(int)uVar39 * 0x18;
					pIVar7 = *(Il2CppObject **)(lVar22 + 0x20);
					uVar2 = *(uint *)(lVar22 + 0x28);
					iVar40 = *(int *)(lVar22 + 0x30);
					fVar65 = *(float *)(lVar22 + 0x2c);
					if (*(float *)(lVar22 + 0x2c) < 0.0) {
						fVar65 = 0.0;
					}
					iVar45 = 0;
					iVar31 = 0;
					iVar50 = 0;
					do {
						if ((this._me_5__3 == null) || (pWVar15 = this._me_5__3.hitboxes, pWVar15 == null)) goto code_r0x02a863c0;
						Wardraft_Combat_PlayerHitboxes.GetPart(pWVar15,uVar2,&UStack_f8,&UStack_108,&fStack_10c);
						fVar104 = UStack_f8.z;
						uVar108 = UStack_f8._0_8_;
						fVar101 = UStack_108.z;
						uVar77 = UStack_108._0_8_;
						fVar93 = fStack_10c;
						pMVar19 = extraout_x1_05;
						if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar19 = extraout_x1_06;
						}
						pSVar23 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
						if (pSVar23 == null) goto code_r0x02a863c0;
						if ((uint)pSVar23.Length <= uVar2) goto code_r0x02a8666c;
						if (__this_01 == null) goto code_r0x02a863c0;
						fVar105 = (float)uVar108;
						fVar95 = SUB84(uVar108,4);
						UVar125 = Wardraft_Dev_MuzzleInsideSelfTest.RandIn(__this_01,fVar93 * pSVar23[(int)uVar2] * 0.9,pMVar19);
						a.x = fVar105 + fVar65 * ((float)uVar77 - fVar105) + UVar125.x;
						fVar105 = fVar95 + fVar65 * (SUB84(uVar77,4) - fVar95) + UVar125.y;
						fVar101 = fVar104 + fVar65 * (fVar101 - fVar104) + UVar125.z;
						UVar125 = Wardraft_Dev_MuzzleInsideSelfTest.RandDir(__this_01,method_00);
						UVar126 = Wardraft_Dev_MuzzleInsideSelfTest.RandDir(__this_01,method_01);
						UVar128 = UnityEngine_Quaternion.LookRotation(UVar125,UVar126);
						point.y = UVar124.y - UVar127.y;
						point.x = UVar124.x - UVar127.x;
						point.z = UVar124.z - UVar127.z;
						UVar125 = UnityEngine_Quaternion.op_Multiply(UVar128,point);
						fVar104 = fVar101 + UVar125.z;
						grip.x = a.x + UVar125.x;
						fVar93 = fVar105 + UVar125.y;
						if (iVar40 == 0) {
		code_r0x02a84a84:
							UVar125 = UnityEngine_Quaternion.op_Multiply(UVar128,UnityEngine_Vector3.forwardVector);
							if (this._me_5__3 == null) goto code_r0x02a863c0;
							pWVar15 = this._me_5__3.hitboxes;
							if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							grip_00.y = fVar93;
							grip_00.x = grip.x;
							grip_00.z = fVar104;
							muzzle_00.y = fVar105;
							muzzle_00.x = a.x;
							muzzle_00.z = fVar101;
							bVar5 = Wardraft_Combat_MuzzleBodyHit.Find(grip_00,muzzle_00,UVar125,pWVar15,iVar6,&WStack_140);
							if ((bVar5) && (-1 < WStack_140.ownPart)) {
								bVar5 = WStack_140.ownPart == 0;
								if (iVar40 != 0) {
									bVar5 = WStack_140.ownPart != 0;
								}
								iVar45 = iVar45 + (uint)bVar5;
							}
						}
						else {
							pWVar18 = this._me_5__3;
							pMVar19 = extraout_x1_07;
							if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar19 = extraout_x1_08;
							}
							grip.y = fVar93;
							grip.z = fVar104;
							muzzle.y = fVar105;
							muzzle.x = a.x;
							muzzle.z = fVar101;
							bVar5 = Wardraft_Dev_MuzzleInsideSelfTest.GunThroughOwnHead(pWVar18,grip,muzzle,pMVar19);
							if (!bVar5) {
								if (this._me_5__3 == null) goto code_r0x02a863c0;
								pWVar15 = this._me_5__3.hitboxes;
								UVar125 = UnityEngine_Quaternion.op_Multiply(UVar128,UnityEngine_Vector3. forwardVector);
								if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								b.z = fVar101 + UVar125.z * 1.5;
								b.x = a.x + UVar125.x * (float)uVar56;
								a.y = fVar105;
								a.z = fVar101;
								b.y = fVar105 + UVar125.y * (float)((ulong)uVar56 >> 0x20);
								bVar5 = Wardraft_Combat_SelfHit.TryHit(pWVar15,a,b,(int *)((long)&uStack_148 + 4),&UStack_e8, auStack_150,0,0);
								if (!bVar5) goto code_r0x02a84a84;
							}
							iVar31 = iVar31 + 1;
							if (2000 < iVar31) break;
							iVar50 = iVar50 + -1;
						}
						iVar50 = iVar50 + 1;
					} while (iVar50 < 100);
					SStack_248._0_4_ = iVar45;
					arg1 = func_0x02600b74(int_TypeInfo,&SStack_248);
					pSVar8 = System_String.Format("{0} {1}/100, ",pIVar7,arg1);
					if (pSVar29 == null) goto code_r0x02a863c0;
					System_Text_StringBuilder.Append(pSVar29,pSVar8);
					uVar77 = *(undefined8 *)(lVar17 + 0x18);
					uVar39 = uVar39 + 1;
					bVar28 = bVar28 & iVar45 == 100;
				} while ((int)uVar39 < (int)uVar77);
			}
			fStack_4a4 = UVar124.z - UVar127.z;
			iVar40 = 0;
			iVar31 = 100;
			do {
				if ((this._me_5__3 == null) || (pWVar15 = this._me_5__3.hitboxes, pWVar15 == null)) goto code_r0x02a863c0;
				Wardraft_Combat_PlayerHitboxes.GetPart(pWVar15,3,&UStack_160,&UStack_170,&fStack_174);
				uVar103._0_4_ = UStack_170.x - UStack_160.x;
				uVar103._4_4_ = UStack_170.y - UStack_160.y;
				fVar65 = UStack_170.z - UStack_160.z;
				uStack_148 = CONCAT44(uStack_148._4_4_,fVar65);
				pMVar19 = extraout_x1_09;
				auStack_150 = (undefined1  [8])uVar103;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar19 = extraout_x1_11;
				}
				fVar93 = SQRT(fVar65 * fVar65 + (float)uVar103 * (float)uVar103 + uVar103._4_4_ * uVar103._4_4_);
				if (fVar93 <= 1e-05) {
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar67._0_4_ = (pUVar24.zeroVector).x;
					uVar67._4_4_ = (pUVar24.zeroVector).y;
					fVar65 = (pUVar24.zeroVector).z;
				}
				else {
					uVar67 = CONCAT44(uVar103._4_4_ / fVar93,(float)uVar103 / fVar93);
					fVar65 = fVar65 / fVar93;
				}
				if (__this_01 == null) goto code_r0x02a863c0;
				UVar125 = Wardraft_Dev_MuzzleInsideSelfTest.RandDir(__this_01,pMVar19);
				fVar93 = UVar125.z;
				fVar101 = (float)uVar67;
				fVar104 = (float)((ulong)uVar67 >> 0x20);
				fVar105 = fVar65 * fVar65 + fVar101 * fVar101 + fVar104 * fVar104;
				if (fVar105 < UnityEngine_Mathf.Epsilon) {
					uVar57 = UVar125._0_8_;
				}
				else {
					fVar95 = fVar65 * fVar93 + UVar125.x * fVar101 + UVar125.y * fVar104;
					uVar57._0_4_ = UVar125.x - (fVar101 * fVar95) / fVar105;
					uVar57._4_4_ = UVar125.y - (fVar104 * fVar95) / fVar105;
					fVar93 = fVar93 - (fVar65 * fVar95) / fVar105;
				}
				uStack_148 = CONCAT44(uStack_148._4_4_,fVar93);
				auStack_150 = (undefined1  [8])uVar57;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar105 = (float)uVar57;
				fVar95 = SUB84(uVar57,4);
				fVar91 = SQRT(fVar93 * fVar93 + fVar105 * fVar105 + fVar95 * fVar95);
				if (fVar91 <= 1e-05) {
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar68._0_4_ = (pUVar24.zeroVector).x;
					uVar68._4_4_ = (pUVar24.zeroVector).y;
					fVar93 = (pUVar24.zeroVector).z;
				}
				else {
					uVar68 = CONCAT44(fVar95 / fVar91,fVar105 / fVar91);
					fVar93 = fVar93 / fVar91;
				}
				fVar95 = UStack_160.z;
				uVar56 = UStack_160._0_8_;
				fVar105 = UStack_170.z;
				uVar77 = UStack_170._0_8_;
				pSVar16 = __this_01.rnd;
				if (pSVar16 == null) goto code_r0x02a863c0;
				dVar58 = (double)(*(pSVar16.klass.vtable)._8_NextDouble.methodPtr) (pSVar16,(pSVar16.klass.vtable)._8_NextDouble.method);
				fVar102 = fStack_174;
				fVar91 = (float)dVar58 * 0.4 + 0.3;
				if (fVar91 < 0.0) {
					fVar91 = 0.0;
				}
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar23 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
				if (pSVar23 == null) goto code_r0x02a863c0;
				if ((uint)pSVar23.Length < 4) goto code_r0x02a8666c;
				fVar55 = (float)((ulong)uVar68 >> 0x20);
				fVar107 = (float)uVar68;
				fVar117 = pSVar23[3];
				upwards.x = fVar65 * fVar55 - fVar93 * fVar104;
				upwards.y = fVar101 * fVar93 - fVar65 * fVar107;
				forward.z = fVar93;
				forward.x = (float)(int)uVar68;
				forward.y = (float)(int)((ulong)uVar68 >> 0x20);
				upwards.z = fVar104 * fVar107 - fVar101 * fVar55;
				UVar128 = UnityEngine_Quaternion.LookRotation(forward,upwards);
				point_00.y = UVar124.y - UVar127.y;
				point_00.x = UVar124.x - UVar127.x;
				point_00.z = fStack_4a4;
				UVar125 = UnityEngine_Quaternion.op_Multiply(UVar128,point_00);
				if (this._me_5__3 == null) goto code_r0x02a863c0;
				fVar65 = (float)uVar56;
				fVar104 = SUB84(uVar56,4);
				fVar101 = fVar102 * fVar117 + 0.03;
				muzzle_01.x = fVar65 + ((float)uVar77 - fVar65) * fVar91 + fVar107 * fVar101;
				fVar65 = fVar104 + (SUB84(uVar77,4) - fVar104) * fVar91 + fVar55 * fVar101;
				muzzle_01.z = fVar95 + (fVar105 - fVar95) * fVar91 + fVar93 * fVar101;
				grip_01.z = UVar125.z + muzzle_01.z;
				grip_01.y = UVar125.y + fVar65;
				grip_01.x = UVar125.x + muzzle_01.x;
				direction.z = fVar93;
				direction.x = (float)(int)uVar68;
				direction.y = (float)(int)((ulong)uVar68 >> 0x20);
				muzzle_01.y = fVar65;
				bVar5 = Wardraft_Combat_MuzzleBodyHit.Find(grip_01,muzzle_01,direction,this._me_5__3.hitboxes,iVar6,&WStack_1a0);
				if ((-1 < WStack_1a0.ownPart) && (bVar5)) {
					iVar40 = iVar40 + (~(uint)WStack_1a0.muzzleInside & 1);
				}
				iVar31 = iVar31 + -1;
			} while (iVar31 != 0);
			SStack_248._0_4_ = iVar40;
			pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_248);
			pSVar8 = System_String.Format("barrel through the forearm {0}/100",pIVar7);
			if (pSVar29 == null) goto code_r0x02a863c0;
			System_Text_StringBuilder.Append(pSVar29,pSVar8);
			pMVar19 = 0x0;
			pSVar8 = System_String.Format("{0}: {1}",this._key_5__13, pSVar29);
			Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_01,(bool)(bVar28 & iVar40 == 100),pSVar8,pMVar19);
			if (this._right_5__6 == null) goto code_r0x02a863c0;
			Wardraft_Interaction_HandGrabber.DropHeld(this._right_5__6);
			if (this._net_5__7 == null) goto code_r0x02a863c0;
			Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__7,this._g_5__14);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 5;
			break;
		case 5:
			this.__1__state = -1;
			this._g_5__14 = 0x0;
			func_0x026009b8(&this._g_5__14,0);
			this._key_5__13 = 0x0;
			func_0x026009b8(&this._key_5__13,0);
			goto code_r0x02a8654c;
		case 6:
			this.__1__state = -1;
			if ((__this_01 == null) || (__this_01.report == null)) goto code_r0x02a863c0;
			System_Text_StringBuilder.AppendLine(__this_01.report,"-- C. normal holds never count as 'inside a body'");
			if (this._left_5__5 == null) goto code_r0x02a863c0;
			pUVar10 = UnityEngine_Component.get_transform(this._left_5__5);
			if (this._cam_5__8 == null) goto code_r0x02a863c0;
			UVar124 = UnityEngine_Transform.get_position(this._cam_5__8);
			if (pUVar10 == null) goto code_r0x02a863c0;
			uVar74 = (this._rt_5__10).x;
			uVar80 = (this._rt_5__10).y;
			pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar75 = (pUVar24.upVector).x;
			uVar81 = (pUVar24.upVector).y;
			UVar126.x = UVar124.x + (float)uVar75 * -0.9 + (float)uVar74 * -0.5;
			UVar126.z = UVar124.z + (pUVar24.upVector).z * -0.9 + (this._rt_5__10).z * -0.5;
			UVar126.y = UVar124.y + (float)uVar81 * -0.9 + (float)uVar80 * -0.5;
			UnityEngine_Transform.set_position(pUVar10,UVar126);
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.__7__wrap10 = Wardraft_Dev_MuzzleInsideSelfTest.Guns;
			func_0x026009b8(&this.__7__wrap10);
			uVar39 = 0;
			this.__7__wrap11 = 0;
			goto code_r0x02a83d24;
		case 7:
			this.__1__state = -1;
			this._n_5__17 = this._n_5__17 + 1;
			pWVar38 = this._gun_5__15;
			pWVar34 = this._right_5__6;
			pWVar18 = this._me_5__3;
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
			}
			res = &WStack_1d0;
			bVar5 = Wardraft_Dev_MuzzleInsideSelfTest.FindNow(pWVar38,pWVar34,pWVar18,res,in_x4);
			if (bVar5) {
				pSVar48 = this._what_5__18;
				this._bad_5__16 = this._bad_5__16 + 1;
				pSVar8 = " [{0}, {1}, pose {2}]";
				pSVar41 = "hitbox";
				if (-1 < WStack_1d0.ownPart) {
					pSVar41 = System_Int32.ToString((uint)&WStack_1d0 | 8);
					pSVar41 = System_String.Concat("own part ",pSVar41);
				}
				ppSVar32 = &"barrel";
				if ((WStack_1d0._32_8_ & 0x100000000) != 0) {
					ppSVar32 = &"muzzle";
				}
				arg1_00 = *ppSVar32;
				SStack_248._0_4_ = this._n_5__17;
				res = func_0x02600b74(int_TypeInfo,&SStack_248);
				pSVar8 = System_String.Format(pSVar8,pSVar41,arg1_00,res);
				pWVar18 = 0x0;
				pSVar8 = System_String.Concat(pSVar48,pSVar8);
				this._what_5__18 = pSVar8;
				func_0x026009b8(&this._what_5__18,pSVar8);
			}
			uVar39 = this.__7__wrap22 + 1;
			this.__7__wrap22 = uVar39;
			goto code_r0x02a85e04;
		case 8:
			this.__1__state = -1;
			if (this._left_5__5 == null) goto code_r0x02a863c0;
			Wardraft_Interaction_HandGrabber.ForceGrab(this._left_5__5,this._support_5__21);
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar6 = 9;
			break;
		case 9:
			this.__1__state = -1;
			this._n_5__17 = this._n_5__17 + 1;
			pWVar38 = this._gun_5__15;
			pWVar34 = this._right_5__6;
			pWVar18 = this._me_5__3;
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
			}
			res = &WStack_200;
			bVar5 = Wardraft_Dev_MuzzleInsideSelfTest.FindNow(pWVar38,pWVar34,pWVar18,res,in_x4);
			if (bVar5) {
				ppSVar33 = &this._what_5__18;
				pSVar41 = *ppSVar33;
				this._bad_5__16 = this._bad_5__16 + 1;
				SStack_248._0_4_ = WStack_200.ownPart;
				pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_248);
				pSVar8 = " [2H own part {0}, {1}, pose {2}]";
				ppSVar32 = &"barrel";
				if ((WStack_200._32_8_ & 0x100000000) != 0) {
					ppSVar32 = &"muzzle";
				}
				pSVar48 = *ppSVar32;
				SStack_248._0_4_ = this._n_5__17;
				res = func_0x02600b74(int_TypeInfo,&SStack_248);
				pSVar8 = System_String.Format(pSVar8,pIVar7,pSVar48,res);
				pWVar18 = 0x0;
				pSVar8 = System_String.Concat(pSVar41,pSVar8);
				*ppSVar33 = pSVar8;
				func_0x026009b8(ppSVar33,pSVar8);
			}
			if (this._left_5__5 == null) goto code_r0x02a863c0;
			Wardraft_Interaction_HandGrabber.DropHeld(this._left_5__5);
			uVar39 = this.__7__wrap22 + 1;
			this.__7__wrap22 = uVar39;
			goto code_r0x02a85fe0;
		case 10:
			this.__1__state = -1;
			if ((this._g_5__14 == null) || (pWVar25 = this._g_5__14._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a863c0;
			pUVar10 = pWVar25.snapPoint;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar5) {
				if ((this._g_5__14 == null) || (pWVar25 = this._g_5__14._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a863c0;
				pUVar10 = pWVar25.snapPoint;
			}
			else {
				if (this._right_5__6 == null) goto code_r0x02a863c0;
				pUVar10 = UnityEngine_Component.get_transform(this._right_5__6);
			}
			if (pUVar10 == null) goto code_r0x02a863c0;
			UVar124 = UnityEngine_Transform.get_position(pUVar10);
			if (this._left_5__5 == null) goto code_r0x02a863c0;
			pUVar10 = UnityEngine_Component.get_transform(this._left_5__5);
			if (pUVar10 == null) goto code_r0x02a863c0;
			uVar76 = (this._rt_5__10).x;
			uVar82 = (this._rt_5__10).y;
			pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar83 = (pUVar24.upVector).x;
			uVar89 = (pUVar24.upVector).y;
			UVar125.z = UVar124.z + (pUVar24.upVector).z * -0.07 + (this._rt_5__10).z * -0.02;
			UVar125.x = UVar124.x + (float)uVar83 * -0.07 + (float)uVar76 * -0.02;
			UVar125.y = UVar124.y + (float)uVar89 * -0.07 + (float)uVar82 * -0.02;
			UnityEngine_Transform.set_position(pUVar10,UVar125);
			if (this._left_5__5 == null) goto code_r0x02a863c0;
			pUVar10 = UnityEngine_Component.get_transform(this._left_5__5);
			if (((this._right_5__6 == null) || (pUVar14 = UnityEngine_Component.get_transform(this._right_5__6), pUVar14 == null)) || (UVar128 = UnityEngine_Transform.get_rotation(pUVar14), pUVar10 == null)) goto code_r0x02a863c0;
			UnityEngine_Transform.set_rotation(pUVar10,UVar128);
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar6 = 0xb;
			goto code_r0x02a8448c;
		case 0xb:
			this.__1__state = -1;
			this._n_5__17 = this._n_5__17 + 1;
			pWVar38 = this._gun_5__15;
			pWVar34 = this._right_5__6;
			pWVar18 = this._me_5__3;
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
			}
			res = &WStack_230;
			bVar5 = Wardraft_Dev_MuzzleInsideSelfTest.FindNow(pWVar38,pWVar34,pWVar18,res,in_x4);
			if (bVar5) {
				ppSVar32 = &this._what_5__18;
				pSVar41 = *ppSVar32;
				this._bad_5__16 = this._bad_5__16 + 1;
				SStack_248._0_4_ = WStack_230.ownPart;
				pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_248);
				pSVar8 = System_String.Format(" [cupped: own part {0}]",pIVar7);
				pSVar8 = System_String.Concat(pSVar41,pSVar8);
				*ppSVar32 = pSVar8;
				func_0x026009b8(ppSVar32,pSVar8);
			}
			if (this._left_5__5 == null) goto code_r0x02a863c0;
			pUVar10 = UnityEngine_Component.get_transform(this._left_5__5);
			if (this._cam_5__8 == null) goto code_r0x02a863c0;
			UVar124 = UnityEngine_Transform.get_position(this._cam_5__8);
			if (pUVar10 == null) goto code_r0x02a863c0;
			uVar72 = (this._rt_5__10).x;
			uVar78 = (this._rt_5__10).y;
			pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar73 = (pUVar24.upVector).x;
			uVar79 = (pUVar24.upVector).y;
			UVar127.x = UVar124.x + (float)uVar73 * -0.9 + (float)uVar72 * -0.5;
			UVar127.z = UVar124.z + (pUVar24.upVector).z * -0.9 + (this._rt_5__10).z * -0.5;
			UVar127.y = UVar124.y + (float)uVar79 * -0.9 + (float)uVar78 * -0.5;
			UnityEngine_Transform.set_position(pUVar10,UVar127);
			goto code_r0x02a86108;
		case 0xc:
			this.__1__state = -1;
			this._g_5__14 = 0x0;
			func_0x026009b8(&this._g_5__14,0);
			this._gun_5__15 = 0x0;
			func_0x026009b8(&this._gun_5__15,0);
			this._what_5__18 = 0x0;
			func_0x026009b8(&this._what_5__18,0);
			this._poses_5__19 = 0x0;
			func_0x026009b8(&this._poses_5__19,0);
			this._support_5__21 = 0x0;
			func_0x026009b8(&this._support_5__21,0);
			this._key_5__13 = 0x0;
			func_0x026009b8(&this._key_5__13,0);
			uVar39 = this.__7__wrap11 + 1;
			this.__7__wrap11 = uVar39;
		code_r0x02a83d24:
			ppSVar30 = &this.__7__wrap10;
			pSVar27 = *ppSVar30;
			if (pSVar27 == null) goto code_r0x02a863c0;
			uVar2 = (uint)pSVar27.Length;
			if ((int)uVar39 < (int)uVar2) {
				if (uVar2 <= uVar39) goto code_r0x02a8666c;
				ppSVar32 = &this._key_5__13;
				*ppSVar32 = pSVar27[(int)uVar39];
				func_0x026009b8(ppSVar32);
				if (this._right_5__6 == null) goto code_r0x02a863c0;
				pWVar35 = this._net_5__7;
				pSVar8 = *ppSVar32;
				pUVar10 = UnityEngine_Component.get_transform(this._right_5__6);
				if (pUVar10 == null) goto code_r0x02a863c0;
				UVar124 = UnityEngine_Transform.get_position(pUVar10);
				if ((this._right_5__6 == null) || (pUVar10 = UnityEngine_Component.get_transform(this._right_5__6), pUVar10 == null)) goto code_r0x02a863c0;
				UVar128 = UnityEngine_Transform.get_rotation(pUVar10);
				SStack_248.value.stick.x = 0.0;
				SStack_248.value.stick.y = 0.0;
				SStack_248.hasValue = false;
				SStack_248._1_3_ = 0;
				SStack_248.value.grip = 0.0;
				SStack_248.value.trigger = 0.0;
				SStack_248.value.primary = false;
				SStack_248.value.secondary = false;
				SStack_248.value._10_2_ = 0;
				uStack_d0 = 0;
				uStack_d8 = 0;
				uStack_c9 = 0;
				uStack_c8 = 0;
				if (pWVar35 == null) goto code_r0x02a863c0;
				WStack_380.exactPose = true;
				WStack_380.insertMag = 0x0;
				WStack_380.holdStill = false;
				WStack_380._1_3_ = 0;
				WStack_380.tag = 0;
				WStack_380.chambered = false;
				WStack_380._17_3_ = 0;
				WStack_380.rounds = 0;
				WStack_380.grabWith._1_7_ = 0;
				WStack_380._25_8_ = 0;
				res = 0x0;
				WStack_380.reserve._0_1_ = 0;
				WStack_380._41_7_ = 0;
				pWVar11 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar35,pSVar8,UVar124,UVar128,&WStack_380);
				ppWVar43 = &this._g_5__14;
				*ppWVar43 = pWVar11;
				func_0x026009b8(ppWVar43);
				if ((*ppWVar43 == null) || (this._right_5__6 == null)) goto code_r0x02a863c0;
				Wardraft_Interaction_HandGrabber.ForceGrab(this._right_5__6, (*ppWVar43)._Grabbable_k__BackingField);
				if ((*ppWVar43 == null) || (pWVar21 = (*ppWVar43)._Gun_k__BackingField, pWVar21 == null)) goto code_r0x02a863c0;
				ppWVar36 = &this._gun_5__15;
				*ppWVar36 = pWVar21.gun;
				func_0x026009b8(ppWVar36);
				this._bad_5__16 = 0;
				this._n_5__17 = 0;
				this._what_5__18 = "";
				func_0x026009b8(&this._what_5__18);
				pSVar12 =  func_0x02600adc(System_ValueTuple<Vector3,_Vector3>___TypeInfo,6);
				uVar85._0_4_ = (this._fwd_5__9).x;
				uVar85._4_4_ = (this._fwd_5__9).y;
				fVar93 = (this._fwd_5__9).z;
				fVar101 = (float)(undefined4)uVar85 * 0.4;
				fVar104 = (float)uVar85._4_4_ * 0.4;
				fVar105 = fVar93 * 0.4;
				fVar65 = (float)uVar85._4_4_;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					uVar85 = (ulong)(uint)(this._fwd_5__9).x;
					fVar93 = (this._fwd_5__9).z;
					fVar65 = (this._fwd_5__9).y;
				}
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar63 = (pUVar24.upVector).x;
				uVar69 = (pUVar24.upVector).y;
				UVar124.x = fVar101 + (float)uVar63 * -0.1;
				SStack_c0.Item1.z = 0.0;
				SStack_c0.Item2.x = 0.0;
				UVar124.z = fVar105 - (pUVar24.upVector).z * 0.1;
				SStack_c0.Item1.x = 0.0;
				SStack_c0.Item1.y = 0.0;
				SStack_c0.Item2.y = 0.0;
				SStack_c0.Item2.z = 0.0;
				UVar124.y = fVar104 + (float)uVar69 * -0.1;
				item2.x = (undefined4)uVar85;
				item2.y = fVar65;
				item2.z = fVar93;
				System_ValueTuple<Vector3,_Vector3>.ctor(&SStack_c0,UVar124,item2, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
				if (pSVar12 == null) goto code_r0x02a863c0;
				uStack_398 = CONCAT44(SStack_c0.Item2.x,SStack_c0.Item1.z);
				uStack_3a0 = CONCAT44(SStack_c0.Item1.y,SStack_c0.Item1.x);
				uStack_390 = CONCAT44(SStack_c0.Item2.z,SStack_c0.Item2.y);
				if ((int)pSVar12.Length == 0) goto code_r0x02a8666c;
				uVar77 = NEON_fmov(0x3e800000,4);
				pSVar12[0].Item2.y = SStack_c0.Item2.y;
				pSVar12[0].Item2.z = SStack_c0.Item2.z;
				*(undefined8 *)&pSVar12[0].Item1.z = uStack_398;
				pSVar12[0].Item1.x = SStack_c0.Item1.x;
				pSVar12[0].Item1.y = SStack_c0.Item1.y;
				uVar86._0_4_ = (this._fwd_5__9).x;
				uVar86._4_4_ = (this._fwd_5__9).y;
				fVar105 = (this._fwd_5__9).z;
				uVar64 = (this._rt_5__10).x;
				uVar70 = (this._rt_5__10).y;
				fVar95 = (this._rt_5__10).z;
				fVar93 = (float)(undefined4)uVar86 * 0.3;
				fVar101 = (float)uVar86._4_4_ * 0.3;
				fVar104 = fVar105 * 0.3;
				fVar65 = (float)uVar86._4_4_;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					uVar86 = (ulong)(uint)(this._fwd_5__9).x;
					fVar105 = (this._fwd_5__9).z;
					fVar65 = (this._fwd_5__9).y;
				}
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar51 = (pUVar24.upVector).x;
				uVar59 = (pUVar24.upVector).y;
				item1.x = fVar93 + (float)uVar64 * (float)uVar77 + (float)uVar51 * -0.65;
				item1.z = (fVar104 + fVar95 * 0.25) - (pUVar24.upVector).z * 0.65;
				SStack_2d8.Item1.z = 0.0;
				SStack_2d8.Item2.x = 0.0;
				SStack_2d8.Item1.x = 0.0;
				SStack_2d8.Item1.y = 0.0;
				SStack_2d8.Item2.y = 0.0;
				SStack_2d8.Item2.z = 0.0;
				item1.y = fVar101 + (float)uVar70 * (float)((ulong)uVar77 >> 0x20) + (float)uVar59 * -0.65;
				item2_00.x = (undefined4)uVar86;
				item2_00.y = fVar65;
				item2_00.z = fVar105;
				System_ValueTuple<Vector3,_Vector3>.ctor(&SStack_2d8,item1,item2_00, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
				uStack_3b0._0_4_ = SStack_2d8.Item2.y;
				uStack_3b0._4_4_ = SStack_2d8.Item2.z;
				UStack_3c0.z = SStack_2d8.Item1.z;
				fStack_3b4 = SStack_2d8.Item2.x;
				UStack_3c0.x = SStack_2d8.Item1.x;
				UStack_3c0.y = SStack_2d8.Item1.y;
				if ((uint)pSVar12.Length < 2) goto code_r0x02a8666c;
				pSVar12[1].Item2.y = SStack_2d8.Item2.y;
				pSVar12[1].Item2.z = SStack_2d8.Item2.z;
				*(undefined8 *)&pSVar12[1].Item1.z = SStack_2d8._8_8_;
				pSVar12[1].Item1.x = SStack_2d8.Item1.x;
				pSVar12[1].Item1.y = SStack_2d8.Item1.y;
				uVar87._0_4_ = (this._fwd_5__9).x;
				uVar87._4_4_ = (this._fwd_5__9).y;
				fVar105 = (this._fwd_5__9).z;
				uVar52 = (this._rt_5__10).x;
				uVar60 = (this._rt_5__10).y;
				fVar104 = (this._rt_5__10).z;
				fVar93 = (float)(undefined4)uVar87 * 0.2;
				fVar101 = (float)uVar87._4_4_ * 0.2;
				fVar95 = fVar105 * 0.2;
				fVar65 = (float)uVar87._4_4_;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					uVar87 = (ulong)(uint)(this._fwd_5__9).x;
					fVar105 = (this._fwd_5__9).z;
					fVar65 = (this._fwd_5__9).y;
				}
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar53 = (pUVar24.upVector).x;
				uVar61 = (pUVar24.upVector).y;
				item1_00.x = fVar93 + (float)uVar52 * 0.1 + (float)uVar53 * -0.35;
				item1_00.z = (fVar95 + fVar104 * 0.1) - (pUVar24.upVector).z * 0.35;
				SStack_308.Item1.z = 0.0;
				SStack_308.Item2.x = 0.0;
				SStack_308.Item1.x = 0.0;
				SStack_308.Item1.y = 0.0;
				SStack_308.Item2.y = 0.0;
				SStack_308.Item2.z = 0.0;
				item1_00.y = fVar101 + (float)uVar60 * 0.1 + (float)uVar61 * -0.35;
				item2_01.x = (undefined4)uVar87;
				item2_01.y = fVar65;
				item2_01.z = fVar105;
				System_ValueTuple<Vector3,_Vector3>.ctor(&SStack_308,item1_00,item2_01, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
				aUStack_3e0[1].y = SStack_308.Item2.y;
				aUStack_3e0[1].z = SStack_308.Item2.z;
				aUStack_3e0[0].z = SStack_308.Item1.z;
				aUStack_3e0[1].x = SStack_308.Item2.x;
				aUStack_3e0[0].x = SStack_308.Item1.x;
				aUStack_3e0[0].y = SStack_308.Item1.y;
				if ((uint)pSVar12.Length < 3) goto code_r0x02a8666c;
				pSVar12[2].Item2.y = SStack_308.Item2.y;
				pSVar12[2].Item2.z = SStack_308.Item2.z;
				*(undefined8 *)&pSVar12[2].Item1.z = SStack_308._8_8_;
				pSVar12[2].Item1.x = SStack_308.Item1.x;
				pSVar12[2].Item1.y = SStack_308.Item1.y;
				uVar54 = (this._rt_5__10).x;
				uVar62 = (this._rt_5__10).y;
				fVar65 = (this._rt_5__10).z;
				pUVar1 = &UnityEngine_Vector3.upVector;
				uVar84 = pUVar1.x;
				uVar90 = pUVar1.y;
				item1_01.x = (float)uVar54 * 0.2 + (float)uVar84 * 0.05;
				item1_01.z = fVar65 * 0.2 + (UnityEngine_Vector3.upVector).z * 0.05;
				SStack_338.Item1.z = 0.0;
				SStack_338.Item2.x = 0.0;
				SStack_338.Item1.x = 0.0;
				SStack_338.Item1.y = 0.0;
				SStack_338.Item2.y = 0.0;
				SStack_338.Item2.z = 0.0;
				item1_01.y = (float)uVar62 * 0.2 + (float)uVar90 * 0.05;
				System_ValueTuple<Vector3,_Vector3>.ctor(&SStack_338,item1_01,*pUVar1, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
				aUStack_400[1].y = SStack_338.Item2.y;
				aUStack_400[1].z = SStack_338.Item2.z;
				aUStack_400[0].z = SStack_338.Item1.z;
				aUStack_400[1].x = SStack_338.Item2.x;
				aUStack_400[0].x = SStack_338.Item1.x;
				aUStack_400[0].y = SStack_338.Item1.y;
				if ((uint)pSVar12.Length < 4) goto code_r0x02a8666c;
				pSVar12[3].Item2.y = SStack_338.Item2.y;
				pSVar12[3].Item2.z = SStack_338.Item2.z;
				*(undefined8 *)&pSVar12[3].Item1.z = SStack_338._8_8_;
				pSVar12[3].Item1.x = SStack_338.Item1.x;
				pSVar12[3].Item1.y = SStack_338.Item1.y;
				uVar108._0_4_ = (this._fwd_5__9).x;
				uVar108._4_4_ = (this._fwd_5__9).y;
				fVar101 = (this._fwd_5__9).z;
				uVar122._0_4_ = (this._rt_5__10).x;
				uVar122._4_4_ = (this._rt_5__10).y;
				fVar104 = (this._rt_5__10).z;
				uVar77 = uVar108;
				uVar56 = uVar122;
				fVar65 = fVar101;
				fVar93 = fVar104;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					uVar77._0_4_ = (this._fwd_5__9).x;
					uVar77._4_4_ = (this._fwd_5__9).y;
					fVar65 = (this._fwd_5__9).z;
					uVar56._0_4_ = (this._rt_5__10).x;
					uVar56._4_4_ = (this._rt_5__10).y;
					fVar93 = (this._rt_5__10).z;
				}
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar106 = (pUVar24.upVector).x;
				uVar109 = (pUVar24.upVector).y;
				fVar105 = (pUVar24.upVector).z;
				uVar92._0_4_ = (float)uVar77 + (float)uVar56;
				uVar92._4_4_ = (float)((ulong)uVar77 >> 0x20) + (float)((ulong)uVar56 >> 0x20);
				fVar65 = fVar65 + fVar93;
				uStack_148 = CONCAT44(uStack_148._4_4_,fVar65);
				auStack_150 = (undefined1  [8])uVar92;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				item1_02.x = (float)(undefined4)uVar108 * 0.35 + (float)(undefined4)uVar122 * 0.1 + (float)uVar106 * -0.2;
				item1_02.y = (float)uVar108._4_4_ * 0.35 + (float)uVar122._4_4_ * 0.1 + (float)uVar109 * -0.2;
				fVar93 = SQRT(fVar65 * fVar65 + (float)uVar92 * (float)uVar92 + uVar92._4_4_ * uVar92._4_4_);
				if (fVar93 <= 1e-05) {
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar95 = (pUVar24.zeroVector).x;
					fVar91 = (pUVar24.zeroVector).y;
					fVar65 = (pUVar24.zeroVector).z;
				}
				else {
					fVar95 = (float)uVar92 / fVar93;
					fVar91 = uVar92._4_4_ / fVar93;
					fVar65 = fVar65 / fVar93;
				}
				SStack_418.Item1.x = 0.0;
				SStack_418.Item1.y = 0.0;
				SStack_418.Item1.z = 0.0;
				SStack_418.Item2.x = 0.0;
				SStack_418.Item2.y = 0.0;
				SStack_418.Item2.z = 0.0;
				item1_02.z = fVar101 * 0.35 + fVar104 * 0.1 + fVar105 * -0.2;
				item2_02.y = fVar91;
				item2_02.x = fVar95;
				item2_02.z = fVar65;
				System_ValueTuple<Vector3,_Vector3>.ctor(&SStack_418,item1_02,item2_02, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
				aUStack_430[1].y = SStack_418.Item2.y;
				aUStack_430[1].z = SStack_418.Item2.z;
				aUStack_430[0].z = SStack_418.Item1.z;
				aUStack_430[1].x = SStack_418.Item2.x;
				aUStack_430[0].x = SStack_418.Item1.x;
				aUStack_430[0].y = SStack_418.Item1.y;
				if ((uint)pSVar12.Length < 5) goto code_r0x02a8666c;
				pSVar12[4].Item2.y = SStack_418.Item2.y;
				pSVar12[4].Item2.z = SStack_418.Item2.z;
				*(undefined8 *)&pSVar12[4].Item1.z = SStack_418._8_8_;
				pSVar12[4].Item1.x = SStack_418.Item1.x;
				pSVar12[4].Item1.y = SStack_418.Item1.y;
				fVar104 = (this._fwd_5__9).x;
				fVar105 = (this._fwd_5__9).y;
				fVar95 = (this._fwd_5__9).z;
				fVar65 = fVar104;
				fVar93 = fVar105;
				fVar101 = fVar95;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					fVar65 = (this._fwd_5__9).x;
					fVar93 = (this._fwd_5__9).y;
					fVar101 = (this._fwd_5__9).z;
				}
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar102 = (pUVar24.upVector).x;
				fVar107 = (pUVar24.upVector).y;
				fVar91 = (pUVar24.upVector).z;
				fVar65 = fVar65 - fVar102;
				fVar93 = fVar93 - fVar107;
				fVar101 = fVar101 - fVar91;
				auStack_150._4_4_ = fVar93;
				auStack_150._0_4_ = fVar65;
				uStack_148 = CONCAT44(uStack_148._4_4_,fVar101);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar55 = SQRT(fVar101 * fVar101 + fVar65 * fVar65 + fVar93 * fVar93);
				if (fVar55 <= 1e-05) {
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar65 = (pUVar24.zeroVector).x;
					fVar93 = (pUVar24.zeroVector).y;
					fVar101 = (pUVar24.zeroVector).z;
				}
				else {
					fVar65 = fVar65 / fVar55;
					fVar93 = fVar93 / fVar55;
					fVar101 = fVar101 / fVar55;
				}
				SStack_448.Item1.x = 0.0;
				SStack_448.Item1.y = 0.0;
				SStack_448.Item1.z = 0.0;
				SStack_448.Item2.x = 0.0;
				SStack_448.Item2.y = 0.0;
				SStack_448.Item2.z = 0.0;
				item1_03.y = fVar105 * 0.35 - fVar107 * 0.3;
				item1_03.x = fVar104 * 0.35 - fVar102 * 0.3;
				item1_03.z = fVar95 * 0.35 - fVar91 * 0.3;
				item2_03.y = fVar93;
				item2_03.x = fVar65;
				item2_03.z = fVar101;
				System_ValueTuple<Vector3,_Vector3>.ctor(&SStack_448,item1_03,item2_03, Method_System_ValueTuple<Vector3,_Vector3>__ctor__);
				if ((uint)pSVar12.Length < 6) goto code_r0x02a8666c;
				pSVar12[5].Item2.y = SStack_448.Item2.y;
				pSVar12[5].Item2.z = SStack_448.Item2.z;
				*(undefined8 *)&pSVar12[5].Item1.z = SStack_448._8_8_;
				pSVar12[5].Item1.x = SStack_448.Item1.x;
				pSVar12[5].Item1.y = SStack_448.Item1.y;
				this._poses_5__19 = pSVar12;
				func_0x026009b8(&this._poses_5__19,pSVar12);
				if ((this._g_5__14 == null) || (pWVar25 = this._g_5__14._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a863c0;
				pUVar10 = pWVar25.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar18 = 0x0;
				bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar5) {
					if ((*ppWVar43 == null) || (pWVar25 = (*ppWVar43)._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a863c0;
					pUVar10 = pWVar25.snapPoint;
				}
				else {
					if (this._right_5__6 == null) goto code_r0x02a863c0;
					pUVar10 = UnityEngine_Component.get_transform(this._right_5__6);
				}
				if (pUVar10 == null) goto code_r0x02a863c0;
				UVar124 = UnityEngine_Transform.get_position(pUVar10);
				if ((*ppWVar36 == null) || (pUVar10 = (*ppWVar36).muzzle, pUVar10 == null)) goto code_r0x02a863c0;
				UVar127 = UnityEngine_Transform.get_position(pUVar10);
				fVar101 = UVar124.x - UVar127.x;
				fVar65 = UVar124.y - UVar127.y;
				fVar93 = UVar124.z - UVar127.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.__7__wrap21 = this._poses_5__19;
				this._reach_5__20 = SQRT(fVar93 * fVar93 + fVar101 * fVar101 + fVar65 * fVar65);
				func_0x026009b8(&this.__7__wrap21);
				uVar39 = 0;
				this.__7__wrap22 = 0;
		code_r0x02a85e04:
				ppSVar37 = &this.__7__wrap21;
				pSVar12 = *ppSVar37;
				if (pSVar12 == null) goto code_r0x02a863c0;
				uVar2 = (uint)pSVar12.Length;
				if ((int)uVar39 < (int)uVar2) {
					if (uVar2 <= uVar39) goto code_r0x02a8666c;
					if (this._cam_5__8 == null) goto code_r0x02a863c0;
					pWVar34 = this._right_5__6;
					pWVar38 = this._gun_5__15;
					pUVar1 = &pSVar12[(int)uVar39].Item2;
					fVar104 = pUVar1.x;
					fVar101 = pSVar12[(int)uVar39].Item2.y;
					fVar93 = pSVar12[(int)uVar39].Item2.z;
					UVar124 = *pUVar1;
					fVar95 = pSVar12[(int)uVar39].Item1.y;
					fVar105 = pSVar12[(int)uVar39].Item1.z;
					fVar91 = pSVar12[(int)uVar39].Item1.x;
					UVar127 = UnityEngine_Transform.get_position(this._cam_5__8);
					fVar65 = this._reach_5__20;
					if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					muzzleAt.y = fVar95 + UVar127.y + fVar101 * fVar65;
					muzzleAt.x = fVar91 + UVar127.x + fVar104 * fVar65;
					muzzleAt.z = fVar105 + UVar127.z + fVar93 * fVar65;
					pSVar9 = Wardraft_Dev_MuzzleInsideSelfTest.Aim(pWVar34,pWVar38,muzzleAt,UVar124,pWVar18);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar6 = 7;
					break;
				}
				this.__7__wrap21 = 0x0;
				func_0x026009b8(ppSVar37,0);
				if (this._gun_5__15 == null) goto code_r0x02a863c0;
				ppWVar44 = &this._support_5__21;
				*ppWVar44 = this._gun_5__15.foregrip;
				func_0x026009b8(ppWVar44);
				if (*ppWVar44 == null) {
					if (this._gun_5__15 == null) goto code_r0x02a863c0;
					pWVar46 = this._gun_5__15.slide;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar19 = 0x0;
					bVar5 = UnityEngine_Object.op_Inequality(pWVar46,null);
					if (bVar5) {
						if ((this._gun_5__15 == null) || (pWVar46 = this._gun_5__15.slide, pWVar46 == null)) goto code_r0x02a863c0;
						if (pWVar46.actsAsForegrip != false) {
							*ppWVar44 = pWVar46;
							func_0x026009b8(ppWVar44);
						}
					}
					if (*ppWVar44 == null) {
						if (this._cam_5__8 == null) goto code_r0x02a863c0;
						pWVar34 = this._right_5__6;
						pWVar38 = this._gun_5__15;
						UVar124 = UnityEngine_Transform.get_position(this._cam_5__8);
						uVar88._0_4_ = (this._fwd_5__9).x;
						uVar88._4_4_ = (this._fwd_5__9).y;
						fVar105 = (this._fwd_5__9).z;
						fVar104 = fVar105 * 0.4;
						fVar93 = (float)(undefined4)uVar88 * 0.4;
						fVar101 = (float)uVar88._4_4_ * 0.4;
						fVar65 = (float)uVar88._4_4_;
						if (cRam0000000005e09137 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09137 = '\x01';
							uVar88 = (ulong)(uint)(this._fwd_5__9).x;
							fVar105 = (this._fwd_5__9).z;
							fVar65 = (this._fwd_5__9).y;
						}
						pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar66 = (pUVar24.upVector).x;
						uVar71 = (pUVar24.upVector).y;
						fVar95 = (pUVar24.upVector).z;
						muzzleAt_01.x = UVar124.x + fVar93 + (float)uVar66 * -0.1;
						muzzleAt_01.y = UVar124.y + fVar101 + (float)uVar71 * -0.1;
						if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						muzzleAt_01.z = (UVar124.z + fVar104) - fVar95 * 0.1;
						dir.x = (undefined4)uVar88;
						dir.y = fVar65;
						dir.z = fVar105;
						pSVar9 = Wardraft_Dev_MuzzleInsideSelfTest.Aim(pWVar34,pWVar38,muzzleAt_01,dir,pMVar19);
						this.__2__current = pSVar9;
						func_0x026009b8(&this.__2__current,pSVar9);
						this.__1__state = 10;
						goto code_r0x02a86624;
					}
				}
				pWVar34 = this._left_5__5;
				SStack_248.value.trigger = 0.0;
				SStack_248.value.primary = false;
				SStack_248.value.secondary = false;
				SStack_248.value._10_2_ = 0;
				SStack_248.hasValue = false;
				SStack_248._1_3_ = 0;
				SStack_248.value.grip = 0.0;
				SStack_248.value.stick.x = 0.0;
				SStack_248.value.stick.y = 0.0;
				SStack_c0.Item1.x = 1.0;
				SStack_c0.Item2.x = 0.0;
				SStack_c0.Item2.y = 0.0;
				SStack_c0.Item1.y = 0.0;
				SStack_c0.Item1.z = 0.0;
				pWVar18 =  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_248,&SStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar34 == null) goto code_r0x02a863c0;
				(pWVar34._Simulated_k__BackingField).value.stick = SStack_248.value.stick;
				(pWVar34._Simulated_k__BackingField).value.trigger = SStack_248.value.trigger;
				(pWVar34._Simulated_k__BackingField).value.primary = SStack_248.value.primary;
				(pWVar34._Simulated_k__BackingField).value.secondary = SStack_248.value.secondary;
				*(undefined2 *)&(pWVar34._Simulated_k__BackingField).value.field_0xa = SStack_248.value._10_2_;
				(pWVar34._Simulated_k__BackingField).hasValue = SStack_248.hasValue;
				*(undefined3 *)&(pWVar34._Simulated_k__BackingField).field_0x1 = SStack_248._1_3_;
				(pWVar34._Simulated_k__BackingField).value.grip = SStack_248.value.grip;
				this.__7__wrap21 = this._poses_5__19;
				func_0x026009b8(ppSVar37);
				uVar39 = 0;
				this.__7__wrap22 = 0;
		code_r0x02a85fe0:
				pSVar12 = this.__7__wrap21;
				if (pSVar12 == null) goto code_r0x02a863c0;
				uVar2 = (uint)pSVar12.Length;
				if ((int)uVar39 < (int)uVar2) {
					if (uVar2 <= uVar39) goto code_r0x02a8666c;
					if (this._cam_5__8 == null) goto code_r0x02a863c0;
					pWVar34 = this._right_5__6;
					pWVar38 = this._gun_5__15;
					pUVar1 = &pSVar12[(int)uVar39].Item2;
					fVar104 = pUVar1.x;
					fVar101 = pSVar12[(int)uVar39].Item2.y;
					fVar93 = pSVar12[(int)uVar39].Item2.z;
					UVar124 = *pUVar1;
					fVar95 = pSVar12[(int)uVar39].Item1.y;
					fVar105 = pSVar12[(int)uVar39].Item1.z;
					fVar91 = pSVar12[(int)uVar39].Item1.x;
					UVar127 = UnityEngine_Transform.get_position(this._cam_5__8);
					fVar65 = this._reach_5__20;
					if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					muzzleAt_00.y = fVar95 + UVar127.y + fVar101 * fVar65;
					muzzleAt_00.x = fVar91 + UVar127.x + fVar104 * fVar65;
					muzzleAt_00.z = fVar105 + UVar127.z + fVar93 * fVar65;
					pSVar9 = Wardraft_Dev_MuzzleInsideSelfTest.Aim(pWVar34,pWVar38,muzzleAt_00,UVar124,pWVar18);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar6 = 8;
				}
				else {
					this.__7__wrap21 = 0x0;
					func_0x026009b8(&this.__7__wrap21,0);
					pWVar34 = this._left_5__5;
					SStack_248.value.trigger = 0.0;
					SStack_248.value.primary = false;
					SStack_248.value.secondary = false;
					SStack_248.value._10_2_ = 0;
					SStack_248.hasValue = false;
					SStack_248._1_3_ = 0;
					SStack_248.value.grip = 0.0;
					SStack_248.value.stick.x = 0.0;
					SStack_248.value.stick.y = 0.0;
					SStack_c0.Item1.z = 0.0;
					SStack_c0.Item2.x = 0.0;
					SStack_c0.Item1.x = 0.0;
					SStack_c0.Item1.y = 0.0;
					SStack_c0.Item2.y = 0.0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_248,&SStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar34 == null) goto code_r0x02a863c0;
					(pWVar34._Simulated_k__BackingField).value.stick = SStack_248.value.stick;
					(pWVar34._Simulated_k__BackingField).value.trigger = SStack_248.value.trigger;
					(pWVar34._Simulated_k__BackingField).value.primary = SStack_248.value.primary;
					(pWVar34._Simulated_k__BackingField).value.secondary = SStack_248.value.secondary;
					*(undefined2 *)&(pWVar34._Simulated_k__BackingField).value.field_0xa = SStack_248.value._10_2_;
					(pWVar34._Simulated_k__BackingField).hasValue = SStack_248.hasValue;
					*(undefined3 *)&(pWVar34._Simulated_k__BackingField).field_0x1 = SStack_248._1_3_;
					(pWVar34._Simulated_k__BackingField).value.grip = SStack_248.value.grip;
		code_r0x02a86108:
					iVar6 = this._bad_5__16;
					args = func_0x02600adc(object___TypeInfo,4);
					if (args == null) goto code_r0x02a863c0;
					pSVar8 = this._key_5__13;
					if ((pSVar8 != null) && (lVar17 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar17 == 0))
					{
		code_r0x02a863b4:
						uVar77 = func_0x02600cac();
						FUN_02600b5c(uVar77,0);
					}
					if ((int)args.Length == 0) {
		code_r0x02a8666c:
						ThrowIndexOutOfRangeException();
					}
					args[0] = pSVar8;
					func_0x026009b8(args.m_Items,pSVar8);
					SStack_248._0_4_ = this._n_5__17;
					pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_248);
					if ((pIVar7 != null) && (lVar17 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02a863b4;
					if ((uint)args.Length < 2) goto code_r0x02a8666c;
					args[1] = pIVar7;
					func_0x026009b8(args.m_Items + 1,pIVar7);
					SStack_c0.Item1.x = (float)this._bad_5__16;
					pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_c0);
					if ((pIVar7 != null) && (lVar17 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02a863b4;
					if ((uint)args.Length < 3) goto code_r0x02a8666c;
					args[2] = pIVar7;
					func_0x026009b8(args.m_Items + 2,pIVar7);
					pSVar8 = this._what_5__18;
					if ((pSVar8 != null) && (lVar17 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x02a863b4;
					if ((uint)args.Length < 4) goto code_r0x02a8666c;
					args[3] = pSVar8;
					func_0x026009b8(args.m_Items + 3,pSVar8);
					pSVar8 = System_String.Format("{0}: {1} normal holds, {2} counted as inside a body{3}",args);
					if (__this_01 == null) goto code_r0x02a863c0;
					Wardraft_Dev_MuzzleInsideSelfTest.Check(__this_01,iVar6 == 0,pSVar8,res);
					if (this._right_5__6 == null) goto code_r0x02a863c0;
					Wardraft_Interaction_HandGrabber.DropHeld(this._right_5__6);
					if (this._net_5__7 == null) goto code_r0x02a863c0;
					Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__7,this._g_5__14);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar6 = 0xc;
				}
				this.__1__state = iVar6;
			}
			else {
				*ppSVar30 = 0x0;
				func_0x026009b8(ppSVar30,0);
				if ((__this_01 == null) || (__this_01.report == null)) goto code_r0x02a863c0;
				System_Text_StringBuilder.AppendLine(__this_01.report,"-- D. real trigger pulls");
				if (this._left_5__5 == null) goto code_r0x02a863c0;
				pUVar10 = UnityEngine_Component.get_transform(this._left_5__5);
				if (this._cam_5__8 == null) goto code_r0x02a863c0;
				UVar124 = UnityEngine_Transform.get_position(this._cam_5__8);
				uVar116 = (this._fwd_5__9).x;
				uVar119 = (this._fwd_5__9).y;
				fVar65 = (this._fwd_5__9).z;
				uVar110 = (this._rt_5__10).x;
				uVar113 = (this._rt_5__10).y;
				fVar93 = (this._rt_5__10).z;
				if (pUVar10 == null) goto code_r0x02a863c0;
				pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar94 = (pUVar24.upVector).x;
				uVar98 = (pUVar24.upVector).y;
				value.x = UVar124.x + (float)uVar116 * 0.35 + (float)uVar110 * -0.15 + (float)uVar94 * -0.3;
				value.z = UVar124.z + fVar65 * 0.35 + fVar93 * -0.15 + (pUVar24.upVector).z * -0.3;
				value.y = UVar124.y + (float)uVar119 * 0.35 + (float)uVar113 * -0.15 + (float)uVar98 * -0.3;
				UnityEngine_Transform.set_position(pUVar10,value);
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,0.2);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				iVar6 = 0xd;
		code_r0x02a8448c:
				this.__1__state = iVar6;
			}
			goto code_r0x02a86624;
		case 0xd:
			this.__1__state = -1;
			if (__this_01 == null) goto code_r0x02a863c0;
			pSVar9 = Wardraft_Dev_MuzzleInsideSelfTest.RealShot(__this_01,this._net_5__7,this._core_5__2,this._me_5__3, this._right_5__6,"Glock","GlockMag",3, "Glock, muzzle inside your left forearm",false,in_stack_fffffffffffffac0);
			this.__2__current = pSVar9;
			func_0x026009b8(&this.__2__current,pSVar9);
			iVar6 = 0xe;
			break;
		case 0xe:
			this.__1__state = -1;
			if (__this_01 == null) goto code_r0x02a863c0;
			pSVar9 = Wardraft_Dev_MuzzleInsideSelfTest.RealShot(__this_01,this._net_5__7,this._core_5__2,this._me_5__3, this._right_5__6,"TEC9","TEC9Mag",1, "TEC-9, muzzle inside your chest",false,in_stack_fffffffffffffac0);
			this.__2__current = pSVar9;
			func_0x026009b8(&this.__2__current,pSVar9);
			iVar6 = 0xf;
			goto code_r0x02a83bb0;
		case 0xf:
			this.__1__state = -1;
			if (__this_01 == null) goto code_r0x02a863c0;
			pSVar9 = Wardraft_Dev_MuzzleInsideSelfTest.RealShot(__this_01,this._net_5__7,this._core_5__2,this._me_5__3, this._right_5__6,"Glock","GlockMag",0, "Glock, muzzle inside your head",true,in_stack_fffffffffffffac0);
			this.__2__current = pSVar9;
			func_0x026009b8(&this.__2__current,pSVar9);
			iVar6 = 0x10;
		code_r0x02a83bb0:
			bVar5 = true;
			this.__1__state = iVar6;
			goto LAB_02a86628;
		case 0x10:
			this.__1__state = -1;
		code_r0x02a83904:
			pWVar34 = this._right_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar34,null);
			if (bVar5) {
				pWVar34 = this._right_5__6;
				SStack_248.value.trigger = 0.0;
				SStack_248.value.primary = false;
				SStack_248.value.secondary = false;
				SStack_248.value._10_2_ = 0;
				SStack_248.hasValue = false;
				SStack_248._1_3_ = 0;
				SStack_248.value.grip = 0.0;
				SStack_248.value.stick.x = 0.0;
				SStack_248.value.stick.y = 0.0;
				if (pWVar34 == null) goto code_r0x02a863c0;
				(pWVar34._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar34._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar34._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar34._Simulated_k__BackingField).value.primary = false;
				(pWVar34._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar34._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar34._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar34._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar34._Simulated_k__BackingField).value.grip = 0.0;
			}
			pWVar34 = this._left_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar34,null);
			if (bVar5) {
				pWVar34 = this._left_5__5;
				SStack_248.value.trigger = 0.0;
				SStack_248.value.primary = false;
				SStack_248.value.secondary = false;
				SStack_248.value._10_2_ = 0;
				SStack_248.hasValue = false;
				SStack_248._1_3_ = 0;
				SStack_248.value.grip = 0.0;
				SStack_248.value.stick.x = 0.0;
				SStack_248.value.stick.y = 0.0;
				if (pWVar34 == null) goto code_r0x02a863c0;
				(pWVar34._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar34._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar34._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar34._Simulated_k__BackingField).value.primary = false;
				(pWVar34._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar34._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar34._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar34._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar34._Simulated_k__BackingField).value.grip = 0.0;
			}
			if (__this_01 == null) {
		code_r0x02a863c0:
				ThrowNullReferenceException();
			}
			pSVar29 = __this_01.report;
			pSVar8 = "ALL PASSED";
			if (__this_01.failures != 0) {
				SStack_248._0_4_ = __this_01.failures;
				pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_248);
				pSVar8 = System_String.Format("{0} FAILED",pIVar7);
			}
			if (pSVar29 == null) goto code_r0x02a863c0;
			System_Text_StringBuilder.AppendLine(pSVar29,pSVar8);
			pSVar29 = __this_01.report;
			if (pSVar29 == null) goto code_r0x02a863c0;
			pSVar8 =  (*(pSVar29.klass.vtable)._3_ToString.methodPtr) (pSVar29,(pSVar29.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo);
			}
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_MuzzleInsideSelfTest._LastReport_k__BackingField = pSVar8;
			func_0x026009b8(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo.static_fields,pSVar8);
			iVar6 = __this_01.failures;
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo;
			Wardraft_Dev_MuzzleInsideSelfTest._Failures_k__BackingField = iVar6;
			if ((pWVar13._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar13 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo;
			}
			pSVar8 = pWVar13.static_fields._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar8);
			bVar5 = Wardraft_Dev_MuzzleInsideSelfTest.keepSanity;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar5;
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = false;
			Wardraft_Dev_MuzzleInsideSelfTest._Running_k__BackingField = false;
			goto LAB_02a86628;
		}
		code_r0x02a86620:
		this.__1__state = iVar6;
		code_r0x02a86624:
		bVar5 = true;
		LAB_02a86628:
		if (*(long *)(lVar3 + 0x28) == lStack_a8) {
			return bVar5;
		}
		FUN_05699c00();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MuzzleInsideSelfTest_<Test>d__23_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class MuzzleInsideSelfTest : MonoBehaviour // TypeDefIndex: 1305
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static bool keepSanity; // 0x9
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private static readonly string[] Guns; // 0x10
	private Random rnd; // 0x30
	private static readonly RaycastHit[] headHits; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleInsideSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MuzzleInsideSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleInsideSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleInsideSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleInsideSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MuzzleInsideSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MuzzleInsideSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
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

		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MuzzleInsideSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_MuzzleInsideSelfTest.Test(this,method);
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
		Wardraft_Dev_MuzzleInsideSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_MuzzleInsideSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo.static_fields;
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

	private float R()
	{
		double dVar1;
		System_Random_o *pSVar2;

		pSVar2 = this.rnd;
		if (pSVar2 != null) {
			dVar1 = (double)(*(pSVar2.klass.vtable)._8_NextDouble.methodPtr) (pSVar2,(pSVar2.klass.vtable)._8_NextDouble.method);
			return (float)dVar1;
		}
		ThrowNullReferenceException();
	}

	private Vector3 RandDir()
	{
		double dVar1;
		double dVar2;
		double dVar3;
		System_Random_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;

		while (pSVar4 = this.rnd, pSVar4 != null) {
			dVar3 = (double)(*(pSVar4.klass.vtable)._8_NextDouble.methodPtr) (pSVar4,(pSVar4.klass.vtable)._8_NextDouble.method);
			pSVar4 = this.rnd;
			method = extraout_x1;
			if (pSVar4 == null) break;
			dVar1 = (double)(*(pSVar4.klass.vtable)._8_NextDouble.methodPtr) (pSVar4,(pSVar4.klass.vtable)._8_NextDouble.method);
			pSVar4 = this.rnd;
			method = extraout_x1_00;
			if (pSVar4 == null) break;
			dVar2 = (double)(*(pSVar4.klass.vtable)._8_NextDouble.methodPtr) (pSVar4,(pSVar4.klass.vtable)._8_NextDouble.method);
			fVar7 = (float)dVar3 + (float)dVar3 + -1.0;
			fVar6 = (float)dVar1 + (float)dVar1 + -1.0;
			fVar8 = (float)dVar2 + (float)dVar2 + -1.0;
			fVar9 = fVar7 * fVar7 + fVar6 * fVar6 + fVar8 * fVar8;
			method = extraout_x1_01;
			if ((fVar9 <= 1.0) && (0.01 <= fVar9)) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar9 = SQRT(fVar9);
				if (fVar9 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar7 = (pUVar5.zeroVector).x;
					fVar6 = (pUVar5.zeroVector).y;
					fVar8 = (pUVar5.zeroVector).z;
				}
				else {
					fVar7 = fVar7 / fVar9;
					fVar6 = fVar6 / fVar9;
					fVar8 = fVar8 / fVar9;
				}
				UVar10.y = fVar6;
				UVar10.x = fVar7;
				UVar10.z = fVar8;
				return UVar10;
			}
		}
		ThrowNullReferenceException(0,method);
	}

	private Vector3 RandIn(float radius)
	{
		double dVar1;
		System_Random_o *pSVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;

		UVar4 = Wardraft_Dev_MuzzleInsideSelfTest.RandDir(this,method);
		pSVar2 = this.rnd;
		if (pSVar2 != null) {
			dVar1 = (double)(*(pSVar2.klass.vtable)._8_NextDouble.methodPtr) (pSVar2,(pSVar2.klass.vtable)._8_NextDouble.method);
			fVar3 = SQRT((float)dVar1);
			UVar5.x = UVar4.x * radius * fVar3;
			UVar5.y = UVar4.y * radius * fVar3;
			UVar5.z = UVar4.z * radius * fVar3;
			return UVar5;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MuzzleInsideSelfTest.<Test>d__23))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleInsideSelfTest_<Test>d__23_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static bool FindNow(Gun gun, HandGrabber hand, PlayerCombatState me, out MuzzleBodyHit.Result res)
	{
		bool bVar1;
		int ignoreOwnParts;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *this;
		Wardraft_Combat_PlayerHitboxes_o *ownBody;
		UnityEngine_Object_o *x_00;
		UnityEngine_Vector3_o grip;
		UnityEngine_Vector3_o muzzle;
		UnityEngine_Vector3_o direction;

		if (gun == null) goto LAB_02a7d168;
		x =  UnityEngine_Component.GetComponent<object>(gun, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02a7d168;
			x_00 = x[1].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar1) goto LAB_02a7d07c;
			this = x[1].monitor;
		}
		else {
		LAB_02a7d07c:
			if (hand == null) goto LAB_02a7d168;
			this = UnityEngine_Component.get_transform(hand);
		}
		if (this != null) {
			grip = UnityEngine_Transform.get_position(this);
			if (gun.muzzle != null) {
				muzzle = UnityEngine_Transform.get_position(gun.muzzle);
				if ((gun.muzzle != null) && (direction = UnityEngine_Transform.get_forward(gun.muzzle), me != null)) {
					ownBody = me.hitboxes;
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ignoreOwnParts = Wardraft_Combat_MuzzleBodyHit.HoldingHandMask(gun);
					bVar1 = Wardraft_Combat_MuzzleBodyHit.Find(grip,muzzle,direction,ownBody,ignoreOwnParts,res);
					return bVar1;
				}
			}
		}
		LAB_02a7d168:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MuzzleInsideSelfTest.<RealShot>d__25))]
	private IEnumerator RealShot(ItemNetwork net, CombatNetwork core, PlayerCombatState me, HandGrabber right, string key, string magKey, int part, string what, bool head)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleInsideSelfTest_<RealShot>d__25_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_MuzzleInsideSelfTest_o **)&__this_00[3].field_0x10 = this;
		func_0x026009b8(&__this_00[3].field_0x10,this);
		*(Wardraft_Network_Items_ItemNetwork_o **)&__this_00[1].field_0x10 = net;
		func_0x026009b8(&__this_00[1].field_0x10,net);
		__this_00[1].monitor = core;
		func_0x026009b8(&__this_00[1].monitor,core);
		__this_00[3].klass = me;
		func_0x026009b8(__this_00 + 3,me);
		__this_00[2].monitor = right;
		func_0x026009b8(&__this_00[2].monitor,right);
		*(System_String_o **)&__this_00[2].field_0x10 = key;
		func_0x026009b8(&__this_00[2].field_0x10,key);
		__this_00[2].klass = magKey;
		func_0x026009b8(__this_00 + 2,magKey);
		*(int *)&__this_00[3].monitor = part;
		__this_00[4].klass = what;
		func_0x026009b8(__this_00 + 4,what);
		*(bool *)((long)&__this_00[3].monitor + 4) = head;
		return __this_00;
	}

	[IteratorStateMachine(typeof(MuzzleInsideSelfTest.<OtherPlayer>d__26))]
	private IEnumerator OtherPlayer(ItemNetwork net, HandGrabber right, PlayerCombatState me)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MuzzleInsideSelfTest_<OtherPlayer>d__26_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Network_Items_ItemNetwork_o **)&__this_00[1].field_0x10 = net;
		func_0x026009b8(&__this_00[1].field_0x10,net);
		__this_00[2].klass = right;
		func_0x026009b8(__this_00 + 2,right);
		return __this_00;
	}

	private static bool GunThroughHead(Vector3 grip, Vector3 muzzle)
	{
		uint uVar1;
		UnityEngine_Collider_o *this;
		Il2CppObject *pIVar2;
		UnityEngine_Collider_array *pUVar3;
		UnityEngine_RaycastHit_array *pUVar4;
		ulong uVar5;
		uint uVar6;
		long lVar7;
		float maxDistance;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o direction;

		fVar10 = muzzle.x - grip.x;
		fVar8 = muzzle.y - grip.y;
		fVar9 = muzzle.z - grip.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		maxDistance = SQRT(fVar9 * fVar9 + fVar10 * fVar10 + fVar8 * fVar8);
		if (0.0001 <= maxDistance) {
			if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar4 = Wardraft_Dev_MuzzleInsideSelfTest.headHits;
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo);
			}
			uVar1 = Wardraft_Combat_Hitbox.get_Layer();
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			direction.y = fVar8 / maxDistance;
			direction.x = fVar10 / maxDistance;
			direction.z = fVar9 / maxDistance;
			uVar1 = UnityEngine_Physics.RaycastNonAlloc(grip,direction,pUVar4,maxDistance,1 << (ulong)(uVar1 & 0x1f),2);
			if (0 < (int)uVar1) {
				uVar5 = 0;
				lVar7 = 0x20;
				do {
					if ((Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar4 = Wardraft_Dev_MuzzleInsideSelfTest.headHits;
					if (pUVar4 == null) goto LAB_02a7d684;
					if ((uint)pUVar4.Length <= uVar5) goto LAB_02a7d688;
					this = UnityEngine_RaycastHit.get_collider(((long)pUVar4.m_Items + lVar7 + -0x20));
					if (this == null) goto LAB_02a7d684;
					pIVar2 = UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Hitbox>__);
					if ((pIVar2 != null) && (*(char *)&pIVar2[2].klass == '\x01')) {
						return true;
					}
					uVar5 = uVar5 + 1;
					lVar7 = lVar7 + 0x2c;
				} while (uVar1 != uVar5);
			}
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar1 = Wardraft_Combat_Hitbox.get_Layer();
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			pUVar3 = UnityEngine_Physics.OverlapSphere(grip,0.002,1 << (ulong)(uVar1 & 0x1f),2);
			if (pUVar3 == null) {
		LAB_02a7d684:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pUVar3.Length;
			if (0 < (int)uVar1) {
				uVar6 = 0;
				do {
					if (uVar1 <= uVar6) {
		LAB_02a7d688:
						ThrowIndexOutOfRangeException();
					}
					if (pUVar3[(int)uVar6] == null) goto LAB_02a7d684;
					pIVar2 = UnityEngine_Component.GetComponent<object>(pUVar3[(int)uVar6],  Method_UnityEngine_Component_GetComponent<Hitbox>__);
					if ((pIVar2 != null) && (*(char *)&pIVar2[2].klass == '\x01')) {
						return true;
					}
					uVar1 = (uint)pUVar3.Length;
					uVar6 = uVar6 + 1;
				} while ((int)uVar6 < (int)uVar1);
			}
		}
		return false;
	}

	private static bool GunThroughOwnHead(PlayerCombatState me, Vector3 grip, Vector3 muzzle)
	{
		float fVar1;
		UnityEngine_Vector3_o p2;
		UnityEngine_Vector3_o q2;
		undefined8 uVar2;
		undefined8 uVar3;
		float fVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		bool bVar10;
		bool bVar11;
		System_Single_array *pSVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fStack_84;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Vector3_o UStack_70;
		float afStack_18 [2];

		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		afStack_18[0] = 0.0;
		afStack_18[1] = 0.0;
		fStack_84 = 0.0;
		if ((me != null) && (me.hitboxes != null)) {
			bVar11 = Wardraft_Combat_PlayerHitboxes.GetPart(me.hitboxes,0,&UStack_70,&UStack_80,afStack_18 + 1);
			fVar15 = UStack_70.z;
			uVar5 = UStack_70._0_8_;
			fVar14 = UStack_80.z;
			uVar2 = UStack_80._0_8_;
			bVar10 = false;
			if (bVar11) {
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar6 = UStack_70._0_8_;
				uVar3 = UStack_80._0_8_;
				p2.z = fVar15;
				UStack_70.x = (float)uVar5;
				UStack_70.y = SUB84(uVar5,4);
				p2.x = UStack_70.x;
				p2.y = UStack_70.y;
				q2.z = fVar14;
				UStack_80.x = (float)uVar2;
				UStack_80.y = SUB84(uVar2,4);
				q2.x = UStack_80.x;
				q2.y = UStack_80.y;
				UStack_80._0_8_ = uVar3;
				UStack_70._0_8_ = uVar6;
				Wardraft_Combat_SelfHit.ClosestSegmentSegment(grip,muzzle,p2,q2,afStack_18,&fStack_84);
				fVar8 = UStack_70.z;
				fVar16 = UStack_80.z;
				fVar4 = UStack_70.x;
				fVar7 = UStack_70.y;
				fVar14 = UStack_80.x;
				fVar15 = UStack_80.y;
				fVar13 = afStack_18[0];
				if (1.0 < afStack_18[0]) {
					fVar13 = 1.0;
				}
				if (afStack_18[0] < 0.0) {
					fVar13 = 0.0;
				}
				fVar1 = fStack_84;
				if (fStack_84 < 0.0) {
					fVar1 = 0.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar9 = afStack_18[1];
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
				if (pSVar12 == null) goto LAB_02a7d8f0;
				fVar14 = (grip.x + (muzzle.x - grip.x) * fVar13) - (fVar4 + (fVar14 - fVar4) * fVar1);
				fVar15 = (grip.y + (muzzle.y - grip.y) * fVar13) - (fVar7 + (fVar15 - fVar7) * fVar1);
				fVar16 = (grip.z + (muzzle.z - grip.z) * fVar13) - (fVar8 + (fVar16 - fVar8) * fVar1);
				bVar10 = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15) < fVar9 * pSVar12[0];
			}
			return bVar10;
		}
		LAB_02a7d8f0:
		ThrowNullReferenceException();
	}

	private static void Shape(Collider c, out Vector3 a, out Vector3 b, out float r)
	{
		byte bVar1;
		byte bVar2;
		int iVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Collider_c *pUVar5;
		UnityEngine_Vector3_o *pUVar6;
		float *pfVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		float *pfVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Bounds_o UStack_98;

		if (c == null) goto LAB_02a7de64;
		pUVar5 = c.klass;
		bVar1 = (pUVar5._2).naturalAligment;
		bVar2 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
		if ((bVar1 < bVar2) || ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_CapsuleCollider_TypeInfo)) {
			bVar2 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
			if ((bVar1 < bVar2) || ((pUVar5._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_SphereCollider_TypeInfo)) {
				UnityEngine_Collider.get_bounds(&UStack_98,c);
				b.x = UStack_98.m_Center.x;
				b.y = UStack_98.m_Center.y;
				b.z = UStack_98.m_Center.z;
				a.x = UStack_98.m_Center.x;
				a.y = UStack_98.m_Center.y;
				a.z = UStack_98.m_Center.z;
				UnityEngine_Collider.get_bounds(&UStack_98,c);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar10 = SQRT(UStack_98.m_Extents.x * UStack_98.m_Extents.x + UStack_98.m_Extents.y * UStack_98.m_Extents.y + UStack_98.m_Extents.z * UStack_98.m_Extents.z) * 0.3;
			}
			else {
				pUVar4 = UnityEngine_Component.get_transform(c);
				UVar18 = UnityEngine_SphereCollider.get_center(c);
				if (pUVar4 == null) goto LAB_02a7de64;
				UVar18 = UnityEngine_Transform.TransformPoint(pUVar4,UVar18.x,UVar18.y,UVar18.z);
				b.x = UVar18.x;
				b.y = UVar18.y;
				b.z = UVar18.z;
				a.x = UVar18.x;
				a.y = UVar18.y;
				a.z = UVar18.z;
				fVar10 = UnityEngine_SphereCollider.get_radius(c);
				UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
				UVar19 = UnityEngine_Transform.get_lossyScale(pUVar4);
				UVar20 = UnityEngine_Transform.get_lossyScale(pUVar4);
				fVar12 = ABS(UVar19.y);
				if (ABS(UVar19.y) <= ABS(UVar20.z)) {
					fVar12 = ABS(UVar20.z);
				}
				fVar13 = ABS(UVar18.x);
				if (ABS(UVar18.x) <= fVar12) {
					fVar13 = fVar12;
				}
				fVar10 = fVar10 * fVar13;
			}
			*r = fVar10;
		}
		else {
			pUVar4 = UnityEngine_Component.get_transform(c);
			iVar3 = UnityEngine_CapsuleCollider.get_direction(c);
			if (iVar3 == 0) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar6 = &pUVar8.rightVector;
				pfVar7 = &(pUVar8.rightVector).y;
				pfVar9 = &(pUVar8.rightVector).z;
			}
			else {
				iVar3 = UnityEngine_CapsuleCollider.get_direction(c);
				if (iVar3 == 1) {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar6 = &pUVar8.upVector;
					pfVar7 = &(pUVar8.upVector).y;
					pfVar9 = &(pUVar8.upVector).z;
				}
				else {
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar6 = &pUVar8.forwardVector;
					pfVar7 = &(pUVar8.forwardVector).y;
					pfVar9 = &(pUVar8.forwardVector).z;
				}
			}
			fVar10 = *pfVar9;
			fVar12 = *pfVar7;
			fVar13 = pUVar6.x;
			iVar3 = UnityEngine_CapsuleCollider.get_direction(c);
			if (iVar3 == 0) {
				if (pUVar4 == null) goto LAB_02a7de64;
				UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
				fVar14 = ABS(UVar18.y);
				UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
				fVar15 = UVar18.z;
			}
			else {
				iVar3 = UnityEngine_CapsuleCollider.get_direction(c);
				if (pUVar4 == null) {
		LAB_02a7de64:
					ThrowNullReferenceException();
				}
				UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
				fVar14 = ABS(UVar18.x);
				UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
				fVar15 = UVar18.z;
				if (iVar3 != 1) {
					fVar15 = UVar18.y;
				}
			}
			if (fVar14 <= ABS(fVar15)) {
				fVar14 = ABS(fVar15);
			}
			UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
			fVar17 = fVar13 * UVar18.x;
			fVar16 = fVar12 * UVar18.y;
			fVar15 = fVar10 * UVar18.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar11 = UnityEngine_CapsuleCollider.get_radius(c);
			*r = fVar14 * fVar11;
			fVar14 = UnityEngine_CapsuleCollider.get_height(c);
			fVar11 = *r;
			UVar18 = UnityEngine_CapsuleCollider.get_center(c);
			UVar18 = UnityEngine_Transform.TransformPoint(pUVar4,UVar18.x,UVar18.y,UVar18.z);
			UVar19 = UnityEngine_Transform.TransformDirection(pUVar4,fVar13,fVar12,fVar10);
			fVar13 = UVar19.z;
			fVar12 = UVar19.y;
			fVar10 = UVar19.x;
			fVar11 = ABS(SQRT(fVar15 * fVar15 + fVar17 * fVar17 + fVar16 * fVar16)) * fVar14 * 0.5 - fVar11;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar14 = SQRT(fVar13 * fVar13 + fVar10 * fVar10 + fVar12 * fVar12);
			if (fVar11 <= 0.0) {
				fVar11 = 0.0;
			}
			if (fVar14 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar10 = (pUVar8.zeroVector).x;
				fVar12 = (pUVar8.zeroVector).y;
				fVar13 = (pUVar8.zeroVector).z;
			}
			else {
				fVar10 = fVar10 / fVar14;
				fVar12 = fVar12 / fVar14;
				fVar13 = fVar13 / fVar14;
			}
			a.x = UVar18.x - fVar11 * fVar10;
			a.y = UVar18.y - fVar11 * fVar12;
			a.z = UVar18.z - fVar11 * fVar13;
			b.x = UVar18.x + fVar11 * fVar10;
			b.y = UVar18.y + fVar11 * fVar12;
			b.z = UVar18.z + fVar11 * fVar13;
		}
		return;
	}

	[IteratorStateMachine(typeof(MuzzleInsideSelfTest.<Aim>d__31))]
	private static IEnumerator Aim(HandGrabber hand, Gun gun, Vector3 muzzleAt, Vector3 dir)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_MuzzleInsideSelfTest_<Aim>d__31_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(Wardraft_Weapons_Gun_o **)&this[1].field_0x10 = gun;
		func_0x026009b8(&this[1].field_0x10,gun);
		*(float *)&this[2].field_0x10 = muzzleAt.y;
		*(float *)&this[2].field_0x14 = muzzleAt.z;
		*(float *)&this[2].klass = dir.x;
		*(float *)((long)&this[2].klass + 4) = dir.y;
		*(float *)&this[2].monitor = dir.z;
		*(float *)((long)&this[2].monitor + 4) = muzzleAt.x;
		return this;
	}

	public void .ctor()
	{
		System_Random_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 = func_0x02600c80(System_Random_TypeInfo,method);
		System_Random.ctor(__this_00,0xb);
		this.rnd = __this_00;
		func_0x026009b8(&this.rnd,__this_00);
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
		Wardraft_Dev_MuzzleInsideSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_MuzzleInsideSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_MuzzleInsideSelfTest_TypeInfo.static_fields;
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
	internal static Hitbox <OtherPlayer>g__Box|26_0(int bone, ref MuzzleInsideSelfTest.<>c__DisplayClass26_0 )
	{
		int iVar1;
		long lVar2;
		long lVar3;
		int iVar4;

		lVar3 = *param_2;
		if (lVar3 == 0) {
		LAB_02a7e284:
			ThrowNullReferenceException();
		}
		iVar1 = *(int *)(lVar3 + 0x18);
		if (0 < iVar1) {
			iVar4 = 0;
			do {
				lVar2 = *(long *)(lVar3 + (long)iVar4 * 8 + 0x20);
				if (lVar2 == 0) goto LAB_02a7e284;
				if (*(int *)(lVar2 + 0x24) == param_1) {
					return lVar2;
				}
				iVar4 = iVar4 + 1;
			} while (iVar1 != iVar4);
		}
		return 0;
	}
}

