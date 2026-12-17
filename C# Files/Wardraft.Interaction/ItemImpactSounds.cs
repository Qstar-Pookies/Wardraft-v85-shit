// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[DisallowMultipleComponent]
public class ItemImpactSounds : MonoBehaviour // TypeDefIndex: 679
{
	// Fields
	[CompilerGenerated]
	private Action<SurfaceType, Vector3, float> Impact; // 0x20
	[CompilerGenerated]
	private int <PlayCount>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <LastIntensity>k__BackingField; // 0x2C
	[CompilerGenerated]
	private SurfaceType <LastSurface>k__BackingField; // 0x30
	[CompilerGenerated]
	private static int <TotalPlayed>k__BackingField; // 0x0
	private Grabbable grabbable; // 0x38
	private Rigidbody body; // 0x40
	private float lastTime; // 0x48

	// Properties
	public int PlayCount { get; set; }
	public float LastIntensity { get; set; }
	public SurfaceType LastSurface { get; set; }
	public static int TotalPlayed { get; set; }

	// Methods

	[CompilerGenerated]
	public void add_Impact(Action<SurfaceType, Vector3, float> value)
	{
		System_Action_SurfaceType__Vector3__float__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_SurfaceType__Vector3__float__o *pSVar5;
		System_Action_SurfaceType__Vector3__float__o *a;

		a = this.Impact;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<SurfaceType,_Vector3,_float>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<SurfaceType,_Vector3,_float>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.Impact,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Impact(Action<SurfaceType, Vector3, float> value)
	{
		System_Action_SurfaceType__Vector3__float__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_SurfaceType__Vector3__float__o *pSVar5;
		System_Action_SurfaceType__Vector3__float__o *source;

		source = this.Impact;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<SurfaceType,_Vector3,_float>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<SurfaceType,_Vector3,_float>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.Impact,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public int get_PlayCount()
	{
		return this._PlayCount_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PlayCount(int value)
	{
		this._PlayCount_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LastIntensity()
	{
		return this._LastIntensity_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastIntensity(float value)
	{
		this._LastIntensity_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public SurfaceType get_LastSurface()
	{
		return this._LastSurface_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastSurface(SurfaceType value)
	{
		this._LastSurface_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_TotalPlayed()
	{
		return Wardraft_Interaction_ItemImpactSounds._TotalPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_TotalPlayed(int value)
	{
		Wardraft_Interaction_ItemImpactSounds._TotalPlayed_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		bool bVar1;
		Wardraft_Interaction_Grabbable_o *pWVar2;
		UnityEngine_Rigidbody_o *pUVar3;
		MethodInfo *pMVar4;
		Wardraft_Audio_ItemImpactAudio_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		ulonglong uVar5;
		uint uVar6;
		Wardraft_Audio_ItemImpactAudio_ItemSounds_array *pWVar7;
		uint uVar8;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_array *pWVar9;
		long lVar10;
		Wardraft_Audio_ItemImpactAudio_SurfaceSounds_o *pWVar11;

		pWVar2 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		this.grabbable = pWVar2;
		func_0x026009b8();
		pUVar3 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		this.body = pUVar3;
		func_0x026009b8(&this.body,pUVar3);
		pMVar4 = 0x0;
		if (Wardraft_Audio_ItemImpactAudio.preloaded == false) {
			x = Wardraft_Audio_ItemImpactAudio.Get(pMVar4);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (x == null) {
		LAB_02c80c04:
					ThrowNullReferenceException();
				}
				pWVar7 = x.items;
				if (pWVar7 != null) {
					Wardraft_Audio_ItemImpactAudio.preloaded = true;
					uVar5 = pWVar7.Length;
					if (0 < (int)uVar5) {
						uVar8 = 0;
						pMVar4 = extraout_x1;
						do {
							if ((uint)uVar5 <= uVar8) {
		LAB_02c80c08:
								ThrowIndexOutOfRangeException();
							}
							if (pWVar7[(int)uVar8] == null) goto LAB_02c80c04;
							pWVar9 = pWVar7[(int)uVar8].surfaces;
							if ((pWVar9 != null) && (uVar6 = (uint)pWVar9.Length, 0 < (int)uVar6)) {
								lVar10 = 0;
								do {
									if (uVar6 <= (uint)lVar10) goto LAB_02c80c08;
									pWVar11 = pWVar9[lVar10];
									if (pWVar11 == null) goto LAB_02c80c04;
									Wardraft_Audio_ItemImpactAudio.<PreloadAll>g__Load_17_0(pWVar11.main,pMVar4);
									Wardraft_Audio_ItemImpactAudio.<PreloadAll>g__Load_17_0(pWVar11.layer,method_00);
									uVar6 = (uint)pWVar9.Length;
									lVar10 = lVar10 + 1;
									pMVar4 = extraout_x1_00;
								} while ((int)lVar10 < (int)uVar6);
								uVar5 = pWVar7.Length;
							}
							uVar8 = uVar8 + 1;
						} while ((int)uVar8 < (int)uVar5);
					}
				}
			}
		}
		return;
	}

	private void OnCollisionEnter(Collision collision)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Audio_ItemImpactAudio_o *__this_00;
		UnityEngine_Collider_o *other;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		UnityEngine_Object_o *x;
		float speed;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_ContactPoint_o UStack_c0;
		UnityEngine_ContactPoint_o UStack_90;

		UStack_90.m_Impulse.x = 0.0;
		UStack_90.m_Impulse.y = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		UStack_90.m_OtherColliderInstanceID = 0;
		UStack_90.m_Separation = 0.0;
		UStack_90.m_Impulse.z = 0.0;
		UStack_90.m_ThisColliderInstanceID = 0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		pWVar3 = this.grabbable;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (!bVar1) {
			x = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (this.body == null) {
		LAB_0286d200:
					ThrowNullReferenceException();
				}
				bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
				if (!bVar1) {
					pWVar3 = this.grabbable;
					if (pWVar3 == null) goto LAB_0286d200;
					if ((pWVar3._SimulatePhysics_k__BackingField != false) && (bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar3,method_00), !bVar1)) {
						pWVar3 = this.grabbable;
						if (pWVar3 == null) goto LAB_0286d200;
						if (((pWVar3._IsAttached_k__BackingField == false) && (pWVar3._HeldElsewhere_k__BackingField == false)) && (pWVar3.impactSound != 0)) {
							__this_00 = Wardraft_Audio_ItemImpactAudio.Get();
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
							if (!bVar1) {
								if (collision == null) goto LAB_0286d200;
								iVar2 = UnityEngine_Collision.get_contactCount(collision);
								if (iVar2 != 0) {
									method_02 = 0x0;
									UnityEngine_Collision.GetContact(&UStack_c0,collision,0);
									UStack_90.m_Point.z = UStack_c0.m_Point.z;
									UStack_90.m_Normal.x = UStack_c0.m_Normal.x;
									UStack_90.m_Point.x = UStack_c0.m_Point.x;
									UStack_90.m_Point.y = UStack_c0.m_Point.y;
									UStack_90.m_Impulse.x = UStack_c0.m_Impulse.x;
									UStack_90.m_Impulse.y = UStack_c0.m_Impulse.y;
									UStack_90.m_Normal.y = UStack_c0.m_Normal.y;
									UStack_90.m_Normal.z = UStack_c0.m_Normal.z;
									UStack_90.m_OtherColliderInstanceID = UStack_c0.m_OtherColliderInstanceID;
									UStack_90.m_Separation = UStack_c0.m_Separation;
									UStack_90.m_Impulse.z = UStack_c0.m_Impulse.z;
									UStack_90.m_ThisColliderInstanceID = UStack_c0.m_ThisColliderInstanceID;
									UVar7 = UnityEngine_Collision.get_relativeVelocity(collision);
									fVar6 = UVar7.z;
									fVar4 = UVar7.y;
									fVar5 = UVar7.x;
									UVar7 = UnityEngine_ContactPoint.get_normal(&UStack_90);
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (__this_00 == null) goto LAB_0286d200;
									speed = ABS(fVar6 * UVar7.z + fVar5 * UVar7.x + fVar4 * UVar7.y);
									fVar5 = SQRT(fVar6 * fVar6 + fVar5 * fVar5 + fVar4 * fVar4) * 0.35;
									if (speed <= fVar5) {
										speed = fVar5;
									}
									fVar5 = Wardraft_Audio_ItemImpactAudio.Intensity(__this_00,speed);
									if (0.0 <= fVar5) {
										fVar4 = UnityEngine_Time.get_time();
										fVar6 = fVar4 - this.lastTime;
										if (__this_00.cooldown <= fVar6) {
											if (fVar6 < __this_00.bounceWindow) {
												fVar5 = fVar5 * __this_00.bounceVolume;
											}
											this.lastTime = fVar4;
											other = UnityEngine_Collision.get_collider(collision);
											UVar7 = UnityEngine_ContactPoint.get_point(&UStack_90);
											iVar2 = Wardraft_Interaction_ItemImpactSounds.SurfaceOf(other,UVar7,method_01);
											UVar7 = UnityEngine_ContactPoint.get_point(&UStack_90);
											Wardraft_Interaction_ItemImpactSounds.Play(this,iVar2,UVar7,fVar5,method_02);
										}
									}
								}
							}
						}
					}
				}
			}
		}
		return;
	}

	public void Play(SurfaceType surface, Vector3 point, float intensity)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Interaction_ItemImpactSounds_StaticFields *pWVar3;
		System_Action_SurfaceType__Vector3__float__o *pSVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;
		Wardraft_Interaction_Grabbable_o *pWVar6;
		undefined4 in_register_00005064;

		ppWVar5 = &this.grabbable;
		pWVar6 = *ppWVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar2) {
			pWVar6 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
			this.grabbable = pWVar6;
			func_0x026009b8(ppWVar5,pWVar6);
		}
		if (*ppWVar5 != null) {
			Wardraft_Audio_ItemImpactAudio.Play((*ppWVar5).impactSound,surface,point,intensity);
			this._PlayCount_k__BackingField = this._PlayCount_k__BackingField + 1;
			pWVar3 = Wardraft_Interaction_ItemImpactSounds_TypeInfo.static_fields;
			iVar1 = pWVar3._TotalPlayed_k__BackingField;
			if (cRam0000000005e09d30 == '\0') {
				func_0x02600a0c(&Wardraft_Interaction_ItemImpactSounds_TypeInfo);
				cRam0000000005e09d30 = '\x01';
				pWVar3 = Wardraft_Interaction_ItemImpactSounds_TypeInfo.static_fields;
			}
			pWVar3._TotalPlayed_k__BackingField = iVar1 + 1;
			pSVar4 = this.Impact;
			this._LastIntensity_k__BackingField = intensity;
			this._LastSurface_k__BackingField = surface;
			if (pSVar4 != null) {
				(*(code *)pSVar4.invoke_impl) (point.x,point.y,point.z,CONCAT44(in_register_00005064,intensity), pSVar4.method_code,surface,pSVar4.method);
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static SurfaceType SurfaceOf(Collider other)
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		MethodInfo *extraout_x1;
		int iVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(other,null);
		if (bVar1) {
			return 4;
		}
		pUVar2 =  UnityEngine_Component.GetComponentInParent<object>(other,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (bVar1) {
			pUVar2 =  UnityEngine_Component.GetComponentInParent<object>(other,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				return 3;
			}
		}
		iVar3 = 4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(other,null);
		if (!bVar1) {
			if (other == null) {
		LAB_02891ea0:
				ThrowNullReferenceException();
			}
			pUVar2 =  UnityEngine_Component.GetComponentInParent<object>(other,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (pUVar2 == null) goto LAB_02891ea0;
				iVar3 = *(int *)&pUVar2[1].monitor;
			}
		}
		return iVar3;
	}

	public static SurfaceType SurfaceOf(Collider other, Vector3 point)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *pUVar3;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(other,null);
		if (bVar1) {
			return 4;
		}
		pUVar3 =  UnityEngine_Component.GetComponentInParent<object>(other,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			pUVar3 =  UnityEngine_Component.GetComponentInParent<object>(other,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				return 3;
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(other,null);
		if (bVar1) {
			return 4;
		}
		if (other != null) {
			pUVar3 =  UnityEngine_Component.GetComponentInParent<object>(other,  Method_UnityEngine_Component_GetComponentInParent<ImpactSurface>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) {
				return 4;
			}
			if (pUVar3 != null) {
				iVar2 = (*pUVar3.klass[1]._1.image) (point.x,point.y,point.z,pUVar3,pUVar3.klass[1]._1.gc_desc);
				return iVar2;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.lastTime = -10.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

