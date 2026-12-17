// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct UnitySourceGeneratedAssemblyMonoScriptTypes_v1.MonoScriptData // TypeDefIndex: 23
{
	// Fields
	public byte[] FilePathsData; // 0x0
	public byte[] TypesData; // 0x8
	public int TotalTypes; // 0x10
	public int TotalFiles; // 0x14
	public bool IsEditorOnly; // 0x18
}

// Namespace: 
[EditorBrowsable(1)]
[CompilerGenerated]
[GeneratedCode("Unity.MonoScriptGenerator.MonoScriptInfoGenerator", null)]
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1 // TypeDefIndex: 24
{
	// Methods

	private static UnitySourceGeneratedAssemblyMonoScriptTypes_v1.MonoScriptData Get()
	{
		System_Byte_array *pSVar1;
		System_Byte_array *pSStack_50;
		System_Byte_array *pSStack_48;
		undefined8 uStack_40;
		ulong uStack_38;

		pSStack_48 = 0x0;
		uStack_40 = 0;
		uStack_38 = 0;
		pSVar1 = func_0x02600adc(byte___TypeInfo,0x77c7);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar1, _Field_<PrivateImplementationDetails>_29325A1C3416FE82D36273D0BB55BE9668C6FAF0A4754C52E0AC6272868E636E);
		pSStack_50 = pSVar1;
		func_0x026009b8(&pSStack_50,pSVar1);
		pSVar1 = func_0x02600adc(byte___TypeInfo,0x8de7);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar1, _Field_<PrivateImplementationDetails>_E0D9646228F57B22CBAE70E20F98FCF02AFAA36C886CAE9200E1868C8CDB7ACD);
		pSStack_48 = pSVar1;
		func_0x026009b8(&pSStack_48,pSVar1);
		uStack_38 = uStack_38 & 0xffffffffffffff00;
		__return_storage_ptr__.TypesData = pSStack_48;
		__return_storage_ptr__.FilePathsData = pSStack_50;
		*(ulong *)&__return_storage_ptr__.IsEditorOnly = uStack_38;
		__return_storage_ptr__.TotalTypes = 0x3cc;
		__return_storage_ptr__.TotalFiles = 0x25e;
		return;
	}

	public void .ctor()
	{
		return;
	}
}

