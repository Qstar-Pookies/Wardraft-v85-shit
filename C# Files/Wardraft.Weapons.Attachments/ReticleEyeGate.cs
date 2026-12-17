// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
[DisallowMultipleComponent]
public sealed class ReticleEyeGate : MonoBehaviour // TypeDefIndex: 175
{
	// Fields
	private static readonly int AimEyeId; // 0x0
	private static readonly int OtherEyeId; // 0x4
	private Renderer lens; // 0x20
	private Gun gun; // 0x28
	private MaterialPropertyBlock mpb; // 0x30
	private Vector4 shownAim; // 0x38
	private Vector4 shownOther; // 0x48
	[CompilerGenerated]
	private int <DrawnEye>k__BackingField; // 0x58

	// Properties
	public int DrawnEye { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_DrawnEye()
	{
		return this._DrawnEye_k__BackingField;
	}

	[CompilerGenerated]
	private void set_DrawnEye(int value)
	{
		this._DrawnEye_k__BackingField = value;
		return;
	}

	public void Setup(Gun g, Renderer lensRenderer)
	{
		UnityEngine_Vector4_o *pUVar1;
		UnityEngine_Vector4_o *pUVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Weapons_SightEye_EyePick_o *pWVar5;
		UnityEngine_Renderer_o *pUVar6;
		UnityEngine_Vector4_StaticFields *pUVar7;
		UnityEngine_MaterialPropertyBlock_o *pUVar8;
		Wardraft_Weapons_Gun_o **ppWVar9;
		UnityEngine_MaterialPropertyBlock_o **ppUVar10;
		Wardraft_Weapons_Gun_o *pWVar11;
		UnityEngine_Object_o *x;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;

		ppWVar9 = &this.gun;
		*ppWVar9 = g;
		func_0x026009b8(ppWVar9,g);
		this.lens = lensRenderer;
		func_0x026009b8(&this.lens,lensRenderer);
		pWVar11 = *ppWVar9;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar11,null);
		if (bVar3) {
			Wardraft_Weapons_SightEye_EyePick.Reset(pWVar5);
		}
		x = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			pWVar11 = this.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar11,null);
			if (!bVar3) {
				if (this.gun != null) {
					iVar4 = Wardraft_Weapons_Gun.UpdateAimEye(this.gun);
					this._DrawnEye_k__BackingField = iVar4;
					if (iVar4 < 0) {
						fVar13 = 0.0;
						fVar14 = 0.0;
						fVar15 = 0.0;
						fVar16 = 0.0;
						pUVar7 = UnityEngine_Vector4_TypeInfo.static_fields;
						fVar12 = (pUVar7.zeroVector).w;
						pUVar1 = &pUVar7.zeroVector;
						pUVar2 = &pUVar7.zeroVector;
					}
					else {
						if ((this.gun == null) || (pWVar5 = this.gun.EyePick, pWVar5 == null)) goto LAB_029babfc;
						fVar13 = (pWVar5._AimEye_k__BackingField).x;
						fVar14 = (pWVar5._AimEye_k__BackingField).y;
						fVar15 = (pWVar5._AimEye_k__BackingField).z;
						pUVar7 = (UnityEngine_Vector4_StaticFields *)&pWVar5._OtherEye_k__BackingField;
						pUVar1 = &pWVar5._OtherEye_k__BackingField;
						pUVar2 = &pWVar5._OtherEye_k__BackingField;
						fVar16 = 1.0;
						fVar12 = 1.0;
					}
					fVar17 = (pUVar7.zeroVector).x;
					fVar18 = pUVar1.y;
					fVar19 = pUVar2.z;
					ppUVar10 = &this.mpb;
					pUVar8 = *ppUVar10;
					(this.shownAim).x = fVar13;
					(this.shownAim).y = fVar14;
					(this.shownAim).z = fVar15;
					(this.shownAim).w = fVar16;
					(this.shownOther).x = fVar17;
					(this.shownOther).y = fVar18;
					(this.shownOther).z = fVar19;
					(this.shownOther).w = fVar12;
					if (pUVar8 == null) {
						pUVar8 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
						UnityEngine_MaterialPropertyBlock.ctor(pUVar8);
						*ppUVar10 = pUVar8;
						func_0x026009b8(ppUVar10,pUVar8);
					}
					if (this.lens != null) {
						UnityEngine_Renderer.GetPropertyBlock(this.lens,*ppUVar10);
						pUVar8 = *ppUVar10;
						if ((Wardraft_Weapons_Attachments_ReticleEyeGate_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar8 != null) {
							value.y = fVar14;
							value.x = fVar13;
							value.w = fVar16;
							value.z = fVar15;
							UnityEngine_MaterialPropertyBlock.SetVector(pUVar8,Wardraft_Weapons_Attachments_ReticleEyeGate. AimEyeId,value);
							if (*ppUVar10 != null) {
								value_00.y = fVar18;
								value_00.x = fVar17;
								value_00.w = fVar12;
								value_00.z = fVar19;
								UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar10, Wardraft_Weapons_Attachments_ReticleEyeGate. OtherEyeId,value_00);
								pUVar6 = this.lens;
								if (pUVar6 != null) {
									pUVar8 = *ppUVar10;
									if (pcRam0000000005e1a1c0 == (code *)0x0) {
										pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
									}
									(*pcRam0000000005e1a1c0)(pUVar6,pUVar8);
									return;
								}
							}
						}
					}
				}
		LAB_029babfc:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void LateUpdate()
	{
		UnityEngine_Vector4_o *pUVar1;
		UnityEngine_Vector4_o *pUVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Renderer_o *pUVar5;
		UnityEngine_Vector4_StaticFields *pUVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		Wardraft_Weapons_SightEye_EyePick_o *pWVar8;
		UnityEngine_MaterialPropertyBlock_o **ppUVar9;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Gun_o *x_00;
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
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;

		x = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			x_00 = this.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x_00,null);
			if (!bVar3) {
				if (this.lens != null) {
					bVar3 = UnityEngine_Renderer.get_isVisible(this.lens);
					if ((!bVar3) && (this._DrawnEye_k__BackingField < 0)) {
						return;
					}
					if (this.gun != null) {
						iVar4 = Wardraft_Weapons_Gun.UpdateAimEye(this.gun);
						this._DrawnEye_k__BackingField = iVar4;
						if (iVar4 < 0) {
							fVar15 = 0.0;
							fVar16 = 0.0;
							fVar17 = 0.0;
							fVar18 = 0.0;
							pUVar6 = UnityEngine_Vector4_TypeInfo.static_fields;
							fVar14 = (pUVar6.zeroVector).w;
							pUVar1 = &pUVar6.zeroVector;
							pUVar2 = &pUVar6.zeroVector;
						}
						else {
							if ((this.gun == null) || (pWVar8 = this.gun.EyePick, pWVar8 == null)) goto LAB_029babfc;
							fVar15 = (pWVar8._AimEye_k__BackingField).x;
							fVar16 = (pWVar8._AimEye_k__BackingField).y;
							fVar17 = (pWVar8._AimEye_k__BackingField).z;
							pUVar6 = (UnityEngine_Vector4_StaticFields *)&pWVar8._OtherEye_k__BackingField;
							pUVar1 = &pWVar8._OtherEye_k__BackingField;
							pUVar2 = &pWVar8._OtherEye_k__BackingField;
							fVar18 = 1.0;
							fVar14 = 1.0;
						}
						fVar19 = (pUVar6.zeroVector).x;
						fVar20 = pUVar1.y;
						fVar21 = pUVar2.z;
						fVar10 = fVar15 - (this.shownAim).x;
						fVar11 = fVar16 - (this.shownAim).y;
						fVar12 = fVar17 - (this.shownAim).z;
						fVar13 = fVar18 - (this.shownAim).w;
						if ((fVar13 * fVar13 + fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11 < 9.9999994e-11) && (fVar10 = fVar19 - (this.shownOther).x, fVar11 = fVar20 - (this.shownOther).y, fVar12 = fVar21 - (this.shownOther).z, fVar13 = fVar14 - (this.shownOther).w, fVar13 * fVar13 + fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11 < 9.9999994e-11)) {
							return;
						}
						ppUVar9 = &this.mpb;
						pUVar7 = *ppUVar9;
						(this.shownAim).x = fVar15;
						(this.shownAim).y = fVar16;
						(this.shownAim).z = fVar17;
						(this.shownAim).w = fVar18;
						(this.shownOther).x = fVar19;
						(this.shownOther).y = fVar20;
						(this.shownOther).z = fVar21;
						(this.shownOther).w = fVar14;
						if (pUVar7 == null) {
							pUVar7 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
							UnityEngine_MaterialPropertyBlock.ctor(pUVar7);
							*ppUVar9 = pUVar7;
							func_0x026009b8(ppUVar9,pUVar7);
						}
						if (this.lens != null) {
							UnityEngine_Renderer.GetPropertyBlock(this.lens,*ppUVar9);
							pUVar7 = *ppUVar9;
							if ((Wardraft_Weapons_Attachments_ReticleEyeGate_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pUVar7 != null) {
								value.y = fVar16;
								value.x = fVar15;
								value.w = fVar18;
								value.z = fVar17;
								UnityEngine_MaterialPropertyBlock.SetVector(pUVar7,Wardraft_Weapons_Attachments_ReticleEyeGate_TypeInfo.static_fields .AimEyeId,value);
								if (*ppUVar9 != null) {
									value_00.y = fVar20;
									value_00.x = fVar19;
									value_00.w = fVar14;
									value_00.z = fVar21;
									UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar9,Wardraft_Weapons_Attachments_ReticleEyeGate_TypeInfo. static_fields.OtherEyeId,value_00);
									pUVar5 = this.lens;
									if (pUVar5 != null) {
										pUVar7 = *ppUVar9;
										if (pcRam0000000005e1a1c0 == (code *)0x0) {
											pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
										}
										(*pcRam0000000005e1a1c0)(pUVar5,pUVar7);
										return;
									}
								}
							}
						}
					}
				}
		LAB_029babfc:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void Refresh(bool force)
	{
		UnityEngine_Vector4_o *pUVar1;
		UnityEngine_Vector4_o *pUVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Renderer_o *pUVar5;
		UnityEngine_Vector4_StaticFields *pUVar6;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		Wardraft_Weapons_SightEye_EyePick_o *pWVar8;
		UnityEngine_MaterialPropertyBlock_o **ppUVar9;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Gun_o *x_00;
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
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;

		x = this.lens;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			return;
		}
		x_00 = this.gun;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar3) {
			return;
		}
		if (!force) {
			if (this.lens == null) goto LAB_029babfc;
			bVar3 = UnityEngine_Renderer.get_isVisible(this.lens);
			if ((!bVar3) && (this._DrawnEye_k__BackingField < 0)) {
				return;
			}
		}
		if (this.gun != null) {
			iVar4 = Wardraft_Weapons_Gun.UpdateAimEye(this.gun);
			this._DrawnEye_k__BackingField = iVar4;
			if (iVar4 < 0) {
				fVar15 = 0.0;
				fVar16 = 0.0;
				fVar17 = 0.0;
				fVar18 = 0.0;
				pUVar6 = UnityEngine_Vector4_TypeInfo.static_fields;
				fVar14 = (pUVar6.zeroVector).w;
				pUVar1 = &pUVar6.zeroVector;
				pUVar2 = &pUVar6.zeroVector;
			}
			else {
				if ((this.gun == null) || (pWVar8 = this.gun.EyePick, pWVar8 == null)) goto LAB_029babfc;
				fVar15 = (pWVar8._AimEye_k__BackingField).x;
				fVar16 = (pWVar8._AimEye_k__BackingField).y;
				fVar17 = (pWVar8._AimEye_k__BackingField).z;
				pUVar6 = (UnityEngine_Vector4_StaticFields *)&pWVar8._OtherEye_k__BackingField;
				pUVar1 = &pWVar8._OtherEye_k__BackingField;
				pUVar2 = &pWVar8._OtherEye_k__BackingField;
				fVar18 = 1.0;
				fVar14 = 1.0;
			}
			fVar19 = (pUVar6.zeroVector).x;
			fVar20 = pUVar1.y;
			fVar21 = pUVar2.z;
			if (((!force) && (fVar10 = fVar15 - (this.shownAim).x, fVar11 = fVar16 - (this.shownAim).y, fVar12 = fVar17 - (this.shownAim).z, fVar13 = fVar18 - (this.shownAim).w, fVar13 * fVar13 + fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11 < 9.9999994e-11)) && (fVar10 = fVar19 - (this.shownOther).x, fVar11 = fVar20 - (this.shownOther).y, fVar12 = fVar21 - (this.shownOther).z, fVar13 = fVar14 - (this.shownOther).w, fVar13 * fVar13 + fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11 < 9.9999994e-11)) {
				return;
			}
			ppUVar9 = &this.mpb;
			pUVar7 = *ppUVar9;
			(this.shownAim).x = fVar15;
			(this.shownAim).y = fVar16;
			(this.shownAim).z = fVar17;
			(this.shownAim).w = fVar18;
			(this.shownOther).x = fVar19;
			(this.shownOther).y = fVar20;
			(this.shownOther).z = fVar21;
			(this.shownOther).w = fVar14;
			if (pUVar7 == null) {
				pUVar7 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar7);
				*ppUVar9 = pUVar7;
				func_0x026009b8(ppUVar9,pUVar7);
			}
			if (this.lens != null) {
				UnityEngine_Renderer.GetPropertyBlock(this.lens,*ppUVar9);
				pUVar7 = *ppUVar9;
				if ((Wardraft_Weapons_Attachments_ReticleEyeGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar7 != null) {
					value.y = fVar16;
					value.x = fVar15;
					value.w = fVar18;
					value.z = fVar17;
					UnityEngine_MaterialPropertyBlock.SetVector(pUVar7,Wardraft_Weapons_Attachments_ReticleEyeGate. AimEyeId,value);
					if (*ppUVar9 != null) {
						value_00.y = fVar20;
						value_00.x = fVar19;
						value_00.w = fVar14;
						value_00.z = fVar21;
						UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar9,Wardraft_Weapons_Attachments_ReticleEyeGate. OtherEyeId,value_00);
						pUVar5 = this.lens;
						if (pUVar5 != null) {
							pUVar7 = *ppUVar9;
							if (pcRam0000000005e1a1c0 == (code *)0x0) {
								pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a1c0)(pUVar5,pUVar7);
							return;
						}
					}
				}
			}
		}
		LAB_029babfc:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this._DrawnEye_k__BackingField = -1;
		(this.shownAim).z = 0.0;
		(this.shownAim).w = -1.0;
		(this.shownAim).x = 0.0;
		(this.shownAim).y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_AimEye");
		Wardraft_Weapons_Attachments_ReticleEyeGate.AimEyeId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_OtherEye");
		Wardraft_Weapons_Attachments_ReticleEyeGate.OtherEyeId = iVar1;
		return;
	}
}

