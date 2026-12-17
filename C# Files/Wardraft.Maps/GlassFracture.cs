// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GlassFracture.<>c // TypeDefIndex: 577
{
	// Fields
	public static readonly GlassFracture.<>c <>9; // 0x0
	public static Predicate<ShardDef> <>9__5_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Maps_GlassFracture___c_o *this;
		Wardraft_Maps_GlassFracture___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Maps_GlassFracture_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Maps_GlassFracture_<>c.__9 = this;
		pWVar4 = Wardraft_Maps_GlassFracture_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal bool <Build>b__5_0(ShardDef cl)
	{
		if (cl != null) {
			return cl.area < 0.0004;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Maps
public static class GlassFracture // TypeDefIndex: 578
{
	// Fields
	public const int Variants = 8;
	private const int Rings = 2;
	private static float[][] rayAngles; // 0x0
	private static float[][][] ringRadii; // 0x8

	// Methods

	public static void Prepare()
	{
		uint uVar1;
		double dVar2;
		double dVar3;
		System_Single_array_array *pSVar4;
		System_Single_array_array_array *pSVar5;
		System_Random_o *this;
		System_Single_array *keys;
		System_Object_array *items;
		Il2CppObject *pIVar6;
		System_Single_array_array_array **ppSVar7;
		ulong uVar8;
		Il2CppObject **ppIVar9;
		ulong uVar10;
		float fVar11;

		if (Wardraft_Maps_GlassFracture.rayAngles == null) {
			pSVar4 = func_0x02600adc(float_____TypeInfo,8);
			Wardraft_Maps_GlassFracture.rayAngles = pSVar4;
			func_0x026009b8(Wardraft_Maps_GlassFracture_TypeInfo.static_fields,pSVar4);
			pSVar5 = func_0x02600adc(float_______TypeInfo,8);
			ppSVar7 = &Wardraft_Maps_GlassFracture.ringRadii;
			*ppSVar7 = pSVar5;
			func_0x026009b8(ppSVar7,pSVar5);
			uVar8 = 0;
			do {
				this = func_0x02600c80(System_Random_TypeInfo);
				System_Random.ctor(this,(int)uVar8 * 0x1eef + 0x2329);
				if (this == null) {
		LAB_02825f7c:
					ThrowNullReferenceException();
				}
				uVar1 = (int)uVar8 + (int)((uVar8 & 0xffffffff) / 3) * -3 + 6;
				fVar11 = 6.2831855 / (float)(int)uVar1;
				dVar2 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
				keys = func_0x02600adc(float___TypeInfo,uVar1);
				items = func_0x02600adc(float_____TypeInfo,uVar1);
				uVar10 = 0;
				ppIVar9 = items.m_Items;
				do {
					dVar3 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
					if (keys == null) goto LAB_02825f7c;
					if ((uint)keys.Length <= uVar10) goto LAB_02825f78;
					keys[uVar10] = fVar11 * (float)dVar2 + fVar11 * (float)(int)uVar10 + fVar11 * ((float)dVar3 + -0.5) * 0.62;
					pIVar6 = func_0x02600adc(float___TypeInfo,2);
					dVar3 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
					if (pIVar6 == null) goto LAB_02825f7c;
					if (*(int *)&pIVar6[1].monitor == 0) goto LAB_02825f78;
					*(float *)&pIVar6[2].klass = (float)dVar3 * 0.07 + 0.05;
					dVar3 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
					if (*(uint *)&pIVar6[1].monitor < 2) goto LAB_02825f78;
					*(float *)((long)&pIVar6[2].klass + 4) = (float)dVar3 * 0.17 + 0.2;
					if (items == null) goto LAB_02825f7c;
					if ((uint)items.Length <= uVar10) goto LAB_02825f78;
					*ppIVar9 = pIVar6;
					func_0x026009b8(ppIVar9,pIVar6);
					uVar10 = uVar10 + 1;
					ppIVar9 = ppIVar9 + 1;
				} while (uVar10 < uVar1);
				System_Array.Sort<float,_object>(keys,items,Method_System_Array_Sort<float,_float[]>__);
				pSVar4 = Wardraft_Maps_GlassFracture.rayAngles;
				if (pSVar4 == null) goto LAB_02825f7c;
				if ((uint)pSVar4.Length <= uVar8) {
		LAB_02825f78:
					ThrowIndexOutOfRangeException();
				}
				pSVar4[uVar8] = keys;
				func_0x026009b8(pSVar4.m_Items + uVar8,keys);
				pSVar5 = Wardraft_Maps_GlassFracture.ringRadii;
				if (pSVar5 == null) goto LAB_02825f7c;
				if (*(uint *)(pSVar5 + 0x18) <= uVar8) goto LAB_02825f78;
				*(System_Object_array **)(pSVar5 + uVar8 * 8 + 0x20) = items;
				func_0x026009b8(pSVar5 + uVar8 * 8 + 0x20,items);
				uVar8 = uVar8 + 1;
			} while (uVar8 != 8);
		}
		return;
	}

	public static List<ShardDef> Build(Vector2 size, Vector2 impact, int seed, bool blast, GlassSettings s)
	{
		ulong uVar1;
		code *pcVar2;
		uint uVar3;
		uint uVar4;
		UnityEngine_Vector2_o n;
		float fVar5;
		bool bVar6;
		int iVar7;
		MethodInfo *pMVar8;
		System_Random_o *this;
		System_Single_array *keys;
		System_Object_array *items;
		Il2CppObject *pIVar9;
		System_Collections_Generic_List_ShardDef__o *cells;
		System_Collections_Generic_List_Vector2__o *pSVar10;
		System_Collections_Generic_List_Vector2__o *poly;
		System_Predicate_ShardDef__o **ppSVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Single_array_array *pSVar12;
		System_Single_array *pSVar13;
		System_Single_array_array_array *pSVar14;
		long lVar15;
		UnityEngine_Vector2_array *pUVar16;
		Il2CppObject *pIVar17;
		MethodInfo *pMVar18;
		float *pfVar19;
		uint uVar20;
		uint uVar21;
		ulong uVar22;
		Il2CppClass *pIVar23;
		System_Predicate_object__o *__this_00;
		Wardraft_Maps_GlassFracture___c_o *object;
		ulong uVar24;
		ulong uVar25;
		uint uVar26;
		long lVar27;
		float fVar28;
		float fVar29;
		double dVar30;
		double dVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		UnityEngine_Vector2_o item;
		UnityEngine_Vector2_o item_00;
		UnityEngine_Vector2_o item_01;
		UnityEngine_Vector2_o item_02;
		UnityEngine_Vector2_o item_03;
		UnityEngine_Vector2_o item_04;
		UnityEngine_Vector2_o item_05;
		UnityEngine_Vector2_o min;
		UnityEngine_Vector2_o max;
		UnityEngine_Vector2_o n_00;
		float fStack_134;
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_ec;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		float fStack_dc;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		fVar42 = impact.y;
		fVar32 = impact.x;
		pMVar8 = (ulong)(uint)seed;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		Wardraft_Maps_GlassFracture.Prepare(pMVar8);
		this = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(this,seed);
		if (this != null) {
			dVar30 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
			iVar7 = (*(this.klass.vtable)._7_Next.methodPtr) (this,2,(this.klass.vtable)._7_Next.method);
			dVar31 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
			fVar36 = size.x * 0.5;
			fVar41 = (float)dVar31 * 0.3 + 1.55;
			if (!blast) {
				fVar41 = (float)dVar31 * 0.25 + 0.9;
			}
			fVar34 = size.y * 0.5;
			fVar35 = fVar36 + -0.04;
			if (fVar32 <= fVar36 + -0.04) {
				fVar35 = fVar32;
			}
			pSVar12 = Wardraft_Maps_GlassFracture.rayAngles;
			if (fVar32 < 0.04 - fVar36) {
				fVar35 = 0.04 - fVar36;
			}
			fVar32 = fVar34 + -0.04;
			if (fVar42 <= fVar34 + -0.04) {
				fVar32 = fVar42;
			}
			if (fVar42 < 0.04 - fVar34) {
				fVar32 = 0.04 - fVar34;
			}
			if (pSVar12 != null) {
				uVar20 = seed & 7;
				if ((uint)pSVar12.Length <= uVar20) {
		LAB_02826e98:
					ThrowIndexOutOfRangeException();
				}
				uVar22 = (ulong)uVar20;
				if (pSVar12[uVar22] != null) {
					uVar24 = pSVar12[uVar22].Length;
					keys = func_0x02600adc(float___TypeInfo,uVar24 & 0xffffffff);
					items = func_0x02600adc(float_____TypeInfo,uVar24 & 0xffffffff);
					uVar21 = (uint)uVar24;
					if (0 < (int)uVar21) {
						uVar26 = 0;
						do {
							pSVar12 = Wardraft_Maps_GlassFracture.rayAngles;
							if (pSVar12 == null) goto LAB_02826e94;
							if ((uint)pSVar12.Length <= uVar20) goto LAB_02826e98;
							pSVar13 = pSVar12[uVar22];
							if (pSVar13 == null) goto LAB_02826e94;
							if ((uint)pSVar13.Length <= uVar26) goto LAB_02826e98;
							lVar27 = (long)(int)uVar26;
							fVar42 = -pSVar13[lVar27];
							if (iVar7 != 1) {
								fVar42 = pSVar13[lVar27];
							}
							fVar28 = (float)FUN_05699b10((float)dVar30 * 3.1415927 + (float)dVar30 * 3.1415927 + fVar42,0x40c90fdb);
							fVar42 = fVar28 + 6.2831855;
							if (0.0 <= fVar28) {
								fVar42 = fVar28;
							}
							if (keys == null) goto LAB_02826e94;
							if ((uint)keys.Length <= uVar26) goto LAB_02826e98;
							keys[lVar27] = fVar42;
							pIVar9 = func_0x02600adc(float___TypeInfo,2);
							pSVar14 = Wardraft_Maps_GlassFracture.ringRadii;
							if (pSVar14 == null) goto LAB_02826e94;
							if (*(uint *)(pSVar14 + 0x18) <= uVar20) goto LAB_02826e98;
							lVar15 = *(long *)(pSVar14 + uVar22 * 8 + 0x20);
							if (lVar15 == 0) goto LAB_02826e94;
							if (*(uint *)(lVar15 + 0x18) <= uVar26) goto LAB_02826e98;
							lVar15 = *(long *)(lVar15 + lVar27 * 8 + 0x20);
							if (lVar15 == 0) goto LAB_02826e94;
							uVar3 = *(uint *)(lVar15 + 0x18);
							if (uVar3 == 0) goto LAB_02826e98;
							if (pIVar9 == null) goto LAB_02826e94;
							uVar4 = *(uint *)&pIVar9[1].monitor;
							if (((uVar4 == 0) || (*(float *)&pIVar9[2].klass = fVar41 * *(float *)(lVar15 + 0x20), uVar3 < 2)) || (uVar4 < 2)) goto LAB_02826e98;
							*(float *)((long)&pIVar9[2].klass + 4) = fVar41 * *(float *)(lVar15 + 0x24);
							if (items == null) goto LAB_02826e94;
							if ((uint)items.Length <= uVar26) goto LAB_02826e98;
							items[lVar27] = pIVar9;
							func_0x026009b8();
							uVar26 = uVar26 + 1;
						} while (uVar21 != uVar26);
					}
					System_Array.Sort<float,_object>(keys,items,Method_System_Array_Sort<float,_float[]>__);
					cells =  func_0x02600c80(System_Collections_Generic_List<ShardDef>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(cells,0x20, Method_System_Collections_Generic_List<ShardDef>__ctor__);
					if (0 < (int)uVar21) {
						if (keys == null) goto LAB_02826e94;
						fStack_134 = 6.2831855;
						uVar22 = 0;
						do {
							uVar21 = (uint)keys.Length;
							uVar1 = uVar22 + 1;
							uVar20 = 0;
							if (uVar1 != (uVar24 & 0xffffffff)) {
								uVar20 = (uint)uVar1;
							}
							if ((uVar21 <= uVar22) || (uVar21 <= uVar20)) goto LAB_02826e98;
							fVar41 = keys[uVar22];
							fVar42 = fStack_134;
							if (uVar20 != 0) {
								fVar42 = 0.0;
							}
							fVar42 = fVar42 + keys[uVar20];
							func_0x05699b70(fVar41,&fStack_dc,&fStack_e0);
							fVar5 = fStack_dc;
							fVar28 = fStack_e0;
							func_0x05699b70((fVar41 + fVar42) * 0.5,&fStack_ec,&fStack_f0);
							fVar33 = fVar35 + fStack_f0 * 4.8;
							fVar29 = fVar32 + fStack_ec * 4.8;
							func_0x05699b70(fVar42,&fStack_e4,&fStack_e8);
							fVar41 = fStack_e4;
							fVar42 = fStack_e8;
							uVar25 = 0;
							do {
								if (uVar25 == 0) {
									fVar38 = 0.0;
									fVar40 = 0.0;
									if (items == null) goto LAB_02826e94;
		LAB_02826584:
									if ((items.Length & 0xffffffff) <= uVar22) goto LAB_02826e98;
									pIVar9 = items[uVar22];
									if (pIVar9 == null) goto LAB_02826e94;
									if ((*(uint *)&pIVar9[1].monitor <= uVar25) || ((uint)items.Length <= uVar20)) goto LAB_02826e98;
									pIVar17 = items[uVar20];
									if (pIVar17 == null) goto LAB_02826e94;
									if (*(uint *)&pIVar17[1].monitor <= uVar25) goto LAB_02826e98;
									fVar37 = *(float *)((long)&pIVar9[2].klass + uVar25 * 4);
									fVar39 = *(float *)((long)&pIVar17[2].klass + uVar25 * 4);
									bVar6 = false;
								}
								else {
									if (items == null) goto LAB_02826e94;
									if ((items.Length & 0xffffffff) <= uVar22) goto LAB_02826e98;
									pIVar9 = items[uVar22];
									if (pIVar9 == null) goto LAB_02826e94;
									uVar21 = (int)uVar25 - 1;
									if ((*(uint *)&pIVar9[1].monitor <= uVar21) || ((uint)items.Length <= uVar20)) goto LAB_02826e98;
									pIVar17 = items[uVar20];
									if (pIVar17 == null) goto LAB_02826e94;
									if (*(uint *)&pIVar17[1].monitor <= uVar21) goto LAB_02826e98;
									fVar38 = *(float *)((long)&pIVar9[1].monitor + uVar25 * 4 + 4);
									fVar40 = *(float *)((long)&pIVar17[1].monitor + uVar25 * 4 + 4);
									if (uVar25 != 2) goto LAB_02826584;
									bVar6 = true;
									fVar37 = 4.0;
									fVar39 = 4.0;
								}
								pSVar10 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
								System_Collections_Generic_List<Vector2>.ctor(pSVar10,6,  Method_System_Collections_Generic_List<Vector2>__ctor__);
								pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
								pMVar8 = extraout_x1;
								if (uVar25 == 0) {
									if (pSVar10 == null) goto LAB_02826e94;
									pUVar16 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pUVar16 == null) goto LAB_02826e94;
									uVar21 = pSVar10._size;
									if (uVar21 < (uint)pUVar16.Length) {
										pSVar10._size = uVar21 + 1;
										pUVar16[(int)uVar21].x = fVar35;
										pUVar16[(int)uVar21].y = fVar32;
									}
									else {
										item_01.y = fVar32;
										item_01.x = fVar35;
										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar10,item_01, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
										pMVar8 = extraout_x1_02;
									}
									pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
									pUVar16 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pUVar16 == null) goto LAB_02826e94;
									uVar21 = pSVar10._size;
									item_02.x = fVar35 + fVar28 * fVar37;
									item_02.y = fVar32 + fVar5 * fVar37;
									if (uVar21 < (uint)pUVar16.Length) {
										pSVar10._size = uVar21 + 1;
										pUVar16[(int)uVar21].x = item_02.x;
										pUVar16[(int)uVar21].y = item_02.y;
									}
									else {
										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar10,item_02, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
										pMVar8 = extraout_x1_03;
									}
									pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
									pUVar16 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pUVar16 == null) goto LAB_02826e94;
									uVar26 = pSVar10._size;
									uVar21 = (uint)pUVar16.Length;
								}
								else {
									if (pSVar10 == null) goto LAB_02826e94;
									pUVar16 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pUVar16 == null) goto LAB_02826e94;
									uVar21 = pSVar10._size;
									item.x = fVar35 + fVar28 * fVar38;
									item.y = fVar32 + fVar5 * fVar38;
									if (uVar21 < (uint)pUVar16.Length) {
										pSVar10._size = uVar21 + 1;
										pUVar16[(int)uVar21].x = item.x;
										pUVar16[(int)uVar21].y = item.y;
									}
									else {
										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar10,item, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
										pMVar8 = extraout_x1_00;
									}
									pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
									pUVar16 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pUVar16 == null) goto LAB_02826e94;
									uVar21 = pSVar10._size;
									item_00.x = fVar35 + fVar28 * fVar37;
									item_00.y = fVar32 + fVar5 * fVar37;
									if (uVar21 < (uint)pUVar16.Length) {
										pSVar10._size = uVar21 + 1;
										pUVar16[(int)uVar21].x = item_00.x;
										pUVar16[(int)uVar21].y = item_00.y;
										pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
									}
									else {
										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar10,item_00, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
										pMVar8 = extraout_x1_01;
										pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
									}
									Method_System_Collections_Generic_List<Vector2>_Add__ = pMVar18;
									if (bVar6) {
										pUVar16 = pSVar10._items;
										pSVar10._version = pSVar10._version + 1;
										if (pUVar16 == null) goto LAB_02826e94;
										uVar21 = pSVar10._size;
										if (uVar21 < (uint)pUVar16.Length) {
											pSVar10._size = uVar21 + 1;
											pUVar16[(int)uVar21].x = fVar33;
											pUVar16[(int)uVar21].y = fVar29;
										}
										else {
											item_03.y = fVar29;
											item_03.x = fVar33;
											System_Collections_Generic_List<Vector2>.AddWithResize(pSVar10,item_03, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
											pMVar8 = extraout_x1_04;
										}
									}
									pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
									pUVar16 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pUVar16 == null) goto LAB_02826e94;
									uVar21 = pSVar10._size;
									item_04.x = fVar35 + fVar42 * fVar39;
									item_04.y = fVar32 + fVar41 * fVar39;
									if (uVar21 < (uint)pUVar16.Length) {
										pSVar10._size = uVar21 + 1;
										pUVar16[(int)uVar21].x = item_04.x;
										pUVar16[(int)uVar21].y = item_04.y;
									}
									else {
										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar10,item_04, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
										pMVar8 = extraout_x1_05;
									}
									pMVar18 = Method_System_Collections_Generic_List<Vector2>_Add__;
									pUVar16 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pUVar16 == null) goto LAB_02826e94;
									uVar26 = pSVar10._size;
									uVar21 = (uint)pUVar16.Length;
									fVar39 = fVar40;
								}
								item_05.x = fVar35 + fVar42 * fVar39;
								item_05.y = fVar32 + fVar41 * fVar39;
								if (uVar26 < uVar21) {
									pSVar10._size = uVar26 + 1;
									pUVar16[(int)uVar26].x = item_05.x;
									pUVar16[(int)uVar26].y = item_05.y;
								}
								else {
									System_Collections_Generic_List<Vector2>.AddWithResize(pSVar10,item_05, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
									pMVar8 = extraout_x1_06;
								}
								min.y = -(size.y * 0.5);
								min.x = -(size.x * 0.5);
								max.y = fVar34;
								max.x = fVar36;
								pSVar10 = Wardraft_Maps_GlassFracture.ClipRect(pSVar10,min,max,pMVar8);
								Wardraft_Maps_GlassFracture.AddCell(cells,pSVar10,(int)uVar25,method);
								uVar25 = uVar25 + 1;
							} while (uVar25 != 3);
							uVar22 = uVar1;
						} while (uVar1 != (uVar24 & 0xffffffff));
					}
					if (cells != null) {
						iVar7 = 0;
						while (cells._size < 0x1c) {
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,cells,  Method_System_Collections_Generic_List<ShardDef>_GetEnumerator__);
							SStack_c0._index = SStack_d8._index;
							SStack_c0._version = SStack_d8._version;
							SStack_c0._list = SStack_d8._list;
							SStack_c0._current = SStack_d8._current;
							pIVar9 = 0x0;
							while (pIVar17 = pIVar9, bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ShardDef>_MoveNext__), bVar6) {
								pIVar9 = SStack_c0._current;
								if (pIVar17 != null) {
									pIVar9 = pIVar17;
									if (*(float *)&pIVar17[2].klass < *(float *)&SStack_c0._current[2].klass) {
										pIVar9 = SStack_c0._current;
									}
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ShardDef>_Dispose__);
							if ((pIVar17 == null) || (*(float *)&pIVar17[2].klass < 0.045)) break;
							System_Collections_Generic_List<object>.Remove(cells,pIVar17,  Method_System_Collections_Generic_List<ShardDef>_Remove__);
							dVar30 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
							func_0x05699b70((float)dVar30 * 3.1415927,&fStack_f4,&fStack_f8);
							fVar41 = fStack_f4;
							fVar42 = fStack_f8;
							n.y = fStack_f4;
							n.x = fStack_f8;
							pIVar23 = pIVar17[1].klass;
							pSVar10 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
							System_Collections_Generic_List<Vector2>.ctor(pSVar10,pIVar23, Method_System_Collections_Generic_List<Vector2>__ctor__);
							poly = Wardraft_Maps_GlassFracture.ClipHalf(pSVar10,(UnityEngine_Vector2_o)pIVar17[1].monitor,n,method_00);
							Wardraft_Maps_GlassFracture.AddCell(cells,poly,*(int *)((long)&pIVar17[2].monitor + 4),method);
							n_00.x = -fVar42;
							n_00.y = -fVar41;
							pSVar10 = Wardraft_Maps_GlassFracture.ClipHalf(pSVar10,(UnityEngine_Vector2_o)pIVar17[1].monitor,n_00,method_01);
							Wardraft_Maps_GlassFracture.AddCell(cells,pSVar10,*(int *)((long)&pIVar17[2].monitor + 4),method);
							iVar7 = iVar7 + 1;
							if (iVar7 == 0xc) break;
						}
						if ((Wardraft_Maps_GlassFracture_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 =  Wardraft_Maps_GlassFracture_<>c.__9__5_0;
						if (__this_00 == null) {
							if ((Wardraft_Maps_GlassFracture_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							object = Wardraft_Maps_GlassFracture_<>c.__9;
							__this_00 =  func_0x02600c80(System_Predicate<ShardDef>_TypeInfo);
							System_Predicate<object>.ctor(__this_00,object, (longlong)Method_Wardraft_Maps_GlassFracture_<>c_<Build>b__5_0__, 0x0);
							ppSVar11 = &Wardraft_Maps_GlassFracture_<>c.__9__5_0;
							*ppSVar11 = __this_00;
							func_0x026009b8(ppSVar11,__this_00);
						}
						System_Collections_Generic_List<object>.RemoveAll(cells, __this_00,  Method_System_Collections_Generic_List<ShardDef>_RemoveAll__);
						iVar7 = cells._size;
						while (0x20 < iVar7) {
							pIVar9 = System_Collections_Generic_List<object>.get_Item(cells,0,  Method_System_Collections_Generic_List<ShardDef>_get_Item__);
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,cells,  Method_System_Collections_Generic_List<ShardDef>_GetEnumerator__);
							SStack_c0._index = SStack_d8._index;
							SStack_c0._version = SStack_d8._version;
							SStack_c0._list = SStack_d8._list;
							SStack_c0._current = SStack_d8._current;
							while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ShardDef>_MoveNext__), bVar6) {
								if (*(float *)&SStack_c0._current[2].klass < *(float *)&pIVar9[2].klass) {
									pIVar9 = SStack_c0._current;
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ShardDef>_Dispose__);
							System_Collections_Generic_List<object>.Remove(cells,pIVar9,  Method_System_Collections_Generic_List<ShardDef>_Remove__);
							iVar7 = cells._size;
						}
						if (s != null) {
							lVar27 = 0x2c;
							if (!blast) {
								lVar27 = 0x28;
							}
							fVar42 = *(float *)((long)&s.klass + lVar27);
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,cells,  Method_System_Collections_Generic_List<ShardDef>_GetEnumerator__);
							SStack_c0._index = SStack_d8._index;
							SStack_c0._version = SStack_d8._version;
							SStack_c0._list = SStack_d8._list;
							SStack_c0._current = SStack_d8._current;
							do {
								bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ShardDef>_MoveNext__);
								pIVar9 = SStack_c0._current;
								if (!bVar6) {
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ShardDef>_Dispose__);
									return cells;
								}
								pIVar23 = SStack_c0._current[1].klass;
								uVar20 = *(uint *)&(pIVar23._1).namespaze;
								uVar22 = 0;
								if (0 < (long)((ulong)uVar20 << 0x20)) {
									pfVar19 = (float *)((long)&(pIVar23._1).byval_arg.data + 4);
									do {
										if ((ABS(ABS(*(float *)&((Il2CppType *)(pfVar19 + -1)).data) - fVar36) < 0.002) || (ABS(ABS(*pfVar19) - fVar34) < 0.002)) break;
										uVar22 = uVar22 + 1;
										pfVar19 = pfVar19 + 2;
									} while ((long)(int)uVar20 != uVar22);
								}
								dVar30 = (double)(*(this.klass.vtable)._8_NextDouble.methodPtr) (this,(this.klass.vtable)._8_NextDouble.method);
								if (((long)uVar22 < (long)(int)uVar20) && (*(int *)((long)&pIVar9[2].monitor + 4) == 2)) {
									bVar6 = *(float *)&pIVar9[2].klass < 0.12 && dVar30 < (double)fVar42;
								}
								else {
									bVar6 = false;
								}
								*(bool *)((long)&pIVar9[2].klass + 4) = bVar6;
								fVar41 = *(float *)&pIVar9[1].monitor;
								fVar28 = *(float *)((long)&pIVar9[1].monitor + 4);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pcVar2 = (this.klass.vtable)._8_NextDouble.methodPtr;
								if (blast) {
									dVar30 = (double)(*pcVar2)(this);
									fVar41 = (float)dVar30 * 0.02;
								}
								else {
									dVar30 = (double)(*pcVar2)(this,(this.klass.vtable)._8_NextDouble.method);
									fVar41 = fVar41 - fVar35;
									fVar28 = fVar28 - fVar32;
									fVar41 = SQRT(fVar41 * fVar41 + fVar28 * fVar28) * 0.12 + (float)dVar30 * 0.06;
								}
								*(float *)&pIVar9[2].monitor = fVar41;
							} while( true );
						}
					}
				}
			}
		}
		LAB_02826e94:
		ThrowNullReferenceException();
	}

	private static float Wrap(float a)
	{
		float fVar1;
		float fVar2;

		fVar1 = (float)FUN_05699b10(a,0x40c90fdb);
		fVar2 = fVar1 + 6.2831855;
		if (0.0 <= fVar1) {
			fVar2 = fVar1;
		}
		return fVar2;
	}

	private static Vector2 P(Vector2 c, float a, float r)
	{
		undefined4 in_register_00005044;
		UnityEngine_Vector2_o UVar1;
		float fStack_28;
		float fStack_24;

		func_0x05699b70(CONCAT44(in_register_00005044,a),&fStack_24,&fStack_28);
		UVar1.x = c.x + fStack_28 * r;
		UVar1.y = c.y + fStack_24 * r;
		return UVar1;
	}

	private static void AddCell(List<ShardDef> cells, List<Vector2> poly, int ring)
	{
		ulong *puVar1;
		int iVar2;
		int iVar3;
		char cVar4;
		bool bVar5;
		Il2CppObject *pIVar6;
		UnityEngine_Vector2_array *pUVar7;
		int iVar8;
		float fVar9;
		UnityEngine_Vector2_o UVar10;
		UnityEngine_Vector2_o UVar11;

		if ((poly != null) && (iVar8 = poly._size, 2 < iVar8)) {
			if (cRam0000000005e092cf == '\0') {
				func_0x02600a0c(&UnityEngine_Vector2_TypeInfo);
				cRam0000000005e092cf = '\x01';
				iVar8 = poly._size;
			}
			if (iVar8 < 1) {
				fVar9 = 0.0;
			}
			else {
				iVar8 = 0;
				fVar9 = 0.0;
				do {
					UVar10 = System_Collections_Generic_List<Vector2>.get_Item(poly,iVar8,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					iVar2 = poly._size;
					iVar8 = iVar8 + 1;
					iVar3 = 0;
					if (iVar2 != 0) {
						iVar3 = iVar8 / iVar2;
					}
					UVar11 = System_Collections_Generic_List<Vector2>.get_Item(poly,iVar8 - iVar3 * iVar2,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					fVar9 = fVar9 + (UVar10.x * UVar11.y - UVar10.y * UVar11.x);
				} while (iVar8 < poly._size);
				fVar9 = fVar9 * 0.5;
			}
			if (1e-06 <= ABS(fVar9)) {
				if (fVar9 < 0.0) {
					System_Collections_Generic_List<Vector2>.Reverse(poly, Method_System_Collections_Generic_List<Vector2>_Reverse__);
				}
				pIVar6 = func_0x02600c80(Wardraft_Maps_ShardDef_TypeInfo);
				System_Object.ctor(pIVar6);
				pUVar7 = System_Collections_Generic_List<Vector2>.ToArray(poly, Method_System_Collections_Generic_List<Vector2>_ToArray__);
				if (pIVar6 != null) {
					pIVar6 = pIVar6 + 1;
					pIVar6.klass = pUVar7;
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)pIVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar4 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)pIVar6 >> 0xc & 0x3f);
								cVar4 = ExclusiveMonitorsStatus();
							}
						} while (cVar4 != '\0');
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static List<Vector2> ClipRect(List<Vector2> p, Vector2 min, Vector2 max)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		System_Collections_Generic_List_Vector2__o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar5;
		UnityEngine_Vector2_array *pUVar6;
		int iVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector2_o UVar14;
		UnityEngine_Vector2_o UVar15;
		UnityEngine_Vector2_o item;

		pSVar4 = Wardraft_Maps_GlassFracture.ClipHalf(p,(UnityEngine_Vector2_o)((ulong)min & 0xffffffff), UnityEngine_Vector2.rightVector,method);
		pMVar5 = extraout_x1_00;
		pSVar4 = Wardraft_Maps_GlassFracture.ClipHalf(pSVar4,(UnityEngine_Vector2_o)((ulong)max & 0xffffffff), UnityEngine_Vector2.leftVector,pMVar5);
		pMVar5 = extraout_x1_02;
		pSVar4 = Wardraft_Maps_GlassFracture.ClipHalf(pSVar4,(UnityEngine_Vector2_o)((ulong)min & 0xffffffff00000000), UnityEngine_Vector2.upVector,pMVar5);
		fVar9 = (UnityEngine_Vector2.downVector).x;
		fVar10 = (UnityEngine_Vector2.downVector).y;
		if (pSVar4 != null) {
			iVar7 = pSVar4._size;
			this =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
			System_Collections_Generic_List<Vector2>.ctor(this,iVar7 + 2, Method_System_Collections_Generic_List<Vector2>__ctor__);
			if (0 < pSVar4._size) {
				iVar7 = 0;
				do {
					UVar14 = System_Collections_Generic_List<Vector2>.get_Item(pSVar4,iVar7,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					iVar1 = pSVar4._size;
					iVar7 = iVar7 + 1;
					iVar3 = 0;
					if (iVar1 != 0) {
						iVar3 = iVar7 / iVar1;
					}
					UVar15 = System_Collections_Generic_List<Vector2>.get_Item(pSVar4,iVar7 - iVar3 * iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					pMVar5 = Method_System_Collections_Generic_List<Vector2>_Add__;
					fVar12 = UVar14.x;
					fVar13 = UVar14.y;
					fVar11 = fVar9 * (fVar12 - 0.0) + fVar10 * (fVar13 - max.y);
					if (0.0 <= fVar11) {
						if (this == null) goto LAB_02827640;
						pUVar6 = this._items;
						this._version = this._version + 1;
						if (pUVar6 == null) goto LAB_02827640;
						uVar2 = this._size;
						if (uVar2 < (uint)pUVar6.Length) {
							this._size = uVar2 + 1;
							pUVar6[(int)uVar2].x = fVar12;
							pUVar6[(int)uVar2].y = fVar13;
						}
						else {
							UVar14.y = (float)((ulong)UVar14 >> 0x20);
							UVar14.x = fVar12;
							System_Collections_Generic_List<Vector2>.AddWithResize(this,UVar14, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
						}
					}
					pMVar5 = Method_System_Collections_Generic_List<Vector2>_Add__;
					fVar8 = fVar9 * (UVar15.x - 0.0) + fVar10 * (UVar15.y - max.y);
					if (0.0 <= fVar11 == fVar8 < 0.0) {
						if (this == null) goto LAB_02827640;
						pUVar6 = this._items;
						this._version = this._version + 1;
						if (pUVar6 == null) goto LAB_02827640;
						uVar2 = this._size;
						fVar11 = fVar11 / (fVar11 - fVar8);
						item.x = fVar12 + (UVar15.x - fVar12) * fVar11;
						item.y = fVar13 + (UVar15.y - fVar13) * fVar11;
						if (uVar2 < (uint)pUVar6.Length) {
							this._size = uVar2 + 1;
							pUVar6[(int)uVar2].x = item.x;
							pUVar6[(int)uVar2].y = item.y;
						}
						else {
							System_Collections_Generic_List<Vector2>.AddWithResize(this,item, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
						}
					}
				} while (iVar7 < pSVar4._size);
			}
			return this;
		}
		LAB_02827640:
		ThrowNullReferenceException();
	}

	private static List<Vector2> ClipHalf(List<Vector2> p, Vector2 o, Vector2 n)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_Vector2__o *this;
		MethodInfo *extraout_x1;
		UnityEngine_Vector2_array *pUVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector2_o UVar11;
		UnityEngine_Vector2_o UVar12;
		UnityEngine_Vector2_o item;

		if (p != null) {
			iVar6 = p._size;
			this =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo,method);
			System_Collections_Generic_List<Vector2>.ctor(this,iVar6 + 2, Method_System_Collections_Generic_List<Vector2>__ctor__);
			if (0 < p._size) {
				iVar6 = 0;
				do {
					UVar11 = System_Collections_Generic_List<Vector2>.get_Item(p,iVar6, Method_System_Collections_Generic_List<Vector2>_get_Item__);
					iVar1 = p._size;
					iVar6 = iVar6 + 1;
					iVar3 = 0;
					if (iVar1 != 0) {
						iVar3 = iVar6 / iVar1;
					}
					UVar12 = System_Collections_Generic_List<Vector2>.get_Item(p,iVar6 - iVar3 * iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					pMVar4 = Method_System_Collections_Generic_List<Vector2>_Add__;
					fVar9 = UVar11.x;
					fVar10 = UVar11.y;
					fVar8 = n.x * (fVar9 - o.x) + n.y * (fVar10 - o.y);
					if (0.0 <= fVar8) {
						if (this == null) goto LAB_02827640;
						pUVar5 = this._items;
						this._version = this._version + 1;
						if (pUVar5 == null) goto LAB_02827640;
						uVar2 = this._size;
						if (uVar2 < (uint)pUVar5.Length) {
							this._size = uVar2 + 1;
							pUVar5[(int)uVar2].x = fVar9;
							pUVar5[(int)uVar2].y = fVar10;
						}
						else {
							UVar11.y = (float)((ulong)UVar11 >> 0x20);
							UVar11.x = fVar9;
							System_Collections_Generic_List<Vector2>.AddWithResize(this,UVar11, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						}
					}
					pMVar4 = Method_System_Collections_Generic_List<Vector2>_Add__;
					fVar7 = n.x * (UVar12.x - o.x) + n.y * (UVar12.y - o.y);
					if (0.0 <= fVar8 == fVar7 < 0.0) {
						if (this == null) goto LAB_02827640;
						pUVar5 = this._items;
						this._version = this._version + 1;
						if (pUVar5 == null) goto LAB_02827640;
						uVar2 = this._size;
						fVar8 = fVar8 / (fVar8 - fVar7);
						item.x = fVar9 + (UVar12.x - fVar9) * fVar8;
						item.y = fVar10 + (UVar12.y - fVar10) * fVar8;
						if (uVar2 < (uint)pUVar5.Length) {
							this._size = uVar2 + 1;
							pUVar5[(int)uVar2].x = item.x;
							pUVar5[(int)uVar2].y = item.y;
						}
						else {
							System_Collections_Generic_List<Vector2>.AddWithResize(this,item, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						}
					}
				} while (iVar6 < p._size);
			}
			return this;
		}
		LAB_02827640:
		ThrowNullReferenceException();
	}
}

