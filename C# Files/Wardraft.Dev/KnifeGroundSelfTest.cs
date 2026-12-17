// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class KnifeGroundSelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 1186
{
	// Fields
	public bool hit; // 0x10
	public Vector3 first; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Body>b__0(SurfaceType sf, Vector3 pt, float it)
	{
		if (this.hit != false) {
			return;
		}
		(this.first).x = pt.x;
		(this.first).y = pt.y;
		this.hit = true;
		(this.first).z = pt.z;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KnifeGroundSelfTest.<Body>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1187
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ArmsTestKit.World A; // 0x20
	public KnifeGroundSelfTest <>4__this; // 0x28
	private KnifeGroundSelfTest.<>c__DisplayClass21_0 <>8__1; // 0x30
	private ArmsTestKit.Rig <me>5__2; // 0x38
	private NetworkedGrabbable <knife>5__3; // 0x40
	private KnifeSettings <s>5__4; // 0x48
	private float[] <dives>5__5; // 0x50
	private float[] <speeds>5__6; // 0x58
	private int <rebounds>5__7; // 0x60
	private int <wallThrows>5__8; // 0x64
	[TupleElementNames(new[] { "name", "at", "top" })]
	private ValueTuple<string, Vector3, float>[] <>7__wrap8; // 0x68
	private int <>7__wrap9; // 0x70
	[TupleElementNames(new[] { "name", "at", "top" })]
	private ValueTuple<string, Vector3, float> <surf>5__11; // 0x78
	private List<float> <slides>5__12; // 0x90
	private float <worst>5__13; // 0x98
	private string <worstWhat>5__14; // 0xA0
	private int <bad>5__15; // 0xA8
	private int <n>5__16; // 0xAC
	private int <sunk>5__17; // 0xB0
	private int <stuck>5__18; // 0xB4
	private int <notFlat>5__19; // 0xB8
	private float <deepest>5__20; // 0xBC
	private int <lane>5__21; // 0xC0
	private float[] <>7__wrap21; // 0xC8
	private int <>7__wrap22; // 0xD0
	private float <dive>5__24; // 0xD4
	private float[] <>7__wrap24; // 0xD8
	private int <>7__wrap25; // 0xE0
	private float <speed>5__27; // 0xE4
	private float[] <>7__wrap27; // 0xE8
	private int <>7__wrap28; // 0xF0
	private float <spinSign>5__30; // 0xF4
	private bool[] <>7__wrap30; // 0xF8
	private int <>7__wrap31; // 0x100
	private bool <flat>5__33; // 0x104
	private Rigidbody <body>5__34; // 0x108
	private Action<SurfaceType, Vector3, float> <onImpact>5__35; // 0x110
	private float <t0>5__36; // 0x118
	private float <still>5__37; // 0x11C
	private float <minY>5__38; // 0x120
	private bool <frozen>5__39; // 0x124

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
		UnityEngine_Rigidbody_o **ppUVar1;
		System_String_o **ppSVar2;
		System_String_o **ppSVar3;
		int iVar4;
		uint uVar5;
		int iVar6;
		byte bVar7;
		bool bVar8;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar9;
		System_Action_T1__T2__T3__o *__this_00;
		Wardraft_Interaction_ItemImpactSounds_o *pWVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		System_Collections_Generic_List_float__o *pSVar13;
		System_Object_array *pSVar14;
		long lVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_WaitForFixedUpdate_o *__this_01;
		undefined8 uVar17;
		Il2CppObject *arg1;
		System_Collections_IEnumerator_o *pSVar18;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar19;
		Il2CppObject *in_x3;
		MethodInfo *in_x4;
		int iVar20;
		uint uVar21;
		Wardraft_Holster_KnifeHolster_o *pWVar22;
		Wardraft_Interaction_HandGrabber_o *pWVar23;
		Wardraft_Dev_KnifeGroundSelfTest___c__DisplayClass21_0_o *pWVar24;
		Wardraft_Interaction_Grabbable_o *pWVar25;
		UnityEngine_Vector3_StaticFields *pUVar26;
		System_ValueTuple_string__Vector3__float__array *pSVar27;
		System_Single_array *pSVar28;
		System_Boolean_array *pSVar29;
		Wardraft_Dev_KnifeGroundSelfTest_o *__this_02;
		Wardraft_Dev_ArmsTestKit_Rig_o **ppWVar30;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar31;
		System_Text_StringBuilder_o *pSVar32;
		System_Collections_Generic_List_float__o **ppSVar33;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_KnifeSettings_o *pWVar34;
		System_String_o *pSVar35;
		System_String_o *arg1_00;
		System_ValueTuple_string__Vector3__float__o *pSVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		double dVar40;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o rel;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o rel_00;
		UnityEngine_Quaternion_o rotation;
		int iStack_10c;
		float fStack_108;
		float fStack_104;
		System_String_o *pSStack_100;
		UnityEngine_Vector3_o UStack_f8;
		float fStack_ec;
		System_ValueTuple_object__Vector3__float__o SStack_e8;
		System_String_o *pSStack_d0;
		UnityEngine_Vector3_o UStack_c8;
		float fStack_bc;
		System_ValueTuple_object__Vector3__float__o SStack_b8;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.A != null) {
				pWVar9 = Wardraft_Dev_ArmsTestKit_World.get_Me(this.A);
				ppWVar30 = &this._me_5__2;
				*ppWVar30 = pWVar9;
				func_0x026009b8(ppWVar30,pWVar9);
				if ((*ppWVar30 != null) && (pWVar22 = (*ppWVar30).knife, pWVar22 != null)) {
					this._knife_5__3 = pWVar22.mine;
					func_0x026009b8();
					pWVar34 = Wardraft_Weapons_KnifeSettings.Get();
					this._s_5__4 = pWVar34;
					func_0x026009b8(&this._s_5__4,pWVar34);
					pWVar9 = this._me_5__2;
					if ((pWVar9 != null) && (pWVar9.knife != null)) {
						pWVar23 = pWVar9.right;
						UVar48 = Wardraft_Holster_KnifeHolster.get_ZoneCenterWorld(pWVar9.knife);
						if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar18 = Wardraft_Dev_ArmsTestKit.MoveHand(pWVar23,UVar48);
						this.__2__current = pSVar18;
						func_0x026009b8(&this.__2__current,pSVar18);
						this.__1__state = 1;
						return true;
					}
				}
			}
			goto code_r0x02a25fd8;
		case 1:
			this.__1__state = -1;
			if (this._me_5__2 != null) {
				pWVar23 = this._me_5__2.right;
				if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo,method);
				}
				pSVar18 = Wardraft_Dev_ArmsTestKit.Grip(pWVar23,true,0.0);
				this.__2__current = pSVar18;
				func_0x026009b8(&this.__2__current,pSVar18);
				this.__1__state = 2;
				return true;
			}
			goto code_r0x02a25fd8;
		case 2:
			this.__1__state = -1;
			if (((this._me_5__2 == null) || (pWVar23 = this._me_5__2.right, pWVar23 == null)) || (this._knife_5__3 == null)) goto code_r0x02a25fd8;
			x = pWVar23._Held_k__BackingField;
			pWVar25 = this._knife_5__3._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			if (x == null) {
		code_r0x02a24578:
				x = 0x0;
			}
			else {
				bVar7 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((x.klass)._2).naturalAligment < bVar7) goto code_r0x02a24578;
				if (((x.klass)._2).typeHierarchy [(ulong)bVar7 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					x = 0x0;
				}
			}
			bVar8 = UnityEngine_Object.op_Inequality(x,pWVar25);
			if (bVar8) {
				if (__this_02 != null) {
					bVar8 = false;
					pSVar12 = "could not draw the knife from the sheath";
		code_r0x02a25e94:
					Wardraft_Dev_KnifeGroundSelfTest.Check(__this_02,bVar8,pSVar12,in_x3);
					return false;
				}
				goto code_r0x02a25fd8;
			}
			pSVar27 =  func_0x02600adc(System_ValueTuple<string,_Vector3,_float>___TypeInfo,2);
			SStack_b8.Item1 = 0x0;
			SStack_b8.Item2.x = 0.0;
			SStack_b8.Item2.y = 0.0;
			SStack_b8.Item2.z = 0.0;
			SStack_b8.Item3 = 0.0;
			UVar48.z = -12.0;
			UVar48.x = -30.0;
			UVar48.y = 0.0;
			System_ValueTuple<object,_Vector3,_float>.ctor(&SStack_b8,"concrete",UVar48,0.1, Method_System_ValueTuple<string,_Vector3,_float>__ctor__);
			if (pSVar27 == null) goto code_r0x02a25fd8;
			UStack_c8.x = SStack_b8.Item2.x;
			UStack_c8.y = SStack_b8.Item2.y;
			pSStack_d0 = SStack_b8.Item1;
			UStack_c8.z = SStack_b8.Item2.z;
			fStack_bc = SStack_b8.Item3;
			if ((int)pSVar27.Length != 0) {
				*(undefined8 *)&pSVar27[0].Item2.z = SStack_b8._16_8_;
				pSVar27[0].Item2.x = SStack_b8.Item2.x;
				pSVar27[0].Item2.y = SStack_b8.Item2.y;
				pSVar27[0].Item1 = SStack_b8.Item1;
				func_0x026009b8(pSVar27.m_Items,0);
				SStack_e8.Item1 = 0x0;
				SStack_e8.Item2.x = 0.0;
				SStack_e8.Item2.y = 0.0;
				SStack_e8.Item2.z = 0.0;
				SStack_e8.Item3 = 0.0;
				UVar49.z = -12.0;
				UVar49.x = 12.0;
				UVar49.y = 0.0;
				System_ValueTuple<object,_Vector3,_float>.ctor(&SStack_e8,"snow",UVar49,0.0, Method_System_ValueTuple<string,_Vector3,_float>__ctor__);
				UStack_f8.z = SStack_e8.Item2.z;
				fStack_ec = SStack_e8.Item3;
				UStack_f8.x = SStack_e8.Item2.x;
				UStack_f8.y = SStack_e8.Item2.y;
				pSStack_100 = SStack_e8.Item1;
				if (1 < (uint)pSVar27.Length) {
					*(undefined8 *)&pSVar27[1].Item2.z = SStack_e8._16_8_;
					pSVar27[1].Item2.x = SStack_e8.Item2.x;
					pSVar27[1].Item2.y = SStack_e8.Item2.y;
					pSVar27[1].Item1 = SStack_e8.Item1;
					func_0x026009b8(pSVar27.m_Items + 1,0);
					pSVar28 = func_0x02600adc(float___TypeInfo,4);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar28, _Field_<PrivateImplementationDetails>_570A63AC0DC3B8BB9925D99BAD29B660889273E7313C07757F15BAB444BAB981);
					this._dives_5__5 = pSVar28;
					func_0x026009b8(&this._dives_5__5,pSVar28);
					pSVar28 = func_0x02600adc(float___TypeInfo,2);
					if (pSVar28 != null) {
						iVar20 = (int)pSVar28.Length;
						if ((iVar20 == 0) || (pSVar28[0] = 9.0, iVar20 == 1)) goto code_r0x02a25fdc;
						pSVar28[1] = 15.0;
						this._speeds_5__6 = pSVar28;
						func_0x026009b8();
						this.__7__wrap8 = pSVar27;
						func_0x026009b8(&this.__7__wrap8,pSVar27);
						uVar21 = 0;
						this.__7__wrap9 = 0;
						while( true ) {
							pSVar27 = this.__7__wrap8;
							if (pSVar27 == null) break;
							uVar5 = (uint)pSVar27.Length;
							if ((int)uVar5 <= (int)uVar21) {
								this.__7__wrap8 = 0x0;
								func_0x026009b8(&this.__7__wrap8,0);
								this._rebounds_5__7 = 0;
								this._wallThrows_5__8 = 0;
								pSVar29 = func_0x02600adc(bool___TypeInfo,2);
								if (pSVar29 != null) {
									if ((uint)pSVar29.Length < 2) goto code_r0x02a25fdc;
									pSVar29[1] = true;
									this.__7__wrap30 = pSVar29;
									func_0x026009b8(&this.__7__wrap30);
									uVar21 = 0;
									this.__7__wrap9 = 0;
									goto code_r0x02a25e0c;
								}
								break;
							}
							if (uVar5 <= uVar21) goto code_r0x02a25fdc;
							fVar38 = pSVar27[(int)uVar21].Item2.x;
							fVar37 = pSVar27[(int)uVar21].Item2.y;
							pSVar12 = pSVar27[(int)uVar21].Item1;
							*(undefined8 *)&(this._surf_5__11).Item2.z = *(undefined8 *)&pSVar27[(int)uVar21].Item2.z;
							(this._surf_5__11).Item2.x = fVar38;
							(this._surf_5__11).Item2.y = fVar37;
							(this._surf_5__11).Item1 = pSVar12;
							func_0x026009b8(&this._surf_5__11,0);
							pSVar13 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
							System_Collections_Generic_List<float>.ctor(pSVar13, Method_System_Collections_Generic_List<float>__ctor__);
							this._slides_5__12 = pSVar13;
							func_0x026009b8(&this._slides_5__12,pSVar13);
							this._worst_5__13 = 0.0;
							this._worstWhat_5__14 = "";
							func_0x026009b8();
							this.__7__wrap21 = this._dives_5__5;
							this._bad_5__15 = 0;
							this._n_5__16 = 0;
							this._sunk_5__17 = 0;
							this._stuck_5__18 = 0;
							this._lane_5__21 = 0;
							this._notFlat_5__19 = 0;
							this._deepest_5__20 = 0.0;
							func_0x026009b8(&this.__7__wrap21);
							uVar21 = 0;
							this.__7__wrap22 = 0;
							while( true ) {
								pSVar28 = this.__7__wrap21;
								if (pSVar28 == null) goto code_r0x02a25fd8;
								uVar5 = (uint)pSVar28.Length;
								if ((int)uVar5 <= (int)uVar21) break;
								if (uVar5 <= uVar21) goto code_r0x02a25fdc;
								fVar38 = pSVar28[(int)uVar21];
								this.__7__wrap24 = this._speeds_5__6;
								this._dive_5__24 = fVar38;
								func_0x026009b8(&this.__7__wrap24);
								uVar21 = 0;
								this.__7__wrap25 = 0;
								while( true ) {
									pSVar28 = this.__7__wrap24;
									if (pSVar28 == null) goto code_r0x02a25fd8;
									uVar5 = (uint)pSVar28.Length;
									if ((int)uVar5 <= (int)uVar21) break;
									if (uVar5 <= uVar21) goto code_r0x02a25fdc;
									this._speed_5__27 = pSVar28[(int)uVar21];
									pSVar28 = func_0x02600adc(float___TypeInfo,2);
									if (pSVar28 == null) goto code_r0x02a25fd8;
									iVar20 = (int)pSVar28.Length;
									if ((iVar20 == 0) || (pSVar28[0] = 1.0, iVar20 == 1)) goto code_r0x02a25fdc;
									pSVar28[1] = -1.0;
									this.__7__wrap27 = pSVar28;
									func_0x026009b8(&this.__7__wrap27);
									uVar21 = 0;
									this.__7__wrap28 = 0;
									while( true ) {
										pSVar28 = this.__7__wrap27;
										if (pSVar28 == null) goto code_r0x02a25fd8;
										uVar5 = (uint)pSVar28.Length;
										if ((int)uVar5 <= (int)uVar21) break;
										if (uVar5 <= uVar21) goto code_r0x02a25fdc;
										this._spinSign_5__30 = pSVar28[(int)uVar21];
										pSVar29 = func_0x02600adc(bool___TypeInfo,2);
										if (pSVar29 == null) goto code_r0x02a25fd8;
										if ((uint)pSVar29.Length < 2) goto code_r0x02a25fdc;
										pSVar29[1] = true;
										this.__7__wrap30 = pSVar29;
										func_0x026009b8(&this.__7__wrap30);
										uVar21 = 0;
										this.__7__wrap31 = 0;
		code_r0x02a255d8:
										pSVar29 = this.__7__wrap30;
										if (pSVar29 == null) goto code_r0x02a25fd8;
										uVar5 = (uint)pSVar29.Length;
										if ((int)uVar21 < (int)uVar5) {
											if (uVar5 <= uVar21) goto code_r0x02a25fdc;
											this._flat_5__33 = pSVar29[(int)uVar21];
											pWVar24 =  func_0x02600c80(Wardraft_Dev_KnifeGroundSelfTest_<>c__DisplayClass21_0_TypeInfo);
											System_Object.ctor(pWVar24);
											this.__8__1 = pWVar24;
											func_0x026009b8(&this.__8__1,pWVar24);
											if (this.A == null) goto code_r0x02a25fd8;
											iVar4 = this._lane_5__21;
											iVar20 = iVar4 + 7;
											if (-1 < iVar4) {
												iVar20 = iVar4;
											}
											rel.y = (this._surf_5__11).Item2.y + (this._surf_5__11).Item3 + 1.4;
											rel.z = (float)(iVar20 >> 3) * 6.0 + (this._surf_5__11).Item2.z;
											rel.x = (float)(iVar4 % 8) * 2.2 + (this._surf_5__11).Item2.x;
											UVar48 = Wardraft_Dev_ArmsTestKit_World.W(this.A,rel);
											fVar38 = this._dive_5__24;
											this._lane_5__21 = this._lane_5__21 + 1;
											rotation = UnityEngine_Quaternion.AngleAxis(fVar38,UnityEngine_Vector3. rightVector);
											UVar49 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3. forwardVector);
											pWVar9 = this._me_5__2;
											pWVar31 = this._knife_5__3;
											fVar37 = this._speed_5__27;
											fVar38 = this._spinSign_5__30;
											bVar8 = this._flat_5__33;
											pWVar34 = this._s_5__4;
											if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar18 = Wardraft_Dev_KnifeGroundSelfTest.Throw(pWVar9,pWVar31,UVar48,UVar49,fVar37,fVar38,bVar8 != false, pWVar34,in_x4);
											this.__2__current = pSVar18;
											func_0x026009b8(&this.__2__current,pSVar18);
											iVar20 = 3;
											goto code_r0x02a25d74;
										}
										this.__7__wrap30 = 0x0;
										func_0x026009b8(&this.__7__wrap30,0);
										uVar21 = this.__7__wrap28 + 1;
										this.__7__wrap28 = uVar21;
									}
									this.__7__wrap27 = 0x0;
									func_0x026009b8(&this.__7__wrap27,0);
									uVar21 = this.__7__wrap25 + 1;
									this.__7__wrap25 = uVar21;
								}
								this.__7__wrap24 = 0x0;
								func_0x026009b8(&this.__7__wrap24,0);
								uVar21 = this.__7__wrap22 + 1;
								this.__7__wrap22 = uVar21;
							}
							this.__7__wrap21 = 0x0;
							func_0x026009b8(&this.__7__wrap21,0);
							ppSVar33 = &this._slides_5__12;
							if (*ppSVar33 == null) break;
							System_Collections_Generic_List<float>.Sort(*ppSVar33, Method_System_Collections_Generic_List<float>_Sort__);
							pSVar13 = *ppSVar33;
							if (pSVar13 == null) break;
							iVar20 = pSVar13._size;
							if (iVar20 < 0) {
								iVar20 = iVar20 + 1;
							}
							fVar38 = System_Collections_Generic_List<float>.get_Item(pSVar13,iVar20 >> 1,  Method_System_Collections_Generic_List<float>_get_Item__);
							iVar20 = this._bad_5__15;
							pSVar14 = func_0x02600adc(object___TypeInfo,6);
							pSVar36 = &this._surf_5__11;
							pSVar12 = pSVar36.Item1;
							if (pSVar14 == null) break;
							if ((pSVar12 != null) && (lVar15 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((int)pSVar14.Length == 0) goto code_r0x02a25fdc;
							pSVar14[0] = pSVar12;
							func_0x026009b8(pSVar14.m_Items,pSVar12);
							SStack_b8.Item1 = CONCAT44(SStack_b8.Item1._4_4_,this._n_5__16);
							pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_b8);
							if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 2) goto code_r0x02a25fdc;
							pSVar14[1] = pIVar11;
							func_0x026009b8(pSVar14.m_Items + 1,pIVar11);
							SStack_e8.Item1 = CONCAT44(SStack_e8.Item1._4_4_,0x3fc00000);
							pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_e8);
							if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 3) goto code_r0x02a25fdc;
							pSVar14[2] = pIVar11;
							func_0x026009b8(pSVar14.m_Items + 2,pIVar11);
							fStack_104 = fVar38;
							pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_104);
							if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 4) goto code_r0x02a25fdc;
							pSVar14[3] = pIVar11;
							func_0x026009b8(pSVar14.m_Items + 3,pIVar11);
							fStack_108 = this._worst_5__13;
							pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_108);
							if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 5) goto code_r0x02a25fdc;
							pSVar14[4] = pIVar11;
							func_0x026009b8(pSVar14.m_Items + 4,pIVar11);
							pSVar12 = this._worstWhat_5__14;
							if ((pSVar12 != null) && (lVar15 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 6) goto code_r0x02a25fdc;
							pSVar14[5] = pSVar12;
							func_0x026009b8(pSVar14.m_Items + 5,pSVar12);
							pSVar12 = System_String.Format("{0}: {1} fast throws at the ground all stop within {2} m of the first hit (median {3:F2} m, worst {4:F2} m at {5})",pSVar14);
							if (__this_02 == null) break;
							Wardraft_Dev_KnifeGroundSelfTest.Check(__this_02,iVar20 == 0,pSVar12,in_x3);
							if (this._sunk_5__17 == 0) {
								bVar8 = this._stuck_5__18 == 0;
							}
							else {
								bVar8 = false;
							}
							pSVar14 = func_0x02600adc(object___TypeInfo,4);
							if (pSVar14 == null) break;
							pSVar12 = pSVar36.Item1;
							if ((pSVar12 != null) && (lVar15 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((int)pSVar14.Length == 0) goto code_r0x02a25fdc;
							pSVar14[0] = pSVar12;
							func_0x026009b8(pSVar14.m_Items,pSVar12);
							SStack_b8.Item1 = CONCAT44(SStack_b8.Item1._4_4_,this._sunk_5__17);
							pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_b8);
							if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 2) goto code_r0x02a25fdc;
							pSVar14[1] = pIVar11;
							func_0x026009b8(pSVar14.m_Items + 1,pIVar11);
							SStack_e8.Item1 = CONCAT44(SStack_e8.Item1._4_4_,this._deepest_5__20 * 100.0);
							pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_e8);
							if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 3) goto code_r0x02a25fdc;
							pSVar14[2] = pIVar11;
							func_0x026009b8(pSVar14.m_Items + 2,pIVar11);
							fStack_104 = (float)this._stuck_5__18;
							pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_104);
							if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
							if ((uint)pSVar14.Length < 4) goto code_r0x02a25fdc;
							pSVar14[3] = pIVar11;
							func_0x026009b8(pSVar14.m_Items + 3,pIVar11);
							pSVar12 = System_String.Format("{0}: never sinks in / falls through ({1}, deepest {2:F1} cm into the ground) or sticks ({3})",pSVar14);
							Wardraft_Dev_KnifeGroundSelfTest.Check(__this_02,bVar8,pSVar12,in_x3);
							iVar4 = this._notFlat_5__19;
							iVar6 = this._n_5__16;
							pSVar12 = (this._surf_5__11).Item1;
							fStack_108 = (float)(iVar6 - iVar4);
							pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_108);
							iStack_10c = this._n_5__16;
							in_x3 = func_0x02600b74(int_TypeInfo,&iStack_10c);
							in_x4 = 0x0;
							pSVar12 = System_String.Format("{0}: settles lying flat ({1}/{2})",pSVar12,pIVar11,in_x3);
							iVar20 = iVar6 + 7;
							if (-1 < iVar6) {
								iVar20 = iVar6;
							}
							Wardraft_Dev_KnifeGroundSelfTest.Check(__this_02,iVar4 <= iVar20 >> 3,pSVar12,in_x3);
							this._slides_5__12 = 0x0;
							func_0x026009b8(ppSVar33,0);
							this._worstWhat_5__14 = 0x0;
							func_0x026009b8(&this._worstWhat_5__14,0);
							pSVar36.Item1 = 0x0;
							(this._surf_5__11).Item2.x = 0.0;
							(this._surf_5__11).Item2.y = 0.0;
							*(undefined8 *)&(this._surf_5__11).Item2.z = 0;
							uVar21 = this.__7__wrap9 + 1;
							this.__7__wrap9 = uVar21;
						}
					}
					goto code_r0x02a25fd8;
				}
			}
			goto code_r0x02a25fdc;
		case 3:
			this.__1__state = -1;
			if ((this._knife_5__3 == null) || (pWVar25 = this._knife_5__3._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a25fd8;
			this._body_5__34 = pWVar25.body;
			func_0x026009b8(&this._body_5__34);
			pWVar24 = this.__8__1;
			if (pWVar24 == null) goto code_r0x02a25fd8;
			pWVar24.hit = false;
			pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar38 = (pUVar26.zeroVector).y;
			fVar37 = (pUVar26.zeroVector).z;
			(pWVar24.first).x = (pUVar26.zeroVector).x;
			(pWVar24.first).y = fVar38;
			(pWVar24.first).z = fVar37;
			pWVar24 = this.__8__1;
			__this_00 =  func_0x02600c80(System_Action<SurfaceType,_Vector3,_float>_TypeInfo);
			in_x3 = 0x0;
			System_Action<Int32Enum,_Vector3,_float>.ctor(__this_00,pWVar24, (longlong)Method_Wardraft_Dev_KnifeGroundSelfTest_<>c__DisplayClass21_0_<Body>b__0__, 0x0);
			this._onImpact_5__35 = __this_00;
			func_0x026009b8(&this._onImpact_5__35,__this_00);
			if (((this._knife_5__3 == null) || (pWVar25 = this._knife_5__3._Grabbable_k__BackingField, pWVar25 == null)) || (pWVar10 = pWVar25._ImpactSounds_k__BackingField, pWVar10 == null)) goto code_r0x02a25fd8;
			Wardraft_Interaction_ItemImpactSounds.add_Impact(pWVar10,this._onImpact_5__35);
			fVar38 = UnityEngine_Time.get_time();
			this._t0_5__36 = fVar38;
			this._still_5__37 = 0.0;
			this._minY_5__38 = 99.0;
			this._frozen_5__39 = false;
			break;
		case 4:
			this.__1__state = -1;
			break;
		case 5:
			this.__1__state = -1;
			if ((this._knife_5__3 == null) || (pWVar25 = this._knife_5__3._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a25fd8;
			this._body_5__34 = pWVar25.body;
			func_0x026009b8(&this._body_5__34);
			if (this.A == null) goto code_r0x02a25fd8;
			UVar48 = Wardraft_Dev_ArmsTestKit_World.W(this.A,(UnityEngine_Vector3_o)(ZEXT412(0x41c66666) << 0x40));
			this._worst_5__13 = UVar48.z;
			this._dive_5__24 = 0.0;
			this._frozen_5__39 = false;
			fVar38 = UnityEngine_Time.get_time();
			this._speed_5__27 = fVar38;
			goto code_r0x02a24970;
		case 6:
			this.__1__state = -1;
		code_r0x02a24970:
			fVar38 = UnityEngine_Time.get_time();
			if (1.2 <= fVar38 - this._speed_5__27) {
				if (0.6 < this._dive_5__24) {
					this._rebounds_5__7 = this._rebounds_5__7 + 1;
				}
				pSVar12 = "    wall throw {0} spin {1}: bounced back at up to {2:F1} m/s";
				if (__this_02 != null) {
					pSVar32 = __this_02.report;
					ppSVar3 = &"point first";
					if (this._flat_5__33 != false) {
						ppSVar3 = &"flat";
					}
					ppSVar2 = &"+";
					if (this._deepest_5__20 <= 0.0) {
						ppSVar2 = &"-";
					}
					pSVar35 = *ppSVar3;
					arg1_00 = *ppSVar2;
					SStack_b8.Item1 = CONCAT44(SStack_b8.Item1._4_4_,this._dive_5__24);
					pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_b8);
					in_x4 = 0x0;
					pSVar12 = System_String.Format(pSVar12,pSVar35,arg1_00,pIVar11);
					if (pSVar32 != null) {
						System_Text_StringBuilder.AppendLine(pSVar32,pSVar12);
						this._body_5__34 = 0x0;
						func_0x026009b8(&this._body_5__34,0);
						uVar21 = this._lane_5__21 + 1;
						this._lane_5__21 = uVar21;
						goto code_r0x02a25ddc;
					}
				}
				goto code_r0x02a25fd8;
			}
			if (this._frozen_5__39 != false) goto code_r0x02a253fc;
			if (this._body_5__34 == null) goto code_r0x02a25fd8;
			UVar48 = UnityEngine_Rigidbody.get_worldCenterOfMass(this._body_5__34);
			uVar17 = 0xbe4ccccd;
			fVar38 = this._worst_5__13 + -0.2;
			if (UVar48.z <= fVar38) {
				if (this._frozen_5__39 != false) goto code_r0x02a253fc;
			}
			else {
				this._frozen_5__39 = true;
		code_r0x02a253fc:
				uVar42 = 0;
				if (this._body_5__34 == null) goto code_r0x02a25fd8;
				fVar38 = this._dive_5__24;
				UVar48 = UnityEngine_Rigidbody.get_velocity(this._body_5__34);
				uVar17 = CONCAT44(uVar42,UVar48.y);
				if (fVar38 <= -UVar48.z) {
					fVar38 = -UVar48.z;
				}
				this._dive_5__24 = fVar38;
			}
			__this_01 =  func_0x02600c80(fVar38,uVar17,UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(__this_01);
			this.__2__current = __this_01;
			func_0x026009b8(&this.__2__current,__this_01);
			iVar20 = 6;
			goto code_r0x02a25d74;
		}
		fVar38 = UnityEngine_Time.get_time();
		uVar42 = 0;
		if (6.0 <= fVar38 - this._t0_5__36) goto code_r0x02a24860;
		pWVar31 = this._knife_5__3;
		pMVar19 = extraout_x1_00;
		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar19 = extraout_x1_01;
		}
		fVar38 = Wardraft_Dev_KnifeGroundSelfTest.LowestPoint(pWVar31,pMVar19);
		if (fVar38 < 98.0) {
			if (this.A == null) goto code_r0x02a25fd8;
			fVar38 = fVar38 - (this.A.origin).y;
			fVar37 = this._minY_5__38;
			if (fVar38 <= this._minY_5__38) {
				fVar37 = fVar38;
			}
			this._minY_5__38 = fVar37;
		}
		if (this._body_5__34 == null) goto code_r0x02a25fd8;
		bVar8 = UnityEngine_Rigidbody.get_isKinematic(this._body_5__34);
		if (bVar8) {
		code_r0x02a24728:
			this._frozen_5__39 = true;
		}
		else {
			if ((this._knife_5__3 == null) || (pWVar25 = this._knife_5__3._Grabbable_k__BackingField, pWVar25 == null)) goto code_r0x02a25fd8;
			if (pWVar25.holdStill != false) goto code_r0x02a24728;
		}
		if (this._body_5__34 == null) goto code_r0x02a25fd8;
		UVar48 = UnityEngine_Rigidbody.get_velocity(this._body_5__34);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar38 = 0.0;
		if (SQRT(UVar48.z * UVar48.z + UVar48.x * UVar48.x + UVar48.y * UVar48.y) < 0.05) {
			if (this._body_5__34 == null) goto code_r0x02a25fd8;
			UVar48 = UnityEngine_Rigidbody.get_angularVelocity(this._body_5__34);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar38 = 0.0;
			if (SQRT(UVar48.z * UVar48.z + UVar48.x * UVar48.x + UVar48.y * UVar48.y) < 0.3) {
				fVar38 = this._still_5__37;
				fVar37 = UnityEngine_Time.get_deltaTime();
				fVar38 = fVar38 + fVar37;
			}
		}
		this._still_5__37 = fVar38;
		if (this.__8__1 == null) goto code_r0x02a25fd8;
		if (this.__8__1.hit == false) {
		code_r0x02a25214:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar20 = 4;
		code_r0x02a25d74:
			this.__1__state = iVar20;
			return true;
		}
		uVar42 = 0;
		if (this._still_5__37 <= 1.0) {
			if (this._body_5__34 == null) goto code_r0x02a25fd8;
			uVar42 = 0;
			bVar8 = UnityEngine_Rigidbody.IsSleeping(this._body_5__34);
			if (!bVar8) goto code_r0x02a25214;
		}
		code_r0x02a24860:
		if (((this._knife_5__3 != null) && (pWVar25 = this._knife_5__3._Grabbable_k__BackingField, pWVar25 != null)) && (pWVar10 = pWVar25._ImpactSounds_k__BackingField, pWVar10 != null)) {
			Wardraft_Interaction_ItemImpactSounds.remove_Impact(pWVar10,this._onImpact_5__35);
			if (this._body_5__34 != null) {
				UVar48 = UnityEngine_Rigidbody.get_worldCenterOfMass(this._body_5__34);
				pWVar24 = this.__8__1;
				if (pWVar24 != null) {
					if (pWVar24.hit == false) {
						fVar38 = 99.0;
					}
					else {
						fVar37 = (pWVar24.first).x;
						fVar38 = (pWVar24.first).z;
						fVar37 = UVar48.x - fVar37;
						fVar38 = UVar48.z - fVar38;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar38 = SQRT(fVar37 * fVar37 + fVar38 * fVar38);
					}
					pMVar19 = Method_System_Collections_Generic_List<float>_Add__;
					pSVar13 = this._slides_5__12;
					if (pSVar13 != null) {
						pSVar28 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						if (pSVar28 != null) {
							uVar21 = pSVar13._size;
							if (uVar21 < (uint)pSVar28.Length) {
								pSVar13._size = uVar21 + 1;
								pSVar28[(int)uVar21] = fVar38;
							}
							else {
								System_Collections_Generic_List<float>.AddWithResize(pSVar13,fVar38, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
							}
							this._n_5__16 = this._n_5__16 + 1;
							pSVar14 = func_0x02600adc(object___TypeInfo,4);
							SStack_b8.Item1 = CONCAT44(SStack_b8.Item1._4_4_,this._dive_5__24);
							pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_b8);
							if (pSVar14 != null) {
								if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
								if ((int)pSVar14.Length == 0) goto code_r0x02a25fdc;
								pSVar14[0] = pIVar11;
								func_0x026009b8(pSVar14.m_Items,pIVar11);
								SStack_e8.Item1 = CONCAT44(SStack_e8.Item1._4_4_,this._speed_5__27);
								pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_e8);
								if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
								if ((uint)pSVar14.Length < 2) goto code_r0x02a25fdc;
								pSVar14[1] = pIVar11;
								func_0x026009b8(pSVar14.m_Items + 1,pIVar11);
								pSVar12 = "{0:F0}° dive, {1:F0} m/s, spin {2}, {3}";
								ppSVar3 = &"+";
								if (this._spinSign_5__30 <= 0.0) {
									ppSVar3 = &"-";
								}
								pSVar35 = *ppSVar3;
								if ((pSVar35 != null) && (lVar15 = func_0x02600b70(pSVar35,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
								if ((uint)pSVar14.Length < 3) goto code_r0x02a25fdc;
								pSVar14[2] = pSVar35;
								func_0x026009b8(pSVar14.m_Items + 2,pSVar35);
								ppSVar3 = &"point first";
								if (this._flat_5__33 != false) {
									ppSVar3 = &"flat";
								}
								pSVar35 = *ppSVar3;
								if ((pSVar35 != null) && (lVar15 = func_0x02600b70(pSVar35,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02a25d68;
								if ((uint)pSVar14.Length < 4) goto code_r0x02a25fdc;
								pSVar14[3] = pSVar35;
								func_0x026009b8(pSVar14.m_Items + 3,pSVar35);
								pSVar12 = System_String.Format(pSVar12,pSVar14);
								if (this._worst_5__13 < fVar38) {
									this._worstWhat_5__14 = pSVar12;
									this._worst_5__13 = fVar38;
									func_0x026009b8(&this._worstWhat_5__14,pSVar12);
								}
								if (1.5 < fVar38) {
									this._bad_5__15 = this._bad_5__15 + 1;
									if (__this_02 == null) goto code_r0x02a25fd8;
									pSVar32 = __this_02.report;
									SStack_b8.Item1 = CONCAT44(SStack_b8.Item1._4_4_,fVar38);
									pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_b8);
									in_x3 = 0x0;
									pSVar35 = System_String.Format("    slid {0:F2} m: {1}",pIVar11,pSVar12);
									if (pSVar32 == null) goto code_r0x02a25fd8;
									System_Text_StringBuilder.AppendLine(pSVar32,pSVar35);
								}
								fVar37 = (this._surf_5__11).Item3;
								fVar44 = fVar37 - this._minY_5__38;
								fVar38 = this._deepest_5__20;
								if (this._deepest_5__20 <= fVar44) {
									fVar38 = fVar44;
								}
								this._deepest_5__20 = fVar38;
								if (this._minY_5__38 < fVar37 + -0.02) {
									this._sunk_5__17 = this._sunk_5__17 + 1;
								}
								if (this._frozen_5__39 != false) {
									this._stuck_5__18 = this._stuck_5__18 + 1;
								}
								if ((this._knife_5__3 != null) && (pUVar16 = UnityEngine_Component.get_transform(this._knife_5__3), pUVar16 != null)) {
									UVar48 = UnityEngine_Transform.get_right(pUVar16);
									fVar44 = UVar48.z;
									fVar37 = UVar48.y;
									fVar38 = UVar48.x;
									pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar47 = (pUVar26.upVector).x;
									fVar46 = (pUVar26.upVector).y;
									fVar45 = (pUVar26.upVector).z;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar39 = SQRT((fVar44 * fVar44 + fVar38 * fVar38 + fVar37 * fVar37) * (fVar45 * fVar45 + fVar47 * fVar47 + fVar46 * fVar46));
									fVar41 = 0.0;
									if (1e-15 <= fVar39) {
										fVar39 = (fVar44 * fVar45 + fVar38 * fVar47 + fVar37 * fVar46) / fVar39;
										if (fVar39 < -1.0) {
											fVar39 = -1.0;
										}
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										dVar40 = (double)FUN_05699c10((double)fVar39);
										fVar41 = (float)dVar40 * 57.29578;
									}
									if (180.0 - fVar41 <= fVar41) {
										fVar41 = 180.0 - fVar41;
									}
									ppUVar1 = &this._body_5__34;
									if (fVar41 <= 45.6) {
		code_r0x02a251d0:
										this.__8__1 = 0x0;
										func_0x026009b8(&this.__8__1,0);
										this._body_5__34 = 0x0;
										func_0x026009b8(ppUVar1,0);
										this._onImpact_5__35 = 0x0;
										func_0x026009b8(&this._onImpact_5__35,0);
										uVar21 = this.__7__wrap31 + 1;
										this.__7__wrap31 = uVar21;
										goto code_r0x02a255d8;
									}
									this._notFlat_5__19 = this._notFlat_5__19 + 1;
									if (__this_02 != null) {
										pSVar32 = __this_02.report;
										pSVar14 = func_0x02600adc(object___TypeInfo,6);
										SStack_b8.Item1 = CONCAT44(SStack_b8.Item1._4_4_,fVar41);
										pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_b8);
										if (pSVar14 != null) {
											if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) {
		code_r0x02a25d68:
												uVar17 = func_0x02600cac();
												FUN_02600b5c(uVar17,0);
											}
											if ((int)pSVar14.Length != 0) {
												pSVar14[0] = pIVar11;
												func_0x026009b8(pSVar14.m_Items,pIVar11);
												if ((pSVar12 != null) && (lVar15 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1). element_class), lVar15 == 0)) goto code_r0x02a25d68;
												if (1 < (uint)pSVar14.Length) {
													pSVar14[1] = pSVar12;
													func_0x026009b8(pSVar14.m_Items + 1,pSVar12);
													if (*ppUVar1 != null) {
														UVar48 = UnityEngine_Rigidbody.get_velocity(*ppUVar1);
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														SStack_e8.Item1 =  CONCAT44(SStack_e8.Item1._4_4_, SQRT(UVar48.z * UVar48.z + UVar48.x * UVar48.x + UVar48.y * UVar48.y));
														pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_e8);
														if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1). element_class), lVar15 == 0)) goto code_r0x02a25d68;
														if ((uint)pSVar14.Length < 3) goto code_r0x02a25fdc;
														pSVar14[2] = pIVar11;
														func_0x026009b8(pSVar14.m_Items + 2,pIVar11);
														if (*ppUVar1 != null) {
															UVar48 = UnityEngine_Rigidbody.get_angularVelocity(*ppUVar1);
															if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															uVar42 = 0;
															uVar43 = 0;
															fStack_104 = SQRT(UVar48.z * UVar48.z + UVar48.x * UVar48.x + UVar48.y * UVar48.y);
															pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_104);
															if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1). element_class), lVar15 == 0)) goto code_r0x02a25d68;
															if ((uint)pSVar14.Length < 4) goto code_r0x02a25fdc;
															pSVar14[3] = pIVar11;
															func_0x026009b8(pSVar14.m_Items + 3,pIVar11);
															if (*ppUVar1 != null) {
																bVar8 = UnityEngine_Rigidbody.IsSleeping(*ppUVar1);
																iStack_10c = CONCAT31(iStack_10c._1_3_,bVar8);
																pIVar11 = func_0x02600b74(bool_TypeInfo,&iStack_10c);
																if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1). element_class), lVar15 == 0)) goto code_r0x02a25d68;
																if ((uint)pSVar14.Length < 5) goto code_r0x02a25fdc;
																pSVar14[4] = pIVar11;
																func_0x026009b8(pSVar14.m_Items + 4,pIVar11);
																if ((this._knife_5__3 != null) && (pUVar16 = UnityEngine_Component.get_transform( this._knife_5__3), pUVar16 != null)) {
																	UVar48 = UnityEngine_Transform.get_position(pUVar16);
																	if (this.A != null) {
																		fStack_108 = UVar48.y - (this.A.origin).y;
																		pIVar11 =  func_0x02600b74(fStack_108,CONCAT44(uVar42,UVar48.y), CONCAT44(uVar43,UVar48.z),float_TypeInfo,&fStack_108);
																		if ((pIVar11 != null) && (lVar15 = func_0x02600b70(pIVar11,(((pSVar14.obj).klass)._1). element_class), lVar15 == 0)) goto code_r0x02a25d68;
																		if ((uint)pSVar14.Length < 6) goto code_r0x02a25fdc;
																		pSVar14[5] = pIVar11;
																		func_0x026009b8(pSVar14.m_Items + 5,pIVar11);
																		pSVar12 = System_String.Format("    not flat: {0:F0}° from flat ({1}), still moving {2:F2} m/s, {3:F2} rad/s, sleeping {4}, at y {5:F3}",pSVar14);
																		if (pSVar32 != null) {
																			System_Text_StringBuilder.AppendLine(pSVar32,pSVar12);
																			goto code_r0x02a251d0;
																		}
																	}
																}
															}
														}
													}
													goto code_r0x02a25fd8;
												}
											}
		code_r0x02a25fdc:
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
		code_r0x02a25fd8:
		ThrowNullReferenceException();
		code_r0x02a25e0c:
		pSVar29 = this.__7__wrap30;
		if (pSVar29 == null) goto code_r0x02a25fd8;
		uVar5 = (uint)pSVar29.Length;
		if ((int)uVar5 <= (int)uVar21) {
			this.__7__wrap30 = 0x0;
			func_0x026009b8(&this.__7__wrap30,0);
			iVar20 = this._rebounds_5__7;
			iVar4 = this._wallThrows_5__8;
			SStack_b8.Item1 = CONCAT44(SStack_b8.Item1._4_4_,iVar20);
			pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_b8);
			SStack_e8.Item1 = CONCAT44(SStack_e8.Item1._4_4_,this._wallThrows_5__8);
			arg1 = func_0x02600b74(int_TypeInfo,&SStack_e8);
			in_x3 = 0x0;
			pSVar12 = System_String.Format("thrown at a wall it bounces back off it ({0}/{1} throws)",pIVar11,arg1);
			if (__this_02 != null) {
				bVar8 = iVar4 + -1 <= iVar20;
				goto code_r0x02a25e94;
			}
			goto code_r0x02a25fd8;
		}
		if (uVar5 <= uVar21) goto code_r0x02a25fdc;
		this._flat_5__33 = pSVar29[(int)uVar21];
		pSVar28 = func_0x02600adc(float___TypeInfo,2);
		if (pSVar28 == null) goto code_r0x02a25fd8;
		iVar20 = (int)pSVar28.Length;
		if ((iVar20 == 0) || (pSVar28[0] = 1.0, iVar20 == 1)) goto code_r0x02a25fdc;
		pSVar28[1] = -1.0;
		this.__7__wrap21 = pSVar28;
		func_0x026009b8(&this.__7__wrap21);
		uVar21 = 0;
		this._lane_5__21 = 0;
		code_r0x02a25ddc:
		pSVar28 = this.__7__wrap21;
		if (pSVar28 == null) goto code_r0x02a25fd8;
		uVar5 = (uint)pSVar28.Length;
		if ((int)uVar21 < (int)uVar5) {
			if (uVar5 <= uVar21) goto code_r0x02a25fdc;
			this._deepest_5__20 = pSVar28[(int)uVar21];
			if (this.A != null) {
				rel_00.x = (float)this._wallThrows_5__8 + (float)this._wallThrows_5__8 + 17.0;
				rel_00.y = 1.6;
				rel_00.z = 20.0;
				UVar48 = Wardraft_Dev_ArmsTestKit_World.W(this.A,rel_00);
				pWVar9 = this._me_5__2;
				pWVar31 = this._knife_5__3;
				this._wallThrows_5__8 = this._wallThrows_5__8 + 1;
				fVar38 = this._deepest_5__20;
				bVar8 = this._flat_5__33;
				pWVar34 = this._s_5__4;
				UVar49 = UnityEngine_Vector3.forwardVector;
				if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar18 = Wardraft_Dev_KnifeGroundSelfTest.Throw(pWVar9,pWVar31,UVar48,UVar49,12.0,fVar38,bVar8 != false,pWVar34,in_x4);
				this.__2__current = pSVar18;
				func_0x026009b8(&this.__2__current,pSVar18);
				iVar20 = 5;
				goto code_r0x02a25d74;
			}
			goto code_r0x02a25fd8;
		}
		this.__7__wrap21 = 0x0;
		func_0x026009b8(&this.__7__wrap21,0);
		uVar21 = this.__7__wrap9 + 1;
		this.__7__wrap9 = uVar21;
		goto code_r0x02a25e0c;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeGroundSelfTest_<Body>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class KnifeGroundSelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1188
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KnifeGroundSelfTest <>4__this; // 0x20
	private ArmsTestKit.World <A>5__2; // 0x28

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
		System_Int32_array *everyone;
		Wardraft_Dev_ArmsTestKit_World_o *pWVar2;
		System_Collections_IEnumerator_o *pSVar3;
		Wardraft_Dev_ArmsTestKit_o *pWVar4;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		Wardraft_Dev_KnifeGroundSelfTest_c *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		int iVar8;
		System_Text_StringBuilder_o *pSVar9;
		Wardraft_Dev_KnifeGroundSelfTest_o *__this_00;
		Wardraft_Dev_ArmsTestKit_o **ppWVar10;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o rel;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		int iStack_24;

		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KnifeGroundSelfTest._Running_k__BackingField = true;
			if (__this_00 != null) {
				__this_00.failures = 0;
				pSVar9 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar9,"=== Knife ground self-test ===\n");
				__this_00.report = pSVar9;
				func_0x026009b8(&__this_00.report,pSVar9);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (x == null) break;
					UnityEngine_Behaviour.set_enabled(x,false);
				}
				pWVar4 = func_0x02600c80(Wardraft_Dev_ArmsTestKit_TypeInfo);
				Wardraft_Dev_ArmsTestKit.ctor(pWVar4);
				ppWVar10 = &__this_00.kit;
				*ppWVar10 = pWVar4;
				func_0x026009b8(ppWVar10,pWVar4);
				pWVar4 = *ppWVar10;
				everyone = func_0x02600adc(int___TypeInfo,1);
				if (everyone != null) {
					everyone[0] = 1;
					if (pWVar4 != null) {
						origin.z = 6000.0;
						origin.x = 6000.0;
						origin.y = 300.0;
						pWVar2 = Wardraft_Dev_ArmsTestKit.Make(pWVar4,"A",1,origin,everyone);
						this._A_5__2 = pWVar2;
						func_0x026009b8();
						if (*ppWVar10 != null) {
							size.z = 80.0;
							size.x = 80.0;
							size.y = 0.5;
							Wardraft_Dev_ArmsTestKit.Block(*ppWVar10,"Snow", (UnityEngine_Vector3_o)ZEXT812(0xbe80000000000000),size,4);
							if (*ppWVar10 != null) {
								size_00.z = 40.0;
								size_00.x = 30.0;
								size_00.y = 0.1;
								Wardraft_Dev_ArmsTestKit.Block(*ppWVar10,"Pad", (UnityEngine_Vector3_o)ZEXT812(0x3d4ccccdc1a00000),size_00,1);
								if (*ppWVar10 != null) {
									rel.z = 25.0;
									rel.x = 20.0;
									rel.y = 1.5;
									size_01.z = 0.4;
									size_01.x = 10.0;
									size_01.y = 3.0;
									Wardraft_Dev_ArmsTestKit.Block(*ppWVar10,"Wall",rel,size_01,1);
									if (*ppWVar10 != null) {
										Wardraft_Dev_ArmsTestKit.ConnectAll(*ppWVar10);
										if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar3 = Wardraft_Dev_ArmsTestKit.Frames(3);
										this.__2__current = pSVar3;
										func_0x026009b8(&this.__2__current,pSVar3);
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
				pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar5,0.5);
				this.__2__current = pIVar5;
				func_0x026009b8(&this.__2__current,pIVar5);
				iVar8 = 2;
		code_r0x02a2644c:
				this.__1__state = iVar8;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar3 = Wardraft_Dev_KnifeGroundSelfTest.Body(__this_00,this._A_5__2,in_x2);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				iVar8 = 3;
				goto code_r0x02a2644c;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				pWVar4 = __this_00.kit;
				if (pWVar4 != null) {
					Wardraft_Dev_ArmsTestKit.Cleanup(pWVar4);
					__this_00.kit = 0x0;
					func_0x026009b8(&__this_00.kit,0);
					pSVar9 = __this_00.report;
					pSVar6 = "ALL PASSED";
					if (__this_00.failures != 0) {
						iStack_24 = __this_00.failures;
						pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_24);
						pSVar6 = System_String.Format("{0} FAILED",pIVar5);
					}
					if (pSVar9 != null) {
						System_Text_StringBuilder.AppendLine(pSVar9,pSVar6);
						pSVar9 = __this_00.report;
						if (pSVar9 != null) {
							pSVar6 =  (*(pSVar9.klass.vtable)._3_ToString.methodPtr) (pSVar9,(pSVar9.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_KnifeGroundSelfTest._LastReport_k__BackingField = pSVar6;
							func_0x026009b8(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo.static_fields,pSVar6);
							iVar8 = __this_00.failures;
							if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar7 = Wardraft_Dev_KnifeGroundSelfTest_TypeInfo;
							Wardraft_Dev_KnifeGroundSelfTest._Failures_k__BackingField = iVar8;
							if ((pWVar7._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar7 = Wardraft_Dev_KnifeGroundSelfTest_TypeInfo;
							}
							pSVar6 = pWVar7.static_fields._LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar6);
							if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo);
							}
							Wardraft_Dev_KnifeGroundSelfTest._Running_k__BackingField = false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeGroundSelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class KnifeGroundSelfTest.<Throw>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1189
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkedGrabbable knife; // 0x20
	public ArmsTestKit.Rig r; // 0x28
	public Vector3 from; // 0x30
	public Vector3 dir; // 0x3C
	public bool flat; // 0x48
	public float speed; // 0x4C
	public KnifeSettings s; // 0x50
	public float spinSign; // 0x58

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
		System_Collections_IEnumerator_o *pSVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		Il2CppObject *pIVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_WaitForFixedUpdate_o *__this_00;
		MethodInfo *extraout_x1;
		int iVar6;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Weapons_KnifeSettings_o *pWVar9;
		UnityEngine_Rigidbody_o *pUVar10;
		Wardraft_Interaction_HandGrabber_o *y;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar27;
		UnityEngine_Quaternion_o value_00;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_90;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_78;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (((this.knife == null) || (pWVar7 = this.knife._Grabbable_k__BackingField, pWVar7 == null)) || (this.r == null)) goto code_r0x02a26e60;
			pWVar3 = pWVar7._Holder_k__BackingField;
			y = this.r.right;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,y);
			if (bVar1) {
				if (this.r != null) {
					pWVar3 = this.r.right;
					SStack_90.hasValue = false;
					SStack_90._1_3_ = 0;
					SStack_90.value.grip = 0.0;
					SStack_90.value.trigger = 0.0;
					SStack_90.value.primary = false;
					SStack_90.value.secondary = false;
					SStack_90.value._10_2_ = 0;
					SStack_90.value.stick.x = 0.0;
					SStack_90.value.stick.y = 0.0;
					WStack_78.grip = 0.0;
					WStack_78.trigger = 0.0;
					WStack_78.primary = false;
					WStack_78.secondary = false;
					WStack_78._10_2_ = 0;
					WStack_78.stick.x = 0.0;
					WStack_78.stick.y = 0.0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_90,&WStack_78, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar3 != null) {
						(pWVar3._Simulated_k__BackingField).value.stick = SStack_90.value.stick;
						(pWVar3._Simulated_k__BackingField).value.trigger = SStack_90.value.trigger;
						(pWVar3._Simulated_k__BackingField).value.primary = SStack_90.value.primary;
						(pWVar3._Simulated_k__BackingField).value.secondary = SStack_90.value.secondary;
						*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_90.value._10_2_;
						(pWVar3._Simulated_k__BackingField).hasValue = SStack_90.hasValue;
						*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_90._1_3_;
						(pWVar3._Simulated_k__BackingField).value.grip = SStack_90.value.grip;
						if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = Wardraft_Dev_ArmsTestKit.Frames(2);
						this.__2__current = pSVar2;
						func_0x026009b8(&this.__2__current,pSVar2);
						this.__1__state = 1;
						return true;
					}
				}
				goto code_r0x02a26e60;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((this.knife != null) && (pWVar7 = this.knife._Grabbable_k__BackingField, pWVar7 != null)) && (pUVar10 = pWVar7.body, pUVar10 != null)) {
				UnityEngine_Rigidbody.set_isKinematic(pUVar10,true);
				if (((this.r != null) && (this.knife != null)) && (pWVar3 = this.r.right, pWVar3 != null)) {
					Wardraft_Interaction_HandGrabber.ForceGrab(pWVar3, this.knife._Grabbable_k__BackingField);
					if (this.r != null) {
						pWVar3 = this.r.right;
						if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar2 = Wardraft_Dev_ArmsTestKit.Grip(pWVar3,true,0.0);
						this.__2__current = pSVar2;
						func_0x026009b8(&this.__2__current,pSVar2);
						this.__1__state = 2;
						return true;
					}
				}
			}
			goto code_r0x02a26e60;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			this.__1__state = -1;
			if ((this.r == null) || (pWVar3 = this.r.right, pWVar3 == null)) goto code_r0x02a26e60;
			Wardraft_Interaction_HandGrabber.DropHeld(pWVar3);
			if (this.r == null) goto code_r0x02a26e60;
			pWVar3 = this.r.right;
			SStack_90.hasValue = false;
			SStack_90._1_3_ = 0;
			SStack_90.value.grip = 0.0;
			SStack_90.value.trigger = 0.0;
			SStack_90.value.primary = false;
			SStack_90.value.secondary = false;
			SStack_90.value._10_2_ = 0;
			SStack_90.value.stick.x = 0.0;
			SStack_90.value.stick.y = 0.0;
			WStack_78.grip = 0.0;
			WStack_78.trigger = 0.0;
			WStack_78.primary = false;
			WStack_78.secondary = false;
			WStack_78._10_2_ = 0;
			WStack_78.stick.x = 0.0;
			WStack_78.stick.y = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_90,&WStack_78, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar3 == null) goto code_r0x02a26e60;
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_90.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_90.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_90.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_90.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_90.value._10_2_;
			(pWVar3._Simulated_k__BackingField).hasValue = SStack_90.hasValue;
			*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_90._1_3_;
			(pWVar3._Simulated_k__BackingField).value.grip = SStack_90.value.grip;
			if (this.knife == null) goto code_r0x02a26e60;
			pIVar4 = UnityEngine_Component.GetComponent<object>(this.knife, Method_UnityEngine_Component_GetComponent<Knife>__);
			if ((((this.knife == null) || (pWVar7 = this.knife._Grabbable_k__BackingField, pWVar7 == null)) || (pIVar4 == null)) || (pIVar4[2].monitor == null)) goto code_r0x02a26e60;
			pUVar10 = pWVar7.body;
			UVar25 = UnityEngine_Transform.get_position(pIVar4[2].monitor);
			if (pIVar4[2].klass == null) goto code_r0x02a26e60;
			UVar26 = UnityEngine_Transform.get_position(pIVar4[2].klass);
			fVar20 = UVar25.x - UVar26.x;
			fVar17 = UVar25.y - UVar26.y;
			fVar16 = UVar25.z - UVar26.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = SQRT(fVar16 * fVar16 + fVar20 * fVar20 + fVar17 * fVar17);
			if (fVar13 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar8.zeroVector).x;
				fVar17 = (pUVar8.zeroVector).y;
				fVar16 = (pUVar8.zeroVector).z;
			}
			else {
				fVar20 = fVar20 / fVar13;
				fVar17 = fVar17 / fVar13;
				fVar16 = fVar16 / fVar13;
			}
			UVar25.y = fVar17;
			UVar25.x = fVar20;
			UVar25.z = fVar16;
			UVar27 = UnityEngine_Quaternion.FromToRotation(UVar25,this.dir);
			fVar13 = UVar27.w;
			fVar16 = UVar27.z;
			fVar17 = UVar27.y;
			fVar20 = UVar27.x;
			if ((this.knife == null) || (pUVar5 = UnityEngine_Component.get_transform(this.knife), pUVar5 == null)) goto code_r0x02a26e60;
			UVar27 = UnityEngine_Transform.get_rotation(pUVar5);
			fVar15 = UVar27.w;
			fVar14 = UVar27.z;
			fVar11 = UVar27.y;
			fVar12 = UVar27.x;
			fVar18 = (fVar20 * fVar11 + fVar13 * fVar14 + fVar16 * fVar15) - fVar17 * fVar12;
			fVar21 = (fVar17 * fVar14 + fVar13 * fVar12 + fVar20 * fVar15) - fVar16 * fVar11;
			fVar19 = (fVar16 * fVar12 + fVar13 * fVar11 + fVar17 * fVar15) - fVar20 * fVar14;
			fVar20 = ((fVar13 * fVar15 - fVar20 * fVar12) - fVar17 * fVar11) - fVar16 * fVar14;
			if (this._flat != false) {
				UVar27 = UnityEngine_Quaternion.AngleAxis(90.0,this.dir);
				fVar15 = UVar27.w;
				fVar11 = UVar27.z;
				fVar13 = UVar27.y;
				fVar17 = UVar27.x;
				fVar23 = fVar19 * fVar17;
				fVar16 = fVar21 * fVar17;
				fVar22 = fVar21 * fVar11;
				fVar24 = fVar21 * fVar13;
				fVar12 = fVar19 * fVar13;
				fVar14 = fVar18 * fVar11;
				fVar21 = (fVar18 * fVar13 + fVar21 * fVar15 + fVar20 * fVar17) - fVar19 * fVar11;
				fVar19 = (fVar22 + fVar19 * fVar15 + fVar20 * fVar13) - fVar18 * fVar17;
				fVar18 = (fVar23 + fVar18 * fVar15 + fVar20 * fVar11) - fVar24;
				fVar20 = ((fVar20 * fVar15 - fVar16) - fVar12) - fVar14;
			}
			if (((this.knife == null) || (pUVar5 = UnityEngine_Component.get_transform(this.knife), pUVar5 == null)) || (UVar27.y = fVar19, UVar27.x = fVar21, UVar27.w = fVar20, UVar27.z = fVar18, UnityEngine_Transform.set_rotation(pUVar5,UVar27), pUVar10 == null)) goto code_r0x02a26e60;
			value_00.y = fVar19;
			value_00.x = fVar21;
			value_00.w = fVar20;
			value_00.z = fVar18;
			UnityEngine_Rigidbody.set_rotation(pUVar10,value_00);
			fVar20 = (this.dir).x;
			fVar17 = (this.dir).y;
			fVar16 = (this.dir).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = SQRT(fVar16 * fVar16 + fVar20 * fVar20 + fVar17 * fVar17);
			if (fVar13 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar20 = (pUVar8.zeroVector).x;
				fVar17 = (pUVar8.zeroVector).y;
				fVar16 = (pUVar8.zeroVector).z;
			}
			else {
				fVar20 = fVar20 / fVar13;
				fVar17 = fVar17 / fVar13;
				fVar16 = fVar16 / fVar13;
			}
			fVar13 = this.speed;
			UVar26.x = fVar20 * fVar13;
			UVar26.y = fVar17 * fVar13;
			UVar26.z = fVar16 * fVar13;
			UnityEngine_Rigidbody.set_velocity(pUVar10,UVar26);
			pWVar9 = this.s;
			if (pWVar9 == null) goto code_r0x02a26e60;
			fVar20 = pWVar9.metresPerTurn;
			if (fVar20 <= 0.5) {
				fVar20 = 0.5;
			}
			fVar20 = ((this.speed + this.speed) * 3.1415927) / fVar20;
			fVar17 = pWVar9.maxSpin;
			if (fVar20 <= pWVar9.maxSpin) {
				fVar17 = fVar20;
			}
			if (fVar20 < pWVar9.minSpin) {
				fVar17 = pWVar9.minSpin;
			}
			if ((this.knife == null) || (pUVar5 = UnityEngine_Component.get_transform(this.knife), pUVar5 == null)) goto code_r0x02a26e60;
			UVar25 = UnityEngine_Transform.get_right(pUVar5);
			fVar20 = this.spinSign;
			value.x = fVar20 * fVar17 * UVar25.x;
			value.y = fVar20 * fVar17 * UVar25.y;
			value.z = fVar20 * fVar17 * UVar25.z;
			UnityEngine_Rigidbody.set_angularVelocity(pUVar10,value);
			__this_00 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(__this_00);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			iVar6 = 4;
			goto code_r0x02a26e34;
		case 4:
			this.__1__state = -1;
			return false;
		default:
			return false;
		}
		if ((this.r != null) && (pWVar3 = this.r.right, pWVar3 != null)) {
			pUVar5 = UnityEngine_Component.get_transform(pWVar3);
			UVar25 = this.from;
			if (pUVar5 != null) {
				UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar25,UnityEngine_Quaternion.identityQuaternion);
				pIVar4 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar4,0.3);
				this.__2__current = pIVar4;
				func_0x026009b8(&this.__2__current,pIVar4);
				iVar6 = 3;
		code_r0x02a26e34:
				this.__1__state = iVar6;
				return true;
			}
		}
		code_r0x02a26e60:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KnifeGroundSelfTest_<Throw>d__23_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class KnifeGroundSelfTest : MonoBehaviour // TypeDefIndex: 1190
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private const float MaxSlide = 1.5;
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
		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KnifeGroundSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KnifeGroundSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KnifeGroundSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_KnifeGroundSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KnifeGroundSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KnifeGroundSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KnifeGroundSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KnifeGroundSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_KnifeGroundSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_KnifeGroundSelfTest.Test(this,method);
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
		Wardraft_Dev_KnifeGroundSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KnifeGroundSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_KnifeGroundSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_KnifeGroundSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_KnifeGroundSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(KnifeGroundSelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KnifeGroundSelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(KnifeGroundSelfTest.<Body>d__21))]
	private IEnumerator Body(ArmsTestKit.World A)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KnifeGroundSelfTest_<Body>d__21_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_KnifeGroundSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = A;
		func_0x026009b8(&__this_00[1].monitor,A);
		return __this_00;
	}

	private static float LowestPoint(NetworkedGrabbable knife)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		float fVar4;
		UnityEngine_Collider_o *this;
		uint uVar5;
		UnityEngine_Bounds_o UStack_48;

		if ((knife != null) && (pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(knife,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if ((int)uVar1 < 1) {
				fVar4 = 99.0;
			}
			else {
				uVar5 = 0;
				fVar4 = 99.0;
				do {
					this = pSVar3[(int)uVar5];
					if (this == null) goto LAB_02a23fa0;
					bVar2 = UnityEngine_Collider.get_enabled(this);
					if ((bVar2) && (bVar2 = UnityEngine_Collider.get_isTrigger(this), !bVar2)) {
						UnityEngine_Collider.get_bounds(&UStack_48,this);
						if (UStack_48.m_Center.y - UStack_48.m_Extents.y <= fVar4) {
							fVar4 = UStack_48.m_Center.y - UStack_48.m_Extents.y;
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			return fVar4;
		}
		LAB_02a23fa0:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(KnifeGroundSelfTest.<Throw>d__23))]
	private static IEnumerator Throw(ArmsTestKit.Rig r, NetworkedGrabbable knife, Vector3 from, Vector3 dir, float speed, float spinSign, bool flat, KnifeSettings s)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_KnifeGroundSelfTest_<Throw>d__23_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Dev_ArmsTestKit_Rig_o **)&this[1].field_0x10 = r;
		func_0x026009b8(&this[1].field_0x10,r);
		this[1].monitor = knife;
		func_0x026009b8(&this[1].monitor,knife);
		*(float *)&this[2].klass = from.x;
		*(float *)((long)&this[2].klass + 4) = from.y;
		*(float *)&this[2].monitor = from.z;
		*(float *)((long)&this[2].monitor + 4) = dir.x;
		*(float *)&this[2].field_0x10 = dir.y;
		*(float *)&this[2].field_0x14 = dir.z;
		*(float *)((long)&this[3].klass + 4) = speed;
		*(float *)&this[3].field_0x10 = spinSign;
		*(bool *)&this[3].klass = _flat;
		this[3].monitor = s;
		func_0x026009b8(&this[3].monitor,s);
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
		Wardraft_Dev_KnifeGroundSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_KnifeGroundSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_KnifeGroundSelfTest_TypeInfo.static_fields;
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

