// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public static class BarbedWireFx // TypeDefIndex: 562
{
	// Fields
	[CompilerGenerated]
	private static int <Played>k__BackingField; // 0x0

	// Properties
	public static int Played { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_Played()
	{
		return Wardraft_Maps_BarbedWireFx._Played_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Played(int value)
	{
		Wardraft_Maps_BarbedWireFx._Played_k__BackingField = value;
		return;
	}

	public static void Play(Vector3 point, Vector3 normal)
	{
		int iVar1;
		UnityEngine_Vector3_o direction;
		bool bVar2;
		Wardraft_Maps_BarbedWireSettings_o *pWVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Maps_BarbedWireFx_StaticFields *pWVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o normal_00;

		fVar6 = normal.z;
		fVar7 = normal.y;
		fVar8 = normal.x;
		pWVar3 = Wardraft_Maps_BarbedWireSettings.Get();
		fVar9 = fVar6 * fVar6 + fVar8 * fVar8 + fVar7 * fVar7;
		if (fVar9 <= 0.1) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar8 = (pUVar4.upVector).x;
			fVar7 = (pUVar4.upVector).y;
			fVar6 = (pUVar4.upVector).z;
		}
		else {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar9 = SQRT(fVar9);
			if (fVar9 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar8 = (pUVar4.zeroVector).x;
				fVar7 = (pUVar4.zeroVector).y;
				fVar6 = (pUVar4.zeroVector).z;
			}
			else {
				fVar8 = fVar8 / fVar9;
				fVar7 = fVar7 / fVar9;
				fVar6 = fVar6 / fVar9;
			}
		}
		if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		direction.y = -fVar7;
		direction.x = -fVar8;
		direction.z = -fVar6;
		normal_00.y = fVar7;
		normal_00.x = fVar8;
		normal_00.z = fVar6;
		Wardraft_Combat_BloodPuff.Play(point,normal_00,direction);
		if ((pWVar3 != null) && (pWVar3.cut != null)) {
			bVar2 = Wardraft_Audio_SoundSet.get_IsEmpty(pWVar3.cut);
			if (!bVar2) {
				Wardraft_Audio_SfxPool.Play(pWVar3.cut,point,1.0,1);
			}
			if (pWVar3.scrape != null) {
				bVar2 = Wardraft_Audio_SoundSet.get_IsEmpty(pWVar3.scrape);
				if (!bVar2) {
					Wardraft_Audio_SfxPool.Play(pWVar3.scrape,point,1.0,1);
				}
				pWVar5 = Wardraft_Maps_BarbedWireFx_TypeInfo.static_fields;
				iVar1 = pWVar5._Played_k__BackingField;
				if (cRam0000000005e09a2d == '\0') {
					func_0x02600a0c(&Wardraft_Maps_BarbedWireFx_TypeInfo);
					cRam0000000005e09a2d = '\x01';
					pWVar5 = Wardraft_Maps_BarbedWireFx_TypeInfo.static_fields;
				}
				pWVar5._Played_k__BackingField = iVar1 + 1;
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

