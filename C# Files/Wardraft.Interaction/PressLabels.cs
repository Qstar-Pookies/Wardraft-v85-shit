// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
public static class PressLabels // TypeDefIndex: 685
{
	// Fields
	private static readonly List<Transform> buf; // 0x0

	// Methods

	public static int Adopt(Transform cap, float capRadius, float capFront)
	{
		int length;
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		uint uVar4;
		Il2CppObject *t;
		bool bVar5;
		UnityEngine_Transform_o *pUVar6;
		System_Collections_IEnumerator_o *pSVar7;
		VirtualInvokeData *pVVar8;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_object__o *pSVar9;
		long *plVar10;
		undefined8 *puVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar12;
		System_Collections_Generic_List_Transform__o *pSVar13;
		System_Collections_IEnumerator_c *pSVar14;
		System_Object_array *pSVar15;
		long lVar16;
		ulong uVar17;
		int *piVar18;
		int iVar19;
		UnityEngine_Vector3_o axis;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o face;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(cap,null);
		if (bVar5) {
			return 0;
		}
		if (cap != null) {
			pUVar6 = UnityEngine_Transform.get_parent(cap);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Equality(pUVar6,null);
			if (bVar5) {
				return 0;
			}
			axis = UnityEngine_Transform.get_forward(cap);
			UVar20 = UnityEngine_Transform.get_position(cap);
			if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_Interaction_PressLabels.buf;
			if (pSVar13 != null) {
				iVar19 = *(int *)(pSVar13 + 0x18);
				*(undefined4 *)(pSVar13 + 0x18) = 0;
				*(int *)(pSVar13 + 0x1c) = *(int *)(pSVar13 + 0x1c) + 1;
				if (0 < iVar19) {
					System_Array.Clear(*(System_Array_o **)(pSVar13 + 0x10),0,iVar19);
				}
				pUVar6 = UnityEngine_Transform.get_parent(cap);
				if (pUVar6 != null) {
					pSVar7 = UnityEngine_Transform.GetEnumerator(pUVar6);
					do {
						pSVar14 = pSVar7.klass;
						uVar2._0_1_ = (pSVar14._2).rank;
						uVar2._1_1_ = (pSVar14._2).minimumAlignment;
						uVar17 = (ulong)uVar2;
						if (uVar17 != 0) {
							piVar18 = &((pSVar14._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
									pVVar8 = pSVar14.vtable + *piVar18;
									goto LAB_028766f0;
								}
								uVar17 = uVar17 - 1;
								piVar18 = piVar18 + 4;
							} while (uVar17 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_028766f0:
						uVar17 = (*pVVar8.methodPtr)(pSVar7,pVVar8.method);
						if ((uVar17 & 1) == 0) {
							plVar10 = (long *)func_0x02600b70(pSVar7,System_IDisposable_TypeInfo);
							if (plVar10 == (long *)0x0) goto LAB_028768b0;
							lVar16 = *plVar10;
							uVar17 = (ulong)*(ushort *)(lVar16 + 0x12e);
							if (uVar17 == 0) goto LAB_02876888;
							piVar18 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
							goto LAB_02876870;
						}
						pSVar14 = pSVar7.klass;
						uVar3._0_1_ = (pSVar14._2).rank;
						uVar3._1_1_ = (pSVar14._2).minimumAlignment;
						uVar17 = (ulong)uVar3;
						if (uVar17 != 0) {
							piVar18 = &((pSVar14._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
									pVVar8 = pSVar14.vtable + (*piVar18 + 1);
									goto LAB_02876750;
								}
								uVar17 = uVar17 - 1;
								piVar18 = piVar18 + 4;
							} while (uVar17 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar7,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02876750:
						x = (*pVVar8.methodPtr)(pSVar7,pVVar8.method);
						if (x != null) {
							bVar1 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
							if (((x.klass._2).naturalAligment < bVar1) || ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Transform_TypeInfo)) {
								ThrowInvalidCastException(x);
							}
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(x,cap);
						if (bVar5) {
							if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar12 = Method_System_Collections_Generic_List<Transform>_Add__;
							pSVar9 =  Wardraft_Interaction_PressLabels.buf;
							pSVar15 = pSVar9._items;
							pSVar9._version = pSVar9._version + 1;
							uVar4 = pSVar9._size;
							if (uVar4 < (uint)pSVar15.Length) {
								pSVar9._size = uVar4 + 1;
								pSVar15[(int)uVar4] = x;
								func_0x026009b8(pSVar15.m_Items + (int)uVar4,x);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar9,x, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
							}
						}
					} while( true );
				}
			}
		}
		goto LAB_02876a00;
		while( true ) {
			uVar17 = uVar17 - 1;
			piVar18 = piVar18 + 4;
			if (uVar17 == 0) break;
		LAB_02876870:
			if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
				puVar11 = (undefined8 *)(lVar16 + (long)*piVar18 * 0x10 + 0x138);
				goto LAB_028768a4;
			}
		}
		LAB_02876888:
		puVar11 = (undefined8 *)func_0x025e35b8(plVar10,System_IDisposable_TypeInfo,0);
		LAB_028768a4:
		(*(code *)*puVar11)(plVar10,puVar11[1]);
		LAB_028768b0:
		if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar9 =  Wardraft_Interaction_PressLabels.buf;
		if (pSVar9 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,pSVar9,  Method_System_Collections_Generic_List<Transform>_GetEnumerator__);
			iVar19 = 0;
			SStack_b0._index = SStack_c8._index;
			SStack_b0._version = SStack_c8._version;
			SStack_b0._list = SStack_c8._list;
			SStack_b0._current = SStack_c8._current;
			while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Transform>_MoveNext__), t = SStack_b0._current, bVar5) {
				pMVar12 = extraout_x1_00;
				if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_01;
				}
				face.y = UVar20.y + axis.y * capFront;
				face.x = UVar20.x + axis.x * capFront;
				face.z = UVar20.z + axis.z * capFront;
				bVar5 = Wardraft_Interaction_PressLabels.IsFaceDecal(t,face,axis,capRadius,pMVar12);
				if (bVar5) {
					UnityEngine_Transform.SetParent(t,cap,true);
					iVar19 = iVar19 + 1;
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Transform>_Dispose__);
			if ((Wardraft_Interaction_PressLabels_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_Interaction_PressLabels.buf;
			if (pSVar13 != null) {
				length = *(int *)(pSVar13 + 0x18);
				*(undefined4 *)(pSVar13 + 0x18) = 0;
				*(int *)(pSVar13 + 0x1c) = *(int *)(pSVar13 + 0x1c) + 1;
				if (0 < length) {
					System_Array.Clear(*(System_Array_o **)(pSVar13 + 0x10),0,length);
					return iVar19;
				}
				return iVar19;
			}
		}
		LAB_02876a00:
		ThrowNullReferenceException();
	}

	private static bool IsFaceDecal(Transform t, Vector3 face, Vector3 axis, float r)
	{
		byte bVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		Il2CppObject *pIVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Mesh_o *this;
		UnityEngine_Transform_o *__this_00;
		float fVar5;
		uint uVar6;
		ulong uVar7;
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
		UnityEngine_Bounds_o UStack_98;
		float fStack_34;

		fVar10 = axis.z;
		fVar9 = axis.y;
		fVar8 = axis.x;
		if (t == null) goto LAB_02877150;
		pUVar3 =  UnityEngine_Component.GetComponentInChildren<object>(t,true,  Method_UnityEngine_Component_GetComponentInChildren<Collider>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar2) {
			pIVar4 = UnityEngine_Component.GetComponentInChildren<object>(t,true,  Method_UnityEngine_Component_GetComponentInChildren<MonoBehaviour>__);
			if (pIVar4 != null) {
				bVar1 = (TMPro_TMP_Text_TypeInfo._2).naturalAligment;
				if ((pIVar4.klass._2).naturalAligment < bVar1) {
					return false;
				}
				if ((pIVar4.klass._2).typeHierarchy[(ulong)bVar1 - 1] != TMPro_TMP_Text_TypeInfo) {
					return false;
				}
			}
			pUVar3 =  UnityEngine_Component.GetComponentInChildren<object>(t,true,  Method_UnityEngine_Component_GetComponentInChildren<Renderer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar2) {
				if (pUVar3 == null) goto LAB_02877150;
				UnityEngine_Renderer.get_bounds(&UStack_98,pUVar3);
				fVar15 = UStack_98.m_Extents.z;
				fVar5 = UStack_98.m_Extents.y;
				fVar16 = UStack_98.m_Extents.x;
				fVar11 = UStack_98.m_Center.x - face.x;
				fVar13 = UStack_98.m_Center.y - face.y;
				fVar14 = UStack_98.m_Center.z - face.z;
				fVar12 = fVar10 * fVar14 + fVar8 * fVar11 + fVar9 * fVar13;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (0.02 < fVar12) {
					return false;
				}
				if (fVar12 < -0.006) {
					return false;
				}
				fVar11 = fVar11 - fVar8 * fVar12;
				fVar13 = fVar13 - fVar9 * fVar12;
				fVar14 = fVar14 - fVar10 * fVar12;
				if (r * 0.8 < SQRT(fVar14 * fVar14 + fVar11 * fVar11 + fVar13 * fVar13)) {
					return false;
				}
				bVar1 = (UnityEngine_SkinnedMeshRenderer_TypeInfo._2).naturalAligment;
				if ((bVar1 <= (pUVar3.klass._2).naturalAligment) && ((pUVar3.klass._2).typeHierarchy[(ulong)bVar1 - 1] == UnityEngine_SkinnedMeshRenderer_TypeInfo)) {
					return false;
				}
				x =  UnityEngine_Component.GetComponent<object>(pUVar3, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if (x == null) {
		LAB_02877150:
						ThrowNullReferenceException();
					}
					x_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x_00,null);
					if (!bVar2) {
						this = UnityEngine_MeshFilter.get_sharedMesh(x);
						if (this != null) {
							UnityEngine_Mesh.get_bounds(&UStack_98,this);
							__this_00 = UnityEngine_Component.get_transform(pUVar3);
							if (__this_00 != null) {
								uVar6 = 0;
								fVar16 = 0.0;
								fVar5 = 3.4028235e+38;
								fStack_34 = -3.4028235e+38;
								do {
									uVar7 = CONCAT44(uVar6,uVar6) & 0x200000001;
									fVar15 = -UStack_98.m_Extents.z;
									if ((uVar6 & 4) != 0) {
										fVar15 = UStack_98.m_Extents.z;
									}
									uVar7 = CONCAT44(UStack_98.m_Extents.y,UStack_98.m_Extents.x) ^ (CONCAT44(UStack_98.m_Extents.y,UStack_98.m_Extents.x) ^ CONCAT44(-UStack_98.m_Extents.y,-UStack_98.m_Extents.x)) & CONCAT44(-(uint)((int)(uVar7 >> 0x20) == 0),-(uint)((int)uVar7 == 0));
									UVar17 = UnityEngine_Transform.TransformPoint(__this_00,UStack_98.m_Center.x + (float)uVar7, UStack_98.m_Center.y + (float)(uVar7 >> 0x20), UStack_98.m_Center.z + fVar15);
									fVar15 = UVar17.x - face.x;
									fVar11 = UVar17.y - face.y;
									fVar13 = UVar17.z - face.z;
									fVar14 = fVar10 * fVar13 + fVar8 * fVar15 + fVar9 * fVar11;
									if (fVar14 <= fVar5) {
										fVar5 = fVar14;
									}
									if (fStack_34 <= fVar14) {
										fStack_34 = fVar14;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar6 = uVar6 + 1;
									fVar15 = fVar15 - fVar8 * fVar14;
									fVar11 = fVar11 - fVar9 * fVar14;
									fVar13 = fVar13 - fVar10 * fVar14;
									fVar15 = SQRT(fVar13 * fVar13 + fVar15 * fVar15 + fVar11 * fVar11);
									if (fVar16 <= fVar15) {
										fVar16 = fVar15;
									}
								} while (uVar6 != 8);
								if (0.004 <= fStack_34 - fVar5) {
									return false;
								}
								if (!NAN(fVar16) && !NAN(r * 1.6)) {
									return fVar16 < r * 1.6;
								}
								return false;
							}
						}
						goto LAB_02877150;
					}
				}
				pUVar3 =  UnityEngine_Component.GetComponent<object>(pUVar3,  Method_UnityEngine_Component_GetComponent<TMP_Text>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar2) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					return SQRT(fVar16 * fVar16 + fVar5 * fVar5 + fVar15 * fVar15) < r * 2.5;
				}
			}
		}
		return false;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *this;
		Wardraft_Interaction_PressLabels_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Transform>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,0x10, Method_System_Collections_Generic_List<Transform>__ctor__);
		Wardraft_Interaction_PressLabels.buf = this;
		pWVar4 = Wardraft_Interaction_PressLabels_TypeInfo.static_fields;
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

