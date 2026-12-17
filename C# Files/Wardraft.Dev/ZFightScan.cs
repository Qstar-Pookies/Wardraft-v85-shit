// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class ZFightScan.Hit // TypeDefIndex: 1589
{
	// Fields
	public Renderer a; // 0x10
	public Renderer b; // 0x18
	public float area; // 0x20
	public float gap; // 0x24
	public Vector3 n; // 0x28
	public Vector3 at; // 0x34

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
public sealed class ZFightScan.Result // TypeDefIndex: 1590
{
	// Fields
	public readonly List<ZFightScan.Hit> hits; // 0x10
	public int renderers; // 0x18
	public int faces; // 0x1C

	// Properties
	public int Count { get; }

	// Methods

	public int get_Count()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.hits != null) {
			return this.hits._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public string Summary(Transform root, int n = 10)
	{
		Il2CppObject *pIVar1;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar2;
		System_Text_StringBuilder_o *__this_00;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar3;
		undefined8 *puVar4;
		long *plVar5;
		System_Object_array *args;
		UnityEngine_Transform_o *pUVar6;
		long lVar7;
		undefined8 uVar8;
		MethodInfo *method_00;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		undefined8 uStack_80;
		undefined4 uStack_78;
		float fStack_68;
		float fStack_64;

		if (this.hits != null) {
			uStack_80 = CONCAT44(uStack_80._4_4_,this.hits._size);
			pIVar1 = func_0x02600b74(int_TypeInfo,&uStack_80);
			fStack_64 = (float)this.renderers;
			arg1 = func_0x02600b74(int_TypeInfo,&fStack_64);
			fStack_68 = (float)this.faces;
			arg2 = func_0x02600b74(int_TypeInfo,&fStack_68);
			pSVar2 = System_String.Format("{0} z-fighting pairs ({1} renderers, {2} faces)",pIVar1,arg1,arg2);
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00,pSVar2);
			method_00 = Method_System_Linq_Enumerable_Take<ZFightScan_Hit>__;
			pSVar3 = System_Linq_Enumerable.Take<object>(this.hits,n, Method_System_Linq_Enumerable_Take<ZFightScan_Hit>__);
			if (pSVar3 != null) {
				lVar9 = *(long *)pSVar3;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_ZFightScan_Hit__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerable<ZFightScan_Hit>_TypeInfo) {
							puVar4 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_02b94670;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				method_00 = 0x0;
				puVar4 = (undefined8 *)func_0x025e35b8(pSVar3);
		LAB_02b94670:
				plVar5 = (long *)(*(code *)*puVar4)(pSVar3,puVar4[1]);
				do {
					lVar9 = *plVar5;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar4 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
								goto LAB_02b946fc;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					method_00 = 0x0;
					puVar4 = (undefined8 *)func_0x025e35b8(plVar5);
		LAB_02b946fc:
					uVar10 = (*(code *)*puVar4)(plVar5,puVar4[1]);
					if ((uVar10 & 1) == 0) {
						if (plVar5 == (long *)0x0) goto LAB_02b949d4;
						lVar9 = *plVar5;
						uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
						if (uVar10 == 0) goto LAB_02b949ac;
						piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						goto LAB_02b94994;
					}
					lVar9 = *plVar5;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_ZFightScan_Hit__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<ZFightScan_Hit>_TypeInfo) {
								puVar4 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
								goto LAB_02b94760;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					method_00 = 0x0;
					puVar4 = (undefined8 *)func_0x025e35b8(plVar5);
		LAB_02b94760:
					lVar9 = (*(code *)*puVar4)(plVar5,puVar4[1]);
					args = func_0x02600adc(object___TypeInfo,5);
					pUVar6 = UnityEngine_Component.get_transform(*(UnityEngine_Component_o **)(lVar9 + 0x10));
					if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar2 = Wardraft_Dev_ZFightScan.Path(pUVar6,root,method_00);
					args[0] = pSVar2;
					func_0x026009b8(args.m_Items,pSVar2);
					pUVar6 = UnityEngine_Component.get_transform(*(UnityEngine_Component_o **)(lVar9 + 0x18));
					pSVar2 = Wardraft_Dev_ZFightScan.Path(pUVar6,root,method_00);
					args[1] = pSVar2;
					func_0x026009b8(args.m_Items + 1,pSVar2);
					fStack_64 = *(float *)(lVar9 + 0x20) * 10000.0;
					pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_64);
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					fStack_68 = *(float *)(lVar9 + 0x24) * 1000.0;
					pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_68);
					args[3] = pIVar1;
					func_0x026009b8(args.m_Items + 3,pIVar1);
					uStack_78 = *(undefined4 *)(lVar9 + 0x30);
					uStack_80 = *(undefined8 *)(lVar9 + 0x28);
					pIVar1 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_80);
					args[4] = pIVar1;
					func_0x026009b8(args.m_Items + 4,pIVar1);
					pSVar2 = System_String.Format("\n  {0} x {1}: {2:F0} cm2, gap {3:F1} mm, n {4}",args);
					method_00 = 0x0;
					System_Text_StringBuilder.Append(__this_00,pSVar2);
				} while( true );
			}
		}
		goto LAB_02b94a74;
		while( true ) {
			uVar10 = uVar10 - 1;
			piVar11 = piVar11 + 4;
			if (uVar10 == 0) break;
		LAB_02b94994:
			if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
				puVar4 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
				goto LAB_02b949c8;
			}
		}
		LAB_02b949ac:
		puVar4 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_02b949c8:
		(*(code *)*puVar4)(plVar5,puVar4[1]);
		LAB_02b949d4:
		if (__this_00 != null) {
			pSVar2 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
			return pSVar2;
		}
		LAB_02b94a74:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ZFightScan_Hit__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ZFightScan_Hit>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<ZFightScan_Hit>__ctor__);
		this.hits = __this_00;
		func_0x026009b8(&this.hits,__this_00);
		return;
	}
}

// Namespace: 
private sealed class ZFightScan.Face // TypeDefIndex: 1591
{
	// Fields
	public int r; // 0x10
	public Vector3 n; // 0x14
	public float d; // 0x20
	public Bounds box; // 0x24
	public readonly List<Vector3> tris; // 0x40

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_List_Vector3__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.tris = __this_00;
		func_0x026009b8(&this.tris,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ZFightScan.<>c__DisplayClass5_0 // TypeDefIndex: 1592
{
	// Fields
	public Transform root; // 0x10
	public List<ZFightScan.Face> faces; // 0x18
	public float tol; // 0x20
	public HashSet<ValueTuple<int, int>> seen; // 0x28
	public float minArea; // 0x30
	public List<MeshRenderer> rs; // 0x38
	public ZFightScan.Result res; // 0x40

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Scan>b__0(MeshRenderer r)
	{
		bool bVar1;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *t;
		UnityEngine_Transform_o *root;

		if (r != null) {
			bVar1 = UnityEngine_Renderer.get_enabled(r);
			if (bVar1) {
				__this_00 = UnityEngine_Component.get_gameObject(r);
				if (__this_00 == null) goto LAB_02b94c3c;
				bVar1 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
				if (bVar1) {
					t = UnityEngine_Component.get_transform(r);
					root = this.root;
					if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ZFightScan_TypeInfo);
					}
					bVar1 = Wardraft_Dev_ZFightScan.Skip(t,root,method);
					return !bVar1;
				}
			}
			return false;
		}
		LAB_02b94c3c:
		ThrowNullReferenceException();
	}

