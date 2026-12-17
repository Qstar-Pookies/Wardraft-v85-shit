// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class HandUnstickSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 1061
{
	// Fields
	public float climbOn; // 0x10
	public float dragOn; // 0x14
	public float climbOff; // 0x18
	public float dragOff; // 0x1C
	public Action<float> <>9__2; // 0x20
	public Action<float> <>9__3; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__2(float r)
	{
		this.climbOn = r;
		return;
	}

	internal void <Test>b__0(float r)
	{
		this.dragOn = r;
		return;
	}

	internal void <Test>b__3(float r)
	{
		this.climbOff = r;
		return;
	}

	internal void <Test>b__1(float r)
	{
		this.dragOff = r;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct HandUnstickSelfTest.<>c__DisplayClass34_0 // TypeDefIndex: 1062
{
	// Fields
	public Vector3 eye; // 0x0
	public float y; // 0xC
	public Vector3 rd; // 0x10
	public Vector3 f; // 0x1C
}

// Namespace: 
[CompilerGenerated]
private sealed class HandUnstickSelfTest.<Climb>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1063
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	public Action<float> result; // 0x28
	private GameObject <wall>5__2; // 0x30
	private float <y0>5__3; // 0x38
	private int <i>5__4; // 0x3C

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
		Wardraft_Dev_HandUnstickSelfTest_o *extraout_x0;
		UnityEngine_GameObject_o *pUVar2;
		Wardraft_Dev_HandUnstickSelfTest_c *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x2;
		int iVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Dev_HandUnstickSelfTest_o *pWVar8;
		UnityEngine_Transform_o *__this_00;
		System_Action_float__o *pSVar9;
		UnityEngine_Object_o *obj;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined8 in_d1;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o targetLocal;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o size;

		uVar14 = (undefined4)((ulong)in_d1 >> 0x20);
		bVar1 = false;
		if (6 < (uint)this.__1__state) {
			return false;
		}
		pWVar8 = this.__4__this;
		iVar6 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (pWVar8 == null) break;
			Wardraft_Dev_HandUnstickSelfTest.HandsUp(pWVar8,method);
			pWVar3 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
			if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			pSVar4 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.6,pWVar3);
			this.__2__current = pSVar4;
			func_0x026009b8();
			iVar6 = 1;
			bVar1 = true;
			goto code_r0x029afbd4;
		case 1:
			this.__1__state = -1;
			if (pWVar8 != null) {
				UVar17 = Wardraft_Dev_HandUnstickSelfTest.get_Fwd(pWVar8,method);
				if (pWVar8.body != null) {
					UVar16 = UnityEngine_Transform.get_position(pWVar8.body);
					pWVar8 = extraout_x0;
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					centre.x = UVar17.x * 0.55 + UVar16.x + (pUVar7.upVector).x * 0.5;
					centre.y = UVar17.y * 0.55 + UVar16.y + (pUVar7.upVector).y * 0.5;
					centre.z = UVar17.z * 0.55 + UVar16.z + (pUVar7.upVector).z * 0.5;
					size.z = 0.2;
					size.x = 2.0;
					size.y = 4.0;
					pUVar2 = Wardraft_Dev_HandUnstickSelfTest.Box(pWVar8,"UnstickTestClimb",centre,size,UVar17,in_x2);
					this._wall_5__2 = pUVar2;
					func_0x026009b8();
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					bVar1 = true;
					iVar6 = 2;
					goto code_r0x029afbd4;
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((pWVar8 == null) || (pWVar8.right == null)) break;
			UVar17.z = 0.1;
			UVar17.x = 0.15;
			UVar17.y = 0.0;
			UnityEngine_Transform.set_localPosition(pWVar8.right,UVar17);
			this._i_5__4 = 0;
		code_r0x029afa88:
			if (pWVar8.player == null) break;
			if (pWVar8.player.wasRightHandTouching == false) {
				__this_00 = pWVar8.right;
				if (__this_00 != null) {
					UVar17 = UnityEngine_Transform.get_localPosition(__this_00);
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					value.x = UVar17.x + (pUVar7.forwardVector).x * 0.004;
					value.y = UVar17.y + (pUVar7.forwardVector).y * 0.004;
					value.z = UVar17.z + (pUVar7.forwardVector).z * 0.004;
					UnityEngine_Transform.set_localPosition(__this_00,value);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					bVar1 = true;
					iVar6 = 3;
					goto code_r0x029afbd4;
				}
				break;
			}
			goto code_r0x029afa98;
		case 3:
			this.__1__state = -1;
			iVar6 = this._i_5__4 + 1;
			this._i_5__4 = iVar6;
			if (iVar6 < 300) {
				if (pWVar8 == null) break;
				goto code_r0x029afa88;
			}
			if (pWVar8 == null) break;
		code_r0x029afa98:
			if (pWVar8.right != null) {
				UVar17 = UnityEngine_Transform.get_localPosition(pWVar8.right);
				pMVar5 = extraout_x1_03;
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				targetLocal.x = UVar17.x + (pUVar7.forwardVector).x * 0.01;
				targetLocal.y = UVar17.y + (pUVar7.forwardVector).y * 0.01;
				targetLocal.z = UVar17.z + (pUVar7.forwardVector).z * 0.01;
				pSVar4 = Wardraft_Dev_HandUnstickSelfTest.MoveRight(pWVar8,targetLocal,0.1,pMVar5);
				this.__2__current = pSVar4;
				func_0x026009b8();
				bVar1 = true;
				iVar6 = 4;
		code_r0x029afbd4:
				this.__1__state = iVar6;
				return bVar1;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((pWVar8 != null) && (pWVar8.body != null)) {
				UVar17 = UnityEngine_Transform.get_position(pWVar8.body);
				this._y0_5__3 = UVar17.y;
				if (pWVar8.right != null) {
					UVar17 = UnityEngine_Transform.get_localPosition(pWVar8.right);
					pMVar5 = extraout_x1_00;
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar12 = (pUVar7.downVector).x;
					uVar13 = (pUVar7.downVector).y;
					fVar15 = (pUVar7.downVector).z;
					if (cRam0000000005e09133 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09133 = '\x01';
						pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
						pMVar5 = extraout_x1_02;
					}
					uVar10 = (pUVar7.forwardVector).x;
					uVar11 = (pUVar7.forwardVector).y;
					UVar16.x = UVar17.x + (float)uVar12 * 0.3 + (float)uVar10 * 0.04;
					UVar16.z = UVar17.z + fVar15 * 0.3 + (pUVar7.forwardVector).z * 0.04;
					UVar16.y = UVar17.y + (float)uVar13 * 0.3 + (float)uVar11 * 0.04;
					pSVar4 = Wardraft_Dev_HandUnstickSelfTest.MoveRight(pWVar8,UVar16,0.5,pMVar5);
					this.__2__current = pSVar4;
					func_0x026009b8();
					bVar1 = true;
					iVar6 = 5;
					goto code_r0x029afbd4;
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((pWVar8 != null) && (pWVar8.body != null)) {
				pSVar9 = this.result;
				UVar17 = UnityEngine_Transform.get_position(pWVar8.body);
				if (pSVar9 != null) {
					(*(code *)pSVar9.invoke_impl) (UVar17.y - this._y0_5__3,CONCAT44(uVar14,UVar17.y),UVar17.z, pSVar9.method_code,pSVar9.method);
					obj = this._wall_5__2;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(obj);
					Wardraft_Dev_HandUnstickSelfTest.HandsUp(pWVar8,method_00);
					pWVar3 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
					if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar3 = func_0x02600b6c();
					}
					pSVar4 = Wardraft_Dev_HandUnstickSelfTest.Wait(1.5,pWVar3);
					this.__2__current = pSVar4;
					func_0x026009b8();
					bVar1 = true;
					iVar6 = 6;
					goto code_r0x029afbd4;
				}
			}
			break;
		case 6:
			goto code_r0x029afbd4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<Climb>d__36_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<Corner>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1064
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	public float offFace; // 0x28
	private HandUnstickSelfTest.<>c__DisplayClass34_0 <>8__1; // 0x2C
	public string label; // 0x58
	private GameObject <box>5__2; // 0x60
	private Vector3[] <local>5__3; // 0x68
	private float <maxHandJump>5__4; // 0x70
	private float <maxBodyJump>5__5; // 0x74
	private float <deepest>5__6; // 0x78
	private Vector3 <prevHand>5__7; // 0x7C
	private Vector3 <prevBody>5__8; // 0x88
	private Collider <col>5__9; // 0x98
	private int <seg>5__10; // 0xA0
	private float <len>5__11; // 0xA4
	private float <t>5__12; // 0xA8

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
		Wardraft_Dev_HandUnstickSelfTest___c__DisplayClass34_0_o *pWVar2;
		uint uVar3;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_00;
		long lVar4;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Collider_o *pUVar6;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		System_String_o *str1;
		Wardraft_Dev_HandUnstickSelfTest_c *pWVar9;
		System_Collections_IEnumerator_o *pSVar10;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		MethodInfo *method_03;
		int iVar11;
		UnityEngine_Vector3_array *pUVar12;
		uint uVar13;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_02;
		UnityEngine_Object_o *obj;
		bool ok;
		UnityEngine_Vector3_array **ppUVar14;
		System_String_o *pSVar15;
		long lVar16;
		ulong uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 in_s2;
		undefined4 uVar22;
		float fVar23;
		undefined4 uVar24;
		float fVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		float fVar28;
		undefined8 uVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o size;
		float fStack_98;
		float fStack_94;
		float fStack_48;
		float fStack_44;

		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_02 != null) {
				Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_02,method);
				pWVar9 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
				if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.6,pWVar9);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x029b0784;
		case 1:
			this.__1__state = -1;
			if (__this_02 == null) goto code_r0x029b0784;
			UVar39 = Wardraft_Dev_HandUnstickSelfTest.get_Fwd(__this_02,method);
			(this.__8__1).f.x = UVar39.x;
			(this.__8__1).f.y = UVar39.y;
			(this.__8__1).f.z = UVar39.z;
			UVar39 = Wardraft_Dev_HandUnstickSelfTest.get_RightDir(__this_02,method_00);
			(this.__8__1).rd.x = UVar39.x;
			(this.__8__1).rd.y = UVar39.y;
			(this.__8__1).rd.z = UVar39.z;
			if (__this_02.head == null) goto code_r0x029b0784;
			UVar39 = UnityEngine_Transform.get_position(__this_02.head);
			uVar22 = (this.__8__1).rd.x;
			uVar24 = (this.__8__1).rd.y;
			fVar32 = (this.__8__1).rd.z;
			uVar29 = NEON_fmov(0xbe800000,4);
			fVar31 = (this.__8__1).f.z;
			(this.__8__1).eye.x = UVar39.x;
			(this.__8__1).eye.y = UVar39.y;
			(this.__8__1).eye.z = UVar39.z;
			uVar37 = (this.__8__1).f.x;
			uVar38 = (this.__8__1).f.y;
			UVar40.y = (float)uVar38;
			UVar40.x = (float)uVar37;
			UVar41.x = UVar39.x + (float)uVar37 * 0.8 + (float)uVar22 * (float)uVar29;
			UVar41.z = UVar39.z + fVar31 * 0.8 + fVar32 * -0.25;
			UVar40.z = fVar31;
			UVar41.y = UVar39.y + -0.3 + (float)uVar38 * 0.8 + (float)uVar24 * (float)((ulong)uVar29 >> 0x20);
			size.z = 0.8;
			size.x = 0.8;
			size.y = 2.6;
			pUVar5 = Wardraft_Dev_HandUnstickSelfTest.Box(__this_00,"UnstickTestCorner",UVar41,size,UVar40,in_x2);
			this._box_5__2 = pUVar5;
			func_0x026009b8();
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar11 = 2;
			goto code_r0x029b0748;
		case 2:
			this.__1__state = -1;
			(this.__8__1).y = -0.25;
			pWVar2 = &this.__8__1;
			lVar4 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			fVar31 = this.offFace;
			if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo);
			}
			fVar31 = 0.4 - fVar31;
			uVar18 = Wardraft_Dev_HandUnstickSelfTest.<Corner>g__P_34_0(0xbe800000,pWVar2);
			if (lVar4 == 0) goto code_r0x029b0784;
			if (*(int *)(lVar4 + 0x18) != 0) {
				*(undefined4 *)(lVar4 + 0x20) = uVar18;
				*(float *)(lVar4 + 0x24) = fVar31;
				*(undefined4 *)(lVar4 + 0x28) = in_s2;
				fVar31 = 0.4 - this.offFace;
				uVar18 = Wardraft_Dev_HandUnstickSelfTest.<Corner>g__P_34_0(0x3e19999a,pWVar2);
				if (1 < *(uint *)(lVar4 + 0x18)) {
					*(undefined4 *)(lVar4 + 0x2c) = uVar18;
					*(float *)(lVar4 + 0x30) = fVar31;
					*(undefined4 *)(lVar4 + 0x34) = in_s2;
					fVar31 = 0.4 - this.offFace;
					uVar18 = Wardraft_Dev_HandUnstickSelfTest.<Corner>g__P_34_0(this.offFace + 0.15,pWVar2);
					if (2 < *(uint *)(lVar4 + 0x18)) {
						*(undefined4 *)(lVar4 + 0x38) = uVar18;
						*(float *)(lVar4 + 0x3c) = fVar31;
						*(undefined4 *)(lVar4 + 0x40) = in_s2;
						uVar19 = 0x3f400000;
						uVar18 = Wardraft_Dev_HandUnstickSelfTest.<Corner>g__P_34_0(this.offFace + 0.15,pWVar2);
						if (3 < *(uint *)(lVar4 + 0x18)) {
							*(undefined4 *)(lVar4 + 0x44) = uVar18;
							*(undefined4 *)(lVar4 + 0x48) = uVar19;
							*(undefined4 *)(lVar4 + 0x4c) = in_s2;
							pUVar12 = func_0x02600adc(UnityEngine_Vector3___TypeInfo);
							ppUVar14 = &this._local_5__3;
							*ppUVar14 = pUVar12;
							func_0x026009b8(ppUVar14,pUVar12);
							if (*(int *)(lVar4 + 0x18) < 1) {
								if (__this_02 == null) goto code_r0x029b0784;
							}
							else {
								if (__this_02 == null) goto code_r0x029b0784;
								lVar16 = 0;
								uVar17 = 0;
								do {
									if (__this_02.right == null) goto code_r0x029b0784;
									pUVar12 = *ppUVar14;
									__this_01 = UnityEngine_Transform.get_parent(__this_02.right);
									if (*(uint *)(lVar4 + 0x18) <= uVar17) goto code_r0x029b0788;
									if (__this_01 == null) goto code_r0x029b0784;
									UVar39 = UnityEngine_Transform.InverseTransformPoint(__this_01,*(lVar4 + lVar16 + 0x20));
									if (pUVar12 == null) goto code_r0x029b0784;
									if ((uint)pUVar12.Length <= uVar17) goto code_r0x029b0788;
									*(float *)((long)&pUVar12[0].x + lVar16) = UVar39.x;
									*(float *)((long)&pUVar12[0].y + lVar16) = UVar39.y;
									*(float *)((long)&pUVar12[0].z + lVar16) = UVar39.z;
									uVar17 = uVar17 + 1;
									lVar16 = lVar16 + 0xc;
								} while ((long)uVar17 < (long)*(int *)(lVar4 + 0x18));
							}
							pUVar12 = *ppUVar14;
							if (pUVar12 != null) {
								if ((int)pUVar12.Length == 0) goto code_r0x029b0788;
								if (__this_02.right != null) {
									UnityEngine_Transform.set_localPosition(__this_02.right,pUVar12[0]);
									pWVar9 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
									if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
										pWVar9 = func_0x02600b6c();
									}
									pSVar10 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.3,pWVar9);
									this.__2__current = pSVar10;
									func_0x026009b8(&this.__2__current,pSVar10);
									iVar11 = 3;
									goto code_r0x029b0748;
								}
							}
							goto code_r0x029b0784;
						}
					}
				}
			}
			goto code_r0x029b0788;
		case 3:
			this._maxHandJump_5__4 = 0.0;
			this._maxBodyJump_5__5 = 0.0;
			this.__1__state = -1;
			this._deepest_5__6 = 0.0;
			if (__this_02 == null) goto code_r0x029b0784;
			UVar39 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_02,method);
			(this._prevHand_5__7).x = UVar39.x;
			(this._prevHand_5__7).y = UVar39.y;
			(this._prevHand_5__7).z = UVar39.z;
			if (__this_02.body == null) goto code_r0x029b0784;
			UVar39 = UnityEngine_Transform.get_position(__this_02.body);
			pUVar5 = this._box_5__2;
			(this._prevBody_5__8).x = UVar39.x;
			(this._prevBody_5__8).y = UVar39.y;
			(this._prevBody_5__8).z = UVar39.z;
			if (pUVar5 == null) goto code_r0x029b0784;
			pUVar6 =  UnityEngine_GameObject.GetComponent<object>(pUVar5, Method_UnityEngine_GameObject_GetComponent<Collider>__);
			this._col_5__9 = pUVar6;
			func_0x026009b8(&this._col_5__9,pUVar6);
			uVar13 = 0;
			this._seg_5__10 = 0;
		code_r0x029b02b0:
			pUVar12 = this._local_5__3;
			if (pUVar12 == null) goto code_r0x029b0784;
			uVar3 = (uint)pUVar12.Length;
			if ((int)(uVar3 - 1) <= (int)uVar13) {
				pWVar9 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
				if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.3,pWVar9);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar11 = 5;
				goto code_r0x029b0748;
			}
			if ((uVar3 <= uVar13) || (uVar1 = uVar13 + 1, uVar3 <= uVar1)) goto code_r0x029b0788;
			fVar33 = pUVar12[(int)uVar13].x;
			fVar32 = pUVar12[(int)uVar13].y;
			fVar34 = pUVar12[(int)uVar13].z;
			fVar31 = pUVar12[(int)uVar1].x;
			fVar30 = pUVar12[(int)uVar1].y;
			fVar36 = pUVar12[(int)uVar1].z;
			fVar33 = fVar33 - fVar31;
			fVar32 = fVar32 - fVar30;
			fVar34 = fVar34 - fVar36;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = 0.0;
			this._t_5__12 = 0.0;
			this._len_5__11 = SQRT(fVar34 * fVar34 + fVar33 * fVar33 + fVar32 * fVar32);
			break;
		case 4:
			this.__1__state = -1;
			if (__this_02 == null) goto code_r0x029b0784;
			Wardraft_Dev_HandUnstickSelfTest.HeadCheck(__this_02,this._box_5__2,in_x2);
			UVar39 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_02,method_01);
			fVar33 = UVar39.z;
			fVar34 = UVar39.y;
			fVar32 = UVar39.x;
			fVar31 = this._maxHandJump_5__4;
			fVar35 = (this._prevHand_5__7).x;
			fVar36 = (this._prevHand_5__7).y;
			fVar30 = (this._prevHand_5__7).z;
			fVar35 = fVar32 - fVar35;
			fVar36 = fVar34 - fVar36;
			fVar30 = fVar33 - fVar30;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar30 = SQRT(fVar30 * fVar30 + fVar35 * fVar35 + fVar36 * fVar36);
			if (fVar31 <= fVar30) {
				fVar31 = fVar30;
			}
			this._maxHandJump_5__4 = fVar31;
			if (__this_02.body == null) goto code_r0x029b0784;
			fVar31 = this._maxBodyJump_5__5;
			UVar40 = UnityEngine_Transform.get_position(__this_02.body);
			fVar35 = (this._prevBody_5__8).x;
			fVar30 = (this._prevBody_5__8).y;
			fVar36 = (this._prevBody_5__8).z;
			fVar35 = UVar40.x - fVar35;
			fVar30 = UVar40.y - fVar30;
			fVar36 = UVar40.z - fVar36;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar30 = SQRT(fVar36 * fVar36 + fVar35 * fVar35 + fVar30 * fVar30);
			if (fVar31 <= fVar30) {
				fVar31 = fVar30;
			}
			this._maxBodyJump_5__5 = fVar31;
			if (this._col_5__9 == null) goto code_r0x029b0784;
			UVar40 = UnityEngine_Collider.ClosestPoint(this._col_5__9,UVar39);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._col_5__9 == null) goto code_r0x029b0784;
			UVar39 = UnityEngine_Collider.ClosestPoint(this._col_5__9,UVar39);
			if (__this_02.player == null) goto code_r0x029b0784;
			fVar23 = UVar40.x - fVar32;
			fVar25 = UVar40.y - fVar34;
			fVar30 = UVar39.x - fVar32;
			fVar36 = UVar39.y - fVar34;
			fVar28 = UVar40.z - fVar33;
			fVar31 = __this_02.player.minimumRaycastDistance;
			fVar35 = UVar39.z - fVar33;
			if (1e-08 <= fVar35 * fVar35 + fVar30 * fVar30 + fVar36 * fVar36) {
				fVar31 = fVar31 - SQRT(fVar28 * fVar28 + fVar23 * fVar23 + fVar25 * fVar25);
			}
			fVar30 = this._deepest_5__6;
			if (this._deepest_5__6 <= fVar31) {
				fVar30 = fVar31;
			}
			this._deepest_5__6 = fVar30;
			(this._prevHand_5__7).x = fVar32;
			(this._prevHand_5__7).y = fVar34;
			(this._prevHand_5__7).z = fVar33;
			if (__this_02.body == null) goto code_r0x029b0784;
			UVar39 = UnityEngine_Transform.get_position(__this_02.body);
			fVar31 = this._t_5__12;
			(this._prevBody_5__8).x = UVar39.x;
			(this._prevBody_5__8).y = UVar39.y;
			(this._prevBody_5__8).z = UVar39.z;
			if (1.0 <= fVar31) {
				uVar13 = this._seg_5__10 + 1;
				this._seg_5__10 = uVar13;
				goto code_r0x029b02b0;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_02 != null) {
				UVar39 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_02,method);
				if (__this_02.right != null) {
					UVar40 = UnityEngine_Transform.get_position(__this_02.right);
					if (__this_02.right != null) {
						rotation = UnityEngine_Transform.get_rotation(__this_02.right);
						if (__this_02.player != null) {
							UVar41 = UnityEngine_Quaternion.op_Multiply(rotation,__this_02.player.rightHandOffset);
							fVar34 = UVar39.x - (UVar40.x + UVar41.x);
							fVar32 = UVar39.y - (UVar40.y + UVar41.y);
							fVar31 = UVar39.z - (UVar40.z + UVar41.z);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar31 = SQRT(fVar31 * fVar31 + fVar34 * fVar34 + fVar32 * fVar32);
							if ((0.05 <= this._maxHandJump_5__4) || (0.05 <= this._maxBodyJump_5__5)) {
								ok = false;
							}
							else if (0.012 <= this._deepest_5__6) {
								ok = false;
							}
							else {
								ok = fVar31 < 0.03;
							}
							pSVar15 = this.label;
							fStack_44 = this._maxHandJump_5__4 * 100.0;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_44);
							fStack_48 = this._maxBodyJump_5__5 * 100.0;
							pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_48);
							pSVar15 = System_String.Format("C. slide along a wall + round the corner ({0}): biggest hand step {1:F1} cm, body step {2:F1} cm, ",pSVar15,pIVar7,pIVar8);
							fStack_94 = this._deepest_5__6 * 100.0;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_94);
							fStack_98 = fVar31 * 100.0;
							pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_98);
							method_03 = 0x0;
							str1 = System_String.Format("hand sphere {0:F1} cm into the box at most, ends {1:F1} cm from the controller",pIVar7,pIVar8);
							pSVar15 = System_String.Concat(pSVar15,str1);
							if (__this_02 != null) {
								Wardraft_Dev_HandUnstickSelfTest.Check(__this_02,ok,pSVar15,method_03);
								obj = this._box_5__2;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(obj);
								Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_02,method_02);
								pWVar9 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
								if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
									pWVar9 = func_0x02600b6c();
								}
								pSVar10 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.8,pWVar9);
								this.__2__current = pSVar10;
								func_0x026009b8(&this.__2__current,pSVar10);
								iVar11 = 6;
								goto code_r0x029b0748;
							}
						}
					}
				}
			}
			goto code_r0x029b0784;
		case 6:
			this.__1__state = -1;
			return false;
		}
		fVar34 = UnityEngine_Time.get_deltaTime();
		pUVar12 = this._local_5__3;
		fVar32 = this._len_5__11;
		if (this._len_5__11 <= 0.01) {
			fVar32 = 0.01;
		}
		fVar31 = fVar31 + (fVar34 * 0.5) / fVar32;
		if (1.0 < fVar31) {
			fVar31 = 1.0;
		}
		this._t_5__12 = fVar31;
		if (pUVar12 != null) {
			uVar3 = this._seg_5__10;
			uVar13 = (uint)pUVar12.Length;
			if ((uVar13 <= uVar3) || (uVar1 = uVar3 + 1, uVar13 <= uVar1)) {
		code_r0x029b0788:
				ThrowIndexOutOfRangeException();
			}
			if (__this_02.right != null) {
				uVar20 = pUVar12[(int)uVar3].x;
				uVar21 = pUVar12[(int)uVar3].y;
				fVar32 = pUVar12[(int)uVar3].z;
				uVar26 = pUVar12[(int)uVar1].x;
				uVar27 = pUVar12[(int)uVar1].y;
				if (fVar31 <= 0.0) {
					fVar31 = 0.0;
				}
				UVar39.x = (float)uVar20 + ((float)uVar26 - (float)uVar20) * fVar31;
				UVar39.z = fVar32 + fVar31 * (pUVar12[(int)uVar1].z - fVar32);
				UVar39.y = (float)uVar21 + ((float)uVar27 - (float)uVar21) * fVar31;
				UnityEngine_Transform.set_localPosition(__this_02.right,UVar39);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 4;
		code_r0x029b0748:
				this.__1__state = iVar11;
				return true;
			}
		}
		code_r0x029b0784:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<Corner>d__34_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<DragIntoWall>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1065
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	private Vector3 <f>5__2; // 0x28
	private GameObject <wall>5__3; // 0x38
	private Vector3 <start>5__4; // 0x40
	private Vector3 <back>5__5; // 0x4C
	private float <t>5__6; // 0x58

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
		Wardraft_Dev_HandUnstickSelfTest_o *__this_00;
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_02;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_03;
		Il2CppObject *arg0;
		System_String_o *line;
		Wardraft_Dev_HandUnstickSelfTest_c *method_00;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		int iVar3;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_04;
		UnityEngine_Object_o *obj;
		float fVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector3_o UVar12;
		float fStack_34;

		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_HandUnstickSelfTest.PlantRightHand(__this_04,method);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_04 != null) {
				UVar12 = Wardraft_Dev_HandUnstickSelfTest.get_Fwd(__this_04,method);
				(this._f_5__2).x = UVar12.x;
				(this._f_5__2).y = UVar12.y;
				(this._f_5__2).z = UVar12.z;
				if (__this_04.head != null) {
					UVar12 = UnityEngine_Transform.get_position(__this_04.head);
					if (__this_04.head != null) {
						UVar10 = UnityEngine_Transform.get_position(__this_04.head);
						if (__this_04.head != null) {
							UVar11 = UnityEngine_Transform.get_position(__this_04.head);
							centre.y = UVar10.y + -0.3 + (this._f_5__2).y * 0.4;
							centre.x = UVar12.x + (this._f_5__2).x * 0.4;
							centre.z = UVar11.z + (this._f_5__2).z * 0.4;
							UVar11.z = 0.04;
							UVar11.x = 3.0;
							UVar11.y = 2.6;
							pUVar1 = Wardraft_Dev_HandUnstickSelfTest.Box(__this_00,"UnstickTestSlamWall",centre,UVar11,this._f_5__2,in_x2);
							this._wall_5__3 = pUVar1;
							func_0x026009b8();
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar3 = 2;
							goto code_r0x029b0bb0;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((__this_04 == null) || (__this_04.right == null)) break;
			UVar12 = UnityEngine_Transform.get_localPosition(__this_04.right);
			(this._start_5__4).x = UVar12.x;
			(this._start_5__4).y = UVar12.y;
			(this._start_5__4).z = UVar12.z;
			if ((__this_04.right == null) || (__this_01 = UnityEngine_Transform.get_parent(__this_04.right), __this_01 == null)) break;
			UVar12.z = (this._f_5__2).z * -0.9;
			UVar12.y = (this._f_5__2).y * -0.9;
			UVar12.x = (this._f_5__2).x * -0.9;
			UVar12 = UnityEngine_Transform.InverseTransformVector(__this_01,UVar12);
			fVar5 = 0.0;
			(this._back_5__5).x = UVar12.x;
			(this._back_5__5).y = UVar12.y;
			(this._back_5__5).z = UVar12.z;
			this._t_5__6 = 0.0;
			goto code_r0x029b0a10;
		case 3:
			this.__1__state = -1;
			if (__this_04 == null) break;
			Wardraft_Dev_HandUnstickSelfTest.HeadCheck(__this_04,this._wall_5__3,in_x2);
			fVar5 = this._t_5__6;
			if (1.0 <= fVar5) {
				pSVar2 = Wardraft_Dev_HandUnstickSelfTest.Track(__this_04,1.0,this._wall_5__3,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar3 = 4;
				goto code_r0x029b0bb0;
			}
		code_r0x029b0a10:
			fVar4 = UnityEngine_Time.get_deltaTime();
			fVar5 = fVar5 + fVar4 * 4.0;
			if (1.0 < fVar5) {
				fVar5 = 1.0;
			}
			this._t_5__6 = fVar5;
			if (__this_04.right != null) {
				uVar6 = (this._back_5__5).x;
				uVar7 = (this._back_5__5).y;
				uVar8 = (this._start_5__4).x;
				uVar9 = (this._start_5__4).y;
				UVar10.x = (float)uVar8 + (float)uVar6 * fVar5;
				UVar10.z = (this._start_5__4).z + fVar5 * (this._back_5__5).z;
				UVar10.y = (float)uVar9 + (float)uVar7 * fVar5;
				UnityEngine_Transform.set_localPosition(__this_04.right,UVar10);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar3 = 3;
		code_r0x029b0bb0:
				this.__1__state = iVar3;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((__this_04 != null) && (__this_04.head != null)) {
				UVar12 = UnityEngine_Transform.get_position(__this_04.head);
				fVar5 = Wardraft_Dev_HandUnstickSelfTest.Side(__this_02,UVar12,this._wall_5__3,in_x2);
				if (__this_04.head != null) {
					UVar12 = UnityEngine_Transform.get_position(__this_04.head);
					fStack_34 = Wardraft_Dev_HandUnstickSelfTest.Side(__this_03,UVar12,this._wall_5__3,in_x2);
					fStack_34 = fStack_34 * 100.0;
					arg0 = func_0x02600b74(float_TypeInfo,&fStack_34);
					line = System_String.Format("D. gripping the floor + shoving 90 cm in 0.25 s toward a thin wall: head still on its side ({0:F0} cm)",arg0);
					Wardraft_Dev_HandUnstickSelfTest.Check(__this_04,fVar5 < 0.0,line,in_x3);
					obj = this._wall_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(obj);
					Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_04,method_01);
					method_00 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
					if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					pSVar2 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.8,method_00);
					this.__2__current = pSVar2;
					func_0x026009b8(&this.__2__current,pSVar2);
					iVar3 = 5;
					goto code_r0x029b0bb0;
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<DragIntoWall>d__35_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<FloorDrag>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1066
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	public Action<float> result; // 0x28
	private Vector3 <start>5__2; // 0x30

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
		Wardraft_Dev_HandUnstickSelfTest_c *method_00;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_00;
		int iVar4;
		System_Action_float__o *pSVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o targetLocal;
		UnityEngine_Vector3_o UVar17;

		bVar1 = false;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		iVar4 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x029b0fb0;
			pSVar2 = Wardraft_Dev_HandUnstickSelfTest.PlantRightHand(__this_00,method);
			this.__2__current = pSVar2;
			iVar4 = 1;
			break;
		case 1:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.body == null)) {
		code_r0x029b0fb0:
				ThrowNullReferenceException();
			}
			UVar17 = UnityEngine_Transform.get_position(__this_00.body);
			(this._start_5__2).x = UVar17.x;
			(this._start_5__2).y = UVar17.y;
			(this._start_5__2).z = UVar17.z;
			if (__this_00.right == null) goto code_r0x029b0fb0;
			UVar17 = UnityEngine_Transform.get_localPosition(__this_00.right);
			targetLocal.y = UVar17.y + 0.0;
			targetLocal.z = UVar17.z + 0.0;
			targetLocal.x = UVar17.x + 0.3;
			pSVar2 = Wardraft_Dev_HandUnstickSelfTest.MoveRight(__this_00,targetLocal,0.5,method_01);
			this.__2__current = pSVar2;
			iVar4 = 2;
			break;
		case 2:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.body == null)) goto code_r0x029b0fb0;
			UVar17 = UnityEngine_Transform.TransformDirection(__this_00.body,1.0,0.0,0.0);
			fVar7 = UVar17.z;
			fVar9 = UVar17.y;
			fVar8 = UVar17.x;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = SQRT(fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9);
			if (fVar6 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar3.zeroVector).x;
				fVar9 = (pUVar3.zeroVector).y;
				fVar7 = (pUVar3.zeroVector).z;
			}
			else {
				fVar8 = fVar8 / fVar6;
				fVar9 = fVar9 / fVar6;
				fVar7 = fVar7 / fVar6;
			}
			if (__this_00.body == null) goto code_r0x029b0fb0;
			pSVar5 = this.result;
			UVar17 = UnityEngine_Transform.get_position(__this_00.body);
			fVar16 = (this._start_5__2).x;
			fVar6 = (this._start_5__2).y;
			fVar15 = (this._start_5__2).z;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = (pUVar3.upVector).x;
			fVar14 = (pUVar3.upVector).y;
			fVar13 = (pUVar3.upVector).z;
			fVar10 = fVar13 * fVar13 + fVar12 * fVar12 + fVar14 * fVar14;
			fVar16 = UVar17.x - fVar16;
			fVar6 = UVar17.y - fVar6;
			fVar15 = UVar17.z - fVar15;
			if (UnityEngine_Mathf.Epsilon <= fVar10) {
				fVar11 = fVar15 * fVar13 + fVar16 * fVar12 + fVar6 * fVar14;
				fVar16 = fVar16 - (fVar12 * fVar11) / fVar10;
				fVar6 = fVar6 - (fVar14 * fVar11) / fVar10;
				fVar15 = fVar15 - (fVar13 * fVar11) / fVar10;
			}
			if (pSVar5 == null) goto code_r0x029b0fb0;
			(*(code *)pSVar5.invoke_impl) ((fVar6 * -fVar9 - fVar8 * fVar16) - fVar7 * fVar15,pSVar5.method_code,pSVar5.method);
			Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_00,method_02);
			method_00 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
			if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pSVar2 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.8,method_00);
			this.__2__current = pSVar2;
			iVar4 = 3;
			break;
		case 3:
			goto code_r0x029b0f88;
		}
		func_0x026009b8();
		bVar1 = true;
		code_r0x029b0f88:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<FloorDrag>d__37_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<LowRoof>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1067
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	public bool addition; // 0x28
	private float <thick>5__2; // 0x2C
	private Vector3 <c>5__3; // 0x30
	private GameObject <roof>5__4; // 0x40
	private Vector3 <ctrl>5__5; // 0x48
	private Vector3 <startLocal>5__6; // 0x54
	private Vector3 <down>5__7; // 0x60
	private float <freedAt>5__8; // 0x6C
	private float <t>5__9; // 0x70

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
		bool ok;
		UnityEngine_SphereCollider_o *__this_00;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_01;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *__this_02;
		Il2CppObject *pIVar3;
		Il2CppObject *arg1;
		System_String_o *pSVar4;
		Wardraft_Dev_HandUnstickSelfTest_c *pWVar5;
		System_Collections_IEnumerator_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *in_x2;
		MethodInfo *pMVar7;
		int iVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_03;
		GorillaLocomotion_Player_o *obj;
		System_Text_StringBuilder_o *__this_04;
		UnityEngine_Object_o *obj_00;
		System_Reflection_FieldInfo_o *__this_05;
		System_String_o *arg0;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o size;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_34;

		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_03 != null) {
				Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_03,method);
				pWVar5 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
				if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				pSVar6 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.6,pWVar5);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((__this_03 == null) || (__this_03.player == null)) || (__this_00 = __this_03.player.headCollider, __this_00 == null)) break;
			fVar19 = UnityEngine_SphereCollider.get_radius(__this_00);
			this._thick_5__2 = 0.12;
			if (__this_03.head == null) break;
			UVar21 = UnityEngine_Transform.get_position(__this_03.head);
			pMVar7 = extraout_x1_00;
			fVar18 = this._thick_5__2;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar19 = fVar19 + 0.03 + fVar18 * 0.5;
			fVar17 = UVar21.x + (pUVar9.upVector).x * fVar19;
			fVar16 = UVar21.y + (pUVar9.upVector).y * fVar19;
			fVar19 = UVar21.z + (pUVar9.upVector).z * fVar19;
			(this._c_5__3).x = fVar17;
			(this._c_5__3).y = fVar16;
			(this._c_5__3).z = fVar19;
			UVar21 = Wardraft_Dev_HandUnstickSelfTest.get_Fwd(__this_03,pMVar7);
			UVar23.y = fVar16;
			UVar23.x = fVar17;
			UVar23.z = fVar19;
			size.y = fVar18;
			size.x = 3.0;
			size.z = 3.0;
			pUVar2 = Wardraft_Dev_HandUnstickSelfTest.Box(__this_01,"UnstickTestRoof",UVar23,size,UVar21,in_x2);
			this._roof_5__4 = pUVar2;
			func_0x026009b8();
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 2;
			goto code_r0x029b18f0;
		case 2:
			this.__1__state = -1;
			if ((__this_03 != null) && (__this_03.head != null)) {
				UVar21 = UnityEngine_Transform.get_position(__this_03.head);
				UVar22 = Wardraft_Dev_HandUnstickSelfTest.get_Fwd(__this_03,method_00);
				UVar23 = Wardraft_Dev_HandUnstickSelfTest.get_RightDir(__this_03,method_01);
				pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar10 = (pUVar9.upVector).x;
				uVar11 = (pUVar9.upVector).y;
				UVar24.x = UVar21.x + UVar22.x * 0.3 + UVar23.x * 0.15 + (float)uVar10 * 0.1;
				fVar19 = UVar21.y + UVar22.y * 0.3 + UVar23.y * 0.15 + (float)uVar11 * 0.1;
				UVar24.z = UVar21.z + UVar22.z * 0.3 + UVar23.z * 0.15 + (pUVar9.upVector).z * 0.1;
				(this._ctrl_5__5).x = UVar24.x;
				(this._ctrl_5__5).y = fVar19;
				(this._ctrl_5__5).z = UVar24.z;
				if (__this_03.right != null) {
					UVar24.y = fVar19;
					UnityEngine_Transform.set_position(__this_03.right,UVar24);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 3;
					goto code_r0x029b18f0;
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((__this_03 != null) && (obj = __this_03.player, obj != null)) {
				fStack_90 = (this._ctrl_5__5).x;
				fStack_88 = (this._ctrl_5__5).z;
				__this_05 = __this_03.lastRight;
				fStack_8c = (this._c_5__3).y + this._thick_5__2 * 0.5 + obj.minimumRaycastDistance;
				pIVar3 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_90);
				if (__this_05 != null) {
					System_Reflection_FieldInfo.SetValue(__this_05,obj,pIVar3);
					if (__this_03.player != null) {
						__this_03.player.wasRightHandTouching = true;
						pSVar6 = Wardraft_Dev_HandUnstickSelfTest.Track(__this_03,0.4,this._roof_5__4,pIVar3);
						this.__2__current = pSVar6;
						func_0x026009b8(&this.__2__current,pSVar6);
						this.__1__state = 4;
						return true;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((__this_03 == null) || (__this_03.right == null)) break;
			UVar21 = UnityEngine_Transform.get_localPosition(__this_03.right);
			(this._startLocal_5__6).x = UVar21.x;
			(this._startLocal_5__6).y = UVar21.y;
			(this._startLocal_5__6).z = UVar21.z;
			if (__this_03.right == null) break;
			__this_02 = UnityEngine_Transform.get_parent(__this_03.right);
			if (__this_02 == null) break;
			pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar21.z = (pUVar9.downVector).z * 0.6;
			UVar21.y = (pUVar9.downVector).y * 0.6;
			UVar21.x = (pUVar9.downVector).x * 0.6;
			UVar21 = UnityEngine_Transform.InverseTransformVector(__this_02,UVar21);
			(this._down_5__7).x = UVar21.x;
			(this._down_5__7).y = UVar21.y;
			(this._down_5__7).z = UVar21.z;
			this._freedAt_5__8 = -1.0;
			this._t_5__9 = 0.0;
			goto code_r0x029b1588;
		case 5:
			this.__1__state = -1;
			if (__this_03 == null) break;
			Wardraft_Dev_HandUnstickSelfTest.HeadCheck(__this_03,this._roof_5__4,in_x2);
			if ((this._freedAt_5__8 < 0.0) && (UVar21 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_03,method_02), UVar21.y < (this._c_5__3).y)) {
				if (__this_03.right == null) break;
				UVar21 = UnityEngine_Transform.get_localPosition(__this_03.right);
				fVar16 = (this._startLocal_5__6).x;
				fVar17 = (this._startLocal_5__6).y;
				fVar19 = (this._startLocal_5__6).z;
				fVar16 = UVar21.x - fVar16;
				fVar17 = UVar21.y - fVar17;
				fVar19 = UVar21.z - fVar19;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._freedAt_5__8 = SQRT(fVar19 * fVar19 + fVar16 * fVar16 + fVar17 * fVar17);
			}
		code_r0x029b1588:
			fVar19 = this._t_5__9;
			if (1.0 <= fVar19) {
				pSVar6 = Wardraft_Dev_HandUnstickSelfTest.Track(__this_03,0.3,this._roof_5__4,in_x2);
				this.__2__current = pSVar6;
				func_0x026009b8(&this.__2__current,pSVar6);
				iVar8 = 6;
			}
			else {
				fVar17 = UnityEngine_Time.get_deltaTime();
				fVar19 = fVar19 + fVar17 / 0.8;
				if (1.0 < fVar19) {
					fVar19 = 1.0;
				}
				this._t_5__9 = fVar19;
				if (__this_03.right == null) break;
				uVar12 = (this._down_5__7).x;
				uVar13 = (this._down_5__7).y;
				uVar14 = (this._startLocal_5__6).x;
				uVar15 = (this._startLocal_5__6).y;
				UVar22.x = (float)uVar14 + (float)uVar12 * fVar19;
				UVar22.z = (this._startLocal_5__6).z + fVar19 * (this._down_5__7).z;
				UVar22.y = (float)uVar15 + (float)uVar13 * fVar19;
				UnityEngine_Transform.set_localPosition(__this_03.right,UVar22);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar8 = 5;
			}
		code_r0x029b18f0:
			this.__1__state = iVar8;
			return true;
		case 6:
			this.__1__state = -1;
			if (__this_03 != null) {
				UVar21 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_03,method);
				fVar19 = (this._c_5__3).y;
				fVar17 = this._thick_5__2;
				UVar22 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_03,method_03);
				if (__this_03.right != null) {
					UVar23 = UnityEngine_Transform.get_position(__this_03.right);
					if (__this_03.right != null) {
						rotation = UnityEngine_Transform.get_rotation(__this_03.right);
						if (__this_03.player != null) {
							UVar24 = UnityEngine_Quaternion.op_Multiply(rotation,__this_03.player.rightHandOffset);
							fVar20 = UVar22.x - (UVar23.x + UVar24.x);
							fVar18 = UVar22.y - (UVar23.y + UVar24.y);
							fVar16 = UVar22.z - (UVar23.z + UVar24.z);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar4 = "  info  B (stock, addition off): hand {0} after a 60 cm pull ({1:F0} cm from the controller)";
							fVar19 = fVar19 + fVar17 * -0.5;
							fVar17 = SQRT(fVar16 * fVar16 + fVar20 * fVar20 + fVar18 * fVar18);
							if (this.addition == false) {
								__this_04 = __this_03.log;
								ppSVar1 = &"freed";
								if (fVar19 <= UVar21.y) {
									ppSVar1 = &"STILL TRAPPED on the roof";
								}
								arg0 = *ppSVar1;
								fStack_90 = fVar17 * 100.0;
								pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_90);
								pSVar4 = System_String.Format(pSVar4,arg0,pIVar3);
								if (__this_04 == null) break;
								System_Text_StringBuilder.AppendLine(__this_04,pSVar4);
							}
							else {
								ok = false;
								if ((UVar21.y < fVar19) && (fVar17 < 0.03)) {
									if (0.0 <= this._freedAt_5__8) {
										ok = this._freedAt_5__8 < 0.6;
									}
									else {
										ok = false;
									}
								}
								fStack_90 = this._freedAt_5__8 * 100.0;
								pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_90);
								fStack_34 = fVar17 * 100.0;
								arg1 = func_0x02600b74(float_TypeInfo,&fStack_34);
								pMVar7 = 0x0;
								pSVar4 = System_String.Format("B. under a low roof (truck): hand stuck on top freed after pulling {0:F0} cm down, back under the roof, {1:F1} cm from the controller",pIVar3,arg1);
								if (__this_03 == null) break;
								Wardraft_Dev_HandUnstickSelfTest.Check(__this_03,ok,pSVar4,pMVar7);
							}
							obj_00 = this._roof_5__4;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(obj_00);
							Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_03,method_04);
							pWVar5 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
							if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
								pWVar5 = func_0x02600b6c();
							}
							pSVar6 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.8,pWVar5);
							this.__2__current = pSVar6;
							func_0x026009b8(&this.__2__current,pSVar6);
							iVar8 = 7;
							goto code_r0x029b18f0;
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<LowRoof>d__33_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<MoveRight>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1068
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	public float seconds; // 0x28
	public Vector3 targetLocal; // 0x2C
	private Vector3 <start>5__2; // 0x38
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
		Wardraft_Dev_HandUnstickSelfTest_o *__this_00;
		float fVar1;
		float fVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		UnityEngine_Vector3_o UVar7;

		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (__this_00 == null) goto LAB_029b1a80;
			Wardraft_Dev_HandUnstickSelfTest.Probe(__this_00,method);
			fVar2 = this._t_5__3;
			if (1.0 <= fVar2) {
				return false;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.right == null)) goto LAB_029b1a80;
			UVar7 = UnityEngine_Transform.get_localPosition(__this_00.right);
			fVar2 = 0.0;
			(this._start_5__2).x = UVar7.x;
			(this._start_5__2).y = UVar7.y;
			(this._start_5__2).z = UVar7.z;
			this._t_5__3 = 0.0;
		}
		fVar1 = UnityEngine_Time.get_deltaTime();
		fVar2 = fVar2 + fVar1 / this.seconds;
		if (1.0 < fVar2) {
			fVar2 = 1.0;
		}
		this._t_5__3 = fVar2;
		if (__this_00.right != null) {
			uVar3 = (this._start_5__2).x;
			uVar4 = (this._start_5__2).y;
			fVar1 = (this._start_5__2).z;
			uVar5 = (this.targetLocal).x;
			uVar6 = (this.targetLocal).y;
			if (fVar2 <= 0.0) {
				fVar2 = 0.0;
			}
			UVar7.x = (float)uVar3 + ((float)uVar5 - (float)uVar3) * fVar2;
			UVar7.z = fVar1 + fVar2 * ((this.targetLocal).z - fVar1);
			UVar7.y = (float)uVar4 + ((float)uVar6 - (float)uVar4) * fVar2;
			UnityEngine_Transform.set_localPosition(__this_00.right,UVar7);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		LAB_029b1a80:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<MoveRight>d__39_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<PlantRightHand>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1069
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	private int <i>5__2; // 0x28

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
		Wardraft_Dev_HandUnstickSelfTest_c *pWVar2;
		System_Collections_IEnumerator_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		int iVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o targetLocal;
		UnityEngine_Vector3_o value;

		bVar1 = false;
		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		iVar4 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_00,method);
				pWVar2 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
				if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				pSVar3 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.6,pWVar2);
				this.__2__current = pSVar3;
				func_0x026009b8();
				iVar4 = 1;
				bVar1 = true;
				goto code_r0x029b1d54;
			}
			goto code_r0x029b1d6c;
		case 1:
			this.__1__state = -1;
			this._i_5__2 = 0;
		code_r0x029b1bbc:
			if ((__this_00 == null) || (__this_00.player == null)) goto code_r0x029b1d6c;
			if (__this_00.player.wasRightHandTouching == false) {
				__this_01 = __this_00.right;
				if (__this_01 != null) {
					UVar6 = UnityEngine_Transform.get_localPosition(__this_01);
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					value.x = UVar6.x + (pUVar5.downVector).x * 0.004;
					value.y = UVar6.y + (pUVar5.downVector).y * 0.004;
					value.z = UVar6.z + (pUVar5.downVector).z * 0.004;
					UnityEngine_Transform.set_localPosition(__this_01,value);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					bVar1 = true;
					iVar4 = 2;
					goto code_r0x029b1d54;
				}
				goto code_r0x029b1d6c;
			}
			break;
		case 2:
			this.__1__state = -1;
			iVar4 = this._i_5__2 + 1;
			this._i_5__2 = iVar4;
			if (iVar4 < 400) goto code_r0x029b1bbc;
			if (__this_00 == null) goto code_r0x029b1d6c;
			break;
		case 3:
			this.__1__state = -1;
			pWVar2 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
			if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			pSVar3 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.3,pWVar2);
			this.__2__current = pSVar3;
			func_0x026009b8();
			bVar1 = true;
			iVar4 = 4;
		case 4:
			goto code_r0x029b1d54;
		}
		if (__this_00.right == null) {
		code_r0x029b1d6c:
			ThrowNullReferenceException();
		}
		UVar6 = UnityEngine_Transform.get_localPosition(__this_00.right);
		method_00 = extraout_x1_00;
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		targetLocal.x = UVar6.x + (pUVar5.downVector).x * 0.01;
		targetLocal.y = UVar6.y + (pUVar5.downVector).y * 0.01;
		targetLocal.z = UVar6.z + (pUVar5.downVector).z * 0.01;
		pSVar3 = Wardraft_Dev_HandUnstickSelfTest.MoveRight(__this_00,targetLocal,0.1,method_00);
		this.__2__current = pSVar3;
		func_0x026009b8();
		bVar1 = true;
		iVar4 = 3;
		code_r0x029b1d54:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<PlantRightHand>d__38_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<Test>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1070
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	private HandUnstickSelfTest.<>c__DisplayClass25_0 <>8__1; // 0x28
	private List<Behaviour> <pose>5__2; // 0x30
	private int <oldTarget>5__3; // 0x38
	private int <oldVsync>5__4; // 0x3C
	private float <setting>5__5; // 0x40
	private int <firedNormal>5__6; // 0x44
	private int <i>5__7; // 0x48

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
		Il2CppType *handle;
		bool bVar2;
		int iVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Component_o *__this_00;
		System_Type_o *pSVar5;
		System_Reflection_FieldInfo_o *pSVar6;
		UnityEngine_Behaviour_o *pUVar7;
		long lVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		System_Action_float__o *pSVar11;
		System_Collections_IEnumerator_o *pSVar12;
		Il2CppObject *pIVar13;
		System_Collections_Generic_List_Behaviour__o *pSVar14;
		System_Object_array *pSVar15;
		Wardraft_Dev_HandUnstickSelfTest_c *method_00;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_String_o *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar17;
		Wardraft_Dev_HandUnstickSelfTest___c__DisplayClass25_0_o *pWVar18;
		ulong uVar19;
		System_Text_StringBuilder_o *pSVar20;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_01;
		GorillaLocomotion_Player_o **ppGVar21;
		UnityEngine_Object_o *pUVar22;
		UnityEngine_Transform_o **ppUVar23;
		UnityEngine_Behaviour_array *pUVar24;
		uint uVar25;
		System_Text_StringBuilder_o **ppSVar26;
		UnityEngine_Transform_o **ppUVar27;
		ulong uVar28;
		System_Collections_Generic_List_Behaviour__o **ppSVar29;
		UnityEngine_Behaviour_array **ppUVar30;
		float fVar31;
		float fStack_ac;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		float fStack_68;
		float fStack_64;

		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		if (0xc < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar18 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_TypeInfo);
			System_Object.ctor(pWVar18);
			this.__8__1 = pWVar18;
			func_0x026009b8(&this.__8__1,pWVar18);
			if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandUnstickSelfTest._Running_k__BackingField = true;
			if (__this_01 == null) break;
			__this_01.failures = 0;
			pSVar20 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar20,"=== Hand unstick self-test ===\n");
			ppSVar26 = &__this_01.log;
			*ppSVar26 = pSVar20;
			func_0x026009b8(ppSVar26,pSVar20);
			ppGVar21 = &__this_01.player;
			*ppGVar21 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar21);
			if (*ppGVar21 == null) break;
			pUVar4 = UnityEngine_Component.get_transform(*ppGVar21);
			__this_01.body = pUVar4;
			func_0x026009b8(&__this_01.body,pUVar4);
			if ((__this_01.player == null) || (__this_00 = __this_01.player.headCollider, __this_00 == null)) break;
			pUVar4 = UnityEngine_Component.get_transform(__this_00);
			ppUVar23 = &__this_01.head;
			*ppUVar23 = pUVar4;
			func_0x026009b8(ppUVar23,pUVar4);
			if (__this_01.player == null) break;
			__this_01.left = __this_01.player.leftHandTransform;
			func_0x026009b8(&__this_01.left);
			if (__this_01.player == null) break;
			ppUVar27 = &__this_01.right;
			*ppUVar27 = __this_01.player.rightHandTransform;
			func_0x026009b8(ppUVar27);
			handle = GorillaLocomotion_Player_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (pSVar5 == null) break;
			pSVar6 =  (*(pSVar5.klass.vtable)._87_unknown.methodPtr) (pSVar5,"lastRightHandPosition",0x24,(pSVar5.klass.vtable)._87_unknown.method);
			__this_01.lastRight = pSVar6;
			func_0x026009b8(&__this_01.lastRight,pSVar6);
			pUVar24 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
			if ((__this_01.left == null) || (pUVar7 = FUN_05461088(__this_01.left,"XRController",0), pUVar24 == null)) break;
			if (pUVar7 == null) {
		code_r0x029b22b4:
				pUVar7 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar7.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar8 = func_0x02600b70(pUVar7,(((pUVar24.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029b33e4;
				if ((byte)pUVar7.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029b22b4;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar7 = 0x0;
				}
			}
			if ((int)pUVar24.Length == 0) goto code_r0x029b33d8;
			pUVar24[0] = pUVar7;
			func_0x026009b8();
			if (*ppUVar27 == null) break;
			pUVar7 = FUN_05461088(*ppUVar27,"XRController",0);
			if (pUVar7 == null) {
		code_r0x029b2cdc:
				pUVar7 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar7.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar8 = func_0x02600b70(pUVar7,(((pUVar24.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029b33e4;
				if ((byte)pUVar7.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029b2cdc;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar7 = 0x0;
				}
			}
			if ((uint)pUVar24.Length < 2) goto code_r0x029b33d8;
			pUVar24[1] = pUVar7;
			func_0x026009b8();
			if (*ppUVar23 == null) break;
			pUVar7 = FUN_05461088(*ppUVar23,"TrackedPoseDriver",0);
			if (pUVar7 == null) {
		code_r0x029b2d8c:
				pUVar7 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar7.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar8 = func_0x02600b70(pUVar7,(((pUVar24.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029b33e4;
				if ((byte)pUVar7.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029b2d8c;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar7 = 0x0;
				}
			}
			if ((uint)pUVar24.Length < 3) goto code_r0x029b33d8;
			pUVar24[2] = pUVar7;
			func_0x026009b8();
			ppUVar30 = &__this_01.tracking;
			*ppUVar30 = pUVar24;
			func_0x026009b8(ppUVar30,pUVar24);
			pSVar14 =  func_0x02600c80(System_Collections_Generic_List<Behaviour>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar14, Method_System_Collections_Generic_List<Behaviour>__ctor__);
			ppSVar29 = &this._pose_5__2;
			*ppSVar29 = pSVar14;
			func_0x026009b8(ppSVar29,pSVar14);
			if ((__this_01.left != null) && (pSVar15 = UnityEngine_Component.GetComponents<object>(__this_01.left,  Method_UnityEngine_Component_GetComponents<Behaviour>__), pSVar15 != null)) {
				uVar1 = (uint)pSVar15.Length;
				if (0 < (int)uVar1) {
					uVar25 = 0;
					do {
						if (uVar1 <= uVar25) goto code_r0x029b33d8;
						pUVar7 = pSVar15[(int)uVar25];
						if ((pUVar7 == null) || (pSVar5 = System_Object.GetType(pUVar7), pSVar5 == null)) goto code_r0x029b33d4;
						pSVar10 =  (*(pSVar5.klass.vtable)._7_unknown.methodPtr) (pSVar5,(pSVar5.klass.vtable)._7_unknown.method);
						bVar2 = System_String.op_Equality(pSVar10,"QuestPoseMatch");
						if ((bVar2) && (bVar2 = UnityEngine_Behaviour.get_enabled(pUVar7), pMVar17 = Method_System_Collections_Generic_List<Behaviour>_Add__, bVar2)) {
							pSVar14 = *ppSVar29;
							if (pSVar14 == null) goto code_r0x029b33d4;
							pUVar24 = pSVar14._items;
							pSVar14._version = pSVar14._version + 1;
							if (pUVar24 == null) goto code_r0x029b33d4;
							uVar1 = pSVar14._size;
							if (uVar1 < (uint)pUVar24.Length) {
								pSVar14._size = uVar1 + 1;
								pUVar24[(int)uVar1] = pUVar7;
								func_0x026009b8(pUVar24.m_Items + (int)uVar1,pUVar7);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar14,pUVar7,*(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
							}
						}
						uVar1 = (uint)pSVar15.Length;
						uVar25 = uVar25 + 1;
					} while ((int)uVar25 < (int)uVar1);
				}
				if ((*ppUVar27 != null) && (pSVar15 = UnityEngine_Component.GetComponents<object>(*ppUVar27,  Method_UnityEngine_Component_GetComponents<Behaviour>__), pSVar15 != null)) {
					uVar1 = (uint)pSVar15.Length;
					if (0 < (int)uVar1) {
						uVar25 = 0;
						do {
							if (uVar1 <= uVar25) goto code_r0x029b33d8;
							pUVar7 = pSVar15[(int)uVar25];
							if ((pUVar7 == null) || (pSVar5 = System_Object.GetType(pUVar7), pSVar5 == null)) goto code_r0x029b33d4;
							pSVar10 =  (*(pSVar5.klass.vtable)._7_unknown.methodPtr) (pSVar5,(pSVar5.klass.vtable)._7_unknown.method);
							bVar2 = System_String.op_Equality(pSVar10,"QuestPoseMatch");
							if ((bVar2) && (bVar2 = UnityEngine_Behaviour.get_enabled(pUVar7), pMVar17 = Method_System_Collections_Generic_List<Behaviour>_Add__, bVar2)) {
								pSVar14 = *ppSVar29;
								if (pSVar14 == null) goto code_r0x029b33d4;
								pUVar24 = pSVar14._items;
								pSVar14._version = pSVar14._version + 1;
								if (pUVar24 == null) goto code_r0x029b33d4;
								uVar1 = pSVar14._size;
								if (uVar1 < (uint)pUVar24.Length) {
									pSVar14._size = uVar1 + 1;
									pUVar24[(int)uVar1] = pUVar7;
									func_0x026009b8(pUVar24.m_Items + (int)uVar1,pUVar7);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar14, pUVar7, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar17 + 0x20) + 0xc0) + 0x70));
								}
							}
							uVar1 = (uint)pSVar15.Length;
							uVar25 = uVar25 + 1;
						} while ((int)uVar25 < (int)uVar1);
					}
					pUVar24 = *ppUVar30;
					if (pUVar24 != null) {
						if (0 < (int)pUVar24.Length) {
							uVar28 = 0;
							uVar19 = pUVar24.Length & 0xffffffff;
							do {
								if (uVar19 <= uVar28) goto code_r0x029b33d8;
								pUVar22 = pUVar24[uVar28];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar22,null);
								if (bVar2) {
									if (pUVar22 == null) goto code_r0x029b33d4;
									UnityEngine_Behaviour.set_enabled(pUVar22,false);
								}
								uVar1 = (uint)pUVar24.Length;
								uVar19 = (ulong)uVar1;
								uVar28 = uVar28 + 1;
							} while ((long)uVar28 < (long)(int)uVar1);
						}
						if (*ppSVar29 != null) {
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,*ppSVar29,  Method_System_Collections_Generic_List<Behaviour>_GetEnumerator__);
							SStack_90._list =  CONCAT44(SStack_a8._list._4_4_,SStack_a8._list._0_4_);
							SStack_90._index = SStack_a8._index;
							SStack_90._version = SStack_a8._version;
							SStack_90._current = SStack_a8._current;
							while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<Behaviour>_MoveNext__), bVar2) {
								UnityEngine_Behaviour.set_enabled(SStack_90._current,false);
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<Behaviour>_Dispose__);
							if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar3 = UnityEngine_Application.get_targetFrameRate();
							this._oldTarget_5__3 = iVar3;
							iVar3 = UnityEngine_QualitySettings.get_vSyncCount();
							this._oldVsync_5__4 = iVar3;
							UnityEngine_QualitySettings.set_vSyncCount(0);
							UnityEngine_Application.set_targetFrameRate(0x5a);
							if (*ppGVar21 != null) {
								this._setting_5__5 = (*ppGVar21).wrongSideUnStickDistance;
								pSVar20 = *ppSVar26;
								pSVar15 = func_0x02600adc(object___TypeInfo,4);
								if (*ppGVar21 != null) {
									SStack_a8._list._0_4_ = (*ppGVar21).unStickDistance;
									pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_a8);
									if (pSVar15 != null) {
										if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029b33e4;
										if ((int)pSVar15.Length == 0) goto code_r0x029b33d8;
										pSVar15[0] = pIVar9;
										func_0x026009b8(pSVar15.m_Items,pIVar9);
										if (*ppGVar21 == null) break;
										fStack_64 = (*ppGVar21).maxArmLength;
										pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_64);
										if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar8 == 0)) {
		code_r0x029b33e4:
											uVar16 = func_0x02600cac();
											FUN_02600b5c(uVar16,0);
										}
										if (1 < (uint)pSVar15.Length) {
											pSVar15[1] = pIVar9;
											func_0x026009b8(pSVar15.m_Items + 1,pIVar9);
											fStack_68 = this._setting_5__5;
											pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_68);
											if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x029b33e4;
											if (2 < (uint)pSVar15.Length) {
												pSVar15[2] = pIVar9;
												func_0x026009b8(pSVar15.m_Items + 2,pIVar9);
												if (*ppGVar21 != null) {
													fStack_ac = (*ppGVar21).minimumRaycastDistance;
													pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_ac);
													if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1). element_class), lVar8 == 0)) goto code_r0x029b33e4;
													if ((uint)pSVar15.Length < 4) goto code_r0x029b33d8;
													pSVar15[3] = pIVar9;
													func_0x026009b8(pSVar15.m_Items + 3,pIVar9);
													pSVar10 = System_String.Format("stock unStickDistance {0} m, maxArmLength {1} m, wrongSideUnStickDistance {2} m, hand radius {3}",pSVar15);
													if (pSVar20 != null) {
														System_Text_StringBuilder.AppendLine(pSVar20,pSVar10);
														pUVar4 = *ppUVar23;
														if (pUVar4 != null) {
															UnityEngine_Transform.set_localPosition(pUVar4,UnityEngine_Vector3. zeroVector);
															pUVar4 = *ppUVar23;
															if (pUVar4 != null) {
																UnityEngine_Transform.set_localRotation(pUVar4,UnityEngine_Quaternion. identityQuaternion);
																Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_01,method_02);
																method_00 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo;
																if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
																	method_00 = func_0x02600b6c();
																}
																pSVar12 = Wardraft_Dev_HandUnstickSelfTest.Wait(1.0,method_00);
																this.__2__current = pSVar12;
																func_0x026009b8(&this.__2__current,pSVar12);
																this.__1__state = 1;
																return true;
															}
														}
													}
												}
												break;
											}
										}
		code_r0x029b33d8:
										ThrowIndexOutOfRangeException();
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
			if ((__this_01 == null) || (__this_01.player == null)) break;
			__this_01.player.wrongSideUnStickDistance = 1000.0;
			pSVar12 = Wardraft_Dev_HandUnstickSelfTest.ThinWall(__this_01,false,in_x2);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar3 = 2;
			goto code_r0x029b27d4;
		case 2:
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.player != null)) {
				__this_01.player.wrongSideUnStickDistance = this._setting_5__5;
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.ThinWall(__this_01,true,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 3;
		code_r0x029b2428:
				this.__1__state = iVar3;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.player != null)) {
				__this_01.player.wrongSideUnStickDistance = 1000.0;
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.LowRoof(__this_01,false,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 4;
				goto code_r0x029b27d4;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.player != null)) {
				__this_01.player.wrongSideUnStickDistance = this._setting_5__5;
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.LowRoof(__this_01,true,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 5;
				goto code_r0x029b2428;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.Corner(__this_01,0.06,"touching lightly",in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 6;
				goto code_r0x029b27d4;
			}
			break;
		case 6:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.Corner(__this_01,0.04,"pressing 1 cm in",in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 7;
				goto code_r0x029b27d4;
			}
			break;
		case 7:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.DragIntoWall(__this_01,method);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 8;
				goto code_r0x029b27d4;
			}
			break;
		case 8:
			this.__1__state = -1;
			if (__this_01 == null) break;
			fVar31 = __this_01.worstHeadPenetration;
			SStack_a8._list._0_4_ = fVar31 * 100.0;
			pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_a8);
			in_x2 = System_String.Format("D. the head never entered a wall / roof in any case (deepest {0:F1} cm into one)",pIVar9);
			Wardraft_Dev_HandUnstickSelfTest.Check(__this_01,fVar31 <= 0.005,in_x2,in_x3);
			pWVar18 = this.__8__1;
			if (pWVar18 == null) break;
			pWVar18.climbOn = 0.0;
			pWVar18.dragOn = 0.0;
			pWVar18.climbOff = 0.0;
			pWVar18.dragOff = 0.0;
			__this_01.fired = 0;
			__this_01.probing = true;
			this._i_5__7 = 0;
		code_r0x029b2688:
			pWVar18 = this.__8__1;
			if (pWVar18 == null) break;
			if (pWVar18.climbOn <= 0.2) {
				pSVar11 = pWVar18.__9__2;
				if (pSVar11 == null) {
					pSVar11 = func_0x02600c80(System_Action<float>_TypeInfo);
					in_x2 =  Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__2__;
					FUN_0443463c(pSVar11,pWVar18, Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__2__,0);
					pWVar18.__9__2 = pSVar11;
					func_0x026009b8(&pWVar18.__9__2,pSVar11);
				}
				if (__this_01 == null) break;
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.Climb(__this_01,pSVar11,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 9;
				goto code_r0x029b27d4;
			}
			goto code_r0x029b26a4;
		case 9:
			this.__1__state = -1;
			iVar3 = this._i_5__7 + 1;
			this._i_5__7 = iVar3;
			if (iVar3 < 3) goto code_r0x029b2688;
			pWVar18 = this.__8__1;
		code_r0x029b26a4:
			pSVar11 = func_0x02600c80(System_Action<float>_TypeInfo);
			pMVar17 = Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__0__;
			FUN_0443463c(pSVar11,pWVar18, Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__0__,0);
			if (__this_01 != null) {
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.FloorDrag(__this_01,pSVar11,pMVar17);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 10;
		code_r0x029b27d4:
				this.__1__state = iVar3;
				return true;
			}
			break;
		case 10:
			this.__1__state = -1;
			if (__this_01 == null) break;
			__this_01.probing = false;
			this._firedNormal_5__6 = __this_01.fired;
			if (__this_01.player == null) break;
			__this_01.player.wrongSideUnStickDistance = 1000.0;
			this._i_5__7 = 0;
		code_r0x029b2590:
			pWVar18 = this.__8__1;
			if (pWVar18 == null) break;
			if (pWVar18.climbOff <= 0.2) {
				pSVar11 = pWVar18.__9__3;
				if (pSVar11 == null) {
					pSVar11 = func_0x02600c80(System_Action<float>_TypeInfo);
					in_x2 =  Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__3__;
					FUN_0443463c(pSVar11,pWVar18, Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__3__,0);
					pWVar18.__9__3 = pSVar11;
					func_0x026009b8(&pWVar18.__9__3,pSVar11);
				}
				if (__this_01 == null) break;
				pSVar12 = Wardraft_Dev_HandUnstickSelfTest.Climb(__this_01,pSVar11,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar3 = 0xb;
				goto code_r0x029b27d4;
			}
			goto code_r0x029b25ac;
		case 0xb:
			this.__1__state = -1;
			iVar3 = this._i_5__7 + 1;
			this._i_5__7 = iVar3;
			if (iVar3 < 3) goto code_r0x029b2590;
			pWVar18 = this.__8__1;
		code_r0x029b25ac:
			pSVar11 = func_0x02600c80(System_Action<float>_TypeInfo);
			pMVar17 = Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__1__;
			FUN_0443463c(pSVar11,pWVar18, Method_Wardraft_Dev_HandUnstickSelfTest_<>c__DisplayClass25_0_<Test>b__1__,0);
			if (__this_01 == null) break;
			pSVar12 = Wardraft_Dev_HandUnstickSelfTest.FloorDrag(__this_01,pSVar11,pMVar17);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar3 = 0xc;
			goto code_r0x029b27d4;
		case 0xc:
			this.__1__state = -1;
			if ((__this_01 != null) && (__this_01.player != null)) {
				__this_01.player.wrongSideUnStickDistance = this._setting_5__5;
				fVar31 = (float)this._firedNormal_5__6;
				SStack_a8._list._0_4_ = fVar31;
				pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_a8);
				pSVar10 = System_String.Format("E. the new unstick rule never acted during a normal wall climb + floor drag ({0} frames)",pIVar9);
				Wardraft_Dev_HandUnstickSelfTest.Check(__this_01,fVar31 == 0.0,pSVar10,in_x3);
				pWVar18 = this.__8__1;
				if (pWVar18 != null) {
					SStack_a8._list._0_4_ = pWVar18.climbOn;
					if (SStack_a8._list._0_4_ <= 0.2) {
						bVar2 = false;
					}
					else {
						bVar2 = ABS(SStack_a8._list._0_4_ - pWVar18.climbOff) < 0.02;
					}
					SStack_a8._list._0_4_ = SStack_a8._list._0_4_ * 100.0;
					pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_a8);
					if (this.__8__1 != null) {
						fStack_64 = this.__8__1.climbOff * 100.0;
						pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_64);
						pMVar17 = 0x0;
						pSVar10 = System_String.Format("E. wall climb unchanged: rose {0:F1} cm with the addition, {1:F1} cm stock",pIVar9,pIVar13);
						Wardraft_Dev_HandUnstickSelfTest.Check(__this_01,bVar2,pSVar10,pMVar17);
						pWVar18 = this.__8__1;
						if (pWVar18 != null) {
							SStack_a8._list._0_4_ = pWVar18.dragOn;
							if (SStack_a8._list._0_4_ <= 0.2) {
								bVar2 = false;
							}
							else {
								bVar2 = ABS(SStack_a8._list._0_4_ - pWVar18.dragOff) < 0.02;
							}
							SStack_a8._list._0_4_ = SStack_a8._list._0_4_ * 100.0;
							pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_a8);
							if (this.__8__1 != null) {
								fStack_64 = this.__8__1.dragOff * 100.0;
								pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_64);
								pMVar17 = 0x0;
								pSVar10 = System_String.Format("E. floor drag unchanged: {0:F1} cm with the addition, {1:F1} cm stock",pIVar9,pIVar13);
								Wardraft_Dev_HandUnstickSelfTest.Check(__this_01,bVar2,pSVar10,pMVar17);
								if (__this_01.player != null) {
									__this_01.player.wrongSideUnStickDistance = this._setting_5__5;
									Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_01,method_01);
									iVar3 = this._oldTarget_5__3;
									if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Application.set_targetFrameRate(iVar3);
									UnityEngine_QualitySettings.set_vSyncCount(this._oldVsync_5__4);
									pUVar24 = __this_01.tracking;
									if (pUVar24 != null) {
										if (0 < (int)pUVar24.Length) {
											uVar28 = 0;
											uVar19 = pUVar24.Length & 0xffffffff;
											do {
												if (uVar19 <= uVar28) goto code_r0x029b33d8;
												pUVar22 = pUVar24[uVar28];
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Inequality(pUVar22,null);
												if (bVar2) {
													if (pUVar22 == null) goto code_r0x029b33d4;
													UnityEngine_Behaviour.set_enabled(pUVar22,true);
												}
												uVar1 = (uint)pUVar24.Length;
												uVar19 = (ulong)uVar1;
												uVar28 = uVar28 + 1;
											} while ((long)uVar28 < (long)(int)uVar1);
										}
										if (this._pose_5__2 != null) {
											System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8, this._pose_5__2,  Method_System_Collections_Generic_List<Behaviour>_GetEnumerator__);
											SStack_90._list =  CONCAT44(SStack_a8._list._4_4_,SStack_a8._list._0_4_);
											SStack_90._index = SStack_a8._index;
											SStack_90._version = SStack_a8._version;
											SStack_90._current = SStack_a8._current;
											while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<Behaviour>_MoveNext__), bVar2) {
												UnityEngine_Behaviour.set_enabled(SStack_90._current,true);
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<Behaviour>_Dispose__);
											iVar3 = __this_01.failures;
											if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_HandUnstickSelfTest. _Failures_k__BackingField = iVar3;
											pSVar20 = __this_01.log;
											pSVar10 = "ALL PASSED";
											if ((float)__this_01.failures != 0.0) {
												SStack_a8._list._0_4_ = (float)__this_01.failures;
												pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_a8);
												pSVar10 = System_String.Format("{0} FAILED",pIVar9);
											}
											if (pSVar20 != null) {
												System_Text_StringBuilder.AppendLine(pSVar20,pSVar10);
												pSVar20 = __this_01.log;
												if (pSVar20 != null) {
													pSVar10 =  (*(pSVar20.klass.vtable)._3_ToString.methodPtr) (pSVar20,(pSVar20.klass.vtable)._3_ToString.method);
													if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo);
													}
													if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Dev_HandUnstickSelfTest. _LastReport_k__BackingField = pSVar10;
													func_0x026009b8(Wardraft_Dev_HandUnstickSelfTest_TypeInfo.static_fields, pSVar10);
													if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pSVar10 = Wardraft_Dev_HandUnstickSelfTest. _LastReport_k__BackingField;
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													UnityEngine_Debug.Log(pSVar10);
													if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Dev_HandUnstickSelfTest. _Running_k__BackingField = false;
													return false;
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
		code_r0x029b33d4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<Test>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<ThinWall>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1071
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandUnstickSelfTest <>4__this; // 0x20
	public bool addition; // 0x28
	private Vector3 <f>5__2; // 0x2C
	private float <thick>5__3; // 0x38
	private GameObject <wall>5__4; // 0x40
	private float <nearFace>5__5; // 0x48
	private Vector3 <ctrl>5__6; // 0x4C
	private Vector3 <startLocal>5__7; // 0x58
	private Vector3 <back>5__8; // 0x64
	private float <freedAt>5__9; // 0x70
	private float <t>5__10; // 0x74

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
		bool ok;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		Il2CppObject *pIVar3;
		Il2CppObject *arg1;
		System_String_o *pSVar4;
		System_Collections_IEnumerator_o *pSVar5;
		int iVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Dev_HandUnstickSelfTest_o *__this_01;
		GorillaLocomotion_Player_o *obj;
		System_Text_StringBuilder_o *__this_02;
		UnityEngine_Object_o *obj_00;
		System_Reflection_FieldInfo_o *__this_03;
		System_String_o *arg0;
		undefined4 uVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o size;
		float fStack_84;
		undefined8 uStack_80;
		float fStack_78;

		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_01 != null) {
				Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_01);
				if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.6);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_01 != null) {
				UVar24 = Wardraft_Dev_HandUnstickSelfTest.get_Fwd(__this_01);
				(this._f_5__2).x = UVar24.x;
				(this._f_5__2).y = UVar24.y;
				(this._f_5__2).z = UVar24.z;
				this._thick_5__3 = 0.04;
				if (__this_01.head != null) {
					UVar24 = UnityEngine_Transform.get_position(__this_01.head);
					if (__this_01.head != null) {
						UVar25 = UnityEngine_Transform.get_position(__this_01.head);
						if (__this_01.head != null) {
							UVar26 = UnityEngine_Transform.get_position(__this_01.head);
							size.z = this._thick_5__3;
							centre.y = UVar25.y + -0.3 + (this._f_5__2).y * 0.45;
							centre.x = UVar24.x + (this._f_5__2).x * 0.45;
							centre.z = UVar26.z + (this._f_5__2).z * 0.45;
							size.x = 2.0;
							size.y = 2.6;
							pUVar2 = Wardraft_Dev_HandUnstickSelfTest.Box(__this_01,"UnstickTestWall",centre,size,this._f_5__2);
							this._wall_5__4 = pUVar2;
							func_0x026009b8();
							this.__2__current = 0x0;
							this._nearFace_5__5 = this._thick_5__3 * -0.5 + 0.45;
							func_0x026009b8(&this.__2__current,0);
							iVar6 = 2;
							goto code_r0x029c94ec;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((__this_01 == null) || (__this_01.head == null)) break;
			UVar24 = UnityEngine_Transform.get_position(__this_01.head);
			uVar17 = (this._f_5__2).x;
			uVar18 = (this._f_5__2).y;
			fVar21 = (this._f_5__2).z;
			fVar9 = this._nearFace_5__5 + -0.06;
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar11 = (pUVar7.downVector).x;
			uVar12 = (pUVar7.downVector).y;
			UVar26.x = UVar24.x + (float)uVar17 * fVar9 + (float)uVar11 * 0.3;
			fVar22 = UVar24.y + (float)uVar18 * fVar9 + (float)uVar12 * 0.3;
			UVar26.z = UVar24.z + fVar21 * fVar9 + (pUVar7.downVector).z * 0.3;
			(this._ctrl_5__6).x = UVar26.x;
			(this._ctrl_5__6).y = fVar22;
			(this._ctrl_5__6).z = UVar26.z;
			if (__this_01.right == null) break;
			UVar26.y = fVar22;
			UnityEngine_Transform.set_position(__this_01.right,UVar26);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 3;
			goto code_r0x029c94ec;
		case 3:
			this.__1__state = -1;
			if ((__this_01 != null) && (obj = __this_01.player, obj != null)) {
				uVar8 = (this._ctrl_5__6).x;
				uVar10 = (this._ctrl_5__6).y;
				uVar13 = (this._f_5__2).x;
				uVar15 = (this._f_5__2).y;
				__this_03 = __this_01.lastRight;
				fVar9 = this._thick_5__3 + 0.06 + obj.minimumRaycastDistance;
				uStack_80 = CONCAT44((float)uVar10 + (float)uVar15 * fVar9, (float)uVar8 + (float)uVar13 * fVar9);
				fStack_78 = (this._ctrl_5__6).z + (this._f_5__2).z * fVar9;
				pIVar3 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_80);
				if (__this_03 != null) {
					System_Reflection_FieldInfo.SetValue(__this_03,obj,pIVar3);
					if (__this_01.player != null) {
						__this_01.player.wasRightHandTouching = true;
						pSVar5 = Wardraft_Dev_HandUnstickSelfTest.Track(__this_01,0.4,this._wall_5__4);
						this.__2__current = pSVar5;
						func_0x026009b8(&this.__2__current,pSVar5);
						this.__1__state = 4;
						return true;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((__this_01 == null) || (__this_01.right == null)) break;
			UVar24 = UnityEngine_Transform.get_localPosition(__this_01.right);
			(this._startLocal_5__7).x = UVar24.x;
			(this._startLocal_5__7).y = UVar24.y;
			(this._startLocal_5__7).z = UVar24.z;
			if ((__this_01.right == null) || (__this_00 = UnityEngine_Transform.get_parent(__this_01.right), __this_00 == null)) break;
			UVar24.z = (this._f_5__2).z * -0.6;
			UVar24.y = (this._f_5__2).y * -0.6;
			UVar24.x = (this._f_5__2).x * -0.6;
			UVar24 = UnityEngine_Transform.InverseTransformVector(__this_00,UVar24);
			(this._back_5__8).x = UVar24.x;
			(this._back_5__8).y = UVar24.y;
			(this._back_5__8).z = UVar24.z;
			this._freedAt_5__9 = -1.0;
			this._t_5__10 = 0.0;
			goto code_r0x029c9180;
		case 5:
			this.__1__state = -1;
			if (__this_01 == null) break;
			Wardraft_Dev_HandUnstickSelfTest.HeadCheck(__this_01,this._wall_5__4);
			if (this._freedAt_5__9 < 0.0) {
				UVar24 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_01);
				fVar9 = Wardraft_Dev_HandUnstickSelfTest.Side(__this_01,UVar24,this._wall_5__4);
				if (fVar9 < 0.0) {
					if (__this_01.right == null) break;
					UVar24 = UnityEngine_Transform.get_localPosition(__this_01.right);
					fVar22 = (this._startLocal_5__7).x;
					fVar21 = (this._startLocal_5__7).y;
					fVar9 = (this._startLocal_5__7).z;
					fVar22 = UVar24.x - fVar22;
					fVar21 = UVar24.y - fVar21;
					fVar9 = UVar24.z - fVar9;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this._freedAt_5__9 = SQRT(fVar9 * fVar9 + fVar22 * fVar22 + fVar21 * fVar21);
				}
			}
		code_r0x029c9180:
			fVar9 = this._t_5__10;
			if (1.0 <= fVar9) {
				pSVar5 = Wardraft_Dev_HandUnstickSelfTest.Track(__this_01,0.3,this._wall_5__4);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar6 = 6;
			}
			else {
				fVar21 = UnityEngine_Time.get_deltaTime();
				fVar9 = fVar9 + fVar21 / 0.8;
				if (1.0 < fVar9) {
					fVar9 = 1.0;
				}
				this._t_5__10 = fVar9;
				if (__this_01.right == null) break;
				uVar14 = (this._back_5__8).x;
				uVar16 = (this._back_5__8).y;
				uVar19 = (this._startLocal_5__7).x;
				uVar20 = (this._startLocal_5__7).y;
				UVar25.x = (float)uVar19 + (float)uVar14 * fVar9;
				UVar25.z = (this._startLocal_5__7).z + fVar9 * (this._back_5__8).z;
				UVar25.y = (float)uVar20 + (float)uVar16 * fVar9;
				UnityEngine_Transform.set_localPosition(__this_01.right,UVar25);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar6 = 5;
			}
		code_r0x029c94ec:
			this.__1__state = iVar6;
			return true;
		case 6:
			this.__1__state = -1;
			if (__this_01 != null) {
				UVar24 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_01);
				fVar9 = Wardraft_Dev_HandUnstickSelfTest.Side(__this_01,UVar24,this._wall_5__4);
				UVar24 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(__this_01);
				if (__this_01.right != null) {
					UVar25 = UnityEngine_Transform.get_position(__this_01.right);
					if (__this_01.right != null) {
						rotation = UnityEngine_Transform.get_rotation(__this_01.right);
						if (__this_01.player != null) {
							UVar26 = UnityEngine_Quaternion.op_Multiply(rotation,__this_01.player.rightHandOffset);
							fVar23 = UVar24.x - (UVar25.x + UVar26.x);
							fVar22 = UVar24.y - (UVar25.y + UVar26.y);
							fVar21 = UVar24.z - (UVar25.z + UVar26.z);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar4 = "  info  A (stock, addition off): hand {0} after a 60 cm pull ({1:F0} cm from the controller)";
							fVar21 = SQRT(fVar21 * fVar21 + fVar23 * fVar23 + fVar22 * fVar22);
							if (this.addition == false) {
								__this_02 = __this_01.log;
								ppSVar1 = &"STILL TRAPPED on the far side";
								if (fVar9 <= 0.0) {
									ppSVar1 = &"freed";
								}
								arg0 = *ppSVar1;
								uStack_80 = CONCAT44(uStack_80._4_4_,fVar21 * 100.0);
								pIVar3 = func_0x02600b74(float_TypeInfo,&uStack_80);
								pSVar4 = System_String.Format(pSVar4,arg0,pIVar3);
								if (__this_02 == null) break;
								System_Text_StringBuilder.AppendLine(__this_02,pSVar4);
							}
							else {
								ok = false;
								if ((fVar9 < 0.0) && (fVar21 < 0.03)) {
									if (0.0 <= this._freedAt_5__9) {
										ok = this._freedAt_5__9 < 0.6;
									}
									else {
										ok = false;
									}
								}
								uStack_80 = CONCAT44(uStack_80._4_4_,this._freedAt_5__9 * 100.0);
								pIVar3 = func_0x02600b74(float_TypeInfo,&uStack_80);
								fStack_84 = fVar21 * 100.0;
								arg1 = func_0x02600b74(float_TypeInfo,&fStack_84);
								pSVar4 = System_String.Format("A. hand through a thin wall: freed after pulling the controller {0:F0} cm back, now on the player's side, {1:F1} cm from the controller",pIVar3,arg1);
								if (__this_01 == null) break;
								Wardraft_Dev_HandUnstickSelfTest.Check(__this_01,ok,pSVar4);
							}
							obj_00 = this._wall_5__4;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(obj_00);
							Wardraft_Dev_HandUnstickSelfTest.HandsUp(__this_01);
							if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar5 = Wardraft_Dev_HandUnstickSelfTest.Wait(0.8);
							this.__2__current = pSVar5;
							func_0x026009b8(&this.__2__current,pSVar5);
							iVar6 = 7;
							goto code_r0x029c94ec;
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<ThinWall>d__32_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<Track>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1072
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public HandUnstickSelfTest <>4__this; // 0x28
	public GameObject wall; // 0x30
	private float <end>5__2; // 0x38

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

		if (this.__1__state == 1) {
			this.__1__state = -1;
			Wardraft_Dev_HandUnstickSelfTest.HeadCheck(this.__4__this,this.wall);
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar1 = UnityEngine_Time.get_time();
			this._end_5__2 = fVar1 + this.seconds;
		}
		fVar1 = UnityEngine_Time.get_time();
		if (this._end_5__2 <= fVar1) {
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<Track>d__45_System_Collections_IEnumerator_Reset__);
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
private sealed class HandUnstickSelfTest.<Wait>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1073
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	private float <end>5__2; // 0x24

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

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar1 = UnityEngine_Time.get_time();
			this._end_5__2 = fVar1 + this.seconds;
		}
		fVar1 = UnityEngine_Time.get_time();
		if (this._end_5__2 <= fVar1) {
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandUnstickSelfTest_<Wait>d__50_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HandUnstickSelfTest : MonoBehaviour // TypeDefIndex: 1074
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private Player player; // 0x20
	private Transform body; // 0x28
	private Transform head; // 0x30
	private Transform left; // 0x38
	private Transform right; // 0x40
	private Behaviour[] tracking; // 0x48
	private StringBuilder log; // 0x50
	private int failures; // 0x58
	private FieldInfo lastRight; // 0x60
	private float worstHeadPenetration; // 0x68
	private GameObject probeBox; // 0x70
	private int fired; // 0x78
	private bool probing; // 0x7C
	private static readonly MethodInfo WrongSide; // 0x10
	private static readonly MethodInfo CurrentRight; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }
	private Vector3 Fwd { get; }
	private Vector3 RightDir { get; }
	private Vector3 Hand { get; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandUnstickSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandUnstickSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandUnstickSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandUnstickSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandUnstickSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandUnstickSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandUnstickSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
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

		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HandUnstickSelfTest._Running_k__BackingField == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_HandUnstickSelfTest.Test(this,method_00);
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_HandUnstickSelfTest_StaticFields *pWVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *pSVar7;

		if (ok) {
			ppSVar6 = &"  PASS  ";
		}
		else {
			this.failures = this.failures + 1;
			ppSVar6 = &"  FAIL  ";
		}
		pSVar7 = this.log;
		pSVar4 = System_String.Concat(*ppSVar6,line);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar4);
			pSVar7 = this.log;
			if (pSVar7 != null) {
				pSVar4 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandUnstickSelfTest._LastReport_k__BackingField = pSVar4;
				pWVar5 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<Test>d__25))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<Test>d__25_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private Vector3 get_Fwd()
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;

		if (this.body != null) {
			UVar10 = UnityEngine_Transform.get_forward(this.body);
			fVar6 = UVar10.z;
			fVar5 = UVar10.y;
			fVar4 = UVar10.x;
			pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar9 = (pUVar1.upVector).x;
			fVar8 = (pUVar1.upVector).y;
			fVar7 = (pUVar1.upVector).z;
			fVar2 = fVar7 * fVar7 + fVar9 * fVar9 + fVar8 * fVar8;
			if (UnityEngine_Mathf.Epsilon <= fVar2) {
				fVar3 = fVar6 * fVar7 + fVar4 * fVar9 + fVar5 * fVar8;
				fVar4 = fVar4 - (fVar9 * fVar3) / fVar2;
				fVar5 = fVar5 - (fVar8 * fVar3) / fVar2;
				fVar6 = fVar6 - (fVar7 * fVar3) / fVar2;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar7 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
			if (fVar7 <= 1e-05) {
				pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar1.zeroVector).x;
				fVar5 = (pUVar1.zeroVector).y;
				fVar6 = (pUVar1.zeroVector).z;
			}
			else {
				fVar4 = fVar4 / fVar7;
				fVar5 = fVar5 / fVar7;
				fVar6 = fVar6 / fVar7;
			}
			UVar10.y = fVar5;
			UVar10.x = fVar4;
			UVar10.z = fVar6;
			return UVar10;
		}
		ThrowNullReferenceException();
	}

	private Vector3 get_RightDir()
	{
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar2 = (pUVar1.upVector).x;
		fVar3 = (pUVar1.upVector).y;
		fVar4 = (pUVar1.upVector).z;
		UVar5 = Wardraft_Dev_HandUnstickSelfTest.get_Fwd(this,method);
		UVar6.x = fVar3 * UVar5.z - fVar4 * UVar5.y;
		UVar6.y = fVar4 * UVar5.x - fVar2 * UVar5.z;
		UVar6.z = fVar2 * UVar5.y - fVar3 * UVar5.x;
		return UVar6;
	}

	private Vector3 get_Hand()
	{
		System_Reflection_FieldInfo_o *pSVar1;
		UnityEngine_Vector3_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined1 auVar3 [16];

		pSVar1 = this.lastRight;
		if (pSVar1 != null) {
			auVar3 = (*(pSVar1.klass.vtable)._25_unknown.methodPtr) (pSVar1,this.player,(pSVar1.klass.vtable)._25_unknown.method);
			method = auVar3._8_8_;
			if (auVar3._0_8_ != (long *)0x0) {
				if (*(Il2CppClass **)(*auVar3._0_8_ + 0x40) == (UnityEngine_Vector3_TypeInfo._1).element_class) {
					pUVar2 = func_0x02600b78();
					return *pUVar2;
				}
				ThrowInvalidCastException();
			}
		}
		ThrowNullReferenceException(0,method);
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<ThinWall>d__32))]
	private IEnumerator ThinWall(bool addition)
	{
		Wardraft_Dev_HandUnstickSelfTest__ThinWall_d__32_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<ThinWall>d__32_TypeInfo);
		Wardraft_Dev_HandUnstickSelfTest_<ThinWall>d__32.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.addition = addition;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<LowRoof>d__33))]
	private IEnumerator LowRoof(bool addition)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<LowRoof>d__33_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[1].field_0x10 = addition;
		return __this_00;
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<Corner>d__34))]
	private IEnumerator Corner(float offFace, string label)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<Corner>d__34_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(float *)&__this_00[1].field_0x10 = offFace;
		*(System_String_o **)&__this_00[3].field_0x10 = label;
		func_0x026009b8(&__this_00[3].field_0x10,label);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<DragIntoWall>d__35))]
	private IEnumerator DragIntoWall()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<DragIntoWall>d__35_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<Climb>d__36))]
	private IEnumerator Climb(Action<float> result)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<Climb>d__36_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_Action_float__o **)&__this_00[1].field_0x10 = result;
		func_0x026009b8(&__this_00[1].field_0x10,result);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<FloorDrag>d__37))]
	private IEnumerator FloorDrag(Action<float> result)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<FloorDrag>d__37_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_Action_float__o **)&__this_00[1].field_0x10 = result;
		func_0x026009b8(&__this_00[1].field_0x10,result);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<PlantRightHand>d__38))]
	private IEnumerator PlantRightHand()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<PlantRightHand>d__38_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<MoveRight>d__39))]
	private IEnumerator MoveRight(Vector3 targetLocal, float seconds)
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<MoveRight>d__39_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(float *)&__this_00[2].klass = targetLocal.y;
		*(float *)((long)&__this_00[2].klass + 4) = targetLocal.z;
		*(float *)&__this_00[1].field_0x10 = seconds;
		*(float *)&__this_00[1].field_0x14 = targetLocal.x;
		return __this_00;
	}

	private void Probe()
	{
		System_Object_array *parameters;
		Il2CppObject *pIVar1;
		long lVar2;
		System_Reflection_MethodInfo_o *__this_00;
		char *pcVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *obj;
		System_Reflection_MethodInfo_o *__this_01;
		GorillaLocomotion_Player_o **ppGVar5;
		UnityEngine_Vector3_o UVar6;
		undefined1 auVar7 [16];
		float fStack_50;
		float fStack_4c;
		float fStack_48;

		if (this.probing == false) {
			return;
		}
		ppGVar5 = &this.player;
		obj = *ppGVar5;
		if (obj != null) {
			if (obj.wasRightHandTouching == false) {
				return;
			}
			if ((Wardraft_Dev_HandUnstickSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HandUnstickSelfTest_TypeInfo,method);
				obj = *ppGVar5;
			}
			__this_01 = Wardraft_Dev_HandUnstickSelfTest.WrongSide;
			auVar7 = func_0x02600adc(object___TypeInfo,2);
			parameters = auVar7._0_8_;
			UVar6 = Wardraft_Dev_HandUnstickSelfTest.get_Hand(this,auVar7._8_8_);
			fStack_48 = UVar6.z;
			fStack_4c = UVar6.y;
			fStack_50 = UVar6.x;
			pIVar1 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_50);
			if (parameters != null) {
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_029aeecc:
					uVar4 = func_0x02600cac();
					FUN_02600b5c(uVar4,0);
				}
				if ((int)parameters.Length == 0) {
		LAB_029aeec8:
					ThrowIndexOutOfRangeException();
				}
				parameters[0] = pIVar1;
				func_0x026009b8(parameters.m_Items,pIVar1);
				__this_00 = Wardraft_Dev_HandUnstickSelfTest.CurrentRight;
				if (__this_00 != null) {
					pIVar1 = System_Reflection_MethodBase.Invoke(__this_00,*ppGVar5, 0x0);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_029aeecc;
					if ((uint)parameters.Length < 2) goto LAB_029aeec8;
					parameters[1] = pIVar1;
					func_0x026009b8(parameters.m_Items + 1,pIVar1);
					if ((__this_01 != null) && (pIVar1 = System_Reflection_MethodBase.Invoke(__this_01,obj, parameters), pIVar1 != null)) {
						if ((pIVar1.klass._1).element_class != (bool_TypeInfo._1).element_class) {
							ThrowInvalidCastException();
						}
						pcVar3 = (char *)func_0x02600b78();
						if (*pcVar3 == '\0') {
							return;
						}
						this.fired = this.fired + 1;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<Track>d__45))]
	private IEnumerator Track(float seconds, GameObject wall)
	{
		Wardraft_Dev_HandUnstickSelfTest__Track_d__45_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<Track>d__45_TypeInfo);
		Wardraft_Dev_HandUnstickSelfTest_<Track>d__45.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.seconds = seconds;
			__this_00.wall = wall;
			func_0x026009b8(&__this_00.wall,wall);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private GameObject Box(string name, Vector3 centre, Vector3 size, Vector3 forward)
	{
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Quaternion_o rotation;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			UnityEngine_GameObject.set_layer(__this_00,0);
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			rotation = UnityEngine_Quaternion.LookRotation(forward);
			if (pUVar1 != null) {
				UnityEngine_Transform.SetPositionAndRotation(pUVar1,centre,rotation);
				pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_localScale(pUVar1,size);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Physics.SyncTransforms();
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private float Side(Vector3 p, GameObject wall)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Vector3_o UVar3;

		if ((wall != null) && (pUVar1 = UnityEngine_GameObject.get_transform(wall), this = 0x0, pUVar1 != null))
		{
			UVar2 = UnityEngine_Transform.get_position(pUVar1);
			pUVar1 = UnityEngine_GameObject.get_transform(wall);
			this = 0x0;
			if (pUVar1 != null) {
				UVar3 = UnityEngine_Transform.get_forward(pUVar1);
				return (p.z - UVar2.z) * UVar3.z + (p.x - UVar2.x) * UVar3.x + (p.y - UVar2.y) * UVar3.y;
			}
		}
		ThrowNullReferenceException(this);
	}

	private void HeadCheck(GameObject wall)
	{
		bool bVar1;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_SphereCollider_o *__this_01;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(wall,null);
		if (bVar1) {
			return;
		}
		if (wall != null) {
			__this_00 =  UnityEngine_GameObject.GetComponent<object>(wall, Method_UnityEngine_GameObject_GetComponent<Collider>__);
			if (this.head != null) {
				position = UnityEngine_Transform.get_position(this.head);
				if (__this_00 != null) {
					UVar6 = UnityEngine_Collider.ClosestPoint(__this_00,position);
					if ((this.player != null) && (__this_01 = this.player.headCollider, __this_01 != null)) {
						fVar2 = UnityEngine_SphereCollider.get_radius(__this_01);
						fVar3 = UVar6.x - position.x;
						fVar4 = UVar6.y - position.y;
						fVar5 = UVar6.z - position.z;
						fVar3 = fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4;
						if (1e-10 <= fVar3) {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar3 = fVar2 - SQRT(fVar3);
						}
						else {
							fVar3 = fVar2 + 0.1;
						}
						if (this.player != null) {
							fVar3 = (fVar3 - fVar2 * (1.0 - this.player.defaultPrecision)) + -0.002;
							fVar2 = this.worstHeadPenetration;
							if (this.worstHeadPenetration <= fVar3) {
								fVar2 = fVar3;
							}
							this.worstHeadPenetration = fVar2;
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void HandsUp()
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar2;
		float fStack_30;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		if (this.left != null) {
			value.z = 0.2;
			value.x = -0.3;
			value.y = 0.2;
			UnityEngine_Transform.set_localPosition(this.left,value);
			if (this.right != null) {
				value_00.z = 0.2;
				value_00.x = 0.3;
				value_00.y = 0.2;
				UnityEngine_Transform.set_localPosition(this.right,value_00);
				pUVar1 = this.left;
				UVar2 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0xbfc90fdb) << 0x40));
				if (pUVar1 != null) {
					UnityEngine_Transform.set_localRotation(pUVar1,UVar2);
					pUVar1 = this.right;
					UVar2 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
					fStack_24 = UVar2.w;
					fStack_28 = UVar2.z;
					fStack_2c = UVar2.y;
					fStack_30 = UVar2.x;
					if (pUVar1 != null) {
						if (pcRam0000000005e1b358 == (code *)0x0) {
							pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b358)(pUVar1,&fStack_30);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HandUnstickSelfTest.<Wait>d__50))]
	private static IEnumerator Wait(float seconds)
	{
		Wardraft_Dev_HandUnstickSelfTest__Wait_d__50_o *this;

		this =  func_0x02600c80(Wardraft_Dev_HandUnstickSelfTest_<Wait>d__50_TypeInfo);
		Wardraft_Dev_HandUnstickSelfTest_<Wait>d__50.ctor(this,0);
		if (this != null) {
			this.seconds = seconds;
			return this;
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandUnstickSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HandUnstickSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HandUnstickSelfTest_TypeInfo.static_fields;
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
	internal static Vector3 <Corner>g__P|34_0(float along, float ahead, ref HandUnstickSelfTest.<>c__DisplayClass34_0 )
	{
		return;
	}
}

