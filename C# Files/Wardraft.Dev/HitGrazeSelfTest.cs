// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class HitGrazeSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1081
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HitGrazeSelfTest <>4__this; // 0x20
	private GameObject <root>5__2; // 0x28
	private Vector3 <o>5__3; // 0x30
	private int <hbLayer>5__4; // 0x3C
	private GameObject <head>5__5; // 0x40
	private SphereCollider <hs>5__6; // 0x48
	private Hitbox <hhb>5__7; // 0x50
	private GameObject <torso>5__8; // 0x58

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
		uint uVar1;
		System_String_o *format;
		bool bVar2;
		bool bVar3;
		bool ok;
		byte bVar4;
		byte bVar5;
		int iVar6;
		System_Text_StringBuilder_o *pSVar7;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_SphereCollider_o *pUVar11;
		Wardraft_Combat_Hitbox_o *pWVar12;
		UnityEngine_CapsuleCollider_o *__this_00;
		UnityEngine_Object_o *pUVar13;
		System_Object_array *args;
		Il2CppObject *pIVar14;
		long lVar15;
		System_String_o *pSVar16;
		UnityEngine_Collider_o *__this_01;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar17;
		Il2CppObject *pIVar18;
		Il2CppObject *arg2;
		undefined8 uVar19;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *pMVar20;
		UnityEngine_Vector3_StaticFields *pUVar21;
		Wardraft_Dev_HitGrazeSelfTest_o *__this_02;
		UnityEngine_Object_o *pUVar22;
		float fVar23;
		float fVar24;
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
		float fVar35;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Vector3_o from_01;
		UnityEngine_Vector3_o from_02;
		UnityEngine_Vector3_o from_03;
		UnityEngine_Vector3_o from_04;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o from_05;
		UnityEngine_Vector3_o from_06;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o from_07;
		UnityEngine_Vector3_o origin_02;
		float fStack_350;
		undefined1 auStack_34c [4];
		undefined1 auStack_348 [4];
		undefined1 auStack_344 [4];
		undefined1 auStack_340 [4];
		undefined1 auStack_33c [4];
		undefined1 auStack_338 [4];
		float fStack_334;
		undefined8 uStack_330;
		Wardraft_Dev_HitGrazeSelfTest__Test_d__16_o **ppWStack_328;
		UnityEngine_RaycastHit_o UStack_320;
		UnityEngine_Vector3_o UStack_2f0;
		UnityEngine_Vector3_o UStack_2e0;
		Wardraft_Combat_Hitbox_o *pWStack_2d0;
		undefined8 uStack_2c8;
		undefined8 uStack_2c0;
		undefined8 uStack_2b8;
		undefined8 uStack_2b0;
		undefined8 uStack_2a8;
		undefined8 uStack_2a0;
		undefined8 uStack_298;
		undefined8 uStack_290;
		undefined8 uStack_288;
		ulong uStack_280;
		UnityEngine_RaycastHit_o UStack_270;
		UnityEngine_Vector3_o UStack_240;
		Wardraft_Combat_BulletHit_o WStack_230;
		Wardraft_Combat_BulletHit_o WStack_1d0;
		Wardraft_Combat_BulletHit_o WStack_170;
		UnityEngine_RaycastHit_o UStack_110;
		UnityEngine_RaycastHit_o UStack_e0;
		Wardraft_Dev_HitGrazeSelfTest__Test_d__16_o *pWStack_a8;

		pWStack_a8 = this;
		ppWStack_328 = &pWStack_a8;
		WStack_170.graze = false;
		WStack_170.throughLimb = false;
		WStack_170._82_6_ = 0;
		WStack_1d0.graze = false;
		WStack_1d0.throughLimb = false;
		WStack_1d0._82_6_ = 0;
		WStack_230.graze = false;
		WStack_230.throughLimb = false;
		WStack_230._82_6_ = 0;
		UStack_240.z = 0.0;
		UStack_240.x = 0.0;
		UStack_240.y = 0.0;
		uStack_280 = 0;
		UStack_2e0.z = 0.0;
		UStack_2e0.x = 0.0;
		UStack_2e0.y = 0.0;
		UStack_2f0.z = 0.0;
		UStack_2f0.x = 0.0;
		UStack_2f0.y = 0.0;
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
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		WStack_170.gun = 0x0;
		WStack_170.origin.y = 0.0;
		WStack_170.origin.z = 0.0;
		WStack_170.shooterGun = 0x0;
		WStack_170.gunItemId = 0;
		WStack_170.sequence = 0;
		WStack_170._70_2_ = 0;
		WStack_170.normal.y = 0.0;
		WStack_170.normal.z = 0.0;
		WStack_170.point.z = 0.0;
		WStack_170.normal.x = 0.0;
		WStack_170.direction.z = 0.0;
		WStack_170.origin.x = 0.0;
		WStack_170.direction.x = 0.0;
		WStack_170.direction.y = 0.0;
		WStack_170.point.x = 0.0;
		WStack_170.point.y = 0.0;
		WStack_170.hitbox = 0x0;
		WStack_1d0.gun = 0x0;
		WStack_1d0.origin.y = 0.0;
		WStack_1d0.origin.z = 0.0;
		WStack_1d0.shooterGun = 0x0;
		WStack_1d0.gunItemId = 0;
		WStack_1d0.sequence = 0;
		WStack_1d0._70_2_ = 0;
		WStack_1d0.normal.y = 0.0;
		WStack_1d0.normal.z = 0.0;
		WStack_1d0.point.z = 0.0;
		WStack_1d0.normal.x = 0.0;
		WStack_1d0.direction.z = 0.0;
		WStack_1d0.origin.x = 0.0;
		WStack_1d0.direction.x = 0.0;
		WStack_1d0.direction.y = 0.0;
		WStack_1d0.point.x = 0.0;
		WStack_1d0.point.y = 0.0;
		WStack_1d0.hitbox = 0x0;
		WStack_230.gun = 0x0;
		WStack_230.origin.y = 0.0;
		WStack_230.origin.z = 0.0;
		WStack_230.shooterGun = 0x0;
		WStack_230.gunItemId = 0;
		WStack_230.sequence = 0;
		WStack_230._70_2_ = 0;
		WStack_230.normal.y = 0.0;
		WStack_230.normal.z = 0.0;
		WStack_230.point.z = 0.0;
		WStack_230.normal.x = 0.0;
		WStack_230.direction.z = 0.0;
		WStack_230.origin.x = 0.0;
		WStack_230.direction.x = 0.0;
		WStack_230.direction.y = 0.0;
		WStack_230.point.x = 0.0;
		WStack_230.point.y = 0.0;
		WStack_230.hitbox = 0x0;
		UStack_270.m_UV.y = 0.0;
		UStack_270.m_Collider = 0;
		UStack_270.m_UV.x = 0.0;
		UStack_270.m_Point.z = 0.0;
		UStack_270.m_Normal.x = 0.0;
		UStack_270.m_Point.x = 0.0;
		UStack_270.m_Point.y = 0.0;
		UStack_270.m_FaceID = 0;
		UStack_270.m_Distance = 0.0;
		UStack_270.m_Normal.y = 0.0;
		UStack_270.m_Normal.z = 0.0;
		uStack_298 = 0;
		uStack_2a0 = 0;
		uStack_288 = 0;
		uStack_290 = 0;
		uStack_2b8 = 0;
		uStack_2c0 = 0;
		uStack_2a8 = 0;
		uStack_2b0 = 0;
		uStack_2c8 = 0;
		pWStack_2d0 = 0x0;
		UStack_320.m_UV.y = 0.0;
		UStack_320.m_Collider = 0;
		UStack_320.m_UV.x = 0.0;
		UStack_320.m_Point.z = 0.0;
		UStack_320.m_Normal.x = 0.0;
		UStack_320.m_Point.x = 0.0;
		UStack_320.m_Point.y = 0.0;
		UStack_320.m_FaceID = 0;
		UStack_320.m_Distance = 0.0;
		UStack_320.m_Normal.y = 0.0;
		UStack_320.m_Normal.z = 0.0;
		uStack_330 = 0;
		__this_02 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -3;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
			}
			UnityEngine_Physics.SyncTransforms();
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar29 = Wardraft_Combat_Hitbox.BulletRadius;
			Wardraft_Combat_Hitbox.BulletRadius = 0.02;
			fVar25 = (pWStack_a8._o_5__3).x;
			fVar23 = (pWStack_a8._o_5__3).y;
			fVar27 = (pWStack_a8._o_5__3).z;
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar30 = (pUVar21.rightVector).x;
			fVar32 = (pUVar21.rightVector).y;
			fVar33 = (pUVar21.rightVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			fVar25 = fVar25 + 0.0;
			fVar27 = fVar27 + 0.0;
			fVar23 = fVar23 + 1.6;
			fVar30 = fVar25 + fVar30 * 0.13499999;
			fVar32 = fVar23 + fVar32 * 0.13499999;
			fVar33 = fVar27 + fVar33 * 0.13499999;
			origin.y = fVar32;
			origin.x = fVar30;
			origin.z = fVar33;
			bVar2 = UnityEngine_Physics.Raycast(origin,pUVar21.forwardVector,&UStack_e0,50.0, 1 << (ulong)(pWStack_a8._hbLayer_5__4 & 0x1f));
			from.y = fVar32;
			from.x = fVar30;
			from.z = fVar33;
			bVar3 = Wardraft_Combat_Hitbox.TryGraze(from,UnityEngine_Vector3.forwardVector,50.0, &UStack_110);
			if ((bVar3 & (bVar2 ^ 0xffU)) == 0) {
				ok = false;
			}
			else {
				pUVar13 =  UnityEngine_RaycastHit.get_collider(&UStack_110);
				pUVar22 = pWStack_a8._hs_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ok = UnityEngine_Object.op_Equality(pUVar13,pUVar22);
			}
			args = func_0x02600adc(object___TypeInfo,4);
			fStack_334 = (float)CONCAT31(fStack_334._1_3_,bVar2);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&fStack_334);
			args[0] = pIVar14;
			func_0x026009b8(args.m_Items,pIVar14);
			fStack_350 = (float)CONCAT31(fStack_350._1_3_,bVar3);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&fStack_350);
			args[1] = pIVar14;
			func_0x026009b8(args.m_Items + 1,pIVar14);
			pUVar13 =  UnityEngine_RaycastHit.get_collider(&UStack_110);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
			format = "1.5 cm graze of the head: exact line misses ({0}), the 2 cm bullet hits ({1}, {2}) at {3:F1} cm from the centre";
			pSVar16 = "-";
			if (bVar2) {
				pUVar13 =  UnityEngine_RaycastHit.get_collider(&UStack_110);
				pSVar16 = UnityEngine_Object.get_name(pUVar13);
			}
			args[2] = pSVar16;
			func_0x026009b8(args.m_Items + 2,pSVar16);
			UVar36 = UnityEngine_RaycastHit.get_point(&UStack_110);
			pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._head_5__5);
			UVar37 = UnityEngine_Transform.get_position(pUVar9);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar30 = UVar36.x - UVar37.x;
			fVar32 = UVar36.y - UVar37.y;
			fVar33 = UVar36.z - UVar37.z;
			fStack_334 = SQRT(fVar33 * fVar33 + fVar30 * fVar30 + fVar32 * fVar32) * 100.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_334);
			args[3] = pIVar14;
			func_0x026009b8(args.m_Items + 3,pIVar14);
			pSVar16 = System_String.Format(format,args);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,ok,pSVar16,in_x3);
			pWVar12 = 0x0;
			uStack_280 = 0;
			uStack_298 = 0;
			uStack_2a0 = 0;
			uStack_288 = 0;
			uStack_290 = 0;
			uStack_2b8 = 0;
			uStack_2c0 = 0;
			uStack_2a8 = 0;
			uStack_2b0 = 0;
			uStack_2c8 = 0;
			pWStack_2d0 = 0x0;
			if (bVar3) {
				__this_01 = UnityEngine_RaycastHit.get_collider(&UStack_110);
				pWVar12 =  UnityEngine_Component.GetComponent<object>(__this_01, Method_UnityEngine_Component_GetComponent<Hitbox>__);
			}
			pWStack_2d0 = pWVar12;
			func_0x026009b8(&pWStack_2d0);
			uStack_280 = CONCAT71(uStack_280._1_7_,1);
			func_0x05699ae0(&WStack_170,&pWStack_2d0,0x58);
			bVar4 = Wardraft_Combat_BulletHit.get_Zone(&WStack_170);
			bVar5 = Wardraft_Combat_BulletHit.get_Zone(&WStack_170);
			fStack_334 = (float)CONCAT31(fStack_334._1_3_,bVar5);
			pIVar14 = func_0x02600b74(Wardraft_Combat_HitZone_TypeInfo,&fStack_334);
			pSVar16 = System_String.Format("a graze of the head counts as a HEAD hit ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,bVar4 == 1,pSVar16,in_x3);
			uStack_280 = 0;
			uStack_298 = 0;
			uStack_2a0 = 0;
			uStack_288 = 0;
			uStack_290 = 0;
			uStack_2b8 = 0;
			uStack_2c0 = 0;
			uStack_2a8 = 0;
			uStack_2b0 = 0;
			uStack_2c8 = 0;
			pWStack_2d0 = pWStack_a8._hhb_5__7;
			func_0x026009b8(&pWStack_2d0);
			uStack_280 = uStack_280 & 0xffffffffffffff00;
			func_0x05699ae0(&WStack_1d0,&pWStack_2d0,0x58);
			bVar4 = Wardraft_Combat_BulletHit.get_Zone(&WStack_1d0);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,bVar4 == 1,"the exact line on the head = a HEAD hit",in_x3);
			uStack_280 = 0;
			uStack_298 = 0;
			uStack_2a0 = 0;
			uStack_288 = 0;
			uStack_290 = 0;
			uStack_2b8 = 0;
			uStack_2c0 = 0;
			uStack_2a8 = 0;
			uStack_2b0 = 0;
			uStack_2c8 = 0;
			pWStack_2d0 = 0x0;
			pWStack_2d0 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._torso_5__8,  Method_UnityEngine_GameObject_GetComponent<Hitbox>__);
			func_0x026009b8(&pWStack_2d0);
			uStack_280 = CONCAT71(uStack_280._1_7_,1);
			func_0x05699ae0(&WStack_230,&pWStack_2d0,0x58);
			bVar4 = Wardraft_Combat_BulletHit.get_Zone(&WStack_230);
			bVar5 = Wardraft_Combat_BulletHit.get_Zone(&WStack_230);
			fStack_350 = (float)CONCAT31(fStack_350._1_3_,bVar5);
			pIVar14 = func_0x02600b74(Wardraft_Combat_HitZone_TypeInfo,&fStack_350);
			pSVar16 = System_String.Format("a graze of the torso stays a BODY hit ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,bVar4 == 0,pSVar16,in_x3);
			pWVar17 = Wardraft_Weapons_MuzzleCheckSettings.Get();
			iVar6 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(pWVar17.worldLayers).m_Mask);
			pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._head_5__5);
			UVar36 = UnityEngine_Transform.get_position(pUVar9);
			fVar33 = UVar36.z;
			fVar32 = UVar36.y;
			fVar30 = UVar36.x;
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar24 = (pUVar21.backVector).x;
			fVar34 = (pUVar21.backVector).y;
			fVar35 = (pUVar21.backVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			from_00.x = fVar30 + fVar24 * 0.25;
			from_00.y = fVar32 + fVar34 * 0.25;
			from_00.z = fVar33 + fVar35 * 0.25;
			bVar2 = Wardraft_Combat_PlayerHitboxes.HeadOnLine(from_00,pUVar21.forwardVector,UVar36,fVar30,iVar6,&UStack_240,&UStack_2e0);
			fVar24 = UStack_240.z;
			if (bVar2) {
				fVar34 = UStack_240.x;
				fVar35 = UStack_240.y;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = ABS(SQRT((fVar24 - fVar33) * (fVar24 - fVar33) + (fVar34 - fVar30) * (fVar34 - fVar30) + (fVar35 - fVar32) * (fVar35 - fVar32)) + -0.12) < 0.001;
			}
			else {
				bVar3 = false;
			}
			fStack_350 = (float)CONCAT31(fStack_350._1_3_,bVar2);
			pIVar14 = func_0x02600b74(bool_TypeInfo,&fStack_350);
			fVar35 = UStack_240.z;
			fVar24 = UStack_240.x;
			fVar34 = UStack_240.y;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_334 = SQRT((fVar35 - fVar33) * (fVar35 - fVar33) + (fVar24 - fVar30) * (fVar24 - fVar30) + (fVar34 - fVar32) * (fVar34 - fVar32)) * 100.0;
			pIVar18 = func_0x02600b74(float_TypeInfo,&fStack_334);
			pMVar20 = 0x0;
			pSVar16 = System_String.Format("hand 25 cm in front of the face: the head behind it is hit, on its surface ({0}, {1:F1} cm from the centre)",pIVar14,pIVar18);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,bVar3,pSVar16,pMVar20);
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar24 = (pUVar21.backVector).x;
			fVar34 = (pUVar21.backVector).y;
			fVar35 = (pUVar21.backVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			from_01.x = fVar30 + fVar24 * 0.75;
			from_01.y = fVar32 + fVar34 * 0.75;
			from_01.z = fVar33 + fVar35 * 0.75;
			pMVar20 = 0x0;
			bVar2 = Wardraft_Combat_PlayerHitboxes.HeadOnLine(from_01,pUVar21.forwardVector,UVar36,fVar30,iVar6,&UStack_2e0,&UStack_2f0);
			auStack_338[0] = bVar2;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_338);
			pSVar16 = System_String.Format("a limb 75 cm in front (head 63 cm past it > 0.6 m reach): no head ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,(bool)(~bVar2 & 1),pSVar16,pMVar20);
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar34 = (pUVar21.backVector).x;
			fVar35 = (pUVar21.backVector).y;
			fVar24 = (pUVar21.backVector).z;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e6 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			fVar26 = (pUVar21.rightVector).x;
			fVar28 = (pUVar21.rightVector).y;
			fVar31 = (pUVar21.rightVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			fVar24 = fVar24 * 0.25;
			from_02.x = fVar30 + fVar34 * 0.25 + fVar26 * 0.135;
			from_02.y = fVar32 + fVar35 * 0.25 + fVar28 * 0.135;
			from_02.z = fVar33 + fVar24 + fVar31 * 0.135;
			pMVar20 = 0x0;
			bVar2 = Wardraft_Combat_PlayerHitboxes.HeadOnLine(from_02,pUVar21.forwardVector,UVar36,fVar24,iVar6,&UStack_2f0,&UStack_2e0);
			auStack_33c[0] = bVar2;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_33c);
			pSVar16 = System_String.Format("limb line 1.5 cm past the head's side: the head (bullet thickness, like a graze) ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,bVar2,pSVar16,pMVar20);
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar34 = (pUVar21.backVector).x;
			fVar35 = (pUVar21.backVector).y;
			fVar24 = (pUVar21.backVector).z;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e6 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			fVar26 = (pUVar21.rightVector).x;
			fVar28 = (pUVar21.rightVector).y;
			fVar31 = (pUVar21.rightVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			fVar24 = fVar24 * 0.25;
			from_03.x = fVar30 + fVar34 * 0.25 + fVar26 * 0.17;
			from_03.y = fVar32 + fVar35 * 0.25 + fVar28 * 0.17;
			from_03.z = fVar33 + fVar24 + fVar31 * 0.17;
			pMVar20 = 0x0;
			bVar2 = Wardraft_Combat_PlayerHitboxes.HeadOnLine(from_03,pUVar21.forwardVector,UVar36,fVar24,iVar6,&UStack_2e0,&UStack_2f0);
			auStack_340[0] = bVar2;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_340);
			pSVar16 = System_String.Format("limb line 5 cm past the head's side: no head ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,(bool)(~bVar2 & 1),pSVar16,pMVar20);
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			from_04.x = fVar30 + (pUVar21.forwardVector).x * 0.3;
			from_04.y = fVar32 + (pUVar21.forwardVector).y * 0.3;
			from_04.z = fVar33 + (pUVar21.forwardVector).z * 0.3;
			pMVar20 = 0x0;
			bVar2 = Wardraft_Combat_PlayerHitboxes.HeadOnLine(from_04,pUVar21.forwardVector,UVar36,fVar30,iVar6,&UStack_2f0,&UStack_2e0);
			auStack_344[0] = bVar2;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_344);
			pSVar16 = System_String.Format("the head BEHIND the shooter's side of the limb (line goes away from it): no head ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,(bool)(~bVar2 & 1),pSVar16,pMVar20);
			pUVar13 = UnityEngine_GameObject.CreatePrimitive(3);
			UnityEngine_Object.set_name(pUVar13,"LimbWall");
			pUVar9 = UnityEngine_GameObject.get_transform(pUVar13);
			pUVar10 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
			UnityEngine_Transform.SetParent(pUVar9,pUVar10);
			pUVar9 = UnityEngine_GameObject.get_transform(pUVar13);
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			value_01.z = fVar33 + (pUVar21.backVector).z * 0.18;
			value_01.y = fVar32 + (pUVar21.backVector).y * 0.18;
			value_01.x = fVar30 + (pUVar21.backVector).x * 0.18;
			UnityEngine_Transform.set_position(pUVar9,value_01);
			pUVar9 = UnityEngine_GameObject.get_transform(pUVar13);
			value_02.z = 0.02;
			value_02.x = 1.0;
			value_02.y = 1.0;
			UnityEngine_Transform.set_localScale(pUVar9,value_02);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar24 = (pUVar21.backVector).x;
			fVar34 = (pUVar21.backVector).y;
			fVar35 = (pUVar21.backVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			from_05.x = fVar30 + fVar24 * 0.25;
			from_05.y = fVar32 + fVar34 * 0.25;
			from_05.z = fVar33 + fVar35 * 0.25;
			pMVar20 = 0x0;
			bVar2 = Wardraft_Combat_PlayerHitboxes.HeadOnLine(from_05,pUVar21.forwardVector,UVar36,fVar30,iVar6,&UStack_2e0,&UStack_2f0);
			auStack_348[0] = bVar2;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_348);
			pSVar16 = System_String.Format("a wall between the limb and the head: no head ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,(bool)(~bVar2 & 1),pSVar16,pMVar20);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar13);
			UnityEngine_GameObject.SetActive(pUVar13,false);
			UnityEngine_Physics.SyncTransforms();
			pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar30 = (pUVar21.rightVector).x;
			fVar33 = (pUVar21.rightVector).y;
			fVar32 = (pUVar21.rightVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar36 = pUVar21.forwardVector;
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			from_06.x = fVar25 + fVar30 * 0.14999999;
			from_06.y = fVar23 + fVar33 * 0.14999999;
			from_06.z = fVar27 + fVar32 * 0.14999999;
			bVar2 = Wardraft_Combat_Hitbox.TryGraze(from_06,UVar36,50.0,&UStack_320);
			auStack_34c[0] = bVar2;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_34c);
			pSVar16 = System_String.Format("3 cm past the head: a miss ({0})",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,(bool)(~bVar2 & 1),pSVar16,pMVar20);
			origin_00.y = fVar23;
			origin_00.x = fVar25;
			origin_00.z = fVar27;
			bVar2 = UnityEngine_Physics.Raycast(origin_00,UnityEngine_Vector3.forwardVector, &UStack_e0,50.0,1 << (ulong)(pWStack_a8._hbLayer_5__4 & 0x1f));
			if (bVar2) {
				pUVar13 =  UnityEngine_RaycastHit.get_collider(&UStack_e0);
				pUVar22 = pWStack_a8._hs_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar13,pUVar22);
			}
			else {
				bVar2 = false;
			}
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,bVar2,"the exact line through the head = the head",pMVar20);
			fVar27 = (pWStack_a8._o_5__3).x;
			fVar23 = (pWStack_a8._o_5__3).y;
			fVar25 = (pWStack_a8._o_5__3).z;
			pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._head_5__5);
			value_03.z = (pWStack_a8._o_5__3).z + 10.0;
			value_03.y = (pWStack_a8._o_5__3).y + 1.6;
			value_03.x = (pWStack_a8._o_5__3).x + 3.0;
			UnityEngine_Transform.set_position(pUVar9,value_03);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			fVar23 = fVar23 + 1.6;
			fVar25 = fVar25 + 0.0;
			fVar27 = fVar27 + 3.135;
			origin_01.y = fVar23;
			origin_01.x = fVar27;
			origin_01.z = fVar25;
			bVar2 = UnityEngine_Physics.Raycast(origin_01,UnityEngine_Vector3.forwardVector, &UStack_270,50.0,~(1 << (ulong)(pWStack_a8._hbLayer_5__4 & 0x1f)));
			if (bVar2) {
				UVar36 = UnityEngine_Vector3.forwardVector;
				fVar30 = UnityEngine_RaycastHit.get_distance(&UStack_270);
				if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				from_07.y = fVar23;
				from_07.x = fVar27;
				from_07.z = fVar25;
				bVar3 = Wardraft_Combat_Hitbox.TryGraze(from_07,UVar36,fVar30,&UStack_320);
			}
			else {
				bVar3 = false;
			}
			auStack_338[0] = bVar2;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_338);
			fStack_334 = UnityEngine_RaycastHit.get_distance(&UStack_270);
			pIVar18 = func_0x02600b74(float_TypeInfo,&fStack_334);
			auStack_33c[0] = bVar3;
			arg2 = func_0x02600b74(bool_TypeInfo,auStack_33c);
			pSVar16 = System_String.Format("a wall in front: the wall stops it (wall {0} at {1:F2} m, graze behind it {2})",pIVar14,pIVar18,arg2);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,bVar2 && bVar3 == false,pSVar16,arg2);
			fVar23 = (pWStack_a8._o_5__3).x;
			fVar27 = (pWStack_a8._o_5__3).y;
			fVar25 = (pWStack_a8._o_5__3).z;
			uVar1 = pWStack_a8._hbLayer_5__4;
			UVar36 = UnityEngine_Vector3.forwardVector;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			origin_02.y = fVar27 + 1.6;
			origin_02.z = fVar25 + 0.0;
			origin_02.x = fVar23 + 4.01;
			bVar2 = UnityEngine_Physics.Raycast(origin_02,UVar36,8.0,~(1 << (ulong)(uVar1 & 0x1f)));
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,(bool)(~bVar2 & 1),"walls / props stay exact (1 cm past a wall's edge passes)",arg2);
			fVar23 = ABS(fVar29);
			if (ABS(fVar29) <= 0.02) {
				fVar23 = 0.02;
			}
			fVar27 = UnityEngine_Mathf.Epsilon * 8.0;
			fStack_350 = fVar29 * 100.0;
			fVar25 = fVar23 * 1e-06;
			if (fVar23 * 1e-06 <= fVar27) {
				fVar25 = fVar27;
			}
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_350);
			pSVar16 = System_String.Format("one bullet radius for every gun: {0:F1} cm",pIVar14);
			Wardraft_Dev_HitGrazeSelfTest.Check(__this_02,ABS(0.02 - fVar29) < fVar25,pSVar16,arg2);
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Hitbox.BulletRadius = fVar29;
			pWStack_a8._head_5__5 = 0x0;
			func_0x026009b8(&pWStack_a8._head_5__5,0);
			pWStack_a8._hs_5__6 = 0x0;
			func_0x026009b8(&pWStack_a8._hs_5__6,0);
			pWStack_a8._hhb_5__7 = 0x0;
			func_0x026009b8(&pWStack_a8._hhb_5__7,0);
			pWStack_a8._torso_5__8 = 0x0;
			func_0x026009b8(&pWStack_a8._torso_5__8,0);
			Wardraft_Dev_HitGrazeSelfTest_<Test>d__16.<>m__Finally1(pWStack_a8,method_00);
			iVar6 = __this_02.fails;
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HitGrazeSelfTest._Failures_k__BackingField = iVar6;
			pSVar7 = __this_02.r;
			pSVar16 = "ALL PASSED";
			if (__this_02.fails != 0) {
				pSVar16 = System_Int32.ToString((int)&__this_02.fails);
				pSVar16 = System_String.Concat(pSVar16," FAILED");
			}
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar16);
			pSVar7 = __this_02.r;
			pSVar16 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HitGrazeSelfTest._LastReport_k__BackingField = pSVar16;
			func_0x026009b8(Wardraft_Dev_HitGrazeSelfTest_TypeInfo.static_fields,pSVar16);
			System_IO_Directory.CreateDirectory("Logs");
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_IO_File.WriteAllText("Logs/hitgraze_selftest.txt", Wardraft_Dev_HitGrazeSelfTest._LastReport_k__BackingField);
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar16 = Wardraft_Dev_HitGrazeSelfTest._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar16);
			if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HitGrazeSelfTest_TypeInfo);
			}
			bVar2 = false;
			Wardraft_Dev_HitGrazeSelfTest._Running_k__BackingField = false;
		}
		else {
			bVar2 = false;
			if (this.__1__state == 0) {
				this.__1__state = -1;
				if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitGrazeSelfTest_TypeInfo,method);
					method = extraout_x1_00;
				}
				if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HitGrazeSelfTest_TypeInfo,method);
				}
				Wardraft_Dev_HitGrazeSelfTest._Running_k__BackingField = true;
				__this_02.fails = 0;
				pSVar7 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar7,"=== Hit graze self-test (2 cm bullet vs player hitboxes) ===\n");
				__this_02.r = pSVar7;
				func_0x026009b8(&__this_02.r,pSVar7);
				pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar8,"HitGrazeTest");
				pWStack_a8._root_5__2 = pUVar8;
				func_0x026009b8(&pWStack_a8._root_5__2,pUVar8);
				(pWStack_a8._o_5__3).z = 0.0;
				(pWStack_a8._o_5__3).x = 0.0;
				(pWStack_a8._o_5__3).y = 500.0;
				if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar6 = Wardraft_Combat_Hitbox.get_Layer();
				pWStack_a8._hbLayer_5__4 = iVar6;
				pWStack_a8.__1__state = -3;
				pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar8,"HB_head");
				pWStack_a8._head_5__5 = pUVar8;
				func_0x026009b8(&pWStack_a8._head_5__5,pUVar8);
				UnityEngine_GameObject.set_layer(pWStack_a8._head_5__5,pWStack_a8._hbLayer_5__4);
				pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._head_5__5);
				pUVar10 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
				UnityEngine_Transform.SetParent(pUVar9,pUVar10);
				pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._head_5__5);
				UVar36.z = (pWStack_a8._o_5__3).z + 10.0;
				UVar36.y = (pWStack_a8._o_5__3).y + 1.6;
				UVar36.x = (pWStack_a8._o_5__3).x + 0.0;
				UnityEngine_Transform.set_position(pUVar9,UVar36);
				pUVar11 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8._head_5__5,  Method_UnityEngine_GameObject_AddComponent<SphereCollider>__);
				pWStack_a8._hs_5__6 = pUVar11;
				func_0x026009b8();
				UnityEngine_SphereCollider.set_radius(pWStack_a8._hs_5__6,0.12);
				pWVar12 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8._head_5__5,  Method_UnityEngine_GameObject_AddComponent<Hitbox>__);
				pWStack_a8._hhb_5__7 = pWVar12;
				func_0x026009b8();
				Wardraft_Combat_Hitbox.Setup(pWStack_a8._hhb_5__7,0x0,1,0);
				pUVar8 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar8,"HB_torso");
				pWStack_a8._torso_5__8 = pUVar8;
				func_0x026009b8(&pWStack_a8._torso_5__8,pUVar8);
				UnityEngine_GameObject.set_layer(pWStack_a8._torso_5__8,pWStack_a8._hbLayer_5__4);
				pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._torso_5__8);
				pUVar10 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
				UnityEngine_Transform.SetParent(pUVar9,pUVar10);
				pUVar9 = UnityEngine_GameObject.get_transform(pWStack_a8._torso_5__8);
				UVar37.z = (pWStack_a8._o_5__3).z + 10.0;
				UVar37.y = (pWStack_a8._o_5__3).y + 1.1;
				UVar37.x = (pWStack_a8._o_5__3).x + 0.0;
				UnityEngine_Transform.set_position(pUVar9,UVar37);
				__this_00 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8._torso_5__8,  Method_UnityEngine_GameObject_AddComponent<CapsuleCollider>__);
				UnityEngine_CapsuleCollider.set_radius(__this_00,0.17);
				UnityEngine_CapsuleCollider.set_height(__this_00,0.6);
				UnityEngine_CapsuleCollider.set_direction(__this_00,1);
				pWVar12 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8._torso_5__8,  Method_UnityEngine_GameObject_AddComponent<Hitbox>__);
				Wardraft_Combat_Hitbox.Setup(pWVar12,0x0,0,1);
				pUVar13 = UnityEngine_GameObject.CreatePrimitive(3);
				UnityEngine_Object.set_name(pUVar13,"GrazeWall");
				pUVar9 = UnityEngine_GameObject.get_transform(pUVar13);
				pUVar10 = UnityEngine_GameObject.get_transform(pWStack_a8._root_5__2);
				UnityEngine_Transform.SetParent(pUVar9,pUVar10);
				pUVar9 = UnityEngine_GameObject.get_transform(pUVar13);
				value.z = (pWStack_a8._o_5__3).z + 5.0;
				value.y = (pWStack_a8._o_5__3).y + 1.6;
				value.x = (pWStack_a8._o_5__3).x + 3.0;
				UnityEngine_Transform.set_position(pUVar9,value);
				pUVar9 = UnityEngine_GameObject.get_transform(pUVar13);
				value_00.z = 0.2;
				value_00.x = 2.0;
				value_00.y = 2.0;
				UnityEngine_Transform.set_localScale(pUVar9,value_00);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				pWStack_a8.__2__current = 0x0;
				func_0x026009b8(&pWStack_a8.__2__current,0);
				bVar2 = true;
				pWStack_a8.__1__state = 1;
			}
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HitGrazeSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HitGrazeSelfTest : MonoBehaviour // TypeDefIndex: 1082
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
		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitGrazeSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HitGrazeSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitGrazeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitGrazeSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HitGrazeSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitGrazeSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitGrazeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitGrazeSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HitGrazeSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HitGrazeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HitGrazeSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HitGrazeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HitGrazeSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HitGrazeSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(HitGrazeSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HitGrazeSelfTest_<Test>d__16_TypeInfo,method);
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
		Wardraft_Dev_HitGrazeSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HitGrazeSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HitGrazeSelfTest_TypeInfo.static_fields;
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

