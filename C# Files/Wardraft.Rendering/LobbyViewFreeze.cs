// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Rendering
public static class LobbyViewFreeze // TypeDefIndex: 198
{
	// Fields
	private static readonly List<LODGroup> pinned; // 0x0
	[CompilerGenerated]
	private static bool <IsFrozen>k__BackingField; // 0x8

	// Properties
	public static bool IsFrozen { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_IsFrozen()
	{
		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_IsFrozen(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo,method);
		}
		Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField = value;
		return;
	}

	public static void Freeze(Camera cam)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		System_Object_array *pSVar5;
		UnityEngine_LOD_array *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		int iVar7;
		System_Collections_Generic_List_LODGroup__o *pSVar8;
		ulong uVar9;
		UnityEngine_LODGroup_array *pUVar10;
		int iVar11;
		UnityEngine_LOD_array *pUVar12;
		Wardraft_Maps_MapDefinition_o *x;
		UnityEngine_Object_o *x_00;
		ulong uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;

		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField == false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Equality(cam,null);
			if (!bVar3) {
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField = true;
				if ((Wardraft_Maps_TreeLodSwitcher_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Maps_TreeLodSwitcher.set_Frozen(true);
				Wardraft_Rendering_FarDetailCuller.set_Frozen(true,method_00);
				pSVar8 = Wardraft_Rendering_LobbyViewFreeze.pinned;
				if (pSVar8 != null) {
					iVar7 = pSVar8._size;
					pSVar8._size = 0;
					pSVar8._version = pSVar8._version + 1;
					if (0 < iVar7) {
						System_Array.Clear(pSVar8._items,0,iVar7);
					}
					x = Wardraft_Maps_MapState._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (bVar3) {
						return;
					}
					if ((cam != null) && (pUVar4 = UnityEngine_Component.get_transform(cam), pUVar4 != null)) {
						UVar21 = UnityEngine_Transform.get_position(pUVar4);
						fVar14 = UnityEngine_Camera.get_fieldOfView(cam);
						fVar14 = (float)func_0x05699b60(fVar14 * 0.5 * 0.017453292);
						fVar15 = UnityEngine_QualitySettings.get_lodBias();
						if ((x != null) && (pSVar5 = UnityEngine_Component.GetComponentsInChildren<object>(x,  Method_UnityEngine_Component_GetComponentsInChildren<LODGroup>__), pSVar5 != null)) {
							if ((int)pSVar5.Length < 1) {
								return;
							}
							uVar13 = 0;
							uVar9 = pSVar5.Length & 0xffffffff;
							do {
								x_00 = pSVar5[uVar13];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(x_00,null);
								if (!bVar3) {
									if (x_00 == null) break;
									bVar3 = UnityEngine_LODGroup.get_enabled(x_00);
									if (bVar3) {
										pUVar6 = UnityEngine_LODGroup.GetLODs(x_00);
										if (pUVar6 == null) break;
										if (*(long *)(pUVar6 + 0x18) != 0) {
											pUVar4 = UnityEngine_Component.get_transform(x_00);
											if (pUVar4 == null) break;
											UVar22 = UnityEngine_Transform.get_lossyScale(pUVar4);
											fVar16 = UnityEngine_LODGroup.get_size(x_00);
											fVar17 = ABS(UVar22.y);
											if (ABS(UVar22.y) <= ABS(UVar22.z)) {
												fVar17 = ABS(UVar22.z);
											}
											fVar20 = ABS(UVar22.x);
											if (ABS(UVar22.x) <= fVar17) {
												fVar20 = fVar17;
											}
											pUVar4 = UnityEngine_Component.get_transform(x_00);
											UVar22 = UnityEngine_LODGroup.get_localReferencePoint(x_00);
											if (pUVar4 == null) break;
											UVar22 = UnityEngine_Transform.TransformPoint(pUVar4,UVar22.x,UVar22.y,UVar22.z);
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar11 = (int)*(ulong *)(pUVar6 + 0x18);
											iVar7 = iVar11 + -1;
											if (0 < iVar11) {
												fVar19 = UVar21.z - UVar22.z;
												fVar17 = UVar21.x - UVar22.x;
												fVar18 = UVar21.y - UVar22.y;
												fVar17 = SQRT(fVar19 * fVar19 + fVar17 * fVar17 + fVar18 * fVar18);
												if (fVar17 <= 0.01) {
													fVar17 = 0.01;
												}
												uVar9 = 0;
												pUVar12 = pUVar6 + 0x20;
												do {
													if (*(float *)pUVar12 <= fVar15 * (1.0 / (fVar14 + fVar14)) * ((fVar16 * fVar20) / fVar17)) {
														iVar7 = (int)uVar9;
														break;
													}
													uVar9 = uVar9 + 1;
													pUVar12 = pUVar12 + 0x10;
												} while ((*(ulong *)(pUVar6 + 0x18) & 0xffffffff) != uVar9);
											}
											UnityEngine_LODGroup.ForceLOD(x_00,iVar7);
											if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pMVar2 = Method_System_Collections_Generic_List<LODGroup>_Add__;
											pSVar8 = Wardraft_Rendering_LobbyViewFreeze.pinned;
											if (pSVar8 == null) break;
											pUVar10 = pSVar8._items;
											pSVar8._version = pSVar8._version + 1;
											if (pUVar10 == null) break;
											uVar1 = pSVar8._size;
											if (uVar1 < (uint)pUVar10.Length) {
												pSVar8._size = uVar1 + 1;
												pUVar10[(int)uVar1] = x_00;
												func_0x026009b8(pUVar10.m_Items + (int)uVar1,x_00);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(pSVar8, x_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
								}
								uVar1 = (uint)pSVar5.Length;
								uVar9 = (ulong)uVar1;
								uVar13 = uVar13 + 1;
								if ((long)(int)uVar1 <= (long)uVar13) {
									return;
								}
							} while( true );
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void Unfreeze()
	{
		int length;
		Il2CppObject *x;
		bool bVar1;
		System_Collections_Generic_List_LODGroup__o *pSVar2;
		MethodInfo *method_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField == false) {
			return;
		}
		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Rendering_LobbyViewFreeze.pinned;
		Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField = false;
		if (pSVar2 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,pSVar2,  Method_System_Collections_Generic_List<LODGroup>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<LODGroup>_MoveNext__), x = SStack_60._current, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					UnityEngine_LODGroup.ForceLOD(x,-1);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<LODGroup>_Dispose__);
			if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Rendering_LobbyViewFreeze.pinned;
			if (pSVar2 != null) {
				length = pSVar2._size;
				pSVar2._size = 0;
				pSVar2._version = pSVar2._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar2._items,0,length);
				}
				if ((Wardraft_Maps_TreeLodSwitcher_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Maps_TreeLodSwitcher.set_Frozen(false);
				Wardraft_Rendering_FarDetailCuller.set_Frozen(false,method_00);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_LODGroup__o *this;
		Wardraft_Rendering_LobbyViewFreeze_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<LODGroup>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<LODGroup>__ctor__);
		Wardraft_Rendering_LobbyViewFreeze.pinned = this;
		pWVar4 = Wardraft_Rendering_LobbyViewFreeze_TypeInfo.static_fields;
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

