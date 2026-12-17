// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public sealed class ScopeAimFilter // TypeDefIndex: 145
{
	// Fields
	private Quaternion filtered; // 0x10
	private Quaternion lastRaw; // 0x20
	private float speed; // 0x30
	private bool initialized; // 0x34

	// Properties
	public bool Initialized { get; }
	public Quaternion Value { get; }

	// Methods

	public bool get_Initialized()
	{
		return this.initialized;
	}

	public Quaternion get_Value()
	{
		return this.filtered;
	}

	public void Reset()
	{
		this.initialized = false;
		this.speed = 0.0;
		return;
	}

	private static float Alpha(float cutoffHz, float dt)
	{
		if (cutoffHz <= 0.001) {
			cutoffHz = 0.001;
		}
		if (dt <= 1e-05) {
			dt = 1e-05;
		}
		return 1.0 / ((1.0 / (cutoffHz * 6.2831855)) / dt + 1.0);
	}

	public Quaternion Step(Quaternion raw, float dt, float minCutoff, float beta, float derivativeCutoff, float maxLagDeg)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar8;
		UnityEngine_Quaternion_o UVar9;
		float fVar7;

		fVar8 = raw.w;
		fVar6 = raw.z;
		fVar4 = raw.y;
		fVar3 = raw.x;
		if ((dt <= 0.0) || (this.initialized == false)) {
			if (this.initialized == false) {
				(this.filtered).x = fVar3;
				(this.filtered).y = fVar4;
				(this.filtered).z = fVar6;
				(this.filtered).w = fVar8;
				(this.lastRaw).x = fVar3;
				(this.lastRaw).y = fVar4;
				(this.lastRaw).z = fVar6;
				(this.lastRaw).w = fVar8;
				this.speed = 0.0;
				this.initialized = true;
				fVar1 = fVar3;
				fVar5 = fVar4;
				fVar7 = fVar6;
				fVar2 = fVar8;
			}
			else {
				fVar1 = (this.filtered).x;
				fVar5 = (this.filtered).y;
				fVar7 = (this.filtered).z;
				fVar2 = (this.filtered).w;
			}
		}
		else {
			fVar1 = (float)NEON_fminnm(ABS(fVar8 * (this.lastRaw).w + fVar6 * (this.lastRaw).z + fVar3 * (this.lastRaw).x + fVar4 * (this.lastRaw).y), 0x3f800000);
			fVar5 = 0.0;
			if (fVar1 <= 0.999999) {
				fVar1 = (float)func_0x05699b20();
				fVar5 = (fVar1 + fVar1) * 57.29578;
			}
			if (derivativeCutoff <= 0.001) {
				derivativeCutoff = 0.001;
			}
			fVar1 = dt;
			if (dt <= 1e-05) {
				fVar1 = 1e-05;
			}
			fVar2 = 1.0 / ((1.0 / (derivativeCutoff * 6.2831855)) / fVar1 + 1.0);
			fVar7 = fVar2;
			if (1.0 < fVar2) {
				fVar7 = 1.0;
			}
			if (fVar2 < 0.0) {
				fVar7 = 0.0;
			}
			fVar5 = this.speed + fVar7 * (fVar5 / dt - this.speed);
			this.speed = fVar5;
			UVar9 = this.filtered;
			(this.lastRaw).x = fVar3;
			(this.lastRaw).y = fVar4;
			(this.lastRaw).z = fVar6;
			(this.lastRaw).w = fVar8;
			UVar9 = UnityEngine_Quaternion.Slerp(UVar9,raw, 1.0 / ((1.0 / ((fVar5 * beta + minCutoff) * 6.2831855)) / fVar1 + 1.0));
			fVar2 = UVar9.w;
			fVar7 = UVar9.z;
			fVar5 = UVar9.y;
			fVar1 = UVar9.x;
			(this.filtered).x = fVar1;
			(this.filtered).y = fVar5;
			(this.filtered).z = fVar7;
			(this.filtered).w = fVar2;
			if (0.0 <= maxLagDeg) {
				fVar3 = (float)NEON_fminnm(ABS(fVar8 * fVar2 + fVar6 * fVar7 + fVar3 * fVar1 + fVar4 * fVar5), 0x3f800000);
				if (0.999999 < fVar3) {
					if (0.0 <= maxLagDeg) goto LAB_028cb10c;
				}
				else {
					fVar3 = (float)func_0x05699b20();
					fVar3 = (fVar3 + fVar3) * 57.29578;
					if (fVar3 <= maxLagDeg) goto LAB_028cb10c;
					if (fVar3 != 0.0) {
						fVar3 = maxLagDeg / fVar3;
						if (1.0 < fVar3) {
							fVar3 = 1.0;
						}
						UVar9 = UnityEngine_Quaternion.SlerpUnclamped(raw,UVar9,fVar3);
						fVar2 = UVar9.w;
						fVar7 = UVar9.z;
						fVar5 = UVar9.y;
						fVar1 = UVar9.x;
					}
				}
				(this.filtered).x = fVar1;
				(this.filtered).y = fVar5;
				(this.filtered).z = fVar7;
				(this.filtered).w = fVar2;
			}
		}
		LAB_028cb10c:
		UVar9.y = fVar5;
		UVar9.x = fVar1;
		UVar9.w = fVar2;
		UVar9.z = fVar7;
		return UVar9;
	}

	public void .ctor()
	{
		return;
	}
}

