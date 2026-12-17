// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat.Gore
public static class GrenadeFace // TypeDefIndex: 1741
{
	// Fields
	public const int None = 0;
	public const int Left = 1;
	public const int Right = 2;
	public const int Front = 3;
	public static readonly int[] RightRegions; // 0x0
	public static readonly int[] LeftRegions; // 0x8
	public static readonly int[] FrontRegions; // 0x10
	private static readonly ulong[] canon; // 0x18
	private static bool built; // 0x20

	// Methods

	public static int Mirror(int r)
	{
		if (r - 1U < 0x10) {
			r = *(int *)(&UNK_011910e4 /* constant table: int[] {2, 1, 4, 3} */ + (long)(int)(r - 1U) * 4);
		}
		return r;
	}

	public static int[] RegionsOf(int side)
	{
		MethodInfo *extraout_x1;
		Wardraft_Combat_Gore_GrenadeFace_StaticFields *pWVar1;

		if (side == 1) {
			if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GrenadeFace_TypeInfo,method);
			}
			pWVar1 = (Wardraft_Combat_Gore_GrenadeFace_StaticFields *) &Wardraft_Combat_Gore_GrenadeFace.LeftRegions;
		}
		else if (side == 2) {
			if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GrenadeFace_TypeInfo,method);
			}
			pWVar1 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo.static_fields;
		}
		else {
			if (side != 3) {
				return 0x0;
			}
			if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GrenadeFace_TypeInfo,method);
			}
			pWVar1 = (Wardraft_Combat_Gore_GrenadeFace_StaticFields *) &Wardraft_Combat_Gore_GrenadeFace.FrontRegions;
		}
		return pWVar1.RightRegions;
	}

	public static ulong MaskOf(int side)
	{
		System_Int32_array *regions;
		ulonglong uVar1;
		Wardraft_Combat_Gore_GrenadeFace_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		long lVar3;
		System_UInt64_array *pSVar4;

		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		pWVar2 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
		if (Wardraft_Combat_Gore_GrenadeFace.built == false) {
			lVar3 = 5;
			while( true ) {
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				pWVar2 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
				if (lVar3 == 8) {
					Wardraft_Combat_Gore_GrenadeFace.built = true;
					goto LAB_02c493fc;
				}
				pSVar4 = Wardraft_Combat_Gore_GrenadeFace.canon;
				regions = Wardraft_Combat_Gore_GrenadeFace.RegionsOf((int)lVar3 + -4,method);
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
				}
				uVar1 = Wardraft_Combat_Gore_HeadGore.Fill(regions,2,in_x2);
				if (pSVar4 == null) goto LAB_02c49454;
				if ((ulong)(uint)pSVar4.Length <= lVar3 - 4U) break;
				pSVar4[lVar3 + -4] = uVar1 | 0xe000000000;
				lVar3 = lVar3 + 1;
				method = extraout_x1_02;
			}
		LAB_02c49458:
			ThrowIndexOutOfRangeException();
		}
		LAB_02c493fc:
		if (side - 1U < 3) {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
			}
			pSVar4 = pWVar2.static_fields.canon;
			if (pSVar4 == null) {
		LAB_02c49454:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar4.Length <= (uint)side) goto LAB_02c49458;
			uVar1 = pSVar4[(uint)side];
		}
		else {
			uVar1 = 0;
		}
		return uVar1;
	}

	public static int SideOfMask(ulong mask)
	{
		bool bVar1;
		ulonglong uVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		int side;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		bVar1 = Wardraft_Combat_Gore_HeadGore.BlastFirst(mask,method);
		if (bVar1) {
			side = 1;
			method_00 = extraout_x1_01;
			do {
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_02;
				}
				uVar2 = Wardraft_Combat_Gore_GrenadeFace.MaskOf(side,method_00);
				if (uVar2 == mask) {
					return side;
				}
				side = side + 1;
				method_00 = extraout_x1_03;
			} while (side != 4);
		}
		return 0;
	}

	public static int DrawSide(ulong mask, int halfFace)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		bool bVar4;
		System_Array_o *array;
		System_Int32_array *pSVar5;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		ulong uVar7;
		ulong uVar8;
		int iVar9;
		ulong uVar10;
		int iVar11;
		int iVar12;

		pMVar6 = (ulong)(uint)halfFace;
		if (2 < halfFace - 1U) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar6 = extraout_x1_00;
			}
			bVar4 = Wardraft_Combat_Gore_HeadGore.BlastFirst(mask,pMVar6);
			if (bVar4) {
				pMVar6 = extraout_x1_01;
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar6 = extraout_x1_02;
				}
				halfFace = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(mask,pMVar6);
				if (halfFace == 0) {
					array = func_0x02600adc(int___TypeInfo,3);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_DEC2809E6E374A6F8998DEF7721D410CA4D634F5B842BD3989C5CC94ED785DDB);
					if (array == null) {
		LAB_02c49840:
						ThrowNullReferenceException();
					}
					if ((int)*(ulong *)(array + 0x18) < 1) {
						halfFace = 3;
					}
					else {
						uVar10 = 0;
						uVar7 = *(ulong *)(array + 0x18) & 0xffffffff;
						pMVar6 = extraout_x1_03;
						iVar11 = -1;
						iVar9 = 3;
						do {
							if (uVar7 <= uVar10) {
		LAB_02c4983c:
								ThrowIndexOutOfRangeException();
							}
							halfFace = *(int *)(array + uVar10 * 4 + 0x20);
							if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar6 = extraout_x1_04;
							}
							pSVar5 = Wardraft_Combat_Gore_GrenadeFace.RegionsOf(halfFace,pMVar6);
							if (pSVar5 == null) goto LAB_02c49840;
							pMVar6 = extraout_x1_05;
							if ((int)pSVar5.Length < 1) {
								iVar12 = 0;
							}
							else {
								iVar12 = 0;
								uVar7 = 0;
								uVar8 = pSVar5.Length & 0xffffffff;
								do {
									if (uVar8 <= uVar7) goto LAB_02c4983c;
									uVar3 = pSVar5[uVar7];
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar6 = extraout_x1_06;
									}
									uVar2 = (uint)pSVar5.Length;
									uVar8 = (ulong)uVar2;
									uVar7 = uVar7 + 1;
									if ((mask >> ((uVar3 & 0x1f) << 1) & 3) != 0) {
										iVar12 = iVar12 + 1;
									}
								} while ((long)uVar7 < (long)(int)uVar2);
							}
							uVar10 = uVar10 + 1;
							iVar1 = iVar12;
							if (iVar12 <= iVar11) {
								iVar1 = iVar11;
							}
							uVar7 = (ulong)*(uint *)(array + 0x18);
							if (iVar12 <= iVar11) {
								halfFace = iVar9;
							}
							iVar11 = iVar1;
							iVar9 = halfFace;
						} while ((long)uVar10 < (long)(int)*(uint *)(array + 0x18));
					}
				}
			}
			else {
				halfFace = 0;
			}
		}
		return halfFace;
	}

	public static int SideFor(Vector3 blastToHead)
	{
		int iVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar4 = blastToHead.z;
		fVar2 = blastToHead.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar3 = SQRT(fVar4 * fVar4 + fVar2 * fVar2 + blastToHead.y * blastToHead.y);
		iVar1 = 3;
		if ((1e-06 <= fVar3) && (fVar3 * 0.26 <= SQRT(fVar2 * fVar2 + fVar4 * fVar4))) {
			if ((fVar4 <= 0.0) || (fVar4 < ABS(-fVar2))) {
				iVar1 = 2;
				if (fVar2 <= 0.0) {
					iVar1 = 1;
				}
			}
			else {
				iVar1 = 3;
			}
		}
		return iVar1;
	}

	public static bool OverThreshold(in GoreHit hit, GoreSettings s)
	{
		bool bVar1;

		if (hit.kind == 4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(s,null);
			if (bVar1) {
				if (s != null) {
					return hit.energy != 0 && s.minEnergyForAnyGore <= (int)(uint)hit.energy;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	public static ulong ApplyBlast(ulong mask, in GoreHit hit, GoreSettings s)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Combat_Gore_GrenadeFace_c *method_00;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1_00;
		Wardraft_Combat_Gore_GoreHit_o *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Combat_Gore_GoreSettings_o *method_04;
		UnityEngine_Vector3_o blastToHead;
		Wardraft_Combat_Gore_GoreHit_o WStack_48;

		method_01 = hit;
		method_04 = s;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_00;
		}
		iVar2 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(mask,method_01);
		if (iVar2 == 0) {
			if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Combat_Gore_GrenadeFace.OverThreshold(hit,s,method_04);
			if (bVar1) {
				method_02 = extraout_x1_01;
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_02 = extraout_x1_02;
				}
				if ((mask & 0xfffffffff) == 0) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_02 = extraout_x1_03;
					}
					if ((mask >> 0x24 & 1) == 0) {
						WStack_48 = *hit;
						blastToHead = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_48,method_02);
						method_00 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
						if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						iVar2 = Wardraft_Combat_Gore_GrenadeFace.SideFor(blastToHead,method_00);
						mask = Wardraft_Combat_Gore_GrenadeFace.MaskOf(iVar2,method_03);
					}
				}
			}
		}
		return mask;
	}

	public static string Name(int side)
	{
		System_String_o **ppSVar1;

		if (side - 1U < 3) {
			ppSVar1 = *(System_String_o ***)(&UNK_056a0020 + (long)(int)(side - 1U) * 8);
		}
		else {
			ppSVar1 = &"none";
		}
		return *ppSVar1;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array *array;
		Wardraft_Combat_Gore_GrenadeFace_StaticFields *pWVar4;

		array = func_0x02600adc(int___TypeInfo,9);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_F507EF24498E9A179DB5A9BC6EC00481EA4C5FC92FE35DB5AF131A6715D13C5F);
		Wardraft_Combat_Gore_GrenadeFace.RightRegions = array;
		pWVar4 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo.static_fields;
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

