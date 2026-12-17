// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public static class BoundaryZoneRule // TypeDefIndex: 566
{
	// Fields
	public const float nearWall = 0.45;
	public const float pushIn = 0.8;
	public const float maxOutside = 3;
	public const float belowTop = 0.4;

	// Methods

	public static bool Resolve(PlayableArea a, float wallTopY, Vector3 head, out Vector3 inside)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		fVar6 = head.z;
		fVar5 = head.x;
		inside.x = fVar5;
		inside.y = head.y;
		inside.z = fVar6;
		if (head.y < wallTopY + -0.4) {
			bVar1 = false;
		}
		else {
			fVar2 = Wardraft_Maps_PlayableArea.DistanceToWall(a,head);
			bVar1 = false;
			if ((fVar2 < 0.45) && (-3.0 <= fVar2)) {
				fVar3 = Wardraft_Maps_PlayableArea.get_MinX(a);
				fVar4 = Wardraft_Maps_PlayableArea.get_MaxX(a);
				fVar2 = fVar4 + -0.8;
				if (fVar5 <= fVar4 + -0.8) {
					fVar2 = fVar5;
				}
				if (fVar5 < fVar3 + 0.8) {
					fVar2 = fVar3 + 0.8;
				}
				inside.x = fVar2;
				fVar2 = Wardraft_Maps_PlayableArea.get_MinZ(a);
				fVar3 = Wardraft_Maps_PlayableArea.get_MaxZ(a);
				fVar5 = fVar3 + -0.8;
				if (fVar6 <= fVar3 + -0.8) {
					fVar5 = fVar6;
				}
				if (fVar6 < fVar2 + 0.8) {
					fVar5 = fVar2 + 0.8;
				}
				bVar1 = true;
				inside.z = fVar5;
			}
		}
		return bVar1;
	}
}

