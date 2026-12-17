// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct GunRecoil.<>c__DisplayClass50_0 // TypeDefIndex: 113
{
	// Fields
	public Quaternion aimRotation; // 0x0
	public GunRecoil <>4__this; // 0x10
	public Vector3 pivotLocal; // 0x18
}

// Namespace: 
[CompilerGenerated]
private struct GunRecoil.<>c__DisplayClass50_1 // TypeDefIndex: 114
{
	// Fields
	public Vector3 lensL; // 0x0
	public Vector3 eyeL; // 0xC
}

// Namespace: Wardraft.Weapons
[RequireComponent(typeof(Grabbable))]
public class GunRecoil : MonoBehaviour // TypeDefIndex: 115
{
	// Fields
	[SerializeField]
	[Tooltip("Point the gun pivots around (the grip / hand).")]
	private Transform pivot; // 0x20
	[SerializeField]
	[Tooltip("Optional. If set and held, the gun aims toward the support hand.")]
	private GunForegrip foregrip; // 0x28
	[SerializeField]
	[Tooltip("Optional pump (a GunSlide with Acts As Foregrip): a hand on it counts as the support hand.")]
	private GunSlide pump; // 0x30
	[SerializeField]
	[Tooltip("How fast the gun blends between one- and two-handed aim (per second).")]
	private float twoHandBlendSpeed; // 0x38
	private Grabbable grabbable; // 0x40
	private Vector3 baseLocalPosition; // 0x48
	private Quaternion baseLocalRotation; // 0x54
	private bool hasBasePose; // 0x64
	private float kick; // 0x68
	private float pitch; // 0x6C
	private float yaw; // 0x70
	private float roll; // 0x74
	private float recoverySpeed; // 0x78
	private float twoHandRecoveryMultiplier; // 0x7C
	private float twoHandWeight; // 0x80
	private GunData gunData; // 0x88
	private ScopeView scope; // 0x90
	private readonly ScopeAimFilter aimFilter; // 0x98
	private bool stabilizedLastFrame; // 0xA0
	private Quaternion displayedWorldRotation; // 0xA4
	public static Nullable<bool> TestForceStabilize; // 0x0
	public bool RemoteTwoHanded; // 0xB4
	private Vector3 lastLocalPos; // 0xB8
	private Vector3 lastFreeLocalPos; // 0xC4
	private Quaternion lastLocalRot; // 0xD0
	private Quaternion lastFreeLocalRot; // 0xE0
	private bool hasLast; // 0xF0
	[SerializeField]
	[Tooltip("Scoped guns: the eyepiece (e.g. ScopeLens). Recoil never brings the scope tube nearer than Eye Clearance to the head camera.")]
	private Transform eyepiece; // 0xF8
	[Tooltip("Metres the scope tube (eyepiece -> Scope Length forward) always keeps from the head camera under recoil.")]
	[SerializeField]
	private float eyeClearance; // 0x100
	[Tooltip("Length of the scope tube in front of the eyepiece (m).")]
	[SerializeField]
	private float scopeLength; // 0x104
	[CompilerGenerated]
	private float <LastEyeScale>k__BackingField; // 0x108
	private Transform defaultEyepiece; // 0x110
	private float defaultScopeLength; // 0x118
	private bool eyepieceSaved; // 0x11C
	private Quaternion inertiaWorld; // 0x120
	private bool inertiaSet; // 0x130
	private bool inertiaLastFrame; // 0x131
	private Quaternion lastTwoHandLocal; // 0x134

	// Properties
	public bool IsTwoHanded { get; }
	private bool SteersAim { get; }
	private HandGrabber SupportHolder { get; }
	private Vector3 SupportLocalPoint { get; }
	public bool Stabilizing { get; }
	public Vector3 PivotLocal { get; }
	public float EyeClearance { get; }
	public float ScopeLength { get; }
	public float LastEyeScale { get; set; }
	public Transform Eyepiece { get; }
	public bool InertiaActive { get; }

	// Methods

	public bool get_IsTwoHanded()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		Wardraft_Weapons_GunForegrip_o *x;
		Wardraft_Weapons_GunSlide_o *x_00;

