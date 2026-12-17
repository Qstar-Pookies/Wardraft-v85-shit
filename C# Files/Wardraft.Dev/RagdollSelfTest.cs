// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct RagdollSelfTest.<>c__DisplayClass17_0 // TypeDefIndex: 1396
{
	// Fields
	public Transform root; // 0x0
	public Vector3 origin; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class RagdollSelfTest.<CleanFallChecks>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1397
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PlayerCombatState state; // 0x20
	public Vector3 shot; // 0x28
	public RagdollSelfTest <>4__this; // 0x38
	public string label; // 0x40
	public PlayerModelRig rig; // 0x48
	public float watch; // 0x50
	public float floorTop; // 0x54
	private CorpseView <corpse>5__2; // 0x58
	private float <scale>5__3; // 0x60
	private ArmIK[] <arms>5__4; // 0x68
	private Coroutine <watchRoutine>5__5; // 0x70
	private float <maxStretch>5__6; // 0x78
	private float <maxBend>5__7; // 0x7C
	private float <lowest>5__8; // 0x80
	private string <stretchInfo>5__9; // 0x88
	private int <startFrame>5__10; // 0x90
	private Dictionary<Collider, int> <deepSteps>5__11; // 0x98
	private int <longestDeep>5__12; // 0xA0
	private float <end>5__13; // 0xA4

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
		System_String_o **ppSVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Rigidbody_o *pUVar6;
		long lVar7;
		Il2CppObject *pIVar8;
		System_Object_array *pSVar9;
		System_Collections_IEnumerator_o *routine;
		UnityEngine_Coroutine_o *pUVar10;
		System_Collections_Generic_Dictionary_Collider__int__o *__this_02;
		Il2CppObject *arg2;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		System_String_o *pSVar12;
		MethodInfo *pMVar13;
		char cVar14;
		Wardraft_Dev_RagdollSelfTest_o *__this_03;
		Wardraft_Combat_PlayerCombatState_o *__this_04;
		Wardraft_Combat_CorpseView_o **ppWVar15;
		UnityEngine_Collider_o *__this_05;
		System_String_o *pSVar16;
		Wardraft_Combat_CorpseView_o *x;
		Wardraft_Player_ArmIK_o *pWVar17;
		Wardraft_Player_ArmIK_array *pWVar18;
		uint uVar19;
		float fVar20;
		float fVar21;
		double dVar22;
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
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Bounds_o UStack_c8;
		int iStack_b0;
		float fStack_ac;
		float fStack_a8;
		int iStack_a4;

		iStack_a4 = 0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			__this_04 = this.state;
			if (__this_04 == null) goto code_r0x02ae1ac4;
			UVar34.y = -(this.shot).y;
			UVar34.z = -(this.shot).z;
			UVar34.x = -(this.shot).x;
			pMVar13 = 0x0;
			Wardraft_Combat_PlayerCombatState.ApplyDamaged(__this_04,0,5,0,1,UnityEngine_Vector3.zeroVector,UVar34,true,this.shot,0,(UnityEngine_Vector3_o)ZEXT812(0),0);
			if (this.state == null) goto code_r0x02ae1ac4;
			ppWVar15 = &this._corpse_5__2;
			*ppWVar15 = this.state.corpse;
			func_0x026009b8(ppWVar15);
			x = *ppWVar15;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (bVar3) {
				pSVar16 = System_String.Concat(this.label,": no ragdoll");
				if (__this_03 != null) {
					bVar3 = false;
					goto code_r0x02ae1a8c;
				}
				goto code_r0x02ae1ac4;
			}
			if (*ppWVar15 == null) goto code_r0x02ae1ac4;
			iVar4 = Wardraft_Combat_CorpseView.get_SkippedPairCount(*ppWVar15);
			if (this._corpse_5__2 == null) goto code_r0x02ae1ac4;
			pSVar16 = this.label;
			UStack_c8.m_Center.x = (float)Wardraft_Combat_CorpseView.get_SkippedPairCount(this._corpse_5__2);
			pIVar8 = func_0x02600b74(int_TypeInfo,&UStack_c8);
			pMVar13 = 0x0;
			pSVar16 = System_String.Format("{0}: starts with no part inside another (every non-joined pair collides from the first step; {1} pairs had to be skipped)",pSVar16,pIVar8);
			if (__this_03 == null) goto code_r0x02ae1ac4;
			Wardraft_Dev_RagdollSelfTest.Check(__this_03,iVar4 == 0,pSVar16,pMVar13);
			if ((this.rig == null) || (pUVar5 = UnityEngine_Component.get_transform(this.rig), pUVar5 == null)) goto code_r0x02ae1ac4;
			UVar34 = UnityEngine_Transform.get_lossyScale(pUVar5);
			this._scale_5__3 = UVar34.x;
			pWVar18 =  func_0x02600adc(UVar34.x,UVar34.y,UVar34.z,Wardraft_Player_ArmIK___TypeInfo,2);
			if ((this.rig == null) || (pWVar18 == null)) goto code_r0x02ae1ac4;
			pWVar17 = this.rig.leftArm;
			if ((pWVar17 != null) && (lVar7 = func_0x02600b70(pWVar17,(((pWVar18.obj).klass)._1).element_class), lVar7 == 0)) {
		code_r0x02ae1acc:
				uVar11 = func_0x02600cac();
				FUN_02600b5c(uVar11,0);
			}
			if ((int)pWVar18.Length == 0) {
		code_r0x02ae1ac8:
				ThrowIndexOutOfRangeException();
			}
			pWVar18[0] = pWVar17;
			func_0x026009b8(pWVar18.m_Items,pWVar17);
			if (this.rig == null) goto code_r0x02ae1ac4;
			pWVar17 = this.rig.rightArm;
			if ((pWVar17 != null) && (lVar7 = func_0x02600b70(pWVar17,(((pWVar18.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02ae1acc;
			if ((uint)pWVar18.Length < 2) goto code_r0x02ae1ac8;
			pWVar18[1] = pWVar17;
			func_0x026009b8(pWVar18.m_Items + 1,pWVar17);
			this._arms_5__4 = pWVar18;
			func_0x026009b8(&this._arms_5__4,pWVar18);
			routine = Wardraft_Dev_RagdollSelfTest.LimitWatch(__this_03,this._corpse_5__2,this.watch,this.label,pMVar13);
			pUVar10 = UnityEngine_MonoBehaviour.StartCoroutine(__this_03,routine);
			this._watchRoutine_5__5 = pUVar10;
			func_0x026009b8();
			this._maxStretch_5__6 = 0.0;
			this._maxBend_5__7 = 0.0;
			this._lowest_5__8 = 3.4028235e+38;
			this._stretchInfo_5__9 = "";
			func_0x026009b8();
			iVar4 = UnityEngine_Time.get_frameCount();
			this._startFrame_5__10 = iVar4;
			__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<Collider,_int>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_int>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<Collider,_int>__ctor__);
			this._deepSteps_5__11 = __this_02;
			func_0x026009b8(&this._deepSteps_5__11,__this_02);
			this._longestDeep_5__12 = 0;
			fVar29 = UnityEngine_Time.get_time();
			this._end_5__13 = fVar29 + this.watch;
			break;
		case 1:
			pWVar18 = this._arms_5__4;
			this.__1__state = -1;
			if (pWVar18 == null) goto code_r0x02ae1ac4;
			uVar2 = (uint)pWVar18.Length;
			if (0 < (int)uVar2) {
				uVar19 = 0;
				do {
					if (uVar2 <= uVar19) goto code_r0x02ae1ac8;
					pWVar17 = pWVar18[(int)uVar19];
					if ((pWVar17 == null) || (this._corpse_5__2 == null)) goto code_r0x02ae1ac4;
					pUVar5 = Wardraft_Combat_CorpseView.MapBone(this._corpse_5__2,pWVar17.upperArm);
					if (this._corpse_5__2 == null) goto code_r0x02ae1ac4;
					__this_00 = Wardraft_Combat_CorpseView.MapBone(this._corpse_5__2,pWVar17.foreArm);
					if (this._corpse_5__2 == null) goto code_r0x02ae1ac4;
					__this_01 = Wardraft_Combat_CorpseView.MapBone(this._corpse_5__2,pWVar17.hand);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (!bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
						if (!bVar3) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
							if (!bVar3) {
								if ((pUVar5 == null) || (pUVar6 =  UnityEngine_Component.GetComponent<object>(pUVar5,  Method_UnityEngine_Component_GetComponent<Rigidbody>__), pUVar6 == null)) goto code_r0x02ae1ac4;
								UVar34 = UnityEngine_Rigidbody.get_position(pUVar6);
								if ((__this_00 == null) || (pUVar6 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<Rigidbody>__), pUVar6 == null)) goto code_r0x02ae1ac4;
								UVar35 = UnityEngine_Rigidbody.get_position(pUVar6);
								if ((__this_01 == null) || (pUVar6 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<Rigidbody>__), pUVar6 == null)) goto code_r0x02ae1ac4;
								UVar36 = UnityEngine_Rigidbody.get_position(pUVar6);
								if (((System_Math_TypeInfo._2).cctor_finished == 0) && (func_0x02600b6c(), cRam0000000005e09132 == '\0')) {
									func_0x02600a0c(&System_Math_TypeInfo);
									cRam0000000005e09132 = '\x01';
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar23 = (pWVar17.foreBindLocalPos).x;
								fVar29 = (pWVar17.foreBindLocalPos).y;
								fVar30 = (pWVar17.foreBindLocalPos).z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									cVar14 = cRam0000000005e0912f;
								}
								else {
									cVar14 = '\x01';
								}
								fVar31 = this._scale_5__3;
								fVar32 = (pWVar17.handBindLocalPos).x;
								fVar33 = (pWVar17.handBindLocalPos).y;
								fVar20 = (pWVar17.handBindLocalPos).z;
								if (cVar14 == '\0') {
									func_0x02600a0c(&System_Math_TypeInfo);
									cRam0000000005e0912f = '\x01';
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar21 = UVar34.x - UVar35.x;
								fVar24 = UVar34.y - UVar35.y;
								fVar26 = UVar35.x - UVar36.x;
								fVar27 = UVar35.y - UVar36.y;
								fVar25 = UVar34.z - UVar35.z;
								fVar28 = UVar35.z - UVar36.z;
								fVar23 = SQRT(fVar25 * fVar25 + fVar21 * fVar21 + fVar24 * fVar24) / (SQRT(fVar23 * fVar23 + fVar29 * fVar29 + fVar30 * fVar30) * fVar31) + -1.0;
								fVar30 = SQRT(fVar28 * fVar28 + fVar26 * fVar26 + fVar27 * fVar27) / (SQRT(fVar32 * fVar32 + fVar33 * fVar33 + fVar20 * fVar20) * this._scale_5__3) + -1.0;
								fVar20 = ABS(fVar23);
								fVar31 = ABS(fVar30);
								fVar29 = fVar20;
								if (fVar20 <= fVar31) {
									fVar29 = fVar31;
								}
								if (this._maxStretch_5__6 < fVar29) {
									this._maxStretch_5__6 = fVar29;
									pSVar9 = func_0x02600adc(object___TypeInfo,5);
									pSVar16 = "{0} arm {1:P1} / {2:P1} at {3:F2} s, frame {4}";
									ppSVar1 = &"fore";
									if (fVar31 <= fVar20) {
										ppSVar1 = &"upper";
									}
									if (pSVar9 == null) goto code_r0x02ae1ac4;
									pSVar12 = *ppSVar1;
									if ((pSVar12 != null) && (lVar7 = func_0x02600b70(pSVar12,(((pSVar9.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02ae1acc;
									if ((int)pSVar9.Length == 0) goto code_r0x02ae1ac8;
									pSVar9[0] = pSVar12;
									func_0x026009b8(pSVar9.m_Items,pSVar12);
									UStack_c8.m_Center.x = fVar23;
									pIVar8 = func_0x02600b74(float_TypeInfo,&UStack_c8);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02ae1acc;
									if ((uint)pSVar9.Length < 2) goto code_r0x02ae1ac8;
									pSVar9[1] = pIVar8;
									func_0x026009b8(pSVar9.m_Items + 1,pIVar8);
									fStack_a8 = fVar30;
									pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a8);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02ae1acc;
									if ((uint)pSVar9.Length < 3) goto code_r0x02ae1ac8;
									pSVar9[2] = pIVar8;
									func_0x026009b8(pSVar9.m_Items + 2,pIVar8);
									fVar30 = this.watch;
									fVar23 = this._end_5__13;
									fVar29 = UnityEngine_Time.get_time();
									fStack_ac = fVar30 - (fVar23 - fVar29);
									pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_ac);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02ae1acc;
									if ((uint)pSVar9.Length < 4) goto code_r0x02ae1ac8;
									pSVar9[3] = pIVar8;
									func_0x026009b8(pSVar9.m_Items + 3,pIVar8);
									iStack_b0 = UnityEngine_Time.get_frameCount();
									iStack_b0 = iStack_b0 - this._startFrame_5__10;
									pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_b0);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar9.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02ae1acc;
									if ((uint)pSVar9.Length < 5) goto code_r0x02ae1ac8;
									pSVar9[4] = pIVar8;
									func_0x026009b8(pSVar9.m_Items + 4,pIVar8);
									pSVar16 = System_String.Format(pSVar16,pSVar9);
									this._stretchInfo_5__9 = pSVar16;
									func_0x026009b8();
								}
								fVar29 = this._maxBend_5__7;
								UVar34 = UnityEngine_Transform.get_position(__this_00);
								UVar35 = UnityEngine_Transform.get_position(pUVar5);
								UVar36 = UnityEngine_Transform.get_position(__this_01);
								UVar37 = UnityEngine_Transform.get_position(__this_00);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar33 = UVar36.x - UVar37.x;
								fVar21 = UVar36.y - UVar37.y;
								fVar31 = UVar34.x - UVar35.x;
								fVar20 = UVar36.z - UVar37.z;
								fVar32 = UVar34.y - UVar35.y;
								fVar30 = UVar34.z - UVar35.z;
								fVar23 = SQRT((fVar30 * fVar30 + fVar31 * fVar31 + fVar32 * fVar32) * (fVar20 * fVar20 + fVar33 * fVar33 + fVar21 * fVar21));
								fVar24 = 0.0;
								if (1e-15 <= fVar23) {
									fVar23 = (fVar30 * fVar20 + fVar31 * fVar33 + fVar32 * fVar21) / fVar23;
									if (fVar23 < -1.0) {
										fVar23 = -1.0;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									dVar22 = (double)FUN_05699c10((double)fVar23);
									fVar24 = (float)dVar22 * 57.29578;
								}
								if (fVar29 <= fVar24) {
									fVar29 = fVar24;
								}
								this._maxBend_5__7 = fVar29;
							}
						}
					}
					uVar2 = (uint)pWVar18.Length;
					uVar19 = uVar19 + 1;
				} while ((int)uVar19 < (int)uVar2);
			}
			if ((this._corpse_5__2 == null) || (pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(this._corpse_5__2,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar9 == null)) goto code_r0x02ae1ac4;
			uVar2 = (uint)pSVar9.Length;
			if (0 < (int)uVar2) {
				uVar19 = 0;
				do {
					if (uVar2 <= uVar19) goto code_r0x02ae1ac8;
					__this_05 = pSVar9[(int)uVar19];
					if (__this_05 == null) goto code_r0x02ae1ac4;
					fVar29 = this._lowest_5__8;
					UnityEngine_Collider.get_bounds(&UStack_c8,__this_05);
					if (UStack_c8.m_Center.y - UStack_c8.m_Extents.y <= fVar29) {
						fVar29 = UStack_c8.m_Center.y - UStack_c8.m_Extents.y;
					}
					this._lowest_5__8 = fVar29;
					if (this._deepSteps_5__11 == null) goto code_r0x02ae1ac4;
					System_Collections_Generic_Dictionary<object,_int>.TryGetValue(this._deepSteps_5__11, __this_05,&iStack_a4,  Method_System_Collections_Generic_Dictionary<Collider,_int>_TryGetValue__);
					UnityEngine_Collider.get_bounds(&UStack_c8,__this_05);
					iVar4 = 0;
					if (UStack_c8.m_Center.y - UStack_c8.m_Extents.y < this.floorTop + -0.02) {
						iVar4 = iStack_a4 + 1;
					}
					iStack_a4 = iVar4;
					if (this._deepSteps_5__11 == null) goto code_r0x02ae1ac4;
					System_Collections_Generic_Dictionary<object,_int>.set_Item(this._deepSteps_5__11, __this_05,iVar4,  Method_System_Collections_Generic_Dictionary<Collider,_int>_set_Item__);
					uVar19 = uVar19 + 1;
					iVar4 = this._longestDeep_5__12;
					if (this._longestDeep_5__12 <= iStack_a4) {
						iVar4 = iStack_a4;
					}
					this._longestDeep_5__12 = iVar4;
					uVar2 = (uint)pSVar9.Length;
				} while ((int)uVar19 < (int)uVar2);
			}
			break;
		case 2:
			this.__1__state = -1;
			fVar29 = this._maxStretch_5__6;
			pSVar16 = this.label;
			UStack_c8.m_Center.x = fVar29 * 100.0;
			pIVar8 = func_0x02600b74(float_TypeInfo,&UStack_c8);
			pSVar12 = this._stretchInfo_5__9;
			pSVar16 = System_String.Format("{0}: arms keep their normal length the whole fall (max stretch {1:F1}%: {2})",pSVar16,pIVar8, pSVar12);
			if (__this_03 == null) goto code_r0x02ae1ac4;
			Wardraft_Dev_RagdollSelfTest.Check(__this_03,fVar29 < 0.03,pSVar16,pSVar12);
			fVar29 = this._maxBend_5__7;
			pSVar16 = this.label;
			fStack_a8 = fVar29;
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			pMVar13 = 0x0;
			pSVar16 = System_String.Format("{0}: elbows stay in their real range (max bend {1:F0}°)",pSVar16,pIVar8);
			Wardraft_Dev_RagdollSelfTest.Check(__this_03,fVar29 < 155.0,pSVar16,pMVar13);
			if (this._lowest_5__8 <= this.floorTop + -0.02) {
				bVar3 = false;
			}
			else {
				bVar3 = this._longestDeep_5__12 == 0;
			}
			pSVar16 = this.label;
			UStack_c8.m_Center.x = (this._lowest_5__8 - this.floorTop) * 100.0;
			pIVar8 = func_0x02600b74(float_TypeInfo,&UStack_c8);
			fStack_a8 = (float)this._longestDeep_5__12;
			arg2 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			pSVar16 = System_String.Format("{0}: no part goes into the floor during the fall (deepest {1:F1} cm on impact, more than 2 cm deep for at most {2} physics steps)",pSVar16,pIVar8,arg2);
			Wardraft_Dev_RagdollSelfTest.Check(__this_03,bVar3,pSVar16,arg2);
			fVar29 = 4.1 - this.watch;
			if (fVar29 <= 0.0) {
				fVar29 = 0.0;
			}
			pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar8,fVar29);
			this.__2__current = pIVar8;
			func_0x026009b8(&this.__2__current,pIVar8);
			iVar4 = 3;
			goto code_r0x02ae1a14;
		case 3:
			this.__1__state = -1;
			if (this._corpse_5__2 != null) {
				bVar3 = this._corpse_5__2.frozen;
				pSVar16 = this.label;
				UStack_c8.m_Center.x = 4.0;
				pIVar8 = func_0x02600b74(float_TypeInfo,&UStack_c8);
				pMVar13 = 0x0;
				pSVar16 = System_String.Format("{0}: settled and asleep within {1:F0} s",pSVar16,pIVar8);
				if (__this_03 != null) {
					Wardraft_Dev_RagdollSelfTest.Check(__this_03,bVar3 != false,pSVar16,pMVar13);
					if ((this._corpse_5__2 != null) && (pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(this._corpse_5__2,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar9 != null)) {
						uVar2 = (uint)pSVar9.Length;
						if ((int)uVar2 < 1) {
							fVar29 = 3.4028235e+38;
						}
						else {
							uVar19 = 0;
							fVar29 = 3.4028235e+38;
							do {
								if (uVar2 <= uVar19) goto code_r0x02ae1ac8;
								if (pSVar9[(int)uVar19] == null) goto code_r0x02ae1ac4;
								UnityEngine_Collider.get_bounds(&UStack_c8,pSVar9[(int)uVar19]);
								uVar2 = (uint)pSVar9.Length;
								uVar19 = uVar19 + 1;
								if (UStack_c8.m_Center.y - UStack_c8.m_Extents.y <= fVar29) {
									fVar29 = UStack_c8.m_Center.y - UStack_c8.m_Extents.y;
								}
							} while ((int)uVar19 < (int)uVar2);
						}
						fVar30 = this.floorTop;
						pSVar16 = this.label;
						UStack_c8.m_Center.x = (fVar29 - fVar30) * 100.0;
						pIVar8 = func_0x02600b74(float_TypeInfo,&UStack_c8);
						pMVar13 = 0x0;
						pSVar16 = System_String.Format("{0}: at rest every part lies on the floor, not in it (lowest {1:F1} cm)",pSVar16,pIVar8);
						bVar3 = fVar30 + -0.012 < fVar29;
		code_r0x02ae1a8c:
						Wardraft_Dev_RagdollSelfTest.Check(__this_03,bVar3,pSVar16,pMVar13);
						return false;
					}
				}
			}
		code_r0x02ae1ac4:
			ThrowNullReferenceException();
		}
		fVar29 = UnityEngine_Time.get_time();
		if (fVar29 < this._end_5__13) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		this.__2__current = this._watchRoutine_5__5;
		func_0x026009b8(&this.__2__current);
		iVar4 = 2;
		code_r0x02ae1a14:
		this.__1__state = iVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RagdollSelfTest_<CleanFallChecks>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class RagdollSelfTest.<LimitWatch>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1398
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public CorpseView corpse; // 0x28
	public RagdollSelfTest <>4__this; // 0x30
	public string label; // 0x38
	private float <maxEx>5__2; // 0x40
	private float <maxPen>5__3; // 0x44
	private float <minBend>5__4; // 0x48
	private float <maxBend>5__5; // 0x4C
	private string <worstJoint>5__6; // 0x50
	private string <worstPair>5__7; // 0x58
	private float <end>5__8; // 0x60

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
		float fVar1;
		System_Object_array *args;
		long lVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *arg2;
		undefined8 uVar4;
		int iVar5;
		ulong uVar6;
		Wardraft_Dev_RagdollSelfTest_o *__this_00;
		bool ok;
		ulong uVar7;
		System_String_o *pSVar8;
		float fVar9;
		float fVar10;
		float fStack_5c;
		float fStack_58;
		float fStack_54;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;

		pSStack_50 = 0x0;
		pSStack_48 = 0x0;
		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (this.corpse == null) goto LAB_02ae200c;
			fVar9 = Wardraft_Combat_CorpseView.MaxLimitExcess(this.corpse,&pSStack_48);
			if (this._maxEx_5__2 < fVar9) {
				this._maxEx_5__2 = fVar9;
				this._worstJoint_5__6 = pSStack_48;
				func_0x026009b8();
			}
			if (this.corpse == null) goto LAB_02ae200c;
			fVar9 = Wardraft_Combat_CorpseView.MaxSelfPenetration(this.corpse,&pSStack_50);
			if (this._maxPen_5__3 < fVar9) {
				this._maxPen_5__3 = fVar9;
				this._worstPair_5__7 = pSStack_50;
				func_0x026009b8();
			}
			lVar2 = func_0x02600adc(bool___TypeInfo,2);
			if (lVar2 == 0) goto LAB_02ae200c;
			iVar5 = (int)*(ulong *)(lVar2 + 0x18);
			if (iVar5 == 0) goto LAB_02ae2010;
			*(undefined1 *)(lVar2 + 0x20) = 1;
			if (0 < iVar5) {
				uVar7 = 0;
				uVar6 = *(ulong *)(lVar2 + 0x18) & 0xffffffff;
				do {
					if (uVar6 <= uVar7) goto LAB_02ae2010;
					if (this.corpse == null) goto LAB_02ae200c;
					fVar10 = Wardraft_Combat_CorpseView.ElbowBend(this.corpse,*(bool *)(lVar2 + 0x20 + uVar7));
					uVar7 = uVar7 + 1;
					fVar9 = this._minBend_5__4;
					if (fVar10 <= this._minBend_5__4) {
						fVar9 = fVar10;
					}
					fVar1 = this._maxBend_5__5;
					if (this._maxBend_5__5 <= fVar10) {
						fVar1 = fVar10;
					}
					this._minBend_5__4 = fVar9;
					this._maxBend_5__5 = fVar1;
					uVar6 = (ulong)*(uint *)(lVar2 + 0x18);
				} while ((long)uVar7 < (long)(int)*(uint *)(lVar2 + 0x18));
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			this._minBend_5__4 = 999.0;
			this._maxBend_5__5 = -999.0;
			this._maxEx_5__2 = 0.0;
			this._maxPen_5__3 = 0.0;
			this._worstJoint_5__6 = "";
			func_0x026009b8();
			this._worstPair_5__7 = "";
			func_0x026009b8(&this._worstPair_5__7);
			fVar9 = UnityEngine_Time.get_time();
			this._end_5__8 = fVar9 + this.seconds;
		}
		fVar9 = UnityEngine_Time.get_time();
		if (fVar9 < this._end_5__8) {
			if (this.corpse == null) goto LAB_02ae200c;
			if (this.corpse.active != false) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		fVar9 = this._maxEx_5__2;
		args = func_0x02600adc(object___TypeInfo,4);
		if (args == null) goto LAB_02ae200c;
		pSVar8 = this.label;
		if ((pSVar8 != null) && (lVar2 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02ae2014:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar8;
			func_0x026009b8(args.m_Items,pSVar8);
			fStack_54 = this._maxEx_5__2;
			pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_54);
			if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02ae2014;
			if (1 < (uint)args.Length) {
				args[1] = pIVar3;
				func_0x026009b8(args.m_Items + 1,pIVar3);
				pSVar8 = this._worstJoint_5__6;
				if ((pSVar8 != null) && (lVar2 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02ae2014;
				if (2 < (uint)args.Length) {
					args[2] = pSVar8;
					func_0x026009b8(args.m_Items + 2,pSVar8);
					if (this.corpse != null) {
						fStack_58 = (float)this.corpse.projections;
						pIVar3 = func_0x02600b74(int_TypeInfo,&fStack_58);
						if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02ae2014;
						if ((uint)args.Length < 4) goto LAB_02ae2010;
						args[3] = pIVar3;
						func_0x026009b8(args.m_Items + 3,pIVar3);
						pSVar8 = System_String.Format("{0}: joints never outside their real limits (worst {1:F1}° {2}; {3} overshoots put back)",args);
						if (__this_00 != null) {
							Wardraft_Dev_RagdollSelfTest.Check(__this_00,fVar9 <= 1.5,pSVar8);
							fVar9 = this._maxPen_5__3;
							pSVar8 = this.label;
							fStack_5c = fVar9 * 100.0;
							pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_5c);
							pSVar8 = System_String.Format("{0}: the body never goes through itself (deepest overlap {1:F1} cm {2})",pSVar8,pIVar3, this._worstPair_5__7);
							Wardraft_Dev_RagdollSelfTest.Check(__this_00,fVar9 < 0.015,pSVar8);
							fStack_54 = this._minBend_5__4;
							if (fStack_54 <= -2.0) {
								ok = false;
							}
							else {
								ok = this._maxBend_5__5 < 147.0;
							}
							pSVar8 = this.label;
							pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_54);
							fStack_58 = this._maxBend_5__5;
							arg2 = func_0x02600b74(float_TypeInfo,&fStack_58);
							pSVar8 = System_String.Format("{0}: elbows bend only the real way ({1:F0}° .. {2:F0}°, never backwards)",pSVar8,pIVar3,arg2);
							Wardraft_Dev_RagdollSelfTest.Check(__this_00,ok,pSVar8);
							return false;
						}
					}
		LAB_02ae200c:
					ThrowNullReferenceException();
				}
			}
		}
		LAB_02ae2010:
		ThrowIndexOutOfRangeException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RagdollSelfTest_<LimitWatch>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class RagdollSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1399
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public RagdollSelfTest <>4__this; // 0x20
	private Vector3 <origin>5__2; // 0x28
	private Transform <root>5__3; // 0x38
	private GameObject <go>5__4; // 0x40
	private PlayerCombatState <state>5__5; // 0x48
	private PlayerModelRig <rig>5__6; // 0x50
	private PlayerHitboxes <hb>5__7; // 0x58
	private Vector3 <torsoStart>5__8; // 0x60
	private Vector3 <handStartLocal>5__9; // 0x6C
	private CorpseView <corpse>5__10; // 0x78
	private Dictionary<Transform, Quaternion> <still>5__11; // 0x80
	private Rigidbody <torso>5__12; // 0x88
	private Vector3 <restPos>5__13; // 0x90
	private float <restMove>5__14; // 0x9C
	private Vector3 <liveTorsoAgain>5__15; // 0xA0
	private float <againMs>5__16; // 0xAC
	private float <startJump>5__17; // 0xB0
	private float <floorTop>5__18; // 0xB4
	private GameObject <wall>5__19; // 0xB8
	private float <liveCurl>5__20; // 0xC0
	private Vector3 <runStart>5__21; // 0xC4
	private CorpseView <hc>5__22; // 0xD0
	private float <headSpeed>5__23; // 0xD8
	private float <torsoSpeed>5__24; // 0xDC
	private GameObject <go2>5__25; // 0xE0
	private PlayerCombatState <state2>5__26; // 0xE8
	private float <tEnd>5__27; // 0xF0
	private int <f>5__28; // 0xF4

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
		UnityEngine_Vector3_o shotDirection;
		undefined1 auVar1 [16];
		undefined1 auVar2 [16];
		undefined1 auVar3 [16];
		undefined1 auVar4 [16];
		undefined1 auVar5 [16];
		undefined1 auVar6 [16];
		undefined1 auVar7 [16];
		undefined1 auVar8 [16];
		undefined1 auVar9 [16];
		undefined1 auVar10 [16];
		undefined1 auVar11 [16];
		undefined1 auVar12 [16];
		undefined1 auVar13 [16];
		undefined1 auVar14 [16];
		undefined1 auVar15 [16];
		undefined1 auVar16 [16];
		undefined1 auVar17 [16];
		undefined1 auVar18 [16];
		undefined1 auVar19 [16];
		undefined1 auVar20 [16];
		undefined1 auVar21 [16];
		undefined1 auVar22 [16];
		undefined1 auVar23 [16];
		bool bVar24;
		int iVar26;
		uint uVar27;
		bool bVar25;
		UnityEngine_Transform_o *__this_00;
		System_Object_array *pSVar28;
		UnityEngine_WaitForFixedUpdate_o *pUVar29;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar30;
		UnityEngine_Rigidbody_o *pUVar31;
		UnityEngine_GameObject_o *pUVar32;
		Wardraft_Combat_CorpseView_o *pWVar33;
		Il2CppObject *pIVar34;
		System_Collections_IEnumerator_o *pSVar35;
		Il2CppObject *pIVar36;
		System_String_o *pSVar37;
		Wardraft_Dev_RagdollSelfTest_c *pWVar38;
		Wardraft_Combat_CombatSettings_o *pWVar39;
		System_String_o *pSVar40;
		System_Object_array *pSVar41;
		long lVar42;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		uint uVar43;
		Wardraft_Player_PlayerModelRig_o *pWVar44;
		UnityEngine_Vector3_StaticFields *pUVar45;
		ulong uVar46;
		long lVar47;
		Wardraft_Player_ArmIK_o *pWVar48;
		float *pfVar49;
		System_Text_StringBuilder_o *pSVar50;
		UnityEngine_GameObject_o **ppUVar51;
		UnityEngine_Transform_o *pUVar52;
		ulong uVar53;
		UnityEngine_Transform_o **ppUVar54;
		Wardraft_Combat_PlayerHitboxes_o **ppWVar55;
		UnityEngine_Rigidbody_o **ppUVar56;
		UnityEngine_Object_o *pUVar57;
		System_Collections_Generic_Dictionary_Transform__Quaternion__o *pSVar58;
		Wardraft_Combat_PlayerCombatState_o *pWVar59;
		Wardraft_Combat_CorpseView_o *y;
		Wardraft_Player_FingerCurl_o *pWVar60;
		UnityEngine_Object_o *pUVar61;
		uint uVar62;
		Wardraft_Combat_CorpseView_o **ppWVar63;
		Wardraft_Dev_RagdollSelfTest_o *__this_01;
		UnityEngine_Object_o *x;
		float fVar64;
		float fVar65;
		undefined4 uVar66;
		double dVar67;
		float fVar68;
		undefined8 in_d1;
		ulong uVar69;
		undefined4 uVar71;
		undefined8 uVar70;
		float fVar72;
		float fVar73;
		undefined8 in_d2;
		ulong uVar74;
		undefined4 uVar75;
		float fVar76;
		float fVar77;
		float fVar78;
		float fVar79;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar80;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Vector3_o value_05;
		UnityEngine_Vector3_o value_06;
		UnityEngine_Vector3_o value_07;
		UnityEngine_Vector3_o value_08;
		UnityEngine_Vector3_o UVar81;
		UnityEngine_Vector3_o UVar82;
		UnityEngine_Vector3_o value_09;
		UnityEngine_Vector3_o value_10;
		UnityEngine_Vector3_o value_11;
		UnityEngine_Quaternion_o UVar83;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		undefined1 auVar84 [16];
		bool bStack_dc;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		undefined1 auStack_c0 [16];
		System_String_o *pSStack_b0;
		System_String_o *pSStack_a8;

		uVar75 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar71 = (undefined4)((ulong)in_d1 >> 0x20);
		pSStack_b0 = 0x0;
		pSStack_a8 = 0x0;
		auStack_c0._0_8_ = 0;
		auStack_c0._8_8_ = 0;
		if (0x17 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			Wardraft_Dev_RagdollSelfTest._Running_k__BackingField = true;
			if (__this_01 != null) {
				__this_01.failures = 0;
				pSVar50 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar50,"=== Ragdoll self-test ===\n");
				__this_01.report = pSVar50;
				func_0x026009b8(&__this_01.report,pSVar50);
				(this._origin_5__2).z = 7000.0;
				(this._origin_5__2).x = 7000.0;
				(this._origin_5__2).y = 300.0;
				pUVar32 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar32,"__RagdollTest");
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar32 != null) {
					pUVar52 = UnityEngine_GameObject.get_transform(pUVar32);
					ppUVar54 = &this._root_5__3;
					*ppUVar54 = pUVar52;
					func_0x026009b8(ppUVar54,pUVar52);
					pUVar57 =  UnityEngine_GameObject.CreatePrimitive(3);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (pUVar57 != null) {
						UnityEngine_Object.set_name(pUVar57,"Floor");
						pUVar52 = UnityEngine_GameObject.get_transform(pUVar57);
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if (pUVar52 != null) {
							UnityEngine_Transform.SetParent(pUVar52,*ppUVar54,false);
							pUVar52 = UnityEngine_GameObject.get_transform(pUVar57);
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (pUVar52 != null) {
								value.z = (this._origin_5__2).z + 0.0;
								value.y = (this._origin_5__2).y + -1.25;
								value.x = (this._origin_5__2).x + 0.0;
								UnityEngine_Transform.set_position(pUVar52,value);
								pUVar52 = UnityEngine_GameObject.get_transform(pUVar57);
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if (pUVar52 != null) {
									value_00.z = 20.0;
									value_00.x = 20.0;
									value_00.y = 0.5;
									UnityEngine_Transform.set_localScale(pUVar52,value_00);
									UnityEngine_GameObject.set_layer(pUVar57,0);
									pUVar32 = Wardraft_Dev_RagdollSelfTest.MakeModel(this._root_5__3,this._origin_5__2,&this._state_5__5, 0x4d);
									ppUVar51 = &this._go_5__4;
									*ppUVar51 = pUVar32;
									func_0x026009b8(ppUVar51,pUVar32);
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if (*ppUVar51 != null) {
										pWVar44 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar51,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
										this._rig_5__6 = pWVar44;
										func_0x026009b8();
										pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar36,0.3);
										this.__2__current = pIVar36;
										func_0x026009b8(&this.__2__current,pIVar36);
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
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._state_5__5 == null) break;
			pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar72 = (pUVar45.rightVector).x;
			fVar65 = (pUVar45.rightVector).y;
			fVar68 = (pUVar45.rightVector).z;
			UVar82 = pUVar45.rightVector;
			ppWVar55 = &this._hb_5__7;
			*ppWVar55 = this._state_5__5.hitboxes;
			func_0x026009b8(ppWVar55);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar55 == null) break;
			Wardraft_Combat_PlayerHitboxes.Sync(*ppWVar55);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar55 == null) break;
			pUVar52 = Wardraft_Combat_PlayerHitboxes.Bone(*ppWVar55,1);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pUVar52 == null) break;
			UVar81 = UnityEngine_Transform.get_position(pUVar52);
			(this._torsoStart_5__8).x = UVar81.x;
			(this._torsoStart_5__8).y = UVar81.y;
			(this._torsoStart_5__8).z = UVar81.z;
			UVar83 = UnityEngine_Transform.get_rotation(pUVar52);
			UVar83 = UnityEngine_Quaternion.Inverse(UVar83);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._hb_5__7 == null) break;
			__this_00 = Wardraft_Combat_PlayerHitboxes.Bone(this._hb_5__7,4);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_00 == null) break;
			UVar81 = UnityEngine_Transform.get_position(__this_00);
			UVar80 = UnityEngine_Transform.get_position(pUVar52);
			point.x = UVar81.x - UVar80.x;
			point.y = UVar81.y - UVar80.y;
			point.z = UVar81.z - UVar80.z;
			UVar81 = UnityEngine_Quaternion.op_Multiply(UVar83,point);
			(this._handStartLocal_5__9).x = UVar81.x;
			(this._handStartLocal_5__9).y = UVar81.y;
			(this._handStartLocal_5__9).z = UVar81.z;
			fVar73 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar59 = this._state_5__5;
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pWVar59 == null) break;
			localNormal.z = -fVar68;
			localNormal.y = -fVar65;
			localNormal.x = -fVar72;
			pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar74 = (ulong)(uint)(pUVar45.zeroVector).z;
			uVar69 = (ulong)(uint)(pUVar45.zeroVector).y;
			Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar59,0,5,0,1,pUVar45.zeroVector,localNormal,true,UVar82,0, (UnityEngine_Vector3_o)ZEXT812(0),0);
			fVar65 = UnityEngine_Time.get_realtimeSinceStartup();
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._state_5__5 == null) break;
			ppWVar63 = &this._corpse_5__10;
			*ppWVar63 = this._state_5__5.corpse;
			func_0x026009b8(ppWVar63);
			pWVar33 = *ppWVar63;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar24 = UnityEngine_Object.op_Equality(pWVar33,null);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (bVar24) {
		code_r0x02ae4558:
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (__this_01 == null) break;
				Wardraft_Dev_RagdollSelfTest.Check(__this_01,false,"no ragdoll");
				goto code_r0x02ae4784;
			}
			if (*ppWVar63 == null) break;
			iVar26 = Wardraft_Combat_CorpseView.get_BodyCount(*ppWVar63);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (iVar26 == 0) goto code_r0x02ae4558;
			if (*ppWVar63 == null) break;
			iVar26 = Wardraft_Combat_CorpseView.get_BodyCount(*ppWVar63);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			fStack_c4 = (float)Wardraft_Combat_CorpseView.get_BodyCount(*ppWVar63);
			pIVar36 = func_0x02600b74(int_TypeInfo,&fStack_c4);
			pSVar37 = System_String.Format("{0} rigidbodies (torso, head, 2 upper arms, 2 forearms, 2 hands)",pIVar36);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_01 == null) break;
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,iVar26 == 8,pSVar37);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			pSVar28 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar63,  Method_UnityEngine_Component_GetComponentsInChildren<Rigidbody>__);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pSVar28 == null) break;
			uVar43 = (uint)pSVar28.Length;
			if ((int)uVar43 < 1) {
				bVar24 = true;
			}
			else {
				uVar62 = 0;
				bVar24 = true;
				do {
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (uVar43 <= uVar62) goto code_r0x02ae5ad8;
					if (pSVar28[(int)uVar62] == null) goto code_r0x02ae5ad4;
					pUVar32 = UnityEngine_Component.get_gameObject(pSVar28[(int)uVar62]);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (pUVar32 == null) goto code_r0x02ae5ad4;
					iVar26 = UnityEngine_GameObject.get_layer(pUVar32);
					uVar43 = (uint)pSVar28.Length;
					uVar62 = uVar62 + 1;
					bVar24 = (bool)(bVar24 & iVar26 == 0xe);
				} while ((int)uVar62 < (int)uVar43);
			}
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"every ragdoll body is on the Ragdoll layer");
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar24 = UnityEngine_Physics.GetIgnoreLayerCollision(0xe,0);
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,(bool)(~bVar24 & 1),"ragdoll collides with the world");
			bVar24 = UnityEngine_Physics.GetIgnoreLayerCollision(0xe,6);
			bVar25 = false;
			if (bVar24) {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar24 = UnityEngine_Physics.GetIgnoreLayerCollision(0xe,7);
				if (bVar24) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar24 = UnityEngine_Physics.GetIgnoreLayerCollision(0xe,8);
					if (bVar24) {
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar24 = UnityEngine_Physics.GetIgnoreLayerCollision(0xe,9);
						if (bVar24) {
							if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar26 = Wardraft_Combat_Hitbox.get_Layer();
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Physics_TypeInfo);
							}
							bVar25 = UnityEngine_Physics.GetIgnoreLayerCollision(0xe,iVar26);
						}
						else {
							bVar25 = false;
						}
					}
					else {
						bVar25 = false;
					}
				}
				else {
					bVar25 = false;
				}
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_01 == null) break;
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar25,"ragdoll ignores hands, player body (living players' movement), grabbables and hitboxes");
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar24 = UnityEngine_Physics.GetIgnoreLayerCollision(0xe,0xe);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (bVar24) {
				bVar24 = false;
			}
			else {
				if (*ppWVar63 == null) break;
				iVar26 = Wardraft_Combat_CorpseView.get_CollidingPairCount(*ppWVar63);
				bVar24 = 0xe < iVar26;
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			fStack_c4 = (float)Wardraft_Combat_CorpseView.get_CollidingPairCount(*ppWVar63);
			pIVar36 = func_0x02600b74(int_TypeInfo,&fStack_c4);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			fStack_c8 = (float)Wardraft_Combat_CorpseView.get_SkippedPairCount(*ppWVar63);
			pIVar34 = func_0x02600b74(int_TypeInfo,&fStack_c8);
			pSVar37 = System_String.Format("its own parts collide with each other ({0} pairs that aren't joined, {1} skipped: they started overlapping): it can't fold through itself",pIVar36,pIVar34);
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(*ppWVar63);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pUVar31 == null) break;
			fVar68 = UnityEngine_Rigidbody.get_mass(pUVar31);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			pSVar28 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar63,  Method_UnityEngine_Component_GetComponentsInChildren<Rigidbody>__);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pSVar28 == null) break;
			if ((int)pSVar28.Length < 1) {
		code_r0x02ae51d8:
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (*ppWVar63 == null) break;
				pUVar31 = Wardraft_Combat_CorpseView.get_HeadBody(*ppWVar63);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar31 == null) break;
				fVar72 = UnityEngine_Rigidbody.get_mass(pUVar31);
				uVar69 = 0x40400000;
				bVar24 = 3.0 < fVar72;
			}
			else {
				uVar53 = 0;
				uVar46 = pSVar28.Length & 0xffffffff;
				bVar24 = true;
				do {
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (uVar46 <= uVar53) goto code_r0x02ae5ad8;
					if (*ppWVar63 == null) goto code_r0x02ae5ad4;
					pUVar61 = pSVar28[uVar53];
					pUVar57 =  Wardraft_Combat_CorpseView.get_TorsoBody(*ppWVar63);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar25 = UnityEngine_Object.op_Inequality(pUVar61,pUVar57);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (bVar25) {
						if (pUVar61 == null) goto code_r0x02ae5ad4;
						fVar72 = UnityEngine_Rigidbody.get_mass(pUVar61);
						if (fVar68 <= fVar72) {
							bVar24 = false;
						}
					}
					uVar43 = (uint)pSVar28.Length;
					uVar46 = (ulong)uVar43;
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)uVar43);
				if (bVar24) goto code_r0x02ae51d8;
				bVar24 = false;
			}
			fStack_c4 = fVar68;
			pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			pUVar31 = Wardraft_Combat_CorpseView.get_HeadBody(*ppWVar63);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pUVar31 == null) break;
			fStack_c8 = UnityEngine_Rigidbody.get_mass(pUVar31);
			pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			pSVar37 = System_String.Format("masses: torso heaviest ({0} kg), head {1} kg",pIVar36,pIVar34);
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppWVar63 == null) break;
			pSVar28 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar63,  Method_UnityEngine_Component_GetComponentsInChildren<Rigidbody>__);
			auVar84 = auStack_c0;
			if (pSVar28 == null) break;
			if ((int)pSVar28.Length < 1) {
				bVar24 = true;
			}
			else {
				uVar53 = 0;
				uVar46 = pSVar28.Length & 0xffffffff;
				bVar24 = true;
				do {
					auVar84 = auStack_c0;
					if (uVar46 <= uVar53) goto code_r0x02ae5ad8;
					if (*ppWVar63 == null) goto code_r0x02ae5ad4;
					pUVar61 = pSVar28[uVar53];
					pUVar57 =  Wardraft_Combat_CorpseView.get_TorsoBody(*ppWVar63);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar25 = UnityEngine_Object.op_Equality(pUVar61,pUVar57);
					if (!bVar25) {
						auVar84 = auStack_c0;
						if (pUVar61 == null) goto code_r0x02ae5ad4;
						pUVar57 =  UnityEngine_Component.GetComponent<object>(pUVar61,  Method_UnityEngine_Component_GetComponent<ConfigurableJoint>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar25 = UnityEngine_Object.op_Equality(pUVar57,null);
						if (!bVar25) {
							auVar84 = auStack_c0;
							if (pUVar57 == null) goto code_r0x02ae5ad4;
							iVar26 = FUN_054b1410(pUVar57,0);
							if (iVar26 == 1) {
								iVar26 = FUN_054af0a8(pUVar61,0);
								if (0x18 < iVar26) {
									auVar84 = FUN_054b12e4(pUVar57,0);
									auStack_c0 = auVar84;
									fVar68 = (float)FUN_054a86b4(auStack_c0,0);
									if (0.0 < fVar68) goto code_r0x02ae53b0;
								}
							}
						}
						bVar24 = false;
					}
		code_r0x02ae53b0:
					uVar43 = (uint)pSVar28.Length;
					uVar46 = (ulong)uVar43;
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)uVar43);
			}
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"every part: a ConfigurableJoint with projection, slight joint damping and >= 25 solver iterations");
			pSVar37 = "";
			auVar84 = auStack_c0;
			if (*ppWVar63 == null) break;
			pSVar28 = UnityEngine_Component.GetComponentsInChildren<object>(*ppWVar63,  Method_UnityEngine_Component_GetComponentsInChildren<Rigidbody>__);
			auVar84 = auStack_c0;
			if (pSVar28 == null) break;
			uVar43 = (uint)pSVar28.Length;
			if ((int)uVar43 < 1) {
				bStack_dc = true;
			}
			else {
				uVar62 = 0;
				bStack_dc = true;
				do {
					auVar84 = auStack_c0;
					if (uVar43 <= uVar62) goto code_r0x02ae5ad8;
					pUVar57 = pSVar28[(int)uVar62];
					if (pUVar57 == null) goto code_r0x02ae5ad4;
					fVar68 = UnityEngine_Rigidbody.get_angularDrag(pUVar57);
					if (0.1 < fVar68) {
						pSVar40 = UnityEngine_Object.get_name(pUVar57);
						fStack_c4 = UnityEngine_Rigidbody.get_angularDrag(pUVar57);
						pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
						pSVar40 = System_String.Format(" {0} angular drag {1}",pSVar40,pIVar36);
						pSVar37 = System_String.Concat(pSVar37,pSVar40);
						bStack_dc = false;
					}
					pUVar61 =  UnityEngine_Component.GetComponent<object>(pUVar57,  Method_UnityEngine_Component_GetComponent<ConfigurableJoint>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar24 = UnityEngine_Object.op_Equality(pUVar61,null);
					fVar72 = (float)uVar74;
					fVar68 = (float)uVar69;
					if (!bVar24) {
						auVar84 = auStack_c0;
						if (pUVar61 == null) goto code_r0x02ae5ad4;
						auVar84 = FUN_054b12e4(pUVar61,0);
						auStack_c0 = auVar84;
						fVar77 = (float)FUN_054a86a4(auStack_c0,0);
						if (0.0 < fVar77) {
							pSVar40 = UnityEngine_Object.get_name(pUVar57);
							auVar84 = FUN_054b12e4(pUVar61,0);
							auStack_c0 = auVar84;
							fStack_c4 = (float)FUN_054a86a4(auStack_c0,0);
							pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
							pSVar40 = System_String.Format(" {0} spring {1}",pSVar40,pIVar36);
							pSVar37 = System_String.Concat(pSVar37,pSVar40);
							bStack_dc = false;
						}
						fVar77 = (float)FUN_054aec40(pUVar57,0);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar78 = UnityEngine_Rigidbody.get_mass(pUVar57);
						UVar82 = UnityEngine_Rigidbody.get_worldCenterOfMass(pUVar57);
						UVar81 = UnityEngine_Rigidbody.get_position(pUVar57);
						pSVar41 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar57,  Method_UnityEngine_Component_GetComponentsInChildren<Rigidbody>__);
						auVar84 = auStack_c0;
						if (pSVar41 == null) goto code_r0x02ae5ad4;
						fVar79 = UVar82.x - UVar81.x;
						fVar64 = UVar82.y - UVar81.y;
						fVar76 = UVar82.z - UVar81.z;
						fVar76 = fVar76 * fVar76;
						uVar74 = (ulong)(uint)fVar76;
						fVar68 = SQRT(fVar72 * fVar72 + fVar77 * fVar77 + fVar68 * fVar68);
						uVar69 = (ulong)(uint)fVar68;
						fVar68 = fVar68 + fVar78 * (fVar76 + fVar79 * fVar79 + fVar64 * fVar64);
						if (0 < (int)pSVar41.Length) {
							uVar53 = 0;
							uVar46 = pSVar41.Length & 0xffffffff;
							do {
								auVar84 = auStack_c0;
								if (uVar46 <= uVar53) goto code_r0x02ae5ad8;
								x = pSVar41[uVar53];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar24 = UnityEngine_Object.op_Inequality(x,pUVar57);
								uVar71 = (undefined4)uVar74;
								uVar75 = (undefined4)uVar69;
								if (bVar24) {
									lVar42 = func_0x02600adc(float___TypeInfo,3);
									auVar84 = auStack_c0;
									if (x == null) goto code_r0x02ae5ad4;
									uVar66 = FUN_054aec40(x,0);
									auVar84 = auStack_c0;
									if (lVar42 == 0) goto code_r0x02ae5ad4;
									if (*(int *)(lVar42 + 0x18) == 0) goto code_r0x02ae5ad8;
									*(undefined4 *)(lVar42 + 0x20) = uVar66;
									FUN_054aec40(x,0);
									auVar84 = auStack_c0;
									if (*(uint *)(lVar42 + 0x18) < 2) goto code_r0x02ae5ad8;
									*(undefined4 *)(lVar42 + 0x24) = uVar75;
									FUN_054aec40(x,0);
									uVar43 = (uint)*(ulong *)(lVar42 + 0x18);
									auVar84 = auStack_c0;
									if (uVar43 < 3) goto code_r0x02ae5ad8;
									fVar72 = *(float *)(lVar42 + 0x20);
									*(undefined4 *)(lVar42 + 0x28) = uVar71;
									if (1 < (int)uVar43) {
										lVar47 = (*(ulong *)(lVar42 + 0x18) & 0xffffffff) - 1;
										pfVar49 = (float *)(lVar42 + 0x24);
										do {
											fVar77 = *pfVar49;
											if (*pfVar49 <= fVar72) {
												fVar77 = fVar72;
											}
											fVar72 = fVar77;
											lVar47 = lVar47 + -1;
											pfVar49 = pfVar49 + 1;
										} while (lVar47 != 0);
									}
									fVar77 = UnityEngine_Rigidbody.get_mass(x);
									UVar82 = UnityEngine_Rigidbody.get_worldCenterOfMass(x);
									UVar81 = UnityEngine_Rigidbody.get_position(pUVar57);
									fVar78 = UVar82.x - UVar81.x;
									fVar79 = UVar82.y - UVar81.y;
									fVar64 = UVar82.z - UVar81.z;
									uVar74 = (ulong)(uint)fVar64;
									uVar69 = (ulong)(uint)(fVar64 * fVar64);
									fVar68 = fVar68 + fVar72 + fVar77 * (fVar64 * fVar64 + fVar78 * fVar78 + fVar79 * fVar79);
								}
								uVar43 = (uint)pSVar41.Length;
								uVar46 = (ulong)uVar43;
								uVar53 = uVar53 + 1;
							} while ((long)uVar53 < (long)(int)uVar43);
						}
						auVar84 = FUN_054b12e4(pUVar61,0);
						auStack_c0 = auVar84;
						fVar72 = (float)FUN_054a86b4(auStack_c0,0);
						uVar69 = (ulong)(uint)fVar68;
						if (3.75 < fVar72 / fVar68) {
							pSVar40 = UnityEngine_Object.get_name(pUVar57);
							fStack_c4 = fVar72 / fVar68;
							pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
							pSVar40 = System_String.Format(" {0} damps {1:F1}/s",pSVar40,pIVar36);
							pSVar37 = System_String.Concat(pSVar37,pSVar40);
							bStack_dc = false;
						}
					}
					uVar43 = (uint)pSVar28.Length;
					uVar62 = uVar62 + 1;
				} while ((int)uVar62 < (int)uVar43);
			}
			pSVar37 = System_String.Concat("limp like a dead body: no joint springs, slight joint damping, angular drag <= 0.1",pSVar37);
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bStack_dc,pSVar37);
			pWVar33 = *ppWVar63;
			if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar24 = Wardraft_Dev_RagdollSelfTest.NoScriptsOnCorpse(pWVar33,&pSStack_a8);
			pSVar37 = System_String.Concat("nothing but the ragdoll itself on the corpse (no IK / hand pose / follow / network script)",pSStack_a8);
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
			pSVar58 = Wardraft_Dev_RagdollSelfTest.SnapshotNonPhysicsBones(this._corpse_5__10);
			this._still_5__11 = pSVar58;
			func_0x026009b8();
			pSVar28 = UnityEngine_Resources.FindObjectsOfTypeAll<object>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<GunData>__);
			auVar84 = auStack_c0;
			if (pSVar28 == null) break;
			uVar43 = (uint)pSVar28.Length;
			if ((int)uVar43 < 1) {
				bVar24 = true;
			}
			else {
				uVar62 = 0;
				bVar24 = true;
				do {
					if (uVar43 <= uVar62) {
		code_r0x02ae5ad8:
						auStack_c0 = auVar84;
						ThrowIndexOutOfRangeException();
					}
					if (pSVar28[(int)uVar62] == null) goto code_r0x02ae5ad4;
					auStack_c0 = auVar84;
					uVar27 = UnityEngine_LayerMask.get_value( ((long)&pSVar28[(int)uVar62][4].monitor + 4));
					uVar43 = (uint)pSVar28.Length;
					uVar62 = uVar62 + 1;
					bVar24 = (bool)(bVar24 & (uVar27 & 0x4000) == 0);
					auVar84 = auStack_c0;
				} while ((int)uVar62 < (int)uVar43);
			}
			fVar65 = (fVar65 - fVar73) * 1000.0;
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"bullets fly through ragdolls (no hits on corpses)");
			fStack_c4 = fVar65;
			pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pSVar37 = System_String.Format("first death (builds the ragdoll once): {0:F1} ms",pIVar36);
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,fVar65 < 40.0,pSVar37);
			pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar36,1.5);
			this.__2__current = pIVar36;
			func_0x026009b8(&this.__2__current,pIVar36);
			iVar26 = 2;
			goto code_r0x02ae5a98;
		case 2:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._corpse_5__10 != null) {
				pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(this._corpse_5__10);
				ppUVar56 = &this._torso_5__12;
				*ppUVar56 = pUVar31;
				func_0x026009b8(ppUVar56,pUVar31);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (*ppUVar56 != null) {
					fVar65 = (this._torsoStart_5__8).y;
					UVar82 = UnityEngine_Rigidbody.get_position(*ppUVar56);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (this._torso_5__12 != null) {
						pUVar52 = UnityEngine_Component.get_transform(this._torso_5__12);
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if (pUVar52 != null) {
							UVar81 = UnityEngine_Transform.get_up(pUVar52);
							fVar73 = UVar81.z;
							fVar72 = UVar81.y;
							fVar68 = UVar81.x;
							pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar79 = (pUVar45.upVector).x;
							fVar78 = (pUVar45.upVector).y;
							fVar77 = (pUVar45.upVector).z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar64 = SQRT((fVar73 * fVar73 + fVar68 * fVar68 + fVar72 * fVar72) * (fVar77 * fVar77 + fVar79 * fVar79 + fVar78 * fVar78));
							fVar76 = 0.0;
							if (1e-15 <= fVar64) {
								fVar64 = (fVar73 * fVar77 + fVar68 * fVar79 + fVar72 * fVar78) / fVar64;
								uVar75 = 0;
								if (fVar64 < -1.0) {
									fVar64 = -1.0;
								}
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									uVar75 = 0;
									func_0x02600b6c();
								}
								dVar67 = (double)FUN_05699c10((double)fVar64);
								fVar76 = (float)dVar67 * 57.29578;
							}
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (*ppUVar56 != null) {
								uVar71 = 0;
								fVar65 = fVar65 - UVar82.y;
								UVar82 = UnityEngine_Rigidbody.get_position(*ppUVar56);
								fVar68 = (this._torsoStart_5__8).x;
								fStack_c4 = fVar65;
								pIVar36 =  func_0x02600b74(UVar82.x,CONCAT44(uVar71,UVar82.y),CONCAT44(uVar75,UVar82.z),float_TypeInfo,&fStack_c4);
								fStack_c8 = fVar76;
								pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_c8);
								pSVar37 = System_String.Format("body collapsed: torso dropped {0:F2} m, tilted {1:F0}°",pIVar36,pIVar34);
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if (__this_01 != null) {
									fVar68 = UVar82.x - fVar68;
									Wardraft_Dev_RagdollSelfTest.Check(__this_01,0.3 < fVar65,pSVar37);
									fStack_cc = fVar68;
									pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_cc);
									pSVar37 = System_String.Format("pushed the way the shot went (+X): {0:F2} m",pIVar36);
									Wardraft_Dev_RagdollSelfTest.Check(__this_01,0.15 < fVar68,pSVar37);
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if (this._hb_5__7 != null) {
										pWVar33 = this._corpse_5__10;
										pUVar52 = Wardraft_Combat_PlayerHitboxes.Bone(this._hb_5__7,4);
										auVar84._8_8_ = auStack_c0._8_8_;
										auVar84._0_8_ = auStack_c0._0_8_;
										if (pWVar33 != null) {
											pUVar52 = Wardraft_Combat_CorpseView.MapBone(pWVar33,pUVar52);
											auVar84._8_8_ = auStack_c0._8_8_;
											auVar84._0_8_ = auStack_c0._0_8_;
											if (*ppUVar56 != null) {
												UVar83 = UnityEngine_Rigidbody.get_rotation(*ppUVar56);
												UVar83 = UnityEngine_Quaternion.Inverse(UVar83);
												auVar84._8_8_ = auStack_c0._8_8_;
												auVar84._0_8_ = auStack_c0._0_8_;
												if (pUVar52 != null) {
													UVar82 = UnityEngine_Transform.get_position(pUVar52);
													auVar84._8_8_ = auStack_c0._8_8_;
													auVar84._0_8_ = auStack_c0._0_8_;
													if (*ppUVar56 != null) {
														UVar81 = UnityEngine_Rigidbody.get_position(*ppUVar56);
														point_00.x = UVar82.x - UVar81.x;
														point_00.y = UVar82.y - UVar81.y;
														point_00.z = UVar82.z - UVar81.z;
														UVar82 = UnityEngine_Quaternion.op_Multiply(UVar83,point_00);
														fVar72 = UVar82.z;
														fVar68 = UVar82.y;
														fVar65 = UVar82.x;
														fVar73 = (this._handStartLocal_5__9).x;
														fVar77 = (this._handStartLocal_5__9).y;
														fVar78 = (this._handStartLocal_5__9).z;
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														fVar79 = SQRT((fVar72 * fVar72 + fVar65 * fVar65 + fVar68 * fVar68) * (fVar78 * fVar78 + fVar73 * fVar73 + fVar77 * fVar77));
														fVar64 = 0.0;
														if (1e-15 <= fVar79) {
															fVar79 = (fVar72 * fVar78 + fVar73 * fVar65 + fVar68 * fVar77) / fVar79;
															if (fVar79 < -1.0) {
																fVar79 = -1.0;
															}
															if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															dVar67 = (double)FUN_05699c10((double)fVar79);
															fVar64 = (float)dVar67 * 57.29578;
														}
														fStack_d0 = fVar64;
														pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_d0);
														pSVar37 = System_String.Format("floppy arms: left hand swung {0:F0}° relative to the torso",pIVar36);
														Wardraft_Dev_RagdollSelfTest.Check(__this_01,8.0 < fVar64,pSVar37);
														pSVar58 = this._still_5__11;
														if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar24 = Wardraft_Dev_RagdollSelfTest.UnchangedBones(pSVar58,&pSStack_b0);
														pSVar37 = System_String.Concat("no script writes to the corpse's bones after death (fingers / shoulders untouched for 1.5 s)",pSStack_b0);
														Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
														auVar23._8_8_ = auStack_c0._8_8_;
														auVar23._0_8_ = auStack_c0._0_8_;
														auVar84._8_8_ = auStack_c0._8_8_;
														auVar84._0_8_ = auStack_c0._0_8_;
														if (this._corpse_5__10 != null) {
															if (this._corpse_5__10.active == false) {
																bVar24 = false;
															}
															else {
																auVar84 = auVar23;
																if (*ppUVar56 == null) break;
																UVar82 = UnityEngine_Rigidbody.get_position(*ppUVar56);
																bVar24 = (this._origin_5__2).y + -1.2 < UVar82.y;
															}
															Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"lies on the floor (didn't fall through)");
															pIVar36 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
															UnityEngine_WaitForSeconds.ctor(pIVar36,2.6);
															this.__2__current = pIVar36;
															func_0x026009b8(&this.__2__current,pIVar36);
															iVar26 = 3;
															goto code_r0x02ae5a98;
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
			break;
		case 3:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._corpse_5__10 == null) break;
			if (this._corpse_5__10.frozen == false) {
				bVar24 = false;
			}
			else {
				auVar84 = ZEXT816(0);
				if (this._torso_5__12 == null) break;
				bVar24 = UnityEngine_Rigidbody.get_isKinematic(this._torso_5__12);
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_01 == null) break;
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"settled: physics switched off (bodies kinematic)");
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._torso_5__12 == null) break;
			UVar82 = UnityEngine_Rigidbody.get_position(this._torso_5__12);
			(this._restPos_5__13).x = UVar82.x;
			(this._restPos_5__13).y = UVar82.y;
			(this._restPos_5__13).z = UVar82.z;
			this._restMove_5__14 = 0.0;
			fVar65 = UnityEngine_Time.get_time();
			pWVar39 = Wardraft_Combat_CombatSettings.Get();
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pWVar39 == null) break;
			this._tEnd_5__27 = fVar65 + pWVar39.respawnDelay + -4.0 + 0.5;
			goto code_r0x02ae4a00;
		case 4:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._torso_5__12 == null) break;
			fVar65 = this._restMove_5__14;
			UVar82 = UnityEngine_Rigidbody.get_position(this._torso_5__12);
			fVar73 = (this._restPos_5__13).x;
			fVar72 = (this._restPos_5__13).y;
			fVar68 = (this._restPos_5__13).z;
			fVar73 = UVar82.x - fVar73;
			fVar72 = UVar82.y - fVar72;
			fVar68 = UVar82.z - fVar68;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar68 = SQRT(fVar68 * fVar68 + fVar73 * fVar73 + fVar72 * fVar72);
			if (fVar65 <= fVar68) {
				fVar65 = fVar68;
			}
			this._restMove_5__14 = fVar65;
		code_r0x02ae4a00:
			fVar65 = UnityEngine_Time.get_time();
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (fVar65 < this._tEnd_5__27) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar26 = 4;
		code_r0x02ae5a98:
				this.__1__state = iVar26;
				return true;
			}
			pWVar33 = this._corpse_5__10;
			if (pWVar33 != null) {
				if ((pWVar33.active == false) || (0.001 <= this._restMove_5__14)) {
					bVar24 = false;
				}
				else {
					pUVar52 = UnityEngine_Component.get_transform(pWVar33);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (pUVar52 == null) break;
					UVar82 = UnityEngine_Transform.get_position(pUVar52);
					pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar65 = UVar82.x - (pUVar45.zeroVector).x;
					fVar68 = UVar82.y - (pUVar45.zeroVector).y;
					fVar72 = UVar82.z - (pUVar45.zeroVector).z;
					bVar24 = fVar72 * fVar72 + fVar65 * fVar65 + fVar68 * fVar68 < 9.9999994e-11;
				}
				fStack_c4 = this._restMove_5__14 * 1000.0;
				pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
				pSVar37 = System_String.Format("settled body never moves until the respawn removes it (moved {0:F2} mm past the respawn time)",pIVar36);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (__this_01 != null) {
					Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (this._state_5__5 != null) {
						Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
						pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar36,0.2);
						this.__2__current = pIVar36;
						func_0x026009b8(&this.__2__current,pIVar36);
						iVar26 = 5;
						goto code_r0x02ae5a98;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._hb_5__7 == null) break;
			pUVar52 = Wardraft_Combat_PlayerHitboxes.Bone(this._hb_5__7,1);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pUVar52 == null) break;
			UVar82 = UnityEngine_Transform.get_position(pUVar52);
			(this._liveTorsoAgain_5__15).x = UVar82.x;
			(this._liveTorsoAgain_5__15).y = UVar82.y;
			(this._liveTorsoAgain_5__15).z = UVar82.z;
			fVar65 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar59 = this._state_5__5;
			pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar82 = pUVar45.zeroVector;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pWVar59 == null) break;
			shotDirection.y = -(pUVar45.forwardVector).y;
			shotDirection.x = -(pUVar45.forwardVector).x;
			shotDirection.z = -(pUVar45.forwardVector).z;
			Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar59,0,5,1,0,UVar82,pUVar45.forwardVector,true,shotDirection,0, (UnityEngine_Vector3_o)ZEXT812(0),0);
			fVar68 = UnityEngine_Time.get_realtimeSinceStartup();
			this._startJump_5__17 = 0.0;
			this._againMs_5__16 = (fVar68 - fVar65) * 1000.0;
			this._f_5__28 = 0;
		code_r0x02ae3054:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar26 = 6;
			goto code_r0x02ae5a98;
		case 6:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._corpse_5__10 == null) break;
			fVar65 = this._startJump_5__17;
			pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(this._corpse_5__10);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pUVar31 == null) break;
			UVar82 = UnityEngine_Rigidbody.get_position(pUVar31);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			uVar69 = CONCAT44(uVar75,UVar82.z);
			fVar68 = ABS(UVar82.y - (this._liveTorsoAgain_5__15).y);
			iVar26 = this._f_5__28 + 1;
			if (fVar65 <= fVar68) {
				fVar65 = fVar68;
			}
			this._startJump_5__17 = fVar65;
			this._f_5__28 = iVar26;
			if (iVar26 < 3) goto code_r0x02ae3054;
			if (0.08 <= fVar65) {
				bVar24 = false;
			}
			else {
				if (this._corpse_5__10 == null) break;
				pUVar52 = UnityEngine_Component.get_transform(this._corpse_5__10);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar52 == null) break;
				UVar82 = UnityEngine_Transform.get_position(pUVar52);
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar68 = UVar82.x - (pUVar45.zeroVector).x;
				fVar72 = UVar82.y - (pUVar45.zeroVector).y;
				fVar73 = UVar82.z - (pUVar45.zeroVector).z;
				fVar73 = fVar73 * fVar73;
				uVar69 = (ulong)(uint)fVar73;
				fVar65 = this._startJump_5__17;
				bVar24 = fVar73 + fVar68 * fVar68 + fVar72 * fVar72 < 9.9999994e-11;
			}
			fStack_c4 = fVar65 * 100.0;
			pIVar36 = func_0x02600b74(fStack_c4,0x42c80000,uVar69,float_TypeInfo,&fStack_c4);
			pSVar37 = System_String.Format("the death after a full sink starts where the player was (torso {0:F1} cm off in the first 3 frames; the old bug: 30 cm jump)",pIVar36);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_01 == null) break;
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._state_5__5 == null) break;
			pWVar33 = this._corpse_5__10;
			y = this._state_5__5.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar24 = UnityEngine_Object.op_Equality(pWVar33,y);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (bVar24) {
				pWVar33 = this._corpse_5__10;
				if (pWVar33 == null) break;
				if (pWVar33.active == false) goto code_r0x02ae4e00;
				iVar26 = Wardraft_Combat_CorpseView.get_BodyCount(pWVar33);
				bVar24 = iVar26 == 8;
			}
			else {
		code_r0x02ae4e00:
				bVar24 = false;
			}
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"second death reuses the same ragdoll");
			fVar65 = this._againMs_5__16;
			fStack_c4 = fVar65;
			pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			pSVar37 = System_String.Format("showing it again: {0:F2} ms",pIVar36);
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,fVar65 < 5.0,pSVar37);
			pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar36,1.0);
			this.__2__current = pIVar36;
			func_0x026009b8(&this.__2__current,pIVar36);
			iVar26 = 7;
			goto code_r0x02ae5a98;
		case 7:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._corpse_5__10 != null) {
				pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(this._corpse_5__10);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar31 != null) {
					UVar82 = UnityEngine_Rigidbody.get_position(pUVar31);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (this._corpse_5__10 != null) {
						fVar65 = (this._torsoStart_5__8).z;
						pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(this._corpse_5__10);
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if (pUVar31 != null) {
							UVar81 = UnityEngine_Rigidbody.get_position(pUVar31);
							fStack_c4 = UVar81.z - (this._torsoStart_5__8).z;
							pIVar36 =  func_0x02600b74(fStack_c4,CONCAT44(uVar71,UVar81.y),float_TypeInfo,&fStack_c4);
							pSVar37 = System_String.Format("second death pushed the other way (-Z): {0:F2} m",pIVar36);
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (__this_01 != null) {
								Wardraft_Dev_RagdollSelfTest.Check(__this_01,UVar82.z < fVar65 + -0.1,pSVar37);
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if (this._state_5__5 != null) {
									Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if (this._corpse_5__10 != null) {
										Wardraft_Dev_RagdollSelfTest.Check(__this_01,this._corpse_5__10.active == false,"respawn removes the body");
										pWVar59 = this._state_5__5;
										pWVar44 = this._rig_5__6;
										fVar65 = (this._origin_5__2).y + -1.0;
										this._floorTop_5__18 = fVar65;
										if (cRam0000000005e091e6 == '\0') {
											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
											cRam0000000005e091e6 = '\x01';
											fVar65 = this._floorTop_5__18;
										}
										pSVar35 = Wardraft_Dev_RagdollSelfTest.CleanFallChecks(__this_01,pWVar59,pWVar44, UnityEngine_Vector3.rightVector, fVar65,"standing",1.6);
										this.__2__current = pSVar35;
										func_0x026009b8(&this.__2__current,pSVar35);
										iVar26 = 8;
										goto code_r0x02ae5a98;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			pUVar32 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar51 = &this._wall_5__19;
			*ppUVar51 = pUVar32;
			func_0x026009b8(ppUVar51,pUVar32);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (*ppUVar51 != null) {
				UnityEngine_Object.set_name(*ppUVar51,"Wall");
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (*ppUVar51 != null) {
					pUVar52 = UnityEngine_GameObject.get_transform(*ppUVar51);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (pUVar52 != null) {
						UnityEngine_Transform.SetParent(pUVar52,this._root_5__3,false);
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if (this._wall_5__19 != null) {
							pUVar52 = UnityEngine_GameObject.get_transform(this._wall_5__19);
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (pUVar52 != null) {
								value_01.z = (this._origin_5__2).z + 0.0;
								value_01.y = (this._origin_5__2).y + 0.0;
								value_01.x = (this._origin_5__2).x + -0.4;
								UnityEngine_Transform.set_position(pUVar52,value_01);
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if (this._wall_5__19 != null) {
									pUVar52 = UnityEngine_GameObject.get_transform(this._wall_5__19);
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if (pUVar52 != null) {
										value_02.z = 4.0;
										value_02.x = 0.1;
										value_02.y = 3.0;
										UnityEngine_Transform.set_localScale(pUVar52,value_02);
										auVar22._8_8_ = auStack_c0._8_8_;
										auVar22._0_8_ = auStack_c0._0_8_;
										auVar84._8_8_ = auStack_c0._8_8_;
										auVar84._0_8_ = auStack_c0._0_8_;
										if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.leftHandTarget, auVar84 = auVar22, pUVar52 != null)) {
											value_03.y = (this._origin_5__2).y + 0.1;
											value_03.z = (this._origin_5__2).z + 0.15;
											value_03.x = (this._origin_5__2).x + -0.75;
											UnityEngine_Transform.set_position(pUVar52,value_03);
											auVar84._8_8_ = auStack_c0._8_8_;
											auVar84._0_8_ = auStack_c0._0_8_;
											if (this._state_5__5 != null) {
												Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
												pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
												UnityEngine_WaitForSeconds.ctor(pIVar36,0.3);
												this.__2__current = pIVar36;
												func_0x026009b8(&this.__2__current,pIVar36);
												iVar26 = 9;
												goto code_r0x02ae5a98;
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
		case 9:
			this.__1__state = -1;
			pWVar59 = this._state_5__5;
			pWVar44 = this._rig_5__6;
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_01 == null) break;
			pSVar35 = Wardraft_Dev_RagdollSelfTest.CleanFallChecks(__this_01,pWVar59,pWVar44, UnityEngine_Vector3.leftVector, this._floorTop_5__18,"arm through a wall",1.6);
			this.__2__current = pSVar35;
			func_0x026009b8(&this.__2__current,pSVar35);
			iVar26 = 10;
			goto code_r0x02ae5a98;
		case 10:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if ((this._state_5__5 != null) && (pWVar33 = this._state_5__5.corpse, auVar84 = ZEXT816(0), pWVar33 != null)) {
				pSVar28 = UnityEngine_Component.GetComponentsInChildren<object>(pWVar33,  Method_UnityEngine_Component_GetComponentsInChildren<Rigidbody>__);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pSVar28 != null) {
					uVar43 = (uint)pSVar28.Length;
					if ((int)uVar43 < 1) {
						bVar24 = true;
					}
					else {
						uVar62 = 0;
						bVar24 = true;
						do {
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (uVar43 <= uVar62) goto code_r0x02ae5ad8;
							if (pSVar28[(int)uVar62] == null) goto code_r0x02ae5ad4;
							UVar82 = UnityEngine_Rigidbody.get_position(pSVar28[(int)uVar62]);
							uVar43 = (uint)pSVar28.Length;
							uVar62 = uVar62 + 1;
							bVar24 = (bool)(bVar24 & (this._origin_5__2).x + -0.35 <= UVar82.x);
						} while ((int)uVar62 < (int)uVar43);
					}
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (__this_01 != null) {
						Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"arm through a wall: every body part stays on the player's side of the wall");
						pUVar57 = this._wall_5__19;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar57);
						auVar19._8_8_ = auStack_c0._8_8_;
						auVar19._0_8_ = auStack_c0._0_8_;
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.leftHandTarget, auVar84 = auVar19, pUVar52 != null)) {
							value_09.z = (this._origin_5__2).z + 0.3;
							value_09.y = (this._origin_5__2).y + 2.45;
							value_09.x = (this._origin_5__2).x + -0.3;
							UnityEngine_Transform.set_position(pUVar52,value_09);
							auVar20._8_8_ = auStack_c0._8_8_;
							auVar20._0_8_ = auStack_c0._0_8_;
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.rightHandTarget, auVar84 = auVar20, pUVar52 != null)) {
								value_10.z = (this._origin_5__2).z + 0.3;
								value_10.y = (this._origin_5__2).y + 2.45;
								value_10.x = (this._origin_5__2).x + 0.3;
								UnityEngine_Transform.set_position(pUVar52,value_10);
								auVar21._8_8_ = auStack_c0._8_8_;
								auVar21._0_8_ = auStack_c0._0_8_;
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.headTarget, auVar84 = auVar21, pUVar52 != null)) {
									value_11.z = (this._origin_5__2).z + 0.0;
									value_11.y = (this._origin_5__2).y + 2.95;
									value_11.x = (this._origin_5__2).x + 0.0;
									UnityEngine_Transform.set_position(pUVar52,value_11);
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if (this._state_5__5 != null) {
										Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
										pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar36,0.3);
										this.__2__current = pIVar36;
										func_0x026009b8(&this.__2__current,pIVar36);
										iVar26 = 0xb;
										goto code_r0x02ae5a98;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			pWVar59 = this._state_5__5;
			pWVar44 = this._rig_5__6;
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_01 != null) {
				pSVar35 = Wardraft_Dev_RagdollSelfTest.CleanFallChecks(__this_01,pWVar59,pWVar44, UnityEngine_Vector3.forwardVector, this._floorTop_5__18,"in mid-air",2.2);
				this.__2__current = pSVar35;
				func_0x026009b8(&this.__2__current,pSVar35);
				iVar26 = 0xc;
				goto code_r0x02ae5a98;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._state_5__5 != null) {
				Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
				auVar14._8_8_ = auStack_c0._8_8_;
				auVar14._0_8_ = auStack_c0._0_8_;
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.leftHandTarget, auVar84 = auVar14, pUVar52 != null)) {
					value_04.z = (this._origin_5__2).z + 0.06;
					value_04.y = (this._origin_5__2).y + 0.02;
					value_04.x = (this._origin_5__2).x + 0.02;
					UnityEngine_Transform.set_position(pUVar52,value_04);
					auVar15._8_8_ = auStack_c0._8_8_;
					auVar15._0_8_ = auStack_c0._0_8_;
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.rightHandTarget, auVar84 = auVar15, pUVar52 != null)) {
						value_05.z = (this._origin_5__2).z + 0.12;
						value_05.y = (this._origin_5__2).y + 0.08;
						value_05.x = (this._origin_5__2).x + 0.0;
						UnityEngine_Transform.set_position(pUVar52,value_05);
						auVar16._8_8_ = auStack_c0._8_8_;
						auVar16._0_8_ = auStack_c0._0_8_;
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.headTarget, auVar84 = auVar16, pUVar52 != null)) {
							value_06.z = (this._origin_5__2).z + 0.0;
							value_06.y = (this._origin_5__2).y + 0.45;
							value_06.x = (this._origin_5__2).x + 0.0;
							UnityEngine_Transform.set_position(pUVar52,value_06);
							auVar17._8_8_ = auStack_c0._8_8_;
							auVar17._0_8_ = auStack_c0._0_8_;
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							pWVar44 = this._rig_5__6;
							if ((pWVar44 != null) && (auVar84 = auVar17, pWVar44.leftFingers != null)) {
								Wardraft_Player_FingerCurl.SetHeld(pWVar44.leftFingers,pWVar44.emptyFistPose,1.0);
								auVar18._8_8_ = auStack_c0._8_8_;
								auVar18._0_8_ = auStack_c0._0_8_;
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								pWVar44 = this._rig_5__6;
								if ((pWVar44 != null) && (auVar84 = auVar18, pWVar44.rightFingers != null))
								{
									Wardraft_Player_FingerCurl.SetHeld(pWVar44.rightFingers,pWVar44.emptyFistPose,1.0);
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if (this._state_5__5 != null) {
										Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
										pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar36,0.4);
										this.__2__current = pIVar36;
										func_0x026009b8(&this.__2__current,pIVar36);
										iVar26 = 0xd;
										goto code_r0x02ae5a98;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xd:
			pWVar44 = this._rig_5__6;
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if ((pWVar44 != null) && (auVar84 = ZEXT816(0), pWVar44.rightArm != null)) {
				pUVar52 = pWVar44.rightArm.hand;
				pWVar60 = pWVar44.rightFingers;
				if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar65 = Wardraft_Dev_RagdollSelfTest.MeasureCurl(pUVar52,pWVar60,null);
				this._liveCurl_5__20 = fVar65;
				pWVar59 = this._state_5__5;
				pWVar44 = this._rig_5__6;
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (__this_01 != null) {
					pSVar35 = Wardraft_Dev_RagdollSelfTest.CleanFallChecks(__this_01,pWVar59,pWVar44, UnityEngine_Vector3.rightVector, this._floorTop_5__18,"hands at the chest",1.6);
					this.__2__current = pSVar35;
					func_0x026009b8(&this.__2__current,pSVar35);
					iVar26 = 0xe;
					goto code_r0x02ae5a98;
				}
			}
			break;
		case 0xe:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if ((((this._state_5__5 != null) && (auVar84 = ZEXT816(0), this._rig_5__6 != null)) && (pWVar48 = this._rig_5__6.rightArm, auVar84 = ZEXT816(0), pWVar48 != null)) && (pWVar33 = this._state_5__5.corpse, auVar84 = ZEXT816(0), pWVar33 != null)) {
				pUVar52 = Wardraft_Combat_CorpseView.MapBone(pWVar33,pWVar48.hand);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (this._rig_5__6 != null) {
					pWVar60 = this._rig_5__6.rightFingers;
					if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar65 = Wardraft_Dev_RagdollSelfTest.MeasureCurl(pUVar52,pWVar60,pWVar33);
					fVar68 = this._liveCurl_5__20;
					fStack_c4 = fVar65;
					pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
					fStack_c8 = this._liveCurl_5__20;
					pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_c8);
					pSVar37 = System_String.Format("fingers go limp at death: relaxed curl {0:F0}° (the fist / trigger pose they died in: {1:F0}°)",pIVar36,pIVar34);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (__this_01 != null) {
						Wardraft_Dev_RagdollSelfTest.Check(__this_01,5.0 < fVar65 && fVar65 < fVar68 + -20.0,pSVar37);
						if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar65 = (float)Wardraft_Dev_RagdollSelfTest.ArmVertsInTorso(pWVar33);
						fStack_cc = fVar65;
						pIVar36 = func_0x02600b74(int_TypeInfo,&fStack_cc);
						pSVar37 = System_String.Format("hands at the chest: no forearm / hand / finger of the mesh inside the chest at rest ({0} vertices more than 1.6 cm inside the jacket)",pIVar36);
						Wardraft_Dev_RagdollSelfTest.Check(__this_01,(int)fVar65 < 0xd,pSVar37);
						auVar9._8_8_ = auStack_c0._8_8_;
						auVar9._0_8_ = auStack_c0._0_8_;
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if ((this._rig_5__6 != null) && (pWVar60 = this._rig_5__6.leftFingers, auVar84 = auVar9, pWVar60 != null)) {
							Wardraft_Player_FingerCurl.SetEmpty(pWVar60,0.0,0.0,0.0);
							auVar10._8_8_ = auStack_c0._8_8_;
							auVar10._0_8_ = auStack_c0._0_8_;
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if ((this._rig_5__6 != null) && (pWVar60 = this._rig_5__6.rightFingers, auVar84 = auVar10, pWVar60 != null)) {
								Wardraft_Player_FingerCurl.SetEmpty(pWVar60,0.0,0.0,0.0);
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if (this._state_5__5 != null) {
									Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
									auVar11._8_8_ = auStack_c0._8_8_;
									auVar11._0_8_ = auStack_c0._0_8_;
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.leftHandTarget, auVar84 = auVar11, pUVar52 != null)) {
										UVar80.z = (this._origin_5__2).z + 0.45;
										UVar80.y = (this._origin_5__2).y + 0.1;
										UVar80.x = (this._origin_5__2).x + -0.22;
										UnityEngine_Transform.set_position(pUVar52,UVar80);
										auVar12._8_8_ = auStack_c0._8_8_;
										auVar12._0_8_ = auStack_c0._0_8_;
										auVar84._8_8_ = auStack_c0._8_8_;
										auVar84._0_8_ = auStack_c0._0_8_;
										if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.rightHandTarget, auVar84 = auVar12, pUVar52 != null)) {
											value_07.z = (this._origin_5__2).z + 0.5;
											value_07.y = (this._origin_5__2).y + 0.15;
											value_07.x = (this._origin_5__2).x + 0.18;
											UnityEngine_Transform.set_position(pUVar52,value_07);
											auVar13._8_8_ = auStack_c0._8_8_;
											auVar13._0_8_ = auStack_c0._0_8_;
											auVar84._8_8_ = auStack_c0._8_8_;
											auVar84._0_8_ = auStack_c0._0_8_;
											if ((this._rig_5__6 != null) && (pUVar52 = this._rig_5__6.headTarget, auVar84 = auVar13, pUVar52 != null)) {
												value_08.z = (this._origin_5__2).z + 0.0;
												value_08.y = (this._origin_5__2).y + 0.45;
												value_08.x = (this._origin_5__2).x + 0.0;
												UnityEngine_Transform.set_position(pUVar52,value_08);
												pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
												UnityEngine_WaitForSeconds.ctor(pIVar36,0.3);
												this.__2__current = pIVar36;
												func_0x026009b8(&this.__2__current,pIVar36);
												iVar26 = 0xf;
												goto code_r0x02ae5a98;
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
		case 0xf:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._hb_5__7 != null) {
				pUVar52 = Wardraft_Combat_PlayerHitboxes.Bone(this._hb_5__7,1);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar52 != null) {
					UVar82 = UnityEngine_Transform.get_position(pUVar52);
					(this._runStart_5__21).x = UVar82.x;
					(this._runStart_5__21).y = UVar82.y;
					(this._runStart_5__21).z = UVar82.z;
					pWVar59 = this._state_5__5;
					pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar82 = pUVar45.zeroVector;
					if (cRam0000000005e091e5 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e091e5 = '\x01';
						pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					UVar81 = pUVar45.leftVector;
					if (cRam0000000005e091e6 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e091e6 = '\x01';
						pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (pWVar59 != null) {
						Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar59,0,5,0,1,UVar82,UVar81,true,pUVar45.rightVector,0, (UnityEngine_Vector3_o)(ZEXT412(0x40800000) << 0x40),0);
						pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar36,0.6);
						this.__2__current = pIVar36;
						func_0x026009b8(&this.__2__current,pIVar36);
						iVar26 = 0x10;
						goto code_r0x02ae40b8;
					}
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if ((this._state_5__5 != null) && (pWVar33 = this._state_5__5.corpse, auVar84 = ZEXT816(0), pWVar33 != null)) {
				pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(pWVar33);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar31 != null) {
					UVar82 = UnityEngine_Rigidbody.get_position(pUVar31);
					fVar65 = (this._runStart_5__21).z;
					fVar68 = UVar82.z - fVar65;
					fStack_c4 = fVar68;
					pIVar36 =  func_0x02600b74(fVar65,CONCAT44(uVar71,UVar82.y),float_TypeInfo,&fStack_c4);
					pSVar37 = System_String.Format("killed running at 4 m/s (+Z): the body keeps going ({0:F2} m forward in 0.6 s)",pIVar36);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (__this_01 != null) {
						Wardraft_Dev_RagdollSelfTest.Check(__this_01,0.8 < fVar68,pSVar37);
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if (this._state_5__5 != null) {
							Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
							pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar36,0.3);
							this.__2__current = pIVar36;
							func_0x026009b8(&this.__2__current,pIVar36);
							iVar26 = 0x11;
							goto code_r0x02ae5a98;
						}
					}
				}
			}
			break;
		case 0x11:
			this.__1__state = -1;
			pWVar59 = this._state_5__5;
			pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar82 = pUVar45.zeroVector;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
				cRam0000000005e09133 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pWVar59 != null) {
				UVar81.y = -(pUVar45.forwardVector).y;
				UVar81.x = -(pUVar45.forwardVector).x;
				UVar81.z = -(pUVar45.forwardVector).z;
				Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar59,0,5,1,0,UVar82,pUVar45.forwardVector,true,UVar81,0, (UnityEngine_Vector3_o)ZEXT812(0),0);
				pUVar29 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(pUVar29);
				this.__2__current = pUVar29;
				func_0x026009b8(&this.__2__current,pUVar29);
				iVar26 = 0x12;
		code_r0x02ae40b8:
				this.__1__state = iVar26;
				return true;
			}
			break;
		case 0x12:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._state_5__5 != null) {
				ppWVar63 = &this._hc_5__22;
				*ppWVar63 = this._state_5__5.corpse;
				func_0x026009b8(ppWVar63);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (*ppWVar63 != null) {
					pUVar31 = Wardraft_Combat_CorpseView.get_HeadBody(*ppWVar63);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (pUVar31 != null) {
						UVar82 = UnityEngine_Rigidbody.get_velocity(pUVar31);
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
						this._headSpeed_5__23 = (UVar82.y * -(pUVar45.forwardVector).y - UVar82.x * (pUVar45.forwardVector).x) - UVar82.z * (pUVar45.forwardVector).z;
						if (this._hc_5__22 != null) {
							pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(this._hc_5__22);
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (pUVar31 != null) {
								UVar82 = UnityEngine_Rigidbody.get_velocity(pUVar31);
								pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
								this._torsoSpeed_5__24 = (UVar82.y * -(pUVar45.forwardVector).y - UVar82.x * (pUVar45.forwardVector).x) - UVar82.z * (pUVar45.forwardVector).z;
								pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar36,0.15);
								this.__2__current = pIVar36;
								func_0x026009b8(&this.__2__current,pIVar36);
								iVar26 = 0x13;
								goto code_r0x02ae5a98;
							}
						}
					}
				}
			}
			break;
		case 0x13:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._hc_5__22 != null) {
				pUVar31 = Wardraft_Combat_CorpseView.get_HeadBody(this._hc_5__22);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar31 != null) {
					UVar82 = UnityEngine_Rigidbody.get_position(pUVar31);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (this._hc_5__22 != null) {
						pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(this._hc_5__22);
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						if (pUVar31 != null) {
							UVar81 = UnityEngine_Rigidbody.get_position(pUVar31);
							fStack_c4 = this._headSpeed_5__23;
							if ((fStack_c4 <= 2.5) || (fStack_c4 <= this._torsoSpeed_5__24 + this._torsoSpeed_5__24)) {
								bVar24 = false;
							}
							else {
								if (cRam0000000005e09133 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09133 = '\x01';
									fStack_c4 = this._headSpeed_5__23;
								}
								pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
								bVar24 = 0.0 < ((UVar82.y - UVar81.y) * -(pUVar45.forwardVector).y - (UVar82.x - UVar81.x) * (pUVar45.forwardVector).x) - (UVar82.z - UVar81.z) * (pUVar45.forwardVector).z;
							}
							pIVar36 = func_0x02600b74(float_TypeInfo,&fStack_c4);
							fStack_c8 = this._torsoSpeed_5__24;
							pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_c8);
							pSVar37 = System_String.Format("headshot (shot going -Z): the head snaps back ({0:F1} m/s vs torso {1:F1} m/s, head ends up on the -Z side)",pIVar36,pIVar34);
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (__this_01 != null) {
								Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if (this._state_5__5 != null) {
									Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
									pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar36,0.3);
									this.__2__current = pIVar36;
									func_0x026009b8(&this.__2__current,pIVar36);
									iVar26 = 0x14;
									goto code_r0x02ae5a98;
								}
							}
						}
					}
				}
			}
			break;
		case 0x14:
			this.__1__state = -1;
			pWVar59 = this._state_5__5;
			pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar82 = pUVar45.zeroVector;
			if (cRam0000000005e091e5 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
				cRam0000000005e091e5 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
				method = extraout_x1_03;
			}
			UVar81 = pUVar45.leftVector;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
				cRam0000000005e091e6 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pWVar59 != null) {
				Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar59,0,5,0,1,UVar82,UVar81,true,pUVar45.rightVector,2, (UnityEngine_Vector3_o)ZEXT812(0),0);
				pUVar29 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(pUVar29);
				this.__2__current = pUVar29;
				func_0x026009b8(&this.__2__current,pUVar29);
				iVar26 = 0x15;
				goto code_r0x02ae40b8;
			}
			break;
		case 0x15:
			this.__1__state = -1;
			pWVar30 = Wardraft_Weapons_ExplosiveSettings.Get();
			auVar5._8_8_ = auStack_c0._8_8_;
			auVar5._0_8_ = auStack_c0._0_8_;
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if ((this._state_5__5 != null) && (pWVar33 = this._state_5__5.corpse, auVar84 = auVar5, pWVar33 != null)) {
				pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(pWVar33);
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pUVar31 != null) {
					UVar82 = UnityEngine_Rigidbody.get_velocity(pUVar31);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					auVar7._8_8_ = auStack_c0._8_8_;
					auVar7._0_8_ = auStack_c0._0_8_;
					auVar6._8_8_ = auStack_c0._8_8_;
					auVar6._0_8_ = auStack_c0._0_8_;
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					if (pWVar30 != null) {
						uVar69 = (ulong)(uint)pWVar30.corpseBlastSpeed;
						uVar70 = 0x3f333333;
						fVar68 = SQRT(UVar82.z * UVar82.z + UVar82.x * UVar82.x + UVar82.y * UVar82.y);
						fVar65 = pWVar30.corpseBlastSpeed * 0.7;
						if (fVar68 <= fVar65) {
							bVar24 = false;
						}
						else {
							auVar84 = auVar6;
							if ((this._state_5__5 == null) || (pWVar33 = this._state_5__5.corpse, auVar84 = auVar7, pWVar33 == null)) break;
							pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(pWVar33);
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							uVar71 = (undefined4)(uVar69 >> 0x20);
							uVar75 = (undefined4)((ulong)uVar70 >> 0x20);
							if (pUVar31 == null) break;
							UVar82 = UnityEngine_Rigidbody.get_velocity(pUVar31);
							uVar69 = CONCAT44(uVar71,UVar82.z);
							uVar70 = CONCAT44(uVar75,UVar82.y);
							fVar65 = 1.0;
							bVar24 = 1.0 < UVar82.y;
						}
						fStack_c4 = fVar68;
						pIVar36 = func_0x02600b74(fVar65,uVar70,uVar69,float_TypeInfo,&fStack_c4);
						auVar8._8_8_ = auStack_c0._8_8_;
						auVar8._0_8_ = auStack_c0._0_8_;
						auVar84._8_8_ = auStack_c0._8_8_;
						auVar84._0_8_ = auStack_c0._0_8_;
						uVar71 = (undefined4)(uVar69 >> 0x20);
						uVar75 = (undefined4)((ulong)uVar70 >> 0x20);
						if ((this._state_5__5 != null) && (pWVar33 = this._state_5__5.corpse, auVar84 = auVar8, pWVar33 != null)) {
							pUVar31 = Wardraft_Combat_CorpseView.get_TorsoBody(pWVar33);
							auVar84._8_8_ = auStack_c0._8_8_;
							auVar84._0_8_ = auStack_c0._0_8_;
							if (pUVar31 != null) {
								UVar82 = UnityEngine_Rigidbody.get_velocity(pUVar31);
								fStack_c8 = UVar82.y;
								pIVar34 =  func_0x02600b74(UVar82.x,CONCAT44(uVar75,fStack_c8), CONCAT44(uVar71,UVar82.z),float_TypeInfo,&fStack_c8);
								pSVar37 = System_String.Format("killed by a grenade: the body is thrown ({0:F1} m/s, up {1:F1})",pIVar36,pIVar34);
								auVar84._8_8_ = auStack_c0._8_8_;
								auVar84._0_8_ = auStack_c0._0_8_;
								if (__this_01 != null) {
									Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,pSVar37);
									auVar84._8_8_ = auStack_c0._8_8_;
									auVar84._0_8_ = auStack_c0._0_8_;
									if (this._state_5__5 != null) {
										pSVar35 = Wardraft_Dev_RagdollSelfTest.LimitWatch(__this_01,this._state_5__5.corpse,2.0, "thrown by a grenade");
										this.__2__current = pSVar35;
										func_0x026009b8(&this.__2__current,pSVar35);
										iVar26 = 0x16;
										goto code_r0x02ae5a98;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x16:
			this.__1__state = -1;
			auVar84 = ZEXT816(0);
			if (this._state_5__5 != null) {
				Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
				pUVar52 = this._root_5__3;
				fVar65 = (this._origin_5__2).x;
				fVar68 = (this._origin_5__2).y;
				fVar72 = (this._origin_5__2).z;
				if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar82.y = fVar68 + 0.0;
				UVar82.x = fVar65 + 3.0;
				UVar82.z = fVar72 + 0.0;
				pUVar32 = Wardraft_Dev_RagdollSelfTest.MakeModel(pUVar52,UVar82,&this._state2_5__26,0x4e);
				this._go2_5__25 = pUVar32;
				func_0x026009b8();
				pIVar36 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar36,0.3);
				this.__2__current = pIVar36;
				func_0x026009b8(&this.__2__current,pIVar36);
				iVar26 = 0x17;
				goto code_r0x02ae5a98;
			}
			break;
		case 0x17:
			this.__1__state = -1;
			pWVar59 = this._state2_5__26;
			pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar82 = pUVar45.zeroVector;
			if (cRam0000000005e091e5 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
				cRam0000000005e091e5 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
				method = extraout_x1_05;
			}
			UVar81 = pUVar45.leftVector;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
				cRam0000000005e091e6 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pWVar59 == null) break;
			Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar59,0,6,0,1,UVar82,UVar81,true,pUVar45.rightVector,0, (UnityEngine_Vector3_o)ZEXT812(0),0);
			pWVar59 = this._state_5__5;
			pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar82 = pUVar45.zeroVector;
			if (cRam0000000005e091e5 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e5 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar81 = pUVar45.leftVector;
			if (cRam0000000005e091e6 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e6 = '\x01';
				pUVar45 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (pWVar59 == null) break;
			Wardraft_Combat_PlayerCombatState.ApplyDamaged(pWVar59,0,5,0,1,UVar82,UVar81,true,pUVar45.rightVector,0, (UnityEngine_Vector3_o)ZEXT812(0),0);
			auVar2._8_8_ = auStack_c0._8_8_;
			auVar2._0_8_ = auStack_c0._0_8_;
			auVar1._8_8_ = auStack_c0._8_8_;
			auVar1._0_8_ = auStack_c0._0_8_;
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (((this._state_5__5 == null) || (auVar84 = auVar1, this._state2_5__26 == null)) || (pWVar33 = this._state_5__5.corpse, auVar84 = auVar2, pWVar33 == null)) break;
			bVar24 = Wardraft_Combat_CorpseView.IgnoresAll(pWVar33,this._state2_5__26.corpse);
			auVar4._8_8_ = auStack_c0._8_8_;
			auVar4._0_8_ = auStack_c0._0_8_;
			auVar3._8_8_ = auStack_c0._8_8_;
			auVar3._0_8_ = auStack_c0._0_8_;
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (bVar24) {
				if (((this._state2_5__26 == null) || (auVar84 = auVar3, this._state_5__5 == null)) || (pWVar33 = this._state2_5__26.corpse, auVar84 = auVar4, pWVar33 == null)) break;
				bVar24 = Wardraft_Combat_CorpseView.IgnoresAll(pWVar33,this._state_5__5.corpse);
			}
			else {
				bVar24 = false;
			}
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (__this_01 == null) break;
			Wardraft_Dev_RagdollSelfTest.Check(__this_01,bVar24,"two players' ragdolls never collide with each other");
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._state_5__5 == null) break;
			Wardraft_Combat_PlayerCombatState.Respawn(this._state_5__5,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._state2_5__26 == null) break;
			Wardraft_Combat_PlayerCombatState.Respawn(this._state2_5__26,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
			pUVar57 = this._go2_5__25;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar57);
		code_r0x02ae4784:
			pUVar57 = this._go_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar57);
			auVar84._8_8_ = auStack_c0._8_8_;
			auVar84._0_8_ = auStack_c0._0_8_;
			if (this._root_5__3 != null) {
				pUVar57 =  UnityEngine_Component.get_gameObject(this._root_5__3);
				UnityEngine_Object.Destroy(pUVar57);
				pSVar50 = __this_01.report;
				pSVar37 = "ALL PASSED";
				if ((float)__this_01.failures != 0.0) {
					fStack_c4 = (float)__this_01.failures;
					pIVar36 = func_0x02600b74(int_TypeInfo,&fStack_c4);
					pSVar37 = System_String.Format("{0} FAILED",pIVar36);
				}
				auVar84._8_8_ = auStack_c0._8_8_;
				auVar84._0_8_ = auStack_c0._0_8_;
				if (pSVar50 != null) {
					System_Text_StringBuilder.AppendLine(pSVar50,pSVar37);
					auVar84._8_8_ = auStack_c0._8_8_;
					auVar84._0_8_ = auStack_c0._0_8_;
					pSVar50 = __this_01.report;
					if (pSVar50 != null) {
						pSVar37 =  (*(pSVar50.klass.vtable)._3_ToString.methodPtr) (pSVar50,(pSVar50.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_RagdollSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_RagdollSelfTest._LastReport_k__BackingField = pSVar37;
						func_0x026009b8(Wardraft_Dev_RagdollSelfTest_TypeInfo.static_fields,pSVar37);
						iVar26 = __this_01.failures;
						if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar38 = Wardraft_Dev_RagdollSelfTest_TypeInfo;
						Wardraft_Dev_RagdollSelfTest._Failures_k__BackingField = iVar26;
						if ((pWVar38._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar38 = Wardraft_Dev_RagdollSelfTest_TypeInfo;
						}
						pSVar37 = pWVar38.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar37);
						if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_RagdollSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
		}
		code_r0x02ae5ad4:
		auStack_c0 = auVar84;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_RagdollSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class RagdollSelfTest : MonoBehaviour // TypeDefIndex: 1400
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

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RagdollSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_RagdollSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RagdollSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RagdollSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_RagdollSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RagdollSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RagdollSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RagdollSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_RagdollSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_RagdollSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_RagdollSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_RagdollSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_RagdollSelfTest.Test(this,method);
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
		Wardraft_Dev_RagdollSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_RagdollSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_RagdollSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_RagdollSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(RagdollSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		Wardraft_Dev_RagdollSelfTest__Test_d__16_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RagdollSelfTest_<Test>d__16_TypeInfo,method);
		Wardraft_Dev_RagdollSelfTest_<Test>d__16.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static GameObject MakeModel(Transform root, Vector3 origin, out PlayerCombatState state, int actor = 78)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar4;
		System_Object_array *pSVar5;
		System_Type_o *pSVar6;
		System_String_o *pSVar7;
		Il2CppObject *pIVar8;
		Il2CppClass *pIVar9;
		void *pvVar10;
		System_Reflection_FieldInfo_o *this;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *pWVar11;
		ulong uVar12;
		UnityEngine_Object_o *x;
		ulong uVar13;
		UnityEngine_Transform_o *pUStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		int iStack_74;

		iStack_74 = actor;
		uStack_88 = 0;
		uStack_80 = 0;
		pUStack_90 = root;
		func_0x026009b8(&pUStack_90,root);
		uStack_88 = origin._0_8_;
		uStack_80 = CONCAT44(uStack_80._4_4_,origin.z);
		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(obj,"holder");
		if (obj != null) {
			UnityEngine_GameObject.SetActive(obj,false);
			pUVar4 = UnityEngine_GameObject.get_transform(obj);
			if ((((pUVar4 != null) && (UnityEngine_Transform.SetParent(pUVar4,pUStack_90,false), pUVar3 != null)) && (pUVar4 = UnityEngine_GameObject.get_transform(pUVar3), pUVar4 != null)) && (pUVar4 = UnityEngine_Transform.Find(pUVar4,"PlayerModel"), pUVar4 != null)) {
				pUVar3 = UnityEngine_Component.get_gameObject(pUVar4);
				pUVar4 = UnityEngine_GameObject.get_transform(obj);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pUVar3 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar4, Method_UnityEngine_Object_Instantiate<GameObject>__);
				if ((pUVar3 != null) && (pSVar5 = UnityEngine_GameObject.GetComponents<object>(pUVar3, Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar5 != null)) {
					if (0 < (int)pSVar5.Length) {
						uVar13 = 0;
						uVar12 = pSVar5.Length & 0xffffffff;
						do {
							x = pSVar5[uVar13];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar2) {
								if ((x == null) || (pSVar6 = System_Object.GetType(x), pSVar6 == null)) goto LAB_02adf6d8;
								pSVar7 =  (*(pSVar6.klass.vtable)._7_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._7_unknown.method);
								bVar2 = System_String.op_Equality(pSVar7,"PlayerModelNetwork");
								if (!bVar2) {
									pSVar6 = System_Object.GetType(x);
									if (pSVar6 == null) goto LAB_02adf6d8;
									pSVar7 =  (*(pSVar6.klass.vtable)._7_unknown.methodPtr) (pSVar6,(pSVar6.klass.vtable)._7_unknown.method);
									bVar2 = System_String.op_Equality(pSVar7,"LocalHandInput");
									if (!bVar2) goto LAB_02adf43c;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.DestroyImmediate(x);
							}
		LAB_02adf43c:
							uVar1 = (uint)pSVar5.Length;
							uVar12 = (ulong)uVar1;
							uVar13 = uVar13 + 1;
						} while ((long)uVar13 < (long)(int)uVar1);
					}
					pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
					if (pUVar4 != null) {
						UnityEngine_Transform.SetParent(pUVar4,pUStack_90,true);
						pIVar8 = UnityEngine_GameObject.GetComponent<object>(pUVar3, Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
						pSVar7 = System_Int32.ToString((int)&iStack_74);
						pSVar7 = System_String.Concat("Head",pSVar7);
						if ((Wardraft_Dev_RagdollSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_RagdollSelfTest_TypeInfo);
						}
						pIVar9 =  Wardraft_Dev_RagdollSelfTest.<MakeModel>g__T_17_0(0,0x3ee66666,0,pSVar7,&pUStack_90);
						if (pIVar8 != null) {
							pIVar8[2].klass = pIVar9;
							func_0x026009b8();
							pSVar7 = System_Int32.ToString((int)&iStack_74);
							pSVar7 = System_String.Concat("LHand",pSVar7);
							pvVar10 = (void *)Wardraft_Dev_RagdollSelfTest.<MakeModel>g__T_17_0(0xbe99999a,0xbd4ccccd,0x3e99999a,pSVar7,&pUStack_90);
							pIVar8[2].monitor = pvVar10;
							func_0x026009b8();
							pSVar7 = System_Int32.ToString((int)&iStack_74);
							pSVar7 = System_String.Concat("RHand",pSVar7);
							pIVar9 =  Wardraft_Dev_RagdollSelfTest.<MakeModel>g__T_17_0(0x3e99999a,0xbd4ccccd,0x3e99999a,pSVar7,&pUStack_90);
							pIVar8[3].klass = pIVar9;
							func_0x026009b8(pIVar8 + 3,pIVar9);
							handle = Wardraft_Combat_PlayerCombatState_var;
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar6 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
							if (pSVar6 != null) {
								this =  (*(pSVar6.klass.vtable)._87_unknown.methodPtr) (pSVar6,"hideWhenDead",0x24, (pSVar6.klass.vtable)._87_unknown.method);
								pIVar8 = UnityEngine_GameObject.GetComponent<object>(pUVar3, Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
								value = func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
								if (this != null) {
									System_Reflection_FieldInfo.SetValue(this,pIVar8,value);
									UnityEngine_GameObject.SetActive(obj,true);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.Destroy(obj);
									pWVar11 =  UnityEngine_GameObject.GetComponent<object>(pUVar3, Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
									*state = pWVar11;
									func_0x026009b8(state,pWVar11);
									if (*state != null) {
										Wardraft_Combat_PlayerCombatState.Init(*state,0x0,iStack_74,false);
										return pUVar3;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02adf6d8:
		ThrowNullReferenceException();
	}

	private static float MeasureCurl(Transform hand, FingerCurl fingers, CorpseView corpse)
	{
		bool bVar1;
		long *plVar2;
		long lVar3;
		undefined8 uVar4;
		ulong uVar5;
		ulong uVar6;
		UnityEngine_Transform_array *pUVar7;
		UnityEngine_Transform_o *live;
		int iVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		double dVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;

		plVar2 = (long *)func_0x02600adc(UnityEngine_Transform_____TypeInfo,2);
		if ((fingers == null) || (plVar2 == (long *)0x0)) {
		LAB_02adfae4:
			ThrowNullReferenceException();
		}
		pUVar7 = fingers.index;
		if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) {
		LAB_02adfaec:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)plVar2[3] != 0) {
			plVar2[4] = (long)pUVar7;
			func_0x026009b8(plVar2 + 4,pUVar7);
			pUVar7 = fingers.grip;
			if ((pUVar7 != null) && (lVar3 = func_0x02600b70(pUVar7,*(undefined8 *)(*plVar2 + 0x40)), lVar3 == 0)) goto LAB_02adfaec;
			if (1 < *(uint *)(plVar2 + 3)) {
				plVar2[5] = (long)pUVar7;
				func_0x026009b8(plVar2 + 5,pUVar7);
				if (0 < (int)plVar2[3]) {
					uVar9 = 0;
					iVar8 = 0;
					uVar5 = plVar2[3] & 0xffffffff;
					fVar19 = 0.0;
					do {
						if (uVar5 <= uVar9) goto LAB_02adfae8;
						lVar3 = plVar2[uVar9 + 4];
						if ((lVar3 != 0) && (0 < (int)*(ulong *)(lVar3 + 0x18))) {
							uVar5 = 0;
							uVar6 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
							do {
								if (uVar6 <= uVar5) goto LAB_02adfae8;
								live = *(UnityEngine_Transform_o **)(lVar3 + 0x20 + uVar5 * 8);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(corpse,null);
								if (bVar1) {
									if (corpse == null) goto LAB_02adfae4;
									live = Wardraft_Combat_CorpseView.MapBone(corpse,live);
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Equality(live,null);
								if (!bVar1) {
									if (hand == null) goto LAB_02adfae4;
									UVar20 = UnityEngine_Transform.get_up(hand);
									fVar17 = UVar20.z;
									fVar14 = UVar20.y;
									fVar10 = UVar20.x;
									if (live == null) goto LAB_02adfae4;
									UVar20 = UnityEngine_Transform.get_up(live);
									fVar18 = UVar20.z;
									fVar15 = UVar20.y;
									fVar11 = UVar20.x;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar12 = SQRT((fVar17 * fVar17 + fVar10 * fVar10 + fVar14 * fVar14) * (fVar18 * fVar18 + fVar11 * fVar11 + fVar15 * fVar15));
									fVar16 = 0.0;
									if (1e-15 <= fVar12) {
										fVar12 = (fVar17 * fVar18 + fVar10 * fVar11 + fVar14 * fVar15) / fVar12;
										if (fVar12 < -1.0) {
											fVar12 = -1.0;
										}
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										dVar13 = (double)FUN_05699c10((double)fVar12);
										fVar16 = (float)dVar13 * 57.29578;
									}
									fVar19 = fVar19 + fVar16;
									iVar8 = iVar8 + 1;
								}
								uVar6 = (ulong)*(uint *)(lVar3 + 0x18);
								uVar5 = uVar5 + 1;
							} while ((long)uVar5 < (long)(int)*(uint *)(lVar3 + 0x18));
							uVar5 = (ulong)*(uint *)(plVar2 + 3);
						}
						uVar9 = uVar9 + 1;
					} while ((long)uVar9 < (long)(int)uVar5);
					if (0 < iVar8) {
						return fVar19 / (float)iVar8;
					}
				}
				return 0.0;
			}
		}
		LAB_02adfae8:
		ThrowIndexOutOfRangeException();
	}

	private static int ArmVertsInTorso(CorpseView c)
	{
		bool bVar1;
		uint uVar2;
		UnityEngine_SkinnedMeshRenderer_o *this;
		UnityEngine_Rigidbody_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Object_o *obj;
		UnityEngine_Vector3_array *pUVar3;
		UnityEngine_Mesh_o *__this_02;
		UnityEngine_BoneWeight_array *pUVar4;
		UnityEngine_Transform_array *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		int iVar7;
		int iVar8;
		ulong uVar9;
		UnityEngine_Transform_o *x;
		UnityEngine_Vector3_o UVar10;

		if (c != null) {
			this =  UnityEngine_Component.GetComponentInChildren<object>(c,  Method_UnityEngine_Component_GetComponentInChildren<SkinnedMeshRenderer>__);
			__this_00 = Wardraft_Combat_CorpseView.get_TorsoBody(c);
			if (__this_00 != null) {
				__this_01 = UnityEngine_Component.get_transform(__this_00);
				obj = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(obj);
				if ((this != null) && (UnityEngine_SkinnedMeshRenderer.BakeMesh(this,obj,true), obj != null)) {
					pUVar3 = UnityEngine_Mesh.get_vertices(obj);
					__this_02 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(this);
					if (__this_02 != null) {
						pUVar4 = UnityEngine_Mesh.get_boneWeights(__this_02);
						pUVar5 = UnityEngine_SkinnedMeshRenderer.get_bones(this);
						if (pUVar3 != null) {
							if ((int)pUVar3.Length < 1) {
								iVar8 = 0;
							}
							else {
								iVar8 = 0;
								uVar9 = 0;
								do {
									if (pUVar4 == null) goto LAB_02adfe28;
									if (*(uint *)(pUVar4 + 0x18) <= uVar9) {
		LAB_02adfe2c:
										ThrowIndexOutOfRangeException();
									}
									uVar2 = UnityEngine_BoneWeight.get_boneIndex0((pUVar4 + uVar9 * 0x20 + 0x20));
									if (pUVar5 == null) goto LAB_02adfe28;
									if ((uint)pUVar5.Length <= uVar2) goto LAB_02adfe2c;
									x = pUVar5[(int)uVar2];
									iVar7 = 0;
									pUVar6 = x;
									while( true ) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
										if (!bVar1) break;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(pUVar6, __this_01);
										if (!bVar1) break;
										if (pUVar6 == null) goto LAB_02adfe28;
										iVar7 = iVar7 + 1;
										pUVar6 = UnityEngine_Transform.get_parent(pUVar6);
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Equality(x,null);
									if ((2 < iVar7) && (!bVar1)) {
										pUVar6 = UnityEngine_Component.get_transform(this);
										if ((uint)pUVar3.Length <= uVar9) goto LAB_02adfe2c;
										if ((pUVar6 == null) || (UVar10 = UnityEngine_Transform.TransformPoint(pUVar6,pUVar3[uVar9].x,pUVar3[uVar9].y, pUVar3[uVar9].z), __this_01 == null)) goto LAB_02adfe28;
										UVar10 = UnityEngine_Transform.InverseTransformPoint(__this_01,UVar10);
										if ((0.02 < UVar10.y) && (UVar10.y < 0.24)) {
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if (SQRT(UVar10.x * UVar10.x + UVar10.z * UVar10.z) < 0.09) {
												iVar8 = iVar8 + 1;
											}
										}
									}
									uVar9 = uVar9 + 1;
								} while ((long)uVar9 < (long)(int)pUVar3.Length);
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(obj);
							return iVar8;
						}
					}
				}
			}
		}
		LAB_02adfe28:
		ThrowNullReferenceException();
	}

	private static bool NoScriptsOnCorpse(CorpseView c, out string info)
	{
		uint uVar1;
		UnityEngine_Joint_c UVar2;
		UnityEngine_Joint_c UVar3;
		byte bVar4;
		bool bVar5;
		System_Object_array *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		System_String_o *pSVar8;
		System_Type_o *pSVar9;
		UnityEngine_Object_o *x;
		System_String_array *values;
		ulong uVar10;
		UnityEngine_Object_c *pUVar11;
		UnityEngine_Object_o *x_00;
		ulong uVar12;

		*info = "";
		func_0x026009b8(info,"");
		if ((c != null) && (pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(c,true,  Method_UnityEngine_Component_GetComponentsInChildren<Component>__), pSVar6 != null)) {
			if (0 < (int)pSVar6.Length) {
				uVar12 = 0;
				uVar10 = pSVar6.Length & 0xffffffff;
				do {
					if (uVar10 <= uVar12) goto LAB_02ae03d4;
					x_00 = pSVar6[uVar12];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(x_00,null);
					if (!bVar5) {
						if (x_00 == null) goto LAB_02ae03d8;
						pUVar11 = x_00.klass;
						UVar2 = (UnityEngine_Joint_c)(pUVar11._2).naturalAligment;
						UVar3 = (UnityEngine_Joint_c)(UnityEngine_Transform_TypeInfo._2).naturalAligment;
						if (((((((byte)UVar2 < (byte)UVar3) || ((pUVar11._2).typeHierarchy[(ulong)(byte)UVar3 - 1] != UnityEngine_Transform_TypeInfo)) && ((UVar3 = (UnityEngine_Joint_c) (Wardraft_Combat_CorpseView_TypeInfo._2).naturalAligment, (byte)UVar2 < (byte)UVar3 || ((pUVar11._2).typeHierarchy[(ulong)(byte)UVar3 - 1] != Wardraft_Combat_CorpseView_TypeInfo)))) && ((UVar3 = (UnityEngine_Joint_c)(UnityEngine_Rigidbody_TypeInfo._2).naturalAligment, (byte)UVar2 < (byte)UVar3 || ((pUVar11._2).typeHierarchy[(ulong)(byte)UVar3 - 1] != UnityEngine_Rigidbody_TypeInfo)))) && ((UVar3 = (UnityEngine_Joint_c)(UnityEngine_Collider_TypeInfo._2).naturalAligment, (byte)UVar2 < (byte)UVar3 || ((pUVar11._2).typeHierarchy[(ulong)(byte)UVar3 - 1] != UnityEngine_Collider_TypeInfo)))) && ((((byte)UVar2 < (byte)UnityEngine_Joint_TypeInfo[0x130] || ((pUVar11._2).typeHierarchy[(ulong)(byte)UnityEngine_Joint_TypeInfo[0x130] - 1] != UnityEngine_Joint_TypeInfo)) && ((UVar3 = (UnityEngine_Joint_c) (UnityEngine_SkinnedMeshRenderer_TypeInfo._2).naturalAligment, (byte)UVar2 < (byte)UVar3 || ((pUVar11._2).typeHierarchy[(ulong)(byte)UVar3 - 1] != UnityEngine_SkinnedMeshRenderer_TypeInfo)))))) {
							pUVar7 = UnityEngine_Component.get_transform(x_00);
							if (pUVar7 == null) goto LAB_02ae03d8;
							pSVar8 = UnityEngine_Object.get_name(pUVar7);
							bVar5 = System_String.op_Equality(pSVar8,"Wound");
							if (!bVar5) {
								pUVar7 = UnityEngine_Component.get_transform(x_00);
								if (pUVar7 == null) goto LAB_02ae03d8;
								pUVar7 = UnityEngine_Transform.get_parent(pUVar7);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar5 = UnityEngine_Object.op_Inequality(pUVar7,null);
								if (bVar5) {
									pUVar7 = UnityEngine_Component.get_transform(x_00);
									if ((pUVar7 == null) || (pUVar7 = UnityEngine_Transform.get_parent(pUVar7), pUVar7 == null)) goto LAB_02ae03d8;
									pSVar8 = UnityEngine_Object.get_name(pUVar7);
									bVar5 = System_String.op_Equality(pSVar8,"Wound");
									if (bVar5) goto LAB_02adfff0;
								}
								pSVar9 = System_Object.GetType(x_00);
								if (pSVar9 == null) goto LAB_02ae03d8;
								pSVar8 =  (*(pSVar9.klass.vtable)._24_unknown.methodPtr) (pSVar9,(pSVar9.klass.vtable)._24_unknown.method);
								bVar5 = System_String.op_Equality(pSVar8,"Wardraft.Cosmetics");
								if (!bVar5) {
									pUVar11 = x_00.klass;
									bVar4 = (UnityEngine_MeshRenderer_TypeInfo._2).naturalAligment;
									if (((bVar4 <= (pUVar11._2).naturalAligment) && ((pUVar11._2).typeHierarchy[(ulong)bVar4 - 1] == UnityEngine_MeshRenderer_TypeInfo)) || (pUVar11 == UnityEngine_MeshFilter_TypeInfo)) {
										x =  UnityEngine_Component.GetComponentInParent<object>(x_00,  Method_UnityEngine_Component_GetComponentInParent<CosmeticPiece>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar5 = UnityEngine_Object.op_Inequality(x,null);
										if (bVar5) goto LAB_02adfff0;
									}
									values = func_0x02600adc(string___TypeInfo,5);
									if (values == null) goto LAB_02ae03d8;
									if ((int)values.Length == 0) {
		LAB_02ae03d4:
										ThrowIndexOutOfRangeException();
									}
									values[0] = *info;
									func_0x026009b8(values.m_Items);
									if ((uint)values.Length < 2) goto LAB_02ae03d4;
									values[1] = " ";
									func_0x026009b8();
									pSVar9 = System_Object.GetType(x_00);
									if (pSVar9 == null) goto LAB_02ae03d8;
									pSVar8 =  (*(pSVar9.klass.vtable)._7_unknown.methodPtr) (pSVar9,(pSVar9.klass.vtable)._7_unknown.method);
									if ((uint)values.Length < 3) goto LAB_02ae03d4;
									values[2] = pSVar8;
									func_0x026009b8(values.m_Items + 2,pSVar8);
									if ((uint)values.Length < 4) goto LAB_02ae03d4;
									values[3] = " on ";
									func_0x026009b8(values.m_Items + 3);
									pSVar8 = UnityEngine_Object.get_name(x_00);
									if ((uint)values.Length < 5) goto LAB_02ae03d4;
									values[4] = pSVar8;
									func_0x026009b8();
									pSVar8 = System_String.Concat(values);
									*info = pSVar8;
									func_0x026009b8(info,pSVar8);
								}
							}
						}
					}
		LAB_02adfff0:
					uVar1 = (uint)pSVar6.Length;
					uVar10 = (ulong)uVar1;
					uVar12 = uVar12 + 1;
				} while ((long)uVar12 < (long)(int)uVar1);
			}
			if (*info != null) {
				return (*info)._stringLength == 0;
			}
		}
		LAB_02ae03d8:
		ThrowNullReferenceException();
	}

	private static Dictionary<Transform, Quaternion> SnapshotNonPhysicsBones(CorpseView c)
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *x;
		System_String_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *__this_01;
		uint uVar4;
		UnityEngine_Quaternion_o value;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<Transform,_Quaternion>_TypeInfo, method);
		System_Collections_Generic_Dictionary<object,_Quaternion>.ctor(this, Method_System_Collections_Generic_Dictionary<Transform,_Quaternion>__ctor__);
		if ((c != null) && (pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(c,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar4 = 0;
				do {
					__this_01 = pSVar3[(int)uVar4];
					if (__this_01 == null) goto LAB_02ae0588;
					x =  UnityEngine_Component.GetComponent<object>(__this_01, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (bVar2) {
						__this_00 = UnityEngine_Object.get_name(__this_01);
						if (__this_00 == null) goto LAB_02ae0588;
						bVar2 = System_String.StartsWith(__this_00,"Bone");
						if (bVar2) {
							value = UnityEngine_Transform.get_localRotation(__this_01);
							if (this == null) goto LAB_02ae0588;
							System_Collections_Generic_Dictionary<object,_Quaternion>.set_Item(this,__this_01,value,  Method_System_Collections_Generic_Dictionary<Transform,_Quaternion>_set_Item__);
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return this;
		}
		LAB_02ae0588:
		ThrowNullReferenceException();
	}

	private static bool UnchangedBones(Dictionary<Transform, Quaternion> d, out string info)
	{
		undefined8 this;
		float fVar1;
		float fVar2;
		float fVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_String_o *str0;
		float fVar6;
		UnityEngine_Quaternion_o UVar7;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_e0;
		undefined8 uStack_b8;
		undefined1 auStack_b0 [24];
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;

		uStack_98 = 0x0;
		auStack_b0._16_8_ = 0x0;
		uStack_88 = 0;
		uStack_90._0_4_ = 0.0;
		uStack_90._4_4_ = 0.0;
		auStack_b0._8_4_ = 0;
		auStack_b0._12_4_ = 0;
		auStack_b0._0_8_ = 0x0;
		*info = "";
		func_0x026009b8(info,"");
		if (d != null) {
			System_Collections_Generic_Dictionary<object,_Quaternion>.GetEnumerator(&SStack_e0,d,  Method_System_Collections_Generic_Dictionary<Transform,_Quaternion>_GetEnumerator__);
			auStack_b0._8_4_ = SStack_e0._version;
			auStack_b0._12_4_ = SStack_e0._index;
			auStack_b0._0_8_ = SStack_e0._dictionary;
			uStack_98 = SStack_e0._current.value;
			auStack_b0._16_8_ = SStack_e0._current.key;
			uStack_88 = uStack_b8;
			uStack_90._0_4_ = (float)SStack_e0._getEnumeratorRetType;
			uStack_90._4_4_ = (float)SStack_e0._36_4_;
			while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_Quaternion>.MoveNext( auStack_b0,  Method_System_Collections_Generic_Dictionary_Enumerator<Transform,_Quaternion>_MoveNext__), this = auStack_b0._16_8_, bVar4) {
				fVar6 = (float)uStack_98;
				fVar1 = uStack_98._4_4_;
				fVar2 = (float)uStack_90;
				fVar3 = uStack_90._4_4_;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(this,null);
				if (bVar4) {
					UVar7 = UnityEngine_Transform.get_localRotation(this);
					fVar6 = (float)NEON_fminnm(ABS(fVar3 * UVar7.w + fVar2 * UVar7.z + fVar6 * UVar7.x + fVar1 * UVar7.y), 0x3f800000);
					if ((fVar6 <= 0.999999) && (fVar6 = (float)func_0x05699b20(), 0.01 < (fVar6 + fVar6) * 57.29578)) {
						str0 = *info;
						pSVar5 = UnityEngine_Object.get_name(this);
						pSVar5 = System_String.Concat(str0," ",pSVar5);
						*info = pSVar5;
						func_0x026009b8(info);
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_Quaternion>.Dispose(auStack_b0,  Method_System_Collections_Generic_Dictionary_Enumerator<Transform,_Quaternion>_Dispose__);
			if (*info != null) {
				return (*info)._stringLength == 0;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(RagdollSelfTest.<LimitWatch>d__23))]
	private IEnumerator LimitWatch(CorpseView corpse, float seconds, string label)
	{
		Wardraft_Dev_RagdollSelfTest__LimitWatch_d__23_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RagdollSelfTest_<LimitWatch>d__23_TypeInfo);
		Wardraft_Dev_RagdollSelfTest_<LimitWatch>d__23.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.corpse = corpse;
			func_0x026009b8(&__this_00.corpse,corpse);
			__this_00.seconds = seconds;
			__this_00.label = label;
			func_0x026009b8(&__this_00.label,label);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(RagdollSelfTest.<CleanFallChecks>d__24))]
	private IEnumerator CleanFallChecks(PlayerCombatState state, PlayerModelRig rig, Vector3 shot, float floorTop, string label, float watch = 1.6)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_RagdollSelfTest_<CleanFallChecks>d__24_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		__this_00[1].monitor = state;
		func_0x026009b8(&__this_00[1].monitor,state);
		__this_00[3].klass = rig;
		func_0x026009b8(__this_00 + 3,rig);
		*(float *)&__this_00[1].field_0x10 = shot.x;
		*(float *)&__this_00[1].field_0x14 = shot.y;
		*(float *)&__this_00[2].klass = shot.z;
		*(float *)((long)&__this_00[3].monitor + 4) = floorTop;
		*(System_String_o **)&__this_00[2].field_0x10 = label;
		func_0x026009b8(&__this_00[2].field_0x10,label);
		*(float *)&__this_00[3].monitor = watch;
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
		Wardraft_Dev_RagdollSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_RagdollSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_RagdollSelfTest_TypeInfo.static_fields;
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
	internal static Transform <MakeModel>g__T|17_0(string n, Vector3 local, ref RagdollSelfTest.<>c__DisplayClass17_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,*param_5,false);
			value.x = param_1 + *(float *)(param_5 + 1);
			value.y = param_2 + *(float *)((long)param_5 + 0xc);
			value.z = param_3 + *(float *)(param_5 + 2);
			UnityEngine_Transform.set_position(__this_00,value);
			return __this_00;
		}
		ThrowNullReferenceException();
	}
}

