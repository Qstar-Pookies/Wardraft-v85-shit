// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class DeathmatchItemsSelfTest.World // TypeDefIndex: 885
{
	// Fields
	public string name; // 0x10
	public FakeItemServer.Client client; // 0x18
	public ItemNetwork core; // 0x20
	public Vector3 origin; // 0x28
	public Transform root; // 0x38
	public HandGrabber hand; // 0x40
	public HandGrabber left; // 0x48

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DeathmatchItemsSelfTest.<>c__DisplayClass16_0 // TypeDefIndex: 886
{
	// Fields
	public ItemNetwork core; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <Make>b__0(NetworkedGrabbable item, int tag)
	{
		bool bVar1;
		System_String_o *a;
		Wardraft_Match_DeathmatchItems_c *pWVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedMagazine_o *x;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		float fVar4;

		__this_00 = this.core;
		if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (bVar1) {
			return -1.0;
		}
		if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Match_WeaponSpawns.AtItsPoint(item,tag);
		if (bVar1) {
		LAB_027a9ba8:
			fVar4 = INFINITY;
		}
		else {
			if (item == null) goto LAB_027a9ce8;
			x_00 = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar1) {
				x = item._Mag_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar1) {
					if (tag == 0x385) {
						return INFINITY;
					}
					return -1.0;
				}
				pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
				if (pWVar3 != null) {
					return pWVar3.magDespawn;
				}
				goto LAB_027a9ce8;
			}
			if (__this_00 == null) {
				a = 0x0;
			}
			else {
				a = Wardraft_Network_Items_ItemNetwork.RuntimeKey(__this_00,item);
			}
			pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
			if (pWVar3 == null) goto LAB_027a9ce8;
			method_00 = 0x0;
			bVar1 = System_String.op_Equality(a,pWVar3.pistolKey);
			if (bVar1) {
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Match_DeathmatchItems.PistolLifeOn(__this_00,item,method_00);
				if (bVar1) goto LAB_027a9ba8;
			}
			pWVar2 = Wardraft_Match_DeathmatchItems_TypeInfo;
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get(pWVar2);
			if (pWVar3 == null) {
		LAB_027a9ce8:
				ThrowNullReferenceException();
			}
			fVar4 = pWVar3.gunDespawn;
		}
		return fVar4;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DeathmatchItemsSelfTest.<>c__DisplayClass22_0 // TypeDefIndex: 887
{
	// Fields
	public float spawnedAt; // 0x10
	public DeathmatchSettings s; // 0x18
	public float wrenTouched; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__0()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		if (this.s != null) {
			return this.s.magDespawn + -1.0 <= fVar1 - this.spawnedAt;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__1()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		if (this.s != null) {
			return this.s.magDespawn + 1.5 <= fVar1 - this.spawnedAt;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__2()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		if (this.s != null) {
			return this.s.gunDespawn + -2.0 <= fVar1 - this.wrenTouched;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__3()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		if (this.s != null) {
			return this.s.gunDespawn + 2.0 <= fVar1 - this.wrenTouched;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class DeathmatchItemsSelfTest.<Test>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 888
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public DeathmatchItemsSelfTest <>4__this; // 0x20
	private DeathmatchItemsSelfTest.<>c__DisplayClass22_0 <>8__1; // 0x28
	private ItemNetwork <oldMain>5__2; // 0x30
	private NetworkedGrabbable <wren>5__3; // 0x38
	private NetworkedGrabbable <pistolMag>5__4; // 0x40
	private NetworkedGrabbable <pistol>5__5; // 0x48
	private NetworkedGrabbable <looseMag>5__6; // 0x50
	private NetworkedGrabbable <emptyMag>5__7; // 0x58
	private NetworkedGrabbable <bLoose>5__8; // 0x60
	private float <looseDroppedAt>5__9; // 0x68
	private NetworkedGrabbable <bWren>5__10; // 0x70
	private NetworkedGrabbable <bPistol>5__11; // 0x78
	private MagazineWell <well>5__12; // 0x80
	private float <ejectedAt>5__13; // 0x88
	private float <looseWait>5__14; // 0x8C
	private Vector3 <handWas>5__15; // 0x90
	private int <i>5__16; // 0x9C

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
		UnityEngine_Quaternion_o UVar1;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		int iVar5;
		Wardraft_Dev_FakeItemServer_o *__this_00;
		System_Func_bool__o *pSVar6;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Network_Items_ItemNetwork_o *pWVar9;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar10;
		Wardraft_Dev_DeathmatchItemsSelfTest_o *__this_01;
		Wardraft_Dev_DeathmatchItemsSelfTest_o *__this_02;
		Wardraft_Network_Items_NetworkedMagazine_o *pWVar11;
		Wardraft_Dev_DeathmatchItemsSelfTest_o *__this_03;
		Wardraft_Dev_DeathmatchItemsSelfTest_o *pWVar12;
		System_Object_array *args;
		long lVar13;
		Il2CppObject *pIVar14;
		System_String_o *what;
		Il2CppObject *pIVar15;
		System_String_o *pSVar16;
		System_String_o **ppSVar17;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_Object_o *pUVar19;
		undefined8 uVar20;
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
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *in_x3;
		MethodInfo *pMVar21;
		Wardraft_Network_Items_NetworkedGun_o *pWVar22;
		Wardraft_Weapons_Gun_o *pWVar23;
		Wardraft_Dev_DeathmatchItemsSelfTest_World_o *pWVar24;
		UnityEngine_Vector3_StaticFields *pUVar25;
		Wardraft_Match_DeathmatchSettings_o *pWVar26;
		Wardraft_Dev_DeathmatchItemsSelfTest_o *__this_04;
		Wardraft_Dev_DeathmatchItemsSelfTest_World_o **ppWVar27;
		Wardraft_Dev_DeathmatchItemsSelfTest___c__DisplayClass22_0_o *pWVar28;
		Wardraft_Weapons_MagazineWell_o *__this_05;
		Wardraft_Weapons_Magazine_o *pWVar29;
		Wardraft_Dev_DeathmatchItemsSelfTest___c__DisplayClass22_0_o **ppWVar30;
		Wardraft_Match_DeathmatchSettings_o **ppWVar31;
		Wardraft_Dev_FakeItemServer_o **ppWVar32;
		System_Text_StringBuilder_o *pSVar33;
		Wardraft_Dev_DeathmatchItemsSelfTest_World_o **ppWVar34;
		Wardraft_Network_Items_NetworkedGrabbable_o *gun;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Vector3_o position_03;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o value;
		undefined1 auVar41 [16];
		undefined1 auStack_314 [4];
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_310;
		undefined8 uStack_2e0;
		undefined8 uStack_2d8;
		undefined8 uStack_2d0;
		undefined8 uStack_2c8;
		undefined8 uStack_2c0;
		undefined8 uStack_2b8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_2b0;
		undefined8 uStack_280;
		undefined8 uStack_278;
		undefined8 uStack_270;
		undefined8 uStack_268;
		undefined8 uStack_260;
		undefined8 uStack_258;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_250;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_220;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1f0;
		undefined8 uStack_1c0;
		undefined8 uStack_1b8;
		undefined8 uStack_1b0;
		undefined8 uStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_190;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_160;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_130;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_d0;

		auVar41._8_8_ = method;
		auVar41._0_8_ = this;
		pMVar21 = auVar41._8_8_;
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
		if (0x12 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar28 =  func_0x02600c80(Wardraft_Dev_DeathmatchItemsSelfTest_<>c__DisplayClass22_0_TypeInfo);
			System_Object.ctor(pWVar28);
			ppWVar30 = &this.__8__1;
			*ppWVar30 = pWVar28;
			func_0x026009b8(ppWVar30,pWVar28);
			if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_DeathmatchItemsSelfTest._Running_k__BackingField = true;
			if (__this_04 != null) {
				__this_04.failures = 0;
				if (__this_04.report != null) {
					System_Text_StringBuilder.Clear(__this_04.report);
					if (__this_04.report != null) {
						System_Text_StringBuilder.AppendLine(__this_04.report,"=== Deathmatch items self-test (2 simulated clients, 40 ms each way) ===");
						pWVar28 = *ppWVar30;
						pWVar26 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar28 != null) {
							ppWVar31 = &pWVar28.s;
							*ppWVar31 = pWVar26;
							func_0x026009b8(ppWVar31,pWVar26);
							this._oldMain_5__2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
							func_0x026009b8();
							__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
							Wardraft_Dev_FakeItemServer.ctor(__this_00);
							ppWVar32 = &__this_04.server;
							*ppWVar32 = __this_00;
							func_0x026009b8(ppWVar32,__this_00);
							origin.z = 4000.0;
							origin.x = 4000.0;
							origin.y = 300.0;
							pWVar24 = Wardraft_Dev_DeathmatchItemsSelfTest.Make(__this_04,"A",1,origin,in_x3);
							ppWVar34 = &__this_04.A;
							*ppWVar34 = pWVar24;
							func_0x026009b8(ppWVar34);
							origin_00.z = 4000.0;
							origin_00.x = 4100.0;
							origin_00.y = 300.0;
							pWVar24 = Wardraft_Dev_DeathmatchItemsSelfTest.Make(__this_04,"B",2,origin_00,in_x3);
							ppWVar27 = &__this_04.B;
							*ppWVar27 = pWVar24;
							func_0x026009b8(ppWVar27,pWVar24);
							if ((*ppWVar34 != null) && (*ppWVar32 != null)) {
								Wardraft_Dev_FakeItemServer.Join(*ppWVar32,(*ppWVar34).client);
								if ((*ppWVar27 != null) && (*ppWVar32 != null)) {
									Wardraft_Dev_FakeItemServer.Join(*ppWVar32,(*ppWVar27).client);
									pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar15,0.3);
									this.__2__current = pIVar15;
									func_0x026009b8(&this.__2__current,pIVar15);
									this.__1__state = 1;
									return true;
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((__this_04 != null) && (__this_04.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_04.report,"1. Ammo state");
				pWVar24 = __this_04.A;
				if (pWVar24 != null) {
					fVar39 = (pWVar24.origin).x;
					fVar36 = (pWVar24.origin).y;
					fVar38 = (pWVar24.origin).z;
					pWVar9 = pWVar24.core;
					WStack_d0.insertMag = 0x0;
					WStack_d0.holdStill = false;
					WStack_d0._1_3_ = 0;
					WStack_d0.tag = 0;
					WStack_d0.exactPose = false;
					WStack_d0._25_7_ = 0;
					WStack_d0.reserve = 0;
					WStack_d0._44_4_ = 0;
					WStack_d0.grabWith = 0x0;
					WStack_d0.chambered = false;
					WStack_d0._17_3_ = 0;
					WStack_d0.rounds = 0x17;
					uStack_f8 = 0;
					uStack_100 = 0;
					uStack_e8 = 0;
					uStack_f0 = 0x1700000000;
					uStack_d8 = 0;
					uStack_e0 = 0;
					if (pWVar9 != null) {
						fVar37 = fVar38 + 0.0;
						fVar36 = fVar36 + 0.3;
						WStack_130.insertMag = 0x0;
						WStack_130.holdStill = false;
						WStack_130._1_3_ = 0;
						WStack_130.tag = 0;
						WStack_130.exactPose = false;
						WStack_130._25_7_ = 0;
						WStack_130.chambered = false;
						WStack_130._17_3_ = 0;
						WStack_130.rounds = 0x17;
						WStack_130.reserve = 0;
						WStack_130._44_4_ = 0;
						WStack_130.grabWith = 0x0;
						UVar40.y = fVar36;
						UVar40.x = fVar39 + 1.0;
						UVar40.z = fVar37;
						pWVar10 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"WrenPDWMag",UVar40, UnityEngine_Quaternion.identityQuaternion, &WStack_130);
						if (__this_04.A != null) {
							pWVar9 = __this_04.A.core;
							UVar1 = UnityEngine_Quaternion.identityQuaternion;
							WStack_d0.holdStill = false;
							WStack_d0._1_3_ = 0;
							WStack_d0.tag = 0;
							WStack_d0.exactPose = false;
							WStack_d0._25_7_ = 0;
							WStack_d0.chambered = false;
							WStack_d0._17_3_ = 0;
							WStack_d0.rounds = 0;
							WStack_d0.reserve = 0;
							WStack_d0._44_4_ = 0;
							WStack_d0.grabWith = 0x0;
							WStack_d0.insertMag = pWVar10;
							func_0x026009b8((ulong)&WStack_d0 | 8,pWVar10);
							WStack_d0.rounds = -1;
							uVar20 = WStack_d0._16_8_;
							WStack_d0.reserve = 0x136;
							WStack_160.insertMag = WStack_d0.insertMag;
							WStack_160.holdStill = WStack_d0.holdStill;
							WStack_160._1_3_ = WStack_d0._1_3_;
							WStack_160.tag = WStack_d0.tag;
							WStack_160.exactPose = WStack_d0.exactPose;
							WStack_160._25_7_ = WStack_d0._25_7_;
							WStack_160.chambered = WStack_d0.chambered;
							WStack_160._17_3_ = WStack_d0._17_3_;
							WStack_160.rounds = -1;
							WStack_160.reserve = 0x136;
							WStack_160._44_4_ = WStack_d0._44_4_;
							WStack_160.grabWith = WStack_d0.grabWith;
							WStack_d0._16_8_ = uVar20;
							if (pWVar9 != null) {
								WStack_190.insertMag = WStack_d0.insertMag;
								WStack_190.holdStill = WStack_d0.holdStill;
								WStack_190._1_3_ = WStack_d0._1_3_;
								WStack_190.tag = WStack_d0.tag;
								WStack_190.exactPose = WStack_d0.exactPose;
								WStack_190._25_7_ = WStack_d0._25_7_;
								WStack_190.chambered = WStack_d0.chambered;
								WStack_190._17_3_ = WStack_d0._17_3_;
								WStack_190.rounds = -1;
								WStack_190.reserve = 0x136;
								WStack_190._44_4_ = WStack_d0._44_4_;
								WStack_190.grabWith = WStack_d0.grabWith;
								position.y = fVar36;
								position.x = fVar39 + 1.0;
								position.z = fVar37;
								pWVar10 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"WrenPDW",position,UVar1,&WStack_190);
								this._wren_5__3 = pWVar10;
								func_0x026009b8();
								if (__this_04.A != null) {
									pWVar9 = __this_04.A.core;
									WStack_d0.insertMag = 0x0;
									WStack_d0.holdStill = false;
									WStack_d0._1_3_ = 0;
									WStack_d0.tag = 0;
									WStack_d0.exactPose = false;
									WStack_d0._25_7_ = 0;
									WStack_d0.reserve = 0;
									WStack_d0._44_4_ = 0;
									WStack_d0.grabWith = 0x0;
									WStack_d0.chambered = false;
									WStack_d0._17_3_ = 0;
									WStack_d0.rounds = 9;
									uStack_1b8 = 0;
									uStack_1c0 = 0;
									uStack_1a8 = 0;
									uStack_1b0 = 0x900000000;
									uStack_198 = 0;
									uStack_1a0 = 0;
									if (pWVar9 != null) {
										WStack_1f0.insertMag = 0x0;
										WStack_1f0.holdStill = false;
										WStack_1f0._1_3_ = 0;
										WStack_1f0.tag = 0;
										WStack_1f0.exactPose = false;
										WStack_1f0._25_7_ = 0;
										WStack_1f0.chambered = false;
										WStack_1f0._17_3_ = 0;
										WStack_1f0.rounds = 9;
										WStack_1f0.reserve = 0;
										WStack_1f0._44_4_ = 0;
										WStack_1f0.grabWith = 0x0;
										position_00.y = fVar36;
										position_00.x = fVar39 + -1.0;
										position_00.z = fVar37;
										pWVar10 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"GlockMag",position_00, UnityEngine_Quaternion. identityQuaternion,&WStack_1f0);
										ppWVar35 = &this._pistolMag_5__4;
										*ppWVar35 = pWVar10;
										func_0x026009b8(ppWVar35,pWVar10);
										if (__this_04.A != null) {
											pWVar9 = __this_04.A.core;
											UVar1 = UnityEngine_Quaternion.identityQuaternion;
											WStack_d0.holdStill = false;
											WStack_d0._1_3_ = 0;
											WStack_d0.tag = 0;
											WStack_d0.exactPose = false;
											WStack_d0._25_7_ = 0;
											WStack_d0.chambered = false;
											WStack_d0._17_3_ = 0;
											WStack_d0.rounds = 0;
											WStack_d0.reserve = 0;
											WStack_d0._44_4_ = 0;
											WStack_d0.grabWith = 0x0;
											WStack_d0.insertMag = *ppWVar35;
											func_0x026009b8((ulong)&WStack_d0 | 8);
											WStack_d0.rounds = -1;
											uVar20 = WStack_d0._16_8_;
											WStack_220.insertMag = WStack_d0.insertMag;
											WStack_220.holdStill = WStack_d0.holdStill;
											WStack_220._1_3_ = WStack_d0._1_3_;
											WStack_220.tag = WStack_d0.tag;
											WStack_220.exactPose = WStack_d0.exactPose;
											WStack_220._25_7_ = WStack_d0._25_7_;
											WStack_220.chambered = WStack_d0.chambered;
											WStack_220._17_3_ = WStack_d0._17_3_;
											WStack_220.rounds = -1;
											WStack_220.reserve = WStack_d0.reserve;
											WStack_220._44_4_ = WStack_d0._44_4_;
											WStack_220.grabWith = WStack_d0.grabWith;
											WStack_d0._16_8_ = uVar20;
											if (pWVar9 != null) {
												WStack_250.insertMag = WStack_d0.insertMag;
												WStack_250.holdStill = WStack_d0.holdStill;
												WStack_250._1_3_ = WStack_d0._1_3_;
												WStack_250.tag = WStack_d0.tag;
												WStack_250.exactPose = WStack_d0.exactPose;
												WStack_250._25_7_ = WStack_d0._25_7_;
												WStack_250.chambered = WStack_d0.chambered;
												WStack_250._17_3_ = WStack_d0._17_3_;
												WStack_250.rounds = -1;
												WStack_250.reserve = WStack_d0.reserve;
												WStack_250._44_4_ = WStack_d0._44_4_;
												WStack_250.grabWith = WStack_d0.grabWith;
												position_01.y = fVar36;
												position_01.x = fVar39 + -1.0;
												position_01.z = fVar37;
												pWVar10 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"Glock",position_01,UVar1, &WStack_250);
												this._pistol_5__5 = pWVar10;
												func_0x026009b8();
												if (__this_04.A != null) {
													pWVar9 = __this_04.A.core;
													WStack_d0.insertMag = 0x0;
													WStack_d0.holdStill = false;
													WStack_d0._1_3_ = 0;
													WStack_d0.tag = 0;
													WStack_d0.exactPose = false;
													WStack_d0._25_7_ = 0;
													WStack_d0.reserve = 0;
													WStack_d0._44_4_ = 0;
													WStack_d0.grabWith = 0x0;
													WStack_d0.chambered = false;
													WStack_d0._17_3_ = 0;
													WStack_d0.rounds = 5;
													uStack_278 = 0;
													uStack_280 = 0;
													uStack_268 = 0;
													uStack_270 = 0x500000000;
													uStack_258 = 0;
													uStack_260 = 0;
													if (pWVar9 != null) {
														position_02.z = fVar38 + 1.0;
														WStack_2b0.insertMag = 0x0;
														WStack_2b0.holdStill = false;
														WStack_2b0._1_3_ = 0;
														WStack_2b0.tag = 0;
														WStack_2b0.exactPose = false;
														WStack_2b0._25_7_ = 0;
														WStack_2b0.chambered = false;
														WStack_2b0._17_3_ = 0;
														WStack_2b0.rounds = 5;
														WStack_2b0.reserve = 0;
														WStack_2b0._44_4_ = 0;
														WStack_2b0.grabWith = 0x0;
														position_02.y = fVar36;
														position_02.x = fVar39 + -2.0;
														pWVar10 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"GlockMag",position_02, UnityEngine_Quaternion. identityQuaternion,&WStack_2b0);
														this._looseMag_5__6 = pWVar10;
														func_0x026009b8();
														if (__this_04.A != null) {
															pWVar9 = __this_04.A.core;
															WStack_d0.insertMag = 0x0;
															WStack_d0.holdStill = false;
															WStack_d0._1_3_ = 0;
															WStack_d0.tag = 0;
															WStack_d0.exactPose = false;
															WStack_d0._25_7_ = 0;
															WStack_d0.chambered = false;
															WStack_d0._17_3_ = 0;
															WStack_d0.rounds = 0;
															WStack_d0.reserve = 0;
															WStack_d0._44_4_ = 0;
															WStack_d0.grabWith = 0x0;
															uStack_2c8 = 0;
															uStack_2d0 = 0;
															uStack_2b8 = 0;
															uStack_2c0 = 0;
															uStack_2d8 = 0;
															uStack_2e0 = 0;
															if (pWVar9 != null) {
																position_03.z = fVar38 + -1.0;
																WStack_310.insertMag = 0x0;
																WStack_310.holdStill = false;
																WStack_310._1_3_ = 0;
																WStack_310.tag = 0;
																WStack_310.exactPose = false;
																WStack_310._25_7_ = 0;
																WStack_310.chambered = false;
																WStack_310._17_3_ = 0;
																WStack_310.rounds = 0;
																WStack_310.reserve = 0;
																WStack_310._44_4_ = 0;
																WStack_310.grabWith = 0x0;
																position_03.y = fVar36;
																position_03.x = fVar39 + -2.0;
																pWVar10 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"GlockMag",position_03, UnityEngine_Quaternion. identityQuaternion,&WStack_310);
																this._emptyMag_5__7 = pWVar10;
																func_0x026009b8();
																if ((__this_04.A != null) && (pWVar9 = __this_04.A.core, pWVar9 != null)) {
																	Wardraft_Network_Items_ItemNetwork.FlushSpawns(pWVar9);
																	pWVar28 = this.__8__1;
																	fVar36 = UnityEngine_Time.get_time();
																	if (pWVar28 !=  0x0) {
																		pWVar28.spawnedAt = fVar36;
																		pIVar15 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																		UnityEngine_WaitForSeconds.ctor(pIVar15,0.5);
																		this.__2__current = pIVar15;
																		func_0x026009b8(&this.__2__current,pIVar15);
																		iVar5 = 2;
																		goto code_r0x029231d8;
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
		case 2:
			this.__1__state = -1;
			if (__this_04 == null) break;
			pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy(auVar41._0_8_,__this_04.B,this._wren_5__3,in_x3);
			pMVar21 = extraout_x1_03;
			if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo);
				pMVar21 = extraout_x1_04;
			}
			iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,pMVar21);
			if (iVar5 == 0x17) {
				pWVar10 = this._wren_5__3;
				pMVar21 = extraout_x1_05;
				if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_06;
				}
				iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,pMVar21);
				bVar2 = iVar5 == 0x17;
				pMVar21 = extraout_x1_07;
			}
			else {
				bVar2 = false;
				pMVar21 = extraout_x1_05;
			}
			pWVar10 = this._wren_5__3;
			if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_09;
			}
			iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,pMVar21);
			uStack_100 = CONCAT44(uStack_100._4_4_,iVar5);
			pWVar12 = func_0x02600b74(int_TypeInfo,&uStack_100);
			pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy(pWVar12,__this_04.B,this._wren_5__3,in_x3);
			WStack_160._0_4_ = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,method_00);
			pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_160);
			in_x3 = 0x0;
			pSVar16 = System_String.Format("half-empty drop gun: A {0} / B {1} rounds (23)",pWVar12,pIVar15);
			Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,in_x3);
			pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy(__this_01,__this_04.B,this._pistol_5__5,in_x3);
			uVar4 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,method_01);
			pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy((ulong)uVar4,__this_04.B, this._pistol_5__5,in_x3);
			iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,method_02);
			uStack_1c0 = CONCAT44(uStack_1c0._4_4_,iVar5);
			pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_1c0);
			pSVar16 = System_String.Format("pistol with 9 rounds seen by B: {0}",pIVar15);
			Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,uVar4 == 9,pSVar16,in_x3);
			pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy(__this_02,__this_04.B,this._looseMag_5__6,in_x3);
			ppWVar35 = &this._bLoose_5__8;
			*ppWVar35 = pWVar10;
			func_0x026009b8(ppWVar35,pWVar10);
			pWVar10 = *ppWVar35;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar2) {
				if (((*ppWVar35 == null) || (pWVar11 = (*ppWVar35)._Mag_k__BackingField, pWVar11 == null)) || (pWVar29 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar11), pWVar29 == null)) break;
				bVar2 = pWVar29._Rounds_k__BackingField == 5;
			}
			else {
				bVar2 = false;
			}
			pWVar10 = *ppWVar35;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
			pSVar16 = "loose mag: B sees {0} rounds (5)";
			if (bVar3) {
				if (((*ppWVar35 == null) || (pWVar11 = (*ppWVar35)._Mag_k__BackingField, pWVar11 == null)) || (pWVar29 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar11), pWVar29 == null)) break;
				iVar5 = pWVar29._Rounds_k__BackingField;
			}
			else {
				iVar5 = -1;
			}
			uStack_100 = CONCAT44(uStack_100._4_4_,iVar5);
			pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_100);
			pSVar16 = System_String.Format(pSVar16,pIVar15);
			Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,in_x3);
			pWVar10 = *ppWVar35;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar2) {
				if (((__this_04.B != null) && (pWVar7 = __this_04.B.hand, pWVar7 != null)) && (pUVar18 = UnityEngine_Component.get_transform(pWVar7), pUVar18 != null)) {
					UVar40 = UnityEngine_Transform.get_position(pUVar18);
					(this._handWas_5__15).x = UVar40.x;
					(this._handWas_5__15).y = UVar40.y;
					(this._handWas_5__15).z = UVar40.z;
					if ((__this_04.B != null) && (pWVar7 = __this_04.B.hand, pWVar7 != null)) {
						pUVar18 = UnityEngine_Component.get_transform(pWVar7);
						if ((*ppWVar35 != null) && (pUVar8 = UnityEngine_Component.get_transform(*ppWVar35), pUVar8 != null)) {
							UVar40 = UnityEngine_Transform.get_position(pUVar8);
							if (pUVar18 != null) {
								pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
								value.z = UVar40.z + (pUVar25.upVector).z * 0.4;
								value.y = UVar40.y + (pUVar25.upVector).y * 0.4;
								value.x = UVar40.x + (pUVar25.upVector).x * 0.4;
								UnityEngine_Transform.set_position(pUVar18,value);
								if (((__this_04.B != null) && (*ppWVar35 != null)) && (pWVar7 = __this_04.B.hand, pWVar7 != null))
								{
									Wardraft_Interaction_HandGrabber.ForceGrab(pWVar7, (*ppWVar35)._Grabbable_k__BackingField);
									pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar15,0.3);
									this.__2__current = pIVar15;
									func_0x026009b8(&this.__2__current,pIVar15);
									iVar5 = 3;
									goto code_r0x029231d8;
								}
							}
						}
					}
				}
				break;
			}
			goto code_r0x029228b8;
		case 3:
			this.__1__state = -1;
			if (((__this_04 == null) || (__this_04.B == null)) || (pWVar7 = __this_04.B.hand, pWVar7 == null)) break;
			Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 4;
			goto code_r0x029231d8;
		case 4:
			this.__1__state = -1;
			if (((__this_04 == null) || (__this_04.B == null)) || ((pWVar7 = __this_04.B.hand, pWVar7 == 0x0 || (pUVar18 = UnityEngine_Component.get_transform(pWVar7), pUVar18 == null)))) break;
			UnityEngine_Transform.set_position(pUVar18,this._handWas_5__15);
			(this._handWas_5__15).z = 0.0;
			(this._handWas_5__15).x = 0.0;
			(this._handWas_5__15).y = 0.0;
		code_r0x029228b8:
			fVar36 = UnityEngine_Time.get_time();
			this._looseDroppedAt_5__9 = fVar36;
			pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy(__this_03,__this_04.B,this._wren_5__3,in_x3);
			ppWVar35 = &this._bWren_5__10;
			*ppWVar35 = pWVar10;
			func_0x026009b8(ppWVar35,pWVar10);
			pWVar10 = *ppWVar35;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar2) {
				pWVar10 = *ppWVar35;
				if (((pWVar10 == null) || (pWVar10._Gun_k__BackingField == null)) || (pWVar23 = pWVar10._Gun_k__BackingField.gun, pWVar23 == null)) break;
				bVar2 = pWVar23._SpareRounds_k__BackingField == 0x136;
			}
			else {
				pWVar10 = *ppWVar35;
				bVar2 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
			pSVar16 = "crate gun reserve on B: {0} (310)";
			if (bVar3) {
				if (((*ppWVar35 == null) || (pWVar22 = (*ppWVar35)._Gun_k__BackingField, pWVar22 == null)) || (pWVar23 = pWVar22.gun, pWVar23 == null)) break;
				iVar5 = pWVar23._SpareRounds_k__BackingField;
			}
			else {
				iVar5 = -1;
			}
			uStack_100 = CONCAT44(uStack_100._4_4_,iVar5);
			pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_100);
			pSVar16 = System_String.Format(pSVar16,pIVar15);
			Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,in_x3);
			if (__this_04.report != null) {
				pWVar12 =  System_Text_StringBuilder.AppendLine(__this_04.report,"2. Reload across clients");
				pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy(pWVar12,__this_04.B,this._pistol_5__5,in_x3);
				ppWVar35 = &this._bPistol_5__11;
				*ppWVar35 = pWVar10;
				func_0x026009b8(ppWVar35,pWVar10);
				if (((*ppWVar35 != null) && (pWVar22 = (*ppWVar35)._Gun_k__BackingField, pWVar22 != null)) && (pWVar23 = pWVar22.gun, pWVar23 != null)) {
					this._well_5__12 = pWVar23.magazineWell;
					func_0x026009b8();
					if (((__this_04.B != null) && (*ppWVar35 != null)) && (pWVar7 = __this_04.B.left, pWVar7 != null)) {
						Wardraft_Interaction_HandGrabber.ForceGrab(pWVar7, (*ppWVar35)._Grabbable_k__BackingField);
						pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar15,0.2);
						this.__2__current = pIVar15;
						func_0x026009b8(&this.__2__current,pIVar15);
						iVar5 = 5;
		code_r0x029231d8:
						this.__1__state = iVar5;
						return true;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if (this._well_5__12 != null) {
				pWVar29 = this._well_5__12._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar29,null);
				if (bVar2) {
					__this_05 = this._well_5__12;
					if (__this_05 == null) break;
					Wardraft_Weapons_MagazineWell.Eject(__this_05,UnityEngine_Vector3.zeroVector);
				}
				fVar36 = UnityEngine_Time.get_time();
				this._ejectedAt_5__13 = fVar36;
				pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar15,0.3);
				this.__2__current = pIVar15;
				func_0x026009b8(&this.__2__current,pIVar15);
				iVar5 = 6;
				goto code_r0x029231d8;
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((((__this_04 == null) || (__this_04.B == null)) || (this._bLoose_5__8 == null)) || (pWVar7 = __this_04.B.hand, pWVar7 == null)) break;
			Wardraft_Interaction_HandGrabber.ForceGrab(pWVar7, this._bLoose_5__8._Grabbable_k__BackingField);
			this._i_5__16 = 0;
		code_r0x02922108:
			if (this._well_5__12 == null) break;
			pWVar29 = this._well_5__12._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar29,null);
			if (bVar2) {
				if (this._bLoose_5__8 == null) break;
				pUVar18 = UnityEngine_Component.get_transform(this._bLoose_5__8);
				if (((this._well_5__12 == null) || (pUVar8 = this._well_5__12.socket, pUVar8 == null)) || (UVar40 = UnityEngine_Transform.get_position(pUVar8), pUVar18 == null)) break;
				UnityEngine_Transform.set_position(pUVar18,UVar40);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 7;
				goto code_r0x029231d8;
			}
			goto code_r0x02922194;
		case 7:
			this.__1__state = -1;
			iVar5 = this._i_5__16 + 1;
			this._i_5__16 = iVar5;
			if (iVar5 < 0x1e) goto code_r0x02922108;
		code_r0x02922194:
			pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar15,0.3);
			this.__2__current = pIVar15;
			func_0x026009b8(&this.__2__current,pIVar15);
			iVar5 = 8;
			goto code_r0x029231d8;
		case 8:
			this.__1__state = -1;
			if (((__this_04 != null) && (pWVar24 = __this_04.B, pWVar24 != null)) && (pWVar7 = pWVar24.hand, pWVar7 != null)) {
				if (pWVar7._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
					pWVar24 = __this_04.B;
					if (pWVar24 == null) break;
				}
				if (pWVar24.left != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar24.left);
					pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar15,0.6);
					this.__2__current = pIVar15;
					func_0x026009b8(&this.__2__current,pIVar15);
					iVar5 = 9;
					goto code_r0x029231d8;
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			pWVar10 = this._bPistol_5__11;
			if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1;
			}
			iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,pMVar21);
			if (iVar5 == 5) {
				pWVar10 = this._pistol_5__5;
				pMVar21 = extraout_x1_00;
				if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_01;
				}
				iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,pMVar21);
				bVar2 = iVar5 == 5;
				pMVar21 = extraout_x1_02;
			}
			else {
				bVar2 = false;
				pMVar21 = extraout_x1_00;
			}
			pWVar10 = this._bPistol_5__11;
			if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_08;
			}
			iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(pWVar10,pMVar21);
			uStack_100 = CONCAT44(uStack_100._4_4_,iVar5);
			auVar41 = func_0x02600b74(int_TypeInfo,&uStack_100);
			WStack_160._0_4_ = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(this._pistol_5__5,auVar41._8_8_);
			pIVar15 = func_0x02600b74(int_TypeInfo,&WStack_160);
			pMVar21 = 0x0;
			pSVar16 = System_String.Format("after B's reload: B sees {0}, A sees {1} rounds (5)",auVar41._0_8_,pIVar15);
			if (__this_04 != null) {
				Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,pMVar21);
				if (__this_04.report != null) {
					System_Text_StringBuilder.AppendLine(__this_04.report,"3. Gun reserve");
					if (((__this_04.A != null) && (this._wren_5__3 != null)) && (pWVar7 = __this_04.A.hand, pWVar7 != null)) {
						Wardraft_Interaction_HandGrabber.ForceGrab(pWVar7, this._wren_5__3._Grabbable_k__BackingField);
						pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar15,0.2);
						this.__2__current = pIVar15;
						func_0x026009b8(&this.__2__current,pIVar15);
						iVar5 = 10;
						goto code_r0x029231d8;
					}
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if (((this._wren_5__3 != null) && (pWVar22 = this._wren_5__3._Gun_k__BackingField, pWVar22 != null)) && (pWVar23 = pWVar22.gun, pWVar23 != null)) {
				pWVar23._SpareRounds_k__BackingField = pWVar23._SpareRounds_k__BackingField + -0x1f;
				pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar15,0.5);
				this.__2__current = pIVar15;
				func_0x026009b8(&this.__2__current,pIVar15);
				iVar5 = 0xb;
				goto code_r0x029231d8;
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (((__this_04 != null) && (__this_04.A != null)) && (pWVar7 = __this_04.A.hand, pWVar7 != null)) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
				if (((this._bWren_5__10 != null) && (pWVar22 = this._bWren_5__10._Gun_k__BackingField, pWVar22 != null)) && (pWVar23 = pWVar22.gun, pWVar23 != null)) {
					iVar5 = pWVar23._SpareRounds_k__BackingField;
					uStack_100 = CONCAT44(uStack_100._4_4_,iVar5);
					pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_100);
					pSVar16 = System_String.Format("after A pulled a mag: B sees {0} (279)",pIVar15);
					Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,iVar5 == 0x117,pSVar16,in_x3);
					pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar15,0.5);
					this.__2__current = pIVar15;
					func_0x026009b8(&this.__2__current,pIVar15);
					iVar5 = 0xc;
					goto code_r0x029231d8;
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((((__this_04 != null) && (__this_04.B != null)) && (this._bWren_5__10 != null)) && (pWVar7 = __this_04.B.hand, pWVar7 != null)) {
				Wardraft_Interaction_HandGrabber.ForceGrab(pWVar7, this._bWren_5__10._Grabbable_k__BackingField);
				pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar15,0.5);
				this.__2__current = pIVar15;
				func_0x026009b8(&this.__2__current,pIVar15);
				iVar5 = 0xd;
				goto code_r0x029231d8;
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (((this._bWren_5__10 != null) && (pWVar22 = this._bWren_5__10._Gun_k__BackingField, pWVar22 != null)) && (pWVar23 = pWVar22.gun, pWVar23 != null)) {
				iVar5 = pWVar23._SpareRounds_k__BackingField;
				uStack_100 = CONCAT44(uStack_100._4_4_,iVar5);
				pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_100);
				pSVar16 = System_String.Format("B picked it up: its reserve came with it ({0})",pIVar15);
				if (__this_04 != null) {
					Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,iVar5 == 0x117,pSVar16,in_x3);
					if ((__this_04.B != null) && (pWVar7 = __this_04.B.hand, pWVar7 != null)) {
						Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
						pWVar28 = this.__8__1;
						fVar36 = UnityEngine_Time.get_time();
						if (pWVar28 != null) {
							pWVar28.wrenTouched = fVar36;
							if (__this_04.report != null) {
								System_Text_StringBuilder.AppendLine(__this_04.report,"4. Despawn rules");
								pWVar28 = this.__8__1;
								pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
								System_Func<bool>.ctor(pSVar6,pWVar28, (longlong) Method_Wardraft_Dev_DeathmatchItemsSelfTest_<>c__DisplayClass22_0_<Test>b__0__,null);
								pIVar15 = func_0x02600c80(UnityEngine_WaitUntil_TypeInfo);
								FUN_054690fc(pIVar15,pSVar6,0);
								this.__2__current = pIVar15;
								func_0x026009b8(&this.__2__current,pIVar15);
								iVar5 = 0xe;
								goto code_r0x029231d8;
							}
						}
					}
				}
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if (__this_04 != null) {
				pWVar10 = Wardraft_Dev_DeathmatchItemsSelfTest.Copy(auVar41._0_8_,__this_04.B,this._emptyMag_5__7,in_x3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
				if (bVar2) {
					if (((__this_04.A == null) || (this._emptyMag_5__7 == null)) || (pWVar9 = __this_04.A.core, pWVar9 == null)) break;
					pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._emptyMag_5__7.itemId);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
				}
				else {
					bVar2 = false;
				}
				fVar36 = UnityEngine_Time.get_time();
				if (this.__8__1 != null) {
					uStack_100 = CONCAT44(uStack_100._4_4_,fVar36 - this.__8__1.spawnedAt);
					pIVar15 = func_0x02600b74(float_TypeInfo,&uStack_100);
					pSVar16 = System_String.Format("empty mag still there at {0:F0} s",pIVar15);
					Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,in_x3);
					pWVar28 = this.__8__1;
					pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
					System_Func<bool>.ctor(pSVar6,pWVar28, (longlong) Method_Wardraft_Dev_DeathmatchItemsSelfTest_<>c__DisplayClass22_0_<Test>b__1__, 0x0);
					pIVar15 = func_0x02600c80(UnityEngine_WaitUntil_TypeInfo);
					FUN_054690fc(pIVar15,pSVar6,0);
					this.__2__current = pIVar15;
					func_0x026009b8(&this.__2__current,pIVar15);
					iVar5 = 0xf;
					goto code_r0x029231d8;
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (((__this_04 == null) || (__this_04.A == null)) || ((this._emptyMag_5__7 == 0x0 || (pWVar9 = __this_04.A.core, pWVar9 == null)))) break;
			pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._emptyMag_5__7.itemId);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
			if (bVar2) {
				if (((__this_04.B == null) || (this._emptyMag_5__7 == null)) || (pWVar9 = __this_04.B.core, pWVar9 == null)) break;
				pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._emptyMag_5__7.itemId);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
			}
			else {
				bVar2 = false;
			}
			fVar36 = UnityEngine_Time.get_time();
			if (this.__8__1 == null) break;
			uStack_100 = CONCAT44(uStack_100._4_4_,fVar36 - this.__8__1.spawnedAt);
			pIVar15 = func_0x02600b74(float_TypeInfo,&uStack_100);
			if ((this.__8__1 == null) || (pWVar26 = this.__8__1.s, pWVar26 == null)) break;
			WStack_160._0_4_ = pWVar26.magDespawn;
			pIVar14 = func_0x02600b74(float_TypeInfo,&WStack_160);
			pMVar21 = 0x0;
			pSVar16 = System_String.Format("empty mag gone on both at {0:F0} s (rule {1} s)",pIVar15,pIVar14);
			Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,pMVar21);
			if ((this.__8__1 == null) || (pWVar26 = this.__8__1.s, pWVar26 == null)) break;
			this._looseWait_5__14 = this._ejectedAt_5__13 + pWVar26.magDespawn + 2.5;
			goto code_r0x02922b48;
		case 0x10:
			this.__1__state = -1;
			if (__this_04 == null) break;
		code_r0x02922b48:
			if (((__this_04.A == null) || (this._pistolMag_5__4 == null)) || (pWVar9 = __this_04.A.core, pWVar9 == null)) break;
			pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._pistolMag_5__4.itemId);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if ((bVar2) && (fVar36 = UnityEngine_Time.get_time(), fVar36 < this._looseWait_5__14))
			{
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 0x10;
				goto code_r0x029231d8;
			}
			if ((__this_04.A == null) || ((this._pistolMag_5__4 == 0x0 || (pWVar9 = __this_04.A.core, pWVar9 == null)))) break;
			pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._pistolMag_5__4.itemId);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
			pSVar16 = "";
			if (!bVar2) {
				args = func_0x02600adc(object___TypeInfo,7);
				if ((pWVar10 == null) || (pWVar10._Grabbable_k__BackingField == null)) break;
				uStack_1c0 = CONCAT71(uStack_1c0._1_7_,pWVar10._Grabbable_k__BackingField.holdStill);
				pIVar15 = func_0x02600b74(bool_TypeInfo,&uStack_1c0);
				if (args == null) break;
				if ((pIVar15 != null) && (lVar13 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar13 == 0)) {
		code_r0x02923534:
					uVar20 = func_0x02600cac();
					FUN_02600b5c(uVar20,0);
				}
				if ((int)args.Length == 0) {
		code_r0x02923530:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pIVar15;
				func_0x026009b8(args.m_Items,pIVar15);
				if (pWVar10._Grabbable_k__BackingField == null) break;
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar10._Grabbable_k__BackingField);
				WStack_220.holdStill = bVar2;
				pIVar15 = func_0x02600b74(bool_TypeInfo,&WStack_220);
				if ((pIVar15 != null) && (lVar13 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02923534;
				if ((uint)args.Length < 2) goto code_r0x02923530;
				args[1] = pIVar15;
				func_0x026009b8(args.m_Items + 1,pIVar15);
				if (pWVar10._Grabbable_k__BackingField == null) break;
				uStack_280 = CONCAT71(uStack_280._1_7_, pWVar10._Grabbable_k__BackingField._IsAttached_k__BackingField);
				pIVar15 = func_0x02600b74(bool_TypeInfo,&uStack_280);
				if ((pIVar15 != null) && (lVar13 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02923534;
				if ((uint)args.Length < 3) goto code_r0x02923530;
				args[2] = pIVar15;
				func_0x026009b8(args.m_Items + 2,pIVar15);
				if (pWVar10._Grabbable_k__BackingField == null) break;
				uStack_2e0 = CONCAT71(uStack_2e0._1_7_, pWVar10._Grabbable_k__BackingField._HeldElsewhere_k__BackingField);
				pIVar15 = func_0x02600b74(bool_TypeInfo,&uStack_2e0);
				if ((pIVar15 != null) && (lVar13 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02923534;
				if ((uint)args.Length < 4) goto code_r0x02923530;
				args[3] = pIVar15;
				func_0x026009b8(args.m_Items + 3,pIVar15);
				if ((__this_04.A == null) || (pWVar9 = __this_04.A.core, pWVar9 == null)) break;
				iVar5 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(pWVar9,pWVar10);
				uStack_100 = CONCAT44(uStack_100._4_4_,iVar5);
				pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_100);
				if ((pIVar15 != null) && (lVar13 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02923534;
				if ((uint)args.Length < 5) goto code_r0x02923530;
				args[4] = pIVar15;
				func_0x026009b8(args.m_Items + 4,pIVar15);
				if ((__this_04.A == null) || (pWVar9 = __this_04.A.core, pWVar9 == null)) break;
				auStack_314[0] = Wardraft_Network_Items_ItemNetwork.IsRuntime(pWVar9,pWVar10);
				pIVar15 = func_0x02600b74(bool_TypeInfo,auStack_314);
				if ((pIVar15 != null) && (lVar13 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02923534;
				if ((uint)args.Length < 6) goto code_r0x02923530;
				args[5] = pIVar15;
				func_0x026009b8(args.m_Items + 5,pIVar15);
				if (__this_04.A == null) break;
				pWVar9 = __this_04.A.core;
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar36 = Wardraft_Match_DeathmatchItems.LooseLifetimeOn(pWVar9,pWVar10,0);
				WStack_160._0_4_ = fVar36;
				pIVar15 = func_0x02600b74(float_TypeInfo,&WStack_160);
				if ((pIVar15 != null) && (lVar13 = func_0x02600b70(pIVar15,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02923534;
				if ((uint)args.Length < 7) goto code_r0x02923530;
				args[6] = pIVar15;
				func_0x026009b8(args.m_Items + 6,pIVar15);
				pSVar16 = System_String.Format(" [A copy: holdStill {0}, held {1}, attached {2}, heldElsewhere {3}, ownedByOther {4}, runtime {5}, rule {6:F0} s]",args);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
			if (bVar2) {
				if (((__this_04.B == null) || (this._pistolMag_5__4 == null)) || (pWVar9 = __this_04.B.core, pWVar9 == null)) break;
				pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._pistolMag_5__4.itemId);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
			}
			else {
				bVar2 = false;
			}
			fVar36 = UnityEngine_Time.get_time();
			uStack_100 = CONCAT44(uStack_100._4_4_,fVar36 - this._ejectedAt_5__13);
			pIVar15 = func_0x02600b74(float_TypeInfo,&uStack_100);
			if ((this.__8__1 == null) || (pWVar26 = this.__8__1.s, pWVar26 == null)) break;
			WStack_160._0_4_ = pWVar26.magDespawn;
			pIVar14 = func_0x02600b74(float_TypeInfo,&WStack_160);
			what = System_String.Format("part-full mag ejected on ANOTHER machine (B) despawned by the master, {0:F1} s after the eject (rule {1} s){2}",pIVar15,pIVar14,pSVar16);
			Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,what,pSVar16);
			if ((__this_04.A == null) || ((this._looseMag_5__6 == 0x0 || (pWVar9 = __this_04.A.core, pWVar9 == null)))) break;
			pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._looseMag_5__6.itemId);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar2) {
				if ((pWVar10 == null) || (pWVar10._Grabbable_k__BackingField == null)) break;
				if (pWVar10._Grabbable_k__BackingField._IsAttached_k__BackingField == false) goto code_r0x029230c0;
				gun = this._pistol_5__5;
				pMVar21 = extraout_x1_10;
				if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_11;
				}
				iVar5 = Wardraft_Dev_DeathmatchItemsSelfTest.MagRounds(gun,pMVar21);
				bVar2 = iVar5 == 5;
			}
			else {
		code_r0x029230c0:
				bVar2 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
			pSVar16 = "the mag B loaded into the pistol stays (in use, seated on the master: attached {0}) {1:F1} s after its drop";
			if (bVar3) {
				if ((pWVar10 == null) || (pWVar10._Grabbable_k__BackingField == null)) break;
				bVar3 = pWVar10._Grabbable_k__BackingField._IsAttached_k__BackingField != false;
			}
			else {
				bVar3 = false;
			}
			WStack_160.holdStill = bVar3;
			pIVar15 = func_0x02600b74(bool_TypeInfo,&WStack_160);
			fVar36 = UnityEngine_Time.get_time();
			uStack_100 = CONCAT44(uStack_100._4_4_,fVar36 - this._looseDroppedAt_5__9);
			pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_100);
			pMVar21 = 0x0;
			pSVar16 = System_String.Format(pSVar16,pIVar15,pIVar14);
			Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,pMVar21);
			pWVar28 = this.__8__1;
			pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar6,pWVar28, (longlong) Method_Wardraft_Dev_DeathmatchItemsSelfTest_<>c__DisplayClass22_0_<Test>b__2__, 0x0);
			pIVar15 = func_0x02600c80(UnityEngine_WaitUntil_TypeInfo);
			FUN_054690fc(pIVar15,pSVar6,0);
			this.__2__current = pIVar15;
			func_0x026009b8(&this.__2__current,pIVar15);
			iVar5 = 0x11;
			goto code_r0x029231d8;
		case 0x11:
			this.__1__state = -1;
			if ((((__this_04 != null) && (__this_04.A != null)) && (this._wren_5__3 != null)) && (pWVar9 = __this_04.A.core, pWVar9 != null)) {
				pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._wren_5__3.itemId);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
				fVar36 = UnityEngine_Time.get_time();
				if (this.__8__1 != null) {
					uStack_100 = CONCAT44(uStack_100._4_4_,fVar36 - this.__8__1.wrenTouched);
					pIVar15 = func_0x02600b74(float_TypeInfo,&uStack_100);
					pSVar16 = System_String.Format("crate gun still there {0:F0} s after the last touch",pIVar15);
					Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,in_x3);
					pWVar28 = this.__8__1;
					pSVar6 = func_0x02600c80(System_Func<bool>_TypeInfo);
					System_Func<bool>.ctor(pSVar6,pWVar28, (longlong) Method_Wardraft_Dev_DeathmatchItemsSelfTest_<>c__DisplayClass22_0_<Test>b__3__, 0x0);
					pIVar15 = func_0x02600c80(UnityEngine_WaitUntil_TypeInfo);
					FUN_054690fc(pIVar15,pSVar6,0);
					this.__2__current = pIVar15;
					func_0x026009b8(&this.__2__current,pIVar15);
					iVar5 = 0x12;
					goto code_r0x029231d8;
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if ((((__this_04 != null) && (__this_04.A != null)) && (this._wren_5__3 != null)) && (pWVar9 = __this_04.A.core, pWVar9 != null)) {
				pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._wren_5__3.itemId);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
				if (bVar2) {
					if (((__this_04.B == null) || (this._wren_5__3 == null)) || (pWVar9 = __this_04.B.core, pWVar9 == null)) break;
					pWVar10 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._wren_5__3.itemId);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar10,null);
				}
				else {
					bVar2 = false;
				}
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.s, pWVar26 != null)) {
					uStack_100 = CONCAT44(uStack_100._4_4_,pWVar26.gunDespawn);
					pIVar15 = func_0x02600b74(float_TypeInfo,&uStack_100);
					pSVar16 = System_String.Format("crate gun gone on both (rule {0} s)",pIVar15);
					Wardraft_Dev_DeathmatchItemsSelfTest.Check(__this_04,bVar2,pSVar16,in_x3);
					pSVar33 = __this_04.report;
					pSVar16 = "RESULT: PASS";
					if (__this_04.failures != 0) {
						uStack_100 = CONCAT44(uStack_100._4_4_,__this_04.failures);
						pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_100);
						pSVar16 = System_String.Format("RESULT: FAIL ({0})",pIVar15);
					}
					if (pSVar33 != null) {
						System_Text_StringBuilder.AppendLine(pSVar33,pSVar16);
						pSVar33 = __this_04.report;
						if (pSVar33 != null) {
							pSVar16 =  (*(pSVar33.klass.vtable)._3_ToString.methodPtr) (pSVar33,(pSVar33.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppSVar17 = &Wardraft_Dev_DeathmatchItemsSelfTest. _LastReport_k__BackingField;
							*ppSVar17 = pSVar16;
							func_0x026009b8(ppSVar17,pSVar16);
							if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar16 = Wardraft_Dev_DeathmatchItemsSelfTest. _LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar16);
							System_IO_Directory.CreateDirectory("Logs");
							if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_IO_File.WriteAllText("Logs/deathmatch_items_selftest.txt", Wardraft_Dev_DeathmatchItemsSelfTest. _LastReport_k__BackingField);
							__this_04.server = 0x0;
							func_0x026009b8(&__this_04.server,0);
							if ((__this_04.A != null) && (pUVar18 = __this_04.A.root, pUVar18 != null)) {
								pUVar19 =  UnityEngine_Component.get_gameObject(pUVar18);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								UnityEngine_Object.Destroy(pUVar19);
								if ((__this_04.B != null) && (pUVar18 = __this_04.B.root, pUVar18 != null)) {
									pUVar19 =  UnityEngine_Component.get_gameObject(pUVar18);
									UnityEngine_Object.Destroy(pUVar19);
									pWVar9 = this._oldMain_5__2;
									Wardraft_Network_Items_ItemNetwork._Main_k__BackingField = pWVar9;
									func_0x026009b8(Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields,pWVar9);
									if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo);
									}
									Wardraft_Dev_DeathmatchItemsSelfTest. _Running_k__BackingField = false;
									return false;
								}
							}
						}
					}
				}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_DeathmatchItemsSelfTest_<Test>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class DeathmatchItemsSelfTest : MonoBehaviour // TypeDefIndex: 889
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	private FakeItemServer server; // 0x20
	private DeathmatchItemsSelfTest.World A; // 0x28
	private DeathmatchItemsSelfTest.World B; // 0x30
	private readonly StringBuilder report; // 0x38
	private int failures; // 0x40

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_DeathmatchItemsSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_DeathmatchItemsSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_DeathmatchItemsSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_DeathmatchItemsSelfTest. _LastReport_k__BackingField;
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

		if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_DeathmatchItemsSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_DeathmatchItemsSelfTest.Test(this,method);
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
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.report;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private DeathmatchItemsSelfTest.World Make(string name, int actor, Vector3 origin)
	{
		Il2CppObject *__this_00;
		Wardraft_Dev_DeathmatchItemsSelfTest_World_o *w;
		System_String_o *pSVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Interaction_HandGrabber_o *pWVar4;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar5;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		System_Func_T1__T2__TResult__o *__this_02;
		MethodInfo *method_00;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar6;
		Il2CppObject *pIVar7;
		Il2CppClass *pIVar8;
		uint *puVar9;
		Wardraft_Dev_FakeItemServer_Client_o **ppWVar10;
		UnityEngine_Transform_o **ppUVar11;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_DeathmatchItemsSelfTest_<>c__DisplayClass16_0_TypeInfo);
		System_Object.ctor(__this_00);
		w =  func_0x02600c80(Wardraft_Dev_DeathmatchItemsSelfTest_World_TypeInfo);
		System_Object.ctor(w);
		if (w != null) {
			w.name = name;
			func_0x026009b8(&w.name,name);
			(w.origin).x = origin.x;
			(w.origin).y = origin.y;
			(w.origin).z = origin.z;
			pSVar1 = System_String.Concat("__DMTest_",name);
			pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar2,pSVar1);
			if (pUVar2 != null) {
				pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
				ppUVar11 = &w.root;
				*ppUVar11 = pUVar3;
				func_0x026009b8(ppUVar11,pUVar3);
				if (*ppUVar11 != null) {
					UnityEngine_Transform.set_position(*ppUVar11,origin);
					pUVar2 = UnityEngine_GameObject.CreatePrimitive(3);
					if ((pUVar2 != null) && (pUVar3 = UnityEngine_GameObject.get_transform(pUVar2), pUVar3 != null)) {
						method_00 = 0x0;
						UnityEngine_Transform.SetParent(pUVar3,*ppUVar11,false);
						pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
						if (pUVar3 != null) {
							UnityEngine_Transform.set_localPosition(pUVar3,(UnityEngine_Vector3_o)ZEXT812(0xbf00000000000000));
							pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
							if (pUVar3 != null) {
								value.z = 30.0;
								value.x = 30.0;
								value.y = 1.0;
								UnityEngine_Transform.set_localScale(pUVar3,value);
								if ((Wardraft_Dev_DeathmatchItemsSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								local.z = -3.0;
								local.x = 0.0;
								local.y = 1.2;
								pWVar4 = Wardraft_Dev_DeathmatchItemsSelfTest.FakeHand(w,"Hand",5,local,method_00);
								w.hand = pWVar4;
								func_0x026009b8();
								local_00.z = -3.0;
								local_00.x = -0.4;
								local_00.y = 1.2;
								pWVar4 = Wardraft_Dev_DeathmatchItemsSelfTest.FakeHand(w,"LeftHand",4,local_00,method_00);
								w.left = pWVar4;
								func_0x026009b8();
								if (this.server != null) {
									pWVar5 = Wardraft_Dev_FakeItemServer.AddClient(this.server,actor);
									ppWVar10 = &w.client;
									*ppWVar10 = pWVar5;
									func_0x026009b8(ppWVar10);
									pWVar5 = *ppWVar10;
									pSVar1 = System_String.Concat("DM-",name);
									__this_01 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
									Wardraft_Network_Items_ItemNetwork.ctor(__this_01,pWVar5,pSVar1);
									if (__this_01 != null) {
										(__this_01._WorldOrigin_k__BackingField).x = origin.x;
										(__this_01._WorldOrigin_k__BackingField).y = origin.y;
										(__this_01._WorldOrigin_k__BackingField).z = origin.z;
										ppWVar6 = &w.core;
										*ppWVar6 = __this_01;
										func_0x026009b8(ppWVar6,__this_01);
										if (w.client != null) {
											w.client.Core = *ppWVar6;
											func_0x026009b8();
											if (__this_00 != null) {
												pIVar7 = __this_00 + 1;
												pIVar7.klass = *ppWVar6;
												func_0x026009b8(pIVar7);
												pIVar8 = pIVar7.klass;
												__this_02 =  func_0x02600c80(System_Func<NetworkedGrabbable,_int,_float>_TypeInfo);
												System_Func<object,_int,_float>.ctor(__this_02,__this_00, (longlong) Method_Wardraft_Dev_DeathmatchItemsSelfTest_<>c__DisplayClass16_0_<Make>b__0__,null);
												if (pIVar8 != null) {
													puVar9 = &(pIVar8._2).cctor_finished;
													*(System_Func_T1__T2__TResult__o **)puVar9 = __this_02;
													func_0x026009b8(puVar9,__this_02);
													return w;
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
		ThrowNullReferenceException();
	}

	private static HandGrabber FakeHand(DeathmatchItemsSelfTest.World w, string n, XRNode node, Vector3 local)
	{
		Il2CppType *handle;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar1;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		System_Type_o *pSVar2;
		System_Reflection_FieldInfo_o *__this_01;
		Il2CppObject *value;
		System_Collections_Generic_List_HandGrabber__o *__this_02;
		int iStack_44;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,n);
		if (((this != null) && (pUVar1 = UnityEngine_GameObject.get_transform(this), w != null)) && (pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,w.root,false);
			pUVar1 = UnityEngine_GameObject.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,local);
				__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
				handle = Wardraft_Interaction_HandGrabber_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_Type_TypeInfo);
				}
				pSVar2 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if (pSVar2 != null) {
					__this_01 =  (*(pSVar2.klass.vtable)._87_unknown.methodPtr) (pSVar2,"handNode",0x24, (pSVar2.klass.vtable)._87_unknown.method);
					iStack_44 = node;
					value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&iStack_44);
					if ((__this_01 != null) && (System_Reflection_FieldInfo.SetValue(__this_01,__this_00,value), __this_00 != null)) {
						UnityEngine_Behaviour.set_enabled(__this_00,false);
						if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_02 = Wardraft_Interaction_HandGrabber.All;
						if (__this_02 != null) {
							System_Collections_Generic_List<object>.Remove(__this_02, __this_00,  Method_System_Collections_Generic_List<HandGrabber>_Remove__);
							return __this_00;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		Wardraft_Dev_FakeItemServer_o *pWVar1;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		Il2CppObject *pIVar2;
		int index;
		int index_00;
		float fVar3;
		System_ValueTuple_float__int__object__o SVar4;
		System_ValueTuple_float__int__object__o SVar5;

		pWVar1 = this.server;
		if (pWVar1 == null) {
			return;
		}
		fVar3 = UnityEngine_Time.get_time();
		__this_00 = pWVar1.pending;
		if (__this_00 != null) {
			index_00 = 0;
			index = -1;
			do {
				while (__this_00._size <= index_00) {
					if (index < 0) {
						return;
					}
					SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
					pIVar2 = SVar4.Item3;
					if ((pWVar1.pending == null) || (System_Collections_Generic_List<ValueTuple<float,_int,_object>>.RemoveAt(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_RemoveAt__), pIVar2 == null)) goto LAB_0292ccec;
					(*pIVar2[1].monitor)(pIVar2[4].klass,pIVar2[2].monitor);
					__this_00 = pWVar1.pending;
					index_00 = 0;
					index = -1;
					if (__this_00 == null) goto LAB_0292ccec;
				}
				SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
				if (SVar4.Item1 <= fVar3) {
					if (-1 < index) {
						if (pWVar1.pending == null) break;
						SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (pWVar1.pending == null) break;
						SVar5 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (SVar5.Item2 <= SVar4.Item2) goto LAB_0292cc90;
					}
					index = index_00;
				}
		LAB_0292cc90:
				__this_00 = pWVar1.pending;
				index_00 = index_00 + 1;
			} while (__this_00 != null);
		}
		LAB_0292ccec:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		byte bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		int iVar9;
		VirtualInvokeData *pVVar10;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar11;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar12;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar13;
		Il2CppObject *arg2;
		System_String_o *pSVar14;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar15;
		MethodInfo *in_x5;
		Wardraft_Network_Items_IItemTransport_c *pWVar16;
		Wardraft_Network_Items_ItemNetwork_StaticFields *pWVar17;
		ulong uVar18;
		int *piVar19;
		Wardraft_Network_Items_IItemTransport_o *pWVar20;
		System_String_o *pSVar21;
		Wardraft_Network_Items_ItemNetwork_o *pWVar22;
		Il2CppClass *x_00;
		System_String_o *arg0;
		float fVar23;
		float fVar24;
		float fVar25;
		undefined1 auVar26 [16];

		if (this.server == null) {
			return;
		}
		if (this.A != null) {
			pWVar22 = this.A.core;
			fVar24 = UnityEngine_Time.get_deltaTime();
			if (pWVar22 != null) {
				Wardraft_Network_Items_ItemNetwork.Tick(pWVar22,fVar24);
				if (this.B != null) {
					pWVar22 = this.B.core;
					fVar24 = UnityEngine_Time.get_deltaTime();
					if (pWVar22 != null) {
						pWVar20 = pWVar22._Transport_k__BackingField;
						if (pWVar20 != null) {
							pWVar16 = pWVar20.klass;
							uVar1._0_1_ = (pWVar16._2).rank;
							uVar1._1_1_ = (pWVar16._2).minimumAlignment;
							uVar18 = (ulong)uVar1;
							if (uVar18 != 0) {
								piVar19 = &((pWVar16._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
										pVVar10 = pWVar16.vtable + *piVar19;
										goto LAB_0278f20c;
									}
									uVar18 = uVar18 - 1;
									piVar19 = piVar19 + 4;
								} while (uVar18 != 0);
							}
							pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,0);
		LAB_0278f20c:
							bVar5 = (*pVVar10.methodPtr)(pWVar20,pVVar10.method);
							pMVar15 = method_00;
							if ((bool)(bVar5 & 1) != (pWVar22._Active_k__BackingField != false)) {
								if ((bVar5 & 1) == 0) {
									Wardraft_Network_Items_ItemNetwork.Deactivate(pWVar22,method_00);
									pMVar15 = extraout_x1_00;
								}
								else {
									Wardraft_Network_Items_ItemNetwork.Activate(pWVar22,method_00);
									pMVar15 = extraout_x1;
								}
							}
							Wardraft_Network_Items_ItemNetwork.TickExpiry(pWVar22,pMVar15);
							if (pWVar22._Active_k__BackingField == false) {
								return;
							}
							fVar23 = UnityEngine_Time.get_time();
							pSVar11 = pWVar22.list;
							if (pSVar11 != null) {
								iVar7 = pSVar11._size + -1;
								if (iVar7 < 0) {
		LAB_0278f368:
									if (pWVar22.nextDriftCheck <= fVar23) {
										pSVar11 = pWVar22.list;
										pWVar22.nextDriftCheck = fVar23 + 1.0;
										if (pSVar11 == null) goto LAB_0278f498;
										iVar7 = pSVar11._size + -1;
										if (-1 < iVar7) {
											do {
												if (iVar7 < pSVar11._size) {
													x =  System_Collections_Generic_List<object>.get_Item(pSVar11,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar6 = UnityEngine_Object.op_Inequality(x,null);
													if (bVar6) {
														if (pWVar22.list == null) break;
														pMVar15 = Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__;
														pWVar12 =  System_Collections_Generic_List<object>.get_Item( pWVar22.list,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
														Wardraft_Network_Items_ItemNetwork.CheckDrift(pWVar22,pWVar12,pMVar15);
													}
												}
												iVar7 = iVar7 + -1;
												if (iVar7 < 0) goto LAB_0278f40c;
												pSVar11 = pWVar22.list;
											} while (pSVar11 != null);
											goto LAB_0278f498;
										}
									}
		LAB_0278f40c:
									pSVar11 = pWVar22.list;
									if (pSVar11 != null) {
										iVar7 = 0;
										while (iVar7 < pSVar11._size) {
											pIVar13 = System_Collections_Generic_List<object>.get_Item(pSVar11,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
											if (pIVar13 == null) goto LAB_0278f498;
											x_00 = pIVar13[3].klass;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
											if (bVar6) {
												if (((pWVar22.list == null) || (pIVar13 = System_Collections_Generic_List<object>.get_Item( pWVar22.list,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__), pIVar13 == null)) || (pIVar13[3].klass == null)) goto LAB_0278f498;
												Wardraft_Network_Items_NetworkedGun.NetTick(pIVar13[3].klass,fVar23);
											}
											pSVar11 = pWVar22.list;
											iVar7 = iVar7 + 1;
											if (pSVar11 == null) goto LAB_0278f498;
										}
										pWVar20 = pWVar22._Transport_k__BackingField;
										if (pWVar20 != null) {
											pWVar16 = pWVar20.klass;
											uVar2._0_1_ = (pWVar16._2).rank;
											uVar2._1_1_ = (pWVar16._2).minimumAlignment;
											uVar18 = (ulong)uVar2;
											if (uVar18 == 0) goto LAB_0278f4d4;
											piVar19 = &((pWVar16._1).interfaceOffsets).offset;
											goto LAB_0278f4bc;
										}
									}
								}
								else {
									do {
										pWVar12 =  System_Collections_Generic_List<object>.get_Item(pSVar11,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_get_Item__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										pMVar15 = 0x0;
										bVar6 = UnityEngine_Object.op_Equality(pWVar12,null);
										if (bVar6) {
											if (pWVar22.list == null) break;
											System_Collections_Generic_List<object>.RemoveAt(pWVar22.list,iVar7,  Method_System_Collections_Generic_List<NetworkedGrabbable>_RemoveAt__);
										}
										else {
											Wardraft_Network_Items_ItemNetwork.Reconcile(pWVar22,pWVar12,fVar23,pMVar15);
											Wardraft_Network_Items_ItemNetwork.ApplyAuthority(pWVar22,pWVar12,pMVar15);
										}
										iVar7 = iVar7 + -1;
										if (iVar7 < 0) goto LAB_0278f368;
										pSVar11 = pWVar22.list;
									} while (pSVar11 != null);
								}
							}
						}
		LAB_0278f498:
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar18 = uVar18 - 1;
			piVar19 = piVar19 + 4;
			if (uVar18 == 0) break;
		LAB_0278f4bc:
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
				pVVar10 = pWVar16.vtable + (*piVar19 + 6);
				goto LAB_0278f510;
			}
		}
		LAB_0278f4d4:
		pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,6);
		LAB_0278f510:
		fVar23 = (float)(*pVVar10.methodPtr)(pWVar20,pVVar10.method);
		if (fVar23 <= 1.0) {
			fVar23 = 1.0;
		}
		fVar23 = 1.0 / fVar23;
		fVar24 = pWVar22.streamTimer + fVar24;
		pWVar22.streamTimer = fVar24;
		pMVar15 = method_01;
		if (fVar23 <= fVar24) {
			fVar25 = fVar24 - fVar23;
			if (fVar23 <= fVar24 - fVar23) {
				fVar25 = fVar23;
			}
			pWVar22.streamTimer = fVar25;
			Wardraft_Network_Items_ItemNetwork.SendStream(pWVar22,fVar23,method_01);
			pMVar15 = extraout_x1_01;
		}
		Wardraft_Network_Items_ItemNetwork.FlushSpawns(pWVar22,pMVar15);
		Wardraft_Network_Items_ItemNetwork.TickImpacts(pWVar22,method_02);
		if (0.0 <= pWVar22.reaskSince) {
			fVar24 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar24 - pWVar22.reaskSince <= 20.0) {
				pWVar20 = pWVar22._Transport_k__BackingField;
				if (pWVar20 == null) {
		LAB_02792fe4:
					ThrowNullReferenceException();
				}
				pWVar16 = pWVar20.klass;
				uVar3._0_1_ = (pWVar16._2).rank;
				uVar3._1_1_ = (pWVar16._2).minimumAlignment;
				uVar18 = (ulong)uVar3;
				if (uVar18 != 0) {
					piVar19 = &((pWVar16._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar10 = pWVar16.vtable + (*piVar19 + 3);
							goto LAB_02792dc4;
						}
						uVar18 = uVar18 - 1;
						piVar19 = piVar19 + 4;
					} while (uVar18 != 0);
				}
				pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02792dc4:
				iVar7 = (*pVVar10.methodPtr)(pWVar20,pVVar10.method);
				if ((iVar7 != 0) && (iVar7 != pWVar22.reaskLeaver)) {
					iVar8 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(pWVar22,method_03);
					if (iVar7 != iVar8) {
						pWVar20 = pWVar22._Transport_k__BackingField;
						if (pWVar20 == null) goto LAB_02792fe4;
						pWVar16 = pWVar20.klass;
						uVar4._0_1_ = (pWVar16._2).rank;
						uVar4._1_1_ = (pWVar16._2).minimumAlignment;
						uVar18 = (ulong)uVar4;
						if (uVar18 != 0) {
							piVar19 = &((pWVar16._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
									pVVar10 = pWVar16.vtable + (*piVar19 + 4);
									goto LAB_02792e50;
								}
								uVar18 = uVar18 - 1;
								piVar19 = piVar19 + 4;
							} while (uVar18 != 0);
						}
						pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar20,Wardraft_Network_Items_IItemTransport_TypeInfo,4);
		LAB_02792e50:
						uVar18 = (*pVVar10.methodPtr)(pWVar20,iVar7,pVVar10.method);
						if ((uVar18 & 1) == 0) {
							return;
						}
					}
					pWVar22.askedMaster = iVar7;
					pWVar22.reaskSince = -1.0;
					pWVar17 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					iVar8 = pWVar17._SnapshotReasks_k__BackingField;
					if (cRam0000000005e0969d == '\0') {
						func_0x02600a0c(&Wardraft_Network_Items_ItemNetwork_TypeInfo);
						cRam0000000005e0969d = '\x01';
						pWVar17 = Wardraft_Network_Items_ItemNetwork_TypeInfo.static_fields;
					}
					pWVar17._SnapshotReasks_k__BackingField = iVar8 + 1;
					arg0 = pWVar22.Name;
					auVar26 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffc8);
					iVar8 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(pWVar22,auVar26._8_8_);
					pSVar21 = "[{0}] the master we asked (actor {1}) left inside our join window: asking {2} for the item records again.";
					pSVar14 = "everybody (we are the master now)";
					if (iVar7 != iVar8) {
						pSVar14 = System_Int32.ToString((int)&stack0xffffffffffffffcc);
						pSVar14 = System_String.Concat("the new master ",pSVar14);
					}
					pSVar21 = System_String.Format(pSVar21,arg0,auVar26._0_8_,pSVar14);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar21);
					auVar26 = func_0x02600adc(byte___TypeInfo,0);
					iVar9 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(pWVar22,auVar26._8_8_);
					iVar8 = 0;
					if (iVar7 != iVar9) {
						iVar8 = iVar7;
					}
					Wardraft_Network_Items_ItemNetwork.Send(pWVar22,0x9c,auVar26._0_8_,true,iVar8,in_x5);
				}
			}
			else {
				pWVar22.reaskSince = -1.0;
				pSVar21 = pWVar22.Name;
				pIVar13 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffc8);
				arg2 = func_0x02600b74(float_TypeInfo,&stack0xffffffffffffffc4);
				pSVar21 = System_String.Format("[{0}] item re-ask after actor {1} left: no new master in {2:F0} s, given up.",pSVar21,pIVar13,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar21);
			}
		}
		return;
	}

	private NetworkedGrabbable Copy(DeathmatchItemsSelfTest.World w, NetworkedGrabbable item)
	{
		int key;
		bool bVar1;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *pWVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_28;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(item,null);
		if (!bVar1) {
			return 0x0;
		}
		key = item.itemId;
		pWStack_28 = 0x0;
		__this_00 = pWVar2.items;
		if (__this_00 != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_00,key, (Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TryGetValue__);
			if (!bVar1) {
				pWStack_28 = 0x0;
			}
			return pWStack_28;
		}
		ThrowNullReferenceException();
	}

	private static int MagRounds(NetworkedGrabbable gun)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Gun_o *x;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		Wardraft_Weapons_MagazineWell_o *x_01;
		Wardraft_Weapons_Magazine_o *pWVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(gun,null);
		x = 0x0;
		if (bVar1) {
			if (gun == null) goto LAB_02920d54;
			x_00 = gun._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			x = 0x0;
			if (bVar1) {
				if (gun._Gun_k__BackingField == null) goto LAB_02920d54;
				x = gun._Gun_k__BackingField.gun;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return -1;
		}
		if (x != null) {
			x_01 = x.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
			if (!bVar1) {
				return -1;
			}
			if (x.magazineWell != null) {
				pWVar2 = x.magazineWell._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
				if (!bVar1) {
					return -1;
				}
				if ((x.magazineWell != null) && (pWVar2 = x.magazineWell._Current_k__BackingField, pWVar2 != null)) {
					return pWVar2._Rounds_k__BackingField;
				}
			}
		}
		LAB_02920d54:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(DeathmatchItemsSelfTest.<Test>d__22))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_DeathmatchItemsSelfTest_<Test>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Text_StringBuilder_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(__this_00);
		this.report = __this_00;
		func_0x026009b8(&this.report,__this_00);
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_DeathmatchItemsSelfTest. _LastReport_k__BackingField;
		*ppSVar4 = "";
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

