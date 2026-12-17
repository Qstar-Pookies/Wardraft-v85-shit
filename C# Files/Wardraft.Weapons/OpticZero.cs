// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[DefaultExecutionOrder(30000)]
public class OpticZero : MonoBehaviour // TypeDefIndex: 139
{
	// Fields
	[SerializeField]
	private Gun gun; // 0x20
	[SerializeField]
	private Renderer lens; // 0x28
	[SerializeField]
	[Tooltip("Longest path followed (m); bullets that hit nothing put the centre at the end of it.")]
	private float maxRange; // 0x30
	[Tooltip("Step time used for the prediction when it can't use the real frame time (s).")]
	[SerializeField]
	private float fallbackStep; // 0x34
	public static bool ForceActive; // 0x0
	[CompilerGenerated]
	private Vector3 <TargetWorld>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <HasTarget>k__BackingField; // 0x44
	private Grabbable grabbable; // 0x48
	private MaterialPropertyBlock block; // 0x50
	private static readonly int TargetId; // 0x4
	private bool applied; // 0x58
	private int projects; // 0x5C
	private static readonly int FixedId; // 0x8

	// Properties
	public Gun Gun { get; }
	public Transform Lens { get; }
	public Vector3 TargetWorld { get; set; }
	public bool HasTarget { get; set; }
	private bool Projects { get; }

	// Methods

	public Gun get_Gun()
	{
		return this.gun;
	}

