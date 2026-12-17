// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class AimHitSelfTest.<Moving>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 740
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AimHitSelfTest <>4__this; // 0x20
	public Random rng; // 0x28
	public Gun gun; // 0x30
	public bool pistol; // 0x38
	public bool scoped; // 0x39
	public int pellets; // 0x3C
	public string key; // 0x40
	private int <ok>5__2; // 0x48
	private Vector3 <off>5__3; // 0x4C
	private int <s>5__4; // 0x58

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
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o p;
		bool bVar2;
		ushort seed;
		System_Random_o *pSVar3;
		Wardraft_Dev_AimHitSelfTest_o *__this_00;
		Wardraft_Dev_AimHitSelfTest_c *method_00;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar6;
		System_Collections_Generic_List_RaycastHit__o *pSVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Dev_AimHitSelfTest_o *__this_01;
		Wardraft_Weapons_Gun_o *pWVar9;
		System_String_o *pSVar10;
		byte bVar11;
		float fVar12;
		double extraout_d0;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		undefined8 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		float fVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o offset;
		UnityEngine_Vector3_o UVar31;
		undefined4 uStack_15c;
		int aiStack_158 [2];
		Il2CppObject *apIStack_150 [3];
		uint uStack_138;
		float fStack_134;
		float fStack_130;
		undefined8 uStack_12c;
		System_Collections_Generic_List_Enumerator_T__o aSStack_120 [2];
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Vector3_o UStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		uint uStack_98;
		float fStack_94;
		float fStack_90;
		float fStack_8c;
		int iStack_88;
		undefined4 uStack_84;

		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		uStack_98 = 0;
		fStack_94 = 0.0;
		uStack_a0._0_4_ = 0.0;
		uStack_a0._4_4_ = 0.0;
		iStack_88 = 0;
		uStack_84 = 0;
		fStack_90 = 0.0;
		fStack_8c = 0.0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._list = 0x0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		SStack_c0._current = 0x0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (__this_01 == null) goto LAB_028a2108;
			UVar30 = Wardraft_Dev_AimHitSelfTest.AimPoint(__this_01,true,in_x2);
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar26 = (pUVar8.backVector).x;
			uVar27 = (pUVar8.backVector).y;
			fVar24 = (pUVar8.backVector).z;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e6 = '\x01';
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			pSVar3 = this.rng;
			if (pSVar3 == null) goto LAB_028a2108;
			fVar15 = (pUVar8.rightVector).z;
			uVar28 = (pUVar8.rightVector).x;
			uVar29 = (pUVar8.rightVector).y;
			uVar20 = NEON_fmov(0x41700000,4);
			__this_00 =  (*(pSVar3.klass.vtable)._8_NextDouble.methodPtr) (pSVar3,(pSVar3.klass.vtable)._8_NextDouble.method);
			fVar19 = *(float *)(&UNK_01156ad8 /* constant table: float[] {0.6, 0.1, -0.0143125, 0.9085} or int[] {1058642330, 1036831949, -1133871366, 1063818100} */ + (ulong)(this.pistol == false) * 4);
			pWVar9 = this.gun;
			fVar12 = (float)(extraout_d0 + -0.5);
			UVar31.x = UVar30.x + (float)uVar26 * (float)uVar20 + (float)uVar28 * fVar12;
			UVar31.y = UVar30.y + (float)uVar27 * (float)((ulong)uVar20 >> 0x20) + (float)uVar29 * fVar12;
			UVar31.z = UVar30.z + fVar24 * 15.0 + fVar15 * fVar12;
			Wardraft_Dev_AimHitSelfTest.Hold(__this_00,pWVar9,UVar31,UVar30,fVar19, UnityEngine_Vector2.zeroVector,0.0,this.scoped,in_x3);
			uVar23 = (this._off_5__3).x;
			uVar25 = (this._off_5__3).y;
			fVar24 = (this._off_5__3).z;
			pMVar6 = extraout_x1;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar13 = (pUVar8.rightVector).x;
			uVar16 = (pUVar8.rightVector).y;
			offset.x = (float)uVar23 + (float)uVar13 * 1.2 * 0.011111111;
			fVar12 = (float)uVar25 + (float)uVar16 * 1.2 * 0.011111111;
			offset.z = fVar24 + (pUVar8.rightVector).z * 1.2 * 0.011111111;
			(this._off_5__3).x = offset.x;
			(this._off_5__3).y = fVar12;
			(this._off_5__3).z = offset.z;
			offset.y = fVar12;
			Wardraft_Dev_AimHitSelfTest.PlaceTarget(__this_01,offset,pMVar6);
			pSVar7 = __this_01.hits;
			if (pSVar7 == null) goto LAB_028a2108;
			pSVar7._size = 0;
			pSVar7._version = pSVar7._version + 1;
			pSVar3 = this.rng;
			if (pSVar3 == null) goto LAB_028a2108;
			pWVar9 = this.gun;
			seed = (*(pSVar3.klass.vtable)._6_Next.methodPtr) (pSVar3,0,0x10000,(pSVar3.klass.vtable)._6_Next.method);
			if (pWVar9 == null) goto LAB_028a2108;
			pMVar6 = 0x0;
			Wardraft_Weapons_Gun.FireTestAimShot(pWVar9,seed,(ushort)this._s_5__4);
			if (__this_01.hits == null) goto LAB_028a2108;
			System_Collections_Generic_List<RaycastHit>.GetEnumerator(aSStack_120,__this_01.hits,  Method_System_Collections_Generic_List<RaycastHit>_GetEnumerator__);
			SStack_c0._list =  CONCAT44(aSStack_120[0]._list._4_4_,aSStack_120[0]._list._0_4_);
			SStack_c0._index = aSStack_120[0]._index;
			SStack_c0._version = aSStack_120[0]._version;
			uStack_a8 = aSStack_120[1]._list;
			SStack_c0._current = aSStack_120[0]._current;
			uStack_98 = (uint)aSStack_120[1]._current;
			fStack_94 = (float)((ulong)aSStack_120[1]._current >> 0x20);
			uStack_a0._0_4_ = (float)aSStack_120[1]._index;
			uStack_a0._4_4_ = (float)aSStack_120[1]._version;
			iStack_88 = (int)uStack_e8;
			uStack_84 = (undefined4)((ulong)uStack_e8 >> 0x20);
			fStack_90 = (float)uStack_f0;
			fStack_8c = (float)((ulong)uStack_f0 >> 0x20);
			bVar11 = 0;
			while (bVar2 = System_Collections_Generic_List_Enumerator<RaycastHit>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<RaycastHit>_MoveNext__), bVar2) {
				uStack_12c._4_4_ = iStack_88;
				uStack_12c._0_4_ = fStack_8c;
				fStack_130 = fStack_90;
				apIStack_150[1] = uStack_a8;
				apIStack_150[0] = SStack_c0._current;
				uStack_138 = uStack_98;
				fStack_134 = fStack_94;
				apIStack_150[2] = uStack_a0;
				bVar2 = Wardraft_Dev_AimHitSelfTest.OnPart(__this_01,apIStack_150,true,pMVar6);
				bVar11 = bVar11 | bVar2;
			}
			System_Collections_Generic_List_Enumerator<RaycastHit>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<RaycastHit>_Dispose__);
			if (this.pellets < 2) {
				if (bVar11 != 0) {
		LAB_028a1d2c:
					this._ok_5__2 = this._ok_5__2 + 1;
				}
			}
			else {
				if (this.gun == null) goto LAB_028a2108;
				pMVar6 = 0x0;
				Wardraft_Weapons_Gun.GetAimRay(this.gun,&UStack_d0,&UStack_e0);
				p.z = UStack_d0.z;
				p.x = UStack_d0.x;
				p.y = UStack_d0.y;
				d.z = UStack_e0.z;
				d.x = UStack_e0.x;
				d.y = UStack_e0.y;
				method_00 = Wardraft_Dev_AimHitSelfTest_TypeInfo;
				if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				UVar31 = Wardraft_Dev_AimHitSelfTest.ClosestOnLine(p,d,UVar30,method_00);
				fVar24 = UVar31.z - UVar30.z;
				fVar19 = UVar31.x - UVar30.x;
				fVar12 = UVar31.y - UVar30.y;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (bVar11 != 0 || SQRT(fVar24 * fVar24 + fVar19 * fVar19 + fVar12 * fVar12) < 0.02) goto LAB_028a1d2c;
			}
			iVar1 = this._s_5__4 + 1;
			this._s_5__4 = iVar1;
			if (99 < iVar1) {
				iVar1 = this._ok_5__2;
				args = func_0x02600adc(object___TypeInfo,5);
				if (args != null) {
					pSVar10 = this.key;
					if ((pSVar10 != null) && (lVar4 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_028a2110:
						uVar20 = func_0x02600cac();
						FUN_02600b5c(uVar20,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pSVar10;
						func_0x026009b8(args.m_Items,pSVar10);
						aSStack_120[0]._list._0_4_ = 0x3f99999a;
						pIVar5 = func_0x02600b74(float_TypeInfo,aSStack_120);
						if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028a2110;
						if (1 < (uint)args.Length) {
							args[1] = pIVar5;
							func_0x026009b8(args.m_Items + 1,pIVar5);
							aiStack_158[1] = 0x41700000;
							pIVar5 = func_0x02600b74(float_TypeInfo,aiStack_158 + 1);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028a2110;
							if (2 < (uint)args.Length) {
								args[2] = pIVar5;
								func_0x026009b8(args.m_Items + 2,pIVar5);
								aiStack_158[0] = this._ok_5__2;
								pIVar5 = func_0x02600b74(int_TypeInfo,aiStack_158);
								if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028a2110;
								if (3 < (uint)args.Length) {
									args[3] = pIVar5;
									func_0x026009b8(args.m_Items + 3,pIVar5);
									uStack_15c = 100;
									pIVar5 = func_0x02600b74(int_TypeInfo,&uStack_15c);
									if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028a2110;
									if (4 < (uint)args.Length) {
										args[4] = pIVar5;
										func_0x026009b8(args.m_Items + 4,pIVar5);
										pSVar10 = System_String.Format("{0} moving target ({1} m/s sideways, {2} m), aimed at the head as shown: {3}/{4} hits",args);
										Wardraft_Dev_AimHitSelfTest.Check(__this_01,iVar1 == 100,pSVar10,pMVar6);
										return false;
									}
								}
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
				goto LAB_028a2108;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this._ok_5__2 = 0;
			this.__1__state = -1;
			(this._off_5__3).x = -2.0;
			(this._off_5__3).y = 0.0;
			*(undefined8 *)&(this._off_5__3).z = 0;
		}
		uVar21 = (this._off_5__3).x;
		uVar22 = (this._off_5__3).y;
		fVar24 = (this._off_5__3).z;
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar14 = (pUVar8.rightVector).x;
		uVar17 = (pUVar8.rightVector).y;
		fVar19 = (pUVar8.rightVector).z;
		fVar12 = UnityEngine_Time.get_deltaTime();
		if (fVar12 <= 0.011111111) {
			fVar12 = 0.011111111;
		}
		fVar15 = (float)uVar21 + (float)uVar14 * 1.2 * fVar12;
		fVar18 = (float)uVar22 + (float)uVar17 * 1.2 * fVar12;
		uVar20 = CONCAT44(fVar18,fVar15);
		UVar30.z = fVar24 + fVar19 * 1.2 * fVar12;
		(this._off_5__3).x = fVar15;
		(this._off_5__3).y = fVar18;
		(this._off_5__3).z = UVar30.z;
		if (2.0 < fVar15) {
			uVar20 = 0xc0000000;
			(this._off_5__3).x = -2.0;
		}
		if (__this_01 != null) {
			UVar30.x = (undefined4)uVar20;
			UVar30.y = fVar18;
			Wardraft_Dev_AimHitSelfTest.PlaceTarget(__this_01,UVar30,method_01);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		LAB_028a2108:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AimHitSelfTest_<Moving>d__42_System_Collections_IEnumerator_Reset__);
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
private sealed class AimHitSelfTest.<ScopeReticle>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 741
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public AimHitSelfTest <>4__this; // 0x28
	private ScopeView <sv>5__2; // 0x30
	private Transform <eyeT>5__3; // 0x38
	private Vector3 <aim>5__4; // 0x40
	private float <worst>5__5; // 0x4C
	private float <until>5__6; // 0x50
	private int <i>5__7; // 0x54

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
		byte bVar2;
		Il2CppType *pIVar3;
		bool bVar4;
		Wardraft_Weapons_ScopeView_o *pWVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Dev_AimHitSelfTest_o *extraout_x0;
		System_Reflection_FieldInfo_o *left;
		System_Type_o *pSVar7;
		long *plVar8;
		UnityEngine_Transform_o *pUVar9;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_String_o *str1;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar12;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar13;
		Wardraft_Weapons_ScopeView_c *pWVar14;
		System_Collections_Generic_List_RaycastHit__o *pSVar15;
		Wardraft_Dev_AimHitSelfTest_o *pWVar16;
		Wardraft_Weapons_Gun_o *pWVar17;
		UnityEngine_Transform_o **ppUVar18;
		UnityEngine_Object_o *pUVar19;
		Wardraft_Weapons_ScopeView_o **ppWVar20;
		float fVar21;
		double dVar22;
		float fVar24;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;
		float fStack_104;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_RaycastHit_o UStack_d0;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;
		float fVar23;
		float fVar25;

		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		iVar1 = this.__1__state;
		pWVar16 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
			pIVar3 = Wardraft_Weapons_ScopeView_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Type_TypeInfo,method);
			}
			pSVar7 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
			if (pSVar7 == null) goto LAB_028a2b80;
			pMVar12 = (pSVar7.klass.vtable)._87_unknown.method;
			left =  (*(pSVar7.klass.vtable)._87_unknown.methodPtr)(pSVar7,"cam",0x24);
			bVar4 = System_Reflection_FieldInfo.op_Inequality(left,null);
			pUVar19 = 0x0;
			if (bVar4) {
				if (left == null) goto LAB_028a2b80;
				pUVar19 =  (*(left.klass.vtable)._25_unknown.methodPtr) (left,this._sv_5__2,(left.klass.vtable)._25_unknown.method);
				if (pUVar19 == null) {
					pUVar19 = 0x0;
				}
				else if (pUVar19.klass != UnityEngine_Camera_TypeInfo) {
					pUVar19 = 0x0;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar19,null);
			if (!bVar4) {
				if (this._sv_5__2 == null) goto LAB_028a2b80;
				if (this._sv_5__2._Active_k__BackingField != false) {
					if ((pWVar16 == null) || (pSVar15 = pWVar16.hits, pSVar15 == null)) goto LAB_028a2b80;
					pSVar15._size = 0;
					pSVar15._version = pSVar15._version + 1;
					if (this.gun == null) goto LAB_028a2b80;
					pMVar12 = 0x0;
					Wardraft_Weapons_Gun.FireTestAimShot(this.gun,1,1);
					pSVar15 = pWVar16.hits;
					if (pSVar15 == null) goto LAB_028a2b80;
					if (pSVar15._size < 1) {
						fVar21 = (this._aim_5__4).x;
						fVar29 = (this._aim_5__4).y;
						fVar28 = (this._aim_5__4).z;
					}
					else {
						System_Collections_Generic_List<RaycastHit>.get_Item(&UStack_100,pSVar15,0,  Method_System_Collections_Generic_List<RaycastHit>_get_Item__);
						UStack_d0.m_Point.y = UStack_100.m_Point.y;
						UStack_d0.m_Point.x = UStack_100.m_Point.x;
						UStack_d0.m_Point.z = UStack_100.m_Point.z;
						UStack_d0.m_Normal.x = UStack_100.m_Normal.x;
						UStack_d0.m_FaceID = UStack_100.m_FaceID;
						UStack_d0.m_Normal.y = UStack_100.m_Normal.y;
						UStack_d0.m_Normal.z = UStack_100.m_Normal.z;
						UStack_d0.m_UV.y = UStack_100.m_UV.y;
						UStack_d0.m_Collider = UStack_100.m_Collider;
						UStack_d0.m_Distance = UStack_100.m_Distance;
						UStack_d0.m_UV.x = UStack_100.m_UV.x;
						UVar31 = UnityEngine_RaycastHit.get_point(&UStack_d0);
						fVar28 = UVar31.z;
						fVar29 = UVar31.y;
						fVar21 = UVar31.x;
					}
					if (pUVar19 == null) goto LAB_028a2b80;
					fVar30 = this._worst_5__5;
					pUVar6 = UnityEngine_Component.get_transform(pUVar19);
					if (pUVar6 == null) goto LAB_028a2b80;
					UVar31 = UnityEngine_Transform.get_forward(pUVar6);
					fVar24 = UVar31.z;
					fVar25 = UVar31.y;
					fVar23 = UVar31.x;
					pUVar6 = UnityEngine_Component.get_transform(pUVar19);
					if (pUVar6 == null) goto LAB_028a2b80;
					UVar31 = UnityEngine_Transform.get_position(pUVar6);
					fVar21 = fVar21 - UVar31.x;
					fVar29 = fVar29 - UVar31.y;
					fVar28 = fVar28 - UVar31.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar26 = SQRT((fVar24 * fVar24 + fVar23 * fVar23 + fVar25 * fVar25) * (fVar28 * fVar28 + fVar21 * fVar21 + fVar29 * fVar29));
					fVar27 = 0.0;
					if (1e-15 <= fVar26) {
						fVar26 = (fVar24 * fVar28 + fVar23 * fVar21 + fVar25 * fVar29) / fVar26;
						if (fVar26 < -1.0) {
							fVar26 = -1.0;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar22 = (double)FUN_05699c10((double)fVar26);
						fVar27 = (float)dVar22 * 57.29578;
					}
					if (fVar30 <= fVar27) {
						fVar30 = fVar27;
					}
					this._worst_5__5 = fVar30;
				}
			}
			iVar1 = this._i_5__7 + 1;
			this._i_5__7 = iVar1;
			if (5 < iVar1) {
				if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppUVar18 = &Wardraft_Weapons_ScopeView.TestEye;
				*ppUVar18 = 0x0;
				func_0x026009b8(ppUVar18,0);
				if (this._eyeT_5__3 != null) {
					pUVar19 =  UnityEngine_Component.get_gameObject(this._eyeT_5__3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pUVar19);
					fVar29 = this._worst_5__5;
					UStack_100.m_Point.x = fVar29;
					pIVar10 = func_0x02600b74(float_TypeInfo,&UStack_100);
					pSVar11 = System_String.Format("Osprey scope at 100 m: reticle (scope camera centre) vs the shot's impact {0:F4} deg ",pIVar10);
					fVar21 = this._worst_5__5;
					if (fVar21 <= 0.0) {
						fVar21 = 0.0;
					}
					fStack_104 = (float)func_0x05699b60(fVar21 * 0.017453292);
					fStack_104 = fStack_104 * 100000.0;
					pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_104);
					str1 = System_String.Format("(= {0:F1} mm at 100 m)",pIVar10);
					pSVar11 = System_String.Concat(pSVar11,str1);
					if (pWVar16 != null) {
						Wardraft_Dev_AimHitSelfTest.Check(pWVar16,0.0 <= fVar29 && fVar29 < 0.01,pSVar11,pMVar12);
						return false;
					}
				}
				goto LAB_028a2b80;
			}
			goto LAB_028a2a08;
		}
		if (iVar1 == 1) {
			this.__1__state = -1;
			if (this.gun == null) goto LAB_028a2b80;
			Wardraft_Weapons_Gun.GetAimRay(this.gun,&UStack_90,&UStack_a0);
			pWVar5 = this._sv_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (!bVar4) goto LAB_028a27ac;
			pWVar5 = this._sv_5__2;
			if (pWVar5 == null) goto LAB_028a2b80;
			if ((pWVar5._Active_k__BackingField == false) || (pWVar5._AimWeight_k__BackingField < 1.0)) goto LAB_028a27ac;
		}
		else {
			if (iVar1 != 0) {
				return false;
			}
			this.__1__state = -1;
			if (this.gun == null) goto LAB_028a2b80;
			pWVar5 =  UnityEngine_Component.GetComponentInChildren<object>(this.gun,true,  Method_UnityEngine_Component_GetComponentInChildren<ScopeView>__);
			ppWVar20 = &this._sv_5__2;
			*ppWVar20 = pWVar5;
			func_0x026009b8(ppWVar20,pWVar5);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			pMVar12 = 0x0;
			UnityEngine_GameObject.ctor(__this_00,"__ScopeEye");
			if (__this_00 == null) goto LAB_028a2b80;
			pUVar6 = UnityEngine_GameObject.get_transform(__this_00);
			ppUVar18 = &this._eyeT_5__3;
			*ppUVar18 = pUVar6;
			func_0x026009b8(ppUVar18,pUVar6);
			if (pWVar16 == null) goto LAB_028a2b80;
			UVar31 = Wardraft_Dev_AimHitSelfTest.AimPoint(pWVar16,true,pMVar12);
			fVar25 = UVar31.z;
			fVar23 = UVar31.y;
			fVar30 = UVar31.x;
			(this._aim_5__4).x = fVar30;
			(this._aim_5__4).y = fVar23;
			(this._aim_5__4).z = fVar25;
			pWVar16 = extraout_x0;
			fVar21 = fVar30;
			fVar29 = fVar23;
			fVar28 = fVar25;
			if (cRam0000000005e09255 == '\0') {
				pWVar16 = func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09255 = '\x01';
				fVar21 = (this._aim_5__4).x;
				fVar29 = (this._aim_5__4).y;
				fVar28 = (this._aim_5__4).z;
			}
			pWVar17 = this.gun;
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar24 = (pUVar13.backVector).x;
			fVar26 = (pUVar13.backVector).y;
			fVar27 = (pUVar13.backVector).z;
			UVar31.y = fVar23 + fVar26 * 100.0;
			UVar31.x = fVar30 + fVar24 * 100.0;
			UVar31.z = fVar25 + fVar27 * 100.0;
			UVar32.y = fVar29;
			UVar32.x = fVar21;
			UVar32.z = fVar28;
			Wardraft_Dev_AimHitSelfTest.Hold(pWVar16,pWVar17,UVar31,UVar32,0.1, UnityEngine_Vector2.zeroVector,0.0,true,in_x3);
			pIVar3 = Wardraft_Weapons_ScopeView_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
			if (pSVar7 == null) goto LAB_028a2b80;
			plVar8 = (long *)(*(pSVar7.klass.vtable)._87_unknown.methodPtr) (pSVar7,"eyepiece",0x34, (pSVar7.klass.vtable)._87_unknown.method);
			if ((plVar8 == (long *)0x0) || (pWVar17 =  (**(code **)(*plVar8 + 0x2c8))(plVar8,*ppWVar20,*(undefined8 *)(*plVar8 + 0x2d0)), pWVar17 == null)) {
		LAB_028a267c:
				pWVar5 = *ppWVar20;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar5,null);
				if (bVar4) {
					pWVar17 = *ppWVar20;
				}
				else {
					pWVar17 = this.gun;
				}
				if (pWVar17 == null) goto LAB_028a2b80;
		LAB_028a26c0:
				pUVar6 = UnityEngine_Component.get_transform(pWVar17);
			}
			else {
				pWVar14 = pWVar17.klass;
				bVar2 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
				if ((bVar2 <= (pWVar14._2).naturalAligment) && ((pWVar14._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_Component_TypeInfo)) goto LAB_028a26c0;
				if (pWVar14 != UnityEngine_GameObject_TypeInfo) goto LAB_028a267c;
				pUVar6 = UnityEngine_GameObject.get_transform(pWVar17);
			}
			if ((this.gun == null) || (pUVar9 = UnityEngine_Component.get_transform(this.gun), pUVar9 == null)) {
		LAB_028a2b80:
				ThrowNullReferenceException();
			}
			UVar31 = UnityEngine_Transform.get_forward(pUVar9);
			if (pUVar6 == null) goto LAB_028a2b80;
			pUVar9 = *ppUVar18;
			UVar32 = UnityEngine_Transform.get_position(pUVar6);
			if (pUVar9 == null) goto LAB_028a2b80;
			value.z = UVar32.z - UVar31.z * 0.06;
			value.y = UVar32.y - UVar31.y * 0.06;
			value.x = UVar32.x - UVar31.x * 0.06;
			UnityEngine_Transform.set_position(pUVar9,value);
			pUVar6 = *ppUVar18;
			value_00 = UnityEngine_Quaternion.LookRotation(UVar31);
			if (pUVar6 == null) goto LAB_028a2b80;
			UnityEngine_Transform.set_rotation(pUVar6,value_00);
			pUVar6 = *ppUVar18;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar18 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar18 = pUVar6;
			func_0x026009b8(ppUVar18,pUVar6);
			this._worst_5__5 = -1.0;
			fVar21 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__6 = fVar21 + 2.0;
		LAB_028a27ac:
			fVar21 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar21 < this._until_5__6) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		this._i_5__7 = 0;
		LAB_028a2a08:
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		this.__1__state = 2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AimHitSelfTest_<ScopeReticle>d__41_System_Collections_IEnumerator_Reset__);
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
private sealed class AimHitSelfTest.<Test>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 742
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AimHitSelfTest <>4__this; // 0x20
	private ItemPrefabLibrary <lib>5__2; // 0x28
	private Random <rng>5__3; // 0x30
	private string[] <>7__wrap3; // 0x38
	private int <>7__wrap4; // 0x40
	private string <key>5__6; // 0x48
	private GameObject <gunGo>5__7; // 0x50
	private Gun <gun>5__8; // 0x58
	private bool <scoped>5__9; // 0x60
	private bool <pistol>5__10; // 0x61
	private int <pellets>5__11; // 0x64
	private StringBuilder <line>5__12; // 0x68
	private float[] <>7__wrap12; // 0x70
	private int <>7__wrap13; // 0x78
	private float <range>5__15; // 0x7C
	private bool[] <>7__wrap15; // 0x80
	private int <>7__wrap16; // 0x88
	private bool <head>5__18; // 0x8C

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
		Wardraft_Weapons_Gun_o **gun;
		uint uVar1;
		Wardraft_Weapons_SightEye_c *pWVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar4;
		System_Random_o *__this_00;
		Wardraft_Dev_AimHitSelfTest_o *__this_01;
		UnityEngine_GameObject_o *pUVar5;
		System_String_array **ppSVar6;
		System_Delegate_o *pSVar7;
		long lVar8;
		UnityEngine_Transform_o **ppUVar9;
		UnityEngine_Transform_o *pUVar10;
		Il2CppObject *arg0;
		System_String_o *pSVar11;
		System_String_o *value;
		System_Boolean_array *pSVar12;
		System_Boolean_array **ppSVar13;
		System_Collections_IEnumerator_o *pSVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar15;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *in_x4;
		System_Random_o *in_x7;
		uint uVar16;
		int iVar17;
		Wardraft_Weapons_GunData_o *pWVar18;
		System_String_array *pSVar19;
		Wardraft_Weapons_SightEye_StaticFields *pWVar20;
		System_Single_array *pSVar21;
		Wardraft_Dev_AimHitSelfTest_o *__this_02;
		System_Action_Bullet__RaycastHit__o *pSVar22;
		UnityEngine_Object_o *pUVar23;
		System_Text_StringBuilder_o *pSVar24;
		System_String_o **ppSVar25;
		System_Action_Bullet__RaycastHit__o **ppSVar26;
		System_Text_StringBuilder_o *__this_03;
		System_Action_Bullet__RaycastHit__c *pSVar27;
		Wardraft_Weapons_Gun_o *pWVar28;
		MethodInfo *in_stack_ffffffffffffffb0;
		int iStack_34;

		if (10 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_AimHitSelfTest._Running_k__BackingField = true;
			if (__this_02 != null) {
				__this_02.failures = 0;
				pSVar24 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar24,"=== Aim = impact self-test (2 players, every gun, through the sights) ===\n");
				__this_02.report = pSVar24;
				func_0x026009b8(&__this_02.report,pSVar24);
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar22 = Wardraft_Weapons_Bullet.DevResolvedHit;
				pSVar7 = func_0x02600c80(System_Action<Bullet,_RaycastHit>_TypeInfo);
				FUN_0443d7d4(pSVar7,__this_02,Method_Wardraft_Dev_AimHitSelfTest_OnResolved__,0);
				pSVar7 = System_Delegate.Combine(pSVar22,pSVar7);
				pSVar27 = System_Action<Bullet,_RaycastHit>_TypeInfo;
				if (pSVar7 == null) {
					lVar8 = 0;
					ppSVar26 = &Wardraft_Weapons_Bullet.DevResolvedHit;
					*ppSVar26 = 0x0;
				}
				else {
					pSVar22 =  func_0x02600b70(pSVar7,System_Action<Bullet,_RaycastHit>_TypeInfo);
					if (pSVar22 == null) {
		code_r0x028a3230:
						ThrowInvalidCastException(pSVar7,pSVar27);
					}
					ppSVar26 = &Wardraft_Weapons_Bullet.DevResolvedHit;
					*ppSVar26 = pSVar22;
					pSVar27 = System_Action<Bullet,_RaycastHit>_TypeInfo;
					lVar8 = func_0x02600b70(pSVar7,System_Action<Bullet,_RaycastHit>_TypeInfo);
					if (lVar8 == 0) {
						ThrowInvalidCastException(pSVar7,pSVar27);
					}
				}
				func_0x026009b8(ppSVar26,lVar8);
				Wardraft_Dev_AimHitSelfTest.BuildTarget(__this_02,method_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 2;
			goto code_r0x028a3240;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 3;
			goto code_r0x028a3240;
		case 3:
			this.__1__state = -1;
			if (__this_02 != null) {
				Wardraft_Dev_AimHitSelfTest.MeasureAimPoints(__this_02,method);
				pWVar4 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
				this._lib_5__2 = pWVar4;
				func_0x026009b8();
				__this_00 = func_0x02600c80(System_Random_TypeInfo);
				System_Random.ctor(__this_00,0x1092);
				this._rng_5__3 = __this_00;
				func_0x026009b8(&this._rng_5__3,__this_00);
				if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.__7__wrap3 = Wardraft_Dev_AimHitSelfTest.Keys;
				func_0x026009b8(&this.__7__wrap3);
				uVar16 = 0;
				this.__7__wrap4 = 0;
				while( true ) {
					ppSVar6 = &this.__7__wrap3;
					pSVar19 = *ppSVar6;
					if (pSVar19 == null) break;
					uVar1 = (uint)pSVar19.Length;
					if ((int)uVar1 <= (int)uVar16) {
						*ppSVar6 = 0x0;
						func_0x026009b8(ppSVar6,0);
						if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar22 = Wardraft_Weapons_Bullet.DevResolvedHit;
						pSVar7 = func_0x02600c80(System_Action<Bullet,_RaycastHit>_TypeInfo);
						FUN_0443d7d4(pSVar7,__this_02,Method_Wardraft_Dev_AimHitSelfTest_OnResolved__,0);
						pSVar7 = System_Delegate.Remove(pSVar22,pSVar7);
						pSVar27 = System_Action<Bullet,_RaycastHit>_TypeInfo;
						if (pSVar7 == null) {
							lVar8 = 0;
							ppSVar26 = &Wardraft_Weapons_Bullet.DevResolvedHit;
							*ppSVar26 = 0x0;
						}
						else {
							pSVar22 =  func_0x02600b70(pSVar7,System_Action<Bullet,_RaycastHit>_TypeInfo);
							if (pSVar22 == null) {
								ThrowInvalidCastException(pSVar7,pSVar27);
							}
							ppSVar26 = &Wardraft_Weapons_Bullet.DevResolvedHit;
							*ppSVar26 = pSVar22;
							pSVar27 = System_Action<Bullet,_RaycastHit>_TypeInfo;
							lVar8 = func_0x02600b70(pSVar7,System_Action<Bullet,_RaycastHit>_TypeInfo);
							if (lVar8 == 0) goto code_r0x028a3230;
						}
						func_0x026009b8(ppSVar26,lVar8);
						pWVar2 = Wardraft_Weapons_SightEye_TypeInfo;
						pWVar20 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
						(pWVar20.TestRight).hasValue = false;
						*(undefined3 *)&(pWVar20.TestRight).field_0x1 = 0;
						(pWVar20.TestRight).value.x = 0.0;
						(pWVar20.TestRight).value.y = 0.0;
						(pWVar20.TestRight).value.z = 0.0;
						pWVar20 = pWVar2.static_fields;
						(pWVar20.TestLeft).hasValue = false;
						*(undefined3 *)&(pWVar20.TestLeft).field_0x1 = 0;
						(pWVar20.TestLeft).value.x = 0.0;
						(pWVar20.TestLeft).value.y = 0.0;
						(pWVar20.TestLeft).value.z = 0.0;
						if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppUVar9 = &Wardraft_Weapons_ScopeView.TestEye;
						*ppUVar9 = 0x0;
						func_0x026009b8(ppUVar9,0);
						if (__this_02 == null) break;
						pUVar23 = __this_02.targetModel;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar23,null);
						if (bVar3) {
							if ((__this_02.targetModel == null) || (pUVar10 = UnityEngine_GameObject.get_transform(__this_02.targetModel), pUVar10 == null)) break;
							pUVar10 = UnityEngine_Transform.get_parent(pUVar10);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
							pUVar23 = __this_02.targetModel;
							if (bVar3) {
								if (((pUVar23 == null) || (pUVar10 = UnityEngine_GameObject.get_transform(pUVar23), pUVar10 == null)) || (pUVar10 = UnityEngine_Transform.get_parent(pUVar10), pUVar10 == null)) break;
								pUVar23 =  UnityEngine_Component.get_gameObject(pUVar10);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar23);
						}
						iVar17 = __this_02.failures;
						if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_AimHitSelfTest._Failures_k__BackingField = iVar17;
						pSVar24 = __this_02.report;
						pSVar11 = "ALL PASSED";
						if (__this_02.failures != 0) {
							iStack_34 = __this_02.failures;
							arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
							pSVar11 = System_String.Format("{0} FAILED",arg0);
						}
						if (pSVar24 != null) {
							System_Text_StringBuilder.AppendLine(pSVar24,pSVar11);
							pSVar24 = __this_02.report;
							if (pSVar24 != null) {
								pSVar11 =  (*(pSVar24.klass.vtable)._3_ToString.methodPtr) (pSVar24,(pSVar24.klass.vtable)._3_ToString.method);
								if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_AimHitSelfTest_TypeInfo);
								}
								if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_AimHitSelfTest._LastReport_k__BackingField = pSVar11;
								func_0x026009b8(Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields,pSVar11);
								if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar11 = Wardraft_Dev_AimHitSelfTest. _LastReport_k__BackingField;
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar11);
								System_IO_Directory.CreateDirectory("Logs");
								if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								System_IO_File.WriteAllText("Logs/aimhit_selftest.txt", Wardraft_Dev_AimHitSelfTest. _LastReport_k__BackingField);
								if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_AimHitSelfTest._Running_k__BackingField = false;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(__this_02);
								return false;
							}
						}
						break;
					}
					if (uVar1 <= uVar16) goto code_r0x028a3bec;
					ppSVar25 = &this._key_5__6;
					*ppSVar25 = pSVar19[(int)uVar16];
					__this_01 = func_0x026009b8(ppSVar25);
					if (__this_02 == null) break;
					gun = &this._gun_5__8;
					pMVar15 = gun;
					pUVar5 = Wardraft_Dev_AimHitSelfTest.MakeGun(__this_01,this._lib_5__2,this._key_5__6,gun,in_x4);
					this._gunGo_5__7 = pUVar5;
					func_0x026009b8(&this._gunGo_5__7,pUVar5);
					pWVar28 = this._gun_5__8;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar28,null);
					if (!bVar3) {
						if (*gun == null) break;
						pUVar23 =  UnityEngine_Component.GetComponentInChildren<object>(*gun,true,  Method_UnityEngine_Component_GetComponentInChildren<ScopeView>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar23,null);
						this._scoped_5__9 = bVar3;
						bVar3 = System_String.op_Equality(this._key_5__6,"Glock");
						if (bVar3) {
							bVar3 = true;
						}
						else {
							bVar3 = System_String.op_Equality(*ppSVar25,"TEC9");
							if (bVar3) {
								bVar3 = true;
							}
							else {
								bVar3 = System_String.op_Equality(*ppSVar25,"StoatA2");
								if (bVar3) {
									bVar3 = true;
								}
								else {
									bVar3 = System_String.op_Equality(*ppSVar25,"Badger");
								}
							}
							if (this == null) break;
						}
						this._pistol_5__10 = bVar3;
						if ((this._gun_5__8 != null) && (pWVar18 = this._gun_5__8.data, pWVar18 != null)) {
							iVar17 = pWVar18.pelletsPerShot;
							if (iVar17 < 2) {
								iVar17 = 1;
							}
							this._pellets_5__11 = iVar17;
							value = System_String.Format("{0,-9}",this._key_5__6);
							pSVar24 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
							pSVar11 = 0x0;
							System_Text_StringBuilder.ctor(pSVar24,value);
							this._line_5__12 = pSVar24;
							func_0x026009b8(&this._line_5__12,pSVar24);
							if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							this.__7__wrap12 = Wardraft_Dev_AimHitSelfTest.Ranges;
							func_0x026009b8(&this.__7__wrap12);
							uVar16 = 0;
							this.__7__wrap13 = 0;
							goto code_r0x028a39f0;
						}
						break;
					}
					pSVar11 = System_String.Concat(*ppSVar25,": gun missing");
					Wardraft_Dev_AimHitSelfTest.Check(__this_02,false,pSVar11,pMVar15);
		code_r0x028a32e4:
					uVar16 = this.__7__wrap4 + 1;
					this.__7__wrap4 = uVar16;
				}
			}
			break;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 5;
			goto code_r0x028a3240;
		case 5:
			this.__1__state = -1;
			if (__this_02 != null) {
				in_x7 = this._rng_5__3;
				pSVar11 = this._key_5__6;
				Wardraft_Dev_AimHitSelfTest.Evaluate(__this_02,this._gun_5__8,pSVar11,this._range_5__15,this._head_5__18, this._scoped_5__9,this._pistol_5__10,this._pellets_5__11,in_x7,false, this._line_5__12,in_stack_ffffffffffffffb0);
				uVar16 = this.__7__wrap16 + 1;
				this.__7__wrap16 = uVar16;
				pMVar15 = extraout_x1_01;
				goto code_r0x028a39c0;
			}
			break;
		case 6:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 7;
			goto code_r0x028a3240;
		case 7:
			this.__1__state = -1;
			pWVar28 = this._gun_5__8;
			pSVar11 = System_String.Concat(this._key_5__6," SCOPE");
			if (__this_02 != null) {
				Wardraft_Dev_AimHitSelfTest.Evaluate(__this_02,pWVar28,pSVar11,100.0,this._head_5__18,true,false, this._pellets_5__11,this._rng_5__3,false,this._line_5__12, in_stack_ffffffffffffffb0);
				uVar16 = this.__7__wrap13 + 1;
				this.__7__wrap13 = uVar16;
				pMVar15 = extraout_x1_00;
		code_r0x028a3a60:
				ppSVar13 = &this.__7__wrap15;
				pSVar12 = *ppSVar13;
				if (pSVar12 != null) {
					uVar1 = (uint)pSVar12.Length;
					if ((int)uVar16 < (int)uVar1) {
						if (uVar1 <= uVar16) {
		code_r0x028a3bec:
							ThrowIndexOutOfRangeException();
						}
						this._head_5__18 = pSVar12[(int)uVar16];
						if (__this_02 != null) {
							Wardraft_Dev_AimHitSelfTest.PlaceTarget(__this_02,UnityEngine_Vector3.zeroVector,pMVar15);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar17 = 6;
							goto code_r0x028a3240;
						}
					}
					else {
						*ppSVar13 = 0x0;
						func_0x026009b8(ppSVar13,0);
						if (__this_02 != null) {
							pSVar14 = Wardraft_Dev_AimHitSelfTest.ScopeReticle(__this_02,this._gun_5__8,pSVar11);
							this.__2__current = pSVar14;
							func_0x026009b8(&this.__2__current,pSVar14);
							iVar17 = 8;
							goto code_r0x028a3240;
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
		code_r0x028a3ae4:
			if ((__this_02 != null) && (pSVar24 = this._line_5__12, pSVar24 != null)) {
				__this_03 = __this_02.report;
				pSVar11 =  (*(pSVar24.klass.vtable)._3_ToString.methodPtr) (pSVar24,(pSVar24.klass.vtable)._3_ToString.method);
				if (__this_03 != null) {
					System_Text_StringBuilder.AppendLine(__this_03,pSVar11);
					pSVar14 = Wardraft_Dev_AimHitSelfTest.Moving(__this_02,this._gun_5__8,this._key_5__6,this._scoped_5__9, this._pistol_5__10,this._pellets_5__11,this._rng_5__3, in_x7);
					this.__2__current = pSVar14;
					func_0x026009b8(&this.__2__current,pSVar14);
					iVar17 = 9;
					goto code_r0x028a3240;
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			pUVar23 = this._gunGo_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar23);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 10;
		code_r0x028a3240:
			this.__1__state = iVar17;
			return true;
		case 10:
			this.__1__state = -1;
			this._gunGo_5__7 = 0x0;
			func_0x026009b8(&this._gunGo_5__7,0);
			this._gun_5__8 = 0x0;
			func_0x026009b8(&this._gun_5__8,0);
			this._line_5__12 = 0x0;
			func_0x026009b8(&this._line_5__12,0);
			this._key_5__6 = 0x0;
			func_0x026009b8(&this._key_5__6,0);
			goto code_r0x028a32e4;
		}
		code_r0x028a3970:
		ThrowNullReferenceException();
		code_r0x028a39f0:
		pSVar21 = this.__7__wrap12;
		if (pSVar21 == null) goto code_r0x028a3970;
		uVar1 = (uint)pSVar21.Length;
		if ((int)uVar1 <= (int)uVar16) {
			this.__7__wrap12 = 0x0;
			func_0x026009b8(&this.__7__wrap12,0);
			if (this._scoped_5__9 == false) goto code_r0x028a3ae4;
			pSVar12 = func_0x02600adc(bool___TypeInfo,2);
			if (pSVar12 != null) {
				if ((int)pSVar12.Length == 0) goto code_r0x028a3bec;
				pSVar12[0] = true;
				this.__7__wrap15 = pSVar12;
				func_0x026009b8(&this.__7__wrap15);
				uVar16 = 0;
				this.__7__wrap13 = 0;
				pMVar15 = extraout_x1_03;
				goto code_r0x028a3a60;
			}
			goto code_r0x028a3970;
		}
		if (uVar1 <= uVar16) goto code_r0x028a3bec;
		this._range_5__15 = pSVar21[(int)uVar16];
		pSVar12 = func_0x02600adc(bool___TypeInfo,2);
		if (pSVar12 == null) goto code_r0x028a3970;
		if ((int)pSVar12.Length == 0) goto code_r0x028a3bec;
		pSVar12[0] = true;
		this.__7__wrap15 = pSVar12;
		func_0x026009b8(&this.__7__wrap15);
		uVar16 = 0;
		this.__7__wrap16 = 0;
		pMVar15 = extraout_x1_02;
		code_r0x028a39c0:
		pSVar12 = this.__7__wrap15;
		if (pSVar12 == null) goto code_r0x028a3970;
		uVar1 = (uint)pSVar12.Length;
		if ((int)uVar16 < (int)uVar1) {
			if (uVar1 <= uVar16) goto code_r0x028a3bec;
			this._head_5__18 = pSVar12[(int)uVar16];
			if (__this_02 != null) {
				Wardraft_Dev_AimHitSelfTest.PlaceTarget(__this_02,UnityEngine_Vector3.zeroVector,pMVar15);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar17 = 4;
				goto code_r0x028a3240;
			}
			goto code_r0x028a3970;
		}
		this.__7__wrap15 = 0x0;
		func_0x026009b8(&this.__7__wrap15,0);
		uVar16 = this.__7__wrap13 + 1;
		this.__7__wrap13 = uVar16;
		goto code_r0x028a39f0;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AimHitSelfTest_<Test>d__30_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class AimHitSelfTest : MonoBehaviour // TypeDefIndex: 743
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
	private const int Shots = 100;
	private static readonly Vector3 Base; // 0x20
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly List<RaycastHit> hits; // 0x30
	private GameObject targetModel; // 0x38
	private Transform tHead; // 0x40
	private Transform tLeft; // 0x48
	private Transform tRight; // 0x50
	private PlayerModelRig rig; // 0x58
	private Vector3 headLocal; // 0x60
	private Vector3 chestLocal; // 0x6C

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AimHitSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_AimHitSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AimHitSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AimHitSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AimHitSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AimHitSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AimHitSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AimHitSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AimHitSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AimHitSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void OnResolved(Bullet b, RaycastHit h)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_RaycastHit__o *__this_00;
		Wardraft_Weapons_Bullet_o *extraout_x1;
		UnityEngine_RaycastHit_array *pUVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fStack_94;
		float fStack_90;
		uint uStack_68;
		UnityEngine_RaycastHit_o UStack_50;

		pMVar2 = Method_System_Collections_Generic_List<RaycastHit>_Add__;
		UStack_50._36_8_ = *(undefined8 *)&(h.m_UV).y;
		uVar4 = (h.m_UV).x;
		UStack_50._8_8_ = *(undefined8 *)&(h.m_Point).z;
		UStack_50.m_Point.x = (h.m_Point).x;
		UStack_50.m_Point.y = (h.m_Point).y;
		uVar5 = h.m_FaceID;
		uVar6 = h.m_Distance;
		UStack_50.m_Normal.y = (h.m_Normal).y;
		UStack_50.m_Normal.z = (h.m_Normal).z;
		__this_00 = this.hits;
		if (__this_00 != null) {
			pUVar3 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pUVar3 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pUVar3.Length) {
					__this_00._size = uVar1 + 1;
					*(undefined8 *)&pUVar3[(int)uVar1].m_UV.y = UStack_50._36_8_;
					pUVar3[(int)uVar1].m_Distance = (float)uVar6;
					pUVar3[(int)uVar1].m_UV.x = (float)uVar4;
					*(undefined8 *)&pUVar3[(int)uVar1].m_Point.z = UStack_50._8_8_;
					pUVar3[(int)uVar1].m_Point.x = UStack_50.m_Point.x;
					pUVar3[(int)uVar1].m_Point.y = UStack_50.m_Point.y;
					pUVar3[(int)uVar1].m_FaceID = uVar5;
					pUVar3[(int)uVar1].m_Distance = (float)uVar6;
					pUVar3[(int)uVar1].m_Normal.y = UStack_50.m_Normal.y;
					pUVar3[(int)uVar1].m_Normal.z = UStack_50.m_Normal.z;
				}
				else {
					UStack_50.m_FaceID = uVar5;
					UStack_50.m_Distance = (float)uVar6;
					UStack_50.m_UV.x = (float)uVar4;
					System_Collections_Generic_List<RaycastHit>.AddWithResize(__this_00,&UStack_50, *(MethodInfo_3570AA0 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException(__this_00,b);
	}

	public static void Begin()
	{
		UnityEngine_GameObject_o *this;
		Wardraft_Dev_AimHitSelfTest_o *__this_00;
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"__AimHitSelfTest");
		method_00 = extraout_x1;
		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_03;
		}
		if (Wardraft_Dev_AimHitSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_AimHitSelfTest.Test(__this_00,method_00);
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
			uVar2 = (*pcRam0000000005e1aed0)(__this_00);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(__this_00,pSVar1);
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

		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_AimHitSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_AimHitSelfTest.Test(this,method);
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
		Wardraft_Dev_AimHitSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AimHitSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AimHitSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(AimHitSelfTest.<Test>d__30))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AimHitSelfTest_<Test>d__30_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void BuildTarget()
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		System_Collections_Generic_HashSet_object__o *__this_02;
		System_Type_o *pSVar6;
		System_Object_array *pSVar7;
		Wardraft_Player_PlayerModelRig_o *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar9;
		ulong uVar10;
		UnityEngine_GameObject_o **ppUVar11;
		Wardraft_Player_PlayerModelRig_o **ppWVar12;
		UnityEngine_Transform_o **ppUVar13;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o **ppUVar14;
		int iVar15;
		UnityEngine_Transform_o **ppUVar16;

		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,"__AimHitTarget");
		__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_01,"holder");
		if (__this_01 != null) {
			UnityEngine_GameObject.SetActive(__this_01,false);
			pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
			if ((((__this_00 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(__this_00), pUVar4 != null)) && (UnityEngine_Transform.SetParent(pUVar4,pUVar5,false), pUVar3 != null)) && ((pUVar4 = UnityEngine_GameObject.get_transform(pUVar3), pUVar4 != 0x0 && (pUVar4 = UnityEngine_Transform.Find(pUVar4,"PlayerModel"), pUVar4 != null)))) {
				pUVar3 = UnityEngine_Component.get_gameObject(pUVar4);
				pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pUVar3 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar4, Method_UnityEngine_Object_Instantiate<GameObject>__);
				ppUVar11 = &this.targetModel;
				*ppUVar11 = pUVar3;
				func_0x026009b8(ppUVar11,pUVar3);
				__this_02 =  func_0x02600c80(System_Collections_Generic_HashSet<Type>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(__this_02, Method_System_Collections_Generic_HashSet<Type>__ctor__);
				handle = Wardraft_Player_PlayerModelRig_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if (__this_02 != null) {
					System_Collections_Generic_HashSet<object>.Add(__this_02,pSVar6, Method_System_Collections_Generic_HashSet<Type>_Add__);
					pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Combat_PlayerHitboxes_var);
					System_Collections_Generic_HashSet<object>.Add(__this_02,pSVar6, Method_System_Collections_Generic_HashSet<Type>_Add__);
					pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Combat_WoundMarks_var);
					System_Collections_Generic_HashSet<object>.Add(__this_02,pSVar6, Method_System_Collections_Generic_HashSet<Type>_Add__);
					pUVar3 = *ppUVar11;
					if (pUVar3 != null) {
						iVar15 = 0;
						while (iVar15 != 3) {
							pSVar7 = UnityEngine_GameObject.GetComponents<object>(pUVar3, Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__);
							if (pSVar7 == null) goto LAB_0289e624;
							if (0 < (int)pSVar7.Length) {
								uVar10 = 0;
								uVar9 = pSVar7.Length & 0xffffffff;
								do {
									x = pSVar7[uVar10];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar2) {
										if (x == null) goto LAB_0289e624;
										pSVar6 = System_Object.GetType(x);
										bVar2 = System_Collections_Generic_HashSet<object>.Contains(__this_02,pSVar6,  Method_System_Collections_Generic_HashSet<Type>_Contains__);
										if (!bVar2) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.DestroyImmediate(x);
										}
									}
									uVar1 = (uint)pSVar7.Length;
									uVar9 = (ulong)uVar1;
									uVar10 = uVar10 + 1;
								} while ((long)uVar10 < (long)(int)uVar1);
							}
							pUVar3 = *ppUVar11;
							iVar15 = iVar15 + 1;
							if (pUVar3 == null) goto LAB_0289e624;
						}
						pWVar8 =  UnityEngine_GameObject.GetComponent<object>(pUVar3, Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
						ppWVar12 = &this.rig;
						*ppWVar12 = pWVar8;
						func_0x026009b8(ppWVar12,pWVar8);
						pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar3,"TargetHead");
						if (pUVar3 != null) {
							pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
							ppUVar13 = &this.tHead;
							*ppUVar13 = pUVar4;
							func_0x026009b8(ppUVar13,pUVar4);
							pUVar5 = *ppUVar13;
							pUVar4 = UnityEngine_GameObject.get_transform(__this_00);
							if (pUVar5 != null) {
								UnityEngine_Transform.SetParent(pUVar5,pUVar4,false);
								pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar3,"TargetL");
								if (pUVar3 != null) {
									pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
									ppUVar14 = &this.tLeft;
									*ppUVar14 = pUVar4;
									func_0x026009b8(ppUVar14,pUVar4);
									pUVar5 = *ppUVar14;
									pUVar4 = UnityEngine_GameObject.get_transform(__this_00);
									if (pUVar5 != null) {
										UnityEngine_Transform.SetParent(pUVar5,pUVar4,false);
										pUVar3 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar3,"TargetR");
										if (pUVar3 != null) {
											pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
											ppUVar16 = &this.tRight;
											*ppUVar16 = pUVar4;
											func_0x026009b8(ppUVar16,pUVar4);
											pUVar5 = *ppUVar16;
											pUVar4 = UnityEngine_GameObject.get_transform(__this_00);
											if (pUVar5 != null) {
												UnityEngine_Transform.SetParent(pUVar5,pUVar4,false);
												if (*ppWVar12 != null) {
													(*ppWVar12).headTarget = *ppUVar13;
													func_0x026009b8();
													if (*ppWVar12 != null) {
														(*ppWVar12).leftHandTarget = *ppUVar14;
														func_0x026009b8();
														if (*ppWVar12 != null) {
															(*ppWVar12).rightHandTarget = *ppUVar16;
															func_0x026009b8();
															if (*ppUVar11 != null) {
																pUVar4 = UnityEngine_GameObject.get_transform(*ppUVar11);
																pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
																if (pUVar4 != null) {
																	UnityEngine_Transform.SetParent(pUVar4,pUVar5,true);
																	method_00 = extraout_x1;
																	Wardraft_Dev_AimHitSelfTest.PlaceTarget(this,UnityEngine_Vector3. zeroVector,method_00);
																	UnityEngine_GameObject.SetActive(__this_01,true);
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	if (pcRam0000000005e1af70 == (code *)0x0) {
																		pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
																	}
																	(*pcRam0000000005e1af70)(0,__this_01);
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
					}
				}
			}
		}
		LAB_0289e624:
		ThrowNullReferenceException();
	}

	private void PlaceTarget(Vector3 offset)
	{
		MethodInfo *extraout_x1;
		Wardraft_Dev_AimHitSelfTest_StaticFields *pWVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Quaternion_o rotation;

		if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AimHitSelfTest_TypeInfo,method);
		}
		pWVar1 = Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields;
		uVar9 = (pWVar1.Base).x;
		uVar10 = (pWVar1.Base).y;
		fVar6 = (pWVar1.Base).z;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar11 = (pUVar2.upVector).x;
		uVar12 = (pUVar2.upVector).y;
		fVar5 = (pUVar2.upVector).z;
		if (cRam0000000005e09255 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09255 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		rotation = UnityEngine_Quaternion.LookRotation(pUVar2.backVector);
		if (this.tHead != null) {
			position.x = offset.x + (float)uVar9 + (float)uVar11 * 1.6;
			fVar4 = offset.y + (float)uVar10 + (float)uVar12 * 1.6;
			fVar6 = offset.z + fVar6 + fVar5 * 1.6;
			position.y = fVar4;
			position.z = fVar6;
			UnityEngine_Transform.SetPositionAndRotation(this.tHead,position,rotation);
			UVar13 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.rightVector);
			pUVar3 = this.tLeft;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar7 = (pUVar2.upVector).x;
			uVar8 = (pUVar2.upVector).y;
			fVar5 = (pUVar2.upVector).z;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar14 = UnityEngine_Quaternion.op_Multiply(rotation,pUVar2.forwardVector);
			if (pUVar3 != null) {
				position_00.x = (position.x - UVar13.x * 0.42) + (float)uVar7 * -0.62 + UVar14.x * 0.05;
				position_00.z = (fVar6 - UVar13.z * 0.42) + fVar5 * -0.62 + UVar14.z * 0.05;
				position_00.y = (fVar4 - UVar13.y * 0.42) + (float)uVar8 * -0.62 + UVar14.y * 0.05;
				UnityEngine_Transform.SetPositionAndRotation(pUVar3,position_00,rotation);
				pUVar3 = this.tRight;
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				if (cRam0000000005e09133 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09133 = '\x01';
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				UnityEngine_Quaternion.op_Multiply(rotation,pUVar2.forwardVector);
				if (pUVar3 != null) {
					if (pcRam0000000005e1b380 == (code *)0x0) {
						pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b380)(pUVar3,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void MeasureAimPoints()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		System_Object_array *pSVar7;
		UnityEngine_Object_o *x;
		System_String_o *pSVar8;
		UnityEngine_Vector3_array *pUVar9;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_BoneWeight_o *pUVar10;
		UnityEngine_Transform_array *array;
		System_Collections_Generic_List_Vector3__o *__this_01;
		UnityEngine_Transform_o *pUVar11;
		Il2CppObject *pIVar12;
		long lVar13;
		undefined8 uVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		Wardraft_Player_ArmIK_o *pWVar16;
		Wardraft_Player_PlayerModelRig_o *pWVar17;
		Wardraft_Dev_AimHitSelfTest_StaticFields *pWVar18;
		UnityEngine_Vector3_array *pUVar19;
		ulong uVar20;
		System_Text_StringBuilder_o *__this_02;
		UnityEngine_Object_o *pUVar21;
		UnityEngine_Object_o *__this_03;
		uint uVar22;
		UnityEngine_BoneWeight_o *__this_04;
		float *pfVar23;
		int iVar24;
		float fVar25;
		float fVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o UVar39;
		int iStack_f4;
		undefined8 uStack_f0;
		float fStack_e8;
		int iStack_e4;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		undefined8 uStack_c8;
		undefined1 auStack_c0 [16];
		undefined8 uStack_b0;
		undefined8 uStack_a8;

		auStack_c0._8_4_ = 0;
		auStack_c0._12_4_ = 0;
		auStack_c0._0_8_ = 0x0;
		uStack_a8 = 0;
		uStack_b0 = 0x0;
		if ((this.targetModel != null) && (pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(this.targetModel,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar7 != null)) {
			uVar1 = (uint)pSVar7.Length;
			if ((int)uVar1 < 1) {
				__this_03 = 0x0;
			}
			else {
				uVar22 = 0;
				__this_03 = 0x0;
				do {
					if (uVar1 <= uVar22) goto LAB_0289f39c;
					pUVar21 = pSVar7[(int)uVar22];
					if (pUVar21 == null) goto LAB_0289f3a0;
					x =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar21);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						pSVar8 = UnityEngine_Object.get_name(pUVar21);
						if (pSVar8 == null) goto LAB_0289f3a0;
						iVar4 = System_String.IndexOf(pSVar8,"Headless",5);
						if (iVar4 < 0) {
							__this_03 = pUVar21;
						}
					}
					uVar1 = (uint)pSVar7.Length;
					uVar22 = uVar22 + 1;
				} while ((int)uVar22 < (int)uVar1);
			}
			pUVar21 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(pUVar21);
			if ((__this_03 != null) && (UnityEngine_SkinnedMeshRenderer.BakeMesh(__this_03,pUVar21,true), pUVar21 != null)) {
				pUVar9 = UnityEngine_Mesh.get_vertices(pUVar21);
				__this_00 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(__this_03);
				if (__this_00 != null) {
					pUVar10 =  UnityEngine_Mesh.get_boneWeights(__this_00);
					array = UnityEngine_SkinnedMeshRenderer.get_bones(__this_03);
					if (this.rig != null) {
						iVar4 = System_Array.IndexOf<object>(array,this.rig.headBone, Method_System_Array_IndexOf<Transform>__);
						if (this.rig != null) {
							iVar5 = System_Array.IndexOf<object>(array,this.rig.torsoBone, Method_System_Array_IndexOf<Transform>__);
							pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar31 = (pUVar15.zeroVector).x;
							fVar36 = (pUVar15.zeroVector).y;
							fVar34 = (pUVar15.zeroVector).z;
							__this_01 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(__this_01, Method_System_Collections_Generic_List<Vector3>__ctor__);
							if (pUVar9 != null) {
								iVar24 = 0;
								fVar32 = fVar31;
								fVar37 = fVar36;
								fVar35 = fVar34;
								if (0 < (int)pUVar9.Length) {
									uVar20 = 0;
									pfVar23 = &pUVar9[0].z;
									__this_04 = pUVar10;
									do {
										__this_04 = __this_04 + 1;
										pUVar11 = UnityEngine_Component.get_transform(__this_03);
										if ((uint)pUVar9.Length <= uVar20) goto LAB_0289f39c;
										if (pUVar11 == null) goto LAB_0289f3a0;
										UVar38 = UnityEngine_Transform.TransformPoint(pUVar11,((pfVar23 + -2)).x, pfVar23[-1],*pfVar23);
										if (pUVar10 == null) goto LAB_0289f3a0;
										if ((uint)pUVar10.m_BoneIndex2 <= uVar20) goto LAB_0289f39c;
										iVar6 = UnityEngine_BoneWeight.get_boneIndex0(__this_04);
										if (iVar6 == iVar4) {
											if ((uint)pUVar10.m_BoneIndex2 <= uVar20) goto LAB_0289f39c;
											fVar25 = UnityEngine_BoneWeight.get_weight0(__this_04);
											if (0.6 < fVar25) {
												fVar32 = fVar32 + UVar38.x;
												fVar37 = fVar37 + UVar38.y;
												fVar35 = fVar35 + UVar38.z;
												iVar24 = iVar24 + 1;
											}
										}
										if ((uint)pUVar10.m_BoneIndex2 <= uVar20) goto LAB_0289f39c;
										iVar6 = UnityEngine_BoneWeight.get_boneIndex0(__this_04);
										if (iVar6 == iVar5) {
											if ((uint)pUVar10.m_BoneIndex2 <= uVar20) goto LAB_0289f39c;
											fVar25 = UnityEngine_BoneWeight.get_weight0(__this_04);
											pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
											if (0.6 < fVar25) {
												if (__this_01 == null) goto LAB_0289f3a0;
												pUVar19 = __this_01._items;
												__this_01._version = __this_01._version + 1;
												if (pUVar19 == null) goto LAB_0289f3a0;
												uVar1 = __this_01._size;
												if (uVar1 < (uint)pUVar19.Length) {
													__this_01._size = uVar1 + 1;
													pUVar19[(int)uVar1].x = UVar38.x;
													pUVar19[(int)uVar1].y = UVar38.y;
													pUVar19[(int)uVar1].z = UVar38.z;
												}
												else {
													System_Collections_Generic_List<Vector3>.AddWithResize(__this_01,UVar38, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
												}
											}
										}
										uVar20 = uVar20 + 1;
										pfVar23 = pfVar23 + 3;
									} while ((long)uVar20 < (long)(int)pUVar9.Length);
								}
								if (iVar24 < 1) {
									if ((this.rig == null) || (pUVar11 = this.rig.headBone, pUVar11 == null)) goto LAB_0289f3a0;
									UVar38 = UnityEngine_Transform.get_position(pUVar11);
									fVar35 = UVar38.z;
									fVar37 = UVar38.y;
									fVar32 = UVar38.x;
								}
								else {
									fVar25 = (float)iVar24;
									fVar32 = fVar32 / fVar25;
									fVar37 = fVar37 / fVar25;
									fVar35 = fVar35 / fVar25;
								}
								if (__this_01 != null) {
									System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_e0,__this_01,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
									auStack_c0._12_4_ = SStack_e0._version;
									auStack_c0._8_4_ = SStack_e0._index;
									fVar33 = -3.4028235e+38;
									auStack_c0._0_8_ = SStack_e0._list;
									uStack_a8 = uStack_c8;
									uStack_b0 = SStack_e0._current;
									fVar25 = 3.4028235e+38;
									while (bVar3 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext( auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar3) {
										if (fVar33 <= uStack_b0._4_4_) {
											fVar33 = uStack_b0._4_4_;
										}
										if (uStack_b0._4_4_ <= fVar25) {
											fVar25 = uStack_b0._4_4_;
										}
									}
									System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
									if ((this.rig != null) && (pWVar16 = this.rig.leftArm, pWVar16 != null)) {
										pUVar11 = pWVar16.upperArm;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
										fVar26 = fVar33;
										if (bVar3) {
											if ((this.rig == null) || (pWVar16 = this.rig.rightArm, pWVar16 == null)) goto LAB_0289f3a0;
											pUVar11 = pWVar16.upperArm;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
											if (bVar3) {
												if (((this.rig == null) || (pWVar16 = this.rig.leftArm, pWVar16 == null)) || (pUVar11 = pWVar16.upperArm, pUVar11 == null)) goto LAB_0289f3a0;
												UVar38 = UnityEngine_Transform.get_position(pUVar11);
												if (((this.rig == null) || (pWVar16 = this.rig.rightArm, pWVar16 == null)) || (pUVar11 = pWVar16.upperArm, pUVar11 == null)) goto LAB_0289f3a0;
												UVar39 = UnityEngine_Transform.get_position(pUVar11);
												fVar26 = UVar38.y;
												if (UVar39.y <= UVar38.y) {
													fVar26 = UVar39.y;
												}
											}
										}
										if (fVar26 <= fVar33) {
											fVar33 = fVar26;
										}
										System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_e0,__this_01,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
										auStack_c0._12_4_ = SStack_e0._version;
										auStack_c0._8_4_ = SStack_e0._index;
										auStack_c0._0_8_ = SStack_e0._list;
										uStack_a8 = uStack_c8;
										uStack_b0 = SStack_e0._current;
										iVar4 = 0;
										while (bVar3 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext( auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar3) {
											if ((fVar25 + (fVar33 - fVar25) * 0.45 < uStack_b0._4_4_) && (uStack_b0._4_4_ <= fVar33)) {
												fVar36 = fVar36 + uStack_b0._4_4_;
												iVar4 = iVar4 + 1;
												fVar31 = fVar31 + (float)uStack_b0;
												fVar34 = fVar34 + (float)uStack_a8;
											}
										}
										System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
										if (iVar4 < 1) {
											if ((this.rig == null) || (pUVar11 = this.rig.torsoBone, pUVar11 == null)) goto LAB_0289f3a0;
											UVar38 = UnityEngine_Transform.get_position(pUVar11);
											fVar34 = UVar38.z;
											fVar36 = UVar38.y;
											fVar31 = UVar38.x;
										}
										else {
											fVar25 = (float)iVar4;
											fVar31 = fVar31 / fVar25;
											fVar36 = fVar36 / fVar25;
											fVar34 = fVar34 / fVar25;
										}
										if ((this.rig != null) && (pUVar11 = this.rig.headBone, pUVar11 != null)) {
											UVar38.y = fVar37;
											UVar38.x = fVar32;
											UVar38.z = fVar35;
											UVar38 = UnityEngine_Transform.InverseTransformPoint(pUVar11,UVar38);
											pWVar17 = this.rig;
											(this.headLocal).x = UVar38.x;
											(this.headLocal).y = UVar38.y;
											(this.headLocal).z = UVar38.z;
											if ((pWVar17 != null) && (pUVar11 = pWVar17.torsoBone, pUVar11 != null)) {
												UVar39.y = fVar36;
												UVar39.x = fVar31;
												UVar39.z = fVar34;
												UVar38 = UnityEngine_Transform.InverseTransformPoint(pUVar11,UVar39);
												(this.chestLocal).x = UVar38.x;
												(this.chestLocal).y = UVar38.y;
												(this.chestLocal).z = UVar38.z;
												__this_02 = this.report;
												pSVar7 = func_0x02600adc(object___TypeInfo,4);
												if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_AimHitSelfTest_TypeInfo);
												}
												pWVar18 = Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields;
												uVar27 = (pWVar18.Base).x;
												uVar29 = (pWVar18.Base).y;
												SStack_e0._list =  CONCAT44(fVar37 - (float)uVar29,fVar32 - (float)uVar27);
												SStack_e0._index = (int)(fVar35 - (pWVar18.Base).z);
												pIVar12 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&SStack_e0);
												if (pSVar7 != null) {
													if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar7.obj).klass)._1). element_class), lVar13 == 0)) {
		LAB_0289f3a4:
														uVar14 = func_0x02600cac();
														FUN_02600b5c(uVar14,0);
													}
													if ((int)pSVar7.Length != 0) {
														pSVar7[0] = pIVar12;
														func_0x026009b8(pSVar7.m_Items,pIVar12);
														iStack_e4 = iVar24;
														pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_e4);
														if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar7.obj).klass)._1). element_class), lVar13 == 0)) goto LAB_0289f3a4;
														if (1 < (uint)pSVar7.Length) {
															pSVar7[1] = pIVar12;
															func_0x026009b8(pSVar7.m_Items + 1,pIVar12);
															pWVar18 = Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields;
															uVar28 = (pWVar18.Base).x;
															uVar30 = (pWVar18.Base).y;
															uStack_f0 = CONCAT44(fVar36 - (float)uVar30,fVar31 - (float)uVar28);
															fStack_e8 = fVar34 - (pWVar18.Base).z;
															pIVar12 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_f0);
															if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar7.obj).klass)._1). element_class), lVar13 == 0)) goto LAB_0289f3a4;
															if (2 < (uint)pSVar7.Length) {
																pSVar7[2] = pIVar12;
																func_0x026009b8(pSVar7.m_Items + 2,pIVar12);
																iStack_f4 = iVar4;
																pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_f4);
																if ((pIVar12 != null) && (lVar13 = func_0x02600b70(pIVar12,(((pSVar7.obj).klass)._1). element_class), lVar13 == 0)) goto LAB_0289f3a4;
																if (3 < (uint)pSVar7.Length) {
																	pSVar7[3] = pIVar12;
																	func_0x026009b8(pSVar7.m_Items + 3,pIVar12);
																	pSVar8 = System_String.Format("target: visible head centre {0} ({1} vertices), upper chest {2} ({3} vertices)",pSVar7);
																	if (__this_02 != null) {
																		System_Text_StringBuilder.AppendLine(__this_02,pSVar8);
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.Destroy(pUVar21);
																		return;
																	}
																	goto LAB_0289f3a0;
																}
															}
														}
													}
		LAB_0289f39c:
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
		LAB_0289f3a0:
		ThrowNullReferenceException();
	}

	private Vector3 AimPoint(bool head)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Player_PlayerModelRig_o *pWVar5;
		UnityEngine_Vector3_o *pUVar6;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		pWVar5 = this.rig;
		if (pWVar5 != null) {
			if (head) {
				pUVar4 = pWVar5.headBone;
				if (pUVar4 == null) goto LAB_0289f4d4;
				pUVar2 = &this.headLocal;
				pUVar6 = &this.headLocal;
				pUVar3 = &this.headLocal;
			}
			else {
				pUVar4 = pWVar5.torsoBone;
				if (pUVar4 == null) goto LAB_0289f4d4;
				pUVar2 = &this.chestLocal;
				pUVar6 = &this.chestLocal;
				pUVar3 = &this.chestLocal;
			}
			fStack_28 = pUVar2.z;
			fStack_2c = pUVar3.y;
			fStack_30 = pUVar6.x;
			fStack_38 = 0.0;
			uStack_40 = 0;
			if (pcRam0000000005e1b3c0 == (code *)0x0) {
				pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b3c0)(pUVar4,&fStack_30,&uStack_40);
			UVar1.z = fStack_38;
			UVar1.x = (float)(undefined4)uStack_40;
			UVar1.y = (float)uStack_40._4_4_;
			return UVar1;
		}
		LAB_0289f4d4:
		ThrowNullReferenceException();
	}

	private bool OnPart(RaycastHit h, bool head)
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		uint uVar3;

		pUVar2 = UnityEngine_RaycastHit.get_collider(h);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		pUVar2 = 0x0;
		if (bVar1) {
			__this_00 = UnityEngine_RaycastHit.get_collider(h);
			if (__this_00 == null) goto LAB_0289f618;
			pUVar2 =  UnityEngine_Component.GetComponent<object>(__this_00, Method_UnityEngine_Component_GetComponent<Hitbox>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (bVar1) {
			return false;
		}
		if (pUVar2 != null) {
			__this_01 = UnityEngine_Component.get_transform(pUVar2);
			if ((this.targetModel != null) && (parent = UnityEngine_GameObject.get_transform(this.targetModel), __this_01 != null)) {
				bVar1 = UnityEngine_Transform.IsChildOf(__this_01,parent);
				if (!bVar1) {
					return false;
				}
				if (head) {
					uVar3 = (uint)*(byte *)&pUVar2[1].monitor;
				}
				else {
					uVar3 = *(uint *)((long)&pUVar2[1].monitor + 4);
				}
				return uVar3 == 1;
			}
		}
		LAB_0289f618:
		ThrowNullReferenceException();
	}

	private bool OnTarget(RaycastHit h)
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;

		pUVar3 = UnityEngine_RaycastHit.get_collider(h);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		pUVar3 = 0x0;
		if (bVar1) {
			__this_00 = UnityEngine_RaycastHit.get_collider(h);
			if (__this_00 == null) goto LAB_0289f744;
			pUVar3 =  UnityEngine_Component.GetComponent<object>(__this_00, Method_UnityEngine_Component_GetComponent<Hitbox>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			return false;
		}
		if (pUVar3 != null) {
			pUVar4 = UnityEngine_Component.get_transform(pUVar3);
			if ((this.targetModel != null) && (pUVar5 = UnityEngine_GameObject.get_transform(this.targetModel), pUVar4 != null)) {
				if (pcRam0000000005e1b2f8 == (code *)0x0) {
					pcRam0000000005e1b2f8 = (code *)func_0x026009d0(&UNK_011661c1 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				uVar2 = (*pcRam0000000005e1b2f8)(pUVar4,pUVar5);
				return (bool)uVar2;
			}
		}
		LAB_0289f744:
		ThrowNullReferenceException();
	}

	private GameObject MakeGun(ItemPrefabLibrary lib, string key, out Gun gun)
	{
		uint uVar1;
		byte bVar2;
		bool bVar3;
		int iVar4;
		System_String_o *pSVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *__this_01;
		System_Object_array *pSVar6;
		System_Type_o *pSVar7;
		long lVar8;
		Wardraft_Weapons_Gun_o *pWVar9;
		ulong uVar10;
		uint uVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_Rigidbody_o *__this_02;
		ulong uVar13;

		*gun = 0x0;
		func_0x026009b8(gun,0);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(lib,null);
		pUVar12 = 0x0;
		if (bVar3) {
			if (lib == null) goto LAB_0289fbd0;
			iVar4 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(lib,key);
			pUVar12 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(lib,iVar4);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (bVar3) {
			return 0x0;
		}
		pSVar5 = System_String.Concat("__AimHitGun_",key);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,pSVar5);
		if (__this_00 != null) {
			UnityEngine_GameObject.SetActive(__this_00,false);
			parent = UnityEngine_GameObject.get_transform(__this_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			__this_01 =  UnityEngine_Object.Instantiate<object>(pUVar12,parent, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if (__this_01 != null) {
				iVar4 = 0;
				do {
					pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__);
					if (pSVar6 == null) goto LAB_0289fbd0;
					if (0 < (int)pSVar6.Length) {
						uVar13 = 0;
						uVar10 = pSVar6.Length & 0xffffffff;
						do {
							if (uVar10 <= uVar13) goto LAB_0289fbd4;
							pUVar12 = pSVar6[uVar13];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
							if (bVar3) {
								if ((pUVar12 == null) || (pSVar7 = System_Object.GetType(pUVar12), pSVar7 == null)) goto LAB_0289fbd0;
								lVar8 = (*(pSVar7.klass.vtable)._24_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._24_unknown.method);
								if (lVar8 != 0) {
									pSVar7 = System_Object.GetType(pUVar12);
									if ((pSVar7 == null) || (pSVar5 =  (*(pSVar7.klass.vtable)._24_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._24_unknown.method), pSVar5 == null)) goto LAB_0289fbd0;
									bVar3 = System_String.StartsWith(pSVar5,"Wardraft.Network");
									if (bVar3) {
										if (iVar4 == 0) {
											bVar2 = (Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).naturalAligment;
											if ((bVar2 <= (pUVar12.klass._2).naturalAligment) && ((pUVar12.klass._2).typeHierarchy[(ulong)bVar2 - 1] == Wardraft_Network_Items_NetworkedGrabbable_TypeInfo)) goto LAB_0289fa4c;
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.DestroyImmediate(pUVar12);
									}
								}
							}
		LAB_0289fa4c:
							uVar1 = (uint)pSVar6.Length;
							uVar10 = (ulong)uVar1;
							uVar13 = uVar13 + 1;
						} while ((long)uVar13 < (long)(int)uVar1);
					}
					iVar4 = iVar4 + 1;
				} while (iVar4 != 3);
				pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
				if (pSVar6 != null) {
					uVar1 = (uint)pSVar6.Length;
					if (0 < (int)uVar1) {
						uVar11 = 0;
						do {
							if (uVar1 <= uVar11) goto LAB_0289fbd4;
							__this_02 = pSVar6[(int)uVar11];
							if (__this_02 == null) goto LAB_0289fbd0;
							UnityEngine_Rigidbody.set_isKinematic(__this_02,true);
							UnityEngine_Rigidbody.set_useGravity(__this_02,false);
							uVar1 = (uint)pSVar6.Length;
							uVar11 = uVar11 + 1;
						} while ((int)uVar11 < (int)uVar1);
					}
					pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
					if (pSVar6 != null) {
						uVar1 = (uint)pSVar6.Length;
						if (0 < (int)uVar1) {
							uVar11 = 0;
							do {
								if (uVar1 <= uVar11) {
		LAB_0289fbd4:
									ThrowIndexOutOfRangeException();
								}
								if (pSVar6[(int)uVar11] == null) goto LAB_0289fbd0;
								UnityEngine_Collider.set_enabled(pSVar6[(int)uVar11],false);
								uVar1 = (uint)pSVar6.Length;
								uVar11 = uVar11 + 1;
							} while ((int)uVar11 < (int)uVar1);
						}
						UnityEngine_GameObject.SetActive(__this_00,true);
						pWVar9 =  UnityEngine_GameObject.GetComponent<object>(__this_01,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
						*gun = pWVar9;
						func_0x026009b8(gun,pWVar9);
						pWVar9 = *gun;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar9,null);
						if (bVar3) {
							if (*gun == null) goto LAB_0289fbd0;
							(*gun).TestEyeAim = true;
						}
						return __this_00;
					}
				}
			}
		}
		LAB_0289fbd0:
		ThrowNullReferenceException();
	}

	private void Hold(Gun gun, Vector3 eye, Vector3 aim, float eyeDist, Vector2 misalign, float roll, bool scoped)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Dev_AimHitSelfTest_c *method_00;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Weapons_SightEye_StaticFields *pWVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar19;
		float fVar20;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o forward_00;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar35;
		UnityEngine_Vector3_o d;
		float fStack_e4;
		float fStack_e0;
		System_Nullable_Vector3__o SStack_b0;
		System_Nullable_Vector3__o SStack_a0;
		float fVar13;
		float fVar18;
		float fVar21;

		fVar16 = eye.z;
		fVar10 = eye.y;
		fVar5 = eye.x;
		if ((gun != null) && (pUVar1 = UnityEngine_Component.get_transform(gun), pUVar1 != null)) {
			pUVar1 = UnityEngine_Transform.Find(pUVar1,"SightRear");
			pUVar2 = UnityEngine_Component.get_transform(gun);
			if ((pUVar2 != null) && (pUVar2 = UnityEngine_Transform.Find(pUVar2,"SightFront"), pUVar1 != null)) {
				UVar32 = UnityEngine_Transform.get_localPosition(pUVar1);
				if (pUVar2 != null) {
					UVar33 = UnityEngine_Transform.get_localPosition(pUVar2);
					fStack_e0 = UVar33.x - UVar32.x;
					fStack_e4 = UVar33.y - UVar32.y;
					fVar25 = UVar33.z - UVar32.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar24 = SQRT(fVar25 * fVar25 + fStack_e0 * fStack_e0 + fStack_e4 * fStack_e4);
					if (fVar24 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_e0 = (pUVar3.zeroVector).x;
						fStack_e4 = (pUVar3.zeroVector).y;
						fVar25 = (pUVar3.zeroVector).z;
					}
					else {
						fStack_e0 = fStack_e0 / fVar24;
						fStack_e4 = fStack_e4 / fVar24;
						fVar25 = fVar25 / fVar24;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar26 = aim.z - fVar16;
					fVar28 = aim.x - fVar5;
					fVar27 = aim.y - fVar10;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = SQRT(fVar26 * fVar26 + fVar28 * fVar28 + fVar27 * fVar27);
					if (fVar6 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar28 = (pUVar3.zeroVector).x;
						fVar27 = (pUVar3.zeroVector).y;
						fVar26 = (pUVar3.zeroVector).z;
					}
					else {
						fVar28 = fVar28 / fVar6;
						fVar27 = fVar27 / fVar6;
						fVar26 = fVar26 / fVar6;
					}
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar6 = (pUVar3.upVector).y;
					fVar11 = (pUVar3.upVector).z;
					fVar17 = (pUVar3.upVector).x;
					fVar29 = fVar26 * fVar6 - fVar27 * fVar11;
					fVar11 = fVar28 * fVar11 - fVar26 * fVar17;
					fVar6 = fVar27 * fVar17 - fVar28 * fVar6;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar17 = SQRT(fVar6 * fVar6 + fVar29 * fVar29 + fVar11 * fVar11);
					if (fVar17 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar29 = (pUVar3.zeroVector).x;
						fVar11 = (pUVar3.zeroVector).y;
						fVar6 = (pUVar3.zeroVector).z;
					}
					else {
						fVar29 = fVar29 / fVar17;
						fVar11 = fVar11 / fVar17;
						fVar6 = fVar6 / fVar17;
					}
					fVar17 = fVar24 + eyeDist;
					fVar30 = fVar5 + fVar17 * fVar28;
					fVar31 = fVar10 + fVar17 * fVar27;
					fVar17 = fVar16 + fVar17 * fVar26;
					if (scoped) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar7 = (pUVar3.zeroVector).x;
						fVar12 = (pUVar3.zeroVector).y;
						fVar6 = (pUVar3.zeroVector).z;
					}
					else {
						fVar7 = misalign.x * fVar29 + misalign.y * (fVar27 * fVar6 - fVar26 * fVar11);
						fVar12 = misalign.x * fVar11 + misalign.y * (fVar26 * fVar29 - fVar28 * fVar6);
						fVar6 = misalign.x * fVar6 + misalign.y * (fVar28 * fVar11 - fVar27 * fVar29);
					}
					fVar29 = fVar30 - ((fVar30 - fVar24 * fVar28) + fVar7);
					fVar11 = fVar31 - ((fVar31 - fVar24 * fVar27) + fVar12);
					fVar24 = fVar17 - ((fVar17 - fVar24 * fVar26) + fVar6);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = SQRT(fVar24 * fVar24 + fVar29 * fVar29 + fVar11 * fVar11);
					if (fVar6 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar29 = (pUVar3.zeroVector).x;
						fVar11 = (pUVar3.zeroVector).y;
						fVar24 = (pUVar3.zeroVector).z;
					}
					else {
						fVar29 = fVar29 / fVar6;
						fVar11 = fVar11 / fVar6;
						fVar24 = fVar24 / fVar6;
					}
					UVar34.y = fVar11;
					UVar34.x = fVar29;
					UVar34.z = fVar24;
					UVar35 = UnityEngine_Quaternion.AngleAxis(roll,UVar34);
					fVar21 = UVar35.w;
					fVar12 = UVar35.z;
					fVar7 = UVar35.y;
					fVar6 = UVar35.x;
					forward.y = fVar11;
					forward.x = fVar29;
					forward.z = fVar24;
					UVar35 = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
					fVar22 = UVar35.w;
					fVar18 = UVar35.z;
					fVar13 = UVar35.y;
					fVar8 = UVar35.x;
					forward_00.y = fStack_e4;
					forward_00.x = fStack_e0;
					forward_00.z = fVar25;
					UVar35 = UnityEngine_Quaternion.LookRotation(forward_00,UnityEngine_Vector3.upVector);
					UVar35 = UnityEngine_Quaternion.Inverse(UVar35);
					fVar23 = UVar35.w;
					fVar19 = UVar35.z;
					fVar14 = UVar35.y;
					fVar25 = UVar35.x;
					pUVar1 = UnityEngine_Component.get_transform(gun);
					if (pUVar1 != null) {
						fVar9 = (fVar7 * fVar18 + fVar21 * fVar8 + fVar6 * fVar22) - fVar12 * fVar13;
						fVar15 = (fVar12 * fVar8 + fVar21 * fVar13 + fVar7 * fVar22) - fVar6 * fVar18;
						fVar20 = (fVar6 * fVar13 + fVar21 * fVar18 + fVar12 * fVar22) - fVar7 * fVar8;
						fVar6 = ((fVar21 * fVar22 - fVar6 * fVar8) - fVar7 * fVar13) - fVar12 * fVar18;
						UVar35.w = ((fVar6 * fVar23 - fVar9 * fVar25) - fVar15 * fVar14) - fVar20 * fVar19;
						UVar35.z = (fVar9 * fVar14 + fVar6 * fVar19 + fVar20 * fVar23) - fVar15 * fVar25;
						UVar35.y = (fVar20 * fVar25 + fVar6 * fVar14 + fVar15 * fVar23) - fVar9 * fVar19;
						UVar35.x = (fVar15 * fVar19 + fVar6 * fVar25 + fVar9 * fVar23) - fVar20 * fVar14;
						UnityEngine_Transform.set_rotation(pUVar1,UVar35);
						pUVar1 = UnityEngine_Component.get_transform(gun);
						pUVar2 = UnityEngine_Component.get_transform(gun);
						if (pUVar2 != null) {
							UVar33 = UnityEngine_Transform.TransformPoint(pUVar2,UVar33.x,UVar33.y,UVar33.z);
							pUVar2 = UnityEngine_Component.get_transform(gun);
							if (pUVar2 != null) {
								UVar34 = UnityEngine_Transform.get_position(pUVar2);
								if (pUVar1 != null) {
									value.z = fVar17 - (UVar33.z - UVar34.z);
									value.y = fVar31 - (UVar33.y - UVar34.y);
									value.x = fVar30 - (UVar33.x - UVar34.x);
									UnityEngine_Transform.set_position(pUVar1,value);
									if (!scoped) {
		LAB_028a0488:
										pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar25 = (pUVar3.upVector).y;
										fVar24 = (pUVar3.upVector).z;
										fVar6 = (pUVar3.upVector).x;
										fVar11 = fVar26 * fVar25 - fVar27 * fVar24;
										fVar24 = fVar28 * fVar24 - fVar26 * fVar6;
										fVar25 = fVar27 * fVar6 - fVar28 * fVar25;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar26 = SQRT(fVar25 * fVar25 + fVar11 * fVar11 + fVar24 * fVar24);
										if (fVar26 <= 1e-05) {
											pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar11 = (pUVar3.zeroVector).x;
											fVar24 = (pUVar3.zeroVector).y;
											fVar25 = (pUVar3.zeroVector).z;
										}
										else {
											fVar11 = fVar11 / fVar26;
											fVar24 = fVar24 / fVar26;
											fVar25 = fVar25 / fVar26;
										}
										SStack_a0.hasValue = false;
										SStack_a0._1_3_ = 0;
										SStack_a0.value.x = 0.0;
										SStack_a0.value.y = 0.0;
										SStack_a0.value.z = 0.0;
										System_Nullable<Vector3>.ctor(&SStack_a0,eye, Method_System_Nullable<Vector3>__ctor__);
										pWVar4 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
										(pWVar4.TestLeft).value.y = SStack_a0.value.y;
										(pWVar4.TestLeft).value.z = SStack_a0.value.z;
										(pWVar4.TestLeft).hasValue = SStack_a0.hasValue;
										*(undefined3 *)&(pWVar4.TestLeft).field_0x1 = SStack_a0._1_3_;
										(pWVar4.TestLeft).value.x = SStack_a0.value.x;
										UVar32.x = fVar5 + fVar11 * 0.064;
										UVar32.y = fVar10 + fVar24 * 0.064;
										UVar32.z = fVar16 + fVar25 * 0.064;
										SStack_b0.hasValue = false;
										SStack_b0._1_3_ = 0;
										SStack_b0.value.x = 0.0;
										SStack_b0.value.y = 0.0;
										SStack_b0.value.z = 0.0;
										System_Nullable<Vector3>.ctor(&SStack_b0,UVar32, Method_System_Nullable<Vector3>__ctor__);
										pWVar4 = Wardraft_Weapons_SightEye_TypeInfo.static_fields;
										(pWVar4.TestRight).value.y = SStack_b0.value.y;
										(pWVar4.TestRight).value.z = SStack_b0.value.z;
										(pWVar4.TestRight).hasValue = SStack_b0.hasValue;
										*(undefined3 *)&(pWVar4.TestRight).field_0x1 = SStack_b0._1_3_;
										(pWVar4.TestRight).value.x = SStack_b0.value.x;
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Physics.SyncTransforms();
										return;
									}
									pUVar1 = UnityEngine_Component.get_transform(gun);
									if (pUVar1 != null) {
										UVar33 = UnityEngine_Transform.get_position(pUVar1);
										pUVar2 = UnityEngine_Component.get_transform(gun);
										if (pUVar2 != null) {
											UVar32 = UnityEngine_Transform.TransformPoint(pUVar2,UVar32.x,UVar32.y,UVar32.z);
											method_00 = Wardraft_Dev_AimHitSelfTest_TypeInfo;
											if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
												method_00 = func_0x02600b6c();
											}
											d.y = fVar11;
											d.x = fVar29;
											d.z = fVar24;
											UVar32 = Wardraft_Dev_AimHitSelfTest.ClosestOnLine(UVar32,d,aim,method_00);
											value_00.x = UVar33.x + (aim.x - UVar32.x);
											value_00.y = UVar33.y + (aim.y - UVar32.y);
											value_00.z = UVar33.z + (aim.z - UVar32.z);
											UnityEngine_Transform.set_position(pUVar1,value_00);
											goto LAB_028a0488;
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

	private static Vector3 ClosestOnLine(Vector3 p, Vector3 d, Vector3 x)
	{
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		fVar1 = d.z * (x.z - p.z) + d.x * (x.x - p.x) + d.y * (x.y - p.y);
		UVar2.x = p.x + d.x * fVar1;
		UVar2.y = p.y + d.y * fVar1;
		UVar2.z = p.z + d.z * fVar1;
		return UVar2;
	}

	private void Evaluate(Gun gun, string key, float range, bool head, bool scoped, bool pistol, int pellets, Random rng, bool quiet, StringBuilder line)
	{
		System_String_o **ppSVar1;
		float eyeDist;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o p;
		bool bVar2;
		ushort seed;
		uint uVar3;
		Wardraft_Dev_AimHitSelfTest_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Dev_AimHitSelfTest_c *method_00;
		System_Object_array *pSVar6;
		Il2CppObject *pIVar7;
		long lVar8;
		Il2CppObject *arg2;
		undefined8 uVar9;
		System_String_o *pSVar10;
		MethodInfo *pMVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		System_Collections_Generic_List_RaycastHit__o *pSVar13;
		System_String_o *arg1;
		int iVar14;
		uint uVar15;
		float fVar16;
		double dVar17;
		double extraout_d0;
		undefined1 auVar18 [16];
		undefined1 auVar19 [16];
		float fVar20;
		float fVar21;
		float fVar22;
		undefined1 auVar23 [16];
		UnityEngine_Vector2_o misalign;
		UnityEngine_Vector3_o aim;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o direction;
		int iStack_248;
		int iStack_244;
		float fStack_240;
		int iStack_238;
		int iStack_234;
		int iStack_214;
		float fStack_210;
		int iStack_20c;
		int iStack_208;
		int iStack_204;
		Il2CppObject *apIStack_200 [4];
		float fStack_1e0;
		undefined8 uStack_1dc;
		undefined1 auStack_1d0 [24];
		float fStack_1b8;
		float fStack_1b4;
		float fStack_1b0;
		float fStack_1ac;
		int iStack_1a8;
		undefined4 uStack_1a4;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		undefined1 auStack_190 [48];
		UnityEngine_RaycastHit_o UStack_160;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		undefined8 uStack_118;
		undefined8 uStack_110;
		int iStack_108;
		undefined4 uStack_104;
		float fStack_100;
		float fStack_fc;
		int iStack_f8;
		undefined4 uStack_f4;
		undefined1 auStack_f0 [8];
		float fStack_e8;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_RaycastHit_o UStack_d0;

		pMVar11 = (ulong)head;
		pSVar10 = key;
		iStack_238 = 0;
		iStack_234 = 0;
		iStack_248 = 0;
		iStack_244 = 0;
		fStack_240 = 0.0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		iStack_108 = 0;
		uStack_104 = 0;
		uStack_110._0_4_ = 0.0;
		uStack_110._4_4_ = 0.0;
		iStack_f8 = 0;
		uStack_f4 = 0;
		fStack_100 = 0.0;
		fStack_fc = 0.0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._list = 0x0;
		uStack_118._0_4_ = 0.0;
		uStack_118._4_4_ = 0.0;
		SStack_130._current = 0x0;
		eyeDist = 0.6;
		if (!pistol) {
			eyeDist = 0.1;
		}
		auVar23 = NEON_fmov(0x4010000000000000,8);
		auVar18 = NEON_fmov(0xc000000000000000,8);
		uVar15 = 0;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		fStack_e8 = 0.0;
		auStack_f0._0_4_ = 0;
		auStack_f0._4_4_ = 0;
		do {
			aim = Wardraft_Dev_AimHitSelfTest.AimPoint(this,head,pSVar10);
			if (rng == null) goto LAB_028a138c;
			auVar19 = (*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
			dVar17 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
			UVar24.x = (float)(auVar19._0_8_ * 16.0 + -8.0) * 0.017453292;
			UVar24.y = (float)(dVar17 * 40.0 + -20.0) * 0.017453292;
			UVar24.z = 0.0;
			rotation = UnityEngine_Quaternion.Internal_FromEulerRad(UVar24);
			UVar24 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.backVector);
			if ((uVar15 < 0x14) || (scoped)) {
				misalign = UnityEngine_Vector2.zeroVector;
			}
			else {
				auVar19 = (*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
				dVar17 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
				misalign.x = (float)(auVar19._0_8_ * auVar23._0_8_ + auVar18._0_8_) * 0.001;
				misalign.y = (float)(dVar17 * auVar23._8_8_ + auVar18._8_8_) * 0.001;
			}
			__this_00 =  (*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
			if (((this == null) || (UVar25.x = aim.x + UVar24.x * range, UVar25.y = aim.y + UVar24.y * range, UVar25.z = aim.z + UVar24.z * range, Wardraft_Dev_AimHitSelfTest.Hold(__this_00,gun,UVar25,aim,eyeDist,misalign,(float)(extraout_d0 * 20.0 + -10.0), scoped,pMVar11), gun == null)) || (pUVar4 = UnityEngine_Component.get_transform(gun), pUVar4 == null)) goto LAB_028a138c;
			pUVar4 = UnityEngine_Transform.Find(pUVar4,"SightRear");
			pUVar5 = UnityEngine_Component.get_transform(gun);
			if ((pUVar5 == null) || (pUVar5 = UnityEngine_Transform.Find(pUVar5,"SightFront"), pUVar5 == null)) goto LAB_028a138c;
			UVar24 = UnityEngine_Transform.get_position(pUVar5);
			if (pUVar4 == null) goto LAB_028a138c;
			UVar25 = UnityEngine_Transform.get_position(pUVar4);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar16 = UVar24.x - UVar25.x;
			fVar20 = UVar24.y - UVar25.y;
			fVar21 = UVar24.z - UVar25.z;
			fVar22 = SQRT(fVar21 * fVar21 + fVar16 * fVar16 + fVar20 * fVar20);
			if (fVar22 <= 1e-05) {
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar16 = (pUVar12.zeroVector).x;
				fVar20 = (pUVar12.zeroVector).y;
				fVar21 = (pUVar12.zeroVector).z;
			}
			else {
				fVar16 = fVar16 / fVar22;
				fVar20 = fVar20 / fVar22;
				fVar21 = fVar21 / fVar22;
			}
			UVar24 = UnityEngine_Transform.get_position(pUVar4);
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar3 = Wardraft_Combat_Hitbox.get_Layer();
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			pMVar11 = 0x0;
			direction.y = fVar20;
			direction.x = fVar16;
			direction.z = fVar21;
			bVar2 = UnityEngine_Physics.Raycast(UVar24,direction,&UStack_d0,range + 5.0,1 << (ulong)(uVar3 & 0x1f),1);
			if (bVar2) {
				UStack_160.m_Point.z = UStack_d0.m_Point.z;
				UStack_160.m_Normal.x = UStack_d0.m_Normal.x;
				UStack_160.m_Point.x = UStack_d0.m_Point.x;
				UStack_160.m_Point.y = UStack_d0.m_Point.y;
				UStack_160.m_FaceID = UStack_d0.m_FaceID;
				UStack_160.m_Normal.y = UStack_d0.m_Normal.y;
				UStack_160.m_Normal.z = UStack_d0.m_Normal.z;
				UStack_160.m_UV.y = UStack_d0.m_UV.y;
				UStack_160.m_Collider = UStack_d0.m_Collider;
				UStack_160.m_Distance = UStack_d0.m_Distance;
				UStack_160.m_UV.x = UStack_d0.m_UV.x;
				bVar2 = Wardraft_Dev_AimHitSelfTest.OnPart(this,&UStack_160,head,pMVar11);
				if (!bVar2) goto LAB_028a0c90;
			}
			else {
		LAB_028a0c90:
				iStack_234 = iStack_234 + 1;
			}
			pSVar13 = this.hits;
			if (pSVar13 == null) goto LAB_028a138c;
			pSVar13._size = 0;
			pSVar13._version = pSVar13._version + 1;
			seed = (*(rng.klass.vtable)._6_Next.methodPtr) (rng,0,0x10000,(rng.klass.vtable)._6_Next.method);
			pSVar10 = (ulong)uVar15;
			pMVar11 = 0x0;
			Wardraft_Weapons_Gun.FireTestAimShot(gun,seed,(ushort)uVar15);
			if (pellets == 1) {
				pSVar13 = this.hits;
				if (pSVar13 == null) goto LAB_028a138c;
				if (0 < pSVar13._size) {
					System_Collections_Generic_List<RaycastHit>.get_Item(auStack_1d0,pSVar13,0,  Method_System_Collections_Generic_List<RaycastHit>_get_Item__);
					pSVar10 = (ulong)(uint)head;
					auStack_190._8_8_ = auStack_1d0._8_8_;
					auStack_190._16_8_ = auStack_1d0._16_8_;
					bVar2 = Wardraft_Dev_AimHitSelfTest.OnPart(this,auStack_190,head,pMVar11);
					iStack_238 = iStack_238 + (uint)bVar2;
				}
			}
			else {
				pSVar10 = auStack_f0;
				pMVar11 = 0x0;
				Wardraft_Weapons_Gun.GetAimRay(gun,&UStack_e0,pSVar10);
				p.z = UStack_e0.z;
				p.x = UStack_e0.x;
				p.y = UStack_e0.y;
				d.y = (float)auStack_f0._4_4_;
				d.x = (float)auStack_f0._0_4_;
				d.z = fStack_e8;
				method_00 = Wardraft_Dev_AimHitSelfTest_TypeInfo;
				if ((Wardraft_Dev_AimHitSelfTest_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				UVar24 = Wardraft_Dev_AimHitSelfTest.ClosestOnLine(p,d,aim,method_00);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar20 = UVar24.y - aim.y;
				fVar21 = UVar24.z - aim.z;
				fVar16 = UVar24.x - aim.x;
				fVar16 = SQRT(fVar21 * fVar21 + fVar16 * fVar16 + fVar20 * fVar20);
				if (fStack_240 <= fVar16) {
					fStack_240 = fVar16;
				}
				if (this.hits == null) goto LAB_028a138c;
				System_Collections_Generic_List<RaycastHit>.GetEnumerator(auStack_1d0,this.hits,  Method_System_Collections_Generic_List<RaycastHit>_GetEnumerator__);
				SStack_130._list = CONCAT44(auStack_1d0._4_4_,auStack_1d0._0_4_);
				uStack_118._4_4_ = fStack_1b4;
				uStack_118._0_4_ = fStack_1b8;
				uStack_110._4_4_ = fStack_1ac;
				uStack_110._0_4_ = fStack_1b0;
				iVar14 = 0;
				SStack_130._index = auStack_1d0._8_4_;
				SStack_130._version = auStack_1d0._12_4_;
				SStack_130._current = auStack_1d0._16_8_;
				iStack_108 = iStack_1a8;
				uStack_104 = uStack_1a4;
				iStack_f8 = (int)uStack_198;
				uStack_f4 = (undefined4)((ulong)uStack_198 >> 0x20);
				fStack_100 = (float)uStack_1a0;
				fStack_fc = (float)((ulong)uStack_1a0 >> 0x20);
				while (bVar2 = System_Collections_Generic_List_Enumerator<RaycastHit>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<RaycastHit>_MoveNext__), bVar2) {
					uStack_1dc._4_4_ = iStack_f8;
					uStack_1dc._0_4_ = fStack_fc;
					fStack_1e0 = fStack_100;
					apIStack_200[1] = uStack_118;
					apIStack_200[0] = SStack_130._current;
					apIStack_200[2] = uStack_110;
					pSVar10 = (ulong)(uint)head;
					bVar2 = Wardraft_Dev_AimHitSelfTest.OnPart(this,apIStack_200,head,pMVar11);
					iVar14 = iVar14 + (uint)bVar2;
				}
				System_Collections_Generic_List_Enumerator<RaycastHit>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<RaycastHit>_Dispose__);
				iStack_244 = iVar14 + iStack_244;
				iStack_248 = iStack_248 + pellets;
				if (fVar16 < 0.02) {
					iStack_238 = iStack_238 + 1;
				}
			}
			uVar15 = uVar15 + 1;
		} while (uVar15 != 100);
		ppSVar1 = &"head";
		if (!head) {
			ppSVar1 = &"chest";
		}
		arg1 = *ppSVar1;
		pSVar10 = "";
		if (1 < pellets) {
			pSVar6 = func_0x02600adc(object___TypeInfo,4);
			auStack_1d0._0_4_ = fStack_240 * 1000.0;
			pIVar7 = func_0x02600b74(float_TypeInfo,auStack_1d0);
			if (pSVar6 == null) goto LAB_028a138c;
			if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
			if ((int)pSVar6.Length == 0) goto LAB_028a1390;
			pSVar6[0] = pIVar7;
			func_0x026009b8(pSVar6.m_Items,pIVar7);
			iStack_204 = iStack_244;
			pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_204);
			if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
			if ((uint)pSVar6.Length < 2) goto LAB_028a1390;
			pSVar6[1] = pIVar7;
			func_0x026009b8(pSVar6.m_Items + 1,pIVar7);
			iStack_208 = iStack_248;
			pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_208);
			if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
			if ((uint)pSVar6.Length < 3) goto LAB_028a1390;
			pSVar6[2] = pIVar7;
			func_0x026009b8(pSVar6.m_Items + 2,pIVar7);
			if ((arg1 != null) && (lVar8 = func_0x02600b70(arg1,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
			if ((uint)pSVar6.Length < 4) goto LAB_028a1390;
			pSVar6[3] = arg1;
			func_0x026009b8(pSVar6.m_Items + 3,arg1);
			pSVar10 = System_String.Format(", pattern centre <= {0:F1} mm off, {1}/{2} pellets on the {3}",pSVar6);
		}
		pSVar6 = func_0x02600adc(object___TypeInfo,7);
		if (pSVar6 == null) {
		LAB_028a138c:
			ThrowNullReferenceException();
		}
		if ((key != null) && (lVar8 = func_0x02600b70(key,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) {
		LAB_028a1394:
			uVar9 = func_0x02600cac();
			FUN_02600b5c(uVar9,0);
		}
		if ((int)pSVar6.Length != 0) {
			pSVar6[0] = key;
			func_0x026009b8(pSVar6.m_Items,key);
			auStack_1d0._0_4_ = range;
			pIVar7 = func_0x02600b74(float_TypeInfo,auStack_1d0);
			if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
			if (1 < (uint)pSVar6.Length) {
				pSVar6[1] = pIVar7;
				func_0x026009b8(pSVar6.m_Items + 1,pIVar7);
				if ((arg1 != null) && (lVar8 = func_0x02600b70(arg1,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
				if (2 < (uint)pSVar6.Length) {
					pSVar6[2] = arg1;
					func_0x026009b8(pSVar6.m_Items + 2,arg1);
					iStack_204 = iStack_238;
					pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_204);
					if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
					if (3 < (uint)pSVar6.Length) {
						pSVar6[3] = pIVar7;
						func_0x026009b8(pSVar6.m_Items + 3,pIVar7);
						iStack_208 = 100;
						pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_208);
						if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
						if (4 < (uint)pSVar6.Length) {
							pSVar6[4] = pIVar7;
							func_0x026009b8(pSVar6.m_Items + 4,pIVar7);
							iStack_20c = iStack_234;
							pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_20c);
							if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
							if (5 < (uint)pSVar6.Length) {
								pSVar6[5] = pIVar7;
								func_0x026009b8(pSVar6.m_Items + 5,pIVar7);
								if ((pSVar10 != null) && (lVar8 = func_0x02600b70(pSVar10,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_028a1394;
								if (6 < (uint)pSVar6.Length) {
									pSVar6[6] = pSVar10;
									func_0x026009b8(pSVar6.m_Items + 6,pSVar10);
									pSVar10 = System_String.Format("{0} {1,3:F0} m {2}: {3}/{4} hits (old rear->front line would have missed {5}){6}",pSVar6);
									Wardraft_Dev_AimHitSelfTest.Check(this,iStack_238 == 100,pSVar10,pMVar11);
									fStack_210 = range;
									pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_210);
									iStack_214 = iStack_238;
									arg2 = func_0x02600b74(int_TypeInfo,&iStack_214);
									pSVar10 = System_String.Format(" {0:F0}m/{1}:{2}",pIVar7,arg1,arg2);
									if (line != null) {
										System_Text_StringBuilder.Append(line,pSVar10);
										return;
									}
									goto LAB_028a138c;
								}
							}
						}
					}
				}
			}
		}
		LAB_028a1390:
		ThrowIndexOutOfRangeException();
	}

	[IteratorStateMachine(typeof(AimHitSelfTest.<ScopeReticle>d__41))]
	private IEnumerator ScopeReticle(Gun gun)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AimHitSelfTest_<ScopeReticle>d__41_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_AimHitSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = gun;
		func_0x026009b8(&__this_00[1].monitor,gun);
		return __this_00;
	}

	[IteratorStateMachine(typeof(AimHitSelfTest.<Moving>d__42))]
	private IEnumerator Moving(Gun gun, string key, bool scoped, bool pistol, int pellets, Random rng)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AimHitSelfTest_<Moving>d__42_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[2].klass = gun;
		func_0x026009b8(__this_00 + 2,gun);
		*(System_String_o **)&__this_00[2].field_0x10 = key;
		func_0x026009b8(&__this_00[2].field_0x10,key);
		*(bool *)((long)&__this_00[2].monitor + 1) = scoped;
		*(bool *)&__this_00[2].monitor = pistol;
		*(int *)((long)&__this_00[2].monitor + 4) = pellets;
		*(System_Random_o **)&__this_00[1].field_0x10 = rng;
		func_0x026009b8(&__this_00[1].field_0x10,rng);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_RaycastHit__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<RaycastHit>_TypeInfo,method);
		System_Collections_Generic_List<RaycastHit>.ctor(__this_00, Method_System_Collections_Generic_List<RaycastHit>__ctor__);
		this.hits = __this_00;
		func_0x026009b8(&this.hits,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		System_String_array *pSVar1;
		System_String_array **ppSVar2;
		System_Single_array *array;
		System_Single_array **ppSVar3;
		Wardraft_Dev_AimHitSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_AimHitSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields,"");
		pSVar1 = func_0x02600adc(string___TypeInfo,10);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = "Glock";
				func_0x026009b8(pSVar1.m_Items);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1] = "TEC9";
					func_0x026009b8(pSVar1.m_Items + 1);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2] = "StoatA2";
						func_0x026009b8(pSVar1.m_Items + 2);
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3] = "WrenPDW";
							func_0x026009b8(pSVar1.m_Items + 3);
							if (4 < (uint)pSVar1.Length) {
								pSVar1[4] = "Hornet50";
								func_0x026009b8(pSVar1.m_Items + 4);
								if (5 < (uint)pSVar1.Length) {
									pSVar1[5] = "MartenC5";
									func_0x026009b8(pSVar1.m_Items + 5);
									if (6 < (uint)pSVar1.Length) {
										pSVar1[6] = "Taiga39";
										func_0x026009b8(pSVar1.m_Items + 6);
										if (7 < (uint)pSVar1.Length) {
											pSVar1[7] = "Harrow12";
											func_0x026009b8(pSVar1.m_Items + 7);
											if (8 < (uint)pSVar1.Length) {
												pSVar1[8] = "Osprey50";
												func_0x026009b8(pSVar1.m_Items + 8);
												if (9 < (uint)pSVar1.Length) {
													pSVar1[9] = "Badger";
													func_0x026009b8();
													ppSVar2 = &Wardraft_Dev_AimHitSelfTest.Keys;
													*ppSVar2 = pSVar1;
													func_0x026009b8(ppSVar2,pSVar1);
													array = func_0x02600adc(float___TypeInfo,4);
													System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_634C8DFE59F1B4875E833CA3F96B719F4F749C635DEEBCCB1B8E9ED198FEF57C);
													ppSVar3 = &Wardraft_Dev_AimHitSelfTest.Ranges;
													*ppSVar3 = array;
													func_0x026009b8(ppSVar3,array);
													pWVar4 = Wardraft_Dev_AimHitSelfTest_TypeInfo.static_fields;
													(pWVar4.Base).x = 0.0;
													(pWVar4.Base).y = 700.0;
													(pWVar4.Base).z = 0.0;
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
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

