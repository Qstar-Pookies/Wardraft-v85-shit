// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Environment
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class LowPolyTerrain : MonoBehaviour // TypeDefIndex: 707
{
	// Fields
	public static readonly List<LowPolyTerrain> All; // 0x0
	[Tooltip("Center (X, Z) of the play area. Defaults to where the old floor planes were.")]
	[Header("Play area (kept walkable)")]
	public Vector2 playAreaCenter; // 0x20
	public Vector2 playAreaSize; // 0x28
	[Tooltip("Ground height (Y) of the flat parts. Matches the old plane.")]
	public float baseHeight; // 0x30
	[Tooltip("Max up/down variation inside the play area (m). Keep small so movement feels good.")]
	public float playAreaBumpiness; // 0x34
	[Header("Perfectly flat spot (spawn / gun stand)")]
	public Vector2 flatCenter; // 0x38
	public float flatRadius; // 0x40
	[Tooltip("Distance over which the flat spot blends into the bumps.")]
	public float flatBlend; // 0x44
	[Tooltip("How much higher the ground gets toward the tree line (m).")]
	[Header("Outside the play area")]
	public float edgeRise; // 0x48
	[Tooltip("Distance outside the play area over which the ground rises (m).")]
	public float riseDistance; // 0x4C
	[Tooltip("Hill size out in the forest (m).")]
	public float outerHillHeight; // 0x50
	[Header("Mesh")]
	[Tooltip("How far the ground extends past the play area (m). Must cover the tree band.")]
	public float extendBeyondPlayArea; // 0x54
	[Tooltip("Distance between vertices (m). Bigger = fewer triangles (cheaper), blockier.")]
	public float vertexSpacing; // 0x58
	[Tooltip("Size of the hills. Smaller = wider, gentler hills.")]
	public float noiseScale; // 0x5C
	public int seed; // 0x60
	[Header("Texture")]
	[Tooltip("How many meters one repeat of the ground texture covers. Smaller = finer detail, more visible repetition.")]
	public float textureTileSize; // 0x64
	[Header("Vertex colors (only used by the WARDRAFT/LowPolyLit ground material)")]
	public Color dirtColor; // 0x68
	public Color grassColor; // 0x78
	[Range(0, 1)]
	public float grassAmount; // 0x88

	// Properties
	public Rect PlayAreaRect { get; }
	public Rect MeshRect { get; }

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_List_LowPolyTerrain__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Environment_LowPolyTerrain_array *pWVar7;

		if ((Wardraft_Environment_LowPolyTerrain_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Environment_LowPolyTerrain_TypeInfo,method);
		}
		__this_00 =  Wardraft_Environment_LowPolyTerrain.All;
		if (__this_00 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(__this_00,this,  Method_System_Collections_Generic_List<LowPolyTerrain>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Environment_LowPolyTerrain_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<LowPolyTerrain>_Add__;
			pSVar6 = Wardraft_Environment_LowPolyTerrain.All;
			if (pSVar6 != null) {
				pWVar7 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pWVar7 != null) {
					uVar2 = pSVar6._size;
					if (uVar2 < *(uint *)(pWVar7 + 0x18)) {
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Environment_LowPolyTerrain_o **)pWVar7 = this;
					}
					else {
						uVar2 = pSVar6._size;
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pWVar7 = pSVar6._items;
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Environment_LowPolyTerrain_o **)pWVar7 = this;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)pWVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)pWVar7 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		int index;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Environment_LowPolyTerrain_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Environment_LowPolyTerrain_TypeInfo,method);
		}
		__this_00 =  Wardraft_Environment_LowPolyTerrain.All;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<LowPolyTerrain>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public Rect get_PlayAreaRect()
	{
		UnityEngine_Vector2_o *pUVar1;
		UnityEngine_Rect_o UVar2;

		pUVar1 = &this.playAreaSize;
		UVar2.m_XMin = (this.playAreaCenter).x - pUVar1.x * 0.5;
		UVar2.m_YMin = (this.playAreaCenter).y - (this.playAreaSize).y * 0.5;
		UVar2.m_Width = pUVar1.x;
		UVar2.m_Height = pUVar1.y;
		return UVar2;
	}

	public Rect get_MeshRect()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Rect_o UVar7;

		fVar1 = this.extendBeyondPlayArea;
		fVar5 = (this.playAreaSize).x;
		fVar6 = (this.playAreaSize).y;
		fVar2 = (this.playAreaCenter).x + fVar5 * -0.5;
		fVar3 = (this.playAreaCenter).y + fVar6 * -0.5;
		UVar7.m_XMin = fVar2 - fVar1;
		fVar4 = fVar3 - fVar1;
		UVar7.m_Width = (fVar1 + fVar5 + fVar2) - UVar7.m_XMin;
		UVar7.m_YMin = fVar4;
		UVar7.m_Height = (fVar1 + fVar6 + fVar3) - fVar4;
		return UVar7;
	}

	public float SampleHeight(float x, float z)
	{
		long lVar1;
		uint uVar2;
		long lVar3;
		float *pfVar4;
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

		fVar5 = UnityEngine_Mathf.PerlinNoise(this.noiseScale * x + (float)this.seed * 13.1 + 100.0, this.noiseScale * z + (float)this.seed * 7.7 + 100.0);
		fVar6 = this.noiseScale * 2.7;
		fVar6 = UnityEngine_Mathf.PerlinNoise(fVar6 * x + (float)this.seed * 13.1 + 100.0, fVar6 * z + (float)this.seed * 7.7 + 100.0);
		fVar9 = (this.playAreaCenter).x;
		fVar12 = (this.playAreaCenter).y;
		fVar8 = (this.playAreaSize).x;
		fVar11 = (this.playAreaSize).y;
		lVar1 = func_0x02600adc(float___TypeInfo,3);
		if (lVar1 == 0) {
		LAB_02887b08:
			ThrowNullReferenceException();
		}
		uVar2 = (uint)*(ulong *)(lVar1 + 0x18);
		if (uVar2 != 0) {
			fVar9 = fVar9 - fVar8 * 0.5;
			fVar10 = fVar9 - x;
			*(float *)(lVar1 + 0x20) = fVar10;
			if (2 < uVar2) {
				*(float *)(lVar1 + 0x28) = x - (fVar8 + fVar9);
				if (1 < (int)uVar2) {
					lVar3 = (*(ulong *)(lVar1 + 0x18) & 0xffffffff) - 1;
					pfVar4 = (float *)(lVar1 + 0x24);
					do {
						fVar9 = *pfVar4;
						if (*pfVar4 <= fVar10) {
							fVar9 = fVar10;
						}
						fVar10 = fVar9;
						lVar3 = lVar3 + -1;
						pfVar4 = pfVar4 + 1;
					} while (lVar3 != 0);
				}
				lVar1 = func_0x02600adc(float___TypeInfo,3);
				if (lVar1 == 0) goto LAB_02887b08;
				uVar2 = (uint)*(ulong *)(lVar1 + 0x18);
				if (uVar2 != 0) {
					fVar12 = fVar12 - fVar11 * 0.5;
					fVar9 = fVar12 - z;
					*(float *)(lVar1 + 0x20) = fVar9;
					if (2 < uVar2) {
						*(float *)(lVar1 + 0x28) = z - (fVar11 + fVar12);
						if (1 < (int)uVar2) {
							lVar3 = (*(ulong *)(lVar1 + 0x18) & 0xffffffff) - 1;
							pfVar4 = (float *)(lVar1 + 0x24);
							fVar12 = fVar9;
							do {
								fVar9 = *pfVar4;
								if (*pfVar4 <= fVar12) {
									fVar9 = fVar12;
								}
								lVar3 = lVar3 + -1;
								pfVar4 = pfVar4 + 1;
								fVar12 = fVar9;
							} while (lVar3 != 0);
						}
						fVar8 = this.outerHillHeight;
						fVar12 = this.riseDistance;
						if (this.riseDistance <= 0.01) {
							fVar12 = 0.01;
						}
						fVar12 = SQRT(fVar10 * fVar10 + fVar9 * fVar9) / fVar12;
						fVar9 = fVar12;
						if (1.0 < fVar12) {
							fVar9 = 1.0;
						}
						if (fVar12 < 0.0) {
							fVar9 = 0.0;
						}
						if (fVar9 <= 0.0) {
							fVar9 = 0.0;
						}
						fVar15 = this.baseHeight;
						fVar10 = this.playAreaBumpiness;
						fVar13 = this.edgeRise;
						fVar11 = (this.flatCenter).x;
						fVar12 = (this.flatCenter).y;
						fVar9 = fVar9 * fVar9 * 3.0 - fVar9 * fVar9 * (fVar9 + fVar9);
						fVar9 = fVar9 + (1.0 - fVar9) * 0.0;
						fVar11 = x - fVar11;
						fVar12 = z - fVar12;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar7 = this.flatBlend;
						if (this.flatBlend <= 0.01) {
							fVar7 = 0.01;
						}
						fVar14 = fVar9;
						if (1.0 < fVar9) {
							fVar14 = 1.0;
						}
						fVar7 = (SQRT(fVar11 * fVar11 + fVar12 * fVar12) - this.flatRadius) / fVar7;
						if (fVar9 < 0.0) {
							fVar14 = 0.0;
						}
						fVar12 = fVar7;
						if (1.0 < fVar7) {
							fVar12 = 1.0;
						}
						if (fVar7 < 0.0) {
							fVar12 = 0.0;
						}
						if (fVar12 <= 0.0) {
							fVar12 = 0.0;
						}
						fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
						fVar12 = 1.0 - (fVar12 + (1.0 - fVar12) * 0.0);
						fVar5 = fVar13 * fVar9 + fVar15 + ((fVar5 + fVar5 + -1.0 + (fVar6 + fVar6 + -1.0) * 0.35) / 1.35) * (fVar10 + (fVar8 - fVar10) * fVar14);
						if (fVar12 < 0.0) {
							fVar12 = 0.0;
						}
						return fVar5 + (this.baseHeight - fVar5) * fVar12;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public Color SampleColor(float x, float z, float height)
	{
		float fVar1;
		float fVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		float fVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		UnityEngine_Color_o UVar8;

		fVar1 = UnityEngine_Mathf.PerlinNoise(x * 0.08 + (float)this.seed * 3.3,z * 0.08 + (float)this.seed * -5.1);
		fVar2 = (fVar1 - (1.0 - this.grassAmount)) * 4.0 + 0.5;
		fVar1 = fVar2;
		if (1.0 < fVar2) {
			fVar1 = 1.0;
		}
		if (fVar2 < 0.0) {
			fVar1 = 0.0;
		}
		if (fVar1 <= 0.0) {
			fVar1 = 0.0;
		}
		fVar2 = fVar1 * fVar1 * 3.0 - fVar1 * fVar1 * (fVar1 + fVar1);
		uVar3 = (this.dirtColor).r;
		uVar4 = (this.dirtColor).g;
		uVar6 = (this.grassColor).r;
		uVar7 = (this.grassColor).g;
		fVar2 = fVar2 + (1.0 - fVar2) * 0.0;
		fVar5 = (this.dirtColor).b;
		fVar1 = (height - this.baseHeight) * 0.04 + 1.0;
		if (fVar2 < 0.0) {
			fVar2 = 0.0;
		}
		if (fVar1 < 0.85) {
			fVar1 = 0.85;
		}
		UVar8.r = ((float)uVar3 + ((float)uVar6 - (float)uVar3) * fVar2) * fVar1;
		UVar8.b = fVar1 * (fVar5 + ((this.grassColor).b - fVar5) * fVar2);
		UVar8.g = ((float)uVar4 + ((float)uVar7 - (float)uVar4) * fVar2) * fVar1;
		UVar8.a = 1.0;
		return UVar8;
	}

	private float Noise(float x, float z, float frequency)
	{
		float fVar1;

		fVar1 = this.noiseScale * frequency;
		fVar1 = UnityEngine_Mathf.PerlinNoise(fVar1 * x + (float)this.seed * 13.1 + 100.0, fVar1 * z + (float)this.seed * 7.7 + 100.0);
		return fVar1 + fVar1 + -1.0;
	}

	public void .ctor()
	{
		(this.playAreaSize).x = 56.84;
		(this.playAreaSize).y = 47.34;
		(this.playAreaCenter).x = 4.0;
		(this.playAreaCenter).y = 54.6;
		this.baseHeight = 2.27;
		this.playAreaBumpiness = 0.5;
		(this.flatCenter).x = -9.0;
		(this.flatCenter).y = 43.0;
		this.edgeRise = 5.0;
		this.riseDistance = 40.0;
		this.flatRadius = 10.0;
		this.flatBlend = 10.0;
		this.vertexSpacing = 3.0;
		this.noiseScale = 0.03;
		this.outerHillHeight = 2.5;
		this.extendBeyondPlayArea = 90.0;
		(this.dirtColor).g = 0.21;
		(this.dirtColor).b = 0.2;
		this.textureTileSize = 4.0;
		(this.dirtColor).r = 0.22;
		(this.grassColor).g = 0.33;
		(this.grassColor).b = 0.3;
		*(undefined8 *)&(this.dirtColor).a = 0x3e947ae13f800000;
		this.seed = 7;
		*(undefined8 *)&(this.grassColor).a = 0x3f0ccccd3f800000;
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
		System_Collections_Generic_List_object__o *this;
		Wardraft_Environment_LowPolyTerrain_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<LowPolyTerrain>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<LowPolyTerrain>__ctor__);
		Wardraft_Environment_LowPolyTerrain.All = this;
		pWVar4 = Wardraft_Environment_LowPolyTerrain_TypeInfo.static_fields;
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

