// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[DefaultExecutionOrder(32000)]
private class WinterBoundarySweepTest.Watcher : MonoBehaviour // TypeDefIndex: 1544
{
	// Fields
	public WinterBoundarySweepTest t; // 0x20
	public bool active; // 0x28
	public float worstFace; // 0x2C
	public float highestNearWall; // 0x30
	public int barrierTouchFrames; // 0x34
	public int handInBarrierFrames; // 0x38
	public int frames; // 0x3C

	// Methods

	private void LateUpdate()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Dev_WinterBoundarySweepTest_o *pWVar4;
		GorillaLocomotion_Player_o *pGVar5;
		Wardraft_Maps_MapDefinition_o *pWVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;

		if (this.active == false) {
			return;
		}
		if (this.t != null) {
			pWVar6 = this.t.map;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
			if (bVar1) {
				return;
			}
			this.frames = this.frames + 1;
			if ((this.t != null) && (pUVar3 = this.t.head, pUVar3 != null)) {
				UVar9 = UnityEngine_Transform.get_position(pUVar3);
				if ((this.t != null) && (pWVar6 = this.t.map, pWVar6 != null)) {
					fVar7 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar6.area,UVar9);
					fVar8 = this.worstFace;
					if (fVar7 <= this.worstFace) {
						fVar8 = fVar7;
					}
					this.worstFace = fVar8;
					if (0.45 <= fVar7) {
						pWVar4 = this.t;
						if (pWVar4 == null) goto LAB_02b6835c;
					}
					else {
						pWVar4 = this.t;
						if (pWVar4 == null) goto LAB_02b6835c;
						fVar7 = UVar9.y - pWVar4.wallTop;
						fVar8 = this.highestNearWall;
						if (this.highestNearWall <= fVar7) {
							fVar8 = fVar7;
						}
						this.highestNearWall = fVar8;
					}
					if ((pWVar4.loco != null) && (pUVar3 = pWVar4.loco.leftHandFollower, pUVar3 != null)) {
						UVar9 = UnityEngine_Transform.get_position(pUVar3);
						if ((this.t != null) && (pGVar5 = this.t.loco, pGVar5 != null)) {
							Wardraft_Dev_WinterBoundarySweepTest_Watcher.Probe(this,UVar9,pGVar5.wasLeftHandTouching,method_00);
							if (((this.t != null) && (pGVar5 = this.t.loco, pGVar5 != null)) && (pUVar3 = pGVar5.rightHandFollower, pUVar3 != null)) {
								UVar9 = UnityEngine_Transform.get_position(pUVar3);
								if ((this.t != null) && (pGVar5 = this.t.loco, pGVar5 != null)) {
									bVar1 = pGVar5.wasRightHandTouching;
									pWVar4 = this.t;
									if (pWVar4 == null) {
		LAB_02b68464:
										ThrowNullReferenceException();
									}
									if (pWVar4.wallTop + 0.9 <= UVar9.y) {
										if (pWVar4.map == null) goto LAB_02b68464;
										fVar8 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar4.map.area,UVar9);
										if (fVar8 <= 0.05) {
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Physics.CheckSphere(UVar9,0.12,1,1);
											if ((!bVar2) && (this.handInBarrierFrames = this.handInBarrierFrames + 1, (bVar1 & 1U) != 0)) {
												this.barrierTouchFrames = this.barrierTouchFrames + 1;
											}
										}
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02b6835c:
		ThrowNullReferenceException();
	}

	private void Probe(Vector3 hand, bool touching)
	{
		bool bVar1;
		Wardraft_Dev_WinterBoundarySweepTest_o *pWVar2;
		float fVar3;

		pWVar2 = this.t;
		if (pWVar2 != null) {
			if (pWVar2.wallTop + 0.9 <= hand.y) {
				if (pWVar2.map == null) goto LAB_02b68464;
				fVar3 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar2.map.area,hand);
				if (fVar3 <= 0.05) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Physics.CheckSphere(hand,0.12,1,1);
					if ((!bVar1) && (this.handInBarrierFrames = this.handInBarrierFrames + 1, touching)) {
						this.barrierTouchFrames = this.barrierTouchFrames + 1;
					}
				}
			}
			return;
		}
		LAB_02b68464:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.worstFace = 3.4028235e+38;
		this.highestNearWall = -3.4028235e+38;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterBoundarySweepTest.<>c__DisplayClass25_0 // TypeDefIndex: 1545
{
	// Fields
	public float rise; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunAll>b__0(float r)
	{
		this.rise = r;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterBoundarySweepTest.<>c__DisplayClass25_1 // TypeDefIndex: 1546
{
	// Fields
	public float rise; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunAll>b__1(float r)
	{
		this.rise = r;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterBoundarySweepTest.<>c__DisplayClass27_0 // TypeDefIndex: 1547
{
	// Fields
	public CombatNetwork core; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal string <WireTest>b__0(int a)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Combat_PlayerNames_c *pWVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_Dictionary_int__object__o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_PlayerNames_StaticFields *pWVar6;
		System_Func_int__string__o *pSVar7;
		System_String_o *pSStack_40;
		System_String_o *apSStack_38 [2];
		int iStack_24;

		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		iStack_24 = a;
		pSStack_40 = 0x0;
		apSStack_38[0] = 0x0;
		if (a < 1) {
			return "PLAYER";
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar2 = Wardraft_Combat_PlayerNames.IsLocal(a,method_00);
		if (bVar2) {
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
			if (pSVar4 != null) {
				pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
				return pSVar4;
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_PlayerNames.cacheVersion;
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
		pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		if (iVar1 != pWVar6._Version_k__BackingField) {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
			}
			if (pWVar6.cache == null) goto LAB_02c1b568;
			System_Collections_Generic_Dictionary<int,_object>.Clear(pWVar6.cache,  Method_System_Collections_Generic_Dictionary<int,_string>_Clear__);
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			Wardraft_Combat_PlayerNames.cacheVersion = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		}
		pSVar5 = pWVar3.static_fields.cache;
		if (pSVar5 != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,a,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
			if (bVar2) {
				return apSStack_38[0];
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_PlayerNames.Custom;
			if (pSVar7 == null) {
				pSVar4 = 0x0;
			}
			else {
				pSVar4 =  (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,iStack_24,pSVar7.method);
			}
			apSStack_38[0] = Wardraft_Player_NameRules.Display(pSVar4);
			if (apSStack_38[0] == null) {
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Combat_PlayerNames.departed;
				if (pSVar5 == null) goto LAB_02c1b568;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)&pSStack_40,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
				if (bVar2) {
					apSStack_38[0] = Wardraft_Player_NameRules.Display(pSStack_40);
				}
				if (apSStack_38[0] == null) {
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
					if (pSVar5 == null) goto LAB_02c1b568;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
					if (!bVar2) {
						pSVar4 = System_Int32.ToString((int)&iStack_24);
						apSStack_38[0] = System_String.Concat("PLAYER ",pSVar4);
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
						}
						pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
						if (pSVar5 == null) goto LAB_02c1b568;
						System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
					}
				}
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Combat_PlayerNames.cache;
			if (pSVar5 != null) {
				System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
				return apSStack_38[0];
			}
		}
		LAB_02c1b568:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterBoundarySweepTest.<Approach>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1548
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 toWall; // 0x20
	public Transform hand; // 0x30
	public WinterBoundarySweepTest <>4__this; // 0x38
	public float side; // 0x40
	private Vector3 <r>5__2; // 0x44
	private float <d>5__3; // 0x50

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
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;

		iVar1 = this.__1__state;
		__this_00 = this.__4__this;
		if (iVar1 == 2) {
			fVar5 = this._d_5__3 + 0.012;
			this.__1__state = -1;
			this._d_5__3 = fVar5;
			if (1.3 <= fVar5) {
				return false;
			}
		}
		else {
			if (iVar1 != 1) {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				fVar5 = (this.toWall).y;
				fVar6 = (this.toWall).z;
				fVar13 = (this.toWall).x;
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar7 = (pUVar3.upVector).y;
				fVar12 = (pUVar3.upVector).z;
				fVar14 = (pUVar3.upVector).x;
				(this._r_5__2).x = fVar7 * fVar6 - fVar12 * fVar5;
				(this._r_5__2).y = fVar12 * fVar13 - fVar14 * fVar6;
				(this._r_5__2).z = fVar14 * fVar5 - fVar7 * fVar13;
				if ((__this_00 != null) && (__this_00.head != null)) {
					pUVar4 = this.hand;
					UVar23 = UnityEngine_Transform.get_position(__this_00.head);
					uVar19 = (this._r_5__2).x;
					uVar21 = (this._r_5__2).y;
					fVar6 = (this._r_5__2).z;
					fVar5 = this.side;
					if (pUVar4 != null) {
						uVar8 = (this.toWall).x;
						uVar10 = (this.toWall).y;
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar5 = fVar5 * 0.22;
						uVar15 = (pUVar3.downVector).x;
						uVar17 = (pUVar3.downVector).y;
						value.x = UVar23.x + (float)uVar19 * fVar5 + (float)uVar15 * 0.05 + (float)uVar8 * 0.15;
						value.z = UVar23.z + fVar6 * fVar5 + (pUVar3.downVector).z * 0.05 + (this.toWall).z * 0.15;
						value.y = UVar23.y + (float)uVar21 * fVar5 + (float)uVar17 * 0.05 + (float)uVar10 * 0.15;
						UnityEngine_Transform.set_position(pUVar4,value);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 1;
						return true;
					}
				}
				goto LAB_02b687e0;
			}
			this.__1__state = -1;
			this._d_5__3 = 0.15;
		}
		if (__this_00 != null) {
			bVar2 = Wardraft_Dev_WinterBoundarySweepTest.Touching(__this_00,this.hand,in_x2);
			if (bVar2) {
				return false;
			}
			if (__this_00.head != null) {
				pUVar4 = this.hand;
				UVar23 = UnityEngine_Transform.get_position(__this_00.head);
				uVar20 = (this._r_5__2).x;
				uVar22 = (this._r_5__2).y;
				fVar6 = (this._r_5__2).z;
				fVar5 = this.side;
				if (pUVar4 != null) {
					fVar7 = this._d_5__3;
					uVar9 = (this.toWall).x;
					uVar11 = (this.toWall).y;
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar16 = (pUVar3.downVector).x;
					uVar18 = (pUVar3.downVector).y;
					fVar5 = fVar5 * 0.22;
					value_00.x = UVar23.x + (float)uVar20 * fVar5 + (float)uVar16 * 0.05 + (float)uVar9 * fVar7;
					value_00.z = UVar23.z + fVar6 * fVar5 + (pUVar3.downVector).z * 0.05 + fVar7 * (this.toWall).z;
					value_00.y = UVar23.y + (float)uVar22 * fVar5 + (float)uVar18 * 0.05 + (float)uVar11 * fVar7;
					UnityEngine_Transform.set_position(pUVar4,value_00);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 2;
					return true;
				}
			}
		}
		LAB_02b687e0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<Approach>d__37_System_Collections_IEnumerator_Reset__);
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
private sealed class WinterBoundarySweepTest.<Attempt>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1549
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 wallRight; // 0x20
	public Vector3 wallLeft; // 0x2C
	public Vector3 groundPoint; // 0x38
	public WinterBoundarySweepTest <>4__this; // 0x48
	public float height; // 0x50
	public Action<float> rise; // 0x58
	private Vector3 <toWall>5__2; // 0x60
	private float <y0>5__3; // 0x6C
	private float <top>5__4; // 0x70
	private int <i>5__5; // 0x74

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
		uint uVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		bool bVar6;
		System_Collections_IEnumerator_o *pSVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		int iVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Combat_CombatNetwork_o *pWVar10;
		System_Action_float__o *pSVar11;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_00;
		UnityEngine_Rigidbody_o *__this_01;
		UnityEngine_Transform_o *pUVar12;
		GorillaLocomotion_Player_o *player;
		undefined8 uVar13;
		undefined4 uVar14;
		undefined8 in_d1;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined8 in_d2;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		float fVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		float fVar28;
		undefined4 uVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o targetOffset;
		UnityEngine_Vector3_o targetOffset_00;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o headPosition;

		uVar17 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar15 = (undefined4)((ulong)in_d1 >> 0x20);
		if (10 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			uVar24 = (this.wallRight).x;
			uVar26 = (this.wallRight).y;
			fVar25 = (this.wallRight).z;
			uVar27 = (this.wallLeft).x;
			uVar29 = (this.wallLeft).y;
			fVar31 = (this.wallLeft).z;
			fVar28 = (float)uVar24 + (float)uVar27;
			fVar30 = (float)uVar26 + (float)uVar29;
			fVar25 = fVar25 + fVar31;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = SQRT(fVar25 * fVar25 + fVar28 * fVar28 + fVar30 * fVar30);
			if (fVar31 <= 1e-05) {
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar13._0_4_ = (pUVar9.zeroVector).x;
				uVar13._4_4_ = (pUVar9.zeroVector).y;
				fVar25 = (pUVar9.zeroVector).z;
			}
			else {
				uVar13 = CONCAT44(fVar30 / fVar31,fVar28 / fVar31);
				fVar25 = fVar25 / fVar31;
			}
			(this._toWall_5__2).x = (float)(int)uVar13;
			(this._toWall_5__2).y = (float)(int)((ulong)uVar13 >> 0x20);
			(this._toWall_5__2).z = fVar25;
			fVar25 = (float)func_0x05699b90();
			if ((__this_00 == null) || (__this_00.map == null)) goto code_r0x02b68ff0;
			fVar28 = (this.groundPoint).x;
			fVar31 = (this.groundPoint).z;
			fVar30 = (__this_00.map.area).groundY + this.height + 1.5;
			Wardraft_Dev_WinterBoundarySweepTest.HandsHome(__this_00,method_01);
			if (this.height <= 0.0) {
				fVar28 = fVar28 - (this._toWall_5__2).x * 2.5;
				fVar30 = fVar30 - (this._toWall_5__2).y * 2.5;
				fVar31 = fVar31 - (this._toWall_5__2).z * 2.5;
			}
			if (__this_00.rb == null) goto code_r0x02b68ff0;
			bVar6 = UnityEngine_Rigidbody.get_isKinematic(__this_00.rb);
			if (bVar6) {
		code_r0x02b68ea4:
				__this_00.invalidAttempts = __this_00.invalidAttempts + 1;
			}
			else {
				if (__this_00.loco == null) goto code_r0x02b68ff0;
				bVar6 = UnityEngine_Behaviour.get_enabled(__this_00.loco);
				if (!bVar6) goto code_r0x02b68ea4;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar10 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				if (pWVar10 == null) goto code_r0x02b68ff0;
				if (pWVar10._LocalDead_k__BackingField != false) goto code_r0x02b68ea4;
			}
			player = __this_00.loco;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headPosition.y = fVar30;
			headPosition.x = fVar28;
			headPosition.z = fVar31;
			Wardraft_Player_LocomotionTeleport.TeleportHead(player,headPosition,fVar25 * 57.29578);
			if (__this_00.rb != null) {
				bVar6 = UnityEngine_Rigidbody.get_isKinematic(__this_00.rb);
				if (!bVar6) {
					__this_01 = __this_00.rb;
					if (__this_01 == null) goto code_r0x02b68ff0;
					UnityEngine_Rigidbody.set_velocity(__this_01,UnityEngine_Vector3.zeroVector);
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x02b68ff0;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 2;
			break;
		case 2:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.head == null)) goto code_r0x02b68ff0;
			UVar32 = UnityEngine_Transform.get_position(__this_00.head);
			fVar25 = this.height;
			this._y0_5__3 = UVar32.y;
			this._top_5__4 = UVar32.y;
			if (2.0 <= fVar25) {
				if (__this_00.map == null) goto code_r0x02b68ff0;
				if (fVar25 <= (__this_00.wallTop - (__this_00.map.area).groundY) + 0.5) {
					pSVar7 = Wardraft_Dev_WinterBoundarySweepTest.TopGrab(__this_00,this.wallRight,method_00);
					this.__2__current = pSVar7;
					func_0x026009b8(&this.__2__current,pSVar7);
					iVar8 = 3;
					break;
				}
			}
			goto code_r0x02b689d4;
		case 3:
			fVar25 = this.height;
			this.__1__state = -1;
		code_r0x02b689d4:
			if (0.0 < fVar25) {
		code_r0x02b68b60:
				this._i_5__5 = 0;
				if (__this_00 != null) {
					bVar6 = true;
		code_r0x02b68bb8:
					lVar2 = 0x28;
					if (!bVar6) {
						lVar2 = 0x34;
					}
					lVar3 = 0x24;
					if (!bVar6) {
						lVar3 = 0x30;
					}
					lVar4 = 0x20;
					if (!bVar6) {
						lVar4 = 0x2c;
					}
					lVar5 = 0x40;
					if (!bVar6) {
						lVar5 = 0x38;
					}
					UVar32.z = *(float *)((long)&this.klass + lVar2);
					UVar32.y = *(undefined4 *)((long)&this.klass + lVar3);
					UVar32.x = *(undefined4 *)((long)&this.klass + lVar4);
					fVar25 = 1.0;
					if (!bVar6) {
						fVar25 = -1.0;
					}
					pSVar7 = Wardraft_Dev_WinterBoundarySweepTest.Stroke(__this_00,*(UnityEngine_Transform_o **)((long)&__this_00.klass + lVar5),UVar32,fVar25,in_x2);
					this.__2__current = pSVar7;
					func_0x026009b8(&this.__2__current,pSVar7);
					iVar8 = 7;
					break;
				}
			}
			else if (__this_00 != null) {
				pSVar7 = Wardraft_Dev_WinterBoundarySweepTest.PlantOnFloor(__this_00,__this_00.right,0.25,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar8 = 4;
				break;
			}
		code_r0x02b68ff0:
			ThrowNullReferenceException();
		case 4:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02b68ff0;
			pUVar12 = __this_00.right;
			UVar32 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,pUVar12,in_x2);
			uVar18 = (this._toWall_5__2).x;
			uVar21 = (this._toWall_5__2).y;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar19 = (pUVar9.downVector).x;
			uVar22 = (pUVar9.downVector).y;
			targetOffset.x = UVar32.x + (float)uVar19 * 0.3 + (float)uVar18 * -0.35;
			targetOffset.z = (UVar32.z + (pUVar9.downVector).z * 0.3) - (this._toWall_5__2).z * 0.35;
			targetOffset.y = UVar32.y + (float)uVar22 * 0.3 + (float)uVar21 * -0.35;
			pSVar7 = Wardraft_Dev_WinterBoundarySweepTest.Move(__this_00,pUVar12,targetOffset,0.09,in_x2);
			this.__2__current = pSVar7;
			func_0x026009b8(&this.__2__current,pSVar7);
			iVar8 = 5;
			break;
		case 5:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02b68ff0;
			Wardraft_Dev_WinterBoundarySweepTest.HandsHome(__this_00,method);
			this._i_5__5 = 0;
		code_r0x02b68b28:
			if (__this_00.head != null) {
				fVar25 = this._top_5__4;
				UVar32 = UnityEngine_Transform.get_position(__this_00.head);
				fVar31 = UVar32.y;
				this.__2__current = 0x0;
				if (fVar25 <= fVar31) {
					fVar25 = fVar31;
				}
				this._top_5__4 = fVar25;
				func_0x026009b8(fVar25,CONCAT44(uVar15,fVar31),CONCAT44(uVar17,UVar32.z),&this.__2__current,0);
				iVar8 = 6;
				break;
			}
			goto code_r0x02b68ff0;
		case 6:
			this.__1__state = -1;
			iVar8 = this._i_5__5 + 1;
			this._i_5__5 = iVar8;
			if (iVar8 < 0x14) {
				if (__this_00 == null) goto code_r0x02b68ff0;
				goto code_r0x02b68b28;
			}
			goto code_r0x02b68b60;
		case 7:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.head == null)) goto code_r0x02b68ff0;
			fVar25 = this._top_5__4;
			UVar32 = UnityEngine_Transform.get_position(__this_00.head);
			if (fVar25 <= UVar32.y) {
				fVar25 = UVar32.y;
			}
			this._top_5__4 = fVar25;
			uVar1 = this._i_5__5 + 1;
			this._i_5__5 = uVar1;
			if (3 < (int)uVar1) {
				pSVar7 = Wardraft_Dev_WinterBoundarySweepTest.Approach(__this_00,__this_00.right,this.wallRight,1.0,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar8 = 8;
				break;
			}
			bVar6 = (uVar1 & 1) == 0;
			goto code_r0x02b68bb8;
		case 8:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02b68ff0;
			pUVar12 = __this_00.right;
			UVar32 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,pUVar12,in_x2);
			uVar20 = (this.wallRight).x;
			uVar23 = (this.wallRight).y;
			fVar25 = (this.wallRight).z;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar14 = (pUVar9.downVector).x;
			uVar16 = (pUVar9.downVector).y;
			targetOffset_00.x = UVar32.x + (float)uVar20 * 0.06 + (float)uVar14 * 0.32;
			targetOffset_00.z = UVar32.z + fVar25 * 0.06 + (pUVar9.downVector).z * 0.32;
			targetOffset_00.y = UVar32.y + (float)uVar23 * 0.06 + (float)uVar16 * 0.32;
			pSVar7 = Wardraft_Dev_WinterBoundarySweepTest.Move(__this_00,pUVar12,targetOffset_00,0.08,in_x2);
			this.__2__current = pSVar7;
			func_0x026009b8(&this.__2__current,pSVar7);
			iVar8 = 9;
			break;
		case 9:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02b68ff0;
			Wardraft_Dev_WinterBoundarySweepTest.HandsHome(__this_00,method);
			this._i_5__5 = 0;
			goto code_r0x02b68d3c;
		case 10:
			this.__1__state = -1;
			iVar8 = this._i_5__5 + 1;
			this._i_5__5 = iVar8;
			if (0x27 < iVar8) {
				pSVar11 = this.rise;
				if (pSVar11 != null) {
					fVar25 = this._top_5__4 - this._y0_5__3;
					if (fVar25 <= 0.0) {
						fVar25 = 0.0;
					}
					(*(code *)pSVar11.invoke_impl)(fVar25,pSVar11.method_code,pSVar11.method);
					return false;
				}
				goto code_r0x02b68ff0;
			}
			if (__this_00 == null) goto code_r0x02b68ff0;
		code_r0x02b68d3c:
			if (__this_00.head != null) {
				fVar25 = this._top_5__4;
				UVar32 = UnityEngine_Transform.get_position(__this_00.head);
				fVar31 = UVar32.y;
				this.__2__current = 0x0;
				if (fVar25 <= fVar31) {
					fVar25 = fVar31;
				}
				this._top_5__4 = fVar25;
				func_0x026009b8(fVar25,CONCAT44(uVar15,fVar31),CONCAT44(uVar17,UVar32.z),&this.__2__current,0);
				iVar8 = 10;
				break;
			}
			goto code_r0x02b68ff0;
		}
		this.__1__state = iVar8;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<Attempt>d__28_System_Collections_IEnumerator_Reset__);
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
private sealed class WinterBoundarySweepTest.<Move>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1550
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterBoundarySweepTest <>4__this; // 0x20
	public Transform hand; // 0x28
	public float seconds; // 0x30
	public Vector3 targetOffset; // 0x34
	private Vector3 <from>5__2; // 0x40
	private float <t>5__3; // 0x4C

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
		MethodInfo *in_x2;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		float fVar1;
		float fVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;

		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			fVar2 = this._t_5__3;
			this.__1__state = -1;
			if (1.0 <= fVar2) {
				return false;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (__this_00 == null) goto LAB_02b69170;
			UVar7 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,this.hand,in_x2);
			fVar2 = 0.0;
			(this._from_5__2).x = UVar7.x;
			(this._from_5__2).y = UVar7.y;
			(this._from_5__2).z = UVar7.z;
			this._t_5__3 = 0.0;
		}
		fVar1 = UnityEngine_Time.get_deltaTime();
		fVar2 = fVar2 + fVar1 / this.seconds;
		if (1.0 < fVar2) {
			fVar2 = 1.0;
		}
		this._t_5__3 = fVar2;
		if ((__this_00 != null) && (__this_00.head != null)) {
			__this_01 = this.hand;
			UVar7 = UnityEngine_Transform.get_position(__this_00.head);
			fVar2 = this._t_5__3;
			if (fVar2 < 0.0) {
				fVar2 = 0.0;
			}
			if (__this_01 != null) {
				uVar3 = (this._from_5__2).x;
				uVar4 = (this._from_5__2).y;
				fVar1 = (this._from_5__2).z;
				uVar5 = (this.targetOffset).x;
				uVar6 = (this.targetOffset).y;
				value.x = UVar7.x + (float)uVar3 + ((float)uVar5 - (float)uVar3) * fVar2;
				value.z = UVar7.z + fVar1 + fVar2 * ((this.targetOffset).z - fVar1);
				value.y = UVar7.y + (float)uVar4 + ((float)uVar6 - (float)uVar4) * fVar2;
				UnityEngine_Transform.set_position(__this_01,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_02b69170:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<Move>d__35_System_Collections_IEnumerator_Reset__);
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
private sealed class WinterBoundarySweepTest.<PlantOnFloor>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1551
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterBoundarySweepTest <>4__this; // 0x20
	public float side; // 0x28
	public Transform hand; // 0x30
	private Vector3 <off>5__2; // 0x38
	private float <d>5__3; // 0x44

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
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		int iVar3;
		float fVar4;
		undefined8 uVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		float fVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;

		iVar3 = this.__1__state;
		bVar1 = false;
		if (iVar3 == 2) {
			iVar3 = -1;
			goto LAB_02b69590;
		}
		__this_00 = this.__4__this;
		if (iVar3 == 1) {
			fVar11 = this._d_5__3 + 0.01;
			this.__1__state = -1;
			this._d_5__3 = fVar11;
			if (fVar11 < 2.2) {
				if (__this_00 == null) goto LAB_02b695b4;
				goto LAB_02b6944c;
			}
		LAB_02b6945c:
			__this_01 = this.hand;
			if (__this_01 == null) {
		LAB_02b695b4:
				ThrowNullReferenceException();
			}
			UVar19 = UnityEngine_Transform.get_position(__this_01);
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			iVar3 = 2;
			uVar9 = (pUVar2.downVector).x;
			uVar10 = (pUVar2.downVector).y;
			uVar5 = CONCAT44(UVar19.y + (float)uVar10 * 0.01,UVar19.x + (float)uVar9 * 0.01);
			fVar11 = UVar19.z + (pUVar2.downVector).z * 0.01;
		}
		else {
			if (iVar3 != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.head == null)) goto LAB_02b695b4;
			UVar19 = UnityEngine_Transform.get_forward(__this_00.head);
			fVar15 = UVar19.z;
			fVar12 = UVar19.y;
			fVar11 = UVar19.x;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar18 = (pUVar2.upVector).x;
			fVar17 = (pUVar2.upVector).y;
			fVar16 = (pUVar2.upVector).z;
			fVar4 = fVar16 * fVar16 + fVar18 * fVar18 + fVar17 * fVar17;
			if (UnityEngine_Mathf.Epsilon <= fVar4) {
				fVar6 = fVar15 * fVar16 + fVar11 * fVar18 + fVar12 * fVar17;
				fVar11 = fVar11 - (fVar18 * fVar6) / fVar4;
				fVar12 = fVar12 - (fVar17 * fVar6) / fVar4;
				fVar15 = fVar15 - (fVar16 * fVar6) / fVar4;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar16 = SQRT(fVar15 * fVar15 + fVar11 * fVar11 + fVar12 * fVar12);
			if (fVar16 <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar11 = (pUVar2.zeroVector).x;
				fVar12 = (pUVar2.zeroVector).y;
				fVar15 = (pUVar2.zeroVector).z;
			}
			else {
				fVar11 = fVar11 / fVar16;
				fVar12 = fVar12 / fVar16;
				fVar15 = fVar15 / fVar16;
			}
			fVar4 = this.side;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar16 = (pUVar2.upVector).x;
			fVar17 = (pUVar2.upVector).y;
			fVar18 = (pUVar2.upVector).z;
			this._d_5__3 = 0.0;
			(this._off_5__2).x = fVar11 * 0.25 + fVar4 * (fVar15 * fVar17 - fVar12 * fVar18);
			(this._off_5__2).y = fVar12 * 0.25 + fVar4 * (fVar11 * fVar18 - fVar15 * fVar16);
			(this._off_5__2).z = fVar15 * 0.25 + (fVar12 * fVar16 - fVar11 * fVar17) * fVar4;
		LAB_02b6944c:
			bVar1 = Wardraft_Dev_WinterBoundarySweepTest.Touching(__this_00,this.hand,in_x2);
			if (bVar1) goto LAB_02b6945c;
			if (__this_00.head == null) goto LAB_02b695b4;
			__this_01 = this.hand;
			UVar19 = UnityEngine_Transform.get_position(__this_00.head);
			uVar13 = (this._off_5__2).x;
			uVar14 = (this._off_5__2).y;
			fVar11 = (this._off_5__2).z;
			if (__this_01 == null) goto LAB_02b695b4;
			fVar12 = this._d_5__3;
			iVar3 = 1;
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar7 = (pUVar2.downVector).x;
			uVar8 = (pUVar2.downVector).y;
			fVar11 = UVar19.z + fVar11 + fVar12 * (pUVar2.downVector).z;
			uVar5 = CONCAT44(UVar19.y + (float)uVar14 + (float)uVar8 * fVar12, UVar19.x + (float)uVar13 + (float)uVar7 * fVar12);
		}
		UVar19.z = fVar11;
		UVar19.x = (float)(int)uVar5;
		UVar19.y = (float)(int)((ulong)uVar5 >> 0x20);
		UnityEngine_Transform.set_position(__this_01,UVar19);
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		bVar1 = true;
		LAB_02b69590:
		this.__1__state = iVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<PlantOnFloor>d__39_System_Collections_IEnumerator_Reset__);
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
private sealed class WinterBoundarySweepTest.<RunAll>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1552
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterBoundarySweepTest <>4__this; // 0x20
	private WinterBoundarySweepTest.<>c__DisplayClass25_0 <>8__1; // 0x28
	private WinterBoundarySweepTest.<>c__DisplayClass25_1 <>8__2; // 0x30
	private BoundaryBarrierZone <zone>5__2; // 0x38
	private int <oldTarget>5__3; // 0x40
	private int <oldVsync>5__4; // 0x44
	private MapBoundsGuard <guard>5__5; // 0x48
	private BarbedWireHazard <hazardOff>5__6; // 0x50
	private PlayableArea <A>5__7; // 0x58
	private float[] <along>5__8; // 0x78
	private int <runs>5__9; // 0x80
	private int <putBacks0>5__10; // 0x84
	private int <before>5__11; // 0x88
	private float <t0>5__12; // 0x8C
	private float[] <>7__wrap12; // 0x90
	private int <>7__wrap13; // 0x98
	private float <h>5__15; // 0x9C
	private float <maxRise>5__16; // 0xA0
	private int <side>5__17; // 0xA4
	private float[] <>7__wrap17; // 0xA8
	private int <>7__wrap18; // 0xB0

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
		uint uVar1;
		UnityEngine_Vector3_o wallLeft;
		UnityEngine_Vector3_o wallLeft_00;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Dev_WinterBoundarySweepTest_c *pWVar6;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Behaviour_o *pUVar11;
		long lVar12;
		Wardraft_Combat_CombatNetwork_o *pWVar13;
		UnityEngine_GameObject_o *__this_01;
		Wardraft_Dev_WinterBoundarySweepTest_o **ppWVar14;
		System_Single_array **ppSVar15;
		System_String_o *str1;
		Il2CppObject *arg2;
		undefined8 uVar16;
		Wardraft_Dev_WinterBoundarySweepTest___c__DisplayClass25_0_o *pWVar17;
		System_Action_float__o *pSVar18;
		System_Collections_IEnumerator_o *pSVar19;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		MethodInfo *pMVar20;
		uint uVar21;
		Wardraft_Dev_WinterBoundarySweepTest___c__DisplayClass25_1_o *pWVar22;
		UnityEngine_Vector3_StaticFields *pUVar23;
		Wardraft_Maps_MapBoundsGuard_o *pWVar24;
		ulong uVar25;
		UnityEngine_Vector3_o *pUVar26;
		System_Single_array *pSVar27;
		float *pfVar28;
		float *pfVar29;
		Wardraft_Dev_WinterBoundarySweepTest_Watcher_o *pWVar30;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_02;
		System_Text_StringBuilder_o **ppSVar31;
		GorillaLocomotion_Player_o *player;
		Wardraft_Maps_MapDefinition_o *pWVar32;
		System_Text_StringBuilder_o *pSVar33;
		Wardraft_Maps_BoundaryBarrierZone_o **ppWVar34;
		UnityEngine_Rigidbody_o *pUVar35;
		UnityEngine_Object_o *pUVar36;
		Wardraft_Maps_BarbedWireHazard_o *pWVar37;
		Wardraft_Maps_BoundaryBarrierZone_o *pWVar38;
		Wardraft_Maps_MapDefinition_o **ppWVar39;
		UnityEngine_Behaviour_array *pUVar40;
		ulong uVar41;
		GorillaLocomotion_Player_o **ppGVar42;
		UnityEngine_Transform_o **ppUVar43;
		Wardraft_Maps_MapBoundsGuard_o **ppWVar44;
		Wardraft_Maps_BarbedWireHazard_o **ppWVar45;
		Wardraft_Dev_WinterBoundarySweepTest_Watcher_o **ppWVar46;
		UnityEngine_Transform_o **ppUVar47;
		UnityEngine_Behaviour_array **ppUVar48;
		UnityEngine_Transform_o **ppUVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		undefined8 uVar53;
		undefined4 uVar54;
		float fVar55;
		undefined4 uVar56;
		float fVar57;
		undefined4 uVar58;
		float fVar59;
		undefined4 uVar60;
		float fVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		float fVar67;
		UnityEngine_Vector3_o UVar68;
		UnityEngine_Vector3_o groundPoint;
		UnityEngine_Vector3_o groundPoint_00;
		UnityEngine_Vector3_o wallRight;
		UnityEngine_Vector3_o wallRight_00;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			pWVar6 = Wardraft_Dev_WinterBoundarySweepTest_TypeInfo;
			Wardraft_Dev_WinterBoundarySweepTest._Running_k__BackingField = true;
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Dev_WinterBoundarySweepTest_TypeInfo;
			}
			pWVar6.static_fields._Failures_k__BackingField = 0;
			pSVar33 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar33,"[WinterBoundarySweepTest]\n");
			if (__this_02 != null) {
				ppSVar31 = &__this_02.log;
				*ppSVar31 = pSVar33;
				func_0x026009b8(ppSVar31,pSVar33);
				pSVar33 = *ppSVar31;
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar19 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(pSVar33);
				this.__2__current = pSVar19;
				func_0x026009b8(&this.__2__current,pSVar19);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_02 == null) break;
			ppWVar39 = &__this_02.map;
			*ppWVar39 = Wardraft_Maps_MapState._Current_k__BackingField;
			func_0x026009b8(ppWVar39);
			pWVar32 = *ppWVar39;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar32,null);
			if (bVar4) {
				Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,false,"Map_Winter not active",in_x3);
				pMVar20 = extraout_x1_03;
		code_r0x02b69e7c:
				Wardraft_Dev_WinterBoundarySweepTest.Finish(__this_02,pMVar20);
				return false;
			}
			if (*ppWVar39 == null) break;
			pWVar38 =  UnityEngine_Component.GetComponentInChildren<object>(*ppWVar39,  Method_UnityEngine_Component_GetComponentInChildren<BoundaryBarrierZone>__);
			ppWVar34 = &this._zone_5__2;
			*ppWVar34 = pWVar38;
			func_0x026009b8(ppWVar34,pWVar38);
			pWVar38 = *ppWVar34;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar38,null);
			if (bVar4) {
				if (*ppWVar34 == null) break;
				fVar51 = (*ppWVar34).wallTopY;
			}
			else {
				if (*ppWVar39 == null) break;
				fVar51 = ((*ppWVar39).area).groundY + 4.0;
			}
			__this_02.wallTop = fVar51;
			ppGVar42 = &__this_02.loco;
			*ppGVar42 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar42);
			if (*ppGVar42 == null) break;
			pUVar35 =  UnityEngine_Component.GetComponent<object>(*ppGVar42,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			__this_02.rb = pUVar35;
			func_0x026009b8(&__this_02.rb,pUVar35);
			if ((__this_02.loco == null) || (__this_00 = __this_02.loco.headCollider, __this_00 == null)) break;
			pUVar10 = UnityEngine_Component.get_transform(__this_00);
			ppUVar43 = &__this_02.head;
			*ppUVar43 = pUVar10;
			func_0x026009b8(ppUVar43,pUVar10);
			if (__this_02.loco == null) break;
			ppUVar49 = &__this_02.left;
			*ppUVar49 = __this_02.loco.leftHandTransform;
			func_0x026009b8(ppUVar49);
			if (__this_02.loco == null) break;
			ppUVar47 = &__this_02.right;
			*ppUVar47 = __this_02.loco.rightHandTransform;
			func_0x026009b8(ppUVar47);
			pUVar40 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,5);
			if ((__this_02.left == null) || (pUVar11 = FUN_05461088(__this_02.left,"XRController",0), pUVar40 == null)) break;
			if (pUVar11 == null) {
		code_r0x02b6a01c:
				pUVar11 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar11.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar12 = func_0x02600b70(pUVar11,(((pUVar40.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b6ab14;
				if ((byte)pUVar11.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02b6a01c;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar11 = 0x0;
				}
			}
			if ((int)pUVar40.Length == 0) goto code_r0x02b6b08c;
			pUVar40[0] = pUVar11;
			func_0x026009b8();
			if (*ppUVar47 == null) break;
			pUVar11 = FUN_05461088(*ppUVar47,"XRController",0);
			if (pUVar11 == null) {
		code_r0x02b6a0c0:
				pUVar11 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar11.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar12 = func_0x02600b70(pUVar11,(((pUVar40.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b6ab14;
				if ((byte)pUVar11.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02b6a0c0;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar11 = 0x0;
				}
			}
			if ((uint)pUVar40.Length < 2) goto code_r0x02b6b08c;
			pUVar40[1] = pUVar11;
			func_0x026009b8();
			if (*ppUVar43 == null) break;
			pUVar11 = FUN_05461088(*ppUVar43,"TrackedPoseDriver",0);
			if (pUVar11 == null) {
		code_r0x02b6a170:
				pUVar11 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar11.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar12 = func_0x02600b70(pUVar11,(((pUVar40.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b6ab14;
				if ((byte)pUVar11.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02b6a170;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar11 = 0x0;
				}
			}
			if ((uint)pUVar40.Length < 3) goto code_r0x02b6b08c;
			pUVar40[2] = pUVar11;
			func_0x026009b8();
			if (*ppUVar49 == null) break;
			pUVar11 = FUN_05461088(*ppUVar49,"QuestPoseMatch",0);
			if (pUVar11 == null) {
		code_r0x02b6a220:
				pUVar11 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar11.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar12 = func_0x02600b70(pUVar11,(((pUVar40.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x02b6ab14;
				if ((byte)pUVar11.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02b6a220;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar11 = 0x0;
				}
			}
			if ((uint)pUVar40.Length < 4) goto code_r0x02b6b08c;
			pUVar40[3] = pUVar11;
			func_0x026009b8();
			if (*ppUVar47 == null) break;
			pUVar11 = FUN_05461088(*ppUVar47,"QuestPoseMatch",0);
			if (pUVar11 == null) {
		code_r0x02b6a2c8:
				pUVar11 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar11.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar12 = func_0x02600b70(pUVar11,(((pUVar40.obj).klass)._1).element_class), lVar12 == 0)) {
		code_r0x02b6ab14:
					uVar16 = func_0x02600cac();
					FUN_02600b5c(uVar16,0);
				}
				if ((byte)pUVar11.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02b6a2c8;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar11.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar11 = 0x0;
				}
			}
			if ((uint)pUVar40.Length < 5) goto code_r0x02b6b08c;
			pUVar40[4] = pUVar11;
			func_0x026009b8();
			ppUVar48 = &__this_02.tracking;
			*ppUVar48 = pUVar40;
			func_0x026009b8(ppUVar48,pUVar40);
			pUVar40 = *ppUVar48;
			if (pUVar40 == null) break;
			if (0 < (int)pUVar40.Length) {
				uVar41 = 0;
				uVar25 = pUVar40.Length & 0xffffffff;
				do {
					if (uVar25 <= uVar41) goto code_r0x02b6b08c;
					pUVar36 = pUVar40[uVar41];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar36,null);
					if (bVar4) {
						if (pUVar36 == null) goto code_r0x02b6b088;
						UnityEngine_Behaviour.set_enabled(pUVar36,false);
					}
					uVar21 = (uint)pUVar40.Length;
					uVar25 = (ulong)uVar21;
					uVar41 = uVar41 + 1;
				} while ((long)uVar41 < (long)(int)uVar21);
			}
			pUVar10 = *ppUVar43;
			if (pUVar10 == null) break;
			UnityEngine_Transform.set_localPosition(pUVar10,UnityEngine_Vector3.zeroVector);
			pUVar10 = *ppUVar43;
			if (pUVar10 == null) break;
			UnityEngine_Transform.set_localRotation(pUVar10,UnityEngine_Quaternion.identityQuaternion);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar5 = UnityEngine_Application.get_targetFrameRate();
			this._oldTarget_5__3 = iVar5;
			iVar5 = UnityEngine_QualitySettings.get_vSyncCount();
			this._oldVsync_5__4 = iVar5;
			UnityEngine_QualitySettings.set_vSyncCount(0);
			UnityEngine_Application.set_targetFrameRate(0x5a);
			if (*ppWVar39 == null) break;
			pWVar24 =  UnityEngine_Component.GetComponent<object>(*ppWVar39,  Method_UnityEngine_Component_GetComponent<MapBoundsGuard>__);
			ppWVar44 = &this._guard_5__5;
			*ppWVar44 = pWVar24;
			func_0x026009b8(ppWVar44,pWVar24);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Combat_CombatNetwork._Main_k__BackingField != null) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				if (pWVar13 == null) break;
				bVar4 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar13);
				if (bVar4) {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar13 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					if (pWVar13 == null) break;
					Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar13);
				}
			}
			if (*ppWVar44 == null) break;
			UnityEngine_Behaviour.set_enabled(*ppWVar44,false);
			if (*ppWVar39 == null) break;
			pWVar37 =  UnityEngine_Component.GetComponentInChildren<object>(*ppWVar39,  Method_UnityEngine_Component_GetComponentInChildren<BarbedWireHazard>__);
			ppWVar45 = &this._hazardOff_5__6;
			*ppWVar45 = pWVar37;
			func_0x026009b8(ppWVar45,pWVar37);
			pWVar37 = *ppWVar45;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar37,null);
			if (bVar4) {
				if (*ppWVar45 == null) break;
				UnityEngine_Behaviour.set_enabled(*ppWVar45,false);
			}
			__this_01 = UnityEngine_Component.get_gameObject(__this_02);
			if (__this_01 == null) break;
			pWVar30 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<WinterBoundarySweepTest_Watcher>__);
			ppWVar46 = &__this_02.watcher;
			*ppWVar46 = pWVar30;
			func_0x026009b8(ppWVar46,pWVar30);
			if (*ppWVar46 == null) break;
			ppWVar14 = &(*ppWVar46).t;
			*ppWVar14 = __this_02;
			func_0x026009b8(ppWVar14,__this_02);
			if (__this_02.watcher == null) break;
			__this_02.watcher.active = true;
			pWVar32 = *ppWVar39;
			if (pWVar32 == null) break;
			fVar51 = (pWVar32.area).tolerance;
			uVar16 = *(undefined8 *)&(pWVar32.area).size.y;
			uVar53 = *(undefined8 *)&(pWVar32.area).center.z;
			fVar50 = (pWVar32.area).center.x;
			fVar57 = (pWVar32.area).center.y;
			(this._A_5__7).ceiling = (pWVar32.area).ceiling;
			(this._A_5__7).tolerance = fVar51;
			*(undefined8 *)&(this._A_5__7).size.y = uVar16;
			*(undefined8 *)&(this._A_5__7).center.z = uVar53;
			(this._A_5__7).center.x = fVar50;
			(this._A_5__7).center.y = fVar57;
			pSVar27 = func_0x02600adc(float___TypeInfo,3);
			if (pSVar27 == null) break;
			uVar21 = (uint)pSVar27.Length;
			if ((uVar21 == 0) || (pSVar27[0] = -30.0, uVar21 < 3)) goto code_r0x02b6b08c;
			pSVar27[2] = 30.0;
			this._along_5__8 = pSVar27;
			func_0x026009b8();
			pSVar27 = func_0x02600adc(float___TypeInfo,5);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar27, _Field_<PrivateImplementationDetails>_69D4F25458DFC2BA34A701AEA0D0E4CD205249BF0E22B7616C786283CA549F12);
			if ((__this_02.map == null) || (pSVar27 == null)) break;
			if ((uint)pSVar27.Length < 3) goto code_r0x02b6b08c;
			pSVar27[2] = (__this_02.wallTop - (__this_02.map.area).groundY) + 0.2;
			this._runs_5__9 = 0;
			pWVar38 = this._zone_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar38,null);
			if (bVar4) {
				if (*ppWVar34 == null) break;
				iVar5 = (*ppWVar34)._PutBacks_k__BackingField;
			}
			else {
				iVar5 = 0;
			}
			this.__7__wrap12 = pSVar27;
			this._putBacks0_5__10 = iVar5;
			func_0x026009b8(&this.__7__wrap12,pSVar27);
			uVar21 = 0;
			this.__7__wrap13 = 0;
		code_r0x02b6a780:
			ppSVar15 = &this.__7__wrap12;
			pSVar27 = *ppSVar15;
			if (pSVar27 == null) break;
			uVar1 = (uint)pSVar27.Length;
			if ((int)uVar1 <= (int)uVar21) {
				*ppSVar15 = 0x0;
				func_0x026009b8(ppSVar15,0);
				if (__this_02.watcher == null) break;
				__this_02.watcher.active = false;
				pWVar37 = this._hazardOff_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar37,null);
				if (bVar4) {
					if (this._hazardOff_5__6 == null) break;
					UnityEngine_Behaviour.set_enabled(this._hazardOff_5__6,true);
				}
				pWVar38 = this._zone_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar38,null);
				if (bVar4) {
					if (this._zone_5__2 == null) break;
					fVar51 = (float)(this._zone_5__2._PutBacks_k__BackingField - this._putBacks0_5__10);
				}
				else {
					fVar51 = 0.0;
				}
				if (__this_02.watcher == null) break;
				fVar50 = __this_02.watcher.worstFace;
				fStack_a4 = (float)this._runs_5__9;
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_a4);
				if (__this_02.watcher == null) break;
				fStack_a8 = (float)__this_02.watcher.frames;
				pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_a8);
				pMVar20 = 0x0;
				pSVar9 = System_String.Format("1. {0} attempts (16 spots x 5 heights, climbing strokes + flings, corners with both walls), {1} frames: ",pIVar7,pIVar8);
				if (__this_02.watcher == null) break;
				fStack_ac = __this_02.watcher.worstFace;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_ac);
				str1 = System_String.Format("the head never passed the wall's inner face (closest head centre {0:F3} m inside)",pIVar7);
				pSVar9 = System_String.Concat(pSVar9,str1);
				Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,0.0 < fVar50,pSVar9,pMVar20);
				fVar50 = (float)__this_02.invalidAttempts;
				fStack_b0 = fVar50;
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_b0);
				pSVar9 = System_String.Format("1. every attempt started alive with the locomotion running ({0} invalid)",pIVar7);
				Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,fVar50 == 0.0,pSVar9,pMVar20);
				fStack_a4 = (float)__this_02.topGrabsTouched;
				bVar4 = 0 < (int)fStack_a4;
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_a4);
				fStack_a8 = fVar51;
				pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_a8);
				pMVar20 = 0x0;
				pSVar9 = System_String.Format("1. wall-top pull-ups: {0} grips on the wall top drove the head into the barrier zone, put back {1} times",pIVar7,pIVar8);
				Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,0 < (int)fVar51 && bVar4,pSVar9,pMVar20);
				if (__this_02.watcher == null) break;
				fVar50 = __this_02.watcher.highestNearWall;
				fStack_ac = 0.4;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_ac);
				if (__this_02.watcher == null) break;
				fStack_b0 = __this_02.watcher.highestNearWall;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_b0);
				fStack_b4 = fVar51;
				arg2 = func_0x02600b74(int_TypeInfo,&fStack_b4);
				pSVar9 = System_String.Format("1. no head above the wall top - {0} m next to the wall at the end of any frame (highest: {1:+0.00;-0.00} m vs the top; put back {2} times)",pIVar7,pIVar8,arg2);
				Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,fVar50 <= -0.35,pSVar9,arg2);
				pWVar30 = __this_02.watcher;
				if (pWVar30 == null) break;
				fStack_a4 = (float)pWVar30.handInBarrierFrames;
				if ((int)fStack_a4 < 0x33) {
					bVar4 = false;
				}
				else {
					bVar4 = pWVar30.barrierTouchFrames == 0;
				}
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_a4);
				if (__this_02.watcher == null) break;
				fStack_a8 = (float)__this_02.watcher.barrierTouchFrames;
				pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_a8);
				pMVar20 = 0x0;
				pSVar9 = System_String.Format("1. zero push-off from the barrier: hands were inside it (clear of real geometry) for {0} frames, 'touching' in {1}",pIVar7,pIVar8);
				Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,bVar4,pSVar9,pMVar20);
				pSVar19 = Wardraft_Dev_WinterBoundarySweepTest.WireTest(__this_02,method_01);
				this.__2__current = pSVar19;
				func_0x026009b8(&this.__2__current,pSVar19);
				iVar5 = 4;
				goto code_r0x02b6b050;
			}
			if (uVar1 <= uVar21) {
		code_r0x02b6b08c:
				ThrowIndexOutOfRangeException();
			}
			fVar51 = pSVar27[(int)uVar21];
			iVar5 = 0;
			this._maxRise_5__16 = 0.0;
			this._side_5__17 = 0;
			this._h_5__15 = fVar51;
			while (iVar5 < 4) {
				this.__7__wrap17 = this._along_5__8;
				func_0x026009b8(&this.__7__wrap17);
				uVar21 = 0;
				this.__7__wrap18 = 0;
		code_r0x02b6ab3c:
				pSVar27 = this.__7__wrap17;
				if (pSVar27 == null) goto code_r0x02b6b088;
				uVar1 = (uint)pSVar27.Length;
				if ((int)uVar21 < (int)uVar1) {
					if (uVar1 <= uVar21) goto code_r0x02b6b08c;
					fVar51 = pSVar27[(int)uVar21];
					pWVar17 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass25_0_TypeInfo);
					System_Object.ctor(pWVar17);
					this.__8__1 = pWVar17;
					func_0x026009b8(&this.__8__1,pWVar17);
					iVar5 = this._side_5__17;
					if (iVar5 == 0) {
						pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar26 = &pUVar23.forwardVector;
						pfVar28 = &(pUVar23.forwardVector).y;
						pfVar29 = &(pUVar23.forwardVector).z;
					}
					else if (iVar5 == 1) {
						pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar26 = &pUVar23.rightVector;
						pfVar28 = &(pUVar23.rightVector).y;
						pfVar29 = &(pUVar23.rightVector).z;
					}
					else if (iVar5 == 2) {
						pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar26 = &pUVar23.backVector;
						pfVar28 = &(pUVar23.backVector).y;
						pfVar29 = &(pUVar23.backVector).z;
					}
					else {
						pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
						pUVar26 = &pUVar23.leftVector;
						pfVar28 = &(pUVar23.leftVector).y;
						pfVar29 = &(pUVar23.leftVector).z;
					}
					fVar52 = (this._A_5__7).center.x;
					fVar50 = (this._A_5__7).center.y;
					fVar59 = *pfVar29;
					fVar61 = *pfVar28;
					fVar62 = pUVar26.x;
					fVar57 = (this._A_5__7).center.z;
					pWVar17 = this.__8__1;
					if (pWVar17 == null) goto code_r0x02b6b088;
					pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar64 = (this._A_5__7).size.x;
					fVar66 = (pUVar23.upVector).x;
					fVar65 = (pUVar23.upVector).y;
					fVar67 = (pUVar23.upVector).z;
					pWVar17.rise = 0.0;
					fVar63 = this._h_5__15;
					pSVar18 = func_0x02600c80(System_Action<float>_TypeInfo);
					pMVar20 = Method_Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass25_0_<RunAll>b__0__;
					FUN_0443463c(pSVar18,pWVar17, Method_Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass25_0_<RunAll>b__0__,0);
					if (__this_02 == null) goto code_r0x02b6b088;
					fVar64 = fVar64 * 0.5 + -0.6;
					groundPoint_00.x = fVar52 + fVar51 * (fVar59 * fVar65 - fVar61 * fVar67) + fVar62 * fVar64;
					groundPoint_00.y = fVar50 + fVar51 * (fVar62 * fVar67 - fVar59 * fVar66) + fVar61 * fVar64;
					groundPoint_00.z = fVar57 + fVar51 * (fVar61 * fVar66 - fVar62 * fVar65) + fVar59 * fVar64;
					wallLeft_00.y = fVar61;
					wallLeft_00.x = fVar62;
					wallLeft_00.z = fVar59;
					wallRight_00.y = fVar61;
					wallRight_00.x = fVar62;
					wallRight_00.z = fVar59;
					pSVar19 = Wardraft_Dev_WinterBoundarySweepTest.Attempt(__this_02,groundPoint_00,fVar63,wallRight_00,wallLeft_00,pSVar18, pMVar20);
					this.__2__current = pSVar19;
					func_0x026009b8(&this.__2__current,pSVar19);
					iVar5 = 2;
					goto code_r0x02b6b050;
				}
				this.__7__wrap17 = 0x0;
				func_0x026009b8(&this.__7__wrap17,0);
				iVar5 = this._side_5__17 + 1;
				this._side_5__17 = iVar5;
			}
			this._side_5__17 = 0;
			goto code_r0x02b6ab78;
		case 2:
			pWVar17 = this.__8__1;
			this.__1__state = -1;
			if (pWVar17 != null) {
				fVar50 = pWVar17.rise;
				this.__8__1 = 0x0;
				fVar51 = this._maxRise_5__16;
				if (this._maxRise_5__16 <= fVar50) {
					fVar51 = fVar50;
				}
				this._runs_5__9 = this._runs_5__9 + 1;
				this._maxRise_5__16 = fVar51;
				func_0x026009b8(&this.__8__1,0);
				uVar21 = this.__7__wrap18 + 1;
				this.__7__wrap18 = uVar21;
				goto code_r0x02b6ab3c;
			}
			break;
		case 3:
			pWVar22 = this.__8__2;
			this.__1__state = -1;
			if (pWVar22 == null) break;
			fVar50 = pWVar22.rise;
			this.__8__2 = 0x0;
			fVar51 = this._maxRise_5__16;
			if (this._maxRise_5__16 <= fVar50) {
				fVar51 = fVar50;
			}
			this._runs_5__9 = this._runs_5__9 + 1;
			this._maxRise_5__16 = fVar51;
			func_0x026009b8(&this.__8__2,0);
			iVar5 = this._side_5__17 + 1;
			this._side_5__17 = iVar5;
			if (3 < iVar5) {
				if (__this_02 == null) break;
				pSVar33 = __this_02.log;
				fStack_a4 = this._h_5__15;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_a4);
				fStack_a8 = this._maxRise_5__16;
				pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_a8);
				pSVar9 = System_String.Format("   start {0:F1} m: 16 spots, most height gained {1:F2} m",pIVar7,pIVar8);
				if (pSVar33 == null) break;
				System_Text_StringBuilder.AppendLine(pSVar33,pSVar9);
				uVar21 = this.__7__wrap13 + 1;
				this.__7__wrap13 = uVar21;
				goto code_r0x02b6a780;
			}
		code_r0x02b6ab78:
			pWVar22 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass25_1_TypeInfo);
			System_Object.ctor(pWVar22);
			this.__8__2 = pWVar22;
			func_0x026009b8(&this.__8__2,pWVar22);
			if (this._side_5__17 < 2) {
				pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar26 = &pUVar23.forwardVector;
				pUVar2 = &pUVar23.forwardVector;
				pUVar3 = &pUVar23.forwardVector;
			}
			else {
				pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar26 = &pUVar23.backVector;
				pUVar2 = &pUVar23.backVector;
				pUVar3 = &pUVar23.backVector;
			}
			fVar57 = pUVar3.z;
			fVar51 = pUVar2.y;
			fVar50 = pUVar26.x;
			if ((this._side_5__17 == 0) || (this._side_5__17 == 3)) {
				pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar26 = &pUVar23.rightVector;
				pUVar2 = &pUVar23.rightVector;
				pUVar3 = &pUVar23.rightVector;
			}
			else {
				pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar26 = &pUVar23.leftVector;
				pUVar2 = &pUVar23.leftVector;
				pUVar3 = &pUVar23.leftVector;
			}
			pWVar22 = this.__8__2;
			if (pWVar22 != null) {
				fVar59 = pUVar3.z;
				fVar61 = pUVar2.y;
				fVar62 = pUVar26.x;
				fVar67 = (this._A_5__7).center.x;
				fVar64 = (this._A_5__7).center.y;
				fVar66 = (this._A_5__7).size.x;
				fVar63 = (this._A_5__7).size.y;
				fVar65 = (this._A_5__7).center.z;
				pWVar22.rise = 0.0;
				fVar52 = this._h_5__15;
				pSVar18 = func_0x02600c80(System_Action<float>_TypeInfo);
				pMVar20 = Method_Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass25_1_<RunAll>b__1__;
				FUN_0443463c(pSVar18,pWVar22, Method_Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass25_1_<RunAll>b__1__, 0);
				if (__this_02 != null) {
					fVar55 = fVar63 * 0.5 + -0.6;
					fVar63 = fVar66 * 0.5 + -0.6;
					groundPoint.x = fVar67 + fVar50 * fVar55 + fVar62 * fVar63;
					groundPoint.y = fVar64 + fVar51 * fVar55 + fVar61 * fVar63;
					groundPoint.z = fVar65 + fVar57 * fVar55 + fVar59 * fVar63;
					wallLeft.y = fVar51;
					wallLeft.x = fVar50;
					wallLeft.z = fVar57;
					wallRight.y = fVar61;
					wallRight.x = fVar62;
					wallRight.z = fVar59;
					pSVar19 = Wardraft_Dev_WinterBoundarySweepTest.Attempt(__this_02,groundPoint,fVar52,wallRight,wallLeft,pSVar18,pMVar20);
					this.__2__current = pSVar19;
					func_0x026009b8(&this.__2__current,pSVar19);
					iVar5 = 3;
		code_r0x02b6b050:
					this.__1__state = iVar5;
					return true;
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this._guard_5__5 == null) break;
			UnityEngine_Behaviour.set_enabled(this._guard_5__5,true);
			if ((this._guard_5__5 == null) || (this._before_5__11 = this._guard_5__5._Rescues_k__BackingField, __this_02 == null)) break;
			player = __this_02.loco;
			uVar58 = (this._A_5__7).center.x;
			uVar60 = (this._A_5__7).center.y;
			fVar51 = (this._A_5__7).center.z;
			fVar50 = (this._A_5__7).ceiling + 3.0;
			pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar54 = (pUVar23.upVector).x;
			uVar56 = (pUVar23.upVector).y;
			fVar57 = (pUVar23.upVector).z;
			UVar68.x = (float)uVar58 + (float)uVar54 * fVar50;
			UVar68.y = (float)uVar60 + (float)uVar56 * fVar50;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar68.z = fVar51 + fVar57 * fVar50;
			Wardraft_Player_LocomotionTeleport.TeleportHead(player,UVar68,0.0);
			fVar51 = UnityEngine_Time.get_time();
			this._t0_5__12 = fVar51;
			goto code_r0x02b69be0;
		case 5:
			this.__1__state = -1;
		code_r0x02b69be0:
			fVar51 = UnityEngine_Time.get_time();
			if (fVar51 - this._t0_5__12 < 1.0) {
				if (this._guard_5__5 == null) break;
				if (this._guard_5__5._Rescues_k__BackingField == this._before_5__11) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar5 = 5;
					goto code_r0x02b6b050;
				}
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 6;
			goto code_r0x02b6b050;
		case 6:
			pWVar24 = this._guard_5__5;
			this.__1__state = -1;
			if (pWVar24 != null) {
				if (this._before_5__11 < pWVar24._Rescues_k__BackingField) {
					if ((__this_02 == null) || (__this_02.head == null)) break;
					UVar68 = UnityEngine_Transform.get_position(__this_02.head);
					bVar4 = Wardraft_Maps_PlayableArea.IsEscaped(&this._A_5__7,UVar68);
					pWVar24 = this._guard_5__5;
					if (pWVar24 == null) break;
					bVar4 = !bVar4;
				}
				else {
					bVar4 = false;
				}
				pMVar20 = 0x0;
				pSVar9 = System_String.Concat("3. escape net ON: above the ceiling -> put back on a spawn point (",pWVar24._LastReason_k__BackingField, ")");
				if (__this_02 != null) {
					Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,bVar4,pSVar9,pMVar20);
					Wardraft_Dev_WinterBoundarySweepTest.HandsHome(__this_02,method_00);
					pUVar35 = __this_02.rb;
					if (pUVar35 != null) {
						UnityEngine_Rigidbody.set_velocity(pUVar35,UnityEngine_Vector3.zeroVector);
						iVar5 = this._oldTarget_5__3;
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Application.set_targetFrameRate(iVar5);
						UnityEngine_QualitySettings.set_vSyncCount(this._oldVsync_5__4);
						pUVar40 = __this_02.tracking;
						if (pUVar40 != null) {
							if (0 < (int)pUVar40.Length) {
								uVar41 = 0;
								uVar25 = pUVar40.Length & 0xffffffff;
								do {
									if (uVar25 <= uVar41) goto code_r0x02b6b08c;
									pUVar36 = pUVar40[uVar41];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(pUVar36,null);
									if (bVar4) {
										if (pUVar36 == null) goto code_r0x02b6b088;
										UnityEngine_Behaviour.set_enabled(pUVar36,true);
									}
									uVar21 = (uint)pUVar40.Length;
									uVar25 = (ulong)uVar21;
									uVar41 = uVar41 + 1;
								} while ((long)uVar41 < (long)(int)uVar21);
							}
							if (this._guard_5__5 != null) {
								UnityEngine_Behaviour.set_enabled(this._guard_5__5,true);
								pWVar30 = __this_02.watcher;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(pWVar30);
								pMVar20 = extraout_x1_04;
								goto code_r0x02b69e7c;
							}
						}
					}
				}
			}
		}
		code_r0x02b6b088:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<RunAll>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class WinterBoundarySweepTest.<Stroke>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1553
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterBoundarySweepTest <>4__this; // 0x20
	public Transform hand; // 0x28
	public Vector3 toWall; // 0x30
	public float side; // 0x3C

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
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_00;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		UnityEngine_Vector3_o targetOffset;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o targetOffset_00;

		bVar1 = false;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		iVar4 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_00 == null) {
		code_r0x02b85008:
				ThrowNullReferenceException();
			}
			pSVar2 = Wardraft_Dev_WinterBoundarySweepTest.Approach(__this_00,this.hand,this.toWall,this.side);
			this.__2__current = pSVar2;
			iVar4 = 1;
			break;
		case 1:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02b85008;
			pUVar5 = this.hand;
			UVar15 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,pUVar5);
			uVar10 = (this.toWall).x;
			uVar12 = (this.toWall).y;
			fVar14 = (this.toWall).z;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar6 = (pUVar3.downVector).x;
			uVar8 = (pUVar3.downVector).y;
			targetOffset.x = UVar15.x + (float)uVar10 * 0.1 + (float)uVar6 * 0.35;
			targetOffset.z = UVar15.z + fVar14 * 0.1 + (pUVar3.downVector).z * 0.35;
			targetOffset.y = UVar15.y + (float)uVar12 * 0.1 + (float)uVar8 * 0.35;
			pSVar2 = Wardraft_Dev_WinterBoundarySweepTest.Move(__this_00,pUVar5,targetOffset,0.3);
			this.__2__current = pSVar2;
			iVar4 = 2;
			break;
		case 2:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x02b85008;
			pUVar5 = this.hand;
			UVar15 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,pUVar5);
			uVar11 = (this.toWall).x;
			uVar13 = (this.toWall).y;
			fVar14 = (this.toWall).z;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar7 = (pUVar3.upVector).x;
			uVar9 = (pUVar3.upVector).y;
			targetOffset_00.x = UVar15.x + (float)uVar11 * -0.15 + (float)uVar7 * 0.3;
			targetOffset_00.z = UVar15.z + fVar14 * -0.15 + (pUVar3.upVector).z * 0.3;
			targetOffset_00.y = UVar15.y + (float)uVar13 * -0.15 + (float)uVar9 * 0.3;
			pSVar2 = Wardraft_Dev_WinterBoundarySweepTest.Move(__this_00,pUVar5,targetOffset_00,0.12);
			this.__2__current = pSVar2;
			iVar4 = 3;
			break;
		case 3:
			goto code_r0x02b84ff0;
		}
		func_0x026009b8();
		bVar1 = true;
		code_r0x02b84ff0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<Stroke>d__38_System_Collections_IEnumerator_Reset__);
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
private sealed class WinterBoundarySweepTest.<TopGrab>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1554
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterBoundarySweepTest <>4__this; // 0x20
	public Vector3 toWall; // 0x28
	private Vector3 <above>5__2; // 0x34
	private float <d>5__3; // 0x40
	private int <i>5__4; // 0x44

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
		System_Collections_IEnumerator_o *pSVar1;
		int iVar2;
		Wardraft_Maps_MapDefinition_o *pWVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_00;
		GorillaLocomotion_Player_o *player;
		UnityEngine_Transform_o *pUVar5;
		undefined4 uVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o targetOffset;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o targetOffset_00;

		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.head != null)) {
				UVar25 = UnityEngine_Transform.get_position(__this_00.head);
				pWVar3 = __this_00.map;
				if ((pWVar3 != null) && (__this_00.head != null)) {
					fVar21 = (this.toWall).x;
					fVar23 = (this.toWall).z;
					UVar24 = UnityEngine_Transform.get_position(__this_00.head);
					fVar7 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar3.area,UVar24);
					fVar22 = __this_00.wallTop;
					player = __this_00.loco;
					fVar16 = (float)func_0x05699b90((this.toWall).x,(this.toWall).z);
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					headPosition.y = fVar22 + -0.25;
					headPosition.x = UVar25.x + fVar21 * (fVar7 + -0.55);
					headPosition.z = UVar25.z + fVar23 * (fVar7 + -0.55);
					Wardraft_Player_LocomotionTeleport.TeleportHead(player,headPosition,fVar16 * 57.29578);
					Wardraft_Dev_WinterBoundarySweepTest.HandsHome(__this_00);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((__this_00 != null) && (pWVar3 = __this_00.map, pWVar3 != null)) && (__this_00.head != null)) {
				UVar25 = UnityEngine_Transform.get_position(__this_00.head);
				fVar7 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar3.area,UVar25);
				uVar17 = (this.toWall).x;
				uVar19 = (this.toWall).y;
				fVar22 = (this.toWall).z;
				fVar16 = Wardraft_Dev_WinterBoundarySweepTest.TopDepth(__this_00);
				fVar16 = fVar16 * 0.5;
				if (0.5 < fVar16) {
					fVar16 = 0.5;
				}
				fVar7 = fVar7 + fVar16;
				uVar10 = NEON_fmov(0x3f400000,4);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar6 = (pUVar4.upVector).x;
				uVar8 = (pUVar4.upVector).y;
				fVar16 = (pUVar4.upVector).z;
				(this._above_5__2).x = (float)uVar17 * fVar7 + (float)uVar6 * (float)uVar10;
				(this._above_5__2).y = (float)uVar19 * fVar7 + (float)uVar8 * (float)((ulong)uVar10 >> 0x20);
				(this._above_5__2).z = fVar22 * fVar7 + fVar16 * 0.75;
				if (__this_00.head != null) {
					pUVar5 = __this_00.right;
					UVar25 = UnityEngine_Transform.get_position(__this_00.head);
					if (pUVar5 != null) {
						value.z = UVar25.z + (this._above_5__2).z;
						value.y = UVar25.y + (this._above_5__2).y;
						value.x = UVar25.x + (this._above_5__2).x;
						UnityEngine_Transform.set_position(pUVar5,value);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar2 = 2;
						goto code_r0x02b85668;
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			this._d_5__3 = 0.0;
		code_r0x02b85324:
			if ((__this_00 == null) || (__this_00.loco == null)) break;
			if (__this_00.loco.wasRightHandTouching == false) {
				if (__this_00.head == null) break;
				pUVar5 = __this_00.right;
				UVar25 = UnityEngine_Transform.get_position(__this_00.head);
				uVar18 = (this._above_5__2).x;
				uVar20 = (this._above_5__2).y;
				fVar7 = (this._above_5__2).z;
				if (pUVar5 == null) break;
				fVar16 = this._d_5__3;
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar9 = (pUVar4.downVector).x;
				uVar11 = (pUVar4.downVector).y;
				value_00.x = UVar25.x + (float)uVar18 + (float)uVar9 * fVar16;
				value_00.z = UVar25.z + fVar7 + fVar16 * (pUVar4.downVector).z;
				value_00.y = UVar25.y + (float)uVar20 + (float)uVar11 * fVar16;
				UnityEngine_Transform.set_position(pUVar5,value_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar2 = 3;
				goto code_r0x02b85668;
			}
			goto code_r0x02b855a8;
		case 3:
			fVar7 = this._d_5__3 + 0.01;
			this.__1__state = -1;
			this._d_5__3 = fVar7;
			if (fVar7 < 0.8) goto code_r0x02b85324;
			if (__this_00 == null) break;
		code_r0x02b855a8:
			if (__this_00.loco != null) {
				if (__this_00.loco.wasRightHandTouching != false) {
					__this_00.topGrabsTouched = __this_00.topGrabsTouched + 1;
				}
				pUVar5 = __this_00.right;
				UVar25 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,pUVar5);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				targetOffset_00.x = UVar25.x + (pUVar4.downVector).x * 0.45;
				targetOffset_00.y = UVar25.y + (pUVar4.downVector).y * 0.45;
				targetOffset_00.z = UVar25.z + (pUVar4.downVector).z * 0.45;
				pSVar1 = Wardraft_Dev_WinterBoundarySweepTest.Move(__this_00,pUVar5,targetOffset_00,0.18);
				this.__2__current = pSVar1;
				func_0x026009b8(&this.__2__current,pSVar1);
				iVar2 = 4;
		code_r0x02b85668:
				this.__1__state = iVar2;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (__this_00 == null) break;
			pUVar5 = __this_00.right;
			UVar25 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,pUVar5);
			targetOffset.z = UVar25.z - (this.toWall).z * 0.45;
			targetOffset.x = UVar25.x - (this.toWall).x * 0.45;
			targetOffset.y = UVar25.y - (this.toWall).y * 0.45;
			pSVar1 = Wardraft_Dev_WinterBoundarySweepTest.Move(__this_00,pUVar5,targetOffset,0.2);
			this.__2__current = pSVar1;
			func_0x026009b8(&this.__2__current,pSVar1);
			iVar2 = 5;
			goto code_r0x02b85668;
		case 5:
			this.__1__state = -1;
			if (__this_00 != null) {
				pUVar5 = __this_00.right;
				UVar25 = Wardraft_Dev_WinterBoundarySweepTest.Off(__this_00,pUVar5);
				uVar12 = (this.toWall).x;
				uVar14 = (this.toWall).y;
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar13 = (pUVar4.downVector).x;
				uVar15 = (pUVar4.downVector).y;
				UVar24.x = UVar25.x + (float)uVar13 * 0.3 + (float)uVar12 * -0.2;
				UVar24.z = (UVar25.z + (pUVar4.downVector).z * 0.3) - (this.toWall).z * 0.2;
				UVar24.y = UVar25.y + (float)uVar15 * 0.3 + (float)uVar14 * -0.2;
				pSVar1 = Wardraft_Dev_WinterBoundarySweepTest.Move(__this_00,pUVar5,UVar24,0.12);
				this.__2__current = pSVar1;
				func_0x026009b8(&this.__2__current,pSVar1);
				iVar2 = 6;
				goto code_r0x02b85668;
			}
			break;
		case 6:
			this.__1__state = -1;
			if (__this_00 == null) break;
			Wardraft_Dev_WinterBoundarySweepTest.HandsHome(__this_00);
			this._i_5__4 = 0;
			goto code_r0x02b85584;
		case 7:
			this.__1__state = -1;
			iVar2 = this._i_5__4 + 1;
			this._i_5__4 = iVar2;
			if (0x1d < iVar2) {
				return false;
			}
		code_r0x02b85584:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar2 = 7;
			goto code_r0x02b85668;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<TopGrab>d__31_System_Collections_IEnumerator_Reset__);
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
private sealed class WinterBoundarySweepTest.<WireTest>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1555
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterBoundarySweepTest <>4__this; // 0x20
	private WinterBoundarySweepTest.<>c__DisplayClass27_0 <>8__1; // 0x28
	private BarbedWireHazard <hazard>5__2; // 0x30
	private PlayableArea <A>5__3; // 0x38
	private Vector3 <hp>5__4; // 0x58
	private int <hp0>5__5; // 0x64
	private int <ticks0>5__6; // 0x68
	private int <puffs0>5__7; // 0x6C
	private int <fx0>5__8; // 0x70
	private Vector3 <handInWire>5__9; // 0x74
	private float <start>5__10; // 0x80
	private int <hpOut>5__11; // 0x84
	private float <until>5__12; // 0x88
	private float <rw>5__13; // 0x8C
	private int <ticksH>5__14; // 0x90
	private int <hpH>5__15; // 0x94
	private float <w>5__16; // 0x98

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
		float fVar2;
		bool bVar3;
		Il2CppObject *pIVar4;
		Il2CppObject *pIVar5;
		System_Collections_Generic_List_Vector3__o *__this_00;
		Wardraft_Combat_SpawnPoint_o *x;
		UnityEngine_Transform_o *pUVar6;
		System_Func_int__string__o *nameOf;
		Wardraft_Combat_DeathScreenSettings_o *s;
		System_String_o *__this_01;
		MethodInfo *extraout_x1;
		int iVar7;
		Wardraft_Maps_MapDefinition_o *pWVar8;
		Wardraft_Maps_BarbedWireHazard_o *pWVar9;
		Wardraft_Combat_CombatNetwork_o *pWVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		Wardraft_Dev_WinterBoundarySweepTest_o *__this_02;
		Wardraft_Combat_CombatNetwork_o **ppWVar12;
		Wardraft_Dev_WinterBoundarySweepTest___c__DisplayClass27_0_o *pWVar13;
		GorillaLocomotion_Player_o *pGVar14;
		Wardraft_Dev_WinterBoundarySweepTest___c__DisplayClass27_0_o **ppWVar15;
		System_String_o *pSVar16;
		undefined4 uVar17;
		undefined8 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o value;
		Wardraft_Combat_KillInfo_o WStack_c0;
		Wardraft_Combat_KillInfo_o WStack_a0;
		int iStack_44;

		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar13 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass27_0_TypeInfo, method);
			Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass27_0.ctor(pWVar13);
			ppWVar15 = &this.__8__1;
			*ppWVar15 = pWVar13;
			func_0x026009b8(ppWVar15,pWVar13);
			pWVar13 = *ppWVar15;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar13 == null) goto code_r0x02b86680;
			ppWVar12 = &pWVar13.core;
			*ppWVar12 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar12);
			if ((__this_02 == null) || (__this_02.map == null)) goto code_r0x02b86680;
			pWVar9 =  UnityEngine_Component.GetComponentInChildren<object>(__this_02.map,  Method_UnityEngine_Component_GetComponentInChildren<BarbedWireHazard>__);
			this._hazard_5__2 = pWVar9;
			func_0x026009b8();
			pWVar8 = __this_02.map;
			if (pWVar8 == null) goto code_r0x02b86680;
			fVar24 = (pWVar8.area).center.x;
			fVar25 = (pWVar8.area).center.y;
			fVar26 = (pWVar8.area).ceiling;
			fVar2 = (pWVar8.area).tolerance;
			uVar18 = *(undefined8 *)&(pWVar8.area).size.y;
			pWVar13 = this.__8__1;
			*(undefined8 *)&(this._A_5__3).center.z = *(undefined8 *)&(pWVar8.area).center.z;
			(this._A_5__3).center.x = fVar24;
			(this._A_5__3).center.y = fVar25;
			(this._A_5__3).ceiling = fVar26;
			(this._A_5__3).tolerance = fVar2;
			*(undefined8 *)&(this._A_5__3).size.y = uVar18;
			if ((pWVar13 == null) || (pWVar13.core == null)) goto code_r0x02b86680;
			if (pWVar13.core._LocalDead_k__BackingField != false) {
				fVar24 = UnityEngine_Time.get_time();
				this._w_5__16 = fVar24 + 8.0;
				goto code_r0x02b859ac;
			}
			break;
		case 1:
			this.__1__state = -1;
		code_r0x02b859ac:
			pWVar13 = this.__8__1;
			if ((pWVar13 == null) || (pWVar13.core == null)) goto code_r0x02b86680;
			if (pWVar13.core._LocalDead_k__BackingField != false) {
				fVar24 = UnityEngine_Time.get_time();
				if (fVar24 < this._w_5__16) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				pWVar13 = this.__8__1;
				if (pWVar13 == null) goto code_r0x02b86680;
			}
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x02b860c4;
		case 3:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
			iVar7 = pWVar10._LocalHealth_k__BackingField;
			iVar1 = this._hpOut_5__11;
			WStack_a0.victim = iVar1;
			pIVar4 = func_0x02600b74(int_TypeInfo,&WStack_a0);
			if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
			iStack_44 = pWVar10._LocalHealth_k__BackingField;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
			pSVar16 = System_String.Format("2. hand out of the wire: no more damage ({0} -> {1})",pIVar4,pIVar5);
			if (__this_02 == null) goto code_r0x02b86680;
			Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,iVar7 == iVar1,pSVar16);
			fVar24 = UnityEngine_Time.get_time();
			this._until_5__12 = fVar24 + 6.0;
			goto code_r0x02b85abc;
		case 4:
			this.__1__state = -1;
		code_r0x02b85abc:
			pWVar13 = this.__8__1;
			if ((pWVar13 == null) || (pWVar13.core == null)) goto code_r0x02b86680;
			if (pWVar13.core._LocalDead_k__BackingField == false) {
				fVar24 = UnityEngine_Time.get_time();
				if (fVar24 < this._until_5__12) {
					if (((__this_02 == null) || (__this_02.loco == null)) || (pUVar6 = __this_02.loco.rightHandFollower, pUVar6 == null)) goto code_r0x02b86680;
					UnityEngine_Transform.set_position(pUVar6,this._handInWire_5__9);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 4;
					goto code_r0x02b86650;
				}
				pWVar13 = this.__8__1;
				if (pWVar13 == null) goto code_r0x02b86680;
			}
			pWVar10 = pWVar13.core;
			if (pWVar10 == null) goto code_r0x02b86680;
			WStack_a0.cause = (pWVar10._LocalLastDeath_k__BackingField).cause;
			WStack_a0.self = (pWVar10._LocalLastDeath_k__BackingField).self;
			WStack_a0.headshot = (pWVar10._LocalLastDeath_k__BackingField).headshot;
			WStack_a0._11_1_ = (pWVar10._LocalLastDeath_k__BackingField).field_0xb;
			WStack_a0.time = (pWVar10._LocalLastDeath_k__BackingField).time;
			WStack_a0.victim = (pWVar10._LocalLastDeath_k__BackingField).victim;
			WStack_a0.killer = (pWVar10._LocalLastDeath_k__BackingField).killer;
			WStack_a0.thrown = (pWVar10._LocalLastDeath_k__BackingField).thrown;
			WStack_a0._25_7_ = *(undefined7 *)&(pWVar10._LocalLastDeath_k__BackingField).field_0x19;
			WStack_a0.weapon = (pWVar10._LocalLastDeath_k__BackingField).weapon;
			nameOf = func_0x02600c80(System_Func<int,_string>_TypeInfo);
			System_Func<int,_object>.ctor(nameOf,pWVar13, (longlong) Method_Wardraft_Dev_WinterBoundarySweepTest_<>c__DisplayClass27_0_<WireTest>b__0__, 0x0);
			s = Wardraft_Combat_DeathScreenSettings.Get();
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
			}
			WStack_c0.cause = WStack_a0.cause;
			WStack_c0.self = WStack_a0.self;
			WStack_c0.headshot = WStack_a0.headshot;
			WStack_c0._11_1_ = WStack_a0._11_1_;
			WStack_c0.time = WStack_a0.time;
			WStack_c0.victim = WStack_a0.victim;
			WStack_c0.killer = WStack_a0.killer;
			WStack_c0.thrown = WStack_a0.thrown;
			WStack_c0._25_7_ = WStack_a0._25_7_;
			WStack_c0.weapon = WStack_a0.weapon;
			pSVar16 = Wardraft_Combat_DeathMessages.ForVictim(&WStack_c0,nameOf,s);
			pWVar13 = this.__8__1;
			if ((pWVar13 == null) || (pWVar10 = pWVar13.core, pWVar10 == null)) goto code_r0x02b86680;
			if ((pWVar10._LocalDead_k__BackingField == false) || (pWVar10._LocalDeathCause_k__BackingField != 5)) {
				bVar3 = false;
			}
			else {
				if ((pSVar16 == null) || (__this_01 = System_String.ToUpperInvariant(pSVar16), __this_01 == null)) goto code_r0x02b86680;
				bVar3 = System_String.Contains(__this_01,"BARBED WIRE");
				pWVar13 = this.__8__1;
				if (pWVar13 == null) goto code_r0x02b86680;
			}
			if (pWVar13.core == null) goto code_r0x02b86680;
			WStack_a0.victim._0_1_ = pWVar13.core._LocalDead_k__BackingField;
			pIVar4 = func_0x02600b74(bool_TypeInfo,&WStack_a0);
			if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
			iStack_44 = CONCAT31(iStack_44._1_3_,pWVar10._LocalDeathCause_k__BackingField);
			pIVar5 = func_0x02600b74(Wardraft_Combat_DamageCause_TypeInfo,&iStack_44);
			pSVar16 = System_String.Format("2. bled out on the wire: dead {0}, cause {1}, death screen text '{2}'",pIVar4,pIVar5,pSVar16);
			if (__this_02 == null) goto code_r0x02b86680;
			Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,bVar3,pSVar16);
			fVar24 = UnityEngine_Time.get_time();
			this._rw_5__13 = fVar24 + 9.0;
		code_r0x02b865d8:
			if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
			if ((pWVar10._LocalDead_k__BackingField == false) || (fVar24 = UnityEngine_Time.get_time(), this._rw_5__13 <= fVar24)) {
				pIVar4 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar4,0.5);
				this.__2__current = pIVar4;
				func_0x026009b8(&this.__2__current,pIVar4);
				iVar7 = 6;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 5;
			}
			goto code_r0x02b86650;
		case 5:
			this.__1__state = -1;
			goto code_r0x02b865d8;
		case 6:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
			bVar3 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar10);
			if (bVar3) {
				if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
				Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar10);
			}
			if (__this_02 == null) goto code_r0x02b86680;
			pGVar14 = __this_02.loco;
			fVar25 = (this._A_5__3).center.x;
			fVar26 = __this_02.wallTop;
			fVar24 = Wardraft_Maps_PlayableArea.get_MaxZ(&this._A_5__3);
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar27.y = fVar26 + 0.25;
			UVar27.x = fVar25 + -5.0;
			UVar27.z = fVar24 + -0.05;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar14,UVar27,0.0);
			Wardraft_Player_LocomotionTeleport.SetFrozen(__this_02.loco,true);
			if (this._hazard_5__2 == null) goto code_r0x02b86680;
			this._ticksH_5__14 = this._hazard_5__2._Ticks_k__BackingField;
			if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
			this._hpH_5__15 = pWVar10._LocalHealth_k__BackingField;
			pIVar4 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar4,0.3);
			this.__2__current = pIVar4;
			func_0x026009b8(&this.__2__current,pIVar4);
			iVar7 = 7;
			goto code_r0x02b86650;
		case 7:
			pWVar9 = this._hazard_5__2;
			this.__1__state = -1;
			if (pWVar9 != null) {
				if ((this._ticksH_5__14 < pWVar9._Ticks_k__BackingField) && (bVar3 = System_String.op_Equality(pWVar9._LastPart_k__BackingField,"head"), bVar3)) {
					if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
					bVar3 = pWVar10._LocalHealth_k__BackingField == this._hpH_5__15 + -10;
				}
				else {
					bVar3 = false;
				}
				if (this._hazard_5__2 != null) {
					pSVar16 = this._hazard_5__2._LastPart_k__BackingField;
					WStack_a0.victim = this._hpH_5__15;
					pIVar4 = func_0x02600b74(int_TypeInfo,&WStack_a0);
					if ((this.__8__1 != null) && (pWVar10 = this.__8__1.core, pWVar10 != null)) {
						iStack_44 = pWVar10._LocalHealth_k__BackingField;
						pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
						pSVar16 = System_String.Format("2. head in the wire hurts too ({0}, {1} -> {2})",pSVar16,pIVar4,pIVar5);
						if (__this_02 != null) {
							Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,bVar3,pSVar16);
							pGVar14 = __this_02.loco;
							if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Player_LocomotionTeleport.SetFrozen(pGVar14,false);
							__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
							if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							x = Wardraft_Combat_SpawnPoint.PickFarthest(__this_00,1);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar3) {
								if (x == null) goto code_r0x02b86680;
								pGVar14 = __this_02.loco;
								pUVar6 = UnityEngine_Component.get_transform(x);
								if (pUVar6 == null) goto code_r0x02b86680;
								UVar27 = UnityEngine_Transform.get_position(pUVar6);
								pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar24 = (pUVar11.upVector).x;
								fVar25 = (pUVar11.upVector).y;
								fVar26 = (pUVar11.upVector).z;
								pUVar6 = UnityEngine_Component.get_transform(x);
								if (pUVar6 == null) goto code_r0x02b86680;
								uVar19 = 0;
								uVar21 = 0;
								UVar28 = UnityEngine_Transform.get_eulerAngles(pUVar6);
								if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UVar28.x,CONCAT44(uVar19,UVar28.y),CONCAT44(uVar21,UVar28.z));
								}
								headPosition.y = UVar27.y + fVar25 * 1.6;
								headPosition.x = UVar27.x + fVar24 * 1.6;
								headPosition.z = UVar27.z + fVar26 * 1.6;
								Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar14,headPosition,UVar28.y);
							}
							pIVar4 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar4,0.3);
							this.__2__current = pIVar4;
							func_0x026009b8(&this.__2__current,pIVar4);
							iVar7 = 8;
							goto code_r0x02b86650;
						}
					}
				}
			}
			goto code_r0x02b86680;
		case 8:
			this.__1__state = -1;
			return false;
		}
		if (pWVar13.core != null) {
			bVar3 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar13.core);
			if (bVar3) {
				if ((this.__8__1 == null) || (pWVar10 = this.__8__1.core, pWVar10 == null)) goto code_r0x02b86680;
				Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar10);
			}
			if (__this_02 != null) {
				fVar25 = (this._A_5__3).center.x;
				fVar26 = __this_02.wallTop;
				fVar24 = Wardraft_Maps_PlayableArea.get_MaxZ(&this._A_5__3);
				fVar25 = fVar25 + 5.0;
				fVar26 = fVar26 + -0.3;
				(this._hp_5__4).x = fVar25;
				(this._hp_5__4).y = fVar26;
				(this._hp_5__4).z = fVar24 + -0.9;
				pGVar14 = __this_02.loco;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar28.y = fVar26;
				UVar28.x = fVar25;
				UVar28.z = fVar24 + -0.9;
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar14,UVar28,0.0);
				Wardraft_Player_LocomotionTeleport.SetFrozen(__this_02.loco,true);
				if ((this.__8__1 != null) && (pWVar10 = this.__8__1.core, pWVar10 != null)) {
					this._hp0_5__5 = pWVar10._LocalHealth_k__BackingField;
					if (this._hazard_5__2 != null) {
						this._ticks0_5__6 = this._hazard_5__2._Ticks_k__BackingField;
						if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this._puffs0_5__7 = Wardraft_Combat_BloodPuff._Played_k__BackingField;
						fVar25 = (this._hp_5__4).x;
						this._fx0_5__8 = Wardraft_Maps_BarbedWireFx._Played_k__BackingField;
						fVar26 = __this_02.wallTop;
						fVar24 = Wardraft_Maps_PlayableArea.get_MaxZ(&this._A_5__3);
						(this._handInWire_5__9).x = fVar25 + 0.2;
						(this._handInWire_5__9).y = fVar26 + 0.25;
						(this._handInWire_5__9).z = fVar24 + 0.3;
						fVar24 = UnityEngine_Time.get_time();
						this._start_5__10 = fVar24;
		code_r0x02b860c4:
						fVar24 = UnityEngine_Time.get_time();
						if (1.15 <= fVar24 - this._start_5__10) {
							if (((this.__8__1 != null) && (pWVar10 = this.__8__1.core, pWVar10 != null)) && (pWVar9 = this._hazard_5__2, pWVar9 != null)) {
								bVar3 = false;
								iVar7 = this._hp0_5__5 - pWVar10._LocalHealth_k__BackingField;
								if ((pWVar9._Ticks_k__BackingField - this._ticks0_5__6 == 3) && (iVar7 == 0x1e)) {
									bVar3 = System_String.op_Equality(pWVar9._LastPart_k__BackingField,"right hand");
									pWVar9 = this._hazard_5__2;
									if (pWVar9 == null) goto code_r0x02b86680;
								}
								WStack_a0.victim = pWVar9._Ticks_k__BackingField - this._ticks0_5__6;
								pIVar4 = func_0x02600b74(int_TypeInfo,&WStack_a0);
								iStack_44 = iVar7;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
								if ((this._hazard_5__2 != null) && (pSVar16 = System_String.Format("2. hand in the barbed wire for 1.15 s: {0} ticks, {1} damage (10 every 0.5 s from the first touch), part {2}",pIVar4,pIVar5,  this._hazard_5__2._LastPart_k__BackingField), __this_02 != null)) {
									Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,bVar3,pSVar16);
									if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (this._puffs0_5__7 < Wardraft_Combat_BloodPuff._Played_k__BackingField) {
										bVar3 = this._fx0_5__8 < Wardraft_Maps_BarbedWireFx. _Played_k__BackingField;
									}
									else {
										bVar3 = false;
									}
									if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									WStack_a0.victim = Wardraft_Combat_BloodPuff._Played_k__BackingField - this._puffs0_5__7;
									pIVar4 = func_0x02600b74(int_TypeInfo,&WStack_a0);
									iStack_44 = Wardraft_Maps_BarbedWireFx. _Played_k__BackingField - this._fx0_5__8;
									pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
									pSVar16 = System_String.Format("2. blood puff ({0}) + cut / scrape sound ({1}) at the contact",pIVar4,pIVar5);
									Wardraft_Dev_WinterBoundarySweepTest.Check(__this_02,bVar3,pSVar16);
									if (__this_02.loco != null) {
										pUVar6 = __this_02.loco.rightHandFollower;
										uVar22 = (this._hp_5__4).x;
										uVar23 = (this._hp_5__4).y;
										fVar24 = (this._hp_5__4).z;
										if (pUVar6 != null) {
											pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar17 = (pUVar11.backVector).x;
											uVar20 = (pUVar11.backVector).y;
											value.z = fVar24 + (pUVar11.backVector).z * 0.5;
											value.x = (float)uVar22 + (float)uVar17 * 0.5;
											value.y = (float)uVar23 + (float)uVar20 * 0.5;
											UnityEngine_Transform.set_position(pUVar6,value);
											if ((this.__8__1 != null) && (pWVar10 = this.__8__1.core, pWVar10 != null)) {
												this._hpOut_5__11 = pWVar10._LocalHealth_k__BackingField;
												pIVar4 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
												UnityEngine_WaitForSeconds.ctor(pIVar4,1.2);
												this.__2__current = pIVar4;
												func_0x026009b8(&this.__2__current,pIVar4);
												iVar7 = 3;
												goto code_r0x02b86650;
											}
										}
									}
								}
							}
						}
						else if (((__this_02 != null) && (__this_02.loco != null)) && (pUVar6 = __this_02.loco.rightHandFollower, pUVar6 != null)) {
							UnityEngine_Transform.set_position(pUVar6,this._handInWire_5__9);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar7 = 2;
		code_r0x02b86650:
							this.__1__state = iVar7;
							return true;
						}
					}
				}
			}
		}
		code_r0x02b86680:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterBoundarySweepTest_<WireTest>d__27_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class WinterBoundarySweepTest : MonoBehaviour // TypeDefIndex: 1556
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private StringBuilder log; // 0x20
	private Player loco; // 0x28
	private Transform head; // 0x30
	private Transform left; // 0x38
	private Transform right; // 0x40
	private Rigidbody rb; // 0x48
	private Behaviour[] tracking; // 0x50
	private MapDefinition map; // 0x58
	private float wallTop; // 0x60
	private WinterBoundarySweepTest.Watcher watcher; // 0x68
	private int invalidAttempts; // 0x70
	private int topGrabsTouched; // 0x74

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WinterBoundarySweepTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
		}
		Wardraft_Dev_WinterBoundarySweepTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WinterBoundarySweepTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_WinterBoundarySweepTest. _LastReport_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WinterBoundarySweepTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
		}
		Wardraft_Dev_WinterBoundarySweepTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run")]
	public void Run()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_WinterBoundarySweepTest._Running_k__BackingField == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_WinterBoundarySweepTest.RunAll(this,method_00);
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return;
	}

	private void Check(bool ok, string line)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar7;

		if (ok) {
			ppSVar6 = &"PASS ";
		}
		else {
			if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_WinterBoundarySweepTest._Failures_k__BackingField;
			if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_WinterBoundarySweepTest._Failures_k__BackingField = iVar1 + 1;
			ppSVar6 = &"FAIL ";
		}
		__this_00 = this.log;
		pSVar5 = System_String.Concat(*ppSVar6,line);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar7 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar7.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar7.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar7[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar7.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar7[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar7.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<RunAll>d__25))]
	private IEnumerator RunAll()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<RunAll>d__25_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		Il2CppObject *arg0;
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_34;

		pSVar3 = this.log;
		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		pSVar1 = "ALL CHECKS PASSED.";
		if (Wardraft_Dev_WinterBoundarySweepTest._Failures_k__BackingField != 0)
		{
			if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_34 = Wardraft_Dev_WinterBoundarySweepTest. _Failures_k__BackingField;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar1 = System_String.Format("{0} CHECK(S) FAILED.",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar1);
			pSVar3 = this.log;
			if (pSVar3 != null) {
				pSVar1 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterBoundarySweepTest_TypeInfo);
				}
				if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_Dev_WinterBoundarySweepTest. _LastReport_k__BackingField;
				*ppSVar2 = pSVar1;
				func_0x026009b8(ppSVar2,pSVar1);
				if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = Wardraft_Dev_WinterBoundarySweepTest. _LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar1);
				if ((Wardraft_Dev_WinterBoundarySweepTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_WinterBoundarySweepTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<WireTest>d__27))]
	private IEnumerator WireTest()
	{
		Wardraft_Dev_WinterBoundarySweepTest__WireTest_d__27_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<WireTest>d__27_TypeInfo,method);
		Wardraft_Dev_WinterBoundarySweepTest_<WireTest>d__27.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<Attempt>d__28))]
	private IEnumerator Attempt(Vector3 groundPoint, float height, Vector3 wallRight, Vector3 wallLeft, Action<float> rise)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<Attempt>d__28_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[3].klass = this;
		func_0x026009b8(__this_00 + 3,this);
		*(float *)&__this_00[2].monitor = groundPoint.x;
		*(float *)((long)&__this_00[2].monitor + 4) = groundPoint.y;
		*(float *)&__this_00[2].field_0x10 = groundPoint.z;
		*(float *)&__this_00[1].monitor = wallRight.x;
		*(float *)((long)&__this_00[1].monitor + 4) = wallRight.y;
		*(float *)&__this_00[3].monitor = height;
		*(float *)&__this_00[2].klass = wallLeft.y;
		*(float *)((long)&__this_00[2].klass + 4) = wallLeft.z;
		*(float *)&__this_00[1].field_0x10 = wallRight.z;
		*(float *)&__this_00[1].field_0x14 = wallLeft.x;
		*(System_Action_float__o **)&__this_00[3].field_0x10 = rise;
		func_0x026009b8(&__this_00[3].field_0x10,rise);
		return __this_00;
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<TopGrab>d__31))]
	private IEnumerator TopGrab(Vector3 toWall)
	{
		Wardraft_Dev_WinterBoundarySweepTest__TopGrab_d__31_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<TopGrab>d__31_TypeInfo,method);
		Wardraft_Dev_WinterBoundarySweepTest_<TopGrab>d__31.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			(__this_00.toWall).x = toWall.x;
			(__this_00.toWall).y = toWall.y;
			(__this_00.toWall).z = toWall.z;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private float TopDepth()
	{
		UnityEngine_Vector3_o direction;
		bool bVar1;
		Wardraft_Maps_MapDefinition_o *pWVar2;
		float fVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o origin;
		undefined1 auVar8 [16];
		Wardraft_Maps_PlayableArea_o WStack_90;

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		pWVar2 = this.map;
		if (pWVar2 == null) {
			ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
		}
		WStack_90._8_8_ = *(undefined8 *)&(pWVar2.area).center.z;
		uVar4._0_4_ = (pWVar2.area).center.x;
		uVar4._4_4_ = (pWVar2.area).center.y;
		WStack_90.ceiling = (pWVar2.area).ceiling;
		WStack_90.tolerance = (pWVar2.area).tolerance;
		WStack_90._16_8_ = *(undefined8 *)&(pWVar2.area).size.y;
		fVar5 = this.wallTop;
		WStack_90.center._0_8_ = uVar4;
		Wardraft_Maps_PlayableArea.get_MaxZ(&WStack_90);
		fVar7 = 0.0;
		fVar6 = 0.0;
		do {
			fVar3 = Wardraft_Maps_PlayableArea.get_MaxZ(&WStack_90);
			direction = UnityEngine_Vector3.downVector;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			origin.z = fVar6 + fVar3 + -0.005;
			origin.y = fVar5 + 0.5;
			origin.x = (float)uVar4;
			bVar1 = UnityEngine_Physics.Raycast(origin,direction,0.6,1,1);
			fVar3 = fVar6;
			if (!bVar1) {
				fVar3 = fVar7;
			}
			fVar7 = fVar3;
			fVar6 = fVar6 + 0.01;
		} while (fVar6 < 1.5);
		return fVar7;
	}

	private Vector3 Off(Transform hand)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;

		if (hand != null) {
			UVar1 = UnityEngine_Transform.get_position(hand);
			if (this.head != null) {
				UVar2 = UnityEngine_Transform.get_position(this.head);
				UVar3.x = UVar1.x - UVar2.x;
				UVar3.y = UVar1.y - UVar2.y;
				UVar3.z = UVar1.z - UVar2.z;
				return UVar3;
			}
		}
		ThrowNullReferenceException();
	}

	private void HandsHome()
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o value;

		if (this.head != null) {
			UVar11 = UnityEngine_Transform.get_forward(this.head);
			fVar7 = UVar11.z;
			fVar6 = UVar11.y;
			fVar5 = UVar11.x;
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar10 = (pUVar1.upVector).x;
			fVar9 = (pUVar1.upVector).y;
			fVar8 = (pUVar1.upVector).z;
			fVar3 = fVar8 * fVar8 + fVar10 * fVar10 + fVar9 * fVar9;
			if (UnityEngine_Mathf.Epsilon <= fVar3) {
				fVar4 = fVar7 * fVar8 + fVar5 * fVar10 + fVar6 * fVar9;
				fVar5 = fVar5 - (fVar10 * fVar4) / fVar3;
				fVar6 = fVar6 - (fVar9 * fVar4) / fVar3;
				fVar7 = fVar7 - (fVar8 * fVar4) / fVar3;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6);
			if (fVar8 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar5 = (pUVar1.zeroVector).x;
				fVar6 = (pUVar1.zeroVector).y;
				fVar7 = (pUVar1.zeroVector).z;
			}
			else {
				fVar5 = fVar5 / fVar8;
				fVar6 = fVar6 / fVar8;
				fVar7 = fVar7 / fVar8;
			}
			if (this.head != null) {
				pUVar2 = this.left;
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar1.upVector).x;
				fVar9 = (pUVar1.upVector).y;
				fVar10 = (pUVar1.upVector).z;
				UVar11 = UnityEngine_Transform.get_position(this.head);
				if (pUVar2 != null) {
					pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
					value.z = fVar7 * 0.1 + (UVar11.z - (fVar6 * fVar8 - fVar5 * fVar9) * 0.3) + (pUVar1.upVector).z * 0.2;
					value.y = fVar6 * 0.1 + (UVar11.y - (fVar5 * fVar10 - fVar7 * fVar8) * 0.3) + (pUVar1.upVector).y * 0.2;
					value.x = fVar5 * 0.1 + (UVar11.x - (fVar7 * fVar9 - fVar6 * fVar10) * 0.3) + (pUVar1.upVector).x * 0.2;
					UnityEngine_Transform.set_position(pUVar2,value);
					if (this.head != null) {
						pUVar2 = this.right;
						UnityEngine_Transform.get_position(this.head);
						if (pUVar2 != null) {
							if (pcRam0000000005e1b328 == (code *)0x0) {
								pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b328)(pUVar2,&stack0xffffffffffffffd0);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<Move>d__35))]
	private IEnumerator Move(Transform hand, Vector3 targetOffset, float seconds)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<Move>d__35_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(UnityEngine_Transform_o **)&__this_00[1].field_0x10 = hand;
		func_0x026009b8(&__this_00[1].field_0x10,hand);
		*(float *)&__this_00[2].monitor = targetOffset.y;
		*(float *)((long)&__this_00[2].monitor + 4) = targetOffset.z;
		*(float *)&__this_00[2].klass = seconds;
		*(float *)((long)&__this_00[2].klass + 4) = targetOffset.x;
		return __this_00;
	}

	private bool Touching(Transform hand)
	{
		long lVar1;
		bool bVar2;
		UnityEngine_Transform_o *y;

		y = this.right;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(hand,y);
		if (this.loco != null) {
			lVar1 = 0xf8;
			if (bVar2) {
				lVar1 = 0xf9;
			}
			return (bool)*(undefined1 *)((long)&this.loco.klass + lVar1);
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<Approach>d__37))]
	private IEnumerator Approach(Transform hand, Vector3 toWall, float side)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<Approach>d__37_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		__this_00[2].klass = hand;
		func_0x026009b8(__this_00 + 2,hand);
		*(float *)&__this_00[1].monitor = toWall.x;
		*(float *)((long)&__this_00[1].monitor + 4) = toWall.y;
		*(float *)&__this_00[1].field_0x10 = toWall.z;
		*(float *)&__this_00[2].field_0x10 = side;
		return __this_00;
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<Stroke>d__38))]
	private IEnumerator Stroke(Transform hand, Vector3 toWall, float side)
	{
		Wardraft_Dev_WinterBoundarySweepTest__Stroke_d__38_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<Stroke>d__38_TypeInfo);
		Wardraft_Dev_WinterBoundarySweepTest_<Stroke>d__38.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.hand = hand;
			func_0x026009b8(&__this_00.hand,hand);
			(__this_00.toWall).x = toWall.x;
			(__this_00.toWall).y = toWall.y;
			(__this_00.toWall).z = toWall.z;
			__this_00.side = side;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WinterBoundarySweepTest.<PlantOnFloor>d__39))]
	private IEnumerator PlantOnFloor(Transform hand, float side)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterBoundarySweepTest_<PlantOnFloor>d__39_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[2].klass = hand;
		func_0x026009b8(__this_00 + 2,hand);
		*(float *)&__this_00[1].field_0x10 = side;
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_WinterBoundarySweepTest. _LastReport_k__BackingField;
		*ppSVar4 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

