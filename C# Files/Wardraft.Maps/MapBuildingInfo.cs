// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class MapBuildingInfo : MonoBehaviour // TypeDefIndex: 607
{
	// Fields
	public BuildingPurpose purpose; // 0x20
	[Tooltip("Footprint min / max (map-local x, z).")]
	public Vector2 min; // 0x24
	[Tooltip("Footprint min / max (map-local x, z).")]
	public Vector2 max; // 0x2C
	[Tooltip("Highest point above the ground (ridge / parapet / roof).")]
	public float topHeight; // 0x34
	[Tooltip("Simple, unique name shown to players (signs, callouts). 2026-11-09: no letters / numbers in it.")]
	public string displayName; // 0x38

	// Methods

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

