// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class ConsoleButton : MonoBehaviour // TypeDefIndex: 266
{
	// Fields
	[Tooltip("Cap radius (m) and how far its front face stands out of the rest point at rest (m).")]
	public float capRadius; // 0x20
	[Tooltip("Cap radius (m) and how far its front face stands out of the rest point at rest (m).")]
	public float capFront; // 0x24
	[Tooltip("Presses closer together than this are ignored (s).")]
	public float cooldown; // 0x28
	[Tooltip("Ignore presses while a trip (fade / session switch) runs.")]
	public bool blockWhileTravelling; // 0x2C
	[Tooltip("(gore_1119c, fix_1120b) Station keys on solid geometry: a FINGERTIP that came from ABOVE the cap presses it (at any speed: the path between frames is tested). A hand that touched a surface (palm push-off / landing) in the last 0.3 s never presses.")]
	public bool downPressOnly; // 0x2D
	[CompilerGenerated]
	private Action Pressed; // 0x30
	[CompilerGenerated]
	private float <LastPressTime>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <Presses>k__BackingField; // 0x3C
	[CompilerGenerated]
	private float <Depth01>k__BackingField; // 0x40
	public float TestHold; // 0x44
	public Nullable<Vector3> TestTip; // 0x48
	public bool TestHandTouching; // 0x58
	private Vector3 restLocal; // 0x5C
	private Vector3 restWorld; // 0x68
	private Vector3 axis; // 0x74
	private float depth; // 0x80
	private float shown; // 0x84
	private bool latched; // 0x88
	private bool swept; // 0x89
	private readonly Vector3[] prevTip; // 0x90
	private readonly bool[] hasPrev; // 0x98
	private readonly bool[] seen; // 0xA0
	private readonly bool[] armed; // 0xA8
	private readonly float[] lastTouch; // 0xB0
	private PlayerModelRig curRig; // 0xB8
	private bool curLeft; // 0xC0
	[CompilerGenerated]
	private int <Refused>k__BackingField; // 0xC4
	private float k; // 0xC8
	private float capR; // 0xCC
	private float capF; // 0xD0

	// Properties
	public float LastPressTime { get; set; }
	public int Presses { get; set; }
	public float Depth01 { get; set; }
	public int Refused { get; set; }

	// Methods

	[CompilerGenerated]
	public void add_Pressed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.Pressed;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.Pressed,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_Pressed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.Pressed;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.Pressed,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public float get_LastPressTime()
	{
		return this._LastPressTime_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastPressTime(float value)
	{
		this._LastPressTime_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Presses()
	{
		return this._Presses_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Presses(int value)
	{
		this._Presses_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_Depth01()
	{
		return this._Depth01_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Depth01(float value)
	{
		this._Depth01_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Refused()
	{
		return this._Refused_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Refused(int value)
	{
		this._Refused_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		float fVar5;
		float capRadius;
		UnityEngine_Vector3_o UVar6;

		pUVar2 = UnityEngine_Component.get_transform(this);
		capRadius = this.capRadius;
		fVar5 = this.capFront;
		if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_PressLabels_TypeInfo);
		}
		Wardraft_Interaction_PressLabels.Adopt(pUVar2,capRadius,fVar5);
		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			UVar6 = UnityEngine_Transform.get_localPosition(pUVar2);
			(this.restLocal).x = UVar6.x;
			(this.restLocal).y = UVar6.y;
			(this.restLocal).z = UVar6.z;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar6 = UnityEngine_Transform.get_position(pUVar2);
				(this.restWorld).x = UVar6.x;
				(this.restWorld).y = UVar6.y;
				(this.restWorld).z = UVar6.z;
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					UVar6 = UnityEngine_Transform.get_forward(pUVar2);
					(this.axis).x = UVar6.x;
					(this.axis).y = UVar6.y;
					(this.axis).z = UVar6.z;
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 != null) {
						pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
						fVar5 = 1.0;
						if (bVar1) {
							pUVar2 = UnityEngine_Component.get_transform(this);
							if ((pUVar2 == null) || (pUVar2 = UnityEngine_Transform.get_parent(pUVar2), pUVar2 == null)) goto LAB_02cad08c;
							UVar6 = UnityEngine_Transform.get_lossyScale(pUVar2);
							fVar5 = UVar6.x;
							if (UVar6.x <= 0.05) {
								fVar5 = 0.05;
							}
						}
						uVar3 = this.capRadius;
						uVar4 = this.capFront;
						this.k = fVar5;
						this.capR = (float)uVar3 * fVar5;
						this.capF = (float)uVar4 * fVar5;
						return;
					}
				}
			}
		}
		LAB_02cad08c:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		Wardraft_Maps_DoorSettings_o *s;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		MethodInfo *in_x2;
		System_Action_o *pSVar4;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		Wardraft_Interaction_HandGrabber_o *unaff_d14;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar11;

		s = Wardraft_Maps_DoorSettings.Get();
		fVar9 = this.TestHold;
		this.swept = false;
		if (0.0 <= fVar9) {
			if (s != null) {
				fVar5 = s.buttonTravel;
				this._Depth01_k__BackingField = fVar9;
				pUVar2 = UnityEngine_Component.get_transform(this);
				fVar7 = (this.restLocal).x;
				fVar8 = (this.restLocal).y;
				fVar6 = (this.restLocal).z;
				pUVar3 = UnityEngine_Component.get_transform(this);
				if (pUVar3 != null) {
					UVar11 = UnityEngine_Transform.get_localRotation(pUVar3);
					UVar10 = UnityEngine_Quaternion.op_Multiply(UVar11,UnityEngine_Vector3.forwardVector);
					if (pUVar2 != null) {
						fVar9 = fVar9 * fVar5;
						fVar5 = fVar9 / this.k;
						value.z = fVar6 - UVar10.z * fVar5;
						value.y = fVar8 - UVar10.y * fVar5;
						value.x = fVar7 - UVar10.x * fVar5;
						UnityEngine_Transform.set_localPosition(pUVar2,value);
						this.shown = fVar9;
						return;
					}
				}
			}
			goto LAB_02cad3d0;
		}
		fVar5 = Wardraft_CargoPlane_ConsoleButton.PushDepth(this,s,in_x2);
		fVar6 = UnityEngine_Time.get_deltaTime();
		fVar7 = this.depth;
		fVar9 = fVar5;
		if (fVar5 <= fVar7) {
			if (s == null) goto LAB_02cad3d0;
			fVar6 = (float)NEON_fminnm(fVar6,0x3d4ccccd);
			fVar8 = fVar6 * s.buttonReturnSpeed;
			fVar9 = fVar8;
			if (fVar5 - fVar7 < 0.0) {
				fVar9 = -(fVar6 * s.buttonReturnSpeed);
			}
			fVar9 = fVar7 + fVar9;
			if (ABS(fVar5 - fVar7) <= fVar8) {
				fVar9 = fVar5;
			}
		}
		this.depth = fVar9;
		if (this.swept == false) {
			if (s == null) goto LAB_02cad3d0;
		}
		else {
			if (s == null) goto LAB_02cad3d0;
			if (fVar9 <= s.buttonTravel) {
				fVar9 = s.buttonTravel;
			}
			this.depth = fVar9;
		}
		fVar6 = s.buttonTravel;
		if (fVar6 <= fVar9) {
			fVar9 = fVar6;
		}
		fVar7 = 0.0;
		if ((0.0 < fVar6) && (fVar7 = 0.0, 0.0 <= fVar9 / fVar6)) {
			fVar7 = fVar9 / fVar6;
		}
		this._Depth01_k__BackingField = fVar7;
		if (0.0002 < ABS(fVar9 - this.shown)) {
			this.shown = fVar9;
			pUVar2 = UnityEngine_Component.get_transform(this);
			fVar6 = (this.restLocal).x;
			fVar8 = (this.restLocal).y;
			fVar7 = (this.restLocal).z;
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 == null) {
		LAB_02cad3d0:
				ThrowNullReferenceException();
			}
			UVar11 = UnityEngine_Transform.get_localRotation(pUVar3);
			UVar10 = UnityEngine_Quaternion.op_Multiply(UVar11,UnityEngine_Vector3.forwardVector);
			if (pUVar2 == null) goto LAB_02cad3d0;
			fVar9 = fVar9 / this.k;
			value_00.z = fVar7 - UVar10.z * fVar9;
			value_00.y = fVar8 - UVar10.y * fVar9;
			value_00.x = fVar6 - UVar10.x * fVar9;
			UnityEngine_Transform.set_localPosition(pUVar2,value_00);
		}
		if (this.latched == false) {
			if ((s.pressDepth <= fVar5) || (this.swept != false)) {
				this.latched = true;
				fVar9 = UnityEngine_Time.get_unscaledTime();
				if (fVar9 - this._LastPressTime_k__BackingField < this.cooldown) {
					return;
				}
				if (this.blockWhileTravelling != false) {
					method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy(method_00);
					if (bVar1) {
						return;
					}
				}
				fVar9 = UnityEngine_Time.get_unscaledTime();
				this._LastPressTime_k__BackingField = fVar9;
				this._Presses_k__BackingField = this._Presses_k__BackingField + 1;
				if (s != null) {
					Wardraft_Audio_SfxPool.Play(s.buttonClick,this.restWorld,1.0,5);
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Interaction_HandGrabber.All;
					if (__this_00 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&stack0xffffffffffffff88, __this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
						fVar9 = 3.4028235e+38;
						__this_01 = 0x0;
						while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &stack0xffffffffffffffa0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(unaff_d14,null);
							if (!bVar1) {
								pUVar2 = UnityEngine_Component.get_transform(unaff_d14);
								UVar10 = UnityEngine_Transform.get_position(pUVar2);
								fVar5 = UVar10.x - (this.restWorld).x;
								fVar6 = UVar10.y - (this.restWorld).y;
								fVar7 = UVar10.z - (this.restWorld).z;
								fVar5 = fVar5 * fVar5 + fVar6 * fVar6 + fVar7 * fVar7;
								if (fVar5 < fVar9) {
									fVar9 = fVar5;
									__this_01 = unaff_d14;
								}
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&stack0xffffffffffffffa0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
						if (bVar1) {
							if (__this_01 == null) goto LAB_02cade78;
							Wardraft_Interaction_HandGrabber.Haptic(__this_01,s.hapticAmplitude,s.hapticDuration);
						}
						pSVar4 = this.Pressed;
						if (pSVar4 == null) {
							return;
						}
						(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
						return;
					}
				}
		LAB_02cade78:
				ThrowNullReferenceException();
			}
		}
		else if ((fVar5 <= s.releaseDepth) && (this.swept == false)) {
			this.latched = false;
		}
		return;
	}

	private void Press(DoorSettings s)
	{
		Il2CppObject *x;
		bool bVar1;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_Action_o *pSVar2;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		fVar3 = UnityEngine_Time.get_unscaledTime();
		if (fVar3 - this._LastPressTime_k__BackingField < this.cooldown) {
			return;
		}
		if (this.blockWhileTravelling != false) {
			method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy(method_00);
			if (bVar1) {
				return;
			}
		}
		fVar3 = UnityEngine_Time.get_unscaledTime();
		this._LastPressTime_k__BackingField = fVar3;
		this._Presses_k__BackingField = this._Presses_k__BackingField + 1;
		if (s != null) {
			Wardraft_Audio_SfxPool.Play(s.buttonClick,this.restWorld,1.0,5);
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Interaction_HandGrabber.All;
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._list = SStack_78._list;
				SStack_60._current = SStack_78._current;
				fVar3 = 3.4028235e+38;
				__this_02 = 0x0;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_60._current, bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar1) {
						if (x == null)
						{
							ThrowNullReferenceException();
						}
						__this_01 = UnityEngine_Component.get_transform(x);
						UVar7 = UnityEngine_Transform.get_position(__this_01);
						fVar4 = UVar7.x - (this.restWorld).x;
						fVar5 = UVar7.y - (this.restWorld).y;
						fVar6 = UVar7.z - (this.restWorld).z;
						fVar4 = fVar4 * fVar4 + fVar5 * fVar5 + fVar6 * fVar6;
						if (fVar4 < fVar3) {
							fVar3 = fVar4;
							__this_02 = x;
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
				if (bVar1) {
					if (__this_02 == null) goto LAB_02cade78;
					Wardraft_Interaction_HandGrabber.Haptic(__this_02,s.hapticAmplitude,s.hapticDuration);
				}
				pSVar2 = this.Pressed;
				if (pSVar2 == null) {
					return;
				}
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
				return;
			}
		}
		LAB_02cade78:
		ThrowNullReferenceException();
	}

	private float PushDepth(DoorSettings s)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_CargoPlane_PlaneButton_c *method_00;
		Wardraft_Player_FingerCurl_o *pWVar4;
		MethodInfo *in_x3;
		UnityEngine_Transform_array **ppUVar5;
		ulong uVar6;
		ulonglong uVar7;
		System_Boolean_array *pSVar8;
		long lVar9;
		long lVar10;
		System_Boolean_array *pSVar11;
		int iVar12;
		Wardraft_Combat_CombatNetwork_o *pWVar13;
		System_Single_array *pSVar14;
		GorillaLocomotion_Player_o *x;
		int slot;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_Transform_array *pUVar16;
		UnityEngine_Transform_o *pUVar17;
		int iVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		Wardraft_Player_PlayerModelRig_o *pWStack_b0;

		pSVar8 = this.seen;
		if (pSVar8 == null) goto LAB_02cadbe8;
		uVar1 = (uint)pSVar8.Length;
		if (0 < (long)((ulong)uVar1 << 0x20)) {
			uVar6 = 0;
			do {
				if (uVar1 <= uVar6) goto LAB_02cadbe4;
				pSVar8[uVar6] = false;
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		x = GorillaLocomotion_Player._instance;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar13 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((this.TestTip).hasValue != false) {
			if (this.TestHandTouching != false) {
				pSVar14 = this.lastTouch;
				fVar19 = UnityEngine_Time.get_unscaledTime();
				if (pSVar14 == null) goto LAB_02cadbe8;
				if ((int)pSVar14.Length == 0) goto LAB_02cadbe4;
				pSVar14[0] = fVar19;
			}
			this.curRig = 0x0;
			func_0x026009b8(&this.curRig,0);
			if (this.downPressOnly == false) {
		LAB_02cad5d4:
				UVar27 = System_Nullable<Vector3>.get_Value(&this.TestTip, Method_System_Nullable<Vector3>_get_Value__);
				fVar19 = Wardraft_CargoPlane_ConsoleButton.Sample(this,0,UVar27,s,in_x3);
			}
			else {
				fVar19 = UnityEngine_Time.get_unscaledTime();
				pSVar14 = this.lastTouch;
				if (pSVar14 == null) goto LAB_02cadbe8;
				if ((int)pSVar14.Length == 0) goto LAB_02cadbe4;
				if (0.3 <= fVar19 - pSVar14[0]) goto LAB_02cad5d4;
				pSVar8 = this.hasPrev;
				if (pSVar8 == null) goto LAB_02cadbe8;
				if ((int)pSVar8.Length == 0) {
		LAB_02cadbe4:
					ThrowIndexOutOfRangeException();
				}
				pSVar8[0] = false;
				pSVar8 = this.armed;
				if (pSVar8 == null) goto LAB_02cadbe8;
				if ((int)pSVar8.Length == 0) goto LAB_02cadbe4;
				pSVar8[0] = false;
				fVar19 = 0.0;
				this._Refused_k__BackingField = this._Refused_k__BackingField + 1;
			}
			if (this.seen != null) {
				uVar7 = this.seen.Length;
				if ((long)(uVar7 << 0x20) < 0x100000001) {
					return fVar19;
				}
				pSVar8 = this.hasPrev;
				lVar10 = 0x21;
				while (pSVar8 != null) {
					if ((ulong)(uint)pSVar8.Length <= lVar10 - 0x20U) goto LAB_02cadbe4;
					lVar9 = lVar10 + -0x1f;
					pSVar8[lVar10 + -0x20] = false;
					lVar10 = lVar10 + 1;
					if ((int)uVar7 <= lVar9) {
						return fVar19;
					}
				}
			}
			goto LAB_02cadbe8;
		}
		fVar19 = (this.restWorld).x;
		fVar21 = (this.restWorld).y;
		fVar22 = (this.restWorld).z;
		fVar23 = (this.axis).x;
		fVar24 = (this.axis).y;
		fVar25 = (this.axis).z;
		fVar26 = this.capF;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		fVar20 = 0.0;
		if ((bVar3) && ((fVar20 = 0.0, pWVar13 == 0x0 || (pWVar13._LocalDead_k__BackingField == false)))) {
			if (x == null) goto LAB_02cadbe8;
			pUVar15 = x.leftHandFollower;
			pUVar17 = x.rightHandFollower;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = fVar19 + fVar23 * fVar26;
			fVar21 = fVar21 + fVar24 * fVar26;
			fVar22 = fVar22 + fVar25 * fVar26;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar3) {
				if (pUVar15 == null) goto LAB_02cadbe8;
				UVar27 = UnityEngine_Transform.get_position(pUVar15);
				fVar23 = UVar27.x - fVar19;
				fVar24 = UVar27.y - fVar21;
				fVar25 = UVar27.z - fVar22;
				if (1.0 <= fVar25 * fVar25 + fVar23 * fVar23 + fVar24 * fVar24) goto LAB_02cad724;
		LAB_02cad78c:
				method_00 = Wardraft_CargoPlane_PlaneButton_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pWStack_b0 = Wardraft_CargoPlane_PlaneButton.LocalRig(method_00);
			}
			else {
		LAB_02cad724:
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
				pWStack_b0 = 0x0;
				if (bVar3) {
					if (pUVar17 == null) goto LAB_02cadbe8;
					UVar27 = UnityEngine_Transform.get_position(pUVar17);
					fVar23 = UVar27.x - fVar19;
					fVar24 = UVar27.y - fVar21;
					fVar25 = UVar27.z - fVar22;
					pWStack_b0 = 0x0;
					if (fVar25 * fVar25 + fVar23 * fVar23 + fVar24 * fVar24 < 1.0) goto LAB_02cad78c;
				}
			}
			if (this.downPressOnly != false) {
				uVar6 = 0;
				bVar3 = true;
				do {
					bVar2 = bVar3;
					if (bVar2) {
						if ((x.wasLeftHandTouching != false) || ((x.leftGripAnchor).hasValue != false)) goto LAB_02cad7e8;
					}
					else {
						if ((x.wasRightHandTouching == false) && ((x.rightGripAnchor).hasValue == false)) break;
		LAB_02cad7e8:
						pSVar14 = this.lastTouch;
						fVar23 = UnityEngine_Time.get_unscaledTime();
						if (pSVar14 == null) goto LAB_02cadbe8;
						if ((uint)pSVar14.Length <= uVar6) goto LAB_02cadbe4;
						pSVar14[uVar6] = fVar23;
					}
					uVar6 = 1;
					bVar3 = false;
				} while (bVar2);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWStack_b0,null);
			if (bVar3) {
				if (pWStack_b0 == null) goto LAB_02cadbe8;
				uVar6 = 0;
				fVar20 = 0.0;
				iVar18 = 1;
				do {
					pWVar4 = Wardraft_Player_PlayerModelRig.Fingers(pWStack_b0,uVar6 == 0);
					if (pWVar4 != null) {
						if (this.downPressOnly != false) {
							fVar23 = UnityEngine_Time.get_unscaledTime();
							pSVar14 = this.lastTouch;
							if (pSVar14 == null) goto LAB_02cadbe8;
							if ((uint)pSVar14.Length <= uVar6) goto LAB_02cadbe4;
							if (fVar23 - pSVar14[uVar6] < 0.3) {
								if (0.5 < this._Depth01_k__BackingField) {
									this._Refused_k__BackingField = this._Refused_k__BackingField + 1;
								}
								goto LAB_02cadb44;
							}
						}
						iVar12 = 0;
						slot = iVar18;
						do {
							if ((uVar6 != 1) || (iVar12 == 0)) {
								ppUVar5 = &pWVar4.index;
								if ((iVar12 != 0) && (ppUVar5 = &pWVar4.grip, iVar12 == 1)) {
									ppUVar5 = &pWVar4.thumb;
								}
								pUVar16 = *ppUVar5;
								if ((pUVar16 != null) && (uVar7 = pUVar16.Length, uVar7 != 0)) {
									if ((int)uVar7 == 0) goto LAB_02cadbe4;
									pUVar15 = *(UnityEngine_Transform_o **) ((long)pUVar16.m_Items + ((long)((uVar7 << 0x20) + -0x100000000) >> 0x1d));
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar15,null);
									if (!bVar3) {
										if (pUVar15 == null) goto LAB_02cadbe8;
										UVar27 = UnityEngine_Transform.get_position(pUVar15);
										fVar23 = UVar27.x - fVar19;
										fVar24 = UVar27.y - fVar21;
										fVar25 = UVar27.z - fVar22;
										if (fVar25 * fVar25 + fVar23 * fVar23 + fVar24 * fVar24 <= 0.25) {
											if ((int)pUVar16.Length < 2) {
												pUVar17 = 0x0;
											}
											else {
												pUVar17 = *(UnityEngine_Transform_o **) ((long)pUVar16.m_Items + ((long)((pUVar16.Length << 0x20) + -0x200000000) >> 0x1d));
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = UnityEngine_Object.op_Inequality(pUVar17,null);
											UVar27 = UnityEngine_Transform.get_position(pUVar15);
											fVar25 = UVar27.z;
											fVar24 = UVar27.y;
											fVar23 = UVar27.x;
											if (bVar3) {
												UVar27 = UnityEngine_Transform.get_position(pUVar15);
												if (pUVar17 == null) goto LAB_02cadbe8;
												UVar28 = UnityEngine_Transform.get_position(pUVar17);
												fVar23 = fVar23 + (UVar27.x - UVar28.x) * 0.85;
												fVar24 = fVar24 + (UVar27.y - UVar28.y) * 0.85;
												fVar25 = fVar25 + (UVar27.z - UVar28.z) * 0.85;
											}
											this.curRig = pWStack_b0;
											func_0x026009b8(&this.curRig);
											this.curLeft = uVar6 == 0;
											UVar27.y = fVar24;
											UVar27.x = fVar23;
											UVar27.z = fVar25;
											fVar26 = Wardraft_CargoPlane_ConsoleButton.Sample(this,slot + -1,UVar27,s,in_x3);
											if (fVar20 <= fVar26) {
												fVar20 = fVar26;
											}
											UVar27 = UnityEngine_Transform.get_position(pUVar15);
											UVar28.x = UVar27.x + (fVar23 - UVar27.x) * 0.5;
											UVar28.y = UVar27.y + (fVar24 - UVar27.y) * 0.5;
											UVar28.z = UVar27.z + (fVar25 - UVar27.z) * 0.5;
											fVar23 = Wardraft_CargoPlane_ConsoleButton.Sample(this,slot,UVar28,s,in_x3);
											if (fVar20 <= fVar23) {
												fVar20 = fVar23;
											}
										}
									}
								}
							}
							iVar12 = iVar12 + 1;
							slot = slot + 2;
						} while (iVar12 != 3);
					}
		LAB_02cadb44:
					uVar6 = uVar6 + 1;
					iVar18 = iVar18 + 6;
				} while (uVar6 != 2);
			}
		}
		pSVar8 = this.seen;
		if (pSVar8 != null) {
			uVar1 = (uint)pSVar8.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				lVar10 = 0x20;
				do {
					if ((ulong)uVar1 <= lVar10 - 0x20U) goto LAB_02cadbe4;
					if (pSVar8[lVar10 + -0x20] == false) {
						pSVar11 = this.hasPrev;
						if (pSVar11 == null) goto LAB_02cadbe8;
						if ((ulong)(uint)pSVar11.Length <= lVar10 - 0x20U) goto LAB_02cadbe4;
						pSVar11[lVar10 + -0x20] = false;
					}
					lVar9 = lVar10 + -0x1f;
					lVar10 = lVar10 + 1;
				} while (lVar9 < (int)uVar1);
			}
			return fVar20;
		}
		LAB_02cadbe8:
		ThrowNullReferenceException();
	}

	private float Sample(int slot, Vector3 p, DoorSettings s)
	{
		bool bVar1;
		System_Boolean_array *pSVar2;
		UnityEngine_Vector3_array *pUVar3;
		Wardraft_Player_PlayerModelRig_o *pWVar4;
		float fVar5;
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
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o tip;

		fVar7 = p.z;
		fVar6 = p.y;
		fVar5 = p.x;
		if (s == null) goto LAB_02cae508;
		fVar8 = (this.axis).x;
		fVar10 = this.capF;
		fVar12 = (this.axis).y;
		fVar14 = (this.axis).z;
		fVar20 = (this.restWorld).x + fVar8 * fVar10;
		fVar18 = (this.restWorld).y + fVar12 * fVar10;
		fVar10 = (this.restWorld).z + fVar14 * fVar10;
		fVar19 = s.fingertipRadius;
		fVar21 = fVar14 * (fVar7 - fVar10) + fVar8 * (fVar5 - fVar20) + fVar12 * (fVar6 - fVar18);
		fVar17 = (fVar5 - fVar20) - fVar8 * fVar21;
		fVar12 = (fVar6 - fVar18) - fVar12 * fVar21;
		fVar8 = (fVar7 - fVar10) - fVar14 * fVar21;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar14 = this.capR;
		fVar8 = SQRT(fVar8 * fVar8 + fVar17 * fVar17 + fVar12 * fVar12);
		if (this.downPressOnly != false) {
			fVar12 = fVar19 + fVar14;
			if (fVar12 * 1.5 < fVar8) {
		LAB_02cae140:
				pSVar2 = this.armed;
				if (pSVar2 == null) goto LAB_02cae508;
				if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cae50c;
				pSVar2[slot] = false;
			}
			else {
				pSVar2 = this.hasPrev;
				if (pSVar2 == null) goto LAB_02cae508;
				if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cae50c;
				if (pSVar2[slot] == false) goto LAB_02cae140;
			}
			if ((fVar19 * 0.5 < fVar21) && (fVar8 <= fVar12)) {
				pSVar2 = this.armed;
				if (pSVar2 == null) goto LAB_02cae508;
				if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cae50c;
				pSVar2[slot] = true;
			}
		}
		fVar17 = 0.0;
		fVar12 = 0.0;
		if (fVar8 <= fVar19 * 0.6 + fVar14) {
			fVar12 = fVar17;
			if (this.downPressOnly != false) {
				pSVar2 = this.armed;
				if (pSVar2 == null) goto LAB_02cae508;
				if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cae50c;
				if (pSVar2[slot] == false) goto LAB_02cae294;
			}
			fVar8 = fVar19 - fVar21;
			if ((0.0 < fVar8) && (fVar8 <= this.capF + 0.05)) {
				pWVar4 = this.curRig;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar4,null);
				if (!bVar1) {
					pWVar4 = this.curRig;
					bVar1 = this.curLeft;
					if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Player_VisibleHands.TipReachable(pWVar4,bVar1 != false,p,0.045);
					if (!bVar1) goto LAB_02cae294;
				}
				fVar12 = fVar8;
			}
		}
		LAB_02cae294:
		pSVar2 = this.seen;
		if (pSVar2 == null) goto LAB_02cae508;
		if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cae50c;
		pSVar2[slot] = true;
		pSVar2 = this.hasPrev;
		if (pSVar2 == null) goto LAB_02cae508;
		if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cae50c;
		if (pSVar2[slot] == false) goto LAB_02cae498;
		pUVar3 = this.prevTip;
		if (pUVar3 == null) goto LAB_02cae508;
		if ((uint)pUVar3.Length <= (uint)slot) goto LAB_02cae50c;
		fVar9 = pUVar3[slot].x;
		fVar11 = pUVar3[slot].y;
		fVar8 = (this.axis).x;
		fVar14 = (this.axis).y;
		fVar13 = pUVar3[slot].z;
		fVar17 = (this.axis).z;
		fVar15 = (fVar13 - fVar10) * fVar17 + (fVar9 - fVar20) * fVar8 + (fVar11 - fVar18) * fVar14;
		if ((fVar19 < fVar15) && (fVar16 = fVar19 - s.pressDepth, fVar21 <= fVar16)) {
			fVar21 = (fVar15 - fVar16) / (fVar15 - fVar21);
			fVar9 = fVar9 + (fVar5 - fVar9) * fVar21;
			fVar11 = fVar11 + (fVar6 - fVar11) * fVar21;
			fVar13 = fVar13 + (fVar7 - fVar13) * fVar21;
			fVar20 = fVar9 - fVar20;
			fVar18 = fVar11 - fVar18;
			fVar10 = fVar13 - fVar10;
			fVar21 = fVar17 * fVar10 + fVar8 * fVar20 + fVar14 * fVar18;
			fVar20 = fVar20 - fVar8 * fVar21;
			fVar18 = fVar18 - fVar14 * fVar21;
			fVar10 = fVar10 - fVar17 * fVar21;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (SQRT(fVar10 * fVar10 + fVar20 * fVar20 + fVar18 * fVar18) <= fVar19 * 0.6 + this.capR) {
				pWVar4 = this.curRig;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar4,null);
				if (!bVar1) {
					pWVar4 = this.curRig;
					bVar1 = this.curLeft;
					if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					tip.y = fVar11;
					tip.x = fVar9;
					tip.z = fVar13;
					bVar1 = Wardraft_Player_VisibleHands.TipReachable(pWVar4,bVar1 != false,tip,0.045);
					if (!bVar1) goto LAB_02cae498;
				}
				this.swept = true;
			}
		}
		LAB_02cae498:
		pUVar3 = this.prevTip;
		if (pUVar3 == null) {
		LAB_02cae508:
			ThrowNullReferenceException();
		}
		if ((uint)slot < (uint)pUVar3.Length) {
			pUVar3[slot].x = fVar5;
			pUVar3[slot].y = fVar6;
			pUVar3[slot].z = fVar7;
			pSVar2 = this.hasPrev;
			if (pSVar2 == null) goto LAB_02cae508;
			if ((uint)slot < (uint)pSVar2.Length) {
				pSVar2[slot] = true;
				return fVar12;
			}
		}
		LAB_02cae50c:
		ThrowIndexOutOfRangeException();
	}

	public void .ctor()
	{
		int iVar1;
		UnityEngine_Vector3_array *pUVar2;
		System_Boolean_array *pSVar3;
		System_Single_array *pSVar4;

		this.cooldown = 0.15;
		this.blockWhileTravelling = true;
		this._LastPressTime_k__BackingField = -10.0;
		this.TestHold = -1.0;
		this.capRadius = 0.034;
		this.capFront = 0.016;
		this.shown = -1.0;
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
		this.prevTip = pUVar2;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(bool___TypeInfo,0xc);
		this.hasPrev = pSVar3;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(bool___TypeInfo,0xc);
		this.seen = pSVar3;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(bool___TypeInfo,0xc);
		this.armed = pSVar3;
		func_0x026009b8();
		pSVar4 = func_0x02600adc(float___TypeInfo,2);
		if (pSVar4 != null) {
			iVar1 = (int)pSVar4.Length;
			if ((iVar1 != 0) && (pSVar4[0] = -10.0, iVar1 != 1)) {
				pSVar4[1] = -10.0;
				this.lastTouch = pSVar4;
				func_0x026009b8();
				this.k = 1.0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

