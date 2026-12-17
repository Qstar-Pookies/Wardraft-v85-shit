// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class AimAccuracySelfTest.<>c__DisplayClass27_0 // TypeDefIndex: 734
{
	// Fields
	public HandGrabber right; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class AimAccuracySelfTest.<>c__DisplayClass27_1 // TypeDefIndex: 735
{
	// Fields
	public List<ShotInfo> shots; // 0x10
	public Transform rearT; // 0x18
	public Transform frontT; // 0x20
	public float angErr; // 0x28
	public float lineErr; // 0x2C
	public Pose gunPoseAtShot; // 0x30
	public Gun gun; // 0x50
	public Pose handPoseAtShot; // 0x58
	public bool preRecoil; // 0x74
	public Quaternion lr; // 0x78
	public AimAccuracySelfTest.<>c__DisplayClass27_0 CS$<>8__locals1; // 0x88

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RealTrigger>b__0(ShotInfo s)
	{
		Wardraft_Weapons_ShotInfo_o *pWVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_ShotInfo__o *__this_00;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		bool bVar7;
		Wardraft_Weapons_ShotInfo_array *pWVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Dev_AimAccuracySelfTest___c__DisplayClass27_0_o *pWVar10;
		float fVar11;
		float fVar12;
		undefined8 uVar13;
		double dVar14;
		undefined8 uVar15;
		float fVar16;
		undefined4 uVar17;
		undefined8 uVar18;
		undefined8 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined8 uVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Quaternion_o UVar33;
		float fStack_114;
		float fStack_110;
		Wardraft_Weapons_ShotInfo_o WStack_100;
		Wardraft_Weapons_ShotInfo_o WStack_c0;

		pMVar4 = Method_System_Collections_Generic_List<ShotInfo>_Add__;
		uVar24 = *(undefined8 *)&(s.direction).z;
		uVar22 = (s.direction).x;
		uVar23 = (s.direction).y;
		uVar15 = *(undefined8 *)&(s.blockPoint).z;
		uVar13._0_4_ = (s.blockPoint).x;
		uVar13._4_4_ = (s.blockPoint).y;
		uVar18 = *(undefined8 *)&(s.blockNormal).z;
		uVar17 = (s.blockNormal).y;
		uVar20 = (s.origin).y;
		uVar21 = (s.origin).z;
		uVar19._0_2_ = s.sequence;
		uVar19._2_2_ = *(undefined2 *)&s.field_0x2;
		uVar19._4_4_ = (s.origin).x;
		__this_00 = this.shots;
		fStack_114 = (float)((ulong)uVar15 >> 0x20);
		if (__this_00 != null) {
			WStack_100.direction.z = (float)uVar24;
			WStack_100._28_4_ = SUB84((ulong)uVar24 >> 0x20,0);
			WStack_100.blockPoint.z = (float)uVar15;
			WStack_100.blockNormal.x = fStack_114;
			WStack_100.blockNormal.y = (float)uVar17;
			pWVar8 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			WStack_100._0_8_ = uVar19;
			WStack_100.origin.y = (float)uVar20;
			WStack_100.origin.z = (float)uVar21;
			WStack_100.direction.x = (float)uVar22;
			WStack_100.direction.y = (float)uVar23;
			WStack_100.blockPoint._0_8_ = uVar13;
			WStack_100._52_8_ = uVar18;
			if (pWVar8 != null) {
				uVar3 = __this_00._size;
				if (uVar3 < (uint)pWVar8.Length) {
					__this_00._size = uVar3 + 1;
					*(undefined8 *)&pWVar8[(int)uVar3].blockNormal.z = uVar18;
					pWVar8[(int)uVar3].blockNormal.x = fStack_114;
					pWVar8[(int)uVar3].blockNormal.y = (float)uVar17;
					*(undefined8 *)&pWVar8[(int)uVar3].direction.z = uVar24;
					pWVar8[(int)uVar3].direction.x = (float)uVar22;
					pWVar8[(int)uVar3].direction.y = (float)uVar23;
					*(undefined8 *)&pWVar8[(int)uVar3].blockPoint.z = uVar15;
					pWVar8[(int)uVar3].blockPoint.x = (float)uVar13;
					pWVar8[(int)uVar3].blockPoint.y = uVar13._4_4_;
					pWVar1 = pWVar8.m_Items + (int)uVar3;
					pWVar8[(int)uVar3].origin.y = (float)uVar20;
					pWVar8[(int)uVar3].origin.z = (float)uVar21;
					pWVar1.sequence = (ushort)uVar19;
					*(undefined2 *)&pWVar1.field_0x2 = uVar19._2_2_;
					(pWVar1.origin).x = uVar19._4_4_;
				}
				else {
					WStack_c0.blockPoint.z = WStack_100.blockPoint.z;
					WStack_c0.blockNormal.x = fStack_114;
					WStack_c0.blockNormal.y = (float)uVar17;
					WStack_c0._0_8_ = uVar19;
					WStack_c0.origin.y = (float)uVar20;
					WStack_c0.origin.z = (float)uVar21;
					WStack_c0.direction.x = (float)uVar22;
					WStack_c0.direction.y = (float)uVar23;
					WStack_c0.direction.z = WStack_100.direction.z;
					WStack_c0._28_4_ = WStack_100._28_4_;
					WStack_c0.blockPoint._0_8_ = uVar13;
					WStack_c0._52_8_ = uVar18;
					System_Collections_Generic_List<ShotInfo>.AddWithResize(__this_00,&WStack_c0, *(MethodInfo_3591888 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				if (this.rearT != null) {
					UVar31 = UnityEngine_Transform.get_position(this.rearT);
					if (this.frontT != null) {
						UVar32 = UnityEngine_Transform.get_position(this.frontT);
						fVar29 = UVar32.x - UVar31.x;
						fVar27 = UVar32.y - UVar31.y;
						fVar25 = UVar32.z - UVar31.z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar11 = SQRT(fVar25 * fVar25 + fVar29 * fVar29 + fVar27 * fVar27);
						if (fVar11 <= 1e-05) {
							pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar29 = (pUVar9.zeroVector).x;
							fVar27 = (pUVar9.zeroVector).y;
							fVar25 = (pUVar9.zeroVector).z;
						}
						else {
							fVar29 = fVar29 / fVar11;
							fVar27 = fVar27 / fVar11;
							fVar25 = fVar25 / fVar11;
						}
						fVar11 = this.angErr;
						fVar30 = (s.direction).x;
						fVar26 = (s.direction).y;
						fVar28 = (s.direction).z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar12 = SQRT((fVar25 * fVar25 + fVar29 * fVar29 + fVar27 * fVar27) * (fVar28 * fVar28 + fVar30 * fVar30 + fVar26 * fVar26));
						fVar16 = 0.0;
						if (1e-15 <= fVar12) {
							fVar12 = (fVar25 * fVar28 + fVar29 * fVar30 + fVar27 * fVar26) / fVar12;
							if (fVar12 < -1.0) {
								fVar12 = -1.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar14 = (double)FUN_05699c10((double)fVar12);
							fVar16 = (float)dVar14 * 57.29578;
						}
						fVar26 = this.lineErr;
						if (fVar11 <= fVar16) {
							fVar11 = fVar16;
						}
						this.angErr = fVar11;
						fVar28 = (s.origin).x - UVar31.x;
						fVar12 = (s.origin).y - UVar31.y;
						fVar30 = (s.origin).z - UVar31.z;
						fVar11 = fVar25 * fVar30 + fVar29 * fVar28 + fVar27 * fVar12;
						fVar28 = fVar28 - fVar29 * fVar11;
						fVar12 = fVar12 - fVar27 * fVar11;
						fVar30 = fVar30 - fVar25 * fVar11;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar25 = SQRT(fVar30 * fVar30 + fVar28 * fVar28 + fVar12 * fVar12);
						if (fVar26 <= fVar25) {
							fVar26 = fVar25;
						}
						this.lineErr = fVar26;
						if ((this.gun != null) && (pUVar5 = UnityEngine_Component.get_transform(this.gun), pUVar5 != null)) {
							UVar31 = UnityEngine_Transform.get_position(pUVar5);
							if ((this.gun != null) && (pUVar5 = UnityEngine_Component.get_transform(this.gun), pUVar5 != null)) {
								UVar33 = UnityEngine_Transform.get_rotation(pUVar5);
								WStack_c0.sequence = 0;
								WStack_c0._2_2_ = 0;
								WStack_c0.origin.x = 0.0;
								WStack_c0.origin.y = 0.0;
								WStack_c0.origin.z = 0.0;
								WStack_c0.direction.z = 0.0;
								WStack_c0.direction.x = 0.0;
								WStack_c0.direction.y = 0.0;
								UnityEngine_Pose.ctor(&WStack_c0,UVar31,UVar33);
								pWVar10 = this.CS___8__locals1;
								(this.gunPoseAtShot).rotation.z = WStack_c0.direction.y;
								(this.gunPoseAtShot).rotation.w = WStack_c0.direction.z;
								(this.gunPoseAtShot).rotation.x = WStack_c0.origin.z;
								(this.gunPoseAtShot).rotation.y = WStack_c0.direction.x;
								*(ulong *)&(this.gunPoseAtShot).position.z = CONCAT44(WStack_c0.origin.z,WStack_c0.origin.y);
								*(undefined8 *)&(this.gunPoseAtShot).position = WStack_c0._0_8_;
								if (((pWVar10 != null) && (pWVar6 = pWVar10.right, pWVar6 != null)) && (pUVar5 = UnityEngine_Component.get_transform(pWVar6), pUVar5 != null)) {
									UVar31 = UnityEngine_Transform.get_position(pUVar5);
									if (((this.CS___8__locals1 != null) && (pWVar6 = this.CS___8__locals1.right, pWVar6 != null)) && (pUVar5 = UnityEngine_Component.get_transform(pWVar6), pUVar5 != null)) {
										UVar33 = UnityEngine_Transform.get_rotation(pUVar5);
										WStack_100.sequence = 0;
										WStack_100._2_2_ = 0;
										WStack_100.origin.x = 0.0;
										WStack_100.origin.y = 0.0;
										WStack_100.origin.z = 0.0;
										WStack_100.direction.z = 0.0;
										WStack_100.direction.x = 0.0;
										WStack_100.direction.y = 0.0;
										UnityEngine_Pose.ctor(&WStack_100,UVar31,UVar33);
										pWVar10 = this.CS___8__locals1;
										(this.handPoseAtShot).rotation.z = WStack_100.direction.y;
										(this.handPoseAtShot).rotation.w = WStack_100.direction.z;
										(this.handPoseAtShot).rotation.x = WStack_100.origin.z;
										(this.handPoseAtShot).rotation.y = WStack_100.direction.x;
										*(ulong *)&(this.handPoseAtShot).position.z = CONCAT44(WStack_100.origin.z,WStack_100.origin.y);
										*(undefined8 *)&(this.handPoseAtShot).position = WStack_100._0_8_;
										if ((pWVar10 != null) && (pWVar6 = pWVar10.right, pWVar6 != null)) {
											bVar2 = this.preRecoil;
											pUVar5 = UnityEngine_Component.get_transform(pWVar6);
											if (pUVar5 != null) {
												UVar33 = UnityEngine_Transform.get_rotation(pUVar5);
												UVar33 = UnityEngine_Quaternion.Inverse(UVar33);
												fVar11 = UVar33.w;
												fVar29 = UVar33.z;
												fVar27 = UVar33.y;
												fVar25 = UVar33.x;
												if ((this.gun != null) && (pUVar5 = UnityEngine_Component.get_transform(this.gun), pUVar5 != null)) {
													UVar33 = UnityEngine_Transform.get_rotation(pUVar5);
													fVar12 = UVar33.w;
													fVar30 = UVar33.z;
													fVar28 = UVar33.y;
													fVar26 = UVar33.x;
													fVar25 = (float)NEON_fminnm(ABS((this.lr).w * (((fVar11 * fVar12 - fVar25 * fVar26) - fVar27 * fVar28) - fVar29 * fVar30) + (this.lr).z * ((fVar25 * fVar28 + fVar11 * fVar30 + fVar29 * fVar12) - fVar27 * fVar26) + (this.lr).x * ((fVar27 * fVar30 + fVar11 * fVar26 + fVar25 * fVar12) - fVar29 * fVar28) + (this.lr).y * ((fVar29 * fVar26 + fVar11 * fVar28 + fVar27 * fVar12) - fVar25 * fVar30)),0x3f800000);
													if (0.999999 < fVar25) {
														bVar7 = true;
													}
													else {
														fVar25 = (float)func_0x05699b20();
														bVar7 = (fVar25 + fVar25) * 57.29578 < 0.05;
													}
													this.preRecoil = (bool)(bVar2 & bVar7);
													return;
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
}

// Namespace: 
[CompilerGenerated]
private sealed class AimAccuracySelfTest.<F>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 736
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int n; // 0x20
	private int <i>5__2; // 0x24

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

		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar1 = this._i_5__2 + 1;
			this._i_5__2 = iVar1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			this._i_5__2 = 0;
			iVar1 = 0;
		}
		if (this.n <= iVar1) {
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		this.__1__state = 1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AimAccuracySelfTest_<F>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class AimAccuracySelfTest.<RealTrigger>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 737
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AimAccuracySelfTest <>4__this; // 0x20
	private AimAccuracySelfTest.<>c__DisplayClass27_0 <>8__1; // 0x28
	private AimAccuracySelfTest.<>c__DisplayClass27_1 <>8__2; // 0x30
	public ItemPrefabLibrary lib; // 0x38
	private ItemNetwork <net>5__2; // 0x40
	private NetworkDemoDriver <demo>5__3; // 0x48
	private HandGrabber <left>5__4; // 0x50
	private CombatNetwork <core>5__5; // 0x58
	private Transform <head>5__6; // 0x60
	private string[] <>7__wrap6; // 0x68
	private int <>7__wrap7; // 0x70
	private string <key>5__9; // 0x78
	private NetworkedGrabbable <mag>5__10; // 0x80
	private NetworkedGrabbable <g>5__11; // 0x88
	private Vector3 <fwd>5__12; // 0x90
	private Vector3 <basePos>5__13; // 0x9C
	private Rigidbody <body>5__14; // 0xA8
	private bool <rigid>5__15; // 0xB0
	private Vector3 <lp>5__16; // 0xB4
	private float <maxDp>5__17; // 0xC0
	private float <maxDa>5__18; // 0xC4
	private float <wallAt>5__19; // 0xC8
	private Vector3 <target>5__20; // 0xCC
	private GameObject <wall>5__21; // 0xD8
	private Action<ShotInfo> <onFired>5__22; // 0xE0
	private Transform <bEye>5__23; // 0xE8
	private HashSet<Bullet> <before>5__24; // 0xF0
	private List<Bullet> <mine>5__25; // 0xF8
	private GameObject <remoteHolder>5__26; // 0x100
	private List<Bullet> <remoteBullets>5__27; // 0x108
	private float <until>5__28; // 0x110
	private int <i>5__29; // 0x114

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
		int iVar2;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o fromDirection;
		UnityEngine_Vector3_o fromDirection_00;
		Wardraft_Weapons_SightEye_c *pWVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		uint uVar8;
		UnityEngine_Transform_o **ppUVar9;
		UnityEngine_GameObject_o *pUVar10;
		System_Type_o *pSVar11;
		System_Collections_Generic_HashSet_object__o *pSVar12;
		Il2CppObject *pIVar13;
		System_Action_ShotInfo__o *__this_00;
		UnityEngine_Transform_o *pUVar14;
		System_Object_array *pSVar15;
		long lVar16;
		System_Collections_Generic_List_Bullet__o *pSVar17;
		System_Collections_Generic_List_Vector3__o *__this_01;
		System_Collections_Generic_List_Vector3__o *__this_02;
		undefined8 uVar18;
		System_Collections_IEnumerator_o *pSVar19;
		Wardraft_Dev_AimAccuracySelfTest___c__DisplayClass27_1_o *pWVar20;
		UnityEngine_Transform_o *pUVar21;
		Wardraft_Dev_AimAccuracySelfTest_c *method_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar22;
		Wardraft_Weapons_Gun_o *pWVar23;
		MethodInfo *extraout_x1_09;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar24;
		ulong uVar25;
		Wardraft_Weapons_Bullet_array *pWVar26;
		System_Collections_Generic_List_ShotInfo__o *pSVar27;
		Wardraft_Weapons_GunData_o *pWVar28;
		System_String_o **ppSVar29;
		Wardraft_Dev_AimAccuracySelfTest___c__DisplayClass27_0_o *pWVar30;
		Wardraft_Network_Items_NetworkedGun_o *pWVar31;
		Wardraft_Interaction_HandGrabber_o *pWVar32;
		UnityEngine_Vector3_StaticFields *pUVar33;
		int iVar34;
		Wardraft_Weapons_SightEye_StaticFields *pWVar35;
		UnityEngine_Vector3_array *pUVar36;
		System_String_array *pSVar37;
		Wardraft_Dev_AimAccuracySelfTest_o *__this_03;
		Wardraft_Weapons_MagazineWell_o *pWVar38;
		Wardraft_Weapons_Magazine_o *pWVar39;
		UnityEngine_Rigidbody_o **ppUVar40;
		UnityEngine_Object_o *pUVar41;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar42;
		Wardraft_Weapons_Revolver_o *pWVar43;
		Wardraft_Dev_AimAccuracySelfTest___c__DisplayClass27_0_o **ppWVar44;
		System_Collections_Generic_List_Bullet__o **ppSVar45;
		UnityEngine_GameObject_o **ppUVar46;
		System_Collections_Generic_List_ShotInfo__o **ppSVar47;
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *pSVar48;
		Wardraft_Dev_AimAccuracySelfTest___c__DisplayClass27_1_o **ppWVar49;
		uint uVar50;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar51;
		System_String_o *pSVar52;
		Wardraft_Weapons_Bullet_o *pWVar53;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_04;
		System_String_o **ppSVar54;
		int iVar55;
		Wardraft_Network_Items_ItemNetwork_o *pWVar56;
		Wardraft_Weapons_Gun_o **ppWVar57;
		UnityEngine_Rigidbody_o *pUVar58;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar59;
		ulong uVar60;
		undefined4 uVar61;
		undefined4 uVar62;
		float fVar63;
		undefined4 uVar64;
		undefined4 uVar65;
		float fVar66;
		float fVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		float fVar73;
		float fVar74;
		float fVar75;
		float fVar76;
		undefined4 uVar77;
		float fVar78;
		undefined4 uVar79;
		float fVar80;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o UVar81;
		UnityEngine_Vector3_o UVar82;
		UnityEngine_Quaternion_o value_03;
		UnityEngine_Quaternion_o value_04;
		UnityEngine_Quaternion_o value_05;
		UnityEngine_Quaternion_o UVar83;
		UnityEngine_Vector3_o direction;
		float fStack_2a4;
		System_Collections_Generic_List_T__o *pSStack_2a0;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_298;
		UnityEngine_Vector2_o UStack_290;
		float fStack_288;
		bool bStack_284;
		bool bStack_283;
		undefined2 uStack_282;
		Wardraft_Interaction_HandGrabber_o *pWStack_280;
		float fStack_26c;
		ushort uStack_268;
		undefined2 uStack_266;
		undefined1 auStack_260 [8];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_258;
		UnityEngine_Vector2_o UStack_250;
		undefined8 uStack_248;
		Wardraft_Interaction_HandGrabber_o *pWStack_240;
		int iStack_238;
		undefined4 uStack_234;
		float fStack_22c;
		ushort uStack_228;
		undefined2 uStack_226;
		System_Collections_Generic_List_T__o *pSStack_220;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_218;
		UnityEngine_Vector2_o UStack_210;
		float fStack_208;
		bool bStack_204;
		bool bStack_203;
		undefined2 uStack_202;
		Wardraft_Interaction_HandGrabber_o *pWStack_200;
		undefined8 uStack_1f8;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1f0;
		undefined1 auStack_1c0 [8];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_1b8;
		UnityEngine_Vector2_o UStack_1b0;
		undefined8 uStack_1a8;
		UnityEngine_Vector3_o UStack_1a0;
		UnityEngine_Vector3_o UStack_190;
		UnityEngine_Vector3_o UStack_180;
		UnityEngine_Vector3_o UStack_170;
		undefined1 auStack_160 [8];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_158;
		UnityEngine_Vector2_o UStack_150;
		UnityEngine_Vector3_o UStack_140;
		System_Collections_Generic_List_T__o *pSStack_130;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_128;
		UnityEngine_Vector2_o UStack_120;
		undefined8 uStack_118;
		Wardraft_Interaction_HandGrabber_o *pWStack_110;
		undefined8 uStack_108;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_Vector3_o UStack_d0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_c0;

		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_140.z = 0.0;
		UStack_140.x = 0.0;
		UStack_140.y = 0.0;
		auStack_160 = (undefined1  [8])0x0;
		pWStack_158 = 0x0;
		UStack_150.x = 0.0;
		UStack_150.y = 0.0;
		UStack_170.z = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		UStack_180.z = 0.0;
		UStack_180.x = 0.0;
		UStack_180.y = 0.0;
		UStack_190.z = 0.0;
		UStack_190.x = 0.0;
		UStack_190.y = 0.0;
		UStack_1a0.z = 0.0;
		UStack_1a0.x = 0.0;
		UStack_1a0.y = 0.0;
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		uStack_118._0_4_ = 0.0;
		uStack_118._4_1_ = false;
		uStack_118._5_1_ = false;
		uStack_118._6_2_ = 0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		uStack_108._0_4_ = 0;
		uStack_108._4_4_ = 0;
		pWStack_110 = 0x0;
		pWStack_128 = 0x0;
		pSStack_130 = 0x0;
		pWStack_1b8 = 0x0;
		auStack_1c0 = (undefined1  [8])0x0;
		uStack_1a8._0_4_ = 0.0;
		uStack_1a8._4_1_ = false;
		uStack_1a8._5_1_ = false;
		uStack_1a8._6_2_ = 0;
		UStack_1b0.x = 0.0;
		UStack_1b0.y = 0.0;
		if (0xc < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar30 =  func_0x02600c80(Wardraft_Dev_AimAccuracySelfTest_<>c__DisplayClass27_0_TypeInfo);
			System_Object.ctor(pWVar30);
			ppWVar44 = &this.__8__1;
			*ppWVar44 = pWVar30;
			func_0x026009b8(ppWVar44,pWVar30);
			if ((__this_03 == null) || (__this_03.report == null)) goto code_r0x0289a730;
			System_Text_StringBuilder.AppendLine(__this_03.report,"-- B) real local player, real trigger pull, remote replay");
			this._net_5__2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar42 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar51 = &this._demo_5__3;
			*ppWVar51 = pWVar42;
			func_0x026009b8(ppWVar51,pWVar42);
			bVar6 = UnityEngine_Object.op_Inequality(*ppWVar51,null);
			if (bVar6) {
				if (*ppWVar51 == null) goto code_r0x0289a730;
				UnityEngine_Behaviour.set_enabled(*ppWVar51,false);
			}
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.StopXR();
			if (*ppWVar44 == null) goto code_r0x0289a730;
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__4,&(*ppWVar44).right);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._core_5__5 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(&this._core_5__5);
			if (this._net_5__2 == null) {
		code_r0x02896d84:
				Wardraft_Dev_AimAccuracySelfTest.Check(__this_03,false,"B needs the spawned local player",in_x3);
				return false;
			}
			if (*ppWVar44 == null) goto code_r0x0289a730;
			pWVar32 = (*ppWVar44).right;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar32,null);
			if (bVar6) goto code_r0x02896d84;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			pUVar21 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
			this._head_5__6 = pUVar21;
			func_0x026009b8();
			if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.__7__wrap6 = Wardraft_Dev_AimAccuracySelfTest.Keys;
			func_0x026009b8(&this.__7__wrap6);
			uVar50 = 0;
			this.__7__wrap7 = 0;
			while( true ) {
				pSVar37 = this.__7__wrap6;
				if (pSVar37 == null) break;
				uVar8 = (uint)pSVar37.Length;
				if ((int)uVar8 <= (int)uVar50) {
					this.__7__wrap6 = 0x0;
					func_0x026009b8(&this.__7__wrap6,0);
					if (this.__8__1 != null) {
						pWVar32 = this.__8__1.right;
						auStack_260 = (undefined1  [8])0x0;
						pWStack_258 = 0x0;
						UStack_250.x = 0.0;
						UStack_250.y = 0.0;
						if (pWVar32 != null) {
							(pWVar32._Simulated_k__BackingField).value.stick.x = 0.0;
							(pWVar32._Simulated_k__BackingField).value.stick.y = 0.0;
							(pWVar32._Simulated_k__BackingField).value.trigger = 0.0;
							(pWVar32._Simulated_k__BackingField).value.primary = false;
							(pWVar32._Simulated_k__BackingField).value.secondary = false;
							*(undefined2 *)&(pWVar32._Simulated_k__BackingField).value.field_0xa = 0;
							(pWVar32._Simulated_k__BackingField).hasValue = false;
							*(undefined3 *)&(pWVar32._Simulated_k__BackingField).field_0x1 = 0;
							(pWVar32._Simulated_k__BackingField).value.grip = 0.0;
							pWVar42 = this._demo_5__3;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(pWVar42,null);
							if (!bVar6) {
								return false;
							}
							if (this._demo_5__3 != null) {
								UnityEngine_Behaviour.set_enabled(this._demo_5__3,true);
								return false;
							}
						}
					}
					break;
				}
				if (uVar8 <= uVar50) goto code_r0x0289a734;
				ppSVar54 = &this._key_5__9;
				*ppSVar54 = pSVar37[(int)uVar50];
				func_0x026009b8(ppSVar54);
				pWVar20 =  func_0x02600c80(Wardraft_Dev_AimAccuracySelfTest_<>c__DisplayClass27_1_TypeInfo);
				System_Object.ctor(pWVar20);
				ppWVar49 = &this.__8__2;
				*ppWVar49 = pWVar20;
				func_0x026009b8(ppWVar49,pWVar20);
				if (*ppWVar49 == null) break;
				(*ppWVar49).CS___8__locals1 = this.__8__1;
				func_0x026009b8();
				bVar6 = System_String.op_Equality(*ppSVar54,"Glock");
				if (bVar6) {
					ppSVar29 = &"GlockMag";
		code_r0x02899f64:
					pSVar52 = *ppSVar29;
				}
				else {
					bVar6 = System_String.op_Equality(*ppSVar54,"TEC9");
					if (bVar6) {
						ppSVar29 = &"TEC9Mag";
						goto code_r0x02899f64;
					}
					pSVar52 = System_String.Concat(*ppSVar54,"Mag");
				}
				bVar6 = System_String.op_Inequality(*ppSVar54,"Harrow12");
				pWVar22 = 0x0;
				if (bVar6) {
					bVar6 = System_String.op_Inequality(*ppSVar54,"Badger");
					pWVar22 = 0x0;
					if (bVar6) {
						if (((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) break;
						pWVar56 = this._net_5__2;
						pUVar21 = UnityEngine_Component.get_transform(pWVar32);
						if (pUVar21 == null) break;
						UVar81 = UnityEngine_Transform.get_position(pUVar21);
						if ((((*ppWVar49 == null) || (pWVar30 = (*ppWVar49).CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar32), pUVar21 == null)) break;
						UVar83 = UnityEngine_Transform.get_rotation(pUVar21);
						uStack_108._0_4_ = 0;
						uStack_108._4_4_ = 0;
						pWStack_110 = 0x0;
						pWStack_128 = 0x0;
						pSStack_130 = 0x0;
						uStack_118._0_4_ = 1.4013e-45;
						uStack_118._4_1_ = false;
						uStack_118._5_1_ = false;
						uStack_118._6_2_ = 0;
						UStack_120.x = 0.0;
						UStack_120.y = -NAN;
						pWStack_258 = 0x0;
						auStack_260 = (undefined1  [8])0x0;
						uStack_248._0_4_ = 1.4013e-45;
						uStack_248._4_1_ = false;
						uStack_248._5_1_ = false;
						uStack_248._6_2_ = 0;
						UStack_250.x = 0.0;
						UStack_250.y = -NAN;
						iStack_238 = 0;
						uStack_234 = 0;
						pWStack_240 = 0x0;
						if (pWVar56 == null) break;
						WStack_1f0.reserve = 0;
						WStack_1f0._44_4_ = 0;
						WStack_1f0.insertMag = 0x0;
						WStack_1f0.holdStill = false;
						WStack_1f0._1_3_ = 0;
						WStack_1f0.tag = 0;
						WStack_1f0.exactPose = true;
						WStack_1f0._25_7_ = 0;
						WStack_1f0.chambered = false;
						WStack_1f0._17_3_ = 0;
						WStack_1f0.rounds = -1;
						WStack_1f0.grabWith = 0x0;
						pWVar22 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar56,pSVar52,UVar81,UVar83,&WStack_1f0);
					}
				}
				ppWVar59 = &this._mag_5__10;
				*ppWVar59 = pWVar22;
				func_0x026009b8(ppWVar59);
				if (((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) break;
				pWVar56 = this._net_5__2;
				pSVar52 = this._key_5__9;
				pUVar21 = UnityEngine_Component.get_transform(pWVar32);
				if (pUVar21 == null) break;
				UVar81 = UnityEngine_Transform.get_position(pUVar21);
				if (((*ppWVar49 == null) || (pWVar30 = (*ppWVar49).CS___8__locals1, pWVar30 == null)) || ((pWVar32 = pWVar30.right, pWVar32 == 0x0 || (pUVar21 = UnityEngine_Component.get_transform(pWVar32), pUVar21 == null)))) break;
				UVar83 = UnityEngine_Transform.get_rotation(pUVar21);
				pSStack_130 = 0x0;
				UStack_120.x = 0.0;
				UStack_120.y = 0.0;
				uStack_108._0_4_ = 0;
				uStack_108._4_4_ = 0;
				pWStack_110 = 0x0;
				uStack_118._0_4_ = 1.4013e-45;
				uStack_118._4_1_ = false;
				uStack_118._5_1_ = false;
				uStack_118._6_2_ = 0;
				pWStack_128 = *ppWVar59;
				func_0x026009b8((ulong)&pSStack_130 | 8);
				UStack_120.x._0_1_ = 1;
				pWStack_258 = pWStack_128;
				auStack_260 = (undefined1  [8])pSStack_130;
				uStack_248._0_4_ = (float)uStack_118;
				uStack_248._4_1_ = uStack_118._4_1_;
				uStack_248._5_1_ = uStack_118._5_1_;
				uStack_248._6_2_ = uStack_118._6_2_;
				UStack_250 = UStack_120;
				iStack_238 = (int)uStack_108;
				uStack_234 = SUB84(uStack_108,4);
				pWStack_240 = pWStack_110;
				if (pWVar56 == null) break;
				uStack_1f8._0_4_ = (int)uStack_108;
				uStack_1f8._4_4_ = uStack_108._4_4_;
				pWStack_218 = pWStack_128;
				pSStack_220 = pSStack_130;
				fStack_208 = (float)uStack_118;
				bStack_204 = uStack_118._4_1_;
				bStack_203 = uStack_118._5_1_;
				uStack_202 = uStack_118._6_2_;
				UStack_210 = UStack_120;
				pWStack_200 = pWStack_110;
				pMVar24 = 0x0;
				pWVar22 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar56,pSVar52,UVar81,UVar83, &pSStack_220);
				ppWVar59 = &this._g_5__11;
				*ppWVar59 = pWVar22;
				func_0x026009b8(ppWVar59,pWVar22);
				pWVar20 = this.__8__2;
				pWVar22 = *ppWVar59;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar22,null);
				pWVar23 = 0x0;
				if (bVar6) {
					if ((*ppWVar59 == null) || (pWVar31 = (*ppWVar59)._Gun_k__BackingField, pWVar31 == null)) break;
					pWVar23 = pWVar31.gun;
				}
				if (pWVar20 == null) break;
				ppWVar57 = &pWVar20.gun;
				*ppWVar57 = pWVar23;
				func_0x026009b8(ppWVar57);
				if (*ppWVar49 == null) break;
				pWVar23 = (*ppWVar49).gun;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pWVar23,null);
				if (!bVar6) {
					if ((*ppWVar49 == null) || (pWVar23 = (*ppWVar49).gun, pWVar23 == null)) break;
					pWVar43 = pWVar23.revolver;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pWVar43,null);
					if (bVar6) {
						if (((*ppWVar49 == null) || (pWVar23 = (*ppWVar49).gun, pWVar23 == null)) || (pWVar43 = pWVar23.revolver, pWVar43 == null)) break;
						Wardraft_Weapons_Revolver.SetAll(pWVar43,1);
					}
					pUVar21 = this._head_5__6;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar21,null);
					if (bVar6) {
						if (this._head_5__6 == null) break;
						UVar81 = UnityEngine_Transform.get_forward(this._head_5__6);
						fVar75 = UVar81.z;
						fVar73 = UVar81.y;
						fVar71 = UVar81.x;
						pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar80 = (pUVar33.upVector).x;
						fVar78 = (pUVar33.upVector).y;
						fVar76 = (pUVar33.upVector).z;
						fVar63 = fVar76 * fVar76 + fVar80 * fVar80 + fVar78 * fVar78;
						if (UnityEngine_Mathf.Epsilon <= fVar63) {
							fVar66 = fVar75 * fVar76 + fVar71 * fVar80 + fVar73 * fVar78;
							fVar71 = fVar71 - (fVar80 * fVar66) / fVar63;
							fVar73 = fVar73 - (fVar78 * fVar66) / fVar63;
							fVar75 = fVar75 - (fVar76 * fVar66) / fVar63;
						}
						UStack_140.y = fVar73;
						UStack_140.x = fVar71;
						UStack_140.z = fVar75;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar76 = SQRT(fVar75 * fVar75 + fVar71 * fVar71 + fVar73 * fVar73);
						if (fVar76 <= 1e-05) {
							pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar71 = (pUVar33.zeroVector).x;
							fVar73 = (pUVar33.zeroVector).y;
							fVar75 = (pUVar33.zeroVector).z;
						}
						else {
							fVar71 = fVar71 / fVar76;
							fVar73 = fVar73 / fVar76;
							fVar75 = fVar75 / fVar76;
						}
					}
					else {
						pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar71 = (pUVar33.forwardVector).x;
						fVar73 = (pUVar33.forwardVector).y;
						fVar75 = (pUVar33.forwardVector).z;
					}
					(this._fwd_5__12).x = fVar71;
					(this._fwd_5__12).y = fVar73;
					(this._fwd_5__12).z = fVar75;
					if (fVar71 * fVar71 + fVar73 * fVar73 + fVar75 * fVar75 < 0.5) {
						pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar71 = (pUVar33.forwardVector).y;
						fVar75 = (pUVar33.forwardVector).z;
						(this._fwd_5__12).x = (pUVar33.forwardVector).x;
						(this._fwd_5__12).y = fVar71;
						(this._fwd_5__12).z = fVar75;
					}
					pUVar21 = this._head_5__6;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar21,null);
					if (bVar6) {
						pUVar21 = this._head_5__6;
					}
					else {
						if (((*ppWVar49 == null) || (pWVar30 = (*ppWVar49).CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) break;
						pUVar21 = UnityEngine_Component.get_transform(pWVar32);
					}
					if (pUVar21 != null) {
						UVar82 = UnityEngine_Transform.get_position(pUVar21);
						UVar81 = this._fwd_5__12;
						method_00 = Wardraft_Dev_AimAccuracySelfTest_TypeInfo;
						if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						UVar81 = Wardraft_Dev_AimAccuracySelfTest.ClearDirection(UVar82,UVar81,method_00);
						pWVar20 = this.__8__2;
						(this._fwd_5__12).x = UVar81.x;
						(this._fwd_5__12).y = UVar81.y;
						(this._fwd_5__12).z = UVar81.z;
						if (((pWVar20 != null) && (pWVar30 = pWVar20.CS___8__locals1, pWVar30 != null)) && ((*ppWVar59 != 0x0 && (pWVar32 = pWVar30.right, pWVar32 != null)))) {
							Wardraft_Interaction_HandGrabber.ForceGrab(pWVar32, (*ppWVar59)._Grabbable_k__BackingField);
							if ((*ppWVar49 != null) && (pWVar30 = (*ppWVar49).CS___8__locals1, pWVar30 != null)) {
								pWVar32 = pWVar30.right;
								auStack_260 = (undefined1  [8])0x0;
								pWStack_258 = 0x0;
								UStack_250.x = 0.0;
								UStack_250.y = 0.0;
								WStack_c0.grip = 1.0;
								WStack_c0.stick.x = 0.0;
								WStack_c0.stick.y = 0.0;
								WStack_c0.trigger = 0.0;
								WStack_c0.primary = false;
								WStack_c0.secondary = false;
								WStack_c0._10_2_ = 0;
								System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_260,&WStack_c0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
								if (pWVar32 != null) {
									iVar7 = 3;
									(pWVar32._Simulated_k__BackingField).value.stick = UStack_250;
									*(Wardraft_Network_Items_NetworkedGrabbable_o **) &(pWVar32._Simulated_k__BackingField).value.trigger = pWStack_258;
									(pWVar32._Simulated_k__BackingField).hasValue = (bool)auStack_260[0];
									*(undefined3 *)&(pWVar32._Simulated_k__BackingField).field_0x1 = auStack_260._1_3_;
									(pWVar32._Simulated_k__BackingField).value.grip = (float)auStack_260._4_4_;
									iVar55 = 3;
									pMVar24 = extraout_x1_09;
									goto code_r0x02899e94;
								}
							}
						}
					}
					break;
				}
				pSVar52 = System_String.Concat(*ppSVar54,": spawn failed");
				if (__this_03 == null) break;
				Wardraft_Dev_AimAccuracySelfTest.Check(__this_03,false,pSVar52,pMVar24);
		code_r0x0289a278:
				uVar50 = this.__7__wrap7 + 1;
				this.__7__wrap7 = uVar50;
			}
			goto code_r0x0289a730;
		case 3:
			this.__1__state = -1;
			pUVar21 = this._head_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar21,null);
			if (bVar6) {
				pUVar21 = this._head_5__6;
			}
			else {
				if (((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) goto code_r0x0289a730;
				pUVar21 = UnityEngine_Component.get_transform(pWVar32);
			}
			if (pUVar21 != null) {
				UVar81 = UnityEngine_Transform.get_position(pUVar21);
				fVar71 = (this._fwd_5__12).x;
				fVar75 = (this._fwd_5__12).y;
				fVar73 = (this._fwd_5__12).z;
				fVar78 = fVar71 * 0.45;
				fVar80 = fVar75 * 0.45;
				fVar76 = fVar73 * 0.45;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					fVar71 = (this._fwd_5__12).x;
					fVar75 = (this._fwd_5__12).y;
					fVar73 = (this._fwd_5__12).z;
				}
				pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar63 = (pUVar33.upVector).x;
				fVar66 = (pUVar33.upVector).y;
				fVar72 = (pUVar33.upVector).z;
				pWVar20 = this.__8__2;
				(this._basePos_5__13).x = (UVar81.x + fVar78 + (fVar66 * fVar73 - fVar72 * fVar75) * 0.18) - fVar63 * 0.1;
				(this._basePos_5__13).y = (UVar81.y + fVar80 + (fVar72 * fVar71 - fVar63 * fVar73) * 0.18) - fVar66 * 0.1;
				(this._basePos_5__13).z = (UVar81.z + fVar76 + (fVar63 * fVar75 - fVar66 * fVar71) * 0.18) - fVar72 * 0.1;
				if ((pWVar20 != null) && (pWVar23 = pWVar20.gun, pWVar23 != null)) {
					Wardraft_Weapons_Gun.GetAimRay(pWVar23,&UStack_140,&UStack_d0);
					if ((this.__8__2 != null) && ((pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != 0x0 && (pWVar32 = pWVar30.right, pWVar32 != null)))) {
						pUVar21 = UnityEngine_Component.get_transform(pWVar32);
						fromDirection.z = UStack_d0.z;
						fromDirection.x = UStack_d0.x;
						fromDirection.y = UStack_d0.y;
						UVar83 = UnityEngine_Quaternion.FromToRotation(fromDirection,this._fwd_5__12);
						fVar76 = UVar83.w;
						fVar73 = UVar83.z;
						fVar75 = UVar83.y;
						fVar71 = UVar83.x;
						if ((this.__8__2 != null) && (((pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != 0x0 && (pWVar32 = pWVar30.right, pWVar32 != null)) && (pUVar14 = UnityEngine_Component.get_transform(pWVar32), pUVar14 != null)))) {
							UVar83 = UnityEngine_Transform.get_rotation(pUVar14);
							fVar66 = UVar83.w;
							fVar63 = UVar83.z;
							fVar80 = UVar83.y;
							fVar78 = UVar83.x;
							if (pUVar21 != null) {
								value_03.w = ((fVar76 * fVar66 - fVar71 * fVar78) - fVar75 * fVar80) - fVar73 * fVar63;
								value_03.z = (fVar71 * fVar80 + fVar76 * fVar63 + fVar73 * fVar66) - fVar75 * fVar78;
								value_03.y = (fVar73 * fVar78 + fVar76 * fVar80 + fVar75 * fVar66) - fVar71 * fVar63;
								value_03.x = (fVar75 * fVar63 + fVar76 * fVar78 + fVar71 * fVar66) - fVar73 * fVar80;
								UnityEngine_Transform.set_rotation(pUVar21,value_03);
								if (((this.__8__2 != null) && (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != null)) && ((pWVar32 = pWVar30.right, pWVar32 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar32), pUVar21 != null)))) {
									UnityEngine_Transform.set_position(pUVar21,this._basePos_5__13);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar7 = 4;
									goto code_r0x02899dec;
								}
							}
						}
					}
				}
			}
			goto code_r0x0289a730;
		case 4:
			this.__1__state = -1;
			if ((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) goto code_r0x0289a730;
			pUVar58 =  UnityEngine_Component.GetComponent<object>(pWVar23,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			ppUVar40 = &this._body_5__14;
			*ppUVar40 = pUVar58;
			func_0x026009b8(ppUVar40,pUVar58);
			if ((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) goto code_r0x0289a730;
			pUVar21 = UnityEngine_Component.get_transform(pWVar23);
			if ((((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) || (pUVar14 = UnityEngine_Component.get_transform(pWVar32), pUVar21 == null)) goto code_r0x0289a730;
			bVar6 = UnityEngine_Transform.IsChildOf(pUVar21,pUVar14);
			if (bVar6) {
				pUVar41 = *ppUVar40;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pUVar41,null);
				if (bVar6) {
					bVar6 = true;
				}
				else {
					if (*ppUVar40 == null) goto code_r0x0289a730;
					bVar6 = UnityEngine_Rigidbody.get_isKinematic(*ppUVar40);
					if (bVar6) {
						if (*ppUVar40 == null) goto code_r0x0289a730;
						iVar7 = UnityEngine_Rigidbody.get_interpolation(*ppUVar40);
						bVar6 = iVar7 == 0;
					}
					else {
						bVar6 = false;
					}
				}
				if (this == null) goto code_r0x0289a730;
			}
			else {
				bVar6 = false;
			}
			this._rigid_5__15 = bVar6;
			if (((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) goto code_r0x0289a730;
			pUVar21 = UnityEngine_Component.get_transform(pWVar32);
			if (((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || ((pUVar14 = UnityEngine_Component.get_transform(pWVar23), pUVar14 == 0x0 || (UVar81 = UnityEngine_Transform.get_position(pUVar14), pUVar21 == null)))) goto code_r0x0289a730;
			UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar21,UVar81);
			pWVar20 = this.__8__2;
			(this._lp_5__16).x = UVar81.x;
			(this._lp_5__16).y = UVar81.y;
			(this._lp_5__16).z = UVar81.z;
			if ((((pWVar20 == null) || (pWVar20.CS___8__locals1 == null)) || (pWVar32 = pWVar20.CS___8__locals1.right, pWVar32 == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar32), pUVar21 == null)) goto code_r0x0289a730;
			UVar83 = UnityEngine_Transform.get_rotation(pUVar21);
			UVar83 = UnityEngine_Quaternion.Inverse(UVar83);
			fVar76 = UVar83.w;
			fVar73 = UVar83.z;
			fVar75 = UVar83.y;
			fVar71 = UVar83.x;
			if (((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar23), pUVar21 == null)) goto code_r0x0289a730;
			UVar83 = UnityEngine_Transform.get_rotation(pUVar21);
			fVar66 = UVar83.w;
			fVar63 = UVar83.z;
			fVar80 = UVar83.y;
			fVar78 = UVar83.x;
			(pWVar20.lr).x = (fVar75 * fVar63 + fVar76 * fVar78 + fVar71 * fVar66) - fVar73 * fVar80;
			(pWVar20.lr).y = (fVar73 * fVar78 + fVar76 * fVar80 + fVar75 * fVar66) - fVar71 * fVar63;
			(pWVar20.lr).z = (fVar71 * fVar80 + fVar76 * fVar63 + fVar73 * fVar66) - fVar75 * fVar78;
			(pWVar20.lr).w = ((fVar76 * fVar66 - fVar71 * fVar78) - fVar75 * fVar80) - fVar73 * fVar63;
			this._maxDp_5__17 = 0.0;
			this._maxDa_5__18 = 0.0;
			this._i_5__29 = 0;
			goto code_r0x028997b8;
		case 5:
			this.__1__state = -1;
			if (((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) goto code_r0x0289a730;
			fVar71 = this._maxDp_5__17;
			pUVar21 = UnityEngine_Component.get_transform(pWVar32);
			if ((((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || (pUVar14 = UnityEngine_Component.get_transform(pWVar23), pUVar14 == null)) || (UVar81 = UnityEngine_Transform.get_position(pUVar14), pUVar21 == null)) goto code_r0x0289a730;
			UVar81 = UnityEngine_Transform.InverseTransformPoint(pUVar21,UVar81);
			fVar76 = (this._lp_5__16).x;
			fVar73 = (this._lp_5__16).y;
			fVar75 = (this._lp_5__16).z;
			fVar76 = UVar81.x - fVar76;
			fVar73 = UVar81.y - fVar73;
			fVar75 = UVar81.z - fVar75;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar75 = SQRT(fVar75 * fVar75 + fVar76 * fVar76 + fVar73 * fVar73);
			if (fVar71 <= fVar75) {
				fVar71 = fVar75;
			}
			this._maxDp_5__17 = fVar71;
			if (((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) goto code_r0x0289a730;
			fVar71 = this._maxDa_5__18;
			pUVar21 = UnityEngine_Component.get_transform(pWVar32);
			if (pUVar21 == null) goto code_r0x0289a730;
			UVar83 = UnityEngine_Transform.get_rotation(pUVar21);
			UVar83 = UnityEngine_Quaternion.Inverse(UVar83);
			fVar78 = UVar83.w;
			fVar76 = UVar83.z;
			fVar73 = UVar83.y;
			fVar75 = UVar83.x;
			if (((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar23), pUVar21 == null)) goto code_r0x0289a730;
			UVar83 = UnityEngine_Transform.get_rotation(pUVar21);
			fVar72 = UVar83.w;
			fVar66 = UVar83.z;
			fVar63 = UVar83.y;
			fVar80 = UVar83.x;
			pWVar20 = this.__8__2;
			if (pWVar20 == null) goto code_r0x0289a730;
			fVar75 = (float)NEON_fminnm(ABS((((fVar78 * fVar72 - fVar75 * fVar80) - fVar73 * fVar63) - fVar76 * fVar66) * (pWVar20.lr).w + ((fVar75 * fVar63 + fVar78 * fVar66 + fVar76 * fVar72) - fVar73 * fVar80) * (pWVar20.lr).z + ((fVar73 * fVar66 + fVar78 * fVar80 + fVar75 * fVar72) - fVar76 * fVar63) * (pWVar20.lr).x + ((fVar76 * fVar80 + fVar78 * fVar63 + fVar73 * fVar72) - fVar75 * fVar66) * (pWVar20.lr).y),0x3f800000);
			fVar73 = 0.0;
			if (fVar75 <= 0.999999) {
				fVar75 = (float)func_0x05699b20();
				fVar73 = (fVar75 + fVar75) * 57.29578;
			}
			if (fVar71 <= fVar73) {
				fVar71 = fVar73;
			}
			this._maxDa_5__18 = fVar71;
			iVar7 = this._i_5__29 + 1;
			this._i_5__29 = iVar7;
			if (9 < iVar7) {
				if ((this._rigid_5__15 == false) || (0.0005 <= this._maxDp_5__17)) {
					bVar6 = false;
				}
				else {
					bVar6 = fVar71 < 0.05;
				}
				pSVar15 = func_0x02600adc(object___TypeInfo,5);
				if (pSVar15 == null) goto code_r0x0289a730;
				pSVar52 = this._key_5__9;
				if ((pSVar52 != null) && (lVar16 = func_0x02600b70(pSVar52,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
				if ((int)pSVar15.Length == 0) goto code_r0x0289a734;
				pSVar15[0] = pSVar52;
				func_0x026009b8(pSVar15.m_Items,pSVar52);
				if ((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) goto code_r0x0289a730;
				pUVar21 = UnityEngine_Component.get_transform(pWVar23);
				if ((this.__8__2 == null) || (((pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == 0x0 || (pWVar32 = pWVar30.right, pWVar32 == null)) || (pUVar14 = UnityEngine_Component.get_transform(pWVar32), pUVar21 == null)))) goto code_r0x0289a730;
				bVar5 = UnityEngine_Transform.IsChildOf(pUVar21,pUVar14);
				auStack_260[0] = bVar5;
				pIVar13 = func_0x02600b74(bool_TypeInfo,auStack_260);
				if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
				if ((uint)pSVar15.Length < 2) goto code_r0x0289a734;
				pSVar15[1] = pIVar13;
				func_0x026009b8(pSVar15.m_Items + 1,pIVar13);
				pUVar41 = this._body_5__14;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(pUVar41,null);
				pSVar52 = "{0}: held gun follows the controller rigidly (child of the hand {1}, kinematic / no interpolation {2}, pose drift while moving {3:F2} mm / {4:F3} deg)";
				if (bVar5) {
					bVar5 = true;
				}
				else {
					if (this._body_5__14 == null) goto code_r0x0289a730;
					bVar5 = UnityEngine_Rigidbody.get_isKinematic(this._body_5__14);
					if (bVar5) {
						if (this._body_5__14 == null) goto code_r0x0289a730;
						iVar7 = UnityEngine_Rigidbody.get_interpolation(this._body_5__14);
						bVar5 = iVar7 == 0;
					}
					else {
						bVar5 = false;
					}
				}
				fStack_2a4 = (float)CONCAT31(fStack_2a4._1_3_,bVar5);
				pIVar13 = func_0x02600b74(bool_TypeInfo,&fStack_2a4);
				if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
				if (2 < (uint)pSVar15.Length) {
					pSVar15[2] = pIVar13;
					func_0x026009b8(pSVar15.m_Items + 2,pIVar13);
					auStack_260._0_4_ = this._maxDp_5__17 * 1000.0;
					pIVar13 = func_0x02600b74(float_TypeInfo,auStack_260);
					if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if (3 < (uint)pSVar15.Length) {
						pSVar15[3] = pIVar13;
						func_0x026009b8(pSVar15.m_Items + 3,pIVar13);
						WStack_c0.grip = this._maxDa_5__18;
						pIVar13 = func_0x02600b74(float_TypeInfo,&WStack_c0);
						if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
						if (4 < (uint)pSVar15.Length) {
							pSVar15[4] = pIVar13;
							func_0x026009b8(pSVar15.m_Items + 4,pIVar13);
							pSVar52 = System_String.Format(pSVar52,pSVar15);
							if (__this_03 != null) {
								Wardraft_Dev_AimAccuracySelfTest.Check(__this_03,bVar6,pSVar52,in_x3);
								if ((this.__8__2 != null) && (pWVar23 = this.__8__2.gun, pWVar23 != null)) {
									Wardraft_Weapons_Gun.GetAimRay(pWVar23,&UStack_140,&UStack_d0);
									if ((this.__8__2 != null) && ((pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != 0x0 && (pWVar32 = pWVar30.right, pWVar32 != null)))) {
										pUVar21 = UnityEngine_Component.get_transform(pWVar32);
										fromDirection_00.z = UStack_d0.z;
										fromDirection_00.x = UStack_d0.x;
										fromDirection_00.y = UStack_d0.y;
										UVar83 = UnityEngine_Quaternion.FromToRotation(fromDirection_00,this._fwd_5__12);
										fVar76 = UVar83.w;
										fVar73 = UVar83.z;
										fVar75 = UVar83.y;
										fVar71 = UVar83.x;
										if ((this.__8__2 != null) && (((pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != 0x0 && (pWVar32 = pWVar30.right, pWVar32 != null)) && (pUVar14 = UnityEngine_Component.get_transform(pWVar32), pUVar14 != null)))) {
											UVar83 = UnityEngine_Transform.get_rotation(pUVar14);
											fVar66 = UVar83.w;
											fVar63 = UVar83.z;
											fVar80 = UVar83.y;
											fVar78 = UVar83.x;
											if (pUVar21 != null) {
												value_05.w = ((fVar76 * fVar66 - fVar71 * fVar78) - fVar75 * fVar80) - fVar73 * fVar63;
												value_05.z = (fVar71 * fVar80 + fVar76 * fVar63 + fVar73 * fVar66) - fVar75 * fVar78;
												value_05.y = (fVar73 * fVar78 + fVar76 * fVar80 + fVar75 * fVar66) - fVar71 * fVar63;
												value_05.x = (fVar75 * fVar63 + fVar76 * fVar78 + fVar71 * fVar66) - fVar73 * fVar80;
												UnityEngine_Transform.set_rotation(pUVar21,value_05);
												if (((this.__8__2 != null) && (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != null)) && ((pWVar32 = pWVar30.right, pWVar32 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar32), pUVar21 != null)))) {
													UnityEngine_Transform.set_position(pUVar21,this._basePos_5__13);
													this.__2__current = 0x0;
													func_0x026009b8(&this.__2__current,0);
													iVar7 = 6;
													goto code_r0x02899dec;
												}
											}
										}
									}
								}
							}
							goto code_r0x0289a730;
						}
					}
				}
				goto code_r0x0289a734;
			}
		code_r0x028997b8:
			if (((this.__8__2 != null) && (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != null)) && ((pWVar32 = pWVar30.right, pWVar32 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar32), pUVar21 != null)))) {
				iVar7 = this._i_5__29;
				fVar76 = (this._basePos_5__13).y;
				fVar73 = (this._basePos_5__13).z;
				fVar71 = (float)func_0x05699b00((float)iVar7 * 1.3);
				fVar78 = (this._basePos_5__13).x;
				fVar75 = (float)func_0x05699af0((float)iVar7);
				value_02.x = fVar75 * 0.05 + fVar78;
				value_02.y = fVar71 * 0.05 + fVar76;
				value_02.z = fVar73 + 0.0;
				UnityEngine_Transform.set_position(pUVar21,value_02);
				if (((this.__8__2 != null) && (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != null)) && (pWVar32 = pWVar30.right, pWVar32 != null)) {
					pUVar21 = UnityEngine_Component.get_transform(pWVar32);
					fVar71 = (float)func_0x05699af0((float)this._i_5__29 * 0.7);
					UVar83 = UnityEngine_Quaternion.AngleAxis(fVar71 * 4.0,UnityEngine_Vector3.upVector);
					fVar76 = UVar83.w;
					fVar73 = UVar83.z;
					fVar75 = UVar83.y;
					fVar71 = UVar83.x;
					if (((this.__8__2 != null) && (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != null)) && ((pWVar32 = pWVar30.right, pWVar32 != 0x0 && (pUVar14 = UnityEngine_Component.get_transform(pWVar32), pUVar14 != null)))) {
						UVar83 = UnityEngine_Transform.get_rotation(pUVar14);
						fVar66 = UVar83.w;
						fVar63 = UVar83.z;
						fVar80 = UVar83.y;
						fVar78 = UVar83.x;
						if (pUVar21 != null) {
							value_04.w = ((fVar76 * fVar66 - fVar71 * fVar78) - fVar75 * fVar80) - fVar73 * fVar63;
							value_04.z = (fVar71 * fVar80 + fVar76 * fVar63 + fVar73 * fVar66) - fVar75 * fVar78;
							value_04.y = (fVar73 * fVar78 + fVar76 * fVar80 + fVar75 * fVar66) - fVar71 * fVar63;
							value_04.x = (fVar75 * fVar63 + fVar76 * fVar78 + fVar71 * fVar66) - fVar73 * fVar80;
							UnityEngine_Transform.set_rotation(pUVar21,value_04);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar7 = 5;
		code_r0x02899dec:
							this.__1__state = iVar7;
							return true;
						}
					}
				}
			}
			goto code_r0x0289a730;
		case 6:
			pWVar20 = this.__8__2;
			this.__1__state = -1;
			if (((pWVar20 == null) || (pWVar20.gun == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar20.gun), pUVar21 == null)) goto code_r0x0289a730;
			pUVar21 = UnityEngine_Transform.Find(pUVar21,"SightRear");
			pWVar20.rearT = pUVar21;
			func_0x026009b8(&pWVar20.rearT,pUVar21);
			pWVar20 = this.__8__2;
			if (((pWVar20 == null) || (pWVar20.gun == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar20.gun), pUVar21 == null)) goto code_r0x0289a730;
			pUVar21 = UnityEngine_Transform.Find(pUVar21,"SightFront");
			pWVar20.frontT = pUVar21;
			func_0x026009b8(&pWVar20.frontT,pUVar21);
			if ((this.__8__2 == null) || (pUVar21 = this.__8__2.rearT, pUVar21 == null)) goto code_r0x0289a730;
			UVar81 = UnityEngine_Transform.get_position(pUVar21);
			fVar73 = UVar81.z;
			fVar75 = UVar81.y;
			fVar71 = UVar81.x;
			if ((this.__8__2 == null) || (pUVar21 = this.__8__2.frontT, pUVar21 == null)) goto code_r0x0289a730;
			UVar81 = UnityEngine_Transform.get_position(pUVar21);
			fVar76 = UVar81.x - fVar71;
			fVar78 = UVar81.y - fVar75;
			fVar80 = UVar81.z - fVar73;
			UStack_140.y = fVar78;
			UStack_140.x = fVar76;
			UStack_140.z = fVar80;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar63 = SQRT(fVar80 * fVar80 + fVar76 * fVar76 + fVar78 * fVar78);
			if (fVar63 <= 1e-05) {
				pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar76 = (pUVar33.zeroVector).x;
				fVar78 = (pUVar33.zeroVector).y;
				fVar80 = (pUVar33.zeroVector).z;
			}
			else {
				fVar76 = fVar76 / fVar63;
				fVar78 = fVar78 / fVar63;
				fVar80 = fVar80 / fVar63;
			}
			this._wallAt_5__19 = 15.0;
			if ((this.__8__2 == null) || (pUVar21 = this.__8__2.frontT, pUVar21 == null)) goto code_r0x0289a730;
			UVar81 = UnityEngine_Transform.get_position(pUVar21);
			if ((this.__8__2 == null) || ((pWVar23 = this.__8__2.gun, pWVar23 == 0x0 || (pWVar28 = pWVar23.data, pWVar28 == null)))) goto code_r0x0289a730;
			iVar7 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar28.bulletHitMask).m_Mask);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			origin.y = fVar78 * 0.05 + UVar81.y;
			origin.x = fVar76 * 0.05 + UVar81.x;
			origin.z = fVar80 * 0.05 + UVar81.z;
			direction.y = fVar78;
			direction.x = fVar76;
			direction.z = fVar80;
			bVar6 = UnityEngine_Physics.Raycast(origin,direction,&UStack_100,15.5,iVar7,1);
			if (bVar6) {
				fVar63 = UnityEngine_RaycastHit.get_distance(&UStack_100);
				if ((this.__8__2 == null) || (pUVar21 = this.__8__2.frontT, pUVar21 == null)) goto code_r0x0289a730;
				UVar81 = UnityEngine_Transform.get_position(pUVar21);
				if ((this.__8__2 == null) || ((pWVar23 = this.__8__2.gun, pWVar23 == 0x0 || (pUVar21 = UnityEngine_Component.get_transform(pWVar23), pUVar21 == null)))) goto code_r0x0289a730;
				UVar82 = UnityEngine_Transform.get_position(pUVar21);
				fVar66 = fVar63 + -0.4 + fVar80 * (UVar81.z - UVar82.z) + fVar76 * (UVar81.x - UVar82.x) + fVar78 * (UVar81.y - UVar82.y);
				fVar63 = fVar66;
				if (15.0 < fVar66) {
					fVar63 = 15.0;
				}
				if (fVar66 < 2.0) {
					fVar63 = 2.0;
				}
				this._wallAt_5__19 = fVar63;
			}
			else {
				fVar63 = this._wallAt_5__19;
			}
			if (((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar23), pUVar21 == null)) goto code_r0x0289a730;
			UVar81 = UnityEngine_Transform.get_position(pUVar21);
			fVar63 = fVar63 + fVar80 * (UVar81.z - fVar73) + fVar76 * (UVar81.x - fVar71) + fVar78 * (UVar81.y - fVar75);
			(this._target_5__20).x = fVar71 + fVar76 * fVar63;
			(this._target_5__20).y = fVar75 + fVar78 * fVar63;
			(this._target_5__20).z = fVar73 + fVar80 * fVar63;
			pUVar10 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar46 = &this._wall_5__21;
			*ppUVar46 = pUVar10;
			func_0x026009b8(ppUVar46,pUVar10);
			if (*ppUVar46 == null) goto code_r0x0289a730;
			UnityEngine_Object.set_name(*ppUVar46,"__AimWallB");
			if (*ppUVar46 == null) goto code_r0x0289a730;
			pUVar21 = UnityEngine_GameObject.get_transform(*ppUVar46);
			forward.y = fVar78;
			forward.x = fVar76;
			forward.z = fVar80;
			UVar83 = UnityEngine_Quaternion.LookRotation(forward);
			if (pUVar21 == null) goto code_r0x0289a730;
			UnityEngine_Transform.set_rotation(pUVar21,UVar83);
			if ((*ppUVar46 == null) || (pUVar21 = UnityEngine_GameObject.get_transform(*ppUVar46), pUVar21 == null)) goto code_r0x0289a730;
			value.z = 0.2;
			value.x = 8.0;
			value.y = 8.0;
			UnityEngine_Transform.set_localScale(pUVar21,value);
			if ((*ppUVar46 == null) || (pUVar21 = UnityEngine_GameObject.get_transform(*ppUVar46), pUVar21 == null)) goto code_r0x0289a730;
			value_00.z = fVar80 * 0.1 + (this._target_5__20).z;
			value_00.y = fVar78 * 0.1 + (this._target_5__20).y;
			value_00.x = fVar76 * 0.1 + (this._target_5__20).x;
			UnityEngine_Transform.set_position(pUVar21,value_00);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pWVar20 = this.__8__2;
			pSVar27 =  func_0x02600c80(System_Collections_Generic_List<ShotInfo>_TypeInfo);
			FUN_03690f48(pSVar27,Method_System_Collections_Generic_List<ShotInfo>__ctor__);
			if (pWVar20 == null) goto code_r0x0289a730;
			ppSVar47 = &pWVar20.shots;
			*ppSVar47 = pSVar27;
			func_0x026009b8(ppSVar47,pSVar27);
			pWVar20 = this.__8__2;
			if (pWVar20 == null) goto code_r0x0289a730;
			uVar18 = NEON_fmov(0xbf800000,4);
			*(undefined8 *)&(pWVar20.gunPoseAtShot).position.z = 0;
			(pWVar20.gunPoseAtShot).rotation.y = 0.0;
			(pWVar20.gunPoseAtShot).rotation.z = 0.0;
			(pWVar20.gunPoseAtShot).position.x = 0.0;
			(pWVar20.gunPoseAtShot).position.y = 0.0;
			pWVar20.angErr = (float)(int)uVar18;
			pWVar20.lineErr = (float)(int)((ulong)uVar18 >> 0x20);
			pWVar20.preRecoil = true;
			(pWVar20.gunPoseAtShot).rotation.w = 0.0;
			pWVar20 = this.__8__2;
			if (pWVar20 == null) goto code_r0x0289a730;
			(pWVar20.handPoseAtShot).position.x = 0.0;
			(pWVar20.handPoseAtShot).position.y = 0.0;
			*(undefined8 *)&(pWVar20.handPoseAtShot).position.z = 0;
			(pWVar20.handPoseAtShot).rotation.w = 0.0;
			(pWVar20.handPoseAtShot).rotation.y = 0.0;
			(pWVar20.handPoseAtShot).rotation.z = 0.0;
			pWVar20 = this.__8__2;
			__this_00 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
			System_Action<ShotInfo>.ctor(__this_00,pWVar20, (longlong) Method_Wardraft_Dev_AimAccuracySelfTest_<>c__DisplayClass27_1_<RealTrigger>b__0__, 0x0);
			this._onFired_5__22 = __this_00;
			func_0x026009b8(&this._onFired_5__22,__this_00);
			if ((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) goto code_r0x0289a730;
			Wardraft_Weapons_Gun.add_Fired(pWVar23,this._onFired_5__22);
			value_01.x = fVar71 - fVar76 * 0.3;
			value_01.y = fVar75 - fVar78 * 0.3;
			value_01.z = fVar73 - fVar80 * 0.3;
			auStack_260 = (undefined1  [8])0x0;
			pWStack_258 = 0x0;
			System_Nullable<Vector3>.ctor(auStack_260,value_01, Method_System_Nullable<Vector3>__ctor__);
			pWVar3 = Wardraft_Weapons_SightEye_TypeInfo;
			WStack_c0._8_4_ = SUB84(pWStack_258,0);
			WStack_c0.stick.x = (float)((ulong)pWStack_258 >> 0x20);
			WStack_c0.grip = auStack_260._0_4_;
			WStack_c0.trigger = auStack_260._4_4_;
			pWVar35 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			*(Wardraft_Network_Items_NetworkedGrabbable_o **)&(pWVar35.TestRight).value.y = pWStack_258;
			(pWVar35.TestRight).hasValue = (bool)auStack_260[0];
			*(undefined3 *)&(pWVar35.TestRight).field_0x1 = auStack_260._1_3_;
			(pWVar35.TestRight).value.x = (float)auStack_260._4_4_;
			pWVar35 = pWVar3.static_fields;
			*(Wardraft_Network_Items_NetworkedGrabbable_o **)&(pWVar35.TestLeft).value.y = pWStack_258;
			(pWVar35.TestLeft).hasValue = (bool)auStack_260[0];
			*(undefined3 *)&(pWVar35.TestLeft).field_0x1 = auStack_260._1_3_;
			(pWVar35.TestLeft).value.x = (float)auStack_260._4_4_;
			ppUVar9 = &this._bEye_5__23;
			*ppUVar9 = 0x0;
			func_0x026009b8(ppUVar9,0);
			if ((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) goto code_r0x0289a730;
			pUVar41 =  UnityEngine_Component.GetComponentInChildren<object>(pWVar23,true,  Method_UnityEngine_Component_GetComponentInChildren<ScopeView>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar41,null);
			if (bVar6) {
				if (((this.__8__2 != null) && (pWVar23 = this.__8__2.gun, pWVar23 != null)) && (pUVar21 = UnityEngine_Component.get_transform(pWVar23), pUVar21 != null)) {
					pUVar21 = UnityEngine_Transform.Find(pUVar21,"ScopeLens");
					pUVar10 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar10,"__AimScopeEyeB");
					if (pUVar10 != null) {
						pUVar14 = UnityEngine_GameObject.get_transform(pUVar10);
						*ppUVar9 = pUVar14;
						func_0x026009b8(ppUVar9,pUVar14);
						pUVar14 = *ppUVar9;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Inequality(pUVar21,null);
						if (bVar6) {
							if (pUVar21 == null) goto code_r0x0289a730;
							UVar81 = UnityEngine_Transform.get_position(pUVar21);
							fVar73 = UVar81.z;
							fVar75 = UVar81.y;
							fVar71 = UVar81.x;
						}
						if (((this.__8__2 != null) && (pWVar23 = this.__8__2.gun, pWVar23 != null)) && (pUVar21 = UnityEngine_Component.get_transform(pWVar23), pUVar21 != null)) {
							UVar81 = UnityEngine_Transform.get_up(pUVar21);
							forward_00.y = fVar78;
							forward_00.x = fVar76;
							forward_00.z = fVar80;
							UVar83 = UnityEngine_Quaternion.LookRotation(forward_00,UVar81);
							if (pUVar14 != null) {
								position.x = fVar71 - fVar76 * 0.07;
								position.y = fVar75 - fVar78 * 0.07;
								position.z = fVar73 - fVar80 * 0.07;
								UnityEngine_Transform.SetPositionAndRotation(pUVar14,position,UVar83);
								pUVar21 = *ppUVar9;
								if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppUVar9 = &Wardraft_Weapons_ScopeView.TestEye;
								*ppUVar9 = pUVar21;
								func_0x026009b8(ppUVar9,pUVar21);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar7 = 7;
								goto code_r0x02899dec;
							}
						}
					}
				}
				goto code_r0x0289a730;
			}
			goto code_r0x02898874;
		case 7:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 8;
			goto code_r0x02899dec;
		case 8:
			this.__1__state = -1;
		code_r0x02898874:
			if ((__this_03 != null) && (__this_03.hits != null)) {
				FUN_0434ca28(__this_03.hits, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_Clear__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar15 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				pSVar12 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(pSVar12,pSVar15, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
				this._before_5__24 = pSVar12;
				func_0x026009b8(&this._before_5__24,pSVar12);
				if ((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) goto code_r0x0289a730;
				pWVar32 = pWVar30.right;
				auStack_260 = (undefined1  [8])0x0;
				pWStack_258 = 0x0;
				UStack_250.x = 0.0;
				UStack_250.y = 0.0;
				uVar18 = NEON_fmov(0x3f800000,4);
				WStack_c0.grip = (float)uVar18;
				WStack_c0.trigger = (float)((ulong)uVar18 >> 0x20);
				WStack_c0.primary = false;
				WStack_c0.secondary = false;
				WStack_c0._10_2_ = 0;
				WStack_c0.stick.x = 0.0;
				WStack_c0.stick.y = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_260,&WStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar32 == null) goto code_r0x0289a730;
				(pWVar32._Simulated_k__BackingField).value.stick = UStack_250;
				*(Wardraft_Network_Items_NetworkedGrabbable_o **) &(pWVar32._Simulated_k__BackingField).value.trigger = pWStack_258;
				(pWVar32._Simulated_k__BackingField).hasValue = (bool)auStack_260[0];
				*(undefined3 *)&(pWVar32._Simulated_k__BackingField).field_0x1 = auStack_260._1_3_;
				(pWVar32._Simulated_k__BackingField).value.grip = (float)auStack_260._4_4_;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 9;
				goto code_r0x02899dec;
			}
			goto code_r0x0289a730;
		case 9:
			this.__1__state = -1;
			if ((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) goto code_r0x0289a730;
			pWVar32 = pWVar30.right;
			auStack_260 = (undefined1  [8])0x0;
			pWStack_258 = 0x0;
			UStack_250.x = 0.0;
			UStack_250.y = 0.0;
			WStack_c0.grip = 1.0;
			WStack_c0.stick.x = 0.0;
			WStack_c0.stick.y = 0.0;
			WStack_c0.trigger = 0.0;
			WStack_c0.primary = false;
			WStack_c0.secondary = false;
			WStack_c0._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_260,&WStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar32 == null) goto code_r0x0289a730;
			(pWVar32._Simulated_k__BackingField).value.stick = UStack_250;
			*(Wardraft_Network_Items_NetworkedGrabbable_o **) &(pWVar32._Simulated_k__BackingField).value.trigger = pWStack_258;
			(pWVar32._Simulated_k__BackingField).hasValue = (bool)auStack_260[0];
			*(undefined3 *)&(pWVar32._Simulated_k__BackingField).field_0x1 = auStack_260._1_3_;
			(pWVar32._Simulated_k__BackingField).value.grip = (float)auStack_260._4_4_;
			if ((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) goto code_r0x0289a730;
			Wardraft_Weapons_Gun.remove_Fired(pWVar23,this._onFired_5__22);
			pWVar3 = Wardraft_Weapons_SightEye_TypeInfo;
			pWVar35 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
			(pWVar35.TestRight).hasValue = false;
			*(undefined3 *)&(pWVar35.TestRight).field_0x1 = 0;
			(pWVar35.TestRight).value.x = 0.0;
			(pWVar35.TestRight).value.y = 0.0;
			(pWVar35.TestRight).value.z = 0.0;
			pWVar35 = pWVar3.static_fields;
			(pWVar35.TestLeft).hasValue = false;
			*(undefined3 *)&(pWVar35.TestLeft).field_0x1 = 0;
			(pWVar35.TestLeft).value.x = 0.0;
			(pWVar35.TestLeft).value.y = 0.0;
			(pWVar35.TestLeft).value.z = 0.0;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar9 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar9 = 0x0;
			func_0x026009b8(ppUVar9,0);
			pUVar21 = this._bEye_5__23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar21,null);
			if (bVar6) {
				if (this._bEye_5__23 == null) goto code_r0x0289a730;
				pUVar41 =  UnityEngine_Component.get_gameObject(this._bEye_5__23);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(pUVar41);
			}
			pSVar17 =  func_0x02600c80(System_Collections_Generic_List<Bullet>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar17, Method_System_Collections_Generic_List<Bullet>__ctor__);
			ppSVar45 = &this._mine_5__25;
			*ppSVar45 = pSVar17;
			func_0x026009b8(ppSVar45,pSVar17);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			if (pSVar15 == null) goto code_r0x0289a730;
			if (0 < (int)pSVar15.Length) {
				uVar60 = 0;
				uVar25 = pSVar15.Length & 0xffffffff;
				do {
					if (uVar25 <= uVar60) goto code_r0x0289a734;
					if (this._before_5__24 == null) goto code_r0x0289a730;
					pWVar53 = pSVar15[uVar60];
					bVar6 = System_Collections_Generic_HashSet<object>.Contains(this._before_5__24, pWVar53,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
					pMVar24 = Method_System_Collections_Generic_List<Bullet>_Add__;
					if (!bVar6) {
						pSVar17 = *ppSVar45;
						if (pSVar17 == null) goto code_r0x0289a730;
						pWVar26 = pSVar17._items;
						pSVar17._version = pSVar17._version + 1;
						if (pWVar26 == null) goto code_r0x0289a730;
						uVar50 = pSVar17._size;
						if (uVar50 < (uint)pWVar26.Length) {
							pSVar17._size = uVar50 + 1;
							pWVar26[(int)uVar50] = pWVar53;
							func_0x026009b8(pWVar26.m_Items + (int)uVar50,pWVar53);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar17,pWVar53, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar24 + 0x20) + 0xc0) + 0x70));
						}
					}
					uVar50 = (uint)pSVar15.Length;
					uVar25 = (ulong)uVar50;
					uVar60 = uVar60 + 1;
				} while ((long)uVar60 < (long)(int)uVar50);
			}
			ppUVar46 = &this._remoteHolder_5__26;
			this._remoteHolder_5__26 = 0x0;
			func_0x026009b8(ppUVar46,0);
			pSVar17 =  func_0x02600c80(System_Collections_Generic_List<Bullet>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar17, Method_System_Collections_Generic_List<Bullet>__ctor__);
			this._remoteBullets_5__27 = pSVar17;
			func_0x026009b8(&this._remoteBullets_5__27,pSVar17);
			if ((this.__8__2 == null) || (pSVar27 = this.__8__2.shots, pSVar27 == null)) goto code_r0x0289a730;
			if (0 < pSVar27._size) {
				pUVar10 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar10,"__AimRemote");
				*ppUVar46 = pUVar10;
				func_0x026009b8(ppUVar46,pUVar10);
				if (*ppUVar46 == null) goto code_r0x0289a730;
				UnityEngine_GameObject.SetActive(*ppUVar46,false);
				__this_04 = this.lib;
				if (__this_04 == null) goto code_r0x0289a730;
				iVar7 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_04,this._key_5__9);
				pUVar10 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_04,iVar7);
				if (this._remoteHolder_5__26 == null) goto code_r0x0289a730;
				pUVar21 = UnityEngine_GameObject.get_transform(this._remoteHolder_5__26);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pUVar10 =  UnityEngine_Object.Instantiate<object>(pUVar10,pUVar21, Method_UnityEngine_Object_Instantiate<GameObject>__);
				if ((pUVar10 == null) || (pSVar15 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar10,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar15 == null)) goto code_r0x0289a730;
				uVar50 = (uint)pSVar15.Length;
				if (0 < (int)uVar50) {
					uVar8 = 0;
					do {
						if (uVar50 <= uVar8) goto code_r0x0289a734;
						pUVar41 = pSVar15[(int)uVar8];
						if ((pUVar41 == null) || (pSVar11 = System_Object.GetType(pUVar41), pSVar11 == null)) goto code_r0x0289a730;
						lVar16 = (*(pSVar11.klass.vtable)._24_unknown.methodPtr) (pSVar11,(pSVar11.klass.vtable)._24_unknown.method);
						if (lVar16 != 0) {
							pSVar11 = System_Object.GetType(pUVar41);
							if ((pSVar11 == null) || (pSVar52 =  (*(pSVar11.klass.vtable)._24_unknown.methodPtr) (pSVar11,(pSVar11.klass.vtable)._24_unknown.method), pSVar52 == null)) goto code_r0x0289a730;
							bVar6 = System_String.StartsWith(pSVar52,"Wardraft.Network");
							if (bVar6) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(pUVar41);
							}
						}
						uVar50 = (uint)pSVar15.Length;
						uVar8 = uVar8 + 1;
					} while ((int)uVar8 < (int)uVar50);
				}
				pSVar15 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar10,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
				if (pSVar15 == null) goto code_r0x0289a730;
				uVar50 = (uint)pSVar15.Length;
				if (0 < (int)uVar50) {
					uVar8 = 0;
					do {
						if (uVar50 <= uVar8) goto code_r0x0289a734;
						pUVar58 = pSVar15[(int)uVar8];
						if (pUVar58 == null) goto code_r0x0289a730;
						UnityEngine_Rigidbody.set_isKinematic(pUVar58,true);
						UnityEngine_Rigidbody.set_useGravity(pUVar58,false);
						uVar50 = (uint)pSVar15.Length;
						uVar8 = uVar8 + 1;
					} while ((int)uVar8 < (int)uVar50);
				}
				pSVar15 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar10,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
				if (pSVar15 == null) goto code_r0x0289a730;
				uVar50 = (uint)pSVar15.Length;
				if (0 < (int)uVar50) {
					uVar8 = 0;
					do {
						if (uVar50 <= uVar8) goto code_r0x0289a734;
						if (pSVar15[(int)uVar8] == null) goto code_r0x0289a730;
						UnityEngine_Collider.set_enabled(pSVar15[(int)uVar8],false);
						uVar50 = (uint)pSVar15.Length;
						uVar8 = uVar8 + 1;
					} while ((int)uVar8 < (int)uVar50);
				}
				pUVar21 = UnityEngine_GameObject.get_transform(pUVar10);
				pWVar20 = this.__8__2;
				if (pWVar20 == null) goto code_r0x0289a730;
				fVar71 = (pWVar20.gunPoseAtShot).position.x;
				fVar75 = (pWVar20.gunPoseAtShot).position.y;
				fVar73 = (pWVar20.gunPoseAtShot).position.z;
				pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar66 = (pUVar33.upVector).x;
				fVar72 = (pUVar33.upVector).y;
				fVar74 = (pUVar33.upVector).z;
				UVar83 = UnityEngine_Quaternion.AngleAxis(2.0,pUVar33.upVector);
				fVar63 = UVar83.w;
				fVar80 = UVar83.z;
				fVar78 = UVar83.y;
				fVar76 = UVar83.x;
				pWVar20 = this.__8__2;
				if ((pWVar20 == null) || (pUVar21 == null)) goto code_r0x0289a730;
				fVar67 = (pWVar20.gunPoseAtShot).rotation.z;
				fVar68 = (pWVar20.gunPoseAtShot).rotation.w;
				fVar69 = (pWVar20.gunPoseAtShot).rotation.x;
				fVar70 = (pWVar20.gunPoseAtShot).rotation.y;
				UVar81.x = fVar71 + fVar66 * 0.03;
				UVar81.y = fVar75 + fVar72 * 0.03;
				UVar81.z = fVar73 + fVar74 * 0.03;
				UVar83.w = ((fVar63 * fVar68 - fVar76 * fVar69) - fVar78 * fVar70) - fVar80 * fVar67;
				UVar83.z = (fVar76 * fVar70 + fVar63 * fVar67 + fVar80 * fVar68) - fVar78 * fVar69;
				UVar83.y = (fVar80 * fVar69 + fVar63 * fVar70 + fVar78 * fVar68) - fVar76 * fVar67;
				UVar83.x = (fVar78 * fVar67 + fVar63 * fVar69 + fVar76 * fVar68) - fVar80 * fVar70;
				UnityEngine_Transform.SetPositionAndRotation(pUVar21,UVar81,UVar83);
				if (*ppUVar46 == null) goto code_r0x0289a730;
				UnityEngine_GameObject.SetActive(*ppUVar46,true);
				pWVar23 =  UnityEngine_GameObject.GetComponent<object>(pUVar10, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				if (pWVar23 == null) goto code_r0x0289a730;
				pWVar23._IsAuthority_k__BackingField = false;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar15 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				pSVar12 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(pSVar12,pSVar15, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
				if ((this.__8__2 == null) || (pSVar27 = this.__8__2.shots, pSVar27 == null)) goto code_r0x0289a730;
				FUN_036914ac(auStack_260,pSVar27,0,Method_System_Collections_Generic_List<ShotInfo>_get_Item__);
				pWStack_298 = pWStack_258;
				pSStack_2a0 = auStack_260;
				fStack_288 = (float)uStack_248;
				bStack_284 = uStack_248._4_1_;
				bStack_283 = uStack_248._5_1_;
				uStack_282 = uStack_248._6_2_;
				UStack_290 = UStack_250;
				pWStack_280 = pWStack_240;
				fStack_26c = fStack_22c;
				uStack_268 = uStack_228;
				uStack_266 = uStack_226;
				Wardraft_Weapons_Gun.PlayRemoteShot(pWVar23,&pSStack_2a0);
				pSVar15 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				if (pSVar15 == null) goto code_r0x0289a730;
				if (0 < (int)pSVar15.Length) {
					uVar60 = 0;
					uVar25 = pSVar15.Length & 0xffffffff;
					do {
						if (uVar25 <= uVar60) goto code_r0x0289a734;
						if (pSVar12 == null) goto code_r0x0289a730;
						pWVar53 = pSVar15[uVar60];
						bVar6 = System_Collections_Generic_HashSet<object>.Contains(pSVar12,pWVar53,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
						pMVar24 = Method_System_Collections_Generic_List<Bullet>_Add__;
						if (!bVar6) {
							pSVar17 = this._remoteBullets_5__27;
							if (pSVar17 == null) goto code_r0x0289a730;
							pWVar26 = pSVar17._items;
							pSVar17._version = pSVar17._version + 1;
							if (pWVar26 == null) goto code_r0x0289a730;
							uVar50 = pSVar17._size;
							if (uVar50 < (uint)pWVar26.Length) {
								pSVar17._size = uVar50 + 1;
								pWVar26[(int)uVar50] = pWVar53;
								func_0x026009b8(pWVar26.m_Items + (int)uVar50,pWVar53);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar17, pWVar53, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar24 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar50 = (uint)pSVar15.Length;
						uVar25 = (ulong)uVar50;
						uVar60 = uVar60 + 1;
					} while ((long)uVar60 < (long)(int)uVar50);
				}
			}
			fVar71 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__28 = fVar71 + 2.0;
			goto code_r0x02897d00;
		case 10:
			this.__1__state = -1;
		code_r0x02897d00:
			fVar71 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar71 < this._until_5__28) {
				if (this._mine_5__25 == null) goto code_r0x0289a730;
				System_Collections_Generic_List<object>.GetEnumerator(auStack_260, this._mine_5__25,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
				pWStack_158 = pWStack_258;
				auStack_160 = auStack_260;
				UStack_150 = UStack_250;
				uVar50 = 1;
				while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar6) {
					uVar8 = FUN_0434ca94(__this_03.hits,UStack_150, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_ContainsKey__);
					uVar50 = uVar50 & uVar8;
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
				if (this._remoteBullets_5__27 == null) goto code_r0x0289a730;
				System_Collections_Generic_List<object>.GetEnumerator(auStack_260, this._remoteBullets_5__27,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
				pWStack_158 = pWStack_258;
				auStack_160 = auStack_260;
				UStack_150 = UStack_250;
				while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar6) {
					uVar8 = FUN_0434ca94(__this_03.hits,UStack_150, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_ContainsKey__);
					uVar50 = uVar50 & uVar8;
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
				if (uVar50 == 0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 10;
					goto code_r0x02899dec;
				}
			}
			if ((this.__8__2 == null) || (pSVar27 = this.__8__2.shots, pSVar27 == null)) goto code_r0x0289a730;
			iVar7 = pSVar27._size;
			pSVar52 = this._key_5__9;
			auStack_260._0_4_ = iVar7;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_260);
			pMVar24 = 0x0;
			pSVar52 = System_String.Format("{0}: real trigger pull fired {1} shot(s)",pSVar52,pIVar13);
			if (__this_03 == null) goto code_r0x0289a730;
			Wardraft_Dev_AimAccuracySelfTest.Check(__this_03,0 < iVar7,pSVar52,pMVar24);
			pWVar20 = this.__8__2;
			if ((pWVar20 == null) || (pWVar20.shots == null)) goto code_r0x0289a730;
			if (0 < pWVar20.shots._size) {
				if (0.01 <= pWVar20.angErr) {
					bVar6 = false;
				}
				else {
					bVar6 = pWVar20.lineErr < 0.0005;
				}
				bVar5 = pWVar20.preRecoil;
				pSVar15 = func_0x02600adc(object___TypeInfo,4);
				if (pSVar15 == null) goto code_r0x0289a730;
				pSVar52 = this._key_5__9;
				if ((pSVar52 != null) && (lVar16 = func_0x02600b70(pSVar52,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
				if ((int)pSVar15.Length == 0) goto code_r0x0289a734;
				pSVar15[0] = pSVar52;
				func_0x026009b8(pSVar15.m_Items,pSVar52);
				if (this.__8__2 == null) goto code_r0x0289a730;
				auStack_260._0_4_ = this.__8__2.angErr;
				pIVar13 = func_0x02600b74(float_TypeInfo,auStack_260);
				if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
				if ((uint)pSVar15.Length < 2) goto code_r0x0289a734;
				pSVar15[1] = pIVar13;
				func_0x026009b8(pSVar15.m_Items + 1,pIVar13);
				if (this.__8__2 == null) goto code_r0x0289a730;
				WStack_c0.grip = this.__8__2.lineErr * 1000.0;
				pIVar13 = func_0x02600b74(float_TypeInfo,&WStack_c0);
				if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
				if ((uint)pSVar15.Length < 3) goto code_r0x0289a734;
				pSVar15[2] = pIVar13;
				func_0x026009b8(pSVar15.m_Items + 2,pIVar13);
				if (this.__8__2 == null) goto code_r0x0289a730;
				fStack_2a4 = (float)CONCAT31(fStack_2a4._1_3_,this.__8__2.preRecoil);
				pIVar13 = func_0x02600b74(bool_TypeInfo,&fStack_2a4);
				if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
				if ((uint)pSVar15.Length < 4) goto code_r0x0289a734;
				pSVar15[3] = pIVar13;
				func_0x026009b8(pSVar15.m_Items + 3,pIVar13);
				pSVar52 = System_String.Format("{0}: shot = sight line on the trigger frame (angle {1:F4} deg, start {2:F3} mm off the line, before the recoil kick {3})",pSVar15);
				Wardraft_Dev_AimAccuracySelfTest.Check(__this_03,(bool)(bVar6 & bVar5),pSVar52,pMVar24);
				if (((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || (pWVar28 = pWVar23.data, pWVar28 == null)) goto code_r0x0289a730;
				iVar7 = pWVar28.pelletsPerShot;
				if (iVar7 < 2) {
					pUVar33 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar61 = (pUVar33.zeroVector).x;
					uVar64 = (pUVar33.zeroVector).y;
					UStack_170.z = (pUVar33.zeroVector).z;
					uVar62 = (pUVar33.zeroVector).x;
					uVar65 = (pUVar33.zeroVector).y;
					UStack_180.z = (pUVar33.zeroVector).z;
					pSVar17 = this._mine_5__25;
					UStack_180.x = (float)uVar62;
					UStack_180.y = (float)uVar65;
					UStack_170.x = (float)uVar61;
					UStack_170.y = (float)uVar64;
					if (pSVar17 == null) goto code_r0x0289a730;
					if (pSVar17._size < 1) {
						bVar6 = false;
					}
					else {
						pSVar48 = __this_03.hits;
						pIVar13 = System_Collections_Generic_List<object>.get_Item(pSVar17,0,  Method_System_Collections_Generic_List<Bullet>_get_Item__);
						if (pSVar48 == null) goto code_r0x0289a730;
						pMVar24 = Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__;
						bVar6 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue(pSVar48, pIVar13,&UStack_170,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
					}
					pSVar17 = this._remoteBullets_5__27;
					if (pSVar17 == null) goto code_r0x0289a730;
					if (pSVar17._size < 1) {
						bVar5 = false;
					}
					else {
						pSVar48 = __this_03.hits;
						pIVar13 = System_Collections_Generic_List<object>.get_Item(pSVar17,0,  Method_System_Collections_Generic_List<Bullet>_get_Item__);
						if (pSVar48 == null) goto code_r0x0289a730;
						pMVar24 = Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__;
						bVar5 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue(pSVar48, pIVar13,&UStack_180,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
					}
					fVar73 = UStack_170.z;
					fVar75 = UStack_170.y;
					fVar71 = UStack_170.x;
					fVar76 = -1.0;
					fVar78 = -1.0;
					if (bVar6 != false) {
						fVar78 = (this._target_5__20).x;
						uVar77 = (this._target_5__20).y;
						uVar79 = (this._target_5__20).z;
						fVar71 = fVar71 - fVar78;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar78 = SQRT((fVar73 - (float)uVar79) * (fVar73 - (float)uVar79) + fVar71 * fVar71 + (fVar75 - (float)uVar77) * (fVar75 - (float)uVar77));
					}
					fVar66 = UStack_170.z;
					fVar63 = UStack_170.y;
					fVar80 = UStack_170.x;
					fVar73 = UStack_180.z;
					fVar75 = UStack_180.y;
					fVar71 = UStack_180.x;
					if ((bVar5 & bVar6) == 0) {
		code_r0x02899240:
						bVar6 = false;
					}
					else {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar76 = SQRT((fVar66 - fVar73) * (fVar66 - fVar73) + (fVar80 - fVar71) * (fVar80 - fVar71) + (fVar63 - fVar75) * (fVar63 - fVar75));
						if (0.02 < fVar78) goto code_r0x02899240;
						bVar6 = fVar76 <= 0.002;
					}
					pSVar15 = func_0x02600adc(object___TypeInfo,4);
					if (pSVar15 == null) goto code_r0x0289a730;
					pSVar52 = this._key_5__9;
					if ((pSVar52 != null) && (lVar16 = func_0x02600b70(pSVar52,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) {
		code_r0x02899c44:
						uVar18 = func_0x02600cac();
						FUN_02600b5c(uVar18,0);
					}
					if ((int)pSVar15.Length == 0) {
		code_r0x0289a734:
						ThrowIndexOutOfRangeException();
					}
					pSVar15[0] = pSVar52;
					func_0x026009b8(pSVar15.m_Items,pSVar52);
					auStack_260._0_4_ = this._wallAt_5__19;
					pIVar13 = func_0x02600b74(float_TypeInfo,auStack_260);
					if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if ((uint)pSVar15.Length < 2) goto code_r0x0289a734;
					pSVar15[1] = pIVar13;
					func_0x026009b8(pSVar15.m_Items + 1,pIVar13);
					WStack_c0.grip = fVar78 * 1000.0;
					pIVar13 = func_0x02600b74(float_TypeInfo,&WStack_c0);
					if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if ((uint)pSVar15.Length < 3) goto code_r0x0289a734;
					pSVar15[2] = pIVar13;
					func_0x026009b8(pSVar15.m_Items + 2,pIVar13);
					fStack_2a4 = fVar76 * 1000.0;
					pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_2a4);
					if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if ((uint)pSVar15.Length < 4) goto code_r0x0289a734;
					pSVar15[3] = pIVar13;
					func_0x026009b8(pSVar15.m_Items + 3,pIVar13);
					pSVar52 = System_String.Format("{0}: {1:F1} m: shooter's hit {2:F2} mm from the aim point, remote replay lands {3:F2} mm from it",pSVar15);
				}
				else {
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
					System_Collections_Generic_List<Vector3>.ctor(__this_01, Method_System_Collections_Generic_List<Vector3>__ctor__);
					__this_02 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
					System_Collections_Generic_List<Vector3>.ctor(__this_02, Method_System_Collections_Generic_List<Vector3>__ctor__);
					if (this._mine_5__25 == null) goto code_r0x0289a730;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_260, this._mine_5__25,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					pWStack_158 = pWStack_258;
					auStack_160 = auStack_260;
					UStack_150 = UStack_250;
					while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar6) {
						pMVar24 = Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__;
						bVar6 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue( __this_03.hits,UStack_150,&UStack_190,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
						pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if (bVar6) {
							UVar82.y = UStack_190.y;
							UVar82.x = UStack_190.x;
							UVar82.z = UStack_190.z;
							pUVar36 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							uVar50 = __this_01._size;
							if (uVar50 < (uint)pUVar36.Length) {
								__this_01._size = uVar50 + 1;
								pUVar36[(int)uVar50].x = UStack_190.x;
								pUVar36[(int)uVar50].y = UStack_190.y;
								pUVar36[(int)uVar50].z = UStack_190.z;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(__this_01,UVar82, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
					if (this._remoteBullets_5__27 == null) goto code_r0x0289a730;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_260, this._remoteBullets_5__27,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					pWStack_158 = pWStack_258;
					auStack_160 = auStack_260;
					UStack_150 = UStack_250;
					while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar6) {
						pMVar24 = Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__;
						bVar6 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue( __this_03.hits,UStack_150,&UStack_1a0,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
						pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
						if (bVar6) {
							item.y = UStack_1a0.y;
							item.x = UStack_1a0.x;
							item.z = UStack_1a0.z;
							pUVar36 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							uVar50 = __this_02._size;
							if (uVar50 < (uint)pUVar36.Length) {
								__this_02._size = uVar50 + 1;
								pUVar36[(int)uVar50].x = UStack_1a0.x;
								pUVar36[(int)uVar50].y = UStack_1a0.y;
								pUVar36[(int)uVar50].z = UStack_1a0.z;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(__this_02,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_160,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
					if ((__this_01 == null) || (__this_02 == null)) goto code_r0x0289a730;
					iVar34 = __this_01._size;
					iVar2 = __this_02._size;
					iVar55 = iVar34;
					if (iVar2 <= iVar34) {
						iVar55 = iVar2;
					}
					if (iVar55 < 1) {
						fVar71 = 0.0;
					}
					else {
						iVar55 = 0;
						fVar71 = 0.0;
						do {
							System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_260,__this_02,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
							pWStack_1b8 = pWStack_258;
							auStack_1c0 = auStack_260;
							uStack_1a8._0_4_ = (float)uStack_248;
							uStack_1a8._4_1_ = uStack_248._4_1_;
							uStack_1a8._5_1_ = uStack_248._5_1_;
							uStack_1a8._6_2_ = uStack_248._6_2_;
							UStack_1b0 = UStack_250;
							fVar75 = 3.4028235e+38;
							while (bVar6 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_1c0, Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar6) {
								fVar73 = UStack_1b0.x;
								fVar76 = UStack_1b0.y;
								fVar78 = (float)uStack_1a8;
								UVar81 = System_Collections_Generic_List<Vector3>.get_Item(__this_01,iVar55,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar73 = UVar81.x - fVar73;
								fVar76 = UVar81.y - fVar76;
								fVar78 = UVar81.z - fVar78;
								fVar73 = SQRT(fVar78 * fVar78 + fVar73 * fVar73 + fVar76 * fVar76);
								if (fVar73 <= fVar75) {
									fVar75 = fVar73;
								}
							}
							System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_1c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
							iVar34 = __this_01._size;
							iVar2 = __this_02._size;
							if (fVar71 <= fVar75) {
								fVar71 = fVar75;
							}
							iVar55 = iVar55 + 1;
							iVar1 = iVar34;
							if (iVar2 <= iVar34) {
								iVar1 = iVar2;
							}
						} while (iVar55 < iVar1);
					}
					bVar6 = iVar34 == iVar7 && (fVar71 <= 0.002 && iVar2 == iVar7);
					pSVar15 = func_0x02600adc(object___TypeInfo,4);
					if (pSVar15 == null) goto code_r0x0289a730;
					pSVar52 = this._key_5__9;
					if ((pSVar52 != null) && (lVar16 = func_0x02600b70(pSVar52,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if ((int)pSVar15.Length == 0) goto code_r0x0289a734;
					pSVar15[0] = pSVar52;
					func_0x026009b8(pSVar15.m_Items,pSVar52);
					auStack_260._0_4_ = __this_01._size;
					pIVar13 = func_0x02600b74(int_TypeInfo,auStack_260);
					if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if ((uint)pSVar15.Length < 2) goto code_r0x0289a734;
					pSVar15[1] = pIVar13;
					func_0x026009b8(pSVar15.m_Items + 1,pIVar13);
					WStack_c0.grip = (float)__this_02._size;
					pIVar13 = func_0x02600b74(int_TypeInfo,&WStack_c0);
					if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if ((uint)pSVar15.Length < 3) goto code_r0x0289a734;
					pSVar15[2] = pIVar13;
					func_0x026009b8(pSVar15.m_Items + 2,pIVar13);
					fStack_2a4 = fVar71 * 1000.0;
					pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_2a4);
					if ((pIVar13 != null) && (lVar16 = func_0x02600b70(pIVar13,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02899c44;
					if ((uint)pSVar15.Length < 4) goto code_r0x0289a734;
					pSVar15[3] = pIVar13;
					func_0x026009b8(pSVar15.m_Items + 3,pIVar13);
					pSVar52 = System_String.Format("{0}: 15 m: {1} + {2} pellets hit, remote pattern = shooter's within {3:F2} mm",pSVar15);
				}
				Wardraft_Dev_AimAccuracySelfTest.Check(__this_03,bVar6,pSVar52,pMVar24);
			}
			pUVar41 = this._wall_5__21;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar41);
			bVar6 = UnityEngine_Object.op_Inequality(this._remoteHolder_5__26, 0x0);
			if (bVar6) {
				pUVar41 = this._remoteHolder_5__26;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar41);
			}
			if ((this.__8__2 != null) && (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 != null)) {
				pWVar32 = pWVar30.right;
				auStack_260 = (undefined1  [8])0x0;
				pWStack_258 = 0x0;
				UStack_250.x = 0.0;
				UStack_250.y = 0.0;
				WStack_c0.grip = 0.0;
				WStack_c0.trigger = 0.0;
				WStack_c0.primary = false;
				WStack_c0.secondary = false;
				WStack_c0._10_2_ = 0;
				WStack_c0.stick.x = 0.0;
				WStack_c0.stick.y = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_260,&WStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar32 == null) goto code_r0x0289a730;
				(pWVar32._Simulated_k__BackingField).value.stick = UStack_250;
				*(Wardraft_Network_Items_NetworkedGrabbable_o **) &(pWVar32._Simulated_k__BackingField).value.trigger = pWStack_258;
				(pWVar32._Simulated_k__BackingField).hasValue = (bool)auStack_260[0];
				*(undefined3 *)&(pWVar32._Simulated_k__BackingField).field_0x1 = auStack_260._1_3_;
				(pWVar32._Simulated_k__BackingField).value.grip = (float)auStack_260._4_4_;
				if (((this.__8__2 == null) || (pWVar30 = this.__8__2.CS___8__locals1, pWVar30 == null)) || (pWVar32 = pWVar30.right, pWVar32 == null)) goto code_r0x0289a730;
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar32);
				pMVar24 = extraout_x1_07;
				if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar24 = extraout_x1_08;
				}
				pSVar19 = Wardraft_Dev_AimAccuracySelfTest.F(2,pMVar24);
				this.__2__current = pSVar19;
				func_0x026009b8(&this.__2__current,pSVar19);
				iVar7 = 0xb;
				goto code_r0x02899dec;
			}
			goto code_r0x0289a730;
		case 0xb:
			this.__1__state = -1;
			if (this._net_5__2 == null) goto code_r0x0289a730;
			Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__2,this._g_5__11);
			if ((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) goto code_r0x0289a730;
			pWVar38 = pWVar23.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar38,null);
			if (bVar6) {
				if (((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || (pWVar38 = pWVar23.magazineWell, pWVar38 == null)) goto code_r0x0289a730;
				pWVar39 = pWVar38._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar39,null);
				if (!bVar6) goto code_r0x02897f48;
				if (((this.__8__2 == null) || (pWVar23 = this.__8__2.gun, pWVar23 == null)) || ((pWVar38 = pWVar23.magazineWell, pWVar38 == 0x0 || (pWVar39 = pWVar38._Current_k__BackingField, pWVar39 == null)))) goto code_r0x0289a730;
				pWVar22 =  UnityEngine_Component.GetComponent<object>(pWVar39,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar22,null);
				pMVar24 = extraout_x1_00;
				if (bVar6) {
					pWVar56 = this._net_5__2;
					if (pWVar56 == null) goto code_r0x0289a730;
					goto code_r0x02897f7c;
				}
			}
			else {
		code_r0x02897f48:
				pWVar22 = this._mag_5__10;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar22,null);
				pMVar24 = extraout_x1_04;
				if (bVar6) {
					pWVar56 = this._net_5__2;
					if (pWVar56 == null) goto code_r0x0289a730;
					pWVar22 = this._mag_5__10;
		code_r0x02897f7c:
					Wardraft_Network_Items_ItemNetwork.Despawn(pWVar56,pWVar22);
					pMVar24 = extraout_x1_05;
				}
			}
			if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_06;
			}
			pSVar19 = Wardraft_Dev_AimAccuracySelfTest.F(2,pMVar24);
			this.__2__current = pSVar19;
			func_0x026009b8(&this.__2__current,pSVar19);
			iVar7 = 0xc;
			goto code_r0x02899dec;
		case 0xc:
			this.__1__state = -1;
			this.__8__2 = 0x0;
			func_0x026009b8(&this.__8__2,0);
			this._mag_5__10 = 0x0;
			func_0x026009b8(&this._mag_5__10,0);
			this._g_5__11 = 0x0;
			func_0x026009b8(&this._g_5__11,0);
			*(undefined8 *)&(this._fwd_5__12).z = 0;
			(this._fwd_5__12).x = 0.0;
			(this._fwd_5__12).y = 0.0;
			this._body_5__14 = 0x0;
			(this._basePos_5__13).y = 0.0;
			(this._basePos_5__13).z = 0.0;
			func_0x026009b8(&this._body_5__14,0);
			(this._lp_5__16).z = 0.0;
			(this._lp_5__16).x = 0.0;
			(this._lp_5__16).y = 0.0;
			*(undefined8 *)&(this._target_5__20).z = 0;
			(this._target_5__20).x = 0.0;
			(this._target_5__20).y = 0.0;
			*(undefined4 *)((long)&this._wall_5__21 + 4) = 0;
			func_0x026009b8(&this._wall_5__21,0);
			this._onFired_5__22 = 0x0;
			func_0x026009b8(&this._onFired_5__22,0);
			this._bEye_5__23 = 0x0;
			func_0x026009b8(&this._bEye_5__23,0);
			this._before_5__24 = 0x0;
			func_0x026009b8(&this._before_5__24,0);
			this._mine_5__25 = 0x0;
			func_0x026009b8(&this._mine_5__25,0);
			this._remoteHolder_5__26 = 0x0;
			func_0x026009b8(&this._remoteHolder_5__26,0);
			this._remoteBullets_5__27 = 0x0;
			func_0x026009b8(&this._remoteBullets_5__27,0);
			this._key_5__9 = 0x0;
			func_0x026009b8(&this._key_5__9,0);
			goto code_r0x0289a278;
		}
		if ((this._core_5__5 != null) && (this._core_5__5._LocalDead_k__BackingField != false)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		if ((this.__8__1 != null) && (pWVar32 = this.__8__1.right, pWVar32 != null)) {
			if (pWVar32._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar32);
			}
			pWVar32 = this._left_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar32,null);
			pMVar24 = extraout_x1_01;
			if (bVar6) {
				pWVar32 = this._left_5__4;
				if (pWVar32 == null) goto code_r0x0289a730;
				if (pWVar32._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar32);
					pMVar24 = extraout_x1_02;
				}
			}
			if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_03;
			}
			iVar7 = 2;
			iVar55 = 2;
		code_r0x02899e94:
			pSVar19 = Wardraft_Dev_AimAccuracySelfTest.F(iVar7,pMVar24);
			this.__2__current = pSVar19;
			func_0x026009b8(&this.__2__current,pSVar19);
			this.__1__state = iVar55;
			return true;
		}
		code_r0x0289a730:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AimAccuracySelfTest_<RealTrigger>d__27_System_Collections_IEnumerator_Reset__);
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
private sealed class AimAccuracySelfTest.<Test>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 738
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AimAccuracySelfTest <>4__this; // 0x20
	private Dictionary<string, Loadout> <savedLoadouts>5__2; // 0x28
	private Transform <scopeEye>5__3; // 0x30
	private ItemPrefabLibrary <lib>5__4; // 0x38
	private StringBuilder <table>5__5; // 0x40
	private int <k>5__6; // 0x48
	private string[] <>7__wrap6; // 0x50
	private int <>7__wrap7; // 0x58
	private string <key>5__9; // 0x60
	private GameObject <holder>5__10; // 0x68
	private GameObject <go>5__11; // 0x70
	private Gun <gun>5__12; // 0x78
	private Transform <rearT>5__13; // 0x80
	private Transform <frontT>5__14; // 0x88
	private int <pellets>5__15; // 0x90
	private float <spreadDeg>5__16; // 0x94
	private Random <rng>5__17; // 0x98
	private ScopeView <scopeView>5__18; // 0xA0
	private int <perWave>5__19; // 0xA8
	private float[] <>7__wrap19; // 0xB0
	private int <>7__wrap20; // 0xB8
	private float <range>5__22; // 0xBC
	private float <worst>5__23; // 0xC0
	private float <patternRadius>5__24; // 0xC4
	private int <got>5__25; // 0xC8
	private int <want>5__26; // 0xCC
	private int <s0>5__27; // 0xD0
	private int <n>5__28; // 0xD4
	private List<GameObject> <walls>5__29; // 0xD8
	[TupleElementNames(new[] { "g", "aim", "pellet" })]
	private List<ValueTuple<Gun, Vector3, Vector3[]>> <expected>5__30; // 0xE0
	private float <until>5__31; // 0xE8
	private int <s>5__32; // 0xEC
	private int <idx>5__33; // 0xF0
	private Vector3 <dir>5__34; // 0xF4
	private Vector3 <target>5__35; // 0x100
	private Vector3 <pinP>5__36; // 0x10C
	private Quaternion <pinR>5__37; // 0x118
	private int <f>5__38; // 0x128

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
		UnityEngine_Vector3_o forward;
		System_Action_Bullet__Vector3__c *pSVar2;
		Wardraft_Weapons_SightEye_c *pWVar3;
		bool bVar4;
		Wardraft_Weapons_Attachments_Loadout_o WVar5;
		ushort seed;
		int iVar6;
		uint uVar7;
		ulong uVar8;
		UnityEngine_Object_o *pUVar9;
		System_Action_T1__T2__o *pSVar10;
		System_Delegate_o *pSVar11;
		long lVar12;
		System_Collections_Generic_Dictionary_string__Loadout__o *pSVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		System_String_o *pSVar16;
		UnityEngine_GameObject_o *pUVar17;
		UnityEngine_Transform_o *pUVar18;
		System_Object_array *pSVar19;
		System_Type_o *pSVar20;
		Wardraft_Weapons_Gun_o *pWVar21;
		System_String_array **ppSVar22;
		System_Collections_IEnumerator_o *pSVar23;
		System_Random_o *pSVar24;
		Wardraft_Weapons_ScopeView_o *pWVar25;
		System_Collections_Generic_List_GameObject__o *pSVar26;
		System_Collections_Generic_List_ValueTuple_Gun__Vector3__Vector3_____o *pSVar27;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Vector3_array *item;
		System_Collections_Generic_HashSet_object__o *__this_01;
		System_Collections_Generic_List_Bullet__o *__this_02;
		System_Collections_Generic_List_object__o *pSVar28;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar29;
		MethodInfo *in_x3;
		Wardraft_Weapons_GunData_o *pWVar30;
		UnityEngine_Vector3_StaticFields *pUVar31;
		Wardraft_Weapons_Gun_o *pWVar32;
		UnityEngine_GameObject_array *pUVar33;
		System_ValueTuple_Gun__Vector3__Vector3____array *pSVar34;
		System_Collections_Generic_List_Bullet__array *pSVar35;
		System_Object_array *pSVar36;
		UnityEngine_Vector3_array_array *pUVar37;
		System_Collections_Generic_List_List_Bullet___o *pSVar38;
		ulong uVar39;
		System_Collections_Generic_List_Vector3____o *pSVar40;
		System_String_array *pSVar41;
		Wardraft_Weapons_SightEye_StaticFields *pWVar42;
		System_Single_array *pSVar43;
		System_Action_Bullet__Vector3__o *pSVar44;
		System_Text_StringBuilder_o *pSVar45;
		UnityEngine_Transform_o *__this_03;
		System_Action_Bullet__Vector3__o **ppSVar46;
		System_Text_StringBuilder_o *__this_04;
		uint uVar47;
		System_Collections_Generic_Dictionary_string__Loadout__o **ppSVar48;
		System_String_o **ppSVar49;
		Wardraft_Weapons_ScopeView_o **ppWVar50;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar51;
		UnityEngine_GameObject_o **ppUVar52;
		Wardraft_Weapons_Gun_o **ppWVar53;
		UnityEngine_GameObject_o **ppUVar54;
		Wardraft_Weapons_GunRecoil_o *pWVar55;
		UnityEngine_Transform_o **ppUVar56;
		Wardraft_Dev_AimAccuracySelfTest_o *__this_05;
		UnityEngine_Rigidbody_o *pUVar57;
		UnityEngine_Transform_o **ppUVar58;
		float *pfVar59;
		undefined8 *puVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		double dVar64;
		double dVar65;
		double dVar66;
		float fVar67;
		float fVar68;
		undefined4 uVar69;
		undefined4 uVar71;
		undefined1 auVar70 [16];
		undefined4 uVar72;
		undefined4 uVar73;
		float fVar74;
		undefined8 uVar75;
		float fVar76;
		UnityEngine_Vector3_o UVar77;
		UnityEngine_Vector3_o UVar78;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar79;
		System_Collections_Generic_List_Enumerator_T__o SStack_1f0;
		UnityEngine_Vector3_array *pUStack_1d8;
		undefined8 uStack_1d0;
		Wardraft_Weapons_Gun_o *pWStack_1c0;
		undefined8 uStack_1b8;
		System_Collections_Generic_List_object__o *pSStack_1b0;
		UnityEngine_Vector3_array *pUStack_1a8;
		float fStack_198;
		float fStack_194;
		Wardraft_Weapons_Gun_o *pWStack_190;
		undefined8 uStack_188;
		System_Collections_Generic_List_object__o *pSStack_180;
		UnityEngine_Vector3_array *pUStack_178;
		undefined8 uStack_170;
		System_Collections_Generic_List_Enumerator_T__o SStack_168;
		UnityEngine_Vector3_o UStack_150;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		System_Collections_Generic_List_Enumerator_T__o SStack_120;
		uint uStack_104;
		UnityEngine_Vector3_o UStack_100;
		UnityEngine_Vector3_o UStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		Wardraft_Weapons_Gun_o *apWStack_c0 [2];
		System_Collections_Generic_List_object__o *pSStack_b0;
		UnityEngine_Vector3_array *pUStack_a8;

		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		uStack_104 = 0;
		SStack_120._list = 0x0;
		SStack_120._index = 0;
		SStack_120._version = 0;
		SStack_120._current = 0x0;
		SStack_140._list = 0x0;
		SStack_140._index = 0;
		SStack_140._version = 0;
		SStack_140._current = 0x0;
		UStack_150.z = 0.0;
		SStack_168._current = 0x0;
		UStack_150.x = 0.0;
		UStack_150.y = 0.0;
		SStack_168._list = 0x0;
		SStack_168._index = 0;
		SStack_168._version = 0;
		uStack_170 = 0;
		uStack_188._0_4_ = 0;
		uStack_188._4_4_ = 0;
		pWStack_190 = 0x0;
		pUStack_178 = 0x0;
		pSStack_180 = 0x0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		pWVar21 = apWStack_c0[1];
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AimAccuracySelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AimAccuracySelfTest_TypeInfo,method);
			}
			Wardraft_Dev_AimAccuracySelfTest._Running_k__BackingField = true;
			pWVar21 = apWStack_c0[1];
			if (__this_05 != null) {
				__this_05.failures = 0;
				pSVar45 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar45,"=== Aim accuracy self-test (sight line = shot, 2 cm) ===\n");
				__this_05.report = pSVar45;
				func_0x026009b8(&__this_05.report,pSVar45);
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar44 = Wardraft_Weapons_Bullet.DevHit;
				pSVar10 = func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
				in_x3 = 0x0;
				System_Action<object,_Vector3>.ctor(pSVar10,__this_05, (longlong)Method_Wardraft_Dev_AimAccuracySelfTest_OnHit__,null);
				pSVar11 = System_Delegate.Combine(pSVar44,pSVar10);
				pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
				if (pSVar11 == null) {
					lVar12 = 0;
					ppSVar46 = &Wardraft_Weapons_Bullet.DevHit;
					*ppSVar46 = 0x0;
				}
				else {
					pSVar44 =  func_0x02600b70(pSVar11,System_Action<Bullet,_Vector3>_TypeInfo);
					if (pSVar44 == null) {
						ThrowInvalidCastException(pSVar11,pSVar2);
					}
					ppSVar46 = &Wardraft_Weapons_Bullet.DevHit;
					*ppSVar46 = pSVar44;
					pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
					lVar12 = func_0x02600b70(pSVar11,System_Action<Bullet,_Vector3>_TypeInfo);
					if (lVar12 == 0) {
						ThrowInvalidCastException(pSVar11,pSVar2);
					}
				}
				func_0x026009b8(ppSVar46,lVar12);
				pSVar13 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_Loadout>_TypeInfo);
				FUN_04300e8c(pSVar13,Method_System_Collections_Generic_Dictionary<string,_Loadout>__ctor__);
				ppSVar48 = &this._savedLoadouts_5__2;
				*ppSVar48 = pSVar13;
				func_0x026009b8(ppSVar48,pSVar13);
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar28 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
				pWVar21 = apWStack_c0[1];
				if (pSVar28 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_1f0,pSVar28,  Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
					SStack_e0._index = SStack_1f0._index;
					SStack_e0._version = SStack_1f0._version;
					SStack_e0._list = SStack_1f0._list;
					SStack_e0._current = SStack_1f0._current;
					while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), pIVar14 = SStack_e0._current, bVar4) {
						pSVar13 = *ppSVar48;
						pSVar19 = *(System_Object_array **)((long)SStack_e0._current + 0x10);
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						WVar5 = Wardraft_Weapons_Attachments_LoadoutStore.Get(pSVar19);
						in_x3 = Method_System_Collections_Generic_Dictionary<string,_Loadout>_set_Item__;
						FUN_04301764(pSVar13,pSVar19,WVar5.code);
						pSVar19 = *(System_Object_array **)((long)pIVar14 + 0x10);
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar19, (Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare).code);
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
					pUVar17 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar17,"__AimScopeEye");
					pWVar21 = apWStack_c0[1];
					if (pUVar17 != null) {
						pUVar18 = UnityEngine_GameObject.get_transform(pUVar17);
						this._scopeEye_5__3 = pUVar18;
						func_0x026009b8();
						pWVar51 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
						this._lib_5__4 = pWVar51;
						func_0x026009b8();
						pSVar45 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
						System_Text_StringBuilder.ctor(pSVar45,"\nGUN        |   5 m   |  15 m   |  30 m   |  50 m   | spread\n");
						this._table_5__5 = pSVar45;
						func_0x026009b8(&this._table_5__5,pSVar45);
						this._k_5__6 = 0;
						if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this.__7__wrap6 = Wardraft_Dev_AimAccuracySelfTest.Keys;
						func_0x026009b8(&this.__7__wrap6);
						uVar47 = 0;
						this.__7__wrap7 = 0;
						while( true ) {
							ppSVar22 = &this.__7__wrap6;
							pSVar41 = *ppSVar22;
							pWVar21 = apWStack_c0[1];
							if (pSVar41 == null) break;
							uVar7 = (uint)pSVar41.Length;
							if ((int)uVar7 <= (int)uVar47) {
								*ppSVar22 = 0x0;
								func_0x026009b8(ppSVar22,0);
								pWVar21 = apWStack_c0[1];
								if ((__this_05 != null) && (pSVar45 = this._table_5__5, pSVar45 != null)) {
									__this_04 = __this_05.report;
									pSVar15 =  (*(pSVar45.klass.vtable)._3_ToString.methodPtr) (pSVar45,(pSVar45.klass.vtable)._3_ToString.method);
									pWVar21 = apWStack_c0[1];
									if ((pSVar15 != null) && (pSVar15 = System_String.Replace(pSVar15," |","|"), pWVar21 = apWStack_c0[1], __this_04 != null)) {
										System_Text_StringBuilder.Append(__this_04,pSVar15);
										pWVar21 = apWStack_c0[1];
										if (__this_05.report != null) {
											pMVar29 = 0x0;
											System_Text_StringBuilder.AppendLine(__this_05.report,"(worst miss in mm per range; pass = <= 20 mm)");
											pSVar23 = Wardraft_Dev_AimAccuracySelfTest.RealTrigger(__this_05,this._lib_5__4,pMVar29);
											this.__2__current = pSVar23;
											func_0x026009b8(&this.__2__current,pSVar23);
											iVar6 = 5;
											goto code_r0x0289d774;
										}
									}
								}
								break;
							}
							if (uVar7 <= uVar47) goto code_r0x0289d7c8;
							ppSVar49 = &this._key_5__9;
							*ppSVar49 = pSVar41[(int)uVar47];
							func_0x026009b8(ppSVar49);
							pWVar51 = this._lib_5__4;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pWVar51,null);
							pUVar9 = 0x0;
							if (bVar4) {
								pWVar51 = this._lib_5__4;
								pWVar21 = apWStack_c0[1];
								if (pWVar51 == null) break;
								iVar6 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar51,*ppSVar49);
								pUVar9 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar51,iVar6);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Equality(pUVar9,null);
							if (bVar4) {
								pSVar15 = System_String.Concat(*ppSVar49,": prefab missing");
								pWVar21 = apWStack_c0[1];
								if (__this_05 == null) break;
								Wardraft_Dev_AimAccuracySelfTest.Check(__this_05,false,pSVar15,in_x3);
							}
							else {
								pSVar15 = System_String.Concat("__AimTest_",*ppSVar49);
								pUVar17 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar17,pSVar15);
								ppUVar54 = &this._holder_5__10;
								*ppUVar54 = pUVar17;
								func_0x026009b8(ppUVar54,pUVar17);
								pWVar21 = apWStack_c0[1];
								if (*ppUVar54 == null) break;
								UnityEngine_GameObject.SetActive(*ppUVar54,false);
								pWVar21 = apWStack_c0[1];
								if (*ppUVar54 == null) break;
								pUVar18 = UnityEngine_GameObject.get_transform(*ppUVar54);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pUVar17 =  UnityEngine_Object.Instantiate<object>(pUVar9,pUVar18,  Method_UnityEngine_Object_Instantiate<GameObject>__);
								ppUVar52 = &this._go_5__11;
								*ppUVar52 = pUVar17;
								func_0x026009b8(ppUVar52,pUVar17);
								pWVar21 = apWStack_c0[1];
								if ((*ppUVar52 == null) || (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar52,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pWVar21 = apWStack_c0[1], pSVar19 == null)) break;
								uVar47 = (uint)pSVar19.Length;
								if (0 < (int)uVar47) {
									uVar7 = 0;
									do {
										if (uVar47 <= uVar7) goto code_r0x0289d7c8;
										pUVar9 = pSVar19[(int)uVar7];
										pWVar21 = apWStack_c0[1];
										if ((pUVar9 == null) || (pSVar20 = System_Object.GetType(pUVar9), pWVar21 = apWStack_c0[1], pSVar20 == null)) goto code_r0x0289ba34;
										lVar12 = (*(pSVar20.klass.vtable)._24_unknown.methodPtr) (pSVar20,(pSVar20.klass.vtable)._24_unknown.method);
										if (lVar12 != 0) {
											pSVar20 = System_Object.GetType(pUVar9);
											pWVar21 = apWStack_c0[1];
											if ((pSVar20 == null) || (pSVar15 =  (*(pSVar20.klass.vtable)._24_unknown.methodPtr) (pSVar20,(pSVar20.klass.vtable)._24_unknown.method), pWVar21 = apWStack_c0[1], pSVar15 == null)) goto code_r0x0289ba34;
											bVar4 = System_String.StartsWith(pSVar15,"Wardraft.Network");
											if (bVar4) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Object.DestroyImmediate(pUVar9);
											}
										}
										uVar47 = (uint)pSVar19.Length;
										uVar7 = uVar7 + 1;
									} while ((int)uVar7 < (int)uVar47);
								}
								pWVar21 = apWStack_c0[1];
								if ((*ppUVar52 == null) || (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar52,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pWVar21 = apWStack_c0[1], pSVar19 == null)) break;
								uVar47 = (uint)pSVar19.Length;
								if (0 < (int)uVar47) {
									uVar7 = 0;
									do {
										if (uVar47 <= uVar7) goto code_r0x0289d7c8;
										pUVar57 = pSVar19[(int)uVar7];
										pWVar21 = apWStack_c0[1];
										if (pUVar57 == null) goto code_r0x0289ba34;
										UnityEngine_Rigidbody.set_isKinematic(pUVar57,true);
										UnityEngine_Rigidbody.set_useGravity(pUVar57,false);
										UnityEngine_Rigidbody.set_interpolation(pUVar57,0);
										uVar47 = (uint)pSVar19.Length;
										uVar7 = uVar7 + 1;
									} while ((int)uVar7 < (int)uVar47);
								}
								pWVar21 = apWStack_c0[1];
								if ((*ppUVar52 == null) || (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar52,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pWVar21 = apWStack_c0[1], pSVar19 == null)) break;
								uVar47 = (uint)pSVar19.Length;
								if (0 < (int)uVar47) {
									uVar7 = 0;
									do {
										if (uVar47 <= uVar7) goto code_r0x0289d7c8;
										pWVar21 = apWStack_c0[1];
										if (pSVar19[(int)uVar7] == null) goto code_r0x0289ba34;
										UnityEngine_Collider.set_enabled(pSVar19[(int)uVar7],false);
										uVar47 = (uint)pSVar19.Length;
										uVar7 = uVar7 + 1;
									} while ((int)uVar7 < (int)uVar47);
								}
								pWVar21 = apWStack_c0[1];
								if (*ppUVar54 == null) break;
								UnityEngine_GameObject.SetActive(*ppUVar54,true);
								pWVar21 = apWStack_c0[1];
								if (*ppUVar52 == null) break;
								pWVar21 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar52,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
								ppWVar53 = &this._gun_5__12;
								*ppWVar53 = pWVar21;
								func_0x026009b8(ppWVar53,pWVar21);
								pWVar21 = apWStack_c0[1];
								if ((this._go_5__11 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11), pWVar21 = apWStack_c0[1], pUVar18 == null)) break;
								pUVar18 = UnityEngine_Transform.Find(pUVar18,"SightRear");
								ppUVar56 = &this._rearT_5__13;
								*ppUVar56 = pUVar18;
								func_0x026009b8(ppUVar56,pUVar18);
								pWVar21 = apWStack_c0[1];
								if ((this._go_5__11 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11), pWVar21 = apWStack_c0[1], pUVar18 == null)) break;
								pUVar18 = UnityEngine_Transform.Find(pUVar18,"SightFront");
								ppUVar58 = &this._frontT_5__14;
								*ppUVar58 = pUVar18;
								func_0x026009b8(ppUVar58,pUVar18);
								pWVar21 = this._gun_5__12;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Equality(pWVar21,null);
								if (!bVar4) {
									pUVar18 = *ppUVar56;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(pUVar18,null);
									if (!bVar4) {
										pUVar18 = *ppUVar58;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Equality(pUVar18,null);
										if (!bVar4) {
											pWVar21 = apWStack_c0[1];
											if ((*ppWVar53 == null) || (pWVar30 = (*ppWVar53).data, pWVar30 == null)) break;
											iVar1 = pWVar30.pelletsPerShot;
											fVar61 = 0.0;
											iVar6 = iVar1;
											if (iVar1 < 2) {
												iVar6 = 1;
											}
											this._pellets_5__15 = iVar6;
											if (1 < iVar1) {
												fVar61 = pWVar30.pelletSpread;
											}
											this._spreadDeg_5__16 = fVar61;
											if (__this_05 == null) break;
											pSVar45 = __this_05.report;
											pSVar19 = func_0x02600adc(object___TypeInfo,6);
											pWVar21 = apWStack_c0[1];
											if (pSVar19 == null) break;
											pSVar15 = *ppSVar49;
											if ((pSVar15 != null) && (lVar12 = func_0x02600b70(pSVar15,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
											if ((int)pSVar19.Length == 0) goto code_r0x0289d7c8;
											pSVar19[0] = pSVar15;
											func_0x026009b8(pSVar19.m_Items,pSVar15);
											pWVar21 = apWStack_c0[1];
											if ((*ppWVar53 == null) || (pWVar30 = (*ppWVar53).data, pWVar30 == null)) break;
											SStack_1f0._list =  CONCAT44(SStack_1f0._list._4_4_,pWVar30.fireMode);
											pIVar14 =  func_0x02600b74(Wardraft_Weapons_FireMode_TypeInfo,&SStack_1f0);
											if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
											if ((uint)pSVar19.Length < 2) goto code_r0x0289d7c8;
											pSVar19[1] = pIVar14;
											func_0x026009b8(pSVar19.m_Items + 1,pIVar14);
											apWStack_c0[0] =  CONCAT44(apWStack_c0[0]._4_4_,this._pellets_5__15);
											pIVar14 = func_0x02600b74(int_TypeInfo,apWStack_c0);
											if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
											if ((uint)pSVar19.Length < 3) goto code_r0x0289d7c8;
											pSVar19[2] = pIVar14;
											func_0x026009b8(pSVar19.m_Items + 2,pIVar14);
											pWStack_1c0 =  CONCAT44(pWStack_1c0._4_4_,this._spreadDeg_5__16);
											pIVar14 = func_0x02600b74(float_TypeInfo,&pWStack_1c0);
											if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
											if ((uint)pSVar19.Length < 4) goto code_r0x0289d7c8;
											pSVar19[3] = pIVar14;
											func_0x026009b8(pSVar19.m_Items + 3,pIVar14);
											pWVar21 = apWStack_c0[1];
											if ((*ppWVar53 == null) || (pWVar30 = (*ppWVar53).data, pWVar30 == null)) break;
											fStack_194 = pWVar30.bulletGravity;
											pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_194);
											if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
											if ((uint)pSVar19.Length < 5) goto code_r0x0289d7c8;
											pSVar19[4] = pIVar14;
											func_0x026009b8(pSVar19.m_Items + 4,pIVar14);
											pWVar21 = apWStack_c0[1];
											if ((*ppWVar53 == null) || (pWVar30 = (*ppWVar53).data, pWVar30 == null)) break;
											fStack_198 = pWVar30.bulletSpeed;
											pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_198);
											if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
											if ((uint)pSVar19.Length < 6) goto code_r0x0289d7c8;
											pSVar19[5] = pIVar14;
											func_0x026009b8(pSVar19.m_Items + 5,pIVar14);
											pSVar15 = System_String.Format("-- {0}: {1}, {2} projectile(s), random spread {3:F2} deg, bullet drop x{4:F1}, {5:F0} m/s",pSVar19);
											pWVar21 = apWStack_c0[1];
											if (pSVar45 == null) break;
											System_Text_StringBuilder.AppendLine(pSVar45,pSVar15);
											pSVar45 = this._table_5__5;
											pSVar15 = System_String.Format("{0,-10} |",this._key_5__9);
											pWVar21 = apWStack_c0[1];
											if (pSVar45 == null) break;
											System_Text_StringBuilder.Append(pSVar45,pSVar15);
											iVar6 = this._k_5__6;
											pSVar24 = func_0x02600c80(System_Random_TypeInfo);
											System_Random.ctor(pSVar24,iVar6 + 0x4d2);
											this._rng_5__17 = pSVar24;
											func_0x026009b8(&this._rng_5__17,pSVar24);
											pWVar21 = apWStack_c0[1];
											if (this._go_5__11 == null) break;
											pWVar25 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._go_5__11,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
											ppWVar50 = &this._scopeView_5__18;
											*ppWVar50 = pWVar25;
											func_0x026009b8(ppWVar50,pWVar25);
											pWVar25 = *ppWVar50;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(pWVar25,null);
											if (bVar4) {
												pWVar21 = apWStack_c0[1];
												if (*ppWVar53 == null) break;
												pWVar55 = (*ppWVar53).recoil;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Object.op_Inequality(pWVar55,null);
												if (bVar4) {
													pWVar21 = apWStack_c0[1];
													if ((*ppWVar53 == null) || (pWVar55 = (*ppWVar53).recoil, pWVar55 == null)) break;
													UnityEngine_Behaviour.set_enabled(pWVar55,false);
												}
											}
											pWVar25 = *ppWVar50;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(pWVar25,null);
											if (bVar4) {
												iVar6 = 1;
											}
											else {
												iVar6 = 0;
												if (this._pellets_5__15 != 0) {
													iVar6 = 0x5a / this._pellets_5__15;
												}
												if (iVar6 < 2) {
													iVar6 = 1;
												}
											}
											this._perWave_5__19 = iVar6;
											if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											this.__7__wrap19 = Wardraft_Dev_AimAccuracySelfTest.Ranges;
											func_0x026009b8(&this.__7__wrap19);
											uVar47 = 0;
											this.__7__wrap20 = 0;
											goto code_r0x0289c424;
										}
									}
								}
								pSVar15 = System_String.Concat(*ppSVar49,": gun / SightRear / SightFront missing");
								pWVar21 = apWStack_c0[1];
								if (__this_05 == null) break;
								Wardraft_Dev_AimAccuracySelfTest.Check(__this_05,false,pSVar15,in_x3);
								pUVar9 = *ppUVar54;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(pUVar9);
							}
		code_r0x0289bf38:
							uVar47 = this.__7__wrap7 + 1;
							this.__7__wrap7 = uVar47;
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((this._go_5__11 != null) && (pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(this._go_5__11,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__), pWVar21 = apWStack_c0[1], pSVar19 != null)) {
				uVar47 = (uint)pSVar19.Length;
				if (0 < (int)uVar47) {
					uVar7 = 0;
					do {
						if (uVar47 <= uVar7) goto code_r0x0289d7c8;
						pUVar57 = pSVar19[(int)uVar7];
						pWVar21 = apWStack_c0[1];
						if (pUVar57 == null) goto code_r0x0289ba34;
						UnityEngine_Rigidbody.set_isKinematic(pUVar57,true);
						UnityEngine_Rigidbody.set_useGravity(pUVar57,false);
						uVar47 = (uint)pSVar19.Length;
						uVar7 = uVar7 + 1;
					} while ((int)uVar7 < (int)uVar47);
				}
				pWVar21 = apWStack_c0[1];
				if ((this._go_5__11 != null) && (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11), pWVar21 = apWStack_c0[1], pUVar18 != null)) {
					UnityEngine_Transform.SetPositionAndRotation(pUVar18,this._pinP_5__36,this._pinR_5__37);
					iVar6 = this._f_5__38 + 1;
					this._f_5__38 = iVar6;
					if (1 < iVar6) {
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Physics.SyncTransforms();
						*(undefined8 *)&(this._pinP_5__36).z = 0;
						(this._pinP_5__36).x = 0.0;
						(this._pinP_5__36).y = 0.0;
						(this._pinR_5__37).w = 0.0;
						(this._pinR_5__37).y = 0.0;
						(this._pinR_5__37).z = 0.0;
						goto code_r0x0289c9e4;
					}
		code_r0x0289d428:
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x0289d164;
		case 3:
			this.__1__state = -1;
			this._walls_5__29 = 0x0;
			func_0x026009b8(&this._walls_5__29,0);
			this._expected_5__30 = 0x0;
			func_0x026009b8(&this._expected_5__30,0);
			iVar6 = this._perWave_5__19 + this._s0_5__27;
			this._s0_5__27 = iVar6;
			if (0x13 < iVar6) {
				if (this._got_5__25 == this._want_5__26) {
					bVar4 = this._worst_5__23 <= 0.02;
				}
				else {
					bVar4 = false;
				}
				pSVar19 = func_0x02600adc(object___TypeInfo,5);
				pWVar21 = apWStack_c0[1];
				if (pSVar19 == null) break;
				pSVar15 = this._key_5__9;
				if ((pSVar15 != null) && (lVar12 = func_0x02600b70(pSVar15,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) {
		code_r0x0289c60c:
					uVar75 = func_0x02600cac();
					FUN_02600b5c(uVar75,0);
				}
				if ((int)pSVar19.Length == 0) {
		code_r0x0289d7c8:
					ThrowIndexOutOfRangeException();
				}
				pSVar19[0] = pSVar15;
				func_0x026009b8(pSVar19.m_Items,pSVar15);
				SStack_1f0._list =  CONCAT44(SStack_1f0._list._4_4_,this._range_5__22);
				pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_1f0);
				if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
				if ((uint)pSVar19.Length < 2) goto code_r0x0289d7c8;
				pSVar19[1] = pIVar14;
				func_0x026009b8(pSVar19.m_Items + 1,pIVar14);
				apWStack_c0[0] = CONCAT44(apWStack_c0[0]._4_4_,this._got_5__25);
				pIVar14 = func_0x02600b74(int_TypeInfo,apWStack_c0);
				if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
				if ((uint)pSVar19.Length < 3) goto code_r0x0289d7c8;
				pSVar19[2] = pIVar14;
				func_0x026009b8(pSVar19.m_Items + 2,pIVar14);
				pWStack_1c0 = CONCAT44(pWStack_1c0._4_4_,this._want_5__26);
				pIVar14 = func_0x02600b74(int_TypeInfo,&pWStack_1c0);
				if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
				if ((uint)pSVar19.Length < 4) goto code_r0x0289d7c8;
				pSVar19[3] = pIVar14;
				func_0x026009b8(pSVar19.m_Items + 3,pIVar14);
				fStack_194 = this._worst_5__23 * 1000.0;
				pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_194);
				if ((pIVar14 != null) && (lVar12 = func_0x02600b70(pIVar14,(((pSVar19.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x0289c60c;
				if ((uint)pSVar19.Length < 5) goto code_r0x0289d7c8;
				pSVar19[4] = pIVar14;
				func_0x026009b8(pSVar19.m_Items + 4,pIVar14);
				pSVar16 = System_String.Format("{0} {1,3:F0} m: {2}/{3} hits, worst {4:F2} mm from the aim point",pSVar19);
				pSVar15 = "";
				if (1 < this._pellets_5__15) {
					SStack_1f0._list =  CONCAT44(SStack_1f0._list._4_4_,this._patternRadius_5__24 * 100.0);
					pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_1f0);
					pSVar15 = System_String.Format(" (pellet's own cone direction; pattern radius {0:F0} cm)",pIVar14);
				}
				pSVar15 = System_String.Concat(pSVar16,pSVar15);
				pWVar21 = apWStack_c0[1];
				if (__this_05 == null) break;
				Wardraft_Dev_AimAccuracySelfTest.Check(__this_05,bVar4,pSVar15,in_x3);
				pSVar15 = " {0} {1,4:F1}mm|";
				pSVar45 = this._table_5__5;
				ppSVar49 = &"PASS";
				if (!bVar4) {
					ppSVar49 = &"FAIL";
				}
				pSVar16 = *ppSVar49;
				SStack_1f0._list =  CONCAT44(SStack_1f0._list._4_4_,this._worst_5__23 * 1000.0);
				pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_1f0);
				pSVar15 = System_String.Format(pSVar15,pSVar16,pIVar14);
				pWVar21 = apWStack_c0[1];
				if ((pSVar15 == null) || (pSVar15 = System_String.Replace(pSVar15,"mm|","|"), pWVar21 = apWStack_c0[1], pSVar45 == null)) break;
				System_Text_StringBuilder.Append(pSVar45,pSVar15);
				uVar47 = this.__7__wrap20 + 1;
				this.__7__wrap20 = uVar47;
		code_r0x0289c424:
				pSVar43 = this.__7__wrap19;
				pWVar21 = apWStack_c0[1];
				if (pSVar43 == null) break;
				uVar7 = (uint)pSVar43.Length;
				if ((int)uVar7 <= (int)uVar47) {
					this.__7__wrap19 = 0x0;
					func_0x026009b8(&this.__7__wrap19,0);
					pSVar45 = this._table_5__5;
					pSVar15 = " 0 (none)";
					if (1 < this._pellets_5__15) {
						SStack_1f0._list =  CONCAT44(SStack_1f0._list._4_4_,this._spreadDeg_5__16);
						pIVar14 = func_0x02600b74(float_TypeInfo,&SStack_1f0);
						pSVar15 = System_String.Format(" {0:F1} deg cone (pellets)",pIVar14);
					}
					pWVar21 = apWStack_c0[1];
					if (pSVar45 == null) break;
					System_Text_StringBuilder.AppendLine(pSVar45,pSVar15);
					pUVar9 = this._holder_5__10;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar9);
					pWVar3 = Wardraft_Weapons_SightEye_TypeInfo;
					pWVar42 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
					(pWVar42.TestRight).hasValue = false;
					*(undefined3 *)&(pWVar42.TestRight).field_0x1 = 0;
					(pWVar42.TestRight).value.x = 0.0;
					(pWVar42.TestRight).value.y = 0.0;
					(pWVar42.TestRight).value.z = 0.0;
					pWVar42 = pWVar3.static_fields;
					(pWVar42.TestLeft).hasValue = false;
					*(undefined3 *)&(pWVar42.TestLeft).field_0x1 = 0;
					(pWVar42.TestLeft).value.x = 0.0;
					(pWVar42.TestLeft).value.y = 0.0;
					(pWVar42.TestLeft).value.z = 0.0;
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar56 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar56 = 0x0;
					func_0x026009b8(ppUVar56,0);
					this.__2__current = 0x0;
					this._k_5__6 = this._k_5__6 + 1;
					func_0x026009b8(&this.__2__current,0);
					iVar6 = 4;
					goto code_r0x0289d774;
				}
				if (uVar7 <= uVar47) goto code_r0x0289d7c8;
				fVar61 = pSVar43[(int)uVar47];
				iVar6 = 0;
				this._worst_5__23 = 0.0;
				this._patternRadius_5__24 = 0.0;
				this._got_5__25 = 0;
				this._want_5__26 = 0;
				this._s0_5__27 = 0;
				this._range_5__22 = fVar61;
			}
			iVar1 = this._perWave_5__19;
			if (0x14 - iVar6 <= this._perWave_5__19) {
				iVar1 = 0x14 - iVar6;
			}
			this._n_5__28 = iVar1;
			pSVar26 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar26, Method_System_Collections_Generic_List<GameObject>__ctor__);
			this._walls_5__29 = pSVar26;
			func_0x026009b8(&this._walls_5__29,pSVar26);
			pSVar27 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Gun,_Vector3,_Vector3[]>>_TypeInfo);
			FUN_0358db08(pSVar27, Method_System_Collections_Generic_List<ValueTuple<Gun,_Vector3,_Vector3[]>>__ctor__);
			this._expected_5__30 = pSVar27;
			func_0x026009b8(&this._expected_5__30,pSVar27);
			pWVar21 = apWStack_c0[1];
			if ((__this_05 == null) || (__this_05.hits == null)) break;
			FUN_0434ca28(__this_05.hits, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_Clear__);
			iVar6 = 0;
			this._s_5__32 = 0;
			while (iVar6 < this._n_5__28) {
				this._idx_5__33 = this._s0_5__27 + iVar6;
				pWVar21 = apWStack_c0[1];
				if ((this._go_5__11 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11), pWVar21 = apWStack_c0[1], pUVar18 == null)) goto code_r0x0289ba34;
				UVar77.y = (float)(this._idx_5__33 / 5) * 150.0 + 300.0;
				UVar77.x = (float)(this._idx_5__33 % 5) * 200.0 + -400.0;
				UVar77.z = this._range_5__22 * 3.0;
				UnityEngine_Transform.set_position(pUVar18,UVar77);
				pWVar21 = apWStack_c0[1];
				if (this._go_5__11 == null) goto code_r0x0289ba34;
				pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11);
				pSVar24 = this._rng_5__17;
				pWVar21 = apWStack_c0[1];
				if (pSVar24 == null) goto code_r0x0289ba34;
				dVar64 = (double)(*(pSVar24.klass.vtable)._8_NextDouble.methodPtr) (pSVar24,(pSVar24.klass.vtable)._8_NextDouble.method);
				pSVar24 = this._rng_5__17;
				pWVar21 = apWStack_c0[1];
				if (pSVar24 == null) goto code_r0x0289ba34;
				dVar65 = (double)(*(pSVar24.klass.vtable)._8_NextDouble.methodPtr) (pSVar24,(pSVar24.klass.vtable)._8_NextDouble.method);
				pSVar24 = this._rng_5__17;
				pWVar21 = apWStack_c0[1];
				if (pSVar24 == null) goto code_r0x0289ba34;
				dVar66 = (double)(*(pSVar24.klass.vtable)._8_NextDouble.methodPtr) (pSVar24,(pSVar24.klass.vtable)._8_NextDouble.method);
				auVar70 = NEON_fmov(0xc039000000000000,8);
				UVar78.x = (float)(dVar64 * 50.0 + auVar70._0_8_) * 0.017453292;
				UVar78.z = (float)(dVar66 * 60.0 + -30.0) * 0.017453292;
				UVar78.y = (float)(dVar65 * 50.0 + auVar70._8_8_) * 0.017453292;
				UVar79 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar78);
				pWVar21 = apWStack_c0[1];
				if (pUVar18 == null) goto code_r0x0289ba34;
				UnityEngine_Transform.set_rotation(pUVar18,UVar79);
				pWVar21 = apWStack_c0[1];
				if (this._go_5__11 == null) goto code_r0x0289ba34;
				pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11);
				pWVar21 = apWStack_c0[1];
				if (this._rearT_5__13 == null) goto code_r0x0289ba34;
				UVar77 = UnityEngine_Transform.get_localPosition(this._rearT_5__13);
				pWVar21 = apWStack_c0[1];
				if (pUVar18 == null) goto code_r0x0289ba34;
				UVar77 = UnityEngine_Transform.TransformPoint(pUVar18,UVar77.x,UVar77.y,UVar77.z);
				fVar67 = UVar77.z;
				fVar63 = UVar77.y;
				fVar61 = UVar77.x;
				pWVar21 = apWStack_c0[1];
				if (this._go_5__11 == null) goto code_r0x0289ba34;
				pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11);
				pWVar21 = apWStack_c0[1];
				if (this._frontT_5__14 == null) goto code_r0x0289ba34;
				UVar77 = UnityEngine_Transform.get_localPosition(this._frontT_5__14);
				pWVar21 = apWStack_c0[1];
				if (this._rearT_5__13 == null) goto code_r0x0289ba34;
				UVar78 = UnityEngine_Transform.get_localPosition(this._rearT_5__13);
				pWVar21 = apWStack_c0[1];
				if (pUVar18 == null) goto code_r0x0289ba34;
				UVar77 = UnityEngine_Transform.TransformDirection(pUVar18,UVar77.x - UVar78.x,UVar77.y - UVar78.y,UVar77.z - UVar78.z);
				fVar76 = UVar77.z;
				fVar74 = UVar77.y;
				fVar68 = UVar77.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar62 = SQRT(fVar76 * fVar76 + fVar68 * fVar68 + fVar74 * fVar74);
				if (fVar62 <= 1e-05) {
					pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar68 = (pUVar31.zeroVector).x;
					fVar74 = (pUVar31.zeroVector).y;
					fVar76 = (pUVar31.zeroVector).z;
				}
				else {
					fVar68 = fVar68 / fVar62;
					fVar74 = fVar74 / fVar62;
					fVar76 = fVar76 / fVar62;
				}
				pUVar17 = this._go_5__11;
				(this._dir_5__34).x = fVar68;
				(this._dir_5__34).y = fVar74;
				(this._dir_5__34).z = fVar76;
				pWVar21 = apWStack_c0[1];
				if (pUVar17 == null) goto code_r0x0289ba34;
				fVar62 = this._range_5__22;
				pUVar18 = UnityEngine_GameObject.get_transform(pUVar17);
				pWVar21 = apWStack_c0[1];
				if (pUVar18 == null) goto code_r0x0289ba34;
				UVar77 = UnityEngine_Transform.get_position(pUVar18);
				pWVar32 = this._gun_5__12;
				fVar62 = fVar62 + (UVar77.z - fVar67) * (this._dir_5__34).z + (this._dir_5__34).x * (UVar77.x - fVar61) + (UVar77.y - fVar63) * (this._dir_5__34).y;
				(this._target_5__35).x = fVar61 + fVar68 * fVar62;
				(this._target_5__35).y = fVar63 + fVar74 * fVar62;
				(this._target_5__35).z = fVar67 + fVar76 * fVar62;
				pWVar21 = apWStack_c0[1];
				if (pWVar32 == null) goto code_r0x0289ba34;
				pWVar32.TestEyeAim = true;
				value.x = fVar61 - (this._dir_5__34).x * 0.3;
				value.y = fVar63 - (this._dir_5__34).y * 0.3;
				value.z = fVar67 - (this._dir_5__34).z * 0.3;
				SStack_1f0._list = 0x0;
				SStack_1f0._index = 0;
				SStack_1f0._version = 0;
				System_Nullable<Vector3>.ctor(&SStack_1f0,value, Method_System_Nullable<Vector3>__ctor__);
				pWVar3 = Wardraft_Weapons_SightEye_TypeInfo;
				apWStack_c0[1] = SStack_1f0._8_8_;
				apWStack_c0[0] = SStack_1f0._list;
				pWVar42 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
				(pWVar42.TestRight).value.y = (float)SStack_1f0._index;
				(pWVar42.TestRight).value.z = (float)SStack_1f0._version;
				*(System_Collections_Generic_List_T__o **)&pWVar42.TestRight = SStack_1f0._list;
				pWVar42 = pWVar3.static_fields;
				(pWVar42.TestLeft).value.y = (float)SStack_1f0._index;
				(pWVar42.TestLeft).value.z = (float)SStack_1f0._version;
				*(System_Collections_Generic_List_T__o **)&pWVar42.TestLeft = SStack_1f0._list;
				pWVar25 = this._scopeView_5__18;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar25,null);
				if (bVar4) {
					pWVar21 = apWStack_c0[1];
					if ((this._go_5__11 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11), pWVar21 = apWStack_c0[1], pUVar18 == null)) goto code_r0x0289ba34;
					pUVar18 = UnityEngine_Transform.Find(pUVar18,"ScopeLens");
					__this_03 = this._scopeEye_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
					if (bVar4) {
						pWVar21 = apWStack_c0[1];
						if (pUVar18 == null) goto code_r0x0289ba34;
						UVar77 = UnityEngine_Transform.get_position(pUVar18);
						fVar67 = UVar77.z;
						fVar63 = UVar77.y;
						fVar61 = UVar77.x;
					}
					pWVar21 = apWStack_c0[1];
					if (this._go_5__11 == null) goto code_r0x0289ba34;
					fVar74 = (this._dir_5__34).x;
					fVar76 = (this._dir_5__34).y;
					fVar68 = (this._dir_5__34).z;
					UVar77 = this._dir_5__34;
					pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11);
					pWVar21 = apWStack_c0[1];
					if (pUVar18 == null) goto code_r0x0289ba34;
					UVar78 = UnityEngine_Transform.get_up(pUVar18);
					UVar79 = UnityEngine_Quaternion.LookRotation(UVar77,UVar78);
					pWVar21 = apWStack_c0[1];
					if (__this_03 == null) goto code_r0x0289ba34;
					position.x = fVar61 - fVar74 * 0.07;
					position.y = fVar63 - fVar76 * 0.07;
					position.z = fVar67 - fVar68 * 0.07;
					UnityEngine_Transform.SetPositionAndRotation(__this_03,position,UVar79);
					pUVar18 = this._scopeEye_5__3;
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar56 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar56 = pUVar18;
					func_0x026009b8(ppUVar56,pUVar18);
					pWVar21 = apWStack_c0[1];
					if ((this._go_5__11 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(this._go_5__11), pWVar21 = apWStack_c0[1], pUVar18 == null)) goto code_r0x0289ba34;
					UVar77 = UnityEngine_Transform.get_position(pUVar18);
					pUVar17 = this._go_5__11;
					(this._pinP_5__36).x = UVar77.x;
					(this._pinP_5__36).y = UVar77.y;
					(this._pinP_5__36).z = UVar77.z;
					pWVar21 = apWStack_c0[1];
					if ((pUVar17 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(pUVar17), pWVar21 = apWStack_c0[1], pUVar18 == null)) goto code_r0x0289ba34;
					UVar79 = UnityEngine_Transform.get_rotation(pUVar18);
					(this._pinR_5__37).x = UVar79.x;
					(this._pinR_5__37).y = UVar79.y;
					(this._pinR_5__37).z = UVar79.z;
					(this._pinR_5__37).w = UVar79.w;
					this._f_5__38 = 0;
					goto code_r0x0289d428;
				}
		code_r0x0289c9e4:
				pUVar9 = UnityEngine_GameObject.CreatePrimitive(3);
				pWVar21 = apWStack_c0[1];
				if (pUVar9 == null) goto code_r0x0289ba34;
				UnityEngine_Object.set_name(pUVar9,"__AimWall");
				__this_00 =  UnityEngine_GameObject.GetComponent<object>(pUVar9,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
				pWVar21 = apWStack_c0[1];
				if (__this_00 == null) goto code_r0x0289ba34;
				UnityEngine_Renderer.set_enabled(__this_00,false);
				pUVar18 = UnityEngine_GameObject.get_transform(pUVar9);
				UVar79 = UnityEngine_Quaternion.LookRotation(this._dir_5__34);
				pWVar21 = apWStack_c0[1];
				if (pUVar18 == null) goto code_r0x0289ba34;
				UnityEngine_Transform.set_rotation(pUVar18,UVar79);
				pUVar18 = UnityEngine_GameObject.get_transform(pUVar9);
				pWVar21 = apWStack_c0[1];
				if (pUVar18 == null) goto code_r0x0289ba34;
				value_00.z = 0.2;
				value_00.x = 6.0;
				value_00.y = 6.0;
				UnityEngine_Transform.set_localScale(pUVar18,value_00);
				pUVar18 = UnityEngine_GameObject.get_transform(pUVar9);
				pWVar21 = apWStack_c0[1];
				if (pUVar18 == null) goto code_r0x0289ba34;
				uVar72 = (this._dir_5__34).x;
				uVar73 = (this._dir_5__34).y;
				uVar69 = (this._target_5__35).x;
				uVar71 = (this._target_5__35).y;
				value_01.x = (float)uVar69 + (float)uVar72 * 0.1;
				value_01.z = (this._target_5__35).z + (this._dir_5__34).z * 0.1;
				value_01.y = (float)uVar71 + (float)uVar73 * 0.1;
				UnityEngine_Transform.set_position(pUVar18,value_01);
				pMVar29 = Method_System_Collections_Generic_List<GameObject>_Add__;
				pSVar26 = this._walls_5__29;
				pWVar21 = apWStack_c0[1];
				if (pSVar26 == null) goto code_r0x0289ba34;
				pUVar33 = pSVar26._items;
				pSVar26._version = pSVar26._version + 1;
				if (pUVar33 == null) goto code_r0x0289ba34;
				uVar47 = pSVar26._size;
				if (uVar47 < (uint)pUVar33.Length) {
					pSVar26._size = uVar47 + 1;
					pUVar33[(int)uVar47] = pUVar9;
					func_0x026009b8(pUVar33.m_Items + (int)uVar47,pUVar9);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar26,pUVar9, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				pSVar24 = this._rng_5__17;
				pWVar21 = apWStack_c0[1];
				if (pSVar24 == null) goto code_r0x0289ba34;
				seed = (*(pSVar24.klass.vtable)._6_Next.methodPtr) (pSVar24,0,0x10000,(pSVar24.klass.vtable)._6_Next.method);
				item =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,this._pellets_5__15);
				pWVar21 = apWStack_c0[1];
				if (this._pellets_5__15 < 2) {
					if (item == null) goto code_r0x0289ba34;
					if ((int)item.Length == 0) goto code_r0x0289d7c8;
					fVar61 = (this._target_5__35).y;
					fVar63 = (this._target_5__35).z;
					item[0].x = (this._target_5__35).x;
					item[0].y = fVar61;
					item[0].z = fVar63;
				}
				else {
					if (this._gun_5__12 == null) goto code_r0x0289ba34;
					Wardraft_Weapons_Gun.GetAimRay(this._gun_5__12,&UStack_f0,&UStack_100);
					forward.z = UStack_100.z;
					forward.x = UStack_100.x;
					forward.y = UStack_100.y;
					uStack_104 = seed ^ 0x9e3779b9;
					UVar79 = UnityEngine_Quaternion.LookRotation(forward);
					if (0 < this._pellets_5__15) {
						uVar8 = 0;
						pfVar59 = &item[0].z;
						do {
							pWVar21 = apWStack_c0[1];
							if ((this._gun_5__12 == null) || (pWVar30 = this._gun_5__12.data, pWVar30 == null)) goto code_r0x0289ba34;
							fVar61 = pWVar30.pelletSpread;
							if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar77 = Wardraft_Weapons_Gun.PelletDirection(&uStack_104,fVar61);
							UVar77 = UnityEngine_Quaternion.op_Multiply(UVar79,UVar77);
							pWVar21 = apWStack_c0[1];
							if (item == null) goto code_r0x0289ba34;
							if ((uint)item.Length <= uVar8) goto code_r0x0289d7c8;
							fVar67 = (this._dir_5__34).z;
							fVar61 = (this._dir_5__34).x;
							fVar63 = (this._dir_5__34).y;
							fVar61 = (((this._target_5__35).z - UStack_f0.z) * fVar67 + ((this._target_5__35).x - UStack_f0.x) * fVar61 + ((this._target_5__35).y - UStack_f0.y) * fVar63) / (UVar77.z * fVar67 + UVar77.x * fVar61 + UVar77.y * fVar63);
							fVar63 = UStack_f0.x + UVar77.x * fVar61;
							fVar67 = UStack_f0.y + UVar77.y * fVar61;
							fVar68 = UStack_f0.z + UVar77.z * fVar61;
							((pfVar59 + -2)).x = fVar63;
							pfVar59[-1] = fVar67;
							*pfVar59 = fVar68;
							fVar61 = this._patternRadius_5__24;
							fVar74 = (this._target_5__35).x;
							fVar76 = (this._target_5__35).y;
							fVar62 = (this._target_5__35).z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar63 = fVar63 - fVar74;
							fVar67 = fVar67 - fVar76;
							fVar68 = fVar68 - fVar62;
							fVar63 = SQRT(fVar68 * fVar68 + fVar63 * fVar63 + fVar67 * fVar67);
							uVar8 = uVar8 + 1;
							if (fVar61 <= fVar63) {
								fVar61 = fVar63;
							}
							pfVar59 = pfVar59 + 3;
							this._patternRadius_5__24 = fVar61;
						} while ((long)uVar8 < (long)this._pellets_5__15);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				__this_01 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(__this_01,pSVar19, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
				pWVar21 = apWStack_c0[1];
				if (this._gun_5__12 == null) goto code_r0x0289ba34;
				Wardraft_Weapons_Gun.FireTestAimShot(this._gun_5__12,seed,(ushort)this._idx_5__33);
				pSVar19 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				pWVar21 = apWStack_c0[1];
				if (pSVar19 == null) goto code_r0x0289ba34;
				if (0 < (int)pSVar19.Length) {
					uVar8 = 0;
					uVar39 = pSVar19.Length & 0xffffffff;
					do {
						if (uVar39 <= uVar8) goto code_r0x0289d7c8;
						pWVar21 = apWStack_c0[1];
						if (__this_01 == null) goto code_r0x0289ba34;
						bVar4 = System_Collections_Generic_HashSet<object>.Contains(__this_01,pSVar19[uVar8],  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
						if (!bVar4) {
							pSVar27 = this._expected_5__30;
							uStack_1b8._0_4_ = 0;
							uStack_1b8._4_4_ = 0;
							pWStack_1c0 = 0x0;
							pUStack_1a8 = 0x0;
							pSStack_1b0 = 0x0;
							FUN_03ce2b28((this._target_5__35).x,(this._target_5__35).y,&pWStack_1c0, this._gun_5__12,item, Method_System_ValueTuple<Gun,_Vector3,_Vector3[]>__ctor__);
							pMVar29 = Method_System_Collections_Generic_List<ValueTuple<Gun,_Vector3,_Vector3[]>>_Add__;
							pWVar21 = apWStack_c0[1];
							if (pSVar27 == null) goto code_r0x0289ba34;
							pWVar21._0_4_ = (int)uStack_1b8;
							pWVar21._4_4_ = uStack_1b8._4_4_;
							apWStack_c0[0] = pWStack_1c0;
							pUStack_a8 = pUStack_1a8;
							pSStack_b0 = pSStack_1b0;
							apWStack_c0[1] = uStack_1b8;
							pSVar34 = pSVar27._items;
							pSVar27._version = pSVar27._version + 1;
							if (pSVar34 == null) goto code_r0x0289ba34;
							uVar47 = pSVar27._size;
							if (uVar47 < (uint)pSVar34.Length) {
								pSVar27._size = uVar47 + 1;
								pSVar34[(int)uVar47].Item2.x = (float)(int)uStack_1b8;
								pSVar34[(int)uVar47].Item2.y = (float)uStack_1b8._4_4_;
								pSVar34[(int)uVar47].Item1 = pWStack_1c0;
								pSVar34[(int)uVar47].Item3 = pUStack_1a8;
								*(System_Collections_Generic_List_object__o **)&pSVar34[(int)uVar47].Item2.z = pSStack_1b0;
								func_0x026009b8(pSVar34.m_Items + (int)uVar47,0);
							}
							else {
								SStack_1f0._index = (int)uStack_1b8;
								SStack_1f0._version = uStack_1b8._4_4_;
								SStack_1f0._list = pWStack_1c0;
								pUStack_1d8 = pUStack_1a8;
								SStack_1f0._current = pSStack_1b0;
								FUN_0358e3dc(pSVar27,&SStack_1f0, *(undefined8 *)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar47 = (uint)pSVar19.Length;
						uVar39 = (ulong)uVar47;
						uVar8 = uVar8 + 1;
					} while ((long)uVar8 < (long)(int)uVar47);
				}
				this._want_5__26 = this._pellets_5__15 + this._want_5__26;
				pWVar21 = apWStack_c0[1];
				if (__this_05 == null) goto code_r0x0289ba34;
				pSVar38 = __this_05.shotBullets;
				__this_02 =  func_0x02600c80(System_Collections_Generic_List<Bullet>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(__this_02, Method_System_Collections_Generic_List<Bullet>__ctor__);
				pMVar29 = Method_System_Collections_Generic_List<List<Bullet>>_Add__;
				pWVar21 = apWStack_c0[1];
				if (pSVar38 == null) goto code_r0x0289ba34;
				pSVar35 = pSVar38._items;
				pSVar38._version = pSVar38._version + 1;
				if (pSVar35 == null) goto code_r0x0289ba34;
				uVar47 = pSVar38._size;
				if (uVar47 < (uint)pSVar35.Length) {
					pSVar38._size = uVar47 + 1;
					pSVar35[(int)uVar47] = __this_02;
					func_0x026009b8(pSVar35.m_Items + (int)uVar47,__this_02);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar38,__this_02, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
				pWVar21 = apWStack_c0[1];
				if (pSVar19 == null) goto code_r0x0289ba34;
				if (0 < (int)pSVar19.Length) {
					uVar8 = 0;
					uVar39 = pSVar19.Length & 0xffffffff;
					do {
						if (uVar39 <= uVar8) goto code_r0x0289d7c8;
						pWVar21 = apWStack_c0[1];
						if (__this_01 == null) goto code_r0x0289ba34;
						pIVar14 = pSVar19[uVar8];
						bVar4 = System_Collections_Generic_HashSet<object>.Contains(__this_01,pIVar14,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
						if (!bVar4) {
							pSVar38 = __this_05.shotBullets;
							pWVar21 = apWStack_c0[1];
							if ((pSVar38 == null) || (pSVar28 =  System_Collections_Generic_List<object>.get_Item(pSVar38, pSVar38._size + -1,  Method_System_Collections_Generic_List<List<Bullet>>_get_Item__), pMVar29 = Method_System_Collections_Generic_List<Bullet>_Add__, pWVar21 = apWStack_c0[1], pSVar28 == null)) goto code_r0x0289ba34;
							pSVar36 = pSVar28._items;
							pSVar28._version = pSVar28._version + 1;
							if (pSVar36 == null) goto code_r0x0289ba34;
							uVar47 = pSVar28._size;
							if (uVar47 < (uint)pSVar36.Length) {
								pSVar28._size = uVar47 + 1;
								pSVar36[(int)uVar47] = pIVar14;
								func_0x026009b8(pSVar36.m_Items + (int)uVar47,pIVar14);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar28,pIVar14, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar47 = (uint)pSVar19.Length;
						uVar39 = (ulong)uVar47;
						uVar8 = uVar8 + 1;
					} while ((long)uVar8 < (long)(int)uVar47);
				}
				pMVar29 = Method_System_Collections_Generic_List<Vector3[]>_Add__;
				pSVar40 = __this_05.shotPoints;
				pWVar21 = apWStack_c0[1];
				if (pSVar40 == null) goto code_r0x0289ba34;
				pUVar37 = pSVar40._items;
				pSVar40._version = pSVar40._version + 1;
				if (pUVar37 == null) goto code_r0x0289ba34;
				uVar47 = pSVar40._size;
				if (uVar47 < (uint)pUVar37.Length) {
					pSVar40._size = uVar47 + 1;
					pUVar37[(int)uVar47] = item;
					func_0x026009b8(pUVar37.m_Items + (int)uVar47,item);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar40,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar29 + 0x20) + 0xc0) + 0x70));
				}
				(this._dir_5__34).x = 0.0;
				(this._dir_5__34).y = 0.0;
				iVar6 = this._s_5__32;
				*(undefined8 *)&(this._dir_5__34).z = 0;
				(this._target_5__35).y = 0.0;
				(this._target_5__35).z = 0.0;
				iVar6 = iVar6 + 1;
				this._s_5__32 = iVar6;
			}
			fVar61 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__31 = fVar61 + 3.0;
		code_r0x0289d164:
			fVar61 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar61 < this._until_5__31) {
				pWVar21 = apWStack_c0[1];
				if ((__this_05 == null) || (__this_05.shotBullets == null)) break;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_1f0,__this_05.shotBullets,  Method_System_Collections_Generic_List<List<Bullet>>_GetEnumerator__);
				SStack_120._index = SStack_1f0._index;
				SStack_120._version = SStack_1f0._version;
				SStack_120._list = SStack_1f0._list;
				SStack_120._current = SStack_1f0._current;
				uVar47 = 1;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_120,  Method_System_Collections_Generic_List_Enumerator<List<Bullet>>_MoveNext__), bVar4) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_1f0,SStack_120._current,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					SStack_140._index = SStack_1f0._index;
					SStack_140._version = SStack_1f0._version;
					SStack_140._list = SStack_1f0._list;
					SStack_140._current = SStack_1f0._current;
					while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar4) {
						uVar7 = FUN_0434ca94(__this_05.hits,SStack_140._current, Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_ContainsKey__);
						uVar47 = uVar47 & uVar7;
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_120,  Method_System_Collections_Generic_List_Enumerator<List<Bullet>>_Dispose__);
				if (uVar47 == 0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar6 = 2;
		code_r0x0289d774:
					this.__1__state = iVar6;
					return true;
				}
			}
			pWVar21 = apWStack_c0[1];
			if ((__this_05 != null) && (pSVar38 = __this_05.shotBullets, pSVar38 != null)) {
				iVar6 = 0;
				while (iVar1 = pSVar38._size, iVar6 < iVar1) {
					pWVar21 = apWStack_c0[1];
					if (__this_05.shotPoints == null) goto code_r0x0289ba34;
					pIVar14 = System_Collections_Generic_List<object>.get_Item(__this_05.shotPoints, iVar6, Method_System_Collections_Generic_List<Vector3[]>_get_Item__);
					pWVar21 = apWStack_c0[1];
					if ((__this_05.shotBullets == null) || (pSVar28 =  System_Collections_Generic_List<object>.get_Item(__this_05.shotBullets,iVar6, Method_System_Collections_Generic_List<List<Bullet>>_get_Item__), pWVar21 = apWStack_c0[1], pSVar28 == null)) goto code_r0x0289ba34;
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_1f0,pSVar28,  Method_System_Collections_Generic_List<Bullet>_GetEnumerator__);
					SStack_140._index = SStack_1f0._index;
					SStack_140._version = SStack_1f0._version;
					SStack_140._list = SStack_1f0._list;
					SStack_140._current = SStack_1f0._current;
					while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Bullet>_MoveNext__), bVar4) {
						bVar4 = System_Collections_Generic_Dictionary<object,_Vector3>.TryGetValue( __this_05.hits,SStack_140._current,&UStack_150,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_TryGetValue__);
						if (bVar4) {
							this._got_5__25 = this._got_5__25 + 1;
							if ((int)pIVar14[1].monitor < 1) {
								fVar61 = 3.4028235e+38;
							}
							else {
								uVar8 = 0;
								uVar39 = (ulong)pIVar14[1].monitor & 0xffffffff;
								fVar61 = 3.4028235e+38;
								puVar60 = (undefined8 *)((long)&pIVar14[2].klass + 4);
								do {
									fVar68 = UStack_150.z;
									fVar67 = UStack_150.y;
									fVar63 = UStack_150.x;
									fVar74 = *(float *)&(((long)puVar60 + -4)).klass;
									uVar75 = *puVar60;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar63 = fVar63 - fVar74;
									fVar67 = fVar67 - (float)uVar75;
									fVar68 = fVar68 - (float)((ulong)uVar75 >> 0x20);
									uVar39 = (ulong)*(uint *)&pIVar14[1].monitor;
									fVar63 = SQRT(fVar68 * fVar68 + fVar63 * fVar63 + fVar67 * fVar67);
									uVar8 = uVar8 + 1;
									if (fVar63 <= fVar61) {
										fVar61 = fVar63;
									}
									puVar60 = (undefined8 *)((long)puVar60 + 0xc);
								} while ((long)uVar8 < (long)(int)*(uint *)&pIVar14[1].monitor);
							}
							fVar63 = this._worst_5__23;
							if (this._worst_5__23 <= fVar61) {
								fVar63 = fVar61;
							}
							this._worst_5__23 = fVar63;
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Bullet>_Dispose__);
					iVar6 = iVar6 + 1;
					pSVar38 = __this_05.shotBullets;
					pWVar21 = apWStack_c0[1];
					if (pSVar38 == null) goto code_r0x0289ba34;
				}
				pSVar38._size = 0;
				pSVar38._version = pSVar38._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar38._items,0,iVar1);
				}
				pSVar40 = __this_05.shotPoints;
				pWVar21 = apWStack_c0[1];
				if (pSVar40 != null) {
					iVar6 = pSVar40._size;
					pSVar40._size = 0;
					pSVar40._version = pSVar40._version + 1;
					if (0 < iVar6) {
						System_Array.Clear(pSVar40._items,0,iVar6);
					}
					pWVar21 = apWStack_c0[1];
					if (this._walls_5__29 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_168,this._walls_5__29,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_168,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar14 = SStack_168._current, bVar4) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pIVar14);
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_168,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar6 = 3;
						goto code_r0x0289d774;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			this._holder_5__10 = 0x0;
			func_0x026009b8(&this._holder_5__10,0);
			this._go_5__11 = 0x0;
			func_0x026009b8(&this._go_5__11,0);
			this._gun_5__12 = 0x0;
			func_0x026009b8(&this._gun_5__12,0);
			this._rearT_5__13 = 0x0;
			func_0x026009b8(&this._rearT_5__13,0);
			this._frontT_5__14 = 0x0;
			func_0x026009b8(&this._frontT_5__14,0);
			this._rng_5__17 = 0x0;
			func_0x026009b8(&this._rng_5__17,0);
			this._scopeView_5__18 = 0x0;
			func_0x026009b8(&this._scopeView_5__18,0);
			this._key_5__9 = 0x0;
			func_0x026009b8(&this._key_5__9,0);
			goto code_r0x0289bf38;
		case 5:
			this.__1__state = -1;
			if (this._savedLoadouts_5__2 != null) {
				FUN_04301b74(&SStack_1f0,this._savedLoadouts_5__2, Method_System_Collections_Generic_Dictionary<string,_Loadout>_GetEnumerator__);
				uStack_188._0_4_ = SStack_1f0._index;
				uStack_188._4_4_ = SStack_1f0._version;
				pWStack_190 = SStack_1f0._list;
				pUStack_178 = pUStack_1d8;
				pSStack_180 = SStack_1f0._current;
				uStack_170 = uStack_1d0;
				while (uVar8 = FUN_044a9f54(&pWStack_190, Method_System_Collections_Generic_Dictionary_Enumerator<string,_Loadout>_MoveNext__), pSVar28 = pSStack_180, (uVar8 & 1) != 0) {
					WVar5.code = pUStack_178._0_2_;
					if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar28,WVar5);
				}
				FUN_044aa078(&pWStack_190, Method_System_Collections_Generic_Dictionary_Enumerator<string,_Loadout>_Dispose__);
				pWVar21 = apWStack_c0[1];
				if (this._scopeEye_5__3 != null) {
					pUVar9 =  UnityEngine_Component.get_gameObject(this._scopeEye_5__3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar9);
					if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar44 = Wardraft_Weapons_Bullet.DevHit;
					pSVar10 =  func_0x02600c80(System_Action<Bullet,_Vector3>_TypeInfo);
					System_Action<object,_Vector3>.ctor(pSVar10,__this_05, (longlong)Method_Wardraft_Dev_AimAccuracySelfTest_OnHit__, 0x0);
					pSVar11 = System_Delegate.Remove(pSVar44,pSVar10);
					pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
					if (pSVar11 == null) {
						lVar12 = 0;
						ppSVar46 = &Wardraft_Weapons_Bullet.DevHit;
						*ppSVar46 = 0x0;
					}
					else {
						pSVar44 =  func_0x02600b70(pSVar11,System_Action<Bullet,_Vector3>_TypeInfo);
						if (pSVar44 == null) {
							ThrowInvalidCastException(pSVar11,pSVar2);
						}
						ppSVar46 = &Wardraft_Weapons_Bullet.DevHit;
						*ppSVar46 = pSVar44;
						pSVar2 = System_Action<Bullet,_Vector3>_TypeInfo;
						lVar12 = func_0x02600b70(pSVar11,System_Action<Bullet,_Vector3>_TypeInfo);
						if (lVar12 == 0) {
							ThrowInvalidCastException(pSVar11,pSVar2);
						}
					}
					func_0x026009b8(ppSVar46,lVar12);
					pWVar21 = apWStack_c0[1];
					if (__this_05 != null) {
						iVar6 = __this_05.failures;
						if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_AimAccuracySelfTest._Failures_k__BackingField = iVar6;
						pSVar45 = __this_05.report;
						pSVar15 = "ALL PASSED";
						if (__this_05.failures != 0) {
							SStack_1f0._list =  CONCAT44(SStack_1f0._list._4_4_,__this_05.failures);
							pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_1f0);
							pSVar15 = System_String.Format("{0} FAILED",pIVar14);
						}
						pWVar21 = apWStack_c0[1];
						if (pSVar45 != null) {
							System_Text_StringBuilder.AppendLine(pSVar45,pSVar15);
							pSVar45 = __this_05.report;
							pWVar21 = apWStack_c0[1];
							if (pSVar45 != null) {
								pSVar15 =  (*(pSVar45.klass.vtable)._3_ToString.methodPtr) (pSVar45,(pSVar45.klass.vtable)._3_ToString.method);
								if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_AimAccuracySelfTest_TypeInfo);
								}
								if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_AimAccuracySelfTest._LastReport_k__BackingField = pSVar15;
								func_0x026009b8(Wardraft_Dev_AimAccuracySelfTest_TypeInfo.static_fields,pSVar15);
								if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar15 = Wardraft_Dev_AimAccuracySelfTest. _LastReport_k__BackingField;
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar15);
								if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_AimAccuracySelfTest._Running_k__BackingField = false;
								return false;
							}
						}
					}
				}
			}
		}
		code_r0x0289ba34:
		apWStack_c0[1] = pWVar21;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AimAccuracySelfTest_<Test>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class AimAccuracySelfTest : MonoBehaviour // TypeDefIndex: 739
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly string[] Keys; // 0x10
	private static readonly float[] Ranges; // 0x18
	private const int ShotsPerRange = 20;
	private const float Tolerance = 0.02;
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly Dictionary<Bullet, Vector3> hits; // 0x30
	private readonly List<List<Bullet>> shotBullets; // 0x38
	private readonly List<Vector3[]> shotPoints; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AimAccuracySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_AimAccuracySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AimAccuracySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AimAccuracySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_AimAccuracySelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AimAccuracySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AimAccuracySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AimAccuracySelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AimAccuracySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AimAccuracySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AimAccuracySelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_AimAccuracySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_AimAccuracySelfTest.Test(this,method);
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
		Wardraft_Dev_AimAccuracySelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AimAccuracySelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_AimAccuracySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AimAccuracySelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_AimAccuracySelfTest_TypeInfo.static_fields;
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

	private void OnHit(Bullet b, Vector3 p)
	{
		ushort uVar1;
		ushort uVar2;
		uint uVar3;
		uint uVar4;
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *pSVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		Il2CppClass *pIVar8;
		long lVar9;
		uint uVar10;
		System_Collections_Generic_IEqualityComparer_TKey__c *pSVar11;
		System_Int32_array *pSVar12;
		ulonglong uVar13;
		ulong uVar14;
		int *piVar15;
		int *piVar16;
		undefined8 *puVar17;
		System_Collections_Generic_IEqualityComparer_TKey__o *pSVar18;
		undefined8 uVar19;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar20;
		int iVar21;
		uint uVar22;
		long lVar23;

		pSVar5 = this.hits;
		lVar9 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>_set_Item__ + 0x20) + 0xc0) + 0x100);
		if (b == null) {
			FUN_04b6142c(5);
		}
		pSVar5._version = pSVar5._version + 1;
		if (pSVar5._buckets == null) {
			FUN_0434d234(pSVar5,0,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x10));
		}
		pSVar18 = pSVar5._comparer;
		pSVar20 = pSVar5._entries;
		if (pSVar18 == null) {
			if (b == null) goto LAB_0434d748;
			uVar4 = (*(b.klass.vtable)._2_GetHashCode.methodPtr) (b,(b.klass.vtable)._2_GetHashCode.method);
		}
		else {
			pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 8);
			if (((pIVar8._2).field_0x6d & 1) == 0) {
				pIVar8 = func_0x025e34b4(pIVar8);
			}
			pSVar11 = pSVar18.klass;
			uVar1._0_1_ = (pSVar11._2).rank;
			uVar1._1_1_ = (pSVar11._2).minimumAlignment;
			uVar14 = (ulong)uVar1;
			if (uVar14 != 0) {
				piVar15 = &((pSVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == pIVar8) {
						pVVar6 = pSVar11.vtable + (*piVar15 + 1);
						goto LAB_0434d418;
					}
					uVar14 = uVar14 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar14 != 0);
			}
			pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar18,pIVar8,1);
		LAB_0434d418:
			uVar4 = (*pVVar6.methodPtr)(pSVar18,b,pVVar6.method);
		}
		pSVar12 = pSVar5._buckets;
		if (pSVar12 == null) goto LAB_0434d748;
		uVar22 = (uint)pSVar12.Length;
		uVar4 = uVar4 & 0x7fffffff;
		iVar21 = 0;
		if (uVar22 != 0) {
			iVar21 = (int)uVar4 / (int)uVar22;
		}
		uVar10 = uVar4 - iVar21 * uVar22;
		if (uVar10 < uVar22) {
			piVar15 = pSVar12.m_Items + uVar10;
			uVar22 = *piVar15 - 1;
			if (pSVar18 == null) {
				plVar7 = (long *)func_0x02d31dc0(*(undefined8 *) (*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x18));
				if (pSVar20 == null) goto LAB_0434d748;
				uVar13 = pSVar20.Length;
				uVar10 = (uint)uVar13;
				if (uVar22 < uVar10) {
					iVar21 = 0;
					do {
						uVar10 = (uint)uVar13;
						lVar23 = (long)(int)uVar22;
						if (*(uint *)((long)pSVar20.m_Items + lVar23 * 0x20) == uVar4) {
							if (plVar7 == (long *)0x0) goto LAB_0434d748;
							uVar14 = (**(code **)(*plVar7 + 0x1b8)) (plVar7,*(undefined8 *)((long)pSVar20.m_Items + lVar23 * 0x20 + 8),b,*(undefined8 *)(*plVar7 + 0x1c0));
							if ((uVar14 & 1) != 0) {
								if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
								goto LAB_0434d724;
							}
							uVar10 = (uint)pSVar20.Length;
						}
						if (uVar10 <= uVar22) goto LAB_0434d744;
						uVar22 = *(uint *)((long)pSVar20.m_Items + lVar23 * 0x20 + 4);
						if ((int)uVar10 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = pSVar20.Length;
						iVar21 = iVar21 + 1;
						uVar10 = (uint)uVar13;
					} while (uVar22 < uVar10);
				}
			}
			else {
				if (pSVar20 == null) goto LAB_0434d748;
				uVar13 = pSVar20.Length;
				uVar10 = (uint)uVar13;
				if (uVar22 < uVar10) {
					iVar21 = 0;
					do {
						uVar10 = (uint)uVar13;
						lVar23 = (long)(int)uVar22;
						if (*(uint *)((long)pSVar20.m_Items + lVar23 * 0x20) == uVar4) {
							uVar19 = *(undefined8 *)((long)pSVar20.m_Items + lVar23 * 0x20 + 8);
							pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 8);
							if (((pIVar8._2).field_0x6d & 1) == 0) {
								pIVar8 = func_0x025e34b4(pIVar8);
							}
							pSVar11 = pSVar18.klass;
							uVar2._0_1_ = (pSVar11._2).rank;
							uVar2._1_1_ = (pSVar11._2).minimumAlignment;
							uVar14 = (ulong)uVar2;
							if (uVar14 != 0) {
								piVar16 = &((pSVar11._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == pIVar8) {
										pVVar6 = pSVar11.vtable + *piVar16;
										goto LAB_0434d4ec;
									}
									uVar14 = uVar14 - 1;
									piVar16 = piVar16 + 4;
								} while (uVar14 != 0);
							}
							pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar18,pIVar8,0);
		LAB_0434d4ec:
							uVar14 = (*pVVar6.methodPtr)(pSVar18,uVar19,b,pVVar6.method);
							if ((uVar14 & 1) != 0) {
								if (uVar22 < (uint)pSVar20.Length) {
		LAB_0434d724:
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x10) = p.x;
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x14) = p.y;
									*(float *)((long)pSVar20.m_Items + lVar23 * 0x20 + 0x18) = p.z;
									return;
								}
								goto LAB_0434d744;
							}
							uVar10 = (uint)pSVar20.Length;
						}
						if (uVar10 <= uVar22) goto LAB_0434d744;
						uVar22 = *(uint *)((long)pSVar20.m_Items + lVar23 * 0x20 + 4);
						if ((int)uVar10 <= iVar21) {
							FUN_04b72008(0);
						}
						uVar13 = pSVar20.Length;
						iVar21 = iVar21 + 1;
						uVar10 = (uint)uVar13;
					} while (uVar22 < uVar10);
				}
			}
			if (pSVar5._freeCount < 1) {
				uVar22 = pSVar5._count;
				if (uVar22 == uVar10) {
					FUN_0434db0c(pSVar5,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x1a0));
					pSVar12 = pSVar5._buckets;
					pSVar5._count = uVar22 + 1;
					if (pSVar12 == null) goto LAB_0434d748;
					uVar10 = (uint)pSVar12.Length;
					iVar21 = 0;
					if (uVar10 != 0) {
						iVar21 = (int)uVar4 / (int)uVar10;
					}
					uVar3 = uVar4 - iVar21 * uVar10;
					if (uVar10 <= uVar3) goto LAB_0434d744;
					pSVar20 = pSVar5._entries;
					piVar15 = pSVar12.m_Items + uVar3;
				}
				else {
					pSVar20 = pSVar5._entries;
					pSVar5._count = uVar22 + 1;
				}
				if (pSVar20 == null) {
		LAB_0434d748:
					ThrowNullReferenceException();
				}
				if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
				lVar9 = (long)(int)uVar22;
			}
			else {
				pSVar5._freeCount = pSVar5._freeCount + -1;
				uVar22 = pSVar5._freeList;
				if ((uint)pSVar20.Length <= uVar22) goto LAB_0434d744;
				lVar9 = (long)(int)uVar22;
				pSVar5._freeList = *(int *)((long)pSVar20.m_Items + lVar9 * 0x20 + 4);
			}
			*(uint *)((long)pSVar20.m_Items + lVar9 * 0x20) = uVar4;
			iVar21 = *piVar15;
			puVar17 = (undefined8 *)((long)pSVar20.m_Items + lVar9 * 0x20 + 8);
			*puVar17 = b;
			*(int *)((long)pSVar20.m_Items + lVar9 * 0x20 + 4) = iVar21 + -1;
			func_0x026009b8(puVar17,b);
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x10) = p.x;
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x14) = p.y;
			*(float *)((long)pSVar20.m_Items + lVar9 * 0x20 + 0x18) = p.z;
			*piVar15 = uVar22 + 1;
			return;
		}
		LAB_0434d744:
		ThrowIndexOutOfRangeException();
	}

	[IteratorStateMachine(typeof(AimAccuracySelfTest.<Test>d__22))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AimAccuracySelfTest_<Test>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(AimAccuracySelfTest.<F>d__25))]
	private static IEnumerator F(int n)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_AimAccuracySelfTest_<F>d__25_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(int *)&this[1].monitor = n;
		return this;
	}

	private static Vector3 ClearDirection(Vector3 from, Vector3 preferred)
	{
		bool bVar1;
		System_Array_o *array;
		ulong uVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		ulong uVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o origin;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Vector3_o axis;
		UnityEngine_RaycastHit_o UStack_b0;

		fVar8 = preferred.z;
		fVar12 = preferred.y;
		fVar11 = preferred.x;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		array = func_0x02600adc(float___TypeInfo,4);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_1A493D3C1FF7ECB5936448815566E225B34E374A0717DF4D781C0BF0ACA09FBA);
		if (0 < (int)*(ulong *)(array + 0x18)) {
			uVar4 = 0;
			uVar2 = *(ulong *)(array + 0x18) & 0xffffffff;
			do {
				fVar6 = *(float *)(array + uVar4 * 4 + 0x20);
				iVar5 = 0;
				do {
					UVar14 = UnityEngine_Quaternion.AngleAxis((float)iVar5 * 30.0, UnityEngine_Vector3.upVector);
					UVar13 = UnityEngine_Quaternion.op_Multiply(UVar14,preferred);
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar7 = (pUVar3.upVector).y;
					fVar9 = (pUVar3.upVector).z;
					fVar10 = (pUVar3.upVector).x;
					axis.x = UVar13.z * fVar7 - UVar13.y * fVar9;
					axis.y = UVar13.x * fVar9 - UVar13.z * fVar10;
					axis.z = UVar13.y * fVar10 - UVar13.x * fVar7;
					UVar14 = UnityEngine_Quaternion.AngleAxis(-fVar6,axis);
					UVar13 = UnityEngine_Quaternion.op_Multiply(UVar14,UVar13);
					fVar10 = UVar13.z;
					fVar9 = UVar13.y;
					fVar7 = UVar13.x;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					origin.x = from.x + fVar7 * 0.05;
					origin.y = from.y + fVar9 * 0.05;
					origin.z = from.z + fVar10 * 0.05;
					bVar1 = UnityEngine_Physics.SphereCast(origin,0.45,UVar13,&UStack_b0,18.0,-0x6305,1);
					if (!bVar1) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar8 = SQRT(fVar10 * fVar10 + fVar7 * fVar7 + fVar9 * fVar9);
						if (fVar8 <= 1e-05) {
							pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar11 = (pUVar3.zeroVector).x;
							fVar12 = (pUVar3.zeroVector).y;
							fVar8 = (pUVar3.zeroVector).z;
						}
						else {
							fVar11 = fVar7 / fVar8;
							fVar12 = fVar9 / fVar8;
							fVar8 = fVar10 / fVar8;
						}
						goto LAB_02895b10;
					}
					iVar5 = iVar5 + 1;
				} while (iVar5 != 0xc);
				uVar2 = (ulong)*(uint *)(array + 0x18);
				uVar4 = uVar4 + 1;
			} while ((long)uVar4 < (long)(int)*(uint *)(array + 0x18));
		}
		LAB_02895b10:
		UVar13.y = fVar12;
		UVar13.x = fVar11;
		UVar13.z = fVar8;
		return UVar13;
	}

	[IteratorStateMachine(typeof(AimAccuracySelfTest.<RealTrigger>d__27))]
	private IEnumerator RealTrigger(ItemPrefabLibrary lib)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AimAccuracySelfTest_<RealTrigger>d__27_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[2].monitor = lib;
		func_0x026009b8(&__this_00[2].monitor,lib);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_Bullet__Vector3__o *__this_00;
		System_Collections_Generic_List_List_Bullet___o *__this_01;
		System_Collections_Generic_List_Vector3____o *__this_02;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<Bullet,_Vector3>_TypeInfo,method);
		System_Collections_Generic_Dictionary<object,_Vector3>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Bullet,_Vector3>__ctor__);
		this.hits = __this_00;
		func_0x026009b8(&this.hits,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<List<Bullet>>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<List<Bullet>>__ctor__);
		this.shotBullets = __this_01;
		func_0x026009b8(&this.shotBullets,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<Vector3[]>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02, Method_System_Collections_Generic_List<Vector3[]>__ctor__);
		this.shotPoints = __this_02;
		func_0x026009b8(&this.shotPoints,__this_02);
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
		Wardraft_Dev_AimAccuracySelfTest_StaticFields *pWVar4;

		Wardraft_Dev_AimAccuracySelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_AimAccuracySelfTest_TypeInfo.static_fields;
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

