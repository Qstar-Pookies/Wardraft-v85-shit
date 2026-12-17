// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class KnifeSelfTest.<>c__DisplayClass20_0 // TypeDefIndex: 1191
{
	// Fields
	[TupleElementNames(new[] { "what", "from", "dir", "surface", "wallZ" })]
	public ValueTuple<string, Vector3, Vector3, SurfaceType, float> th; // 0x10
	public bool hit; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Body>b__0(SurfaceType sf, Vector3 pt, float it)
	{
		if ((this.th).Item4 == sf) {
			this.hit = true;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KnifeSelfTest.<Body>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1192
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ArmsTestKit.World A; // 0x20
	public KnifeSelfTest <>4__this; // 0x28
	public ArmsTestKit.World B; // 0x30
	public ArmsTestKit.World C; // 0x38
	private KnifeSelfTest.<>c__DisplayClass20_0 <>8__1; // 0x40
	private KnifeSettings <s>5__2; // 0x48
	private ArmsTestKit.Rig <me>5__3; // 0x50
	private NetworkedGrabbable <knife>5__4; // 0x58
	private NetworkedGrabbable <inB>5__5; // 0x60
	private KnifeHolster <hipB>5__6; // 0x68
	private int <ticks>5__7; // 0x70
	private int <draws>5__8; // 0x74
	private Knife <k>5__9; // 0x78
	private ArmsTestKit.Rig <bInA>5__10; // 0x80
	private Vector3 <fromTip>5__11; // 0x88
	private Vector3 <start>5__12; // 0x94
	private Vector3 <end>5__13; // 0xA0
	private int <whoosh0>5__14; // 0xAC
	private Vector3 <arm>5__15; // 0xB0
	private int <hits0>5__16; // 0xBC
	private Vector3 <own>5__17; // 0xC0
	private Vector3 <target>5__18; // 0xCC
	private int <deaths>5__19; // 0xD8
	private float <releaseSpeed>5__20; // 0xDC
	private float <t0>5__21; // 0xE0
	private float <closest>5__22; // 0xE4
	private int <hitsBefore>5__23; // 0xE8
	private NetworkedGrabbable <fellB>5__24; // 0xF0
	private NetworkedGrabbable <kB>5__25; // 0xF8
	private int <refused>5__26; // 0x100
	private int <id>5__27; // 0x104
	private int <dmg0>5__28; // 0x108
	private Vector3 <st>5__29; // 0x10C
	private Vector3 <en>5__30; // 0x118
	private int <h0>5__31; // 0x124
	private int <hp0>5__32; // 0x128
	private float <ts0>5__33; // 0x12C
	private float <took>5__34; // 0x130
	private int <h1>5__35; // 0x134
	private int <i>5__36; // 0x138
	[TupleElementNames(new[] { "what", "from", "dir", "surface", "wallZ" })]
	private ValueTuple<string, Vector3, Vector3, SurfaceType, float>[] <>7__wrap36; // 0x140
	private Action<SurfaceType, Vector3, float> <onImpact>5__38; // 0x148
	private Rigidbody <kb>5__39; // 0x150
	private bool <everFrozen>5__40; // 0x158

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
		if ((this.__1__state == -3) || (this.__1__state - 0x16U < 10)) {
			this.__1__state = -1;
			this._s_5__2.damage = this._dmg0_5__28;
		}
		return;
	}

	private bool MoveNext()
	{
		System_String_o *pSVar1;
		int iVar2;
		uint uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Combat_MatchStats_Line_o *pWVar7;
		Wardraft_Combat_MatchStats_o *pWVar8;
		System_Action_T1__T2__T3__o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *pWVar9;
		Wardraft_Interaction_ItemImpactSounds_o *pWVar10;
		Wardraft_Player_PlayerModelRig_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		Wardraft_Dev_KnifeSelfTest___c__DisplayClass20_0_o *pWVar11;
		UnityEngine_Rigidbody_o *pUVar12;
		System_Object_array *pSVar13;
		System_String_o *pSVar14;
		long lVar15;
		System_String_o *pSVar16;
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *pSVar17;
		Il2CppObject *pIVar18;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar19;
		System_Collections_IEnumerator_o *pSVar20;
		Il2CppObject *pIVar21;
		Il2CppObject *arg2;
		Wardraft_Combat_CombatNetwork_o *pWVar22;
		undefined8 uVar23;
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
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *pMVar24;
		MethodInfo *in_x3;
		char cVar25;
		undefined2 uVar26;
		Wardraft_Holster_KnifeHolster_o *pWVar27;
		Wardraft_Combat_PlayerCombatState_o *pWVar28;
		Wardraft_Combat_PlayerHitboxes_o *pWVar29;
		UnityEngine_Vector3_StaticFields *pUVar30;
		UnityEngine_Transform_o *pUVar31;
		Wardraft_Weapons_Knife_o *pWVar32;
		System_ValueTuple_string__Vector3__Vector3__SurfaceType__float__array *pSVar33;
		Wardraft_Weapons_KnifeSettings_o *pWVar34;
		Wardraft_Dev_KnifeSelfTest_o *__this_03;
		Wardraft_Interaction_HandGrabber_o *pWVar35;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar36;
		System_Text_StringBuilder_o *pSVar37;
		Wardraft_Interaction_Grabbable_o *pWVar38;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar39;
		UnityEngine_Object_o *pUVar40;
		byte bVar41;
		Wardraft_Interaction_Grabbable_o *pWVar42;
		float fVar43;
		float fVar44;
		undefined4 uVar45;
		float fVar46;
		undefined8 in_d2;
		undefined4 uVar48;
		undefined8 uVar47;
		float fVar49;
		float fVar50;
		float fVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar55;
		undefined4 uVar56;
		undefined4 uVar57;
		float fVar58;
		undefined4 uVar59;
		undefined4 uVar60;
		float fVar61;
		float fVar62;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o velocity;
		UnityEngine_Vector3_o world;
		UnityEngine_Vector3_o world_00;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector3_o UVar63;
		UnityEngine_Vector3_o world_01;
		UnityEngine_Vector3_o b_02;
		UnityEngine_Vector3_o world_02;
		UnityEngine_Vector3_o b_03;
		UnityEngine_Vector3_o b_04;
		UnityEngine_Vector3_o rel;
		UnityEngine_Vector3_o world_03;
		UnityEngine_Vector3_o b_05;
		UnityEngine_Vector3_o b_06;
		UnityEngine_Vector3_o b_07;
		UnityEngine_Vector3_o b_08;
		UnityEngine_Vector3_o rel_00;
		UnityEngine_Vector3_o rel_01;
		UnityEngine_Vector3_o UVar64;
		UnityEngine_Vector3_o rel_02;
		UnityEngine_Vector3_o world_04;
		UnityEngine_Vector3_o rel_03;
		UnityEngine_Vector3_o UVar65;
		UnityEngine_Vector3_o size;
		undefined1 auStack_1d4 [4];
		System_String_o *pSStack_1d0;
		undefined8 uStack_1c8;
		undefined8 uStack_1c0;
		undefined8 uStack_1b8;
		undefined8 uStack_1b0;
		System_String_o *pSStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		undefined8 uStack_188;
		undefined8 uStack_180;
		System_String_o *pSStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		System_String_o *pSStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		undefined8 uStack_128;
		undefined8 uStack_120;
		System_Nullable_int__o SStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		System_Nullable_int__o SStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		int iStack_b0;
		byte abStack_ac [4];
		long lStack_a8;
		Wardraft_Dev_KnifeSelfTest__Body_d__20_o **ppWStack_a0;
		Wardraft_Dev_KnifeSelfTest__Body_d__20_o *pWStack_98;

		uVar48 = (undefined4)((ulong)in_d2 >> 0x20);
		pWStack_98 = this;
		ppWStack_a0 = &pWStack_98;
		lStack_a8 = 0;
		if (0x36 < (uint)this.__1__state) {
			bVar4 = false;
			goto LAB_02a2c57c;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar34 = Wardraft_Weapons_KnifeSettings.Get();
			pWStack_98._s_5__2 = pWVar34;
			func_0x026009b8();
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.A);
			pWStack_98._me_5__3 = pWVar19;
			func_0x026009b8();
			pWVar27 = pWStack_98._me_5__3.knife;
			pWStack_98._knife_5__4 = pWVar27.mine;
			func_0x026009b8();
			pWVar36 = pWStack_98._knife_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pWVar27 = pWStack_98._me_5__3.knife;
				pWVar38 = pWVar27.stowed;
				pWVar42 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar38,pWVar42);
				if (!bVar4) goto code_r0x02a2a23c;
				pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
				bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(pWVar38);
			}
			else {
		code_r0x02a2a23c:
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"A spawns with the knife in the hip sheath",in_x3);
			pWVar27 = pWStack_98._me_5__3.knife;
			bVar4 = Wardraft_Holster_KnifeHolster.get_OnRightHip(pWVar27);
			if (bVar4) {
				__this_01 = pWStack_98._me_5__3.rig;
				pUVar31 = UnityEngine_Component.get_transform(__this_01);
				pWVar27 = pWStack_98._me_5__3.knife;
				__this_02 = pWVar27.sheath;
				UVar64 = UnityEngine_Transform.get_position(__this_02);
				UVar64 = UnityEngine_Transform.InverseTransformPoint(pUVar31,UVar64);
				bVar4 = 0.05 < UVar64.x;
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"sheath on the RIGHT hip (pouch on the left)",in_x3);
			pWVar39 = pWStack_98.B;
			pWVar36 = pWStack_98._knife_5__4;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar36 = Wardraft_Dev_ArmsTestKit.Same(pWVar39,pWVar36);
			pWStack_98._inB_5__5 = pWVar36;
			func_0x026009b8();
			pSVar17 = pWStack_98.B.players;
			pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17,1,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__);
			pWStack_98._hipB_5__6 = pIVar18[4].klass;
			func_0x026009b8();
			pWVar36 = pWStack_98._inB_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pWVar38 = pWStack_98._hipB_5__6.stowed;
				pWVar42 = pWStack_98._inB_5__5._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar38,pWVar42);
				if (!bVar4) goto code_r0x02a2afe0;
				pUVar31 = UnityEngine_Component.get_transform(pWStack_98._inB_5__5);
				UVar64 = UnityEngine_Transform.get_position(pUVar31);
				pWVar39 = pWStack_98.B;
				fVar43 = (pWVar39.origin).x;
				uVar52 = (pWVar39.origin).y;
				uVar54 = (pWVar39.origin).z;
				pUVar31 = UnityEngine_Component.get_transform(pWStack_98._knife_5__4);
				UVar65 = UnityEngine_Transform.get_position(pUVar31);
				pWVar39 = pWStack_98.A;
				fVar44 = (pWVar39.origin).x;
				uVar56 = (pWVar39.origin).y;
				uVar59 = (pWVar39.origin).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar43 = (UVar64.x - fVar43) - (UVar65.x - fVar44);
				fVar44 = (UVar64.y - (float)uVar52) - (UVar65.y - (float)uVar56);
				fVar46 = (UVar64.z - (float)uVar54) - (UVar65.z - (float)uVar59);
				bVar4 = SQRT(fVar46 * fVar46 + fVar43 * fVar43 + fVar44 * fVar44) < 0.01;
			}
			else {
		code_r0x02a2afe0:
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"B sees A's knife in A's sheath (same spot)",in_x3);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pWVar36 = pWVar19.knife.mine;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.C);
				pWVar36 = pWVar19.knife.mine;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
				if (!bVar4) goto code_r0x02a2b0fc;
				pWVar9 = pWStack_98.A.items;
				pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
				pWVar36 = pWVar19.knife.mine;
				pWVar36 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,pWVar36.itemId);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			}
			else {
		code_r0x02a2b0fc:
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"every player has their own knife",in_x3);
			pWVar19 = pWStack_98._me_5__3;
			pWVar27 = pWVar19.knife;
			pWStack_98._ticks_5__7 = pWVar27._ZoneTicks_k__BackingField;
			pWStack_98._draws_5__8 = pWVar27._Draws_k__BackingField;
			pWVar35 = pWVar19.right;
			UVar64 = Wardraft_Holster_KnifeHolster.get_ZoneCenterWorld(pWVar27);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar35,UVar64);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			bVar4 = true;
			pWStack_98.__1__state = 1;
			goto LAB_02a2c57c;
		case 1:
			this.__1__state = -1;
			pWVar27 = this._me_5__3.knife;
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,this._ticks_5__7 < pWVar27._ZoneTicks_k__BackingField, "clear buzz entering the hip zone with an empty hand",in_x3);
			pWVar35 = pWStack_98._me_5__3.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Grip(pWVar35,true,0.0);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 2;
			break;
		case 2:
			this.__1__state = -1;
			pWVar35 = this._me_5__3.right;
			pUVar40 = pWVar35._Held_k__BackingField;
			pWVar38 = this._knife_5__4._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar40 == null) {
		code_r0x02a289e0:
				pUVar40 = 0x0;
			}
			else {
				bVar41 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar40.klass)._2).naturalAligment < bVar41) goto code_r0x02a289e0;
				if (((pUVar40.klass)._2).typeHierarchy [(ulong)bVar41 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar40 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar40,pWVar38);
			if (bVar4) {
				pWVar27 = pWStack_98._me_5__3.knife;
				pWVar38 = pWVar27.stowed;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar38,null);
				if (!bVar4) goto code_r0x02a2b644;
				pWVar27 = pWStack_98._me_5__3.knife;
				bVar4 = pWVar27._Draws_k__BackingField == pWStack_98._draws_5__8 + 1;
			}
			else {
		code_r0x02a2b644:
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"grip at the hip = knife drawn into the hand",in_x3);
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 3;
			break;
		case 3:
			this.__1__state = -1;
			pWVar38 = this._hipB_5__6.stowed;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar38,null);
			if (bVar4) {
				pWVar38 = pWStack_98._inB_5__5._Grabbable_k__BackingField;
				cVar25 = pWVar38._HeldElsewhere_k__BackingField;
			}
			else {
				cVar25 = '\0';
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,cVar25 != '\0',"B sees it in A's hand, sheath empty",in_x3);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Frames(10);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 4;
			break;
		case 4:
			this.__1__state = -1;
			pWVar35 = this._me_5__3.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Grip(pWVar35,false,0.0);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 5;
			break;
		case 5:
			this.__1__state = -1;
			pWVar38 = this._knife_5__4._Grabbable_k__BackingField;
			bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(pWVar38);
			if (bVar4) {
				pWVar27 = pWStack_98._me_5__3.knife;
				pWVar38 = pWVar27.stowed;
				pWVar42 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar38,pWVar42);
				if (!bVar4) goto code_r0x02a2a1c8;
				pWVar27 = pWStack_98._me_5__3.knife;
				bVar4 = 0 < pWVar27._Stows_k__BackingField;
			}
			else {
		code_r0x02a2a1c8:
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"let go at the hip = back in the sheath",in_x3);
			pWVar35 = pWStack_98._me_5__3.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Grip(pWVar35,true,0.0);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 6;
			break;
		case 6:
			this.__1__state = -1;
			pWVar35 = this._me_5__3.right;
			pUVar40 = pWVar35._Held_k__BackingField;
			pWVar38 = this._knife_5__4._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar40 == null) {
		code_r0x02a29008:
				pUVar40 = 0x0;
			}
			else {
				bVar41 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar40.klass)._2).naturalAligment < bVar41) goto code_r0x02a29008;
				if (((pUVar40.klass)._2).typeHierarchy [(ulong)bVar41 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar40 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar40,pWVar38);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"drawn again",in_x3);
			pWVar32 =  UnityEngine_Component.GetComponent<object>(pWStack_98._knife_5__4, Method_UnityEngine_Component_GetComponent<Knife>__);
			pWStack_98._k_5__9 = pWVar32;
			func_0x026009b8();
			pSVar17 = pWStack_98.A.players;
			pWVar19 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17,2,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__);
			pWStack_98._bInA_5__10 = pWVar19;
			func_0x026009b8();
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pUVar31 = pWVar19.root;
			rel_03.z = 1.0;
			rel_03.x = 3.0;
			rel_03.y = 0.0;
			UVar64 = Wardraft_Dev_ArmsTestKit_World.W(pWStack_98.B,rel_03);
			UnityEngine_Transform.set_position(pUVar31,UVar64);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Frames(6);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 7;
			break;
		case 7:
			this.__1__state = -1;
			pWVar19 = this._bInA_5__10;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar64 = Wardraft_Dev_ArmsTestKit.Part(pWVar19,1);
			pWVar35 = pWStack_98._me_5__3.right;
			pUVar31 = UnityEngine_Component.get_transform(pWVar35);
			UVar65 = UnityEngine_Transform.get_position(pUVar31);
			pUVar31 = pWStack_98._k_5__9.bladeTip;
			UVar63 = UnityEngine_Transform.get_position(pUVar31);
			pWVar19 = pWStack_98._me_5__3;
			fVar43 = UVar65.x - UVar63.x;
			fVar44 = UVar65.y - UVar63.y;
			fVar46 = UVar65.z - UVar63.z;
			fVar49 = UVar64.x + 0.0;
			fVar58 = UVar64.y + 0.0;
			fVar61 = UVar64.z + -0.35;
			(pWStack_98._fromTip_5__11).x = fVar43;
			(pWStack_98._fromTip_5__11).y = fVar44;
			(pWStack_98._fromTip_5__11).z = fVar46;
			(pWStack_98._start_5__12).x = fVar49;
			(pWStack_98._start_5__12).y = fVar58;
			(pWStack_98._start_5__12).z = fVar61;
			(pWStack_98._end_5__13).x = fVar49;
			(pWStack_98._end_5__13).y = fVar58;
			(pWStack_98._end_5__13).z = UVar64.z + 0.05;
			world_01.x = fVar49 + fVar43;
			world_01.y = fVar58 + fVar44;
			world_01.z = fVar61 + fVar46;
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar19.right,world_01);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 8;
			break;
		case 8:
			this.__1__state = -1;
			this._whoosh0_5__14 = this._k_5__9._Whooshes_k__BackingField;
			pWVar35 = this._me_5__3.right;
			fVar43 = (this._end_5__13).x;
			fVar44 = (this._end_5__13).y;
			fVar46 = (this._end_5__13).z;
			fVar61 = (this._fromTip_5__11).x;
			fVar58 = (this._fromTip_5__11).y;
			fVar49 = (this._fromTip_5__11).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_07;
			}
			b_03.x = fVar43 + fVar61;
			b_03.y = fVar44 + fVar58;
			b_03.z = fVar46 + fVar49;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_03,0.6,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 9;
			break;
		case 9:
			this.__1__state = -1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 10;
			break;
		case 10:
			this.__1__state = -1;
			SStack_e0._0_4_ = this._k_5__9._Hits_k__BackingField;
			if (SStack_e0._0_4_ == 0) {
				pWVar22 = this.B.combat;
				if (pWVar22._LocalDead_k__BackingField != false) goto code_r0x02a290c0;
				bVar4 = pWVar22._LocalHealth_k__BackingField == 100;
			}
			else {
		code_r0x02a290c0:
				bVar4 = false;
			}
			pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			pWVar22 = pWStack_98.B.combat;
			pSStack_140 =  CONCAT44(pSStack_140._4_4_,pWVar22._LocalHealth_k__BackingField);
			pIVar21 = func_0x02600b74(int_TypeInfo,&pSStack_140);
			pMVar24 = 0x0;
			pSVar16 = System_String.Format("slow push (0.7 m/s) into B: nothing (hits {0}, B HP {1})",pIVar18,pIVar21);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,pSVar16,pMVar24);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03, pWStack_98._k_5__9._Whooshes_k__BackingField == pWStack_98._whoosh0_5__14, "no whoosh on a slow move",pMVar24);
			pWVar35 = pWStack_98._me_5__3.right;
			fVar44 = (pWStack_98._start_5__12).y;
			fVar46 = (pWStack_98._start_5__12).z;
			fVar58 = (pWStack_98._fromTip_5__11).x;
			fVar49 = (pWStack_98._fromTip_5__11).y;
			fVar61 = (pWStack_98._fromTip_5__11).z;
			fVar43 = (pWStack_98._start_5__12).x;
			pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar51 = (pUVar30.rightVector).x;
			fVar62 = (pUVar30.rightVector).y;
			fVar50 = (pUVar30.rightVector).z;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			world_02.x = fVar43 + fVar58 + fVar51 * 0.2;
			world_02.y = fVar44 + fVar49 + fVar62 * 0.2;
			world_02.z = fVar46 + fVar61 + fVar50 * 0.2;
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar35,world_02);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0xb;
			break;
		case 0xb:
			this.__1__state = -1;
			pWVar35 = this._me_5__3.right;
			fVar44 = (this._end_5__13).x;
			fVar46 = (this._end_5__13).y;
			fVar58 = (this._end_5__13).z;
			fVar49 = (this._fromTip_5__11).x;
			fVar61 = (this._fromTip_5__11).y;
			fVar43 = (this._fromTip_5__11).z;
			pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar51 = (pUVar30.rightVector).x;
			fVar62 = (pUVar30.rightVector).y;
			fVar50 = (pUVar30.rightVector).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_03;
			}
			b.x = (fVar44 + fVar49) - fVar51 * 0.2;
			b.y = (fVar46 + fVar61) - fVar62 * 0.2;
			b.z = (fVar58 + fVar43) - fVar50 * 0.2;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b,0.08,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0xc;
			break;
		case 0xc:
			this.__1__state = -1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.25);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0xd;
			break;
		case 0xd:
			this.__1__state = -1;
			if (this._k_5__9._Hits_k__BackingField == 1) {
				pWVar22 = this.B.combat;
				if (pWVar22._LocalDead_k__BackingField == false) goto code_r0x02a2a2e0;
				if (pWVar22._LocalKilledBy_k__BackingField == 1) {
					bVar4 = pWVar22._LocalDeathCause_k__BackingField == 1;
				}
				else {
					bVar4 = false;
				}
			}
			else {
		code_r0x02a2a2e0:
				bVar4 = false;
			}
			pSVar13 = func_0x02600adc(object___TypeInfo,4);
			SStack_e0._0_4_ = pWStack_98._k_5__9._LastSwingSpeed_k__BackingField;
			pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[0] = pIVar18;
			func_0x026009b8(pSVar13.m_Items,pIVar18);
			pWVar22 = pWStack_98.B.combat;
			iStack_b0 = CONCAT31(iStack_b0._1_3_,pWVar22._LocalDead_k__BackingField);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&iStack_b0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[1] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 1,pIVar18);
			pWVar22 = pWStack_98.B.combat;
			pSStack_140 =  CONCAT44(pSStack_140._4_4_,pWVar22._LocalKilledBy_k__BackingField);
			pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_140);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[2] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 2,pIVar18);
			pWVar22 = pWStack_98.B.combat;
			abStack_ac[0] = pWVar22._LocalDeathCause_k__BackingField;
			pIVar18 = func_0x02600b74(Wardraft_Combat_DamageCause_TypeInfo,abStack_ac);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[3] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar18);
			pSVar16 = System_String.Format("fast slash ({0:F1} m/s) = one-hit kill (B dead {1}, killed by {2}, cause {3})",pSVar13);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,pSVar16,in_x3);
			iVar6 = pWStack_98._k_5__9._Whooshes_k__BackingField;
			iVar2 = pWStack_98._whoosh0_5__14;
			pSStack_1a0 = CONCAT44(pSStack_1a0._4_4_,iVar6 - iVar2);
			pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_1a0);
			pSVar16 = System_String.Format("whoosh on the fast swing ({0})",pIVar18);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,iVar2 < iVar6,pSVar16,in_x3);
			pWVar22 = pWStack_98.A.combat;
			pWVar8 = pWVar22.Stats;
			pWVar7 = Wardraft_Combat_MatchStats.Of(pWVar8,1);
			if (pWVar7.kills == 1) {
				pWVar22 = pWStack_98.C.combat;
				pWVar8 = pWVar22.Stats;
				pWVar7 = Wardraft_Combat_MatchStats.Of(pWVar8,2);
				bVar4 = pWVar7.deaths == 1;
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"kill counted for A everywhere",in_x3);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.C);
			pUVar31 = pWVar19.root;
			rel_02.z = 1.0;
			rel_02.x = 1.6;
			rel_02.y = 0.0;
			UVar64 = Wardraft_Dev_ArmsTestKit_World.W(pWStack_98.C,rel_02);
			UnityEngine_Transform.set_position(pUVar31,UVar64);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Frames(6);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0xe;
			break;
		case 0xe:
			this.__1__state = -1;
			pSVar17 = this.A.players;
			pWVar19 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17,3,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar64 = Wardraft_Dev_ArmsTestKit.Part(pWVar19,3);
			pWVar19 = pWStack_98._me_5__3;
			(pWStack_98._arm_5__15).x = UVar64.x;
			(pWStack_98._arm_5__15).y = UVar64.y;
			(pWStack_98._arm_5__15).z = UVar64.z;
			world.x = UVar64.x + 0.0 + (pWStack_98._fromTip_5__11).x;
			world.y = UVar64.y + 0.3 + (pWStack_98._fromTip_5__11).y;
			world.z = UVar64.z + 0.0 + (pWStack_98._fromTip_5__11).z;
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar19.right,world);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0xf;
			break;
		case 0xf:
			this.__1__state = -1;
			pWVar35 = this._me_5__3.right;
			fVar43 = (this._arm_5__15).x;
			fVar44 = (this._arm_5__15).y;
			fVar46 = (this._arm_5__15).z;
			fVar61 = (this._fromTip_5__11).x;
			fVar58 = (this._fromTip_5__11).y;
			fVar49 = (this._fromTip_5__11).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_05;
			}
			b_01.x = fVar43 + fVar61;
			b_01.z = fVar46 + fVar49;
			b_01.y = fVar44 + -0.15 + fVar58;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_01,0.08,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x10;
			break;
		case 0x10:
			this.__1__state = -1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.25);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x11;
			break;
		case 0x11:
			this.__1__state = -1;
			pWVar22 = this.C.combat;
			if (pWVar22._LocalDead_k__BackingField == false) {
				bVar4 = false;
			}
			else {
				bVar4 = pWVar22._LocalDeathCause_k__BackingField == 1;
			}
			SStack_e0.hasValue = pWVar22._LocalDead_k__BackingField;
			pIVar18 = func_0x02600b74(bool_TypeInfo,&SStack_e0);
			pSVar16 = System_String.Format("forearm hit = kill too (C dead {0})",pIVar18);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,pSVar16,in_x3);
			pWStack_98._hits0_5__16 = pWStack_98._k_5__9._Hits_k__BackingField;
			pWVar19 = pWStack_98._me_5__3;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar64 = Wardraft_Dev_ArmsTestKit.Part(pWVar19,1);
			pWVar19 = pWStack_98._me_5__3;
			(pWStack_98._own_5__17).x = UVar64.x;
			(pWStack_98._own_5__17).y = UVar64.y;
			(pWStack_98._own_5__17).z = UVar64.z;
			world_04.y = UVar64.y + 0.0 + (pWStack_98._fromTip_5__11).y;
			world_04.x = UVar64.x + 0.3 + (pWStack_98._fromTip_5__11).x;
			world_04.z = UVar64.z + 0.2 + (pWStack_98._fromTip_5__11).z;
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar19.right,world_04);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x12;
			break;
		case 0x12:
			this.__1__state = -1;
			pWVar35 = this._me_5__3.right;
			fVar43 = (this._own_5__17).x;
			fVar44 = (this._own_5__17).y;
			fVar46 = (this._own_5__17).z;
			fVar58 = (this._fromTip_5__11).x;
			fVar49 = (this._fromTip_5__11).y;
			fVar61 = (this._fromTip_5__11).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_06;
			}
			b_02.y = fVar44 + fVar49;
			b_02.z = fVar46 + fVar61;
			b_02.x = fVar43 + -0.1 + fVar58;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_02,0.06,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x13;
			break;
		case 0x13:
			this.__1__state = -1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x14;
			break;
		case 0x14:
			this.__1__state = -1;
			if (this._k_5__9._Hits_k__BackingField == this._hits0_5__16) {
				pWVar22 = this.A.combat;
				if (pWVar22._LocalHealth_k__BackingField != 100) goto code_r0x02a29ed0;
				pWVar28 = this._me_5__3.state;
				pWVar29 = pWVar28.hitboxes;
				bVar41 = pWVar29._Enabled_k__BackingField ^ 1;
			}
			else {
		code_r0x02a29ed0:
				bVar41 = 0;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar41 != 0,"slashing your own body: nothing (own hitboxes off, never yourself)",in_x3);
			pWVar22 = pWStack_98.B.combat;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar22,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pWVar22 = pWStack_98.C.combat;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar22,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.5);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x15;
			break;
		case 0x15:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			pWVar36 = pWVar19.knife.mine;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
				pWVar38 = pWVar19.knife.stowed;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar38,null);
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"B respawned with a knife in the sheath",in_x3);
			pWVar34 = pWStack_98._s_5__2;
			iVar6 = pWVar34.damage;
			pWStack_98.__1__state = -3;
			pWStack_98._dmg0_5__28 = iVar6;
			pWVar34.damage = 1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pUVar31 = pWVar19.root;
			rel_01.z = 1.0;
			rel_01.x = 3.0;
			rel_01.y = 0.0;
			UVar64 = Wardraft_Dev_ArmsTestKit_World.W(pWStack_98.B,rel_01);
			UnityEngine_Transform.set_position(pUVar31,UVar64);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Frames(6);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x16;
			break;
		case 0x16:
			this.__1__state = -3;
			pWVar19 = this._bInA_5__10;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar64 = Wardraft_Dev_ArmsTestKit.Part(pWVar19,1);
			pWVar32 = pWStack_98._k_5__9;
			fVar43 = UVar64.x + 0.0;
			fVar44 = UVar64.y + 0.0;
			fVar46 = UVar64.z + -0.35;
			(pWStack_98._st_5__29).x = fVar43;
			(pWStack_98._st_5__29).y = fVar44;
			(pWStack_98._st_5__29).z = fVar46;
			(pWStack_98._en_5__30).x = fVar43;
			(pWStack_98._en_5__30).y = fVar44;
			(pWStack_98._en_5__30).z = UVar64.z + 0.04;
			pWStack_98._h0_5__31 = pWVar32._Hits_k__BackingField;
			pWVar22 = pWStack_98.B.combat;
			pWStack_98._hp0_5__32 = pWVar22._LocalHealth_k__BackingField;
			world_03.x = fVar43 + (pWStack_98._fromTip_5__11).x;
			world_03.y = fVar44 + (pWStack_98._fromTip_5__11).y;
			world_03.z = fVar46 + (pWStack_98._fromTip_5__11).z;
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWStack_98._me_5__3.right,world_03);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x17;
			break;
		case 0x17:
			this.__1__state = -3;
			fVar43 = UnityEngine_Time.get_time();
			pWStack_98._ts0_5__33 = fVar43;
			pWStack_98._i_5__36 = 0;
			method = extraout_x1_10;
			this = pWStack_98;
		code_r0x02a297a4:
			pWVar35 = this._me_5__3.right;
			fVar43 = (this._en_5__30).x;
			fVar44 = (this._en_5__30).y;
			fVar46 = (this._en_5__30).z;
			fVar61 = (this._fromTip_5__11).x;
			fVar58 = (this._fromTip_5__11).y;
			fVar49 = (this._fromTip_5__11).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_11;
			}
			b_05.x = fVar43 + fVar61;
			b_05.y = fVar44 + fVar58;
			b_05.z = fVar46 + fVar49;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_05,0.05,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x18;
			break;
		case 0x18:
			this.__1__state = -3;
			pWVar35 = this._me_5__3.right;
			fVar43 = (this._st_5__29).x;
			fVar44 = (this._st_5__29).y;
			fVar46 = (this._st_5__29).z;
			fVar61 = (this._fromTip_5__11).x;
			fVar58 = (this._fromTip_5__11).y;
			fVar49 = (this._fromTip_5__11).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_04;
			}
			b_00.x = fVar43 + fVar61;
			b_00.y = fVar44 + fVar58;
			b_00.z = fVar46 + fVar49;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_00,0.05,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x19;
			break;
		case 0x19:
			this.__1__state = -3;
			iVar6 = this._i_5__36 + 1;
			this._i_5__36 = iVar6;
			if (iVar6 < 10) goto code_r0x02a297a4;
			fVar43 = UnityEngine_Time.get_time();
			pWStack_98._took_5__34 = fVar43 - pWStack_98._ts0_5__33;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.3);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x1a;
			break;
		case 0x1a:
			this.__1__state = -3;
			if (this._k_5__9._Hits_k__BackingField - this._h0_5__31 == 10) {
				pWVar22 = this.B.combat;
				if (pWVar22._LocalHealth_k__BackingField != this._hp0_5__32 + -10) goto code_r0x02a29f88;
				bVar41 = pWVar22._LocalDead_k__BackingField ^ 1;
			}
			else {
		code_r0x02a29f88:
				bVar41 = 0;
			}
			pSVar13 = func_0x02600adc(object___TypeInfo,4);
			SStack_e0._0_4_ = pWStack_98._took_5__34;
			pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[0] = pIVar18;
			func_0x026009b8(pSVar13.m_Items,pIVar18);
			pSStack_140 =  CONCAT44(pSStack_140._4_4_, pWStack_98._k_5__9._Hits_k__BackingField - pWStack_98._h0_5__31);
			pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_140);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[1] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 1,pIVar18);
			pSStack_1a0 = CONCAT44(pSStack_1a0._4_4_,pWStack_98._hp0_5__32);
			pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_1a0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[2] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 2,pIVar18);
			pWVar22 = pWStack_98.B.combat;
			iStack_b0 = pWVar22._LocalHealth_k__BackingField;
			pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_b0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[3] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar18);
			pSVar16 = System_String.Format("FP9b 10 fast stabs in {0:F2} s = {1} hits, B HP {2} -> {3} (no cooldown)",pSVar13);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar41 != 0,pSVar16,in_x3);
			pWStack_98._h1_5__35 = pWStack_98._k_5__9._Hits_k__BackingField;
			pWVar35 = pWStack_98._me_5__3.right;
			fVar43 = (pWStack_98._en_5__30).x;
			fVar44 = (pWStack_98._en_5__30).y;
			fVar46 = (pWStack_98._en_5__30).z;
			fVar61 = (pWStack_98._fromTip_5__11).x;
			fVar58 = (pWStack_98._fromTip_5__11).y;
			fVar49 = (pWStack_98._fromTip_5__11).z;
			pMVar24 = extraout_x1_14;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_15;
			}
			b_08.x = fVar43 + fVar61;
			b_08.y = fVar44 + fVar58;
			b_08.z = fVar46 + fVar49;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_08,0.05,pMVar24);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x1b;
			break;
		case 0x1b:
			this.__1__state = -3;
			this._i_5__36 = 0;
		code_r0x02a298a8:
			pWVar35 = this._me_5__3.right;
			fVar46 = (this._en_5__30).x;
			fVar58 = (this._en_5__30).y;
			fVar43 = (this._en_5__30).z;
			fVar61 = (this._fromTip_5__11).x;
			fVar49 = (this._fromTip_5__11).y;
			fVar44 = (this._fromTip_5__11).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_13;
			}
			b_07.x = fVar46 + fVar61 + 0.03;
			b_07.y = fVar58 + fVar49 + 0.02;
			b_07.z = fVar43 + fVar44 + -0.04;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_07,0.05,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x1c;
			break;
		case 0x1c:
			this.__1__state = -3;
			pWVar35 = this._me_5__3.right;
			fVar43 = (this._en_5__30).x;
			fVar44 = (this._en_5__30).y;
			fVar46 = (this._en_5__30).z;
			fVar61 = (this._fromTip_5__11).x;
			fVar58 = (this._fromTip_5__11).y;
			fVar49 = (this._fromTip_5__11).z;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_12;
			}
			b_06.x = fVar43 + fVar61;
			b_06.y = fVar44 + fVar58;
			b_06.z = fVar46 + fVar49;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_06,0.05,method);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x1d;
			break;
		case 0x1d:
			this.__1__state = -3;
			iVar6 = this._i_5__36 + 1;
			this._i_5__36 = iVar6;
			if (iVar6 < 6) goto code_r0x02a298a8;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x1e;
			break;
		case 0x1e:
			this.__1__state = -3;
			iVar6 = this._k_5__9._Hits_k__BackingField - this._h1_5__35;
			SStack_e0._0_4_ = iVar6;
			pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			pSVar16 = System_String.Format("FP9b a blade resting / moving inside the body = one hit per stab ({0})",pIVar18);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,iVar6 == 1,pSVar16,in_x3);
			pWVar35 = pWStack_98._me_5__3.right;
			fVar43 = (pWStack_98._st_5__29).x;
			fVar44 = (pWStack_98._st_5__29).y;
			fVar46 = (pWStack_98._st_5__29).z;
			fVar61 = (pWStack_98._fromTip_5__11).x;
			fVar58 = (pWStack_98._fromTip_5__11).y;
			fVar49 = (pWStack_98._fromTip_5__11).z;
			pMVar24 = extraout_x1_08;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_09;
			}
			b_04.x = fVar43 + fVar61;
			b_04.y = fVar44 + fVar58;
			b_04.z = fVar46 + fVar49;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.Sweep(pWVar35,b_04,0.1,pMVar24);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x1f;
			break;
		case 0x1f:
			*(undefined8 *)&(this._st_5__29).z = 0;
			(this._st_5__29).x = 0.0;
			(this._st_5__29).y = 0.0;
			(this._en_5__30).y = 0.0;
			(this._en_5__30).z = 0.0;
			this.__1__state = -1;
			this._s_5__2.damage = this._dmg0_5__28;
			pWVar22 = this.B.combat;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar22,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.3);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x20;
			break;
		case 0x20:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.C);
			pUVar31 = pWVar19.root;
			rel.z = 4.5;
			rel.x = 3.0;
			rel.y = 0.0;
			UVar64 = Wardraft_Dev_ArmsTestKit_World.W(pWStack_98.C,rel);
			UnityEngine_Transform.set_position(pUVar31,UVar64);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Frames(6);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x21;
			break;
		case 0x21:
			this.__1__state = -1;
			pSVar17 = this.A.players;
			pWVar19 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17,3,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar64 = Wardraft_Dev_ArmsTestKit.Part(pWVar19,1);
			pWVar19 = pWStack_98._me_5__3;
			(pWStack_98._target_5__18).x = UVar64.x;
			(pWStack_98._target_5__18).y = UVar64.y;
			(pWStack_98._target_5__18).z = UVar64.z;
			pWVar35 = pWVar19.right;
			UVar64 = UnityEngine_Transform.get_position(pWVar19.head);
			world_00.x = UVar64.x + 0.25;
			world_00.y = UVar64.y + -0.1;
			world_00.z = UVar64.z + 0.2;
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar35,world_00);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x22;
			break;
		case 0x22:
			this.__1__state = -1;
			pWVar35 = this._me_5__3.right;
			fVar43 = (this._target_5__18).x;
			fVar44 = (this._target_5__18).y;
			fVar46 = (this._target_5__18).z;
			pUVar31 = UnityEngine_Component.get_transform(pWVar35);
			UVar64 = UnityEngine_Transform.get_position(pUVar31);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar22 = pWStack_98.C.combat;
			pWVar8 = pWVar22.Stats;
			pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar58 = (pUVar30.upVector).x;
			fVar61 = (pUVar30.upVector).y;
			fVar49 = (pUVar30.upVector).z;
			pWVar7 = Wardraft_Combat_MatchStats.Of(pWVar8,3);
			pWStack_98._deaths_5__19 = pWVar7.deaths;
			pWVar19 = pWStack_98._me_5__3;
			pMVar24 = extraout_x1_00;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar24 = extraout_x1_01;
			}
			fVar43 = fVar43 - UVar64.x;
			fVar44 = fVar44 - UVar64.y;
			fVar46 = fVar46 - UVar64.z;
			fVar51 = SQRT(fVar46 * fVar46 + fVar43 * fVar43 + fVar44 * fVar44);
			fVar50 = (fVar51 * 4.905) / 9.0;
			velocity.y = (fVar44 / fVar51) * 9.0 + fVar50 * fVar61;
			fVar49 = fVar50 * fVar49;
			velocity.x = (fVar43 / fVar51) * 9.0 + fVar50 * fVar58;
			velocity.z = (fVar46 / fVar51) * 9.0 + fVar49;
			pSVar20 = Wardraft_Dev_KnifeSelfTest.ThrowMoving(pWVar19,velocity,fVar49,pMVar24);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x23;
			break;
		case 0x23:
			this.__1__state = -1;
			pWVar38 = this._knife_5__4._Grabbable_k__BackingField;
			pUVar12 = pWVar38.body;
			UVar64 = UnityEngine_Rigidbody.get_velocity(pUVar12);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_98._releaseSpeed_5__20 = SQRT(UVar64.z * UVar64.z + UVar64.x * UVar64.x + UVar64.y * UVar64.y);
			UVar64 = UnityEngine_Rigidbody.get_worldCenterOfMass(pUVar12);
			fVar43 = (pWStack_98._target_5__18).x;
			fVar44 = (pWStack_98._target_5__18).y;
			fVar46 = (pWStack_98._target_5__18).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar58 = pWStack_98._releaseSpeed_5__20;
			fVar43 = fVar43 - UVar64.x;
			fVar44 = fVar44 - UVar64.y;
			fVar46 = fVar46 - UVar64.z;
			pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar58 = SQRT(fVar43 * fVar43 + fVar44 * fVar44 + fVar46 * fVar46) / fVar58;
			fVar49 = fVar58 * 4.905;
			value.x = fVar43 / fVar58 + fVar49 * (pUVar30.upVector).x;
			value.y = fVar44 / fVar58 + fVar49 * (pUVar30.upVector).y;
			value.z = fVar46 / fVar58 + fVar49 * (pUVar30.upVector).z;
			UnityEngine_Rigidbody.set_velocity(pUVar12,value);
			UVar64 = UnityEngine_Rigidbody.get_angularVelocity(pUVar12);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
			bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar38);
			fVar43 = SQRT(UVar64.z * UVar64.z + UVar64.x * UVar64.x + UVar64.y * UVar64.y);
			if (bVar4) {
		code_r0x02a28110:
				bVar4 = false;
			}
			else {
				if (fVar43 < pWStack_98._s_5__2.minSpin * 0.9) goto code_r0x02a28110;
				UVar64 = UnityEngine_Rigidbody.get_angularVelocity(pUVar12);
				fVar58 = UVar64.z;
				fVar46 = UVar64.y;
				fVar44 = UVar64.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar49 = SQRT(fVar58 * fVar58 + fVar44 * fVar44 + fVar46 * fVar46);
				if (fVar49 <= 1e-05) {
					pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar44 = (pUVar30.zeroVector).x;
					fVar46 = (pUVar30.zeroVector).y;
					fVar58 = (pUVar30.zeroVector).z;
				}
				else {
					fVar44 = fVar44 / fVar49;
					fVar46 = fVar46 / fVar49;
					fVar58 = fVar58 / fVar49;
				}
				pUVar31 = UnityEngine_Component.get_transform(pWStack_98._knife_5__4);
				UVar64 = UnityEngine_Transform.get_right(pUVar31);
				bVar4 = 0.96 < ABS(fVar58 * UVar64.z + fVar44 * UVar64.x + fVar46 * UVar64.y);
			}
			SStack_e0._0_4_ = fVar43;
			pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			pSVar16 = System_String.Format("thrown: spins end over end around the blade's flat axis ({0:F1} rad/s)",pIVar18);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,pSVar16,in_x3);
			fVar43 = UnityEngine_Time.get_time();
			pWStack_98._t0_5__21 = fVar43;
			pWStack_98._closest_5__22 = 99.0;
			pWStack_98._hitsBefore_5__23 = pWStack_98._k_5__9._Hits_k__BackingField;
			goto code_r0x02a2c278;
		case 0x24:
			this.__1__state = -1;
		code_r0x02a2c278:
			fVar43 = UnityEngine_Time.get_time();
			if (fVar43 - pWStack_98._t0_5__21 < 1.5) {
				pWVar22 = pWStack_98.C.combat;
				if (pWVar22._LocalDead_k__BackingField == false) {
					pUVar31 = pWStack_98._k_5__9.bladeTip;
					fVar43 = pWStack_98._closest_5__22;
					UVar64 = UnityEngine_Transform.get_position(pUVar31);
					fVar44 = (pWStack_98._target_5__18).x;
					fVar46 = (pWStack_98._target_5__18).y;
					fVar58 = (pWStack_98._target_5__18).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar44 = UVar64.x - fVar44;
					fVar46 = UVar64.y - fVar46;
					fVar58 = UVar64.z - fVar58;
					fVar44 = SQRT(fVar58 * fVar58 + fVar44 * fVar44 + fVar46 * fVar46);
					if (fVar44 <= fVar43) {
						fVar43 = fVar44;
					}
					pWStack_98.__2__current = 0x0;
					pWStack_98._closest_5__22 = fVar43;
					func_0x026009b8(&pWStack_98.__2__current,0);
					iVar6 = 0x24;
					break;
				}
			}
			pSVar37 = __this_03.report;
			SStack_e0._0_4_ = pWStack_98._releaseSpeed_5__20;
			pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			pSStack_140 = CONCAT44(pSStack_140._4_4_,pWStack_98._closest_5__22 * 100.0);
			pIVar21 = func_0x02600b74(float_TypeInfo,&pSStack_140);
			pSStack_1a0 =  CONCAT44(pSStack_1a0._4_4_, pWStack_98._k_5__9._Hits_k__BackingField - pWStack_98._hitsBefore_5__23);
			arg2 = func_0x02600b74(int_TypeInfo,&pSStack_1a0);
			pSVar16 = System_String.Format("    (throw: {0:F1} m/s at release, tip passed {1:F0} cm from C's chest, knife hits {2})",pIVar18,pIVar21,arg2);
			System_Text_StringBuilder.AppendLine(pSVar37,pSVar16);
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.15);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x25;
			break;
		case 0x25:
			pWVar39 = this.C;
			this.__1__state = -1;
			pWVar22 = pWVar39.combat;
			if ((pWVar22._LocalDead_k__BackingField == false) || (pWVar22._LocalKilledBy_k__BackingField != 1)) {
				bVar4 = false;
			}
			else {
				pWVar7 = Wardraft_Combat_MatchStats.Of(pWVar22.Stats,3);
				pWVar39 = pWStack_98.C;
				bVar4 = pWVar7.deaths == pWStack_98._deaths_5__19 + 1;
			}
			iStack_b0 = pWVar39.combat._LocalKilledBy_k__BackingField;
			pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_b0);
			pSVar16 = System_String.Format("thrown knife kills C (credit A: {0})",pIVar18);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,pSVar16,in_x3);
			pWVar22 = pWStack_98.C.combat;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar22,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.C);
			pUVar31 = pWVar19.root;
			UVar64.z = -3.0;
			UVar64.x = 9.0;
			UVar64.y = 0.0;
			UVar64 = Wardraft_Dev_ArmsTestKit_World.W(pWStack_98.C,UVar64);
			UnityEngine_Transform.set_position(pUVar31,UVar64);
			UVar65.z = 6.0;
			UVar65.x = 3.0;
			UVar65.y = 1.5;
			UVar63.z = 0.4;
			UVar63.x = 3.0;
			UVar63.y = 3.0;
			Wardraft_Dev_ArmsTestKit.Block(__this_03.kit,"Wood",UVar65,UVar63,2);
			rel_00.z = 6.0;
			rel_00.x = -3.0;
			rel_00.y = 1.5;
			size.z = 0.4;
			size.x = 3.0;
			size.y = 3.0;
			Wardraft_Dev_ArmsTestKit.Block(__this_03.kit,"Concrete",rel_00,size,1);
			pSVar33 =  func_0x02600adc(System_ValueTuple<string,_Vector3,_Vector3,_SurfaceType,_float>___TypeInfo,3);
			pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
			uStack_c0 = 0;
			uStack_d8 = 0;
			SStack_e0.hasValue = false;
			SStack_e0._1_3_ = 0;
			SStack_e0.value = 0;
			uStack_c8 = 0;
			uStack_d0 = 0;
			FUN_03d1738c(0x40400000,0x3fcccccd,0x4089999a,(pUVar30.forwardVector).x, (pUVar30.forwardVector).y,(pUVar30.forwardVector).z,0x40b9999a,&SStack_e0, "wood wall",2, Method_System_ValueTuple<string,_Vector3,_Vector3,_SurfaceType,_float>__ctor__);
			uStack_108 = uStack_d8;
			SStack_110 = SStack_e0;
			uStack_f8 = uStack_c8;
			uStack_100 = uStack_d0;
			uStack_f0 = uStack_c0;
			pSVar33[0].Item4 = (undefined4)uStack_c0;
			pSVar33[0].Item5 = (float)uStack_c0._4_4_;
			pSVar33[0].Item2.x = (float)(undefined4)uStack_d8;
			pSVar33[0].Item2.y = (float)uStack_d8._4_4_;
			pSVar33[0].Item1 = SStack_e0;
			pSVar33[0].Item3.y = (float)(undefined4)uStack_c8;
			pSVar33[0].Item3.z = (float)uStack_c8._4_4_;
			*(undefined8 *)&pSVar33[0].Item2.z = uStack_d0;
			func_0x026009b8(pSVar33.m_Items,0);
			pUVar30 = UnityEngine_Vector3_TypeInfo.static_fields;
			uStack_120 = 0;
			uStack_138 = 0;
			pSStack_140 = 0x0;
			uStack_128 = 0;
			uStack_130 = 0;
			FUN_03d1738c(0xc0400000,0x3fcccccd,0x4089999a,(pUVar30.forwardVector).x, (pUVar30.forwardVector).y,(pUVar30.forwardVector).z,0x40b9999a,&pSStack_140, "concrete wall",1, Method_System_ValueTuple<string,_Vector3,_Vector3,_SurfaceType,_float>__ctor__);
			uStack_168 = uStack_138;
			pSStack_170 = pSStack_140;
			uStack_158 = uStack_128;
			uStack_160 = uStack_130;
			uStack_150 = uStack_120;
			pSVar33[1].Item4 = (undefined4)uStack_120;
			pSVar33[1].Item5 = (float)uStack_120._4_4_;
			pSVar33[1].Item3.y = (float)(undefined4)uStack_128;
			pSVar33[1].Item3.z = (float)uStack_128._4_4_;
			*(undefined8 *)&pSVar33[1].Item2.z = uStack_130;
			pSVar33[1].Item2.x = (float)(undefined4)uStack_138;
			pSVar33[1].Item2.y = (float)uStack_138._4_4_;
			pSVar33[1].Item1 = pSStack_140;
			func_0x026009b8(pSVar33.m_Items + 1,0);
			uStack_180 = 0;
			uStack_198 = 0;
			pSStack_1a0 = 0x0;
			uStack_188 = 0;
			uStack_190 = 0;
			pSVar16 = 0x4;
			FUN_03d1738c(0,0x3fb33333,0x40200000,0,0xbf800000,0x3e800000,0x42c60000,&pSStack_1a0, "snow ground",4, Method_System_ValueTuple<string,_Vector3,_Vector3,_SurfaceType,_float>__ctor__);
			uStack_1c8 = uStack_198;
			pSStack_1d0 = pSStack_1a0;
			uStack_1b8 = uStack_188;
			uStack_1c0 = uStack_190;
			uStack_1b0 = uStack_180;
			pSVar33[2].Item4 = (undefined4)uStack_180;
			pSVar33[2].Item5 = (float)uStack_180._4_4_;
			pSVar33[2].Item2.x = (float)(undefined4)uStack_198;
			pSVar33[2].Item2.y = (float)uStack_198._4_4_;
			pSVar33[2].Item1 = pSStack_1a0;
			pSVar33[2].Item3.y = (float)(undefined4)uStack_188;
			pSVar33[2].Item3.z = (float)uStack_188._4_4_;
			*(undefined8 *)&pSVar33[2].Item2.z = uStack_190;
			func_0x026009b8(pSVar33.m_Items + 2,0);
			pWStack_98.__7__wrap36 = pSVar33;
			func_0x026009b8(&pWStack_98.__7__wrap36,pSVar33);
			iVar6 = 0;
			pWStack_98._dmg0_5__28 = 0;
			goto code_r0x02a2a8fc;
		case 0x26:
			this.__1__state = -1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.3);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x27;
			break;
		case 0x27:
			pWVar11 = this.__8__1;
			this.__1__state = -1;
			pWVar11.hit = false;
			__this_00 =  func_0x02600c80(System_Action<SurfaceType,_Vector3,_float>_TypeInfo);
			System_Action<Int32Enum,_Vector3,_float>.ctor(__this_00,pWVar11, (longlong)Method_Wardraft_Dev_KnifeSelfTest_<>c__DisplayClass20_0_<Body>b__0__, 0x0);
			pWStack_98._onImpact_5__38 = __this_00;
			func_0x026009b8(&pWStack_98._onImpact_5__38,__this_00);
			pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
			pWVar10 = pWVar38._ImpactSounds_k__BackingField;
			pMVar24 = 0x0;
			Wardraft_Interaction_ItemImpactSounds.add_Impact(pWVar10,pWStack_98._onImpact_5__38);
			pWVar19 = pWStack_98._me_5__3;
			pWVar36 = pWStack_98._knife_5__4;
			UVar64 = Wardraft_Dev_ArmsTestKit_World.W(pWStack_98.A,(pWStack_98.__8__1.th).Item2);
			UVar65 = (pWStack_98.__8__1.th).Item3;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_KnifeSelfTest.PointThrow(pWVar19,pWVar36,UVar64,UVar65,9.0,pMVar24);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x28;
			break;
		case 0x28:
			this.__1__state = -1;
			pWVar38 = this._knife_5__4._Grabbable_k__BackingField;
			this._kb_5__39 = pWVar38.body;
			func_0x026009b8(&this._kb_5__39);
			pWStack_98._everFrozen_5__40 = false;
			fVar43 = UnityEngine_Time.get_time();
			pWStack_98._took_5__34 = fVar43 + 1.6;
			goto code_r0x02a28d3c;
		case 0x29:
			this.__1__state = -1;
		code_r0x02a28d3c:
			fVar43 = UnityEngine_Time.get_time();
			uVar45 = 0;
			if (pWStack_98._took_5__34 <= fVar43) {
				pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
				pWVar10 = pWVar38._ImpactSounds_k__BackingField;
				Wardraft_Interaction_ItemImpactSounds.remove_Impact(pWVar10,pWStack_98._onImpact_5__38);
				pUVar31 = pWStack_98._k_5__9.bladeTip;
				UVar64 = UnityEngine_Transform.get_position(pUVar31);
				uVar23 = CONCAT44(uVar45,UVar64.y);
				if (pWStack_98.A == null) {
					ThrowNullReferenceException(UVar64.x,uVar23);
				}
				if (pWStack_98._knife_5__4 == null) {
					ThrowNullReferenceException(UVar64.x,uVar23);
				}
				fVar43 = (pWStack_98.A.origin).z;
				pUVar31 = UnityEngine_Component.get_transform(pWStack_98._knife_5__4);
				uVar45 = (undefined4)((ulong)uVar23 >> 0x20);
				UVar65 = UnityEngine_Transform.get_position(pUVar31);
				uVar47 = CONCAT44(uVar48,UVar65.z);
				uVar23 = CONCAT44(uVar45,UVar65.y);
				if (pWStack_98.A == null) {
					ThrowNullReferenceException(UVar65.x,uVar23,uVar47);
				}
				if (pWStack_98.__8__1 == null) {
					ThrowNullReferenceException(UVar65.x,uVar23,uVar47);
				}
				fVar44 = (pWStack_98.A.origin).y;
				fVar46 = UVar65.y - fVar44;
				if ((pWStack_98.__8__1.hit == false) || (pWStack_98._everFrozen_5__40 != false)) {
		code_r0x02a29ce8:
					bVar4 = false;
				}
				else {
					if (pWStack_98._kb_5__39 == null) {
						ThrowNullReferenceException(fVar44,uVar23,uVar47);
					}
					bVar4 = UnityEngine_Rigidbody.get_isKinematic(pWStack_98._kb_5__39);
					if (bVar4) {
						bVar4 = false;
					}
					else {
						pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
						if (pWVar38.holdStill == false) {
							if ((pWStack_98.__8__1.th).Item5 <= UVar64.z - fVar43) goto code_r0x02a29ce8;
							bVar4 = fVar46 < 0.25;
						}
						else {
							bVar4 = false;
						}
					}
				}
				pSVar13 = func_0x02600adc(object___TypeInfo,4);
				pSVar16 = (pWStack_98.__8__1.th).Item1;
				pSVar13[0] = pSVar16;
				func_0x026009b8(pSVar13.m_Items,pSVar16);
				pSStack_140 = CONCAT71(pSStack_140._1_7_,pWStack_98.__8__1.hit);
				pIVar18 = func_0x02600b74(bool_TypeInfo,&pSStack_140);
				pSVar13[1] = pIVar18;
				func_0x026009b8(pSVar13.m_Items + 1,pIVar18);
				pSStack_1a0 =  (CONCAT71(pSStack_1a0._1_7_,pWStack_98._everFrozen_5__40) ^ 1);
				pIVar18 = func_0x02600b74(bool_TypeInfo,&pSStack_1a0);
				pSVar13[2] = pIVar18;
				func_0x026009b8(pSVar13.m_Items + 2,pIVar18);
				SStack_e0._0_4_ = fVar46 * 100.0;
				pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_e0);
				pSVar13[3] = pIVar18;
				func_0x026009b8(pSVar13.m_Items + 3,pIVar18);
				pSVar16 = System_String.Format("thrown point first into the {0}: hit sound ({1}), never stuck ({2}), bounced and fell to the floor (height {3:F0} cm, still a physics item)",pSVar13);
				Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,pSVar16,in_x3);
				pWStack_98._onImpact_5__38 = 0x0;
				func_0x026009b8(&pWStack_98._onImpact_5__38,0);
				pWStack_98._kb_5__39 = 0x0;
				func_0x026009b8(&pWStack_98._kb_5__39,0);
				pWStack_98.__8__1 = 0x0;
				func_0x026009b8(&pWStack_98.__8__1,0);
				iVar6 = pWStack_98._dmg0_5__28 + 1;
				pWStack_98._dmg0_5__28 = iVar6;
		code_r0x02a2a8fc:
				if (iVar6 < (int)pWStack_98.__7__wrap36.Length) {
					pWVar11 =  func_0x02600c80(Wardraft_Dev_KnifeSelfTest_<>c__DisplayClass20_0_TypeInfo);
					System_Object.ctor(pWVar11);
					pWStack_98.__8__1 = pWVar11;
					func_0x026009b8(&pWStack_98.__8__1,pWVar11);
					pSVar33 = pWStack_98.__7__wrap36;
					if (pSVar33 == null)
					{
						ThrowNullReferenceException();
					}
					uVar3 = pWStack_98._dmg0_5__28;
					uStack_c0._0_4_ = pSVar33[(int)uVar3].Item4;
					uStack_c0._4_4_ = pSVar33[(int)uVar3].Item5;
					uStack_d8._0_4_ = pSVar33[(int)uVar3].Item2.x;
					uStack_d8._4_4_ = pSVar33[(int)uVar3].Item2.y;
					SStack_e0 = *(pSVar33.m_Items + (int)uVar3);
					uStack_c8._0_4_ = pSVar33[(int)uVar3].Item3.y;
					uStack_c8._4_4_ = pSVar33[(int)uVar3].Item3.z;
					uStack_d0 = *(undefined8 *)&pSVar33[(int)uVar3].Item2.z;
					pWVar11 = pWStack_98.__8__1;
					(pWVar11.th).Item4 = (undefined4)uStack_c0;
					(pWVar11.th).Item5 = (float)uStack_c0._4_4_;
					(pWVar11.th).Item2.x = (float)(undefined4)uStack_d8;
					(pWVar11.th).Item2.y = (float)uStack_d8._4_4_;
					(pWVar11.th).Item1 = SStack_e0;
					(pWVar11.th).Item3.y = (float)(undefined4)uStack_c8;
					(pWVar11.th).Item3.z = (float)uStack_c8._4_4_;
					*(undefined8 *)&(pWVar11.th).Item2.z = uStack_d0;
					func_0x026009b8(&pWVar11.th,0);
					pWVar19 = pWStack_98._me_5__3;
					pWVar36 = pWStack_98._knife_5__4;
					if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar20 = Wardraft_Dev_KnifeSelfTest.Recover(pWVar19,pWVar36,pSVar16);
					pWStack_98.__2__current = pSVar20;
					func_0x026009b8();
					iVar6 = 0x26;
				}
				else {
					pWStack_98.__7__wrap36 = 0x0;
					func_0x026009b8(&pWStack_98.__7__wrap36,0);
					pWVar39 = pWStack_98.B;
					pWVar36 = pWStack_98._knife_5__4;
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar36 = Wardraft_Dev_ArmsTestKit.Same(pWVar39,pWVar36);
					pWStack_98._fellB_5__24 = pWVar36;
					func_0x026009b8();
					pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar18,0.5);
					pWStack_98.__2__current = pIVar18;
					func_0x026009b8(&pWStack_98.__2__current,pIVar18);
					iVar6 = 0x2a;
				}
			}
			else {
				if (pWStack_98.__8__1.hit != false) {
					bVar4 = UnityEngine_Rigidbody.get_isKinematic(pWStack_98._kb_5__39);
					if (!bVar4) {
						pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
						if (pWVar38.holdStill == false) goto code_r0x02a28d9c;
					}
					pWStack_98._everFrozen_5__40 = true;
				}
		code_r0x02a28d9c:
				pWStack_98.__2__current = 0x0;
				func_0x026009b8(&pWStack_98.__2__current,0);
				iVar6 = 0x29;
			}
			break;
		case 0x2a:
			this.__1__state = -1;
			pSVar37 = __this_03.report;
			pSVar13 = func_0x02600adc(object___TypeInfo,4);
			pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
			pWVar35 = pWVar38._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar35,null);
			pSVar16 = "    (after the throws: A holder {0}, A right holds {1}, B follow {2}, B held elsewhere {3})";
			pSVar14 = "none";
			if (bVar4) {
				pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
				pWVar35 = pWVar38._Holder_k__BackingField;
				pSVar14 = UnityEngine_Object.get_name(pWVar35);
			}
			if ((pSVar14 != null) && (lVar15 = func_0x02600b70(pSVar14,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[0] = pSVar14;
			func_0x026009b8(pSVar13.m_Items,pSVar14);
			pWVar35 = pWStack_98._me_5__3.right;
			pUVar40 = pWVar35._Held_k__BackingField;
			if (pUVar40 == null) {
		code_r0x02a2ac80:
				pSVar14 = 0x0;
			}
			else {
				bVar41 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
				if (((pUVar40.klass._2).naturalAligment < bVar41) || ((pUVar40.klass._2).typeHierarchy[(ulong)bVar41 - 1] != UnityEngine_Component_TypeInfo)) goto code_r0x02a2ac80;
				pSVar14 = UnityEngine_Object.get_name(pUVar40);
			}
			pSVar1 = "nothing";
			if (pSVar14 != null) {
				pSVar1 = pSVar14;
			}
			pSVar13[1] = pSVar1;
			func_0x026009b8(pSVar13.m_Items + 1,pSVar1);
			if (pWStack_98._fellB_5__24 == null) {
				SStack_e0.hasValue = false;
				SStack_e0._1_3_ = 0;
				SStack_e0.value = 0;
			}
			else {
				iVar6 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(pWStack_98._fellB_5__24);
				SStack_e0.hasValue = false;
				SStack_e0._1_3_ = 0;
				SStack_e0.value = 0;
				System_Nullable<int>.ctor(&SStack_e0,iVar6,Method_System_Nullable<int>__ctor__);
			}
			pIVar18 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_e0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[2] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 2,pIVar18);
			uVar26 = 0;
			if (pWStack_98._fellB_5__24 != null) {
				pWVar38 = pWStack_98._fellB_5__24._Grabbable_k__BackingField;
				SStack_e0 = (System_Nullable_int__o)((ulong)SStack_e0 & 0xffffffffffff0000);
				System_Nullable<bool>.ctor(&SStack_e0,pWVar38._HeldElsewhere_k__BackingField, Method_System_Nullable<bool>__ctor__);
				uVar26 = SStack_e0._0_2_;
			}
			SStack_e0._0_2_ = uVar26;
			pIVar18 = func_0x02600b74(System_Nullable<bool>_TypeInfo,&SStack_e0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[3] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar18);
			pSVar16 = System_String.Format(pSVar16,pSVar13);
			System_Text_StringBuilder.AppendLine(pSVar37,pSVar16);
			pWVar36 = pWStack_98._fellB_5__24;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pUVar31 = UnityEngine_Component.get_transform(pWStack_98._fellB_5__24);
				UVar64 = UnityEngine_Transform.get_position(pUVar31);
				pWVar39 = pWStack_98.B;
				fVar43 = (pWVar39.origin).x;
				uVar53 = (pWVar39.origin).y;
				uVar55 = (pWVar39.origin).z;
				pUVar31 = UnityEngine_Component.get_transform(pWStack_98._knife_5__4);
				UVar65 = UnityEngine_Transform.get_position(pUVar31);
				pWVar39 = pWStack_98.A;
				fVar44 = (pWVar39.origin).x;
				uVar57 = (pWVar39.origin).y;
				uVar60 = (pWVar39.origin).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar43 = (UVar64.x - fVar43) - (UVar65.x - fVar44);
				fVar44 = (UVar64.y - (float)uVar53) - (UVar65.y - (float)uVar57);
				fVar46 = (UVar64.z - (float)uVar55) - (UVar65.z - (float)uVar60);
				bVar4 = SQRT(fVar46 * fVar46 + fVar43 * fVar43 + fVar44 * fVar44) < 0.05;
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"B sees it lying at the same spot",in_x3);
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.5);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x2b;
			break;
		case 0x2b:
			this.__1__state = -1;
			pWVar39 = this.B;
			pWVar36 = this._knife_5__4;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar36 = Wardraft_Dev_ArmsTestKit.Same(pWVar39,pWVar36);
			pWStack_98._kB_5__25 = pWVar36;
			func_0x026009b8();
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			pUVar12 = pWVar38.body;
			UnityEngine_Rigidbody.set_isKinematic(pUVar12,true);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			pUVar31 = pWVar38.snapPoint;
			pWVar35 = pWVar19.right;
			UVar64 = UnityEngine_Transform.get_position(pUVar31);
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar35,UVar64);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x2c;
			break;
		case 0x2c:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			pWVar35 = pWVar19.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Grip(pWVar35,true,0.0);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x2d;
			break;
		case 0x2d:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			pUVar40 = pWVar19.right._Held_k__BackingField;
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar40 == null) {
		code_r0x02a29494:
				pUVar40 = 0x0;
			}
			else {
				bVar41 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar40.klass)._2).naturalAligment < bVar41) goto code_r0x02a29494;
				if (((pUVar40.klass)._2).typeHierarchy [(ulong)bVar41 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar40 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar40,pWVar38);
			pSVar13 = func_0x02600adc(object___TypeInfo,9);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pSVar16 = "B picks up A's knife (B holds {0}, hand {1:F0} cm from the grip, held elsewhere {2}, follow {3}, mine {4}, kinematic {5}, grabbable {6}; on A: holder {7}, stowed {8})";
			pUVar40 = pWVar19.right._Held_k__BackingField;
			if (pUVar40 == null) {
		code_r0x02a2b868:
				pSVar14 = 0x0;
			}
			else {
				bVar41 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
				if (((pUVar40.klass._2).naturalAligment < bVar41) || ((pUVar40.klass._2).typeHierarchy[(ulong)bVar41 - 1] != UnityEngine_Component_TypeInfo)) goto code_r0x02a2b868;
				pSVar14 = UnityEngine_Object.get_name(pUVar40);
			}
			pSVar1 = "nothing";
			if (pSVar14 != null) {
				pSVar1 = pSVar14;
			}
			pSVar13[0] = pSVar1;
			func_0x026009b8(pSVar13.m_Items,pSVar1);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pUVar31 = UnityEngine_Component.get_transform(pWVar19.right);
			UVar64 = UnityEngine_Transform.get_position(pUVar31);
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			pUVar31 = pWVar38.snapPoint;
			UVar65 = UnityEngine_Transform.get_position(pUVar31);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar43 = UVar64.x - UVar65.x;
			fVar44 = UVar64.y - UVar65.y;
			fVar46 = UVar64.z - UVar65.z;
			SStack_e0._0_4_ = SQRT(fVar46 * fVar46 + fVar43 * fVar43 + fVar44 * fVar44) * 100.0;
			pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[1] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 1,pIVar18);
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			pSStack_1a0 =  CONCAT71(pSStack_1a0._1_7_,pWVar38._HeldElsewhere_k__BackingField);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&pSStack_1a0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[2] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 2,pIVar18);
			iVar6 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(pWStack_98._kB_5__25);
			pSStack_140 = CONCAT44(pSStack_140._4_4_,iVar6);
			pIVar18 = func_0x02600b74(int_TypeInfo,&pSStack_140);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[3] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar18);
			iStack_b0 = CONCAT31(iStack_b0._1_3_,pWStack_98._kB_5__25._IsMineCached_k__BackingField);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&iStack_b0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[4] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 4,pIVar18);
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			pUVar12 = pWVar38.body;
			abStack_ac[0] = UnityEngine_Rigidbody.get_isKinematic(pUVar12);
			pIVar18 = func_0x02600b74(bool_TypeInfo,abStack_ac);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[5] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 5,pIVar18);
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			auStack_1d4[0] = UnityEngine_Behaviour.get_enabled(pWVar38);
			pIVar18 = func_0x02600b74(bool_TypeInfo,auStack_1d4);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[6] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 6,pIVar18);
			pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
			pWVar35 = pWVar38._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar35,null);
			pSVar14 = "none";
			if (bVar5) {
				pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
				pWVar35 = pWVar38._Holder_k__BackingField;
				pSVar14 = UnityEngine_Object.get_name(pWVar35);
			}
			if ((pSVar14 != null) && (lVar15 = func_0x02600b70(pSVar14,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[7] = pSVar14;
			func_0x026009b8(pSVar13.m_Items + 7,pSVar14);
			pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
			SStack_e0.hasValue = pWVar38._IsStowed_k__BackingField;
			pIVar18 = func_0x02600b74(bool_TypeInfo,&SStack_e0);
			if ((pIVar18 != null) && (lVar15 = func_0x02600b70(pIVar18,(((pSVar13.obj).klass)._1).element_class), lVar15 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar13[8] = pIVar18;
			func_0x026009b8(pSVar13.m_Items + 8,pIVar18);
			pSVar16 = System_String.Format(pSVar16,pSVar13);
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,pSVar16,in_x3);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pWStack_98._refused_5__26 = pWVar19.knife._RefusedForeign_k__BackingField;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pWVar35 = pWVar19.right;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			UVar64 = Wardraft_Holster_KnifeHolster.get_ZoneCenterWorld(pWVar19.knife);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar35,UVar64);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x2e;
			break;
		case 0x2e:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			pWVar35 = pWVar19.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Grip(pWVar35,false,0.0);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x2f;
			break;
		case 0x2f:
			this.__1__state = -1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.3);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x30;
			break;
		case 0x30:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			if (pWVar19.knife._RefusedForeign_k__BackingField == pWStack_98._refused_5__26 + 1) {
				pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
				if (pWVar38._IsStowed_k__BackingField != false) goto code_r0x02a28558;
				pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
				pWVar38 = pWVar19.knife.stowed;
				pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
				pWVar36 = pWVar19.knife.mine;
				pWVar42 = pWVar36._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar38,pWVar42);
			}
			else {
		code_r0x02a28558:
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"B can't put A's knife in their sheath (normal drop, B's own knife stays in it)",in_x3);
			pWVar39 = pWStack_98.A;
			pWVar36 = pWStack_98._kB_5__25;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar36 = Wardraft_Dev_ArmsTestKit.Same(pWVar39,pWVar36);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pWVar27 = pWStack_98._me_5__3.knife;
				pWVar38 = pWVar27.stowed;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar38,null);
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"dropped: it stays in the world, A's sheath stays empty",in_x3);
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			pUVar12 = pWVar38.body;
			UnityEngine_Rigidbody.set_isKinematic(pUVar12,true);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			pUVar31 = pWVar38.snapPoint;
			pWVar35 = pWVar19.right;
			UVar64 = UnityEngine_Transform.get_position(pUVar31);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar35,UVar64);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x31;
			break;
		case 0x31:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			pWVar35 = pWVar19.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Grip(pWVar35,true,0.0);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x32;
			break;
		case 0x32:
			this.__1__state = -1;
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.2);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x33;
			break;
		case 0x33:
			this.__1__state = -1;
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.B);
			pUVar40 = pWVar19.right._Held_k__BackingField;
			pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar40 == null) {
		code_r0x02a29c34:
				pUVar40 = 0x0;
			}
			else {
				bVar41 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar40.klass)._2).naturalAligment < bVar41) goto code_r0x02a29c34;
				if (((pUVar40.klass)._2).typeHierarchy [(ulong)bVar41 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar40 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar40,pWVar38);
			if (bVar4) {
				pWVar38 = pWStack_98._knife_5__4._Grabbable_k__BackingField;
				cVar25 = pWVar38._HeldElsewhere_k__BackingField;
			}
			else {
				cVar25 = '\0';
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,cVar25 != '\0',"B holds A's knife (A sees it in B's hand)",in_x3);
			pWStack_98._id_5__27 = pWStack_98._knife_5__4.itemId;
			pWVar22 = pWStack_98.A.combat;
			Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar22,500);
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.3);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x34;
			break;
		case 0x34:
			this.__1__state = -1;
			pWVar9 = this.A.items;
			pWVar36 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,this._id_5__27);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pWVar9 = pWStack_98.B.items;
				pWVar36 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,pWStack_98._id_5__27);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
				if (bVar4) {
					pWVar9 = pWStack_98.C.items;
					pWVar36 = Wardraft_Network_Items_ItemNetwork.Find(pWVar9,pWStack_98._id_5__27);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
					if (!bVar4) goto code_r0x02a2aa6c;
					pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
					pUVar40 = pWVar19.right._Held_k__BackingField;
					pWVar38 = pWStack_98._kB_5__25._Grabbable_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar40 == null) {
		code_r0x02a29b4c:
						pUVar40 = 0x0;
					}
					else {
						bVar41 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
						if (((pUVar40.klass)._2).naturalAligment < bVar41) goto code_r0x02a29b4c;
						if (((pUVar40.klass)._2).typeHierarchy [(ulong)bVar41 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
							pUVar40 = 0x0;
						}
					}
					bVar4 = UnityEngine_Object.op_Equality(pUVar40,pWVar38);
				}
				else {
					bVar4 = false;
				}
			}
			else {
		code_r0x02a2aa6c:
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"A dies while B holds A's knife: it stays in B's hand, for everybody",in_x3);
			pWVar22 = pWStack_98.A.combat;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar22,0.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar18,0.5);
			pWStack_98.__2__current = pIVar18;
			func_0x026009b8(&pWStack_98.__2__current,pIVar18);
			iVar6 = 0x35;
			break;
		case 0x35:
			this.__1__state = -1;
			pWVar27 = this._me_5__3.knife;
			pWVar36 = pWVar27.mine;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				if (pWVar36.itemId == pWStack_98._id_5__27) {
					bVar4 = false;
				}
				else {
					pWVar27 = pWStack_98._me_5__3.knife;
					pWVar38 = pWVar27.stowed;
					pWVar42 = pWVar36._Grabbable_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar38,pWVar42);
				}
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"A respawns: a knife in the sheath again",in_x3);
			pWVar39 = pWStack_98.B;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar36 = Wardraft_Dev_ArmsTestKit.Same(pWVar39,pWVar36);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar4) {
				pSVar17 = pWStack_98.B.players;
				pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17,1,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__);
				pUVar40 = ((pIVar18[4].klass)._1).events;
				pWVar38 = pWVar36._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar40,pWVar38);
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_KnifeSelfTest.Check(__this_03,bVar4,"the others see it on A's hip",in_x3);
			pWVar19 = Wardraft_Dev_ArmsTestKit_World.get_Me(pWStack_98.B);
			pWVar35 = pWVar19.right;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
			}
			pSVar20 = Wardraft_Dev_ArmsTestKit.Grip(pWVar35,false,0.0);
			pWStack_98.__2__current = pSVar20;
			func_0x026009b8();
			iVar6 = 0x36;
			break;
		case 0x36:
			bVar4 = false;
			this.__1__state = -1;
			goto LAB_02a2c57c;
		}
		pWStack_98.__1__state = iVar6;
		bVar4 = true;
		LAB_02a2c57c:
		lVar15 = lStack_a8;
		if (lStack_a8 == 0) {
			return bVar4;
		}
		func_0x02292584(&ppWStack_a0);
		FUN_025c48c0(lVar15);
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		if (this._s_5__2 != null) {
			this._s_5__2.damage = this._dmg0_5__28;
			return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeSelfTest_<Body>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class KnifeSelfTest.<PointThrow>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1193
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ArmsTestKit.Rig r; // 0x20
	public NetworkedGrabbable knife; // 0x28
	public Vector3 from; // 0x30
	public Vector3 dir; // 0x3C
	public float speed; // 0x48
	private Knife <k>5__2; // 0x50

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
		Wardraft_Dev_ArmsTestKit_Rig_o *r;
		Wardraft_Network_Items_NetworkedGrabbable_o *knife;
		bool bVar1;
		Wardraft_Weapons_Knife_o *pWVar2;
		System_Collections_IEnumerator_o *pSVar3;
		Wardraft_Interaction_HandGrabber_o *pWVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		int iVar6;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Rigidbody_o *__this_01;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Quaternion_o UVar19;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_a0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_88;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			r = this.r;
			knife = this.knife;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo,method);
			}
			pSVar3 = Wardraft_Dev_KnifeSelfTest.Recover(r,knife,in_x2);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			bVar1 = true;
			this.__1__state = 1;
			break;
		case 1:
			this.__1__state = -1;
			if (this.knife == null) {
		code_r0x02a2ddec:
				ThrowNullReferenceException();
			}
			pWVar2 =  UnityEngine_Component.GetComponent<object>(this.knife, Method_UnityEngine_Component_GetComponent<Knife>__);
			this._k_5__2 = pWVar2;
			func_0x026009b8(&this._k_5__2,pWVar2);
			if ((this.r == null) || (pWVar4 = this.r.right, pWVar4 == null)) goto code_r0x02a2ddec;
			pUVar5 = UnityEngine_Component.get_transform(pWVar4);
			UVar17 = this.from;
			if (pUVar5 == null) goto code_r0x02a2ddec;
			UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar17,UnityEngine_Quaternion.identityQuaternion);
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Dev_ArmsTestKit.Frames(8);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar6 = 2;
			goto code_r0x02a2ddc0;
		case 2:
			this.__1__state = -1;
			if ((this.r == null) || (pWVar4 = this.r.right, pWVar4 == null)) goto code_r0x02a2ddec;
			Wardraft_Interaction_HandGrabber.DropHeld(pWVar4);
			if (this.r == null) goto code_r0x02a2ddec;
			pWVar4 = this.r.right;
			SStack_a0.hasValue = false;
			SStack_a0._1_3_ = 0;
			SStack_a0.value.grip = 0.0;
			SStack_a0.value.trigger = 0.0;
			SStack_a0.value.primary = false;
			SStack_a0.value.secondary = false;
			SStack_a0.value._10_2_ = 0;
			SStack_a0.value.stick.x = 0.0;
			SStack_a0.value.stick.y = 0.0;
			WStack_88.grip = 0.0;
			WStack_88.trigger = 0.0;
			WStack_88.primary = false;
			WStack_88.secondary = false;
			WStack_88._10_2_ = 0;
			WStack_88.stick.x = 0.0;
			WStack_88.stick.y = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_a0,&WStack_88, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar4 == null) goto code_r0x02a2ddec;
			(pWVar4._Simulated_k__BackingField).value.stick = SStack_a0.value.stick;
			(pWVar4._Simulated_k__BackingField).value.trigger = SStack_a0.value.trigger;
			(pWVar4._Simulated_k__BackingField).value.primary = SStack_a0.value.primary;
			(pWVar4._Simulated_k__BackingField).value.secondary = SStack_a0.value.secondary;
			*(undefined2 *)&(pWVar4._Simulated_k__BackingField).value.field_0xa = SStack_a0.value._10_2_;
			(pWVar4._Simulated_k__BackingField).hasValue = SStack_a0.hasValue;
			*(undefined3 *)&(pWVar4._Simulated_k__BackingField).field_0x1 = SStack_a0._1_3_;
			(pWVar4._Simulated_k__BackingField).value.grip = SStack_a0.value.grip;
			if ((((this.knife == null) || (pWVar7 = this.knife._Grabbable_k__BackingField, pWVar7 == null)) || (this._k_5__2 == null)) || (pUVar5 = this._k_5__2.bladeTip, pUVar5 == null)) goto code_r0x02a2ddec;
			__this_01 = pWVar7.body;
			UVar17 = UnityEngine_Transform.get_position(pUVar5);
			if ((this._k_5__2 == null) || (pUVar5 = this._k_5__2.bladeBase, pUVar5 == null)) goto code_r0x02a2ddec;
			UVar18 = UnityEngine_Transform.get_position(pUVar5);
			fVar14 = UVar17.x - UVar18.x;
			fVar15 = UVar17.y - UVar18.y;
			fVar16 = UVar17.z - UVar18.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15);
			if (fVar9 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar14 = (pUVar8.zeroVector).x;
				fVar15 = (pUVar8.zeroVector).y;
				fVar16 = (pUVar8.zeroVector).z;
			}
			else {
				fVar14 = fVar14 / fVar9;
				fVar15 = fVar15 / fVar9;
				fVar16 = fVar16 / fVar9;
			}
			if (this.knife == null) goto code_r0x02a2ddec;
			pUVar5 = UnityEngine_Component.get_transform(this.knife);
			UVar17.y = fVar15;
			UVar17.x = fVar14;
			UVar17.z = fVar16;
			UVar19 = UnityEngine_Quaternion.FromToRotation(UVar17,this.dir);
			fVar9 = UVar19.w;
			fVar16 = UVar19.z;
			fVar15 = UVar19.y;
			fVar14 = UVar19.x;
			if ((this.knife == null) || (__this_00 = UnityEngine_Component.get_transform(this.knife), __this_00 == null)) goto code_r0x02a2ddec;
			UVar19 = UnityEngine_Transform.get_rotation(__this_00);
			fVar13 = UVar19.w;
			fVar12 = UVar19.z;
			fVar11 = UVar19.y;
			fVar10 = UVar19.x;
			if (pUVar5 == null) goto code_r0x02a2ddec;
			UVar19.w = ((fVar9 * fVar13 - fVar14 * fVar10) - fVar15 * fVar11) - fVar16 * fVar12;
			UVar19.z = (fVar14 * fVar11 + fVar9 * fVar12 + fVar16 * fVar13) - fVar15 * fVar10;
			UVar19.y = (fVar16 * fVar10 + fVar9 * fVar11 + fVar15 * fVar13) - fVar14 * fVar12;
			UVar19.x = (fVar15 * fVar12 + fVar9 * fVar10 + fVar14 * fVar13) - fVar16 * fVar11;
			UnityEngine_Transform.set_rotation(pUVar5,UVar19);
			if (((this.knife == null) || (pUVar5 = UnityEngine_Component.get_transform(this.knife), pUVar5 == null)) || (UVar19 = UnityEngine_Transform.get_rotation(pUVar5), __this_01 == null)) goto code_r0x02a2ddec;
			UnityEngine_Rigidbody.set_rotation(__this_01,UVar19);
			fVar14 = (this.dir).x;
			fVar15 = (this.dir).y;
			fVar16 = (this.dir).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar15 * fVar15);
			if (fVar9 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar14 = (pUVar8.zeroVector).x;
				fVar15 = (pUVar8.zeroVector).y;
				fVar16 = (pUVar8.zeroVector).z;
			}
			else {
				fVar14 = fVar14 / fVar9;
				fVar15 = fVar15 / fVar9;
				fVar16 = fVar16 / fVar9;
			}
			fVar9 = this.speed;
			UVar18.x = fVar14 * fVar9;
			UVar18.y = fVar15 * fVar9;
			UVar18.z = fVar16 * fVar9;
			UnityEngine_Rigidbody.set_velocity(__this_01,UVar18);
			UnityEngine_Rigidbody.set_angularVelocity(__this_01,UnityEngine_Vector3.zeroVector);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 3;
		code_r0x02a2ddc0:
			this.__1__state = iVar6;
			bVar1 = true;
			break;
		case 3:
			bVar1 = false;
			this.__1__state = -1;
			break;
		default:
			bVar1 = false;
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeSelfTest_<PointThrow>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class KnifeSelfTest.<Recover>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1194
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkedGrabbable knife; // 0x20
	public ArmsTestKit.Rig r; // 0x28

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
		bool bVar2;
		UnityEngine_Rigidbody_o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		Wardraft_Interaction_HandGrabber_o *y;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_50;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_38;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
			return false;
		}
		if (iVar1 == 1) {
			this.__1__state = -1;
			if (((this.knife != null) && (pWVar4 = this.knife._Grabbable_k__BackingField, pWVar4 != null)) && (__this_00 = pWVar4.body, __this_00 != null)) {
				UnityEngine_Rigidbody.set_isKinematic(__this_00,true);
				if (((this.r != null) && (this.knife != null)) && (pWVar5 = this.r.right, pWVar5 != null)) {
					Wardraft_Interaction_HandGrabber.ForceGrab(pWVar5, this.knife._Grabbable_k__BackingField);
					if (this.r != null) {
						pWVar5 = this.r.right;
						if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Dev_ArmsTestKit.Grip(pWVar5,true,0.0);
						this.__2__current = pSVar3;
						func_0x026009b8(&this.__2__current,pSVar3);
						this.__1__state = 2;
						return true;
					}
				}
			}
		}
		else {
			if (iVar1 != 0) {
				return false;
			}
			this.__1__state = -1;
			if (((this.knife != null) && (pWVar4 = this.knife._Grabbable_k__BackingField, pWVar4 != null)) && (this.r != null)) {
				pWVar5 = pWVar4._Holder_k__BackingField;
				y = this.r.right;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar5,y);
				if (bVar2) {
					return false;
				}
				if (this.r != null) {
					pWVar5 = this.r.right;
					SStack_50.hasValue = false;
					SStack_50._1_3_ = 0;
					SStack_50.value.grip = 0.0;
					SStack_50.value.trigger = 0.0;
					SStack_50.value.primary = false;
					SStack_50.value.secondary = false;
					SStack_50.value._10_2_ = 0;
					SStack_50.value.stick.x = 0.0;
					SStack_50.value.stick.y = 0.0;
					WStack_38.grip = 0.0;
					WStack_38.trigger = 0.0;
					WStack_38.primary = false;
					WStack_38.secondary = false;
					WStack_38._10_2_ = 0;
					WStack_38.stick.x = 0.0;
					WStack_38.stick.y = 0.0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_50,&WStack_38, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar5 != null) {
						(pWVar5._Simulated_k__BackingField).value.stick = SStack_50.value.stick;
						(pWVar5._Simulated_k__BackingField).value.trigger = SStack_50.value.trigger;
						(pWVar5._Simulated_k__BackingField).value.primary = SStack_50.value.primary;
						(pWVar5._Simulated_k__BackingField).value.secondary = SStack_50.value.secondary;
						*(undefined2 *)&(pWVar5._Simulated_k__BackingField).value.field_0xa = SStack_50.value._10_2_;
						(pWVar5._Simulated_k__BackingField).hasValue = SStack_50.hasValue;
						*(undefined3 *)&(pWVar5._Simulated_k__BackingField).field_0x1 = SStack_50._1_3_;
						(pWVar5._Simulated_k__BackingField).value.grip = SStack_50.value.grip;
						if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Dev_ArmsTestKit.Frames(2);
						this.__2__current = pSVar3;
						func_0x026009b8(&this.__2__current,pSVar3);
						this.__1__state = 1;
						return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeSelfTest_<Recover>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class KnifeSelfTest.<Sweep>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1195
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
	public Vector3 b; // 0x28
	public float seconds; // 0x34
	private Vector3 <a>5__2; // 0x38
	private float <t>5__3; // 0x44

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
		System_Collections_IEnumerator_o *pSVar3;
		int iVar4;
		float fVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		UnityEngine_Vector3_o UVar11;

		iVar4 = this.__1__state;
		bVar1 = false;
		if (iVar4 == 2) {
			iVar4 = -1;
		}
		else {
			if (iVar4 == 1) {
				fVar6 = this._t_5__3;
				this.__1__state = -1;
			}
			else {
				if (iVar4 != 0) {
					return false;
				}
				this.__1__state = -1;
				if ((this.h == null) || (pUVar2 = UnityEngine_Component.get_transform(this.h), pUVar2 == null)) goto LAB_02a2e220;
				UVar11 = UnityEngine_Transform.get_position(pUVar2);
				(this._a_5__2).x = UVar11.x;
				(this._a_5__2).y = UVar11.y;
				(this._a_5__2).z = UVar11.z;
				this._t_5__3 = 0.0;
				fVar6 = 0.0;
			}
			if (this.seconds <= fVar6) {
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar4 = 2;
				pSVar3 = Wardraft_Dev_ArmsTestKit.Frames(2);
				this.__2__current = pSVar3;
				func_0x026009b8();
			}
			else {
				fVar5 = UnityEngine_Time.get_deltaTime();
				this._t_5__3 = fVar6 + fVar5;
				if (this.h == null) {
		LAB_02a2e220:
					ThrowNullReferenceException();
				}
				pUVar2 = UnityEngine_Component.get_transform(this.h);
				fVar5 = this._t_5__3 / this.seconds;
				fVar6 = fVar5;
				if (1.0 < fVar5) {
					fVar6 = 1.0;
				}
				if (fVar5 < 0.0) {
					fVar6 = 0.0;
				}
				if (pUVar2 == null) goto LAB_02a2e220;
				uVar7 = (this._a_5__2).x;
				uVar8 = (this._a_5__2).y;
				fVar5 = (this._a_5__2).z;
				uVar9 = (this.b).x;
				uVar10 = (this.b).y;
				UVar11.x = (float)uVar7 + ((float)uVar9 - (float)uVar7) * fVar6;
				UVar11.z = fVar5 + fVar6 * ((this.b).z - fVar5);
				UVar11.y = (float)uVar8 + ((float)uVar10 - (float)uVar8) * fVar6;
				UnityEngine_Transform.set_position(pUVar2,UVar11);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 1;
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeSelfTest_<Sweep>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class KnifeSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1196
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KnifeSelfTest <>4__this; // 0x20
	private ArmsTestKit.World <A>5__2; // 0x28
	private ArmsTestKit.World <B>5__3; // 0x30
	private ArmsTestKit.World <C>5__4; // 0x38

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
		UnityEngine_Object_o *x;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;
		System_Int32_array *everyone;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		Wardraft_Dev_ArmsTestKit_o *pWVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		Wardraft_Dev_KnifeSelfTest_c *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		int iVar9;
		System_Text_StringBuilder_o *pSVar10;
		Wardraft_Dev_KnifeSelfTest_o *__this_00;
		Wardraft_Dev_ArmsTestKit_o **ppWVar11;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o size;
		int iStack_38;
		int iStack_34;

		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KnifeSelfTest._Running_k__BackingField = true;
			if (__this_00 != null) {
				__this_00.failures = 0;
				pSVar10 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar10,"=== Knife self-test ===\n");
				__this_00.report = pSVar10;
				func_0x026009b8(&__this_00.report,pSVar10);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (x == null) break;
					UnityEngine_Behaviour.set_enabled(x,false);
				}
				pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
				if (pWVar2 != null) {
					iVar9 = pWVar2.damage;
					iStack_34 = iVar9;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_34);
					pSVar7 = System_String.Format("knife damage {0} (one hit kills)",pIVar6);
					Wardraft_Dev_KnifeSelfTest.Check(__this_00,99 < iVar9,pSVar7,in_x3);
					pWVar5 = func_0x02600c80(Wardraft_Dev_ArmsTestKit_TypeInfo);
					Wardraft_Dev_ArmsTestKit.ctor(pWVar5);
					ppWVar11 = &__this_00.kit;
					*ppWVar11 = pWVar5;
					func_0x026009b8(ppWVar11,pWVar5);
					everyone = func_0x02600adc(int___TypeInfo,3);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(everyone, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
					if (*ppWVar11 != null) {
						origin.z = 5000.0;
						origin.x = 5000.0;
						origin.y = 300.0;
						pWVar3 = Wardraft_Dev_ArmsTestKit.Make(*ppWVar11,"A",1,origin,everyone);
						this._A_5__2 = pWVar3;
						func_0x026009b8();
						if (*ppWVar11 != null) {
							origin_00.z = 5000.0;
							origin_00.x = 5100.0;
							origin_00.y = 300.0;
							pWVar3 = Wardraft_Dev_ArmsTestKit.Make(*ppWVar11,"B",2,origin_00,everyone);
							this._B_5__3 = pWVar3;
							func_0x026009b8();
							if (*ppWVar11 != null) {
								origin_01.z = 5000.0;
								origin_01.x = 5200.0;
								origin_01.y = 300.0;
								pWVar3 = Wardraft_Dev_ArmsTestKit.Make(*ppWVar11,"C",3,origin_01,everyone);
								this._C_5__4 = pWVar3;
								func_0x026009b8();
								if (*ppWVar11 != null) {
									size.z = 60.0;
									size.x = 60.0;
									size.y = 0.5;
									Wardraft_Dev_ArmsTestKit.Block(*ppWVar11,"Floor", (UnityEngine_Vector3_o)ZEXT812(0xbe80000000000000),size,4);
									if (*ppWVar11 != null) {
										Wardraft_Dev_ArmsTestKit.ConnectAll(*ppWVar11);
										if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar4 = Wardraft_Dev_ArmsTestKit.Frames(3);
										this.__2__current = pSVar4;
										func_0x026009b8(&this.__2__current,pSVar4);
										this.__1__state = 1;
										return true;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.kit != null)) {
				Wardraft_Dev_ArmsTestKit.ArmLocals(__this_00.kit);
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,0.5);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				iVar9 = 2;
		code_r0x02a2e728:
				this.__1__state = iVar9;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar4 = Wardraft_Dev_KnifeSelfTest.Body(__this_00,this._A_5__2,this._B_5__3,this._C_5__4,in_x4);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar9 = 3;
				goto code_r0x02a2e728;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				pWVar5 = __this_00.kit;
				if (pWVar5 != null) {
					Wardraft_Dev_ArmsTestKit.Cleanup(pWVar5);
					__this_00.kit = 0x0;
					func_0x026009b8(&__this_00.kit,0);
					pSVar10 = __this_00.report;
					pSVar7 = "ALL PASSED";
					if (__this_00.failures != 0) {
						iStack_38 = __this_00.failures;
						pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_38);
						pSVar7 = System_String.Format("{0} FAILED",pIVar6);
					}
					if (pSVar10 != null) {
						System_Text_StringBuilder.AppendLine(pSVar10,pSVar7);
						pSVar10 = __this_00.report;
						if (pSVar10 != null) {
							pSVar7 =  (*(pSVar10.klass.vtable)._3_ToString.methodPtr) (pSVar10,(pSVar10.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_KnifeSelfTest._LastReport_k__BackingField = pSVar7;
							func_0x026009b8(Wardraft_Dev_KnifeSelfTest_TypeInfo.static_fields,pSVar7);
							iVar9 = __this_00.failures;
							if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar8 = Wardraft_Dev_KnifeSelfTest_TypeInfo;
							Wardraft_Dev_KnifeSelfTest._Failures_k__BackingField = iVar9;
							if ((pWVar8._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar8 = Wardraft_Dev_KnifeSelfTest_TypeInfo;
							}
							pSVar7 = pWVar8.static_fields._LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar7);
							if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo);
							}
							Wardraft_Dev_KnifeSelfTest._Running_k__BackingField = false;
							return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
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
private sealed class KnifeSelfTest.<ThrowMoving>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1197
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ArmsTestKit.Rig r; // 0x20
	public Vector3 velocity; // 0x28
	private int <i>5__2; // 0x34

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
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_IEnumerator_o *pSVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_80;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_68;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
			iVar1 = this._i_5__2 + 1;
			this._i_5__2 = iVar1;
			if (0xd < iVar1) {
				return false;
			}
		}
		else {
			if (iVar1 != 1) {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (((this.r != null) && (pWVar2 = this.r.right, pWVar2 != null)) && (pUVar3 = UnityEngine_Component.get_transform(pWVar2), pUVar3 != null)) {
					UVar9 = UnityEngine_Transform.get_position(pUVar3);
					if ((this.r != null) && (pWVar2 = this.r.right, pWVar2 != null)) {
						fVar5 = (this.velocity).x;
						fVar6 = (this.velocity).y;
						fVar7 = (this.velocity).z;
						pUVar3 = UnityEngine_Component.get_transform(pWVar2);
						if (pUVar3 != null) {
							value.x = UVar9.x - fVar5 * 0.12;
							value.y = UVar9.y - fVar6 * 0.12;
							value.z = UVar9.z - fVar7 * 0.12;
							UnityEngine_Transform.set_position(pUVar3,value);
							if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar4 = Wardraft_Dev_ArmsTestKit.Frames(2);
							this.__2__current = pSVar4;
							func_0x026009b8(&this.__2__current,pSVar4);
							this.__1__state = 1;
							return true;
						}
					}
				}
				goto LAB_02a2ebe0;
			}
			this.__1__state = -1;
			this._i_5__2 = 0;
		}
		if (((this.r != null) && (pWVar2 = this.r.right, pWVar2 != null)) && (pUVar3 = UnityEngine_Component.get_transform(pWVar2), pUVar3 != null)) {
			UVar9 = UnityEngine_Transform.get_position(pUVar3);
			fVar6 = (this.velocity).x;
			fVar7 = (this.velocity).y;
			fVar8 = (this.velocity).z;
			fVar5 = UnityEngine_Time.get_deltaTime();
			value_00.x = UVar9.x + fVar6 * fVar5;
			value_00.y = UVar9.y + fVar7 * fVar5;
			value_00.z = UVar9.z + fVar8 * fVar5;
			UnityEngine_Transform.set_position(pUVar3,value_00);
			if (this._i_5__2 != 10) {
		LAB_02a2eba8:
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
			}
			if (this.r != null) {
				pWVar2 = this.r.right;
				SStack_80.hasValue = false;
				SStack_80._1_3_ = 0;
				SStack_80.value.grip = 0.0;
				SStack_80.value.trigger = 0.0;
				SStack_80.value.primary = false;
				SStack_80.value.secondary = false;
				SStack_80.value._10_2_ = 0;
				SStack_80.value.stick.x = 0.0;
				SStack_80.value.stick.y = 0.0;
				WStack_68.grip = 0.0;
				WStack_68.trigger = 0.0;
				WStack_68.primary = false;
				WStack_68.secondary = false;
				WStack_68._10_2_ = 0;
				WStack_68.stick.x = 0.0;
				WStack_68.stick.y = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_80,&WStack_68, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar2 != null) {
					(pWVar2._Simulated_k__BackingField).value.stick = SStack_80.value.stick;
					(pWVar2._Simulated_k__BackingField).value.trigger = SStack_80.value.trigger;
					(pWVar2._Simulated_k__BackingField).value.primary = SStack_80.value.primary;
					(pWVar2._Simulated_k__BackingField).value.secondary = SStack_80.value.secondary;
					*(undefined2 *)&(pWVar2._Simulated_k__BackingField).value.field_0xa = SStack_80.value._10_2_;
					(pWVar2._Simulated_k__BackingField).hasValue = SStack_80.hasValue;
					*(undefined3 *)&(pWVar2._Simulated_k__BackingField).field_0x1 = SStack_80._1_3_;
					(pWVar2._Simulated_k__BackingField).value.grip = SStack_80.value.grip;
					goto LAB_02a2eba8;
				}
			}
		}
		LAB_02a2ebe0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeSelfTest_<ThrowMoving>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class KnifeSelfTest : MonoBehaviour // TypeDefIndex: 1198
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
	private ArmsTestKit kit; // 0x30

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KnifeSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KnifeSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KnifeSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_KnifeSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KnifeSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KnifeSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KnifeSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KnifeSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_KnifeSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_KnifeSelfTest.Test(this,method);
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
		Wardraft_Dev_KnifeSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KnifeSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_KnifeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_KnifeSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_KnifeSelfTest_TypeInfo.static_fields;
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

	private void Update()
	{
		bool bVar1;
		Wardraft_Dev_ArmsTestKit_o *pWVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		pWVar2 = this.kit;
		if (pWVar2 == null) {
			return;
		}
		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (pWVar2.itemServer != null) {
			Wardraft_Dev_FakeItemServer.Pump(pWVar2.itemServer);
			if (pWVar2.combatServer != null) {
				Wardraft_Dev_FakeCombatServer.Pump(pWVar2.combatServer);
				if (pWVar2.worlds != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,pWVar2.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
					while( true ) {
						bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
						if (!bVar1) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
							return;
						}
						if (SStack_38._current == null) break;
						Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[4].klass);
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Il2CppClass *__this_02;
		Wardraft_Dev_ArmsTestKit_o *pWVar4;
		Wardraft_Network_Items_ItemNetwork_o *__this_03;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar6;
		void *pvVar7;
		System_Collections_Generic_List_ArmsTestKit_World__o *__this_04;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Quaternion_o UVar15;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_120;
		Il2CppObject *pIStack_f8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		pWVar4 = this.kit;
		if (pWVar4 == null) {
			return;
		}
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		SStack_f0._getEnumeratorRetType = 0;
		SStack_f0._36_4_ = 0;
		SStack_f0._version = 0;
		SStack_f0._index = 0;
		SStack_f0._dictionary = 0x0;
		SStack_f0._current.value = 0x0;
		SStack_f0._current.key = 0x0;
		pIStack_f8 = 0x0;
		if (pWVar4.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, pWVar4.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
			SStack_c0._index = SStack_120._version;
			SStack_c0._version = SStack_120._index;
			SStack_c0._list = SStack_120._dictionary;
			SStack_c0._current = SStack_120._current.key;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__), bVar2) {
				__this_03 = *(Wardraft_Network_Items_ItemNetwork_o **) &(((Il2CppClass_1 *)&(SStack_c0._current).klass).this_arg).bits;
				fVar8 = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_03,fVar8);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
			if (pWVar4.worlds != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, pWVar4.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
				SStack_c0._index = SStack_120._version;
				SStack_c0._version = SStack_120._index;
				SStack_c0._list = SStack_120._dictionary;
				SStack_c0._current = SStack_120._current.key;
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
					pIVar1 = SStack_c0._current;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
						return;
					}
					pIVar3 = ((Il2CppClass_1 *)&(SStack_c0._current).klass).castClass;
					System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_120,pIVar3,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_GetEnumerator__);
					SStack_f0._version = SStack_120._version;
					SStack_f0._index = SStack_120._index;
					SStack_f0._dictionary = SStack_120._dictionary;
					SStack_f0._current.value = SStack_120._current.value;
					SStack_f0._current.key = SStack_120._current.key;
					SStack_f0._getEnumeratorRetType = SStack_120._getEnumeratorRetType;
					SStack_f0._36_4_ = SStack_120._36_4_;
					while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ArmsTestKit_Rig>_MoveNext__), bVar2) {
						__this_00 =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<>c__DisplayClass15_0_TypeInfo);
						System_Object.ctor(__this_00);
						__this_00[1].monitor = SStack_f0._current.value;
						__this_00[1].klass = SStack_f0._current.key;
						func_0x026009b8(&__this_00[1].monitor,0);
						__this_04 = pWVar4.worlds;
						__this_01 =  func_0x02600c80(System_Predicate<ArmsTestKit_World>_TypeInfo);
						System_Predicate<object>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_ArmsTestKit_<>c__DisplayClass15_0_<Late>b__0__, 0x0);
						pIVar3 =  System_Collections_Generic_List<object>.Find(__this_04, __this_01,  Method_System_Collections_Generic_List<ArmsTestKit_World>_Find__);
						if ((pIVar3 != null) && (pIVar1 != pIVar3)) {
							__this_02 = (pIVar3._1).castClass;
							bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_02, *(int *)&__this_00[1].klass,&pIStack_f8,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_TryGetValue__);
							if (bVar2) {
								pvVar7 = __this_00[1].monitor;
								fVar8 = *(float *)((long)&((Il2CppClass_1 *)&pIVar1.klass).namespaze + 4);
								fVar10 = *(float *)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data;
								fVar11 = *(float *)((long)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data + 4);
								fVar12 = *(float *)((long)&(pIVar3._1).namespaze + 4);
								fVar13 = *(float *)&(pIVar3._1).byval_arg.data;
								fVar9 = *(float *)((long)&(pIVar3._1).byval_arg.data + 4);
								pUVar5 = *(UnityEngine_Transform_o **)((long)pvVar7 + 0x18);
								UVar14 = UnityEngine_Transform.get_position(pIStack_f8[1].monitor);
								UVar15 = UnityEngine_Transform.get_rotation(pIStack_f8[1].monitor);
								fVar10 = fVar10 - fVar13;
								fVar11 = fVar11 - fVar9;
								fVar8 = fVar8 - fVar12;
								position.x = fVar8 + UVar14.x;
								position.y = fVar10 + UVar14.y;
								position.z = fVar11 + UVar14.z;
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,UVar15);
								pUVar5 = *(UnityEngine_Transform_o **)((long)pvVar7 + 0x20);
								UVar14 = UnityEngine_Transform.get_position(pIStack_f8[2].klass);
								UVar15 = UnityEngine_Transform.get_rotation(pIStack_f8[2].klass);
								position_00.x = fVar8 + UVar14.x;
								position_00.y = fVar10 + UVar14.y;
								position_00.z = fVar11 + UVar14.z;
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,position_00,UVar15);
								x = pIStack_f8[5].monitor;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar2) {
									pUVar6 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar7 + 0x30) + 0x28);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[5].monitor);
									UVar14 = UnityEngine_Transform.get_position(pUVar5);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[5].monitor);
									UVar15 = UnityEngine_Transform.get_rotation(pUVar5);
									position_01.x = fVar8 + UVar14.x;
									position_01.y = fVar10 + UVar14.y;
									position_01.z = fVar11 + UVar14.z;
									UnityEngine_Transform.SetPositionAndRotation(pUVar6,position_01,UVar15);
								}
								pIVar3 = pIStack_f8[6].klass;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
								if (bVar2) {
									pUVar6 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar7 + 0x30) + 0x30);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[6].klass);
									UVar14 = UnityEngine_Transform.get_position(pUVar5);
									pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[6].klass);
									UVar15 = UnityEngine_Transform.get_rotation(pUVar5);
									position_02.x = fVar8 + UVar14.x;
									position_02.y = fVar10 + UVar14.y;
									position_02.z = fVar11 + UVar14.z;
									UnityEngine_Transform.SetPositionAndRotation(pUVar6,position_02,UVar15);
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ArmsTestKit_Rig>_Dispose__);
				} while( true );
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(KnifeSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KnifeSelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(KnifeSelfTest.<Body>d__20))]
	private IEnumerator Body(ArmsTestKit.World A, ArmsTestKit.World B, ArmsTestKit.World C)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KnifeSelfTest_<Body>d__20_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_KnifeSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = A;
		func_0x026009b8(&__this_00[1].monitor,A);
		__this_00[2].klass = B;
		func_0x026009b8(__this_00 + 2,B);
		__this_00[2].monitor = C;
		func_0x026009b8(&__this_00[2].monitor,C);
		return __this_00;
	}

	[IteratorStateMachine(typeof(KnifeSelfTest.<Sweep>d__21))]
	private static IEnumerator Sweep(HandGrabber h, Vector3 b, float seconds)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_KnifeSelfTest_<Sweep>d__21_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		*(float *)&this[1].field_0x10 = b.x;
		*(float *)&this[1].field_0x14 = b.y;
		*(float *)&this[2].klass = b.z;
		*(float *)((long)&this[2].klass + 4) = seconds;
		return this;
	}

	[IteratorStateMachine(typeof(KnifeSelfTest.<ThrowMoving>d__22))]
	private static IEnumerator ThrowMoving(ArmsTestKit.Rig r, Vector3 velocity, float speed)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_KnifeSelfTest_<ThrowMoving>d__22_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = r;
		func_0x026009b8(&this[1].monitor,r);
		*(float *)&this[1].field_0x10 = velocity.x;
		*(float *)&this[1].field_0x14 = velocity.y;
		*(float *)&this[2].klass = velocity.z;
		return this;
	}

	[IteratorStateMachine(typeof(KnifeSelfTest.<Recover>d__23))]
	private static IEnumerator Recover(ArmsTestKit.Rig r, NetworkedGrabbable knife)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_KnifeSelfTest_<Recover>d__23_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Dev_ArmsTestKit_Rig_o **)&this[1].field_0x10 = r;
		func_0x026009b8(&this[1].field_0x10,r);
		this[1].monitor = knife;
		func_0x026009b8(&this[1].monitor,knife);
		return this;
	}

	[IteratorStateMachine(typeof(KnifeSelfTest.<PointThrow>d__24))]
	private static IEnumerator PointThrow(ArmsTestKit.Rig r, NetworkedGrabbable knife, Vector3 from, Vector3 dir, float speed)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_KnifeSelfTest_<PointThrow>d__24_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = r;
		func_0x026009b8(&this[1].monitor,r);
		*(Wardraft_Network_Items_NetworkedGrabbable_o **)&this[1].field_0x10 = knife;
		func_0x026009b8(&this[1].field_0x10,knife);
		*(float *)&this[2].klass = from.x;
		*(float *)((long)&this[2].klass + 4) = from.y;
		*(float *)&this[2].monitor = from.z;
		*(float *)((long)&this[2].monitor + 4) = dir.x;
		*(float *)&this[2].field_0x10 = dir.y;
		*(float *)&this[2].field_0x14 = dir.z;
		*(float *)&this[3].klass = speed;
		return this;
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
		Wardraft_Dev_KnifeSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_KnifeSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_KnifeSelfTest_TypeInfo.static_fields;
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

