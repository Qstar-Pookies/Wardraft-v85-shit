// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class V65PlaneSelfTest.<Test>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1505
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V65PlaneSelfTest <>4__this; // 0x20
	private Player <loco>5__2; // 0x28
	private RampDressing <dressing>5__3; // 0x30
	private TabletUi <ui>5__4; // 0x38
	private JoinError <prevErr>5__5; // 0x40
	private float <tw>5__6; // 0x44
	private float <t0>5__7; // 0x48
	private AttachmentStation <st>5__8; // 0x50
	private StationIdleDisplay <d>5__9; // 0x58
	private Renderer <tr>5__10; // 0x60
	private Transform <tt>5__11; // 0x68
	private Quaternion <q0>5__12; // 0x70
	private int <swapAlphaDips>5__13; // 0x80
	private int <swapFrames>5__14; // 0x84
	private float <tOpen>5__15; // 0x88
	private float <gone>5__16; // 0x8C
	private float <prevA>5__17; // 0x90
	private bool <monotone>5__18; // 0x94
	private bool <stayedOpen>5__19; // 0x95
	private float <tw0>5__20; // 0x98
	private float <tClose>5__21; // 0x9C
	private float <back>5__22; // 0xA0
	private float <full>5__23; // 0xA4
	private float <firstBuild>5__24; // 0xA8
	private RampDoor <rd>5__25; // 0xB0
	private Vector3 <bodyBefore>5__26; // 0xB8
	private int <prevPoses>5__27; // 0xC4
	private WaitForEndOfFrame <eof>5__28; // 0xC8
	private HashSet<Collider> <set>5__29; // 0xD0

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
		float fVar3;
		float fVar4;
		float fVar5;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		uint uVar12;
		uint uVar13;
		System_Collections_Generic_HashSet_object__o *pSVar14;
		UnityEngine_GameObject_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_Collider_array *pUVar17;
		UnityEngine_Collider_o *pUVar18;
		UnityEngine_Object_o *pUVar19;
		Wardraft_CargoPlane_RampDressing_o *pWVar20;
		System_Collections_IEnumerator_o *pSVar21;
		Wardraft_CargoPlane_AttachmentStation_o *__this_00;
		UnityEngine_WaitForEndOfFrame_o *__this_01;
		Il2CppObject *pIVar22;
		VirtualInvokeData *pVVar23;
		undefined8 *puVar24;
		Wardraft_CargoPlane_TabletUi_o *pWVar25;
		Wardraft_Dev_V65PlaneSelfTest_c *pWVar26;
		System_Collections_Generic_List_Collider__o *__this_02;
		System_Collections_Generic_List_object__o *__this_03;
		System_Collections_Generic_List_Vector3__o *__this_04;
		System_Random_o *__this_05;
		System_String_o *pSVar27;
		System_Object_array *pSVar28;
		UnityEngine_Collider_array *pUVar29;
		Il2CppObject *pIVar30;
		Il2CppObject *pIVar31;
		System_String_o *pSVar32;
		System_Type_o *pSVar33;
		long *plVar34;
		long *plVar35;
		UnityEngine_Object_o *pUVar36;
		UnityEngine_Mesh_o *__this_06;
		UnityEngine_Collider_array *pUVar37;
		undefined8 uVar38;
		UnityEngine_Renderer_o *pUVar39;
		Il2CppObject *in_x3;
		MethodInfo *pMVar40;
		int iVar41;
		UnityEngine_Vector3_StaticFields *pUVar42;
		ulong uVar43;
		Wardraft_Dev_V65PlaneSelfTest_StaticFields *pWVar44;
		System_Collections_IEnumerator_c *pSVar45;
		Wardraft_CargoPlane_StationSequence_o *pWVar46;
		Wardraft_CargoPlane_StationZone_StaticFields *pWVar47;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar48;
		GorillaLocomotion_Player_o *pGVar49;
		Wardraft_CargoPlane_StationIdleDisplay_o *pWVar50;
		UnityEngine_Vector3_array *pUVar51;
		int *piVar52;
		ulong uVar53;
		System_Text_StringBuilder_o *pSVar54;
		byte bVar55;
		UnityEngine_Transform_o **ppUVar56;
		Wardraft_CargoPlane_RampDressing_o **ppWVar57;
		Wardraft_CargoPlane_TabletUi_o **ppWVar58;
		Wardraft_CargoPlane_AttachmentStation_o **ppWVar59;
		Wardraft_CargoPlane_StationIdleDisplay_o **ppWVar60;
		Wardraft_CargoPlane_RampDoor_o **ppWVar61;
		System_Collections_Generic_HashSet_Collider__o **ppSVar62;
		Wardraft_CargoPlane_RampDoor_o *pWVar63;
		long lVar64;
		Wardraft_Dev_V65PlaneSelfTest_o *pWVar65;
		GorillaLocomotion_Player_o **ppGVar66;
		UnityEngine_Renderer_o **ppUVar67;
		int iVar68;
		UnityEngine_Transform_o *pUVar69;
		System_Collections_Generic_HashSet_object__o *pSVar70;
		UnityEngine_Transform_array *pUVar71;
		UnityEngine_Transform_array *pUVar72;
		Il2CppType *pIVar73;
		Wardraft_Dev_V65PlaneSelfTest_o *pWVar74;
		float fVar75;
		float fVar76;
		double dVar77;
		double dVar78;
		double dVar79;
		float fVar80;
		float fVar81;
		undefined8 in_d1;
		undefined4 uVar82;
		undefined8 in_d2;
		undefined4 uVar83;
		undefined4 uVar84;
		float fVar85;
		float fVar86;
		float fVar87;
		float fVar88;
		float fVar89;
		float fVar90;
		float fVar91;
		float fVar92;
		float fVar93;
		float fVar94;
		float fVar95;
		UnityEngine_Vector3_o UVar96;
		UnityEngine_Vector3_o UVar97;
		UnityEngine_Vector3_o origin;
		UnityEngine_Quaternion_o UVar98;
		UnityEngine_Vector3_o direction;
		undefined1 auVar99 [16];
		int iStack_2c0;
		int iStack_2bc;
		float fStack_268;
		float fStack_24c;
		float fStack_248;
		float fStack_244;
		int iStack_220;
		undefined4 uStack_21c;
		undefined1 auStack_218 [8];
		undefined8 uStack_210;
		float fStack_208;
		float fStack_204;
		undefined8 uStack_200;
		float fStack_1f8;
		float afStack_1f4 [3];
		undefined4 uStack_1e8;
		void *pvStack_1e0;
		undefined8 uStack_1d8;
		void *pvStack_1d0;
		uint uStack_1c8;
		float fStack_1c4;
		float fStack_1c0;
		float fStack_1bc;
		int iStack_1b8;
		void *pvStack_1b0;
		undefined8 uStack_1a8;
		void *pvStack_1a0;
		uint uStack_198;
		float fStack_194;
		float fStack_190;
		float fStack_18c;
		int iStack_188;
		UnityEngine_RaycastHit_o UStack_180;
		undefined1 auStack_150 [16];
		float fStack_140;
		float fStack_13c;
		undefined8 uStack_138;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		UnityEngine_Quaternion_o UStack_110;
		UnityEngine_Vector3_o UStack_100;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		System_Collections_Generic_List_T__o *pSStack_d0;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		undefined8 uStack_b0;
		float fStack_a8;

		auVar99._8_8_ = method;
		auVar99._0_8_ = this;
		uVar83 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar82 = (undefined4)((ulong)in_d1 >> 0x20);
		fStack_a8 = 0.0;
		uStack_b0 = 0;
		fStack_c8 = 0.0;
		fStack_c4 = 0.0;
		pSStack_d0 = 0x0;
		fStack_c0 = 0.0;
		fStack_bc = 0.0;
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_110.z = 0.0;
		UStack_110.w = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		SStack_130._list = 0x0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._current = 0x0;
		auStack_150._8_4_ = 0;
		auStack_150._12_4_ = 0;
		auStack_150._0_8_ = 0x0;
		uStack_138 = 0;
		fStack_140 = 0.0;
		fStack_13c = 0.0;
		UStack_180.m_UV.y = 0.0;
		UStack_180.m_Collider = 0;
		UStack_180.m_UV.x = 0.0;
		UStack_180.m_Point.z = 0.0;
		UStack_180.m_Normal.x = 0.0;
		UStack_180.m_Point.x = 0.0;
		UStack_180.m_Point.y = 0.0;
		UStack_180.m_FaceID = 0;
		UStack_180.m_Distance = 0.0;
		UStack_180.m_Normal.y = 0.0;
		UStack_180.m_Normal.z = 0.0;
		fStack_18c = 0.0;
		iStack_188 = 0;
		fStack_190 = 0.0;
		uStack_1a8._0_4_ = 0.0;
		uStack_1a8._4_4_ = 0.0;
		pvStack_1b0 = (void *)0x0;
		uStack_198 = 0;
		fStack_194 = 0.0;
		pvStack_1a0 = (void *)0x0;
		fStack_1bc = 0.0;
		iStack_1b8 = 0;
		fStack_1c0 = 0.0;
		uStack_1d8._0_4_ = 0.0;
		uStack_1d8._4_4_ = 0.0;
		pvStack_1e0 = (void *)0x0;
		uStack_1c8 = 0;
		fStack_1c4 = 0.0;
		pvStack_1d0 = (void *)0x0;
		uStack_1e8 = 0;
		if (0x1c < (uint)this.__1__state) {
			return false;
		}
		pWVar74 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_V65PlaneSelfTest._Running_k__BackingField = true;
			if (pWVar74 != null) {
				pWVar74.fails = 0;
				pSVar54 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar54,"=== v65 plane revamp self-test ===\n");
				pWVar74.r = pSVar54;
				auVar99 = func_0x026009b8(&pWVar74.r,pSVar54);
				pSVar21 = Wardraft_Dev_V65PlaneSelfTest.WaitPlane(auVar99._0_8_,90.0,auVar99._8_8_);
				this.__2__current = pSVar21;
				func_0x026009b8(&this.__2__current,pSVar21);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			ppGVar66 = &this._loco_5__2;
			*ppGVar66 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar66);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar20 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<RampDressing>__);
			ppWVar57 = &this._dressing_5__3;
			*ppWVar57 = pWVar20;
			func_0x026009b8(ppWVar57,pWVar20);
			bVar6 = UnityEngine_Object.op_Equality(this._loco_5__2,null);
			if (!bVar6) {
				pWVar20 = *ppWVar57;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pWVar20,null);
				if (!bVar6) {
					pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
					if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar26 = func_0x02600b6c();
					}
					pWVar25 = Wardraft_Dev_V65PlaneSelfTest.Ui(pWVar26);
					if (pWVar25 != null) {
						pIVar31 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar31,1.0);
						this.__2__current = pIVar31;
						func_0x026009b8(&this.__2__current,pIVar31);
						iVar11 = 2;
						goto code_r0x02b5034c;
					}
				}
			}
			pGVar49 = *ppGVar66;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pGVar49,null);
			auStack_218[0] = bVar6;
			pIVar30 = func_0x02600b74(bool_TypeInfo,auStack_218);
			bVar6 = UnityEngine_Object.op_Inequality(*ppWVar57,null);
			afStack_1f4[0] = (float)CONCAT31(afStack_1f4[0]._1_3_,bVar6);
			pIVar22 = func_0x02600b74(bool_TypeInfo,afStack_1f4);
			pIVar31 = pIVar22;
			if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				pIVar31 = func_0x02600b6c(Wardraft_Dev_V65PlaneSelfTest_TypeInfo);
			}
			pWVar25 = Wardraft_Dev_V65PlaneSelfTest.Ui(pIVar31);
			fStack_1f8 = (float)CONCAT31(fStack_1f8._1_3_,pWVar25 != null);
			pIVar31 = func_0x02600b74(bool_TypeInfo,&fStack_1f8);
			pSVar32 = System_String.Format("plane not up (loco {0}, RampDressing {1}, tablet {2})",pIVar30,pIVar22,pIVar31);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,false,pSVar32,pIVar31);
			goto code_r0x02b4f3bc;
		case 2:
			this.__1__state = -1;
			pUVar19 =  UnityEngine_GameObject.Find("Ramp");
			pUVar36 =  UnityEngine_GameObject.Find("UpperDoor");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if (bVar6) {
				if ((pUVar19 == null) || (pUVar16 = UnityEngine_GameObject.get_transform(pUVar19), pUVar16 == null)) break;
				pUVar16 = UnityEngine_Transform.Find(pUVar16,"RevampRampDress");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar16,null);
			}
			else {
				bVar6 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar36,null);
			if (bVar7) {
				if ((pUVar36 == null) || (pUVar16 = UnityEngine_GameObject.get_transform(pUVar36), pUVar16 == null)) break;
				pUVar16 = UnityEngine_Transform.Find(pUVar16,"RevampDoorDress");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar16,null);
			}
			else {
				bVar7 = false;
			}
			pUVar19 =  UnityEngine_GameObject.Find("RevampStatic");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar19,null);
			pUVar19 =  UnityEngine_GameObject.Find("RevampSignGlass");
			bVar8 = UnityEngine_Object.op_Inequality(pUVar19,null);
			pUVar19 =  UnityEngine_GameObject.Find("RevampSign_SelectGameMode");
			bVar9 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if (bVar9) {
				pUVar19 =  UnityEngine_GameObject.Find("RevampSign_Bundles");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar19,null);
			}
			else {
				bVar9 = false;
			}
			pSVar28 = func_0x02600adc(object___TypeInfo,5);
			auStack_218[0] = bVar6;
			pIVar31 = func_0x02600b74(bool_TypeInfo,auStack_218);
			if (pSVar28 == null) break;
			pUVar29 = 0x0;
			if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) goto code_r0x02b50990;
			if ((int)pSVar28.Length == 0) goto code_r0x02b50950;
			pSVar28[0] = pIVar31;
			func_0x026009b8(pSVar28.m_Items,pIVar31);
			afStack_1f4[0] = (float)CONCAT31(afStack_1f4[0]._1_3_,bVar7);
			pIVar31 = func_0x02600b74(bool_TypeInfo,afStack_1f4);
			pUVar29 = 0x0;
			if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) goto code_r0x02b50990;
			if ((uint)pSVar28.Length < 2) goto code_r0x02b50950;
			pSVar28[1] = pIVar31;
			func_0x026009b8(pSVar28.m_Items + 1,pIVar31);
			fStack_1f8 = (float)CONCAT31(fStack_1f8._1_3_,bVar10);
			pIVar31 = func_0x02600b74(bool_TypeInfo,&fStack_1f8);
			pUVar29 = 0x0;
			if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) goto code_r0x02b50990;
			if ((uint)pSVar28.Length < 3) goto code_r0x02b50950;
			pSVar28[2] = pIVar31;
			func_0x026009b8(pSVar28.m_Items + 2,pIVar31);
			uStack_21c = CONCAT31(uStack_21c._1_3_,bVar8);
			pIVar31 = func_0x02600b74(bool_TypeInfo,&uStack_21c);
			pUVar29 = 0x0;
			if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) goto code_r0x02b50990;
			if ((uint)pSVar28.Length < 4) goto code_r0x02b50950;
			pSVar28[3] = pIVar31;
			func_0x026009b8(pSVar28.m_Items + 3,pIVar31);
			iStack_220 = CONCAT31(iStack_220._1_3_,bVar9);
			pIVar31 = func_0x02600b74(bool_TypeInfo,&iStack_220);
			pUVar29 = 0x0;
			if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) goto code_r0x02b50990;
			if ((uint)pSVar28.Length < 5) goto code_r0x02b50950;
			pSVar28[4] = pIVar31;
			func_0x026009b8(pSVar28.m_Items + 4,pIVar31);
			pSVar32 = System_String.Format("A revamp in the plane: ramp dress on Ramp {0}, door dress on UpperDoor {1}, static {2}, sign glass {3}, 2 signs {4}",pSVar28);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,(bool)(bVar7 & bVar6 & bVar10 & bVar8 & bVar9),pSVar32,in_x3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar19 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<TabletDevice>__);
			pUVar36 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<TabletDock>__);
			bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
			fVar75 = 9.0;
			if (bVar6) {
				if ((pUVar19 == null) || (pUVar16 = UnityEngine_Component.get_transform(pUVar19), pUVar16 == null)) break;
				UVar96 = UnityEngine_Transform.get_position(pUVar16);
				if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar44 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields;
				fVar86 = (pWVar44.StandTablet).x;
				fVar91 = (pWVar44.StandTablet).y;
				fVar75 = (pWVar44.StandTablet).z;
				fVar86 = UVar96.x - fVar86;
				fVar91 = UVar96.y - fVar91;
				fVar75 = UVar96.z - fVar75;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar75 = SQRT(fVar75 * fVar75 + fVar86 * fVar86 + fVar91 * fVar91);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar19,null);
			pSVar32 = "A the tablet is on the stand by the ramp ({0}, {1:F0} cm from the stand spot)";
			pSVar27 = "none";
			if (bVar7) {
				if ((pUVar19 == null) || (pUVar16 = UnityEngine_Component.get_transform(pUVar19), pUVar16 == null)) break;
				UVar96 = UnityEngine_Transform.get_position(pUVar16);
				fStack_a8 = UVar96.z;
				uStack_b0 = UVar96._0_8_;
				pSVar27 = func_0x029028d4(&uStack_b0,"F3",0,0);
			}
			auStack_218._0_4_ = fVar75 * 100.0;
			pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
			pMVar40 = 0x0;
			pSVar32 = System_String.Format(pSVar32,pSVar27,pIVar31);
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,fVar75 < 0.12 && bVar6,pSVar32,pMVar40);
			pUVar42 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar75 = (pUVar42.zeroVector).x;
			fVar91 = (pUVar42.zeroVector).y;
			fVar86 = (pUVar42.zeroVector).z;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar36,null);
			if (bVar6) {
				if ((pUVar36 != null) && (pUVar16 = UnityEngine_Component.get_transform(pUVar36), pUVar16 != null)) {
					pSVar21 = UnityEngine_Transform.GetEnumerator(pUVar16);
					fVar93 = 0.0;
					do {
						pSVar45 = pSVar21.klass;
						uVar1._0_1_ = (pSVar45._2).rank;
						uVar1._1_1_ = (pSVar45._2).minimumAlignment;
						uVar53 = (ulong)uVar1;
						if (uVar53 != 0) {
							piVar52 = &((pSVar45._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar52 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
									pVVar23 = pSVar45.vtable + *piVar52;
									goto code_r0x02b4da60;
								}
								uVar53 = uVar53 - 1;
								piVar52 = piVar52 + 4;
							} while (uVar53 != 0);
						}
						pVVar23 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b4da60:
						uVar53 = (*pVVar23.methodPtr)(pSVar21,pVVar23.method);
						if ((uVar53 & 1) == 0) {
							plVar34 = (long *)func_0x02600b70(pSVar21,System_IDisposable_TypeInfo);
							if (plVar34 == (long *)0x0) goto code_r0x02b503a0;
							lVar64 = *plVar34;
							uVar53 = (ulong)*(ushort *)(lVar64 + 0x12e);
							if (uVar53 == 0) goto code_r0x02b4db78;
							piVar52 = (int *)(*(long *)(lVar64 + 0xb0) + 8);
							goto code_r0x02b4db60;
						}
						pSVar45 = pSVar21.klass;
						uVar2._0_1_ = (pSVar45._2).rank;
						uVar2._1_1_ = (pSVar45._2).minimumAlignment;
						uVar53 = (ulong)uVar2;
						if (uVar53 != 0) {
							piVar52 = &((pSVar45._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar52 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
									pVVar23 = pSVar45.vtable + (*piVar52 + 1);
									goto code_r0x02b4dac0;
								}
								uVar53 = uVar53 - 1;
								piVar52 = piVar52 + 4;
							} while (uVar53 != 0);
						}
						pVVar23 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_IEnumerator_TypeInfo,1);
		code_r0x02b4dac0:
						pUVar16 = (*pVVar23.methodPtr)(pSVar21,pVVar23.method);
						bVar55 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if (((pUVar16.klass._2).naturalAligment < bVar55) || ((pUVar16.klass._2).typeHierarchy[(ulong)bVar55 - 1] != UnityEngine_Transform_TypeInfo)) {
							ThrowInvalidCastException();
						}
						UVar96 = UnityEngine_Transform.get_position(pUVar16);
						fVar75 = fVar75 + UVar96.x;
						fVar91 = fVar91 + UVar96.y;
						fVar86 = fVar86 + UVar96.z;
						fVar93 = (float)((int)fVar93 + 1);
					} while( true );
				}
				break;
			}
			fVar93 = 0.0;
			bVar6 = true;
			goto code_r0x02b503d8;
		case 3:
			this.__1__state = -1;
			if (this._ui_5__4 == null) break;
			iVar11 = this._ui_5__4._Current_k__BackingField;
			auStack_218._0_4_ = iVar11;
			pIVar31 = func_0x02600b74(Wardraft_CargoPlane_TabletUi_Tab_TypeInfo,auStack_218);
			pSVar32 = System_String.Format("B switched to SETTINGS ({0})",pIVar31);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,iVar11 == 4,pSVar32,in_x3);
			if (pWVar74.skipTrip == false) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneFlow.Travel(4);
				fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
				this._t0_5__7 = fVar75;
				goto code_r0x02b4c450;
			}
			goto code_r0x02b4dfd8;
		case 4:
			this.__1__state = -1;
		code_r0x02b4c450:
			fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
			if (60.0 <= fVar75 - this._t0_5__7) {
		code_r0x02b4d04c:
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = Wardraft_CargoPlane_Destinations.get_InPlane();
				bVar7 = Wardraft_CargoPlane_Destinations.get_InPlane();
				afStack_1f4[0] = (float)(CONCAT31(afStack_1f4[0]._1_3_,~bVar7) & 0xffffff01);
				pIVar31 = func_0x02600b74(bool_TypeInfo,afStack_1f4);
				iVar11 = Wardraft_CargoPlane_Destinations.get_Current();
				auStack_218._0_4_ = iVar11;
				pIVar30 =  func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,auStack_218);
				pMVar40 = 0x0;
				pSVar32 = System_String.Format("B trip to a match: arrived {0} ({1})",pIVar31,pIVar30);
				if (pWVar74 == null) break;
				Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,(bool)(~bVar6 & 1),pSVar32,pMVar40);
				pIVar31 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar31,2.0);
				this.__2__current = pIVar31;
				func_0x026009b8(&this.__2__current,pIVar31);
				iVar11 = 5;
			}
			else {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = Wardraft_CargoPlane_Destinations.get_InPlane();
				if (!bVar6) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
					if (!bVar6) {
						if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = Wardraft_Loading_LoadingScreen.get_Active();
						if (!bVar6) goto code_r0x02b4d04c;
					}
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 4;
			}
			goto code_r0x02b5034c;
		case 5:
			this.__1__state = -1;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneFlow.TravelBackToPlane();
			fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
			this._t0_5__7 = fVar75;
			pIVar31 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar31,0.5);
			this.__2__current = pIVar31;
			func_0x026009b8(&this.__2__current,pIVar31);
			iVar11 = 6;
			goto code_r0x02b5034c;
		case 6:
			this.__1__state = -1;
			if (pWVar74 != null) {
				pSVar21 = Wardraft_Dev_V65PlaneSelfTest.WaitPlane(auVar99._0_8_,60.0,auVar99._8_8_);
				this.__2__current = pSVar21;
				func_0x026009b8(&this.__2__current,pSVar21);
				iVar11 = 7;
				goto code_r0x02b5034c;
			}
			break;
		case 7:
			this.__1__state = -1;
			pIVar31 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar31,1.0);
			this.__2__current = pIVar31;
			func_0x026009b8(&this.__2__current,pIVar31);
			this.__1__state = 8;
			return true;
		case 8:
			this.__1__state = -1;
			pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
			if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar26 = func_0x02600b6c();
			}
			pWVar25 = Wardraft_Dev_V65PlaneSelfTest.Ui(pWVar26);
			ppWVar58 = &this._ui_5__4;
			*ppWVar58 = pWVar25;
			func_0x026009b8(ppWVar58,pWVar25);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = Wardraft_CargoPlane_Destinations.get_InPlane();
			pSVar32 = "B back in the plane after SETTINGS -> match -> back: the tablet is on ";
			pWVar25 = *ppWVar58;
			if (bVar6) {
				if (pWVar25 != null) {
					bVar6 = pWVar25._Current_k__BackingField == 1;
					goto code_r0x02b4d328;
				}
		code_r0x02b4df9c:
				bVar6 = false;
				pSVar27 = "none";
			}
			else {
				if (pWVar25 == null) goto code_r0x02b4df9c;
				bVar6 = false;
		code_r0x02b4d328:
				fStack_208 = (float)pWVar25._Current_k__BackingField;
				auStack_218 = (undefined1  [8])Wardraft_CargoPlane_TabletUi_Tab_TypeInfo;
				uStack_210._0_4_ = -NAN;
				uStack_210._4_4_ = -NAN;
				pSVar27 = System_Enum.ToString(auStack_218);
			}
			pMVar40 = 0x0;
			pSVar32 = System_String.Concat(pSVar32,pSVar27," (want Modes)");
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pMVar40);
		code_r0x02b4dfd8:
			pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
			if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar26 = func_0x02600b6c();
			}
			pWVar25 = Wardraft_Dev_V65PlaneSelfTest.Ui(pWVar26);
			this._ui_5__4 = pWVar25;
			func_0x026009b8();
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar48 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			this._prevErr_5__5 = pWVar48.LastJoinError;
			pWVar48.LastJoinError = 2;
			fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
			Wardraft_CargoPlane_Destinations.LastJoinErrorTime = fVar75;
			fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
			this._tw_5__6 = fVar75;
		code_r0x02b4e054:
			ppWVar58 = &this._ui_5__4;
			pWVar25 = *ppWVar58;
			if (pWVar25 == null) {
		code_r0x02b4e0f8:
				bVar6 = false;
				pSVar27 = "none";
				pSVar32 = "B a join failure still switches to JOIN CODE (";
			}
			else {
				if (pWVar25._Current_k__BackingField != 3) {
					fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
					pWVar25 = this._ui_5__4;
					if (fVar75 - this._tw_5__6 < 1.5) {
						if (pWVar25 == null) break;
						Wardraft_CargoPlane_TabletUi.Tick(pWVar25);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar11 = 9;
						goto code_r0x02b5034c;
					}
					if (pWVar25 == null) goto code_r0x02b4e0f8;
				}
				pSVar32 = "B a join failure still switches to JOIN CODE (";
				fStack_208 = (float)pWVar25._Current_k__BackingField;
				bVar6 = fStack_208 == 4.2039e-45;
				auStack_218 = (undefined1  [8])Wardraft_CargoPlane_TabletUi_Tab_TypeInfo;
				uStack_210._0_4_ = -NAN;
				uStack_210._4_4_ = -NAN;
				pSVar27 = System_Enum.ToString(auStack_218);
			}
			pMVar40 = 0x0;
			pSVar32 = System_String.Concat(pSVar32,pSVar27,")");
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pMVar40);
			iVar11 = this._prevErr_5__5;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.LastJoinError = iVar11;
			pWVar25 = *ppWVar58;
			if (pWVar25 != null) {
				if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V65PlaneSelfTest.SetTab(pWVar25,1,pSVar32);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar20 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<RampDressing>__);
			this._dressing_5__3 = pWVar20;
			func_0x026009b8();
			this._loco_5__2 = GorillaLocomotion_Player._instance;
			func_0x026009b8(&this._loco_5__2);
			this._ui_5__4 = 0x0;
			func_0x026009b8(ppWVar58,0);
			if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_AttachmentStation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar59 = &this._st_5__8;
			*ppWVar59 = Wardraft_CargoPlane_AttachmentStation. _Instance_k__BackingField;
			func_0x026009b8(ppWVar59);
			bVar6 = UnityEngine_Object.op_Inequality(*ppWVar59,null);
			pWVar50 = 0x0;
			if (bVar6) {
				if (*ppWVar59 == null) break;
				pWVar50 = (*ppWVar59)._IdleDisplay_k__BackingField;
			}
			ppWVar60 = &this._d_5__9;
			*ppWVar60 = pWVar50;
			func_0x026009b8(ppWVar60);
			pWVar50 = *ppWVar60;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar50,null);
			pUVar39 = 0x0;
			if (bVar6) {
				if (*ppWVar60 == null) break;
				pUVar39 = (*ppWVar60).textR;
			}
			ppUVar67 = &this._tr_5__10;
			*ppUVar67 = pUVar39;
			func_0x026009b8(ppUVar67);
			pWVar50 = this._d_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar50,null);
			if (!bVar6) {
				pUVar19 = *ppUVar67;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
				if (!bVar6) {
					fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
					uVar82 = 0;
					this._tw_5__6 = fVar75 + 6.0;
		code_r0x02b4f908:
					if (this._d_5__9 == null) break;
					if (this._d_5__9._Now_k__BackingField != 2) {
						fVar75 = UnityEngine_Time.get_realtimeSinceStartup();
						uVar82 = 0;
						if (fVar75 < this._tw_5__6) {
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar11 = 10;
							goto code_r0x02b5034c;
						}
					}
					if (this._tr_5__10 == null) break;
					pUVar16 = UnityEngine_Component.get_transform(this._tr_5__10);
					ppUVar56 = &this._tt_5__11;
					*ppUVar56 = pUVar16;
					func_0x026009b8(ppUVar56,pUVar16);
					if (*ppUVar56 == null) break;
					pUVar19 =  UnityEngine_Component.GetComponentInParent<object>(*ppUVar56,  Method_UnityEngine_Component_GetComponentInParent<NetworkObject>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
					if (bVar6) {
						if (*ppUVar56 == null) break;
						pUVar19 =  UnityEngine_Component.GetComponent<object>(*ppUVar56,  Method_UnityEngine_Component_GetComponent<Collider>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
					}
					else {
						bVar6 = false;
					}
					if (*ppUVar56 == null) break;
					pUVar16 = UnityEngine_Transform.get_parent(*ppUVar56);
					if (this._d_5__9 == null) break;
					pUVar69 = this._d_5__9.root;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Equality(pUVar16,pUVar69);
					if (bVar7) {
						if ((this._tr_5__10 == null) || (pUVar15 = UnityEngine_Component.get_gameObject(this._tr_5__10), pUVar15 == null)) break;
						iVar11 = UnityEngine_GameObject.get_layer(pUVar15);
						bVar7 = iVar11 == 0xb;
					}
					else {
						bVar7 = false;
					}
					if (*ppUVar56 == null) break;
					pUVar16 = UnityEngine_Transform.get_parent(*ppUVar56);
					if (this._d_5__9 == null) break;
					pUVar69 = this._d_5__9.root;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(pUVar16,pUVar69);
					auStack_218[0] = bVar10;
					pIVar31 = func_0x02600b74(bool_TypeInfo,auStack_218);
					if ((this._tr_5__10 == null) || (pUVar15 = UnityEngine_Component.get_gameObject(this._tr_5__10), pUVar15 == null)) break;
					iVar11 = UnityEngine_GameObject.get_layer(pUVar15);
					pSVar32 = UnityEngine_LayerMask.LayerToName(iVar11);
					afStack_1f4[0] = (float)CONCAT31(afStack_1f4[0]._1_3_,bVar6);
					pIVar30 = func_0x02600b74(bool_TypeInfo,afStack_1f4);
					pSVar32 = System_String.Format("C text = child of the display root {0}, layer {1} (FirstPersonOnly), local only (no network object / collider) {2}",pIVar31,pSVar32,pIVar30);
					if (pWVar74 == null) break;
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,(bool)(bVar7 & bVar6),pSVar32,pIVar30);
					if (this._tr_5__10 == null) break;
					bVar6 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
					if (bVar6) {
						if (this._d_5__9 == null) break;
						fVar75 = this._d_5__9._TextAlpha_k__BackingField;
						fVar91 = ABS(fVar75);
						uVar84 = 0;
						if (fVar91 <= 1.0) {
							fVar91 = 1.0;
						}
						fVar93 = UnityEngine_Mathf.Epsilon * 8.0;
						fVar86 = fVar91 * 1e-06;
						if (fVar91 * 1e-06 <= fVar93) {
							fVar86 = fVar93;
						}
						uVar82 = 0;
						uVar83 = 0;
						if (fVar86 <= ABS(1.0 - fVar75)) goto code_r0x02b4fbf0;
						if (this._d_5__9 == null) break;
						uVar82 = 0;
						bVar6 = 1.0 <= (this._d_5__9._TextLocal_k__BackingField).z;
					}
					else {
		code_r0x02b4fbf0:
						uVar84 = uVar83;
						bVar6 = false;
					}
					if (this._tr_5__10 == null) break;
					bVar7 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
					fStack_1f8 = (float)CONCAT31(fStack_1f8._1_3_,bVar7);
					pIVar31 = func_0x02600b74(bool_TypeInfo,&fStack_1f8);
					if (this._d_5__9 == null) break;
					auStack_218._0_4_ = this._d_5__9._TextAlpha_k__BackingField;
					pIVar30 = func_0x02600b74(float_TypeInfo,auStack_218);
					if (this._d_5__9 == null) break;
					afStack_1f4[0] = (this._d_5__9._TextLocal_k__BackingField).z;
					pIVar22 = func_0x02600b74(float_TypeInfo,afStack_1f4);
					pSVar32 = System_String.Format("C shown with the idle gun: drawn {0}, alpha {1:F2}, build-in {2:F2}",pIVar31,pIVar30,pIVar22);
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pIVar22);
					if (this._tr_5__10 == null) break;
					pUVar19 =  UnityEngine_Component.GetComponent<object>(this._tr_5__10,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
					if (bVar6) {
						if (pUVar19 == null) break;
						pUVar36 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar19);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar6 = UnityEngine_Object.op_Inequality(pUVar36,null);
						if (!bVar6) goto code_r0x02b4fd70;
						__this_06 = UnityEngine_MeshFilter.get_sharedMesh(pUVar19);
						if (__this_06 == null) break;
						UnityEngine_Mesh.get_bounds(auStack_218,__this_06);
						pSStack_d0 = auStack_218;
						fStack_c8 = (float)uStack_210;
						fStack_c4 = SUB84(uStack_210,4);
						fStack_c0 = fStack_208;
						fStack_bc = fStack_204;
						if (*ppUVar56 == null) break;
						uVar82 = 0;
						fVar75 = fStack_208 + fStack_208;
						fVar91 = fStack_c4 + fStack_c4;
						UVar96 = UnityEngine_Transform.get_lossyScale(*ppUVar56);
						fVar91 = fVar91 * UVar96.x;
						fVar75 = fVar75 * UVar96.y;
					}
					else {
		code_r0x02b4fd70:
						fVar91 = (UnityEngine_Vector3.zeroVector).x;
						fVar75 = (UnityEngine_Vector3.zeroVector).y;
					}
					bVar6 = false;
					if ((0.35 < fVar91) && (fVar91 < 0.7)) {
						if (*ppUVar56 == null) break;
						UVar96 = UnityEngine_Transform.get_position(*ppUVar56);
						if ((this._d_5__9 == null) || (pUVar16 = this._d_5__9.root, pUVar16 == null)) break;
						UVar97 = UnityEngine_Transform.get_position(pUVar16);
						uVar82 = 0;
						bVar6 = 0.25 < UVar96.y - UVar97.y;
					}
					auStack_218._0_4_ = fVar91;
					pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
					afStack_1f4[0] = fVar75;
					pIVar30 = func_0x02600b74(float_TypeInfo,afStack_1f4);
					if (*ppUVar56 == null) break;
					UVar96 = UnityEngine_Transform.get_position(*ppUVar56);
					if ((this._d_5__9 == null) || (pUVar16 = this._d_5__9.root, pUVar16 == null)) break;
					UVar97 = UnityEngine_Transform.get_position(pUVar16);
					fStack_1f8 = UVar96.y - UVar97.y;
					pIVar22 =  func_0x02600b74(fStack_1f8,CONCAT44(uVar82,UVar97.y),CONCAT44(uVar84,UVar97.z), float_TypeInfo,&fStack_1f8);
					pSVar32 = System_String.Format("C round-2 size / place: {0:F3} x {1:F3} m, {2:F2} m over the display",pIVar31,pIVar30,pIVar22);
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pIVar22);
					if (*ppUVar56 == null) break;
					UVar98 = UnityEngine_Transform.get_rotation(*ppUVar56);
					pWVar50 = this._d_5__9;
					(this._q0_5__12).x = UVar98.x;
					(this._q0_5__12).y = UVar98.y;
					(this._q0_5__12).z = UVar98.z;
					(this._q0_5__12).w = UVar98.w;
					this._t0_5__7 = 0.0;
					this._swapAlphaDips_5__13 = 0;
					this._swapFrames_5__14 = 0;
					if (pWVar50 == null) break;
					Wardraft_CargoPlane_StationIdleDisplay.TestSwapNow(pWVar50);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar11 = 0xb;
					goto code_r0x02b5034c;
				}
			}
			pWVar50 = *ppWVar60;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar50,null);
			auStack_218[0] = bVar6;
			pIVar31 = func_0x02600b74(bool_TypeInfo,auStack_218);
			bVar6 = UnityEngine_Object.op_Inequality(*ppUVar67,null);
			afStack_1f4[0] = (float)CONCAT31(afStack_1f4[0]._1_3_,bVar6);
			pIVar30 = func_0x02600b74(bool_TypeInfo,afStack_1f4);
			in_x3 = 0x0;
			pSVar32 = System_String.Format("C idle display {0}, text {1}",pIVar31,pIVar30);
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,false,pSVar32,in_x3);
		code_r0x02b4e3f4:
			this._st_5__8 = 0x0;
			func_0x026009b8(&this._st_5__8,0);
			this._d_5__9 = 0x0;
			func_0x026009b8(&this._d_5__9,0);
			this._tr_5__10 = 0x0;
			func_0x026009b8(&this._tr_5__10,0);
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar61 = &this._rd_5__25;
			*ppWVar61 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			func_0x026009b8(ppWVar61);
			pWVar63 = *ppWVar61;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar63,null);
			if (bVar6) {
				if (pWVar74 != null) {
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,false,"D no RampDoor",in_x3);
		code_r0x02b4e4d4:
					pGVar49 = this._loco_5__2;
					if (pGVar49 != null) {
						this._tw0_5__20 = pGVar49.minimumRaycastDistance;
						iVar11 = UnityEngine_LayerMask.get_value(&pGVar49.locomotionEnabledLayers);
						this._prevPoses_5__27 = iVar11;
						pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
						if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
							pWVar26 = func_0x02600b6c();
						}
						__this_02 = Wardraft_Dev_V65PlaneSelfTest.Added(pWVar26);
						pSVar14 =  func_0x02600c80(System_Collections_Generic_HashSet<Collider>_TypeInfo);
						System_Collections_Generic_HashSet<object>.ctor(pSVar14,__this_02,  Method_System_Collections_Generic_HashSet<Collider>__ctor__);
						ppSVar62 = &this._set_5__29;
						*ppSVar62 = pSVar14;
						func_0x026009b8(ppSVar62,pSVar14);
						if (__this_02 != null) {
							iVar11 = __this_02._size;
							auStack_218._0_4_ = iVar11;
							pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
							pSVar32 = System_String.Format("E {0} added colliders found (62 = 31 static + 12 ramp + 13 door + 6 arms)",pIVar31);
							Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,iVar11 == 0x3e,pSVar32,in_x3);
							__this_03 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
							System_Collections_Generic_List<object>.ctor(__this_03, Method_System_Collections_Generic_List<string>__ctor__);
							pSVar14 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(pSVar14, Method_System_Collections_Generic_HashSet<string>__ctor__);
							pSVar70 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(pSVar70, Method_System_Collections_Generic_HashSet<string>__ctor__);
							__this_04 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(__this_04, Method_System_Collections_Generic_List<Vector3>__ctor__);
							iVar11 = -1;
							do {
								fVar75 = (float)iVar11;
								iVar41 = -1;
								do {
									fVar91 = (float)iVar41;
									iVar68 = -1;
									do {
										if ((iVar41 != 0 || iVar11 != 0) || iVar68 != 0) {
											fVar86 = (float)iVar68;
											uStack_b0 = CONCAT44(fVar91,fVar75);
											fStack_a8 = fVar86;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar93 = SQRT(fVar75 * fVar75 + fVar91 * fVar91 + fVar86 * fVar86);
											if (fVar93 <= 1e-05) {
												pUVar42 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar76 = (pUVar42.zeroVector).x;
												fVar88 = (pUVar42.zeroVector).y;
												fVar86 = (pUVar42.zeroVector).z;
											}
											else {
												fVar76 = fVar75 / fVar93;
												fVar88 = fVar91 / fVar93;
												fVar86 = fVar86 / fVar93;
											}
											pMVar40 = Method_System_Collections_Generic_List<Vector3>_Add__;
											if (__this_04 == null) goto code_r0x02b4ca8c;
											pUVar51 = __this_04._items;
											__this_04._version = __this_04._version + 1;
											if (pUVar51 == null) goto code_r0x02b4ca8c;
											uVar12 = __this_04._size;
											if (uVar12 < (uint)pUVar51.Length) {
												__this_04._size = uVar12 + 1;
												pUVar51[(int)uVar12].x = fVar76;
												pUVar51[(int)uVar12].y = fVar88;
												pUVar51[(int)uVar12].z = fVar86;
											}
											else {
												UVar96.y = fVar88;
												UVar96.x = fVar76;
												UVar96.z = fVar86;
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_04,UVar96, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar40 + 0x20) + 0xc0) + 0x70));
											}
										}
										iVar68 = iVar68 + 1;
									} while (iVar68 != 2);
									iVar41 = iVar41 + 1;
								} while (iVar41 != 2);
								iVar11 = iVar11 + 1;
							} while (iVar11 != 2);
							__this_05 = func_0x02600c80(System_Random_TypeInfo);
							System_Random.ctor(__this_05,0x41);
							System_Collections_Generic_List<object>.GetEnumerator(auStack_218, __this_02,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
							iStack_2c0 = 0;
							SStack_130._current = CONCAT44(fStack_204,fStack_208);
							SStack_130._index = (int)(float)uStack_210;
							SStack_130._version = (int)uStack_210._4_4_;
							SStack_130._list = auStack_218;
							iStack_2bc = 0;
		code_r0x02b4e7f8:
							bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
							pIVar31 = SStack_130._current;
							if (bVar6) {
								iStack_2bc = iStack_2bc + 1;
								pSVar32 = UnityEngine_Object.get_name(SStack_130._current);
								pSVar27 = UnityEngine_Object.get_name(pIVar31);
								iVar11 = System_String.LastIndexOf(pSVar27,0x5f);
								in_x3 = 0x0;
								pSVar32 = System_String.Substring(pSVar32,2,iVar11 + -2);
								System_Collections_Generic_HashSet<object>.Add(pSVar70,pSVar32,  Method_System_Collections_Generic_HashSet<string>_Add__);
								UnityEngine_Collider.get_bounds(auStack_218,pIVar31);
								fVar93 = fStack_204;
								fVar86 = fStack_208;
								uVar83 = auStack_218._0_4_;
								uVar82 = auStack_218._4_4_;
								fVar75 = (float)uStack_210;
								fVar91 = uStack_210._4_4_;
								iVar11 = 0;
								fVar85 = (float)auStack_218._0_4_ - uStack_210._4_4_;
								fVar76 = (float)auStack_218._4_4_ - fStack_208;
								fVar80 = (float)uStack_210 - fStack_204;
								fVar88 = uStack_210._4_4_ + uStack_210._4_4_;
								fVar81 = fStack_208 + fStack_208;
								fVar95 = fStack_204 + fStack_204;
								bVar6 = false;
								while( true ) {
									iVar41 = 0xc3;
									if (iVar11 < 6) {
										iVar41 = 0;
									}
									if (iVar41 != 0) break;
									if (bVar6) goto code_r0x02b4ecd4;
									iVar41 = 0xbe;
									if (iVar11 != 0) {
										iVar41 = 0;
									}
									fStack_248 = (float)uVar82;
									fStack_244 = fVar75;
									fStack_24c = (float)uVar83;
									if (iVar41 != 0xbe) {
										if (iVar41 != 0) goto code_r0x02b4ed04;
										dVar77 = (double)(*(__this_05.klass.vtable)._8_NextDouble.methodPtr) (__this_05, (__this_05.klass.vtable)._8_NextDouble.method);
										dVar78 = (double)(*(__this_05.klass.vtable)._8_NextDouble.methodPtr) (__this_05, (__this_05.klass.vtable)._8_NextDouble.method);
										dVar79 = (double)(*(__this_05.klass.vtable)._8_NextDouble.methodPtr) (__this_05, (__this_05.klass.vtable)._8_NextDouble.method);
										fStack_24c = fVar85 + fVar88 * (float)dVar77;
										fStack_248 = fVar76 + fVar81 * (float)dVar78;
										fStack_244 = fVar80 + fVar95 * (float)dVar79;
									}
									System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_218,__this_04,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
									fStack_140 = fStack_208;
									fStack_13c = fStack_204;
									auStack_150._8_4_ = (float)uStack_210;
									auStack_150._12_4_ = uStack_210._4_4_;
									auStack_150._0_8_ = auStack_218;
									uStack_138 = uStack_200;
									do {
										while( true ) {
											bVar6 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext( auStack_150,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__);
											fVar4 = fStack_13c;
											fVar3 = fStack_140;
											if (!bVar6) {
												bVar6 = false;
												goto code_r0x02b4ebac;
											}
											fVar5 = (float)uStack_138;
											uStack_b0 = CONCAT44(fVar86,fVar91);
											fStack_a8 = fVar93;
											fVar87 = fVar86;
											fVar89 = fVar91;
											if (cRam0000000005e0912f == '\0') {
												func_0x02600a0c(&System_Math_TypeInfo);
												cRam0000000005e0912f = '\x01';
												fVar87 = uStack_b0._4_4_;
												fVar89 = (float)uStack_b0;
											}
											fVar90 = fStack_a8;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar94 = this._tw0_5__20;
											iVar41 = this._prevPoses_5__27;
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar87 = SQRT(fVar89 * fVar89 + fVar87 * fVar87 + fVar90 * fVar90) + 0.3;
											fVar89 = fStack_24c + fVar3 * fVar87;
											fVar90 = fStack_248 + fVar4 * fVar87;
											fVar92 = fStack_244 + fVar5 * fVar87;
											UVar97.y = fVar90;
											UVar97.x = fVar89;
											UVar97.z = fVar92;
											bVar6 = UnityEngine_Physics.CheckSphere(UVar97,fVar94,iVar41,1);
											iVar41 = 0xc0;
											if (!bVar6) {
												iVar41 = 0;
											}
											if (iVar41 == 0) break;
		code_r0x02b4eb48:
											if (iVar41 != 0xc0) goto code_r0x02b4ebb4;
										}
										fVar94 = this._tw0_5__20;
										iVar41 = this._prevPoses_5__27;
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										direction.x = -fVar3;
										direction.y = -fVar4;
										direction.z = -fVar5;
										in_x3 = 0x0;
										origin.y = fVar90;
										origin.x = fVar89;
										origin.z = fVar92;
										bVar6 = UnityEngine_Physics.SphereCast(origin,fVar94,direction,&UStack_180,fVar87,iVar41,1);
										iVar41 = 0;
										if (!bVar6) {
											iVar41 = 0xc0;
										}
										if (iVar41 != 0) goto code_r0x02b4eb48;
										pUVar19 =  UnityEngine_RaycastHit.get_collider(&UStack_180);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Object.op_Equality(pUVar19,pIVar31);
										iVar41 = 0;
										if (!bVar6) {
											iVar41 = 0xc0;
										}
									} while (iVar41 == 0xc0);
									if (iVar41 == 0) {
										bVar6 = true;
		code_r0x02b4ebac:
										iVar41 = 0xc2;
									}
									else {
		code_r0x02b4ebb4:
										bVar6 = false;
									}
									System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_150,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
									if ((iVar41 != 0xc2) && (iVar41 != 0)) goto code_r0x02b4ed04;
									iVar11 = iVar11 + 1;
								}
								if (iVar41 != 0xc3) goto code_r0x02b4ed04;
								iVar41 = 0;
								if (!bVar6) {
									iVar41 = 0xc4;
								}
								if (iVar41 == 0xc4) {
									pSVar32 = UnityEngine_Object.get_name(pIVar31);
									pMVar40 = Method_System_Collections_Generic_List<string>_Add__;
									pSVar28 = __this_03._items;
									__this_03._version = __this_03._version + 1;
									uVar12 = __this_03._size;
									if (uVar12 < (uint)pSVar28.Length) {
										__this_03._size = uVar12 + 1;
										pSVar28[(int)uVar12] = pSVar32;
										func_0x026009b8();
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(__this_03,pSVar32, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar40 + 0x20) + 0xc0) + 0x70));
									}
									goto code_r0x02b4e7f8;
								}
								if (iVar41 != 0) {
		code_r0x02b4ed04:
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
									if (iVar41 != 0) {
										return bVar6;
									}
									goto code_r0x02b4ed1c;
								}
		code_r0x02b4ecd4:
								iStack_2c0 = iStack_2c0 + 1;
								System_Collections_Generic_HashSet<object>.Add(pSVar14,pSVar32,  Method_System_Collections_Generic_HashSet<string>_Add__);
								goto code_r0x02b4e7f8;
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
		code_r0x02b4ed1c:
							if ((pSVar14 != null) && (pSVar70 != null)) {
								iVar11 = pSVar14._count;
								iVar41 = pSVar70._count;
								pSVar28 = func_0x02600adc(object___TypeInfo,4);
								auStack_218._0_4_ = this._tw0_5__20 * 1000.0;
								pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
								if (pSVar28 != null) {
									pUVar29 = 0x0;
									if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) {
		code_r0x02b50990:
										uVar38 = func_0x02600cac();
										FUN_02600b5c(uVar38,0);
									}
									if ((int)pSVar28.Length != 0) {
										pSVar28[0] = pIVar31;
										func_0x026009b8(pSVar28.m_Items,pIVar31);
										afStack_1f4[0] = (float)pSVar14._count;
										pIVar31 = func_0x02600b74(int_TypeInfo,afStack_1f4);
										pUVar29 = 0x0;
										if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) goto code_r0x02b50990;
										if (1 < (uint)pSVar28.Length) {
											pSVar28[1] = pIVar31;
											func_0x026009b8(pSVar28.m_Items + 1,pIVar31);
											fStack_1f8 = (float)pSVar70._count;
											pIVar31 = func_0x02600b74(int_TypeInfo,&fStack_1f8);
											pUVar29 = 0x0;
											if ((pIVar31 != null) && (pUVar29 =  func_0x02600b70(pIVar31,(((pSVar28.obj).klass)._1).element_class), pUVar29 == null)) goto code_r0x02b50990;
											if (2 < (uint)pSVar28.Length) {
												pSVar28[2] = pIVar31;
												func_0x026009b8(pSVar28.m_Items + 2,pIVar31);
												pSVar32 = System_String.Join(", ", pSVar70);
												pUVar29 = 0x0;
												if ((pSVar32 != null) && (pUVar29 =  func_0x02600b70(pSVar32,(((pSVar28.obj).klass)._1). element_class), pUVar29 == null)) goto code_r0x02b50990;
												if (3 < (uint)pSVar28.Length) {
													pSVar28[3] = pSVar32;
													func_0x026009b8(pSVar28.m_Items + 3,pSVar32);
													pSVar32 = System_String.Format("E a hand sphere ({0:F0} mm, locomotion layers) touches every added object ({1} of {2}: {3})",pSVar28);
													Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,iVar11 == iVar41,pSVar32,in_x3);
													uStack_21c = iStack_2c0;
													pIVar31 = func_0x02600b74(int_TypeInfo,&uStack_21c);
													iStack_220 = iStack_2bc;
													pIVar30 = func_0x02600b74(int_TypeInfo,&iStack_220);
													pSVar32 = System_String.Join(", ", __this_03);
													pSVar32 = System_String.Format("E per collider: {0} of {1} reached directly from open air; the rest sit behind / inside other parts or against the hull: {2}",pIVar31,pIVar30, pSVar32);
													Wardraft_Dev_V65PlaneSelfTest.Note(pWVar74,pSVar32,pIVar30);
													if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													this._rd_5__25 = Wardraft_CargoPlane_RampDoor. _Main_k__BackingField;
													func_0x026009b8();
													pSVar14 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
													System_Collections_Generic_HashSet<object>.ctor(pSVar14, Method_System_Collections_Generic_HashSet<string>__ctor__);
													iVar11 = 0;
													fVar75 = -1.0;
													do {
														fStack_268 = 0.35;
														fVar91 = fVar75 - fVar75;
														do {
															fVar93 = this._tw0_5__20;
															fVar86 = fStack_268 - fStack_268;
															uStack_b0 = CONCAT44(fVar86,fVar91);
															fStack_a8 = -12.9;
															if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															fVar76 = SQRT(fVar91 * fVar91 + fVar86 * fVar86 + 166.40999);
															if (fVar76 <= 1e-05) {
																pUVar42 = UnityEngine_Vector3_TypeInfo.static_fields;
																fStack_244 = (pUVar42.zeroVector).x;
																fVar88 = (pUVar42.zeroVector).y;
																fVar76 = (pUVar42.zeroVector).z;
															}
															else {
																fStack_244 = fVar91 / fVar76;
																fVar88 = fVar86 / fVar76;
																fVar76 = -12.9 / fVar76;
															}
															uStack_b0 = CONCAT44(fVar86,fVar91);
															fStack_a8 = -12.9;
															fVar95 = fVar91;
															if (cRam0000000005e0912f == '\0') {
																func_0x02600a0c(&System_Math_TypeInfo);
																cRam0000000005e0912f = '\x01';
																fVar86 = uStack_b0._4_4_;
																fVar95 = (float)uStack_b0;
															}
															fVar80 = fStack_a8;
															if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															iVar41 = this._prevPoses_5__27;
															if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pUVar17 =  FUN_054ab528(fVar75,fStack_268,0x41180000,fVar93,fStack_244, fVar88,fVar76, SQRT(fVar95 * fVar95 + fVar86 * fVar86 + fVar80 * fVar80),iVar41,1,0);
															if (pUVar17 == null) goto code_r0x02b4ca8c;
															if (0 < (int)(char *)pUVar17.Length) {
																uVar53 = 0;
																uVar43 = (ulong)pUVar17.Length & 0xffffffff;
																pIVar73 = (Il2CppType *)pUVar17.m_Items;
																pUVar29 = pUVar17;
																do {
																	if (uVar43 <= uVar53) goto code_r0x02b50950;
																	iStack_188 = *(int *)((long)(pIVar73 + 2) + 8);
																	uStack_1a8._0_4_ = (float)pIVar73.bits;
																	uStack_1a8._4_4_ = *(float *)&pIVar73.field_0xc;
																	pvStack_1b0 = pIVar73.data;
																	pvStack_1a0 = pIVar73[1].data;
																	fStack_190 = SUB84(pIVar73[2].data,0);
																	fStack_18c = (float)((ulong)pIVar73[2].data >> 0x20);
																	uStack_198 = (uint)*(undefined8 *)&pIVar73[1].bits;
																	fStack_194 = (float)((ulong)*(undefined8 *)&pIVar73[1].bits >> 0x20);
																	pSVar70 = *ppSVar62;
																	pUVar18 = UnityEngine_RaycastHit.get_collider(&pvStack_1b0);
																	if (pSVar70 == null) goto code_r0x02b4ca8c;
																	bVar7 = System_Collections_Generic_HashSet<object>.Contains(pSVar70,pUVar18, 

																										Method_System_Collections_Generic_HashSet<Collider>_Contains__);
																	bVar6 = false;
																	if (bVar7) {
																		pUVar19 =  UnityEngine_RaycastHit.get_collider(&pvStack_1b0);
																		if ((pUVar19 == null) || (pSVar32 = UnityEngine_Object.get_name(pUVar19), pSVar14 == null)) goto code_r0x02b4ca8c;
																		iVar11 = iVar11 + 1;
																		bVar6 = System_Collections_Generic_HashSet<object>.Add(pSVar14,pSVar32, 

																										Method_System_Collections_Generic_HashSet<string>_Add__);
																	}
																	pUVar29 = (ulong)bVar6;
																	uVar43 = (ulong)*(uint *)&pUVar17.Length;
																	uVar53 = uVar53 + 1;
																	pIVar73 = (Il2CppType *)((long)(pIVar73 + 2) + 0xc);
																} while ((long)uVar53 < (long)(int)*(uint *)&pUVar17.Length);
															}
															fStack_268 = fStack_268 + 0.32;
														} while (fStack_268 <= 1.96);
														fVar75 = fVar75 + 0.25;
													} while (fVar75 <= 1.001);
													auStack_218._0_4_ = iVar11;
													pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
													pSVar32 = System_String.Join(", ", pSVar14);
													pMVar40 = 0x0;
													pSVar32 = System_String.Format("E the cabin aisle (|x| <= 1 m, 0.35-1.95 m high, z 9.5 -> -3.4) (head height: the BUNDLES sign hangs from 2.06 m, a raised hand may touch it like any sign) touches no added collider ({0} hits {1})",pIVar31,pSVar32);
													Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,iVar11 == 0,pSVar32,pMVar40);
													pWVar63 = this._rd_5__25;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar6 = UnityEngine_Object.op_Inequality(pWVar63, 0x0);
													if (bVar6) {
														if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														Wardraft_CargoPlane_RampDoor.RequestSet(true);
														fVar75 = UnityEngine_Time.get_time();
														this.__2__current = 0x0;
														this._tClose_5__21 = fVar75;
														func_0x026009b8(&this.__2__current,0);
														iVar11 = 0x19;
		code_r0x02b4f390:
														this.__1__state = iVar11;
														return true;
													}
		code_r0x02b4f398:
													this._set_5__29 = 0x0;
													func_0x026009b8(&this._set_5__29,0);
													this._rd_5__25 = 0x0;
													func_0x026009b8(&this._rd_5__25,0);
													if (pWVar74 != null) {
		code_r0x02b4f3bc:
														pSVar54 = pWVar74.r;
														pSVar32 = "ALL PASSED";
														if (pWVar74.fails != 0) {
															auStack_218._0_4_ = pWVar74.fails;
															pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
															pSVar32 = System_String.Format("{0} FAILED",pIVar31);
														}
														if (pSVar54 != null) {
															System_Text_StringBuilder.AppendLine(pSVar54,pSVar32);
															pSVar54 = pWVar74.r;
															if (pSVar54 != null) {
																pSVar32 =  (*(pSVar54.klass.vtable)._3_ToString.methodPtr) (pSVar54,(pSVar54.klass.vtable)._3_ToString. method);
																if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c(Wardraft_Dev_V65PlaneSelfTest_TypeInfo);
																}
																if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																Wardraft_Dev_V65PlaneSelfTest. _LastReport_k__BackingField = pSVar32;
																func_0x026009b8(Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields, pSVar32);
																iVar11 = pWVar74.fails;
																if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
																Wardraft_Dev_V65PlaneSelfTest. _Failures_k__BackingField = iVar11;
																if ((pWVar26._2).cctor_finished == 0) {
																	func_0x02600b6c();
																	pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
																}
																pWVar26.static_fields._Running_k__BackingField = false;
																if ((pWVar26._2).cctor_finished == 0) {
																	func_0x02600b6c();
																	pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
																}
																pSVar32 = pWVar26.static_fields._LastReport_k__BackingField;
																if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																}
																UnityEngine_Debug.Log(pSVar32);
																if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																System_IO_File.WriteAllText("Logs/v65_plane_selftest.txt", Wardraft_Dev_V65PlaneSelfTest. _LastReport_k__BackingField);
																return false;
															}
														}
													}
													break;
												}
											}
										}
									}
		code_r0x02b50950:
									ThrowIndexOutOfRangeException(pUVar29);
								}
							}
						}
					}
				}
				break;
			}
			if (((this._loco_5__2 == null) || (this._dressing_5__3 == null)) || (pUVar17 = this._dressing_5__3.noBodyPush, pUVar17 == null)) break;
			if ((int)pUVar17.Length < 1) {
				iVar11 = 0;
				fVar75 = 0.0;
			}
			else {
				fVar75 = 0.0;
				iVar11 = 0;
				uVar53 = 0;
				uVar43 = pUVar17.Length & 0xffffffff;
				bVar6 = false;
				do {
					pUVar29 = (ulong)bVar6;
					if (uVar43 <= uVar53) goto code_r0x02b50950;
					pUVar19 = pUVar17[uVar53];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
					if (!bVar6) {
						if (this._dressing_5__3 == null) goto code_r0x02b4ca8c;
						fVar75 = (float)((int)fVar75 + 1);
						bVar6 = Wardraft_CargoPlane_RampDressing.IgnoresPlayer(this._dressing_5__3,pUVar19);
						iVar11 = iVar11 + (uint)bVar6;
					}
					uVar12 = (uint)pUVar17.Length;
					uVar43 = (ulong)uVar12;
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)uVar12);
			}
			auStack_218._0_4_ = iVar11;
			pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
			afStack_1f4[0] = fVar75;
			pIVar30 = func_0x02600b74(int_TypeInfo,afStack_1f4);
			pMVar40 = 0x0;
			pSVar32 = System_String.Format("D {0}/{1} moving dressing colliders never touch the player's head + body (31 expected)",pIVar31,pIVar30);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,fVar75 == 4.34403e-44 && iVar11 == 0x1f,pSVar32,pMVar40);
			if (this._loco_5__2 == null) break;
			uVar12 = UnityEngine_LayerMask.get_value(&this._loco_5__2.locomotionEnabledLayers);
			pUVar29 = (ulong)uVar12;
			if ((this._dressing_5__3 == null) || (pUVar17 = this._dressing_5__3.noBodyPush, pUVar17 == null)) break;
			if ((int)pUVar17.Length < 1) {
				fVar91 = 0.0;
			}
			else {
				fVar91 = 0.0;
				uVar53 = 0;
				uVar43 = pUVar17.Length & 0xffffffff;
				do {
					if (uVar43 <= uVar53) goto code_r0x02b50950;
					pUVar19 = pUVar17[uVar53];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
					pUVar29 = (ulong)bVar6;
					if (bVar6) {
						if ((pUVar19 == null) || (pUVar15 = UnityEngine_Component.get_gameObject(pUVar19), pUVar15 == null)) goto code_r0x02b4ca8c;
						uVar13 = UnityEngine_GameObject.get_layer(pUVar15);
						pUVar29 = (ulong)uVar13;
						fVar91 = (float)((int)fVar91 + (uVar12 >> (ulong)(uVar13 & 0x1f) & 1));
					}
					uVar13 = (uint)pUVar17.Length;
					uVar43 = (ulong)uVar13;
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)uVar13);
			}
			auStack_218._0_4_ = fVar91;
			pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
			afStack_1f4[0] = fVar75;
			pIVar30 = func_0x02600b74(int_TypeInfo,afStack_1f4);
			pMVar40 = 0x0;
			pSVar32 = System_String.Format("D {0}/{1} moving dressing colliders on the hands' layers (hands can touch them)",pIVar31,pIVar30);
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,fVar91 == fVar75,pSVar32,pMVar40);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar19 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<MovingSurface>__);
			pIVar73 = Wardraft_Player_MovingSurface_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Type_TypeInfo);
			}
			pSVar33 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar73);
			if (pSVar33 == null) break;
			plVar34 = (long *)(*(pSVar33.klass.vtable)._87_unknown.methodPtr) (pSVar33,"bodyCols",0x24, (pSVar33.klass.vtable)._87_unknown.method);
			pSVar33 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Player_MovingSurface_var);
			if (pSVar33 == null) break;
			plVar35 = (long *)(*(pSVar33.klass.vtable)._87_unknown.methodPtr) (pSVar33,"cols",0x24, (pSVar33.klass.vtable)._87_unknown.method);
			bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
			lVar64 = 0;
			if (bVar6) {
				if (plVar34 == (long *)0x0) {
					uVar38 = 0;
				}
				else {
					uVar38 = (**(code **)(*plVar34 + 0x2c8))(plVar34,pUVar19,*(undefined8 *)(*plVar34 + 0x2d0));
				}
				lVar64 = func_0x02600b70(uVar38,UnityEngine_Collider___TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
			pUVar29 = (ulong)bVar6;
			if (bVar6) {
				if (plVar35 == (long *)0x0) {
					uVar38 = 0;
				}
				else {
					uVar38 = (**(code **)(*plVar35 + 0x2c8))(plVar35,pUVar19,*(undefined8 *)(*plVar35 + 0x2d0));
				}
				pUVar29 =  func_0x02600b70(uVar38,UnityEngine_Collider___TypeInfo);
				pUVar17 = pUVar29;
				if (lVar64 == 0) {
					uVar12 = 0;
					if (pUVar29 != null) {
						bVar6 = true;
						goto code_r0x02b50048;
					}
					uVar83 = 0xffffffff;
					fVar75 = 0.0;
				}
				else {
		code_r0x02b4ff70:
					if ((int)*(ulong *)(lVar64 + 0x18) < 1) {
						uVar12 = 0;
					}
					else {
						uVar53 = 0;
						uVar12 = 0;
						uVar43 = *(ulong *)(lVar64 + 0x18) & 0xffffffff;
						do {
							if (uVar43 <= uVar53) goto code_r0x02b50950;
							pUVar19 = *(UnityEngine_Object_o **)(lVar64 + 0x20 + uVar53 * 8);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Inequality(pUVar19,null);
							bVar6 = false;
							if (bVar7) {
								if (pUVar19 == null) goto code_r0x02b4ca8c;
								pUVar19 =  UnityEngine_Component.GetComponent<object>(pUVar19,  Method_UnityEngine_Component_GetComponent<MovingSurfaceHandsOnly>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
								uVar12 = uVar12 + bVar6;
							}
							pUVar29 = (ulong)bVar6;
							uVar43 = (ulong)*(uint *)(lVar64 + 0x18);
							uVar53 = uVar53 + 1;
						} while ((long)uVar53 < (long)(int)*(uint *)(lVar64 + 0x18));
					}
					bVar6 = false;
					if (pUVar17 == null) {
						fVar75 = 0.0;
						uVar12 = 0;
					}
					else {
		code_r0x02b50048:
						uVar53 = (ulong)pUVar17.Length & 0xffffffff;
						if ((int)(char *)pUVar17.Length < 1) {
							fVar75 = 0.0;
						}
						else {
							uVar43 = 0;
							fVar75 = 0.0;
							do {
								if (uVar53 <= uVar43) goto code_r0x02b50950;
								pUVar19 = (&((Il2CppType *)pUVar17.m_Items).data)[uVar43];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar10 = UnityEngine_Object.op_Inequality(pUVar19,null);
								bVar7 = false;
								if (bVar10) {
									if (pUVar19 == null) goto code_r0x02b4ca8c;
									pUVar19 =  UnityEngine_Component.GetComponent<object>(pUVar19,  Method_UnityEngine_Component_GetComponent<MovingSurfaceHandsOnly>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar7 = UnityEngine_Object.op_Inequality(pUVar19,null);
									fVar75 = (float)((int)fVar75 + (uint)bVar7);
								}
								pUVar29 = (ulong)bVar7;
								uVar53 = (ulong)*(uint *)&pUVar17.Length;
								uVar43 = uVar43 + 1;
							} while ((long)uVar43 < (long)(int)*(uint *)&pUVar17.Length);
						}
						if (bVar6) goto code_r0x02b50114;
						iVar11 = *(int *)(lVar64 + 0x18);
						pWVar65 = 0x0;
						if (0 < iVar11) {
							pWVar65 = pWVar74;
						}
						bVar6 = uVar12 == 0;
						uVar12 = 0;
						if ((bVar6) && (0 < iVar11)) {
							pWVar74 = pWVar65;
							if (fVar75 == 1.68156e-44) {
								uVar12 = (uint)(iVar11 + 0xc == (int)uVar53);
							}
							else {
								uVar12 = 0;
							}
						}
					}
					uVar83 = *(undefined4 *)(lVar64 + 0x18);
				}
			}
			else {
				if (lVar64 != 0) {
					pUVar17 = 0x0;
					goto code_r0x02b4ff70;
				}
				fVar75 = 0.0;
		code_r0x02b50114:
				uVar12 = 0;
				uVar83 = 0xffffffff;
			}
			pSVar32 = "D ramp surface: {0} collider(s) carry the body (the ramp), {1} flush dressing colliders carry the hands only";
			auStack_218._0_4_ = uVar83;
			pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
			afStack_1f4[0] = fVar75;
			pIVar30 = func_0x02600b74(int_TypeInfo,afStack_1f4);
			pMVar40 = 0x0;
			pSVar32 = System_String.Format(pSVar32,pIVar31,pIVar30);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,SUB41(uVar12,0),pSVar32,pMVar40);
			if ((this._loco_5__2 == null) || (pUVar16 = UnityEngine_Component.get_transform(this._loco_5__2), pUVar16 == null)) break;
			UVar96 = UnityEngine_Transform.get_position(pUVar16);
			pWVar63 = this._rd_5__25;
			(this._bodyBefore_5__26).x = UVar96.x;
			(this._bodyBefore_5__26).y = UVar96.y;
			(this._bodyBefore_5__26).z = UVar96.z;
			if (pWVar63 == null) break;
			if (pWVar63.open != false) {
				if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_RampDoor.RequestSet(false);
				fVar75 = UnityEngine_Time.get_time();
				this._prevA_5__17 = fVar75;
		code_r0x02b502c4:
				pWVar63 = this._rd_5__25;
				if (pWVar63 == null) break;
				if (((pWVar63.open != false) || (bVar6 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar63), bVar6)) && (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._prevA_5__17 < 15.0)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar11 = 0x12;
					goto code_r0x02b5034c;
				}
			}
			pIVar31 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar31,0.3);
			this.__2__current = pIVar31;
			func_0x026009b8(&this.__2__current,pIVar31);
			iVar11 = 0x13;
		code_r0x02b5034c:
			this.__1__state = iVar11;
			return true;
		case 9:
			this.__1__state = -1;
			goto code_r0x02b4e054;
		case 10:
			this.__1__state = -1;
			goto code_r0x02b4f908;
		default:
			this.__1__state = -1;
			if (this._d_5__9 == null) break;
			bVar6 = Wardraft_CargoPlane_StationIdleDisplay.get_Crossfading(this._d_5__9);
			iVar11 = this._swapFrames_5__14;
			if (!bVar6) {
				if (iVar11 < 1) {
					bVar6 = false;
				}
				else {
					bVar6 = this._swapAlphaDips_5__13 == 0;
				}
				auStack_218._0_4_ = iVar11;
				pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
				afStack_1f4[0] = (float)this._swapAlphaDips_5__13;
				pIVar30 = func_0x02600b74(int_TypeInfo,afStack_1f4);
				pMVar40 = 0x0;
				pSVar32 = System_String.Format("C stays fully there while the gun swaps ({0} crossfade frames, {1} with the text dimmed / hidden)",pIVar31,pIVar30);
				if (pWVar74 != null) {
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pMVar40);
					fVar75 = this._t0_5__7;
					fStack_1f8 = fVar75;
					pIVar31 = func_0x02600b74(float_TypeInfo,&fStack_1f8);
					pSVar32 = System_String.Format("C never turns with the gun ({0:F2} deg)",pIVar31);
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,fVar75 < 0.5,pSVar32,pMVar40);
					uStack_21c = (uint)uStack_21c._2_2_ << 0x10;
					System_Nullable<bool>.ctor(&uStack_21c,true, Method_System_Nullable<bool>__ctor__);
					if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_StationZone.TestOn = uStack_21c._0_2_;
					pIVar31 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar31,0.3);
					this.__2__current = pIVar31;
					func_0x026009b8(&this.__2__current,pIVar31);
					iVar11 = 0xd;
					goto code_r0x02b5034c;
				}
				break;
			}
			this._swapFrames_5__14 = iVar11 + 1;
			if (this._tt_5__11 == null) break;
			fVar75 = this._t0_5__7;
			fVar86 = (this._q0_5__12).z;
			fVar91 = (this._q0_5__12).w;
			fVar76 = (this._q0_5__12).x;
			fVar93 = (this._q0_5__12).y;
			UVar98 = UnityEngine_Transform.get_rotation(this._tt_5__11);
			fVar91 = (float)NEON_fminnm(ABS(fVar91 * UVar98.w + fVar86 * UVar98.z + fVar76 * UVar98.x + fVar93 * UVar98.y), 0x3f800000);
			fVar86 = 0.0;
			if (fVar91 <= 0.999999) {
				fVar91 = (float)func_0x05699b20();
				fVar86 = (fVar91 + fVar91) * 57.29578;
			}
			if (fVar75 <= fVar86) {
				fVar75 = fVar86;
			}
			this._t0_5__7 = fVar75;
			if (this._tr_5__10 == null) break;
			bVar6 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
			if (bVar6) {
				if (this._d_5__9 == null) break;
				if (this._d_5__9._TextAlpha_k__BackingField < 0.999) goto code_r0x02b4bbe0;
			}
			else {
		code_r0x02b4bbe0:
				this._swapAlphaDips_5__13 = this._swapAlphaDips_5__13 + 1;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar11 = 0xc;
			goto code_r0x02b5034c;
		case 0xd:
			this.__1__state = -1;
			if (this._st_5__8 != null) {
				Wardraft_CargoPlane_AttachmentStation.TestOpen(this._st_5__8);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 0xe;
				goto code_r0x02b5034c;
			}
			break;
		case 0xe:
			__this_00 = this._st_5__8;
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00._Sequence_k__BackingField == null)) break;
			if (__this_00._Sequence_k__BackingField._Phase_k__BackingField == 0) {
				Wardraft_CargoPlane_AttachmentStation.TestDeployNow(__this_00);
			}
			fVar75 = UnityEngine_Time.get_time();
			this._tOpen_5__15 = fVar75;
			this._gone_5__16 = -1.0;
			if (this._d_5__9 == null) break;
			fVar75 = this._d_5__9._TextAlpha_k__BackingField;
			this._monotone_5__18 = true;
			this._stayedOpen_5__19 = true;
			this._prevA_5__17 = fVar75;
			goto code_r0x02b4cbac;
		case 0xf:
			this.__1__state = -1;
			if ((this._st_5__8 == null) || (pWVar46 = this._st_5__8._Sequence_k__BackingField, pWVar46 == null)) break;
			if (pWVar46._Phase_k__BackingField == 0) {
				this._stayedOpen_5__19 = false;
			}
			if (this._tr_5__10 == null) break;
			bVar6 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
			if (bVar6) {
				if (this._d_5__9 == null) break;
				if (this._prevA_5__17 + 0.001 < this._d_5__9._TextAlpha_k__BackingField) {
					this._monotone_5__18 = false;
				}
			}
			if (this._tr_5__10 == null) break;
			bVar6 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
			fVar75 = 0.0;
			if (bVar6) {
				if (this._d_5__9 == null) break;
				fVar75 = this._d_5__9._TextAlpha_k__BackingField;
			}
			this._prevA_5__17 = fVar75;
			if (this._gone_5__16 < 0.0) {
				if (this._tr_5__10 == null) break;
				bVar6 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
				if (!bVar6) {
					fVar75 = UnityEngine_Time.get_time();
					this._gone_5__16 = fVar75 - this._tOpen_5__15;
				}
			}
		code_r0x02b4cbac:
			fVar75 = UnityEngine_Time.get_time();
			if (fVar75 - this._tOpen_5__15 < 1.5) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 0xf;
				goto code_r0x02b5034c;
			}
			fVar75 = this._gone_5__16;
			bVar6 = this._monotone_5__18;
			auStack_218._0_4_ = fVar75;
			pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
			afStack_1f4[0] = 0.42;
			pIVar30 = func_0x02600b74(float_TypeInfo,afStack_1f4);
			fStack_1f8 = (float)CONCAT31(fStack_1f8._1_3_,this._monotone_5__18);
			pIVar22 = func_0x02600b74(bool_TypeInfo,&fStack_1f8);
			pSVar32 = System_String.Format("C station opens: the text fades out with the gun and is gone {0:F2} s later (retract {1} s), never brightens on the way {2}",pIVar31,pIVar30,pIVar22);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,(bool)((0.0 <= fVar75 && fVar75 <= 0.53999996) & bVar6),pSVar32, pIVar22);
			if (this._stayedOpen_5__19 == false) {
		code_r0x02b4ce08:
				bVar6 = false;
			}
			else {
				if (this._tr_5__10 == null) break;
				bVar6 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
				if (bVar6) goto code_r0x02b4ce08;
				if (this._d_5__9 == null) break;
				bVar6 = this._d_5__9._Now_k__BackingField == 0;
			}
			afStack_1f4[0] = (float)CONCAT31(afStack_1f4[0]._1_3_,this._stayedOpen_5__19);
			pIVar31 = func_0x02600b74(bool_TypeInfo,afStack_1f4);
			if (this._tr_5__10 == null) break;
			bVar7 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
			fStack_1f8 = (float)CONCAT31(fStack_1f8._1_3_,bVar7);
			pIVar30 = func_0x02600b74(bool_TypeInfo,&fStack_1f8);
			if (this._d_5__9 == null) break;
			auStack_218._0_4_ = this._d_5__9._Now_k__BackingField;
			pIVar22 =  func_0x02600b74(Wardraft_CargoPlane_StationIdleDisplay_State_TypeInfo,auStack_218);
			pSVar32 = System_String.Format("C hidden while the station is open (stayed open {0}, drawn {1}, display {2})",pIVar31,pIVar30,pIVar22);
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pIVar22);
			if (this._st_5__8 == null) break;
			Wardraft_CargoPlane_AttachmentStation.TestClose(this._st_5__8);
			fVar75 = UnityEngine_Time.get_time();
			this._tw0_5__20 = fVar75;
		code_r0x02b4dd90:
			if ((this._st_5__8 == null) || (pWVar46 = this._st_5__8._Sequence_k__BackingField, pWVar46 == null)) break;
			if ((pWVar46._Phase_k__BackingField != 0) && (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._tw0_5__20 < 5.0))
			{
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 0x10;
				goto code_r0x02b5034c;
			}
			fVar75 = UnityEngine_Time.get_time();
			this._tClose_5__21 = fVar75;
			uVar38 = NEON_fmov(0xbf800000,4);
			this._back_5__22 = (float)(int)uVar38;
			this._full_5__23 = (float)(int)((ulong)uVar38 >> 0x20);
			this._firstBuild_5__24 = -1.0;
		code_r0x02b4ddf8:
			fVar75 = UnityEngine_Time.get_time();
			if ((fVar75 - this._tClose_5__21 < 6.0) && (this._full_5__23 < 0.0)) {
				fVar75 = this._back_5__22;
				if (fVar75 < 0.0) {
					if (this._tr_5__10 == null) break;
					bVar6 = UnityEngine_Renderer.get_enabled(this._tr_5__10);
					if (bVar6) {
						fVar75 = UnityEngine_Time.get_time();
						fVar75 = fVar75 - this._tClose_5__21;
						this._back_5__22 = fVar75;
						if (this._d_5__9 == null) break;
						this._firstBuild_5__24 = (this._d_5__9._TextLocal_k__BackingField).z;
					}
					else {
						fVar75 = this._back_5__22;
					}
				}
				if (0.0 <= fVar75) {
					pWVar50 = this._d_5__9;
					if (pWVar50 == null) break;
					if ((pWVar50._Now_k__BackingField == 2) && (1.0 <= (pWVar50._TextLocal_k__BackingField).z)) {
						fVar75 = UnityEngine_Time.get_time();
						this._full_5__23 = fVar75 - this._tClose_5__21;
					}
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 0x11;
				goto code_r0x02b5034c;
			}
			fVar75 = this._back_5__22;
			if ((fVar75 < 0.0) || (1.0 <= fVar75)) {
				bVar6 = false;
			}
			else if (0.5 <= this._firstBuild_5__24) {
				bVar6 = false;
			}
			else if (this._full_5__23 <= fVar75) {
				bVar6 = false;
			}
			else {
				bVar6 = this._full_5__23 - fVar75 <= 1.05;
			}
			auStack_218._0_4_ = fVar75;
			pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
			afStack_1f4[0] = this._firstBuild_5__24;
			pIVar30 = func_0x02600b74(float_TypeInfo,afStack_1f4);
			fStack_1f8 = this._full_5__23;
			in_x3 = func_0x02600b74(float_TypeInfo,&fStack_1f8);
			pSVar32 = System_String.Format("C station closed: the text comes back with the gun ({0:F2} s after the station is idle, builds in from {1:F2} like the gun, fully there {2:F2} s)",pIVar31,pIVar30,in_x3);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,in_x3);
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar47 = Wardraft_CargoPlane_StationZone_TypeInfo.static_fields;
			(pWVar47.TestOn).hasValue = false;
			(pWVar47.TestOn).value = false;
			this._tt_5__11 = 0x0;
			func_0x026009b8(&this._tt_5__11,0);
			(this._q0_5__12).x = 0.0;
			(this._q0_5__12).y = 0.0;
			(this._q0_5__12).z = 0.0;
			(this._q0_5__12).w = 0.0;
			goto code_r0x02b4e3f4;
		case 0x10:
			this.__1__state = -1;
			goto code_r0x02b4dd90;
		case 0x11:
			this.__1__state = -1;
			goto code_r0x02b4ddf8;
		case 0x12:
			this.__1__state = -1;
			goto code_r0x02b502c4;
		case 0x13:
			this.__1__state = -1;
			if (this._dressing_5__3 == null) break;
			fVar75 = this._dressing_5__3._GlowNow_k__BackingField;
			auStack_218._0_4_ = fVar75;
			pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
			pSVar32 = System_String.Format("D shut: the seam glow is on ({0:F2})",pIVar31);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,0.99 < fVar75,pSVar32,in_x3);
			pWVar20 = this._dressing_5__3;
			if (pWVar20 == null) break;
			this._swapAlphaDips_5__13 = 0;
			this._swapFrames_5__14 = 0;
			this._prevPoses_5__27 = pWVar20._Poses_k__BackingField;
			ppUVar56 = &this._tt_5__11;
			*ppUVar56 = pWVar20.ramp;
			func_0x026009b8(ppUVar56);
			if (*ppUVar56 == null) break;
			UVar98 = UnityEngine_Transform.get_rotation(*ppUVar56);
			(this._q0_5__12).x = UVar98.x;
			(this._q0_5__12).y = UVar98.y;
			(this._q0_5__12).z = UVar98.z;
			(this._q0_5__12).w = UVar98.w;
			__this_01 =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo);
			UnityEngine_WaitForEndOfFrame.ctor(__this_01);
			this._eof_5__28 = __this_01;
			func_0x026009b8(&this._eof_5__28,__this_01);
			this._firstBuild_5__24 = 9.0;
			this._back_5__22 = -1.0;
			this._full_5__23 = 0.0;
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_RampDoor.RequestSet(true);
			fVar75 = UnityEngine_Time.get_time();
			this.__2__current = 0x0;
			this._tClose_5__21 = fVar75;
			func_0x026009b8(&this.__2__current,0);
			iVar11 = 0x14;
			goto code_r0x02b4f390;
		case 0x14:
			this.__1__state = -1;
		code_r0x02b4ce60:
			if (this._rd_5__25 != null) {
				bVar6 = Wardraft_CargoPlane_RampDoor.get_Moving(this._rd_5__25);
				if (((bVar6) || (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._tClose_5__21 < 0.3)) && (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._tClose_5__21 < 20.0)) {
					this.__2__current = this._eof_5__28;
					func_0x026009b8(&this.__2__current);
					iVar11 = 0x15;
					goto code_r0x02b5034c;
				}
				iVar11 = this._swapAlphaDips_5__13;
				iVar41 = this._swapFrames_5__14;
				auStack_218._0_4_ = iVar11;
				pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
				afStack_1f4[0] = (float)this._swapFrames_5__14;
				pIVar30 = func_0x02600b74(int_TypeInfo,afStack_1f4);
				pMVar40 = 0x0;
				pSVar32 = System_String.Format("D opening: the arms re-posed on {0} of the {1} frames the ramp moved",pIVar31,pIVar30);
				if (pWVar74 != null) {
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,0x14 < iVar41 && iVar11 == iVar41,pSVar32,pMVar40);
					if (0.01 <= this._firstBuild_5__24) {
						bVar6 = this._full_5__23 < 0.002;
					}
					else {
						bVar6 = false;
					}
					auStack_218._0_4_ = this._firstBuild_5__24 * 100.0;
					pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
					afStack_1f4[0] = this._full_5__23 * 1000.0;
					pIVar30 = func_0x02600b74(float_TypeInfo,afStack_1f4);
					pMVar40 = 0x0;
					pSVar32 = System_String.Format("D the rod always stays inside the body (min overlap {0:F1} cm), pieces on their pins ({1:F2} mm)",pIVar31,pIVar30);
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pMVar40);
					fVar75 = this._back_5__22;
					bVar6 = false;
					if ((0.0 <= fVar75) && (fVar75 < 0.01)) {
						if (this._dressing_5__3 == null) break;
						bVar6 = this._dressing_5__3._GlowNow_k__BackingField < 0.01;
					}
					auStack_218._0_4_ = fVar75;
					pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
					if (this._dressing_5__3 != null) {
						afStack_1f4[0] = this._dressing_5__3._GlowNow_k__BackingField;
						pIVar30 = func_0x02600b74(float_TypeInfo,afStack_1f4);
						pMVar40 = 0x0;
						pSVar32 = System_String.Format("D the seam glow is gone by 20 % open ({0:F2}) and stays off open ({1:F2})",pIVar31,pIVar30);
						Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar6,pSVar32,pMVar40);
						if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_RampDoor.RequestSet(false);
						fVar75 = UnityEngine_Time.get_time();
						this.__2__current = 0x0;
						this._tw0_5__20 = fVar75;
						func_0x026009b8(&this.__2__current,0);
						iVar11 = 0x16;
						goto code_r0x02b5034c;
					}
				}
			}
			break;
		case 0x15:
			this.__1__state = -1;
			if (this._tt_5__11 != null) {
				UVar98 = UnityEngine_Transform.get_rotation(this._tt_5__11);
				bVar6 = Wardraft_CargoPlane_RampDressing.Exact(UVar98,this._q0_5__12);
				if (!bVar6) {
					this._swapFrames_5__14 = this._swapFrames_5__14 + 1;
					if (this._dressing_5__3 == null) break;
					if (this._prevPoses_5__27 < this._dressing_5__3._Poses_k__BackingField) {
						this._swapAlphaDips_5__13 = this._swapAlphaDips_5__13 + 1;
					}
				}
				if (this._tt_5__11 != null) {
					UVar98 = UnityEngine_Transform.get_rotation(this._tt_5__11);
					pWVar20 = this._dressing_5__3;
					(this._q0_5__12).x = UVar98.x;
					(this._q0_5__12).y = UVar98.y;
					(this._q0_5__12).z = UVar98.z;
					(this._q0_5__12).w = UVar98.w;
					if (pWVar20 != null) {
						this._prevPoses_5__27 = pWVar20._Poses_k__BackingField;
						uVar53 = 0;
						do {
							Wardraft_CargoPlane_RampDressing.PieceFrames(pWVar20,(int)uVar53,&UStack_e0,&UStack_f0,&UStack_100,&UStack_110);
							fVar88 = UStack_e0.z;
							fVar76 = UStack_e0.y;
							fVar93 = UStack_e0.x;
							fVar86 = UStack_100.z;
							fVar91 = UStack_100.y;
							fVar75 = UStack_100.x;
							pUVar29 = System_Math_TypeInfo;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								pUVar29 = func_0x02600b6c();
							}
							pWVar20 = this._dressing_5__3;
							fVar91 = 2.87 - SQRT((fVar88 - fVar86) * (fVar88 - fVar86) + (fVar93 - fVar75) * (fVar93 - fVar75) + (fVar76 - fVar91) * (fVar76 - fVar91));
							fVar75 = this._firstBuild_5__24;
							if (fVar91 <= this._firstBuild_5__24) {
								fVar75 = fVar91;
							}
							this._firstBuild_5__24 = fVar75;
							if ((pWVar20 == null) || (pUVar72 = pWVar20.bodyHolders, pUVar72 == null)) break;
							if ((uint)pUVar72.Length <= uVar53) goto code_r0x02b50950;
							pUVar71 = pWVar20.rodHolders;
							pUVar16 = pUVar72[uVar53];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(pUVar16,null);
							pUVar29 = (ulong)bVar6;
							if (bVar6) {
								if ((uint)pUVar72.Length <= uVar53) goto code_r0x02b50950;
								if (pUVar72[uVar53] == null) break;
								fVar93 = this._full_5__23;
								UVar96 = UnityEngine_Transform.get_position(pUVar72[uVar53]);
								fVar86 = UStack_e0.z;
								fVar91 = UStack_e0.y;
								fVar75 = UStack_e0.x;
								pUVar29 = System_Math_TypeInfo;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									pUVar29 = func_0x02600b6c();
								}
								fVar75 = UVar96.x - fVar75;
								fVar91 = UVar96.y - fVar91;
								fVar86 = UVar96.z - fVar86;
								fVar75 = SQRT(fVar86 * fVar86 + fVar75 * fVar75 + fVar91 * fVar91);
								if (fVar93 <= fVar75) {
									fVar93 = fVar75;
								}
								this._full_5__23 = fVar93;
							}
							if (pUVar71 == null) break;
							if ((uint)pUVar71.Length <= uVar53) goto code_r0x02b50950;
							pUVar16 = pUVar71[uVar53];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(pUVar16,null);
							if (bVar6) {
								pUVar29 = 0x1;
								if ((uint)pUVar71.Length <= uVar53) goto code_r0x02b50950;
								if (pUVar71[uVar53] == null) break;
								fVar93 = this._full_5__23;
								UVar96 = UnityEngine_Transform.get_position(pUVar71[uVar53]);
								fVar86 = UStack_100.z;
								fVar91 = UStack_100.y;
								fVar75 = UStack_100.x;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar75 = UVar96.x - fVar75;
								fVar91 = UVar96.y - fVar91;
								fVar86 = UVar96.z - fVar86;
								fVar75 = SQRT(fVar86 * fVar86 + fVar75 * fVar75 + fVar91 * fVar91);
								if (fVar93 <= fVar75) {
									fVar93 = fVar75;
								}
								this._full_5__23 = fVar93;
							}
							if (uVar53 == 1) {
								if (0.0 <= this._back_5__22) goto code_r0x02b4ce60;
								if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar75 = Wardraft_CargoPlane_RampDoor.get_Openness();
								if (fVar75 < 0.2) goto code_r0x02b4ce60;
								if (this._dressing_5__3 != null) {
									this._back_5__22 = this._dressing_5__3._GlowNow_k__BackingField;
									goto code_r0x02b4ce60;
								}
								break;
							}
							uVar53 = uVar53 + 1;
							pWVar20 = this._dressing_5__3;
						} while (pWVar20 != null);
					}
				}
			}
			break;
		case 0x16:
		case 0x17:
			this.__1__state = -1;
			if (this._rd_5__25 != null) {
				bVar6 = Wardraft_CargoPlane_RampDoor.get_Moving(this._rd_5__25);
				if (((!bVar6) && (fVar75 = UnityEngine_Time.get_time(), 0.3 <= fVar75 - this._tw0_5__20)) || (fVar75 = UnityEngine_Time.get_time(), 20.0 <= fVar75 - this._tw0_5__20)) {
					pIVar31 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar31,0.2);
					this.__2__current = pIVar31;
					func_0x026009b8(&this.__2__current,pIVar31);
					iVar11 = 0x18;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar11 = 0x17;
				}
				goto code_r0x02b5034c;
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if (this._dressing_5__3 == null) break;
			fVar75 = this._dressing_5__3._GlowNow_k__BackingField;
			if (fVar75 <= 0.99) {
				bVar55 = 0;
			}
			else {
				if (this._rd_5__25 == null) break;
				bVar55 = this._rd_5__25.open ^ 1;
			}
			auStack_218._0_4_ = fVar75;
			pIVar31 = func_0x02600b74(float_TypeInfo,auStack_218);
			pSVar32 = System_String.Format("D shut again: the glow is back ({0:F2})",pIVar31);
			if (pWVar74 == null) break;
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,bVar55 != 0,pSVar32,in_x3);
			if (this._loco_5__2 == null) break;
			fVar86 = (this._bodyBefore_5__26).x;
			fVar91 = (this._bodyBefore_5__26).y;
			fVar75 = (this._bodyBefore_5__26).z;
			pUVar16 = UnityEngine_Component.get_transform(this._loco_5__2);
			if (pUVar16 == null) break;
			UVar96 = UnityEngine_Transform.get_position(pUVar16);
			fVar86 = fVar86 - UVar96.x;
			fVar91 = fVar91 - UVar96.y;
			fVar75 = fVar75 - UVar96.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar75 = SQRT(fVar75 * fVar75 + fVar86 * fVar86 + fVar91 * fVar91);
			afStack_1f4[0] = fVar75 * 100.0;
			pIVar31 = func_0x02600b74(float_TypeInfo,afStack_1f4);
			pSVar32 = System_String.Format("D the player standing in the cabin is not moved by the ramp / arms ({0:F1} cm)",pIVar31);
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,fVar75 < 0.05,pSVar32,in_x3);
			this._rd_5__25 = 0x0;
			func_0x026009b8(&this._rd_5__25,0);
			(this._bodyBefore_5__26).z = 0.0;
			(this._bodyBefore_5__26).x = 0.0;
			(this._bodyBefore_5__26).y = 0.0;
			this._tt_5__11 = 0x0;
			func_0x026009b8(&this._tt_5__11,0);
			this._eof_5__28 = 0x0;
			(this._q0_5__12).x = 0.0;
			(this._q0_5__12).y = 0.0;
			(this._q0_5__12).z = 0.0;
			(this._q0_5__12).w = 0.0;
			func_0x026009b8(&this._eof_5__28,0);
			goto code_r0x02b4e4d4;
		case 0x19:
		case 0x1a:
			this.__1__state = -1;
			if (this._rd_5__25 != null) {
				bVar6 = Wardraft_CargoPlane_RampDoor.get_Moving(this._rd_5__25);
				if (((bVar6) || (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._tClose_5__21 < 0.3)) && (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._tClose_5__21 < 20.0)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar11 = 0x1a;
					goto code_r0x02b5034c;
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				pSVar14 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(pSVar14, Method_System_Collections_Generic_HashSet<string>__ctor__);
				pUVar15 = UnityEngine_GameObject.Find("Ramp");
				if ((pUVar15 != null) && (pUVar16 = UnityEngine_GameObject.get_transform(pUVar15), pUVar16 != null)) {
					fStack_24c = -1.8;
					iVar11 = 0;
					do {
						fStack_268 = 0.12;
						do {
							uVar83 = 0;
							UVar96 = UnityEngine_Transform.TransformPoint(pUVar16,fStack_24c,fStack_268,-0.25);
							UVar97 = UnityEngine_Transform.TransformPoint(pUVar16,fStack_24c,fStack_268,-3.3);
							fVar86 = this._tw0_5__20;
							fVar75 = UVar97.x - UVar96.x;
							fVar91 = UVar97.y - UVar96.y;
							fVar93 = UVar97.z - UVar96.z;
							uStack_b0 = CONCAT44(fVar91,fVar75);
							fStack_a8 = fVar93;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar76 = SQRT(fVar93 * fVar93 + fVar75 * fVar75 + fVar91 * fVar91);
							if (fVar76 <= 1e-05) {
								pUVar42 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar95 = (pUVar42.zeroVector).x;
								fVar88 = (pUVar42.zeroVector).y;
								fVar76 = (pUVar42.zeroVector).z;
							}
							else {
								fVar95 = fVar75 / fVar76;
								fVar88 = fVar91 / fVar76;
								fVar76 = fVar93 / fVar76;
							}
							uStack_b0 = CONCAT44(fVar91,fVar75);
							fStack_a8 = fVar93;
							if (cRam0000000005e0912f == '\0') {
								func_0x02600a0c(&System_Math_TypeInfo);
								cRam0000000005e0912f = '\x01';
								fVar75 = (float)uStack_b0;
								fVar91 = uStack_b0._4_4_;
							}
							fVar93 = fStack_a8;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar41 = this._prevPoses_5__27;
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar17 =  FUN_054ab528(UVar96.x,UVar96.y,CONCAT44(uVar83,UVar96.z),fVar86,fVar95,fVar88, fVar76,SQRT(fVar75 * fVar75 + fVar91 * fVar91 + fVar93 * fVar93), iVar41,1,0);
							if (pUVar17 == null) goto code_r0x02b4ca8c;
							if (0 < (int)(char *)pUVar17.Length) {
								uVar53 = 0;
								uVar43 = (ulong)pUVar17.Length & 0xffffffff;
								pIVar73 = (Il2CppType *)pUVar17.m_Items;
								pUVar29 = pUVar17;
								do {
									if (uVar43 <= uVar53) goto code_r0x02b50950;
									iStack_1b8 = *(int *)((long)(pIVar73 + 2) + 8);
									uStack_1d8._0_4_ = (float)pIVar73.bits;
									uStack_1d8._4_4_ = *(float *)&pIVar73.field_0xc;
									pvStack_1e0 = pIVar73.data;
									pvStack_1d0 = pIVar73[1].data;
									fStack_1c0 = SUB84(pIVar73[2].data,0);
									fStack_1bc = (float)((ulong)pIVar73[2].data >> 0x20);
									uStack_1c8 = (uint)*(undefined8 *)&pIVar73[1].bits;
									fStack_1c4 = (float)((ulong)*(undefined8 *)&pIVar73[1].bits >> 0x20);
									pSVar70 = this._set_5__29;
									pUVar18 = UnityEngine_RaycastHit.get_collider(&pvStack_1e0);
									if (pSVar70 == null) goto code_r0x02b4ca8c;
									bVar7 = System_Collections_Generic_HashSet<object>.Contains(pSVar70,pUVar18,  Method_System_Collections_Generic_HashSet<Collider>_Contains__);
									bVar6 = false;
									if (bVar7) {
										pUVar19 =  UnityEngine_RaycastHit.get_collider(&pvStack_1e0);
										if ((pUVar19 == null) || (pSVar32 = UnityEngine_Object.get_name(pUVar19), pSVar14 == null)) goto code_r0x02b4ca8c;
										iVar11 = iVar11 + 1;
										bVar6 = System_Collections_Generic_HashSet<object>.Add(pSVar14,pSVar32,  Method_System_Collections_Generic_HashSet<string>_Add__);
									}
									pUVar29 = (ulong)bVar6;
									uVar43 = (ulong)*(uint *)&pUVar17.Length;
									uVar53 = uVar53 + 1;
									pIVar73 = (Il2CppType *)((long)(pIVar73 + 2) + 0xc);
								} while ((long)uVar53 < (long)(int)*(uint *)&pUVar17.Length);
							}
							fStack_268 = fStack_268 + 0.3;
						} while (fStack_268 <= 1.6);
						fStack_24c = fStack_24c + 0.3;
					} while (fStack_24c <= 1.801);
					auStack_218._0_4_ = iVar11;
					pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
					pSVar32 = System_String.Join(", ", pSVar14);
					pMVar40 = 0x0;
					pSVar32 = System_String.Format("E the open ramp's walking lane (|x| <= 1.8 m, 12 cm - 1.6 m over it) touches no added collider ({0} hits {1})",pIVar31,pSVar32);
					if (pWVar74 != null) {
						Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,iVar11 == 0,pSVar32,pMVar40);
						if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_RampDoor.RequestSet(false);
						fVar75 = UnityEngine_Time.get_time();
						this.__2__current = 0x0;
						this._back_5__22 = fVar75;
						func_0x026009b8(&this.__2__current,0);
						iVar11 = 0x1b;
						goto code_r0x02b5034c;
					}
				}
			}
			break;
		case 0x1b:
		case 0x1c:
			this.__1__state = -1;
			if (this._rd_5__25 == null) break;
			bVar6 = Wardraft_CargoPlane_RampDoor.get_Moving(this._rd_5__25);
			if (((bVar6) || (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._back_5__22 < 0.3)) && (fVar75 = UnityEngine_Time.get_time(), fVar75 - this._back_5__22 < 20.0)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 0x1c;
				goto code_r0x02b5034c;
			}
			goto code_r0x02b4f398;
		}
		code_r0x02b4ca8c:
		ThrowNullReferenceException();
		while( true ) {
			uVar53 = uVar53 - 1;
			piVar52 = piVar52 + 4;
			if (uVar53 == 0) break;
		code_r0x02b4db60:
			if (*(System_IDisposable_c **)(piVar52 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar64 + (long)*piVar52 * 0x10 + 0x138);
				goto code_r0x02b50394;
			}
		}
		code_r0x02b4db78:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar34,System_IDisposable_TypeInfo,0);
		code_r0x02b50394:
		(*(code *)*puVar24)(plVar34,puVar24[1]);
		code_r0x02b503a0:
		bVar6 = (int)fVar93 < 1;
		if (!bVar6) {
			fVar76 = (float)(int)fVar93;
			fVar75 = fVar75 / fVar76;
			fVar91 = fVar91 / fVar76;
			fVar86 = fVar86 / fVar76;
		}
		code_r0x02b503d8:
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar36,null);
		pWVar65 = pWVar74;
		if (!bVar7) {
			pWVar65 = 0x0;
		}
		if (bVar6 || ((bVar7 ^ 0xffU) & 1) != 0) {
			bVar6 = false;
			pWVar65 = pWVar74;
		}
		else {
			if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar44 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields;
			fVar76 = (pWVar44.StandTablet).x;
			fVar95 = (pWVar44.StandTablet).y;
			fVar88 = (pWVar44.StandTablet).z;
			fVar76 = fVar75 - fVar76;
			fVar95 = fVar91 - fVar95;
			fVar88 = fVar86 - fVar88;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = SQRT(fVar88 * fVar88 + fVar76 * fVar76 + fVar95 * fVar95) < 0.45;
		}
		afStack_1f4[0] = fVar93;
		pIVar31 = func_0x02600b74(int_TypeInfo,afStack_1f4);
		auStack_218._4_4_ = fVar91;
		auStack_218._0_4_ = fVar75;
		uStack_210._0_4_ = fVar86;
		pIVar30 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_218);
		pMVar40 = 0x0;
		pSVar32 = System_String.Format("A the dock (its {0} parts) is on the stand ({1:F3})",pIVar31,pIVar30);
		if (pWVar65 != null) {
			Wardraft_Dev_V65PlaneSelfTest.Check(pWVar65,bVar6,pSVar32,pMVar40);
			pUVar17 = "";
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar37 =  UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Renderer>__);
			if (pUVar37 != null) {
				uVar12 = (uint)pUVar37.Length;
				if ((int)uVar12 < 1) {
					iVar11 = 0;
				}
				else {
					uVar13 = 0;
					iVar11 = 0;
					pUVar29 = pUVar37;
					do {
						if (uVar12 <= uVar13) goto code_r0x02b50950;
						pUVar19 = pUVar37[(int)uVar13];
						if (pUVar19 == null) goto code_r0x02b4ca8c;
						bVar6 = UnityEngine_Renderer.get_enabled(pUVar19);
						pUVar29 = (ulong)bVar6;
						if (bVar6) {
							pSVar32 = UnityEngine_Object.get_name(pUVar19);
							if (pSVar32 == null) goto code_r0x02b4ca8c;
							bVar6 = System_String.StartsWith(pSVar32,"Cabin_");
							pUVar29 = (ulong)bVar6;
							if (!bVar6) {
								pSVar32 = UnityEngine_Object.get_name(pUVar19);
								if (pSVar32 == null) goto code_r0x02b4ca8c;
								bVar6 = System_String.StartsWith(pSVar32,"Combined Mesh");
								pUVar29 = (ulong)bVar6;
								if (!bVar6) {
									UnityEngine_Renderer.get_bounds(auStack_218,pUVar19);
									fStack_c8 = (float)uStack_210;
									fStack_c4 = SUB84(uStack_210,4);
									pSStack_d0 = auStack_218;
									fStack_c0 = fStack_208;
									fStack_bc = fStack_204;
									if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar6 = UnityEngine_Bounds.Contains(&pSStack_d0, Wardraft_Dev_V65PlaneSelfTest.OldTablet);
									pUVar29 = (ulong)bVar6;
									if (bVar6) {
										UnityEngine_Renderer.get_bounds(auStack_218,pUVar19);
										fStack_c0 = fStack_208;
										fStack_bc = fStack_204;
										fStack_c8 = (float)uStack_210;
										fStack_c4 = SUB84(uStack_210,4);
										pSStack_d0 = auStack_218;
										fVar75 = fStack_208 + fStack_208;
										uVar53 = CONCAT44(fVar75,fStack_c4 + fStack_c4);
										fStack_a8 = fStack_204 + fStack_204;
										uStack_b0 = uVar53;
										if (cRam0000000005e0912f == '\0') {
											func_0x02600a0c(&System_Math_TypeInfo);
											uVar53 = uStack_b0 & 0xffffffff;
											cRam0000000005e0912f = '\x01';
											fVar75 = uStack_b0._4_4_;
										}
										fVar91 = fStack_a8;
										pUVar29 = System_Math_TypeInfo;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											pUVar29 = func_0x02600b6c();
										}
										if (SQRT((float)uVar53 * (float)uVar53 + fVar75 * fVar75 + fVar91 * fVar91) < 1.2)
										{
											iVar11 = iVar11 + 1;
											pSVar32 = UnityEngine_Object.get_name(pUVar19);
											pUVar29 =  System_String.Concat(pUVar17,pSVar32," ");
											pUVar17 = pUVar29;
										}
									}
								}
							}
						}
						uVar12 = (uint)pUVar37.Length;
						uVar13 = uVar13 + 1;
					} while ((int)uVar13 < (int)uVar12);
				}
				if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar96 = Wardraft_Dev_V65PlaneSelfTest.OldTablet;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar37 = UnityEngine_Physics.OverlapSphere(UVar96,0.12,-1,2);
				if (pUVar37 != null) {
					uVar12 = (uint)pUVar37.Length;
					if (0 < (int)uVar12) {
						uVar13 = 0;
						pUVar29 = pUVar37;
						do {
							if (uVar12 <= uVar13) goto code_r0x02b50950;
							pUVar19 = pUVar37[(int)uVar13];
							if (pUVar19 == null) goto code_r0x02b4ca8c;
							pSVar32 = UnityEngine_Object.get_name(pUVar19);
							bVar6 = System_String.op_Equality(pSVar32,"C_Wall");
							pUVar29 = (ulong)bVar6;
							if (!bVar6) {
								pSVar32 = UnityEngine_Object.get_name(pUVar19);
								if (pSVar32 == null) goto code_r0x02b4ca8c;
								bVar6 = System_String.StartsWith(pSVar32,"C_Hull");
								pUVar29 = (ulong)bVar6;
								if (!bVar6) {
									pSVar32 = UnityEngine_Object.get_name(pUVar19);
									if (pSVar32 == null) goto code_r0x02b4ca8c;
									bVar6 = System_String.StartsWith(pSVar32,"C_Floor");
									pUVar29 = (ulong)bVar6;
									if (!bVar6) {
										iVar11 = iVar11 + 1;
										pSVar32 = UnityEngine_Object.get_name(pUVar19);
										pUVar29 =  System_String.Concat(pUVar17,pSVar32," ");
										pUVar17 = pUVar29;
									}
								}
							}
							uVar12 = (uint)pUVar37.Length;
							uVar13 = uVar13 + 1;
						} while ((int)uVar13 < (int)uVar12);
					}
					auStack_218._0_4_ = iVar11;
					pIVar31 = func_0x02600b74(int_TypeInfo,auStack_218);
					pMVar40 = 0x0;
					pSVar32 = System_String.Format("A the old tablet spot by the mirror is plain wall: {0} things left there {1}",pIVar31,&pUVar17.obj);
					Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,iVar11 == 0,pSVar32,pMVar40);
					pWVar26 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
					if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar26 = func_0x02600b6c();
					}
					pWVar25 = Wardraft_Dev_V65PlaneSelfTest.Ui(pWVar26);
					ppWVar58 = &this._ui_5__4;
					*ppWVar58 = pWVar25;
					func_0x026009b8(ppWVar58,pWVar25);
					if (*ppWVar58 != null) {
						fVar75 = (float)(*ppWVar58)._Current_k__BackingField;
						afStack_1f4[0] = fVar75;
						pIVar31 =  func_0x02600b74(Wardraft_CargoPlane_TabletUi_Tab_TypeInfo,afStack_1f4);
						pSVar32 = System_String.Format("B the tablet opens on GAME MODES at plane load ({0})",pIVar31);
						Wardraft_Dev_V65PlaneSelfTest.Check(pWVar74,fVar75 == 1.4013e-45,pSVar32,pMVar40);
						Wardraft_Dev_V65PlaneSelfTest.SetTab(this._ui_5__4,4,pSVar32);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 3;
						return true;
					}
				}
			}
		}
		goto code_r0x02b4ca8c;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V65PlaneSelfTest_<Test>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class V65PlaneSelfTest.<WaitPlane>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1506
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	private float <until>5__2; // 0x24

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
		Wardraft_Dev_V65PlaneSelfTest_c *method_00;
		Wardraft_CargoPlane_TabletUi_o *pWVar2;
		UnityEngine_Object_o *x;
		GorillaLocomotion_Player_o *x_00;
		float fVar3;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar3 + this.seconds;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
			if (!bVar1) {
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Loading_LoadingScreen.get_Active();
				if (!bVar1) {
					x_00 = GorillaLocomotion_Player._instance;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x_00,null);
					if (!bVar1) {
						method_00 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
						if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						pWVar2 = Wardraft_Dev_V65PlaneSelfTest.Ui(method_00);
						if (pWVar2 != null) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<RampDressing>__);
							bVar1 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar1) {
								return false;
							}
						}
					}
				}
			}
		}
		fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this._until_5__2 <= fVar3) {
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V65PlaneSelfTest_<WaitPlane>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class V65PlaneSelfTest : MonoBehaviour // TypeDefIndex: 1507
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public bool skipTrip; // 0x20
	private StringBuilder r; // 0x28
	private int fails; // 0x30
	private static readonly Vector3 StandTablet; // 0x10
	private static readonly Vector3 OldTablet; // 0x1C

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V65PlaneSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_V65PlaneSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V65PlaneSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V65PlaneSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V65PlaneSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V65PlaneSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V65PlaneSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V65PlaneSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V65PlaneSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V65PlaneSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_V65PlaneSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_V65PlaneSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V65PlaneSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields;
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

	private void Note(string what)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_V65PlaneSelfTest_StaticFields *pWVar5;
		System_Text_StringBuilder_o *pSVar6;

		pSVar6 = this.r;
		pSVar4 = System_String.Concat("        ",what);
		if (pSVar6 != null) {
			System_Text_StringBuilder.AppendLine(pSVar6,pSVar4);
			pSVar6 = this.r;
			if (pSVar6 != null) {
				pSVar4 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_V65PlaneSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V65PlaneSelfTest._LastReport_k__BackingField = pSVar4;
				pWVar5 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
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

		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_V65PlaneSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_V65PlaneSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_V65PlaneSelfTest.Test(this,method);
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

	private static TabletUi Ui()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletUi_o *pWVar2;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x =  UnityEngine_Object.FindObjectOfType<object>(Method_UnityEngine_Object_FindObjectOfType<TabletDevice>__);
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pWVar2 = 0x0;
		if (bVar1) {
			pWVar2 = x[9].m_CachedPtr;
		}
		return pWVar2;
	}

	private static void SetTab(TabletUi ui, TabletUi.Tab t)
	{
		Il2CppType *handle;
		System_Type_o *this;
		System_Reflection_MethodInfo_o *__this_00;
		System_Object_array *parameters;
		Il2CppObject *pIVar1;
		long lVar2;
		undefined8 uVar3;
		int iStack_34;

		handle = Wardraft_CargoPlane_TabletUi_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (this != null) {
			__this_00 = System_Type.GetMethod(this,"SetTab",0x24);
			if (__this_00 != null) {
				parameters = func_0x02600adc(object___TypeInfo,1);
				iStack_34 = t;
				pIVar1 = func_0x02600b74(Wardraft_CargoPlane_TabletUi_Tab_TypeInfo,&iStack_34);
				if (parameters == null) goto LAB_02b4b004;
				parameters[0] = pIVar1;
				func_0x026009b8(parameters.m_Items,pIVar1);
				System_Reflection_MethodBase.Invoke(__this_00,ui,parameters);
			}
			return;
		}
		LAB_02b4b004:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(V65PlaneSelfTest.<WaitPlane>d__22))]
	private IEnumerator WaitPlane(float seconds)
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V65PlaneSelfTest_<WaitPlane>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(float *)&__this_00[1].monitor = seconds;
		return __this_00;
	}

	private static List<Collider> Added()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_Collider__o *this;
		System_Object_array *pSVar4;
		System_String_o *__this_00;
		UnityEngine_Collider_array *pUVar5;
		UnityEngine_Object_o *__this_01;
		uint uVar6;

		this =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<Collider>__ctor__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Collider>__);
		if (pSVar4 != null) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar6 = 0;
				do {
					__this_01 = pSVar4[(int)uVar6];
					if (__this_01 == null) goto LAB_02b4b3b8;
					bVar3 = UnityEngine_Collider.get_enabled(__this_01);
					if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(__this_01), !bVar3)) {
						__this_00 = UnityEngine_Object.get_name(__this_01);
						if (__this_00 == null) goto LAB_02b4b3b8;
						bVar3 = System_String.StartsWith(__this_00,"C_Tail_");
						if ((((((bVar3) || (bVar3 = System_String.StartsWith(__this_00,"C_ArmBracket_"), bVar3)) || (bVar3 = System_String.StartsWith(__this_00,"C_Stand_"), bVar3)) || ((bVar3 = System_String.StartsWith(__this_00,"C_Sign_"), bVar3 || (bVar3 = System_String.StartsWith(__this_00,"C_BundlesHanger_"), bVar3)))) || ((bVar3 = System_String.StartsWith(__this_00,"C_RampDress_"), bVar3 || ((bVar3 = System_String.StartsWith(__this_00,"C_DoorDress_"), bVar3 || (bVar3 = System_String.StartsWith(__this_00,"C_ArmBody_"), bVar3)))))) || (bVar3 = System_String.StartsWith(__this_00,"C_ArmRod_"), bVar3)) {
							pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
							if (this == null) goto LAB_02b4b3b8;
							pUVar5 = this._items;
							this._version = this._version + 1;
							if (pUVar5 == null) goto LAB_02b4b3b8;
							uVar1 = this._size;
							if (uVar1 < (uint)pUVar5.Length) {
								this._size = uVar1 + 1;
								pUVar5[(int)uVar1] = __this_01;
								func_0x026009b8(pUVar5.m_Items + (int)uVar1,__this_01);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(this, __this_01, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar6 = uVar6 + 1;
				} while ((int)uVar6 < (int)uVar1);
			}
			return this;
		}
		LAB_02b4b3b8:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(V65PlaneSelfTest.<Test>d__24))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V65PlaneSelfTest_<Test>d__24_TypeInfo,method);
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
		Wardraft_Dev_V65PlaneSelfTest_c *pWVar1;
		Wardraft_Dev_V65PlaneSelfTest_StaticFields *pWVar2;

		Wardraft_Dev_V65PlaneSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields,"");
		pWVar1 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo;
		pWVar2 = Wardraft_Dev_V65PlaneSelfTest_TypeInfo.static_fields;
		(pWVar2.StandTablet).x = -1.516;
		(pWVar2.StandTablet).y = 0.5;
		(pWVar2.StandTablet).z = -3.272;
		pWVar2 = pWVar1.static_fields;
		(pWVar2.OldTablet).x = 2.155;
		(pWVar2.OldTablet).y = 0.7;
		(pWVar2.OldTablet).z = 5.15;
		return;
	}
}

