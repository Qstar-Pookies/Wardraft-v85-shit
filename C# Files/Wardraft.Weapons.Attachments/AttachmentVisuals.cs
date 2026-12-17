// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public static class AttachmentVisuals // TypeDefIndex: 170
{
	// Fields
	private static readonly Dictionary<MeshFilter, Mesh> visualOriginals; // 0x0

	// Methods

	public static GameObject MeshCopy(GameObject gunPrefab, Transform parent, Material overrideMat)
	{
		System_String_o *pSVar1;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *dst;
		MethodInfo *method_00;

		if (gunPrefab != null) {
			pSVar1 = UnityEngine_Object.get_name(gunPrefab);
			pSVar1 = System_String.Concat(pSVar1,"_Visual");
			this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(this,pSVar1);
			if ((this != null) && (pUVar2 = UnityEngine_GameObject.get_transform(this), pUVar2 != null)) {
				method_00 = 0x0;
				UnityEngine_Transform.SetParent(pUVar2,parent,false);
				pUVar2 = UnityEngine_GameObject.get_transform(gunPrefab);
				dst = UnityEngine_GameObject.get_transform(this);
				if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
				}
				Wardraft_Weapons_Attachments_AttachmentVisuals.CopyChildren(pUVar2,dst,overrideMat,method_00);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	private static void CopyChildren(Transform src, Transform dst, Material mat)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Transform_o *this;
		System_String_o *pSVar4;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *method_00;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o value;

		if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_AttachmentVisuals.CopyRenderer(src,dst,mat,method);
		if (src != null) {
			iVar2 = UnityEngine_Transform.get_childCount(src);
			if (0 < iVar2) {
				iVar2 = 0;
				do {
					this = UnityEngine_Transform.GetChild(src,iVar2);
					if (this == null) goto LAB_029b39a8;
					pSVar4 = UnityEngine_Object.get_name(this);
					bVar1 = System_String.op_Equality(pSVar4,"Flash");
					if (!bVar1) {
						x =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<ParticleSystem>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar1) {
							pSVar4 = UnityEngine_Object.get_name(this);
							__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(__this_00,pSVar4);
							__this_01 = UnityEngine_Component.get_gameObject(this);
							if ((__this_01 == null) || (bVar1 = UnityEngine_GameObject.get_activeSelf(__this_01), __this_00 == null)) goto LAB_029b39a8;
							UnityEngine_GameObject.SetActive(__this_00,bVar1);
							pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
							if (pUVar5 == null) goto LAB_029b39a8;
							method_00 = 0x0;
							UnityEngine_Transform.SetParent(pUVar5,dst,false);
							pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
							UVar6 = UnityEngine_Transform.get_localPosition(this);
							if (pUVar5 == null) goto LAB_029b39a8;
							UnityEngine_Transform.set_localPosition(pUVar5,UVar6);
							pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
							value = UnityEngine_Transform.get_localRotation(this);
							if (pUVar5 == null) goto LAB_029b39a8;
							UnityEngine_Transform.set_localRotation(pUVar5,value);
							pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
							UVar6 = UnityEngine_Transform.get_localScale(this);
							if (pUVar5 == null) goto LAB_029b39a8;
							UnityEngine_Transform.set_localScale(pUVar5,UVar6);
							pUVar5 = UnityEngine_GameObject.get_transform(__this_00);
							if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
							}
							Wardraft_Weapons_Attachments_AttachmentVisuals.CopyChildren(this,pUVar5,mat,method_00);
						}
					}
					iVar2 = iVar2 + 1;
					iVar3 = UnityEngine_Transform.get_childCount(src);
				} while (iVar2 < iVar3);
			}
			return;
		}
		LAB_029b39a8:
		ThrowNullReferenceException();
	}

	private static void CopyRenderer(Transform src, Transform dst, Material mat)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *x_01;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_MeshFilter_o *this;
		UnityEngine_Mesh_o *value;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Material_array *value_00;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		UnityEngine_Material_o **ppUVar7;
		ulong uVar8;

		if (src == null) goto LAB_029b3c7c;
		x =  UnityEngine_Component.GetComponent<object>(src, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
		x_00 =  UnityEngine_Component.GetComponent<object>(src, Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x_00,null);
			if (!bVar2) {
				if (x != null) {
					x_01 =  UnityEngine_MeshFilter.get_sharedMesh(x);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x_01,null);
					if (bVar2) {
						return;
					}
					if ((dst != null) && (pUVar3 = UnityEngine_Component.get_gameObject(dst), pUVar3 != null)) {
						this =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
						value = UnityEngine_MeshFilter.get_sharedMesh(x);
						if (this != null) {
							UnityEngine_MeshFilter.set_sharedMesh(this,value);
							pUVar3 = UnityEngine_Component.get_gameObject(dst);
							if (pUVar3 != null) {
								__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(mat,null);
								if (x_00 != null) {
									value_00 = UnityEngine_Renderer.get_sharedMaterials(x_00);
									if (bVar2) {
										if ((value_00 == null) || (value_00 =  func_0x02600adc(UnityEngine_Material___TypeInfo, (int)value_00.Length), value_00 == null)) goto LAB_029b3c7c;
										if (0 < (int)value_00.Length) {
											uVar8 = 0;
											uVar6 = value_00.Length & 0xffffffff;
											ppUVar7 = value_00.m_Items;
											do {
												if (mat != null) {
													lVar4 = func_0x02600b70(mat,(((value_00.obj).klass)._1).element_class);
													if (lVar4 == 0) {
														uVar5 = func_0x02600cac();
														FUN_02600b5c(uVar5,0);
													}
													uVar6 = (ulong)(uint)value_00.Length;
												}
												*ppUVar7 = mat;
												func_0x026009b8(ppUVar7,mat);
												uVar1 = (uint)value_00.Length;
												uVar6 = (ulong)uVar1;
												uVar8 = uVar8 + 1;
												ppUVar7 = ppUVar7 + 1;
											} while ((long)uVar8 < (long)(int)uVar1);
										}
									}
									if (__this_00 != null) {
										UnityEngine_Renderer.set_sharedMaterials(__this_00,value_00);
										UnityEngine_Renderer.set_shadowCastingMode(__this_00,0);
										if (pcRam0000000005e1a210 == (code *)0x0) {
											pcRam0000000005e1a210 = (code *)func_0x026009d0(&UNK_01173152 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
										}
										(*pcRam0000000005e1a210)(__this_00,0);
										return;
									}
								}
							}
						}
					}
				}
		LAB_029b3c7c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static Transform Mirror(Transform t, Transform srcRoot, Transform copyRoot)
	{
		int index;
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		System_String_o *pSVar4;
		System_Object_array *pSVar5;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(t,null);
		if (bVar3) {
			return 0x0;
		}
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		while( true ) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(t,null);
			if (!bVar3) break;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(t,srcRoot);
			if (!bVar3) break;
			if ((t == null) || (pSVar4 = UnityEngine_Object.get_name(t), pMVar2 = Method_System_Collections_Generic_List<string>_Add__, this == null)) goto LAB_029b3ebc;
			pSVar5 = this._items;
			this._version = this._version + 1;
			if (pSVar5 == null) goto LAB_029b3ebc;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar5.Length) {
				this._size = uVar1 + 1;
				pSVar5[(int)uVar1] = pSVar4;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(this,pSVar4, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
			t = UnityEngine_Transform.get_parent(t);
		}
		if (this != null) {
			index = this._size;
			while( true ) {
				index = index + -1;
				if (index < 0) {
					return copyRoot;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(copyRoot,null);
				if (!bVar3) {
					return copyRoot;
				}
				pSVar4 =  System_Collections_Generic_List<object>.get_Item(this,index,  Method_System_Collections_Generic_List<string>_get_Item__);
				if (copyRoot == null) break;
				copyRoot = UnityEngine_Transform.Find(copyRoot,pSVar4);
			}
		}
		LAB_029b3ebc:
		ThrowNullReferenceException();
	}

	public static GameObject[] Attach(GameObject gunPrefab, GameObject copy, Loadout l, Material overrideMat)
	{
		byte id;
		UnityEngine_GameObject_array *pUVar1;
		Wardraft_Weapons_Attachments_GunSpec_o *this;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Material_o *method_01;
		MethodInfo *in_x5;
		ulong uVar3;
		UnityEngine_GameObject_o **ppUVar4;
		undefined1 auVar5 [16];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_58 [4];

		method_01 = overrideMat;
		aWStack_58[0].code = l.code;
		auVar5 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,5);
		method_00 = auVar5._8_8_;
		pUVar1 = auVar5._0_8_;
		if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
			method_00 = extraout_x1;
		}
		this = Wardraft_Weapons_Attachments_AttachmentVisuals.SpecOf(gunPrefab,method_00);
		if (this != null) {
			l = Wardraft_Weapons_Attachments_GunSpec.Clean(this,l);
			aWStack_58[0] = l;
		}
		if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(copy,this,l,method_01);
		uVar3 = 0;
		ppUVar4 = pUVar1.m_Items;
		do {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_58,(byte)uVar3);
			if (id != 0) {
				if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar2 = Wardraft_Weapons_Attachments_AttachmentVisuals.AttachOne(gunPrefab,copy,(byte)uVar3,id,overrideMat,in_x5);
				*ppUVar4 = pUVar2;
				func_0x026009b8(ppUVar4,pUVar2);
			}
			uVar3 = uVar3 + 1;
			ppUVar4 = ppUVar4 + 1;
			if (uVar3 == 5) {
				return pUVar1;
			}
		} while( true );
	}

	public static GunSpec SpecOf(GameObject gunPrefab)
	{
		bool bVar1;
		int length;
		System_Collections_Generic_Dictionary_object__object__o *this;
		System_String_o *value;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(gunPrefab,null);
		x = 0x0;
		if (bVar1) {
			if (gunPrefab == null) goto LAB_029b4190;
			x =  UnityEngine_GameObject.GetComponent<object>(gunPrefab,Method_UnityEngine_GameObject_GetComponent<Gun>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return 0x0;
		}
		if (x != null) {
			x_00 = x[1].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar1) {
				return 0x0;
			}
			if (x[1].monitor != null) {
				value = UnityEngine_Object.get_name(x[1].monitor);
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo);
				}
				bVar1 = System_String.IsNullOrEmpty(value);
				if (!bVar1) {
					if (value != null) {
						length = System_String.IndexOf(value,0x40);
						if (-1 < length) {
							value = System_String.Substring(value,0,length);
						}
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this =  Wardraft_Weapons_Attachments_AttachmentCatalog.specs;
						if (this != null) {
							System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,value,(Il2CppObject **)&stack0xffffffffffffffe8,  Method_System_Collections_Generic_Dictionary<string,_GunSpec>_TryGetValue__);
							return 0x0;
						}
					}
					ThrowNullReferenceException();
				}
				return 0x0;
			}
		}
		LAB_029b4190:
		ThrowNullReferenceException();
	}

	public static void SetStripped(GameObject copy, GunSpec spec, Loadout l)
	{
		byte bVar1;
		byte bVar2;
		System_Collections_Generic_Dictionary_MeshFilter__Mesh__o *originals;
		MethodInfo *in_x5;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		originals = Wardraft_Weapons_Attachments_AttachmentVisuals. visualOriginals;
		aWStack_38[0].code = l.code;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,1);
		bVar2 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_38,0);
		Wardraft_Weapons_Attachments_GunAttachments.SetBodyVariant(copy,spec,bVar1 != 0,bVar2 != 0,originals,in_x5);
		return;
	}

	public static GameObject AttachOne(GameObject gunPrefab, GameObject copy, AttachmentSlot slot, AttachmentId id, Material overrideMat)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Weapons_Attachments_GunAttachments_o *this;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *__this_00;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *copyRoot;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Object_o *__this_01;
		System_String_o *pSVar6;
		System_Object_array *pSVar7;
		UnityEngine_GameObject_o *__this_02;
		MethodInfo *pMVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Transform_o *t;
		uint uVar10;
		float fVar11;
		UnityEngine_Vector3_o value;

		pMVar8 = (ulong)id;
		if (gunPrefab == null) {
		LAB_029b4598:
			ThrowNullReferenceException();
		}
		this =  UnityEngine_GameObject.GetComponent<object>(gunPrefab,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
		__this_00 = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if ((id != 0) && (!bVar2)) {
				if (this != null) {
					pWVar3 = Wardraft_Weapons_Attachments_GunAttachments.MountFor(this,slot,id,pMVar8);
					if (pWVar3 == null) {
						return 0x0;
					}
					t = pWVar3.point;
					pUVar4 = UnityEngine_GameObject.get_transform(gunPrefab);
					if (copy != null) {
						copyRoot = UnityEngine_GameObject.get_transform(copy);
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
						}
						pUVar4 = Wardraft_Weapons_Attachments_AttachmentVisuals.Mirror(t,pUVar4,copyRoot,pMVar8);
						if (__this_00 != null) {
							pMVar8 = 0x0;
							pUVar5 =  Wardraft_Weapons_Attachments_AttachmentLibrary.Prefab(__this_00,id,pWVar3.variant);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
							if (bVar2) {
								return 0x0;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
							if (bVar2) {
								return 0x0;
							}
							if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_01 =  Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(pUVar5,pUVar4,overrideMat,pMVar8);
							if ((pUVar5 != null) && (pSVar6 = UnityEngine_Object.get_name(pUVar5), __this_01 != null)) {
								UnityEngine_Object.set_name(__this_01,pSVar6);
								pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
								fVar11 = pWVar3.scale;
								if (fVar11 <= 0.0) {
									fVar11 = 1.0;
								}
								if (pUVar4 != null) {
									pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
									value.z = fVar11 * (pUVar9.oneVector).z;
									value.y = fVar11 * (pUVar9.oneVector).y;
									value.x = fVar11 * (pUVar9.oneVector).x;
									UnityEngine_Transform.set_localScale(pUVar4,value);
									pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
									if (pSVar7 != null) {
										uVar1 = (uint)pSVar7.Length;
										if ((int)uVar1 < 1) {
											return __this_01;
										}
										uVar10 = 0;
										while( true ) {
											pUVar5 = pSVar7[(int)uVar10];
											if (pUVar5 == null) break;
											pSVar6 = UnityEngine_Object.get_name(pUVar5);
											bVar2 = System_String.op_Equality(pSVar6,"Beam");
											if (bVar2) {
		LAB_029b4548:
												__this_02 = UnityEngine_Component.get_gameObject(pUVar5);
												if (__this_02 == null) break;
												UnityEngine_GameObject.SetActive(__this_02,false);
											}
											else {
												pSVar6 = UnityEngine_Object.get_name(pUVar5);
												bVar2 = System_String.op_Equality(pSVar6,"Dot");
												if (bVar2) goto LAB_029b4548;
											}
											uVar1 = (uint)pSVar7.Length;
											uVar10 = uVar10 + 1;
											if ((int)uVar1 <= (int)uVar10) {
												return __this_01;
											}
										}
									}
								}
							}
						}
					}
				}
				goto LAB_029b4598;
			}
		}
		return 0x0;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_MeshFilter__Mesh__o *this;
		Wardraft_Weapons_Attachments_AttachmentVisuals_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<MeshFilter,_Mesh>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(this,  Method_System_Collections_Generic_Dictionary<MeshFilter,_Mesh>__ctor__);
		Wardraft_Weapons_Attachments_AttachmentVisuals.visualOriginals = this;
		pWVar4 = Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo.static_fields;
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

