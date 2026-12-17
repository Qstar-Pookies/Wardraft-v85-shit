// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class WinterMapSelfTest.<>c // TypeDefIndex: 1557
{
	// Fields
	public static readonly WinterMapSelfTest.<>c <>9; // 0x0
	public static Func<BoxCollider, bool> <>9__19_0; // 0x8
	public static Func<BoxCollider, bool> <>9__19_1; // 0x10
	public static Func<BoxCollider, bool> <>9__19_2; // 0x18
	public static Func<BoxCollider, bool> <>9__19_3; // 0x20
	public static Func<LootSpawnPoint, bool> <>9__25_1; // 0x28
	public static Func<LootSpawnPoint, bool> <>9__25_2; // 0x30
	public static Func<LootSpawnPoint, bool> <>9__25_3; // 0x38
	public static Func<LootSpawnPoint, bool> <>9__25_4; // 0x40
	public static Func<LootSpawnPoint, bool> <>9__25_5; // 0x48
	public static Func<LootSpawnPoint, bool> <>9__25_6; // 0x50
	public static Func<Collider, bool> <>9__25_7; // 0x58
	public static Func<RaycastHit, float> <>9__25_9; // 0x60
	public static Func<Transform, string> <>9__29_2; // 0x68
	public static Func<Collider, bool> <>9__29_5; // 0x70
	public static Func<LootSpawnPoint, bool> <>9__29_6; // 0x78
	public static Func<LootSpawnPoint, string> <>9__29_7; // 0x80
	public static Func<BreakableGlass, bool> <>9__30_0; // 0x88
	public static Func<BreakableGlass, Collider> <>9__30_1; // 0x90
	public static Func<MapBuildingInfo, float> <>9__30_8; // 0x98
	public static Func<MapBuildingInfo, bool> <>9__30_2; // 0xA0
	public static Func<MapBuildingInfo, bool> <>9__30_9; // 0xA8
	public static Func<MapBuildingInfo, string> <>9__30_4; // 0xB0
	public static Func<MapBuildingInfo, bool> <>9__30_11; // 0xB8
	public static Func<MapOpening, bool> <>9__30_5; // 0xC0
	public static Func<LightMarker, bool> <>9__30_6; // 0xC8
	public static Func<Transform, bool> <>9__30_7; // 0xD0
	public static Func<Transform, bool> <>9__31_6; // 0xD8
	public static Func<Transform, bool> <>9__31_7; // 0xE0
	public static Func<Transform, bool> <>9__31_9; // 0xE8
	public static Func<float, float> <>9__31_11; // 0xF0
	public static Func<FarDetailCuller, bool> <>9__31_0; // 0xF8
	public static Func<MapBuildingInfo, bool> <>9__31_1; // 0x100
	public static Func<MapBuildingInfo, float> <>9__31_2; // 0x108
	public static Func<Transform, bool> <>9__31_16; // 0x110
	public static Func<MapRoom, RoomType> <>9__31_3; // 0x118
	public static Func<IGrouping<RoomType, MapRoom>, RoomType> <>9__31_4; // 0x120
	public static Func<ClimbOpening, Transform> <>9__31_17; // 0x128
	public static Func<ClimbOpening, Transform> <>9__31_5; // 0x130
	public static Func<MapBuildingInfo, bool> <>9__32_0; // 0x138
	public static Func<MapBuildingInfo, float> <>9__32_1; // 0x140
	public static Func<MapBuildingInfo, bool> <>9__32_3; // 0x148
	public static Func<MapBuildingInfo, string> <>9__32_5; // 0x150
	public static Func<Collider, bool> <>9__32_7; // 0x158
	public static Func<Transform, bool> <>9__32_8; // 0x160
	public static Func<Transform, bool> <>9__35_1; // 0x168
	public static Func<Collider, bool> <>9__35_2; // 0x170
	public static Func<Transform, bool> <>9__35_3; // 0x178
	public static Func<Transform, bool> <>9__35_10; // 0x180
	public static Func<Transform, bool> <>9__35_4; // 0x188
	public static Func<Transform, string> <>9__35_5; // 0x190
	public static Func<CatwalkEnd, string> <>9__35_6; // 0x198
	public static Func<MeshRenderer, bool> <>9__39_0; // 0x1A0
	public static Func<Transform, bool> <>9__39_1; // 0x1A8
	public static Func<Renderer, bool> <>9__39_2; // 0x1B0
	public static Func<Renderer, Material> <>9__39_3; // 0x1B8
	public static Func<Material, bool> <>9__39_4; // 0x1C0
	public static Func<Material, bool> <>9__39_5; // 0x1C8
	public static Func<Material, bool> <>9__39_6; // 0x1D0
	public static Func<Renderer, Material> <>9__39_7; // 0x1D8
	public static Func<Material, bool> <>9__39_8; // 0x1E0
	public static Func<Material, string> <>9__39_9; // 0x1E8
	public static Func<string, bool> <>9__39_10; // 0x1F0
	public static Func<Transform, bool> <>9__39_18; // 0x1F8
	public static Func<Light, bool> <>9__39_11; // 0x200
	public static Func<MapBuildingInfo, string> <>9__39_12; // 0x208
	public static Func<MapRoom, string> <>9__39_13; // 0x210
	public static Func<string, bool> <>9__39_20; // 0x218
	public static Func<string, bool> <>9__39_15; // 0x220
	public static Func<Transform, bool> <>9__39_16; // 0x228
	public static Func<Material, bool> <>9__39_17; // 0x230
	public static Predicate<LootSpawnPoint> <>9__41_1; // 0x238

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_WinterMapSelfTest___c_o *this;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_WinterMapSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <FloorFinishChecks>b__19_0(BoxCollider c)
	{
		bool bVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		long *plVar5;
		undefined8 uVar6;
		undefined8 uVar7;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			this = 0x0;
			if (pSVar3 != null) {
				bVar1 = System_String.StartsWith(pSVar3,"Threshold_");
				if (bVar1) {
					return true;
				}
				pSVar3 = UnityEngine_Object.get_name(c);
				this = 0x0;
				if (pSVar3 != null) {
					bVar1 = System_String.StartsWith(pSVar3,"FloorFill_");
					if (bVar1) {
						return true;
					}
					pSVar4 = UnityEngine_Object.get_name(c);
					pSVar3 = "FloorTrim_";
					this = 0x0;
					if (pSVar4 != null) {
						if ("FloorTrim_" == null) {
							func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
							uVar6 = func_0x02600c80();
							uVar7 = func_0x02600a20(&"value");
							FUN_04a9ebd0(uVar6,uVar7,0);
							uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
							FUN_02600b5c(uVar6,uVar7);
						}
						if (pSVar3 == null) {
							func_0x02600a20(&System_ArgumentNullException_TypeInfo);
							uVar6 = func_0x02600c80();
							uVar7 = func_0x02600a20(&"value");
							FUN_04a9ebd0(uVar6,uVar7,0);
							uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
							FUN_02600b5c(uVar6,uVar7);
						}
						if ((pSVar4 == pSVar3) || (pSVar3._stringLength == 0)) {
							return true;
						}
						if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						plVar5 = (long *)FUN_04b03eb8(0);
						if ((plVar5 != (long *)0x0) && (plVar5 = (long *)(**(code **)(*plVar5 + 0x1f8)) (plVar5,*(undefined8 *)(*plVar5 + 0x200)), plVar5 != (long *)0x0)) {
							uVar2 = (**(code **)(*plVar5 + 0x1c8)) (plVar5,pSVar4,pSVar3,0,*(undefined8 *)(*plVar5 + 0x1d0));
							return (bool)uVar2;
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <FloorFinishChecks>b__19_1(BoxCollider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			pSVar1 = "Threshold_";
			this = 0x0;
			if (pSVar3 != null) {
				if ("Threshold_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <FloorFinishChecks>b__19_2(BoxCollider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			pSVar1 = "FloorFill_";
			this = 0x0;
			if (pSVar3 != null) {
				if ("FloorFill_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <FloorFinishChecks>b__19_3(BoxCollider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			pSVar1 = "FloorTrim_";
			this = 0x0;
			if (pSVar3 != null) {
				if ("FloorTrim_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <GunSpotChecks>b__25_1(LootSpawnPoint s)
	{
		if (s != null) {
			return s.tier == 0;
		}
		ThrowNullReferenceException();
	}

	internal bool <GunSpotChecks>b__25_2(LootSpawnPoint s)
	{
		if (s != null) {
			return s.tier == 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <GunSpotChecks>b__25_3(LootSpawnPoint s)
	{
		if (s != null) {
			return s.tier == 2;
		}
		ThrowNullReferenceException();
	}

	internal bool <GunSpotChecks>b__25_4(LootSpawnPoint s)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		if (s != null) {
			fVar5 = s.respawnSeconds;
			fVar1 = Wardraft_Maps_LootRules.RespawnSeconds(s.tier);
			fVar3 = ABS(fVar5);
			if (fVar3 <= ABS(fVar1)) {
				fVar3 = ABS(fVar1);
			}
			fVar4 = UnityEngine_Mathf.Epsilon * 8.0;
			fVar2 = fVar3 * 1e-06;
			if (fVar3 * 1e-06 <= fVar4) {
				fVar2 = fVar4;
			}
			return ABS(fVar1 - fVar5) < fVar2;
		}
		ThrowNullReferenceException();
	}

	internal bool <GunSpotChecks>b__25_5(LootSpawnPoint s)
	{
		ushort *puVar1;
		ushort *puVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		undefined1 uVar5;
		byte bVar6;
		long *plVar7;
		long *plVar8;
		undefined8 *puVar9;
		undefined8 uVar10;
		ulong uVar11;
		System_String_o *pSVar12;
		long lVar13;
		long lVar14;
		long lVar15;
		ulong uVar16;
		int *piVar17;

		if (s != null) {
			if (s.tier == 0) {
				plVar7 = (long *)func_0x02600adc(string___TypeInfo,3);
				this = 0x0;
				if (plVar7 == (long *)0x0) goto LAB_02b86cc8;
				if ((int)plVar7[3] != 0) {
					plVar7[4] = (long)"Glock";
					func_0x026009b8(plVar7 + 4);
					if (1 < *(uint *)(plVar7 + 3)) {
						plVar7[5] = (long)"TEC9";
						func_0x026009b8(plVar7 + 5);
						if (2 < *(uint *)(plVar7 + 3)) {
							plVar7[6] = (long)"Badger";
		LAB_02b86c80:
							func_0x026009b8();
							pMVar3 = Method_System_Linq_Enumerable_Contains<string>__;
							pSVar12 = s.itemKey;
							lVar13 = *(long *)(Method_System_Linq_Enumerable_Contains<string>__ + 0x38);
							if (lVar13 == 0) {
								func_0x025e3510(Method_System_Linq_Enumerable_Contains<string>__);
								lVar13 = *(long *)(pMVar3 + 0x38);
							}
							lVar13 = *(long *)(lVar13 + 8);
							if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
								lVar13 = func_0x025e34b4(lVar13);
							}
							plVar8 = (long *)func_0x02600b70(plVar7,lVar13);
							if (plVar8 != (long *)0x0) {
								lVar13 = *(long *)(*(long *)(pMVar3 + 0x38) + 8);
								if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
									lVar13 = func_0x025e34b4(lVar13);
								}
								lVar14 = *plVar8;
								uVar16 = (ulong)*(ushort *)(lVar14 + 0x12e);
								if (uVar16 != 0) {
									piVar17 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
									do {
										if (*(long *)(piVar17 + -2) == lVar13) {
											puVar9 = (undefined8 *)(lVar14 + (long)(*piVar17 + 4) * 0x10 + 0x138);
											goto LAB_03162a84;
										}
										uVar16 = uVar16 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar16 != 0);
								}
								puVar9 = (undefined8 *)func_0x025e35b8(plVar8,lVar13,4);
		LAB_03162a84:
								uVar5 = (*(code *)*puVar9)(plVar8,pSVar12,puVar9[1]);
								return (bool)uVar5;
							}
							lVar13 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x20);
							if (*(long *)(lVar13 + 0x38) == 0) {
								func_0x02600a0c(&System_IDisposable_TypeInfo);
								func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
								if (*(long *)(lVar13 + 0x38) == 0) {
									func_0x025e3510(lVar13);
								}
							}
							plVar8 = (long *)func_0x02d31dc0(*(undefined8 *)(*(long *)(lVar13 + 0x38) + 8));
							if (plVar7 == (long *)0x0) {
								uVar10 = func_0x02600a20(&"source");
								uVar10 = FUN_04e41aec(uVar10,0);
								FUN_02600b5c(uVar10,lVar13);
							}
							lVar14 = *(long *)(*(long *)(lVar13 + 0x38) + 0x20);
							if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
								lVar14 = func_0x025e34b4(lVar14);
							}
							lVar15 = *plVar7;
							uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
							if (uVar16 != 0) {
								piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
								do {
									if (*(long *)(piVar17 + -2) == lVar14) {
										puVar9 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
										goto LAB_0316358c;
									}
									uVar16 = uVar16 - 1;
									piVar17 = piVar17 + 4;
								} while (uVar16 != 0);
							}
							puVar9 = (undefined8 *)func_0x025e35b8(plVar7,lVar14,0);
		LAB_0316358c:
							plVar7 = (long *)(*(code *)*puVar9)(plVar7,puVar9[1]);
							do {
								lVar14 = *plVar7;
								uVar16 = (ulong)*(ushort *)(lVar14 + 0x12e);
								if (uVar16 != 0) {
									piVar17 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar17 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar9 = (undefined8 *)(lVar14 + (long)*piVar17 * 0x10 + 0x138);
											goto LAB_031635f4;
										}
										uVar16 = uVar16 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar16 != 0);
								}
								puVar9 = (undefined8 *) func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_031635f4:
								bVar6 = (*(code *)*puVar9)(plVar7,puVar9[1]);
								if ((bVar6 & 1) == 0) {
									bVar6 = 0;
									break;
								}
								lVar14 = *(long *)(*(long *)(lVar13 + 0x38) + 0x30);
								if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
									lVar14 = func_0x025e34b4(lVar14);
								}
								lVar15 = *plVar7;
								uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
								if (uVar16 != 0) {
									piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
									do {
										if (*(long *)(piVar17 + -2) == lVar14) {
											puVar9 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
											goto LAB_0316366c;
										}
										uVar16 = uVar16 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar16 != 0);
								}
								puVar9 = (undefined8 *)func_0x025e35b8(plVar7,lVar14,0);
		LAB_0316366c:
								uVar10 = (*(code *)*puVar9)(plVar7,puVar9[1]);
								lVar14 = **(long **)(lVar13 + 0x38);
								if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
									lVar14 = func_0x025e34b4(lVar14);
								}
								lVar15 = *plVar8;
								uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
								if (uVar16 != 0) {
									piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
									do {
										if (*(long *)(piVar17 + -2) == lVar14) {
											puVar9 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
											goto LAB_031636e4;
										}
										uVar16 = uVar16 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar16 != 0);
								}
								puVar9 = (undefined8 *)func_0x025e35b8(plVar8,lVar14,0);
		LAB_031636e4:
								uVar16 = (*(code *)*puVar9)(plVar8,uVar10,pSVar12,puVar9[1]);
							} while ((uVar16 & 1) == 0);
							if (plVar7 != (long *)0x0) {
								lVar13 = *plVar7;
								uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
								if (uVar16 != 0) {
									piVar17 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
									do {
										if (*(System_IDisposable_c **)(piVar17 + -2) == System_IDisposable_TypeInfo) {
											puVar9 = (undefined8 *)(lVar13 + (long)*piVar17 * 0x10 + 0x138);
											goto LAB_03163768;
										}
										uVar16 = uVar16 - 1;
										piVar17 = piVar17 + 4;
									} while (uVar16 != 0);
								}
								puVar9 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_03163768:
								(*(code *)*puVar9)(plVar7,puVar9[1]);
							}
							return (bool)(bVar6 & 1);
						}
					}
				}
			}
			else {
				if (s.tier != 1) {
					pSVar12 = s.itemKey;
					if (pSVar12 == "Osprey50") {
						return true;
					}
					if (pSVar12 == null) {
						return false;
					}
					if ("Osprey50" == null) {
						return false;
					}
					if (pSVar12._stringLength == "Osprey50"._stringLength) {
						puVar1 = &pSVar12._firstChar;
						puVar2 = &"Osprey50"._firstChar;
						lVar13 = (long)pSVar12._stringLength << 1;
						if (puVar1 != puVar2) {
							lVar14 = FUN_04b9ca54(0,0,lVar13,0);
							uVar10 = FUN_04b9ca60(lVar13,0);
							uVar16 = FUN_04b9ca6c(uVar10,0);
							if (7 < uVar16) {
								lVar13 = FUN_04b9ca80(uVar10,8,0);
								while( true ) {
									uVar16 = FUN_04b9ca6c(lVar13,0);
									uVar11 = FUN_04b9ca6c(lVar14,0);
									if (uVar16 <= uVar11) {
										return *(long *)((long)puVar1 + lVar13) == *(long *)((long)puVar2 + lVar13);
									}
									uVar16 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar14), *(undefined8 *)((long)puVar2 + lVar14),0);
									if ((uVar16 & 1) != 0) break;
									lVar14 = FUN_04b9ca78(lVar14,8,0);
								}
								return false;
							}
							uVar16 = FUN_04b9ca6c(uVar10,0);
							uVar11 = FUN_04b9ca6c(lVar14,0);
							if (uVar11 < uVar16) {
								do {
									bVar4 = *(char *)((long)puVar1 + lVar14) == *(char *)((long)puVar2 + lVar14);
									if (!bVar4) {
										return bVar4;
									}
									lVar14 = FUN_04b9ca78(lVar14,1,0);
									uVar16 = FUN_04b9ca6c(uVar10,0);
									uVar11 = FUN_04b9ca6c(lVar14,0);
								} while (uVar11 < uVar16);
								return bVar4;
							}
						}
						return true;
					}
					return false;
				}
				plVar7 = (long *)func_0x02600adc(string___TypeInfo,6);
				this = 0x0;
				if (plVar7 == (long *)0x0) goto LAB_02b86cc8;
				if ((int)plVar7[3] != 0) {
					plVar7[4] = (long)"WrenPDW";
					func_0x026009b8(plVar7 + 4);
					if (1 < *(uint *)(plVar7 + 3)) {
						plVar7[5] = (long)"Hornet50";
						func_0x026009b8(plVar7 + 5);
						if (2 < *(uint *)(plVar7 + 3)) {
							plVar7[6] = (long)"Taiga39";
							func_0x026009b8(plVar7 + 6);
							if (3 < *(uint *)(plVar7 + 3)) {
								plVar7[7] = (long)"MartenC5";
								func_0x026009b8(plVar7 + 7);
								if (4 < *(uint *)(plVar7 + 3)) {
									plVar7[8] = (long)"Harrow12";
									func_0x026009b8(plVar7 + 8);
									if (5 < *(uint *)(plVar7 + 3)) {
										plVar7[9] = (long)"StoatA2";
										goto LAB_02b86c80;
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02b86cc8:
		ThrowNullReferenceException(this);
	}

	internal bool <GunSpotChecks>b__25_6(LootSpawnPoint s)
	{
		if (s != null) {
			return s.tier == 2;
		}
		ThrowNullReferenceException();
	}

	internal bool <GunSpotChecks>b__25_7(Collider c)
	{
		bool bVar1;

		if (c != null) {
			bVar1 = UnityEngine_Collider.get_enabled(c);
			if (bVar1) {
				bVar1 = UnityEngine_Collider.get_isTrigger(c);
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal float <GunSpotChecks>b__25_9(RaycastHit h)
	{
		return h.m_Distance;
	}

	internal string <LayoutRuleChecks>b__29_2(Transform t)
	{
		System_String_o *pSVar1;

		if (t != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar1 = (*pcRam0000000005e1afe8)(t);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <LayoutRuleChecks>b__29_5(Collider c)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *__this_00;

		if (c != null) {
			bVar1 = UnityEngine_Collider.get_isTrigger(c);
			if (!bVar1) {
				pSVar3 = UnityEngine_Object.get_name(c);
				bVar1 = System_String.op_Inequality(pSVar3,"Ground");
				if (bVar1) {
					__this_00 = UnityEngine_Component.get_gameObject(c);
					this = 0x0;
					if (__this_00 != null) {
						iVar2 = UnityEngine_GameObject.get_layer(__this_00);
						if (iVar2 != 0) {
							return false;
						}
						pSVar3 = UnityEngine_Object.get_name(c);
						this = 0x0;
						if (pSVar3 != null) {
							bVar1 = System_String.StartsWith(pSVar3,"Roof_Collider");
							return !bVar1;
						}
					}
					goto LAB_02b86e20;
				}
			}
			return false;
		}
		LAB_02b86e20:
		ThrowNullReferenceException(this);
	}

	internal bool <LayoutRuleChecks>b__29_6(LootSpawnPoint s)
	{
		if (s != null) {
			return s.tier == 2;
		}
		ThrowNullReferenceException();
	}

	internal string <LayoutRuleChecks>b__29_7(LootSpawnPoint s)
	{
		System_String_o *pSVar1;

		if (s != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar1 = (*pcRam0000000005e1afe8)(s);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <V3Checks>b__30_0(BreakableGlass p)
	{
		undefined1 uVar1;
		Il2CppObject *pIVar2;

		if ((p != null) && (pIVar2 = UnityEngine_Component.GetComponent<object>(p,  Method_UnityEngine_Component_GetComponent<Collider>__), this = 0x0, pIVar2 != null)) {
			if (pcRam0000000005e1c5d8 == (code *)0x0) {
				pcRam0000000005e1c5d8 = (code *)func_0x026009d0(&UNK_01176f0d /* constant table: int[] {1953066581, 1735279993, 778399337, 1819045699} */);
			}
			uVar1 = (*pcRam0000000005e1c5d8)(pIVar2);
			return (bool)uVar1;
		}
		ThrowNullReferenceException(this);
	}

	internal Collider <V3Checks>b__30_1(BreakableGlass p)
	{
		MethodInfo *pMVar1;
		System_Type_o *pSVar2;
		long lVar3;
		System_RuntimeTypeHandle_o handle;
		undefined8 uStack_28;

		pMVar1 = Method_UnityEngine_Component_GetComponent<Collider>__;
		if (p != null) {
			lVar3 = *(long *)(Method_UnityEngine_Component_GetComponent<Collider>__ + 0x38);
			if (lVar3 == 0) {
				func_0x02600a0c(&System_Type_TypeInfo);
				lVar3 = *(long *)(pMVar1 + 0x38);
				if (lVar3 == 0) {
					func_0x025e3510(pMVar1);
					lVar3 = *(long *)(pMVar1 + 0x38);
				}
			}
			uStack_28 = 0;
			handle.value = *(longlong *)(lVar3 + 8);
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = System_Type.GetTypeFromHandle(handle);
			FUN_05460f28(p,pSVar2,&uStack_28,0);
			return 0x0;
		}
		ThrowNullReferenceException(this);
	}

	internal float <V3Checks>b__30_8(MapBuildingInfo i)
	{
		if (i != null) {
			return i.topHeight;
		}
		ThrowNullReferenceException();
	}

	internal bool <V3Checks>b__30_2(MapBuildingInfo i)
	{
		if (i != null) {
			return i.purpose == 7;
		}
		ThrowNullReferenceException();
	}

	internal bool <V3Checks>b__30_9(MapBuildingInfo o)
	{
		if (o != null) {
			return o.purpose != 7;
		}
		ThrowNullReferenceException();
	}

	internal string <V3Checks>b__30_4(MapBuildingInfo tw)
	{
		long lVar1;
		undefined8 uVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		int iVar5;
		float fVar6;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		long lStack_48;

		pSVar3 = "F1";
		if (tw == null) {
			ThrowNullReferenceException(this);
		}
		fVar6 = tw.topHeight;
		uVar4 = FUN_04af30ac(0);
		if ((System_Number_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Number_TypeInfo);
		}
		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		uStack_58 = 0;
		uStack_60 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		FUN_049cd154(&uStack_70,&uStack_b0,0x20,0);
		if (pSVar3 == null) {
			uVar2 = 0;
			iVar5 = 0;
		}
		else {
			uVar2 = FUN_049af0d0(pSVar3,0);
			iVar5 = pSVar3._stringLength;
		}
		if ((System_Number_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = FUN_04b556b0(fVar6,&uStack_70,uVar2,iVar5,uVar4);
		if (pSVar3 == null) {
			pSVar3 = FUN_049cd190(&uStack_70,0);
		}
		if (*(long *)(lVar1 + 0x28) == lStack_48) {
			return pSVar3;
		}
		FUN_05699c00();
	}

	internal bool <V3Checks>b__30_11(MapBuildingInfo i)
	{
		if (i != null) {
			return i.purpose != 7;
		}
		ThrowNullReferenceException();
	}

	internal bool <V3Checks>b__30_5(MapOpening o)
	{
		if (o != null) {
			return o.kind == 2;
		}
		ThrowNullReferenceException();
	}

	internal bool <V3Checks>b__30_6(LightMarker m)
	{
		if (m != null) {
			return m.kind == 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <V3Checks>b__30_7(Transform t)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (t != null) {
			pSVar3 = UnityEngine_Object.get_name(t);
			pSVar1 = "Backdrop";
			this = 0x0;
			if (pSVar3 != null) {
				if ("Backdrop" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <V4Checks>b__31_6(Transform t)
	{
		bool bVar1;
		byte bVar2;
		System_String_o *__this_00;
		UnityEngine_Transform_o *pUVar3;

		if ((t != null) && (__this_00 = UnityEngine_Object.get_name(t), this = 0x0, __this_00 != null)) {
			bVar1 = System_String.Contains(__this_00,"Rail");
			if (bVar1) {
				pUVar3 = UnityEngine_Transform.Find(t,"TopRail");
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pUVar3,0);
				return (bool)(~bVar2 & 1);
			}
			return false;
		}
		ThrowNullReferenceException(this);
	}

	internal bool <V4Checks>b__31_7(Transform t)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (t == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(t);
		if (pSVar4 == "Post") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Post" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Post"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Post"._firstChar;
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

	internal bool <V4Checks>b__31_9(Transform t)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (t == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(t);
		if (pSVar4 == "Post") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Post" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Post"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Post"._firstChar;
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

	internal float <V4Checks>b__31_11(float x)
	{
		return x;
	}

	internal bool <V4Checks>b__31_0(FarDetailCuller x)
	{
		undefined1 uVar1;

		if (x != null) {
			if (pcRam0000000005e1ad20 == (code *)0x0) {
				pcRam0000000005e1ad20 = (code *)func_0x026009d0(&UNK_011614c8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			uVar1 = (*pcRam0000000005e1ad20)(x);
			return (bool)uVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <V4Checks>b__31_1(MapBuildingInfo i)
	{
		if (i != null) {
			return i.purpose == 7;
		}
		ThrowNullReferenceException();
	}

	internal float <V4Checks>b__31_2(MapBuildingInfo i)
	{
		if (i != null) {
			return i.topHeight;
		}
		ThrowNullReferenceException();
	}

	internal bool <V4Checks>b__31_16(Transform t)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Object_o *x;
		System_String_o *pSVar3;

		if (t == null) {
			ThrowNullReferenceException(this);
		}
		x =  UnityEngine_Component.GetComponentInChildren<object>(t,  Method_UnityEngine_Component_GetComponentInChildren<Renderer>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pSVar3 = UnityEngine_Object.get_name(t);
			bVar2 = FUN_049b05dc(pSVar3,"CeilingLight",0);
			return (bool)(~bVar2 & 1);
		}
		return false;
	}

	internal RoomType <V4Checks>b__31_3(MapRoom r)
	{
		if (r != null) {
			return r.type;
		}
		ThrowNullReferenceException();
	}

	internal RoomType <V4Checks>b__31_4(IGrouping<RoomType, MapRoom> g)
	{
		ushort uVar1;
		int iVar2;
		VirtualInvokeData *pVVar3;
		System_Linq_IGrouping_RoomType__MapRoom__c *pSVar4;
		ulong uVar5;
		int *piVar6;

		if (g == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = g.klass;
		uVar1._0_1_ = (pSVar4._2).rank;
		uVar1._1_1_ = (pSVar4._2).minimumAlignment;
		uVar5 = (ulong)uVar1;
		if (uVar5 != 0) {
			piVar6 = &((pSVar4._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar6 + -2)).interfaceType == System_Linq_IGrouping<RoomType,_MapRoom>_TypeInfo) {
					pVVar3 = pSVar4.vtable + *piVar6;
					goto LAB_02b873bc;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pVVar3 = (VirtualInvokeData *) func_0x025e35b8(g,System_Linq_IGrouping<RoomType,_MapRoom>_TypeInfo,0);
		LAB_02b873bc:
		iVar2 = (*pVVar3.methodPtr)(g,pVVar3.method);
		return iVar2;
	}

	internal Transform <V4Checks>b__31_17(ClimbOpening h)
	{
		UnityEngine_Transform_o *pUVar1;

		if ((h != null) && (pUVar1 = UnityEngine_Component.get_transform(h), this = 0x0, pUVar1 != null)) {
			if (pcRam0000000005e1b2a8 == (code *)0x0) {
				pcRam0000000005e1b2a8 = (code *)func_0x026009d0(&UNK_0116619e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			pUVar1 = (*pcRam0000000005e1b2a8)(pUVar1);
			return pUVar1;
		}
		ThrowNullReferenceException(this);
	}

	internal Transform <V4Checks>b__31_5(ClimbOpening h)
	{
		UnityEngine_Transform_o *pUVar1;

		if ((h != null) && (pUVar1 = UnityEngine_Component.get_transform(h), this = 0x0, pUVar1 != null)) {
			if (pcRam0000000005e1b2a8 == (code *)0x0) {
				pcRam0000000005e1b2a8 = (code *)func_0x026009d0(&UNK_0116619e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			pUVar1 = (*pcRam0000000005e1b2a8)(pUVar1);
			return pUVar1;
		}
		ThrowNullReferenceException(this);
	}

	internal bool <V5Checks>b__32_0(MapBuildingInfo i)
	{
		if (i != null) {
			return i.purpose == 7;
		}
		ThrowNullReferenceException();
	}

	internal float <V5Checks>b__32_1(MapBuildingInfo i)
	{
		if (i != null) {
			return i.topHeight;
		}
		ThrowNullReferenceException();
	}

	internal bool <V5Checks>b__32_3(MapBuildingInfo i)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (i == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(i);
		if (pSVar4 == "Building_W") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Building_W" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Building_W"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Building_W"._firstChar;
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

	internal string <V5Checks>b__32_5(MapBuildingInfo t)
	{
		System_Object_array *args;
		System_String_o *pSVar1;
		long lVar2;
		Il2CppObject *pIVar3;
		undefined8 uVar4;
		UnityEngine_Vector2_o UVar5;
		float fStack_3c;
		float fStack_38;
		float fStack_34;

		args = func_0x02600adc(object___TypeInfo,4);
		if ((pSVar1 != null) && (lVar2 = func_0x02600b70(pSVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02b876b4:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar1;
			func_0x026009b8(args.m_Items,pSVar1);
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar5 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(t);
			fStack_34 = UVar5.x;
			pIVar3 = func_0x02600b74(fStack_34,UVar5.y,float_TypeInfo,&fStack_34);
			if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02b876b4;
			if (1 < (uint)args.Length) {
				args[1] = pIVar3;
				func_0x026009b8(args.m_Items + 1,pIVar3);
				UVar5 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(t);
				fStack_38 = UVar5.y;
				pIVar3 = func_0x02600b74(UVar5.x,float_TypeInfo,&fStack_38);
				if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02b876b4;
				if (2 < (uint)args.Length) {
					args[2] = pIVar3;
					func_0x026009b8(args.m_Items + 2,pIVar3);
					fStack_3c = t.topHeight;
					pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_3c);
					if ((pIVar3 != null) && (lVar2 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02b876b4;
					if (3 < (uint)args.Length) {
						args[3] = pIVar3;
						func_0x026009b8(args.m_Items + 3,pIVar3);
						pSVar1 = System_String.Format("{0} at ({1:F0}, {2:F0}) roof {3:F1} m",args);
						return pSVar1;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	internal bool <V5Checks>b__32_7(Collider c)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (c != null) {
			pSVar3 = UnityEngine_Object.get_name(c);
			pSVar1 = "Rock";
			this = 0x0;
			if (pSVar3 != null) {
				if ("Rock" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <V5Checks>b__32_8(Transform t)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (t != null) {
			pSVar3 = UnityEngine_Object.get_name(t);
			pSVar1 = "ConcreteWall_";
			this = 0x0;
			if (pSVar3 != null) {
				if ("ConcreteWall_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <NetworkChecks>b__35_1(Transform t)
	{
		bool bVar1;
		byte bVar2;
		System_String_o *pSVar3;
		Il2CppObject *pIVar4;

		if (t != null) {
			pSVar3 = UnityEngine_Object.get_name(t);
			bVar1 = System_String.op_Equality(pSVar3,"Deck");
			if (!bVar1) {
				pSVar3 = UnityEngine_Object.get_name(t);
				bVar1 = System_String.op_Equality(pSVar3,"RampDeck");
				if (!bVar1) {
					return false;
				}
			}
			pIVar4 = UnityEngine_Component.GetComponent<object>(t,  Method_UnityEngine_Component_GetComponent<BoxCollider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = FUN_0546718c(pIVar4,0);
			return (bool)(~bVar2 & 1);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <NetworkChecks>b__35_2(Collider c)
	{
		bool bVar1;
		System_String_o *pSVar2;
		UnityEngine_Transform_o *pUVar3;

		if (c != null) {
			pSVar2 = UnityEngine_Object.get_name(c);
			bVar1 = System_String.op_Equality(pSVar2,"Post");
			if (!bVar1) {
				return false;
			}
			pUVar3 = UnityEngine_Component.get_transform(c);
			this = 0x0;
			if (pUVar3 != null) {
				pUVar3 = UnityEngine_Transform.get_parent(pUVar3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (!bVar1) {
					return false;
				}
				pUVar3 = UnityEngine_Component.get_transform(c);
				this = 0x0;
				if (pUVar3 != null) {
					pUVar3 = UnityEngine_Transform.get_parent(pUVar3);
					this = 0x0;
					if (pUVar3 != null) {
						pSVar2 = UnityEngine_Object.get_name(pUVar3);
						this = 0x0;
						if (pSVar2 != null) {
							bVar1 = System_String.StartsWith(pSVar2,"Rail");
							return !bVar1;
						}
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <NetworkChecks>b__35_3(Transform t)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		long *plVar4;
		undefined8 uVar5;
		undefined8 uVar6;

		if (t != null) {
			pSVar3 = UnityEngine_Object.get_name(t);
			pSVar1 = "CatwalkRamp_";
			this = 0x0;
			if (pSVar3 != null) {
				if ("CatwalkRamp_" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar5 = func_0x02600c80();
					uVar6 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar5,uVar6,0);
					uVar6 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar5,uVar6);
				}
				if ((pSVar3 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar4 = (long *)FUN_04b03eb8(0);
				if ((plVar4 != (long *)0x0) && (plVar4 = (long *)(**(code **)(*plVar4 + 0x1f8))(plVar4,*(undefined8 *)(*plVar4 + 0x200)), plVar4 != (long *)0x0)) {
					uVar2 = (**(code **)(*plVar4 + 0x1c8)) (plVar4,pSVar3,pSVar1,0,*(undefined8 *)(*plVar4 + 0x1d0));
					return (bool)uVar2;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <NetworkChecks>b__35_4(Transform r)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		byte bVar3;
		System_Object_array *pSVar4;
		VirtualInvokeData *pVVar5;
		long *plVar6;
		undefined8 *puVar7;
		undefined8 uVar8;
		System_String_o **ppSVar9;
		Il2CppClass *pIVar10;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar11;
		Il2CppClass *pIVar12;
		long lVar13;
		long lVar14;
		ulong uVar15;
		int *piVar16;
		System_Func_Transform__bool__o *__this_00;
		Wardraft_Dev_WinterMapSelfTest___c_o *object;

		if (r == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(r,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_00 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__35_10;
		if (__this_00 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			object = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_00 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_00,object, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<NetworkChecks>b__35_10__, 0x0);
			pWVar11 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar11.__9__35_10 = __this_00;
			func_0x026009b8(&pWVar11.__9__35_10,__this_00);
		}
		pMVar2 = Method_System_Linq_Enumerable_All<Transform>__;
		if (*(long *)(Method_System_Linq_Enumerable_All<Transform>__ + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(pMVar2 + 0x38) == 0) {
				func_0x025e3510(pMVar2);
			}
		}
		if (pSVar4 == null) {
			ppSVar9 = &"source";
		}
		else {
			if (__this_00 != null) {
				pIVar10 = **(undefined8 **)(pMVar2 + 0x38);
				if (((pIVar10._2).field_0x6d & 1) == 0) {
					pIVar10 = func_0x025e34b4(pIVar10);
				}
				pIVar12 = (pSVar4.obj).klass;
				uVar1._0_1_ = (pIVar12._2).rank;
				uVar1._1_1_ = (pIVar12._2).minimumAlignment;
				uVar15 = (ulong)uVar1;
				if (uVar15 != 0) {
					piVar16 = &((pIVar12._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == pIVar10) {
							pVVar5 = pIVar12.vtable + *piVar16;
							goto LAB_0314f090;
						}
						uVar15 = uVar15 - 1;
						piVar16 = piVar16 + 4;
					} while (uVar15 != 0);
				}
				pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pSVar4,pIVar10,0);
		LAB_0314f090:
				plVar6 = (long *)(*pVVar5.methodPtr)(pSVar4,pVVar5.method);
				do {
					lVar13 = *plVar6;
					uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar15 != 0) {
						piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar16 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar7 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
								goto LAB_0314f0f8;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0314f0f8:
					bVar3 = (*(code *)*puVar7)(plVar6,puVar7[1]);
					if ((bVar3 & 1) == 0) break;
					lVar13 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x18);
					if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
						lVar13 = func_0x025e34b4(lVar13);
					}
					lVar14 = *plVar6;
					uVar15 = (ulong)*(ushort *)(lVar14 + 0x12e);
					if (uVar15 != 0) {
						piVar16 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
						do {
							if (*(long *)(piVar16 + -2) == lVar13) {
								puVar7 = (undefined8 *)(lVar14 + (long)*piVar16 * 0x10 + 0x138);
								goto LAB_0314f170;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					puVar7 = (undefined8 *)func_0x025e35b8(plVar6,lVar13,0);
		LAB_0314f170:
					uVar8 = (*(code *)*puVar7)(plVar6,puVar7[1]);
					uVar15 = (*(code *)__this_00.invoke_impl)(__this_00.method_code,uVar8,__this_00.method);
				} while ((uVar15 & 1) != 0);
				if (plVar6 != (long *)0x0) {
					lVar13 = *plVar6;
					uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar15 != 0) {
						piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar16 + -2) == System_IDisposable_TypeInfo) {
								puVar7 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
								goto LAB_0314f1f4;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_0314f1f4:
					(*(code *)*puVar7)(plVar6,puVar7[1]);
				}
				return (bool)((bVar3 ^ 1) & 1);
			}
			ppSVar9 = &"predicate";
		}
		uVar8 = func_0x02600a20(ppSVar9);
		uVar8 = FUN_04e41aec(uVar8,0);
		FUN_02600b5c(uVar8,pMVar2);
	}

	internal bool <NetworkChecks>b__35_10(Transform x)
	{
		System_String_o *pSVar1;
		undefined1 uVar2;
		long lVar3;

		pSVar1 = "CatwalkRamp";
		if (x == null) {
			ThrowNullReferenceException(this);
		}
		if (pcRam0000000005e1ad50 == (code *)0x0) {
			pcRam0000000005e1ad50 = (code *)func_0x026009d0(&UNK_0117b29f /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */,"CatwalkRamp",0);
		}
		lVar3 = (*pcRam0000000005e1ad50)(x);
		if (lVar3 != 0) {
			if (pcRam0000000005e1ae30 == (code *)0x0) {
				pcRam0000000005e1ae30 = (code *)func_0x026009d0(&UNK_0115de0e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
			}
			uVar2 = (*pcRam0000000005e1ae30)(lVar3,pSVar1);
			return (bool)uVar2;
		}
		ThrowNullReferenceException();
	}

	internal string <NetworkChecks>b__35_5(Transform r)
	{
		System_String_o *pSVar1;

		if (r != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar1 = (*pcRam0000000005e1afe8)(r);
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	internal string <NetworkChecks>b__35_6(CatwalkEnd e)
	{
		UnityEngine_Vector3_o direction;
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Collider_o *__this_00;
		System_String_o *pSVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o origin;
		UnityEngine_RaycastHit_o UStack_90;

		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		if (e != null) {
			pUVar2 = UnityEngine_Component.get_transform(e);
			this = 0x0;
			if (pUVar2 != null) {
				UVar8 = UnityEngine_Transform.get_position(pUVar2);
				pUVar2 = UnityEngine_Component.get_transform(e);
				this = 0x0;
				if (pUVar2 != null) {
					UVar9 = UnityEngine_Transform.get_forward(pUVar2);
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar5 = (pUVar4.upVector).x;
					fVar6 = (pUVar4.upVector).y;
					fVar7 = (pUVar4.upVector).z;
					if (cRam0000000005e09130 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09130 = '\x01';
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					direction = pUVar4.downVector;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					origin.y = UVar8.y + UVar9.y * 0.15 + fVar6 * 0.3;
					origin.x = UVar8.x + UVar9.x * 0.15 + fVar5 * 0.3;
					origin.z = UVar8.z + UVar9.z * 0.15 + fVar7 * 0.3;
					bVar1 = UnityEngine_Physics.Raycast(origin,direction,&UStack_90,0.6,-1,1);
					if (!bVar1) {
						return "-";
					}
					__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_90);
					this = 0x0;
					if (__this_00 != null) {
						pUVar2 = UnityEngine_Component.get_transform(__this_00);
						this = 0x0;
						if (pUVar2 != null) {
							pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
							this = 0x0;
							if (pUVar2 != null) {
								pSVar3 = UnityEngine_Object.get_name(pUVar2);
								return pSVar3;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <PlaytestFixChecks>b__39_0(MeshRenderer r)
	{
		bool bVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		long *plVar5;
		undefined8 uVar6;
		undefined8 uVar7;

		if (r != null) {
			pSVar3 = UnityEngine_Object.get_name(r);
			bVar1 = System_String.op_Equality(pSVar3,"Snow_Sill");
			if (bVar1) {
				return true;
			}
			pSVar3 = UnityEngine_Object.get_name(r);
			this = 0x0;
			if (pSVar3 != null) {
				bVar1 = System_String.StartsWith(pSVar3,"Snow_PostCaps_");
				if (bVar1) {
					return true;
				}
				pSVar4 = UnityEngine_Object.get_name(r);
				pSVar3 = "Snow_FenceDrift_";
				this = 0x0;
				if (pSVar4 != null) {
					if ("Snow_FenceDrift_" == null) {
						func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
						uVar6 = func_0x02600c80();
						uVar7 = func_0x02600a20(&"value");
						FUN_04a9ebd0(uVar6,uVar7,0);
						uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
						FUN_02600b5c(uVar6,uVar7);
					}
					if (pSVar3 == null) {
						func_0x02600a20(&System_ArgumentNullException_TypeInfo);
						uVar6 = func_0x02600c80();
						uVar7 = func_0x02600a20(&"value");
						FUN_04a9ebd0(uVar6,uVar7,0);
						uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
						FUN_02600b5c(uVar6,uVar7);
					}
					if ((pSVar4 == pSVar3) || (pSVar3._stringLength == 0)) {
						return true;
					}
					if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					plVar5 = (long *)FUN_04b03eb8(0);
					if ((plVar5 != (long *)0x0) && (plVar5 = (long *)(**(code **)(*plVar5 + 0x1f8))(plVar5,*(undefined8 *)(*plVar5 + 0x200)), plVar5 != (long *)0x0)) {
						uVar2 = (**(code **)(*plVar5 + 0x1c8)) (plVar5,pSVar4,pSVar3,0,*(undefined8 *)(*plVar5 + 0x1d0));
						return (bool)uVar2;
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <PlaytestFixChecks>b__39_1(Transform t)
	{
		bool bVar1;
		undefined1 uVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		long *plVar5;
		undefined8 uVar6;
		undefined8 uVar7;

		if (t != null) {
			pSVar3 = UnityEngine_Object.get_name(t);
			this = 0x0;
			if (pSVar3 != null) {
				bVar1 = System_String.StartsWith(pSVar3,"SnowCap");
				if (bVar1) {
					return true;
				}
				pSVar3 = UnityEngine_Object.get_name(t);
				this = 0x0;
				if (pSVar3 != null) {
					bVar1 = System_String.StartsWith(pSVar3,"SnowLip");
					if (bVar1) {
						return true;
					}
					pSVar4 = UnityEngine_Object.get_name(t);
					pSVar3 = "SnowDrift";
					this = 0x0;
					if (pSVar4 != null) {
						if ("SnowDrift" == null) {
							func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
							uVar6 = func_0x02600c80();
							uVar7 = func_0x02600a20(&"value");
							FUN_04a9ebd0(uVar6,uVar7,0);
							uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
							FUN_02600b5c(uVar6,uVar7);
						}
						if (pSVar3 == null) {
							func_0x02600a20(&System_ArgumentNullException_TypeInfo);
							uVar6 = func_0x02600c80();
							uVar7 = func_0x02600a20(&"value");
							FUN_04a9ebd0(uVar6,uVar7,0);
							uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
							FUN_02600b5c(uVar6,uVar7);
						}
						if ((pSVar4 == pSVar3) || (pSVar3._stringLength == 0)) {
							return true;
						}
						if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						plVar5 = (long *)FUN_04b03eb8(0);
						if ((plVar5 != (long *)0x0) && (plVar5 = (long *)(**(code **)(*plVar5 + 0x1f8)) (plVar5,*(undefined8 *)(*plVar5 + 0x200)), plVar5 != (long *)0x0)) {
							uVar2 = (**(code **)(*plVar5 + 0x1c8)) (plVar5,pSVar4,pSVar3,0,*(undefined8 *)(*plVar5 + 0x1d0));
							return (bool)uVar2;
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	internal bool <PlaytestFixChecks>b__39_2(Renderer r)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		long lVar6;
		undefined8 uVar7;
		ulong uVar8;
		ulong uVar9;
		long lVar10;

		if (r != null) {
			pUVar4 = UnityEngine_Renderer.get_sharedMaterial(r);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar3) {
				return false;
			}
			pUVar4 = UnityEngine_Renderer.get_sharedMaterial(r);
			this = 0x0;
			if (pUVar4 != null) {
				pSVar5 = UnityEngine_Object.get_name(pUVar4);
				if (pSVar5 == "Mat_SnowPile") {
					return true;
				}
				if (pSVar5 == null) {
					return false;
				}
				if ("Mat_SnowPile" == null) {
					return false;
				}
				if (pSVar5._stringLength == "Mat_SnowPile"._stringLength) {
					puVar1 = &pSVar5._firstChar;
					puVar2 = &"Mat_SnowPile"._firstChar;
					lVar10 = (long)pSVar5._stringLength << 1;
					if (puVar1 != puVar2) {
						lVar6 = FUN_04b9ca54(0,0,lVar10,0);
						uVar7 = FUN_04b9ca60(lVar10,0);
						uVar8 = FUN_04b9ca6c(uVar7,0);
						if (7 < uVar8) {
							lVar10 = FUN_04b9ca80(uVar7,8,0);
							while( true ) {
								uVar8 = FUN_04b9ca6c(lVar10,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
								if (uVar8 <= uVar9) {
									return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
								}
								uVar8 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar6), *(undefined8 *)((long)puVar2 + lVar6),0);
								if ((uVar8 & 1) != 0) break;
								lVar6 = FUN_04b9ca78(lVar6,8,0);
							}
							return false;
						}
						uVar8 = FUN_04b9ca6c(uVar7,0);
						uVar9 = FUN_04b9ca6c(lVar6,0);
						if (uVar9 < uVar8) {
							do {
								bVar3 = *(char *)((long)puVar1 + lVar6) == *(char *)((long)puVar2 + lVar6);
								if (!bVar3) {
									return bVar3;
								}
								lVar6 = FUN_04b9ca78(lVar6,1,0);
								uVar8 = FUN_04b9ca6c(uVar7,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
							} while (uVar9 < uVar8);
							return bVar3;
						}
					}
					return true;
				}
				return false;
			}
		}
		ThrowNullReferenceException(this);
	}

	internal Material <PlaytestFixChecks>b__39_3(Renderer r)
	{
		UnityEngine_Material_o *pUVar1;

		if (r != null) {
			if (pcRam0000000005e1a198 == (code *)0x0) {
				pcRam0000000005e1a198 = (code *)func_0x026009d0(&UNK_01165dc9 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			pUVar1 = (*pcRam0000000005e1a198)(r);
			return pUVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <PlaytestFixChecks>b__39_4(Material m)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		long lVar6;
		undefined8 uVar7;
		ulong uVar8;
		ulong uVar9;
		long lVar10;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(m,null);
		if (!bVar3) {
			return false;
		}
		if (m != null) {
			pUVar4 = UnityEngine_Material.get_shader(m);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar3) {
				return false;
			}
			pUVar4 = UnityEngine_Material.get_shader(m);
			if (pUVar4 != null) {
				pSVar5 = UnityEngine_Object.get_name(pUVar4);
				if (pSVar5 == "WARDRAFT/WinterSurface") {
					return true;
				}
				if (pSVar5 == null) {
					return false;
				}
				if ("WARDRAFT/WinterSurface" == null) {
					return false;
				}
				if (pSVar5._stringLength == "WARDRAFT/WinterSurface"._stringLength) {
					puVar1 = &pSVar5._firstChar;
					puVar2 = &"WARDRAFT/WinterSurface"._firstChar;
					lVar10 = (long)pSVar5._stringLength << 1;
					if (puVar1 != puVar2) {
						lVar6 = FUN_04b9ca54(0,0,lVar10,0);
						uVar7 = FUN_04b9ca60(lVar10,0);
						uVar8 = FUN_04b9ca6c(uVar7,0);
						if (7 < uVar8) {
							lVar10 = FUN_04b9ca80(uVar7,8,0);
							while( true ) {
								uVar8 = FUN_04b9ca6c(lVar10,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
								if (uVar8 <= uVar9) {
									return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
								}
								uVar8 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar6), *(undefined8 *)((long)puVar2 + lVar6),0);
								if ((uVar8 & 1) != 0) break;
								lVar6 = FUN_04b9ca78(lVar6,8,0);
							}
							return false;
						}
						uVar8 = FUN_04b9ca6c(uVar7,0);
						uVar9 = FUN_04b9ca6c(lVar6,0);
						if (uVar9 < uVar8) {
							do {
								bVar3 = *(char *)((long)puVar1 + lVar6) == *(char *)((long)puVar2 + lVar6);
								if (!bVar3) {
									return bVar3;
								}
								lVar6 = FUN_04b9ca78(lVar6,1,0);
								uVar8 = FUN_04b9ca6c(uVar7,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
							} while (uVar9 < uVar8);
							return bVar3;
						}
					}
					return true;
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	internal bool <PlaytestFixChecks>b__39_5(Material m)
	{
		bool bVar1;

		if (m != null) {
			bVar1 = UnityEngine_Material.HasProperty(m,"_Frost");
			return (bool)(~bVar1 & 1);
		}
		ThrowNullReferenceException(this);
	}

	internal bool <PlaytestFixChecks>b__39_6(Material m)
	{
		float fVar1;

		if (m != null) {
			fVar1 = UnityEngine_Material.GetFloat(m,"_Snow");
			return 0.5 < fVar1;
		}
		ThrowNullReferenceException(this);
	}

	internal Material <PlaytestFixChecks>b__39_7(Renderer r)
	{
		UnityEngine_Material_o *pUVar1;

		if (r != null) {
			if (pcRam0000000005e1a198 == (code *)0x0) {
				pcRam0000000005e1a198 = (code *)func_0x026009d0(&UNK_01165dc9 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			pUVar1 = (*pcRam0000000005e1a198)(r);
			return pUVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <PlaytestFixChecks>b__39_8(Material m)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		long *plVar6;
		undefined8 uVar7;
		undefined8 uVar8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(m,null);
		if (!bVar2) {
			return false;
		}
		if (m != null) {
			pUVar4 = UnityEngine_Material.get_shader(m);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar2) {
				return false;
			}
			pUVar4 = UnityEngine_Material.get_shader(m);
			if ((pUVar4 != null) && (pSVar5 = UnityEngine_Object.get_name(pUVar4), pSVar1 = "WARDRAFT/", pSVar5 != null)) {
				if ("WARDRAFT/" == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar7,uVar8,0);
					uVar8 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar7,uVar8);
				}
				if (pSVar1 == null) {
					func_0x02600a20(&System_ArgumentNullException_TypeInfo);
					uVar7 = func_0x02600c80();
					uVar8 = func_0x02600a20(&"value");
					FUN_04a9ebd0(uVar7,uVar8,0);
					uVar8 = func_0x02600a20(&Method_System_String_StartsWith__);
					FUN_02600b5c(uVar7,uVar8);
				}
				if ((pSVar5 == pSVar1) || (pSVar1._stringLength == 0)) {
					return true;
				}
				if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				plVar6 = (long *)FUN_04b03eb8(0);
				if ((plVar6 != (long *)0x0) && (plVar6 = (long *)(**(code **)(*plVar6 + 0x1f8))(plVar6,*(undefined8 *)(*plVar6 + 0x200)), plVar6 != (long *)0x0)) {
					uVar3 = (**(code **)(*plVar6 + 0x1c8)) (plVar6,pSVar5,pSVar1,0,*(undefined8 *)(*plVar6 + 0x1d0));
					return (bool)uVar3;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	internal string <PlaytestFixChecks>b__39_9(Material m)
	{
		UnityEngine_Shader_o *pUVar1;
		System_String_o *pSVar2;

		if ((m != null) && (pUVar1 = UnityEngine_Material.get_shader(m), this = 0x0, pUVar1 != null)) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar2 = (*pcRam0000000005e1afe8)(pUVar1);
			return pSVar2;
		}
		ThrowNullReferenceException(this);
	}

	internal bool <PlaytestFixChecks>b__39_10(string s)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;

		bVar3 = System_String.op_Equality(s,"WARDRAFT/WinterSurface");
		if ((((bVar3) || (bVar3 = System_String.op_Equality(s,"WARDRAFT/FoliageCutout"), bVar3)) || (bVar3 = System_String.op_Equality(s,"WARDRAFT/WinterParticles"), bVar3)) || (((bVar3 = System_String.op_Equality(s,"WARDRAFT/WindowGlass"), bVar3 || (bVar3 = System_String.op_Equality(s,"WARDRAFT/ChainLink"), bVar3)) || (bVar3 = System_String.op_Equality(s,"WARDRAFT/CctvScreen"), bVar3)))) {
			return true;
		}
		if (s == "WARDRAFT/GlowBillboard") {
			return true;
		}
		if (s != null) {
			if ("WARDRAFT/GlowBillboard" == null) {
				return false;
			}
			if (s._stringLength != "WARDRAFT/GlowBillboard"._stringLength) {
				return false;
			}
			puVar1 = &s._firstChar;
			puVar2 = &"WARDRAFT/GlowBillboard"._firstChar;
			lVar8 = (long)s._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar8,0);
				uVar5 = FUN_04b9ca60(lVar8,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar8,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <PlaytestFixChecks>b__39_18(Transform t)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (t == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(t);
		bVar3 = System_String.op_Equality(pSVar4,"LampFixture");
		if (bVar3) {
			return true;
		}
		pSVar4 = UnityEngine_Object.get_name(t);
		bVar3 = System_String.op_Equality(pSVar4,"CeilingLight");
		if (bVar3) {
			return true;
		}
		pSVar4 = UnityEngine_Object.get_name(t);
		if (pSVar4 == "WallLamp") {
			return true;
		}
		if (pSVar4 == null) {
			return false;
		}
		if ("WallLamp" == null) {
			return false;
		}
		if (pSVar4._stringLength == "WallLamp"._stringLength) {
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"WallLamp"._firstChar;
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

	internal bool <PlaytestFixChecks>b__39_11(Light l)
	{
		UnityEngine_LightBakingOutput_o UStack_28;

		if (l != null) {
			UnityEngine_Light.get_bakingOutput(&UStack_28,l);
			return UStack_28.lightmapBakeType == 2;
		}
		ThrowNullReferenceException();
	}

	internal string <PlaytestFixChecks>b__39_12(MapBuildingInfo b)
	{
		if (b != null) {
			return b.displayName;
		}
		ThrowNullReferenceException();
	}

	internal string <PlaytestFixChecks>b__39_13(MapRoom r)
	{
		if (r != null) {
			return r.displayName;
		}
		ThrowNullReferenceException();
	}

	internal bool <PlaytestFixChecks>b__39_20(string w)
	{
		if (w != null) {
			return w._stringLength == 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <PlaytestFixChecks>b__39_15(string s)
	{
		bool bVar1;

		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Dev_WinterMapSelfTest.<PlaytestFixChecks>g__Simple_39_14(s);
		return (bool)(~bVar1 & 1);
	}

	internal bool <PlaytestFixChecks>b__39_16(Transform t)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (t == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(t);
		if (pSVar4 == "Sign") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Sign" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Sign"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Sign"._firstChar;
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

	internal bool <PlaytestFixChecks>b__39_17(Material m)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (m == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = UnityEngine_Object.get_name(m);
		if (pSVar4 == "Mat_Foliage") {
			return true;
		}
		if (pSVar4 != null) {
			if ("Mat_Foliage" == null) {
				return false;
			}
			if (pSVar4._stringLength != "Mat_Foliage"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"Mat_Foliage"._firstChar;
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

	internal bool <DoubleSpawnAndDespawn>b__41_1(LootSpawnPoint s)
	{
		if (s != null) {
			return s.tier == 0;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass16_0 // TypeDefIndex: 1558
{
	// Fields
	public Vector3 head; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <RunAll>b__0(SpawnPoint p)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		if ((p != null) && (__this_00 = UnityEngine_Component.get_transform(p), __this_00 != null)) {
			UVar4 = UnityEngine_Transform.get_position(__this_00);
			fVar1 = (this.head).x;
			fVar2 = (this.head).y;
			fVar3 = (this.head).z;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar3 = UVar4.z - fVar3;
			fVar1 = UVar4.x - fVar1;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return SQRT(fVar1 * fVar1 + fVar3 * fVar3);
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass19_0 // TypeDefIndex: 1559
{
	// Fields
	public BoxCollider a; // 0x10
	public Bounds ab; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <FloorFinishChecks>b__4(BoxCollider f)
	{
		bool bVar1;
		UnityEngine_Object_o *y;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Bounds_o UStack_48;

		y = this.a;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(f,y);
		if (!bVar1) {
			return false;
		}
		if (f != null) {
			UnityEngine_Collider.get_bounds(&UStack_48,f);
			fVar2 = (this.ab).m_Center.x;
			fVar3 = (this.ab).m_Extents.x;
			if (fVar2 + fVar3 < UStack_48.m_Center.x - UStack_48.m_Extents.x) {
				return false;
			}
			fVar4 = (this.ab).m_Center.y;
			fVar5 = (this.ab).m_Extents.y;
			if (UStack_48.m_Center.y + UStack_48.m_Extents.y < fVar4 - fVar5) {
				return false;
			}
			if (UStack_48.m_Center.x + UStack_48.m_Extents.x < fVar2 - fVar3) {
				return false;
			}
			if (fVar4 + fVar5 < UStack_48.m_Center.y - UStack_48.m_Extents.y) {
				return false;
			}
			fVar2 = (this.ab).m_Center.z;
			fVar3 = (this.ab).m_Extents.z;
			if (fVar2 + fVar3 < UStack_48.m_Center.z - UStack_48.m_Extents.z) {
				return false;
			}
			if (UStack_48.m_Center.z + UStack_48.m_Extents.z < fVar2 - fVar3) {
				return false;
			}
			UnityEngine_Collider.get_bounds(&UStack_48,f);
			if (this.a != null) {
				fVar2 = UStack_48.m_Center.y + UStack_48.m_Extents.y;
				UnityEngine_Collider.get_bounds(&UStack_48,this.a);
				return ABS(fVar2 - (UStack_48.m_Center.y + UStack_48.m_Extents.y)) <= 0.0015;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass24_0 // TypeDefIndex: 1560
{
	// Fields
	public MapDefinition map; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <SpawnChecks>b__0(SpawnPoint p)
	{
		UnityEngine_SceneManagement_Scene_o UVar1;
		UnityEngine_SceneManagement_Scene_o UVar2;
		UnityEngine_GameObject_o *pUVar3;

		if ((p != null) && (pUVar3 = UnityEngine_Component.get_gameObject(p), pUVar3 != null)) {
			UVar1 = UnityEngine_GameObject.get_scene(pUVar3);
			if ((this.map != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.map), pUVar3 != null)) {
				UVar2 = UnityEngine_GameObject.get_scene(pUVar3);
				return UVar1.m_Handle == UVar2.m_Handle;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 1561
{
	// Fields
	public MapDefinition map; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <GunSpotChecks>b__0(LootSpawnPoint s)
	{
		UnityEngine_SceneManagement_Scene_o UVar1;
		UnityEngine_SceneManagement_Scene_o UVar2;
		UnityEngine_GameObject_o *pUVar3;

		if ((s != null) && (pUVar3 = UnityEngine_Component.get_gameObject(s), pUVar3 != null)) {
			UVar1 = UnityEngine_GameObject.get_scene(pUVar3);
			if ((this.map != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.map), pUVar3 != null)) {
				UVar2 = UnityEngine_GameObject.get_scene(pUVar3);
				return UVar1.m_Handle == UVar2.m_Handle;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass25_1 // TypeDefIndex: 1562
{
	// Fields
	public NetworkedGrabbable it; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <GunSpotChecks>b__8(RaycastHit h)
	{
		bool bVar1;
		UnityEngine_Collider_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;

		__this_00 = UnityEngine_RaycastHit.get_collider(h);
		if (__this_00 != null) {
			__this_01 = UnityEngine_Component.get_transform(__this_00);
			if ((this.it != null) && (parent = UnityEngine_Component.get_transform(this.it), __this_01 != null)) {
				bVar1 = UnityEngine_Transform.IsChildOf(__this_01,parent);
				return (bool)(~bVar1 & 1);
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass29_0 // TypeDefIndex: 1563
{
	// Fields
	public Transform catwalkGroup; // 0x10
	public MapDefinition map; // 0x18
	public List<string> power; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <LayoutRuleChecks>g__Ramp|0(Transform t)
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_Transform_o *pUVar3;

		bVar1 = UnityEngine_Component.CompareTag(t,"CatwalkRamp");
		if (bVar1) {
			pUVar3 = this.catwalkGroup;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar3 = this.catwalkGroup;
				if (pcRam0000000005e1b2f8 == (code *)0x0) {
					pcRam0000000005e1b2f8 = (code *)func_0x026009d0(&UNK_011661c1 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				uVar2 = (*pcRam0000000005e1b2f8)(t,pUVar3);
				return (bool)uVar2;
			}
		}
		return false;
	}

	internal bool <LayoutRuleChecks>b__1(Transform t)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *method_00;

		if (((t != null) && (pSVar2 = UnityEngine_Object.get_name(t), pSVar2 != null)) && (pSVar2 = System_String.ToLowerInvariant(pSVar2), pSVar2 != null)) {
			bVar1 = System_String.Contains(pSVar2,"stair");
			if (((bVar1) || (bVar1 = System_String.Contains(pSVar2,"ladder"), bVar1)) || (bVar1 = System_String.Contains(pSVar2,"step"), bVar1)) {
				bVar1 = true;
			}
			else {
				method_00 = 0x0;
				bVar1 = System_String.Contains(pSVar2,"ramp");
				if (bVar1) {
					bVar1 = Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0.<LayoutRuleChecks>g__Ramp_0(this,t,method_00);
					bVar1 = !bVar1;
				}
				else {
					bVar1 = false;
				}
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <LayoutRuleChecks>b__3(Transform t)
	{
		bool bVar1;
		MethodInfo *method_00;

		if (t != null) {
			method_00 = 0x0;
			bVar1 = UnityEngine_Component.CompareTag(t,"CatwalkRamp");
			if (bVar1) {
				bVar1 = Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0.<LayoutRuleChecks>g__Ramp_0(this,t,method_00);
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <LayoutRuleChecks>b__4(Transform t)
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_Transform_o *pUVar3;

		bVar1 = UnityEngine_Component.CompareTag(t,"CatwalkRamp");
		if (bVar1) {
			pUVar3 = this.catwalkGroup;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				pUVar3 = this.catwalkGroup;
				if (pcRam0000000005e1b2f8 == (code *)0x0) {
					pcRam0000000005e1b2f8 = (code *)func_0x026009d0(&UNK_011661c1 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				uVar2 = (*pcRam0000000005e1b2f8)(t,pUVar3);
				return (bool)uVar2;
			}
		}
		return false;
	}

	internal bool <LayoutRuleChecks>b__8(string w)
	{
		int iVar1;
		Il2CppObject *__this_00;
		System_Func_object__bool__o *__this_01;
		System_Collections_Generic_List_string__o *source;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_2_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = w;
			func_0x026009b8(__this_00 + 1,w);
			source = this.power;
			__this_01 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_2_<LayoutRuleChecks>b__10__,null);
			iVar1 = System_Linq_Enumerable.Count<object>(source, __this_01, Method_System_Linq_Enumerable_Count<string>__);
			return iVar1 == 1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass29_1 // TypeDefIndex: 1564
{
	// Fields
	public Collider col; // 0x10
	public Bounds near; // 0x18
	public float top; // 0x30
	public WinterMapSelfTest.<>c__DisplayClass29_0 CS$<>8__locals1; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <LayoutRuleChecks>b__9(Collider o)
	{
		bool bVar1;
		Wardraft_Maps_MapDefinition_o *pWVar2;
		UnityEngine_Object_o *y;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Bounds_o UStack_48;

		y = this.col;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(o,y);
		if (bVar1) {
			if (o == null) {
		LAB_02b88f58:
				ThrowNullReferenceException();
			}
			UnityEngine_Collider.get_bounds(&UStack_48,o);
			fVar3 = (this._near_).m_Center.x;
			fVar4 = (this._near_).m_Extents.x;
			if (UStack_48.m_Center.x - UStack_48.m_Extents.x <= fVar3 + fVar4) {
				fVar5 = (this._near_).m_Center.y;
				fVar6 = (this._near_).m_Extents.y;
				if (UStack_48.m_Center.y + UStack_48.m_Extents.y < fVar5 - fVar6) {
					return false;
				}
				if (UStack_48.m_Center.x + UStack_48.m_Extents.x < fVar3 - fVar4) {
					return false;
				}
				if (fVar5 + fVar6 < UStack_48.m_Center.y - UStack_48.m_Extents.y) {
					return false;
				}
				fVar3 = (this._near_).m_Center.z;
				fVar4 = (this._near_).m_Extents.z;
				if (fVar3 + fVar4 < UStack_48.m_Center.z - UStack_48.m_Extents.z) {
					return false;
				}
				if (UStack_48.m_Center.z + UStack_48.m_Extents.z < fVar3 - fVar4) {
					return false;
				}
				UnityEngine_Collider.get_bounds(&UStack_48,o);
				if ((this.CS___8__locals1 == null) || (pWVar2 = this.CS___8__locals1.map, pWVar2 == null)) goto LAB_02b88f58;
				if ((UStack_48.m_Center.y - UStack_48.m_Extents.y) - (pWVar2.area).groundY < 0.4) {
					UnityEngine_Collider.get_bounds(&UStack_48,o);
					return this.top + -1.2 < UStack_48.m_Center.y + UStack_48.m_Extents.y;
				}
			}
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass29_2 // TypeDefIndex: 1565
{
	// Fields
	public string w; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <LayoutRuleChecks>b__10(string n)
	{
		byte extraout_var;

		if (n != null) {
			FUN_049b5e44(n,this.w,0,n._stringLength,4);
			return (bool)((byte)~extraout_var >> 7);
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass30_0 // TypeDefIndex: 1566
{
	// Fields
	public MapBuildingInfo[] infos; // 0x10
	public Transform root; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <V3Checks>b__3(MapBuildingInfo tw)
	{
		MethodInfo *pMVar1;
		byte bVar2;
		Il2CppObject *__this_00;
		System_Func_MapBuildingInfo__bool__o **ppSVar3;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar4;
		System_Func_object__bool__o *__this_01;
		undefined8 *puVar5;
		long *plVar6;
		undefined8 uVar7;
		System_String_o **ppSVar8;
		long lVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Maps_MapBuildingInfo_array *source;
		System_Func_MapBuildingInfo__bool__o *__this_02;
		Wardraft_Dev_WinterMapSelfTest___c_o *object;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_1_TypeInfo);
		System_Object.ctor(__this_00);
		__this_00[1].klass = tw;
		func_0x026009b8(__this_00 + 1,tw);
		source = this.infos;
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_9;
		if (__this_02 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_02 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_02,object, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_9__, 0x0);
			ppSVar3 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_9;
			*ppSVar3 = __this_02;
			func_0x026009b8(ppSVar3,__this_02);
		}
		pSVar4 = System_Linq_Enumerable.Where<object>(source, __this_02, Method_System_Linq_Enumerable_Where<MapBuildingInfo>__);
		__this_01 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
		System_Func<object,_bool>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_1_<V3Checks>b__10__,null);
		pMVar1 = Method_System_Linq_Enumerable_All<MapBuildingInfo>__;
		if (*(long *)(Method_System_Linq_Enumerable_All<MapBuildingInfo>__ + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(pMVar1 + 0x38) == 0) {
				func_0x025e3510(pMVar1);
			}
		}
		if (pSVar4 == null) {
			ppSVar8 = &"source";
		}
		else {
			if (__this_01 != null) {
				lVar9 = **(long **)(pMVar1 + 0x38);
				if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
					lVar9 = func_0x025e34b4(lVar9);
				}
				lVar10 = *(long *)pSVar4;
				uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar11 != 0) {
					piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					do {
						if (*(long *)(piVar12 + -2) == lVar9) {
							puVar5 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
							goto LAB_0314f090;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(pSVar4,lVar9,0);
		LAB_0314f090:
				plVar6 = (long *)(*(code *)*puVar5)(pSVar4,puVar5[1]);
				do {
					lVar9 = *plVar6;
					uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar12 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar5 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_0314f0f8;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					puVar5 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0314f0f8:
					bVar2 = (*(code *)*puVar5)(plVar6,puVar5[1]);
					if ((bVar2 & 1) == 0) break;
					lVar9 = *(long *)(*(long *)(pMVar1 + 0x38) + 0x18);
					if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
						lVar9 = func_0x025e34b4(lVar9);
					}
					lVar10 = *plVar6;
					uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
						do {
							if (*(long *)(piVar12 + -2) == lVar9) {
								puVar5 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_0314f170;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					puVar5 = (undefined8 *)func_0x025e35b8(plVar6,lVar9,0);
		LAB_0314f170:
					uVar7 = (*(code *)*puVar5)(plVar6,puVar5[1]);
					uVar11 = (**(code **)(__this_01 + 0x18)) (*(undefined8 *)(__this_01 + 0x40),uVar7, *(undefined8 *)(__this_01 + 0x28));
				} while ((uVar11 & 1) != 0);
				if (plVar6 != (long *)0x0) {
					lVar9 = *plVar6;
					uVar11 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
								puVar5 = (undefined8 *)(lVar9 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_0314f1f4;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					puVar5 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_0314f1f4:
					(*(code *)*puVar5)(plVar6,puVar5[1]);
				}
				return (bool)((bVar2 ^ 1) & 1);
			}
			ppSVar8 = &"predicate";
		}
		uVar7 = func_0x02600a20(ppSVar8);
		uVar7 = FUN_04e41aec(uVar7,0);
		FUN_02600b5c(uVar7,pMVar1);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass30_1 // TypeDefIndex: 1567
{
	// Fields
	public MapBuildingInfo tw; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <V3Checks>b__10(MapBuildingInfo o)
	{
		if ((o != null) && (this.tw != null)) {
			return o.topHeight < this.tw.topHeight + -2.0;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass30_2 // TypeDefIndex: 1568
{
	// Fields
	public Rect rect; // 0x10
	public WinterMapSelfTest.<>c__DisplayClass30_0 CS$<>8__locals1; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <V3Checks>b__12(Collider c)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Bounds_o UStack_48;

		if (c != null) {
			UnityEngine_Collider.get_bounds(&UStack_48,c);
			if ((this.CS___8__locals1 != null) && (pUVar1 = this.CS___8__locals1.root, pUVar1 != null)) {
				UVar3 = UnityEngine_Transform.get_position(pUVar1);
				UnityEngine_Collider.get_bounds(&UStack_48,c);
				if ((this.CS___8__locals1 != null) && (pUVar1 = this.CS___8__locals1.root, pUVar1 != null)) {
					UVar4 = UnityEngine_Transform.get_position(pUVar1);
					fVar2 = (this.rect).m_XMin;
					UStack_48.m_Center.x = UStack_48.m_Center.x - UVar3.x;
					if ((fVar2 <= UStack_48.m_Center.x) && (UStack_48.m_Center.x < fVar2 + (this.rect).m_Width)) {
						fVar2 = (this.rect).m_YMin;
						UStack_48.m_Center.z = UStack_48.m_Center.z - UVar4.z;
						if ((fVar2 <= UStack_48.m_Center.z) && (UStack_48.m_Center.z < fVar2 + (this.rect).m_Height)) {
							UnityEngine_Collider.get_bounds(&UStack_48,c);
							if ((this.CS___8__locals1 != null) && (pUVar1 = this.CS___8__locals1.root, pUVar1 != null)) {
								UVar3 = UnityEngine_Transform.get_position(pUVar1);
								return (UStack_48.m_Center.y - UStack_48.m_Extents.y) - UVar3.y < 3.2;
							}
							goto LAB_02b8929c;
						}
					}
					return false;
				}
			}
		}
		LAB_02b8929c:
		ThrowNullReferenceException();
	}

	internal bool <V3Checks>b__13(LightMarker m)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;

		if (m != null) {
			if (m.kind != 0) {
				return false;
			}
			pUVar1 = UnityEngine_Component.get_transform(m);
			if (pUVar1 != null) {
				UVar4 = UnityEngine_Transform.get_position(pUVar1);
				if ((this.CS___8__locals1 != null) && (pUVar1 = this.CS___8__locals1.root, pUVar1 != null)) {
					UVar5 = UnityEngine_Transform.get_position(pUVar1);
					pUVar1 = UnityEngine_Component.get_transform(m);
					if (pUVar1 != null) {
						UVar6 = UnityEngine_Transform.get_position(pUVar1);
						if ((this.CS___8__locals1 != null) && (pUVar1 = this.CS___8__locals1.root, pUVar1 != null)) {
							UVar7 = UnityEngine_Transform.get_position(pUVar1);
							fVar3 = (this.rect).m_XMin;
							fVar2 = UVar4.x - UVar5.x;
							if (fVar2 < fVar3) {
								return false;
							}
							if (fVar3 + (this.rect).m_Width <= fVar2) {
								return false;
							}
							fVar3 = (this.rect).m_YMin;
							fVar2 = UVar6.z - UVar7.z;
							if (fVar2 < fVar3) {
								return false;
							}
							return fVar2 < fVar3 + (this.rect).m_Height;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass31_0 // TypeDefIndex: 1569
{
	// Fields
	public MapDefinition map; // 0x10
	public Func<LootSpawnPoint, bool> <>9__12; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <V4Checks>b__12(LootSpawnPoint s)
	{
		UnityEngine_SceneManagement_Scene_o UVar1;
		UnityEngine_SceneManagement_Scene_o UVar2;
		UnityEngine_GameObject_o *pUVar3;

		if ((s != null) && (pUVar3 = UnityEngine_Component.get_gameObject(s), pUVar3 != null)) {
			UVar1 = UnityEngine_GameObject.get_scene(pUVar3);
			if ((this.map != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.map), pUVar3 != null)) {
				UVar2 = UnityEngine_GameObject.get_scene(pUVar3);
				return UVar1.m_Handle == UVar2.m_Handle;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass31_1 // TypeDefIndex: 1570
{
	// Fields
	public Transform top; // 0x10
	public Vector3 start; // 0x18
	public Vector3 along; // 0x24

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <V4Checks>b__8(Transform t)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;

		if (t != null) {
			UVar4 = UnityEngine_Transform.get_position(t);
			if (this.top != null) {
				UVar5 = UnityEngine_Transform.get_position(this.top);
				fVar1 = UVar4.x - UVar5.x;
				fVar2 = UVar4.y - UVar5.y;
				fVar3 = UVar4.z - UVar5.z;
				return fVar3 * fVar3 + fVar1 * fVar1 + fVar2 * fVar2;
			}
		}
		ThrowNullReferenceException();
	}

	internal float <V4Checks>b__10(Transform t)
	{
		UnityEngine_Vector3_o UVar1;

		if (t != null) {
			UVar1 = UnityEngine_Transform.get_position(t);
			return (UVar1.z - (this.start).z) * (this.along).z + (UVar1.x - (this.start).x) * (this.along).x + (UVar1.y - (this.start).y) * (this.along).y;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass31_2 // TypeDefIndex: 1571
{
	// Fields
	public Bounds floor; // 0x10
	public Vector3[] eyes; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Vector3 <V4Checks>b__13(Vector3 d)
	{
		float fVar1;
		UnityEngine_Vector3_o UVar2;

		fVar1 = (this.floor).m_Extents.x + -0.6;
		UVar2.x = (this.floor).m_Center.x + d.x * fVar1;
		UVar2.y = d.y * fVar1 + (this.floor).m_Center.y + (this.floor).m_Extents.y + 1.4;
		UVar2.z = (this.floor).m_Center.z + d.z * fVar1;
		return UVar2;
	}

	internal bool <V4Checks>b__14(Vector3 o)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		byte bVar3;
		Il2CppObject *__this_00;
		System_Func_Vector3__bool__o *__this_01;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		System_String_o **ppSVar7;
		undefined8 uVar8;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar9;
		Il2CppClass *pIVar10;
		long lVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		UnityEngine_Vector3_array *pUVar15;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_3_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(float *)&__this_00[1].klass = o.x;
		*(float *)((long)&__this_00[1].klass + 4) = o.y;
		*(float *)&__this_00[1].monitor = o.z;
		pUVar15 = this.eyes;
		__this_01 = func_0x02600c80(System_Func<Vector3,_bool>_TypeInfo);
		System_Func<Vector3,_bool>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_3_<V4Checks>b__15__,null);
		pMVar2 = Method_System_Linq_Enumerable_Any<Vector3>__;
		if (*(long *)(Method_System_Linq_Enumerable_Any<Vector3>__ + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(pMVar2 + 0x38) == 0) {
				func_0x025e3510(pMVar2);
			}
		}
		if (pUVar15 == null) {
			ppSVar7 = &"source";
		}
		else {
			if (__this_01 != null) {
				pIVar9 = **(undefined8 **)(pMVar2 + 0x38);
				if (((pIVar9._2).field_0x6d & 1) == 0) {
					pIVar9 = func_0x025e34b4(pIVar9);
				}
				pIVar10 = (pUVar15.obj).klass;
				uVar1._0_1_ = (pIVar10._2).rank;
				uVar1._1_1_ = (pIVar10._2).minimumAlignment;
				uVar13 = (ulong)uVar1;
				if (uVar13 != 0) {
					piVar14 = &((pIVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == pIVar9) {
							pVVar4 = pIVar10.vtable + *piVar14;
							goto LAB_03151c60;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar4 = (VirtualInvokeData *)func_0x025e35b8(pUVar15,pIVar9,0);
		LAB_03151c60:
				plVar5 = (long *)(*pVVar4.methodPtr)(pUVar15,pVVar4.method);
				do {
					lVar11 = *plVar5;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar6 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_03151cc8;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_03151cc8:
					bVar3 = (*(code *)*puVar6)(plVar5,puVar6[1]);
					if ((bVar3 & 1) == 0) {
						bVar3 = 0;
						break;
					}
					lVar11 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x18);
					if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
						lVar11 = func_0x025e34b4(lVar11);
					}
					lVar12 = *plVar5;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(long *)(piVar14 + -2) == lVar11) {
								puVar6 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_03151d40;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,lVar11,0);
		LAB_03151d40:
					(*(code *)*puVar6)(plVar5,puVar6[1]);
					uVar13 = (*(code *)__this_01.invoke_impl)(__this_01.method_code,__this_01.method);
				} while ((uVar13 & 1) == 0);
				if (plVar5 != (long *)0x0) {
					lVar11 = *plVar5;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
								puVar6 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_03151dcc;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_03151dcc:
					(*(code *)*puVar6)(plVar5,puVar6[1]);
				}
				return (bool)(bVar3 & 1);
			}
			ppSVar7 = &"predicate";
		}
		uVar8 = func_0x02600a20(ppSVar7);
		uVar8 = FUN_04e41aec(uVar8,0);
		FUN_02600b5c(uVar8,pMVar2);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass31_3 // TypeDefIndex: 1572
{
	// Fields
	public Vector3 o; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <V4Checks>b__15(Vector3 eye)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		bool bVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_RaycastHit_o UStack_80;

		UStack_80.m_UV.y = 0.0;
		UStack_80.m_Collider = 0;
		UStack_80.m_UV.x = 0.0;
		UStack_80.m_Point.z = 0.0;
		UStack_80.m_Normal.x = 0.0;
		UStack_80.m_Point.x = 0.0;
		UStack_80.m_Point.y = 0.0;
		UStack_80.m_FaceID = 0;
		UStack_80.m_Distance = 0.0;
		UStack_80.m_Normal.y = 0.0;
		UStack_80.m_Normal.z = 0.0;
		UVar6 = this.o;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		bVar2 = true;
		bVar1 = UnityEngine_Physics.Linecast(UVar6,eye,&UStack_80,1,1);
		if (bVar1) {
			UVar6 = UnityEngine_RaycastHit.get_point(&UStack_80);
			fVar3 = UVar6.x - eye.x;
			fVar4 = UVar6.y - eye.y;
			fVar5 = UVar6.z - eye.z;
			bVar2 = fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4 < 0.36;
		}
		return bVar2;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass32_0 // TypeDefIndex: 1573
{
	// Fields
	public MapBuildingInfo bw; // 0x10
	public List<MapBuildingInfo> towers; // 0x18
	public MapDefinition map; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <V5Checks>b__4(MapBuildingInfo t)
	{
		Wardraft_Maps_MapBuildingInfo_o *i;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector2_o UVar5;
		UnityEngine_Vector2_o UVar6;
		UnityEngine_Vector2_o UVar7;
		UnityEngine_Vector2_o UVar8;

		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar5 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(t);
		UVar6 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(this.bw);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (this.towers != null) {
			i =  System_Collections_Generic_List<object>.get_Item(this.towers,0,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			UVar7 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(i);
			UVar8 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(this.bw);
			fVar4 = UVar5.x - UVar6.x;
			fVar3 = UVar5.y - UVar6.y;
			fVar2 = UVar7.x - UVar8.x;
			fVar1 = UVar7.y - UVar8.y;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return SQRT(fVar2 * fVar2 + fVar1 * fVar1) <= SQRT(fVar4 * fVar4 + fVar3 * fVar3);
		}
		ThrowNullReferenceException();
	}

	internal bool <V5Checks>b__6(Transform t)
	{
		bool bVar1;
		System_String_o *__this_00;
		UnityEngine_Object_o *x;
		Wardraft_Maps_MapDefinition_o *pWVar2;
		float fVar3;
		UnityEngine_Vector3_o p;

		if ((t == null) || (__this_00 = UnityEngine_Object.get_name(t), __this_00 == null)) {
		LAB_02b899a4:
			ThrowNullReferenceException();
		}
		bVar1 = System_String.StartsWith(__this_00,"Rock");
		if (bVar1) {
			x =  UnityEngine_Component.GetComponent<object>(t, Method_UnityEngine_Component_GetComponent<Renderer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				pWVar2 = this.map;
				if (pWVar2 != null) {
					p = UnityEngine_Transform.get_position(t);
					fVar3 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar2.area,p);
					return -1.0 <= fVar3;
				}
				goto LAB_02b899a4;
			}
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass35_0 // TypeDefIndex: 1574
{
	// Fields
	public Transform net; // 0x10
	public Transform root; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <NetworkChecks>g__InNet|0(Collider c)
	{
		undefined1 uVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;

		if ((c != null) && (pUVar2 = UnityEngine_Component.get_transform(c), pUVar2 != null)) {
			pUVar3 = this.net;
			if (pcRam0000000005e1b2f8 == (code *)0x0) {
				pcRam0000000005e1b2f8 = (code *)func_0x026009d0(&UNK_011661c1 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			uVar1 = (*pcRam0000000005e1b2f8)(pUVar2,pUVar3);
			return (bool)uVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <NetworkChecks>b__7(Collider c)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Bounds_o UStack_38;

		if (c != null) {
			UnityEngine_Collider.get_bounds(&UStack_38,c);
			if (this.root != null) {
				UVar1 = UnityEngine_Transform.get_position(this.root);
				return UStack_38.m_Center.x - UVar1.x < 0.0;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass35_1 // TypeDefIndex: 1575
{
	// Fields
	public Collider[] dc; // 0x10
	public Func<RaycastHit, bool> <>9__9; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <NetworkChecks>b__8(Collider p)
	{
		UnityEngine_Vector3_o direction;
		bool bVar1;
		UnityEngine_RaycastHit_array *source;
		System_Func_RaycastHit__bool__o *__this_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Bounds_o UStack_88;

		if (p != null) {
			UnityEngine_Collider.get_bounds(&UStack_88,p);
			UnityEngine_Collider.get_bounds(&UStack_88,p);
			UnityEngine_Collider.get_bounds(&UStack_88,p);
			direction = UnityEngine_Vector3.upVector;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			origin.y = UStack_88.m_Center.y + UStack_88.m_Extents.y + -0.12;
			origin.x = UStack_88.m_Center.x;
			origin.z = UStack_88.m_Center.z;
			source = UnityEngine_Physics.RaycastAll(origin,direction,0.19,-1,1);
			__this_00 = this.__9__9;
			if (__this_00 == null) {
				__this_00 =  func_0x02600c80(System_Func<RaycastHit,_bool>_TypeInfo);
				System_Func<RaycastHit,_bool>.ctor(__this_00,this, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_1_<NetworkChecks>b__9__, 0x0);
				this.__9__9 = __this_00;
				func_0x026009b8(&this.__9__9,__this_00);
			}
			bVar1 = System_Linq_Enumerable.Any<RaycastHit>(source, __this_00, Method_System_Linq_Enumerable_Any<RaycastHit>__);
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	internal bool <NetworkChecks>b__9(RaycastHit h)
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		undefined1 uVar3;
		byte bVar4;
		UnityEngine_Collider_o *pUVar5;
		long *plVar6;
		undefined8 *puVar7;
		VirtualInvokeData *pVVar8;
		long *plVar9;
		undefined8 uVar10;
		Il2CppClass *pIVar11;
		long lVar12;
		long lVar13;
		Il2CppClass *pIVar14;
		long lVar15;
		ulong uVar16;
		int *piVar17;
		UnityEngine_Collider_array *pUVar18;

		pUVar18 = this.dc;
		pUVar5 = UnityEngine_RaycastHit.get_collider(h);
		pMVar2 = Method_System_Linq_Enumerable_Contains<Collider>__;
		lVar12 = *(long *)(Method_System_Linq_Enumerable_Contains<Collider>__ + 0x38);
		if (lVar12 == 0) {
			func_0x025e3510(Method_System_Linq_Enumerable_Contains<Collider>__);
			lVar12 = *(long *)(pMVar2 + 0x38);
		}
		lVar12 = *(long *)(lVar12 + 8);
		if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
			lVar12 = func_0x025e34b4(lVar12);
		}
		plVar6 = (long *)func_0x02600b70(pUVar18,lVar12);
		if (plVar6 != (long *)0x0) {
			lVar12 = *(long *)(*(long *)(pMVar2 + 0x38) + 8);
			if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
				lVar12 = func_0x025e34b4(lVar12);
			}
			lVar13 = *plVar6;
			uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(long *)(piVar17 + -2) == lVar12) {
						puVar7 = (undefined8 *)(lVar13 + (long)(*piVar17 + 4) * 0x10 + 0x138);
						goto LAB_03162a84;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar6,lVar12,4);
		LAB_03162a84:
			uVar3 = (*(code *)*puVar7)(plVar6,pUVar5,puVar7[1]);
			return (bool)uVar3;
		}
		lVar12 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x20);
		if (*(long *)(lVar12 + 0x38) == 0) {
			func_0x02600a0c(&System_IDisposable_TypeInfo);
			func_0x02600a0c(&System_Collections_IEnumerator_TypeInfo);
			if (*(long *)(lVar12 + 0x38) == 0) {
				func_0x025e3510(lVar12);
			}
		}
		plVar6 = (long *)func_0x02d31dc0(*(undefined8 *)(*(long *)(lVar12 + 0x38) + 8));
		if (pUVar18 == null) {
			uVar10 = func_0x02600a20(&"source");
			uVar10 = FUN_04e41aec(uVar10,0);
			FUN_02600b5c(uVar10,lVar12);
		}
		pIVar11 = *(Il2CppClass **)(*(long *)(lVar12 + 0x38) + 0x20);
		if (((pIVar11._2).field_0x6d & 1) == 0) {
			pIVar11 = func_0x025e34b4(pIVar11);
		}
		pIVar14 = (pUVar18.obj).klass;
		uVar1._0_1_ = (pIVar14._2).rank;
		uVar1._1_1_ = (pIVar14._2).minimumAlignment;
		uVar16 = (ulong)uVar1;
		if (uVar16 != 0) {
			piVar17 = &((pIVar14._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == pIVar11) {
					pVVar8 = pIVar14.vtable + *piVar17;
					goto LAB_0316358c;
				}
				uVar16 = uVar16 - 1;
				piVar17 = piVar17 + 4;
			} while (uVar16 != 0);
		}
		pVVar8 = (VirtualInvokeData *)func_0x025e35b8(pUVar18,pIVar11,0);
		LAB_0316358c:
		plVar9 = (long *)(*pVVar8.methodPtr)(pUVar18,pVVar8.method);
		do {
			lVar13 = *plVar9;
			uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar17 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar7 = (undefined8 *)(lVar13 + (long)*piVar17 * 0x10 + 0x138);
						goto LAB_031635f4;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar9,System_Collections_IEnumerator_TypeInfo,0);
		LAB_031635f4:
			bVar4 = (*(code *)*puVar7)(plVar9,puVar7[1]);
			if ((bVar4 & 1) == 0) {
				bVar4 = 0;
				break;
			}
			lVar13 = *(long *)(*(long *)(lVar12 + 0x38) + 0x30);
			if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
				lVar13 = func_0x025e34b4(lVar13);
			}
			lVar15 = *plVar9;
			uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
				do {
					if (*(long *)(piVar17 + -2) == lVar13) {
						puVar7 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
						goto LAB_0316366c;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar9,lVar13,0);
		LAB_0316366c:
			uVar10 = (*(code *)*puVar7)(plVar9,puVar7[1]);
			lVar13 = **(long **)(lVar12 + 0x38);
			if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
				lVar13 = func_0x025e34b4(lVar13);
			}
			lVar15 = *plVar6;
			uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
				do {
					if (*(long *)(piVar17 + -2) == lVar13) {
						puVar7 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
						goto LAB_031636e4;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar6,lVar13,0);
		LAB_031636e4:
			uVar16 = (*(code *)*puVar7)(plVar6,uVar10,pUVar5,puVar7[1]);
		} while ((uVar16 & 1) == 0);
		if (plVar9 != (long *)0x0) {
			lVar12 = *plVar9;
			uVar16 = (ulong)*(ushort *)(lVar12 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar17 + -2) == System_IDisposable_TypeInfo) {
						puVar7 = (undefined8 *)(lVar12 + (long)*piVar17 * 0x10 + 0x138);
						goto LAB_03163768;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar9,System_IDisposable_TypeInfo,0);
		LAB_03163768:
			(*(code *)*puVar7)(plVar9,puVar7[1]);
		}
		return (bool)(bVar4 & 1);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass39_0 // TypeDefIndex: 1576
{
	// Fields
	public BoxCollider c; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <PlaytestFixChecks>b__19(Collider h)
	{
		byte bVar1;
		UnityEngine_BoxCollider_o *pUVar2;

		pUVar2 = this.c;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(h,pUVar2);
		return (bool)(~bVar1 & 1);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass40_0 // TypeDefIndex: 1577
{
	// Fields
	public List<Vector3> e2; // 0x10
	public float score; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <FarthestChecks>b__0(SpawnPoint p)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		UnityEngine_Vector3_o spawn;

		if ((p != null) && (__this_00 = UnityEngine_Component.get_transform(p), __this_00 != null)) {
			spawn = UnityEngine_Transform.get_position(__this_00);
			fVar1 = Wardraft_Maps_SpawnPicker.ClosestEnemy(spawn,this.e2);
			return fVar1 <= this.score + 0.01;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass40_1 // TypeDefIndex: 1578
{
	// Fields
	public SpawnPoint enemy; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal float <FarthestChecks>b__1(SpawnPoint p)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		if ((p != null) && (pUVar1 = UnityEngine_Component.get_transform(p), pUVar1 != null)) {
			UVar5 = UnityEngine_Transform.get_position(pUVar1);
			if ((this.enemy != null) && (pUVar1 = UnityEngine_Component.get_transform(this.enemy), pUVar1 != null)) {
				UVar6 = UnityEngine_Transform.get_position(pUVar1);
				fVar4 = UVar5.x - UVar6.x;
				fVar3 = UVar5.y - UVar6.y;
				fVar2 = UVar5.z - UVar6.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return SQRT(fVar2 * fVar2 + fVar4 * fVar4 + fVar3 * fVar3);
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass41_0 // TypeDefIndex: 1579
{
	// Fields
	public MapDefinition map; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <DoubleSpawnAndDespawn>b__0(LootSpawnPoint s)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		System_String_o *__this_00;
		UnityEngine_Vector3_o UVar3;

		if (s != null) {
			if (s.tier != 0) {
				return false;
			}
			pUVar2 = UnityEngine_Component.get_transform(s);
			if (pUVar2 != null) {
				pUVar2 = UnityEngine_Transform.get_parent(pUVar2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (!bVar1) {
					return false;
				}
				__this_00 = UnityEngine_Object.get_name(s);
				if (__this_00 != null) {
					bVar1 = System_String.Contains(__this_00,"Glock");
					if (!bVar1) {
						return false;
					}
					pUVar2 = UnityEngine_Component.get_transform(s);
					if (pUVar2 != null) {
						UVar3 = UnityEngine_Transform.get_position(pUVar2);
						if (this.map != null) {
							return UVar3.y - (this.map.area).groundY < 1.6;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<>c__DisplayClass45_0 // TypeDefIndex: 1580
{
	// Fields
	public Vector3 h; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <EscapeChecks>b__0(SpawnPoint p)
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o d;

		if ((p != null) && (__this_00 = UnityEngine_Component.get_transform(p), __this_00 != null)) {
			UVar4 = UnityEngine_Transform.get_position(__this_00);
			fVar1 = (this.h).x;
			fVar2 = (this.h).y;
			fVar3 = (this.h).z;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			d.z = UVar4.z - fVar3;
			d.y = UVar4.y - fVar2;
			d.x = UVar4.x - fVar1;
			fVar1 = Wardraft_Dev_WinterMapSelfTest.Flat(d);
			return fVar1 < 1.5;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<DoubleSpawnAndDespawn>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1581
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MapDefinition map; // 0x20
	public WinterMapSelfTest <>4__this; // 0x28
	private WinterMapSelfTest.<>c__DisplayClass41_0 <>8__1; // 0x30
	private ItemNetwork <net>5__2; // 0x38
	private LootSpawnPoint <spot>5__3; // 0x40
	private int <tag>5__4; // 0x48
	private NetworkedGrabbable <first>5__5; // 0x50
	private float <t0>5__6; // 0x58
	private float <moved>5__7; // 0x5C
	private float <respawnedAt>5__8; // 0x60
	private float <despawnedAt>5__9; // 0x64
	private NetworkedGrabbable <lone>5__10; // 0x68
	private float <ls>5__11; // 0x70
	private float <goneAt>5__12; // 0x74

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		long lVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		System_Collections_Generic_List_LootSpawnPoint__o *__this_00;
		System_Predicate_object__o *pSVar6;
		Wardraft_Interaction_Grabbable_o *__this_01;
		UnityEngine_Object_o *pUVar7;
		Wardraft_Combat_LootSpawnPoint_o *pWVar8;
		Il2CppObject *pIVar9;
		UnityEngine_Transform_o *pUVar10;
		Il2CppObject *arg2;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		MethodInfo *extraout_x1;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar13;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass41_0_o *pWVar14;
		Wardraft_Maps_MapDefinition_o *pWVar15;
		UnityEngine_Vector3_StaticFields *pUVar16;
		Wardraft_Dev_WinterMapSelfTest_o *__this_02;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass41_0_o **ppWVar17;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar18;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar19;
		Wardraft_Network_Items_ItemNetwork_o *pWVar20;
		Wardraft_Combat_LootSpawnPoint_o **ppWVar21;
		Wardraft_Network_Items_NetworkedGrabbable_o *y;
		Wardraft_Dev_WinterMapSelfTest___c_o *object;
		float fVar22;
		undefined8 uVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o from;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_f0;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		float fStack_a8;
		float fStack_a4;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined4 uStack_90;
		long lStack_88;

		lVar1 = tpidr_el0;
		lStack_88 = *(long *)(lVar1 + 0x28);
		if (4 < (uint)this.__1__state) {
		LAB_02b8b03c:
			bVar3 = false;
			goto code_r0x02b8b040;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar14 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass41_0_TypeInfo);
			System_Object.ctor(pWVar14);
			ppWVar17 = &this.__8__1;
			*ppWVar17 = pWVar14;
			func_0x026009b8(ppWVar17,pWVar14);
			if (*ppWVar17 == null) goto code_r0x02b8b078;
			(*ppWVar17).map = this.map;
			func_0x026009b8();
			this._net_5__2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Combat_LootSpawnPoint.Sorted();
			pWVar14 = *ppWVar17;
			pSVar6 =  func_0x02600c80(System_Predicate<LootSpawnPoint>_TypeInfo);
			System_Predicate<object>.ctor(pSVar6,pWVar14, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass41_0_<DoubleSpawnAndDespawn>b__0__,null);
			if (__this_00 == null) goto code_r0x02b8b078;
			iVar4 = FUN_03656090(__this_00,pSVar6, Method_System_Collections_Generic_List<LootSpawnPoint>_FindIndex__);
			if (iVar4 < 0) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 =  Wardraft_Dev_WinterMapSelfTest_<>c.__9__41_1;
				if (pSVar6 == null) {
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
					pSVar6 =  func_0x02600c80(System_Predicate<LootSpawnPoint>_TypeInfo);
					System_Predicate<object>.ctor(pSVar6,object, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<DoubleSpawnAndDespawn>b__41_1__, 0x0);
					pWVar13 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
					pWVar13.__9__41_1 = pSVar6;
					func_0x026009b8(&pWVar13.__9__41_1,pSVar6);
				}
				iVar4 = FUN_03656090(__this_00,pSVar6, Method_System_Collections_Generic_List<LootSpawnPoint>_FindIndex__);
			}
			pWVar8 =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar4,  Method_System_Collections_Generic_List<LootSpawnPoint>_get_Item__);
			ppWVar21 = &this._spot_5__3;
			*ppWVar21 = pWVar8;
			func_0x026009b8(ppWVar21,pWVar8);
			this._tag_5__4 = iVar4 + 1000;
			pWVar20 = this._net_5__2;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar19 = Wardraft_Dev_WinterMapSelfTest.FindTag(pWVar20,iVar4 + 1000);
			ppWVar18 = &this._first_5__5;
			*ppWVar18 = pWVar19;
			func_0x026009b8(ppWVar18);
			pWVar19 = *ppWVar18;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar19,null);
			if (*ppWVar21 == null) goto code_r0x02b8b078;
			pSVar12 = UnityEngine_Object.get_name(*ppWVar21);
			if (*ppWVar21 == null) goto code_r0x02b8b078;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,(*ppWVar21).respawnSeconds);
			pIVar11 = func_0x02600b74(float_TypeInfo,&uStack_c0);
			pSVar12 = System_String.Format("F. test spot {0} (respawn {1:F0} s) has its gun",pSVar12,pIVar11);
			if (__this_02 == null) goto code_r0x02b8b078;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_02,bVar3,pSVar12);
			bVar3 = UnityEngine_Object.op_Equality(*ppWVar18,null);
			if (bVar3) goto LAB_02b8b03c;
			if ((*ppWVar18 == null) || (__this_01 = (*ppWVar18)._Grabbable_k__BackingField, __this_01 == null)) goto code_r0x02b8b078;
			Wardraft_Interaction_Grabbable.set_HoldStill(__this_01,false);
			fVar22 = UnityEngine_Time.get_time();
			this._t0_5__6 = fVar22;
			goto code_r0x02b8a71c;
		case 1:
			this.__1__state = -1;
		code_r0x02b8a71c:
			fVar22 = UnityEngine_Time.get_time();
			pWVar8 = this._spot_5__3;
			if (pWVar8 == null) goto code_r0x02b8b078;
			if (fVar22 - this._t0_5__6 < pWVar8.respawnSeconds + 3.0) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar3 = true;
				this.__1__state = 1;
				goto code_r0x02b8b040;
			}
			pWVar20 = this._net_5__2;
			pUVar10 = UnityEngine_Component.get_transform(pWVar8);
			if (pUVar10 == null) goto code_r0x02b8b078;
			UVar26 = UnityEngine_Transform.get_position(pUVar10);
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_Dev_WinterMapSelfTest.CountNear(pWVar20,UVar26);
			pWVar19 = this._first_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar19,null);
			if (bVar3) {
				if (this._first_5__5 == null) goto code_r0x02b8b078;
				pUVar7 =  UnityEngine_Component.get_gameObject(this._first_5__5);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
				if (!bVar3) goto code_r0x02b8a88c;
				if (this._spot_5__3 == null) goto code_r0x02b8b078;
				pWVar20 = this._net_5__2;
				pUVar10 = UnityEngine_Component.get_transform(this._spot_5__3);
				if (pUVar10 == null) goto code_r0x02b8b078;
				UVar26 = UnityEngine_Transform.get_position(pUVar10);
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar5 = Wardraft_Dev_WinterMapSelfTest.CountNear(pWVar20,UVar26);
				bVar3 = iVar5 == 1;
			}
			else {
		code_r0x02b8a88c:
				bVar3 = false;
			}
			if (this._spot_5__3 == null) {
		code_r0x02b8b078:
				ThrowNullReferenceException();
			}
			uStack_c0 = CONCAT44(uStack_c0._4_4_,this._spot_5__3.respawnSeconds + 3.0);
			pIVar11 = func_0x02600b74(float_TypeInfo,&uStack_c0);
			uStack_a0 = CONCAT44(uStack_a0._4_4_,iVar4);
			pIVar9 = func_0x02600b74(int_TypeInfo,&uStack_a0);
			pSVar12 = System_String.Format("F. gun lying on its own spot for {0:F0} s: still 1 item there (no stacked respawn), not despawned ({1})",pIVar11,pIVar9);
			if (__this_02 == null) goto code_r0x02b8b078;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_02,bVar3,pSVar12);
			if ((this.__8__1 == null) || (pWVar15 = this.__8__1.map, pWVar15 == null)) goto code_r0x02b8b078;
			fVar25 = pWVar15.looseGunLifetime;
			fVar22 = UnityEngine_Time.get_time();
			fVar22 = (fVar25 + 2.0) - (fVar22 - this._t0_5__6);
			if (fVar22 <= 0.0) {
				fVar22 = 0.0;
			}
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,fVar22);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar4 = 2;
			break;
		case 2:
			this.__1__state = -1;
			pWVar19 = this._first_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar19,null);
			if (bVar3) {
				if (this._first_5__5 == null) goto code_r0x02b8b078;
				pUVar7 =  UnityEngine_Component.get_gameObject(this._first_5__5);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			}
			else {
				bVar3 = false;
			}
			fVar22 = UnityEngine_Time.get_time();
			uStack_c0 = CONCAT44(uStack_c0._4_4_,fVar22 - this._t0_5__6);
			pIVar11 = func_0x02600b74(float_TypeInfo,&uStack_c0);
			if ((this.__8__1 == null) || (pWVar15 = this.__8__1.map, pWVar15 == null)) goto code_r0x02b8b078;
			uStack_a0 = CONCAT44(uStack_a0._4_4_,pWVar15.looseGunLifetime);
			pIVar9 = func_0x02600b74(float_TypeInfo,&uStack_a0);
			pSVar12 = System_String.Format("F. a gun on its OWN spot never despawns (still there after {0:F0} s > {1:F0} s)",pIVar11,pIVar9);
			if (__this_02 == null) goto code_r0x02b8b078;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_02,bVar3,pSVar12);
			if ((this.__8__1 == null) || (this._spot_5__3 == null)) goto code_r0x02b8b078;
			pWVar15 = this.__8__1.map;
			pUVar10 = UnityEngine_Component.get_transform(this._spot_5__3);
			if (pUVar10 == null) goto code_r0x02b8b078;
			UVar26 = UnityEngine_Transform.get_position(pUVar10);
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar26 = Wardraft_Dev_WinterMapSelfTest.FindOpenGround(pWVar15,UVar26);
			if (this._first_5__5 == null) goto code_r0x02b8b078;
			pUVar7 =  UnityEngine_Component.GetComponent<object>(this._first_5__5, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			if ((this._first_5__5 == null) || (pUVar10 = UnityEngine_Component.get_transform(this._first_5__5), pUVar10 == null)) goto code_r0x02b8b078;
			UnityEngine_Transform.set_position(pUVar10,UVar26);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar3) {
				if (pUVar7 == null) goto code_r0x02b8b078;
				UnityEngine_Rigidbody.set_position(pUVar7,UVar26);
				UnityEngine_Rigidbody.set_velocity(pUVar7, UnityEngine_Vector3.zeroVector);
				UnityEngine_Rigidbody.set_angularVelocity(pUVar7, UnityEngine_Vector3.zeroVector);
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			fVar22 = UnityEngine_Time.get_time();
			this._moved_5__7 = fVar22;
			uVar23 = NEON_fmov(0xbf800000,4);
			this._respawnedAt_5__8 = (float)(int)uVar23;
			this._despawnedAt_5__9 = (float)(int)((ulong)uVar23 >> 0x20);
		code_r0x02b8abb4:
			fVar22 = UnityEngine_Time.get_time();
			if ((this.__8__1 == null) || (pWVar15 = this.__8__1.map, pWVar15 == null)) goto code_r0x02b8b078;
			if (pWVar15.looseGunLifetime + 4.0 <= fVar22 - this._moved_5__7) {
				fVar22 = this._respawnedAt_5__8;
				goto code_r0x02b8ac04;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 3;
			break;
		case 3:
			this.__1__state = -1;
			if (this._respawnedAt_5__8 < 0.0) {
				pWVar20 = this._net_5__2;
				iVar4 = this._tag_5__4;
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
				}
				pWVar19 = Wardraft_Dev_WinterMapSelfTest.FindTag(pWVar20,iVar4);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar19,null);
				if (bVar3) {
					y = this._first_5__5;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pWVar19,y);
					if (bVar3) {
						if ((pWVar19 == null) || (pWVar19._Grabbable_k__BackingField == null)) goto code_r0x02b8b078;
						if (pWVar19._Grabbable_k__BackingField.holdStill != false) {
							fVar22 = UnityEngine_Time.get_time();
							this._respawnedAt_5__8 = fVar22 - this._moved_5__7;
						}
					}
				}
			}
			if (this._despawnedAt_5__9 < 0.0) {
				pWVar19 = this._first_5__5;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar19,null);
				if (!bVar3) {
					if (this._first_5__5 == null) goto code_r0x02b8b078;
					pUVar7 =  UnityEngine_Component.get_gameObject(this._first_5__5);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
					if (!bVar3) goto code_r0x02b8a6f8;
				}
				fVar22 = UnityEngine_Time.get_time();
				this._despawnedAt_5__9 = fVar22 - this._moved_5__7;
			}
		code_r0x02b8a6f8:
			fVar22 = this._respawnedAt_5__8;
			if ((fVar22 < 0.0) || (this._despawnedAt_5__9 < 0.0)) goto code_r0x02b8abb4;
		code_r0x02b8ac04:
			if (this._spot_5__3 == null) goto code_r0x02b8b078;
			fVar25 = this._spot_5__3.respawnSeconds;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,fVar22);
			pIVar11 = func_0x02600b74(float_TypeInfo,&uStack_c0);
			if (this._spot_5__3 == null) goto code_r0x02b8b078;
			uStack_a0 = CONCAT44(uStack_a0._4_4_,this._spot_5__3.respawnSeconds);
			pIVar9 = func_0x02600b74(float_TypeInfo,&uStack_a0);
			if (this._spot_5__3 == null) goto code_r0x02b8b078;
			pWVar20 = this._net_5__2;
			pUVar10 = UnityEngine_Component.get_transform(this._spot_5__3);
			if (pUVar10 == null) goto code_r0x02b8b078;
			UVar26 = UnityEngine_Transform.get_position(pUVar10);
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_a4 = (float)Wardraft_Dev_WinterMapSelfTest.CountNear(pWVar20,UVar26);
			arg2 = func_0x02600b74(int_TypeInfo,&fStack_a4);
			pSVar12 = System_String.Format("F. spot clear -> new gun after {0:F1} s (timer from when it was taken; tier time {1:F0} s) = exactly one again ({2})",pIVar11,pIVar9,arg2);
			if (__this_02 == null) goto code_r0x02b8b078;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_02,fVar25 + -0.6 <= fVar22 && fVar22 <= fVar25 + 1.6,pSVar12);
			if ((this.__8__1 == null) || (pWVar15 = this.__8__1.map, pWVar15 == null)) goto code_r0x02b8b078;
			fVar22 = pWVar15.looseGunLifetime;
			fStack_a4 = this._despawnedAt_5__9;
			bVar2 = fVar22 + -0.6 <= fStack_a4;
			bVar3 = fStack_a4 <= fVar22 + 1.8;
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_a4);
			if ((this.__8__1 == null) || (pWVar15 = this.__8__1.map, pWVar15 == null)) goto code_r0x02b8b078;
			fStack_a8 = pWVar15.looseGunLifetime;
			pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			pSVar12 = System_String.Format("F. gun lying off its spot despawned after {0:F1} s (rule {1:F0} s)",pIVar11,pIVar9);
			Wardraft_Dev_WinterMapSelfTest.Check(__this_02,bVar2 && bVar3,pSVar12);
			if ((this.__8__1 == null) || (this._spot_5__3 == null)) goto code_r0x02b8b078;
			pWVar20 = this._net_5__2;
			pWVar15 = this.__8__1.map;
			pUVar10 = UnityEngine_Component.get_transform(this._spot_5__3);
			if (pUVar10 == null) goto code_r0x02b8b078;
			UVar26 = UnityEngine_Transform.get_position(pUVar10);
			pUVar16 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = (pUVar16.rightVector).x;
			fVar25 = (pUVar16.rightVector).y;
			fVar24 = (pUVar16.rightVector).z;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			from.y = UVar26.y + fVar25 * 4.0;
			from.x = UVar26.x + fVar22 * 4.0;
			from.z = UVar26.z + fVar24 * 4.0;
			UVar26 = Wardraft_Dev_WinterMapSelfTest.FindOpenGround(pWVar15,from);
			uStack_a0 = 0;
			uStack_98 = 0;
			uStack_90 = 0;
			uStack_b8 = 0;
			uStack_b0 = 0;
			uStack_c0 = 0;
			if (pWVar20 == null) goto code_r0x02b8b078;
			WStack_f0.insertMag = 0x0;
			WStack_f0.holdStill = false;
			WStack_f0._1_3_ = 0;
			WStack_f0.tag = 0;
			WStack_f0.grabWith = 0x0;
			WStack_f0.exactPose = false;
			WStack_f0._25_7_ = 0;
			WStack_f0.chambered = false;
			WStack_f0._17_3_ = 0;
			WStack_f0.rounds = -1;
			WStack_f0.reserve = 0;
			WStack_f0._44_4_ = 0;
			pWVar19 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar20,"TEC9",UVar26, UnityEngine_Quaternion.identityQuaternion, &WStack_f0);
			this._lone_5__10 = pWVar19;
			func_0x026009b8(&this._lone_5__10,pWVar19);
			if (this._net_5__2 == null) goto code_r0x02b8b078;
			Wardraft_Network_Items_ItemNetwork.FlushSpawns(this._net_5__2);
			fVar22 = UnityEngine_Time.get_time();
			this._ls_5__11 = fVar22;
			this._goneAt_5__12 = -1.0;
		code_r0x02b8af64:
			fVar22 = UnityEngine_Time.get_time();
			pWVar14 = this.__8__1;
			if ((pWVar14 == null) || (pWVar14.map == null)) goto code_r0x02b8b078;
			if (pWVar14.map.looseGunLifetime + 4.0 <= fVar22 - this._ls_5__11) {
				fVar22 = this._goneAt_5__12;
				goto code_r0x02b8afbc;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 4;
			break;
		case 4:
			this.__1__state = -1;
			pWVar19 = this._lone_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar19,null);
			if (!bVar3) {
				if (this._lone_5__10 == null) goto code_r0x02b8b078;
				pUVar7 =  UnityEngine_Component.get_gameObject(this._lone_5__10);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
				if (bVar3) goto code_r0x02b8a50c;
				goto code_r0x02b8af64;
			}
		code_r0x02b8a50c:
			fVar22 = UnityEngine_Time.get_time();
			pWVar14 = this.__8__1;
			fVar22 = fVar22 - this._ls_5__11;
			this._goneAt_5__12 = fVar22;
			if (pWVar14 == null) goto code_r0x02b8b078;
		code_r0x02b8afbc:
			if (pWVar14.map == null) goto code_r0x02b8b078;
			fVar25 = pWVar14.map.looseGunLifetime;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,fVar22);
			pIVar11 = func_0x02600b74(float_TypeInfo,&uStack_c0);
			pSVar12 = System_String.Format("F. a dropped gun (no spot) despawned after {0:F1} s",pIVar11);
			if (__this_02 == null) goto code_r0x02b8b078;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_02,fVar25 + -0.6 <= fVar22 && fVar22 <= fVar25 + 1.8,pSVar12);
			goto LAB_02b8b03c;
		}
		this.__1__state = iVar4;
		bVar3 = true;
		code_r0x02b8b040:
		if (*(long *)(lVar1 + 0x28) == lStack_88) {
			return bVar3;
		}
		FUN_05699c00();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterMapSelfTest_<DoubleSpawnAndDespawn>d__41_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<EnsureWinter>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1582
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public StringBuilder log; // 0x20
	private float <t0>5__2; // 0x28
	private float <t1>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		bool bVar2;
		Il2CppObject *arg0;
		System_String_o *value;
		MethodInfo *extraout_x1;
		Wardraft_Maps_StartMapSettings_StaticFields *pWVar3;
		Wardraft_Maps_MapDefinition_o *pWVar4;
		Wardraft_Network_FusionSession_o *__this_00;
		System_Text_StringBuilder_o *__this_01;
		float fVar5;
		float fStack_34;
		System_Nullable_Int32Enum__o SStack_28;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
			}
			else {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				pWVar4 = Wardraft_Maps_MapState._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
				if (bVar2) {
					pWVar4 = Wardraft_Maps_MapState._Current_k__BackingField;
					if (pWVar4 == null) goto LAB_02b8b464;
					bVar2 = System_String.op_Equality(pWVar4.mapName,"Winter");
					if (bVar2) {
						return false;
					}
				}
				SStack_28.hasValue = false;
				SStack_28._1_3_ = 0;
				SStack_28.value = 0;
				System_Nullable<Int32Enum>.ctor(&SStack_28,1,Method_System_Nullable<MapId>__ctor__);
				pWVar3 = Wardraft_Maps_StartMapSettings_TypeInfo.static_fields;
				(pWVar3.Override).hasValue = SStack_28.hasValue;
				*(undefined3 *)&(pWVar3.Override).field_0x1 = SStack_28._1_3_;
				(pWVar3.Override).value = SStack_28.value;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
				fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
				this._t0_5__2 = fVar5;
				if (__this_00 == null) {
		LAB_02b8b464:
					ThrowNullReferenceException();
				}
				Wardraft_Network_FusionSession.StartOffline(__this_00);
			}
			pWVar4 = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar4,null);
			if (((bVar2) || (Wardraft_Maps_MapState.Pending != false)) && (fVar5 = UnityEngine_Time.get_realtimeSinceStartup(), fVar5 - this._t0_5__2 < 30.0)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			__this_01 = this.log;
			if (__this_01 != null) {
				fStack_34 = UnityEngine_Time.get_realtimeSinceStartup();
				fStack_34 = fStack_34 - this._t0_5__2;
				arg0 = func_0x02600b74(float_TypeInfo,&fStack_34);
				value = System_String.Format("   Winter session start -> map active after {0:F1} s",arg0);
				System_Text_StringBuilder.AppendLine(__this_01,value);
			}
			fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
			this._t1_5__3 = fVar5;
		}
		fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
		if (3.0 <= fVar5 - this._t1_5__3) {
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		this.__1__state = 2;
		return true;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterMapSelfTest_<EnsureWinter>d__15_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<EscapeChecks>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1583
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MapDefinition map; // 0x20
	private WinterMapSelfTest.<>c__DisplayClass45_0 <>8__1; // 0x28
	public WinterMapSelfTest <>4__this; // 0x30
	private MapBoundsGuard <guard>5__2; // 0x38
	private Player <loco>5__3; // 0x40
	[TupleElementNames(new[] { "label", "head" })]
	private ValueTuple<string, Vector3>[] <>7__wrap3; // 0x48
	private int <>7__wrap4; // 0x50
	private string <label>5__6; // 0x58
	private int <before>5__7; // 0x60
	private float <t>5__8; // 0x64

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		int iVar2;
		bool bVar3;
		Wardraft_Maps_MapBoundsGuard_o *pWVar4;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		System_ValueTuple_string__Vector3__array **ppSVar5;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass45_0_o *pWVar6;
		System_Func_object__bool__o *__this_02;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		uint uVar10;
		int iVar11;
		Wardraft_Maps_MapDefinition_o *pWVar12;
		System_ValueTuple_string__Vector3__array *pSVar13;
		Wardraft_Dev_WinterMapSelfTest_o *__this_03;
		GorillaLocomotion_Player_o *player;
		System_Collections_Generic_List_SpawnPoint__o *source;
		System_String_o *pSVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		System_String_o *pSStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		System_String_o *pSStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		System_String_o *pSStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		System_String_o *pSStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		System_String_o *pSStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		System_String_o *pSStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		System_String_o *pSStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.map == null) goto code_r0x02b8bd28;
			pWVar4 =  UnityEngine_Component.GetComponent<object>(this.map,  Method_UnityEngine_Component_GetComponent<MapBoundsGuard>__);
			this._guard_5__2 = pWVar4;
			func_0x026009b8();
			this._loco_5__3 = GorillaLocomotion_Player._instance;
			func_0x026009b8(&this._loco_5__3);
			pSVar13 =  func_0x02600adc(System_ValueTuple<string,_Vector3>___TypeInfo,4);
			if (this.map == null) goto code_r0x02b8bd28;
			fVar15 = Wardraft_Maps_PlayableArea.get_MaxX(&this.map.area);
			pWVar12 = this.map;
			if (pWVar12 == null) goto code_r0x02b8bd28;
			pSStack_88 = 0x0;
			uStack_80 = 0;
			uStack_78 = 0;
			FUN_03cb1698(fVar15 + 3.0,(pWVar12.area).groundY + 1.6,(pWVar12.area).center.z,&pSStack_88, "past the east wall",Method_System_ValueTuple<string,_Vector3>__ctor__);
			if (pSVar13 == null) goto code_r0x02b8bd28;
			uStack_98 = uStack_80;
			pSStack_a0 = pSStack_88;
			uStack_90 = uStack_78;
			if ((int)pSVar13.Length == 0) goto code_r0x02b8bd2c;
			*(undefined8 *)&pSVar13[0].Item2.z = uStack_78;
			pSVar13[0].Item2.x = (float)(undefined4)uStack_80;
			pSVar13[0].Item2.y = (float)uStack_80._4_4_;
			pSVar13[0].Item1 = pSStack_88;
			func_0x026009b8(pSVar13.m_Items,0);
			pWVar12 = this.map;
			if (pWVar12 == null) goto code_r0x02b8bd28;
			fVar16 = (pWVar12.area).center.x;
			fVar17 = (pWVar12.area).groundY;
			fVar15 = Wardraft_Maps_PlayableArea.get_MaxZ(&pWVar12.area);
			pSStack_b8 = 0x0;
			uStack_b0 = 0;
			uStack_a8 = 0;
			FUN_03cb1698(fVar16,fVar17 + 62.0,fVar15 + 5.0,&pSStack_b8,"on top of the barrier, outside", Method_System_ValueTuple<string,_Vector3>__ctor__);
			uStack_c0 = uStack_a8;
			uStack_c8 = uStack_b0;
			pSStack_d0 = pSStack_b8;
			if ((uint)pSVar13.Length < 2) goto code_r0x02b8bd2c;
			*(undefined8 *)&pSVar13[1].Item2.z = uStack_a8;
			pSVar13[1].Item2.x = (float)(undefined4)uStack_b0;
			pSVar13[1].Item2.y = (float)uStack_b0._4_4_;
			pSVar13[1].Item1 = pSStack_b8;
			func_0x026009b8(pSVar13.m_Items + 1,0);
			pWVar12 = this.map;
			if (pWVar12 == null) goto code_r0x02b8bd28;
			pSStack_e8 = 0x0;
			uStack_e0 = 0;
			uStack_d8 = 0;
			FUN_03cb1698((pWVar12.area).center.x + 5.0,(pWVar12.area).groundY + -3.0, (pWVar12.area).center.z + 5.0,&pSStack_e8,"under the ground", Method_System_ValueTuple<string,_Vector3>__ctor__);
			uStack_f0 = uStack_d8;
			uStack_f8 = uStack_e0;
			pSStack_100 = pSStack_e8;
			if ((uint)pSVar13.Length < 3) goto code_r0x02b8bd2c;
			*(undefined8 *)&pSVar13[2].Item2.z = uStack_d8;
			pSVar13[2].Item2.x = (float)(undefined4)uStack_e0;
			pSVar13[2].Item2.y = (float)uStack_e0._4_4_;
			pSVar13[2].Item1 = pSStack_e8;
			func_0x026009b8(pSVar13.m_Items + 2,0);
			pWVar12 = this.map;
			if (pWVar12 == null) goto code_r0x02b8bd28;
			pSStack_118 = 0x0;
			uStack_110 = 0;
			uStack_108 = 0;
			FUN_03cb1698((pWVar12.area).center.x,(pWVar12.area).groundY + (pWVar12.area).ceiling + 2.0, (pWVar12.area).center.z,&pSStack_118,"above the ceiling inside", Method_System_ValueTuple<string,_Vector3>__ctor__);
			if ((uint)pSVar13.Length < 4) goto code_r0x02b8bd2c;
			*(undefined8 *)&pSVar13[3].Item2.z = uStack_108;
			pSVar13[3].Item2.x = (float)(undefined4)uStack_110;
			pSVar13[3].Item2.y = (float)uStack_110._4_4_;
			pSVar13[3].Item1 = pSStack_118;
			func_0x026009b8(pSVar13.m_Items + 3,0);
			this.__7__wrap3 = pSVar13;
			func_0x026009b8(&this.__7__wrap3,pSVar13);
			uVar10 = 0;
			this.__7__wrap4 = 0;
			break;
		case 1:
			this.__1__state = -1;
			goto code_r0x02b8ba48;
		case 2:
			__this_03 = this.__4__this;
			this.__1__state = -1;
			if ((this._loco_5__3 == null) || (__this_00 = this._loco_5__3.headCollider, __this_00 == null)) goto code_r0x02b8bd28;
			pWVar6 = this.__8__1;
			__this_01 = UnityEngine_Component.get_transform(__this_00);
			if (__this_01 == null) goto code_r0x02b8bd28;
			UVar18 = UnityEngine_Transform.get_position(__this_01);
			if (pWVar6 == null) goto code_r0x02b8bd28;
			(pWVar6.h).x = UVar18.x;
			(pWVar6.h).y = UVar18.y;
			(pWVar6.h).z = UVar18.z;
			if ((this.map == null) || (this.__8__1 == null)) goto code_r0x02b8bd28;
			bVar3 = Wardraft_Maps_PlayableArea.IsEscaped(&this.map.area,this.__8__1.h);
			if (bVar3) {
				bVar3 = false;
			}
			else {
				if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar6 = this.__8__1;
				source = Wardraft_Combat_SpawnPoint.All;
				__this_02 =  func_0x02600c80(System_Func<SpawnPoint,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(__this_02,pWVar6, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass45_0_<EscapeChecks>b__0__, 0x0);
				bVar3 = System_Linq_Enumerable.Any<object>(source, __this_02, Method_System_Linq_Enumerable_Any<SpawnPoint>__);
			}
			if (this._guard_5__2 == null) goto code_r0x02b8bd28;
			iVar11 = this._guard_5__2._Rescues_k__BackingField;
			iVar2 = this._before_5__7;
			args = func_0x02600adc(object___TypeInfo,4);
			if (args == null) goto code_r0x02b8bd28;
			pSVar14 = this._label_5__6;
			if ((pSVar14 != null) && (lVar7 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		code_r0x02b8bd30:
				uVar9 = func_0x02600cac();
				FUN_02600b5c(uVar9,0);
			}
			if ((int)args.Length == 0) goto code_r0x02b8bd2c;
			args[0] = pSVar14;
			func_0x026009b8(args.m_Items,pSVar14);
			fVar15 = UnityEngine_Time.get_time();
			pSStack_88 = CONCAT44(pSStack_88._4_4_,fVar15 - this._t_5__8);
			pIVar8 = func_0x02600b74(float_TypeInfo,&pSStack_88);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02b8bd30;
			if ((uint)args.Length < 2) goto code_r0x02b8bd2c;
			args[1] = pIVar8;
			func_0x026009b8(args.m_Items + 1,pIVar8);
			if (this._guard_5__2 == null) goto code_r0x02b8bd28;
			pSVar14 = this._guard_5__2._LastReason_k__BackingField;
			if ((pSVar14 != null) && (lVar7 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02b8bd30;
			if ((uint)args.Length < 3) goto code_r0x02b8bd2c;
			args[2] = pSVar14;
			func_0x026009b8(args.m_Items + 2,pSVar14);
			pSStack_b8 = CONCAT71(pSStack_b8._1_7_,bVar3);
			pIVar8 = func_0x02600b74(bool_TypeInfo,&pSStack_b8);
			if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto code_r0x02b8bd30;
			if ((uint)args.Length < 4) goto code_r0x02b8bd2c;
			args[3] = pIVar8;
			func_0x026009b8(args.m_Items + 3,pIVar8);
			pSVar14 = System_String.Format("G. head {0} -> teleported to a spawn point in {1:F2} s ({2}); now inside: {3}",args);
			if (__this_03 == null) goto code_r0x02b8bd28;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_03,(bool)(bVar3 & iVar11 == iVar2 + 1),pSVar14);
			pIVar8 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar8,0.6);
			this.__2__current = pIVar8;
			func_0x026009b8(&this.__2__current,pIVar8);
			iVar11 = 3;
			goto code_r0x02b8bcfc;
		case 3:
			this.__1__state = -1;
			this.__8__1 = 0x0;
			func_0x026009b8(&this.__8__1,0);
			this._label_5__6 = 0x0;
			func_0x026009b8(&this._label_5__6,0);
			uVar10 = this.__7__wrap4 + 1;
			this.__7__wrap4 = uVar10;
			break;
		default:
			goto LAB_02b8babc;
		}
		ppSVar5 = &this.__7__wrap3;
		pSVar13 = *ppSVar5;
		if (pSVar13 == null) goto code_r0x02b8bd28;
		uVar1 = (uint)pSVar13.Length;
		if ((int)uVar10 < (int)uVar1) {
			if (uVar1 <= uVar10) {
		code_r0x02b8bd2c:
				ThrowIndexOutOfRangeException();
			}
			UVar18 = pSVar13[(int)uVar10].Item2;
			this._label_5__6 = pSVar13[(int)uVar10].Item1;
			func_0x026009b8();
			pWVar6 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass45_0_TypeInfo);
			System_Object.ctor(pWVar6);
			this.__8__1 = pWVar6;
			func_0x026009b8(&this.__8__1,pWVar6);
			if (this._guard_5__2 == null) {
		code_r0x02b8bd28:
				ThrowNullReferenceException();
			}
			this._before_5__7 = this._guard_5__2._Rescues_k__BackingField;
			player = this._loco_5__3;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_LocomotionTeleport.TeleportHead(player,UVar18,0.0);
			fVar15 = UnityEngine_Time.get_time();
			this._t_5__8 = fVar15;
		code_r0x02b8ba48:
			fVar15 = UnityEngine_Time.get_time();
			if (fVar15 - this._t_5__8 < 1.0) {
				if (this._guard_5__2 == null) goto code_r0x02b8bd28;
				if (this._guard_5__2._Rescues_k__BackingField == this._before_5__7) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar11 = 2;
		code_r0x02b8bcfc:
			this.__1__state = iVar11;
			bVar3 = true;
		}
		else {
			*ppSVar5 = 0x0;
			func_0x026009b8(ppSVar5,0);
		LAB_02b8babc:
			bVar3 = false;
		}
		return bVar3;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterMapSelfTest_<EscapeChecks>d__45_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<GunSpotChecks>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1584
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MapDefinition map; // 0x20
	public WinterMapSelfTest <>4__this; // 0x28
	private ItemNetwork <net>5__2; // 0x30
	private List<LootSpawnPoint> <spots>5__3; // 0x38
	private float <until>5__4; // 0x40
	private List<NetworkedGrabbable> <items>5__5; // 0x48
	private Dictionary<int, NetworkedGrabbable> <byTag>5__6; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		uint uVar2;
		long lVar3;
		MethodInfo *pMVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		bool bVar7;
		bool bVar8;
		int iVar9;
		int iVar10;
		int iVar11;
		Il2CppObject *pIVar12;
		System_Collections_Generic_List_LootSpawnPoint__o *pSVar13;
		System_Func_object__bool__o *__this_00;
		Il2CppObject *pIVar14;
		System_Collections_Generic_List_T__o *__this_01;
		UnityEngine_Object_o *__this_02;
		System_Func_Collider__bool__o **ppSVar15;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar16;
		UnityEngine_RaycastHit_array *pUVar17;
		System_Func_RaycastHit__bool__o *__this_03;
		System_Func_RaycastHit__float__o **ppSVar18;
		System_Linq_IOrderedEnumerable_TSource__o *source;
		System_String_o *pSVar19;
		UnityEngine_Transform_o *pUVar20;
		System_Object_array *args;
		UnityEngine_Object_o *__this_04;
		Il2CppObject *arg2;
		System_Object_array *pSVar21;
		long lVar22;
		System_Func_LootSpawnPoint__bool__o **ppSVar23;
		System_String_o *pSVar24;
		System_Collections_Generic_List_NetworkedGrabbable__o *__this_05;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *__this_06;
		undefined8 uVar25;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar26;
		Wardraft_Dev_WinterMapSelfTest_o *__this_07;
		uint uVar27;
		Wardraft_Interaction_Grabbable_o *item;
		Il2CppClass *item1;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o **ppSVar28;
		System_Collections_Generic_List_LootSpawnPoint__o **ppSVar29;
		int index;
		System_Func_Collider__bool__o *__this_08;
		System_Func_RaycastHit__float__o *__this_09;
		UnityEngine_Component_o *__this_10;
		UnityEngine_Component_o *__this_11;
		System_Func_LootSpawnPoint__bool__o *pSVar30;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar31;
		System_Text_StringBuilder_o *pSVar32;
		undefined4 uVar33;
		float fVar34;
		float fVar35;
		undefined4 uVar37;
		float fVar38;
		ulong uVar36;
		float fVar39;
		ulong uVar40;
		ulong uVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Vector3_o UVar51;
		UnityEngine_Vector3_o d;
		UnityEngine_Quaternion_o rotationA;
		UnityEngine_Quaternion_o rotationB;
		float fStack_18c;
		float fStack_150;
		ulong uStack_140;
		System_ValueTuple_object__object__object__o SStack_128;
		undefined1 auStack_110 [8];
		undefined8 uStack_108;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		System_Collections_Generic_List_T__o *pSStack_e0;
		Il2CppObject *pIStack_d8;
		Il2CppObject *pIStack_d0;
		undefined1 auStack_c0 [8];
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;

		SStack_100._list = 0x0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._current = 0x0;
		auStack_110._0_4_ = 0.0;
		auStack_110._4_4_ = 0.0;
		uStack_108 = 0;
		iVar11 = this.__1__state;
		__this_07 = this.__4__this;
		if (iVar11 == 2) {
			this.__1__state = -1;
			if (this._byTag_5__6 != null) {
				iVar11 = System_Collections_Generic_Dictionary<int,_object>.get_Count( this._byTag_5__6,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Count__);
				if ((this._spots_5__3 != null) && (this._byTag_5__6 != null)) {
					iVar10 = this._spots_5__3._size;
					iVar9 = System_Collections_Generic_Dictionary<int,_object>.get_Count( this._byTag_5__6,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Count__);
					auStack_c0._0_4_ = iVar9;
					pIVar12 = func_0x02600b74(int_TypeInfo,auStack_c0);
					if (this._spots_5__3 != null) {
						pSStack_e0 =  CONCAT44(pSStack_e0._4_4_,this._spots_5__3._size);
						pIVar14 = func_0x02600b74(int_TypeInfo,&pSStack_e0);
						pSVar24 = System_String.Format("C. every spot stocked: {0} / {1}",pIVar12,pIVar14);
						if (__this_07 != null) {
							Wardraft_Dev_WinterMapSelfTest.Check(__this_07,iVar11 == iVar10,pSVar24);
							__this_01 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<NetworkedGrabbable,_Collider[],_string>>_TypeInfo);
							System_Collections_Generic_List<ValueTuple<object,_object,_object>>.ctor(__this_01,  Method_System_Collections_Generic_List<ValueTuple<NetworkedGrabbable,_Collider[],_string>>__ctor__);
							pSVar13 = this._spots_5__3;
							if (pSVar13 != null) {
								fStack_18c = 0.0;
								iVar11 = 0;
								do {
									if (pSVar13._size <= iVar11) {
										if (__this_01 != null) {
											iVar11 = __this_01._size;
											if (iVar11 < 1) {
												iVar10 = 0;
											}
											else {
												iVar10 = 0;
												iVar9 = 0;
												do {
													iVar1 = iVar9 + 1;
													index = iVar1;
													if (iVar1 < iVar11) {
														do {
															System_Collections_Generic_List<ValueTuple<object,_object,_object>>.get_Item(auStack_c0, __this_01,iVar9,  Method_System_Collections_Generic_List<ValueTuple<NetworkedGrabbable,_Collider[],_string>>_get_Item__);
															lVar22 = CONCAT44(fStack_b4,fStack_b8);
															if (lVar22 == 0) goto LAB_02b8ce64;
															if (0 < (int)*(ulong *)(lVar22 + 0x18)) {
																uVar36 = 0;
																uVar40 = *(ulong *)(lVar22 + 0x18) & 0xffffffff;
																do {
																	if (uVar40 <= uVar36) goto LAB_02b8da0c;
																	__this_10 = *(UnityEngine_Component_o **) (lVar22 + uVar36 * 8 + 0x20);
																	System_Collections_Generic_List<ValueTuple<object,_object,_object>>.get_Item(auStack_c0,__this_01,index,  Method_System_Collections_Generic_List<ValueTuple<NetworkedGrabbable,_Collider[],_string>>_get_Item__);
																	lVar3 = CONCAT44(fStack_b4,fStack_b8);
																	if (lVar3 == 0) goto LAB_02b8ce64;
																	uVar2 = *(uint *)(lVar3 + 0x18);
																	if (0 < (int)uVar2) {
																		uVar27 = 0;
																		do {
																			if (uVar2 <= uVar27) goto LAB_02b8da0c;
																			if (__this_10 == null) goto LAB_02b8ce64;
																			__this_11 = *(UnityEngine_Component_o **) (lVar3 + (long)(int)uVar27 * 8 + 0x20);
																			UnityEngine_Collider.get_bounds(auStack_c0, __this_10);
																			fVar46 = fStack_ac;
																			fVar45 = fStack_b0;
																			fVar44 = fStack_b4;
																			fVar35 = fStack_b8;
																			if (__this_11 == null) goto LAB_02b8ce64;
																			uVar5 = auStack_c0._0_4_;
																			uVar6 = auStack_c0._4_4_;
																			UnityEngine_Collider.get_bounds(auStack_c0, __this_11);
																			if ((((((float)uVar5 - fVar44 <= (float)auStack_c0._0_4_ + fStack_b4) && ((float)auStack_c0._4_4_ - fStack_b0 <= (float)uVar6 + fVar45)) && ((float)auStack_c0._0_4_ - fStack_b4 <= (float)uVar5 + fVar44)) && (((float)uVar6 - fVar45 <= (float)auStack_c0._4_4_ + fStack_b0 && (fVar35 - fVar46 <= fStack_b8 + fStack_ac)))) && (fStack_b8 - fStack_ac <= fVar35 + fVar46)) {
																				pUVar20 = UnityEngine_Component.get_transform(__this_10);
																				if (pUVar20 == null) goto LAB_02b8ce64;
																				UVar50 = UnityEngine_Transform.get_position(pUVar20);
																				pUVar20 = UnityEngine_Component.get_transform(__this_10);
																				if (pUVar20 == null) goto LAB_02b8ce64;
																				rotationA = UnityEngine_Transform.get_rotation(pUVar20);
																				pUVar20 = UnityEngine_Component.get_transform(__this_11);
																				if (pUVar20 == null) goto LAB_02b8ce64;
																				UVar51 = UnityEngine_Transform.get_position(pUVar20);
																				pUVar20 = UnityEngine_Component.get_transform(__this_11);
																				if (pUVar20 == null) goto LAB_02b8ce64;
																				rotationB = UnityEngine_Transform.get_rotation(pUVar20);
																				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				bVar7 = UnityEngine_Physics.ComputePenetration(__this_10,UVar50, rotationA, __this_11,UVar51, rotationB, auStack_110, (float *)((long)&uStack_108 + 4));
																				if ((bVar7) && (0.002 < uStack_108._4_4_)) {
																					pSVar32 = __this_07.log;
																					System_Collections_Generic_List<ValueTuple<object,_object,_object>>.get_Item( auStack_c0,__this_01,iVar9, 

																										Method_System_Collections_Generic_List<ValueTuple<NetworkedGrabbable,_Collider[],_string>>_get_Item__);
																					pIVar12 = CONCAT44(fStack_ac,fStack_b0);
																					System_Collections_Generic_List<ValueTuple<object,_object,_object>>.get_Item( auStack_c0,__this_01,index, 

																										Method_System_Collections_Generic_List<ValueTuple<NetworkedGrabbable,_Collider[],_string>>_get_Item__);
																					pIVar14 = CONCAT44(fStack_ac,fStack_b0);
																					auStack_c0._0_4_ = uStack_108._4_4_ * 1000.0;
																					arg2 =  func_0x02600b74(float_TypeInfo,auStack_c0);
																					pSVar24 = System_String.Format("   overlap {0} / {1} {2:F1} mm",pIVar12,pIVar14, arg2);
																					if (pSVar32 == null) goto LAB_02b8ce64;
																					iVar10 = iVar10 + 1;
																					System_Text_StringBuilder.AppendLine(pSVar32,pSVar24);
																				}
																			}
																			uVar2 = *(uint *)(lVar3 + 0x18);
																			uVar27 = uVar27 + 1;
																		} while ((int)uVar27 < (int)uVar2);
																	}
																	uVar36 = uVar36 + 1;
																	uVar40 = (ulong)*(uint *)(lVar22 + 0x18);
																} while ((long)uVar36 < (long)(int)*(uint *)(lVar22 + 0x18));
															}
															iVar11 = __this_01._size;
															index = index + 1;
														} while (index < iVar11);
													}
													iVar9 = iVar1;
												} while (iVar1 < iVar11);
											}
											auStack_c0._0_4_ = fStack_18c;
											pIVar12 = func_0x02600b74(int_TypeInfo,auStack_c0);
											pSVar24 = System_String.Format("C. every gun lies on its spot's surface (gap -2.5..4 cm under its colliders, not inside the world, right gun) ({0} bad)",pIVar12);
											Wardraft_Dev_WinterMapSelfTest.Check(__this_07,fStack_18c == 0.0,pSVar24);
											pSStack_e0 =  CONCAT44(pSStack_e0._4_4_,iVar10);
											pIVar12 = func_0x02600b74(int_TypeInfo,&pSStack_e0);
											pSVar24 = System_String.Format("C. no two spawned guns overlap ({0})",pIVar12);
											Wardraft_Dev_WinterMapSelfTest.Check(__this_07,iVar10 == 0,pSVar24);
											return false;
										}
										break;
									}
									pIVar12 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass25_1_TypeInfo);
									System_Object.ctor(pIVar12);
									if ((pIVar12 == null) || (this._byTag_5__6 == null)) break;
									pIVar14 = pIVar12 + 1;
									bVar7 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( this._byTag_5__6,iVar11 + 1000,(Il2CppObject **)pIVar14,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TryGetValue__);
									if (bVar7) {
										if (this._spots_5__3 == null) break;
										__this_02 =  System_Collections_Generic_List<object>.get_Item( this._spots_5__3,iVar11,  Method_System_Collections_Generic_List<LootSpawnPoint>_get_Item__);
										if (pIVar14.klass == null) break;
										pSVar21 = UnityEngine_Component.GetComponentsInChildren<object>(pIVar14.klass,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
										if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
										}
										__this_08 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_7;
										if (__this_08 == null) {
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
											}
											pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
											__this_08 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
											System_Func<object,_bool>.ctor(__this_08,pWVar31, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_7__, 0x0);
											ppSVar15 = &Wardraft_Dev_WinterMapSelfTest_<>c. __9__25_7;
											*ppSVar15 = __this_08;
											func_0x026009b8(ppSVar15,__this_08);
										}
										pSVar16 = System_Linq_Enumerable.Where<object>(pSVar21, __this_08,  Method_System_Linq_Enumerable_Where<Collider>__);
										pSVar21 = System_Linq_Enumerable.ToArray<object>(pSVar16, Method_System_Linq_Enumerable_ToArray<Collider>__);
										if (pSVar21 == null) break;
										if (pSVar21.Length == 0) {
											if ((pIVar14.klass == null) || (pUVar20 = UnityEngine_Component.get_transform(pIVar14.klass), pUVar20 == null)) break;
											UVar50 = UnityEngine_Transform.get_position(pUVar20);
											fVar35 = UVar50.z;
											fStack_150 = UVar50.y;
											uStack_140 = (ulong)(uint)UVar50.x;
											pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
											uVar33 = (pUVar26.zeroVector).x;
											uVar37 = (pUVar26.zeroVector).y;
											fVar45 = (float)uVar33 * 0.5;
											fVar46 = (float)uVar37 * 0.5;
											fVar44 = (pUVar26.zeroVector).z * 0.5;
										}
										else {
											if ((int)pSVar21.Length == 0) goto LAB_02b8da0c;
											if (pSVar21[0] == null) break;
											UnityEngine_Collider.get_bounds(auStack_c0, pSVar21[0]);
											uStack_140 = (ulong)auStack_c0 & 0xffffffff;
											fStack_150 = auStack_c0._4_4_;
											fVar44 = fStack_ac;
											fVar35 = fStack_b8;
											fVar45 = fStack_b4;
											fVar46 = fStack_b0;
										}
										uVar2 = (uint)pSVar21.Length;
										if (0 < (int)uVar2) {
											lVar22 = 0;
											uStack_140 = CONCAT44(fStack_150,(int)uStack_140);
											do {
												if (uVar2 <= (uint)lVar22) goto LAB_02b8da0c;
												if (pSVar21[lVar22] == null) goto LAB_02b8ce64;
												UnityEngine_Collider.get_bounds(auStack_c0, pSVar21[lVar22]);
												fVar47 = auStack_c0._0_4_ - fStack_b4;
												fVar48 = auStack_c0._4_4_ - fStack_b0;
												fVar49 = fStack_b8 - fStack_ac;
												fVar42 = (float)uStack_140 - fVar45;
												fVar34 = (float)(uStack_140 >> 0x20);
												fVar43 = fVar34 - fVar46;
												fVar45 = fVar45 + (float)uStack_140;
												fVar46 = fVar46 + fVar34;
												fVar34 = auStack_c0._0_4_ + fStack_b4;
												fVar38 = auStack_c0._4_4_ + fStack_b0;
												uVar36 = CONCAT44(fVar38,fVar34);
												fVar39 = fStack_b8 + fStack_ac;
												uVar40 = CONCAT44(fVar48,fVar47) ^ (CONCAT44(fVar48,fVar47) ^ CONCAT44(fVar43,fVar42)) & CONCAT44(-(uint)(fVar43 < fVar48),-(uint)(fVar42 < fVar47));
												fVar42 = fVar35 - fVar44;
												if (fVar49 <= fVar35 - fVar44) {
													fVar42 = fVar49;
												}
												uVar41 = CONCAT44(fVar48,fVar47) ^ (CONCAT44(fVar48,fVar47) ^ CONCAT44(fVar46,fVar45)) & CONCAT44(-(uint)(fVar48 < fVar46),-(uint)(fVar47 < fVar45));
												fVar45 = fVar44 + fVar35;
												if (fVar44 + fVar35 <= fVar49) {
													fVar45 = fVar49;
												}
												fVar35 = (float)uVar40;
												fVar43 = (float)(uVar40 >> 0x20);
												fVar46 = ((float)uVar41 - fVar35) * 0.5;
												fVar47 = ((float)(uVar41 >> 0x20) - fVar43) * 0.5;
												fVar44 = (fVar45 - fVar42) * 0.5;
												fVar35 = fVar35 + fVar46;
												fVar43 = fVar43 + fVar47;
												fVar45 = fVar35 - fVar46;
												fVar48 = fVar43 - fVar47;
												uVar40 = CONCAT44(fVar48,fVar45);
												fVar46 = fVar46 + fVar35;
												fVar47 = fVar47 + fVar43;
												fVar35 = (fVar42 + fVar44) - fVar44;
												fVar44 = fVar44 + fVar42 + fVar44;
												uVar2 = (uint)pSVar21.Length;
												uVar40 = uVar40 ^ (uVar40 ^ uVar36) & ~CONCAT44(-(uint)(fVar48 < fVar38),-(uint)(fVar45 < fVar34));
												uVar36 = uVar36 ^ (uVar36 ^ CONCAT44(fVar47,fVar46)) & CONCAT44(-(uint)(fVar38 < fVar47),-(uint)(fVar34 < fVar46));
												if (fVar39 <= fVar35) {
													fVar35 = fVar39;
												}
												fVar42 = (float)uVar40;
												fStack_150 = (float)(uVar40 >> 0x20);
												if (fVar44 <= fVar39) {
													fVar44 = fVar39;
												}
												fVar45 = ((float)uVar36 - fVar42) * 0.5;
												fVar46 = ((float)(uVar36 >> 0x20) - fStack_150) * 0.5;
												lVar22 = lVar22 + 1;
												fVar44 = (fVar44 - fVar35) * 0.5;
												fStack_150 = fStack_150 + fVar46;
												uStack_140 = CONCAT44(fStack_150,fVar42 + fVar45);
												fVar35 = fVar35 + fVar44;
											} while ((int)lVar22 < (int)uVar2);
										}
										pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar42 = (pUVar26.upVector).x;
										fVar44 = (pUVar26.upVector).y;
										fVar45 = (pUVar26.upVector).z;
										if (cRam0000000005e09130 == '\0') {
											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
											cRam0000000005e09130 = '\x01';
											pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
										}
										UVar50 = pUVar26.downVector;
										if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar10 = Wardraft_Dev_WinterMapSelfTest.get_WorldMask();
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Physics_TypeInfo);
										}
										UVar51.x = (float)uStack_140 + fVar42 * 0.02;
										UVar51.y = fStack_150 + fVar44 * 0.02;
										UVar51.z = fVar35 + fVar45 * 0.02;
										pUVar17 = UnityEngine_Physics.RaycastAll(UVar51,UVar50,3.0,iVar10,1);
										__this_03 =  func_0x02600c80(System_Func<RaycastHit,_bool>_TypeInfo);
										System_Func<RaycastHit,_bool>.ctor(__this_03,pIVar12, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass25_1_<GunSpotChecks>b__8__,null);
										pSVar16 = System_Linq_Enumerable.Where<RaycastHit>(pUVar17, __this_03,  Method_System_Linq_Enumerable_Where<RaycastHit>__);
										if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
										}
										__this_09 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_9;
										if (__this_09 == null) {
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
											}
											pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
											__this_09 =  func_0x02600c80(System_Func<RaycastHit,_float>_TypeInfo);
											System_Func<RaycastHit,_float>.ctor(__this_09,pWVar31, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_9__, 0x0);
											ppSVar18 = &Wardraft_Dev_WinterMapSelfTest_<>c. __9__25_9;
											*ppSVar18 = __this_09;
											func_0x026009b8(ppSVar18,__this_09);
										}
										source = System_Linq_Enumerable.OrderBy<RaycastHit,_float>(pSVar16,__this_09,  Method_System_Linq_Enumerable_OrderBy<RaycastHit,_float>__);
										pUVar17 = System_Linq_Enumerable.ToArray<RaycastHit>(source,  Method_System_Linq_Enumerable_ToArray<RaycastHit>__);
										if (pUVar17 == null) break;
										if (pUVar17.Length == 0) {
											fVar35 = NAN;
										}
										else {
											if ((int)pUVar17.Length == 0) goto LAB_02b8da0c;
											UVar50 = UnityEngine_RaycastHit.get_point(pUVar17.m_Items);
											fVar35 = (fStack_150 - fVar46) - UVar50.y;
										}
										if (((pIVar14.klass == null) || (pSVar24 = UnityEngine_Object.get_name(pIVar14.klass), __this_02 == null)) || (pSVar19 = System_String.Concat(__this_02[1].monitor,"_"), pSVar24 == null)) break;
										bVar7 = System_String.StartsWith(pSVar24,pSVar19);
										if (bVar7) {
											bVar7 = true;
										}
										else {
											if (pIVar14.klass == null) break;
											pSVar24 = UnityEngine_Object.get_name(pIVar14.klass);
											pSVar19 = __this_02[1].monitor;
											if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
											}
											pSVar19 = Wardraft_Dev_WinterMapSelfTest.PrefabName(pSVar19);
											if (pSVar24 == null) break;
											bVar7 = System_String.StartsWith(pSVar24,pSVar19);
										}
										if ((pIVar14.klass == null) || (pUVar20 = UnityEngine_Component.get_transform(pIVar14.klass), pUVar20 == null)) break;
										UVar50 = UnityEngine_Transform.get_position(pUVar20);
										pUVar20 = UnityEngine_Component.get_transform(__this_02);
										if (pUVar20 == null) break;
										UVar51 = UnityEngine_Transform.get_position(pUVar20);
										if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										d.x = UVar50.x - UVar51.x;
										d.y = UVar50.y - UVar51.y;
										d.z = UVar50.z - UVar51.z;
										fVar44 = Wardraft_Dev_WinterMapSelfTest.Flat(d);
										if (pIVar14.klass == null) break;
										item = *(Wardraft_Interaction_Grabbable_o **)&(pIVar14.klass._1).byval_arg.bits;
										if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar10 = Wardraft_Dev_WinterMapSelfTest.get_WorldMask();
										if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Interaction_ItemPlacement_TypeInfo);
										}
										bVar8 = Wardraft_Interaction_ItemPlacement.IsInsideWorld(item,iVar10);
										if (((bVar7 & (-0.025 < fVar35 && (fVar35 < 0.04 && (uint)ABS(fVar35) < 0x7f800001)) & fVar44 < 0.6) == 0) || (bVar8)) {
											pSVar32 = __this_07.log;
											args = func_0x02600adc(object___TypeInfo,7);
											pSVar24 = UnityEngine_Object.get_name(__this_02);
											if (args == null) break;
											if ((pSVar24 != null) && (lVar22 = func_0x02600b70(pSVar24,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
											if ((int)args.Length == 0) goto LAB_02b8da0c;
											args[0] = pSVar24;
											func_0x026009b8(args.m_Items,pSVar24);
											if (pIVar14.klass == null) break;
											pSVar24 = UnityEngine_Object.get_name(pIVar14.klass);
											if ((pSVar24 != null) && (lVar22 = func_0x02600b70(pSVar24,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
											if ((uint)args.Length < 2) goto LAB_02b8da0c;
											args[1] = pSVar24;
											func_0x026009b8(args.m_Items + 1,pSVar24);
											pSStack_e0 =  CONCAT71(pSStack_e0._1_7_,bVar7);
											pIVar12 = func_0x02600b74(bool_TypeInfo,&pSStack_e0);
											if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
											if ((uint)args.Length < 3) goto LAB_02b8da0c;
											args[2] = pIVar12;
											func_0x026009b8(args.m_Items + 2,pIVar12);
											SStack_128.Item1 = CONCAT71(SStack_128.Item1._1_7_,fVar44 < 0.6);
											pIVar12 = func_0x02600b74(bool_TypeInfo,&SStack_128);
											if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
											if ((uint)args.Length < 4) goto LAB_02b8da0c;
											args[3] = pIVar12;
											func_0x026009b8(args.m_Items + 3,pIVar12);
											auStack_c0._0_4_ = fVar35 * 100.0;
											pIVar12 = func_0x02600b74(float_TypeInfo,auStack_c0);
											if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
											if ((uint)args.Length < 5) goto LAB_02b8da0c;
											args[4] = pIVar12;
											func_0x026009b8(args.m_Items + 4,pIVar12);
											pSVar19 = "   {0}: item {1} key ok {2}, on spot {3}, gap under it {4:F1} cm (surface {5}), inside world {6}";
											pSVar24 = "-";
											if (pUVar17.Length != 0) {
												if ((int)pUVar17.Length == 0) goto LAB_02b8da0c;
												__this_04 =  UnityEngine_RaycastHit.get_collider(pUVar17.m_Items);
												if (__this_04 == null) break;
												pSVar24 = UnityEngine_Object.get_name(__this_04);
											}
											if ((pSVar24 != null) && (lVar22 = func_0x02600b70(pSVar24,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
											if ((uint)args.Length < 6) goto LAB_02b8da0c;
											args[5] = pSVar24;
											func_0x026009b8(args.m_Items + 5,pSVar24);
											auStack_c0[0] = bVar8;
											pIVar12 = func_0x02600b74(bool_TypeInfo,auStack_c0);
											if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
											if ((uint)args.Length < 7) goto LAB_02b8da0c;
											args[6] = pIVar12;
											func_0x026009b8(args.m_Items + 6,pIVar12);
											pSVar24 = System_String.Format(pSVar19,args);
											if (pSVar32 == null) break;
											fStack_18c = (float)((int)fStack_18c + 1);
											System_Text_StringBuilder.AppendLine(pSVar32,pSVar24);
										}
										item1 = pIVar14.klass;
										pSVar24 = UnityEngine_Object.get_name(__this_02);
										SStack_128.Item1 = 0x0;
										SStack_128.Item2 = 0x0;
										SStack_128.Item3 = 0x0;
										System_ValueTuple<object,_object,_object>.ctor(&SStack_128,item1,&pSVar21.obj,pSVar24, Method_System_ValueTuple<NetworkedGrabbable,_Collider[],_string>__ctor__);
										pMVar4 = Method_System_Collections_Generic_List<ValueTuple<NetworkedGrabbable,_Collider[],_string>>_Add__;
										if (__this_01 == null) break;
										pIStack_d8 = SStack_128.Item2;
										pSStack_e0 = SStack_128.Item1;
										pIStack_d0 = SStack_128.Item3;
										pSVar21 = __this_01._items;
										__this_01._version = __this_01._version + 1;
										if (pSVar21 == null) break;
										uVar2 = __this_01._size;
										if (uVar2 < (uint)pSVar21.Length) {
											__this_01._size = uVar2 + 1;
											pSVar21[(long)(int)uVar2 * 3 + 2] = SStack_128.Item3;
											pSVar21[(long)(int)uVar2 * 3 + 1] = SStack_128.Item2;
											pSVar21[(long)(int)uVar2 * 3] = SStack_128.Item1;
											func_0x026009b8(pSVar21.m_Items + (long)(int)uVar2 * 3,0);
										}
										else {
											fStack_b8 = SUB84(SStack_128.Item2,0);
											fStack_b4 = (float)((ulong)SStack_128.Item2 >> 0x20);
											auStack_c0 = (undefined1  [8])SStack_128.Item1;
											fStack_b0 = SUB84(SStack_128.Item3,0);
											fStack_ac = (float)((ulong)SStack_128.Item3 >> 0x20);
											System_Collections_Generic_List<ValueTuple<object,_object,_object>>.AddWithResize(__this_01,auStack_c0, *(MethodInfo_34833F0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										}
									}
									pSVar13 = this._spots_5__3;
									iVar11 = iVar11 + 1;
								} while (pSVar13 != null);
							}
						}
					}
				}
			}
			goto LAB_02b8ce64;
		}
		if (iVar11 == 1) {
			this.__1__state = -1;
		}
		else {
			if (iVar11 != 0) {
				return false;
			}
			this.__1__state = -1;
			pIVar12 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass25_0_TypeInfo,method);
			System_Object.ctor(pIVar12);
			if (pIVar12 == null) goto LAB_02b8ce64;
			pIVar12[1].klass = this.map;
			func_0x026009b8();
			this._net_5__2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_Combat_LootSpawnPoint.Sorted();
			ppSVar29 = &this._spots_5__3;
			*ppSVar29 = pSVar13;
			func_0x026009b8(ppSVar29,pSVar13);
			pSVar13 = *ppSVar29;
			__this_00 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_00,pIVar12, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass25_0_<GunSpotChecks>b__0__, 0x0);
			bVar7 = System_Linq_Enumerable.All<object>(pSVar13, __this_00, Method_System_Linq_Enumerable_All<LootSpawnPoint>__);
			if (bVar7) {
				if (*ppSVar29 == null) goto LAB_02b8ce64;
				bVar7 = 0x13 < (*ppSVar29)._size;
			}
			else {
				bVar7 = false;
			}
			pSVar21 = func_0x02600adc(object___TypeInfo,4);
			if (*ppSVar29 == null) goto LAB_02b8ce64;
			auStack_c0._0_4_ = (*ppSVar29)._size;
			pIVar12 = func_0x02600b74(int_TypeInfo,auStack_c0);
			if (pSVar21 == null) goto LAB_02b8ce64;
			if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((pSVar21.obj).klass)._1).element_class), lVar22 == 0))
			{
		LAB_02b8da10:
				uVar25 = func_0x02600cac();
				FUN_02600b5c(uVar25,0);
			}
			if ((int)pSVar21.Length == 0) {
		LAB_02b8da0c:
				ThrowIndexOutOfRangeException();
			}
			pSVar21[0] = pIVar12;
			func_0x026009b8(pSVar21.m_Items,pIVar12);
			pSVar13 = *ppSVar29;
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = "C. {0} gun spots, all from Map_Winter (common {1}, mid {2}, power {3})";
			pSVar30 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_1;
			if (pSVar30 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar30 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_1__, 0x0);
				ppSVar23 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_1;
				*ppSVar23 = pSVar30;
				func_0x026009b8(ppSVar23,pSVar30);
			}
			iVar11 = System_Linq_Enumerable.Count<object>(pSVar13, pSVar30, Method_System_Linq_Enumerable_Count<LootSpawnPoint>__);
			auStack_c0._0_4_ = iVar11;
			pIVar12 = func_0x02600b74(int_TypeInfo,auStack_c0);
			if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((pSVar21.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
			if ((uint)pSVar21.Length < 2) goto LAB_02b8da0c;
			pSVar21[1] = pIVar12;
			func_0x026009b8(pSVar21.m_Items + 1,pIVar12);
			pSVar13 = *ppSVar29;
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar30 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_2;
			if (pSVar30 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar30 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_2__, 0x0);
				ppSVar23 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_2;
				*ppSVar23 = pSVar30;
				func_0x026009b8(ppSVar23,pSVar30);
			}
			iVar11 = System_Linq_Enumerable.Count<object>(pSVar13, pSVar30, Method_System_Linq_Enumerable_Count<LootSpawnPoint>__);
			auStack_c0._0_4_ = iVar11;
			pIVar12 = func_0x02600b74(int_TypeInfo,auStack_c0);
			if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((pSVar21.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
			if ((uint)pSVar21.Length < 3) goto LAB_02b8da0c;
			pSVar21[2] = pIVar12;
			func_0x026009b8(pSVar21.m_Items + 2,pIVar12);
			pSVar13 = *ppSVar29;
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar30 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_3;
			if (pSVar30 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar30 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_3__, 0x0);
				ppSVar23 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_3;
				*ppSVar23 = pSVar30;
				func_0x026009b8(ppSVar23,pSVar30);
			}
			iVar11 = System_Linq_Enumerable.Count<object>(pSVar13, pSVar30, Method_System_Linq_Enumerable_Count<LootSpawnPoint>__);
			auStack_c0._0_4_ = iVar11;
			pIVar12 = func_0x02600b74(int_TypeInfo,auStack_c0);
			if ((pIVar12 != null) && (lVar22 = func_0x02600b70(pIVar12,(((pSVar21.obj).klass)._1).element_class), lVar22 == 0)) goto LAB_02b8da10;
			if ((uint)pSVar21.Length < 4) goto LAB_02b8da0c;
			pSVar21[3] = pIVar12;
			func_0x026009b8(pSVar21.m_Items + 3,pIVar12);
			pSVar24 = System_String.Format(pSVar24,pSVar21);
			if (__this_07 == null) goto LAB_02b8ce64;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_07,bVar7,pSVar24);
			pSVar13 = *ppSVar29;
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar30 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_4;
			if (pSVar30 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar30 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_4__, 0x0);
				ppSVar23 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_4;
				*ppSVar23 = pSVar30;
				func_0x026009b8(ppSVar23,pSVar30);
			}
			bVar7 = System_Linq_Enumerable.All<object>(pSVar13, pSVar30, Method_System_Linq_Enumerable_All<LootSpawnPoint>__);
			Wardraft_Dev_WinterMapSelfTest.Check(__this_07,bVar7,"C. respawn time = tier time on every spot (15 / 30 / 75 s)");
			pSVar13 = *ppSVar29;
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar30 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_5;
			if (pSVar30 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar30 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_5__, 0x0);
				ppSVar23 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_5;
				*ppSVar23 = pSVar30;
				func_0x026009b8(ppSVar23,pSVar30);
			}
			bVar7 = System_Linq_Enumerable.All<object>(pSVar13, pSVar30, Method_System_Linq_Enumerable_All<LootSpawnPoint>__);
			Wardraft_Dev_WinterMapSelfTest.Check(__this_07,bVar7,"C. tiers hold the right guns (common Glock / Tec-9 / revolver, mid MP7 / P90 / Draco / AR / shotgun, power sniper)");
			pSVar13 = *ppSVar29;
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar30 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_6;
			if (pSVar30 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar30 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<GunSpotChecks>b__25_6__, 0x0);
				ppSVar23 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__25_6;
				*ppSVar23 = pSVar30;
				func_0x026009b8(ppSVar23,pSVar30);
			}
			iVar11 = System_Linq_Enumerable.Count<object>(pSVar13, pSVar30, Method_System_Linq_Enumerable_Count<LootSpawnPoint>__);
			Wardraft_Dev_WinterMapSelfTest.Check(__this_07,iVar11 == 3,"C. 3 power spots (one per watchtower)");
			fVar35 = UnityEngine_Time.get_time();
			this._until_5__4 = fVar35 + 6.0;
			__this_05 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_05,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
			this._items_5__5 = __this_05;
			func_0x026009b8(&this._items_5__5,__this_05);
			this._byTag_5__6 = 0x0;
			func_0x026009b8(&this._byTag_5__6,0);
		}
		fVar35 = UnityEngine_Time.get_time();
		if (this._until_5__4 <= fVar35) {
		LAB_02b8d904:
			pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar12,0.5);
			this.__2__current = pIVar12;
			func_0x026009b8(&this.__2__current,pIVar12);
			this.__1__state = 2;
			return true;
		}
		if (this._net_5__2 != null) {
			Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(this._net_5__2,this._items_5__5);
			__this_06 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TypeInfo);
			System_Collections_Generic_Dictionary<int,_object>.ctor(__this_06,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>__ctor__);
			ppSVar28 = &this._byTag_5__6;
			*ppSVar28 = __this_06;
			func_0x026009b8(ppSVar28,__this_06);
			if (this._items_5__5 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_c0, this._items_5__5,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_100._version = (int)fStack_b4;
				SStack_100._index = (int)fStack_b8;
				SStack_100._current = CONCAT44(fStack_ac,fStack_b0);
				SStack_100._list = auStack_c0;
				while (bVar7 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar12 = SStack_100._current, bVar7) {
					iVar11 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(this._net_5__2, SStack_100._current);
					if (999 < iVar11) {
						if ((*(Wardraft_Interaction_Grabbable_o **)((long)pIVar12 + 0x28)).holdStill != false) {
							System_Collections_Generic_Dictionary<int,_object>.set_Item(*ppSVar28,iVar11, pIVar12, Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_set_Item__);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				if (*ppSVar28 != null) {
					iVar11 = System_Collections_Generic_Dictionary<int,_object>.get_Count(*ppSVar28,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Count__);
					if (this._spots_5__3 != null) {
						if (iVar11 < this._spots_5__3._size) {
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 1;
							return true;
						}
						goto LAB_02b8d904;
					}
				}
			}
		}
		LAB_02b8ce64:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterMapSelfTest_<GunSpotChecks>d__25_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WinterMapSelfTest.<RunAll>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1585
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WinterMapSelfTest <>4__this; // 0x20
	private WinterMapSelfTest.<>c__DisplayClass16_0 <>8__1; // 0x28
	private MapDefinition <map>5__2; // 0x30
	private float <w>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_SceneManagement_Scene_o UVar3;
		UnityEngine_SceneManagement_Scene_o UVar4;
		Wardraft_Dev_WinterMapSelfTest_c *pWVar5;
		System_Text_StringBuilder_o *__this_00;
		UnityEngine_GameObject_o *pUVar6;
		System_Collections_IEnumerator_o *pSVar7;
		Il2CppObject *pIVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Object_o *x;
		UnityEngine_Component_o *__this_01;
		UnityEngine_Transform_o *pUVar10;
		System_Func_T__TResult__o *__this_02;
		System_Linq_IOrderedEnumerable_TSource__o *source;
		ulong uVar11;
		Wardraft_Holster_GunSlots_o *__this_03;
		System_String_o *pSVar12;
		System_String_o *pSVar13;
		MethodInfo *extraout_x1;
		int iVar14;
		Wardraft_Network_FusionSession_o *pWVar15;
		GorillaLocomotion_Player_o *pGVar16;
		Wardraft_Combat_LocalPlayerLife_o *pWVar17;
		Wardraft_Interaction_Grabbable_o *pWVar18;
		System_Collections_Generic_List_object__o *__this_04;
		Wardraft_Weapons_Gun_o *pWVar19;
		Wardraft_Weapons_MagazineWell_o *pWVar20;
		Wardraft_Dev_WinterMapSelfTest_o *__this_05;
		System_Text_StringBuilder_o **ppSVar21;
		Wardraft_Maps_MapDefinition_o **ppWVar22;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar23;
		Wardraft_Maps_MapDefinition_o *pWVar24;
		Fusion_NetworkRunner_o *runner;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass16_0_o *pWVar25;
		System_Collections_Generic_List_SpawnPoint__o *source_00;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		Wardraft_Weapons_Magazine_o *x_01;
		Wardraft_Interaction_Grabbable_o *pWVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o d_00;
		float fStack_74;
		UnityEngine_SceneManagement_Scene_o UStack_68;
		undefined1 auStack_64 [4];

		UStack_68.m_Handle = 0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar25 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass16_0_TypeInfo);
			System_Object.ctor(pWVar25);
			this.__8__1 = pWVar25;
			func_0x026009b8(&this.__8__1,pWVar25);
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Dev_WinterMapSelfTest_TypeInfo;
			Wardraft_Dev_WinterMapSelfTest._Running_k__BackingField = true;
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_Dev_WinterMapSelfTest_TypeInfo;
			}
			pWVar5.static_fields._Failures_k__BackingField = 0;
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00,"[WinterMapSelfTest]\n");
			if (__this_05 != null) {
				ppSVar21 = &__this_05.log;
				*ppSVar21 = __this_00;
				func_0x026009b8(ppSVar21,__this_00);
				pSVar7 = Wardraft_Dev_WinterMapSelfTest.EnsureWinter(*ppSVar21);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			ppWVar22 = &this._map_5__2;
			*ppWVar22 = Wardraft_Maps_MapState._Current_k__BackingField;
			func_0x026009b8(ppWVar22);
			pWVar24 = *ppWVar22;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar24,null);
			if (bVar1) {
				if ((*ppWVar22 == null) || (pUVar6 = UnityEngine_Component.get_gameObject(*ppWVar22), pUVar6 == null)) break;
				UStack_68 = UnityEngine_GameObject.get_scene(pUVar6);
				pSVar13 = UnityEngine_SceneManagement_Scene.get_path(&UStack_68);
				bVar1 = System_String.op_Equality(pSVar13,"Assets/Scenes/Map_Winter.unity");
			}
			else {
				bVar1 = false;
			}
			pWVar24 = *ppWVar22;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar24,null);
			pSVar13 = "A. Map_Winter is loaded and active (";
			pSVar12 = "none";
			if (bVar2) {
				if ((*ppWVar22 == null) || (pUVar6 = UnityEngine_Component.get_gameObject(*ppWVar22), pUVar6 == null)) break;
				UStack_68 = UnityEngine_GameObject.get_scene(pUVar6);
				pSVar12 = UnityEngine_SceneManagement_Scene.get_path(&UStack_68);
			}
			pSVar13 = System_String.Concat(pSVar13,pSVar12,")");
			if (__this_05 == null) break;
			Wardraft_Dev_WinterMapSelfTest.Check(__this_05,bVar1,pSVar13);
			pWVar24 = *ppWVar22;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar24,null);
			if (bVar1) goto code_r0x02b8e07c;
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar15 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((pWVar15 == null) || (*ppWVar22 == null)) break;
			runner = pWVar15._Runner_k__BackingField;
			pUVar6 = UnityEngine_Component.get_gameObject(*ppWVar22);
			if (pUVar6 == null) break;
			UStack_68 = UnityEngine_GameObject.get_scene(pUVar6);
			pSVar13 = UnityEngine_SceneManagement_Scene.get_path(&UStack_68);
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
			}
			bVar1 = Wardraft_Dev_WinterMapSelfTest.SessionListsScene(runner,pSVar13);
			if (bVar1) {
				if (runner == null) break;
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(runner);
			}
			else {
				bVar1 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(runner,null);
			pSVar13 = "A. loaded by Fusion's scene loading (session scene info lists it), offline Single Player = {0}";
			if (bVar2) {
				if (runner == null) break;
				auStack_64[0] = Fusion_NetworkRunner.get_IsSinglePlayer(runner);
			}
			else {
				auStack_64[0] = false;
			}
			pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_64);
			pSVar13 = System_String.Format(pSVar13,pIVar8);
			Wardraft_Dev_WinterMapSelfTest.Check(__this_05,bVar1,pSVar13);
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar9 =  Wardraft_Dev_WinterMapSelfTest.FindRoot("Map_Arena");
			x =  Wardraft_Dev_WinterMapSelfTest.FindRoot("Environment_Terrain");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (bVar1) {
		code_r0x02b8e278:
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) {
					bVar1 = true;
				}
				else {
					if (x == null) break;
					bVar1 = UnityEngine_GameObject.get_activeSelf(x);
					bVar1 = (bool)(~bVar1 & 1);
				}
			}
			else {
				if (pUVar9 == null) break;
				bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar9);
				if (!bVar1) goto code_r0x02b8e278;
				bVar1 = false;
			}
			Wardraft_Dev_WinterMapSelfTest.Check(__this_05,bVar1,"A. the arena's map + terrain (core scene) are switched off while Winter is loaded");
			pGVar16 = GorillaLocomotion_Player._instance;
			if ((pGVar16 == null) || (__this_01 = pGVar16.headCollider, __this_01 == null)) break;
			pWVar25 = this.__8__1;
			pUVar10 = UnityEngine_Component.get_transform(__this_01);
			if (pUVar10 == null) break;
			UVar30 = UnityEngine_Transform.get_position(pUVar10);
			if (pWVar25 == null) break;
			(pWVar25.head).x = UVar30.x;
			(pWVar25.head).y = UVar30.y;
			(pWVar25.head).z = UVar30.z;
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar25 = this.__8__1;
			source_00 = Wardraft_Combat_SpawnPoint.All;
			__this_02 =  func_0x02600c80(System_Func<SpawnPoint,_float>_TypeInfo);
			System_Func<object,_float>.ctor(__this_02,pWVar25, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass16_0_<RunAll>b__0__, 0x0);
			source = System_Linq_Enumerable.OrderBy<object,_float>(source_00, __this_02,  Method_System_Linq_Enumerable_OrderBy<SpawnPoint,_float>__);
			pUVar9 =  System_Linq_Enumerable.FirstOrDefault<object>(source,  Method_System_Linq_Enumerable_FirstOrDefault<SpawnPoint>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (bVar1) {
				if ((pUVar9 == null) || (pUVar6 = UnityEngine_Component.get_gameObject(pUVar9), pUVar6 == null)) break;
				UVar3 = UnityEngine_GameObject.get_scene(pUVar6);
				if ((*ppWVar22 == null) || (pUVar6 = UnityEngine_Component.get_gameObject(*ppWVar22), pUVar6 == null)) break;
				UVar4 = UnityEngine_GameObject.get_scene(pUVar6);
				uVar11 = FUN_05472e04(UVar3.m_Handle,UVar4.m_Handle,0);
				if ((uVar11 & 1) == 0) goto code_r0x02b8e4a0;
				pUVar10 = UnityEngine_Component.get_transform(pUVar9);
				if (pUVar10 == null) break;
				UVar30 = UnityEngine_Transform.get_position(pUVar10);
				pWVar25 = this.__8__1;
				if (pWVar25 == null) break;
				fVar27 = (pWVar25.head).x;
				fVar28 = (pWVar25.head).y;
				fVar29 = (pWVar25.head).z;
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				d.y = UVar30.y - fVar28;
				d.x = UVar30.x - fVar27;
				d.z = UVar30.z - fVar29;
				fVar27 = Wardraft_Dev_WinterMapSelfTest.Flat(d);
				bVar1 = fVar27 < 1.5;
			}
			else {
		code_r0x02b8e4a0:
				bVar1 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
			pSVar13 = "A. local player spawned on a Winter spawn point ({0}, {1:F2} m)";
			if (bVar2) {
				if (pUVar9 == null) break;
				pSVar12 = UnityEngine_Object.get_name(pUVar9);
			}
			else {
				pSVar12 = "-";
				if (pUVar9 == null) break;
			}
			pUVar10 = UnityEngine_Component.get_transform(pUVar9);
			if (pUVar10 == null) break;
			UVar30 = UnityEngine_Transform.get_position(pUVar10);
			pWVar25 = this.__8__1;
			if (pWVar25 == null) break;
			fVar27 = (pWVar25.head).x;
			fVar28 = (pWVar25.head).y;
			fVar29 = (pWVar25.head).z;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			d_00.y = UVar30.y - fVar28;
			d_00.x = UVar30.x - fVar27;
			d_00.z = UVar30.z - fVar29;
			fStack_74 = Wardraft_Dev_WinterMapSelfTest.Flat(d_00);
			pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_74);
			pSVar13 = System_String.Format(pSVar13,pSVar12,pIVar8);
			Wardraft_Dev_WinterMapSelfTest.Check(__this_05,bVar1,pSVar13);
			fVar27 = UnityEngine_Time.get_time();
			this._w_5__3 = fVar27 + 6.0;
			goto code_r0x02b8e5a8;
		case 2:
			this.__1__state = -1;
		code_r0x02b8e5a8:
			fVar27 = UnityEngine_Time.get_time();
			if (fVar27 < this._w_5__3) {
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar17 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
				if (pWVar17 == null) break;
				pWVar23 = pWVar17._LastSpawnGun_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar23,null);
				if (bVar1) {
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar17 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
					if (((pWVar17 == null) || (pWVar23 = pWVar17._LastSpawnGun_k__BackingField, pWVar23 == null)) || (pWVar18 = pWVar23._Grabbable_k__BackingField, pWVar18 == null)) break;
					if (pWVar18._IsStowed_k__BackingField != false) goto code_r0x02b8e6a8;
				}
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar14 = 2;
				goto code_r0x02b8e9b4;
			}
		code_r0x02b8e6a8:
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar17 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
			if (pWVar17 == null) break;
			pWVar23 = pWVar17._LastSpawnGun_k__BackingField;
			if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_04 =  Wardraft_Holster_GunSlots.Local;
			if (__this_04 == null) break;
			if (__this_04._size < 1) {
				__this_03 = 0x0;
			}
			else {
				if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					__this_04 =  Wardraft_Holster_GunSlots.Local;
					if (__this_04 == null) break;
				}
				__this_03 =  System_Collections_Generic_List<object>.get_Item(__this_04,0,  Method_System_Collections_Generic_List<GunSlots>_get_Item__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar23,null);
			if (bVar1) {
				if ((pWVar23 == null) || (pWVar23._Grabbable_k__BackingField == null)) break;
				if (pWVar23._Grabbable_k__BackingField._IsStowed_k__BackingField == false) goto code_r0x02b8e8f0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_03,null);
				if (bVar1) {
					if (__this_03 == null) break;
					pWVar18 = Wardraft_Holster_GunSlots.Slot(__this_03,1);
					pWVar26 = pWVar23._Grabbable_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar18,pWVar26);
					if (!bVar1) {
						pWVar18 = Wardraft_Holster_GunSlots.Slot(__this_03,0);
						pWVar26 = pWVar23._Grabbable_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(pWVar18,pWVar26);
						if (!bVar1) {
							bVar1 = false;
							goto code_r0x02b8e8f8;
						}
					}
					x_00 = pWVar23._Gun_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar1) {
						if (((pWVar23._Gun_k__BackingField == null) || (pWVar19 = pWVar23._Gun_k__BackingField.gun, pWVar19 == null)) || (pWVar20 = pWVar19.magazineWell, pWVar20 == null)) break;
						x_01 = pWVar20._Current_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
					}
					else {
						bVar1 = false;
					}
				}
				else {
					bVar1 = false;
				}
			}
			else {
		code_r0x02b8e8f0:
				bVar1 = false;
			}
		code_r0x02b8e8f8:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar23,null);
			pSVar13 = "A. spawn pistol (";
			pSVar12 = "none";
			if (bVar2) {
				if (pWVar23 == null) break;
				pSVar12 = UnityEngine_Object.get_name(pWVar23);
			}
			pSVar13 = System_String.Concat(pSVar13,pSVar12,") is on the back slot with a mag seated");
			if ((__this_05 != null) && (Wardraft_Dev_WinterMapSelfTest.Check(__this_05,bVar1,pSVar13), __this_05 != null)) {
				Wardraft_Dev_WinterMapSelfTest.SpawnChecks(__this_05,this._map_5__2);
				pSVar7 = Wardraft_Dev_WinterMapSelfTest.GunSpotChecks(__this_05,this._map_5__2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar14 = 3;
		code_r0x02b8e9b4:
				this.__1__state = iVar14;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_05 == null) break;
			Wardraft_Dev_WinterMapSelfTest.ClimbableChecks(__this_05,this._map_5__2);
			Wardraft_Dev_WinterMapSelfTest.LayoutRuleChecks(__this_05,this._map_5__2);
			Wardraft_Dev_WinterMapSelfTest.FarthestChecks(__this_05,this._map_5__2);
			Wardraft_Dev_WinterMapSelfTest.PlaytestFixChecks(__this_05,this._map_5__2);
			Wardraft_Dev_WinterMapSelfTest.FloorFinishChecks(__this_05,this._map_5__2);
			pSVar7 = Wardraft_Dev_WinterMapSelfTest.DoubleSpawnAndDespawn(__this_05,this._map_5__2);
			this.__2__current = pSVar7;
			func_0x026009b8(&this.__2__current,pSVar7);
			iVar14 = 4;
			goto code_r0x02b8e9b4;
		case 4:
			this.__1__state = -1;
			if (__this_05 != null) {
				pSVar7 = Wardraft_Dev_WinterMapSelfTest.EscapeChecks(__this_05,this._map_5__2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar14 = 5;
				goto code_r0x02b8e9b4;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_05 != null) {
		code_r0x02b8e07c:
				Wardraft_Dev_WinterMapSelfTest.Finish(__this_05);
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WinterMapSelfTest_<RunAll>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class WinterMapSelfTest : MonoBehaviour // TypeDefIndex: 1586
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private StringBuilder log; // 0x20
	private const string RampTag = "CatwalkRamp";

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	private static int WorldMask { get; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WinterMapSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WinterMapSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WinterMapSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_WinterMapSelfTest._LastReport_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WinterMapSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WinterMapSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run")]
	public void Run()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_WinterMapSelfTest._Running_k__BackingField == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				pSVar2 = Wardraft_Dev_WinterMapSelfTest.RunAll(this,method_00);
				if (pSVar2 == null) {
					func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"routine is null");
					FUN_04b526d4(uVar4,uVar5,0);
				}
				else {
					if (pcRam0000000005e1aed0 == (code *)0x0) {
						pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					uVar3 = (*pcRam0000000005e1aed0)(this);
					if ((uVar3 & 1) != 0) {
						if (pcRam0000000005e1aee0 == (code *)0x0) {
							pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						(*pcRam0000000005e1aee0)(this,pSVar2);
						return;
					}
					func_0x02600a20(&System_ArgumentException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
					FUN_04aa56bc(uVar4,uVar5,0);
				}
				uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return;
	}

	private void Check(bool ok, string line)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar7;

		if (ok) {
			ppSVar6 = &"PASS ";
		}
		else {
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_WinterMapSelfTest._Failures_k__BackingField;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_WinterMapSelfTest._Failures_k__BackingField = iVar1 + 1;
			ppSVar6 = &"FAIL ";
		}
		__this_00 = this.log;
		pSVar5 = System_String.Concat(*ppSVar6,line);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar7 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar7.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar7.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar7[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar7.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar7[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar7.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(WinterMapSelfTest.<EnsureWinter>d__15))]
	public static IEnumerator EnsureWinter(StringBuilder log)
	{
		Wardraft_Dev_WinterMapSelfTest__EnsureWinter_d__15_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<EnsureWinter>d__15_TypeInfo,method);
		Wardraft_Dev_WinterMapSelfTest_<EnsureWinter>d__15.ctor(this,0);
		if (this != null) {
			this.log = log;
			func_0x026009b8(&this.log,log);
			return this;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WinterMapSelfTest.<RunAll>d__16))]
	private IEnumerator RunAll()
	{
		Wardraft_Dev_WinterMapSelfTest__RunAll_d__16_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<RunAll>d__16_TypeInfo,method);
		Wardraft_Dev_WinterMapSelfTest_<RunAll>d__16.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void Finish()
	{
		Il2CppObject *arg0;
		System_String_o *pSVar1;
		System_String_o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_34;

		pSVar3 = this.log;
		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
			method = extraout_x1_02;
		}
		pSVar1 = "ALL CHECKS PASSED.";
		if (Wardraft_Dev_WinterMapSelfTest._Failures_k__BackingField != 0) {
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo,method);
			}
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_34 = Wardraft_Dev_WinterMapSelfTest._Failures_k__BackingField;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar1 = System_String.Format("{0} CHECK(S) FAILED.",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar1);
			pSVar3 = this.log;
			if (pSVar3 != null) {
				pSVar1 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_Dev_WinterMapSelfTest._LastReport_k__BackingField;
				*ppSVar2 = pSVar1;
				func_0x026009b8(ppSVar2,pSVar1);
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = Wardraft_Dev_WinterMapSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar1);
				if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_WinterMapSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static float Flat(Vector3 d)
	{
		float fVar1;

		fVar1 = d.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return SQRT(fVar1 * fVar1 + d.z * d.z);
	}

	private void FloorFinishChecks(MapDefinition map)
	{
		UnityEngine_Vector3_o position;
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *root;
		Wardraft_Dev_FloorGapScan_Result_o *__this_00;
		System_String_o *pSVar3;
		Il2CppObject *pIVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *arg2;
		System_Collections_Generic_List_ValueTuple_string__Rect___o *b;
		System_Object_array *pSVar6;
		UnityEngine_Transform_o *pUVar7;
		long lVar8;
		System_Object_array *args;
		System_Collections_Generic_List_BoxCollider__o *source;
		System_Func_BoxCollider__bool__o **ppSVar9;
		System_Collections_Generic_IEnumerable_TSource__o *source_00;
		System_Collections_Generic_List_object__o *__this_01;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass19_0_o *__this_02;
		System_Func_object__bool__o *__this_03;
		undefined8 uVar10;
		MethodInfo *method_00;
		uint uVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		ulong uVar13;
		float fVar14;
		System_Text_StringBuilder_o *pSVar15;
		System_Func_BoxCollider__bool__o *pSVar16;
		UnityEngine_BoxCollider_o **ppUVar17;
		UnityEngine_Component_o *__this_04;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar18;
		ulong uVar19;
		uint uVar20;
		float fVar21;
		undefined8 in_d1;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o world;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o position_00;
		float fStack_144;
		float fStack_124;
		undefined1 auStack_118 [24];
		undefined1 auStack_100 [8];
		float fStack_f8;
		float fStack_f4;
		UnityEngine_BoxCollider_o *pUStack_f0;
		int iStack_e4;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		UnityEngine_Collider_o *pUStack_c0;
		float fStack_b4;
		UnityEngine_Object_o *pUStack_b0;
		float fStack_a4;

		fStack_a4 = 0.0;
		pUStack_b0 = 0x0;
		fStack_b4 = 0.0;
		pUStack_c0 = 0x0;
		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		if (map != null) {
			root = UnityEngine_Component.get_transform(map);
			if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FloorGapScan_TypeInfo);
			}
			__this_00 = Wardraft_Dev_FloorGapScan.Scan(root);
			if (__this_00 != null) {
				iVar2 = Wardraft_Dev_FloorGapScan_Result.get_Count(__this_00);
				if (0 < iVar2) {
					pSVar15 = this.log;
					pSVar3 = Wardraft_Dev_FloorGapScan_Result.Summary(__this_00,root,0xf);
					if (pSVar15 == null) goto LAB_02b6c7f0;
					System_Text_StringBuilder.AppendLine(pSVar15,pSVar3);
				}
				iVar2 = Wardraft_Dev_FloorGapScan_Result.get_Count(__this_00);
				if (iVar2 == 0) {
					bVar1 = 1000 < __this_00.samples;
				}
				else {
					bVar1 = false;
				}
				auStack_100._0_4_ = __this_00.floors;
				pIVar4 = func_0x02600b74(int_TypeInfo,auStack_100);
				auStack_118._0_4_ = __this_00.samples;
				pIVar5 = func_0x02600b74(int_TypeInfo,auStack_118);
				iStack_e4 = Wardraft_Dev_FloorGapScan_Result.get_Count(__this_00);
				arg2 = func_0x02600b74(int_TypeInfo,&iStack_e4);
				pSVar3 = System_String.Format("N. floor gap scan: {0} interior floor pieces, {1} edge samples inside buildings, {2} unfinished (ground visible / gap / bare edge)",pIVar4,pIVar5,arg2);
				if (this != null) {
					Wardraft_Dev_WinterMapSelfTest.Check(this,bVar1,pSVar3,arg2);
					if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					b = Wardraft_Dev_FloorGapScan.Buildings(root);
					if ((root != null) && (pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapOpening>__), pSVar6 != null)) {
						uVar11 = (uint)pSVar6.Length;
						if ((int)uVar11 < 1) {
							fVar14 = 0.0;
							fStack_144 = 0.0;
						}
						else {
							fStack_144 = 0.0;
							uVar20 = 0;
							fVar14 = 0.0;
							do {
								uVar22 = (undefined4)((ulong)in_d1 >> 0x20);
								if (uVar11 <= uVar20) goto LAB_02b6c7ec;
								__this_04 = pSVar6[(int)uVar20];
								if (__this_04 == null) goto LAB_02b6c7f0;
								if (*(int *)&__this_04[1].monitor != 1) {
									pUVar7 = UnityEngine_Component.get_transform(__this_04);
									if (pUVar7 == null) goto LAB_02b6c7f0;
									UVar31 = UnityEngine_Transform.get_forward(pUVar7);
									fVar30 = UVar31.z;
									fVar23 = UVar31.x;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar21 = SQRT(fVar30 * fVar30 + fVar23 * fVar23 + 0.0);
									if (fVar21 <= 1e-05) {
										pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar23 = (pUVar12.zeroVector).x;
										fStack_124 = (pUVar12.zeroVector).y;
										fVar30 = (pUVar12.zeroVector).z;
									}
									else {
										fVar23 = fVar23 / fVar21;
										fStack_124 = 0.0 / fVar21;
										fVar30 = fVar30 / fVar21;
									}
									pUVar7 = UnityEngine_Component.get_transform(__this_04);
									if (pUVar7 == null) goto LAB_02b6c7f0;
									UVar31 = UnityEngine_Transform.get_position(pUVar7);
									fVar21 = *(float *)&__this_04[1].m_CachedPtr;
									pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar28 = (pUVar12.downVector).x;
									fVar26 = (pUVar12.downVector).y;
									fVar25 = (pUVar12.downVector).z;
									if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar21 = fVar21 * 0.5;
									fVar24 = UVar31.z + fVar25 * fVar21;
									fVar25 = UVar31.y + fVar26 * fVar21;
									fVar21 = UVar31.x + fVar28 * fVar21;
									UVar31.y = fVar25;
									UVar31.x = fVar21;
									UVar31.z = fVar24;
									in_d1 = 0;
									bVar1 = Wardraft_Dev_FloorGapScan.SurfaceBelow(UVar31,fVar25 + 0.2,&fStack_a4, (UnityEngine_Collider_o **)&pUStack_b0);
									if (bVar1) {
										lVar8 = func_0x02600adc(float___TypeInfo,2);
										if (lVar8 == 0) goto LAB_02b6c7f0;
										iVar2 = (int)*(ulong *)(lVar8 + 0x18);
										if ((iVar2 == 0) || (*(undefined4 *)(lVar8 + 0x20) = 0xbf800000, iVar2 == 1)) goto LAB_02b6c7ec;
										fVar14 = (float)((int)fVar14 + 1);
										*(undefined4 *)(lVar8 + 0x24) = 0x3f800000;
										if (0 < iVar2) {
											uVar19 = 0;
											uVar13 = *(ulong *)(lVar8 + 0x18) & 0xffffffff;
											do {
												if (uVar13 <= uVar19) goto LAB_02b6c7ec;
												fVar26 = *(float *)(lVar8 + 0x20 + uVar19 * 4);
												fVar28 = *(float *)((long)&__this_04[1].m_CachedPtr + 4);
												if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar28 = fVar28 * 0.5 + 0.05;
												fVar27 = fVar21 + fVar23 * fVar26 * fVar28;
												fVar29 = fVar25 + fStack_124 * fVar26 * fVar28;
												fVar26 = fVar24 + fVar30 * fVar26 * fVar28;
												world.y = fVar29;
												world.x = fVar27;
												world.z = fVar26;
												in_d1 = 0;
												pSVar3 = Wardraft_Dev_FloorGapScan.BuildingAt(b,root,world);
												if (pSVar3 != null) {
													if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													p.y = fVar29;
													p.x = fVar27;
													p.z = fVar26;
													in_d1 = 0;
													bVar1 = Wardraft_Dev_FloorGapScan.SurfaceBelow(p,fVar25 + 0.2,&fStack_b4,&pUStack_c0);
													if ((bVar1) && (in_d1 = 0, fStack_a4 + 0.003 < fStack_b4)) {
														pSVar15 = this.log;
														args = func_0x02600adc(object___TypeInfo,4);
														pUVar7 = UnityEngine_Component.get_transform(__this_04);
														if ((pUVar7 == null) || ((pUVar7 = UnityEngine_Transform.get_parent(pUVar7), pUVar7 == 0x0 || (pSVar3 = UnityEngine_Object.get_name(pUVar7), args == null)))) goto LAB_02b6c7f0;
														if ((pSVar3 != null) && (lVar8 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
														if ((int)args.Length == 0) goto LAB_02b6c7ec;
														args[0] = pSVar3;
														func_0x026009b8(args.m_Items,pSVar3);
														position_00.y = fVar25;
														position_00.x = fVar21;
														position_00.z = fVar24;
														UVar31 = UnityEngine_Transform.InverseTransformPoint(root,position_00);
														fStack_f8 = UVar31.z;
														auStack_100._4_4_ = UVar31.y;
														auStack_100._0_4_ = UVar31.x;
														pIVar4 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_100);
														if ((pIVar4 != null) && (lVar8 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
														if ((uint)args.Length < 2) goto LAB_02b6c7ec;
														args[1] = pIVar4;
														func_0x026009b8(args.m_Items + 1,pIVar4);
														if (pUStack_b0 == null) goto LAB_02b6c7f0;
														pSVar3 = UnityEngine_Object.get_name(pUStack_b0);
														if ((pSVar3 != null) && (lVar8 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
														if ((uint)args.Length < 3) goto LAB_02b6c7ec;
														args[2] = pSVar3;
														func_0x026009b8(args.m_Items + 2,pSVar3);
														in_d1 = 0;
														auStack_118._0_4_ = (fStack_b4 - fStack_a4) * 100.0;
														pIVar4 = func_0x02600b74(float_TypeInfo,auStack_118);
														if ((pIVar4 != null) && (lVar8 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
														if ((uint)args.Length < 4) goto LAB_02b6c7ec;
														args[3] = pIVar4;
														func_0x026009b8(args.m_Items + 3,pIVar4);
														pSVar3 = System_String.Format("   doorway {0} at {1}: {2} {3:F1} cm under the room floor",args);
														if (pSVar15 == null) goto LAB_02b6c7f0;
														fStack_144 = (float)((int)fStack_144 + 1);
														System_Text_StringBuilder.AppendLine(pSVar15,pSVar3);
														break;
													}
												}
												uVar13 = (ulong)*(uint *)(lVar8 + 0x18);
												uVar19 = uVar19 + 1;
											} while ((long)uVar19 < (long)(int)*(uint *)(lVar8 + 0x18));
										}
									}
								}
								uVar11 = (uint)pSVar6.Length;
								uVar20 = uVar20 + 1;
							} while ((int)uVar20 < (int)uVar11);
						}
						auStack_100._0_4_ = fVar14;
						pIVar4 = func_0x02600b74(int_TypeInfo,auStack_100);
						auStack_118._0_4_ = fStack_144;
						pIVar5 = func_0x02600b74(int_TypeInfo,auStack_118);
						method_00 = 0x0;
						pSVar3 = System_String.Format("N. every doorway / garage ({0}) has a floor level with the room floor beside it ({1} lower strips)",pIVar4,pIVar5);
						Wardraft_Dev_WinterMapSelfTest.Check(this,fStack_144 == 0.0 && 0x27 < (int)fVar14,pSVar3,method_00);
						if ((Wardraft_Dev_FloorGapScan_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						source = Wardraft_Dev_FloorGapScan.Floors(root);
						pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<BoxCollider>__);
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						pSVar16 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__19_0;
						if (pSVar16 == null) {
							if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
							}
							pWVar18 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
							pSVar16 =  func_0x02600c80(System_Func<BoxCollider,_bool>_TypeInfo);
							method_00 = 0x0;
							System_Func<object,_bool>.ctor(pSVar16,pWVar18, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<FloorFinishChecks>b__19_0__, 0x0);
							ppSVar9 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__19_0;
							*ppSVar9 = pSVar16;
							func_0x026009b8(ppSVar9,pSVar16);
						}
						source_00 = System_Linq_Enumerable.Where<object>(pSVar6, pSVar16,  Method_System_Linq_Enumerable_Where<BoxCollider>__);
						__this_01 =  System_Linq_Enumerable.ToList<object>(source_00,  Method_System_Linq_Enumerable_ToList<BoxCollider>__);
						if (__this_01 != null) {
							System_Collections_Generic_List<object>.GetEnumerator(auStack_100,__this_01,  Method_System_Collections_Generic_List<BoxCollider>_GetEnumerator__);
							SStack_e0._version = (int)fStack_f4;
							SStack_e0._index = (int)fStack_f8;
							SStack_e0._list =  CONCAT44(auStack_100._4_4_,auStack_100._0_4_);
							fVar14 = 0.0;
							SStack_e0._current = pUStack_f0;
							while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_MoveNext__), bVar1) {
								__this_02 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass19_0_TypeInfo);
								Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass19_0.ctor(__this_02);
								ppUVar17 = &__this_02.a;
								*ppUVar17 = SStack_e0._current;
								func_0x026009b8(ppUVar17);
								UnityEngine_Collider.get_bounds(auStack_118,*ppUVar17);
								fStack_f8 = (float)auStack_118._8_8_;
								fStack_f4 = SUB84(auStack_118._8_8_,4);
								auStack_100._0_4_ = auStack_118._0_4_;
								auStack_100._4_4_ = auStack_118._4_4_;
								pUStack_f0 = auStack_118._16_8_;
								(__this_02.ab).m_Extents.y = (float)auStack_118._16_4_;
								(__this_02.ab).m_Extents.z = (float)auStack_118._20_4_;
								*(undefined8 *)&(__this_02.ab).m_Center.z = auStack_118._8_8_;
								(__this_02.ab).m_Center.x = (float)auStack_118._0_4_;
								(__this_02.ab).m_Center.y = (float)auStack_118._4_4_;
								UnityEngine_Bounds.Expand(&__this_02.ab,0.02);
								__this_03 =  func_0x02600c80(System_Func<BoxCollider,_bool>_TypeInfo);
								method_00 = 0x0;
								System_Func<object,_bool>.ctor(__this_03,__this_02, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass19_0_<FloorFinishChecks>b__4__,null);
								bVar1 = System_Linq_Enumerable.Any<object>(source, __this_03,  Method_System_Linq_Enumerable_Any<BoxCollider>__);
								if (!bVar1) {
									fVar14 = (float)((int)fVar14 + 1);
									pSVar15 = this.log;
									pSVar3 = UnityEngine_Object.get_name(*ppUVar17);
									UnityEngine_Collider.get_bounds(auStack_100,*ppUVar17);
									position.y = (float)auStack_100._4_4_;
									position.x = (float)auStack_100._0_4_;
									position.z = fStack_f8;
									UVar31 = UnityEngine_Transform.InverseTransformPoint(root,position);
									fStack_f8 = UVar31.z;
									auStack_100._4_4_ = UVar31.y;
									auStack_100._0_4_ = UVar31.x;
									pIVar4 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_100);
									method_00 = 0x0;
									pSVar3 = System_String.Format("   {0} at {1}: top not level with a floor it touches",pSVar3,pIVar4);
									System_Text_StringBuilder.AppendLine(pSVar15,pSVar3);
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<BoxCollider>_Dispose__);
							iVar2 = __this_01._size;
							pSVar6 = func_0x02600adc(object___TypeInfo,5);
							auStack_100._0_4_ = __this_01._size;
							pIVar4 = func_0x02600b74(int_TypeInfo,auStack_100);
							if (pSVar6 != null) {
								if ((pIVar4 != null) && (lVar8 = func_0x02600b70(pIVar4,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) {
		LAB_02b6c7fc:
									uVar10 = func_0x02600cac();
									FUN_02600b5c(uVar10,0);
								}
								if ((int)pSVar6.Length != 0) {
									pSVar6[0] = pIVar4;
									func_0x026009b8(pSVar6.m_Items,pIVar4);
									if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar3 = "N. {0} new floor pieces ({1} thresholds, {2} fills, {3} trims), all flush with the floor they finish ({4} not)";
									pSVar16 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__19_1;
									if (pSVar16 == null) {
										if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar18 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
										pSVar16 =  func_0x02600c80(System_Func<BoxCollider,_bool>_TypeInfo);
										method_00 = 0x0;
										System_Func<object,_bool>.ctor(pSVar16,pWVar18, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<FloorFinishChecks>b__19_1__, 0x0);
										ppSVar9 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__19_1;
										*ppSVar9 = pSVar16;
										func_0x026009b8(ppSVar9,pSVar16);
									}
									auStack_100._0_4_ = System_Linq_Enumerable.Count<object>(__this_01, pSVar16,  Method_System_Linq_Enumerable_Count<BoxCollider>__);
									pIVar4 = func_0x02600b74(int_TypeInfo,auStack_100);
									if ((pIVar4 != null) && (lVar8 = func_0x02600b70(pIVar4,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
									if (1 < (uint)pSVar6.Length) {
										pSVar6[1] = pIVar4;
										func_0x026009b8(pSVar6.m_Items + 1,pIVar4);
										if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar16 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__19_2;
										if (pSVar16 == null) {
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pWVar18 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
											pSVar16 =  func_0x02600c80(System_Func<BoxCollider,_bool>_TypeInfo);
											method_00 = 0x0;
											System_Func<object,_bool>.ctor(pSVar16,pWVar18, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<FloorFinishChecks>b__19_2__,null);
											ppSVar9 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__19_2;
											*ppSVar9 = pSVar16;
											func_0x026009b8(ppSVar9,pSVar16);
										}
										auStack_100._0_4_ = System_Linq_Enumerable.Count<object>(__this_01, pSVar16,  Method_System_Linq_Enumerable_Count<BoxCollider>__);
										pIVar4 = func_0x02600b74(int_TypeInfo,auStack_100);
										if ((pIVar4 != null) && (lVar8 = func_0x02600b70(pIVar4,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
										if (2 < (uint)pSVar6.Length) {
											pSVar6[2] = pIVar4;
											func_0x026009b8(pSVar6.m_Items + 2,pIVar4);
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar16 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__19_3;
											if (pSVar16 == null) {
												if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar18 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
												pSVar16 =  func_0x02600c80(System_Func<BoxCollider,_bool>_TypeInfo);
												method_00 = 0x0;
												System_Func<object,_bool>.ctor(pSVar16,pWVar18, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<FloorFinishChecks>b__19_3__,null);
												ppSVar9 = &Wardraft_Dev_WinterMapSelfTest_<>c. __9__19_3;
												*ppSVar9 = pSVar16;
												func_0x026009b8(ppSVar9,pSVar16);
											}
											auStack_100._0_4_ = System_Linq_Enumerable.Count<object>(__this_01, pSVar16,  Method_System_Linq_Enumerable_Count<BoxCollider>__);
											pIVar4 = func_0x02600b74(int_TypeInfo,auStack_100);
											if ((pIVar4 != null) && (lVar8 = func_0x02600b70(pIVar4,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
											if (3 < (uint)pSVar6.Length) {
												pSVar6[3] = pIVar4;
												func_0x026009b8(pSVar6.m_Items + 3,pIVar4);
												auStack_118._0_4_ = fVar14;
												pIVar4 = func_0x02600b74(int_TypeInfo,auStack_118);
												if ((pIVar4 != null) && (lVar8 = func_0x02600b70(pIVar4,(((pSVar6.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02b6c7fc;
												if (4 < (uint)pSVar6.Length) {
													pSVar6[4] = pIVar4;
													func_0x026009b8(pSVar6.m_Items + 4,pIVar4);
													pSVar3 = System_String.Format(pSVar3,pSVar6);
													Wardraft_Dev_WinterMapSelfTest.Check(this,fVar14 == 0.0 && 0 < iVar2,pSVar3,method_00);
													return;
												}
											}
										}
									}
								}
		LAB_02b6c7ec:
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
			}
		}
		LAB_02b6c7f0:
		ThrowNullReferenceException();
	}

	private static bool SessionListsScene(NetworkRunner runner, string path)
	{
		long lVar1;
		bool bVar2;
		int buildIndex;
		System_ByReference_T__o SVar3;
		System_String_o *a;
		ulong uVar4;
		System_ReadOnlySpan_SceneRef__o SVar5;
		Fusion_SceneRef_o aFStack_110 [2];
		Fusion_NetworkSceneInfo_o aFStack_108 [16];
		long lStack_48;

		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(aFStack_108,0,0xc0);
		aFStack_110[0].RawValue = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(runner,null);
		if (!bVar2) {
			bVar2 = Fusion_NetworkRunner.TryGetSceneInfo(runner,aFStack_108);
			if (bVar2) {
				SVar5 = Fusion_NetworkSceneInfo.get_Scenes(aFStack_108);
				SVar3 = SVar5._pointer._value;
				if (0 < SVar5._length) {
					uVar4 = SVar5._8_8_ & 0xffffffff;
					do {
						aFStack_110[0].RawValue = *(uint *)SVar3._value;
						bVar2 = Fusion_SceneRef.get_IsIndex(aFStack_110);
						if (bVar2) {
							buildIndex = Fusion_SceneRef.get_AsIndex(aFStack_110);
							a = UnityEngine_SceneManagement_SceneUtility.GetScenePathByBuildIndex(buildIndex);
							bVar2 = System_String.op_Equality(a,path);
							if (bVar2) {
								bVar2 = true;
								goto LAB_02b6c9fc;
							}
						}
						uVar4 = uVar4 - 1;
						SVar3._value = SVar3._value + 4;
					} while (uVar4 != 0);
				}
			}
		}
		bVar2 = false;
		LAB_02b6c9fc:
		if (*(long *)(lVar1 + 0x28) == lStack_48) {
			return bVar2;
		}
		FUN_05699c00();
	}

	private static GameObject FindRoot(string name)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_GameObject_array *pUVar4;
		System_String_o *a;
		int index;
		UnityEngine_Object_o *this;
		uint uVar5;
		UnityEngine_SceneManagement_Scene_o aUStack_38 [2];

		index = 0;
		aUStack_38[0].m_Handle = 0;
		while( true ) {
			if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = UnityEngine_SceneManagement_SceneManager.get_sceneCount();
			if (iVar3 <= index) {
				return 0x0;
			}
			if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aUStack_38[0] = UnityEngine_SceneManagement_SceneManager.GetSceneAt(index);
			pUVar4 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(aUStack_38);
			if (pUVar4 == null) break;
			uVar1 = (uint)pUVar4.Length;
			if (0 < (int)uVar1) {
				uVar5 = 0;
				do {
					this = pUVar4[(int)uVar5];
					if (this == null) goto LAB_02b6cb40;
					a = UnityEngine_Object.get_name(this);
					bVar2 = System_String.op_Equality(a,name);
					if (bVar2) {
						return this;
					}
					uVar1 = (uint)pUVar4.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			index = index + 1;
		}
		LAB_02b6cb40:
		ThrowNullReferenceException();
	}

	private static int get_WorldMask()
	{
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar1;

		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Weapons_MuzzleCheckSettings.Get();
		if (pWVar1 != null) {
			return (pWVar1.worldLayers).m_Mask;
		}
		ThrowNullReferenceException();
	}

	private void SpawnChecks(MapDefinition map)
	{
		System_String_o *format;
		bool bVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass24_0_o *__this_00;
		Wardraft_Maps_MapDefinition_o **ppWVar4;
		System_Func_object__bool__o *__this_01;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Collections_Generic_List_object__o *__this_02;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Dev_WinterMapSelfTest_c *pWVar9;
		UnityEngine_Object_o *pUVar10;
		System_Object_array *args;
		long lVar11;
		undefined8 uVar12;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar13;
		float fVar14;
		System_Collections_Generic_List_SpawnPoint__o *pSVar15;
		System_Text_StringBuilder_o *__this_03;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		float fVar19;
		undefined4 uVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o d;
		UnityEngine_Vector3_o end;
		int iStack_150;
		undefined1 auStack_130 [8];
		float fStack_128;
		int iStack_124;
		UnityEngine_Object_o *pUStack_120;
		int iStack_118;
		float fStack_114;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		UnityEngine_RaycastHit_o UStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass24_0_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass24_0.ctor(__this_00);
		if (__this_00 != null) {
			ppWVar4 = &__this_00.map;
			*ppWVar4 = map;
			func_0x026009b8(ppWVar4,map);
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = Wardraft_Combat_SpawnPoint.All;
			__this_01 =  func_0x02600c80(System_Func<SpawnPoint,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass24_0_<SpawnChecks>b__0__, 0x0);
			source = System_Linq_Enumerable.Where<object>(pSVar15, __this_01, Method_System_Linq_Enumerable_Where<SpawnPoint>__);
			__this_02 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<SpawnPoint>__);
			pSVar15 = Wardraft_Combat_SpawnPoint.All;
			if ((pSVar15 != null) && (__this_02 != null)) {
				fVar14 = (float)pSVar15._size;
				fStack_114 = (float)__this_02._size;
				bVar1 = fVar14 == fStack_114;
				pIVar5 = func_0x02600b74(int_TypeInfo,&fStack_114);
				if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_SpawnPoint_TypeInfo);
				}
				pSVar15 = Wardraft_Combat_SpawnPoint.All;
				if (pSVar15 != null) {
					iStack_118 = pSVar15._size;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_118);
					method_00 = 0x0;
					pSVar7 = System_String.Format("B. {0} spawn points, all from Map_Winter (registered: {1})",pIVar5,pIVar6);
					if (this != null) {
						Wardraft_Dev_WinterMapSelfTest.Check(this,(int)fVar14 - 0xeU < 5 && bVar1,pSVar7,method_00);
						System_Collections_Generic_List<object>.GetEnumerator(auStack_130,__this_02,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
						fVar14 = 3.4028235e+38;
						iStack_150 = 0;
						SStack_c0._current = pUStack_120;
						do {
							bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__);
							pIVar5 = SStack_c0._current;
							if (!bVar1) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
								auStack_130._0_4_ = iStack_150;
								pIVar5 = func_0x02600b74(int_TypeInfo,auStack_130);
								pSVar7 = System_String.Format("B. every spawn point stands on the open ground (not a roof / the tower), has room to stand (0.35 m capsule to 1.9 m) and is inside the walls ({0} bad)",pIVar5);
								Wardraft_Dev_WinterMapSelfTest.Check(this,iStack_150 == 0,pSVar7,method_00);
								fStack_114 = fVar14;
								pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_114);
								pSVar7 = System_String.Format("B. spawn points spread out: closest pair {0:F1} m apart",pIVar5);
								Wardraft_Dev_WinterMapSelfTest.Check(this,8.0 <= fVar14,pSVar7,method_00);
								return;
							}
							pUVar8 = UnityEngine_Component.get_transform(SStack_c0._current);
							UVar24 = UnityEngine_Transform.get_position(pUVar8);
							fVar19 = UVar24.z;
							fVar17 = UVar24.y;
							fVar16 = UVar24.x;
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar22 = (pUVar13.upVector).x;
							fVar23 = (pUVar13.upVector).y;
							fVar21 = (pUVar13.upVector).z;
							if (cRam0000000005e09130 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09130 = '\x01';
								pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							UVar25 = pUVar13.downVector;
							pWVar9 = Wardraft_Dev_WinterMapSelfTest_TypeInfo;
							if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
								pWVar9 = func_0x02600b6c();
							}
							iVar3 = Wardraft_Dev_WinterMapSelfTest.get_WorldMask(pWVar9);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							origin.y = fVar17 + fVar23;
							origin.z = fVar19 + fVar21;
							origin.x = fVar16 + fVar22;
							method_00 = 0x0;
							uVar20 = 0;
							bVar1 = UnityEngine_Physics.Raycast(origin,UVar25,&UStack_f0,3.0,iVar3,1);
							if (bVar1) {
								UVar25 = UnityEngine_RaycastHit.get_point(&UStack_f0);
								uVar18 = 0;
								if ((0.05 <= ABS(UVar25.y - fVar17)) || (UVar25 = UnityEngine_RaycastHit.get_normal(&UStack_f0), UVar25.y <= 0.95)) goto LAB_02b6d0d4;
								UVar25 = UnityEngine_RaycastHit.get_point(&UStack_f0);
								if (*ppWVar4 == null) {
									ThrowNullReferenceException(UVar25.x,CONCAT44(uVar18,UVar25.y),CONCAT44(uVar20,UVar25.z));
								}
								if (0.05 <= ABS(UVar25.y - ((*ppWVar4).area).groundY)) goto LAB_02b6d0d4;
								pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_f0);
								pSVar7 = UnityEngine_Object.get_name(pUVar10);
								bVar1 = System_String.op_Equality(pSVar7,"Ground");
								if (bVar1) {
									bVar1 = true;
								}
								else {
									pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_f0);
									pSVar7 = UnityEngine_Object.get_name(pUVar10);
									bVar1 = System_String.op_Equality(pSVar7,"TileFloor");
								}
							}
							else {
		LAB_02b6d0d4:
								bVar1 = false;
							}
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar23 = (pUVar13.upVector).x;
							fVar22 = (pUVar13.upVector).y;
							fVar21 = (pUVar13.upVector).z;
							pWVar9 = Wardraft_Dev_WinterMapSelfTest_TypeInfo;
							if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
								pWVar9 = func_0x02600b6c();
							}
							iVar3 = Wardraft_Dev_WinterMapSelfTest.get_WorldMask(pWVar9);
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar25.x = fVar16 + fVar23 * 0.4;
							UVar25.y = fVar17 + fVar22 * 0.4;
							UVar25.z = fVar19 + fVar21 * 0.4;
							end.x = fVar16 + fVar23 * 1.9;
							end.y = fVar17 + fVar22 * 1.9;
							end.z = fVar19 + fVar21 * 1.9;
							bVar2 = UnityEngine_Physics.CheckCapsule(UVar25,end,0.35,iVar3,1);
							fVar21 = Wardraft_Maps_PlayableArea.DistanceToWall(&(*ppWVar4).area,UVar24);
							if ((bVar1 & ~bVar2 & 1U & 2.0 < fVar21) == 0) {
								__this_03 = this.log;
								iStack_150 = iStack_150 + 1;
								args = func_0x02600adc(object___TypeInfo,6);
								pSVar7 = UnityEngine_Object.get_name(pIVar5);
								args[0] = pSVar7;
								func_0x026009b8(args.m_Items,pSVar7);
								auStack_130._0_4_ = fVar16;
								auStack_130._4_4_ = fVar17;
								fStack_128 = fVar19;
								pIVar6 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_130);
								args[1] = pIVar6;
								func_0x026009b8(args.m_Items + 1,pIVar6);
								fStack_114 = (float)CONCAT31(fStack_114._1_3_,bVar1);
								pIVar6 = func_0x02600b74(bool_TypeInfo,&fStack_114);
								args[2] = pIVar6;
								func_0x026009b8(args.m_Items + 2,pIVar6);
								pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_f0);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
								format = "   {0} at {1}: ground {2} (hit {3}), clear {4}, inside {5}";
								pSVar7 = "-";
								if (bVar1) {
									pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_f0);
									pSVar7 = UnityEngine_Object.get_name(pUVar10);
								}
								args[3] = pSVar7;
								func_0x026009b8(args.m_Items + 3,pSVar7);
								auStack_130._0_4_ = CONCAT31(auStack_130._1_3_,~bVar2) & 0xffffff01;
								pIVar6 = func_0x02600b74(bool_TypeInfo,auStack_130);
								args[4] = pIVar6;
								func_0x026009b8(args.m_Items + 4,pIVar6);
								fStack_114 = (float)CONCAT31(fStack_114._1_3_,2.0 < fVar21);
								pIVar6 = func_0x02600b74(bool_TypeInfo,&fStack_114);
								args[5] = pIVar6;
								func_0x026009b8(args.m_Items + 5,pIVar6);
								pSVar7 = System_String.Format(format,args);
								System_Text_StringBuilder.AppendLine(__this_03,pSVar7);
							}
							System_Collections_Generic_List<object>.GetEnumerator(auStack_130,__this_02,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
							SStack_110._version = iStack_124;
							SStack_110._index = (int)fStack_128;
							SStack_110._list =  CONCAT44(auStack_130._4_4_,auStack_130._0_4_);
							SStack_110._current = pUStack_120;
							while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__), pIVar6 = SStack_110._current, bVar1) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pIVar6,pIVar5);
								if (bVar1) {
									pUVar8 = UnityEngine_Component.get_transform(pIVar6);
									UVar24 = UnityEngine_Transform.get_position(pUVar8);
									pWVar9 = Wardraft_Dev_WinterMapSelfTest_TypeInfo;
									if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
										pWVar9 = func_0x02600b6c();
									}
									d.x = UVar24.x - fVar16;
									d.y = UVar24.y - fVar17;
									d.z = UVar24.z - fVar19;
									fVar21 = Wardraft_Dev_WinterMapSelfTest.Flat(d,pWVar9);
									if (fVar21 <= fVar14) {
										fVar14 = fVar21;
									}
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
						} while( true );
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WinterMapSelfTest.<GunSpotChecks>d__25))]
	private IEnumerator GunSpotChecks(MapDefinition map)
	{
		Wardraft_Dev_WinterMapSelfTest__GunSpotChecks_d__25_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<GunSpotChecks>d__25_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<GunSpotChecks>d__25.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.map = map;
			func_0x026009b8(&__this_00.map,map);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static string PrefabName(string key)
	{
		bool bVar1;
		int index;
		Wardraft_Network_Items_ItemPrefabLibrary_o *this;
		System_String_o *pSVar2;
		UnityEngine_Object_o *x;

		this = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		x = 0x0;
		if (bVar1) {
			if (this == null) goto LAB_02b6da5c;
			index = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(this,key);
			x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(this,index);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return key;
		}
		if (x != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1afe8 == (code *)0x0) {
				pcRam0000000005e1afe8 = (code *)func_0x026009d0(&UNK_0116157f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			pSVar2 = (*pcRam0000000005e1afe8)(x);
			return pSVar2;
		}
		LAB_02b6da5c:
		ThrowNullReferenceException();
	}

	public static bool MovingDoorPart(Transform t)
	{
		uint uVar1;
		bool bVar2;
		byte bVar3;
		System_Object_array *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		char *pcVar6;
		ulong uVar7;
		UnityEngine_Object_o *pUVar8;
		Il2CppClass *pIVar9;
		uint uVar10;
		Il2CppObject *pIVar11;
		void *pvVar12;
		ulong uVar13;

		if ((t != null) && (pSVar4 = UnityEngine_Component.GetComponentsInParent<object>(t,true,  Method_UnityEngine_Component_GetComponentsInParent<RollDoor>__), pSVar4 != null)) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar10 = 0;
				do {
					if (uVar1 <= uVar10) {
		LAB_02b6dd20:
						ThrowIndexOutOfRangeException();
					}
					pIVar11 = pSVar4[(int)uVar10];
					if (pIVar11 == null) goto LAB_02b6dd24;
					pUVar8 = pIVar11[9].monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
					if (bVar2) {
						if (pIVar11[9].monitor == null) goto LAB_02b6dd24;
						pUVar5 = UnityEngine_Component.get_transform(pIVar11[9].monitor);
						bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar5);
						if (bVar2) {
							return true;
						}
					}
					pIVar9 = pIVar11[10].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pIVar9,null);
					if (bVar2) {
						if (pIVar11[10].klass == null) goto LAB_02b6dd24;
						pUVar5 = UnityEngine_Component.get_transform(pIVar11[10].klass);
						bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar5);
						if (bVar2) {
							return true;
						}
					}
					pIVar9 = pIVar11[0xb].klass;
					if (pIVar9 == null) goto LAB_02b6dd24;
					pcVar6 = (pIVar9._1).namespaze;
					if (0 < (int)pcVar6) {
						uVar13 = 0;
						uVar7 = (ulong)pcVar6 & 0xffffffff;
						do {
							if (uVar7 <= uVar13) goto LAB_02b6dd20;
							pUVar8 = (&(pIVar9._1).byval_arg.data)[uVar13];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (bVar2) {
								if (pUVar8 == null) goto LAB_02b6dd24;
								pUVar5 = UnityEngine_Component.get_transform(pUVar8);
								bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar5);
								if (bVar2) {
									return true;
								}
							}
							uVar1 = *(uint *)&(pIVar9._1).namespaze;
							uVar7 = (ulong)uVar1;
							uVar13 = uVar13 + 1;
						} while ((long)uVar13 < (long)(int)uVar1);
					}
					pvVar12 = pIVar11[10].monitor;
					if (pvVar12 == (void *)0x0) goto LAB_02b6dd24;
					if (0 < (int)*(ulong *)((long)pvVar12 + 0x18)) {
						uVar13 = 0;
						uVar7 = *(ulong *)((long)pvVar12 + 0x18) & 0xffffffff;
						do {
							if (uVar7 <= uVar13) goto LAB_02b6dd20;
							pUVar8 = *(UnityEngine_Object_o **)((long)pvVar12 + uVar13 * 8 + 0x20);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (bVar2) {
								if (pUVar8 == null) goto LAB_02b6dd24;
								pUVar5 = UnityEngine_Component.get_transform(pUVar8);
								bVar2 = UnityEngine_Transform.IsChildOf(t,pUVar5);
								if (bVar2) {
									return true;
								}
							}
							uVar7 = (ulong)*(uint *)((long)pvVar12 + 0x18);
							uVar13 = uVar13 + 1;
						} while ((long)uVar13 < (long)(int)*(uint *)((long)pvVar12 + 0x18));
					}
					uVar1 = (uint)pSVar4.Length;
					uVar10 = uVar10 + 1;
				} while ((int)uVar10 < (int)uVar1);
			}
			pIVar11 = UnityEngine_Component.GetComponentInParent<object>(t,true,  Method_UnityEngine_Component_GetComponentInParent<DoorButton>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = FUN_0546718c(pIVar11,0);
			return (bool)(~bVar3 & 1);
		}
		LAB_02b6dd24:
		ThrowNullReferenceException();
	}

	private void ClimbableChecks(MapDefinition map)
	{
		float fVar1;
		float fVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *parent;
		System_Object_array *pSVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_GameObject_o *pUVar8;
		System_String_o *str1;
		System_String_o *str3;
		System_String_o *pSVar9;
		long lVar10;
		System_String_o *pSVar11;
		Il2CppObject *pIVar12;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar14;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar15;
		uint uVar16;
		ulong uVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		GorillaLocomotion_Player_o *pGVar19;
		int iVar20;
		uint uVar21;
		byte bVar22;
		UnityEngine_Object_o *pUVar23;
		System_Text_StringBuilder_o *__this_00;
		int iVar24;
		ulong uVar25;
		float *pfVar26;
		float fVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		UnityEngine_Vector3_o UVar36;
		int iStack_bc;
		int iStack_ac;
		UnityEngine_Bounds_o UStack_a8;
		int iStack_88;
		int iStack_84;
		UnityEngine_Vector3_o position;

		if ((map != null) && (pUVar5 = UnityEngine_Component.get_transform(map), pUVar5 != null)) {
			parent = UnityEngine_Transform.Find(pUVar5,"Boundary");
			pSVar11 = "";
			pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar5,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			if (pSVar6 != null) {
				uVar16 = (uint)pSVar6.Length;
				if ((int)uVar16 < 1) {
					iVar20 = 0;
					iStack_bc = 0;
					fVar28 = 3.4028235e+38;
				}
				else {
					iStack_bc = 0;
					uVar21 = 0;
					iVar20 = 0;
					fVar28 = 3.4028235e+38;
					do {
						if (uVar16 <= uVar21) goto LAB_02b6ea54;
						pUVar23 = pSVar6[(int)uVar21];
						if (pUVar23 == null) goto LAB_02b6ea50;
						bVar22 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
						if (((pUVar23.klass._2).naturalAligment < bVar22) || ((pUVar23.klass._2).typeHierarchy[(ulong)bVar22 - 1] != UnityEngine_BoxCollider_TypeInfo)) {
							iVar20 = iVar20 + 1;
						}
						pUVar7 =  UnityEngine_Component.GetComponent<object>(pUVar23,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
						if (bVar3) {
							pUVar8 = UnityEngine_Component.get_gameObject(pUVar23);
							if (pUVar8 == null) goto LAB_02b6ea50;
							bVar3 = UnityEngine_GameObject.get_isStatic(pUVar8);
							if (!bVar3) {
								pUVar5 = UnityEngine_Component.get_transform(pUVar23);
								pMVar15 = extraout_x1;
								if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
									pMVar15 = extraout_x1_00;
								}
								bVar3 = Wardraft_Dev_WinterMapSelfTest.MovingDoorPart(pUVar5,pMVar15);
								if ((!bVar3) && (iStack_bc = iStack_bc + 1, iStack_bc < 6)) {
									__this_00 = this.log;
									pUVar5 = UnityEngine_Component.get_transform(pUVar23);
									if (pUVar5 == null) goto LAB_02b6ea50;
									pUVar5 = UnityEngine_Transform.get_parent(pUVar5);
									pSVar9 = "   not static: ";
									if (pUVar5 == null) {
										str1 = 0x0;
									}
									else {
										if (pUVar5 == null) goto LAB_02b6ea50;
										str1 = UnityEngine_Object.get_name(pUVar5);
									}
									str3 = UnityEngine_Object.get_name(pUVar23);
									pSVar9 = System_String.Concat(pSVar9,str1,"/",str3);
									if (__this_00 == null) goto LAB_02b6ea50;
									System_Text_StringBuilder.AppendLine(__this_00,pSVar9);
								}
							}
						}
						pSVar9 = UnityEngine_Object.get_name(pUVar23);
						bVar3 = System_String.op_Equality(pSVar9,"Ground");
						if (!bVar3) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(parent,null);
							if (bVar3) {
								pUVar5 = UnityEngine_Component.get_transform(pUVar23);
								if (pUVar5 == null) goto LAB_02b6ea50;
								bVar3 = UnityEngine_Transform.IsChildOf(pUVar5,parent);
								if (bVar3) goto LAB_02b6e2b8;
							}
							pSVar9 = UnityEngine_Object.get_name(pUVar23);
							if (pSVar9 == null) goto LAB_02b6ea50;
							bVar3 = System_String.StartsWith(pSVar9,"Rock_Out");
							if (!bVar3) {
								UnityEngine_Collider.get_bounds(&UStack_a8,pUVar23);
								fVar2 = UStack_a8.m_Extents.z;
								fVar1 = UStack_a8.m_Extents.x;
								fVar31 = UStack_a8.m_Center.z;
								fVar33 = UStack_a8.m_Center.x;
								lVar10 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
								if (lVar10 == 0) goto LAB_02b6ea50;
								uVar16 = (uint)*(ulong *)(lVar10 + 0x18);
								if (uVar16 == 0) goto LAB_02b6ea54;
								fVar32 = fVar33 - fVar1;
								fVar27 = fVar31 - fVar2;
								*(undefined4 *)(lVar10 + 0x24) = 0;
								*(float *)(lVar10 + 0x20) = fVar32;
								*(float *)(lVar10 + 0x28) = fVar27;
								if (uVar16 == 1) goto LAB_02b6ea54;
								fVar31 = fVar31 + fVar2;
								*(float *)(lVar10 + 0x2c) = fVar32;
								*(undefined4 *)(lVar10 + 0x30) = 0;
								*(float *)(lVar10 + 0x34) = fVar31;
								if (uVar16 < 3) goto LAB_02b6ea54;
								fVar33 = fVar33 + fVar1;
								*(undefined4 *)(lVar10 + 0x3c) = 0;
								*(float *)(lVar10 + 0x38) = fVar33;
								*(float *)(lVar10 + 0x40) = fVar27;
								if (uVar16 == 3) goto LAB_02b6ea54;
								*(float *)(lVar10 + 0x44) = fVar33;
								*(undefined4 *)(lVar10 + 0x48) = 0;
								*(float *)(lVar10 + 0x4c) = fVar31;
								if (0 < (int)uVar16) {
									uVar25 = 0;
									uVar17 = *(ulong *)(lVar10 + 0x18) & 0xffffffff;
									pfVar26 = (float *)(lVar10 + 0x28);
									do {
										if (uVar17 <= uVar25) goto LAB_02b6ea54;
										UVar36.z = *pfVar26;
										UVar36.x = pfVar26[-2];
										UVar36.y = pfVar26[-1];
										fVar33 = Wardraft_Maps_PlayableArea.DistanceToWall(&map.area,UVar36);
										if (fVar33 < fVar28) {
											pUVar5 = UnityEngine_Component.get_transform(pUVar23);
											if ((pUVar5 == null) || (pUVar5 = UnityEngine_Transform.get_parent(pUVar5), pUVar5 == null)) goto LAB_02b6ea50;
											pSVar11 = UnityEngine_Object.get_name(pUVar5);
											pSVar9 = UnityEngine_Object.get_name(pUVar23);
											pSVar11 = System_String.Concat(pSVar11,"/",pSVar9);
											fVar28 = fVar33;
										}
										uVar17 = (ulong)*(uint *)(lVar10 + 0x18);
										uVar25 = uVar25 + 1;
										pfVar26 = pfVar26 + 3;
									} while ((long)uVar25 < (long)(int)*(uint *)(lVar10 + 0x18));
								}
							}
						}
		LAB_02b6e2b8:
						uVar16 = (uint)pSVar6.Length;
						uVar21 = uVar21 + 1;
					} while ((int)uVar21 < (int)uVar16);
				}
				UStack_a8.m_Center.x = fVar28;
				pIVar12 = func_0x02600b74(float_TypeInfo,&UStack_a8);
				pMVar15 = 0x0;
				pSVar11 = System_String.Format("D. nothing climbable within 3 m of the outer wall: closest piece {0} at {1:F2} m",pSVar11,pIVar12);
				Wardraft_Dev_WinterMapSelfTest.Check(this,3.0 <= fVar28,pSVar11,pMVar15);
				iStack_84 = iVar20;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_84);
				pSVar11 = System_String.Format("D. box colliders only ({0} other colliders)",pIVar12);
				Wardraft_Dev_WinterMapSelfTest.Check(this,iVar20 == 0,pSVar11,pMVar15);
				iStack_88 = iStack_bc;
				pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_88);
				pSVar11 = System_String.Format("D. every visible piece is marked Static ({0} not)",pIVar12);
				Wardraft_Dev_WinterMapSelfTest.Check(this,iStack_bc == 0,pSVar11,pMVar15);
				if ((parent != null) && (pSVar6 = UnityEngine_Component.GetComponentsInChildren<object>(parent,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar6 != null)) {
					uVar16 = (uint)pSVar6.Length;
					if ((int)uVar16 < 1) {
						iStack_bc = 0;
						iVar20 = 0;
						iVar24 = 0;
					}
					else {
						iStack_bc = 0;
						uVar21 = 0;
						iVar24 = 0;
						iVar20 = 0;
						do {
							if (uVar16 <= uVar21) goto LAB_02b6ea54;
							pUVar23 = pSVar6[(int)uVar21];
							if (pUVar23 == null) goto LAB_02b6ea50;
							UnityEngine_Collider.get_bounds(&UStack_a8,pUVar23);
							fVar33 = UStack_a8.m_Extents.y;
							fVar28 = UStack_a8.m_Center.y;
							fVar31 = (map.area).groundY;
							pSVar11 = UnityEngine_Object.get_name(pUVar23);
							if (pSVar11 == null) goto LAB_02b6ea50;
							fVar31 = (fVar28 + fVar33) - fVar31;
							bVar3 = System_String.StartsWith(pSVar11,"OuterWall_Fence");
							if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(pUVar23), !bVar3)) {
								pUVar8 = UnityEngine_Component.get_gameObject(pUVar23);
								if (pUVar8 == null) goto LAB_02b6ea50;
								iVar4 = UnityEngine_GameObject.get_layer(pUVar8);
								if (iVar4 == 0) {
									pUVar5 = UnityEngine_Component.get_transform(map);
									pMVar14 = extraout_x1_01;
									if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
										pMVar14 = extraout_x1_02;
									}
									fVar28 = Wardraft_Dev_WinterMapSelfTest.WinterWallTop(pUVar5,pMVar14);
									if (ABS(fVar31 - fVar28) < 0.05) {
										uVar34 = (map.area).center.x;
										uVar35 = (map.area).center.y;
										fVar28 = (map.area).center.z;
										pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
										uVar29 = (pUVar18.upVector).x;
										uVar30 = (pUVar18.upVector).y;
										fVar33 = (pUVar18.upVector).z;
										position.x = (float)uVar34 + (float)uVar29 + (float)uVar29;
										position.z = fVar28 + fVar33 + fVar33;
										position.y = (float)uVar35 + (float)uVar30 + (float)uVar30;
										UVar36 = UnityEngine_Collider.ClosestPoint(pUVar23,position);
										fVar28 = Wardraft_Maps_PlayableArea.DistanceToWall(&map.area,UVar36);
										if (ABS(fVar28) < 0.01) {
											iStack_bc = iStack_bc + 1;
										}
									}
								}
							}
							pUVar7 =  UnityEngine_Component.GetComponent<object>(pUVar23,  Method_UnityEngine_Component_GetComponent<BarbedWireZone>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(pUVar23), bVar3)) {
								pUVar8 = UnityEngine_Component.get_gameObject(pUVar23);
								if (pUVar8 == null) goto LAB_02b6ea50;
								iVar4 = UnityEngine_GameObject.get_layer(pUVar8);
								if (iVar4 == 0xf) {
									iVar20 = iVar20 + 1;
								}
							}
							pSVar11 = UnityEngine_Object.get_name(pUVar23);
							if (pSVar11 == null) goto LAB_02b6ea50;
							bVar3 = System_String.StartsWith(pSVar11,"Barrier");
							if ((bVar3) && (bVar3 = UnityEngine_Collider.get_isTrigger(pUVar23), bVar3)) {
								pUVar7 =  UnityEngine_Component.GetComponent<object>(pUVar23,  Method_UnityEngine_Component_GetComponent<Renderer>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
								if ((79.0 <= fVar31) && (bVar3)) {
									pUVar8 = UnityEngine_Component.get_gameObject(pUVar23);
									if (pUVar8 == null) goto LAB_02b6ea50;
									iVar4 = UnityEngine_GameObject.get_layer(pUVar8);
									if (iVar4 == 0xf) {
										iVar24 = iVar24 + 1;
									}
								}
							}
							uVar16 = (uint)pSVar6.Length;
							uVar21 = uVar21 + 1;
						} while ((int)uVar21 < (int)uVar16);
					}
					iVar4 = 0;
					bVar22 = 1;
					do {
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Physics.GetIgnoreLayerCollision(0xf,iVar4);
						iVar4 = iVar4 + 1;
						bVar22 = bVar22 & bVar3;
					} while (iVar4 != 0x20);
					pGVar19 = GorillaLocomotion_Player._instance;
					if (pGVar19 != null) {
						fVar28 = (float)UnityEngine_LayerMask.get_value(&pGVar19.locomotionEnabledLayers);
						pSVar6 = func_0x02600adc(object___TypeInfo,4);
						pUVar5 = UnityEngine_Component.get_transform(map);
						pMVar14 = extraout_x1_03;
						if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
							pMVar14 = extraout_x1_04;
						}
						UStack_a8.m_Center.x = Wardraft_Dev_WinterMapSelfTest.WinterWallTop(pUVar5,pMVar14);
						pIVar12 = func_0x02600b74(float_TypeInfo,&UStack_a8);
						if (pSVar6 != null) {
							if ((pIVar12 != null) && (lVar10 = func_0x02600b70(pIVar12,(((pSVar6.obj).klass)._1).element_class), lVar10 == 0)) {
		LAB_02b6ea58:
								uVar13 = func_0x02600cac();
								FUN_02600b5c(uVar13,0);
							}
							if ((int)pSVar6.Length != 0) {
								pSVar6[0] = pIVar12;
								func_0x026009b8(pSVar6.m_Items,pIVar12);
								iStack_84 = iStack_bc;
								pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_84);
								if ((pIVar12 != null) && (lVar10 = func_0x02600b70(pIVar12,(((pSVar6.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02b6ea58;
								if (1 < (uint)pSVar6.Length) {
									pSVar6[1] = pIVar12;
									func_0x026009b8(pSVar6.m_Items + 1,pIVar12);
									iStack_88 = iVar20;
									pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_88);
									if ((pIVar12 != null) && (lVar10 = func_0x02600b70(pIVar12,(((pSVar6.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02b6ea58;
									if (2 < (uint)pSVar6.Length) {
										pSVar6[2] = pIVar12;
										func_0x026009b8(pSVar6.m_Items + 2,pIVar12);
										iStack_ac = iVar24;
										pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_ac);
										if ((pIVar12 != null) && (lVar10 = func_0x02600b70(pIVar12,(((pSVar6.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02b6ea58;
										if (3 < (uint)pSVar6.Length) {
											pSVar6[3] = pIVar12;
											func_0x026009b8(pSVar6.m_Items + 3,pIVar12);
											pSVar11 = System_String.Format("D. boundary: 4 fence sides {0:F1} m high with their climbable face ON the inner wall line ({1}), 4 barbed wire zones ({2}), 4 invisible barriers to 80 m ({3})",pSVar6);
											if (this != null) {
												Wardraft_Dev_WinterMapSelfTest.Check(this,iStack_bc == 4 && (iVar24 == 4 && iVar20 == 4),pSVar11, pMVar15);
												pSVar11 = UnityEngine_LayerMask.LayerToName(0xf);
												UStack_a8.m_Center.x = fVar28;
												pIVar12 = func_0x02600b74(int_TypeInfo,&UStack_a8);
												pMVar15 = 0x0;
												pSVar11 = System_String.Format("D. barrier layer '{0}' collides with nothing and is NOT in the locomotion mask ({1}) = hands can't touch it (locomotion unchanged)",pSVar11,pIVar12);
												Wardraft_Dev_WinterMapSelfTest.Check(this,(bool)(bVar22 & ((uint)fVar28 & 0x8000) == 0),pSVar11, pMVar15);
												pUVar23 =  UnityEngine_Component.GetComponent<object>(parent,  Method_UnityEngine_Component_GetComponent<BoundaryBarrierZone>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar3 = UnityEngine_Object.op_Inequality(pUVar23,null);
												if (bVar3) {
													pUVar23 =  UnityEngine_Component.GetComponent<object>(parent,  Method_UnityEngine_Component_GetComponent<BarbedWireHazard>__);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar3 = UnityEngine_Object.op_Inequality(pUVar23,null);
												}
												else {
													bVar3 = false;
												}
												Wardraft_Dev_WinterMapSelfTest.Check(this,bVar3,"D. barrier put-back zone + barbed wire hazard on the boundary",pMVar15);
												return;
											}
											goto LAB_02b6ea50;
										}
									}
								}
							}
		LAB_02b6ea54:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02b6ea50:
		ThrowNullReferenceException();
	}

	private void LayoutRuleChecks(MapDefinition map)
	{
		System_ValueTuple_object__object__o item;
		UnityEngine_Vector3_o start;
		undefined1 auVar1 [4];
		UnityEngine_Collider_o *__this_00;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		float fVar6;
		int layerMask;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass29_0_o *__this_01;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		System_Object_array *pSVar9;
		System_Func_object__bool__o *pSVar10;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar11;
		System_Func_Transform__string__o **ppSVar12;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar13;
		System_Collections_Generic_List_TSource__o *source;
		Il2CppObject *pIVar14;
		Il2CppObject *pIVar15;
		System_String_o *pSVar16;
		long lVar17;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_Func_Collider__bool__o **ppSVar18;
		System_Collections_Generic_List_T__o *__this_02;
		System_String_o *pSVar19;
		System_Collections_Generic_List_Vector3__o *__this_03;
		System_Collections_Generic_List_SpawnPoint__o *__this_04;
		System_Collections_Generic_List_LootSpawnPoint__o *pSVar20;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass29_1_o *__this_05;
		System_Func_LootSpawnPoint__bool__o **ppSVar21;
		System_Func_LootSpawnPoint__string__o **ppSVar22;
		System_Collections_Generic_List_string__o *pSVar23;
		MethodInfo *pMVar24;
		uint uVar25;
		long lVar26;
		UnityEngine_Vector3_StaticFields *pUVar27;
		System_Object_array *pSVar28;
		float *pfVar29;
		UnityEngine_Vector3_array *pUVar30;
		Wardraft_Maps_MapDefinition_o **ppWVar31;
		System_Collections_Generic_List_string__o **ppSVar32;
		System_Func_LootSpawnPoint__bool__o *__this_06;
		System_Func_LootSpawnPoint__string__o *__this_07;
		System_Func_Transform__string__o *__this_08;
		System_Func_Collider__bool__o *__this_09;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar33;
		System_Text_StringBuilder_o *pSVar34;
		UnityEngine_Object_o *pUVar35;
		UnityEngine_Collider_o **ppUVar36;
		uint uVar37;
		float fVar38;
		double dVar39;
		float fVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector3_o end;
		int iStack_1b4;
		int iStack_17c;
		undefined1 auStack_178 [4];
		float fStack_174;
		float fStack_170;
		float fStack_16c;
		float fStack_168;
		float fStack_164;
		UnityEngine_Collider_o *pUStack_160;
		int iStack_154;
		UnityEngine_RaycastHit_o UStack_150;
		undefined1 auStack_120 [16];
		float fStack_110;
		float fStack_10c;
		float fStack_108;
		undefined4 uStack_104;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		UnityEngine_Collider_o *pUStack_a8;

		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		SStack_100._list = 0x0;
		SStack_100._index = 0;
		SStack_100._version = 0;
		SStack_100._current = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._list = 0x0;
		pUStack_a8 = 0x0;
		SStack_c0._current = 0x0;
		auStack_120._8_4_ = 0;
		auStack_120._12_4_ = 0;
		auStack_120._0_8_ = 0x0;
		fStack_108 = 0.0;
		uStack_104 = 0;
		fStack_110 = 0.0;
		fStack_10c = 0.0;
		UStack_150.m_UV.y = 0.0;
		UStack_150.m_Collider = 0;
		UStack_150.m_UV.x = 0.0;
		UStack_150.m_Point.z = 0.0;
		UStack_150.m_Normal.x = 0.0;
		UStack_150.m_Point.x = 0.0;
		UStack_150.m_Point.y = 0.0;
		UStack_150.m_FaceID = 0;
		UStack_150.m_Distance = 0.0;
		UStack_150.m_Normal.y = 0.0;
		UStack_150.m_Normal.z = 0.0;
		__this_01 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0.ctor(__this_01);
		if (__this_01 != null) {
			ppWVar31 = &__this_01.map;
			*ppWVar31 = map;
			func_0x026009b8(ppWVar31,map);
			if ((*ppWVar31 != null) && (pUVar7 = UnityEngine_Component.get_transform(*ppWVar31), pUVar7 != null)) {
				pUVar8 = UnityEngine_Transform.Find(pUVar7,"Catwalks");
				__this_01.catwalkGroup = pUVar8;
				func_0x026009b8();
				pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
				pSVar10 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar10,__this_01, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0_<LayoutRuleChecks>b__1__,null);
				pSVar11 = System_Linq_Enumerable.Where<object>(pSVar9, pSVar10, Method_System_Linq_Enumerable_Where<Transform>__);
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				__this_08 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__29_2;
				if (__this_08 == null) {
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
					}
					pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
					__this_08 =  func_0x02600c80(System_Func<Transform,_string>_TypeInfo);
					System_Func<object,_object>.ctor(__this_08,pWVar33, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<LayoutRuleChecks>b__29_2__, 0x0);
					ppSVar12 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__29_2;
					*ppSVar12 = __this_08;
					func_0x026009b8(ppSVar12,__this_08);
				}
				pSVar13 = System_Linq_Enumerable.Select<object,_object>(pSVar11,__this_08,  Method_System_Linq_Enumerable_Select<Transform,_string>__);
				source = System_Linq_Enumerable.ToList<object>(pSVar13, Method_System_Linq_Enumerable_ToList<string>__);
				pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
				pSVar10 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar10,__this_01, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0_<LayoutRuleChecks>b__3__,null);
				iVar5 = System_Linq_Enumerable.Count<object>(pSVar9, pSVar10, Method_System_Linq_Enumerable_Count<Transform>__);
				pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
				pSVar10 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar10,__this_01, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0_<LayoutRuleChecks>b__4__,null);
				fVar6 = (float)System_Linq_Enumerable.Count<object>(pSVar9, pSVar10,  Method_System_Linq_Enumerable_Count<Transform>__);
				auStack_178 = (undefined1  [4])fVar6;
				pIVar14 = func_0x02600b74(int_TypeInfo,auStack_178);
				iStack_154 = iVar5;
				pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_154);
				pSVar16 = System_String.Format("H. {0} objects tagged {1}, all inside Catwalks ({2} elsewhere)",pIVar14,"CatwalkRamp", pIVar15);
				if (this != null) {
					Wardraft_Dev_WinterMapSelfTest.Check(this,iVar5 == 0 && 0 < (int)fVar6,pSVar16,pIVar15);
					pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_Component_GetComponentsInChildren<BoxCollider>__);
					if (pSVar9 != null) {
						uVar25 = (uint)pSVar9.Length;
						if ((int)uVar25 < 1) {
							iVar5 = 0;
						}
						else {
							uVar37 = 0;
							iVar5 = 0;
							do {
								if (uVar25 <= uVar37) goto LAB_02b70a64;
								pUVar35 = pSVar9[(int)uVar37];
								if (pUVar35 == null) goto LAB_02b70a60;
								bVar2 = UnityEngine_Collider.get_isTrigger(pUVar35);
								if (!bVar2) {
									pUVar8 = UnityEngine_Component.get_transform(pUVar35);
									bVar2 = Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0.<LayoutRuleChecks>g__Ramp_0(__this_01,pUVar8);
									if (!bVar2) {
										pUVar8 = UnityEngine_Component.get_transform(pUVar35);
										if (pUVar8 == null) goto LAB_02b70a60;
										UVar48 = UnityEngine_Transform.get_up(pUVar8);
										fVar43 = UVar48.z;
										fVar40 = UVar48.y;
										fVar6 = UVar48.x;
										pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar46 = (pUVar27.upVector).x;
										fVar44 = (pUVar27.upVector).y;
										fVar47 = (pUVar27.upVector).z;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar38 = SQRT((fVar43 * fVar43 + fVar6 * fVar6 + fVar40 * fVar40) * (fVar47 * fVar47 + fVar46 * fVar46 + fVar44 * fVar44));
										fVar45 = 0.0;
										if (1e-15 <= fVar38) {
											fVar38 = (fVar43 * fVar47 + fVar6 * fVar46 + fVar40 * fVar44) / fVar38;
											if (fVar38 < -1.0) {
												fVar38 = -1.0;
											}
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											dVar39 = (double)FUN_05699c10((double)fVar38);
											fVar45 = (float)dVar39 * 57.29578;
										}
										lVar17 = func_0x02600adc(float___TypeInfo,3);
										if (lVar17 == 0) goto LAB_02b70a60;
										if (*(int *)(lVar17 + 0x18) == 0) goto LAB_02b70a64;
										*(float *)(lVar17 + 0x20) = fVar45;
										pUVar8 = UnityEngine_Component.get_transform(pUVar35);
										if (pUVar8 == null) goto LAB_02b70a60;
										UVar48 = UnityEngine_Transform.get_forward(pUVar8);
										fVar43 = UVar48.z;
										fVar40 = UVar48.y;
										fVar6 = UVar48.x;
										pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar46 = (pUVar27.upVector).x;
										fVar44 = (pUVar27.upVector).y;
										fVar47 = (pUVar27.upVector).z;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar38 = SQRT((fVar43 * fVar43 + fVar6 * fVar6 + fVar40 * fVar40) * (fVar47 * fVar47 + fVar46 * fVar46 + fVar44 * fVar44));
										fVar45 = 0.0;
										if (1e-15 <= fVar38) {
											fVar38 = (fVar43 * fVar47 + fVar6 * fVar46 + fVar40 * fVar44) / fVar38;
											if (fVar38 < -1.0) {
												fVar38 = -1.0;
											}
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											dVar39 = (double)FUN_05699c10((double)fVar38);
											fVar45 = (float)dVar39 * 57.29578;
										}
										if (*(uint *)(lVar17 + 0x18) < 2) goto LAB_02b70a64;
										*(float *)(lVar17 + 0x24) = fVar45;
										pUVar8 = UnityEngine_Component.get_transform(pUVar35);
										if (pUVar8 == null) goto LAB_02b70a60;
										UVar48 = UnityEngine_Transform.get_right(pUVar8);
										fVar43 = UVar48.z;
										fVar40 = UVar48.y;
										fVar6 = UVar48.x;
										pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar46 = (pUVar27.upVector).x;
										fVar44 = (pUVar27.upVector).y;
										fVar47 = (pUVar27.upVector).z;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar38 = SQRT((fVar43 * fVar43 + fVar6 * fVar6 + fVar40 * fVar40) * (fVar47 * fVar47 + fVar46 * fVar46 + fVar44 * fVar44));
										fVar45 = 0.0;
										if (1e-15 <= fVar38) {
											fVar38 = (fVar43 * fVar47 + fVar6 * fVar46 + fVar40 * fVar44) / fVar38;
											if (fVar38 < -1.0) {
												fVar38 = -1.0;
											}
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											dVar39 = (double)FUN_05699c10((double)fVar38);
											fVar45 = (float)dVar39 * 57.29578;
										}
										uVar25 = (uint)*(ulong *)(lVar17 + 0x18);
										if (uVar25 < 3) goto LAB_02b70a64;
										fVar6 = *(float *)(lVar17 + 0x20);
										*(float *)(lVar17 + 0x28) = fVar45;
										if (1 < (int)uVar25) {
											lVar26 = (*(ulong *)(lVar17 + 0x18) & 0xffffffff) - 1;
											pfVar29 = (float *)(lVar17 + 0x24);
											do {
												fVar40 = *pfVar29;
												if (fVar6 <= *pfVar29) {
													fVar40 = fVar6;
												}
												fVar6 = fVar40;
												lVar26 = lVar26 + -1;
												pfVar29 = pfVar29 + 1;
											} while (lVar26 != 0);
										}
										if ((5.0 < fVar6) && (fVar6 < 85.0)) {
											pSVar16 = UnityEngine_Object.get_name(pUVar35);
											if (pSVar16 == null) goto LAB_02b70a60;
											bVar2 = System_String.StartsWith(pSVar16,"Roof");
											if (!bVar2) {
												pSVar16 = UnityEngine_Object.get_name(pUVar35);
												if (pSVar16 == null) goto LAB_02b70a60;
												bVar2 = System_String.StartsWith(pSVar16,"Brace");
												if (!bVar2) {
													pSVar16 = UnityEngine_Object.get_name(pUVar35);
													if (pSVar16 == null) goto LAB_02b70a60;
													bVar2 = System_String.StartsWith(pSVar16,"Rock");
													if (!bVar2) {
														pSVar16 = UnityEngine_Object.get_name(pUVar35);
														bVar2 = System_String.op_Inequality(pSVar16,"Windshield");
														if (bVar2) {
															pSVar16 = UnityEngine_Object.get_name(pUVar35);
															bVar2 = System_String.op_Inequality(pSVar16,"Panel");
															if (bVar2) {
																pSVar16 = UnityEngine_Object.get_name(pUVar35);
																bVar2 = System_String.op_Inequality(pSVar16,"Screen");
																if (bVar2) {
																	pSVar16 = UnityEngine_Object.get_name(pUVar35);
																	if (pSVar16 == null) goto LAB_02b70a60;
																	bVar2 = System_String.StartsWith(pSVar16,"Cctv_");
																	if (!bVar2) {
																		pSVar16 = UnityEngine_Object.get_name(pUVar35);
																		if (pSVar16 == null) goto LAB_02b70a60;
																		bVar2 = System_String.StartsWith(pSVar16,"ZiplineHardware_");
																		if (!bVar2) {
																			pSVar34 = this.log;
																			pUVar8 = UnityEngine_Component.get_transform(pUVar35);
																			if ((pUVar8 == null) || (pUVar8 = UnityEngine_Transform.get_parent(pUVar8), pUVar8 == null)) goto LAB_02b70a60;
																			pSVar16 = UnityEngine_Object.get_name(pUVar8);
																			pSVar19 = UnityEngine_Object.get_name(pUVar35);
																			auStack_178 = (undefined1  [4])fVar6;
																			pIVar14 =  func_0x02600b74(float_TypeInfo,auStack_178);
																			pSVar16 = System_String.Format("   slope {0}/{1} {2:F0} deg", pSVar16, pSVar19,pIVar14);
																			if (pSVar34 == null) goto LAB_02b70a60;
																			iVar5 = iVar5 + 1;
																			System_Text_StringBuilder.AppendLine(pSVar34,pSVar16);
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
								uVar25 = (uint)pSVar9.Length;
								uVar37 = uVar37 + 1;
							} while ((int)uVar37 < (int)uVar25);
						}
						if (source != null) {
							fVar6 = *(float *)(source + 0x18);
							auStack_178 = (undefined1  [4])fVar6;
							pIVar14 = func_0x02600b74(int_TypeInfo,auStack_178);
							values =  System_Linq_Enumerable.Take<object>(source,5, Method_System_Linq_Enumerable_Take<string>__);
							pSVar16 = System_String.Join(", ",values);
							iStack_154 = iVar5;
							pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_154);
							pSVar16 = System_String.Format("H. no stairs / ramps / ladders ({0} named: {1}; {2} other sloped walkable boxes)",pIVar14,pSVar16,pIVar15);
							Wardraft_Dev_WinterMapSelfTest.Check(this,fVar6 == 0.0 && iVar5 == 0,pSVar16,pIVar15);
							pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
							if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
							}
							__this_09 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__29_5;
							if (__this_09 == null) {
								if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
								}
								pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
								__this_09 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
								System_Func<object,_bool>.ctor(__this_09,pWVar33, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<LayoutRuleChecks>b__29_5__, 0x0);
								ppSVar18 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__29_5;
								*ppSVar18 = __this_09;
								func_0x026009b8(ppSVar18,__this_09);
							}
							pSVar11 = System_Linq_Enumerable.Where<object>(pSVar9, __this_09,  Method_System_Linq_Enumerable_Where<Collider>__);
							pSVar9 = System_Linq_Enumerable.ToArray<object>(pSVar11, Method_System_Linq_Enumerable_ToArray<Collider>__);
							__this_02 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Collider>>_TypeInfo);
							System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(__this_02,  Method_System_Collections_Generic_List<ValueTuple<string,_Collider>>__ctor__);
							if (pSVar9 != null) {
								uVar25 = (uint)pSVar9.Length;
								if (0 < (int)uVar25) {
									uVar37 = 0;
									do {
										if (uVar25 <= uVar37) goto LAB_02b70a64;
										pUVar35 = pSVar9[(int)uVar37];
										if ((pUVar35 == null) || (pUVar7 = UnityEngine_Component.get_transform(pUVar35), pUVar7 == null)) goto LAB_02b70a60;
										pUVar7 = UnityEngine_Transform.get_parent(pUVar7);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
										pSVar16 = "";
										if (bVar2) {
											pUVar7 = UnityEngine_Component.get_transform(pUVar35);
											if ((pUVar7 == null) || (pUVar7 = UnityEngine_Transform.get_parent(pUVar7), pUVar7 == null)) goto LAB_02b70a60;
											pSVar16 = UnityEngine_Object.get_name(pUVar7);
										}
										pSVar19 = UnityEngine_Object.get_name(pUVar35);
										bVar2 = System_String.op_Equality(pSVar19,"Roof");
										if (bVar2) {
											pUVar7 = UnityEngine_Component.get_transform(pUVar35);
											if (pUVar7 == null) goto LAB_02b70a60;
											UVar48 = UnityEngine_Transform.get_up(pUVar7);
											fVar43 = UVar48.z;
											fVar40 = UVar48.y;
											fVar6 = UVar48.x;
											pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar47 = (pUVar27.upVector).x;
											fVar46 = (pUVar27.upVector).y;
											fVar44 = (pUVar27.upVector).z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar38 = SQRT((fVar43 * fVar43 + fVar6 * fVar6 + fVar40 * fVar40) * (fVar44 * fVar44 + fVar47 * fVar47 + fVar46 * fVar46));
											if (1e-15 <= fVar38) {
												fVar38 = (fVar43 * fVar44 + fVar6 * fVar47 + fVar40 * fVar46) / fVar38;
												fVar6 = fVar38;
												if (1.0 < fVar38) {
													fVar6 = 1.0;
												}
												if (fVar38 < -1.0) {
													fVar6 = -1.0;
												}
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												dVar39 = (double)FUN_05699c10((double)fVar6);
												if (1.0 <= (float)dVar39 * 57.29578) goto LAB_02b6fd20;
											}
											UnityEngine_Collider.get_bounds(auStack_178,pUVar35);
											bVar2 = 3.0 < fStack_174 + fStack_168;
										}
										else {
		LAB_02b6fd20:
											bVar2 = false;
										}
										pSVar19 = UnityEngine_Object.get_name(pUVar35);
										bVar3 = System_String.op_Equality(pSVar19,"Deck");
										if (bVar3) {
											UnityEngine_Collider.get_bounds(auStack_178,pUVar35);
											bVar3 = 2.5 < fStack_174 + fStack_168;
										}
										else {
											bVar3 = false;
										}
										pSVar19 = UnityEngine_Object.get_name(pUVar35);
										bVar4 = System_String.op_Equality(pSVar19,"Cabin_Floor");
										if ((bVar3 || bVar2) || bVar4) {
											pSVar19 = UnityEngine_Object.get_name(pUVar35);
											pSVar16 = System_String.Concat(pSVar16,"/",pSVar19);
											auStack_178 = (undefined1  [4])0x0;
											fStack_174 = 0.0;
											fStack_170 = 0.0;
											fStack_16c = 0.0;
											System_ValueTuple<object,_object>.ctor(auStack_178, pSVar16,pUVar35,  Method_System_ValueTuple<string,_Collider>__ctor__);
											pMVar24 = Method_System_Collections_Generic_List<ValueTuple<string,_Collider>>_Add__;
											if (__this_02 == null) goto LAB_02b70a60;
											item.Item1._4_4_ = fStack_174;
											item.Item1._0_4_ = auStack_178;
											item.Item2._0_4_ = fStack_170;
											item.Item2._4_4_ = fStack_16c;
											pSVar28 = __this_02._items;
											__this_02._version = __this_02._version + 1;
											if (pSVar28 == null) goto LAB_02b70a60;
											uVar25 = __this_02._size;
											if (uVar25 < (uint)pSVar28.Length) {
												__this_02._size = uVar25 + 1;
												pSVar28[(long)(int)uVar25 * 2] = CONCAT44(fStack_174,auStack_178);
												pSVar28[(long)(int)uVar25 * 2 + 1] = CONCAT44(fStack_16c,fStack_170);
												func_0x026009b8(pSVar28.m_Items + (long)(int)uVar25 * 2,0);
											}
											else {
												System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(__this_02,item, *(MethodInfo_3459F68 **) (*(long *)(*(long *)(pMVar24 + 0x20) + 0xc0) + 0x70));
											}
										}
										uVar25 = (uint)pSVar9.Length;
										uVar37 = uVar37 + 1;
									} while ((int)uVar37 < (int)uVar25);
								}
								__this_03 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
								System_Collections_Generic_List<Vector3>.ctor(__this_03,  Method_System_Collections_Generic_List<Vector3>__ctor__);
								if (__this_02 != null) {
									System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_178,__this_02,  Method_System_Collections_Generic_List<ValueTuple<string,_Collider>>_GetEnumerator__);
									SStack_c0._version = (int)fStack_16c;
									SStack_c0._index = (int)fStack_170;
									SStack_c0._list = CONCAT44(fStack_174,auStack_178);
									SStack_c0._current = CONCAT44(fStack_164,fStack_168);
									pUStack_a8 = pUStack_160;
									while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Collider>>_MoveNext__), __this_00 = pUStack_a8, bVar2) {
										UnityEngine_Collider.get_bounds(auStack_178,pUStack_a8);
										fVar40 = fStack_170;
										fVar6 = fStack_174;
										auVar1 = auStack_178;
										pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
										uVar41 = (pUVar27.upVector).x;
										uVar42 = (pUVar27.upVector).y;
										fVar43 = (pUVar27.upVector).z;
										UnityEngine_Collider.get_bounds(auStack_178,__this_00);
										pMVar24 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar30 = __this_03._items;
										__this_03._version = __this_03._version + 1;
										uVar25 = __this_03._size;
										fVar44 = fStack_168 + 1.4;
										UVar48.x = (float)auVar1 + (float)uVar41 * fVar44;
										fVar6 = fVar6 + (float)uVar42 * fVar44;
										UVar48.z = fVar40 + fVar43 * fVar44;
										if (uVar25 < (uint)pUVar30.Length) {
											__this_03._size = uVar25 + 1;
											pUVar30[(int)uVar25].x = UVar48.x;
											pUVar30[(int)uVar25].y = fVar6;
											pUVar30[(int)uVar25].z = UVar48.z;
										}
										else {
											UVar48.y = fVar6;
											System_Collections_Generic_List<Vector3>.AddWithResize(__this_03,UVar48, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar24 + 0x20) + 0xc0) + 0x70));
										}
									}
									System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Collider>>_Dispose__);
									if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_04 = Wardraft_Combat_SpawnPoint.All;
									if (__this_04 != null) {
										System_Collections_Generic_List<object>.GetEnumerator(auStack_178, __this_04,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
										SStack_e0._version = (int)fStack_16c;
										SStack_e0._index = (int)fStack_170;
										SStack_e0._list = CONCAT44(fStack_174,auStack_178);
										SStack_e0._current = CONCAT44(fStack_164,fStack_168);
										while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__), bVar2) {
											pUVar7 = UnityEngine_Component.get_transform(SStack_e0._current);
											UVar48 = UnityEngine_Transform.get_position(pUVar7);
											pMVar24 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
											pUVar30 = __this_03._items;
											fVar43 = (pUVar27.upVector).x;
											fVar40 = (pUVar27.upVector).y;
											fVar6 = (pUVar27.upVector).z;
											__this_03._version = __this_03._version + 1;
											uVar25 = __this_03._size;
											item_00.x = UVar48.x + fVar43 * 1.6;
											item_00.y = UVar48.y + fVar40 * 1.6;
											item_00.z = UVar48.z + fVar6 * 1.6;
											if (uVar25 < (uint)pUVar30.Length) {
												__this_03._size = uVar25 + 1;
												pUVar30[(int)uVar25].x = item_00.x;
												pUVar30[(int)uVar25].y = item_00.y;
												pUVar30[(int)uVar25].z = item_00.z;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(__this_03,item_00, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar24 + 0x20) + 0xc0) + 0x70));
											}
										}
										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
										if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar20 = Wardraft_Combat_LootSpawnPoint.All;
										if (pSVar20 != null) {
											System_Collections_Generic_List<object>.GetEnumerator(auStack_178, pSVar20,  Method_System_Collections_Generic_List<LootSpawnPoint>_GetEnumerator__);
											SStack_100._version = (int)fStack_16c;
											SStack_100._index = (int)fStack_170;
											SStack_100._list = CONCAT44(fStack_174,auStack_178);
											SStack_100._current = CONCAT44(fStack_164,fStack_168);
											while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<LootSpawnPoint>_MoveNext__), bVar2) {
												pUVar7 = UnityEngine_Component.get_transform(SStack_100._current);
												UVar48 = UnityEngine_Transform.get_position(pUVar7);
												pMVar24 = Method_System_Collections_Generic_List<Vector3>_Add__;
												pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
												pUVar30 = __this_03._items;
												fVar43 = (pUVar27.upVector).x;
												fVar40 = (pUVar27.upVector).y;
												fVar6 = (pUVar27.upVector).z;
												__this_03._version = __this_03._version + 1;
												uVar25 = __this_03._size;
												item_01.x = UVar48.x + fVar43 * 1.2;
												item_01.y = UVar48.y + fVar40 * 1.2;
												item_01.z = UVar48.z + fVar6 * 1.2;
												if (uVar25 < (uint)pUVar30.Length) {
													__this_03._size = uVar25 + 1;
													pUVar30[(int)uVar25].x = item_01.x;
													pUVar30[(int)uVar25].y = item_01.y;
													pUVar30[(int)uVar25].z = item_01.z;
												}
												else {
													System_Collections_Generic_List<Vector3>.AddWithResize(__this_03,item_01, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar24 + 0x20) + 0xc0) + 0x70));
												}
											}
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_100,  Method_System_Collections_Generic_List_Enumerator<LootSpawnPoint>_Dispose__);
											System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_178, __this_02,  Method_System_Collections_Generic_List<ValueTuple<string,_Collider>>_GetEnumerator__);
											SStack_c0._version = (int)fStack_16c;
											SStack_c0._index = (int)fStack_170;
											SStack_c0._list = CONCAT44(fStack_174,auStack_178);
											SStack_c0._current = CONCAT44(fStack_164,fStack_168);
											iStack_1b4 = 0;
											iVar5 = 0;
											pUStack_a8 = pUStack_160;
											while (bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Collider>>_MoveNext__), bVar2) {
												__this_05 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_1_TypeInfo);
												Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_1.ctor(__this_05);
												__this_05.CS___8__locals1 = __this_01;
												func_0x026009b8();
												pIVar14 = SStack_c0._current;
												ppUVar36 = &__this_05.col;
												*ppUVar36 = pUStack_a8;
												func_0x026009b8(ppUVar36);
												UnityEngine_Collider.get_bounds(auStack_178,*ppUVar36);
												fVar43 = fStack_168;
												fVar40 = fStack_170;
												fVar6 = fStack_174;
												auVar1 = auStack_178;
												(__this_05._near_).m_Center.x = (float)auStack_178;
												(__this_05._near_).m_Center.y = fStack_174;
												(__this_05._near_).m_Center.z = fStack_170;
												(__this_05._near_).m_Extents.x = (fStack_16c + fStack_16c + 0.7) * 0.5;
												(__this_05._near_).m_Extents.y = (fStack_168 + fStack_168 + 0.6) * 0.5;
												(__this_05._near_).m_Extents.z = (fStack_164 + fStack_164 + 0.7) * 0.5;
												__this_05.top = fStack_174 + fStack_168;
												pSVar10 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
												System_Func<object,_bool>.ctor(pSVar10,__this_05, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_1_<LayoutRuleChecks>b__9__,null);
												fVar44 = (float)System_Linq_Enumerable.Count<object>(pSVar9,pSVar10,  Method_System_Linq_Enumerable_Count<Collider>__);
												if ((int)fVar44 < 2) {
													iVar5 = iVar5 + 1;
													pSVar34 = this.log;
													auStack_178 = (undefined1  [4])fVar44;
													pIVar15 = func_0x02600b74(int_TypeInfo,auStack_178);
													pSVar16 = System_String.Format("   {0}: only {1} climb route(s)",pIVar14,pIVar15);
													System_Text_StringBuilder.AppendLine(pSVar34,pSVar16);
												}
												pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
												fVar44 = (pUVar27.upVector).x;
												fVar46 = (pUVar27.upVector).y;
												fVar47 = (pUVar27.upVector).z;
												System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_178, __this_03,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
												auStack_120._12_4_ = fStack_16c;
												auStack_120._8_4_ = fStack_170;
												auStack_120._0_8_ = CONCAT44(fStack_174,auStack_178);
												fVar43 = fVar43 + 1.4;
												fVar44 = (float)auVar1 + fVar43 * fVar44;
												fVar6 = fVar6 + fVar43 * fVar46;
												fVar40 = fVar40 + fVar43 * fVar47;
												fStack_108 = SUB84(pUStack_160,0);
												uStack_104 = (undefined4)((ulong)pUStack_160 >> 0x20);
												fStack_110 = fStack_168;
												fStack_10c = fStack_164;
												do {
													do {
														bVar2 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext( auStack_120,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__);
														if (!bVar2) {
															bVar2 = false;
															goto LAB_02b705c0;
														}
														start.y = fStack_10c;
														start.x = fStack_110;
														start.z = fStack_108;
													} while ((fStack_110 - fVar44) * (fStack_110 - fVar44) + (fStack_10c - fVar6) * (fStack_10c - fVar6) + (fStack_108 - fVar40) * (fStack_108 - fVar40) < 64.0);
													if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													layerMask = Wardraft_Interaction_ItemPlacement.get_WorldMask();
													if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													end.y = fVar6;
													end.x = fVar44;
													end.z = fVar40;
													bVar2 = UnityEngine_Physics.Linecast(start,end,&UStack_150,layerMask,1);
												} while ((bVar2) && (UVar48 = UnityEngine_RaycastHit.get_point(&UStack_150), fVar43 = UVar48.x - fVar44, fVar46 = UVar48.y - fVar6, fVar47 = UVar48.z - fVar40, 0.36 <= fVar47 * fVar47 + fVar43 * fVar43 + fVar46 * fVar46));
												bVar2 = true;
		LAB_02b705c0:
												System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_120,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
												if (!bVar2) {
													pSVar34 = this.log;
													iStack_1b4 = iStack_1b4 + 1;
													pSVar16 = System_String.Concat("   ",pIVar14, ": nobody can see it (fully safe)");
													System_Text_StringBuilder.AppendLine(pSVar34,pSVar16);
												}
											}
											System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Collider>>_Dispose__);
											fVar6 = (float)__this_02._size;
											auStack_178 = (undefined1  [4])fVar6;
											pIVar14 = func_0x02600b74(int_TypeInfo,auStack_178);
											iStack_154 = iVar5;
											pIVar15 = func_0x02600b74(int_TypeInfo,&iStack_154);
											pMVar24 = 0x0;
											pSVar16 = System_String.Format("H. {0} high spots (roofs, catwalks, tower, mezzanines): every one has >= 2 climb routes ({1} with fewer)",pIVar14,pIVar15);
											Wardraft_Dev_WinterMapSelfTest.Check(this,iVar5 == 0 && 9 < (int)fVar6,pSVar16,pMVar24);
											iStack_17c = iStack_1b4;
											pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_17c);
											pSVar16 = System_String.Format("H. no high spot is fully safe from fire ({0} unseen)",pIVar14);
											Wardraft_Dev_WinterMapSelfTest.Check(this,iStack_1b4 == 0,pSVar16,pMVar24);
											if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Combat_LootSpawnPoint_TypeInfo);
											}
											pSVar20 = Wardraft_Combat_LootSpawnPoint.All;
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											__this_06 = Wardraft_Dev_WinterMapSelfTest_<>c. __9__29_6;
											if (__this_06 == null) {
												if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
												__this_06 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
												System_Func<object,_bool>.ctor(__this_06,pWVar33, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<LayoutRuleChecks>b__29_6__,null);
												ppSVar21 = &Wardraft_Dev_WinterMapSelfTest_<>c. __9__29_6;
												*ppSVar21 = __this_06;
												func_0x026009b8(ppSVar21,__this_06);
											}
											pSVar11 = System_Linq_Enumerable.Where<object>( pSVar20,__this_06,  Method_System_Linq_Enumerable_Where<LootSpawnPoint>__);
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
											}
											__this_07 = Wardraft_Dev_WinterMapSelfTest_<>c. __9__29_7;
											if (__this_07 == null) {
												if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
												}
												pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
												__this_07 =  func_0x02600c80(System_Func<LootSpawnPoint,_string>_TypeInfo);
												System_Func<object,_object>.ctor(__this_07,pWVar33, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<LayoutRuleChecks>b__29_7__,null);
												ppSVar22 = &Wardraft_Dev_WinterMapSelfTest_<>c. __9__29_7;
												*ppSVar22 = __this_07;
												func_0x026009b8(ppSVar22,__this_07);
											}
											pSVar13 = System_Linq_Enumerable.Select<object,_object>(pSVar11,__this_07,  Method_System_Linq_Enumerable_Select<LootSpawnPoint,_string>__);
											pSVar23 =  System_Linq_Enumerable.ToList<object>( pSVar13, Method_System_Linq_Enumerable_ToList<string>__);
											ppSVar32 = &__this_01.power;
											*ppSVar32 = pSVar23;
											func_0x026009b8(ppSVar32,pSVar23);
											pSVar23 = *ppSVar32;
											if (pSVar23 != null) {
												if (pSVar23._size != 3) {
													bVar2 = false;
		LAB_02b709bc:
													pSVar16 = System_String.Join(", ", pSVar23);
													pMVar24 = 0x0;
													pSVar16 = System_String.Concat("H. power spots: one sniper per watchtower (",pSVar16,")");
													Wardraft_Dev_WinterMapSelfTest.Check(this,bVar2,pSVar16,pMVar24);
													Wardraft_Dev_WinterMapSelfTest.V3Checks(this,*ppWVar31,pSVar16);
													return;
												}
												pSVar11 =  func_0x02600adc(string___TypeInfo,3);
												if (pSVar11 != null) {
													if (*(int *)(pSVar11 + 0x18) != 0) {
														*(System_String_o **)(pSVar11 + 0x20) = "Watchtower_Short";
														func_0x026009b8(pSVar11 + 0x20);
														if (1 < *(uint *)(pSVar11 + 0x18)) {
															*(System_String_o **)(pSVar11 + 0x28) = "Watchtower_Mid";
															func_0x026009b8(pSVar11 + 0x28);
															if (2 < *(uint *)(pSVar11 + 0x18)) {
																*(System_String_o **)(pSVar11 + 0x30) = "Watchtower_Tall";
																func_0x026009b8();
																pSVar10 =  func_0x02600c80(System_Func<string,_bool>_TypeInfo);
																System_Func<object,_bool>.ctor(pSVar10,__this_01, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass29_0_<LayoutRuleChecks>b__8__,null);
																bVar2 = System_Linq_Enumerable.All<object>(pSVar11,pSVar10,  Method_System_Linq_Enumerable_All<string>__);
																pSVar23 = __this_01.power;
																goto LAB_02b709bc;
															}
														}
													}
		LAB_02b70a64:
													ThrowIndexOutOfRangeException();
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
		LAB_02b70a60:
		ThrowNullReferenceException();
	}

	private void V3Checks(MapDefinition map)
	{
		ulong uVar1;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		float fVar5;
		int iVar6;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass30_0_o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		System_Object_array *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Object_o *pUVar10;
		System_String_o *pSVar11;
		System_Object_array *pSVar12;
		long lVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		Il2CppObject *pIVar16;
		UnityEngine_Collider_array *results;
		System_Func_BreakableGlass__bool__o **ppSVar17;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar18;
		System_Func_BreakableGlass__Collider__o **ppSVar19;
		System_Collections_Generic_IEnumerable_TResult__o *source;
		System_Collections_Generic_List_object__o *__this_01;
		UnityEngine_Component_o *__this_02;
		UnityEngine_Transform_o *pUVar20;
		UnityEngine_Transform_o *parent;
		Wardraft_Maps_MapBuildingInfo_array *pWVar21;
		System_Func_MapBuildingInfo__float__o **ppSVar22;
		System_Linq_IOrderedEnumerable_TSource__o *pSVar23;
		undefined8 *puVar24;
		long *plVar25;
		Wardraft_Maps_MapBuildingInfo_o *__this_03;
		System_String_o *pSVar26;
		System_Func_MapBuildingInfo__bool__o **ppSVar27;
		System_Collections_Generic_List_TSource__o *source_00;
		System_Func_object__bool__o *pSVar28;
		System_Func_MapBuildingInfo__string__o **ppSVar29;
		System_Collections_Generic_IEnumerable_string__o *values;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass30_2_o *__this_04;
		System_Object_array *source_01;
		System_Func_MapOpening__bool__o **ppSVar30;
		System_Func_LightMarker__bool__o **ppSVar31;
		Il2CppObject *pIVar32;
		System_Collections_Generic_HashSet_object__o *__this_05;
		UnityEngine_Object_o *pUVar33;
		UnityEngine_Material_o *__this_06;
		System_String_o *str3;
		UnityEngine_MeshFilter_o *__this_07;
		UnityEngine_GameObject_o *__this_08;
		System_Func_Transform__bool__o **ppSVar34;
		Wardraft_Dev_MapGlitchScan_Result_o *__this_09;
		System_String_array *pSVar35;
		System_Text_RegularExpressions_Match_o *pSVar36;
		System_Text_RegularExpressions_GroupCollection_o *pSVar37;
		System_Text_RegularExpressions_Group_o *pSVar38;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar39;
		UnityEngine_Vector3_StaticFields *pUVar40;
		Wardraft_Maps_MapBuildingInfo_array *pWVar41;
		Wardraft_Maps_MapBuildingInfo_o *pWVar42;
		System_String_o **ppSVar43;
		ulong uVar44;
		ulong uVar45;
		int *piVar46;
		ulong uVar47;
		UnityEngine_Transform_o **ppUVar48;
		System_Text_StringBuilder_o *pSVar49;
		System_Func_MapOpening__bool__o *__this_10;
		uint uVar50;
		ulonglong uVar51;
		System_Func_BreakableGlass__bool__o *__this_11;
		System_Func_BreakableGlass__Collider__o *__this_12;
		System_Func_MapBuildingInfo__float__o *__this_13;
		System_Func_MapBuildingInfo__bool__o *pSVar52;
		System_Func_MapBuildingInfo__string__o *__this_14;
		System_Func_LightMarker__bool__o *__this_15;
		System_Func_Transform__bool__o *__this_16;
		uint uVar53;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar54;
		Wardraft_Maps_MapBuildingInfo_array **ppWVar55;
		UnityEngine_Component_o *pUVar56;
		System_Text_StringBuilder_o *pSVar57;
		ulong uVar58;
		float fVar59;
		float fVar60;
		undefined8 uVar61;
		float fVar62;
		undefined8 uVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		float fVar67;
		float fVar68;
		UnityEngine_Vector3_o UVar69;
		UnityEngine_Vector3_o UVar70;
		UnityEngine_Vector3_o UVar71;
		UnityEngine_Vector3_o start;
		UnityEngine_Quaternion_o orientation;
		UnityEngine_Vector3_o halfExtents;
		UnityEngine_Vector3_o end;
		float fStack_1a0;
		undefined8 uStack_198;
		float fStack_188;
		int iStack_174;
		undefined8 uStack_170;
		float fStack_14c;
		int iStack_120;
		int iStack_11c;
		int iStack_118;
		float fStack_114;
		undefined1 auStack_110 [8];
		float fStack_108;
		float fStack_104;
		float fStack_100;
		float fStack_fc;
		float fStack_f4;
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		float fStack_d4;
		UnityEngine_RaycastHit_o UStack_d0;

		fStack_d4 = 0.0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		SStack_f0._list = 0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		SStack_f0._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_0_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_0.ctor(__this_00);
		if ((map == null) || (pUVar7 = UnityEngine_Component.get_transform(map), __this_00 == null)) goto LAB_02b74324;
		ppUVar48 = &__this_00.root;
		*ppUVar48 = pUVar7;
		func_0x026009b8(ppUVar48,pUVar7);
		if (*ppUVar48 == null) goto LAB_02b74324;
		pUVar7 = UnityEngine_Transform.Find(*ppUVar48,"Catwalks");
		if ((*ppUVar48 == null) || (pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar48,true,  Method_UnityEngine_Component_GetComponentsInChildren<CatwalkEnd>__), pSVar8 == null)) goto LAB_02b74324;
		uVar51 = pSVar8.Length;
		fVar5 = (float)uVar51;
		if ((int)fVar5 < 1) {
			uStack_170._0_4_ = 0.0;
		}
		else {
			uVar4 = 0;
			uStack_170 = 0x3ecccccd00000000;
			do {
				if ((uint)uVar51 <= uVar4) goto LAB_02b74328;
				pUVar56 = pSVar8[(int)uVar4];
				if ((pUVar56 == null) || (pUVar9 = UnityEngine_Component.get_transform(pUVar56), pUVar9 == null)) goto LAB_02b74324;
				UVar69 = UnityEngine_Transform.get_forward(pUVar9);
				fVar65 = UVar69.z;
				fVar68 = UVar69.y;
				fVar5 = UVar69.x;
				pUVar9 = UnityEngine_Component.get_transform(pUVar56);
				if (pUVar9 == null) goto LAB_02b74324;
				UVar69 = UnityEngine_Transform.get_position(pUVar9);
				fVar60 = UVar69.z;
				fVar59 = UVar69.y;
				fVar62 = UVar69.x;
				pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar64 = (pUVar40.upVector).x;
				fVar67 = (pUVar40.upVector).y;
				fVar66 = (pUVar40.upVector).z;
				if (cRam0000000005e09130 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09130 = '\x01';
					pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				UVar69 = pUVar40.downVector;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar70.x = fVar5 * 0.7 + fVar62 + fVar64 * 0.6;
				UVar70.y = fVar68 * 0.7 + fVar59 + fVar67 * 0.6;
				UVar70.z = fVar65 * 0.7 + fVar60 + fVar66 * 0.6;
				bVar2 = UnityEngine_Physics.Raycast(UVar70,UVar69,&UStack_d0,3.5,1,1);
				if (bVar2) {
					pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
					if (pUVar10 == null) goto LAB_02b74324;
					pSVar11 = UnityEngine_Object.get_name(pUVar10);
					bVar2 = System_String.op_Inequality(pSVar11,"Ground");
					if ((!bVar2) || (UVar69 = UnityEngine_RaycastHit.get_point(&UStack_d0), UVar69.y < fVar59 + -2.7)) goto LAB_02b716e8;
					UVar69 = UnityEngine_RaycastHit.get_point(&UStack_d0);
					bVar2 = UVar69.y <= fVar59 + 0.05;
				}
				else {
		LAB_02b716e8:
					bVar2 = false;
				}
				pUVar40 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar64 = (pUVar40.upVector).x;
				fVar66 = (pUVar40.upVector).y;
				fVar67 = (pUVar40.upVector).z;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar64 = fVar64 * 0.6;
				fVar66 = fVar66 * 0.6;
				fVar67 = fVar67 * 0.6;
				UVar69.x = (fVar62 - fVar5 * uStack_170._4_4_) + fVar64;
				UVar69.y = (fVar59 - fVar68 * uStack_170._4_4_) + fVar66;
				UVar69.z = (fVar60 - fVar65 * uStack_170._4_4_) + fVar67;
				UVar71.x = fVar5 * 0.6 + fVar62 + fVar64;
				UVar71.y = fVar68 * 0.6 + fVar59 + fVar66;
				UVar71.z = fVar65 * 0.6 + fVar60 + fVar67;
				bVar3 = UnityEngine_Physics.CheckCapsule(UVar69,UVar71,0.25,1,1);
				if ((bVar2 & ~bVar3 & 1U) == 0) {
					pSVar57 = this.log;
					pSVar12 = func_0x02600adc(object___TypeInfo,4);
					pUVar9 = UnityEngine_Component.get_transform(pUVar56);
					if (((pUVar9 == null) || (pUVar9 = UnityEngine_Transform.get_parent(pUVar9), pUVar9 == null)) || (pSVar11 = UnityEngine_Object.get_name(pUVar9), pSVar12 == null)) goto LAB_02b74324;
					if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
					if ((int)pSVar12.Length == 0) goto LAB_02b74328;
					pSVar12[0] = pSVar11;
					func_0x026009b8(pSVar12.m_Items,pSVar11);
					auStack_110[0] = bVar2;
					pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_110);
					if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
					if ((uint)pSVar12.Length < 2) goto LAB_02b74328;
					pSVar12[1] = pIVar14;
					func_0x026009b8(pSVar12.m_Items + 1,pIVar14);
					pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
					pSVar26 = "   dead end {0}: lands {1} ({2}), open {3}";
					pSVar11 = "-";
					if (bVar2) {
						pUVar10 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
						if (pUVar10 == null) goto LAB_02b74324;
						pSVar11 = UnityEngine_Object.get_name(pUVar10);
						UVar69 = UnityEngine_RaycastHit.get_point(&UStack_d0);
						fStack_d4 = UVar69.y - fVar59;
						pSVar15 = System_Single.ToString(fStack_d4,&fStack_d4, "F2");
						pSVar11 = System_String.Concat(pSVar11," ",pSVar15);
					}
					if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
					if ((uint)pSVar12.Length < 3) goto LAB_02b74328;
					pSVar12[2] = pSVar11;
					func_0x026009b8(pSVar12.m_Items + 2,pSVar11);
					auStack_110._0_4_ = CONCAT31(auStack_110._1_3_,~bVar3) & 0xffffff01;
					pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_110);
					if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
					if ((uint)pSVar12.Length < 4) goto LAB_02b74328;
					pSVar12[3] = pIVar14;
					func_0x026009b8(pSVar12.m_Items + 3,pIVar14);
					pSVar11 = System_String.Format(pSVar26,pSVar12);
					if (pSVar57 == null) goto LAB_02b74324;
					uStack_170 = CONCAT44(uStack_170._4_4_,(int)(float)uStack_170 + 1);
					System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
				}
				uVar51 = pSVar8.Length;
				uVar4 = uVar4 + 1;
				fVar5 = (float)uVar51;
			} while ((int)uVar4 < (int)fVar5);
		}
		auStack_110._0_4_ = fVar5;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
		fStack_f4 = (float)uStack_170;
		pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_f4);
		pMVar39 = 0x0;
		pSVar11 = System_String.Format("I. no dead-end catwalks: {0} catwalk ends, every one lands on a roof / platform with an opening ({1} dead ends)",pIVar14,pIVar16);
		if (this == null) goto LAB_02b74324;
		Wardraft_Dev_WinterMapSelfTest.Check(this,(float)uStack_170 == 0.0 && 5 < (int)fVar5,pSVar11,pMVar39);
		if (*ppUVar48 == null) goto LAB_02b74324;
		pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar48,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapOpening>__);
		results = func_0x02600adc(UnityEngine_Collider___TypeInfo,0x200);
		if (*ppUVar48 == null) goto LAB_02b74324;
		pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar48,true,  Method_UnityEngine_Component_GetComponentsInChildren<BreakableGlass>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_11 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_0;
		if (__this_11 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_11 =  func_0x02600c80(System_Func<BreakableGlass,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_11,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_0__, 0x0);
			ppSVar17 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_0;
			*ppSVar17 = __this_11;
			func_0x026009b8(ppSVar17,__this_11);
		}
		pSVar18 = System_Linq_Enumerable.Where<object>(pSVar12, __this_11, Method_System_Linq_Enumerable_Where<BreakableGlass>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_12 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_1;
		if (__this_12 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_12 =  func_0x02600c80(System_Func<BreakableGlass,_Collider>_TypeInfo);
			System_Func<object,_object>.ctor(__this_12,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_1__, 0x0);
			ppSVar19 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_1;
			*ppSVar19 = __this_12;
			func_0x026009b8(ppSVar19,__this_12);
		}
		source = System_Linq_Enumerable.Select<object,_object>(pSVar18,__this_12,  Method_System_Linq_Enumerable_Select<BreakableGlass,_Collider>__);
		__this_01 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<Collider>__);
		if (__this_01 == null) goto LAB_02b74324;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_110,__this_01, Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
		SStack_f0._version = (int)fStack_104;
		SStack_f0._index = (int)fStack_108;
		SStack_f0._list = CONCAT44(auStack_110._4_4_,auStack_110._0_4_);
		SStack_f0._current = CONCAT44(fStack_fc,fStack_100);
		while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), bVar2) {
			UnityEngine_Collider.set_enabled(SStack_f0._current,false);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
		if (pSVar8 == null) goto LAB_02b74324;
		uVar4 = (uint)pSVar8.Length;
		if ((int)uVar4 < 1) {
			uStack_198 = 0;
			iStack_174 = 0;
			fStack_1a0 = 0.0;
			fVar5 = 0.0;
			uStack_170 = 0;
		}
		else {
			uVar50 = 0;
			uStack_170 = 0;
			uStack_198 = 0;
			fVar5 = 0.0;
			fStack_1a0 = 0.0;
			iStack_174 = 0;
			fStack_188 = 0.3;
			do {
				if (uVar4 <= uVar50) goto LAB_02b74328;
				pUVar56 = pSVar8[(int)uVar50];
				if (pUVar56 == null) goto LAB_02b74324;
				pUVar9 = UnityEngine_Component.get_transform(pUVar56);
				if (*(int *)&pUVar56[1].monitor == 1) {
					if ((*(float *)((long)&pUVar56[1].monitor + 4) < 1.0) || (*(float *)&pUVar56[1].m_CachedPtr < 0.9)) {
						uStack_198 = CONCAT44(uStack_198._4_4_ + 1,(float)uStack_198);
					}
					pUVar10 =  UnityEngine_Component.GetComponentInChildren<object>(pUVar56,true,  Method_UnityEngine_Component_GetComponentInChildren<BreakableGlass>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					fVar5 = (float)((int)fVar5 + 1);
					bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
					uStack_170 = CONCAT44((int)uStack_170._4_4_ + (uint)bVar2,(float)uStack_170);
				}
				else {
					uStack_170 = CONCAT44(uStack_170._4_4_, (int)(float)uStack_170 + (*(byte *)&pUVar56[2].klass ^ 1));
				}
				if (pUVar9 == null) goto LAB_02b74324;
				UVar69 = UnityEngine_Transform.get_position(pUVar9);
				uVar63 = *(undefined8 *)((long)&pUVar56[1].monitor + 4);
				fVar68 = *(float *)((long)&pUVar56[1].m_CachedPtr + 4);
				orientation = UnityEngine_Transform.get_rotation(pUVar9);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				halfExtents.x = (float)uVar63 * 0.5 + 0.6;
				halfExtents.z = fVar68 * 0.5 + 0.6;
				halfExtents.y = (float)((ulong)uVar63 >> 0x20) * 0.5 + 0.6;
				uVar4 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar69,halfExtents,results,orientation,-1,1);
				if (0 < (int)uVar4) {
					if (results == null) goto LAB_02b74324;
					uVar53 = 0;
					do {
						if ((uint)results.Length <= uVar53) goto LAB_02b74328;
						__this_02 = results[(int)uVar53];
						if ((__this_02 == null) || (pUVar20 = UnityEngine_Component.get_transform(__this_02), pUVar20 == null)) goto LAB_02b74324;
						bVar2 = UnityEngine_Transform.IsChildOf(pUVar20,pUVar7);
						if (bVar2) {
							pSVar57 = this.log;
							pSVar12 = func_0x02600adc(object___TypeInfo,4);
							pUVar20 = UnityEngine_Transform.get_parent(pUVar9);
							if ((pUVar20 == null) || (pSVar11 = UnityEngine_Object.get_name(pUVar20), pSVar12 == null)) goto LAB_02b74324;
							if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
							if ((int)pSVar12.Length == 0) goto LAB_02b74328;
							pSVar12[0] = pSVar11;
							func_0x026009b8(pSVar12.m_Items,pSVar11);
							fStack_f4 = *(float *)&pUVar56[1].monitor;
							pIVar14 = func_0x02600b74(Wardraft_Maps_OpeningKind_TypeInfo,&fStack_f4);
							if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
							if ((uint)pSVar12.Length < 2) goto LAB_02b74328;
							pSVar12[1] = pIVar14;
							func_0x026009b8(pSVar12.m_Items + 1,pIVar14);
							UVar69 = UnityEngine_Transform.get_localPosition(pUVar9);
							fStack_108 = UVar69.z;
							auStack_110._4_4_ = UVar69.y;
							auStack_110._0_4_ = UVar69.x;
							pIVar14 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_110);
							if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
							if ((uint)pSVar12.Length < 3) goto LAB_02b74328;
							pSVar12[2] = pIVar14;
							func_0x026009b8(pSVar12.m_Items + 2,pIVar14);
							if ((uint)results.Length <= uVar53) goto LAB_02b74328;
							pUVar10 = results[(int)uVar53];
							if (pUVar10 == null) goto LAB_02b74324;
							pSVar11 = UnityEngine_Object.get_name(pUVar10);
							if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
							if ((uint)pSVar12.Length < 4) goto LAB_02b74328;
							pSVar12[3] = pSVar11;
							func_0x026009b8(pSVar12.m_Items + 3,pSVar11);
							pSVar11 = System_String.Format("   {0} {1} at {2}: catwalk part {3} within 0.6 m",pSVar12);
							if (pSVar57 == null) goto LAB_02b74324;
							uStack_198 = CONCAT44(uStack_198._4_4_,(int)(float)uStack_198 + 1);
							System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
							break;
						}
						uVar53 = uVar53 + 1;
					} while (uVar4 != uVar53);
				}
				fVar68 = *(float *)((long)&pUVar56[1].monitor + 4);
				if (*(float *)&pUVar56[1].m_CachedPtr <= fVar68) {
					fVar68 = *(float *)&pUVar56[1].m_CachedPtr;
				}
				UVar69 = UnityEngine_Transform.get_forward(pUVar9);
				fVar65 = *(float *)((long)&pUVar56[1].m_CachedPtr + 4);
				UVar70 = UnityEngine_Transform.get_position(pUVar9);
				UVar71 = UnityEngine_Transform.get_position(pUVar9);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar68 = fVar68 * 0.5 + -0.05;
				fVar65 = fVar65 * 0.5 + 0.6;
				fVar62 = UVar69.z * fVar65;
				if (0.3 < fVar68) {
					fVar68 = fStack_188;
				}
				start.z = UVar70.z - fVar62;
				end.z = UVar71.z + fVar62;
				fVar62 = UVar69.x * fVar65;
				fVar65 = UVar69.y * fVar65;
				start.x = UVar70.x - fVar62;
				start.y = UVar70.y - fVar65;
				end.x = UVar71.x + fVar62;
				end.y = UVar71.y + fVar65;
				bVar2 = UnityEngine_Physics.CheckCapsule(start,end,fVar68,1,1);
				if (bVar2) {
					pSVar57 = this.log;
					pUVar20 = UnityEngine_Transform.get_parent(pUVar9);
					if (pUVar20 == null) goto LAB_02b74324;
					pSVar11 = UnityEngine_Object.get_name(pUVar20);
					fStack_f4 = *(float *)&pUVar56[1].monitor;
					pIVar14 = func_0x02600b74(Wardraft_Maps_OpeningKind_TypeInfo,&fStack_f4);
					UVar69 = UnityEngine_Transform.get_localPosition(pUVar9);
					fStack_108 = UVar69.z;
					auStack_110._4_4_ = UVar69.y;
					auStack_110._0_4_ = UVar69.x;
					pIVar16 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_110);
					pSVar11 = System_String.Format("   {0} {1} at {2}: not passable",pSVar11,pIVar14,pIVar16);
					if (pSVar57 == null) goto LAB_02b74324;
					iStack_174 = iStack_174 + 1;
					System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
				}
				pUVar20 = UnityEngine_Transform.get_parent(pUVar9);
				if ((pUVar20 == null) || (pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar20,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__), pSVar12 == null)) goto LAB_02b74324;
				uVar4 = (uint)pSVar12.Length;
				if (0 < (int)uVar4) {
					uVar53 = 0;
					do {
						if (uVar4 <= uVar53) goto LAB_02b74328;
						pUVar10 = pSVar12[(int)uVar53];
						UVar69 = UnityEngine_Transform.get_position(pUVar9);
						if (pUVar10 == null) goto LAB_02b74324;
						UnityEngine_Renderer.get_bounds(auStack_110,pUVar10);
						if (((((UVar69.x + -0.025 <= (float)auStack_110._0_4_ + fStack_104) && ((float)auStack_110._4_4_ - fStack_100 <= UVar69.y + 0.025)) && ((float)auStack_110._0_4_ - fStack_104 <= UVar69.x + 0.025)) && ((UVar69.y + -0.025 <= (float)auStack_110._4_4_ + fStack_100 && (UVar69.z + -0.025 <= fStack_108 + fStack_fc)))) && (fStack_108 - fStack_fc <= UVar69.z + 0.025)) {
							pUVar20 = UnityEngine_Component.get_transform(pUVar10);
							if ((*ppUVar48 == null) || (parent = UnityEngine_Transform.Find(*ppUVar48,"Scenery"), pUVar20 == null)) goto LAB_02b74324;
							bVar2 = UnityEngine_Transform.IsChildOf(pUVar20,parent);
							if (!bVar2) {
								pUVar33 =  UnityEngine_Component.GetComponent<object>(pUVar10,  Method_UnityEngine_Component_GetComponent<BreakableGlass>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Equality(pUVar33,null);
								if (bVar2) {
									pSVar57 = this.log;
									pUVar9 = UnityEngine_Transform.get_parent(pUVar9);
									if (pUVar9 == null) goto LAB_02b74324;
									pSVar11 = UnityEngine_Object.get_name(pUVar9);
									auStack_110._0_4_ = *(undefined4 *)&pUVar56[1].monitor;
									pIVar14 =  func_0x02600b74(Wardraft_Maps_OpeningKind_TypeInfo,auStack_110);
									pSVar26 = UnityEngine_Object.get_name(pUVar10);
									pSVar11 = System_String.Format("   {0} {1}: filled by {2}",pSVar11,pIVar14, pSVar26);
									if (pSVar57 == null) goto LAB_02b74324;
									fStack_1a0 = (float)((int)fStack_1a0 + 1);
									System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
									break;
								}
							}
						}
						uVar4 = (uint)pSVar12.Length;
						uVar53 = uVar53 + 1;
					} while ((int)uVar53 < (int)uVar4);
				}
				uVar50 = uVar50 + 1;
				uVar4 = (uint)pSVar8.Length;
			} while ((int)uVar50 < (int)uVar4);
		}
		System_Collections_Generic_List<object>.GetEnumerator(auStack_110,__this_01, Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
		SStack_f0._version = (int)fStack_104;
		SStack_f0._index = (int)fStack_108;
		SStack_f0._list = CONCAT44(auStack_110._4_4_,auStack_110._0_4_);
		SStack_f0._current = CONCAT44(fStack_fc,fStack_100);
		while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), bVar2) {
			UnityEngine_Collider.set_enabled(SStack_f0._current,true);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
		auStack_110._0_4_ = (undefined4)pSVar8.Length;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
		fStack_f4 = (float)uStack_198;
		pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_f4);
		pMVar39 = 0x0;
		pSVar11 = System_String.Format("I. no catwalk within 0.6 m of any of the {0} windows / doors / garages ({1})",pIVar14,pIVar16);
		Wardraft_Dev_WinterMapSelfTest.Check(this,(float)uStack_198 == 0.0,pSVar11,pMVar39);
		if (((int)fVar5 < 0x1e) || (uStack_198._4_4_ != 0)) {
			bVar2 = false;
		}
		else if (fStack_1a0 == 0.0) {
			if (uStack_170._4_4_ == fVar5) {
				bVar2 = (float)uStack_170 == 0.0;
			}
			else {
				bVar2 = false;
			}
		}
		else {
			bVar2 = false;
		}
		pSVar12 = func_0x02600adc(object___TypeInfo,5);
		auStack_110._0_4_ = fVar5;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
		if (pSVar12 == null) goto LAB_02b74324;
		if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) {
		LAB_02b7432c:
			uVar63 = func_0x02600cac();
			FUN_02600b5c(uVar63,0);
		}
		if ((int)pSVar12.Length != 0) {
			pSVar12[0] = pIVar14;
			func_0x026009b8(pSVar12.m_Items,pIVar14);
			fStack_f4 = uStack_170._4_4_;
			pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_f4);
			if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
			if (1 < (uint)pSVar12.Length) {
				pSVar12[1] = pIVar14;
				func_0x026009b8(pSVar12.m_Items + 1,pIVar14);
				fStack_114 = fStack_1a0;
				pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_114);
				if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
				if (2 < (uint)pSVar12.Length) {
					pSVar12[2] = pIVar14;
					func_0x026009b8(pSVar12.m_Items + 2,pIVar14);
					iStack_118 = uStack_198._4_4_;
					pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_118);
					if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
					if (3 < (uint)pSVar12.Length) {
						pSVar12[3] = pIVar14;
						func_0x026009b8(pSVar12.m_Items + 3,pIVar14);
						iStack_11c = (int)(float)uStack_170;
						pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_11c);
						if ((pIVar14 != null) && (lVar13 = func_0x02600b70(pIVar14,(((pSVar12.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02b7432c;
						if (4 < (uint)pSVar12.Length) {
							pSVar12[4] = pIVar14;
							func_0x026009b8(pSVar12.m_Items + 4,pIVar14);
							pSVar11 = System_String.Format("I. {0} windows, every one glazed ({1} panes; nothing else in them: {2}), >= 1.0 x 0.9 m ({3} smaller); doorways / garages all open ({4} closed)",pSVar12);
							if (this != null) {
								Wardraft_Dev_WinterMapSelfTest.Check(this,bVar2,pSVar11,pMVar39);
								iStack_120 = iStack_174;
								pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_120);
								pSVar11 = System_String.Format("I. every door / garage (and every window once its glass is broken) is passable by a player-sized capsule (r 0.3 m) ({0} blocked)",pIVar14);
								Wardraft_Dev_WinterMapSelfTest.Check(this,iStack_174 == 0,pSVar11,pMVar39);
								if (*ppUVar48 != null) {
									pWVar21 =  UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar48,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapBuildingInfo>__);
									ppWVar55 = &__this_00.infos;
									*ppWVar55 = pWVar21;
									func_0x026009b8(ppWVar55,pWVar21);
									pSVar57 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
									System_Text_StringBuilder.ctor(pSVar57);
									pWVar21 = *ppWVar55;
									if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_13 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_8;
									if (__this_13 == null) {
										if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
										__this_13 =  func_0x02600c80(System_Func<MapBuildingInfo,_float>_TypeInfo);
										System_Func<object,_float>.ctor(__this_13,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_8__,null);
										ppSVar22 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_8;
										*ppSVar22 = __this_13;
										func_0x026009b8(ppSVar22,__this_13);
									}
									pSVar23 = System_Linq_Enumerable.OrderBy<object,_float>(pWVar21, __this_13,  Method_System_Linq_Enumerable_OrderBy<MapBuildingInfo,_float>__);
									if (pSVar23 != null) {
										lVar13 = *(long *)pSVar23;
										uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
										if (uVar44 != 0) {
											piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
											do {
												if (*(System_Collections_Generic_IEnumerable_MapBuildingInfo__c **) (piVar46 + -2) == System_Collections_Generic_IEnumerable<MapBuildingInfo>_TypeInfo) {
													puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
													goto LAB_02b72960;
												}
												uVar44 = uVar44 - 1;
												piVar46 = piVar46 + 4;
											} while (uVar44 != 0);
										}
										puVar24 = (undefined8 *) func_0x025e35b8(pSVar23, System_Collections_Generic_IEnumerable<MapBuildingInfo>_TypeInfo,0);
		LAB_02b72960:
										plVar25 = (long *)(*(code *)*puVar24)(pSVar23,puVar24[1]);
										do {
											lVar13 = *plVar25;
											uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
											if (uVar44 != 0) {
												piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
												do {
													if (*(System_Collections_IEnumerator_c **)(piVar46 + -2) == System_Collections_IEnumerator_TypeInfo) {
														puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
														goto LAB_02b729d0;
													}
													uVar44 = uVar44 - 1;
													piVar46 = piVar46 + 4;
												} while (uVar44 != 0);
											}
											puVar24 = (undefined8 *) func_0x025e35b8(plVar25,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b729d0:
											uVar44 = (*(code *)*puVar24)(plVar25,puVar24[1]);
											if ((uVar44 & 1) == 0) {
												if (plVar25 == (long *)0x0) goto LAB_02b72b08;
												lVar13 = *plVar25;
												uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
												if (uVar44 == 0) goto LAB_02b72ae0;
												piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
												goto LAB_02b72ac8;
											}
											lVar13 = *plVar25;
											uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
											if (uVar44 != 0) {
												piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
												do {
													if (*(System_Collections_Generic_IEnumerator_MapBuildingInfo__c **) (piVar46 + -2) == System_Collections_Generic_IEnumerator<MapBuildingInfo>_TypeInfo) {
														puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
														goto LAB_02b72a34;
													}
													uVar44 = uVar44 - 1;
													piVar46 = piVar46 + 4;
												} while (uVar44 != 0);
											}
											puVar24 = (undefined8 *) func_0x025e35b8(plVar25, System_Collections_Generic_IEnumerator<MapBuildingInfo>_TypeInfo,0);
		LAB_02b72a34:
											pUVar10 = (*(code *)*puVar24)(plVar25,puVar24[1]);
											pSVar11 = UnityEngine_Object.get_name(pUVar10);
											auStack_110._0_4_ = *(float *)((long)&pUVar10[2].klass + 4);
											pIVar14 = func_0x02600b74(float_TypeInfo,auStack_110);
											pSVar11 = System_String.Format("{0} {1:F1}, ",pSVar11,pIVar14);
											System_Text_StringBuilder.Append(pSVar57,pSVar11);
										} while( true );
									}
								}
							}
							goto LAB_02b74324;
						}
					}
				}
			}
		}
		goto LAB_02b74328;
		while( true ) {
			uVar44 = uVar44 - 1;
			piVar46 = piVar46 + 4;
			if (uVar44 == 0) break;
		LAB_02b72ac8:
			if (*(System_IDisposable_c **)(piVar46 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
				goto LAB_02b72afc;
			}
		}
		LAB_02b72ae0:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar25,System_IDisposable_TypeInfo,0);
		LAB_02b72afc:
		(*(code *)*puVar24)(plVar25,puVar24[1]);
		LAB_02b72b08:
		pWVar21 = *ppWVar55;
		if (pWVar21 == null) goto LAB_02b74324;
		if ((int)pWVar21.Length < 1) {
			fVar5 = 0.0;
		}
		else {
			fVar5 = 0.0;
			uVar45 = pWVar21.Length & 0xffffffff;
			pWVar41 = pWVar21;
			uVar44 = 0;
			do {
				uVar1 = uVar44 + 1;
				if ((int)uVar1 < (int)uVar45) {
					uVar58 = uVar1 & 0xffffffff;
					uVar47 = uVar45;
					do {
						if (uVar45 <= uVar44) goto LAB_02b74328;
						__this_03 = pWVar41[uVar44];
						if (__this_03 == null) goto LAB_02b74324;
						uVar4 = (uint)uVar58;
						if ((uint)uVar47 <= uVar4) goto LAB_02b74328;
						pWVar42 = pWVar41[(int)uVar4];
						if (pWVar42 == null) goto LAB_02b74324;
						fVar68 = (__this_03.min).x;
						fVar62 = (__this_03.min).y;
						fVar60 = (pWVar42.min).x;
						fVar64 = (pWVar42.min).y;
						fVar65 = fVar68 - (fVar60 + ((pWVar42.max).x - fVar60));
						fVar59 = fVar62 - (fVar64 + ((pWVar42.max).y - fVar64));
						uVar45 = CONCAT44(fVar59,fVar65);
						fVar60 = fVar60 - (fVar68 + ((__this_03.max).x - fVar68));
						fVar64 = fVar64 - (fVar62 + ((__this_03.max).y - fVar62));
						uVar63 = NEON_fmax(uVar45 ^ (uVar45 ^ CONCAT44(fVar64,fVar60)) & ~CONCAT44(-(uint)(fVar64 < fVar59),-(uint)(fVar60 < fVar65)),0,4);
						fVar68 = (float)((ulong)uVar63 >> 0x20);
						if ((SQRT((float)uVar63 * (float)uVar63 + fVar68 * fVar68) < 6.0) && (ABS(__this_03.topHeight - pWVar42.topHeight) < 0.4)) {
							pSVar49 = this.log;
							pSVar11 = UnityEngine_Object.get_name(__this_03);
							pWVar21 = *ppWVar55;
							if (pWVar21 == null) goto LAB_02b74324;
							if ((uint)pWVar21.Length <= uVar4) goto LAB_02b74328;
							if (pWVar21[(int)uVar4] == null) goto LAB_02b74324;
							pSVar26 = UnityEngine_Object.get_name(pWVar21[(int)uVar4]);
							pSVar11 = System_String.Concat("   same height: ",pSVar11," / ",pSVar26);
							if (pSVar49 == null) goto LAB_02b74324;
							fVar5 = (float)((int)fVar5 + 1);
							System_Text_StringBuilder.AppendLine(pSVar49,pSVar11);
							pWVar21 = *ppWVar55;
						}
						if (pWVar21 == null) goto LAB_02b74324;
						uVar47 = pWVar21.Length;
						uVar58 = (ulong)(uVar4 + 1);
						uVar45 = uVar47 & 0xffffffff;
						pWVar41 = pWVar21;
					} while ((int)(uVar4 + 1) < (int)uVar47);
				}
				uVar4 = (uint)pWVar41.Length;
				uVar45 = (ulong)uVar4;
				uVar44 = uVar1;
			} while ((long)uVar1 < (long)(int)uVar4);
		}
		pSVar11 = "   heights (m): ";
		pSVar49 = this.log;
		if (pSVar57 == null) {
			pSVar26 = 0x0;
		}
		else {
			pSVar26 =  (*(pSVar57.klass.vtable)._3_ToString.methodPtr) (pSVar57,(pSVar57.klass.vtable)._3_ToString.method);
		}
		pSVar11 = System_String.Concat(pSVar11,pSVar26);
		if (pSVar49 == null) goto LAB_02b74324;
		System_Text_StringBuilder.AppendLine(pSVar49,pSVar11);
		pWVar21 = *ppWVar55;
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar52 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_2;
		if (pSVar52 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar52 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar52,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_2__, 0x0);
			ppSVar27 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_2;
			*ppSVar27 = pSVar52;
			func_0x026009b8(ppSVar27,pSVar52);
		}
		pSVar18 = System_Linq_Enumerable.Where<object>(pWVar21, pSVar52, Method_System_Linq_Enumerable_Where<MapBuildingInfo>__);
		source_00 = System_Linq_Enumerable.ToList<object>(pSVar18, Method_System_Linq_Enumerable_ToList<MapBuildingInfo>__);
		if (fVar5 == 0.0) {
			if (source_00 == null) goto LAB_02b74324;
			if (*(int *)(source_00 + 0x18) != 3) goto LAB_02b72e44;
			pSVar28 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar28,__this_00, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_0_<V3Checks>b__3__, 0x0);
			bVar2 = System_Linq_Enumerable.All<object>(source_00, pSVar28, Method_System_Linq_Enumerable_All<MapBuildingInfo>__);
		}
		else {
		LAB_02b72e44:
			bVar2 = false;
		}
		auStack_110._0_4_ = fVar5;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar26 = "I. height variety: no neighbours within 0.4 m of each other ({0}); 3 watchtowers, all taller than every building ({1} m)";
		pSVar11 = ", ";
		__this_14 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_4;
		if (__this_14 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_14 =  func_0x02600c80(System_Func<MapBuildingInfo,_string>_TypeInfo);
			System_Func<object,_object>.ctor(__this_14,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_4__, 0x0);
			ppSVar29 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_4;
			*ppSVar29 = __this_14;
			func_0x026009b8(ppSVar29,__this_14);
		}
		values =  System_Linq_Enumerable.Select<object,_object>(source_00, __this_14,  Method_System_Linq_Enumerable_Select<MapBuildingInfo,_string>__);
		pSVar11 = System_String.Join(pSVar11,values);
		pMVar39 = 0x0;
		pSVar11 = System_String.Format(pSVar26,pIVar14,pSVar11);
		Wardraft_Dev_WinterMapSelfTest.Check(this,bVar2,pSVar11,pMVar39);
		if (*ppUVar48 != null) {
			pUVar7 = UnityEngine_Transform.Find(*ppUVar48,"Interiors");
			if (*ppUVar48 != null) {
				pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar48,true,  Method_UnityEngine_Component_GetComponentsInChildren<LightMarker>__);
				pWVar21 = *ppWVar55;
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				pSVar52 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_11;
				if (pSVar52 == null) {
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
					}
					pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
					pSVar52 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(pSVar52,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_11__, 0x0);
					ppSVar27 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_11;
					*ppSVar27 = pSVar52;
					func_0x026009b8(ppSVar27,pSVar52);
				}
				pSVar18 = System_Linq_Enumerable.Where<object>(pWVar21, pSVar52,  Method_System_Linq_Enumerable_Where<MapBuildingInfo>__);
				if (pSVar18 != null) {
					lVar13 = *(long *)pSVar18;
					uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar44 != 0) {
						piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerable_MapBuildingInfo__c **)(piVar46 + -2) == System_Collections_Generic_IEnumerable<MapBuildingInfo>_TypeInfo) {
								puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
								goto LAB_02b730b0;
							}
							uVar44 = uVar44 - 1;
							piVar46 = piVar46 + 4;
						} while (uVar44 != 0);
					}
					puVar24 = (undefined8 *) func_0x025e35b8(pSVar18, System_Collections_Generic_IEnumerable<MapBuildingInfo>_TypeInfo,0);
		LAB_02b730b0:
					plVar25 = (long *)(*(code *)*puVar24)(pSVar18,puVar24[1]);
					fVar5 = 0.0;
					fVar68 = 0.0;
					do {
						lVar13 = *plVar25;
						uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
						if (uVar44 != 0) {
							piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar46 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
									goto LAB_02b73138;
								}
								uVar44 = uVar44 - 1;
								piVar46 = piVar46 + 4;
							} while (uVar44 != 0);
						}
						puVar24 = (undefined8 *)func_0x025e35b8(plVar25,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b73138:
						uVar44 = (*(code *)*puVar24)(plVar25,puVar24[1]);
						if ((uVar44 & 1) == 0) {
							if (plVar25 == (long *)0x0) goto LAB_02b733b0;
							lVar13 = *plVar25;
							uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
							if (uVar44 == 0) goto LAB_02b73388;
							piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
							goto LAB_02b73370;
						}
						lVar13 = *plVar25;
						uVar44 = (ulong)*(ushort *)(lVar13 + 0x12e);
						if (uVar44 != 0) {
							piVar46 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_MapBuildingInfo__c **)(piVar46 + -2) == System_Collections_Generic_IEnumerator<MapBuildingInfo>_TypeInfo) {
									puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
									goto LAB_02b7319c;
								}
								uVar44 = uVar44 - 1;
								piVar46 = piVar46 + 4;
							} while (uVar44 != 0);
						}
						puVar24 = (undefined8 *) func_0x025e35b8(plVar25, System_Collections_Generic_IEnumerator<MapBuildingInfo>_TypeInfo,0);
		LAB_02b7319c:
						pUVar10 = (*(code *)*puVar24)(plVar25,puVar24[1]);
						__this_04 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_2_TypeInfo);
						Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_2.ctor(__this_04);
						__this_04.CS___8__locals1 = __this_00;
						func_0x026009b8();
						uVar63 = *(undefined8 *)((long)&pUVar10[1].monitor + 4);
						uVar61 = *(undefined8 *)((long)&pUVar10[1].m_CachedPtr + 4);
						fVar65 = (float)uVar63 + 0.3;
						fVar62 = (float)((ulong)uVar63 >> 0x20) + 0.3;
						(__this_04.rect).m_XMin = fVar65;
						(__this_04.rect).m_YMin = fVar62;
						(__this_04.rect).m_Width = ((float)uVar61 + -0.3) - fVar65;
						(__this_04.rect).m_Height = ((float)((ulong)uVar61 >> 0x20) + -0.3) - fVar62;
						source_01 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
						pSVar28 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
						System_Func<object,_bool>.ctor(pSVar28,__this_04, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_2_<V3Checks>b__12__, 0x0);
						fVar65 = (float)System_Linq_Enumerable.Count<object>(source_01, pSVar28,  Method_System_Linq_Enumerable_Count<Collider>__);
						if ((int)fVar65 < 2) {
							fVar5 = (float)((int)fVar5 + 1);
							pSVar57 = this.log;
							pSVar11 = UnityEngine_Object.get_name(pUVar10);
							auStack_110._0_4_ = *(undefined4 *)&pUVar10[1].monitor;
							pIVar14 =  func_0x02600b74(Wardraft_Maps_BuildingPurpose_TypeInfo,auStack_110);
							fStack_f4 = fVar65;
							pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_f4);
							pSVar11 = System_String.Format("   {0} ({1}): only {2} props",pSVar11,pIVar14,pIVar16);
							System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
						}
						pSVar28 =  func_0x02600c80(System_Func<LightMarker,_bool>_TypeInfo);
						System_Func<object,_bool>.ctor(pSVar28,__this_04, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass30_2_<V3Checks>b__13__, 0x0);
						bVar2 = System_Linq_Enumerable.Any<object>(pSVar12, pSVar28, Method_System_Linq_Enumerable_Any<LightMarker>__);
						fVar68 = (float)((int)fVar68 + (~(uint)bVar2 & 1));
					} while( true );
				}
			}
		}
		goto LAB_02b74324;
		while( true ) {
			uVar44 = uVar44 - 1;
			piVar46 = piVar46 + 4;
			if (uVar44 == 0) break;
		LAB_02b73370:
			if (*(System_IDisposable_c **)(piVar46 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar13 + (long)*piVar46 * 0x10 + 0x138);
				goto LAB_02b733a4;
			}
		}
		LAB_02b73388:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar25,System_IDisposable_TypeInfo,0);
		LAB_02b733a4:
		(*(code *)*puVar24)(plVar25,puVar24[1]);
		LAB_02b733b0:
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_10 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_5;
		if (__this_10 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_10 =  func_0x02600c80(System_Func<MapOpening,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_10,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_5__, 0x0);
			ppSVar30 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_5;
			*ppSVar30 = __this_10;
			func_0x026009b8(ppSVar30,__this_10);
		}
		fVar65 = (float)System_Linq_Enumerable.Count<object>(pSVar8, __this_10, Method_System_Linq_Enumerable_Count<MapOpening>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_15 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_6;
		if (__this_15 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_15 =  func_0x02600c80(System_Func<LightMarker,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_15,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_6__, 0x0);
			ppSVar31 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_6;
			*ppSVar31 = __this_15;
			func_0x026009b8(ppSVar31,__this_15);
		}
		fVar62 = (float)System_Linq_Enumerable.Count<object>(pSVar12, __this_15,  Method_System_Linq_Enumerable_Count<LightMarker>__);
		if ((*ppWVar55 == null) || (source_00 == null)) goto LAB_02b74324;
		auStack_110._0_4_ = (int)(*ppWVar55).Length - *(int *)(source_00 + 0x18);
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
		fStack_f4 = fVar5;
		pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_f4);
		pMVar39 = 0x0;
		pSVar11 = System_String.Format("I. every building is furnished by its purpose ({0} buildings, {1} empty)",pIVar14,pIVar16);
		Wardraft_Dev_WinterMapSelfTest.Check(this,fVar5 == 0.0,pSVar11,pMVar39);
		auStack_110._0_4_ = fVar68;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
		fStack_f4 = fVar62;
		pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_f4);
		fStack_114 = fVar65;
		pIVar32 = func_0x02600b74(int_TypeInfo,&fStack_114);
		pSVar11 = System_String.Format("I. light markers: a ceiling light in every building ({0} without), a lamp over every garage ({1} / {2})",pIVar14,pIVar16,pIVar32);
		Wardraft_Dev_WinterMapSelfTest.Check(this,fVar68 == 0.0 && fVar62 == fVar65,pSVar11,pIVar32);
		if (*ppUVar48 == null) goto LAB_02b74324;
		pUVar7 = UnityEngine_Transform.Find(*ppUVar48,"Scenery");
		__this_05 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(__this_05, Method_System_Collections_Generic_HashSet<string>__ctor__);
		if ((*ppUVar48 == null) || (pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar48,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__), pSVar8 == null)) goto LAB_02b74324;
		uVar4 = (uint)pSVar8.Length;
		if ((int)uVar4 < 1) {
			fVar68 = 0.0;
			fStack_14c = 0.0;
			fVar65 = 0.0;
			fVar5 = 0.0;
		LAB_02b73d38:
			if (__this_05 == null) goto LAB_02b74324;
			bVar2 = __this_05._count < 0x31;
		}
		else {
			fStack_14c = 0.0;
			uVar50 = 0;
			fVar5 = 0.0;
			fVar65 = 0.0;
			fVar68 = 0.0;
			do {
				if (uVar4 <= uVar50) goto LAB_02b74328;
				pUVar10 = pSVar8[(int)uVar50];
				if ((pUVar10 == null) || (pUVar9 = UnityEngine_Component.get_transform(pUVar10), pUVar9 == null)) goto LAB_02b74324;
				bVar2 = UnityEngine_Transform.IsChildOf(pUVar9,pUVar7);
				if (bVar2) {
					pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar33,null);
					if (bVar2) {
						pUVar10 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
						if (pUVar10 == null) goto LAB_02b74324;
						pSVar11 = UnityEngine_Object.get_name(pUVar10);
						bVar2 = System_String.op_Equality(pSVar11,"Mat_Foliage");
						if (bVar2) {
							fVar5 = (float)((int)fVar5 + 1);
							goto LAB_02b73cfc;
						}
					}
					fVar68 = (float)((int)fVar68 + 1);
				}
				else {
					pSVar11 = UnityEngine_Object.get_name(pUVar10);
					if (pSVar11 == null) goto LAB_02b74324;
					bVar2 = System_String.StartsWith(pSVar11,"Shards_");
					if (!bVar2) {
						pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar33,null);
						pSVar11 = "";
						if (bVar2) {
							__this_06 = UnityEngine_Renderer.get_sharedMaterial(pUVar10);
							if ((__this_06 == null) || (pUVar33 =  UnityEngine_Material.get_shader(__this_06), pUVar33 == null)) goto LAB_02b74324;
							pSVar11 = UnityEngine_Object.get_name(pUVar33);
						}
						pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar33,null);
						if (bVar2) {
							pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
							if ((pUVar33 == null) || (pSVar26 = UnityEngine_Object.get_name(pUVar33), pSVar26 == null)) goto LAB_02b74324;
							bVar2 = System_String.StartsWith(pSVar26,"Mat_");
							if ((!bVar2) || ((((bVar2 = System_String.op_Equality(pSVar11,"WARDRAFT/WinterSurface"), !bVar2 && (bVar2 = System_String.op_Equality(pSVar11,"WARDRAFT/WindowGlass"), !bVar2)) && (bVar2 = System_String.op_Equality(pSVar11,"WARDRAFT/ChainLink"), !bVar2)) && ((bVar2 = System_String.op_Equality(pSVar11,"WARDRAFT/CctvScreen"), !bVar2 && (bVar2 = System_String.op_Equality(pSVar11,"WARDRAFT/GlowBillboard"), !bVar2)))))) goto LAB_02b73970;
							pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
							if ((pUVar33 == null) || (pSVar11 = UnityEngine_Object.get_name(pUVar33), __this_05 == null)) goto LAB_02b74324;
							System_Collections_Generic_HashSet<object>.Add(__this_05,pSVar11, Method_System_Collections_Generic_HashSet<string>_Add__);
						}
						else {
		LAB_02b73970:
							fVar68 = (float)((int)fVar68 + 1);
							if ((int)fVar68 < 4) {
								pSVar57 = this.log;
								pSVar11 = UnityEngine_Object.get_name(pUVar10);
								pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar33,null);
								pSVar15 = ": ";
								pSVar26 = "   material ";
								str3 = "none";
								if (bVar2) {
									pUVar33 =  UnityEngine_Renderer.get_sharedMaterial(pUVar10);
									if (pUVar33 == null) goto LAB_02b74324;
									str3 = UnityEngine_Object.get_name(pUVar33);
								}
								pSVar11 = System_String.Concat(pSVar26,pSVar11,pSVar15,str3);
								if (pSVar57 == null) goto LAB_02b74324;
								System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
							}
						}
						__this_07 =  UnityEngine_Component.GetComponent<object>(pUVar10,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
						if (__this_07 == null) {
							pUVar33 = 0x0;
						}
						else {
							if (__this_07 == null) goto LAB_02b74324;
							pUVar33 =  UnityEngine_MeshFilter.get_sharedMesh(__this_07);
						}
						pUVar9 = UnityEngine_Component.get_transform(pUVar10);
						pMVar39 = extraout_x1;
						if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
							pMVar39 = extraout_x1_00;
						}
						bVar2 = Wardraft_Dev_WinterMapSelfTest.MovingDoorPart(pUVar9,pMVar39);
						if (!bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar33,null);
							if (bVar2) {
		LAB_02b73b28:
								iVar6 = UnityEngine_Renderer.get_lightmapIndex(pUVar10);
								if (((-1 < iVar6) && (iVar6 = UnityEngine_Renderer.get_lightmapIndex(pUVar10), iVar6 < 0xfffe)) && (fStack_14c = (float)((int)fStack_14c + 1), (int)fStack_14c < 9)) {
									pSVar57 = this.log;
									pUVar9 = UnityEngine_Component.get_transform(pUVar10);
									if (pUVar9 == null) goto LAB_02b74324;
									pUVar9 = UnityEngine_Transform.get_parent(pUVar9);
									pSVar11 = "   no uv2: ";
									if (pUVar9 == null) {
										pSVar26 = 0x0;
									}
									else {
										if (pUVar9 == null) goto LAB_02b74324;
										pSVar26 = UnityEngine_Object.get_name(pUVar9);
									}
									pSVar15 = UnityEngine_Object.get_name(pUVar10);
									pSVar11 = System_String.Concat(pSVar11,pSVar26,"/",pSVar15);
									if (pSVar57 == null) goto LAB_02b74324;
									System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
								}
							}
							else {
								if (pUVar33 == null) goto LAB_02b74324;
								bVar2 = UnityEngine_Mesh.HasVertexAttribute(pUVar33,5);
								if (!bVar2) goto LAB_02b73b28;
							}
							__this_08 = UnityEngine_Component.get_gameObject(pUVar10);
							if (__this_08 == null) goto LAB_02b74324;
							bVar2 = UnityEngine_GameObject.get_isStatic(__this_08);
							if ((!bVar2) && (fVar65 = (float)((int)fVar65 + 1), (int)fVar65 < 9)) {
								pSVar57 = this.log;
								pUVar9 = UnityEngine_Component.get_transform(pUVar10);
								if (pUVar9 == null) goto LAB_02b74324;
								pUVar9 = UnityEngine_Transform.get_parent(pUVar9);
								pSVar11 = "   not static: ";
								if (pUVar9 == null) {
									pSVar26 = 0x0;
								}
								else {
									if (pUVar9 == null) goto LAB_02b74324;
									pSVar26 = UnityEngine_Object.get_name(pUVar9);
								}
								pSVar15 = UnityEngine_Object.get_name(pUVar10);
								pSVar11 = System_String.Concat(pSVar11,pSVar26,"/",pSVar15);
								if (pSVar57 == null) goto LAB_02b74324;
								System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
							}
						}
					}
				}
		LAB_02b73cfc:
				uVar4 = (uint)pSVar8.Length;
				uVar50 = uVar50 + 1;
			} while ((int)uVar50 < (int)uVar4);
			if (fVar68 == 0.0) goto LAB_02b73d38;
			if (__this_05 == null) goto LAB_02b74324;
			bVar2 = false;
		}
		auStack_110._0_4_ = __this_05._count;
		pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
		fStack_f4 = fVar68;
		pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_f4);
		fStack_114 = fVar5;
		pIVar32 = func_0x02600b74(int_TypeInfo,&fStack_114);
		pSVar11 = System_String.Format("I. every map renderer uses the map's shared material set ({0} Mat_* on the map shaders, <= 48), every tree Mat_Foliage ({1} others; {2} scenery renderers)",pIVar14,pIVar16,pIVar32);
		Wardraft_Dev_WinterMapSelfTest.Check(this,bVar2,pSVar11,pIVar32);
		if (*ppUVar48 != null) {
			pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar48,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			__this_16 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_7;
			if (__this_16 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				pWVar54 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				__this_16 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
				pIVar32 = 0x0;
				System_Func<object,_bool>.ctor(__this_16,pWVar54, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V3Checks>b__30_7__, 0x0);
				ppSVar34 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__30_7;
				*ppSVar34 = __this_16;
				func_0x026009b8(ppSVar34,__this_16);
			}
			fVar5 = (float)System_Linq_Enumerable.Count<object>(pSVar8, __this_16, Method_System_Linq_Enumerable_Count<Transform>__);
			auStack_110._0_4_ = fVar5;
			pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
			pSVar11 = System_String.Format("I. no backdrop rings (removed in 2B; the forest wall does that job): {0} found",pIVar14);
			Wardraft_Dev_WinterMapSelfTest.Check(this,fVar5 == 0.0,pSVar11,pIVar32);
			auStack_110._0_4_ = fStack_14c;
			pIVar14 = func_0x02600b74(int_TypeInfo,auStack_110);
			fStack_f4 = fVar65;
			pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_f4);
			pMVar39 = 0x0;
			pSVar11 = System_String.Format("I. every static mesh has lightmap UVs ({0} without) and is marked Static ({1} not)",pIVar14,pIVar16);
			Wardraft_Dev_WinterMapSelfTest.Check(this,fStack_14c == 0.0 && fVar65 == 0.0,pSVar11,pMVar39);
			pUVar7 = *ppUVar48;
			if ((Wardraft_Dev_MapGlitchScan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_09 = Wardraft_Dev_MapGlitchScan.Scan(pUVar7);
			if (__this_09 == null) goto LAB_02b74324;
			pSVar57 = this.log;
			pSVar11 = Wardraft_Dev_MapGlitchScan_Result.Summary(__this_09,3);
			if (pSVar11 == null) goto LAB_02b74324;
			pMVar39 = 0x0;
			pSVar11 = System_String.Replace(pSVar11,"\n"," | ");
			pSVar11 = System_String.Concat("   glitch scan: ",pSVar11);
			if (pSVar57 == null) goto LAB_02b74324;
			System_Text_StringBuilder.AppendLine(pSVar57,pSVar11);
			iVar6 = Wardraft_Dev_MapGlitchScan_Result.get_Total(__this_09);
			fStack_114 = (float)Wardraft_Dev_MapGlitchScan_Result.get_Total(__this_09);
			pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_114);
			pSVar11 = System_String.Format("I. glitch scan in Play (invisible colliders, visible parts without collider, floating; boxes are static-batched here): {0} hits",pIVar14);
			Wardraft_Dev_WinterMapSelfTest.Check(this,iVar6 == 0,pSVar11,pMVar39);
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = UnityEngine_Application.get_dataPath();
			if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_IO_Path_TypeInfo);
			}
			pSVar11 = System_IO_Path.Combine(pSVar11,"../Docs/maps/winter_glitch_scan.txt");
			bVar2 = System_IO_File.Exists(pSVar11);
			if (bVar2) {
				pSVar35 = System_IO_File.ReadAllLines(pSVar11);
				if (pSVar35 == null) goto LAB_02b74324;
				if ((int)pSVar35.Length == 0) goto LAB_02b74328;
				ppSVar43 = pSVar35.m_Items;
			}
			else {
				ppSVar43 = &"missing";
			}
			pSVar11 = *ppSVar43;
			if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar36 = System_Text_RegularExpressions_Regex.Match(pSVar11,"\\): (\\d+) hits");
			if (pSVar36 != null) {
				bVar2 = System_Text_RegularExpressions_Group.get_Success(pSVar36);
				if (bVar2) {
					pSVar37 =  (**(code **)(*(long *)pSVar36 + 0x188)) (pSVar36,*(undefined8 *)(*(long *)pSVar36 + 400));
					if ((pSVar37 == null) || (pSVar38 = System_Text_RegularExpressions_GroupCollection.get_Item(pSVar37,1), pSVar38 == null)) goto LAB_02b74324;
					pSVar26 = System_Text_RegularExpressions_Capture.get_Value(pSVar38);
					bVar2 = System_String.op_Equality(pSVar26,"0");
				}
				else {
					bVar2 = false;
				}
				pMVar39 = 0x0;
				pSVar11 = System_String.Concat("I. full edit-mode glitch scan of the last build: '",pSVar11,"'");
				Wardraft_Dev_WinterMapSelfTest.Check(this,bVar2,pSVar11,pMVar39);
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar11 = UnityEngine_Application.get_dataPath();
				if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_IO_Path_TypeInfo);
				}
				pSVar11 = System_IO_Path.Combine(pSVar11,"../Docs/maps/winter_zfight_scan.txt");
				bVar2 = System_IO_File.Exists(pSVar11);
				if (bVar2) {
					pSVar35 = System_IO_File.ReadAllLines(pSVar11);
					if (pSVar35 == null) goto LAB_02b74324;
					if ((int)pSVar35.Length == 0) {
		LAB_02b74328:
						ThrowIndexOutOfRangeException();
					}
					ppSVar43 = pSVar35.m_Items;
				}
				else {
					ppSVar43 = &"missing";
				}
				pSVar11 = *ppSVar43;
				if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar36 = System_Text_RegularExpressions_Regex.Match(pSVar11,"\\): (\\d+) pairs");
				if (pSVar36 != null) {
					bVar2 = System_Text_RegularExpressions_Group.get_Success(pSVar36);
					if (bVar2) {
						pSVar37 =  (**(code **)(*(long *)pSVar36 + 0x188)) (pSVar36,*(undefined8 *)(*(long *)pSVar36 + 400));
						if ((pSVar37 == null) || (pSVar38 = System_Text_RegularExpressions_GroupCollection.get_Item(pSVar37,1), pSVar38 == null)) goto LAB_02b74324;
						pSVar26 = System_Text_RegularExpressions_Capture.get_Value(pSVar38);
						bVar2 = System_String.op_Equality(pSVar26,"0");
					}
					else {
						bVar2 = false;
					}
					pMVar39 = 0x0;
					pSVar11 = System_String.Concat("I. z-fight scan of the last build (same-facing faces within 2 mm overlapping, every renderer): '",pSVar11,"'");
					Wardraft_Dev_WinterMapSelfTest.Check(this,bVar2,pSVar11,pMVar39);
					Wardraft_Dev_WinterMapSelfTest.V4Checks(this,map,pSVar11);
					return;
				}
			}
		}
		LAB_02b74324:
		ThrowNullReferenceException();
	}

	private void V4Checks(MapDefinition map)
	{
		int iVar1;
		longlong *plVar2;
		byte bVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		void **ppvVar8;
		longlong *plVar9;
		void **ppvVar10;
		bool bVar11;
		bool bVar12;
		int iVar13;
		int iVar14;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass31_0_o *__this_00;
		UnityEngine_Transform_o *root;
		System_Object_array *pSVar15;
		System_Func_Transform__bool__o **ppSVar16;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar17;
		undefined8 *puVar18;
		long *plVar19;
		UnityEngine_Transform_o *pUVar20;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass31_1_o *__this_01;
		System_Collections_IEnumerator_o *pSVar21;
		VirtualInvokeData *pVVar22;
		UnityEngine_Transform_o *pUVar23;
		UnityEngine_Object_o *pUVar24;
		UnityEngine_Object_o *pUVar25;
		long *plVar26;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar27;
		System_Func_T__TResult__o *pSVar28;
		System_Linq_IOrderedEnumerable_TSource__o *pSVar29;
		UnityEngine_Transform_o *pUVar30;
		System_Func_float__float__o **ppSVar31;
		undefined8 uVar32;
		System_Collections_Generic_List_float__o *pSVar33;
		Il2CppObject *pIVar34;
		Il2CppObject *pIVar35;
		System_String_o *pSVar36;
		System_Func_FarDetailCuller__bool__o **ppSVar37;
		System_Collections_Generic_List_object__o *pSVar38;
		Wardraft_Dev_WinterMapSelfTest_c *method_00;
		UnityEngine_Collider_o *pUVar39;
		System_String_array *values;
		Wardraft_Dev_ColliderAudit_Result_o *__this_02;
		Wardraft_Maps_TreeLodSwitcher_o *__this_03;
		UnityEngine_Camera_o *__this_04;
		UnityEngine_Renderer_o *pUVar40;
		Il2CppObject *arg2;
		System_Collections_Generic_List_Vector3__o *__this_05;
		System_Collections_Generic_List_SpawnPoint__o *__this_06;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass31_2_o *__this_07;
		System_Func_Vector3__Vector3__o *__this_08;
		System_Func_Vector3__bool__o *__this_09;
		long lVar41;
		System_Collections_Generic_IEnumerable_IGrouping_TKey__TSource___o *pSVar42;
		System_Collections_Generic_List_TSource__o *values_00;
		System_String_o *arg1;
		System_Object_array *pSVar43;
		MethodInfo *pMVar44;
		int index;
		uint uVar45;
		long lVar46;
		System_Collections_IEnumerator_c *pSVar47;
		ulong uVar48;
		UnityEngine_Vector3_StaticFields *pUVar49;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar50;
		UnityEngine_Vector3_array *pUVar51;
		System_Single_array *pSVar52;
		ulong uVar53;
		int *piVar54;
		Wardraft_Maps_MapDefinition_o **ppWVar55;
		System_Func_Transform__bool__o *pSVar56;
		System_Func_FarDetailCuller__bool__o *__this_10;
		System_Collections_Generic_List_LootSpawnPoint__o *pSVar57;
		System_Func_MapBuildingInfo__bool__o *__this_11;
		System_Func_MapBuildingInfo__float__o *__this_12;
		System_Func_MapRoom__RoomType__o *__this_13;
		System_Func_IGrouping_RoomType__MapRoom___RoomType__o *__this_14;
		System_Func_ClimbOpening__Transform__o *pSVar58;
		float *pfVar59;
		ulonglong uVar60;
		void **ppvVar61;
		Wardraft_Maps_MapDefinition_o *pWVar62;
		longlong *plVar63;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar64;
		System_Func_LootSpawnPoint__bool__o *__this_15;
		UnityEngine_Transform_o **ppUVar65;
		System_Text_StringBuilder_o *pSVar66;
		System_Func_float__float__o *pSVar67;
		float fVar68;
		float fVar69;
		float fVar70;
		undefined4 uVar71;
		ulong in_d1;
		undefined4 uVar72;
		ulong in_d2;
		uint uVar74;
		undefined8 uVar73;
		undefined4 uVar75;
		undefined4 uVar76;
		float fVar77;
		float fVar78;
		float fVar79;
		float fVar80;
		float fVar81;
		float fVar82;
		float fVar83;
		float fVar84;
		float fVar85;
		float fVar86;
		float fVar87;
		UnityEngine_Vector3_o UVar88;
		UnityEngine_Vector3_o UVar89;
		UnityEngine_Vector3_o UVar90;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o start;
		UnityEngine_Vector3_o start_00;
		UnityEngine_Vector3_o start_01;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o end;
		UnityEngine_Vector3_o end_00;
		UnityEngine_Vector3_o end_01;
		float fStack_200;
		float fStack_1fc;
		float fStack_1cc;
		int iStack_18c;
		undefined1 auStack_188 [24];
		undefined1 auStack_170 [8];
		float fStack_168;
		float fStack_164;
		UnityEngine_Object_o *pUStack_160;
		float fStack_158;
		float fStack_154;
		System_Collections_Generic_List_Enumerator_T__o SStack_150;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		float fStack_f4;
		UnityEngine_RaycastHit_o UStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		fStack_f4 = 0.0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._current = 0x0;
		SStack_130._list = 0x0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._current = 0x0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		SStack_150._list = 0x0;
		SStack_150._index = 0;
		SStack_150._version = 0;
		SStack_150._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_0_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_0.ctor(__this_00);
		if (__this_00 != null) {
			ppWVar55 = &__this_00.map;
			*ppWVar55 = map;
			func_0x026009b8(ppWVar55,map);
			if ((*ppWVar55 != null) && (root = UnityEngine_Component.get_transform(*ppWVar55), root != null)) {
				pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				pSVar56 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_6;
				if (pSVar56 == null) {
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
					}
					pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
					pSVar56 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(pSVar56,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_6__, 0x0);
					ppSVar16 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_6;
					*ppSVar16 = pSVar56;
					func_0x026009b8(ppSVar16,pSVar56);
				}
				pSVar17 = System_Linq_Enumerable.Where<object>(pSVar15, pSVar56, Method_System_Linq_Enumerable_Where<Transform>__);
				if (pSVar17 != null) {
					lVar46 = *(long *)pSVar17;
					uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
					if (uVar53 != 0) {
						piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerable_Transform__c **)(piVar54 + -2) == System_Collections_Generic_IEnumerable<Transform>_TypeInfo) {
								puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
								goto LAB_02b74f58;
							}
							uVar53 = uVar53 - 1;
							piVar54 = piVar54 + 4;
						} while (uVar53 != 0);
					}
					puVar18 = (undefined8 *) func_0x025e35b8(pSVar17,System_Collections_Generic_IEnumerable<Transform>_TypeInfo,0);
		LAB_02b74f58:
					plVar19 = (long *)(*(code *)*puVar18)(pSVar17,puVar18[1]);
					iVar14 = 0;
					fStack_1cc = 0.0;
					fVar86 = 0.0;
					fVar82 = 0.0;
					do {
						lVar46 = *plVar19;
						uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
						if (uVar53 != 0) {
							piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar54 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
									goto LAB_02b7500c;
								}
								uVar53 = uVar53 - 1;
								piVar54 = piVar54 + 4;
							} while (uVar53 != 0);
						}
						puVar18 = (undefined8 *)func_0x025e35b8(plVar19,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b7500c:
						uVar53 = (*(code *)*puVar18)(plVar19,puVar18[1]);
						if ((uVar53 & 1) == 0) {
							if (plVar19 == (long *)0x0) goto LAB_02b75a88;
							lVar46 = *plVar19;
							uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
							if (uVar53 == 0) goto LAB_02b75a58;
							piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
							goto LAB_02b75a40;
						}
						lVar46 = *plVar19;
						uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
						if (uVar53 != 0) {
							piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_Transform__c **)(piVar54 + -2) == System_Collections_Generic_IEnumerator<Transform>_TypeInfo) {
									puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
									goto code_r0x02b75070;
								}
								uVar53 = uVar53 - 1;
								piVar54 = piVar54 + 4;
							} while (uVar53 != 0);
						}
						puVar18 = (undefined8 *) func_0x025e35b8(plVar19, System_Collections_Generic_IEnumerator<Transform>_TypeInfo,0);
		code_r0x02b75070:
						pUVar20 = (*(code *)*puVar18)(plVar19,puVar18[1]);
						__this_01 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_1_TypeInfo);
						Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_1.ctor(__this_01);
						iVar14 = iVar14 + 1;
						pSVar21 = UnityEngine_Transform.GetEnumerator(pUVar20);
		code_r0x02b750c0:
						uVar71 = (undefined4)(in_d2 >> 0x20);
						uVar72 = (undefined4)(in_d1 >> 0x20);
						pSVar47 = pSVar21.klass;
						uVar4._0_1_ = (pSVar47._2).rank;
						uVar4._1_1_ = (pSVar47._2).minimumAlignment;
						uVar53 = (ulong)uVar4;
						if (uVar53 != 0) {
							piVar54 = &((pSVar47._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar54 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
									pVVar22 = pSVar47.vtable + *piVar54;
									goto code_r0x02b75118;
								}
								uVar53 = uVar53 - 1;
								piVar54 = piVar54 + 4;
							} while (uVar53 != 0);
						}
						pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02b75118:
						uVar53 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
						if ((uVar53 & 1) != 0) {
							pSVar47 = pSVar21.klass;
							uVar5._0_1_ = (pSVar47._2).rank;
							uVar5._1_1_ = (pSVar47._2).minimumAlignment;
							uVar53 = (ulong)uVar5;
							if (uVar53 != 0) {
								piVar54 = &((pSVar47._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar54 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
										pVVar22 = pSVar47.vtable + (*piVar54 + 1);
										goto code_r0x02b75180;
									}
									uVar53 = uVar53 - 1;
									piVar54 = piVar54 + 4;
								} while (uVar53 != 0);
							}
							pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_IEnumerator_TypeInfo,1);
		code_r0x02b75180:
							pUVar23 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
							bVar3 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
							if (((pUVar23.klass._2).naturalAligment < bVar3) || ((pUVar23.klass._2).typeHierarchy[(ulong)bVar3 - 1] != UnityEngine_Transform_TypeInfo)) {
								ThrowInvalidCastException(pUVar23);
							}
							pUVar24 =  UnityEngine_Component.GetComponent<object>(pUVar23,  Method_UnityEngine_Component_GetComponent<BoxCollider>__);
							pUVar25 =  UnityEngine_Component.GetComponent<object>(pUVar23,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
							UVar88 = UnityEngine_Transform.get_lossyScale(pUVar23);
							fVar79 = UVar88.z;
							in_d2 = CONCAT44(uVar71,fVar79);
							in_d1 = CONCAT44(uVar72,UVar88.y);
							fVar77 = UVar88.x;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(fVar77,in_d1);
							}
							bVar11 = UnityEngine_Object.op_Equality(pUVar24,null);
							if (bVar11) goto code_r0x02b752c4;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Equality(pUVar25,null);
							uVar72 = (undefined4)(in_d2 >> 0x20);
							uVar45 = (uint)(in_d1 >> 0x20);
							if (bVar11) goto code_r0x02b752c4;
							if (fVar79 <= fVar77) {
								fVar77 = fVar79;
							}
							UVar88 = UnityEngine_BoxCollider.get_size(pUVar24);
							UVar89 = UnityEngine_BoxCollider.get_size(pUVar24);
							fVar78 = UVar89.z;
							uVar53 = CONCAT44(uVar72,fVar78);
							in_d1 = (ulong)uVar45 << 0x20;
							fVar79 = UVar88.x;
							if (fVar78 <= UVar88.x) {
								fVar79 = fVar78;
							}
							in_d2 = uVar53;
							if (0.07 < fVar77 * fVar79) goto code_r0x02b752c4;
							UVar88 = UnityEngine_BoxCollider.get_size(pUVar24);
							in_d2 = uVar53 & 0xffffffff00000000;
							uVar74 = (uint)(uVar53 >> 0x20);
							in_d1 = (ulong)uVar45 << 0x20;
							if (1.001 < UVar88.x) goto code_r0x02b752c4;
							UVar88 = UnityEngine_BoxCollider.get_size(pUVar24);
							in_d2 = (ulong)uVar74 << 0x20;
							in_d1 = CONCAT44(uVar45,UVar88.y);
							if (1.001 < UVar88.y) goto code_r0x02b752c4;
							UVar88 = UnityEngine_BoxCollider.get_size(pUVar24);
							in_d2 = CONCAT44(uVar74,UVar88.z);
							in_d1 = in_d1 & 0xffffffff00000000;
							if (1.001 < UVar88.z) {
		code_r0x02b752c4:
								fStack_1cc = (float)((int)fStack_1cc + 1);
							}
							goto code_r0x02b750c0;
						}
						plVar26 = (long *)func_0x02600b70(pSVar21,System_IDisposable_TypeInfo);
						if (plVar26 != (long *)0x0) {
							lVar46 = *plVar26;
							uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
							if (uVar53 != 0) {
								piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
								do {
									if (*(System_IDisposable_c **)(piVar54 + -2) == System_IDisposable_TypeInfo) {
										puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
										goto code_r0x02b75344;
									}
									uVar53 = uVar53 - 1;
									piVar54 = piVar54 + 4;
								} while (uVar53 != 0);
							}
							puVar18 = (undefined8 *)func_0x025e35b8(plVar26,System_IDisposable_TypeInfo,0);
		code_r0x02b75344:
							(*(code *)*puVar18)(plVar26,puVar18[1]);
						}
						pUVar23 = UnityEngine_Transform.Find(pUVar20,"TopRail");
						ppUVar65 = &__this_01.top;
						*ppUVar65 = pUVar23;
						func_0x026009b8(ppUVar65);
						pUVar23 = UnityEngine_Transform.Find(pUVar20,"MidRail");
						pSVar27 = System_Linq_Enumerable.Cast<object>(pUVar20, Method_System_Linq_Enumerable_Cast<Transform>__);
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						pSVar56 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_7;
						if (pSVar56 == null) {
							if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
							}
							pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
							pSVar56 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar56,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_7__, 0x0);
							ppSVar16 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_7;
							*ppSVar16 = pSVar56;
							func_0x026009b8(ppSVar16,pSVar56);
						}
						pSVar17 = System_Linq_Enumerable.Where<object>(pSVar27, pSVar56,  Method_System_Linq_Enumerable_Where<Transform>__);
						pSVar28 =  func_0x02600c80(System_Func<Transform,_float>_TypeInfo);
						System_Func<object,_float>.ctor(pSVar28,__this_01, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_1_<V4Checks>b__8__, 0x0);
						pSVar29 = System_Linq_Enumerable.OrderBy<object,_float>(pSVar17,pSVar28,  Method_System_Linq_Enumerable_OrderBy<Transform,_float>__);
						System_Linq_Enumerable.ToList<object>(pSVar29, Method_System_Linq_Enumerable_ToList<Transform>__);
						UVar88 = UnityEngine_Transform.get_forward(*ppUVar65);
						pUVar30 = __this_01.top;
						(__this_01.along).x = UVar88.x;
						(__this_01.along).y = UVar88.y;
						(__this_01.along).z = UVar88.z;
						UVar88 = UnityEngine_Transform.get_right(pUVar30);
						UVar89 = UnityEngine_Transform.get_lossyScale(*ppUVar65);
						if (*ppUVar65 == null) {
							ThrowNullReferenceException(UVar89.x,CONCAT44(uVar72,UVar89.y));
						}
						UVar90 = UnityEngine_Transform.get_position(*ppUVar65);
						uVar75 = (__this_01.along).x;
						uVar76 = (__this_01.along).y;
						fVar77 = (__this_01.along).z;
						fVar79 = UVar89.z * 0.5;
						uVar72 = 0;
						(__this_01.start).x = UVar90.x - (float)uVar75 * fVar79;
						(__this_01.start).y = UVar90.y - (float)uVar76 * fVar79;
						(__this_01.start).z = UVar90.z - fVar79 * fVar77;
						pSVar27 = System_Linq_Enumerable.Cast<object>(pUVar20, Method_System_Linq_Enumerable_Cast<Transform>__);
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						pSVar56 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_9;
						if (pSVar56 == null) {
							if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
							}
							pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
							pSVar56 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar56,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_9__, 0x0);
							ppSVar16 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_9;
							*ppSVar16 = pSVar56;
							func_0x026009b8(ppSVar16,pSVar56);
						}
						pSVar17 = System_Linq_Enumerable.Where<object>(pSVar27, pSVar56,  Method_System_Linq_Enumerable_Where<Transform>__);
						pSVar28 =  func_0x02600c80(System_Func<Transform,_float>_TypeInfo);
						System_Func<object,_float>.ctor(pSVar28,__this_01, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_1_<V4Checks>b__10__, 0x0);
						pSVar27 = System_Linq_Enumerable.Select<object,_float>(pSVar17,pSVar28,  Method_System_Linq_Enumerable_Select<Transform,_float>__);
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						pSVar67 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_11;
						if (pSVar67 == null) {
							if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
							}
							pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
							pSVar67 =  func_0x02600c80(System_Func<float,_float>_TypeInfo);
							FUN_0463afe8(pSVar67,pWVar64, Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_11__,0);
							ppSVar31 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_11;
							*ppSVar31 = pSVar67;
							func_0x026009b8(ppSVar31,pSVar67);
						}
						uVar32 = FUN_031715e4(pSVar27,pSVar67, Method_System_Linq_Enumerable_OrderBy<float,_float>__);
						pSVar33 =  FUN_03181da0(uVar32,Method_System_Linq_Enumerable_ToList<float>__);
						UVar89 = UnityEngine_Transform.get_position(*ppUVar65);
						uVar73 = CONCAT44(uVar71,UVar89.z);
						uVar32 = CONCAT44(uVar72,UVar89.y);
						if (pUVar23 == null) {
							ThrowNullReferenceException(UVar89.x,uVar32,uVar73);
						}
						UVar90 = UnityEngine_Transform.get_position(pUVar23);
						in_d2 = CONCAT44((int)((ulong)uVar73 >> 0x20),UVar90.z);
						in_d1 = CONCAT44((int)((ulong)uVar32 >> 0x20),UVar90.y);
						if (pSVar33 == null) {
							ThrowNullReferenceException(UVar90.x,in_d1,in_d2);
						}
						if (1 < pSVar33._size) {
							fVar79 = UVar89.y - UVar90.y;
							fVar78 = UVar88.x * 0.4;
							fVar83 = UVar88.y * 0.4;
							fVar77 = UVar88.z * 0.4;
							iVar13 = 0;
							index = 1;
							do {
								fVar68 = System_Collections_Generic_List<float>.get_Item(pSVar33,iVar13,  Method_System_Collections_Generic_List<float>_get_Item__);
								fVar69 = System_Collections_Generic_List<float>.get_Item(pSVar33,index,  Method_System_Collections_Generic_List<float>_get_Item__);
								fVar70 = (__this_01.start).x;
								fVar81 = (__this_01.start).y;
								fVar84 = (__this_01.start).z;
								fVar87 = (__this_01.along).x;
								fVar80 = (__this_01.along).y;
								fVar85 = (__this_01.along).z;
								lVar46 = func_0x02600adc(float___TypeInfo,2);
								iVar13 = (int)*(ulong *)(lVar46 + 0x18);
								fVar68 = (fVar68 + fVar69) * 0.5;
								fVar81 = fVar81 + fVar68 * fVar80;
								*(float *)(lVar46 + 0x20) = fVar81 - fVar79 * 0.5;
								in_d2 = 0;
								in_d1 = 0;
								*(float *)(lVar46 + 0x24) = (fVar81 - fVar79) + -0.25;
								if (0 < iVar13) {
									fVar70 = fVar70 + fVar68 * fVar87;
									fVar84 = fVar84 + fVar68 * fVar85;
									uVar53 = 0;
									uVar48 = *(ulong *)(lVar46 + 0x18) & 0xffffffff;
									do {
										fVar68 = *(float *)(lVar46 + 0x20 + uVar53 * 4);
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										origin.y = fVar68 - fVar83;
										origin.x = fVar70 - fVar78;
										origin.z = fVar84 - fVar77;
										in_d2 = 0;
										in_d1 = 0;
										bVar11 = UnityEngine_Physics.Raycast(origin,UVar88,0.8,1,1);
										if (bVar11) {
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											origin_00.y = fVar83 + fVar68;
											origin_00.x = fVar78 + fVar70;
											origin_00.z = fVar77 + fVar84;
											in_d2 = 0;
											in_d1 = 0;
											direction.y = -UVar88.y;
											direction.x = -UVar88.x;
											direction.z = -UVar88.z;
											bVar11 = UnityEngine_Physics.Raycast(origin_00,direction,0.8,1,1);
											fVar82 = (float)((int)fVar82 + (uint)bVar11);
										}
										uVar48 = (ulong)*(uint *)(lVar46 + 0x18);
										uVar53 = uVar53 + 1;
									} while ((long)uVar53 < (long)(int)*(uint *)(lVar46 + 0x18));
									fVar86 = (float)((int)fVar86 + (int)uVar53);
								}
								iVar1 = index + 1;
								iVar13 = index;
								index = iVar1;
							} while (iVar1 < pSVar33._size);
						}
					} while( true );
				}
			}
		}
		goto LAB_02b790fc;
		while( true ) {
			uVar53 = uVar53 - 1;
			piVar54 = piVar54 + 4;
			if (uVar53 == 0) break;
		LAB_02b75a40:
			if (*(System_IDisposable_c **)(piVar54 + -2) == System_IDisposable_TypeInfo) {
				puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
				goto LAB_02b75a7c;
			}
		}
		LAB_02b75a58:
		puVar18 = (undefined8 *)func_0x025e35b8(plVar19,System_IDisposable_TypeInfo,0);
		LAB_02b75a7c:
		(*(code *)*puVar18)(plVar19,puVar18[1]);
		LAB_02b75a88:
		auStack_170._0_4_ = iVar14;
		pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
		auStack_188._0_4_ = fStack_1cc;
		pIVar35 = func_0x02600b74(int_TypeInfo,auStack_188);
		pMVar44 = 0x0;
		pSVar36 = System_String.Format("J. railings: {0} railings, every bar / post has its own collider no bigger than the visible bar ({1} too big)",pIVar34,pIVar35);
		if (this != null) {
			Wardraft_Dev_WinterMapSelfTest.Check(this,fStack_1cc == 0.0 && 0x13 < iVar14,pSVar36,pMVar44);
			fStack_154 = fVar86;
			pIVar34 = func_0x02600b74(int_TypeInfo,&fStack_154);
			fStack_158 = fVar82;
			pIVar35 = func_0x02600b74(int_TypeInfo,&fStack_158);
			pMVar44 = 0x0;
			pSVar36 = System_String.Format("J. railing gaps stay open: {0} gaps between posts tested above / below the mid rail, {1} blocked",pIVar34,pIVar35);
			Wardraft_Dev_WinterMapSelfTest.Check(this,fVar82 == 0.0,pSVar36,pMVar44);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<FarDetailCuller>__);
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			__this_10 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_0;
			if (__this_10 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				__this_10 =  func_0x02600c80(System_Func<FarDetailCuller,_bool>_TypeInfo);
				pMVar44 = 0x0;
				System_Func<object,_bool>.ctor(__this_10,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_0__, 0x0);
				ppSVar37 = &Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_0;
				*ppSVar37 = __this_10;
				func_0x026009b8(ppSVar37,__this_10);
			}
			pSVar17 = System_Linq_Enumerable.Where<object>(pSVar15, __this_10,  Method_System_Linq_Enumerable_Where<FarDetailCuller>__);
			pSVar38 =  System_Linq_Enumerable.ToList<object>(pSVar17, Method_System_Linq_Enumerable_ToList<FarDetailCuller>__);
			if (pSVar38 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_170,pSVar38,  Method_System_Collections_Generic_List<FarDetailCuller>_GetEnumerator__);
				SStack_c0._index = (int)fStack_168;
				SStack_c0._version = (int)fStack_164;
				SStack_c0._list = auStack_170;
				SStack_c0._current = pUStack_160;
				while (bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<FarDetailCuller>_MoveNext__), bVar11) {
					UnityEngine_Behaviour.set_enabled(SStack_c0._current,false);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<FarDetailCuller>_Dispose__);
				if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar57 = Wardraft_Combat_LootSpawnPoint.All;
				__this_15 = __this_00.__9__12;
				if (__this_15 == null) {
					__this_15 =  func_0x02600c80(System_Func<LootSpawnPoint,_bool>_TypeInfo);
					pMVar44 = 0x0;
					System_Func<object,_bool>.ctor(__this_15,__this_00, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_0_<V4Checks>b__12__, 0x0);
					__this_00.__9__12 = __this_15;
					func_0x026009b8(&__this_00.__9__12,__this_15);
				}
				pSVar17 = System_Linq_Enumerable.Where<object>(pSVar57, __this_15,  Method_System_Linq_Enumerable_Where<LootSpawnPoint>__);
				if (pSVar17 != null) {
					lVar46 = *(long *)pSVar17;
					uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
					if (uVar53 != 0) {
						piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerable_LootSpawnPoint__c **)(piVar54 + -2) == System_Collections_Generic_IEnumerable<LootSpawnPoint>_TypeInfo) {
								puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
								goto LAB_02b75dc0;
							}
							uVar53 = uVar53 - 1;
							piVar54 = piVar54 + 4;
						} while (uVar53 != 0);
					}
					puVar18 = (undefined8 *) func_0x025e35b8(pSVar17, System_Collections_Generic_IEnumerable<LootSpawnPoint>_TypeInfo,0);
		LAB_02b75dc0:
					plVar19 = (long *)(*(code *)*puVar18)(pSVar17,puVar18[1]);
					iVar14 = 0;
		LAB_02b75df0:
					do {
						lVar46 = *plVar19;
						uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
						if (uVar53 != 0) {
							piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar54 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
									goto LAB_02b75e48;
								}
								uVar53 = uVar53 - 1;
								piVar54 = piVar54 + 4;
							} while (uVar53 != 0);
						}
						puVar18 = (undefined8 *)func_0x025e35b8(plVar19,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b75e48:
						uVar53 = (*(code *)*puVar18)(plVar19,puVar18[1]);
						if ((uVar53 & 1) == 0) {
							if (plVar19 == (long *)0x0) goto LAB_02b7631c;
							lVar46 = *plVar19;
							uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
							if (uVar53 == 0) goto LAB_02b762f4;
							piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
							goto LAB_02b762dc;
						}
						lVar46 = *plVar19;
						uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
						if (uVar53 != 0) {
							piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_LootSpawnPoint__c **)(piVar54 + -2) == System_Collections_Generic_IEnumerator<LootSpawnPoint>_TypeInfo) {
									puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
									goto LAB_02b75eac;
								}
								uVar53 = uVar53 - 1;
								piVar54 = piVar54 + 4;
							} while (uVar53 != 0);
						}
						puVar18 = (undefined8 *) func_0x025e35b8(plVar19, System_Collections_Generic_IEnumerator<LootSpawnPoint>_TypeInfo, 0);
		LAB_02b75eac:
						pUVar24 = (*(code *)*puVar18)(plVar19,puVar18[1]);
						pUVar20 = UnityEngine_Component.get_transform(pUVar24);
						UVar88 = UnityEngine_Transform.get_position(pUVar20);
						pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar82 = (pUVar49.upVector).x;
						fVar77 = (pUVar49.upVector).y;
						fVar86 = (pUVar49.upVector).z;
						if (cRam0000000005e09130 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						UVar89 = pUVar49.downVector;
						method_00 = Wardraft_Dev_WinterMapSelfTest_TypeInfo;
						if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						iVar13 = Wardraft_Dev_WinterMapSelfTest.get_WorldMask(method_00);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						origin_01.x = UVar88.x + fVar82 * 0.05;
						origin_01.y = UVar88.y + fVar77 * 0.05;
						origin_01.z = UVar88.z + fVar86 * 0.05;
						pMVar44 = 0x0;
						bVar11 = UnityEngine_Physics.Raycast(origin_01,UVar89,&UStack_f0,2.0,iVar13,1);
						if (bVar11) {
							pUVar39 = UnityEngine_RaycastHit.get_collider(&UStack_f0);
							pUVar25 =  UnityEngine_Component.GetComponent<object>(pUVar39,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Inequality(pUVar25,null);
							if (bVar11) {
								UnityEngine_Renderer.get_bounds(auStack_170,pUVar25);
								uVar72 = auStack_170._4_4_;
								fVar82 = pUStack_160._0_4_;
								UVar88 = UnityEngine_RaycastHit.get_point(&UStack_f0);
								fVar82 = ABS(((float)uVar72 + fVar82) - UVar88.y);
							}
							else {
								fVar82 = 99.0;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar11 = UnityEngine_Object.op_Equality(pUVar25,null);
							if (!bVar11) goto code_r0x02b76068;
							goto LAB_02b7608c;
						}
						pSVar66 = this.log;
						iVar14 = iVar14 + 1;
						pSVar36 = UnityEngine_Object.get_name(pUVar24);
						pMVar44 = 0x0;
						pSVar36 = System_String.Concat("   ",pSVar36,": nothing under it");
						System_Text_StringBuilder.AppendLine(pSVar66,pSVar36);
					} while( true );
				}
			}
		}
		goto LAB_02b790fc;
		while( true ) {
			uVar53 = uVar53 - 1;
			piVar54 = piVar54 + 4;
			if (uVar53 == 0) break;
		LAB_02b762dc:
			if (*(System_IDisposable_c **)(piVar54 + -2) == System_IDisposable_TypeInfo) {
				puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
				goto LAB_02b76310;
			}
		}
		LAB_02b762f4:
		puVar18 = (undefined8 *)func_0x025e35b8(plVar19,System_IDisposable_TypeInfo,0);
		LAB_02b76310:
		(*(code *)*puVar18)(plVar19,puVar18[1]);
		LAB_02b7631c:
		System_Collections_Generic_List<object>.GetEnumerator(auStack_170,pSVar38,  Method_System_Collections_Generic_List<FarDetailCuller>_GetEnumerator__);
		SStack_c0._index = (int)fStack_168;
		SStack_c0._version = (int)fStack_164;
		SStack_c0._list = auStack_170;
		SStack_c0._current = pUStack_160;
		while (bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<FarDetailCuller>_MoveNext__), bVar11) {
			UnityEngine_Behaviour.set_enabled(SStack_c0._current,true);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<FarDetailCuller>_Dispose__);
		auStack_170._0_4_ = iVar14;
		pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
		pSVar36 = System_String.Format("J. every gun spot rests on a visible mesh (collider top within 1 cm of the visible top, no invisible collider) ({0} bad)",pIVar34);
		Wardraft_Dev_WinterMapSelfTest.Check(this,iVar14 == 0,pSVar36,pMVar44);
		if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Dev_ColliderAudit.Run(root,0.02);
		if (__this_02 == null) goto LAB_02b790fc;
		bVar11 = Wardraft_Dev_ColliderAudit_Result.get_AllZero(__this_02);
		if (bVar11) {
			bVar11 = 1000 < __this_02.visible;
		}
		else {
			bVar11 = false;
		}
		pSVar36 = Wardraft_Dev_ColliderAudit_Result.Summary(__this_02,4);
		pSVar36 = System_String.Concat("J. collider audit: ",pSVar36);
		Wardraft_Dev_WinterMapSelfTest.Check(this,bVar11,pSVar36,pMVar44);
		__this_03 =  UnityEngine_Component.GetComponentInChildren<object>(root,  Method_UnityEngine_Component_GetComponentInChildren<TreeLodSwitcher>__);
		fVar82 = UnityEngine_RenderSettings.get_fogDensity();
		if (fVar82 <= 1e-05) {
			fVar82 = 1e-05;
		}
		iVar14 = UnityEngine_RenderSettings.get_fogMode();
		if (iVar14 == 1) {
			fVar86 = UnityEngine_RenderSettings.get_fogStartDistance();
			fVar77 = UnityEngine_RenderSettings.get_fogEndDistance();
			fVar86 = (fVar86 + fVar77) * 0.5;
		}
		else {
			iVar14 = UnityEngine_RenderSettings.get_fogMode();
			if (iVar14 == 3) {
				fVar86 = 0.83255464;
			}
			else {
				fVar86 = 0.6931472;
			}
			fVar86 = fVar86 / fVar82;
		}
		iVar14 = UnityEngine_RenderSettings.get_fogMode();
		if (iVar14 == 1) {
			fVar77 = UnityEngine_RenderSettings.get_fogEndDistance();
		}
		else {
			iVar14 = UnityEngine_RenderSettings.get_fogMode();
			if (iVar14 == 3) {
				fVar77 = 2.146;
			}
			else {
				fVar77 = 4.6;
			}
			fVar77 = fVar77 / fVar82;
		}
		pUVar20 = UnityEngine_Transform.Find(root,"Scenery");
		if ((pUVar20 == null) || (pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar20,true,  Method_UnityEngine_Component_GetComponentsInChildren<LODGroup>__), pSVar15 == null)) goto LAB_02b790fc;
		fVar82 = *(float *)&pSVar15.Length;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar11 = UnityEngine_Object.op_Inequality(__this_03,null);
		if (bVar11) {
			if (__this_03 == null) goto LAB_02b790fc;
			iVar14 = Wardraft_Maps_TreeLodSwitcher.get_TreeCount(__this_03);
			if (iVar14 < 0x3e9) goto LAB_02b765cc;
			if (fVar82 == 0.0) {
				if (fVar86 <= 0.0) {
					bVar11 = false;
				}
				else {
					if (__this_03.switchDistance - __this_03.hysteresis <= fVar86) goto LAB_02b765cc;
					bVar11 = fVar77 <= __this_03.cullDistance;
				}
			}
			else {
				bVar11 = false;
			}
		}
		else {
		LAB_02b765cc:
			bVar11 = false;
		}
		pSVar15 = func_0x02600adc(object___TypeInfo,9);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar12 = UnityEngine_Object.op_Inequality(__this_03,null);
		pSVar36 = "J. trees: {0} trees, full mesh -> billboard at {1:F0} +- {2:F0} m, beyond the fog's 50% point ({3:F0} m; {4} fog, ~99% at {5:F0} m), cull {6:F0} m, {7} LODGroups; quality LOD bias {8:F2} (unused)";
		if (bVar12) {
			if (__this_03 == null) goto LAB_02b790fc;
			iVar14 = Wardraft_Maps_TreeLodSwitcher.get_TreeCount(__this_03);
		}
		else {
			iVar14 = 0;
		}
		auStack_170._0_4_ = iVar14;
		pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
		if (pSVar15 == null) goto LAB_02b790fc;
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) {
		LAB_02b79308:
			uVar32 = func_0x02600cac();
			FUN_02600b5c(uVar32,0);
		}
		if ((int)pSVar15.Length == 0) {
		LAB_02b79188:
			ThrowIndexOutOfRangeException();
		}
		pSVar15[0] = pIVar34;
		func_0x026009b8(pSVar15.m_Items,pIVar34);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Inequality(__this_03,null);
		fVar79 = 0.0;
		if (bVar12) {
			if (__this_03 == null) goto LAB_02b790fc;
			fVar79 = __this_03.switchDistance;
		}
		auStack_170._0_4_ = fVar79;
		pIVar34 = func_0x02600b74(float_TypeInfo,auStack_170);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 2) goto LAB_02b79188;
		pSVar15[1] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 1,pIVar34);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Inequality(__this_03,null);
		fVar79 = 0.0;
		if (bVar12) {
			if (__this_03 == null) goto LAB_02b790fc;
			fVar79 = __this_03.hysteresis;
		}
		auStack_170._0_4_ = fVar79;
		pIVar34 = func_0x02600b74(float_TypeInfo,auStack_170);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 3) goto LAB_02b79188;
		pSVar15[2] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 2,pIVar34);
		auStack_188._0_4_ = fVar86;
		pIVar34 = func_0x02600b74(float_TypeInfo,auStack_188);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 4) goto LAB_02b79188;
		pSVar15[3] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 3,pIVar34);
		fStack_154 = (float)UnityEngine_RenderSettings.get_fogMode();
		pIVar34 = func_0x02600b74(UnityEngine_FogMode_TypeInfo,&fStack_154);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 5) goto LAB_02b79188;
		pSVar15[4] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 4,pIVar34);
		fStack_158 = fVar77;
		pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_158);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 6) goto LAB_02b79188;
		pSVar15[5] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 5,pIVar34);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Inequality(__this_03,null);
		fVar86 = 0.0;
		if (bVar12) {
			if (__this_03 == null) goto LAB_02b790fc;
			fVar86 = __this_03.cullDistance;
		}
		auStack_170._0_4_ = fVar86;
		pIVar34 = func_0x02600b74(float_TypeInfo,auStack_170);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 7) goto LAB_02b79188;
		pSVar15[6] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 6,pIVar34);
		auStack_188._0_4_ = fVar82;
		pIVar34 = func_0x02600b74(int_TypeInfo,auStack_188);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 8) goto LAB_02b79188;
		pSVar15[7] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 7,pIVar34);
		fStack_154 = UnityEngine_QualitySettings.get_lodBias();
		pIVar34 = func_0x02600b74(float_TypeInfo,&fStack_154);
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((uint)pSVar15.Length < 9) goto LAB_02b79188;
		pSVar15[8] = pIVar34;
		func_0x026009b8(pSVar15.m_Items + 8,pIVar34);
		pSVar36 = System_String.Format(pSVar36,pSVar15);
		if (this == null) goto LAB_02b790fc;
		Wardraft_Dev_WinterMapSelfTest.Check(this,bVar11,pSVar36,pMVar44);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = UnityEngine_Object.op_Inequality(__this_03,null);
		if (bVar11) {
			__this_04 = UnityEngine_Camera.get_main();
			if ((__this_03 != null) && (pUVar20 = UnityEngine_Component.get_transform(__this_03), pUVar20 != null)) {
				pSVar21 = UnityEngine_Transform.GetEnumerator(pUVar20);
				fVar82 = 0.0;
				do {
					pSVar47 = pSVar21.klass;
					uVar6._0_1_ = (pSVar47._2).rank;
					uVar6._1_1_ = (pSVar47._2).minimumAlignment;
					uVar53 = (ulong)uVar6;
					if (uVar53 != 0) {
						piVar54 = &((pSVar47._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar54 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
								pVVar22 = pSVar47.vtable + *piVar54;
								goto LAB_02b76a88;
							}
							uVar53 = uVar53 - 1;
							piVar54 = piVar54 + 4;
						} while (uVar53 != 0);
					}
					pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b76a88:
					uVar53 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
					if ((uVar53 & 1) == 0) {
						plVar19 = (long *)func_0x02600b70(pSVar21,System_IDisposable_TypeInfo);
						if (plVar19 == (long *)0x0) goto LAB_02b76d94;
						lVar46 = *plVar19;
						uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
						if (uVar53 == 0) goto LAB_02b76d54;
						piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
						goto LAB_02b76d3c;
					}
					pSVar47 = pSVar21.klass;
					uVar7._0_1_ = (pSVar47._2).rank;
					uVar7._1_1_ = (pSVar47._2).minimumAlignment;
					uVar53 = (ulong)uVar7;
					if (uVar53 != 0) {
						piVar54 = &((pSVar47._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar54 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
								pVVar22 = pSVar47.vtable + (*piVar54 + 1);
								goto LAB_02b76af0;
							}
							uVar53 = uVar53 - 1;
							piVar54 = piVar54 + 4;
						} while (uVar53 != 0);
					}
					pVVar22 = (VirtualInvokeData *) func_0x025e35b8(pSVar21,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02b76af0:
					pUVar20 = (*pVVar22.methodPtr)(pSVar21,pVVar22.method);
					bVar3 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
					if (((pUVar20.klass._2).naturalAligment < bVar3) || ((pUVar20.klass._2).typeHierarchy[(ulong)bVar3 - 1] != UnityEngine_Transform_TypeInfo)) {
						ThrowInvalidCastException(pUVar20);
					}
					pUVar23 = UnityEngine_Transform.Find(pUVar20,"Full");
					pUVar20 = UnityEngine_Transform.Find(pUVar20,"Billboard");
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(pUVar23,null);
					if (!bVar11) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Equality(pUVar20,null);
						if (!bVar11) {
							pUVar30 = UnityEngine_Component.get_transform(__this_04);
							UVar88 = UnityEngine_Transform.get_position(pUVar30);
							pUVar40 =  UnityEngine_Component.GetComponent<object>(pUVar23,  Method_UnityEngine_Component_GetComponent<Renderer>__);
							UnityEngine_Renderer.get_bounds(auStack_170,pUVar40);
							uVar72 = auStack_170._0_4_;
							uVar71 = auStack_170._4_4_;
							fVar86 = fStack_168;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar40 =  UnityEngine_Component.GetComponent<object>(pUVar23,  Method_UnityEngine_Component_GetComponent<Renderer>__);
							bVar11 = UnityEngine_Renderer.get_enabled(pUVar40);
							pUVar40 =  UnityEngine_Component.GetComponent<object>(pUVar20,  Method_UnityEngine_Component_GetComponent<Renderer>__);
							bVar12 = UnityEngine_Renderer.get_enabled(pUVar40);
							fVar77 = UVar88.x - (float)uVar72;
							fVar79 = UVar88.y - (float)uVar71;
							fVar86 = UVar88.z - fVar86;
							fVar86 = SQRT(fVar86 * fVar86 + fVar77 * fVar77 + fVar79 * fVar79);
							fVar82 = (float)((int)fVar82 + (((uint)bVar12 | bVar11 ^ 0xffffffff) & (uint)(fVar86 < (__this_03.switchDistance - __this_03.hysteresis) + -1.0)));
							if (__this_03.switchDistance + __this_03.hysteresis + 1.0 < fVar86) {
								fVar82 = (float)((int)fVar82 + (((uint)bVar11 | bVar12 ^ 0xffffffff) & (uint)(fVar86 < __this_03.cullDistance + -1.0)));
							}
						}
					}
				} while( true );
			}
			goto LAB_02b790fc;
		}
		goto LAB_02b76e1c;
		while( true ) {
			uVar53 = uVar53 - 1;
			piVar54 = piVar54 + 4;
			if (uVar53 == 0) break;
		LAB_02b78d30:
			if (*(System_IDisposable_c **)(piVar54 + -2) == System_IDisposable_TypeInfo) {
				puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
				goto LAB_02b78d64;
			}
		}
		LAB_02b78d48:
		puVar18 = (undefined8 *)func_0x025e35b8(plVar19,System_IDisposable_TypeInfo,0);
		LAB_02b78d64:
		(*(code *)*puVar18)(plVar19,puVar18[1]);
		LAB_02b78d70:
		if (pSVar15 == null) goto LAB_02b790fc;
		uVar60 = pSVar15.Length;
		pSVar43 = func_0x02600adc(object___TypeInfo,4);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar36 = "J. upper floors: {0} floors, {1} climb openings, every floor >= 2 ({2} fewer), all open ({3} blocked)";
		pSVar58 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_5;
		if (pSVar58 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar58 =  func_0x02600c80(System_Func<ClimbOpening,_Transform>_TypeInfo);
			pIVar35 = 0x0;
			System_Func<object,_object>.ctor(pSVar58,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_5__, 0x0);
			pWVar50 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar50.__9__31_5 = pSVar58;
			func_0x026009b8(&pWVar50.__9__31_5,pSVar58);
		}
		pSVar42 = System_Linq_Enumerable.GroupBy<object,_object>(pSVar15, pSVar58,  Method_System_Linq_Enumerable_GroupBy<ClimbOpening,_Transform>__);
		iVar14 = System_Linq_Enumerable.Count<object>(pSVar42,  Method_System_Linq_Enumerable_Count<IGrouping<Transform,_ClimbOpening>>__);
		auStack_170._0_4_ = iVar14;
		pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
		if (pSVar43 == null) goto LAB_02b790fc;
		if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
		if ((int)pSVar43.Length != 0) {
			pSVar43[0] = pIVar34;
			func_0x026009b8(pSVar43.m_Items,pIVar34);
			auStack_188._0_4_ = (undefined4)pSVar15.Length;
			pIVar34 = func_0x02600b74(int_TypeInfo,auStack_188);
			if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
			if (1 < (uint)pSVar43.Length) {
				pSVar43[1] = pIVar34;
				func_0x026009b8(pSVar43.m_Items + 1,pIVar34);
				fStack_154 = fVar82;
				pIVar34 = func_0x02600b74(int_TypeInfo,&fStack_154);
				if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
				if (2 < (uint)pSVar43.Length) {
					pSVar43[2] = pIVar34;
					func_0x026009b8(pSVar43.m_Items + 2,pIVar34);
					fStack_158 = fVar86;
					pIVar34 = func_0x02600b74(int_TypeInfo,&fStack_158);
					if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0)) goto LAB_02b79308;
					if (3 < (uint)pSVar43.Length) {
						pSVar43[3] = pIVar34;
						func_0x026009b8(pSVar43.m_Items + 3,pIVar34);
						pSVar36 = System_String.Format(pSVar36,pSVar43);
						Wardraft_Dev_WinterMapSelfTest.Check(this,(fVar82 == 0.0 && fVar86 == 0.0) && 0xb < (int)uVar60,pSVar36, pIVar35);
						Wardraft_Dev_WinterMapSelfTest.V5Checks(this,*ppWVar55,pSVar36);
						return;
					}
				}
			}
		}
		goto LAB_02b79188;
		LAB_02b787d0:
		pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar83 = (pUVar49.downVector).x;
		fVar69 = (pUVar49.downVector).y;
		fVar68 = (pUVar49.downVector).z;
		if (cRam0000000005e09137 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09137 = '\x01';
			pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		fVar84 = (pUVar49.upVector).x;
		fVar81 = (pUVar49.upVector).y;
		fVar70 = (pUVar49.upVector).z;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		start_01.x = fVar77 + fVar83 * 0.7;
		start_01.y = fVar79 + fVar69 * 0.7;
		start_01.z = fVar78 + fVar68 * 0.7;
		end_01.x = fVar77 + fVar84 * 1.4;
		end_01.y = fVar79 + fVar81 * 1.4;
		end_01.z = fVar78 + fVar70 * 1.4;
		bVar11 = UnityEngine_Physics.CheckCapsule(start_01,end_01,0.35,1,1);
		if (bVar11) {
		LAB_02b788a8:
			fVar86 = (float)((int)fVar86 + 1);
			pSVar66 = this.log;
			pSVar43 = func_0x02600adc(object___TypeInfo,4);
			lVar46 = *(long *)pSVar17;
			uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
			if (uVar53 != 0) {
				piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
				do {
					if (*(System_Linq_IGrouping_Transform__ClimbOpening__c **)(piVar54 + -2) == System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo) {
						puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
						goto LAB_02b78920;
					}
					uVar53 = uVar53 - 1;
					piVar54 = piVar54 + 4;
				} while (uVar53 != 0);
			}
			puVar18 = (undefined8 *) func_0x025e35b8(pSVar17,System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo,0);
		LAB_02b78920:
			pUVar20 = (*(code *)*puVar18)(pSVar17,puVar18[1]);
			pUVar20 = UnityEngine_Transform.get_parent(pUVar20);
			pSVar36 = UnityEngine_Object.get_name(pUVar20);
			if ((pSVar36 != null) && (lVar46 = func_0x02600b70(pSVar36,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar43[0] = pSVar36;
			func_0x026009b8(pSVar43.m_Items,pSVar36);
			lVar46 = *(long *)pSVar17;
			uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
			if (uVar53 != 0) {
				piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
				do {
					if (*(System_Linq_IGrouping_Transform__ClimbOpening__c **)(piVar54 + -2) == System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo) {
						puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
						goto LAB_02b789d0;
					}
					uVar53 = uVar53 - 1;
					piVar54 = piVar54 + 4;
				} while (uVar53 != 0);
			}
			puVar18 = (undefined8 *) func_0x025e35b8(pSVar17,System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo,0);
		LAB_02b789d0:
			pUVar25 = (*(code *)*puVar18)(pSVar17,puVar18[1]);
			pSVar36 = UnityEngine_Object.get_name(pUVar25);
			if ((pSVar36 != null) && (lVar46 = func_0x02600b70(pSVar36,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar43[1] = pSVar36;
			func_0x026009b8(pSVar43.m_Items + 1,pSVar36);
			pSVar36 = UnityEngine_Object.get_name(pUVar24);
			if ((pSVar36 != null) && (lVar46 = func_0x02600b70(pSVar36,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar43[2] = pSVar36;
			func_0x026009b8(pSVar43.m_Items + 2,pSVar36);
			UVar88 = UnityEngine_Transform.InverseTransformPoint(root,UVar88);
			auStack_170 = UVar88._0_8_;
			fStack_168 = UVar88.z;
			pIVar34 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_170);
			if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar43.obj).klass)._1).element_class), lVar46 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar43[3] = pIVar34;
			func_0x026009b8(pSVar43.m_Items + 3,pIVar34);
			pSVar36 = System_String.Format("   {0}/{1} {2} at {3}: blocked",pSVar43);
			System_Text_StringBuilder.AppendLine(pSVar66,pSVar36);
		}
		goto LAB_02b7864c;
		code_r0x02b76068:
		bVar11 = UnityEngine_Renderer.get_enabled(pUVar25);
		if ((0.01 < fVar82) || (!bVar11)) {
		LAB_02b7608c:
			pSVar66 = this.log;
			iVar14 = iVar14 + 1;
			values = func_0x02600adc(string___TypeInfo,7);
			values[0] = "   ";
			func_0x026009b8();
			pSVar36 = UnityEngine_Object.get_name(pUVar24);
			values[1] = pSVar36;
			func_0x026009b8();
			values[2] = ": on ";
			func_0x026009b8();
			pUVar24 =  UnityEngine_RaycastHit.get_collider(&UStack_f0);
			pSVar36 = UnityEngine_Object.get_name(pUVar24);
			values[3] = pSVar36;
			func_0x026009b8();
			values[4] = ", visible surface ";
			func_0x026009b8();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pUVar25,null);
			pSVar36 = "NONE";
			if (bVar11) {
				fStack_f4 = fVar82 * 100.0;
				pSVar36 = System_Single.ToString(fStack_f4,&fStack_f4, "F1");
				pSVar36 = System_String.Concat(pSVar36," cm");
			}
			values[5] = pSVar36;
			func_0x026009b8();
			values[6] = " from the collider top";
			func_0x026009b8();
			pSVar36 = System_String.Concat(values);
			System_Text_StringBuilder.AppendLine(pSVar66,pSVar36);
		}
		goto LAB_02b75df0;
		while( true ) {
			uVar53 = uVar53 - 1;
			piVar54 = piVar54 + 4;
			if (uVar53 == 0) break;
		LAB_02b76d3c:
			if (*(System_IDisposable_c **)(piVar54 + -2) == System_IDisposable_TypeInfo) {
				puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
				goto LAB_02b76d88;
			}
		}
		LAB_02b76d54:
		puVar18 = (undefined8 *)func_0x025e35b8(plVar19,System_IDisposable_TypeInfo,0);
		LAB_02b76d88:
		(*(code *)*puVar18)(plVar19,puVar18[1]);
		LAB_02b76d94:
		auStack_170._0_4_ = __this_03._CountFull_k__BackingField;
		pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
		auStack_188._0_4_ = __this_03._CountBillboard_k__BackingField;
		pIVar35 = func_0x02600b74(int_TypeInfo,auStack_188);
		fStack_154 = fVar82;
		arg2 = func_0x02600b74(int_TypeInfo,&fStack_154);
		pSVar36 = System_String.Format("J. tree levels match the camera distance right now ({0} full, {1} billboard, {2} wrong)",pIVar34,pIVar35,arg2);
		Wardraft_Dev_WinterMapSelfTest.Check(this,fVar82 == 0.0,pSVar36,arg2);
		LAB_02b76e1c:
		pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapBuildingInfo>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_11 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_1;
		if (__this_11 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_11 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_11,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_1__, 0x0);
			pWVar50 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar50.__9__31_1 = __this_11;
			func_0x026009b8(&pWVar50.__9__31_1,__this_11);
		}
		pSVar17 = System_Linq_Enumerable.Where<object>(pSVar15, __this_11, Method_System_Linq_Enumerable_Where<MapBuildingInfo>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_12 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_2;
		if (__this_12 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_12 =  func_0x02600c80(System_Func<MapBuildingInfo,_float>_TypeInfo);
			System_Func<object,_float>.ctor(__this_12,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_2__, 0x0);
			pWVar50 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar50.__9__31_2 = __this_12;
			func_0x026009b8(&pWVar50.__9__31_2,__this_12);
		}
		pSVar29 = System_Linq_Enumerable.OrderBy<object,_float>(pSVar17,__this_12,  Method_System_Linq_Enumerable_OrderBy<MapBuildingInfo,_float>__);
		pSVar38 =  System_Linq_Enumerable.ToList<object>(pSVar29, Method_System_Linq_Enumerable_ToList<MapBuildingInfo>__);
		__this_05 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_05,Method_System_Collections_Generic_List<Vector3>__ctor__);
		if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_06 = Wardraft_Combat_SpawnPoint.All;
		if (__this_06 == null) goto LAB_02b790fc;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_170, __this_06,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
		SStack_110._index = (int)fStack_168;
		SStack_110._version = (int)fStack_164;
		SStack_110._list = auStack_170;
		SStack_110._current = pUStack_160;
		while (bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__), bVar11) {
			pUVar20 = UnityEngine_Component.get_transform(SStack_110._current);
			UVar88 = UnityEngine_Transform.get_position(pUVar20);
			pMVar44 = Method_System_Collections_Generic_List<Vector3>_Add__;
			pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar51 = __this_05._items;
			fVar77 = (pUVar49.upVector).x;
			fVar86 = (pUVar49.upVector).y;
			fVar82 = (pUVar49.upVector).z;
			__this_05._version = __this_05._version + 1;
			uVar45 = __this_05._size;
			UVar89.x = UVar88.x + fVar77 * 1.6;
			UVar89.y = UVar88.y + fVar86 * 1.6;
			UVar89.z = UVar88.z + fVar82 * 1.6;
			if (uVar45 < (uint)pUVar51.Length) {
				__this_05._size = uVar45 + 1;
				pUVar51[(int)uVar45].x = UVar89.x;
				pUVar51[(int)uVar45].y = UVar89.y;
				pUVar51[(int)uVar45].z = UVar89.z;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,UVar89, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar44 + 0x20) + 0xc0) + 0x70));
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
		if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar57 = Wardraft_Combat_LootSpawnPoint.All;
		if (pSVar57 == null) goto LAB_02b790fc;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_170, pSVar57,  Method_System_Collections_Generic_List<LootSpawnPoint>_GetEnumerator__);
		SStack_130._index = (int)fStack_168;
		SStack_130._version = (int)fStack_164;
		SStack_130._list = auStack_170;
		SStack_130._current = pUStack_160;
		while (bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<LootSpawnPoint>_MoveNext__), bVar11) {
			pUVar20 = UnityEngine_Component.get_transform(SStack_130._current);
			UVar88 = UnityEngine_Transform.get_position(pUVar20);
			pMVar44 = Method_System_Collections_Generic_List<Vector3>_Add__;
			pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar51 = __this_05._items;
			fVar82 = (pUVar49.upVector).x;
			fVar86 = (pUVar49.upVector).y;
			fVar77 = (pUVar49.upVector).z;
			__this_05._version = __this_05._version + 1;
			uVar45 = __this_05._size;
			UVar90.x = UVar88.x + fVar82;
			UVar90.y = UVar88.y + fVar86;
			UVar90.z = UVar88.z + fVar77;
			if (uVar45 < (uint)pUVar51.Length) {
				__this_05._size = uVar45 + 1;
				pUVar51[(int)uVar45].x = UVar90.x;
				pUVar51[(int)uVar45].y = UVar90.y;
				pUVar51[(int)uVar45].z = UVar90.z;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,UVar90, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar44 + 0x20) + 0xc0) + 0x70));
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<LootSpawnPoint>_Dispose__);
		iVar14 = -0x2c;
		do {
			iVar13 = -0x34;
			do {
				uVar45 = 0;
				UVar88 = UnityEngine_Transform.TransformPoint(root,(float)iVar14,1.6,(float)(iVar13 + 8));
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				lVar46 = (ulong)uVar45 << 0x20;
				bVar11 = UnityEngine_Physics.CheckSphere(UVar88,0.3,1,1);
				pMVar44 = Method_System_Collections_Generic_List<Vector3>_Add__;
				if (!bVar11) {
					if (__this_05 == null) goto LAB_02b790fc;
					pUVar51 = __this_05._items;
					__this_05._version = __this_05._version + 1;
					if (pUVar51 == null) goto LAB_02b790fc;
					uVar74 = __this_05._size;
					if (uVar74 < (uint)pUVar51.Length) {
						__this_05._size = uVar74 + 1;
						pUVar51[(int)uVar74].x = UVar88.x;
						pUVar51[(int)uVar74].y = UVar88.y;
						pUVar51[(int)uVar74].z = UVar88.z;
					}
					else {
						lVar46 = (ulong)uVar45 << 0x20;
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_05,UVar88, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar44 + 0x20) + 0xc0) + 0x70));
					}
				}
				iVar13 = iVar13 + 8;
			} while (iVar13 < 0x25);
			bVar11 = iVar14 < 0x25;
			iVar14 = iVar14 + 8;
		} while (bVar11);
		pSVar66 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar66);
		pSVar33 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
		System_Collections_Generic_List<float>.ctor(pSVar33,Method_System_Collections_Generic_List<float>__ctor__);
		if (pSVar38 == null) goto LAB_02b790fc;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_170,pSVar38,  Method_System_Collections_Generic_List<MapBuildingInfo>_GetEnumerator__);
		fVar82 = 99.0;
		SStack_150._index = (int)fStack_168;
		SStack_150._version = (int)fStack_164;
		SStack_150._list = auStack_170;
		SStack_150._current = pUStack_160;
		while( true ) {
			uVar72 = (undefined4)((ulong)lVar46 >> 0x20);
			bVar11 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_150,  Method_System_Collections_Generic_List_Enumerator<MapBuildingInfo>_MoveNext__);
			pIVar34 = SStack_150._current;
			if (!bVar11) break;
			__this_07 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_2_TypeInfo);
			Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_2.ctor(__this_07);
			lVar46 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
			uVar45 = (uint)*(ulong *)(lVar46 + 0x18);
			*(undefined8 *)(lVar46 + 0x20) = *(undefined8 *)((long)&(((long)pIVar34 + 0x18)).monitor + 4);
			*(undefined8 *)(lVar46 + 0x28) = *(undefined8 *)((long)&(((long)pIVar34 + 0x18)).m_CachedPtr + 4);
			uVar71 = *(undefined4 *)&(((long)pIVar34 + 0x30)).klass;
			*(undefined4 *)(lVar46 + 0x30) = *(undefined4 *)((long)&(((long)pIVar34 + 0x18)).monitor + 4);
			*(undefined4 *)(lVar46 + 0x34) = uVar71;
			uVar32 = NEON_rev64((((long)pIVar34 + 0x18)).m_CachedPtr,4);
			*(undefined8 *)(lVar46 + 0x38) = uVar32;
			if (0 < (int)uVar45) {
				uVar53 = 0;
				uVar48 = *(ulong *)(lVar46 + 0x18) & 0xffffffff;
				pfVar59 = (float *)(lVar46 + 0x24);
				do {
					pWVar62 = *ppWVar55;
					uVar72 = 0;
					UVar88 = UnityEngine_Transform.TransformPoint(root,pfVar59[-1],0.0,*pfVar59);
					fVar86 = Wardraft_Maps_PlayableArea.DistanceToWall(&pWVar62.area,UVar88);
					uVar48 = (ulong)*(uint *)(lVar46 + 0x18);
					uVar53 = uVar53 + 1;
					if (fVar86 <= fVar82) {
						fVar82 = fVar86;
					}
					pfVar59 = pfVar59 + 2;
				} while ((long)uVar53 < (long)(int)*(uint *)(lVar46 + 0x18));
			}
			pUVar20 = UnityEngine_Component.get_transform(pIVar34);
			pUVar20 = UnityEngine_Transform.Find(pUVar20,"Cabin_Floor");
			pUVar39 =  UnityEngine_Component.GetComponent<object>(pUVar20, Method_UnityEngine_Component_GetComponent<Collider>__);
			UnityEngine_Collider.get_bounds(auStack_188,pUVar39);
			auStack_170 = (undefined1  [8])CONCAT44(auStack_188._4_4_,auStack_188._0_4_);
			fStack_168 = (float)auStack_188._8_4_;
			fStack_164 = (float)auStack_188._12_4_;
			pUStack_160 = auStack_188._16_8_;
			(__this_07.floor).m_Extents.y = (float)auStack_188._16_4_;
			(__this_07.floor).m_Extents.z = (float)auStack_188._20_4_;
			*(undefined8 *)&(__this_07.floor).m_Center.z = auStack_188._8_8_;
			*(undefined1 (*) [8])&(__this_07.floor).m_Center = auStack_170;
			pSVar17 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			uVar45 = *(uint *)(pSVar17 + 0x18);
			fVar86 = (UnityEngine_Vector3.rightVector).z;
			*(undefined8 *)(pSVar17 + 0x20) = *(undefined8 *)&UnityEngine_Vector3.rightVector;
			*(float *)(pSVar17 + 0x28) = fVar86;
			if (cRam0000000005e091e5 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e5 = '\x01';
				uVar45 = *(uint *)(pSVar17 + 0x18);
			}
			fVar86 = (UnityEngine_Vector3.leftVector).z;
			*(undefined8 *)(pSVar17 + 0x2c) = *(undefined8 *)&UnityEngine_Vector3.leftVector;
			*(float *)(pSVar17 + 0x34) = fVar86;
			if (cRam0000000005e09133 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09133 = '\x01';
				uVar45 = *(uint *)(pSVar17 + 0x18);
			}
			fVar86 = (UnityEngine_Vector3.forwardVector).z;
			*(undefined8 *)(pSVar17 + 0x38) = *(undefined8 *)&UnityEngine_Vector3.forwardVector;
			*(float *)(pSVar17 + 0x40) = fVar86;
			if (cRam0000000005e09255 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09255 = '\x01';
				uVar45 = *(uint *)(pSVar17 + 0x18);
			}
			fVar86 = (UnityEngine_Vector3.backVector).z;
			*(undefined8 *)(pSVar17 + 0x44) = *(undefined8 *)&UnityEngine_Vector3.backVector;
			*(float *)(pSVar17 + 0x4c) = fVar86;
			__this_08 =  func_0x02600c80(System_Func<Vector3,_Vector3>_TypeInfo);
			System_Func<Vector3,_Vector3>.ctor(__this_08,__this_07, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_2_<V4Checks>b__13__, 0x0);
			pSVar27 = System_Linq_Enumerable.Select<Vector3,_Vector3>(pSVar17,__this_08,  Method_System_Linq_Enumerable_Select<Vector3,_Vector3>__);
			pUVar51 = System_Linq_Enumerable.ToArray<Vector3>(pSVar27, Method_System_Linq_Enumerable_ToArray<Vector3>__);
			__this_07.eyes = pUVar51;
			func_0x026009b8();
			__this_09 = func_0x02600c80(System_Func<Vector3,_bool>_TypeInfo);
			System_Func<Vector3,_bool>.ctor(__this_09,__this_07, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass31_2_<V4Checks>b__14__, 0x0);
			fVar86 = (float)System_Linq_Enumerable.Count<Vector3>(__this_05, __this_09, Method_System_Linq_Enumerable_Count<Vector3>__);
			pMVar44 = Method_System_Collections_Generic_List<float>_Add__;
			iVar14 = __this_05._size;
			pSVar52 = pSVar33._items;
			pSVar33._version = pSVar33._version + 1;
			uVar45 = pSVar33._size;
			uVar71 = 0;
			fVar77 = (float)(int)fVar86 / (float)iVar14;
			if (uVar45 < (uint)pSVar52.Length) {
				pSVar33._size = uVar45 + 1;
				pSVar52[(int)uVar45] = fVar77;
			}
			else {
				uVar71 = 0;
				System_Collections_Generic_List<float>.AddWithResize(pSVar33,fVar77, *(MethodInfo_359477C **)(*(long *)(*(long *)(pMVar44 + 0x20) + 0xc0) + 0x70));
			}
			pSVar15 = func_0x02600adc(object___TypeInfo,5);
			pSVar36 = UnityEngine_Object.get_name(pIVar34);
			if ((pSVar36 != null) && (lVar46 = func_0x02600b70(pSVar36,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar15[0] = pSVar36;
			func_0x026009b8(pSVar15.m_Items,pSVar36);
			auStack_188._0_4_ = *(float *)((long)&(((long)pIVar34 + 0x30)).klass + 4);
			pIVar34 = func_0x02600b74(float_TypeInfo,auStack_188);
			if ((pIVar34 != null) && (lVar46 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar46 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar15[1] = pIVar34;
			func_0x026009b8(pSVar15.m_Items + 1,pIVar34);
			fVar77 = (__this_07.floor).m_Center.y;
			fVar79 = (__this_07.floor).m_Extents.y;
			UVar88 = UnityEngine_Transform.get_position(root);
			lVar46 = CONCAT44(uVar72,UVar88.z);
			fStack_154 = (fVar77 + fVar79) - UVar88.y;
			pIVar34 =  func_0x02600b74(fStack_154,CONCAT44(uVar71,UVar88.y),lVar46,float_TypeInfo,&fStack_154);
			if ((pIVar34 != null) && (lVar41 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar41 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar15[2] = pIVar34;
			func_0x026009b8(pSVar15.m_Items + 2,pIVar34);
			fStack_158 = fVar86;
			pIVar34 = func_0x02600b74(int_TypeInfo,&fStack_158);
			if ((pIVar34 != null) && (lVar41 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar41 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar15[3] = pIVar34;
			func_0x026009b8(pSVar15.m_Items + 3,pIVar34);
			iStack_18c = __this_05._size;
			pIVar34 = func_0x02600b74(int_TypeInfo,&iStack_18c);
			if ((pIVar34 != null) && (lVar41 = func_0x02600b70(pIVar34,(((pSVar15.obj).klass)._1).element_class), lVar41 == 0))
			{
				uVar32 = func_0x02600cac();
				FUN_02600b5c(uVar32,0);
			}
			pSVar15[4] = pIVar34;
			func_0x026009b8(pSVar15.m_Items + 4,pIVar34);
			pSVar36 = System_String.Format("{0} roof {1:F1} m (cabin {2:F1}) seen from {3}/{4}; ",pSVar15);
			System_Text_StringBuilder.Append(pSVar66,pSVar36);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_150,  Method_System_Collections_Generic_List_Enumerator<MapBuildingInfo>_Dispose__);
		if (pSVar38._size == 3) {
			pIVar34 = System_Collections_Generic_List<object>.get_Item(pSVar38,1,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			if (pIVar34 == null) goto LAB_02b790fc;
			fVar86 = *(float *)((long)&pIVar34[3].klass + 4);
			pIVar34 = System_Collections_Generic_List<object>.get_Item(pSVar38,0,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			if (pIVar34 == null) goto LAB_02b790fc;
			if (fVar86 - *(float *)((long)&pIVar34[3].klass + 4) < 2.0) goto LAB_02b77a08;
			pIVar34 = System_Collections_Generic_List<object>.get_Item(pSVar38,2,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			if (pIVar34 == null) goto LAB_02b790fc;
			fVar86 = *(float *)((long)&pIVar34[3].klass + 4);
			pIVar34 = System_Collections_Generic_List<object>.get_Item(pSVar38,1,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			if (pIVar34 == null) goto LAB_02b790fc;
			bVar11 = false;
			if ((2.0 <= fVar86 - *(float *)((long)&pIVar34[3].klass + 4)) && (bVar11 = false, 3.0 <= fVar82)) {
				if (pSVar33 == null) goto LAB_02b790fc;
				if (pSVar33._size == 3) {
					fVar86 = System_Collections_Generic_List<float>.get_Item(pSVar33,2,  Method_System_Collections_Generic_List<float>_get_Item__);
					fVar77 = System_Linq_Enumerable.Max(pSVar33);
					bVar11 = fVar77 + -0.0001 <= fVar86;
				}
				else {
					bVar11 = false;
				}
			}
		}
		else {
		LAB_02b77a08:
			bVar11 = false;
		}
		auStack_170._0_4_ = fVar82;
		pIVar34 = func_0x02600b74(float_TypeInfo,auStack_170);
		auStack_188._0_4_ = System_Linq_Enumerable.LastOrDefault<float>(pSVar33, Method_System_Linq_Enumerable_LastOrDefault<float>__);
		pIVar35 = func_0x02600b74(float_TypeInfo,auStack_188);
		pSVar36 = System_String.Format("J. watchtowers: {0}closest to the outer wall {1:F2} m; tallest the most exposed {2:P0}",pSVar66,pIVar34,pIVar35);
		if (this != null) {
			Wardraft_Dev_WinterMapSelfTest.Check(this,bVar11,pSVar36,pIVar35);
			pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapRoom>__);
			if (pSVar15 != null) {
				uVar60 = pSVar15.Length;
				iVar14 = (int)uVar60;
				fVar82 = 0.0;
				if (iVar14 < 1) {
					fStack_1fc = 0.0;
					fStack_200 = fVar82;
				}
				else {
					fStack_200 = 0.0;
					fStack_1fc = 0.0;
					do {
						if ((uint)(float)uVar60 <= (uint)fVar82) goto LAB_02b79188;
						pUVar24 = pSVar15[(int)fVar82];
						if (pUVar24 == null) goto LAB_02b790fc;
						pUVar20 = UnityEngine_Component.get_transform(pUVar24);
						pSVar27 = System_Linq_Enumerable.Cast<object>(pUVar20, Method_System_Linq_Enumerable_Cast<Transform>__);
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						pSVar56 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_16;
						if (pSVar56 == null) {
							if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
							}
							pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
							pSVar56 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(pSVar56,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_16__, 0x0);
							pWVar50 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
							pWVar50.__9__31_16 = pSVar56;
							func_0x026009b8(&pWVar50.__9__31_16,pSVar56);
						}
						iVar14 = System_Linq_Enumerable.Count<object>(pSVar27, pSVar56, Method_System_Linq_Enumerable_Count<Transform>__);
						if (iVar14 < 8) {
							pSVar66 = this.log;
							pSVar36 = UnityEngine_Object.get_name(pUVar24);
							auStack_170._0_4_ = iVar14;
							pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
							pSVar36 = System_String.Format("   {0}: {1} props",pSVar36,pIVar34);
							if (pSVar66 == null) goto LAB_02b790fc;
							fStack_200 = (float)((int)fStack_200 + 1);
							System_Text_StringBuilder.AppendLine(pSVar66,pSVar36);
						}
						ppvVar61 = (void **)((long)&pUVar24[2].klass + 4);
						plVar63 = (longlong *)((long)&pUVar24[2].monitor + 4);
						fVar77 = (float)*plVar63 - SUB84(*ppvVar61,0);
						fVar79 = (float)((ulong)*plVar63 >> 0x20) - (float)((ulong)*ppvVar61 >> 0x20);
						fVar86 = fVar79;
						if (fVar77 < fVar79) {
							fVar86 = fVar77;
						}
						lVar46 = func_0x02600adc(float___TypeInfo,3);
						if (lVar46 == 0) goto LAB_02b790fc;
						uVar45 = (uint)*(ulong *)(lVar46 + 0x18);
						if ((uVar45 < 2) || (*(float *)(lVar46 + 0x24) = fVar86 * -0.25, uVar45 == 2)) goto LAB_02b79188;
						*(float *)(lVar46 + 0x28) = fVar86 * 0.25;
						if (0 < (int)uVar45) {
							uVar53 = 0;
							uVar48 = *(ulong *)(lVar46 + 0x18) & 0xffffffff;
							ppvVar10 = ppvVar61;
							plVar9 = plVar63;
							ppvVar8 = &pUVar24[2].monitor;
							plVar2 = &pUVar24[2].m_CachedPtr;
							if (fVar77 < fVar79) {
								ppvVar10 = &pUVar24[2].monitor;
								plVar9 = &pUVar24[2].m_CachedPtr;
								ppvVar8 = ppvVar61;
								plVar2 = plVar63;
							}
							do {
								if (uVar48 <= uVar53) goto LAB_02b79188;
								fVar86 = *(float *)plVar9;
								fVar78 = *(float *)ppvVar10 + 0.6;
								if (fVar86 + -0.6 < fVar78) goto LAB_02b77ec4;
								fVar83 = *(float *)(lVar46 + uVar53 * 4 + 0x20) + (*(float *)ppvVar8 + *(float *)plVar2) * 0.5;
								do {
									fVar69 = fVar78;
									fVar68 = fVar83;
									if (fVar77 < fVar79) {
										fVar69 = fVar83;
										fVar68 = fVar78;
									}
									UVar88 = UnityEngine_Transform.TransformPoint(root,fVar69,*(float *)((long)&pUVar24[2].m_CachedPtr + 4),fVar68);
									pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar69 = (pUVar49.upVector).x;
									fVar68 = (pUVar49.upVector).y;
									fVar70 = (pUVar49.upVector).z;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									start.x = UVar88.x + fVar69 * 0.4;
									start.y = UVar88.y + fVar68 * 0.4;
									start.z = UVar88.z + fVar70 * 0.4;
									end.x = UVar88.x + fVar69 * 1.4;
									end.y = UVar88.y + fVar68 * 1.4;
									end.z = UVar88.z + fVar70 * 1.4;
									bVar11 = UnityEngine_Physics.CheckCapsule(start,end,0.3,1,1);
									fVar78 = fVar78 + 0.4;
								} while ((fVar78 <= fVar86 + -0.6) && (!bVar11));
								if (!bVar11) goto LAB_02b77ec4;
								uVar48 = (ulong)*(uint *)(lVar46 + 0x18);
								uVar53 = uVar53 + 1;
							} while ((long)uVar53 < (long)(int)*(uint *)(lVar46 + 0x18));
						}
						pSVar66 = this.log;
						pSVar36 = UnityEngine_Object.get_name(pUVar24);
						pSVar36 = System_String.Concat("   ",pSVar36,": no clear lane along its long axis");
						if (pSVar66 == null) goto LAB_02b790fc;
						fStack_1fc = (float)((int)fStack_1fc + 1);
						System_Text_StringBuilder.AppendLine(pSVar66,pSVar36);
		LAB_02b77ec4:
						uVar60 = pSVar15.Length;
						fVar82 = (float)((int)fVar82 + 1);
						iVar14 = (int)uVar60;
					} while ((int)fVar82 < iVar14);
				}
				auStack_170._0_4_ = iVar14;
				pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
				auStack_188._0_4_ = fStack_200;
				pIVar35 = func_0x02600b74(int_TypeInfo,auStack_188);
				pMVar44 = 0x0;
				pSVar36 = System_String.Format("J. {0} rooms, every one with >= 8 props ({1} fewer)",pIVar34,pIVar35);
				Wardraft_Dev_WinterMapSelfTest.Check(this,fStack_200 == 0.0 && 0x1d < iVar14,pSVar36,pMVar44);
				fStack_154 = fStack_1fc;
				pIVar34 = func_0x02600b74(int_TypeInfo,&fStack_154);
				pSVar36 = System_String.Format("J. every room has a passable lane through the middle (capsule r 0.3, 0.1-1.7 m, wall to wall along the long axis) ({0} blocked)",pIVar34);
				Wardraft_Dev_WinterMapSelfTest.Check(this,fStack_1fc == 0.0,pSVar36,pMVar44);
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_13 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_3;
				if (__this_13 == null) {
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
					__this_13 =  func_0x02600c80(System_Func<MapRoom,_RoomType>_TypeInfo);
					System_Func<object,_Int32Enum>.ctor(__this_13,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_3__, 0x0);
					pWVar50 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
					pWVar50.__9__31_3 = __this_13;
					func_0x026009b8(&pWVar50.__9__31_3,__this_13);
				}
				pSVar42 = System_Linq_Enumerable.GroupBy<object,_Int32Enum>(pSVar15, __this_13,  Method_System_Linq_Enumerable_GroupBy<MapRoom,_RoomType>__);
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				__this_14 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_4;
				if (__this_14 == null) {
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
					}
					pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
					__this_14 =  func_0x02600c80(System_Func<IGrouping<RoomType,_MapRoom>,_RoomType>_TypeInfo);
					System_Func<object,_Int32Enum>.ctor(__this_14,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_4__, 0x0);
					pWVar50 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
					pWVar50.__9__31_4 = __this_14;
					func_0x026009b8(&pWVar50.__9__31_4,__this_14);
				}
				pSVar27 = System_Linq_Enumerable.Select<object,_Int32Enum>(pSVar42, __this_14,  Method_System_Linq_Enumerable_Select<IGrouping<RoomType,_MapRoom>,_RoomType>__);
				values_00 = System_Linq_Enumerable.ToList<Int32Enum>(pSVar27, Method_System_Linq_Enumerable_ToList<RoomType>__);
				if (values_00 != null) {
					iVar14 = *(int *)(values_00 + 0x18);
					auStack_170._0_4_ = iVar14;
					pIVar34 = func_0x02600b74(int_TypeInfo,auStack_170);
					pSVar36 = System_String.Join<Int32Enum>(", ", values_00, Method_System_String_Join<RoomType>__);
					pIVar35 = 0x0;
					pSVar36 = System_String.Format("J. room types used: {0} ({1})",pIVar34,pSVar36);
					Wardraft_Dev_WinterMapSelfTest.Check(this,0xe < iVar14,pSVar36,pIVar35);
					pSVar15 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<ClimbOpening>__);
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
					}
					pSVar58 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__31_17;
					if (pSVar58 == null) {
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						pWVar64 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
						pSVar58 =  func_0x02600c80(System_Func<ClimbOpening,_Transform>_TypeInfo);
						pIVar35 = 0x0;
						System_Func<object,_object>.ctor(pSVar58,pWVar64, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V4Checks>b__31_17__, 0x0);
						pWVar50 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
						pWVar50.__9__31_17 = pSVar58;
						func_0x026009b8(&pWVar50.__9__31_17,pSVar58);
					}
					pSVar42 = System_Linq_Enumerable.GroupBy<object,_object>(pSVar15, pSVar58,  Method_System_Linq_Enumerable_GroupBy<ClimbOpening,_Transform>__);
					if (pSVar42 != null) {
						lVar46 = *(long *)pSVar42;
						uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
						if (uVar53 != 0) {
							piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerable_IGrouping_Transform__ClimbOpening___c **) (piVar54 + -2) == System_Collections_Generic_IEnumerable<IGrouping<Transform,_ClimbOpening>>_TypeInfo) {
									puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
									goto LAB_02b78340;
								}
								uVar53 = uVar53 - 1;
								piVar54 = piVar54 + 4;
							} while (uVar53 != 0);
						}
						puVar18 = (undefined8 *) func_0x025e35b8(pSVar42, System_Collections_Generic_IEnumerable<IGrouping<Transform,_ClimbOpening>>_TypeInfo,0);
		LAB_02b78340:
						plVar19 = (long *)(*(code *)*puVar18)(pSVar42,puVar18[1]);
						fVar82 = 0.0;
						fVar86 = 0.0;
						do {
							lVar46 = *plVar19;
							uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
							if (uVar53 != 0) {
								piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar54 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
										goto LAB_02b783e8;
									}
									uVar53 = uVar53 - 1;
									piVar54 = piVar54 + 4;
								} while (uVar53 != 0);
							}
							puVar18 = (undefined8 *) func_0x025e35b8(plVar19,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b783e8:
							uVar53 = (*(code *)*puVar18)(plVar19,puVar18[1]);
							if ((uVar53 & 1) == 0) {
								if (plVar19 == (long *)0x0) goto LAB_02b78d70;
								lVar46 = *plVar19;
								uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
								if (uVar53 == 0) goto LAB_02b78d48;
								piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
								goto LAB_02b78d30;
							}
							lVar46 = *plVar19;
							uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
							if (uVar53 != 0) {
								piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerator_IGrouping_Transform__ClimbOpening___c **)(piVar54 + -2) == System_Collections_Generic_IEnumerator<IGrouping<Transform,_ClimbOpening>>_TypeInfo) {
										puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
										goto LAB_02b78450;
									}
									uVar53 = uVar53 - 1;
									piVar54 = piVar54 + 4;
								} while (uVar53 != 0);
							}
							puVar18 = (undefined8 *) func_0x025e35b8(plVar19, System_Collections_Generic_IEnumerator<IGrouping<Transform,_ClimbOpening>>_TypeInfo,0);
		LAB_02b78450:
							pSVar17 =  (*(code *)*puVar18)(plVar19,puVar18[1]);
							iVar14 = System_Linq_Enumerable.Count<object>(pSVar17, Method_System_Linq_Enumerable_Count<ClimbOpening>__);
							if (iVar14 < 2) {
								fVar82 = (float)((int)fVar82 + 1);
								lVar46 = *(long *)pSVar17;
								pSVar66 = this.log;
								uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
								if (uVar53 != 0) {
									piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
									do {
										if (*(System_Linq_IGrouping_Transform__ClimbOpening__c **)(piVar54 + -2) == System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo) {
											puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
											goto LAB_02b784e4;
										}
										uVar53 = uVar53 - 1;
										piVar54 = piVar54 + 4;
									} while (uVar53 != 0);
								}
								puVar18 = (undefined8 *) func_0x025e35b8(pSVar17, System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo,0);
		LAB_02b784e4:
								pUVar20 = (*(code *)*puVar18)(pSVar17,puVar18[1]);
								pUVar20 = UnityEngine_Transform.get_parent(pUVar20);
								pSVar36 = UnityEngine_Object.get_name(pUVar20);
								lVar46 = *(long *)pSVar17;
								uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
								if (uVar53 != 0) {
									piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
									do {
										if (*(System_Linq_IGrouping_Transform__ClimbOpening__c **)(piVar54 + -2) == System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo) {
											puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
											goto LAB_02b78560;
										}
										uVar53 = uVar53 - 1;
										piVar54 = piVar54 + 4;
									} while (uVar53 != 0);
								}
								puVar18 = (undefined8 *) func_0x025e35b8(pSVar17, System_Linq_IGrouping<Transform,_ClimbOpening>_TypeInfo,0);
		LAB_02b78560:
								pUVar24 = (*(code *)*puVar18)(pSVar17,puVar18[1]);
								arg1 = UnityEngine_Object.get_name(pUVar24);
								iVar14 = System_Linq_Enumerable.Count<object>(pSVar17, Method_System_Linq_Enumerable_Count<ClimbOpening>__);
								auStack_170._0_4_ = iVar14;
								pIVar35 = func_0x02600b74(int_TypeInfo,auStack_170);
								pSVar36 = System_String.Format("   {0}/{1}: {2} climb opening(s)",pSVar36, arg1,pIVar35);
								System_Text_StringBuilder.AppendLine(pSVar66,pSVar36);
							}
							lVar46 = *(long *)pSVar17;
							uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
							if (uVar53 != 0) {
								piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerable_ClimbOpening__c **)(piVar54 + -2) == System_Collections_Generic_IEnumerable<ClimbOpening>_TypeInfo) {
										puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
										goto LAB_02b78638;
									}
									uVar53 = uVar53 - 1;
									piVar54 = piVar54 + 4;
								} while (uVar53 != 0);
							}
							puVar18 = (undefined8 *) func_0x025e35b8(pSVar17, System_Collections_Generic_IEnumerable<ClimbOpening>_TypeInfo, 0);
		LAB_02b78638:
							plVar26 = (long *)(*(code *)*puVar18)(pSVar17,puVar18[1]);
		LAB_02b7864c:
							lVar46 = *plVar26;
							uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
							if (uVar53 != 0) {
								piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar54 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
										goto LAB_02b786a4;
									}
									uVar53 = uVar53 - 1;
									piVar54 = piVar54 + 4;
								} while (uVar53 != 0);
							}
							puVar18 = (undefined8 *) func_0x025e35b8(plVar26,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b786a4:
							uVar53 = (*(code *)*puVar18)(plVar26,puVar18[1]);
							if ((uVar53 & 1) != 0) {
								lVar46 = *plVar26;
								uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
								if (uVar53 != 0) {
									piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_ClimbOpening__c **)(piVar54 + -2) == System_Collections_Generic_IEnumerator<ClimbOpening>_TypeInfo) {
											puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
											goto LAB_02b78700;
										}
										uVar53 = uVar53 - 1;
										piVar54 = piVar54 + 4;
									} while (uVar53 != 0);
								}
								puVar18 = (undefined8 *) func_0x025e35b8(plVar26, System_Collections_Generic_IEnumerator<ClimbOpening>_TypeInfo,0);
		LAB_02b78700:
								pUVar24 = (*(code *)*puVar18)(plVar26,puVar18[1]);
								pUVar20 = UnityEngine_Component.get_transform(pUVar24);
								UVar88 = UnityEngine_Transform.get_position(pUVar20);
								fVar78 = UVar88.z;
								fVar79 = UVar88.y;
								fVar77 = UVar88.x;
								if (*(char *)&pUVar24[2].klass == '\0') goto LAB_02b787d0;
								pUVar49 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar69 = (pUVar49.upVector).x;
								fVar68 = (pUVar49.upVector).y;
								fVar83 = (pUVar49.upVector).z;
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								start_00.x = fVar77 + fVar69 * 0.45;
								start_00.y = fVar79 + fVar68 * 0.45;
								start_00.z = fVar78 + fVar83 * 0.45;
								end_00.x = fVar77 + fVar69 * 1.6;
								end_00.y = fVar79 + fVar68 * 1.6;
								end_00.z = fVar78 + fVar83 * 1.6;
								bVar11 = UnityEngine_Physics.CheckCapsule(start_00,end_00,0.3,1,1);
								if (bVar11) goto LAB_02b788a8;
								goto LAB_02b7864c;
							}
							if (plVar26 != (long *)0x0) {
								lVar46 = *plVar26;
								uVar53 = (ulong)*(ushort *)(lVar46 + 0x12e);
								if (uVar53 != 0) {
									piVar54 = (int *)(*(long *)(lVar46 + 0xb0) + 8);
									do {
										if (*(System_IDisposable_c **)(piVar54 + -2) == System_IDisposable_TypeInfo) {
											puVar18 = (undefined8 *)(lVar46 + (long)*piVar54 * 0x10 + 0x138);
											goto LAB_02b78b68;
										}
										uVar53 = uVar53 - 1;
										piVar54 = piVar54 + 4;
									} while (uVar53 != 0);
								}
								puVar18 = (undefined8 *)func_0x025e35b8(plVar26,System_IDisposable_TypeInfo,0);
		LAB_02b78b68:
								(*(code *)*puVar18)(plVar26,puVar18[1]);
							}
						} while( true );
					}
				}
			}
		}
		LAB_02b790fc:
		ThrowNullReferenceException();
	}

	private void V5Checks(MapDefinition map)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass32_0_o *__this_00;
		UnityEngine_Transform_o *root;
		System_Object_array *pSVar4;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Linq_IOrderedEnumerable_TSource__o *source_00;
		System_Collections_Generic_List_MapBuildingInfo__o *pSVar5;
		Wardraft_Maps_MapBuildingInfo_o *pWVar6;
		Il2CppObject *pIVar7;
		System_Func_object__bool__o *pSVar8;
		long lVar9;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_String_o *pSVar10;
		Il2CppObject *pIVar11;
		System_Array_o *array;
		System_String_array *pSVar12;
		System_Text_RegularExpressions_Match_o *__this_01;
		System_Text_RegularExpressions_GroupCollection_o *__this_02;
		System_Text_RegularExpressions_Group_o *__this_03;
		System_String_o *pSVar13;
		undefined8 uVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *pMVar15;
		uint uVar16;
		uint uVar17;
		int iVar18;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar19;
		ulonglong uVar20;
		ulong uVar21;
		ulong uVar22;
		Wardraft_Maps_MapDefinition_o *pWVar23;
		System_String_o **ppSVar24;
		Wardraft_Maps_MapDefinition_o **ppWVar25;
		int iVar26;
		ulong uVar27;
		System_Func_Transform__bool__o *__this_04;
		System_Func_MapBuildingInfo__bool__o *pSVar28;
		System_Collections_Generic_List_MapBuildingInfo__o **ppSVar29;
		Wardraft_Maps_MapBuildingInfo_o **ppWVar30;
		System_Func_Collider__bool__o *__this_05;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar31;
		System_Func_MapBuildingInfo__float__o *__this_06;
		float *pfVar32;
		System_Func_MapBuildingInfo__string__o *__this_07;
		float fVar33;
		float fVar34;
		float fVar35;
		undefined4 uVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector2_o UVar50;
		UnityEngine_Vector2_o UVar51;
		float fStack_120;
		float fStack_11c;
		float fStack_118;
		float fStack_114;
		Wardraft_Maps_PlayableArea_o WStack_110;
		float fStack_ec;
		undefined1 auStack_e8 [8];
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		UnityEngine_Vector3_o UStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		UStack_d0.z = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass32_0_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass32_0.ctor(__this_00);
		if (__this_00 == null) goto LAB_02b7b19c;
		ppWVar25 = &__this_00.map;
		*ppWVar25 = map;
		func_0x026009b8(ppWVar25,map);
		if ((*ppWVar25 == null) || (root = UnityEngine_Component.get_transform(*ppWVar25), root == null)) goto LAB_02b7b19c;
		pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapBuildingInfo>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar28 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__32_0;
		if (pSVar28 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar28 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar28,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V5Checks>b__32_0__, 0x0);
			pWVar19 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar19.__9__32_0 = pSVar28;
			func_0x026009b8(&pWVar19.__9__32_0,pSVar28);
		}
		source = System_Linq_Enumerable.Where<object>(pSVar4, pSVar28, Method_System_Linq_Enumerable_Where<MapBuildingInfo>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_06 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__32_1;
		if (__this_06 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_06 =  func_0x02600c80(System_Func<MapBuildingInfo,_float>_TypeInfo);
			System_Func<object,_float>.ctor(__this_06,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V5Checks>b__32_1__, 0x0);
			pWVar19 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar19.__9__32_1 = __this_06;
			func_0x026009b8(&pWVar19.__9__32_1,__this_06);
		}
		source_00 = System_Linq_Enumerable.OrderByDescending<object,_float>(source,__this_06,  Method_System_Linq_Enumerable_OrderByDescending<MapBuildingInfo,_float>__);
		pSVar5 =  System_Linq_Enumerable.ToList<object>(source_00, Method_System_Linq_Enumerable_ToList<MapBuildingInfo>__);
		ppSVar29 = &__this_00.towers;
		*ppSVar29 = pSVar5;
		func_0x026009b8(ppSVar29,pSVar5);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar28 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__32_3;
		if (pSVar28 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar28 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar28,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V5Checks>b__32_3__, 0x0);
			pWVar19 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar19.__9__32_3 = pSVar28;
			func_0x026009b8(&pWVar19.__9__32_3,pSVar28);
		}
		pWVar6 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar4, pSVar28,  Method_System_Linq_Enumerable_FirstOrDefault<MapBuildingInfo>__);
		ppWVar30 = &__this_00.bw;
		*ppWVar30 = pWVar6;
		func_0x026009b8(ppWVar30,pWVar6);
		pSVar5 = __this_00.towers;
		if (pSVar5 == null) goto LAB_02b7b19c;
		if (pSVar5._size == 3) {
			pIVar7 = System_Collections_Generic_List<object>.get_Item(pSVar5,0,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			if (pIVar7 == null) goto LAB_02b7b19c;
			if (0.5 < ABS(*(float *)((long)&pIVar7[3].klass + 4) + -26.0)) goto LAB_02b7a294;
			if ((*ppSVar29 == null) || (pIVar7 = System_Collections_Generic_List<object>.get_Item(*ppSVar29,1,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__), pIVar7 == null)) goto LAB_02b7b19c;
			if (0.5 < ABS(*(float *)((long)&pIVar7[3].klass + 4) + -22.0)) goto LAB_02b7a294;
			if ((*ppSVar29 == null) || (pIVar7 = System_Collections_Generic_List<object>.get_Item(*ppSVar29,2,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__), pIVar7 == null)) goto LAB_02b7b19c;
			if (*(float *)((long)&pIVar7[3].klass + 4) < 18.0) goto LAB_02b7a294;
			if ((*ppSVar29 == null) || (pIVar7 = System_Collections_Generic_List<object>.get_Item(*ppSVar29,2,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__), pIVar7 == null)) goto LAB_02b7b19c;
			bVar3 = *(float *)((long)&pIVar7[3].klass + 4) <= 19.5;
		}
		else {
		LAB_02b7a294:
			bVar3 = false;
		}
		pSVar5 = *ppSVar29;
		if (pSVar5 == null) goto LAB_02b7b19c;
		if (pSVar5._size == 3) {
			pWVar6 =  System_Collections_Generic_List<object>.get_Item(pSVar5,0,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			pMVar15 = extraout_x1;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
				pMVar15 = extraout_x1_00;
			}
			UVar50 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(pWVar6,pMVar15);
			if (0.0 <= UVar50.x) goto LAB_02b7a3b4;
			if (*ppSVar29 == null) goto LAB_02b7b19c;
			pWVar6 =  System_Collections_Generic_List<object>.get_Item(*ppSVar29,0,  Method_System_Collections_Generic_List<MapBuildingInfo>_get_Item__);
			pMVar15 = extraout_x1_01;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_TypeInfo);
				pMVar15 = extraout_x1_02;
			}
			UVar50 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(pWVar6,pMVar15);
			if (0.0 <= UVar50.y) goto LAB_02b7a3b4;
			pWVar6 = *ppWVar30;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c((ulong)UVar50 & 0xffffffff);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (!bVar1) goto LAB_02b7a3b4;
			pSVar5 = __this_00.towers;
			pSVar8 =  func_0x02600c80(System_Func<MapBuildingInfo,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar8,__this_00, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass32_0_<V5Checks>b__4__, 0x0);
			bVar1 = System_Linq_Enumerable.All<object>(pSVar5, pSVar8, Method_System_Linq_Enumerable_All<MapBuildingInfo>__);
		}
		else {
		LAB_02b7a3b4:
			bVar1 = false;
		}
		if (*ppSVar29 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(auStack_e8, *ppSVar29,  Method_System_Collections_Generic_List<MapBuildingInfo>_GetEnumerator__);
			SStack_c0._version = (int)fStack_dc;
			SStack_c0._index = (int)fStack_e0;
			SStack_c0._list = CONCAT44(auStack_e8._4_4_,auStack_e8._0_4_);
			SStack_c0._current = CONCAT44(fStack_d4,fStack_d8);
			fVar39 = 99.0;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<MapBuildingInfo>_MoveNext__), bVar2) {
				pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(SStack_c0._current,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
				uVar20 = pSVar4.Length;
				if (0 < (int)uVar20) {
					uVar17 = 0;
					do {
						UnityEngine_Collider.get_bounds(auStack_e8, pSVar4[(int)uVar17]);
						fVar47 = fStack_d4;
						fVar38 = fStack_dc;
						fVar35 = fStack_e0;
						uVar36 = auStack_e8._0_4_;
						lVar9 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
						uVar16 = (uint)*(ulong *)(lVar9 + 0x18);
						fVar37 = (float)uVar36 - fVar38;
						fVar33 = fVar35 - fVar47;
						*(undefined4 *)(lVar9 + 0x24) = 0;
						*(float *)(lVar9 + 0x20) = fVar37;
						*(float *)(lVar9 + 0x28) = fVar33;
						fVar35 = fVar35 + fVar47;
						*(float *)(lVar9 + 0x2c) = fVar37;
						*(undefined4 *)(lVar9 + 0x30) = 0;
						*(float *)(lVar9 + 0x34) = fVar35;
						fVar38 = (float)uVar36 + fVar38;
						*(undefined4 *)(lVar9 + 0x3c) = 0;
						*(float *)(lVar9 + 0x38) = fVar38;
						*(float *)(lVar9 + 0x40) = fVar33;
						*(float *)(lVar9 + 0x44) = fVar38;
						*(undefined4 *)(lVar9 + 0x48) = 0;
						*(float *)(lVar9 + 0x4c) = fVar35;
						if (0 < (int)uVar16) {
							uVar27 = 0;
							uVar21 = *(ulong *)(lVar9 + 0x18) & 0xffffffff;
							pfVar32 = (float *)(lVar9 + 0x28);
							do {
								UVar48.z = *pfVar32;
								UVar48.x = pfVar32[-2];
								UVar48.y = pfVar32[-1];
								fVar35 = Wardraft_Maps_PlayableArea.DistanceToWall(&(*ppWVar25).area,UVar48);
								uVar21 = (ulong)*(uint *)(lVar9 + 0x18);
								uVar27 = uVar27 + 1;
								if (fVar35 <= fVar39) {
									fVar39 = fVar35;
								}
								pfVar32 = pfVar32 + 3;
							} while ((long)uVar27 < (long)(int)*(uint *)(lVar9 + 0x18));
						}
						uVar16 = (uint)pSVar4.Length;
						uVar20 = (ulonglong)uVar16;
						uVar17 = uVar17 + 1;
					} while ((int)uVar17 < (int)uVar16);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<MapBuildingInfo>_Dispose__);
			pSVar5 = *ppSVar29;
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = "K. towers: {0}; tallest = the SW one next to Building_W ({1}); every tower part >= 3 m from the outer wall (closest {2:F2} m)";
			pSVar10 = ", ";
			__this_07 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__32_5;
			if (__this_07 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				__this_07 =  func_0x02600c80(System_Func<MapBuildingInfo,_string>_TypeInfo);
				System_Func<object,_object>.ctor(__this_07,pWVar31, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V5Checks>b__32_5__, 0x0);
				pWVar19 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
				pWVar19.__9__32_5 = __this_07;
				func_0x026009b8(&pWVar19.__9__32_5,__this_07);
			}
			values =  System_Linq_Enumerable.Select<object,_object>(pSVar5, __this_07,  Method_System_Linq_Enumerable_Select<MapBuildingInfo,_string>__);
			pSVar10 = System_String.Join(pSVar10,values);
			fStack_114 = (float)CONCAT31(fStack_114._1_3_,bVar1);
			pIVar7 = func_0x02600b74(bool_TypeInfo,&fStack_114);
			fStack_ec = fVar39;
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_ec);
			pSVar10 = System_String.Format(pSVar13,pSVar10,pIVar7,pIVar11);
			if (this != null) {
				Wardraft_Dev_WinterMapSelfTest.Check(this,(bVar1 & bVar3) != 0 && 3.0 <= fVar39,pSVar10,pIVar11);
				if (*ppWVar25 != null) {
					fVar39 = ((*ppWVar25).area).groundY;
					pMVar15 = extraout_x1_03;
					if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar15 = extraout_x1_04;
					}
					fVar35 = Wardraft_Dev_WinterMapSelfTest.WinterWallTop(root,pMVar15);
					if (*ppSVar29 != null) {
						fVar39 = fVar39 + fVar35;
						System_Collections_Generic_List<object>.GetEnumerator(auStack_e8, *ppSVar29,  Method_System_Collections_Generic_List<MapBuildingInfo>_GetEnumerator__);
						SStack_c0._version = (int)fStack_dc;
						SStack_c0._index = (int)fStack_e0;
						SStack_c0._list = CONCAT44(auStack_e8._4_4_,auStack_e8._0_4_);
						SStack_c0._current = CONCAT44(fStack_d4,fStack_d8);
						uVar14 = 0;
						fVar38 = 0.0;
						fVar35 = 0.0;
						fVar47 = 0.0;
						while( true ) {
							uVar36 = (undefined4)((ulong)uVar14 >> 0x20);
							bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<MapBuildingInfo>_MoveNext__);
							pIVar7 = SStack_c0._current;
							if (!bVar3) break;
							pMVar15 = extraout_x1_05;
							if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar15 = extraout_x1_06;
							}
							UVar50 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(pIVar7,pMVar15);
							if (pIVar7 == null)
							{
								ThrowNullReferenceException((ulong)UVar50 & 0xffffffff,CONCAT44(uVar36,UVar50.y));
							}
							fVar33 = *(float *)((long)pIVar7 + 0x34);
							UVar51 = Wardraft_Dev_WinterMapSelfTest.<V5Checks>g__C_32_2(pIVar7,method_00);
							UVar48 = UnityEngine_Transform.TransformPoint(root,UVar50.x,fVar33 + 1.0,UVar51.y);
							iVar26 = 0;
							do {
								array = func_0x02600adc(float___TypeInfo,5);
								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_ABFBC9E4711D79A84773DCE38397F0703F7F1E8D1E740F2BD025590A5B284956);
								uVar14 = 0;
								func_0x05699b70(((float)iVar26 * 3.1415927 + (float)iVar26 * 3.1415927) * 0.03125, &fStack_11c,&fStack_120);
								fVar37 = fStack_11c;
								fVar33 = fStack_120;
								if (0 < (int)*(ulong *)(array + 0x18)) {
									uVar14 = 0;
									uVar27 = 0;
									uVar21 = *(ulong *)(array + 0x18) & 0xffffffff;
									do {
										fVar40 = *(float *)(array + uVar27 * 4 + 0x20);
										lVar9 = func_0x02600adc(float___TypeInfo,3);
										uVar17 = (uint)*(ulong *)(lVar9 + 0x18);
										*(undefined4 *)(lVar9 + 0x24) = 0x40600000;
										*(undefined4 *)(lVar9 + 0x28) = 0x40eccccd;
										if (0 < (int)uVar17) {
											uVar21 = 0;
											uVar22 = *(ulong *)(lVar9 + 0x18) & 0xffffffff;
											do {
												fVar42 = *(float *)(lVar9 + uVar21 * 4 + 0x20);
												fVar35 = (float)((int)fVar35 + 1);
												fVar41 = fVar33 * fVar40;
												fVar43 = fVar37 * fVar40;
												fVar44 = UVar48.x;
												fVar45 = UVar48.y;
												fVar46 = UVar48.z;
												iVar18 = 0x1af;
												while( true ) {
													if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UVar49 = UnityEngine_Physics.get_gravity();
													pWVar23 = *ppWVar25;
													fVar41 = fVar41 + UVar49.x * 0.013888889;
													fVar42 = fVar42 + UVar49.y * 0.013888889;
													fVar43 = fVar43 + UVar49.z * 0.013888889;
													fVar44 = fVar44 + fVar41 * 0.013888889;
													fVar45 = fVar45 + fVar42 * 0.013888889;
													WStack_110._8_8_ = *(undefined8 *)&(pWVar23.area).center.z;
													WStack_110.center.x = (pWVar23.area).center.x;
													WStack_110.center.y = (pWVar23.area).center.y;
													fVar46 = fVar46 + fVar43 * 0.013888889;
													WStack_110.ceiling = (pWVar23.area).ceiling;
													WStack_110.tolerance = (pWVar23.area).tolerance;
													WStack_110._16_8_ = *(undefined8 *)&(pWVar23.area).size.y;
													fVar34 = fVar45 - (pWVar23.area).groundY;
													if (fVar47 <= fVar34) {
														fVar47 = fVar34;
													}
													UVar49.y = fVar45;
													UVar49.x = fVar44;
													UVar49.z = fVar46;
													uVar14 = 0;
													bVar3 = Wardraft_Maps_BoundaryZoneRule.Resolve(&WStack_110,fVar39,UVar49,&UStack_d0);
													if (bVar3) goto LAB_02b7a9cc;
													p.y = fVar45;
													p.x = fVar44;
													p.z = fVar46;
													fVar34 = Wardraft_Maps_PlayableArea.DistanceToWall(&(*ppWVar25).area,p);
													uVar14 = 0;
													if ((fVar45 < fVar39) && (fVar34 < 0.0)) goto LAB_02b7a9cc;
													pWVar23 = *ppWVar25;
													uVar14 = 0;
													if (fVar34 < -(pWVar23.area).tolerance) break;
													if ((fVar45 < (pWVar23.area).groundY) || (bVar3 = iVar18 == 0, iVar18 = iVar18 + -1, bVar3)) goto LAB_02b7a9cc;
												}
												fVar38 = (float)((int)fVar38 + 1);
		LAB_02b7a9cc:
												uVar22 = (ulong)*(uint *)(lVar9 + 0x18);
												uVar21 = uVar21 + 1;
											} while ((long)uVar21 < (long)(int)*(uint *)(lVar9 + 0x18));
										}
										uVar21 = (ulong)*(uint *)(array + 0x18);
										uVar27 = uVar27 + 1;
									} while ((long)uVar27 < (long)(int)*(uint *)(array + 0x18));
								}
								iVar26 = iVar26 + 1;
							} while (iVar26 != 0x20);
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<MapBuildingInfo>_Dispose__);
						if (fVar38 == 0.0) {
							if (*ppWVar25 == null) goto LAB_02b7b19c;
							bVar3 = fVar47 < ((*ppWVar25).area).ceiling + -1.0;
						}
						else {
							bVar3 = false;
						}
						pSVar4 = func_0x02600adc(object___TypeInfo,4);
						auStack_e8._0_4_ = fVar35;
						pIVar7 = func_0x02600b74(int_TypeInfo,auStack_e8);
						if (pSVar4 != null) {
							if ((pIVar7 != null) && (lVar9 = func_0x02600b70(pIVar7,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) {
		LAB_02b7b1a4:
								uVar14 = func_0x02600cac();
								FUN_02600b5c(uVar14,0);
							}
							if ((int)pSVar4.Length != 0) {
								pSVar4[0] = pIVar7;
								func_0x026009b8(pSVar4.m_Items,pIVar7);
								fStack_ec = fVar38;
								pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_ec);
								if ((pIVar7 != null) && (lVar9 = func_0x02600b70(pIVar7,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02b7b1a4;
								if (1 < (uint)pSVar4.Length) {
									pSVar4[1] = pIVar7;
									func_0x026009b8(pSVar4.m_Items + 1,pIVar7);
									fStack_114 = fVar47;
									pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_114);
									if ((pIVar7 != null) && (lVar9 = func_0x02600b70(pIVar7,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02b7b1a4;
									if (2 < (uint)pSVar4.Length) {
										pSVar4[2] = pIVar7;
										func_0x026009b8(pSVar4.m_Items + 2,pIVar7);
										if (*ppWVar25 == null) goto LAB_02b7b19c;
										fStack_118 = ((*ppWVar25).area).ceiling;
										pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_118);
										if ((pIVar7 != null) && (lVar9 = func_0x02600b70(pIVar7,(((pSVar4.obj).klass)._1).element_class), lVar9 == 0)) goto LAB_02b7b1a4;
										if ((uint)pSVar4.Length < 4) goto LAB_02b7b1a0;
										pSVar4[3] = pIVar7;
										func_0x026009b8(pSVar4.m_Items + 3,pIVar7);
										pSVar10 = System_String.Format("K. no launch over the boundary from any tower roof: {0} jump paths at 72 Hz through the put-back zone, {1} escaped; highest head {2:F1} m < escape ceiling {3:F0} m",pSVar4);
										Wardraft_Dev_WinterMapSelfTest.Check(this,bVar3,pSVar10,pIVar11);
										if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar10 = UnityEngine_Application.get_dataPath();
										if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(System_IO_Path_TypeInfo);
										}
										pSVar10 = System_IO_Path.Combine(pSVar10,"../Docs/maps/winter_shape_scan.txt");
										bVar3 = System_IO_File.Exists(pSVar10);
										if (bVar3) {
											pSVar12 = System_IO_File.ReadAllLines(pSVar10);
											if (pSVar12 == null) goto LAB_02b7b19c;
											if ((int)pSVar12.Length == 0) goto LAB_02b7b1a0;
											ppSVar24 = pSVar12.m_Items;
										}
										else {
											ppSVar24 = &"missing";
										}
										pSVar10 = *ppSVar24;
										if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										__this_01 = System_Text_RegularExpressions_Regex.Match(pSVar10,"\\): (\\d+) problems");
										if (__this_01 != null) {
											bVar3 = System_Text_RegularExpressions_Group.get_Success(__this_01);
											if (bVar3) {
												__this_02 =  (**(code **)(*(long *)__this_01 + 0x188)) (__this_01,*(undefined8 *)(*(long *)__this_01 + 400));
												if ((__this_02 == null) || (__this_03 = System_Text_RegularExpressions_GroupCollection.get_Item(__this_02,1), __this_03 == null)) goto LAB_02b7b19c;
												pSVar13 = System_Text_RegularExpressions_Capture.get_Value(__this_03);
												bVar3 = System_String.op_Equality(pSVar13,"0");
											}
											else {
												bVar3 = false;
											}
											pMVar15 = 0x0;
											pSVar10 = System_String.Concat("K. round props + rocks (edit-mode scan of the last build): '",pSVar10,"'");
											Wardraft_Dev_WinterMapSelfTest.Check(this,bVar3,pSVar10,pMVar15);
											pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
											pSVar8 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
											System_Func<object,_bool>.ctor(pSVar8,__this_00, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass32_0_<V5Checks>b__6__,null);
											fVar39 = (float)System_Linq_Enumerable.Count<object>( pSVar4,pSVar8,  Method_System_Linq_Enumerable_Count<Transform>__);
											pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
											}
											__this_05 = Wardraft_Dev_WinterMapSelfTest_<>c. __9__32_7;
											if (__this_05 == null) {
												if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
												}
												pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
												__this_05 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
												System_Func<object,_bool>.ctor(__this_05,pWVar31, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V5Checks>b__32_7__, 0x0);
												pWVar19 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
												pWVar19.__9__32_7 = __this_05;
												func_0x026009b8(&pWVar19.__9__32_7,__this_05);
											}
											fVar35 = (float)System_Linq_Enumerable.Count<object>( pSVar4,__this_05,  Method_System_Linq_Enumerable_Count<Collider>__);
											auStack_e8._0_4_ = fVar39;
											pIVar7 = func_0x02600b74(int_TypeInfo,auStack_e8);
											fStack_ec = fVar35;
											pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_ec);
											pMVar15 = 0x0;
											pSVar10 = System_String.Format("K. rocks (live): {0} rock objects inside the outer wall, {1} rock colliders",pIVar7,pIVar11);
											Wardraft_Dev_WinterMapSelfTest.Check(this,fVar35 == 0.0 && fVar39 == 0.0,pSVar10,pMVar15);
											pSVar4 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
											if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
											}
											__this_04 = Wardraft_Dev_WinterMapSelfTest_<>c. __9__32_8;
											if (__this_04 == null) {
												if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
												}
												pWVar31 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
												__this_04 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
												pMVar15 = 0x0;
												System_Func<object,_bool>.ctor(__this_04,pWVar31, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<V5Checks>b__32_8__, 0x0);
												pWVar19 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
												pWVar19.__9__32_8 = __this_04;
												func_0x026009b8(&pWVar19.__9__32_8,__this_04);
											}
											fVar39 = (float)System_Linq_Enumerable.Count<object>( pSVar4,__this_04,  Method_System_Linq_Enumerable_Count<Transform>__);
											auStack_e8._0_4_ = fVar39;
											pIVar7 = func_0x02600b74(int_TypeInfo,auStack_e8);
											pSVar10 = System_String.Format("K. free-standing concrete walls: {0} (v4 had 24)",pIVar7);
											Wardraft_Dev_WinterMapSelfTest.Check(this,fVar39 == 1.68156e-44,pSVar10,pMVar15);
											Wardraft_Dev_WinterMapSelfTest.NetworkChecks(this,*ppWVar25,pSVar10);
											return;
										}
										goto LAB_02b7b19c;
									}
								}
							}
		LAB_02b7b1a0:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02b7b19c:
		ThrowNullReferenceException();
	}

	private static Bounds LocalUnion(Collider[] cs)
	{
		uint uVar1;
		byte bVar2;
		ulong uVar3;
		UnityEngine_BoxCollider_o *this;
		ulong uVar4;
		float fVar5;
		float fVar6;
		ulong uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined8 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		undefined1 auVar21 [16];
		System_Nullable_T__o SStack_a8;
		undefined4 uStack_98;
		undefined4 uStack_94;
		undefined4 uStack_90;
		UnityEngine_Bounds_o UStack_88;

		auVar21._8_8_ = method;
		auVar21._0_8_ = cs;
		SStack_a8.hasValue = false;
		SStack_a8._1_3_ = 0;
		SStack_a8._4_4_ = 0;
		SStack_a8.value._0_4_ = 0;
		SStack_a8.value._4_4_ = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		uStack_94 = 0;
		if (cs != null) {
			if (0 < (int)cs.Length) {
				uVar4 = 0;
				uVar3 = cs.Length & 0xffffffff;
				do {
					this = cs[uVar4];
					if (this != null) {
						bVar2 = (UnityEngine_BoxCollider_TypeInfo._2).naturalAligment;
						if ((bVar2 <= (this.klass._2).naturalAligment) && ((this.klass._2).typeHierarchy[(ulong)bVar2 - 1] == UnityEngine_BoxCollider_TypeInfo)) {
							UVar19 = UnityEngine_BoxCollider.get_center(this);
							fVar10 = UVar19.z;
							UVar20 = UnityEngine_BoxCollider.get_size(this);
							fVar16 = UVar20.z * 0.5;
							uVar15._0_4_ = UVar20.x * 0.5;
							uVar15._4_4_ = UVar20.y * 0.5;
							if (SStack_a8.hasValue == false) {
								UStack_88.m_Center._0_8_ = UVar19._0_8_;
								UStack_88.m_Center.z = fVar10;
								UStack_88.m_Extents._0_8_ = uVar15;
								UStack_88.m_Extents.z = fVar16;
							}
							else {
								System_Nullable<Bounds>.get_Value(&UStack_88,&SStack_a8, Method_System_Nullable<Bounds>_get_Value__);
								fVar8 = fVar10 - fVar16;
								fVar11 = UVar19.x - (float)uVar15;
								fVar12 = UVar19.y - uVar15._4_4_;
								fVar17 = UStack_88.m_Center.x - UStack_88.m_Extents.x;
								fVar18 = UStack_88.m_Center.y - UStack_88.m_Extents.y;
								fVar5 = UStack_88.m_Center.x + UStack_88.m_Extents.x;
								fVar6 = UStack_88.m_Center.y + UStack_88.m_Extents.y;
								uVar3 = CONCAT44(fVar6,fVar5);
								uVar7 = CONCAT44(fVar12,fVar11) ^ (CONCAT44(fVar12,fVar11) ^ CONCAT44(fVar18,fVar17)) & CONCAT44(-(uint)(fVar18 < fVar12),-(uint)(fVar17 < fVar11));
								fVar17 = UStack_88.m_Center.z - UStack_88.m_Extents.z;
								if (fVar8 <= UStack_88.m_Center.z - UStack_88.m_Extents.z) {
									fVar17 = fVar8;
								}
								uVar3 = uVar3 ^ (uVar3 ^ CONCAT44(fVar12,fVar11)) & ~CONCAT44(-(uint)(fVar12 < fVar6),-(uint)(fVar11 < fVar5));
								fVar5 = UStack_88.m_Center.z + UStack_88.m_Extents.z;
								if (UStack_88.m_Center.z + UStack_88.m_Extents.z <= fVar8) {
									fVar5 = fVar8;
								}
								fVar11 = (float)uVar7;
								fVar12 = (float)(uVar7 >> 0x20);
								fVar6 = ((float)uVar3 - fVar11) * 0.5;
								fVar8 = ((float)(uVar3 >> 0x20) - fVar12) * 0.5;
								fVar5 = (fVar5 - fVar17) * 0.5;
								fVar11 = fVar11 + fVar6;
								fVar12 = fVar12 + fVar8;
								fVar10 = fVar10 + fVar16;
								fVar13 = UVar19.x + (float)uVar15;
								fVar14 = UVar19.y + uVar15._4_4_;
								fVar18 = fVar11 - fVar6;
								fVar9 = fVar12 - fVar8;
								uVar7 = CONCAT44(fVar9,fVar18);
								fVar6 = fVar6 + fVar11;
								fVar8 = fVar8 + fVar12;
								uVar3 = CONCAT44(fVar8,fVar6);
								fVar16 = (fVar17 + fVar5) - fVar5;
								fVar5 = fVar5 + fVar17 + fVar5;
								uVar7 = uVar7 ^ (uVar7 ^ CONCAT44(fVar14,fVar13)) & ~CONCAT44(-(uint)(fVar9 < fVar14),-(uint)(fVar18 < fVar13));
								uVar3 = uVar3 ^ (uVar3 ^ CONCAT44(fVar14,fVar13)) & ~CONCAT44(-(uint)(fVar14 < fVar8),-(uint)(fVar13 < fVar6));
								if (fVar10 <= fVar16) {
									fVar16 = fVar10;
								}
								fVar17 = (float)uVar7;
								fVar6 = (float)(uVar7 >> 0x20);
								if (fVar5 <= fVar10) {
									fVar5 = fVar10;
								}
								UStack_88.m_Extents.x = ((float)uVar3 - fVar17) * 0.5;
								UStack_88.m_Extents.y = ((float)(uVar3 >> 0x20) - fVar6) * 0.5;
								UStack_88.m_Extents.z = (fVar5 - fVar16) * 0.5;
								UStack_88.m_Center.y = fVar6 + UStack_88.m_Extents.y;
								UStack_88.m_Center.x = fVar17 + UStack_88.m_Extents.x;
								UStack_88.m_Center.z = fVar16 + UStack_88.m_Extents.z;
							}
							System_Nullable<Bounds>.ctor(&SStack_a8,&UStack_88, Method_System_Nullable<Bounds>__ctor__);
						}
					}
					uVar1 = (uint)cs.Length;
					uVar3 = (ulong)uVar1;
					uVar4 = uVar4 + 1;
				} while ((long)uVar4 < (long)(int)uVar1);
			}
			(__return_storage_ptr__.m_Extents).y = (float)uStack_94;
			(__return_storage_ptr__.m_Extents).z = (float)uStack_90;
			*(ulong *)&(__return_storage_ptr__.m_Center).z = CONCAT44(uStack_98,SStack_a8.value._4_4_);
			(__return_storage_ptr__.m_Center).x = (float)SStack_a8._4_4_;
			(__return_storage_ptr__.m_Center).y = (float)SStack_a8.value._0_4_;
			return;
		}
		ThrowNullReferenceException(auVar21._0_8_,auVar21._8_8_);
	}

	private void NetworkChecks(MapDefinition map)
	{
		int iVar1;
		uint uVar2;
		UnityEngine_Vector3_o *pUVar3;
		UnityEngine_Vector3_o *pUVar4;
		undefined1 auVar5 [8];
		undefined1 auVar6 [8];
		undefined4 uVar7;
		bool bVar8;
		bool bVar9;
		uint uVar10;
		int iVar11;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass35_0_o *__this_00;
		UnityEngine_Transform_o *pUVar12;
		System_Object_array *pSVar13;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar14;
		System_Collections_Generic_List_object__o *pSVar15;
		UnityEngine_Collider_array *pUVar16;
		System_Collections_Generic_HashSet_object__o *__this_01;
		UnityEngine_Collider_array *pUVar17;
		long lVar18;
		UnityEngine_Object_o *pUVar19;
		UnityEngine_Collider_o *pUVar20;
		long lVar21;
		Il2CppObject *pIVar22;
		System_String_o *pSVar23;
		undefined8 *puVar24;
		long *plVar25;
		Il2CppObject *pIVar26;
		System_String_array *pSVar27;
		System_Collections_Generic_List_object__o *__this_02;
		UnityEngine_Object_o *x;
		System_Object_array *pSVar28;
		System_Collections_Generic_List_TSource__o *pSVar29;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass35_1_o *__this_03;
		System_Func_object__bool__o *pSVar30;
		System_Collections_Generic_IEnumerable_string__o *values;
		System_Collections_Generic_IEnumerable_TResult__o *source;
		System_String_o *arg1;
		System_IndexOutOfRangeException_o *pSVar31;
		System_String_o *pSVar32;
		undefined8 uVar33;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Il2CppObject *in_x3;
		MethodInfo *pMVar34;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar35;
		ulong uVar36;
		UnityEngine_Vector3_o *pUVar37;
		ulong uVar38;
		UnityEngine_Vector3_StaticFields *pUVar39;
		int *piVar40;
		UnityEngine_Transform_o **ppUVar41;
		UnityEngine_Transform_o **ppUVar42;
		System_Text_StringBuilder_o *pSVar43;
		System_Func_Transform__bool__o *pSVar44;
		System_Func_Collider__bool__o *__this_04;
		uint uVar45;
		int iVar46;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar47;
		ulonglong uVar48;
		UnityEngine_Object_o *y;
		System_Func_CatwalkEnd__string__o *__this_05;
		int iVar49;
		UnityEngine_Component_o *__this_06;
		System_Func_Transform__string__o *__this_07;
		float *pfVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		undefined4 uVar61;
		float fVar62;
		float fVar63;
		float fVar64;
		float fVar65;
		float fVar66;
		undefined4 uVar67;
		undefined4 uVar68;
		UnityEngine_Vector3_o UVar69;
		UnityEngine_Vector3_o UVar70;
		UnityEngine_Vector3_o UVar71;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o p;
		UnityEngine_Quaternion_o rotationB;
		UnityEngine_Quaternion_o UVar72;
		UnityEngine_Vector3_o halfExtents;
		int iStack_278;
		int iStack_274;
		int iStack_270;
		int iStack_26c;
		int iStack_258;
		int iStack_23c;
		float fStack_1f0;
		float fStack_1e4;
		int iStack_1d4;
		int iStack_1b4;
		System_ValueTuple_int__int__o SStack_1b0;
		System_ValueTuple_int__int__o SStack_1a8;
		System_ValueTuple_int__int__o SStack_1a0;
		undefined1 auStack_198 [8];
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		System_Collections_Generic_List_Enumerator_T__o SStack_180;
		float fStack_164;
		UnityEngine_RaycastHit_o UStack_160;
		float fStack_134;
		UnityEngine_RaycastHit_o UStack_130;
		UnityEngine_RaycastHit_o UStack_100;
		UnityEngine_Vector3_o UStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		UStack_d0.z = 0.0;
		fStack_134 = 0.0;
		fStack_164 = 0.0;
		UStack_160.m_UV.y = 0.0;
		UStack_160.m_Collider = 0;
		UStack_160.m_UV.x = 0.0;
		UStack_160.m_Point.z = 0.0;
		UStack_160.m_Normal.x = 0.0;
		UStack_160.m_Point.x = 0.0;
		UStack_160.m_Point.y = 0.0;
		UStack_160.m_FaceID = 0;
		UStack_160.m_Distance = 0.0;
		UStack_160.m_Normal.y = 0.0;
		UStack_160.m_Normal.z = 0.0;
		SStack_180._list = 0x0;
		SStack_180._index = 0;
		SStack_180._version = 0;
		SStack_180._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_0_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_0.ctor(__this_00);
		if ((map != null) && (pUVar12 = UnityEngine_Component.get_transform(map), __this_00 != null)) {
			ppUVar41 = &__this_00.root;
			*ppUVar41 = pUVar12;
			func_0x026009b8(ppUVar41,pUVar12);
			if (*ppUVar41 != null) {
				pUVar12 = UnityEngine_Transform.Find(*ppUVar41,"Catwalks");
				ppUVar42 = &__this_00.net;
				*ppUVar42 = pUVar12;
				func_0x026009b8(ppUVar42,pUVar12);
				if (*ppUVar42 != null) {
					pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar42,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
					}
					pSVar44 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__35_1;
					if (pSVar44 == null) {
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						pWVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
						pSVar44 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
						in_x3 = 0x0;
						System_Func<object,_bool>.ctor(pSVar44,pWVar47, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<NetworkChecks>b__35_1__, 0x0);
						pWVar35 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
						pWVar35.__9__35_1 = pSVar44;
						func_0x026009b8(&pWVar35.__9__35_1,pSVar44);
					}
					pSVar14 = System_Linq_Enumerable.Where<object>(pSVar13, pSVar44, Method_System_Linq_Enumerable_Where<Transform>__);
					pSVar15 =  System_Linq_Enumerable.ToList<object>(pSVar14, Method_System_Linq_Enumerable_ToList<Transform>__);
					pUVar16 =  func_0x02600adc(UnityEngine_Collider___TypeInfo,0x200);
					__this_01 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
					System_Collections_Generic_HashSet<object>.ctor(__this_01, Method_System_Collections_Generic_HashSet<string>__ctor__);
					if (pSVar15 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(auStack_198,pSVar15,  Method_System_Collections_Generic_List<Transform>_GetEnumerator__);
						SStack_c0._version = (int)fStack_18c;
						SStack_c0._index = (int)fStack_190;
						SStack_c0._current = CONCAT44(fStack_184,fStack_188);
						SStack_c0._list = auStack_198;
						iStack_278 = 0;
						iStack_26c = 0;
						iStack_270 = 0;
						iStack_274 = 0;
						while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Transform>_MoveNext__), pIVar26 = SStack_c0._current, bVar8) {
							pUVar17 =  UnityEngine_Component.GetComponents<object>(SStack_c0._current,  Method_UnityEngine_Component_GetComponents<Collider>__);
							pMVar34 = extraout_x1;
							if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar34 = extraout_x1_00;
							}
							Wardraft_Dev_WinterMapSelfTest.LocalUnion(auStack_198,pUVar17,pMVar34);
							fVar55 = fStack_184;
							fVar53 = fStack_188;
							fVar62 = fStack_18c;
							fVar59 = fStack_190;
							uVar61 = auStack_198._0_4_;
							uVar7 = auStack_198._4_4_;
							UVar69 = UnityEngine_Transform.get_lossyScale(pIVar26);
							lVar18 = func_0x02600adc(System_ValueTuple<int,_int>___TypeInfo,4);
							auStack_198._0_4_ = 0;
							auStack_198._4_4_ = 0;
							System_ValueTuple<int,_int>.ctor(auStack_198,0,-1, Method_System_ValueTuple<int,_int>__ctor__);
							((lVar18 + 0x20)).Item1 = auStack_198._0_4_;
							((lVar18 + 0x20)).Item2 = auStack_198._4_4_;
							SStack_1a0.Item1 = 0;
							SStack_1a0.Item2 = 0;
							System_ValueTuple<int,_int>.ctor(&SStack_1a0,0,1, Method_System_ValueTuple<int,_int>__ctor__);
							*(lVar18 + 0x28) = SStack_1a0;
							SStack_1a8.Item1 = 0;
							SStack_1a8.Item2 = 0;
							System_ValueTuple<int,_int>.ctor(&SStack_1a8,2,-1, Method_System_ValueTuple<int,_int>__ctor__);
							*(lVar18 + 0x30) = SStack_1a8;
							SStack_1b0.Item1 = 0;
							SStack_1b0.Item2 = 0;
							in_x3 = Method_System_ValueTuple<int,_int>__ctor__;
							System_ValueTuple<int,_int>.ctor(&SStack_1b0,2,1, Method_System_ValueTuple<int,_int>__ctor__);
							uVar10 = (uint)*(ulong *)(lVar18 + 0x18);
							*(lVar18 + 0x38) = SStack_1b0;
							if (0 < (int)uVar10) {
								fVar58 = (float)uVar61 - fVar62;
								fVar51 = (float)uVar7 - fVar53;
								fVar52 = fVar59 - fVar55;
								fVar53 = (float)uVar7 + fVar53;
								uVar38 = 0;
								uVar36 = *(ulong *)(lVar18 + 0x18) & 0xffffffff;
								fVar62 = (float)uVar61 + fVar62;
								fVar59 = fVar59 + fVar55;
								do {
									lVar21 = lVar18 + uVar38 * 8;
									iVar46 = *(int *)(lVar21 + 0x20);
									iVar11 = *(int *)(lVar21 + 0x24);
									UStack_d0.y = fVar51;
									UStack_d0.x = fVar58;
									fVar55 = UVar69.x;
									fVar54 = fVar58;
									fStack_1e4 = fVar62;
									if (((iVar46 != 2) && (fVar55 = UVar69.y, fVar54 = fVar51, fStack_1e4 = fVar53, iVar46 != 1)) && (fVar55 = UVar69.z, fVar54 = fVar52, fStack_1e4 = fVar59, iVar46 != 0)) {
										UStack_d0.z = fVar52;
										func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
										pSVar31 = func_0x02600c80();
										pSVar32 = func_0x02600a20(&"Invalid Vector3 index!");
										System_IndexOutOfRangeException.ctor(pSVar31,pSVar32);
										uVar33 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
										FUN_02600b5c(pSVar31,uVar33);
									}
									UStack_d0.y = fVar53;
									UStack_d0.x = fVar62;
									UStack_d0.z = fVar59;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar55 = (fStack_1e4 - fVar54) * ABS(fVar55) * 4.0;
									iVar1 = -0x80000000;
									if ((float)(int)fVar55 != INFINITY) {
										iVar1 = (int)fVar55;
									}
									if (iVar1 < 3) {
										iVar1 = 2;
									}
									iVar49 = 0;
									fVar55 = (float)iVar11;
									iStack_1d4 = iStack_274;
									iStack_23c = iStack_26c;
									iStack_258 = iStack_278;
									do {
										fVar60 = (float)iVar49 / (float)iVar1;
										if ((float)iVar49 / (float)iVar1 < 0.0) {
											fVar60 = 0.0;
										}
										fVar57 = UVar69.x;
										if (((iVar46 != 2) && (fVar57 = UVar69.z, iVar46 != 0)) && (fVar57 = UVar69.y, iVar46 != 1)) {
											func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
											pSVar31 = func_0x02600c80();
											pSVar32 = func_0x02600a20(&"Invalid Vector3 index!");
											System_IndexOutOfRangeException.ctor(pSVar31,pSVar32);
											uVar33 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
											FUN_02600b5c(pSVar31,uVar33);
										}
										fVar56 = fVar54 + (fStack_1e4 - fVar54) * fVar60;
										fVar63 = fVar54 + 0.06 / ABS(fVar57);
										fVar60 = fStack_1e4 - 0.06 / ABS(fVar57);
										if (fVar56 <= fVar60) {
											fVar60 = fVar56;
										}
										if (fVar56 < fVar63) {
											fVar60 = fVar63;
										}
										fVar57 = (UnityEngine_Vector3.zeroVector).x;
										fVar56 = (UnityEngine_Vector3.zeroVector).z;
										if (iVar11 < 1) {
											UStack_d0.y = fVar51;
											UStack_d0.x = fVar58;
											UStack_d0.z = fVar52;
											if (iVar46 == 0) goto LAB_02b7bd7c;
											if ((iVar46 != 1) && (fVar57 = fVar60, fVar56 = fVar52, iVar46 != 2)) {
												func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
												pSVar31 = func_0x02600c80();
												pSVar32 = func_0x02600a20(&"Invalid Vector3 index!");
												System_IndexOutOfRangeException.ctor(pSVar31,pSVar32);
												uVar33 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
												FUN_02600b5c(pSVar31,uVar33);
											}
										}
										else {
											UStack_d0.y = fVar53;
											UStack_d0.x = fVar62;
											UStack_d0.z = fVar59;
											if (iVar46 == 0) {
		LAB_02b7bd7c:
												fVar57 = UStack_d0.x;
												fVar56 = fVar60;
											}
											else if ((iVar46 != 1) && (fVar57 = fVar60, fVar56 = fVar59, iVar46 != 2)) {
												func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
												pSVar31 = func_0x02600c80();
												pSVar32 = func_0x02600a20(&"Invalid Vector3 index!");
												System_IndexOutOfRangeException.ctor(pSVar31,pSVar32);
												uVar33 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
												FUN_02600b5c(pSVar31,uVar33);
											}
										}
										UVar70 = UnityEngine_Transform.TransformPoint(pIVar26,fVar57,fVar53,fVar56);
										fVar60 = UVar70.y;
										if (iVar46 == 0) {
											pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
											pUVar37 = &pUVar39.rightVector;
											pUVar3 = &pUVar39.rightVector;
											pUVar4 = &pUVar39.rightVector;
										}
										else {
											pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
											pUVar37 = &pUVar39.forwardVector;
											pUVar3 = &pUVar39.forwardVector;
											pUVar4 = &pUVar39.forwardVector;
										}
										uVar61 = 0;
										UVar71 = UnityEngine_Transform.TransformDirection(pIVar26,pUVar37.x * fVar55, pUVar3.y * fVar55,pUVar4.z * fVar55);
										fVar56 = UVar71.z;
										fVar57 = UVar71.x;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fVar63 = SQRT(fVar56 * fVar56 + fVar57 * fVar57 + 0.0);
										if (fVar63 <= 1e-05) {
											pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
											fVar57 = (pUVar39.zeroVector).x;
											fVar64 = (pUVar39.zeroVector).y;
											fVar56 = (pUVar39.zeroVector).z;
										}
										else {
											fVar57 = fVar57 / fVar63;
											fVar64 = 0.0 / fVar63;
											fVar56 = fVar56 / fVar63;
										}
										iStack_274 = iStack_1d4 + 1;
										pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar66 = (pUVar39.upVector).x;
										fVar65 = (pUVar39.upVector).y;
										fVar63 = (pUVar39.upVector).z;
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UVar71.x = UVar70.x + fVar66 * 1.075;
										UVar71.y = fVar60 + fVar65 * 1.075;
										UVar71.z = UVar70.z + fVar63 * 1.075;
										in_x3 = 0x0;
										uVar10 = UnityEngine_Physics.OverlapSphereNonAlloc(UVar71,0.12,pUVar16,-1,1);
										if (0 < (int)uVar10) {
											uVar45 = 0;
											do {
												pUVar19 = pUVar16[(int)uVar45];
												pSVar32 = UnityEngine_Object.get_name(pUVar19);
												bVar8 = System_String.op_Equality(pSVar32,"TopRail");
												if (bVar8) {
													bVar8 = Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_0.<NetworkChecks>g__InNet_0(__this_00,pUVar16[(int)uVar45]);
													if (bVar8) goto LAB_02b7c3cc;
												}
												uVar45 = uVar45 + 1;
											} while (uVar10 != uVar45);
										}
										pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar63 = (pUVar39.upVector).x;
										fVar65 = (pUVar39.upVector).y;
										fVar66 = (pUVar39.upVector).z;
										if (cRam0000000005e09130 == '\0') {
											func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
											cRam0000000005e09130 = '\x01';
											pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
										}
										UVar71 = pUVar39.downVector;
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										origin.x = UVar70.x + fVar57 * 0.02 + fVar63 * 0.3;
										origin.y = fVar60 + fVar64 * 0.02 + fVar65 * 0.3;
										origin.z = UVar70.z + fVar56 * 0.02 + fVar66 * 0.3;
										in_x3 = 0x0;
										bVar8 = UnityEngine_Physics.Raycast(origin,UVar71,&UStack_100,0.6,-1,1);
										if (bVar8) {
											UVar70 = UnityEngine_RaycastHit.get_point(&UStack_100);
											pUVar20 = UnityEngine_RaycastHit.get_collider(&UStack_100);
											bVar8 = Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_0.<NetworkChecks>g__InNet_0(__this_00,pUVar20);
											fVar60 = UVar70.y - fVar60;
											if (bVar8) {
												if (0.02 < ABS(fVar60)) {
													iStack_23c = iStack_23c + 1;
													pSVar13 = func_0x02600adc(object___TypeInfo,4);
													pUVar12 = UnityEngine_Transform.get_parent(pIVar26);
													pSVar32 = UnityEngine_Object.get_name(pUVar12);
													pSVar13[0] = pSVar32;
													func_0x026009b8(pSVar13.m_Items,pSVar32);
													auStack_198._0_4_ = fVar60 * 100.0;
													pIVar22 = func_0x02600b74(float_TypeInfo,auStack_198);
													pSVar13[1] = pIVar22;
													func_0x026009b8(pSVar13.m_Items + 1,pIVar22);
													pUVar20 = UnityEngine_RaycastHit.get_collider(&UStack_100);
													pUVar12 = UnityEngine_Component.get_transform(pUVar20);
													pUVar12 = UnityEngine_Transform.get_parent(pUVar12);
													pSVar32 = UnityEngine_Object.get_name(pUVar12);
													pSVar13[2] = pSVar32;
													func_0x026009b8(pSVar13.m_Items + 2,pSVar32);
													pUVar19 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
													pSVar32 = UnityEngine_Object.get_name(pUVar19);
													pSVar13[3] = pSVar32;
													func_0x026009b8(pSVar13.m_Items + 3,pSVar32);
													pSVar32 = System_String.Format("{0} step {1:F1} cm to {2}/{3}",pSVar13);
													System_Collections_Generic_HashSet<object>.Add(__this_01,pSVar32,  Method_System_Collections_Generic_HashSet<string>_Add__);
												}
											}
											else if ((0.02 < fVar60) || (fVar60 < -0.17)) {
												iStack_23c = iStack_23c + 1;
												pUVar12 = UnityEngine_Transform.get_parent(pIVar26);
												pSVar32 = UnityEngine_Object.get_name(pUVar12);
												pUVar19 =  UnityEngine_RaycastHit.get_collider(&UStack_100);
												pSVar23 = UnityEngine_Object.get_name(pUVar19);
												auStack_198._0_4_ = fVar60 * 100.0;
												in_x3 = func_0x02600b74(float_TypeInfo,auStack_198);
												pSVar32 = System_String.Format("{0} edge over {1} {2:F1} cm",pSVar32, pSVar23,in_x3);
												System_Collections_Generic_HashSet<object>.Add(__this_01,pSVar32,  Method_System_Collections_Generic_HashSet<string>_Add__);
											}
											else if (fVar60 < -0.02) {
												iStack_258 = iStack_258 + 1;
											}
										}
										else {
											iStack_270 = iStack_270 + 1;
											pUVar12 = UnityEngine_Transform.get_parent(pIVar26);
											pSVar32 = UnityEngine_Object.get_name(pUVar12);
											UVar70 = UnityEngine_Transform.InverseTransformPoint(*ppUVar41,UVar70);
											fStack_190 = UVar70.z;
											auStack_198 = UVar70._0_8_;
											pIVar22 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_198);
											in_x3 = 0x0;
											pSVar32 = System_String.Format("{0} open edge at {1}",pSVar32,pIVar22);
											System_Collections_Generic_HashSet<object>.Add(__this_01,pSVar32,  Method_System_Collections_Generic_HashSet<string>_Add__);
										}
		LAB_02b7c3cc:
										iVar49 = iVar49 + 1;
										iStack_1d4 = iStack_274;
									} while (iVar49 <= iVar1);
									uVar36 = (ulong)*(uint *)(lVar18 + 0x18);
									uVar38 = uVar38 + 1;
									iStack_26c = iStack_23c;
									iStack_278 = iStack_258;
								} while ((long)uVar38 < (long)(int)*(uint *)(lVar18 + 0x18));
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Transform>_Dispose__);
						pSVar14 = System_Linq_Enumerable.Take<object>(__this_01,0xc, Method_System_Linq_Enumerable_Take<string>__);
						if (pSVar14 != null) {
							lVar18 = *(long *)pSVar14;
							uVar38 = (ulong)*(ushort *)(lVar18 + 0x12e);
							if (uVar38 != 0) {
								piVar40 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerable_string__c **)(piVar40 + -2) == System_Collections_Generic_IEnumerable<string>_TypeInfo) {
										puVar24 = (undefined8 *)(lVar18 + (long)*piVar40 * 0x10 + 0x138);
										goto LAB_02b7c588;
									}
									uVar38 = uVar38 - 1;
									piVar40 = piVar40 + 4;
								} while (uVar38 != 0);
							}
							puVar24 = (undefined8 *) func_0x025e35b8(pSVar14, System_Collections_Generic_IEnumerable<string>_TypeInfo,0);
		LAB_02b7c588:
							plVar25 = (long *)(*(code *)*puVar24)(pSVar14,puVar24[1]);
							do {
								lVar18 = *plVar25;
								uVar38 = (ulong)*(ushort *)(lVar18 + 0x12e);
								if (uVar38 != 0) {
									piVar40 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar40 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar24 = (undefined8 *)(lVar18 + (long)*piVar40 * 0x10 + 0x138);
											goto LAB_02b7c5f8;
										}
										uVar38 = uVar38 - 1;
										piVar40 = piVar40 + 4;
									} while (uVar38 != 0);
								}
								puVar24 = (undefined8 *) func_0x025e35b8(plVar25,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b7c5f8:
								uVar38 = (*(code *)*puVar24)(plVar25,puVar24[1]);
								if ((uVar38 & 1) == 0) {
									if (plVar25 == (long *)0x0) goto LAB_02b7c708;
									lVar18 = *plVar25;
									uVar38 = (ulong)*(ushort *)(lVar18 + 0x12e);
									if (uVar38 == 0) goto LAB_02b7c6e0;
									piVar40 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
									goto LAB_02b7c6c8;
								}
								lVar18 = *plVar25;
								uVar38 = (ulong)*(ushort *)(lVar18 + 0x12e);
								if (uVar38 != 0) {
									piVar40 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_string__c **)(piVar40 + -2) == System_Collections_Generic_IEnumerator<string>_TypeInfo) {
											puVar24 = (undefined8 *)(lVar18 + (long)*piVar40 * 0x10 + 0x138);
											goto LAB_02b7c654;
										}
										uVar38 = uVar38 - 1;
										piVar40 = piVar40 + 4;
									} while (uVar38 != 0);
								}
								puVar24 = (undefined8 *) func_0x025e35b8(plVar25, System_Collections_Generic_IEnumerator<string>_TypeInfo,0);
		LAB_02b7c654:
								pSVar32 = (*(code *)*puVar24)(plVar25,puVar24[1]);
								pSVar43 = this.log;
								pSVar32 = System_String.Concat("   ",pSVar32);
								System_Text_StringBuilder.AppendLine(pSVar43,pSVar32);
							} while( true );
						}
					}
				}
			}
		}
		goto LAB_02b7e3c0;
		while( true ) {
			uVar38 = uVar38 - 1;
			piVar40 = piVar40 + 4;
			if (uVar38 == 0) break;
		LAB_02b7c6c8:
			if (*(System_IDisposable_c **)(piVar40 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar18 + (long)*piVar40 * 0x10 + 0x138);
				goto LAB_02b7c6fc;
			}
		}
		LAB_02b7c6e0:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar25,System_IDisposable_TypeInfo,0);
		LAB_02b7c6fc:
		(*(code *)*puVar24)(plVar25,puVar24[1]);
		LAB_02b7c708:
		iVar46 = pSVar15._size;
		pSVar13 = func_0x02600adc(object___TypeInfo,5);
		auStack_198._0_4_ = pSVar15._size;
		pIVar26 = func_0x02600b74(int_TypeInfo,auStack_198);
		if (pSVar13 == null) goto LAB_02b7e3c0;
		if ((pIVar26 != null) && (lVar18 = func_0x02600b70(pIVar26,(((pSVar13.obj).klass)._1).element_class), lVar18 == 0)) {
		LAB_02b7e530:
			uVar33 = func_0x02600cac();
			FUN_02600b5c(uVar33,0);
		}
		if ((int)pSVar13.Length == 0) {
		LAB_02b7e3c4:
			ThrowIndexOutOfRangeException();
		}
		pSVar13[0] = pIVar26;
		func_0x026009b8(pSVar13.m_Items,pIVar26);
		SStack_1a0.Item1 = iStack_274;
		pIVar26 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
		if ((pIVar26 != null) && (lVar18 = func_0x02600b70(pIVar26,(((pSVar13.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
		if ((uint)pSVar13.Length < 2) goto LAB_02b7e3c4;
		pSVar13[1] = pIVar26;
		func_0x026009b8(pSVar13.m_Items + 1,pIVar26);
		SStack_1a8.Item1 = iStack_270;
		pIVar26 = func_0x02600b74(int_TypeInfo,&SStack_1a8);
		if ((pIVar26 != null) && (lVar18 = func_0x02600b70(pIVar26,(((pSVar13.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
		if ((uint)pSVar13.Length < 3) goto LAB_02b7e3c4;
		pSVar13[2] = pIVar26;
		func_0x026009b8(pSVar13.m_Items + 2,pIVar26);
		SStack_1b0.Item1 = iStack_26c;
		pIVar26 = func_0x02600b74(int_TypeInfo,&SStack_1b0);
		if ((pIVar26 != null) && (lVar18 = func_0x02600b70(pIVar26,(((pSVar13.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
		if ((uint)pSVar13.Length < 4) goto LAB_02b7e3c4;
		pSVar13[3] = pIVar26;
		func_0x026009b8(pSVar13.m_Items + 3,pIVar26);
		iStack_1b4 = iStack_278;
		pIVar26 = func_0x02600b74(int_TypeInfo,&iStack_1b4);
		if ((pIVar26 != null) && (lVar18 = func_0x02600b70(pIVar26,(((pSVar13.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
		if ((uint)pSVar13.Length < 5) goto LAB_02b7e3c4;
		pSVar13[4] = pIVar26;
		func_0x026009b8(pSVar13.m_Items + 4,pIVar26);
		pSVar32 = System_String.Format("L. continuous network: {0} walkway pieces, {1} edge samples every 0.25 m: {2} open edges (no railing, nothing flush beyond), {3} steps / gaps > 2 cm between pieces or to a roof ({4} deck ends resting on a roof <= deck thickness above it)",pSVar13);
		if (this == null) goto LAB_02b7e3c0;
		Wardraft_Dev_WinterMapSelfTest.Check(this,(iStack_270 == 0 && iStack_26c == 0) && 10 < iVar46,pSVar32,in_x3);
		if ((*ppUVar42 == null) || (pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar42,true,  Method_UnityEngine_Component_GetComponentsInChildren<CatwalkEnd>__), pSVar13 == null)) goto LAB_02b7e3c0;
		uVar48 = pSVar13.Length;
		iVar46 = (int)uVar48;
		if (iVar46 < 1) {
			iVar11 = 0;
		}
		else {
			uVar10 = 0;
			iVar11 = 0;
			do {
				if ((uint)uVar48 <= uVar10) goto LAB_02b7e3c4;
				__this_06 = pSVar13[(int)uVar10];
				if ((__this_06 == null) || (pUVar12 = UnityEngine_Component.get_transform(__this_06), pUVar12 == null)) goto LAB_02b7e3c0;
				UVar69 = UnityEngine_Transform.get_position(pUVar12);
				fVar59 = UVar69.y;
				pUVar12 = UnityEngine_Component.get_transform(__this_06);
				if (pUVar12 == null) goto LAB_02b7e3c0;
				UVar70 = UnityEngine_Transform.get_forward(pUVar12);
				pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar62 = (pUVar39.upVector).x;
				fVar53 = (pUVar39.upVector).y;
				fVar55 = (pUVar39.upVector).z;
				if (cRam0000000005e09130 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09130 = '\x01';
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				UVar71 = pUVar39.downVector;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				origin_00.x = UVar69.x + UVar70.x * 0.15 + fVar62 * 0.3;
				origin_00.y = fVar59 + UVar70.y * 0.15 + fVar53 * 0.3;
				origin_00.z = UVar69.z + UVar70.z * 0.15 + fVar55 * 0.3;
				bVar8 = UnityEngine_Physics.Raycast(origin_00,UVar71,&UStack_130,0.6,-1,1);
				if (bVar8) {
					pUVar19 =  UnityEngine_RaycastHit.get_collider(&UStack_130);
					if (pUVar19 == null) goto LAB_02b7e3c0;
					pSVar32 = UnityEngine_Object.get_name(pUVar19);
					bVar8 = System_String.op_Inequality(pSVar32,"Ground");
					if ((!bVar8) || (UVar69 = UnityEngine_RaycastHit.get_point(&UStack_130), 0.17 < ABS(UVar69.y - fVar59))) goto LAB_02b7cb50;
				}
				else {
		LAB_02b7cb50:
					pSVar43 = this.log;
					pSVar27 = func_0x02600adc(string___TypeInfo,5);
					if (pSVar27 == null) goto LAB_02b7e3c0;
					if ((int)pSVar27.Length == 0) goto LAB_02b7e3c4;
					pSVar27[0] = "   end ";
					func_0x026009b8();
					pUVar12 = UnityEngine_Component.get_transform(__this_06);
					if ((pUVar12 == null) || (pUVar12 = UnityEngine_Transform.get_parent(pUVar12), pUVar12 == null)) goto LAB_02b7e3c0;
					pSVar32 = UnityEngine_Object.get_name(pUVar12);
					if ((uint)pSVar27.Length < 2) goto LAB_02b7e3c4;
					pSVar27[1] = pSVar32;
					func_0x026009b8(pSVar27.m_Items + 1,pSVar32);
					if ((uint)pSVar27.Length < 3) goto LAB_02b7e3c4;
					pSVar27[2] = ": ";
					func_0x026009b8();
					pUVar19 =  UnityEngine_RaycastHit.get_collider(&UStack_130);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar8 = UnityEngine_Object.op_Inequality(pUVar19,null);
					pSVar32 = "nothing";
					if (bVar8) {
						pUVar19 =  UnityEngine_RaycastHit.get_collider(&UStack_130);
						if (pUVar19 == null) goto LAB_02b7e3c0;
						pSVar32 = UnityEngine_Object.get_name(pUVar19);
						UVar69 = UnityEngine_RaycastHit.get_point(&UStack_130);
						fStack_134 = UVar69.y - fVar59;
						pSVar23 = System_Single.ToString(fStack_134,&fStack_134, "F2");
						pSVar32 = System_String.Concat(pSVar32," ",pSVar23);
					}
					if ((uint)pSVar27.Length < 4) goto LAB_02b7e3c4;
					pSVar27[3] = pSVar32;
					func_0x026009b8(pSVar27.m_Items + 3);
					if ((uint)pSVar27.Length < 5) goto LAB_02b7e3c4;
					pSVar27[4] = " beyond it";
					func_0x026009b8();
					pSVar32 = System_String.Concat(pSVar27);
					if (pSVar43 == null) goto LAB_02b7e3c0;
					iVar11 = iVar11 + 1;
					System_Text_StringBuilder.AppendLine(pSVar43,pSVar32);
				}
				uVar48 = pSVar13.Length;
				uVar10 = uVar10 + 1;
				iVar46 = (int)uVar48;
			} while ((int)uVar10 < iVar46);
		}
		auStack_198._0_4_ = iVar46;
		pIVar26 = func_0x02600b74(int_TypeInfo,auStack_198);
		SStack_1a0.Item1 = iVar11;
		pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
		pMVar34 = 0x0;
		pSVar32 = System_String.Format("L. every bridge end lands on a roof / platform / ramp: {0} ends, {1} dead ends",pIVar26,pIVar22);
		Wardraft_Dev_WinterMapSelfTest.Check(this,iVar11 == 0 && 7 < iVar46,pSVar32,pMVar34);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,Method_System_Collections_Generic_List<string>__ctor__);
		if ((*ppUVar42 == null) || (pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar42,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar13 == null)) goto LAB_02b7e3c0;
		uVar10 = (uint)pSVar13.Length;
		if ((int)uVar10 < 1) {
			iVar11 = 0;
			iVar46 = 0;
		}
		else {
			uVar45 = 0;
			iVar46 = 0;
			iVar11 = 0;
			do {
				if (uVar10 <= uVar45) goto LAB_02b7e3c4;
				pUVar19 = pSVar13[(int)uVar45];
				if (pUVar19 == null) goto LAB_02b7e3c0;
				bVar8 = UnityEngine_Collider.get_isTrigger(pUVar19);
				if (!bVar8) {
					UnityEngine_Collider.get_bounds(auStack_198,pUVar19);
					fVar55 = fStack_184;
					fVar53 = fStack_188;
					fVar62 = fStack_18c;
					fVar59 = fStack_190;
					auVar5 = auStack_198;
					uVar61 = auStack_198._0_4_;
					uVar7 = auStack_198._4_4_;
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar51 = (pUVar39.oneVector).x;
					uVar67 = (pUVar39.oneVector).y;
					uVar68 = (pUVar39.oneVector).z;
					UVar72 = UnityEngine_Quaternion.identityQuaternion;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					auVar6 = auStack_198;
					UVar70.x = fVar62 + fVar51 * 0.01;
					UVar70.y = fVar53 + (float)uVar67 * 0.01;
					UVar69.z = fVar59;
					auStack_198._0_4_ = auVar5._0_4_;
					auStack_198._4_4_ = auVar5._4_4_;
					UVar69.x = (float)auStack_198._0_4_;
					UVar69.y = (float)auStack_198._4_4_;
					UVar70.z = fVar55 + (float)uVar68 * 0.01;
					auStack_198 = auVar6;
					uVar10 = UnityEngine_Physics.OverlapBoxNonAlloc(UVar69,UVar70,pUVar16,UVar72,-1,1);
					if (0 < (int)uVar10) {
						if (pUVar16 == null) goto LAB_02b7e3c0;
						uVar38 = 0;
						fVar62 = ((float)uVar7 - fVar53) + 0.15;
						do {
							if ((uint)pUVar16.Length <= uVar38) goto LAB_02b7e3c4;
							y = pUVar16[uVar38];
							bVar8 = Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_0.<NetworkChecks>g__InNet_0(__this_00,y);
							if (!bVar8) {
								pSVar32 = UnityEngine_Object.get_name(pUVar19);
								bVar8 = System_String.op_Equality(pSVar32,"Post");
								if (bVar8) {
									UVar69 = UnityEngine_Vector3.downVector;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									origin_01.y = fVar62;
									origin_01.x = (float)uVar61;
									origin_01.z = fVar59;
									bVar8 = UnityEngine_Physics.Raycast(origin_01,UVar69,&UStack_160,0.3,-1,1);
									if (bVar8) {
										x =  UnityEngine_RaycastHit.get_collider(&UStack_160);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar8 = UnityEngine_Object.op_Equality(x,y);
										if (bVar8) goto LAB_02b7cfbc;
									}
									if (y == null) goto LAB_02b7e3c0;
									UnityEngine_Collider.get_bounds(auStack_198,y);
									if ((float)auStack_198._4_4_ + fStack_188 <= fVar62) goto LAB_02b7cfbc;
								}
								pUVar12 = UnityEngine_Component.get_transform(pUVar19);
								if (pUVar12 == null) goto LAB_02b7e3c0;
								UVar69 = UnityEngine_Transform.get_position(pUVar12);
								pUVar12 = UnityEngine_Component.get_transform(pUVar19);
								if (((pUVar12 == null) || (UVar72 = UnityEngine_Transform.get_rotation(pUVar12), y == null)) || (pUVar12 = UnityEngine_Component.get_transform(y), pUVar12 == null)) goto LAB_02b7e3c0;
								UVar70 = UnityEngine_Transform.get_position(pUVar12);
								pUVar12 = UnityEngine_Component.get_transform(y);
								if (pUVar12 == null) goto LAB_02b7e3c0;
								rotationB = UnityEngine_Transform.get_rotation(pUVar12);
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar46 = iVar46 + 1;
								bVar8 = UnityEngine_Physics.ComputePenetration(pUVar19,UVar69,UVar72, y,UVar70,rotationB,&UStack_d0,&fStack_164);
								if ((bVar8) && (0.002 < fStack_164)) {
									if (__this_02 == null) goto LAB_02b7e3c0;
									iVar11 = iVar11 + 1;
									if (__this_02._size < 0xc) {
										pSVar28 = func_0x02600adc(object___TypeInfo,5);
										pUVar12 = UnityEngine_Component.get_transform(pUVar19);
										if (((pUVar12 == null) || (pUVar12 = UnityEngine_Transform.get_parent(pUVar12), pUVar12 == null)) || (pSVar32 = UnityEngine_Object.get_name(pUVar12), pSVar28 == null)) goto LAB_02b7e3c0;
										if ((pSVar32 != null) && (lVar18 = func_0x02600b70(pSVar32,(((pSVar28.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
										if ((int)pSVar28.Length == 0) goto LAB_02b7e3c4;
										pSVar28[0] = pSVar32;
										func_0x026009b8(pSVar28.m_Items,pSVar32);
										pSVar32 = UnityEngine_Object.get_name(pUVar19);
										if ((pSVar32 != null) && (lVar18 = func_0x02600b70(pSVar32,(((pSVar28.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
										if ((uint)pSVar28.Length < 2) goto LAB_02b7e3c4;
										pSVar28[1] = pSVar32;
										func_0x026009b8(pSVar28.m_Items + 1,pSVar32);
										pUVar12 = UnityEngine_Component.get_transform(y);
										if (pUVar12 == null) goto LAB_02b7e3c0;
										pUVar12 = UnityEngine_Transform.get_parent(pUVar12);
										pSVar32 = "{0}/{1} into {2}/{3} {4:F1} cm";
										if (pUVar12 == null) {
											pSVar23 = 0x0;
										}
										else {
											if (pUVar12 == null) goto LAB_02b7e3c0;
											pSVar23 = UnityEngine_Object.get_name(pUVar12);
											if ((pSVar23 != null) && (lVar18 = func_0x02600b70(pSVar23,(((pSVar28.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
										}
										if ((uint)pSVar28.Length < 3) goto LAB_02b7e3c4;
										pSVar28[2] = pSVar23;
										func_0x026009b8(pSVar28.m_Items + 2,pSVar23);
										pSVar23 = UnityEngine_Object.get_name(y);
										if ((pSVar23 != null) && (lVar18 = func_0x02600b70(pSVar23,(((pSVar28.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
										if ((uint)pSVar28.Length < 4) goto LAB_02b7e3c4;
										pSVar28[3] = pSVar23;
										func_0x026009b8(pSVar28.m_Items + 3,pSVar23);
										auStack_198._0_4_ = fStack_164 * 100.0;
										pIVar26 = func_0x02600b74(float_TypeInfo,auStack_198);
										if ((pIVar26 != null) && (lVar18 = func_0x02600b70(pIVar26,(((pSVar28.obj).klass)._1).element_class), lVar18 == 0)) goto LAB_02b7e530;
										if ((uint)pSVar28.Length < 5) goto LAB_02b7e3c4;
										pSVar28[4] = pIVar26;
										func_0x026009b8(pSVar28.m_Items + 4,pIVar26);
										pSVar32 = System_String.Format(pSVar32,pSVar28);
										pMVar34 = Method_System_Collections_Generic_List<string>_Add__;
										pSVar28 = __this_02._items;
										__this_02._version = __this_02._version + 1;
										if (pSVar28 == null) goto LAB_02b7e3c0;
										uVar2 = __this_02._size;
										if (uVar2 < (uint)pSVar28.Length) {
											__this_02._size = uVar2 + 1;
											pSVar28[(int)uVar2] = pSVar32;
											func_0x026009b8();
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(__this_02,pSVar32, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar34 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
		LAB_02b7cfbc:
							uVar38 = uVar38 + 1;
						} while (uVar10 != uVar38);
					}
				}
				uVar10 = (uint)pSVar13.Length;
				uVar45 = uVar45 + 1;
			} while ((int)uVar45 < (int)uVar10);
		}
		if (__this_02 == null) goto LAB_02b7e3c0;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_198,__this_02, Method_System_Collections_Generic_List<string>_GetEnumerator__);
		SStack_180._version = (int)fStack_18c;
		SStack_180._index = (int)fStack_190;
		SStack_180._current = CONCAT44(fStack_184,fStack_188);
		SStack_180._list = auStack_198;
		while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), bVar8) {
			pSVar43 = this.log;
			pSVar32 = System_String.Concat("   clip ",SStack_180._current);
			System_Text_StringBuilder.AppendLine(pSVar43,pSVar32);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
		SStack_1a0.Item1 = iVar46;
		pIVar26 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
		SStack_1a8.Item1 = iVar11;
		pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_1a8);
		pMVar34 = 0x0;
		pSVar32 = System_String.Format("L. nothing of the network passes into other geometry: {0} contacts tested, {1} penetrations > 2 mm",pIVar26,pIVar22);
		Wardraft_Dev_WinterMapSelfTest.Check(this,iVar11 == 0,pSVar32,pMVar34);
		System_Collections_Generic_List<object>.GetEnumerator(auStack_198,pSVar15, Method_System_Collections_Generic_List<Transform>_GetEnumerator__);
		SStack_c0._version = (int)fStack_18c;
		SStack_c0._index = (int)fStack_190;
		SStack_c0._current = CONCAT44(fStack_184,fStack_188);
		iVar46 = 0;
		SStack_c0._list = auStack_198;
		LAB_02b7d608:
		bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Transform>_MoveNext__);
		pIVar26 = SStack_c0._current;
		if (bVar8) {
			pUVar17 =  UnityEngine_Component.GetComponents<object>(SStack_c0._current,  Method_UnityEngine_Component_GetComponents<Collider>__);
			pMVar34 = extraout_x1_01;
			if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar34 = extraout_x1_02;
			}
			Wardraft_Dev_WinterMapSelfTest.LocalUnion(auStack_198,pUVar17,pMVar34);
			fVar55 = fStack_184;
			fVar53 = fStack_188;
			fVar62 = fStack_18c;
			fVar59 = fStack_190;
			uVar61 = auStack_198._0_4_;
			uVar7 = auStack_198._4_4_;
			UVar69 = UnityEngine_Transform.get_lossyScale(pIVar26);
			UVar70 = UnityEngine_Transform.TransformPoint(pIVar26,(float)uVar61,(float)uVar7 + fVar53, fVar59);
			UVar71 = UnityEngine_Transform.get_up(pIVar26);
			UVar72 = UnityEngine_Transform.get_rotation(pIVar26);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar59 = fVar62 * UVar69.x + -0.12;
			fVar62 = fVar55 * UVar69.z + -0.12;
			center.x = UVar70.x + UVar71.x * 0.55;
			fStack_1f0 = 0.01;
			center.y = UVar70.y + UVar71.y * 0.55;
			if (fVar59 <= 0.01) {
				fVar59 = fStack_1f0;
			}
			if (fVar62 <= 0.01) {
				fVar62 = fStack_1f0;
			}
			center.z = UVar70.z + UVar71.z * 0.55;
			pMVar34 = 0x0;
			halfExtents.y = 0.45;
			halfExtents.x = fVar59;
			halfExtents.z = fVar62;
			uVar10 = UnityEngine_Physics.OverlapBoxNonAlloc(center,halfExtents,pUVar16,UVar72,-1,1);
			if (0 < (int)uVar10) {
				uVar38 = 0;
				do {
					bVar8 = Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_0.<NetworkChecks>g__InNet_0(__this_00,pUVar16[uVar38]);
					if (!bVar8) {
						iVar46 = iVar46 + 1;
						pSVar43 = this.log;
						pSVar27 = func_0x02600adc(string___TypeInfo,5);
						pSVar27[0] = "   ";
						func_0x026009b8();
						pUVar12 = UnityEngine_Transform.get_parent(pIVar26);
						pSVar32 = UnityEngine_Object.get_name(pUVar12);
						pSVar27[1] = pSVar32;
						func_0x026009b8();
						pSVar27[2] = ": ";
						func_0x026009b8();
						pSVar32 = UnityEngine_Object.get_name(pUVar16[uVar38]);
						pSVar27[3] = pSVar32;
						func_0x026009b8();
						pSVar27[4] = " on the walkway";
						func_0x026009b8();
						pSVar32 = System_String.Concat(pSVar27);
						System_Text_StringBuilder.AppendLine(pSVar43,pSVar32);
						break;
					}
					uVar38 = uVar38 + 1;
				} while (uVar10 != uVar38);
			}
			goto LAB_02b7d608;
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Transform>_Dispose__);
		auStack_198._0_4_ = iVar46;
		pIVar26 = func_0x02600b74(int_TypeInfo,auStack_198);
		pSVar32 = System_String.Format("L. no props on any walkway ({0} blocked)",pIVar26);
		Wardraft_Dev_WinterMapSelfTest.Check(this,iVar46 == 0,pSVar32,pMVar34);
		if (*ppUVar42 == null) goto LAB_02b7e3c0;
		pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar42,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_04 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__35_2;
		if (__this_04 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_04 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
			pMVar34 = 0x0;
			System_Func<object,_bool>.ctor(__this_04,pWVar47, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<NetworkChecks>b__35_2__, 0x0);
			pWVar35 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar35.__9__35_2 = __this_04;
			func_0x026009b8(&pWVar35.__9__35_2,__this_04);
		}
		pSVar14 = System_Linq_Enumerable.Where<object>(pSVar13, __this_04, Method_System_Linq_Enumerable_Where<Collider>__);
		pSVar29 = System_Linq_Enumerable.ToList<object>(pSVar14, Method_System_Linq_Enumerable_ToList<Collider>__);
		System_Collections_Generic_List<object>.GetEnumerator(auStack_198,pSVar15, Method_System_Collections_Generic_List<Transform>_GetEnumerator__);
		SStack_c0._version = (int)fStack_18c;
		SStack_c0._index = (int)fStack_190;
		SStack_c0._current = CONCAT44(fStack_184,fStack_188);
		iVar46 = 0;
		SStack_c0._list = auStack_198;
		while (bVar8 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Transform>_MoveNext__), pIVar26 = SStack_c0._current, bVar8) {
			__this_03 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_1_TypeInfo);
			Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_1.ctor(__this_03);
			pUVar16 =  UnityEngine_Component.GetComponents<object>(pIVar26,  Method_UnityEngine_Component_GetComponents<Collider>__);
			__this_03.dc = pUVar16;
			func_0x026009b8();
			pSVar30 = func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
			pMVar34 = 0x0;
			System_Func<object,_bool>.ctor(pSVar30,__this_03, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_1_<NetworkChecks>b__8__, 0x0);
			iVar11 = System_Linq_Enumerable.Count<object>(pSVar29, pSVar30, Method_System_Linq_Enumerable_Count<Collider>__);
			pUVar12 = UnityEngine_Transform.get_parent(pIVar26);
			pSVar32 = UnityEngine_Object.get_name(pUVar12);
			bVar8 = System_String.StartsWith(pSVar32,"CatwalkRamp_5");
			if (iVar11 < 2 && !bVar8) {
				iVar46 = iVar46 + 1;
				pSVar43 = this.log;
				pUVar12 = UnityEngine_Transform.get_parent(pIVar26);
				pSVar32 = UnityEngine_Object.get_name(pUVar12);
				auStack_198._0_4_ = iVar11;
				pIVar26 = func_0x02600b74(int_TypeInfo,auStack_198);
				pMVar34 = 0x0;
				pSVar32 = System_String.Format("   {0}: {1} posts under it",pSVar32,pIVar26);
				System_Text_StringBuilder.AppendLine(pSVar43,pSVar32);
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<Transform>_Dispose__);
		auStack_198._0_4_ = iVar46;
		pIVar26 = func_0x02600b74(int_TypeInfo,auStack_198);
		pSVar32 = System_String.Format("L. every walkway piece stands on support posts ({0} without)",pIVar26);
		Wardraft_Dev_WinterMapSelfTest.Check(this,iVar46 == 0,pSVar32,pMVar34);
		if (*ppUVar42 == null) goto LAB_02b7e3c0;
		pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(*ppUVar42,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar44 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__35_3;
		if (pSVar44 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar44 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar44,pWVar47, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<NetworkChecks>b__35_3__, 0x0);
			pWVar35 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar35.__9__35_3 = pSVar44;
			func_0x026009b8(&pWVar35.__9__35_3,pSVar44);
		}
		pSVar14 = System_Linq_Enumerable.Where<object>(pSVar13, pSVar44, Method_System_Linq_Enumerable_Where<Transform>__);
		pSVar29 = System_Linq_Enumerable.ToList<object>(pSVar14, Method_System_Linq_Enumerable_ToList<Transform>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar44 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__35_4;
		if (pSVar44 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar44 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar44,pWVar47, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<NetworkChecks>b__35_4__, 0x0);
			pWVar35 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar35.__9__35_4 = pSVar44;
			func_0x026009b8(&pWVar35.__9__35_4,pSVar44);
		}
		bVar8 = System_Linq_Enumerable.All<object>(pSVar29, pSVar44, Method_System_Linq_Enumerable_All<Transform>__);
		if (pSVar29 == null) goto LAB_02b7e3c0;
		iVar46 = *(int *)(pSVar29 + 0x18);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar23 = "L. catwalk ramps: {0}, every part tagged {1} ({2})";
		pSVar32 = ", ";
		__this_07 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__35_5;
		if (__this_07 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_07 =  func_0x02600c80(System_Func<Transform,_string>_TypeInfo);
			System_Func<object,_object>.ctor(__this_07,pWVar47, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<NetworkChecks>b__35_5__, 0x0);
			pWVar35 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar35.__9__35_5 = __this_07;
			func_0x026009b8(&pWVar35.__9__35_5,__this_07);
		}
		values =  System_Linq_Enumerable.Select<object,_object>(pSVar29, __this_07,  Method_System_Linq_Enumerable_Select<Transform,_string>__);
		pSVar32 = System_String.Join(pSVar32,values);
		auStack_198[0] = bVar8;
		pIVar26 = func_0x02600b74(bool_TypeInfo,auStack_198);
		pSVar32 = System_String.Format(pSVar23,pSVar32,"CatwalkRamp",pIVar26);
		Wardraft_Dev_WinterMapSelfTest.Check(this,bVar8 && iVar46 == 3,pSVar32,pIVar26);
		if (*ppUVar42 == null) goto LAB_02b7e3c0;
		pUVar12 = UnityEngine_Transform.Find(*ppUVar42,"Catwalk_5_West");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar12,null);
		if (bVar8) {
			if ((pUVar12 == null) || (pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar12,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar13 == null)) goto LAB_02b7e3c0;
			uVar10 = (uint)pSVar13.Length;
			if ((int)uVar10 < 1) goto LAB_02b7e050;
			uVar45 = 0;
			fVar59 = 99.0;
			do {
				if (uVar10 <= uVar45) goto LAB_02b7e3c4;
				if (pSVar13[(int)uVar45] == null) goto LAB_02b7e3c0;
				UnityEngine_Collider.get_bounds(auStack_198, pSVar13[(int)uVar45]);
				fVar55 = fStack_184;
				fVar53 = fStack_18c;
				fVar62 = fStack_190;
				uVar61 = auStack_198._0_4_;
				lVar18 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
				if (lVar18 == 0) goto LAB_02b7e3c0;
				uVar10 = (uint)*(ulong *)(lVar18 + 0x18);
				if (uVar10 == 0) goto LAB_02b7e3c4;
				fVar52 = (float)uVar61 - fVar53;
				fVar51 = fVar62 - fVar55;
				*(undefined4 *)(lVar18 + 0x24) = 0;
				*(float *)(lVar18 + 0x20) = fVar52;
				*(float *)(lVar18 + 0x28) = fVar51;
				if (uVar10 == 1) goto LAB_02b7e3c4;
				fVar62 = fVar62 + fVar55;
				*(float *)(lVar18 + 0x2c) = fVar52;
				*(undefined4 *)(lVar18 + 0x30) = 0;
				*(float *)(lVar18 + 0x34) = fVar62;
				if (uVar10 < 3) goto LAB_02b7e3c4;
				fVar53 = (float)uVar61 + fVar53;
				*(undefined4 *)(lVar18 + 0x3c) = 0;
				*(float *)(lVar18 + 0x38) = fVar53;
				*(float *)(lVar18 + 0x40) = fVar51;
				if (uVar10 == 3) goto LAB_02b7e3c4;
				*(float *)(lVar18 + 0x44) = fVar53;
				*(undefined4 *)(lVar18 + 0x48) = 0;
				*(float *)(lVar18 + 0x4c) = fVar62;
				if (0 < (int)uVar10) {
					uVar38 = 0;
					uVar36 = *(ulong *)(lVar18 + 0x18) & 0xffffffff;
					pfVar50 = (float *)(lVar18 + 0x28);
					do {
						if (uVar36 <= uVar38) goto LAB_02b7e3c4;
						p.z = *pfVar50;
						p.x = pfVar50[-2];
						p.y = pfVar50[-1];
						fVar62 = Wardraft_Maps_PlayableArea.DistanceToWall(&map.area,p);
						uVar36 = (ulong)*(uint *)(lVar18 + 0x18);
						uVar38 = uVar38 + 1;
						if (fVar62 <= fVar59) {
							fVar59 = fVar62;
						}
						pfVar50 = pfVar50 + 3;
					} while ((long)uVar38 < (long)(int)*(uint *)(lVar18 + 0x18));
				}
				uVar10 = (uint)pSVar13.Length;
				uVar45 = uVar45 + 1;
			} while ((int)uVar45 < (int)uVar10);
		}
		else {
		LAB_02b7e050:
			fVar59 = 99.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar12,null);
		if (bVar8) {
			if (pUVar12 == null) goto LAB_02b7e3c0;
			pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar12,true,  Method_UnityEngine_Component_GetComponentsInChildren<CatwalkEnd>__);
		}
		else {
			pSVar13 = func_0x02600adc(Wardraft_Maps_CatwalkEnd___TypeInfo,0);
		}
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_05 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__35_6;
		if (__this_05 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_05 =  func_0x02600c80(System_Func<CatwalkEnd,_string>_TypeInfo);
			System_Func<object,_object>.ctor(__this_05,pWVar47, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<NetworkChecks>b__35_6__, 0x0);
			pWVar35 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar35.__9__35_6 = __this_05;
			func_0x026009b8(&pWVar35.__9__35_6,__this_05);
		}
		source = System_Linq_Enumerable.Select<object,_object>(pSVar13, __this_05,  Method_System_Linq_Enumerable_Select<CatwalkEnd,_string>__);
		pSVar15 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<string>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar8 = UnityEngine_Object.op_Inequality(pUVar12,null);
		if (bVar8) {
			if (pUVar12 == null) goto LAB_02b7e3c0;
			UVar69 = UnityEngine_Transform.get_position(pUVar12);
			if (*ppUVar41 == null) goto LAB_02b7e3c0;
			UVar70 = UnityEngine_Transform.get_position(*ppUVar41);
			if (0.0 < UVar69.x - UVar70.x) goto LAB_02b7e1e0;
			pSVar13 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar12,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
			pSVar30 = func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar30,__this_00, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass35_0_<NetworkChecks>b__7__, 0x0);
			bVar8 = System_Linq_Enumerable.All<object>(pSVar13, pSVar30, Method_System_Linq_Enumerable_All<Collider>__);
			if (bVar8) {
				if (3.0 <= fVar59) {
					if (pSVar15 == null) goto LAB_02b7e3c0;
					bVar8 = System_Collections_Generic_List<object>.Contains(pSVar15,"Building_W",  Method_System_Collections_Generic_List<string>_Contains__);
					if (!bVar8) goto LAB_02b7e1e0;
					bVar8 = System_Collections_Generic_List<object>.Contains(pSVar15,"Building_S",  Method_System_Collections_Generic_List<string>_Contains__);
				}
				else {
					bVar8 = false;
				}
			}
			else {
				bVar8 = false;
			}
		}
		else {
		LAB_02b7e1e0:
			bVar8 = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Inequality(pUVar12,null);
		pSVar32 = "L. left-side catwalk {0}: lands on {1}, closest to the outer wall {2:F2} m";
		pSVar23 = "MISSING";
		if (bVar9) {
			if (pUVar12 == null) goto LAB_02b7e3c0;
			pSVar23 = UnityEngine_Object.get_name(pUVar12);
		}
		arg1 = System_String.Join(" + ", pSVar15);
		auStack_198._0_4_ = fVar59;
		pIVar26 = func_0x02600b74(float_TypeInfo,auStack_198);
		pSVar32 = System_String.Format(pSVar32,pSVar23,arg1,pIVar26);
		if (this != null) {
			Wardraft_Dev_WinterMapSelfTest.Check(this,bVar8,pSVar32,pIVar26);
			return;
		}
		LAB_02b7e3c0:
		ThrowNullReferenceException();
	}

	public static int ShapeScan(Transform root, PlayableArea area, StringBuilder log, out string summary)
	{
		uint uVar1;
		byte bVar2;
		ushort uVar3;
		ushort uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		bool bVar11;
		System_Object_array *pSVar12;
		UnityEngine_Object_o *pUVar13;
		System_String_o *pSVar14;
		UnityEngine_Mesh_o *pUVar15;
		System_Object_array *pSVar16;
		UnityEngine_Vector3_array *pUVar17;
		UnityEngine_Transform_o *pUVar18;
		System_Collections_IEnumerator_o *pSVar19;
		VirtualInvokeData *pVVar20;
		UnityEngine_Transform_o *pUVar21;
		UnityEngine_Object_o *pUVar22;
		System_String_array *values;
		long *plVar23;
		undefined8 *puVar24;
		UnityEngine_Renderer_o *this;
		Il2CppObject *pIVar25;
		Il2CppObject *arg1;
		long lVar26;
		System_String_o *pSVar27;
		undefined8 uVar28;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar29;
		ulong uVar30;
		System_Collections_IEnumerator_c *pSVar31;
		int *piVar32;
		int iVar33;
		ulong uVar34;
		uint uVar35;
		int iVar36;
		int iVar37;
		UnityEngine_Object_o *pUVar38;
		UnityEngine_BoxCollider_o *__this_00;
		uint uVar39;
		float *pfVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		int iStack_168;
		int iStack_148;
		int iStack_124;
		float fStack_11c;
		int iStack_104;
		int iStack_fc;
		int iStack_f8;
		int iStack_f4;
		int iStack_f0;
		int iStack_ec;
		UnityEngine_Bounds_o UStack_e8;
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Bounds_o UStack_b8;

		if ((root != null) && (pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__), pSVar12 != null)) {
			uVar1 = (uint)pSVar12.Length;
			if (0 < (int)uVar1) {
				iStack_104 = 0;
				fStack_11c = 0.0;
				uVar35 = 0;
				iStack_124 = 0;
		LAB_02b7ef68:
				if (uVar1 <= uVar35) goto LAB_02b7fefc;
				pUVar38 = pSVar12[(int)uVar35];
				if (pUVar38 == null) goto LAB_02b7ff00;
				pUVar13 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar11 = UnityEngine_Object.op_Equality(pUVar13,null);
				if (!bVar11) {
					pUVar13 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
					if ((pUVar13 == null) || (pSVar14 = UnityEngine_Object.get_name(pUVar13), pSVar14 == null)) goto LAB_02b7ff00;
					bVar11 = System_String.StartsWith(pSVar14,"Cylinder");
					if (!bVar11) goto LAB_02b7f288;
					pUVar15 = UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
					if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ColliderAudit_TypeInfo);
					}
					Wardraft_Dev_ColliderAudit.VertexBounds(&UStack_b8,pUVar15);
					fVar8 = UStack_b8.m_Extents.y;
					fVar6 = UStack_b8.m_Center.z;
					fVar5 = UStack_b8.m_Center.y;
					fVar42 = UStack_b8.m_Center.x;
					fVar46 = UStack_b8.m_Extents.x;
					if (UStack_b8.m_Extents.z <= UStack_b8.m_Extents.x) {
						fVar46 = UStack_b8.m_Extents.z;
					}
					pSVar16 = UnityEngine_Component.GetComponents<object>(pUVar38,  Method_UnityEngine_Component_GetComponents<BoxCollider>__);
					if (pSVar16 == null) goto LAB_02b7ff00;
					uVar1 = (uint)pSVar16.Length;
					if (0 < (int)uVar1) {
						uVar39 = 0;
						do {
							if (uVar1 <= uVar39) goto LAB_02b7fefc;
							__this_00 = pSVar16[(int)uVar39];
							if (__this_00 == null) goto LAB_02b7ff00;
							UVar48 = UnityEngine_BoxCollider.get_center(__this_00);
							UVar49 = UnityEngine_BoxCollider.get_size(__this_00);
							pMVar29 = extraout_x1;
							if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar29 = extraout_x1_00;
							}
							UStack_d0.m_Extents.x = UVar49.x * 0.5;
							UStack_d0.m_Extents.y = UVar49.y * 0.5;
							UStack_d0.m_Extents.z = UVar49.z * 0.5;
							UStack_d0.m_Center.x = UVar48.x;
							UStack_d0.m_Center.y = UVar48.y;
							UStack_d0.m_Center.z = UVar48.z;
							pUVar17 = Wardraft_Dev_WinterMapSelfTest.Corners(&UStack_d0,pMVar29);
							if (pUVar17 == null) goto LAB_02b7ff00;
							if (0 < (int)pUVar17.Length) {
								uVar34 = 0;
								uVar30 = pUVar17.Length & 0xffffffff;
								pfVar40 = &pUVar17[0].z;
								do {
									if (uVar30 <= uVar34) goto LAB_02b7fefc;
									fVar44 = ((pfVar40 + -2)).x;
									fVar45 = *pfVar40;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar44 = fVar44 - fVar42;
									if (fVar46 * 0.99 < SQRT(fVar44 * fVar44 + (fVar45 - fVar6) * (fVar45 - fVar6))) {
										pUVar18 = UnityEngine_Component.get_transform(pUVar38);
										if ((pUVar18 == null) || (pUVar18 = UnityEngine_Transform.get_parent(pUVar18), pUVar18 == null)) goto LAB_02b7ff00;
										pSVar14 = UnityEngine_Object.get_name(pUVar18);
										pSVar27 = UnityEngine_Object.get_name(pUVar38);
										pSVar14 = System_String.Concat("   collider corner outside the round part ",pSVar14,"/",pSVar27);
										if (log == null) goto LAB_02b7ff00;
										iStack_104 = iStack_104 + 1;
										System_Text_StringBuilder.AppendLine(log,pSVar14);
										break;
									}
									uVar1 = (uint)pUVar17.Length;
									uVar30 = (ulong)uVar1;
									uVar34 = uVar34 + 1;
									pfVar40 = pfVar40 + 3;
								} while ((long)uVar34 < (long)(int)uVar1);
							}
							uVar1 = (uint)pSVar16.Length;
							uVar39 = uVar39 + 1;
						} while ((int)uVar39 < (int)uVar1);
					}
					pUVar18 = UnityEngine_Component.get_transform(pUVar38);
					if (pUVar18 == null) goto LAB_02b7ff00;
					pUVar18 = UnityEngine_Transform.get_parent(pUVar18);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					fStack_11c = (float)((int)fStack_11c + 1);
					bVar11 = UnityEngine_Object.op_Equality(pUVar18,null);
					if (!bVar11) {
						pUVar18 = UnityEngine_Component.get_transform(pUVar38);
						if ((pUVar18 != null) && (pUVar18 = UnityEngine_Transform.get_parent(pUVar18), pUVar18 != null)) {
							pSVar19 = UnityEngine_Transform.GetEnumerator(pUVar18);
							do {
								do {
									do {
										do {
											do {
												pSVar31 = pSVar19.klass;
												uVar3._0_1_ = (pSVar31._2).rank;
												uVar3._1_1_ = (pSVar31._2).minimumAlignment;
												uVar34 = (ulong)uVar3;
												if (uVar34 != 0) {
													piVar32 = &((pSVar31._1).interfaceOffsets).offset;
													do {
														if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
															pVVar20 = pSVar31.vtable + *piVar32;
															goto LAB_02b7f364;
														}
														uVar34 = uVar34 - 1;
														piVar32 = piVar32 + 4;
													} while (uVar34 != 0);
												}
												pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pSVar19,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b7f364:
												uVar34 = (*pVVar20.methodPtr)(pSVar19,pVVar20.method);
												if ((uVar34 & 1) == 0) {
													plVar23 = (long *)func_0x02600b70(pSVar19,System_IDisposable_TypeInfo);
													if (plVar23 == (long *)0x0) goto LAB_02b7f288;
													lVar26 = *plVar23;
													uVar34 = (ulong)*(ushort *)(lVar26 + 0x12e);
													if (uVar34 == 0) goto LAB_02b7f940;
													piVar32 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
													goto LAB_02b7f928;
												}
												pSVar31 = pSVar19.klass;
												uVar4._0_1_ = (pSVar31._2).rank;
												uVar4._1_1_ = (pSVar31._2).minimumAlignment;
												uVar34 = (ulong)uVar4;
												if (uVar34 != 0) {
													piVar32 = &((pSVar31._1).interfaceOffsets).offset;
													do {
														if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar32 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
															pVVar20 = pSVar31.vtable + (*piVar32 + 1);
															goto LAB_02b7f3cc;
														}
														uVar34 = uVar34 - 1;
														piVar32 = piVar32 + 4;
													} while (uVar34 != 0);
												}
												pVVar20 = (VirtualInvokeData *) func_0x025e35b8(pSVar19,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02b7f3cc:
												pUVar18 =  (*pVVar20.methodPtr)(pSVar19,pVVar20.method);
												bVar2 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
												if (((pUVar18.klass._2).naturalAligment < bVar2) || ((pUVar18.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_Transform_TypeInfo)) {
													ThrowInvalidCastException(pUVar18);
												}
												pUVar13 =  UnityEngine_Component.GetComponent<object>(pUVar18,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
												pUVar21 = UnityEngine_Component.get_transform(pUVar38);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar11 = UnityEngine_Object.op_Equality(pUVar18, pUVar21);
											} while (bVar11);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar11 = UnityEngine_Object.op_Equality(pUVar13,null);
										} while (bVar11);
										pUVar22 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar13);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar11 = UnityEngine_Object.op_Equality(pUVar22,null);
									} while (bVar11);
									pUVar22 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar13);
									pSVar14 = UnityEngine_Object.get_name(pUVar22);
									bVar11 = System_String.op_Inequality(pSVar14,"Cube");
								} while (bVar11);
								pUVar15 = UnityEngine_MeshFilter.get_sharedMesh(pUVar13);
								if ((Wardraft_Dev_ColliderAudit_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_ColliderAudit.VertexBounds(&UStack_b8,pUVar15);
								fVar10 = UStack_b8.m_Extents.z;
								fVar9 = UStack_b8.m_Extents.y;
								fVar7 = UStack_b8.m_Extents.x;
								fVar47 = UStack_b8.m_Center.z;
								fVar45 = UStack_b8.m_Center.y;
								fVar44 = UStack_b8.m_Center.x;
								pUVar21 = UnityEngine_Component.get_transform(pUVar38);
								UVar48 = UnityEngine_Transform.TransformPoint(pUVar18,fVar44,fVar45,fVar47);
								UVar48 = UnityEngine_Transform.InverseTransformPoint(pUVar21,UVar48);
								pUVar21 = UnityEngine_Component.get_transform(pUVar38);
								fVar41 = UVar48.y - fVar5;
								fVar43 = fVar8;
								if (fVar41 <= fVar8) {
									fVar43 = fVar41;
								}
								if (fVar41 < -fVar8) {
									fVar43 = -fVar8;
								}
								UVar48 = UnityEngine_Transform.TransformPoint(pUVar21,fVar42 + 0.0,fVar5 + fVar43,fVar6 + 0.0);
								UVar48 = UnityEngine_Transform.InverseTransformPoint(pUVar18,UVar48);
								if ((fVar7 + 0.0001 < ABS(UVar48.x - fVar44)) || (fVar9 + 0.0001 < ABS(UVar48.y - fVar45))) {
									bVar11 = false;
								}
								else {
									bVar11 = ABS(UVar48.z - fVar47) <= fVar10 + 0.0001;
								}
								pMVar29 = extraout_x1_01;
								if ((Wardraft_Dev_WinterMapSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar29 = extraout_x1_02;
								}
								UStack_e8.m_Center.x = fVar44;
								UStack_e8.m_Center.y = fVar45;
								UStack_e8.m_Center.z = fVar47;
								UStack_e8.m_Extents.x = fVar7;
								UStack_e8.m_Extents.y = fVar9;
								UStack_e8.m_Extents.z = fVar10;
								pUVar17 = Wardraft_Dev_WinterMapSelfTest.Corners(&UStack_e8,pMVar29);
								if ((int)pUVar17.Length < 1) {
									iStack_168 = 0;
									iStack_148 = 0;
								}
								else {
									uVar34 = 0;
									uVar30 = pUVar17.Length & 0xffffffff;
									pfVar40 = &pUVar17[0].z;
									iStack_148 = 0;
									iStack_168 = 0;
									do {
										fVar44 = ((pfVar40 + -2)).x;
										fVar45 = pfVar40[-1];
										fVar47 = *pfVar40;
										pUVar21 = UnityEngine_Component.get_transform(pUVar38);
										UVar48 = UnityEngine_Transform.TransformPoint(pUVar18,fVar44,fVar45,fVar47);
										UVar48 = UnityEngine_Transform.InverseTransformPoint(pUVar21,UVar48);
										if (ABS(UVar48.y - fVar5) <= fVar8 + -0.001) {
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											fVar45 = UVar48.x - fVar42;
											fVar44 = UVar48.z - fVar6;
											fVar47 = SQRT(fVar45 * fVar45 + fVar44 * fVar44);
											if (fVar46 <= fVar47) {
												if (fVar46 * 1.02 < fVar47) {
													iStack_168 = iStack_168 + (uint)(ABS(fVar45) <= fVar46 * 1.06 && ABS(fVar44) <= fVar46 * 1.06);
												}
											}
											else {
												iStack_148 = iStack_148 + 1;
											}
										}
										uVar34 = uVar34 + 1;
										pfVar40 = pfVar40 + 3;
										uVar1 = (uint)pUVar17.Length;
										uVar30 = (ulong)uVar1;
									} while ((long)uVar34 < (long)(int)uVar1);
								}
								if ((iStack_148 == 8) || (bVar11 && 0 < iStack_168)) {
									iStack_124 = iStack_124 + 1;
									values = func_0x02600adc(string___TypeInfo,6);
									values[0] = "   stray box ";
									func_0x026009b8();
									pSVar14 = UnityEngine_Object.get_name(pUVar18);
									values[1] = pSVar14;
									func_0x026009b8();
									values[2] = " in / through round ";
									func_0x026009b8();
									pUVar18 = UnityEngine_Component.get_transform(pUVar38);
									pUVar18 = UnityEngine_Transform.get_parent(pUVar18);
									pSVar14 = UnityEngine_Object.get_name(pUVar18);
									values[3] = pSVar14;
									func_0x026009b8();
									values[4] = "/";
									func_0x026009b8();
									pSVar14 = UnityEngine_Object.get_name(pUVar38);
									values[5] = pSVar14;
									func_0x026009b8();
									pSVar14 = System_String.Concat(values);
									System_Text_StringBuilder.AppendLine(log,pSVar14);
								}
							} while( true );
						}
						goto LAB_02b7ff00;
					}
				}
				goto LAB_02b7f288;
			}
			fStack_11c = 0.0;
			iStack_104 = 0;
			iStack_124 = 0;
		LAB_02b7fb2c:
			pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__);
			if (pSVar12 != null) {
				uVar1 = (uint)pSVar12.Length;
				if ((int)uVar1 < 1) {
					iVar33 = 0;
					iVar37 = 0;
					iVar36 = 0;
				}
				else {
					uVar35 = 0;
					iVar36 = 0;
					iVar37 = 0;
					iVar33 = 0;
					do {
						if (uVar1 <= uVar35) goto LAB_02b7fefc;
						pUVar38 = pSVar12[(int)uVar35];
						if (pUVar38 == null) goto LAB_02b7ff00;
						pUVar13 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar11 = UnityEngine_Object.op_Equality(pUVar13,null);
						if (!bVar11) {
							pUVar13 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar38);
							if (pUVar13 == null) goto LAB_02b7ff00;
							pSVar14 = UnityEngine_Object.get_name(pUVar13);
							bVar11 = System_String.op_Inequality(pSVar14,"Rock");
							if (!bVar11) {
								this =  UnityEngine_Component.GetComponent<object>(pUVar38,  Method_UnityEngine_Component_GetComponent<Renderer>__);
								if (this == null) goto LAB_02b7ff00;
								UnityEngine_Renderer.get_bounds(&UStack_b8,this);
								UVar48.y = UStack_b8.m_Center.y;
								UVar48.x = UStack_b8.m_Center.x;
								UVar48.z = UStack_b8.m_Center.z;
								fVar42 = Wardraft_Maps_PlayableArea.DistanceToWall(area,UVar48);
								if (-1.0 <= fVar42) {
									pSVar14 = UnityEngine_Object.get_name(pUVar38);
									pSVar14 = System_String.Concat("   rock inside: ",pSVar14);
									if (log == null) goto LAB_02b7ff00;
									iVar33 = iVar33 + 1;
									System_Text_StringBuilder.AppendLine(log,pSVar14);
								}
								else {
									iVar37 = iVar37 + 1;
								}
								pUVar38 =  UnityEngine_Component.GetComponent<object>(pUVar38,  Method_UnityEngine_Component_GetComponent<Collider>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar11 = UnityEngine_Object.op_Inequality(pUVar38,null);
								iVar36 = iVar36 + (uint)bVar11;
							}
						}
						uVar1 = (uint)pSVar12.Length;
						uVar35 = uVar35 + 1;
					} while ((int)uVar35 < (int)uVar1);
				}
				UStack_b8.m_Center.x = fStack_11c;
				pIVar25 = func_0x02600b74(int_TypeInfo,&UStack_b8);
				iStack_ec = iStack_104;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_ec);
				pSVar14 = System_String.Format("{0} round parts (barrels, tanks, pipes, wheels, knobs...): {1} with a collider corner outside the round surface, ",pIVar25,arg1);
				pSVar12 = func_0x02600adc(object___TypeInfo,4);
				iStack_f0 = iStack_124;
				pIVar25 = func_0x02600b74(int_TypeInfo,&iStack_f0);
				if (pSVar12 != null) {
					if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar12.obj).klass)._1).element_class), lVar26 == 0)) {
		LAB_02b7ff04:
						uVar28 = func_0x02600cac();
						FUN_02600b5c(uVar28,0);
					}
					if ((int)pSVar12.Length != 0) {
						pSVar12[0] = pIVar25;
						func_0x026009b8(pSVar12.m_Items,pIVar25);
						iStack_f4 = iVar33;
						pIVar25 = func_0x02600b74(int_TypeInfo,&iStack_f4);
						if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar12.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b7ff04;
						if (1 < (uint)pSVar12.Length) {
							pSVar12[1] = pIVar25;
							func_0x026009b8(pSVar12.m_Items + 1,pIVar25);
							iStack_f8 = iVar37;
							pIVar25 = func_0x02600b74(int_TypeInfo,&iStack_f8);
							if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar12.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b7ff04;
							if (2 < (uint)pSVar12.Length) {
								pSVar12[2] = pIVar25;
								func_0x026009b8(pSVar12.m_Items + 2,pIVar25);
								iStack_fc = iVar36;
								pIVar25 = func_0x02600b74(int_TypeInfo,&iStack_fc);
								if ((pIVar25 != null) && (lVar26 = func_0x02600b70(pIVar25,(((pSVar12.obj).klass)._1).element_class), lVar26 == 0)) goto LAB_02b7ff04;
								if (3 < (uint)pSVar12.Length) {
									pSVar12[3] = pIVar25;
									iStack_104 = iStack_104 + iStack_124;
									if ((int)fStack_11c < 0x33) {
										iStack_104 = iStack_104 + 1;
									}
									func_0x026009b8(pSVar12.m_Items + 3,pIVar25);
									pSVar27 = System_String.Format("{0} with a stray box inside / through them; rocks: {1} inside the outer wall, {2} outside (scenery), {3} with a collider",pSVar12);
									pSVar14 = System_String.Concat(pSVar14,pSVar27);
									*summary = pSVar14;
									func_0x026009b8();
									return iStack_104 + iVar36 + iVar33;
								}
							}
						}
					}
		LAB_02b7fefc:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_02b7ff00:
		ThrowNullReferenceException();
		while( true ) {
			uVar34 = uVar34 - 1;
			piVar32 = piVar32 + 4;
			if (uVar34 == 0) break;
		LAB_02b7f928:
			if (*(System_IDisposable_c **)(piVar32 + -2) == System_IDisposable_TypeInfo) {
				puVar24 = (undefined8 *)(lVar26 + (long)*piVar32 * 0x10 + 0x138);
				goto LAB_02b7f95c;
			}
		}
		LAB_02b7f940:
		puVar24 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_02b7f95c:
		(*(code *)*puVar24)(plVar23,puVar24[1]);
		LAB_02b7f288:
		uVar35 = uVar35 + 1;
		uVar1 = (uint)pSVar12.Length;
		if ((int)uVar1 <= (int)uVar35) goto LAB_02b7fb2c;
		goto LAB_02b7ef68;
	}

	private static float WinterWallTop(Transform root)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		if (root != null) {
			x =  UnityEngine_Component.GetComponentInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentInChildren<BoundaryBarrierZone>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			fVar2 = 4.0;
			if (bVar1) {
				if (x == null) goto LAB_02b6eb1c;
				fVar2 = *(float *)&x[1].m_CachedPtr;
				UVar3 = UnityEngine_Transform.get_position(root);
				fVar2 = fVar2 - UVar3.y;
			}
			return fVar2;
		}
		LAB_02b6eb1c:
		ThrowNullReferenceException();
	}

	private static Vector3[] Corners(Bounds b)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Vector3_array *pUVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;

		pUVar3 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,8);
		if (pUVar3 != null) {
			iVar4 = 0;
			iVar5 = 0;
			do {
				iVar6 = 0;
				do {
					iVar7 = 0;
					do {
						uVar1 = iVar4 + iVar7;
						uVar8._0_4_ = (b.m_Extents).x;
						uVar8._4_4_ = (b.m_Extents).y;
						fVar9 = (b.m_Extents).z;
						uVar11 = (b.m_Center).x;
						uVar12 = (b.m_Center).y;
						uVar8 = uVar8 ^ (uVar8 ^ CONCAT44(-(float)uVar8._4_4_,-(float)(undefined4)uVar8)) & CONCAT44((int)((uint)(iVar6 == 0) << 0x1f) >> 0x1f, (int)((uint)(iVar5 == 0) << 0x1f) >> 0x1f);
						fVar13 = (b.m_Center).z;
						bVar2 = iVar7 != 0;
						iVar7 = iVar7 + 1;
						fVar10 = -fVar9;
						if (bVar2) {
							fVar10 = fVar9;
						}
						pUVar3[(int)uVar1].x = (float)uVar11 + (float)uVar8;
						pUVar3[(int)uVar1].y = (float)uVar12 + (float)(uVar8 >> 0x20);
						pUVar3[(int)uVar1].z = fVar13 + fVar10;
					} while (iVar7 != 2);
					iVar6 = iVar6 + 1;
					iVar4 = iVar4 + 2;
				} while (iVar6 != 2);
				iVar5 = iVar5 + 1;
			} while (iVar5 != 2);
			return pUVar3;
		}
		ThrowNullReferenceException();
	}

	private void PlaytestFixChecks(MapDefinition map)
	{
		uint uVar1;
		byte bVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		UnityEngine_Transform_o *__this_00;
		System_Object_array *pSVar10;
		UnityEngine_Transform_o *pUVar11;
		System_Object_array *pSVar12;
		System_Collections_Generic_IEnumerable_TResult__o *pSVar13;
		System_Collections_Generic_IEnumerable_TSource__o *pSVar14;
		System_Collections_Generic_List_TSource__o *pSVar15;
		Il2CppObject *pIVar16;
		long lVar17;
		System_String_o *pSVar18;
		System_Collections_Generic_IEnumerable_string__o *pSVar19;
		UnityEngine_Object_o *pUVar20;
		System_Collections_Generic_List_T__o *__this_01;
		UnityEngine_RaycastHit_array *pUVar21;
		UnityEngine_Object_o *__this_02;
		UnityEngine_Material_o *__this_03;
		undefined8 *puVar22;
		long *plVar23;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass39_0_o *__this_04;
		UnityEngine_BoxCollider_o *pUVar24;
		UnityEngine_Collider_array *pUVar25;
		System_Func_object__bool__o *__this_05;
		System_Collections_Generic_List_object__o *pSVar26;
		System_String_array *pSVar27;
		UnityEngine_Transform_o *__this_06;
		System_String_o *__this_07;
		System_String_o *pSVar28;
		System_Collections_Generic_List_TSource__o *second;
		System_Collections_Generic_List_TSource__o *source;
		UnityEngine_Component_o *__this_08;
		System_Collections_IEnumerator_o *pSVar29;
		VirtualInvokeData *pVVar30;
		Il2CppObject *arg1;
		undefined8 uVar31;
		MethodInfo *in_x3;
		MethodInfo *pMVar32;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar33;
		UnityEngine_Vector3_StaticFields *pUVar34;
		ulong uVar35;
		System_Collections_IEnumerator_c *pSVar36;
		int iVar37;
		int *piVar38;
		uint uVar39;
		ulong uVar40;
		int iVar41;
		System_Func_Light__bool__o *__this_09;
		System_Func_Renderer__bool__o *__this_10;
		System_Func_Material__string__o *__this_11;
		UnityEngine_Object_o *x;
		UnityEngine_RaycastHit_o *pUVar42;
		System_Func_MapBuildingInfo__string__o *__this_12;
		System_Func_MeshRenderer__bool__o *__this_13;
		System_Func_Transform__bool__o *pSVar43;
		System_Func_Renderer__Material__o *pSVar44;
		System_Func_MapRoom__string__o *__this_14;
		Wardraft_Dev_WinterMapSelfTest___c_o *pWVar45;
		System_Func_Material__bool__o *pSVar46;
		System_Func_string__bool__o *pSVar47;
		UnityEngine_BoxCollider_o **ppUVar48;
		Wardraft_Dev_WinterMapSelfTest_o *__this_15;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		UnityEngine_Vector3_o UVar63;
		UnityEngine_Vector3_o UVar64;
		UnityEngine_Vector3_o UVar65;
		UnityEngine_Quaternion_o orientation;
		UnityEngine_Vector3_o halfExtents;
		uint uStack_1e4;
		System_String_o *pSStack_198;
		int iStack_184;
		int iStack_180;
		uint uStack_17c;
		undefined1 auStack_178 [8];
		float fStack_170;
		int iStack_16c;
		UnityEngine_Object_o *pUStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		undefined8 uStack_140;
		undefined1 auStack_134 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		UnityEngine_RaycastHit_o UStack_110;
		undefined1 auStack_e0 [16];
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;

		SStack_130._list = 0x0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		auStack_e0._8_4_ = 0;
		auStack_e0._12_4_ = 0;
		auStack_e0._0_8_ = 0x0;
		uStack_c8 = 0;
		uStack_d0 = 0x0;
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		SStack_130._current = 0x0;
		if ((map == null) || (__this_00 = UnityEngine_Component.get_transform(map), __this_00 == null)) goto LAB_02b83154;
		pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__);
		pUVar11 = UnityEngine_Transform.Find(__this_00,"SnowFx");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar11,null);
		if (bVar5) {
		LAB_02b80820:
			pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pSVar43 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_1;
			if (pSVar43 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar43 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(pSVar43,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_1__, 0x0);
				pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
				pWVar33.__9__39_1 = pSVar43;
				func_0x026009b8(&pWVar33.__9__39_1,pSVar43);
			}
			bVar5 = System_Linq_Enumerable.Any<object>(pSVar12, pSVar43, Method_System_Linq_Enumerable_Any<Transform>__);
			bVar2 = ~bVar5 & 1;
		}
		else {
			if (pUVar11 == null) goto LAB_02b83154;
			pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar11,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshRenderer>__);
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			__this_13 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_0;
			if (__this_13 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
				}
				pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				__this_13 =  func_0x02600c80(System_Func<MeshRenderer,_bool>_TypeInfo);
				in_x3 = 0x0;
				System_Func<object,_bool>.ctor(__this_13,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_0__, 0x0);
				pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
				pWVar33.__9__39_0 = __this_13;
				func_0x026009b8(&pWVar33.__9__39_0,__this_13);
			}
			bVar5 = System_Linq_Enumerable.All<object>(pSVar12, __this_13, Method_System_Linq_Enumerable_All<MeshRenderer>__);
			if (bVar5) goto LAB_02b80820;
			bVar2 = 0;
		}
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_10 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_2;
		if (__this_10 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_10 =  func_0x02600c80(System_Func<Renderer,_bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_bool>.ctor(__this_10,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_2__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_2 = __this_10;
			func_0x026009b8(&pWVar33.__9__39_2,__this_10);
		}
		bVar5 = System_Linq_Enumerable.Any<object>(pSVar10, __this_10, Method_System_Linq_Enumerable_Any<Renderer>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar44 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_3;
		if (pSVar44 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar44 =  func_0x02600c80(System_Func<Renderer,_Material>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_object>.ctor(pSVar44,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_3__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_3 = pSVar44;
			func_0x026009b8(&pWVar33.__9__39_3,pSVar44);
		}
		pSVar13 = System_Linq_Enumerable.Select<object,_object>(pSVar10, pSVar44,  Method_System_Linq_Enumerable_Select<Renderer,_Material>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar46 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_4;
		if (pSVar46 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar46 = func_0x02600c80(System_Func<Material,_bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_bool>.ctor(pSVar46,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_4__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_4 = pSVar46;
			func_0x026009b8(&pWVar33.__9__39_4,pSVar46);
		}
		pSVar14 = System_Linq_Enumerable.Where<object>(pSVar13, pSVar46, Method_System_Linq_Enumerable_Where<Material>__);
		pSVar14 = System_Linq_Enumerable.Distinct<object>(pSVar14, Method_System_Linq_Enumerable_Distinct<Material>__);
		pSVar15 = System_Linq_Enumerable.ToList<object>(pSVar14, Method_System_Linq_Enumerable_ToList<Material>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar46 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_5;
		if (pSVar46 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar46 = func_0x02600c80(System_Func<Material,_bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_bool>.ctor(pSVar46,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_5__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_5 = pSVar46;
			func_0x026009b8(&pWVar33.__9__39_5,pSVar46);
		}
		bVar6 = System_Linq_Enumerable.All<object>(pSVar15, pSVar46, Method_System_Linq_Enumerable_All<Material>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar46 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_6;
		if (pSVar46 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar46 = func_0x02600c80(System_Func<Material,_bool>_TypeInfo);
			in_x3 = 0x0;
			System_Func<object,_bool>.ctor(pSVar46,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_6__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_6 = pSVar46;
			func_0x026009b8(&pWVar33.__9__39_6,pSVar46);
		}
		bVar7 = System_Linq_Enumerable.Any<object>(pSVar15, pSVar46, Method_System_Linq_Enumerable_Any<Material>__);
		pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<WinterSnowfall>__);
		if (pSVar12 == null) goto LAB_02b83154;
		iVar9 = (int)pSVar12.Length;
		pSVar12 = func_0x02600adc(object___TypeInfo,5);
		auStack_178[0] = bVar2;
		pIVar16 = func_0x02600b74(bool_TypeInfo,auStack_178);
		if (pSVar12 == null) goto LAB_02b83154;
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar12.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((int)pSVar12.Length == 0) goto LAB_02b83158;
		pSVar12[0] = pIVar16;
		func_0x026009b8(pSVar12.m_Items,pIVar16);
		uStack_17c = CONCAT31(uStack_17c._1_3_,~bVar5) & 0xffffff01;
		pIVar16 = func_0x02600b74(bool_TypeInfo,&uStack_17c);
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar12.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar12.Length < 2) goto LAB_02b83158;
		pSVar12[1] = pIVar16;
		func_0x026009b8(pSVar12.m_Items + 1,pIVar16);
		iStack_180 = CONCAT31(iStack_180._1_3_,bVar6);
		pIVar16 = func_0x02600b74(bool_TypeInfo,&iStack_180);
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar12.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar12.Length < 3) goto LAB_02b83158;
		pSVar12[2] = pIVar16;
		func_0x026009b8(pSVar12.m_Items + 2,pIVar16);
		iStack_184 = CONCAT31(iStack_184._1_3_,bVar7);
		pIVar16 = func_0x02600b74(bool_TypeInfo,&iStack_184);
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar12.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar12.Length < 4) goto LAB_02b83158;
		pSVar12[3] = pIVar16;
		func_0x026009b8(pSVar12.m_Items + 3,pIVar16);
		auStack_134[0] = 1 < iVar9;
		pIVar16 = func_0x02600b74(bool_TypeInfo,auStack_134);
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar12.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar12.Length < 5) goto LAB_02b83158;
		pSVar12[4] = pIVar16;
		func_0x026009b8(pSVar12.m_Items + 4,pIVar16);
		pSVar18 = System_String.Format("M1. snow buildup removed (no SnowFx / caps / lips / drifts {0}, no Mat_SnowPile {1}, no frost streak property {2}); up-facing snow tint {3} + falling snow {4} kept",pSVar12);
		Wardraft_Dev_WinterMapSelfTest.Check(this,(bool)(bVar2 & ~bVar5 & 1U & bVar6 & bVar7 & 1 < iVar9),pSVar18,in_x3);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar44 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_7;
		if (pSVar44 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar44 =  func_0x02600c80(System_Func<Renderer,_Material>_TypeInfo);
			System_Func<object,_object>.ctor(pSVar44,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_7__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_7 = pSVar44;
			func_0x026009b8(&pWVar33.__9__39_7,pSVar44);
		}
		pSVar13 = System_Linq_Enumerable.Select<object,_object>(pSVar10, pSVar44,  Method_System_Linq_Enumerable_Select<Renderer,_Material>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar46 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_8;
		if (pSVar46 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar46 = func_0x02600c80(System_Func<Material,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar46,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_8__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_8 = pSVar46;
			func_0x026009b8(&pWVar33.__9__39_8,pSVar46);
		}
		pSVar14 = System_Linq_Enumerable.Where<object>(pSVar13, pSVar46, Method_System_Linq_Enumerable_Where<Material>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_11 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_9;
		if (__this_11 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_11 =  func_0x02600c80(System_Func<Material,_string>_TypeInfo);
			System_Func<object,_object>.ctor(__this_11,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_9__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_9 = __this_11;
			func_0x026009b8(&pWVar33.__9__39_9,__this_11);
		}
		pSVar13 = System_Linq_Enumerable.Select<object,_object>(pSVar14,__this_11,  Method_System_Linq_Enumerable_Select<Material,_string>__);
		pSVar14 = System_Linq_Enumerable.Distinct<object>(pSVar13, Method_System_Linq_Enumerable_Distinct<string>__);
		pSVar19 =  System_Linq_Enumerable.ToList<object>(pSVar14,Method_System_Linq_Enumerable_ToList<string>__);
		if (pSVar19 == null) goto LAB_02b83154;
		if (*(int *)&pSVar19[1].klass < 3) {
			bVar5 = false;
		}
		else {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_10;
			if (pSVar47 == null) {
				if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
				pSVar47 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar47,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_10__, 0x0);
				pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
				pWVar33.__9__39_10 = pSVar47;
				func_0x026009b8(&pWVar33.__9__39_10,pSVar47);
			}
			bVar5 = System_Linq_Enumerable.All<object>(pSVar19, pSVar47, Method_System_Linq_Enumerable_All<string>__);
		}
		pSVar18 = System_String.Join(", ",pSVar19);
		pMVar32 = 0x0;
		pSVar18 = System_String.Concat("M2. map shaders (",pSVar18,") = the radial-fog ones (RadialFog.cginc)");
		if (this == null) goto LAB_02b83154;
		Wardraft_Dev_WinterMapSelfTest.Check(this,bVar5,pSVar18,pMVar32);
		pUVar20 =  UnityEngine_Component.GetComponentInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentInChildren<GlowSprites>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
		x = 0x0;
		if (bVar5) {
			if (pUVar20 == null) goto LAB_02b83154;
			x =  UnityEngine_Component.GetComponent<object>(pUVar20,  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__);
		}
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<ParticleSystemVertexStream>_TypeInfo);
		System_Collections_Generic_List<Int32Enum>.ctor(__this_01,  Method_System_Collections_Generic_List<ParticleSystemVertexStream>__ctor__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar5) {
			if (x == null) goto LAB_02b83154;
			UnityEngine_ParticleSystemRenderer.GetActiveVertexStreams(x, __this_01);
		}
		pSStack_198 = "";
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Physics.SyncTransforms();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
		if (bVar5) {
			if ((pUVar20 == null) || (pUVar20[1].monitor == null)) goto LAB_02b83154;
			System_Collections_Generic_List<GlowSprites_Glow>.GetEnumerator(auStack_178,pUVar20[1].monitor,  Method_System_Collections_Generic_List<GlowSprites_Glow>_GetEnumerator__);
			auStack_e0._12_4_ = iStack_16c;
			auStack_e0._8_4_ = fStack_170;
			auStack_e0._0_8_ = CONCAT44(auStack_178._4_4_,auStack_178._0_4_);
			uStack_1e4 = 0;
			uStack_c8 = uStack_160;
			uStack_d0 = pUStack_168;
			iVar9 = 0;
			uStack_b8 = uStack_150;
			uStack_c0 = uStack_158;
			uStack_a8 = uStack_140;
			uStack_b0 = uStack_148;
			while (bVar5 = System_Collections_Generic_List_Enumerator<GlowSprites_Glow>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<GlowSprites_Glow>_MoveNext__), bVar5) {
				fVar58 = (float)uStack_b0;
				fVar49 = uStack_b0._4_4_;
				fVar59 = (float)uStack_a8;
				fVar62 = uStack_c8._4_4_;
				fVar52 = (float)uStack_d0;
				fVar57 = uStack_d0._4_4_;
				fVar60 = (float)uStack_c8;
				uStack_1e4 = uStack_1e4 + ((float)uStack_b0 * (float)uStack_b0 + uStack_b0._4_4_ * uStack_b0._4_4_ + (float)uStack_a8 * (float)uStack_a8 < 0.5);
				UVar63 = UnityEngine_Transform.TransformPoint(__this_00,(float)uStack_d0,uStack_d0._4_4_,(float)uStack_c8);
				UVar64 = UnityEngine_Transform.TransformDirection(__this_00,fVar58,fVar49,fVar59);
				fVar59 = UVar64.z;
				fVar49 = UVar64.y;
				fVar58 = UVar64.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar55 = SQRT(fVar59 * fVar59 + fVar58 * fVar58 + fVar49 * fVar49);
				if (fVar55 <= 1e-05) {
					pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar58 = (pUVar34.zeroVector).x;
					fVar49 = (pUVar34.zeroVector).y;
					fVar59 = (pUVar34.zeroVector).z;
				}
				else {
					fVar58 = fVar58 / fVar55;
					fVar49 = fVar49 / fVar55;
					fVar59 = fVar59 / fVar55;
				}
				iVar8 = -1;
				do {
					fVar55 = (float)iVar8;
					iVar37 = -1;
					do {
						fVar50 = (float)iVar37;
						iVar41 = -1;
						do {
							if ((iVar37 != 0 || iVar8 != 0) || iVar41 != 0) {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar51 = (float)iVar41;
								fVar56 = SQRT(fVar55 * fVar55 + fVar50 * fVar50 + fVar51 * fVar51);
								if (fVar56 <= 1e-05) {
									pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar61 = (pUVar34.zeroVector).x;
									fVar56 = (pUVar34.zeroVector).y;
									fVar51 = (pUVar34.zeroVector).z;
								}
								else {
									fVar51 = fVar51 / fVar56;
									fVar61 = fVar55 / fVar56;
									fVar56 = fVar50 / fVar56;
								}
								if ((fVar56 * -fVar49 - fVar58 * fVar61) - fVar59 * fVar51 <= 0.35) {
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UVar64.y = fVar56;
									UVar64.x = fVar61;
									UVar64.z = fVar51;
									pUVar21 = UnityEngine_Physics.RaycastAll(UVar63,UVar64,fVar62 * 0.5,-1,1);
									if (0 < (int)pUVar21.Length) {
										uVar40 = 0;
										uVar35 = pUVar21.Length & 0xffffffff;
										pUVar42 = pUVar21.m_Items;
										do {
											UStack_110.m_Collider = pUVar42.m_Collider;
											UStack_110._8_8_ = *(undefined8 *)&(pUVar42.m_Point).z;
											UStack_110.m_Point.x = (pUVar42.m_Point).x;
											UStack_110.m_Point.y = (pUVar42.m_Point).y;
											uVar53 = pUVar42.m_FaceID;
											uVar54 = pUVar42.m_Distance;
											UStack_110.m_Normal.y = (pUVar42.m_Normal).y;
											UStack_110.m_Normal.z = (pUVar42.m_Normal).z;
											UStack_110.m_UV.x = (pUVar42.m_UV).x;
											UStack_110.m_UV.y = (pUVar42.m_UV).y;
											UStack_110.m_FaceID = uVar53;
											UStack_110.m_Distance = (float)uVar54;
											__this_02 =  UnityEngine_RaycastHit.get_collider(&UStack_110);
											pSVar18 = UnityEngine_Object.get_name(__this_02);
											bVar5 = System_String.Contains(pSVar18,"Lamp");
											if ((((!bVar5) && (bVar5 = System_String.Contains(pSVar18,"CeilingLight"), !bVar5)) && (bVar5 = System_String.Contains(pSVar18,"Screen"), !bVar5)) && ((bVar5 = System_String.Contains(pSVar18,"Monitor"), !bVar5 && (fVar51 = UnityEngine_RaycastHit.get_distance(&UStack_110), fVar51 < fVar62 * 0.5 * 0.95)))) {
												iVar9 = iVar9 + 1;
												if (pSStack_198._stringLength < 0x78) {
													auStack_178._0_4_ = fVar52;
													auStack_178._4_4_ = fVar57;
													fStack_170 = fVar60;
													pIVar16 =  func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_178);
													pMVar32 = 0x0;
													pSVar18 = System_String.Format("{0} -> {1}; ",pIVar16,pSVar18);
													pSStack_198 = System_String.Concat(pSStack_198,pSVar18);
												}
											}
											uVar1 = (uint)pUVar21.Length;
											uVar35 = (ulong)uVar1;
											uVar40 = uVar40 + 1;
											pUVar42 = pUVar42 + 1;
										} while ((long)uVar40 < (long)(int)uVar1);
									}
								}
							}
							iVar41 = iVar41 + 1;
						} while (iVar41 != 2);
						iVar37 = iVar37 + 1;
					} while (iVar37 != 2);
					iVar8 = iVar8 + 1;
				} while (iVar8 != 2);
			}
			System_Collections_Generic_List_Enumerator<GlowSprites_Glow>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<GlowSprites_Glow>_Dispose__);
		}
		else {
			uStack_1e4 = 0;
			iVar9 = 0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
		if (!bVar5) {
			bVar5 = false;
			goto LAB_02b81970;
		}
		if (x == null) goto LAB_02b83154;
		iVar8 = UnityEngine_ParticleSystemRenderer.get_alignment(x);
		if (iVar8 == 3) {
			if (__this_01 == null) goto LAB_02b83154;
			bVar5 = System_Collections_Generic_List<Int32Enum>.Contains(__this_01,0x21,  Method_System_Collections_Generic_List<ParticleSystemVertexStream>_Contains__);
			if (!bVar5) goto LAB_02b8196c;
			bVar5 = System_Collections_Generic_List<Int32Enum>.Contains(__this_01,10,  Method_System_Collections_Generic_List<ParticleSystemVertexStream>_Contains__);
			if (bVar5) {
				__this_03 = UnityEngine_Renderer.get_sharedMaterial(x);
				if (__this_03 == null) goto LAB_02b83154;
				bVar5 = UnityEngine_Material.IsKeywordEnabled(__this_03,"_GLOW_MOUNT");
				if (bVar5) {
					if (uStack_1e4 != 0) goto LAB_02b8196c;
					bVar5 = iVar9 == 0;
				}
				else {
					bVar5 = false;
				}
			}
			else {
				bVar5 = false;
			}
		}
		else {
		LAB_02b8196c:
			bVar5 = false;
		}
		LAB_02b81970:
		pSVar10 = func_0x02600adc(object___TypeInfo,4);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(pUVar20,null);
		pSVar18 = "M3. {0} glow sprites: face the camera position, mount normal on every one ({1} missing), hidden behind their mount, none reaching past a surface ({2}: {3})";
		if (bVar6) {
			if ((pUVar20 == null) || (pUVar20[1].monitor == (void *)0x0)) goto LAB_02b83154;
			auStack_178._0_4_ = *(float *)((long)pUVar20[1].monitor + 0x18);
		}
		else {
			auStack_178._0_4_ = 0.0;
		}
		pIVar16 = func_0x02600b74(int_TypeInfo,auStack_178);
		if (pSVar10 == null) {
		LAB_02b83154:
			ThrowNullReferenceException();
		}
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) {
		LAB_02b83168:
			uVar31 = func_0x02600cac();
			FUN_02600b5c(uVar31,0);
		}
		if ((int)pSVar10.Length != 0) {
			pSVar10[0] = pIVar16;
			func_0x026009b8(pSVar10.m_Items,pIVar16);
			uStack_17c = uStack_1e4;
			pIVar16 = func_0x02600b74(int_TypeInfo,&uStack_17c);
			if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
			if (1 < (uint)pSVar10.Length) {
				pSVar10[1] = pIVar16;
				func_0x026009b8(pSVar10.m_Items + 1,pIVar16);
				iStack_180 = iVar9;
				pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_180);
				if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
				if (2 < (uint)pSVar10.Length) {
					pSVar10[2] = pIVar16;
					func_0x026009b8(pSVar10.m_Items + 2,pIVar16);
					if ((pSStack_198 != null) && (lVar17 = func_0x02600b70(pSStack_198,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
					if (3 < (uint)pSVar10.Length) {
						pSVar10[3] = pSStack_198;
						func_0x026009b8(pSVar10.m_Items + 3,pSStack_198);
						pSVar18 = System_String.Format(pSVar18,pSVar10);
						if (this != null) {
							Wardraft_Dev_WinterMapSelfTest.Check(this,bVar5,pSVar18,pMVar32);
							pSVar18 = "";
							pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
							if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
							}
							pSVar43 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_18;
							if (pSVar43 == null) {
								if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
								}
								pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
								pSVar43 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
								pMVar32 = 0x0;
								System_Func<object,_bool>.ctor(pSVar43,pWVar45, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_18__, 0x0);
								pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
								pWVar33.__9__39_18 = pSVar43;
								func_0x026009b8(&pWVar33.__9__39_18,pSVar43);
							}
							pSVar14 = System_Linq_Enumerable.Where<object>(pSVar10, pSVar43,  Method_System_Linq_Enumerable_Where<Transform>__);
							if (pSVar14 != null) {
								lVar17 = *(long *)pSVar14;
								uVar40 = (ulong)*(ushort *)(lVar17 + 0x12e);
								if (uVar40 != 0) {
									piVar38 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerable_Transform__c **)(piVar38 + -2) == System_Collections_Generic_IEnumerable<Transform>_TypeInfo) {
											puVar22 = (undefined8 *)(lVar17 + (long)*piVar38 * 0x10 + 0x138);
											goto LAB_02b81c5c;
										}
										uVar40 = uVar40 - 1;
										piVar38 = piVar38 + 4;
									} while (uVar40 != 0);
								}
								puVar22 = (undefined8 *) func_0x025e35b8(pSVar14, System_Collections_Generic_IEnumerable<Transform>_TypeInfo,0);
		LAB_02b81c5c:
								plVar23 = (long *)(*(code *)*puVar22)(pSVar14,puVar22[1]);
								fVar52 = 0.0;
								do {
									do {
										do {
											lVar17 = *plVar23;
											uVar40 = (ulong)*(ushort *)(lVar17 + 0x12e);
											if (uVar40 != 0) {
												piVar38 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
												do {
													if (*(System_Collections_IEnumerator_c **)(piVar38 + -2) == System_Collections_IEnumerator_TypeInfo) {
														puVar22 = (undefined8 *)(lVar17 + (long)*piVar38 * 0x10 + 0x138);
														goto LAB_02b81ce8;
													}
													uVar40 = uVar40 - 1;
													piVar38 = piVar38 + 4;
												} while (uVar40 != 0);
											}
											puVar22 = (undefined8 *) func_0x025e35b8(plVar23,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b81ce8:
											uVar40 = (*(code *)*puVar22)(plVar23,puVar22[1]);
											if ((uVar40 & 1) == 0) {
												if (plVar23 == (long *)0x0) goto LAB_02b82150;
												lVar17 = *plVar23;
												uVar40 = (ulong)*(ushort *)(lVar17 + 0x12e);
												if (uVar40 == 0) goto LAB_02b82128;
												piVar38 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
												goto LAB_02b82110;
											}
											lVar17 = *plVar23;
											uVar40 = (ulong)*(ushort *)(lVar17 + 0x12e);
											if (uVar40 != 0) {
												piVar38 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
												do {
													if (*(System_Collections_Generic_IEnumerator_Transform__c **)(piVar38 + -2) == System_Collections_Generic_IEnumerator<Transform>_TypeInfo) {
														puVar22 = (undefined8 *)(lVar17 + (long)*piVar38 * 0x10 + 0x138);
														goto LAB_02b81d4c;
													}
													uVar40 = uVar40 - 1;
													piVar38 = piVar38 + 4;
												} while (uVar40 != 0);
											}
											puVar22 = (undefined8 *) func_0x025e35b8(plVar23, System_Collections_Generic_IEnumerator<Transform>_TypeInfo,0);
		LAB_02b81d4c:
											pUVar11 = (*(code *)*puVar22)(plVar23,puVar22[1]);
											__this_04 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass39_0_TypeInfo);
											Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass39_0.ctor(__this_04);
											pUVar24 =  UnityEngine_Component.GetComponent<object>(pUVar11,  Method_UnityEngine_Component_GetComponent<BoxCollider>__);
											if (__this_04 == null)
											{
												ThrowNullReferenceException();
											}
											ppUVar48 = &__this_04.c;
											*ppUVar48 = pUVar24;
											func_0x026009b8(ppUVar48);
											pUVar20 = *ppUVar48;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar5 = UnityEngine_Object.op_Equality(pUVar20,null);
										} while (bVar5);
										UVar63 = UnityEngine_BoxCollider.get_size(*ppUVar48);
										UVar64 = UnityEngine_Transform.get_lossyScale(pUVar11);
										pUVar34 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar57 = (pUVar34.oneVector).x;
										fVar60 = (pUVar34.oneVector).y;
										fVar62 = (pUVar34.oneVector).z;
										UVar65 = UnityEngine_BoxCollider.get_center(*ppUVar48);
										UVar65 = UnityEngine_Transform.TransformPoint(pUVar11,UVar65.x,UVar65.y,UVar65.z);
										orientation = UnityEngine_Transform.get_rotation(pUVar11);
										if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										halfExtents.x = ABS(UVar63.x * 0.5 * UVar64.x - fVar57 * 0.004);
										halfExtents.y = ABS(UVar63.y * 0.5 * UVar64.y - fVar60 * 0.004);
										halfExtents.z = ABS(UVar63.z * 0.5 * UVar64.z - fVar62 * 0.004);
										pUVar25 = UnityEngine_Physics.OverlapBox(UVar65,halfExtents,orientation,-1,1);
										__this_05 =  func_0x02600c80(System_Func<Collider,_bool>_TypeInfo);
										pMVar32 = 0x0;
										System_Func<object,_bool>.ctor(__this_05,__this_04, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass39_0_<PlaytestFixChecks>b__19__,null);
										pSVar14 = System_Linq_Enumerable.Where<object>(pUVar25, __this_05,  Method_System_Linq_Enumerable_Where<Collider>__);
										pSVar26 =  System_Linq_Enumerable.ToList<object>(pSVar14, Method_System_Linq_Enumerable_ToList<Collider>__);
									} while (pSVar26._size < 1);
									fVar52 = (float)((int)fVar52 + 1);
									if (pSVar18._stringLength < 0xa0) {
										pSVar27 = func_0x02600adc(string___TypeInfo,7);
										pSVar27[0] = pSVar18;
										func_0x026009b8(pSVar27.m_Items,pSVar18);
										__this_06 = UnityEngine_Transform.get_parent(pUVar11);
										pSVar18 = UnityEngine_Object.get_name(__this_06);
										pSVar27[1] = pSVar18;
										func_0x026009b8();
										pSVar27[2] = "/";
										func_0x026009b8();
										pSVar18 = UnityEngine_Object.get_name(pUVar11);
										pSVar27[3] = pSVar18;
										func_0x026009b8();
										pSVar27[4] = " in ";
										func_0x026009b8();
										pUVar20 =  System_Collections_Generic_List<object>.get_Item(pSVar26,0,  Method_System_Collections_Generic_List<Collider>_get_Item__);
										pSVar18 = UnityEngine_Object.get_name(pUVar20);
										pSVar27[5] = pSVar18;
										func_0x026009b8();
										pSVar27[6] = "; ";
										func_0x026009b8();
										pSVar18 = System_String.Concat(pSVar27);
									}
								} while( true );
							}
						}
						goto LAB_02b83154;
					}
				}
			}
		}
		LAB_02b83158:
		ThrowIndexOutOfRangeException();
		while( true ) {
			uVar40 = uVar40 - 1;
			piVar38 = piVar38 + 4;
			if (uVar40 == 0) break;
		LAB_02b82110:
			if (*(System_IDisposable_c **)(piVar38 + -2) == System_IDisposable_TypeInfo) {
				puVar22 = (undefined8 *)(lVar17 + (long)*piVar38 * 0x10 + 0x138);
				goto LAB_02b82144;
			}
		}
		LAB_02b82128:
		puVar22 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_02b82144:
		(*(code *)*puVar22)(plVar23,puVar22[1]);
		LAB_02b82150:
		pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<Light>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_09 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_11;
		if (__this_09 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_09 = func_0x02600c80(System_Func<Light,_bool>_TypeInfo);
			pMVar32 = 0x0;
			System_Func<object,_bool>.ctor(__this_09,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_11__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_11 = __this_09;
			func_0x026009b8(&pWVar33.__9__39_11,__this_09);
		}
		pSVar14 = System_Linq_Enumerable.Where<object>(pSVar10, __this_09, Method_System_Linq_Enumerable_Where<Light>__);
		pSVar26 =  System_Linq_Enumerable.ToList<object>(pSVar14,Method_System_Linq_Enumerable_ToList<Light>__);
		pSVar28 = "";
		if (pSVar26 == null) goto LAB_02b83154;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_178,pSVar26, Method_System_Collections_Generic_List<Light>_GetEnumerator__);
		SStack_130._version = iStack_16c;
		SStack_130._index = (int)fStack_170;
		SStack_130._list = CONCAT44(auStack_178._4_4_,auStack_178._0_4_);
		iVar9 = 0;
		SStack_130._current = pUStack_168;
		LAB_02b82294:
		bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<Light>_MoveNext__);
		pIVar16 = SStack_130._current;
		if (bVar5) {
			pUVar11 = UnityEngine_Component.get_transform(SStack_130._current);
			UVar63 = UnityEngine_Transform.get_position(pUVar11);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar25 = UnityEngine_Physics.OverlapSphere(UVar63,0.12,-1,1);
			uVar1 = (uint)pUVar25.Length;
			if (0 < (int)uVar1) {
				uVar39 = 0;
				do {
					__this_07 = UnityEngine_Object.get_name(pUVar25[(int)uVar39]);
					bVar5 = System_String.Contains(__this_07,"Lamp");
					if ((((!bVar5) && (bVar5 = System_String.Contains(__this_07,"CeilingLight"), !bVar5)) && (bVar5 = System_String.Contains(__this_07,"Screen"), !bVar5)) && (bVar5 = System_String.Contains(__this_07,"Monitor"), !bVar5)) {
						iVar9 = iVar9 + 1;
						if (pSVar28._stringLength < 0x78) {
							pSVar27 = func_0x02600adc(string___TypeInfo,5);
							pSVar27[0] = pSVar28;
							func_0x026009b8(pSVar27.m_Items,pSVar28);
							pSVar28 = UnityEngine_Object.get_name(pIVar16);
							pSVar27[1] = pSVar28;
							func_0x026009b8();
							pSVar27[2] = " by ";
							func_0x026009b8();
							pSVar27[3] = __this_07;
							func_0x026009b8(pSVar27.m_Items + 3,__this_07);
							pSVar27[4] = "; ";
							func_0x026009b8();
							pSVar28 = System_String.Concat(pSVar27);
						}
						break;
					}
					uVar1 = (uint)pUVar25.Length;
					uVar39 = uVar39 + 1;
				} while ((int)uVar39 < (int)uVar1);
			}
			goto LAB_02b82294;
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<Light>_Dispose__);
		if (iVar9 == 0 && fVar52 == 0.0) {
			bVar5 = 0x32 < pSVar26._size;
		}
		else {
			bVar5 = false;
		}
		pSVar10 = func_0x02600adc(object___TypeInfo,5);
		auStack_178._0_4_ = fVar52;
		pIVar16 = func_0x02600b74(int_TypeInfo,auStack_178);
		if (pSVar10 == null) goto LAB_02b83154;
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((int)pSVar10.Length == 0) goto LAB_02b83158;
		pSVar10[0] = pIVar16;
		func_0x026009b8(pSVar10.m_Items,pIVar16);
		if ((pSVar18 != null) && (lVar17 = func_0x02600b70(pSVar18,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar10.Length < 2) goto LAB_02b83158;
		pSVar10[1] = pSVar18;
		func_0x026009b8();
		uStack_17c = pSVar26._size;
		pIVar16 = func_0x02600b74(int_TypeInfo,&uStack_17c);
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar10.Length < 3) goto LAB_02b83158;
		pSVar10[2] = pIVar16;
		func_0x026009b8(pSVar10.m_Items + 2,pIVar16);
		iStack_180 = iVar9;
		pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_180);
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar10.Length < 4) goto LAB_02b83158;
		pSVar10[3] = pIVar16;
		func_0x026009b8(pSVar10.m_Items + 3,pIVar16);
		if ((pSVar28 != null) && (lVar17 = func_0x02600b70(pSVar28,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((uint)pSVar10.Length < 5) goto LAB_02b83158;
		pSVar10[4] = pSVar28;
		func_0x026009b8(pSVar10.m_Items + 4,pSVar28);
		pSVar18 = System_String.Format("M4. light fixtures flush / not intersecting ({0}: {1}); {2} baked lights, none within 12 cm of a surface ({3}: {4}), soft-shadow radius <= 0.25 m (and < half the clearance: no light leaking through ceilings / walls)",pSVar10);
		Wardraft_Dev_WinterMapSelfTest.Check(this,bVar5,pSVar18,pMVar32);
		pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapBuildingInfo>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_12 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_12;
		if (__this_12 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_12 =  func_0x02600c80(System_Func<MapBuildingInfo,_string>_TypeInfo);
			pMVar32 = 0x0;
			System_Func<object,_object>.ctor(__this_12,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_12__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_12 = __this_12;
			func_0x026009b8(&pWVar33.__9__39_12,__this_12);
		}
		pSVar13 = System_Linq_Enumerable.Select<object,_object>(pSVar10, __this_12,  Method_System_Linq_Enumerable_Select<MapBuildingInfo,_string>__);
		pSVar15 = System_Linq_Enumerable.ToList<object>(pSVar13, Method_System_Linq_Enumerable_ToList<string>__);
		pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<MapRoom>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		__this_14 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_13;
		if (__this_14 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			__this_14 =  func_0x02600c80(System_Func<MapRoom,_string>_TypeInfo);
			pMVar32 = 0x0;
			System_Func<object,_object>.ctor(__this_14,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_13__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_13 = __this_14;
			func_0x026009b8(&pWVar33.__9__39_13,__this_14);
		}
		pSVar13 = System_Linq_Enumerable.Select<object,_object>(pSVar10, __this_14, Method_System_Linq_Enumerable_Select<MapRoom,_string>__);
		second = System_Linq_Enumerable.ToList<object>(pSVar13, Method_System_Linq_Enumerable_ToList<string>__);
		pSVar14 = System_Linq_Enumerable.Concat<object>(pSVar15, second, Method_System_Linq_Enumerable_Concat<string>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar47 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_15;
		if (pSVar47 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar47 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
			pMVar32 = 0x0;
			System_Func<object,_bool>.ctor(pSVar47,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_15__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_15 = pSVar47;
			func_0x026009b8(&pWVar33.__9__39_15,pSVar47);
		}
		pSVar14 = System_Linq_Enumerable.Where<object>(pSVar14,pSVar47, Method_System_Linq_Enumerable_Where<string>__);
		source = System_Linq_Enumerable.ToList<object>(pSVar14,Method_System_Linq_Enumerable_ToList<string>__);
		pSVar14 = System_Linq_Enumerable.Distinct<object>(pSVar15, Method_System_Linq_Enumerable_Distinct<string>__);
		iVar9 = System_Linq_Enumerable.Count<object>(pSVar14,Method_System_Linq_Enumerable_Count<string>__);
		if (pSVar15 == null) goto LAB_02b83154;
		if (iVar9 == *(int *)(pSVar15 + 0x18)) {
			pSVar14 = System_Linq_Enumerable.Distinct<object>(second, Method_System_Linq_Enumerable_Distinct<string>__);
			iVar9 = System_Linq_Enumerable.Count<object>(pSVar14,Method_System_Linq_Enumerable_Count<string>__);
			if (second == null) goto LAB_02b83154;
			bVar5 = iVar9 == *(int *)(second + 0x18);
		}
		else {
			bVar5 = false;
		}
		pSVar10 = UnityEngine_Component.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentsInChildren<Transform>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar43 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_16;
		if (pSVar43 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar43 =  func_0x02600c80(System_Func<Transform,_bool>_TypeInfo);
			pMVar32 = 0x0;
			System_Func<object,_bool>.ctor(pSVar43,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_16__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_16 = pSVar43;
			func_0x026009b8(&pWVar33.__9__39_16,pSVar43);
		}
		iVar9 = System_Linq_Enumerable.Count<object>(pSVar10, pSVar43, Method_System_Linq_Enumerable_Count<Transform>__);
		if (*(int *)(pSVar15 + 0x18) < 0xe) {
		LAB_02b82a7c:
			bVar6 = false;
		}
		else {
			if (second == null) goto LAB_02b83154;
			if (*(int *)(second + 0x18) < 0x21) goto LAB_02b82a7c;
			if (source == null) goto LAB_02b83154;
			bVar6 = *(int *)(source + 0x18) == 0;
		}
		pSVar10 = func_0x02600adc(object___TypeInfo,6);
		auStack_178._0_4_ = *(undefined4 *)(pSVar15 + 0x18);
		pIVar16 = func_0x02600b74(int_TypeInfo,auStack_178);
		if (pSVar10 == null) goto LAB_02b83154;
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if ((int)pSVar10.Length == 0) goto LAB_02b83158;
		pSVar10[0] = pIVar16;
		func_0x026009b8(pSVar10.m_Items,pIVar16);
		if (second == null) goto LAB_02b83154;
		uStack_17c = *(uint *)(second + 0x18);
		pIVar16 = func_0x02600b74(int_TypeInfo,&uStack_17c);
		if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
		if (1 < (uint)pSVar10.Length) {
			pSVar10[1] = pIVar16;
			func_0x026009b8(pSVar10.m_Items + 1,pIVar16);
			auStack_134[0] = bVar5;
			pIVar16 = func_0x02600b74(bool_TypeInfo,auStack_134);
			if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
			if (2 < (uint)pSVar10.Length) {
				pSVar10[2] = pIVar16;
				func_0x026009b8(pSVar10.m_Items + 2,pIVar16);
				if (source == null) goto LAB_02b83154;
				iStack_180 = *(int *)(source + 0x18);
				pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_180);
				if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
				if (3 < (uint)pSVar10.Length) {
					pSVar10[3] = pIVar16;
					func_0x026009b8(pSVar10.m_Items + 3,pIVar16);
					pSVar19 =  System_Linq_Enumerable.Take<object>(source,5, Method_System_Linq_Enumerable_Take<string>__);
					pSVar18 = System_String.Join(", ",pSVar19);
					if ((pSVar18 != null) && (lVar17 = func_0x02600b70(pSVar18,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
					if (4 < (uint)pSVar10.Length) {
						pSVar10[4] = pSVar18;
						func_0x026009b8(pSVar10.m_Items + 4,pSVar18);
						iStack_184 = iVar9;
						pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_184);
						if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar10.obj).klass)._1).element_class), lVar17 == 0)) goto LAB_02b83168;
						if (5 < (uint)pSVar10.Length) {
							pSVar10[5] = pIVar16;
							func_0x026009b8(pSVar10.m_Items + 5,pIVar16);
							pSVar18 = System_String.Format("M5. {0} building + {1} room display names: simple, unique ({2}), no letters / numbers ({3} not: {4}); {5} signs show them",pSVar10);
							Wardraft_Dev_WinterMapSelfTest.Check(this,9 < iVar9 && (bVar6 & bVar5) != 0,pSVar18,pMVar32);
							__this_08 =  UnityEngine_Component.GetComponentInChildren<object>(__this_00,true,  Method_UnityEngine_Component_GetComponentInChildren<TreeLodSwitcher>__);
							if ((__this_08 != null) && (pUVar11 = UnityEngine_Component.get_transform(__this_08), pUVar11 != null)) {
								pSVar29 = UnityEngine_Transform.GetEnumerator(pUVar11);
								fVar52 = 0.0;
								do {
									pSVar36 = pSVar29.klass;
									uVar3._0_1_ = (pSVar36._2).rank;
									uVar3._1_1_ = (pSVar36._2).minimumAlignment;
									uVar40 = (ulong)uVar3;
									if (uVar40 != 0) {
										piVar38 = &((pSVar36._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar38 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
												pVVar30 = pSVar36.vtable + *piVar38;
												goto LAB_02b82d7c;
											}
											uVar40 = uVar40 - 1;
											piVar38 = piVar38 + 4;
										} while (uVar40 != 0);
									}
									pVVar30 = (VirtualInvokeData *) func_0x025e35b8(pSVar29,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02b82d7c:
									uVar40 = (*pVVar30.methodPtr)(pSVar29,pVVar30.method);
									if ((uVar40 & 1) == 0) {
										plVar23 = (long *)func_0x02600b70(pSVar29,System_IDisposable_TypeInfo);
										if (plVar23 == (long *)0x0) goto LAB_02b82ed4;
										lVar17 = *plVar23;
										uVar40 = (ulong)*(ushort *)(lVar17 + 0x12e);
										if (uVar40 == 0) goto LAB_02b82eac;
										piVar38 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
										goto LAB_02b82e94;
									}
									pSVar36 = pSVar29.klass;
									uVar4._0_1_ = (pSVar36._2).rank;
									uVar4._1_1_ = (pSVar36._2).minimumAlignment;
									uVar40 = (ulong)uVar4;
									if (uVar40 != 0) {
										piVar38 = &((pSVar36._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar38 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
												pVVar30 = pSVar36.vtable + (*piVar38 + 1);
												goto LAB_02b82ddc;
											}
											uVar40 = uVar40 - 1;
											piVar38 = piVar38 + 4;
										} while (uVar40 != 0);
									}
									pVVar30 = (VirtualInvokeData *) func_0x025e35b8(pSVar29,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02b82ddc:
									pUVar11 = (*pVVar30.methodPtr)(pSVar29,pVVar30.method);
									bVar2 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
									if (((pUVar11.klass._2).naturalAligment < bVar2) || ((pUVar11.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_Transform_TypeInfo)) {
										ThrowInvalidCastException();
									}
									UVar63 = UnityEngine_Transform.get_position(pUVar11);
									UVar63 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar63);
									fVar57 = ABS(UVar63.x);
									if (ABS(UVar63.x) <= ABS(UVar63.z)) {
										fVar57 = ABS(UVar63.z);
									}
									fVar52 = (float)((int)fVar52 + (uint)(55.5 <= fVar57 && fVar57 < 78.0));
								} while( true );
							}
							goto LAB_02b83154;
						}
					}
				}
			}
		}
		goto LAB_02b83158;
		while( true ) {
			uVar40 = uVar40 - 1;
			piVar38 = piVar38 + 4;
			if (uVar40 == 0) break;
		LAB_02b82e94:
			if (*(System_IDisposable_c **)(piVar38 + -2) == System_IDisposable_TypeInfo) {
				puVar22 = (undefined8 *)(lVar17 + (long)*piVar38 * 0x10 + 0x138);
				goto LAB_02b82ec8;
			}
		}
		LAB_02b82eac:
		puVar22 = (undefined8 *)func_0x025e35b8(plVar23,System_IDisposable_TypeInfo,0);
		LAB_02b82ec8:
		(*(code *)*puVar22)(plVar23,puVar22[1]);
		LAB_02b82ed4:
		pSVar10 = UnityEngine_Resources.FindObjectsOfTypeAll<object>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<Material>__);
		if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
		}
		pSVar46 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_17;
		if (pSVar46 == null) {
			if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
			}
			pWVar45 = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
			pSVar46 = func_0x02600c80(System_Func<Material,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar46,pWVar45, (longlong)Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_17__, 0x0);
			pWVar33 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
			pWVar33.__9__39_17 = pSVar46;
			func_0x026009b8(&pWVar33.__9__39_17,pSVar46);
		}
		pUVar20 =  System_Linq_Enumerable.FirstOrDefault<object>(pSVar10, pSVar46,  Method_System_Linq_Enumerable_FirstOrDefault<Material>__);
		__this_15 = 0x0;
		if (0x226 < (int)fVar52) {
			__this_15 = this;
		}
		if ((int)fVar52 - 0x227U < 0x15d) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
			if (bVar5) {
				if (pUVar20 == null) goto LAB_02b83154;
				fVar57 = UnityEngine_Material.GetFloat(pUVar20,"_FogScale");
				bVar5 = fVar57 < 1.0;
			}
			else {
				bVar5 = false;
			}
		}
		else {
			bVar5 = false;
			__this_15 = this;
		}
		auStack_178._0_4_ = fVar52;
		pIVar16 = func_0x02600b74(int_TypeInfo,auStack_178);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(pUVar20,null);
		pSVar18 = "M6. dense pine band 55.5-78 m: {0} trees (4 m grid), foliage darker with fog scale {1:F2}";
		fVar52 = -1.0;
		if (bVar6) {
			if (pUVar20 == null) goto LAB_02b83154;
			fVar52 = UnityEngine_Material.GetFloat(pUVar20,"_FogScale");
		}
		auStack_178._0_4_ = fVar52;
		arg1 = func_0x02600b74(float_TypeInfo,auStack_178);
		pMVar32 = 0x0;
		pSVar18 = System_String.Format(pSVar18,pIVar16,arg1);
		if (__this_15 != null) {
			Wardraft_Dev_WinterMapSelfTest.Check(__this_15,bVar5,pSVar18,pMVar32);
			return;
		}
		goto LAB_02b83154;
	}

	private void FarthestChecks(MapDefinition map)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass40_0_o *__this_00;
		System_Random_o *__this_01;
		System_Collections_Generic_List_Vector3__o *pSVar8;
		System_Collections_Generic_List_Vector3__o *pSVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *pIVar11;
		Il2CppObject *pIVar12;
		System_String_o *pSVar13;
		System_Collections_Generic_List_object__o *__this_02;
		Wardraft_Dev_WinterMapSelfTest___c__DisplayClass40_1_o *__this_03;
		UnityEngine_Transform_o *pUVar14;
		Wardraft_Combat_SpawnPoint_o *pWVar15;
		System_Func_T__TResult__o *__this_04;
		UnityEngine_Component_o *pUVar16;
		System_Func_object__bool__o *__this_05;
		UnityEngine_Vector3_array *pUVar17;
		Wardraft_Combat_SpawnPoint_o **ppWVar18;
		System_Collections_Generic_List_Vector3__o **ppSVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		int iStack_f4;
		System_Collections_Generic_List_Enumerator_T__o SStack_e8;
		int iStack_cc;
		int iStack_c8;
		int iStack_c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass40_0_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass40_0.ctor(__this_00);
		__this_01 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_01,5);
		pSVar8 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar8,Method_System_Collections_Generic_List<Vector3>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
		if (pSVar8 != null) {
			pUVar17 = pSVar8._items;
			pSVar8._version = pSVar8._version + 1;
			if (pUVar17 != null) {
				uVar1 = pSVar8._size;
				if (uVar1 < (uint)pUVar17.Length) {
					pSVar8._size = uVar1 + 1;
					pUVar17[(int)uVar1].x = 0.0;
					pUVar17[(int)uVar1].y = 0.0;
					pUVar17[(int)uVar1].z = 0.0;
				}
				else {
					System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,(UnityEngine_Vector3_o)ZEXT412(0), *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
				pUVar17 = pSVar8._items;
				pSVar8._version = pSVar8._version + 1;
				if (pUVar17 != null) {
					uVar1 = pSVar8._size;
					if (uVar1 < (uint)pUVar17.Length) {
						pSVar8._size = uVar1 + 1;
						pUVar17[(int)uVar1].x = 10.0;
						pUVar17[(int)uVar1].y = 0.0;
						pUVar17[(int)uVar1].z = 0.0;
					}
					else {
						System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,(UnityEngine_Vector3_o)ZEXT412(0x41200000), *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
					pUVar17 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pUVar17 != null) {
						uVar1 = pSVar8._size;
						if (uVar1 < (uint)pUVar17.Length) {
							pSVar8._size = uVar1 + 1;
							pUVar17[(int)uVar1].x = 30.0;
							pUVar17[(int)uVar1].y = 0.0;
							pUVar17[(int)uVar1].z = 0.0;
						}
						else {
							System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,(UnityEngine_Vector3_o)ZEXT412(0x41f00000), *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
						pUVar17 = pSVar8._items;
						pSVar8._version = pSVar8._version + 1;
						if (pUVar17 != null) {
							uVar1 = pSVar8._size;
							if (uVar1 < (uint)pUVar17.Length) {
								pSVar8._size = uVar1 + 1;
								pUVar17[(int)uVar1].x = -20.0;
								pUVar17[(int)uVar1].y = 0.0;
								pUVar17[(int)uVar1].z = 0.0;
							}
							else {
								System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,(UnityEngine_Vector3_o)ZEXT412(0xc1a00000), *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							pSVar9 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
							System_Collections_Generic_List<Vector3>.ctor(pSVar9, Method_System_Collections_Generic_List<Vector3>__ctor__);
							pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
							if (pSVar9 != null) {
								pUVar17 = pSVar9._items;
								pSVar9._version = pSVar9._version + 1;
								if (pUVar17 != null) {
									uVar1 = pSVar9._size;
									if (uVar1 < (uint)pUVar17.Length) {
										pSVar9._size = uVar1 + 1;
										pUVar17[(int)uVar1].x = 2.0;
										pUVar17[(int)uVar1].y = 0.0;
										pUVar17[(int)uVar1].z = 0.0;
									}
									else {
										System_Collections_Generic_List<Vector3>.AddWithResize(pSVar9,(UnityEngine_Vector3_o)ZEXT412(0x40000000), *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
									iVar5 = Wardraft_Maps_SpawnPicker.PickFarthest(pSVar8, pSVar9,1,__this_01);
									pSVar9 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
									System_Collections_Generic_List<Vector3>.ctor(pSVar9, Method_System_Collections_Generic_List<Vector3>__ctor__);
									pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
									if (pSVar9 != null) {
										pUVar17 = pSVar9._items;
										pSVar9._version = pSVar9._version + 1;
										if (pUVar17 != null) {
											uVar1 = pSVar9._size;
											if (uVar1 < (uint)pUVar17.Length) {
												pSVar9._size = uVar1 + 1;
												pUVar17[(int)uVar1].x = 28.0;
												pUVar17[(int)uVar1].y = 0.0;
												pUVar17[(int)uVar1].z = 0.0;
											}
											else {
												System_Collections_Generic_List<Vector3>.AddWithResize(pSVar9,(UnityEngine_Vector3_o)ZEXT412(0x41e00000), *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
											}
											pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
											pUVar17 = pSVar9._items;
											pSVar9._version = pSVar9._version + 1;
											if (pUVar17 != null) {
												uVar1 = pSVar9._size;
												if (uVar1 < (uint)pUVar17.Length) {
													pSVar9._size = uVar1 + 1;
													pUVar17[(int)uVar1].x = -19.0;
													pUVar17[(int)uVar1].y = 0.0;
													pUVar17[(int)uVar1].z = 0.0;
												}
												else {
													System_Collections_Generic_List<Vector3>.AddWithResize(pSVar9,(UnityEngine_Vector3_o)ZEXT412(0xc1980000), *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
												}
												iVar6 = Wardraft_Maps_SpawnPicker.PickFarthest(pSVar8, pSVar9,1, __this_01);
												pSVar9 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
												System_Collections_Generic_List<Vector3>.ctor(pSVar9, Method_System_Collections_Generic_List<Vector3>__ctor__);
												iVar7 = Wardraft_Maps_SpawnPicker.PickFarthest(pSVar8, pSVar9,1, __this_01);
												iStack_c4 = iVar5;
												pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_c4);
												iStack_c8 = iVar6;
												pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_c8);
												iStack_cc = iVar7;
												pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_cc);
												pSVar13 = System_String.Format("E. SpawnPicker: enemy at 2 -> spawn at 30 (index 2, got {0}); enemies at 28 + -19 -> spawn at 0 (index 0, got {1}); no enemies -> any ({2})",pIVar10,pIVar11,pIVar12);
												if (this != null) {
													Wardraft_Dev_WinterMapSelfTest.Check(this,(iVar5 == 2 && iVar6 == 0) && -1 < iVar7,pSVar13, pIVar12);
													if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_02 =  System_Linq_Enumerable.ToList<object>( Wardraft_Combat_SpawnPoint. All,

																										Method_System_Linq_Enumerable_ToList<SpawnPoint>__);
													if (__this_02 != null) {
														System_Collections_Generic_List<object>.GetEnumerator(&SStack_e8,__this_02,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
														iStack_f4 = 0;
														SStack_c0._list =  CONCAT44(SStack_e8._list._4_4_,(int)SStack_e8._list);
														SStack_c0._index = SStack_e8._index;
														SStack_c0._version = SStack_e8._version;
														SStack_c0._current = SStack_e8._current;
		LAB_02b83c1c:
														bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__);
														if (bVar3) {
															__this_03 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass40_1_TypeInfo);
															Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass40_1.ctor(__this_03);
															ppWVar18 = &__this_03.enemy;
															*ppWVar18 = SStack_c0._current;
															func_0x026009b8(ppWVar18);
															pSVar8 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
															System_Collections_Generic_List<Vector3>.ctor(pSVar8, Method_System_Collections_Generic_List<Vector3>__ctor__);
															pUVar14 = UnityEngine_Component.get_transform(*ppWVar18);
															UVar24 = UnityEngine_Transform.get_position(pUVar14);
															pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
															pUVar17 = pSVar8._items;
															pSVar8._version = pSVar8._version + 1;
															uVar1 = pSVar8._size;
															if (uVar1 < (uint)pUVar17.Length) {
																pSVar8._size = uVar1 + 1;
																pUVar17[(int)uVar1].x = UVar24.x;
																pUVar17[(int)uVar1].y = UVar24.y;
																pUVar17[(int)uVar1].z = UVar24.z;
															}
															else {
																System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,UVar24, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
															}
															iVar5 = map.spawnVariety;
															if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pWVar15 = Wardraft_Combat_SpawnPoint.PickFarthest(pSVar8,iVar5);
															__this_04 =  func_0x02600c80(System_Func<SpawnPoint,_float>_TypeInfo);
															System_Func<object,_float>.ctor(__this_04,__this_03, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass40_1_<FarthestChecks>b__1__,null);
															fVar20 = System_Linq_Enumerable.Max<object>(__this_02, __this_04,  Method_System_Linq_Enumerable_Max<SpawnPoint>__);
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Equality(pWVar15, 0x0);
															if (!bVar3) goto code_r0x02b83d94;
															goto LAB_02b83e3c;
														}
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
														pSVar8 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
														System_Collections_Generic_List<Vector3>.ctor(pSVar8, Method_System_Collections_Generic_List<Vector3>__ctor__);
														pUVar16 =  System_Collections_Generic_List<object>.get_Item(__this_02,0,  Method_System_Collections_Generic_List<SpawnPoint>_get_Item__);
														if ((pUVar16 != null) && (pUVar14 = UnityEngine_Component.get_transform(pUVar16), pUVar14 != null)) {
															UVar24 = UnityEngine_Transform.get_position(pUVar14);
															pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
															if (pSVar8 != null) {
																pUVar17 = pSVar8._items;
																pSVar8._version = pSVar8._version + 1;
																if (pUVar17 != null) {
																	uVar1 = pSVar8._size;
																	if (uVar1 < (uint)pUVar17.Length) {
																		pSVar8._size = uVar1 + 1;
																		pUVar17[(int)uVar1].x = UVar24.x;
																		pUVar17[(int)uVar1].y = UVar24.y;
																		pUVar17[(int)uVar1].z = UVar24.z;
																	}
																	else {
																		System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,UVar24, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																	}
																	iVar5 = __this_02._size;
																	if (iVar5 < 0) {
																		iVar5 = iVar5 + 1;
																	}
																	pUVar16 =  System_Collections_Generic_List<object>.get_Item(__this_02,iVar5 >> 1, 

																										Method_System_Collections_Generic_List<SpawnPoint>_get_Item__);
																	if ((pUVar16 != null) && (pUVar14 = UnityEngine_Component.get_transform(pUVar16), pUVar14 != null)) {
																		UVar24 = UnityEngine_Transform.get_position(pUVar14);
																		pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
																		pUVar17 = pSVar8._items;
																		pSVar8._version = pSVar8._version + 1;
																		if (pUVar17 != null) {
																			uVar1 = pSVar8._size;
																			if (uVar1 < (uint)pUVar17.Length) {
																				pSVar8._size = uVar1 + 1;
																				pUVar17[(int)uVar1].x = UVar24.x;
																				pUVar17[(int)uVar1].y = UVar24.y;
																				pUVar17[(int)uVar1].z = UVar24.z;
																			}
																			else {
																				System_Collections_Generic_List<Vector3>.AddWithResize(pSVar8,UVar24, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																			}
																			if (__this_00 !=  0x0) {
																				ppSVar19 = &__this_00.e2;
																				*ppSVar19 = pSVar8;
																				func_0x026009b8(ppSVar19,pSVar8);
																				pSVar8 = *ppSVar19;
																				if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				pWVar15 = Wardraft_Combat_SpawnPoint.PickFarthest(pSVar8,1);
																				if ((pWVar15 != null) && (pUVar14 = UnityEngine_Component.get_transform(pWVar15), pUVar14 != null)) {
																					UVar24 = UnityEngine_Transform.get_position(pUVar14);
																					fVar20 = Wardraft_Maps_SpawnPicker.ClosestEnemy(UVar24, __this_00.e2);
																					__this_00.score = fVar20;
																					__this_05 =  func_0x02600c80(System_Func<SpawnPoint,_bool>_TypeInfo);
																					System_Func<object,_bool>.ctor(__this_05,__this_00, (longlong)

																										Method_Wardraft_Dev_WinterMapSelfTest_<>c__DisplayClass40_0_<FarthestChecks>b__0__,null);
																					bVar4 = System_Linq_Enumerable.All<object>(__this_02, __this_05,  Method_System_Linq_Enumerable_All<SpawnPoint>__);
																					bVar3 = false;
																					if ((iStack_f4 == 0) && (bVar4)) {
																						if (map == null) goto LAB_02b84164;
																						bVar3 = map.spawnVariety == 1;
																					}
																					SStack_e8._list._0_4_ = __this_02._size;
																					pIVar10 =  func_0x02600b74(int_TypeInfo,&SStack_e8);
																					iStack_c4 = iStack_f4;
																					pIVar11 =  func_0x02600b74(int_TypeInfo,&iStack_c4);
																					iStack_c8 = CONCAT31(iStack_c8._1_3_,bVar4);
																					pIVar12 =  func_0x02600b74(bool_TypeInfo,&iStack_c8);
																					pSVar13 = System_String.Format("E. real spawns: farthest from the living enemy for each of {0} enemy spots ({1} wrong); 2 enemies -> max of the closest distance ({2})",pIVar10,pIVar11, pIVar12);
																					Wardraft_Dev_WinterMapSelfTest.Check(this,bVar3,pSVar13,pIVar12);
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
		LAB_02b84164:
		ThrowNullReferenceException();
		code_r0x02b83d94:
		pUVar14 = UnityEngine_Component.get_transform(pWVar15);
		UVar24 = UnityEngine_Transform.get_position(pUVar14);
		pUVar14 = UnityEngine_Component.get_transform(*ppWVar18);
		UVar25 = UnityEngine_Transform.get_position(pUVar14);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar21 = UVar24.x - UVar25.x;
		fVar22 = UVar24.y - UVar25.y;
		fVar23 = UVar24.z - UVar25.z;
		if (SQRT(fVar23 * fVar23 + fVar21 * fVar21 + fVar22 * fVar22) < fVar20 + -0.01) {
		LAB_02b83e3c:
			iStack_f4 = iStack_f4 + 1;
		}
		goto LAB_02b83c1c;
	}

	[IteratorStateMachine(typeof(WinterMapSelfTest.<DoubleSpawnAndDespawn>d__41))]
	private IEnumerator DoubleSpawnAndDespawn(MapDefinition map)
	{
		Wardraft_Dev_WinterMapSelfTest__DoubleSpawnAndDespawn_d__41_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<DoubleSpawnAndDespawn>d__41_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<DoubleSpawnAndDespawn>d__41.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.map = map;
			func_0x026009b8(&__this_00.map,map);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static NetworkedGrabbable FindTag(ItemNetwork net, int tag)
	{
		Il2CppObject *item;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_NetworkedGrabbable__o *result;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		result =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(result,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
		if ((net != null) && (Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(net,result), result != null)) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,result,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			pWVar1 = 0x0;
			while( true ) {
				do {
					do {
						x = pWVar1;
						bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
						item = SStack_60._current;
						if (!bVar2) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
							return x;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(item,null);
						pWVar1 = x;
					} while ((!bVar2) || (iVar3 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(net,item), iVar3 != tag));
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					pWVar1 = item;
				} while (bVar2);
				if (item == null) break;
				pWVar1 = x;
				if (x.itemId < *(int *)((long)item + 0x20)) {
					pWVar1 = item;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private static int CountNear(ItemNetwork net, Vector3 spot)
	{
		Il2CppObject *x;
		bool bVar1;
		System_Collections_Generic_List_NetworkedGrabbable__o *result;
		UnityEngine_Transform_o *this;
		MethodInfo *extraout_x1;
		int iVar2;
		UnityEngine_Object_c *x_00;
		UnityEngine_Vector3_o item;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		result =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(result,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
		if ((net != null) && (Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(net,result), result != null)) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,result,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			iVar2 = 0;
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._list = SStack_98._list;
			SStack_80._current = SStack_98._current;
			while( true ) {
				do {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
					x = SStack_80._current;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
						return iVar2;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
				} while (!bVar1);
				if (x == null) break;
				x_00 = (((long)x + 0x30)).klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					this = UnityEngine_Component.get_transform(x);
					item = UnityEngine_Transform.get_position(this);
					bVar1 = Wardraft_Maps_LootRules.OnSpot(item,spot,0.55);
					iVar2 = iVar2 + (uint)bVar1;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private static Vector3 FindOpenGround(MapDefinition map, Vector3 from)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		uint uVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Quaternion_o UVar18;
		UnityEngine_Vector3_o halfExtents;

		fVar10 = from.z;
		fVar7 = from.y;
		fVar11 = from.x;
		uVar4 = 3;
		do {
			iVar5 = 0;
			do {
				auVar1._4_8_ = 0;
				auVar1._0_4_ = (float)iVar5 * 30.0 * 0.017453292;
				uVar8 = 0;
				UVar18 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
				UVar16 = UnityEngine_Quaternion.op_Multiply(UVar18,UnityEngine_Vector3.forwardVector);
				if (map == null) {
					ThrowNullReferenceException(UVar16.x,CONCAT44(uVar8,UVar16.y));
				}
				fVar13 = (map.area).groundY;
				fVar15 = fVar11 + UVar16.x * (float)(int)uVar4;
				fVar14 = fVar10 + UVar16.z * (float)(int)uVar4;
				UVar16.y = fVar13;
				UVar16.x = fVar15;
				UVar16.z = fVar14;
				fVar6 = Wardraft_Maps_PlayableArea.DistanceToWall(&map.area,UVar16);
				if (3.0 <= fVar6) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar9 = (pUVar3.upVector).x;
					fVar12 = (pUVar3.upVector).y;
					fVar6 = (pUVar3.upVector).z;
					UVar18 = UnityEngine_Quaternion.identityQuaternion;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					center.x = fVar15 + fVar9 * 0.6;
					center.y = fVar13 + fVar12 * 0.6;
					center.z = fVar14 + fVar6 * 0.6;
					halfExtents.z = 0.8;
					halfExtents.x = 0.8;
					halfExtents.y = 0.55;
					bVar2 = UnityEngine_Physics.CheckBox(center,halfExtents,UVar18,-1,1);
					if (!bVar2) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar11 = fVar15 + (pUVar3.upVector).x * 0.15;
						fVar7 = fVar13 + (pUVar3.upVector).y * 0.15;
						fVar10 = fVar14 + (pUVar3.upVector).z * 0.15;
						goto LAB_02b84a70;
					}
				}
				iVar5 = iVar5 + 1;
			} while (iVar5 != 0xc);
			bVar2 = 0x1b < uVar4;
			uVar4 = uVar4 + 2;
			if (bVar2) {
		LAB_02b84a70:
				UVar17.y = fVar7;
				UVar17.x = fVar11;
				UVar17.z = fVar10;
				return UVar17;
			}
		} while( true );
	}

	[IteratorStateMachine(typeof(WinterMapSelfTest.<EscapeChecks>d__45))]
	private IEnumerator EscapeChecks(MapDefinition map)
	{
		Wardraft_Dev_WinterMapSelfTest__EscapeChecks_d__45_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WinterMapSelfTest_<EscapeChecks>d__45_TypeInfo);
		Wardraft_Dev_WinterMapSelfTest_<EscapeChecks>d__45.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.map = map;
			func_0x026009b8(&__this_00.map,map);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_WinterMapSelfTest._LastReport_k__BackingField;
		*ppSVar4 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	internal static Vector2 <V5Checks>g__C|32_2(MapBuildingInfo i)
	{
		UnityEngine_Vector2_o UVar1;

		if (i != null) {
			UVar1.x = ((i.min).x + (i.max).x) * 0.5;
			UVar1.y = ((i.min).y + (i.max).y) * 0.5;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static bool <PlaytestFixChecks>g__Simple|39_14(string s)
	{
		bool bVar1;
		System_Func_char__bool__o *this;
		System_String_array *source;
		Wardraft_Dev_WinterMapSelfTest___c_StaticFields *pWVar2;
		System_Func_string__bool__o *__this_00;
		Wardraft_Dev_WinterMapSelfTest___c_o *object;

		bVar1 = System_String.IsNullOrEmpty(s);
		if (!bVar1) {
			if (s._stringLength < 0x15) {
				this = func_0x02600c80(System_Func<char,_bool>_TypeInfo);
				System_Func<char,_bool>.ctor(this,0x0,(longlong)Method_System_Char_IsDigit__, 0x0);
				bVar1 = System_Linq_Enumerable.Any<char>(s, this, Method_System_Linq_Enumerable_Any<char>__);
				if (!bVar1) {
					source = System_String.Split(s,0x20,0);
					if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
					}
					__this_00 = Wardraft_Dev_WinterMapSelfTest_<>c.__9__39_20;
					if (__this_00 == null) {
						if ((Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo);
						}
						object = Wardraft_Dev_WinterMapSelfTest_<>c.__9;
						__this_00 =  func_0x02600c80(System_Func<string,_bool>_TypeInfo);
						System_Func<object,_bool>.ctor(__this_00,object, (longlong) Method_Wardraft_Dev_WinterMapSelfTest_<>c_<PlaytestFixChecks>b__39_20__, 0x0);
						pWVar2 = Wardraft_Dev_WinterMapSelfTest_<>c_TypeInfo.static_fields;
						pWVar2.__9__39_20 = __this_00;
						func_0x026009b8(&pWVar2.__9__39_20,__this_00);
					}
					bVar1 = System_Linq_Enumerable.Any<object>(source, __this_00, Method_System_Linq_Enumerable_Any<string>__);
					if (!bVar1) {
						bVar1 = System_String.Contains(s,"_");
						return !bVar1;
					}
				}
			}
		}
		return false;
	}
}

