// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class LaserClearanceSelfTest.<>c // TypeDefIndex: 1199
{
	// Fields
	public static readonly LaserClearanceSelfTest.<>c <>9; // 0x0
	public static Predicate<Loadout> <>9__19_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LaserClearanceSelfTest___c_o *this;
		Wardraft_Dev_LaserClearanceSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_LaserClearanceSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_LaserClearanceSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_LaserClearanceSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__19_0(Loadout x)
	{
		bool bVar1;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_18 [4];

		aWStack_18[0].code = x.code;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_18,6);
		return bVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private struct LaserClearanceSelfTest.<>c__DisplayClass19_0 // TypeDefIndex: 1200
{
	// Fields
	public int probe; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct LaserClearanceSelfTest.<>c__DisplayClass19_1 // TypeDefIndex: 1201
{
	// Fields
	public Vector3 boreO; // 0x0
	public Vector3 boreD; // 0xC
	public GunLaser laser; // 0x18
	public GameObject inst; // 0x20
	public List<GameObject> made; // 0x28
}

// Namespace: 
[CompilerGenerated]
private sealed class LaserClearanceSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1202
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LaserClearanceSelfTest <>4__this; // 0x20
	private LaserClearanceSelfTest.<>c__DisplayClass19_0 <>8__1; // 0x28
	private ItemPrefabLibrary <ilib>5__2; // 0x30
	private bool <backfaces>5__3; // 0x38
	private Vector3 <origin>5__4; // 0x3C
	private GameObject <wall>5__5; // 0x48
	private BoxCollider <wc>5__6; // 0x50
	private Transform <eyeT>5__7; // 0x58
	private int <total>5__8; // 0x60
	private int <allHits>5__9; // 0x64
	private int <dotBad>5__10; // 0x68
	private HandGrabber <hand>5__11; // 0x70
	private NetworkDemoDriver <driver>5__12; // 0x78
	private string[] <>7__wrap12; // 0x80
	private int <>7__wrap13; // 0x88
	private GameObject <gp>5__15; // 0x90
	private GunSpec <spec>5__16; // 0x98
	private GameObject <go>5__17; // 0xA0
	private Gun <g>5__18; // 0xA8
	private GunAttachments <att>5__19; // 0xB0
	private Magazine <mag>5__20; // 0xB8
	private List<Loadout> <combos>5__21; // 0xC0
	private int <hits>5__22; // 0xC8
	private int <n>5__23; // 0xCC
	private int <dotErr>5__24; // 0xD0
	private int <lensBad>5__25; // 0xD4
	private int <zeroBad>5__26; // 0xD8
	private int <eyeBad>5__27; // 0xDC
	private int <syncBad>5__28; // 0xE0
	private float <worstLens>5__29; // 0xE4
	private float <worstAngle>5__30; // 0xE8
	private float <worstZero>5__31; // 0xEC
	private float <worstMiss>5__32; // 0xF0
	private float <worstEye>5__33; // 0xF4
	private string <firstFail>5__34; // 0xF8
	[TupleElementNames(new[] { "a", "b", "dist" })]
	private List<ValueTuple<Vector3, Vector3, float>> <segs>5__35; // 0x100
	private int <frameBudget>5__36; // 0x108
	private GameObject <copy>5__37; // 0x110
	private GunAttachments <catt>5__38; // 0x118
	private List.Enumerator<Loadout> <>7__wrap38; // 0x120
	private GunLaser <hl>5__40; // 0x138
	private bool <onHeld>5__41; // 0x140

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
		if ((this.__1__state != 2) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		undefined1 auVar2 [12];
		UnityEngine_Vector2_o UVar3;
		UnityEngine_Vector2_o UVar4;
		Wardraft_Weapons_SightEye_c *pWVar5;
		undefined4 uVar6;
		undefined1 auVar7 [8];
		undefined4 uVar8;
		Wardraft_Dev_LaserClearanceSelfTest__Test_d__19_o *pWVar9;
		bool bVar10;
		bool bVar11;
		ushort netCode;
		Wardraft_Weapons_Attachments_Loadout_o WVar12;
		int iVar13;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *__this_00;
		Wardraft_Interaction_IHandInteractable_o *item;
		System_Collections_Generic_List_Loadout__o *pSVar14;
		System_Predicate_Loadout__o **ppSVar15;
		UnityEngine_Transform_o **ppUVar16;
		System_Collections_Generic_List_object__o *__this_01;
		UnityEngine_MeshCollider_o *__this_02;
		UnityEngine_Mesh_o *value;
		UnityEngine_Collider_o *__this_03;
		Wardraft_Combat_PlayerCombatState_o *pWVar17;
		System_Object_array *pSVar18;
		UnityEngine_BoxCollider_o *pUVar19;
		System_String_o *pSVar20;
		UnityEngine_Transform_o *pUVar21;
		UnityEngine_Transform_o *pUVar22;
		UnityEngine_Component_o *__this_04;
		undefined8 uVar23;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar24;
		Il2CppObject *pIVar25;
		Il2CppObject *pIVar26;
		Il2CppObject *arg2;
		System_String_o *pSVar27;
		Wardraft_Weapons_Gun_o *pWVar28;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar29;
		Wardraft_Weapons_Magazine_o *pWVar30;
		UnityEngine_GameObject_o *pUVar31;
		System_Type_o *pSVar32;
		long lVar33;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		Il2CppObject *in_x3;
		MethodInfo *pMVar34;
		byte bVar35;
		System_Collections_Generic_List_ValueTuple_Vector3__Vector3__float___o *pSVar36;
		System_ValueTuple_Vector3__Vector3__float__array *pSVar37;
		System_String_array **ppSVar38;
		Wardraft_Weapons_Attachments_GunLaser_StaticFields *pWVar39;
		System_Collections_Generic_List_HandGrabber__o *__this_05;
		UnityEngine_Vector3_StaticFields *pUVar40;
		uint uVar41;
		ulong uVar42;
		Wardraft_Weapons_SightEye_StaticFields *pWVar43;
		Wardraft_Interaction_HandGrabber_o *pWVar44;
		System_String_array *pSVar45;
		Wardraft_Dev_LaserClearanceSelfTest_o *__this_06;
		Wardraft_Weapons_MagazineWell_o *pWVar46;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar47;
		System_String_o **ppSVar48;
		Wardraft_Weapons_Attachments_GunLaser_o *pWVar49;
		UnityEngine_Object_o *pUVar50;
		Wardraft_Interaction_HandGrabber_o **ppWVar51;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar52;
		int *piVar53;
		System_Collections_Generic_List_Loadout__o **ppSVar54;
		Wardraft_Combat_PlayerHitboxes_o *x;
		System_Text_StringBuilder_o *pSVar55;
		System_Predicate_Loadout__o *pSVar56;
		ulong uVar57;
		Wardraft_Dev_LaserClearanceSelfTest___c_o *pWVar58;
		float *pfVar59;
		System_Single_array *pSVar60;
		UnityEngine_Object_o *__this_07;
		UnityEngine_Object_o *pUVar61;
		uint uVar62;
		int iVar63;
		float fVar64;
		double dVar65;
		float fVar66;
		undefined4 uVar67;
		undefined4 uVar68;
		undefined4 uVar69;
		undefined4 uVar70;
		float fVar71;
		float fVar72;
		undefined4 uVar73;
		undefined4 uVar74;
		float fVar75;
		undefined4 uVar76;
		undefined4 uVar77;
		float fVar78;
		undefined4 uVar79;
		undefined4 uVar80;
		undefined4 uVar81;
		float fVar82;
		undefined4 uVar83;
		float fVar84;
		float fVar85;
		float fVar86;
		float fVar87;
		float fVar88;
		float fVar89;
		float fVar90;
		UnityEngine_Vector3_o UVar91;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar92;
		UnityEngine_Vector3_o UVar93;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Quaternion_o UVar94;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o direction_00;
		undefined1 auVar95 [16];
		float fStack_284;
		float fStack_280;
		float fStack_27c;
		undefined4 uStack_278;
		float fStack_274;
		undefined1 auStack_270 [8];
		float fStack_268;
		float fStack_264;
		float fStack_260;
		float fStack_25c;
		float fStack_258;
		float fStack_254;
		undefined8 uStack_250;
		undefined8 uStack_248;
		System_Collections_Generic_List_T__o *pSStack_238;
		float fStack_230;
		float fStack_22c;
		float fStack_228;
		float fStack_224;
		float fStack_220;
		long lStack_218;
		Wardraft_Dev_LaserClearanceSelfTest__Test_d__19_o **appWStack_210 [2];
		undefined4 uStack_200;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_1f8 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_1f0;
		UnityEngine_RaycastHit_o UStack_1d0;
		float fStack_1a0;
		float fStack_19c;
		float fStack_198;
		float fStack_194;
		float fStack_190;
		float fStack_18c;
		float afStack_188 [2];
		System_Collections_Generic_List_T__o *pSStack_180;
		undefined8 uStack_178;
		float fStack_170;
		float fStack_16c;
		float fStack_168;
		float fStack_164;
		float fStack_160;
		float fStack_15c;
		float fStack_158;
		undefined4 uStack_154;
		UnityEngine_Transform_o *pUStack_150;
		undefined1 auStack_144 [12];
		float fStack_138;
		UnityEngine_Vector3_o UStack_130;
		UnityEngine_Vector3_o UStack_120;
		UnityEngine_Vector3_o UStack_110;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		float fStack_f0;
		float fStack_ec;
		Wardraft_Weapons_Attachments_GunLaser_o *pWStack_e8;
		UnityEngine_Object_o *pUStack_e0;
		System_Collections_Generic_List_object__o *apSStack_d8 [2];
		Wardraft_Dev_LaserClearanceSelfTest__Test_d__19_o *pWStack_c8;
		undefined1 auStack_c0 [4];
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;

		pWStack_c8 = this;
		appWStack_210[0] = &pWStack_c8;
		UStack_110.z = 0.0;
		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		UStack_120.z = 0.0;
		UStack_120.x = 0.0;
		UStack_120.y = 0.0;
		UStack_130.z = 0.0;
		UStack_130.x = 0.0;
		UStack_130.y = 0.0;
		fStack_138 = 0.0;
		auStack_144._4_8_ = 0;
		auStack_144[0] = 0;
		pUStack_150 = 0x0;
		fStack_1a0 = 0.0;
		fStack_19c = 0.0;
		fStack_198 = 0.0;
		fStack_194 = 0.0;
		afStack_188[0] = 0.0;
		fStack_190 = 0.0;
		fStack_18c = 0.0;
		SStack_1f0._list = 0x0;
		SStack_1f0._index = 0;
		SStack_1f0._version = 0;
		SStack_1f0._current = 0x0;
		aWStack_1f8[0].code = 0;
		uStack_200 = 0;
		pWStack_e8 = 0x0;
		fStack_f0 = 0.0;
		fStack_ec = 0.0;
		apSStack_d8[0] = 0x0;
		pUStack_e0 = 0x0;
		uStack_f8 = 0;
		uStack_100 = 0;
		fStack_168 = 0.0;
		fStack_164 = 0.0;
		fStack_170 = 0.0;
		fStack_16c = 0.0;
		fStack_158 = 0.0;
		uStack_154 = 0;
		fStack_160 = 0.0;
		fStack_15c = 0.0;
		uStack_178 = 0;
		pSStack_180 = 0x0;
		UStack_1d0.m_UV.y = 0.0;
		UStack_1d0.m_Collider = 0;
		UStack_1d0.m_UV.x = 0.0;
		UStack_1d0.m_Point.z = 0.0;
		UStack_1d0.m_Normal.x = 0.0;
		UStack_1d0.m_Point.x = 0.0;
		UStack_1d0.m_Point.y = 0.0;
		UStack_1d0.m_FaceID = 0;
		UStack_1d0.m_Distance = 0.0;
		UStack_1d0.m_Normal.y = 0.0;
		UStack_1d0.m_Normal.z = 0.0;
		lStack_218 = 0;
		if (8 < (uint)pWStack_c8.__1__state) {
			fStack_16c = 0.0;
			fStack_170 = 0.0;
			fStack_19c = 0.0;
			fStack_1a0 = 0.0;
			fStack_ec = 0.0;
			fStack_f0 = 0.0;
			apSStack_d8[0] = 0x0;
			pUStack_e0 = 0x0;
			pWStack_e8 = 0x0;
			uStack_f8 = 0;
			uStack_100 = 0;
			UStack_110.z = 0.0;
			UStack_110.x = 0.0;
			UStack_110.y = 0.0;
			UStack_120.z = 0.0;
			UStack_120.x = 0.0;
			UStack_120.y = 0.0;
			UStack_130.z = 0.0;
			UStack_130.x = 0.0;
			UStack_130.y = 0.0;
			fStack_138 = 0.0;
			auStack_144._4_8_ = 0;
			auStack_144[0] = 0;
			pUStack_150 = 0x0;
			uStack_154 = 0;
			fStack_158 = 0.0;
			fStack_15c = 0.0;
			fStack_160 = 0.0;
			fStack_164 = 0.0;
			fStack_168 = 0.0;
			uStack_178 = 0;
			pSStack_180 = 0x0;
			afStack_188[0] = 0.0;
			fStack_18c = 0.0;
			fStack_190 = 0.0;
			fStack_194 = 0.0;
			fStack_198 = 0.0;
			UStack_1d0.m_UV.y = 0.0;
			UStack_1d0.m_Collider = 0;
			UStack_1d0.m_UV.x = 0.0;
			UStack_1d0.m_Distance = 0.0;
			UStack_1d0.m_FaceID = 0;
			UStack_1d0.m_Normal.y = 0.0;
			UStack_1d0.m_Normal.z = 0.0;
			UStack_1d0.m_Point.z = 0.0;
			UStack_1d0.m_Normal.x = 0.0;
			UStack_1d0.m_Point.x = 0.0;
			UStack_1d0.m_Point.y = 0.0;
			SStack_1f0._current = 0x0;
			SStack_1f0._index = 0;
			SStack_1f0._version = 0;
			SStack_1f0._list = 0x0;
			aWStack_1f8[0].code = 0;
			uStack_200 = 0;
			lStack_218 = 0;
			bVar10 = false;
			goto LAB_02a352bc;
		}
		__this_06 = pWStack_c8.__4__this;
		switch(pWStack_c8.__1__state) {
		case 0:
			pWStack_c8.__1__state = -1;
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_LaserClearanceSelfTest._Running_k__BackingField = true;
			__this_06.fails = 0;
			pSVar55 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar55,"=== Laser (Siege style): lens start, zero, fixed beam, clearance, held rule ===\n");
			__this_06.r = pSVar55;
			func_0x026009b8(&__this_06.r,pSVar55);
			__this_00 = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar10) {
				pUVar50 =  Wardraft_Weapons_Attachments_AttachmentLibrary.Prefab(__this_00,6,"");
			}
			else {
				pUVar50 = 0x0;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
			if (bVar10) {
				pUVar50 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar50,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunLaser>__);
			}
			else {
				pUVar50 = 0x0;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
			if (bVar10) {
				pUVar61 = pUVar50[1].m_CachedPtr;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar61,null);
				if (!bVar10) goto code_r0x02a335d8;
				pUVar50 =  UnityEngine_Renderer.get_sharedMaterial(pUVar50[1].m_CachedPtr);
			}
			else {
		code_r0x02a335d8:
				pUVar50 = 0x0;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
			fVar90 = -1.0;
			if (bVar10) {
				fVar90 = UnityEngine_Material.GetFloat(pUVar50,"_Width");
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
			fVar71 = -1.0;
			if (bVar10) {
				fVar71 = UnityEngine_Material.GetFloat(pUVar50,"_MinAngle");
			}
			if ((1e-05 <= ABS(fVar90 + -0.0018)) || (1e-05 <= ABS(fVar71 + -0.0012))) {
				bVar10 = false;
			}
			else {
				bVar10 = true;
			}
			auStack_270._0_4_ = fVar90 * 1000.0;
			pIVar25 = func_0x02600b74(float_TypeInfo,auStack_270);
			auStack_c0 = (undefined1  [4])(fVar71 * 1000.0);
			pIVar26 = func_0x02600b74(float_TypeInfo,auStack_c0);
			pSStack_238 = CONCAT44(pSStack_238._4_4_,0x3fa66666);
			in_x3 = func_0x02600b74(float_TypeInfo,&pSStack_238);
			pSVar20 = System_String.Format("laser width: beam {0:F2} mm (want 1.80), min angle {1:F2} mrad (want 1.20), dot x{2:F2} (want 1.30)",pIVar25,pIVar26,in_x3);
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,bVar10,pSVar20,in_x3);
			pWVar47 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			pWStack_c8._ilib_5__2 = pWVar47;
			func_0x026009b8();
			(pWStack_c8.__8__1).probe = 0x1f;
			uVar41 = 0x1f;
			do {
				pSVar20 = UnityEngine_LayerMask.LayerToName(uVar41);
				bVar10 = System_String.IsNullOrEmpty(pSVar20);
				if (bVar10) {
					(pWStack_c8.__8__1).probe = uVar41;
					break;
				}
				bVar10 = 8 < uVar41;
				uVar41 = uVar41 - 1;
			} while (bVar10);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Physics.get_queriesHitBackfaces();
			pWStack_c8._backfaces_5__3 = bVar10;
			UnityEngine_Physics.set_queriesHitBackfaces(true);
			(pWStack_c8._origin_5__4).z = 0.0;
			(pWStack_c8._origin_5__4).x = 0.0;
			(pWStack_c8._origin_5__4).y = 320.0;
			pUVar31 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar31,"__LaserWall");
			pWStack_c8._wall_5__5 = pUVar31;
			func_0x026009b8(&pWStack_c8._wall_5__5,pUVar31);
			pUVar19 =  UnityEngine_GameObject.AddComponent<object>(pWStack_c8._wall_5__5,  Method_UnityEngine_GameObject_AddComponent<BoxCollider>__);
			pWStack_c8._wc_5__6 = pUVar19;
			func_0x026009b8();
			value_00.z = 0.2;
			value_00.x = 20.0;
			value_00.y = 20.0;
			UnityEngine_BoxCollider.set_size(pWStack_c8._wc_5__6,value_00);
			UnityEngine_GameObject.set_layer(pWStack_c8._wall_5__5,0);
			pUVar31 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar31,"__LaserEye");
			pUVar21 = UnityEngine_GameObject.get_transform(pUVar31);
			pWStack_c8._eyeT_5__7 = pUVar21;
			func_0x026009b8();
			pWStack_c8._total_5__8 = 0;
			pWStack_c8._allHits_5__9 = 0;
			pWStack_c8._dotBad_5__10 = 0;
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo);
			}
			pWStack_c8.__7__wrap12 = Wardraft_Dev_LaserClearanceSelfTest.Keys;
			func_0x026009b8();
			uVar41 = 0;
			pWStack_c8.__7__wrap13 = 0;
			while( true ) {
				ppSVar38 = &pWStack_c8.__7__wrap12;
				pSVar45 = *ppSVar38;
				uVar62 = (uint)pSVar45.Length;
				if ((int)uVar62 <= (int)uVar41) break;
				pWVar47 = pWStack_c8._ilib_5__2;
				pSVar20 = pSVar45[(int)uVar41];
				iVar13 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar47,pSVar20);
				pUVar31 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar47,iVar13);
				pWStack_c8._gp_5__15 = pUVar31;
				func_0x026009b8();
				pIVar25 = UnityEngine_GameObject.GetComponent<object>(pWStack_c8._gp_5__15, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				pSVar27 = UnityEngine_Object.get_name(pIVar25[2].klass);
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar24 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar27);
				pWStack_c8._spec_5__16 = pWVar24;
				func_0x026009b8();
				if ((pWStack_c8._spec_5__16 != null) && (pWStack_c8._spec_5__16.laser != false)) {
					pUVar31 = pWStack_c8._gp_5__15;
					UVar92 = pWStack_c8._origin_5__4;
					pMVar34 = extraout_x1_06;
					UVar94 = UnityEngine_Quaternion.identityQuaternion;
					if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar34 = extraout_x1_08;
					}
					pUVar31 = Wardraft_Dev_LaserClearanceSelfTest.SpawnPlain(pUVar31,UVar92,UVar94,pMVar34);
					pWStack_c8._go_5__17 = pUVar31;
					func_0x026009b8();
					pWVar28 =  UnityEngine_GameObject.GetComponent<object>(pWStack_c8._go_5__17, Method_UnityEngine_GameObject_GetComponent<Gun>__);
					pWStack_c8._g_5__18 = pWVar28;
					func_0x026009b8();
					pWVar29 =  UnityEngine_GameObject.GetComponent<object>(pWStack_c8._go_5__17,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
					pWStack_c8._att_5__19 = pWVar29;
					func_0x026009b8();
					pWStack_c8._mag_5__20 = 0x0;
					func_0x026009b8(&pWStack_c8._mag_5__20,0);
					pWVar46 = pWStack_c8._g_5__18.magazineWell;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pWVar46,null);
					if (bVar10) {
						pWVar28 = pWStack_c8._g_5__18;
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar20 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(pWVar28);
						pWVar47 = pWStack_c8._ilib_5__2;
						iVar13 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar47,pSVar20);
						pUVar50 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar47,iVar13);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
						if (bVar10) {
							fVar72 = (pWStack_c8._origin_5__4).x;
							fVar71 = (pWStack_c8._origin_5__4).y;
							fVar90 = (pWStack_c8._origin_5__4).z;
							pMVar34 = extraout_x1_09;
							pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar85 = (pUVar40.downVector).x;
							fVar82 = (pUVar40.downVector).y;
							fVar86 = (pUVar40.downVector).z;
							UVar94 = UnityEngine_Quaternion.identityQuaternion;
							if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar34 = extraout_x1_12;
							}
							at.x = fVar72 + fVar85;
							at.y = fVar71 + fVar82;
							at.z = fVar90 + fVar86;
							pUVar31 = Wardraft_Dev_LaserClearanceSelfTest.SpawnPlain(pUVar50,at,UVar94,pMVar34);
							pWVar30 =  UnityEngine_GameObject.GetComponent<object>(pUVar31, Method_UnityEngine_GameObject_GetComponent<Magazine>__);
							pWStack_c8._mag_5__20 = pWVar30;
							func_0x026009b8();
						}
					}
					pWStack_c8.__2__current = 0x0;
					func_0x026009b8(&pWStack_c8.__2__current,0);
					bVar10 = true;
					pWStack_c8.__1__state = 1;
					goto LAB_02a352bc;
				}
				pSVar20 = System_String.Concat(pSVar20,": no laser in the catalog");
				Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,false,pSVar20,in_x3);
		code_r0x02a34a1c:
				uVar41 = pWStack_c8.__7__wrap13 + 1;
				pWStack_c8.__7__wrap13 = uVar41;
			}
			*ppSVar38 = 0x0;
			func_0x026009b8(ppSVar38,0);
			pUVar50 = pWStack_c8._wall_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar50);
			pUVar50 =  UnityEngine_Component.get_gameObject(pWStack_c8._eyeT_5__7);
			UnityEngine_Object.Destroy(pUVar50);
			bVar10 = pWStack_c8._backfaces_5__3;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.set_queriesHitBackfaces(bVar10 != false);
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar39 = Wardraft_Weapons_Attachments_GunLaser_TypeInfo.static_fields;
			(pWVar39.TestLocalHeld).hasValue = false;
			(pWVar39.TestLocalHeld).value = false;
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = pWStack_c8;
			__this_05 = Wardraft_Interaction_HandGrabber.All;
			if (__this_05._size < 1) {
				pWVar44 = 0x0;
			}
			else {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					__this_05 = Wardraft_Interaction_HandGrabber.All;
				}
				pWVar44 =  System_Collections_Generic_List<object>.get_Item(__this_05,0,  Method_System_Collections_Generic_List<HandGrabber>_get_Item__);
			}
			ppWVar51 = &pWVar9._hand_5__11;
			*ppWVar51 = pWVar44;
			func_0x026009b8(ppWVar51);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar52 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			pWStack_c8._driver_5__12 = pWVar52;
			func_0x026009b8();
			bVar10 = UnityEngine_Object.op_Inequality(pWStack_c8._driver_5__12, 0x0);
			if (bVar10) {
				UnityEngine_Behaviour.set_enabled(pWStack_c8._driver_5__12,false);
			}
			pWVar44 = pWStack_c8._hand_5__11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Equality(pWVar44,null);
			if (!bVar10) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				aWStack_1f8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
				WVar12 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_1f8,3,6);
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Weapons_Attachments_LoadoutStore.Set("MartenC5Data",WVar12);
				pWVar47 = pWStack_c8._ilib_5__2;
				iVar13 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar47,"MartenC5");
				pUVar31 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar47,iVar13);
				pUVar21 = UnityEngine_Component.get_transform(pWStack_c8._hand_5__11);
				UVar92 = UnityEngine_Transform.get_position(pUVar21);
				pUVar21 = UnityEngine_Component.get_transform(pWStack_c8._hand_5__11);
				UVar93 = UnityEngine_Transform.get_forward(pUVar21);
				UVar94 = UnityEngine_Quaternion.identityQuaternion;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				position_02.x = UVar92.x + UVar93.x * 0.3;
				position_02.y = UVar92.y + UVar93.y * 0.3;
				position_02.z = UVar92.z + UVar93.z * 0.3;
				pUVar31 =  UnityEngine_Object.Instantiate<object>(pUVar31,position_02,UVar94, Method_UnityEngine_Object_Instantiate<GameObject>__);
				pWStack_c8._copy_5__37 = pUVar31;
				func_0x026009b8(&pWStack_c8._copy_5__37);
				pSVar18 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_c8._copy_5__37,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__);
				uVar41 = (uint)pSVar18.Length;
				if (0 < (int)uVar41) {
					uVar62 = 0;
					do {
						pUVar50 = pSVar18[(int)uVar62];
						pSVar32 = System_Object.GetType(pUVar50);
						lVar33 = (*(pSVar32.klass.vtable)._24_unknown.methodPtr) (pSVar32,(pSVar32.klass.vtable)._24_unknown.method);
						if (lVar33 != 0) {
							pSVar32 = System_Object.GetType(pUVar50);
							pSVar20 =  (*(pSVar32.klass.vtable)._24_unknown.methodPtr) (pSVar32,(pSVar32.klass.vtable)._24_unknown.method);
							bVar10 = System_String.StartsWith(pSVar20,"Wardraft.Network");
							if (bVar10) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(pUVar50);
							}
						}
						uVar41 = (uint)pSVar18.Length;
						uVar62 = uVar62 + 1;
					} while ((int)uVar62 < (int)uVar41);
				}
				pWStack_c8.__2__current = 0x0;
				func_0x026009b8(&pWStack_c8.__2__current,0);
				iVar13 = 4;
				break;
			}
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,false,"E held rule: no local hand (play the core scene)",in_x3);
			goto code_r0x02a34c18;
		case 1:
			pWStack_c8.__1__state = -1;
			pWVar30 = pWStack_c8._mag_5__20;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar30,null);
			if (bVar10) {
				pWVar46 = pWStack_c8._g_5__18.magazineWell;
				Wardraft_Weapons_MagazineWell.InsertFromNetwork(pWVar46,pWStack_c8._mag_5__20);
				pWVar46 = pWStack_c8._g_5__18.magazineWell;
				Wardraft_Weapons_MagazineWell.FinishSeating(pWVar46);
			}
			auStack_270 = (undefined1  [8])((ulong)auStack_270 & 0xffffffffffff0000);
			System_Nullable<bool>.ctor(auStack_270,true, Method_System_Nullable<bool>__ctor__);
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auVar7 = auStack_270;
			pWVar39 = Wardraft_Weapons_Attachments_GunLaser_TypeInfo.static_fields;
			(pWVar39.TestLocalHeld).hasValue = (bool)auStack_270[0];
			(pWVar39.TestLocalHeld).value = (bool)auStack_270[1];
			pWVar24 = pWStack_c8._spec_5__16;
			auStack_270 = auVar7;
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = Wardraft_Dev_InHandAttachmentSelfTest.AllCombos(pWVar24,false);
			if ((Wardraft_Dev_LaserClearanceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = pWStack_c8;
			pSVar56 = Wardraft_Dev_LaserClearanceSelfTest_<>c.__9__19_0;
			if (pSVar56 == null) {
				if ((Wardraft_Dev_LaserClearanceSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar58 = Wardraft_Dev_LaserClearanceSelfTest_<>c.__9;
				pSVar56 = func_0x02600c80(System_Predicate<Loadout>_TypeInfo);
				in_x3 = 0x0;
				FUN_0392224c(pSVar56,pWVar58,Method_Wardraft_Dev_LaserClearanceSelfTest_<>c_<Test>b__19_0__);
				ppSVar15 = &Wardraft_Dev_LaserClearanceSelfTest_<>c.__9__19_0;
				*ppSVar15 = pSVar56;
				func_0x026009b8(ppSVar15,pSVar56);
			}
			pSVar14 =  FUN_036107d4(pSVar14,pSVar56,Method_System_Collections_Generic_List<Loadout>_FindAll__);
			ppSVar54 = &pWVar9._combos_5__21;
			*ppSVar54 = pSVar14;
			func_0x026009b8(ppSVar54);
			pWStack_c8._firstFail_5__34 = 0x0;
			pWStack_c8._syncBad_5__28 = 0;
			pWStack_c8._worstLens_5__29 = 0.0;
			pWStack_c8._zeroBad_5__26 = 0;
			pWStack_c8._eyeBad_5__27 = 0;
			pWStack_c8._worstMiss_5__32 = 0.0;
			pWStack_c8._worstEye_5__33 = 0.0;
			pWStack_c8._worstAngle_5__30 = 0.0;
			pWStack_c8._worstZero_5__31 = 0.0;
			pWStack_c8._dotErr_5__24 = 0;
			pWStack_c8._lensBad_5__25 = 0;
			pWStack_c8._hits_5__22 = 0;
			pWStack_c8._n_5__23 = 0;
			func_0x026009b8(&pWStack_c8._firstFail_5__34,0);
			pSVar36 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_float>>_TypeInfo);
			FUN_035a11ec(pSVar36, Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_float>>__ctor__);
			pWStack_c8._segs_5__35 = pSVar36;
			func_0x026009b8(&pWStack_c8._segs_5__35,pSVar36);
			pWStack_c8._frameBudget_5__36 = 0;
			pUVar31 = pWStack_c8._gp_5__15;
			UVar92 = pWStack_c8._origin_5__4;
			pMVar34 = extraout_x1_02;
			UVar94 = UnityEngine_Quaternion.identityQuaternion;
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar34 = extraout_x1_04;
			}
			pUVar31 = Wardraft_Dev_LaserClearanceSelfTest.SpawnPlain(pUVar31,UVar92,UVar94,pMVar34);
			pWStack_c8._copy_5__37 = pUVar31;
			func_0x026009b8(&pWStack_c8._copy_5__37);
			pWVar29 =  UnityEngine_GameObject.GetComponent<object>(pWStack_c8._copy_5__37,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			pWStack_c8._catt_5__38 = pWVar29;
			func_0x026009b8(&pWStack_c8._catt_5__38);
			UnityEngine_GameObject.SetActive(pWStack_c8._copy_5__37,false);
			System_Collections_Generic_List<Loadout>.GetEnumerator(auStack_c0, pWStack_c8._combos_5__21, Method_System_Collections_Generic_List<Loadout>_GetEnumerator__);
			auStack_270 = (undefined1  [8])CONCAT44(fStack_bc,auStack_c0);
			fStack_268 = fStack_b8;
			fStack_264 = fStack_b4;
			fStack_260 = fStack_b0;
			fStack_25c = fStack_ac;
			*(ulong *)&(pWStack_c8.__7__wrap38)._current = CONCAT44(fStack_ac,fStack_b0);
			(pWStack_c8.__7__wrap38)._index = (int)fStack_b8;
			(pWStack_c8.__7__wrap38)._version = (int)fStack_b4;
			(pWStack_c8.__7__wrap38)._list = auStack_270;
			func_0x026009b8(&pWStack_c8.__7__wrap38,0);
		case 2:
			pWStack_c8.__1__state = -3;
		code_r0x02a30b10:
			while (bVar10 = System_Collections_Generic_List_Enumerator<Loadout>.MoveNext(&pWStack_c8.__7__wrap38,  Method_System_Collections_Generic_List_Enumerator<Loadout>_MoveNext__), bVar10) {
				WVar12.code = (pWStack_c8.__7__wrap38)._current.code;
				Wardraft_Weapons_Attachments_GunAttachments.Apply(pWStack_c8._att_5__19,WVar12);
				pUStack_e0 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_c8._att_5__19,3);
				func_0x026009b8(&pUStack_e0);
				pUVar50 = pUStack_e0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
				if (bVar10) {
					pWStack_e8 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUStack_e0,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunLaser>__);
				}
				else {
					pWStack_e8 = 0x0;
				}
				func_0x026009b8(&pWStack_e8);
				pWVar49 = pWStack_e8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Equality(pWVar49,null);
				if (!bVar10) {
					pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
					UVar92 = pWStack_c8._origin_5__4;
					UnityEngine_Transform.SetPositionAndRotation(pUVar21,UVar92,UnityEngine_Quaternion.identityQuaternion);
					UnityEngine_GameObject.SetActive(pWStack_c8._wall_5__5,false);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.SyncTransforms();
					Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWStack_e8);
					fVar90 = (pWStack_e8._BeamStart_k__BackingField).x;
					fVar71 = (pWStack_e8._BeamStart_k__BackingField).y;
					fVar72 = (pWStack_e8._BeamStart_k__BackingField).z;
					UVar92 = UnityEngine_Transform.get_position(pWStack_e8.emitter);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar90 = fVar90 - UVar92.x;
					fVar71 = fVar71 - UVar92.y;
					fVar72 = fVar72 - UVar92.z;
					fVar90 = SQRT(fVar72 * fVar72 + fVar90 * fVar90 + fVar71 * fVar71);
					if (1e-05 < fVar90) {
		code_r0x02a30dc0:
						pWStack_c8._lensBad_5__25 = pWStack_c8._lensBad_5__25 + 1;
					}
					else {
						if (pWStack_e8._BeamStartOffset_k__BackingField != 0.0) goto code_r0x02a30dc0;
					}
					fVar71 = pWStack_c8._worstLens_5__29;
					if (pWStack_c8._worstLens_5__29 <= fVar90) {
						fVar71 = fVar90;
					}
					pWStack_c8._worstLens_5__29 = fVar71;
					Wardraft_Weapons_Gun.SightLine(pWStack_c8._g_5__18,(auStack_144 + 4),&UStack_110, auStack_144,&pUStack_150);
					pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
					UVar92 = UnityEngine_Transform.TransformDirection(pUVar21,UStack_110.x,UStack_110.y,UStack_110.z);
					fVar72 = UVar92.z;
					fVar71 = UVar92.y;
					fVar90 = UVar92.x;
					auStack_144._4_8_ = UVar92._0_8_;
					fStack_138 = fVar72;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar86 = SQRT(fVar72 * fVar72 + fVar90 * fVar90 + fVar71 * fVar71);
					if (fVar86 <= 1e-05) {
						pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar90 = (pUVar40.zeroVector).x;
						fStack_f0 = (pUVar40.zeroVector).y;
						fStack_ec = (pUVar40.zeroVector).z;
					}
					else {
						fVar90 = fVar90 / fVar86;
						fStack_f0 = fVar71 / fVar86;
						fStack_ec = fVar72 / fVar86;
					}
					uStack_f8._4_4_ = fVar90;
					UVar92 = Wardraft_Weapons_Gun.get_BoreTip(pWStack_c8._g_5__18);
					fVar72 = fStack_ec;
					fVar71 = fStack_f0;
					fVar90 = uStack_f8._4_4_;
					uStack_100 = UVar92._0_8_;
					uStack_f8 = CONCAT44(uStack_f8._4_4_,UVar92.z);
					fVar82 = (pWStack_e8._BeamDir_k__BackingField).x;
					fVar85 = (pWStack_e8._BeamDir_k__BackingField).y;
					fVar86 = (pWStack_e8._BeamDir_k__BackingField).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar88 = SQRT((fVar86 * fVar86 + fVar82 * fVar82 + fVar85 * fVar85) * (fVar72 * fVar72 + fVar90 * fVar90 + fVar71 * fVar71));
					fVar78 = 0.0;
					if (1e-15 <= fVar88) {
						fVar88 = (fVar86 * fVar72 + fVar82 * fVar90 + fVar85 * fVar71) / fVar88;
						if (fVar88 < -1.0) {
							fVar88 = -1.0;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar65 = (double)FUN_05699c10((double)fVar88);
						fVar78 = (float)dVar65 * 57.29578;
					}
					if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar71 = (float)Wardraft_Dev_LaserClearanceSelfTest.<Test>g__GapAt_19_1(0x41700000,&uStack_100);
					fVar72 = (float)Wardraft_Dev_LaserClearanceSelfTest.<Test>g__GapAt_19_1(0x40a00000,&uStack_100);
					fVar86 = (float)Wardraft_Dev_LaserClearanceSelfTest.<Test>g__GapAt_19_1(0x41f00000,&uStack_100);
					fVar82 = (float)Wardraft_Dev_LaserClearanceSelfTest.<Test>g__GapAt_19_1(0,&uStack_100);
					fVar90 = pWStack_c8._worstAngle_5__30;
					if (pWStack_c8._worstAngle_5__30 <= fVar78) {
						fVar90 = fVar78;
					}
					fVar85 = pWStack_c8._worstMiss_5__32;
					if (pWStack_c8._worstMiss_5__32 <= fVar71) {
						fVar85 = fVar71;
					}
					fVar88 = fVar72;
					if (fVar72 <= fVar86) {
						fVar88 = fVar86;
					}
					fVar84 = pWStack_c8._worstZero_5__31;
					if (pWStack_c8._worstZero_5__31 <= fVar88) {
						fVar84 = fVar88;
					}
					pWStack_c8._worstAngle_5__30 = fVar90;
					pWStack_c8._worstZero_5__31 = fVar84;
					pWStack_c8._worstMiss_5__32 = fVar85;
					if ((((0.5 < fVar78) || (0.003 < fVar71)) || (fVar82 < fVar72)) || (fVar82 * 1.05 + 0.003 < fVar86)) {
						pWStack_c8._zeroBad_5__26 = pWStack_c8._zeroBad_5__26 + 1;
					}
					fVar82 = (pWStack_e8._BeamStart_k__BackingField).x;
					fVar90 = (pWStack_e8._BeamStart_k__BackingField).y;
					fVar71 = (pWStack_e8._BeamStart_k__BackingField).z;
					fVar85 = (pWStack_e8._BeamDir_k__BackingField).x;
					fVar72 = (pWStack_e8._BeamDir_k__BackingField).y;
					fVar86 = (pWStack_e8._BeamDir_k__BackingField).z;
					in_x3 = auStack_144;
					bVar10 = Wardraft_Weapons_Gun.SightLine(pWStack_c8._g_5__18,&UStack_120,&UStack_130,(byte *)in_x3,&pUStack_150);
					if (bVar10) {
						pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
						UVar92 = UnityEngine_Transform.TransformPoint(pUVar21,UStack_120.x,UStack_120.y,UStack_120.z);
						pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
						UVar93 = UnityEngine_Transform.TransformDirection(pUVar21,UStack_130.x,UStack_130.y,UStack_130.z);
						lVar33 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
						uVar42 = *(ulong *)(lVar33 + 0x18);
						fVar88 = (UnityEngine_Vector3.zeroVector).z;
						*(undefined8 *)(lVar33 + 0x20) = *(undefined8 *)&UnityEngine_Vector3.zeroVector;
						*(float *)(lVar33 + 0x28) = fVar88;
						if (cRam0000000005e091e6 == '\0') {
							func_0x02600a0c();
							cRam0000000005e091e6 = '\x01';
							uVar42 = *(ulong *)(lVar33 + 0x18);
						}
						uVar41 = (uint)uVar42;
						pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar88 = (pUVar40.rightVector).z;
						uVar67 = (pUVar40.rightVector).x;
						uVar69 = (pUVar40.rightVector).y;
						*(ulong *)(lVar33 + 0x2c) = CONCAT44((float)uVar69 * 0.02,(float)uVar67 * 0.02);
						*(float *)(lVar33 + 0x34) = fVar88 * 0.02;
						if (cRam0000000005e09137 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09137 = '\x01';
							uVar42 = *(ulong *)(lVar33 + 0x18);
							uVar41 = (uint)uVar42;
						}
						uVar42 = uVar42 & 0xffffffff;
						pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar88 = (pUVar40.upVector).z;
						uVar68 = (pUVar40.upVector).x;
						uVar70 = (pUVar40.upVector).y;
						*(ulong *)(lVar33 + 0x38) = CONCAT44((float)uVar70 * 0.015,(float)uVar68 * 0.015);
						*(float *)(lVar33 + 0x40) = fVar88 * 0.015;
						if (0 < (int)uVar41) {
							uVar57 = 0;
							pfVar59 = (float *)(lVar33 + 0x28);
							do {
								fVar88 = *pfVar59;
								pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
								UVar94 = UnityEngine_Transform.get_rotation(pUVar21);
								point.z = fVar88;
								point.x = pfVar59[-2];
								point.y = pfVar59[-1];
								UVar91 = UnityEngine_Quaternion.op_Multiply(UVar94,point);
								fVar78 = (UVar92.y - UVar93.y * 0.12) + UVar91.y;
								fVar84 = (UVar92.z - UVar93.z * 0.12) + UVar91.z;
								fVar88 = (UVar92.x - UVar93.x * 0.12) + UVar91.x;
								auStack_270 = (undefined1  [8])0x0;
								fStack_268 = 0.0;
								fStack_264 = 0.0;
								UVar91.y = fVar78;
								UVar91.x = fVar88;
								UVar91.z = fVar84;
								System_Nullable<Vector3>.ctor(auStack_270,UVar91, Method_System_Nullable<Vector3>__ctor__);
								pWVar5 = Wardraft_Weapons_SightEye_TypeInfo;
								fStack_b8 = fStack_268;
								fStack_b4 = fStack_264;
								auStack_c0 = auStack_270._0_4_;
								fStack_bc = auStack_270._4_4_;
								pWVar43 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
								(pWVar43.TestRight).value.y = fStack_268;
								(pWVar43.TestRight).value.z = fStack_264;
								(pWVar43.TestRight).hasValue = (bool)auStack_270[0];
								*(undefined3 *)&(pWVar43.TestRight).field_0x1 = auStack_270._1_3_;
								(pWVar43.TestRight).value.x = (float)auStack_270._4_4_;
								pWVar43 = pWVar5.static_fields;
								(pWVar43.TestLeft).value.y = fStack_268;
								(pWVar43.TestLeft).value.z = fStack_264;
								(pWVar43.TestLeft).hasValue = (bool)auStack_270[0];
								*(undefined3 *)&(pWVar43.TestLeft).field_0x1 = auStack_270._1_3_;
								(pWVar43.TestLeft).value.x = (float)auStack_270._4_4_;
								pUVar22 = pWStack_c8._eyeT_5__7;
								pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
								UVar91 = UnityEngine_Transform.get_up(pUVar21);
								UVar94 = UnityEngine_Quaternion.LookRotation(UVar93,UVar91);
								position.y = fVar78;
								position.x = fVar88;
								position.z = fVar84;
								UnityEngine_Transform.SetPositionAndRotation(pUVar22,position,UVar94);
								pUVar21 = pWStack_c8._eyeT_5__7;
								if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppUVar16 = &Wardraft_Weapons_ScopeView.TestEye;
								*ppUVar16 = pUVar21;
								func_0x026009b8(ppUVar16,pUVar21);
								Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWStack_e8);
								fVar88 = (pWStack_e8._BeamStart_k__BackingField).x;
								fVar78 = (pWStack_e8._BeamStart_k__BackingField).y;
								fVar84 = (pWStack_e8._BeamStart_k__BackingField).z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar89 = (pWStack_e8._BeamDir_k__BackingField).x;
								fVar87 = (pWStack_e8._BeamDir_k__BackingField).y;
								fVar75 = (pWStack_e8._BeamDir_k__BackingField).z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar66 = SQRT((fVar86 * fVar86 + fVar85 * fVar85 + fVar72 * fVar72) * (fVar75 * fVar75 + fVar89 * fVar89 + fVar87 * fVar87));
								fVar64 = 0.0;
								if (1e-15 <= fVar66) {
									fVar66 = (fVar86 * fVar75 + fVar85 * fVar89 + fVar72 * fVar87) / fVar66;
									if (fVar66 < -1.0) {
										fVar66 = -1.0;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									dVar65 = (double)FUN_05699c10((double)fVar66);
									fVar64 = (float)dVar65 * 57.29578;
								}
								fVar88 = fVar88 - fVar82;
								fVar78 = fVar78 - fVar90;
								fVar84 = fVar84 - fVar71;
								fVar78 = SQRT(fVar84 * fVar84 + fVar88 * fVar88 + fVar78 * fVar78) + fVar64 * 0.001;
								fVar88 = pWStack_c8._worstEye_5__33;
								if (pWStack_c8._worstEye_5__33 <= fVar78) {
									fVar88 = fVar78;
								}
								pWStack_c8._worstEye_5__33 = fVar88;
								if (1e-05 < fVar78) {
									pWStack_c8._eyeBad_5__27 = pWStack_c8._eyeBad_5__27 + 1;
								}
								uVar42 = (ulong)*(uint *)(lVar33 + 0x18);
								uVar57 = uVar57 + 1;
								pfVar59 = pfVar59 + 3;
							} while ((long)uVar57 < (long)(int)*(uint *)(lVar33 + 0x18));
						}
						pWVar5 = Wardraft_Weapons_SightEye_TypeInfo;
						pWVar43 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
						(pWVar43.TestRight).hasValue = false;
						*(undefined3 *)&(pWVar43.TestRight).field_0x1 = 0;
						(pWVar43.TestRight).value.x = 0.0;
						(pWVar43.TestRight).value.y = 0.0;
						(pWVar43.TestRight).value.z = 0.0;
						pWVar43 = pWVar5.static_fields;
						(pWVar43.TestLeft).hasValue = false;
						*(undefined3 *)&(pWVar43.TestLeft).field_0x1 = 0;
						(pWVar43.TestLeft).value.x = 0.0;
						(pWVar43.TestLeft).value.y = 0.0;
						(pWVar43.TestLeft).value.z = 0.0;
						if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppUVar16 = &Wardraft_Weapons_ScopeView.TestEye;
						*ppUVar16 = 0x0;
						func_0x026009b8(ppUVar16,0);
						Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWStack_e8);
					}
					UnityEngine_GameObject.SetActive(pWStack_c8._copy_5__37,true);
					pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._copy_5__37);
					pUVar22 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
					UVar92 = UnityEngine_Transform.get_position(pUVar22);
					pUVar22 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
					UVar94 = UnityEngine_Transform.get_rotation(pUVar22);
					UnityEngine_Transform.SetPositionAndRotation(pUVar21,UVar92,UVar94);
					pWVar29 = pWStack_c8._catt_5__38;
					netCode = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_c8._att_5__19);
					Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(pWVar29,netCode);
					pUVar50 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_c8._catt_5__38,3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
					if (bVar10) {
						pUVar31 = Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_c8._catt_5__38,3);
						pWVar49 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar31,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunLaser>__);
					}
					else {
						pWVar49 = 0x0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(pWVar49,null);
					if (!bVar10) {
						Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWVar49);
						fVar90 = (pWVar49._BeamStart_k__BackingField).x;
						uVar73 = (pWVar49._BeamStart_k__BackingField).y;
						uVar74 = (pWVar49._BeamStart_k__BackingField).z;
						fVar71 = (pWStack_e8._BeamStart_k__BackingField).x;
						uVar79 = (pWStack_e8._BeamStart_k__BackingField).y;
						uVar80 = (pWStack_e8._BeamStart_k__BackingField).z;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar90 = fVar90 - fVar71;
						if (SQRT(((float)uVar74 - (float)uVar80) * ((float)uVar74 - (float)uVar80) + fVar90 * fVar90 + ((float)uVar73 - (float)uVar79) * ((float)uVar73 - (float)uVar79)) <= 0.0001) {
							fVar72 = (pWVar49._BeamDir_k__BackingField).x;
							fVar86 = (pWVar49._BeamDir_k__BackingField).y;
							fVar90 = (pWVar49._BeamDir_k__BackingField).z;
							fVar82 = (pWStack_e8._BeamDir_k__BackingField).x;
							fVar85 = (pWStack_e8._BeamDir_k__BackingField).y;
							fVar71 = (pWStack_e8._BeamDir_k__BackingField).z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar88 = SQRT((fVar90 * fVar90 + fVar72 * fVar72 + fVar86 * fVar86) * (fVar71 * fVar71 + fVar82 * fVar82 + fVar85 * fVar85));
							if (fVar88 < 1e-15) goto code_r0x02a3187c;
							fVar88 = (fVar90 * fVar71 + fVar72 * fVar82 + fVar86 * fVar85) / fVar88;
							if (fVar88 < -1.0) {
								fVar88 = -1.0;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar65 = (double)FUN_05699c10((double)fVar88);
							if ((float)dVar65 * 57.29578 <= 0.01) goto code_r0x02a3187c;
						}
					}
					pWStack_c8._syncBad_5__28 = pWStack_c8._syncBad_5__28 + 1;
		code_r0x02a3187c:
					UnityEngine_GameObject.SetActive(pWStack_c8._copy_5__37,false);
					pSVar36 = pWStack_c8._segs_5__35;
					pSVar36._size = 0;
					pSVar36._version = pSVar36._version + 1;
					if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar60 = Wardraft_Dev_LaserClearanceSelfTest.Distances;
					if (0 < (int)pSVar60.Length) {
						uVar42 = 0;
						uVar57 = pSVar60.Length & 0xffffffff;
						do {
							fVar90 = pSVar60[uVar42];
							pUVar31 = pWStack_c8._wall_5__5;
							if (fVar90 <= 0.0) {
								UnityEngine_GameObject.SetActive(pUVar31,false);
							}
							else {
								UnityEngine_GameObject.SetActive(pUVar31,true);
								pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._wall_5__5);
								fVar82 = (pWStack_e8._BeamStart_k__BackingField).x;
								fVar85 = (pWStack_e8._BeamStart_k__BackingField).y;
								fVar88 = (pWStack_e8._BeamStart_k__BackingField).z;
								fVar71 = (pWStack_e8._BeamDir_k__BackingField).x;
								fVar72 = (pWStack_e8._BeamDir_k__BackingField).y;
								fVar86 = (pWStack_e8._BeamDir_k__BackingField).z;
								UVar94 = UnityEngine_Quaternion.LookRotation(pWStack_e8._BeamDir_k__BackingField);
								position_00.x = fVar82 + fVar90 * fVar71;
								position_00.y = fVar85 + fVar90 * fVar72;
								position_00.z = fVar88 + fVar90 * fVar86;
								UnityEngine_Transform.SetPositionAndRotation(pUVar21,position_00,UVar94);
							}
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Physics.SyncTransforms();
							Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWStack_e8);
							pUVar50 = pWStack_e8._DotCollider_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
							if (bVar10) {
								pUVar21 = UnityEngine_Component.get_transform( pWStack_e8._DotCollider_k__BackingField);
								pUVar22 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
								bVar10 = UnityEngine_Transform.IsChildOf(pUVar21,pUVar22);
								if (!bVar10) {
									pWVar30 = pWStack_c8._mag_5__20;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar10 = UnityEngine_Object.op_Inequality(pWVar30,null);
									if (bVar10) {
										pUVar21 = UnityEngine_Component.get_transform( pWStack_e8._DotCollider_k__BackingField);
										pUVar22 = UnityEngine_Component.get_transform(pWStack_c8._mag_5__20);
										bVar10 = UnityEngine_Transform.IsChildOf(pUVar21,pUVar22);
										if (bVar10) goto code_r0x02a31b94;
									}
									goto code_r0x02a31acc;
								}
		code_r0x02a31b94:
								pWStack_c8._dotErr_5__24 = pWStack_c8._dotErr_5__24 + 1;
							}
							else {
		code_r0x02a31acc:
								if (0.0 < fVar90) {
									pUVar50 = pWStack_e8._DotCollider_k__BackingField;
									pUVar61 = pWStack_c8._wc_5__6;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar10 = UnityEngine_Object.op_Inequality(pUVar50,pUVar61);
									if (!bVar10) {
										fVar71 = (pWStack_e8._BeamStart_k__BackingField).x;
										uVar76 = (pWStack_e8._BeamStart_k__BackingField).y;
										uVar77 = (pWStack_e8._BeamStart_k__BackingField).z;
										fVar72 = (pWStack_e8._DotPoint_k__BackingField).x;
										uVar81 = (pWStack_e8._DotPoint_k__BackingField).y;
										uVar83 = (pWStack_e8._DotPoint_k__BackingField).z;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar71 = fVar71 - fVar72;
										if (ABS(SQRT(((float)uVar77 - (float)uVar83) * ((float)uVar77 - (float)uVar83) + fVar71 * fVar71 + ((float)uVar76 - (float)uVar81) * ((float)uVar76 - (float)uVar81)) - (fVar90 + -0.1)) <= 0.01) goto code_r0x02a31ba4;
									}
									goto code_r0x02a31b94;
								}
							}
		code_r0x02a31ba4:
							bVar10 = Wardraft_Weapons_Attachments_GunLaser.get_BeamShown(pWStack_e8);
							if (bVar10) {
								pSVar36 = pWStack_c8._segs_5__35;
								pSStack_238 = 0x0;
								fStack_230 = 0.0;
								fStack_22c = 0.0;
								fStack_220 = 0.0;
								fStack_228 = 0.0;
								fStack_224 = 0.0;
								FUN_03cee504((pWStack_e8._BeamStart_k__BackingField).x, (pWStack_e8._BeamStart_k__BackingField).y, (pWStack_e8._BeamStart_k__BackingField).z, (pWStack_e8._DotPoint_k__BackingField).x, (pWStack_e8._DotPoint_k__BackingField).y, (pWStack_e8._DotPoint_k__BackingField).z,fVar90,&pSStack_238, Method_System_ValueTuple<Vector3,_Vector3,_float>__ctor__);
								pMVar34 = Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_float>>_Add__;
								fStack_b8 = fStack_230;
								auStack_c0 = SUB84(pSStack_238,0);
								fStack_bc = (float)((ulong)pSStack_238 >> 0x20);
								fStack_ac = fStack_224;
								fStack_a8 = fStack_220;
								fStack_b4 = fStack_22c;
								fStack_b0 = fStack_228;
								pSVar37 = pSVar36._items;
								pSVar36._version = pSVar36._version + 1;
								uVar41 = pSVar36._size;
								if (uVar41 < (uint)pSVar37.Length) {
									pSVar36._size = uVar41 + 1;
									*(ulong *)&pSVar37[(int)uVar41].Item2.z = CONCAT44(fStack_220,fStack_224);
									pSVar37[(int)uVar41].Item2.x = fStack_22c;
									pSVar37[(int)uVar41].Item2.y = fStack_228;
									*(ulong *)&pSVar37[(int)uVar41].Item1.z = CONCAT44(fStack_22c,fStack_230);
									*(System_Collections_Generic_List_T__o **)&pSVar37[(int)uVar41].Item1 = pSStack_238;
								}
								else {
									auStack_270 = (undefined1  [8])pSStack_238;
									fStack_268 = fStack_230;
									fStack_25c = fStack_224;
									fStack_258 = fStack_220;
									fStack_264 = fStack_22c;
									fStack_260 = fStack_228;
									FUN_035a1afc(pSVar36,auStack_270, *(undefined8 *)(*(long *)(*(long *)(pMVar34 + 0x20) + 0xc0) + 0x70));
								}
							}
							uVar41 = (uint)pSVar60.Length;
							uVar57 = (ulong)uVar41;
							uVar42 = uVar42 + 1;
						} while ((long)uVar42 < (long)(int)uVar41);
					}
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<GameObject>__ctor__);
					apSStack_d8[0] = __this_01;
					func_0x026009b8(apSStack_d8,__this_01);
					pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
					pWVar9 = pWStack_c8;
					if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_LaserClearanceSelfTest.<Test>g__Probe_19_2(pUVar21,&pWVar9.__8__1,&uStack_100);
					pWVar30 = pWStack_c8._mag_5__20;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pWVar30,null);
					if (bVar10) {
						pUVar21 = UnityEngine_Component.get_transform(pWStack_c8._mag_5__20);
						pUVar22 = UnityEngine_GameObject.get_transform(pWStack_c8._go_5__17);
						bVar10 = UnityEngine_Transform.IsChildOf(pUVar21,pUVar22);
						if (!bVar10) {
							pUVar21 = UnityEngine_Component.get_transform(pWStack_c8._mag_5__20);
							pWVar9 = pWStack_c8;
							if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_LaserClearanceSelfTest.<Test>g__Probe_19_2(pUVar21,&pWVar9.__8__1,&uStack_100);
						}
					}
					pUVar21 = UnityEngine_GameObject.get_transform(pUStack_e0);
					pUVar21 = UnityEngine_Transform.Find(pUVar21,"Body");
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar21,null);
					if (bVar10) {
						pUVar21 = UnityEngine_GameObject.get_transform(pUStack_e0);
						pUVar21 = UnityEngine_Transform.Find(pUVar21,"Body");
						pUVar50 =  UnityEngine_Component.GetComponent<object>(pUVar21,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
					}
					else {
						pUVar50 = 0x0;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
					if (bVar10) {
						pUVar61 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar61,"__lens");
						UnityEngine_GameObject.set_layer(pUVar61,(pWStack_c8.__8__1).probe);
						pUVar21 = UnityEngine_GameObject.get_transform(pUVar61);
						pUVar22 = UnityEngine_Component.get_transform(pUVar50);
						in_x3 = 0x0;
						UnityEngine_Transform.SetParent(pUVar21,pUVar22,false);
						__this_02 =  UnityEngine_GameObject.AddComponent<object>(pUVar61,  Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
						value = UnityEngine_MeshFilter.get_sharedMesh(pUVar50);
						UnityEngine_MeshCollider.set_sharedMesh(__this_02,value);
					}
					else {
						pUVar61 = 0x0;
					}
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.SyncTransforms();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar61,null);
					if (bVar10) {
						UVar92 = UnityEngine_Transform.get_position(pWStack_e8.emitter);
						uVar41 = (pWStack_c8.__8__1).probe;
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Physics.CheckSphere(UVar92,0.0003,1 << (ulong)(uVar41 & 0x1f),2);
						if (!bVar10) {
							pWStack_c8._lensBad_5__25 = pWStack_c8._lensBad_5__25 + 1;
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pUVar61,null);
					if (bVar10) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.DestroyImmediate(pUVar61);
					}
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.SyncTransforms();
					FUN_035a2890(auStack_270,pWStack_c8._segs_5__35, Method_System_Collections_Generic_List<ValueTuple<Vector3,_Vector3,_float>>_GetEnumerator__);
					uStack_178 = CONCAT44(fStack_264,fStack_268);
					fStack_170 = fStack_260;
					fStack_16c = fStack_25c;
					pSStack_180 = auStack_270;
					fStack_168 = fStack_258;
					fStack_164 = fStack_254;
					fStack_158 = (float)uStack_248;
					uStack_154 = (undefined4)((ulong)uStack_248 >> 0x20);
					fStack_160 = (float)uStack_250;
					fStack_15c = (float)((ulong)uStack_250 >> 0x20);
		code_r0x02a3209c:
					do {
						uVar42 = FUN_0444e8a8(&pSStack_180, Method_System_Collections_Generic_List_Enumerator<ValueTuple<Vector3,_Vector3,_float>>_MoveNext__);
						fVar85 = fStack_15c;
						fVar82 = fStack_160;
						fVar86 = fStack_164;
						fVar72 = fStack_168;
						fVar71 = fStack_16c;
						fVar90 = fStack_170;
						if ((uVar42 & 1) == 0) goto code_r0x02a324d4;
						fStack_18c = fStack_15c;
						afStack_188[0] = fStack_158;
						fStack_190 = fStack_160;
						fStack_198 = fStack_168;
						fStack_194 = fStack_164;
						fStack_1a0 = fStack_170;
						fStack_19c = fStack_16c;
						pWStack_c8._n_5__23 = pWStack_c8._n_5__23 + 1;
						pWStack_c8._total_5__8 = pWStack_c8._total_5__8 + 1;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar84 = fStack_198;
						fVar78 = fStack_19c;
						fVar88 = fStack_1a0;
						fVar86 = fVar86 - fVar90;
						fVar82 = fVar82 - fVar71;
						fVar85 = fVar85 - fVar72;
						fVar90 = SQRT(fVar86 * fVar86 + fVar82 * fVar82 + fVar85 * fVar85);
						if (0.0001 <= fVar90) {
							uVar41 = (pWStack_c8.__8__1).probe;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar86 = fVar86 / fVar90;
							fVar75 = (float)NEON_fminnm(fVar90,0x40400000);
							fVar82 = fVar82 / fVar90;
							fVar88 = fVar86 * 0.0012 + fVar88;
							fVar85 = fVar85 / fVar90;
							fVar78 = fVar82 * 0.0012 + fVar78;
							fVar84 = fVar85 * 0.0012 + fVar84;
							in_x3 = 0x0;
							origin.y = fVar78;
							origin.x = fVar88;
							origin.z = fVar84;
							direction.y = fVar82;
							direction.x = fVar86;
							direction.z = fVar85;
							bVar10 = UnityEngine_Physics.SphereCast(origin,0.0008,direction,&UStack_1d0,fVar75, 1 << (ulong)(uVar41 & 0x1f),2);
							fVar72 = fStack_198;
							fVar71 = fStack_19c;
							fVar90 = fStack_1a0;
							if (!bVar10) {
								uVar41 = (pWStack_c8.__8__1).probe;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								origin_00.x = fVar86 * fVar75 + fVar90;
								origin_00.y = fVar82 * fVar75 + fVar71;
								direction_00.x = -fVar86;
								direction_00.y = -fVar82;
								direction_00.z = -fVar85;
								origin_00.z = fVar85 * fVar75 + fVar72;
								in_x3 = 0x0;
								bVar10 = UnityEngine_Physics.SphereCast(origin_00,0.0008,direction_00,&UStack_1d0,fVar75 + -0.0012, 1 << (ulong)(uVar41 & 0x1f),2);
								if (!bVar10) {
									uVar41 = (pWStack_c8.__8__1).probe;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									position_01.y = fVar78;
									position_01.x = fVar88;
									position_01.z = fVar84;
									bVar10 = UnityEngine_Physics.CheckSphere(position_01,0.0008,1 << (ulong)(uVar41 & 0x1f),2);
									if (!bVar10) goto code_r0x02a3209c;
								}
							}
							pWStack_c8._hits_5__22 = pWStack_c8._hits_5__22 + 1;
							pWStack_c8._allHits_5__9 = pWStack_c8._allHits_5__9 + 1;
							if (pWStack_c8._firstFail_5__34 == null) {
								auVar95 = func_0x02600adc(string___TypeInfo,6);
								pMVar34 = auVar95._8_8_;
								pSVar45 = auVar95._0_8_;
								if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar34 = extraout_x1_05;
								}
								pSVar20 = Wardraft_Dev_LaserClearanceSelfTest.Text(WVar12,pMVar34);
								pSVar45[0] = pSVar20;
								func_0x026009b8();
								pSVar45[1] = " at ";
								func_0x026009b8();
								pWVar9 = pWStack_c8;
								pSVar20 = "sky";
								if (0.0 < afStack_188[0]) {
									pSVar20 = System_Single.ToString(afStack_188[0],afStack_188);
									pSVar20 = System_String.Concat(pSVar20," m");
								}
								pSVar45[2] = pSVar20;
								func_0x026009b8();
								pSVar45[3] = ": through '";
								func_0x026009b8();
								__this_03 = UnityEngine_RaycastHit.get_collider(&UStack_1d0);
								if (__this_03 == null) {
		code_r0x02a32470:
									pSVar20 = 0x0;
								}
								else {
									pUVar21 = UnityEngine_Component.get_transform(__this_03);
									pUVar21 = UnityEngine_Transform.get_parent(pUVar21);
									if (pUVar21 == null) goto code_r0x02a32470;
									pSVar20 = UnityEngine_Object.get_name(pUVar21);
								}
								pSVar45[4] = pSVar20;
								func_0x026009b8();
								pSVar45[5] = "'";
								func_0x026009b8();
								pSVar20 = System_String.Concat(pSVar45);
								ppSVar48 = &pWVar9._firstFail_5__34;
								*ppSVar48 = pSVar20;
								func_0x026009b8(ppSVar48);
							}
						}
					} while( true );
				}
				pSVar20 = pWStack_c8._spec_5__16.display;
				auStack_270._0_2_ = WVar12.code;
				pIVar25 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_270);
				in_x3 = 0x0;
				pSVar20 = System_String.Format("{0}: no laser model for {1}",pSVar20,pIVar25);
				Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,false,pSVar20,in_x3);
			}
			Wardraft_Dev_LaserClearanceSelfTest_<Test>d__19.<>m__Finally1(pWStack_c8,method_00);
			iVar1 = pWStack_c8._dotBad_5__10;
			iVar13 = pWStack_c8._dotErr_5__24;
			iVar63 = pWStack_c8._lensBad_5__25;
			(pWStack_c8.__7__wrap38)._list = 0x0;
			(pWStack_c8.__7__wrap38)._index = 0;
			(pWStack_c8.__7__wrap38)._version = 0;
			*(undefined8 *)&(pWStack_c8.__7__wrap38)._current = 0;
			pWStack_c8._dotBad_5__10 = iVar13 + iVar1;
			pSVar18 = func_0x02600adc(object___TypeInfo,4);
			pSVar20 = pWStack_c8._spec_5__16.display;
			if ((pSVar20 != null) && (lVar33 = func_0x02600b70(pSVar20,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[0] = pSVar20;
			func_0x026009b8(pSVar18.m_Items,pSVar20);
			auStack_270._0_4_ = pWStack_c8._combos_5__21._size - pWStack_c8._lensBad_5__25;
			pIVar25 = func_0x02600b74(int_TypeInfo,auStack_270);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[1] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 1,pIVar25);
			auStack_c0 = (undefined1  [4])pWStack_c8._combos_5__21._size;
			pIVar25 = func_0x02600b74(int_TypeInfo,auStack_c0);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[2] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 2,pIVar25);
			pSStack_238 =  CONCAT44(pSStack_238._4_4_,pWStack_c8._worstLens_5__29 * 1000.0);
			pIVar25 = func_0x02600b74(float_TypeInfo,&pSStack_238);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[3] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar25);
			pSVar20 = System_String.Format("{0,-10} A lens: the beam starts at the lens in {1}/{2} combos (worst {3:F3} mm), emitter on the lens face",pSVar18);
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,iVar63 == 0,pSVar20,in_x3);
			iVar13 = pWStack_c8._zeroBad_5__26;
			pSVar18 = func_0x02600adc(object___TypeInfo,5);
			pSVar20 = pWStack_c8._spec_5__16.display;
			if ((pSVar20 != null) && (lVar33 = func_0x02600b70(pSVar20,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[0] = pSVar20;
			func_0x026009b8(pSVar18.m_Items,pSVar20);
			fStack_274 = pWStack_c8._worstAngle_5__30;
			pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_274);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[1] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 1,pIVar25);
			uStack_278 = 0x41700000;
			pIVar25 = func_0x02600b74(float_TypeInfo,&uStack_278);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[2] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 2,pIVar25);
			fStack_27c = pWStack_c8._worstMiss_5__32 * 1000.0;
			pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_27c);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[3] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar25);
			fStack_280 = pWStack_c8._worstZero_5__31 * 100.0;
			pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_280);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[4] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar25);
			pSVar20 = System_String.Format("{0,-10} B zero: parallel to the bore within {1:F2} deg; at {2:F0} m the dot is {3:F2} mm from the bore line; at 5 / 30 m at most {4:F1} cm off it",pSVar18);
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,iVar13 == 0,pSVar20,in_x3);
			iVar13 = pWStack_c8._eyeBad_5__27;
			pSVar20 = pWStack_c8._spec_5__16.display;
			fStack_284 = pWStack_c8._worstEye_5__33 * 1000.0;
			pIVar25 = func_0x02600b74(float_TypeInfo,&fStack_284);
			pMVar34 = 0x0;
			pSVar20 = System_String.Format("{0,-10} C fixed: an eye at the sights moved the beam by at most {1:F3} mm",pSVar20,pIVar25);
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,iVar13 == 0,pSVar20,pMVar34);
			if (pWStack_c8._hits_5__22 == 0) {
				bVar10 = pWStack_c8._dotErr_5__24 == 0;
			}
			else {
				bVar10 = false;
			}
			pSVar18 = func_0x02600adc(object___TypeInfo,7);
			pSVar20 = pWStack_c8._spec_5__16.display;
			if ((pSVar20 != null) && (lVar33 = func_0x02600b70(pSVar20,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[0] = pSVar20;
			func_0x026009b8(pSVar18.m_Items,pSVar20);
			auStack_270._0_4_ = pWStack_c8._combos_5__21._size;
			pIVar25 = func_0x02600b74(int_TypeInfo,auStack_270);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[1] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 1,pIVar25);
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar60 = Wardraft_Dev_LaserClearanceSelfTest.Distances;
			auStack_c0 = SUB84(pSVar60.Length,0);
			pIVar25 = func_0x02600b74(int_TypeInfo,auStack_c0);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[2] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 2,pIVar25);
			pSStack_238 =  CONCAT44(pSStack_238._4_4_,pWStack_c8._n_5__23);
			pIVar25 = func_0x02600b74(int_TypeInfo,&pSStack_238);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[3] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar25);
			fStack_274 = (float)pWStack_c8._hits_5__22;
			pIVar25 = func_0x02600b74(int_TypeInfo,&fStack_274);
			if ((pIVar25 != null) && (lVar33 = func_0x02600b70(pIVar25,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[4] = pIVar25;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar25);
			pSVar27 = "{0,-10} D clearance: {1} combos x {2} aims = {3} beams, {4} through a model{5}; dot on the wall, never the gun: {6}";
			pSVar20 = "";
			if (pWStack_c8._firstFail_5__34 != null) {
				pMVar34 = 0x0;
				pSVar20 = System_String.Concat(" (first: ",pWStack_c8._firstFail_5__34,")");
			}
			if ((pSVar20 != null) && (lVar33 = func_0x02600b70(pSVar20,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[5] = pSVar20;
			func_0x026009b8(pSVar18.m_Items + 5,pSVar20);
			pSVar20 = "all";
			if (pWStack_c8._dotErr_5__24 != 0) {
				pSVar20 = System_Int32.ToString((int)&pWStack_c8._dotErr_5__24);
				pSVar20 = System_String.Concat(pSVar20," wrong");
			}
			if ((pSVar20 != null) && (lVar33 = func_0x02600b70(pSVar20,(((pSVar18.obj).klass)._1).element_class), lVar33 == 0))
			{
				uVar23 = func_0x02600cac();
				FUN_02600b5c(uVar23,0);
			}
			pSVar18[6] = pSVar20;
			func_0x026009b8(pSVar18.m_Items + 6,pSVar20);
			pSVar20 = System_String.Format(pSVar27,pSVar18);
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,bVar10,pSVar20,pMVar34);
			iVar13 = pWStack_c8._syncBad_5__28;
			pSVar20 = pWStack_c8._spec_5__16.display;
			auStack_270._0_4_ = pWStack_c8._combos_5__21._size - iVar13;
			pIVar25 = func_0x02600b74(int_TypeInfo,auStack_270);
			auStack_c0 = (undefined1  [4])pWStack_c8._combos_5__21._size;
			pIVar26 = func_0x02600b74(int_TypeInfo,auStack_c0);
			pSVar20 = System_String.Format("{0,-10} E sync: a network copy with the same code draws the same beam in {1}/{2} combos",pSVar20,pIVar25,pIVar26);
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,iVar13 == 0,pSVar20,pIVar26);
			pWVar29 = pWStack_c8._att_5__19;
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar29,(Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare).code);
			pUVar50 = pWStack_c8._go_5__17;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar50);
			UnityEngine_Object.Destroy(pWStack_c8._copy_5__37);
			bVar10 = UnityEngine_Object.op_Inequality(pWStack_c8._mag_5__20,null);
			if (bVar10) {
				pUVar50 =  UnityEngine_Component.get_gameObject(pWStack_c8._mag_5__20);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar50);
			}
			if ((Wardraft_Weapons_Attachments_GunLaser_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar39 = Wardraft_Weapons_Attachments_GunLaser_TypeInfo.static_fields;
			(pWVar39.TestLocalHeld).hasValue = false;
			(pWVar39.TestLocalHeld).value = false;
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 3;
			break;
		case 3:
			pWStack_c8._gp_5__15 = 0x0;
			pWStack_c8.__1__state = -1;
			func_0x026009b8(&pWStack_c8._gp_5__15,0);
			pWStack_c8._spec_5__16 = 0x0;
			func_0x026009b8(&pWStack_c8._spec_5__16,0);
			pWStack_c8._go_5__17 = 0x0;
			func_0x026009b8(&pWStack_c8._go_5__17,0);
			pWStack_c8._g_5__18 = 0x0;
			func_0x026009b8(&pWStack_c8._g_5__18,0);
			pWStack_c8._att_5__19 = 0x0;
			func_0x026009b8(&pWStack_c8._att_5__19,0);
			pWStack_c8._mag_5__20 = 0x0;
			func_0x026009b8(&pWStack_c8._mag_5__20,0);
			pWStack_c8._combos_5__21 = 0x0;
			func_0x026009b8(&pWStack_c8._combos_5__21,0);
			pWStack_c8._firstFail_5__34 = 0x0;
			func_0x026009b8(&pWStack_c8._firstFail_5__34,0);
			pWStack_c8._segs_5__35 = 0x0;
			func_0x026009b8(&pWStack_c8._segs_5__35,0);
			pWStack_c8._copy_5__37 = 0x0;
			func_0x026009b8(&pWStack_c8._copy_5__37,0);
			pWStack_c8._catt_5__38 = 0x0;
			func_0x026009b8(&pWStack_c8._catt_5__38,0);
			goto code_r0x02a34a1c;
		case 4:
			pWVar44 = pWStack_c8._hand_5__11;
			pWStack_c8.__1__state = -1;
			auStack_270 = (undefined1  [8])0x0;
			fStack_268 = 0.0;
			fStack_264 = 0.0;
			fStack_260 = 0.0;
			fStack_25c = 0.0;
			auStack_c0 = (undefined1  [4])0x3f800000;
			fStack_b4 = 0.0;
			fStack_b0 = 0.0;
			fStack_bc = 0.0;
			fStack_b8 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_270, auStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			UVar3.y = fStack_25c;
			UVar3.x = fStack_260;
			(pWVar44._Simulated_k__BackingField).value.stick = UVar3;
			(pWVar44._Simulated_k__BackingField).value.trigger = fStack_268;
			(pWVar44._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_264,0);
			(pWVar44._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_264 >> 8);
			*(short *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = (short)((uint)fStack_264 >> 0x10);
			(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_270[0];
			*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_270._1_3_;
			(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_270._4_4_;
			pWVar44 = pWStack_c8._hand_5__11;
			item =  UnityEngine_GameObject.GetComponent<object>(pWStack_c8._copy_5__37, Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
			Wardraft_Interaction_HandGrabber.ForceGrab(pWVar44,item);
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 5;
			break;
		case 5:
			pWStack_c8.__2__current = 0x0;
			pWStack_c8.__1__state = -1;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 6;
			break;
		case 6:
			pWStack_c8.__1__state = -1;
			pWVar49 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWStack_c8._copy_5__37,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunLaser>__);
			pWStack_c8._hl_5__40 = pWVar49;
			func_0x026009b8(&pWStack_c8._hl_5__40);
			pWVar49 = pWStack_c8._hl_5__40;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar49,null);
			pWVar9 = pWStack_c8;
			if (bVar10) {
				bVar10 = Wardraft_Weapons_Attachments_GunLaser.get_BeamShown(pWStack_c8._hl_5__40);
			}
			else {
				bVar10 = false;
			}
			pWVar9._onHeld_5__41 = bVar10;
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar17 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar17,null);
			uVar41 = (Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished;
			if (bVar10) {
				if (uVar41 == 0) {
					func_0x02600b6c();
				}
				pWVar17 = Wardraft_Combat_PlayerCombatState.get_LocalMain();
			}
			else {
				if (uVar41 == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar17 = Wardraft_Combat_PlayerCombatState. _LastLocal_k__BackingField;
			}
			pWVar49 = pWStack_c8._hl_5__40;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar49,null);
			if (bVar10) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pWVar17,null);
				if (!bVar10) goto code_r0x02a334d8;
				x = pWVar17.hitboxes;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar10) goto code_r0x02a334d8;
				Wardraft_Combat_PlayerHitboxes.Sync(pWVar17.hitboxes);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				pSVar18 = UnityEngine_Component.GetComponentsInChildren<object>(pWVar17.hitboxes,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
				uVar41 = (uint)pSVar18.Length;
				if ((int)uVar41 < 1) {
					pUVar50 = 0x0;
				}
				else {
					uVar62 = 0;
					pUVar61 = 0x0;
					do {
						__this_07 = pSVar18[(int)uVar62];
						pUVar50 =  UnityEngine_Component.GetComponent<object>(__this_07,  Method_UnityEngine_Component_GetComponent<Hitbox>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
						pUVar50 = pUVar61;
						if (bVar10) {
							pIVar25 = UnityEngine_Component.GetComponent<object>(__this_07,  Method_UnityEngine_Component_GetComponent<Hitbox>__);
							pUVar50 = __this_07;
							if (*(char *)&pIVar25[2].klass != '\x01') {
								pUVar50 = pUVar61;
							}
						}
						uVar41 = (uint)pSVar18.Length;
						uVar62 = uVar62 + 1;
						pUVar61 = pUVar50;
					} while ((int)uVar62 < (int)uVar41);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pUVar50,null);
				if (bVar10) {
					iVar13 = 0;
					iVar63 = 0;
					do {
						UnityEngine_Collider.get_bounds(auStack_270,pUVar50);
						fVar90 = fStack_268;
						uVar6 = auStack_270._0_4_;
						uVar8 = auStack_270._4_4_;
						UVar92 = UnityEngine_Random.get_insideUnitSphere();
						auVar2._4_8_ = 0;
						auVar2._0_4_ = (float)iVar63 * 18.0 * 0.017453292;
						UVar94 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
						UVar93 = UnityEngine_Quaternion.op_Multiply(UVar94,UnityEngine_Vector3.forwardVector);
						Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWStack_c8._hl_5__40);
						pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._copy_5__37);
						fVar71 = (float)uVar6 + UVar92.x * 0.04;
						fVar72 = (float)uVar8 + UVar92.y * 0.04;
						fVar90 = fVar90 + UVar92.z * 0.04;
						fVar88 = fVar71 + UVar93.x * 0.4;
						fVar85 = fVar72 + UVar93.y * 0.4;
						fVar82 = fVar90 + UVar93.z * 0.4;
						UVar92.x = fVar71 - fVar88;
						UVar92.y = fVar72 - fVar85;
						UVar92.z = fVar90 - fVar82;
						UVar94 = UnityEngine_Quaternion.FromToRotation(pWStack_c8._hl_5__40._BeamDir_k__BackingField,UVar92);
						fVar86 = UVar94.w;
						fVar72 = UVar94.z;
						fVar71 = UVar94.y;
						fVar90 = UVar94.x;
						pUVar22 = UnityEngine_GameObject.get_transform(pWStack_c8._copy_5__37);
						UVar94 = UnityEngine_Transform.get_rotation(pUVar22);
						fVar87 = UVar94.w;
						fVar75 = UVar94.z;
						fVar84 = UVar94.y;
						fVar78 = UVar94.x;
						UVar94.w = ((fVar86 * fVar87 - fVar90 * fVar78) - fVar71 * fVar84) - fVar72 * fVar75;
						UVar94.z = (fVar90 * fVar84 + fVar86 * fVar75 + fVar72 * fVar87) - fVar71 * fVar78;
						UVar94.y = (fVar72 * fVar78 + fVar86 * fVar84 + fVar71 * fVar87) - fVar90 * fVar75;
						UVar94.x = (fVar71 * fVar75 + fVar86 * fVar78 + fVar90 * fVar87) - fVar72 * fVar84;
						UnityEngine_Transform.set_rotation(pUVar21,UVar94);
						Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWStack_c8._hl_5__40);
						pUVar21 = UnityEngine_GameObject.get_transform(pWStack_c8._copy_5__37);
						UVar92 = UnityEngine_Transform.get_position(pUVar21);
						pWVar49 = pWStack_c8._hl_5__40;
						UVar93.x = UVar92.x + (fVar88 - (pWVar49._BeamStart_k__BackingField).x);
						UVar93.y = UVar92.y + (fVar85 - (pWVar49._BeamStart_k__BackingField).y);
						UVar93.z = UVar92.z + (fVar82 - (pWVar49._BeamStart_k__BackingField).z);
						UnityEngine_Transform.set_position(pUVar21,UVar93);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Physics.SyncTransforms();
						Wardraft_Weapons_Attachments_GunLaser.UpdateNow(pWStack_c8._hl_5__40);
						pUVar61 = pWStack_c8._hl_5__40._DotCollider_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Inequality(pUVar61,null);
						if (bVar11) {
							__this_04 =  pWStack_c8._hl_5__40._DotCollider_k__BackingField;
							pUVar61 =  UnityEngine_Component.GetComponentInParent<object>(__this_04,  Method_UnityEngine_Component_GetComponentInParent<PlayerCombatState>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Equality(pUVar61,pWVar17);
							iVar13 = iVar13 + (uint)bVar11;
						}
						iVar63 = iVar63 + 1;
					} while (iVar63 != 0x14);
					fVar90 = 2.8026e-44;
				}
				else {
					fVar90 = 0.0;
					iVar13 = 0;
				}
				auStack_270._0_4_ = iVar13;
				pIVar25 = func_0x02600b74(int_TypeInfo,auStack_270);
				auStack_c0 = (undefined1  [4])fVar90;
				pIVar26 = func_0x02600b74(int_TypeInfo,auStack_c0);
				pMVar34 = 0x0;
				pSVar20 = System_String.Format("F own body: the held laser aimed through the holder's own head from 0.4 m stopped on it {0}/{1} times",pIVar25,pIVar26);
				Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,bVar10 && iVar13 == 0,pSVar20,pMVar34);
			}
			else {
		code_r0x02a334d8:
				Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,false,"F own body: no local player hitboxes",in_x3);
			}
			pWVar44 = pWStack_c8._hand_5__11;
			auStack_270 = (undefined1  [8])0x0;
			fStack_268 = 0.0;
			fStack_264 = 0.0;
			fStack_260 = 0.0;
			fStack_25c = 0.0;
			auStack_c0 = (undefined1  [4])0x0;
			fStack_bc = 0.0;
			fStack_b8 = 0.0;
			fStack_b4 = 0.0;
			fStack_b0 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_270, auStack_c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			UVar4.y = fStack_25c;
			UVar4.x = fStack_260;
			(pWVar44._Simulated_k__BackingField).value.stick = UVar4;
			(pWVar44._Simulated_k__BackingField).value.trigger = fStack_268;
			(pWVar44._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_264,0);
			(pWVar44._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_264 >> 8);
			*(short *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = (short)((uint)fStack_264 >> 0x10);
			(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_270[0];
			*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_270._1_3_;
			(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_270._4_4_;
			Wardraft_Interaction_HandGrabber.DropHeld(pWStack_c8._hand_5__11);
			pWStack_c8.__2__current = 0x0;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 7;
			break;
		case 7:
			pWStack_c8.__2__current = 0x0;
			pWStack_c8.__1__state = -1;
			func_0x026009b8(&pWStack_c8.__2__current,0);
			iVar13 = 8;
			break;
		case 8:
			pWStack_c8.__1__state = -1;
			pWVar49 = pWStack_c8._hl_5__40;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar10 = UnityEngine_Object.op_Equality(pWVar49,null);
			if (bVar10) {
				bVar35 = 1;
			}
			else {
				bVar10 = Wardraft_Weapons_Attachments_GunLaser.get_BeamShown(pWStack_c8._hl_5__40);
				if (bVar10) {
					bVar35 = 0;
				}
				else {
					bVar10 = Wardraft_Weapons_Attachments_GunLaser.get_DotShown(pWStack_c8._hl_5__40);
					bVar35 = ~bVar10 & 1;
				}
			}
			bVar10 = pWStack_c8._onHeld_5__41;
			pSVar20 = "off";
			if (bVar10 != false) {
				pSVar20 = "ON";
			}
			pSVar27 = "STILL ON";
			if (bVar35 != 0) {
				pSVar27 = "off";
			}
			pSVar20 = System_String.Concat("E held rule: in the hand = beam ",pSVar20,"; let go = ",pSVar27);
			Wardraft_Dev_LaserClearanceSelfTest.Check(__this_06,(bVar35 & bVar10) != 0 && bVar10 != false,pSVar20,pSVar27);
			pWVar44 = pWStack_c8._hand_5__11;
			auStack_270 = (undefined1  [8])0x0;
			fStack_268 = 0.0;
			fStack_264 = 0.0;
			fStack_260 = 0.0;
			fStack_25c = 0.0;
			(pWVar44._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar44._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar44._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar44._Simulated_k__BackingField).value.primary = false;
			(pWVar44._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar44._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar44._Simulated_k__BackingField).value.grip = 0.0;
			pUVar50 = pWStack_c8._copy_5__37;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar50);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar12.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set("MartenC5Data",WVar12);
			pWStack_c8._copy_5__37 = 0x0;
			func_0x026009b8(&pWStack_c8._copy_5__37,0);
			pWStack_c8._hl_5__40 = 0x0;
			func_0x026009b8(&pWStack_c8._hl_5__40,0);
		code_r0x02a34c18:
			pWVar52 = pWStack_c8._driver_5__12;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar52,null);
			if (bVar10) {
				UnityEngine_Behaviour.set_enabled(pWStack_c8._driver_5__12,true);
			}
			piVar53 = &__this_06.fails;
			iVar13 = *piVar53;
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_LaserClearanceSelfTest._Failures_k__BackingField = iVar13;
			pSVar55 = __this_06.r;
			auStack_270._0_4_ = pWStack_c8._total_5__8;
			pIVar25 = func_0x02600b74(int_TypeInfo,auStack_270);
			auStack_c0 = (undefined1  [4])pWStack_c8._allHits_5__9;
			pIVar26 = func_0x02600b74(int_TypeInfo,auStack_c0);
			pSStack_238 =  CONCAT44(pSStack_238._4_4_,pWStack_c8._dotBad_5__10);
			arg2 = func_0x02600b74(int_TypeInfo,&pSStack_238);
			pSVar27 = System_String.Format("{0} beams, {1} through a model, {2} dot errors: ",pIVar25,pIVar26,arg2);
			pSVar20 = "ALL PASSED";
			if (*piVar53 != 0) {
				pSVar20 = System_Int32.ToString((int)piVar53);
				pSVar20 = System_String.Concat(pSVar20," FAILED");
			}
			pSVar20 = System_String.Concat(pSVar27,pSVar20);
			System_Text_StringBuilder.AppendLine(pSVar55,pSVar20);
			pSVar55 = __this_06.r;
			pSVar20 =  (*(pSVar55.klass.vtable)._3_ToString.methodPtr) (pSVar55,(pSVar55.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_LaserClearanceSelfTest._LastReport_k__BackingField = pSVar20;
			func_0x026009b8(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo.static_fields,pSVar20);
			System_IO_Directory.CreateDirectory("Logs");
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_IO_File.WriteAllText("Logs/laser_clearance.txt", Wardraft_Dev_LaserClearanceSelfTest. _LastReport_k__BackingField);
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar20 = Wardraft_Dev_LaserClearanceSelfTest. _LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar20);
			if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo);
			}
			bVar10 = false;
			Wardraft_Dev_LaserClearanceSelfTest._Running_k__BackingField = false;
			goto LAB_02a352bc;
		}
		code_r0x02a352b4:
		pWStack_c8.__1__state = iVar13;
		bVar10 = true;
		LAB_02a352bc:
		lVar33 = lStack_218;
		if (lStack_218 != 0) {
			func_0x02292590(appWStack_210);
			FUN_025c48c0(lVar33);
		}
		return bVar10;
		code_r0x02a324d4:
		FUN_0444e8a4(&pSStack_180, Method_System_Collections_Generic_List_Enumerator<ValueTuple<Vector3,_Vector3,_float>>_Dispose__);
		System_Collections_Generic_List<object>.GetEnumerator(auStack_270,apSStack_d8[0],  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
		SStack_1f0._version = (int)fStack_264;
		SStack_1f0._index = (int)fStack_268;
		SStack_1f0._current = CONCAT44(fStack_25c,fStack_260);
		SStack_1f0._list = auStack_270;
		while (bVar10 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_1f0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar25 = SStack_1f0._current, bVar10) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pIVar25);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_1f0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
		uVar41 = pWStack_c8._frameBudget_5__36 + 1;
		pWStack_c8._frameBudget_5__36 = uVar41;
		if ((uVar41 & 3) == 0) goto code_r0x02a33a68;
		goto code_r0x02a30b10;
		code_r0x02a33a68:
		pWStack_c8.__2__current = 0x0;
		func_0x026009b8(&pWStack_c8.__2__current,0);
		iVar13 = 2;
		goto code_r0x02a352b4;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LaserClearanceSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class LaserClearanceSelfTest : MonoBehaviour // TypeDefIndex: 1203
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
	private static readonly string[] Keys; // 0x10
	private static readonly float[] Distances; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LaserClearanceSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LaserClearanceSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LaserClearanceSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_LaserClearanceSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LaserClearanceSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LaserClearanceSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LaserClearanceSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LaserClearanceSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_LaserClearanceSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LaserClearanceSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_LaserClearanceSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_LaserClearanceSelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_LaserClearanceSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_LaserClearanceSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_LaserClearanceSelfTest.Test(this,method);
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

	private static GameObject SpawnPlain(GameObject prefab, Vector3 at, Quaternion rot)
	{
		uint uVar1;
		byte bVar2;
		bool bVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Object_o *pUVar4;
		System_Object_array *pSVar5;
		System_Type_o *pSVar6;
		long lVar7;
		System_String_o *__this_00;
		MethodInfo *extraout_x1;
		ulong uVar8;
		UnityEngine_Rigidbody_o *__this_01;
		uint uVar9;
		int iVar10;
		ulong uVar11;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		this =  UnityEngine_Object.Instantiate<object>(prefab,at,rot, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if (this != null) {
			pUVar4 =  UnityEngine_GameObject.GetComponent<object>(this, Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar3) {
				if (pUVar4 == null) goto LAB_02a2f3c8;
				UnityEngine_Behaviour.set_enabled(pUVar4,false);
			}
			iVar10 = 0;
			do {
				pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__);
				if (pSVar5 == null) goto LAB_02a2f3c8;
				if (0 < (int)pSVar5.Length) {
					uVar11 = 0;
					uVar8 = pSVar5.Length & 0xffffffff;
					do {
						if (uVar8 <= uVar11) goto LAB_02a2f3cc;
						pUVar4 = pSVar5[uVar11];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
						if (!bVar3) {
							if ((pUVar4 == null) || (pSVar6 = System_Object.GetType(pUVar4), pSVar6 == null)) goto LAB_02a2f3c8;
							lVar7 = (*(pSVar6.klass.vtable)._24_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._24_unknown.method);
							if (lVar7 != 0) {
								pSVar6 = System_Object.GetType(pUVar4);
								if (pSVar6 == null) goto LAB_02a2f3c8;
								__this_00 =  (*(pSVar6.klass.vtable)._24_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._24_unknown.method);
								if (__this_00 == null) goto LAB_02a2f3c8;
								bVar3 = System_String.StartsWith(__this_00,"Wardraft.Network");
								if (bVar3) {
									if (iVar10 == 0) {
										bVar2 = (Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).naturalAligment;
										if ((bVar2 <= (pUVar4.klass._2).naturalAligment) && ((pUVar4.klass._2).typeHierarchy[(ulong)bVar2 - 1] == Wardraft_Network_Items_NetworkedGrabbable_TypeInfo)) goto LAB_02a2f310;
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.DestroyImmediate(pUVar4);
								}
							}
						}
		LAB_02a2f310:
						uVar1 = (uint)pSVar5.Length;
						uVar8 = (ulong)uVar1;
						uVar11 = uVar11 + 1;
					} while ((long)uVar11 < (long)(int)uVar1);
				}
				iVar10 = iVar10 + 1;
			} while (iVar10 != 2);
			pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
			if (pSVar5 != null) {
				uVar1 = (uint)pSVar5.Length;
				if (0 < (int)uVar1) {
					uVar9 = 0;
					do {
						if (uVar1 <= uVar9) {
		LAB_02a2f3cc:
							ThrowIndexOutOfRangeException();
						}
						__this_01 = pSVar5[(int)uVar9];
						if (__this_01 == null) goto LAB_02a2f3c8;
						UnityEngine_Rigidbody.set_isKinematic(__this_01,true);
						UnityEngine_Rigidbody.set_useGravity(__this_01,false);
						uVar1 = (uint)pSVar5.Length;
						uVar9 = uVar9 + 1;
					} while ((int)uVar9 < (int)uVar1);
				}
				return this;
			}
		}
		LAB_02a2f3c8:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LaserClearanceSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LaserClearanceSelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static void ClosestApproach(Vector3 a, Vector3 u, Vector3 b, Vector3 v, out float t, out float gap)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		fVar1 = u.z;
		fVar3 = u.y;
		fVar2 = u.x;
		fVar4 = fVar1 * fVar1 + fVar2 * fVar2 + fVar3 * fVar3;
		fVar6 = fVar1 * v.z + fVar2 * v.x + fVar3 * v.y;
		fVar5 = v.z * v.z + v.x * v.x + v.y * v.y;
		fVar8 = a.x - b.x;
		fVar9 = a.y - b.y;
		fVar11 = fVar4 * fVar5;
		fVar7 = a.z - b.z;
		fVar10 = v.z * fVar7 + v.x * fVar8 + v.y * fVar9;
		if (1e-12 <= ABS(fVar11 - fVar6 * fVar6)) {
			fVar7 = fVar1 * fVar7 + fVar2 * fVar8 + fVar3 * fVar9;
			fVar11 = fVar11 - fVar6 * fVar6;
			fVar5 = (fVar6 * fVar10 - fVar5 * fVar7) / fVar11;
			*t = fVar5;
			fVar10 = (fVar4 * fVar10 - fVar6 * fVar7) / fVar11;
		}
		else {
			fVar10 = fVar10 / fVar5;
			fVar5 = 0.0;
			*t = 0.0;
		}
		fVar4 = (a.x + fVar2 * fVar5) - (b.x + v.x * fVar10);
		fVar3 = (a.y + fVar3 * fVar5) - (b.y + v.y * fVar10);
		fVar2 = (a.z + fVar1 * fVar5) - (b.z + v.z * fVar10);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		*gap = SQRT(fVar2 * fVar2 + fVar4 * fVar4 + fVar3 * fVar3);
		return;
	}

	private static string Text(Loadout l)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		byte bVar3;
		System_Collections_Generic_List_object__o *this;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar5;
		int iVar6;
		Wardraft_Weapons_Attachments_AttachmentId_c *pWStack_68;
		undefined8 uStack_60;
		byte bStack_58;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [4];

		aWStack_48[0].code = l.code;
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		iVar6 = 0;
		do {
			while( true ) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_48,(byte)iVar6);
				if ((bVar3 != 0) && (bVar3 != 6)) break;
				iVar6 = iVar6 + 1;
				if (iVar6 == 5) {
					if (this == null) {
		LAB_02a2f79c:
						ThrowNullReferenceException();
					}
					goto LAB_02a2f744;
				}
			}
			pWStack_68 = Wardraft_Weapons_Attachments_AttachmentId_TypeInfo;
			uStack_60 = 0xffffffffffffffff;
			bStack_58 = bVar3;
			pSVar4 = System_Enum.ToString(&pWStack_68);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (this == null) goto LAB_02a2f79c;
			pSVar5 = this._items;
			this._version = this._version + 1;
			if (pSVar5 == null) goto LAB_02a2f79c;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar5.Length) {
				this._size = uVar1 + 1;
				pSVar5[(int)uVar1] = pSVar4;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(this,pSVar4, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
			iVar6 = iVar6 + 1;
		} while (iVar6 != 5);
		LAB_02a2f744:
		pSVar4 = "laser only";
		if (this._size != 0) {
			pSVar4 = System_String.Join("+", this);
			pSVar4 = System_String.Concat("laser+",pSVar4);
		}
		return pSVar4;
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
		Wardraft_Dev_LaserClearanceSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_LaserClearanceSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_LaserClearanceSelfTest_TypeInfo.static_fields;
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
	internal static float <Test>g__GapAt|19_1(float z, ref LaserClearanceSelfTest.<>c__DisplayClass19_1 )
	{
		long lVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		lVar1 = *(long *)(param_2 + 6);
		if (lVar1 != 0) {
			fVar5 = *(float *)(lVar1 + 0x8c);
			fVar8 = *(float *)(lVar1 + 0x9c);
			fVar9 = *param_2 + param_2[3] * param_1;
			fVar10 = (float)*(undefined8 *)(param_2 + 1) + (float)*(undefined8 *)(param_2 + 4) * param_1;
			fVar11 = (float)((ulong)*(undefined8 *)(param_2 + 1) >> 0x20) + (float)((ulong)*(undefined8 *)(param_2 + 4) >> 0x20) * param_1;
			fVar6 = (float)*(undefined8 *)(lVar1 + 0x90);
			fVar7 = (float)((ulong)*(undefined8 *)(lVar1 + 0x90) >> 0x20);
			fVar3 = (float)*(undefined8 *)(lVar1 + 0xa0);
			fVar4 = (float)((ulong)*(undefined8 *)(lVar1 + 0xa0) >> 0x20);
			fVar2 = (fVar11 - fVar7) * fVar4 + (fVar9 - fVar5) * fVar8 + (fVar10 - fVar6) * fVar3;
			fVar9 = (fVar5 + fVar8 * fVar2) - fVar9;
			fVar10 = (fVar6 + fVar3 * fVar2) - fVar10;
			fVar11 = (fVar7 + fVar4 * fVar2) - fVar11;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return SQRT(fVar11 * fVar11 + fVar9 * fVar9 + fVar10 * fVar10);
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <Test>g__Probe|19_2(Transform root, ref LaserClearanceSelfTest.<>c__DisplayClass19_0 , ref LaserClearanceSelfTest.<>c__DisplayClass19_1 )
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		UnityEngine_Object_o *pUVar5;
		System_String_o *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_GameObject_o *this;
		UnityEngine_MeshCollider_o *__this_00;
		UnityEngine_Mesh_o *value;
		System_Collections_Generic_List_object__o *__this_01;
		System_Object_array *pSVar9;
		UnityEngine_Object_o *__this_02;
		uint uVar10;

		if ((param_1 != null) && (pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(param_1,false,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__), pSVar4 != null)) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar10 = 0;
				do {
					__this_02 = pSVar4[(int)uVar10];
					if (__this_02 == null) goto LAB_02a2ff18;
					pUVar5 =  UnityEngine_MeshFilter.get_sharedMesh(__this_02);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (!bVar3) {
						pSVar6 = UnityEngine_Object.get_name(__this_02);
						bVar3 = System_String.op_Equality(pSVar6,"Flash");
						if (!bVar3) {
							pSVar6 = UnityEngine_Object.get_name(__this_02);
							bVar3 = System_String.op_Equality(pSVar6,"Beam");
							if (!bVar3) {
								pSVar6 = UnityEngine_Object.get_name(__this_02);
								bVar3 = System_String.op_Equality(pSVar6,"Dot");
								if (!bVar3) {
									pUVar7 = UnityEngine_Component.get_transform(__this_02);
									if ((*(UnityEngine_GameObject_o **)(param_3 + 0x20) == null) || (pUVar8 = UnityEngine_GameObject.get_transform(*(UnityEngine_GameObject_o **)(param_3 + 0x20)), pUVar7 == null)) goto LAB_02a2ff18;
									bVar3 = UnityEngine_Transform.IsChildOf(pUVar7,pUVar8);
									if (!bVar3) {
										pUVar5 =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
										if (!bVar3) {
											if (pUVar5 == null) goto LAB_02a2ff18;
											bVar3 = UnityEngine_Renderer.get_enabled(pUVar5);
											if (bVar3) {
												this =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
												UnityEngine_GameObject.ctor(this,"__lprobe");
												if (this == null) goto LAB_02a2ff18;
												UnityEngine_GameObject.set_layer(this,*param_2);
												pUVar7 = UnityEngine_GameObject.get_transform(this);
												pUVar8 = UnityEngine_Component.get_transform(__this_02);
												if (pUVar7 == null) goto LAB_02a2ff18;
												UnityEngine_Transform.SetParent(pUVar7,pUVar8,false);
												__this_00 =  UnityEngine_GameObject.AddComponent<object>(this,

																										Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
												value = UnityEngine_MeshFilter.get_sharedMesh(__this_02);
												if (__this_00 == null) goto LAB_02a2ff18;
												UnityEngine_MeshCollider.set_sharedMesh(__this_00,value);
												pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
												__this_01 = *(System_Collections_Generic_List_object__o **)(param_3 + 0x28);
												if (__this_01 == null) goto LAB_02a2ff18;
												pSVar9 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pSVar9 == null) goto LAB_02a2ff18;
												uVar1 = __this_01._size;
												if (uVar1 < (uint)pSVar9.Length) {
													__this_01._size = uVar1 + 1;
													pSVar9[(int)uVar1] = this;
													func_0x026009b8(pSVar9.m_Items + (int)uVar1,this);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(__this_01,this, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
												}
											}
										}
									}
								}
							}
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar10 = uVar10 + 1;
				} while ((int)uVar10 < (int)uVar1);
			}
			return;
		}
		LAB_02a2ff18:
		ThrowNullReferenceException();
	}
}

