// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class WallSightSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1536
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WallSightSelfTest <>4__this; // 0x20
	private GameObject <root>5__2; // 0x28
	private Vector3 <o>5__3; // 0x30
	private MuzzleCheckSettings <settings>5__4; // 0x40
	private Transform <eyeT>5__5; // 0x48
	private Transform <viewT>5__6; // 0x50
	private Vector3 <lens>5__7; // 0x58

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
		MethodInfo *extraout_x1;
		UnityEngine_GameObject_o *pUVar1;

		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		pUVar1 = this._root_5__2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pcRam0000000005e1af70 == (code *)0x0) {
			pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
		}
		(*pcRam0000000005e1af70)(0,pUVar1);
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_Vector3_o gripPosition;
		UnityEngine_Vector3_o gripPosition_00;
		UnityEngine_Vector3_o gripPosition_01;
		UnityEngine_Vector3_o muzzlePosition;
		UnityEngine_Vector3_o muzzlePosition_00;
		UnityEngine_Vector3_o muzzlePosition_01;
		UnityEngine_Quaternion_o headRotation;
		UnityEngine_Quaternion_o headRotation_00;
		UnityEngine_Quaternion_o headRotation_01;
		UnityEngine_Quaternion_o headRotation_02;
		bool bVar1;
		bool bVar2;
		int iVar3;
		System_Text_StringBuilder_o *pSVar4;
		UnityEngine_GameObject_o *pUVar5;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		Il2CppObject *pIVar10;
		UnityEngine_Object_o *pUVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *pMVar12;
		UnityEngine_Quaternion_o *pUVar13;
		Wardraft_Weapons_MuzzleCheck_StaticFields *pWVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		Wardraft_Dev_WallSightSelfTest_o *__this_00;
		UnityEngine_Transform_o *pUVar16;
		char cVar17;
		undefined4 uVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		undefined4 uVar23;
		undefined8 uVar24;
		float fVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o pos;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o lens;
		UnityEngine_Vector3_o pos_00;
		UnityEngine_Vector3_o pos_01;
		UnityEngine_Vector3_o pos_02;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o headPosition_00;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o headPosition_01;
		UnityEngine_Vector3_o headPosition_02;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o size_02;
		undefined1 auStack_108 [4];
		undefined1 auStack_104 [4];
		float fStack_100;
		float fStack_fc;
		undefined8 uStack_f8;
		Wardraft_Dev_WallSightSelfTest__Test_d__17_o **ppWStack_f0;
		MethodInfo aMStack_e4 [4];
		UnityEngine_RaycastHit_o UStack_e0;
		float fStack_ac;
		Wardraft_Dev_WallSightSelfTest__Test_d__17_o *pWStack_a8;
		UnityEngine_Vector3_o headPosition;

		pWStack_a8 = this;
		ppWStack_f0 = &pWStack_a8;
		fStack_ac = 0.0;
		aMStack_e4[0] = (MethodInfo)0x0;
		UStack_e0.m_UV.y = 0.0;
		UStack_e0.m_Collider = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		uStack_f8 = 0;
		__this_00 = this.__4__this;
		if (this.__1__state != 1) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WallSightSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WallSightSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_WallSightSelfTest._Running_k__BackingField = true;
			__this_00.fails = 0;
			pSVar4 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar4,"=== Wall sight self-test (scope + muzzle through walls) ===\n");
			__this_00.r = pSVar4;
			func_0x026009b8(&__this_00.r,pSVar4);
			pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar5,"WallSightTest");
			pWStack_a8._root_5__2 = pUVar5;
			func_0x026009b8(&pWStack_a8._root_5__2,pUVar5);
			(pWStack_a8._o_5__3).z = 40.0;
			(pWStack_a8._o_5__3).x = 40.0;
			(pWStack_a8._o_5__3).y = 500.0;
			pWVar6 = Wardraft_Weapons_MuzzleCheckSettings.Get();
			pWStack_a8._settings_5__4 = pWVar6;
			func_0x026009b8();
			iVar3 = UnityEngine_LayerMask.get_value(&pWStack_a8._settings_5__4.worldLayers);
			fStack_fc = (float)UnityEngine_LayerMask.get_value(&pWStack_a8._settings_5__4.worldLayers);
			pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_fc);
			pSVar8 = System_String.Format("walls (Default layer) are world for both checks (mask {0})",pIVar7);
			Wardraft_Dev_WallSightSelfTest.Check(__this_00,(bool)((byte)iVar3 & 1),pSVar8,in_x3);
			pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar5,"Eye");
			pUVar9 = UnityEngine_GameObject.get_transform(pUVar5);
			pWStack_a8._eyeT_5__5 = pUVar9;
			func_0x026009b8();
			pUVar16 = pWStack_a8._eyeT_5__5;
			pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
			UnityEngine_Transform.SetParent(pUVar16,pUVar9,false);
			pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar5,"View");
			if (pUVar5 != null) {
				pUVar9 = UnityEngine_GameObject.get_transform(pUVar5);
				pWStack_a8._viewT_5__6 = pUVar9;
				func_0x026009b8();
				pUVar16 = pWStack_a8._viewT_5__6;
				pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
				UnityEngine_Transform.SetParent(pUVar16,pUVar9,false);
				pWStack_a8.__1__state = -3;
				pUVar9 = pWStack_a8._eyeT_5__5;
				UVar36 = pWStack_a8._o_5__3;
				UnityEngine_Transform.SetPositionAndRotation(pUVar9,UVar36,UnityEngine_Quaternion.identityQuaternion);
				uVar26 = (pWStack_a8._o_5__3).x;
				uVar28 = (pWStack_a8._o_5__3).y;
				fVar25 = (pWStack_a8._o_5__3).z;
				pUVar9 = pWStack_a8._viewT_5__6;
				pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar18 = (pUVar15.forwardVector).x;
				uVar21 = (pUVar15.forwardVector).y;
				fVar19 = (float)uVar26 + (float)uVar18 * 0.08;
				fVar22 = (float)uVar28 + (float)uVar21 * 0.08;
				UVar36.y = fVar22;
				UVar36.x = fVar19;
				fVar25 = fVar25 + (pUVar15.forwardVector).z * 0.08;
				(pWStack_a8._lens_5__7).x = fVar19;
				(pWStack_a8._lens_5__7).y = fVar22;
				(pWStack_a8._lens_5__7).z = fVar25;
				if (pUVar9 != null) {
					UVar36.z = fVar25;
					UnityEngine_Transform.SetPositionAndRotation(pUVar9,UVar36,UnityEngine_Quaternion.identityQuaternion);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.SyncTransforms();
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					pWStack_a8.__1__state = 1;
					return true;
				}
				ThrowNullReferenceException();
			}
			ThrowNullReferenceException();
		}
		this.__1__state = -3;
		fStack_ac = 1.35;
		UVar36 = this._lens_5__7;
		pUVar9 = this._eyeT_5__5;
		pUVar16 = this._viewT_5__6;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_ScopeView_TypeInfo,method);
		}
		bVar1 = Wardraft_Weapons_ScopeView.WallClip(pUVar9,UVar36,pUVar16,3.5,&fStack_ac);
		bVar2 = fStack_ac == 1.35;
		fStack_100 = (float)CONCAT31(fStack_100._1_3_,bVar1);
		pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_100);
		fStack_fc = fStack_ac;
		pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_fc);
		pMVar12 = 0x0;
		pSVar8 = System_String.Format("open view: not black, near clip unchanged ({0}, {1:F3})",pIVar7,pIVar10);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,bVar2 && !bVar1,pSVar8,pMVar12);
		pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
		fVar25 = (pWStack_a8._o_5__3).x;
		fVar19 = (pWStack_a8._o_5__3).y;
		fVar22 = (pWStack_a8._o_5__3).z;
		pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar30 = (pUVar15.forwardVector).x;
		fVar32 = (pUVar15.forwardVector).y;
		fVar34 = (pUVar15.forwardVector).z;
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pos.x = fVar25 + fVar30 * 0.58;
		pos.y = fVar19 + fVar32 * 0.58;
		pos.z = fVar22 + fVar34 * 0.58;
		size.z = 0.2;
		size.x = 3.0;
		size.y = 3.0;
		pUVar11 =  Wardraft_Dev_WallSightSelfTest.Box(pUVar9,"ScopeWall",pos,size,(UnityEngine_Quaternion_o)ZEXT816(0), pSVar8);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		fStack_ac = 1.35;
		UVar36 = pWStack_a8._lens_5__7;
		pUVar9 = pWStack_a8._eyeT_5__5;
		pUVar16 = pWStack_a8._viewT_5__6;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Weapons_ScopeView.WallClip(pUVar9,UVar36,pUVar16,3.5,&fStack_ac);
		fVar25 = fStack_ac + -0.39;
		fStack_fc = 0.39999998;
		pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_fc);
		fStack_100 = fStack_ac;
		pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_100);
		pMVar12 = 0x0;
		pSVar8 = System_String.Format("wall {0:F2} m in front of the lens: near clip pulled in to just before it ({1:F3})",pIVar7,pIVar10);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,!bVar2 && ABS(fVar25) < 0.002,pSVar8,pMVar12);
		uVar27 = (pWStack_a8._o_5__3).x;
		uVar29 = (pWStack_a8._o_5__3).y;
		fVar25 = (pWStack_a8._o_5__3).z;
		uVar24 = NEON_fmov(0x3f400000,4);
		pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar20 = (pUVar15.forwardVector).x;
		uVar23 = (pUVar15.forwardVector).y;
		fVar25 = fVar25 + (pUVar15.forwardVector).z * 0.75;
		value.x = (float)uVar27 + (float)uVar20 * (float)uVar24;
		fVar19 = (float)uVar29 + (float)uVar23 * (float)((ulong)uVar24 >> 0x20);
		value.y = fVar19;
		value.z = fVar25;
		UnityEngine_Transform.set_position(pWStack_a8._viewT_5__6,value);
		fStack_ac = 1.35;
		pUVar9 = pWStack_a8._eyeT_5__5;
		pUVar16 = pWStack_a8._viewT_5__6;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar12 = 0x0;
		lens.y = fVar19;
		lens.x = value.x;
		lens.z = fVar25;
		bVar2 = Wardraft_Weapons_ScopeView.WallClip(pUVar9,lens,pUVar16,3.5,&fStack_ac);
		auStack_104[0] = bVar2;
		pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_104);
		pSVar8 = System_String.Format("lens pushed through the wall (eye -> lens crosses it): BLACK ({0})",pIVar7);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,bVar2,pSVar8,pMVar12);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pUVar11);
		pMVar12 = 0x0;
		UnityEngine_GameObject.SetActive(pUVar11,false);
		UnityEngine_Transform.set_position(pWStack_a8._viewT_5__6,pWStack_a8._lens_5__7);
		pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
		fVar19 = (pWStack_a8._o_5__3).x;
		fVar25 = (pWStack_a8._o_5__3).y;
		fVar22 = (pWStack_a8._o_5__3).z;
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pos_00.x = fVar19 + 0.0;
		pos_00.y = fVar25 + -0.08;
		pos_00.z = fVar22 + 0.6;
		size_00.z = 0.4;
		size_00.x = 1.0;
		size_00.y = 0.1;
		pUVar11 =  Wardraft_Dev_WallSightSelfTest.Box(pUVar9,"Sill",pos_00,size_00, (UnityEngine_Quaternion_o)ZEXT816(0),pMVar12);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		fStack_ac = 1.35;
		bVar1 = Wardraft_Weapons_ScopeView.WallClip(pWStack_a8._eyeT_5__5,pWStack_a8._lens_5__7,pWStack_a8._viewT_5__6,3.5, &fStack_ac);
		bVar2 = fStack_ac == 1.35;
		fStack_100 = (float)CONCAT31(fStack_100._1_3_,bVar1);
		pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_100);
		fStack_fc = fStack_ac;
		pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_fc);
		pMVar12 = 0x0;
		pSVar8 = System_String.Format("rifle rested on a sill (3 cm under the view): unchanged = v75 ({0}, {1:F3})",pIVar7,pIVar10);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,bVar2 && !bVar1,pSVar8,pMVar12);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pUVar11);
		pMVar12 = 0x0;
		UnityEngine_GameObject.SetActive(pUVar11,false);
		pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
		fVar19 = (pWStack_a8._lens_5__7).x;
		fVar25 = (pWStack_a8._lens_5__7).y;
		fVar22 = (pWStack_a8._lens_5__7).z;
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pos_01.z = fVar22 + 0.6;
		pos_01.x = fVar19 + 0.5091658;
		pos_01.y = fVar25 + 0.5091658;
		size_01.z = 0.05;
		size_01.x = 1.0;
		size_01.y = 1.0;
		pUVar11 =  Wardraft_Dev_WallSightSelfTest.Box(pUVar9,"Edge",pos_01,size_01, (UnityEngine_Quaternion_o)ZEXT816(0),pMVar12);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		fStack_ac = 1.35;
		UVar36 = pWStack_a8._lens_5__7;
		pUVar9 = pWStack_a8._eyeT_5__5;
		pUVar16 = pWStack_a8._viewT_5__6;
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar12 = 0x0;
		bVar1 = Wardraft_Weapons_ScopeView.WallClip(pUVar9,UVar36,pUVar16,3.5,&fStack_ac);
		bVar2 = fStack_ac < 1.35;
		fStack_fc = fStack_ac;
		pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_fc);
		pSVar8 = System_String.Format("a wall in one corner of the view: pulled in ({0:F3})",pIVar7);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,bVar2 && !bVar1,pSVar8,pMVar12);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pUVar11);
		method_01 = 0x0;
		UnityEngine_GameObject.SetActive(pUVar11,false);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		fVar25 = (pWStack_a8._o_5__3).x;
		fVar19 = (pWStack_a8._o_5__3).y;
		fVar22 = (pWStack_a8._o_5__3).z;
		pUVar13 = &UnityEngine_Quaternion.identityQuaternion;
		headRotation_02 = *pUVar13;
		headRotation_01 = *pUVar13;
		headRotation_00 = *pUVar13;
		headRotation = *pUVar13;
		pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar25 = fVar25 + 0.0;
		pos_02.y = fVar19 + 0.0;
		fVar22 = fVar22 + 3.0;
		pos_02.x = fVar25 + 0.25;
		pos_02.z = fVar22 + 0.0;
		size_02.z = 4.0;
		size_02.x = 0.2;
		size_02.y = 3.0;
		pUVar11 =  Wardraft_Dev_WallSightSelfTest.Box(pUVar9,"SideWall",pos_02,size_02, (UnityEngine_Quaternion_o)ZEXT816(0),method_01);
		UnityEngine_Physics.SyncTransforms();
		pWVar6 = pWStack_a8._settings_5__4;
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		headPosition.y = pos_02.y;
		headPosition.x = fVar25;
		headPosition.z = fVar22;
		UVar36 = Wardraft_Weapons_MuzzleCheck.ShoulderPosition(headPosition,headRotation,true,pWVar6);
		fVar19 = UVar36.x;
		fStack_100 = fVar19 - fVar25;
		pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_100);
		pSVar8 = System_String.Format("setup: the shoulder estimate lies inside / past the wall (x {0:F2} m)",pIVar7);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,fVar25 + 0.15 < fVar19,pSVar8,pMVar12);
		pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar34 = fVar25 + 0.45;
		fVar32 = pos_02.y + -0.2;
		fVar30 = fVar22 + 0.3;
		gripPosition.y = fVar32;
		gripPosition.x = fVar34;
		gripPosition.z = fVar30;
		muzzlePosition.y = fVar32 + (pUVar15.forwardVector).y * 0.6;
		muzzlePosition.x = fVar34 + (pUVar15.forwardVector).x * 0.6;
		muzzlePosition.z = fVar30 + (pUVar15.forwardVector).z * 0.6;
		headPosition_00.y = pos_02.y;
		headPosition_00.x = fVar25;
		headPosition_00.z = fVar22;
		bVar2 = Wardraft_Weapons_MuzzleCheck.Check(headPosition_00,headRotation_00,true,gripPosition,muzzlePosition, pWStack_a8._settings_5__4,&UStack_e0,(bool *)aMStack_e4);
		if (bVar2) {
		LAB_02b60f44:
			cVar17 = '\0';
		}
		else {
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_Weapons_MuzzleCheck_TypeInfo.static_fields;
			if ((pWVar14.Last).ShoulderClamped == false) goto LAB_02b60f44;
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar14 = Wardraft_Weapons_MuzzleCheck_TypeInfo.static_fields;
			}
			cVar17 = (pWVar14.Last).ShoulderToGripBlocked;
		}
		fStack_fc = (float)CONCAT31(fStack_fc._1_3_,bVar2);
		pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_fc);
		if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fStack_100 = (float)CONCAT31(fStack_100._1_3_, (Wardraft_Weapons_MuzzleCheck.Last). ShoulderClamped);
		pIVar10 = func_0x02600b74(bool_TypeInfo,&fStack_100);
		pMVar12 = 0x0;
		pSVar8 = System_String.Format("gun pushed through the wall from a shoulder estimate inside it: BLOCKED ({0}, clamped {1})",pIVar7,pIVar10);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,cVar17 != '\0',pSVar8,pMVar12);
		pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
		point.x = fVar34 + (pUVar15.forwardVector).x * 0.3;
		point.y = fVar32 + (pUVar15.forwardVector).y * 0.3;
		point.z = fVar30 + (pUVar15.forwardVector).z * 0.3;
		bVar2 = Wardraft_Weapons_MuzzleCheck.ReachableFromShooter(point,null);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,(bool)(~bVar2 & 1),"a body past the wall after that blocked check: NOT hit",pMVar12);
		point_00.x = fVar25 + -0.1;
		point_00.y = pos_02.y + -0.3;
		point_00.z = fVar22 + 0.4;
		bVar2 = Wardraft_Weapons_MuzzleCheck.ReachableFromShooter(point_00,null);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,bVar2,"a body on the shooter's side: hit as before",pMVar12);
		pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar32 = fVar25 + 0.05;
		fVar34 = pos_02.y + -0.25;
		fVar31 = fVar22 + 0.35;
		fVar33 = fVar32 + (pUVar15.forwardVector).x * 0.5;
		fVar35 = fVar34 + (pUVar15.forwardVector).y * 0.5;
		fVar30 = fVar31 + (pUVar15.forwardVector).z * 0.5;
		gripPosition_00.y = fVar34;
		gripPosition_00.x = fVar32;
		gripPosition_00.z = fVar31;
		muzzlePosition_00.y = fVar35;
		muzzlePosition_00.x = fVar33;
		muzzlePosition_00.z = fVar30;
		headPosition_01.y = pos_02.y;
		headPosition_01.x = fVar25;
		headPosition_01.z = fVar22;
		bVar2 = Wardraft_Weapons_MuzzleCheck.Check(headPosition_01,headRotation_01,true,gripPosition_00,muzzlePosition_00, pWStack_a8._settings_5__4,&UStack_e0,(bool *)aMStack_e4);
		auStack_104[0] = bVar2;
		pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_104);
		auStack_108[0] = (Wardraft_Weapons_MuzzleCheck.Last).ShoulderClamped;
		pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_108);
		pMVar12 = 0x0;
		pSVar8 = System_String.Format("gun held along the wall on this side: clear (= v75) ({0}, clamped {1})",pIVar7,pIVar10);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,bVar2,pSVar8,pMVar12);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pUVar11);
		UnityEngine_GameObject.SetActive(pUVar11,false);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		pMVar12 = aMStack_e4;
		gripPosition_01.y = fVar34;
		gripPosition_01.x = fVar32;
		gripPosition_01.z = fVar31;
		muzzlePosition_01.y = fVar35;
		muzzlePosition_01.x = fVar33;
		muzzlePosition_01.z = fVar30;
		headPosition_02.y = pos_02.y;
		headPosition_02.x = fVar25;
		headPosition_02.z = fVar22;
		bVar2 = Wardraft_Weapons_MuzzleCheck.Check(headPosition_02,headRotation_02,true,gripPosition_01,muzzlePosition_01, pWStack_a8._settings_5__4,&UStack_e0,(bool *)pMVar12);
		if (bVar2) {
			if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_Weapons_MuzzleCheck_TypeInfo.static_fields;
			if ((pWVar14.Last).ShoulderClamped == false) {
				if ((Wardraft_Weapons_MuzzleCheck_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar14 = Wardraft_Weapons_MuzzleCheck_TypeInfo.static_fields;
				}
				fVar19 = (pWVar14.Last).Shoulder.x - fVar19;
				fVar25 = (pWVar14.Last).Shoulder.y - UVar36.y;
				fVar22 = (pWVar14.Last).Shoulder.z - UVar36.z;
				bVar1 = fVar19 * fVar19 + fVar25 * fVar25 + fVar22 * fVar22 < 1e-10;
				goto LAB_02b61248;
			}
		}
		bVar1 = false;
		LAB_02b61248:
		fStack_fc = (float)CONCAT31(fStack_fc._1_3_,bVar2);
		pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_fc);
		pSVar8 = System_String.Format("open spot: shoulder not moved, clear (= v75) ({0})",pIVar7);
		Wardraft_Dev_WallSightSelfTest.Check(__this_00,bVar1,pSVar8,pMVar12);
		(pWStack_a8._lens_5__7).z = 0.0;
		(pWStack_a8._lens_5__7).x = 0.0;
		(pWStack_a8._lens_5__7).y = 0.0;
		Wardraft_Dev_WallSightSelfTest_<Test>d__17.<>m__Finally1(pWStack_a8,method_00);
		iVar3 = __this_00.fails;
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_WallSightSelfTest._Failures_k__BackingField = iVar3;
		pSVar4 = __this_00.r;
		pSVar8 = "ALL PASSED";
		if (__this_00.fails != 0) {
			pSVar8 = System_Int32.ToString((int)&__this_00.fails);
			pSVar8 = System_String.Concat(pSVar8," FAILED");
		}
		if (pSVar4 != null) {
			System_Text_StringBuilder.AppendLine(pSVar4,pSVar8);
			pSVar4 = __this_00.r;
			if (pSVar4 != null) {
				pSVar8 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_WallSightSelfTest._LastReport_k__BackingField = pSVar8;
				func_0x026009b8(Wardraft_Dev_WallSightSelfTest_TypeInfo.static_fields,pSVar8);
				System_IO_Directory.CreateDirectory("Logs");
				if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText("Logs/wallsight_selftest.txt", Wardraft_Dev_WallSightSelfTest._LastReport_k__BackingField);
				if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_WallSightSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar8);
				if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WallSightSelfTest_TypeInfo);
				}
				Wardraft_Dev_WallSightSelfTest._Running_k__BackingField = false;
				return false;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void <>m__Finally1()
	{
		MethodInfo *extraout_x1;
		UnityEngine_GameObject_o *pUVar1;

		this.__1__state = -1;
		pUVar1 = this._root_5__2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pcRam0000000005e1af70 == (code *)0x0) {
			pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
		}
		(*pcRam0000000005e1af70)(0,pUVar1);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WallSightSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class WallSightSelfTest : MonoBehaviour // TypeDefIndex: 1537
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

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WallSightSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_WallSightSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WallSightSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WallSightSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_WallSightSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WallSightSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WallSightSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WallSightSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WallSightSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WallSightSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WallSightSelfTest._Failures_k__BackingField = value;
		return;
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
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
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

		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WallSightSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_WallSightSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_WallSightSelfTest.Test(this,method);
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

	private static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 size, Quaternion rot)
	{
		UnityEngine_Object_o *this;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Quaternion_StaticFields *pUVar2;
		UnityEngine_Quaternion_o rotation;

		this = UnityEngine_GameObject.CreatePrimitive(3);
		if (this != null) {
			UnityEngine_Object.set_name(this,name);
			UnityEngine_GameObject.set_layer(this,0);
			pUVar1 = UnityEngine_GameObject.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.SetParent(pUVar1,parent,false);
				pUVar1 = UnityEngine_GameObject.get_transform(this);
				if (0.999999 < rot.w * 0.0 + rot.z * 0.0 + rot.x * 0.0 + rot.y * 0.0) {
					pUVar2 = UnityEngine_Quaternion_TypeInfo.static_fields;
					rot.x = (pUVar2.identityQuaternion).x;
					rot.y = (pUVar2.identityQuaternion).y;
					rot.z = (pUVar2.identityQuaternion).z;
					rot.w = (pUVar2.identityQuaternion).w;
				}
				if (pUVar1 != null) {
					rotation.y = rot.y;
					rotation.x = rot.x;
					rotation.w = rot.w;
					rotation.z = rot.z;
					UnityEngine_Transform.SetPositionAndRotation(pUVar1,pos,rotation);
					pUVar1 = UnityEngine_GameObject.get_transform(this);
					if (pUVar1 != null) {
						UnityEngine_Transform.set_localScale(pUVar1,size);
						return this;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WallSightSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WallSightSelfTest_<Test>d__17_TypeInfo,method);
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
		Wardraft_Dev_WallSightSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_WallSightSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_WallSightSelfTest_TypeInfo.static_fields;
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

