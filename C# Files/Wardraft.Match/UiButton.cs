// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class UiButton // TypeDefIndex: 534
{
	// Fields
	public readonly Transform Root; // 0x10
	public readonly TextMeshPro Label; // 0x18
	public readonly Vector2 Size; // 0x20
	public bool On; // 0x28
	private readonly MeshFilter plate; // 0x30
	private readonly MeshFilter border; // 0x38
	private readonly Mesh[] plainMeshes; // 0x40
	private Mesh[] meshes; // 0x48
	private bool hover; // 0x50
	private float pressedAt; // 0x54

	// Methods

	public void SetTint(Nullable<Color> tint)
	{
		long lVar1;
		UnityEngine_Vector2_o size;
		Wardraft_Match_MatchUi_c *method_00;
		UnityEngine_Mesh_array *pUVar2;
		UnityEngine_MeshFilter_o *pUVar3;
		UnityEngine_Mesh_o *pUVar4;
		UnityEngine_Color_o tint_00;

		if (tint.hasValue == false) {
			pUVar2 = this.plainMeshes;
		}
		else {
			size = this.Size;
			tint_00 = System_Nullable<Color>.get_Value(tint,Method_System_Nullable<Color>_get_Value__);
			method_00 = Wardraft_Match_MatchUi_TypeInfo;
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pUVar2 = Wardraft_Match_MatchUi.ButtonMeshesTinted(size,tint_00,method_00);
		}
		if (pUVar2 == this.meshes) {
			return;
		}
		this.meshes = pUVar2;
		func_0x026009b8();
		pUVar2 = this.meshes;
		if (pUVar2 != null) {
			if ((uint)pUVar2.Length <= (uint)this.hover) {
		LAB_02804ebc:
				ThrowIndexOutOfRangeException();
			}
			if (this.plate != null) {
				UnityEngine_MeshFilter.set_sharedMesh(this.plate,pUVar2[this.hover]);
				pUVar2 = this.meshes;
				lVar1 = 2;
				if (this.hover != false) {
					lVar1 = 3;
				}
				if (pUVar2 != null) {
					if ((uint)pUVar2.Length <= (uint)lVar1) goto LAB_02804ebc;
					pUVar3 = this.border;
					if (pUVar3 != null) {
						pUVar4 = pUVar2[lVar1];
						if (pcRam0000000005e1a5b8 == (code *)0x0) {
							pcRam0000000005e1a5b8 = (code *)func_0x026009d0(&UNK_0116ca23 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
						}
						(*pcRam0000000005e1a5b8)(pUVar3,pUVar4);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor(Transform parent, string name, Vector2 size, float labelSize, int queue)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		Wardraft_Match_MatchUi_c *method_00;
		UnityEngine_Mesh_array *pUVar2;
		UnityEngine_MeshFilter_o *pUVar3;
		Wardraft_Combat_DeathScreenSettings_o *pWVar4;
		TMPro_TextMeshPro_o *pTVar5;
		MethodInfo *in_x5;
		TMPro_TextMeshPro_c *pTVar6;
		TMPro_TextMeshPro_o **ppTVar7;
		UnityEngine_Mesh_array **ppUVar8;
		UnityEngine_Transform_o **ppUVar9;
		UnityEngine_Mesh_o *pUVar10;
		UnityEngine_Vector2_o box;

		this.On = true;
		this.pressedAt = -9.0;
		System_Object.ctor(this);
		(this.Size).x = size.x;
		(this.Size).y = size.y;
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			ppUVar9 = &this.Root;
			*ppUVar9 = pUVar1;
			func_0x026009b8(ppUVar9,pUVar1);
			if (*ppUVar9 != null) {
				UnityEngine_Transform.SetParent(*ppUVar9,parent,false);
				method_00 = Wardraft_Match_MatchUi_TypeInfo;
				if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pUVar2 = Wardraft_Match_MatchUi.ButtonMeshes(size,method_00);
				this.plainMeshes = pUVar2;
				func_0x026009b8(&this.plainMeshes,pUVar2);
				ppUVar8 = &this.meshes;
				*ppUVar8 = pUVar2;
				func_0x026009b8(ppUVar8,pUVar2);
				pUVar2 = *ppUVar8;
				if (pUVar2 != null) {
					if ((int)pUVar2.Length == 0) {
		LAB_028051c8:
						ThrowIndexOutOfRangeException();
					}
					pUVar1 = this.Root;
					pUVar10 = pUVar2[0];
					pUVar3 = Wardraft_Match_MatchUi.Icon(pUVar1,"Plate",pUVar10, UnityEngine_Vector3.zeroVector,queue,method);
					this.plate = pUVar3;
					func_0x026009b8(&this.plate,pUVar3);
					pUVar2 = this.meshes;
					if (pUVar2 != null) {
						if ((uint)pUVar2.Length < 3) goto LAB_028051c8;
						pUVar1 = this.Root;
						pUVar10 = pUVar2[2];
						pUVar3 = Wardraft_Match_MatchUi.Icon(pUVar1,"Border",pUVar10, UnityEngine_Vector3.zeroVector,queue + 1, method);
						this.border = pUVar3;
						func_0x026009b8(&this.border,pUVar3);
						pUVar1 = this.Root;
						pWVar4 = Wardraft_Combat_DeathScreenSettings.Get();
						if (pWVar4 != null) {
							box.x = size.x + -0.012;
							box.y = size.y;
							pTVar5 = Wardraft_Match_MatchUi.Text(pUVar1,"Label", (UnityEngine_Vector3_o)(ZEXT412(0x3ac49ba6) << 0x20),box,labelSize, labelSize * 0.6,pWVar4.titleColor,0x202,true,0,in_x5);
							ppTVar7 = &this.Label;
							*ppTVar7 = pTVar5;
							func_0x026009b8(ppTVar7,pTVar5);
							pTVar5 = *ppTVar7;
							if (pTVar5 != null) {
								if ((float)(pTVar5.m_lineJustificationStack).index == 3.0) {
									return;
								}
								pTVar6 = pTVar5.klass;
								(pTVar5.m_lineJustificationStack).index = 0x40400000;
								*(undefined1 *)&pTVar5.m_marginLeft = 1;
								(*(pTVar6.vtable)._28_SetVerticesDirty.methodPtr) (pTVar5,(pTVar6.vtable)._28_SetVerticesDirty.method);
								(*(pTVar5.klass.vtable)._27_SetLayoutDirty.methodPtr) (pTVar5,(pTVar5.klass.vtable)._27_SetLayoutDirty.method);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SetHover(bool h)
	{
		long lVar1;
		UnityEngine_MeshFilter_o *pUVar2;
		UnityEngine_Mesh_o *pUVar3;
		UnityEngine_Mesh_array *pUVar4;

		if (this.hover == h) {
			return;
		}
		pUVar4 = this.meshes;
		this.hover = h;
		if (pUVar4 != null) {
			if ((uint)pUVar4.Length <= (uint)h) {
		LAB_02805274:
				ThrowIndexOutOfRangeException();
			}
			if (this.plate != null) {
				UnityEngine_MeshFilter.set_sharedMesh(this.plate,pUVar4[h]);
				pUVar4 = this.meshes;
				lVar1 = 2;
				if (h) {
					lVar1 = 3;
				}
				if (pUVar4 != null) {
					if ((uint)pUVar4.Length <= (uint)lVar1) goto LAB_02805274;
					pUVar2 = this.border;
					if (pUVar2 != null) {
						pUVar3 = pUVar4[lVar1];
						if (pcRam0000000005e1a5b8 == (code *)0x0) {
							pcRam0000000005e1a5b8 = (code *)func_0x026009d0(&UNK_0116ca23 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
						}
						(*pcRam0000000005e1a5b8)(pUVar2,pUVar3);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Pressed()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		this.pressedAt = fVar1;
		return;
	}

	public void Tick()
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		float fStack_30;
		float fStack_2c;
		undefined4 uStack_28;

		fVar2 = UnityEngine_Time.get_unscaledTime();
		fVar3 = this.pressedAt;
		fVar4 = 1.0;
		fVar2 = (fVar2 - fVar3) / 0.16;
		if ((0.0 <= fVar2) && (fVar2 < 1.0)) {
			fVar2 = (float)func_0x05699af0(fVar2 * -3.1415927);
			fVar3 = 0.06;
			fVar2 = fVar2 * 0.06;
			fVar4 = fVar2 + 1.0;
		}
		if (this.Root != null) {
			UVar5 = UnityEngine_Transform.get_localScale(this.Root);
			fVar3 = UVar5.y;
			fVar2 = UVar5.x;
			if (fVar2 == fVar4) {
				return;
			}
			pUVar1 = this.Root;
			if (pUVar1 != null) {
				uStack_28 = 0x3f800000;
				fStack_30 = fVar4;
				fStack_2c = fVar4;
				if (pcRam0000000005e1b368 == (code *)0x0) {
					pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b368)(pUVar1,&fStack_30);
				return;
			}
		}
		ThrowNullReferenceException(fVar2,fVar3);
	}

	public void Show(bool on)
	{
		bool bVar1;
		UnityEngine_MeshFilter_o *pUVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Mesh_o *pUVar4;
		UnityEngine_Mesh_array *pUVar5;

		this.On = on;
		if ((this.Root == null) || (pUVar3 = UnityEngine_Component.get_gameObject(this.Root), pUVar3 == null)) {
		LAB_028053c8:
			ThrowNullReferenceException();
		}
		bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar3);
		if (bVar1 != on) {
			if ((this.Root == null) || (pUVar3 = UnityEngine_Component.get_gameObject(this.Root), pUVar3 == null)) goto LAB_028053c8;
			UnityEngine_GameObject.SetActive(pUVar3,on);
		}
		if (on) {
			return;
		}
		if (this.hover == false) {
			return;
		}
		pUVar5 = this.meshes;
		this.hover = false;
		if (pUVar5 != null) {
			if ((int)pUVar5.Length == 0) {
		LAB_02805274:
				ThrowIndexOutOfRangeException();
			}
			if (this.plate != null) {
				UnityEngine_MeshFilter.set_sharedMesh(this.plate,pUVar5[0]);
				pUVar5 = this.meshes;
				if (pUVar5 != null) {
					if ((uint)pUVar5.Length < 3) goto LAB_02805274;
					pUVar2 = this.border;
					if (pUVar2 != null) {
						pUVar4 = pUVar5[2];
						if (pcRam0000000005e1a5b8 == (code *)0x0) {
							pcRam0000000005e1a5b8 = (code *)func_0x026009d0(&UNK_0116ca23 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
						}
						(*pcRam0000000005e1a5b8)(pUVar2,pUVar4);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool Contains(Vector3 local)
	{
		UnityEngine_Vector3_o UVar1;

		if (this.On != false) {
			if (this.Root == null) {
				ThrowNullReferenceException(local.x,local.y,local.z);
			}
			UVar1 = UnityEngine_Transform.get_localPosition(this.Root);
			if (ABS(local.x - UVar1.x) <= (this.Size).x * 0.5) {
				return ABS(local.y - UVar1.y) <= (this.Size).y * 0.5;
			}
		}
		return false;
	}
}

