// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class ThrowLandingSelfTest.Throw // TypeDefIndex: 1497
{
	// Fields
	public Grabbable g; // 0x10
	public string what; // 0x18
	public Vector3 start; // 0x20
	public float floorY; // 0x2C
	public bool onMap; // 0x30
	public bool landed; // 0x31
	public float still; // 0x34
	public bool done; // 0x38
	public float energyAtHit; // 0x3C
	public float maxGain; // 0x40
	public bool dragChanged; // 0x44

	// Methods

	public void .ctor()
	{
		this.maxGain = -3.4028235e+38;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ThrowLandingSelfTest.<SeatMag>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1498
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Grabbable gun; // 0x20
	public ThrowLandingSelfTest <>4__this; // 0x28
	public Transform root; // 0x30
	private MagazineWell <well>5__2; // 0x38
	private Magazine <mag>5__3; // 0x40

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
		Wardraft_Dev_ThrowLandingSelfTest_o *pWVar1;
		bool bVar2;
		Wardraft_Weapons_MagazineWell_o *pWVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_Object_o *pUVar4;
		System_String_o *key;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Dev_ThrowLandingSelfTest_o *__this_01;
		Wardraft_Interaction_Grabbable_o *__this_02;
		MethodInfo *in_x3;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar6;
		Wardraft_Weapons_MagazineWell_o **ppWVar7;
		Wardraft_Weapons_Magazine_o *pWVar8;
		int index;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Vector3_o pos;
		UnityEngine_Quaternion_o rot;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (this._well_5__2 != null) {
				Wardraft_Weapons_MagazineWell.InsertFromNetwork(this._well_5__2,this._mag_5__3);
				if (this._well_5__2 != null) {
					Wardraft_Weapons_MagazineWell.FinishSeating(this._well_5__2);
					return false;
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			pWVar1 = this.__4__this;
			this.__1__state = -1;
			if (this.gun != null) {
				pWVar3 =  UnityEngine_Component.GetComponentInChildren<object>(this.gun,  Method_UnityEngine_Component_GetComponentInChildren<MagazineWell>__);
				ppWVar7 = &this._well_5__2;
				*ppWVar7 = pWVar3;
				func_0x026009b8(ppWVar7,pWVar3);
				pWVar3 = *ppWVar7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar3,null);
				if (bVar2) {
					return false;
				}
				if (*ppWVar7 != null) {
					pWVar8 = (*ppWVar7)._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
					if (bVar2) {
						return false;
					}
					__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
					if ((__this_00 != null) && (pWVar6 = __this_00.items, pWVar6 != null)) {
						index = 0;
						do {
							if ((int)pWVar6.Length <= index) {
								return false;
							}
							pUVar4 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,index);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
							pUVar9 = 0x0;
							if (bVar2) {
								if (pUVar4 == null) break;
								pUVar9 =  UnityEngine_GameObject.GetComponent<object>(pUVar4,  Method_UnityEngine_GameObject_GetComponent<Magazine>__);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
							if (!bVar2) {
								if ((pUVar9 == null) || (*ppWVar7 == null)) break;
								pUVar4 = pUVar9[1].monitor;
								pUVar9 = (*ppWVar7).acceptedType;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar4,pUVar9);
								if (!bVar2) {
									key = Wardraft_Network_Items_ItemPrefabLibrary.Key(__this_00,index);
									if ((*ppWVar7 != null) && (pUVar5 = (*ppWVar7).socket, pUVar5 != null)) {
										pos = UnityEngine_Transform.get_position(pUVar5);
										if ((*ppWVar7 != null) && (((pUVar5 = (*ppWVar7).socket, pUVar5 != 0x0 && (rot = UnityEngine_Transform.get_rotation(pUVar5), pWVar1 != null)) && (__this_02 = Wardraft_Dev_ThrowLandingSelfTest.Make(__this_01,key,pos,rot,this.root,in_x3), __this_02 != null)))) {
											pWVar8 =  UnityEngine_Component.GetComponent<object>(__this_02,  Method_UnityEngine_Component_GetComponent<Magazine>__);
											this._mag_5__3 = pWVar8;
											func_0x026009b8();
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											this.__1__state = 1;
											return true;
										}
									}
									break;
								}
							}
							pWVar6 = __this_00.items;
							index = index + 1;
						} while (pWVar6 != null);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ThrowLandingSelfTest_<SeatMag>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class ThrowLandingSelfTest.<Test>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1499
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ThrowLandingSelfTest <>4__this; // 0x20
	private Transform <root>5__2; // 0x28
	private GameObject <handGo>5__3; // 0x30
	private HandGrabber <hand>5__4; // 0x38
	private List<ThrowLandingSelfTest.Throw> <throws>5__5; // 0x40
	private int <rescues0>5__6; // 0x48
	private int <depen0>5__7; // 0x4C
	private float <t0>5__8; // 0x50
	private Grabbable <g>5__9; // 0x58
	private Grabbable <t>5__10; // 0x60
	private float <comNoMag>5__11; // 0x68
	private List.Enumerator<ThrowLandingSelfTest.Throw> <>7__wrap11; // 0x70
	private Vector3 <o>5__13; // 0x88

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
		if ((this.__1__state != 5) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		undefined1 auVar3 [12];
		UnityEngine_Vector3_o *pUVar4;
		MethodInfo *pMVar5;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		int iVar9;
		int iVar10;
		undefined8 uVar11;
		UnityEngine_GameObject_o *pUVar12;
		Wardraft_Dev_PhysicsEditProbe_o *pWVar13;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		Il2CppObject *pIVar14;
		System_Object_array *pSVar15;
		UnityEngine_WaitForFixedUpdate_o *pUVar16;
		long lVar17;
		Il2CppObject *pIVar18;
		System_Collections_Generic_List_ThrowLandingSelfTest_Throw__o *pSVar19;
		UnityEngine_Transform_o *pUVar20;
		UnityEngine_Transform_o *pUVar21;
		System_Collections_IEnumerator_o *pSVar22;
		System_String_o *pSVar23;
		System_String_o *pSVar24;
		UnityEngine_Object_o *pUVar25;
		Il2CppObject *pIVar26;
		Wardraft_Dev_ThrowLandingSelfTest_c *pWVar27;
		Wardraft_Dev_ThrowLandingSelfTest_o *__this_01;
		System_String_array *values;
		UnityEngine_Collider_o *pUVar28;
		Wardraft_Dev_ThrowLandingSelfTest_o *__this_02;
		undefined8 uVar29;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_13;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_14;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_15;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_16;
		MethodInfo *in_x3;
		MethodInfo *pMVar30;
		UnityEngine_Vector3_StaticFields *pUVar31;
		UnityEngine_Vector3_o *pUVar32;
		Wardraft_Interaction_ItemWorldGuard_StaticFields *pWVar33;
		Wardraft_Dev_ThrowLandingSelfTest_StaticFields *pWVar34;
		ulong uVar35;
		System_String_o **ppSVar36;
		Wardraft_Dev_ThrowLandingSelfTest_Throw_array *pWVar37;
		Wardraft_Interaction_HandGrabber_o *pWVar38;
		uint uVar39;
		UnityEngine_Object_o *pUVar40;
		Wardraft_Interaction_Grabbable_o *pWVar41;
		System_Text_StringBuilder_o *pSVar42;
		System_ValueTuple_string__float__o *pSVar43;
		UnityEngine_Rigidbody_o *pUVar44;
		System_String_o *pSVar45;
		UnityEngine_Object_c *pUVar46;
		uint uVar47;
		Wardraft_Dev_ThrowLandingSelfTest_Throw_o *pWVar48;
		float *pfVar49;
		Wardraft_Dev_ThrowLandingSelfTest_o *__this_03;
		ulong uVar50;
		System_ValueTuple_string__float__array *pSVar51;
		float fVar52;
		float fVar53;
		undefined4 uVar54;
		float in_s1;
		undefined4 uVar55;
		undefined4 uVar56;
		float in_s2;
		undefined4 uVar57;
		undefined8 uVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		float fVar65;
		UnityEngine_Vector3_o pos;
		UnityEngine_Vector3_o UVar66;
		UnityEngine_Vector3_o UVar67;
		UnityEngine_Vector3_o UVar68;
		UnityEngine_Vector3_o UVar69;
		UnityEngine_Vector3_o pos_00;
		UnityEngine_Vector3_o pos_01;
		UnityEngine_Vector3_o hand;
		UnityEngine_Vector3_o hand_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o pos_02;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o pos_03;
		UnityEngine_Quaternion_o UVar70;
		undefined1 auVar71 [16];
		float fStack_1c0;
		float fStack_1bc;
		float fStack_1b8;
		int iStack_190;
		undefined8 uStack_180;
		float fStack_150;
		float fStack_14c;
		undefined1 auStack_148 [8];
		float fStack_140;
		float fStack_13c;
		Wardraft_Dev_ThrowLandingSelfTest_Throw_o *pWStack_138;
		undefined1 auStack_130 [8];
		float fStack_128;
		float fStack_124;
		Wardraft_Dev_ThrowLandingSelfTest_Throw_o *pWStack_120;
		float fStack_114;
		long lStack_110;
		Wardraft_Dev_ThrowLandingSelfTest__Test_d__29_o **ppWStack_108;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		UnityEngine_RaycastHit_o UStack_e0;
		Wardraft_Dev_ThrowLandingSelfTest__Test_d__29_o *pWStack_a8;

		auVar71._8_8_ = method;
		auVar71._0_8_ = this;
		pWStack_a8 = this;
		uVar29 = auVar71._8_8_;
		uVar11 = auVar71._0_8_;
		ppWStack_108 = &pWStack_a8;
		SStack_100._list = 0x0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._current = 0x0;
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
		lStack_110 = 0;
		if (0xb < (uint)this.__1__state) {
			UStack_e0.m_UV.y = 0.0;
			UStack_e0.m_Collider = 0;
			UStack_e0.m_UV.x = 0.0;
			UStack_e0.m_Distance = 0.0;
			UStack_e0.m_FaceID = 0;
			UStack_e0.m_Normal.y = 0.0;
			UStack_e0.m_Normal.z = 0.0;
			UStack_e0.m_Point.z = 0.0;
			UStack_e0.m_Normal.x = 0.0;
			UStack_e0.m_Point.x = 0.0;
			UStack_e0.m_Point.y = 0.0;
			SStack_100._current = 0x0;
			SStack_100._index = 0;
			SStack_100._version = 0;
			SStack_100._list = 0x0;
			lStack_110 = 0;
			bVar6 = false;
			goto LAB_02b44de8;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar29 = extraout_x1;
			}
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar29 = extraout_x1_01;
			}
			pWVar27 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo;
			Wardraft_Dev_ThrowLandingSelfTest._Running_k__BackingField = true;
			if (__this_03 == null) {
				ThrowNullReferenceException(pWVar27,uVar29);
			}
			__this_03.failures = 0;
			pSVar42 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar42,"=== Throw + landing self-test (plain physics) ===\n");
			__this_03.report = pSVar42;
			func_0x026009b8(&__this_03.report,pSVar42);
			pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar12,"__ThrowLandingTest");
			pUVar20 = UnityEngine_GameObject.get_transform(pUVar12);
			pWStack_a8._root_5__2 = pUVar20;
			func_0x026009b8();
			pUVar12 = UnityEngine_Component.get_gameObject(pWStack_a8._root_5__2);
			pWVar13 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<PhysicsEditProbe>__);
			__this_03.probe = pWVar13;
			func_0x026009b8();
			pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar12,"TestHand");
			pWStack_a8._handGo_5__3 = pUVar12;
			func_0x026009b8(&pWStack_a8._handGo_5__3,pUVar12);
			pUVar20 = UnityEngine_GameObject.get_transform(pWStack_a8._handGo_5__3);
			pIVar14 = 0x0;
			UnityEngine_Transform.SetParent(pUVar20,pWStack_a8._root_5__2,false);
			pWVar38 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8._handGo_5__3,  Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
			pWStack_a8._hand_5__4 = pWVar38;
			func_0x026009b8();
			UnityEngine_Behaviour.set_enabled(pWStack_a8._hand_5__4,false);
			__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			pSVar51 = Wardraft_Dev_ThrowLandingSelfTest.Items;
			if (0 < (int)pSVar51.Length) {
				uVar50 = 0;
				uVar35 = pSVar51.Length & 0xffffffff;
				pfVar49 = &pSVar51[0].Item2;
				do {
					fVar59 = *pfVar49;
					if (0.0 <= fVar59) {
						pSVar24 = ((pfVar49 + -2)).Item1;
						iVar9 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,pSVar24);
						pUVar12 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,iVar9);
						pUVar44 =  UnityEngine_GameObject.GetComponent<object>(pUVar12, Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
						fVar60 = UnityEngine_Rigidbody.get_mass(pUVar44);
						fVar62 = UnityEngine_Rigidbody.get_mass(pUVar44);
						auStack_130._0_4_ = fVar62;
						pIVar18 = func_0x02600b74(float_TypeInfo,auStack_130);
						auStack_148._0_4_ = fVar59;
						pIVar14 = func_0x02600b74(float_TypeInfo,auStack_148);
						pSVar24 = System_String.Format("{0} mass {1} kg (real ~{2})",pSVar24,pIVar18,pIVar14);
						Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,ABS(fVar60 - fVar59) < 0.01,pSVar24,pIVar14);
					}
					uVar39 = (uint)pSVar51.Length;
					uVar35 = (ulong)uVar39;
					uVar50 = uVar50 + 1;
					pfVar49 = pfVar49 + 4;
				} while ((long)uVar50 < (long)(int)uVar39);
			}
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar34 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
			fVar62 = (pWVar34.Origin).x;
			fVar60 = (pWVar34.Origin).y;
			fVar59 = (pWVar34.Origin).z;
			pWVar27 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo;
			pos.x = fVar62 + 0.0;
			pos.y = fVar60 + 50.0;
			pos.z = fVar59 + -60.0;
			pWVar41 = Wardraft_Dev_ThrowLandingSelfTest.Make(pWVar27,"Harrow12",pos, UnityEngine_Quaternion.identityQuaternion, pWStack_a8._root_5__2,pIVar14);
			pWStack_a8._g_5__9 = pWVar41;
			func_0x026009b8();
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			bVar6 = true;
			pWStack_a8.__1__state = 1;
			goto LAB_02b44de8;
		case 1:
			this.__1__state = -1;
			if (this._g_5__9 == null) {
				ThrowNullReferenceException(uVar11,uVar29);
			}
			pUVar44 = this._g_5__9.body;
			if (pUVar44 == null) {
				ThrowNullReferenceException(uVar11,uVar29);
			}
			FUN_054ae9cc(pUVar44,0);
			auStack_130._0_4_ = in_s2 * 100.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,auStack_130);
			pSVar24 = System_String.Format("Harrow 12 centre of mass at z {0:F1} cm: front of the receiver (steel barrel + tube vs light stock), not the middle of the boxes",pIVar14);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,-0.1 < in_s2 && in_s2 < 0.06,pSVar24,in_x3);
			fVar59 = UnityEngine_Rigidbody.get_drag(pUVar44);
			if ((fVar59 == 0.0) && (fVar59 = UnityEngine_Rigidbody.get_angularDrag(pUVar44), fVar59 == 0.5))
			{
				iVar9 = UnityEngine_Rigidbody.get_interpolation(pUVar44);
				bVar6 = iVar9 == 1;
			}
			else {
				bVar6 = false;
			}
			fVar59 = UnityEngine_Rigidbody.get_drag(pUVar44);
			auStack_130._0_4_ = fVar59;
			pIVar14 = func_0x02600b74(float_TypeInfo,auStack_130);
			auStack_148._0_4_ = UnityEngine_Rigidbody.get_angularDrag(pUVar44);
			pIVar18 = func_0x02600b74(float_TypeInfo,auStack_148);
			fStack_114 = (float)UnityEngine_Rigidbody.get_interpolation(pUVar44);
			pIVar26 =  func_0x02600b74(UnityEngine_RigidbodyInterpolation_TypeInfo,&fStack_114);
			pSVar24 = System_String.Format("drag {0}, angular drag {1}, interpolation {2}",pIVar14,pIVar18,pIVar26);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,pSVar24,pIVar26);
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar34 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
			fVar62 = (pWVar34.Origin).x;
			fVar60 = (pWVar34.Origin).y;
			fVar59 = (pWVar34.Origin).z;
			pWVar27 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo;
			pos_00.x = fVar62 + 2.0;
			pos_00.y = fVar60 + 50.0;
			pos_00.z = fVar59 + -60.0;
			pWVar41 = Wardraft_Dev_ThrowLandingSelfTest.Make(pWVar27,"Taiga39",pos_00,UnityEngine_Quaternion.identityQuaternion, pWStack_a8._root_5__2,pIVar26);
			pWStack_a8._t_5__10 = pWVar41;
			func_0x026009b8();
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar9 = 2;
			break;
		case 2:
			this.__1__state = -1;
			if (this._t_5__10 == null) {
				ThrowNullReferenceException(uVar11,uVar29);
			}
			pUVar44 = this._t_5__10.body;
			if (pUVar44 == null) {
				ThrowNullReferenceException(0,uVar29);
			}
			FUN_054ae9cc(pUVar44,0);
			pWStack_a8._comNoMag_5__11 = in_s1;
			pSVar22 = Wardraft_Dev_ThrowLandingSelfTest.SeatMag(__this_03,pWStack_a8._t_5__10,pWStack_a8._root_5__2,in_x3);
			pWStack_a8.__2__current = pSVar22;
			func_0x026009b8();
			iVar9 = 3;
			break;
		case 3:
			this.__1__state = -1;
			if (this._t_5__10 == null) {
				ThrowNullReferenceException(0,uVar29);
			}
			pIVar14 = UnityEngine_Component.GetComponentInChildren<object>(this._t_5__10,  Method_UnityEngine_Component_GetComponentInChildren<MagazineWell>__);
			if (pIVar14 == null) {
				pUVar40 = 0x0;
			}
			else {
				pUVar40 = pIVar14[6].monitor;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar40,null);
			if (bVar6) {
				pUVar44 = pWStack_a8._t_5__10.body;
				FUN_054ae9cc(pUVar44,0);
				fVar59 = pWStack_a8._comNoMag_5__11;
				bVar6 = in_s1 < fVar59 + -0.003;
			}
			else {
				fVar59 = pWStack_a8._comNoMag_5__11;
				bVar6 = false;
			}
			fVar60 = 100.0;
			auStack_130._0_4_ = fVar59 * 100.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,auStack_130);
			pUVar44 = pWStack_a8._t_5__10.body;
			FUN_054ae9cc(pUVar44,0);
			auStack_148._0_4_ = fVar60 * 100.0;
			pIVar18 = func_0x02600b74(float_TypeInfo,auStack_148);
			pMVar30 = 0x0;
			pSVar24 = System_String.Format("Taiga 39: a seated mag lowers the centre of mass ({0:F1} → {1:F1} cm)",pIVar14,pIVar18);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,pSVar24,pMVar30);
			pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(pWStack_a8._t_5__10,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			uVar39 = (uint)pSVar15.Length;
			if ((int)uVar39 < 1) {
				bVar6 = false;
			}
			else {
				bVar6 = false;
				uVar47 = 0;
				do {
					pUVar40 = pSVar15[(int)uVar47];
					pSVar24 = UnityEngine_Object.get_name(pUVar40);
					bVar7 = System_String.op_Equality(pSVar24,"SeatedMagazineCollider");
					if ((bVar7) && (bVar7 = UnityEngine_Collider.get_enabled(pUVar40), bVar7)) {
						pUVar40 =  UnityEngine_Collider.get_attachedRigidbody(pUVar40);
						pUVar25 = pWStack_a8._t_5__10.body;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar7 = UnityEngine_Object.op_Equality(pUVar40,pUVar25);
						bVar6 = (bool)(bVar6 | bVar7);
					}
					uVar39 = (uint)pSVar15.Length;
					uVar47 = uVar47 + 1;
				} while ((int)uVar47 < (int)uVar39);
			}
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,"the seated mag is one of the gun's colliders while it lies loose",pMVar30);
			Wardraft_Interaction_Grabbable.BeginInteract(pWStack_a8._t_5__10,pWStack_a8._hand_5__4);
			pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(pWStack_a8._t_5__10,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			uVar39 = (uint)pSVar15.Length;
			if ((int)uVar39 < 1) {
				bVar6 = true;
			}
			else {
				uVar47 = 0;
				bVar6 = true;
				do {
					pUVar40 = pSVar15[(int)uVar47];
					pSVar24 = UnityEngine_Object.get_name(pUVar40);
					bVar7 = System_String.op_Equality(pSVar24,"SeatedMagazineCollider");
					if (bVar7) {
						bVar7 = UnityEngine_Collider.get_enabled(pUVar40);
						bVar6 = (bool)(bVar6 & !bVar7);
					}
					uVar39 = (uint)pSVar15.Length;
					uVar47 = uVar47 + 1;
				} while ((int)uVar47 < (int)uVar39);
			}
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,"... and off while held (never touches the player)",pMVar30);
			pWVar41 = pWStack_a8._t_5__10;
			pWVar38 = pWStack_a8._hand_5__4;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar41,pWVar38,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pUVar40 =  UnityEngine_Component.get_gameObject(pWStack_a8._g_5__9);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar40);
			pUVar40 =  UnityEngine_Component.get_gameObject(pWStack_a8._t_5__10);
			UnityEngine_Object.Destroy(pUVar40);
			pWStack_a8._g_5__9 = 0x0;
			func_0x026009b8(&pWStack_a8._g_5__9,0);
			pWStack_a8._t_5__10 = 0x0;
			func_0x026009b8(&pWStack_a8._t_5__10,0);
			UVar69 = Wardraft_Interaction_ThrowPhysics.ReleaseVelocity((UnityEngine_Vector3_o)(ZEXT412(0x42200000) << 0x40), UnityEngine_Vector3.zeroVector,0.9);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar66 = Wardraft_Interaction_ThrowPhysics.ReleaseVelocity((UnityEngine_Vector3_o)(ZEXT412(0x42200000) << 0x40), UnityEngine_Vector3.zeroVector,3.5);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar59 = SQRT(UVar69.z * UVar69.z + UVar69.x * UVar69.x + UVar69.y * UVar69.y);
			auStack_130._0_4_ = fVar59;
			pIVar14 = func_0x02600b74(float_TypeInfo,auStack_130);
			fVar60 = SQRT(UVar66.z * UVar66.z + UVar66.x * UVar66.x + UVar66.y * UVar66.y);
			auStack_148._0_4_ = fVar60;
			pIVar18 = func_0x02600b74(float_TypeInfo,auStack_148);
			pMVar30 = 0x0;
			pSVar24 = System_String.Format("max cap by mass: pistol {0:F1} m/s, shotgun {1:F1} m/s",pIVar14,pIVar18);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,fVar60 < fVar59 + -3.0,pSVar24,pMVar30);
			hand.z = 3.0;
			hand.x = 0.0;
			hand.y = 1.0;
			UVar69 = Wardraft_Interaction_ThrowPhysics.ReleaseVelocity(hand,UnityEngine_Vector3.zeroVector,3.5);
			fVar59 = UVar69.y + -1.0;
			fVar60 = UVar69.z + -3.0;
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,fVar60 * fVar60 + UVar69.x * UVar69.x + fVar59 * fVar59 < 9.9999994e-11, "a normal throw = the real hand velocity (no multiplier, no smoothing added)",pMVar30);
			hand_00.z = 10.0;
			hand_00.x = 0.0;
			hand_00.y = 1.0;
			UVar69 = Wardraft_Interaction_ThrowPhysics.ReleaseVelocity(hand_00,(UnityEngine_Vector3_o)(ZEXT412(0x40e00000) << 0x40),3.5);
			fVar59 = UVar69.y + -1.0;
			fVar60 = UVar69.z + -10.0;
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,fVar60 * fVar60 + UVar69.x * UVar69.x + fVar59 * fVar59 < 1e-06, "the player's own movement is inherited",pMVar30);
			pSVar19 =  func_0x02600c80(System_Collections_Generic_List<ThrowLandingSelfTest_Throw>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar19,  Method_System_Collections_Generic_List<ThrowLandingSelfTest_Throw>__ctor__);
			pWStack_a8._throws_5__5 = pSVar19;
			func_0x026009b8(&pWStack_a8._throws_5__5,pSVar19);
			iStack_190 = 0;
			do {
				if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar34 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
				fVar62 = (pWVar34.Origin).x;
				fVar60 = (pWVar34.Origin).y;
				fVar59 = (pWVar34.Origin).z;
				pUVar40 = UnityEngine_GameObject.CreatePrimitive(3);
				ppSVar36 = &"Concrete";
				if (iStack_190 != 0) {
					ppSVar36 = &"Snow";
				}
				UnityEngine_Object.set_name(pUVar40,*ppSVar36);
				pUVar20 = UnityEngine_GameObject.get_transform(pUVar40);
				pUVar21 = 0x0;
				pMVar30 = 0x0;
				UnityEngine_Transform.SetParent(pUVar20,pWStack_a8._root_5__2,false);
				pUVar20 = UnityEngine_GameObject.get_transform(pUVar40);
				fVar60 = fVar60 + 0.0;
				fVar59 = fVar59 + 0.0;
				fVar62 = (float)iStack_190 * 120.0 + fVar62;
				value.z = fVar59 + 25.0;
				value.y = fVar60 + -0.5;
				value.x = fVar62 + 0.0;
				UnityEngine_Transform.set_position(pUVar20,value);
				pUVar20 = UnityEngine_GameObject.get_transform(pUVar40);
				value_00.z = 80.0;
				value_00.x = 110.0;
				value_00.y = 1.0;
				UnityEngine_Transform.set_localScale(pUVar20,value_00);
				pIVar14 = UnityEngine_GameObject.AddComponent<object>(pUVar40,  Method_UnityEngine_GameObject_AddComponent<ImpactSurface>__);
				iVar9 = 0;
				uVar54 = 4;
				if (iStack_190 == 0) {
					uVar54 = 1;
				}
				*(undefined4 *)&pIVar14[2].klass = uVar54;
				pWVar38 = extraout_x1_13;
				do {
					if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar38 = extraout_x1_14;
					}
					pSVar51 = Wardraft_Dev_ThrowLandingSelfTest.Items;
					if (0 < (int)pSVar51.Length) {
						fVar52 = (float)iVar9;
						uVar50 = 0;
						uVar35 = pSVar51.Length & 0xffffffff;
						pSVar43 = pSVar51.m_Items;
						fVar61 = fVar59 + fVar52 * 22.0;
						do {
							pSVar24 = pSVar43.Item1;
							euler.y = fVar52 * 70.0 * 0.017453292;
							euler.x = fVar52 * 35.0 * 0.017453292;
							euler.z = fVar52 * 50.0 * 0.017453292;
							UVar70 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
							pUVar21 = pWStack_a8._root_5__2;
							fVar65 = fVar62 + fVar52 * 3.0 + (float)(int)uVar50 * 10.0 + -50.0;
							pos_02.y = fVar60 + 1.5;
							pos_02.x = fVar65;
							pos_02.z = fVar61;
							pWVar41 = Wardraft_Dev_ThrowLandingSelfTest.Make(__this_01,pSVar24,pos_02,UVar70,pUVar21,pMVar30);
							pSVar19 = pWStack_a8._throws_5__5;
							pWVar48 =  func_0x02600c80(Wardraft_Dev_ThrowLandingSelfTest_Throw_TypeInfo);
							pWVar48.maxGain = -3.4028235e+38;
							System_Object.ctor(pWVar48);
							pWVar48.g = pWVar41;
							func_0x026009b8(&pWVar48.g,pWVar41);
							(pWVar48.start).x = fVar65;
							(pWVar48.start).y = fVar60 + 1.5;
							(pWVar48.start).z = fVar61;
							pWVar48.floorY = fVar60;
							values = func_0x02600adc(string___TypeInfo,5);
							values[0] = pSVar24;
							func_0x026009b8(values.m_Items,pSVar24);
							values[1] = " on ";
							func_0x026009b8();
							pSVar24 = UnityEngine_Object.get_name(pUVar40);
							values[2] = pSVar24;
							func_0x026009b8();
							values[3] = ", ";
							func_0x026009b8();
							if (iVar9 == 0) {
								ppSVar36 = &"capped max throw";
							}
							else {
								ppSVar36 = &"gentle drop";
								if (iVar9 == 1) {
									ppSVar36 = &"hard throw";
								}
							}
							values[4] = *ppSVar36;
							func_0x026009b8();
							pSVar24 = System_String.Concat(values);
							pWVar48.what = pSVar24;
							func_0x026009b8();
							pMVar5 = Method_System_Collections_Generic_List<ThrowLandingSelfTest_Throw>_Add__;
							pWVar37 = pSVar19._items;
							pSVar19._version = pSVar19._version + 1;
							uVar39 = pSVar19._size;
							if (uVar39 < (uint)pWVar37.Length) {
								pSVar19._size = uVar39 + 1;
								pWVar37[(int)uVar39] = pWVar48;
								func_0x026009b8(pWVar37.m_Items + (int)uVar39,pWVar48);
								pWVar38 = extraout_x1_15;
							}
							else {
								pUVar21 = *(UnityEngine_Transform_o **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<object>.AddWithResize(pSVar19, pWVar48,pUVar21);
								pWVar38 = extraout_x1_16;
							}
							uVar39 = (uint)pSVar51.Length;
							uVar35 = (ulong)uVar39;
							uVar50 = uVar50 + 1;
							pSVar43 = pSVar43 + 1;
						} while ((long)uVar50 < (long)(int)uVar39);
					}
					iVar9 = iVar9 + 1;
				} while (iVar9 != 3);
				iStack_190 = iStack_190 + 1;
			} while (iStack_190 != 2);
			pUVar20 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,pWVar38,pUVar21);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar20,null);
			if (bVar6) {
				UVar69 = UnityEngine_Transform.get_position(pUVar20);
				fStack_1c0 = UVar69.z;
				fStack_1bc = UVar69.y;
				fStack_1b8 = UVar69.x;
			}
			else {
				pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_1b8 = (pUVar31.zeroVector).x;
				fStack_1bc = (pUVar31.zeroVector).y;
				fStack_1c0 = (pUVar31.zeroVector).z;
			}
			iVar9 = 0;
			uVar39 = 0;
			do {
				auVar1._4_8_ = 0;
				auVar1._0_4_ = (float)(int)uVar39 * 15.0 * 0.017453292;
				UVar70 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
				UVar69 = UnityEngine_Quaternion.op_Multiply(UVar70,UnityEngine_Vector3.forwardVector);
				pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar62 = (pUVar31.upVector).x;
				fVar59 = (pUVar31.upVector).y;
				fVar60 = (pUVar31.upVector).z;
				if (cRam0000000005e09130 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09130 = '\x01';
					pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				UVar66 = pUVar31.downVector;
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar10 = Wardraft_Interaction_ItemPlacement.get_WorldMask();
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar52 = (float)(uVar39 % 3) + (float)(uVar39 % 3) + 3.0;
				origin.x = fStack_1b8 + fVar52 * UVar69.x + fVar62 * 3.0;
				origin.y = fStack_1bc + fVar52 * UVar69.y + fVar59 * 3.0;
				origin.z = fStack_1c0 + fVar52 * UVar69.z + fVar60 * 3.0;
				pMVar30 = 0x0;
				bVar6 = UnityEngine_Physics.Raycast(origin,UVar66,&UStack_e0,8.0,iVar10,1);
				if (bVar6) {
					pUVar28 = UnityEngine_RaycastHit.get_collider(&UStack_e0);
					fVar59 = (float)Wardraft_Effects_ImpactSurface.Of(pUVar28,1);
					pUVar28 = UnityEngine_RaycastHit.get_collider(&UStack_e0);
					if (pUVar28 == null) {
		code_r0x02b449b4:
						if (((uint)fVar59 | 4) != 4) goto code_r0x02b44d54;
					}
					else if (((pUVar28.klass._2).naturalAligment < (byte)UnityEngine_TerrainCollider_TypeInfo[0x130]) || ((pUVar28.klass._2).typeHierarchy [(ulong)(byte)UnityEngine_TerrainCollider_TypeInfo[0x130] - 1] != UnityEngine_TerrainCollider_TypeInfo)) goto code_r0x02b449b4;
					lVar17 = func_0x02600adc(string___TypeInfo,4);
					*(System_String_o **)(lVar17 + 0x20) = "Glock";
					func_0x026009b8();
					*(System_String_o **)(lVar17 + 0x28) = "MartenC5";
					func_0x026009b8();
					*(System_String_o **)(lVar17 + 0x30) = "Harrow12";
					func_0x026009b8();
					*(System_String_o **)(lVar17 + 0x38) = "GlockMag";
					func_0x026009b8();
					if (0 < (int)*(ulong *)(lVar17 + 0x18)) {
						uVar50 = 0;
						uVar35 = *(ulong *)(lVar17 + 0x18) & 0xffffffff;
						do {
							pSVar24 = *(System_String_o **)(lVar17 + 0x20 + uVar50 * 8);
							UVar69 = UnityEngine_RaycastHit.get_point(&UStack_e0);
							pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar63 = (pUVar31.upVector).x;
							uVar64 = (pUVar31.upVector).y;
							fVar60 = (pUVar31.upVector).z;
							auVar2._4_8_ = 0;
							auVar2._0_4_ = (float)iVar9 * 60.0 * 0.017453292;
							UVar70 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
							UVar66 = UnityEngine_Quaternion.op_Multiply(UVar70,UnityEngine_Vector3.rightVector);
							auVar3._4_8_ = 0;
							auVar3._0_4_ = (float)iVar9 * 40.0 * 0.017453292;
							UVar70 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar3 << 0x20));
							pos_03.x = UVar69.x + (float)uVar63 * 1.4 + UVar66.x * 0.5;
							fVar62 = UVar69.y + (float)uVar64 * 1.4 + UVar66.y * 0.5;
							fVar60 = UVar69.z + fVar60 * 1.4 + UVar66.z * 0.5;
							pos_03.y = fVar62;
							pos_03.z = fVar60;
							uVar57 = 0;
							uVar54 = 0;
							pWVar41 = Wardraft_Dev_ThrowLandingSelfTest.Make(__this_02,pSVar24,pos_03,UVar70,pWStack_a8._root_5__2,pMVar30);
							pSVar19 = pWStack_a8._throws_5__5;
							pWVar48 =  func_0x02600c80(Wardraft_Dev_ThrowLandingSelfTest_Throw_TypeInfo);
							pWVar48.maxGain = -3.4028235e+38;
							System_Object.ctor(pWVar48);
							pWVar48.g = pWVar41;
							func_0x026009b8(&pWVar48.g,pWVar41);
							(pWVar48.start).z = fVar60;
							(pWVar48.start).x = pos_03.x;
							(pWVar48.start).y = fVar62;
							UVar69 = UnityEngine_RaycastHit.get_point(&UStack_e0);
							pWVar48.floorY = UVar69.y;
							pWVar48.onMap = true;
							auStack_130._0_4_ = fVar59;
							pIVar14 =  func_0x02600b74(UVar69.x,CONCAT44(uVar54,UVar69.y),CONCAT44(uVar57,UVar69.z), Wardraft_Effects_SurfaceType_TypeInfo,auStack_130);
							pMVar30 = 0x0;
							pSVar24 = System_String.Format("{0} on the map ground ({1}) near the player",pSVar24,pIVar14);
							pWVar48.what = pSVar24;
							func_0x026009b8();
							pMVar5 = Method_System_Collections_Generic_List<ThrowLandingSelfTest_Throw>_Add__;
							pWVar37 = pSVar19._items;
							pSVar19._version = pSVar19._version + 1;
							uVar47 = pSVar19._size;
							if (uVar47 < (uint)pWVar37.Length) {
								pSVar19._size = uVar47 + 1;
								pWVar37[(int)uVar47] = pWVar48;
								func_0x026009b8(pWVar37.m_Items + (int)uVar47,pWVar48);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar19, pWVar48, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
							}
							uVar35 = (ulong)*(uint *)(lVar17 + 0x18);
							uVar50 = uVar50 + 1;
						} while ((long)uVar50 < (long)(int)*(uint *)(lVar17 + 0x18));
					}
					iVar9 = iVar9 + 1;
				}
		code_r0x02b44d54:
			} while ((uVar39 < 0x17) && (uVar39 = uVar39 + 1, iVar9 < 6));
			auStack_130._0_4_ = iVar9;
			pIVar14 = func_0x02600b74(int_TypeInfo,auStack_130);
			pSVar24 = System_String.Format("throws on the real map's terrain: {0} spots",pIVar14);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,0 < iVar9,pSVar24,pMVar30);
			pUVar16 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(pUVar16);
			pWStack_a8.__2__current = pUVar16;
			func_0x026009b8(&pWStack_a8.__2__current,pUVar16);
			iVar9 = 4;
			break;
		case 4:
			this.__1__state = -1;
			if (this._throws_5__5 == null) {
				ThrowNullReferenceException(0,uVar29);
			}
			System_Collections_Generic_List<object>.GetEnumerator(auStack_148, this._throws_5__5,  Method_System_Collections_Generic_List<ThrowLandingSelfTest_Throw>_GetEnumerator__);
			fStack_124 = fStack_13c;
			fStack_128 = fStack_140;
			auStack_130 = (undefined1  [8])CONCAT44(auStack_148._4_4_,auStack_148._0_4_);
			pWStack_120 = pWStack_138;
			(pWStack_a8.__7__wrap11)._current = pWStack_138;
			(pWStack_a8.__7__wrap11)._index = (int)fStack_140;
			(pWStack_a8.__7__wrap11)._version = (int)fStack_13c;
			(pWStack_a8.__7__wrap11)._list = auStack_130;
			func_0x026009b8(&pWStack_a8.__7__wrap11,0);
			this = pWStack_a8;
		case 5:
			this.__1__state = -3;
			do {
				bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&this.__7__wrap11,  Method_System_Collections_Generic_List_Enumerator<ThrowLandingSelfTest_Throw>_MoveNext__);
				if (!bVar6) {
					Wardraft_Dev_ThrowLandingSelfTest_<Test>d__29.<>m__Finally1(pWStack_a8,method_02);
					(pWStack_a8.__7__wrap11)._list = 0x0;
					(pWStack_a8.__7__wrap11)._index = 0;
					(pWStack_a8.__7__wrap11)._version = 0;
					(pWStack_a8.__7__wrap11)._current = 0x0;
					pUVar16 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
					UnityEngine_WaitForFixedUpdate.ctor(pUVar16);
					pWStack_a8.__2__current = pUVar16;
					func_0x026009b8(&pWStack_a8.__2__current,pUVar16);
					iVar9 = 6;
					goto code_r0x02b44de0;
				}
				pWVar48 = (pWStack_a8.__7__wrap11)._current;
				pUVar40 =  UnityEngine_Component.GetComponentInChildren<object>(pWVar48.g,  Method_UnityEngine_Component_GetComponentInChildren<MagazineWell>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar40,null);
				this = pWStack_a8;
			} while (!bVar6);
			pSVar22 = Wardraft_Dev_ThrowLandingSelfTest.SeatMag(__this_03,pWVar48.g,pWStack_a8._root_5__2,in_x3);
			pWStack_a8.__2__current = pSVar22;
			func_0x026009b8();
			iVar9 = 5;
			break;
		case 6:
			pSVar19 = this._throws_5__5;
			this.__1__state = -1;
			if (pSVar19 == null) {
		code_r0x02b44e8c:
				ThrowNullReferenceException();
			}
			if (0 < pSVar19._size) {
				uStack_180 = 0x3e99999a3f19999a;
				uVar29 = NEON_fmov(0x41400000,4);
				uVar39 = 0;
				do {
					pIVar14 = System_Collections_Generic_List<object>.get_Item(pSVar19,uVar39,  Method_System_Collections_Generic_List<ThrowLandingSelfTest_Throw>_get_Item__);
					bVar6 = System_String.Contains(pIVar14[1].monitor,"capped");
					bVar8 = System_String.Contains(pIVar14[1].monitor,"gentle");
					bVar7 = *(char *)&pIVar14[3].klass == '\0';
					UVar66.x = *(undefined4 *)(&UNK_011579a0 /* constant table: float[] {-0.2617994, -0.6981317, 0.9701425, -0.1455214} or int[] {-1098511726, -1087194942, 1064852291, -1105919089} */ + (ulong)bVar7 * 4);
					fVar59 = 0.0;
					if (!bVar7) {
						fVar59 = (float)(int)uVar39 * 53.0 * 0.017453292;
					}
					UVar66.y = fVar59;
					UVar66.z = 0.0;
					UVar70 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar66);
					UVar69 = UnityEngine_Quaternion.op_Multiply(UVar70,UnityEngine_Vector3.forwardVector);
					fVar62 = 0.0;
					fVar59 = 0.3;
					fVar60 = -0.2;
					if (!bVar8) {
						fVar59 = 25.0;
						if ((!bVar6) && (fVar59 = 10.0, *(char *)&pIVar14[3].klass != '\0')) {
							fVar59 = 6.0;
						}
						fVar62 = UVar69.x * fVar59;
						fVar60 = UVar69.y * fVar59;
						fVar59 = UVar69.z * fVar59;
					}
					pUVar20 = UnityEngine_GameObject.get_transform(pWStack_a8._handGo_5__3);
					UnityEngine_Transform.set_position(pUVar20,*(pIVar14 + 2));
					Wardraft_Interaction_Grabbable.BeginInteract(pIVar14[1].klass,pWStack_a8._hand_5__4);
					pUVar20 = UnityEngine_Component.get_transform(pIVar14[1].klass);
					UnityEngine_Transform.set_position(pUVar20,*(pIVar14 + 2));
					pUVar44 = ((pIVar14[1].klass)._1).fields;
					UVar69 = UnityEngine_Vector3.zeroVector;
					fVar52 = UnityEngine_Rigidbody.get_mass(pUVar44);
					UVar67.y = fVar60;
					UVar67.x = fVar62;
					UVar67.z = fVar59;
					UVar69 = Wardraft_Interaction_ThrowPhysics.ReleaseVelocity(UVar67,UVar69,fVar52);
					if (bVar8) {
						pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar58._0_4_ = (pUVar31.zeroVector).x;
						uVar58._4_4_ = (pUVar31.zeroVector).y;
						fVar59 = (pUVar31.zeroVector).z;
					}
					else {
						if (uVar39 % 3 == 0) {
							pUVar32 = &UnityEngine_Vector3.rightVector;
							pUVar4 = &UnityEngine_Vector3.rightVector;
		code_r0x02b42cbc:
							uVar11._0_4_ = pUVar32.x;
							uVar11._4_4_ = pUVar32.y;
							fVar59 = pUVar4.z;
						}
						else {
							fVar59 = 0.7;
							uVar11 = uStack_180;
							if (uVar39 % 3 == 1) {
								pUVar32 = &UnityEngine_Vector3.upVector;
								pUVar4 = &UnityEngine_Vector3.upVector;
								goto code_r0x02b42cbc;
							}
						}
						uVar58 = CONCAT44((float)((ulong)uVar11 >> 0x20) * (float)((ulong)uVar29 >> 0x20), (float)uVar11 * (float)uVar29);
						fVar59 = fVar59 * 12.0;
					}
					UVar68.z = fVar59;
					UVar68.x = (float)(int)uVar58;
					UVar68.y = (float)(int)((ulong)uVar58 >> 0x20);
					Wardraft_Interaction_Grabbable.EndInteract(pIVar14[1].klass,pWStack_a8._hand_5__4, UVar69,UVar68);
					if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo);
					}
					pWVar34 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
					if ((pWVar34.ForceCcd).hasValue != false) {
						pUVar44 = ((pIVar14[1].klass)._1).fields;
						if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo);
							pWVar34 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
						}
						iVar9 = System_Nullable<Int32Enum>.get_Value(&pWVar34.ForceCcd,  Method_System_Nullable<CollisionDetectionMode>_get_Value__);
						UnityEngine_Rigidbody.set_collisionDetectionMode(pUVar44,iVar9);
					}
					Wardraft_Dev_PhysicsEditProbe.Watch(__this_03.probe,((pIVar14[1].klass)._1).fields);
					pSVar19 = pWStack_a8._throws_5__5;
					if (pSVar19 == null) goto code_r0x02b44e8c;
					uVar39 = uVar39 + 1;
					this = pWStack_a8;
				} while ((int)uVar39 < pSVar19._size);
			}
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				this = pWStack_a8;
			}
			this._rescues0_5__6 = Wardraft_Interaction_ItemWorldGuard.Rescues;
			if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				this = pWStack_a8;
			}
			this._depen0_5__7 = Wardraft_Interaction_ItemPlacement.Depenetrations;
			fVar59 = UnityEngine_Time.get_time();
			pWStack_a8._t0_5__8 = fVar59;
			goto code_r0x02b4300c;
		case 7:
			this.__1__state = -1;
			if (this._throws_5__5 == null) {
				ThrowNullReferenceException(0,uVar29);
			}
			System_Collections_Generic_List<object>.GetEnumerator(auStack_130, this._throws_5__5,  Method_System_Collections_Generic_List<ThrowLandingSelfTest_Throw>_GetEnumerator__);
			SStack_100._index = (int)fStack_128;
			SStack_100._version = (int)fStack_124;
			SStack_100._list = auStack_130;
			SStack_100._current = pWStack_120;
			bVar6 = true;
		code_r0x02b4212c:
			do {
				bVar7 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ThrowLandingSelfTest_Throw>_MoveNext__);
				pIVar14 = SStack_100._current;
				if (!bVar7) goto code_r0x02b42fd8;
				if (*(bool *)((long)SStack_100._current + 0x38) == false) {
					pUVar44 = (*(Wardraft_Interaction_Grabbable_o **)((long)SStack_100._current + 0x10)).body;
					fVar59 = UnityEngine_Rigidbody.get_drag(pUVar44);
					if ((fVar59 != 0.0) || (fVar59 = UnityEngine_Rigidbody.get_angularDrag(pUVar44), fVar59 != 0.5)) {
						*(bool *)((long)pIVar14 + 0x44) = true;
					}
					fVar62 = UnityEngine_Rigidbody.get_mass(pUVar44);
					UVar69 = UnityEngine_Rigidbody.get_velocity(pUVar44);
					fVar65 = UVar69.z;
					fVar61 = UVar69.y;
					fVar59 = fVar61;
					fVar60 = fVar65;
					fVar52 = (float)FUN_054aec40(pUVar44,0);
					pMVar30 = extraout_x1_02;
					if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar30 = extraout_x1_03;
					}
					UVar66 = Wardraft_Dev_ThrowLandingSelfTest.LocalW(pUVar44,pMVar30);
					UVar67 = Wardraft_Dev_ThrowLandingSelfTest.LocalW(pUVar44,method_00);
					fVar53 = UnityEngine_Rigidbody.get_mass(pUVar44);
					UVar68 = UnityEngine_Rigidbody.get_worldCenterOfMass(pUVar44);
					fVar59 = fVar62 * 0.5 * (fVar65 * fVar65 + UVar69.x * UVar69.x + fVar61 * fVar61) + (fVar60 * UVar66.z * UVar67.z + fVar52 * UVar66.x * UVar67.x + fVar59 * UVar66.y * UVar67.y) * 0.5 + fVar53 * 9.81 * (UVar68.y - *(float *)((long)pIVar14 + 0x2c));
					if (*(bool *)((long)pIVar14 + 0x31) != false) {
						fVar62 = fVar59 - *(float *)((long)pIVar14 + 0x3c);
						fVar60 = *(float *)((long)pIVar14 + 0x40);
						if (*(float *)((long)pIVar14 + 0x40) <= fVar62) {
							fVar60 = fVar62;
						}
						*(float *)((long)pIVar14 + 0x40) = fVar60;
					}
					if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = System_String.IsNullOrEmpty(Wardraft_Dev_ThrowLandingSelfTest.TraceKey);
					if (!bVar6) {
						pSVar24 = *(System_String_o **)((long)pIVar14 + 0x18);
						if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = System_String.StartsWith(pSVar24,Wardraft_Dev_ThrowLandingSelfTest. TraceKey);
						if ((bVar6) && (fVar60 = UnityEngine_Time.get_time(), fVar60 - pWStack_a8._t0_5__8 < 3.0)) {
							if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar42 = Wardraft_Dev_ThrowLandingSelfTest.Trace;
							pSVar15 = func_0x02600adc(object___TypeInfo,6);
							pSVar24 = *(System_String_o **)((long)pIVar14 + 0x18);
							pSVar15[0] = pSVar24;
							func_0x026009b8(pSVar15.m_Items,pSVar24);
							fStack_114 = UnityEngine_Time.get_time();
							fStack_114 = fStack_114 - pWStack_a8._t0_5__8;
							pIVar18 = func_0x02600b74(float_TypeInfo,&fStack_114);
							pSVar15[1] = pIVar18;
							func_0x026009b8(pSVar15.m_Items + 1,pIVar18);
							UVar69 = UnityEngine_Rigidbody.get_position(pUVar44);
							auStack_130 = UVar69._0_8_;
							fStack_128 = UVar69.z;
							pIVar18 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_130);
							pSVar15[2] = pIVar18;
							func_0x026009b8(pSVar15.m_Items + 2,pIVar18);
							fVar60 = Wardraft_Dev_ThrowLandingSelfTest.Bottom(*(Wardraft_Interaction_Grabbable_o **)((long)pIVar14 + 0x10), method_01);
							fStack_14c = (fVar60 - *(float *)((long)pIVar14 + 0x2c)) * 100.0;
							pIVar18 = func_0x02600b74(float_TypeInfo,&fStack_14c);
							pSVar15[3] = pIVar18;
							func_0x026009b8(pSVar15.m_Items + 3,pIVar18);
							UVar69 = UnityEngine_Rigidbody.get_velocity(pUVar44);
							fStack_140 = UVar69.z;
							auStack_148._4_4_ = UVar69.y;
							auStack_148._0_4_ = UVar69.x;
							pIVar18 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_148);
							pSVar15[4] = pIVar18;
							func_0x026009b8(pSVar15.m_Items + 4,pIVar18);
							UVar69 = UnityEngine_Rigidbody.get_angularVelocity(pUVar44);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_150 = SQRT(UVar69.z * UVar69.z + UVar69.x * UVar69.x + UVar69.y * UVar69.y);
							pIVar18 = func_0x02600b74(float_TypeInfo,&fStack_150);
							pSVar15[5] = pIVar18;
							func_0x026009b8(pSVar15.m_Items + 5,pIVar18);
							pSVar24 = System_String.Format("{0} t={1:F2} p={2} bottom={3:F0}cm v={4} |w|={5:F1}",pSVar15);
							System_Text_StringBuilder.AppendLine(pSVar42,pSVar24);
						}
					}
					if ((*(bool *)((long)pIVar14 + 0x31) == false) && (fVar60 = UnityEngine_Time.get_time(), 0.05 < fVar60 - pWStack_a8._t0_5__8)) {
						pWVar41 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar14 + 0x10);
						pMVar30 = extraout_x1_04;
						if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar30 = extraout_x1_05;
						}
						fVar60 = Wardraft_Dev_ThrowLandingSelfTest.Bottom(pWVar41,pMVar30);
						if ((fVar60 < *(float *)((long)pIVar14 + 0x2c) + 0.03) || (((*(bool *)((long)pIVar14 + 0x30) != false && (UVar69 = UnityEngine_Rigidbody.get_velocity(pUVar44), -0.5 < UVar69.y)) && (fVar60 = UnityEngine_Time.get_time(), 0.3 < fVar60 - pWStack_a8._t0_5__8)))) {
							*(bool *)((long)pIVar14 + 0x31) = true;
							*(float *)((long)pIVar14 + 0x3c) = fVar59;
						}
					}
					UVar69 = UnityEngine_Rigidbody.get_velocity(pUVar44);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (0.03 <= SQRT(UVar69.z * UVar69.z + UVar69.x * UVar69.x + UVar69.y * UVar69.y)) {
		code_r0x02b4277c:
						bVar6 = false;
						*(float *)((long)pIVar14 + 0x34) = 0.0;
						if (*(bool *)((long)pIVar14 + 0x31) == false) goto code_r0x02b4212c;
		code_r0x02b4278c:
						bVar7 = UnityEngine_Rigidbody.IsSleeping(pUVar44);
						bVar6 = false;
						if (!bVar7) goto code_r0x02b4212c;
					}
					else {
						UVar69 = UnityEngine_Rigidbody.get_angularVelocity(pUVar44);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (0.1 <= SQRT(UVar69.z * UVar69.z + UVar69.x * UVar69.x + UVar69.y * UVar69.y)) goto code_r0x02b4277c;
						fVar60 = *(float *)((long)pIVar14 + 0x34);
						fVar59 = UnityEngine_Time.get_fixedDeltaTime();
						bVar6 = false;
						fVar60 = fVar60 + fVar59;
						*(float *)((long)pIVar14 + 0x34) = fVar60;
						if (*(bool *)((long)pIVar14 + 0x31) == false) goto code_r0x02b4212c;
						if (fVar60 <= 0.4) goto code_r0x02b4278c;
					}
					bVar6 = false;
					*(bool *)((long)pIVar14 + 0x38) = true;
				}
			} while( true );
		case 8:
			this.__1__state = -1;
			if (__this_03 == null) {
				ThrowNullReferenceException(uVar11,uVar29);
			}
			pSVar22 = Wardraft_Dev_ThrowLandingSelfTest.SeatMag(__this_03,this._t_5__10,this._root_5__2,in_x3);
			pWStack_a8.__2__current = pSVar22;
			func_0x026009b8();
			iVar9 = 9;
			break;
		case 9:
			this.__1__state = -1;
			pUVar16 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(pUVar16);
			pWStack_a8.__2__current = pUVar16;
			func_0x026009b8(&pWStack_a8.__2__current,pUVar16);
			iVar9 = 10;
			break;
		case 10:
			this.__1__state = -1;
			if (this._handGo_5__3 == null) {
				ThrowNullReferenceException(0,uVar29);
			}
			pUVar20 = UnityEngine_GameObject.get_transform(this._handGo_5__3);
			pUVar21 = UnityEngine_Component.get_transform(pWStack_a8._t_5__10);
			UVar69 = UnityEngine_Transform.get_position(pUVar21);
			UnityEngine_Transform.set_position(pUVar20,UVar69);
			Wardraft_Interaction_Grabbable.BeginInteract(pWStack_a8._t_5__10,pWStack_a8._hand_5__4);
			pUVar20 = UnityEngine_Component.get_transform(pWStack_a8._t_5__10);
			fVar59 = (pWStack_a8._o_5__13).x;
			fVar60 = (pWStack_a8._o_5__13).y;
			fVar62 = (pWStack_a8._o_5__13).z;
			UVar69.x = fVar59 + 0.0;
			UVar69.y = fVar60 + 0.6;
			UVar69.z = fVar62 + 0.0;
			UnityEngine_Transform.SetPositionAndRotation(pUVar20,UVar69,UnityEngine_Quaternion.identityQuaternion);
			pWVar41 = pWStack_a8._t_5__10;
			pWVar38 = pWStack_a8._hand_5__4;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar41,pWVar38,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,2.5);
			pWStack_a8.__2__current = pIVar14;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar14);
			iVar9 = 0xb;
			break;
		case 0xb:
			this.__1__state = -1;
			if (this._t_5__10 == null) {
				ThrowNullReferenceException(0,uVar29);
			}
			pIVar14 = UnityEngine_Component.GetComponentInChildren<object>(this._t_5__10,  Method_UnityEngine_Component_GetComponentInChildren<MagazineWell>__);
			pUVar40 = pIVar14[6].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar40,null);
			if (bVar6) {
				pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar40,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
				uVar39 = (uint)pSVar15.Length;
				if ((int)uVar39 < 1) goto code_r0x02b43140;
				uVar47 = 0;
				fVar59 = 3.4028235e+38;
				do {
					UnityEngine_Renderer.get_bounds(auStack_130, pSVar15[(int)uVar47]);
					uVar39 = (uint)pSVar15.Length;
					uVar47 = uVar47 + 1;
					if ((float)auStack_130._4_4_ - pWStack_120._0_4_ <= fVar59) {
						fVar59 = (float)auStack_130._4_4_ - pWStack_120._0_4_;
					}
				} while ((int)uVar47 < (int)uVar39);
			}
			else {
		code_r0x02b43140:
				fVar59 = 3.4028235e+38;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(pUVar40,null);
			if (bVar6) {
				if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = (Wardraft_Dev_ThrowLandingSelfTest.Origin).y + -0.02 < fVar59;
			}
			else {
				bVar6 = false;
			}
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_130._0_4_ = (fVar59 - (Wardraft_Dev_ThrowLandingSelfTest.Origin).y) * 100.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,auStack_130);
			pSVar24 = System_String.Format("loaded Marten C5 dropped mag-down: the mag stays on top of the floor (mag bottom {0:F1} cm)",pIVar14);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,pSVar24,in_x3);
			pWStack_a8._t_5__10 = 0x0;
			(pWStack_a8._o_5__13).z = 0.0;
			(pWStack_a8._o_5__13).x = 0.0;
			(pWStack_a8._o_5__13).y = 0.0;
			func_0x026009b8(&pWStack_a8._t_5__10,0);
			pUVar40 =  UnityEngine_Component.get_gameObject(pWStack_a8._root_5__2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar40);
			iVar9 = __this_03.failures;
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_ThrowLandingSelfTest._Failures_k__BackingField = iVar9;
			pSVar42 = __this_03.report;
			pSVar24 = "ALL PASSED";
			if (__this_03.failures != 0) {
				auStack_130._0_4_ = __this_03.failures;
				pIVar14 = func_0x02600b74(int_TypeInfo,auStack_130);
				pSVar24 = System_String.Format("{0} FAILED",pIVar14);
			}
			System_Text_StringBuilder.AppendLine(pSVar42,pSVar24);
			pSVar42 = __this_03.report;
			pSVar24 =  (*(pSVar42.klass.vtable)._3_ToString.methodPtr) (pSVar42,(pSVar42.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_ThrowLandingSelfTest._LastReport_k__BackingField = pSVar24;
			func_0x026009b8(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields,pSVar24);
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_ThrowLandingSelfTest._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar24);
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo);
			}
			bVar6 = false;
			Wardraft_Dev_ThrowLandingSelfTest._Running_k__BackingField = false;
			goto LAB_02b44de8;
		}
		code_r0x02b44de0:
		pWStack_a8.__1__state = iVar9;
		bVar6 = true;
		LAB_02b44de8:
		lVar17 = lStack_110;
		if (lStack_110 == 0) {
			return bVar6;
		}
		func_0x02292efc(&ppWStack_108);
		FUN_025c48c0(lVar17);
		code_r0x02b42fd8:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ThrowLandingSelfTest_Throw>_Dispose__);
		if (!bVar6) {
		code_r0x02b4300c:
			fVar59 = UnityEngine_Time.get_time();
			if (fVar59 - pWStack_a8._t0_5__8 < 14.0) {
				pUVar16 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(pUVar16);
				pWStack_a8.__2__current = pUVar16;
				func_0x026009b8(&pWStack_a8.__2__current,pUVar16);
				iVar9 = 7;
				goto code_r0x02b44de0;
			}
		}
		if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar9 = Wardraft_Interaction_ItemWorldGuard.Rescues;
		iVar10 = pWStack_a8._rescues0_5__6;
		auStack_130._0_4_ = iVar9 - iVar10;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_130);
		pSVar24 = "no safety rescues on normal landings ({0}{1})";
		pWVar33 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
		pSVar23 = "";
		if (pWStack_a8._rescues0_5__6 < pWVar33.Rescues) {
			if ((Wardraft_Interaction_ItemWorldGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar33 = Wardraft_Interaction_ItemWorldGuard_TypeInfo.static_fields;
			}
			pSVar23 = System_String.Concat(": ",pWVar33.LastRescue);
		}
		pMVar30 = 0x0;
		pSVar24 = System_String.Format(pSVar24,pIVar14,pSVar23);
		Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,iVar9 == iVar10,pSVar24,pMVar30);
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar9 = Wardraft_Interaction_ItemPlacement.Depenetrations;
		iVar10 = pWStack_a8._depen0_5__7;
		auStack_148._0_4_ = iVar9 - iVar10;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_148);
		pSVar24 = System_String.Format("no scripted push-outs on normal landings ({0})",pIVar14);
		Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,iVar9 == iVar10,pSVar24,pMVar30);
		System_Collections_Generic_List<object>.GetEnumerator(auStack_130, pWStack_a8._throws_5__5,  Method_System_Collections_Generic_List<ThrowLandingSelfTest_Throw>_GetEnumerator__);
		SStack_100._index = (int)fStack_128;
		SStack_100._version = (int)fStack_124;
		SStack_100._list = auStack_130;
		SStack_100._current = pWStack_120;
		while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ThrowLandingSelfTest_Throw>_MoveNext__), pIVar14 = SStack_100._current, bVar6) {
			pUVar44 = (*(Wardraft_Interaction_Grabbable_o **)((long)SStack_100._current + 0x10)).body;
			fVar59 = (float)Wardraft_Dev_PhysicsEditProbe.Edits(__this_03.probe,pUVar44);
			pSVar45 = *(System_String_o **)((long)pIVar14 + 0x18);
			auStack_130._0_4_ = fVar59;
			pIVar18 = func_0x02600b74(int_TypeInfo,auStack_130);
			pSVar24 = "{0}: no script changed its position / velocity after the release ({1}{2})";
			bVar6 = fVar59 == 0.0;
			pSVar23 = "";
			if (0 < (int)fVar59) {
				pSVar23 = Wardraft_Dev_PhysicsEditProbe.LastEdit(__this_03.probe,pUVar44);
				pSVar23 = System_String.Concat(": ",pSVar23);
				bVar6 = false;
			}
			pSVar24 = System_String.Format(pSVar24,pSVar45,pIVar18,pSVar23);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,pSVar24,pSVar23);
			bVar6 = *(bool *)((long)pIVar14 + 0x38);
			pSVar24 = System_String.Concat(*(System_String_o **)((long)pIVar14 + 0x18),": landed + came to rest");
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6 != false,pSVar24,pSVar23);
			if (*(bool *)((long)pIVar14 + 0x30) == false) {
				pWVar41 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar14 + 0x10);
				pMVar30 = extraout_x1_06;
				if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar30 = extraout_x1_08;
				}
				fVar59 = Wardraft_Dev_ThrowLandingSelfTest.Bottom(pWVar41,pMVar30);
				pMVar30 = extraout_x1_09;
				if (*(float *)((long)pIVar14 + 0x2c) + -0.02 <= fVar59) goto code_r0x02b436e0;
		code_r0x02b436ac:
				bVar6 = false;
			}
			else {
				UVar69 = UnityEngine_Rigidbody.get_worldCenterOfMass(pUVar44);
				if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = Wardraft_Interaction_ItemPlacement.BelowGround(UVar69,0.0);
				pMVar30 = extraout_x1_07;
				if (bVar6) goto code_r0x02b436ac;
		code_r0x02b436e0:
				pWVar41 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar14 + 0x10);
				if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar30 = extraout_x1_10;
				}
				bVar6 = Wardraft_Dev_ThrowLandingSelfTest.Supported(pWVar41,pMVar30);
				pMVar30 = extraout_x1_11;
			}
			pWVar41 = *(Wardraft_Interaction_Grabbable_o **)((long)pIVar14 + 0x10);
			pSVar24 = *(System_String_o **)((long)pIVar14 + 0x18);
			if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar30 = extraout_x1_12;
			}
			fVar59 = Wardraft_Dev_ThrowLandingSelfTest.Bottom(pWVar41,pMVar30);
			auStack_130._0_4_ = (fVar59 - *(float *)((long)pIVar14 + 0x2c)) * 100.0;
			pIVar18 = func_0x02600b74(float_TypeInfo,auStack_130);
			pMVar30 = 0x0;
			pSVar24 = System_String.Format("{0}: rests ON the floor (not under it, not floating; bottom {1:F1} cm)",pSVar24,pIVar18);
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,pSVar24,pMVar30);
			bVar6 = *(bool *)((long)pIVar14 + 0x44);
			pSVar24 = System_String.Concat(*(System_String_o **)((long)pIVar14 + 0x18),": drag / angular drag never changed by a script");
			Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6 == false,pSVar24,pMVar30);
			if (*(bool *)((long)pIVar14 + 0x30) == false) {
				fVar59 = *(float *)((long)pIVar14 + 0x40);
				pSVar24 = *(System_String_o **)((long)pIVar14 + 0x18);
				auStack_130._0_4_ = fVar59;
				pIVar18 = func_0x02600b74(float_TypeInfo,auStack_130);
				pMVar30 = 0x0;
				pSVar24 = System_String.Format("{0}: no energy added after the first impact (max gain {1:F2} J)",pSVar24,pIVar18);
				Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,fVar59 < 0.5,pSVar24,pMVar30);
			}
			pUVar40 =  UnityEngine_Component.GetComponent<object>( *(Wardraft_Interaction_Grabbable_o **)((long)pIVar14 + 0x10),  Method_UnityEngine_Component_GetComponent<ItemLanding>__);
			bVar6 = System_String.Contains(*(System_String_o **)((long)pIVar14 + 0x18),"Snow");
			if (*(bool *)((long)pIVar14 + 0x30) == false) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar40,null);
				if (bVar7) {
					pUVar46 = pUVar40[2].klass;
					if (bVar6) {
						pUVar25 =  Wardraft_Interaction_ItemLanding.get_RoughMaterial();
					}
					else {
						pUVar25 =  Wardraft_Interaction_ItemLanding.get_HardMaterial();
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Equality(pUVar46,pUVar25);
				}
				else {
					bVar6 = false;
				}
				pSVar24 = *(System_String_o **)((long)pIVar14 + 0x18);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar40,null);
				pSVar23 = ": plain surface material ";
				pSVar45 = "-";
				if (bVar7) {
					pUVar46 = pUVar40[2].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pUVar46,null);
					pSVar45 = "-";
					if (bVar7) {
						uVar54 = FUN_054adf2c(pUVar40[2].klass,0);
						auStack_130._0_4_ = uVar54;
						pIVar14 = func_0x02600b74(float_TypeInfo,auStack_130);
						auStack_148._0_4_ = FUN_054adfb4(pUVar40[2].klass,0);
						pIVar18 = func_0x02600b74(float_TypeInfo,auStack_148);
						fStack_114 = (float)FUN_054adea4(pUVar40[2].klass,0);
						pIVar26 = func_0x02600b74(float_TypeInfo,&fStack_114);
						pSVar45 = System_String.Format("{0}/{1}, bounce {2}",pIVar14,pIVar18,pIVar26);
					}
				}
				pMVar30 = 0x0;
				pSVar24 = System_String.Concat(pSVar24,pSVar23,pSVar45);
				Wardraft_Dev_ThrowLandingSelfTest.Check(__this_03,bVar6,pSVar24,pMVar30);
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<ThrowLandingSelfTest_Throw>_Dispose__);
		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar27 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo;
		pWVar34 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
		uVar55 = (pWVar34.Origin).x;
		uVar56 = (pWVar34.Origin).y;
		fVar59 = (pWVar34.Origin).z + 30.0;
		(pWStack_a8._o_5__13).x = (float)uVar55 + 48.0;
		(pWStack_a8._o_5__13).y = (float)uVar56 + 0.0;
		(pWStack_a8._o_5__13).z = fVar59;
		pos_01.y = (float)uVar56 + 0.0 + 0.6;
		pos_01.x = (float)uVar55 + 48.0 + 0.0;
		pos_01.z = fVar59 + 0.0;
		pWVar41 = Wardraft_Dev_ThrowLandingSelfTest.Make(pWVar27,"MartenC5",pos_01, UnityEngine_Quaternion.identityQuaternion, pWStack_a8._root_5__2,pMVar30);
		pWStack_a8._t_5__10 = pWVar41;
		func_0x026009b8();
		pWStack_a8.__2__current = 0x0;
		func_0x026009b8(&pWStack_a8.__2__current,0);
		iVar9 = 8;
		goto code_r0x02b44de0;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ThrowLandingSelfTest_<Test>d__29_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ThrowLandingSelfTest : MonoBehaviour // TypeDefIndex: 1500
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public static string TraceKey; // 0x10
	public static readonly StringBuilder Trace; // 0x18
	public static Nullable<CollisionDetectionMode> ForceCcd; // 0x20
	public const float RealisticHand = 10;
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private PhysicsEditProbe probe; // 0x30
	private static readonly Vector3 Origin; // 0x28
	[TupleElementNames(new[] { "key", "mass" })]
	private static readonly ValueTuple<string, float>[] Items; // 0x38
	private static readonly Collider[] near; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ThrowLandingSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ThrowLandingSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ThrowLandingSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ThrowLandingSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ThrowLandingSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ThrowLandingSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ThrowLandingSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ThrowLandingSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_ThrowLandingSelfTest.Test(this,method);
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
		Wardraft_Dev_ThrowLandingSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ThrowLandingSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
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

	private Grabbable Make(string key, Vector3 pos, Quaternion rot, Transform root)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		int index;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar4;
		System_Object_array *pSVar5;
		System_Type_o *pSVar6;
		ulong uVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;
		UnityEngine_Object_o *pUVar9;
		ulong uVar10;

		__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if (__this_00 != null) {
			index = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,key);
			pUVar3 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,index);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,"holder");
			if (obj != null) {
				UnityEngine_GameObject.SetActive(obj,false);
				pUVar4 = UnityEngine_GameObject.get_transform(obj);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pUVar3 =  UnityEngine_Object.Instantiate<object>(pUVar3,pos,rot,pUVar4, Method_UnityEngine_Object_Instantiate<GameObject>__);
				if ((pUVar3 != null) && (pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<NetworkedGun>__), pSVar5 != null)) {
					if (0 < (int)pSVar5.Length) {
						uVar10 = 0;
						uVar7 = pSVar5.Length & 0xffffffff;
						do {
							if (uVar7 <= uVar10) goto LAB_02b406ec;
							pUVar9 = pSVar5[uVar10];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar9);
							uVar1 = (uint)pSVar5.Length;
							uVar7 = (ulong)uVar1;
							uVar10 = uVar10 + 1;
						} while ((long)uVar10 < (long)(int)uVar1);
					}
					pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<NetworkedMagazine>__);
					if (pSVar5 != null) {
						if (0 < (int)pSVar5.Length) {
							uVar10 = 0;
							uVar7 = pSVar5.Length & 0xffffffff;
							do {
								if (uVar7 <= uVar10) goto LAB_02b406ec;
								pUVar9 = pSVar5[uVar10];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(pUVar9);
								uVar1 = (uint)pSVar5.Length;
								uVar7 = (ulong)uVar1;
								uVar10 = uVar10 + 1;
							} while ((long)uVar10 < (long)(int)uVar1);
						}
						pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar3,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<NetworkedGrabbable>__);
						if (pSVar5 != null) {
							if (0 < (int)pSVar5.Length) {
								uVar10 = 0;
								uVar7 = pSVar5.Length & 0xffffffff;
								do {
									if (uVar7 <= uVar10) {
		LAB_02b406ec:
										ThrowIndexOutOfRangeException();
									}
									pUVar9 = pSVar5[uVar10];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.DestroyImmediate(pUVar9);
									uVar1 = (uint)pSVar5.Length;
									uVar7 = (ulong)uVar1;
									uVar10 = uVar10 + 1;
								} while ((long)uVar10 < (long)(int)uVar1);
							}
							pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
							if (pUVar4 != null) {
								UnityEngine_Transform.SetParent(pUVar4,root,true);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(obj);
								pMVar2 = Method_UnityEngine_GameObject_GetComponent<Grabbable>__;
								lVar8 = *(long *)(Method_UnityEngine_GameObject_GetComponent<Grabbable>__ + 0x38);
								if (lVar8 == 0) {
									func_0x02600a0c(&System_Type_TypeInfo);
									lVar8 = *(long *)(pMVar2 + 0x38);
									if (lVar8 == 0) {
										func_0x025e3510(pMVar2);
										lVar8 = *(long *)(pMVar2 + 0x38);
									}
								}
								handle.value = *(longlong *)(lVar8 + 8);
								if ((System_Type_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar6 = System_Type.GetTypeFromHandle(handle);
								FUN_0546355c(pUVar3,pSVar6,&stack0xffffffffffffffd8,0);
								return 0x0;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ThrowLandingSelfTest.<SeatMag>d__25))]
	private IEnumerator SeatMag(Grabbable gun, Transform root)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ThrowLandingSelfTest_<SeatMag>d__25_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_ThrowLandingSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = gun;
		func_0x026009b8(&__this_00[1].monitor,gun);
		__this_00[2].klass = root;
		func_0x026009b8(__this_00 + 2,root);
		return __this_00;
	}

	private static float Bottom(Grabbable g)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *x;
		float fVar4;
		UnityEngine_Collider_o *this;
		UnityEngine_Object_o *y;
		uint uVar5;
		UnityEngine_Bounds_o UStack_68;

		if ((g != null) && (pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(g,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if ((int)uVar1 < 1) {
				fVar4 = 3.4028235e+38;
			}
			else {
				uVar5 = 0;
				fVar4 = 3.4028235e+38;
				do {
					this = pSVar3[(int)uVar5];
					if (this == null) goto LAB_02b40914;
					bVar2 = UnityEngine_Collider.get_enabled(this);
					if ((bVar2) && (bVar2 = UnityEngine_Collider.get_isTrigger(this), !bVar2)) {
						x =  UnityEngine_Collider.get_attachedRigidbody(this);
						y = g.body;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(x,y);
						if (bVar2) {
							UnityEngine_Collider.get_bounds(&UStack_68,this);
							if (UStack_68.m_Center.y - UStack_68.m_Extents.y <= fVar4) {
								fVar4 = UStack_68.m_Center.y - UStack_68.m_Extents.y;
							}
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			return fVar4;
		}
		LAB_02b40914:
		ThrowNullReferenceException();
	}

	private static bool Supported(Grabbable g)
	{
		bool bVar1;
		uint uVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		int iVar6;
		ulong uVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Collider_o *this;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Collider_array *pUVar10;
		byte bVar11;
		bool bVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Quaternion_o orientation;
		UnityEngine_Vector3_o halfExtents;

		if ((g != null) && (pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(g,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar3 != null)) {
			iVar6 = (int)pSVar3.Length;
			bVar12 = 0 < iVar6;
			if (0 < iVar6) {
				uVar13 = 0;
				uVar7 = pSVar3.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar13) {
		LAB_02b40d94:
						ThrowIndexOutOfRangeException();
					}
					this = pSVar3[uVar13];
					if (this != null) {
						bVar11 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
						if ((((bVar11 <= (this.klass._2).naturalAligment) && ((this.klass._2).typeHierarchy[(ulong)bVar11 - 1] == UnityEngine_BoxCollider_TypeInfo)) && (bVar1 = UnityEngine_Collider.get_enabled(this), bVar1)) && (bVar1 = UnityEngine_Collider.get_isTrigger(this), !bVar1)) {
							pUVar4 =  UnityEngine_Collider.get_attachedRigidbody(this);
							pUVar9 = g.body;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar4,pUVar9);
							if (!bVar1) {
								UVar17 = UnityEngine_BoxCollider.get_size(this);
								pUVar5 = UnityEngine_Component.get_transform(this);
								if (pUVar5 == null) goto LAB_02b40d98;
								UVar18 = UnityEngine_Transform.get_lossyScale(pUVar5);
								pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar14 = (pUVar8.oneVector).z;
								fVar15 = (pUVar8.oneVector).x;
								fVar16 = (pUVar8.oneVector).y;
								pUVar5 = UnityEngine_Component.get_transform(this);
								UVar19 = UnityEngine_BoxCollider.get_center(this);
								if (pUVar5 == null) goto LAB_02b40d98;
								UVar19 = UnityEngine_Transform.TransformPoint(pUVar5,UVar19.x,UVar19.y,UVar19.z);
								if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar10 = Wardraft_Dev_ThrowLandingSelfTest._near_;
								pUVar5 = UnityEngine_Component.get_transform(this);
								if (pUVar5 == null) goto LAB_02b40d98;
								orientation = UnityEngine_Transform.get_rotation(pUVar5);
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								halfExtents.x = UVar17.x * UVar18.x * 0.5 + fVar15 * 0.02;
								halfExtents.y = UVar17.y * UVar18.y * 0.5 + fVar16 * 0.02;
								halfExtents.z = UVar17.z * UVar18.z * 0.5 + fVar14 * 0.02;
								uVar2 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar19,halfExtents,pUVar10,orientation,-1,1);
								if (0 < (int)uVar2) {
									uVar7 = 0;
									bVar11 = 0;
									do {
										if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar10 = Wardraft_Dev_ThrowLandingSelfTest._near_;
										if (pUVar10 == null) goto LAB_02b40d98;
										if ((uint)pUVar10.Length <= uVar7) goto LAB_02b40d94;
										pUVar4 = pUVar10[uVar7];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
										if (bVar1) {
											if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pUVar10 = Wardraft_Dev_ThrowLandingSelfTest._near_;
											if (pUVar10 == null) goto LAB_02b40d98;
											if ((uint)pUVar10.Length <= uVar7) goto LAB_02b40d94;
											if (pUVar10[uVar7] == null) goto LAB_02b40d98;
											pUVar4 =  UnityEngine_Collider.get_attachedRigidbody(pUVar10[uVar7]);
											pUVar9 = g.body;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar1 = UnityEngine_Object.op_Inequality(pUVar4,pUVar9);
											bVar11 = bVar11 | bVar1;
										}
										if ((Wardraft_Dev_ThrowLandingSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar10 = Wardraft_Dev_ThrowLandingSelfTest._near_;
										if (pUVar10 == null) goto LAB_02b40d98;
										if ((uint)pUVar10.Length <= uVar7) goto LAB_02b40d94;
										pUVar10[uVar7] = 0x0;
										func_0x026009b8(pUVar10.m_Items + uVar7,0);
										uVar7 = uVar7 + 1;
									} while (uVar7 != uVar2);
									if (bVar11 != 0) {
										return bVar12;
									}
								}
							}
						}
					}
					uVar2 = (uint)pSVar3.Length;
					uVar7 = (ulong)uVar2;
					uVar13 = uVar13 + 1;
					bVar12 = (long)uVar13 < (long)(int)uVar2;
				} while ((long)uVar13 < (long)(int)uVar2);
			}
			return bVar12;
		}
		LAB_02b40d98:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ThrowLandingSelfTest.<Test>d__29))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ThrowLandingSelfTest_<Test>d__29_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static Vector3 LocalW(Rigidbody rb)
	{
		float fVar1;
		float fVar2;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o UVar13;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		if (rb != null) {
			UVar13 = UnityEngine_Rigidbody.get_rotation(rb);
			fVar7 = UVar13.w;
			fVar5 = UVar13.z;
			fVar3 = UVar13.y;
			fVar1 = UVar13.x;
			UVar13 = UnityEngine_Rigidbody.get_inertiaTensorRotation(rb);
			fVar8 = UVar13.w;
			fVar6 = UVar13.z;
			fVar4 = UVar13.y;
			fVar2 = UVar13.x;
			UVar13.x = (fVar3 * fVar6 + fVar7 * fVar2 + fVar1 * fVar8) - fVar5 * fVar4;
			UVar13.y = (fVar5 * fVar2 + fVar7 * fVar4 + fVar3 * fVar8) - fVar1 * fVar6;
			UVar13.z = (fVar1 * fVar4 + fVar7 * fVar6 + fVar5 * fVar8) - fVar3 * fVar2;
			UVar13.w = ((fVar7 * fVar8 - fVar1 * fVar2) - fVar3 * fVar4) - fVar5 * fVar6;
			UVar13 = UnityEngine_Quaternion.Inverse(UVar13);
			fVar7 = UVar13.w;
			fVar5 = UVar13.z;
			fVar3 = UVar13.y;
			fVar1 = UVar13.x;
			UVar12 = UnityEngine_Rigidbody.get_angularVelocity(rb);
			fVar6 = UVar12.z;
			fVar4 = UVar12.y;
			fVar2 = UVar12.x;
			fVar9 = fVar3 + fVar3;
			fVar10 = fVar5 + fVar5;
			fVar11 = fVar1 * (fVar1 + fVar1);
			fVar8 = fVar7 * (fVar1 + fVar1);
			UVar12.x = fVar6 * (fVar1 * fVar10 + fVar7 * fVar9) + fVar4 * (fVar1 * fVar9 - fVar7 * fVar10) + fVar2 * (1.0 - (fVar3 * fVar9 + fVar5 * fVar10));
			UVar12.y = fVar6 * (fVar3 * fVar10 - fVar8) + fVar2 * (fVar1 * fVar9 + fVar7 * fVar10) + fVar4 * (1.0 - (fVar11 + fVar5 * fVar10));
			UVar12.z = fVar2 * (fVar1 * fVar10 - fVar7 * fVar9) + fVar4 * (fVar3 * fVar10 + fVar8) + fVar6 * (1.0 - (fVar11 + fVar3 * fVar9));
			return UVar12;
		}
		ThrowNullReferenceException();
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
		System_Text_StringBuilder_o *this;
		System_Text_StringBuilder_o **ppSVar1;
		System_ValueTuple_string__float__array *pSVar2;
		System_ValueTuple_string__float__array **ppSVar3;
		UnityEngine_Collider_array *pUVar4;
		Wardraft_Dev_ThrowLandingSelfTest_StaticFields *pWVar5;
		UnityEngine_Collider_array **ppUVar6;
		System_ValueTuple_object__float__o SStack_d0;
		System_ValueTuple_object__float__o SStack_c0;
		System_ValueTuple_object__float__o SStack_b0;
		System_ValueTuple_object__float__o SStack_a0;
		System_ValueTuple_object__float__o SStack_90;
		System_ValueTuple_object__float__o SStack_80;
		System_ValueTuple_object__float__o SStack_70;
		System_ValueTuple_object__float__o SStack_60;
		System_ValueTuple_object__float__o SStack_50;

		Wardraft_Dev_ThrowLandingSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields,"");
		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(this);
		ppSVar1 = &Wardraft_Dev_ThrowLandingSelfTest.Trace;
		*ppSVar1 = this;
		func_0x026009b8(ppSVar1,this);
		pWVar5 = Wardraft_Dev_ThrowLandingSelfTest_TypeInfo.static_fields;
		(pWVar5.Origin).x = -8000.0;
		(pWVar5.Origin).y = 300.0;
		(pWVar5.Origin).z = -8000.0;
		pSVar2 =  func_0x02600adc(System_ValueTuple<string,_float>___TypeInfo,9);
		SStack_50.Item1 = 0x0;
		SStack_50.Item2 = 0.0;
		SStack_50._12_4_ = 0;
		System_ValueTuple<object,_float>.ctor(&SStack_50,"Glock",0.9, Method_System_ValueTuple<string,_float>__ctor__);
		if (pSVar2 != null) {
			if ((int)pSVar2.Length != 0) {
				pSVar2[0].Item2 = SStack_50.Item2;
				*(undefined4 *)&pSVar2[0].field_0xc = SStack_50._12_4_;
				pSVar2[0].Item1 = SStack_50.Item1;
				func_0x026009b8(pSVar2.m_Items,0);
				SStack_60.Item1 = 0x0;
				SStack_60.Item2 = 0.0;
				SStack_60._12_4_ = 0;
				System_ValueTuple<object,_float>.ctor(&SStack_60,"TEC9",1.4, Method_System_ValueTuple<string,_float>__ctor__);
				if (1 < (uint)pSVar2.Length) {
					pSVar2[1].Item2 = SStack_60.Item2;
					*(undefined4 *)&pSVar2[1].field_0xc = SStack_60._12_4_;
					pSVar2[1].Item1 = SStack_60.Item1;
					func_0x026009b8(pSVar2.m_Items + 1,0);
					SStack_70.Item1 = 0x0;
					SStack_70.Item2 = 0.0;
					SStack_70._12_4_ = 0;
					System_ValueTuple<object,_float>.ctor(&SStack_70,"MartenC5",3.2, Method_System_ValueTuple<string,_float>__ctor__);
					if (2 < (uint)pSVar2.Length) {
						pSVar2[2].Item2 = SStack_70.Item2;
						*(undefined4 *)&pSVar2[2].field_0xc = SStack_70._12_4_;
						pSVar2[2].Item1 = SStack_70.Item1;
						func_0x026009b8(pSVar2.m_Items + 2,0);
						SStack_80.Item1 = 0x0;
						SStack_80.Item2 = 0.0;
						SStack_80._12_4_ = 0;
						System_ValueTuple<object,_float>.ctor(&SStack_80,"Taiga39",3.3, Method_System_ValueTuple<string,_float>__ctor__);
						if (3 < (uint)pSVar2.Length) {
							pSVar2[3].Item2 = SStack_80.Item2;
							*(undefined4 *)&pSVar2[3].field_0xc = SStack_80._12_4_;
							pSVar2[3].Item1 = SStack_80.Item1;
							func_0x026009b8(pSVar2.m_Items + 3,0);
							SStack_90.Item1 = 0x0;
							SStack_90.Item2 = 0.0;
							SStack_90._12_4_ = 0;
							System_ValueTuple<object,_float>.ctor(&SStack_90,"Harrow12",3.5, Method_System_ValueTuple<string,_float>__ctor__);
							if (4 < (uint)pSVar2.Length) {
								pSVar2[4].Item2 = SStack_90.Item2;
								*(undefined4 *)&pSVar2[4].field_0xc = SStack_90._12_4_;
								pSVar2[4].Item1 = SStack_90.Item1;
								func_0x026009b8(pSVar2.m_Items + 4,0);
								SStack_a0.Item1 = 0x0;
								SStack_a0.Item2 = 0.0;
								SStack_a0._12_4_ = 0;
								System_ValueTuple<object,_float>.ctor(&SStack_a0,"GlockMag",-1.0, Method_System_ValueTuple<string,_float>__ctor__);
								if (5 < (uint)pSVar2.Length) {
									pSVar2[5].Item2 = SStack_a0.Item2;
									*(undefined4 *)&pSVar2[5].field_0xc = SStack_a0._12_4_;
									pSVar2[5].Item1 = SStack_a0.Item1;
									func_0x026009b8(pSVar2.m_Items + 5,0);
									SStack_b0.Item1 = 0x0;
									SStack_b0.Item2 = 0.0;
									SStack_b0._12_4_ = 0;
									System_ValueTuple<object,_float>.ctor(&SStack_b0,"MartenC5Mag",-1.0, Method_System_ValueTuple<string,_float>__ctor__);
									if (6 < (uint)pSVar2.Length) {
										pSVar2[6].Item2 = SStack_b0.Item2;
										*(undefined4 *)&pSVar2[6].field_0xc = SStack_b0._12_4_;
										pSVar2[6].Item1 = SStack_b0.Item1;
										func_0x026009b8(pSVar2.m_Items + 6,0);
										SStack_c0.Item1 = 0x0;
										SStack_c0.Item2 = 0.0;
										SStack_c0._12_4_ = 0;
										System_ValueTuple<object,_float>.ctor(&SStack_c0,"Taiga39Mag",-1.0, Method_System_ValueTuple<string,_float>__ctor__);
										if (7 < (uint)pSVar2.Length) {
											pSVar2[7].Item2 = SStack_c0.Item2;
											*(undefined4 *)&pSVar2[7].field_0xc = SStack_c0._12_4_;
											pSVar2[7].Item1 = SStack_c0.Item1;
											func_0x026009b8(pSVar2.m_Items + 7,0);
											SStack_d0.Item1 = 0x0;
											SStack_d0.Item2 = 0.0;
											SStack_d0._12_4_ = 0;
											System_ValueTuple<object,_float>.ctor(&SStack_d0,"Harrow12Shell",-1.0, Method_System_ValueTuple<string,_float>__ctor__);
											if (8 < (uint)pSVar2.Length) {
												pSVar2[8].Item2 = SStack_d0.Item2;
												*(undefined4 *)&pSVar2[8].field_0xc = SStack_d0._12_4_;
												pSVar2[8].Item1 = SStack_d0.Item1;
												func_0x026009b8(pSVar2.m_Items + 8,0);
												ppSVar3 = &Wardraft_Dev_ThrowLandingSelfTest.Items;
												*ppSVar3 = pSVar2;
												func_0x026009b8(ppSVar3,pSVar2);
												pUVar4 =  func_0x02600adc(UnityEngine_Collider___TypeInfo,0x10);
												ppUVar6 = &Wardraft_Dev_ThrowLandingSelfTest._near_;
												*ppUVar6 = pUVar4;
												func_0x026009b8(ppUVar6,pUVar4);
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
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

