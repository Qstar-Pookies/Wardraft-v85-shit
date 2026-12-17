// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct DropMeshes.B.<>c__DisplayClass8_0 // TypeDefIndex: 486
{
	// Fields
	public Vector3 center; // 0x0
	public Quaternion rot; // 0xC
	public Vector3 h; // 0x1C
}

// Namespace: 
[CompilerGenerated]
private struct DropMeshes.B.<>c__DisplayClass9_0 // TypeDefIndex: 487
{
	// Fields
	public int sides; // 0x0
	public Vector3 origin; // 0x4
	public Vector2 squash; // 0x10
}

// Namespace: 
private sealed class DropMeshes.B // TypeDefIndex: 488
{
	// Fields
	public readonly List<Vector3> v; // 0x10
	public readonly List<Vector3> n; // 0x18
	public readonly List<Vector2> uv; // 0x20
	public readonly List<Color> c; // 0x28
	public readonly List<int> t; // 0x30

	// Methods

	public void Quad(Vector3 a, Vector3 b, Vector3 cc, Vector3 d, Color col)
	{
		int item;
		int item_00;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Vector3_StaticFields *pUVar3;
		System_Int32_array *pSVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o nn;
		UnityEngine_Vector3_o nn_00;
		UnityEngine_Vector3_o nn_01;
		UnityEngine_Vector3_o nn_02;

		fVar5 = b.x - a.x;
		fVar10 = b.y - a.y;
		fVar9 = b.z - a.z;
		fVar6 = cc.x - a.x;
		fVar7 = cc.y - a.y;
		fVar8 = cc.z - a.z;
		fVar11 = fVar10 * fVar8 - fVar9 * fVar7;
		fVar8 = fVar9 * fVar6 - fVar5 * fVar8;
		fVar5 = fVar5 * fVar7 - fVar10 * fVar6;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		fVar6 = SQRT(fVar5 * fVar5 + fVar11 * fVar11 + fVar8 * fVar8);
		if (fVar6 <= 1e-05) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar11 = (pUVar3.zeroVector).x;
			fVar8 = (pUVar3.zeroVector).y;
			fVar5 = (pUVar3.zeroVector).z;
		}
		else {
			fVar11 = fVar11 / fVar6;
			fVar8 = fVar8 / fVar6;
			fVar5 = fVar5 / fVar6;
		}
		if (this.v != null) {
			item_00 = this.v._size;
			nn.y = fVar8;
			nn.x = fVar11;
			nn.z = fVar5;
			Wardraft_Match_DropMeshes_B.Add(this,a,nn,col,method);
			nn_00.y = fVar8;
			nn_00.x = fVar11;
			nn_00.z = fVar5;
			Wardraft_Match_DropMeshes_B.Add(this,b,nn_00,col,method_00);
			nn_01.y = fVar8;
			nn_01.x = fVar11;
			nn_01.z = fVar5;
			Wardraft_Match_DropMeshes_B.Add(this,cc,nn_01,col,method_01);
			nn_02.y = fVar8;
			nn_02.x = fVar11;
			nn_02.z = fVar5;
			Wardraft_Match_DropMeshes_B.Add(this,d,nn_02,col,method_02);
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			__this_00 = this.t;
			if (__this_00 != null) {
				pSVar4 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar4 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar4.Length) {
						__this_00._size = uVar1 + 1;
						pSVar4[(int)uVar1] = item_00;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.t;
						if (__this_00 == null) goto LAB_027ae24c;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar4 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar4 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar4.Length) {
							__this_00._size = uVar1 + 1;
							pSVar4[(int)uVar1] = item_00 + 1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00 + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.t;
							if (__this_00 == null) goto LAB_027ae24c;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar4 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar4 != null) {
							uVar1 = __this_00._size;
							item = item_00 + 2;
							if (uVar1 < (uint)pSVar4.Length) {
								__this_00._size = uVar1 + 1;
								pSVar4[(int)uVar1] = item;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								__this_00 = this.t;
								if (__this_00 == null) goto LAB_027ae24c;
							}
							pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
							pSVar4 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar4 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar4.Length) {
									__this_00._size = uVar1 + 1;
									pSVar4[(int)uVar1] = item_00;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,item_00, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									__this_00 = this.t;
									if (__this_00 == null) goto LAB_027ae24c;
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								pSVar4 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar4 != null) {
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pSVar4.Length) {
										__this_00._size = uVar1 + 1;
										pSVar4[(int)uVar1] = item;
									}
									else {
										System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										__this_00 = this.t;
										if (__this_00 == null) goto LAB_027ae24c;
									}
									pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
									pSVar4 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar4 != null) {
										uVar1 = __this_00._size;
										if (uVar1 < (uint)pSVar4.Length) {
											__this_00._size = uVar1 + 1;
											pSVar4[(int)uVar1] = item_00 + 3;
											return;
										}
										uVar1 = __this_00._size;
										FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
										pSVar4 = __this_00._items;
										__this_00._size = uVar1 + 1;
										if (pSVar4 != null) {
											if (uVar1 < (uint)pSVar4.Length) {
												pSVar4[(int)uVar1] = item_00 + 3;
												return;
											}
											ThrowIndexOutOfRangeException();
										}
										ThrowNullReferenceException();
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_027ae24c:
		ThrowNullReferenceException();
	}

