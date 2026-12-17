// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
[CreateAssetMenu(menuName = "WARDRAFT/Gore Pack SKU", fileName = "GorePackSku")]
public class GorePackSku : ScriptableObject // TypeDefIndex: 1967
{
	// Fields
	public string sku; // 0x18
	public string displayName; // 0x20
	public string priceText; // 0x28
	[Tooltip("Content version of the pack (owners get every version).")]
	public int contentVersion; // 0x30
	[TextArea]
	public string contents; // 0x38
	private static GorePackSku cached; // 0x0

	// Methods

	public static GorePackSku Get()
	{
		bool bVar1;
		Wardraft_Arsenal_GorePackSku_o *pWVar2;

		pWVar2 = Wardraft_Arsenal_GorePackSku.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("GorePackSku", Method_UnityEngine_Resources_Load<GorePackSku>__);
			Wardraft_Arsenal_GorePackSku.cached = pWVar2;
			func_0x026009b8(Wardraft_Arsenal_GorePackSku_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Arsenal_GorePackSku.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<GorePackSku>__);
				Wardraft_Arsenal_GorePackSku.cached = pWVar2;
				func_0x026009b8(Wardraft_Arsenal_GorePackSku_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Arsenal_GorePackSku.cached;
	}

	public void .ctor()
	{
		this.sku = "gore_bundle";
		func_0x026009b8();
		this.displayName = "GORE BUNDLE";
		func_0x026009b8();
		this.priceText = "$1.99";
		func_0x026009b8();
		this.contentVersion = 1;
		this.contents = "v1: location-based head gore (regions, insides, gibs, blood, decapitation)";
		func_0x026009b8();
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

