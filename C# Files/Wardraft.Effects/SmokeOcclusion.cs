// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Effects
public static class SmokeOcclusion // TypeDefIndex: 732
{
	// Fields
	private const int Max = 24;
	private static readonly int[] keys; // 0x0
	private static readonly Vector3[] centres; // 0x8
	private static readonly float[] radii; // 0x10
	private static readonly float[] until; // 0x18

	// Properties
	public static int LiveCount { get; }

	// Methods

	public static void Set(int key, Vector3 centre, float radius, float seconds)
	{
		long lVar1;
		Wardraft_Effects_SmokeOcclusion_c *pWVar2;
		Wardraft_Effects_SmokeOcclusion_StaticFields *pWVar3;
		System_Single_array *pSVar4;
		System_Int32_array *pSVar5;
		UnityEngine_Vector3_array *pUVar6;
		uint uVar7;
		uint uVar8;
		uint uVar9;
		int iVar10;
		long lVar11;
		ulong uVar12;
		float fVar13;

		fVar13 = UnityEngine_Time.get_time();
		uVar9 = 0xffffffff;
		lVar11 = 8;
		pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
		uVar7 = 0;
		do {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
			}
			pWVar3 = pWVar2.static_fields;
			pSVar5 = pWVar3.keys;
			if (pSVar5 == null) goto LAB_02894b88;
			uVar12 = lVar11 - 8;
			if ((uint)pSVar5.Length <= uVar12) goto LAB_02894b84;
			iVar10 = (int)lVar11;
			if (pSVar5[lVar11 + -8] == key) {
				if ((pWVar2._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Effects_SmokeOcclusion_TypeInfo.static_fields;
					pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
				}
				pSVar4 = pWVar3.until;
				if (pSVar4 == null) goto LAB_02894b88;
				if ((uint)pSVar4.Length <= uVar12) goto LAB_02894b84;
				if (fVar13 < pSVar4[lVar11 + -8]) {
					uVar9 = iVar10 - 8;
					uVar8 = uVar7;
					break;
				}
			}
			if ((int)uVar9 < 0) {
				if ((pWVar2._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
				}
				pSVar4 = pWVar2.static_fields.until;
				if (pSVar4 == null) goto LAB_02894b88;
				if ((uint)pSVar4.Length <= uVar12) goto LAB_02894b84;
				if (pSVar4[lVar11 + -8] <= fVar13) {
					uVar9 = iVar10 - 8;
				}
			}
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
			}
			pSVar4 = pWVar2.static_fields.until;
			if (pSVar4 == null) goto LAB_02894b88;
			uVar8 = (uint)pSVar4.Length;
			if ((uVar8 <= uVar12) || (uVar8 <= uVar7)) goto LAB_02894b84;
			lVar1 = lVar11 + -8;
			lVar11 = lVar11 + 1;
			uVar8 = iVar10 - 8;
			if (pSVar4[(int)uVar7] <= pSVar4[lVar1]) {
				uVar8 = uVar7;
			}
			uVar7 = uVar8;
		} while (lVar11 != 0x20);
		if ((int)uVar9 < 0) {
			uVar9 = uVar8;
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
		}
		pWVar3 = pWVar2.static_fields;
		pSVar5 = pWVar3.keys;
		if (pSVar5 != null) {
			if (uVar9 < (uint)pSVar5.Length) {
				pSVar5[(int)uVar9] = key;
				pUVar6 = pWVar3.centres;
				if (pUVar6 == null) goto LAB_02894b88;
				if (uVar9 < (uint)pUVar6.Length) {
					pUVar6[(int)uVar9].x = centre.x;
					pUVar6[(int)uVar9].y = centre.y;
					pUVar6[(int)uVar9].z = centre.z;
					pWVar3 = Wardraft_Effects_SmokeOcclusion_TypeInfo.static_fields;
					pSVar4 = pWVar3.radii;
					if (pSVar4 == null) goto LAB_02894b88;
					if (uVar9 < (uint)pSVar4.Length) {
						pSVar4[(int)uVar9] = radius;
						pSVar4 = pWVar3.until;
						if (pSVar4 == null) goto LAB_02894b88;
						if (uVar9 < (uint)pSVar4.Length) {
							pSVar4[(int)uVar9] = fVar13 + seconds;
							return;
						}
					}
				}
			}
		LAB_02894b84:
			ThrowIndexOutOfRangeException();
		}
		LAB_02894b88:
		ThrowNullReferenceException();
	}

