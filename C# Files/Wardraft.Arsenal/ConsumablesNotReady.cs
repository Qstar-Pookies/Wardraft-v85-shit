// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public sealed class ConsumablesNotReady : IConsumableStore // TypeDefIndex: 1944
{
	// Methods

	public void Buy(string sku, Action<bool, string, bool, string> done)
	{
		if (done != null) {
			(*(code *)done.invoke_impl)(done.method_code,0,0,0,"store not ready",done.method);
			return;
		}
		return;
	}

	public void Consume(string sku, string purchaseId, Action<bool> done)
	{
		if (done != null) {
			(*(code *)done.invoke_impl)(done.method_code,0,done.method);
			return;
		}
		return;
	}

	public void Pending(Action<List<PendingPurchase>> done)
	{
		System_Collections_Generic_List_PendingPurchase__o *__this_00;

		if (done != null) {
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<PendingPurchase>_TypeInfo);
			System_Collections_Generic_List<PendingPurchase>.ctor(__this_00, Method_System_Collections_Generic_List<PendingPurchase>__ctor__);
			(*(code *)done.invoke_impl)(done.method_code,__this_00,done.method);
			return;
		}
		return;
	}

	public string PriceOf(string sku)
	{
		return 0x0;
	}

	public void .ctor()
	{
		return;
	}
}

