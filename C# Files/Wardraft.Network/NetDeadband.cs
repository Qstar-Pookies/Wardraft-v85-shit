// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public static class NetDeadband // TypeDefIndex: 444
{
	// Fields
	public const float PoseMeters = 0.0009;
	public const float PoseDegrees = 0.09;
	public const float HoldMeters = 0.0002;
	public const float HoldDegrees = 0.02;
	public const int FingerSteps = 2;

	// Methods

	public static float AngleDeg(Quaternion a, Quaternion b)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Quaternion_o UVar11;

		fVar10 = b.w;
		fVar9 = b.z;
		fVar8 = b.y;
		fVar7 = b.x;
		UVar11 = UnityEngine_Quaternion.Inverse(a);
		fVar5 = UVar11.w;
		fVar3 = UVar11.z;
		fVar2 = UVar11.y;
		fVar1 = UVar11.x;
		fVar6 = (fVar9 * fVar2 + fVar7 * fVar5 + fVar10 * fVar1) - fVar8 * fVar3;
		fVar4 = (fVar7 * fVar3 + fVar8 * fVar5 + fVar10 * fVar2) - fVar9 * fVar1;
		fVar1 = (fVar8 * fVar1 + fVar9 * fVar5 + fVar10 * fVar3) - fVar7 * fVar2;
		fVar1 = SQRT(fVar1 * fVar1 + fVar6 * fVar6 + fVar4 * fVar4);
		if (1.0 < fVar1) {
			fVar1 = 1.0;
		}
		fVar1 = (float)func_0x05699bc0(fVar1);
		return (fVar1 + fVar1) * 57.29578;
	}

	public static bool Moved(Vector3 pa, Quaternion qa, Vector3 pb, Quaternion qb, float meters, float degrees)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar2 = pa.x - pb.x;
		fVar3 = pa.y - pb.y;
		fVar4 = pa.z - pb.z;
		if (meters * meters < fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3) {
			bVar1 = true;
		}
		else {
			fVar2 = Wardraft_Network_NetDeadband.AngleDeg(qa,qb,method);
			bVar1 = degrees < fVar2;
		}
		return bVar1;
	}

	public static bool PoseMoved(Vector3 sentPos, Quaternion sentRot, Vector3 pos, Quaternion rot)
	{
		bool bVar1;

		bVar1 = Wardraft_Network_NetDeadband.Moved(sentPos,sentRot,pos,rot,0.0009,0.09,method);
		return bVar1;
	}

	public static bool HoldChanged(byte sentAnchor, Vector3 sentPos, Quaternion sentRot, byte anchor, Vector3 pos, Quaternion rot)
	{
		bool bVar1;

		if (sentAnchor != anchor) {
			return true;
		}
		if (sentAnchor != 0) {
			bVar1 = Wardraft_Network_NetDeadband.Moved(sentPos,sentRot,pos,rot,0.0002,0.02,(ulong)sentAnchor);
			return bVar1;
		}
		return false;
	}

	public static bool FingersChanged(long sent, long now)
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		ulong uVar4;
		uint uVar5;
		ulong uVar6;

		bVar3 = true;
		if ((ulong)(now ^ sent) >> 0x30 == 0) {
			uVar4 = 0;
			do {
				uVar1 = (uint)(sent >> (uVar4 & 0x3f)) & 0xff;
				uVar6 = now >> (uVar4 & 0x3f);
				uVar5 = (uint)uVar6;
				if (uVar1 != (uVar5 & 0xff)) {
					uVar1 = uVar1 - (uVar5 & 0xff);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar2 = -uVar1;
					if (-1 < (int)uVar1) {
						uVar2 = uVar1;
					}
					if (1 < uVar2) {
						return true;
					}
					if ((uVar6 & 0xff) == 0) {
						return true;
					}
					if ((uVar5 & 0xff) == 0xff) {
						return true;
					}
				}
				uVar4 = uVar4 + 8;
			} while (uVar4 != 0x30);
			bVar3 = false;
		}
		return bVar3;
	}
}

