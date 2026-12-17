// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[DisallowMultipleComponent]
public class ItemLanding : MonoBehaviour // TypeDefIndex: 681
{
	// Fields
	public const float HardFriction = 1;
	public const float HardStaticFriction = 1.1;
	public const float HardBounciness = 0;
	public const float RoughFriction = 1.3;
	public const float RoughStaticFriction = 1.4;
	public const float RoughBounciness = 0;
	public const float AngularDrag = 0.5;
	public const float LinearDrag = 0;
	public const float MaxSpin = 7;
	private static PhysicMaterial hardMaterial; // 0x0
	private static PhysicMaterial roughMaterial; // 0x8
	private Rigidbody body; // 0x20
	private readonly List<Collider> colliders; // 0x28
	private PhysicMaterial current; // 0x30

	// Properties
	public static PhysicMaterial HardMaterial { get; }
	public static PhysicMaterial RoughMaterial { get; }
	public PhysicMaterial Current { get; }

	// Methods

	public static PhysicMaterial get_HardMaterial()
	{
		bool bVar1;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_PhysicMaterial_o *pUVar2;

		x = Wardraft_Interaction_ItemLanding.hardMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = Wardraft_Interaction_ItemLanding.hardMaterial;
		}
		else {
			pUVar2 = Wardraft_Interaction_ItemLanding.Make("Item hard floor (runtime)",1.0,1.1,0.0,3,method_00);
			Wardraft_Interaction_ItemLanding.hardMaterial = pUVar2;
			func_0x026009b8(Wardraft_Interaction_ItemLanding_TypeInfo.static_fields,pUVar2);
		}
		return pUVar2;
	}

	public static PhysicMaterial get_RoughMaterial()
	{
		bool bVar1;
		MethodInfo *method_00;
		UnityEngine_PhysicMaterial_o **ppUVar2;
		UnityEngine_Object_o *x;
		UnityEngine_PhysicMaterial_o *pUVar3;

		x =  Wardraft_Interaction_ItemLanding.roughMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar3 = Wardraft_Interaction_ItemLanding.roughMaterial;
		}
		else {
			pUVar3 = Wardraft_Interaction_ItemLanding.Make("Item snow / dirt (runtime)",1.3,1.4,0.0,3,method_00);
			ppUVar2 = &Wardraft_Interaction_ItemLanding.roughMaterial;
			*ppUVar2 = pUVar3;
			func_0x026009b8(ppUVar2,pUVar3);
		}
		return pUVar3;
	}

	private static PhysicMaterial Make(string name, float dynamicFriction, float staticFriction, float bounce, PhysicMaterialCombine combine)
	{
		UnityEngine_PhysicMaterial_o *this;

		this = func_0x02600c80(UnityEngine_PhysicMaterial_TypeInfo);
		UnityEngine_PhysicMaterial.ctor(this,name);
		if (this != null) {
			UnityEngine_PhysicMaterial.set_dynamicFriction(this,dynamicFriction);
			UnityEngine_PhysicMaterial.set_staticFriction(this,staticFriction);
			UnityEngine_PhysicMaterial.set_frictionCombine(this,combine);
			UnityEngine_PhysicMaterial.set_bounciness(this,bounce);
			UnityEngine_PhysicMaterial.set_bounceCombine(this,2);
			return this;
		}
		ThrowNullReferenceException();
	}

	public PhysicMaterial get_Current()
	{
		return this.current;
	}

	private void Awake()
	{
		int length;
		uint uVar1;
		Il2CppObject *x;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Rigidbody_o *pUVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *name;
		MethodInfo *method_00;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Collider__o *pSVar7;
		UnityEngine_Collider_array *pUVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_PhysicMaterial_o **ppUVar10;
		UnityEngine_Rigidbody_o **ppUVar11;
		UnityEngine_Collider_o *__this_02;
		UnityEngine_PhysicMaterial_o *m;
		UnityEngine_Object_o *y;
		uint uVar12;
		float fVar13;
		float fVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar23;
		undefined8 uVar22;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		pUVar5 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		ppUVar11 = &this.body;
		*ppUVar11 = pUVar5;
		func_0x026009b8(ppUVar11,pUVar5);
		if (*ppUVar11 != null) {
			UnityEngine_Rigidbody.set_drag(*ppUVar11,0.0);
			if (*ppUVar11 != null) {
				UnityEngine_Rigidbody.set_angularDrag(*ppUVar11,0.5);
				if (*ppUVar11 != null) {
					UnityEngine_Rigidbody.set_maxAngularVelocity(*ppUVar11,7.0);
					if (*ppUVar11 != null) {
						UnityEngine_Rigidbody.set_interpolation(*ppUVar11,1);
						pSVar7 = this.colliders;
						if (pSVar7 != null) {
							length = pSVar7._size;
							pSVar7._size = 0;
							pSVar7._version = pSVar7._version + 1;
							if (0 < length) {
								in_x3 = 0x0;
								System_Array.Clear(pSVar7._items,0,length);
							}
							pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
							if (pSVar3 != null) {
								uVar1 = (uint)pSVar3.Length;
								if (0 < (int)uVar1) {
									uVar12 = 0;
									do {
										__this_02 = pSVar3[(int)uVar12];
										if (__this_02 == null) goto LAB_0286891c;
										bVar2 = UnityEngine_Collider.get_isTrigger(__this_02);
										if (!bVar2) {
											pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(__this_02,  Method_UnityEngine_Component_GetComponentInParent<Rigidbody>__);
											y = this.body;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar2 = UnityEngine_Object.op_Equality(pUVar4,y);
											pMVar6 = Method_System_Collections_Generic_List<Collider>_Add__;
											if (bVar2) {
												pSVar7 = this.colliders;
												if (pSVar7 == null) goto LAB_0286891c;
												pUVar8 = pSVar7._items;
												pSVar7._version = pSVar7._version + 1;
												if (pUVar8 == null) goto LAB_0286891c;
												uVar1 = pSVar7._size;
												if (uVar1 < (uint)pUVar8.Length) {
													pSVar7._size = uVar1 + 1;
													pUVar8[(int)uVar1] = __this_02;
													func_0x026009b8(pUVar8.m_Items + (int)uVar1,__this_02);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar7, __this_02, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
												}
											}
										}
										uVar1 = (uint)pSVar3.Length;
										uVar12 = uVar12 + 1;
									} while ((int)uVar12 < (int)uVar1);
								}
								ppUVar10 = &this.current;
								pUVar4 = *ppUVar10;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar6 = 0x0;
								bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
								if (bVar2) {
									m = *ppUVar10;
								}
								else {
									m = Wardraft_Interaction_ItemLanding.get_HardMaterial((ulong)bVar2);
								}
								this.current = 0x0;
								func_0x026009b8(ppUVar10,0);
								Wardraft_Interaction_ItemLanding.SetMaterial(this,m,pMVar6);
								SStack_b0._list = 0x0;
								SStack_b0._index = 0;
								SStack_b0._version = 0;
								SStack_b0._current = 0x0;
								UStack_c0.z = 0.0;
								UStack_c0.x = 0.0;
								UStack_c0.y = 0.0;
								fStack_c4 = 0.0;
								pUVar4 = this.body;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
								if (!bVar2) {
									if (this.colliders == null) {
		LAB_0286df48:
										ThrowNullReferenceException();
									}
									pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar17 = (pUVar9.zeroVector).y;
									fVar21 = (pUVar9.zeroVector).z;
									fVar18 = (pUVar9.zeroVector).x;
									uVar22._0_4_ = (pUVar9.zeroVector).x;
									uVar22._4_4_ = (pUVar9.zeroVector).y;
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,this.colliders, Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
									fVar16 = 0.0;
									SStack_b0._index = SStack_e0._index;
									SStack_b0._version = SStack_e0._version;
									SStack_b0._list = SStack_e0._list;
									SStack_b0._current = SStack_e0._current;
									fVar20 = 0.0;
									fVar19 = fVar21;
		LAB_0286dcd0:
									bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
									x = SStack_b0._current;
									fVar23 = (float)((ulong)uVar22 >> 0x20);
									if (bVar2) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Equality(x,null);
										if (!bVar2) {
											__this_00 = UnityEngine_Component.get_gameObject(x);
											bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
											if ((bVar2) && (bVar2 = Wardraft_Interaction_ItemLanding.Measure(x,&UStack_c0,&fStack_c4,in_x3), bVar2)) {
												if (this.body == null)
												{
													ThrowNullReferenceException();
												}
												__this_01 = UnityEngine_Component.get_transform(this.body);
												UVar24.z = UStack_c0.z;
												UVar24.x = UStack_c0.x;
												UVar24.y = UStack_c0.y;
												UVar24 = UnityEngine_Transform.InverseTransformPoint(__this_01,UVar24);
												pUVar4 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<ItemMassPart>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
												fVar14 = fStack_c4;
												if (bVar2) {
													fVar13 = *(float *)((long)&pUVar4[1].monitor + 4);
													if (0.0 < fVar13) {
														fVar20 = fVar20 + fVar13;
														fVar18 = fVar18 + UVar24.x * fVar13;
														fVar17 = fVar17 + UVar24.y * fVar13;
														fVar19 = fVar19 + UVar24.z * fVar13;
														goto LAB_0286dcd0;
													}
												}
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
												if (bVar2) {
													fVar13 = *(float *)&pUVar4[1].monitor;
												}
												else {
													name = UnityEngine_Object.get_name(x);
													fVar13 = Wardraft_Interaction_ItemLanding.DensityByName(name,method_00);
												}
												fVar14 = fVar14 * fVar13;
												fVar16 = fVar16 + fVar14;
												uVar22 = CONCAT44(fVar23 + UVar24.y * fVar14,(float)uVar22 + UVar24.x * fVar14);
												fVar21 = fVar21 + UVar24.z * fVar14;
											}
										}
										goto LAB_0286dcd0;
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
									if ((0.0 < fVar16) || (0.0 < fVar20)) {
										if (this.body == null) goto LAB_0286df48;
										fVar14 = UnityEngine_Rigidbody.get_mass(this.body);
										if (fVar16 <= 0.0) {
											fVar13 = 0.0;
											pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar15._0_4_ = (pUVar9.zeroVector).x;
											uVar15._4_4_ = (pUVar9.zeroVector).y;
											fVar16 = (pUVar9.zeroVector).z;
										}
										else {
											fVar13 = fVar14 - fVar20;
											if (fVar14 - fVar20 <= 0.0) {
												fVar13 = 0.0;
											}
											uVar15 = CONCAT44((fVar23 / fVar16) * fVar13,((float)uVar22 / fVar16) * fVar13);
											fVar16 = (fVar21 / fVar16) * fVar13;
										}
										fVar20 = fVar20 + fVar13;
										if (0.0 < fVar20) {
											if (this.body == null) goto LAB_0286df48;
											value.z = (fVar19 + fVar16) / fVar20;
											value.y = (fVar17 + (float)((ulong)uVar15 >> 0x20)) / fVar20;
											value.x = (fVar18 + (float)uVar15) / fVar20;
											UnityEngine_Rigidbody.set_centerOfMass(this.body,value);
										}
									}
								}
								return;
							}
						}
		LAB_0286891c:
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void RefreshColliders()
	{
		int length;
		uint uVar1;
		Il2CppObject *x;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *name;
		MethodInfo *method_00;
		MethodInfo *pMVar5;
		MethodInfo *in_x3;
		System_Collections_Generic_List_Collider__o *pSVar6;
		UnityEngine_Collider_array *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_PhysicMaterial_o **ppUVar9;
		UnityEngine_Collider_o *__this_02;
		UnityEngine_PhysicMaterial_o *m;
		UnityEngine_Object_o *y;
		uint uVar10;
		float fVar11;
		float fVar12;
		undefined8 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar21;
		undefined8 uVar20;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		pSVar6 = this.colliders;
		if (pSVar6 != null) {
			length = pSVar6._size;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < length) {
				in_x3 = 0x0;
				System_Array.Clear(pSVar6._items,0,length);
			}
			pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if (pSVar3 != null) {
				uVar1 = (uint)pSVar3.Length;
				if (0 < (int)uVar1) {
					uVar10 = 0;
					do {
						__this_02 = pSVar3[(int)uVar10];
						if (__this_02 == null) goto LAB_0286891c;
						bVar2 = UnityEngine_Collider.get_isTrigger(__this_02);
						if (!bVar2) {
							pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(__this_02,  Method_UnityEngine_Component_GetComponentInParent<Rigidbody>__);
							y = this.body;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar4,y);
							pMVar5 = Method_System_Collections_Generic_List<Collider>_Add__;
							if (bVar2) {
								pSVar6 = this.colliders;
								if (pSVar6 == null) goto LAB_0286891c;
								pUVar7 = pSVar6._items;
								pSVar6._version = pSVar6._version + 1;
								if (pUVar7 == null) goto LAB_0286891c;
								uVar1 = pSVar6._size;
								if (uVar1 < (uint)pUVar7.Length) {
									pSVar6._size = uVar1 + 1;
									pUVar7[(int)uVar1] = __this_02;
									func_0x026009b8(pUVar7.m_Items + (int)uVar1,__this_02);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(pSVar6, __this_02, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
						uVar1 = (uint)pSVar3.Length;
						uVar10 = uVar10 + 1;
					} while ((int)uVar10 < (int)uVar1);
				}
				ppUVar9 = &this.current;
				pUVar4 = *ppUVar9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar5 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar2) {
					m = *ppUVar9;
				}
				else {
					m = Wardraft_Interaction_ItemLanding.get_HardMaterial((ulong)bVar2);
				}
				this.current = 0x0;
				func_0x026009b8(ppUVar9,0);
				Wardraft_Interaction_ItemLanding.SetMaterial(this,m,pMVar5);
				SStack_b0._list = 0x0;
				SStack_b0._index = 0;
				SStack_b0._version = 0;
				SStack_b0._current = 0x0;
				UStack_c0.z = 0.0;
				UStack_c0.x = 0.0;
				UStack_c0.y = 0.0;
				fStack_c4 = 0.0;
				pUVar4 = this.body;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
				if (!bVar2) {
					if (this.colliders == null) {
		LAB_0286df48:
						ThrowNullReferenceException();
					}
					pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar15 = (pUVar8.zeroVector).y;
					fVar19 = (pUVar8.zeroVector).z;
					fVar16 = (pUVar8.zeroVector).x;
					uVar20._0_4_ = (pUVar8.zeroVector).x;
					uVar20._4_4_ = (pUVar8.zeroVector).y;
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,this.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
					fVar14 = 0.0;
					SStack_b0._index = SStack_e0._index;
					SStack_b0._version = SStack_e0._version;
					SStack_b0._list = SStack_e0._list;
					SStack_b0._current = SStack_e0._current;
					fVar18 = 0.0;
					fVar17 = fVar19;
		LAB_0286dcd0:
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
					x = SStack_b0._current;
					fVar21 = (float)((ulong)uVar20 >> 0x20);
					if (bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar2) {
							__this_00 = UnityEngine_Component.get_gameObject(x);
							bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
							if ((bVar2) && (bVar2 = Wardraft_Interaction_ItemLanding.Measure(x,&UStack_c0,&fStack_c4,in_x3), bVar2))
							{
								__this_01 = UnityEngine_Component.get_transform(this.body);
								UVar22.z = UStack_c0.z;
								UVar22.x = UStack_c0.x;
								UVar22.y = UStack_c0.y;
								UVar22 = UnityEngine_Transform.InverseTransformPoint(__this_01,UVar22);
								pUVar4 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<ItemMassPart>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
								fVar12 = fStack_c4;
								if (bVar2) {
									fVar11 = *(float *)((long)&pUVar4[1].monitor + 4);
									if (0.0 < fVar11) {
										fVar18 = fVar18 + fVar11;
										fVar16 = fVar16 + UVar22.x * fVar11;
										fVar15 = fVar15 + UVar22.y * fVar11;
										fVar17 = fVar17 + UVar22.z * fVar11;
										goto LAB_0286dcd0;
									}
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
								if (bVar2) {
									fVar11 = *(float *)&pUVar4[1].monitor;
								}
								else {
									name = UnityEngine_Object.get_name(x);
									fVar11 = Wardraft_Interaction_ItemLanding.DensityByName(name,method_00);
								}
								fVar12 = fVar12 * fVar11;
								fVar14 = fVar14 + fVar12;
								uVar20 = CONCAT44(fVar21 + UVar22.y * fVar12,(float)uVar20 + UVar22.x * fVar12);
								fVar19 = fVar19 + UVar22.z * fVar12;
							}
						}
						goto LAB_0286dcd0;
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
					if ((0.0 < fVar14) || (0.0 < fVar18)) {
						if (this.body == null) goto LAB_0286df48;
						fVar12 = UnityEngine_Rigidbody.get_mass(this.body);
						if (fVar14 <= 0.0) {
							fVar11 = 0.0;
							pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar13._0_4_ = (pUVar8.zeroVector).x;
							uVar13._4_4_ = (pUVar8.zeroVector).y;
							fVar14 = (pUVar8.zeroVector).z;
						}
						else {
							fVar11 = fVar12 - fVar18;
							if (fVar12 - fVar18 <= 0.0) {
								fVar11 = 0.0;
							}
							uVar13 = CONCAT44((fVar21 / fVar14) * fVar11,((float)uVar20 / fVar14) * fVar11);
							fVar14 = (fVar19 / fVar14) * fVar11;
						}
						fVar18 = fVar18 + fVar11;
						if (0.0 < fVar18) {
							if (this.body == null) goto LAB_0286df48;
							value.z = (fVar17 + fVar14) / fVar18;
							value.y = (fVar15 + (float)((ulong)uVar13 >> 0x20)) / fVar18;
							value.x = (fVar16 + (float)uVar13) / fVar18;
							UnityEngine_Rigidbody.set_centerOfMass(this.body,value);
						}
					}
				}
				return;
			}
		}
		LAB_0286891c:
		ThrowNullReferenceException();
	}

	private void SetMaterial(PhysicMaterial m)
	{
		Il2CppObject *x;
		bool bVar1;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		x_00 = this.current;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,m);
		if (!bVar1) {
			this.current = m;
			func_0x026009b8(&this.current,m);
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
			while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), x = SStack_48._current, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					UnityEngine_Collider.set_sharedMaterial(x,m);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
		}
		return;
	}

	private void OnCollisionEnter(Collision c)
	{
		Il2CppObject *x;
		bool bVar1;
		uint uVar2;
		UnityEngine_Collider_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		if (this.body != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
			if (!bVar1) {
				if ((c == null) || (pUVar3 = UnityEngine_Collision.get_collider(c), pUVar3 == null)) goto LAB_0286e11c;
				pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(pUVar3,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (!bVar1) {
					pUVar3 = UnityEngine_Collision.get_collider(c);
					uVar2 = Wardraft_Effects_ImpactSurface.Of(pUVar3,4);
					if ((uVar2 | 4) == 4) {
						pUVar4 =  Wardraft_Interaction_ItemLanding.get_RoughMaterial((ulong)uVar2);
					}
					else {
						pUVar4 =  Wardraft_Interaction_ItemLanding.get_HardMaterial((ulong)uVar2);
					}
					SStack_48._list = 0x0;
					SStack_48._index = 0;
					SStack_48._version = 0;
					SStack_48._current = 0x0;
					x_00 = this.current;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x_00,pUVar4);
					if (!bVar1) {
						this.current = pUVar4;
						func_0x026009b8(&this.current,pUVar4);
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
						while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), x = SStack_48._current, bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								UnityEngine_Collider.set_sharedMaterial(x,pUVar4);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
					}
					return;
				}
			}
			return;
		}
		LAB_0286e11c:
		ThrowNullReferenceException();
	}

	private void OnCollisionStay(Collision c)
	{
		Il2CppObject *x;
		bool bVar1;
		uint uVar2;
		UnityEngine_Collider_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		if (this.body != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
			if (!bVar1) {
				if ((c == null) || (pUVar3 = UnityEngine_Collision.get_collider(c), pUVar3 == null)) goto LAB_0286e11c;
				pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(pUVar3,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (!bVar1) {
					pUVar3 = UnityEngine_Collision.get_collider(c);
					uVar2 = Wardraft_Effects_ImpactSurface.Of(pUVar3,4);
					if ((uVar2 | 4) == 4) {
						pUVar4 =  Wardraft_Interaction_ItemLanding.get_RoughMaterial((ulong)uVar2);
					}
					else {
						pUVar4 =  Wardraft_Interaction_ItemLanding.get_HardMaterial((ulong)uVar2);
					}
					SStack_48._list = 0x0;
					SStack_48._index = 0;
					SStack_48._version = 0;
					SStack_48._current = 0x0;
					x_00 = this.current;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x_00,pUVar4);
					if (!bVar1) {
						this.current = pUVar4;
						func_0x026009b8(&this.current,pUVar4);
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
						while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), x = SStack_48._current, bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								UnityEngine_Collider.set_sharedMaterial(x,pUVar4);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
					}
					return;
				}
			}
			return;
		}
		LAB_0286e11c:
		ThrowNullReferenceException();
	}

	private void Surface(Collision c)
	{
		Il2CppObject *x;
		bool bVar1;
		uint uVar2;
		UnityEngine_Collider_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		if (this.body != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
			if (!bVar1) {
				if ((c == null) || (pUVar3 = UnityEngine_Collision.get_collider(c), pUVar3 == null)) goto LAB_0286e11c;
				pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(pUVar3,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (!bVar1) {
					pUVar3 = UnityEngine_Collision.get_collider(c);
					uVar2 = Wardraft_Effects_ImpactSurface.Of(pUVar3,4);
					if ((uVar2 | 4) == 4) {
						pUVar4 =  Wardraft_Interaction_ItemLanding.get_RoughMaterial((ulong)uVar2);
					}
					else {
						pUVar4 =  Wardraft_Interaction_ItemLanding.get_HardMaterial((ulong)uVar2);
					}
					SStack_48._list = 0x0;
					SStack_48._index = 0;
					SStack_48._version = 0;
					SStack_48._current = 0x0;
					x_00 = this.current;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x_00,pUVar4);
					if (!bVar1) {
						this.current = pUVar4;
						func_0x026009b8(&this.current,pUVar4);
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
						while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), x = SStack_48._current, bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								UnityEngine_Collider.set_sharedMaterial(x,pUVar4);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
					}
					return;
				}
			}
			return;
		}
		LAB_0286e11c:
		ThrowNullReferenceException();
	}

	public void RefreshCenterOfMass()
	{
		Il2CppObject *x;
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_String_o *name;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Object_o *pUVar3;
		float fVar4;
		float fVar5;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar14;
		undefined8 uVar13;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		pUVar3 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (!bVar1) {
			if (this.colliders == null) {
		LAB_0286df48:
				ThrowNullReferenceException();
			}
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar2.zeroVector).y;
			fVar12 = (pUVar2.zeroVector).z;
			fVar9 = (pUVar2.zeroVector).x;
			uVar13._0_4_ = (pUVar2.zeroVector).x;
			uVar13._4_4_ = (pUVar2.zeroVector).y;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,this.colliders,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
			fVar7 = 0.0;
			SStack_b0._index = SStack_e0._index;
			SStack_b0._version = SStack_e0._version;
			SStack_b0._list = SStack_e0._list;
			SStack_b0._current = SStack_e0._current;
			fVar11 = 0.0;
			fVar10 = fVar12;
		LAB_0286dcd0:
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
			x = SStack_b0._current;
			fVar14 = (float)((ulong)uVar13 >> 0x20);
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					__this_00 = UnityEngine_Component.get_gameObject(x);
					bVar1 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
					if ((bVar1) && (bVar1 = Wardraft_Interaction_ItemLanding.Measure(x,&UStack_c0,&fStack_c4,in_x3), bVar1)) {
						__this_01 = UnityEngine_Component.get_transform(this.body);
						UVar15.z = UStack_c0.z;
						UVar15.x = UStack_c0.x;
						UVar15.y = UStack_c0.y;
						UVar15 = UnityEngine_Transform.InverseTransformPoint(__this_01,UVar15);
						pUVar3 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<ItemMassPart>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						fVar5 = fStack_c4;
						if (bVar1) {
							fVar4 = *(float *)((long)&pUVar3[1].monitor + 4);
							if (0.0 < fVar4) {
								fVar11 = fVar11 + fVar4;
								fVar9 = fVar9 + UVar15.x * fVar4;
								fVar8 = fVar8 + UVar15.y * fVar4;
								fVar10 = fVar10 + UVar15.z * fVar4;
								goto LAB_0286dcd0;
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar1) {
							fVar4 = *(float *)&pUVar3[1].monitor;
						}
						else {
							name = UnityEngine_Object.get_name(x);
							fVar4 = Wardraft_Interaction_ItemLanding.DensityByName(name,method_00);
						}
						fVar5 = fVar5 * fVar4;
						fVar7 = fVar7 + fVar5;
						uVar13 = CONCAT44(fVar14 + UVar15.y * fVar5,(float)uVar13 + UVar15.x * fVar5);
						fVar12 = fVar12 + UVar15.z * fVar5;
					}
				}
				goto LAB_0286dcd0;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
			if ((0.0 < fVar7) || (0.0 < fVar11)) {
				if (this.body == null) goto LAB_0286df48;
				fVar5 = UnityEngine_Rigidbody.get_mass(this.body);
				if (fVar7 <= 0.0) {
					fVar4 = 0.0;
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar6._0_4_ = (pUVar2.zeroVector).x;
					uVar6._4_4_ = (pUVar2.zeroVector).y;
					fVar7 = (pUVar2.zeroVector).z;
				}
				else {
					fVar4 = fVar5 - fVar11;
					if (fVar5 - fVar11 <= 0.0) {
						fVar4 = 0.0;
					}
					uVar6 = CONCAT44((fVar14 / fVar7) * fVar4,((float)uVar13 / fVar7) * fVar4);
					fVar7 = (fVar12 / fVar7) * fVar4;
				}
				fVar11 = fVar11 + fVar4;
				if (0.0 < fVar11) {
					if (this.body == null) goto LAB_0286df48;
					value.z = (fVar10 + fVar7) / fVar11;
					value.y = (fVar8 + (float)((ulong)uVar6 >> 0x20)) / fVar11;
					value.x = (fVar9 + (float)uVar6) / fVar11;
					UnityEngine_Rigidbody.set_centerOfMass(this.body,value);
				}
			}
		}
		return;
	}

	public static float DensityByName(string name)
	{
		bool bVar1;
		System_String_o *this;
		float fVar2;

		if ((name != null) && (this = System_String.ToLowerInvariant(name), this != null)) {
			bVar1 = System_String.Contains(this,"stock");
			if (bVar1) {
				fVar2 = 0.3;
			}
			else {
				bVar1 = System_String.Contains(this,"grip");
				if (bVar1) {
					fVar2 = 0.35;
				}
				else {
					bVar1 = System_String.Contains(this,"handguard");
					fVar2 = 0.5;
					if ((!bVar1) && (bVar1 = System_String.Contains(this,"forend"), !bVar1)) {
						bVar1 = System_String.Contains(this,"lower");
						fVar2 = 0.7;
						if (!bVar1) {
							fVar2 = 1.0;
						}
					}
				}
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	private static bool Measure(Collider c, out Vector3 center, out float volume)
	{
		byte bVar1;
		byte bVar2;
		bool bVar3;
		UnityEngine_Transform_o *this;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *__this_00;
		long lVar4;
		uint uVar5;
		UnityEngine_Collider_c *pUVar6;
		long lVar7;
		float *pfVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Bounds_o UStack_78;

		if ((c == null) || (this = UnityEngine_Component.get_transform(c), this == null)) {
		LAB_0286e51c:
			ThrowNullReferenceException();
		}
		UVar14 = UnityEngine_Transform.get_lossyScale(this);
		fVar12 = UVar14.z;
		fVar13 = UVar14.y;
		fVar9 = UVar14.x;
		pUVar6 = c.klass;
		bVar1 = (pUVar6._2).naturalAligment;
		bVar2 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
		if ((bVar1 < bVar2) || ((pUVar6._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_BoxCollider_TypeInfo)) {
			bVar2 = (UnityEngine_SphereCollider_TypeInfo._2).naturalAligment;
			if ((bVar2 <= bVar1) && ((pUVar6._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_SphereCollider_TypeInfo)) {
				UVar14 = UnityEngine_SphereCollider.get_center(c);
				UVar14 = UnityEngine_Transform.TransformPoint(this,UVar14.x,UVar14.y,UVar14.z);
				center.x = UVar14.x;
				center.y = UVar14.y;
				center.z = UVar14.z;
				fVar10 = UnityEngine_SphereCollider.get_radius(c);
				lVar4 = func_0x02600adc(float___TypeInfo,3);
				if (lVar4 == 0) goto LAB_0286e51c;
				uVar5 = (uint)*(ulong *)(lVar4 + 0x18);
				if (uVar5 == 0) {
		LAB_0286e520:
					ThrowIndexOutOfRangeException();
				}
				fVar9 = ABS(fVar9);
				*(float *)(lVar4 + 0x20) = fVar9;
				if (uVar5 == 1) goto LAB_0286e520;
				fVar13 = ABS(fVar13);
				*(float *)(lVar4 + 0x24) = fVar13;
				if (uVar5 < 3) goto LAB_0286e520;
				*(float *)(lVar4 + 0x28) = ABS(fVar12);
				if (1 < (int)uVar5) {
					if (fVar13 <= fVar9) {
						fVar13 = fVar9;
					}
					fVar9 = fVar13;
					lVar7 = (*(ulong *)(lVar4 + 0x18) & 0xffffffff) - 2;
					if (lVar7 != 0) {
						pfVar8 = (float *)(lVar4 + 0x28);
						fVar13 = fVar9;
						do {
							fVar9 = *pfVar8;
							if (*pfVar8 <= fVar13) {
								fVar9 = fVar13;
							}
							lVar7 = lVar7 + -1;
							pfVar8 = pfVar8 + 1;
							fVar13 = fVar9;
						} while (lVar7 != 0);
					}
				}
				fVar10 = fVar10 * fVar9;
				bVar3 = true;
				fVar10 = fVar10 * fVar10 * fVar10 * 4.18879;
				goto LAB_0286e4f8;
			}
			bVar2 = (UnityEngine_CapsuleCollider_TypeInfo._2).naturalAligment;
			if ((bVar1 < bVar2) || ((pUVar6._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_CapsuleCollider_TypeInfo)) {
				bVar2 = (UnityEngine_MeshCollider_TypeInfo._2).naturalAligment;
				if ((bVar2 <= bVar1) && ((pUVar6._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_MeshCollider_TypeInfo)) {
					x =  UnityEngine_MeshCollider.get_sharedMesh(c);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						__this_00 = UnityEngine_MeshCollider.get_sharedMesh(c);
						if (__this_00 == null) goto LAB_0286e51c;
						UnityEngine_Mesh.get_bounds(&UStack_78,__this_00);
						UVar14 = UnityEngine_Transform.TransformPoint(this,UStack_78.m_Center.x,UStack_78.m_Center.y,UStack_78.m_Center.z);
						center.x = UVar14.x;
						center.y = UVar14.y;
						center.z = UVar14.z;
						UStack_78.m_Extents.z = UStack_78.m_Extents.z + UStack_78.m_Extents.z;
						fVar9 = fVar9 * (UStack_78.m_Extents.x + UStack_78.m_Extents.x) * (UStack_78.m_Extents.y + UStack_78.m_Extents.y);
						goto LAB_0286e388;
					}
				}
				bVar3 = false;
				fVar10 = 0.0;
				center.z = 0.0;
				center.x = 0.0;
				center.y = 0.0;
				goto LAB_0286e4f8;
			}
			UVar14 = UnityEngine_CapsuleCollider.get_center(c);
			UVar14 = UnityEngine_Transform.TransformPoint(this,UVar14.x,UVar14.y,UVar14.z);
			center.x = UVar14.x;
			center.y = UVar14.y;
			center.z = UVar14.z;
			fVar11 = UnityEngine_CapsuleCollider.get_radius(c);
			fVar10 = ABS(fVar9);
			if (ABS(fVar9) <= ABS(fVar12)) {
				fVar10 = ABS(fVar12);
			}
			fVar10 = fVar10 * fVar11;
			fVar12 = UnityEngine_CapsuleCollider.get_height(c);
			fVar11 = fVar10 + fVar10;
			fVar9 = ABS(fVar13) * fVar12;
			if (ABS(fVar13) * fVar12 <= fVar11) {
				fVar9 = fVar11;
			}
			fVar10 = fVar10 * fVar10 * fVar10 * 4.18879 + fVar10 * fVar10 * 3.1415927 * (fVar9 - fVar11);
		}
		else {
			UVar14 = UnityEngine_BoxCollider.get_center(c);
			UVar14 = UnityEngine_Transform.TransformPoint(this,UVar14.x,UVar14.y,UVar14.z);
			center.x = UVar14.x;
			center.y = UVar14.y;
			center.z = UVar14.z;
			UVar14 = UnityEngine_BoxCollider.get_size(c);
			UVar15 = UnityEngine_BoxCollider.get_size(c);
			UVar16 = UnityEngine_BoxCollider.get_size(c);
			UStack_78.m_Extents.z = UVar16.z;
			fVar9 = fVar9 * UVar14.x * UVar15.y;
		LAB_0286e388:
			fVar10 = ABS(fVar12 * UStack_78.m_Extents.z * fVar13 * fVar9);
		}
		bVar3 = true;
		LAB_0286e4f8:
		*volume = fVar10;
		return bVar3;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Collider__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Collider>__ctor__);
		this.colliders = __this_00;
		func_0x026009b8(&this.colliders,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

