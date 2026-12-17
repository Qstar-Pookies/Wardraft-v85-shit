// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public class GunFeelSelfTest.ListenerTap : MonoBehaviour // TypeDefIndex: 1009
{
	// Fields
	public bool recording; // 0x20
	private readonly List<float> samples; // 0x28
	public int channels; // 0x30
	public int SampleRate; // 0x34

	// Methods

	private void Awake()
	{
		int iVar1;

		iVar1 = UnityEngine_AudioSettings.get_outputSampleRate();
		this.SampleRate = iVar1;
		return;
	}

	private void OnAudioFilterRead(float[] data, int ch)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		System_Collections_Generic_List_float__o *__this_00;
		System_Single_array *pSVar6;
		long lVar7;
		System_Collections_Generic_List_float__o *obj;
		uint uVar8;
		int iVar9;
		float item;
		bool abStack_54 [4];

		bVar4 = this.recording;
		this.channels = ch;
		func_0x02600a90();
		if (bVar4 != false) {
			obj = this.samples;
			abStack_54[0] = false;
			System_Threading_Monitor.Enter(obj,abStack_54);
			uVar2 = (uint)data.Length;
			if (0 < (int)uVar2) {
				uVar8 = 0;
				iVar9 = 0;
				do {
					pMVar5 = Method_System_Collections_Generic_List<float>_Add__;
					if (ch < 1) {
						item = 0.0;
					}
					else {
						uVar3 = uVar8;
						if (uVar8 <= uVar2) {
							uVar3 = uVar2;
						}
						item = 0.0;
						lVar7 = (long)ch;
						uVar2 = uVar8;
						do {
							lVar1 = (long)(int)uVar2;
							uVar2 = uVar2 + 1;
							if (item <= ABS(data[lVar1])) {
								item = ABS(data[lVar1]);
							}
							lVar7 = lVar7 + -1;
						} while (lVar7 != 0);
					}
					__this_00 = this.samples;
					pSVar6 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					uVar2 = __this_00._size;
					if (uVar2 < (uint)pSVar6.Length) {
						__this_00._size = uVar2 + 1;
						pSVar6[(int)uVar2] = item;
					}
					else {
						System_Collections_Generic_List<float>.AddWithResize(__this_00,item, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
					}
					uVar2 = (uint)data.Length;
					uVar8 = uVar8 + ch;
					iVar9 = iVar9 - ch;
				} while ((int)uVar8 < (int)uVar2);
			}
			if (abStack_54[0] != false) {
				System_Threading_Monitor.Exit(obj);
			}
		}
		return;
	}

	public void Begin()
	{
		System_Collections_Generic_List_float__o *pSVar1;
		System_Collections_Generic_List_float__o *obj;
		bool abStack_24 [4];

		obj = this.samples;
		abStack_24[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_24);
		pSVar1 = this.samples;
		if (pSVar1 != null) {
			pSVar1._size = 0;
			pSVar1._version = pSVar1._version + 1;
			if (abStack_24[0] != false) {
				System_Threading_Monitor.Exit(obj);
			}
			func_0x02600a90();
			this.recording = true;
			return;
		}
		ThrowNullReferenceException();
	}

	public float[] End()
	{
		System_Single_array *pSVar1;
		System_Collections_Generic_List_float__o *obj;
		undefined1 auVar2 [16];
		bool abStack_24 [4];

		auVar2._8_8_ = method;
		auVar2._0_8_ = this;
		func_0x02600a90(auVar2._0_8_,auVar2._8_8_);
		obj = this.samples;
		this.recording = false;
		abStack_24[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_24);
		if (this.samples != null) {
			pSVar1 = System_Collections_Generic_List<float>.ToArray(this.samples,  Method_System_Collections_Generic_List<float>_ToArray__);
			if (abStack_24[0] != false) {
				System_Threading_Monitor.Exit(obj);
			}
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_float__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo,method);
		System_Collections_Generic_List<float>.ctor(__this_00,96000, Method_System_Collections_Generic_List<float>__ctor__);
		this.samples = __this_00;
		func_0x026009b8(&this.samples,__this_00);
		this.channels = 2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
public struct GunFeelSelfTest.Loudness // TypeDefIndex: 1010
{
	// Fields
	public float peakDb; // 0x0
	public float rmsDb; // 0x4
	public float momentaryDb; // 0x8
	public float lufs; // 0xC
}

// Namespace: 
[CompilerGenerated]
private sealed class GunFeelSelfTest.<>c__DisplayClass30_0 // TypeDefIndex: 1011
{
	// Fields
	public float one; // 0x10
	public float kickOne; // 0x14
	public float halfOne; // 0x18
	public float two; // 0x1C
	public float kickTwo; // 0x20
	public float halfTwo; // 0x24

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(float a, float k, float t)
	{
		this.one = a;
		this.kickOne = k;
		this.halfOne = t;
		return;
	}

	internal void <Test>b__1(float a, float k, float t)
	{
		this.two = a;
		this.kickTwo = k;
		this.halfTwo = t;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GunFeelSelfTest.<MeasureShot>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1012
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber support; // 0x20
	public Gun gun; // 0x28
	public HandGrabber hand; // 0x30
	public Action<float, float, float> result; // 0x38
	private Vector3 <fwd0>5__2; // 0x40
	private Vector3 <pos0>5__3; // 0x4C
	private float <peak>5__4; // 0x58
	private float <kick>5__5; // 0x5C
	private float <half>5__6; // 0x60
	private float <t0>5__7; // 0x64
	private float <peakTime>5__8; // 0x68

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
		Il2CppObject *pIVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		int iVar5;
		Wardraft_Weapons_GunData_o *pWVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_Weapons_Gun_o *pWVar8;
		System_Action_float__float__float__o *pSVar9;
		Wardraft_Interaction_HandGrabber_o *pWVar10;
		Wardraft_Weapons_GunForegrip_o *pWVar11;
		Wardraft_Weapons_GunSlide_o *pWVar12;
		System_Reflection_PropertyInfo_o *pSVar13;
		char cVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		undefined4 uVar20;
		ulong uVar19;
		undefined4 uVar22;
		ulong uVar21;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		undefined4 uStack_84;
		undefined4 uStack_38;
		undefined4 uStack_34;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar10 = this.support;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar1) {
				if (this.gun != null) {
					pWVar11 = this.gun.foregrip;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar11,null);
					pWVar8 = this.gun;
					if (pWVar8 != null) {
						if (bVar1) {
							pWVar12 = pWVar8.foregrip;
						}
						else {
							pWVar12 = pWVar8.slide;
						}
						if (pWVar12 != null) {
							pUVar3 = UnityEngine_Component.get_transform(pWVar12);
							if ((this.support != null) && (pUVar4 = UnityEngine_Component.get_transform(this.support), pUVar3 != null)) {
								UVar30 = UnityEngine_Transform.get_position(pUVar3);
								UVar31 = UnityEngine_Transform.get_forward(pUVar3);
								if ((this.hand != null) && ((pUVar3 = UnityEngine_Component.get_transform(this.hand), pUVar3 != 0x0 && (rotation = UnityEngine_Transform.get_rotation(pUVar3), pUVar4 != null)))) {
									position.x = UVar30.x + UVar31.x * 0.04;
									position.y = UVar30.y + UVar31.y * 0.04;
									position.z = UVar30.z + UVar31.z * 0.04;
									UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,rotation);
									if (this.gun != null) {
										pWVar11 = this.gun.foregrip;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(pWVar11,null);
										pWVar8 = this.gun;
										if (pWVar8 != null) {
											if (bVar1) {
												if (pWVar8.foregrip != null) {
													Wardraft_Weapons_GunForegrip.BeginInteract(pWVar8.foregrip,this.support);
		code_r0x0297e1ac:
													pIVar2 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar2,0.6);
													this.__2__current = pIVar2;
													func_0x026009b8(&this.__2__current,pIVar2);
													this.__1__state = 1;
													return true;
												}
											}
											else if (pWVar8.slide != null) {
												Wardraft_Weapons_GunSlide.BeginInteract(pWVar8.slide,this.support);
												goto code_r0x0297e1ac;
											}
										}
									}
								}
							}
						}
					}
				}
				goto code_r0x0297e210;
			}
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			if (this.hand == null) goto code_r0x0297e210;
			pUVar3 = UnityEngine_Component.get_transform(this.hand);
			if (((this.gun == null) || (pUVar4 = this.gun.muzzle, pUVar4 == null)) || (UVar30 = UnityEngine_Transform.get_forward(pUVar4), pUVar3 == null)) goto code_r0x0297e210;
			UVar30 = UnityEngine_Transform.InverseTransformDirection(pUVar3,UVar30);
			pWVar10 = this.hand;
			(this._fwd0_5__2).x = UVar30.x;
			(this._fwd0_5__2).y = UVar30.y;
			(this._fwd0_5__2).z = UVar30.z;
			if (pWVar10 == null) goto code_r0x0297e210;
			pUVar3 = UnityEngine_Component.get_transform(pWVar10);
			if (((this.gun == null) || (pUVar4 = UnityEngine_Component.get_transform(this.gun), pUVar4 == null)) || (UVar30 = UnityEngine_Transform.get_position(pUVar4), pUVar3 == null)) goto code_r0x0297e210;
			UVar30 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar30);
			(this._pos0_5__3).x = UVar30.x;
			(this._pos0_5__3).y = UVar30.y;
			(this._pos0_5__3).z = UVar30.z;
			this._peak_5__4 = 0.0;
			this._kick_5__5 = 0.0;
			this._half_5__6 = -1.0;
			fVar15 = UnityEngine_Time.get_time();
			this._t0_5__7 = fVar15;
			this._peakTime_5__8 = 0.0;
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar10 = this.hand;
			pSVar13 = Wardraft_Dev_GunFeelSelfTest.TriggerProperty;
			uStack_34 = 0x3f800000;
			pIVar2 = func_0x02600b74(float_TypeInfo,&uStack_34);
			if (pSVar13 == null) goto code_r0x0297e210;
			System_Reflection_PropertyInfo.SetValue(pSVar13,pWVar10,pIVar2);
			goto code_r0x0297de94;
		case 3:
			this.__1__state = -1;
			fVar15 = UnityEngine_Time.get_time();
			uVar20 = 0;
			uVar22 = 0;
			if (0.05 < fVar15 - this._t0_5__7) {
				uVar20 = 0;
				uVar22 = 0;
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					uVar20 = 0;
					uVar22 = 0;
					func_0x02600b6c();
				}
				pWVar10 = this.hand;
				pSVar13 = Wardraft_Dev_GunFeelSelfTest.TriggerProperty;
				uStack_38 = 0;
				pIVar2 = func_0x02600b74(float_TypeInfo,&uStack_38);
				if (pSVar13 == null) goto code_r0x0297e210;
				System_Reflection_PropertyInfo.SetValue(pSVar13,pWVar10,pIVar2);
			}
			if (this.hand == null) goto code_r0x0297e210;
			pUVar3 = UnityEngine_Component.get_transform(this.hand);
			if (((this.gun == null) || (pUVar4 = this.gun.muzzle, pUVar4 == null)) || (UVar30 = UnityEngine_Transform.get_forward(pUVar4), pUVar3 == null)) goto code_r0x0297e210;
			UVar30 = UnityEngine_Transform.InverseTransformDirection(pUVar3,UVar30);
			fVar17 = UVar30.z;
			uVar21 = CONCAT44(uVar22,fVar17);
			fVar24 = UVar30.y;
			uVar19 = CONCAT44(uVar20,fVar24);
			fVar15 = UVar30.x;
			fVar25 = (this._fwd0_5__2).x;
			fVar26 = (this._fwd0_5__2).y;
			fVar27 = (this._fwd0_5__2).z;
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar23 = (pUVar7.rightVector).x;
			fVar29 = (pUVar7.rightVector).y;
			fVar28 = (pUVar7.rightVector).z;
			fVar16 = fVar28 * fVar28 + fVar23 * fVar23 + fVar29 * fVar29;
			if (UnityEngine_Mathf.Epsilon <= fVar16) {
				fVar18 = fVar27 * fVar28 + fVar25 * fVar23 + fVar26 * fVar29;
				fVar25 = fVar25 - (fVar23 * fVar18) / fVar16;
				fVar26 = fVar26 - (fVar29 * fVar18) / fVar16;
				fVar27 = fVar27 - (fVar28 * fVar18) / fVar16;
			}
			cVar14 = '\x01';
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar23 = (pUVar7.rightVector).x;
			fVar29 = (pUVar7.rightVector).y;
			fVar28 = (pUVar7.rightVector).z;
			if (cVar14 == '\0') {
				func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
				cRam0000000005e09131 = '\x01';
			}
			fVar16 = fVar28 * fVar28 + fVar23 * fVar23 + fVar29 * fVar29;
			if (UnityEngine_Mathf.Epsilon <= fVar16) {
				fVar18 = fVar17 * fVar28 + fVar15 * fVar23 + fVar24 * fVar29;
				fVar15 = fVar15 - (fVar23 * fVar18) / fVar16;
				uVar19 = (ulong)(uint)(fVar24 - (fVar29 * fVar18) / fVar16);
				uVar21 = (ulong)(uint)(fVar17 - (fVar28 * fVar18) / fVar16);
			}
			fVar15 = (float)func_0x0290275c(fVar25,fVar26,fVar27,fVar15,uVar19,uVar21,0);
			if (this.hand == null) goto code_r0x0297e210;
			fVar24 = this._kick_5__5;
			pUVar3 = UnityEngine_Component.get_transform(this.hand);
			if (((this.gun == null) || (pUVar4 = UnityEngine_Component.get_transform(this.gun), pUVar4 == null)) || (UVar30 = UnityEngine_Transform.get_position(pUVar4), pUVar3 == null)) goto code_r0x0297e210;
			UVar30 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar30);
			fVar17 = this._peak_5__4;
			fVar25 = -((UVar30.z - (this._pos0_5__3).z) * (this._fwd0_5__2).z + (UVar30.x - (this._pos0_5__3).x) * (this._fwd0_5__2).x + (UVar30.y - (this._pos0_5__3).y) * (this._fwd0_5__2).y);
			if (fVar24 <= fVar25) {
				fVar24 = fVar25;
			}
			this._kick_5__5 = fVar24;
			if (fVar15 <= fVar17) {
				if (((fVar15 < fVar17 * 0.5) && (1.0 < fVar17)) && (this._half_5__6 < 0.0)) {
					fVar15 = UnityEngine_Time.get_time();
					this._half_5__6 = fVar15 - this._peakTime_5__8;
				}
			}
			else {
				this._peak_5__4 = fVar15;
				fVar15 = UnityEngine_Time.get_time();
				this._peakTime_5__8 = fVar15;
			}
		code_r0x0297de94:
			fVar15 = UnityEngine_Time.get_time();
			if (fVar15 - this._t0_5__7 < 1.5) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 3;
				goto code_r0x0297dec4;
			}
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar10 = this.hand;
			pSVar13 = Wardraft_Dev_GunFeelSelfTest.TriggerProperty;
			uStack_84 = 0;
			pIVar2 = func_0x02600b74(float_TypeInfo,&uStack_84);
			if (pSVar13 == null) goto code_r0x0297e210;
			System_Reflection_PropertyInfo.SetValue(pSVar13,pWVar10,pIVar2);
			pWVar10 = this.support;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar1) {
				if (this.gun == null) goto code_r0x0297e210;
				pWVar11 = this.gun.foregrip;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar11,null);
				pWVar8 = this.gun;
				if (pWVar8 == null) goto code_r0x0297e210;
				if (bVar1) {
					pWVar11 = pWVar8.foregrip;
					pWVar10 = this.support;
					if (pWVar11 == null) goto code_r0x0297e210;
					Wardraft_Weapons_GunForegrip.EndInteract(pWVar11,pWVar10,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
				}
				else {
					pWVar12 = pWVar8.slide;
					pWVar10 = this.support;
					if (pWVar12 == null) goto code_r0x0297e210;
					Wardraft_Weapons_GunSlide.EndInteract(pWVar12,pWVar10,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
				}
			}
			pSVar9 = this.result;
			if (pSVar9 != null) {
				(*(code *)pSVar9.invoke_impl) (this._peak_5__4,this._kick_5__5,this._half_5__6,pSVar9.method_code, pSVar9.method);
		LAB_0297e190:
				return false;
			}
			goto code_r0x0297e210;
		default:
			goto LAB_0297e190;
		}
		if (this.gun != null) {
			Wardraft_Weapons_Gun.DebugSetChambered(this.gun,true);
			if ((this.gun != null) && (pWVar6 = this.gun.data, pWVar6 != null)) {
				fVar15 = pWVar6.recoilRecoverySpeed;
				if (fVar15 <= 1.0) {
					fVar15 = 1.0;
				}
				fVar24 = 4.0 / fVar15;
				if (4.0 / fVar15 <= 0.6) {
					fVar24 = 0.6;
				}
				pIVar2 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar2,fVar24);
				this.__2__current = pIVar2;
				func_0x026009b8(&this.__2__current,pIVar2);
				iVar5 = 2;
		code_r0x0297dec4:
				this.__1__state = iVar5;
				return true;
			}
		}
		code_r0x0297e210:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GunFeelSelfTest_<MeasureShot>d__35_System_Collections_IEnumerator_Reset__);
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
private sealed class GunFeelSelfTest.<Test>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1013
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GunFeelSelfTest <>4__this; // 0x20
	private GunFeelSelfTest.<>c__DisplayClass30_0 <>8__1; // 0x28
	private GunFeelSelfTest.ListenerTap <tap>5__2; // 0x30
	private Transform <head>5__3; // 0x38
	private Transform <oldHead>5__4; // 0x40
	private HandGrabber <hand>5__5; // 0x48
	private HandGrabber <support>5__6; // 0x50
	[TupleElementNames(new[] { "name", "path" })]
	private ValueTuple<string, string>[] <>7__wrap6; // 0x58
	private int <>7__wrap7; // 0x60
	private string <name>5__9; // 0x68
	private Gun <gun>5__10; // 0x70
	private AudioSource <src>5__11; // 0x78
	private GunFeelSelfTest.Loudness <acc>5__12; // 0x80
	private float <rms>5__13; // 0x90
	private float <mom>5__14; // 0x94
	private float <lufs>5__15; // 0x98
	private int <k>5__16; // 0x9C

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
		Il2CppClass *pIVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		long lVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		System_Single_array *pSVar8;
		System_Action_float__float__float__o *pSVar9;
		Wardraft_Dev_GunFeelSelfTest_o *pWVar10;
		System_Collections_IEnumerator_o *pSVar11;
		System_String_o *pSVar12;
		UnityEngine_GameObject_o *__this_00;
		long lVar13;
		Il2CppObject *pIVar14;
		UnityEngine_Object_o *pUVar15;
		Wardraft_Dev_GunFeelSelfTest_c *pWVar16;
		undefined8 uVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		Wardraft_Interaction_HandGrabber_o *pWVar18;
		MethodInfo *in_x3;
		MethodInfo *pMVar19;
		MethodInfo *in_x5;
		uint uVar20;
		int iVar21;
		Wardraft_Dev_GunFeelSelfTest___c__DisplayClass30_0_o *pWVar22;
		ulong uVar23;
		System_ValueTuple_string__string__array *pSVar24;
		Wardraft_Dev_GunFeelSelfTest_o *__this_01;
		System_Reflection_FieldInfo_o *pSVar25;
		UnityEngine_Transform_o **ppUVar26;
		UnityEngine_Transform_o *pUVar27;
		System_String_o **ppSVar28;
		System_Reflection_PropertyInfo_o *pSVar29;
		UnityEngine_AudioSource_o **ppUVar30;
		System_ValueTuple_string__string__array **ppSVar31;
		Il2CppClass *pIVar32;
		Wardraft_Dev_GunFeelSelfTest_ListenerTap_o *pWVar33;
		Wardraft_Dev_GunFeelSelfTest___c__DisplayClass30_0_o **ppWVar34;
		System_Collections_Generic_Dictionary_string__ValueTuple_float__float__float__float__float__float___o *pSVar35;
		Wardraft_Weapons_Gun_o **ppWVar36;
		System_String_o *pSVar37;
		System_Text_StringBuilder_o *pSVar38;
		Wardraft_Weapons_Gun_o *pWVar39;
		Wardraft_Interaction_HandGrabber_o *pWVar40;
		Wardraft_Weapons_GunData_o *pWVar41;
		ulong uVar42;
		float fVar43;
		undefined8 in_d1;
		undefined4 uVar44;
		float fVar45;
		float fVar46;
		undefined8 in_d2;
		undefined4 uVar47;
		float fVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o UVar52;
		Wardraft_Dev_GunFeelSelfTest_Loudness_o WVar53;
		float fStack_138;
		float fStack_134;
		float fStack_130;
		float fStack_12c;
		ulong uStack_128;
		undefined8 uStack_120;
		System_String_o *pSStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		ulong uStack_c0;
		undefined8 uStack_b8;
		System_String_o *pSStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;

		uVar47 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar44 = (undefined4)((ulong)in_d1 >> 0x20);
		uStack_a8 = 0;
		pSStack_b0 = 0x0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		if (0xb < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_GunFeelSelfTest._Running_k__BackingField = true;
			if (__this_01 != null) {
				__this_01.failures = 0;
				pSVar38 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar38,"=== Gun feel self-test (loudness at the player's ear + recoil per shot) ===\n");
				__this_01.report = pSVar38;
				func_0x026009b8(&__this_01.report,pSVar38);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar15 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<AudioListener>__);
				pMVar19 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(pUVar15,null);
				if (bVar3) {
					Wardraft_Dev_GunFeelSelfTest.Check(__this_01,false,"no AudioListener",in_x3);
					pMVar19 = extraout_x1_00;
					goto code_r0x02980094;
				}
				if ((pUVar15 != null) && (__this_00 = UnityEngine_Component.get_gameObject(pUVar15), __this_00 != null)) {
					pWVar33 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<GunFeelSelfTest_ListenerTap>__);
					this._tap_5__2 = pWVar33;
					func_0x026009b8();
					pUVar27 = UnityEngine_Component.get_transform(pUVar15);
					ppUVar26 = &this._head_5__3;
					*ppUVar26 = pUVar27;
					func_0x026009b8(ppUVar26,pUVar27);
					this._oldHead_5__4 = Wardraft_Weapons_LocalPlayerHead.Override;
					func_0x026009b8();
					Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar26;
					func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
					if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar18 = Wardraft_Dev_GunFeelSelfTest.MakeHand("__FeelRight",5,pMVar19);
					this._hand_5__5 = pWVar18;
					func_0x026009b8();
					pWVar18 = Wardraft_Dev_GunFeelSelfTest.MakeHand("__FeelLeft",4,pMVar19);
					this._support_5__6 = pWVar18;
					func_0x026009b8();
					pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar6,0.3);
					this.__2__current = pIVar6;
					func_0x026009b8(&this.__2__current,pIVar6);
					this.__1__state = 1;
					return true;
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (this._tap_5__2 != null) {
				Wardraft_Dev_GunFeelSelfTest_ListenerTap.Begin(this._tap_5__2,method);
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,0.5);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				iVar21 = 2;
				goto code_r0x0297fb60;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this._tap_5__2 == null) break;
			pSVar8 = Wardraft_Dev_GunFeelSelfTest_ListenerTap.End(this._tap_5__2,method);
			if (this._tap_5__2 == null) break;
			iVar21 = this._tap_5__2.SampleRate;
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar53 = Wardraft_Dev_GunFeelSelfTest.Analyze(pSVar8,iVar21,in_x2);
			fVar48 = WVar53.lufs;
			if (__this_01 == null) break;
			pSVar38 = __this_01.report;
			uStack_110 = CONCAT44(uStack_110._4_4_,WVar53.peakDb);
			pIVar6 =  func_0x02600b74(WVar53.peakDb,CONCAT44(uVar44,WVar53.rmsDb), CONCAT44(uVar47,WVar53.momentaryDb),float_TypeInfo,&uStack_110);
			pSVar37 = System_String.Format("Background: peak {0:F1} dBFS",pIVar6);
			if (pSVar38 == null) break;
			System_Text_StringBuilder.AppendLine(pSVar38,pSVar37);
			if (__this_01.report == null) break;
			System_Text_StringBuilder.AppendLine(__this_01.report,"1. Loudness at the player's ear (gun in the right hand, 3 shots each)");
			this.__7__wrap6 = Wardraft_Dev_GunFeelSelfTest.Guns;
			func_0x026009b8(&this.__7__wrap6);
			uVar20 = 0;
			this.__7__wrap7 = 0;
			goto code_r0x0297f818;
		case 3:
			this.__1__state = -1;
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._gun_5__10 == null) break;
			pSVar25 = Wardraft_Dev_GunFeelSelfTest.ShotSourcesField;
			pIVar6 = UnityEngine_Component.GetComponent<object>(this._gun_5__10, Method_UnityEngine_Component_GetComponent<GunAudio>__);
			if ((pSVar25 == null) || (lVar5 = (*(pSVar25.klass.vtable)._25_unknown.methodPtr) (pSVar25,pIVar6,(pSVar25.klass.vtable)._25_unknown.method), pIVar32 = UnityEngine_AudioSource___TypeInfo, lVar5 == 0)) break;
			lVar13 = func_0x02600b70(lVar5,UnityEngine_AudioSource___TypeInfo);
			pIVar2 = UnityEngine_AudioSource___TypeInfo;
			if ((lVar13 == 0) || (lVar13 = func_0x02600b70(lVar5,UnityEngine_AudioSource___TypeInfo), pIVar32 = pIVar2, lVar13 == 0)) {
				ThrowInvalidCastException(lVar5,pIVar32);
			}
			if (*(int *)(lVar13 + 0x18) == 0) goto code_r0x02980148;
			this._src_5__11 = *(UnityEngine_AudioSource_o **)(lVar13 + 0x20);
			func_0x026009b8(&this._src_5__11);
			(this._acc_5__12).rmsDb = 0.0;
			(this._acc_5__12).momentaryDb = 0.0;
			this._mom_5__14 = 0.0;
			this._lufs_5__15 = 0.0;
			*(undefined8 *)&(this._acc_5__12).lufs = 0;
			(this._acc_5__12).peakDb = -200.0;
			this._k_5__16 = 0;
		code_r0x0297f0fc:
			if (this._gun_5__10 != null) {
				Wardraft_Weapons_Gun.DebugSetChambered(this._gun_5__10,true);
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,0.25);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				this.__1__state = 4;
				return true;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this._tap_5__2 != null) {
				Wardraft_Dev_GunFeelSelfTest_ListenerTap.Begin(this._tap_5__2,method);
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar18 = this._hand_5__5;
				pSVar29 = Wardraft_Dev_GunFeelSelfTest.TriggerProperty;
				uStack_110 = CONCAT44(uStack_110._4_4_,0x3f800000);
				pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
				if (pSVar29 != null) {
					System_Reflection_PropertyInfo.SetValue(pSVar29,pWVar18,pIVar6);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar21 = 5;
					goto code_r0x0297fb60;
				}
			}
			break;
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar21 = 6;
			goto code_r0x0297fb60;
		case 6:
			this.__1__state = -1;
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar18 = this._hand_5__5;
			pSVar29 = Wardraft_Dev_GunFeelSelfTest.TriggerProperty;
			uStack_110 = uStack_110 & 0xffffffff00000000;
			pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if (pSVar29 != null) {
				System_Reflection_PropertyInfo.SetValue(pSVar29,pWVar18,pIVar6);
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,0.9);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				iVar21 = 7;
				goto code_r0x0297fb60;
			}
			break;
		case 7:
			this.__1__state = -1;
			if (this._tap_5__2 != null) {
				pSVar8 = Wardraft_Dev_GunFeelSelfTest_ListenerTap.End(this._tap_5__2,method);
				if (this._tap_5__2 != null) {
					iVar21 = this._tap_5__2.SampleRate;
					if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					WVar53 = Wardraft_Dev_GunFeelSelfTest.Analyze(pSVar8,iVar21,in_x2);
					fVar45 = (this._acc_5__12).peakDb;
					uVar17 = NEON_fmov(0x40400000,4);
					uVar49 = this._rms_5__13;
					uVar50 = this._mom_5__14;
					fVar48 = this._lufs_5__15;
					pWVar39 = this._gun_5__10;
					if (fVar45 <= WVar53.peakDb) {
						fVar45 = WVar53.peakDb;
					}
					this._rms_5__13 = WVar53.rmsDb / (float)uVar17 + (float)uVar49;
					this._mom_5__14 = WVar53.momentaryDb / (float)((ulong)uVar17 >> 0x20) + (float)uVar50;
					(this._acc_5__12).peakDb = fVar45;
					this._lufs_5__15 = WVar53.lufs / 3.0 + fVar48;
					if ((pWVar39 != null) && (pWVar41 = pWVar39.data, pWVar41 != null)) {
						fVar45 = pWVar41.recoilRecoverySpeed;
						if (fVar45 <= 1.0) {
							fVar45 = 1.0;
						}
						fVar48 = 3.0 / fVar45;
						if (3.0 / fVar45 <= 0.5) {
							fVar48 = 0.5;
						}
						pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar6,fVar48);
						this.__2__current = pIVar6;
						func_0x026009b8(&this.__2__current,pIVar6);
						iVar21 = 8;
						goto code_r0x0297fb60;
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			iVar21 = this._k_5__16 + 1;
			this._k_5__16 = iVar21;
			if (iVar21 < 3) goto code_r0x0297f0fc;
			fVar45 = this._mom_5__14;
			fVar48 = this._lufs_5__15;
			(this._acc_5__12).rmsDb = this._rms_5__13;
			(this._acc_5__12).momentaryDb = fVar45;
			(this._acc_5__12).lufs = fVar48;
			if ((__this_01 == null) || (__this_01.LoudnessResults == null)) break;
			FUN_04359450((this._acc_5__12).peakDb,__this_01.LoudnessResults,this._name_5__9, Method_System_Collections_Generic_Dictionary<string,_GunFeelSelfTest_Loudness>_set_Item__);
			ppUVar30 = &this._src_5__11;
			if ((*ppUVar30 == null) || (pUVar27 = UnityEngine_Component.get_transform(*ppUVar30), pUVar27 == null)) break;
			UVar51 = UnityEngine_Transform.get_position(pUVar27);
			if (this._head_5__3 == null) break;
			UVar52 = UnityEngine_Transform.get_position(this._head_5__3);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar38 = __this_01.report;
			pSVar4 = func_0x02600adc(object___TypeInfo,5);
			if (pSVar4 == null) break;
			pSVar37 = this._name_5__9;
			if ((pSVar37 != null) && (lVar5 = func_0x02600b70(pSVar37,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) {
		code_r0x02980150:
				uVar17 = func_0x02600cac();
				FUN_02600b5c(uVar17,0);
			}
			if ((int)pSVar4.Length == 0) goto code_r0x02980148;
			pSVar4[0] = pSVar37;
			func_0x026009b8(pSVar4.m_Items,pSVar37);
			uStack_110 = CONCAT44(uStack_110._4_4_,(this._acc_5__12).lufs);
			pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 2) goto code_r0x02980148;
			pSVar4[1] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 1,pIVar6);
			uStack_128 = CONCAT44(uStack_128._4_4_,(this._acc_5__12).peakDb);
			pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_128);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 3) goto code_r0x02980148;
			pSVar4[2] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 2,pIVar6);
			fStack_c4 = (this._acc_5__12).rmsDb;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 4) goto code_r0x02980148;
			pSVar4[3] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 3,pIVar6);
			fStack_c8 = (this._acc_5__12).momentaryDb;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 5) goto code_r0x02980148;
			pSVar4[4] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 4,pIVar6);
			pSVar37 = System_String.Format("  {0,-9} LUFS-M {1,6:F1} | peak {2,6:F1} dBFS | shot RMS {3,6:F1} | loudest 50 ms {4,6:F1} dB",pSVar4);
			pSVar4 = func_0x02600adc(object___TypeInfo,6);
			if (*ppUVar30 == null) break;
			fStack_cc = UnityEngine_AudioSource.get_volume(*ppUVar30);
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_cc);
			if (pSVar4 == null) break;
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((int)pSVar4.Length == 0) goto code_r0x02980148;
			pSVar4[0] = pIVar6;
			func_0x026009b8(pSVar4.m_Items,pIVar6);
			if (*ppUVar30 == null) break;
			fStack_d0 = UnityEngine_AudioSource.get_spatialBlend(*ppUVar30);
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_d0);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 2) goto code_r0x02980148;
			pSVar4[1] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 1,pIVar6);
			if (*ppUVar30 == null) break;
			fStack_d4 = (float)UnityEngine_AudioSource.get_rolloffMode(*ppUVar30);
			pIVar6 = func_0x02600b74(UnityEngine_AudioRolloffMode_TypeInfo,&fStack_d4);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 3) goto code_r0x02980148;
			pSVar4[2] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 2,pIVar6);
			if (*ppUVar30 == null) break;
			fStack_d8 = UnityEngine_AudioSource.get_minDistance(*ppUVar30);
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_d8);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 4) goto code_r0x02980148;
			fVar45 = UVar51.x - UVar52.x;
			fVar43 = UVar51.y - UVar52.y;
			fVar46 = UVar51.z - UVar52.z;
			pSVar4[3] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 3,pIVar6);
			fStack_dc = SQRT(fVar46 * fVar46 + fVar45 * fVar45 + fVar43 * fVar43);
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_dc);
			if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 5) goto code_r0x02980148;
			pSVar4[4] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 4,pIVar6);
			if (*ppUVar30 == null) break;
			pUVar15 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(*ppUVar30);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Implicit(pUVar15);
			pSVar7 = "   (source vol {0:F2}, blend {1:F1}, {2} min {3:F1} m, ear {4:F2} m, group {5})";
			pSVar12 = "none";
			if (bVar3) {
				if ((*ppUVar30 == null) || (pUVar15 =  UnityEngine_AudioSource.get_outputAudioMixerGroup(*ppUVar30), pUVar15 == null)) break;
				pSVar12 = UnityEngine_Object.get_name(pUVar15);
			}
			if ((pSVar12 != null) && (lVar5 = func_0x02600b70(pSVar12,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 6) goto code_r0x02980148;
			pSVar4[5] = pSVar12;
			func_0x026009b8(pSVar4.m_Items + 5,pSVar12);
			pSVar7 = System_String.Format(pSVar7,pSVar4);
			pSVar37 = System_String.Concat(pSVar37,pSVar7);
			if (pSVar38 == null) break;
			pWVar18 = 0x0;
			System_Text_StringBuilder.AppendLine(pSVar38,pSVar37);
			pWVar39 = this._gun_5__10;
			pWVar40 = this._hand_5__5;
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_GunFeelSelfTest.Release(pWVar39,pWVar40,pWVar18,in_x3);
			this._gun_5__10 = 0x0;
			func_0x026009b8(&this._gun_5__10,0);
			this._src_5__11 = 0x0;
			func_0x026009b8(ppUVar30,0);
			this._name_5__9 = 0x0;
			func_0x026009b8(&this._name_5__9,0);
			uVar20 = this.__7__wrap7 + 1;
			this.__7__wrap7 = uVar20;
		code_r0x0297f818:
			ppSVar31 = &this.__7__wrap6;
			pSVar24 = *ppSVar31;
			if (pSVar24 != null) {
				uVar1 = (uint)pSVar24.Length;
				if ((int)uVar20 < (int)uVar1) {
					if (uVar1 <= uVar20) {
		code_r0x02980148:
						ThrowIndexOutOfRangeException();
					}
					this._name_5__9 = pSVar24[(int)uVar20].Item1;
					func_0x026009b8(&this._name_5__9);
					pUVar27 = this._head_5__3;
					pWVar18 = this._hand_5__5;
					pWVar16 = Wardraft_Dev_GunFeelSelfTest_TypeInfo;
					if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar16 = func_0x02600b6c();
					}
					pWVar39 = Wardraft_Dev_GunFeelSelfTest.Spawn(pWVar16,pUVar27,pWVar18,in_x3);
					this._gun_5__10 = pWVar39;
					func_0x026009b8();
					pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar6,0.4);
					this.__2__current = pIVar6;
					func_0x026009b8(&this.__2__current,pIVar6);
					iVar21 = 3;
		code_r0x0297fb60:
					this.__1__state = iVar21;
					return true;
				}
				*ppSVar31 = 0x0;
				func_0x026009b8(ppSVar31,0);
				if (__this_01.LoudnessResults != null) {
					fVar45 = (float)FUN_043593d4(__this_01.LoudnessResults,"Harrow12", Method_System_Collections_Generic_Dictionary<string,_GunFeelSelfTest_Loudness>_get_Item__);
					if (__this_01.LoudnessResults != null) {
						fVar43 = fVar48;
						FUN_043593d4(__this_01.LoudnessResults,"MartenC5", Method_System_Collections_Generic_Dictionary<string,_GunFeelSelfTest_Loudness>_get_Item__);
						if (__this_01.LoudnessResults != null) {
							fVar46 = fVar48 - fVar43;
							FUN_043593d4(__this_01.LoudnessResults,"Taiga39", Method_System_Collections_Generic_Dictionary<string,_GunFeelSelfTest_Loudness>_get_Item__);
							uStack_128 = CONCAT44(uStack_128._4_4_,fVar46);
							pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_128);
							fStack_c4 = fVar48 - fVar43;
							pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
							pMVar19 = 0x0;
							pSVar37 = System_String.Format("Harrow 12 is the loudest: +{0:F1} LU over the Marten C5, +{1:F1} LU over the Taiga 39 (LUFS-M at the ear)",pIVar6,pIVar14);
							Wardraft_Dev_GunFeelSelfTest.Check(__this_01,6.0 <= fVar46 && 6.0 <= fVar48 - fVar43,pSVar37,pMVar19);
							if (__this_01.LoudnessResults != null) {
								FUN_043598cc(&uStack_110,__this_01.LoudnessResults, Method_System_Collections_Generic_Dictionary<string,_GunFeelSelfTest_Loudness>_GetEnumerator__);
								uStack_b8 = uStack_108;
								uStack_c0 = uStack_110;
								uStack_a8 = uStack_f8;
								pSStack_b0 = uStack_100;
								uStack_98 = uStack_e8;
								uStack_a0 = uStack_f0;
								while (uVar42 = FUN_044b4474(&uStack_c0, Method_System_Collections_Generic_Dictionary_Enumerator<string,_GunFeelSelfTest_Loudness>_MoveNext__), (uVar42 & 1) != 0) {
									if (fVar48 < uStack_a0._4_4_) {
										pSVar37 = System_String.Concat(pSStack_b0," is louder than the Harrow 12");
										Wardraft_Dev_GunFeelSelfTest.Check(__this_01,false,pSVar37,pMVar19);
									}
								}
								FUN_044b45bc(&uStack_c0, Method_System_Collections_Generic_Dictionary_Enumerator<string,_GunFeelSelfTest_Loudness>_Dispose__);
								uStack_110 = CONCAT44(uStack_110._4_4_,fVar45);
								pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
								pSVar37 = System_String.Format("no clipping at the ear (Harrow peak {0:F1} dBFS)",pIVar6);
								Wardraft_Dev_GunFeelSelfTest.Check(__this_01,fVar45 <= -0.5,pSVar37,pMVar19);
								if (__this_01.report != null) {
									System_Text_StringBuilder.AppendLine(__this_01.report,"2. Recoil per shot (peak muzzle rise / rearward shove / time back to half)");
									if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									this.__7__wrap6 = Wardraft_Dev_GunFeelSelfTest.Guns;
									func_0x026009b8(ppSVar31);
									uVar20 = 0;
									this.__7__wrap7 = 0;
									while( true ) {
										ppSVar31 = &this.__7__wrap6;
										pSVar24 = *ppSVar31;
										if (pSVar24 == null) break;
										uVar1 = (uint)pSVar24.Length;
										if ((int)uVar1 <= (int)uVar20) {
											*ppSVar31 = 0x0;
											func_0x026009b8(ppSVar31,0);
											if ((__this_01 != null) && (__this_01.RecoilResults != null)) {
												FUN_042e821c(&uStack_110,__this_01.RecoilResults,"Harrow12", Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>_get_Item__);
												fVar45 = (float)uStack_110;
												fVar48 = uStack_110._4_4_;
												fVar43 = uStack_100._4_4_;
												uStack_110._0_4_ = uStack_110._4_4_;
												pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
												pSVar37 = System_String.Format("Harrow two-handed peak rise {0:F1}° (want 20-30°)",pIVar6);
												Wardraft_Dev_GunFeelSelfTest.Check(__this_01,20.0 <= fVar48 && fVar48 <= 30.0,pSVar37,pMVar19);
												uStack_128 = CONCAT44(uStack_128._4_4_,fVar45);
												pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_128);
												pSVar37 = System_String.Format("Harrow one-handed peak rise {0:F1}° (want >= 45°)",pIVar6);
												Wardraft_Dev_GunFeelSelfTest.Check(__this_01,45.0 <= fVar45,pSVar37,pMVar19);
												uStack_110 = CONCAT44(uStack_110._4_4_,fVar43);
												pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
												pSVar37 = System_String.Format("Harrow two-handed recovery quick but noticeable (half in {0:F2} s)",pIVar6);
												Wardraft_Dev_GunFeelSelfTest.Check(__this_01,0.12 <= fVar43 && fVar43 <= 0.5,pSVar37,pMVar19);
												lVar5 = func_0x02600adc(string___TypeInfo,2);
												if (lVar5 != 0) {
													if (*(int *)(lVar5 + 0x18) == 0) goto code_r0x02980148;
													*(undefined8 *)(lVar5 + 0x20) = "MartenC5";
													func_0x026009b8((undefined8 *)(lVar5 + 0x20));
													if (*(uint *)(lVar5 + 0x18) < 2) goto code_r0x02980148;
													*(undefined8 *)(lVar5 + 0x28) = "Taiga39";
													func_0x026009b8((undefined8 *)(lVar5 + 0x28));
													if ((int)*(ulong *)(lVar5 + 0x18) < 1) goto code_r0x02980018;
													uVar42 = 0;
													uVar23 = *(ulong *)(lVar5 + 0x18) & 0xffffffff;
													goto code_r0x0297fdd8;
												}
											}
											break;
										}
										if (uVar1 <= uVar20) goto code_r0x02980148;
										ppSVar28 = &this._name_5__9;
										*ppSVar28 = pSVar24[(int)uVar20].Item1;
										func_0x026009b8(ppSVar28);
										pWVar22 =  func_0x02600c80(Wardraft_Dev_GunFeelSelfTest_<>c__DisplayClass30_0_TypeInfo);
										System_Object.ctor(pWVar22);
										this.__8__1 = pWVar22;
										func_0x026009b8(&this.__8__1,pWVar22);
										bVar3 = System_String.op_Equality(*ppSVar28,"TEC9");
										if ((!bVar3) && (bVar3 = System_String.op_Equality(*ppSVar28,"Glock"), !bVar3)) {
											pUVar27 = this._head_5__3;
											pWVar18 = this._hand_5__5;
											pWVar16 = Wardraft_Dev_GunFeelSelfTest_TypeInfo;
											if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
												pWVar16 = func_0x02600b6c();
											}
											pWVar39 = Wardraft_Dev_GunFeelSelfTest.Spawn(pWVar16,pUVar27,pWVar18,pMVar19);
											this._gun_5__10 = pWVar39;
											func_0x026009b8();
											pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar6,0.4);
											this.__2__current = pIVar6;
											func_0x026009b8(&this.__2__current,pIVar6);
											iVar21 = 9;
											goto code_r0x0297fb60;
										}
		code_r0x0297fbec:
										uVar20 = this.__7__wrap7 + 1;
										this.__7__wrap7 = uVar20;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 9:
			pWVar22 = this.__8__1;
			this.__1__state = -1;
			if (pWVar22 != null) {
				pWVar22.one = 0.0;
				pWVar22.kickOne = 0.0;
				pWVar22.halfOne = 0.0;
				pWVar22.two = 0.0;
				pWVar22.kickTwo = 0.0;
				pWVar22.halfTwo = 0.0;
				pWVar39 = this._gun_5__10;
				pWVar18 = this._hand_5__5;
				pSVar9 =  func_0x02600c80(System_Action<float,_float,_float>_TypeInfo);
				pWVar10 =  FUN_04440358(pSVar9,pWVar22, Method_Wardraft_Dev_GunFeelSelfTest_<>c__DisplayClass30_0_<Test>b__0__, 0);
				if (__this_01 != null) {
					pSVar11 = Wardraft_Dev_GunFeelSelfTest.MeasureShot(pWVar10,pWVar39,pWVar18,0x0, pSVar9,in_x5);
					this.__2__current = pSVar11;
					func_0x026009b8(&this.__2__current,pSVar11);
					iVar21 = 10;
					goto code_r0x0297fb60;
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			pWVar39 = this._gun_5__10;
			pWVar18 = this._hand_5__5;
			pWVar40 = this._support_5__6;
			pWVar22 = this.__8__1;
			pSVar9 =  func_0x02600c80(System_Action<float,_float,_float>_TypeInfo);
			pWVar10 =  FUN_04440358(pSVar9,pWVar22, Method_Wardraft_Dev_GunFeelSelfTest_<>c__DisplayClass30_0_<Test>b__1__,0);
			if (__this_01 != null) {
				pSVar11 = Wardraft_Dev_GunFeelSelfTest.MeasureShot(pWVar10,pWVar39,pWVar18,pWVar40,pSVar9,in_x5);
				this.__2__current = pSVar11;
				func_0x026009b8(&this.__2__current,pSVar11);
				iVar21 = 0xb;
				goto code_r0x0297fb60;
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (__this_01 != null) {
				pSVar35 = __this_01.RecoilResults;
				ppSVar28 = &this._name_5__9;
				pSVar37 = *ppSVar28;
				ppWVar34 = &this.__8__1;
				pWVar22 = *ppWVar34;
				if (pWVar22 != null) {
					uStack_128 = 0;
					uStack_120 = 0;
					pSStack_118 = 0x0;
					FUN_03d2577c(pWVar22.one,pWVar22.two,pWVar22.kickOne,pWVar22.kickTwo,pWVar22.halfOne, pWVar22.halfTwo,&uStack_128, Method_System_ValueTuple<float,_float,_float,_float,_float,_float>__ctor__);
					if (pSVar35 != null) {
						uStack_108 = uStack_120;
						uStack_110 = uStack_128;
						uStack_100 = pSStack_118;
						pMVar19 = Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>_set_Item__;
						FUN_042e829c(pSVar35,pSVar37,&uStack_110);
						ppWVar36 = &this._gun_5__10;
						if (*ppWVar36 != null) {
							pWVar41 = (*ppWVar36).data;
							pSVar38 = __this_01.report;
							pSVar4 = func_0x02600adc(object___TypeInfo,7);
							if (pSVar4 != null) {
								pSVar37 = *ppSVar28;
								if ((pSVar37 != null) && (lVar5 = func_0x02600b70(pSVar37,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
								if ((int)pSVar4.Length == 0) goto code_r0x02980148;
								pSVar4[0] = pSVar37;
								func_0x026009b8(pSVar4.m_Items,pSVar37);
								if (*ppWVar34 == null) break;
								uStack_110 = CONCAT44(uStack_110._4_4_,(*ppWVar34).one);
								pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
								if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
								if ((uint)pSVar4.Length < 2) goto code_r0x02980148;
								pSVar4[1] = pIVar6;
								func_0x026009b8(pSVar4.m_Items + 1,pIVar6);
								if (*ppWVar34 == null) break;
								fStack_c4 = (*ppWVar34).kickOne * 100.0;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_c4);
								if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
								if ((uint)pSVar4.Length < 3) goto code_r0x02980148;
								pSVar4[2] = pIVar6;
								func_0x026009b8(pSVar4.m_Items + 2,pIVar6);
								if (*ppWVar34 == null) break;
								fStack_c8 = (*ppWVar34).halfOne;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_c8);
								if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
								if ((uint)pSVar4.Length < 4) goto code_r0x02980148;
								pSVar4[3] = pIVar6;
								func_0x026009b8(pSVar4.m_Items + 3,pIVar6);
								if (*ppWVar34 == null) break;
								fStack_cc = (*ppWVar34).two;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_cc);
								if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
								if ((uint)pSVar4.Length < 5) goto code_r0x02980148;
								pSVar4[4] = pIVar6;
								func_0x026009b8(pSVar4.m_Items + 4,pIVar6);
								if (*ppWVar34 == null) break;
								fStack_d0 = (*ppWVar34).kickTwo * 100.0;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_d0);
								if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
								if ((uint)pSVar4.Length < 6) goto code_r0x02980148;
								pSVar4[5] = pIVar6;
								func_0x026009b8(pSVar4.m_Items + 5,pIVar6);
								if (*ppWVar34 == null) break;
								fStack_d4 = (*ppWVar34).halfTwo;
								pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_d4);
								if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
								if ((uint)pSVar4.Length < 7) goto code_r0x02980148;
								pSVar4[6] = pIVar6;
								func_0x026009b8(pSVar4.m_Items + 6,pIVar6);
								pSVar37 = System_String.Format("  {0,-9} one-handed {1,5:F1}° / {2:F1} cm / half in {3:F2} s | two-handed {4,5:F1}° / {5:F1} cm / half in {6:F2} s",pSVar4);
								pSVar4 = func_0x02600adc(object___TypeInfo,6);
								if (pWVar41 != null) {
									fStack_d8 = pWVar41.recoilPitch;
									pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_d8);
									if (pSVar4 != null) {
										if ((pIVar6 == null) || (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 != 0)) {
											if ((int)pSVar4.Length != 0) {
												pSVar4[0] = pIVar6;
												func_0x026009b8(pSVar4.m_Items,pIVar6);
												fStack_dc = pWVar41.recoilKickBack;
												pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_dc);
												if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
												if (1 < (uint)pSVar4.Length) {
													pSVar4[1] = pIVar6;
													func_0x026009b8(pSVar4.m_Items + 1,pIVar6);
													fStack_12c = pWVar41.recoilRecoverySpeed;
													pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_12c);
													if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar5 == 0)) goto code_r0x02980150;
													if (2 < (uint)pSVar4.Length) {
														pSVar4[2] = pIVar6;
														func_0x026009b8(pSVar4.m_Items + 2,pIVar6);
														fStack_130 = pWVar41.twoHandPitchMultiplier;
														pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_130);
														if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1). element_class), lVar5 == 0)) goto code_r0x02980150;
														if (3 < (uint)pSVar4.Length) {
															pSVar4[3] = pIVar6;
															func_0x026009b8(pSVar4.m_Items + 3,pIVar6);
															fStack_134 = pWVar41.twoHandKickMultiplier;
															pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_134);
															if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1). element_class), lVar5 == 0)) goto code_r0x02980150;
															if (4 < (uint)pSVar4.Length) {
																pSVar4[4] = pIVar6;
																func_0x026009b8(pSVar4.m_Items + 4,pIVar6);
																fStack_138 = pWVar41.twoHandRecoveryMultiplier;
																pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_138);
																if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1). element_class), lVar5 == 0)) goto code_r0x02980150;
																if (5 < (uint)pSVar4.Length) {
																	pSVar4[5] = pIVar6;
																	func_0x026009b8(pSVar4.m_Items + 5,pIVar6);
																	pSVar7 = System_String.Format("   (GunData pitch {0}°, kick {1} m, recovery {2}, 2H x{3} / x{4} / rec x{5})",pSVar4);
																	pSVar37 = System_String.Concat(pSVar37,pSVar7);
																	if (pSVar38 != null) {
																		pWVar18 = 0x0;
																		System_Text_StringBuilder.AppendLine(pSVar38,pSVar37);
																		pWVar39 = this._gun_5__10;
																		pWVar40 = this._hand_5__5;
																		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Dev_GunFeelSelfTest.Release(pWVar39,pWVar40,pWVar18,pMVar19);
																		*ppWVar34 = 0x0;
																		func_0x026009b8(ppWVar34,0);
																		*ppWVar36 = 0x0;
																		func_0x026009b8(ppWVar36,0);
																		*ppSVar28 = 0x0;
																		func_0x026009b8(ppSVar28,0);
																		goto code_r0x0297fbec;
																	}
																	break;
																}
															}
														}
													}
												}
											}
											goto code_r0x02980148;
										}
										goto code_r0x02980150;
									}
								}
							}
						}
					}
				}
			}
		}
		code_r0x0298014c:
		ThrowNullReferenceException();
		while( true ) {
			if (__this_01.RecoilResults == null) goto code_r0x0298014c;
			pIVar6 = *(Il2CppObject **)(lVar5 + 0x20 + uVar42 * 8);
			FUN_042e821c(&uStack_110,__this_01.RecoilResults,pIVar6, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>_get_Item__);
			if (fVar48 <= uStack_110._4_4_ * 1.8) {
				bVar3 = false;
			}
			else {
				if (__this_01.RecoilResults == null) goto code_r0x0298014c;
				FUN_042e821c(&uStack_110,__this_01.RecoilResults,pIVar6, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>_get_Item__);
				bVar3 = (float)uStack_110 * 1.5 < fVar45;
			}
			pSVar4 = func_0x02600adc(object___TypeInfo,5);
			if (pSVar4 == null) goto code_r0x0298014c;
			if ((pIVar6 != null) && (lVar13 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02980150;
			if ((int)pSVar4.Length == 0) goto code_r0x02980148;
			pSVar4[0] = pIVar6;
			func_0x026009b8(pSVar4.m_Items,pIVar6);
			uStack_128 = CONCAT44(uStack_128._4_4_,fVar48);
			pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_128);
			if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar4.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 2) goto code_r0x02980148;
			pSVar4[1] = pIVar14;
			func_0x026009b8(pSVar4.m_Items + 1,pIVar14);
			if (__this_01.RecoilResults == null) goto code_r0x0298014c;
			FUN_042e821c(&uStack_110,__this_01.RecoilResults,pIVar6, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>_get_Item__);
			fStack_c4 = uStack_110._4_4_;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar4.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 3) goto code_r0x02980148;
			pSVar4[2] = pIVar14;
			func_0x026009b8(pSVar4.m_Items + 2,pIVar14);
			fStack_c8 = fVar45;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_c8);
			if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar4.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 4) goto code_r0x02980148;
			pSVar4[3] = pIVar14;
			func_0x026009b8(pSVar4.m_Items + 3,pIVar14);
			if (__this_01.RecoilResults == null) goto code_r0x0298014c;
			FUN_042e821c(&uStack_110,__this_01.RecoilResults,pIVar6, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>_get_Item__);
			pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if ((pIVar6 != null) && (lVar13 = func_0x02600b70(pIVar6,(((pSVar4.obj).klass)._1).element_class), lVar13 == 0)) goto code_r0x02980150;
			if ((uint)pSVar4.Length < 5) goto code_r0x02980148;
			pSVar4[4] = pIVar6;
			func_0x026009b8(pSVar4.m_Items + 4,pIVar6);
			pSVar37 = System_String.Format("Harrow kicks clearly harder than the {0} ({1:F0}° vs {2:F0}° two-handed, {3:F0}° vs {4:F0}° one-handed)",pSVar4);
			Wardraft_Dev_GunFeelSelfTest.Check(__this_01,bVar3,pSVar37,pMVar19);
			uVar23 = (ulong)*(uint *)(lVar5 + 0x18);
			uVar42 = uVar42 + 1;
			if ((long)(int)*(uint *)(lVar5 + 0x18) <= (long)uVar42) break;
		code_r0x0297fdd8:
			if (uVar23 <= uVar42) goto code_r0x02980148;
		}
		code_r0x02980018:
		pWVar33 = this._tap_5__2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pWVar33);
		if (this._hand_5__5 != null) {
			pUVar15 =  UnityEngine_Component.get_gameObject(this._hand_5__5);
			UnityEngine_Object.Destroy(pUVar15);
			if (this._support_5__6 != null) {
				pUVar15 =  UnityEngine_Component.get_gameObject(this._support_5__6);
				UnityEngine_Object.Destroy(pUVar15);
				Wardraft_Weapons_LocalPlayerHead.Override = this._oldHead_5__4;
				func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
				pMVar19 = extraout_x1_01;
		code_r0x02980094:
				Wardraft_Dev_GunFeelSelfTest.Finish(__this_01,pMVar19);
				return false;
			}
		}
		goto code_r0x0298014c;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GunFeelSelfTest_<Test>d__30_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GunFeelSelfTest : MonoBehaviour // TypeDefIndex: 1014
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly PropertyInfo TriggerProperty; // 0x10
	private static readonly FieldInfo HandNodeField; // 0x18
	private static readonly FieldInfo ShotSourcesField; // 0x20
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private const string W = "Assets/Models/Weapons/";
	[TupleElementNames(new[] { "name", "path" })]
	private static readonly ValueTuple<string, string>[] Guns; // 0x28
	public readonly Dictionary<string, GunFeelSelfTest.Loudness> LoudnessResults; // 0x30
	[TupleElementNames(new[] { "one", "two", "kickOne", "kickTwo", "halfOne", "halfTwo" })]
	public readonly Dictionary<string, ValueTuple<float, float, float, float, float, float>> RecoilResults; // 0x38

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GunFeelSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GunFeelSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GunFeelSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GunFeelSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GunFeelSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GunFeelSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GunFeelSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GunFeelSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GunFeelSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GunFeelSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GunFeelSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GunFeelSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_GunFeelSelfTest.Test(this,method);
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
		Wardraft_Dev_GunFeelSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GunFeelSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GunFeelSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_GunFeelSelfTest_TypeInfo.static_fields;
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

	public static float LufsM(float[] s, int rate)
	{
		uint uVar1;
		ulonglong uVar2;
		System_Double_array *y;
		System_Double_array *y_00;
		System_Single_array *x;
		uint uVar3;
		ulong uVar4;
		long lVar5;
		int iVar6;
		ulong uVar7;
		double dVar8;
		double dVar9;
		double dVar10;

		if (s != null) {
			y = func_0x02600adc(double_.TypeInfo,(int)s.Length);
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GunFeelSelfTest_TypeInfo);
			}
			Wardraft_Dev_GunFeelSelfTest.Biquad(s,y,1.53512485958697,-2.69169618940638,1.19839281085285,-1.69065929318241, 0.73248077421585,method);
			y_00 = func_0x02600adc(double_.TypeInfo,(int)s.Length);
			x = func_0x02600adc(float_.TypeInfo,(int)s.Length);
			iVar6 = (int)s.Length;
			if (0 < iVar6) {
				if (y == null) goto LAB_0297c21c;
				uVar2 = y.Length;
				uVar4 = 0;
				do {
					if ((uint)uVar2 <= uVar4) {
		code_r0x0297c218:
						ThrowIndexOutOfRangeException();
					}
					if (x == null) goto LAB_0297c21c;
					if ((uint)x.Length <= uVar4) goto code_r0x0297c218;
					x[uVar4] = (float)y[uVar4];
					uVar4 = uVar4 + 1;
				} while ((long)uVar4 < (long)iVar6);
			}
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_GunFeelSelfTest.Biquad(x,y_00,1.0,-2.0,1.0,-1.99004745483398,0.99007225036621,method);
			uVar1 = 0x80000000;
			if ((float)rate * 0.4 != INFINITY) {
				uVar1 = (int)((float)rate * 0.4);
			}
			if ((int)s.Length < (int)uVar1) {
				dVar9 = 1e-12;
			}
			else {
				dVar9 = 1e-12;
				uVar3 = 0;
				do {
					uVar4 = (ulong)uVar3;
					if ((int)uVar1 < 1) {
						dVar10 = 0.0;
					}
					else {
						if (y_00 == null) goto LAB_0297c21c;
						lVar5 = uVar4 << 0x20;
						dVar10 = 0.0;
						uVar7 = (ulong)uVar1;
						do {
							if ((uint)y_00.Length <= uVar4) goto code_r0x0297c218;
							dVar8 = *(double *)((long)y_00.m_Items + (lVar5 >> 0x1d));
							lVar5 = lVar5 + 0x100000000;
							uVar7 = uVar7 - 1;
							uVar4 = uVar4 + 1;
							dVar10 = dVar10 + dVar8 * dVar8;
						} while (uVar7 != 0);
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar9 = System_Math.Max(dVar9,dVar10 / (double)(int)uVar1);
					uVar3 = uVar3 + rate / 10;
				} while ((int)(uVar3 + uVar1) <= (int)s.Length);
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar9 = (double)FUN_05699c20(dVar9);
			return (float)(dVar9 * 10.0 + -0.691);
		}
		LAB_0297c21c:
		ThrowNullReferenceException();
	}

	private static void Biquad(float[] x, double[] y, double b0, double b1, double b2, double a1, double a2)
	{
		uint uVar1;
		ulong uVar2;
		double dVar3;
		double dVar4;
		double dVar5;
		double dVar6;
		float fVar7;
		double dVar8;

		if (x != null) {
			uVar1 = (uint)x.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar2 = 0;
				dVar8 = 0.0;
				dVar4 = 0.0;
				dVar3 = 0.0;
				dVar6 = 0.0;
				do {
					dVar5 = dVar3;
					dVar3 = dVar8;
					if (uVar1 == uVar2) {
		LAB_0297c2c4:
						ThrowIndexOutOfRangeException();
					}
					if (y == null) goto LAB_0297c2c8;
					if ((uint)y.Length <= uVar2) goto LAB_0297c2c4;
					fVar7 = x[uVar2];
					dVar8 = ((dVar6 * b2 + dVar5 * b1 + (double)fVar7 * b0) - dVar3 * a1) - dVar4 * a2;
					y[uVar2] = dVar8;
					uVar2 = uVar2 + 1;
					dVar4 = dVar3;
					dVar3 = (double)fVar7;
					dVar6 = dVar5;
				} while ((long)(int)uVar1 != uVar2);
			}
			return;
		}
		LAB_0297c2c8:
		ThrowNullReferenceException();
	}

	private static float Db(float a)
	{
		float fVar1;

		if (a <= 1e-06) {
			a = 1e-06;
		}
		fVar1 = (float)func_0x05699bb0(a);
		return fVar1 * 20.0;
	}

	public static GunFeelSelfTest.Loudness Analyze(float[] s, int rate)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;
		uint uVar5;
		ulong uVar6;
		long lVar7;
		ulong uVar8;
		uint uVar9;
		uint uVar10;
		int iVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		double val1;
		float fVar15;
		double dVar16;
		Wardraft_Dev_GunFeelSelfTest_Loudness_o WVar17;

		uVar6 = s.Length;
		uVar5 = (uint)uVar6;
		if ((long)(uVar6 << 0x20) < 1) {
			uVar10 = 0xffffffff;
			fVar13 = 0.0;
		}
		else {
			uVar8 = 0;
			fVar13 = 0.0;
			uVar9 = 0xffffffff;
			do {
				if ((uVar6 & 0xffffffff) == uVar8) goto LAB_0297c5d8;
				fVar14 = s[uVar8];
				if (fVar13 <= fVar14) {
					fVar13 = fVar14;
				}
				uVar10 = (uint)uVar8;
				if (fVar14 <= 0.02 || -1 < (int)uVar9) {
					uVar10 = uVar9;
				}
				uVar8 = uVar8 + 1;
				uVar9 = uVar10;
			} while ((long)(int)uVar5 != uVar8);
		}
		uVar10 = uVar10 & ((int)uVar10 >> 0x1f ^ 0xffffffffU);
		uVar3 = (rate * 3) / 10;
		uVar9 = uVar5 - uVar10;
		if ((int)uVar3 <= (int)(uVar5 - uVar10)) {
			uVar9 = uVar3;
		}
		val1 = 0.0;
		fVar14 = 0.0;
		if (0 < (int)uVar9) {
			uVar8 = (ulong)uVar9;
			uVar3 = 0;
			if (uVar10 <= uVar5) {
				uVar3 = uVar5 - uVar10;
			}
			fVar14 = 0.0;
			uVar2 = uVar10;
			do {
				if (uVar3 <= uVar9 - 1) {
		LAB_0297c5d8:
					ThrowIndexOutOfRangeException();
				}
				lVar7 = (long)(int)uVar2;
				uVar8 = uVar8 - 1;
				uVar2 = uVar2 + 1;
				fVar14 = fVar14 + s[lVar7] * s[lVar7];
			} while (uVar8 != 0);
		}
		uVar3 = uVar10 + rate;
		iVar4 = rate / 0x14;
		if ((int)uVar3 <= (int)uVar5) {
			uVar5 = uVar3;
		}
		if ((int)(uVar10 + iVar4) <= (int)uVar5) {
			iVar11 = -uVar10;
			val1 = 0.0;
			do {
				dVar16 = 0.0;
				if (0x13 < rate) {
					uVar5 = (uint)uVar6;
					if ((uint)uVar6 <= uVar10) {
						uVar5 = uVar10;
					}
					dVar16 = 0.0;
					lVar7 = (long)iVar4;
					uVar2 = uVar10;
					do {
						if (uVar5 + iVar11 <= iVar4 - 1U) goto LAB_0297c5d8;
						lVar1 = (long)(int)uVar2;
						lVar7 = lVar7 + -1;
						uVar2 = uVar2 + 1;
						dVar16 = dVar16 + (double)(s[lVar1] * s[lVar1]);
					} while (lVar7 != 0);
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				val1 = System_Math.Max(val1,dVar16 / (double)iVar4);
				uVar5 = (uint)s.Length;
				uVar6 = (ulong)uVar5;
				uVar10 = uVar10 + rate / 0x50;
				if ((int)uVar3 <= (int)uVar5) {
					uVar5 = uVar3;
				}
				iVar11 = iVar11 - rate / 0x50;
			} while ((int)(uVar10 + iVar4) <= (int)uVar5);
		}
		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar15 = 1e-06;
		if ((int)uVar9 < 2) {
			uVar9 = 1;
		}
		if (fVar13 <= 1e-06) {
			fVar13 = fVar15;
		}
		fVar12 = (float)func_0x05699bb0(fVar13);
		fVar13 = SQRT(fVar14 / (float)(int)uVar9);
		if (SQRT(fVar14 / (float)(int)uVar9) <= 1e-06) {
			fVar13 = fVar15;
		}
		fVar14 = (float)func_0x05699bb0(fVar13);
		fVar13 = (float)SQRT(val1);
		if ((float)SQRT(val1) <= 1e-06) {
			fVar13 = fVar15;
		}
		fVar13 = (float)func_0x05699bb0(fVar13);
		fVar15 = Wardraft_Dev_GunFeelSelfTest.LufsM(s,rate,method);
		WVar17.rmsDb = fVar14 * 20.0;
		WVar17.peakDb = fVar12 * 20.0;
		WVar17.lufs = fVar15;
		WVar17.momentaryDb = fVar13 * 20.0;
		return WVar17;
	}

	private static GameObject Prefab(string path)
	{
		return 0x0;
	}

	[IteratorStateMachine(typeof(GunFeelSelfTest.<Test>d__30))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GunFeelSelfTest_<Test>d__30_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		Wardraft_Dev_GunFeelSelfTest_c *pWVar3;
		System_Text_StringBuilder_o *pSVar4;
		int iStack_24;

		pSVar4 = this.report;
		pSVar2 = "ALL PASSED";
		if (this.failures != 0) {
			iStack_24 = this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar4 != null) {
			System_Text_StringBuilder.AppendLine(pSVar4,pSVar2);
			pSVar4 = this.report;
			if (pSVar4 != null) {
				pSVar2 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GunFeelSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GunFeelSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_GunFeelSelfTest_TypeInfo.static_fields,pSVar2);
				iVar1 = this.failures;
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Dev_GunFeelSelfTest_TypeInfo;
				Wardraft_Dev_GunFeelSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Dev_GunFeelSelfTest_TypeInfo;
				}
				pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GunFeelSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static HandGrabber MakeHand(string name, XRNode node)
	{
		UnityEngine_GameObject_o *this;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		Il2CppObject *value;
		System_Reflection_FieldInfo_o *__this_01;
		int iStack_34;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if (this != null) {
			__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
			if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GunFeelSelfTest_TypeInfo);
			}
			__this_01 = Wardraft_Dev_GunFeelSelfTest.HandNodeField;
			iStack_34 = node;
			value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&iStack_34);
			if ((__this_01 != null) && (System_Reflection_FieldInfo.SetValue(__this_01,__this_00,value), __this_00 != null)) {
				UnityEngine_Behaviour.set_enabled(__this_00,false);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	private static Gun Spawn(string path, Transform head, HandGrabber hand)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_GameObject_o *this;
		System_Object_array *pSVar4;
		System_Type_o *pSVar5;
		System_String_o *a;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Interaction_Grabbable_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		ulong uVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;
		UnityEngine_Object_o *x;
		ulong uVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar12;

		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  UnityEngine_Object.Instantiate<object>(0x0, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if ((this != null) && (pSVar4 = UnityEngine_GameObject.GetComponents<object>(this, Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar4 != null)) {
			if (0 < (int)pSVar4.Length) {
				uVar9 = 0;
				uVar7 = pSVar4.Length & 0xffffffff;
				do {
					x = pSVar4[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						if ((x == null) || (pSVar5 = System_Object.GetType(x), pSVar5 == null)) goto LAB_0297cc48;
						a =  (*(pSVar5.klass.vtable)._24_unknown.methodPtr) (pSVar5,(pSVar5.klass.vtable)._24_unknown.method);
						bVar3 = System_String.op_Equality(a,"Wardraft.Network.Items");
						if (bVar3) {
							UnityEngine_Behaviour.set_enabled(x,false);
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar7 = (ulong)uVar1;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar1);
			}
			if ((hand != null) && (pUVar6 = UnityEngine_Component.get_transform(hand), head != null)) {
				UVar10 = UnityEngine_Transform.get_position(head);
				UVar12 = UnityEngine_Transform.get_rotation(head);
				UVar11.z = 0.3;
				UVar11.x = 0.22;
				UVar11.y = -0.28;
				UVar11 = UnityEngine_Quaternion.op_Multiply(UVar12,UVar11);
				UVar12 = UnityEngine_Transform.get_rotation(head);
				if (pUVar6 != null) {
					position.z = UVar10.z + UVar11.z;
					position.y = UVar10.y + UVar11.y;
					position.x = UVar10.x + UVar11.x;
					UnityEngine_Transform.SetPositionAndRotation(pUVar6,position,UVar12);
					__this_00 =  UnityEngine_GameObject.GetComponent<object>(this, Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
					pUVar6 = UnityEngine_GameObject.get_transform(this);
					__this_01 = UnityEngine_Component.get_transform(hand);
					if (((__this_01 != null) && (UVar10 = UnityEngine_Transform.get_position(__this_01), pUVar6 != null)) && (UnityEngine_Transform.set_position(pUVar6,UVar10), __this_00 != null)) {
						Wardraft_Interaction_Grabbable.BeginInteract(__this_00,hand);
						pMVar2 = Method_UnityEngine_GameObject_GetComponent<Gun>__;
						lVar8 = *(long *)(Method_UnityEngine_GameObject_GetComponent<Gun>__ + 0x38);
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
						pSVar5 = System_Type.GetTypeFromHandle(handle);
						FUN_0546355c(this,pSVar5,&stack0xffffffffffffffd8,0);
						return 0x0;
					}
				}
			}
		}
		LAB_0297cc48:
		ThrowNullReferenceException();
	}

	private static void Release(Gun gun, HandGrabber hand, HandGrabber support)
	{
		Il2CppObject *value;
		Wardraft_Interaction_Grabbable_o *this;
		UnityEngine_Object_o *obj;
		System_Reflection_PropertyInfo_o *__this_00;
		undefined4 uStack_24;

		if ((Wardraft_Dev_GunFeelSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Dev_GunFeelSelfTest.TriggerProperty;
		uStack_24 = 0;
		value = func_0x02600b74(float_TypeInfo,&uStack_24);
		if ((__this_00 != null) && (System_Reflection_PropertyInfo.SetValue(__this_00,hand,value), gun != null)) {
			this =  UnityEngine_Component.GetComponent<object>(gun, Method_UnityEngine_Component_GetComponent<Grabbable>__);
			if (this != null) {
				Wardraft_Interaction_Grabbable.EndInteract(this,hand,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
				obj =  UnityEngine_Component.get_gameObject(gun);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(obj);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GunFeelSelfTest.<MeasureShot>d__35))]
	private IEnumerator MeasureShot(Gun gun, HandGrabber hand, HandGrabber support, Action<float, float, float> result)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GunFeelSelfTest_<MeasureShot>d__35_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Weapons_Gun_o **)&__this_00[1].field_0x10 = gun;
		func_0x026009b8(&__this_00[1].field_0x10,gun);
		__this_00[2].klass = hand;
		func_0x026009b8(__this_00 + 2,hand);
		__this_00[1].monitor = support;
		func_0x026009b8(&__this_00[1].monitor,support);
		__this_00[2].monitor = result;
		func_0x026009b8(&__this_00[2].monitor,result);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_GunFeelSelfTest_Loudness>_TypeInfo,method);
		System_Collections_Generic_Dictionary<object,_GunFeelSelfTest_Loudness>.ctor(pSVar1, Method_System_Collections_Generic_Dictionary<string,_GunFeelSelfTest_Loudness>__ctor__);
		this.LoudnessResults = pSVar1;
		func_0x026009b8(&this.LoudnessResults,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_ValueTuple<float,_float,_float,_float,_float,_float>>.ctor(pSVar1, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<float,_float,_float,_float,_float,_float>>__ctor__);
		this.RecoilResults = pSVar1;
		func_0x026009b8(&this.RecoilResults,pSVar1);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Il2CppType *handle;
		System_Type_o *pSVar1;
		System_Reflection_PropertyInfo_o *pSVar2;
		System_Reflection_FieldInfo_o *pSVar3;
		System_ValueTuple_string__string__array *pSVar4;
		System_ValueTuple_string__string__array **ppSVar5;
		System_Reflection_PropertyInfo_o **ppSVar6;
		System_Reflection_FieldInfo_o **ppSVar7;
		System_ValueTuple_object__object__o SStack_90;
		System_ValueTuple_object__object__o SStack_80;
		System_ValueTuple_object__object__o SStack_70;
		System_ValueTuple_object__object__o SStack_60;
		System_ValueTuple_object__object__o SStack_50;

		Wardraft_Dev_GunFeelSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_GunFeelSelfTest_TypeInfo.static_fields,"");
		handle = Wardraft_Interaction_HandGrabber_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar1 != null) {
			pSVar2 = System_Type.GetProperty(pSVar1,"TriggerValue");
			ppSVar6 = &Wardraft_Dev_GunFeelSelfTest.TriggerProperty;
			*ppSVar6 = pSVar2;
			func_0x026009b8(ppSVar6,pSVar2);
			pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Interaction_HandGrabber_var);
			if (pSVar1 != null) {
				pSVar3 =  (*(pSVar1.klass.vtable)._87_unknown.methodPtr) (pSVar1,"handNode",0x24, (pSVar1.klass.vtable)._87_unknown.method);
				ppSVar7 = &Wardraft_Dev_GunFeelSelfTest.HandNodeField;
				*ppSVar7 = pSVar3;
				func_0x026009b8(ppSVar7,pSVar3);
				pSVar1 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Weapons_GunAudio_var);
				if (pSVar1 != null) {
					pSVar3 =  (*(pSVar1.klass.vtable)._87_unknown.methodPtr) (pSVar1,"shotSources",0x24, (pSVar1.klass.vtable)._87_unknown.method);
					ppSVar7 = &Wardraft_Dev_GunFeelSelfTest.ShotSourcesField;
					*ppSVar7 = pSVar3;
					func_0x026009b8(ppSVar7,pSVar3);
					pSVar4 =  func_0x02600adc(System_ValueTuple<string,_string>___TypeInfo,5);
					SStack_50.Item1 = 0x0;
					SStack_50.Item2 = 0x0;
					System_ValueTuple<object,_object>.ctor(&SStack_50,"Harrow12", "Assets/Models/Weapons/Harrow12/Prefabs/Harrow12.prefab", Method_System_ValueTuple<string,_string>__ctor__);
					if (pSVar4 != null) {
						if ((int)pSVar4.Length != 0) {
							pSVar4[0].Item2 = SStack_50.Item2;
							pSVar4[0].Item1 = SStack_50.Item1;
							func_0x026009b8(pSVar4.m_Items,0);
							SStack_60.Item1 = 0x0;
							SStack_60.Item2 = 0x0;
							System_ValueTuple<object,_object>.ctor(&SStack_60,"MartenC5", "Assets/Models/Weapons/MartenC5/Prefabs/MartenC5.prefab", Method_System_ValueTuple<string,_string>__ctor__);
							if (1 < (uint)pSVar4.Length) {
								pSVar4[1].Item2 = SStack_60.Item2;
								pSVar4[1].Item1 = SStack_60.Item1;
								func_0x026009b8(pSVar4.m_Items + 1,0);
								SStack_70.Item1 = 0x0;
								SStack_70.Item2 = 0x0;
								System_ValueTuple<object,_object>.ctor(&SStack_70,"Taiga39", "Assets/Models/Weapons/Taiga39/Prefabs/Taiga39.prefab", Method_System_ValueTuple<string,_string>__ctor__);
								if (2 < (uint)pSVar4.Length) {
									pSVar4[2].Item2 = SStack_70.Item2;
									pSVar4[2].Item1 = SStack_70.Item1;
									func_0x026009b8(pSVar4.m_Items + 2,0);
									SStack_80.Item1 = 0x0;
									SStack_80.Item2 = 0x0;
									System_ValueTuple<object,_object>.ctor(&SStack_80,"TEC9", "Assets/Models/Weapons/TEC9/Prefabs/TEC9.prefab", Method_System_ValueTuple<string,_string>__ctor__);
									if (3 < (uint)pSVar4.Length) {
										pSVar4[3].Item2 = SStack_80.Item2;
										pSVar4[3].Item1 = SStack_80.Item1;
										func_0x026009b8(pSVar4.m_Items + 3,0);
										SStack_90.Item1 = 0x0;
										SStack_90.Item2 = 0x0;
										System_ValueTuple<object,_object>.ctor(&SStack_90,"Glock", "Assets/PROTOTYPE GUN/Prefabs/Pistol.prefab", Method_System_ValueTuple<string,_string>__ctor__);
										if (4 < (uint)pSVar4.Length) {
											pSVar4[4].Item2 = SStack_90.Item2;
											pSVar4[4].Item1 = SStack_90.Item1;
											func_0x026009b8(pSVar4.m_Items + 4,0);
											ppSVar5 = &Wardraft_Dev_GunFeelSelfTest.Guns;
											*ppSVar5 = pSVar4;
											func_0x026009b8(ppSVar5,pSVar4);
											return;
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

