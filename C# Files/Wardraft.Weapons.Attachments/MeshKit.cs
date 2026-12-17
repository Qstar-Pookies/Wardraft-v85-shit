// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct MeshKit.<>c__DisplayClass14_0 // TypeDefIndex: 176
{
	// Fields
	public int ax; // 0x0
}

// Namespace: Wardraft.Weapons.Attachments
public sealed class MeshKit // TypeDefIndex: 177
{
	// Fields
	public readonly List<Vector3> v; // 0x10
	public readonly List<Vector3> n; // 0x18
	public readonly List<Vector2> uv; // 0x20
	public readonly List<int> t; // 0x28
	public Matrix4x4 m; // 0x30
	public const int Cells = 8;
	public bool atlas; // 0x70
	public static readonly int[] AtlasSwatch; // 0x0
	public const float SwatchMeters = 0.1;
	private const float Pad = 0.0234375;
	private int faceSeed; // 0x74
	private readonly List<int> cells; // 0x78

	// Properties
	public int TriCount { get; }

	// Methods

	public static Vector2 Cell(int c)
	{
		UnityEngine_Vector2_o UVar1;

		UVar1.x = ((float)c + 0.5) * 0.125;
		UVar1.y = 0.5;
		return UVar1;
	}

	private int V(Vector3 p, Vector3 nn, int cell)
	{
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_int__o *__this_00;
		UnityEngine_Vector3_array *pUVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Vector2_array *pUVar6;
		System_Int32_array *pSVar7;
		System_Collections_Generic_List_Vector3__o *pSVar8;
		System_Collections_Generic_List_Vector2__o *__this_01;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector2_o item;

		pSVar8 = this.v;
		UVar13 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&this.m,p);
		pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if (pSVar8 != null) {
			pUVar4 = pSVar8._items;
			pSVar8._version = pSVar8._version + 1;
			if (pUVar4 != null) {
				uVar2 = pSVar8._size;
				if (uVar2 < (uint)pUVar4.Length) {
					pSVar8._size = uVar2 + 1;
					pUVar4[(int)uVar2].x = UVar13.x;
					pUVar4[(int)uVar2].y = UVar13.y;
					pUVar4[(int)uVar2].z = UVar13.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,UVar13, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pSVar8 = this.n;
				UVar13 = UnityEngine_Matrix4x4.MultiplyVector(&this.m,nn);
				fVar12 = UVar13.z;
				fVar10 = UVar13.y;
				fVar9 = UVar13.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar11 = SQRT(fVar12 * fVar12 + fVar9 * fVar9 + fVar10 * fVar10);
				if (fVar11 <= 1e-05) {
					pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar9 = (pUVar5.zeroVector).x;
					fVar10 = (pUVar5.zeroVector).y;
					fVar12 = (pUVar5.zeroVector).z;
				}
				else {
					fVar9 = fVar9 / fVar11;
					fVar10 = fVar10 / fVar11;
					fVar12 = fVar12 / fVar11;
				}
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (pSVar8 != null) {
					pUVar4 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pUVar4 != null) {
						uVar2 = pSVar8._size;
						if (uVar2 < (uint)pUVar4.Length) {
							pSVar8._size = uVar2 + 1;
							pUVar4[(int)uVar2].x = fVar9;
							pUVar4[(int)uVar2].y = fVar10;
							pUVar4[(int)uVar2].z = fVar12;
						}
						else {
							UVar13.y = fVar10;
							UVar13.x = fVar9;
							UVar13.z = fVar12;
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,UVar13, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						__this_01 = this.uv;
						iVar1 = cell;
						if (6 < cell) {
							iVar1 = 7;
						}
						if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
						if (__this_01 != null) {
							pUVar6 = __this_01._items;
							__this_01._version = __this_01._version + 1;
							if (pUVar6 != null) {
								uVar2 = __this_01._size;
								item.x = ((float)iVar1 + 0.5) * 0.125;
								if (uVar2 < (uint)pUVar6.Length) {
									__this_01._size = uVar2 + 1;
									pUVar6[(int)uVar2].x = item.x;
									pUVar6[(int)uVar2].y = 0.5;
								}
								else {
									item.y = 0.5;
									System_Collections_Generic_List<Vector2>.AddWithResize(__this_01,item, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
								__this_00 = this.cells;
								if (__this_00 != null) {
									pSVar7 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar7 != null) {
										uVar2 = __this_00._size;
										if (uVar2 < (uint)pSVar7.Length) {
											__this_00._size = uVar2 + 1;
											pSVar7[(int)uVar2] = cell;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(__this_00,cell, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
										if (this.v != null) {
											return this.v._size + -1;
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

	private void ProjectFace(int first)
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		uint uVar4;
		long lVar5;
		uint uVar6;
		System_Collections_Generic_List_Vector3__o *pSVar7;
		long lVar8;
		System_Int32_array *pSVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		float *pfVar11;
		int iVar12;
		int iVar13;
		System_Collections_Generic_List_Vector2__o *__this_00;
		System_Int32_array *pSVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector2_o value;

		if (this.atlas == false) {
			return;
		}
		pSVar7 = this.v;
		if (pSVar7 != null) {
			if (pSVar7._size - first < 3) {
				return;
			}
			if (cRam0000000005e09062 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09062 = '\x01';
				pSVar7 = this.v;
				if (pSVar7 == null) goto LAB_029bb580;
			}
			pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar17 = (pUVar10.zeroVector).y;
			fVar16 = (pUVar10.zeroVector).z;
			fVar19 = (pUVar10.zeroVector).x;
			iVar12 = first;
			do {
				if (pSVar7._size <= iVar12) {
					fVar20 = fVar19 * fVar19 + fVar17 * fVar17 + fVar16 * fVar16;
					if (fVar20 <= 1e-08) {
						pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar19 = (pUVar10.upVector).x;
						fVar17 = (pUVar10.upVector).y;
						fVar16 = (pUVar10.upVector).z;
					}
					else {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar20 = SQRT(fVar20);
						if (fVar20 <= 1e-05) {
							pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar19 = (pUVar10.zeroVector).x;
							fVar17 = (pUVar10.zeroVector).y;
							fVar16 = (pUVar10.zeroVector).z;
						}
						else {
							fVar19 = fVar19 / fVar20;
							fVar17 = fVar17 / fVar20;
							fVar16 = fVar16 / fVar20;
						}
					}
					if ((ABS(fVar19) < ABS(fVar17)) || (ABS(fVar19) < ABS(fVar16))) {
						if (ABS(fVar16) <= ABS(fVar17)) {
							iVar12 = 1;
						}
						else {
							iVar12 = 2;
						}
					}
					else {
						iVar12 = 0;
					}
					pSVar7 = this.v;
					if (pSVar7 != null) {
						fVar17 = 3.4028235e+38;
						fVar19 = -3.4028235e+38;
						fVar16 = fVar17;
						fVar20 = fVar19;
						iVar13 = first;
						goto LAB_029bb2c4;
					}
					break;
				}
				if (this.n == null) break;
				UVar21 = System_Collections_Generic_List<Vector3>.get_Item(this.n,iVar12,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
				pSVar7 = this.v;
				fVar19 = fVar19 + UVar21.x;
				fVar17 = fVar17 + UVar21.y;
				fVar16 = fVar16 + UVar21.z;
				iVar12 = iVar12 + 1;
			} while (pSVar7 != null);
		}
		goto LAB_029bb580;
		while( true ) {
			UVar21 = System_Collections_Generic_List<Vector3>.get_Item(pSVar7,iVar13,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			fVar15 = UVar21.y;
			if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar18 = UVar21.z;
			if ((iVar12 != 0) && (fVar18 = UVar21.x, iVar12 == 1)) {
				fVar15 = UVar21.z;
			}
			pSVar7 = this.v;
			if (fVar18 <= fVar17) {
				fVar17 = fVar18;
			}
			if (fVar15 <= fVar16) {
				fVar16 = fVar15;
			}
			if (fVar19 <= fVar18) {
				fVar19 = fVar18;
			}
			if (fVar20 <= fVar15) {
				fVar20 = fVar15;
			}
			iVar13 = iVar13 + 1;
			if (pSVar7 == null) break;
		LAB_029bb2c4:
			if (pSVar7._size <= iVar13) {
				lVar5 = func_0x02600adc(float___TypeInfo,3);
				if (lVar5 != 0) {
					uVar6 = (uint)*(ulong *)(lVar5 + 0x18);
					if (uVar6 == 0) goto LAB_029bb5ac;
					fVar19 = fVar19 - fVar17;
					*(float *)(lVar5 + 0x20) = fVar19;
					if (uVar6 == 1) goto LAB_029bb5ac;
					fVar20 = fVar20 - fVar16;
					*(float *)(lVar5 + 0x24) = fVar20;
					if (uVar6 < 3) goto LAB_029bb5ac;
					*(undefined4 *)(lVar5 + 0x28) = 0x3727c5ac;
					if (1 < (int)uVar6) {
						if (fVar20 <= fVar19) {
							fVar20 = fVar19;
						}
						fVar19 = fVar20;
						lVar8 = (*(ulong *)(lVar5 + 0x18) & 0xffffffff) - 2;
						if (lVar8 != 0) {
							pfVar11 = (float *)(lVar5 + 0x28);
							do {
								fVar20 = *pfVar11;
								if (*pfVar11 <= fVar19) {
									fVar20 = fVar19;
								}
								fVar19 = fVar20;
								lVar8 = lVar8 + -1;
								pfVar11 = pfVar11 + 1;
							} while (lVar8 != 0);
						}
					}
					uVar6 = this.faceSeed * 0x41c64e6d + 0x3039;
					this.faceSeed = uVar6;
					fVar20 = 0.203125 / fVar19;
					if (fVar19 * 2.03125 <= 0.203125) {
						fVar20 = 2.03125;
					}
					if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (this.cells != null) {
						pSVar14 = Wardraft_Weapons_Attachments_MeshKit.AtlasSwatch;
						uVar4 = System_Collections_Generic_List<int>.get_Item(this.cells,first,  Method_System_Collections_Generic_List<int>_get_Item__);
						pSVar9 = Wardraft_Weapons_Attachments_MeshKit.AtlasSwatch;
						if (pSVar9 != null) {
							uVar3 = (int)pSVar9.Length - 1;
							if ((int)uVar4 <= (int)uVar3) {
								uVar3 = uVar4;
							}
							uVar1 = 0;
							if (-1 < (int)uVar4) {
								uVar1 = uVar3;
							}
							if (pSVar14 != null) {
								if ((uint)pSVar14.Length <= uVar1) {
		LAB_029bb5ac:
									ThrowIndexOutOfRangeException();
								}
								iVar2 = pSVar14[(int)uVar1];
								pSVar7 = this.v;
								iVar13 = iVar2 + 3;
								if (-1 < iVar2) {
									iVar13 = iVar2;
								}
								if (pSVar7 != null) {
									fVar19 = 0.203125 - fVar19 * fVar20;
									while( true ) {
										if (pSVar7._size <= first) {
											return;
										}
										__this_00 = this.uv;
										UVar21 = System_Collections_Generic_List<Vector3>.get_Item(pSVar7,first,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
										fVar15 = UVar21.y;
										if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar18 = UVar21.z;
										if ((iVar12 != 0) && (fVar18 = UVar21.x, iVar12 == 1)) {
											fVar15 = UVar21.z;
										}
										if (__this_00 == null) break;
										value.y = fVar19 * ((float)(uVar6 >> 0x12 & 0x3ff) / 1023.0) + (float)(iVar13 >> 2) * 0.25 + 0.0234375 + fVar20 * (fVar15 - fVar16);
										value.x = fVar19 * ((float)(uVar6 >> 8 & 0x3ff) / 1023.0) + (float)(iVar2 % 4) * 0.25 + 0.0234375 + fVar20 * (fVar18 - fVar17);
										System_Collections_Generic_List<Vector2>.set_Item(__this_00,first,value,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
										pSVar7 = this.v;
										first = first + 1;
										if (pSVar7 == null) break;
									}
								}
							}
						}
					}
				}
				break;
			}
		}
		LAB_029bb580:
		ThrowNullReferenceException();
	}

	public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int cell)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		int item;
		long lVar8;
		uint uVar9;
		System_Collections_Generic_List_Vector3__o *pSVar10;
		long lVar11;
		System_Collections_Generic_List_int__o *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar12;
		float *pfVar13;
		System_Int32_array *pSVar14;
		int index;
		System_Collections_Generic_List_Vector2__o *__this_01;
		System_Int32_array *pSVar15;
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
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector2_o value;
		UnityEngine_Vector3_o nn;
		UnityEngine_Vector3_o nn_00;
		UnityEngine_Vector3_o nn_01;

		fVar23 = a.z;
		fVar24 = a.y;
		fVar17 = a.x;
		fVar20 = b.x - fVar17;
		fVar21 = b.y - fVar24;
		fVar22 = b.z - fVar23;
		fVar16 = c.x - fVar17;
		fVar18 = c.y - fVar24;
		fVar19 = c.z - fVar23;
		fVar25 = fVar21 * fVar19 - fVar22 * fVar18;
		fVar22 = fVar22 * fVar16 - fVar20 * fVar19;
		fVar20 = fVar20 * fVar18 - fVar21 * fVar16;
		if (fVar20 * fVar20 + fVar25 * fVar25 + fVar22 * fVar22 < 1e-14) {
			fVar25 = fVar18 * (d.z - fVar23) - fVar19 * (d.y - fVar24);
			fVar22 = fVar19 * (d.x - fVar17) - fVar16 * (d.z - fVar23);
			fVar20 = fVar16 * (d.y - fVar24) - fVar18 * (d.x - fVar17);
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar17 = SQRT(fVar20 * fVar20 + fVar25 * fVar25 + fVar22 * fVar22);
		if (fVar17 <= 1e-05) {
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar25 = (pUVar12.zeroVector).x;
			fVar22 = (pUVar12.zeroVector).y;
			fVar20 = (pUVar12.zeroVector).z;
		}
		else {
			fVar25 = fVar25 / fVar17;
			fVar22 = fVar22 / fVar17;
			fVar20 = fVar20 / fVar17;
		}
		if (this.v != null) {
			index = this.v._size;
			UVar26.y = fVar22;
			UVar26.x = fVar25;
			UVar26.z = fVar20;
			iVar5 = Wardraft_Weapons_Attachments_MeshKit.V(this,a,UVar26,cell,method);
			nn.y = fVar22;
			nn.x = fVar25;
			nn.z = fVar20;
			iVar6 = Wardraft_Weapons_Attachments_MeshKit.V(this,b,nn,cell,method);
			nn_00.y = fVar22;
			nn_00.x = fVar25;
			nn_00.z = fVar20;
			iVar7 = Wardraft_Weapons_Attachments_MeshKit.V(this,c,nn_00,cell,method);
			nn_01.y = fVar22;
			nn_01.x = fVar25;
			nn_01.z = fVar20;
			item = Wardraft_Weapons_Attachments_MeshKit.V(this,d,nn_01,cell,method);
			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
			__this_00 = this.t;
			if (__this_00 != null) {
				pSVar14 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar14 != null) {
					uVar9 = __this_00._size;
					if (uVar9 < (uint)pSVar14.Length) {
						__this_00._size = uVar9 + 1;
						pSVar14[(int)uVar9] = iVar5;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar5, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.t;
						if (__this_00 == null) goto LAB_029bbab0;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar14 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar14 != null) {
						uVar9 = __this_00._size;
						if (uVar9 < (uint)pSVar14.Length) {
							__this_00._size = uVar9 + 1;
							pSVar14[(int)uVar9] = iVar6;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar6, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.t;
							if (__this_00 == null) goto LAB_029bbab0;
						}
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar14 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar14 != null) {
							uVar9 = __this_00._size;
							if (uVar9 < (uint)pSVar14.Length) {
								__this_00._size = uVar9 + 1;
								pSVar14[(int)uVar9] = iVar7;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar7, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.t;
								if (__this_00 == null) goto LAB_029bbab0;
							}
							pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar14 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar14 != null) {
								uVar9 = __this_00._size;
								if (uVar9 < (uint)pSVar14.Length) {
									__this_00._size = uVar9 + 1;
									pSVar14[(int)uVar9] = iVar5;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar5, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.t;
									if (__this_00 == null) goto LAB_029bbab0;
								}
								pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar14 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar14 != null) {
									uVar9 = __this_00._size;
									if (uVar9 < (uint)pSVar14.Length) {
										__this_00._size = uVar9 + 1;
										pSVar14[(int)uVar9] = iVar7;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar7, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										__this_00 = this.t;
										if (__this_00 == null) goto LAB_029bbab0;
									}
									pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar14 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar14 != null) {
										uVar9 = __this_00._size;
										if (uVar9 < (uint)pSVar14.Length) {
											__this_00._size = uVar9 + 1;
											pSVar14[(int)uVar9] = item;
										}
										else {
											System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
										if (this.atlas == false) {
											return;
										}
										pSVar10 = this.v;
										if (pSVar10 != null) {
											if (pSVar10._size - index < 3) {
												return;
											}
											if (cRam0000000005e09062 == '\0') {
												func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
												cRam0000000005e09062 = '\x01';
												pSVar10 = this.v;
												if (pSVar10 == null) goto LAB_029bb580;
											}
											pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar24 = (pUVar12.zeroVector).y;
											fVar23 = (pUVar12.zeroVector).z;
											fVar17 = (pUVar12.zeroVector).x;
											iVar5 = index;
											do {
												if (pSVar10._size <= iVar5) {
													fVar16 = fVar17 * fVar17 + fVar24 * fVar24 + fVar23 * fVar23;
													if (fVar16 <= 1e-08) {
														pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
														fVar17 = (pUVar12.upVector).x;
														fVar24 = (pUVar12.upVector).y;
														fVar23 = (pUVar12.upVector).z;
													}
													else {
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														fVar16 = SQRT(fVar16);
														if (fVar16 <= 1e-05) {
															pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
															fVar17 = (pUVar12.zeroVector).x;
															fVar24 = (pUVar12.zeroVector).y;
															fVar23 = (pUVar12.zeroVector).z;
														}
														else {
															fVar17 = fVar17 / fVar16;
															fVar24 = fVar24 / fVar16;
															fVar23 = fVar23 / fVar16;
														}
													}
													if ((ABS(fVar17) < ABS(fVar24)) || (ABS(fVar17) < ABS(fVar23))) {
														if (ABS(fVar23) <= ABS(fVar24)) {
															iVar5 = 1;
														}
														else {
															iVar5 = 2;
														}
													}
													else {
														iVar5 = 0;
													}
													pSVar10 = this.v;
													if (pSVar10 != null) {
														fVar24 = 3.4028235e+38;
														fVar17 = -3.4028235e+38;
														fVar23 = fVar24;
														fVar16 = fVar17;
														iVar6 = index;
														goto LAB_029bb2c4;
													}
													break;
												}
												if (this.n == null) break;
												UVar26 = System_Collections_Generic_List<Vector3>.get_Item(this.n,iVar5,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
												pSVar10 = this.v;
												fVar17 = fVar17 + UVar26.x;
												fVar24 = fVar24 + UVar26.y;
												fVar23 = fVar23 + UVar26.z;
												iVar5 = iVar5 + 1;
											} while (pSVar10 != null);
										}
		LAB_029bb580:
										ThrowNullReferenceException();
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029bbab0:
		ThrowNullReferenceException();
		while( true ) {
			UVar26 = System_Collections_Generic_List<Vector3>.get_Item(pSVar10,iVar6,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			fVar18 = UVar26.y;
			if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = UVar26.z;
			if ((iVar5 != 0) && (fVar19 = UVar26.x, iVar5 == 1)) {
				fVar18 = UVar26.z;
			}
			pSVar10 = this.v;
			if (fVar19 <= fVar24) {
				fVar24 = fVar19;
			}
			if (fVar18 <= fVar23) {
				fVar23 = fVar18;
			}
			if (fVar17 <= fVar19) {
				fVar17 = fVar19;
			}
			if (fVar16 <= fVar18) {
				fVar16 = fVar18;
			}
			iVar6 = iVar6 + 1;
			if (pSVar10 == null) break;
		LAB_029bb2c4:
			if (pSVar10._size <= iVar6) {
				lVar8 = func_0x02600adc(float___TypeInfo,3);
				if (lVar8 != 0) {
					uVar9 = (uint)*(ulong *)(lVar8 + 0x18);
					if (uVar9 == 0) goto LAB_029bb5ac;
					fVar17 = fVar17 - fVar24;
					*(float *)(lVar8 + 0x20) = fVar17;
					if (uVar9 == 1) goto LAB_029bb5ac;
					fVar16 = fVar16 - fVar23;
					*(float *)(lVar8 + 0x24) = fVar16;
					if (uVar9 < 3) goto LAB_029bb5ac;
					*(undefined4 *)(lVar8 + 0x28) = 0x3727c5ac;
					if (1 < (int)uVar9) {
						if (fVar16 <= fVar17) {
							fVar16 = fVar17;
						}
						fVar17 = fVar16;
						lVar11 = (*(ulong *)(lVar8 + 0x18) & 0xffffffff) - 2;
						if (lVar11 != 0) {
							pfVar13 = (float *)(lVar8 + 0x28);
							do {
								fVar16 = *pfVar13;
								if (*pfVar13 <= fVar17) {
									fVar16 = fVar17;
								}
								fVar17 = fVar16;
								lVar11 = lVar11 + -1;
								pfVar13 = pfVar13 + 1;
							} while (lVar11 != 0);
						}
					}
					uVar9 = this.faceSeed * 0x41c64e6d + 0x3039;
					this.faceSeed = uVar9;
					fVar16 = 0.203125 / fVar17;
					if (fVar17 * 2.03125 <= 0.203125) {
						fVar16 = 2.03125;
					}
					if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (this.cells != null) {
						pSVar15 = Wardraft_Weapons_Attachments_MeshKit.AtlasSwatch;
						uVar4 = System_Collections_Generic_List<int>.get_Item(this.cells,index,  Method_System_Collections_Generic_List<int>_get_Item__);
						pSVar14 = Wardraft_Weapons_Attachments_MeshKit.AtlasSwatch;
						if (pSVar14 != null) {
							uVar2 = (int)pSVar14.Length - 1;
							if ((int)uVar4 <= (int)uVar2) {
								uVar2 = uVar4;
							}
							uVar1 = 0;
							if (-1 < (int)uVar4) {
								uVar1 = uVar2;
							}
							if (pSVar15 != null) {
								if ((uint)pSVar15.Length <= uVar1) {
		LAB_029bb5ac:
									ThrowIndexOutOfRangeException();
								}
								iVar7 = pSVar15[(int)uVar1];
								pSVar10 = this.v;
								iVar6 = iVar7 + 3;
								if (-1 < iVar7) {
									iVar6 = iVar7;
								}
								if (pSVar10 != null) {
									fVar17 = 0.203125 - fVar17 * fVar16;
									while( true ) {
										if (pSVar10._size <= index) {
											return;
										}
										__this_01 = this.uv;
										UVar26 = System_Collections_Generic_List<Vector3>.get_Item(pSVar10,index,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
										fVar18 = UVar26.y;
										if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar19 = UVar26.z;
										if ((iVar5 != 0) && (fVar19 = UVar26.x, iVar5 == 1)) {
											fVar18 = UVar26.z;
										}
										if (__this_01 == null) break;
										value.y = fVar17 * ((float)(uVar9 >> 0x12 & 0x3ff) / 1023.0) + (float)(iVar6 >> 2) * 0.25 + 0.0234375 + fVar16 * (fVar18 - fVar23);
										value.x = fVar17 * ((float)(uVar9 >> 8 & 0x3ff) / 1023.0) + (float)(iVar7 % 4) * 0.25 + 0.0234375 + fVar16 * (fVar19 - fVar24);
										System_Collections_Generic_List<Vector2>.set_Item(__this_01,index,value,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
										pSVar10 = this.v;
										index = index + 1;
										if (pSVar10 == null) break;
									}
								}
							}
						}
					}
				}
				break;
			}
		}
		goto LAB_029bb580;
	}

	public static int Worn(int cell)
	{
		if (((uint)cell < 0xb) && ((1 << (ulong)(cell & 0x1f) & 0x413U) != 0)) {
			cell = 9;
		}
		return cell;
	}

	public void Tri(Vector3 a, Vector3 b, Vector3 c, int cell)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		long lVar8;
		uint uVar9;
		System_Collections_Generic_List_Vector3__o *pSVar10;
		long lVar11;
		System_Collections_Generic_List_int__o *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar12;
		float *pfVar13;
		System_Int32_array *pSVar14;
		int index;
		System_Collections_Generic_List_Vector2__o *__this_01;
		System_Int32_array *pSVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector2_o value;
		UnityEngine_Vector3_o nn;
		UnityEngine_Vector3_o nn_00;

		fVar21 = b.x - a.x;
		fVar16 = b.y - a.y;
		fVar17 = b.z - a.z;
		fVar18 = c.x - a.x;
		fVar19 = c.y - a.y;
		fVar20 = c.z - a.z;
		fVar22 = fVar16 * fVar20 - fVar17 * fVar19;
		fVar17 = fVar17 * fVar18 - fVar21 * fVar20;
		fVar16 = fVar21 * fVar19 - fVar16 * fVar18;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar18 = SQRT(fVar16 * fVar16 + fVar22 * fVar22 + fVar17 * fVar17);
		if (fVar18 <= 1e-05) {
			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = (pUVar12.zeroVector).x;
			fVar17 = (pUVar12.zeroVector).y;
			fVar16 = (pUVar12.zeroVector).z;
		}
		else {
			fVar22 = fVar22 / fVar18;
			fVar17 = fVar17 / fVar18;
			fVar16 = fVar16 / fVar18;
		}
		if (this.v != null) {
			index = this.v._size;
			UVar23.y = fVar17;
			UVar23.x = fVar22;
			UVar23.z = fVar16;
			iVar5 = Wardraft_Weapons_Attachments_MeshKit.V(this,a,UVar23,cell,method);
			nn.y = fVar17;
			nn.x = fVar22;
			nn.z = fVar16;
			iVar6 = Wardraft_Weapons_Attachments_MeshKit.V(this,b,nn,cell,method);
			nn_00.y = fVar17;
			nn_00.x = fVar22;
			nn_00.z = fVar16;
			iVar7 = Wardraft_Weapons_Attachments_MeshKit.V(this,c,nn_00,cell,method);
			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
			__this_00 = this.t;
			if (__this_00 != null) {
				pSVar14 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar14 != null) {
					uVar9 = __this_00._size;
					if (uVar9 < (uint)pSVar14.Length) {
						__this_00._size = uVar9 + 1;
						pSVar14[(int)uVar9] = iVar5;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar5, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.t;
						if (__this_00 == null) goto LAB_029bbe4c;
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar14 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar14 != null) {
						uVar9 = __this_00._size;
						if (uVar9 < (uint)pSVar14.Length) {
							__this_00._size = uVar9 + 1;
							pSVar14[(int)uVar9] = iVar6;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar6, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.t;
							if (__this_00 == null) goto LAB_029bbe4c;
						}
						pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar14 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar14 != null) {
							uVar9 = __this_00._size;
							if (uVar9 < (uint)pSVar14.Length) {
								__this_00._size = uVar9 + 1;
								pSVar14[(int)uVar9] = iVar7;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar7, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
							}
							if (this.atlas == false) {
								return;
							}
							pSVar10 = this.v;
							if (pSVar10 != null) {
								if (pSVar10._size - index < 3) {
									return;
								}
								if (cRam0000000005e09062 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09062 = '\x01';
									pSVar10 = this.v;
									if (pSVar10 == null) goto LAB_029bb580;
								}
								pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar17 = (pUVar12.zeroVector).y;
								fVar18 = (pUVar12.zeroVector).z;
								fVar16 = (pUVar12.zeroVector).x;
								iVar5 = index;
								do {
									if (pSVar10._size <= iVar5) {
										fVar19 = fVar16 * fVar16 + fVar17 * fVar17 + fVar18 * fVar18;
										if (fVar19 <= 1e-08) {
											pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar16 = (pUVar12.upVector).x;
											fVar17 = (pUVar12.upVector).y;
											fVar18 = (pUVar12.upVector).z;
										}
										else {
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar19 = SQRT(fVar19);
											if (fVar19 <= 1e-05) {
												pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar16 = (pUVar12.zeroVector).x;
												fVar17 = (pUVar12.zeroVector).y;
												fVar18 = (pUVar12.zeroVector).z;
											}
											else {
												fVar16 = fVar16 / fVar19;
												fVar17 = fVar17 / fVar19;
												fVar18 = fVar18 / fVar19;
											}
										}
										if ((ABS(fVar16) < ABS(fVar17)) || (ABS(fVar16) < ABS(fVar18))) {
											if (ABS(fVar18) <= ABS(fVar17)) {
												iVar5 = 1;
											}
											else {
												iVar5 = 2;
											}
										}
										else {
											iVar5 = 0;
										}
										pSVar10 = this.v;
										if (pSVar10 != null) {
											fVar17 = 3.4028235e+38;
											fVar16 = -3.4028235e+38;
											fVar18 = fVar17;
											fVar19 = fVar16;
											iVar6 = index;
											goto LAB_029bb2c4;
										}
										break;
									}
									if (this.n == null) break;
									UVar23 = System_Collections_Generic_List<Vector3>.get_Item(this.n,iVar5,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
									pSVar10 = this.v;
									fVar16 = fVar16 + UVar23.x;
									fVar17 = fVar17 + UVar23.y;
									fVar18 = fVar18 + UVar23.z;
									iVar5 = iVar5 + 1;
								} while (pSVar10 != null);
							}
		LAB_029bb580:
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		LAB_029bbe4c:
		ThrowNullReferenceException();
		while( true ) {
			UVar23 = System_Collections_Generic_List<Vector3>.get_Item(pSVar10,iVar6,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
			fVar20 = UVar23.y;
			if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar21 = UVar23.z;
			if ((iVar5 != 0) && (fVar21 = UVar23.x, iVar5 == 1)) {
				fVar20 = UVar23.z;
			}
			pSVar10 = this.v;
			if (fVar21 <= fVar17) {
				fVar17 = fVar21;
			}
			if (fVar20 <= fVar18) {
				fVar18 = fVar20;
			}
			if (fVar16 <= fVar21) {
				fVar16 = fVar21;
			}
			if (fVar19 <= fVar20) {
				fVar19 = fVar20;
			}
			iVar6 = iVar6 + 1;
			if (pSVar10 == null) break;
		LAB_029bb2c4:
			if (pSVar10._size <= iVar6) {
				lVar8 = func_0x02600adc(float___TypeInfo,3);
				if (lVar8 != 0) {
					uVar9 = (uint)*(ulong *)(lVar8 + 0x18);
					if (uVar9 == 0) goto LAB_029bb5ac;
					fVar16 = fVar16 - fVar17;
					*(float *)(lVar8 + 0x20) = fVar16;
					if (uVar9 == 1) goto LAB_029bb5ac;
					fVar19 = fVar19 - fVar18;
					*(float *)(lVar8 + 0x24) = fVar19;
					if (uVar9 < 3) goto LAB_029bb5ac;
					*(undefined4 *)(lVar8 + 0x28) = 0x3727c5ac;
					if (1 < (int)uVar9) {
						if (fVar19 <= fVar16) {
							fVar19 = fVar16;
						}
						fVar16 = fVar19;
						lVar11 = (*(ulong *)(lVar8 + 0x18) & 0xffffffff) - 2;
						if (lVar11 != 0) {
							pfVar13 = (float *)(lVar8 + 0x28);
							do {
								fVar19 = *pfVar13;
								if (*pfVar13 <= fVar16) {
									fVar19 = fVar16;
								}
								fVar16 = fVar19;
								lVar11 = lVar11 + -1;
								pfVar13 = pfVar13 + 1;
							} while (lVar11 != 0);
						}
					}
					uVar9 = this.faceSeed * 0x41c64e6d + 0x3039;
					this.faceSeed = uVar9;
					fVar19 = 0.203125 / fVar16;
					if (fVar16 * 2.03125 <= 0.203125) {
						fVar19 = 2.03125;
					}
					if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (this.cells != null) {
						pSVar15 = Wardraft_Weapons_Attachments_MeshKit.AtlasSwatch;
						uVar4 = System_Collections_Generic_List<int>.get_Item(this.cells,index,  Method_System_Collections_Generic_List<int>_get_Item__);
						pSVar14 = Wardraft_Weapons_Attachments_MeshKit.AtlasSwatch;
						if (pSVar14 != null) {
							uVar2 = (int)pSVar14.Length - 1;
							if ((int)uVar4 <= (int)uVar2) {
								uVar2 = uVar4;
							}
							uVar1 = 0;
							if (-1 < (int)uVar4) {
								uVar1 = uVar2;
							}
							if (pSVar15 != null) {
								if ((uint)pSVar15.Length <= uVar1) {
		LAB_029bb5ac:
									ThrowIndexOutOfRangeException();
								}
								iVar7 = pSVar15[(int)uVar1];
								pSVar10 = this.v;
								iVar6 = iVar7 + 3;
								if (-1 < iVar7) {
									iVar6 = iVar7;
								}
								if (pSVar10 != null) {
									fVar16 = 0.203125 - fVar16 * fVar19;
									while( true ) {
										if (pSVar10._size <= index) {
											return;
										}
										__this_01 = this.uv;
										UVar23 = System_Collections_Generic_List<Vector3>.get_Item(pSVar10,index,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
										fVar20 = UVar23.y;
										if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar21 = UVar23.z;
										if ((iVar5 != 0) && (fVar21 = UVar23.x, iVar5 == 1)) {
											fVar20 = UVar23.z;
										}
										if (__this_01 == null) break;
										value.y = fVar16 * ((float)(uVar9 >> 0x12 & 0x3ff) / 1023.0) + (float)(iVar6 >> 2) * 0.25 + 0.0234375 + fVar19 * (fVar20 - fVar18);
										value.x = fVar16 * ((float)(uVar9 >> 8 & 0x3ff) / 1023.0) + (float)(iVar7 % 4) * 0.25 + 0.0234375 + fVar19 * (fVar21 - fVar17);
										System_Collections_Generic_List<Vector2>.set_Item(__this_01,index,value,  Method_System_Collections_Generic_List<Vector2>_set_Item__);
										pSVar10 = this.v;
										index = index + 1;
										if (pSVar10 == null) break;
									}
								}
							}
						}
					}
				}
				break;
			}
		}
		goto LAB_029bb580;
	}

	public void Box(Vector3 min, Vector3 max, int cell, float ch = 0)
	{
		undefined8 *puVar1;
		int cell_00;
		uint uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o c_02;
		UnityEngine_Vector3_o c_03;
		UnityEngine_Vector3_o c_04;
		UnityEngine_Vector3_o c_05;
		UnityEngine_Vector3_o c_06;
		UnityEngine_Vector3_o c_07;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o d_00;
		UnityEngine_Vector3_o d_01;
		UnityEngine_Vector3_o d_02;
		UnityEngine_Vector3_o d_03;
		UnityEngine_Vector3_o d_04;
		UnityEngine_Vector3_o d_05;
		UnityEngine_Vector3_o d_06;
		undefined8 uVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		long lVar9;
		long lVar10;
		ulong uVar11;
		ulong uVar12;
		float *pfVar13;
		float *pfVar14;
		undefined4 *puVar15;
		int cell_01;
		undefined4 *puVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o a_01;
		UnityEngine_Vector3_o a_02;
		UnityEngine_Vector3_o a_03;
		UnityEngine_Vector3_o a_04;
		UnityEngine_Vector3_o a_05;
		UnityEngine_Vector3_o a_06;
		UnityEngine_Vector3_o a_07;
		UnityEngine_Vector3_o a_08;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector3_o b_02;
		UnityEngine_Vector3_o b_03;
		UnityEngine_Vector3_o b_04;
		UnityEngine_Vector3_o b_05;
		UnityEngine_Vector3_o b_06;
		UnityEngine_Vector3_o b_07;

		b_03.z = max.z;
		b_04.y = max.y;
		fVar18 = max.x;
		a_00.z = min.z;
		a_04.y = min.y;
		a_07.x = min.x;
		fVar19 = b_04.y - a_04.y;
		if (b_03.z - a_00.z <= b_04.y - a_04.y) {
			fVar19 = b_03.z - a_00.z;
		}
		fVar17 = fVar18 - a_07.x;
		if (fVar19 <= fVar18 - a_07.x) {
			fVar17 = fVar19;
		}
		if (fVar17 * 0.45 <= ch) {
			ch = fVar17 * 0.45;
		}
		if (ch <= 1e-05) {
			uVar4 = max._0_8_;
			c_04.z = a_00.z;
			c_04.x = (float)(int)uVar4;
			c_04.y = (float)(int)((ulong)uVar4 >> 0x20);
			d_02.y = a_04.y;
			d_02.x = fVar18;
			d_02.z = a_00.z;
			uVar3 = min._0_8_;
			b_04.x = a_07.x;
			b_04.z = a_00.z;
			Wardraft_Weapons_Attachments_MeshKit.Quad(this,min,b_04,c_04,d_02,cell,method);
			c_05.y = b_04.y;
			c_05.x = a_07.x;
			c_05.z = b_03.z;
			d_03.z = b_03.z;
			d_03.x = (float)(int)uVar3;
			d_03.y = (float)(int)((ulong)uVar3 >> 0x20);
			a_04.x = fVar18;
			a_04.z = b_03.z;
			Wardraft_Weapons_Attachments_MeshKit.Quad(this,a_04,max,c_05,d_03,cell,method);
			c_06.y = b_04.y;
			c_06.x = a_07.x;
			c_06.z = a_00.z;
			a_05.z = b_03.z;
			a_05.x = (float)(int)uVar3;
			a_05.y = (float)(int)((ulong)uVar3 >> 0x20);
			b_05.y = b_04.y;
			b_05.x = a_07.x;
			b_05.z = b_03.z;
			Wardraft_Weapons_Attachments_MeshKit.Quad(this,a_05,b_05,c_06,min,cell,method);
			d_04.y = a_04.y;
			d_04.x = fVar18;
			d_04.z = b_03.z;
			a_06.y = a_04.y;
			a_06.x = fVar18;
			a_06.z = a_00.z;
			b_06.z = a_00.z;
			b_06.x = (float)(int)uVar4;
			b_06.y = (float)(int)((ulong)uVar4 >> 0x20);
			Wardraft_Weapons_Attachments_MeshKit.Quad(this,a_06,b_06,max,d_04,cell,method);
			d_05.z = a_00.z;
			d_05.x = (float)(int)uVar4;
			d_05.y = (float)(int)((ulong)uVar4 >> 0x20);
			a_07.y = b_04.y;
			a_07.z = a_00.z;
			b_07.y = b_04.y;
			b_07.x = a_07.x;
			b_07.z = b_03.z;
			Wardraft_Weapons_Attachments_MeshKit.Quad(this,a_07,b_07,max,d_05,cell,method);
			c_07.y = a_04.y;
			c_07.x = fVar18;
			c_07.z = a_00.z;
			d_06.y = a_04.y;
			d_06.x = fVar18;
			d_06.z = b_03.z;
			a_08.z = b_03.z;
			a_08.x = (float)(int)uVar3;
			a_08.y = (float)(int)((ulong)uVar3 >> 0x20);
			Wardraft_Weapons_Attachments_MeshKit.Quad(this,a_08,min,c_07,d_06,cell,method);
			return;
		}
		lVar9 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,8);
		if (lVar9 == 0) {
		LAB_029bc3f4:
			ThrowNullReferenceException();
		}
		uVar2 = *(uint *)(lVar9 + 0x18);
		if (uVar2 != 0) {
			*(float *)(lVar9 + 0x20) = a_07.x + ch;
			*(float *)(lVar9 + 0x24) = a_04.y;
			if (uVar2 != 1) {
				*(float *)(lVar9 + 0x28) = fVar18 - ch;
				*(float *)(lVar9 + 0x2c) = a_04.y;
				if (2 < uVar2) {
					*(float *)(lVar9 + 0x30) = fVar18;
					*(float *)(lVar9 + 0x34) = a_04.y + ch;
					if (uVar2 != 3) {
						*(float *)(lVar9 + 0x38) = fVar18;
						*(float *)(lVar9 + 0x3c) = b_04.y - ch;
						if (4 < uVar2) {
							*(float *)(lVar9 + 0x40) = fVar18 - ch;
							*(float *)(lVar9 + 0x44) = b_04.y;
							if (uVar2 != 5) {
								*(float *)(lVar9 + 0x48) = a_07.x + ch;
								*(float *)(lVar9 + 0x4c) = b_04.y;
								if (6 < uVar2) {
									*(float *)(lVar9 + 0x50) = a_07.x;
									*(float *)(lVar9 + 0x54) = b_04.y - ch;
									if (uVar2 != 7) {
										*(float *)(lVar9 + 0x58) = a_07.x;
										*(float *)(lVar9 + 0x5c) = a_04.y + ch;
										lVar10 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,8);
										uVar11 = 0;
										pfVar13 = (float *)(lVar10 + 0x24);
										pfVar14 = (float *)(lVar9 + 0x24);
										do {
											if (*(uint *)(lVar9 + 0x18) <= uVar11) goto LAB_029bc3f0;
											fVar19 = pfVar14[-1];
											if (((ABS(fVar19 - a_07.x) < 1e-06) || (fVar17 = 0.0, ABS(fVar19 - fVar18) < 1e-06)) && (fVar17 = ch, fVar19 - (a_07.x + fVar18) * 0.5 < 0.0)) {
												fVar17 = -ch;
											}
											fVar20 = *pfVar14;
											if (((ABS(fVar20 - a_04.y) < 1e-06) || (fVar21 = 0.0, ABS(fVar20 - b_04.y) < 1e-06)) && (fVar21 = ch, fVar20 - (a_04.y + b_04.y) * 0.5 < 0.0)) {
												fVar21 = -ch;
											}
											if (lVar10 == 0) goto LAB_029bc3f4;
											if (*(uint *)(lVar10 + 0x18) <= (uint)uVar11) goto LAB_029bc3f0;
											uVar11 = uVar11 + 1;
											pfVar13[-1] = fVar19 - fVar17;
											*pfVar13 = fVar20 - fVar21;
											pfVar13 = pfVar13 + 2;
											pfVar14 = pfVar14 + 2;
										} while (uVar11 != 8);
										fVar18 = a_00.z + ch;
										fVar19 = b_03.z - ch;
										puVar15 = (undefined4 *)(lVar9 + 0x24);
										puVar16 = (undefined4 *)(lVar10 + 0x24);
										uVar11 = 0;
										do {
											if (*(uint *)(lVar9 + 0x18) <= uVar11) goto LAB_029bc3f0;
											uVar12 = uVar11 + 1;
											uVar2 = (uint)uVar12 & 7;
											if (((*(uint *)(lVar9 + 0x18) <= uVar2) || (*(uint *)(lVar10 + 0x18) <= uVar11)) || (*(uint *)(lVar10 + 0x18) <= uVar2)) goto LAB_029bc3f0;
											uVar22 = puVar15[-1];
											uVar24 = *puVar15;
											a_00.x = puVar16[-1];
											uVar23 = *puVar16;
											puVar1 = (undefined8 *)(lVar9 + (ulong)uVar2 * 8 + 0x20);
											uVar7 = *puVar1;
											uVar6 = *puVar1;
											uVar5 = *puVar1;
											uVar3 = *puVar1;
											puVar1 = (undefined8 *)(lVar10 + (ulong)uVar2 * 8 + 0x20);
											uVar8 = *puVar1;
											uVar4 = *puVar1;
											if ((Wardraft_Weapons_Attachments_MeshKit_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											cell_01 = cell;
											if (((uint)cell < 0xb) && ((1 << (ulong)(cell & 0x1f) & 0x413U) != 0)) {
												cell_01 = 9;
											}
											if (this == null) goto LAB_029bc3f4;
											cell_00 = cell;
											if ((uVar11 & 1) != 0) {
												cell_00 = cell_01;
											}
											c.z = fVar19;
											c._0_8_ = uVar6;
											d.y = (float)uVar24;
											d.x = (float)uVar22;
											d.z = fVar19;
											a.y = (float)uVar24;
											a.x = (float)uVar22;
											a.z = fVar18;
											b.z = fVar18;
											b._0_8_ = uVar3;
											Wardraft_Weapons_Attachments_MeshKit.Quad(this,a,b,c,d,cell_00,method);
											c_00.z = fVar18;
											c_00._0_8_ = uVar7;
											d_00.y = (float)uVar24;
											d_00.x = (float)uVar22;
											d_00.z = fVar18;
											a_00.y = (float)uVar23;
											b_00.z = a_00.z;
											b_00._0_8_ = uVar4;
											Wardraft_Weapons_Attachments_MeshKit.Quad(this,a_00,b_00,c_00,d_00,cell_01,method);
											c_01.z = b_03.z;
											c_01._0_8_ = uVar8;
											d_01.y = (float)uVar23;
											d_01.x = (float)a_00.x;
											d_01.z = b_03.z;
											a_01.y = (float)uVar24;
											a_01.x = (float)uVar22;
											a_01.z = fVar19;
											b_01.z = fVar19;
											b_01._0_8_ = uVar5;
											Wardraft_Weapons_Attachments_MeshKit.Quad(this,a_01,b_01,c_01,d_01,cell_01,method);
											puVar15 = puVar15 + 2;
											puVar16 = puVar16 + 2;
											uVar11 = uVar12;
										} while (uVar12 != 8);
										puVar15 = (undefined4 *)(lVar10 + 0x34);
										uVar11 = 2;
										while (((int)*(ulong *)(lVar10 + 0x18) != 0 && (uVar11 < (*(ulong *)(lVar10 + 0x18) & 0xffffffff)))) {
											b_02.x = puVar15[-1];
											b_02.y = *puVar15;
											c_02.z = a_00.z;
											c_02._0_8_ = *(undefined8 *)(puVar15 + -3);
											a_02.z = a_00.z;
											a_02._0_8_ = *(undefined8 *)(lVar10 + 0x20);
											b_02.z = a_00.z;
											Wardraft_Weapons_Attachments_MeshKit.Tri(this,a_02,b_02,c_02,cell,method);
											if (((int)*(ulong *)(lVar10 + 0x18) == 0) || ((uVar12 = *(ulong *)(lVar10 + 0x18) & 0xffffffff, uVar12 <= uVar11 - 1 || (uVar12 <= uVar11)))) break;
											c_03.y = (float)*puVar15;
											c_03.x = (float)puVar15[-1];
											c_03.z = b_03.z;
											a_03.z = b_03.z;
											a_03._0_8_ = *(undefined8 *)(lVar10 + 0x20);
											b_03._0_8_ = *(undefined8 *)(puVar15 + -3);
											Wardraft_Weapons_Attachments_MeshKit.Tri(this,a_03,b_03,c_03,cell,method);
											uVar11 = uVar11 + 1;
											puVar15 = puVar15 + 2;
											if (uVar11 == 8) {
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
		}
		LAB_029bc3f0:
		ThrowIndexOutOfRangeException();
	}

	public void Lathe(IList<Vector2> profile, int segments, int cell, bool smooth = True, bool capBack = True, bool capFront = True, float angle0 = 0, IList<int> cells)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		ushort uVar8;
		ushort uVar9;
		ushort uVar10;
		ushort uVar11;
		ushort uVar12;
		uint uVar13;
		undefined1 auVar14 [12];
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o c_00;
		MethodInfo *pMVar15;
		int iVar16;
		int item;
		int item_00;
		int item_01;
		int item_02;
		int iVar17;
		VirtualInvokeData *pVVar18;
		MethodInfo *method_00;
		MethodInfo *pMVar19;
		System_Collections_Generic_IList_Vector2__c *pSVar20;
		System_Collections_Generic_IList_int__c *pSVar21;
		UnityEngine_Vector3_StaticFields *pUVar22;
		System_Collections_Generic_List_int__o *__this_00;
		ulong uVar23;
		System_Int32_array *pSVar24;
		int *piVar25;
		int iVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		ulong in_d1;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		undefined8 unaff_d10;
		undefined8 unaff_d11;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o p_01;
		UnityEngine_Vector3_o p_02;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o nn;
		UnityEngine_Vector3_o nn_00;
		UnityEngine_Vector3_o nn_01;
		UnityEngine_Vector3_o nn_02;
		UnityEngine_Vector3_o b_00;
		float fStack_d0;
		int iStack_c4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		pMVar19 = (ulong)smooth;
		if (profile == null) {
		LAB_029bd1d0:
			ThrowNullReferenceException();
		}
		iVar17 = 0;
		do {
			fVar34 = (float)in_d1;
			pSVar20 = profile.klass;
			uVar1._0_1_ = (pSVar20._2).rank;
			uVar1._1_1_ = (pSVar20._2).minimumAlignment;
			uVar23 = (ulong)uVar1;
			if (uVar23 != 0) {
				piVar25 = &((pSVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector2>_TypeInfo) {
						pVVar18 = pSVar20.vtable + *piVar25;
						goto LAB_029bc54c;
					}
					uVar23 = uVar23 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar23 != 0);
			}
			pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_ICollection<Vector2>_TypeInfo,0);
		LAB_029bc54c:
			iVar16 = (*pVVar18.methodPtr)(profile,pVVar18.method);
			iVar26 = iVar17 + 1;
			if (iVar16 <= iVar26) {
				if (!capBack) goto LAB_029bcfc8;
				pSVar20 = profile.klass;
				uVar6._0_1_ = (pSVar20._2).rank;
				uVar6._1_1_ = (pSVar20._2).minimumAlignment;
				uVar23 = (ulong)uVar6;
				if (uVar23 == 0) goto LAB_029bceb8;
				piVar25 = &((pSVar20._1).interfaceOffsets).offset;
				break;
			}
			pSVar20 = profile.klass;
			uVar2._0_1_ = (pSVar20._2).rank;
			uVar2._1_1_ = (pSVar20._2).minimumAlignment;
			uVar23 = (ulong)uVar2;
			if (uVar23 != 0) {
				piVar25 = &((pSVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
						pVVar18 = pSVar20.vtable + *piVar25;
						goto LAB_029bc5b0;
					}
					uVar23 = uVar23 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar23 != 0);
			}
			pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bc5b0:
			fVar27 = (float)(*pVVar18.methodPtr)(profile,iVar17,pVVar18.method);
			pSVar20 = profile.klass;
			uVar3._0_1_ = (pSVar20._2).rank;
			uVar3._1_1_ = (pSVar20._2).minimumAlignment;
			uVar23 = (ulong)uVar3;
			fVar30 = fVar34;
			if (uVar23 != 0) {
				piVar25 = &((pSVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
						pVVar18 = pSVar20.vtable + *piVar25;
						goto LAB_029bc614;
					}
					uVar23 = uVar23 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar23 != 0);
			}
			pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bc614:
			method_00 = pVVar18.method;
			fVar28 = (float)(*pVVar18.methodPtr)(profile,iVar26);
			iStack_c4 = cell;
			if (cells != null) {
				pSVar21 = cells.klass;
				uVar4._0_1_ = (pSVar21._2).rank;
				uVar4._1_1_ = (pSVar21._2).minimumAlignment;
				uVar23 = (ulong)uVar4;
				if (uVar23 != 0) {
					piVar25 = &((pSVar21._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_ICollection<int>_TypeInfo) {
							pVVar18 = pSVar21.vtable + *piVar25;
							goto LAB_029bc698;
						}
						uVar23 = uVar23 - 1;
						piVar25 = piVar25 + 4;
					} while (uVar23 != 0);
				}
				method_00 = 0x0;
				pVVar18 = (VirtualInvokeData *)func_0x025e35b8(cells);
		LAB_029bc698:
				iVar16 = (*pVVar18.methodPtr)(cells,pVVar18.method);
				if (iVar17 < iVar16) {
					pSVar21 = cells.klass;
					uVar5._0_1_ = (pSVar21._2).rank;
					uVar5._1_1_ = (pSVar21._2).minimumAlignment;
					uVar23 = (ulong)uVar5;
					if (uVar23 != 0) {
						piVar25 = &((pSVar21._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<int>_TypeInfo) {
								pVVar18 = pSVar21.vtable + *piVar25;
								goto LAB_029bc714;
							}
							uVar23 = uVar23 - 1;
							piVar25 = piVar25 + 4;
						} while (uVar23 != 0);
					}
					pVVar18 = (VirtualInvokeData *) func_0x025e35b8(cells,System_Collections_Generic_IList<int>_TypeInfo,0);
		LAB_029bc714:
					method_00 = pVVar18.method;
					iStack_c4 = (*pVVar18.methodPtr)(cells,iVar17);
				}
			}
			iVar17 = iVar26;
			if ((1e-07 <= ABS(fVar27)) || (in_d1 = 0x33d6bf95, 1e-07 <= ABS(fVar28))) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_d0 = fVar30 - fVar34;
				fVar31 = fVar28 - fVar27;
				in_d1 = (ulong)(uint)fVar31;
				fVar35 = SQRT(fStack_d0 * fStack_d0 + fVar31 * fVar31);
				if (fVar35 <= 1e-05) {
					fStack_d0 = (UnityEngine_Vector2.zeroVector).x;
					fVar35 = (UnityEngine_Vector2.zeroVector).y;
				}
				else {
					in_d1 = (ulong)(uint)-fVar31;
					fStack_d0 = fStack_d0 / fVar35;
					fVar35 = -fVar31 / fVar35;
				}
				if (0 < segments) {
					iVar26 = 0;
					do {
						fVar31 = (float)iVar26;
						iVar26 = iVar26 + 1;
						func_0x05699b70((fVar31 * 3.1415927 + fVar31 * 3.1415927) / (float)segments + angle0, &fStack_a4,&fStack_a8);
						fVar32 = fStack_a4;
						fVar29 = fStack_a8;
						func_0x05699b70(((float)iVar26 * 3.1415927 + (float)iVar26 * 3.1415927) / (float)segments + angle0,&fStack_ac,&fStack_b0);
						fVar33 = fStack_ac;
						fVar31 = fStack_b0;
						pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar40 = (pUVar22.forwardVector).x;
						fVar43 = (pUVar22.forwardVector).y;
						fVar42 = (pUVar22.forwardVector).z;
						b.x = fVar27 * fVar31 + fVar34 * fVar40;
						fVar39 = fVar27 * 0.0 + fVar34 * fVar42;
						a.y = fVar27 * fVar32 + fVar34 * fVar43;
						in_d1 = (ulong)(uint)a.y;
						b.y = fVar27 * fVar33 + fVar34 * fVar43;
						a.x = fVar27 * fVar29 + fVar34 * fVar40;
						fVar44 = fVar28 * fVar29 + fVar30 * fVar40;
						fVar37 = fVar28 * fVar32 + fVar30 * fVar43;
						fVar45 = fVar28 * 0.0 + fVar30 * fVar42;
						fVar36 = fVar28 * fVar31 + fVar30 * fVar40;
						fVar38 = fVar28 * fVar33 + fVar30 * fVar43;
						if (smooth) {
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar29 = fStack_d0 * fVar29 + fVar35 * fVar40;
							fVar32 = fStack_d0 * fVar32 + fVar35 * fVar43;
							fVar40 = fStack_d0 * 0.0 + fVar35 * fVar42;
							fVar42 = SQRT(fVar40 * fVar40 + fVar29 * fVar29 + fVar32 * fVar32);
							if (fVar42 <= 1e-05) {
								pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar29 = (pUVar22.zeroVector).x;
								fVar32 = (pUVar22.zeroVector).y;
								fVar40 = (pUVar22.zeroVector).z;
							}
							else {
								fVar29 = fVar29 / fVar42;
								fVar32 = fVar32 / fVar42;
								fVar40 = fVar40 / fVar42;
							}
							pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar41 = (pUVar22.forwardVector).x;
							fVar43 = (pUVar22.forwardVector).y;
							fVar42 = (pUVar22.forwardVector).z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar31 = fStack_d0 * fVar31 + fVar35 * fVar41;
							fVar33 = fStack_d0 * fVar33 + fVar35 * fVar43;
							fVar42 = fStack_d0 * 0.0 + fVar35 * fVar42;
							fVar43 = SQRT(fVar42 * fVar42 + fVar31 * fVar31 + fVar33 * fVar33);
							if (fVar43 <= 1e-05) {
								pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar31 = (pUVar22.zeroVector).x;
								fVar33 = (pUVar22.zeroVector).y;
								fVar42 = (pUVar22.zeroVector).z;
							}
							else {
								fVar31 = fVar31 / fVar43;
								fVar33 = fVar33 / fVar43;
								fVar42 = fVar42 / fVar43;
							}
							p.y = a.y;
							p.x = a.x;
							if (this.v == null) goto LAB_029bd1d0;
							iVar16 = this.v._size;
							p.z = fVar39;
							nn.y = fVar32;
							nn.x = fVar29;
							nn.z = fVar40;
							item = Wardraft_Weapons_Attachments_MeshKit.V(this,p,nn,iStack_c4,method_00);
							p_00.y = b.y;
							p_00.x = b.x;
							p_00.z = fVar39;
							nn_00.y = fVar33;
							nn_00.x = fVar31;
							nn_00.z = fVar42;
							item_00 = Wardraft_Weapons_Attachments_MeshKit.V(this,p_00,nn_00,iStack_c4,method_00);
							p_01.y = fVar38;
							p_01.x = fVar36;
							p_01.z = fVar45;
							nn_01.y = fVar33;
							nn_01.x = fVar31;
							nn_01.z = fVar42;
							item_01 = Wardraft_Weapons_Attachments_MeshKit.V(this,p_01,nn_01,iStack_c4,method_00);
							p_02.y = fVar37;
							p_02.x = fVar44;
							p_02.z = fVar45;
							in_d1 = (ulong)(uint)fVar37;
							nn_02.y = fVar32;
							nn_02.x = fVar29;
							nn_02.z = fVar40;
							item_02 = Wardraft_Weapons_Attachments_MeshKit.V(this,p_02,nn_02,iStack_c4,method_00);
							pMVar15 = Method_System_Collections_Generic_List<int>_Add__;
							__this_00 = this.t;
							if (__this_00 == null) goto LAB_029bd1d0;
							pSVar24 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar24 == null) goto LAB_029bd1d0;
							uVar13 = __this_00._size;
							if (uVar13 < (uint)pSVar24.Length) {
								__this_00._size = uVar13 + 1;
								pSVar24[(int)uVar13] = item;
							}
							else {
								method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item,method_00);
								__this_00 = this.t;
								if (__this_00 == null) goto LAB_029bd1d0;
							}
							pMVar15 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar24 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar24 == null) goto LAB_029bd1d0;
							uVar13 = __this_00._size;
							if (uVar13 < (uint)pSVar24.Length) {
								__this_00._size = uVar13 + 1;
								pSVar24[(int)uVar13] = item_00;
							}
							else {
								method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00,method_00);
								__this_00 = this.t;
								if (__this_00 == null) goto LAB_029bd1d0;
							}
							pMVar15 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar24 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar24 == null) goto LAB_029bd1d0;
							uVar13 = __this_00._size;
							if (uVar13 < (uint)pSVar24.Length) {
								__this_00._size = uVar13 + 1;
								pSVar24[(int)uVar13] = item_01;
							}
							else {
								method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_01,method_00);
								__this_00 = this.t;
								if (__this_00 == null) goto LAB_029bd1d0;
							}
							pMVar15 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar24 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar24 == null) goto LAB_029bd1d0;
							uVar13 = __this_00._size;
							if (uVar13 < (uint)pSVar24.Length) {
								__this_00._size = uVar13 + 1;
								pSVar24[(int)uVar13] = item;
							}
							else {
								method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item,method_00);
								__this_00 = this.t;
								if (__this_00 == null) goto LAB_029bd1d0;
							}
							pMVar15 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar24 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar24 == null) goto LAB_029bd1d0;
							uVar13 = __this_00._size;
							if (uVar13 < (uint)pSVar24.Length) {
								__this_00._size = uVar13 + 1;
								pSVar24[(int)uVar13] = item_01;
							}
							else {
								method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_01,method_00);
								__this_00 = this.t;
								if (__this_00 == null) goto LAB_029bd1d0;
							}
							pMVar15 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar24 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar24 == null) goto LAB_029bd1d0;
							uVar13 = __this_00._size;
							if (uVar13 < (uint)pSVar24.Length) {
								__this_00._size = uVar13 + 1;
								pSVar24[(int)uVar13] = item_02;
							}
							else {
								method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70);
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item_02,method_00);
							}
							Wardraft_Weapons_Attachments_MeshKit.ProjectFace(this,iVar16,method_00);
						}
						else {
							c.y = fVar38;
							c.x = fVar36;
							c.z = fVar45;
							d.y = fVar37;
							d.x = fVar44;
							d.z = fVar45;
							a.z = fVar39;
							b.z = fVar39;
							Wardraft_Weapons_Attachments_MeshKit.Quad(this,a,b,c,d,iStack_c4,method_00);
						}
					} while (segments != iVar26);
				}
			}
		} while( true );
		while( true ) {
			uVar23 = uVar23 - 1;
			piVar25 = piVar25 + 4;
			if (uVar23 == 0) break;
			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
				pVVar18 = pSVar20.vtable + *piVar25;
				goto LAB_029bced4;
			}
		}
		LAB_029bceb8:
		pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bced4:
		fVar30 = (float)(*pVVar18.methodPtr)(profile,0,pVVar18.method);
		fVar34 = 1e-06;
		if (1e-06 < fVar30) {
			pSVar20 = profile.klass;
			uVar7._0_1_ = (pSVar20._2).rank;
			uVar7._1_1_ = (pSVar20._2).minimumAlignment;
			uVar23 = (ulong)uVar7;
			if (uVar23 != 0) {
				piVar25 = &((pSVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
						pVVar18 = pSVar20.vtable + *piVar25;
						goto LAB_029bcf3c;
					}
					uVar23 = uVar23 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar23 != 0);
			}
			fVar34 = 1e-06;
			pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bcf3c:
			fVar30 = (float)(*pVVar18.methodPtr)(profile,0,pVVar18.method);
			pSVar20 = profile.klass;
			uVar8._0_1_ = (pSVar20._2).rank;
			uVar8._1_1_ = (pSVar20._2).minimumAlignment;
			uVar23 = (ulong)uVar8;
			if (uVar23 != 0) {
				piVar25 = &((pSVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
						pVVar18 = pSVar20.vtable + *piVar25;
						goto LAB_029bcf9c;
					}
					uVar23 = uVar23 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar23 != 0);
			}
			pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bcf9c:
			(*pVVar18.methodPtr)(profile,0,pVVar18.method);
			Wardraft_Weapons_Attachments_MeshKit.Disc(this,fVar30,fVar34,segments,false,cell,angle0,pMVar19);
		}
		LAB_029bcfc8:
		pSVar20 = profile.klass;
		uVar9._0_1_ = (pSVar20._2).rank;
		uVar9._1_1_ = (pSVar20._2).minimumAlignment;
		uVar23 = (ulong)uVar9;
		if (uVar23 != 0) {
			piVar25 = &((pSVar20._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_ICollection<Vector2>_TypeInfo) {
					pVVar18 = pSVar20.vtable + *piVar25;
					goto LAB_029bd01c;
				}
				uVar23 = uVar23 - 1;
				piVar25 = piVar25 + 4;
			} while (uVar23 != 0);
		}
		pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_ICollection<Vector2>_TypeInfo,0);
		LAB_029bd01c:
		iVar17 = (*pVVar18.methodPtr)(profile,pVVar18.method);
		if (capFront) {
			pSVar20 = profile.klass;
			iVar17 = iVar17 + -1;
			uVar10._0_1_ = (pSVar20._2).rank;
			uVar10._1_1_ = (pSVar20._2).minimumAlignment;
			uVar23 = (ulong)uVar10;
			if (uVar23 != 0) {
				piVar25 = &((pSVar20._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
						pVVar18 = pSVar20.vtable + *piVar25;
						goto LAB_029bd080;
					}
					uVar23 = uVar23 - 1;
					piVar25 = piVar25 + 4;
				} while (uVar23 != 0);
			}
			pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bd080:
			fVar30 = (float)(*pVVar18.methodPtr)(profile,iVar17,pVVar18.method);
			fVar34 = 1e-06;
			if (1e-06 < fVar30) {
				pSVar20 = profile.klass;
				uVar11._0_1_ = (pSVar20._2).rank;
				uVar11._1_1_ = (pSVar20._2).minimumAlignment;
				uVar23 = (ulong)uVar11;
				if (uVar23 != 0) {
					piVar25 = &((pSVar20._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
							pVVar18 = pSVar20.vtable + *piVar25;
							goto LAB_029bd118;
						}
						uVar23 = uVar23 - 1;
						piVar25 = piVar25 + 4;
					} while (uVar23 != 0);
				}
				fVar34 = 1e-06;
				pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bd118:
				fVar30 = (float)(*pVVar18.methodPtr)(profile,iVar17,pVVar18.method);
				pSVar20 = profile.klass;
				uVar12._0_1_ = (pSVar20._2).rank;
				uVar12._1_1_ = (pSVar20._2).minimumAlignment;
				uVar23 = (ulong)uVar12;
				if (uVar23 != 0) {
					piVar25 = &((pSVar20._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar25 + -2)).interfaceType == System_Collections_Generic_IList<Vector2>_TypeInfo) {
							pVVar18 = pSVar20.vtable + *piVar25;
							goto LAB_029bd178;
						}
						uVar23 = uVar23 - 1;
						piVar25 = piVar25 + 4;
					} while (uVar23 != 0);
				}
				pVVar18 = (VirtualInvokeData *) func_0x025e35b8(profile,System_Collections_Generic_IList<Vector2>_TypeInfo,0);
		LAB_029bd178:
				(*pVVar18.methodPtr)(profile,iVar17,pVVar18.method);
				pMVar19 = 0x1;
				if (0 < segments) {
					iVar17 = 0;
					do {
						fVar27 = (float)iVar17;
						iVar17 = iVar17 + 1;
						func_0x05699b70((fVar27 * 3.1415927 + fVar27 * 3.1415927) / (float)segments + angle0, &stack0xffffffffffffff8c,&stack0xffffffffffffff88);
						func_0x05699b70(((float)iVar17 * 3.1415927 + (float)iVar17 * 3.1415927) / (float)segments + angle0,&stack0xffffffffffffff84,&stack0xffffffffffffff80);
						c_00.y = (float)((ulong)unaff_d11 >> 0x20) * fVar30;
						c_00.x = (float)unaff_d11 * fVar30;
						c_00.z = fVar34;
						auVar14._4_8_ = 0;
						auVar14._0_4_ = fVar34;
						b_00.y = (float)((ulong)unaff_d10 >> 0x20) * fVar30;
						b_00.x = (float)unaff_d10 * fVar30;
						b_00.z = fVar34;
						Wardraft_Weapons_Attachments_MeshKit.Tri(this,(UnityEngine_Vector3_o)(auVar14 << 0x40),b_00,c_00,cell,pMVar19);
					} while (segments != iVar17);
				}
				return;
			}
		}
		return;
	}

	public void Disc(float r, float z, int segments, bool front, int cell, float angle0 = 0)
	{
		undefined1 auVar1 [12];
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o c;
		MethodInfo *method_00;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o b;
		float fStack_80;
		float fStack_7c;
		float fStack_78;
		float fStack_74;

		method_00 = (ulong)front;
		if (0 < segments) {
			iVar4 = 0;
			do {
				fVar5 = (float)iVar4;
				iVar4 = iVar4 + 1;
				func_0x05699b70((fVar5 * 3.1415927 + fVar5 * 3.1415927) / (float)segments + angle0,&fStack_74, &fStack_78);
				fVar7 = fStack_78 * r;
				fVar8 = fStack_74 * r;
				func_0x05699b70(((float)iVar4 * 3.1415927 + (float)iVar4 * 3.1415927) / (float)segments + angle0,&fStack_7c,&fStack_80);
				fVar6 = fVar8;
				fVar5 = fVar7;
				fVar2 = fStack_7c * r;
				fVar3 = fStack_80 * r;
				if (!front) {
					fVar6 = fStack_7c * r;
					fVar5 = fStack_80 * r;
					fVar2 = fVar8;
					fVar3 = fVar7;
				}
				c.y = fVar2;
				c.x = fVar3;
				c.z = z;
				auVar1._4_8_ = 0;
				auVar1._0_4_ = z;
				b.y = fVar6;
				b.x = fVar5;
				b.z = z;
				Wardraft_Weapons_Attachments_MeshKit.Tri(this,(UnityEngine_Vector3_o)(auVar1 << 0x40),b,c,cell,method_00);
			} while (segments != iVar4);
		}
		return;
	}

	public void Ring(float r0, float r1, float z, int segments, bool front, int cell)
	{
		float fVar1;
		float fVar2;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o d;
		float fVar3;
		float fVar4;
		MethodInfo *method_00;
		int iVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o b;
		float fStack_80;
		float fStack_7c;
		float fStack_78;
		float fStack_74;

		method_00 = (ulong)front;
		if (0 < segments) {
			iVar5 = 0;
			do {
				fVar6 = (float)iVar5;
				iVar5 = iVar5 + 1;
				func_0x05699b70((fVar6 * 3.1415927 + fVar6 * 3.1415927) / (float)segments,&fStack_74, &fStack_78);
				fVar4 = fStack_74;
				fVar3 = fStack_78;
				fVar8 = fStack_78 * r0;
				fVar9 = fStack_74 * r0;
				func_0x05699b70(((float)iVar5 * 3.1415927 + (float)iVar5 * 3.1415927) / (float)segments, &fStack_7c,&fStack_80);
				fVar7 = fStack_7c * r0;
				fVar6 = fStack_80 * r0;
				fVar1 = fVar4 * r1;
				fVar2 = fVar3 * r1;
				if (!front) {
					fVar7 = fVar4 * r1;
					fVar6 = fVar3 * r1;
					fVar1 = fStack_7c * r0;
					fVar2 = fStack_80 * r0;
				}
				c.y = fStack_7c * r1;
				c.x = fStack_80 * r1;
				c.z = z;
				d.y = fVar7;
				d.x = fVar6;
				d.z = z;
				a.y = fVar9;
				a.x = fVar8;
				a.z = z;
				b.y = fVar1;
				b.x = fVar2;
				b.z = z;
				Wardraft_Weapons_Attachments_MeshKit.Quad(this,a,b,c,d,cell,method_00);
			} while (segments != iVar5);
		}
		return;
	}

	public void ProfileX(IList<Vector2> yzIn, float x0, float x1, int cell)
	{
		int iVar1;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o d;
		System_Collections_Generic_List_Vector2__o *__this_00;
		MethodInfo *pMVar2;
		int iVar3;
		int iVar4;
		float fVar5;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o a_01;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector2_o UVar6;
		UnityEngine_Vector2_o UVar7;
		UnityEngine_Vector2_o UVar8;
		UnityEngine_Vector2_o UVar9;
		UnityEngine_Vector2_o UVar10;
		UnityEngine_Vector2_o UVar11;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_00,yzIn, Method_System_Collections_Generic_List<Vector2>__ctor__);
		if (__this_00 != null) {
			iVar4 = __this_00._size;
			if (0 < iVar4) {
				iVar3 = 0;
				fVar5 = 0.0;
				do {
					UVar6 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					iVar4 = __this_00._size;
					iVar3 = iVar3 + 1;
					iVar1 = 0;
					if (iVar4 != 0) {
						iVar1 = iVar3 / iVar4;
					}
					UVar7 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3 - iVar1 * iVar4,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					iVar4 = __this_00._size;
					fVar5 = fVar5 + (UVar6.x * UVar7.y - UVar6.y * UVar7.x);
				} while (iVar3 < iVar4);
				if (0.0 < fVar5) {
					System_Collections_Generic_List<Vector2>.Reverse(__this_00, Method_System_Collections_Generic_List<Vector2>_Reverse__);
					iVar4 = __this_00._size;
				}
			}
			if (0 < iVar4) {
				iVar3 = 0;
				do {
					UVar6 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					iVar1 = 0;
					if (iVar4 + -1 != iVar3) {
						iVar1 = iVar3 + 1;
					}
					iVar3 = iVar3 + 1;
					pMVar2 = Method_System_Collections_Generic_List<Vector2>_get_Item__;
					UVar7 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
					c.y = UVar7.x;
					c.x = x1;
					c.z = UVar7.y;
					d.y = UVar6.x;
					d.x = x1;
					d.z = UVar6.y;
					a.y = UVar6.x;
					a.x = x0;
					a.z = (float)((ulong)UVar6 >> 0x20);
					b.y = UVar7.x;
					b.x = x0;
					b.z = (float)((ulong)UVar7 >> 0x20);
					Wardraft_Weapons_Attachments_MeshKit.Quad(this,a,b,c,d,cell,pMVar2);
				} while (iVar4 != iVar3);
				if (2 < iVar4) {
					iVar3 = 2;
					do {
						UVar6 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,0,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar7 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,0,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar8 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar9 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						iVar1 = iVar3 + -1;
						UVar10 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						pMVar2 = Method_System_Collections_Generic_List<Vector2>_get_Item__;
						UVar11 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						c_00.y = UVar10.x;
						c_00.x = x1;
						c_00.z = UVar11.y;
						a_00.y = UVar6.x;
						a_00.x = x1;
						a_00.z = (float)((ulong)UVar7 >> 0x20);
						b_00.y = UVar8.x;
						b_00.x = x1;
						b_00.z = (float)((ulong)UVar9 >> 0x20);
						Wardraft_Weapons_Attachments_MeshKit.Tri(this,a_00,b_00,c_00,cell,pMVar2);
						UVar6 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,0,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar7 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,0,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar8 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar9 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar1,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						UVar10 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						pMVar2 = Method_System_Collections_Generic_List<Vector2>_get_Item__;
						UVar11 = System_Collections_Generic_List<Vector2>.get_Item(__this_00,iVar3,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
						c_01.y = UVar10.x;
						c_01.x = x0;
						c_01.z = UVar11.y;
						a_01.y = UVar6.x;
						a_01.x = x0;
						a_01.z = (float)((ulong)UVar7 >> 0x20);
						b_01.y = UVar8.x;
						b_01.x = x0;
						b_01.z = (float)((ulong)UVar9 >> 0x20);
						Wardraft_Weapons_Attachments_MeshKit.Tri(this,a_01,b_01,c_01,cell,pMVar2);
						iVar3 = iVar3 + 1;
					} while (iVar3 != iVar4);
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public Mesh ToMesh(string name)
	{
		UnityEngine_Object_o *__this_00;
		System_Collections_Generic_List_Vector3__o *inVertices;

		__this_00 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(__this_00);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			inVertices = this.v;
			if (inVertices != null) {
				if (65000 < inVertices._size) {
					UnityEngine_Mesh.set_indexFormat(__this_00,1);
					inVertices = this.v;
				}
				UnityEngine_Mesh.SetVertices(__this_00,inVertices);
				UnityEngine_Mesh.SetNormals(__this_00,this.n);
				UnityEngine_Mesh.SetUVs(__this_00,0,this.uv);
				UnityEngine_Mesh.SetTriangles(__this_00,this.t,0);
				UnityEngine_Mesh.RecalculateBounds(__this_00);
				UnityEngine_Mesh.RecalculateTangents(__this_00);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	public int get_TriCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.t != null) {
			return this.t._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		System_Collections_Generic_List_Vector3__o *pSVar16;
		System_Collections_Generic_List_Vector2__o *__this_00;
		System_Collections_Generic_List_int__o *pSVar17;
		MethodInfo *extraout_x1;
		UnityEngine_Matrix4x4_StaticFields *pUVar18;

		pSVar16 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(pSVar16,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.v = pSVar16;
		func_0x026009b8(&this.v,pSVar16);
		pSVar16 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar16,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.n = pSVar16;
		func_0x026009b8(&this.n,pSVar16);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_00,Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.uv = __this_00;
		func_0x026009b8(&this.uv,__this_00);
		pSVar17 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar17,Method_System_Collections_Generic_List<int>__ctor__);
		this.t = pSVar17;
		func_0x026009b8(&this.t,pSVar17);
		pUVar18 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
		fVar5 = (pUVar18.identityMatrix).m32;
		fVar6 = (pUVar18.identityMatrix).m02;
		fVar7 = (pUVar18.identityMatrix).m12;
		fVar1 = (pUVar18.identityMatrix).m23;
		fVar2 = (pUVar18.identityMatrix).m33;
		fVar3 = (pUVar18.identityMatrix).m03;
		fVar4 = (pUVar18.identityMatrix).m13;
		fVar12 = (pUVar18.identityMatrix).m20;
		fVar13 = (pUVar18.identityMatrix).m30;
		fVar14 = (pUVar18.identityMatrix).m00;
		fVar15 = (pUVar18.identityMatrix).m10;
		fVar8 = (pUVar18.identityMatrix).m21;
		fVar9 = (pUVar18.identityMatrix).m31;
		fVar10 = (pUVar18.identityMatrix).m01;
		fVar11 = (pUVar18.identityMatrix).m11;
		(this.m).m22 = (pUVar18.identityMatrix).m22;
		(this.m).m32 = fVar5;
		(this.m).m02 = fVar6;
		(this.m).m12 = fVar7;
		(this.m).m23 = fVar1;
		(this.m).m33 = fVar2;
		(this.m).m03 = fVar3;
		(this.m).m13 = fVar4;
		(this.m).m20 = fVar12;
		(this.m).m30 = fVar13;
		(this.m).m00 = fVar14;
		(this.m).m10 = fVar15;
		(this.m).m21 = fVar8;
		(this.m).m31 = fVar9;
		(this.m).m01 = fVar10;
		(this.m).m11 = fVar11;
		pSVar17 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar17,Method_System_Collections_Generic_List<int>__ctor__);
		this.cells = pSVar17;
		func_0x026009b8(&this.cells,pSVar17);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array *array;
		Wardraft_Weapons_Attachments_MeshKit_StaticFields *pWVar4;

		array = func_0x02600adc(int___TypeInfo,0xb);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_5DD76E06EF5E6B7DDB5517623187ED04CB5636C201BCF18715F056A90C2F3946);
		Wardraft_Weapons_Attachments_MeshKit.AtlasSwatch = array;
		pWVar4 = Wardraft_Weapons_Attachments_MeshKit_TypeInfo.static_fields;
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

	[CompilerGenerated]
	internal static Vector2 <ProjectFace>g__P|14_0(Vector3 q, ref MeshKit.<>c__DisplayClass14_0 )
	{
		undefined1 auVar1 [16];
		undefined1 auVar2 [16];

		if (*param_4 != 0) {
			if (*param_4 == 1) {
				param_2 = param_3;
			}
			auVar1._8_8_ = param_2;
			auVar1._0_8_ = param_1;
			return auVar1;
		}
		auVar2._8_8_ = param_2;
		auVar2._0_8_ = param_3;
		return auVar2;
	}
}

