// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public struct RollDoorMesh.Shape // TypeDefIndex: 599
{
	// Fields
	public float halfWidth; // 0x0
	public float halfThick; // 0x4
	public float top; // 0x8
	public float slatPitch; // 0xC
	public float barHeight; // 0x10
	public float sealHeight; // 0x14
	public Rect slat; // 0x18
	public Rect slatSnow; // 0x28
	public Rect hazard; // 0x38
	public Rect rubber; // 0x48
}

// Namespace: Wardraft.Maps
public static class RollDoorMesh // TypeDefIndex: 600
{
	// Fields
	private static readonly List<Vector3> v; // 0x0
	private static readonly List<Vector3> n; // 0x8
	private static readonly List<Vector2> uv; // 0x10
	private static readonly List<int> t; // 0x18
	private const float Groove = 0.011;
	private const float ColumnWidth = 1.25;

	// Methods

	public static void Build(Mesh mesh, RollDoorMesh.Shape s, float bottom, float closedBottom)
	{
		int iVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		long lVar5;
		int segs;
		int segs_00;
		int iVar6;
		undefined1 auVar7 [12];
		undefined1 auVar8 [12];
		UnityEngine_Rect_o r;
		UnityEngine_Rect_o r_00;
		UnityEngine_Rect_o r_01;
		UnityEngine_Rect_o r_02;
		UnityEngine_Rect_o r_03;
		UnityEngine_Rect_o r_04;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined1 auVar15 [12];
		undefined1 auVar16 [12];
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector2_o ua;
		UnityEngine_Vector2_o ub;
		UnityEngine_Vector2_o uc;
		UnityEngine_Vector2_o ud;
		bool bVar17;
		int iVar18;
		Wardraft_Maps_RollDoorMesh_c *pWVar19;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		int extraout_w1;
		int extraout_w1_00;
		int extraout_w1_01;
		int extraout_w1_02;
		int extraout_w1_03;
		int extraout_w1_04;
		Wardraft_Maps_RollDoorMesh_Shape_o *extraout_x1;
		Wardraft_Maps_RollDoorMesh_Shape_o *pWVar20;
		MethodInfo *in_x4;
		Wardraft_Maps_RollDoorMesh_StaticFields *pWVar21;
		System_Collections_Generic_List_int__o *pSVar22;
		undefined4 uVar24;
		undefined4 uVar25;
		UnityEngine_Vector2_StaticFields *pUVar23;
		uint uVar26;
		System_Collections_Generic_List_Vector3__o *pSVar27;
		System_Collections_Generic_List_Vector2__o *pSVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		float fVar32;
		float fVar33;
		float za;
		float b;
		float top;
		float b_00;
		float x1;
		float fVar34;
		float fVar35;
		float fVar36;
		float x0;
		undefined4 uVar37;
		undefined4 uVar38;
		float zb;
		undefined4 uVar39;
		float fVar40;
		UnityEngine_Bounds_o UStack_b8;

		pWVar20 = s;
		iVar18 = (int)pWVar20;
		if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			iVar18 = extraout_w1;
		}
		pWVar21 = Wardraft_Maps_RollDoorMesh_TypeInfo.static_fields;
		pSVar27 = pWVar21.v;
		if (pSVar27 != null) {
			pSVar27._size = 0;
			pSVar27._version = pSVar27._version + 1;
			pSVar27 = pWVar21.n;
			if (pSVar27 != null) {
				pSVar27._size = 0;
				pSVar27._version = pSVar27._version + 1;
				pSVar28 = pWVar21.uv;
				if (pSVar28 != null) {
					pSVar28._size = 0;
					pSVar28._version = pSVar28._version + 1;
					pSVar22 = pWVar21.t;
					if (pSVar22 != null) {
						pSVar22._size = 0;
						pSVar22._version = pSVar22._version + 1;
						fVar32 = s.halfWidth;
						zb = s.halfThick;
						fVar36 = s.barHeight;
						fVar34 = s.sealHeight;
						fVar33 = fVar32 + fVar32;
						fVar34 = fVar34 + bottom;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							iVar18 = extraout_w1_01;
						}
						uVar29 = (s.rubber).m_Width;
						uVar9 = (s.rubber).m_XMin;
						uVar10 = (s.rubber).m_YMin;
						r.m_YMin = (float)uVar10;
						r.m_XMin = (float)uVar9;
						segs = -0x80000000;
						if ((float)(int)(fVar33 / 1.25) != INFINITY) {
							segs = (int)(fVar33 / 1.25);
						}
						if (segs < 2) {
							segs = 1;
						}
						r.m_Width = (float)uVar29;
						r.m_Height = (s.rubber).m_Height;
						Wardraft_Maps_RollDoorMesh.Box(-fVar32,fVar32,bottom,fVar34,zb + -0.004,r,segs,iVar18,true,false,in_x4);
						iVar18 = extraout_w1_02;
						fVar36 = fVar34 + fVar36;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							iVar18 = extraout_w1_04;
						}
						uVar30 = (s.hazard).m_YMin;
						uVar31 = (s.hazard).m_Width;
						segs_00 = -0x80000000;
						if ((float)(int)(fVar33 / 0.36) != INFINITY) {
							segs_00 = (int)(fVar33 / 0.36);
						}
						if (segs_00 < 2) {
							segs_00 = 1;
						}
						r_00.m_YMin = (float)uVar30;
						r_00.m_XMin = (s.hazard).m_XMin;
						r_00.m_Width = (float)uVar31;
						r_00.m_Height = (s.hazard).m_Height;
						Wardraft_Maps_RollDoorMesh.Box(-fVar32,fVar32,fVar34,fVar36,zb + 0.008,r_00,segs_00,iVar18,true,true,in_x4);
						top = s.top;
						fVar35 = s.slatPitch;
						if (fVar36 < top + -0.001) {
							if (fVar35 <= 0.03) {
								fVar35 = 0.03;
							}
							za = zb + -0.011;
							uVar26 = 0;
							do {
								bVar17 = uVar26 != 0;
								b_00 = fVar35 + fVar36;
								lVar2 = 0x34;
								if (bVar17) {
									lVar2 = 0x24;
								}
								lVar3 = 0x30;
								if (bVar17) {
									lVar3 = 0x20;
								}
								lVar4 = 0x2c;
								if (bVar17) {
									lVar4 = 0x1c;
								}
								b = fVar35 * 0.5 + fVar36;
								lVar5 = 0x28;
								if (bVar17) {
									lVar5 = 0x18;
								}
								iVar18 = 1;
								while( true ) {
									uVar37 = *(undefined4 *)((long)&s.halfWidth + lVar5);
									uVar38 = *(undefined4 *)((long)&s.halfWidth + lVar4);
									uVar39 = *(undefined4 *)((long)&s.halfWidth + lVar3);
									fVar40 = *(float *)((long)&s.halfWidth + lVar2);
									pWVar19 = Wardraft_Maps_RollDoorMesh_TypeInfo;
									if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
										pWVar19 = func_0x02600b6c();
									}
									x1 = (fVar33 * (float)iVar18) / (float)segs - fVar32;
									x0 = (fVar33 * (float)(iVar18 + -1)) / (float)segs - fVar32;
									r_01.m_YMin = (float)uVar38;
									r_01.m_XMin = (float)uVar37;
									r_01.m_Width = (float)uVar39;
									r_01.m_Height = fVar40;
									Wardraft_Maps_RollDoorMesh.Slat(x0,x1,fVar36,b,za,zb,0.0,0.5,top,1.0,r_01,pWVar19);
									r_02.m_YMin = (float)uVar38;
									r_02.m_XMin = (float)uVar37;
									r_02.m_Width = (float)uVar39;
									r_02.m_Height = fVar40;
									Wardraft_Maps_RollDoorMesh.Slat(x0,x1,b,b_00,zb,za,0.5,1.0,s.top,1.0,r_02,method_00);
									uVar24 = (s.slat).m_Width;
									uVar11 = (s.slat).m_XMin;
									uVar12 = (s.slat).m_YMin;
									r_03.m_YMin = (float)uVar12;
									r_03.m_XMin = (float)uVar11;
									r_03.m_Width = (float)uVar24;
									r_03.m_Height = (s.slat).m_Height;
									Wardraft_Maps_RollDoorMesh.Slat(x0,x1,fVar36,b,za,zb,0.0,0.5,s.top,-1.0,r_03,method_01);
									uVar25 = (s.slat).m_Width;
									uVar13 = (s.slat).m_XMin;
									uVar14 = (s.slat).m_YMin;
									r_04.m_YMin = (float)uVar14;
									r_04.m_XMin = (float)uVar13;
									r_04.m_Width = (float)uVar25;
									r_04.m_Height = (s.slat).m_Height;
									Wardraft_Maps_RollDoorMesh.Slat(x0,x1,b,b_00,zb,za,0.5,1.0,s.top,-1.0,r_04,method_02);
									if (segs == iVar18) break;
									top = s.top;
									iVar18 = iVar18 + 1;
								}
								top = s.top;
							} while ((uVar26 < 399) && (uVar26 = uVar26 + 1, fVar36 = b_00, b_00 < top + -0.001));
							fVar35 = s.slatPitch;
						}
						fVar36 = s.barHeight;
						fVar32 = s.sealHeight;
						if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar36 = fVar36 + fVar32 + closedBottom;
						if (top + -0.001 <= fVar36) {
							iVar18 = 3;
						}
						else {
							uVar26 = 0;
							if (fVar35 <= 0.03) {
								fVar35 = 0.03;
							}
							iVar18 = 3;
							do {
								iVar18 = iVar18 + 4;
								if (0x18e < uVar26) break;
								fVar36 = fVar35 + fVar36;
								uVar26 = uVar26 + 1;
							} while (fVar36 < top + -0.001);
						}
						while( true ) {
							if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar27 = Wardraft_Maps_RollDoorMesh.v;
							if (pSVar27 == null) goto LAB_02839a90;
							iVar6 = pSVar27._size;
							iVar1 = iVar6 + 3;
							if (-1 < iVar6) {
								iVar1 = iVar6;
							}
							if (iVar18 * segs + segs_00 * 4 + 4 <= iVar1 >> 2) break;
							normal = UnityEngine_Vector3.forwardVector;
							pUVar23 = UnityEngine_Vector2_TypeInfo.static_fields;
							ud = pUVar23.zeroVector;
							uc = pUVar23.zeroVector;
							ub = pUVar23.zeroVector;
							ua = pUVar23.zeroVector;
							pWVar19 = Wardraft_Maps_RollDoorMesh_TypeInfo;
							if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
								pWVar19 = func_0x02600b6c();
							}
							auVar15._4_8_ = 0;
							auVar15._0_4_ = fVar34;
							auVar16._4_8_ = 0;
							auVar16._0_4_ = fVar34;
							auVar7._4_8_ = 0;
							auVar7._0_4_ = fVar34;
							auVar8._4_8_ = 0;
							auVar8._0_4_ = fVar34;
							Wardraft_Maps_RollDoorMesh.Quad((UnityEngine_Vector3_o)(auVar7 << 0x20), (UnityEngine_Vector3_o)(auVar8 << 0x20), (UnityEngine_Vector3_o)(auVar15 << 0x20), (UnityEngine_Vector3_o)(auVar16 << 0x20),normal,ua,ub,uc,ud, pWVar19);
						}
						if (mesh != null) {
							iVar18 = UnityEngine_Mesh.get_vertexCount(mesh);
							if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Maps_RollDoorMesh_TypeInfo);
							}
							pSVar27 = Wardraft_Maps_RollDoorMesh.v;
							if (pSVar27 != null) {
								if (iVar18 != pSVar27._size) {
									UnityEngine_Mesh.Clear(mesh);
								}
								if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Maps_RollDoorMesh_TypeInfo);
								}
								UnityEngine_Mesh.SetVertices(mesh,Wardraft_Maps_RollDoorMesh.v);
								UnityEngine_Mesh.SetNormals(mesh,Wardraft_Maps_RollDoorMesh.n);
								UnityEngine_Mesh.SetUVs(mesh,0,Wardraft_Maps_RollDoorMesh.uv);
								UnityEngine_Mesh.SetTriangles(mesh,Wardraft_Maps_RollDoorMesh.t,0,false);
								if (bottom <= closedBottom) {
									closedBottom = bottom;
								}
								UStack_b8.m_Center.y = (closedBottom + s.top) * 0.5;
								UStack_b8.m_Extents.x = (fVar33 + 0.1) * 0.5;
								UStack_b8.m_Extents.y = ((s.top - closedBottom) + 0.3) * 0.5;
								UStack_b8.m_Center.x = 0.0;
								UStack_b8.m_Center.z = 0.0;
								UStack_b8.m_Extents.z = 0.1;
								UnityEngine_Mesh.set_bounds(mesh,&UStack_b8);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02839a90:
		ThrowNullReferenceException();
	}

	private static int QuadCapacity(RollDoorMesh.Shape s, float closedBottom, int cols, int segs)
	{
		int iVar1;
		uint uVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar3 = s.sealHeight + closedBottom + s.barHeight;
		fVar4 = s.top + -0.001;
		if (fVar4 <= fVar3) {
			iVar1 = 3;
		}
		else {
			uVar2 = 0;
			iVar1 = 3;
			fVar5 = s.slatPitch;
			if (s.slatPitch <= 0.03) {
				fVar5 = 0.03;
			}
			do {
				iVar1 = iVar1 + 4;
				if (0x18e < uVar2) break;
				fVar3 = fVar5 + fVar3;
				uVar2 = uVar2 + 1;
			} while (fVar3 < fVar4);
		}
		return iVar1 * cols + segs * 4 + 4;
	}

	public static void Collider(RollDoorMesh.Shape s, float bottom, out Vector3 center, out Vector3 size)
	{
		float fVar1;
		float fVar2;

		fVar2 = s.top;
		center.x = 0.0;
		if (fVar2 <= bottom + 0.01) {
			fVar2 = bottom + 0.01;
		}
		center.z = 0.0;
		center.y = (fVar2 + bottom) * 0.5;
		fVar1 = fVar2 - bottom;
		if (fVar2 - bottom <= 0.01) {
			fVar1 = 0.01;
		}
		fVar2 = s.halfThick + 0.008;
		size.x = s.halfWidth + s.halfWidth;
		size.y = fVar1;
		size.z = fVar2 + fVar2;
		return;
	}

	private static void Slat(float x0, float x1, float a, float b, float za, float zb, float va, float vb, float top, float side, Rect r)
	{
		float fVar1;
		float fVar2;
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector2_o ua;
		UnityEngine_Vector2_o ub;
		UnityEngine_Vector2_o uc;
		UnityEngine_Vector2_o ud;
		Wardraft_Maps_RollDoorMesh_c *method_00;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o a_00;
		float fStack_54;

		if (a < top) {
			fStack_54 = vb;
			if (top < b) {
				fVar4 = (top - a) / (b - a);
				fVar5 = fVar4;
				if (1.0 < fVar4) {
					fVar5 = 1.0;
				}
				if (fVar4 < 0.0) {
					fVar5 = 0.0;
				}
				zb = (zb - za) * fVar5 + za;
				fStack_54 = (vb - va) * fVar5 + va;
				b = top;
			}
			b_00.z = za * side;
			fVar5 = zb * side;
			fVar4 = (a - a) * (fVar5 - b_00.z) - (b_00.z - b_00.z) * (b - a);
			fVar9 = (x0 - x0) * (b_00.z - b_00.z) - (x1 - x0) * (fVar5 - b_00.z);
			fVar8 = (x1 - x0) * (b - a) - (x0 - x0) * (a - a);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = SQRT(fVar8 * fVar8 + fVar4 * fVar4 + fVar9 * fVar9);
			if (fVar6 <= 1e-05) {
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar4 = (pUVar3.zeroVector).x;
				fVar9 = (pUVar3.zeroVector).y;
				fVar8 = (pUVar3.zeroVector).z;
			}
			else {
				fVar4 = fVar4 / fVar6;
				fVar9 = fVar9 / fVar6;
				fVar8 = fVar8 / fVar6;
			}
			fVar6 = -fVar4;
			fVar1 = -fVar9;
			fVar2 = -fVar8;
			if (0.0 <= fVar8 * side) {
				fVar6 = fVar4;
				fVar1 = fVar9;
				fVar2 = fVar8;
			}
			method_00 = Wardraft_Maps_RollDoorMesh_TypeInfo;
			if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar7 = r.m_XMin + r.m_Width * 0.04;
			fVar9 = r.m_XMin + r.m_Width * 0.96000004;
			fVar4 = r.m_YMin + (va * 0.92 + 0.04) * r.m_Height;
			fVar8 = r.m_YMin + r.m_Height * (fStack_54 * 0.92 + 0.04);
			c.y = b;
			c.x = x1;
			c.z = fVar5;
			d.y = b;
			d.x = x0;
			d.z = fVar5;
			normal.y = fVar1;
			normal.x = fVar6;
			normal.z = fVar2;
			ua.y = fVar4;
			ua.x = fVar7;
			ub.y = fVar4;
			ub.x = fVar9;
			uc.y = fVar8;
			uc.x = fVar9;
			ud.y = fVar8;
			ud.x = fVar7;
			b_00.y = a;
			b_00.x = x1;
			a_00.y = a;
			a_00.x = x0;
			a_00.z = b_00.z;
			Wardraft_Maps_RollDoorMesh.Quad(a_00,b_00,c,d,normal,ua,ub,uc,ud,method_00);
		}
		return;
	}

	private static void Box(float x0, float x1, float y0, float y1, float hz, Rect r, int segs, int rows, bool bottom, bool topFace = False)
	{
		UnityEngine_Vector3_o c;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o c_00;
		UnityEngine_Vector3_o c_01;
		UnityEngine_Vector3_o c_02;
		UnityEngine_Vector3_o c_03;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o d_00;
		UnityEngine_Vector3_o d_01;
		UnityEngine_Vector3_o d_02;
		UnityEngine_Vector3_o d_03;
		UnityEngine_Vector3_o d_04;
		UnityEngine_Vector2_o ua;
		UnityEngine_Vector2_o ua_00;
		UnityEngine_Vector2_o ua_01;
		UnityEngine_Vector2_o ua_02;
		UnityEngine_Vector2_o ua_03;
		UnityEngine_Vector2_o ua_04;
		UnityEngine_Vector2_o ub;
		UnityEngine_Vector2_o ub_00;
		UnityEngine_Vector2_o ub_01;
		UnityEngine_Vector2_o ub_02;
		UnityEngine_Vector2_o ub_03;
		UnityEngine_Vector2_o ub_04;
		UnityEngine_Vector2_o uc;
		UnityEngine_Vector2_o uc_00;
		UnityEngine_Vector2_o uc_01;
		UnityEngine_Vector2_o uc_02;
		UnityEngine_Vector2_o uc_03;
		UnityEngine_Vector2_o uc_04;
		UnityEngine_Vector2_o ud;
		UnityEngine_Vector2_o ud_00;
		UnityEngine_Vector2_o ud_01;
		UnityEngine_Vector2_o ud_02;
		UnityEngine_Vector2_o ud_03;
		UnityEngine_Vector2_o ud_04;
		Wardraft_Maps_RollDoorMesh_c *pWVar2;
		MethodInfo *extraout_x0;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x0_00;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o a_00;
		UnityEngine_Vector3_o a_01;
		UnityEngine_Vector3_o a_02;
		UnityEngine_Vector3_o a_03;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o b_01;
		UnityEngine_Vector3_o b_02;
		UnityEngine_Vector3_o b_03;
		UnityEngine_Vector3_o b_04;

		if (0 < segs) {
			UVar14.z = -hz;
			fVar5 = r.m_YMin + r.m_Height * 0.04;
			fVar11 = r.m_XMin + r.m_Width * 0.96000004;
			iVar4 = 0;
			fVar12 = r.m_XMin + r.m_Width * 0.04;
			fVar10 = r.m_YMin + r.m_Height * 0.96000004;
			fVar9 = r.m_YMin + r.m_Height * 0.224;
			fVar6 = r.m_YMin + r.m_Height * 0.776;
			do {
				fVar7 = (float)iVar4;
				iVar4 = iVar4 + 1;
				fVar7 = fVar7 / (float)segs;
				fVar13 = fVar7;
				if (1.0 < fVar7) {
					fVar13 = 1.0;
				}
				fVar8 = (float)iVar4 / (float)segs;
				if (fVar7 < 0.0) {
					fVar13 = 0.0;
				}
				fVar7 = fVar8;
				if (1.0 < fVar8) {
					fVar7 = 1.0;
				}
				if (fVar8 < 0.0) {
					fVar7 = 0.0;
				}
				UVar1 = UnityEngine_Vector3.forwardVector;
				pWVar2 = Wardraft_Maps_RollDoorMesh_TypeInfo;
				if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				fVar8 = (x1 - x0) * fVar13 + x0;
				fVar13 = (x1 - x0) * fVar7 + x0;
				c.y = y1;
				c.x = fVar13;
				c.z = hz;
				d.y = y1;
				d.x = fVar8;
				d.z = hz;
				ua.y = fVar5;
				ua.x = fVar12;
				ub.y = fVar5;
				ub.x = fVar11;
				uc.y = fVar10;
				uc.x = fVar11;
				ud.y = fVar10;
				ud.x = fVar12;
				a.y = y0;
				a.x = fVar8;
				a.z = hz;
				b.y = y0;
				b.x = fVar13;
				b.z = hz;
				Wardraft_Maps_RollDoorMesh.Quad(a,b,c,d,UVar1,ua,ub,uc,ud,pWVar2);
				pMVar3 = extraout_x0;
				UVar1.y = y1;
				UVar1.x = fVar8;
				UVar1.z = UVar14.z;
				d_00.y = y1;
				d_00.x = fVar13;
				d_00.z = UVar14.z;
				ua_00.y = fVar5;
				ua_00.x = fVar12;
				ub_00.y = fVar5;
				ub_00.x = fVar11;
				uc_00.y = fVar10;
				uc_00.x = fVar11;
				ud_00.y = fVar10;
				ud_00.x = fVar12;
				UVar14.y = y0;
				UVar14.x = fVar13;
				b_00.y = y0;
				b_00.x = fVar8;
				b_00.z = UVar14.z;
				Wardraft_Maps_RollDoorMesh.Quad(UVar14,b_00,UVar1,d_00,UnityEngine_Vector3.backVector, ua_00,ub_00,uc_00,ud_00,pMVar3);
				if (bottom) {
					UVar1 = UnityEngine_Vector3.downVector;
					pWVar2 = Wardraft_Maps_RollDoorMesh_TypeInfo;
					if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					c_00.y = y0;
					c_00.x = fVar13;
					c_00.z = hz;
					d_01.y = y0;
					d_01.x = fVar8;
					d_01.z = hz;
					ua_01.y = fVar5;
					ua_01.x = fVar12;
					ub_01.y = fVar5;
					ub_01.x = fVar11;
					uc_01.y = fVar9;
					uc_01.x = fVar11;
					ud_01.y = fVar9;
					ud_01.x = fVar12;
					a_00.y = y0;
					a_00.x = fVar8;
					a_00.z = UVar14.z;
					b_01.y = y0;
					b_01.x = fVar13;
					b_01.z = UVar14.z;
					Wardraft_Maps_RollDoorMesh.Quad(a_00,b_01,c_00,d_01,UVar1,ua_01,ub_01,uc_01,ud_01,pWVar2);
				}
				if (topFace) {
					UVar1 = UnityEngine_Vector3.upVector;
					pWVar2 = Wardraft_Maps_RollDoorMesh_TypeInfo;
					if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
						pWVar2 = func_0x02600b6c();
					}
					c_01.y = y1;
					c_01.x = fVar13;
					c_01.z = UVar14.z;
					d_02.y = y1;
					d_02.x = fVar8;
					d_02.z = UVar14.z;
					ua_02.y = fVar6;
					ua_02.x = fVar12;
					ub_02.y = fVar6;
					ub_02.x = fVar11;
					uc_02.y = fVar10;
					uc_02.x = fVar11;
					ud_02.y = fVar10;
					ud_02.x = fVar12;
					a_01.y = y1;
					a_01.x = fVar8;
					a_01.z = hz;
					b_02.y = y1;
					b_02.x = fVar13;
					b_02.z = hz;
					Wardraft_Maps_RollDoorMesh.Quad(a_01,b_02,c_01,d_02,UVar1,ua_02,ub_02,uc_02,ud_02,pWVar2);
				}
			} while (segs != iVar4);
		}
		fVar5 = -hz;
		UVar14 = UnityEngine_Vector3.leftVector;
		pWVar2 = Wardraft_Maps_RollDoorMesh_TypeInfo;
		if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		fVar9 = r.m_YMin + r.m_Height * 0.04;
		fVar6 = r.m_XMin + r.m_Width * 0.04;
		fVar10 = r.m_XMin + r.m_Width * 0.224;
		fVar11 = r.m_YMin + r.m_Height * 0.96000004;
		c_02.y = y1;
		c_02.x = x0;
		c_02.z = hz;
		d_03.y = y1;
		d_03.x = x0;
		d_03.z = fVar5;
		ua_03.y = fVar9;
		ua_03.x = fVar6;
		ub_03.y = fVar9;
		ub_03.x = fVar10;
		uc_03.y = fVar11;
		uc_03.x = fVar10;
		ud_03.y = fVar11;
		ud_03.x = fVar6;
		a_02.y = y0;
		a_02.x = x0;
		a_02.z = fVar5;
		b_03.y = y0;
		b_03.x = x0;
		b_03.z = hz;
		Wardraft_Maps_RollDoorMesh.Quad(a_02,b_03,c_02,d_03,UVar14,ua_03,ub_03,uc_03,ud_03,pWVar2);
		pMVar3 = extraout_x0_00;
		c_03.y = y1;
		c_03.x = x1;
		c_03.z = fVar5;
		d_04.y = y1;
		d_04.x = x1;
		d_04.z = hz;
		ua_04.y = fVar9;
		ua_04.x = fVar6;
		ub_04.y = fVar9;
		ub_04.x = fVar10;
		uc_04.y = fVar11;
		uc_04.x = fVar10;
		ud_04.y = fVar11;
		ud_04.x = fVar6;
		a_03.y = y0;
		a_03.x = x1;
		a_03.z = hz;
		b_04.y = y0;
		b_04.x = x1;
		b_04.z = fVar5;
		Wardraft_Maps_RollDoorMesh.Quad(a_03,b_04,c_03,d_04,UnityEngine_Vector3.rightVector,ua_04, ub_04,uc_04,ud_04,pMVar3);
		return;
	}

	private static Vector2 R(Rect r, float u, float w)
	{
		UnityEngine_Vector2_o UVar1;

		UVar1.x = r.m_XMin + r.m_Width * (u * 0.92 + 0.04);
		UVar1.y = r.m_YMin + r.m_Height * (w * 0.92 + 0.04);
		return UVar1;
	}

	private static void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_List_Vector2__o *pSVar5;
		System_Collections_Generic_List_int__o *this;
		int iVar6;
		UnityEngine_Vector3_array *pUVar7;
		UnityEngine_Vector2_array *pUVar8;
		System_Int32_array *pSVar9;
		long lVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;

		fVar15 = a.z;
		fVar13 = a.y;
		fVar11 = a.x;
		if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
		pSVar4 = Wardraft_Maps_RollDoorMesh.v;
		if (pSVar4 != null) {
			uVar1 = pSVar4._size;
			pUVar7 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pUVar7 != null) {
				if (uVar1 < (uint)pUVar7.Length) {
					pSVar4._size = uVar1 + 1;
					pUVar7[(int)uVar1].x = fVar11;
					pUVar7[(int)uVar1].y = fVar13;
					pUVar7[(int)uVar1].z = fVar15;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,a,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
				pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pSVar4 = Wardraft_Maps_RollDoorMesh.v;
				if (pSVar4 != null) {
					pUVar7 = pSVar4._items;
					pSVar4._version = pSVar4._version + 1;
					if (pUVar7 != null) {
						uVar2 = pSVar4._size;
						if (uVar2 < (uint)pUVar7.Length) {
							pSVar4._size = uVar2 + 1;
							pUVar7[(int)uVar2].x = b.x;
							pUVar7[(int)uVar2].y = b.y;
							pUVar7[(int)uVar2].z = b.z;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,b,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
						pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pSVar4 = Wardraft_Maps_RollDoorMesh.v;
						if (pSVar4 != null) {
							pUVar7 = pSVar4._items;
							pSVar4._version = pSVar4._version + 1;
							if (pUVar7 != null) {
								uVar2 = pSVar4._size;
								if (uVar2 < (uint)pUVar7.Length) {
									pSVar4._size = uVar2 + 1;
									pUVar7[(int)uVar2].x = c.x;
									pUVar7[(int)uVar2].y = c.y;
									pUVar7[(int)uVar2].z = c.z;
								}
								else {
									System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,c,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pSVar4 = Wardraft_Maps_RollDoorMesh.v;
								if (pSVar4 != null) {
									pUVar7 = pSVar4._items;
									pSVar4._version = pSVar4._version + 1;
									if (pUVar7 != null) {
										uVar2 = pSVar4._size;
										if (uVar2 < (uint)pUVar7.Length) {
											pSVar4._size = uVar2 + 1;
											pUVar7[(int)uVar2].x = d.x;
											pUVar7[(int)uVar2].y = d.y;
											pUVar7[(int)uVar2].z = d.z;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,d,*(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
										}
										pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pSVar4 = Wardraft_Maps_RollDoorMesh.n;
										if (pSVar4 != null) {
											pUVar7 = pSVar4._items;
											pSVar4._version = pSVar4._version + 1;
											if (pUVar7 != null) {
												uVar2 = pSVar4._size;
												if (uVar2 < (uint)pUVar7.Length) {
													pSVar4._size = uVar2 + 1;
													pUVar7[(int)uVar2].x = normal.x;
													pUVar7[(int)uVar2].y = normal.y;
													pUVar7[(int)uVar2].z = normal.z;
												}
												else {
													System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,normal, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
												}
												pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
												pSVar4 = Wardraft_Maps_RollDoorMesh.n;
												if (pSVar4 != null) {
													pUVar7 = pSVar4._items;
													pSVar4._version = pSVar4._version + 1;
													if (pUVar7 != null) {
														uVar2 = pSVar4._size;
														if (uVar2 < (uint)pUVar7.Length) {
															pSVar4._size = uVar2 + 1;
															pUVar7[(int)uVar2].x = normal.x;
															pUVar7[(int)uVar2].y = normal.y;
															pUVar7[(int)uVar2].z = normal.z;
														}
														else {
															System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,normal, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
														}
														pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
														pSVar4 = Wardraft_Maps_RollDoorMesh.n;
														if (pSVar4 != null) {
															pUVar7 = pSVar4._items;
															pSVar4._version = pSVar4._version + 1;
															if (pUVar7 != null) {
																uVar2 = pSVar4._size;
																if (uVar2 < (uint)pUVar7.Length) {
																	pSVar4._size = uVar2 + 1;
																	pUVar7[(int)uVar2].x = normal.x;
																	pUVar7[(int)uVar2].y = normal.y;
																	pUVar7[(int)uVar2].z = normal.z;
																}
																else {
																	System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,normal, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																}
																pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
																pSVar4 = Wardraft_Maps_RollDoorMesh.n;
																if (pSVar4 != null) {
																	pUVar7 = pSVar4._items;
																	pSVar4._version = pSVar4._version + 1;
																	if (pUVar7 != null) {
																		uVar2 = pSVar4._size;
																		if (uVar2 < (uint)pUVar7.Length) {
																			pSVar4._size = uVar2 + 1;
																			pUVar7[(int)uVar2].x = normal.x;
																			pUVar7[(int)uVar2].y = normal.y;
																			pUVar7[(int)uVar2].z = normal.z;
																		}
																		else {
																			System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,normal, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																		}
																		pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
																		pSVar5 = Wardraft_Maps_RollDoorMesh.uv;
																		if (pSVar5 != null) {
																			pUVar8 = pSVar5._items;
																			pSVar5._version = pSVar5._version + 1;
																			if (pUVar8 != null) {
																				uVar2 = pSVar5._size;
																				if (uVar2 < (uint)pUVar8.Length) {
																					pSVar5._size = uVar2 + 1;
																					pUVar8[(int)uVar2].x = ua.x;
																					pUVar8[(int)uVar2].y = ua.y;
																				}
																				else {
																					System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,ua, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																				}
																				pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
																				pSVar5 = Wardraft_Maps_RollDoorMesh. uv;
																				if (pSVar5 !=  0x0) {
																					pUVar8 = pSVar5._items;
																					pSVar5._version = pSVar5._version + 1;
																					if (pUVar8 != null) {
																						uVar2 = pSVar5._size;
																						if (uVar2 < (uint)pUVar8.Length) {
																							pSVar5._size = uVar2 + 1;
																							pUVar8[(int)uVar2].x = ub.x;
																							pUVar8[(int)uVar2].y = ub.y;
																						}
																						else {
																							System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,ub, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																						}
																						pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
																						pSVar5 = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.uv;
																						if (pSVar5 != null) {
																							pUVar8 = pSVar5._items;
																							pSVar5._version = pSVar5._version + 1;
																							if (pUVar8 != null) {
																								uVar2 = pSVar5._size;
																								if (uVar2 < (uint)pUVar8.Length) {
																									pSVar5._size = uVar2 + 1;
																									pUVar8[(int)uVar2].x = uc.x;
																									pUVar8[(int)uVar2].y = uc.y;
																								}
																								else {
																									System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,uc, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																								}
																								pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
																								pSVar5 = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.uv;
																								if (pSVar5 != null)
																								{
																									pUVar8 = pSVar5._items;
																									pSVar5._version = pSVar5._version + 1;
																									if (pUVar8 != null) {
																										uVar2 = pSVar5._size;
																										if (uVar2 < (uint)pUVar8.Length) {
																											pSVar5._size = uVar2 + 1;
																											pUVar8[(int)uVar2].x = ud.x;
																											pUVar8[(int)uVar2].y = ud.y;
																										}
																										else {

																										System_Collections_Generic_List<Vector2>.AddWithResize(pSVar5,ud, *(MethodInfo_35CA264 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										}
																										if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this != null) {
																											pSVar9 = this._items;
																											this._version = this._version + 1;
																											if (pSVar9 != null) {
																												uVar2 = this._size;
																												if (uVar2 < (uint)pSVar9.Length) {
																													this._size = uVar2 + 1;
																													pSVar9[(int)uVar2] = uVar1;
																												}
																												else {

																										System_Collections_Generic_List<int>.AddWithResize(this,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										fVar12 = b.x - fVar11;
																										fVar14 = b.y - fVar13;
																										fVar16 = b.z - fVar15;
																										if (0.0 <= normal.z * (fVar12 * (c.y - fVar13) - fVar14 * (c.x - fVar11)) + normal.x * (fVar14 * (c.z - fVar15) - fVar16 * (c.y - fVar13)) + normal.y * (fVar16 * (c.x - fVar11) - fVar12 * (c.z - fVar15))) {
																											pSVar9 = this._items;
																											this._version = this._version + 1;
																											if (pSVar9 != null) {
																												uVar2 = this._size;
																												if (uVar2 < (uint)pSVar9.Length) {
																													this._size = uVar2 + 1;
																													pSVar9[(int)uVar2] = uVar1 + 1;
																												}
																												else {

																										System_Collections_Generic_List<int>.AddWithResize(this,uVar1 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar2 = this._size;
																											iVar6 = uVar1 + 2;
																											if (uVar2 < (uint)pSVar9.Length) {
																												this._size = uVar2 + 1;
																												pSVar9[(int)uVar2] = iVar6;
																											}
																											else {

																										System_Collections_Generic_List<int>.AddWithResize(this,iVar6, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar2 = this._size;
																											if (uVar2 < (uint)pSVar9.Length) {
																												this._size = uVar2 + 1;
																												pSVar9[(int)uVar2] = uVar1;
																											}
																											else {

																										System_Collections_Generic_List<int>.AddWithResize(this,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar2 = this._size;
																											if (uVar2 < (uint)pSVar9.Length) {
																												this._size = uVar2 + 1;
																												pSVar9[(int)uVar2] = iVar6;
																											}
																											else {

																										System_Collections_Generic_List<int>.AddWithResize(this,iVar6, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar2 = this._size;
																											iVar6 = uVar1 + 3;
																											if (uVar2 < (uint)pSVar9.Length) {
																												this._size = uVar2 + 1;
																												pSVar9[(int)uVar2] = iVar6;
																												return;
																											}
																											lVar10 = *(long *)(pMVar3 + 0x20);
																											goto LAB_0283b16c;
																										}
																										}
																										}
																										}
																										}
																										}
																										else {
																											pSVar9 = this._items;
																											this._version = this._version + 1;
																											if (pSVar9 != null) {
																												uVar2 = this._size;
																												iVar6 = uVar1 + 2;
																												if (uVar2 < (uint)pSVar9.Length) {
																													this._size = uVar2 + 1;
																													pSVar9[(int)uVar2] = iVar6;
																												}
																												else {

																										System_Collections_Generic_List<int>.AddWithResize(this,iVar6, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar2 = this._size;
																											if (uVar2 < (uint)pSVar9.Length) {
																												this._size = uVar2 + 1;
																												pSVar9[(int)uVar2] = uVar1 + 1;
																											}
																											else {

																										System_Collections_Generic_List<int>.AddWithResize(this,uVar1 + 1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar2 = this._size;
																											if (uVar2 < (uint)pSVar9.Length) {
																												this._size = uVar2 + 1;
																												pSVar9[(int)uVar2] = uVar1;
																											}
																											else {

																										System_Collections_Generic_List<int>.AddWithResize(this,uVar1, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar2 = this._size;
																											if (uVar2 < (uint)pSVar9.Length) {
																												this._size = uVar2 + 1;
																												pSVar9[(int)uVar2] = uVar1 + 3;
																											}
																											else {

																										System_Collections_Generic_List<int>.AddWithResize(this,uVar1 + 3, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																										this = Wardraft_Maps_RollDoorMesh_TypeInfo. static_fields.t;
																										if (this == null) goto LAB_0283b198;
																										}
																										pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
																										pSVar9 = this._items;
																										this._version = this._version + 1;
																										if (pSVar9 != null) {
																											uVar1 = this._size;
																											if (uVar1 < (uint)pSVar9.Length) {
																												this._size = uVar1 + 1;
																												pSVar9[(int)uVar1] = iVar6;
																												return;
																											}
																											lVar10 = *(long *)(pMVar3 + 0x20);
		LAB_0283b16c:
																											uVar1 = this._size;
																											FUN_035f38b4(this,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(lVar10 + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
																										pSVar9 = this._items;
																										this._size = uVar1 + 1;
																										pSVar9[(int)uVar1] = iVar6;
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
			}
		}
		LAB_0283b198:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_Vector3__o *this;
		Wardraft_Maps_RollDoorMesh_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(this,0x1000, Method_System_Collections_Generic_List<Vector3>__ctor__);
		Wardraft_Maps_RollDoorMesh.v = this;
		pWVar4 = Wardraft_Maps_RollDoorMesh_TypeInfo.static_fields;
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

