// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class UnityEngineAssets.<FindMaterials>d__0 : IEnumerable<Material>, IEnumerable, IEnumerator<Material>, IEnumerator, IDisposable // TypeDefIndex: 1153
{
	// Fields
	private int <>1__state; // 0x10
	private Material <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x20

	// Properties
	private Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		int iVar1;

		System_Object.ctor(this);
		this.__1__state = __1__state;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		this.__l__initialThreadId = iVar1;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		if (this.__1__state == 0) {
			this.__1__state = -1;
		}
		return false;
	}

	[DebuggerHidden]
	private Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_UnityEngineAssets_<FindMaterials>d__0_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private IEnumerator<Material> System.Collections.Generic.IEnumerable<UnityEngine.Material>.GetEnumerator()
	{
		int iVar1;
		int iVar2;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
		}
		else {
			this =  func_0x02600c80(Wardraft_Dev_UnityEngineAssets_<FindMaterials>d__0_TypeInfo);
			System_Object.ctor(this);
			this.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			this.__l__initialThreadId = iVar2;
		}
		return this;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
		}
		else {
			this =  func_0x02600c80(Wardraft_Dev_UnityEngineAssets_<FindMaterials>d__0_TypeInfo);
			System_Object.ctor(this);
			this.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			this.__l__initialThreadId = iVar2;
		}
		return this;
	}
}

// Namespace: Wardraft.Dev
internal static class UnityEngineAssets // TypeDefIndex: 1154
{
	// Methods

	[IteratorStateMachine(typeof(UnityEngineAssets.<FindMaterials>d__0))]
	public static IEnumerable<Material> FindMaterials(string name)
	{
		int iVar1;
		System_Collections_Generic_IEnumerable_Material__o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_UnityEngineAssets_<FindMaterials>d__0_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0xfffffffe;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		*(int *)&this[1].monitor = iVar1;
		return this;
	}
}

