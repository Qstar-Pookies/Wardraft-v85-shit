// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[CreateAssetMenu(menuName = "WARDRAFT/Muzzle Check Settings", fileName = "MuzzleCheckSettings")]
public class MuzzleCheckSettings : ScriptableObject // TypeDefIndex: 137
{
	// Fields
	public const string ResourcePath = "MuzzleCheckSettings";
	[Tooltip("Where the RIGHT shoulder is, relative to the head (meters; X right, Y up, Z forward). Only the head's left/right turn is used, so looking up or down doesn't move the shoulder. The left hand uses the mirrored value (X flipped). The check line starts here, so blind-firing around a corner works.")]
	[Header("Shoulder estimate")]
	public Vector3 rightShoulderOffset; // 0x18
	[Header("Checks")]
	[Tooltip("Radius of the 'is the muzzle inside something' check (meters). Bigger = stricter near walls (a muzzle pressed flat against a wall gets blocked). Keep it small.")]
	[Range(0.001, 0.05)]
	public float muzzleCheckRadius; // 0x24
	[Tooltip("Only colliders on these layers can block a shot: the solid world (walls, floor, terrain, props). Never include Grabbable, Debris, the hand layers or player hitboxes.")]
	public LayerMask worldLayers; // 0x28
	[Tooltip("Editor / dev builds only: draw the last shot's check lines (green = clear, red = blocked). Can also be toggled by clicking the RIGHT thumbstick.")]
	[Header("Debug")]
	public bool showDebug; // 0x2C
	[Tooltip("Editor / dev builds only: click the RIGHT thumbstick to toggle the debug lines.")]
	public bool toggleDebugWithRightStick; // 0x2D
	private static MuzzleCheckSettings cached; // 0x0

	// Methods

	public static MuzzleCheckSettings Get()
	{
		bool bVar1;
		Wardraft_Weapons_MuzzleCheckSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_MuzzleCheckSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("MuzzleCheckSettings",  Method_UnityEngine_Resources_Load<MuzzleCheckSettings>__);
			Wardraft_Weapons_MuzzleCheckSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_MuzzleCheckSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_MuzzleCheckSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<MuzzleCheckSettings>__);
				Wardraft_Weapons_MuzzleCheckSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_MuzzleCheckSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_MuzzleCheckSettings.cached;
	}

	public void .ctor()
	{
		UnityEngine_LayerMask_o UVar1;

		*(undefined8 *)&(this.rightShoulderOffset).z = 0x3c23d70a00000000;
		(this.rightShoulderOffset).x = 0.18;
		(this.rightShoulderOffset).y = -0.22;
		UVar1 = UnityEngine_LayerMask.op_Implicit(1);
		(this.worldLayers).m_Mask = UVar1.m_Mask;
		this.toggleDebugWithRightStick = true;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

