// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Interaction
[DisallowMultipleComponent]
public class ItemMassPart : MonoBehaviour // TypeDefIndex: 682
{
	// Fields
	[Tooltip("Relative density of this part's collider box (1 = steel barrel / slide, 0.3 = polymer stock).")]
	public float density; // 0x20
	[Tooltip("> 0: this part weighs exactly this many kg (e.g. a seated magazine).")]
	public float fixedMass; // 0x24

	// Methods

	public void .ctor()
	{
		this.density = 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