	internal void <Scan>g__Test|1(int i, int j)
	{
		int iVar1;
		uint uVar2;
		System_ValueTuple_int__int__o item;
		undefined8 uVar3;
		bool bVar4;
		Wardraft_Dev_ZFightScan_Face_o *A;
		Wardraft_Dev_ZFightScan_Face_o *B;
		Wardraft_Dev_ZFightScan_Face_o *a;
		UnityEngine_Renderer_o *pUVar5;
		Wardraft_Dev_ZFightScan_Hit_o *__this_00;
		int item1;
		int item2;
		MethodInfo *pMVar6;
		Wardraft_Dev_ZFightScan_Hit_array *pWVar7;
		System_Collections_Generic_List_ZFightScan_Hit__o *__this_01;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		UnityEngine_Vector3_o p;
		System_ValueTuple_int__int__o SStack_a8;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Bounds_o UStack_90;

		UStack_90.m_Center.x = 0.0;
		UStack_90.m_Center.y = 0.0;
		UStack_90.m_Center.z = 0.0;
		UStack_90.m_Extents.x = 0.0;
		UStack_90.m_Extents.y = 0.0;
		UStack_90.m_Extents.z = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if (i == j) {
			return;
		}
		a = 0x0;
		if (this.faces != null) {
			A =  System_Collections_Generic_List<object>.get_Item(this.faces,i,  Method_System_Collections_Generic_List<ZFightScan_Face>_get_Item__);
			a = A;
			if (((this.faces != null) && (B =  System_Collections_Generic_List<object>.get_Item(this.faces,j,  Method_System_Collections_Generic_List<ZFightScan_Face>_get_Item__), a = B, A != null)) && (B != null)) {
				iVar1 = A.r;
				item1 = B.r;
				if (((iVar1 != item1) && (uVar11 = (A.n).y, uVar13 = (A.n).z, uVar16 = (B.n).y, uVar17 = (B.n).z, 0.9995 <= (float)uVar13 * (float)uVar17 + (A.n).x * (B.n).x + (float)uVar11 * (float)uVar16)) && (fVar20 = ABS(A.d - B.d), fVar20 <= this.tol)) {
					item2 = iVar1;
					if (iVar1 < item1) {
						item2 = item1;
						item1 = iVar1;
					}
					SStack_a8.Item1 = 0;
					SStack_a8.Item2 = 0;
					pMVar6 = Method_System_ValueTuple<int,_int>__ctor__;
					System_ValueTuple<int,_int>.ctor(&SStack_a8,item1,item2, Method_System_ValueTuple<int,_int>__ctor__);
					item = SStack_a8;
					a = 0x0;
					if (this.seen == null) goto LAB_02b93970;
					bVar4 = System_Collections_Generic_HashSet<ValueTuple<int,_int>>.Contains(this.seen,SStack_a8,  Method_System_Collections_Generic_HashSet<ValueTuple<int,_int>>_Contains__);
					if (!bVar4) {
						UStack_90.m_Extents.y = (A.box).m_Extents.y;
						UStack_90.m_Extents.z = (A.box).m_Extents.z;
						UStack_90._8_8_ = *(undefined8 *)&(A.box).m_Center.z;
						UStack_90.m_Center.x = (A.box).m_Center.x;
						UStack_90.m_Center.y = (A.box).m_Center.y;
						UnityEngine_Bounds.Expand(&UStack_90,this.tol + this.tol);
						fVar8 = (B.box).m_Center.x;
						fVar15 = (B.box).m_Extents.x;
						if (UStack_90.m_Center.x - UStack_90.m_Extents.x <= fVar8 + fVar15) {
							fVar18 = (B.box).m_Center.y;
							fVar19 = (B.box).m_Extents.y;
							if (((fVar18 - fVar19 <= UStack_90.m_Center.y + UStack_90.m_Extents.y) && (fVar8 - fVar15 <= UStack_90.m_Center.x + UStack_90.m_Extents.x)) && (UStack_90.m_Center.y - UStack_90.m_Extents.y <= fVar18 + fVar19)) {
								fVar8 = (B.box).m_Center.z;
								fVar15 = (B.box).m_Extents.z;
								if ((UStack_90.m_Center.z - UStack_90.m_Extents.z <= fVar8 + fVar15) && (fVar8 - fVar15 <= UStack_90.m_Center.z + UStack_90.m_Extents.z)) {
									if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar15 = Wardraft_Dev_ZFightScan.Overlap(A,B,&UStack_a0,pMVar6);
									fVar8 = UStack_a0.z;
									uVar3 = UStack_a0._0_8_;
									if (this.minArea <= fVar15) {
										a = 0x0;
										if (this.rs != null) {
											uVar21 = (A.n).x;
											uVar22 = (A.n).y;
											fVar18 = (A.n).z;
											a =  System_Collections_Generic_List<object>.get_Item(this.rs,A.r,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
											if (this.rs != null) {
												p.y = SUB84(uVar3,4) + (float)uVar22 * 0.004;
												p.x = (float)uVar3 + (float)uVar21 * 0.004;
												pMVar6 = Method_System_Collections_Generic_List<MeshRenderer>_get_Item__;
												pUVar5 =  System_Collections_Generic_List<object>.get_Item(this.rs, B.r, Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
												if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_ZFightScan_TypeInfo);
												}
												p.z = fVar8 + fVar18 * 0.004;
												bVar4 = Wardraft_Dev_ZFightScan.Buried(p,a,pUVar5,pMVar6);
												if (bVar4) {
													return;
												}
												a = 0x0;
												if (this.seen != null) {
													bVar4 = System_Collections_Generic_HashSet<ValueTuple<int,_int>>.Add(this.seen,item,  Method_System_Collections_Generic_HashSet<ValueTuple<int,_int>>_Add__);
													a = (ulong)bVar4;
													if (this.res != null) {
														__this_01 = this.res.hits;
														__this_00 =  func_0x02600c80(Wardraft_Dev_ZFightScan_Hit_TypeInfo);
														System_Object.ctor(__this_00);
														a = 0x0;
														if ((this.rs != null) && (a =  System_Collections_Generic_List<object>.get_Item( this.rs,A.r,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__), __this_00 != null)) {
															__this_00.a = a;
															func_0x026009b8();
															a = 0x0;
															if (this.rs != null) {
																pUVar5 =  System_Collections_Generic_List<object>.get_Item( this.rs,B.r,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
																__this_00.b = pUVar5;
																a =  func_0x026009b8(&__this_00.b,pUVar5);
																__this_00.area = fVar15;
																__this_00.gap = fVar20;
																fVar20 = (A.n).x;
																fVar8 = (A.n).y;
																(__this_00.n).z = (A.n).z;
																(__this_00.n).x = fVar20;
																(__this_00.n).y = fVar8;
																uVar9 = (A.box).m_Center.x;
																uVar10 = (A.box).m_Center.y;
																uVar12 = (B.box).m_Center.x;
																uVar14 = (B.box).m_Center.y;
																fVar20 = (A.box).m_Center.z;
																fVar8 = (B.box).m_Center.z;
																(__this_00.at).x = ((float)uVar9 + (float)uVar12) * 0.5;
																(__this_00.at).y = ((float)uVar10 + (float)uVar14) * 0.5;
																(__this_00.at).z = (fVar20 + fVar8) * 0.5;
																pMVar6 = Method_System_Collections_Generic_List<ZFightScan_Hit>_Add__;
																if (__this_01 != null) {
																	pWVar7 = __this_01._items;
																	__this_01._version = __this_01._version + 1;
																	if (pWVar7 != null) {
																		uVar2 = __this_01._size;
																		if (uVar2 < (uint)pWVar7.Length) {
																			__this_01._size = uVar2 + 1;
																			pWVar7[(int)uVar2] = __this_00;
																			func_0x026009b8(pWVar7.m_Items + (int)uVar2,__this_00);
																			return;
																		}
																		System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
																		return;
																	}
																}
															}
														}
													}
												}
											}
										}
										goto LAB_02b93970;
									}
								}
							}
						}
					}
				}
				return;
			}
		}
		LAB_02b93970:
		ThrowNullReferenceException(a);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ZFightScan.<>c__DisplayClass8_0 // TypeDefIndex: 1593
{
	// Fields
	public Vector3 u; // 0x10
	public Vector3 v; // 0x1C

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Vector2 <Overlap>g__P|0(Vector3 p)
	{
		UnityEngine_Vector2_o UVar1;

		UVar1.x = p.z * (this.u).z + p.x * (this.u).x + p.y * (this.u).y;
		UVar1.y = p.z * (this.v).z + p.x * (this.v).x + p.y * (this.v).y;
		return UVar1;
	}

	internal Rect <Overlap>g__R|1(ZFightScan.Face f)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Rect_o UVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		undefined8 uStack_68;
		undefined1 auStack_60 [16];
		undefined8 uStack_50;
		undefined8 uStack_48;

		auStack_60._8_4_ = 0;
		auStack_60._12_4_ = 0;
		auStack_60._0_8_ = 0x0;
		uStack_48 = 0;
		uStack_50 = 0x0;
		if ((f != null) && (f.tris != null)) {
			System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_80,f.tris, Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
			fVar2 = -3.4028235e+38;
			fVar3 = 3.4028235e+38;
			auStack_60._8_4_ = SStack_80._index;
			auStack_60._12_4_ = SStack_80._version;
			auStack_60._0_8_ = SStack_80._list;
			uStack_48 = uStack_68;
			uStack_50 = SStack_80._current;
			fVar7 = fVar2;
			fVar6 = fVar3;
			while (bVar1 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_60,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar1) {
				fVar5 = (float)uStack_48 * (this.u).z + (float)uStack_50 * (this.u).x + uStack_50._4_4_ * (this.u).y;
				fVar4 = (float)uStack_48 * (this.v).z + (float)uStack_50 * (this.v).x + uStack_50._4_4_ * (this.v).y;
				if (fVar5 <= fVar3) {
					fVar3 = fVar5;
				}
				if (fVar4 <= fVar6) {
					fVar6 = fVar4;
				}
				if (fVar2 <= fVar5) {
					fVar2 = fVar5;
				}
				if (fVar7 <= fVar4) {
					fVar7 = fVar4;
				}
			}
			System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_60,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
			UVar8.m_Width = fVar2 - fVar3;
			UVar8.m_Height = fVar7 - fVar6;
			UVar8.m_YMin = fVar6;
			UVar8.m_XMin = fVar3;
			return UVar8;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Dev
public static class ZFightScan // TypeDefIndex: 1594
{
	// Fields
	private static readonly Collider[] buf; // 0x0

	// Methods

	public static string Path(Transform t, Transform root)
	{
		bool bVar1;
		System_String_o *str2;
		System_String_o *str0;

		if (t != null) {
			str2 = UnityEngine_Object.get_name(t);
			while( true ) {
				t = UnityEngine_Transform.get_parent(t);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,null);
				if (!bVar1) {
					return str2;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(t,root);
				if (!bVar1) {
					return str2;
				}
				if (str2 == null) break;
				if (0x6d < str2._stringLength) {
					return str2;
				}
				if (t == null) break;
				str0 = UnityEngine_Object.get_name(t);
				str2 = System_String.Concat(str0,"/",str2);
			}
		}
		ThrowNullReferenceException();
	}

	private static bool Skip(Transform t, Transform root)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		UnityEngine_Transform_o *this;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		this = t;
		while( true ) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(this,null);
			if (!bVar3) break;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(this,root);
			if (!bVar3) break;
			if (this == null) goto LAB_02b91d78;
			pSVar4 = UnityEngine_Object.get_name(this);
			bVar3 = System_String.op_Equality(pSVar4,"Scenery");
			if (bVar3) {
				return true;
			}
			pSVar4 = UnityEngine_Object.get_name(this);
			bVar3 = System_String.op_Equality(pSVar4,"RefCams");
			if (bVar3) {
				return true;
			}
			this = UnityEngine_Transform.get_parent(this);
		}
		if (t != null) {
			pSVar4 = UnityEngine_Object.get_name(t);
			bVar3 = System_String.op_Equality(pSVar4,"Coil_BarbedWire_L1");
			if (!bVar3) {
				pSVar4 = UnityEngine_Object.get_name(t);
				bVar3 = System_String.op_Equality(pSVar4,"Coil_BarbedWire_L2");
				if (!bVar3) {
					pSVar4 = UnityEngine_Object.get_name(t);
					bVar3 = System_String.op_Equality(pSVar4,"Coil_BarbedWire_L3");
					if (!bVar3) {
						pSVar4 = UnityEngine_Object.get_name(t);
						if (pSVar4 == "Cctv_LedGlow") {
							return true;
						}
						if (pSVar4 == null) {
							return false;
						}
						if ("Cctv_LedGlow" == null) {
							return false;
						}
						if (pSVar4._stringLength == "Cctv_LedGlow"._stringLength) {
							puVar1 = &pSVar4._firstChar;
							puVar2 = &"Cctv_LedGlow"._firstChar;
							lVar9 = (long)pSVar4._stringLength << 1;
							if (puVar1 != puVar2) {
								lVar5 = FUN_04b9ca54(0,0,lVar9,0);
								uVar6 = FUN_04b9ca60(lVar9,0);
								uVar7 = FUN_04b9ca6c(uVar6,0);
								if (7 < uVar7) {
									lVar9 = FUN_04b9ca80(uVar6,8,0);
									while( true ) {
										uVar7 = FUN_04b9ca6c(lVar9,0);
										uVar8 = FUN_04b9ca6c(lVar5,0);
										if (uVar7 <= uVar8) {
											return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
										}
										uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
										if ((uVar7 & 1) != 0) break;
										lVar5 = FUN_04b9ca78(lVar5,8,0);
									}
									return false;
								}
								uVar7 = FUN_04b9ca6c(uVar6,0);
								uVar8 = FUN_04b9ca6c(lVar5,0);
								if (uVar8 < uVar7) {
									do {
										bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
										if (!bVar3) {
											return bVar3;
										}
										lVar5 = FUN_04b9ca78(lVar5,1,0);
										uVar7 = FUN_04b9ca6c(uVar6,0);
										uVar8 = FUN_04b9ca6c(lVar5,0);
									} while (uVar8 < uVar7);
									return bVar3;
								}
							}
							return true;
						}
						return false;
					}
				}
			}
			return true;
		}
		LAB_02b91d78:
		ThrowNullReferenceException();
	}

	public static ZFightScan.Result Scan(Transform root, float tol = 0.002, float minArea = 0.0002)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		System_ValueTuple_int__int__int__o key;
		System_ValueTuple_int__int__int__o key_00;
		System_ValueTuple_int__int__int__int__o key_01;
		System_ValueTuple_int__int__int__int__o key_02;
		System_ValueTuple_object__object__o value;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		Wardraft_Dev_ZFightScan___c__DisplayClass5_0_o *this;
		Wardraft_Dev_ZFightScan_Result_o *__this_00;
		System_Object_array *source;
		System_Func_object__bool__o *__this_01;
		System_Collections_Generic_IEnumerable_TSource__o *source_00;
		System_Collections_Generic_List_MeshRenderer__o *pSVar8;
		System_Collections_Generic_List_ZFightScan_Face__o *pSVar9;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar10;
		UnityEngine_Component_o *pUVar11;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Mesh_o *pUVar12;
		UnityEngine_Vector3_array *pUVar13;
		System_Int32_array *pSVar14;
		UnityEngine_Transform_o *__this_02;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_03;
		Il2CppClass *pIVar15;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSVar16;
		System_Collections_Generic_List_int__o *__this_04;
		Il2CppObject *pIVar17;
		System_Collections_Generic_HashSet_ValueTuple_int__int___o *__this_05;
		MethodInfo *extraout_x1;
		Il2CppClass *__this_06;
		uint uVar18;
		UnityEngine_Vector3_StaticFields *pUVar19;
		ulong uVar20;
		char *pcVar21;
		System_Collections_Generic_List_MeshRenderer__o **ppSVar22;
		ulong uVar23;
		Wardraft_Dev_ZFightScan_Result_o **ppWVar24;
		int iVar25;
		ulong uVar26;
		System_Collections_Generic_List_ZFightScan_Face__o **ppSVar27;
		ulong uVar28;
		float fVar29;
		undefined4 uVar30;
		float fVar31;
		double dVar32;
		undefined1 auVar33 [8];
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		undefined8 uVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		double dVar54;
		undefined8 uVar55;
		float fVar56;
		float fVar57;
		UnityEngine_Vector3_o item;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		undefined1 auVar58 [16];
		undefined1 auVar59 [12];
		undefined1 auStack_1a0 [8];
		Il2CppClass *pIStack_198;
		Il2CppClass *pIStack_190;
		Il2CppClass *pIStack_188;
		Il2CppClass *pIStack_180;
		Il2CppClass *pIStack_178;
		void *pvStack_170;
		void *pvStack_168;
		undefined1 auStack_160 [8];
		undefined8 uStack_158;
		Il2CppClass *pIStack_150;
		undefined1 auStack_140 [8];
		Il2CppClass *pIStack_138;
		Il2CppClass *pIStack_130;
		undefined1 auStack_120 [16];
		int iStack_110;
		undefined1 auStack_108 [16];
		undefined8 uStack_f8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_f0;
		Il2CppClass *pIStack_e8;
		Il2CppClass *pIStack_e0;
		Il2CppClass *pIStack_d8;
		Il2CppClass *pIStack_d0;
		Il2CppClass *pIStack_c8;
		void *pvStack_c0;
		void *pvStack_b8;
		System_ValueTuple_object__object__o SStack_b0;

		SStack_b0.Item1 = 0x0;
		SStack_b0.Item2 = 0x0;
		auStack_108._8_8_ = (void *)0x0;
		uStack_f8._0_4_ = 0;
		uStack_f8._4_4_ = 0;
		auStack_108._0_8_ = 0x0;
		iStack_110 = 0;
		auStack_120._0_8_ = 0x0;
		auStack_120._8_8_ = (void *)0x0;
		auStack_140 = (undefined1  [8])0x0;
		pIStack_138 = 0x0;
		pIStack_130 = 0x0;
		pIStack_c8 = 0x0;
		pIStack_d0 = 0x0;
		pvStack_b8 = (void *)0x0;
		pvStack_c0 = (void *)0x0;
		pIStack_e8 = 0x0;
		pSStack_f0 = 0x0;
		pIStack_d8 = 0x0;
		pIStack_e0 = 0x0;
		auStack_160 = (undefined1  [8])0x0;
		uStack_158._0_4_ = 0;
		uStack_158._4_4_ = 0;
		pIStack_150 = 0x0;
		this =  func_0x02600c80(Wardraft_Dev_ZFightScan_<>c__DisplayClass5_0_TypeInfo,method);
		System_Object.ctor(this);
		if (this != null) {
			this.root = root;
			func_0x026009b8(&this.root,root);
			this.tol = tol;
			this.minArea = minArea;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			auVar58 = func_0x02600c80(Wardraft_Dev_ZFightScan_Result_TypeInfo);
			__this_00 = auVar58._0_8_;
			Wardraft_Dev_ZFightScan_Result.ctor(__this_00,auVar58._8_8_);
			ppWVar24 = &this.res;
			*ppWVar24 = __this_00;
			func_0x026009b8(ppWVar24,__this_00);
			if (this.root != null) {
				source = UnityEngine_Component.GetComponentsInChildren<object>(this.root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
				__this_01 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
				__this_06 = 0x0;
				System_Func<object,_bool>.ctor(__this_01,this, (longlong)Method_Wardraft_Dev_ZFightScan_<>c__DisplayClass5_0_<Scan>b__0__, 0x0);
				source_00 = System_Linq_Enumerable.Where<object>(source, __this_01,  Method_System_Linq_Enumerable_Where<MeshRenderer>__);
				pSVar8 =  System_Linq_Enumerable.ToList<object>(source_00, Method_System_Linq_Enumerable_ToList<MeshRenderer>__);
				ppSVar22 = &this.rs;
				*ppSVar22 = pSVar8;
				func_0x026009b8(ppSVar22,pSVar8);
				if ((*ppSVar22 != null) && (this.res != null)) {
					this.res.renderers = (*ppSVar22)._size;
					pSVar9 =  func_0x02600c80(System_Collections_Generic_List<ZFightScan_Face>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar9,  Method_System_Collections_Generic_List<ZFightScan_Face>__ctor__);
					ppSVar27 = &this.faces;
					*ppSVar27 = pSVar9;
					func_0x026009b8(ppSVar27,pSVar9);
					pSVar10 =  func_0x02600c80(System_Collections_Generic_Dictionary<Mesh,_ValueTuple<Vector3[],_int[]>>_TypeInfo);
					System_Collections_Generic_Dictionary<object,_ValueTuple<object,_object>>.ctor(pSVar10, Method_System_Collections_Generic_Dictionary<Mesh,_ValueTuple<Vector3[],_int[]>>__ctor__);
					pSVar8 = this.rs;
					if (pSVar8 != null) {
						iVar6 = 0;
						while (iVar6 < pSVar8._size) {
							pUVar11 =  System_Collections_Generic_List<object>.get_Item(pSVar8,iVar6,  Method_System_Collections_Generic_List<MeshRenderer>_get_Item__);
							if (pUVar11 == null) goto LAB_02b930b8;
							x =  UnityEngine_Component.GetComponent<object>(pUVar11, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar5 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar5) {
								if (x == null) goto LAB_02b930b8;
								x_00 =  UnityEngine_MeshFilter.get_sharedMesh(x);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar5 = UnityEngine_Object.op_Equality(x_00,null);
								if (!bVar5) {
									pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(x);
									if (pUVar12 == null) goto LAB_02b930b8;
									bVar5 = UnityEngine_Mesh.get_isReadable(pUVar12);
									if (bVar5) {
										pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(x);
										if (pSVar10 == null) goto LAB_02b930b8;
										__this_06 =  Method_System_Collections_Generic_Dictionary<Mesh,_ValueTuple<Vector3[],_int[]>>_TryGetValue__;
										bVar5 = System_Collections_Generic_Dictionary<object,_ValueTuple<object,_object>>.TryGetValue(pSVar10,pUVar12,&SStack_b0,  Method_System_Collections_Generic_Dictionary<Mesh,_ValueTuple<Vector3[],_int[]>>_TryGetValue__);
										if (!bVar5) {
											pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(x);
											if (pUVar12 == null) goto LAB_02b930b8;
											pUVar13 = UnityEngine_Mesh.get_vertices(pUVar12);
											pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(x);
											if (pUVar12 == null) goto LAB_02b930b8;
											pSVar14 = UnityEngine_Mesh.get_triangles(pUVar12);
											auStack_1a0 = (undefined1  [8])0x0;
											pIStack_198 = 0x0;
											System_ValueTuple<object,_object>.ctor(auStack_1a0,&pUVar13.obj, &pSVar14.obj,  Method_System_ValueTuple<Vector3[],_int[]>__ctor__);
											SStack_b0.Item2 = pIStack_198;
											SStack_b0.Item1 = auStack_1a0;
											pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(x);
											value.Item2 = SStack_b0.Item2;
											value.Item1 = SStack_b0.Item1;
											__this_06 = SStack_b0.Item2;
											System_Collections_Generic_Dictionary<object,_ValueTuple<object,_object>>.set_Item(pSVar10,pUVar12,value,  Method_System_Collections_Generic_Dictionary<Mesh,_ValueTuple<Vector3[],_int[]>>_set_Item__);
										}
										if (((*ppSVar22 == null) || (pUVar11 =  System_Collections_Generic_List<object>.get_Item(*ppSVar22, iVar6, Method_System_Collections_Generic_List<MeshRenderer>_get_Item__), pUVar11 == null)) || (__this_02 = UnityEngine_Component.get_transform(pUVar11), __this_02 == null)) goto LAB_02b930b8;
										UnityEngine_Transform.get_localToWorldMatrix(auStack_1a0,__this_02);
										pIStack_e8 = pIStack_198;
										pSStack_f0 = auStack_1a0;
										pIStack_d8 = pIStack_188;
										pIStack_e0 = pIStack_190;
										pIStack_c8 = pIStack_178;
										pIStack_d0 = pIStack_180;
										pvStack_b8 = pvStack_168;
										pvStack_c0 = pvStack_170;
										__this_03 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_ZFightScan_Face>_TypeInfo);
										System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_object>.ctor(__this_03,  Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_ZFightScan_Face>__ctor__);
										if (SStack_b0.Item2 == null) goto LAB_02b930b8;
										uVar18 = 0;
										while (uVar3 = *(uint *)&((Il2CppClass_1 *)&(SStack_b0.Item2).klass).namespaze, (int)uVar18 < (int)uVar3) {
											if (uVar3 <= uVar18) {
		LAB_02b932ac:
												ThrowIndexOutOfRangeException();
											}
											if (SStack_b0.Item1 == null) goto LAB_02b930b8;
											uVar3 = *(uint *)((long)&(((Il2CppClass_1 *)&(SStack_b0.Item2).klass). byval_arg).data + (long)(int)uVar18 * 4);
											if (*(uint *)((long)SStack_b0.Item1 + 0x18) <= uVar3) goto LAB_02b932ac;
											item = UnityEngine_Matrix4x4.MultiplyPoint3x4(&pSStack_f0, * ((int *)((long)SStack_b0.Item1 + 0x20) + (long)(int)uVar3 * 3));
											fVar47 = item.z;
											fVar48 = item.y;
											fVar45 = item.x;
											if (SStack_b0.Item2 == null) goto LAB_02b930b8;
											if (*(uint *)&((Il2CppClass_1 *)&(SStack_b0.Item2).klass).namespaze <= uVar18 + 1) goto LAB_02b932ac;
											if (SStack_b0.Item1 == null) goto LAB_02b930b8;
											uVar3 = *(uint *)((long)&(((Il2CppClass_1 *)&(SStack_b0.Item2).klass). byval_arg).data + (long)(int)(uVar18 + 1) * 4);
											if (*(uint *)((long)SStack_b0.Item1 + 0x18) <= uVar3) goto LAB_02b932ac;
											item_00 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&pSStack_f0, * ((int *)((long)SStack_b0.Item1 + 0x20) + (long)(int)uVar3 * 3));
											fVar36 = item_00.z;
											fVar31 = item_00.y;
											fVar49 = item_00.x;
											if (SStack_b0.Item2 == null) goto LAB_02b930b8;
											if (*(uint *)&((Il2CppClass_1 *)&(SStack_b0.Item2).klass).namespaze <= uVar18 + 2) goto LAB_02b932ac;
											if (SStack_b0.Item1 == null) goto LAB_02b930b8;
											uVar3 = *(uint *)((long)&(((Il2CppClass_1 *)&(SStack_b0.Item2).klass). byval_arg).data + (long)(int)(uVar18 + 2) * 4);
											if (*(uint *)((long)SStack_b0.Item1 + 0x18) <= uVar3) goto LAB_02b932ac;
											item_01 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&pSStack_f0, * ((int *)((long)SStack_b0.Item1 + 0x20) + (long)(int)uVar3 * 3));
											fVar41 = item_01.z;
											fVar35 = item_01.y;
											fVar29 = item_01.x;
											fVar51 = (fVar31 - fVar48) * (fVar41 - fVar47) - (fVar36 - fVar47) * (fVar35 - fVar48);
											fVar56 = (fVar36 - fVar47) * (fVar29 - fVar45) - (fVar49 - fVar45) * (fVar41 - fVar47);
											fVar53 = (fVar49 - fVar45) * (fVar35 - fVar48) - (fVar31 - fVar48) * (fVar29 - fVar45);
											fVar52 = fVar53 * fVar53 + fVar51 * fVar51 + fVar56 * fVar56;
											if (1e-12 <= fVar52) {
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar52 = SQRT(fVar52);
												if (fVar52 <= 1e-05) {
													pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar51 = (pUVar19.zeroVector).x;
													fVar56 = (pUVar19.zeroVector).y;
													fVar53 = (pUVar19.zeroVector).z;
												}
												else {
													fVar51 = fVar51 / fVar52;
													fVar56 = fVar56 / fVar52;
													fVar53 = fVar53 / fVar52;
												}
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												dVar54 = (double)(fVar51 * 500.0);
												dVar32 = (double)func_0x05699b50(dVar54,auStack_1a0);
												if (0.0 <= fVar51 * 500.0) {
													if (dVar32 == 0.5) {
														dVar32 = 1.0;
														goto LAB_02b92684;
													}
													auVar33 = (undefined1  [8])(long)(dVar54 + 0.5);
												}
												else if (dVar32 == -0.5) {
													dVar32 = -1.0;
		LAB_02b92684:
													auVar33 = auStack_1a0;
													if (((long)(double)auStack_1a0 & 1U) != 0) {
														auVar33 = (undefined1  [8])((double)auStack_1a0 + dVar32);
													}
												}
												else {
													auVar33 = (undefined1  [8])(long)(dVar54 + -0.5);
												}
												iVar25 = -0x80000000;
												if ((double)auVar33 != INFINITY) {
													iVar25 = (int)(double)auVar33;
												}
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												dVar54 = (double)(fVar56 * 500.0);
												dVar32 = (double)func_0x05699b50(dVar54,auStack_1a0);
												if (0.0 <= fVar56 * 500.0) {
													if (dVar32 == 0.5) {
														dVar32 = 1.0;
														goto LAB_02b92740;
													}
													auVar33 = (undefined1  [8])(long)(dVar54 + 0.5);
												}
												else if (dVar32 == -0.5) {
													dVar32 = -1.0;
		LAB_02b92740:
													auVar33 = auStack_1a0;
													if (((long)(double)auStack_1a0 & 1U) != 0) {
														auVar33 = (undefined1  [8])((double)auStack_1a0 + dVar32);
													}
												}
												else {
													auVar33 = (undefined1  [8])(long)(dVar54 + -0.5);
												}
												iVar1 = -0x80000000;
												if ((double)auVar33 != INFINITY) {
													iVar1 = (int)(double)auVar33;
												}
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												dVar54 = (double)(fVar53 * 500.0);
												dVar32 = (double)func_0x05699b50(dVar54,auStack_1a0);
												if (0.0 <= fVar53 * 500.0) {
													if (dVar32 == 0.5) {
														dVar32 = 1.0;
														goto LAB_02b92800;
													}
													auVar33 = (undefined1  [8])(long)(dVar54 + 0.5);
												}
												else if (dVar32 == -0.5) {
													dVar32 = -1.0;
		LAB_02b92800:
													auVar33 = auStack_1a0;
													if (((long)(double)auStack_1a0 & 1U) != 0) {
														auVar33 = (undefined1  [8])((double)auStack_1a0 + dVar32);
													}
												}
												else {
													auVar33 = (undefined1  [8])(long)(dVar54 + -0.5);
												}
												iVar2 = -0x80000000;
												if ((double)auVar33 != INFINITY) {
													iVar2 = (int)(double)auVar33;
												}
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar57 = fVar47 * fVar53 + fVar45 * fVar51 + fVar48 * fVar56;
												fVar52 = fVar57 * 2000.0;
												dVar54 = (double)fVar52;
												dVar32 = (double)func_0x05699b50(dVar54,auStack_1a0);
												if (0.0 <= fVar52) {
													if (dVar32 == 0.5) {
														dVar32 = 1.0;
														goto LAB_02b928dc;
													}
													auVar33 = (undefined1  [8])(long)(dVar54 + 0.5);
												}
												else if (dVar32 == -0.5) {
													dVar32 = -1.0;
		LAB_02b928dc:
													auVar33 = auStack_1a0;
													if (((long)(double)auStack_1a0 & 1U) != 0) {
														auVar33 = (undefined1  [8])((double)auStack_1a0 + dVar32);
													}
												}
												else {
													auVar33 = (undefined1  [8])(long)(dVar54 + -0.5);
												}
												iVar7 = -0x80000000;
												if ((double)auVar33 != INFINITY) {
													iVar7 = (int)(double)auVar33;
												}
												System_ValueTuple<int,_int,_int,_int>.ctor((auStack_108 + 8),iVar25,iVar1,iVar2,iVar7,  Method_System_ValueTuple<int,_int,_int,_int>__ctor__);
												if (__this_03 == null) goto LAB_02b930b8;
												key_01.Item3 = (uint)uStack_f8;
												key_01.Item4 = uStack_f8._4_4_;
												key_01.Item1 = auStack_108._8_4_;
												key_01.Item2 = auStack_108._12_4_;
												__this_06 = auStack_108;
												bVar5 = System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_object>.TryGetValue(__this_03,key_01,(Il2CppObject **)__this_06,  Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_ZFightScan_Face>_TryGetValue__);
												if (!bVar5) {
													auVar58 = func_0x02600c80(Wardraft_Dev_ZFightScan_Face_TypeInfo);
													__this_06 = auVar58._0_8_;
													Wardraft_Dev_ZFightScan_Face.ctor(__this_06,auVar58._8_8_);
													if (__this_06 == null) goto LAB_02b930b8;
													*(int *)&(__this_06._1).name = iVar6;
													(((long)&(__this_06._1).name + 4)).x = fVar51;
													*(float *)&(__this_06._1).namespaze = fVar56;
													*(float *)((long)&(__this_06._1).namespaze + 4) = fVar53;
													*(float *)&(__this_06._1).byval_arg.data = fVar57;
													pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
													uVar30 = (pUVar19.zeroVector).x;
													uVar34 = (pUVar19.zeroVector).y;
													fVar52 = (pUVar19.zeroVector).z;
													((((long)&(__this_06._1).byval_arg.data + 4)). m_Center).x = fVar45;
													(__this_06._1).byval_arg.bits = (uint)fVar48;
													*(float *)&(__this_06._1).byval_arg.field_0xc = fVar47;
													(__this_06._1).this_arg.data = (void *)CONCAT44((float)uVar34 * 0.5,(float)uVar30 * 0.5);
													(__this_06._1).this_arg.bits = (uint)(fVar52 * 0.5);
													key_02.Item3 = (uint)uStack_f8;
													key_02.Item4 = uStack_f8._4_4_;
													key_02.Item1 = auStack_108._8_4_;
													key_02.Item2 = auStack_108._12_4_;
													auStack_108._0_8_ = __this_06;
													System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_object>.set_Item(__this_03,key_02,__this_06,  Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_ZFightScan_Face>_set_Item__);
												}
												pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
												if ((auStack_108._0_8_ == null) || (pIVar15 = ((Il2CppClass_1 *)auStack_108._0_8_).element_class, pIVar15 == null)) goto LAB_02b930b8;
												pUVar13 = (pIVar15._1).name;
												*(int *)((long)&(pIVar15._1).namespaze + 4) = *(int *)((long)&(pIVar15._1).namespaze + 4) + 1;
												if (pUVar13 == null) goto LAB_02b930b8;
												uVar3 = *(uint *)&(pIVar15._1).namespaze;
												if (uVar3 < (uint)pUVar13.Length) {
													*(uint *)&(pIVar15._1).namespaze = uVar3 + 1;
													pUVar13[(int)uVar3].x = fVar45;
													pUVar13[(int)uVar3].y = fVar48;
													pUVar13[(int)uVar3].z = fVar47;
												}
												else {
													System_Collections_Generic_List<Vector3>.AddWithResize(pIVar15,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
												}
												pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
												if ((auStack_108._0_8_ == null) || (pIVar15 = ((Il2CppClass_1 *)auStack_108._0_8_).element_class, pIVar15 == null)) goto LAB_02b930b8;
												pUVar13 = (pIVar15._1).name;
												*(int *)((long)&(pIVar15._1).namespaze + 4) = *(int *)((long)&(pIVar15._1).namespaze + 4) + 1;
												if (pUVar13 == null) goto LAB_02b930b8;
												uVar3 = *(uint *)&(pIVar15._1).namespaze;
												if (uVar3 < (uint)pUVar13.Length) {
													*(uint *)&(pIVar15._1).namespaze = uVar3 + 1;
													pUVar13[(int)uVar3].x = fVar49;
													pUVar13[(int)uVar3].y = fVar31;
													pUVar13[(int)uVar3].z = fVar36;
												}
												else {
													System_Collections_Generic_List<Vector3>.AddWithResize(pIVar15,item_00, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
												}
												pMVar4 = Method_System_Collections_Generic_List<Vector3>_Add__;
												if ((auStack_108._0_8_ == null) || (pIVar15 = ((Il2CppClass_1 *)auStack_108._0_8_).element_class, pIVar15 == null)) goto LAB_02b930b8;
												pUVar13 = (pIVar15._1).name;
												*(int *)((long)&(pIVar15._1).namespaze + 4) = *(int *)((long)&(pIVar15._1).namespaze + 4) + 1;
												if (pUVar13 == null) goto LAB_02b930b8;
												uVar3 = *(uint *)&(pIVar15._1).namespaze;
												if (uVar3 < (uint)pUVar13.Length) {
													*(uint *)&(pIVar15._1).namespaze = uVar3 + 1;
													pUVar13[(int)uVar3].x = fVar29;
													pUVar13[(int)uVar3].y = fVar35;
													pUVar13[(int)uVar3].z = fVar41;
												}
												else {
													System_Collections_Generic_List<Vector3>.AddWithResize(pIVar15,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
												}
												if (auStack_108._0_8_ == null) goto LAB_02b930b8;
												fVar56 = (( ((long)&(((Il2CppClass_1 *)auStack_108._0_8_).byval_arg).data + 4)) .m_Center).x;
												fVar57 = (float)(((Il2CppClass_1 *)auStack_108._0_8_).byval_arg).bits;
												fVar42 = *(float *)&(((Il2CppClass_1 *)auStack_108._0_8_).byval_arg). field_0xc;
												fVar43 = *(float *)&(((Il2CppClass_1 *)auStack_108._0_8_).this_arg).data;
												fVar44 = *(float *)((long)&(((Il2CppClass_1 *)auStack_108._0_8_).this_arg). data + 4);
												fVar46 = (float)(((Il2CppClass_1 *)auStack_108._0_8_).this_arg).bits;
												fVar51 = fVar56 - fVar43;
												fVar52 = fVar57 - fVar44;
												fVar53 = fVar42 - fVar46;
												fVar56 = fVar56 + fVar43;
												if (fVar45 <= fVar51) {
													fVar51 = fVar45;
												}
												fVar57 = fVar57 + fVar44;
												if (fVar48 <= fVar52) {
													fVar52 = fVar48;
												}
												fVar42 = fVar42 + fVar46;
												if (fVar47 <= fVar53) {
													fVar53 = fVar47;
												}
												if (fVar56 <= fVar45) {
													fVar56 = fVar45;
												}
												if (fVar57 <= fVar48) {
													fVar57 = fVar48;
												}
												if (fVar42 <= fVar47) {
													fVar42 = fVar47;
												}
												fVar56 = (fVar56 - fVar51) * 0.5;
												fVar57 = (fVar57 - fVar52) * 0.5;
												fVar42 = (fVar42 - fVar53) * 0.5;
												fVar48 = (fVar51 + fVar56) - fVar56;
												fVar56 = fVar56 + fVar51 + fVar56;
												fVar47 = (fVar52 + fVar57) - fVar57;
												fVar57 = fVar57 + fVar52 + fVar57;
												fVar45 = (fVar53 + fVar42) - fVar42;
												if (fVar49 <= fVar48) {
													fVar48 = fVar49;
												}
												fVar42 = fVar42 + fVar53 + fVar42;
												if (fVar31 <= fVar47) {
													fVar47 = fVar31;
												}
												if (fVar36 <= fVar45) {
													fVar45 = fVar36;
												}
												if (fVar56 <= fVar49) {
													fVar56 = fVar49;
												}
												if (fVar57 <= fVar31) {
													fVar57 = fVar31;
												}
												if (fVar42 <= fVar36) {
													fVar42 = fVar36;
												}
												fVar31 = (fVar56 - fVar48) * 0.5;
												fVar36 = (fVar57 - fVar47) * 0.5;
												fVar52 = (fVar42 - fVar45) * 0.5;
												fVar49 = (fVar48 + fVar31) - fVar31;
												fVar31 = fVar31 + fVar48 + fVar31;
												fVar48 = (fVar47 + fVar36) - fVar36;
												fVar36 = fVar36 + fVar47 + fVar36;
												fVar47 = (fVar45 + fVar52) - fVar52;
												if (fVar29 <= fVar49) {
													fVar49 = fVar29;
												}
												fVar52 = fVar52 + fVar45 + fVar52;
												if (fVar35 <= fVar48) {
													fVar48 = fVar35;
												}
												if (fVar41 <= fVar47) {
													fVar47 = fVar41;
												}
												if (fVar31 <= fVar29) {
													fVar31 = fVar29;
												}
												if (fVar36 <= fVar35) {
													fVar36 = fVar35;
												}
												if (fVar52 <= fVar41) {
													fVar52 = fVar41;
												}
												fVar45 = (fVar31 - fVar49) * 0.5;
												fVar31 = (fVar36 - fVar48) * 0.5;
												fVar36 = (fVar52 - fVar47) * 0.5;
												*(float *)((long)&(((Il2CppClass_1 *)auStack_108._0_8_).this_arg).data + 4) = fVar31;
												(((Il2CppClass_1 *)auStack_108._0_8_).this_arg).bits = (uint)fVar36;
												(( ((long)&(((Il2CppClass_1 *)auStack_108._0_8_).byval_arg).data + 4)). m_Center).x = fVar49 + fVar45;
												(((Il2CppClass_1 *)auStack_108._0_8_).byval_arg).bits = (uint)(fVar48 + fVar31);
												*(float *)&(((Il2CppClass_1 *)auStack_108._0_8_).byval_arg).field_0xc = fVar47 + fVar36;
												*(float *)&(((Il2CppClass_1 *)auStack_108._0_8_).this_arg).data = fVar45;
											}
											uVar18 = uVar18 + 3;
											if (SStack_b0.Item2 == null) goto LAB_02b930b8;
										}
										if (__this_03 == null) goto LAB_02b930b8;
										pSVar9 = *ppSVar27;
										pSVar16 = System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_object>.get_Values(__this_03,  Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int,_int>,_ZFightScan_Face>_get_Values__);
										if (pSVar9 == null) goto LAB_02b930b8;
										System_Collections_Generic_List<object>.AddRange(pSVar9, pSVar16,  Method_System_Collections_Generic_List<ZFightScan_Face>_AddRange__);
									}
								}
							}
							pSVar8 = *ppSVar22;
							iVar6 = iVar6 + 1;
							if (pSVar8 == null) goto LAB_02b930b8;
						}
						if ((*ppSVar27 != null) && (*ppWVar24 != null)) {
							(*ppWVar24).faces = (*ppSVar27)._size;
							pSVar10 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_List<int>>_TypeInfo);
							System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_object>.ctor(pSVar10, Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_List<int>>__ctor__);
							__this_04 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
							System_Collections_Generic_List<int>.ctor(__this_04, Method_System_Collections_Generic_List<int>__ctor__);
							pSVar9 = *ppSVar27;
							if (pSVar9 != null) {
								iVar6 = 0;
								uVar50 = NEON_fmov(0x41c00000,4);
								goto LAB_02b92dc4;
							}
						}
					}
				}
			}
		}
		goto LAB_02b930b8;
		while( true ) {
			pIVar17 = System_Collections_Generic_List<object>.get_Item(pSVar9,iVar6,  Method_System_Collections_Generic_List<ZFightScan_Face>_get_Item__);
			pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
			if (pIVar17 == null) break;
			fVar45 = SUB84(pIVar17[3].klass,0);
			fVar48 = (float)((ulong)pIVar17[3].klass >> 0x20);
			if (((float)uVar50 < fVar45 + fVar45 || (float)((ulong)uVar50 >> 0x20) < fVar48 + fVar48) || (fVar47 = *(float *)&pIVar17[3].monitor, 24.0 < fVar47 + fVar47)) {
				if (__this_04 == null) break;
				pSVar14 = __this_04._items;
				__this_04._version = __this_04._version + 1;
				if (pSVar14 == null) break;
				uVar18 = __this_04._size;
				if (uVar18 < (uint)pSVar14.Length) {
					__this_04._size = uVar18 + 1;
					pSVar14[(int)uVar18] = iVar6;
				}
				else {
					System_Collections_Generic_List<int>.AddWithResize(__this_04,iVar6, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
			}
			else {
				uVar55 = *(undefined8 *)((long)&pIVar17[2].klass + 4);
				fVar49 = *(float *)((long)&pIVar17[2].monitor + 4);
				fVar31 = this.tol;
				fVar29 = (float)uVar55;
				fVar52 = (float)((ulong)uVar55 >> 0x20);
				pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar37 = (pUVar19.oneVector).x;
				uVar39 = (pUVar19.oneVector).y;
				fVar36 = ((fVar52 - fVar48) - (float)uVar39 * fVar31) * 0.5;
				auVar58 = func_0x02b9d020(CONCAT44(fVar36,((fVar29 - fVar45) - (float)uVar37 * fVar31) * 0.5), fVar36,((fVar49 - fVar47) - (pUVar19.oneVector).z * fVar31) * 0.5,0);
				uVar28 = auVar58._0_8_;
				fVar31 = this.tol;
				pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar38 = (pUVar19.oneVector).x;
				uVar40 = (pUVar19.oneVector).y;
				fVar48 = (fVar52 + fVar48 + (float)uVar40 * fVar31) * 0.5;
				auVar59 = func_0x02b9d020(CONCAT44(fVar48,(fVar29 + fVar45 + (float)uVar38 * fVar31) * 0.5), fVar48,(fVar49 + fVar47 + (pUVar19.oneVector).z * fVar31) * 0.5,0);
				if (auVar58._0_4_ <= auVar59._0_4_) {
					uVar20 = uVar28 >> 0x20;
					do {
						uVar18 = auVar58._4_4_;
						uVar23 = uVar20;
						while ((int)uVar18 <= auVar59._4_4_) {
							uVar18 = auVar58._8_4_;
							uVar26 = auVar58._8_8_ & 0xffffffff;
							while ((int)uVar18 <= auVar59._8_4_) {
								System_ValueTuple<int,_int,_int>.ctor((auStack_120 + 8),(int)uVar28, (int)uVar23,(int)uVar26, Method_System_ValueTuple<int,_int,_int>__ctor__);
								if (pSVar10 == null) goto LAB_02b930b8;
								key.Item3 = iStack_110;
								key.Item1 = auStack_120._8_4_;
								key.Item2 = auStack_120._12_4_;
								__this_06 = auStack_120;
								bVar5 = System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_object>.TryGetValue(pSVar10,key,(Il2CppObject **)__this_06,  Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_List<int>>_TryGetValue__);
								if (!bVar5) {
									key_00.Item3 = iStack_110;
									key_00.Item1 = auStack_120._8_4_;
									key_00.Item2 = auStack_120._12_4_;
									__this_06 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(__this_06, Method_System_Collections_Generic_List<int>__ctor__);
									auStack_120._0_8_ = __this_06;
									System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_object>.set_Item(pSVar10,key_00,__this_06,  Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_List<int>>_set_Item__);
								}
								pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
								if (auStack_120._0_8_ == null) goto LAB_02b930b8;
								pcVar21 = ((Il2CppClass_1 *)auStack_120._0_8_).name;
								*(int *)((long)&((Il2CppClass_1 *)auStack_120._0_8_).namespaze + 4) = (int)*(float *)((long)&((Il2CppClass_1 *)auStack_120._0_8_).namespaze + 4) + 1;
								if (pcVar21 == (char *)0x0) goto LAB_02b930b8;
								fVar45 = *(float *)&((Il2CppClass_1 *)auStack_120._0_8_).namespaze;
								if ((uint)fVar45 < (uint)*(float *)(pcVar21 + 0x18)) {
									*(uint *)&((Il2CppClass_1 *)auStack_120._0_8_).namespaze = (int)fVar45 + 1;
									*(int *)(pcVar21 + (long)(int)fVar45 * 4 + 0x20) = iVar6;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(auStack_120._0_8_,iVar6, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								}
								uVar18 = (int)uVar26 + 1;
								uVar26 = (ulong)uVar18;
							}
							uVar18 = (int)uVar23 + 1;
							uVar23 = (ulong)uVar18;
						}
						uVar18 = (int)uVar28 + 1;
						uVar28 = (ulong)uVar18;
					} while ((int)uVar18 <= auVar59._0_4_);
				}
			}
			iVar6 = iVar6 + 1;
			pSVar9 = *ppSVar27;
			if (pSVar9 == null) break;
		LAB_02b92dc4:
			if (pSVar9._size <= iVar6) {
				__this_05 =  func_0x02600c80(System_Collections_Generic_HashSet<ValueTuple<int,_int>>_TypeInfo);
				System_Collections_Generic_HashSet<ValueTuple<int,_int>>.ctor(__this_05,  Method_System_Collections_Generic_HashSet<ValueTuple<int,_int>>__ctor__);
				this.seen = __this_05;
				func_0x026009b8(&this.seen,__this_05);
				if ((pSVar10 != null) && (pSVar16 = System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_object>.get_Values(pSVar10, Method_System_Collections_Generic_Dictionary<ValueTuple<int,_int,_int>,_List<int>>_get_Values__), pSVar16 != null)) {
					System_Collections_Generic_Dictionary_ValueCollection<ValueTuple<int,_int,_int>,_object>.GetEnumerator(auStack_1a0,pSVar16,  Method_System_Collections_Generic_Dictionary_ValueCollection<ValueTuple<int,_int,_int>,_List<int>>_GetEnumerator__);
					pIStack_138 = pIStack_198;
					auStack_140 = auStack_1a0;
					pIStack_130 = pIStack_190;
					while (bVar5 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<ValueTuple<int,_int,_int>,_object>.MoveNext(auStack_140,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<ValueTuple<int,_int,_int>,_List<int>>_MoveNext__), pIVar15 = pIStack_130, bVar5) {
						iVar6 = *(int *)&(pIStack_130._1).namespaze;
						if (0 < iVar6) {
							iVar25 = 0;
							do {
								iVar1 = iVar25 + 1;
								iVar2 = iVar1;
								if (iVar1 < iVar6) {
									do {
										iVar6 = System_Collections_Generic_List<int>.get_Item(pIVar15,iVar25,  Method_System_Collections_Generic_List<int>_get_Item__);
										iVar7 = System_Collections_Generic_List<int>.get_Item(pIVar15,iVar2,  Method_System_Collections_Generic_List<int>_get_Item__);
										Wardraft_Dev_ZFightScan_<>c__DisplayClass5_0.<Scan>g__Test_1(this,iVar6,iVar7,__this_06);
										iVar6 = *(int *)&(pIVar15._1).namespaze;
										iVar2 = iVar2 + 1;
									} while (iVar2 < iVar6);
								}
								iVar25 = iVar1;
							} while (iVar1 < iVar6);
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<ValueTuple<int,_int,_int>,_object>.Dispose(auStack_140,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<ValueTuple<int,_int,_int>,_List<int>>_Dispose__);
					if (__this_04 != null) {
						System_Collections_Generic_List<int>.GetEnumerator(auStack_1a0,__this_04,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
						uStack_158 = pIStack_198;
						auStack_160 = auStack_1a0;
						pIStack_150 = pIStack_190;
						while( true ) {
							bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_160,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
							if (!bVar5) {
								System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_160,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
								return *ppWVar24;
							}
							pSVar9 = *ppSVar27;
							if (pSVar9 == null) break;
							iVar25 = (int)pIStack_150;
							iVar6 = 0;
							while (iVar6 < pSVar9._size) {
								if (iVar25 != iVar6) {
									Wardraft_Dev_ZFightScan_<>c__DisplayClass5_0.<Scan>g__Test_1(this,iVar25,iVar6,__this_06);
									pSVar9 = *ppSVar27;
								}
								iVar6 = iVar6 + 1;
								if (pSVar9 == null) goto LAB_02b9325c;
							}
						}
		LAB_02b9325c:
						ThrowNullReferenceException();
					}
				}
				break;
			}
		}
		LAB_02b930b8:
		ThrowNullReferenceException();
	}

	private static bool Buried(Vector3 p, Renderer a, Renderer b)
	{
		bool bVar1;
		uint uVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Collider_array *pUVar5;
		uint uVar6;
		bool bVar7;

		if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar5 = Wardraft_Dev_ZFightScan.buf;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		uVar2 = UnityEngine_Physics.OverlapSphereNonAlloc(p,0.0015,pUVar5,-1,1);
		if ((int)uVar2 < 1) {
			bVar7 = false;
		}
		else {
			uVar6 = 0;
			bVar7 = true;
			do {
				if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar5 = Wardraft_Dev_ZFightScan.buf;
				if (pUVar5 == null) {
		LAB_02b93bac:
					ThrowNullReferenceException();
				}
				if ((uint)pUVar5.Length <= uVar6) {
		LAB_02b93bb0:
					ThrowIndexOutOfRangeException();
				}
				if ((pUVar5[(int)uVar6] == null) || (pUVar3 =  UnityEngine_Component.get_gameObject(pUVar5[(int)uVar6]), a == null)) goto LAB_02b93bac;
				pUVar4 =  UnityEngine_Component.get_gameObject(a);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,pUVar4);
				if (bVar1) {
					if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar5 = Wardraft_Dev_ZFightScan.buf;
					if (pUVar5 == null) goto LAB_02b93bac;
					if ((uint)pUVar5.Length <= uVar6) goto LAB_02b93bb0;
					if ((pUVar5[(int)uVar6] == null) || (pUVar3 =  UnityEngine_Component.get_gameObject(pUVar5[(int)uVar6]), b == null)) goto LAB_02b93bac;
					pUVar4 =  UnityEngine_Component.get_gameObject(b);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar3,pUVar4);
					if (bVar1) {
						return bVar7;
					}
				}
				uVar6 = uVar6 + 1;
				bVar7 = (int)uVar6 < (int)uVar2;
			} while (uVar2 != uVar6);
		}
		return bVar7;
	}

	private static float Overlap(ZFightScan.Face A, ZFightScan.Face B, out Vector3 sample)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		bool bVar3;
		Wardraft_Dev_ZFightScan___c__DisplayClass8_0_o *this;
		System_Func_Vector3__Vector2__o *pSVar4;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar5;
		UnityEngine_Vector2_array *t;
		UnityEngine_Vector2_array *t_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar6;
		UnityEngine_Vector3_o *method_00;
		UnityEngine_Vector3_o *pUVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		System_Collections_Generic_List_Vector3__o *pSVar9;
		int iVar10;
		int iVar11;
		int iVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		undefined4 uVar18;
		float fVar19;
		float fVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector2_o q;
		UnityEngine_Vector2_o q_00;
		UnityEngine_Rect_o UVar27;
		UnityEngine_Rect_o UVar28;

		method_00 = sample;
		this =  func_0x02600c80(Wardraft_Dev_ZFightScan_<>c__DisplayClass8_0_TypeInfo);
		System_Object.ctor(this);
		if (A != null) {
			fVar19 = (A.box).m_Center.y;
			fVar15 = (A.box).m_Center.z;
			sample.x = (A.box).m_Center.x;
			sample.y = fVar19;
			sample.z = fVar15;
			uVar16 = (A.n).x;
			uVar18 = (A.n).y;
			fVar19 = (A.n).z;
			if (0.9 <= ABS((float)uVar18)) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar7 = &pUVar8.rightVector;
				pUVar1 = &pUVar8.rightVector;
				pUVar2 = &pUVar8.rightVector;
			}
			else {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				pUVar7 = &pUVar8.upVector;
				pUVar1 = &pUVar8.upVector;
				pUVar2 = &pUVar8.upVector;
			}
			fVar17 = pUVar1.y;
			fVar20 = pUVar7.x;
			fVar15 = pUVar2.z;
			fVar26 = (float)uVar18 * fVar15 - fVar19 * fVar17;
			fVar25 = fVar19 * fVar20 - fVar15 * (float)uVar16;
			fVar15 = fVar17 * (float)uVar16 - (float)uVar18 * fVar20;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar17 = SQRT(fVar15 * fVar15 + fVar26 * fVar26 + fVar25 * fVar25);
			if (fVar17 <= 1e-05) {
				pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar26 = (pUVar8.zeroVector).x;
				fVar25 = (pUVar8.zeroVector).y;
				fVar15 = (pUVar8.zeroVector).z;
			}
			else {
				fVar26 = fVar26 / fVar17;
				fVar25 = fVar25 / fVar17;
				fVar15 = fVar15 / fVar17;
			}
			if (this != null) {
				(this.u).x = fVar26;
				(this.u).y = fVar25;
				(this.u).z = fVar15;
				(this.v).x = (float)uVar18 * fVar15 - fVar19 * fVar25;
				(this.v).y = fVar19 * fVar26 - (float)uVar16 * fVar15;
				(this.v).z = (float)uVar16 * fVar25 - (float)uVar18 * fVar26;
				UVar27 = Wardraft_Dev_ZFightScan_<>c__DisplayClass8_0.<Overlap>g__R_1(this,A,method_00);
				fVar15 = UVar27.m_YMin;
				fVar17 = UVar27.m_XMin;
				UVar28 = Wardraft_Dev_ZFightScan_<>c__DisplayClass8_0.<Overlap>g__R_1(this,B,method_00);
				fVar25 = UVar28.m_YMin;
				fVar26 = UVar28.m_XMin;
				fVar20 = UVar27.m_Width + fVar17;
				fVar24 = UVar28.m_Width + fVar26;
				if (fVar17 <= fVar26) {
					fVar17 = fVar26;
				}
				if (fVar24 <= fVar20) {
					fVar20 = fVar24;
				}
				fVar20 = fVar20 - fVar17;
				fVar26 = fVar15;
				if (fVar15 <= fVar25) {
					fVar26 = fVar25;
				}
				fVar24 = 0.0;
				if (0.005 <= fVar20) {
					fVar15 = UVar27.m_Height + fVar15;
					fVar25 = UVar28.m_Height + fVar25;
					if (fVar25 <= fVar15) {
						fVar15 = fVar25;
					}
					fVar15 = fVar15 - fVar26;
					if (0.005 <= fVar15) {
						pSVar9 = A.tris;
						pSVar4 =  func_0x02600c80(System_Func<Vector3,_Vector2>_TypeInfo);
						System_Func<Vector3,_Vector2>.ctor(pSVar4,this, (longlong)Method_Wardraft_Dev_ZFightScan_<>c__DisplayClass8_0_<Overlap>g__P_0__,null);
						pSVar5 = System_Linq_Enumerable.Select<Vector3,_Vector2>(pSVar9, pSVar4,  Method_System_Linq_Enumerable_Select<Vector3,_Vector2>__);
						t = System_Linq_Enumerable.ToArray<Vector2>(pSVar5, Method_System_Linq_Enumerable_ToArray<Vector2>__);
						if (B == null) goto LAB_02b940bc;
						pSVar9 = B.tris;
						pSVar4 =  func_0x02600c80(System_Func<Vector3,_Vector2>_TypeInfo);
						System_Func<Vector3,_Vector2>.ctor(pSVar4,this, (longlong)Method_Wardraft_Dev_ZFightScan_<>c__DisplayClass8_0_<Overlap>g__P_0__,null);
						pSVar5 = System_Linq_Enumerable.Select<Vector3,_Vector2>(pSVar9, pSVar4,  Method_System_Linq_Enumerable_Select<Vector3,_Vector2>__);
						t_00 = System_Linq_Enumerable.ToArray<Vector2>(pSVar5, Method_System_Linq_Enumerable_ToArray<Vector2>__);
						iVar10 = 0;
						iVar11 = 0;
						pMVar6 = extraout_x1;
						do {
							fVar24 = ((float)iVar11 + 0.5) / 12.0;
							fVar25 = fVar24;
							if (1.0 < fVar24) {
								fVar25 = 1.0;
							}
							if (fVar24 < 0.0) {
								fVar25 = 0.0;
							}
							iVar12 = 0;
							q.x = fVar17 + fVar20 * fVar25;
							do {
								fVar24 = ((float)iVar12 + 0.5) / 12.0;
								fVar25 = fVar24;
								if (1.0 < fVar24) {
									fVar25 = 1.0;
								}
								if (fVar24 < 0.0) {
									fVar25 = 0.0;
								}
								if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar6 = extraout_x1_00;
								}
								q.y = fVar26 + fVar15 * fVar25;
								bVar3 = Wardraft_Dev_ZFightScan.InAny(t,q,pMVar6);
								pMVar6 = extraout_x1_01;
								if (bVar3) {
									if ((Wardraft_Dev_ZFightScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar6 = extraout_x1_02;
									}
									q_00.y = q.y;
									q_00.x = q.x;
									bVar3 = Wardraft_Dev_ZFightScan.InAny(t_00,q_00,pMVar6);
									pMVar6 = extraout_x1_03;
									if (bVar3) {
										if (iVar10 == 0) {
											uVar13 = (this.v).x;
											uVar14 = (this.v).y;
											uVar21 = (this.u).x;
											uVar22 = (this.u).y;
											fVar25 = (this.v).z;
											fVar24 = (this.u).z;
											fVar23 = A.d;
											sample.x = q.x * (float)uVar21 + (float)uVar13 * q.y + (float)uVar16 * fVar23;
											sample.y = q.x * (float)uVar22 + (float)uVar14 * q.y + (float)uVar18 * fVar23;
											sample.z = q.x * fVar24 + q.y * fVar25 + fVar19 * fVar23;
										}
										iVar10 = iVar10 + 1;
									}
								}
								iVar12 = iVar12 + 1;
							} while (iVar12 != 0xc);
							iVar11 = iVar11 + 1;
						} while (iVar11 != 0xc);
						fVar24 = fVar15 * fVar20 * ((float)iVar10 / 144.0);
					}
				}
				return fVar24;
			}
		}
		LAB_02b940bc:
		ThrowNullReferenceException();
	}

	private static bool InAny(Vector2[] t, Vector2 q)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		bool bVar4;
		uint uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;

		fVar7 = q.y;
		fVar6 = q.x;
		uVar2 = (uint)t.Length;
		bVar4 = 0 < (int)uVar2;
		if (0 < (int)uVar2) {
			uVar5 = 2;
			do {
				uVar3 = uVar5 - 2;
				fVar8 = t[(int)uVar3].x;
				fVar10 = t[(int)uVar3].y;
				fVar11 = t[(int)uVar5].x;
				fVar12 = t[(int)uVar5].y;
				fVar13 = t[(int)(uVar5 - 1)].x;
				fVar14 = t[(int)(uVar5 - 1)].y;
				fVar9 = (fVar6 - fVar13) * (fVar10 - fVar14) - (fVar8 - fVar13) * (fVar7 - fVar14);
				fVar13 = (fVar6 - fVar11) * (fVar14 - fVar12) - (fVar13 - fVar11) * (fVar7 - fVar12);
				fVar8 = (fVar6 - fVar8) * (fVar12 - fVar10) - (fVar7 - fVar10) * (fVar11 - fVar8);
				if ((0.0 <= fVar9 && 0.0 <= fVar13) && 0.0 <= fVar8) {
					return bVar4;
				}
				if ((fVar8 == 0.0 || 0.0 > fVar8) && ((fVar13 == 0.0 || 0.0 > fVar13) && (fVar9 == 0.0 || 0.0 > fVar9))) {
					return bVar4;
				}
				iVar1 = uVar5 + 1;
				uVar5 = uVar5 + 3;
				bVar4 = iVar1 < (int)uVar2;
			} while (iVar1 < (int)uVar2);
		}
		return bVar4;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Collider_array *pUVar4;
		Wardraft_Dev_ZFightScan_StaticFields *pWVar5;

		pUVar4 = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x10);
		Wardraft_Dev_ZFightScan.buf = pUVar4;
		pWVar5 = Wardraft_Dev_ZFightScan_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

