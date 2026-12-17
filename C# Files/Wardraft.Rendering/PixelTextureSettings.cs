// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class PixelTextureSettings.Original // TypeDefIndex: 199
{
	// Fields
	public string texturePath; // 0x10
	[TextArea]
	public string metaText; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Rendering
[CreateAssetMenu(menuName = "WARDRAFT/Pixel Texture Settings")]
public class PixelTextureSettings : ScriptableObject // TypeDefIndex: 200
{
	// Fields
	[Tooltip("ON = map textures pixelated (lower res + point filter). OFF = the original look. Then run Tools > WARDRAFT > Map > Pixel Textures: Apply Setting.")]
	public bool pixelTextures; // 0x18
	[Tooltip("Effective resolution = the original x this (0.5 = half). Lower = bigger texels.")]
	[Range(0.125, 1)]
	public float resolutionScale; // 0x1C
	[Tooltip("Filtering while ON. 2026-11-11: Trilinear (+ the texture's own aniso) and the map shader's pixel-art sampling (_PixelSnap, set by the tool) gives the SAME crisp texels up close without Point's mip popping (surfaces changed look as the head moved). Point = the old hard look.")]
	public FilterMode filterMode; // 0x20
	[Tooltip("Textures smaller than this (px) are left alone (tiny solid-colour swatches).")]
	public int minSize; // 0x24
	[Tooltip("Materials in these folders whose shader is Shader Name are the map's surfaces.")]
	public List<string> materialFolders; // 0x28
	public string shaderName; // 0x30
	[Tooltip("Texture slots that are colour detail (pixelated). Masks / noise (_NoiseTex, _PathTex) stay smooth.")]
	public List<string> textureProperties; // 0x38
	[Tooltip("Written by the tool: the untouched .meta of every pixelated texture (restored exactly on OFF).")]
	public List<PixelTextureSettings.Original> originals; // 0x40
	public bool applied; // 0x48

	// Methods

	public void .ctor()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_String_o *pSVar3;
		System_Collections_Generic_List_string__o *pSVar4;
		System_Collections_Generic_List_PixelTextureSettings_Original__o *__this_00;
		MethodInfo *extraout_x1;
		System_String_array *pSVar5;

		this.pixelTextures = true;
		this.resolutionScale = 0.5;
		this.filterMode = 2;
		this.minSize = 0x40;
		pSVar4 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar4, Method_System_Collections_Generic_List<string>__ctor__);
		pSVar3 = "Assets/Art/Maps/Winter/Materials";
		pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
		if (pSVar4 != null) {
			pSVar5 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pSVar5 != null) {
				uVar1 = pSVar4._size;
				if (uVar1 < (uint)pSVar5.Length) {
					pSVar4._size = uVar1 + 1;
					pSVar5[(int)uVar1] = pSVar3;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar4,pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				this.materialFolders = pSVar4;
				func_0x026009b8(&this.materialFolders,pSVar4);
				this.shaderName = "WARDRAFT/WinterSurface";
				func_0x026009b8();
				pSVar4 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar4, Method_System_Collections_Generic_List<string>__ctor__);
				pSVar3 = "_MainTex";
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar4 != null) {
					pSVar5 = pSVar4._items;
					pSVar4._version = pSVar4._version + 1;
					if (pSVar5 != null) {
						uVar1 = pSVar4._size;
						if (uVar1 < (uint)pSVar5.Length) {
							pSVar4._size = uVar1 + 1;
							pSVar5[(int)uVar1] = pSVar3;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar4,pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pSVar3 = "_DetailTex";
						pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
						pSVar5 = pSVar4._items;
						pSVar4._version = pSVar4._version + 1;
						if (pSVar5 != null) {
							uVar1 = pSVar4._size;
							if (uVar1 < (uint)pSVar5.Length) {
								pSVar4._size = uVar1 + 1;
								pSVar5[(int)uVar1] = pSVar3;
								func_0x026009b8();
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar4,pSVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							this.textureProperties = pSVar4;
							func_0x026009b8(&this.textureProperties,pSVar4);
							__this_00 =  func_0x02600c80(System_Collections_Generic_List<PixelTextureSettings_Original>_TypeInfo);
							System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<PixelTextureSettings_Original>__ctor__);
							this.originals = __this_00;
							func_0x026009b8(&this.originals,__this_00);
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
				}
			}
		}
		ThrowNullReferenceException();
	}
}

