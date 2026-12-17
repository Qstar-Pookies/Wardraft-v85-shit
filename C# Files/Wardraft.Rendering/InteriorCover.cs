// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Rendering
public sealed class InteriorCover // TypeDefIndex: 197
{
	// Fields
	public const float PlaneSlack = 0.4;
	public const float RectMargin = 0.35;
	private readonly List<Vector3[]> setPos; // 0x10
	private readonly List<Vector3[]> setFwd; // 0x18
	private readonly List<Vector3[]> setCorners; // 0x20

	// Properties
	public int SetCount { get; }

	// Methods

	public int get_SetCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.setPos != null) {
			return this.setPos._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public int[] Build(Transform map, IList<Renderer> renderers)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		UnityEngine_Vector3_o world;
		Il2CppObject *room;
		bool bVar4;
		undefined4 uVar5;
		int iVar6;
		VirtualInvokeData *pVVar7;
		System_Int32_array *pSVar8;
		System_Object_array *pSVar9;
		System_Object_array *pSVar10;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		System_Collections_Generic_List_object__c *__this_01;
		System_Collections_Generic_Dictionary_object__int__o *__this_02;
		System_Collections_Generic_List_Vector3__o *__this_03;
		System_Collections_Generic_List_Vector3__o *__this_04;
		System_Collections_Generic_List_Vector3__o *__this_05;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_List_object__o *__this_06;
		MethodInfo *pMVar12;
		uint uVar13;
		System_Collections_Generic_IList_Renderer__c *pSVar14;
		System_Object_array *pSVar15;
		UnityEngine_Vector3_array *pUVar16;
		UnityEngine_Vector3_array_array *pUVar17;
		ulong uVar18;
		ulong uVar19;
		int *piVar20;
		uint uVar21;
		System_Collections_Generic_List_Vector3____o *pSVar22;
		Il2CppObject *pIVar23;
		UnityEngine_Component_o *__this_07;
		Il2CppObject *pIVar24;
		byte bVar25;
		byte bVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Vector3_o UVar39;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o world_00;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_120;
		int iStack_f4;
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_d0;
		System_Collections_Generic_List_object__c *pSStack_a8;

		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		pSStack_a8 = 0x0;
		SStack_f0._list = 0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		SStack_f0._current = 0x0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		iStack_f4 = 0;
		if (renderers != null) {
			pSVar14 = renderers.klass;
			uVar1._0_1_ = (pSVar14._2).rank;
			uVar1._1_1_ = (pSVar14._2).minimumAlignment;
			uVar18 = (ulong)uVar1;
			if (uVar18 != 0) {
				piVar20 = &((pSVar14._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == System_Collections_Generic_ICollection<Renderer>_TypeInfo) {
						pVVar7 = pSVar14.vtable + *piVar20;
						goto LAB_02a9aac4;
					}
					uVar18 = uVar18 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar18 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(renderers,System_Collections_Generic_ICollection<Renderer>_TypeInfo,0);
		LAB_02a9aac4:
			uVar5 = (*pVVar7.methodPtr)(renderers,pVVar7.method);
			pSVar8 = func_0x02600adc(int___TypeInfo,uVar5);
			if (pSVar8 != null) {
				uVar13 = (uint)pSVar8.Length;
				if (0 < (long)((ulong)uVar13 << 0x20)) {
					uVar18 = 0;
					do {
						if (uVar13 <= uVar18) goto LAB_02a9b780;
						pSVar8[uVar18] = -1;
						uVar18 = uVar18 + 1;
					} while ((long)(int)uVar13 != uVar18);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(map,null);
				if (bVar4) {
					return pSVar8;
				}
				if (map != null) {
					pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(map,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapRoom>__);
					__this_01 =  Method_UnityEngine_Component_GetComponentsInChildren<MapOpening>__;
					pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(map,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapOpening>__);
					__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_List<MapRoom>>_TypeInfo);
					System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_List<MapRoom>>__ctor__);
					if (pSVar9 != null) {
						uVar13 = (uint)pSVar9.Length;
						if (0 < (int)uVar13) {
							uVar21 = 0;
							do {
								if (uVar13 <= uVar21) goto LAB_02a9b780;
								pIVar23 = pSVar9[(int)uVar21];
								if (pIVar23 == null) goto LAB_02a9b77c;
								bVar4 = System_String.IsNullOrEmpty(pIVar23[2].monitor);
								if (!bVar4) {
									if (__this_00 == null) goto LAB_02a9b77c;
									__this_01 = &stack0xffffffffffffff58;
									bVar4 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00,pIVar23[2].monitor,(Il2CppObject **)__this_01,  Method_System_Collections_Generic_Dictionary<string,_List<MapRoom>>_TryGetValue__);
									if (!bVar4) {
										pIVar24 = pIVar23[2].monitor;
										__this_01 =  func_0x02600c80(System_Collections_Generic_List<MapRoom>_TypeInfo);
										System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<MapRoom>__ctor__);
										pSStack_a8 = __this_01;
										System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_00,pIVar24,__this_01,  Method_System_Collections_Generic_Dictionary<string,_List<MapRoom>>_set_Item__);
									}
									pMVar12 = Method_System_Collections_Generic_List<MapRoom>_Add__;
									if (pSStack_a8 == null) goto LAB_02a9b77c;
									pSVar15 = (pSStack_a8._1).name;
									*(int *)((long)&(pSStack_a8._1).namespaze + 4) = *(int *)((long)&(pSStack_a8._1).namespaze + 4) + 1;
									if (pSVar15 == null) goto LAB_02a9b77c;
									uVar13 = *(uint *)&(pSStack_a8._1).namespaze;
									if (uVar13 < (uint)pSVar15.Length) {
										*(uint *)&(pSStack_a8._1).namespaze = uVar13 + 1;
										pSVar15[(int)uVar13] = pIVar23;
										func_0x026009b8(pSVar15.m_Items + (int)uVar13,pIVar23);
									}
									else {
										__this_01 = *(System_Collections_Generic_List_object__c **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<object>.AddWithResize(pSStack_a8,pIVar23, __this_01);
									}
								}
								uVar13 = (uint)pSVar9.Length;
								uVar21 = uVar21 + 1;
							} while ((int)uVar21 < (int)uVar13);
						}
						__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_int>_TypeInfo);
						System_Collections_Generic_Dictionary<object,_int>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
						if (__this_00 != null) {
							System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_120,__this_00,  Method_System_Collections_Generic_Dictionary<string,_List<MapRoom>>_GetEnumerator__);
							SStack_d0._index = SStack_120._index;
							SStack_d0._version = SStack_120._version;
							SStack_d0._dictionary = SStack_120._dictionary;
							SStack_d0._current.value = SStack_120._current.value;
							SStack_d0._current.key = SStack_120._current.key;
							SStack_d0._getEnumeratorRetType = SStack_120._getEnumeratorRetType;
							SStack_d0._36_4_ = SStack_120._36_4_;
							while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_List<MapRoom>>_MoveNext__), pIVar24 = SStack_d0._current.value, pIVar23 = SStack_d0._current.key, bVar4) {
								__this_03 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
								System_Collections_Generic_List<Vector3>.ctor(__this_03,  Method_System_Collections_Generic_List<Vector3>__ctor__);
								__this_04 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
								System_Collections_Generic_List<Vector3>.ctor(__this_04,  Method_System_Collections_Generic_List<Vector3>__ctor__);
								__this_05 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
								System_Collections_Generic_List<Vector3>.ctor(__this_05,  Method_System_Collections_Generic_List<Vector3>__ctor__);
								uVar13 = (uint)pSVar10.Length;
								if (0 < (int)uVar13) {
									uVar21 = 0;
									do {
										__this_07 = pSVar10[(int)uVar21];
										pUVar11 = UnityEngine_Component.get_transform(__this_07);
										UVar39 = UnityEngine_Transform.get_position(pUVar11);
										fVar32 = UVar39.z;
										fVar34 = UVar39.y;
										fVar33 = UVar39.x;
										pUVar11 = UnityEngine_Component.get_transform(__this_07);
										UVar40 = UnityEngine_Transform.get_forward(pUVar11);
										System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, pIVar24,  Method_System_Collections_Generic_List<MapRoom>_GetEnumerator__);
										SStack_f0._version = SStack_120._index;
										SStack_f0._index = SStack_120._version;
										bVar25 = 0;
										SStack_f0._list = SStack_120._dictionary;
										SStack_f0._current = SStack_120._current.key;
										bVar26 = 1;
										while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<MapRoom>_MoveNext__), room = SStack_f0._current, bVar4) {
											bVar4 = Wardraft_Rendering_InteriorCover.Inside(map,SStack_f0._current,UVar39,0.8, __this_01);
											bVar25 = bVar25 | bVar4;
											world_00.y = fVar34 + UVar40.y;
											world_00.x = fVar33 + UVar40.x;
											world_00.z = fVar32 + UVar40.z;
											bVar4 = Wardraft_Rendering_InteriorCover.Inside(map,room,world_00,0.0, __this_01);
											bVar26 = bVar26 & !bVar4;
										}
										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<MapRoom>_Dispose__);
										pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
										if ((bVar26 & bVar25) != 0) {
											pUVar16 = __this_03._items;
											__this_03._version = __this_03._version + 1;
											uVar13 = __this_03._size;
											if (uVar13 < (uint)pUVar16.Length) {
												__this_03._size = uVar13 + 1;
												pUVar16[(int)uVar13].x = fVar33;
												pUVar16[(int)uVar13].y = fVar34;
												pUVar16[(int)uVar13].z = fVar32;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_03,UVar39, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											}
											pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar16 = __this_04._items;
											__this_04._version = __this_04._version + 1;
											uVar13 = __this_04._size;
											if (uVar13 < (uint)pUVar16.Length) {
												__this_04._size = uVar13 + 1;
												pUVar16[(int)uVar13].x = UVar40.x;
												pUVar16[(int)uVar13].y = UVar40.y;
												pUVar16[(int)uVar13].z = UVar40.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_04,UVar40, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											}
											fVar37 = *(float *)((long)&__this_07[1].monitor + 4);
											fVar27 = *(float *)&__this_07[1].m_CachedPtr;
											pUVar11 = UnityEngine_Component.get_transform(__this_07);
											UVar39 = UnityEngine_Transform.get_right(pUVar11);
											UVar40 = UnityEngine_Transform.get_up(pUVar11);
											pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar16 = __this_05._items;
											__this_05._version = __this_05._version + 1;
											uVar13 = __this_05._size;
											fVar28 = fVar37 * 0.5 + 0.35;
											fVar30 = fVar27 * 0.5 + 0.35;
											fVar38 = fVar28 * UVar39.x;
											fVar35 = fVar28 * UVar39.y;
											fVar28 = fVar28 * UVar39.z;
											fVar27 = fVar30 * UVar40.x;
											fVar36 = fVar30 * UVar40.y;
											fVar30 = fVar30 * UVar40.z;
											fVar37 = fVar33 - fVar38;
											fVar31 = fVar34 - fVar35;
											fVar29 = fVar32 - fVar28;
											UVar39.x = fVar37 - fVar27;
											UVar39.y = fVar31 - fVar36;
											UVar39.z = fVar29 - fVar30;
											if (uVar13 < (uint)pUVar16.Length) {
												__this_05._size = uVar13 + 1;
												pUVar16[(int)uVar13].x = UVar39.x;
												pUVar16[(int)uVar13].y = UVar39.y;
												pUVar16[(int)uVar13].z = UVar39.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,UVar39, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											}
											pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar16 = __this_05._items;
											__this_05._version = __this_05._version + 1;
											fVar34 = fVar34 + fVar35;
											uVar13 = __this_05._size;
											fVar32 = fVar32 + fVar28;
											fVar33 = fVar33 + fVar38;
											UVar40.y = fVar34 - fVar36;
											UVar40.x = fVar33 - fVar27;
											UVar40.z = fVar32 - fVar30;
											if (uVar13 < (uint)pUVar16.Length) {
												__this_05._size = uVar13 + 1;
												pUVar16[(int)uVar13].x = UVar40.x;
												pUVar16[(int)uVar13].y = UVar40.y;
												pUVar16[(int)uVar13].z = UVar40.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,UVar40, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											}
											pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar16 = __this_05._items;
											__this_05._version = __this_05._version + 1;
											uVar13 = __this_05._size;
											item.x = fVar33 + fVar27;
											item.y = fVar34 + fVar36;
											item.z = fVar32 + fVar30;
											if (uVar13 < (uint)pUVar16.Length) {
												__this_05._size = uVar13 + 1;
												pUVar16[(int)uVar13].x = item.x;
												pUVar16[(int)uVar13].y = item.y;
												pUVar16[(int)uVar13].z = item.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											}
											pMVar12 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar16 = __this_05._items;
											__this_05._version = __this_05._version + 1;
											uVar13 = __this_05._size;
											item_00.x = fVar37 + fVar27;
											item_00.y = fVar31 + fVar36;
											item_00.z = fVar29 + fVar30;
											if (uVar13 < (uint)pUVar16.Length) {
												__this_05._size = uVar13 + 1;
												pUVar16[(int)uVar13].x = item_00.x;
												pUVar16[(int)uVar13].y = item_00.y;
												pUVar16[(int)uVar13].z = item_00.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,item_00, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70));
											}
										}
										uVar13 = (uint)pSVar10.Length;
										uVar21 = uVar21 + 1;
									} while ((int)uVar21 < (int)uVar13);
								}
								if (__this_03._size != 0) {
									uVar13 = this.setPos._size;
									__this_01 = (ulong)uVar13;
									System_Collections_Generic_Dictionary<object,_int>.set_Item(__this_02,pIVar23,uVar13,  Method_System_Collections_Generic_Dictionary<string,_int>_set_Item__);
									pSVar22 = this.setPos;
									pUVar16 = System_Collections_Generic_List<Vector3>.ToArray(__this_03,  Method_System_Collections_Generic_List<Vector3>_ToArray__);
									pMVar12 = Method_System_Collections_Generic_List<Vector3[]>_Add__;
									pUVar17 = pSVar22._items;
									pSVar22._version = pSVar22._version + 1;
									uVar13 = pSVar22._size;
									if (uVar13 < (uint)pUVar17.Length) {
										pSVar22._size = uVar13 + 1;
										pUVar17[(int)uVar13] = pUVar16;
										func_0x026009b8();
									}
									else {
										__this_01 = *(System_Collections_Generic_List_object__c **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<object>.AddWithResize(pSVar22,&pUVar16.obj, __this_01);
									}
									pSVar22 = this.setFwd;
									pUVar16 = System_Collections_Generic_List<Vector3>.ToArray(__this_04,  Method_System_Collections_Generic_List<Vector3>_ToArray__);
									pMVar12 = Method_System_Collections_Generic_List<Vector3[]>_Add__;
									pUVar17 = pSVar22._items;
									pSVar22._version = pSVar22._version + 1;
									uVar13 = pSVar22._size;
									if (uVar13 < (uint)pUVar17.Length) {
										pSVar22._size = uVar13 + 1;
										pUVar17[(int)uVar13] = pUVar16;
										func_0x026009b8();
									}
									else {
										__this_01 = *(System_Collections_Generic_List_object__c **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<object>.AddWithResize(pSVar22,&pUVar16.obj, __this_01);
									}
									pSVar22 = this.setCorners;
									pUVar16 = System_Collections_Generic_List<Vector3>.ToArray(__this_05,  Method_System_Collections_Generic_List<Vector3>_ToArray__);
									pMVar12 = Method_System_Collections_Generic_List<Vector3[]>_Add__;
									pUVar17 = pSVar22._items;
									pSVar22._version = pSVar22._version + 1;
									uVar13 = pSVar22._size;
									if (uVar13 < (uint)pUVar17.Length) {
										pSVar22._size = uVar13 + 1;
										pUVar17[(int)uVar13] = pUVar16;
										func_0x026009b8();
									}
									else {
										__this_01 = *(System_Collections_Generic_List_object__c **) (*(long *)(*(long *)(pMVar12 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<object>.AddWithResize(pSVar22,&pUVar16.obj, __this_01);
									}
								}
							}
							System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_List<MapRoom>>_Dispose__);
							uVar18 = 0;
							do {
								pSVar14 = renderers.klass;
								uVar2._0_1_ = (pSVar14._2).rank;
								uVar2._1_1_ = (pSVar14._2).minimumAlignment;
								uVar19 = (ulong)uVar2;
								if (uVar19 != 0) {
									piVar20 = &((pSVar14._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == System_Collections_Generic_ICollection<Renderer>_TypeInfo) {
											pVVar7 = pSVar14.vtable + *piVar20;
											goto LAB_02a9b4d4;
										}
										uVar19 = uVar19 - 1;
										piVar20 = piVar20 + 4;
									} while (uVar19 != 0);
								}
								pVVar7 = (VirtualInvokeData *) func_0x025e35b8(renderers, System_Collections_Generic_ICollection<Renderer>_TypeInfo,0);
		LAB_02a9b4d4:
								iVar6 = (*pVVar7.methodPtr)(renderers,pVVar7.method);
								if ((long)iVar6 <= (long)uVar18) {
									return pSVar8;
								}
								pSVar14 = renderers.klass;
								uVar3._0_1_ = (pSVar14._2).rank;
								uVar3._1_1_ = (pSVar14._2).minimumAlignment;
								uVar19 = (ulong)uVar3;
								if (uVar19 != 0) {
									piVar20 = &((pSVar14._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar20 + -2)).interfaceType == System_Collections_Generic_IList<Renderer>_TypeInfo) {
											pVVar7 = pSVar14.vtable + *piVar20;
											goto LAB_02a9b540;
										}
										uVar19 = uVar19 - 1;
										piVar20 = piVar20 + 4;
									} while (uVar19 != 0);
								}
								pVVar7 = (VirtualInvokeData *) func_0x025e35b8(renderers,System_Collections_Generic_IList<Renderer>_TypeInfo,0);
		LAB_02a9b540:
								x =  (*pVVar7.methodPtr)(renderers,uVar18 & 0xffffffff,pVVar7.method);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar4 = UnityEngine_Object.op_Equality(x,null);
								if (!bVar4) {
									if (x == null) break;
									x_00 =  UnityEngine_Component.GetComponentInParent<object>(x,  Method_UnityEngine_Component_GetComponentInParent<MapRoom>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar4 = UnityEngine_Object.op_Equality(x_00,null);
									if (!bVar4) {
										if (x_00 == null) break;
										bVar4 = System_String.IsNullOrEmpty(x_00[1].m_CachedPtr);
										if (!bVar4) {
											pMVar12 = Method_System_Collections_Generic_Dictionary<string,_List<MapRoom>>_get_Item__;
											__this_06 =  System_Collections_Generic_Dictionary<object,_object>.get_Item(__this_00,x_00[1].m_CachedPtr,  Method_System_Collections_Generic_Dictionary<string,_List<MapRoom>>_get_Item__);
											if (__this_06 == null) break;
											System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, __this_06,  Method_System_Collections_Generic_List<MapRoom>_GetEnumerator__);
											SStack_f0._version = SStack_120._index;
											SStack_f0._index = SStack_120._version;
											SStack_f0._list = SStack_120._dictionary;
											SStack_f0._current = SStack_120._current.key;
											do {
												bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<MapRoom>_MoveNext__);
												pIVar23 = SStack_f0._current;
												if (!bVar4) {
													System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<MapRoom>_Dispose__);
													goto LAB_02a9b6b8;
												}
												UnityEngine_Renderer.get_bounds(&SStack_120,x);
												world.z = (float)SStack_120._version;
												world._0_8_ = SStack_120._dictionary;
												bVar4 = Wardraft_Rendering_InteriorCover.Inside(map,pIVar23,world,0.05,pMVar12);
											} while (!bVar4);
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<MapRoom>_Dispose__);
											if (__this_02 == null) break;
											bVar4 = System_Collections_Generic_Dictionary<object,_int>.TryGetValue(__this_02,x_00[1].m_CachedPtr,&iStack_f4,  Method_System_Collections_Generic_Dictionary<string,_int>_TryGetValue__);
											if (bVar4) {
												if ((uint)pSVar8.Length <= uVar18) {
		LAB_02a9b780:
													ThrowIndexOutOfRangeException();
												}
												pSVar8[uVar18] = iStack_f4;
											}
										}
									}
								}
		LAB_02a9b6b8:
								uVar18 = uVar18 + 1;
							} while( true );
						}
					}
				}
			}
		}
		LAB_02a9b77c:
		ThrowNullReferenceException();
	}

	private static bool Inside(Transform map, MapRoom room, Vector3 world, float margin)
	{
		bool bVar1;
		UnityEngine_Vector3_o UVar2;

		if (map != null) {
			UVar2 = UnityEngine_Transform.InverseTransformPoint(map,world);
			if (room != null) {
				if ((((UVar2.x < (room.min).x - margin) || ((room.max).x + margin < UVar2.x)) || (UVar2.z < (room.min).y - margin)) || (((room.max).y + margin < UVar2.z || (UVar2.y < (room.floorY - margin) + -0.5)))) {
					bVar1 = false;
				}
				else {
					bVar1 = UVar2.y <= room.floorY + room.height + margin + 0.5;
				}
				return bVar1;
			}
		}
		ThrowNullReferenceException();
	}

	public bool Hidden(int set, Bounds b, Vector3 cam)
	{
		ulong uVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o e;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o e_00;
		bool bVar5;
		bool bVar6;
		System_Collections_Generic_List_Vector3____o *__this_00;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		Il2CppObject *pIVar9;
		ulong uVar10;
		float *pfVar11;
		float *pfVar12;
		int iVar13;
		int iVar14;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o n;
		UnityEngine_Vector3_o n_00;
		UnityEngine_Vector3_o p0;
		Il2CppObject *method_00;

		fVar19 = cam.z;
		fVar18 = cam.y;
		fVar16 = cam.x;
		if (set < 0) {
			return false;
		}
		__this_00 = this.setPos;
		if (__this_00 != null) {
			if (__this_00._size <= set) {
				return false;
			}
			pIVar7 = System_Collections_Generic_List<object>.get_Item(__this_00,set,  Method_System_Collections_Generic_List<Vector3[]>_get_Item__);
			if (this.setFwd != null) {
				pIVar8 = System_Collections_Generic_List<object>.get_Item(this.setFwd,set,  Method_System_Collections_Generic_List<Vector3[]>_get_Item__);
				if ((this.setCorners != null) && (pIVar9 = System_Collections_Generic_List<object>.get_Item(this.setCorners,set,  Method_System_Collections_Generic_List<Vector3[]>_get_Item__), pIVar7 != null)) {
					bVar6 = (int)pIVar7[1].monitor < 1;
					uVar1 = (ulong)pIVar7[1].monitor & 0xffffffff;
					bVar5 = bVar6 || uVar1 == 0;
					if (!bVar6 && uVar1 != 0) {
						e_00 = b.m_Extents;
						e = b.m_Extents;
						c_00 = b.m_Center;
						c = b.m_Center;
						iVar13 = 0;
						iVar14 = 0;
						uVar15 = 0;
						method_00 = pIVar9;
						do {
							if (uVar15 == uVar1) {
		LAB_02a9da14:
								ThrowIndexOutOfRangeException();
							}
							if (pIVar8 == null) goto LAB_02a9da18;
							if (*(uint *)&pIVar8[1].monitor <= uVar15) goto LAB_02a9da14;
							fVar20 = *(float *)((long)&pIVar7[2].klass + uVar15 * 0xc);
							fVar23 = *(float *)((long)&pIVar7[2].klass + uVar15 * 0xc + 4);
							fVar26 = *(float *)((long)&pIVar7[2].monitor + uVar15 * 0xc);
							fVar28 = *(float *)((long)&pIVar8[2].klass + uVar15 * 0xc);
							fVar29 = *(float *)((long)&pIVar8[2].klass + uVar15 * 0xc + 4);
							fVar30 = *(float *)((long)&pIVar8[2].monitor + uVar15 * 0xc);
							if (-0.4 < (fVar19 - fVar26) * fVar30 + (fVar16 - fVar20) * fVar28 + (fVar18 - fVar23) * fVar29) {
								n.x = -fVar28;
								n.y = -fVar29;
								p0.x = fVar20 + fVar28 * 0.4;
								p0.y = fVar23 + fVar29 * 0.4;
								n.z = -fVar30;
								p0.z = fVar26 + fVar30 * 0.4;
								bVar6 = Wardraft_Rendering_InteriorCover.Reaches(n,p0,c,e,method_00);
								method_00 = (ulong)bVar6;
								if (bVar6) {
									if (pIVar9 == null) goto LAB_02a9da18;
									uVar2 = *(uint *)&pIVar9[1].monitor;
									uVar3 = (int)uVar15 << 2;
									if (uVar2 <= uVar3) goto LAB_02a9da14;
									uVar10 = (long)(int)uVar3 | 2;
									if (uVar2 <= (uint)uVar10) goto LAB_02a9da14;
									pfVar11 = (float *)((long)&pIVar9[2].klass + (long)(int)uVar3 * 0xc);
									pfVar12 = (float *)((long)&pIVar9[2].klass + uVar10 * 0xc);
									fVar23 = pfVar11[1];
									fVar20 = pfVar11[2];
									fVar26 = *pfVar11;
									fVar28 = *pfVar12;
									fVar29 = pfVar12[1];
									fVar30 = pfVar12[2];
									pfVar12 = (float *)((long)&pIVar9[2].monitor + (long)iVar14 * 0xc);
									method_00 = 0x1;
									uVar10 = 0;
									do {
										if (uVar2 <= (uint)(iVar13 + (int)uVar10)) goto LAB_02a9da14;
										uVar4 = (uint)(uVar10 + 1) & 3 | uVar3;
										if (uVar2 <= uVar4) goto LAB_02a9da14;
										fVar21 = *(float *)((long)&pIVar9[2].klass + (long)(int)uVar4 * 0xc) - fVar16;
										fVar24 = *(float *)((long)&pIVar9[2].klass + (long)(int)uVar4 * 0xc + 4) - fVar18;
										fVar27 = *(float *)((long)&pIVar9[2].monitor + (long)(int)uVar4 * 0xc) - fVar19;
										fVar22 = (pfVar12[-1] - fVar18) * fVar27 - (*pfVar12 - fVar19) * fVar24;
										fVar25 = (*pfVar12 - fVar19) * fVar21 - (pfVar12[-2] - fVar16) * fVar27;
										fVar17 = (pfVar12[-2] - fVar16) * fVar24 - (pfVar12[-1] - fVar18) * fVar21;
										fVar27 = -fVar22;
										fVar21 = -fVar25;
										fVar24 = -fVar17;
										if (0.0 <= ((fVar20 + fVar30) * 0.5 - fVar19) * fVar17 + ((fVar26 + fVar28) * 0.5 - fVar16) * fVar22 + ((fVar23 + fVar29) * 0.5 - fVar18) * fVar25) {
											fVar27 = fVar22;
											fVar21 = fVar25;
											fVar24 = fVar17;
										}
										n_00.y = fVar21;
										n_00.x = fVar27;
										n_00.z = fVar24;
										bVar6 = Wardraft_Rendering_InteriorCover.Reaches(n_00,cam,c_00,e_00,method_00);
										method_00 = (ulong)bVar6;
									} while ((uVar10 < 3) && (pfVar12 = pfVar12 + 3, uVar10 = uVar10 + 1, bVar6));
									if (bVar6) {
										return bVar5;
									}
								}
							}
							uVar15 = uVar15 + 1;
							bVar5 = uVar15 == uVar1;
							iVar14 = iVar14 + 4;
							iVar13 = iVar13 + 4;
						} while (!bVar5);
					}
					return true;
				}
			}
		}
		LAB_02a9da18:
		ThrowNullReferenceException();
	}

	private static bool Reaches(Vector3 n, Vector3 p0, Vector3 c, Vector3 e)
	{
		return 0.0 <= n.z * (c.z - p0.z) + n.x * (c.x - p0.x) + n.y * (c.y - p0.y) + ABS(n.z) * e.z + ABS(n.x) * e.x + ABS(n.y) * e.y;
	}

	public bool Covered(int set, Vector3 cam)
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_List_Vector3____o *__this_00;
		Il2CppObject *pIVar3;
		Il2CppObject *pIVar4;
		ulong uVar5;
		void **ppvVar6;
		void **ppvVar7;
		float fVar8;

		if (set < 0) {
			return false;
		}
		__this_00 = this.setPos;
		if (__this_00 != null) {
			if (__this_00._size <= set) {
				return false;
			}
			pIVar3 = System_Collections_Generic_List<object>.get_Item(__this_00,set,  Method_System_Collections_Generic_List<Vector3[]>_get_Item__);
			if ((this.setFwd != null) && (pIVar4 = System_Collections_Generic_List<object>.get_Item(this.setFwd,set,  Method_System_Collections_Generic_List<Vector3[]>_get_Item__), pIVar3 != null)) {
				uVar1 = *(uint *)&pIVar3[1].monitor;
				if ((long)((ulong)uVar1 << 0x20) < 1) {
					return true;
				}
				uVar5 = 0;
				ppvVar6 = &pIVar3[2].monitor;
				ppvVar7 = &pIVar4[2].monitor;
				do {
					if (uVar1 == uVar5) {
		LAB_02a9f05c:
						ThrowIndexOutOfRangeException();
					}
					if (pIVar4 == null) break;
					if (*(uint *)&pIVar4[1].monitor <= uVar5) goto LAB_02a9f05c;
					fVar8 = (cam.z - *(float *)ppvVar6) * *(float *)ppvVar7 + (cam.x - *(float *)&((ppvVar6 + -1)).klass) * *(float *)&((ppvVar7 + -1)).klass + (cam.y - *(float *)((long)ppvVar6 + -4)) * *(float *)((long)ppvVar7 + -4);
					if (-0.4 < fVar8) {
						return fVar8 <= -0.4;
					}
					bVar2 = (long)(int)uVar1 - 1U == uVar5;
					uVar5 = uVar5 + 1;
					ppvVar6 = (void **)((long)ppvVar6 + 0xc);
					ppvVar7 = (void **)((long)ppvVar7 + 0xc);
					if (bVar2) {
						return fVar8 <= -0.4;
					}
				} while( true );
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Vector3____o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector3[]>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<Vector3[]>__ctor__);
		this.setPos = pSVar1;
		func_0x026009b8(&this.setPos,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector3[]>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<Vector3[]>__ctor__);
		this.setFwd = pSVar1;
		func_0x026009b8(&this.setFwd,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector3[]>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<Vector3[]>__ctor__);
		this.setCorners = pSVar1;
		func_0x026009b8(&this.setCorners,pSVar1);
		return;
	}
}

