// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class PointBlankSelfTest.<>c__DisplayClass18_0 // TypeDefIndex: 1373
{
	// Fields
	public PropertyInfo protProp; // 0x10
	public CombatNetwork core; // 0x18
	public Hitbox[] boxes; // 0x20
	public HitZone lastZone; // 0x28
	public int confirms; // 0x2C
	public PointBlankSelfTest <>4__this; // 0x30
	public HandGrabber right; // 0x38
	public Action<ShotInfo> <>9__4; // 0x40

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>g__Protect|0()
	{
		System_Reflection_PropertyInfo_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *obj;
		Il2CppObject *value;
		float fStack_24;

		__this_00 = this.protProp;
		obj = this.core;
		fStack_24 = UnityEngine_Time.get_time();
		fStack_24 = fStack_24 + 999.0;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (__this_00 != null) {
			System_Reflection_PropertyInfo.SetValue(__this_00,obj,value);
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <Test>b__1(Gun _)
	{
		System_Reflection_PropertyInfo_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *obj;
		Il2CppObject *value;
		float fStack_24;

		__this_00 = this.protProp;
		obj = this.core;
		fStack_24 = UnityEngine_Time.get_time();
		fStack_24 = fStack_24 + 999.0;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (__this_00 != null) {
			System_Reflection_PropertyInfo.SetValue(__this_00,obj,value);
			return;
		}
		ThrowNullReferenceException();
	}

	internal Hitbox <Test>g__Box|2(int bone)
	{
		int iVar1;
		Wardraft_Combat_Hitbox_o *pWVar2;
		Wardraft_Combat_Hitbox_array *pWVar3;
		int iVar4;

		pWVar3 = this.boxes;
		if (pWVar3 == null) {
		LAB_02ace1ec:
			ThrowNullReferenceException();
		}
		iVar1 = (int)pWVar3.Length;
		if (0 < iVar1) {
			iVar4 = 0;
			do {
				pWVar2 = pWVar3[iVar4];
				if (pWVar2 == null) goto LAB_02ace1ec;
				if (pWVar2.boneIndex == bone) {
					return pWVar2;
				}
				iVar4 = iVar4 + 1;
			} while (iVar1 != iVar4);
		}
		return 0x0;
	}

	internal void <Test>b__3(Vector3 p, HitZone z, Gun g)
	{
		this.lastZone = z;
		this.confirms = this.confirms + 1;
		return;
	}

	internal void <Test>b__4(ShotInfo s)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		ushort uVar7;
		undefined2 uVar8;
		float fVar9;
		Wardraft_Dev_PointBlankSelfTest_o *pWVar10;
		undefined8 uVar11;
		undefined4 uVar12;
		undefined8 uVar13;
		undefined4 uStack_24;
		undefined4 uStack_20;

		uVar13 = *(undefined8 *)&(s.direction).z;
		fVar3 = (s.direction).x;
		fVar4 = (s.direction).y;
		uVar11 = *(undefined8 *)&(s.blockPoint).z;
		fVar1 = (s.blockPoint).x;
		fVar2 = (s.blockPoint).y;
		uVar12 = (s.blockNormal).y;
		fVar5 = (s.origin).y;
		fVar6 = (s.origin).z;
		uVar7 = s.sequence;
		uVar8 = *(undefined2 *)&s.field_0x2;
		fVar9 = (s.origin).x;
		pWVar10 = this.__4__this;
		uStack_24 = (undefined4)((ulong)uVar11 >> 0x20);
		if (pWVar10 != null) {
			*(undefined8 *)&(pWVar10.lastShot).blockNormal.z = *(undefined8 *)&(s.blockNormal).z;
			(pWVar10.lastShot).blockNormal.x = (float)uStack_24;
			(pWVar10.lastShot).blockNormal.y = (float)uVar12;
			*(undefined8 *)&(pWVar10.lastShot).blockPoint.z = uVar11;
			(pWVar10.lastShot).blockPoint.x = fVar1;
			(pWVar10.lastShot).blockPoint.y = fVar2;
			*(undefined8 *)&(pWVar10.lastShot).direction.z = uVar13;
			(pWVar10.lastShot).direction.x = fVar3;
			(pWVar10.lastShot).direction.y = fVar4;
			(pWVar10.lastShot).origin.y = fVar5;
			(pWVar10.lastShot).origin.z = fVar6;
			(pWVar10.lastShot).sequence = uVar7;
			*(undefined2 *)&(pWVar10.lastShot).field_0x2 = uVar8;
			(pWVar10.lastShot).origin.x = fVar9;
			pWVar10 = this.__4__this;
			if (pWVar10 != null) {
				pWVar10.fired = pWVar10.fired + 1;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	internal void <Test>g__Place|5(Vector3 tip, Vector3 dir, ref PointBlankSelfTest.<>c__DisplayClass18_1 )
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined4 in_s3;
		float fVar7;
		float fVar8;
		undefined4 in_s4;
		float in_s5;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o fromDirection;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o toDirection;

		if ((*param_2 != null) && (pUVar1 = UnityEngine_Component.get_transform(*param_2), pUVar1 != null)) {
			UVar13 = UnityEngine_Transform.get_rotation(pUVar1);
			fromDirection = UnityEngine_Quaternion.op_Multiply(UVar13,*(param_2 + 1));
			toDirection.y = (float)in_s4;
			toDirection.x = (float)in_s3;
			toDirection.z = in_s5;
			UVar13 = UnityEngine_Quaternion.FromToRotation(fromDirection,toDirection);
			fVar7 = UVar13.w;
			fVar5 = UVar13.z;
			fVar3 = UVar13.y;
			fVar2 = UVar13.x;
			if (*param_2 != null) {
				pUVar1 = UnityEngine_Component.get_transform(*param_2);
				if (pUVar1 != null) {
					UVar13 = UnityEngine_Transform.get_rotation(pUVar1);
					fVar8 = UVar13.w;
					fVar6 = UVar13.z;
					fVar4 = UVar13.y;
					fVar9 = UVar13.x;
					fVar12 = (fVar3 * fVar6 + fVar7 * fVar9 + fVar2 * fVar8) - fVar5 * fVar4;
					fVar10 = (fVar5 * fVar9 + fVar7 * fVar4 + fVar3 * fVar8) - fVar2 * fVar6;
					fVar11 = (fVar2 * fVar4 + fVar7 * fVar6 + fVar5 * fVar8) - fVar3 * fVar9;
					fVar9 = ((fVar7 * fVar8 - fVar2 * fVar9) - fVar3 * fVar4) - fVar5 * fVar6;
					UVar13 = UnityEngine_Quaternion.Inverse(*((long)param_2 + 0x14));
					fVar7 = UVar13.w;
					fVar5 = UVar13.z;
					fVar3 = UVar13.y;
					fVar2 = UVar13.x;
					UVar13.y = fVar10;
					UVar13.x = fVar12;
					UVar13.w = fVar9;
					UVar13.z = fVar11;
					UnityEngine_Quaternion.op_Multiply(UVar13,*((long)param_2 + 0x24));
					if (*(UnityEngine_Component_o **)(param_1 + 0x38) != null) {
						pUVar1 = UnityEngine_Component.get_transform(*(UnityEngine_Component_o **)(param_1 + 0x38));
						rotation.y = (fVar11 * fVar2 + fVar9 * fVar3 + fVar10 * fVar7) - fVar12 * fVar5;
						rotation.x = (fVar10 * fVar5 + fVar9 * fVar2 + fVar12 * fVar7) - fVar11 * fVar3;
						rotation.w = ((fVar9 * fVar7 - fVar12 * fVar2) - fVar10 * fVar3) - fVar11 * fVar5;
						rotation.z = (fVar12 * fVar3 + fVar9 * fVar5 + fVar11 * fVar7) - fVar10 * fVar2;
						UnityEngine_Quaternion.op_Multiply(rotation,*(param_2 + 6));
						if (pUVar1 != null) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar1,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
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
private struct PointBlankSelfTest.<>c__DisplayClass18_1 // TypeDefIndex: 1374
{
	// Fields
	public Gun gun; // 0x0
	public Vector3 fwdLocal; // 0x8
	public Quaternion qRel; // 0x14
	public Vector3 boreLocal; // 0x24
	public Vector3 pRel; // 0x30
}

// Namespace: 
[CompilerGenerated]
private sealed class PointBlankSelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1375
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PointBlankSelfTest <>4__this; // 0x20
	private PointBlankSelfTest.<>c__DisplayClass18_0 <>8__1; // 0x28
	private PointBlankSelfTest.<>c__DisplayClass18_1 <>8__2; // 0x30
	private bool <keepSanity>5__2; // 0x70
	private PlayerCombatState <me>5__3; // 0x78
	private ItemNetwork <net>5__4; // 0x80
	private ItemPrefabLibrary <lib>5__5; // 0x88
	private HandGrabber <left>5__6; // 0x90
	private float <until>5__7; // 0x98
	private Action<Gun> <reProtect>5__8; // 0xA0
	private bool <keepVisible>5__9; // 0xA8
	private Player <loco>5__10; // 0xB0
	private GameObject <holder>5__11; // 0xB8
	private GameObject <remote>5__12; // 0xC0
	private Transform <cam>5__13; // 0xC8
	private Vector3 <fwd>5__14; // 0xD0
	private Vector3 <rt>5__15; // 0xDC
	private Vector3 <otherHead>5__16; // 0xE8
	private PlayerCombatState <victim>5__17; // 0xF8
	private Action<Vector3, HitZone, Gun> <onConf>5__18; // 0x100
	private ItemPrefabLibrary.Entry[] <>7__wrap18; // 0x108
	private int <>7__wrap19; // 0x110
	private string <key>5__21; // 0x118
	private NetworkedGrabbable <g>5__22; // 0x120
	private Action<ShotInfo> <onFired>5__23; // 0x128
	private StringBuilder <sb>5__24; // 0x130
	private int <ok>5__25; // 0x138
	private int <total>5__26; // 0x13C
	private int <who>5__27; // 0x140
	private int <ti>5__28; // 0x144
	private int <inside>5__29; // 0x148
	private int <part>5__30; // 0x14C
	private float <r>5__31; // 0x150
	private Vector3 <centre>5__32; // 0x154
	private Vector3 <from>5__33; // 0x160
	private float <dist>5__34; // 0x16C
	private Vector3 <tipAt>5__35; // 0x170
	private Vector3 <aimDir>5__36; // 0x17C
	private int <rep>5__37; // 0x188
	private int <conf0>5__38; // 0x18C
	private int <f0>5__39; // 0x190
	private int <res0>5__40; // 0x194
	private float <tipErr>5__41; // 0x198
	private int <it>5__42; // 0x19C
	private int <it>5__43; // 0x1A0
	private string <why>5__44; // 0x1A8
	[TupleElementNames(new[] { "name", "ads" })]
	private ValueTuple<string, bool>[] <>7__wrap44; // 0x1B0
	[TupleElementNames(new[] { "name", "ads" })]
	private ValueTuple<string, bool> <h>5__46; // 0x1B8
	private Quaternion <rgWant>5__47; // 0x1C8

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
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar2;
		uint uVar3;
		int iVar4;
		System_String_o **ppSVar5;
		System_Text_StringBuilder_o *pSVar6;
		System_String_array *pSVar7;
		byte bVar8;
		UnityEngine_Vector2_o UVar9;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		undefined7 uVar10;
		Il2CppType *handle;
		Wardraft_Combat_SelfHit_c *pWVar11;
		bool bVar12;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar13;
		Wardraft_Combat_PlayerCombatState_o *pWVar14;
		UnityEngine_Transform_o *pUVar15;
		Wardraft_Combat_Hitbox_array *pWVar16;
		System_Action_T1__T2__T3__o *__this_00;
		UnityEngine_Collider_o *c;
		Wardraft_Combat_PlayerHitboxes_o *__this_01;
		Wardraft_Combat_CombatSettings_o *pWVar17;
		System_Type_o *pSVar18;
		System_Reflection_PropertyInfo_o *pSVar19;
		UnityEngine_GameObject_o *pUVar20;
		Wardraft_Weapons_MuzzleCheckSettings_o *settings;
		System_String_array *pSVar21;
		Il2CppObject *arg0;
		UnityEngine_Transform_o *pUVar22;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar23;
		Wardraft_Combat_CombatNetwork_o *pWVar24;
		Il2CppObject *pIVar25;
		System_String_o *pSVar26;
		Wardraft_Dev_PointBlankSelfTest_c *pWVar27;
		System_Object_array *pSVar28;
		long lVar29;
		Wardraft_Weapons_Gun_o *extraout_x1;
		Wardraft_Weapons_Gun_o *extraout_x1_00;
		Wardraft_Weapons_Gun_o *extraout_x1_01;
		Wardraft_Weapons_Gun_o *extraout_x1_02;
		Wardraft_Weapons_Gun_o *extraout_x1_03;
		Wardraft_Weapons_Gun_o *extraout_x1_04;
		Wardraft_Weapons_Gun_o *extraout_x1_05;
		Wardraft_Weapons_Gun_o *extraout_x1_06;
		Wardraft_Weapons_Gun_o *__;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_07;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_08;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_09;
		Wardraft_Weapons_Gun_o *extraout_x1_10;
		Wardraft_Weapons_Gun_o *extraout_x1_11;
		Wardraft_Weapons_Gun_o *___00;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar30;
		MethodInfo *in_x4;
		int iVar31;
		uint uVar32;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar33;
		System_String_o **ppSVar34;
		Wardraft_Weapons_GunData_o *pWVar35;
		System_Single_array *pSVar36;
		Wardraft_Player_VisibleHands_StaticFields *pWVar37;
		Wardraft_Combat_MuzzleBodyHit_StaticFields *pWVar38;
		Wardraft_Dev_PointBlankSelfTest___c__DisplayClass18_0_o *pWVar39;
		Wardraft_Interaction_HandGrabber_o *pWVar40;
		UnityEngine_Vector3_StaticFields *pUVar41;
		int iVar42;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar43;
		System_ValueTuple_string__bool__array *pSVar44;
		uint uVar45;
		System_Text_StringBuilder_o *pSVar46;
		Wardraft_Dev_PointBlankSelfTest_o *__this_02;
		Wardraft_Weapons_Revolver_o *pWVar47;
		Wardraft_Interaction_Grabbable_o *pWVar48;
		Wardraft_Weapons_Magazine_o *pWVar49;
		System_Reflection_PropertyInfo_o **ppSVar50;
		System_Action_Gun__o **ppSVar51;
		GorillaLocomotion_Player_o **ppGVar52;
		UnityEngine_GameObject_o **ppUVar53;
		UnityEngine_Transform_o **ppUVar54;
		Wardraft_Weapons_GunSlide_o *pWVar55;
		Wardraft_Dev_PointBlankSelfTest___c__DisplayClass18_1_o *pWVar56;
		Wardraft_Dev_PointBlankSelfTest___c__DisplayClass18_0_o **ppWVar57;
		Wardraft_Combat_CombatNetwork_o **ppWVar58;
		Wardraft_Combat_Hitbox_array **ppWVar59;
		UnityEngine_Transform_o *pUVar60;
		Wardraft_Combat_Hitbox_o *pWVar61;
		System_Text_StringBuilder_o *__this_03;
		Wardraft_Network_Items_ItemNetwork_o *pWVar62;
		UnityEngine_Object_o *pUVar63;
		System_Action_Gun__o *pSVar64;
		GorillaLocomotion_Player_o *pGVar65;
		Wardraft_Weapons_FireSelector_o *pWVar66;
		Wardraft_Weapons_GunRecoil_o *pWVar67;
		Wardraft_Combat_PlayerCombatState_o **ppWVar68;
		System_String_o *pSVar69;
		System_String_array *values;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar70;
		Wardraft_Weapons_Gun_o *pWVar71;
		System_Action_ShotInfo__o *__this_04;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar72;
		Wardraft_Network_Items_NetworkedGun_o *pWVar73;
		Wardraft_Weapons_MagazineWell_o *pWVar74;
		Wardraft_Network_Items_ItemPrefabLibrary_o **ppWVar75;
		System_String_o *pSVar76;
		undefined4 uVar77;
		undefined4 uVar78;
		undefined4 uVar79;
		undefined4 uVar80;
		float fVar81;
		undefined8 uVar82;
		undefined4 uVar86;
		undefined4 uVar87;
		undefined8 uVar83;
		undefined4 uVar88;
		undefined8 uVar84;
		undefined4 uVar89;
		undefined8 uVar85;
		undefined4 uVar90;
		undefined4 uVar91;
		float fVar92;
		undefined4 uVar93;
		undefined4 uVar94;
		undefined4 uVar95;
		undefined4 uVar96;
		ulong uVar97;
		undefined4 uVar98;
		undefined4 uVar99;
		undefined4 uVar100;
		float fVar101;
		undefined4 uVar102;
		undefined4 uVar103;
		undefined4 uVar104;
		undefined4 uVar105;
		undefined4 uVar106;
		undefined4 uVar107;
		undefined4 uVar108;
		undefined4 uVar109;
		float fVar110;
		float fVar111;
		undefined4 uVar113;
		undefined4 uVar114;
		undefined4 uVar115;
		undefined8 uVar112;
		undefined4 uVar116;
		undefined4 uVar117;
		float fVar118;
		float fVar119;
		undefined4 uVar120;
		undefined4 uVar121;
		undefined4 uVar122;
		float fVar123;
		undefined4 uVar124;
		undefined4 uVar125;
		undefined4 uVar126;
		undefined4 uVar127;
		undefined4 uVar128;
		undefined4 uVar129;
		undefined4 uVar130;
		undefined4 uVar131;
		undefined4 uVar132;
		undefined4 uVar134;
		undefined4 uVar135;
		undefined8 uVar133;
		undefined4 uVar136;
		undefined4 uVar137;
		undefined4 uVar138;
		undefined4 uVar139;
		undefined4 uVar140;
		undefined4 uVar141;
		undefined4 uVar142;
		undefined4 uVar143;
		undefined4 uVar144;
		undefined4 uVar145;
		float fVar146;
		undefined4 uVar147;
		undefined4 uVar148;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar149;
		UnityEngine_Vector3_o UVar150;
		UnityEngine_Vector3_o UVar151;
		UnityEngine_Vector3_o UVar152;
		UnityEngine_Quaternion_o UVar153;
		UnityEngine_Vector3_o point_01;
		System_String_o *pSStack_2a0;
		float fStack_290;
		float fStack_28c;
		float fStack_288;
		undefined1 auStack_284 [4];
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_280;
		undefined1 auStack_250 [12];
		float fStack_244;
		float fStack_240;
		float fStack_23c;
		bool bStack_238;
		undefined7 uStack_237;
		Wardraft_Interaction_HandGrabber_o *pWStack_230;
		int iStack_228;
		undefined4 uStack_224;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_220;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1f0;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_1c0;
		undefined8 uStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		UnityEngine_Transform_o *pUStack_190;
		byte abStack_184 [4];
		UnityEngine_Vector3_o UStack_180;
		UnityEngine_Vector3_o UStack_170;
		Wardraft_Combat_Hitbox_o *pWStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		int iStack_138;
		bool abStack_134 [4];
		UnityEngine_RaycastHit_o UStack_130;
		UnityEngine_Vector3_o UStack_100;
		UnityEngine_Vector3_o UStack_f0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_e0;
		int iStack_a4;

		iStack_a4 = 0;
		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		abStack_134[0] = false;
		iStack_138 = 0;
		uStack_140 = 0;
		UStack_170.z = 0.0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		UStack_180.z = 0.0;
		UStack_180.x = 0.0;
		UStack_180.y = 0.0;
		abStack_184[0] = 0;
		WStack_e0.exactPose = false;
		WStack_e0._25_7_ = 0;
		WStack_e0.chambered = false;
		WStack_e0._17_3_ = 0;
		WStack_e0.rounds = 0;
		WStack_e0.reserve = 0;
		WStack_e0._44_4_ = 0;
		WStack_e0.grabWith = 0x0;
		WStack_e0.insertMag = 0x0;
		WStack_e0.holdStill = false;
		WStack_e0._1_3_ = 0;
		WStack_e0.tag = 0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		uStack_158 = 0;
		pWStack_160 = 0x0;
		uStack_148 = 0;
		uStack_150 = 0;
		pUStack_190 = 0x0;
		if (0x1d < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		pUVar1 = &this._centre_5__32;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar39 =  func_0x02600c80(Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0_TypeInfo);
			System_Object.ctor(pWVar39);
			ppWVar57 = &this.__8__1;
			*ppWVar57 = pWVar39;
			func_0x026009b8(ppWVar57,pWVar39);
			if (*ppWVar57 != null) {
				(*ppWVar57).__4__this = this.__4__this;
				func_0x026009b8();
				if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PointBlankSelfTest._Running_k__BackingField = true;
				if (__this_02 != null) {
					__this_02.failures = 0;
					pSVar46 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
					System_Text_StringBuilder.ctor(pSVar46,"=== Point-blank self-test (every gun x head / chest / forearm x self / other x touching / inside) ===\n");
					__this_02.report = pSVar46;
					func_0x026009b8(&__this_02.report,pSVar46);
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar33 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
					this._keepSanity_5__2 = pWVar33.HitSanityChecks;
					pWVar33.HitSanityChecks = false;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar63 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
					bVar12 = UnityEngine_Object.op_Inequality(pUVar63,null);
					if (bVar12) {
						if (pUVar63 == null) break;
						UnityEngine_Behaviour.set_enabled(pUVar63,false);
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
			}
			break;
		case 1:
			this.__1__state = -1;
			pWVar39 = this.__8__1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar39 == null) break;
			ppWVar58 = &pWVar39.core;
			*ppWVar58 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar58);
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			ppWVar68 = &this._me_5__3;
			*ppWVar68 = pWVar14;
			func_0x026009b8(ppWVar68,pWVar14);
			ppWVar72 = &this._net_5__4;
			*ppWVar72 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar72);
			pWVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			ppWVar75 = &this._lib_5__5;
			*ppWVar75 = pWVar13;
			func_0x026009b8(ppWVar75,pWVar13);
			pWVar39 = this.__8__1;
			if (pWVar39 == null) break;
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&this._left_5__6,&pWVar39.right);
			if (this.__8__1 == null) break;
			if (this.__8__1.core != null) {
				pWVar14 = *ppWVar68;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Equality(pWVar14,null);
				if ((!bVar12) && (*ppWVar72 != null)) {
					pWVar13 = *ppWVar75;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Equality(pWVar13,null);
					if (!bVar12) {
						pWVar40 = this._left_5__6;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar12 = UnityEngine_Object.op_Equality(pWVar40,null);
						if (!bVar12) {
							if (this.__8__1 == null) break;
							pWVar40 = this.__8__1.right;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar12 = UnityEngine_Object.op_Equality(pWVar40,null);
							if (!bVar12) {
								fVar81 = UnityEngine_Time.get_time();
								this._until_5__7 = fVar81 + 20.0;
								goto code_r0x02aced70;
							}
						}
					}
				}
			}
			if (__this_02 != null) {
				Wardraft_Dev_PointBlankSelfTest.Check(__this_02,false,"needs the spawned local player (+ hands)",in_x3);
		code_r0x02ad2530:
				bVar12 = this._keepSanity_5__2;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar12;
				if (__this_02 != null) {
					pSVar46 = __this_02.report;
					pSVar26 = "ALL PASSED";
					if (__this_02.failures != 0) {
						SStack_1c0._0_4_ = __this_02.failures;
						pIVar25 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
						pSVar26 = System_String.Format("{0} FAILED",pIVar25);
					}
					if (pSVar46 != null) {
						System_Text_StringBuilder.AppendLine(pSVar46,pSVar26);
						pSVar46 = __this_02.report;
						if (pSVar46 != null) {
							pSVar26 =  (*(pSVar46.klass.vtable)._3_ToString.methodPtr) (pSVar46,(pSVar46.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_PointBlankSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_PointBlankSelfTest._LastReport_k__BackingField = pSVar26;
							func_0x026009b8(Wardraft_Dev_PointBlankSelfTest_TypeInfo.static_fields,pSVar26);
							iVar31 = __this_02.failures;
							if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar27 = Wardraft_Dev_PointBlankSelfTest_TypeInfo;
							Wardraft_Dev_PointBlankSelfTest._Failures_k__BackingField = iVar31;
							if ((pWVar27._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar27 = Wardraft_Dev_PointBlankSelfTest_TypeInfo;
							}
							pSVar26 = pWVar27.static_fields._LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar26);
							if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_PointBlankSelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
		code_r0x02aced70:
			pWVar39 = this.__8__1;
			if ((pWVar39 == null) || (pWVar39.core == null)) break;
			if (pWVar39.core._LocalDead_k__BackingField != false) {
				fVar81 = UnityEngine_Time.get_time();
				if (fVar81 < this._until_5__7) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar31 = 2;
					goto code_r0x02ad20cc;
				}
				pWVar39 = this.__8__1;
				if (pWVar39 == null) break;
			}
			if (pWVar39.core == null) break;
			iVar31 = pWVar39.core._LocalHealth_k__BackingField;
			pWVar17 = Wardraft_Combat_CombatSettings.Get();
			if (pWVar17 == null) break;
			if (iVar31 < pWVar17.maxHealth) {
				if ((this.__8__1 != null) && (pWVar24 = this.__8__1.core, pWVar24 != null)) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar24,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar31 = 3;
					goto code_r0x02ad20cc;
				}
				break;
			}
			goto code_r0x02ad009c;
		case 3:
			this.__1__state = -1;
		code_r0x02ad009c:
			handle = Wardraft_Combat_CombatNetwork_var;
			pWVar39 = this.__8__1;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if ((pSVar18 != null) && (pSVar19 = System_Type.GetProperty(pSVar18,"LocalProtectedUntil"), pWVar39 != null)) {
				ppSVar50 = &pWVar39.protProp;
				*ppSVar50 = pSVar19;
				func_0x026009b8(ppSVar50,pSVar19);
				pWVar39 = this.__8__1;
				pSVar64 = func_0x02600c80(System_Action<Gun>_TypeInfo);
				pMVar30 = Method_Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0_<Test>b__1__;
				System_Action<object>.ctor(pSVar64,pWVar39, (longlong)Method_Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0_<Test>b__1__,null);
				ppSVar51 = &this._reProtect_5__8;
				*ppSVar51 = pSVar64;
				func_0x026009b8(ppSVar51,pSVar64);
				pSVar64 = *ppSVar51;
				if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Weapons_Gun.add_LocalShotFired(pSVar64);
				if (this.__8__1 != null) {
					Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Protect_0(this.__8__1,__,pMVar30);
					if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar37 = Wardraft_Player_VisibleHands_TypeInfo.static_fields;
					this._keepVisible_5__9 = pWVar37.Enabled;
					pWVar37.Enabled = false;
					ppGVar52 = &this._loco_5__10;
					*ppGVar52 = GorillaLocomotion_Player._instance;
					func_0x026009b8(ppGVar52);
					pGVar65 = *ppGVar52;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Inequality(pGVar65,null);
					if (bVar12) {
						pGVar65 = *ppGVar52;
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar65,true);
					}
					pUVar20 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar20,"PointBlank_Other");
					ppUVar53 = &this._holder_5__11;
					*ppUVar53 = pUVar20;
					func_0x026009b8(ppUVar53,pUVar20);
					if (*ppUVar53 != null) {
						UnityEngine_GameObject.SetActive(*ppUVar53,false);
						pIVar25 = UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
						if (*ppUVar53 != null) {
							pUVar22 = UnityEngine_GameObject.get_transform(*ppUVar53);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							pUVar20 =  UnityEngine_Object.Instantiate<object>(pIVar25,pUVar22,  Method_UnityEngine_Object_Instantiate<GameObject>__);
							ppUVar53 = &this._remote_5__12;
							*ppUVar53 = pUVar20;
							func_0x026009b8(ppUVar53,pUVar20);
							if (*ppUVar53 != null) {
								pMVar30 = Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__;
								pSVar28 = UnityEngine_GameObject.GetComponentsInChildren<object>(*ppUVar53,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__);
								iStack_a4 = 0;
								if (pSVar28 != null) {
									uVar45 = (uint)pSVar28.Length;
									pWVar40 = extraout_x1_07;
									if (0 < (int)uVar45) {
										lVar29 = 0;
										do {
											if (uVar45 <= (uint)lVar29) goto code_r0x02ad34c0;
											pUVar63 = pSVar28[lVar29];
											if ((pUVar63 == null) || (pSVar18 = System_Object.GetType(pUVar63), pSVar18 == null)) goto code_r0x02ad34bc;
											pSVar26 =  (*(pSVar18.klass.vtable)._7_unknown.methodPtr) (pSVar18,(pSVar18.klass.vtable)._7_unknown.method);
											pMVar30 = 0x0;
											bVar12 = System_String.op_Equality(pSVar26,"NetworkedPlayer");
											if (bVar12) {
		code_r0x02ad0410:
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Object.DestroyImmediate(pUVar63);
												pWVar40 = extraout_x1_09;
											}
											else {
												pMVar30 = 0x0;
												bVar12 = System_String.op_Equality(pSVar26,"VoiceNetworkObject");
												if (bVar12) goto code_r0x02ad0410;
												pMVar30 = 0x0;
												bVar12 = System_String.op_Equality(pSVar26,"PhotonVRPlayerName");
												if (bVar12) goto code_r0x02ad0410;
												pMVar30 = 0x0;
												bVar12 = System_String.op_Equality(pSVar26,"Speaker");
												if (bVar12) goto code_r0x02ad0410;
												pMVar30 = 0x0;
												bVar12 = System_String.op_Equality(pSVar26,"VoiceSpeakerSetup");
												if (bVar12) goto code_r0x02ad0410;
												pMVar30 = 0x0;
												bVar12 = System_String.op_Equality(pSVar26,"PhotonVRPlayerBody");
												pWVar40 = extraout_x1_08;
												if (bVar12) goto code_r0x02ad0410;
											}
											lVar29 = lVar29 + 1;
											iStack_a4 = (int)lVar29;
											uVar45 = (uint)pSVar28.Length;
										} while (iStack_a4 < (int)uVar45);
									}
									pUVar22 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,pWVar40,pMVar30);
									ppUVar54 = &this._cam_5__13;
									*ppUVar54 = pUVar22;
									func_0x026009b8(ppUVar54,pUVar22);
									if (*ppUVar54 != null) {
										UVar149 = UnityEngine_Transform.get_forward(*ppUVar54);
										fVar101 = UVar149.z;
										fVar119 = UVar149.y;
										fVar81 = UVar149.x;
										pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar123 = (pUVar41.upVector).x;
										fVar118 = (pUVar41.upVector).y;
										fVar111 = (pUVar41.upVector).z;
										fVar92 = fVar111 * fVar111 + fVar123 * fVar123 + fVar118 * fVar118;
										if (UnityEngine_Mathf.Epsilon <= fVar92) {
											fVar110 = fVar101 * fVar111 + fVar81 * fVar123 + fVar119 * fVar118;
											fVar81 = fVar81 - (fVar123 * fVar110) / fVar92;
											fVar119 = fVar119 - (fVar118 * fVar110) / fVar92;
											fVar101 = fVar101 - (fVar111 * fVar110) / fVar92;
										}
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar111 = SQRT(fVar101 * fVar101 + fVar81 * fVar81 + fVar119 * fVar119);
										if (fVar111 <= 1e-05) {
											pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar81 = (pUVar41.zeroVector).x;
											fVar119 = (pUVar41.zeroVector).y;
											fVar101 = (pUVar41.zeroVector).z;
										}
										else {
											fVar81 = fVar81 / fVar111;
											fVar119 = fVar119 / fVar111;
											fVar101 = fVar101 / fVar111;
										}
										(this._fwd_5__14).x = fVar81;
										(this._fwd_5__14).y = fVar119;
										(this._fwd_5__14).z = fVar101;
										if (cRam0000000005e09137 == '\0') {
											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
											cRam0000000005e09137 = '\x01';
											fVar81 = (this._fwd_5__14).x;
											fVar119 = (this._fwd_5__14).y;
											fVar101 = (this._fwd_5__14).z;
										}
										pUVar22 = this._cam_5__13;
										pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar111 = (pUVar41.upVector).y;
										fVar118 = (pUVar41.upVector).z;
										fVar123 = (pUVar41.upVector).x;
										(this._rt_5__15).x = fVar111 * fVar101 - fVar118 * fVar119;
										(this._rt_5__15).y = fVar118 * fVar81 - fVar123 * fVar101;
										(this._rt_5__15).z = fVar123 * fVar119 - fVar111 * fVar81;
										if (pUVar22 != null) {
											UVar149 = UnityEngine_Transform.get_position(pUVar22);
											uVar93 = (this._fwd_5__14).x;
											uVar95 = (this._fwd_5__14).y;
											fVar81 = (this._fwd_5__14).z;
											pUVar20 = this._holder_5__11;
											(this._otherHead_5__16).x = UVar149.x + (float)uVar93 * 0.95;
											(this._otherHead_5__16).y = UVar149.y + (float)uVar95 * 0.95;
											(this._otherHead_5__16).z = UVar149.z + fVar81 * 0.95;
											if (pUVar20 != null) {
												UnityEngine_GameObject.SetActive(pUVar20,true);
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												this.__1__state = 4;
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
			break;
		case 4:
			this.__1__state = -1;
			if (this._remote_5__12 != null) {
				pWVar14 =  UnityEngine_GameObject.GetComponentInChildren<object>(this._remote_5__12,true,  Method_UnityEngine_GameObject_GetComponentInChildren<PlayerCombatState>__);
				ppWVar68 = &this._victim_5__17;
				*ppWVar68 = pWVar14;
				func_0x026009b8(ppWVar68,pWVar14);
				if ((this.__8__1 != null) && (*ppWVar68 != null)) {
					Wardraft_Combat_PlayerCombatState.Init(*ppWVar68,this.__8__1.core,0x4d,false);
					if ((this.__8__1 != null) && (pWVar24 = this.__8__1.core, pWVar24 != null)) {
						Wardraft_Combat_CombatNetwork.Register(pWVar24,this._victim_5__17);
						if ((this._remote_5__12 != null) && (pUVar22 = UnityEngine_GameObject.get_transform(this._remote_5__12), pUVar22 != null)) {
							pUVar22 = UnityEngine_Transform.Find(pUVar22,"Head");
							if ((this._remote_5__12 != null) && (pUVar60 = UnityEngine_GameObject.get_transform(this._remote_5__12), pUVar60 != null)) {
								pUVar60 = UnityEngine_Transform.Find(pUVar60,"LeftHand");
								if ((this._remote_5__12 != null) && (pUVar15 = UnityEngine_GameObject.get_transform(this._remote_5__12), pUVar15 != null)) {
									pUVar15 = UnityEngine_Transform.Find(pUVar15,"RightHand");
									fVar81 = (this._fwd_5__14).x;
									fVar119 = (this._fwd_5__14).y;
									fVar101 = (this._fwd_5__14).z;
									UVar149 = this._otherHead_5__16;
									forward.y = -fVar119;
									forward.x = -fVar81;
									forward.z = -fVar101;
									UVar153 = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
									if (pUVar22 != null) {
										UnityEngine_Transform.SetPositionAndRotation(pUVar22,UVar149,UVar153);
										uVar129 = (this._otherHead_5__16).x;
										uVar134 = (this._otherHead_5__16).y;
										fVar119 = (this._otherHead_5__16).z;
										uVar144 = (this._fwd_5__14).x;
										uVar145 = (this._fwd_5__14).y;
										fVar101 = (this._fwd_5__14).z;
										uVar122 = (this._rt_5__15).x;
										uVar126 = (this._rt_5__15).y;
										fVar81 = (this._rt_5__15).z;
										if (pUVar60 != null) {
											uVar82 = NEON_fmov(0xbe800000,4);
											pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar98 = (pUVar41.upVector).x;
											uVar102 = (pUVar41.upVector).y;
											value.x = (float)uVar129 + (float)uVar144 * -0.3 + (float)uVar122 * (float)uVar82 + (float)uVar98 * -0.2;
											value.z = fVar119 + fVar101 * -0.3 + fVar81 * -0.25 + (pUVar41.upVector).z * -0.2;
											value.y = (float)uVar134 + (float)uVar145 * -0.3 + (float)uVar126 * (float)((ulong)uVar82 >> 0x20) + (float)uVar102 * -0.2;
											UnityEngine_Transform.set_position(pUVar60,value);
											uVar116 = (this._otherHead_5__16).x;
											uVar120 = (this._otherHead_5__16).y;
											fVar119 = (this._otherHead_5__16).z;
											uVar130 = (this._fwd_5__14).x;
											uVar135 = (this._fwd_5__14).y;
											fVar101 = (this._fwd_5__14).z;
											uVar138 = (this._rt_5__15).x;
											uVar141 = (this._rt_5__15).y;
											fVar81 = (this._rt_5__15).z;
											if (pUVar15 != null) {
												pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
												uVar99 = (pUVar41.upVector).x;
												uVar103 = (pUVar41.upVector).y;
												uVar82 = NEON_fmov(0x3e800000,4);
												value_00.z = fVar119 + fVar101 * -0.3 + fVar81 * 0.25 + (pUVar41.upVector).z * -0.2;
												value_00.x = (float)uVar116 + (float)uVar130 * -0.3 + (float)uVar138 * (float)uVar82 + (float)uVar99 * -0.2;
												value_00.y = (float)uVar120 + (float)uVar135 * -0.3 + (float)uVar141 * (float)((ulong)uVar82 >> 0x20) + (float)uVar103 * -0.2;
												UnityEngine_Transform.set_position(pUVar15,value_00);
												this.__2__current = 0x0;
												func_0x026009b8(&this.__2__current,0);
												iVar31 = 5;
												goto code_r0x02ad20cc;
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
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 6;
			goto code_r0x02ad20cc;
		case 6:
			this.__1__state = -1;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			if (this._remote_5__12 != null) {
				pWVar39 = this.__8__1;
				pWVar16 =  UnityEngine_GameObject.GetComponentsInChildren<object>(this._remote_5__12,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Hitbox>__);
				if (pWVar39 != null) {
					ppWVar59 = &pWVar39.boxes;
					*ppWVar59 = pWVar16;
					func_0x026009b8(ppWVar59,pWVar16);
					pWVar39 = this.__8__1;
					if (pWVar39 != null) {
						pWVar39.lastZone = 0;
						pWVar39.confirms = 0;
						__this_00 =  func_0x02600c80(System_Action<Vector3,_HitZone,_Gun>_TypeInfo);
						System_Action<Vector3,_ByteEnum,_object>.ctor(__this_00,pWVar39, (longlong) Method_Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0_<Test>b__3__, 0x0);
						this._onConf_5__18 = __this_00;
						func_0x026009b8(&this._onConf_5__18,__this_00);
						if ((this.__8__1 != null) && (pWVar24 = this.__8__1.core, pWVar24 != null)) {
							Wardraft_Combat_CombatNetwork.add_HitConfirmed(pWVar24,this._onConf_5__18);
							if (this._lib_5__5 != null) {
								this.__7__wrap18 = this._lib_5__5.items;
								func_0x026009b8(&this.__7__wrap18);
								uVar45 = 0;
								this.__7__wrap19 = 0;
								while (pWVar43 = this.__7__wrap18, pWVar43 != null) {
									uVar32 = (uint)pWVar43.Length;
									if ((int)uVar32 <= (int)uVar45) {
										this.__7__wrap18 = 0x0;
										func_0x026009b8(&this.__7__wrap18,0);
										if (this._remote_5__12 != null) {
											UnityEngine_GameObject.SetActive(this._remote_5__12,true);
											if ((this.__8__1 != null) && (pWVar24 = this.__8__1.core, pWVar24 != null)) {
												Wardraft_Combat_CombatNetwork.remove_HitConfirmed(pWVar24,this._onConf_5__18);
												if ((this.__8__1 != null) && (pWVar24 = this.__8__1.core, pWVar24 != null)) {
													Wardraft_Combat_CombatNetwork.Unregister(pWVar24,this._victim_5__17);
													pUVar63 = this._holder_5__11;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Object.Destroy(pUVar63);
													pSVar64 = this._reProtect_5__8;
													if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Weapons_Gun.remove_LocalShotFired(pSVar64);
													pWVar39 = this.__8__1;
													if (pWVar39 != null) {
														pSVar19 = pWVar39.protProp;
														pWVar24 = pWVar39.core;
														fStack_288 = -1.0;
														pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_288);
														if (pSVar19 != null) {
															System_Reflection_PropertyInfo.SetValue(pSVar19,pWVar24,pIVar25);
															if (this.__8__1 != null) {
																pWVar40 = this.__8__1.right;
																SStack_1c0._0_8_ = 0x0;
																SStack_1c0.value.trigger = 0.0;
																SStack_1c0.value.primary = false;
																SStack_1c0.value.secondary = false;
																SStack_1c0.value._10_2_ = 0;
																SStack_1c0.value.stick.x = 0.0;
																SStack_1c0.value.stick.y = 0.0;
																if (pWVar40 != null) {
																	(pWVar40._Simulated_k__BackingField).value.stick.x = 0.0;
																	(pWVar40._Simulated_k__BackingField).value.stick.y = 0.0;
																	(pWVar40._Simulated_k__BackingField).value.trigger = 0.0;
																	(pWVar40._Simulated_k__BackingField).value.primary = false;
																	(pWVar40._Simulated_k__BackingField).value.secondary = false;
																	*(undefined2 *) &(pWVar40._Simulated_k__BackingField).value.field_0xa = 0;
																	(pWVar40._Simulated_k__BackingField).hasValue = false;
																	*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = 0;
																	(pWVar40._Simulated_k__BackingField).value.grip = 0.0;
																	pWVar40 = this._left_5__6;
																	auStack_250._0_4_ = 0.0;
																	auStack_250._4_4_ = 0.0;
																	auStack_250._8_4_ = 0.0;
																	fStack_244 = 0.0;
																	fStack_240 = 0.0;
																	fStack_23c = 0.0;
																	if (pWVar40 != null) {
																		(pWVar40._Simulated_k__BackingField).value.stick.x = 0.0;
																		(pWVar40._Simulated_k__BackingField).value.stick.y = 0.0;
																		(pWVar40._Simulated_k__BackingField).value.trigger = 0.0;
																		(pWVar40._Simulated_k__BackingField).value.primary = false;
																		(pWVar40._Simulated_k__BackingField).value.secondary = false;
																		*(undefined2 *) &(pWVar40._Simulated_k__BackingField).value.field_0xa = 0;
																		(pWVar40._Simulated_k__BackingField).hasValue = false;
																		*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = 0;
																		(pWVar40._Simulated_k__BackingField).value.grip = 0.0;
																		bVar12 = this._keepVisible_5__9;
																		if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Player_VisibleHands.Enabled = bVar12;
																		bVar12 = UnityEngine_Object.op_Inequality(this._loco_5__10, 0x0);
																		if (bVar12) {
																			pGVar65 = this._loco_5__10;
																			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar65,false);
																		}
																		goto code_r0x02ad2530;
																	}
																}
															}
														}
													}
												}
											}
										}
										break;
									}
									if (uVar32 <= uVar45) goto code_r0x02ad34c0;
									pWVar70 = pWVar43[(int)uVar45];
									if (pWVar70 != null) {
										pUVar63 = pWVar70.prefab;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar12 = UnityEngine_Object.op_Equality(pUVar63,null);
										if (!bVar12) {
											if (pWVar70.prefab == null) break;
											pUVar63 =  UnityEngine_GameObject.GetComponent<object>(pWVar70.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar12 = UnityEngine_Object.op_Equality(pUVar63,null);
											if (!bVar12) {
												this._key_5__21 = pWVar70.key;
												func_0x026009b8(&this._key_5__21);
												pWVar40 = this._left_5__6;
												if (pWVar40 == null) break;
												if (pWVar40._Held_k__BackingField != null) {
													Wardraft_Interaction_HandGrabber.DropHeld(pWVar40);
												}
												if ((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) break;
												if (pWVar40._Held_k__BackingField != null) {
													Wardraft_Interaction_HandGrabber.DropHeld(pWVar40);
												}
												pWVar40 = this._left_5__6;
												auStack_250._0_4_ = 0.0;
												auStack_250._4_4_ = 0.0;
												auStack_250._8_4_ = 0.0;
												fStack_244 = 0.0;
												fStack_240 = 0.0;
												fStack_23c = 0.0;
												SStack_1c0._0_8_ = 0x0;
												SStack_1c0.value.trigger = 0.0;
												SStack_1c0.value.primary = false;
												SStack_1c0.value.secondary = false;
												SStack_1c0.value._10_2_ = 0;
												SStack_1c0.value.stick = (UnityEngine_Vector2_o) ((ulong)SStack_1c0.value.stick & 0xffffffff00000000);
												System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_250, &SStack_1c0,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
												if (pWVar40 == null) break;
												UVar9.y = fStack_23c;
												UVar9.x = fStack_240;
												(pWVar40._Simulated_k__BackingField).value.stick = UVar9;
												(pWVar40._Simulated_k__BackingField).value.trigger = (float)auStack_250._8_4_;
												(pWVar40._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_244,0);
												(pWVar40._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_244 >> 8);
												*(short *)&(pWVar40._Simulated_k__BackingField).value.field_0xa = (short)((uint)fStack_244 >> 0x10);
												(pWVar40._Simulated_k__BackingField).hasValue = (bool)(char)auStack_250._0_4_;
												*(int3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = SUB43(auStack_250._0_4_,1);
												(pWVar40._Simulated_k__BackingField).value.grip = (float)auStack_250._4_4_;
												if ((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) break;
												pWVar62 = this._net_5__4;
												pSVar26 = this._key_5__21;
												pUVar22 = UnityEngine_Component.get_transform(pWVar40);
												if (pUVar22 == null) break;
												UVar149 = UnityEngine_Transform.get_position(pUVar22);
												if (((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) || (pUVar22 = UnityEngine_Component.get_transform(pWVar40), pUVar22 == null)) break;
												UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
												WStack_e0.chambered = false;
												WStack_e0._17_3_ = 0;
												WStack_e0.rounds = 0;
												WStack_e0.reserve = 0;
												WStack_e0._44_4_ = 0;
												WStack_e0.grabWith = 0x0;
												WStack_e0.insertMag = 0x0;
												WStack_e0.holdStill = false;
												WStack_e0._1_3_ = 0;
												WStack_e0.tag = 0;
												WStack_e0.exactPose = true;
												WStack_e0._25_7_ = 0;
												SStack_1c0.value.trigger = 0.0;
												SStack_1c0.value.primary = false;
												SStack_1c0.value.secondary = false;
												SStack_1c0.value._10_2_ = 0;
												SStack_1c0._0_8_ = 0x0;
												uStack_1a8 = 1;
												SStack_1c0.value.stick.x = 0.0;
												SStack_1c0.value.stick.y = 0.0;
												uStack_198 = 0;
												uStack_1a0 = 0;
												if (pWVar62 == null) break;
												WStack_1f0.insertMag = 0x0;
												WStack_1f0.holdStill = false;
												WStack_1f0._1_3_ = 0;
												WStack_1f0.tag = 0;
												WStack_1f0.exactPose = true;
												WStack_1f0._25_7_ = 0;
												WStack_1f0.chambered = false;
												WStack_1f0._17_3_ = 0;
												WStack_1f0.rounds = 0;
												WStack_1f0.reserve = 0;
												WStack_1f0._44_4_ = 0;
												WStack_1f0.grabWith = 0x0;
												pMVar30 = 0x0;
												pWVar23 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar62,pSVar26,UVar149,UVar153,&WStack_1f0);
												ppWVar2 = &this._g_5__22;
												this._g_5__22 = pWVar23;
												func_0x026009b8(ppWVar2,pWVar23);
												pWVar23 = this._g_5__22;
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar12 = UnityEngine_Object.op_Equality(pWVar23, 0x0);
												if (!bVar12) {
													if (*ppWVar2 == null) break;
													pWVar73 = (*ppWVar2)._Gun_k__BackingField;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar12 = UnityEngine_Object.op_Equality(pWVar73, 0x0);
													if (!bVar12) {
														if ((*ppWVar2 == null) || (pWVar73 = (*ppWVar2)._Gun_k__BackingField, pWVar73 == null)) break;
														pWVar56 = &this.__8__2;
														pWVar56.gun = pWVar73.gun;
														func_0x026009b8(pWVar56);
														pWVar71 = pWVar56.gun;
														if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pSVar26 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar71);
														if (pWVar56.gun == null) break;
														pWVar74 = pWVar56.gun.magazineWell;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar12 = UnityEngine_Object.op_Inequality(pWVar74, 0x0);
														if ((bVar12) && (bVar12 = System_String.IsNullOrEmpty(pSVar26), !bVar12)) {
															if (this._net_5__4 == null) break;
															Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__4,this._g_5__22);
															if ((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) break;
															pWVar62 = this._net_5__4;
															pUVar22 = UnityEngine_Component.get_transform(pWVar40);
															if (pUVar22 == null) break;
															UVar149 = UnityEngine_Transform.get_position(pUVar22);
															if (((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) || (pUVar22 = UnityEngine_Component.get_transform(pWVar40), pUVar22 == null)) break;
															UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
															WStack_e0.reserve = 0;
															WStack_e0._44_4_ = 0;
															WStack_e0.grabWith = 0x0;
															WStack_e0.exactPose = true;
															WStack_e0._25_7_ = 0;
															WStack_e0.insertMag = 0x0;
															WStack_e0.holdStill = false;
															WStack_e0._1_3_ = 0;
															WStack_e0.tag = 0;
															WStack_e0.chambered = false;
															WStack_e0._17_3_ = 0;
															WStack_e0.rounds = -1;
															SStack_1c0.value.trigger = 0.0;
															SStack_1c0.value.primary = false;
															SStack_1c0.value.secondary = false;
															SStack_1c0.value._10_2_ = 0;
															SStack_1c0._0_8_ = 0x0;
															uStack_1a8 = 1;
															SStack_1c0.value.stick.x = 0.0;
															SStack_1c0.value.stick.y = -NAN;
															uStack_198 = 0;
															uStack_1a0 = 0;
															if (pWVar62 == null) break;
															WStack_220.insertMag = 0x0;
															WStack_220.holdStill = false;
															WStack_220._1_3_ = 0;
															WStack_220.tag = 0;
															WStack_220.exactPose = true;
															WStack_220._25_7_ = 0;
															WStack_220.chambered = false;
															WStack_220._17_3_ = 0;
															WStack_220.rounds = -1;
															WStack_220.reserve = 0;
															WStack_220._44_4_ = 0;
															WStack_220.grabWith = 0x0;
															pWVar23 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar62,pSVar26,UVar149,UVar153,&WStack_220);
															if ((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) break;
															pWVar62 = this._net_5__4;
															pSVar26 = this._key_5__21;
															pUVar22 = UnityEngine_Component.get_transform(pWVar40);
															if (pUVar22 == null) break;
															UVar149 = UnityEngine_Transform.get_position(pUVar22);
															if (((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) || (pUVar22 = UnityEngine_Component.get_transform(pWVar40), pUVar22 == null)) break;
															UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
															WStack_e0.holdStill = false;
															WStack_e0._1_3_ = 0;
															WStack_e0.tag = 0;
															WStack_e0.chambered = false;
															WStack_e0._17_3_ = 0;
															WStack_e0.rounds = 0;
															WStack_e0.reserve = 0;
															WStack_e0._44_4_ = 0;
															WStack_e0.grabWith = 0x0;
															WStack_e0.exactPose = true;
															WStack_e0._25_7_ = 0;
															WStack_e0.insertMag = pWVar23;
															func_0x026009b8((ulong)&WStack_e0 | 8,pWVar23);
															uVar82 = WStack_e0._16_8_;
															WStack_e0.chambered = true;
															auStack_250._8_4_ = SUB84(WStack_e0.insertMag,0);
															fStack_244 = (float)((ulong)WStack_e0.insertMag >> 0x20);
															auStack_250._0_4_ = WStack_e0._0_4_;
															auStack_250._4_4_ = WStack_e0.tag;
															bStack_238 = WStack_e0.exactPose;
															uStack_237 = WStack_e0._25_7_;
															fStack_240 = WStack_e0._16_4_;
															fStack_23c = SUB84(uVar82,4);
															iStack_228 = WStack_e0.reserve;
															uStack_224 = WStack_e0._44_4_;
															pWStack_230 = WStack_e0.grabWith;
															if (pWVar62 == null) break;
															WStack_280.insertMag = WStack_e0.insertMag;
															WStack_280.holdStill = WStack_e0.holdStill;
															WStack_280._1_3_ = WStack_e0._1_3_;
															WStack_280.tag = WStack_e0.tag;
															WStack_280.rounds = (int)fStack_23c;
															WStack_280._16_4_ = fStack_240;
															WStack_280.exactPose = WStack_e0.exactPose;
															WStack_280._25_7_ = WStack_e0._25_7_;
															WStack_280.reserve = WStack_e0.reserve;
															WStack_280._44_4_ = WStack_e0._44_4_;
															WStack_280.grabWith = WStack_e0.grabWith;
															pWVar23 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar62,pSVar26,UVar149,UVar153,&WStack_280);
															*ppWVar2 = pWVar23;
															func_0x026009b8(ppWVar2,pWVar23);
															if ((*ppWVar2 == null) || (pWVar73 = (*ppWVar2)._Gun_k__BackingField, pWVar73 == null)) break;
															pWVar56.gun = pWVar73.gun;
															func_0x026009b8(pWVar56);
														}
														if (((this.__8__1 == null) || (*ppWVar2 == null)) || (pWVar40 = this.__8__1.right, pWVar40 == null)) break;
														Wardraft_Interaction_HandGrabber.ForceGrab(pWVar40, (*ppWVar2)._Grabbable_k__BackingField);
														if (this.__8__1 == null) break;
														pWVar40 = this.__8__1.right;
														SStack_1c0._0_8_ = 0x0;
														SStack_1c0.value.trigger = 0.0;
														SStack_1c0.value.primary = false;
														SStack_1c0.value.secondary = false;
														SStack_1c0.value._10_2_ = 0;
														SStack_1c0.value.stick.x = 0.0;
														SStack_1c0.value.stick.y = 0.0;
														auStack_250._0_4_ = 1.0;
														fStack_244 = 0.0;
														fStack_240 = 0.0;
														auStack_250._4_4_ = 0.0;
														auStack_250._8_4_ = 0.0;
														System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1c0,  auStack_250,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
														if (pWVar40 == null) break;
														(pWVar40._Simulated_k__BackingField).value.stick = SStack_1c0.value.stick;
														(pWVar40._Simulated_k__BackingField).value.trigger = SStack_1c0.value.trigger;
														(pWVar40._Simulated_k__BackingField).value.primary = SStack_1c0.value.primary;
														(pWVar40._Simulated_k__BackingField).value.secondary = SStack_1c0.value.secondary;
														*(undefined2 *)&(pWVar40._Simulated_k__BackingField).value.field_0xa = SStack_1c0.value._10_2_;
														(pWVar40._Simulated_k__BackingField).hasValue = SStack_1c0.hasValue;
														*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = SStack_1c0._1_3_;
														(pWVar40._Simulated_k__BackingField).value.grip = SStack_1c0.value.grip;
														if (pWVar56.gun == null) break;
														pWVar66 = pWVar56.gun.selector;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar12 = UnityEngine_Object.op_Inequality(pWVar66, 0x0);
														if (bVar12) {
															if ((pWVar56.gun == null) || (pWVar66 = pWVar56.gun.selector, pWVar66 == null)) break;
															bVar12 = Wardraft_Weapons_FireSelector.get_IsSafe(pWVar66);
															if (bVar12) {
																if ((pWVar56.gun == null) || (pWVar66 = pWVar56.gun.selector, pWVar66 == null)) break;
																Wardraft_Weapons_FireSelector.TrySetMode(pWVar66,1);
															}
														}
														if (pWVar56.gun == null) break;
														pWVar67 = pWVar56.gun.recoil;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar12 = UnityEngine_Object.op_Inequality(pWVar67, 0x0);
														if (bVar12) {
															if ((pWVar56.gun == null) || (pWVar67 = pWVar56.gun.recoil, pWVar67 == null)) break;
															UnityEngine_Behaviour.set_enabled(pWVar67,false);
														}
														pWVar39 = this.__8__1;
														if (pWVar39 != null) {
															__this_04 = pWVar39.__9__4;
															if (__this_04 == null) {
																__this_04 =  func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
																System_Action<ShotInfo>.ctor(__this_04,pWVar39, (longlong) Method_Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0_<Test>b__4__,null);
																pWVar39.__9__4 = __this_04;
																func_0x026009b8(&pWVar39.__9__4,__this_04);
															}
															this._onFired_5__23 = __this_04;
															func_0x026009b8(&this._onFired_5__23,__this_04);
															pWVar71 = (this.__8__2).gun;
															if (pWVar71 != null) {
																Wardraft_Weapons_Gun.add_Fired(pWVar71,this._onFired_5__23);
																pIVar25 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																UnityEngine_WaitForSeconds.ctor(pIVar25,0.4);
																this.__2__current = pIVar25;
																func_0x026009b8(&this.__2__current,pIVar25);
																iVar31 = 7;
																goto code_r0x02ad20cc;
															}
														}
														break;
													}
												}
												pSVar26 = System_String.Concat(this._key_5__21,": spawn");
												if (__this_02 == null) break;
												Wardraft_Dev_PointBlankSelfTest.Check(__this_02,false,pSVar26,pMVar30);
											}
										}
									}
		code_r0x02ad237c:
									uVar45 = this.__7__wrap19 + 1;
									this.__7__wrap19 = uVar45;
								}
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) || (pUVar22 = UnityEngine_Component.get_transform(pWVar40), pUVar22 == null)) break;
			UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
			UVar153 = UnityEngine_Quaternion.Inverse(UVar153);
			fVar111 = UVar153.w;
			fVar101 = UVar153.z;
			fVar119 = UVar153.y;
			fVar81 = UVar153.x;
			pWVar71 = (this.__8__2).gun;
			if ((pWVar71 == null) || (pUVar22 = UnityEngine_Component.get_transform(pWVar71), pUVar22 == null)) break;
			UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
			fVar110 = UVar153.w;
			fVar92 = UVar153.z;
			fVar123 = UVar153.y;
			fVar118 = UVar153.x;
			pWVar39 = this.__8__1;
			(this.__8__2).qRel.x = (fVar119 * fVar92 + fVar111 * fVar118 + fVar81 * fVar110) - fVar101 * fVar123;
			(this.__8__2).qRel.y = (fVar101 * fVar118 + fVar111 * fVar123 + fVar119 * fVar110) - fVar81 * fVar92;
			(this.__8__2).qRel.z = (fVar81 * fVar123 + fVar111 * fVar92 + fVar101 * fVar110) - fVar119 * fVar118;
			(this.__8__2).qRel.w = ((fVar111 * fVar110 - fVar81 * fVar118) - fVar119 * fVar123) - fVar101 * fVar92;
			if ((pWVar39 == null) || (pWVar40 = pWVar39.right, pWVar40 == null)) break;
			pUVar22 = UnityEngine_Component.get_transform(pWVar40);
			pWVar71 = (this.__8__2).gun;
			if (((pWVar71 == null) || (pUVar60 = UnityEngine_Component.get_transform(pWVar71), pUVar60 == null)) || (UVar149 = UnityEngine_Transform.get_position(pUVar60), pUVar22 == null)) break;
			UVar149 = UnityEngine_Transform.InverseTransformPoint(pUVar22,UVar149);
			pWVar71 = (this.__8__2).gun;
			(this.__8__2).pRel.x = UVar149.x;
			(this.__8__2).pRel.y = UVar149.y;
			(this.__8__2).pRel.z = UVar149.z;
			if (pWVar71 == null) break;
			pUVar22 = UnityEngine_Component.get_transform(pWVar71);
			pWVar71 = (this.__8__2).gun;
			if ((pWVar71 == null) || (UVar149 = Wardraft_Weapons_Gun.get_BoreTip(pWVar71), pUVar22 == null)) break;
			UVar149 = UnityEngine_Transform.InverseTransformPoint(pUVar22,UVar149);
			pWVar71 = (this.__8__2).gun;
			(this.__8__2).boreLocal.x = UVar149.x;
			(this.__8__2).boreLocal.y = UVar149.y;
			(this.__8__2).boreLocal.z = UVar149.z;
			if (pWVar71 == null) break;
			pUVar22 = UnityEngine_Component.get_transform(pWVar71);
			pWVar71 = (this.__8__2).gun;
			if (((pWVar71 == null) || (pUVar60 = pWVar71.muzzle, pUVar60 == null)) || (UVar149 = UnityEngine_Transform.get_forward(pUVar60), pUVar22 == null)) break;
			UVar149 = UnityEngine_Transform.InverseTransformDirection(pUVar22,UVar149);
			(this.__8__2).fwdLocal.x = UVar149.x;
			(this.__8__2).fwdLocal.y = UVar149.y;
			(this.__8__2).fwdLocal.z = UVar149.z;
			pSVar46 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar46);
			this._sb_5__24 = pSVar46;
			func_0x026009b8(&this._sb_5__24,pSVar46);
			iVar31 = 0;
			this._ok_5__25 = 0;
			this._total_5__26 = 0;
			this._who_5__27 = 0;
			method = extraout_x1_00;
			while (iVar31 < 2) {
				this._ti_5__28 = 0;
				iVar42 = 0;
		code_r0x02ad2b9c:
				iVar31 = iVar42;
				if (iVar31 < 3) {
					this._inside_5__29 = 0;
					goto code_r0x02ad31c8;
				}
				iStack_a4 = this._who_5__27;
				iVar31 = iStack_a4 + 1;
				this._who_5__27 = iVar31;
			}
			iVar31 = this._ok_5__25;
			iVar42 = this._total_5__26;
			pSVar28 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar28 == null) break;
			pSVar26 = this._key_5__21;
			if ((pSVar26 != null) && (lVar29 = func_0x02600b70(pSVar26,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
			if ((int)pSVar28.Length == 0) goto code_r0x02ad34c0;
			pSVar28[0] = pSVar26;
			func_0x026009b8(pSVar28.m_Items,pSVar26);
			fStack_288 = (float)this._ok_5__25;
			pIVar25 = func_0x02600b74(int_TypeInfo,&fStack_288);
			if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
			if ((uint)pSVar28.Length < 2) goto code_r0x02ad34c0;
			pSVar28[1] = pIVar25;
			func_0x026009b8(pSVar28.m_Items + 1,pIVar25);
			fStack_28c = (float)this._total_5__26;
			pIVar25 = func_0x02600b74(int_TypeInfo,&fStack_28c);
			if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
			if ((uint)pSVar28.Length < 3) goto code_r0x02ad34c0;
			pSVar28[2] = pIVar25;
			func_0x026009b8(pSVar28.m_Items + 2,pIVar25);
			pSVar46 = this._sb_5__24;
			if ((pSVar46 != null) && (lVar29 = func_0x02600b70(pSVar46,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
			if ((uint)pSVar28.Length < 4) goto code_r0x02ad34c0;
			pSVar28[3] = pSVar46;
			func_0x026009b8(pSVar28.m_Items + 3,pSVar46);
			pSVar26 = System_String.Format("{0}: {1}/{2} point-blank shots hit the right part{3}",pSVar28);
			if (__this_02 == null) break;
			Wardraft_Dev_PointBlankSelfTest.Check(__this_02,iVar31 == iVar42,pSVar26,in_x3);
			this._who_5__27 = 0;
			this._why_5__44 = "";
			func_0x026009b8(&this._why_5__44);
			pSVar44 =  func_0x02600adc(System_ValueTuple<string,_bool>___TypeInfo,2);
			SStack_1c0._0_8_ = 0x0;
			SStack_1c0.value.trigger = 0.0;
			SStack_1c0.value.primary = false;
			SStack_1c0.value.secondary = false;
			SStack_1c0.value._10_2_ = 0;
			FUN_03ca7440(&SStack_1c0,"aiming down the sights",1,Method_System_ValueTuple<string,_bool>__ctor__);
			if (pSVar44 == null) break;
			if ((int)pSVar44.Length == 0) goto code_r0x02ad34c0;
			*(undefined8 *)&pSVar44[0].Item2 = SStack_1c0.value._4_8_;
			pSVar44[0].Item1 = SStack_1c0._0_8_;
			func_0x026009b8(pSVar44.m_Items,0);
			in_x2 = 0x0;
			auStack_250._0_4_ = 0.0;
			auStack_250._4_4_ = 0.0;
			auStack_250._8_4_ = 0.0;
			fStack_244 = 0.0;
			FUN_03ca7440(auStack_250,"hip",0,Method_System_ValueTuple<string,_bool>__ctor__);
			if ((uint)pSVar44.Length < 2) goto code_r0x02ad34c0;
			*(ulong *)&pSVar44[1].Item2 = CONCAT44(fStack_244,auStack_250._8_4_);
			pSVar44[1].Item1 = CONCAT44(auStack_250._4_4_,auStack_250._0_4_);
			func_0x026009b8(pSVar44.m_Items + 1,0);
			this.__7__wrap44 = pSVar44;
			func_0x026009b8(&this.__7__wrap44,pSVar44);
			uVar45 = 0;
			this._ti_5__28 = 0;
			goto code_r0x02ad2df4;
		case 8:
			this.__1__state = -1;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			goto code_r0x02ad1fb8;
		case 9:
			this.__1__state = -1;
			if (this._who_5__27 == 0) {
				if ((this._me_5__3 == null) || (__this_01 = this._me_5__3.hitboxes, __this_01 == null)) break;
				Wardraft_Combat_PlayerHitboxes.GetPart(__this_01,this._part_5__30,&UStack_f0,&UStack_100,&this._r_5__31);
				fVar81 = this._r_5__31;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar36 = Wardraft_Combat_MuzzleBodyHit.VisibleFraction;
				if (pSVar36 == null) break;
				if ((uint)pSVar36.Length <= (uint)this._part_5__30) goto code_r0x02ad34c0;
				this._r_5__31 = fVar81 * pSVar36[this._part_5__30];
			}
			else {
				if ((this.__8__1 == null) || (pWVar61 = Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Box_2(this.__8__1,this._part_5__30,in_x2), pWVar61 == null)) break;
				c =  UnityEngine_Component.GetComponent<object>(pWVar61, Method_UnityEngine_Component_GetComponent<Collider>__);
				if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PointBlankSelfTest.Shape(c,&UStack_f0,&UStack_100,&this._r_5__31,in_x4);
			}
			pUVar1.x = UStack_f0.x + (UStack_100.x - UStack_f0.x) * 0.5;
			pUVar1.y = UStack_f0.y + (UStack_100.y - UStack_f0.y) * 0.5;
			iVar31 = this._who_5__27;
			(this._centre_5__32).z = UStack_f0.z + (UStack_100.z - UStack_f0.z) * 0.5;
			if (iVar31 == 0) {
				uVar108 = (this._fwd_5__14).x;
				uVar114 = (this._fwd_5__14).y;
				fVar119 = (this._fwd_5__14).z;
				uVar78 = (this._rt_5__15).x;
				uVar87 = (this._rt_5__15).y;
				fVar81 = (this._rt_5__15).z;
				if (this._part_5__30 == 1) {
					fVar111 = -0.45;
					fVar101 = -0.45;
				}
				else {
					fVar111 = 0.35;
					fVar101 = 0.35;
				}
				fVar118 = (float)uVar108 + (float)uVar78 * fVar101;
				fVar101 = (float)uVar114 + (float)uVar87 * fVar101;
				fVar119 = fVar119 + fVar81 * fVar111;
			}
			else {
				uVar77 = (this._rt_5__15).x;
				uVar86 = (this._rt_5__15).y;
				fVar81 = (this._rt_5__15).z;
				uVar107 = (this._fwd_5__14).x;
				uVar113 = (this._fwd_5__14).y;
				fVar119 = (this._fwd_5__14).z;
				fVar118 = (float)uVar77 * 0.3 - (float)uVar107;
				fVar101 = (float)uVar86 * 0.3 - (float)uVar113;
				fVar119 = fVar81 * 0.3 - fVar119;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar81 = SQRT(fVar119 * fVar119 + fVar118 * fVar118 + fVar101 * fVar101);
			if (fVar81 <= 1e-05) {
				pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar83._0_4_ = (pUVar41.zeroVector).x;
				uVar83._4_4_ = (pUVar41.zeroVector).y;
				fVar119 = (pUVar41.zeroVector).z;
			}
			else {
				uVar83 = CONCAT44(fVar101 / fVar81,fVar118 / fVar81);
				fVar119 = fVar119 / fVar81;
			}
			iVar31 = this._part_5__30;
			(this._from_5__33).x = (float)(int)uVar83;
			(this._from_5__33).y = (float)(int)((ulong)uVar83 >> 0x20);
			(this._from_5__33).z = fVar119;
			if (iVar31 == 3) {
				if (this._who_5__27 == 0) {
					uVar79 = (this._rt_5__15).x;
					uVar88 = (this._rt_5__15).y;
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar81 = (this._rt_5__15).z;
					uVar100 = (pUVar41.upVector).x;
					uVar104 = (pUVar41.upVector).y;
					fVar119 = (pUVar41.upVector).z;
					fVar101 = (float)uVar100 * 0.55 + (float)uVar79 * 0.6;
					fVar111 = (float)uVar104 * 0.55 + (float)uVar88 * 0.6;
					fVar81 = fVar119 * 0.55 + fVar81 * 0.6;
				}
				else {
					uVar109 = (this._fwd_5__14).x;
					uVar115 = (this._fwd_5__14).y;
					fVar81 = (this._fwd_5__14).z;
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar90 = (pUVar41.upVector).x;
					uVar91 = (pUVar41.upVector).y;
					fVar119 = (pUVar41.upVector).z;
					fVar101 = (float)uVar90 * 0.35 - (float)uVar109 * 0.8;
					fVar111 = (float)uVar91 * 0.35 - (float)uVar115 * 0.8;
					fVar81 = fVar119 * 0.35 - fVar81 * 0.8;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar119 = SQRT(fVar81 * fVar81 + fVar101 * fVar101 + fVar111 * fVar111);
				if (fVar119 <= 1e-05) {
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar112._0_4_ = (pUVar41.zeroVector).x;
					uVar112._4_4_ = (pUVar41.zeroVector).y;
					fVar81 = (pUVar41.zeroVector).z;
				}
				else {
					uVar112 = CONCAT44(fVar111 / fVar119,fVar101 / fVar119);
					fVar81 = fVar81 / fVar119;
				}
				fVar101 = UStack_f0.z;
				uVar85 = UStack_f0._0_8_;
				fVar119 = UStack_100.z;
				uVar82 = UStack_100._0_8_;
				fVar111 = (float)uVar82 - (float)uVar85;
				fVar118 = SUB84(uVar82,4) - SUB84(uVar85,4);
				fVar119 = fVar119 - fVar101;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar101 = SQRT(fVar119 * fVar119 + fVar111 * fVar111 + fVar118 * fVar118);
				if (fVar101 <= 1e-05) {
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar133._0_4_ = (pUVar41.zeroVector).x;
					uVar133._4_4_ = (pUVar41.zeroVector).y;
					fVar119 = (pUVar41.zeroVector).z;
				}
				else {
					uVar133 = CONCAT44(fVar118 / fVar101,fVar111 / fVar101);
					fVar119 = fVar119 / fVar101;
				}
				fVar111 = (float)uVar133;
				fVar118 = (float)((ulong)uVar133 >> 0x20);
				fVar101 = fVar119 * fVar119 + fVar111 * fVar111 + fVar118 * fVar118;
				if (UnityEngine_Mathf.Epsilon <= fVar101) {
					fVar92 = (float)((ulong)uVar112 >> 0x20);
					fVar123 = fVar81 * fVar119 + (float)uVar112 * fVar111 + fVar92 * fVar118;
					uVar112 = CONCAT44(fVar92 - (fVar118 * fVar123) / fVar101, (float)uVar112 - (fVar111 * fVar123) / fVar101);
					fVar81 = fVar81 - (fVar119 * fVar123) / fVar101;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar101 = (float)uVar112;
				fVar111 = (float)((ulong)uVar112 >> 0x20);
				fVar119 = SQRT(fVar81 * fVar81 + fVar101 * fVar101 + fVar111 * fVar111);
				if (fVar119 <= 1e-05) {
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar84._0_4_ = (pUVar41.zeroVector).x;
					uVar84._4_4_ = (pUVar41.zeroVector).y;
					fVar81 = (pUVar41.zeroVector).z;
				}
				else {
					uVar84 = CONCAT44(fVar111 / fVar119,fVar101 / fVar119);
					fVar81 = fVar81 / fVar119;
				}
				(this._from_5__33).x = (float)(int)uVar84;
				(this._from_5__33).y = (float)(int)((ulong)uVar84 >> 0x20);
				(this._from_5__33).z = fVar81;
			}
			uVar80 = (this._from_5__33).x;
			uVar89 = (this._from_5__33).y;
			bVar12 = this._inside_5__29 != 1;
			fVar81 = this._r_5__31 * 0.4;
			if (bVar12) {
				fVar81 = this._r_5__31 + 0.003;
			}
			fVar119 = (this._from_5__33).z;
			this._dist_5__34 = fVar81;
			fVar101 = (this._centre_5__32).z;
			uVar117 = pUVar1.x;
			uVar121 = pUVar1.y;
			fVar118 = fVar101 + fVar119 * fVar81;
			fVar111 = (float)uVar117 + (float)uVar80 * fVar81;
			fVar81 = (float)uVar121 + (float)uVar89 * fVar81;
			(this._tipAt_5__35).x = fVar111;
			(this._tipAt_5__35).y = fVar81;
			(this._tipAt_5__35).z = fVar118;
			if (bVar12) {
				fVar111 = (float)uVar117 - fVar111;
				fVar81 = (float)uVar121 - fVar81;
				fVar101 = fVar101 - fVar118;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar119 = SQRT(fVar101 * fVar101 + fVar111 * fVar111 + fVar81 * fVar81);
				if (fVar119 <= 1e-05) {
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar97._0_4_ = (pUVar41.zeroVector).x;
					uVar97._4_4_ = (pUVar41.zeroVector).y;
					fVar119 = (pUVar41.zeroVector).z;
				}
				else {
					uVar97 = CONCAT44(fVar81 / fVar119,fVar111 / fVar119);
					fVar119 = fVar101 / fVar119;
				}
			}
			else {
				uVar97 = CONCAT44(-(float)uVar89,-(float)uVar80);
				fVar119 = -fVar119;
			}
			(this._aimDir_5__36).x = (float)(int)uVar97;
			(this._aimDir_5__36).y = (float)(int)(uVar97 >> 0x20);
			(this._aimDir_5__36).z = fVar119;
			fVar81 = (float)(uVar97 >> 0x20);
			iVar31 = 6;
			do {
				fVar111 = (this._tipAt_5__35).x;
				fVar101 = (this._tipAt_5__35).y;
				fVar118 = (this._tipAt_5__35).z;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar149.x = fVar111 - (float)uVar97 * 1.2;
				UVar149.y = fVar101 - fVar81 * 1.2;
				UVar149.z = fVar118 - fVar119 * 1.2;
				UVar150.x = fVar111 - (float)uVar97 * 0.02;
				UVar150.y = fVar101 - fVar81 * 0.02;
				UVar150.z = fVar118 - fVar119 * 0.02;
				bVar12 = UnityEngine_Physics.Linecast(UVar149,UVar150,1,1);
				if (!bVar12) break;
				UVar149 = this._from_5__33;
				UVar149 = UnityEngine_Vector3.Slerp(UVar149,UnityEngine_Vector3.upVector,0.18);
				fVar119 = UVar149.z;
				fVar81 = UVar149.y;
				fVar101 = UVar149.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar111 = SQRT(fVar119 * fVar119 + fVar101 * fVar101 + fVar81 * fVar81);
				if (fVar111 <= 1e-05) {
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar101 = (pUVar41.zeroVector).x;
					fVar81 = (pUVar41.zeroVector).y;
					fVar119 = (pUVar41.zeroVector).z;
				}
				else {
					fVar101 = fVar101 / fVar111;
					fVar81 = fVar81 / fVar111;
					fVar119 = fVar119 / fVar111;
				}
				fVar92 = this._dist_5__34;
				fVar111 = (this._centre_5__32).x;
				fVar118 = (this._centre_5__32).y;
				fVar123 = (this._centre_5__32).z;
				iVar42 = this._inside_5__29;
				fVar146 = fVar111 + fVar101 * fVar92;
				fVar110 = fVar118 + fVar81 * fVar92;
				fVar92 = fVar123 + fVar119 * fVar92;
				(this._from_5__33).x = fVar101;
				(this._from_5__33).y = fVar81;
				(this._from_5__33).z = fVar119;
				(this._tipAt_5__35).x = fVar146;
				(this._tipAt_5__35).y = fVar110;
				(this._tipAt_5__35).z = fVar92;
				if (iVar42 == 1) {
					uVar97 = (ulong)(uint)-fVar101;
					fVar81 = -fVar81;
					fVar119 = -fVar119;
				}
				else {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar111 = fVar111 - fVar146;
					fVar118 = fVar118 - fVar110;
					fVar123 = fVar123 - fVar92;
					fVar119 = SQRT(fVar123 * fVar123 + fVar111 * fVar111 + fVar118 * fVar118);
					if (fVar119 <= 1e-05) {
						pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar97 = (ulong)(uint)(pUVar41.zeroVector).x;
						fVar81 = (pUVar41.zeroVector).y;
						fVar119 = (pUVar41.zeroVector).z;
					}
					else {
						uVar97 = (ulong)(uint)(fVar111 / fVar119);
						fVar81 = fVar118 / fVar119;
						fVar119 = fVar123 / fVar119;
					}
				}
				iVar31 = iVar31 + -1;
				(this._aimDir_5__36).x = (float)uVar97;
				(this._aimDir_5__36).y = fVar81;
				(this._aimDir_5__36).z = fVar119;
			} while (iVar31 != 0);
			this._it_5__42 = 0;
			goto code_r0x02ad11f4;
		case 10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0xb;
			goto code_r0x02ad20cc;
		case 0xb:
			iStack_a4 = this._it_5__42;
			this.__1__state = -1;
			this._it_5__42 = iStack_a4 + 1;
			if (2 < iStack_a4 + 1) {
				iVar31 = 0;
				this._it_5__42 = 0;
		code_r0x02acfcc8:
				if (iVar31 < 8) {
					pUVar22 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
					if ((this._g_5__22 == null) || (pWVar48 = this._g_5__22._Grabbable_k__BackingField, pWVar48 == null)) break;
					pUVar60 = pWVar48.snapPoint;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Inequality(pUVar60,null);
					if (bVar12) {
						if ((this._g_5__22 == null) || (pWVar48 = this._g_5__22._Grabbable_k__BackingField, pWVar48 == null)) break;
						pUVar60 = pWVar48.snapPoint;
					}
					else {
						if ((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) break;
						pUVar60 = UnityEngine_Component.get_transform(pWVar40);
					}
					if (pUVar60 == null) break;
					UVar149 = UnityEngine_Transform.get_position(pUVar60);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Equality(pUVar22,null);
					if (!bVar12) {
						if (pUVar22 == null) break;
						UVar150 = UnityEngine_Transform.get_position(pUVar22);
						UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
						pWVar71 = (this.__8__2).gun;
						if (pWVar71 == null) break;
						UVar151 = Wardraft_Weapons_Gun.get_BoreTip(pWVar71);
						pWVar71 = (this.__8__2).gun;
						if (pWVar71 == null) break;
						UVar152 = Wardraft_Weapons_Gun.get_BoreTip(pWVar71);
						settings = Wardraft_Weapons_MuzzleCheckSettings.Get();
						if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_MuzzleCheck_TypeInfo);
						}
						bVar12 = Wardraft_Weapons_MuzzleCheck.Check(UVar150,UVar153,true,UVar149,UVar151,UVar152,settings,&UStack_130, abStack_134);
						if (!bVar12) {
							UVar149 = this._from_5__33;
							UVar149 = UnityEngine_Vector3.Slerp(UVar149,UnityEngine_Vector3.upVector,0.15);
							fVar101 = UVar149.z;
							fVar119 = UVar149.y;
							fVar81 = UVar149.x;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar111 = SQRT(fVar101 * fVar101 + fVar81 * fVar81 + fVar119 * fVar119);
							if (fVar111 <= 1e-05) {
								pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
								uVar82._0_4_ = (pUVar41.zeroVector).x;
								uVar82._4_4_ = (pUVar41.zeroVector).y;
								fVar101 = (pUVar41.zeroVector).z;
							}
							else {
								uVar82 = CONCAT44(fVar119 / fVar111,fVar81 / fVar111);
								fVar101 = fVar101 / fVar111;
							}
							(this._from_5__33).x = (float)(int)uVar82;
							(this._from_5__33).y = (float)(int)((ulong)uVar82 >> 0x20);
							(this._from_5__33).z = fVar101;
							fVar119 = this._dist_5__34;
							fVar111 = (this._centre_5__32).z;
							iVar31 = this._inside_5__29;
							uVar124 = pUVar1.x;
							uVar127 = pUVar1.y;
							fVar81 = (float)((ulong)uVar82 >> 0x20);
							fVar118 = (float)uVar124 + (float)uVar82 * fVar119;
							fVar123 = (float)uVar127 + fVar81 * fVar119;
							fVar119 = fVar111 + fVar101 * fVar119;
							(this._tipAt_5__35).x = fVar118;
							(this._tipAt_5__35).y = fVar123;
							(this._tipAt_5__35).z = fVar119;
							if (iVar31 == 1) {
								uVar85 = CONCAT44(-fVar81,-(float)uVar82);
								fVar101 = -fVar101;
							}
							else {
								fVar118 = (float)uVar124 - fVar118;
								fVar123 = (float)uVar127 - fVar123;
								fVar111 = fVar111 - fVar119;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar101 = SQRT(fVar111 * fVar111 + fVar118 * fVar118 + fVar123 * fVar123);
								if (fVar101 <= 1e-05) {
									pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar85._0_4_ = (pUVar41.zeroVector).x;
									uVar85._4_4_ = (pUVar41.zeroVector).y;
									fVar101 = (pUVar41.zeroVector).z;
								}
								else {
									uVar85 = CONCAT44(fVar123 / fVar101,fVar118 / fVar101);
									fVar101 = fVar111 / fVar101;
								}
							}
							(this._aimDir_5__36).x = (float)(int)uVar85;
							(this._aimDir_5__36).y = (float)(int)((ulong)uVar85 >> 0x20);
							(this._aimDir_5__36).z = fVar101;
							this._it_5__43 = 0;
							goto code_r0x02acf4f8;
						}
					}
				}
				pWVar71 = (this.__8__2).gun;
				if (pWVar71 != null) {
					pWVar47 = pWVar71.revolver;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Inequality(pWVar47,null);
					pWVar71 = (this.__8__2).gun;
					if (pWVar71 != null) {
						if (bVar12) {
							if (pWVar71.revolver == null) break;
							Wardraft_Weapons_Revolver.SetAll(pWVar71.revolver,1);
						}
						else {
							Wardraft_Weapons_Gun.DebugSetChambered(pWVar71,true);
						}
						pWVar71 = (this.__8__2).gun;
						if (pWVar71 != null) {
							pWVar74 = pWVar71.magazineWell;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar12 = UnityEngine_Object.op_Inequality(pWVar74,null);
							if (bVar12) {
								pWVar71 = (this.__8__2).gun;
								if ((pWVar71 == null) || (pWVar74 = pWVar71.magazineWell, pWVar74 == null)) break;
								pWVar49 = pWVar74._Current_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar12 = UnityEngine_Object.op_Inequality(pWVar49,null);
								if (bVar12) {
									pWVar71 = (this.__8__2).gun;
									if (((pWVar71 == null) || (pWVar74 = pWVar71.magazineWell, pWVar74 == null)) || (pWVar49 = pWVar74._Current_k__BackingField, pWVar49 == null)) break;
									Wardraft_Weapons_Magazine.SetRounds(pWVar49,pWVar49.capacity);
								}
							}
							pWVar71 = (this.__8__2).gun;
							if (pWVar71 != null) {
								pWVar55 = pWVar71.slide;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar12 = UnityEngine_Object.op_Inequality(pWVar55,null);
								if (bVar12) {
									pWVar71 = (this.__8__2).gun;
									if ((pWVar71 == null) || (pWVar55 = pWVar71.slide, pWVar55 == null)) break;
									if (pWVar55._IsLockedBack_k__BackingField != false) {
										Wardraft_Weapons_GunSlide.ReleaseLock(pWVar55);
									}
								}
								pWVar71 = (this.__8__2).gun;
								if ((pWVar71 != null) && (pWVar35 = pWVar71.data, pWVar35 != null)) {
									fVar81 = pWVar35.roundsPerMinute;
									if (fVar81 <= 1.0) {
										fVar81 = 1.0;
									}
									pIVar25 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar25,60.0 / fVar81 + 0.03);
									this.__2__current = pIVar25;
									func_0x026009b8(&this.__2__current,pIVar25);
									iVar31 = 0xe;
									goto code_r0x02ad20cc;
								}
							}
						}
					}
				}
				break;
			}
		code_r0x02ad11f4:
			if (this.__8__1 != null) {
				Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Place_5((this._tipAt_5__35).x,(this._tipAt_5__35).y,(this._tipAt_5__35).z, (this._aimDir_5__36).x,(this._aimDir_5__36).y,(this._aimDir_5__36).z, this.__8__1,&this.__8__2);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar31 = 10;
				goto code_r0x02ad20cc;
			}
			break;
		case 0xc:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0xd;
			goto code_r0x02ad20cc;
		case 0xd:
			iStack_a4 = this._it_5__43;
			this.__1__state = -1;
			this._it_5__43 = iStack_a4 + 1;
			if (1 < iStack_a4 + 1) {
				iStack_a4 = this._it_5__42;
				iVar31 = iStack_a4 + 1;
				this._it_5__42 = iVar31;
				goto code_r0x02acfcc8;
			}
		code_r0x02acf4f8:
			if (this.__8__1 != null) {
				Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Place_5((this._tipAt_5__35).x,(this._tipAt_5__35).y,(this._tipAt_5__35).z, (this._aimDir_5__36).x,(this._aimDir_5__36).y,(this._aimDir_5__36).z, this.__8__1,&this.__8__2);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar31 = 0xc;
				goto code_r0x02ad20cc;
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._rep_5__37 = Wardraft_Combat_SelfHit._Reported_k__BackingField;
			if ((this.__8__1 != null) && (this._conf0_5__38 = this.__8__1.confirms, __this_02 != null)) {
				this._f0_5__39 = __this_02.fired;
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar71 = (this.__8__2).gun;
				this._res0_5__40 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField;
				if (pWVar71 != null) {
					UVar149 = Wardraft_Weapons_Gun.get_BoreTip(pWVar71);
					fVar101 = (this._tipAt_5__35).x;
					fVar119 = (this._tipAt_5__35).y;
					fVar81 = (this._tipAt_5__35).z;
					fVar101 = UVar149.x - fVar101;
					fVar119 = UVar149.y - fVar119;
					fVar81 = UVar149.z - fVar81;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this._tipErr_5__41 = SQRT(fVar81 * fVar81 + fVar101 * fVar101 + fVar119 * fVar119) * 100.0;
					if (this.__8__1 != null) {
						pWVar40 = this.__8__1.right;
						SStack_1c0._0_8_ = 0x0;
						SStack_1c0.value.trigger = 0.0;
						SStack_1c0.value.primary = false;
						SStack_1c0.value.secondary = false;
						SStack_1c0.value._10_2_ = 0;
						SStack_1c0.value.stick.x = 0.0;
						SStack_1c0.value.stick.y = 0.0;
						uVar82 = NEON_fmov(0x3f800000,4);
						auStack_250._0_4_ = (undefined4)uVar82;
						auStack_250._4_4_ = (undefined4)((ulong)uVar82 >> 0x20);
						auStack_250._8_4_ = 0.0;
						fStack_244 = 0.0;
						fStack_240 = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1c0,auStack_250,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar40 != null) {
							(pWVar40._Simulated_k__BackingField).value.stick = SStack_1c0.value.stick;
							(pWVar40._Simulated_k__BackingField).value.trigger = SStack_1c0.value.trigger;
							(pWVar40._Simulated_k__BackingField).value.primary = SStack_1c0.value.primary;
							(pWVar40._Simulated_k__BackingField).value.secondary = SStack_1c0.value.secondary;
							*(undefined2 *)&(pWVar40._Simulated_k__BackingField).value.field_0xa = SStack_1c0.value._10_2_;
							(pWVar40._Simulated_k__BackingField).hasValue = SStack_1c0.hasValue;
							*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = SStack_1c0._1_3_;
							(pWVar40._Simulated_k__BackingField).value.grip = SStack_1c0.value.grip;
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar31 = 0xf;
							goto code_r0x02ad20cc;
						}
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				pWVar40 = this.__8__1.right;
				SStack_1c0._0_8_ = 0x0;
				SStack_1c0.value.trigger = 0.0;
				SStack_1c0.value.primary = false;
				SStack_1c0.value.secondary = false;
				SStack_1c0.value._10_2_ = 0;
				SStack_1c0.value.stick.x = 0.0;
				SStack_1c0.value.stick.y = 0.0;
				fStack_244 = 0.0;
				fStack_240 = 0.0;
				auStack_250._0_4_ = 1.0;
				auStack_250._4_4_ = 0.0;
				auStack_250._8_4_ = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1c0,auStack_250, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar40 != null) {
					(pWVar40._Simulated_k__BackingField).value.stick = SStack_1c0.value.stick;
					(pWVar40._Simulated_k__BackingField).value.trigger = SStack_1c0.value.trigger;
					(pWVar40._Simulated_k__BackingField).value.primary = SStack_1c0.value.primary;
					(pWVar40._Simulated_k__BackingField).value.secondary = SStack_1c0.value.secondary;
					*(undefined2 *)&(pWVar40._Simulated_k__BackingField).value.field_0xa = SStack_1c0.value._10_2_;
					(pWVar40._Simulated_k__BackingField).hasValue = SStack_1c0.hasValue;
					*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = SStack_1c0._1_3_;
					(pWVar40._Simulated_k__BackingField).value.grip = SStack_1c0.value.grip;
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar31 = 0x10;
					goto code_r0x02ad20cc;
				}
			}
			break;
		case 0x10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0x11;
			goto code_r0x02ad20cc;
		case 0x11:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0x12;
			goto code_r0x02ad20cc;
		case 0x12:
			this.__1__state = -1;
			pSVar26 = "nothing";
			if (this._who_5__27 == 0) {
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_03;
				}
				if (this._rep_5__37 < Wardraft_Combat_SelfHit._Reported_k__BackingField) {
					if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_04;
					}
					if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_06;
					}
					iStack_138 = Wardraft_Combat_SelfHit. _LastReportedPart_k__BackingField;
				}
				else {
					iStack_138 = -1;
				}
				pSVar26 = "nothing";
				if (this._part_5__30 == 0) {
					bVar12 = iStack_138 == 0;
		joined_r0x02ad123c:
					if (-1 < iStack_138) goto code_r0x02ad1368;
					iStack_a4 = this._total_5__26;
					this._total_5__26 = iStack_a4 + 1;
				}
				else {
					if (this._part_5__30 == 1) {
						bVar12 = iStack_138 == 1;
						goto joined_r0x02ad123c;
					}
					if (2 < iStack_138 - 2U) {
						bVar12 = false;
						goto joined_r0x02ad123c;
					}
					bVar12 = true;
		code_r0x02ad1368:
					pSVar26 = System_Int32.ToString((int)&iStack_138);
					ppSVar34 = &"own part ";
		code_r0x02ad137c:
					in_x2 = 0x0;
					pSVar26 = System_String.Concat(*ppSVar34,pSVar26);
					iStack_a4 = this._total_5__26;
					this._total_5__26 = iStack_a4 + 1;
					method = extraout_x1_10;
				}
				if (!bVar12) goto code_r0x02ad13b8;
				this._ok_5__25 = this._ok_5__25 + 1;
			}
			else {
				pWVar39 = this.__8__1;
				if (pWVar39 == null) break;
				if (this._conf0_5__38 < pWVar39.confirms) {
					bVar8 = pWVar39.lastZone;
					SStack_1c0._0_8_ = Wardraft_Combat_HitZone_TypeInfo;
					SStack_1c0.value.trigger = -NAN;
					SStack_1c0.value.primary = true;
					SStack_1c0.value.secondary = true;
					SStack_1c0.value._10_2_ = 0xffff;
					bVar12 = bVar8 == 1;
					if (this._part_5__30 != 0) {
						bVar12 = bVar8 == 0;
					}
					SStack_1c0.value.stick.x._0_1_ = bVar8;
					pSVar26 = System_Enum.ToString(&SStack_1c0);
					ppSVar34 = &"zone ";
					goto code_r0x02ad137c;
				}
				iStack_a4 = this._total_5__26;
				this._total_5__26 = iStack_a4 + 1;
		code_r0x02ad13b8:
				if (__this_02 == null) break;
				pUVar1 = &(__this_02.lastShot).origin;
				fVar118 = pUVar1.x;
				fVar123 = (__this_02.lastShot).origin.y;
				fVar111 = (__this_02.lastShot).origin.z;
				UVar149 = *pUVar1;
				fVar101 = (__this_02.lastShot).direction.x;
				fVar81 = (__this_02.lastShot).direction.y;
				fVar119 = (__this_02.lastShot).direction.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar92 = SQRT(fVar119 * fVar119 + fVar101 * fVar101 + fVar81 * fVar81);
				if (fVar92 <= 1e-05) {
					pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar101 = (pUVar41.zeroVector).x;
					fVar81 = (pUVar41.zeroVector).y;
					fVar119 = (pUVar41.zeroVector).z;
				}
				else {
					fVar101 = fVar101 / fVar92;
					fVar81 = fVar81 / fVar92;
					fVar119 = fVar119 / fVar92;
				}
				UVar150 = this._centre_5__32;
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar151.y = fVar123 + fVar81 + fVar81;
				UVar151.x = fVar118 + fVar101 + fVar101;
				UVar151.z = fVar111 + fVar119 + fVar119;
				fVar81 = Wardraft_Combat_SelfHit.DistancePointSegment(UVar150,UVar149,UVar151);
				pSVar46 = this._sb_5__24;
				pSVar21 = func_0x02600adc(string___TypeInfo,5);
				pSVar28 = func_0x02600adc(object___TypeInfo,5);
				pSVar69 = " [{0} {1} {2}: {3}, tip off by {4:F1} cm, ";
				ppSVar34 = &"self";
				if (this._who_5__27 != 0) {
					ppSVar34 = &"other";
				}
				if (pSVar28 == null) break;
				pSVar76 = *ppSVar34;
				if ((pSVar76 != null) && (lVar29 = func_0x02600b70(pSVar76,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) {
		code_r0x02ad34c4:
					uVar82 = func_0x02600cac();
					FUN_02600b5c(uVar82,0);
				}
				if ((int)pSVar28.Length == 0) goto code_r0x02ad34c0;
				pSVar28[0] = pSVar76;
				func_0x026009b8(pSVar28.m_Items,pSVar76);
				ppSVar34 = &"chest";
				if (this._part_5__30 != 1) {
					ppSVar34 = &"forearm";
				}
				ppSVar5 = &"head";
				if (this._part_5__30 != 0) {
					ppSVar5 = ppSVar34;
				}
				pSVar76 = *ppSVar5;
				if ((pSVar76 != null) && (lVar29 = func_0x02600b70(pSVar76,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 2) goto code_r0x02ad34c0;
				pSVar28[1] = pSVar76;
				func_0x026009b8(pSVar28.m_Items + 1,pSVar76);
				ppSVar34 = &"inside";
				if (this._inside_5__29 != 1) {
					ppSVar34 = &"touching";
				}
				pSVar76 = *ppSVar34;
				if ((pSVar76 != null) && (lVar29 = func_0x02600b70(pSVar76,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 3) goto code_r0x02ad34c0;
				pSVar28[2] = pSVar76;
				func_0x026009b8(pSVar28.m_Items + 2,pSVar76);
				if ((pSVar26 != null) && (lVar29 = func_0x02600b70(pSVar26,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 4) goto code_r0x02ad34c0;
				pSVar28[3] = pSVar26;
				func_0x026009b8(pSVar28.m_Items + 3,pSVar26);
				SStack_1c0._0_4_ = this._tipErr_5__41;
				pIVar25 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
				if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 5) goto code_r0x02ad34c0;
				pSVar28[4] = pIVar25;
				func_0x026009b8(pSVar28.m_Items + 4,pIVar25);
				pSVar26 = System_String.Format(pSVar69,pSVar28);
				if (pSVar21 == null) break;
				if ((int)pSVar21.Length == 0) goto code_r0x02ad34c0;
				pSVar21[0] = pSVar26;
				func_0x026009b8();
				pSVar28 = func_0x02600adc(object___TypeInfo,5);
				auStack_250._0_4_ = __this_02.fired - this._f0_5__39;
				pIVar25 = func_0x02600b74(int_TypeInfo,auStack_250);
				if (pSVar28 == null) break;
				if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((int)pSVar28.Length == 0) goto code_r0x02ad34c0;
				pSVar28[0] = pIVar25;
				func_0x026009b8(pSVar28.m_Items,pIVar25);
				auStack_284[0] = (__this_02.lastShot).blocked;
				pIVar25 = func_0x02600b74(bool_TypeInfo,auStack_284);
				if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 2) goto code_r0x02ad34c0;
				pSVar28[1] = pIVar25;
				func_0x026009b8(pSVar28.m_Items + 1,pIVar25);
				fVar119 = (this._tipAt_5__35).x;
				fVar101 = (this._tipAt_5__35).y;
				fVar92 = (this._tipAt_5__35).z;
				fVar118 = fVar118 - fVar119;
				fVar123 = fVar123 - fVar101;
				fVar111 = fVar111 - fVar92;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_288 = SQRT(fVar111 * fVar111 + fVar118 * fVar118 + fVar123 * fVar123) * 100.0;
				pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_288);
				if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 3) goto code_r0x02ad34c0;
				pSVar28[2] = pIVar25;
				func_0x026009b8(pSVar28.m_Items + 2,pIVar25);
				fStack_28c = fVar81 * 100.0;
				pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_28c);
				if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 4) goto code_r0x02ad34c0;
				pSVar28[3] = pIVar25;
				func_0x026009b8(pSVar28.m_Items + 3,pIVar25);
				fStack_290 = this._r_5__31 * 100.0;
				pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_290);
				if ((pIVar25 != null) && (lVar29 = func_0x02600b70(pIVar25,(((pSVar28.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x02ad34c4;
				if ((uint)pSVar28.Length < 5) goto code_r0x02ad34c0;
				pSVar28[4] = pIVar25;
				func_0x026009b8(pSVar28.m_Items + 4,pIVar25);
				pSVar26 = System_String.Format("fired {0}, blocked {1}, shot start {2:F1} cm from the tip, line {3:F1} cm from the part axis (r {4:F1})",pSVar28);
				if ((uint)pSVar21.Length < 2) goto code_r0x02ad34c0;
				pSVar21[1] = pSVar26;
				func_0x026009b8();
				pSVar26 = "";
				if ((__this_02.lastShot).hasBlockHit != false) {
					fVar81 = (__this_02.lastShot).blockPoint.x;
					fVar101 = (__this_02.lastShot).blockPoint.y;
					fVar119 = (__this_02.lastShot).blockPoint.z;
					fVar111 = (this._tipAt_5__35).x;
					fVar118 = (this._tipAt_5__35).y;
					fVar123 = (this._tipAt_5__35).z;
					fVar81 = fVar81 - fVar111;
					fVar101 = fVar101 - fVar118;
					fVar119 = fVar119 - fVar123;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					SStack_1c0._0_4_ = SQRT(fVar119 * fVar119 + fVar81 * fVar81 + fVar101 * fVar101) * 100.0;
					arg0 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
					UVar149 = (__this_02.lastShot).blockPoint;
					pIVar25 = arg0;
					if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
						pIVar25 = func_0x02600b6c(Wardraft_Dev_PointBlankSelfTest_TypeInfo);
					}
					pSVar26 = Wardraft_Dev_PointBlankSelfTest.BlockName(UVar149,pIVar25);
					in_x3 = 0x0;
					pSVar26 = System_String.Format(", WORLD block at {0:F1} cm from the tip by {1}",arg0,pSVar26);
				}
				if ((uint)pSVar21.Length < 3) goto code_r0x02ad34c0;
				pSVar21[2] = pSVar26;
				func_0x026009b8();
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar31 = Wardraft_Combat_MuzzleBodyHit._Resolved_k__BackingField;
				values = pSVar21;
				__this_03 = pSVar46;
				if (iVar31 <= this._res0_5__40) {
					__this_03 = 0x0;
					values = 0x0;
				}
				uVar45 = 3;
				if (this._res0_5__40 < iVar31) {
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar32 = (Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished;
					if (uVar32 == 0) {
						func_0x02600b6c();
						uVar32 = (Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished;
					}
					iVar31 = (Wardraft_Combat_MuzzleBodyHit. _LastApplied_k__BackingField).ownPart;
					bVar12 = iVar31 < 0;
					pSVar6 = 0x0;
					if (bVar12) {
						pSVar6 = __this_03;
					}
					pSStack_2a0 = ", body check found {0} muzzleInside {1}";
					pSVar7 = 0x0;
					if (bVar12) {
						pSVar7 = values;
					}
					uVar3 = 0;
					if (bVar12) {
						uVar3 = uVar45;
					}
					pSVar26 = 0x0;
					if (bVar12) {
						pSVar26 = ", body check found {0} muzzleInside {1}";
					}
					if (uVar32 == 0) {
						func_0x02600b6c();
					}
					if (iVar31 < 0) {
						if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar61 = (Wardraft_Combat_MuzzleBodyHit. _LastApplied_k__BackingField).hitbox;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar12 = UnityEngine_Object.op_Inequality(pWVar61,null);
						pSVar69 = "?";
						if (bVar12) {
							if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar61 = (Wardraft_Combat_MuzzleBodyHit. _LastApplied_k__BackingField).hitbox;
							if (pWVar61 == null) break;
							iStack_a4 = pWVar61.boneIndex;
							pSVar69 = System_Int32.ToString((int)&iStack_a4);
							if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar61 = (Wardraft_Combat_MuzzleBodyHit. _LastApplied_k__BackingField).hitbox;
							if (pWVar61 == null) break;
							ppSVar34 = &" (the other)";
							if (pWVar61.owner != this._victim_5__17) {
								ppSVar34 = &" (someone else)";
							}
							pSVar69 = System_String.Concat("hitbox bone ",pSVar69,*ppSVar34);
							__this_03 = pSVar6;
							values = pSVar7;
							uVar45 = uVar3;
							pSStack_2a0 = pSVar26;
						}
					}
					else {
						if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar38 = Wardraft_Combat_MuzzleBodyHit_TypeInfo.static_fields;
						uStack_140 = *(undefined8 *)&(pWVar38._LastApplied_k__BackingField).normal.z;
						uStack_158._0_4_ = (pWVar38._LastApplied_k__BackingField).ownPart;
						uStack_158._4_4_ = (pWVar38._LastApplied_k__BackingField).point.x;
						pWStack_160 = (pWVar38._LastApplied_k__BackingField).hitbox;
						uStack_148._0_4_ = (pWVar38._LastApplied_k__BackingField).normal.x;
						uStack_148._4_4_ = (pWVar38._LastApplied_k__BackingField).normal.y;
						uStack_150._0_4_ = (pWVar38._LastApplied_k__BackingField).point.y;
						uStack_150._4_4_ = (pWVar38._LastApplied_k__BackingField).point.z;
						pSVar26 = System_Int32.ToString((uint)&pWStack_160 | 8);
						pSVar69 = System_String.Concat("own part ",pSVar26);
						__this_03 = pSVar46;
						values = pSVar21;
						uVar45 = 3;
					}
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					SStack_1c0._0_8_ = CONCAT71(SStack_1c0._1_7_, (Wardraft_Combat_MuzzleBodyHit. _LastApplied_k__BackingField).muzzleInside) & 0xffffffffffffff01;
					pIVar25 = func_0x02600b74(bool_TypeInfo,&SStack_1c0);
					in_x3 = 0x0;
					pSVar26 = System_String.Format(pSStack_2a0,pSVar69,pIVar25);
					if (values == null) break;
				}
				else {
					uVar45 = 3;
					pSVar26 = "";
					__this_03 = pSVar46;
					values = pSVar21;
				}
				if ((uint)values.Length <= uVar45) goto code_r0x02ad34c0;
				values[uVar45] = pSVar26;
				func_0x026009b8();
				if ((uint)values.Length < 5) goto code_r0x02ad34c0;
				values[4] = "]";
				func_0x026009b8();
				pSVar26 = System_String.Concat(values);
				if (__this_03 == null) break;
				in_x2 = 0x0;
				System_Text_StringBuilder.Append(__this_03,pSVar26);
				method = extraout_x1_11;
			}
			*(undefined8 *)&(this._centre_5__32).z = 0;
			(this._centre_5__32).x = 0.0;
			(this._centre_5__32).y = 0.0;
			(this._from_5__33).y = 0.0;
			(this._from_5__33).z = 0.0;
			iStack_a4 = this._inside_5__29;
			*(undefined8 *)&(this._tipAt_5__35).z = 0;
			(this._aimDir_5__36).y = 0.0;
			(this._aimDir_5__36).z = 0.0;
			(this._tipAt_5__35).x = 0.0;
			(this._tipAt_5__35).y = 0.0;
			iVar31 = this._ti_5__28;
			this._inside_5__29 = iStack_a4 + 1;
			if (1 < iStack_a4 + 1) {
				this._ti_5__28 = iVar31 + 1;
				iVar42 = iVar31 + 1;
				iStack_a4 = iVar31;
				goto code_r0x02ad2b9c;
			}
		code_r0x02ad31c8:
			iVar42 = 3;
			if (iVar31 == 1) {
				iVar42 = 1;
			}
			iVar4 = 0;
			if (iVar31 != 0) {
				iVar4 = iVar42;
			}
			this._part_5__30 = iVar4;
			if (this.__8__1 == null) break;
			Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Protect_0(this.__8__1,method,in_x2);
			if (this._remote_5__12 == null) break;
			iVar31 = this._who_5__27;
			bVar12 = UnityEngine_GameObject.get_activeSelf(this._remote_5__12);
			if ((iVar31 == 1) != bVar12) {
				if (this._remote_5__12 != null) {
					UnityEngine_GameObject.SetActive(this._remote_5__12,iVar31 == 1);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar31 = 8;
					goto code_r0x02ad20cc;
				}
				break;
			}
		code_r0x02ad1fb8:
			if (this._left_5__6 != null) {
				pUVar22 = UnityEngine_Component.get_transform(this._left_5__6);
				if (this._cam_5__13 != null) {
					UVar149 = UnityEngine_Transform.get_position(this._cam_5__13);
					uVar139 = (this._fwd_5__14).x;
					uVar142 = (this._fwd_5__14).y;
					fVar81 = (this._fwd_5__14).z;
					uVar131 = (this._rt_5__15).x;
					uVar136 = (this._rt_5__15).y;
					fVar119 = (this._rt_5__15).z;
					if (pUVar22 != null) {
						pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar105 = (pUVar41.upVector).x;
						uVar106 = (pUVar41.upVector).y;
						UVar152.x = UVar149.x + (float)uVar139 * 0.38 + (float)uVar131 * -0.18 + (float)uVar105 * -0.1;
						UVar152.z = UVar149.z + fVar81 * 0.38 + fVar119 * -0.18 + (pUVar41.upVector).z * -0.1;
						UVar152.y = UVar149.y + (float)uVar142 * 0.38 + (float)uVar136 * -0.18 + (float)uVar106 * -0.1;
						UnityEngine_Transform.set_position(pUVar22,UVar152);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar31 = 9;
						goto code_r0x02ad20cc;
					}
				}
			}
			break;
		case 0x13:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0x14;
			goto code_r0x02ad20cc;
		case 0x14:
			iStack_a4 = this._res0_5__40;
			this.__1__state = -1;
			this._res0_5__40 = iStack_a4 + 1;
			if (2 < iStack_a4 + 1) {
				(this._tipAt_5__35).z = 0.0;
				(this._tipAt_5__35).x = 0.0;
				(this._tipAt_5__35).y = 0.0;
				(this._rgWant_5__47).x = 0.0;
				(this._rgWant_5__47).y = 0.0;
				(this._rgWant_5__47).z = 0.0;
				(this._rgWant_5__47).w = 0.0;
				(this._from_5__33).x = 0.0;
				(this._from_5__33).y = 0.0;
				(this._from_5__33).z = 0.0;
		code_r0x02acf8c8:
				pWVar71 = (this.__8__2).gun;
				if (pWVar71 != null) {
					pWVar47 = pWVar71.revolver;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar12 = UnityEngine_Object.op_Inequality(pWVar47,null);
					pWVar71 = (this.__8__2).gun;
					if (pWVar71 != null) {
						if (bVar12) {
							if (pWVar71.revolver == null) break;
							Wardraft_Weapons_Revolver.SetAll(pWVar71.revolver,1);
						}
						else {
							Wardraft_Weapons_Gun.DebugSetChambered(pWVar71,true);
						}
						pWVar71 = (this.__8__2).gun;
						if (pWVar71 != null) {
							pWVar74 = pWVar71.magazineWell;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar12 = UnityEngine_Object.op_Inequality(pWVar74,null);
							if (bVar12) {
								pWVar71 = (this.__8__2).gun;
								if ((pWVar71 == null) || (pWVar74 = pWVar71.magazineWell, pWVar74 == null)) break;
								pWVar49 = pWVar74._Current_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar12 = UnityEngine_Object.op_Inequality(pWVar49,null);
								if (bVar12) {
									pWVar71 = (this.__8__2).gun;
									if (((pWVar71 == null) || (pWVar74 = pWVar71.magazineWell, pWVar74 == null)) || (pWVar49 = pWVar74._Current_k__BackingField, pWVar49 == null)) break;
									Wardraft_Weapons_Magazine.SetRounds(pWVar49,pWVar49.capacity);
								}
							}
							pWVar71 = (this.__8__2).gun;
							if ((pWVar71 != null) && (pWVar35 = pWVar71.data, pWVar35 != null)) {
								fVar81 = pWVar35.roundsPerMinute;
								if (fVar81 <= 1.0) {
									fVar81 = 1.0;
								}
								pIVar25 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar25,60.0 / fVar81 + 0.03);
								this.__2__current = pIVar25;
								func_0x026009b8(&this.__2__current,pIVar25);
								iVar31 = 0x17;
								goto code_r0x02ad20cc;
							}
						}
					}
				}
				break;
			}
			goto code_r0x02ad3448;
		case 0x15:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0x16;
			goto code_r0x02ad20cc;
		case 0x16:
			iStack_a4 = this._res0_5__40;
			this.__1__state = -1;
			this._res0_5__40 = iStack_a4 + 1;
			if (2 < iStack_a4 + 1) goto code_r0x02acf8c8;
			goto code_r0x02ad3248;
		case 0x17:
			this.__1__state = -1;
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._inside_5__29 = Wardraft_Combat_SelfHit._Reported_k__BackingField;
			if (this.__8__1 != null) {
				pWVar40 = this.__8__1.right;
				SStack_1c0._0_8_ = 0x0;
				SStack_1c0.value.trigger = 0.0;
				SStack_1c0.value.primary = false;
				SStack_1c0.value.secondary = false;
				SStack_1c0.value._10_2_ = 0;
				SStack_1c0.value.stick.x = 0.0;
				SStack_1c0.value.stick.y = 0.0;
				uVar82 = NEON_fmov(0x3f800000,4);
				auStack_250._0_4_ = (undefined4)uVar82;
				auStack_250._4_4_ = (undefined4)((ulong)uVar82 >> 0x20);
				auStack_250._8_4_ = 0.0;
				fStack_244 = 0.0;
				fStack_240 = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1c0,auStack_250, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar40 != null) {
					(pWVar40._Simulated_k__BackingField).value.stick = SStack_1c0.value.stick;
					(pWVar40._Simulated_k__BackingField).value.trigger = SStack_1c0.value.trigger;
					(pWVar40._Simulated_k__BackingField).value.primary = SStack_1c0.value.primary;
					(pWVar40._Simulated_k__BackingField).value.secondary = SStack_1c0.value.secondary;
					*(undefined2 *)&(pWVar40._Simulated_k__BackingField).value.field_0xa = SStack_1c0.value._10_2_;
					(pWVar40._Simulated_k__BackingField).hasValue = SStack_1c0.hasValue;
					*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = SStack_1c0._1_3_;
					(pWVar40._Simulated_k__BackingField).value.grip = SStack_1c0.value.grip;
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar31 = 0x18;
					goto code_r0x02ad20cc;
				}
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				pWVar40 = this.__8__1.right;
				SStack_1c0._0_8_ = 0x0;
				SStack_1c0.value.trigger = 0.0;
				SStack_1c0.value.primary = false;
				SStack_1c0.value.secondary = false;
				SStack_1c0.value._10_2_ = 0;
				SStack_1c0.value.stick.x = 0.0;
				SStack_1c0.value.stick.y = 0.0;
				fStack_244 = 0.0;
				fStack_240 = 0.0;
				auStack_250._0_4_ = 1.0;
				auStack_250._4_4_ = 0.0;
				auStack_250._8_4_ = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1c0,auStack_250, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar40 != null) {
					(pWVar40._Simulated_k__BackingField).value.stick = SStack_1c0.value.stick;
					(pWVar40._Simulated_k__BackingField).value.trigger = SStack_1c0.value.trigger;
					(pWVar40._Simulated_k__BackingField).value.primary = SStack_1c0.value.primary;
					(pWVar40._Simulated_k__BackingField).value.secondary = SStack_1c0.value.secondary;
					*(undefined2 *)&(pWVar40._Simulated_k__BackingField).value.field_0xa = SStack_1c0.value._10_2_;
					(pWVar40._Simulated_k__BackingField).hasValue = SStack_1c0.hasValue;
					*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = SStack_1c0._1_3_;
					(pWVar40._Simulated_k__BackingField).value.grip = SStack_1c0.value.grip;
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar31 = 0x19;
					goto code_r0x02ad20cc;
				}
			}
			break;
		case 0x19:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0x1a;
			goto code_r0x02ad20cc;
		case 0x1a:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0x1b;
			goto code_r0x02ad20cc;
		case 0x1b:
			this.__1__state = -1;
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Combat_SelfHit_TypeInfo;
			if (this._inside_5__29 < Wardraft_Combat_SelfHit._Reported_k__BackingField) {
				iStack_a4 = this._who_5__27;
				this._who_5__27 = iStack_a4 + 1;
				pSVar26 = this._why_5__44;
				pSVar69 = (this._h_5__46).Item1;
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_1c0._0_4_ = Wardraft_Combat_SelfHit._LastReportedPart_k__BackingField;
				pIVar25 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
				pSVar69 = System_String.Format(" [{0}: own part {1}]",pSVar69,pIVar25);
				in_x2 = 0x0;
				pSVar26 = System_String.Concat(pSVar26,pSVar69);
				this._why_5__44 = pSVar26;
				func_0x026009b8(&this._why_5__44,pSVar26);
			}
			(this._aimDir_5__36).z = 0.0;
			(this._aimDir_5__36).x = 0.0;
			(this._aimDir_5__36).y = 0.0;
			iVar31 = this._ti_5__28;
			(this._h_5__46).Item1 = 0x0;
			*(undefined8 *)&(this._h_5__46).Item2 = 0;
			uVar45 = iVar31 + 1;
			this._ti_5__28 = uVar45;
		code_r0x02ad2df4:
			pSVar44 = this.__7__wrap44;
			if (pSVar44 != null) {
				uVar32 = (uint)pSVar44.Length;
				if ((int)uVar45 < (int)uVar32) {
					if (uVar32 <= uVar45) {
		code_r0x02ad34c0:
						ThrowIndexOutOfRangeException();
					}
					uVar10 = *(undefined7 *)&pSVar44[(int)uVar45].field_0x9;
					pSVar26 = pSVar44[(int)uVar45].Item1;
					(this._h_5__46).Item2 = pSVar44[(int)uVar45].Item2;
					*(undefined7 *)&(this._h_5__46).field_0x9 = uVar10;
					(this._h_5__46).Item1 = pSVar26;
					func_0x026009b8(&this._h_5__46,0);
					if (this.__8__1 != null) {
						Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Protect_0(this.__8__1,___00,in_x2);
						if (this._cam_5__13 != null) {
							UVar149 = UnityEngine_Transform.get_position(this._cam_5__13);
							fVar81 = (this._fwd_5__14).y;
							uVar125 = (this._rt_5__15).x;
							uVar128 = (this._rt_5__15).y;
							fVar119 = (this._rt_5__15).z;
							(this._aimDir_5__36).x = (this._fwd_5__14).x;
							(this._aimDir_5__36).y = fVar81;
							(this._aimDir_5__36).z = (this._fwd_5__14).z;
							if ((this._h_5__46).Item2 != false) {
								pWVar71 = (this.__8__2).gun;
								if (pWVar71 == null) break;
								bVar12 = Wardraft_Weapons_Gun.SightLine(pWVar71,&UStack_170,&UStack_180,abStack_184,&pUStack_190);
								if (bVar12) {
									pWVar71 = (this.__8__2).gun;
									if ((pWVar71 != null) && (pUVar22 = UnityEngine_Component.get_transform(pWVar71), pUVar22 != null)) {
										UVar150 = UnityEngine_Transform.TransformPoint(pUVar22,UStack_170.x,UStack_170.y,UStack_170.z);
										pWVar71 = (this.__8__2).gun;
										if (pWVar71 != null) {
											UVar151 = Wardraft_Weapons_Gun.get_BoreTip(pWVar71);
											pWVar71 = (this.__8__2).gun;
											if ((pWVar71 != null) && (pUVar22 = UnityEngine_Component.get_transform(pWVar71), pUVar22 != null)) {
												UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
												UVar153 = UnityEngine_Quaternion.Inverse(UVar153);
												point_01.x = UVar151.x - UVar150.x;
												point_01.z = UVar151.z - UVar150.z;
												point_01.y = UVar151.y - UVar150.y;
												UVar151 = UnityEngine_Quaternion.op_Multiply(UVar153,point_01);
												pWVar71 = (this.__8__2).gun;
												(this._tipAt_5__35).x = UVar151.x;
												(this._tipAt_5__35).y = UVar151.y;
												(this._tipAt_5__35).z = UVar151.z;
												if ((pWVar71 != null) && (pUVar22 = UnityEngine_Component.get_transform(pWVar71), pUVar22 != null)) {
													UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
													point.z = UStack_180.z;
													point.x = UStack_180.x;
													point.y = UStack_180.y;
													UVar151 = UnityEngine_Quaternion.op_Multiply(UVar153,point);
													UVar153 = UnityEngine_Quaternion.FromToRotation(UVar151,this._aimDir_5__36);
													fVar118 = UVar153.w;
													fVar111 = UVar153.z;
													fVar101 = UVar153.y;
													fVar81 = UVar153.x;
													pWVar71 = (this.__8__2).gun;
													if ((pWVar71 != null) && (pUVar22 = UnityEngine_Component.get_transform(pWVar71), pUVar22 != null)) {
														UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
														fVar146 = UVar153.w;
														fVar110 = UVar153.z;
														fVar92 = UVar153.y;
														fVar123 = UVar153.x;
														pWVar23 = this._g_5__22;
														(this._rgWant_5__47).x = (fVar101 * fVar110 + fVar118 * fVar123 + fVar81 * fVar146) - fVar111 * fVar92;
														(this._rgWant_5__47).y = (fVar111 * fVar123 + fVar118 * fVar92 + fVar101 * fVar146) - fVar81 * fVar110;
														(this._rgWant_5__47).z = (fVar81 * fVar92 + fVar118 * fVar110 + fVar111 * fVar146) - fVar101 * fVar123;
														(this._rgWant_5__47).w = ((fVar118 * fVar146 - fVar81 * fVar123) - fVar101 * fVar92) - fVar111 * fVar110;
														if ((pWVar23 != null) && (pWVar48 = pWVar23._Grabbable_k__BackingField, pWVar48 != null)) {
															pUVar22 = pWVar48.snapPoint;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar12 = UnityEngine_Object.op_Inequality(pUVar22, 0x0);
															if (bVar12) {
																if ((this._g_5__22 == null) || (pWVar48 = this._g_5__22._Grabbable_k__BackingField, pWVar48 == null)) break;
																pUVar22 = pWVar48.snapPoint;
															}
															else {
																if ((this.__8__1 == null) || (pWVar40 = this.__8__1.right, pWVar40 == null)) break;
																pUVar22 = UnityEngine_Component.get_transform(pWVar40);
															}
															if (pUVar22 != null) {
																UVar151 = UnityEngine_Transform.get_position(pUVar22);
																pWVar71 = (this.__8__2).gun;
																if ((pWVar71 != null) && (pUVar22 = UnityEngine_Component.get_transform(pWVar71), pUVar22 != null)) {
																	UVar153 = UnityEngine_Transform.get_rotation(pUVar22);
																	point_00.z = UStack_180.z;
																	point_00.x = UStack_180.x;
																	point_00.y = UStack_180.y;
																	UVar152 = UnityEngine_Quaternion.op_Multiply(UVar153,point_00);
																	uVar94 = (this._aimDir_5__36).x;
																	uVar96 = (this._aimDir_5__36).y;
																	fVar101 = (this._aimDir_5__36).z;
																	fVar81 = (UVar150.z - UVar151.z) * UVar152.z + (UVar150.x - UVar151.x) * UVar152.x + (UVar150.y - UVar151.y) * UVar152.y + 0.2;
																	if (fVar81 <= 0.07) {
																		fVar81 = 0.07;
																	}
																	(this._from_5__33).x = UVar149.x + (float)uVar125 * 0.032 + (float)uVar94 * fVar81;
																	(this._from_5__33).y = UVar149.y + (float)uVar128 * 0.032 + (float)uVar96 * fVar81;
																	(this._from_5__33).z = UVar149.z + fVar119 * 0.032 + fVar101 * fVar81;
																	this._res0_5__40 = 0;
		code_r0x02ad3448:
																	pWVar39 = this.__8__1;
																	fVar81 = (this._from_5__33).x;
																	fVar119 = (this._from_5__33).y;
																	fVar101 = (this._from_5__33).z;
																	UVar149 = UnityEngine_Quaternion.op_Multiply(this._rgWant_5__47,this._tipAt_5__35);
																	if (pWVar39 != null)
																	{
																		Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Place_5(fVar81 + UVar149.x,fVar119 + UVar149.y, fVar101 + UVar149.z,(this._aimDir_5__36).x, (this._aimDir_5__36).y,(this._aimDir_5__36).z, pWVar39,&this.__8__2);
																		this.__2__current = 0x0;
																		func_0x026009b8(&this.__2__current,0);
																		iVar31 = 0x13;
																		goto code_r0x02ad20cc;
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
								}
							}
							this._res0_5__40 = 0;
		code_r0x02ad3248:
							if (this._cam_5__13 != null) {
								pWVar39 = this.__8__1;
								UVar149 = UnityEngine_Transform.get_position(this._cam_5__13);
								uVar132 = (this._fwd_5__14).x;
								uVar137 = (this._fwd_5__14).y;
								fVar119 = (this._fwd_5__14).z;
								uVar140 = (this._rt_5__15).x;
								uVar143 = (this._rt_5__15).y;
								fVar81 = (this._rt_5__15).z;
								if (pWVar39 != null) {
									pUVar41 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar147 = (pUVar41.upVector).x;
									uVar148 = (pUVar41.upVector).y;
									fVar101 = UVar149.y + (float)uVar137 * 0.55 + (float)uVar143 * 0.2 + (float)uVar148 * -0.35;
									Wardraft_Dev_PointBlankSelfTest_<>c__DisplayClass18_0.<Test>g__Place_5(CONCAT44(fVar101,UVar149.x + (float)uVar132 * 0.55 + (float)uVar140 * 0.2 + (float)uVar147 * -0.35),fVar101, UVar149.z + fVar119 * 0.55 + fVar81 * 0.2 + (pUVar41.upVector).z * -0.35,(this._aimDir_5__36).x,(this._aimDir_5__36).y, (this._aimDir_5__36).z,pWVar39,&this.__8__2);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar31 = 0x15;
									goto code_r0x02ad20cc;
								}
							}
						}
					}
				}
				else {
					this.__7__wrap44 = 0x0;
					func_0x026009b8(&this.__7__wrap44,0);
					iVar31 = this._who_5__27;
					pMVar30 = 0x0;
					pSVar26 = System_String.Concat(this._key_5__21,": normal holds (aiming down the sights, hip) never hit yourself",this._why_5__44);
					if (__this_02 != null) {
						Wardraft_Dev_PointBlankSelfTest.Check(__this_02,iVar31 == 0,pSVar26,pMVar30);
						this._why_5__44 = 0x0;
						func_0x026009b8(&this._why_5__44,0);
						pWVar71 = (this.__8__2).gun;
						if (pWVar71 != null) {
							Wardraft_Weapons_Gun.remove_Fired(pWVar71,this._onFired_5__23);
							pWVar71 = (this.__8__2).gun;
							if (pWVar71 != null) {
								pWVar67 = pWVar71.recoil;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar12 = UnityEngine_Object.op_Inequality(pWVar67,null);
								if (bVar12) {
									pWVar71 = (this.__8__2).gun;
									if ((pWVar71 == null) || (pWVar67 = pWVar71.recoil, pWVar67 == null)) break;
									UnityEngine_Behaviour.set_enabled(pWVar67,true);
								}
								if (this.__8__1 != null)
								{
									pWVar40 = this.__8__1.right;
									SStack_1c0._0_8_ = 0x0;
									SStack_1c0.value.trigger = 0.0;
									SStack_1c0.value.primary = false;
									SStack_1c0.value.secondary = false;
									SStack_1c0.value._10_2_ = 0;
									SStack_1c0.value.stick.x = 0.0;
									SStack_1c0.value.stick.y = 0.0;
									fStack_244 = 0.0;
									fStack_240 = 0.0;
									auStack_250._0_4_ = 1.0;
									auStack_250._4_4_ = 0.0;
									auStack_250._8_4_ = 0.0;
									System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1c0, auStack_250,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
									if (pWVar40 != null) {
										(pWVar40._Simulated_k__BackingField).value.stick = SStack_1c0.value.stick;
										(pWVar40._Simulated_k__BackingField).value.trigger = SStack_1c0.value.trigger;
										(pWVar40._Simulated_k__BackingField).value.primary = SStack_1c0.value.primary;
										(pWVar40._Simulated_k__BackingField).value.secondary = SStack_1c0.value.secondary;
										*(undefined2 *)&(pWVar40._Simulated_k__BackingField).value.field_0xa = SStack_1c0.value._10_2_;
										(pWVar40._Simulated_k__BackingField).hasValue = SStack_1c0.hasValue;
										*(undefined3 *)&(pWVar40._Simulated_k__BackingField).field_0x1 = SStack_1c0._1_3_;
										(pWVar40._Simulated_k__BackingField).value.grip = SStack_1c0.value.grip;
										if ((this.__8__1 != null) && (pWVar40 = this.__8__1.right, pWVar40 != null)) {
											if (pWVar40._Held_k__BackingField != null) {
												Wardraft_Interaction_HandGrabber.DropHeld(pWVar40);
											}
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											iVar31 = 0x1c;
											goto code_r0x02ad20cc;
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			pWVar23 = this._g_5__22;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = UnityEngine_Object.op_Inequality(pWVar23,null);
			if (bVar12) {
				if (this._g_5__22 == null) break;
				pWVar48 = this._g_5__22._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Inequality(pWVar48,null);
				if (bVar12) {
					if (this._net_5__4 == null) break;
					Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__4,this._g_5__22);
				}
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar31 = 0x1d;
		code_r0x02ad20cc:
			this.__1__state = iVar31;
			return true;
		case 0x1d:
			this.__1__state = -1;
			(this.__8__2).fwdLocal.x = 0.0;
			(this.__8__2).fwdLocal.y = 0.0;
			(this.__8__2).gun = 0x0;
			(this.__8__2).qRel.y = 0.0;
			(this.__8__2).qRel.z = 0.0;
			*(undefined8 *)&(this.__8__2).fwdLocal.z = 0;
			(this.__8__2).boreLocal.y = 0.0;
			(this.__8__2).boreLocal.z = 0.0;
			*(undefined8 *)&(this.__8__2).qRel.w = 0;
			*(undefined8 *)&(this.__8__2).pRel.z = 0;
			(this.__8__2).pRel.x = 0.0;
			(this.__8__2).pRel.y = 0.0;
			this._key_5__21 = 0x0;
			func_0x026009b8(&this._key_5__21,0);
			this._g_5__22 = 0x0;
			func_0x026009b8(&this._g_5__22,0);
			this._onFired_5__23 = 0x0;
			func_0x026009b8(&this._onFired_5__23,0);
			this._sb_5__24 = 0x0;
			func_0x026009b8(&this._sb_5__24,0);
			goto code_r0x02ad237c;
		}
		code_r0x02ad34bc:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PointBlankSelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class PointBlankSelfTest : MonoBehaviour // TypeDefIndex: 1376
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
	private ShotInfo lastShot; // 0x2C
	private int fired; // 0x68
	private static readonly Collider[] probe; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PointBlankSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_PointBlankSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PointBlankSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PointBlankSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_PointBlankSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PointBlankSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PointBlankSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PointBlankSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PointBlankSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PointBlankSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PointBlankSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_PointBlankSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_PointBlankSelfTest.Test(this,method);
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
		Wardraft_Dev_PointBlankSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PointBlankSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PointBlankSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_PointBlankSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(PointBlankSelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PointBlankSelfTest_<Test>d__18_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static string BlockName(Vector3 p)
	{
		int layerMask;
		uint uVar1;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar2;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar3;
		System_Text_StringBuilder_o *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		uint uVar7;

		if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = Wardraft_Dev_PointBlankSelfTest.probe;
		pWVar2 = Wardraft_Weapons_MuzzleCheckSettings.Get();
		if (pWVar2 != null) {
			layerMask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar2.worldLayers).m_Mask);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			uVar1 = UnityEngine_Physics.OverlapSphereNonAlloc(p,0.02,pUVar6,layerMask,1);
			this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(this);
			if (0 < (int)uVar1) {
				uVar7 = 0;
				do {
					if ((Wardraft_Dev_PointBlankSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar6 = Wardraft_Dev_PointBlankSelfTest.probe;
					if (pUVar6 == null) goto LAB_02acdad0;
					if ((uint)pUVar6.Length <= uVar7) {
		LAB_02acdad4:
						ThrowIndexOutOfRangeException();
					}
					if (((pUVar6[(int)uVar7] == null) || (pSVar3 = UnityEngine_Object.get_name(pUVar6[(int)uVar7]), this == null)) || (pSVar4 = System_Text_StringBuilder.Append(this,pSVar3), pSVar4 == null)) goto LAB_02acdad0;
					pSVar4 = System_Text_StringBuilder.Append(pSVar4," (");
					pUVar6 = Wardraft_Dev_PointBlankSelfTest.probe;
					if (pUVar6 == null) goto LAB_02acdad0;
					if ((uint)pUVar6.Length <= uVar7) goto LAB_02acdad4;
					if (((pUVar6[(int)uVar7] == null) || (pUVar5 = UnityEngine_Component.get_transform(pUVar6[(int)uVar7]), pUVar5 == null)) || ((pUVar5 = UnityEngine_Transform.get_root(pUVar5), pUVar5 == 0x0 || ((pSVar3 = UnityEngine_Object.get_name(pUVar5), pSVar4 == 0x0 || (pSVar4 = System_Text_StringBuilder.Append(pSVar4,pSVar3), pSVar4 == null)))))) goto LAB_02acdad0;
					System_Text_StringBuilder.Append(pSVar4,") ");
					uVar7 = uVar7 + 1;
				} while (uVar1 != uVar7);
			}
			if (uVar1 == 0) {
				return "?";
			}
			if (this != null) {
				pSVar3 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
				return pSVar3;
			}
		}
		LAB_02acdad0:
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

		if (c == null) goto LAB_02ace044;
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
				if (pUVar4 == null) goto LAB_02ace044;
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
				if (pUVar4 == null) goto LAB_02ace044;
				UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
				fVar14 = ABS(UVar18.y);
				UVar18 = UnityEngine_Transform.get_lossyScale(pUVar4);
				fVar15 = UVar18.z;
			}
			else {
				iVar3 = UnityEngine_CapsuleCollider.get_direction(c);
				if (pUVar4 == null) {
		LAB_02ace044:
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
		Wardraft_Dev_PointBlankSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_PointBlankSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_PointBlankSelfTest_TypeInfo.static_fields;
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