		x = this.foregrip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.foregrip == null) goto LAB_027c9528;
			bVar1 = Wardraft_Weapons_GunForegrip.get_IsHeld(this.foregrip,method_00);
			if (bVar1) {
				return true;
			}
		}
		x_00 = this.pump;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (!bVar1) {
			return false;
		}
		if (this.pump != null) {
			pWVar3 = this.pump.hand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = FUN_0546718c(pWVar3,0);
			return (bool)(~bVar2 & 1);
		}
		LAB_027c9528:
		ThrowNullReferenceException();
	}

	private bool get_SteersAim()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_GunForegrip_o *x;

		bVar1 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(this,method);
		if (bVar1) {
			x = this.foregrip;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.foregrip == null) {
		LAB_027c95d4:
					ThrowNullReferenceException();
				}
				bVar1 = Wardraft_Weapons_GunForegrip.get_IsHeld(this.foregrip,method_00);
				if (bVar1) {
					if (this.foregrip != null) {
						return this.foregrip.steersAim != false;
					}
					goto LAB_027c95d4;
				}
			}
			bVar1 = true;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private HandGrabber get_SupportHolder()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o **ppWVar2;
		Wardraft_Weapons_GunForegrip_o *x;
		Wardraft_Weapons_GunSlide_o *x_00;

		x = this.foregrip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.foregrip == null) goto LAB_027c96a0;
			bVar1 = Wardraft_Weapons_GunForegrip.get_IsHeld(this.foregrip,method_00);
			if (bVar1) {
				if (this.foregrip == null) goto LAB_027c96a0;
				ppWVar2 = &this.foregrip._Holder_k__BackingField;
				goto LAB_027c9690;
			}
		}
		x_00 = this.pump;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (!bVar1) {
			return 0x0;
		}
		if (this.pump != null) {
			ppWVar2 = &this.pump.hand;
		LAB_027c9690:
			return *ppWVar2;
		}
		LAB_027c96a0:
		ThrowNullReferenceException();
	}

	private Vector3 get_SupportLocalPoint()
	{
		bool bVar1;
		Wardraft_Weapons_GunSlide_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_GunForegrip_o *x;
		UnityEngine_Vector3_o UVar3;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		x = this.foregrip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.foregrip == null) goto LAB_027c9740;
			bVar1 = Wardraft_Weapons_GunForegrip.get_IsHeld(this.foregrip,method_00);
			if (bVar1) {
				if (this.foregrip != null) {
					return this.foregrip._HeldLocalPoint_k__BackingField;
				}
				goto LAB_027c9740;
			}
		}
		__this_00 = this.pump;
		if (__this_00 != null) {
			if (__this_00.gun != null) {
				pUVar2 = UnityEngine_Component.get_transform(__this_00.gun);
				__this_01 = UnityEngine_Component.get_transform(__this_00);
				if (__this_01 != null) {
					UVar3 = UnityEngine_Transform.TransformPoint(__this_01,(__this_00.heldLocalPoint).x,(__this_00.heldLocalPoint).y, (__this_00.heldLocalPoint).z);
					fStack_28 = UVar3.z;
					fStack_2c = UVar3.y;
					fStack_30 = UVar3.x;
					if (pUVar2 != null) {
						fStack_38 = 0.0;
						uStack_40 = 0;
						if (pcRam0000000005e1b3c8 == (code *)0x0) {
							pcRam0000000005e1b3c8 = (code *)func_0x026009d0(&UNK_0118a6cb /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
						}
						(*pcRam0000000005e1b3c8)(pUVar2,&fStack_30,&uStack_40);
						UVar3.z = fStack_38;
						UVar3.x = (float)(undefined4)uStack_40;
						UVar3.y = (float)uStack_40._4_4_;
						return UVar3;
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_027c9740:
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		ppWVar5 = &this.grabbable;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public bool get_Stabilizing()
	{
		return this.stabilizedLastFrame;
	}

	private bool WantsStabilize()
	{
		bool bVar1;
		Wardraft_Weapons_GunRecoil_StaticFields *pWVar2;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x;
		Wardraft_Weapons_ScopeView_o *x_00;

		x = this.gunData;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (this.gunData == null) {
		LAB_027c99d4:
				ThrowNullReferenceException();
			}
			if (this.gunData.scopeStabilize != false) {
				pWVar2 = Wardraft_Weapons_GunRecoil_TypeInfo.static_fields;
				if ((pWVar2.TestForceStabilize).hasValue != false) {
					if ((pWVar2.TestForceStabilize).hasValue == false) {
						FUN_04b71cf0(0,Method_System_Nullable<bool>_get_Value__);
					}
					return (pWVar2.TestForceStabilize).value;
				}
				x_00 = this.scope;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					if (this.scope != null) {
						return this.scope._AtEye_k__BackingField != false;
					}
					goto LAB_027c99d4;
				}
			}
		}
		return false;
	}

	public void ApplyStabilizedAim()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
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
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Vector3_o point;

		if (((this.stabilizedLastFrame != false) || (this.inertiaLastFrame != false)) && (this.hasBasePose != false)) {
			if (this.grabbable != null) {
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
				if (!bVar1) {
					return;
				}
				pUVar2 = this.pivot;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					pUVar2 = this.pivot;
				}
				else {
					pUVar2 = UnityEngine_Component.get_transform(this);
				}
				if (pUVar2 != null) {
					UVar11 = UnityEngine_Transform.get_position(pUVar2);
					fVar7 = (this.displayedWorldRotation).x;
					fVar9 = (this.displayedWorldRotation).y;
					fVar10 = (this.displayedWorldRotation).z;
					fVar8 = (this.displayedWorldRotation).w;
					pUVar2 = UnityEngine_Component.get_transform(this);
					if (pUVar2 != null) {
						UVar13 = UnityEngine_Transform.get_rotation(pUVar2);
						UVar13 = UnityEngine_Quaternion.Inverse(UVar13);
						fVar6 = UVar13.w;
						fVar5 = UVar13.z;
						fVar4 = UVar13.y;
						fVar3 = UVar13.x;
						pUVar2 = UnityEngine_Component.get_transform(this);
						__this_00 = UnityEngine_Component.get_transform(this);
						if (__this_00 != null) {
							UVar12 = UnityEngine_Transform.get_position(__this_00);
							point.x = UVar12.x - UVar11.x;
							point.y = UVar12.y - UVar11.y;
							point.z = UVar12.z - UVar11.z;
							UVar13.y = (fVar10 * fVar3 + fVar8 * fVar4 + fVar9 * fVar6) - fVar7 * fVar5;
							UVar13.x = (fVar9 * fVar5 + fVar8 * fVar3 + fVar7 * fVar6) - fVar10 * fVar4;
							UVar13.w = ((fVar8 * fVar6 - fVar7 * fVar3) - fVar9 * fVar4) - fVar10 * fVar5;
							UVar13.z = (fVar7 * fVar4 + fVar8 * fVar5 + fVar10 * fVar6) - fVar9 * fVar3;
							UnityEngine_Quaternion.op_Multiply(UVar13,point);
							if (pUVar2 != null) {
								if (pcRam0000000005e1b380 == (code *)0x0) {
									pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
								return;
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private Quaternion Stabilize(Quaternion aimLocal)
	{
		long lVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_GunData_o *pWVar4;
		Wardraft_Weapons_ScopeAimFilter_o *__this_00;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Quaternion_o UVar16;
		UnityEngine_Quaternion_o UVar17;
		float fVar8;
		float fVar9;
		float fVar10;

		fVar12 = aimLocal.w;
		fVar13 = aimLocal.z;
		fVar14 = aimLocal.y;
		fVar15 = aimLocal.x;
		bVar2 = Wardraft_Weapons_GunRecoil.WantsStabilize(this,method);
		if (bVar2) {
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 == null) goto LAB_027c9e98;
			pUVar3 = UnityEngine_Transform.get_parent(pUVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar2) {
				pUVar3 = UnityEngine_Component.get_transform(this);
				if ((pUVar3 == null) || (pUVar3 = UnityEngine_Transform.get_parent(pUVar3), pUVar3 == null)) goto LAB_027c9e98;
				UVar16 = UnityEngine_Transform.get_rotation(pUVar3);
				fVar10 = UVar16.w;
				fVar9 = UVar16.z;
				fVar8 = UVar16.y;
				fVar5 = UVar16.x;
				bVar2 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(this,method_00);
				if (this.gunData == null) goto LAB_027c9e98;
				lVar1 = 0x1d4;
				if (!bVar2) {
					lVar1 = 0x1d0;
				}
				fVar6 = *(float *)((long)&this.gunData.klass + lVar1);
				__this_00 = this.aimFilter;
				fVar7 = UnityEngine_Time.get_deltaTime();
				pWVar4 = this.gunData;
				if ((pWVar4 == null) || (__this_00 == null)) goto LAB_027c9e98;
				UVar16.x = (fVar13 * fVar8 + fVar15 * fVar10 + fVar12 * fVar5) - fVar14 * fVar9;
				UVar16.w = ((fVar12 * fVar10 - fVar15 * fVar5) - fVar14 * fVar8) - fVar13 * fVar9;
				UVar16.y = (fVar15 * fVar9 + fVar14 * fVar10 + fVar12 * fVar8) - fVar13 * fVar5;
				UVar16.z = (fVar14 * fVar5 + fVar13 * fVar10 + fVar12 * fVar9) - fVar15 * fVar8;
				UVar16 = Wardraft_Weapons_ScopeAimFilter.Step(__this_00,UVar16,fVar7,fVar6,pWVar4.scopeBeta, pWVar4.scopeDerivativeCutoff,pWVar4.scopeMaxLagDegrees);
				fVar7 = UVar16.w;
				fVar10 = UVar16.z;
				fVar8 = UVar16.y;
				fVar12 = UVar16.x;
				this.stabilizedLastFrame = true;
				UVar16 = UnityEngine_Transform.get_rotation(pUVar3);
				UVar16 = UnityEngine_Quaternion.Inverse(UVar16);
				fVar11 = UVar16.w;
				fVar6 = UVar16.z;
				fVar9 = UVar16.y;
				fVar5 = UVar16.x;
				fVar15 = (fVar10 * fVar9 + fVar12 * fVar11 + fVar7 * fVar5) - fVar8 * fVar6;
				fVar14 = (fVar12 * fVar6 + fVar8 * fVar11 + fVar7 * fVar9) - fVar10 * fVar5;
				fVar13 = (fVar8 * fVar5 + fVar10 * fVar11 + fVar7 * fVar6) - fVar12 * fVar9;
				fVar12 = ((fVar7 * fVar11 - fVar12 * fVar5) - fVar8 * fVar9) - fVar10 * fVar6;
				goto LAB_027c9e68;
			}
		}
		if (this.aimFilter == null) {
		LAB_027c9e98:
			ThrowNullReferenceException();
		}
		Wardraft_Weapons_ScopeAimFilter.Reset(this.aimFilter);
		this.stabilizedLastFrame = false;
		LAB_027c9e68:
		UVar17.y = fVar14;
		UVar17.x = fVar15;
		UVar17.w = fVar12;
		UVar17.z = fVar13;
		return UVar17;
	}

	private void OnEnable()
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Action_HandGrabber__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_HandGrabber__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		System_Action_HandGrabber__o **ppSVar8;

		pWVar7 = this.grabbable;
		pSVar3 =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo,method);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_GunRecoil_OnGrabbed__,null);
		if (pWVar7 != null) {
			Wardraft_Interaction_Grabbable.add_Grabbed(pWVar7,pSVar3);
			pWVar7 = this.grabbable;
			__this_00 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_GunRecoil_OnReleased__,null);
			if (pWVar7 != null) {
				ppSVar8 = &pWVar7.Released;
				pSVar3 = *ppSVar8;
				do {
					pSVar4 = System_Delegate.Combine(pSVar3,__this_00);
					pSVar1 = System_Action<HandGrabber>_TypeInfo;
					if (pSVar4 == null) {
						lVar5 = 0;
					}
					else {
						lVar5 = func_0x02600b70(pSVar4,System_Action<HandGrabber>_TypeInfo);
						if (lVar5 == 0) {
							ThrowInvalidCastException(pSVar4,pSVar1);
						}
					}
					pSVar6 = func_0x025c3720(ppSVar8,lVar5,pSVar3);
					bVar2 = pSVar3 != pSVar6;
					pSVar3 = pSVar6;
				} while (bVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Action_HandGrabber__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_HandGrabber__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		System_Action_HandGrabber__o **ppSVar8;

		pWVar7 = this.grabbable;
		pSVar3 =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo,method);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_GunRecoil_OnGrabbed__,null);
		if (pWVar7 != null) {
			Wardraft_Interaction_Grabbable.remove_Grabbed(pWVar7,pSVar3);
			pWVar7 = this.grabbable;
			__this_00 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_GunRecoil_OnReleased__,null);
			if (pWVar7 != null) {
				ppSVar8 = &pWVar7.Released;
				pSVar3 = *ppSVar8;
				do {
					pSVar4 = System_Delegate.Remove(pSVar3,__this_00);
					pSVar1 = System_Action<HandGrabber>_TypeInfo;
					if (pSVar4 == null) {
						lVar5 = 0;
					}
					else {
						lVar5 = func_0x02600b70(pSVar4,System_Action<HandGrabber>_TypeInfo);
						if (lVar5 == 0) {
							ThrowInvalidCastException(pSVar4,pSVar1);
						}
					}
					pSVar6 = func_0x025c3720(ppSVar8,lVar5,pSVar3);
					bVar2 = pSVar3 != pSVar6;
					pSVar3 = pSVar6;
				} while (bVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnGrabbed(HandGrabber hand)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Quaternion_o UVar5;
		UnityEngine_Vector3_o UVar6;

		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 != null) {
			UVar6 = UnityEngine_Transform.get_localPosition(pUVar4);
			(this.baseLocalPosition).x = UVar6.x;
			(this.baseLocalPosition).y = UVar6.y;
			(this.baseLocalPosition).z = UVar6.z;
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 != null) {
				UVar5 = UnityEngine_Transform.get_localRotation(pUVar4);
				(this.baseLocalRotation).x = UVar5.x;
				(this.baseLocalRotation).y = UVar5.y;
				(this.baseLocalRotation).z = UVar5.z;
				(this.baseLocalRotation).w = UVar5.w;
				fVar1 = (this.baseLocalRotation).w;
				fVar2 = (this.baseLocalRotation).x;
				fVar3 = (this.baseLocalRotation).y;
				(this.lastTwoHandLocal).z = (this.baseLocalRotation).z;
				(this.lastTwoHandLocal).w = fVar1;
				(this.lastTwoHandLocal).x = fVar2;
				(this.lastTwoHandLocal).y = fVar3;
				this.hasBasePose = true;
				this.twoHandWeight = 0.0;
				this.kick = 0.0;
				this.pitch = 0.0;
				this.yaw = 0.0;
				this.roll = 0.0;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnReleased(HandGrabber hand)
	{
		this.hasBasePose = false;
		this.twoHandWeight = 0.0;
		this.kick = 0.0;
		this.pitch = 0.0;
		this.yaw = 0.0;
		this.roll = 0.0;
		if (this.aimFilter != null) {
			Wardraft_Weapons_ScopeAimFilter.Reset(this.aimFilter);
			this.stabilizedLastFrame = false;
			this.inertiaSet = false;
			this.inertiaLastFrame = false;
			this.hasLast = false;
			return;
		}
		ThrowNullReferenceException();
	}

	public void Kick(GunData data)
	{
		bool bVar1;
		Wardraft_Weapons_GunData_o *extraout_x1;
		Wardraft_Weapons_GunData_o *method_00;
		Wardraft_Interaction_Grabbable_o *x;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		method_00 = data;
		if (this.hasBasePose == false) {
			x = this.grabbable;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				return;
			}
			if (this.grabbable == null) goto LAB_027ca278;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
			if (bVar1) {
				return;
			}
			if (this.RemoteTwoHanded == false) goto LAB_027ca140;
		}
		else {
			bVar1 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(this,method_00);
			if (!bVar1) {
		LAB_027ca140:
				fVar5 = 1.0;
				fVar3 = 1.0;
				fVar4 = 1.0;
				if (data == null) goto LAB_027ca278;
				goto LAB_027ca1b0;
			}
		}
		if (data == null) {
		LAB_027ca278:
			ThrowNullReferenceException();
		}
		fVar3 = data.twoHandPitchMultiplier;
		fVar4 = data.twoHandYawMultiplier;
		fVar5 = data.twoHandKickMultiplier;
		LAB_027ca1b0:
		this.recoverySpeed = data.recoilRecoverySpeed;
		this.twoHandRecoveryMultiplier = data.twoHandRecoveryMultiplier;
		fVar2 = UnityEngine_Random.Range(1.0 - data.recoilPitchVariance,data.recoilPitchVariance + 1.0);
		this.kick = this.kick + fVar5 * data.recoilKickBack;
		fVar3 = this.pitch + fVar3 * fVar2 * data.recoilPitch;
		if (data.recoilMaxPitch <= fVar3) {
			fVar3 = data.recoilMaxPitch;
		}
		this.pitch = fVar3;
		fVar5 = this.yaw;
		fVar3 = UnityEngine_Random.Range(-data.recoilYawRandom,data.recoilYawRandom);
		fVar2 = data.recoilMaxYaw;
		fVar5 = fVar5 + fVar4 * fVar3;
		fVar6 = this.roll;
		fVar3 = fVar2;
		if (fVar5 <= fVar2) {
			fVar3 = fVar5;
		}
		if (fVar5 < -fVar2) {
			fVar3 = -fVar2;
		}
		this.yaw = fVar3;
		fVar3 = UnityEngine_Random.Range(-data.recoilRollRandom,data.recoilRollRandom);
		this.roll = fVar6 + fVar4 * fVar3;
		return;
	}

	public Vector3 get_PivotLocal()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_o UVar3;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		pUVar2 = this.pivot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (this.pivot != null) {
				UVar3 = UnityEngine_Transform.get_position(this.pivot);
				fStack_28 = UVar3.z;
				fStack_2c = UVar3.y;
				fStack_30 = UVar3.x;
				if (pUVar2 != null) {
					fStack_38 = 0.0;
					uStack_40 = 0;
					if (pcRam0000000005e1b3c8 == (code *)0x0) {
						pcRam0000000005e1b3c8 = (code *)func_0x026009d0(&UNK_0118a6cb /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b3c8)(pUVar2,&fStack_30,&uStack_40);
					UVar3.z = fStack_38;
					UVar3.x = (float)(undefined4)uStack_40;
					UVar3.y = (float)uStack_40._4_4_;
					return UVar3;
				}
			}
			ThrowNullReferenceException();
		}
		return UnityEngine_Vector3.zeroVector;
	}

	public bool RemoteOffset(out Quaternion rotation, out float back)
	{
		bool bVar1;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o UVar2;

		euler.x = this.pitch * -0.017453292;
		euler.y = this.yaw * 0.017453292;
		euler.z = this.roll * 0.017453292;
		UVar2 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
		rotation.x = UVar2.x;
		rotation.y = UVar2.y;
		rotation.z = UVar2.z;
		rotation.w = UVar2.w;
		*back = this.kick;
		if (this.hasBasePose == false) {
			if (((1e-05 < this.kick) || (0.001 < ABS(this.pitch))) || (0.001 < ABS(this.yaw))) {
				bVar1 = true;
			}
			else {
				bVar1 = 0.001 < ABS(this.roll);
			}
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public bool RecoilFreeDelta(out Matrix4x4 delta)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Quaternion_o UVar2;
		float fVar3;
		float fVar4;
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
		bool bVar18;
		UnityEngine_Transform_o *pUVar19;
		UnityEngine_Matrix4x4_StaticFields *pUVar20;
		UnityEngine_Matrix4x4_o UStack_370;
		UnityEngine_Matrix4x4_o UStack_330;
		UnityEngine_Matrix4x4_o UStack_2f0;
		UnityEngine_Matrix4x4_o UStack_2b0;
		UnityEngine_Matrix4x4_o UStack_270;
		UnityEngine_Matrix4x4_o UStack_230;
		UnityEngine_Matrix4x4_o UStack_1f0;
		UnityEngine_Matrix4x4_o UStack_1b0;
		UnityEngine_Matrix4x4_o UStack_170;
		UnityEngine_Matrix4x4_o UStack_130;
		UnityEngine_Matrix4x4_o UStack_f0;
		UnityEngine_Matrix4x4_o UStack_b0;

		UStack_b0.m22 = 0.0;
		UStack_b0.m32 = 0.0;
		UStack_b0.m02 = 0.0;
		UStack_b0.m12 = 0.0;
		UStack_b0.m23 = 0.0;
		UStack_b0.m33 = 0.0;
		UStack_b0.m03 = 0.0;
		UStack_b0.m13 = 0.0;
		UStack_b0.m20 = 0.0;
		UStack_b0.m30 = 0.0;
		UStack_b0.m00 = 0.0;
		UStack_b0.m10 = 0.0;
		UStack_b0.m21 = 0.0;
		UStack_b0.m31 = 0.0;
		UStack_b0.m01 = 0.0;
		UStack_b0.m11 = 0.0;
		UStack_f0.m22 = 0.0;
		UStack_f0.m32 = 0.0;
		UStack_f0.m02 = 0.0;
		UStack_f0.m12 = 0.0;
		UStack_f0.m23 = 0.0;
		UStack_f0.m33 = 0.0;
		UStack_f0.m03 = 0.0;
		UStack_f0.m13 = 0.0;
		UStack_f0.m20 = 0.0;
		UStack_f0.m30 = 0.0;
		UStack_f0.m00 = 0.0;
		UStack_f0.m10 = 0.0;
		UStack_f0.m21 = 0.0;
		UStack_f0.m31 = 0.0;
		UStack_f0.m01 = 0.0;
		UStack_f0.m11 = 0.0;
		pUVar20 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
		fVar7 = (pUVar20.identityMatrix).m32;
		fVar8 = (pUVar20.identityMatrix).m02;
		fVar9 = (pUVar20.identityMatrix).m12;
		fVar3 = (pUVar20.identityMatrix).m23;
		fVar4 = (pUVar20.identityMatrix).m33;
		fVar5 = (pUVar20.identityMatrix).m03;
		fVar6 = (pUVar20.identityMatrix).m13;
		fVar14 = (pUVar20.identityMatrix).m20;
		fVar15 = (pUVar20.identityMatrix).m30;
		fVar16 = (pUVar20.identityMatrix).m00;
		fVar17 = (pUVar20.identityMatrix).m10;
		fVar10 = (pUVar20.identityMatrix).m21;
		fVar11 = (pUVar20.identityMatrix).m31;
		fVar12 = (pUVar20.identityMatrix).m01;
		fVar13 = (pUVar20.identityMatrix).m11;
		delta.m22 = (pUVar20.identityMatrix).m22;
		delta.m32 = fVar7;
		delta.m02 = fVar8;
		delta.m12 = fVar9;
		delta.m23 = fVar3;
		delta.m33 = fVar4;
		delta.m03 = fVar5;
		delta.m13 = fVar6;
		delta.m20 = fVar14;
		delta.m30 = fVar15;
		delta.m00 = fVar16;
		delta.m10 = fVar17;
		delta.m21 = fVar10;
		delta.m31 = fVar11;
		delta.m01 = fVar12;
		delta.m11 = fVar13;
		if ((this.hasBasePose == false) || (this.hasLast == false)) {
			return false;
		}
		pUVar19 = UnityEngine_Component.get_transform(this);
		if (pUVar19 != null) {
			pUVar19 = UnityEngine_Transform.get_parent(pUVar19);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar18 = UnityEngine_Object.op_Equality(pUVar19,null);
			if (bVar18) {
				return false;
			}
			if (this.grabbable != null) {
				bVar18 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
				if (!bVar18) {
					return false;
				}
				if ((((this.kick <= 1e-05) && (ABS(this.pitch) <= 0.001)) && (ABS(this.yaw) <= 0.001)) && (ABS(this.roll) <= 0.001)) {
					return false;
				}
				pUVar19 = UnityEngine_Component.get_transform(this);
				if ((pUVar19 != null) && (pUVar19 = UnityEngine_Transform.get_parent(pUVar19), pUVar19 != null)) {
					UnityEngine_Transform.get_localToWorldMatrix(&UStack_170,pUVar19);
					UStack_130.m22 = UStack_170.m22;
					UStack_130.m32 = UStack_170.m32;
					UStack_130.m02 = UStack_170.m02;
					UStack_130.m12 = UStack_170.m12;
					UStack_130.m23 = UStack_170.m23;
					UStack_130.m33 = UStack_170.m33;
					UStack_130.m03 = UStack_170.m03;
					UStack_130.m13 = UStack_170.m13;
					UStack_130.m20 = UStack_170.m20;
					UStack_130.m30 = UStack_170.m30;
					UStack_130.m00 = UStack_170.m00;
					UStack_130.m10 = UStack_170.m10;
					UStack_130.m21 = UStack_170.m21;
					UStack_130.m31 = UStack_170.m31;
					UStack_130.m01 = UStack_170.m01;
					UStack_130.m11 = UStack_170.m11;
					UVar1 = this.lastLocalPos;
					UVar2 = this.lastLocalRot;
					UnityEngine_Matrix4x4.TRS(&UStack_1b0,UVar1,UVar2,UnityEngine_Vector3.oneVector);
					UStack_230.m20 = UStack_1b0.m20;
					UStack_230.m30 = UStack_1b0.m30;
					UStack_230.m00 = UStack_1b0.m00;
					UStack_230.m10 = UStack_1b0.m10;
					UStack_230.m21 = UStack_1b0.m21;
					UStack_230.m31 = UStack_1b0.m31;
					UStack_230.m01 = UStack_1b0.m01;
					UStack_230.m11 = UStack_1b0.m11;
					UStack_230.m22 = UStack_1b0.m22;
					UStack_230.m32 = UStack_1b0.m32;
					UStack_230.m02 = UStack_1b0.m02;
					UStack_230.m12 = UStack_1b0.m12;
					UStack_230.m23 = UStack_1b0.m23;
					UStack_230.m33 = UStack_1b0.m33;
					UStack_230.m03 = UStack_1b0.m03;
					UStack_230.m13 = UStack_1b0.m13;
					UStack_1f0.m20 = UStack_170.m20;
					UStack_1f0.m30 = UStack_170.m30;
					UStack_1f0.m00 = UStack_170.m00;
					UStack_1f0.m10 = UStack_170.m10;
					UStack_1f0.m21 = UStack_170.m21;
					UStack_1f0.m31 = UStack_170.m31;
					UStack_1f0.m01 = UStack_170.m01;
					UStack_1f0.m11 = UStack_170.m11;
					UStack_1f0.m22 = UStack_170.m22;
					UStack_1f0.m32 = UStack_170.m32;
					UStack_1f0.m02 = UStack_170.m02;
					UStack_1f0.m12 = UStack_170.m12;
					UStack_1f0.m23 = UStack_170.m23;
					UStack_1f0.m33 = UStack_170.m33;
					UStack_1f0.m03 = UStack_170.m03;
					UStack_1f0.m13 = UStack_170.m13;
					UnityEngine_Matrix4x4.op_Multiply(&UStack_1b0,&UStack_1f0,&UStack_230);
					UStack_b0.m20 = UStack_1b0.m20;
					UStack_b0.m30 = UStack_1b0.m30;
					UStack_b0.m00 = UStack_1b0.m00;
					UStack_b0.m10 = UStack_1b0.m10;
					UStack_b0.m21 = UStack_1b0.m21;
					UStack_b0.m31 = UStack_1b0.m31;
					UStack_b0.m01 = UStack_1b0.m01;
					UStack_b0.m11 = UStack_1b0.m11;
					UStack_b0.m22 = UStack_1b0.m22;
					UStack_b0.m32 = UStack_1b0.m32;
					UStack_b0.m02 = UStack_1b0.m02;
					UStack_b0.m12 = UStack_1b0.m12;
					UStack_b0.m23 = UStack_1b0.m23;
					UStack_b0.m33 = UStack_1b0.m33;
					UStack_b0.m03 = UStack_1b0.m03;
					UStack_b0.m13 = UStack_1b0.m13;
					UVar1 = this.lastFreeLocalPos;
					UVar2 = this.lastFreeLocalRot;
					UnityEngine_Matrix4x4.TRS(&UStack_1b0,UVar1,UVar2,UnityEngine_Vector3.oneVector);
					UStack_2b0.m20 = UStack_1b0.m20;
					UStack_2b0.m30 = UStack_1b0.m30;
					UStack_2b0.m00 = UStack_1b0.m00;
					UStack_2b0.m10 = UStack_1b0.m10;
					UStack_2b0.m21 = UStack_1b0.m21;
					UStack_2b0.m31 = UStack_1b0.m31;
					UStack_2b0.m01 = UStack_1b0.m01;
					UStack_2b0.m11 = UStack_1b0.m11;
					UStack_2b0.m22 = UStack_1b0.m22;
					UStack_2b0.m32 = UStack_1b0.m32;
					UStack_2b0.m02 = UStack_1b0.m02;
					UStack_2b0.m12 = UStack_1b0.m12;
					UStack_2b0.m23 = UStack_1b0.m23;
					UStack_2b0.m33 = UStack_1b0.m33;
					UStack_2b0.m03 = UStack_1b0.m03;
					UStack_2b0.m13 = UStack_1b0.m13;
					UStack_270.m20 = UStack_170.m20;
					UStack_270.m30 = UStack_170.m30;
					UStack_270.m00 = UStack_170.m00;
					UStack_270.m10 = UStack_170.m10;
					UStack_270.m21 = UStack_170.m21;
					UStack_270.m31 = UStack_170.m31;
					UStack_270.m01 = UStack_170.m01;
					UStack_270.m11 = UStack_170.m11;
					UStack_270.m22 = UStack_170.m22;
					UStack_270.m32 = UStack_170.m32;
					UStack_270.m02 = UStack_170.m02;
					UStack_270.m12 = UStack_170.m12;
					UStack_270.m23 = UStack_170.m23;
					UStack_270.m33 = UStack_170.m33;
					UStack_270.m03 = UStack_170.m03;
					UStack_270.m13 = UStack_170.m13;
					UnityEngine_Matrix4x4.op_Multiply(&UStack_1b0,&UStack_270,&UStack_2b0);
					UStack_f0.m20 = UStack_1b0.m20;
					UStack_f0.m30 = UStack_1b0.m30;
					UStack_f0.m00 = UStack_1b0.m00;
					UStack_f0.m10 = UStack_1b0.m10;
					UStack_f0.m21 = UStack_1b0.m21;
					UStack_f0.m31 = UStack_1b0.m31;
					UStack_f0.m01 = UStack_1b0.m01;
					UStack_f0.m11 = UStack_1b0.m11;
					UStack_f0.m22 = UStack_1b0.m22;
					UStack_f0.m32 = UStack_1b0.m32;
					UStack_f0.m02 = UStack_1b0.m02;
					UStack_f0.m12 = UStack_1b0.m12;
					UStack_f0.m23 = UStack_1b0.m23;
					UStack_f0.m33 = UStack_1b0.m33;
					UStack_f0.m03 = UStack_1b0.m03;
					UStack_f0.m13 = UStack_1b0.m13;
					UnityEngine_Matrix4x4.get_inverse(&UStack_1b0,&UStack_b0);
					UStack_370.m20 = UStack_1b0.m20;
					UStack_370.m30 = UStack_1b0.m30;
					UStack_370.m00 = UStack_1b0.m00;
					UStack_370.m10 = UStack_1b0.m10;
					UStack_370.m21 = UStack_1b0.m21;
					UStack_370.m31 = UStack_1b0.m31;
					UStack_370.m01 = UStack_1b0.m01;
					UStack_370.m11 = UStack_1b0.m11;
					UStack_370.m22 = UStack_1b0.m22;
					UStack_370.m32 = UStack_1b0.m32;
					UStack_370.m02 = UStack_1b0.m02;
					UStack_370.m12 = UStack_1b0.m12;
					UStack_370.m23 = UStack_1b0.m23;
					UStack_370.m33 = UStack_1b0.m33;
					UStack_370.m03 = UStack_1b0.m03;
					UStack_370.m13 = UStack_1b0.m13;
					UStack_330.m20 = UStack_f0.m20;
					UStack_330.m30 = UStack_f0.m30;
					UStack_330.m00 = UStack_f0.m00;
					UStack_330.m10 = UStack_f0.m10;
					UStack_330.m21 = UStack_f0.m21;
					UStack_330.m31 = UStack_f0.m31;
					UStack_330.m01 = UStack_f0.m01;
					UStack_330.m11 = UStack_f0.m11;
					UStack_330.m22 = UStack_f0.m22;
					UStack_330.m32 = UStack_f0.m32;
					UStack_330.m02 = UStack_f0.m02;
					UStack_330.m12 = UStack_f0.m12;
					UStack_330.m23 = UStack_f0.m23;
					UStack_330.m33 = UStack_f0.m33;
					UStack_330.m03 = UStack_f0.m03;
					UStack_330.m13 = UStack_f0.m13;
					UnityEngine_Matrix4x4.op_Multiply(&UStack_2f0,&UStack_330,&UStack_370);
					delta.m22 = UStack_2f0.m22;
					delta.m32 = UStack_2f0.m32;
					delta.m02 = UStack_2f0.m02;
					delta.m12 = UStack_2f0.m12;
					delta.m23 = UStack_2f0.m23;
					delta.m33 = UStack_2f0.m33;
					delta.m03 = UStack_2f0.m03;
					delta.m13 = UStack_2f0.m13;
					delta.m20 = UStack_2f0.m20;
					delta.m30 = UStack_2f0.m30;
					delta.m00 = UStack_2f0.m00;
					delta.m10 = UStack_2f0.m10;
					delta.m21 = UStack_2f0.m21;
					delta.m31 = UStack_2f0.m31;
					delta.m01 = UStack_2f0.m01;
					delta.m11 = UStack_2f0.m11;
					return true;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		bool bVar1;
		UnityEngine_Camera_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *pMVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar17;
		float fVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar32;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Vector3_o point_01;
		undefined8 uStack_c8;
		float fStack_c0;
		float fStack_bc;
		undefined8 uStack_b8;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;
		Wardraft_Weapons_GunRecoil_o *pWStack_a0;
		float fStack_98;
		float fStack_94;
		float fStack_90;
		undefined4 uStack_8c;
		float fVar16;

		uStack_c8 = 0;
		fStack_c0 = 0.0;
		fStack_bc = 0.0;
		uStack_b8 = 0;
		fStack_a8 = 0.0;
		fStack_a4 = 0.0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		fStack_98 = 0.0;
		fStack_94 = 0.0;
		fStack_90 = 0.0;
		uStack_8c = 0;
		pWStack_a0 = this;
		func_0x026009b8(&pWStack_a0,this);
		if (this.hasBasePose == false) {
		LAB_027ca8fc:
			if ((((0.0 < this.kick) || (this.pitch != 0.0)) || (this.yaw != 0.0)) || (this.roll != 0.0)) {
				fVar24 = this.recoverySpeed;
				fVar26 = 1.0;
				if (this.RemoteTwoHanded != false) {
					fVar26 = this.twoHandRecoveryMultiplier;
				}
				fVar8 = UnityEngine_Time.get_deltaTime();
				fVar26 = (float)func_0x05699b80(fVar26 * -fVar24 * fVar8);
				uVar20 = this.yaw;
				uVar21 = this.roll;
				uVar17 = this.kick;
				uVar19 = this.pitch;
				fVar26 = 1.0 - fVar26;
				fVar24 = fVar26;
				if (1.0 < fVar26) {
					fVar24 = 1.0;
				}
				if (fVar26 < 0.0) {
					fVar24 = 0.0;
				}
				fVar26 = (float)uVar17 + (0.0 - (float)uVar17) * fVar24;
				fVar8 = (float)uVar19 + (0.0 - (float)uVar19) * fVar24;
				fVar9 = (float)uVar20 + (0.0 - (float)uVar20) * fVar24;
				fVar24 = (float)uVar21 + (0.0 - (float)uVar21) * fVar24;
				this.yaw = fVar9;
				this.roll = fVar24;
				this.kick = fVar26;
				this.pitch = fVar8;
				if (((ABS(fVar9) < 0.001) && (fVar26 < 1e-05)) && ((ABS(fVar8) < 0.001 && (ABS(fVar24) < 0.001)))) {
					this.kick = 0.0;
					this.pitch = 0.0;
					this.yaw = 0.0;
					this.roll = 0.0;
				}
			}
			return;
		}
		if (this.grabbable == null) goto LAB_027cafb0;
		bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
		if (!bVar1) {
			if (this.hasBasePose != false) {
				return;
			}
			goto LAB_027ca8fc;
		}
		fVar24 = this.recoverySpeed;
		bVar1 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(this,method_00);
		fVar26 = 1.0;
		if (bVar1) {
			fVar26 = this.twoHandRecoveryMultiplier;
		}
		fVar8 = UnityEngine_Time.get_deltaTime();
		fVar26 = (float)func_0x05699b80(fVar26 * -fVar24 * fVar8);
		uVar14 = this.yaw;
		uVar15 = this.roll;
		uVar10 = this.kick;
		uVar12 = this.pitch;
		fVar26 = 1.0 - fVar26;
		fVar24 = fVar26;
		if (1.0 < fVar26) {
			fVar24 = 1.0;
		}
		if (fVar26 < 0.0) {
			fVar24 = 0.0;
		}
		this.yaw = (float)uVar14 + (0.0 - (float)uVar14) * fVar24;
		this.roll = (float)uVar15 + (0.0 - (float)uVar15) * fVar24;
		this.kick = (float)uVar10 + (0.0 - (float)uVar10) * fVar24;
		this.pitch = (float)uVar12 + (0.0 - (float)uVar12) * fVar24;
		pUVar7 = this.pivot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar1) {
			if (this.pivot == null) goto LAB_027cafb0;
			UVar29 = UnityEngine_Transform.get_localPosition(this.pivot);
			fStack_90 = UVar29.z;
			fStack_94 = UVar29.y;
			fStack_98 = UVar29.x;
			pMVar4 = extraout_x1_00;
		}
		else {
			pMVar4 = extraout_x1;
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_98 = (pUVar5.zeroVector).x;
			fStack_94 = (pUVar5.zeroVector).y;
			fStack_90 = (pUVar5.zeroVector).z;
		}
		UVar29.y = fStack_94;
		UVar29.x = fStack_98;
		UVar29.z = fStack_90;
		UVar32 = Wardraft_Weapons_GunRecoil.AimRotation(this,UVar29,pMVar4);
		UVar32 = Wardraft_Weapons_GunRecoil.Stabilize(this,UVar32,method_01);
		UVar32 = Wardraft_Weapons_GunRecoil.Inertia(this,UVar32,method_02);
		fStack_a4 = UVar32.w;
		fStack_a8 = UVar32.z;
		fStack_ac = UVar32.y;
		fStack_b0 = UVar32.x;
		pUVar7 = this.eyepiece;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
		fVar24 = 1.0;
		if ((bVar1) && (((0.0 < this.kick || (0.0 < this.pitch)) || ((this.yaw != 0.0 && (!NAN(this.yaw))))))) {
			pUVar7 = UnityEngine_Component.get_transform(this);
			if (pUVar7 == null) goto LAB_027cafb0;
			pUVar7 = UnityEngine_Transform.get_parent(pUVar7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar1) {
				pUVar7 = Wardraft_Weapons_LocalPlayerHead.Override;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (bVar1) {
					pUVar7 = Wardraft_Weapons_LocalPlayerHead.Override;
				}
				else {
					pUVar2 = UnityEngine_Camera.get_main();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pMVar4 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
					if (bVar1) {
						pUVar2 = UnityEngine_Camera.get_main();
						if (pUVar2 == null) goto LAB_027cafb0;
						pUVar7 = UnityEngine_Component.get_transform(pUVar2);
					}
					else {
						pUVar7 = Wardraft_Weapons_LocalPlayerHead.Get((ulong)bVar1,__,pMVar4);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
				fVar24 = 1.0;
				if (bVar1) {
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (((pUVar3 == null) || (pUVar3 = UnityEngine_Transform.get_parent(pUVar3), pUVar7 == null)) || (UVar29 = UnityEngine_Transform.get_position(pUVar7), pUVar3 == null)) goto LAB_027cafb0;
					UVar29 = UnityEngine_Transform.InverseTransformPoint(pUVar3,UVar29);
					fStack_bc = UVar29.x;
					uStack_b8 = UVar29._4_8_;
					pUVar7 = UnityEngine_Component.get_transform(this);
					if ((this.eyepiece == null) || (UVar29 = UnityEngine_Transform.get_position(this.eyepiece), pUVar7 == null)) goto LAB_027cafb0;
					UVar29 = UnityEngine_Transform.InverseTransformPoint(pUVar7,UVar29);
					fStack_c0 = UVar29.z;
					uStack_c8 = UVar29._0_8_;
					fVar26 = (float)Wardraft_Weapons_GunRecoil.<LateUpdate>g__Clear_50_0(0x3f800000,this,&fStack_b0,&uStack_c8);
					fVar24 = 1.0;
					if (fVar26 < this.eyeClearance) {
						fVar26 = (float)Wardraft_Weapons_GunRecoil.<LateUpdate>g__Clear_50_0(0,this,&fStack_b0,&uStack_c8);
						fVar24 = 0.0;
						if (this.eyeClearance <= fVar26) {
							fVar26 = 1.0;
							fVar24 = 0.0;
							iVar6 = 10;
							do {
								fVar8 = (fVar26 + fVar24) * 0.5;
								fVar9 = (float)Wardraft_Weapons_GunRecoil.<LateUpdate>g__Clear_50_0(fVar8,this,&fStack_b0,&uStack_c8);
								if (this.eyeClearance <= fVar9) {
									fVar24 = fVar8;
									fVar8 = fVar26;
								}
								fVar26 = fVar8;
								iVar6 = iVar6 + -1;
							} while (iVar6 != 0);
							if (fVar26 <= 0.0) {
								fVar24 = 0.0;
							}
						}
						this._LastEyeScale_k__BackingField = fVar24;
					}
				}
			}
			else {
				fVar24 = 1.0;
			}
		}
		uVar11 = this.yaw;
		uVar13 = this.roll;
		euler.y = (float)uVar11 * fVar24 * 0.017453292;
		euler.x = fVar24 * -this.pitch * 0.017453292;
		euler.z = (float)uVar13 * fVar24 * 0.017453292;
		UVar32 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
		fVar18 = UVar32.w;
		fVar16 = UVar32.z;
		fVar9 = UVar32.y;
		fVar26 = UVar32.x;
		fVar22 = (this.baseLocalPosition).x;
		fVar23 = (this.baseLocalPosition).y;
		fVar8 = (this.baseLocalPosition).z;
		UVar30.y = fStack_94;
		UVar30.x = fStack_98;
		UVar30.z = fStack_90;
		fVar27 = (fVar16 * fStack_ac + fStack_b0 * fVar18 + fVar26 * fStack_a4) - fVar9 * fStack_a8;
		fVar28 = (fVar26 * fStack_a8 + fVar18 * fStack_ac + fVar9 * fStack_a4) - fStack_b0 * fVar16;
		fVar25 = (fStack_b0 * fVar9 + fVar18 * fStack_a8 + fVar16 * fStack_a4) - fVar26 * fStack_ac;
		fVar26 = ((fVar18 * fStack_a4 - fStack_b0 * fVar26) - fVar9 * fStack_ac) - fVar16 * fStack_a8;
		UVar29 = UnityEngine_Quaternion.op_Multiply(this.baseLocalRotation,UVar30);
		UVar31.y = fStack_94;
		UVar31.x = fStack_98;
		UVar31.z = fStack_90;
		rotation_00.y = fVar28;
		rotation_00.x = fVar27;
		rotation_00.w = fVar26;
		rotation_00.z = fVar25;
		UVar30 = UnityEngine_Quaternion.op_Multiply(rotation_00,UVar31);
		UVar32.y = fStack_ac;
		UVar32.x = fStack_b0;
		UVar32.z = fStack_a8;
		UVar32.w = fStack_a4;
		pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar24 = fVar24 * this.kick;
		point_01.x = (pUVar5.backVector).x * fVar24;
		point_01.y = (pUVar5.backVector).y * fVar24;
		point_01.z = (pUVar5.backVector).z * fVar24;
		UVar31 = UnityEngine_Quaternion.op_Multiply(UVar32,point_01);
		pUVar7 = UnityEngine_Component.get_transform(this);
		if (pUVar7 != null) {
			fVar24 = ((fVar22 + UVar29.x) - UVar30.x) + UVar31.x;
			fVar9 = ((fVar23 + UVar29.y) - UVar30.y) + UVar31.y;
			fVar8 = ((fVar8 + UVar29.z) - UVar30.z) + UVar31.z;
			value.y = fVar9;
			value.x = fVar24;
			value.z = fVar8;
			UnityEngine_Transform.set_localPosition(pUVar7,value);
			pUVar7 = UnityEngine_Component.get_transform(this);
			if (pUVar7 != null) {
				value_00.w = fVar26;
				value_00.z = fVar25;
				value_00.y = fVar28;
				value_00.x = fVar27;
				UnityEngine_Transform.set_localRotation(pUVar7,value_00);
				if ((this.stabilizedLastFrame != false) || (this.inertiaLastFrame != false)) {
					pUVar7 = UnityEngine_Component.get_transform(this);
					if (pUVar7 == null) goto LAB_027cafb0;
					UVar32 = UnityEngine_Transform.get_rotation(pUVar7);
					(this.displayedWorldRotation).x = UVar32.x;
					(this.displayedWorldRotation).y = UVar32.y;
					(this.displayedWorldRotation).z = UVar32.z;
					(this.displayedWorldRotation).w = UVar32.w;
				}
				(this.lastLocalPos).x = fVar24;
				(this.lastLocalPos).y = fVar9;
				(this.lastLocalPos).z = fVar8;
				(this.lastLocalRot).x = fVar27;
				(this.lastLocalRot).y = fVar28;
				(this.lastLocalRot).z = fVar25;
				(this.lastLocalRot).w = fVar26;
				fVar8 = (this.baseLocalPosition).z;
				point.y = fStack_94;
				point.x = fStack_98;
				point.z = fStack_90;
				fVar24 = (this.baseLocalPosition).x;
				fVar26 = (this.baseLocalPosition).y;
				UVar29 = UnityEngine_Quaternion.op_Multiply(this.baseLocalRotation,point);
				rotation.y = fStack_ac;
				rotation.x = fStack_b0;
				rotation.z = fStack_a8;
				rotation.w = fStack_a4;
				point_00.y = fStack_94;
				point_00.x = fStack_98;
				point_00.z = fStack_90;
				UVar30 = UnityEngine_Quaternion.op_Multiply(rotation,point_00);
				(this.lastFreeLocalPos).x = (fVar24 + UVar29.x) - UVar30.x;
				(this.lastFreeLocalPos).y = (fVar26 + UVar29.y) - UVar30.y;
				(this.lastFreeLocalPos).z = (fVar8 + UVar29.z) - UVar30.z;
				this.hasLast = true;
				(this.lastFreeLocalRot).z = fStack_a8;
				(this.lastFreeLocalRot).w = fStack_a4;
				(this.lastFreeLocalRot).x = fStack_b0;
				(this.lastFreeLocalRot).y = fStack_ac;
				return;
			}
		}
		LAB_027cafb0:
		ThrowNullReferenceException();
	}

	public float get_EyeClearance()
	{
		return this.eyeClearance;
	}

	public float get_ScopeLength()
	{
		return this.scopeLength;
	}

	[CompilerGenerated]
	public float get_LastEyeScale()
	{
		return this._LastEyeScale_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastEyeScale(float value)
	{
		this._LastEyeScale_k__BackingField = value;
		return;
	}

	public Transform get_Eyepiece()
	{
		return this.eyepiece;
	}

	private Quaternion AimRotation(Vector3 pivotLocal)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		float fVar3;
		float fVar4;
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
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o UVar22;
		UnityEngine_Vector3_o toDirection;

		bVar1 = Wardraft_Weapons_GunRecoil.get_SteersAim(this,method);
		fVar11 = this.twoHandWeight;
		fVar12 = this.twoHandBlendSpeed;
		fVar4 = 1.0;
		if (!bVar1) {
			fVar4 = 0.0;
		}
		fVar3 = UnityEngine_Time.get_deltaTime();
		fVar5 = fVar12 * fVar3;
		fVar6 = fVar5;
		if (fVar4 - fVar11 < 0.0) {
			fVar6 = -(fVar12 * fVar3);
		}
		fVar12 = fVar11 + fVar6;
		if (ABS(fVar4 - fVar11) <= fVar5) {
			fVar12 = fVar4;
		}
		this.twoHandWeight = fVar12;
		if (0.0 < fVar12) {
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 == null) goto LAB_027cb40c;
			pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				bVar1 = Wardraft_Weapons_GunRecoil.get_SteersAim(this,method_00);
				if (bVar1) {
					pUVar2 = UnityEngine_Component.get_transform(this);
					if ((pUVar2 == null) || (pUVar2 = UnityEngine_Transform.get_parent(pUVar2), pUVar2 == null)) {
		LAB_027cb40c:
						ThrowNullReferenceException();
					}
					UVar21 = UnityEngine_Transform.get_rotation(pUVar2);
					fVar3 = UVar21.w;
					fVar6 = UVar21.z;
					fVar12 = UVar21.y;
					fVar4 = UVar21.x;
					fVar5 = (this.baseLocalRotation).x;
					fVar8 = (this.baseLocalRotation).y;
					fVar10 = (this.baseLocalRotation).z;
					fVar7 = (this.baseLocalRotation).w;
					fVar17 = (this.baseLocalPosition).z;
					fVar13 = (this.baseLocalPosition).x;
					fVar16 = (this.baseLocalPosition).y;
					fVar15 = (fVar6 * fVar5 + fVar3 * fVar8 + fVar12 * fVar7) - fVar4 * fVar10;
					fVar14 = (fVar4 * fVar8 + fVar3 * fVar10 + fVar6 * fVar7) - fVar12 * fVar5;
					fVar11 = ((fVar3 * fVar7 - fVar4 * fVar5) - fVar12 * fVar8) - fVar6 * fVar10;
					fVar4 = (fVar12 * fVar10 + fVar3 * fVar5 + fVar4 * fVar7) - fVar6 * fVar8;
					UVar18 = UnityEngine_Quaternion.op_Multiply(this.baseLocalRotation,pivotLocal);
					UVar18 = UnityEngine_Transform.TransformPoint(pUVar2,fVar13 + UVar18.x,fVar16 + UVar18.y,fVar17 + UVar18.z);
					UVar19 = Wardraft_Weapons_GunRecoil.get_SupportLocalPoint(this,method_01);
					UVar20.z = UVar19.z - pivotLocal.z;
					UVar20.x = UVar19.x - pivotLocal.x;
					UVar20.y = UVar19.y - pivotLocal.y;
					UVar21.y = fVar15;
					UVar21.x = fVar4;
					UVar21.w = fVar11;
					UVar21.z = fVar14;
					UVar19 = UnityEngine_Quaternion.op_Multiply(UVar21,UVar20);
					__this_00 = Wardraft_Weapons_GunRecoil.get_SupportHolder(this,method_02);
					if ((__this_00 == null) || (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 == null)) goto LAB_027cb40c;
					UVar20 = UnityEngine_Transform.get_position(__this_01);
					toDirection.x = UVar20.x - UVar18.x;
					toDirection.y = UVar20.y - UVar18.y;
					toDirection.z = UVar20.z - UVar18.z;
					if ((toDirection.z * toDirection.z + toDirection.x * toDirection.x + toDirection.y * toDirection.y <= 0.0025) || (UVar19.z * UVar19.z + UVar19.x * UVar19.x + UVar19.y * UVar19.y <= 1e-06)) {
						if (this.twoHandWeight < 1.0) {
							fVar4 = (this.baseLocalRotation).w;
							fVar11 = (this.baseLocalRotation).x;
							fVar12 = (this.baseLocalRotation).y;
							(this.lastTwoHandLocal).z = (this.baseLocalRotation).z;
							(this.lastTwoHandLocal).w = fVar4;
							(this.lastTwoHandLocal).x = fVar11;
							(this.lastTwoHandLocal).y = fVar12;
						}
					}
					else {
						UVar21 = UnityEngine_Quaternion.FromToRotation(UVar19,toDirection);
						fVar10 = UVar21.w;
						fVar7 = UVar21.z;
						fVar3 = UVar21.y;
						fVar12 = UVar21.x;
						UVar21 = UnityEngine_Transform.get_rotation(pUVar2);
						UVar21 = UnityEngine_Quaternion.Inverse(UVar21);
						fVar13 = UVar21.w;
						fVar8 = UVar21.z;
						fVar5 = UVar21.y;
						fVar6 = UVar21.x;
						fVar16 = (fVar14 * fVar3 + fVar4 * fVar10 + fVar11 * fVar12) - fVar15 * fVar7;
						fVar17 = (fVar4 * fVar7 + fVar15 * fVar10 + fVar11 * fVar3) - fVar14 * fVar12;
						fVar9 = (fVar15 * fVar12 + fVar14 * fVar10 + fVar11 * fVar7) - fVar4 * fVar3;
						fVar4 = ((fVar11 * fVar10 - fVar4 * fVar12) - fVar15 * fVar3) - fVar14 * fVar7;
						(this.lastTwoHandLocal).x = (fVar5 * fVar9 + fVar13 * fVar16 + fVar6 * fVar4) - fVar8 * fVar17;
						(this.lastTwoHandLocal).y = (fVar8 * fVar16 + fVar13 * fVar17 + fVar5 * fVar4) - fVar6 * fVar9;
						(this.lastTwoHandLocal).z = (fVar6 * fVar17 + fVar13 * fVar9 + fVar8 * fVar4) - fVar5 * fVar16;
						(this.lastTwoHandLocal).w = ((fVar13 * fVar4 - fVar6 * fVar16) - fVar5 * fVar17) - fVar8 * fVar9;
					}
				}
				UVar21 = UnityEngine_Quaternion.Slerp(this.baseLocalRotation,this.lastTwoHandLocal,this.twoHandWeight);
				fVar6 = UVar21.w;
				fVar12 = UVar21.z;
				fVar11 = UVar21.y;
				fVar4 = UVar21.x;
				goto LAB_027cb3ec;
			}
		}
		fVar4 = (this.baseLocalRotation).x;
		fVar11 = (this.baseLocalRotation).y;
		fVar12 = (this.baseLocalRotation).z;
		fVar6 = (this.baseLocalRotation).w;
		LAB_027cb3ec:
		UVar22.y = fVar11;
		UVar22.x = fVar4;
		UVar22.w = fVar6;
		UVar22.z = fVar12;
		return UVar22;
	}

	public void RefreshData(GunData data)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_GunData_o **ppWVar4;

		ppWVar4 = &this.gunData;
		*ppWVar4 = data;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void SetScope(ScopeView view, Transform lens, float length)
	{
		bool bVar1;
		Wardraft_Weapons_ScopeAimFilter_o *pWVar2;
		UnityEngine_Transform_o *pUVar3;

		pUVar3 = this.defaultEyepiece;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if ((bVar1) && (this.eyepieceSaved == false)) {
			this.defaultEyepiece = this.eyepiece;
			func_0x026009b8(&this.defaultEyepiece);
			this.eyepieceSaved = true;
			this.defaultScopeLength = this.scopeLength;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(view,null);
		if (!bVar1) {
			view =  UnityEngine_Component.GetComponentInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentInChildren<ScopeView>__);
		}
		this.scope = view;
		func_0x026009b8(&this.scope,view);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(lens,null);
		pUVar3 = lens;
		if (!bVar1) {
			pUVar3 = this.defaultEyepiece;
		}
		this.eyepiece = pUVar3;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(lens,null);
		if (!bVar1) {
			length = this.defaultScopeLength;
		}
		pWVar2 = this.aimFilter;
		this.scopeLength = length;
		if (pWVar2 != null) {
			pWVar2.initialized = false;
			pWVar2.speed = 0.0;
			return;
		}
		ThrowNullReferenceException();
	}

	public bool get_InertiaActive()
	{
		return this.inertiaLastFrame;
	}

	private Quaternion Inertia(Quaternion aimLocal)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x;
		float fVar3;
		float fVar4;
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
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Quaternion_o UVar16;
		UnityEngine_Quaternion_o a;

		fVar12 = aimLocal.w;
		fVar5 = aimLocal.z;
		fVar4 = aimLocal.y;
		fVar9 = aimLocal.x;
		x = this.gunData;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.gunData == null) {
		LAB_027cb7a8:
				ThrowNullReferenceException();
			}
			fVar14 = this.gunData.aimInertia;
			if (0.0001 < fVar14) {
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 == null) goto LAB_027cb7a8;
				pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
				if (!bVar1) {
					pUVar2 = UnityEngine_Component.get_transform(this);
					if ((pUVar2 == null) || (pUVar2 = UnityEngine_Transform.get_parent(pUVar2), pUVar2 == null)) goto LAB_027cb7a8;
					UVar16 = UnityEngine_Transform.get_rotation(pUVar2);
					fVar8 = UVar16.w;
					fVar7 = UVar16.z;
					fVar6 = UVar16.y;
					fVar3 = UVar16.x;
					fVar11 = (fVar9 * fVar7 + fVar4 * fVar8 + fVar12 * fVar6) - fVar5 * fVar3;
					fVar13 = (fVar5 * fVar6 + fVar9 * fVar8 + fVar12 * fVar3) - fVar4 * fVar7;
					fVar10 = (fVar4 * fVar3 + fVar5 * fVar8 + fVar12 * fVar7) - fVar9 * fVar6;
					fVar9 = ((fVar12 * fVar8 - fVar9 * fVar3) - fVar4 * fVar6) - fVar5 * fVar7;
					if (this.inertiaSet == false) {
						(this.inertiaWorld).x = fVar13;
						(this.inertiaWorld).y = fVar11;
						(this.inertiaWorld).z = fVar10;
						(this.inertiaWorld).w = fVar9;
						this.inertiaSet = true;
					}
					else {
						fVar4 = UnityEngine_Time.get_deltaTime();
						fVar4 = (float)func_0x05699b80(-fVar4 / fVar14);
						UVar16.y = fVar11;
						UVar16.x = fVar13;
						UVar16.w = fVar9;
						UVar16.z = fVar10;
						UVar16 = UnityEngine_Quaternion.Slerp(this.inertiaWorld,UVar16,1.0 - fVar4);
						fVar3 = UVar16.w;
						fVar14 = UVar16.z;
						fVar12 = UVar16.y;
						fVar4 = UVar16.x;
						(this.inertiaWorld).x = fVar4;
						(this.inertiaWorld).y = fVar12;
						(this.inertiaWorld).z = fVar14;
						fVar5 = (float)NEON_fminnm(ABS(fVar9 * fVar3 + fVar10 * fVar14 + fVar13 * fVar4 + fVar11 * fVar12), 0x3f800000);
						(this.inertiaWorld).w = fVar3;
						if (fVar5 <= 0.999999) {
							fVar5 = (float)func_0x05699b20();
							fVar5 = (fVar5 + fVar5) * 57.29578;
							if (10.0 < fVar5) {
								if (fVar5 != 0.0) {
									fVar5 = 10.0 / fVar5;
									if (1.0 < fVar5) {
										fVar5 = 1.0;
									}
									a.y = fVar11;
									a.x = fVar13;
									a.w = fVar9;
									a.z = fVar10;
									UVar16 = UnityEngine_Quaternion.SlerpUnclamped(a,UVar16,fVar5);
									fVar3 = UVar16.w;
									fVar14 = UVar16.z;
									fVar12 = UVar16.y;
									fVar4 = UVar16.x;
								}
								(this.inertiaWorld).x = fVar4;
								(this.inertiaWorld).y = fVar12;
								(this.inertiaWorld).z = fVar14;
								(this.inertiaWorld).w = fVar3;
							}
						}
					}
					this.inertiaLastFrame = true;
					UVar16 = UnityEngine_Transform.get_rotation(pUVar2);
					UVar16 = UnityEngine_Quaternion.Inverse(UVar16);
					fVar6 = UVar16.w;
					fVar3 = UVar16.z;
					fVar14 = UVar16.y;
					fVar12 = UVar16.x;
					fVar7 = (this.inertiaWorld).x;
					fVar8 = (this.inertiaWorld).w;
					fVar10 = (this.inertiaWorld).z;
					fVar11 = (this.inertiaWorld).y;
					fVar9 = (fVar14 * fVar10 + fVar6 * fVar7 + fVar12 * fVar8) - fVar3 * fVar11;
					fVar4 = (fVar3 * fVar7 + fVar6 * fVar11 + fVar14 * fVar8) - fVar12 * fVar10;
					fVar5 = (fVar12 * fVar11 + fVar6 * fVar10 + fVar3 * fVar8) - fVar14 * fVar7;
					fVar12 = ((fVar6 * fVar8 - fVar12 * fVar7) - fVar14 * fVar11) - fVar3 * fVar10;
					goto LAB_027cb4f4;
				}
			}
		}
		this.inertiaSet = false;
		this.inertiaLastFrame = false;
		LAB_027cb4f4:
		UVar15.y = fVar4;
		UVar15.x = fVar9;
		UVar15.w = fVar12;
		UVar15.z = fVar5;
		return UVar15;
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Quaternion_c *pUVar5;
		Wardraft_Weapons_ScopeAimFilter_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Quaternion_StaticFields *pUVar6;

		this.twoHandBlendSpeed = 12.0;
		this.recoverySpeed = 12.0;
		this.twoHandRecoveryMultiplier = 1.0;
		__this_00 =  func_0x02600c80(Wardraft_Weapons_ScopeAimFilter_TypeInfo,method);
		Wardraft_Weapons_ScopeAimFilter.ctor(__this_00);
		this.aimFilter = __this_00;
		func_0x026009b8(&this.aimFilter,__this_00);
		pUVar5 = UnityEngine_Quaternion_TypeInfo;
		pUVar6 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar6.identityQuaternion).w;
		fVar2 = (pUVar6.identityQuaternion).x;
		fVar3 = (pUVar6.identityQuaternion).y;
		(this.lastLocalRot).z = (pUVar6.identityQuaternion).z;
		(this.lastLocalRot).w = fVar1;
		(this.lastLocalRot).x = fVar2;
		(this.lastLocalRot).y = fVar3;
		pUVar6 = pUVar5.static_fields;
		fVar1 = (pUVar6.identityQuaternion).z;
		fVar2 = (pUVar6.identityQuaternion).w;
		fVar3 = (pUVar6.identityQuaternion).x;
		fVar4 = (pUVar6.identityQuaternion).y;
		this.eyeClearance = 0.05;
		this.scopeLength = 0.32;
		this._LastEyeScale_k__BackingField = 1.0;
		(this.lastFreeLocalRot).z = fVar1;
		(this.lastFreeLocalRot).w = fVar2;
		(this.lastFreeLocalRot).x = fVar3;
		(this.lastFreeLocalRot).y = fVar4;
		pUVar6 = pUVar5.static_fields;
		fVar1 = (pUVar6.identityQuaternion).w;
		fVar2 = (pUVar6.identityQuaternion).x;
		fVar3 = (pUVar6.identityQuaternion).y;
		(this.lastTwoHandLocal).z = (pUVar6.identityQuaternion).z;
		(this.lastTwoHandLocal).w = fVar1;
		(this.lastTwoHandLocal).x = fVar2;
		(this.lastTwoHandLocal).y = fVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[CompilerGenerated]
	private float <LateUpdate>g__Clear|50_0(float s, ref GunRecoil.<>c__DisplayClass50_0 , ref GunRecoil.<>c__DisplayClass50_1 )
	{
		UnityEngine_Vector3_StaticFields *pUVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;

		fVar4 = param_3.x;
		fVar7 = param_3.y;
		UVar21.y = (float)*(undefined8 *)(param_2 + 0x70) * param_1 * 0.017453292;
		fVar10 = param_3.z;
		fVar14 = param_3.w;
		UVar21.x = -*(float *)(param_2 + 0x6c) * param_1 * 0.017453292;
		UVar21.z = (float)((ulong)*(undefined8 *)(param_2 + 0x70) >> 0x20) * param_1 * 0.017453292;
		UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar21);
		fVar15 = UVar20.w;
		fVar9 = UVar20.z;
		fVar6 = UVar20.y;
		fVar16 = UVar20.x;
		fVar11 = *(float *)(param_2 + 0x50);
		fVar18 = (fVar7 * fVar9 + fVar14 * fVar16 + fVar4 * fVar15) - fVar10 * fVar6;
		fVar5 = *(float *)(param_2 + 0x48);
		fVar8 = *(float *)(param_2 + 0x4c);
		fVar19 = (fVar10 * fVar16 + fVar14 * fVar6 + fVar7 * fVar15) - fVar4 * fVar9;
		fVar17 = (fVar4 * fVar6 + fVar14 * fVar9 + fVar10 * fVar15) - fVar7 * fVar16;
		fVar16 = ((fVar14 * fVar15 - fVar4 * fVar16) - fVar7 * fVar6) - fVar10 * fVar9;
		UVar21 = UnityEngine_Quaternion.op_Multiply(*(param_2 + 0x54), *&param_3[1].z);
		UVar20.y = fVar19;
		UVar20.x = fVar18;
		UVar20.w = fVar16;
		UVar20.z = fVar17;
		UVar22 = UnityEngine_Quaternion.op_Multiply(UVar20,*&param_3[1].z);
		UVar20 = *param_3;
		param_1 = *(float *)(param_2 + 0x68) * param_1;
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		UVar23.x = (pUVar1.backVector).x * param_1;
		UVar23.y = (pUVar1.backVector).y * param_1;
		UVar23.z = (pUVar1.backVector).z * param_1;
		UVar23 = UnityEngine_Quaternion.op_Multiply(UVar20,UVar23);
		fVar9 = ((fVar5 + UVar21.x) - UVar22.x) + UVar23.x;
		fVar6 = ((fVar8 + UVar21.y) - UVar22.y) + UVar23.y;
		fVar8 = ((fVar11 + UVar21.z) - UVar22.z) + UVar23.z;
		rotation.w = fVar16;
		rotation.z = fVar17;
		rotation.y = fVar19;
		rotation.x = fVar18;
		UVar21 = UnityEngine_Quaternion.op_Multiply(rotation,*param_4);
		uVar12 = param_4.x;
		uVar13 = param_4.y;
		fVar15 = param_4.z;
		fVar4 = fVar9 + UVar21.x;
		fVar5 = fVar6 + UVar21.y;
		fVar7 = fVar8 + UVar21.z;
		fVar10 = *(float *)(param_2 + 0x104);
		pUVar1 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar2 = (pUVar1.forwardVector).x;
		uVar3 = (pUVar1.forwardVector).y;
		UVar22.x = (float)uVar12 + (float)uVar2 * fVar10;
		UVar22.z = fVar15 + (pUVar1.forwardVector).z * fVar10;
		rotation_00.w = fVar16;
		rotation_00.z = fVar17;
		rotation_00.y = fVar19;
		rotation_00.x = fVar18;
		UVar22.y = (float)uVar13 + (float)uVar3 * fVar10;
		UVar21 = UnityEngine_Quaternion.op_Multiply(rotation_00,UVar22);
		fVar10 = param_4[1].x;
		fVar11 = param_4[1].y;
		fVar16 = (fVar9 + UVar21.x) - fVar4;
		fVar6 = (fVar6 + UVar21.y) - fVar5;
		fVar9 = (fVar8 + UVar21.z) - fVar7;
		fVar8 = param_4[1].z;
		fVar15 = (fVar9 * (fVar8 - fVar7) + (fVar10 - fVar4) * fVar16 + (fVar11 - fVar5) * fVar6) / (fVar9 * fVar9 + fVar16 * fVar16 + fVar6 * fVar6);
		if (fVar15 < 0.0) {
			fVar15 = 0.0;
		}
		fVar10 = fVar10 - (fVar4 + fVar16 * fVar15);
		fVar11 = fVar11 - (fVar5 + fVar6 * fVar15);
		fVar8 = fVar8 - (fVar7 + fVar9 * fVar15);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar8 * fVar8 + fVar10 * fVar10 + fVar11 * fVar11);
	}
}