	public Transform get_Lens()
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.lens;
			if (pUVar2 != null) {
				if (pcRam0000000005e1ad48 == (code *)0x0) {
					pcRam0000000005e1ad48 = (code *)func_0x026009d0(&UNK_0118d537 /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
				}
				pUVar3 = (*pcRam0000000005e1ad48)(pUVar2);
				return pUVar3;
			}
			ThrowNullReferenceException();
		}
		return 0x0;
	}

	[CompilerGenerated]
	public Vector3 get_TargetWorld()
	{
		return this._TargetWorld_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TargetWorld(Vector3 value)
	{
		(this._TargetWorld_k__BackingField).x = value.x;
		(this._TargetWorld_k__BackingField).y = value.y;
		(this._TargetWorld_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public bool get_HasTarget()
	{
		return this._HasTarget_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HasTarget(bool value)
	{
		this._HasTarget_k__BackingField = value;
		return;
	}

	public void Setup(Gun g, Renderer lensRenderer)
	{
		this.gun = g;
		func_0x026009b8();
		this.lens = lensRenderer;
		func_0x026009b8(&this.lens,lensRenderer);
		this.projects = -1;
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Gun_o **ppWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar5;
		Wardraft_Weapons_Gun_o *pWVar6;

		ppWVar4 = &this.gun;
		pWVar6 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar3) {
			pWVar6 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<Gun>__);
			this.gun = pWVar6;
		}
		else {
			pWVar6 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
			pWVar5 = 0x0;
			if (bVar3) {
				pWVar5 =  UnityEngine_Component.GetComponent<object>(*ppWVar4,  Method_UnityEngine_Component_GetComponent<Grabbable>__);
			}
			ppWVar4 = (Wardraft_Weapons_Gun_o **)&this.grabbable;
			*ppWVar4 = pWVar5;
		}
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

	private bool get_Projects()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		int iVar2;
		UnityEngine_Object_o *pUVar3;
		float fVar4;

		iVar2 = this.projects;
		if (-1 < iVar2) goto LAB_028c5c1c;
		pUVar3 = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		pUVar3 = 0x0;
		if (bVar1) {
			if (this.lens == null) goto LAB_028c5c44;
			pUVar3 =  UnityEngine_Renderer.get_sharedMaterial(this.lens);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((Wardraft_Weapons_OpticZero_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar3 == null) goto LAB_028c5c44;
			bVar1 = UnityEngine_Material.HasProperty(pUVar3, Wardraft_Weapons_OpticZero.TargetId);
			if (bVar1) {
				if ((Wardraft_Weapons_OpticZero_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Material.HasProperty(pUVar3, Wardraft_Weapons_OpticZero.FixedId);
				if (bVar1) {
					if ((Wardraft_Weapons_OpticZero_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar4 = UnityEngine_Material.GetFloat(pUVar3, Wardraft_Weapons_OpticZero.FixedId);
					if (0.5 < fVar4) {
						iVar2 = 0;
						goto joined_r0x028c5bf4;
					}
				}
				iVar2 = 1;
			}
			else {
				iVar2 = 0;
			}
		joined_r0x028c5bf4:
			if (this == null) {
		LAB_028c5c44:
				ThrowNullReferenceException();
			}
		}
		else {
			iVar2 = 0;
		}
		this.projects = iVar2;
		iVar2 = this.projects;
		LAB_028c5c1c:
		return iVar2 == 1;
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Weapons_Gun_o *x;
		UnityEngine_Object_o *pUVar3;
		Wardraft_Interaction_Grabbable_o *x_00;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector3_o UVar9;

		x = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar3 = this.lens;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if ((!bVar1) || (bVar1 = Wardraft_Weapons_OpticZero.get_Projects(this,method_00), !bVar1)) goto LAB_028c5d58;
			method_01 = extraout_x1_00;
			if ((Wardraft_Weapons_OpticZero_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_01;
			}
			if (Wardraft_Weapons_OpticZero.ForceActive == false) {
				x_00 = this.grabbable;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grabbable);
					method_01 = extraout_x1_02;
					if (bVar1) goto LAB_028c5d0c;
				}
				goto LAB_028c5d58;
			}
		LAB_028c5d0c:
			Wardraft_Weapons_OpticZero.Predict(this,-1.0,method_01);
		}
		else {
		LAB_028c5d58:
			if (this.applied == false) {
				return;
			}
			this._HasTarget_k__BackingField = false;
		}
		pUVar3 = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return;
		}
		ppUVar4 = &this.block;
		if (*ppUVar4 == null) {
			pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
			*ppUVar4 = pUVar2;
			func_0x026009b8(ppUVar4,pUVar2);
		}
		if (this.lens != null) {
			UnityEngine_Renderer.GetPropertyBlock(this.lens,this.block);
			if (this._HasTarget_k__BackingField == false) {
				fVar7 = 1.0;
				fVar6 = 0.0;
				fVar5 = 0.0;
				uVar8 = 0;
			}
			else {
				if ((this.lens == null) || (__this_00 = UnityEngine_Component.get_transform(this.lens), __this_00 == null)) goto LAB_028c63c8;
				UVar9 = UnityEngine_Transform.InverseTransformPoint(__this_00,this._TargetWorld_k__BackingField);
				fVar7 = UVar9.z;
				fVar6 = UVar9.y;
				fVar5 = UVar9.x;
				uVar8 = 0;
				if (this._HasTarget_k__BackingField != false) {
					uVar8 = 0x3f800000;
				}
			}
			pUVar2 = *ppUVar4;
			if ((Wardraft_Weapons_OpticZero_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar2 != null) {
				value.y = fVar6;
				value.x = fVar5;
				value.w = (float)uVar8;
				value.z = fVar7;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar2,Wardraft_Weapons_OpticZero.TargetId,value);
				if (this.lens != null) {
					UnityEngine_Renderer.SetPropertyBlock(this.lens,this.block);
					this.applied = this._HasTarget_k__BackingField;
					return;
				}
			}
		}
		LAB_028c63c8:
		ThrowNullReferenceException();
	}

	public void Predict(float stepSeconds = -1)
	{
		float maxDistance;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o origin;
		bool bVar1;
		int iVar2;
		int layerMask;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Gun_o *pWVar3;
		Wardraft_Weapons_GunData_o *x;
		UnityEngine_Transform_o *x_00;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined8 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o direction_00;
		UnityEngine_RaycastHit_o UStack_110;
		UnityEngine_RaycastHit_o UStack_e0;
		UnityEngine_Vector3_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;

		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_e0.m_UV.y = 0.0;
		UStack_e0.m_Collider = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		pWVar3 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = this.gun;
			if (pWVar3 == null) goto LAB_028c6224;
			x = pWVar3.data;
		}
		else {
			pWVar3 = this.gun;
			x = 0x0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		x_00 = 0x0;
		if (bVar1) {
			if (this.gun == null) goto LAB_028c6224;
			x_00 = this.gun.muzzle;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			if (!bVar1) {
				if (stepSeconds <= 0.0) {
					fVar4 = UnityEngine_Time.get_smoothDeltaTime();
					if (fVar4 <= 0.0001) {
						stepSeconds = this.fallbackStep;
					}
					else {
						fVar4 = UnityEngine_Time.get_smoothDeltaTime();
						stepSeconds = 0.0069444445;
						if ((0.0069444445 <= fVar4) && (stepSeconds = fVar4, 0.033333335 < fVar4)) {
							stepSeconds = 0.033333335;
						}
					}
				}
				if ((this.gun == null) || (Wardraft_Weapons_Gun.GetAimRay(this.gun,&UStack_a0,&UStack_b0), fVar4 = UStack_b0.z, uVar7 = UStack_b0._0_8_, x == null)) {
		LAB_028c6224:
					ThrowNullReferenceException();
				}
				fVar5 = x.bulletSpeed;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar17 = UnityEngine_Physics.get_gravity();
				fVar9 = x.bulletGravity;
				fVar10 = x.bulletSpeed * x.bulletLifetime;
				maxDistance = this.maxRange;
				if (fVar10 <= this.maxRange) {
					maxDistance = fVar10;
				}
				if (1e-06 <= ABS(fVar9)) {
					if (0.0 < maxDistance) {
						fVar10 = UVar17.z * fVar9;
						fVar11 = (float)uVar7 * fVar5;
						fVar12 = SUB84(uVar7,4) * fVar5;
						fVar4 = fVar4 * fVar5;
						fVar5 = UVar17.x * fVar9;
						fVar9 = UVar17.y * fVar9;
						fVar15 = 0.0;
						fVar8 = stepSeconds * stepSeconds * 0.5;
						iVar2 = 0x201;
						do {
							iVar2 = iVar2 + -1;
							if (iVar2 == 0) break;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar13 = fVar5 * fVar8 + stepSeconds * fVar11;
							fVar14 = fVar9 * fVar8 + stepSeconds * fVar12;
							fVar16 = fVar8 * fVar10 + stepSeconds * fVar4;
							fVar6 = SQRT(fVar13 * fVar13 + fVar14 * fVar14 + fVar16 * fVar16);
							if (fVar6 <= 0.0) break;
							UVar17.z = UStack_a0.z;
							UVar17.x = UStack_a0.x;
							UVar17.y = UStack_a0.y;
							layerMask = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(x.bulletHitMask).m_Mask);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Physics_TypeInfo);
							}
							direction_00.x = fVar13 / fVar6;
							direction_00.z = fVar16 / fVar6;
							direction_00.y = fVar14 / fVar6;
							bVar1 = UnityEngine_Physics.Raycast(UVar17,direction_00,&UStack_110,fVar6,layerMask,1);
							if (bVar1) {
								UVar17 = UnityEngine_RaycastHit.get_point(&UStack_110);
								UStack_a0.z = UVar17.z;
								(this._TargetWorld_k__BackingField).x = UVar17.x;
								(this._TargetWorld_k__BackingField).y = UVar17.y;
								goto LAB_028c61d8;
							}
							fVar11 = fVar5 * stepSeconds + fVar11;
							fVar12 = fVar9 * stepSeconds + fVar12;
							fVar15 = fVar15 + fVar6;
							UStack_a0.z = fVar16 + UStack_a0.z;
							fVar4 = stepSeconds * fVar10 + fVar4;
							fVar6 = UStack_a0.y;
							UStack_a0.x = fVar13 + UStack_a0.x;
							UStack_a0.y = fVar14 + fVar6;
						} while (fVar15 < maxDistance);
					}
					(this._TargetWorld_k__BackingField).x = UStack_a0.x;
					(this._TargetWorld_k__BackingField).y = UStack_a0.y;
					(this._TargetWorld_k__BackingField).z = UStack_a0.z;
				}
				else {
					origin.z = UStack_a0.z;
					origin.x = UStack_a0.x;
					origin.y = UStack_a0.y;
					direction.z = UStack_b0.z;
					direction.x = UStack_b0.x;
					direction.y = UStack_b0.y;
					iVar2 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(x.bulletHitMask).m_Mask);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					bVar1 = UnityEngine_Physics.Raycast(origin,direction,&UStack_e0,maxDistance,iVar2,1);
					if (bVar1) {
						UVar17 = UnityEngine_RaycastHit.get_point(&UStack_e0);
						UStack_a0.z = UVar17.z;
						uVar7 = UVar17._0_8_;
					}
					else {
						uVar7 = CONCAT44(UStack_a0.y + UStack_b0.y * maxDistance, UStack_a0.x + UStack_b0.x * maxDistance);
						UStack_a0.z = UStack_a0.z + maxDistance * UStack_b0.z;
					}
					(this._TargetWorld_k__BackingField).x = (float)(int)uVar7;
					(this._TargetWorld_k__BackingField).y = (float)(int)((ulong)uVar7 >> 0x20);
		LAB_028c61d8:
					(this._TargetWorld_k__BackingField).z = UStack_a0.z;
				}
				bVar1 = true;
				goto LAB_028c61e0;
			}
		}
		bVar1 = false;
		LAB_028c61e0:
		this._HasTarget_k__BackingField = bVar1;
		return;
	}

	private void Apply()
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o **ppUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		undefined4 uVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector4_o value;

		x = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		ppUVar3 = &this.block;
		if (*ppUVar3 == null) {
			pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
			*ppUVar3 = pUVar2;
			func_0x026009b8(ppUVar3,pUVar2);
		}
		if (this.lens != null) {
			UnityEngine_Renderer.GetPropertyBlock(this.lens,this.block);
			if (this._HasTarget_k__BackingField == false) {
				fVar6 = 1.0;
				fVar5 = 0.0;
				fVar4 = 0.0;
				uVar7 = 0;
			}
			else {
				if ((this.lens == null) || (__this_00 = UnityEngine_Component.get_transform(this.lens), __this_00 == null)) goto LAB_028c63c8;
				UVar8 = UnityEngine_Transform.InverseTransformPoint(__this_00,this._TargetWorld_k__BackingField);
				fVar6 = UVar8.z;
				fVar5 = UVar8.y;
				fVar4 = UVar8.x;
				uVar7 = 0;
				if (this._HasTarget_k__BackingField != false) {
					uVar7 = 0x3f800000;
				}
			}
			pUVar2 = *ppUVar3;
			if ((Wardraft_Weapons_OpticZero_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar2 != null) {
				value.y = fVar5;
				value.x = fVar4;
				value.w = (float)uVar7;
				value.z = fVar6;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar2,Wardraft_Weapons_OpticZero.TargetId,value);
				if (this.lens != null) {
					UnityEngine_Renderer.SetPropertyBlock(this.lens,this.block);
					this.applied = this._HasTarget_k__BackingField;
					return;
				}
			}
		}
		LAB_028c63c8:
		ThrowNullReferenceException();
	}

	public Vector3 CenterDirectionFrom(Vector3 eye)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Object_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		if (this._HasTarget_k__BackingField == false) {
			x = this.lens;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				UVar7 = UnityEngine_Transform.get_forward(__this_00);
				fVar6 = UVar7.z;
				fVar5 = UVar7.y;
				fVar4 = UVar7.x;
			}
			else {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar2.forwardVector).x;
				fVar5 = (pUVar2.forwardVector).y;
				fVar6 = (pUVar2.forwardVector).z;
			}
		}
		else {
			fVar4 = (this._TargetWorld_k__BackingField).x;
			fVar5 = (this._TargetWorld_k__BackingField).y;
			fVar6 = (this._TargetWorld_k__BackingField).z;
			fVar4 = fVar4 - eye.x;
			fVar5 = fVar5 - eye.y;
			fVar6 = fVar6 - eye.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_Math_TypeInfo,method);
			}
			fVar3 = SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5);
			if (fVar3 <= 1e-05) {
				pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar2.zeroVector).x;
				fVar5 = (pUVar2.zeroVector).y;
				fVar6 = (pUVar2.zeroVector).z;
			}
			else {
				fVar4 = fVar4 / fVar3;
				fVar5 = fVar5 / fVar3;
				fVar6 = fVar6 / fVar3;
			}
		}
		UVar7.y = fVar5;
		UVar7.x = fVar4;
		UVar7.z = fVar6;
		return UVar7;
	}

	public void .ctor()
	{
		this.projects = -1;
		this.maxRange = 400.0;
		this.fallbackStep = 0.013888889;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Target");
		Wardraft_Weapons_OpticZero.TargetId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Fixed");
		Wardraft_Weapons_OpticZero.FixedId = iVar1;
		return;
	}
}

