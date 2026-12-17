// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Environment
[ExecuteAlways]
public class TreeRingPlacer : MonoBehaviour // TypeDefIndex: 710
{
	// Fields
	[Tooltip("Ground to place trees on (also defines the play area).")]
	[Header("Where")]
	public LowPolyTerrain terrain; // 0x20
	[Tooltip("Gap between the play area edge and the first trees (m).")]
	public float innerMargin; // 0x28
	[Tooltip("How deep the forest band is, out into the fog (m).")]
	public float bandWidth; // 0x2C
	[Header("How many")]
	public GameObject treePrefab; // 0x30
	[Tooltip("Total number of trees. More = denser forest, more GPU cost.")]
	public int treeCount; // 0x38
	[Range(0, 1)]
	[Tooltip("0 = perfect grid, 1 = fully random.")]
	public float randomness; // 0x3C
	public int seed; // 0x40
	[Header("Variation")]
	public Vector2 scaleRange; // 0x44
	[Tooltip("Extra random height stretch on top of scale.")]
	public Vector2 heightStretchRange; // 0x4C
	[Tooltip("Random lean in degrees.")]
	public float maxTilt; // 0x54
	[Tooltip("How far trunks go into the ground so none float on slopes (m).")]
	public float sinkIntoGround; // 0x58
	[Header("Color")]
	public Color baseColor; // 0x5C
	[Range(0, 0.1)]
	public float hueVariation; // 0x6C
	[Range(0, 0.5)]
	public float saturationVariation; // 0x70
	[Range(0, 0.5)]
	public float brightnessVariation; // 0x74
	[SerializeField]
	[HideInInspector]
	private List<Renderer> treeRenderers; // 0x78
	[HideInInspector]
	[SerializeField]
	private List<Color> treeColors; // 0x80
	private static readonly int ColorId; // 0x0

	// Methods

	private void OnEnable()
	{
		int nameID;
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		System_Collections_Generic_List_Renderer__o *__this_01;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		int index;
		UnityEngine_Color_o value;

		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		__this_01 = this.treeRenderers;
		if (__this_01 != null) {
			index = 0;
			do {
				if (__this_01._size <= index) {
					return;
				}
				if (this.treeColors == null) break;
				if (this.treeColors._size <= index) {
					return;
				}
				x =  System_Collections_Generic_List<object>.get_Item(__this_01,index,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((Wardraft_Environment_TreeRingPlacer_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (this.treeColors == null) break;
					nameID = Wardraft_Environment_TreeRingPlacer.ColorId;
					value = System_Collections_Generic_List<Color>.get_Item(this.treeColors,index,  Method_System_Collections_Generic_List<Color>_get_Item__);
					if ((__this_00 == null) || (UnityEngine_MaterialPropertyBlock.SetColor(__this_00,nameID,value), x == null)) break;
					UnityEngine_Renderer.SetPropertyBlock(x,__this_00);
				}
				__this_01 = this.treeRenderers;
				index = index + 1;
			} while (__this_01 != null);
		}
		ThrowNullReferenceException();
	}

	public void SetTrees(List<Renderer> renderers, List<Color> colors)
	{
		int nameID;
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		System_Collections_Generic_List_Renderer__o *__this_01;
		UnityEngine_Object_o *x;
		int index;
		UnityEngine_Color_o value;

		this.treeRenderers = renderers;
		func_0x026009b8();
		this.treeColors = colors;
		func_0x026009b8(&this.treeColors,colors);
		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		__this_01 = this.treeRenderers;
		if (__this_01 != null) {
			index = 0;
			do {
				if (__this_01._size <= index) {
					return;
				}
				if (this.treeColors == null) break;
				if (this.treeColors._size <= index) {
					return;
				}
				x =  System_Collections_Generic_List<object>.get_Item(__this_01,index,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((Wardraft_Environment_TreeRingPlacer_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (this.treeColors == null) break;
					nameID = Wardraft_Environment_TreeRingPlacer.ColorId;
					value = System_Collections_Generic_List<Color>.get_Item(this.treeColors,index,  Method_System_Collections_Generic_List<Color>_get_Item__);
					if ((__this_00 == null) || (UnityEngine_MaterialPropertyBlock.SetColor(__this_00,nameID,value), x == null)) break;
					UnityEngine_Renderer.SetPropertyBlock(x,__this_00);
				}
				__this_01 = this.treeRenderers;
				index = index + 1;
			} while (__this_01 != null);
		}
		ThrowNullReferenceException();
	}

	public void ApplyColors()
	{
		int nameID;
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		System_Collections_Generic_List_Renderer__o *__this_01;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		int index;
		UnityEngine_Color_o value;

		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		__this_01 = this.treeRenderers;
		if (__this_01 != null) {
			index = 0;
			do {
				if (__this_01._size <= index) {
					return;
				}
				if (this.treeColors == null) break;
				if (this.treeColors._size <= index) {
					return;
				}
				x =  System_Collections_Generic_List<object>.get_Item(__this_01,index,  Method_System_Collections_Generic_List<Renderer>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((Wardraft_Environment_TreeRingPlacer_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (this.treeColors == null) break;
					nameID = Wardraft_Environment_TreeRingPlacer.ColorId;
					value = System_Collections_Generic_List<Color>.get_Item(this.treeColors,index,  Method_System_Collections_Generic_List<Color>_get_Item__);
					if ((__this_00 == null) || (UnityEngine_MaterialPropertyBlock.SetColor(__this_00,nameID,value), x == null)) break;
					UnityEngine_Renderer.SetPropertyBlock(x,__this_00);
				}
				__this_01 = this.treeRenderers;
				index = index + 1;
			} while (__this_01 != null);
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Renderer__o *__this_00;
		System_Collections_Generic_List_Color__o *__this_01;
		MethodInfo *extraout_x1;

		this.innerMargin = 3.0;
		this.bandWidth = 60.0;
		this.treeCount = 0x44c;
		this.randomness = 0.9;
		(this.baseColor).r = 0.13;
		(this.baseColor).g = 0.18;
		this.maxTilt = 3.0;
		this.sinkIntoGround = 0.3;
		(this.heightStretchRange).y = 1.25;
		*(undefined8 *)&(this.scaleRange).y = 0x3f59999a3faccccd;
		this.seed = 0x3039;
		(this.scaleRange).x = 0.75;
		this.hueVariation = 0.025;
		this.saturationVariation = 0.2;
		(this.baseColor).b = 0.15;
		(this.baseColor).a = 1.0;
		this.brightnessVariation = 0.25;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Renderer>__ctor__);
		this.treeRenderers = __this_00;
		func_0x026009b8(&this.treeRenderers,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<Color>_TypeInfo);
		System_Collections_Generic_List<Color>.ctor(__this_01,Method_System_Collections_Generic_List<Color>__ctor__);
		this.treeColors = __this_01;
		func_0x026009b8(&this.treeColors,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Color");
		Wardraft_Environment_TreeRingPlacer.ColorId = iVar1;
		return;
	}
}

