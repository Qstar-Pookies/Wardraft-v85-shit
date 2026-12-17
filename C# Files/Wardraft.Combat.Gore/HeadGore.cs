// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat.Gore
public static class HeadGore // TypeDefIndex: 1749
{
	// Fields
	public const int RegionCount = 18;
	public const int DecapShift = 36;
	public const ulong DecapBit = 68719476736;
	public static readonly ulong AllGone; // 0x0
	public static readonly int[] JawRegions; // 0x8
	public static readonly int[] FaceRegions; // 0x10
	public static readonly ulong CraniumGone; // 0x18
	public static readonly ulong Popped; // 0x20
	public static readonly ulong Crushed; // 0x28
	public static readonly Vector3 Center; // 0x30
	public const float Radius = 0.12;
	private static readonly Vector3[] Axes; // 0x40
	public static readonly string[] Names; // 0x48
	public const int SeedShift = 37;
	public const ulong SeedMask = 962072674304;
	public const int BlastSeed = 7;

	// Properties
	private static int[] AllRegions { get; }

	// Methods

	private static int[] get_AllRegions()
	{
		ulonglong uVar1;
		System_Int32_array *pSVar2;
		ulong uVar3;

		pSVar2 = func_0x02600adc(int___TypeInfo,0x12);
		if (pSVar2 != null) {
			uVar1 = pSVar2.Length;
			uVar3 = 0;
			do {
				pSVar2[uVar3] = (int)uVar3;
				uVar3 = uVar3 + 1;
			} while (uVar3 != 0x12);
			return pSVar2;
		}
		ThrowNullReferenceException();
	}

	public static bool IsJaw(int r)
	{
		return 0xe < r;
	}

