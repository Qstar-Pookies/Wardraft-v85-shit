// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class Wallet.<>c // TypeDefIndex: 1971
{
	// Fields
	public static readonly Wallet.<>c <>9; // 0x0
	public static Action <>9__6_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_Wallet___c_o *this;
		Wardraft_Arsenal_Wallet___c_StaticFields *pWVar4;

		this = func_0x02600c80(Wardraft_Arsenal_Wallet_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Arsenal_Wallet_<>c.__9 = this;
		pWVar4 = Wardraft_Arsenal_Wallet_<>c_TypeInfo.static_fields;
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

	internal void <Hook>b__6_0()
	{
		int iVar1;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		MethodInfo *extraout_x1;
		System_Action_long__o *pSVar2;

		pSVar2 = Wardraft_Arsenal_Wallet.Changed;
		if (pSVar2 != null) {
			method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
			}
			iVar1 = Wardraft_Arsenal_ArsenalStore.get_Credits(method_00);
			(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,(long)iVar1,pSVar2.method);
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Wallet.<>c__DisplayClass16_0 // TypeDefIndex: 1972
{
	// Fields
	public string grantKey; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <DevReset>b__0(string p)
	{
		bool bVar1;

		bVar1 = System_String.op_Equality(p,this.grantKey);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			bVar1 = p._stringLength == 0;
		}
		return bVar1;
	}
}

// Namespace: Wardraft.Arsenal
public static class Wallet // TypeDefIndex: 1973
{
	// Fields
	private const string LegacyBalanceKey = "wd_coins";
	[CompilerGenerated]
	private static Action<long> Changed; // 0x0
	private static bool hooked; // 0x8
	private const string IndexKey = "wd_grant_index";

	// Properties
	public static long Balance { get; }

	// Methods

	private static string GrantKey(string key)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		bool bVar4;

		pSVar2 = "wd_grant_";
		if ((pSVar2 == null) || (pSVar2._stringLength == 0)) {
			bVar4 = true;
		}
		else {
			bVar4 = false;
		}
		if ((key == null) || (key._stringLength == 0)) {
			key = pSVar2;
			if (bVar4) {
				key = string.Empty;
			}
		}
		else if (!bVar4) {
			iVar1 = pSVar2._stringLength;
			pSVar3 = func_0x026167fc(key._stringLength + iVar1);
			FUN_049b0c54(pSVar3,0,pSVar2);
			FUN_049b0c54(pSVar3,iVar1,key);
			key = pSVar3;
		}
		return key;
	}

	[CompilerGenerated]
	public static void add_Changed(Action<long> value)
	{
		System_Action_long__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_long__o *pSVar5;
		System_Action_long__o *a;

		a = Wardraft_Arsenal_Wallet.Changed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<long>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<long>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(Wardraft_Arsenal_Wallet_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Changed(Action<long> value)
	{
		System_Action_long__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_long__o *pSVar5;
		System_Action_long__o *source;

		source = Wardraft_Arsenal_Wallet.Changed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<long>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<long>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(Wardraft_Arsenal_Wallet_TypeInfo.static_fields,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	private static void Hook()
	{
		bool bVar1;
		System_Action_o **ppSVar2;
		System_String_o *pSVar3;
		longlong lVar4;
		Il2CppObject *arg0;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		System_Action_o *this;
		Wardraft_Arsenal_Wallet___c_o *object;
		longlong lStack_30;
		longlong lStack_28;

		lStack_28 = 0;
		if (Wardraft_Arsenal_Wallet.hooked == false) {
			Wardraft_Arsenal_Wallet.hooked = true;
			if ((Wardraft_Arsenal_Wallet_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				in_x1 = extraout_x1_00;
			}
			this = Wardraft_Arsenal_Wallet_<>c.__9__6_0;
			if (this == null) {
				if ((Wardraft_Arsenal_Wallet_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Arsenal_Wallet_<>c.__9;
				this = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(this,object, (longlong)Method_Wardraft_Arsenal_Wallet_<>c_<Hook>b__6_0__);
				ppSVar2 = &Wardraft_Arsenal_Wallet_<>c.__9__6_0;
				*ppSVar2 = this;
				func_0x026009b8(ppSVar2,this);
				in_x1 = extraout_x1_01;
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				in_x1 = extraout_x1_02;
			}
			Wardraft_Arsenal_ArsenalStore.add_Changed(this,in_x1);
			bVar1 = UnityEngine_PlayerPrefs.HasKey("wd_coins");
			if (bVar1) {
				pSVar3 = UnityEngine_PlayerPrefs.GetString("wd_coins","0");
				bVar1 = System_Int64.TryParse(pSVar3,&lStack_28);
				lVar4 = lStack_28;
				if (bVar1) {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					lVar4 = System_Math.Max(0,lVar4);
					UnityEngine_PlayerPrefs.DeleteKey("wd_coins");
					if (0 < lVar4) {
						lStack_30 = lVar4;
						arg0 = func_0x02600b74(long_TypeInfo,&lStack_30);
						pSVar3 = System_String.Format("[Wallet] moved {0} legacy coins into the store balance",arg0);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						method_00 = extraout_x1_03;
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_04;
						}
						Wardraft_Arsenal_ArsenalStore.AddCredits(lVar4,method_00);
						return;
					}
				}
				else {
					UnityEngine_PlayerPrefs.DeleteKey("wd_coins");
				}
				UnityEngine_PlayerPrefs.Save();
			}
		}
		return;
	}

	public static long get_Balance()
	{
		int iVar1;
		Wardraft_Arsenal_ArsenalStore_c *method_00;

		Wardraft_Arsenal_Wallet.Hook(method);
		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar1 = Wardraft_Arsenal_ArsenalStore.get_Credits(method_00);
		return (long)iVar1;
	}

	public static void Add(long amount)
	{
		uint uVar1;
		int iVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_Dictionary_string__string__o *__this_00;
		Wardraft_Arsenal_ArsenalStore_c *method_00;
		longlong lVar5;
		MethodInfo *pMVar6;
		System_Object_array *pSVar7;
		Wardraft_Arsenal_ArsenalStore_StaticFields *pWVar8;
		System_Action_o *pSVar9;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_90;

		pMVar6 = amount;
		Wardraft_Arsenal_Wallet.Hook(pMVar6);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(method_00);
		if (amount < 1) {
			return;
		}
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Arsenal_ArsenalStore.credits;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo);
		}
		lVar5 = System_Math.Min(0x7fffffff,iVar2 + amount);
		Wardraft_Arsenal_ArsenalStore.credits = (int)lVar5;
		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_PlayerPrefs.SetInt("wd_arsenal_credits",Wardraft_Arsenal_ArsenalStore.credits);
		pSVar4 = System_String.Join("|",  Wardraft_Arsenal_ArsenalStore.owned);
		UnityEngine_PlayerPrefs.SetString("wd_arsenal_owned",pSVar4);
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		__this_00 = Wardraft_Arsenal_ArsenalStore.equipped;
		if (__this_00 != null) {
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_b8,__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
			SStack_90._version = SStack_b8._version;
			SStack_90._index = SStack_b8._index;
			SStack_90._dictionary = SStack_b8._dictionary;
			SStack_90._current.value = SStack_b8._current.value;
			SStack_90._current.key = SStack_b8._current.key;
			SStack_90._getEnumeratorRetType = SStack_b8._getEnumeratorRetType;
			SStack_90._36_4_ = SStack_b8._36_4_;
			while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), bVar3) {
				pSVar4 = System_String.Concat(SStack_90._current.key,"=", SStack_90._current.value);
				pMVar6 = Method_System_Collections_Generic_List<string>_Add__;
				pSVar7 = this._items;
				this._version = this._version + 1;
				uVar1 = this._size;
				if (uVar1 < (uint)pSVar7.Length) {
					this._size = uVar1 + 1;
					pSVar7[(int)uVar1] = pSVar4;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(this,pSVar4, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
			if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((System_StringComparer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this != null) {
				System_Collections_Generic_List<object>.Sort(this, System_StringComparer.s_ordinal, Method_System_Collections_Generic_List<string>_Sort__);
				pSVar4 = System_String.Join("|", this);
				UnityEngine_PlayerPrefs.SetString("wd_arsenal_equipped",pSVar4);
				UnityEngine_PlayerPrefs.Save();
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Arsenal_ArsenalStore._Version_k__BackingField + 1;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar1 = (Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished;
					pWVar8 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					pWVar8._Version_k__BackingField = iVar2;
					if (uVar1 == 0) {
						func_0x02600b6c();
						pWVar8 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					}
				}
				else {
					pWVar8 = Wardraft_Arsenal_ArsenalStore_TypeInfo.static_fields;
					pWVar8._Version_k__BackingField = iVar2;
				}
				pSVar9 = pWVar8.Changed;
				if (pSVar9 != null) {
					(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pSVar9.method);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool TrySpend(long amount)
	{
		Wardraft_Arsenal_ArsenalStore_c *pWVar1;
		MethodInfo *method_00;
		int *piVar2;
		int iVar3;

		method_00 = amount;
		Wardraft_Arsenal_Wallet.Hook(method_00);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			pWVar1 = func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.Load(pWVar1);
		if (-1 < amount) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			piVar2 = &Wardraft_Arsenal_ArsenalStore.credits;
			iVar3 = *piVar2;
			if (amount <= iVar3) {
				pWVar1 = Wardraft_Arsenal_ArsenalStore_TypeInfo;
				if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
					pWVar1 = func_0x02600b6c();
					piVar2 = &Wardraft_Arsenal_ArsenalStore.credits;
					iVar3 = *piVar2;
				}
				*piVar2 = iVar3 - (int)amount;
				Wardraft_Arsenal_ArsenalStore.Save(pWVar1);
				return true;
			}
		}
		return false;
	}

	public static bool WasGranted(string key)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;

		bVar1 = System_String.IsNullOrEmpty(key);
		if (!bVar1) {
			pSVar3 = Wardraft_Arsenal_Wallet.GrantKey(key,method_00);
			iVar2 = UnityEngine_PlayerPrefs.GetInt(pSVar3,0);
			if (iVar2 == 1) {
				return true;
			}
			bVar1 = System_String.op_Equality(key,"gore_bundle");
			if (bVar1) {
				pSVar3 = Wardraft_Arsenal_Wallet.GrantKey("gore_pack",method_01);
				iVar2 = UnityEngine_PlayerPrefs.GetInt(pSVar3,0);
				return iVar2 == 1;
			}
		}
		return false;
	}

	public static bool GrantOnce(string key, long amount)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		Wardraft_Arsenal_Economy_c *method_00;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		Il2CppObject *arg0;
		Il2CppObject *arg2;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_01;
		int iStack_44;
		longlong lStack_38;

		pSVar3 = key;
		Wardraft_Arsenal_Wallet.Hook(pSVar3);
		bVar1 = System_String.IsNullOrEmpty(key);
		if ((!bVar1) && (bVar1 = Wardraft_Arsenal_Wallet.WasGranted(key,method_01), !bVar1)) {
			method_00 = Wardraft_Arsenal_Economy_TypeInfo;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Arsenal_Economy.get_Active(method_00);
			if (!bVar1) {
				pSVar3 = Wardraft_Arsenal_Wallet.GrantKey(key,method_02);
				UnityEngine_PlayerPrefs.SetInt(pSVar3,1);
				pSVar3 = UnityEngine_PlayerPrefs.GetString("wd_grant_index","");
				pSVar4 = System_String.Concat("|",pSVar3,"|");
				pSVar5 = System_String.Concat("|",key,"|");
				if (pSVar4 != null) {
					iVar2 = System_String.IndexOf(pSVar4,pSVar5,4);
					pSVar4 = "wd_grant_index";
					method_03 = extraout_x1;
					if (iVar2 < 0) {
						if (pSVar3 == null) goto LAB_02c8b1cc;
						pSVar5 = key;
						if (pSVar3._stringLength != 0) {
							pSVar5 = System_String.Concat(pSVar3,"|",key);
						}
						UnityEngine_PlayerPrefs.SetString(pSVar4,pSVar5);
						method_03 = extraout_x1_00;
					}
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_03 = extraout_x1_01;
					}
					Wardraft_Arsenal_ArsenalStore.AddCredits(amount,method_03);
					lStack_38 = amount;
					arg0 = func_0x02600b74(long_TypeInfo,&lStack_38);
					iStack_44 = Wardraft_Arsenal_ArsenalStore.get_Credits(arg0);
					arg2 = func_0x02600b74(int_TypeInfo,&iStack_44);
					pSVar3 = System_String.Format("[Wallet] granted {0} for '{1}': balance {2}",arg0,key,arg2);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					return true;
				}
		LAB_02c8b1cc:
				ThrowNullReferenceException();
			}
			pSVar3 = System_String.Concat("[Wallet] '",key,"': the SERVER grants (no local DRAFTS)");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
		}
		return false;
	}

	public static void ApplyServerGrants(string[] keys)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		System_String_o *value;
		System_String_o *pSVar4;
		System_String_o *value_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		ulong uVar5;
		System_String_o *str1;
		System_String_o *pSVar6;
		ulong uVar7;

		value = UnityEngine_PlayerPrefs.GetString("wd_grant_index","");
		if (keys == null) {
		LAB_02c90f30:
			ThrowNullReferenceException();
		}
		if (0 < (int)keys.Length) {
			uVar7 = 0;
			uVar5 = keys.Length & 0xffffffff;
			str1 = value;
			do {
				pSVar6 = keys[uVar7];
				bVar2 = System_String.IsNullOrEmpty(pSVar6);
				value = str1;
				if (!bVar2) {
					if (pSVar6 == null) goto LAB_02c90f30;
					bVar2 = System_String.StartsWith(pSVar6,"sku:");
					if (bVar2) {
						pSVar6 = System_String.Substring(pSVar6,4);
						method_00 = extraout_x1;
					}
					else {
						bVar2 = System_String.StartsWith(pSVar6,"pack:");
						method_00 = extraout_x1_00;
						if (bVar2) {
							pSVar6 = System_String.Substring(pSVar6,5);
							pSVar6 = System_String.Concat("draft_",pSVar6);
							method_00 = extraout_x1_01;
						}
					}
					pSVar4 = Wardraft_Arsenal_Wallet.GrantKey(pSVar6,method_00);
					UnityEngine_PlayerPrefs.SetInt(pSVar4,1);
					pSVar4 = System_String.Concat("|",str1,"|");
					value_00 = System_String.Concat("|",pSVar6,"|");
					if (pSVar4 == null) goto LAB_02c90f30;
					iVar3 = System_String.IndexOf(pSVar4,value_00,4);
					if (iVar3 < 0) {
						if (str1 == null) goto LAB_02c90f30;
						value = pSVar6;
						if (str1._stringLength != 0) {
							value = System_String.Concat(str1,"|",pSVar6);
						}
					}
				}
				uVar1 = (uint)keys.Length;
				uVar5 = (ulong)uVar1;
				uVar7 = uVar7 + 1;
				str1 = value;
			} while ((long)uVar7 < (long)(int)uVar1);
		}
		UnityEngine_PlayerPrefs.SetString("wd_grant_index",value);
		if (pcRam0000000005e1ac40 == (code *)0x0) {
			pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam0000000005e1ac40)();
		return;
	}

	public static string Format(long v)
	{
		System_Globalization_CultureInfo_o *provider;
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;
		longlong lStack_18;

		lStack_18 = v;
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Globalization_CultureInfo_TypeInfo,method);
		}
		provider = System_Globalization_CultureInfo.get_InvariantCulture();
		pSVar1 = System_Int64.ToString((longlong)&lStack_18,"#,0", provider);
		return pSVar1;
	}

	public static void DevReset(string grantKey)
	{
		bool bVar1;
		Il2CppObject *this;
		MethodInfo *method_00;
		System_String_o *pSVar2;
		System_String_array *collection;
		System_Collections_Generic_List_object__o *__this_00;
		System_Predicate_object__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Il2CppObject *pIVar3;

		this =  func_0x02600c80(Wardraft_Arsenal_Wallet_<>c__DisplayClass16_0_TypeInfo,method);
		System_Object.ctor(this);
		if (this != null) {
			pIVar3 = this + 1;
			pIVar3.klass = grantKey;
			method_00 = func_0x026009b8(pIVar3,grantKey);
			Wardraft_Arsenal_Wallet.Hook(method_00);
			if (pIVar3.klass == null) {
		LAB_02c96d18:
				if (pcRam0000000005e1ac40 == (code *)0x0) {
					pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
				}
				(*pcRam0000000005e1ac40)();
				return;
			}
			pSVar2 = Wardraft_Arsenal_Wallet.GrantKey(pIVar3.klass,method_01);
			UnityEngine_PlayerPrefs.DeleteKey(pSVar2);
			bVar1 = System_String.op_Equality(pIVar3.klass,"gore_bundle");
			if (bVar1) {
				pSVar2 = Wardraft_Arsenal_Wallet.GrantKey("gore_pack",method_02);
				UnityEngine_PlayerPrefs.DeleteKey(pSVar2);
			}
			pSVar2 = UnityEngine_PlayerPrefs.GetString("wd_grant_index","");
			if (pSVar2 != null) {
				collection = System_String.Split(pSVar2,0x7c,0);
				__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(__this_00,collection, Method_System_Collections_Generic_List<string>__ctor__);
				__this_01 = func_0x02600c80(System_Predicate<string>_TypeInfo);
				System_Predicate<object>.ctor(__this_01,this, (longlong)Method_Wardraft_Arsenal_Wallet_<>c__DisplayClass16_0_<DevReset>b__0__, 0x0);
				if (__this_00 != null) {
					System_Collections_Generic_List<object>.RemoveAll(__this_00,__this_01, Method_System_Collections_Generic_List<string>_RemoveAll__);
					pSVar2 = System_String.Join("|", __this_00);
					UnityEngine_PlayerPrefs.SetString("wd_grant_index",pSVar2);
					goto LAB_02c96d18;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

