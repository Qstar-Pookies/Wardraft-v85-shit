// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public sealed class StoreNotReady : IEntitlements, IPurchaseInfo // TypeDefIndex: 1963
{
	// Properties
	public string LastError { get; }
	public bool LastCancelled { get; }

	// Methods

	public void add_Changed(Action<string> value)
	{
		return;
	}

	public void remove_Changed(Action<string> value)
	{
		return;
	}

	public bool Owns(string sku)
	{
		System_String_o *__this_00;
		uint uVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_array *pSVar4;
		ulong uVar5;
		ulong uVar6;

		bVar2 = System_String.IsNullOrEmpty(sku);
		if (!bVar2) {
			pSVar3 = UnityEngine_PlayerPrefs.GetString("wd_owned_skus","");
			__this_00 = "";
			if (pSVar3 != null) {
				__this_00 = pSVar3;
			}
			if (0 < (int)pSVar4.Length) {
				uVar6 = 0;
				uVar5 = pSVar4.Length & 0xffffffff;
				while( true ) {
					bVar2 = System_String.op_Equality(pSVar4[uVar6],sku);
					if (bVar2) break;
					uVar1 = (uint)pSVar4.Length;
					uVar5 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
					if ((long)(int)uVar1 <= (long)uVar6) {
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	public void Purchase(string sku, Action<bool> done)
	{
		MethodInfo *in_x5;

		if ((Wardraft_Arsenal_PurchaseErrors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_PurchaseErrors.Set("checkout",sku,0,0,"the store is not ready yet",in_x5);
		if (done != null) {
			(*(code *)done.invoke_impl)(done.method_code,0,done.method);
			return;
		}
		return;
	}

	public string PurchaseIdOf(string sku)
	{
		return 0x0;
	}

	public string get_LastError()
	{
		return "store not ready";
	}

	public bool get_LastCancelled()
	{
		return false;
	}

	public void .ctor()
	{
		return;
	}
}

