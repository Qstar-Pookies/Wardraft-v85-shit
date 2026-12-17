// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Arsenal
public static class StorePrices // TypeDefIndex: 1970
{
	// Fields
	public static Func<string, string> Lookup; // 0x0
	public static Action RefreshHook; // 0x8
	[CompilerGenerated]
	private static Action Changed; // 0x10
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x18
	public const float RefreshEvery = 30;
	private static float lastRefresh; // 0x1C

	// Properties
	public static int Version { get; set; }

	// Methods

	[CompilerGenerated]
	public static void add_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_StorePrices_TypeInfo,method);
		}
		a = Wardraft_Arsenal_StorePrices.Changed;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_StorePrices.Changed,pSVar2,a);
			bVar1 = a != pSVar3;
			a = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static void remove_Changed(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *source;

		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_StorePrices_TypeInfo,method);
		}
		source = Wardraft_Arsenal_StorePrices.Changed;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Arsenal_StorePrices.Changed,pSVar2, source);
			bVar1 = source != pSVar3;
			source = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_StorePrices._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_StorePrices_TypeInfo,method);
		}
		Wardraft_Arsenal_StorePrices._Version_k__BackingField = value;
		return;
	}

	public static string Price(string sku, string fallback)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_Func_string__string__o *pSVar3;

		bVar1 = System_String.IsNullOrEmpty(sku);
		if (!bVar1) {
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Arsenal_StorePrices.Lookup;
			if (pSVar3 != null) {
				if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar3 = Wardraft_Arsenal_StorePrices.Lookup;
				}
				pSVar2 =  (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,sku,pSVar3.method);
				bVar1 = System_String.IsNullOrEmpty(pSVar2);
				if (!bVar1) {
					return pSVar2;
				}
			}
		}
		bVar1 = System_String.IsNullOrEmpty(fallback);
		pSVar2 = "";
		if (!bVar1) {
			pSVar2 = fallback;
		}
		return pSVar2;
	}

	public static bool HasLive(string sku)
	{
		bool bVar1;
		System_String_o *value;
		MethodInfo *extraout_x1;
		System_Func_string__string__o *pSVar2;

		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_StorePrices_TypeInfo,method);
		}
		bVar1 = false;
		if (Wardraft_Arsenal_StorePrices.Lookup != null) {
			bVar1 = System_String.IsNullOrEmpty(sku);
			if (bVar1) {
				bVar1 = false;
			}
			else {
				if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Arsenal_StorePrices.Lookup;
				value =  (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,sku,pSVar2.method);
				bVar1 = System_String.IsNullOrEmpty(value);
				bVar1 = !bVar1;
			}
		}
		return bVar1;
	}

	public static void RequestRefresh()
	{
		uint uVar1;
		Wardraft_Arsenal_StorePrices_StaticFields *pWVar2;
		System_Action_o *pSVar3;
		float fVar4;

		fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (30.0 <= fVar4 - Wardraft_Arsenal_StorePrices.lastRefresh) {
			fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar1 = (Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished;
				pWVar2 = Wardraft_Arsenal_StorePrices_TypeInfo.static_fields;
				pWVar2.lastRefresh = fVar4;
				if (uVar1 == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_Arsenal_StorePrices_TypeInfo.static_fields;
				}
			}
			else {
				pWVar2 = Wardraft_Arsenal_StorePrices_TypeInfo.static_fields;
				pWVar2.lastRefresh = fVar4;
			}
			pSVar3 = pWVar2.RefreshHook;
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			}
		}
		return;
	}

	public static void NotifyChanged()
	{
		int iVar1;
		uint uVar2;
		Wardraft_Arsenal_StorePrices_StaticFields *pWVar3;
		System_Action_o *pSVar4;

		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Arsenal_StorePrices._Version_k__BackingField + 1;
		if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = (Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished;
			pWVar3 = Wardraft_Arsenal_StorePrices_TypeInfo.static_fields;
			pWVar3._Version_k__BackingField = iVar1;
			if (uVar2 == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Arsenal_StorePrices_TypeInfo.static_fields;
			}
		}
		else {
			pWVar3 = Wardraft_Arsenal_StorePrices_TypeInfo.static_fields;
			pWVar3._Version_k__BackingField = iVar1;
		}
		pSVar4 = pWVar3.Changed;
		if (pSVar4 != null) {
			(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Arsenal_StorePrices.lastRefresh = -999.0;
		return;
	}
}

