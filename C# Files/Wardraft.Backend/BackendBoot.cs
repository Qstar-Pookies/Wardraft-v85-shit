// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class BackendBoot.<>c // TypeDefIndex: 1750
{
	// Fields
	public static readonly BackendBoot.<>c <>9; // 0x0
	public static Action<bool> <>9__36_0; // 0x8
	public static Action <>9__39_1; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Backend_BackendBoot___c_o *this;
		Wardraft_Backend_BackendBoot___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Backend_BackendBoot_<>c.__9 = this;
		pWVar4 = Wardraft_Backend_BackendBoot_<>c_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal void <Install>b__36_0(bool clean)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_Collections_Generic_HashSet_T__o *__this_00;
		System_String_o *str1;
		System_String_o *pSVar3;
		Wardraft_Backend_OnlineGate_c *method_00;
		System_Action_o *pSVar4;
		Wardraft_Backend_OnlineGate_Reason_c *pWStack_38;
		undefined8 uStack_30;
		undefined4 uStack_28;

		if (!clean) {
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_OnlineGate.Close(4);
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Backend_OnlineGate.closed;
		if (__this_00 != null) {
			bVar2 = System_Collections_Generic_HashSet<Int32Enum>.Remove(__this_00,3,  Method_System_Collections_Generic_HashSet<OnlineGate_Reason>_Remove__);
			if (bVar2) {
				pWStack_38 = Wardraft_Backend_OnlineGate_Reason_TypeInfo;
				uStack_28 = 3;
				uStack_30 = 0xffffffffffffffff;
				str1 = System_Enum.ToString(&pWStack_38);
				pSVar3 = str1;
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					pSVar3 = func_0x02600b6c(Wardraft_Backend_OnlineGate_TypeInfo);
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(pSVar3);
				ppSVar1 = &" -> online allowed";
				if (!bVar2) {
					ppSVar1 = &"";
				}
				pSVar3 = System_String.Concat("[Backend] SESSION_JOIN gate: ",str1," cleared",*ppSVar1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
				method_00 = Wardraft_Backend_OnlineGate_TypeInfo;
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(method_00);
				if (bVar2) {
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = Wardraft_Backend_OnlineGate.Opened;
					if (pSVar4 != null) {
						(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
					}
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <ReloadCaches>b__39_1()
	{
		bool bVar1;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo,method);
		}
		__this_00 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,__this_00, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
			do {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__);
			} while (bVar1);
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass118_0 // TypeDefIndex: 1751
{
	// Fields
	[TupleElementNames(new[] { "id", "init", "ent", "err" })]
	public Queue<ValueTuple<int, bool, bool, string>> answers; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Action<bool, bool, string> <RunEntitlement>b__1(int id)
	{
		Il2CppObject *__this_00;
		System_Action_T1__T2__T3__o *__this_01;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass118_1_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = this;
			func_0x026009b8(&__this_00[1].monitor,this);
			*(int *)&__this_00[1].klass = id;
			__this_01 =  func_0x02600c80(System_Action<bool,_bool,_string>_TypeInfo);
			System_Action<bool,_bool,_object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass118_1_<RunEntitlement>b__2__, 0x0);
			return __this_01;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass118_1 // TypeDefIndex: 1752
{
	// Fields
	public int id; // 0x10
	public BackendBoot.<>c__DisplayClass118_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunEntitlement>b__2(bool i, bool e, string m)
	{
		System_ValueTuple_int__bool__bool__object__o item;
		System_Collections_Generic_Queue_ValueTuple_int__bool__bool__string___o *obj;
		System_Collections_Generic_Queue_ValueTuple_int__bool__bool__string___o *__this_00;
		System_ValueTuple_int__bool__bool__object__o SStack_50;
		bool abStack_34 [4];

		obj = this.CS___8__locals1.answers;
		abStack_34[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_34);
		__this_00 = this.CS___8__locals1.answers;
		SStack_50.Item1 = 0;
		SStack_50.Item2 = false;
		SStack_50.Item3 = false;
		SStack_50._6_2_ = 0;
		SStack_50.Item4 = 0x0;
		System_ValueTuple<int,_bool,_bool,_object>.ctor(&SStack_50,this.id,i,e,m, Method_System_ValueTuple<int,_bool,_bool,_string>__ctor__);
		item.Item4 = SStack_50.Item4;
		item.Item1 = SStack_50.Item1;
		item.Item2 = SStack_50.Item2;
		item.Item3 = SStack_50.Item3;
		item._6_2_ = SStack_50._6_2_;
		System_Collections_Generic_Queue<ValueTuple<int,_bool,_bool,_object>>.Enqueue(__this_00,item,  Method_System_Collections_Generic_Queue<ValueTuple<int,_bool,_bool,_string>>_Enqueue__);
		if (abStack_34[0] != false) {
			System_Threading_Monitor.Exit(obj);
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass118_2 // TypeDefIndex: 1753
{
	// Fields
	public bool internet; // 0x10
	public bool pd; // 0x11

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunEntitlement>b__3(bool w)
	{
		this.internet = w;
		this.pd = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass40_0 // TypeDefIndex: 1754
{
	// Fields
	public EntitlementPolicy.Verdict verdict; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Start>b__0(EntitlementPolicy.Verdict v)
	{
		this.verdict = v;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass40_1 // TypeDefIndex: 1755
{
	// Fields
	public bool ud; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Start>b__1()
	{
		this.ud = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass46_0 // TypeDefIndex: 1756
{
	// Fields
	public string raw; // 0x10
	public bool done; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <CheckMinVersion>b__0(GetTitleDataResult r)
	{
		if (r != null) {
			if (r.Data != null) {
				System_Collections_Generic_Dictionary<object,_object>.TryGetValue(r.Data, "wd_min_version_code",(Il2CppObject **)&this.raw,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			}
			this.done = true;
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <CheckMinVersion>b__1(PlayFabError e)
	{
		System_String_o *str1;
		System_String_o *pSVar1;
		PlayFab_PlayFabErrorCode_c *pPStack_48;
		undefined8 uStack_40;
		int iStack_38;

		pSVar1 = "[Backend] min version: title data unreadable (";
		str1 = "?";
		if (e != null) {
			pPStack_48 = PlayFab_PlayFabErrorCode_TypeInfo;
			uStack_40 = 0xffffffffffffffff;
			iStack_38 = e.Error;
			str1 = System_Enum.ToString(&pPStack_48);
		}
		pSVar1 = System_String.Concat(pSVar1,str1,") = allowed");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar1);
		this.done = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass49_0 // TypeDefIndex: 1757
{
	// Fields
	public MetaEntitlements store; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <SetupMetaStore>b__0()
	{
		System_Collections_Generic_IEnumerable_string__o *collection;
		Il2CppObject *__this_00;
		System_Func_string__string__o *__this_01;
		System_Collections_Generic_List_object__o *__this_02;
		System_String_array *skus;
		Oculus_Platform_Request_ProductList__o *__this_03;
		Oculus_Platform_Message_Callback_T__o *__this_04;
		MethodInfo *extraout_x1;
		Il2CppClass *object;
		void **ppvVar1;

		object = this.store;
		if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_CloudSave_TypeInfo,method);
		}
		collection = Wardraft_Backend_CloudSave.KnownSkus();
		if (object != null) {
			__this_00 =  func_0x02600c80(Wardraft_Backend_MetaEntitlements_<>c__DisplayClass30_0_TypeInfo);
			System_Object.ctor(__this_00);
			if (__this_00 != null) {
				__this_00[1].klass = object;
				func_0x026009b8(__this_00 + 1,object);
				__this_01 =  func_0x02600c80(System_Func<string,_string>_TypeInfo);
				if (object != null) {
					System_Func<object,_object>.ctor(__this_01,object, (longlong)(((object._1).image).vtable)._8_PriceOf.method, 0x0);
					if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_StorePrices.Lookup = __this_01;
					func_0x026009b8(Wardraft_Arsenal_StorePrices_TypeInfo.static_fields,__this_01);
					__this_02 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(__this_02,collection, Method_System_Collections_Generic_List<string>__ctor__);
					ppvVar1 = &__this_00[1].monitor;
					*ppvVar1 = __this_02;
					func_0x026009b8(ppvVar1,__this_02);
					if (*ppvVar1 != null) {
						skus =  System_Collections_Generic_List<object>.ToArray(*ppvVar1, Method_System_Collections_Generic_List<string>_ToArray__);
						__this_03 = Oculus_Platform_IAP.GetProductsBySKU(skus);
						__this_04 =  func_0x02600c80(Oculus_Platform_Message_Callback<ProductList>_TypeInfo);
						Oculus_Platform_Message_Callback<object>.ctor(__this_04,__this_00, (longlong) Method_Wardraft_Backend_MetaEntitlements_<>c__DisplayClass30_0_<FetchPrices>b__0__,null);
						if (__this_03 != null) {
							Oculus_Platform_Request<object>.OnComplete(__this_03,__this_04,  Method_Oculus_Platform_Request<ProductList>_OnComplete__);
							return;
						}
						ThrowNullReferenceException();
					}
					ThrowNullReferenceException();
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass50_0 // TypeDefIndex: 1758
{
	// Fields
	public string f; // 0x10
	public string v; // 0x18
	public string og; // 0x20
	public bool ok; // 0x28
	public bool done; // 0x29
	public bool timeOk; // 0x2A

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <ReadPhotonAuthSwitches>b__0(GetTitleDataResult r)
	{
		if (r != null) {
			if (r.Data == null) {
		LAB_02c52bac:
				this.ok = true;
				this.done = true;
				return;
			}
			System_Collections_Generic_Dictionary<object,_object>.TryGetValue(r.Data, "wd_photon_auth",(Il2CppObject **)&this.f,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			if (r.Data != null) {
				System_Collections_Generic_Dictionary<object,_object>.TryGetValue(r.Data, "wd_photon_auth_voice",(Il2CppObject **)&this.v,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
				if (r.Data != null) {
					System_Collections_Generic_Dictionary<object,_object>.TryGetValue(r.Data, "wd_og_badge_end",(Il2CppObject **)&this.og,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
					goto LAB_02c52bac;
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal void <ReadPhotonAuthSwitches>b__1(PlayFabError e)
	{
		this.done = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass50_1 // TypeDefIndex: 1759
{
	// Fields
	public bool tDone; // 0x10
	public BackendBoot.<>c__DisplayClass50_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <ReadPhotonAuthSwitches>b__2(bool t)
	{
		if (this.CS___8__locals1 != null) {
			this.CS___8__locals1.timeOk = t;
			this.tDone = true;
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass51_0 // TypeDefIndex: 1760
{
	// Fields
	public bool ok; // 0x10
	public bool done; // 0x11

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OgServerTime>b__0(GetTimeResult r)
	{
		System_DateTime_o utc;

		if (r != null) {
			utc._dateData = (r.Time)._dateData;
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_OgBadgeSale.SyncServer(utc);
			this.ok = true;
			this.done = true;
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <OgServerTime>b__1(PlayFabError e)
	{
		this.done = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass66_0 // TypeDefIndex: 1761
{
	// Fields
	public Dictionary<string, string> got; // 0x10
	public bool ok; // 0x18
	public bool done; // 0x19

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <ReadLoginTitleData>b__0(GetTitleDataResult r)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_60;

		SStack_60._getEnumeratorRetType = 0;
		SStack_60._36_4_ = 0;
		SStack_60._version = 0;
		SStack_60._index = 0;
		SStack_60._dictionary = 0x0;
		SStack_60._current.value = 0x0;
		SStack_60._current.key = 0x0;
		if (r != null) {
			if (r.Data != null) {
				System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_60,r.Data,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
				while (bVar1 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), bVar1) {
					System_Collections_Generic_Dictionary<object,_object>.set_Item(this.got, SStack_60._current.key,SStack_60._current.value,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
				}
				System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
			}
			this.ok = true;
			this.done = true;
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <ReadLoginTitleData>b__1(PlayFabError e)
	{
		System_String_o *str1;
		System_String_o *pSVar1;
		PlayFab_PlayFabErrorCode_c *pPStack_48;
		undefined8 uStack_40;
		int iStack_38;

		pSVar1 = "[Backend] login title data unreadable (";
		str1 = "?";
		if (e != null) {
			pPStack_48 = PlayFab_PlayFabErrorCode_TypeInfo;
			uStack_40 = 0xffffffffffffffff;
			iStack_38 = e.Error;
			str1 = System_Enum.ToString(&pPStack_48);
		}
		pSVar1 = System_String.Concat(pSVar1,str1,")");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar1);
		this.done = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass69_0 // TypeDefIndex: 1762
{
	// Fields
	public string og; // 0x10
	public bool ok; // 0x18
	public bool done; // 0x19
	public bool timeOk; // 0x1A

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OgRetryLoop>b__0(GetTitleDataResult r)
	{
		if (r != null) {
			if (r.Data != null) {
				System_Collections_Generic_Dictionary<object,_object>.TryGetValue(r.Data, "wd_og_badge_end",(Il2CppObject **)&this.og,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			}
			this.ok = true;
			this.done = true;
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <OgRetryLoop>b__1(PlayFabError e)
	{
		this.done = true;
		return;
	}

	internal void <OgRetryLoop>b__2(bool t)
	{
		this.timeOk = t;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass69_1 // TypeDefIndex: 1763
{
	// Fields
	public bool tOk; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OgRetryLoop>b__3(bool t)
	{
		this.tOk = t;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass70_0 // TypeDefIndex: 1764
{
	// Fields
	public bool ok; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <OgResync>b__0(bool t)
	{
		this.ok = t;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass75_0 // TypeDefIndex: 1765
{
	// Fields
	public bool reached; // 0x10
	public string json; // 0x18
	public bool d; // 0x20
	public string sw; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <ProbeBrokerSwitch>b__0(bool r, string j)
	{
		this.json = j;
		this.reached = r;
		func_0x026009b8(&this.json,j);
		this.d = true;
		return;
	}

	internal void <ProbeBrokerSwitch>b__1(string v)
	{
		this.sw = v;
		func_0x026009b8(&this.sw);
		this.d = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass76_0 // TypeDefIndex: 1766
{
	// Fields
	public LoginOutcome o; // 0x10
	public bool d; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunBroker>b__0(LoginOutcome r, string id, string e)
	{
		this.o = r;
		this.d = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass78_0 // TypeDefIndex: 1767
{
	// Fields
	public int got; // 0x10
	public bool done; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <FetchPhotonTokens>b__0(int n)
	{
		this.got = n;
		this.done = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass79_0 // TypeDefIndex: 1768
{
	// Fields
	public LoginOutcome outcome; // 0x10
	public string err; // 0x18
	public bool done; // 0x20
	public bool synced; // 0x21

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <LoginAndSync>b__0(LoginOutcome r)
	{
		this.outcome = r;
		return;
	}

	internal void <LoginAndSync>b__1(LoginOutcome o, string id, string e)
	{
		this.err = e;
		this.outcome = o;
		func_0x026009b8(&this.err,e);
		this.done = true;
		return;
	}

	internal void <LoginAndSync>b__5(LoginOutcome r)
	{
		this.outcome = r;
		return;
	}

	internal void <LoginAndSync>b__2(bool ok)
	{
		this.synced = true;
		return;
	}

	internal void <LoginAndSync>b__3(bool ok)
	{
		this.synced = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass79_1 // TypeDefIndex: 1769
{
	// Fields
	public bool on; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <LoginAndSync>b__4(bool v)
	{
		this.on = v;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<>c__DisplayClass89_0 // TypeDefIndex: 1770
{
	// Fields
	public bool reached; // 0x10
	public bool ready; // 0x11
	public bool done; // 0x12
	public EconomyAnswer ans; // 0x18
	public Action<EconomyAnswer> <>9__1; // 0x78

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <StartServerEconomy>b__0(bool r, bool rd)
	{
		this.reached = r;
		this.ready = rd;
		this.done = true;
		return;
	}

	internal void <StartServerEconomy>b__1(EconomyAnswer a)
	{
		func_0x05699b30(&this.ans,a,0x60);
		func_0x026009b8(&(this.ans).code,0);
		this.done = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<CheckMinVersion>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1771
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass46_0 <>8__1; // 0x20
	private float <until>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		int iVar3;
		Wardraft_Backend_BackendBoot___c__DisplayClass46_0_o *pWVar4;
		VirtualInvokeData *pVVar5;
		PlayFab_ClientModels_GetTitleDataRequest_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_Action_object__o *__this_02;
		MethodInfo *extraout_x1;
		System_Action_object__o *in_x2;
		Wardraft_Backend_IAccountService_o *pWVar6;
		Wardraft_Backend_IAccountService_c *pWVar7;
		Wardraft_Backend_BackendBoot_StaticFields *pWVar8;
		System_Object_array *pSVar9;
		uint uVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Backend_BackendBoot___c__DisplayClass46_0_o **ppWVar13;
		System_String_o *pSVar14;
		float fVar15;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		LAB_02c533a8:
			if (this.__8__1 == null) goto LAB_02c53838;
			if ((this.__8__1.done == false) && (fVar15 = UnityEngine_Time.get_realtimeSinceStartup(), fVar15 < this._until_5__2)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_Backend_MinVersion.get_VersionCode();
			pWVar4 = this.__8__1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar4 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass46_0_TypeInfo,method);
			System_Object.ctor(pWVar4);
			ppWVar13 = &this.__8__1;
			*ppWVar13 = pWVar4;
			func_0x026009b8(ppWVar13,pWVar4);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
			if (pWVar6 == null) {
				return false;
			}
			if (pWVar6.klass != Wardraft_Backend_PlayFabAccount_TypeInfo) {
				return false;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
			if (pWVar6 == null) goto LAB_02c53838;
			pWVar7 = pWVar6.klass;
			uVar1._0_1_ = (pWVar7._2).rank;
			uVar1._1_1_ = (pWVar7._2).minimumAlignment;
			uVar11 = (ulong)uVar1;
			if (uVar11 != 0) {
				piVar12 = &((pWVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
						pVVar5 = pWVar7.vtable + (*piVar12 + 1);
						goto LAB_02c53464;
					}
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
			in_x2 = 0x1;
			pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pWVar6);
		LAB_02c53464:
			uVar11 = (*pVVar5.methodPtr)(pWVar6,pVVar5.method);
			if ((uVar11 & 1) == 0) {
				return false;
			}
			pWVar4 = *ppWVar13;
			if (pWVar4 == null) goto LAB_02c53838;
			pWVar4.raw = 0x0;
			pWVar4.done = false;
			func_0x026009b8(&pWVar4.raw,0);
			uVar10 = (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished;
			if (uVar10 == 0) {
				func_0x02600b6c();
				uVar10 = (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished;
			}
			pWVar8 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
			if (pWVar8.loginTitleFresh == false) {
				if (uVar10 == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar3 = Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField = iVar3 + 1;
				__this_00 =  func_0x02600c80(PlayFab_ClientModels_GetTitleDataRequest_TypeInfo);
				PlayFab_ClientModels_GetTitleDataRequest.ctor(__this_00);
				__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<string>__ctor__);
				pSVar14 = "wd_min_version_code";
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar9 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				uVar10 = __this_01._size;
				if (uVar10 < (uint)pSVar9.Length) {
					__this_01._size = uVar10 + 1;
					pSVar9[(int)uVar10] = pSVar14;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar14, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				*(System_Collections_Generic_List_object__o **)(__this_00 + 0x18) = __this_01;
				func_0x026009b8(__this_00 + 0x18,__this_01);
				pWVar4 = *ppWVar13;
				__this_02 =  func_0x02600c80(System_Action<GetTitleDataResult>_TypeInfo);
				System_Action<object>.ctor(__this_02,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass46_0_<CheckMinVersion>b__0__, 0x0);
				pWVar4 = *ppWVar13;
				in_x2 = func_0x02600c80(System_Action<PlayFabError>_TypeInfo);
				System_Action<object>.ctor(in_x2,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass46_0_<CheckMinVersion>b__1__, 0x0);
				if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
					func_0x02600b6c();
				}
				PlayFab_PlayFabClientAPI.GetTitleData(__this_00,__this_02, in_x2,0x0, 0x0);
				fVar15 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__2 = fVar15 + 8.0;
				goto LAB_02c533a8;
			}
			if (uVar10 == 0) {
				func_0x02600b6c();
				pWVar8 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
			}
			if (pWVar8.loginTitleOk == false) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Backend] min version: title data unreadable = allowed");
			}
			else {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar8 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
				}
				if ((*ppWVar13 == null) || (pWVar8.loginTitle == null)) goto LAB_02c53838;
				in_x2 = &(*ppWVar13).raw;
				System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar8.loginTitle, "wd_min_version_code",(Il2CppObject **)in_x2,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			}
			if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_Backend_MinVersion.get_VersionCode();
			pWVar4 = *ppWVar13;
		}
		if (pWVar4 != null) {
			pSVar14 = pWVar4.raw;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.ApplyMinVersion(iVar3,pSVar14,in_x2);
			return false;
		}
		LAB_02c53838:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<CheckMinVersion>d__46_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<FetchPhotonTokens>d__78 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1772
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass78_0 <>8__1; // 0x20
	public string playFabId; // 0x28
	private float <until>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		System_String_o *str0;
		Wardraft_Backend_BackendBoot___c__DisplayClass78_0_o *pWVar2;
		Wardraft_Backend_BackendBoot_c *method_00;
		System_Collections_IEnumerator_o *pSVar3;
		System_Action_int__o *__this_00;
		System_String_o *str1;
		System_String_o *str3;
		MethodInfo *extraout_x1;
		System_String_array *pSVar4;
		System_String_o *pSVar5;
		float fVar6;
		undefined4 uStack_24;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
		}
		else {
			if (iVar1 != 1) {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				pWVar2 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass78_0_TypeInfo,method);
				System_Object.ctor(pWVar2);
				this.__8__1 = pWVar2;
				func_0x026009b8(&this.__8__1,pWVar2);
				method_00 = Wardraft_Backend_BackendBoot_TypeInfo;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pSVar3 = Wardraft_Backend_BackendBoot.WaitForAppIds(method_00);
				this.__2__current = pSVar3;
				func_0x026009b8(&this.__2__current,pSVar3);
				this.__1__state = 1;
				return true;
			}
			pWVar2 = this.__8__1;
			this.__1__state = -1;
			if (pWVar2 == null) goto LAB_02c53b9c;
			pWVar2.done = false;
			pWVar2.got = 0;
			pSVar5 = this.playFabId;
			__this_00 = func_0x02600c80(System_Action<int>_TypeInfo,method);
			System_Action<int>.ctor(__this_00,pWVar2, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass78_0_<FetchPhotonTokens>b__0__, 0x0);
			if ((Wardraft_Backend_PhotonTokenFetcher_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_PhotonTokenFetcher.FetchAll(pSVar5,__this_00);
			fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar6 + 6.0;
		}
		if (this.__8__1 != null) {
			if ((this.__8__1.done == false) && (fVar6 = UnityEngine_Time.get_realtimeSinceStartup(), fVar6 < this._until_5__2)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
			}
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_PhotonTickets.Pending = false;
			if (this.__8__1 != null) {
				str1 = System_Int32.ToString((int)this.__8__1 + 0x10);
				str0 = "[Backend] FUSION_AUTH/VOICE_AUTH tokens: ";
				pSVar5 = " of ";
				pSVar4 = Wardraft_Backend_PhotonTickets.AppIds;
				if (pSVar4 == null) {
					uStack_24 = 0;
				}
				else {
					if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Backend_PhotonTickets_TypeInfo);
						pSVar4 = Wardraft_Backend_PhotonTickets.AppIds;
						if (pSVar4 == null) goto LAB_02c53b9c;
					}
					uStack_24 = (undefined4)pSVar4.Length;
				}
				str3 = System_Int32.ToString((int)&uStack_24);
				pSVar5 = System_String.Concat(str0,str1,pSVar5,str3);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar5);
				return false;
			}
		}
		LAB_02c53b9c:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<FetchPhotonTokens>d__78_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<LoginAndSync>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1773
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string customId; // 0x20
	public BackendBoot <>4__this; // 0x28
	private BackendBoot.<>c__DisplayClass79_0 <>8__1; // 0x30
	private BackendBoot.<>c__DisplayClass79_1 <>8__2; // 0x38
	private float <until>5__2; // 0x40
	private bool <device>5__3; // 0x44
	private MetaPlatform <mp>5__4; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		Wardraft_Backend_MetaPlatform_o *pWVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		Wardraft_Backend_MetaPlatform_c *pWVar6;
		bool bVar7;
		int iVar8;
		System_Action_T__o *pSVar9;
		Wardraft_Backend_BackendBoot_o *__this_00;
		Wardraft_Backend_BackendBoot_c *pWVar10;
		Wardraft_Backend_ServerSave_o *__this_01;
		Wardraft_Backend_SaveSync_o *pWVar11;
		Wardraft_Backend_SaveSync_o **ppWVar12;
		Wardraft_Backend_ServerReportSink_o *__this_02;
		Wardraft_Backend_IReportSink_o **ppWVar13;
		System_Action_bool__o *pSVar14;
		VirtualInvokeData *pVVar15;
		Wardraft_Backend_BackendBoot_o *__this_03;
		System_Action_T1__T2__T3__o *__this_04;
		Wardraft_Backend_BackendBoot___c__DisplayClass79_1_o *pWVar16;
		System_String_o *pSVar17;
		System_String_o **ppSVar18;
		System_String_array *pSVar19;
		System_String_o *pSVar20;
		System_Collections_IEnumerator_o *pSVar21;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x2;
		MethodInfo *pMVar22;
		Wardraft_Backend_PhotonTickets_StaticFields *pWVar23;
		Wardraft_Backend_IAccountService_o *pWVar24;
		Wardraft_Backend_IAccountService_c *pWVar25;
		ulong uVar26;
		int *piVar27;
		Wardraft_Backend_BackendBoot_o *__this_05;
		System_String_o *pSVar28;
		Wardraft_Backend_BackendBoot___c__DisplayClass79_0_o **ppWVar29;
		Wardraft_Backend_MetaPlatform_o *pWVar30;
		Wardraft_Backend_PlayFabEconomy_o *pWVar31;
		Wardraft_Backend_BackendBoot___c__DisplayClass79_1_o **ppWVar32;
		Wardraft_Backend_BackendBoot___c__DisplayClass79_0_o *pWVar33;
		Wardraft_Backend_MetaPlatform_o **ppWVar34;
		float fVar35;
		undefined1 auVar36 [16];
		Wardraft_Backend_LoginOutcome_c *pWStack_48;
		undefined8 uStack_40;
		int iStack_38;

		auVar36._8_8_ = method;
		auVar36._0_8_ = this;
		pMVar22 = auVar36._8_8_;
		if (0xc < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar33 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass79_0_TypeInfo);
			System_Object.ctor(pWVar33);
			ppWVar29 = &this.__8__1;
			*ppWVar29 = pWVar33;
			func_0x026009b8(ppWVar29,pWVar33);
			bVar7 = System_String.IsNullOrEmpty(this.customId);
			if (bVar7) {
				return false;
			}
			pWVar33 = *ppWVar29;
			if (pWVar33 == null) goto code_r0x02c54e48;
			pWVar33.done = false;
			pWVar33.outcome = 3;
			pWVar33.err = "";
			func_0x026009b8();
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar8 = UnityEngine_Application.get_platform();
			if (iVar8 == 0xb) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Application.get_isEditor();
				bVar7 = (bool)(~bVar7 & 1);
			}
			else {
				bVar7 = false;
			}
			this._device_5__3 = bVar7;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Backend_MetaPlatform_TypeInfo;
			pWVar30 =  Wardraft_Backend_BackendBoot._Platform_k__BackingField;
			if (pWVar30 == null) {
				pWVar30 = 0x0;
				this._mp_5__4 = 0x0;
			}
			else {
				pWVar1 = pWVar30;
				if (pWVar30.klass != Wardraft_Backend_MetaPlatform_TypeInfo) {
					pWVar1 = 0x0;
				}
				this._mp_5__4 = pWVar1;
				if (pWVar30.klass != pWVar6) {
					pWVar30 = 0x0;
				}
			}
			ppWVar34 = &this._mp_5__4;
			func_0x026009b8(ppWVar34,pWVar30);
			if ((this._device_5__3 != false) && (*ppWVar34 != null)) {
				pWVar10 = Wardraft_Backend_BackendBoot_TypeInfo;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					pWVar10 = func_0x02600b6c();
				}
				bVar7 = Wardraft_Backend_BackendBoot.get_BrokerSeen(pWVar10);
				if (bVar7) {
					pWVar30 = *ppWVar34;
					pWVar33 = *ppWVar29;
					pSVar9 = func_0x02600c80(System_Action<LoginOutcome>_TypeInfo);
					pMVar22 = 0x0;
					System_Action<Int32Enum>.ctor(pSVar9,pWVar33, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass79_0_<LoginAndSync>b__0__, 0x0);
					if (__this_05 != null) {
						pSVar21 = Wardraft_Backend_BackendBoot.RunBroker(__this_03,pWVar30,pSVar9,pMVar22);
						this.__2__current = pSVar21;
						func_0x026009b8(&this.__2__current,pSVar21);
						this.__1__state = 1;
						return true;
					}
					goto code_r0x02c54e48;
				}
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar17 = this.customId;
			pWVar33 = this.__8__1;
			pWVar24 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
			__this_04 =  func_0x02600c80(System_Action<LoginOutcome,_string,_string>_TypeInfo);
			System_Action<Int32Enum,_object,_object>.ctor(__this_04,pWVar33, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass79_0_<LoginAndSync>b__1__, 0x0);
			if (pWVar24 == null) goto code_r0x02c54e48;
			pWVar25 = pWVar24.klass;
			uVar4._0_1_ = (pWVar25._2).rank;
			uVar4._1_1_ = (pWVar25._2).minimumAlignment;
			uVar26 = (ulong)uVar4;
			if (uVar26 != 0) {
				piVar27 = &((pWVar25._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
						pVVar15 = pWVar25.vtable + *piVar27;
						goto code_r0x02c54880;
					}
					uVar26 = uVar26 - 1;
					piVar27 = piVar27 + 4;
				} while (uVar26 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Backend_IAccountService_TypeInfo,0);
		code_r0x02c54880:
			(*pVVar15.methodPtr)(pWVar24,pSVar17,__this_04,pVVar15.method);
			fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar35 + 12.0;
			break;
		case 1:
			this.__1__state = -1;
			goto code_r0x02c549c0;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			this.__1__state = -1;
			if (this.__8__2 == null) goto code_r0x02c54e48;
			if (this.__8__2.on != false) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1;
				}
				Wardraft_Backend_BackendBoot.set_BrokerSeen(true,pMVar22);
				pWVar30 = this._mp_5__4;
				pWVar33 = this.__8__1;
				pSVar9 = func_0x02600c80(System_Action<LoginOutcome>_TypeInfo);
				pMVar22 = 0x0;
				System_Action<Int32Enum>.ctor(pSVar9,pWVar33, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass79_0_<LoginAndSync>b__5__, 0x0);
				if (__this_05 != null) {
					pSVar21 = Wardraft_Backend_BackendBoot.RunBroker(__this_00,pWVar30,pSVar9,pMVar22);
					this.__2__current = pSVar21;
					func_0x026009b8(&this.__2__current,pSVar21);
					iVar8 = 4;
					goto code_r0x02c54e2c;
				}
				goto code_r0x02c54e48;
			}
			goto code_r0x02c53f7c;
		case 4:
			this.__1__state = -1;
		code_r0x02c53f7c:
			this.__8__2 = 0x0;
			func_0x026009b8(&this.__8__2,0);
			goto code_r0x02c549c0;
		case 5:
			this.__1__state = -1;
			if (__this_05 == null) goto code_r0x02c54e48;
			pSVar21 = Wardraft_Backend_BackendBoot.CheckMinVersion(auVar36._0_8_,pMVar22);
			this.__2__current = pSVar21;
			func_0x026009b8(&this.__2__current,pSVar21);
			iVar8 = 6;
			goto code_r0x02c54e2c;
		case 6:
			this.__1__state = -1;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._UpdateRequired_k__BackingField != false) {
				return false;
			}
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Hub_WardraftHubLink.OnLoggedIn();
			if (this._device_5__3 != false) {
				if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Hub_WardraftHubLink.BeginIntegrityCheck();
			}
			pWVar10 = Wardraft_Backend_BackendBoot_TypeInfo;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				pWVar10 = func_0x02600b6c();
			}
			pSVar21 = Wardraft_Backend_BackendBoot.ReadPhotonAuthSwitches(pWVar10);
			this.__2__current = pSVar21;
			func_0x026009b8(&this.__2__current,pSVar21);
			iVar8 = 7;
			goto code_r0x02c54e2c;
		case 7:
			this.__1__state = -1;
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
			if (pWVar23.FusionAuthOn == false) {
				if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar23 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
				}
				if (pWVar23.VoiceAuthOn == false) goto code_r0x02c54504;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar24 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
			if (pWVar24 != null) {
				pWVar25 = pWVar24.klass;
				uVar2._0_1_ = (pWVar25._2).rank;
				uVar2._1_1_ = (pWVar25._2).minimumAlignment;
				uVar26 = (ulong)uVar2;
				if (uVar26 != 0) {
					piVar27 = &((pWVar25._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
							pVVar15 = pWVar25.vtable + (*piVar27 + 2);
							goto code_r0x02c54654;
						}
						uVar26 = uVar26 - 1;
						piVar27 = piVar27 + 4;
					} while (uVar26 != 0);
				}
				pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Backend_IAccountService_TypeInfo,2);
		code_r0x02c54654:
				auVar36 = (*pVVar15.methodPtr)(pWVar24,pVVar15.method);
				pSVar21 = Wardraft_Backend_BackendBoot.FetchPhotonTokens(auVar36._0_8_,auVar36._8_8_);
				this.__2__current = pSVar21;
				func_0x026009b8(&this.__2__current,pSVar21);
				iVar8 = 8;
				goto code_r0x02c54e2c;
			}
			goto code_r0x02c54e48;
		case 8:
			this.__1__state = -1;
		code_r0x02c54504:
			if (this.__8__1 == null) goto code_r0x02c54e48;
			this.__8__1.synced = false;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = Wardraft_Arsenal_Economy.get_ServerBacked();
			if (!bVar7) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar33 = this.__8__1;
				pWVar11 = Wardraft_Backend_BackendBoot._Sync_k__BackingField;
				pSVar14 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(pSVar14,pWVar33, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass79_0_<LoginAndSync>b__2__, 0x0);
				if (pWVar11 == null) goto code_r0x02c54e48;
				in_x2 = 0x0;
				Wardraft_Backend_SaveSync.SyncNow(pWVar11,pSVar14);
				fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__2 = fVar35 + 10.0;
				goto code_r0x02c545e0;
			}
			goto code_r0x02c5461c;
		case 9:
			this.__1__state = -1;
		code_r0x02c545e0:
			if (this.__8__1 == null) goto code_r0x02c54e48;
			if ((this.__8__1.synced == false) && (fVar35 = UnityEngine_Time.get_realtimeSinceStartup(), fVar35 < this._until_5__2)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar8 = 9;
				goto code_r0x02c54e2c;
			}
		code_r0x02c5461c:
			if (__this_05 != null) {
				pSVar21 = Wardraft_Backend_BackendBoot.StartServerEconomy(__this_05,this.customId,in_x2);
				this.__2__current = pSVar21;
				func_0x026009b8(&this.__2__current,pSVar21);
				iVar8 = 10;
				goto code_r0x02c54e2c;
			}
			goto code_r0x02c54e48;
		case 10:
			this.__1__state = -1;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._ProofRejected_k__BackingField != false) {
				return false;
			}
			if (__this_05 == null) goto code_r0x02c54e48;
			if (__this_05.serverEcon != null) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = Wardraft_Arsenal_Economy.get_Active();
				if (bVar7) {
					pWVar31 = __this_05.serverEcon;
					__this_01 =  func_0x02600c80(Wardraft_Backend_ServerSave_TypeInfo);
					Wardraft_Backend_ServerSave.ctor(__this_01,pWVar31);
					pWVar11 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
					Wardraft_Backend_SaveSync.ctor(pWVar11,__this_01);
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppWVar12 = &Wardraft_Backend_BackendBoot._Sync_k__BackingField;
					*ppWVar12 = pWVar11;
					func_0x026009b8(ppWVar12,pWVar11);
					pWVar31 = __this_05.serverEcon;
					__this_02 =  func_0x02600c80(Wardraft_Backend_ServerReportSink_TypeInfo);
					Wardraft_Backend_ServerReportSink.ctor(__this_02,pWVar31);
					ppWVar13 = &Wardraft_Backend_PlayerReports.Sink;
					*ppWVar13 = __this_02;
					func_0x026009b8(ppWVar13,__this_02);
					Wardraft_Arsenal_DraftsStore.Recover(null);
					if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_BundleGrants.ApplyAllOwned();
				}
			}
			if (this.__8__1 == null) goto code_r0x02c54e48;
			this.__8__1.synced = false;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar33 = this.__8__1;
			pWVar11 = Wardraft_Backend_BackendBoot._Sync_k__BackingField;
			pSVar14 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(pSVar14,pWVar33, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass79_0_<LoginAndSync>b__3__, 0x0);
			if (pWVar11 == null) goto code_r0x02c54e48;
			Wardraft_Backend_SaveSync.SyncNow(pWVar11,pSVar14);
			fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar35 + 10.0;
			goto code_r0x02c543c0;
		case 0xb:
			this.__1__state = -1;
		code_r0x02c543c0:
			if (this.__8__1 != null) {
				if ((this.__8__1.synced != false) || (fVar35 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__2 <= fVar35)) {
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar24 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
					if ((pWVar24 != null) && (pWVar24.klass == Wardraft_Backend_PlayFabAccount_TypeInfo)) {
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar24 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
						if (pWVar24 == null) goto code_r0x02c54e48;
						pWVar25 = pWVar24.klass;
						uVar3._0_1_ = (pWVar25._2).rank;
						uVar3._1_1_ = (pWVar25._2).minimumAlignment;
						uVar26 = (ulong)uVar3;
						if (uVar26 != 0) {
							piVar27 = &((pWVar25._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
									pVVar15 = pWVar25.vtable + (*piVar27 + 1);
									goto code_r0x02c54dc8;
								}
								uVar26 = uVar26 - 1;
								piVar27 = piVar27 + 4;
							} while (uVar26 != 0);
						}
						pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Backend_IAccountService_TypeInfo,1);
		code_r0x02c54dc8:
						uVar26 = (*pVVar15.methodPtr)(pWVar24,pVVar15.method);
						if ((uVar26 & 1) != 0) {
							if ((Wardraft_Backend_PlayFabDisplayName_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Backend_PlayFabDisplayName.OnLoggedIn();
						}
					}
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar21 = Wardraft_Hub_WardraftHubLink.WaitIntegrity();
					this.__2__current = pSVar21;
					func_0x026009b8(&this.__2__current,pSVar21);
					iVar8 = 0xc;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 0xb;
				}
				goto code_r0x02c54e2c;
			}
			goto code_r0x02c54e48;
		case 0xc:
			this.__1__state = -1;
			return false;
		}
		pWVar33 = this.__8__1;
		if (pWVar33 == null) goto code_r0x02c54e48;
		if (pWVar33.done == false) {
			fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar35 < this._until_5__2) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar8 = 2;
				goto code_r0x02c54e2c;
			}
			pWVar33 = this.__8__1;
			if (pWVar33 == null) goto code_r0x02c54e48;
		}
		if (pWVar33.done == false) {
			iVar8 = 2;
			pWVar33.outcome = 2;
		}
		else {
			iVar8 = pWVar33.outcome;
		}
		if (((iVar8 == 0 & this._device_5__3) != 0) && (this._mp_5__4 != null)) {
			pWVar16 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass79_1_TypeInfo);
			System_Object.ctor(pWVar16);
			ppWVar32 = &this.__8__2;
			*ppWVar32 = pWVar16;
			func_0x026009b8(ppWVar32,pWVar16);
			pWVar16 = *ppWVar32;
			if (pWVar16 == null) goto code_r0x02c54e48;
			pWVar16.on = false;
			pSVar14 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(pSVar14,pWVar16, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass79_1_<LoginAndSync>b__4__, 0x0);
			pMVar22 = extraout_x1_00;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_01;
			}
			pSVar21 = Wardraft_Backend_BackendBoot.ProbeBrokerSwitch(pSVar14,pMVar22);
			this.__2__current = pSVar21;
			func_0x026009b8(&this.__2__current,pSVar21);
			iVar8 = 3;
		code_r0x02c54e2c:
			this.__1__state = iVar8;
			return true;
		}
		code_r0x02c549c0:
		if (this.__8__1 != null) {
			pWStack_48 = Wardraft_Backend_LoginOutcome_TypeInfo;
			uStack_40 = 0xffffffffffffffff;
			iStack_38 = this.__8__1.outcome;
			pSVar17 = System_Enum.ToString(&pWStack_48);
			pSVar17 = System_String.Concat("PlayFab login: ",pSVar17);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo);
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar18 = &Wardraft_Backend_BackendBoot._Status_k__BackingField;
			*ppSVar18 = pSVar17;
			func_0x026009b8(ppSVar18,pSVar17);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this.__8__1 == null) goto code_r0x02c54e48;
			pSVar28 = Wardraft_Backend_BackendBoot._Status_k__BackingField;
			bVar7 = System_String.IsNullOrEmpty(this.__8__1.err);
			pSVar17 = "[Backend] ";
			pSVar20 = "";
			if (!bVar7) {
				if (((this.__8__1 == null) || (pSVar20 = this.__8__1.err, pSVar20 == null)) || (pSVar19 = System_String.Split(pSVar20,10,0), pSVar19 == null)) goto code_r0x02c54e48;
				if ((int)pSVar19.Length == 0) goto code_r0x02c54e4c;
				pSVar20 = System_String.Concat(" (",pSVar19[0],")");
			}
			pSVar17 = System_String.Concat(pSVar17,pSVar28,pSVar20);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar17);
			if (this.__8__1 != null) {
				iVar8 = this.__8__1.outcome;
				if (iVar8 != 0) {
					if (iVar8 == 1) {
						pMVar22 = extraout_x1_02;
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar22 = extraout_x1_03;
						}
						Wardraft_Backend_BackendBoot.SetBanned(0x0,pMVar22);
					}
					return false;
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar24 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
				if (pWVar24 != null) {
					pWVar25 = pWVar24.klass;
					uVar5._0_1_ = (pWVar25._2).rank;
					uVar5._1_1_ = (pWVar25._2).minimumAlignment;
					uVar26 = (ulong)uVar5;
					if (uVar26 != 0) {
						piVar27 = &((pWVar25._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
								pVVar15 = pWVar25.vtable + (*piVar27 + 2);
								goto code_r0x02c54c50;
							}
							uVar26 = uVar26 - 1;
							piVar27 = piVar27 + 4;
						} while (uVar26 != 0);
					}
					pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pWVar24,Wardraft_Backend_IAccountService_TypeInfo,2);
		code_r0x02c54c50:
					pSVar17 = (*pVVar15.methodPtr)(pWVar24,pVVar15.method);
					if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Backend_SaveSync_TypeInfo);
					}
					pSVar17 = Wardraft_Backend_SaveSync.KeyOf(pSVar17);
					Wardraft_Backend_SaveSync.AccountKey = pSVar17;
					func_0x026009b8(Wardraft_Backend_SaveSync_TypeInfo.static_fields,pSVar17);
					if (this.customId != null) {
						pSVar28 = Wardraft_Backend_SaveSync.AccountKey;
						bVar7 = System_String.StartsWith(this.customId,"meta_");
						pSVar17 = "[Backend] PLAYFAB_LOGIN ok, account ";
						pSVar20 = " (Meta user)";
						if (!bVar7) {
							if ((this.customId == null) || (pSVar19 = System_String.Split(this.customId,0x5f,0), pSVar19 == null)) goto code_r0x02c54e48;
							if ((int)pSVar19.Length == 0) {
		code_r0x02c54e4c:
								ThrowIndexOutOfRangeException();
							}
							pSVar20 = System_String.Concat(" (",pSVar19[0],")");
						}
						pSVar17 = System_String.Concat(pSVar17,pSVar28,pSVar20);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar17);
						if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Loading_DeviceSetup.AfterLogin();
						pWVar10 = Wardraft_Backend_BackendBoot_TypeInfo;
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							pWVar10 = func_0x02600b6c();
						}
						pSVar21 = Wardraft_Backend_BackendBoot.ReadLoginTitleData(pWVar10);
						this.__2__current = pSVar21;
						func_0x026009b8(&this.__2__current,pSVar21);
						iVar8 = 5;
						goto code_r0x02c54e2c;
					}
				}
			}
		}
		code_r0x02c54e48:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<LoginAndSync>d__79_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<OgResync>d__70 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1774
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass70_0 <>8__1; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		Wardraft_Backend_BackendBoot___c__DisplayClass70_0_o *pWVar2;
		System_Action_bool__o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		Wardraft_Backend_BackendBoot_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		Wardraft_Backend_BackendBoot___c__DisplayClass70_0_o **ppWVar4;
		System_Nullable_DateTime__o SVar5;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (this.__8__1 == null) goto LAB_02c55188;
			if (this.__8__1.ok != false) {
				return false;
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar2 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass70_0_TypeInfo,method);
			System_Object.ctor(pWVar2);
			ppWVar4 = &this.__8__1;
			*ppWVar4 = pWVar2;
			func_0x026009b8(ppWVar4,pWVar2);
			if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
				func_0x02600b6c();
			}
			bVar1 = PlayFab_PlayFabClientAPI.IsClientLoggedIn();
			if (!bVar1) {
				return false;
			}
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar5 = Wardraft_Arsenal_OgBadgeSale.get_End();
			method = SVar5.value._dateData;
			if ((SVar5._0_8_ & 0xff) != 0) {
				pWVar2 = *ppWVar4;
				if (pWVar2 != null) {
					pWVar2.ok = false;
					__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
					System_Action<bool>.ctor(__this_00,pWVar2, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass70_0_<OgResync>b__0__, 0x0);
					method_01 = extraout_x1_00;
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_01 = extraout_x1_01;
					}
					pSVar3 = Wardraft_Backend_BackendBoot.OgServerTime(__this_00,method_01);
					this.__2__current = pSVar3;
					func_0x026009b8(&this.__2__current,pSVar3);
					this.__1__state = 1;
					return true;
				}
		LAB_02c55188:
				ThrowNullReferenceException();
			}
		}
		method_00 = Wardraft_Backend_BackendBoot_TypeInfo;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot.StartOgRetry(method_00);
		return false;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<OgResync>d__70_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<OgRetryLoop>d__69 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1775
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass69_1 <>8__1; // 0x20
	private BackendBoot.<>c__DisplayClass69_0 <>8__2; // 0x28
	private float <wait>5__2; // 0x30
	private int <attempt>5__3; // 0x34
	private float <until>5__4; // 0x38
	private float <u>5__5; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		MethodInfo *extraout_x1;

		if ((3 < this.__1__state - 1U) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot.ogRetrying = false;
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		bool bVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *pIVar4;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		Wardraft_Backend_BackendBoot___c__DisplayClass69_0_o *pWVar7;
		PlayFab_ClientModels_GetTitleDataRequest_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_Action_object__o *__this_02;
		System_Action_object__o *__this_03;
		System_Action_bool__o *pSVar8;
		System_Collections_IEnumerator_o *pSVar9;
		Wardraft_Backend_BackendBoot___c__DisplayClass69_1_o *pWVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *pMVar11;
		int iVar12;
		System_Object_array *pSVar13;
		float fVar14;
		int iStack_8c;
		ulonglong uStack_88;
		int aiStack_7c [3];
		Wardraft_Backend_BackendBoot__OgRetryLoop_d__69_o **ppWStack_70;
		System_Nullable_DateTime__o SStack_68;
		Wardraft_Backend_BackendBoot__OgRetryLoop_d__69_o *pWStack_58;

		pWStack_58 = this;
		ppWStack_70 = &pWStack_58;
		SStack_68 = (System_Nullable_DateTime__o)ZEXT816(0);
		aiStack_7c[1] = 0;
		aiStack_7c[2] = 0;
		switch(this.__1__state) {
		case 0:
			this._wait_5__2 = 10.0;
			this._attempt_5__3 = 1;
			iVar12 = 1;
			this.__1__state = -3;
			do {
				if (200 < iVar12) {
					Wardraft_Backend_BackendBoot_<OgRetryLoop>d__69.<>m__Finally1(this,method);
					return false;
				}
				pWVar7 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass69_0_TypeInfo);
				System_Object.ctor(pWVar7);
				pWStack_58.__8__2 = pWVar7;
				func_0x026009b8(&pWStack_58.__8__2,pWVar7);
				fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
				pWStack_58._until_5__4 = fVar14 + pWStack_58._wait_5__2;
		code_r0x02c55718:
				fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar14 < pWStack_58._until_5__4) {
					pWStack_58.__2__current = 0x0;
					func_0x026009b8(&pWStack_58.__2__current,0);
					pWStack_58.__1__state = 1;
					return true;
				}
				fVar14 = (float)NEON_fminnm(pWStack_58._wait_5__2 + pWStack_58._wait_5__2,0x42f00000);
				pWStack_58._wait_5__2 = fVar14;
				if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
					func_0x02600b6c();
				}
				bVar2 = PlayFab_PlayFabClientAPI.IsClientLoggedIn();
				method = extraout_x1_04;
				if (bVar2) {
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Backend_BackendBoot.ogEndRead != false) {
						if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						SStack_68 = Wardraft_Arsenal_OgBadgeSale.get_End();
						if ((SStack_68._0_8_ & 0xff) != 0) {
							pWVar10 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass69_1_TypeInfo);
							System_Object.ctor(pWVar10);
							pWStack_58.__8__1 = pWVar10;
							func_0x026009b8(&pWStack_58.__8__1,pWVar10);
							pWVar10 = pWStack_58.__8__1;
							pWVar10.tOk = false;
							pSVar8 = func_0x02600c80(System_Action<bool>_TypeInfo);
							System_Action<bool>.ctor(pSVar8,pWVar10, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass69_1_<OgRetryLoop>b__3__,null);
							pMVar11 = extraout_x1_09;
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar11 = extraout_x1_10;
							}
							pSVar9 = Wardraft_Backend_BackendBoot.OgServerTime(pSVar8,pMVar11);
							pWStack_58.__2__current = pSVar9;
							func_0x026009b8();
							iVar12 = 2;
							goto code_r0x02c55c58;
						}
					}
					pWVar7 = pWStack_58.__8__2;
					pWVar7.og = 0x0;
					pWVar7.ok = false;
					pWVar7.done = false;
					func_0x026009b8(&pWVar7.og,0);
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar12 = Wardraft_Backend_BackendBoot. _TitleDataCalls_k__BackingField;
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField = iVar12 + 1;
					__this_00 =  func_0x02600c80(PlayFab_ClientModels_GetTitleDataRequest_TypeInfo);
					PlayFab_ClientModels_GetTitleDataRequest.ctor(__this_00);
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<string>__ctor__);
					pSVar6 = "wd_og_badge_end";
					pMVar11 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar13 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pSVar13.Length) {
						__this_01._size = uVar1 + 1;
						pSVar13[(int)uVar1] = pSVar6;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar6, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar11 + 0x20) + 0xc0) + 0x70));
					}
					*(System_Collections_Generic_List_object__o **)(__this_00 + 0x18) = __this_01;
					func_0x026009b8(__this_00 + 0x18,__this_01);
					pWVar7 = pWStack_58.__8__2;
					__this_02 =  func_0x02600c80(System_Action<GetTitleDataResult>_TypeInfo);
					System_Action<object>.ctor(__this_02,pWVar7, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass69_0_<OgRetryLoop>b__0__, 0x0);
					pWVar7 = pWStack_58.__8__2;
					__this_03 = func_0x02600c80(System_Action<PlayFabError>_TypeInfo);
					System_Action<object>.ctor(__this_03,pWVar7, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass69_0_<OgRetryLoop>b__1__, 0x0);
					if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
						func_0x02600b6c();
					}
					PlayFab_PlayFabClientAPI.GetTitleData(__this_00,__this_02, __this_03,0x0, 0x0);
					fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
					pWStack_58._u_5__5 = fVar14 + 8.0;
					this = pWStack_58;
		code_r0x02c559c8:
					pWVar7 = this.__8__2;
					if (pWVar7.done == false) {
						fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
						if (fVar14 < pWStack_58._u_5__5) {
							pWStack_58.__2__current = 0x0;
							func_0x026009b8(&pWStack_58.__2__current,0);
							iVar12 = 3;
							goto code_r0x02c55c58;
						}
						pWVar7 = pWStack_58.__8__2;
						this = pWStack_58;
					}
					if (pWVar7.ok != false) {
						pSVar6 = pWVar7.og;
						if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Arsenal_OgBadgeSale.SetEnd(pSVar6);
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Backend_BackendBoot.ogEndRead = true;
						SStack_68 = Wardraft_Arsenal_OgBadgeSale.get_End();
						if ((SStack_68._0_8_ & 0xff) != 0) {
							pWVar7 = pWStack_58.__8__2;
							pWVar7.timeOk = false;
							pSVar8 = func_0x02600c80(System_Action<bool>_TypeInfo);
							System_Action<bool>.ctor(pSVar8,pWVar7, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass69_0_<OgRetryLoop>b__2__,null);
							pMVar11 = extraout_x1_06;
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar11 = extraout_x1_07;
							}
							pSVar9 = Wardraft_Backend_BackendBoot.OgServerTime(pSVar8,pMVar11);
							pWStack_58.__2__current = pSVar9;
							func_0x026009b8();
							iVar12 = 4;
		code_r0x02c55c58:
							pWStack_58.__1__state = iVar12;
							return true;
						}
						uStack_88 = CONCAT44(uStack_88._4_4_,pWStack_58._attempt_5__3);
						pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_88);
						pSVar6 = System_String.Format("[Backend] OG badge sale: retry {0} read ok, no end set (no countdown)",pIVar3);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log(pSVar6);
						pMVar11 = extraout_x1_08;
						break;
					}
					uStack_88 = CONCAT44(uStack_88._4_4_,this._attempt_5__3);
					pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_88);
					pSVar6 = System_String.Format("[Backend] OG badge sale: retry {0} title data failed",pIVar3);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log(pSVar6);
					method = extraout_x1_05;
				}
		code_r0x02c55a4c:
				iVar12 = pWStack_58._attempt_5__3 + 1;
				pWStack_58._attempt_5__3 = iVar12;
				this = pWStack_58;
			} while( true );
		case 1:
			this.__1__state = -3;
			goto code_r0x02c55718;
		case 2:
			this.__1__state = -3;
			if (this.__8__1.tOk == false) {
				uStack_88 = CONCAT44(uStack_88._4_4_,this._attempt_5__3);
				pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_88);
				pSVar6 = System_String.Format("[Backend] OG badge sale: retry {0} server time failed",pIVar3);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar6);
				method = extraout_x1_03;
				goto code_r0x02c55a4c;
			}
			aiStack_7c[0] = this._attempt_5__3;
			pIVar3 = func_0x02600b74(int_TypeInfo,aiStack_7c);
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_68 = Wardraft_Arsenal_OgBadgeSale.get_End();
			uStack_88 = (ulonglong) System_Nullable<DateTime>.get_Value(&SStack_68, Method_System_Nullable<DateTime>_get_Value__);
			pIVar4 = func_0x02600b74(System_DateTime_TypeInfo,&uStack_88);
			iStack_8c = Wardraft_Arsenal_OgBadgeSale.get_State();
			pIVar5 = func_0x02600b74(Wardraft_Arsenal_OgBadgeSale_Phase_TypeInfo,&iStack_8c);
			pSVar6 = System_String.Format("[Backend] OG badge sale: retry {0} ok (clock only), end {1:u}, {2}",pIVar3,pIVar4,pIVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar6);
			pMVar11 = extraout_x1_01;
			break;
		case 3:
			this.__1__state = -3;
			goto code_r0x02c559c8;
		case 4:
			this.__1__state = -3;
			if (this.__8__2.timeOk == false) {
				uStack_88 = CONCAT44(uStack_88._4_4_,this._attempt_5__3);
				pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_88);
				pSVar6 = System_String.Format("[Backend] OG badge sale: retry {0} server time failed",pIVar3);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar6);
				method = extraout_x1_02;
				goto code_r0x02c55a4c;
			}
			aiStack_7c[0] = this._attempt_5__3;
			pIVar3 = func_0x02600b74(int_TypeInfo,aiStack_7c);
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_68 = Wardraft_Arsenal_OgBadgeSale.get_End();
			uStack_88 = (ulonglong) System_Nullable<DateTime>.get_Value(&SStack_68, Method_System_Nullable<DateTime>_get_Value__);
			pIVar4 = func_0x02600b74(System_DateTime_TypeInfo,&uStack_88);
			iStack_8c = Wardraft_Arsenal_OgBadgeSale.get_State();
			pIVar5 = func_0x02600b74(Wardraft_Arsenal_OgBadgeSale_Phase_TypeInfo,&iStack_8c);
			pSVar6 = System_String.Format("[Backend] OG badge sale: retry {0} ok, end {1:u}, {2}",pIVar3,pIVar4,pIVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(pSVar6);
			pMVar11 = extraout_x1_00;
			break;
		default:
			goto LAB_02c556c4;
		}
		Wardraft_Backend_BackendBoot_<OgRetryLoop>d__69.<>m__Finally1(pWStack_58,pMVar11);
		LAB_02c556c4:
		return false;
	}

	private void <>m__Finally1()
	{
		MethodInfo *extraout_x1;

		this.__1__state = -1;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot.ogRetrying = false;
		return;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<OgRetryLoop>d__69_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<OgServerTime>d__51 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1776
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass51_0 <>8__1; // 0x20
	public Action<bool> result; // 0x28
	private float <tu>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		Wardraft_Backend_BackendBoot___c__DisplayClass51_0_o *pWVar1;
		PlayFab_ClientModels_GetTimeRequest_o *__this_00;
		System_Action_object__o *__this_01;
		System_Action_object__o *__this_02;
		MethodInfo *extraout_x1;
		System_Action_bool__o *pSVar2;
		Wardraft_Backend_BackendBoot___c__DisplayClass51_0_o **ppWVar3;
		float fVar4;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar1 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass51_0_TypeInfo,method);
			System_Object.ctor(pWVar1);
			ppWVar3 = &this.__8__1;
			*ppWVar3 = pWVar1;
			func_0x026009b8(ppWVar3,pWVar1);
			pWVar1 = *ppWVar3;
			if (pWVar1 == null) goto LAB_02c56140;
			pWVar1.ok = false;
			pWVar1.done = false;
			__this_00 =  func_0x02600c80(PlayFab_ClientModels_GetTimeRequest_TypeInfo);
			PlayFab_ClientModels_GetTimeRequest.ctor(__this_00);
			pWVar1 = *ppWVar3;
			__this_01 = func_0x02600c80(System_Action<GetTimeResult>_TypeInfo);
			System_Action<object>.ctor(__this_01,pWVar1, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass51_0_<OgServerTime>b__0__, 0x0);
			pWVar1 = *ppWVar3;
			__this_02 = func_0x02600c80(System_Action<PlayFabError>_TypeInfo);
			System_Action<object>.ctor(__this_02,pWVar1, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass51_0_<OgServerTime>b__1__, 0x0);
			if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
				func_0x02600b6c();
			}
			PlayFab_PlayFabClientAPI.GetTime(__this_00,__this_01, __this_02,0x0, 0x0);
			fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
			this._tu_5__2 = fVar4 + 8.0;
		}
		pWVar1 = this.__8__1;
		if (pWVar1 != null) {
			if (pWVar1.done == false) {
				fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar4 < this._tu_5__2) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				pWVar1 = this.__8__1;
				if (pWVar1 == null) goto LAB_02c56140;
			}
			pSVar2 = this.result;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pWVar1.ok,pSVar2.method);
				return false;
			}
		}
		LAB_02c56140:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<OgServerTime>d__51_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<ProbeBrokerSwitch>d__75 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1777
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass75_0 <>8__1; // 0x20
	public Action<bool> into; // 0x28
	private PlayFabBrokerTransport <t>5__2; // 0x30
	private float <u>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		bool bVar2;
		Wardraft_Backend_BackendBoot___c__DisplayClass75_0_o *pWVar3;
		Wardraft_Backend_PlayFabBrokerTransport_o *pWVar4;
		System_Action_bool__string__o *done;
		Wardraft_Backend_PlayFabBrokerTransport_o *__this_00;
		System_String_o *pSVar5;
		System_String_o **ppSVar6;
		System_Action_string__o *done_00;
		Wardraft_Backend_PlayFabBrokerTransport_o *__this_01;
		MethodInfo *extraout_x1;
		longlong lVar7;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		longlong lVar8;
		code *pcVar9;
		System_Action_bool__o *pSVar10;
		Wardraft_Backend_BackendBoot___c__DisplayClass75_0_o **ppWVar11;
		Wardraft_Backend_PlayFabBrokerTransport_o **ppWVar12;
		float fVar13;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
		LAB_02c56384:
			pWVar3 = this.__8__1;
			if (pWVar3 != null) {
				if (pWVar3.d == false) {
					fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
					if (fVar13 < this._u_5__3) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 2;
						return true;
					}
					pWVar3 = this.__8__1;
					if (pWVar3 == null) goto LAB_02c56578;
				}
				pSVar5 = "";
				if (pWVar3.sw != null) {
					pSVar5 = pWVar3.sw;
				}
				if (pSVar5 != null) {
					pSVar10 = this.into;
					pSVar5 = System_String.Trim(pSVar5);
					bVar2 = System_String.op_Equality(pSVar5,"1");
					if (pSVar10 != null) {
						lVar8 = pSVar10.method_code;
						pcVar9 = (code *)pSVar10.invoke_impl;
						lVar7 = pSVar10.method;
						goto LAB_02c56560;
					}
				}
			}
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
			}
			else {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				pWVar3 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass75_0_TypeInfo,method);
				System_Object.ctor(pWVar3);
				ppWVar11 = &this.__8__1;
				*ppWVar11 = pWVar3;
				func_0x026009b8(ppWVar11,pWVar3);
				pWVar4 =  func_0x02600c80(Wardraft_Backend_PlayFabBrokerTransport_TypeInfo);
				System_Object.ctor(pWVar4);
				ppWVar12 = &this._t_5__2;
				*ppWVar12 = pWVar4;
				func_0x026009b8(ppWVar12,pWVar4);
				pWVar3 = *ppWVar11;
				if (pWVar3 == null) goto LAB_02c56578;
				pWVar3.json = 0x0;
				pWVar3.d = false;
				pWVar3.reached = false;
				func_0x026009b8(&pWVar3.json,0);
				pWVar4 = *ppWVar12;
				pWVar3 = *ppWVar11;
				done = func_0x02600c80(System_Action<bool,_string>_TypeInfo);
				System_Action<bool,_object>.ctor(done,pWVar3, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass75_0_<ProbeBrokerSwitch>b__0__,null);
				if (pWVar4 == null) goto LAB_02c56578;
				Wardraft_Backend_PlayFabBrokerTransport.Call(__this_00,"wdStatus", 0x0,done,in_x4);
				fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
				this._u_5__3 = fVar13 + 10.0;
			}
			pWVar3 = this.__8__1;
			if (pWVar3 == null) goto LAB_02c56578;
			if (pWVar3.d == false) {
				fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar13 < this._u_5__3) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				pWVar3 = this.__8__1;
				if (pWVar3 == null) goto LAB_02c56578;
			}
			if (((pWVar3.reached != false) && (pWVar3.json != null)) && (bVar2 = System_String.Contains(pWVar3.json,"\"broker\":true"), bVar2)) {
				if ((this.__8__1 == null) || (pSVar5 = this.__8__1.json, pSVar5 == null)) goto LAB_02c56578;
				bVar2 = System_String.Contains(pSVar5,"\"ready\":true");
				if (bVar2) {
					if (this.__8__1 == null) goto LAB_02c56578;
					ppSVar6 = &this.__8__1.sw;
					*ppSVar6 = 0x0;
					func_0x026009b8(ppSVar6,0);
					pWVar3 = this.__8__1;
					if (pWVar3 == null) goto LAB_02c56578;
					pWVar3.d = false;
					pWVar4 = this._t_5__2;
					done_00 = func_0x02600c80(System_Action<string>_TypeInfo);
					method_00 = 0x0;
					System_Action<object>.ctor(done_00,pWVar3, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass75_0_<ProbeBrokerSwitch>b__1__,null);
					if (pWVar4 == null) goto LAB_02c56578;
					Wardraft_Backend_PlayFabBrokerTransport.TitleValue(__this_01,"wd_broker_on",done_00,method_00);
					fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
					this._u_5__3 = fVar13 + 8.0;
					goto LAB_02c56384;
				}
			}
			pSVar10 = this.into;
			if (pSVar10 != null) {
				pcVar9 = (code *)pSVar10.invoke_impl;
				lVar8 = pSVar10.method_code;
				lVar7 = pSVar10.method;
				bVar2 = false;
		LAB_02c56560:
				(*pcVar9)(lVar8,bVar2,lVar7);
				return false;
			}
		}
		LAB_02c56578:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<ProbeBrokerSwitch>d__75_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<QuitNotVerified>d__120 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1778
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Action_o *pSVar1;
		float fVar2;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = Wardraft_Backend_BackendBoot.TestQuitHook;
			if (pSVar1 == null) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Application.Quit();
			}
			else {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar1 = Wardraft_Backend_BackendBoot.TestQuitHook;
				}
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			}
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			Wardraft_Backend_BackendBoot._QuitRequested_k__BackingField = true;
			Wardraft_Backend_BackendNotice.Show("WARDRAFT couldn't verify your purchase.",method);
			fVar2 = Wardraft_Backend_BackendBoot.EntitlementTimeScale;
			if (fVar2 <= 0.001) {
				fVar2 = 0.001;
			}
			__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(__this_00,fVar2 * 4.0);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			this.__1__state = 1;
			return true;
		}
		return false;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<QuitNotVerified>d__120_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<ReadLoginTitleData>d__66 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1779
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass66_0 <>8__1; // 0x20
	private float <until>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Backend_BackendBoot___c__DisplayClass66_0_o *pWVar4;
		System_Collections_Generic_Dictionary_string__string__o *__this_00;
		System_Collections_Generic_Dictionary_string__string__o **ppSVar5;
		Wardraft_Backend_BackendBoot_c *pWVar6;
		PlayFab_ClientModels_GetTitleDataRequest_o *__this_01;
		System_Collections_Generic_List_object__o *__this_02;
		System_Action_object__o *__this_03;
		System_Action_object__o *__this_04;
		MethodInfo *extraout_x1;
		Wardraft_Backend_BackendBoot_StaticFields *pWVar7;
		Wardraft_Backend_BackendBoot___c__DisplayClass66_0_o **ppWVar8;
		System_String_array *collection;
		float fVar9;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar4 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass66_0_TypeInfo,method);
			System_Object.ctor(pWVar4);
			ppWVar8 = &this.__8__1;
			*ppWVar8 = pWVar4;
			func_0x026009b8(ppWVar8,pWVar4);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
			pWVar7.loginTitleFresh = false;
			pWVar7.loginTitleOk = false;
			__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
			ppSVar5 = &Wardraft_Backend_BackendBoot.loginTitle;
			*ppSVar5 = __this_00;
			func_0x026009b8(ppSVar5,__this_00);
			if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
				func_0x02600b6c();
			}
			bVar3 = PlayFab_PlayFabClientAPI.IsClientLoggedIn();
			if (!bVar3) {
				return false;
			}
			pWVar4 = *ppWVar8;
			if (pWVar4 == null) goto LAB_02c571f0;
			pWVar4.ok = false;
			pWVar4.done = false;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4.got = Wardraft_Backend_BackendBoot.loginTitle;
			func_0x026009b8(&pWVar4.got);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Backend_BackendBoot._LoginTitleReads_k__BackingField;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Backend_BackendBoot_TypeInfo;
			Wardraft_Backend_BackendBoot._LoginTitleReads_k__BackingField = iVar1 + 1;
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Backend_BackendBoot_TypeInfo;
			}
			iVar1 = pWVar6.static_fields._TitleDataCalls_k__BackingField;
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Backend_BackendBoot_TypeInfo;
			}
			pWVar6.static_fields._TitleDataCalls_k__BackingField = iVar1 + 1;
			__this_01 =  func_0x02600c80(PlayFab_ClientModels_GetTitleDataRequest_TypeInfo);
			PlayFab_ClientModels_GetTitleDataRequest.ctor(__this_01);
			collection = Wardraft_Backend_BackendBoot.LoginTitleKeys;
			__this_02 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_02,collection, Method_System_Collections_Generic_List<string>__ctor__);
			*(System_Collections_Generic_List_object__o **)(__this_01 + 0x18) = __this_02;
			func_0x026009b8(__this_01 + 0x18,__this_02);
			pWVar4 = *ppWVar8;
			__this_03 =  func_0x02600c80(System_Action<GetTitleDataResult>_TypeInfo);
			System_Action<object>.ctor(__this_03,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass66_0_<ReadLoginTitleData>b__0__, 0x0);
			pWVar4 = *ppWVar8;
			__this_04 = func_0x02600c80(System_Action<PlayFabError>_TypeInfo);
			System_Action<object>.ctor(__this_04,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass66_0_<ReadLoginTitleData>b__1__, 0x0);
			if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
				func_0x02600b6c();
			}
			PlayFab_PlayFabClientAPI.GetTitleData(__this_01,__this_03, __this_04,0x0, 0x0);
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar9 + 8.0;
		}
		pWVar4 = this.__8__1;
		if (pWVar4 == null) {
		LAB_02c571f0:
			ThrowNullReferenceException();
		}
		if (pWVar4.done == false) {
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar9 < this._until_5__2) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			pWVar4 = this.__8__1;
			if (pWVar4 == null) goto LAB_02c571f0;
		}
		bVar3 = pWVar4.ok;
		bVar2 = pWVar4.done;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo);
		}
		pWVar7 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
		pWVar7.loginTitleOk = (bool)(bVar2 & bVar3);
		pWVar7.loginTitleFresh = true;
		return false;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<ReadLoginTitleData>d__66_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<ReadPhotonAuthSwitches>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1780
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private BackendBoot.<>c__DisplayClass50_0 <>8__1; // 0x20
	private BackendBoot.<>c__DisplayClass50_1 <>8__2; // 0x28
	private float <u>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		ulong uVar2;
		bool bVar3;
		Wardraft_Backend_BackendBoot___c__DisplayClass50_0_o *pWVar4;
		System_String_o **ppSVar5;
		System_Collections_Generic_Dictionary_string__string__o *pSVar6;
		Wardraft_Backend_BackendBoot___c__DisplayClass50_1_o **ppWVar7;
		PlayFab_ClientModels_GetTitleDataRequest_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_Action_object__o *__this_02;
		System_Action_object__o *__this_03;
		Wardraft_Backend_BackendBoot___c__DisplayClass50_1_o *pWVar8;
		System_Action_bool__o *__this_04;
		System_Collections_IEnumerator_o *pSVar9;
		System_Object_array *pSVar10;
		long lVar11;
		Il2CppObject *pIVar12;
		Wardraft_Backend_BackendBoot_c *pWVar13;
		System_String_array *values;
		undefined8 uVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar15;
		uint uVar16;
		Wardraft_Backend_BackendBoot_StaticFields *pWVar17;
		Wardraft_Backend_BackendBoot___c__DisplayClass50_0_o **ppWVar18;
		System_String_o *pSVar19;
		System_String_o *pSVar20;
		float fVar21;
		int iStack_5c;
		System_DateTime_o SStack_58;
		System_Nullable_DateTime__o SStack_50;

		SStack_50 = (System_Nullable_DateTime__o)ZEXT816(0);
		SStack_58._dateData = 0;
		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			ppWVar7 = &this.__8__2;
			pWVar8 = *ppWVar7;
			this.__1__state = -1;
			if (pWVar8 == null) goto LAB_02c58048;
			if (pWVar8.tDone == false) {
				if (pWVar8.CS___8__locals1 == null) goto LAB_02c58048;
				pWVar8.CS___8__locals1.timeOk = false;
			}
			*ppWVar7 = 0x0;
			func_0x026009b8(ppWVar7,0);
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
			}
			else {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				pWVar4 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass50_0_TypeInfo,method);
				System_Object.ctor(pWVar4);
				ppWVar18 = &this.__8__1;
				*ppWVar18 = pWVar4;
				func_0x026009b8(ppWVar18,pWVar4);
				if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
					func_0x02600b6c();
				}
				bVar3 = PlayFab_PlayFabClientAPI.IsClientLoggedIn();
				if (!bVar3) {
					return false;
				}
				pWVar4 = *ppWVar18;
				if (pWVar4 == null) goto LAB_02c58048;
				pWVar4.f = 0x0;
				pWVar4.ok = false;
				pWVar4.done = false;
				func_0x026009b8(&pWVar4.f,0);
				if (*ppWVar18 == null) goto LAB_02c58048;
				ppSVar5 = &(*ppWVar18).v;
				*ppSVar5 = 0x0;
				func_0x026009b8(ppSVar5,0);
				if (*ppWVar18 == null) goto LAB_02c58048;
				ppSVar5 = &(*ppWVar18).og;
				*ppSVar5 = 0x0;
				func_0x026009b8(ppSVar5,0);
				uVar16 = (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished;
				if (uVar16 == 0) {
					func_0x02600b6c();
					uVar16 = (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished;
				}
				pWVar17 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
				if (pWVar17.loginTitleFresh == false) {
					if (uVar16 == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_Backend_BackendBoot. _TitleDataCalls_k__BackingField;
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField = iVar1 + 1;
					__this_00 =  func_0x02600c80(PlayFab_ClientModels_GetTitleDataRequest_TypeInfo);
					PlayFab_ClientModels_GetTitleDataRequest.ctor(__this_00);
					__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(__this_01, Method_System_Collections_Generic_List<string>__ctor__);
					pSVar19 = "wd_photon_auth";
					pMVar15 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar10 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					uVar16 = __this_01._size;
					if (uVar16 < (uint)pSVar10.Length) {
						__this_01._size = uVar16 + 1;
						pSVar10[(int)uVar16] = pSVar19;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar19, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
					}
					pSVar19 = "wd_photon_auth_voice";
					pMVar15 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar10 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					uVar16 = __this_01._size;
					if (uVar16 < (uint)pSVar10.Length) {
						__this_01._size = uVar16 + 1;
						pSVar10[(int)uVar16] = pSVar19;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar19, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
					}
					pSVar19 = "wd_og_badge_end";
					pMVar15 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar10 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					uVar16 = __this_01._size;
					if (uVar16 < (uint)pSVar10.Length) {
						__this_01._size = uVar16 + 1;
						pSVar10[(int)uVar16] = pSVar19;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_01,pSVar19, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
					}
					*(System_Collections_Generic_List_object__o **)(__this_00 + 0x18) = __this_01;
					func_0x026009b8(__this_00 + 0x18,__this_01);
					pWVar4 = *ppWVar18;
					__this_02 =  func_0x02600c80(System_Action<GetTitleDataResult>_TypeInfo);
					System_Action<object>.ctor(__this_02,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass50_0_<ReadPhotonAuthSwitches>b__0__,null);
					pWVar4 = *ppWVar18;
					__this_03 = func_0x02600c80(System_Action<PlayFabError>_TypeInfo);
					System_Action<object>.ctor(__this_03,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass50_0_<ReadPhotonAuthSwitches>b__1__,null);
					if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
						func_0x02600b6c();
					}
					PlayFab_PlayFabClientAPI.GetTitleData(__this_00,__this_02, __this_03,0x0, 0x0);
				}
				else {
					if (uVar16 == 0) {
						func_0x02600b6c();
						pWVar17 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
					}
					pWVar13 = Wardraft_Backend_BackendBoot_TypeInfo;
					pWVar17.loginTitleFresh = false;
					pWVar4 = *ppWVar18;
					if (pWVar4 == null) goto LAB_02c58048;
					bVar3 = pWVar17.loginTitleOk;
					pWVar4.ok = bVar3;
					if (bVar3 != false) {
						if ((pWVar13._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = *ppWVar18;
							if (pWVar4 == null) goto LAB_02c58048;
							pWVar17 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
						}
						if (pWVar17.loginTitle == null) goto LAB_02c58048;
						System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar17.loginTitle, "wd_photon_auth",(Il2CppObject **)&pWVar4.f,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
						if ((*ppWVar18 == null) || (pSVar6 = Wardraft_Backend_BackendBoot.loginTitle, pSVar6 == null)) goto LAB_02c58048;
						System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar6, "wd_photon_auth_voice",(Il2CppObject **)&(*ppWVar18).v,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
						if ((*ppWVar18 == null) || (pSVar6 = Wardraft_Backend_BackendBoot.loginTitle, pSVar6 == null)) goto LAB_02c58048;
						System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar6, "wd_og_badge_end",(Il2CppObject **)&(*ppWVar18).og,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
						pWVar4 = *ppWVar18;
						if (pWVar4 == null) goto LAB_02c58048;
					}
					pWVar4.done = true;
				}
				fVar21 = UnityEngine_Time.get_realtimeSinceStartup();
				this._u_5__2 = fVar21 + 8.0;
			}
			pWVar4 = this.__8__1;
			if (pWVar4 == null) goto LAB_02c58048;
			if (pWVar4.done == false) {
				fVar21 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar21 < this._u_5__2) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				pWVar4 = this.__8__1;
				if (pWVar4 == null) goto LAB_02c58048;
			}
			pWVar4.timeOk = false;
			if (pWVar4.ok != false) {
				pSVar19 = pWVar4.og;
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Arsenal_OgBadgeSale.SetEnd(pSVar19);
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot.ogEndRead = true;
				pWVar4 = this.__8__1;
				if (pWVar4 == null) goto LAB_02c58048;
			}
			if (pWVar4.ok != false) {
				if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_50 = Wardraft_Arsenal_OgBadgeSale.get_End();
				if ((SStack_50._0_8_ & 0xff) != 0) {
					pWVar8 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass50_1_TypeInfo);
					System_Object.ctor(pWVar8);
					ppWVar7 = &this.__8__2;
					*ppWVar7 = pWVar8;
					func_0x026009b8(ppWVar7,pWVar8);
					if (*ppWVar7 != null) {
						(*ppWVar7).CS___8__locals1 = this.__8__1;
						func_0x026009b8();
						pWVar8 = *ppWVar7;
						if (pWVar8 != null) {
							pWVar8.tDone = false;
							__this_04 = func_0x02600c80(System_Action<bool>_TypeInfo);
							System_Action<bool>.ctor(__this_04,pWVar8, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass50_1_<ReadPhotonAuthSwitches>b__2__,null);
							pMVar15 = extraout_x1_00;
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar15 = extraout_x1_01;
							}
							pSVar9 = Wardraft_Backend_BackendBoot.OgServerTime(__this_04,pMVar15);
							this.__2__current = pSVar9;
							func_0x026009b8(&this.__2__current,pSVar9);
							this.__1__state = 2;
							return true;
						}
					}
					goto LAB_02c58048;
				}
			}
		}
		pSVar10 = func_0x02600adc(object___TypeInfo,5);
		pSVar19 = "[Backend] OG badge sale: read {0}, end '{1}' -> {2}, server time {3}, {4}";
		if (this.__8__1 == null) goto LAB_02c58048;
		ppSVar5 = &"FAILED";
		if (this.__8__1.ok != false) {
			ppSVar5 = &"ok";
		}
		if (pSVar10 == null) goto LAB_02c58048;
		pSVar20 = *ppSVar5;
		if ((pSVar20 != null) && (lVar11 = func_0x02600b70(pSVar20,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c58050;
		if ((int)pSVar10.Length == 0) goto LAB_02c5804c;
		pSVar10[0] = pSVar20;
		func_0x026009b8(pSVar10.m_Items,pSVar20);
		if (this.__8__1 == null) goto LAB_02c58048;
		pSVar20 = this.__8__1.og;
		if ((pSVar20 != null) && (lVar11 = func_0x02600b70(pSVar20,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) {
		LAB_02c58050:
			uVar14 = func_0x02600cac();
			FUN_02600b5c(uVar14,0);
		}
		if ((uint)pSVar10.Length < 2) goto LAB_02c5804c;
		pSVar10[1] = pSVar20;
		func_0x026009b8(pSVar10.m_Items + 1,pSVar20);
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_50 = Wardraft_Arsenal_OgBadgeSale.get_End();
		pSVar20 = "none";
		if ((SStack_50._0_8_ & 0xff) != 0) {
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_50 = Wardraft_Arsenal_OgBadgeSale.get_End();
			SStack_58 = System_Nullable<DateTime>.get_Value(&SStack_50, Method_System_Nullable<DateTime>_get_Value__);
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_DateTime_TypeInfo);
			}
			pSVar20 = System_DateTime.ToString(&SStack_58,"u");
		}
		if ((pSVar20 != null) && (lVar11 = func_0x02600b70(pSVar20,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c58050;
		if ((uint)pSVar10.Length < 3) goto LAB_02c5804c;
		pSVar10[2] = pSVar20;
		func_0x026009b8(pSVar10.m_Items + 2,pSVar20);
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Arsenal_OgBadgeSale.get_HasServerTime();
		pSVar20 = "none";
		if (bVar3) {
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_58 = Wardraft_Arsenal_OgBadgeSale.get_ServerNow();
			if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_DateTime_TypeInfo);
			}
			pSVar20 = System_DateTime.ToString(&SStack_58,"u");
		}
		if ((pSVar20 != null) && (lVar11 = func_0x02600b70(pSVar20,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c58050;
		if ((uint)pSVar10.Length < 4) goto LAB_02c5804c;
		pSVar10[3] = pSVar20;
		func_0x026009b8(pSVar10.m_Items + 3,pSVar20);
		if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iStack_5c = Wardraft_Arsenal_OgBadgeSale.get_State();
		pIVar12 = func_0x02600b74(Wardraft_Arsenal_OgBadgeSale_Phase_TypeInfo,&iStack_5c);
		if ((pIVar12 != null) && (lVar11 = func_0x02600b70(pIVar12,(((pSVar10.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02c58050;
		if ((uint)pSVar10.Length < 5) goto LAB_02c5804c;
		pSVar10[4] = pIVar12;
		func_0x026009b8(pSVar10.m_Items + 4,pIVar12);
		pSVar19 = System_String.Format(pSVar19,pSVar10);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar19);
		if (this.__8__1 == null) goto LAB_02c58048;
		if (this.__8__1.ok == false) {
		LAB_02c57e0c:
			pWVar13 = Wardraft_Backend_BackendBoot_TypeInfo;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				pWVar13 = func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.StartOgRetry(pWVar13);
		}
		else {
			if ((Wardraft_Arsenal_OgBadgeSale_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SStack_50 = Wardraft_Arsenal_OgBadgeSale.get_End();
			if ((SStack_50._0_8_ & 0xff) != 0) {
				if (this.__8__1 == null) goto LAB_02c58048;
				if (this.__8__1.timeOk == false) goto LAB_02c57e0c;
			}
		}
		if (this.__8__1 != null) {
			pSVar20 = this.__8__1.f;
			pSVar19 = "";
			if (pSVar20 != null) {
				pSVar19 = pSVar20;
			}
			if (pSVar19 != null) {
				pSVar19 = System_String.Trim(pSVar19);
				bVar3 = System_String.op_Equality(pSVar19,"1");
				if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Backend_PhotonTickets_TypeInfo);
				}
				Wardraft_Backend_PhotonTickets.FusionAuthOn = bVar3;
				if (this.__8__1 != null) {
					pSVar20 = this.__8__1.v;
					pSVar19 = "";
					if (pSVar20 != null) {
						pSVar19 = pSVar20;
					}
					if (pSVar19 != null) {
						pSVar19 = System_String.Trim(pSVar19);
						bVar3 = System_String.op_Equality(pSVar19,"1");
						if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Backend_PhotonTickets_TypeInfo);
						}
						Wardraft_Backend_PhotonTickets.VoiceAuthOn = bVar3;
						values = func_0x02600adc(string___TypeInfo,5);
						if (values != null) {
							if ((int)values.Length != 0) {
								values[0] = "[Backend] FUSION_AUTH switch ";
								func_0x026009b8(values.m_Items);
								bVar3 = Wardraft_Backend_PhotonTickets.FusionAuthOn;
								ppSVar5 = &"off";
								uVar2 = (ulong)bVar3 ^ 1;
								if (bVar3 != false) {
									ppSVar5 = &"ON";
									uVar2 = (ulong)bVar3;
								}
								if ((uint)uVar2 < (uint)values.Length) {
									values[uVar2] = *ppSVar5;
									func_0x026009b8();
									if (2 < (uint)values.Length) {
										values[2] = ", VOICE_AUTH switch ";
										func_0x026009b8();
										if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										ppSVar5 = &"off";
										if (Wardraft_Backend_PhotonTickets.VoiceAuthOn != false)
										{
											ppSVar5 = &"ON";
										}
										if (3 < (uint)values.Length) {
											values[3] = *ppSVar5;
											func_0x026009b8(values.m_Items + 3);
											if (4 < (uint)values.Length) {
												values[4] = " (Title Data)";
												func_0x026009b8();
												pSVar19 = System_String.Concat(values);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar19);
												return false;
											}
										}
									}
								}
							}
		LAB_02c5804c:
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02c58048:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<ReadPhotonAuthSwitches>d__50_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<RunBroker>d__76 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1781
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MetaPlatform mp; // 0x20
	public Action<LoginOutcome> into; // 0x28
	private BackendBoot.<>c__DisplayClass76_0 <>8__1; // 0x30
	private BrokerLogin <bl>5__2; // 0x38
	private float <u>5__3; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		Wardraft_Backend_IBrokerTransport_o *t;
		System_Action_Action_string___o *getProof;
		Wardraft_Backend_BrokerLogin_o *__this_00;
		System_Collections_IEnumerator_o *pSVar2;
		System_String_array *values;
		Wardraft_Backend_BackendBoot___c__DisplayClass76_0_o *pWVar3;
		Wardraft_Backend_PlayFabAccount_o *pWVar4;
		System_Action_T1__T2__T3__o *__this_01;
		Wardraft_Backend_BackendBoot_c *pWVar5;
		longlong lVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		undefined8 uVar7;
		MethodInfo *in_x2;
		longlong lVar8;
		MethodInfo *in_x5;
		System_Action_LoginOutcome__o *pSVar9;
		code *pcVar10;
		Wardraft_Backend_BrokerLogin_o **ppWVar11;
		Wardraft_Backend_BackendBoot___c__DisplayClass76_0_o **ppWVar12;
		Wardraft_Backend_MetaPlatform_o *object;
		System_String_o *pSVar13;
		float fVar14;
		Wardraft_Backend_BrokerLogin_Result_c *pWStack_58;
		undefined8 uStack_50;
		int iStack_48;
		undefined4 uStack_34;

		uStack_34 = 0;
		iVar1 = this.__1__state;
		if (iVar1 != 2) {
			if (iVar1 != 1) {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				t =  func_0x02600c80(Wardraft_Backend_PlayFabBrokerTransport_TypeInfo,method);
				System_Object.ctor(t);
				object = this.mp;
				getProof =  func_0x02600c80(System_Action<Action<string>>_TypeInfo);
				System_Action<object>.ctor(getProof,object, (longlong)Method_Wardraft_Backend_MetaPlatform_GetUserProof__, 0x0);
				if (this.mp != null) {
					pSVar13 = this.mp._UserId_k__BackingField;
					if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_Backend_MinVersion.get_VersionCode();
					__this_00 =  func_0x02600c80(Wardraft_Backend_BrokerLogin_TypeInfo);
					Wardraft_Backend_BrokerLogin.ctor(__this_00,t,getProof,pSVar13,iVar1,in_x5);
					ppWVar11 = &this._bl_5__2;
					*ppWVar11 = __this_00;
					func_0x026009b8(ppWVar11,__this_00);
					if (*ppWVar11 != null) {
						pSVar2 = Wardraft_Backend_BrokerLogin.Run(*ppWVar11,method_00);
						this.__2__current = pSVar2;
						func_0x026009b8(&this.__2__current,pSVar2);
						this.__1__state = 1;
						return true;
					}
				}
				goto LAB_02c58814;
			}
			this.__1__state = -1;
			values = func_0x02600adc(string___TypeInfo,5);
			if (values == null) goto LAB_02c58814;
			if ((int)values.Length == 0) goto LAB_02c58818;
			values[0] = "[Backend] ACCOUNT_PROOF broker: ";
			func_0x026009b8();
			if (this._bl_5__2 == null) goto LAB_02c58814;
			iStack_48 = this._bl_5__2._Outcome_k__BackingField;
			pWStack_58 = Wardraft_Backend_BrokerLogin_Result_TypeInfo;
			uStack_50 = 0xffffffffffffffff;
			pSVar13 = System_Enum.ToString(&pWStack_58);
			if ((uint)values.Length < 2) {
		LAB_02c58818:
				ThrowIndexOutOfRangeException();
			}
			values[1] = pSVar13;
			func_0x026009b8(values.m_Items + 1,pSVar13);
			if ((uint)values.Length < 3) goto LAB_02c58818;
			values[2] = " (";
			func_0x026009b8();
			if (this._bl_5__2 == null) goto LAB_02c58814;
			if ((uint)values.Length < 4) goto LAB_02c58818;
			values[3] = this._bl_5__2._Trace_k__BackingField;
			func_0x026009b8(values.m_Items + 3);
			if ((uint)values.Length < 5) goto LAB_02c58818;
			values[4] = ")";
			func_0x026009b8();
			pSVar13 = System_String.Concat(values);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar13);
			pWVar3 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass76_0_TypeInfo);
			System_Object.ctor(pWVar3);
			ppWVar12 = &this.__8__1;
			*ppWVar12 = pWVar3;
			func_0x026009b8(ppWVar12,pWVar3);
			if (this._bl_5__2 == null) goto LAB_02c58814;
			switch(this._bl_5__2._Outcome_k__BackingField) {
			case 0:
				pWVar3 = *ppWVar12;
				if (pWVar3 == null) goto LAB_02c58814;
				pWVar3.d = false;
				pWVar3.o = 2;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (this.mp == null) goto LAB_02c58814;
				pWVar4 =  Wardraft_Backend_BackendBoot._Account_k__BackingField;
				pSVar13 = System_String.Concat("meta_",this.mp._UserId_k__BackingField);
				pWVar3 = *ppWVar12;
				__this_01 =  func_0x02600c80(System_Action<LoginOutcome,_string,_string>_TypeInfo);
				System_Action<Int32Enum,_object,_object>.ctor(__this_01,pWVar3, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass76_0_<RunBroker>b__0__, 0x0);
				if (pWVar4 == null) goto LAB_02c58814;
				if (pWVar4.klass != Wardraft_Backend_PlayFabAccount_TypeInfo) {
					ThrowInvalidCastException();
				}
				Wardraft_Backend_PlayFabAccount.Login(pWVar4,pSVar13,false,__this_01);
				fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
				this._u_5__3 = fVar14 + 12.0;
				goto code_r0x02c58358;
			case 1:
			case 2:
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 =  Wardraft_Backend_BackendBoot._Account_k__BackingField;
				if ((pWVar4 != null) && (pWVar4.klass == Wardraft_Backend_PlayFabAccount_TypeInfo)) {
					if (this._bl_5__2 == null) goto LAB_02c58814;
					Wardraft_Backend_PlayFabAccount.Adopt(pWVar4,this._bl_5__2._PlayFabId_k__BackingField);
				}
				pSVar9 = this.into;
				if (pSVar9 == null) goto LAB_02c58814;
				pcVar10 = (code *)pSVar9.invoke_impl;
				lVar6 = pSVar9.method_code;
				lVar8 = pSVar9.method;
				uVar7 = 0;
				break;
			default:
				pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot.SignOutThrowaway(pWVar5);
				pSVar9 = this.into;
				if (pSVar9 == null) goto LAB_02c58814;
				pcVar10 = (code *)pSVar9.invoke_impl;
				lVar6 = pSVar9.method_code;
				lVar8 = pSVar9.method;
				uVar7 = 2;
				break;
			case 4:
				pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot.SignOutThrowaway(pWVar5);
				pSVar9 = this.into;
				if (pSVar9 == null) goto LAB_02c58814;
				pcVar10 = (code *)pSVar9.invoke_impl;
				lVar6 = pSVar9.method_code;
				lVar8 = pSVar9.method;
				uVar7 = 1;
				break;
			case 5:
				pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot.SignOutThrowaway(pWVar5);
				uStack_34 = 0x7fffffff;
				pSVar13 = System_Int32.ToString((int)&uStack_34);
				Wardraft_Backend_BackendBoot.ApplyMinVersion(1,pSVar13,in_x2);
				pSVar9 = this.into;
				if (pSVar9 == null) goto LAB_02c58814;
				pcVar10 = (code *)pSVar9.invoke_impl;
				lVar6 = pSVar9.method_code;
				lVar8 = pSVar9.method;
				uVar7 = 3;
			}
			(*pcVar10)(lVar6,uVar7,lVar8);
		LAB_02c587e8:
			this.__8__1 = 0x0;
			func_0x026009b8(&this.__8__1,0);
			return false;
		}
		this.__1__state = -1;
		code_r0x02c58358:
		pWVar3 = this.__8__1;
		if (pWVar3 != null) {
			if (pWVar3.d == false) {
				fVar14 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar14 < this._u_5__3) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 2;
					return true;
				}
				pWVar3 = this.__8__1;
				if (pWVar3 == null) goto LAB_02c58814;
			}
			pSVar9 = this.into;
			if (pWVar3.d == false) {
				iVar1 = 2;
			}
			else {
				iVar1 = pWVar3.o;
			}
			if (pSVar9 != null) {
				(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,iVar1,pSVar9.method);
				goto LAB_02c587e8;
			}
		}
		LAB_02c58814:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<RunBroker>d__76_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<RunEntitlement>d__118 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1782
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public IEntitlementSource src; // 0x20
	private BackendBoot.<>c__DisplayClass118_0 <>8__1; // 0x28
	public IInternetProbe probe; // 0x30
	private BackendBoot.<>c__DisplayClass118_2 <>8__2; // 0x38
	public Action<EntitlementPolicy.Verdict> onVerdict; // 0x40
	public BackendBoot <>4__this; // 0x48
	private EntitlementPolicy <policy>5__2; // 0x50
	private int <reqId>5__3; // 0x58
	private Func<int, Action<bool, bool, string>> <push>5__4; // 0x60
	private float <waitUntil>5__5; // 0x68
	private bool <askedThisRound>5__6; // 0x6C
	private EntitlementPolicy.Answer <ans>5__7; // 0x70
	private string <code>5__8; // 0x78
	private float <pu>5__9; // 0x80

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		Wardraft_Backend_BackendBoot__RunEntitlement_d__118_o *pWVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		System_Nullable_bool__o SVar5;
		bool bVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		Wardraft_Backend_BackendBoot___c__DisplayClass118_0_o *pWVar10;
		MethodInfo *method_00;
		System_Collections_Generic_Queue_ValueTuple_int__bool__bool__string___o *pSVar11;
		Wardraft_Backend_BackendBoot___c__DisplayClass118_2_o *pWVar12;
		System_String_o *pSVar13;
		System_Action_bool__o *__this_00;
		VirtualInvokeData *pVVar14;
		Wardraft_Backend_BackendBoot_c *pWVar15;
		undefined8 uVar16;
		System_Collections_IEnumerator_o *pSVar17;
		MethodInfo *extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		System_String_o **ppSVar18;
		Wardraft_Backend_IInternetProbe_c *pWVar19;
		System_Action_EntitlementPolicy_Verdict__o *pSVar20;
		System_Func_int__Action_bool__bool__string___o *pSVar21;
		Wardraft_Backend_IEntitlementSource_c *pWVar22;
		int *piVar23;
		Wardraft_Backend_BackendBoot___c__DisplayClass118_0_o **ppWVar24;
		System_Collections_Generic_Queue_ValueTuple_int__bool__bool__string___o **ppSVar25;
		System_Func_int__Action_bool__bool__string___o **ppSVar26;
		System_Collections_Generic_Queue_ValueTuple_int__bool__bool__string___o *pSVar27;
		Wardraft_Backend_IInternetProbe_o *pWVar28;
		Wardraft_Backend_IEntitlementSource_o *pWVar29;
		Wardraft_Backend_EntitlementPolicy_o *pWVar30;
		Wardraft_Backend_EntitlementPolicy_o **ppWVar31;
		Wardraft_Backend_BackendBoot_o *pWVar32;
		uint uVar33;
		ulong uVar34;
		float fVar35;
		float fVar36;
		undefined1 auVar37 [16];
		System_Nullable_bool__o aSStack_6c [2];
		System_Nullable_bool__o aSStack_68 [2];
		bool abStack_64 [4];

		abStack_64[0] = false;
		if (4 < (uint)this.__1__state) {
			return false;
		}
		pWVar32 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar10 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass118_0_TypeInfo,method);
			System_Object.ctor(pWVar10);
			ppWVar24 = &this.__8__1;
			*ppWVar24 = pWVar10;
			func_0x026009b8(ppWVar24,pWVar10);
			pWVar30 =  func_0x02600c80(Wardraft_Backend_EntitlementPolicy_TypeInfo);
			Wardraft_Backend_EntitlementPolicy.ctor(pWVar30);
			ppWVar31 = &this._policy_5__2;
			*ppWVar31 = pWVar30;
			func_0x026009b8(ppWVar31,pWVar30);
			pWVar30 = *ppWVar31;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar31 = &Wardraft_Backend_BackendBoot. _EntitlementState_k__BackingField;
			*ppWVar31 = pWVar30;
			func_0x026009b8(ppWVar31,pWVar30);
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_OnlineGate.Close(0);
			pWVar10 = *ppWVar24;
			pSVar27 =  func_0x02600c80(System_Collections_Generic_Queue<ValueTuple<int,_bool,_bool,_string>>_TypeInfo);
			FUN_03934c04(pSVar27, Method_System_Collections_Generic_Queue<ValueTuple<int,_bool,_bool,_string>>__ctor__);
			if (pWVar10 == null) goto code_r0x02c59428;
			ppSVar25 = &pWVar10.answers;
			*ppSVar25 = pSVar27;
			func_0x026009b8(ppSVar25,pSVar27);
			this._reqId_5__3 = 0;
			pWVar10 = this.__8__1;
			pSVar21 =  func_0x02600c80(System_Func<int,_Action<bool,_bool,_string>>_TypeInfo);
			System_Func<int,_object>.ctor(pSVar21,pWVar10, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass118_0_<RunEntitlement>b__1__, 0x0);
			ppSVar26 = &this._push_5__4;
			*ppSVar26 = pSVar21;
			func_0x026009b8(ppSVar26,pSVar21);
			pSVar21 = *ppSVar26;
			pWVar29 = this.src;
			iVar8 = this._reqId_5__3 + 1;
			this._reqId_5__3 = iVar8;
			if ((pSVar21 == null) || (uVar16 = (*(code *)pSVar21.invoke_impl)(pSVar21.method_code,iVar8,pSVar21.method), pWVar29 == null)) goto code_r0x02c59428;
			pWVar22 = pWVar29.klass;
			uVar2._0_1_ = (pWVar22._2).rank;
			uVar2._1_1_ = (pWVar22._2).minimumAlignment;
			uVar34 = (ulong)uVar2;
			if (uVar34 != 0) {
				piVar23 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Backend_IEntitlementSource_TypeInfo) {
						pVVar14 = pWVar22.vtable + *piVar23;
						goto code_r0x02c58d20;
					}
					uVar34 = uVar34 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar34 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar29,Wardraft_Backend_IEntitlementSource_TypeInfo,0);
		code_r0x02c58d20:
			(*pVVar14.methodPtr)(pWVar29,uVar16,pVVar14.method);
			fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
			fVar36 = Wardraft_Backend_BackendBoot.<RunEntitlement>g__T_118_0(15.0,method_00);
			this._waitUntil_5__5 = fVar35 + fVar36;
			this._askedThisRound_5__6 = true;
			break;
		default:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x02c5900c;
		case 3:
			this.__1__state = -1;
			return false;
		}
		if (this.__8__1 == null) goto code_r0x02c59428;
		pSVar27 = this.__8__1.answers;
		abStack_64[0] = false;
		System_Threading_Monitor.Enter(pSVar27,abStack_64);
		pSVar11 = this.__8__1.answers;
		bVar7 = pSVar11._size < 1;
		if (bVar7) {
			uVar34 = 0;
			uVar33 = 0;
			auVar37 = ZEXT816(0);
		}
		else {
			auVar37 = FUN_03935354(pSVar11, Method_System_Collections_Generic_Queue<ValueTuple<int,_bool,_bool,_string>>_Dequeue__);
			uVar33 = auVar37._4_4_;
			uVar34 = auVar37._0_8_ >> 0x28;
		}
		bVar7 = !bVar7;
		if (abStack_64[0] != false) {
			System_Threading_Monitor.Exit(pSVar27);
		}
		if (((bVar7) && ((uVar34 & 1) == 0)) && (auVar37._0_4_ != this._reqId_5__3)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		if ((this._askedThisRound_5__6 & !bVar7) == 0) {
			bVar6 = false;
		}
		else {
			fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
			bVar6 = this._waitUntil_5__5 <= fVar35;
		}
		if (bVar6 || bVar7) {
			pWVar12 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass118_2_TypeInfo);
			System_Object.ctor(pWVar12);
			this.__8__2 = pWVar12;
			func_0x026009b8(&this.__8__2,pWVar12);
			pWVar1 = 0x0;
			if (!bVar7) {
				pWVar1 = this;
			}
			this._askedThisRound_5__6 = false;
			if (bVar7) {
				iVar8 = Wardraft_Backend_EntitlementPolicy.Classify(true,(bool)((byte)uVar33 & 1),(bool)((byte)uVar34 & 1),auVar37._8_8_);
				if (this == null) goto code_r0x02c59428;
				this._ans_5__7 = iVar8;
				if ((uVar34 & 1) != 0) {
					ppSVar18 = &"OK";
					goto code_r0x02c58f10;
				}
				ppSVar18 = &"INIT:";
				if ((uVar33 & 1) != 0) {
					ppSVar18 = &"";
				}
				pSVar13 = System_String.Concat(*ppSVar18,auVar37._8_8_);
			}
			else {
				if (pWVar1 == null) goto code_r0x02c59428;
				pWVar1._ans_5__7 = 3;
				ppSVar18 = &"TIMEOUT";
		code_r0x02c58f10:
				pSVar13 = *ppSVar18;
			}
			this._code_5__8 = pSVar13;
			func_0x026009b8(&this._code_5__8);
			pWVar12 = this.__8__2;
			if (pWVar12 == null) goto code_r0x02c59428;
			pWVar12.internet = true;
			if (this._ans_5__7 != 0) {
				pWVar12.pd = false;
				pWVar28 = this.probe;
				__this_00 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(__this_00,pWVar12, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass118_2_<RunEntitlement>b__3__, 0x0);
				if (pWVar28 == null) goto code_r0x02c59428;
				pWVar19 = pWVar28.klass;
				uVar3._0_1_ = (pWVar19._2).rank;
				uVar3._1_1_ = (pWVar19._2).minimumAlignment;
				uVar34 = (ulong)uVar3;
				if (uVar34 != 0) {
					piVar23 = &((pWVar19._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Backend_IInternetProbe_TypeInfo) {
							pVVar14 = pWVar19.vtable + *piVar23;
							goto code_r0x02c58fc8;
						}
						uVar34 = uVar34 - 1;
						piVar23 = piVar23 + 4;
					} while (uVar34 != 0);
				}
				pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar28,Wardraft_Backend_IInternetProbe_TypeInfo,0);
		code_r0x02c58fc8:
				(*pVVar14.methodPtr)(pWVar28,__this_00,pVVar14.method);
				fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
				pWVar15 = Wardraft_Backend_BackendBoot_TypeInfo;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					pWVar15 = func_0x02600b6c();
				}
				fVar36 = Wardraft_Backend_BackendBoot.<RunEntitlement>g__T_118_0(15.0,pWVar15);
				this._pu_5__9 = fVar35 + fVar36;
		code_r0x02c5900c:
				pWVar12 = this.__8__2;
				if (pWVar12 == null) goto code_r0x02c59428;
				if (pWVar12.pd == false) {
					fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
					if (fVar35 < this._pu_5__9) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar8 = 2;
						goto code_r0x02c593f8;
					}
					pWVar12 = this.__8__2;
					if (pWVar12 == null) goto code_r0x02c59428;
				}
				if (pWVar12.pd == false) {
					pWVar12.internet = false;
				}
			}
			pWVar30 = this._policy_5__2;
			if (pWVar30 == null) goto code_r0x02c59428;
			iVar8 = pWVar30._State_k__BackingField;
			iVar9 = this._ans_5__7;
			bVar7 = pWVar12.internet;
			fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar36 = Wardraft_Backend_BackendBoot.EntitlementTimeScale;
			ppSVar18 = &this._code_5__8;
			if (fVar36 <= 0.001) {
				fVar36 = 0.001;
			}
			iVar9 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar30,iVar9,bVar7 != false,fVar35 / fVar36,*ppSVar18);
			if (iVar9 == 4) {
				aSStack_6c[0].hasValue = false;
				aSStack_6c[0].value = false;
				System_Nullable<bool>.ctor(aSStack_6c,false,Method_System_Nullable<bool>__ctor__);
				uVar16 = extraout_x1_00;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar16 = extraout_x1_01;
				}
				SVar5 = aSStack_6c[0];
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar16 = extraout_x1_03;
				}
				auVar37._8_8_ = uVar16;
				auVar37._0_8_ = Wardraft_Backend_BackendBoot_TypeInfo;
				Wardraft_Backend_BackendBoot._Entitled_k__BackingField = SVar5;
				pSVar20 = this.onVerdict;
				if (pSVar20 != null) {
					auVar37 = (*(code *)pSVar20.invoke_impl)(pSVar20.method_code,4,pSVar20.method);
				}
				if (pWVar32 == null) goto code_r0x02c59428;
				pSVar17 = Wardraft_Backend_BackendBoot.QuitNotVerified(auVar37._0_8_,auVar37._8_8_);
				this.__2__current = pSVar17;
				func_0x026009b8(&this.__2__current,pSVar17);
				iVar8 = 3;
				goto code_r0x02c593f8;
			}
			if (iVar9 == 2) {
				if (iVar8 != 2) {
					if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Loading_NetNotice.Show("NO INTERNET CONNECTION",8.0);
					pSVar20 = this.onVerdict;
					if (pSVar20 != null) {
						(*(code *)pSVar20.invoke_impl)(pSVar20.method_code,2,pSVar20.method);
					}
				}
			}
			else if (iVar9 == 1) {
				aSStack_68[0].hasValue = false;
				aSStack_68[0].value = false;
				System_Nullable<bool>.ctor(aSStack_68,true,Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar5 = aSStack_68[0];
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot._Entitled_k__BackingField = SVar5;
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_OnlineGate.Open(0);
				pSVar20 = this.onVerdict;
				if (pSVar20 != null) {
					(*(code *)pSVar20.invoke_impl)(pSVar20.method_code,1,pSVar20.method);
					return false;
				}
				return false;
			}
			this.__8__2 = 0x0;
			func_0x026009b8(&this.__8__2,0);
			*ppSVar18 = 0x0;
			func_0x026009b8(ppSVar18,0);
		}
		pWVar30 = this._policy_5__2;
		fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pWVar30 == null) {
		code_r0x02c59428:
			ThrowNullReferenceException();
		}
		fVar36 = Wardraft_Backend_BackendBoot.EntitlementTimeScale;
		if (fVar36 <= 0.001) {
			fVar36 = 0.001;
		}
		bVar7 = Wardraft_Backend_EntitlementPolicy.WantsRecheck(pWVar30,fVar35 / fVar36);
		if ((bVar7) && (this._askedThisRound_5__6 == false)) {
			this._askedThisRound_5__6 = true;
			fVar35 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar15 = Wardraft_Backend_BackendBoot_TypeInfo;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				pWVar15 = func_0x02600b6c();
			}
			fVar36 = Wardraft_Backend_BackendBoot.<RunEntitlement>g__T_118_0(15.0,pWVar15);
			pSVar21 = this._push_5__4;
			pWVar29 = this.src;
			iVar8 = this._reqId_5__3 + 1;
			this._waitUntil_5__5 = fVar35 + fVar36;
			this._reqId_5__3 = iVar8;
			if ((pSVar21 == null) || (uVar16 = (*(code *)pSVar21.invoke_impl)(pSVar21.method_code,iVar8,pSVar21.method), pWVar29 == null)) goto code_r0x02c59428;
			pWVar22 = pWVar29.klass;
			uVar4._0_1_ = (pWVar22._2).rank;
			uVar4._1_1_ = (pWVar22._2).minimumAlignment;
			uVar34 = (ulong)uVar4;
			if (uVar34 != 0) {
				piVar23 = &((pWVar22._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar23 + -2)).interfaceType == Wardraft_Backend_IEntitlementSource_TypeInfo) {
						pVVar14 = pWVar22.vtable + (*piVar23 + 1);
						goto code_r0x02c593d4;
					}
					uVar34 = uVar34 - 1;
					piVar23 = piVar23 + 4;
				} while (uVar34 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar29,Wardraft_Backend_IEntitlementSource_TypeInfo,1);
		code_r0x02c593d4:
			(*pVVar14.methodPtr)(pWVar29,uVar16,pVVar14.method);
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		iVar8 = 4;
		code_r0x02c593f8:
		this.__1__state = iVar8;
		return true;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<RunEntitlement>d__118_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<Start>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1783
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BackendBoot <>4__this; // 0x20
	private BackendBoot.<>c__DisplayClass40_0 <>8__1; // 0x28
	private BackendBoot.<>c__DisplayClass40_1 <>8__2; // 0x30
	private bool <device>5__2; // 0x38
	private MetaPlatform <meta>5__3; // 0x40
	private string <customId>5__4; // 0x48
	private bool <told>5__5; // 0x50
	private float <uu>5__6; // 0x54

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		System_Nullable_bool__o SVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		ushort uVar6;
		ushort uVar7;
		bool bVar8;
		int iVar9;
		System_Collections_IEnumerator_o *pSVar10;
		VirtualInvokeData *pVVar11;
		Wardraft_Backend_BackendBoot___c__DisplayClass40_0_o *pWVar12;
		Wardraft_Backend_IPlatformService_o **ppWVar13;
		Wardraft_Backend_IEntitlementSource_o *src;
		Wardraft_Backend_IInternetProbe_o *probe;
		System_Action_T__o *__this_00;
		System_String_o *pSVar14;
		Wardraft_Backend_MetaEntitlements_o *__this_01;
		Wardraft_Arsenal_IEntitlements_o **ppWVar15;
		Wardraft_Backend_MetaConsumables_o *__this_02;
		Wardraft_Backend_PlayFabAccount_o *__this_03;
		Wardraft_Backend_IAccountService_o **ppWVar16;
		Wardraft_Backend_PlayFabReportSink_o *__this_04;
		Wardraft_Backend_IReportSink_o **ppWVar17;
		Wardraft_Backend_ISaveService_o *service;
		Wardraft_Backend_SaveSync_o *__this_05;
		Wardraft_Backend_SaveSync_o **ppWVar18;
		Wardraft_Backend_BackendBoot___c__DisplayClass40_1_o *pWVar19;
		System_String_o **ppSVar20;
		System_Action_o *__this_06;
		UnityEngine_WaitForSecondsRealtime_o *pUVar21;
		Wardraft_Backend_BackendBoot_c *pWVar22;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *in_x4;
		Wardraft_Backend_IPlatformService_c *pWVar23;
		Wardraft_Backend_IAccountService_c *pWVar24;
		ulong uVar25;
		int *piVar26;
		Wardraft_Backend_BackendBoot_o *__this_07;
		Wardraft_Backend_IAccountService_o *pWVar27;
		Wardraft_Backend_MetaPlatform_o *pWVar28;
		Wardraft_Backend_IPlatformService_o *pWVar29;
		Wardraft_Backend_BackendBoot___c__DisplayClass40_0_o **ppWVar30;
		Wardraft_Backend_BackendBoot___c__DisplayClass40_1_o **ppWVar31;
		Wardraft_Backend_MetaPlatform_o **ppWVar32;
		float fVar33;
		undefined1 auVar34 [16];

		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_07 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar9 = UnityEngine_Application.get_platform();
			if (iVar9 == 0xb) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Application.get_isEditor();
				bVar8 = (bool)(~bVar8 & 1);
			}
			else {
				bVar8 = false;
			}
			this._device_5__2 = bVar8;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Application.get_isEditor();
			if (bVar8) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Backend_BackendBoot.EditorUsesPlayFab == false) {
					pSVar14 = "editor: local services";
					if (((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) && (func_0x02600b6c(), pSVar14 = "editor: local services", (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0)) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar20 = &Wardraft_Backend_BackendBoot._Status_k__BackingField;
					*ppSVar20 = pSVar14;
					func_0x026009b8(ppSVar20,pSVar14);
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Backend_OnlineGate.Open(0);
					if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Hub_WardraftHubLink.LoginAttemptDone();
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar22 = Wardraft_Backend_BackendBoot_TypeInfo;
					Wardraft_Backend_BackendBoot._Ready_k__BackingField = true;
					if ((pWVar22._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar22 = Wardraft_Backend_BackendBoot_TypeInfo;
					}
					pSVar14 = System_String.Concat("[Backend] ",pWVar22.static_fields._Status_k__BackingField, " (no Meta, no PlayFab, TEST store).");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar14);
					Wardraft_Arsenal_DraftsStore.Recover(null);
					if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_BundleGrants.ApplyAllOwned();
					return false;
				}
			}
			ppWVar32 = &this._meta_5__3;
			*ppWVar32 = 0x0;
			func_0x026009b8(ppWVar32,0);
			if (this._device_5__2 != false) {
				pWVar12 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass40_0_TypeInfo);
				System_Object.ctor(pWVar12);
				ppWVar30 = &this.__8__1;
				*ppWVar30 = pWVar12;
				func_0x026009b8(ppWVar30,pWVar12);
				pWVar28 =  func_0x02600c80(Wardraft_Backend_MetaPlatform_TypeInfo);
				Wardraft_Backend_MetaPlatform.ctor(pWVar28);
				this._meta_5__3 = pWVar28;
				func_0x026009b8(ppWVar32,pWVar28);
				pWVar28 = this._meta_5__3;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppWVar13 = &Wardraft_Backend_BackendBoot._Platform_k__BackingField;
				*ppWVar13 = pWVar28;
				func_0x026009b8(ppWVar13,pWVar28);
				if (*ppWVar30 == null) goto code_r0x02c5a710;
				(*ppWVar30).verdict = 0;
				pWVar28 = *ppWVar32;
				src =  func_0x02600c80(Wardraft_Backend_MetaEntitlementSource_TypeInfo);
				System_Object.ctor(src);
				*(Wardraft_Backend_MetaPlatform_o **)&src.field_0x10 = pWVar28;
				func_0x026009b8(&src.field_0x10,pWVar28);
				probe =  func_0x02600c80(Wardraft_Backend_HttpInternetProbe_TypeInfo);
				System_Object.ctor(probe);
				*(Wardraft_Backend_BackendBoot_o **)&probe.field_0x10 = __this_07;
				func_0x026009b8(&probe.field_0x10,__this_07);
				pWVar12 = *ppWVar30;
				__this_00 =  func_0x02600c80(System_Action<EntitlementPolicy_Verdict>_TypeInfo);
				System_Action<Int32Enum>.ctor(__this_00,pWVar12, (longlong)Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass40_0_<Start>b__0__, 0x0);
				if (__this_07 == null) goto code_r0x02c5a710;
				pSVar10 = Wardraft_Backend_BackendBoot.RunEntitlement(__this_07,src,probe, __this_00,in_x4);
				UnityEngine_MonoBehaviour.StartCoroutine(__this_07,pSVar10);
				method = extraout_x1_00;
				goto code_r0x02c59d0c;
			}
			break;
		case 1:
			this.__1__state = -1;
		code_r0x02c59d0c:
			ppWVar30 = &this.__8__1;
			if (*ppWVar30 == null) goto code_r0x02c5a710;
			iVar9 = (*ppWVar30).verdict;
			if ((iVar9 == 0) || (iVar9 == 3)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if (iVar9 == 4) {
				return false;
			}
			if (this._meta_5__3 == null) goto code_r0x02c5a710;
			if (this._meta_5__3._Available_k__BackingField == false) {
				__this_01 =  func_0x02600c80(Wardraft_Backend_MetaEntitlements_TypeInfo);
				Wardraft_Backend_MetaEntitlements.ctor(__this_01);
				ppWVar15 = &Wardraft_Arsenal_Entitlements.current;
				*ppWVar15 = __this_01;
				func_0x026009b8(ppWVar15,__this_01);
				__this_02 =  func_0x02600c80(Wardraft_Backend_MetaConsumables_TypeInfo);
				Wardraft_Backend_MetaConsumables.ctor(__this_02,__this_01);
				Wardraft_Arsenal_DraftsStore.current = __this_02;
				func_0x026009b8(Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields,__this_02);
			}
			else {
				if (__this_07 == null) goto code_r0x02c5a710;
				Wardraft_Backend_BackendBoot.SetupMetaStore(__this_07,method);
			}
			*ppWVar30 = 0x0;
			func_0x026009b8(ppWVar30,0);
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x02c59848;
		default:
			this.__1__state = -1;
			goto code_r0x02c596e8;
		case 5:
			this.__1__state = -1;
			if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Hub_WardraftHubLink.LoginAttemptDone();
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar22 = Wardraft_Backend_BackendBoot_TypeInfo;
			Wardraft_Backend_BackendBoot._Ready_k__BackingField = true;
			goto code_r0x02c5994c;
		case 6:
			this.__1__state = -1;
			if (__this_07 == null) goto code_r0x02c5a710;
			pSVar10 = Wardraft_Backend_BackendBoot.LoginAndSync(__this_07,this._customId_5__4,in_x2);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			iVar9 = 7;
			goto code_r0x02c5a55c;
		case 7:
			this.__1__state = -1;
			pWVar22 = Wardraft_Backend_BackendBoot_TypeInfo;
		code_r0x02c5994c:
			if ((pWVar22._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._Banned_k__BackingField != false) {
				return false;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._UpdateRequired_k__BackingField != false) {
				return false;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar27 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
			if (pWVar27 != null) {
				pWVar24 = pWVar27.klass;
				uVar3._0_1_ = (pWVar24._2).rank;
				uVar3._1_1_ = (pWVar24._2).minimumAlignment;
				uVar25 = (ulong)uVar3;
				if (uVar25 != 0) {
					piVar26 = &((pWVar24._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
							pVVar11 = pWVar24.vtable + (*piVar26 + 1);
							goto code_r0x02c5a514;
						}
						uVar25 = uVar25 - 1;
						piVar26 = piVar26 + 4;
					} while (uVar25 != 0);
				}
				pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar27,Wardraft_Backend_IAccountService_TypeInfo,1);
		code_r0x02c5a514:
				uVar25 = (*pVVar11.methodPtr)(pWVar27,pVVar11.method);
				if ((uVar25 & 1) != 0) {
					return false;
				}
				pUVar21 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
				UnityEngine_WaitForSecondsRealtime.ctor(pUVar21,60.0);
				this.__2__current = pUVar21;
				func_0x026009b8(&this.__2__current,pUVar21);
				iVar9 = 6;
				goto code_r0x02c5a55c;
			}
			goto code_r0x02c5a710;
		}
		__this_03 =  func_0x02600c80(Wardraft_Backend_PlayFabAccount_TypeInfo);
		Wardraft_Backend_PlayFabAccount.ctor(__this_03);
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar16 = &Wardraft_Backend_BackendBoot._Account_k__BackingField;
		*ppWVar16 = __this_03;
		func_0x026009b8(ppWVar16,__this_03);
		__this_04 =  func_0x02600c80(Wardraft_Backend_PlayFabReportSink_TypeInfo);
		Wardraft_Backend_PlayFabReportSink.ctor(__this_04);
		ppWVar17 = &Wardraft_Backend_PlayerReports.Sink;
		*ppWVar17 = __this_04;
		func_0x026009b8(ppWVar17,__this_04);
		service =  func_0x02600c80(Wardraft_Backend_PlayFabSave_TypeInfo);
		Wardraft_Backend_PlayFabSave.ctor(service);
		__this_05 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
		in_x2 = 0x0;
		Wardraft_Backend_SaveSync.ctor(__this_05,service);
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar18 = &Wardraft_Backend_BackendBoot._Sync_k__BackingField;
		*ppWVar18 = __this_05;
		func_0x026009b8(ppWVar18,__this_05);
		if (this._device_5__2 != false) {
			this._told_5__5 = false;
		code_r0x02c596e8:
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar1 = Wardraft_Backend_BackendBoot._Entitled_k__BackingField;
			if (((ushort)SVar1 < 0x100) || (((ushort)SVar1 & 0xff) == 0)) {
		code_r0x02c59d98:
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar22 = Wardraft_Backend_BackendBoot_TypeInfo;
				Wardraft_Backend_BackendBoot._Ready_k__BackingField = true;
				if ((pWVar22._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar22 = Wardraft_Backend_BackendBoot_TypeInfo;
				}
				if (pWVar22.static_fields._QuitRequested_k__BackingField != false) {
					return false;
				}
				if ((pWVar22._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar1 = Wardraft_Backend_BackendBoot._Entitled_k__BackingField;
				if ((0xff < (ushort)SVar1) && (((ushort)SVar1 & 0xff) != 0)) {
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar29 = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
					if (pWVar29 == null) goto code_r0x02c5a710;
					pWVar23 = pWVar29.klass;
					uVar5._0_1_ = (pWVar23._2).rank;
					uVar5._1_1_ = (pWVar23._2).minimumAlignment;
					uVar25 = (ulong)uVar5;
					if (uVar25 != 0) {
						piVar26 = &((pWVar23._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == Wardraft_Backend_IPlatformService_TypeInfo) {
								pVVar11 = pWVar23.vtable + (*piVar26 + 1);
								goto code_r0x02c5a380;
							}
							uVar25 = uVar25 - 1;
							piVar26 = piVar26 + 4;
						} while (uVar25 != 0);
					}
					pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pWVar29,Wardraft_Backend_IPlatformService_TypeInfo,1);
		code_r0x02c5a380:
					pSVar14 = (*pVVar11.methodPtr)(pWVar29,pVVar11.method);
					bVar8 = System_String.IsNullOrEmpty(pSVar14);
					if (bVar8) {
						pWVar19 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass40_1_TypeInfo);
						System_Object.ctor(pWVar19);
						ppWVar31 = &this.__8__2;
						*ppWVar31 = pWVar19;
						func_0x026009b8(ppWVar31,pWVar19);
						if (this._told_5__5 == false) {
							this._told_5__5 = true;
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar14 = "no Meta user: local save only";
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppSVar20 = &Wardraft_Backend_BackendBoot. _Status_k__BackingField;
							*ppSVar20 = pSVar14;
							func_0x026009b8(ppSVar20,pSVar14);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.LogWarning("[Backend] ACCOUNT_PROOF no Meta user id: no PlayFab login (local save only, no economy); asking Meta again every 30 s.");
						}
						pWVar19 = *ppWVar31;
						if (pWVar19 == null) goto code_r0x02c5a710;
						pWVar19.ud = false;
						pWVar28 = this._meta_5__3;
						__this_06 = func_0x02600c80(System_Action_TypeInfo);
						System_Action.ctor(__this_06,pWVar19, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass40_1_<Start>b__1__);
						if (pWVar28 == null) goto code_r0x02c5a710;
						in_x2 = 0x0;
						Wardraft_Backend_MetaPlatform.RefreshUser(pWVar28,__this_06);
						fVar33 = UnityEngine_Time.get_realtimeSinceStartup();
						this._uu_5__6 = fVar33 + 15.0;
		code_r0x02c59848:
						if (this.__8__2 == null) goto code_r0x02c5a710;
						if ((this.__8__2.ud == false) && (fVar33 = UnityEngine_Time.get_realtimeSinceStartup(), fVar33 < this._uu_5__6)) {
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar9 = 2;
							goto code_r0x02c5a55c;
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar29 = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
						if (pWVar29 == null) goto code_r0x02c5a710;
						pWVar23 = pWVar29.klass;
						uVar4._0_1_ = (pWVar23._2).rank;
						uVar4._1_1_ = (pWVar23._2).minimumAlignment;
						uVar25 = (ulong)uVar4;
						if (uVar25 != 0) {
							piVar26 = &((pWVar23._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == Wardraft_Backend_IPlatformService_TypeInfo) {
									pVVar11 = pWVar23.vtable + (*piVar26 + 1);
									goto code_r0x02c59f1c;
								}
								uVar25 = uVar25 - 1;
								piVar26 = piVar26 + 4;
							} while (uVar25 != 0);
						}
						in_x2 = 0x1;
						pVVar11 = (VirtualInvokeData *)func_0x025e35b8(pWVar29);
		code_r0x02c59f1c:
						pSVar14 = (*pVVar11.methodPtr)(pWVar29,pVVar11.method);
						bVar8 = System_String.IsNullOrEmpty(pSVar14);
						if (bVar8) {
							pUVar21 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
							UnityEngine_WaitForSecondsRealtime.ctor(pUVar21,30.0);
							this.__2__current = pUVar21;
							func_0x026009b8(&this.__2__current,pUVar21);
							iVar9 = 3;
							goto code_r0x02c5a55c;
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar29 = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
						if (pWVar29 == null) goto code_r0x02c5a710;
						pWVar23 = pWVar29.klass;
						uVar6._0_1_ = (pWVar23._2).rank;
						uVar6._1_1_ = (pWVar23._2).minimumAlignment;
						uVar25 = (ulong)uVar6;
						if (uVar25 != 0) {
							piVar26 = &((pWVar23._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == Wardraft_Backend_IPlatformService_TypeInfo) {
									pVVar11 = pWVar23.vtable + (*piVar26 + 2);
									goto code_r0x02c5a020;
								}
								uVar25 = uVar25 - 1;
								piVar26 = piVar26 + 4;
							} while (uVar25 != 0);
						}
						in_x2 = 0x2;
						pVVar11 = (VirtualInvokeData *)func_0x025e35b8(pWVar29);
		code_r0x02c5a020:
						auVar34 = (*pVVar11.methodPtr)(pWVar29,pVVar11.method);
						Wardraft_Backend_BackendBoot.ApplyMetaName(auVar34._0_8_,auVar34._8_8_);
						method_00 = extraout_x1_02;
						goto code_r0x02c5a030;
					}
				}
				pUVar21 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
				UnityEngine_WaitForSecondsRealtime.ctor(pUVar21,1.0);
				this.__2__current = pUVar21;
				func_0x026009b8(&this.__2__current,pUVar21);
				iVar9 = 4;
				goto code_r0x02c5a55c;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar29 = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
			if (pWVar29 == null) goto code_r0x02c5a710;
			pWVar23 = pWVar29.klass;
			uVar2._0_1_ = (pWVar23._2).rank;
			uVar2._1_1_ = (pWVar23._2).minimumAlignment;
			uVar25 = (ulong)uVar2;
			if (uVar25 != 0) {
				piVar26 = &((pWVar23._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == Wardraft_Backend_IPlatformService_TypeInfo) {
						pVVar11 = pWVar23.vtable + (*piVar26 + 1);
						goto code_r0x02c59d7c;
					}
					uVar25 = uVar25 - 1;
					piVar26 = piVar26 + 4;
				} while (uVar25 != 0);
			}
			in_x2 = 0x1;
			pVVar11 = (VirtualInvokeData *)func_0x025e35b8(pWVar29);
		code_r0x02c59d7c:
			pSVar14 = (*pVVar11.methodPtr)(pWVar29,pVVar11.method);
			bVar8 = System_String.IsNullOrEmpty(pSVar14);
			method_00 = extraout_x1_01;
			if (bVar8) goto code_r0x02c59d98;
		code_r0x02c5a030:
			if (__this_07 == null) goto code_r0x02c5a710;
			if (__this_07.metaStoreUp == false) {
				if (this._meta_5__3 == null) goto code_r0x02c5a710;
				if (this._meta_5__3._Available_k__BackingField != false) {
					Wardraft_Backend_BackendBoot.SetupMetaStore(__this_07,method_00);
				}
			}
		}
		bVar8 = this._device_5__2;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar29 = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
		if (pWVar29 != null) {
			pWVar23 = pWVar29.klass;
			uVar7._0_1_ = (pWVar23._2).rank;
			uVar7._1_1_ = (pWVar23._2).minimumAlignment;
			uVar25 = (ulong)uVar7;
			if (uVar25 != 0) {
				piVar26 = &((pWVar23._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == Wardraft_Backend_IPlatformService_TypeInfo) {
						pVVar11 = pWVar23.vtable + (*piVar26 + 1);
						goto code_r0x02c5a318;
					}
					uVar25 = uVar25 - 1;
					piVar26 = piVar26 + 4;
				} while (uVar25 != 0);
			}
			in_x2 = 0x1;
			pVVar11 = (VirtualInvokeData *)func_0x025e35b8(pWVar29);
		code_r0x02c5a318:
			pSVar14 = (*pVVar11.methodPtr)(pWVar29,pVVar11.method);
			pSVar14 = Wardraft_Backend_BackendBoot.AccountIdFor(bVar8 != false,pSVar14,in_x2);
			this._customId_5__4 = pSVar14;
			func_0x026009b8();
			if (__this_07 != null) {
				pSVar10 = Wardraft_Backend_BackendBoot.LoginAndSync(__this_07,this._customId_5__4,in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar9 = 5;
		code_r0x02c5a55c:
				this.__1__state = iVar9;
				return true;
			}
		}
		code_r0x02c5a710:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<Start>d__40_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<StartServerEconomy>d__89 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1784
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string customId; // 0x20
	private BackendBoot.<>c__DisplayClass89_0 <>8__1; // 0x28
	public BackendBoot <>4__this; // 0x30
	private PlayFabEconomy <econ>5__2; // 0x38
	private float <until>5__3; // 0x40
	private int <attempt>5__4; // 0x44

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Backend_BackendBoot___c__DisplayClass89_0_o *pWVar4;
		Wardraft_Backend_PlayFabEconomy_o *pWVar5;
		System_Action_Action_string___o *__this_00;
		System_Action_bool__bool__o *__this_01;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar7;
		Wardraft_Backend_BackendBoot_o *pWVar8;
		Wardraft_Backend_BackendBoot___c__DisplayClass89_0_o **ppWVar9;
		Wardraft_Backend_PlayFabEconomy_o **ppWVar10;
		Wardraft_Backend_IPlatformService_o *object;
		System_Action_EconomyAnswer__o *__this_02;
		System_Action_Action_string___o **ppSVar11;
		float fVar12;
		Wardraft_Arsenal_EconomyAnswer_o WStack_110;
		undefined1 auStack_b0 [96];

		iVar3 = this.__1__state;
		pWVar8 = this.__4__this;
		if (iVar3 == 2) {
			this.__1__state = -1;
			goto LAB_02c5ace8;
		}
		if (iVar3 == 1) {
			this.__1__state = -1;
		}
		else {
			if (iVar3 != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar4 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass89_0_TypeInfo,method);
			System_Object.ctor(pWVar4);
			ppWVar9 = &this.__8__1;
			*ppWVar9 = pWVar4;
			func_0x026009b8(ppWVar9,pWVar4);
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Arsenal_Economy.get_Active();
			if (bVar2) {
				return false;
			}
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = UnityEngine_Application.get_platform();
			if (iVar3 == 0xb) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Application.get_isEditor();
				if (!bVar2) {
					if (this.customId == null) goto LAB_02c5b0bc;
					bVar2 = System_String.StartsWith(this.customId,"meta_");
					if (!bVar2) {
						pSVar6 = "local (no Meta user)";
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pSVar6 = "local (no Meta user)";
						}
						goto joined_r0x02c5afe4;
					}
				}
			}
			pWVar5 =  func_0x02600c80(Wardraft_Backend_PlayFabEconomy_TypeInfo);
			Wardraft_Backend_PlayFabEconomy.ctor(pWVar5);
			ppWVar10 = &this._econ_5__2;
			*ppWVar10 = pWVar5;
			func_0x026009b8(ppWVar10,pWVar5);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
			if ((object != null) && (object.klass == Wardraft_Backend_MetaPlatform_TypeInfo)) {
				pWVar5 = *ppWVar10;
				__this_00 =  func_0x02600c80(System_Action<Action<string>>_TypeInfo);
				System_Action<object>.ctor(__this_00,object, (longlong)Method_Wardraft_Backend_MetaPlatform_GetUserProof__, 0x0);
				if (pWVar5 == null) goto LAB_02c5b0bc;
				ppSVar11 = &pWVar5.GetProof;
				*ppSVar11 = __this_00;
				func_0x026009b8(ppSVar11,__this_00);
				if (*ppWVar10 == null) goto LAB_02c5b0bc;
				(*ppWVar10).MetaUserId = object[1].klass;
				func_0x026009b8();
			}
			pWVar4 = *ppWVar9;
			if (pWVar4 == null) goto LAB_02c5b0bc;
			pWVar4.done = false;
			pWVar4.reached = false;
			pWVar4.ready = false;
			pWVar5 = *ppWVar10;
			__this_01 = func_0x02600c80(System_Action<bool,_bool>_TypeInfo);
			System_Action<bool,_bool>.ctor(__this_01,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass89_0_<StartServerEconomy>b__0__, 0x0);
			if (pWVar5 == null) goto LAB_02c5b0bc;
			Wardraft_Backend_PlayFabEconomy.Status(pWVar5,__this_01);
			fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__3 = fVar12 + 10.0;
		}
		pWVar4 = this.__8__1;
		if (pWVar4 == null) goto LAB_02c5b0bc;
		if (pWVar4.done == false) {
			fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar12 < this._until_5__3) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			pWVar4 = this.__8__1;
			if (pWVar4 == null) goto LAB_02c5b0bc;
		}
		if (pWVar4.reached == false) {
			ppSVar7 = &"local (CloudScript not uploaded / unreachable)";
		LAB_02c5ac18:
			pSVar6 = *ppSVar7;
			uVar1 = (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished;
		}
		else {
			if (pWVar4.ready == false) {
				ppSVar7 = &"local (Meta app secret not set)";
				goto LAB_02c5ac18;
			}
			iVar3 = 0;
			*(undefined8 *)&(pWVar4.ans).legacyDrafts = 0;
			(pWVar4.ans).filled = 0x0;
			(pWVar4.ans).legacyUnknown = 0x0;
			(pWVar4.ans).legacyNoop = 0x0;
			(pWVar4.ans).legacy = 0x0;
			(pWVar4.ans).skus = 0x0;
			(pWVar4.ans).grants = 0x0;
			(pWVar4.ans).owned = 0x0;
			*(undefined8 *)&(pWVar4.ans).rev = 0;
			(pWVar4.ans).hasInventory = false;
			*(undefined3 *)&(pWVar4.ans).field_0x11 = 0;
			(pWVar4.ans).drafts = 0;
			(pWVar4.ans).code = 0x0;
			*(undefined8 *)&pWVar4.ans = 0;
			this._attempt_5__4 = 0;
			while (iVar3 < 2) {
				pWVar4 = this.__8__1;
				if (pWVar4 == null) goto LAB_02c5b0bc;
				__this_02 = pWVar4.__9__1;
				pWVar4.done = false;
				pWVar5 = this._econ_5__2;
				if (__this_02 == null) {
					__this_02 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
					System_Action<EconomyAnswer>.ctor(__this_02,pWVar4, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass89_0_<StartServerEconomy>b__1__,null);
					pWVar4.__9__1 = __this_02;
					func_0x026009b8(&pWVar4.__9__1,__this_02);
				}
				if (pWVar5 == null) goto LAB_02c5b0bc;
				Wardraft_Backend_PlayFabEconomy.VerifyLogin(pWVar5,__this_02);
				fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__3 = fVar12 + 15.0;
		LAB_02c5ace8:
				pWVar4 = this.__8__1;
				if (pWVar4 == null) goto LAB_02c5b0bc;
				if (pWVar4.done == false) {
					fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
					if (fVar12 < this._until_5__3) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 2;
						return true;
					}
					pWVar4 = this.__8__1;
					if (pWVar4 == null) goto LAB_02c5b0bc;
				}
				if ((pWVar4.done == false) || (bVar2 = System_String.op_Equality((pWVar4.ans).code,"BadProof"), !bVar2)) break;
				iVar3 = this._attempt_5__4 + 1;
				this._attempt_5__4 = iVar3;
			}
			pWVar4 = this.__8__1;
			if (pWVar4 == null) goto LAB_02c5b0bc;
			if (pWVar4.done != false) {
				if ((pWVar4.ans).ok != false) {
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = "server";
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar7 = &Wardraft_Backend_BackendBoot. _EconomyStatus_k__BackingField;
					*ppSVar7 = pSVar6;
					func_0x026009b8(ppSVar7,pSVar6);
					if (pWVar8 != null) {
						ppWVar10 = &pWVar8.serverEcon;
						*ppWVar10 = this._econ_5__2;
						func_0x026009b8(ppWVar10);
						if (this.__8__1 != null) {
							pWVar5 = this._econ_5__2;
							func_0x05699ae0(auStack_b0,&this.__8__1.ans,0x60);
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							func_0x05699ae0(&WStack_110,auStack_b0,0x60);
							Wardraft_Arsenal_Economy.Use(pWVar5,&WStack_110);
							return false;
						}
					}
					goto LAB_02c5b0bc;
				}
				bVar2 = System_String.op_Equality((pWVar4.ans).code,"BadProof");
				if (!bVar2) {
					if (this.__8__1 == null) goto LAB_02c5b0bc;
					bVar2 = System_String.op_Equality((this.__8__1.ans).code,"WrongUser");
					if (!bVar2) {
						pWVar4 = this.__8__1;
						if (pWVar4 == null) goto LAB_02c5b0bc;
						goto LAB_02c5af80;
					}
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_BackendBoot._ProofRejected_k__BackingField = true;
				if (this.__8__1 != null) {
					pSVar6 = System_String.Concat("proof refused (",(this.__8__1.ans).code,")");
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar7 = &Wardraft_Backend_BackendBoot. _EconomyStatus_k__BackingField;
					*ppSVar7 = pSVar6;
					func_0x026009b8(ppSVar7,pSVar6);
					if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
						func_0x02600b6c();
					}
					PlayFab_PlayFabClientAPI.ForgetAllCredentials();
					return false;
				}
		LAB_02c5b0bc:
				ThrowNullReferenceException();
			}
		LAB_02c5af80:
			ppSVar7 = &"timeout";
			if (pWVar4.done != false) {
				ppSVar7 = &(pWVar4.ans).code;
			}
			pSVar6 = System_String.Concat("local (verify failed: ",*ppSVar7,")");
			uVar1 = (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished;
		}
		if (uVar1 == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo);
		}
		joined_r0x02c5afe4:
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_Backend_BackendBoot._EconomyStatus_k__BackingField;
		*ppSVar7 = pSVar6;
		func_0x026009b8(ppSVar7,pSVar6);
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = System_String.Concat("[Economy] ", Wardraft_Backend_BackendBoot. _EconomyStatus_k__BackingField);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar6);
		return false;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<StartServerEconomy>d__89_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<TestLoginTitleReads>d__67 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1785
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action<string> report; // 0x20
	private int <before>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar2;
		Wardraft_Backend_BackendBoot_c *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *method_00;
		int iVar5;
		Wardraft_Backend_BackendBoot_o *x;
		System_Action_string__o *pSVar6;
		undefined1 auStack_3c [4];
		undefined1 auStack_38 [4];
		int iStack_34;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			}
			pWVar3 = Wardraft_Backend_BackendBoot_TypeInfo;
			this._before_5__2 = Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField;
			pSVar4 = Wardraft_Backend_BackendBoot.ReadLoginTitleData(pWVar3);
			this.__2__current = pSVar4;
			func_0x026009b8(&this.__2__current,pSVar4);
			this.__1__state = 1;
			return true;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
				method = extraout_x1_04;
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
				method = extraout_x1_06;
			}
			x = Wardraft_Backend_BackendBoot._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				method_00 = extraout_x1_07;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_08;
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_10;
				}
				pSVar4 = Wardraft_Backend_BackendBoot.CheckMinVersion(Wardraft_Backend_BackendBoot_TypeInfo, method_00);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				iVar5 = 2;
				goto code_r0x02c5b454;
			}
			break;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			pSVar6 = this.report;
			this.__1__state = -1;
			if (pSVar6 != null) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
					method = extraout_x1_02;
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
				}
				iStack_34 = Wardraft_Backend_BackendBoot. _TitleDataCalls_k__BackingField - this._before_5__2;
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
				auStack_38[0] = Wardraft_Backend_BackendBoot.loginTitleFresh;
				arg1 = func_0x02600b74(bool_TypeInfo,auStack_38);
				auStack_3c[0] = Wardraft_Backend_BackendBoot.loginTitleOk;
				arg2 = func_0x02600b74(bool_TypeInfo,auStack_3c);
				pSVar2 = System_String.Format("title data requests {0}, fresh left {1}, ok {2}",arg0,arg1,arg2);
				(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar2,pSVar6.method);
			}
		default:
			return false;
		}
		pWVar3 = Wardraft_Backend_BackendBoot_TypeInfo;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		pSVar4 = Wardraft_Backend_BackendBoot.ReadPhotonAuthSwitches(pWVar3);
		this.__2__current = pSVar4;
		func_0x026009b8(&this.__2__current,pSVar4);
		iVar5 = 3;
		code_r0x02c5b454:
		this.__1__state = iVar5;
		return true;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<TestLoginTitleReads>d__67_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class BackendBoot.<WaitForAppIds>d__71 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1786
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private float <u>5__2; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		System_String_array *pSVar1;
		float fVar2;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__2 = fVar2 + 10.0;
		}
		if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Backend_PhotonTickets.AppIds;
		if (pSVar1 != null) {
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar1 = Wardraft_Backend_PhotonTickets.AppIds;
			}
			if (pSVar1.Length != 0) {
				return false;
			}
		}
		fVar2 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this._u_5__2 <= fVar2) {
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		this.__1__state = 1;
		return true;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_BackendBoot_<WaitForAppIds>d__71_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Backend
public sealed class BackendBoot : MonoBehaviour // TypeDefIndex: 1787
{
	// Fields
	[CompilerGenerated]
	private static BackendBoot <Instance>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Ready>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Banned>k__BackingField; // 0x9
	[CompilerGenerated]
	private static IPlatformService <Platform>k__BackingField; // 0x10
	[CompilerGenerated]
	private static IAccountService <Account>k__BackingField; // 0x18
	[CompilerGenerated]
	private static SaveSync <Sync>k__BackingField; // 0x20
	[CompilerGenerated]
	private static Nullable<bool> <Entitled>k__BackingField; // 0x28
	[CompilerGenerated]
	private static string <Status>k__BackingField; // 0x30
	public static bool EditorUsesPlayFab; // 0x38
	public static bool TestLocalServices; // 0x39
	[CompilerGenerated]
	private static bool <UpdateRequired>k__BackingField; // 0x3A
	private bool metaStoreUp; // 0x20
	private static bool ogRetrying; // 0x3B
	private static bool ogEndRead; // 0x3C
	public static readonly string[] LoginTitleKeys; // 0x40
	private static Dictionary<string, string> loginTitle; // 0x48
	private static bool loginTitleFresh; // 0x50
	private static bool loginTitleOk; // 0x51
	[CompilerGenerated]
	private static int <TitleDataCalls>k__BackingField; // 0x54
	[CompilerGenerated]
	private static int <LoginTitleReads>k__BackingField; // 0x58
	private PlayFabEconomy serverEcon; // 0x28
	[CompilerGenerated]
	private static bool <ProofRejected>k__BackingField; // 0x5C
	[CompilerGenerated]
	private static string <EconomyStatus>k__BackingField; // 0x60
	[CompilerGenerated]
	private static string <BannedText>k__BackingField; // 0x68
	private CombatNetwork hookedCombat; // 0x30
	private bool wasMatchEnded; // 0x38
	private bool wasJumping; // 0x39
	[CompilerGenerated]
	private static EntitlementPolicy <EntitlementState>k__BackingField; // 0x70
	public static float EntitlementTimeScale; // 0x78
	public static Action TestQuitHook; // 0x80
	[CompilerGenerated]
	private static bool <QuitRequested>k__BackingField; // 0x88

	// Properties
	public static BackendBoot Instance { get; set; }
	public static bool Ready { get; set; }
	public static bool Banned { get; set; }
	public static IPlatformService Platform { get; set; }
	public static IAccountService Account { get; set; }
	public static SaveSync Sync { get; set; }
	public static Nullable<bool> Entitled { get; set; }
	public static string Status { get; set; }
	public static bool IsBot { get; }
	public static bool UpdateRequired { get; set; }
	public static int TitleDataCalls { get; set; }
	public static int LoginTitleReads { get; set; }
	public static bool BrokerSeen { get; set; }
	public static bool ProofRejected { get; set; }
	public static string EconomyStatus { get; set; }
	public static string BannedText { get; set; }
	public static EntitlementPolicy EntitlementState { get; set; }
	public static bool QuitRequested { get; set; }

	// Methods

	[CompilerGenerated]
	public static BackendBoot get_Instance()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(BackendBoot value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Backend_BackendBoot_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static bool get_Ready()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Ready_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Ready(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._Ready_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Banned()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Banned_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Banned(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._Banned_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static IPlatformService get_Platform()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Platform_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Platform(IPlatformService value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Backend_IPlatformService_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Backend_BackendBoot._Platform_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static IAccountService get_Account()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Account_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Account(IAccountService value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Backend_IAccountService_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Backend_BackendBoot._Account_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static SaveSync get_Sync()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Sync_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Sync(SaveSync value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Backend_SaveSync_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Backend_BackendBoot._Sync_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static Nullable<bool> get_Entitled()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Entitled_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Entitled(Nullable<bool> value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._Entitled_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_Status()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._Status_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Status(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Backend_BackendBoot._Status_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static bool get_IsBot()
	{
		return false;
	}

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Backend_BackendBoot_c *pWVar5;
		UnityEngine_Object_o *target;
		Wardraft_Backend_BackendBoot_StaticFields *pWVar6;
		Wardraft_Backend_BackendBoot_o *pWVar7;
		System_Action_bool__o *pSVar8;
		Wardraft_Backend_BackendBoot___c_o *object;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Backend_BackendBoot._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar3) {
			return;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
		Wardraft_Backend_BackendBoot._Ready_k__BackingField = false;
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
		}
		pWVar5.static_fields._Banned_k__BackingField = false;
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
		}
		pWVar6 = pWVar5.static_fields;
		(pWVar6._Entitled_k__BackingField).hasValue = false;
		(pWVar6._Entitled_k__BackingField).value = false;
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = UnityEngine_Application.get_platform();
		if (iVar4 == 0xb) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Application.get_isEditor();
			if (!bVar3) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_OnlineGate.Close(0);
			}
		}
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_DeviceSetup.Begin();
		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Loading_DeviceSetup.finished == false) {
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_OnlineGate.Close(3);
		}
		if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Backend_BackendBoot_<>c.__9__36_0;
		if (pSVar8 == null) {
			if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Backend_BackendBoot_<>c.__9;
			pSVar8 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(pSVar8,object, (longlong)Method_Wardraft_Backend_BackendBoot_<>c_<Install>b__36_0__, 0x0);
			pWVar6 = (Wardraft_Backend_BackendBoot_StaticFields *) &Wardraft_Backend_BackendBoot_<>c.__9__36_0;
			*(System_Action_bool__o **)pWVar6 = pSVar8;
		}
		else {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Loading_DeviceSetup.WhenDone(pSVar8);
			pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				pWVar5 = func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.InstallHooks(pWVar5);
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[Backend]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			pWVar7 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<BackendBoot>__);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot._Instance_k__BackingField = pWVar7;
			pWVar6 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private static void InstallHooks()
	{
		bool bVar1;
		System_Action_o *this;
		System_Action_o **ppSVar2;

		this = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(this,0x0,(longlong)Method_Wardraft_Backend_BackendBoot_ReloadCaches__);
		if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar2 = &Wardraft_Backend_CloudSave.LocalCachesReload;
		*ppSVar2 = this;
		func_0x026009b8(ppSVar2,this);
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_PlayerPrefs.HasKey("wd_blocked");
		if (bVar1) {
			UnityEngine_PlayerPrefs.DeleteKey("wd_blocked");
			UnityEngine_PlayerPrefs.Save();
		}
		return;
	}

	public static void DropLegacyHiddenList()
	{
		bool bVar1;

		bVar1 = UnityEngine_PlayerPrefs.HasKey("wd_blocked");
		if (bVar1) {
			UnityEngine_PlayerPrefs.DeleteKey("wd_blocked");
			UnityEngine_PlayerPrefs.Save();
		}
		return;
	}

	public static void ReloadCaches()
	{
		System_Action_o *pSVar1;
		System_Action_o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_Backend_BackendBoot___c_o *object;

		pSVar1 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar1,0x0,(longlong)Method_Wardraft_Arsenal_Achievements_Reload__);
		method_00 = extraout_x1;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar1,method_00);
		pSVar1 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar1,0x0, (longlong)Method_Wardraft_Arsenal_ArsenalStore_ReloadForTests__);
		Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar1,method_01);
		pSVar1 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar1,0x0, (longlong)Method_Wardraft_Player_PlayerProfile_ReloadFromPrefs__);
		Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar1,method_02);
		pSVar1 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar1,0x0, (longlong)Method_Wardraft_CargoPlane_TabletSettings_ReloadFromPrefs__);
		Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar1,method_03);
		pSVar1 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar1,0x0,(longlong)Method_Wardraft_Voice_VoiceSelfMute_Reload__);
		Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar1,method_04);
		pSVar1 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar1,0x0, (longlong)Method_Wardraft_Arsenal_GorePackEntitlement_RaiseChanged__);
		Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar1,method_05);
		if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Backend_BackendBoot_<>c.__9__39_1;
		if (pSVar1 == null) {
			if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Backend_BackendBoot_<>c.__9;
			pSVar1 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar1,object, (longlong)Method_Wardraft_Backend_BackendBoot_<>c_<ReloadCaches>b__39_1__);
			ppSVar2 = &Wardraft_Backend_BackendBoot_<>c.__9__39_1;
			*ppSVar2 = pSVar1;
			func_0x026009b8(ppSVar2,pSVar1);
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(BackendBoot.<Start>d__40))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<Start>d__40_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public static string AccountIdFor(bool device, string metaUserId)
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		System_String_o *pSVar4;

		bVar3 = System_String.IsNullOrEmpty(metaUserId);
		pSVar2 = "meta_";
		if (!bVar3) {
			if ((pSVar2 == null) || (pSVar2._stringLength == 0)) {
				bVar3 = true;
			}
			else {
				bVar3 = false;
			}
			if ((metaUserId == null) || (metaUserId._stringLength == 0)) {
				metaUserId = pSVar2;
				if (bVar3) {
					metaUserId = string.Empty;
				}
			}
			else if (!bVar3) {
				iVar1 = pSVar2._stringLength;
				pSVar4 = func_0x026167fc(metaUserId._stringLength + iVar1);
				FUN_049b0c54(pSVar4,0,pSVar2);
				FUN_049b0c54(pSVar4,iVar1,metaUserId);
				metaUserId = pSVar4;
			}
			return metaUserId;
		}
		return 0x0;
	}

	[CompilerGenerated]
	public static bool get_UpdateRequired()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._UpdateRequired_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_UpdateRequired(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._UpdateRequired_k__BackingField = value;
		return;
	}

	[IteratorStateMachine(typeof(BackendBoot.<CheckMinVersion>d__46))]
	private IEnumerator CheckMinVersion()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<CheckMinVersion>d__46_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	public static bool ApplyMinVersion(int versionCode, string rawMinimum)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_String_array *values;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		int iStack_34;

		iStack_34 = versionCode;
		if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Backend_MinVersion.Blocks(versionCode,rawMinimum);
		values = func_0x02600adc(string___TypeInfo,6);
		if ((int)values.Length != 0) {
			values[0] = "[Backend] SESSION_JOIN min version: this build ";
			func_0x026009b8(values.m_Items);
			pSVar3 = System_Int32.ToString((int)&iStack_34);
			if (1 < (uint)values.Length) {
				values[1] = pSVar3;
				func_0x026009b8(values.m_Items + 1,pSVar3);
				if (2 < (uint)values.Length) {
					values[2] = ", required '";
					func_0x026009b8(values.m_Items + 2);
					pSVar3 = "(none)";
					if (rawMinimum != null) {
						pSVar3 = rawMinimum;
					}
					if (3 < (uint)values.Length) {
						values[3] = pSVar3;
						func_0x026009b8(values.m_Items + 3);
						if (4 < (uint)values.Length) {
							values[4] = "' -> ";
							func_0x026009b8(values.m_Items + 4);
							ppSVar1 = &"UPDATE REQUIRED";
							if (!bVar2) {
								ppSVar1 = &"allowed";
							}
							if (5 < (uint)values.Length) {
								values[5] = *ppSVar1;
								func_0x026009b8();
								pSVar3 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar3);
								if (bVar2) {
									if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Backend_BackendBoot. _UpdateRequired_k__BackingField = true;
									if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Backend_OnlineGate.Close(1);
									Wardraft_Backend_BackendNotice.Show("UPDATE REQUIRED\nUpdate WARDRAFT in the Store",method_00);
									if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_CargoPlane_PlaneFlow.GoOfflineHome();
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_CargoPlane_Destinations.ForceOffline = true;
								}
								return bVar2;
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void SetupMetaStore()
	{
		ushort uVar1;
		bool bVar2;
		Il2CppObject *__this_00;
		Il2CppClass *pIVar3;
		Wardraft_Arsenal_IEntitlements_o **ppWVar4;
		System_Action_o *pSVar5;
		Wardraft_Backend_MetaConsumables_o *__this_01;
		System_Collections_Generic_IEnumerable_string__o *knownSkus;
		System_Action_o **ppSVar6;
		VirtualInvokeData *pVVar7;
		System_String_o *pSVar8;
		MethodInfo *extraout_x1;
		Wardraft_Backend_IPlatformService_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Backend_IPlatformService_o *pWVar12;
		Il2CppObject *pIVar13;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<>c__DisplayClass49_0_TypeInfo,method);
		System_Object.ctor(__this_00);
		this.metaStoreUp = true;
		pIVar3 = func_0x02600c80(Wardraft_Backend_MetaEntitlements_TypeInfo);
		Wardraft_Backend_MetaEntitlements.ctor(pIVar3);
		if (__this_00 != null) {
			pIVar13 = __this_00 + 1;
			pIVar13.klass = pIVar3;
			func_0x026009b8(pIVar13,pIVar3);
			pIVar3 = pIVar13.klass;
			ppWVar4 = &Wardraft_Arsenal_Entitlements.current;
			*ppWVar4 = pIVar3;
			func_0x026009b8(ppWVar4,pIVar3);
			pIVar3 = pIVar13.klass;
			pSVar5 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar5,0x0, (longlong)Method_Wardraft_Backend_BackendBoot_GrantRestoredBundles__);
			if (pIVar3 != null) {
				Wardraft_Backend_MetaEntitlements.add_OnRestored(pIVar3,pSVar5);
				pIVar3 = pIVar13.klass;
				__this_01 =  func_0x02600c80(Wardraft_Backend_MetaConsumables_TypeInfo);
				Wardraft_Backend_MetaConsumables.ctor(__this_01,pIVar3);
				Wardraft_Arsenal_DraftsStore.current = __this_01;
				func_0x026009b8(Wardraft_Arsenal_DraftsStore_TypeInfo.static_fields,__this_01);
				pIVar3 = pIVar13.klass;
				if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				knownSkus = Wardraft_Backend_CloudSave.KnownSkus();
				if (pIVar3 != null) {
					Wardraft_Backend_MetaEntitlements.Restore(pIVar3,knownSkus);
					pSVar5 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar5,__this_00, (longlong) Method_Wardraft_Backend_BackendBoot_<>c__DisplayClass49_0_<SetupMetaStore>b__0__);
					if ((Wardraft_Arsenal_StorePrices_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar6 = &Wardraft_Arsenal_StorePrices.RefreshHook;
					*ppSVar6 = pSVar5;
					func_0x026009b8(ppSVar6,pSVar5);
					Wardraft_Arsenal_DraftsStore.Recover(null);
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar12 = Wardraft_Backend_BackendBoot._Platform_k__BackingField;
					if (pWVar12 != null) {
						pWVar9 = pWVar12.klass;
						uVar1._0_1_ = (pWVar9._2).rank;
						uVar1._1_1_ = (pWVar9._2).minimumAlignment;
						uVar10 = (ulong)uVar1;
						if (uVar10 != 0) {
							piVar11 = &((pWVar9._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Backend_IPlatformService_TypeInfo) {
									pVVar7 = pWVar9.vtable + (*piVar11 + 2);
									goto LAB_02c4f948;
								}
								uVar10 = uVar10 - 1;
								piVar11 = piVar11 + 4;
							} while (uVar10 != 0);
						}
						pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Backend_IPlatformService_TypeInfo,2);
		LAB_02c4f948:
						pSVar8 = (*pVVar7.methodPtr)(pWVar12,pVVar7.method);
						bVar2 = System_String.IsNullOrEmpty(pSVar8);
						if (!bVar2) {
							if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_Player_PlayerProfile.get_HasName();
							if (!bVar2) {
								if (0xc < pSVar8._stringLength) {
									pSVar8 = System_String.Substring(pSVar8,0,0xc);
								}
								if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Player_PlayerProfile.TrySetName(pSVar8);
								pSVar8 = System_Enum.ToString(&stack0xffffffffffffffc8);
								pSVar8 = System_String.Concat("[Backend] Default name from Meta: ",pSVar8);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar8);
							}
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(BackendBoot.<ReadPhotonAuthSwitches>d__50))]
	private static IEnumerator ReadPhotonAuthSwitches()
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<ReadPhotonAuthSwitches>d__50_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		return this;
	}

	[IteratorStateMachine(typeof(BackendBoot.<OgServerTime>d__51))]
	private static IEnumerator OgServerTime(Action<bool> result)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<OgServerTime>d__51_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(System_Action_bool__o **)&this[1].field_0x10 = result;
		func_0x026009b8(&this[1].field_0x10,result);
		return this;
	}

	[CompilerGenerated]
	public static int get_TitleDataCalls()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_TitleDataCalls(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LoginTitleReads()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._LoginTitleReads_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LoginTitleReads(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._LoginTitleReads_k__BackingField = value;
		return;
	}

	[IteratorStateMachine(typeof(BackendBoot.<ReadLoginTitleData>d__66))]
	private static IEnumerator ReadLoginTitleData()
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<ReadLoginTitleData>d__66_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		return this;
	}

	[IteratorStateMachine(typeof(BackendBoot.<TestLoginTitleReads>d__67))]
	public static IEnumerator TestLoginTitleReads(Action<string> report)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<TestLoginTitleReads>d__67_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = report;
		func_0x026009b8(&this[1].monitor,report);
		return this;
	}

	private static void StartOgRetry()
	{
		bool bVar1;
		Wardraft_Backend_BackendBoot_c *method_00;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		Wardraft_Backend_BackendBoot_o *pWVar6;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Backend_BackendBoot.ogRetrying == false) {
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Backend_BackendBoot._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
			if (!bVar1) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = Wardraft_Backend_BackendBoot_TypeInfo;
				Wardraft_Backend_BackendBoot.ogRetrying = true;
				if ((method_00._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = Wardraft_Backend_BackendBoot_TypeInfo;
				}
				pWVar6 = method_00.static_fields._Instance_k__BackingField;
				pSVar2 = Wardraft_Backend_BackendBoot.OgRetryLoop(method_00);
				if (pWVar6 != null) {
					if (pSVar2 == null) {
						func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
						uVar4 = func_0x02600c80();
						uVar5 = func_0x02600a20(&"routine is null");
						FUN_04b526d4(uVar4,uVar5,0);
					}
					else {
						if (pcRam0000000005e1aed0 == (code *)0x0) {
							pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						uVar3 = (*pcRam0000000005e1aed0)(pWVar6);
						if ((uVar3 & 1) != 0) {
							if (pcRam0000000005e1aee0 == (code *)0x0) {
								pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							(*pcRam0000000005e1aee0)(pWVar6,pSVar2);
							return;
						}
						func_0x02600a20(&System_ArgumentException_TypeInfo);
						uVar4 = func_0x02600c80();
						uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
						FUN_04aa56bc(uVar4,uVar5,0);
					}
					uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
					FUN_02600b5c(uVar4,uVar5);
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(BackendBoot.<OgRetryLoop>d__69))]
	private static IEnumerator OgRetryLoop()
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<OgRetryLoop>d__69_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		return this;
	}

	[IteratorStateMachine(typeof(BackendBoot.<OgResync>d__70))]
	private IEnumerator OgResync()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<OgResync>d__70_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	[IteratorStateMachine(typeof(BackendBoot.<WaitForAppIds>d__71))]
	private static IEnumerator WaitForAppIds()
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<WaitForAppIds>d__71_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		return this;
	}

	public static bool get_BrokerSeen()
	{
		int iVar1;

		iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_broker_seen",0);
		return iVar1 == 1;
	}

	public static void set_BrokerSeen(bool value)
	{
		UnityEngine_PlayerPrefs.SetInt("wd_broker_seen",(uint)value);
		if (pcRam0000000005e1ac40 == (code *)0x0) {
			pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam0000000005e1ac40)();
		return;
	}

	[IteratorStateMachine(typeof(BackendBoot.<ProbeBrokerSwitch>d__75))]
	private static IEnumerator ProbeBrokerSwitch(Action<bool> into)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<ProbeBrokerSwitch>d__75_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(System_Action_bool__o **)&this[1].field_0x10 = into;
		func_0x026009b8(&this[1].field_0x10,into);
		return this;
	}

	[IteratorStateMachine(typeof(BackendBoot.<RunBroker>d__76))]
	private IEnumerator RunBroker(MetaPlatform mp, Action<LoginOutcome> into)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<RunBroker>d__76_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = mp;
		func_0x026009b8(&__this_00[1].monitor,mp);
		*(System_Action_LoginOutcome__o **)&__this_00[1].field_0x10 = into;
		func_0x026009b8(&__this_00[1].field_0x10,into);
		return __this_00;
	}

	private static void SignOutThrowaway()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_Collections_Generic_Dictionary_string__string__o *this;
		System_String_o **ppSVar3;

		if (*(int *)(PlayFab_PlayFabClientAPI_TypeInfo + 0xe0) == 0) {
			func_0x02600b6c();
		}
		PlayFab_PlayFabClientAPI.ForgetAllCredentials();
		if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Backend_PhotonTickets.tokens;
		if (this != null) {
			System_Collections_Generic_Dictionary<object,_object>.Clear(this,  Method_System_Collections_Generic_Dictionary<string,_string>_Clear__);
			pSVar2 = "";
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &Wardraft_Backend_PhotonTickets._PlayFabId_k__BackingField;
			*ppSVar3 = pSVar2;
			func_0x026009b8(ppSVar3,pSVar2);
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Backend_PhotonTickets._Version_k__BackingField;
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_PhotonTickets._Version_k__BackingField = iVar1 + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(BackendBoot.<FetchPhotonTokens>d__78))]
	private static IEnumerator FetchPhotonTokens(string playFabId)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Backend_BackendBoot_<FetchPhotonTokens>d__78_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(System_String_o **)&this[1].field_0x10 = playFabId;
		func_0x026009b8(&this[1].field_0x10,playFabId);
		return this;
	}

	[IteratorStateMachine(typeof(BackendBoot.<LoginAndSync>d__79))]
	private IEnumerator LoginAndSync(string customId)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<LoginAndSync>d__79_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Backend_BackendBoot_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = customId;
		func_0x026009b8(&__this_00[1].monitor,customId);
		return __this_00;
	}

	[CompilerGenerated]
	public static bool get_ProofRejected()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._ProofRejected_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ProofRejected(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._ProofRejected_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_EconomyStatus()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._EconomyStatus_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_EconomyStatus(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Backend_BackendBoot._EconomyStatus_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[IteratorStateMachine(typeof(BackendBoot.<StartServerEconomy>d__89))]
	private IEnumerator StartServerEconomy(string customId)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<StartServerEconomy>d__89_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = customId;
		func_0x026009b8(&__this_00[1].monitor,customId);
		return __this_00;
	}

	private static string CommandArg(string name)
	{
		ulong uVar1;
		uint uVar2;
		bool bVar3;
		System_String_array *pSVar4;
		ulong uVar5;

		pSVar4 = System_Environment.GetCommandLineArgs();
		uVar1 = 0;
		do {
			uVar5 = uVar1;
			uVar2 = (uint)pSVar4.Length;
			uVar1 = uVar5 + 1;
			if ((long)(int)uVar2 <= (long)uVar1) {
				return 0x0;
			}
			if (uVar2 <= uVar5) goto LAB_02c50864;
			bVar3 = System_String.op_Equality(pSVar4[uVar5],name);
		} while (!bVar3);
		if ((uint)uVar1 < (uint)pSVar4.Length) {
			return pSVar4[uVar5 + 1];
		}
		LAB_02c50864:
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	public static string get_BannedText()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._BannedText_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_BannedText(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Backend_BackendBoot._BannedText_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static void SetBanned(string text)
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		TMPro_TextMeshPro_o *pTVar2;
		System_String_o **ppSVar3;
		System_String_o *pSVar4;
		undefined8 *puVar5;
		MethodInfo *method_00;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Backend_BackendNotice_o *pWVar10;
		UnityEngine_ILogger_o *pUVar11;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			method = extraout_x1_02;
		}
		Wardraft_Backend_BackendBoot._Banned_k__BackingField = true;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		Wardraft_CargoPlane_Destinations.ForceOffline = true;
		bVar1 = System_String.IsNullOrEmpty(text);
		pSVar4 = "This account is banned.";
		if (!bVar1) {
			pSVar4 = text;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo);
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar3 = &Wardraft_Backend_BackendBoot._BannedText_k__BackingField;
		*ppSVar3 = pSVar4;
		func_0x026009b8(ppSVar3,pSVar4);
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Backend_BackendBoot._BannedText_k__BackingField;
		pWVar10 = Wardraft_Backend_BackendNotice.current;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (bVar1) {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[BackendNotice]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target == null) goto LAB_02c4f61c;
			pWVar10 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<BackendNotice>__);
			Wardraft_Backend_BackendNotice.current = pWVar10;
			func_0x026009b8(Wardraft_Backend_BackendNotice_TypeInfo.static_fields,pWVar10);
			pWVar10 = Wardraft_Backend_BackendNotice.current;
			if (pWVar10 == null) goto LAB_02c4f61c;
			Wardraft_Backend_BackendNotice.Build(pWVar10,method_00);
		}
		pWVar10 = Wardraft_Backend_BackendNotice.current;
		if ((pWVar10 != null) && (pTVar2 = pWVar10.text, pTVar2 != null)) {
			(*(pTVar2.klass.vtable)._66_set_text.methodPtr) (pTVar2,pSVar4,(pTVar2.klass.vtable)._66_set_text.method);
			pSVar4 = System_String.Concat("[Backend] Notice: ",pSVar4);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			uVar6 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar6 = extraout_x1_04;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar11 = UnityEngine_Debug.s_Logger;
			lVar7 = *(long *)pUVar11;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
						goto LAB_05438b74;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(pUVar11,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
			(*(code *)*puVar5)(pUVar11,3,pSVar4,puVar5[1]);
			return;
		}
		LAB_02c4f61c:
		ThrowNullReferenceException();
	}

	public static void TestReset()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *pSVar4;
		Wardraft_Backend_BackendBoot_c *pWVar5;
		System_String_o **ppSVar6;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
		Wardraft_Backend_BackendBoot._Banned_k__BackingField = false;
		pSVar4 = "This account is banned.";
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_Backend_BackendBoot_TypeInfo;
		}
		ppSVar6 = &pWVar5.static_fields._BannedText_k__BackingField;
		*ppSVar6 = pSVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static bool ApplyMetaName(string metaName)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		Wardraft_Player_NameRules_Result_c *pWStack_38;
		undefined8 uStack_30;
		int iStack_28;

		bVar1 = System_String.IsNullOrEmpty(metaName);
		if (!bVar1) {
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Player_PlayerProfile.get_HasName();
			if (!bVar1) {
				if (metaName != null) {
					if (0xc < metaName._stringLength) {
						metaName = System_String.Substring(metaName,0,0xc);
					}
					if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar2 = Wardraft_Player_PlayerProfile.TrySetName(metaName);
					pWStack_38 = Wardraft_Player_NameRules_Result_TypeInfo;
					uStack_30 = 0xffffffffffffffff;
					iStack_28 = iVar2;
					pSVar3 = System_Enum.ToString(&pWStack_38);
					pSVar3 = System_String.Concat("[Backend] Default name from Meta: ",pSVar3);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					return iVar2 == 0;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	private static void GrantRestoredBundles()
	{
		System_Action_o *pSVar1;

		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_BundleGrants.ApplyAllOwned();
		pSVar1 = Wardraft_Arsenal_GorePackEntitlement.Changed;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return;
		}
		return;
	}

	private void OnKillConfirmed(int victim, bool headshot)
	{
		int iVar1;
		Wardraft_Player_PlayerProfile_c *method_00;
		ulong uVar2;
		ulong extraout_x1;
		ulong extraout_x1_00;

		uVar2 = (ulong)(uint)victim;
		if (!headshot) {
			return;
		}
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar2 = extraout_x1;
		}
		method_00 = Wardraft_Player_PlayerProfile_TypeInfo;
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_PlayerProfile.get_Headshots(method_00);
		UnityEngine_PlayerPrefs.SetInt("wd_stat_headshots",iVar1 + 1);
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_PlayerProfile._StatsVersion_k__BackingField;
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_PlayerProfile._StatsVersion_k__BackingField = iVar1 + 1;
		return;
	}

	private void Update()
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		bool bVar4;
		byte bVar5;
		UnityEngine_Object_o *target;
		TMPro_TextMeshPro_o *pTVar6;
		System_Action_int__bool__o *pSVar7;
		VirtualInvokeData *pVVar8;
		Wardraft_Backend_SaveSync_o *pWVar9;
		System_String_o *pSVar10;
		undefined8 *puVar11;
		MethodInfo *method_00;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		Wardraft_Backend_IAccountService_c *pWVar13;
		System_String_o **ppSVar14;
		long lVar15;
		ulong uVar16;
		int *piVar17;
		Wardraft_Backend_BackendNotice_o *pWVar18;
		UnityEngine_ILogger_o *pUVar19;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Wardraft_Match_MatchDirector_o *__this_01;
		Wardraft_Combat_CombatNetwork_o **ppWVar20;
		Wardraft_Backend_IAccountService_o *pWVar21;
		Wardraft_Combat_CombatNetwork_o *__this_02;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		ppWVar20 = &this.hookedCombat;
		__this_02 = *ppWVar20;
		if (__this_00 != __this_02) {
			if (__this_02 != null) {
				pSVar7 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
				System_Action<int,_bool>.ctor(pSVar7,this, (longlong)Method_Wardraft_Backend_BackendBoot_OnKillConfirmed__, 0x0);
				Wardraft_Combat_CombatNetwork.remove_KillConfirmed(__this_02,pSVar7);
			}
			*ppWVar20 = __this_00;
			func_0x026009b8(ppWVar20,__this_00);
			if (__this_00 != null) {
				pSVar7 = func_0x02600c80(System_Action<int,_bool>_TypeInfo);
				System_Action<int,_bool>.ctor(pSVar7,this, (longlong)Method_Wardraft_Backend_BackendBoot_OnKillConfirmed__, 0x0);
				Wardraft_Combat_CombatNetwork.add_KillConfirmed(__this_00,pSVar7);
			}
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Backend_BackendBoot._Sync_k__BackingField != null) {
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._Account_k__BackingField != null) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Backend_BackendBoot._Banned_k__BackingField == false) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(__this_01,null);
					if (bVar3) {
						bVar3 = Wardraft_Match_MatchDirector.get_Running(__this_01);
						if (!bVar3) goto LAB_02c510a0;
						bVar3 = __this_01._Phase_k__BackingField == 4;
					}
					else {
		LAB_02c510a0:
						bVar3 = false;
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_CargoPlane_PlaneFlow.get_Jumping();
					if ((bVar3) && (bVar3 = true, this.wasMatchEnded == false)) {
		LAB_02c510f0:
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar21 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
						if (pWVar21 == null) goto LAB_02c51438;
						pWVar13 = pWVar21.klass;
						uVar1._0_1_ = (pWVar13._2).rank;
						uVar1._1_1_ = (pWVar13._2).minimumAlignment;
						uVar16 = (ulong)uVar1;
						if (uVar16 != 0) {
							piVar17 = &((pWVar13._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
									pVVar8 = pWVar13.vtable + (*piVar17 + 1);
									goto LAB_02c5119c;
								}
								uVar16 = uVar16 - 1;
								piVar17 = piVar17 + 4;
							} while (uVar16 != 0);
						}
						pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02c5119c:
						uVar16 = (*pVVar8.methodPtr)(pWVar21,pVVar8.method);
						if ((uVar16 & 1) != 0) {
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar9 = Wardraft_Backend_BackendBoot._Sync_k__BackingField;
							if (pWVar9 == null) goto LAB_02c51438;
							Wardraft_Backend_SaveSync.RequestFlush(pWVar9);
							ppSVar14 = &"jump";
							if ((bVar3) && (ppSVar14 = &"match end", this.wasMatchEnded != false)) {
								ppSVar14 = &"jump";
							}
							pSVar10 = System_String.Concat("[Backend] Save flush requested: ",*ppSVar14);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar10);
						}
					}
					else if (bVar4) {
						bVar4 = true;
						if (this.wasJumping == false) goto LAB_02c510f0;
					}
					else {
						bVar4 = false;
					}
					this.wasMatchEnded = bVar3;
					this.wasJumping = bVar4;
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar9 = Wardraft_Backend_BackendBoot._Sync_k__BackingField;
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar21 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
					if (pWVar21 == null) {
		LAB_02c51438:
						ThrowNullReferenceException();
					}
					pWVar13 = pWVar21.klass;
					uVar2._0_1_ = (pWVar13._2).rank;
					uVar2._1_1_ = (pWVar13._2).minimumAlignment;
					uVar16 = (ulong)uVar2;
					if (uVar16 != 0) {
						piVar17 = &((pWVar13._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
								pVVar8 = pWVar13.vtable + (*piVar17 + 1);
								goto LAB_02c51348;
							}
							uVar16 = uVar16 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar16 != 0);
					}
					pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar21,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02c51348:
					bVar5 = (*pVVar8.methodPtr)(pWVar21,pVVar8.method);
					if (pWVar9 == null) goto LAB_02c51438;
					Wardraft_Backend_SaveSync.Tick(pWVar9,(bool)(bVar5 & 1));
				}
			}
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot._Banned_k__BackingField == false) || (bVar3 = Wardraft_Backend_BackendNotice.get_Showing(Wardraft_Backend_BackendBoot_TypeInfo), bVar3)) {
			return;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_Backend_BackendBoot._BannedText_k__BackingField;
		pWVar18 = Wardraft_Backend_BackendNotice.current;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar18,null);
		if (bVar3) {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"[BackendNotice]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			if (target == null) goto LAB_02c4f61c;
			pWVar18 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<BackendNotice>__);
			Wardraft_Backend_BackendNotice.current = pWVar18;
			func_0x026009b8(Wardraft_Backend_BackendNotice_TypeInfo.static_fields,pWVar18);
			pWVar18 = Wardraft_Backend_BackendNotice.current;
			if (pWVar18 == null) goto LAB_02c4f61c;
			Wardraft_Backend_BackendNotice.Build(pWVar18,method_00);
		}
		pWVar18 = Wardraft_Backend_BackendNotice.current;
		if ((pWVar18 != null) && (pTVar6 = pWVar18.text, pTVar6 != null)) {
			(*(pTVar6.klass.vtable)._66_set_text.methodPtr) (pTVar6,pSVar10,(pTVar6.klass.vtable)._66_set_text.method);
			pSVar10 = System_String.Concat("[Backend] Notice: ",pSVar10);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			uVar12 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar12 = extraout_x1_03;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar19 = UnityEngine_Debug.s_Logger;
			lVar15 = *(long *)pUVar19;
			uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar17 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar11 = (undefined8 *)(lVar15 + (long)(*piVar17 + 3) * 0x10 + 0x138);
						goto LAB_05438b74;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar11 = (undefined8 *)func_0x025e35b8(pUVar19,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
			(*(code *)*puVar11)(pUVar19,3,pSVar10,puVar11[1]);
			return;
		}
		LAB_02c4f61c:
		ThrowNullReferenceException();
	}

	private void OnApplicationPause(bool paused)
	{
		uint uVar1;
		ushort uVar2;
		System_String_o *str1;
		bool bVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		System_Collections_IEnumerator_o *pSVar6;
		Wardraft_Backend_SaveSync_o *__this_00;
		System_String_o *storedOwner;
		Wardraft_Backend_SaveSync_c *pWVar7;
		System_String_o *pSVar8;
		Wardraft_Backend_CloudSave_o *pWVar9;
		Wardraft_Backend_CloudSave_c *method_00;
		Wardraft_Backend_CloudSave_o *__this_01;
		System_String_o *pSVar10;
		Wardraft_Backend_SaveSync_o *__this_02;
		undefined8 uVar11;
		undefined8 uVar12;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar13;
		MethodInfo *in_x4;
		Wardraft_Backend_IAccountService_c *pWVar14;
		long lVar15;
		ulong uVar16;
		int *piVar17;
		Wardraft_Backend_IAccountService_o *pWVar18;
		System_String_o **ppSVar19;
		undefined1 auVar20 [16];
		System_DateTime_o SStack_38;

		uVar1 = (Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished;
		if (paused) {
			if (uVar1 == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._Sync_k__BackingField != null) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Backend_BackendBoot._Account_k__BackingField != null) {
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar18 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
					if (pWVar18 == null) {
		LAB_02c51820:
						ThrowNullReferenceException();
					}
					pWVar14 = pWVar18.klass;
					uVar2._0_1_ = (pWVar14._2).rank;
					uVar2._1_1_ = (pWVar14._2).minimumAlignment;
					uVar16 = (ulong)uVar2;
					if (uVar16 != 0) {
						piVar17 = &((pWVar14._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
								pVVar5 = pWVar14.vtable + (*piVar17 + 1);
								goto LAB_02c51754;
							}
							uVar16 = uVar16 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar16 != 0);
					}
					pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar18,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02c51754:
					uVar16 = (*pVVar5.methodPtr)(pWVar18,pVVar5.method);
					if ((uVar16 & 1) != 0) {
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_Backend_BackendBoot._Banned_k__BackingField == false) {
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_00 = Wardraft_Backend_BackendBoot._Sync_k__BackingField;
							if (__this_00 != null) {
								method_00 = Wardraft_Backend_CloudSave_TypeInfo;
								if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								__this_01 = Wardraft_Backend_CloudSave.Capture(method_00);
								auVar20._8_8_ = __this_01;
								auVar20._0_8_ = __this_00;
								if (__this_01 != null) {
									pSVar10 = Wardraft_Backend_CloudSave.ContentJson(__this_01,method_02);
									ppSVar19 = &__this_00.lastContent;
									if (*ppSVar19 != null) {
										pMVar13 = 0x0;
										bVar3 = System_String.op_Inequality(pSVar10,*ppSVar19);
										if (bVar3) {
											*ppSVar19 = pSVar10;
											__this_02 = func_0x026009b8(ppSVar19,pSVar10);
											Wardraft_Backend_SaveSync.set_Dirty(__this_02,true,pMVar13);
											UnityEngine_PlayerPrefs.Save();
										}
									}
									str1 = "flush";
									pSVar8 = "flush";
									SStack_38._dateData = 0;
									bVar3 = Wardraft_Backend_SaveSync.get_Dirty(auVar20._0_8_,auVar20._8_8_);
									if ((bVar3) && (__this_00.busy == false)) {
										storedOwner = UnityEngine_PlayerPrefs.GetString("wd_save_owner","");
										if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Backend_SaveSync_TypeInfo);
										}
										iVar4 = Wardraft_Backend_SaveSync.OwnerDecision(storedOwner, Wardraft_Backend_SaveSync.AccountKey, false,pSVar8);
										if (iVar4 != 2) {
											pWVar7 = Wardraft_Backend_SaveSync_TypeInfo;
											if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
												pWVar7 = func_0x02600b6c();
											}
											pSVar8 = Wardraft_Backend_SaveSync.BaseContent(pWVar7);
											pMVar13 = 0x0;
											bVar3 = System_String.op_Equality(pSVar10,pSVar8);
											if (bVar3) {
												Wardraft_Backend_SaveSync.set_Dirty((ulong)bVar3,false,pMVar13);
												UnityEngine_PlayerPrefs.Save();
												__this_00._SkippedIdentical_k__BackingField = __this_00._SkippedIdentical_k__BackingField + 1;
												pSVar10 = System_String.Concat("[Backend] Save ",str1,": same as the last written save, no write");
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar10);
											}
											else {
												pWVar7 = Wardraft_Backend_SaveSync_TypeInfo;
												if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
													pWVar7 = func_0x02600b6c();
												}
												pWVar9 = Wardraft_Backend_SaveSync.get_Base(pWVar7);
												if (pWVar9 == null) {
													lVar15 = 1;
												}
												else {
													lVar15 = pWVar9.rev + 1;
												}
												__this_01.rev = lVar15;
												if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												SStack_38 = System_DateTime.get_UtcNow();
												pSVar10 = System_DateTime.ToString(&SStack_38,"o");
												__this_01.savedAt = pSVar10;
												func_0x026009b8();
												__this_00._Flushes_k__BackingField = __this_00._Flushes_k__BackingField + 1;
												Wardraft_Backend_SaveSync.Upload(__this_00,__this_01,false,0x0,in_x4);
											}
										}
									}
									return;
								}
								ThrowNullReferenceException();
							}
							goto LAB_02c51820;
						}
					}
				}
			}
		}
		else {
			if (uVar1 == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._Banned_k__BackingField == false) {
				bVar3 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
				if (bVar3) {
					pSVar6 = Wardraft_Backend_BackendBoot.OgResync(0x1,method_01);
					if (pSVar6 == null) {
						func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
						uVar11 = func_0x02600c80();
						uVar12 = func_0x02600a20(&"routine is null");
						FUN_04b526d4(uVar11,uVar12,0);
					}
					else {
						if (pcRam0000000005e1aed0 == (code *)0x0) {
							pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						uVar16 = (*pcRam0000000005e1aed0)(this);
						if ((uVar16 & 1) != 0) {
							if (pcRam0000000005e1aee0 == (code *)0x0) {
								pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							(*pcRam0000000005e1aee0)(this,pSVar6);
							return;
						}
						func_0x02600a20(&System_ArgumentException_TypeInfo);
						uVar11 = func_0x02600c80();
						uVar12 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
						FUN_04aa56bc(uVar11,uVar12,0);
					}
					uVar12 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
					FUN_02600b5c(uVar11,uVar12);
				}
			}
		}
		return;
	}

	private void OnApplicationFocus(bool focus)
	{
		ushort uVar1;
		System_String_o *str1;
		bool bVar2;
		int iVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Backend_SaveSync_o *__this_00;
		System_String_o *storedOwner;
		Wardraft_Backend_SaveSync_c *pWVar5;
		System_String_o *pSVar6;
		Wardraft_Backend_CloudSave_o *pWVar7;
		Wardraft_Backend_CloudSave_c *method_00;
		Wardraft_Backend_CloudSave_o *__this_01;
		System_String_o *pSVar8;
		Wardraft_Backend_SaveSync_o *__this_02;
		MethodInfo *method_01;
		MethodInfo *pMVar9;
		MethodInfo *in_x4;
		Wardraft_Backend_IAccountService_c *pWVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Backend_IAccountService_o *pWVar14;
		System_String_o **ppSVar15;
		undefined1 auVar16 [16];
		System_DateTime_o SStack_38;

		if (!focus) {
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._Sync_k__BackingField != null) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Backend_BackendBoot._Account_k__BackingField != null) {
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar14 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
					if (pWVar14 == null) {
		LAB_02c51a68:
						ThrowNullReferenceException();
					}
					pWVar10 = pWVar14.klass;
					uVar1._0_1_ = (pWVar10._2).rank;
					uVar1._1_1_ = (pWVar10._2).minimumAlignment;
					uVar12 = (ulong)uVar1;
					if (uVar12 != 0) {
						piVar13 = &((pWVar10._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
								pVVar4 = pWVar10.vtable + (*piVar13 + 1);
								goto LAB_02c519a4;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02c519a4:
					uVar12 = (*pVVar4.methodPtr)(pWVar14,pVVar4.method);
					if ((uVar12 & 1) != 0) {
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_Backend_BackendBoot._Banned_k__BackingField == false) {
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_00 = Wardraft_Backend_BackendBoot._Sync_k__BackingField;
							if (__this_00 != null) {
								method_00 = Wardraft_Backend_CloudSave_TypeInfo;
								if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								__this_01 = Wardraft_Backend_CloudSave.Capture(method_00);
								auVar16._8_8_ = __this_01;
								auVar16._0_8_ = __this_00;
								if (__this_01 != null) {
									pSVar8 = Wardraft_Backend_CloudSave.ContentJson(__this_01,method_01);
									ppSVar15 = &__this_00.lastContent;
									if (*ppSVar15 != null) {
										pMVar9 = 0x0;
										bVar2 = System_String.op_Inequality(pSVar8,*ppSVar15);
										if (bVar2) {
											*ppSVar15 = pSVar8;
											__this_02 = func_0x026009b8(ppSVar15,pSVar8);
											Wardraft_Backend_SaveSync.set_Dirty(__this_02,true,pMVar9);
											UnityEngine_PlayerPrefs.Save();
										}
									}
									str1 = "flush";
									pSVar6 = "flush";
									SStack_38._dateData = 0;
									bVar2 = Wardraft_Backend_SaveSync.get_Dirty(auVar16._0_8_,auVar16._8_8_);
									if ((bVar2) && (__this_00.busy == false)) {
										storedOwner = UnityEngine_PlayerPrefs.GetString("wd_save_owner","");
										if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Backend_SaveSync_TypeInfo);
										}
										iVar3 = Wardraft_Backend_SaveSync.OwnerDecision(storedOwner, Wardraft_Backend_SaveSync.AccountKey, false,pSVar6);
										if (iVar3 != 2) {
											pWVar5 = Wardraft_Backend_SaveSync_TypeInfo;
											if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
												pWVar5 = func_0x02600b6c();
											}
											pSVar6 = Wardraft_Backend_SaveSync.BaseContent(pWVar5);
											pMVar9 = 0x0;
											bVar2 = System_String.op_Equality(pSVar8,pSVar6);
											if (bVar2) {
												Wardraft_Backend_SaveSync.set_Dirty((ulong)bVar2,false,pMVar9);
												UnityEngine_PlayerPrefs.Save();
												__this_00._SkippedIdentical_k__BackingField = __this_00._SkippedIdentical_k__BackingField + 1;
												pSVar8 = System_String.Concat("[Backend] Save ",str1,": same as the last written save, no write");
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar8);
											}
											else {
												pWVar5 = Wardraft_Backend_SaveSync_TypeInfo;
												if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
													pWVar5 = func_0x02600b6c();
												}
												pWVar7 = Wardraft_Backend_SaveSync.get_Base(pWVar5);
												if (pWVar7 == null) {
													lVar11 = 1;
												}
												else {
													lVar11 = pWVar7.rev + 1;
												}
												__this_01.rev = lVar11;
												if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												SStack_38 = System_DateTime.get_UtcNow();
												pSVar8 = System_DateTime.ToString(&SStack_38,"o");
												__this_01.savedAt = pSVar8;
												func_0x026009b8();
												__this_00._Flushes_k__BackingField = __this_00._Flushes_k__BackingField + 1;
												Wardraft_Backend_SaveSync.Upload(__this_00,__this_01,false,0x0,in_x4);
											}
										}
									}
									return;
								}
								ThrowNullReferenceException();
							}
							goto LAB_02c51a68;
						}
					}
				}
			}
		}
		return;
	}

	private void OnApplicationQuit()
	{
		ushort uVar1;
		System_String_o *str1;
		bool bVar2;
		int iVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Backend_SaveSync_o *__this_00;
		System_String_o *storedOwner;
		Wardraft_Backend_SaveSync_c *pWVar5;
		System_String_o *pSVar6;
		Wardraft_Backend_CloudSave_o *pWVar7;
		Wardraft_Backend_CloudSave_c *method_00;
		Wardraft_Backend_CloudSave_o *__this_01;
		System_String_o *pSVar8;
		Wardraft_Backend_SaveSync_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *pMVar9;
		MethodInfo *in_x4;
		Wardraft_Backend_IAccountService_c *pWVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Backend_IAccountService_o *pWVar14;
		System_String_o **ppSVar15;
		undefined1 auVar16 [16];
		System_DateTime_o SStack_38;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Backend_BackendBoot._Sync_k__BackingField != null) {
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Backend_BackendBoot._Account_k__BackingField != null) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
				if (pWVar14 == null) {
		LAB_02c51ca8:
					ThrowNullReferenceException();
				}
				pWVar10 = pWVar14.klass;
				uVar1._0_1_ = (pWVar10._2).rank;
				uVar1._1_1_ = (pWVar10._2).minimumAlignment;
				uVar12 = (ulong)uVar1;
				if (uVar12 != 0) {
					piVar13 = &((pWVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
							pVVar4 = pWVar10.vtable + (*piVar13 + 1);
							goto LAB_02c51be4;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02c51be4:
				uVar12 = (*pVVar4.methodPtr)(pWVar14,pVVar4.method);
				if ((uVar12 & 1) != 0) {
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Backend_BackendBoot._Banned_k__BackingField == false)
					{
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 = Wardraft_Backend_BackendBoot._Sync_k__BackingField;
						if (__this_00 != null) {
							method_00 = Wardraft_Backend_CloudSave_TypeInfo;
							if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							__this_01 = Wardraft_Backend_CloudSave.Capture(method_00);
							auVar16._8_8_ = __this_01;
							auVar16._0_8_ = __this_00;
							if (__this_01 != null) {
								pSVar8 = Wardraft_Backend_CloudSave.ContentJson(__this_01,method_01);
								ppSVar15 = &__this_00.lastContent;
								if (*ppSVar15 != null) {
									pMVar9 = 0x0;
									bVar2 = System_String.op_Inequality(pSVar8,*ppSVar15);
									if (bVar2) {
										*ppSVar15 = pSVar8;
										__this_02 = func_0x026009b8(ppSVar15,pSVar8);
										Wardraft_Backend_SaveSync.set_Dirty(__this_02,true,pMVar9);
										UnityEngine_PlayerPrefs.Save();
									}
								}
								str1 = "flush";
								pSVar6 = "flush";
								SStack_38._dateData = 0;
								bVar2 = Wardraft_Backend_SaveSync.get_Dirty(auVar16._0_8_,auVar16._8_8_);
								if ((bVar2) && (__this_00.busy == false)) {
									storedOwner = UnityEngine_PlayerPrefs.GetString("wd_save_owner","");
									if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Backend_SaveSync_TypeInfo);
									}
									iVar3 = Wardraft_Backend_SaveSync.OwnerDecision(storedOwner, Wardraft_Backend_SaveSync.AccountKey, false,pSVar6);
									if (iVar3 != 2) {
										pWVar5 = Wardraft_Backend_SaveSync_TypeInfo;
										if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
											pWVar5 = func_0x02600b6c();
										}
										pSVar6 = Wardraft_Backend_SaveSync.BaseContent(pWVar5);
										pMVar9 = 0x0;
										bVar2 = System_String.op_Equality(pSVar8,pSVar6);
										if (bVar2) {
											Wardraft_Backend_SaveSync.set_Dirty((ulong)bVar2,false,pMVar9);
											UnityEngine_PlayerPrefs.Save();
											__this_00._SkippedIdentical_k__BackingField = __this_00._SkippedIdentical_k__BackingField + 1;
											pSVar8 = System_String.Concat("[Backend] Save ",str1,": same as the last written save, no write");
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar8);
										}
										else {
											pWVar5 = Wardraft_Backend_SaveSync_TypeInfo;
											if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
												pWVar5 = func_0x02600b6c();
											}
											pWVar7 = Wardraft_Backend_SaveSync.get_Base(pWVar5);
											if (pWVar7 == null) {
												lVar11 = 1;
											}
											else {
												lVar11 = pWVar7.rev + 1;
											}
											__this_01.rev = lVar11;
											if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											SStack_38 = System_DateTime.get_UtcNow();
											pSVar8 = System_DateTime.ToString(&SStack_38,"o");
											__this_01.savedAt = pSVar8;
											func_0x026009b8();
											__this_00._Flushes_k__BackingField = __this_00._Flushes_k__BackingField + 1;
											Wardraft_Backend_SaveSync.Upload(__this_00,__this_01,false,0x0,in_x4);
										}
									}
								}
								return;
							}
							ThrowNullReferenceException();
						}
						goto LAB_02c51ca8;
					}
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public static EntitlementPolicy get_EntitlementState()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._EntitlementState_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_EntitlementState(EntitlementPolicy value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Backend_EntitlementPolicy_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Backend_BackendBoot._EntitlementState_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static bool get_QuitRequested()
	{
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Backend_BackendBoot._QuitRequested_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_QuitRequested(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		Wardraft_Backend_BackendBoot._QuitRequested_k__BackingField = value;
		return;
	}

	public static void TestResetEntitlement(Nullable<bool> entitled)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Wardraft_Backend_BackendBoot_c *pWVar3;
		Wardraft_Backend_EntitlementPolicy_o **ppWVar4;
		System_Collections_Generic_HashSet_T__o *this;
		System_String_o *str1;
		System_String_o *pSVar5;
		Wardraft_Backend_OnlineGate_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Action_o *pSVar6;
		Wardraft_Backend_OnlineGate_Reason_c *pWStack_38;
		undefined8 uStack_30;
		undefined4 uStack_28;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
		}
		pWVar3 = Wardraft_Backend_BackendBoot_TypeInfo;
		Wardraft_Backend_BackendBoot._QuitRequested_k__BackingField = false;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Backend_BackendBoot_TypeInfo;
		}
		pWVar3.static_fields._Entitled_k__BackingField = entitled;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Backend_BackendBoot_TypeInfo;
		}
		ppWVar4 = &pWVar3.static_fields._EntitlementState_k__BackingField;
		*ppWVar4 = 0x0;
		func_0x026009b8(ppWVar4,0);
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Backend_OnlineGate.closed;
		if (this != null) {
			bVar2 = System_Collections_Generic_HashSet<Int32Enum>.Remove(this,0, Method_System_Collections_Generic_HashSet<OnlineGate_Reason>_Remove__);
			if (bVar2) {
				pWStack_38 = Wardraft_Backend_OnlineGate_Reason_TypeInfo;
				uStack_28 = 0;
				uStack_30 = 0xffffffffffffffff;
				str1 = System_Enum.ToString(&pWStack_38);
				pSVar5 = str1;
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					pSVar5 = func_0x02600b6c(Wardraft_Backend_OnlineGate_TypeInfo);
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(pSVar5);
				ppSVar1 = &" -> online allowed";
				if (!bVar2) {
					ppSVar1 = &"";
				}
				pSVar5 = System_String.Concat("[Backend] SESSION_JOIN gate: ",str1," cleared",*ppSVar1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar5);
				method_00 = Wardraft_Backend_OnlineGate_TypeInfo;
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed(method_00);
				if (bVar2) {
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar6 = Wardraft_Backend_OnlineGate.Opened;
					if (pSVar6 != null) {
						(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
					}
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(BackendBoot.<RunEntitlement>d__118))]
	public IEnumerator RunEntitlement(IEntitlementSource src, IInternetProbe probe, Action<EntitlementPolicy.Verdict> onVerdict)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<RunEntitlement>d__118_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[3].klass = this;
		func_0x026009b8(__this_00 + 3,this);
		__this_00[1].monitor = src;
		func_0x026009b8(&__this_00[1].monitor,src);
		__this_00[2].klass = probe;
		func_0x026009b8(__this_00 + 2,probe);
		*(System_Action_EntitlementPolicy_Verdict__o **)&__this_00[2].field_0x10 = onVerdict;
		func_0x026009b8(&__this_00[2].field_0x10,onVerdict);
		return __this_00;
	}

	private static string Sanitize(string s)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		System_String_o **ppSVar6;
		undefined8 uVar7;
		System_String_o *pSVar8;

		bVar2 = System_String.IsNullOrEmpty(s);
		pSVar3 = "";
		if (!bVar2) {
			if ((System_Text_RegularExpressions_Regex_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = System_Text_RegularExpressions_Regex.Replace(s,"\\d{6,}","#");
			if (0xa0 < pSVar3._stringLength) {
				iVar1 = pSVar3._stringLength;
				if (iVar1 < 0) {
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"startIndex");
					ppSVar6 = &"startIndex cannot be larger than length of string.";
				}
				else {
					if (-1 < iVar1 + -0xa0) {
						if (iVar1 == 0xa0) {
							return pSVar3;
						}
						pSVar8 = func_0x026167fc(0xa0);
						if (pSVar8 != null) {
							FUN_04b7d82c(&pSVar8._firstChar,&pSVar3._firstChar,0x140,0);
							return pSVar8;
						}
						ThrowNullReferenceException();
					}
					func_0x02600a20(&System_ArgumentOutOfRangeException_TypeInfo);
					uVar4 = func_0x02600c80();
					uVar5 = func_0x02600a20(&"length");
					ppSVar6 = &"Index and length must refer to a location within the string.";
				}
				uVar7 = func_0x02600a20(ppSVar6);
				FUN_04aa2428(uVar4,uVar5,uVar7,0);
				uVar5 = func_0x02600a20(&Method_System_String_Substring__);
				FUN_02600b5c(uVar4,uVar5);
			}
		}
		return pSVar3;
	}

	[IteratorStateMachine(typeof(BackendBoot.<QuitNotVerified>d__120))]
	private IEnumerator QuitNotVerified()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Backend_BackendBoot_<QuitNotVerified>d__120_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Backend_LocalPlatform_o *this;
		Wardraft_Backend_IPlatformService_o **ppWVar1;
		System_String_array *pSVar2;
		System_String_array **ppSVar3;

		this =  func_0x02600c80(Wardraft_Backend_LocalPlatform_TypeInfo);
		Wardraft_Backend_LocalPlatform.ctor(this);
		ppWVar1 = &Wardraft_Backend_BackendBoot._Platform_k__BackingField;
		*ppWVar1 = this;
		func_0x026009b8(ppWVar1,this);
		Wardraft_Backend_BackendBoot._Status_k__BackingField = "not started";
		func_0x026009b8();
		pSVar2 = func_0x02600adc(string___TypeInfo,4);
		if (pSVar2 != null) {
			if ((int)pSVar2.Length != 0) {
				pSVar2[0] = "wd_min_version_code";
				func_0x026009b8(pSVar2.m_Items);
				if (1 < (uint)pSVar2.Length) {
					pSVar2[1] = "wd_photon_auth";
					func_0x026009b8(pSVar2.m_Items + 1);
					if (2 < (uint)pSVar2.Length) {
						pSVar2[2] = "wd_photon_auth_voice";
						func_0x026009b8(pSVar2.m_Items + 2);
						if (3 < (uint)pSVar2.Length) {
							pSVar2[3] = "wd_og_badge_end";
							func_0x026009b8();
							ppSVar3 = &Wardraft_Backend_BackendBoot.LoginTitleKeys;
							*ppSVar3 = pSVar2;
							func_0x026009b8(ppSVar3,pSVar2);
							Wardraft_Backend_BackendBoot._EconomyStatus_k__BackingField = "";
							func_0x026009b8();
							Wardraft_Backend_BackendBoot._BannedText_k__BackingField = "This account is banned.";
							func_0x026009b8();
							Wardraft_Backend_BackendBoot.EntitlementTimeScale = 1.0;
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <ReloadCaches>g__Safe|39_0(Action a)
	{
		if (a != null) {
			(*(code *)a.invoke_impl)(a.method_code,a.method);
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <RunEntitlement>g__T|118_0(float s)
	{
		float fVar1;

		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar1 = Wardraft_Backend_BackendBoot.EntitlementTimeScale;
		if (fVar1 <= 0.001) {
			fVar1 = 0.001;
		}
		return fVar1 * s;
	}
}