	public static void Clear(int key)
	{
		Wardraft_Effects_SmokeOcclusion_c *pWVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Int32_array *pSVar2;
		System_Single_array *pSVar3;
		long lVar4;

		lVar4 = 8;
		pWVar1 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
		while( true ) {
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c(pWVar1,method);
				pWVar1 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
				method = extraout_x1_00;
			}
			pSVar2 = pWVar1.static_fields.keys;
			if (pSVar2 == null) break;
			if ((ulong)(uint)pSVar2.Length <= lVar4 - 8U) {
		LAB_02894c50:
				ThrowIndexOutOfRangeException();
			}
			if (pSVar2[lVar4 + -8] == key) {
				if ((pWVar1._2).cctor_finished == 0) {
					func_0x02600b6c(pWVar1,method);
					pWVar1 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
					method = extraout_x1_01;
				}
				pSVar3 = pWVar1.static_fields.until;
				if (pSVar3 == null) break;
				if ((ulong)(uint)pSVar3.Length <= lVar4 - 8U) goto LAB_02894c50;
				pSVar3[lVar4 + -8] = 0.0;
			}
			lVar4 = lVar4 + 1;
			if (lVar4 == 0x20) {
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void ClearAll()
	{
		Wardraft_Effects_SmokeOcclusion_c *pWVar1;
		System_Single_array *pSVar2;
		long lVar3;

		lVar3 = 8;
		pWVar1 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
		do {
			if ((pWVar1._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
			}
			pSVar2 = pWVar1.static_fields.until;
			pSVar2[lVar3 + -8] = 0.0;
			lVar3 = lVar3 + 1;
		} while (lVar3 != 0x20);
		return;
	}

	public static bool Blocks(Vector3 a, Vector3 b)
	{
		bool bVar1;
		Wardraft_Effects_SmokeOcclusion_c *pWVar2;
		Wardraft_Effects_SmokeOcclusion_StaticFields *pWVar3;
		UnityEngine_Vector3_array *pUVar4;
		System_Single_array *pSVar5;
		long lVar6;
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
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;

		fVar13 = a.z;
		fVar11 = a.y;
		fVar8 = a.x;
		fVar9 = UnityEngine_Time.get_time();
		lVar6 = 0;
		fVar12 = b.x - fVar8;
		uVar7 = 0;
		bVar1 = true;
		fVar14 = b.y - fVar11;
		fVar15 = b.z - fVar13;
		fVar19 = fVar15 * fVar15 + fVar12 * fVar12 + fVar14 * fVar14;
		pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
		do {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
			}
			pWVar3 = pWVar2.static_fields;
			pSVar5 = pWVar3.until;
			if (pSVar5 == null) goto LAB_02894f18;
			if ((uint)pSVar5.Length <= uVar7) goto LAB_02894f1c;
			if (fVar9 < pSVar5[uVar7]) {
				if ((pWVar2._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Effects_SmokeOcclusion_TypeInfo.static_fields;
					pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
				}
				pUVar4 = pWVar3.centres;
				if (pUVar4 == null) {
		LAB_02894f18:
					ThrowNullReferenceException();
				}
				if ((uint)pUVar4.Length <= uVar7) {
		LAB_02894f1c:
					ThrowIndexOutOfRangeException();
				}
				fVar16 = *(float *)((long)&pUVar4[0].x + lVar6);
				fVar17 = *(float *)((long)&pUVar4[0].y + lVar6);
				fVar18 = *(float *)((long)&pUVar4[0].z + lVar6);
				fVar20 = 0.0;
				if (((1e-06 < fVar19) && (fVar10 = (fVar15 * (fVar18 - fVar13) + fVar12 * (fVar16 - fVar8) + fVar14 * (fVar17 - fVar11)) / fVar19, fVar20 = 0.0, 0.0 <= fVar10)) && (fVar20 = fVar10, 1.0 < fVar10)) {
					fVar20 = 1.0;
				}
				if ((pWVar2._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
				}
				pSVar5 = pWVar2.static_fields.radii;
				if (pSVar5 == null) goto LAB_02894f18;
				if ((uint)pSVar5.Length <= uVar7) goto LAB_02894f1c;
				fVar16 = (fVar8 + fVar12 * fVar20) - fVar16;
				fVar17 = (fVar11 + fVar14 * fVar20) - fVar17;
				fVar18 = (fVar13 + fVar15 * fVar20) - fVar18;
				if (fVar18 * fVar18 + fVar16 * fVar16 + fVar17 * fVar17 < pSVar5[uVar7] * pSVar5[uVar7]) {
					return bVar1;
				}
			}
			bVar1 = uVar7 < 0x17;
			uVar7 = uVar7 + 1;
			lVar6 = lVar6 + 0xc;
			if (uVar7 == 0x18) {
				return bVar1;
			}
		} while( true );
	}

	public static int get_LiveCount()
	{
		long lVar1;
		Wardraft_Effects_SmokeOcclusion_c *pWVar2;
		System_Single_array *pSVar3;
		int iVar4;
		long lVar5;
		float fVar6;

		fVar6 = UnityEngine_Time.get_time();
		iVar4 = 0;
		lVar5 = 8;
		pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
		do {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Effects_SmokeOcclusion_TypeInfo;
			}
			pSVar3 = pWVar2.static_fields.until;
			lVar1 = lVar5 + -8;
			lVar5 = lVar5 + 1;
			iVar4 = iVar4 + (uint)(fVar6 < pSVar3[lVar1]);
		} while (lVar5 != 0x20);
		return iVar4;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array *pSVar4;
		Wardraft_Effects_SmokeOcclusion_StaticFields *pWVar5;

		pSVar4 = func_0x02600adc(int___TypeInfo,0x18);
		Wardraft_Effects_SmokeOcclusion.keys = pSVar4;
		pWVar5 = Wardraft_Effects_SmokeOcclusion_TypeInfo.static_fields;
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

