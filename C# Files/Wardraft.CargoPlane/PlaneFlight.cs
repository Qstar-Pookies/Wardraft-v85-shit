// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public class PlaneFlight : MonoBehaviour // TypeDefIndex: 286
{
	// Fields
	[Tooltip("Mountain chunks (their meshes are in strip coordinates: chunk i covers z [i, i+1) x chunkLength).")]
	public Transform[] chunks; // 0x20
	[Tooltip("Per chunk: LOD0 (near), LOD1, LOD2 (far) renderers, flattened: chunk i = [3i, 3i+2].")]
	public Renderer[] lodRenderers; // 0x28
	public float chunkLength; // 0x30
	[Tooltip("One loop of the whole view (s).")]
	public float loopSeconds; // 0x34
	[Tooltip("Chunks whose centre is farther than this from the plane (along Z) are hidden.")]
	public float viewRange; // 0x38
	[Tooltip("Chunk centre distance (m) below which LOD0 / LOD1 show.")]
	public float lod0Distance; // 0x3C
	[Tooltip("Chunk centre distance (m) below which LOD0 / LOD1 show.")]
	public float lod1Distance; // 0x40
	private static readonly int FlightZId; // 0x0
	public static bool HideView; // 0x4

	// Properties
	public float LoopLength { get; }
	public float Speed { get; }

	// Methods

	public float get_LoopLength()
	{
		float fVar1;

		if (this.chunks == null) {
			fVar1 = 0.0;
		}
		else {
			fVar1 = (float)(int)this.chunks.Length;
		}
		return this.chunkLength * fVar1;
	}

	public float get_Speed()
	{
		float fVar1;

		if (this.chunks == null) {
			fVar1 = 0.0;
		}
		else {
			fVar1 = (float)(int)this.chunks.Length;
		}
		return (this.chunkLength * fVar1) / this.loopSeconds;
	}

	private void OnDisable()
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneFlight_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlight_TypeInfo,method);
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneFlight.FlightZId,0.0);
		Wardraft_CargoPlane_PlaneFlight.HideView = false;
		return;
	}

	private void LateUpdate()
	{
		uint uVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		bool bVar4;
		UnityEngine_Renderer_array *pUVar5;
		UnityEngine_Transform_array *pUVar6;
		uint uVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Transform_o *__this_00;
		ulong uVar9;
		int iVar10;
		long lVar11;
		long lVar12;
		double dVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;

		if (this.chunks == null) {
			fVar14 = 0.0;
		}
		else {
			fVar14 = (float)(int)this.chunks.Length;
		}
		fVar14 = this.chunkLength * fVar14;
		if (fVar14 <= 0.0) {
			return;
		}
		dVar13 = UnityEngine_Time.get_timeAsDouble();
		fVar15 = this.loopSeconds;
		dVar13 = (double)FUN_05699bd0(dVar13,(double)fVar15);
		fVar15 = (float)((dVar13 / (double)fVar15) * (double)fVar14);
		if ((Wardraft_CargoPlane_PlaneFlight_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneFlight.FlightZId,fVar15);
		if (Wardraft_CargoPlane_PlaneFlight.HideView == false) {
			pUVar6 = this.chunks;
			if (pUVar6 != null) {
				iVar10 = 0;
				uVar9 = 0;
				do {
					uVar1 = (uint)pUVar6.Length;
					if ((long)(int)uVar1 <= (long)uVar9) {
						return;
					}
					if (uVar1 <= uVar9) goto LAB_02cbdbc0;
					__this_00 = pUVar6[uVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar3) {
						fVar16 = fVar14 * 0.5 + (this.chunkLength * (float)(int)uVar9 - fVar15);
						fVar16 = fVar16 - fVar14 * (float)(int)(fVar16 / fVar14);
						fVar17 = fVar14;
						if (fVar16 <= fVar14) {
							fVar17 = fVar16;
						}
						if (fVar16 < 0.0) {
							fVar17 = 0.0;
						}
						fVar17 = fVar17 - fVar14 * 0.5;
						fVar16 = ABS(this.chunkLength * 0.5 + fVar17);
						if (this.viewRange <= fVar16) {
							bVar3 = true;
							lVar11 = 0xffffffff;
						}
						else if (this.lod0Distance <= fVar16) {
							bVar3 = false;
							if (this.lod1Distance <= fVar16) {
								lVar11 = 2;
							}
							else {
								lVar11 = 1;
								bVar3 = false;
							}
						}
						else {
							lVar11 = 0;
							bVar3 = false;
						}
						lVar12 = 0;
						do {
							pUVar5 = this.lodRenderers;
							if (pUVar5 == null) {
		LAB_02cbdac8:
								pUVar8 = 0x0;
							}
							else {
								uVar1 = (uint)pUVar5.Length;
								uVar7 = iVar10 + (int)lVar12;
								if ((int)uVar1 <= (int)uVar7) goto LAB_02cbdac8;
								if (uVar1 <= uVar7) goto LAB_02cbdbc0;
								pUVar8 = pUVar5[(int)uVar7];
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (bVar4) {
								if (pUVar8 == null) goto LAB_02cbdbbc;
								bVar4 = UnityEngine_Renderer.get_enabled(pUVar8);
								if ((lVar11 == lVar12) != bVar4) {
									UnityEngine_Renderer.set_enabled(pUVar8,lVar11 == lVar12);
								}
							}
							lVar12 = lVar12 + 1;
						} while (lVar12 != 3);
						if (!bVar3) {
							if (__this_00 == null) break;
							auVar2._4_8_ = 0;
							auVar2._0_4_ = fVar17 - this.chunkLength * (float)(int)uVar9;
							UnityEngine_Transform.set_localPosition(__this_00,(UnityEngine_Vector3_o)(auVar2 << 0x40));
						}
					}
					pUVar6 = this.chunks;
					uVar9 = uVar9 + 1;
					iVar10 = iVar10 + 3;
				} while (pUVar6 != null);
			}
		}
		else {
			pUVar5 = this.lodRenderers;
			if (pUVar5 == null) {
				return;
			}
			uVar9 = 0;
			do {
				uVar1 = (uint)pUVar5.Length;
				if ((long)(int)uVar1 <= (long)uVar9) {
					return;
				}
				if (uVar1 <= uVar9) {
		LAB_02cbdbc0:
					ThrowIndexOutOfRangeException();
				}
				pUVar8 = pUVar5[uVar9];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
				if (bVar3) {
					if (pUVar8 == null) break;
					bVar3 = UnityEngine_Renderer.get_enabled(pUVar8);
					if (bVar3) {
						UnityEngine_Renderer.set_enabled(pUVar8,false);
					}
				}
				pUVar5 = this.lodRenderers;
				uVar9 = uVar9 + 1;
			} while (pUVar5 != null);
		}
		LAB_02cbdbbc:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.lod1Distance = 4000.0;
		this.viewRange = 6200.0;
		this.lod0Distance = 2300.0;
		this.chunkLength = 1500.0;
		this.loopSeconds = 300.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_PlaneFlightZ");
		Wardraft_CargoPlane_PlaneFlight.FlightZId = iVar1;
		return;
	}
}