	public static Vector3 Axis(HeadRegion r)
	{
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_array *pUVar1;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
		}
		pUVar1 = Wardraft_Combat_Gore_HeadGore.Axes;
		if (pUVar1 != null) {
			if ((uint)r < (uint)pUVar1.Length) {
				return pUVar1[r];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static Vector3 Axis(int r)
	{
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_array *pUVar1;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
		}
		pUVar1 = Wardraft_Combat_Gore_HeadGore.Axes;
		if (pUVar1 != null) {
			if ((uint)r < (uint)pUVar1.Length) {
				return pUVar1[r];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static RegionState StateOf(ulong mask, HeadRegion r)
	{
		return (byte)(mask >> (((ulong)r & 0x1f) << 1)) & 3;
	}

	public static RegionState StateOf(ulong mask, int r)
	{
		return (byte)(mask >> ((r & 0x1fU) << 1)) & 3;
	}

	public static bool Decapitated(ulong mask)
	{
		return (bool)((byte)(mask >> 0x24) & 1);
	}

	public static bool Intact(ulong mask)
	{
		return mask == 0;
	}

	public static bool AnyRegion(ulong mask)
	{
		return (mask & 0xfffffffff) != 0;
	}

	public static ulong WithState(ulong mask, int r, RegionState s)
	{
		int iVar1;

		iVar1 = (r & 0x1fU) << 1;
		return mask & (3L << iVar1 ^ 0xffffffffffffffffU) | ((ulong)s & 3) << iVar1;
	}

	internal static ulong Fill(int[] regions, RegionState s)
	{
		uint uVar1;
		uint uVar2;
		ulong uVar3;
		int iVar4;
		ulonglong uVar5;
		ulong uVar6;

		if ((int)regions.Length < 1) {
			uVar5 = 0;
		}
		else {
			uVar5 = 0;
			uVar6 = 0;
			uVar3 = regions.Length & 0xffffffff;
			do {
				uVar2 = regions[uVar6];
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar1 = (uint)regions.Length;
				uVar3 = (ulong)uVar1;
				iVar4 = (uVar2 & 0x1f) << 1;
				uVar6 = uVar6 + 1;
				uVar5 = uVar5 & (3L << iVar4 ^ 0xffffffffffffffffU) | ((ulong)s & 3) << iVar4;
			} while ((long)uVar6 < (long)(int)uVar1);
		}
		return uVar5;
	}

	public static int GoneCount(ulong mask)
	{
		ulong uVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		int iVar2;
		ulong uVar3;

		uVar3 = 0;
		iVar2 = 0;
		do {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
				method = extraout_x1_00;
			}
			uVar1 = uVar3 & 0x3f;
			uVar3 = uVar3 + 2;
			if ((mask >> uVar1 & 3) == 2) {
				iVar2 = iVar2 + 1;
			}
		} while (uVar3 != 0x24);
		return iVar2;
	}

	public static bool Obliterated(ulong mask)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
		}
		return (Wardraft_Combat_Gore_HeadGore.AllGone & (mask ^ 0xffffffffffffffff)) == 0;
	}

	public static ulong Merge(ulong a, ulong b)
	{
		uint uVar1;
		uint uVar2;
		ulong uVar3;
		ulong uVar4;
		uint uVar5;
		uint uVar6;
		System_Int32_array *regions;
		ulonglong uVar7;
		Wardraft_Combat_Gore_GrenadeFace_c *pWVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		ulong uVar10;
		long lVar11;
		ulong uVar12;
		System_UInt64_array *pSVar13;

		pMVar9 = b;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar9 = extraout_x1_04;
		}
		uVar5 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(a,pMVar9);
		uVar6 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(b,method_00);
		if (uVar6 == 0 && uVar5 == 0) {
			uVar10 = a & 0xe000000000;
			if ((a & 0xe000000000) <= (b & 0xe000000000)) {
				uVar10 = b & 0xe000000000;
			}
			uVar12 = 0;
			uVar10 = uVar10 | (b | a) & 0x1000000000;
			do {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar5 = (uint)(a >> (uVar12 & 0x3f)) & 3;
				uVar6 = (uint)(b >> (uVar12 & 0x3f)) & 3;
				uVar3 = uVar12 & 0x3f;
				if (uVar5 <= uVar6) {
					uVar5 = uVar6;
				}
				uVar4 = uVar12 & 0x3f;
				uVar12 = uVar12 + 2;
				uVar10 = (ulong)uVar5 << uVar4 | uVar10 & (3L << uVar3 ^ 0xffffffffffffffffU);
			} while (uVar12 != 0x24);
			return uVar10;
		}
		uVar2 = uVar5;
		if ((int)uVar5 <= (int)uVar6) {
			uVar2 = uVar6;
		}
		uVar1 = uVar5;
		if ((int)uVar6 <= (int)uVar5) {
			uVar1 = uVar6;
		}
		if (uVar6 != 0 && uVar5 != 0) {
			uVar2 = uVar1;
		}
		pMVar9 = extraout_x1_05;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GrenadeFace_TypeInfo);
			pMVar9 = extraout_x1_06;
		}
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar9 = extraout_x1_00;
		}
		pWVar8 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
		if (Wardraft_Combat_Gore_GrenadeFace.built == false) {
			lVar11 = 5;
			while( true ) {
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_01;
				}
				pWVar8 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
				if (lVar11 == 8) {
					Wardraft_Combat_Gore_GrenadeFace.built = true;
					goto LAB_02c493fc;
				}
				pSVar13 = Wardraft_Combat_Gore_GrenadeFace.canon;
				regions = Wardraft_Combat_Gore_GrenadeFace.RegionsOf((int)lVar11 + -4,pMVar9);
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
				}
				uVar7 = Wardraft_Combat_Gore_HeadGore.Fill(regions,2,method);
				if (pSVar13 == null) goto LAB_02c49454;
				if ((ulong)(uint)pSVar13.Length <= lVar11 - 4U) break;
				pSVar13[lVar11 + -4] = uVar7 | 0xe000000000;
				lVar11 = lVar11 + 1;
				pMVar9 = extraout_x1_02;
			}
		LAB_02c49458:
			ThrowIndexOutOfRangeException();
		}
		LAB_02c493fc:
		if (uVar2 - 1 < 3) {
			if ((pWVar8._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar8 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
			}
			pSVar13 = pWVar8.static_fields.canon;
			if (pSVar13 == null) {
		LAB_02c49454:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar13.Length <= uVar2) goto LAB_02c49458;
			uVar7 = pSVar13[uVar2];
		}
		else {
			uVar7 = 0;
		}
		return uVar7;
	}

	public static int Worsened(ulong before, ulong after)
	{
		uint uVar1;
		uint uVar2;
		ulong uVar3;
		long lVar4;

		uVar3 = 0;
		lVar4 = 0;
		uVar2 = 0;
		do {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar1 = 1 << (ulong)((uint)lVar4 & 0x1f);
			lVar4 = lVar4 + 1;
			if (((uint)(after >> (uVar3 & 0x3f)) & 3) <= ((uint)(before >> (uVar3 & 0x3f)) & 3)) {
				uVar1 = 0;
			}
			uVar2 = uVar1 | uVar2;
			uVar3 = uVar3 + 2;
		} while (lVar4 != 0x12);
		return uVar2;
	}

	public static void WriteMask(NetWriter w, ulong mask)
	{
		ulong uVar1;

		if (w != null) {
			uVar1 = 0;
			do {
				Wardraft_Network_Items_NetWriter.Byte(w,(byte)(mask >> (uVar1 & 0x3f)));
				uVar1 = uVar1 + 8;
			} while (uVar1 != 0x28);
			return;
		}
		ThrowNullReferenceException();
	}

	public static ulong ReadMask(ref NetReader r)
	{
		ulong uVar1;
		byte bVar2;
		ulong uVar3;
		ulong uVar4;

		uVar4 = 0;
		uVar3 = 0;
		do {
			bVar2 = Wardraft_Network_Items_NetReader.Byte(r);
			uVar1 = uVar4 & 0x3f;
			uVar4 = uVar4 + 8;
			uVar3 = (ulong)bVar2 << uVar1 | uVar3;
		} while (uVar4 != 0x28);
		return uVar3;
	}

	public static int Nearest(Vector3 dir)
	{
		UnityEngine_Vector3_array *pUVar1;
		long lVar2;
		int iVar3;
		ulong uVar4;
		float fVar5;
		float fVar6;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		lVar2 = 0;
		uVar4 = 0;
		iVar3 = 0;
		fVar6 = -2.0;
		do {
			if (uVar4 != 0xffffffff) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar1 = Wardraft_Combat_Gore_HeadGore.Axes;
				fVar5 = dir.z * *(float *)((long)&pUVar1[0].z + lVar2) + dir.x * *(float *)((long)&pUVar1[0].x + lVar2) + dir.y * *(float *)((long)&pUVar1[0].y + lVar2);
				if (fVar6 < fVar5) {
					iVar3 = (int)uVar4;
					fVar6 = fVar5;
				}
			}
			uVar4 = uVar4 + 1;
			lVar2 = lVar2 + 0xc;
			if (uVar4 == 0x12) {
				return iVar3;
			}
		} while( true );
	}

	private static int Nearest(Vector3 dir, int skip)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Vector3_array *pUVar1;
		long lVar2;
		int iVar3;
		ulong uVar4;
		float fVar5;
		float fVar6;

		lVar2 = 0;
		uVar4 = 0;
		iVar3 = 0;
		fVar6 = -2.0;
		do {
			if ((uint)skip != uVar4) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
					method = extraout_x1_00;
				}
				pUVar1 = Wardraft_Combat_Gore_HeadGore.Axes;
				fVar5 = dir.z * *(float *)((long)&pUVar1[0].z + lVar2) + dir.x * *(float *)((long)&pUVar1[0].x + lVar2) + dir.y * *(float *)((long)&pUVar1[0].y + lVar2);
				if (fVar6 < fVar5) {
					iVar3 = (int)uVar4;
					fVar6 = fVar5;
				}
			}
			uVar4 = uVar4 + 1;
			lVar2 = lVar2 + 0xc;
			if (uVar4 == 0x12) {
				return iVar3;
			}
		} while( true );
	}

	private static ulong Add(ulong mask, int r, int add, RegionState cap = 2)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;
		int iVar4;

		if (0 < add) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = (r & 0x1fU) << 1;
			uVar2 = (uint)(mask >> iVar4) & 3;
			uVar1 = uVar2 + add;
			if (1 < (int)uVar1) {
				uVar1 = 2;
			}
			uVar3 = uVar2;
			if ((int)uVar2 <= (int)uVar1) {
				uVar3 = uVar1;
			}
			uVar1 = (uint)cap;
			if ((int)uVar3 <= (int)(uint)cap) {
				uVar1 = uVar3;
			}
			if ((int)uVar1 <= (int)uVar2) {
				uVar1 = uVar2;
			}
			mask = (ulong)uVar1 << iVar4 | mask & (3L << iVar4 ^ 0xffffffffffffffffU);
		}
		return mask;
	}

	public static void EntryExit(Vector3 p, Vector3 d, out Vector3 entry, out Vector3 exit)
	{
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar1;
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

		fVar11 = d.z;
		fVar9 = d.y;
		fVar7 = d.x;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		fVar5 = p.x - (pWVar1.Center).x;
		fVar3 = p.y - (pWVar1.Center).y;
		fVar2 = p.z - (pWVar1.Center).z;
		fVar8 = fVar11 * fVar2 + fVar7 * fVar5 + fVar9 * fVar3;
		fVar10 = fVar8 * fVar8 - (fVar5 * fVar5 + fVar3 * fVar3 + fVar2 * fVar2 + -0.0144);
		if (fVar10 <= 0.0) {
			fVar6 = fVar5 - fVar7 * fVar8;
			fVar4 = fVar3 - fVar9 * fVar8;
			fVar2 = fVar2 - fVar11 * fVar8;
			exit.x = fVar6;
			exit.y = fVar4;
			exit.z = fVar2;
			exit = entry;
		}
		else {
			fVar10 = SQRT(fVar10);
			fVar12 = -fVar8 - fVar10;
			fVar10 = fVar10 - fVar8;
			fVar6 = fVar5 + fVar7 * fVar10;
			fVar4 = fVar3 + fVar9 * fVar10;
			entry.x = fVar5 + fVar7 * fVar12;
			entry.y = fVar3 + fVar9 * fVar12;
			entry.z = fVar2 + fVar11 * fVar12;
			fVar2 = fVar2 + fVar11 * fVar10;
		}
		exit.x = fVar6;
		exit.y = fVar4;
		exit.z = fVar2;
		return;
	}

	public static int WoundSeed(ulong mask)
	{
		return (uint)(mask >> 0x25) & 7;
	}

	public static ulong States(ulong mask)
	{
		return mask & 0xffffff1fffffffff;
	}

	private static uint HitHash(in GoreHit h)
	{
		uint uVar1;

		uVar1 = ((((((((h.kind ^ 0x811c9dc5) * 0x1000193 ^ (uint)h.energy) * 0x1000193 ^ (uint)(byte)h.px) * 0x1000193 ^ (uint)(byte)h.py) * 0x1000193 ^ (uint)(byte)h.pz) * 0x1000193 ^ (uint)(byte)h.dx) * 0x1000193 ^ (uint)(byte)h.dy) * 0x1000193 ^ (uint)(byte)h.dz) * 0x1000193;
		return uVar1 ^ uVar1 >> 0xf;
	}

	public static bool BlastFirst(ulong mask)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo,method);
		}
		return ((mask ^ 0xffffffffffffffff) & 0xe000000000) == 0;
	}

	private static ulong WithSeed(ulong before, ulong after, in GoreHit hit)
	{
		uint uVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		ulong uVar2;

		method_00 = after;
		uVar2 = after;
		if ((before & 0xe000000000) != 0) {
			uVar2 = before;
		}
		uVar2 = uVar2 & 0xe000000000;
		if (uVar2 == 0) {
			if (hit.kind != 0) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				if ((after & 0xfffffffff) != 0) {
					if (hit.kind == 4) {
						uVar2 = 0xe000000000;
					}
					else {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_01;
						}
						uVar1 = Wardraft_Combat_Gore_HeadGore.HitHash(hit,method_00);
						uVar2 = (ulong)(uVar1 % 6 + 1) << 0x25;
					}
					goto LAB_02c4c1d0;
				}
			}
			uVar2 = 0;
		}
		LAB_02c4c1d0:
		return uVar2 | after & 0xffffff1fffffffff;
	}

	public static ulong Apply(ulong mask, in GoreHit hit, GoreSettings s)
	{
		bool bVar1;
		uint uVar2;
		int iVar3;
		Wardraft_Combat_Gore_GrenadeFace_c *method_00;
		MethodInfo *pMVar4;
		MethodInfo *pMVar5;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1_00;
		Wardraft_Combat_Gore_GoreHit_o *pWVar6;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar7;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1_07;
		Wardraft_Combat_Gore_GoreHit_o *extraout_x1_08;
		Wardraft_Combat_Gore_GoreSettings_o *method_02;
		ulong uVar8;
		UnityEngine_Vector3_o blastToHead;
		Wardraft_Combat_Gore_GoreHit_o WStack_48;

		pWVar6 = hit;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar6 = extraout_x1_08;
		}
		iVar3 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(mask,pWVar6);
		if (iVar3 != 0) {
			return mask;
		}
		if (hit.kind == 4) {
			if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = hit;
			method_02 = s;
			if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = extraout_x1_00;
			}
			iVar3 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(mask,pWVar6);
			if (iVar3 == 0) {
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Combat_Gore_GrenadeFace.OverThreshold(hit,s,method_02);
				if (bVar1) {
					pMVar7 = extraout_x1_01;
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar7 = extraout_x1_02;
					}
					if ((mask & 0xfffffffff) == 0) {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar7 = extraout_x1_03;
						}
						if ((mask >> 0x24 & 1) == 0) {
							WStack_48 = *hit;
							blastToHead = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_48,pMVar7);
							method_00 = Wardraft_Combat_Gore_GrenadeFace_TypeInfo;
							if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							iVar3 = Wardraft_Combat_Gore_GrenadeFace.SideFor(blastToHead,method_00);
							mask = Wardraft_Combat_Gore_GrenadeFace.MaskOf(iVar3,method_01);
						}
					}
				}
			}
			return mask;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar5 = Wardraft_Combat_Gore_HeadGore.ApplyStates(mask,hit,s,method);
		pMVar7 = pMVar5;
		pMVar4 = pMVar5;
		if ((mask & 0xe000000000) != 0) {
			pMVar4 = mask;
		}
		uVar8 = (ulong)pMVar4 & 0xe000000000;
		if (uVar8 == 0) {
			if (hit.kind != 0) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_05;
				}
				if (((ulong)pMVar5 & 0xfffffffff) != 0) {
					if (hit.kind == 4) {
						uVar8 = 0xe000000000;
					}
					else {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar7 = extraout_x1_06;
						}
						uVar2 = Wardraft_Combat_Gore_HeadGore.HitHash(hit,pMVar7);
						uVar8 = (ulong)(uVar2 % 6 + 1) << 0x25;
					}
					goto LAB_02c4c1d0;
				}
			}
			uVar8 = 0;
		}
		LAB_02c4c1d0:
		return uVar8 | (ulong)pMVar5 & 0xffffff1fffffffff;
	}

	public static ulong ApplyBlastCone(ulong mask, in GoreHit hit, GoreSettings s)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		ulong uVar4;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = Wardraft_Combat_Gore_HeadGore.ApplyStates(mask,hit,s,method);
		method_00 = pMVar3;
		pMVar2 = pMVar3;
		if ((mask & 0xe000000000) != 0) {
			pMVar2 = mask;
		}
		uVar4 = (ulong)pMVar2 & 0xe000000000;
		if (uVar4 == 0) {
			if (hit.kind != 0) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_00;
				}
				if (((ulong)pMVar3 & 0xfffffffff) != 0) {
					if (hit.kind == 4) {
						uVar4 = 0xe000000000;
					}
					else {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_01;
						}
						uVar1 = Wardraft_Combat_Gore_HeadGore.HitHash(hit,method_00);
						uVar4 = (ulong)(uVar1 % 6 + 1) << 0x25;
					}
					goto LAB_02c4c1d0;
				}
			}
			uVar4 = 0;
		}
		LAB_02c4c1d0:
		return uVar4 | (ulong)pMVar3 & 0xffffff1fffffffff;
	}

	private static ulong ApplyStates(ulong mask, in GoreHit hit, GoreSettings s)
	{
		byte bVar1;
		byte bVar2;
		float fVar3;
		float fVar4;
		bool bVar5;
		uint uVar6;
		uint uVar7;
		uint r;
		Wardraft_Combat_Gore_HeadGore_c *pWVar8;
		ulonglong uVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar10;
		MethodInfo *in_x4;
		int iVar11;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		UnityEngine_Vector3_array *pUVar14;
		int iVar15;
		uint uVar16;
		ulong uVar17;
		long lVar18;
		Wardraft_Combat_Gore_GoreHit_o WVar19;
		float extraout_s0;
		double dVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o dir_01;
		UnityEngine_Vector3_o dir_02;
		float fStack_cc;
		float fStack_c8;
		float fStack_c4;
		Wardraft_Combat_Gore_GoreHit_o WStack_c0;
		UnityEngine_Vector3_o UStack_b8;
		UnityEngine_Vector3_o UStack_a8;
		double dStack_98;

		UStack_a8.z = 0.0;
		UStack_a8.x = 0.0;
		UStack_a8.y = 0.0;
		UStack_b8.z = 0.0;
		UStack_b8.x = 0.0;
		UStack_b8.y = 0.0;
		if (hit.kind == 0) {
			return mask;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar10 = 0x0;
		bVar5 = UnityEngine_Object.op_Equality(s,null);
		if (bVar5) {
			return mask;
		}
		if (hit.kind == 5) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar9 = Wardraft_Combat_Gore_HeadGore.Merge(mask,Wardraft_Combat_Gore_HeadGore.Crushed,pMVar10);
			return uVar9;
		}
		if (hit.kind == 3) {
			return mask | 0x1000000000;
		}
		bVar1 = hit.energy;
		if (bVar1 == 0) {
			return mask;
		}
		WVar19 = *hit;
		WStack_c0 = WVar19;
		UVar26 = Wardraft_Combat_Gore_GoreHit.get_Direction(&WStack_c0,method_00);
		fStack_cc = UVar26.z;
		fStack_c8 = UVar26.y;
		fStack_c4 = UVar26.x;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
		}
		pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo;
		pWVar12 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		bVar2 = hit.kind;
		uVar17 = pWVar12.Popped;
		uVar6 = (uint)bVar1;
		uVar7 = (uint)bVar1;
		uVar16 = (uint)bVar1;
		if (bVar2 == 6) {
			if (s == null) goto LAB_02c4ce18;
			iVar11 = s.pelletWholeHeadEnergy;
		LAB_02c4c454:
			if (iVar11 <= (int)uVar6) {
		LAB_02c4c604:
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
					pWVar12 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
				}
				if ((uVar17 & mask) != uVar17) {
					pWVar12 = (Wardraft_Combat_Gore_HeadGore_StaticFields *)&pWVar12.Popped;
				}
				return pWVar12.AllGone | mask;
			}
		}
		else {
			if (bVar2 == 4) {
				if (s == null) goto LAB_02c4ce18;
				if (s.blastWholeHeadEnergy != uVar16 && (int)(uint)bVar1 <= s.blastWholeHeadEnergy) {
					if ((int)uVar16 < s.minEnergyForAnyGore) {
						return mask;
					}
					fVar23 = (float)(s.blastMaxEnergy - s.blastMinEnergy);
					if (fVar23 <= 1.0) {
						fVar23 = 1.0;
					}
					fVar23 = (float)(int)(uVar16 - s.blastMinEnergy) / fVar23;
					fVar24 = (fVar23 * 45.0 + 35.0) * 0.017453292;
					if (fVar23 < 0.0) {
						fVar24 = 0.61086524;
					}
					pMVar10 = func_0x05699b00(fVar24);
					if ((pWVar8._2).cctor_finished == 0) {
						pMVar10 = func_0x02600b6c(pWVar8);
					}
					dir.y = -fStack_c8;
					dir.x = -fStack_c4;
					dir.z = -fStack_cc;
					uVar16 = Wardraft_Combat_Gore_HeadGore.Nearest(dir,pMVar10);
					iVar11 = 1;
					if (s.goneScore <= (int)uVar7) {
						iVar11 = 2;
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar9 = Wardraft_Combat_Gore_HeadGore.Add(mask,uVar16,iVar11,2,in_x4);
					lVar18 = 0;
					uVar17 = 0;
					do {
						if (uVar16 != uVar17) {
							if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar14 = Wardraft_Combat_Gore_HeadGore.Axes;
							if (pUVar14 == null) goto LAB_02c4ce18;
							if ((uint)pUVar14.Length <= uVar17) goto LAB_02c4ce1c;
							fVar23 = (*(float *)((long)&pUVar14[0].y + lVar18) * -fStack_c8 - fStack_c4 * *(float *)((long)&pUVar14[0].x + lVar18)) - fStack_cc * *(float *)((long)&pUVar14[0].z + lVar18);
							if (extraout_s0 <= fVar23) {
								iVar11 = 2;
								if (fVar23 * (float)uVar6 < (float)s.goneScore + (float)s.goneScore) {
									iVar11 = 1;
								}
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								uVar9 = Wardraft_Combat_Gore_HeadGore.Add(uVar9,(int)uVar17,iVar11,2,in_x4);
							}
						}
						uVar17 = uVar17 + 1;
						lVar18 = lVar18 + 0xc;
						if (uVar17 == 0x12) {
							return uVar9;
						}
					} while( true );
				}
				goto LAB_02c4c604;
			}
			if (bVar2 == 1) {
				if (s == null) goto LAB_02c4ce18;
				iVar11 = s.wholeHeadEnergy;
				goto LAB_02c4c454;
			}
			if (s == null) goto LAB_02c4ce18;
		}
		if (s.minEnergyForAnyGore != uVar7 && (int)uVar6 <= s.minEnergyForAnyGore) {
			return mask;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
		}
		p.y = (float)(WVar19._0_4_ >> 0x18) * 0.002;
		p.x = (float)((WVar19._0_4_ << 8) >> 0x18) * 0.002;
		p.z = (float)(int)WVar19.pz * 0.002;
		Wardraft_Combat_Gore_HeadGore.EntryExit(p,UVar26,&UStack_a8,&UStack_b8,pMVar10);
		fVar25 = UStack_a8.z;
		fVar23 = UStack_a8.x;
		fVar24 = UStack_a8.y;
		fVar21 = UStack_a8.x * UStack_a8.x + UStack_a8.y * UStack_a8.y + UStack_a8.z * UStack_a8.z;
		if (fVar21 <= 1e-08) {
			fVar23 = -fStack_c4;
			fVar24 = -fStack_c8;
			fVar25 = -fStack_cc;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar21 = SQRT(fVar21);
			if (fVar21 <= 1e-05) {
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar23 = (pUVar13.zeroVector).x;
				fVar24 = (pUVar13.zeroVector).y;
				fVar25 = (pUVar13.zeroVector).z;
			}
			else {
				fVar23 = fVar23 / fVar21;
				fVar24 = fVar24 / fVar21;
				fVar25 = fVar25 / fVar21;
			}
		}
		fVar4 = UStack_b8.z;
		fVar21 = UStack_b8.x;
		fVar3 = UStack_b8.y;
		fVar22 = UStack_b8.x * UStack_b8.x + UStack_b8.y * UStack_b8.y + UStack_b8.z * UStack_b8.z;
		if (1e-08 < fVar22) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar22 = SQRT(fVar22);
			if (fVar22 <= 1e-05) {
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_c4 = (pUVar13.zeroVector).x;
				fStack_c8 = (pUVar13.zeroVector).y;
				fStack_cc = (pUVar13.zeroVector).z;
			}
			else {
				fStack_c4 = fVar21 / fVar22;
				fStack_c8 = fVar3 / fVar22;
				fStack_cc = fVar4 / fVar22;
			}
		}
		pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			pWVar8 = func_0x02600b6c();
		}
		UVar26.y = fVar24;
		UVar26.x = fVar23;
		UVar26.z = fVar25;
		uVar6 = Wardraft_Combat_Gore_HeadGore.Nearest(UVar26,pWVar8);
		if (hit.kind == 6) {
			fVar21 = (float)(s.pelletWholeHeadEnergy - s.pelletFarEnergy);
			if (fVar21 <= 1.0) {
				fVar21 = 1.0;
			}
			fVar21 = (float)(int)(s.pelletWholeHeadEnergy - uVar7) / fVar21;
			if (fVar21 < 0.0) {
				fVar21 = 0.0;
			}
			if (fVar21 <= 0.0) {
				fVar21 = 0.0;
			}
			fVar21 = (float)func_0x05699b00((s.pelletConeNear + (s.pelletConeFar - s.pelletConeNear) * fVar21) * 0.017453292);
			iVar11 = 1;
			if (s.pelletCoreGoneEnergy <= (int)uVar16) {
				iVar11 = 2;
			}
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar9 = Wardraft_Combat_Gore_HeadGore.Add(mask,uVar6,iVar11,2,in_x4);
			lVar18 = 0;
			uVar17 = 0;
			do {
				if (uVar6 != uVar17) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar14 = Wardraft_Combat_Gore_HeadGore.Axes;
					if (pUVar14 == null) goto LAB_02c4ce18;
					if ((uint)pUVar14.Length <= uVar17) goto LAB_02c4ce1c;
					if (fVar21 <= fVar25 * *(float *)((long)&pUVar14[0].z + lVar18) + fVar23 * *(float *)((long)&pUVar14[0].x + lVar18) + fVar24 * *(float *)((long)&pUVar14[0].y + lVar18)) {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar9 = Wardraft_Combat_Gore_HeadGore.Add(uVar9,(int)uVar17,1,1,in_x4);
					}
				}
				uVar17 = uVar17 + 1;
				lVar18 = lVar18 + 0xc;
				if (uVar17 == 0x12) {
					if ((int)uVar16 < s.pelletExitEnergy) {
						return uVar9;
					}
					pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo;
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						pWVar8 = func_0x02600b6c();
					}
					dir_01.y = fStack_c8;
					dir_01.x = fStack_c4;
					dir_01.z = fStack_cc;
					uVar7 = Wardraft_Combat_Gore_HeadGore.Nearest(dir_01,pWVar8);
					if (uVar7 == uVar6) {
						return uVar9;
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar9 = Wardraft_Combat_Gore_HeadGore.Add(uVar9,uVar7,1,1,in_x4);
					return uVar9;
				}
			} while( true );
		}
		if (hit.kind == 2) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar9 = Wardraft_Combat_Gore_HeadGore.Add(mask,uVar6,1,2,in_x4);
			dir_00.y = fVar24;
			dir_00.x = fVar23;
			dir_00.z = fVar25;
			uVar7 = Wardraft_Combat_Gore_HeadGore.Nearest(dir_00,uVar6,method_01);
			pUVar14 = Wardraft_Combat_Gore_HeadGore.Axes;
			if (pUVar14 != null) {
				if (uVar7 < (uint)pUVar14.Length) {
					if (0.8660254 < fVar25 * pUVar14[(int)uVar7].z + fVar23 * pUVar14[(int)uVar7].x + fVar24 * pUVar14[(int)uVar7].y) {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
						}
						uVar9 = Wardraft_Combat_Gore_HeadGore.Add(uVar9,uVar7,1,1,in_x4);
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
					}
					uVar17 = Wardraft_Combat_Gore_HeadGore.AllGone;
					if ((uVar17 & (uVar9 ^ 0xffffffffffffffff)) != 0) {
						return uVar9;
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
						uVar17 = Wardraft_Combat_Gore_HeadGore.AllGone;
					}
					if ((uVar17 & (mask ^ 0xffffffffffffffff)) == 0) {
						return uVar9;
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
					}
					iVar11 = (uVar6 & 0x1f) << 1;
					return uVar9 & (3L << iVar11 ^ 0xffffffffffffffffU) | 1L << iVar11;
				}
		LAB_02c4ce1c:
				ThrowIndexOutOfRangeException();
			}
		LAB_02c4ce18:
			ThrowNullReferenceException();
		}
		iVar11 = 1;
		if (s.entryGoneEnergy <= (int)uVar7) {
			iVar11 = 2;
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar16 = 2;
		uVar9 = Wardraft_Combat_Gore_HeadGore.Add(mask,uVar6,iVar11,2,in_x4);
		iVar11 = (int)(s.exitWeightPct * uVar7) / 100;
		if (iVar11 < s.goneScore) {
			uVar16 = (uint)(s.damagedScore <= iVar11);
			iVar15 = 0x2e;
			if (s.damagedScore <= iVar11) {
				iVar15 = 0;
			}
		}
		else {
			iVar15 = 0;
		}
		pWVar8 = Wardraft_Combat_Gore_HeadGore_TypeInfo;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			pWVar8 = func_0x02600b6c();
		}
		dir_02.y = fStack_c8;
		dir_02.x = fStack_c4;
		dir_02.z = fStack_cc;
		r = Wardraft_Combat_Gore_HeadGore.Nearest(dir_02,pWVar8);
		if ((r != uVar6) || (fVar25 * fStack_cc + fVar24 * fStack_c8 + fVar23 * fStack_c4 < 0.5)) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar9 = Wardraft_Combat_Gore_HeadGore.Add(uVar9,r,uVar16,2,in_x4);
		}
		fVar23 = s.exitSpreadTo - s.exitSpreadFrom;
		if (fVar23 <= 1.0) {
			fVar23 = 1.0;
		}
		fVar23 = ((float)uVar7 - s.exitSpreadFrom) / fVar23;
		if (fVar23 < 0.0) {
			return uVar9;
		}
		if (iVar15 != 0) {
			return uVar9;
		}
		if (1.0 < fVar23) {
			fVar23 = 1.0;
		}
		if (fVar23 <= 0.0) {
			return uVar9;
		}
		fVar24 = fVar23 * 40.0 + 25.0;
		dVar20 = (double)func_0x05699b50((double)fVar24,&dStack_98);
		if (0.0 <= fVar24) {
			if (dVar20 != 0.5) {
				fVar25 = (float)(int)(fVar24 + 0.5);
				goto LAB_02c4cd3c;
			}
			fVar24 = 1.0;
		}
		else {
			if (dVar20 != -0.5) {
				fVar25 = (float)(int)(fVar24 + -0.5);
				goto LAB_02c4cd3c;
			}
			fVar24 = -1.0;
		}
		fVar25 = (float)dStack_98;
		if (((long)dStack_98 & 1U) != 0) {
			fVar25 = (float)dStack_98 + fVar24;
		}
		LAB_02c4cd3c:
		fVar24 = (float)func_0x05699b00(fVar25 * 0.017453292);
		lVar18 = 0;
		uVar17 = 0;
		iVar11 = 2;
		if (fVar23 <= 0.25) {
			iVar11 = 1;
		}
		do {
			if (((ulong)r * 0xc - lVar18 != 0) && ((ulong)uVar6 * 0xc - lVar18 != 0)) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar14 = Wardraft_Combat_Gore_HeadGore.Axes;
				if (pUVar14 == null) goto LAB_02c4ce18;
				if ((uint)pUVar14.Length <= uVar17) goto LAB_02c4ce1c;
				if (fVar24 <= fStack_cc * *(float *)((long)&pUVar14[0].z + lVar18) + fStack_c4 * *(float *)((long)&pUVar14[0].x + lVar18) + fStack_c8 * *(float *)((long)&pUVar14[0].y + lVar18)) {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar9 = Wardraft_Combat_Gore_HeadGore.Add(uVar9,(int)uVar17,iVar11,2,in_x4);
				}
			}
			lVar18 = lVar18 + 0xc;
			uVar17 = uVar17 + 1;
			if (lVar18 == 0xd8) {
				return uVar9;
			}
		} while( true );
	}

	public static float GunEnergy(GunData gun, float distance, GoreSettings s)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_GunData_o *x;
		System_String_o *gunRootName;
		float fVar3;
		float fVar4;
		float fVar5;

		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(s,null);
			if (!bVar1) {
				iVar2 = Wardraft_Combat_WeaponDamage.Compute(gun,0,1,distance);
				if (gun != null) {
					x = Wardraft_Weapons_GunData.get_Root(gun);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (((!bVar1) || (gun = Wardraft_Weapons_GunData.get_Root(gun), gun != null)) && (gunRootName = UnityEngine_Object.get_name(gun), s != null)) {
						fVar3 = Wardraft_Combat_Gore_GoreSettings.FactorFor(s,gunRootName);
						fVar5 = s.closeRange;
						fVar4 = 0.0;
						if ((0.0 < fVar5) && (fVar5 = (fVar5 - distance) / fVar5, 0.0 <= fVar5)) {
							fVar4 = fVar5;
						}
						return fVar3 * (float)iVar2 * (fVar4 * s.closeBoost + 1.0);
					}
				}
				ThrowNullReferenceException();
			}
		}
		return 0.0;
	}

	public static float GunEnergy(GunData gun, float distance, GoreSettings s, bool closeBoost)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_GunData_o *x;
		System_String_o *gunRootName;
		float fVar3;
		float fVar4;
		float fVar5;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(s,null);
			if (!bVar1) {
				iVar2 = Wardraft_Combat_WeaponDamage.Compute(gun,0,1,distance);
				if (gun != null) {
					x = Wardraft_Weapons_GunData.get_Root(gun);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (((!bVar1) || (gun = Wardraft_Weapons_GunData.get_Root(gun), gun != null)) && (gunRootName = UnityEngine_Object.get_name(gun), s != null)) {
						fVar3 = Wardraft_Combat_Gore_GoreSettings.FactorFor(s,gunRootName);
						fVar4 = 0.0;
						if (((closeBoost) && (fVar5 = s.closeRange, 0.0 < fVar5)) && (fVar5 = (fVar5 - distance) / fVar5, 0.0 <= fVar5)) {
							fVar4 = fVar5;
						}
						return fVar3 * (float)iVar2 * (fVar4 * s.closeBoost + 1.0);
					}
				}
				ThrowNullReferenceException();
			}
		}
		return 0.0;
	}

	public static float BlastEnergy(float distance, GoreSettings s)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		float fVar2;
		float fVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(s,null);
		fVar2 = 0.0;
		if (!bVar1) {
			if (distance < s.blastOuterRadius) {
				fVar2 = s.blastInnerRadius;
				if (distance <= fVar2) {
					fVar2 = (float)s.blastMaxEnergy;
				}
				else {
					fVar3 = s.blastOuterRadius - fVar2;
					if (fVar3 <= 0.01) {
						fVar3 = 0.01;
					}
					fVar3 = (distance - fVar2) / fVar3;
					if (fVar3 < 0.0) {
						fVar3 = 0.0;
					}
					fVar2 = fVar3 * ((float)s.blastMinEnergy - (float)s.blastMaxEnergy) + (float)s.blastMaxEnergy;
				}
			}
		}
		return fVar2;
	}

	public static string Describe(ulong mask)
	{
		System_String_o **ppSVar1;
		ushort uVar2;
		uint uVar3;
		int iVar4;
		System_Text_StringBuilder_o *this;
		System_Text_StringBuilder_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		MethodInfo *extraout_x1;
		uint uVar8;
		ulong uVar9;
		System_String_array *pSVar10;
		ulong uVar11;
		long lVar12;

		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(this);
		uVar11 = 0;
		lVar12 = 4;
		while( true ) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (lVar12 == 0x16) break;
			uVar9 = mask >> (uVar11 & 0x3f);
			if ((uVar9 & 3) != 0) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Combat_Gore_HeadGore.Names;
				if (pSVar10 == null) goto LAB_02c4d364;
				if (((this == null) || (pSVar5 = System_Text_StringBuilder.Append(this,pSVar10[lVar12 + -4]), pSVar5 == null)) || (pSVar5 = System_Text_StringBuilder.Append(pSVar5,0x3d), pSVar5 == null)) goto LAB_02c4d364;
				ppSVar1 = &"DMG";
				if (((uint)uVar9 & 3) != 1) {
					ppSVar1 = &"GONE";
				}
				pSVar5 = System_Text_StringBuilder.Append(pSVar5,*ppSVar1);
				if (pSVar5 == null) goto LAB_02c4d364;
				System_Text_StringBuilder.Append(pSVar5,0x20);
			}
			lVar12 = lVar12 + 1;
			uVar11 = uVar11 + 2;
		}
		if ((mask >> 0x24 & 1) == 0) {
			if (this == null) goto LAB_02c4d364;
		}
		else {
			if (this == null) goto LAB_02c4d364;
			System_Text_StringBuilder.Append(this,"DECAP");
		}
		iVar4 = System_Text_StringBuilder.get_Length(this);
		if (iVar4 == 0) {
			return "intact";
		}
		pSVar6 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
		if (pSVar6 != null) {
			uVar8 = pSVar6._stringLength;
			do {
				uVar3 = uVar8;
				uVar8 = uVar3 - 1;
				if ((int)uVar8 < 0) break;
				if ((long)pSVar6._stringLength <= (long)(ulong)uVar8) {
					FUN_04b70cdc(0);
				}
				uVar2 = (&pSVar6._firstChar)[(int)uVar8];
				if ((char_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar11 = FUN_04aa8d24(uVar2,0);
			} while ((uVar11 & 1) != 0);
			if (uVar3 != pSVar6._stringLength) {
				if (uVar3 != 0) {
					pSVar7 = func_0x026167fc(uVar3);
					if (pSVar7 != null) {
						FUN_04b7d82c(&pSVar7._firstChar,&pSVar6._firstChar,uVar3 * 2,0);
						return pSVar7;
					}
					ThrowNullReferenceException();
				}
				pSVar6 = string.Empty;
			}
			return pSVar6;
		}
		LAB_02c4d364:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Int32_array *pSVar4;
		ulonglong uVar5;
		System_Int32_array **ppSVar6;
		MethodInfo *in_x2;

		pSVar4 = Wardraft_Combat_Gore_HeadGore.get_AllRegions(method);
		uVar5 = Wardraft_Combat_Gore_HeadGore.Fill(pSVar4,2,in_x2);
		Wardraft_Combat_Gore_HeadGore.AllGone = uVar5;
		pSVar4 = func_0x02600adc(int___TypeInfo,3);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar4, _Field_<PrivateImplementationDetails>_AC75FE9D6D08972BF18B325F8AD4B6F3F308B173B04FD52376E103DB72DC13E0);
		ppSVar6 = &Wardraft_Combat_Gore_HeadGore.JawRegions;
		*ppSVar6 = pSVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

