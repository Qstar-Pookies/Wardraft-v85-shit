// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class MirrorSkinPreview.Copy // TypeDefIndex: 272
{
	// Fields
	public GameObject go; // 0x10
	public ItemSkin skin; // 0x18
	public float scale; // 0x20
	public Vector3 centre; // 0x24
	public Quaternion rotation; // 0x30

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class MirrorSkinPreview : MonoBehaviour // TypeDefIndex: 273
{
	// Fields
	[Tooltip("The spin speed (deg/s).")]
	public float spinSpeed; // 0x20
	[Tooltip("The longest side of the shown item (m): small pistols / knives are scaled up to it, big guns down.")]
	public float showSize; // 0x24
	private readonly Dictionary<string, MirrorSkinPreview.Copy> copies; // 0x28
	private MirrorSkinPreview.Copy shownCopy; // 0x30
	private GameObject shown; // 0x38
	private float shownAt; // 0x40
	private float angle; // 0x44
	[CompilerGenerated]
	private ArsenalItemDefinition <Item>k__BackingField; // 0x48
	public const int PreviewLayer = 24;
	private Light keyLight; // 0x50
	private Light fillLight; // 0x58

	// Properties
	public ArsenalItemDefinition Item { get; set; }
	public bool Showing { get; }
	public GameObject ShownObject { get; }

	// Methods

	[CompilerGenerated]
	public ArsenalItemDefinition get_Item()
	{
		return this._Item_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Item(ArsenalItemDefinition value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_ArsenalItemDefinition_o **ppWVar4;

		ppWVar4 = &this._Item_k__BackingField;
		*ppWVar4 = value;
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

	public bool get_Showing()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		x = this.shown;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar3 = this.shown;
			if (pUVar3 != null) {
				if (pcRam0000000005e1ae10 == (code *)0x0) {
					pcRam0000000005e1ae10 = (code *)func_0x026009d0(&UNK_011614ed /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae10)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public GameObject get_ShownObject()
	{
		return this.shown;
	}

	public static bool IsSkin(ArsenalItemDefinition it)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(it,null);
		if (bVar1) {
			bVar1 = it.category == 4 || it.category == 7;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private void EnsureLights() { /* the decompiler could not read this method */ }

	private Light MakeLight(string name, LightType type, Vector3 local, float intensity, Color colour, LightRenderMode mode)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *parent;
		UnityEngine_Light_o *__this_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o value;

		fVar6 = local.z;
		fVar4 = local.y;
		fVar3 = local.x;
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.SetParent(pUVar1,parent,false);
				pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_localPosition(pUVar1,local);
					pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar5 = SQRT(fVar6 * fVar6 + fVar3 * fVar3 + fVar4 * fVar4);
					if (fVar5 <= 1e-05) {
						pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar3 = (pUVar2.zeroVector).x;
						fVar4 = (pUVar2.zeroVector).y;
						fVar6 = (pUVar2.zeroVector).z;
					}
					else {
						fVar3 = fVar3 / fVar5;
						fVar4 = fVar4 / fVar5;
						fVar6 = fVar6 / fVar5;
					}
					forward.y = -fVar4;
					forward.x = -fVar3;
					forward.z = -fVar6;
					value = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
					if (pUVar1 != null) {
						UnityEngine_Transform.set_localRotation(pUVar1,value);
						__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<Light>__);
						if (__this_01 != null) {
							UnityEngine_Light.set_type(__this_01,type);
							UnityEngine_Light.set_range(__this_01,1.4);
							UnityEngine_Light.set_intensity(__this_01,intensity);
							UnityEngine_Light.set_color(__this_01,colour);
							UnityEngine_Light.set_shadows(__this_01,0);
							UnityEngine_Light.set_renderMode(__this_01,mode);
							UnityEngine_Light.set_cullingMask(__this_01,0x1000000);
							UnityEngine_GameObject.SetActive(__this_00,false);
							return __this_01;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void SetLights(bool on)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Light_o *pUVar3;

		pUVar3 = this.keyLight;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((this.keyLight == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.keyLight), pUVar2 == null)) goto LAB_02cb1790;
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 != on) {
				if ((this.keyLight == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.keyLight), pUVar2 == null)) goto LAB_02cb1790;
				UnityEngine_GameObject.SetActive(pUVar2,on);
			}
		}
		pUVar3 = this.fillLight;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			return;
		}
		if ((this.fillLight != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.fillLight), pUVar2 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 == on) {
				return;
			}
			if ((this.fillLight != null) && (pUVar2 = UnityEngine_Component.get_gameObject(this.fillLight), pUVar2 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,on);
				return;
			}
		}
		LAB_02cb1790:
		ThrowNullReferenceException();
	}

	public bool Show(ArsenalItemDefinition it)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Wardraft_Arsenal_ArsenalItemDefinition_o *extraout_x1;
		Wardraft_Arsenal_ArsenalItemDefinition_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		System_String_o *key;
		UnityEngine_GameObject_o **ppUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Object_o *y;
		float fVar5;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *pWStack_38;

		method_00 = it;
		pWStack_38 = 0x0;
		bVar2 = Wardraft_CargoPlane_MirrorSkinPreview.IsSkin(it,method_00);
		if (!bVar2) {
			return false;
		}
		Wardraft_CargoPlane_MirrorSkinPreview.EnsureLights(this,method_01);
		Wardraft_CargoPlane_MirrorSkinPreview.SetLights(this,true,method);
		if (it == null) goto LAB_02cb1a1c;
		ppSVar1 = &"Knife";
		if (it.category != 7) {
			ppSVar1 = &it.gunKey;
		}
		if (this.copies == null) goto LAB_02cb1a1c;
		key = *ppSVar1;
		method_03 = Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__;
		bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.copies, key,(Il2CppObject **)&pWStack_38,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TryGetValue__);
		if ((pWStack_38 == null) || (!bVar2)) {
		LAB_02cb1890:
			pWStack_38 = Wardraft_CargoPlane_MirrorSkinPreview.Make(this,key,it.category == 7,method_03);
			if (pWStack_38 == null) {
				return false;
			}
			if (this.copies == null) goto LAB_02cb1a1c;
			System_Collections_Generic_Dictionary<object,_object>.set_Item(this.copies, key,pWStack_38,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_set_Item__);
		}
		else {
			pUVar4 = pWStack_38.go;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02cb1890;
		}
		this.shownCopy = pWStack_38;
		func_0x026009b8();
		ppUVar3 = &this.shown;
		pUVar4 = *ppUVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar2) {
			if (pWStack_38 == null) goto LAB_02cb1a1c;
			pUVar4 = *ppUVar3;
			y = pWStack_38.go;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,y);
			if (bVar2) {
				if (*ppUVar3 == null) goto LAB_02cb1a1c;
				UnityEngine_GameObject.SetActive(*ppUVar3,false);
			}
		}
		if (((pWStack_38 != null) && (pWStack_38.skin != null)) && (Wardraft_Cosmetics_ItemSkin.SetSkin(pWStack_38.skin,it.id), pWStack_38 != null)) {
			*ppUVar3 = pWStack_38.go;
			func_0x026009b8(ppUVar3);
			if (*ppUVar3 != null) {
				bVar2 = UnityEngine_GameObject.get_activeSelf(*ppUVar3);
				if (!bVar2) {
					if (*ppUVar3 == null) goto LAB_02cb1a1c;
					UnityEngine_GameObject.SetActive(*ppUVar3,true);
					fVar5 = UnityEngine_Time.get_unscaledTime();
					this.shownAt = fVar5;
					this.angle = -35.0;
				}
				this._Item_k__BackingField = it;
				func_0x026009b8(&this._Item_k__BackingField,it);
				UnityEngine_Behaviour.set_enabled(this,true);
				Wardraft_CargoPlane_MirrorSkinPreview.Place(this,0.0,method_02);
				return true;
			}
		}
		LAB_02cb1a1c:
		ThrowNullReferenceException();
	}

	public void Hide()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_GameObject_o **ppUVar2;
		UnityEngine_Object_o *x;

		ppUVar2 = &this.shown;
		x = *ppUVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			method_00 = 0x0;
			UnityEngine_GameObject.SetActive(*ppUVar2,false);
		}
		this.shown = 0x0;
		func_0x026009b8(ppUVar2,0);
		this.shownCopy = 0x0;
		func_0x026009b8(&this.shownCopy,0);
		this._Item_k__BackingField = 0x0;
		func_0x026009b8(&this._Item_k__BackingField,0);
		Wardraft_CargoPlane_MirrorSkinPreview.SetLights(this,false,method_00);
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(this,0);
		return;
	}

	private void Update()
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Object_o *pUVar7;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *pWVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar13;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Quaternion_o UVar27;
		UnityEngine_Vector3_o point;
		float fVar12;
		float fVar14;

		pUVar7 = this.shown;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar3) {
			if (pcRam0000000005e1ad28 == (code *)0x0) {
				pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam0000000005e1ad28)(this,0);
			return;
		}
		fVar19 = this.angle;
		fVar20 = this.spinSpeed;
		fVar10 = UnityEngine_Time.get_unscaledDeltaTime();
		fVar10 = (float)NEON_fminnm(fVar10,0x3d4ccccd);
		this.angle = fVar19 + fVar20 * fVar10;
		fVar10 = UnityEngine_Time.get_unscaledTime();
		fVar10 = fVar10 - this.shownAt;
		pUVar7 = this.shown;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
		if ((!bVar3) && (pWVar8 = this.shownCopy, pWVar8 != null)) {
			fVar20 = fVar10 * 4.0;
			fVar19 = fVar20;
			if (1.0 < fVar20) {
				fVar19 = 1.0;
			}
			if (fVar20 < 0.0) {
				fVar19 = 0.0;
			}
			if (this.shown != null) {
				if (fVar19 <= 0.0) {
					fVar19 = 0.0;
				}
				fVar19 = fVar19 * fVar19 * 3.0 - fVar19 * fVar19 * (fVar19 + fVar19);
				fVar19 = fVar19 + (1.0 - fVar19) * 0.0;
				pUVar4 = UnityEngine_GameObject.get_transform(this.shown);
				fVar20 = fVar19 * 0.39999998 + 0.6;
				if (fVar19 < 0.0) {
					fVar20 = 0.6;
				}
				if (pUVar4 != null) {
					fVar20 = fVar20 * pWVar8.scale;
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar26.z = fVar20 * (pUVar6.oneVector).z;
					UVar26.y = fVar20 * (pUVar6.oneVector).y;
					UVar26.x = fVar20 * (pUVar6.oneVector).x;
					UnityEngine_Transform.set_localScale(pUVar4,UVar26);
					if ((this.shown != null) && (pUVar4 = UnityEngine_GameObject.get_transform(this.shown), pUVar4 != null)) {
						fVar10 = (float)func_0x05699af0(fVar10 * 1.3);
						auVar1._4_8_ = 0;
						auVar1._0_4_ = fVar10 * 0.008;
						UnityEngine_Transform.set_localPosition(pUVar4,(UnityEngine_Vector3_o)(auVar1 << 0x20));
						if (this.shown != null) {
							pUVar4 = UnityEngine_GameObject.get_transform(this.shown);
							UVar27 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbe567750));
							fVar14 = UVar27.w;
							fVar12 = UVar27.z;
							fVar20 = UVar27.y;
							fVar10 = UVar27.x;
							auVar2._4_8_ = 0;
							auVar2._0_4_ = this.angle * 0.017453292;
							UVar27 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
							fVar15 = UVar27.w;
							fVar13 = UVar27.z;
							fVar11 = UVar27.y;
							fVar19 = UVar27.x;
							if (pUVar4 != null) {
								fVar17 = (pWVar8.rotation).x;
								fVar25 = (pWVar8.rotation).y;
								fVar23 = (pWVar8.rotation).z;
								fVar24 = (pWVar8.rotation).w;
								fVar16 = (fVar20 * fVar13 + fVar14 * fVar19 + fVar10 * fVar15) - fVar12 * fVar11;
								fVar18 = (fVar12 * fVar19 + fVar14 * fVar11 + fVar20 * fVar15) - fVar10 * fVar13;
								fVar9 = (fVar10 * fVar11 + fVar14 * fVar13 + fVar12 * fVar15) - fVar20 * fVar19;
								fVar10 = ((fVar14 * fVar15 - fVar10 * fVar19) - fVar20 * fVar11) - fVar12 * fVar13;
								UVar27.w = ((fVar24 * fVar10 - fVar17 * fVar16) - fVar25 * fVar18) - fVar23 * fVar9;
								UVar27.z = (fVar25 * fVar16 + fVar23 * fVar10 + fVar24 * fVar9) - fVar17 * fVar18;
								UVar27.y = (fVar17 * fVar9 + fVar25 * fVar10 + fVar24 * fVar18) - fVar23 * fVar16;
								UVar27.x = (fVar23 * fVar18 + fVar17 * fVar10 + fVar24 * fVar16) - fVar25 * fVar9;
								UnityEngine_Transform.set_localRotation(pUVar4,UVar27);
								if ((this.shown != null) && (pUVar4 = UnityEngine_GameObject.get_transform(this.shown), pUVar4 != null)) {
									UnityEngine_Transform.get_localPosition(pUVar4);
									if ((this.shown != null) && (pUVar5 = UnityEngine_GameObject.get_transform(this.shown), pUVar5 != null)) {
										UVar27 = UnityEngine_Transform.get_localRotation(pUVar5);
										if (this.shown != null) {
											uVar21 = (pWVar8.centre).x;
											uVar22 = (pWVar8.centre).y;
											fVar10 = (pWVar8.centre).z;
											pUVar5 = UnityEngine_GameObject.get_transform(this.shown);
											if (pUVar5 != null) {
												UVar26 = UnityEngine_Transform.get_localScale(pUVar5);
												fVar19 = UVar26.x;
												point.x = -(float)uVar21 * fVar19;
												point.z = fVar19 * -fVar10;
												point.y = -(float)uVar22 * fVar19;
												UnityEngine_Quaternion.op_Multiply(UVar27,point);
												if (pcRam0000000005e1b338 == (code *)0x0) {
													pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
												}
												(*pcRam0000000005e1b338)(pUVar4,&stack0xffffffffffffffd0);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void Place(float t)
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *pWVar7;
		float fVar8;
		float fVar9;
		float fVar11;
		float fVar12;
		float fVar14;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Quaternion_o UVar26;
		UnityEngine_Vector3_o point;
		float fVar10;
		float fVar13;
		float fVar15;

		x = this.shown;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar3) && (pWVar7 = this.shownCopy, pWVar7 != null)) {
			fVar9 = t * 4.0;
			fVar12 = fVar9;
			if (1.0 < fVar9) {
				fVar12 = 1.0;
			}
			if (fVar9 < 0.0) {
				fVar12 = 0.0;
			}
			if (this.shown != null) {
				if (fVar12 <= 0.0) {
					fVar12 = 0.0;
				}
				fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
				fVar12 = fVar12 + (1.0 - fVar12) * 0.0;
				pUVar4 = UnityEngine_GameObject.get_transform(this.shown);
				fVar9 = fVar12 * 0.39999998 + 0.6;
				if (fVar12 < 0.0) {
					fVar9 = 0.6;
				}
				if (pUVar4 != null) {
					fVar9 = fVar9 * pWVar7.scale;
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar25.z = fVar9 * (pUVar6.oneVector).z;
					UVar25.y = fVar9 * (pUVar6.oneVector).y;
					UVar25.x = fVar9 * (pUVar6.oneVector).x;
					UnityEngine_Transform.set_localScale(pUVar4,UVar25);
					if ((this.shown != null) && (pUVar4 = UnityEngine_GameObject.get_transform(this.shown), pUVar4 != null)) {
						fVar12 = (float)func_0x05699af0(t * 1.3);
						auVar1._4_8_ = 0;
						auVar1._0_4_ = fVar12 * 0.008;
						UnityEngine_Transform.set_localPosition(pUVar4,(UnityEngine_Vector3_o)(auVar1 << 0x20));
						if (this.shown != null) {
							pUVar4 = UnityEngine_GameObject.get_transform(this.shown);
							UVar26 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbe567750));
							fVar15 = UVar26.w;
							fVar13 = UVar26.z;
							fVar10 = UVar26.y;
							fVar12 = UVar26.x;
							auVar2._4_8_ = 0;
							auVar2._0_4_ = this.angle * 0.017453292;
							UVar26 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
							fVar16 = UVar26.w;
							fVar14 = UVar26.z;
							fVar11 = UVar26.y;
							fVar9 = UVar26.x;
							if (pUVar4 != null) {
								fVar18 = (pWVar7.rotation).x;
								fVar24 = (pWVar7.rotation).y;
								fVar22 = (pWVar7.rotation).z;
								fVar23 = (pWVar7.rotation).w;
								fVar17 = (fVar10 * fVar14 + fVar15 * fVar9 + fVar12 * fVar16) - fVar13 * fVar11;
								fVar19 = (fVar13 * fVar9 + fVar15 * fVar11 + fVar10 * fVar16) - fVar12 * fVar14;
								fVar8 = (fVar12 * fVar11 + fVar15 * fVar14 + fVar13 * fVar16) - fVar10 * fVar9;
								fVar12 = ((fVar15 * fVar16 - fVar12 * fVar9) - fVar10 * fVar11) - fVar13 * fVar14;
								UVar26.w = ((fVar23 * fVar12 - fVar18 * fVar17) - fVar24 * fVar19) - fVar22 * fVar8;
								UVar26.z = (fVar24 * fVar17 + fVar22 * fVar12 + fVar23 * fVar8) - fVar18 * fVar19;
								UVar26.y = (fVar18 * fVar8 + fVar24 * fVar12 + fVar23 * fVar19) - fVar22 * fVar17;
								UVar26.x = (fVar22 * fVar19 + fVar18 * fVar12 + fVar23 * fVar17) - fVar24 * fVar8;
								UnityEngine_Transform.set_localRotation(pUVar4,UVar26);
								if ((this.shown != null) && (pUVar4 = UnityEngine_GameObject.get_transform(this.shown), pUVar4 != null)) {
									UnityEngine_Transform.get_localPosition(pUVar4);
									if ((this.shown != null) && (pUVar5 = UnityEngine_GameObject.get_transform(this.shown), pUVar5 != null)) {
										UVar26 = UnityEngine_Transform.get_localRotation(pUVar5);
										if (this.shown != null) {
											uVar20 = (pWVar7.centre).x;
											uVar21 = (pWVar7.centre).y;
											fVar12 = (pWVar7.centre).z;
											pUVar5 = UnityEngine_GameObject.get_transform(this.shown);
											if (pUVar5 != null) {
												UVar25 = UnityEngine_Transform.get_localScale(pUVar5);
												fVar9 = UVar25.x;
												point.x = -(float)uVar20 * fVar9;
												point.z = fVar9 * -fVar12;
												point.y = -(float)uVar21 * fVar9;
												UnityEngine_Quaternion.op_Multiply(UVar26,point);
												if (pcRam0000000005e1b338 == (code *)0x0) {
													pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
												}
												(*pcRam0000000005e1b338)(pUVar4,&stack0xffffffffffffffd0);
												return;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private MirrorSkinPreview.Copy Make(string key, bool knife)
	{
		float fVar1;
		undefined8 uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		bool bVar6;
		bool bVar7;
		int iVar8;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		UnityEngine_GameObject_o *pUVar9;
		Wardraft_Weapons_Gun_o *__this_00;
		Wardraft_Weapons_GunData_o *pWVar10;
		System_String_o *pSVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Cosmetics_ItemSkin_o *pWVar14;
		System_Object_array *pSVar15;
		UnityEngine_Mesh_o *__this_01;
		Wardraft_CargoPlane_MirrorSkinPreview_Copy_o *__this_02;
		MethodInfo *method_00;
		ulong uVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar18;
		UnityEngine_Object_o *pUVar19;
		ulong uVar20;
		UnityEngine_MeshFilter_o *__this_03;
		uint uVar21;
		uint uVar22;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar23;
		float fVar25;
		undefined8 uVar26;
		float fVar28;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Quaternion_o UVar39;
		UnityEngine_Matrix4x4_o UStack_1e0;
		UnityEngine_Matrix4x4_o UStack_1a0;
		UnityEngine_Matrix4x4_o UStack_160;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;
		float fVar24;
		float fVar27;
		float fVar29;

		UStack_e0.m22 = 0.0;
		UStack_e0.m32 = 0.0;
		UStack_e0.m02 = 0.0;
		UStack_e0.m12 = 0.0;
		UStack_e0.m23 = 0.0;
		UStack_e0.m33 = 0.0;
		UStack_e0.m03 = 0.0;
		UStack_e0.m13 = 0.0;
		UStack_e0.m20 = 0.0;
		UStack_e0.m30 = 0.0;
		UStack_e0.m00 = 0.0;
		UStack_e0.m10 = 0.0;
		UStack_e0.m21 = 0.0;
		UStack_e0.m31 = 0.0;
		UStack_e0.m01 = 0.0;
		UStack_e0.m11 = 0.0;
		x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(x,null);
		pUVar19 = 0x0;
		if (bVar6) {
			if (x == null) goto LAB_02cb2268;
			pWVar18 = x.items;
			if ((pWVar18 == null) || ((int)pWVar18.Length < 1)) {
				pUVar19 = 0x0;
			}
			else {
				uVar20 = 0;
				uVar16 = pWVar18.Length & 0xffffffff;
				do {
					if (uVar16 <= uVar20) goto LAB_02cb226c;
					pWVar23 = pWVar18[uVar20];
					if (pWVar23 != null) {
						pUVar19 = pWVar23.prefab;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
						if (!bVar6) {
							pUVar9 = pWVar23.prefab;
							if (pUVar9 == null) goto LAB_02cb2268;
							if (knife) {
								pUVar19 =  UnityEngine_GameObject.GetComponent<object>(pUVar9, Method_UnityEngine_GameObject_GetComponent<Knife>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar6 = UnityEngine_Object.op_Inequality(pUVar19,null);
								if (bVar6) {
									if (pWVar23.prefab == null) goto LAB_02cb2268;
									pUVar19 =  UnityEngine_GameObject.GetComponent<object>(pWVar23.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
									if (bVar6) {
		LAB_02cb2260:
										pUVar19 = pWVar23.prefab;
										goto LAB_02cb1cf0;
									}
								}
							}
							else {
								__this_00 =  UnityEngine_GameObject.GetComponent<object>(pUVar9, Method_UnityEngine_GameObject_GetComponent<Gun>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar6 = UnityEngine_Object.op_Inequality(__this_00,null);
								if (bVar6) {
									if (__this_00 == null) goto LAB_02cb2268;
									pWVar10 = Wardraft_Weapons_Gun.get_BaseData(__this_00);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar6 = UnityEngine_Object.op_Inequality(pWVar10,null);
									if (bVar6) {
										pWVar10 = Wardraft_Weapons_Gun.get_BaseData(__this_00);
										if (pWVar10 == null) goto LAB_02cb2268;
										pSVar11 = UnityEngine_Object.get_name(pWVar10);
										bVar6 = System_String.op_Equality(pSVar11,key);
										if (bVar6) goto LAB_02cb2260;
									}
								}
							}
						}
					}
					uVar21 = (uint)pWVar18.Length;
					uVar16 = (ulong)uVar21;
					uVar20 = uVar20 + 1;
				} while ((long)uVar20 < (long)(int)uVar21);
				pUVar19 = 0x0;
			}
		}
		LAB_02cb1cf0:
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = UnityEngine_Object.op_Equality(pUVar19,null);
		if (bVar6) {
			pSVar11 = System_String.Concat("[Arsenal] skin preview: no prefab for ",key);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar11);
			return 0x0;
		}
		pSVar11 = System_String.Concat("SkinPreview_",key);
		pUVar9 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar9,pSVar11);
		if (pUVar9 != null) {
			UnityEngine_GameObject.set_layer(pUVar9,0x18);
			pUVar12 = UnityEngine_GameObject.get_transform(pUVar9);
			pUVar13 = UnityEngine_Component.get_transform(this);
			if (pUVar12 != null) {
				method_00 = 0x0;
				UnityEngine_Transform.SetParent(pUVar12,pUVar13,false);
				UnityEngine_GameObject.SetActive(pUVar9,false);
				if (pUVar19 != null) {
					pUVar12 = UnityEngine_GameObject.get_transform(pUVar19);
					pUVar13 = UnityEngine_GameObject.get_transform(pUVar9);
					iVar8 = UnityEngine_GameObject.get_layer(pUVar9);
					Wardraft_CargoPlane_MirrorSkinPreview.CopyVisual(pUVar12,pUVar13,iVar8,method_00);
					pWVar14 =  UnityEngine_GameObject.AddComponent<object>(pUVar9, Method_UnityEngine_GameObject_AddComponent<ItemSkin>__);
					if (pWVar14 != null) {
						pWVar14.isKnife = knife;
						pSVar11 = "Knife";
						if (!knife) {
							pSVar11 = key;
						}
						pWVar14.key = pSVar11;
						func_0x026009b8();
						if (!knife) {
							if ((Wardraft_Cosmetics_MagSkin_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Cosmetics_MagSkin.AddPreviewMag(pUVar9,key);
						}
						pSVar15 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar9,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__);
						if (pSVar15 != null) {
							uVar21 = (uint)pSVar15.Length;
							if ((int)uVar21 < 1) {
								fVar32 = 0.0;
								fVar33 = 0.0;
								fVar37 = 0.0;
								fVar34 = 0.0;
								fVar36 = 0.0;
								fVar35 = 0.0;
							}
							else {
								uVar22 = 0;
								bVar6 = false;
								fVar35 = 0.0;
								fVar36 = 0.0;
								fVar34 = 0.0;
								fVar37 = 0.0;
								fVar33 = 0.0;
								fVar32 = 0.0;
								do {
									if (uVar21 <= uVar22) {
		LAB_02cb226c:
										ThrowIndexOutOfRangeException();
									}
									__this_03 = pSVar15[(int)uVar22];
									if (__this_03 == null) goto LAB_02cb2268;
									pUVar19 =  UnityEngine_MeshFilter.get_sharedMesh(__this_03);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar7 = UnityEngine_Object.op_Equality(pUVar19,null);
									if (!bVar7) {
										__this_01 = UnityEngine_MeshFilter.get_sharedMesh(__this_03);
										if (__this_01 == null) goto LAB_02cb2268;
										UnityEngine_Mesh.get_bounds(&UStack_120,__this_01);
										fVar5 = UStack_120.m11;
										fVar4 = UStack_120.m01;
										fVar3 = UStack_120.m30;
										fVar1 = UStack_120.m20;
										uVar2 = UStack_120._0_8_;
										pUVar12 = UnityEngine_GameObject.get_transform(pUVar9);
										if (pUVar12 == null) goto LAB_02cb2268;
										UnityEngine_Transform.get_worldToLocalMatrix(&UStack_160,pUVar12);
										UStack_120.m20 = UStack_160.m20;
										UStack_120.m30 = UStack_160.m30;
										UStack_120.m00 = UStack_160.m00;
										UStack_120.m10 = UStack_160.m10;
										UStack_120.m21 = UStack_160.m21;
										UStack_120.m31 = UStack_160.m31;
										UStack_120.m01 = UStack_160.m01;
										UStack_120.m11 = UStack_160.m11;
										UStack_120.m22 = UStack_160.m22;
										UStack_120.m32 = UStack_160.m32;
										UStack_120.m02 = UStack_160.m02;
										UStack_120.m12 = UStack_160.m12;
										UStack_120.m23 = UStack_160.m23;
										UStack_120.m33 = UStack_160.m33;
										UStack_120.m03 = UStack_160.m03;
										UStack_120.m13 = UStack_160.m13;
										pUVar12 = UnityEngine_Component.get_transform(__this_03);
										if (pUVar12 == null) goto LAB_02cb2268;
										UnityEngine_Transform.get_localToWorldMatrix(&UStack_160,pUVar12);
										UStack_1e0.m20 = UStack_160.m20;
										UStack_1e0.m30 = UStack_160.m30;
										UStack_1e0.m00 = UStack_160.m00;
										UStack_1e0.m10 = UStack_160.m10;
										UStack_1e0.m21 = UStack_160.m21;
										UStack_1e0.m31 = UStack_160.m31;
										UStack_1e0.m01 = UStack_160.m01;
										UStack_1e0.m11 = UStack_160.m11;
										UStack_1a0.m30 = UStack_120.m30;
										UStack_1a0.m20 = UStack_120.m20;
										UStack_1a0.m11 = UStack_120.m11;
										UStack_1a0.m01 = UStack_120.m01;
										UStack_1e0.m22 = UStack_160.m22;
										UStack_1e0.m32 = UStack_160.m32;
										UStack_1e0.m02 = UStack_160.m02;
										UStack_1e0.m12 = UStack_160.m12;
										UStack_1e0.m23 = UStack_160.m23;
										UStack_1e0.m33 = UStack_160.m33;
										UStack_1e0.m03 = UStack_160.m03;
										UStack_1e0.m13 = UStack_160.m13;
										UStack_1a0.m00 = UStack_120.m00;
										UStack_1a0.m10 = UStack_120.m10;
										UStack_1a0.m21 = UStack_120.m21;
										UStack_1a0.m31 = UStack_120.m31;
										UStack_1a0.m22 = UStack_120.m22;
										UStack_1a0.m32 = UStack_120.m32;
										UStack_1a0.m02 = UStack_120.m02;
										UStack_1a0.m12 = UStack_120.m12;
										UStack_1a0.m23 = UStack_120.m23;
										UStack_1a0.m33 = UStack_120.m33;
										UStack_1a0.m03 = UStack_120.m03;
										UStack_1a0.m13 = UStack_120.m13;
										UnityEngine_Matrix4x4.op_Multiply(&UStack_160,&UStack_1a0,&UStack_1e0);
										iVar8 = 0;
										uVar21 = 0;
										UStack_e0.m20 = UStack_160.m20;
										UStack_e0.m30 = UStack_160.m30;
										UStack_e0.m00 = UStack_160.m00;
										UStack_e0.m10 = UStack_160.m10;
										UStack_e0.m21 = UStack_160.m21;
										UStack_e0.m31 = UStack_160.m31;
										UStack_e0.m01 = UStack_160.m01;
										UStack_e0.m11 = UStack_160.m11;
										UStack_e0.m22 = UStack_160.m22;
										UStack_e0.m32 = UStack_160.m32;
										UStack_e0.m02 = UStack_160.m02;
										UStack_e0.m12 = UStack_160.m12;
										UStack_e0.m23 = UStack_160.m23;
										UStack_e0.m33 = UStack_160.m33;
										UStack_e0.m03 = UStack_160.m03;
										UStack_e0.m13 = UStack_160.m13;
										do {
											uVar20 = CONCAT44(uVar21,iVar8) & 0x200000002;
											uVar26 = NEON_scvtf(CONCAT44((int)(uVar20 >> 0x20) + -1,(int)uVar20 + -1),4);
											UVar38.x = (float)uVar2 + fVar3 * (float)uVar26;
											UVar38.z = fVar1 + fVar5 * (float)(int)((uVar21 >> 1 & 2) - 1);
											UVar38.y = SUB84(uVar2,4) + fVar4 * (float)((ulong)uVar26 >> 0x20);
											UVar38 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,UVar38);
											fVar29 = UVar38.z;
											fVar27 = UVar38.y;
											fVar24 = UVar38.x;
											if (bVar6) {
												fVar25 = fVar32 - fVar34;
												if (fVar24 <= fVar32 - fVar34) {
													fVar25 = fVar24;
												}
												fVar28 = fVar33 - fVar36;
												if (fVar27 <= fVar33 - fVar36) {
													fVar28 = fVar27;
												}
												fVar30 = fVar37 - fVar35;
												if (fVar29 <= fVar37 - fVar35) {
													fVar30 = fVar29;
												}
												fVar31 = fVar34 + fVar32;
												if (fVar34 + fVar32 <= fVar24) {
													fVar31 = fVar24;
												}
												fVar32 = fVar36 + fVar33;
												if (fVar36 + fVar33 <= fVar27) {
													fVar32 = fVar27;
												}
												fVar33 = fVar35 + fVar37;
												if (fVar35 + fVar37 <= fVar29) {
													fVar33 = fVar29;
												}
												fVar34 = (fVar31 - fVar25) * 0.5;
												fVar36 = (fVar32 - fVar28) * 0.5;
												fVar35 = (fVar33 - fVar30) * 0.5;
												fVar33 = fVar28 + fVar36;
												fVar32 = fVar25 + fVar34;
												fVar37 = fVar30 + fVar35;
											}
											else {
												pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar34 = (pUVar17.zeroVector).x * 0.5;
												fVar36 = (pUVar17.zeroVector).y * 0.5;
												fVar35 = (pUVar17.zeroVector).z * 0.5;
												fVar33 = fVar27;
												fVar32 = fVar24;
												fVar37 = fVar29;
											}
											uVar21 = uVar21 + 1;
											iVar8 = iVar8 + 2;
											bVar6 = true;
										} while (uVar21 != 8);
									}
									uVar21 = (uint)pSVar15.Length;
									uVar22 = uVar22 + 1;
								} while ((int)uVar22 < (int)uVar21);
							}
							fVar1 = fVar36 + fVar36;
							if (fVar36 + fVar36 <= fVar35 + fVar35) {
								fVar1 = fVar35 + fVar35;
							}
							fVar35 = fVar34 + fVar34;
							if (fVar34 + fVar34 <= fVar1) {
								fVar35 = fVar1;
							}
							__this_02 =  func_0x02600c80(Wardraft_CargoPlane_MirrorSkinPreview_Copy_TypeInfo);
							System_Object.ctor(__this_02);
							if (__this_02 != null) {
								__this_02.go = pUVar9;
								if (fVar35 <= 0.01) {
									fVar35 = 0.01;
								}
								func_0x026009b8(&__this_02.go,pUVar9);
								__this_02.skin = pWVar14;
								func_0x026009b8(&__this_02.skin,pWVar14);
								fVar34 = this.showSize;
								(__this_02.centre).y = fVar33;
								(__this_02.centre).z = fVar37;
								__this_02.scale = fVar34 / fVar35;
								(__this_02.centre).x = fVar32;
								UVar39 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x20));
								(__this_02.rotation).x = UVar39.x;
								(__this_02.rotation).y = UVar39.y;
								(__this_02.rotation).z = UVar39.z;
								(__this_02.rotation).w = UVar39.w;
								return __this_02;
							}
						}
					}
				}
			}
		}
		LAB_02cb2268:
		ThrowNullReferenceException();
	}

	private static void CopyVisual(Transform src, Transform dst, int layer)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Material_o *pUVar8;
		System_String_o *pSVar9;
		System_String_o *this;
		UnityEngine_GameObject_o *pUVar10;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Mesh_o *value;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Material_array *value_00;
		System_Collections_IEnumerator_o *pSVar11;
		VirtualInvokeData *pVVar12;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Transform_o *pUVar13;
		long *plVar14;
		undefined8 *puVar15;
		MethodInfo *method_00;
		System_Collections_IEnumerator_c *pSVar16;
		long lVar17;
		ulong uVar18;
		int *piVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Quaternion_o value_01;

		if (src == null) goto LAB_02cb2eac;
		x =  UnityEngine_Component.GetComponent<object>(src, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
		x_00 =  UnityEngine_Component.GetComponent<object>(src, Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
		pSVar9 = "";
		if (bVar4) {
			if (x_00 == null) goto LAB_02cb2eac;
			pUVar7 =  UnityEngine_Renderer.get_sharedMaterial(x_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
			pSVar9 = "";
			if (bVar4) {
				pUVar8 = UnityEngine_Renderer.get_sharedMaterial(x_00);
				if (pUVar8 == null) goto LAB_02cb2eac;
				pUVar7 = UnityEngine_Material.get_shader(pUVar8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
				pSVar9 = "";
				if (bVar4) {
					pUVar8 = UnityEngine_Renderer.get_sharedMaterial(x_00);
					if ((pUVar8 == null) || (pUVar7 =  UnityEngine_Material.get_shader(pUVar8), pUVar7 == null)) goto LAB_02cb2eac;
					pSVar9 = UnityEngine_Object.get_name(pUVar7);
				}
			}
		}
		this = UnityEngine_Object.get_name(src);
		if (this == null) goto LAB_02cb2eac;
		iVar5 = System_String.IndexOf(this,"Flash",5);
		if (iVar5 < 0) {
			if (pSVar9 == null) goto LAB_02cb2eac;
			iVar5 = System_String.IndexOf(pSVar9,"Particle",5);
			if (-1 < iVar5) goto LAB_02cb2a54;
			uVar6 = System_String.IndexOf(pSVar9,"Additive",5);
			uVar6 = ~uVar6 >> 0x1f;
		}
		else {
		LAB_02cb2a54:
			uVar6 = 1;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar4) {
				if (x_00 != null) {
					bVar4 = UnityEngine_Renderer.get_enabled(x_00);
					if (!bVar4) goto LAB_02cb2b94;
					pUVar10 = UnityEngine_Component.get_gameObject(src);
					if (pUVar10 != null) {
						bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar10);
						if ((uVar6 != 0) || (!bVar4)) goto LAB_02cb2b94;
						if ((dst != null) && (((pUVar10 = UnityEngine_Component.get_gameObject(dst), pUVar10 != 0x0 && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar10, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), x != null)) && (value = UnityEngine_MeshFilter.get_sharedMesh(x), __this_00 != null)))) {
							UnityEngine_MeshFilter.set_sharedMesh(__this_00,value);
							pUVar10 = UnityEngine_Component.get_gameObject(dst);
							if (pUVar10 != null) {
								__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar10, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
								value_00 = UnityEngine_Renderer.get_sharedMaterials(x_00);
								if (__this_01 != null) {
									UnityEngine_Renderer.set_sharedMaterials(__this_01,value_00);
									UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
									UnityEngine_Renderer.set_receiveShadows(__this_01,false);
									UnityEngine_Renderer.set_lightProbeUsage(__this_01,1);
									goto LAB_02cb2b94;
								}
							}
						}
					}
				}
		LAB_02cb2eac:
				ThrowNullReferenceException();
			}
		}
		LAB_02cb2b94:
		pSVar11 = UnityEngine_Transform.GetEnumerator(src);
		do {
			pSVar16 = pSVar11.klass;
			uVar2._0_1_ = (pSVar16._2).rank;
			uVar2._1_1_ = (pSVar16._2).minimumAlignment;
			uVar18 = (ulong)uVar2;
			if (uVar18 != 0) {
				piVar19 = &((pSVar16._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
						pVVar12 = pSVar16.vtable + *piVar19;
						goto LAB_02cb2c14;
					}
					uVar18 = uVar18 - 1;
					piVar19 = piVar19 + 4;
				} while (uVar18 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pSVar11,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02cb2c14:
			uVar18 = (*pVVar12.methodPtr)(pSVar11,pVVar12.method);
			if ((uVar18 & 1) == 0) {
				plVar14 = (long *)func_0x02600b70(pSVar11,System_IDisposable_TypeInfo);
				if (plVar14 == (long *)0x0) {
					return;
				}
				lVar17 = *plVar14;
				uVar18 = (ulong)*(ushort *)(lVar17 + 0x12e);
				if (uVar18 == 0) goto LAB_02cb2e18;
				piVar19 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
				break;
			}
			pSVar16 = pSVar11.klass;
			uVar3._0_1_ = (pSVar16._2).rank;
			uVar3._1_1_ = (pSVar16._2).minimumAlignment;
			uVar18 = (ulong)uVar3;
			if (uVar18 != 0) {
				piVar19 = &((pSVar16._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
						pVVar12 = pSVar16.vtable + (*piVar19 + 1);
						goto LAB_02cb2c74;
					}
					uVar18 = uVar18 - 1;
					piVar19 = piVar19 + 4;
				} while (uVar18 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pSVar11,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02cb2c74:
			__this_02 = (*pVVar12.methodPtr)(pSVar11,pVVar12.method);
			bVar1 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
			if (((__this_02.klass._2).naturalAligment < bVar1) || ((__this_02.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Transform_TypeInfo)) {
				ThrowInvalidCastException(__this_02);
			}
			pUVar10 = UnityEngine_Component.get_gameObject(__this_02);
			bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar10);
			if (bVar4) {
				pSVar9 = UnityEngine_Object.get_name(__this_02);
				pUVar10 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar10,pSVar9);
				UnityEngine_GameObject.set_layer(pUVar10,layer);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				method_00 = 0x0;
				UnityEngine_Transform.SetParent(pUVar13,dst,false);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				UVar20 = UnityEngine_Transform.get_localPosition(__this_02);
				UnityEngine_Transform.set_localPosition(pUVar13,UVar20);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				value_01 = UnityEngine_Transform.get_localRotation(__this_02);
				UnityEngine_Transform.set_localRotation(pUVar13,value_01);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				UVar20 = UnityEngine_Transform.get_localScale(__this_02);
				UnityEngine_Transform.set_localScale(pUVar13,UVar20);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				Wardraft_CargoPlane_MirrorSkinPreview.CopyVisual(__this_02,pUVar13,layer,method_00);
			}
		} while( true );
		while( true ) {
			uVar18 = uVar18 - 1;
			piVar19 = piVar19 + 4;
			if (uVar18 == 0) break;
			if (*(System_IDisposable_c **)(piVar19 + -2) == System_IDisposable_TypeInfo) {
				puVar15 = (undefined8 *)(lVar17 + (long)*piVar19 * 0x10 + 0x138);
				goto LAB_02cb2e34;
			}
		}
		LAB_02cb2e18:
		puVar15 = (undefined8 *)func_0x025e35b8(plVar14,System_IDisposable_TypeInfo,0);
		LAB_02cb2e34:
		(*(code *)*puVar15)(plVar14,puVar15[1]);
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_string__MirrorSkinPreview_Copy__o *__this_00;
		MethodInfo *extraout_x1;

		this.spinSpeed = 28.0;
		this.showSize = 0.34;
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>_TypeInfo,method);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_MirrorSkinPreview_Copy>__ctor__);
		this.copies = __this_00;
		func_0x026009b8(&this.copies,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

