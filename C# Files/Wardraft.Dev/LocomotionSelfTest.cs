// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class LocomotionSelfTest.<>c // TypeDefIndex: 1218
{
	// Fields
	public static readonly LocomotionSelfTest.<>c <>9; // 0x0
	public static Func<bool> <>9__24_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LocomotionSelfTest___c_o *this;
		Wardraft_Dev_LocomotionSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_LocomotionSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_LocomotionSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Run>b__24_0()
	{
		return true;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LocomotionSelfTest.<>c__DisplayClass24_0 // TypeDefIndex: 1219
{
	// Fields
	public float moved; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Run>b__1(float m)
	{
		this.moved = m;
		return;
	}

	internal void <Run>b__2(float m)
	{
		this.moved = m;
		return;
	}

	internal void <Run>b__3(float m)
	{
		this.moved = m;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LocomotionSelfTest.<Drag>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1220
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	public float seconds; // 0x28
	public Vector3 handMoveLocal; // 0x2C
	public Action<float> result; // 0x38
	private Vector3 <bodyStart>5__2; // 0x40
	private Vector3 <start>5__3; // 0x4C
	private float <t>5__4; // 0x58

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
		MethodInfo *method_00;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *method_01;
		int iVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		System_Action_float__o *pSVar5;
		Wardraft_Dev_LocomotionSelfTest_o *__this_00;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;

		iVar3 = this.__1__state;
		bVar1 = false;
		if (iVar3 == 2) {
			iVar3 = -1;
		}
		else {
			__this_00 = this.__4__this;
			if (iVar3 == 1) {
				fVar7 = this._t_5__4;
				this.__1__state = -1;
				if (1.0 <= fVar7) {
					if ((__this_00 != null) && (__this_00.body != null)) {
						UVar18 = UnityEngine_Transform.get_position(__this_00.body);
						fVar7 = (this._bodyStart_5__2).x;
						fVar16 = (this._bodyStart_5__2).y;
						fVar6 = (this._bodyStart_5__2).z;
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar14 = (pUVar4.upVector).x;
						fVar15 = (pUVar4.upVector).y;
						fVar17 = (pUVar4.upVector).z;
						fVar7 = UVar18.x - fVar7;
						fVar8 = fVar17 * fVar17 + fVar14 * fVar14 + fVar15 * fVar15;
						fVar16 = UVar18.y - fVar16;
						fVar6 = UVar18.z - fVar6;
						if (UnityEngine_Mathf.Epsilon <= fVar8) {
							fVar9 = fVar6 * fVar17 + fVar7 * fVar14 + fVar16 * fVar15;
							fVar7 = fVar7 - (fVar14 * fVar9) / fVar8;
							fVar16 = fVar16 - (fVar15 * fVar9) / fVar8;
							fVar6 = fVar6 - (fVar17 * fVar9) / fVar8;
						}
						if (__this_00.body != null) {
							UVar18 = UnityEngine_Transform.TransformDirection(__this_00.body,(this.handMoveLocal).x,(this.handMoveLocal).y, (this.handMoveLocal).z);
							fVar15 = UVar18.z;
							fVar17 = UVar18.y;
							fVar14 = UVar18.x;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar8 = SQRT(fVar15 * fVar15 + fVar14 * fVar14 + fVar17 * fVar17);
							if (fVar8 <= 1e-05) {
								pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar14 = (pUVar4.zeroVector).x;
								fVar17 = (pUVar4.zeroVector).y;
								fVar15 = (pUVar4.zeroVector).z;
							}
							else {
								fVar14 = fVar14 / fVar8;
								fVar17 = fVar17 / fVar8;
								fVar15 = fVar15 / fVar8;
							}
							pSVar5 = this.result;
							if (pSVar5 != null) {
								(*(code *)pSVar5.invoke_impl) ((fVar16 * -fVar17 - fVar7 * fVar14) - fVar6 * fVar15,pSVar5.method_code, pSVar5.method);
								Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00,method_01);
								pSVar2 = Wardraft_Dev_LocomotionSelfTest.Wait(0.8,method_00);
								this.__2__current = pSVar2;
								func_0x026009b8();
								bVar1 = true;
								iVar3 = 2;
								goto LAB_02a465c8;
							}
						}
					}
					goto LAB_02a465ec;
				}
			}
			else {
				if (iVar3 != 0) {
					return false;
				}
				this.__1__state = -1;
				if ((__this_00 == null) || (__this_00.body == null)) goto LAB_02a465ec;
				UVar18 = UnityEngine_Transform.get_position(__this_00.body);
				(this._bodyStart_5__2).x = UVar18.x;
				(this._bodyStart_5__2).y = UVar18.y;
				(this._bodyStart_5__2).z = UVar18.z;
				if (__this_00.right == null) goto LAB_02a465ec;
				UVar18 = UnityEngine_Transform.get_localPosition(__this_00.right);
				fVar7 = 0.0;
				(this._start_5__3).x = UVar18.x;
				(this._start_5__3).y = UVar18.y;
				(this._start_5__3).z = UVar18.z;
				this._t_5__4 = 0.0;
			}
			fVar6 = UnityEngine_Time.get_deltaTime();
			fVar7 = fVar7 + fVar6 / this.seconds;
			if (1.0 < fVar7) {
				fVar7 = 1.0;
			}
			this._t_5__4 = fVar7;
			if ((__this_00 == null) || (__this_00.right == null)) {
		LAB_02a465ec:
				ThrowNullReferenceException();
			}
			uVar10 = (this.handMoveLocal).x;
			uVar11 = (this.handMoveLocal).y;
			uVar12 = (this._start_5__3).x;
			uVar13 = (this._start_5__3).y;
			UVar18.x = (float)uVar12 + (float)uVar10 * fVar7;
			UVar18.z = (this._start_5__3).z + fVar7 * (this.handMoveLocal).z;
			UVar18.y = (float)uVar13 + (float)uVar11 * fVar7;
			UnityEngine_Transform.set_localPosition(__this_00.right,UVar18);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar3 = 1;
			bVar1 = true;
		}
		LAB_02a465c8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<Drag>d__35_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<FallCase>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1221
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	public bool handsDown; // 0x28
	public Rigidbody rb; // 0x30
	public Vector3 startVelocity; // 0x38
	public bool boostDown; // 0x44
	public float restY; // 0x48
	public string label; // 0x50
	private float <minY>5__2; // 0x58
	private float <minHeadGap>5__3; // 0x5C
	private float <maxSpeed>5__4; // 0x60
	private bool <boosted>5__5; // 0x64
	private float <end>5__6; // 0x68
	private float <rising>5__7; // 0x6C
	private int <settled>5__8; // 0x70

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
		int iVar2;
		MethodInfo *extraout_x0;
		MethodInfo *extraout_x0_00;
		UnityEngine_WaitForFixedUpdate_o *__this_00;
		Il2CppObject *pIVar3;
		Il2CppObject *pIVar4;
		System_String_o *str1;
		MethodInfo *method_00;
		System_Collections_IEnumerator_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *pMVar6;
		Wardraft_Dev_LocomotionSelfTest_o *__this_01;
		UnityEngine_Rigidbody_o *pUVar7;
		System_String_o *pSVar8;
		float fVar9;
		undefined4 uVar11;
		float fVar12;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;
		UnityEngine_RaycastHit_o UStack_a0;
		float fVar10;

		UStack_a0.m_UV.y = 0.0;
		UStack_a0.m_Collider = 0;
		UStack_a0.m_UV.x = 0.0;
		UStack_a0.m_Point.z = 0.0;
		UStack_a0.m_Normal.x = 0.0;
		UStack_a0.m_Point.x = 0.0;
		UStack_a0.m_Point.y = 0.0;
		UStack_a0.m_FaceID = 0;
		UStack_a0.m_Distance = 0.0;
		UStack_a0.m_Normal.y = 0.0;
		UStack_a0.m_Normal.z = 0.0;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_01 == null) goto code_r0x02a46ce0;
			Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_01,method);
			pMVar6 = extraout_x0;
			if (this.handsDown != false) {
				if (__this_01.left == null) goto code_r0x02a46ce0;
				value.z = 0.2;
				value.x = -0.25;
				value.y = -0.9;
				UnityEngine_Transform.set_localPosition(__this_01.left,value);
				if (__this_01.right == null) goto code_r0x02a46ce0;
				value_00.z = 0.2;
				value_00.x = 0.25;
				value_00.y = -0.9;
				UnityEngine_Transform.set_localPosition(__this_01.right,value_00);
				pMVar6 = extraout_x0_00;
			}
			pSVar5 = Wardraft_Dev_LocomotionSelfTest.Wait(0.3,pMVar6);
			this.__2__current = pSVar5;
			func_0x026009b8(&this.__2__current,pSVar5);
			bVar1 = true;
			this.__1__state = 1;
			break;
		case 1:
			this.__1__state = -1;
			if (((this.rb == null) || (UnityEngine_Rigidbody.set_velocity(this.rb,this.startVelocity), __this_01 == null)) || (__this_01.body == null)) goto code_r0x02a46ce0;
			UVar13 = UnityEngine_Transform.get_position(__this_01.body);
			this._minY_5__2 = UVar13.y;
			this._boosted_5__5 = false;
			this._minHeadGap_5__3 = 3.4028235e+38;
			this._maxSpeed_5__4 = 0.0;
			fVar12 = UnityEngine_Time.get_time();
			this._end_5__6 = fVar12 + 6.0;
			fVar12 = UnityEngine_Time.get_time();
			this._rising_5__7 = fVar12 + 0.2;
			goto code_r0x02a46aac;
		case 2:
			this.__1__state = -1;
			if (this.rb == null) goto code_r0x02a46ce0;
			UVar13 = UnityEngine_Rigidbody.get_position(this.rb);
			fVar10 = UVar13.y;
			fVar12 = this._minY_5__2;
			if (fVar10 <= this._minY_5__2) {
				fVar12 = fVar10;
			}
			this._minY_5__2 = fVar12;
			if (this.rb == null) goto code_r0x02a46ce0;
			fVar12 = this._maxSpeed_5__4;
			UVar13 = UnityEngine_Rigidbody.get_velocity(this.rb);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar11 = 0;
			fVar9 = SQRT(UVar13.z * UVar13.z + UVar13.x * UVar13.x + UVar13.y * UVar13.y);
			if (fVar12 <= fVar9) {
				fVar12 = fVar9;
			}
			this._maxSpeed_5__4 = fVar12;
			if ((__this_01 == null) || (__this_01.head == null)) goto code_r0x02a46ce0;
			UVar13 = UnityEngine_Transform.get_position(__this_01.head);
			if (__this_01.head == null) goto code_r0x02a46ce0;
			fVar12 = __this_01.floorY;
			UVar14 = UnityEngine_Transform.get_position(__this_01.head);
			UVar13.z = UVar14.z;
			if (__this_01.player == null) goto code_r0x02a46ce0;
			UVar14 = UnityEngine_Vector3.downVector;
			iVar2 = UnityEngine_LayerMask.get_value(&__this_01.player.locomotionEnabledLayers);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo);
			}
			UVar13.y = fVar12 + 50.0;
			bVar1 = UnityEngine_Physics.Raycast(UVar13,UVar14,&UStack_a0,100.0,iVar2,1);
			if (bVar1) {
				if (__this_01.head == null) goto code_r0x02a46ce0;
				fVar12 = this._minHeadGap_5__3;
				UVar13 = UnityEngine_Transform.get_position(__this_01.head);
				UVar14 = UnityEngine_RaycastHit.get_point(&UStack_a0);
				fVar9 = UVar13.y - UVar14.y;
				if (fVar9 <= fVar12) {
					fVar12 = fVar9;
				}
				this._minHeadGap_5__3 = fVar12;
			}
			if ((this.boostDown != false) && (this._boosted_5__5 == false)) {
				if (this.rb == null) goto code_r0x02a46ce0;
				UVar13 = UnityEngine_Rigidbody.get_velocity(this.rb);
				if ((UVar13.y < 0.0) && (fVar10 < this.restY + 4.0)) {
					pUVar7 = this.rb;
					if (pUVar7 == null) goto code_r0x02a46ce0;
					UVar13 = UnityEngine_Rigidbody.get_velocity(pUVar7);
					UVar14.x = UVar13.x;
					if (this.rb == null) goto code_r0x02a46ce0;
					UVar13 = UnityEngine_Rigidbody.get_velocity(this.rb);
					UVar14.z = UVar13.z;
					UVar14.y = -40.0;
					UnityEngine_Rigidbody.set_velocity(pUVar7,UVar14);
					this._boosted_5__5 = true;
				}
			}
			fVar12 = UnityEngine_Time.get_time();
			if (fVar12 <= this._rising_5__7) {
		code_r0x02a46aac:
				this._settled_5__8 = 0;
		code_r0x02a46ab0:
				fVar12 = UnityEngine_Time.get_time();
				if (this._end_5__6 <= fVar12) goto code_r0x02a46af8;
				__this_00 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
				UnityEngine_WaitForFixedUpdate.ctor(__this_00);
				this.__2__current = __this_00;
				func_0x026009b8(&this.__2__current,__this_00);
				iVar2 = 2;
			}
			else {
				if (this.rb == null) goto code_r0x02a46ce0;
				UVar13 = UnityEngine_Rigidbody.get_velocity(this.rb);
				if ((0.01 <= UVar13.z * UVar13.z + UVar13.x * UVar13.x + UVar13.y * UVar13.y) || (0.3 <= ABS(fVar10 - this.restY))) goto code_r0x02a46aac;
				iVar2 = this._settled_5__8 + 1;
				this._settled_5__8 = iVar2;
				if (iVar2 < 0xb) goto code_r0x02a46ab0;
		code_r0x02a46af8:
				if (__this_01.body == null) {
		code_r0x02a46ce0:
					ThrowNullReferenceException();
				}
				UVar13 = UnityEngine_Transform.get_position(__this_01.body);
				if ((this._minY_5__2 <= __this_01.floorY + 0.1) || (this._minHeadGap_5__3 <= 0.1)) {
					bVar1 = false;
				}
				else {
					bVar1 = ABS(UVar13.y - this.restY) < 0.6;
				}
				pSVar8 = this.label;
				fStack_a4 = this._maxSpeed_5__4;
				pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_a4);
				fStack_a8 = this._minY_5__2 - __this_01.floorY;
				pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_a8);
				pSVar8 = System_String.Format("   {0}: max speed {1:F1} m/s, lowest body {2:F2} m above floor, ",pSVar8,pIVar3,pIVar4);
				fStack_ac = this._minHeadGap_5__3;
				pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_ac);
				fStack_b0 = UVar13.y - this.restY;
				pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_b0);
				pMVar6 = 0x0;
				str1 = System_String.Format("lowest head gap {0:F2} m, ended {1:+0.00;-0.00} m from rest",pIVar3,pIVar4);
				pSVar8 = System_String.Concat(pSVar8,str1);
				Wardraft_Dev_LocomotionSelfTest.Check(__this_01,bVar1,pSVar8,pMVar6);
				Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_01,method_01);
				pUVar7 = this.rb;
				if (pUVar7 == null) goto code_r0x02a46ce0;
				UnityEngine_Rigidbody.set_velocity(pUVar7,UnityEngine_Vector3.zeroVector);
				pSVar5 = Wardraft_Dev_LocomotionSelfTest.Wait(0.3,method_00);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar2 = 3;
			}
			this.__1__state = iVar2;
			bVar1 = true;
			break;
		case 3:
			bVar1 = false;
			this.__1__state = -1;
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<FallCase>d__27_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<FallThroughTests>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1222
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	private Rigidbody <rb>5__2; // 0x28
	private float <restY>5__3; // 0x30
	private int[] <>7__wrap3; // 0x38
	private int <>7__wrap4; // 0x40
	private int <hz>5__6; // 0x44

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
		MethodInfo *method_00;
		System_Int32_array *pSVar2;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		System_Collections_IEnumerator_o *pSVar5;
		System_Int32_array *extraout_x1;
		MethodInfo *method_01;
		System_Int32_array *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *in_x5;
		int iVar6;
		uint uVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		System_Int32_array *pSVar9;
		Wardraft_Dev_LocomotionSelfTest_o *__this_00;
		System_Text_StringBuilder_o *__this_01;
		UnityEngine_Rigidbody_o *pUVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o startVelocity;
		UnityEngine_Vector3_o startVelocity_00;
		UnityEngine_Vector3_o startVelocity_01;
		float fStack_34;

		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.player != null)) {
				pUVar10 =  UnityEngine_Component.GetComponent<object>(__this_00.player,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
				this._rb_5__2 = pUVar10;
				func_0x026009b8();
				Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00,method_01);
				pSVar5 = Wardraft_Dev_LocomotionSelfTest.Wait(1.0,method_00);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.body == null)) break;
			UVar12 = UnityEngine_Transform.get_position(__this_00.body);
			fVar11 = UVar12.y;
			this._restY_5__3 = fVar11;
			__this_01 = __this_00.log;
			fStack_34 = fVar11 - __this_00.floorY;
			pIVar3 = func_0x02600b74(fStack_34,fVar11,UVar12.z,float_TypeInfo,&fStack_34);
			pSVar4 = System_String.Format("7. Fall-through tests (rest body y {0:F2} m above the floor):",pIVar3);
			if (__this_01 == null) break;
			System_Text_StringBuilder.AppendLine(__this_01,pSVar4);
			pSVar2 = func_0x02600adc(int___TypeInfo,2);
			if (pSVar2 == null) break;
			iVar6 = (int)pSVar2.Length;
			method = pSVar2;
			if ((iVar6 == 0) || (pSVar2[0] = 0x5a, iVar6 == 1)) goto code_r0x02a47320;
			pSVar2[1] = 0x14;
			this.__7__wrap3 = pSVar2;
			func_0x026009b8(&this.__7__wrap3);
			uVar7 = 0;
			this.__7__wrap4 = 0;
			method = extraout_x1_00;
			goto code_r0x02a471a8;
		case 2:
			this.__1__state = -1;
			fStack_34 = (float)this._hz_5__6;
			pIVar3 = func_0x02600b74(int_TypeInfo,&fStack_34);
			pSVar4 = System_String.Format("@{0} fps fast fall (40 m/s down)",pIVar3);
			pUVar10 = this._rb_5__2;
			fVar11 = this._restY_5__3;
			if (__this_00 != null) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				startVelocity.z = (pUVar8.upVector).z * 8.0;
				startVelocity.y = (pUVar8.upVector).y * 8.0;
				startVelocity.x = (pUVar8.upVector).x * 8.0;
				pSVar5 = Wardraft_Dev_LocomotionSelfTest.FallCase(__this_00,pSVar4,pUVar10,fVar11,startVelocity,true,false,in_x5);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar6 = 3;
		code_r0x02a4718c:
				this.__1__state = iVar6;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			fStack_34 = (float)this._hz_5__6;
			pIVar3 = func_0x02600b74(int_TypeInfo,&fStack_34);
			pSVar4 = System_String.Format("@{0} fps slam (30 m/s into the floor)",pIVar3);
			pUVar10 = this._rb_5__2;
			fVar11 = this._restY_5__3;
			if (__this_00 == null) break;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			startVelocity_00.z = (pUVar8.downVector).z * 30.0;
			startVelocity_00.y = (pUVar8.downVector).y * 30.0;
			startVelocity_00.x = (pUVar8.downVector).x * 30.0;
			pSVar5 = Wardraft_Dev_LocomotionSelfTest.FallCase(__this_00,pSVar4,pUVar10,fVar11,startVelocity_00,false,false,in_x5);
			this.__2__current = pSVar5;
			func_0x026009b8(&this.__2__current,pSVar5);
			iVar6 = 4;
			goto code_r0x02a472b4;
		case 4:
			this.__1__state = -1;
			fStack_34 = (float)this._hz_5__6;
			pIVar3 = func_0x02600b74(int_TypeInfo,&fStack_34);
			pSVar4 = System_String.Format("@{0} fps fast fall, hands down",pIVar3);
			pUVar10 = this._rb_5__2;
			fVar11 = this._restY_5__3;
			if (__this_00 != null) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar12.z = (pUVar8.upVector).z * 8.0;
				UVar12.y = (pUVar8.upVector).y * 8.0;
				UVar12.x = (pUVar8.upVector).x * 8.0;
				pSVar5 = Wardraft_Dev_LocomotionSelfTest.FallCase(__this_00,pSVar4,pUVar10,fVar11,UVar12,true,true,in_x5);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar6 = 5;
				goto code_r0x02a4718c;
			}
			break;
		case 5:
			this.__1__state = -1;
			uVar7 = this.__7__wrap4 + 1;
			this.__7__wrap4 = uVar7;
		code_r0x02a471a8:
			pSVar2 = &this.__7__wrap3;
			pSVar9 = *(System_Int32_array **)pSVar2;
			if (pSVar9 != null) {
				uVar1 = (uint)pSVar9.Length;
				if ((int)uVar7 < (int)uVar1) {
					if (uVar1 <= uVar7) {
		code_r0x02a47320:
						ThrowIndexOutOfRangeException(pSVar2,method);
					}
					iVar6 = pSVar9[(int)uVar7];
					this._hz_5__6 = iVar6;
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Application.set_targetFrameRate(iVar6);
					fStack_34 = (float)this._hz_5__6;
					pIVar3 = func_0x02600b74(int_TypeInfo,&fStack_34);
					pSVar4 = System_String.Format("@{0} fps high fall (20 m/s up)",pIVar3);
					pUVar10 = this._rb_5__2;
					fVar11 = this._restY_5__3;
					if (__this_00 != null) {
						pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
						startVelocity_01.z = (pUVar8.upVector).z * 20.0;
						startVelocity_01.y = (pUVar8.upVector).y * 20.0;
						startVelocity_01.x = (pUVar8.upVector).x * 20.0;
						pSVar5 = Wardraft_Dev_LocomotionSelfTest.FallCase(__this_00,pSVar4,pUVar10,fVar11,startVelocity_01,false,false,in_x5);
						this.__2__current = pSVar5;
						func_0x026009b8(&this.__2__current,pSVar5);
						iVar6 = 2;
		code_r0x02a472b4:
						this.__1__state = iVar6;
						return true;
					}
				}
				else {
					*(System_Int32_array **)pSVar2 = 0x0;
					func_0x026009b8(pSVar2,0);
					if (__this_00 != null) {
						iVar6 = __this_00.baseFrameRate;
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Application.set_targetFrameRate(iVar6);
						Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00,method_02);
						return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<FallThroughTests>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<Finish>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1223
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	public int oldTarget; // 0x28
	public int oldVsync; // 0x2C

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
		int value;
		uint uVar1;
		bool bVar2;
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		ulong uVar4;
		Wardraft_Dev_LocomotionSelfTest_o *__this_00;
		UnityEngine_Object_o *pUVar5;
		System_Text_StringBuilder_o *pSVar6;
		System_String_o **ppSVar7;
		UnityEngine_Behaviour_array *pUVar8;
		ulong uVar9;
		int iStack_34;

		if (this.__1__state != 0) {
			return false;
		}
		__this_00 = this.__4__this;
		this.__1__state = -1;
		if (__this_00 != null) {
			Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00,method);
			value = this.oldTarget;
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Application.set_targetFrameRate(value);
			UnityEngine_QualitySettings.set_vSyncCount(this.oldVsync);
			pUVar8 = __this_00.tracking;
			if (pUVar8 != null) {
				if (0 < (int)pUVar8.Length) {
					uVar9 = 0;
					uVar4 = pUVar8.Length & 0xffffffff;
					do {
						pUVar5 = pUVar8[uVar9];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if (bVar2) {
							if (pUVar5 == null) goto LAB_02a47608;
							UnityEngine_Behaviour.set_enabled(pUVar5,true);
						}
						uVar1 = (uint)pUVar8.Length;
						uVar4 = (ulong)uVar1;
						uVar9 = uVar9 + 1;
					} while ((long)uVar9 < (long)(int)uVar1);
				}
				pUVar5 = __this_00.testFloor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					pUVar5 = __this_00.testFloor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar5);
					Wardraft_Maps_MapBoundsGuard.ModeSuppressed = __this_00.prevSuppress;
					func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields);
				}
				pSVar6 = __this_00.log;
				pSVar3 = "ALL CHECKS PASSED.";
				if (__this_00._Failures_k__BackingField != 0) {
					iStack_34 = __this_00._Failures_k__BackingField;
					arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
					pSVar3 = System_String.Format("{0} CHECK(S) FAILED.",arg0);
				}
				if (pSVar6 != null) {
					System_Text_StringBuilder.AppendLine(pSVar6,pSVar3);
					pSVar6 = __this_00.log;
					if (pSVar6 != null) {
						pSVar3 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
						ppSVar7 = &__this_00._Result_k__BackingField;
						*ppSVar7 = pSVar3;
						func_0x026009b8(ppSVar7,pSVar3);
						pSVar3 = *ppSVar7;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log(pSVar3);
						__this_00._Running_k__BackingField = false;
						return false;
					}
				}
			}
		}
		LAB_02a47608:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<Finish>d__30_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<Fling>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1224
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	private Rigidbody <rb>5__2; // 0x28
	private Vector3 <start>5__3; // 0x30
	private float <launch>5__4; // 0x3C
	private float <end>5__5; // 0x40
	private bool <airborne>5__6; // 0x44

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
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		System_String_o *line;
		MethodInfo *method_00;
		System_Collections_IEnumerator_o *pSVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar5;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *in_x3;
		int iVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Dev_LocomotionSelfTest_o *__this_00;
		UnityEngine_Rigidbody_o *pUVar8;
		undefined4 uVar9;
		float fVar10;
		undefined4 uVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o targetLocal;
		UnityEngine_Vector3_o UVar21;
		float fStack_80;
		float fStack_7c;
		float fStack_78;
		int iStack_74;

		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar3 = Wardraft_Dev_LocomotionSelfTest.PlantRightHand(__this_00,method);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x02a47d84;
		case 1:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.player == null)) goto code_r0x02a47d84;
			pUVar8 =  UnityEngine_Component.GetComponent<object>(__this_00.player, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			this._rb_5__2 = pUVar8;
			func_0x026009b8();
			if (__this_00.body == null) goto code_r0x02a47d84;
			UVar21 = UnityEngine_Transform.get_position(__this_00.body);
			(this._start_5__3).x = UVar21.x;
			(this._start_5__3).y = UVar21.y;
			(this._start_5__3).z = UVar21.z;
			if (__this_00.right == null) goto code_r0x02a47d84;
			UVar21 = UnityEngine_Transform.get_localPosition(__this_00.right);
			pMVar5 = extraout_x1_00;
			uVar4 = NEON_fmov(0x3e800000,4);
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar13 = (pUVar7.downVector).x;
			uVar14 = (pUVar7.downVector).y;
			fVar15 = (pUVar7.downVector).z;
			fVar18 = (float)((ulong)uVar4 >> 0x20);
			if (cRam0000000005e09255 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09255 = '\x01';
				pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
				pMVar5 = extraout_x1_02;
			}
			uVar9 = (pUVar7.backVector).x;
			uVar11 = (pUVar7.backVector).y;
			targetLocal.x = UVar21.x + (float)uVar13 * (float)uVar4 + (float)uVar9 * (float)uVar4;
			targetLocal.z = UVar21.z + fVar15 * 0.25 + (pUVar7.backVector).z * 0.25;
			targetLocal.y = UVar21.y + (float)uVar14 * fVar18 + (float)uVar11 * fVar18;
			pSVar3 = Wardraft_Dev_LocomotionSelfTest.MoveRight(__this_00,targetLocal,0.1,pMVar5);
			this.__2__current = pSVar3;
			func_0x026009b8(&this.__2__current,pSVar3);
			iVar6 = 2;
			goto code_r0x02a47d48;
		case 2:
			this.__1__state = -1;
			if (this._rb_5__2 == null) goto code_r0x02a47d84;
			UVar21 = UnityEngine_Rigidbody.get_velocity(this._rb_5__2);
			pMVar5 = extraout_x1_03;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar5 = extraout_x1_05;
			}
			this._launch_5__4 = SQRT(UVar21.z * UVar21.z + UVar21.x * UVar21.x + UVar21.y * UVar21.y);
			if (__this_00 == null) goto code_r0x02a47d84;
			Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00,pMVar5);
			fVar15 = UnityEngine_Time.get_time();
			this._airborne_5__6 = false;
			this._end_5__5 = fVar15 + 3.0;
			fVar15 = 0.0;
			goto code_r0x02a47ae0;
		case 4:
			this.__1__state = -1;
			return false;
		}
		this.__1__state = -1;
		if ((__this_00 == null) || (__this_00.body == null)) goto code_r0x02a47d84;
		UVar21 = UnityEngine_Transform.get_position(__this_00.body);
		if ((this._start_5__3).y + 0.05 < UVar21.y) {
			this._airborne_5__6 = true;
		}
		if (__this_00.body == null) goto code_r0x02a47d84;
		UVar21 = UnityEngine_Transform.get_position(__this_00.body);
		fVar16 = (this._start_5__3).x;
		fVar18 = (this._start_5__3).y;
		fVar15 = (this._start_5__3).z;
		pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar17 = (pUVar7.upVector).x;
		fVar20 = (pUVar7.upVector).y;
		fVar19 = (pUVar7.upVector).z;
		fVar16 = UVar21.x - fVar16;
		fVar10 = fVar19 * fVar19 + fVar17 * fVar17 + fVar20 * fVar20;
		fVar18 = UVar21.y - fVar18;
		fVar15 = UVar21.z - fVar15;
		if (UnityEngine_Mathf.Epsilon <= fVar10) {
			fVar12 = fVar15 * fVar19 + fVar16 * fVar17 + fVar18 * fVar20;
			fVar16 = fVar16 - (fVar17 * fVar12) / fVar10;
			fVar18 = fVar18 - (fVar20 * fVar12) / fVar10;
			fVar15 = fVar15 - (fVar19 * fVar12) / fVar10;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar15 = SQRT(fVar16 * fVar16 + fVar18 * fVar18 + fVar15 * fVar15);
		if (this._airborne_5__6 == false) {
		code_r0x02a47ae0:
			fVar18 = UnityEngine_Time.get_time();
			if (fVar18 < this._end_5__5) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar6 = 3;
				goto code_r0x02a47d48;
			}
		}
		else {
			if (__this_00.body == null) goto code_r0x02a47d84;
			UVar21 = UnityEngine_Transform.get_position(__this_00.body);
			if ((this._start_5__3).y + 0.02 < UVar21.y) goto code_r0x02a47ae0;
			if (this._rb_5__2 == null) goto code_r0x02a47d84;
			UVar21 = UnityEngine_Rigidbody.get_velocity(this._rb_5__2);
			if (0.0 < UVar21.y) goto code_r0x02a47ae0;
		}
		fVar18 = UnityEngine_Time.get_smoothDeltaTime();
		args = func_0x02600adc(object___TypeInfo,4);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo);
		}
		iStack_74 = UnityEngine_Application.get_targetFrameRate();
		pIVar1 = func_0x02600b74(int_TypeInfo,&iStack_74);
		if (args == null) {
		code_r0x02a47d84:
			ThrowNullReferenceException();
		}
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		code_r0x02a47d8c:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar1;
			func_0x026009b8(args.m_Items,pIVar1);
			fStack_78 = 1.0 / fVar18;
			pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_78);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto code_r0x02a47d8c;
			if (1 < (uint)args.Length) {
				args[1] = pIVar1;
				func_0x026009b8(args.m_Items + 1,pIVar1);
				fStack_7c = this._launch_5__4;
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_7c);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto code_r0x02a47d8c;
				if (2 < (uint)args.Length) {
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					fStack_80 = fVar15 * 100.0;
					pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_80);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto code_r0x02a47d8c;
					if (3 < (uint)args.Length) {
						args[3] = pIVar1;
						func_0x026009b8(args.m_Items + 3,pIVar1);
						line = System_String.Format("5b. Fling @{0} Hz (~{1:F0} fps): launch speed {2:F2} m/s, flew {3:F0} cm",args);
						Wardraft_Dev_LocomotionSelfTest.Check(__this_00,0.1 < fVar15,line,in_x3);
						pUVar8 = this._rb_5__2;
						if (pUVar8 != null) {
							UnityEngine_Rigidbody.set_velocity(pUVar8,UnityEngine_Vector3.zeroVector);
							pSVar3 = Wardraft_Dev_LocomotionSelfTest.Wait(1.0,method_00);
							this.__2__current = pSVar3;
							func_0x026009b8(&this.__2__current,pSVar3);
							iVar6 = 4;
		code_r0x02a47d48:
							this.__1__state = iVar6;
							return true;
						}
						goto code_r0x02a47d84;
					}
				}
			}
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<Fling>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<Jump>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1225
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int hz; // 0x20
	public LocomotionSelfTest <>4__this; // 0x28
	private Rigidbody <rb>5__2; // 0x30
	private float <y0>5__3; // 0x38
	private float <launch>5__4; // 0x3C
	private float <apex>5__5; // 0x40
	private float <end>5__6; // 0x44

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
		UnityEngine_Rigidbody_o *pUVar1;
		System_Object_array *args;
		Il2CppObject *pIVar2;
		long lVar3;
		System_String_o *line;
		MethodInfo *method_00;
		System_Collections_IEnumerator_o *pSVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x3;
		int iVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Dev_LocomotionSelfTest_o *__this_00;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o targetLocal;
		UnityEngine_Vector3_o UVar11;
		float fStack_58;
		float fStack_54;
		float fStack_48;
		int iStack_44;

		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			iVar6 = this.hz;
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			UnityEngine_Application.set_targetFrameRate(iVar6);
			if (__this_00 != null) {
				pSVar4 = Wardraft_Dev_LocomotionSelfTest.PlantRightHand(__this_00,method_01);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x02a482e8;
		case 1:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.player == null)) goto code_r0x02a482e8;
			pUVar1 =  UnityEngine_Component.GetComponent<object>(__this_00.player, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			this._rb_5__2 = pUVar1;
			func_0x026009b8();
			if (__this_00.body == null) goto code_r0x02a482e8;
			UVar11 = UnityEngine_Transform.get_position(__this_00.body);
			this._y0_5__3 = UVar11.y;
			if (__this_00.right == null) goto code_r0x02a482e8;
			UVar11 = UnityEngine_Transform.get_localPosition(__this_00.right);
			method_02 = extraout_x1_00;
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			targetLocal.x = UVar11.x + (pUVar7.downVector).x * 0.25;
			targetLocal.y = UVar11.y + (pUVar7.downVector).y * 0.25;
			targetLocal.z = UVar11.z + (pUVar7.downVector).z * 0.25;
			pSVar4 = Wardraft_Dev_LocomotionSelfTest.MoveRight(__this_00,targetLocal,0.1,method_02);
			this.__2__current = pSVar4;
			func_0x026009b8(&this.__2__current,pSVar4);
			iVar6 = 2;
			goto code_r0x02a482c4;
		case 2:
			this.__1__state = -1;
			if (this._rb_5__2 == null) goto code_r0x02a482e8;
			UVar11 = UnityEngine_Rigidbody.get_velocity(this._rb_5__2);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._launch_5__4 = SQRT(UVar11.z * UVar11.z + UVar11.x * UVar11.x + UVar11.y * UVar11.y);
			if ((__this_00 == null) || (__this_00.body == null)) goto code_r0x02a482e8;
			UVar11 = UnityEngine_Transform.get_position(__this_00.body);
			this._apex_5__5 = UVar11.y;
			fVar8 = UnityEngine_Time.get_time();
			this._end_5__6 = fVar8 + 1.5;
			break;
		case 3:
			this.__1__state = -1;
			break;
		case 4:
			this.__1__state = -1;
			return false;
		}
		fVar8 = UnityEngine_Time.get_time();
		if (this._end_5__6 <= fVar8) {
			fVar8 = UnityEngine_Time.get_smoothDeltaTime();
			fVar9 = this._apex_5__5;
			fVar10 = this._y0_5__3;
			args = func_0x02600adc(object___TypeInfo,4);
			iStack_44 = this.hz;
			pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_44);
			if (args != null) {
				if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		code_r0x02a482f0:
					uVar5 = func_0x02600cac();
					FUN_02600b5c(uVar5,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar2;
					func_0x026009b8(args.m_Items,pIVar2);
					fStack_48 = 1.0 / fVar8;
					pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_48);
					if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto code_r0x02a482f0;
					if (1 < (uint)args.Length) {
						args[1] = pIVar2;
						func_0x026009b8(args.m_Items + 1,pIVar2);
						fStack_54 = this._launch_5__4;
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_54);
						if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto code_r0x02a482f0;
						if (2 < (uint)args.Length) {
							args[2] = pIVar2;
							func_0x026009b8(args.m_Items + 2,pIVar2);
							fStack_58 = (this._apex_5__5 - this._y0_5__3) * 100.0;
							pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_58);
							if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto code_r0x02a482f0;
							if (3 < (uint)args.Length) {
								args[3] = pIVar2;
								func_0x026009b8(args.m_Items + 3,pIVar2);
								line = System_String.Format("5. Jump @{0} Hz (~{1:F0} fps): launch speed {2:F2} m/s, peak {3:F0} cm above start",args);
								if (__this_00 != null) {
									Wardraft_Dev_LocomotionSelfTest.Check(__this_00,0.1 < fVar9 - fVar10,line,in_x3);
									Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00,method_03);
									pSVar4 = Wardraft_Dev_LocomotionSelfTest.Wait(1.0,method_00);
									this.__2__current = pSVar4;
									func_0x026009b8(&this.__2__current,pSVar4);
									iVar6 = 4;
									goto code_r0x02a482c4;
								}
								goto code_r0x02a482e8;
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		else if ((__this_00 != null) && (__this_00.body != null)) {
			fVar8 = this._apex_5__5;
			UVar11 = UnityEngine_Transform.get_position(__this_00.body);
			fVar9 = UVar11.y;
			this.__2__current = 0x0;
			if (fVar8 <= fVar9) {
				fVar8 = fVar9;
			}
			this._apex_5__5 = fVar8;
			func_0x026009b8(fVar8,fVar9,UVar11.z,&this.__2__current,0);
			iVar6 = 3;
		code_r0x02a482c4:
			this.__1__state = iVar6;
			return true;
		}
		code_r0x02a482e8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<Jump>d__37_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<MoveRight>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1226
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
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
		Wardraft_Dev_LocomotionSelfTest_o *pWVar1;
		float fVar2;
		float fVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		UnityEngine_Vector3_o UVar8;

		pWVar1 = this.__4__this;
		if (this.__1__state == 1) {
			fVar3 = this._t_5__3;
			this.__1__state = -1;
			if (1.0 <= fVar3) {
				return false;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pWVar1 == null) || (pWVar1.right == null)) goto LAB_02a4844c;
			UVar8 = UnityEngine_Transform.get_localPosition(pWVar1.right);
			fVar3 = 0.0;
			(this._start_5__2).x = UVar8.x;
			(this._start_5__2).y = UVar8.y;
			(this._start_5__2).z = UVar8.z;
			this._t_5__3 = 0.0;
		}
		fVar2 = UnityEngine_Time.get_deltaTime();
		fVar3 = fVar3 + fVar2 / this.seconds;
		if (1.0 < fVar3) {
			fVar3 = 1.0;
		}
		this._t_5__3 = fVar3;
		if ((pWVar1 != null) && (pWVar1.right != null)) {
			uVar4 = (this._start_5__2).x;
			uVar5 = (this._start_5__2).y;
			fVar2 = (this._start_5__2).z;
			uVar6 = (this.targetLocal).x;
			uVar7 = (this.targetLocal).y;
			if (fVar3 <= 0.0) {
				fVar3 = 0.0;
			}
			UVar8.x = (float)uVar4 + ((float)uVar6 - (float)uVar4) * fVar3;
			UVar8.z = fVar2 + fVar3 * ((this.targetLocal).z - fVar2);
			UVar8.y = (float)uVar5 + ((float)uVar7 - (float)uVar5) * fVar3;
			UnityEngine_Transform.set_localPosition(pWVar1.right,UVar8);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		LAB_02a4844c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<MoveRight>d__33_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<PlantRightHand>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1227
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	private bool <wasFree>5__2; // 0x28
	private int <it>5__3; // 0x2C
	private int <i>5__4; // 0x30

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
		bool bVar2;
		int iVar3;
		MethodInfo *method_00;
		UnityEngine_Collider_array *pUVar4;
		System_Text_StringBuilder_o *__this_00;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *pSVar6;
		UnityEngine_GameObject_o *__this_01;
		System_Object_array *args;
		Il2CppObject *pIVar7;
		long lVar8;
		System_Collections_IEnumerator_o *pSVar9;
		undefined8 uVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		GorillaLocomotion_Player_o *pGVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		Wardraft_Dev_LocomotionSelfTest_o *__this_02;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Object_o *__this_03;
		uint uVar14;
		undefined4 uVar15;
		undefined8 uVar16;
		undefined4 uVar17;
		float fVar18;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o targetLocal;
		UnityEngine_Vector3_o value_00;
		undefined1 auVar20 [16];
		float fStack_84;
		undefined1 auStack_58 [4];
		int iStack_54;

		auVar20._8_8_ = method;
		auVar20._0_8_ = this;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (__this_02 != null) {
				Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_02,auVar20._8_8_);
				pSVar9 = Wardraft_Dev_LocomotionSelfTest.Wait(0.6,method_00);
				this.__2__current = pSVar9;
				func_0x026009b8(&this.__2__current,pSVar9);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x02a48b50;
		case 1:
			this.__1__state = -1;
			this._i_5__4 = 0;
		code_r0x02a485e4:
			if ((__this_02 == null) || (__this_02.player == null)) goto code_r0x02a48b50;
			if (__this_02.player.wasRightHandTouching != false) {
				pUVar13 = __this_02.right;
				if (pUVar13 == null) goto code_r0x02a48b50;
				UVar19 = UnityEngine_Transform.get_localPosition(pUVar13);
				value.x = UVar19.x + -0.01;
				value.y = UVar19.y + 0.004;
				value.z = UVar19.z + -0.006;
				UnityEngine_Transform.set_localPosition(pUVar13,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar3 = 2;
				goto code_r0x02a48b20;
			}
			break;
		case 2:
			this.__1__state = -1;
			iVar3 = this._i_5__4 + 1;
			this._i_5__4 = iVar3;
			if (iVar3 < 0x3c) goto code_r0x02a485e4;
			if (__this_02 == null) goto code_r0x02a48b50;
			break;
		case 3:
			iVar3 = this._it_5__3 + 1;
			this.__1__state = -1;
			this._it_5__3 = iVar3;
			if (iVar3 < 400) goto code_r0x02a4869c;
			if (__this_02 == null) goto code_r0x02a48b50;
			goto code_r0x02a486b8;
		case 4:
			this.__1__state = -1;
			pSVar9 = Wardraft_Dev_LocomotionSelfTest.Wait(0.3,auVar20._0_8_);
			this.__2__current = pSVar9;
			func_0x026009b8();
			this.__1__state = 5;
			return true;
		case 5:
			this.__1__state = -1;
			return false;
		}
		if (__this_02.player == null) goto code_r0x02a48b50;
		bVar2 = __this_02.player.wasRightHandTouching;
		this._it_5__3 = 0;
		this._wasFree_5__2 = (bool)(bVar2 ^ 1);
		code_r0x02a4869c:
		if (this._wasFree_5__2 == false) {
			if (__this_02 == null) goto code_r0x02a48b50;
		}
		else {
			if ((__this_02 == null) || (__this_02.player == null)) goto code_r0x02a48b50;
			if (__this_02.player.wasRightHandTouching != false) {
		code_r0x02a486b8:
				pGVar11 = __this_02.player;
				if (pGVar11 != null) {
					UVar19 = pGVar11.lastRightHandPosition;
					fVar18 = pGVar11.minimumRaycastDistance;
					iVar3 = UnityEngine_LayerMask.get_value(&pGVar11.locomotionEnabledLayers);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					uVar16 = 0;
					uVar10 = 0;
					pUVar4 = UnityEngine_Physics.OverlapSphere(UVar19,fVar18 + 0.02,iVar3,1);
					__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
					System_Text_StringBuilder.ctor(__this_00);
					uVar17 = (undefined4)((ulong)uVar16 >> 0x20);
					uVar15 = (undefined4)((ulong)uVar10 >> 0x20);
					if (pUVar4 == null) goto code_r0x02a48b50;
					uVar1 = (uint)pUVar4.Length;
					if (0 < (int)uVar1) {
						uVar14 = 0;
						do {
							if (uVar1 <= uVar14) goto code_r0x02a48b54;
							__this_03 = pUVar4[(int)uVar14];
							if (((__this_03 == null) || (pSVar5 = UnityEngine_Object.get_name(__this_03), __this_00 == null)) || (pSVar6 = System_Text_StringBuilder.Append(__this_00,pSVar5), pSVar6 == null)) goto code_r0x02a48b50;
							pSVar6 = System_Text_StringBuilder.Append(pSVar6,"(L");
							__this_01 = UnityEngine_Component.get_gameObject(__this_03);
							if (((__this_01 == null) || (iVar3 = UnityEngine_GameObject.get_layer(__this_01), pSVar6 == null)) || (pSVar6 = System_Text_StringBuilder.Append(pSVar6,iVar3), pSVar6 == null)) goto code_r0x02a48b50;
							System_Text_StringBuilder.Append(pSVar6,") ");
							uVar17 = (undefined4)((ulong)uVar16 >> 0x20);
							uVar15 = (undefined4)((ulong)uVar10 >> 0x20);
							uVar1 = (uint)pUVar4.Length;
							uVar14 = uVar14 + 1;
						} while ((int)uVar14 < (int)uVar1);
					}
					pSVar6 = __this_02.log;
					args = func_0x02600adc(object___TypeInfo,4);
					iStack_54 = this._it_5__3;
					pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_54);
					if (args == null) goto code_r0x02a48b50;
					if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x02a48b58;
					if ((int)args.Length == 0) goto code_r0x02a48b54;
					args[0] = pIVar7;
					func_0x026009b8(args.m_Items,pIVar7);
					if (__this_02.player == null) goto code_r0x02a48b50;
					auStack_58[0] = __this_02.player.wasRightHandTouching;
					pIVar7 = func_0x02600b74(bool_TypeInfo,auStack_58);
					if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x02a48b58;
					if ((uint)args.Length < 2) goto code_r0x02a48b54;
					args[1] = pIVar7;
					func_0x026009b8(args.m_Items + 1,pIVar7);
					if (__this_02.right == null) goto code_r0x02a48b50;
					UVar19 = UnityEngine_Transform.get_position(__this_02.right);
					fStack_84 = UVar19.y - __this_02.floorY;
					pIVar7 =  func_0x02600b74(fStack_84,CONCAT44(uVar15,UVar19.y),CONCAT44(uVar17,UVar19.z), float_TypeInfo,&fStack_84);
					if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) {
		code_r0x02a48b58:
						uVar10 = func_0x02600cac();
						FUN_02600b5c(uVar10,0);
					}
					if ((uint)args.Length < 3) {
		code_r0x02a48b54:
						ThrowIndexOutOfRangeException();
					}
					args[2] = pIVar7;
					func_0x026009b8(args.m_Items + 2,pIVar7);
					if ((__this_00 != null) && (lVar8 = func_0x02600b70(__this_00,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto code_r0x02a48b58;
					if ((uint)args.Length < 4) goto code_r0x02a48b54;
					args[3] = __this_00;
					func_0x026009b8(args.m_Items + 3,__this_00);
					pSVar5 = System_String.Format("plant: {0} steps, touching={1}, hand y {2:F2}, near: {3}",args);
					if (pSVar6 == null) goto code_r0x02a48b50;
					System_Text_StringBuilder.AppendLine(pSVar6,pSVar5);
					if (__this_02.right == null) goto code_r0x02a48b50;
					UVar19 = UnityEngine_Transform.get_localPosition(__this_02.right);
					method_01 = extraout_x1;
					pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
					targetLocal.x = UVar19.x + (pUVar12.downVector).x * 0.01;
					targetLocal.y = UVar19.y + (pUVar12.downVector).y * 0.01;
					targetLocal.z = UVar19.z + (pUVar12.downVector).z * 0.01;
					pSVar9 = Wardraft_Dev_LocomotionSelfTest.MoveRight(__this_02,targetLocal,0.1,method_01);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar3 = 4;
					goto code_r0x02a48b20;
				}
				goto code_r0x02a48b50;
			}
		}
		if (__this_02.player != null) {
			if (__this_02.player.wasRightHandTouching == false) {
				this._wasFree_5__2 = true;
			}
			pUVar13 = __this_02.right;
			if (pUVar13 != null) {
				UVar19 = UnityEngine_Transform.get_localPosition(pUVar13);
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				value_00.x = UVar19.x + (pUVar12.downVector).x * 0.004;
				value_00.y = UVar19.y + (pUVar12.downVector).y * 0.004;
				value_00.z = UVar19.z + (pUVar12.downVector).z * 0.004;
				UnityEngine_Transform.set_localPosition(pUVar13,value_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar3 = 3;
		code_r0x02a48b20:
				this.__1__state = iVar3;
				return true;
			}
		}
		code_r0x02a48b50:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<PlantRightHand>d__34_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<Run>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1228
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	private LocomotionSelfTest.<>c__DisplayClass24_0 <>8__1; // 0x28
	private int <oldTarget>5__2; // 0x30
	private int <oldVsync>5__3; // 0x34
	private float <wl>5__4; // 0x38
	private HandGrabber <grabber>5__5; // 0x40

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
		Il2CppType *pIVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Behaviour_array *pUVar6;
		UnityEngine_Behaviour_o *pUVar7;
		Il2CppObject *pIVar8;
		Il2CppObject *arg2;
		UnityEngine_Rigidbody_o *__this_01;
		System_Object_array *pSVar9;
		long lVar10;
		System_String_o *pSVar11;
		System_Action_float__o *pSVar12;
		System_String_o *pSVar13;
		Il2CppObject *pIVar14;
		System_Type_o *pSVar15;
		System_Reflection_PropertyInfo_o *pSVar16;
		System_Collections_IEnumerator_o *pSVar17;
		System_Func_bool__o **ppSVar18;
		UnityEngine_GameObject_o *pUVar19;
		MethodInfo *method_00;
		undefined8 uVar20;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_06;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar21;
		UnityEngine_Vector3_StaticFields *pUVar22;
		ulong uVar23;
		Wardraft_Dev_LocomotionSelfTest_o *__this_02;
		GorillaLocomotion_Player_o **ppGVar24;
		System_Text_StringBuilder_o *pSVar25;
		Wardraft_Interaction_HandGrabber_o **ppWVar26;
		UnityEngine_Transform_o **ppUVar27;
		Wardraft_Dev_LocomotionSelfTest___c__DisplayClass24_0_o *pWVar28;
		Wardraft_Interaction_Grabbable_o *pWVar29;
		UnityEngine_Transform_o **ppUVar30;
		Wardraft_Interaction_HandGrabber_o *pWVar31;
		System_Func_bool__o *__this_03;
		UnityEngine_GameObject_o **ppUVar32;
		UnityEngine_Object_o *pUVar33;
		Wardraft_Dev_LocomotionSelfTest___c_o *object;
		UnityEngine_Transform_o **ppUVar34;
		UnityEngine_Behaviour_array **ppUVar35;
		ulong uVar36;
		float fVar37;
		float fVar38;
		undefined8 in_d1;
		undefined4 uVar39;
		undefined8 in_d2;
		undefined4 uVar41;
		undefined8 uVar40;
		float fVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		undefined1 auStack_ec [4];
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		undefined1 auStack_dc [4];
		undefined1 auStack_d8 [4];
		undefined1 auStack_d4 [4];
		undefined1 auStack_d0 [4];
		undefined1 auStack_cc [4];
		float fStack_c8;
		float fStack_c4;
		UnityEngine_RaycastHit_o UStack_c0;
		float fStack_58;
		float fStack_54;

		uVar41 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar39 = (undefined4)((ulong)in_d1 >> 0x20);
		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Collider = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		if (0x11 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar28 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<>c__DisplayClass24_0_TypeInfo,method);
			System_Object.ctor(pWVar28);
			this.__8__1 = pWVar28;
			func_0x026009b8(&this.__8__1,pWVar28);
			if (__this_02 == null) break;
			__this_02._Failures_k__BackingField = 0;
			__this_02._Running_k__BackingField = true;
			pSVar25 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar25,"[LocomotionSelfTest]\n");
			__this_02.log = pSVar25;
			func_0x026009b8(&__this_02.log,pSVar25);
			fVar42 = UnityEngine_Time.get_realtimeSinceStartup();
			this._wl_5__4 = fVar42 + 40.0;
			goto code_r0x02a48ef8;
		case 1:
			this.__1__state = -1;
		code_r0x02a48ef8:
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Loading_PlayerReady.get_Frozen();
			if ((bVar3) && (fVar42 = UnityEngine_Time.get_realtimeSinceStartup(), fVar42 < this._wl_5__4)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,3.0);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar4 = 2;
		code_r0x02a4a59c:
			this.__1__state = iVar4;
			return true;
		case 2:
			this.__1__state = -1;
			if (__this_02 == null) break;
			ppGVar24 = &__this_02.player;
			*ppGVar24 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar24);
			if (*ppGVar24 == null) break;
			pUVar5 = UnityEngine_Component.get_transform(*ppGVar24);
			ppUVar27 = &__this_02.body;
			*ppUVar27 = pUVar5;
			func_0x026009b8(ppUVar27,pUVar5);
			if ((__this_02.player == null) || (__this_00 = __this_02.player.headCollider, __this_00 == null)) break;
			pUVar5 = UnityEngine_Component.get_transform(__this_00);
			ppUVar30 = &__this_02.head;
			*ppUVar30 = pUVar5;
			func_0x026009b8(ppUVar30,pUVar5);
			if (__this_02.player == null) break;
			__this_02.left = __this_02.player.leftHandTransform;
			func_0x026009b8(&__this_02.left);
			if (__this_02.player == null) break;
			ppUVar34 = &__this_02.right;
			*ppUVar34 = __this_02.player.rightHandTransform;
			func_0x026009b8(ppUVar34);
			pUVar6 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
			if ((__this_02.left == null) || (pUVar7 = FUN_05461088(__this_02.left,"XRController",0), pUVar6 == null)) break;
			if (pUVar7 == null) {
		code_r0x02a49100:
				pUVar7 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar7.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar10 = func_0x02600b70(pUVar7,(((pUVar6.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
				if ((byte)pUVar7.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02a49100;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar7 = 0x0;
				}
			}
			if ((int)pUVar6.Length == 0) goto code_r0x02a4a5d4;
			pUVar6[0] = pUVar7;
			func_0x026009b8();
			if (*ppUVar34 == null) break;
			pUVar7 = FUN_05461088(*ppUVar34,"XRController",0);
			if (pUVar7 == null) {
		code_r0x02a4a0d8:
				pUVar7 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar7.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar10 = func_0x02600b70(pUVar7,(((pUVar6.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
				if ((byte)pUVar7.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02a4a0d8;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar7 = 0x0;
				}
			}
			if ((uint)pUVar6.Length < 2) goto code_r0x02a4a5d4;
			pUVar6[1] = pUVar7;
			func_0x026009b8();
			if (*ppUVar30 == null) break;
			pUVar7 = FUN_05461088(*ppUVar30,"TrackedPoseDriver",0);
			if (pUVar7 == null) {
		code_r0x02a4a188:
				pUVar7 = 0x0;
			}
			else {
				if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar7.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar10 = func_0x02600b70(pUVar7,(((pUVar6.obj).klass)._1).element_class), lVar10 == 0))
				{
		code_r0x02a4a5d8:
					uVar20 = func_0x02600cac();
					FUN_02600b5c(uVar20,0);
				}
				if ((byte)pUVar7.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x02a4a188;
				if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar7.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
					pUVar7 = 0x0;
				}
			}
			if ((uint)pUVar6.Length < 3) {
		code_r0x02a4a5d4:
				ThrowIndexOutOfRangeException();
			}
			pUVar6[2] = pUVar7;
			func_0x026009b8();
			ppUVar35 = &__this_02.tracking;
			*ppUVar35 = pUVar6;
			func_0x026009b8(ppUVar35,pUVar6);
			pUVar6 = *ppUVar35;
			if (pUVar6 == null) break;
			if (0 < (int)pUVar6.Length) {
				uVar36 = 0;
				uVar23 = pUVar6.Length & 0xffffffff;
				do {
					if (uVar23 <= uVar36) goto code_r0x02a4a5d4;
					pUVar33 = pUVar6[uVar36];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar33,null);
					if (bVar3) {
						if (pUVar33 == null) goto code_r0x02a4a5d0;
						UnityEngine_Behaviour.set_enabled(pUVar33,false);
					}
					uVar1 = (uint)pUVar6.Length;
					uVar23 = (ulong)uVar1;
					uVar36 = uVar36 + 1;
				} while ((long)uVar36 < (long)(int)uVar1);
			}
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = UnityEngine_Application.get_targetFrameRate();
			this._oldTarget_5__2 = iVar4;
			iVar4 = UnityEngine_QualitySettings.get_vSyncCount();
			this._oldVsync_5__3 = iVar4;
			UnityEngine_QualitySettings.set_vSyncCount(0);
			UnityEngine_Application.set_targetFrameRate(__this_02.baseFrameRate);
			pUVar5 = __this_02.head;
			if (pUVar5 == null) break;
			UnityEngine_Transform.set_localPosition(pUVar5,UnityEngine_Vector3.zeroVector);
			pUVar5 = *ppUVar30;
			if (pUVar5 == null) break;
			UnityEngine_Transform.set_localRotation(pUVar5,UnityEngine_Quaternion.identityQuaternion);
			__this_02.prevSuppress = Wardraft_Maps_MapBoundsGuard.ModeSuppressed;
			func_0x026009b8();
			if ((Wardraft_Dev_LocomotionSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_03 = Wardraft_Dev_LocomotionSelfTest_<>c.__9__24_0;
			if (__this_03 == null) {
				if ((Wardraft_Dev_LocomotionSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Dev_LocomotionSelfTest_<>c.__9;
				__this_03 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(__this_03,object, (longlong)Method_Wardraft_Dev_LocomotionSelfTest_<>c_<Run>b__24_0__, 0x0);
				ppSVar18 = &Wardraft_Dev_LocomotionSelfTest_<>c.__9__24_0;
				*ppSVar18 = __this_03;
				func_0x026009b8(ppSVar18,__this_03);
			}
			Wardraft_Maps_MapBoundsGuard.ModeSuppressed = __this_03;
			func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields,__this_03);
			pUVar19 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar32 = &__this_02.testFloor;
			*ppUVar32 = pUVar19;
			func_0x026009b8(ppUVar32);
			if (*ppUVar32 == null) break;
			UnityEngine_Object.set_name(*ppUVar32,"LocomotionTestFloor");
			if ((*ppUVar32 == null) || (pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar32), pUVar5 == null)) break;
			UVar43.z = 3000.0;
			UVar43.x = 3000.0;
			UVar43.y = 498.0;
			UnityEngine_Transform.set_position(pUVar5,UVar43);
			if ((*ppUVar32 == null) || (pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar32), pUVar5 == null)) break;
			value.z = 40.0;
			value.x = 40.0;
			value.y = 4.0;
			UnityEngine_Transform.set_localScale(pUVar5,value);
			if (*ppGVar24 == null) break;
			pUVar33 =  UnityEngine_Component.GetComponent<object>(*ppGVar24,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			if (*ppUVar27 == null) break;
			value_00.z = 3000.0;
			value_00.x = 3000.0;
			value_00.y = 500.6;
			UnityEngine_Transform.set_position(*ppUVar27,value_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar33,null);
			if (bVar3) {
				if ((*ppUVar27 == null) || (UVar43 = UnityEngine_Transform.get_position(*ppUVar27), pUVar33 == null)) break;
				UnityEngine_Rigidbody.set_position(pUVar33,UVar43);
				UnityEngine_Rigidbody.set_velocity(pUVar33, UnityEngine_Vector3.zeroVector);
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			if (*ppGVar24 == null) break;
			GorillaLocomotion_Player.InitializeValues(*ppGVar24);
			Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_02,method_06);
			pSVar17 = Wardraft_Dev_LocomotionSelfTest.Wait(1.0,method_00);
			this.__2__current = pSVar17;
			func_0x026009b8(&this.__2__current,pSVar17);
			iVar4 = 3;
			goto code_r0x02a4a59c;
		case 3:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar25 = __this_02.log;
				fStack_e8 = (float)__this_02.baseFrameRate;
				pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_e8);
				if (__this_02.player != null) {
					iVar4 = __this_02.player.velocityHistorySize;
					if ((Wardraft_Rendering_DisplayRate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fStack_54 = (float)Wardraft_Rendering_DisplayRate.ScaledFrames(iVar4);
					pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_54);
					pSVar13 = System_String.Format("Base frame rate {0} fps, jump velocity window {1} frames",pIVar14,pIVar8);
					if (pSVar25 != null) {
						System_Text_StringBuilder.AppendLine(pSVar25,pSVar13);
						if (__this_02.head != null) {
							UVar43 = UnityEngine_Transform.get_position(__this_02.head);
							if (__this_02.player != null) {
								UVar44 = UnityEngine_Vector3.downVector;
								iVar4 = UnityEngine_LayerMask.get_value(&__this_02.player.locomotionEnabledLayers);
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Physics_TypeInfo);
								}
								pMVar21 = 0x0;
								bVar3 = UnityEngine_Physics.Raycast(UVar43,UVar44,&UStack_c0,5.0,iVar4,1);
								if (bVar3) {
									UVar43 = UnityEngine_RaycastHit.get_point(&UStack_c0);
									__this_02.floorY = UVar43.y;
									if (__this_02.head != null) {
										pSVar25 = __this_02.log;
										UVar43 = UnityEngine_Transform.get_position(__this_02.head);
										uVar40 = CONCAT44(uVar41,UVar43.z);
										uVar20 = CONCAT44(uVar39,UVar43.y);
										fStack_e8 = UVar43.y - __this_02.floorY;
										pIVar14 =  func_0x02600b74(fStack_e8,uVar20,uVar40,float_TypeInfo,&fStack_e8);
										uVar41 = (undefined4)((ulong)uVar40 >> 0x20);
										uVar39 = (undefined4)((ulong)uVar20 >> 0x20);
										if (__this_02.player != null) {
											fStack_54 = __this_02.player.minimumRaycastDistance;
											pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_54);
											pSVar13 = System_String.Format("Head {0:F2} m above the floor. Hand radius {1:F3}, ",pIVar14,pIVar8);
											fStack_58 = (float)FUN_05469d00(0);
											pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_58);
											fStack_c4 = UnityEngine_Time.get_fixedDeltaTime();
											pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_c4);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Physics_TypeInfo);
											}
											UVar43 = UnityEngine_Physics.get_gravity();
											uVar20 = CONCAT44(uVar41,UVar43.z);
											fStack_c8 = UVar43.y;
											arg2 =  func_0x02600b74(UVar43.x,CONCAT44(uVar39,fStack_c8),uVar20,float_TypeInfo,&fStack_c8);
											uVar39 = (undefined4)((ulong)uVar20 >> 0x20);
											pSVar11 = System_String.Format("Time.timeScale {0}, fixedDeltaTime {1:F4}, gravity {2:F2}",pIVar14,pIVar8,arg2);
											pSVar13 = System_String.Concat(pSVar13,pSVar11);
											if (pSVar25 != null) {
												System_Text_StringBuilder.AppendLine(pSVar25,pSVar13);
												fVar42 = (float)FUN_05469d00(0);
												uVar41 = 0;
												Wardraft_Dev_LocomotionSelfTest.Check(__this_02,fVar42 == 1.0,"Time.timeScale is exactly 1",arg2);
												UVar43 = UnityEngine_Physics.get_gravity();
												fVar42 = UVar43.y;
												fVar38 = UnityEngine_Mathf.Epsilon * 8.0;
												fVar37 = ABS(fVar42) * 1e-06;
												if (ABS(fVar42) * 1e-06 <= fVar38) {
													fVar37 = fVar38;
												}
												Wardraft_Dev_LocomotionSelfTest.Check(__this_02,ABS(-9.81 - fVar42) < fVar37,"gravity is Unity default -9.81", arg2);
												pSVar17 = Wardraft_Dev_LocomotionSelfTest.PlantRightHand(__this_02,method_01);
												this.__2__current = pSVar17;
												func_0x026009b8(&this.__2__current,pSVar17);
												iVar4 = 5;
												goto code_r0x02a4a59c;
											}
										}
									}
								}
								else if (__this_02.log != null) {
									System_Text_StringBuilder.AppendLine(__this_02.log,"No floor under the player. Abort.");
									__this_02._Failures_k__BackingField = __this_02._Failures_k__BackingField + 1;
									pSVar17 = Wardraft_Dev_LocomotionSelfTest.Finish(__this_02,this._oldTarget_5__2,this._oldVsync_5__3, pMVar21);
									this.__2__current = pSVar17;
									func_0x026009b8(&this.__2__current,pSVar17);
									iVar4 = 4;
									goto code_r0x02a4a59c;
								}
							}
						}
					}
				}
			}
			break;
		default:
			this.__1__state = -1;
			return false;
		case 5:
			this.__1__state = -1;
			if ((__this_02 == null) || (__this_02.player == null)) break;
			__this_01 =  UnityEngine_Component.GetComponent<object>(__this_02.player,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			pSVar25 = __this_02.log;
			pSVar9 = func_0x02600adc(object___TypeInfo,6);
			if (__this_02.player == null) break;
			auStack_cc[0] = UnityEngine_Behaviour.get_enabled(__this_02.player);
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_cc);
			if (pSVar9 == null) break;
			if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
			if ((int)pSVar9.Length == 0) goto code_r0x02a4a5d4;
			pSVar9[0] = pIVar14;
			func_0x026009b8(pSVar9.m_Items,pIVar14);
			if (__this_02.player == null) break;
			auStack_d0[0] = __this_02.player.disableMovement;
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_d0);
			if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
			if ((uint)pSVar9.Length < 2) goto code_r0x02a4a5d4;
			pSVar9[1] = pIVar14;
			func_0x026009b8(pSVar9.m_Items + 1,pIVar14);
			if (__this_01 == null) break;
			auStack_d4[0] = UnityEngine_Rigidbody.get_isKinematic(__this_01);
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_d4);
			if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
			if (2 < (uint)pSVar9.Length) {
				pSVar9[2] = pIVar14;
				func_0x026009b8(pSVar9.m_Items + 2,pIVar14);
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_d8[0] = Wardraft_Loading_LoadingScreen.get_Active();
				pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_d8);
				if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
				if (3 < (uint)pSVar9.Length) {
					pSVar9[3] = pIVar14;
					func_0x026009b8(pSVar9.m_Items + 3,pIVar14);
					fStack_54 = (float)Wardraft_Loading_LoadingScreen.get_WarmPhaseNow();
					pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_54);
					if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
					if (4 < (uint)pSVar9.Length) {
						pSVar9[4] = pIVar14;
						func_0x026009b8(pSVar9.m_Items + 4,pIVar14);
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						auStack_dc[0] = Wardraft_Loading_PlayerReady.get_Frozen();
						pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_dc);
						if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
						if (5 < (uint)pSVar9.Length) {
							pSVar9[5] = pIVar14;
							func_0x026009b8(pSVar9.m_Items + 5,pIVar14);
							pSVar13 = System_String.Format("diag: loco enabled={0} disableMovement={1} kinematic={2} loading={3} warm={4} frozen={5} ",pSVar9);
							pSVar9 = func_0x02600adc(object___TypeInfo,4);
							if (__this_02.right != null) {
								UVar43 = UnityEngine_Transform.get_position(__this_02.right);
								uVar20 = CONCAT44(uVar41,UVar43.z);
								fStack_58 = UVar43.y - __this_02.floorY;
								pIVar14 =  func_0x02600b74(fStack_58,CONCAT44(uVar39,UVar43.y),uVar20,float_TypeInfo, &fStack_58);
								uVar39 = (undefined4)((ulong)uVar20 >> 0x20);
								if (pSVar9 != null) {
									if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
									if ((int)pSVar9.Length == 0) goto code_r0x02a4a5d4;
									pSVar9[0] = pIVar14;
									func_0x026009b8(pSVar9.m_Items,pIVar14);
									if (__this_02.player != null) {
										uVar41 = 0;
										fStack_c4 = (__this_02.player.lastRightHandPosition).y - __this_02.floorY;
										pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
										if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
										if ((uint)pSVar9.Length < 2) goto code_r0x02a4a5d4;
										pSVar9[1] = pIVar14;
										func_0x026009b8(pSVar9.m_Items + 1,pIVar14);
										if (__this_02.head != null) {
											UVar43 = UnityEngine_Transform.get_position(__this_02.head);
											fStack_c8 = UVar43.y - __this_02.floorY;
											pIVar14 =  func_0x02600b74(fStack_c8,CONCAT44(uVar41,UVar43.y), CONCAT44(uVar39,UVar43.z),float_TypeInfo,&fStack_c8);
											if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
											if ((uint)pSVar9.Length < 3) goto code_r0x02a4a5d4;
											pSVar9[2] = pIVar14;
											func_0x026009b8(pSVar9.m_Items + 2,pIVar14);
											if (__this_02.body != null) {
												UVar43 = UnityEngine_Transform.get_position(__this_02.body);
												fStack_e0 = UVar43.z;
												fStack_e4 = UVar43.y;
												fStack_e8 = UVar43.x;
												pIVar14 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_e8);
												if ((pIVar14 != null) && (lVar10 = func_0x02600b70(pIVar14,(((pSVar9.obj).klass)._1).element_class), lVar10 == 0)) goto code_r0x02a4a5d8;
												if ((uint)pSVar9.Length < 4) goto code_r0x02a4a5d4;
												pSVar9[3] = pIVar14;
												func_0x026009b8(pSVar9.m_Items + 3,pIVar14);
												pSVar11 = System_String.Format("hand y {0:F2} m over the floor, sphere y {1:F2}, head y {2:F2}, body {3}",pSVar9);
												pSVar13 = System_String.Concat(pSVar13,pSVar11);
												if (pSVar25 != null) {
													System_Text_StringBuilder.AppendLine(pSVar25,pSVar13);
													if (__this_02.player != null) {
														bVar3 = __this_02.player.wasRightHandTouching;
														auStack_ec[0] = bVar3;
														pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_ec);
														pSVar13 = System_String.Format("1. Hand planted on the floor: touching={0}",pIVar14);
														Wardraft_Dev_LocomotionSelfTest.Check(__this_02,bVar3,pSVar13,in_x3);
														pWVar28 = this.__8__1;
														if (pWVar28 != null) {
															pWVar28.moved = 0.0;
															pSVar12 =  func_0x02600c80(System_Action<float>_TypeInfo);
															pMVar21 = Method_Wardraft_Dev_LocomotionSelfTest_<>c__DisplayClass24_0_<Run>b__1__;
															FUN_0443463c(pSVar12,pWVar28, Method_Wardraft_Dev_LocomotionSelfTest_<>c__DisplayClass24_0_<Run>b__1__,0);
															pSVar17 = Wardraft_Dev_LocomotionSelfTest.Drag(__this_02, (UnityEngine_Vector3_o)ZEXT412(0x3e99999a),0.5, pSVar12,pMVar21);
															this.__2__current = pSVar17;
															func_0x026009b8(&this.__2__current,pSVar17);
															iVar4 = 6;
															goto code_r0x02a4a59c;
														}
													}
												}
											}
										}
									}
								}
							}
							break;
						}
					}
				}
			}
			goto code_r0x02a4a5d4;
		case 6:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				fVar42 = this.__8__1.moved;
				fStack_e8 = fVar42 * 100.0;
				pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_e8);
				pSVar13 = System_String.Format("2. Floor drag 30 cm: body moved {0:F1} cm opposite the hand",pIVar14);
				if (__this_02 != null) {
					Wardraft_Dev_LocomotionSelfTest.Check(__this_02,0.2 < fVar42,pSVar13,in_x3);
					pSVar17 = Wardraft_Dev_LocomotionSelfTest.PlantRightHand(__this_02,method_02);
					this.__2__current = pSVar17;
					func_0x026009b8(&this.__2__current,pSVar17);
					iVar4 = 7;
					goto code_r0x02a4a59c;
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if ((__this_02 == null) || (__this_02.right == null)) break;
			UVar43 = UnityEngine_Transform.get_localPosition(__this_02.right);
			pMVar21 = extraout_x1_00;
			pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar44.x = UVar43.x + (pUVar22.upVector).x * 0.06;
			UVar44.y = UVar43.y + (pUVar22.upVector).y * 0.06;
			UVar44.z = UVar43.z + (pUVar22.upVector).z * 0.06;
			pSVar17 = Wardraft_Dev_LocomotionSelfTest.MoveRight(__this_02,UVar44,0.15,pMVar21);
			this.__2__current = pSVar17;
			func_0x026009b8(&this.__2__current,pSVar17);
			iVar4 = 8;
			goto code_r0x02a4a59c;
		case 8:
			this.__1__state = -1;
			pWVar28 = this.__8__1;
			pSVar12 = func_0x02600c80(System_Action<float>_TypeInfo,method);
			pMVar21 = Method_Wardraft_Dev_LocomotionSelfTest_<>c__DisplayClass24_0_<Run>b__2__;
			FUN_0443463c(pSVar12,pWVar28, Method_Wardraft_Dev_LocomotionSelfTest_<>c__DisplayClass24_0_<Run>b__2__,0);
			if (__this_02 != null) {
				pSVar17 = Wardraft_Dev_LocomotionSelfTest.Drag(__this_02,(UnityEngine_Vector3_o)ZEXT412(0x3e99999a),0.5,pSVar12,pMVar21);
				this.__2__current = pSVar17;
				func_0x026009b8(&this.__2__current,pSVar17);
				iVar4 = 9;
				goto code_r0x02a4a59c;
			}
			break;
		case 9:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				fVar42 = this.__8__1.moved;
				fStack_e8 = fVar42 * 100.0;
				pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_e8);
				pSVar13 = System_String.Format("3. Drag after lifting 6 cm: body moved {0:F1} cm (should be ~0)",pIVar14);
				if (__this_02 != null) {
					Wardraft_Dev_LocomotionSelfTest.Check(__this_02,ABS(fVar42) < 0.03,pSVar13,in_x3);
					pSVar17 = Wardraft_Dev_LocomotionSelfTest.WallClimb(__this_02,method_03);
					this.__2__current = pSVar17;
					func_0x026009b8(&this.__2__current,pSVar17);
					iVar4 = 10;
					goto code_r0x02a4a59c;
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar17 = Wardraft_Dev_LocomotionSelfTest.Jump(__this_02,0x48,in_x2);
				this.__2__current = pSVar17;
				func_0x026009b8(&this.__2__current,pSVar17);
				iVar4 = 0xb;
				goto code_r0x02a4a59c;
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar17 = Wardraft_Dev_LocomotionSelfTest.Jump(__this_02,0x5a,in_x2);
				this.__2__current = pSVar17;
				func_0x026009b8(&this.__2__current,pSVar17);
				iVar4 = 0xc;
				goto code_r0x02a4a59c;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if (__this_02 != null) {
				iVar4 = __this_02.baseFrameRate;
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Application.set_targetFrameRate(iVar4);
				pSVar17 = Wardraft_Dev_LocomotionSelfTest.Fling(__this_02,method_04);
				this.__2__current = pSVar17;
				func_0x026009b8(&this.__2__current,pSVar17);
				iVar4 = 0xd;
				goto code_r0x02a4a59c;
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (__this_02 == null) break;
			pWVar29 = __this_02.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar29,null);
			pMVar21 = extraout_x1_02;
			if (bVar3) {
				if (__this_02.right != null) {
					pWVar31 =  UnityEngine_Component.GetComponent<object>(__this_02.right,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
					ppWVar26 = &this._grabber_5__5;
					*ppWVar26 = pWVar31;
					func_0x026009b8(ppWVar26,pWVar31);
					pIVar2 = Wardraft_Interaction_HandGrabber_var;
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar2);
					if ((pSVar15 != null) && (pSVar16 = System_Type.GetProperty(pSVar15,"Held"), pSVar16 != null)) {
						System_Reflection_PropertyInfo.SetValue(pSVar16,*ppWVar26,__this_02.gun);
						if (__this_02.gun != null) {
							Wardraft_Interaction_Grabbable.BeginInteract(__this_02.gun,this._grabber_5__5);
							pSVar17 = Wardraft_Dev_LocomotionSelfTest.PlantRightHand(__this_02,method_05);
							this.__2__current = pSVar17;
							func_0x026009b8(&this.__2__current,pSVar17);
							iVar4 = 0xe;
							goto code_r0x02a4a59c;
						}
					}
				}
				break;
			}
			goto code_r0x02a49fa0;
		case 0xe:
			this.__1__state = -1;
			pWVar28 = this.__8__1;
			pSVar12 = func_0x02600c80(System_Action<float>_TypeInfo,method);
			pMVar21 = Method_Wardraft_Dev_LocomotionSelfTest_<>c__DisplayClass24_0_<Run>b__3__;
			FUN_0443463c(pSVar12,pWVar28, Method_Wardraft_Dev_LocomotionSelfTest_<>c__DisplayClass24_0_<Run>b__3__,0);
			if (__this_02 != null) {
				pSVar17 = Wardraft_Dev_LocomotionSelfTest.Drag(__this_02,(UnityEngine_Vector3_o)ZEXT412(0x3e99999a),0.5,pSVar12,pMVar21);
				this.__2__current = pSVar17;
				func_0x026009b8(&this.__2__current,pSVar17);
				iVar4 = 0xf;
				goto code_r0x02a4a59c;
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (__this_02 == null)) || (__this_02.gun == null)) break;
			fVar42 = this.__8__1.moved;
			pSVar13 = UnityEngine_Object.get_name(__this_02.gun);
			if (this.__8__1 == null) break;
			fStack_e8 = this.__8__1.moved * 100.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_e8);
			pMVar21 = 0x0;
			pSVar13 = System_String.Format("6. Floor drag while holding {0}: body moved {1:F1} cm",pSVar13,pIVar14);
			Wardraft_Dev_LocomotionSelfTest.Check(__this_02,0.2 < fVar42,pSVar13,pMVar21);
			pWVar29 = __this_02.gun;
			ppWVar26 = &this._grabber_5__5;
			pWVar31 = *ppWVar26;
			if (pWVar29 == null) break;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar29,pWVar31,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pIVar2 = Wardraft_Interaction_HandGrabber_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar2);
			if ((pSVar15 == null) || (pSVar16 = System_Type.GetProperty(pSVar15,"Held"), pSVar16 == null)) break;
			System_Reflection_PropertyInfo.SetValue(pSVar16,*ppWVar26,null);
			*ppWVar26 = 0x0;
			func_0x026009b8(ppWVar26,0);
			pMVar21 = extraout_x1_03;
		code_r0x02a49fa0:
			pSVar17 = Wardraft_Dev_LocomotionSelfTest.FallThroughTests(__this_02,pMVar21);
			this.__2__current = pSVar17;
			func_0x026009b8(&this.__2__current,pSVar17);
			iVar4 = 0x10;
			goto code_r0x02a4a59c;
		case 0x10:
			this.__1__state = -1;
			if (__this_02 != null) {
				pSVar17 = Wardraft_Dev_LocomotionSelfTest.Finish(__this_02,this._oldTarget_5__2,this._oldVsync_5__3,in_x3);
				this.__2__current = pSVar17;
				func_0x026009b8(&this.__2__current,pSVar17);
				iVar4 = 0x11;
				goto code_r0x02a4a59c;
			}
		}
		code_r0x02a4a5d0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<Run>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<Wait>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1229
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<Wait>d__32_System_Collections_IEnumerator_Reset__);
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
private sealed class LocomotionSelfTest.<WallClimb>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1230
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LocomotionSelfTest <>4__this; // 0x20
	private GameObject <wall>5__2; // 0x28
	private float <y0>5__3; // 0x30
	private int <i>5__4; // 0x34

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
		UnityEngine_GameObject_o *pUVar1;
		Il2CppObject *arg0;
		System_String_o *line;
		System_Collections_IEnumerator_o *pSVar2;
		int iVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Dev_LocomotionSelfTest_o *__this_00;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_GameObject_o **ppUVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		float fVar10;
		undefined4 uVar11;
		undefined8 in_d1;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined8 in_d2;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o targetLocal;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o targetLocal_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o rotation;
		float fStack_34;

		uVar14 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar13 = (undefined4)((ulong)in_d1 >> 0x20);
		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pUVar1 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar6 = &this._wall_5__2;
			*ppUVar6 = pUVar1;
			func_0x026009b8(ppUVar6,pUVar1);
			if (*ppUVar6 != null) {
				UnityEngine_Object.set_name(*ppUVar6,"LocomotionTestWall");
				if (((*ppUVar6 != null) && (UnityEngine_GameObject.set_layer(*ppUVar6,0), __this_00 != null)) && (__this_00.body != null)) {
					UVar21 = UnityEngine_Transform.get_forward(__this_00.body);
					fVar17 = UVar21.z;
					fVar16 = UVar21.y;
					fVar15 = UVar21.x;
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar20 = (pUVar4.upVector).x;
					fVar19 = (pUVar4.upVector).y;
					fVar18 = (pUVar4.upVector).z;
					fVar7 = fVar18 * fVar18 + fVar20 * fVar20 + fVar19 * fVar19;
					if (UnityEngine_Mathf.Epsilon <= fVar7) {
						fVar10 = fVar17 * fVar18 + fVar15 * fVar20 + fVar16 * fVar19;
						fVar15 = fVar15 - (fVar20 * fVar10) / fVar7;
						fVar16 = fVar16 - (fVar19 * fVar10) / fVar7;
						fVar17 = fVar17 - (fVar18 * fVar10) / fVar7;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar18 = SQRT(fVar17 * fVar17 + fVar15 * fVar15 + fVar16 * fVar16);
					if (fVar18 <= 1e-05) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar15 = (pUVar4.zeroVector).x;
						fVar16 = (pUVar4.zeroVector).y;
						fVar17 = (pUVar4.zeroVector).z;
					}
					else {
						fVar15 = fVar15 / fVar18;
						fVar16 = fVar16 / fVar18;
						fVar17 = fVar17 / fVar18;
					}
					if (*ppUVar6 != null) {
						pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar6);
						if (__this_00.body != null) {
							UVar21 = UnityEngine_Transform.get_position(__this_00.body);
							pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar19 = (pUVar4.upVector).x;
							fVar20 = (pUVar4.upVector).y;
							fVar18 = (pUVar4.upVector).z;
							forward.y = fVar16;
							forward.x = fVar15;
							forward.z = fVar17;
							rotation = UnityEngine_Quaternion.LookRotation(forward);
							if (pUVar5 != null) {
								position.z = fVar17 * 0.55 + UVar21.z + fVar18 * 0.5;
								position.y = fVar16 * 0.55 + UVar21.y + fVar20 * 0.5;
								position.x = fVar15 * 0.55 + UVar21.x + fVar19 * 0.5;
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,rotation);
								if ((*ppUVar6 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar6), pUVar5 != null)) {
									value_00.z = 0.2;
									value_00.x = 2.0;
									value_00.y = 4.0;
									UnityEngine_Transform.set_localScale(pUVar5,value_00);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									this.__1__state = 1;
									return true;
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_00 == null) break;
			Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00);
			pSVar2 = Wardraft_Dev_LocomotionSelfTest.Wait(0.5);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			iVar3 = 2;
			goto code_r0x02a4ad74;
		case 2:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.right == null)) break;
			UVar21.z = 0.1;
			UVar21.x = 0.15;
			UVar21.y = 0.0;
			UnityEngine_Transform.set_localPosition(__this_00.right,UVar21);
			this._i_5__4 = 0;
		code_r0x02a4ac2c:
			if (__this_00.player == null) break;
			if (__this_00.player.wasRightHandTouching == false) {
				pUVar5 = __this_00.right;
				if (pUVar5 == null) break;
				UVar21 = UnityEngine_Transform.get_localPosition(pUVar5);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				value.x = UVar21.x + (pUVar4.forwardVector).x * 0.004;
				value.y = UVar21.y + (pUVar4.forwardVector).y * 0.004;
				value.z = UVar21.z + (pUVar4.forwardVector).z * 0.004;
				UnityEngine_Transform.set_localPosition(pUVar5,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar3 = 3;
				goto code_r0x02a4ad74;
			}
			goto code_r0x02a4ac3c;
		case 3:
			this.__1__state = -1;
			iVar3 = this._i_5__4 + 1;
			this._i_5__4 = iVar3;
			if (iVar3 < 300) {
				if (__this_00 == null) break;
				goto code_r0x02a4ac2c;
			}
			if (__this_00 == null) break;
		code_r0x02a4ac3c:
			if (__this_00.right != null) {
				UVar21 = UnityEngine_Transform.get_localPosition(__this_00.right);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				targetLocal_00.x = UVar21.x + (pUVar4.forwardVector).x * 0.01;
				targetLocal_00.y = UVar21.y + (pUVar4.forwardVector).y * 0.01;
				targetLocal_00.z = UVar21.z + (pUVar4.forwardVector).z * 0.01;
				pSVar2 = Wardraft_Dev_LocomotionSelfTest.MoveRight(__this_00,targetLocal_00,0.1);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar3 = 4;
		code_r0x02a4ad74:
				this.__1__state = iVar3;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.body != null)) {
				UVar21 = UnityEngine_Transform.get_position(__this_00.body);
				this._y0_5__3 = UVar21.y;
				if (__this_00.right != null) {
					UVar21 = UnityEngine_Transform.get_localPosition(__this_00.right);
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar11 = (pUVar4.downVector).x;
					uVar12 = (pUVar4.downVector).y;
					fVar15 = (pUVar4.downVector).z;
					if (cRam0000000005e09133 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09133 = '\x01';
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					uVar8 = (pUVar4.forwardVector).x;
					uVar9 = (pUVar4.forwardVector).y;
					targetLocal.x = UVar21.x + (float)uVar11 * 0.3 + (float)uVar8 * 0.08;
					targetLocal.z = UVar21.z + fVar15 * 0.3 + (pUVar4.forwardVector).z * 0.08;
					targetLocal.y = UVar21.y + (float)uVar12 * 0.3 + (float)uVar9 * 0.08;
					pSVar2 = Wardraft_Dev_LocomotionSelfTest.MoveRight(__this_00,targetLocal,0.5);
					this.__2__current = pSVar2;
					func_0x026009b8(&this.__2__current,pSVar2);
					iVar3 = 5;
					goto code_r0x02a4ad74;
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((__this_00 != null) && (__this_00.body != null)) {
				UVar21 = UnityEngine_Transform.get_position(__this_00.body);
				fVar15 = UVar21.y - this._y0_5__3;
				fStack_34 = fVar15 * 100.0;
				arg0 =  func_0x02600b74(fStack_34,CONCAT44(uVar13,UVar21.y),CONCAT44(uVar14,UVar21.z), float_TypeInfo,&fStack_34);
				line = System_String.Format("4. Wall climb (pull hand down 30 cm, pressing 8 cm in): body rose {0:F1} cm",arg0);
				Wardraft_Dev_LocomotionSelfTest.Check(__this_00,0.2 < fVar15,line);
				Wardraft_Dev_LocomotionSelfTest.HandsUp(__this_00);
				obj = this._wall_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(obj);
				pSVar2 = Wardraft_Dev_LocomotionSelfTest.Wait(1.5);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar3 = 6;
				goto code_r0x02a4ad74;
			}
			break;
		case 6:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LocomotionSelfTest_<WallClimb>d__36_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class LocomotionSelfTest : MonoBehaviour // TypeDefIndex: 1231
{
	// Fields
	[Tooltip("Optional: a gun to hold in the right hand for the 'holding a gun' drag test.")]
	public Grabbable gun; // 0x20
	[Tooltip("Frame rate for the whole run (drag, climb, fling; the jump checks also run at 72 and 90). 90 = default.")]
	public int baseFrameRate; // 0x28
	[CompilerGenerated]
	private string <Result>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <Running>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <Failures>k__BackingField; // 0x3C
	private Player player; // 0x40
	private Transform body; // 0x48
	private Transform head; // 0x50
	private Transform left; // 0x58
	private Transform right; // 0x60
	private Behaviour[] tracking; // 0x68
	private float floorY; // 0x70
	private StringBuilder log; // 0x78
	private GameObject testFloor; // 0x80
	private Func<bool> prevSuppress; // 0x88

	// Properties
	public string Result { get; set; }
	public bool Running { get; set; }
	public int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public string get_Result()
	{
		return this._Result_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Result(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this._Result_k__BackingField;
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
	public bool get_Running()
	{
		return this._Running_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Running(bool value)
	{
		this._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Failures()
	{
		return this._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Failures(int value)
	{
		this._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
	public void RunTest()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isPlaying();
		if ((bVar1) && (this._Running_k__BackingField == false)) {
			pSVar2 = Wardraft_Dev_LocomotionSelfTest.Run(this,method_00);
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
			this._Failures_k__BackingField = this._Failures_k__BackingField + 1;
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

	[IteratorStateMachine(typeof(LocomotionSelfTest.<Run>d__24))]
	private IEnumerator Run()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<Run>d__24_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<FallThroughTests>d__25))]
	private IEnumerator FallThroughTests()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<FallThroughTests>d__25_TypeInfo, method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<Fling>d__26))]
	private IEnumerator Fling()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<Fling>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<FallCase>d__27))]
	private IEnumerator FallCase(string label, Rigidbody rb, float restY, Vector3 startVelocity, bool boostDown, bool handsDown)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<FallCase>d__27_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[3].monitor = label;
		func_0x026009b8(&__this_00[3].monitor,label);
		__this_00[2].klass = rb;
		func_0x026009b8(__this_00 + 2,rb);
		*(float *)&__this_00[3].klass = restY;
		*(float *)&__this_00[2].monitor = startVelocity.x;
		*(float *)((long)&__this_00[2].monitor + 4) = startVelocity.y;
		*(float *)&__this_00[2].field_0x10 = startVelocity.z;
		__this_00[2].field_0x14 = boostDown;
		__this_00[1].field_0x10 = handsDown;
		return __this_00;
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<Finish>d__30))]
	private IEnumerator Finish(int oldTarget, int oldVsync)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<Finish>d__30_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(int *)&__this_00[1].field_0x10 = oldTarget;
		*(int *)&__this_00[1].field_0x14 = oldVsync;
		return __this_00;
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

	[IteratorStateMachine(typeof(LocomotionSelfTest.<Wait>d__32))]
	private static IEnumerator Wait(float seconds)
	{
		Wardraft_Dev_LocomotionSelfTest__Wait_d__32_o *this;

		this =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<Wait>d__32_TypeInfo);
		Wardraft_Dev_LocomotionSelfTest_<Wait>d__32.ctor(this,0);
		if (this != null) {
			this.seconds = seconds;
			return this;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<MoveRight>d__33))]
	private IEnumerator MoveRight(Vector3 targetLocal, float seconds)
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<MoveRight>d__33_TypeInfo,method);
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

	[IteratorStateMachine(typeof(LocomotionSelfTest.<PlantRightHand>d__34))]
	private IEnumerator PlantRightHand()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<PlantRightHand>d__34_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<Drag>d__35))]
	private IEnumerator Drag(Vector3 handMoveLocal, float seconds, Action<float> result)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<Drag>d__35_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(float *)&__this_00[2].klass = handMoveLocal.y;
		*(float *)((long)&__this_00[2].klass + 4) = handMoveLocal.z;
		*(float *)&__this_00[1].field_0x10 = seconds;
		*(float *)&__this_00[1].field_0x14 = handMoveLocal.x;
		__this_00[2].monitor = result;
		func_0x026009b8(&__this_00[2].monitor,result);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<WallClimb>d__36))]
	private IEnumerator WallClimb()
	{
		Wardraft_Dev_LocomotionSelfTest__WallClimb_d__36_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<WallClimb>d__36_TypeInfo,method);
		Wardraft_Dev_LocomotionSelfTest_<WallClimb>d__36.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LocomotionSelfTest.<Jump>d__37))]
	private IEnumerator Jump(int hz)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LocomotionSelfTest_<Jump>d__37_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_LocomotionSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		*(int *)&__this_00[1].monitor = hz;
		return __this_00;
	}

	public void .ctor()
	{
		this.baseFrameRate = 0x5a;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

