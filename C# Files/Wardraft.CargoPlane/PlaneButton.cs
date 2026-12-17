// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public class PlaneButton : MonoBehaviour // TypeDefIndex: 282
{
	// Fields
	[Tooltip("Cap radius (m) and how far its front face stands out at rest (m).")]
	public float capRadius; // 0x20
	[Tooltip("Cap radius (m) and how far its front face stands out at rest (m).")]
	public float capFront; // 0x24
	[Tooltip("Presses closer together than this are ignored (s).")]
	public float cooldown; // 0x28
	[Tooltip("Ignore presses while a trip (fade / session switch) runs.")]
	public bool blockWhileTravelling; // 0x2C
	[CompilerGenerated]
	private Action Pressed; // 0x30
	public bool Interactable; // 0x38
	private Vector3 restLocal; // 0x3C
	private float depth; // 0x48
	private float shown; // 0x4C
	private float lastPress; // 0x50
	private bool latched; // 0x54
	private bool swept; // 0x55
	private readonly Vector3[] prevP; // 0x58
	private readonly bool[] hasPrev; // 0x60
	private readonly bool[] seen; // 0x68
	public Nullable<Vector3> TestTip; // 0x70
	[CompilerGenerated]
	private int <Presses>k__BackingField; // 0x80
	private static readonly List<Collider> colliderBuffer; // 0x0
	private static LocalHandInput localInput; // 0x8
	private static float nextFind; // 0x10

	// Properties
	public int Presses { get; set; }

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

	private void Awake()
	{
		UnityEngine_Transform_o *pUVar1;
		float capFront;
		float capRadius;
		UnityEngine_Vector3_o UVar2;

		pUVar1 = UnityEngine_Component.get_transform(this);
		capRadius = this.capRadius;
		capFront = this.capFront;
		if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_PressLabels_TypeInfo);
		}
		Wardraft_Interaction_PressLabels.Adopt(pUVar1,capRadius,capFront);
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar2 = UnityEngine_Transform.get_localPosition(pUVar1);
			(this.restLocal).x = UVar2.x;
			(this.restLocal).y = UVar2.y;
			(this.restLocal).z = UVar2.z;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		Wardraft_Maps_DoorSettings_o *s;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		System_Collections_Generic_List_HandGrabber__o *__this_01;
		MethodInfo *in_x2;
		System_Action_o *pSVar3;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_HandGrabber_o *__this_02;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o rotation;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_T__o *pSStack_80;
		undefined8 uStack_78;

		s = Wardraft_Maps_DoorSettings.Get();
		this.swept = false;
		fVar4 = Wardraft_CargoPlane_PlaneButton.PushDepth(this,s,in_x2);
		fVar8 = this.depth;
		fVar6 = fVar4;
		if (fVar4 <= fVar8) {
			if (s == null) goto LAB_02cbabe4;
			fVar9 = s.buttonReturnSpeed;
			fVar5 = UnityEngine_Time.get_deltaTime();
			fVar7 = fVar9 * fVar5;
			fVar6 = fVar7;
			if (fVar4 - fVar8 < 0.0) {
				fVar6 = -(fVar9 * fVar5);
			}
			fVar6 = fVar8 + fVar6;
			if (ABS(fVar4 - fVar8) <= fVar7) {
				fVar6 = fVar4;
			}
		}
		this.depth = fVar6;
		if (this.swept == false) {
			if (s == null) goto LAB_02cbabe4;
		}
		else {
			if (s == null) goto LAB_02cbabe4;
			if (fVar6 <= s.buttonTravel) {
				fVar6 = s.buttonTravel;
			}
			this.depth = fVar6;
		}
		if (s.buttonTravel <= fVar6) {
			fVar6 = s.buttonTravel;
		}
		if (0.0002 < ABS(fVar6 - this.shown)) {
			this.shown = fVar6;
			pUVar2 = UnityEngine_Component.get_transform(this);
			fVar8 = (this.restLocal).x;
			fVar7 = (this.restLocal).y;
			fVar5 = (this.restLocal).z;
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 == null) {
		LAB_02cbabe4:
				ThrowNullReferenceException();
			}
			rotation = UnityEngine_Transform.get_localRotation(__this_00);
			UVar10 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
			if (pUVar2 == null) goto LAB_02cbabe4;
			UVar11.z = fVar5 - fVar6 * UVar10.z;
			UVar11.y = fVar7 - fVar6 * UVar10.y;
			UVar11.x = fVar8 - fVar6 * UVar10.x;
			UnityEngine_Transform.set_localPosition(pUVar2,UVar11);
		}
		if (this.latched == false) {
			if ((s.pressDepth <= fVar4) || (this.swept != false)) {
				this.latched = true;
				pSStack_80 = 0x0;
				uStack_78._0_4_ = 0;
				uStack_78._4_4_ = 0;
				if ((this.Interactable == false) || (fVar6 = UnityEngine_Time.get_unscaledTime(), fVar6 - this.lastPress < this.cooldown)) {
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
				fVar6 = UnityEngine_Time.get_unscaledTime();
				this.lastPress = fVar6;
				this._Presses_k__BackingField = this._Presses_k__BackingField + 1;
				if (s != null) {
					set = s.buttonClick;
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 != null) {
						UVar10 = UnityEngine_Transform.get_position(pUVar2);
						Wardraft_Audio_SfxPool.Play(set,UVar10,1.0,5);
						if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_01 = Wardraft_Interaction_HandGrabber.All;
						if (__this_01 != null) {
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
							uStack_78._0_4_ = SStack_98._index;
							uStack_78._4_4_ = SStack_98._version;
							pSStack_80 = SStack_98._list;
							fVar6 = 3.4028235e+38;
							__this_02 = 0x0;
							while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&pSStack_80, Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), bVar1) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Equality(SStack_98._current, 0x0);
								if (!bVar1) {
									pUVar2 = UnityEngine_Component.get_transform(SStack_98._current);
									UVar10 = UnityEngine_Transform.get_position(pUVar2);
									pUVar2 = UnityEngine_Component.get_transform(this);
									UVar11 = UnityEngine_Transform.get_position(pUVar2);
									fVar4 = UVar10.x - UVar11.x;
									fVar8 = UVar10.y - UVar11.y;
									fVar5 = UVar10.z - UVar11.z;
									fVar4 = fVar5 * fVar5 + fVar4 * fVar4 + fVar8 * fVar8;
									if (fVar4 < fVar6) {
										fVar6 = fVar4;
										__this_02 = SStack_98._current;
									}
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&pSStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
							if (bVar1) {
								if (__this_02 == null) goto LAB_02cbaf70;
								Wardraft_Interaction_HandGrabber.Haptic(__this_02,s.hapticAmplitude,s.hapticDuration);
							}
							pSVar3 = this.Pressed;
							if (pSVar3 == null) {
								return;
							}
							(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
							return;
						}
					}
				}
		LAB_02cbaf70:
				ThrowNullReferenceException();
			}
		}
		else if ((fVar4 <= s.releaseDepth) && (this.swept == false)) {
			this.latched = false;
		}
		return;
	}

	private void Press(DoorSettings s)
	{
		Il2CppObject *x;
		bool bVar1;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		System_Action_o *pSVar3;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		if ((this.Interactable == false) || (fVar4 = UnityEngine_Time.get_unscaledTime(), fVar4 - this.lastPress < this.cooldown)) {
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
		fVar4 = UnityEngine_Time.get_unscaledTime();
		this.lastPress = fVar4;
		this._Presses_k__BackingField = this._Presses_k__BackingField + 1;
		if (s != null) {
			set = s.buttonClick;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar8 = UnityEngine_Transform.get_position(pUVar2);
				Wardraft_Audio_SfxPool.Play(set,UVar8,1.0,5);
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Interaction_HandGrabber.All;
				if (__this_00 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
					SStack_80._index = SStack_98._index;
					SStack_80._version = SStack_98._version;
					SStack_80._list = SStack_98._list;
					SStack_80._current = SStack_98._current;
					fVar4 = 3.4028235e+38;
					__this_01 = 0x0;
					while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_80._current, bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar1) {
							pUVar2 = UnityEngine_Component.get_transform(x);
							UVar8 = UnityEngine_Transform.get_position(pUVar2);
							pUVar2 = UnityEngine_Component.get_transform(this);
							UVar9 = UnityEngine_Transform.get_position(pUVar2);
							fVar5 = UVar8.x - UVar9.x;
							fVar6 = UVar8.y - UVar9.y;
							fVar7 = UVar8.z - UVar9.z;
							fVar5 = fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6;
							if (fVar5 < fVar4) {
								fVar4 = fVar5;
								__this_01 = x;
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
					if (bVar1) {
						if (__this_01 == null) goto LAB_02cbaf70;
						Wardraft_Interaction_HandGrabber.Haptic(__this_01,s.hapticAmplitude,s.hapticDuration);
					}
					pSVar3 = this.Pressed;
					if (pSVar3 == null) {
						return;
					}
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
					return;
				}
			}
		}
		LAB_02cbaf70:
		ThrowNullReferenceException();
	}

	private float PushDepth(DoorSettings s)
	{
		uint uVar1;
		ulong uVar2;
		System_Boolean_array *pSVar3;
		long lVar4;
		long lVar5;
		System_Boolean_array *pSVar6;
		float fVar7;

		pSVar3 = this.seen;
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar2 = 0;
				do {
					if (uVar1 <= uVar2) goto LAB_02cbac98;
					pSVar3[uVar2] = false;
					uVar2 = uVar2 + 1;
				} while ((long)uVar2 < (long)(int)uVar1);
			}
			fVar7 = Wardraft_CargoPlane_PlaneButton.PushDepthInner(this,s,method);
			pSVar3 = this.seen;
			if (pSVar3 != null) {
				uVar1 = (uint)pSVar3.Length;
				if (0 < (long)((ulong)uVar1 << 0x20)) {
					lVar4 = 0x20;
					do {
						if ((ulong)uVar1 <= lVar4 - 0x20U) {
		LAB_02cbac98:
							ThrowIndexOutOfRangeException();
						}
						if (pSVar3[lVar4 + -0x20] == false) {
							pSVar6 = this.hasPrev;
							if (pSVar6 == null) goto LAB_02cbac9c;
							if ((ulong)(uint)pSVar6.Length <= lVar4 - 0x20U) goto LAB_02cbac98;
							pSVar6[lVar4 + -0x20] = false;
						}
						lVar5 = lVar4 + -0x1f;
						lVar4 = lVar4 + 1;
					} while (lVar5 < (int)uVar1);
				}
				return fVar7;
			}
		}
		LAB_02cbac9c:
		ThrowNullReferenceException();
	}

	private float PushDepthInner(DoorSettings s)
	{
		UnityEngine_Transform_o *__this_00;
		byte bVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_CargoPlane_PlaneButton_c *method_00;
		Wardraft_Player_PlayerModelRig_o *__this_01;
		Wardraft_Player_FingerCurl_o *pWVar5;
		System_Collections_Generic_List_HandGrabber__o *__this_02;
		System_Collections_Generic_List_Collider__o *__this_03;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		bool bVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		UnityEngine_Transform_array **ppUVar8;
		ulonglong uVar9;
		UnityEngine_Object_o *x;
		int slot;
		GorillaLocomotion_Player_o *x_00;
		int iVar10;
		UnityEngine_Transform_array *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		int iVar13;
		int iVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o front;
		UnityEngine_Vector3_o front_00;
		UnityEngine_Vector3_o front_01;
		UnityEngine_Vector3_o front_02;
		System_Collections_Generic_List_Enumerator_T__o SStack_118;
		System_Collections_Generic_List_T__o *pSStack_100;
		undefined8 uStack_f8;
		UnityEngine_Object_o *pUStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		pSStack_100 = 0x0;
		uStack_f8._0_4_ = 0;
		uStack_f8._4_4_ = 0;
		pUStack_f0 = 0x0;
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 == null) goto LAB_02cbbc3c;
		pUVar4 = UnityEngine_Transform.get_parent(pUVar4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 == null) goto LAB_02cbbc3c;
		if (bVar3) {
			pUVar4 = UnityEngine_Transform.get_parent(pUVar4);
			if (pUVar4 == null) goto LAB_02cbbc3c;
			UVar23 = UnityEngine_Transform.TransformPoint(pUVar4,(this.restLocal).x,(this.restLocal).y,(this.restLocal).z);
			fVar22 = UVar23.z;
			fVar21 = UVar23.y;
			fVar20 = UVar23.x;
		}
		else {
			UVar23 = UnityEngine_Transform.get_position(pUVar4);
			fVar22 = UVar23.z;
			fVar21 = UVar23.y;
			fVar20 = UVar23.x;
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 == null) goto LAB_02cbbc3c;
		UVar23 = UnityEngine_Transform.get_forward(pUVar4);
		fVar18 = this.capFront;
		fVar20 = fVar20 + UVar23.x * fVar18;
		fVar21 = fVar21 + UVar23.y * fVar18;
		fVar22 = fVar22 + UVar23.z * fVar18;
		if ((this.TestTip).hasValue != false) {
			UVar23 = System_Nullable<Vector3>.get_Value(&this.TestTip, Method_System_Nullable<Vector3>_get_Value__);
			if (s != null) {
				UVar24.y = fVar21;
				UVar24.x = fVar20;
				UVar24.z = fVar22;
				fVar20 = Wardraft_CargoPlane_PlaneButton.Track(this,0,UVar23,s.fingertipRadius,UVar24,s, 0x0,false,in_x5);
				return fVar20;
			}
			goto LAB_02cbbc3c;
		}
		x_00 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar3) {
			return 0.0;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pWVar7 != null) && (pWVar7._LocalDead_k__BackingField != false)) {
			return 0.0;
		}
		if (x_00 == null) goto LAB_02cbbc3c;
		pUVar4 = x_00.leftHandFollower;
		pUVar12 = x_00.rightHandFollower;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar3) {
		LAB_02cbb400:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar12,null);
			if (bVar3) {
				return 0.0;
			}
			if (pUVar12 == null) goto LAB_02cbbc3c;
			UVar23 = UnityEngine_Transform.get_position(pUVar12);
			fVar18 = UVar23.x - fVar20;
			fVar16 = UVar23.y - fVar21;
			fVar17 = UVar23.z - fVar22;
			if (6.25 < fVar17 * fVar17 + fVar18 * fVar18 + fVar16 * fVar16) {
				return 0.0;
			}
		}
		else {
			if (pUVar4 == null) goto LAB_02cbbc3c;
			UVar23 = UnityEngine_Transform.get_position(pUVar4);
			fVar18 = UVar23.x - fVar20;
			fVar16 = UVar23.y - fVar21;
			fVar17 = UVar23.z - fVar22;
			if (6.25 < fVar17 * fVar17 + fVar18 * fVar18 + fVar16 * fVar16) goto LAB_02cbb400;
		}
		fVar18 = 0.0;
		iVar10 = 1;
		bVar3 = true;
		do {
			bVar6 = bVar3;
			__this_00 = pUVar4;
			if (!bVar6) {
				__this_00 = pUVar12;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar3) {
				if (__this_00 == null) goto LAB_02cbbc3c;
				UVar23 = UnityEngine_Transform.get_position(__this_00);
				fVar16 = UVar23.x - fVar20;
				fVar17 = UVar23.y - fVar21;
				fVar19 = UVar23.z - fVar22;
				if (fVar19 * fVar19 + fVar16 * fVar16 + fVar17 * fVar17 <= 0.25) {
					if (s == null) goto LAB_02cbbc3c;
					front.y = fVar21;
					front.x = fVar20;
					front.z = fVar22;
					fVar16 = Wardraft_CargoPlane_PlaneButton.Track(this,iVar10,UVar23,s.handRadius,front,s, 0x0,false,in_x5);
					if (fVar18 <= fVar16) {
						fVar18 = fVar16;
					}
				}
			}
			iVar10 = 2;
			bVar3 = false;
		} while (bVar6);
		method_00 = Wardraft_CargoPlane_PlaneButton_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		__this_01 = Wardraft_CargoPlane_PlaneButton.LocalRig(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar3) {
			if (__this_01 == null) goto LAB_02cbbc3c;
			iVar10 = 0;
			iVar14 = 4;
			do {
				pWVar5 = Wardraft_Player_PlayerModelRig.Fingers(__this_01,iVar10 == 0);
				if (pWVar5 != null) {
					iVar13 = 0;
					slot = iVar14;
					do {
						if ((iVar10 != 1) || (iVar13 == 0)) {
							ppUVar8 = &pWVar5.index;
							if ((iVar13 != 0) && (ppUVar8 = &pWVar5.grip, iVar13 == 1)) {
								ppUVar8 = &pWVar5.thumb;
							}
							pUVar11 = *ppUVar8;
							if ((pUVar11 != null) && (uVar9 = pUVar11.Length, uVar9 != 0)) {
								pUVar4 = *(UnityEngine_Transform_o **) ((long)pUVar11.m_Items + ((long)((uVar9 << 0x20) + -0x100000000) >> 0x1d));
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
								if (!bVar3) {
									if (pUVar4 == null) goto LAB_02cbbc3c;
									UVar23 = UnityEngine_Transform.get_position(pUVar4);
									fVar16 = UVar23.x - fVar20;
									fVar17 = UVar23.y - fVar21;
									fVar19 = UVar23.z - fVar22;
									if (fVar19 * fVar19 + fVar16 * fVar16 + fVar17 * fVar17 <= 0.25) {
										if ((int)pUVar11.Length < 2) {
											pUVar12 = 0x0;
										}
										else {
											pUVar12 = *(UnityEngine_Transform_o **) ((long)pUVar11.m_Items + ((long)((pUVar11.Length << 0x20) + -0x200000000) >> 0x1d));
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
										UVar23 = UnityEngine_Transform.get_position(pUVar4);
										fVar19 = UVar23.z;
										fVar17 = UVar23.y;
										fVar16 = UVar23.x;
										if (bVar3) {
											UVar23 = UnityEngine_Transform.get_position(pUVar4);
											if (pUVar12 == null) goto LAB_02cbbc3c;
											UVar24 = UnityEngine_Transform.get_position(pUVar12);
											fVar16 = fVar16 + (UVar23.x - UVar24.x) * 0.85;
											fVar17 = fVar17 + (UVar23.y - UVar24.y) * 0.85;
											fVar19 = fVar19 + (UVar23.z - UVar24.z) * 0.85;
										}
										if (s == null) goto LAB_02cbbc3c;
										UVar23.y = fVar17;
										UVar23.x = fVar16;
										UVar23.z = fVar19;
										front_00.y = fVar21;
										front_00.x = fVar20;
										front_00.z = fVar22;
										fVar15 = Wardraft_CargoPlane_PlaneButton.Track(this,slot + -1,UVar23,s.fingertipRadius,front_00,s, __this_01,iVar10 == 0,in_x5);
										if (fVar18 <= fVar15) {
											fVar18 = fVar15;
										}
										UVar23 = UnityEngine_Transform.get_position(pUVar4);
										p.x = UVar23.x + (fVar16 - UVar23.x) * 0.5;
										p.y = UVar23.y + (fVar17 - UVar23.y) * 0.5;
										p.z = UVar23.z + (fVar19 - UVar23.z) * 0.5;
										front_01.y = fVar21;
										front_01.x = fVar20;
										front_01.z = fVar22;
										fVar16 = Wardraft_CargoPlane_PlaneButton.Track(this,slot,p,s.fingertipRadius,front_01,s,__this_01, iVar10 == 0,in_x5);
										if (fVar18 <= fVar16) {
											fVar18 = fVar16;
										}
									}
								}
							}
						}
						iVar13 = iVar13 + 1;
						slot = slot + 2;
					} while (iVar13 != 3);
				}
				iVar10 = iVar10 + 1;
				iVar14 = iVar14 + 6;
			} while (iVar10 != 2);
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Interaction_HandGrabber.All;
		if (__this_02 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_118,__this_02,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_c0._index = SStack_118._index;
			SStack_c0._version = SStack_118._version;
			SStack_c0._list = SStack_118._list;
			SStack_c0._current = SStack_118._current;
			while( true ) {
				do {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
					pIVar2 = SStack_c0._current;
					if (!bVar3) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
						return fVar18;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
				} while (bVar3);
				if (pIVar2 == null) break;
				x = (((long)pIVar2 + 0x30)).monitor;
				if (x != null) {
					bVar1 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
					if ((bVar1 <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] == UnityEngine_Component_TypeInfo)) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar3) {
							pUVar4 = UnityEngine_Component.get_transform(x);
							UVar23 = UnityEngine_Transform.get_position(pUVar4);
							fVar17 = UVar23.y - fVar21;
							fVar19 = UVar23.z - fVar22;
							fVar16 = UVar23.x - fVar20;
							if (fVar19 * fVar19 + fVar16 * fVar16 + fVar17 * fVar17 <= 4.0) {
								if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Component.GetComponentsInChildren<object>(x,  Wardraft_CargoPlane_PlaneButton.colliderBuffer,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
								__this_03 = Wardraft_CargoPlane_PlaneButton.colliderBuffer;
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_118,__this_03,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
								SStack_e0._index = SStack_118._index;
								SStack_e0._version = SStack_118._version;
								SStack_e0._list = SStack_118._list;
								SStack_e0._current = SStack_118._current;
								while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), pIVar2 = SStack_e0._current, bVar3) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
									if (!bVar3) {
										bVar3 = UnityEngine_Collider.get_enabled(pIVar2);
										if (bVar3) {
											bVar1 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
											if (((((pIVar2.klass)._2).naturalAligment < bVar1) || (((pIVar2.klass)._2).typeHierarchy [(ulong)bVar1 - 1] != UnityEngine_MeshCollider_TypeInfo)) || (bVar3 = UnityEngine_MeshCollider.get_convex(pIVar2), bVar3)) {
												UnityEngine_Collider.get_bounds(&SStack_118, pIVar2);
												uStack_f8._0_4_ = SStack_118._index;
												uStack_f8._4_4_ = SStack_118._version;
												pSStack_100 = SStack_118._list;
												pUStack_f0 = SStack_118._current;
												point.y = fVar21;
												point.x = fVar20;
												point.z = fVar22;
												UVar23 = UnityEngine_Bounds.ClosestPoint(&pSStack_100,point);
												fVar16 = UVar23.x - fVar20;
												fVar17 = UVar23.y - fVar21;
												fVar19 = UVar23.z - fVar22;
												if (fVar19 * fVar19 + fVar16 * fVar16 + fVar17 * fVar17 <= 0.04) {
													pUVar4 = UnityEngine_Component.get_transform(this);
													UVar23 = UnityEngine_Transform.get_forward(pUVar4);
													position.x = fVar20 + UVar23.x * 0.02;
													position.y = fVar21 + UVar23.y * 0.02;
													position.z = fVar22 + UVar23.z * 0.02;
													UVar23 = UnityEngine_Collider.ClosestPoint(pIVar2,position);
													front_02.y = fVar21;
													front_02.x = fVar20;
													front_02.z = fVar22;
													fVar16 = Wardraft_CargoPlane_PlaneButton.Depth(this,UVar23,0.0,front_02,method_01);
													if (fVar18 <= fVar16) {
														fVar18 = fVar16;
													}
												}
											}
										}
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02cbbc3c:
		ThrowNullReferenceException();
	}

	public static bool IndexTip(bool left, out Vector3 tip)
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneButton_c *method_00;
		Wardraft_Player_PlayerModelRig_o *this;
		Wardraft_Player_FingerCurl_o *pWVar2;
		ulonglong uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_array *pUVar4;
		UnityEngine_Transform_o *__this_01;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;

		tip.z = 0.0;
		tip.x = 0.0;
		tip.y = 0.0;
		method_00 = Wardraft_CargoPlane_PlaneButton_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_PlaneButton.LocalRig(method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			if (this == null) goto LAB_02cbc454;
			pWVar2 = Wardraft_Player_PlayerModelRig.Fingers(this,left);
			if (pWVar2 == null) {
				return false;
			}
			pUVar4 = pWVar2.index;
			if ((pUVar4 != null) && (uVar3 = pUVar4.Length, uVar3 != 0))
			{
				if ((int)uVar3 != 0) {
					x = *(UnityEngine_Object_o **) ((long)pUVar4.m_Items + ((long)((uVar3 << 0x20) + -0x100000000) >> 0x1d));
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (bVar1) {
						return false;
					}
					uVar3 = pUVar4.Length;
					if ((int)uVar3 != 0) {
						if ((int)uVar3 < 2) {
							__this_00 = 0x0;
						}
						else {
							__this_00 = *(UnityEngine_Transform_o **) ((long)pUVar4.m_Items + ((long)((uVar3 << 0x20) + -0x200000000) >> 0x1d));
						}
						__this_01 = *(UnityEngine_Transform_o **) ((long)pUVar4.m_Items + ((long)((uVar3 << 0x20) + -0x100000000) >> 0x1d));
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (__this_01 == null) {
		LAB_02cbc454:
							ThrowNullReferenceException();
						}
						UVar8 = UnityEngine_Transform.get_position(__this_01);
						fVar7 = UVar8.z;
						fVar6 = UVar8.y;
						fVar5 = UVar8.x;
						if (bVar1) {
							UVar8 = UnityEngine_Transform.get_position(__this_01);
							if (__this_00 == null) goto LAB_02cbc454;
							UVar9 = UnityEngine_Transform.get_position(__this_00);
							fVar5 = fVar5 + (UVar8.x - UVar9.x) * 0.85;
							fVar6 = fVar6 + (UVar8.y - UVar9.y) * 0.85;
							fVar7 = fVar7 + (UVar8.z - UVar9.z) * 0.85;
						}
						tip.x = fVar5;
						tip.y = fVar6;
						tip.z = fVar7;
						return true;
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return false;
	}

	internal static PlayerModelRig LocalRig()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Player_LocalHandInput_o **ppWVar3;
		System_Object_array *pSVar4;
		Wardraft_Player_PlayerModelRig_o *pWVar5;
		Wardraft_Player_LocalHandInput_o *pWVar6;
		uint uVar7;
		float fVar8;

		if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_PlaneButton.localInput;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar2) {
		LAB_02cae5d8:
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar3 = &Wardraft_CargoPlane_PlaneButton.localInput;
			*ppWVar3 = 0x0;
			func_0x026009b8(ppWVar3,0);
			fVar8 = UnityEngine_Time.get_time();
			if (fVar8 < Wardraft_CargoPlane_PlaneButton.nextFind) {
				return 0x0;
			}
			fVar8 = UnityEngine_Time.get_time();
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneButton.nextFind = fVar8 + 1.0;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<LocalHandInput>__);
			if (pSVar4 == null) goto LAB_02cae764;
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar7 = 0;
				do {
					pWVar6 = pSVar4[(int)uVar7];
					if (pWVar6 == null) goto LAB_02cae764;
					bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pWVar6);
					if (bVar2) {
						if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppWVar3 = &Wardraft_CargoPlane_PlaneButton.localInput;
						*ppWVar3 = pWVar6;
						func_0x026009b8(ppWVar3,pWVar6);
						break;
					}
					uVar1 = (uint)pSVar4.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
		}
		else {
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_PlaneButton.localInput;
			if (pWVar6 == null) goto LAB_02cae764;
			bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pWVar6);
			if (!bVar2) goto LAB_02cae5d8;
		}
		if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_PlaneButton.localInput;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		pWVar5 = 0x0;
		if (bVar2) {
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_PlaneButton.localInput;
			if (pWVar6 == null) {
		LAB_02cae764:
				ThrowNullReferenceException();
			}
			pWVar5 = pWVar6.rig;
		}
		return pWVar5;
	}

	private float Track(int slot, Vector3 p, float r, Vector3 front, DoorSettings s, PlayerModelRig rig, bool left)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		System_Boolean_array *pSVar2;
		UnityEngine_Vector3_array *pUVar3;
		float fVar4;
		float fVar5;
		float fVar7;
		float fVar9;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		float fVar6;
		float fVar8;
		float fVar10;

		fVar16 = front.z;
		fVar17 = front.y;
		fVar18 = front.x;
		fVar9 = p.z;
		fVar7 = p.y;
		fVar4 = p.x;
		method_00 = (ulong)(uint)slot;
		pSVar2 = this.seen;
		if (pSVar2 == null) goto LAB_02cbc108;
		if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cbc10c;
		pSVar2[slot] = true;
		fVar5 = Wardraft_CargoPlane_PlaneButton.Depth(this,p,r,front,method_00);
		if (0.0 < fVar5) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(rig,null);
			if (bVar1) {
				if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Player_VisibleHands.TipReachable(rig,left,p,0.045);
				if (!bVar1) {
					fVar5 = 0.0;
				}
			}
		}
		pSVar2 = this.hasPrev;
		if (pSVar2 == null) goto LAB_02cbc108;
		if ((uint)pSVar2.Length <= (uint)slot) goto LAB_02cbc10c;
		if (pSVar2[slot] == false) goto LAB_02cbc098;
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 == null) goto LAB_02cbc108;
		UVar20 = UnityEngine_Transform.get_forward(__this_00);
		fVar10 = UVar20.z;
		fVar8 = UVar20.y;
		fVar6 = UVar20.x;
		pUVar3 = this.prevP;
		if (pUVar3 == null) goto LAB_02cbc108;
		if ((uint)pUVar3.Length <= (uint)slot) goto LAB_02cbc10c;
		if (s == null) goto LAB_02cbc108;
		fVar11 = pUVar3[slot].x;
		fVar12 = pUVar3[slot].y;
		fVar13 = pUVar3[slot].z;
		fVar14 = fVar10 * (fVar13 - fVar16) + fVar6 * (fVar11 - fVar18) + fVar8 * (fVar12 - fVar17);
		if (r < fVar14) {
			fVar19 = (fVar9 - fVar16) * fVar10 + (fVar4 - fVar18) * fVar6 + (fVar7 - fVar17) * fVar8;
			fVar15 = r - s.pressDepth;
			if (fVar19 <= fVar15) {
				fVar19 = fVar14 - fVar19;
				if (fVar19 <= 1e-06) {
					fVar19 = 1e-06;
				}
				fVar19 = (fVar14 - fVar15) / fVar19;
				fVar11 = fVar11 + (fVar4 - fVar11) * fVar19;
				fVar12 = fVar12 + (fVar7 - fVar12) * fVar19;
				fVar13 = fVar13 + (fVar9 - fVar13) * fVar19;
				fVar18 = fVar11 - fVar18;
				fVar17 = fVar12 - fVar17;
				fVar16 = fVar13 - fVar16;
				fVar14 = fVar10 * fVar16 + fVar6 * fVar18 + fVar8 * fVar17;
				fVar18 = fVar18 - fVar6 * fVar14;
				fVar17 = fVar17 - fVar8 * fVar14;
				fVar16 = fVar16 - fVar10 * fVar14;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (SQRT(fVar16 * fVar16 + fVar18 * fVar18 + fVar17 * fVar17) <= r * 0.6 + this.capRadius)
				{
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(rig,null);
					if (!bVar1) {
						if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar20.y = fVar12;
						UVar20.x = fVar11;
						UVar20.z = fVar13;
						bVar1 = Wardraft_Player_VisibleHands.TipReachable(rig,left,UVar20,0.045);
						if (!bVar1) goto LAB_02cbc098;
					}
					this.swept = true;
				}
			}
		}
		LAB_02cbc098:
		pUVar3 = this.prevP;
		if (pUVar3 != null) {
			if ((uint)slot < (uint)pUVar3.Length) {
				pUVar3[slot].x = fVar4;
				pUVar3[slot].y = fVar7;
				pUVar3[slot].z = fVar9;
				pSVar2 = this.hasPrev;
				if (pSVar2 == null) goto LAB_02cbc108;
				if ((uint)slot < (uint)pSVar2.Length) {
					pSVar2[slot] = true;
					return fVar5;
				}
			}
		LAB_02cbc10c:
			ThrowIndexOutOfRangeException();
		}
		LAB_02cbc108:
		ThrowNullReferenceException();
	}

	private float Depth(Vector3 p, float radius, Vector3 front)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar6 = UnityEngine_Transform.get_forward(__this_00);
			fVar5 = p.x - front.x;
			fVar3 = p.y - front.y;
			fVar4 = p.z - front.z;
			fVar2 = fVar4 * UVar6.z + fVar5 * UVar6.x + fVar3 * UVar6.y;
			fVar5 = fVar5 - UVar6.x * fVar2;
			fVar3 = fVar3 - UVar6.y * fVar2;
			fVar4 = fVar4 - UVar6.z * fVar2;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar1 = 0.0;
			if (((SQRT(fVar4 * fVar4 + fVar5 * fVar5 + fVar3 * fVar3) <= radius * 0.6 + this.capRadius) && (fVar2 = radius - fVar2, 0.0 < fVar2)) && (fVar1 = fVar2, this.capFront + 0.05 < fVar2)) {
				fVar1 = 0.0;
			}
			return fVar1;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		UnityEngine_Vector3_array *pUVar1;
		System_Boolean_array *pSVar2;

		this.cooldown = 1.2;
		this.blockWhileTravelling = true;
		this.Interactable = true;
		this.capRadius = 0.06;
		this.capFront = 0.03;
		this.lastPress = -10.0;
		pUVar1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0x10);
		this.prevP = pUVar1;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(bool___TypeInfo,0x10);
		this.hasPrev = pSVar2;
		func_0x026009b8();
		pSVar2 = func_0x02600adc(bool___TypeInfo,0x10);
		this.seen = pSVar2;
		func_0x026009b8();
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
		System_Collections_Generic_List_Collider__o *this;
		Wardraft_CargoPlane_PlaneButton_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,0x10, Method_System_Collections_Generic_List<Collider>__ctor__);
		Wardraft_CargoPlane_PlaneButton.colliderBuffer = this;
		pWVar4 = Wardraft_CargoPlane_PlaneButton_TypeInfo.static_fields;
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