	public void Tri(Vector3 a, Vector3 b, Vector3 cc, Color col)
	{
		int item;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar3;
		System_Int32_array *pSVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o nn;
		UnityEngine_Vector3_o nn_00;
		UnityEngine_Vector3_o nn_01;

		fVar5 = b.x - a.x;
		fVar10 = b.y - a.y;
		fVar6 = b.z - a.z;
		fVar7 = cc.x - a.x;
		fVar8 = cc.y - a.y;
		fVar9 = cc.z - a.z;
		fVar11 = fVar10 * fVar9 - fVar6 * fVar8;
		fVar6 = fVar6 * fVar7 - fVar5 * fVar9;
		fVar5 = fVar5 * fVar8 - fVar10 * fVar7;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_01;
		}
		fVar7 = SQRT(fVar5 * fVar5 + fVar11 * fVar11 + fVar6 * fVar6);
		if (fVar7 <= 1e-05) {
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar11 = (pUVar3.zeroVector).x;
			fVar6 = (pUVar3.zeroVector).y;
			fVar5 = (pUVar3.zeroVector).z;
		}
		else {
			fVar11 = fVar11 / fVar7;
			fVar6 = fVar6 / fVar7;
			fVar5 = fVar5 / fVar7;
		}
		if (this.v != null) {
			item = this.v._size;
			nn.y = fVar6;
			nn.x = fVar11;
			nn.z = fVar5;
			Wardraft_Match_DropMeshes_B.Add(this,a,nn,col,method);
			nn_00.y = fVar6;
			nn_00.x = fVar11;
			nn_00.z = fVar5;
			Wardraft_Match_DropMeshes_B.Add(this,b,nn_00,col,method_00);
			nn_01.y = fVar6;
			nn_01.x = fVar11;
			nn_01.z = fVar5;
			Wardraft_Match_DropMeshes_B.Add(this,cc,nn_01,col,method_01);
			pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
			__this_00 = this.t;
			if (__this_00 != null) {
				pSVar4 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pSVar4 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar4.Length) {
						__this_00._size = uVar1 + 1;
						pSVar4[(int)uVar1] = item;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(__this_00,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						__this_00 = this.t;
						if (__this_00 == null) goto LAB_027add6c;
					}
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar4 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pSVar4 != null) {
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pSVar4.Length) {
							__this_00._size = uVar1 + 1;
							pSVar4[(int)uVar1] = item + 1;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_00,item + 1, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							__this_00 = this.t;
							if (__this_00 == null) goto LAB_027add6c;
						}
						pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
						pSVar4 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pSVar4 != null) {
							uVar1 = __this_00._size;
							if (uVar1 < (uint)pSVar4.Length) {
								__this_00._size = uVar1 + 1;
								pSVar4[(int)uVar1] = item + 2;
								return;
							}
							uVar1 = __this_00._size;
							FUN_035f38b4(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
							pSVar4 = __this_00._items;
							__this_00._size = uVar1 + 1;
							if (pSVar4 != null) {
								if (uVar1 < (uint)pSVar4.Length) {
									pSVar4[(int)uVar1] = item + 2;
									return;
								}
								ThrowIndexOutOfRangeException();
							}
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		LAB_027add6c:
		ThrowNullReferenceException();
	}

	private void Add(Vector3 p, Vector3 nn, Color col)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_Vector3__o *pSVar3;
		System_Collections_Generic_List_Color__o *__this_00;
		System_Collections_Generic_List_Vector2__o *pSVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Color_array *pUVar6;
		UnityEngine_Vector2_array *pUVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;

		fVar12 = p.z;
		fVar10 = p.y;
		fVar8 = p.x;
		pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
		pSVar3 = this.v;
		if (pSVar3 != null) {
			pUVar5 = pSVar3._items;
			pSVar3._version = pSVar3._version + 1;
			if (pUVar5 != null) {
				uVar1 = pSVar3._size;
				if (uVar1 < (uint)pUVar5.Length) {
					pSVar3._size = uVar1 + 1;
					pUVar5[(int)uVar1].x = fVar8;
					pUVar5[(int)uVar1].y = fVar10;
					pUVar5[(int)uVar1].z = fVar12;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar3,p,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pSVar3 = this.n;
				if (pSVar3 != null) {
					pUVar5 = pSVar3._items;
					pSVar3._version = pSVar3._version + 1;
					if (pUVar5 != null) {
						uVar1 = pSVar3._size;
						if (uVar1 < (uint)pUVar5.Length) {
							pSVar3._size = uVar1 + 1;
							pUVar5[(int)uVar1].x = nn.x;
							pUVar5[(int)uVar1].y = nn.y;
							pUVar5[(int)uVar1].z = nn.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar3,nn, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pMVar2 = Method_System_Collections_Generic_List<Color>_Add__;
						__this_00 = this.c;
						if (__this_00 != null) {
							pUVar6 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pUVar6 != null) {
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pUVar6.Length) {
									__this_00._size = uVar1 + 1;
									pUVar6[(int)uVar1].r = col.r;
									pUVar6[(int)uVar1].g = col.g;
									pUVar6[(int)uVar1].b = col.b;
									pUVar6[(int)uVar1].a = col.a;
								}
								else {
									System_Collections_Generic_List<Color>.AddWithResize(__this_00,col, *(MethodInfo_34C4EC4 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								pMVar2 = Method_System_Collections_Generic_List<Vector2>_Add__;
								pSVar4 = this.uv;
								fVar9 = ABS(nn.x);
								fVar11 = ABS(nn.y);
								fVar13 = ABS(nn.z);
								if (((fVar9 < fVar11) || (fVar14 = fVar12, fVar9 < fVar13)) && (fVar14 = fVar8, fVar13 <= fVar11)) {
									fVar10 = fVar12;
								}
								if (pSVar4 != null) {
									pUVar7 = pSVar4._items;
									pSVar4._version = pSVar4._version + 1;
									if (pUVar7 != null) {
										uVar1 = pSVar4._size;
										if (uVar1 < (uint)pUVar7.Length) {
											pSVar4._size = uVar1 + 1;
											pUVar7[(int)uVar1].x = fVar14;
											pUVar7[(int)uVar1].y = fVar10;
											return;
										}
										uVar1 = pSVar4._size;
										FUN_036ca818(pSVar4,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
										pUVar7 = pSVar4._items;
										pSVar4._size = uVar1 + 1;
										if (pUVar7 != null) {
											if (uVar1 < (uint)pUVar7.Length) {
												pUVar7[(int)uVar1].x = fVar14;
												pUVar7[(int)uVar1].y = fVar10;
												return;
											}
											ThrowIndexOutOfRangeException();
										}
										ThrowNullReferenceException();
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

	public void Box(Vector3 center, Vector3 size, Quaternion rot, Color col)
	{
		UnityEngine_Vector3_o cc;
		UnityEngine_Vector3_o cc_00;
		UnityEngine_Vector3_o cc_01;
		UnityEngine_Vector3_o cc_02;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o d_00;
		UnityEngine_Vector3_o d_01;
		UnityEngine_Vector3_o d_02;
		UnityEngine_Vector3_o d_03;
		UnityEngine_Vector3_o d_04;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o rotation_00;
		UnityEngine_Quaternion_o rotation_01;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o point_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		undefined8 uVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o a_01;
		UnityEngine_Vector3_o a_02;
		UnityEngine_Vector3_o a_03;
		UnityEngine_Vector3_o a_04;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector3_o b_02;
		UnityEngine_Vector3_o b_03;
		UnityEngine_Vector3_o b_04;
		float fStack_78;
		float fStack_74;
		float fStack_70;
		UnityEngine_Quaternion_o UStack_6c;
		float fStack_5c;
		float fStack_58;
		float fStack_54;

		fStack_70 = center.z;
		fStack_74 = center.y;
		fStack_78 = center.x;
		fStack_5c = size.x * 0.5;
		fStack_58 = size.y * 0.5;
		fStack_54 = size.z * 0.5;
		uVar3 = 0xbf800000;
		fVar8 = 1.0;
		UStack_6c.z = rot.z;
		UStack_6c.w = rot.w;
		UStack_6c.x = rot.x;
		UStack_6c.y = rot.y;
		a.x = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		uVar4 = 0xbf800000;
		uVar14 = 0x3f800000;
		uVar1 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		fVar12 = fStack_70;
		fVar11 = fStack_74;
		fVar10 = fStack_78;
		rotation.z = UStack_6c.z;
		rotation.w = UStack_6c.w;
		rotation.x = UStack_6c.x;
		rotation.y = UStack_6c.y;
		point.y = fStack_58;
		point.x = fStack_5c;
		point.z = fStack_54;
		UVar15 = UnityEngine_Quaternion.op_Multiply(rotation,point);
		uVar5 = 0x3f800000;
		fVar9 = 1.0;
		uVar2 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		UVar16.y = fVar11 + UVar15.y;
		UVar16.x = fVar10 + UVar15.x;
		UVar16.z = fVar12 + UVar15.z;
		d.y = (float)uVar5;
		d.x = (float)uVar2;
		d.z = fVar9;
		a.y = (float)uVar3;
		a.z = fVar8;
		b.y = (float)uVar4;
		b.x = (float)uVar1;
		b.z = (float)uVar14;
		Wardraft_Match_DropMeshes_B.Quad(this,a,b,UVar16,d,col,method_00);
		uVar4 = 0xbf800000;
		fVar10 = -1.0;
		a_00.x = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		uVar5 = 0xbf800000;
		uVar14 = 0xbf800000;
		uVar1 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		uVar6 = 0x3f800000;
		fVar11 = -1.0;
		uVar2 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		uVar7 = 0x3f800000;
		fVar12 = -1.0;
		uVar3 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		UVar15.y = (float)uVar6;
		UVar15.x = (float)uVar2;
		UVar15.z = fVar11;
		d_00.y = (float)uVar7;
		d_00.x = (float)uVar3;
		d_00.z = fVar12;
		a_00.y = (float)uVar4;
		a_00.z = fVar10;
		b_00.y = (float)uVar5;
		b_00.x = (float)uVar1;
		b_00.z = (float)uVar14;
		Wardraft_Match_DropMeshes_B.Quad(this,a_00,b_00,UVar15,d_00,col,method_01);
		uVar3 = 0xbf800000;
		fVar8 = 1.0;
		a_01.x = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		uVar4 = 0xbf800000;
		uVar14 = 0xbf800000;
		uVar1 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		uVar5 = 0x3f800000;
		fVar9 = -1.0;
		uVar2 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		fVar12 = fStack_70;
		fVar11 = fStack_74;
		fVar10 = fStack_78;
		rotation_00.z = UStack_6c.z;
		rotation_00.w = UStack_6c.w;
		rotation_00.x = UStack_6c.x;
		rotation_00.y = UStack_6c.y;
		point_00.y = fStack_58;
		point_00.x = fStack_5c;
		point_00.z = fStack_54;
		UVar16 = UnityEngine_Quaternion.op_Multiply(rotation_00,point_00);
		cc.y = (float)uVar5;
		cc.x = (float)uVar2;
		cc.z = fVar9;
		d_01.y = fVar11 + UVar16.y;
		d_01.x = fVar10 + UVar16.x;
		d_01.z = fVar12 + UVar16.z;
		a_01.y = (float)uVar3;
		a_01.z = fVar8;
		b_01.y = (float)uVar4;
		b_01.x = (float)uVar1;
		b_01.z = (float)uVar14;
		Wardraft_Match_DropMeshes_B.Quad(this,a_01,b_01,cc,d_01,col,method_02);
		uVar4 = 0xbf800000;
		fVar10 = -1.0;
		a_02.x = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		uVar5 = 0xbf800000;
		uVar14 = 0x3f800000;
		uVar1 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		uVar6 = 0x3f800000;
		fVar11 = 1.0;
		uVar2 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		uVar7 = 0x3f800000;
		fVar12 = -1.0;
		uVar3 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		cc_00.y = (float)uVar6;
		cc_00.x = (float)uVar2;
		cc_00.z = fVar11;
		d_02.y = (float)uVar7;
		d_02.x = (float)uVar3;
		d_02.z = fVar12;
		a_02.y = (float)uVar4;
		a_02.z = fVar10;
		b_02.y = (float)uVar5;
		b_02.x = (float)uVar1;
		b_02.z = (float)uVar14;
		Wardraft_Match_DropMeshes_B.Quad(this,a_02,b_02,cc_00,d_02,col,method_03);
		uVar3 = 0x3f800000;
		fVar8 = 1.0;
		a_03.x = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		fVar12 = fStack_70;
		fVar11 = fStack_74;
		fVar10 = fStack_78;
		rotation_01.z = UStack_6c.z;
		rotation_01.w = UStack_6c.w;
		rotation_01.x = UStack_6c.x;
		rotation_01.y = UStack_6c.y;
		point_01.y = fStack_58;
		point_01.x = fStack_5c;
		point_01.z = fStack_54;
		UVar16 = UnityEngine_Quaternion.op_Multiply(rotation_01,point_01);
		uVar4 = 0x3f800000;
		fVar9 = -1.0;
		uVar1 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		uVar5 = 0x3f800000;
		fVar13 = -1.0;
		uVar2 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		cc_01.y = (float)uVar4;
		cc_01.x = (float)uVar1;
		cc_01.z = fVar9;
		d_03.y = (float)uVar5;
		d_03.x = (float)uVar2;
		d_03.z = fVar13;
		a_03.y = (float)uVar3;
		a_03.z = fVar8;
		b_03.y = fVar11 + UVar16.y;
		b_03.x = fVar10 + UVar16.x;
		b_03.z = fVar12 + UVar16.z;
		Wardraft_Match_DropMeshes_B.Quad(this,a_03,b_03,cc_01,d_03,col,method_04);
		uVar4 = 0xbf800000;
		fVar10 = -1.0;
		a_04.x = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		uVar5 = 0xbf800000;
		uVar14 = 0xbf800000;
		uVar1 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		uVar6 = 0xbf800000;
		fVar11 = 1.0;
		uVar2 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0x3f800000,&fStack_78);
		uVar7 = 0xbf800000;
		fVar12 = 1.0;
		uVar3 = Wardraft_Match_DropMeshes_B.<Box>g__P_8_0(0xbf800000,&fStack_78);
		cc_02.y = (float)uVar6;
		cc_02.x = (float)uVar2;
		cc_02.z = fVar11;
		d_04.y = (float)uVar7;
		d_04.x = (float)uVar3;
		d_04.z = fVar12;
		a_04.y = (float)uVar4;
		a_04.z = fVar10;
		b_04.y = (float)uVar5;
		b_04.x = (float)uVar1;
		b_04.z = (float)uVar14;
		Wardraft_Match_DropMeshes_B.Quad(this,a_04,b_04,cc_02,d_04,col,method_05);
		return;
	}

	public void Prism(Vector3 origin, int sides, float z0, float z1, float r0, float r1, Vector2 squash, Color col)
	{
		int iVar1;
		int iVar2;
		UnityEngine_Vector3_o cc;
		UnityEngine_Vector3_o cc_00;
		UnityEngine_Vector3_o cc_01;
		UnityEngine_Vector3_o d;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		int iVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o a_01;
		float fStack_a8;
		float fStack_a4;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_94;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;
		float fStack_38;
		float fStack_34;

		fVar8 = origin.y;
		fVar4 = origin.x;
		if (0 < sides) {
			fVar9 = (float)sides;
			fVar12 = origin.z + z0;
			fVar5 = origin.z + z1;
			iVar3 = 0;
			do {
				fVar6 = (((float)iVar3 + 0.5) / fVar9) * 3.1415927;
				iVar1 = iVar3 + 1;
				iVar2 = 0;
				if (sides + -1 != iVar3) {
					iVar2 = iVar3 + 1;
				}
				func_0x05699b70(fVar6 + fVar6,&fStack_34,&fStack_38);
				fVar11 = fStack_34;
				fVar6 = fStack_38;
				fVar7 = (((float)iVar2 + 0.5) / fVar9) * 3.1415927;
				fVar10 = fStack_38 * r0;
				a.y = fVar8 + squash.y * fStack_34 * r0;
				func_0x05699b70(fVar7 + fVar7,&fStack_84,&fStack_88);
				a.x = fVar4 + squash.x * fVar10;
				b.x = fVar4 + squash.x * fStack_88 * r0;
				b.y = fVar8 + squash.y * fStack_84 * r0;
				cc.y = fVar8 + squash.y * fStack_84 * r1;
				cc.x = fVar4 + squash.x * fStack_88 * r1;
				cc.z = fVar5;
				d.y = fVar8 + squash.y * fVar11 * r1;
				d.x = fVar4 + squash.x * fVar6 * r1;
				d.z = fVar5;
				b.z = fVar12;
				a.z = fVar12;
				Wardraft_Match_DropMeshes_B.Quad(this,a,b,cc,d,col,method_00);
				iVar3 = iVar1;
			} while (sides != iVar1);
			if (0 < sides) {
				a_00.x = fVar4 + 0.0;
				iVar3 = 1;
				do {
					iVar1 = 0;
					if (iVar3 != sides) {
						iVar1 = iVar3;
					}
					if (0.0001 < r0) {
						fVar6 = (((float)iVar1 + 0.5) / fVar9) * 3.1415927;
						func_0x05699b70(fVar6 + fVar6,&fStack_8c,&fStack_90);
						fVar11 = fStack_90 * r0;
						fVar6 = fStack_8c * r0;
						fVar7 = (((float)(iVar3 + -1) + 0.5) / fVar9) * 3.1415927;
						func_0x05699b70(fVar7 + fVar7,&fStack_94,&fStack_98);
						a_00.y = fVar8 + 0.0;
						b_00.y = fVar8 + squash.y * fVar6;
						b_00.x = fVar4 + squash.x * fVar11;
						cc_00.y = fVar8 + squash.y * fStack_94 * r0;
						cc_00.x = fVar4 + squash.x * fStack_98 * r0;
						cc_00.z = fVar12;
						b_00.z = fVar12;
						a_00.z = fVar12;
						Wardraft_Match_DropMeshes_B.Tri(this,a_00,b_00,cc_00,col,method_01);
					}
					if (0.0001 < r1) {
						fVar6 = (((float)(iVar3 + -1) + 0.5) / fVar9) * 3.1415927;
						func_0x05699b70(fVar6 + fVar6,&fStack_9c,&fStack_a0);
						fVar11 = fStack_a0 * r1;
						fVar6 = fStack_9c * r1;
						fVar7 = (((float)iVar1 + 0.5) / fVar9) * 3.1415927;
						func_0x05699b70(fVar7 + fVar7,&fStack_a4,&fStack_a8);
						a_01.y = fVar8 + 0.0;
						a_01.x = a_00.x;
						b_01.y = fVar8 + squash.y * fVar6;
						b_01.x = fVar4 + squash.x * fVar11;
						cc_01.y = fVar8 + squash.y * fStack_a4 * r1;
						cc_01.x = fVar4 + squash.x * fStack_a8 * r1;
						cc_01.z = fVar5;
						b_01.z = fVar5;
						a_01.z = fVar5;
						Wardraft_Match_DropMeshes_B.Tri(this,a_01,b_01,cc_01,col,method_02);
					}
					iVar3 = iVar3 + 1;
				} while (iVar3 - sides != 1);
			}
		}
		return;
	}

	public Mesh Build(string name)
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
				UnityEngine_Mesh.SetColors(__this_00,this.c);
				UnityEngine_Mesh.SetTriangles(__this_00,this.t,0);
				UnityEngine_Mesh.RecalculateBounds(__this_00);
				UnityEngine_Mesh.UploadMeshData(__this_00,false);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Vector3__o *pSVar1;
		System_Collections_Generic_List_Vector2__o *__this_00;
		System_Collections_Generic_List_Color__o *__this_01;
		System_Collections_Generic_List_int__o *__this_02;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(pSVar1,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.v = pSVar1;
		func_0x026009b8(&this.v,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar1,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.n = pSVar1;
		func_0x026009b8(&this.n,pSVar1);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(__this_00,Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.uv = __this_00;
		func_0x026009b8(&this.uv,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
		System_Collections_Generic_List<Color>.ctor(__this_01,Method_System_Collections_Generic_List<Color>__ctor__);
		this.c = __this_01;
		func_0x026009b8(&this.c,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_02,Method_System_Collections_Generic_List<int>__ctor__);
		this.t = __this_02;
		func_0x026009b8(&this.t,__this_02);
		return;
	}

	[CompilerGenerated]
	internal static Vector3 <Box>g__P|8_0(float x, float y, float z, ref DropMeshes.B.<>c__DisplayClass8_0 )
	{
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		fVar1 = *param_4;
		UVar2.x = param_4[7] * param_1;
		UVar2.y = param_4[8] * param_2;
		UVar2.z = param_4[9] * param_3;
		UVar2 = UnityEngine_Quaternion.op_Multiply(*(param_4 + 3),UVar2);
		return fVar1 + UVar2.x;
	}

	[CompilerGenerated]
	internal static Vector3 <Prism>g__Ring|9_0(int k, float z, float r, ref DropMeshes.B.<>c__DisplayClass9_0 )
	{
		float fVar1;
		undefined1 auStack_38 [4];
		undefined1 auStack_34 [4];

		fVar1 = (((float)param_1 + 0.5) / (float)*param_2) * 3.1415927;
		func_0x05699b70(fVar1 + fVar1,auStack_34,auStack_38);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct DropMeshes.<>c__DisplayClass24_0 // TypeDefIndex: 489
{
	// Fields
	public int rings; // 0x0
	public float maxPolar; // 0x4
	public int gores; // 0x8
}

// Namespace: Wardraft.Match
public static class DropMeshes // TypeDefIndex: 490
{
	// Fields
	private static Mesh plane; // 0x0
	private static Mesh props; // 0x8
	private static Mesh board; // 0x10
	private static Mesh boardWall; // 0x18
	private static Mesh boardLid; // 0x20
	private static Mesh canopy; // 0x28
	private static Mesh collapsed; // 0x30
	private static Mesh cords; // 0x38
	private static Mesh beacons; // 0x40
	public static readonly Vector3[] PropPositions; // 0x48
	public const float BoardThick = 0.025;
	public const float CanopyRadius = 2.6;
	private static Mesh flare; // 0x50
	public const float FlareLength = 0.32;

	// Properties
	public static Mesh Plane { get; }
	public static Mesh Prop { get; }
	public static Mesh Beacons { get; }
	public static Mesh Canopy { get; }
	public static Mesh Flare { get; }

	// Methods

	public static Mesh get_Plane()
	{
		UnityEngine_Vector2_o *pUVar1;
		UnityEngine_Quaternion_o rot;
		UnityEngine_Quaternion_o rot_00;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_Color_o col_03;
		UnityEngine_Color_o col_04;
		UnityEngine_Color_o col_05;
		UnityEngine_Color_o col_06;
		UnityEngine_Color_o col_07;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		UnityEngine_Vector2_o squash;
		UnityEngine_Vector2_o squash_00;
		UnityEngine_Vector2_o squash_01;
		bool bVar8;
		Wardraft_Match_DropMeshes_B_o *this;
		System_Array_o *array;
		UnityEngine_Mesh_o *pUVar9;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar10;
		UnityEngine_Quaternion_StaticFields *pUVar11;
		ulong uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		UnityEngine_Object_o *x;
		ulong uVar16;
		undefined1 auVar17 [16];
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o center_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o center_01;
		UnityEngine_Quaternion_o UVar18;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o size_02;
		UnityEngine_Vector3_o size_03;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.plane;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar10 = 0x0;
		bVar8 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar8) {
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		LAB_027ab950:
			return Wardraft_Match_DropMeshes.plane;
		}
		auVar17 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo);
		this = auVar17._0_8_;
		Wardraft_Match_DropMeshes_B.ctor(this,auVar17._8_8_);
		pUVar1 = &UnityEngine_Vector2.oneVector;
		squash_01 = *pUVar1;
		squash_00 = *pUVar1;
		squash = *pUVar1;
		if (this != null) {
			col.b = 0.15;
			col.a = 1.0;
			col.r = 0.15;
			col.g = 0.16;
			Wardraft_Match_DropMeshes_B.Prism(this,UnityEngine_Vector3.zeroVector,8,-9.0,7.0,1.6,1.6, squash,col,pMVar10);
			col_00.b = 0.15;
			col_00.a = 1.0;
			col_00.r = 0.15;
			col_00.g = 0.16;
			Wardraft_Match_DropMeshes_B.Prism(this,UnityEngine_Vector3.zeroVector,8,7.0,10.2,1.6,0.35, squash_00,col_00,pMVar10);
			col_01.b = 0.15;
			col_01.a = 1.0;
			col_01.r = 0.15;
			col_01.g = 0.16;
			Wardraft_Match_DropMeshes_B.Prism(this,(UnityEngine_Vector3_o)(ZEXT412(0x3f0ccccd) << 0x20),8,-15.0,-9.0,1.6,0.45, (UnityEngine_Vector2_o)0x3f4000003f800000,col_01,pMVar10);
			UVar18 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbe7a35dd));
			col_03.b = 0.07;
			col_03.a = 1.0;
			col_03.r = 0.05;
			col_03.g = 0.06;
			center.z = 8.6;
			center.x = 0.0;
			center.y = 0.75;
			size.z = 1.0;
			size.x = 1.6;
			size.y = 0.5;
			Wardraft_Match_DropMeshes_B.Box(this,center,size,UVar18,col_03,method_00);
			pMVar10 = extraout_x1;
			pUVar11 = UnityEngine_Quaternion_TypeInfo.static_fields;
			uVar13 = (pUVar11.identityQuaternion).z;
			uVar2 = (pUVar11.identityQuaternion).x;
			uVar3 = (pUVar11.identityQuaternion).y;
			UVar18.y = (float)uVar3;
			UVar18.x = (float)uVar2;
			UVar18.z = (float)uVar13;
			UVar18.w = (pUVar11.identityQuaternion).w;
			col_04.b = 0.15;
			col_04.a = 1.0;
			col_04.r = 0.15;
			col_04.g = 0.16;
			center_00.z = 0.5;
			center_00.x = 0.0;
			center_00.y = 1.7;
			size_00.z = 3.4;
			size_00.x = 32.0;
			size_00.y = 0.35;
			Wardraft_Match_DropMeshes_B.Box(this,center_00,size_00,UVar18,col_04,pMVar10);
			UVar18 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbe567750));
			col_05.b = 0.15;
			col_05.a = 1.0;
			col_05.r = 0.15;
			col_05.g = 0.16;
			size_01.z = 3.2;
			size_01.x = 0.3;
			size_01.y = 5.0;
			Wardraft_Match_DropMeshes_B.Box(this,(UnityEngine_Vector3_o)(ZEXT812(0xc159999a40866666) << 0x20),size_01,UVar18, col_05,method_01);
			pMVar10 = extraout_x1_01;
			pUVar11 = UnityEngine_Quaternion_TypeInfo.static_fields;
			uVar14 = (pUVar11.identityQuaternion).z;
			uVar4 = (pUVar11.identityQuaternion).x;
			uVar5 = (pUVar11.identityQuaternion).y;
			rot.y = (float)uVar5;
			rot.x = (float)uVar4;
			rot.z = (float)uVar14;
			rot.w = (pUVar11.identityQuaternion).w;
			col_06.b = 0.15;
			col_06.a = 1.0;
			col_06.r = 0.15;
			col_06.g = 0.16;
			size_02.z = 2.2;
			size_02.x = 11.0;
			size_02.y = 0.22;
			Wardraft_Match_DropMeshes_B.Box(this,(UnityEngine_Vector3_o)(ZEXT812(0xc15ccccd3fb33333) << 0x20),size_02,rot, col_06,pMVar10);
			array = func_0x02600adc(float___TypeInfo,4);
			pMVar10 = 0x0;
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_26447BDAE5ABD8292A36C9ACD53DA2813B570E5F8E2AA1BF01AFC62D41736645);
			if (array != null) {
				method_02 = extraout_x1_03;
				if (0 < (int)*(ulong *)(array + 0x18)) {
					uVar16 = 0;
					uVar12 = *(ulong *)(array + 0x18) & 0xffffffff;
					do {
						origin.x = *(undefined4 *)(array + uVar16 * 4 + 0x20);
						col_02.b = 0.08;
						col_02.a = 1.0;
						col_02.r = 0.08;
						col_02.g = 0.085;
						origin.y = 1.25;
						origin.z = 0.0;
						Wardraft_Match_DropMeshes_B.Prism(this,origin,8,-1.8,3.6,0.62,0.5,squash_01,col_02,pMVar10);
						uVar12 = (ulong)*(uint *)(array + 0x18);
						uVar16 = uVar16 + 1;
						method_02 = extraout_x1_04;
					} while ((long)uVar16 < (long)(int)*(uint *)(array + 0x18));
				}
				pUVar11 = UnityEngine_Quaternion_TypeInfo.static_fields;
				uVar15 = (pUVar11.identityQuaternion).z;
				uVar6 = (pUVar11.identityQuaternion).x;
				uVar7 = (pUVar11.identityQuaternion).y;
				rot_00.y = (float)uVar7;
				rot_00.x = (float)uVar6;
				rot_00.z = (float)uVar15;
				rot_00.w = (pUVar11.identityQuaternion).w;
				col_07.b = 0.08;
				col_07.a = 1.0;
				col_07.r = 0.08;
				col_07.g = 0.085;
				center_01.z = -2.0;
				center_01.x = 0.0;
				center_01.y = -1.55;
				size_03.z = 8.0;
				size_03.x = 2.2;
				size_03.y = 0.25;
				Wardraft_Match_DropMeshes_B.Box(this,center_01,size_03,rot_00,col_07,method_02);
				pUVar9 = Wardraft_Match_DropMeshes_B.Build(this,"DropPlane",pMVar10);
				if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
				}
				Wardraft_Match_DropMeshes.plane = pUVar9;
				func_0x026009b8(Wardraft_Match_DropMeshes_TypeInfo.static_fields,pUVar9);
				goto LAB_027ab950;
			}
		}
		ThrowNullReferenceException();
	}

	public static Mesh get_Prop()
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		bool bVar3;
		Wardraft_Match_DropMeshes_B_o *this;
		UnityEngine_Mesh_o *pUVar4;
		UnityEngine_Mesh_o **ppUVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Object_o *x;
		int iVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Vector3_o UVar16;
		undefined1 auVar17 [16];
		UnityEngine_Vector3_o size;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.props;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			auVar17 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo);
			this = auVar17._0_8_;
			Wardraft_Match_DropMeshes_B.ctor(this,auVar17._8_8_);
			UVar16 = UnityEngine_Vector3.zeroVector;
			col.b = 0.07;
			col.a = 1.0;
			col.r = 0.07;
			col.g = 0.07;
			Wardraft_Match_DropMeshes_B.Prism(this,UVar16,6,-0.35,0.25,0.28,0.05, UnityEngine_Vector2.oneVector,col,method_01);
			iVar6 = 0;
			do {
				fVar14 = (float)iVar6 * 120.0 * 0.017453292;
				auVar1._4_8_ = 0;
				auVar1._0_4_ = fVar14;
				UVar15 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x40));
				UVar16 = UnityEngine_Quaternion.op_Multiply(UVar15,(UnityEngine_Vector3_o)(ZEXT412(0x3f866666) << 0x20));
				auVar2._4_8_ = 0;
				auVar2._0_4_ = fVar14;
				UVar15 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x40));
				fVar12 = UVar15.w;
				fVar10 = UVar15.z;
				fVar8 = UVar15.y;
				fVar14 = UVar15.x;
				UVar15 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3ea0d97c) << 0x20));
				fVar13 = UVar15.w;
				fVar11 = UVar15.z;
				fVar9 = UVar15.y;
				fVar7 = UVar15.x;
				UVar15.y = (fVar10 * fVar7 + fVar12 * fVar9 + fVar8 * fVar13) - fVar14 * fVar11;
				UVar15.x = (fVar8 * fVar11 + fVar12 * fVar7 + fVar14 * fVar13) - fVar10 * fVar9;
				UVar15.z = (fVar14 * fVar9 + fVar12 * fVar11 + fVar10 * fVar13) - fVar8 * fVar7;
				UVar15.w = ((fVar12 * fVar13 - fVar14 * fVar7) - fVar8 * fVar9) - fVar10 * fVar11;
				col_00.b = 0.07;
				col_00.a = 1.0;
				col_00.r = 0.07;
				col_00.g = 0.07;
				size.z = 0.06;
				size.x = 0.24;
				size.y = 1.8;
				Wardraft_Match_DropMeshes_B.Box(this,UVar16,size,UVar15,col_00,method_00);
				iVar6 = iVar6 + 1;
			} while (iVar6 != 3);
			pUVar4 = Wardraft_Match_DropMeshes_B.Build(this,"DropProp",method_01);
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
			}
			ppUVar5 = &Wardraft_Match_DropMeshes.props;
			*ppUVar5 = pUVar4;
			func_0x026009b8(ppUVar5,pUVar4);
		}
		return Wardraft_Match_DropMeshes.props;
	}

	public static Mesh get_Beacons()
	{
		bool bVar1;
		long lVar2;
		long lVar3;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		UnityEngine_Vector2_array *value_01;
		System_Int32_array *value_02;
		long lVar4;
		UnityEngine_Mesh_o **ppUVar5;
		UnityEngine_Mesh_o *pUVar6;
		long lVar7;
		float *pfVar8;
		float *pfVar9;
		long lVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		ulong uVar12;
		float *pfVar13;
		UnityEngine_Vector2_array *pUVar14;
		float *pfVar15;
		uint uVar16;
		ulong uVar17;
		ulong uVar18;
		UnityEngine_Object_o *pUVar19;
		undefined8 uVar20;
		float fVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		UnityEngine_Bounds_o UStack_68;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar19 = Wardraft_Match_DropMeshes.beacons;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar19,null);
		if (bVar1) {
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		LAB_027acd88:
			return Wardraft_Match_DropMeshes.beacons;
		}
		lVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,3);
		if (lVar2 == 0) goto LAB_027acdb4;
		uVar16 = *(uint *)(lVar2 + 0x18);
		if (uVar16 != 0) {
			*(undefined4 *)(lVar2 + 0x28) = 0x3f000000;
			*(undefined8 *)(lVar2 + 0x20) = 0x3fd9999ac180cccd;
			if (uVar16 != 1) {
				*(undefined4 *)(lVar2 + 0x34) = 0x3f000000;
				*(undefined8 *)(lVar2 + 0x2c) = 0x3fd9999a4180cccd;
				if (2 < uVar16) {
					*(undefined4 *)(lVar2 + 0x40) = 0xc1633333;
					*(undefined8 *)(lVar2 + 0x38) = 0x40d8000000000000;
					lVar3 = func_0x02600adc(float___TypeInfo,3);
					if (lVar3 == 0) {
		LAB_027acdb4:
						ThrowNullReferenceException();
					}
					if (2 < *(uint *)(lVar3 + 0x18)) {
						*(undefined4 *)(lVar3 + 0x28) = 0x3f800000;
						value = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
						value_00 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,0xc);
						value_01 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,0xc);
						value_02 = func_0x02600adc(int___TypeInfo,0x12);
						lVar4 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
						if (lVar4 == 0) goto LAB_027acdb4;
						uVar16 = *(uint *)(lVar4 + 0x18);
						if (uVar16 != 0) {
							*(undefined8 *)(lVar4 + 0x20) = 0xbf000000bf000000;
							if (uVar16 != 1) {
								*(undefined8 *)(lVar4 + 0x28) = 0xbf0000003f000000;
								if (2 < uVar16) {
									*(undefined8 *)(lVar4 + 0x30) = 0x3f0000003f000000;
									if (uVar16 != 3) {
										lVar10 = 0;
										pfVar13 = &value[0].z;
										pfVar15 = &value_01[0].y;
										*(undefined8 *)(lVar4 + 0x38) = 0x3f000000bf000000;
										uVar12 = 0;
										pUVar14 = value_00;
										do {
											pUVar14 = pUVar14.m_Items;
											lVar7 = lVar2 + uVar12 * 0xc;
											uVar17 = 0;
											pfVar8 = pfVar15;
											pfVar9 = pfVar13;
											do {
												if (*(uint *)(lVar2 + 0x18) <= uVar12) goto LAB_027acdb0;
												if (value == null) goto LAB_027acdb4;
												uVar18 = lVar10 + uVar17;
												if ((uint)value.Length <= uVar18) goto LAB_027acdb0;
												uVar20 = *(undefined8 *)(lVar7 + 0x20);
												fVar21 = *(float *)(lVar7 + 0x28);
												((pfVar9 + -2)).x = (float)(int)uVar20;
												((pfVar9 + -2)).y = (float)(int)((ulong)uVar20 >> 0x20);
												*pfVar9 = fVar21;
												if (*(uint *)(lVar4 + 0x18) <= uVar17) goto LAB_027acdb0;
												if (value_00 == null) goto LAB_027acdb4;
												if ((uint)value_00.Length <= uVar18) goto LAB_027acdb0;
												*((long)pUVar14 + uVar17 * 8) = *(lVar4 + 0x20 + uVar17 * 8);
												if (*(uint *)(lVar3 + 0x18) <= uVar12) goto LAB_027acdb0;
												if (value_01 == null) goto LAB_027acdb4;
												if ((uint)value_01.Length <= uVar18) goto LAB_027acdb0;
												fVar21 = *(float *)(lVar3 + uVar12 * 4 + 0x20);
												uVar17 = uVar17 + 1;
												*pfVar8 = 0.0;
												pfVar9 = pfVar9 + 3;
												((pfVar8 + -1)).x = fVar21;
												pfVar8 = pfVar8 + 2;
											} while (uVar17 != 4);
											if (value_02 == null) goto LAB_027acdb4;
											uVar17 = (ulong)(uint)value_02.Length;
											uVar18 = uVar12 * 6;
											if (uVar17 <= uVar18) goto LAB_027acdb0;
											uVar16 = (uint)(uVar12 << 2);
											value_02[uVar12 * 6] = uVar16;
											if (uVar17 <= (uVar18 | 1)) goto LAB_027acdb0;
											value_02[uVar18 | 1] = uVar16 | 2;
											if (uVar17 <= uVar18 + 2) goto LAB_027acdb0;
											value_02[uVar12 * 6 + 2] = uVar16 | 1;
											if (uVar17 <= uVar18 + 3) goto LAB_027acdb0;
											value_02[uVar12 * 6 + 3] = uVar16;
											if (uVar17 <= uVar18 + 4) goto LAB_027acdb0;
											value_02[uVar12 * 6 + 4] = uVar16 | 3;
											if (uVar17 <= uVar18 + 5) goto LAB_027acdb0;
											uVar17 = uVar12 + 1;
											lVar10 = lVar10 + 4;
											pfVar13 = pfVar13 + 0xc;
											pfVar15 = pfVar15 + 8;
											value_02[uVar12 * 6 + 5] = uVar16 | 2;
											uVar12 = uVar17;
										} while (uVar17 != 3);
										pUVar19 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
										UnityEngine_Mesh.ctor(pUVar19);
										if (pUVar19 != null) {
											UnityEngine_Object.set_name(pUVar19,"DropBeacons");
											if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											ppUVar5 = &Wardraft_Match_DropMeshes.beacons;
											*ppUVar5 = pUVar19;
											func_0x026009b8(ppUVar5,pUVar19);
											pUVar6 = Wardraft_Match_DropMeshes.beacons;
											if (pUVar6 != null) {
												UnityEngine_Mesh.set_vertices(pUVar6,value);
												pUVar6 = Wardraft_Match_DropMeshes.beacons;
												if (pUVar6 != null) {
													UnityEngine_Mesh.set_uv(pUVar6,value_00);
													pUVar6 = Wardraft_Match_DropMeshes.beacons;
													if (pUVar6 != null) {
														UnityEngine_Mesh.set_uv2(pUVar6,value_01);
														pUVar6 = Wardraft_Match_DropMeshes.beacons;
														if (pUVar6 != null) {
															UnityEngine_Mesh.set_triangles(pUVar6,value_02);
															pUVar6 = Wardraft_Match_DropMeshes.beacons;
															pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
															uVar20._0_4_ = (pUVar11.zeroVector).x;
															uVar20._4_4_ = (pUVar11.zeroVector).y;
															fVar21 = (pUVar11.zeroVector).z;
															if (cRam0000000005e09063 == '\0') {
																func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																cRam0000000005e09063 = '\x01';
																pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
															}
															if (pUVar6 != null) {
																uVar22 = (pUVar11.oneVector).x;
																uVar23 = (pUVar11.oneVector).y;
																UStack_68.m_Extents.z = (pUVar11.oneVector).z * 4000.0 * 0.5;
																UStack_68.m_Extents.y = (float)uVar23 * 4000.0 * 0.5;
																UStack_68.m_Extents.x = (float)uVar22 * 4000.0 * 0.5;
																UStack_68.m_Center._0_8_ = uVar20;
																UStack_68.m_Center.z = fVar21;
																UnityEngine_Mesh.set_bounds(pUVar6,&UStack_68);
																pUVar6 = Wardraft_Match_DropMeshes.beacons;
																if (pUVar6 != null) {
																	UnityEngine_Mesh.UploadMeshData(pUVar6,true);
																	goto LAB_027acd88;
																}
															}
														}
													}
												}
											}
										}
										goto LAB_027acdb4;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_027acdb0:
		ThrowIndexOutOfRangeException();
	}

	private static Mesh Board(string name, float w, float l)
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined1 auVar3 [12];
		UnityEngine_Quaternion_o rot;
		UnityEngine_Quaternion_o rot_00;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		UnityEngine_Object_o *this;
		Wardraft_Match_DropMeshes_B_o *__this_00;
		System_Collections_Generic_List_Vector3__o *inVertices;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar8;
		UnityEngine_Quaternion_StaticFields *pUVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		int iVar12;
		float fVar13;
		undefined4 uVar14;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o center_00;
		undefined1 auVar15 [16];
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		undefined4 uStack_88;
		undefined4 uStack_84;
		undefined4 uStack_38;

		auVar15 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo,method);
		__this_00 = auVar15._0_8_;
		Wardraft_Match_DropMeshes_B.ctor(__this_00,auVar15._8_8_);
		uStack_38 = 0x3f153262;
		uStack_84 = 0x3f06c227;
		iVar12 = 0;
		uStack_88 = 0x3edd6389;
		pMVar8 = extraout_x1_00;
		while( true ) {
			uVar14 = 0x3f1eb852;
			uVar1 = 0x3eeb851f;
			uVar2 = 0x3f0f5c29;
			fVar13 = 1.0;
			if (iVar12 == 1) {
				uVar14 = uStack_38;
				uVar1 = uStack_88;
				uVar2 = uStack_84;
				fVar13 = 0.94;
			}
			if (__this_00 == null) break;
			col.g = (float)uVar2;
			col.r = (float)uVar14;
			col.b = (float)uVar1;
			col.a = fVar13;
			auVar3._4_8_ = 0;
			auVar3._0_4_ = (l / 3.0) * ((float)iVar12 + 0.5) - l * 0.5;
			size.y = 0.025;
			size.x = w;
			size.z = l / 3.0 + -0.006;
			Wardraft_Match_DropMeshes_B.Box(__this_00,(UnityEngine_Vector3_o)(auVar3 << 0x40),size, UnityEngine_Quaternion.identityQuaternion,col,pMVar8);
			iVar12 = iVar12 + 1;
			pMVar8 = extraout_x1_02;
			if (iVar12 == 3) {
				pUVar9 = UnityEngine_Quaternion_TypeInfo.static_fields;
				uVar10 = (pUVar9.identityQuaternion).z;
				uVar4 = (pUVar9.identityQuaternion).x;
				uVar5 = (pUVar9.identityQuaternion).y;
				rot.y = (float)uVar5;
				rot.x = (float)uVar4;
				rot.z = (float)uVar10;
				rot.w = (pUVar9.identityQuaternion).w;
				col_00.b = 0.3;
				col_00.r = 0.42;
				col_00.g = 0.37;
				col_00.a = 1.0;
				center.y = 0.022499999;
				center.x = w * -0.35;
				center.z = 0.0;
				size_00.z = l * 0.96;
				size_00.x = 0.07;
				size_00.y = 0.020000001;
				Wardraft_Match_DropMeshes_B.Box(__this_00,center,size_00,rot,col_00,pMVar8);
				pMVar8 = extraout_x1_04;
				pUVar9 = UnityEngine_Quaternion_TypeInfo.static_fields;
				center_00.x = w * 0.35;
				uVar11 = (pUVar9.identityQuaternion).z;
				uVar6 = (pUVar9.identityQuaternion).x;
				uVar7 = (pUVar9.identityQuaternion).y;
				rot_00.y = (float)uVar7;
				rot_00.x = (float)uVar6;
				rot_00.z = (float)uVar11;
				rot_00.w = (pUVar9.identityQuaternion).w;
				col_01.b = 0.3;
				col_01.r = 0.42;
				col_01.g = 0.37;
				col_01.a = 1.0;
				center_00.y = 0.022499999;
				center_00.z = 0.0;
				size_01.z = l * 0.96;
				size_01.x = 0.07;
				size_01.y = 0.020000001;
				Wardraft_Match_DropMeshes_B.Box(__this_00,center_00,size_01,rot_00,col_01,pMVar8);
				this = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(this);
				if (this != null) {
					UnityEngine_Object.set_name(this,name);
					inVertices = __this_00.v;
					if (inVertices != null) {
						if (65000 < inVertices._size) {
							UnityEngine_Mesh.set_indexFormat(this,1);
							inVertices = __this_00.v;
						}
						UnityEngine_Mesh.SetVertices(this,inVertices);
						UnityEngine_Mesh.SetNormals(this,__this_00.n);
						UnityEngine_Mesh.SetUVs(this,0,__this_00.uv);
						UnityEngine_Mesh.SetColors(this,__this_00.c);
						UnityEngine_Mesh.SetTriangles(this,__this_00.t,0);
						UnityEngine_Mesh.RecalculateBounds(this);
						UnityEngine_Mesh.UploadMeshData(this,false);
						return this;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static Mesh BoardBottom(Vector3 size)
	{
		MethodInfo *method_00;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Mesh_o **ppUVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *pUVar3;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.board;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		method_00 = extraout_x1;
		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
			method_00 = extraout_x1_00;
		}
		if (bVar1) {
			pUVar3 = Wardraft_Match_DropMeshes.board;
		}
		else {
			pUVar3 = Wardraft_Match_DropMeshes.Board("CrateBottom",size.x,size.z,method_00);
			ppUVar2 = &Wardraft_Match_DropMeshes.board;
			*ppUVar2 = pUVar3;
			func_0x026009b8(ppUVar2,pUVar3);
		}
		return pUVar3;
	}

	public static Mesh BoardLid(Vector3 size)
	{
		MethodInfo *method_00;
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Mesh_o **ppUVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *pUVar3;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.boardLid;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		method_00 = extraout_x1;
		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
			method_00 = extraout_x1_00;
		}
		if (bVar1) {
			pUVar3 = Wardraft_Match_DropMeshes.boardLid;
		}
		else {
			pUVar3 = Wardraft_Match_DropMeshes.Board("CrateLid",size.x,size.z,method_00);
			ppUVar2 = &Wardraft_Match_DropMeshes.boardLid;
			*ppUVar2 = pUVar3;
			func_0x026009b8(ppUVar2,pUVar3);
		}
		return pUVar3;
	}

	public static Mesh BoardWall(float width, float height)
	{
		float w;
		System_String_o *pSVar1;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		float fStack_24;

		fStack_24 = width;
		pSVar1 = System_Single.ToString(width,&fStack_24,"F2");
		pSVar1 = System_String.Concat("CrateWall_",pSVar1);
		w = fStack_24;
		method_00 = extraout_x1;
		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
			method_00 = extraout_x1_00;
		}
		pUVar2 = Wardraft_Match_DropMeshes.Board(pSVar1,w,height,method_00);
		return pUVar2;
	}

	public static Mesh get_Canopy()
	{
		uint uVar1;
		UnityEngine_Vector3_o cc;
		UnityEngine_Vector3_o cc_00;
		UnityEngine_Vector3_o cc_01;
		UnityEngine_Vector3_o cc_02;
		UnityEngine_Vector3_o cc_03;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o d_00;
		UnityEngine_Vector3_o d_01;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_Color_o col_03;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		bool bVar7;
		Wardraft_Match_DropMeshes_B_o *this;
		UnityEngine_Mesh_o *pUVar8;
		UnityEngine_Mesh_o **ppUVar9;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_03;
		MethodInfo *method_04;
		ulong uVar10;
		UnityEngine_Object_o *x;
		uint uVar11;
		int iVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o a_01;
		UnityEngine_Vector3_o a_02;
		UnityEngine_Vector3_o a_03;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector3_o b_02;
		UnityEngine_Vector3_o b_03;
		undefined1 auVar25 [16];
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.canopy;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_04 = 0x0;
		bVar7 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar7) {
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			auVar25 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo);
			this = auVar25._0_8_;
			Wardraft_Match_DropMeshes_B.ctor(this,auVar25._8_8_);
			uVar11 = 0;
			do {
				uVar1 = uVar11 + 1;
				iVar12 = 0;
				if (uVar1 != 0x12) {
					iVar12 = uVar11 + 1;
				}
				uVar10 = (ulong)((uVar11 & 1) == 0);
				fVar19 = *(float *)(&UNK_01157f20 /* constant table: float[] {0.28, 0.34} or int[] {1049582633, 1051595899, -1, 1} */ + uVar10 * 4);
				fVar21 = *(float *)(&UNK_011566e8 /* constant table: float[] {0.36, 0.43, 0.3, 0.6} or int[] {1052266988, 1054615798, 1050253722, 1058642330} */ + uVar10 * 4);
				fVar22 = *(float *)(&UNK_011564a0 /* constant table: float[] {0.33, 0.4, 0.12, 0.23} or int[] {1051260355, 1053609165, 1039516303, 1047233824} */ + uVar10 * 4);
				fVar13 = ((float)(int)uVar11 / 18.0) * 3.1415927;
				func_0x05699b70(fVar13 + fVar13,&fStack_a4,&fStack_a8);
				fVar6 = fStack_a4;
				fVar5 = fStack_a8;
				fVar13 = ((float)iVar12 / 18.0) * 3.1415927;
				func_0x05699b70(fVar13 + fVar13,&fStack_ac,&fStack_b0);
				fVar4 = fStack_ac;
				fVar13 = fStack_b0;
				iVar12 = 0;
				a_02.x = fVar5 * 0.0 * 2.52;
				fVar15 = fStack_ac * 0.2486899;
				fVar14 = fStack_b0 * 0.2486899;
				method_03 = extraout_x1;
				do {
					if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_03 = extraout_x1_01;
						if (iVar12 == 0) goto LAB_027ad780;
		LAB_027ad630:
						func_0x05699b70(((float)iVar12 / 5.0) * 1.2566371,&fStack_b4,&fStack_b8);
						fVar3 = fStack_b4;
						fVar2 = fStack_b8;
						iVar12 = iVar12 + 1;
						func_0x05699b70(((float)iVar12 / 5.0) * 1.2566371,&fStack_bc,&fStack_c0);
						if (this == null) {
		LAB_027ad934:
							ThrowNullReferenceException();
						}
						fVar20 = fVar5 * fStack_bc;
						fVar23 = fVar6 * fStack_bc;
						b.z = fVar4 * fVar3 * 2.6;
						b.x = fVar13 * fVar3 * 2.6;
						a.z = fVar6 * fVar3 * 2.6;
						fVar24 = fStack_c0 * 0.8;
						fVar17 = fVar4 * fStack_bc;
						a.x = fVar5 * fVar3 * 2.6;
						fVar18 = fVar13 * fStack_bc;
						fVar16 = fVar24 * 2.6;
						a.y = fVar2 * 0.8 * 2.6;
						cc.y = fVar16;
						cc.x = fVar18 * 2.6;
						cc.z = fVar17 * 2.6;
						d.y = fVar16;
						d.x = fVar20 * 2.6;
						d.z = fVar23 * 2.6;
						col_01.g = fVar21;
						col_01.r = fVar22;
						col_01.b = fVar19;
						col_01.a = 1.0;
						b.y = a.y;
						Wardraft_Match_DropMeshes_B.Quad(this,a,b,cc,d,col_01,method_00);
						a_00.y = fVar2 * 0.8 * 2.52;
						a_00.x = fVar5 * fVar3 * 2.52;
						a_00.z = fVar6 * fVar3 * 2.52;
						b_00.x = fVar20 * 2.52;
						b_00.y = fVar24 * 2.52;
						b_00.z = fVar23 * 2.52;
						cc_00.y = b_00.y;
						cc_00.x = fVar18 * 2.52;
						cc_00.z = fVar17 * 2.52;
						d_00.y = a_00.y;
						d_00.x = fVar13 * fVar3 * 2.52;
						d_00.z = fVar4 * fVar3 * 2.52;
						col_02.g = fVar21 * 0.85;
						col_02.r = fVar22 * 0.85;
						col_02.b = fVar19 * 0.85;
						col_02.a = 0.85;
						Wardraft_Match_DropMeshes_B.Quad(this,a_00,b_00,cc_00,d_00,col_02,method_01);
						method_03 = extraout_x1_00;
					}
					else {
						if (iVar12 != 0) goto LAB_027ad630;
		LAB_027ad780:
						if (this == null) goto LAB_027ad934;
						cc_01.y = 2.014653;
						cc_01.x = fVar5 * 0.2486899 * 2.6;
						cc_01.z = fVar6 * 0.2486899 * 2.6;
						col.g = fVar21;
						col.r = fVar22;
						col.b = fVar19;
						col.a = 1.0;
						a_01.y = 2.08;
						a_01.x = fVar5 * 0.0 * 2.6;
						a_01.z = fVar6 * 0.0 * 2.6;
						b_01.y = 2.014653;
						b_01.x = fVar14 * 2.6;
						b_01.z = fVar15 * 2.6;
						Wardraft_Match_DropMeshes_B.Tri(this,a_01,b_01,cc_01,col,method_03);
						cc_02.y = 1.9526637;
						cc_02.x = fVar14 * 2.52;
						cc_02.z = fVar15 * 2.52;
						col_00.g = fVar21 * 0.85;
						col_00.r = fVar22 * 0.85;
						col_00.b = fVar19 * 0.85;
						col_00.a = 0.85;
						a_02.y = 2.016;
						a_02.z = fVar6 * 0.0 * 2.52;
						b_02.y = 1.9526637;
						b_02.x = fVar5 * 0.2486899 * 2.52;
						b_02.z = fVar6 * 0.2486899 * 2.52;
						Wardraft_Match_DropMeshes_B.Tri(this,a_02,b_02,cc_02,col_00,method_02);
						iVar12 = 1;
						method_03 = extraout_x1_02;
					}
				} while (iVar12 != 5);
				if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_03 = extraout_x1_03;
				}
				b_03.x = fVar13 * 0.95105654 * 2.52;
				a_03.x = fVar13 * 0.95105654 * 2.6;
				b_03.z = fVar4 * 0.95105654 * 2.52;
				a_03.z = fVar4 * 0.95105654 * 2.6;
				cc_03.y = 0.6229782;
				cc_03.x = fVar5 * 0.95105654 * 2.52;
				cc_03.z = fVar6 * 0.95105654 * 2.52;
				d_01.y = 0.6427553;
				d_01.x = fVar5 * 0.95105654 * 2.6;
				d_01.z = fVar6 * 0.95105654 * 2.6;
				col_03.g = fVar21 * 0.7;
				col_03.r = fVar22 * 0.7;
				col_03.b = fVar19 * 0.7;
				col_03.a = 0.7;
				a_03.y = 0.6427553;
				b_03.y = 0.6229782;
				Wardraft_Match_DropMeshes_B.Quad(this,a_03,b_03,cc_03,d_01,col_03,method_03);
				uVar11 = uVar1;
			} while (uVar1 != 0x12);
			pUVar8 = Wardraft_Match_DropMeshes_B.Build(this,"Canopy",method_04);
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
			}
			ppUVar9 = &Wardraft_Match_DropMeshes.canopy;
			*ppUVar9 = pUVar8;
			func_0x026009b8(ppUVar9,pUVar8);
		}
		return Wardraft_Match_DropMeshes.canopy;
	}

	public static Mesh Cords(float rise)
	{
		UnityEngine_Color_o col;
		bool bVar1;
		Wardraft_Match_DropMeshes_B_o *this;
		UnityEngine_Mesh_o *pUVar2;
		UnityEngine_Mesh_o **ppUVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Object_o *x;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o center;
		undefined1 auVar12 [16];
		UnityEngine_Quaternion_o rot;
		UnityEngine_Vector3_o toDirection;
		UnityEngine_Vector3_o size;
		float fStack_58;
		float fStack_54;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.cords;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			auVar12 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo);
			this = auVar12._0_8_;
			Wardraft_Match_DropMeshes_B.ctor(this,auVar12._8_8_);
			fVar5 = rise + 0.64275527 + -0.02;
			center.y = (rise + 0.64275527 + 0.02) * 0.5;
			iVar4 = 0;
			do {
				func_0x05699b70(((float)iVar4 + 0.5) * 3.1415927 * 0.5,&fStack_54,&fStack_58);
				fVar10 = fStack_54;
				fVar7 = fStack_58;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar6 = fVar7 * 0.25;
				fVar7 = fVar7 * 2.4727468;
				fVar11 = fVar10 * 2.4727468;
				fVar10 = fVar10 * 0.2;
				fVar9 = fVar7 - fVar6;
				fVar8 = fVar11 - fVar10;
				toDirection.y = fVar5;
				toDirection.x = fVar9;
				toDirection.z = fVar8;
				rot = UnityEngine_Quaternion.FromToRotation(UnityEngine_Vector3.upVector,toDirection);
				size.y = SQRT(fVar8 * fVar8 + fVar5 * fVar5 + fVar9 * fVar9);
				col.b = 0.22;
				col.a = 1.0;
				col.r = 0.25;
				col.g = 0.25;
				center.x = (fVar7 + fVar6) * 0.5;
				center.z = (fVar11 + fVar10) * 0.5;
				size.x = 0.025;
				size.z = 0.025;
				Wardraft_Match_DropMeshes_B.Box(this,center,size,rot,col,method_00);
				iVar4 = iVar4 + 1;
			} while (iVar4 != 4);
			pUVar2 = Wardraft_Match_DropMeshes_B.Build(this,"Cords",method_01);
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
			}
			ppUVar3 = &Wardraft_Match_DropMeshes.cords;
			*ppUVar3 = pUVar2;
			func_0x026009b8(ppUVar3,pUVar2);
		}
		return Wardraft_Match_DropMeshes.cords;
	}

	public static Mesh get_Flare()
	{
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		bool bVar1;
		Wardraft_Match_DropMeshes_B_o *this;
		UnityEngine_Mesh_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		UnityEngine_Mesh_o **ppUVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Quaternion_o rot;
		undefined1 auVar4 [16];

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.flare;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_03 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			auVar4 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo);
			this = auVar4._0_8_;
			Wardraft_Match_DropMeshes_B.ctor(this,auVar4._8_8_);
			rot = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbfc90fdb));
			method_00 = extraout_x1;
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			c.b = 0.08;
			c.a = 1.0;
			c.r = 0.78;
			c.g = 0.12;
			Wardraft_Match_DropMeshes.AddPrism(this,rot,0.0,0.29,0.016,c,method_00);
			c_00.b = 0.16;
			c_00.a = 1.0;
			c_00.r = 0.3;
			c_00.g = 0.22;
			Wardraft_Match_DropMeshes.AddPrism(this,rot,0.29,0.32,0.0145,c_00,method_01);
			c_01.b = 0.12;
			c_01.a = 1.0;
			c_01.r = 0.12;
			c_01.g = 0.12;
			Wardraft_Match_DropMeshes.AddPrism(this,rot,0.0,0.05,0.0175,c_01,method_02);
			pUVar2 = Wardraft_Match_DropMeshes_B.Build(this,"Flare",method_03);
			ppUVar3 = &Wardraft_Match_DropMeshes.flare;
			*ppUVar3 = pUVar2;
			func_0x026009b8(ppUVar3,pUVar2);
		}
		return Wardraft_Match_DropMeshes.flare;
	}

	private static void AddPrism(DropMeshes.B b, Quaternion rot, float z0, float z1, float r, Color c)
	{
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		int iVar4;
		Wardraft_Match_DropMeshes_B_o *this;
		System_Collections_Generic_List_Vector3__o *pSVar5;
		System_Collections_Generic_List_int__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		UnityEngine_Vector2_array *pUVar6;
		System_Int32_array *pSVar7;
		UnityEngine_Vector3_array *pUVar8;
		UnityEngine_Color_array *pUVar9;
		int iVar10;
		System_Collections_Generic_List_Vector3__o *__this_01;
		System_Collections_Generic_List_Vector2__o *__this_02;
		System_Collections_Generic_List_Color__o *__this_03;
		System_Collections_Generic_List_int__o *__this_04;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector2_o item;
		undefined1 auVar12 [16];
		UnityEngine_Color_o item_00;

		auVar12 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo,method);
		this = auVar12._0_8_;
		Wardraft_Match_DropMeshes_B.ctor(this,auVar12._8_8_);
		UVar11 = UnityEngine_Vector3.zeroVector;
		if ((((this != null) && (Wardraft_Match_DropMeshes_B.Prism(this,UVar11,8,z0,z1,r,r,UnityEngine_Vector2.oneVector, c,in_x2), b != null)) && (b.v != null)) && (pSVar5 = this.v, pSVar5 != null)) {
			iVar1 = b.v._size;
			iVar10 = 0;
			do {
				if (pSVar5._size <= iVar10) {
					__this_00 = this.t;
					if (__this_00 != null) {
						iVar10 = 0;
						goto LAB_027aebd4;
					}
					break;
				}
				__this_01 = b.v;
				UVar11 = System_Collections_Generic_List<Vector3>.get_Item(pSVar5,iVar10,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
				UVar11 = UnityEngine_Quaternion.op_Multiply(rot,UVar11);
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (__this_01 == null) break;
				pUVar8 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pUVar8 == null) break;
				uVar2 = __this_01._size;
				if (uVar2 < (uint)pUVar8.Length) {
					__this_01._size = uVar2 + 1;
					pUVar8[(int)uVar2].x = UVar11.x;
					pUVar8[(int)uVar2].y = UVar11.y;
					pUVar8[(int)uVar2].z = UVar11.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(__this_01,UVar11, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				if (this.n == null) break;
				pSVar5 = b.n;
				UVar11 = System_Collections_Generic_List<Vector3>.get_Item(this.n,iVar10,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
				UVar11 = UnityEngine_Quaternion.op_Multiply(rot,UVar11);
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (pSVar5 == null) break;
				pUVar8 = pSVar5._items;
				pSVar5._version = pSVar5._version + 1;
				if (pUVar8 == null) break;
				uVar2 = pSVar5._size;
				if (uVar2 < (uint)pUVar8.Length) {
					pSVar5._size = uVar2 + 1;
					pUVar8[(int)uVar2].x = UVar11.x;
					pUVar8[(int)uVar2].y = UVar11.y;
					pUVar8[(int)uVar2].z = UVar11.z;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar5,UVar11, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				if (this.uv == null) break;
				__this_02 = b.uv;
				item = System_Collections_Generic_List<Vector2>.get_Item(this.uv,iVar10,  Method_System_Collections_Generic_List<Vector2>_get_Item__);
				pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
				if (__this_02 == null) break;
				pUVar6 = __this_02._items;
				__this_02._version = __this_02._version + 1;
				if (pUVar6 == null) break;
				uVar2 = __this_02._size;
				if (uVar2 < (uint)pUVar6.Length) {
					__this_02._size = uVar2 + 1;
					pUVar6[(int)uVar2].x = item.x;
					pUVar6[(int)uVar2].y = item.y;
				}
				else {
					System_Collections_Generic_List<Vector2>.AddWithResize(__this_02,item, *(MethodInfo_35CA264 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				if (this.c == null) break;
				__this_03 = b.c;
				item_00 = System_Collections_Generic_List<Color>.get_Item(this.c,iVar10,  Method_System_Collections_Generic_List<Color>_get_Item__);
				pMVar3 = Method_System_Collections_Generic_List<Color>_Add__;
				if (__this_03 == null) break;
				pUVar9 = __this_03._items;
				__this_03._version = __this_03._version + 1;
				if (pUVar9 == null) break;
				uVar2 = __this_03._size;
				if (uVar2 < (uint)pUVar9.Length) {
					__this_03._size = uVar2 + 1;
					pUVar9[(int)uVar2].r = item_00.r;
					pUVar9[(int)uVar2].g = item_00.g;
					pUVar9[(int)uVar2].b = item_00.b;
					pUVar9[(int)uVar2].a = item_00.a;
				}
				else {
					System_Collections_Generic_List<Color>.AddWithResize(__this_03,item_00, *(MethodInfo_34C4EC4 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pSVar5 = this.v;
				iVar10 = iVar10 + 1;
			} while (pSVar5 != null);
		}
		goto LAB_027aec54;
		while( true ) {
			pSVar7 = __this_04._items;
			__this_04._version = __this_04._version + 1;
			if (pSVar7 == null) break;
			uVar2 = __this_04._size;
			iVar4 = iVar4 + iVar1;
			if (uVar2 < (uint)pSVar7.Length) {
				__this_04._size = uVar2 + 1;
				pSVar7[(int)uVar2] = iVar4;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(__this_04,iVar4, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
			}
			__this_00 = this.t;
			iVar10 = iVar10 + 1;
			if (__this_00 == null) break;
		LAB_027aebd4:
			if (__this_00._size <= iVar10) {
				return;
			}
			__this_04 = b.t;
			iVar4 = System_Collections_Generic_List<int>.get_Item(__this_00,iVar10, Method_System_Collections_Generic_List<int>_get_Item__);
			pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
			if (__this_04 == null) break;
		}
		LAB_027aec54:
		ThrowNullReferenceException();
	}

	public static Mesh Collapsed(float footprint)
	{
		float *pfVar1;
		ulong uVar2;
		UnityEngine_Vector3_o cc;
		UnityEngine_Vector3_o cc_00;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		bool bVar3;
		Wardraft_Match_DropMeshes_B_o *this;
		long lVar4;
		System_Random_o *__this_00;
		UnityEngine_Mesh_o *pUVar5;
		UnityEngine_Mesh_o **ppUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Object_o *x;
		ulong uVar9;
		float *pfVar10;
		uint uVar11;
		long lVar12;
		UnityEngine_Vector3_o *pUVar13;
		float fVar14;
		double dVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o a_00;
		undefined1 auVar21 [16];
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		float fStack_a8;
		float fStack_a4;

		if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_DropMeshes.collapsed;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			auVar21 = func_0x02600c80(Wardraft_Match_DropMeshes_B_TypeInfo);
			this = auVar21._0_8_;
			Wardraft_Match_DropMeshes_B.ctor(this,auVar21._8_8_);
			lVar4 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xe);
			__this_00 = func_0x02600c80(System_Random_TypeInfo);
			method_01 = 0x0;
			System_Random.ctor(__this_00,7);
			if (__this_00 == null) {
		LAB_027af130:
				ThrowNullReferenceException();
			}
			uVar9 = 0;
			pfVar10 = (float *)(lVar4 + 0x28);
			do {
				fVar14 = ((float)(int)uVar9 / 14.0) * 3.1415927;
				dVar15 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
				func_0x05699b70(fVar14 + fVar14,&fStack_a4,&fStack_a8);
				if (lVar4 == 0) goto LAB_027af130;
				if (*(uint *)(lVar4 + 0x18) <= uVar9) goto LAB_027af12c;
				fVar14 = footprint * 0.5 * ((float)dVar15 * 0.28 + 0.72);
				uVar9 = uVar9 + 1;
				pfVar10[-1] = 0.0;
				pfVar10[-2] = fStack_a8 * fVar14;
				*pfVar10 = fStack_a4 * fVar14 * 0.8;
				pfVar10 = pfVar10 + 3;
			} while (uVar9 != 0xe);
			pMVar7 = extraout_x1;
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar14 = (pUVar8.upVector).x;
			fVar16 = (pUVar8.upVector).y;
			fVar17 = (pUVar8.upVector).z;
			fVar18 = fVar14 * 0.015;
			fVar19 = fVar16 * 0.015;
			fVar20 = fVar17 * 0.015;
			pfVar10 = (float *)(lVar4 + 0x28);
			uVar9 = 0;
			do {
				uVar2 = uVar9 + 1;
				uVar11 = 0;
				if (uVar9 != 0xd) {
					uVar11 = (uint)uVar2;
				}
				if ((uint)*(ulong *)(lVar4 + 0x18) <= uVar11) {
		LAB_027af12c:
					ThrowIndexOutOfRangeException();
				}
				lVar12 = lVar4 + (ulong)uVar11 * 0xc;
				pUVar13 = (lVar12 + 0x20);
				if ((*(ulong *)(lVar4 + 0x18) & 0xffffffff) <= uVar9) goto LAB_027af12c;
				if (this == null) goto LAB_027af130;
				b.x = fVar18 + pUVar13.x;
				b.y = fVar19 + *(float *)(lVar12 + 0x24);
				b.z = fVar20 + *(float *)(lVar12 + 0x28);
				cc.y = fVar19 + pfVar10[-1];
				cc.x = fVar18 + pfVar10[-2];
				cc.z = fVar20 + *pfVar10;
				col.b = 0.32;
				col.r = 0.38;
				col.g = 0.41;
				col.a = 1.0;
				a.y = fVar16 * 0.026999999;
				a.x = fVar14 * 0.026999999;
				a.z = fVar17 * 0.026999999;
				Wardraft_Match_DropMeshes_B.Tri(this,a,b,cc,col,pMVar7);
				pMVar7 = extraout_x1_01;
				if ((*(uint *)(lVar4 + 0x18) <= uVar9) || (*(uint *)(lVar4 + 0x18) <= uVar11)) goto LAB_027af12c;
				b_00.z = *pfVar10;
				col_00.b = 0.256;
				col_00.r = 0.304;
				col_00.g = 0.328;
				col_00.a = 0.8;
				b_00.x = pfVar10[-2];
				b_00.y = pfVar10[-1];
				Wardraft_Match_DropMeshes_B.Tri(this,UnityEngine_Vector3.zeroVector,b_00,*pUVar13,col_00,pMVar7);
				if ((*(uint *)(lVar4 + 0x18) <= uVar9) || (*(uint *)(lVar4 + 0x18) <= uVar11)) goto LAB_027af12c;
				pfVar1 = pfVar10 + -2;
				a_00.z = *pfVar10;
				b_01.z = fVar20 + a_00.z;
				b_01.y = fVar19 + pfVar10[-1];
				b_01.x = fVar18 + *pfVar1;
				cc_00.y = fVar19 + *(float *)(lVar12 + 0x24);
				cc_00.x = fVar18 + pUVar13.x;
				cc_00.z = fVar20 + *(float *)(lVar12 + 0x28);
				col_01.b = 0.272;
				col_01.a = 0.85;
				col_01.r = 0.323;
				col_01.g = 0.3485;
				a_00.x = pfVar1[0];
				a_00.y = pfVar1[1];
				Wardraft_Match_DropMeshes_B.Quad(this,a_00,b_01,cc_00,*pUVar13,col_01,method_00);
				pMVar7 = extraout_x1_03;
				pfVar10 = pfVar10 + 3;
				uVar9 = uVar2;
			} while (uVar2 != 0xe);
			pUVar5 = Wardraft_Match_DropMeshes_B.Build(this,"ChuteCollapsed",method_01);
			if ((Wardraft_Match_DropMeshes_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DropMeshes_TypeInfo);
			}
			ppUVar6 = &Wardraft_Match_DropMeshes.collapsed;
			*ppUVar6 = pUVar5;
			func_0x026009b8(ppUVar6,pUVar5);
		}
		return Wardraft_Match_DropMeshes.collapsed;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		UnityEngine_Vector3_array *pUVar5;
		UnityEngine_Vector3_array **ppUVar6;

		pUVar5 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		if (pUVar5 != null) {
			uVar2 = (uint)pUVar5.Length;
			if (uVar2 != 0) {
				pUVar5[0].z = 3.75;
				pUVar5[0].x = -10.5;
				pUVar5[0].y = 1.25;
				if (uVar2 != 1) {
					pUVar5[1].z = 3.75;
					pUVar5[1].x = -5.2;
					pUVar5[1].y = 1.25;
					if (2 < uVar2) {
						pUVar5[2].z = 3.75;
						pUVar5[2].x = 5.2;
						pUVar5[2].y = 1.25;
						if (uVar2 != 3) {
							pUVar5[3].z = 3.75;
							pUVar5[3].x = 10.5;
							pUVar5[3].y = 1.25;
							ppUVar6 = &Wardraft_Match_DropMeshes.PropPositions;
							*ppUVar6 = pUVar5;
							if (iRam0000000006032b30 != 0) {
								puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
								do {
									cVar3 = '\x01';
									bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
									if (bVar4) {
										*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
										cVar3 = ExclusiveMonitorsStatus();
									}
								} while (cVar3 != '\0');
							}
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Vector3 <get_Canopy>g__P|24_0(int g, int ring, float rad, ref DropMeshes.<>c__DisplayClass24_0 )
	{
		float fVar1;
		float fStack_38;
		undefined1 auStack_34 [4];
		undefined1 auStack_8 [4];
		float fStack_4;

		fVar1 = ((float)param_2 / (float)param_4[2]) * 3.1415927;
		func_0x05699b70((float)param_4[1] * ((float)param_3 / (float)*param_4),&fStack_4,auStack_8);
		func_0x05699b70(fVar1 + fVar1,auStack_34,&fStack_38);
		return fStack_4 * fStack_38 * param_1;
	}
}

