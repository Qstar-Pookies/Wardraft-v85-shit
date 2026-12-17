// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class GrantPollSelfTest.FakeServer : IEconomyServer, IGrantPoll // TypeDefIndex: 985
{
	// Fields
	public int drafts; // 0x10
	public int rev; // 0x14
	public int refreshes; // 0x18
	public int polls; // 0x1C
	public List<string> owned; // 0x20
	public List<string> skus; // 0x28
	public List<string> waiting; // 0x30
	public List<string> waitingSkus; // 0x38
	public bool noPoll; // 0x40
	public int stuckPending; // 0x44

	// Methods

	public EconomyAnswer Inv(bool ok = True)
	{
		System_String_o **ppSVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		ulong uStack_a0;
		System_String_o *pSStack_98;
		undefined4 uStack_90;
		undefined4 uStack_8c;
		undefined4 uStack_88;
		undefined4 uStack_84;
		System_Object_array *pSStack_80;
		undefined8 uStack_78;
		System_Object_array *pSStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;

		uStack_58 = 0;
		uStack_60 = 0;
		uStack_48 = 0;
		uStack_50 = 0;
		uStack_78 = 0;
		pSStack_80 = 0x0;
		uStack_68 = 0;
		pSStack_70 = 0x0;
		uStack_88 = 0;
		uStack_84 = 0;
		uStack_90 = 0;
		uStack_8c = 0;
		uStack_a0 = (ulong)ok;
		ppSVar1 = &"Ok";
		if (!ok) {
			ppSVar1 = &"X";
		}
		pSStack_98 = *ppSVar1;
		func_0x026009b8((ulong)&uStack_a0 | 8);
		uStack_90 = CONCAT31(uStack_90._1_3_,1);
		uVar2 = this.drafts;
		uVar3 = this.rev;
		uStack_8c = uVar2;
		uStack_88 = uVar3;
		if (this.owned != null) {
			pSStack_80 = System_Collections_Generic_List<object>.ToArray(this.owned,  Method_System_Collections_Generic_List<string>_ToArray__);
			func_0x026009b8(&pSStack_80);
			uStack_78 = func_0x02600adc(string___TypeInfo,0);
			func_0x026009b8(&uStack_78);
			if (this.skus != null) {
				pSStack_70 = System_Collections_Generic_List<object>.ToArray(this.skus,  Method_System_Collections_Generic_List<string>_ToArray__);
				func_0x026009b8(&pSStack_70);
				func_0x05699ae0(__return_storage_ptr__,&uStack_a0,0x60);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void Buy(string itemId, Action<EconomyAnswer> done)
	{
		longlong lVar1;
		code *pcVar2;
		Wardraft_Arsenal_EconomyAnswer_o WStack_e0;
		undefined1 auStack_80 [96];

		Wardraft_Dev_GrantPollSelfTest_FakeServer.Inv(&WStack_e0,this,false,done);
		if (done != null) {
			pcVar2 = (code *)done.invoke_impl;
			lVar1 = done.method_code;
			func_0x05699ae0(auStack_80,&WStack_e0,0x60);
			(*pcVar2)(lVar1,auStack_80,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void GrantDurable(string sku, Action<EconomyAnswer> done)
	{
		longlong lVar1;
		code *pcVar2;
		Wardraft_Arsenal_EconomyAnswer_o WStack_e0;
		undefined1 auStack_80 [96];

		Wardraft_Dev_GrantPollSelfTest_FakeServer.Inv(&WStack_e0,this,false,done);
		if (done != null) {
			pcVar2 = (code *)done.invoke_impl;
			lVar1 = done.method_code;
			func_0x05699ae0(auStack_80,&WStack_e0,0x60);
			(*pcVar2)(lVar1,auStack_80,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void ConsumePack(string sku, string purchaseId, Action<EconomyAnswer> done)
	{
		longlong lVar1;
		code *pcVar2;
		Wardraft_Arsenal_EconomyAnswer_o WStack_e0;
		undefined1 auStack_80 [96];

		Wardraft_Dev_GrantPollSelfTest_FakeServer.Inv(&WStack_e0,this,false,purchaseId);
		if (done != null) {
			pcVar2 = (code *)done.invoke_impl;
			lVar1 = done.method_code;
			func_0x05699ae0(auStack_80,&WStack_e0,0x60);
			(*pcVar2)(lVar1,auStack_80,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Refresh(Action<EconomyAnswer> done)
	{
		int length;
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		System_Collections_Generic_List_string__o *pSVar5;
		System_String_array *pSVar6;
		longlong lVar7;
		code *pcVar8;
		Wardraft_Arsenal_EconomyAnswer_o WStack_140;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		System_Collections_Generic_List_Enumerator_T__o aSStack_c0 [4];

		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		pSVar5 = this.waiting;
		this.refreshes = this.refreshes + 1;
		if (pSVar5 == null) goto LAB_02969328;
		if (pSVar5._size < 1) {
			if (this.waitingSkus == null) goto LAB_02969328;
			if (0 < this.waitingSkus._size) goto LAB_029690a8;
		}
		else {
		LAB_029690a8:
			System_Collections_Generic_List<object>.GetEnumerator(aSStack_c0,pSVar5, Method_System_Collections_Generic_List<string>_GetEnumerator__);
			SStack_e0._index = aSStack_c0[0]._index;
			SStack_e0._version = aSStack_c0[0]._version;
			SStack_e0._list = aSStack_c0[0]._list;
			SStack_e0._current = aSStack_c0[0]._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar3 = SStack_e0._current, bVar4) {
				bVar4 = System_Collections_Generic_List<object>.Contains(this.owned, SStack_e0._current,  Method_System_Collections_Generic_List<string>_Contains__);
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				if (!bVar4) {
					pSVar5 = this.owned;
					pSVar6 = pSVar5._items;
					pSVar5._version = pSVar5._version + 1;
					uVar1 = pSVar5._size;
					if (uVar1 < (uint)pSVar6.Length) {
						pSVar5._size = uVar1 + 1;
						pSVar6[(int)uVar1] = pIVar3;
						func_0x026009b8(pSVar6.m_Items + (int)uVar1,pIVar3);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar5,pIVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
			if (this.waitingSkus == null) goto LAB_02969328;
			System_Collections_Generic_List<object>.GetEnumerator(aSStack_c0,this.waitingSkus, Method_System_Collections_Generic_List<string>_GetEnumerator__);
			SStack_e0._index = aSStack_c0[0]._index;
			SStack_e0._version = aSStack_c0[0]._version;
			SStack_e0._list = aSStack_c0[0]._list;
			SStack_e0._current = aSStack_c0[0]._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), pIVar3 = SStack_e0._current, bVar4) {
				bVar4 = System_Collections_Generic_List<object>.Contains(this.skus, SStack_e0._current,  Method_System_Collections_Generic_List<string>_Contains__);
				pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
				if (!bVar4) {
					pSVar5 = this.skus;
					pSVar6 = pSVar5._items;
					pSVar5._version = pSVar5._version + 1;
					uVar1 = pSVar5._size;
					if (uVar1 < (uint)pSVar6.Length) {
						pSVar5._size = uVar1 + 1;
						pSVar6[(int)uVar1] = pIVar3;
						func_0x026009b8(pSVar6.m_Items + (int)uVar1,pIVar3);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar5,pIVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
			pSVar5 = this.waiting;
			if (pSVar5 == null) goto LAB_02969328;
			length = pSVar5._size;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < length) {
				System_Array.Clear(pSVar5._items,0,length);
			}
			pSVar5 = this.waitingSkus;
			if (pSVar5 == null) goto LAB_02969328;
			uVar1 = pSVar5._size;
			method = (ulong)uVar1;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar5._items,0,uVar1);
			}
			this.rev = this.rev + 1;
		}
		Wardraft_Dev_GrantPollSelfTest_FakeServer.Inv(&WStack_140,this,true,method);
		if (done != null) {
			pcVar8 = (code *)done.invoke_impl;
			lVar7 = done.method_code;
			func_0x05699ae0(aSStack_c0,&WStack_140,0x60);
			(*pcVar8)(lVar7,aSStack_c0,done.method);
			return;
		}
		LAB_02969328:
		ThrowNullReferenceException();
	}

	public void Poll(Action<GrantPollAnswer> done)
	{
		undefined8 uStack_58;
		System_String_o *pSStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		System_String_o *pSStack_38;
		undefined8 uStack_30;

		this.polls = this.polls + 1;
		uStack_48 = 0;
		if (this.noPoll == false) {
			uStack_58 = 0x101;
			pSStack_50 = "Ok";
			func_0x026009b8(&pSStack_50);
			uStack_48 = CONCAT44(uStack_48._4_4_,this.rev);
			if ((this.waiting == null) || (this.waitingSkus == null)) goto LAB_02969530;
			uStack_48 = CONCAT44(this.waitingSkus._size + this.waiting._size + this.stuckPending, this.rev);
		}
		else {
			uStack_58 = 0x10001;
			pSStack_50 = "CloudScriptNotFound";
			func_0x026009b8(&pSStack_50);
		}
		if (done != null) {
			pSStack_38 = pSStack_50;
			uStack_40 = uStack_58;
			uStack_30 = uStack_48;
			(*(code *)done.invoke_impl)(done.method_code,&uStack_40,done.method);
			return;
		}
		LAB_02969530:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_string__o *pSVar1;
		MethodInfo *extraout_x1;

		this.drafts = 1000;
		this.rev = 1;
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.owned = pSVar1;
		func_0x026009b8(&this.owned,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.skus = pSVar1;
		func_0x026009b8(&this.skus,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.waiting = pSVar1;
		func_0x026009b8(&this.waiting,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<string>__ctor__);
		this.waitingSkus = pSVar1;
		func_0x026009b8(&this.waitingSkus,pSVar1);
		return;
	}
}

// Namespace: 
private sealed class GrantPollSelfTest.FakeSink : IReportSinkResolving, IReportSink // TypeDefIndex: 986
{
	// Fields
	public int writes; // 0x10
	public int resolving; // 0x14
	public string answer; // 0x18

	// Methods

	public void Write(ReportRecord rec)
	{
		this.writes = this.writes + 1;
		return;
	}

	public void Write(ReportRecord rec, Action<string> resolved)
	{
		this.resolving = this.resolving + 1;
		if (resolved != null) {
			(*(code *)resolved.invoke_impl)(resolved.method_code,this.answer,resolved.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.answer = "777001";
		func_0x026009b8();
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GrantPollSelfTest.<>c // TypeDefIndex: 987
{
	// Fields
	public static readonly GrantPollSelfTest.<>c <>9; // 0x0
	public static Func<int, string> <>9__21_1; // 0x8
	public static Func<int, string> <>9__21_2; // 0x10
	public static Func<int, string> <>9__21_4; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GrantPollSelfTest___c_o *this;
		Wardraft_Dev_GrantPollSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_GrantPollSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo.static_fields;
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

	internal string <Run1>b__21_1(int a)
	{
		return "";
	}

	internal string <Run1>b__21_2(int a)
	{
		return "ABCDEF0123456789";
	}

	internal string <Run1>b__21_4(int a)
	{
		return "999";
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrantPollSelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 988
{
	// Fields
	public int changed; // 0x10
	public Nullable<bool> done; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Run1>b__0()
	{
		this.changed = this.changed + 1;
		return;
	}

	internal void <Run1>b__3(bool ok)
	{
		System_Nullable_bool__o aSStack_24 [2];

		aSStack_24[0].hasValue = false;
		aSStack_24[0].value = false;
		System_Nullable<bool>.ctor(aSStack_24,ok,Method_System_Nullable<bool>__ctor__);
		this.done = aSStack_24[0];
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GrantPollSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 989
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GrantPollSelfTest <>4__this; // 0x20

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
		System_Text_StringBuilder_o *__this_00;
		System_Collections_Generic_Dictionary_object__object__o *pSVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_IEnumerable_string__o *collection;
		System_Collections_Generic_List_object__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar5;
		ulong uVar6;
		System_String_o **ppSVar7;
		Wardraft_Backend_PlayerReports_StaticFields *pWVar8;
		System_String_array *pSVar9;
		System_String_o *key;
		Wardraft_Dev_GrantPollSelfTest_o *__this_02;
		ulong uVar10;
		undefined8 uStack_118;
		undefined1 *puStack_110;
		System_Func_int__string__o **ppSStack_108;
		System_Func_int__string__o **ppSStack_100;
		Wardraft_Backend_IReportSink_o **ppWStack_f8;
		System_Collections_Generic_Dictionary_object__object__o **ppSStack_f0;
		undefined8 *puStack_e8;
		undefined8 *puStack_e0;
		System_Collections_Generic_List_object__o **ppSStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		int iStack_90;
		undefined1 auStack_8c [4];
		Wardraft_Backend_IReportSink_o *pWStack_88;
		System_Func_int__string__o *pSStack_80;
		System_Func_int__string__o *pSStack_78;
		System_Collections_Generic_List_object__o *pSStack_70;
		System_Collections_Generic_Dictionary_object__object__o *pSStack_68;

		pSStack_70 = 0x0;
		pSStack_68 = 0x0;
		pSStack_80 = 0x0;
		pSStack_78 = 0x0;
		pWStack_88 = 0x0;
		auStack_8c[0] = 0;
		iStack_90 = 0;
		uStack_a0 = 0;
		uStack_b8 = 0;
		uStack_c0 = 0;
		uStack_a8 = 0;
		uStack_b0 = 0;
		uStack_d0 = 0;
		uStack_c8 = 0;
		__this_02 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
			}
			bVar2 = Wardraft_Arsenal_Economy.get_Active();
			if (bVar2) {
				if ((__this_02 == null) || (__this_02.r == null)) {
		LAB_02969dc8:
					ThrowNullReferenceException();
				}
				System_Text_StringBuilder.AppendLine(__this_02.r,"  SKIP  a real server economy is running here (bot / device): not touched");
				pMVar5 = extraout_x1_02;
			}
			else {
				pSVar3 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
				System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar3, Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
				pSStack_68 = pSVar3;
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = Wardraft_Dev_GrantPollSelfTest.Keys;
				if (pSVar9 == null) goto LAB_02969dc8;
				if (0 < (int)pSVar9.Length) {
					uVar10 = 0;
					uVar6 = pSVar9.Length & 0xffffffff;
					do {
						pSVar3 = pSStack_68;
						key = pSVar9[uVar10];
						bVar2 = UnityEngine_PlayerPrefs.HasKey(key);
						if (bVar2) {
							bVar2 = System_String.op_Equality(key,"wd_econ_server");
							if (((bVar2) || (bVar2 = System_String.op_Equality(key,"wd_arsenal_credits"), bVar2)) || (bVar2 = System_String.op_Equality(key,"wd_arsenal_init"), bVar2)) {
								iStack_90 = UnityEngine_PlayerPrefs.GetInt(key);
								pSVar4 = System_Int32.ToString((int)&iStack_90);
								ppSVar7 = &"i:";
							}
							else {
								pSVar4 = UnityEngine_PlayerPrefs.GetString(key);
								ppSVar7 = &"s:";
							}
							pSVar4 = System_String.Concat(*ppSVar7,pSVar4);
						}
						else {
							pSVar4 = 0x0;
						}
						if (pSVar3 == null) goto LAB_02969dc8;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar3,key,pSVar4,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
						uVar1 = (uint)pSVar9.Length;
						uVar6 = (ulong)uVar1;
						uVar10 = uVar10 + 1;
					} while ((long)uVar10 < (long)(int)uVar1);
				}
				collection = Wardraft_Arsenal_Entitlements.get_ServerSkus();
				__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(__this_01,collection, Method_System_Collections_Generic_List<string>__ctor__);
				pWVar8 = Wardraft_Backend_PlayerReports_TypeInfo.static_fields;
				pSStack_78 = pWVar8.MetaIdOfActor;
				pSStack_80 = pWVar8.PlayFabIdOfActor;
				pWStack_88 = pWVar8.Sink;
				pMVar5 = extraout_x1_03;
				pSStack_70 = __this_01;
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar5 = extraout_x1_04;
				}
				puStack_110 = auStack_8c;
				ppSStack_108 = &pSStack_78;
				auStack_8c[0] = Wardraft_Arsenal_Economy.PollEnabled;
				ppSStack_100 = &pSStack_80;
				ppWStack_f8 = &pWStack_88;
				uStack_118 = 0;
				ppSStack_f0 = &pSStack_68;
				puStack_e8 = &uStack_c0;
				puStack_e0 = &uStack_d0;
				ppSStack_d8 = &pSStack_70;
				Wardraft_Dev_GrantPollSelfTest.Run1(__this_02,pMVar5);
				func_0x02291378(&uStack_118);
				pMVar5 = extraout_x1_05;
			}
			Wardraft_Dev_GrantPollSelfTest.Finish(__this_02,pMVar5);
			bVar2 = false;
		}
		else {
			bVar2 = false;
			if (this.__1__state == 0) {
				this.__1__state = -1;
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GrantPollSelfTest_TypeInfo,method);
					method = extraout_x1_00;
				}
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GrantPollSelfTest_TypeInfo,method);
				}
				bVar2 = true;
				Wardraft_Dev_GrantPollSelfTest._Running_k__BackingField = true;
				if (__this_02 == null) goto LAB_02969dc8;
				__this_02.fails = 0;
				__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_00,"=== Grant poll self-test (v39 p3) ===\n");
				__this_02.r = __this_00;
				func_0x026009b8(&__this_02.r,__this_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
			}
		}
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GrantPollSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GrantPollSelfTest : MonoBehaviour // TypeDefIndex: 990
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28
	private static readonly string[] Keys; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrantPollSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GrantPollSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrantPollSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrantPollSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GrantPollSelfTest_TypeInfo.static_fields;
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
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrantPollSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrantPollSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrantPollSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GrantPollSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GrantPollSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GrantPollSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GrantPollSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_GrantPollSelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(GrantPollSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GrantPollSelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		Wardraft_Dev_GrantPollSelfTest_c *pWVar4;
		undefined8 *puVar5;
		undefined8 uVar6;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;
		System_Text_StringBuilder_o *pSVar11;

		pSVar3 = "RESULT: ";
		piVar9 = &this.fails;
		pSVar11 = this.r;
		pSVar2 = "PASS";
		if (*piVar9 != 0) {
			pSVar2 = System_Int32.ToString((int)piVar9);
			pSVar2 = System_String.Concat(pSVar2," FAIL");
		}
		pSVar3 = System_String.Concat(pSVar3,pSVar2);
		if (pSVar11 != null) {
			System_Text_StringBuilder.AppendLine(pSVar11,pSVar3);
			pSVar11 = this.r;
			if (pSVar11 != null) {
				pSVar3 =  (*(pSVar11.klass.vtable)._3_ToString.methodPtr) (pSVar11,(pSVar11.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GrantPollSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GrantPollSelfTest._LastReport_k__BackingField = pSVar3;
				func_0x026009b8(Wardraft_Dev_GrantPollSelfTest_TypeInfo.static_fields,pSVar3);
				iVar1 = *piVar9;
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Dev_GrantPollSelfTest_TypeInfo;
				Wardraft_Dev_GrantPollSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Dev_GrantPollSelfTest_TypeInfo;
				}
				pWVar4.static_fields._Running_k__BackingField = false;
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = UnityEngine_Application.get_dataPath();
				if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = System_IO_Path.GetDirectoryName(pSVar3);
				pSVar3 = System_IO_Path.Combine(pSVar3,"Logs/grant_poll_selftest.txt");
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText(pSVar3,Wardraft_Dev_GrantPollSelfTest. _LastReport_k__BackingField);
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_GrantPollSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Dev_GrantPollSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar6 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar6 = extraout_x1_00;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar10 = UnityEngine_Debug.s_Logger;
				lVar7 = *(long *)pUVar10;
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
				puVar5 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar5)(pUVar10,3,pSVar3,puVar5[1]);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Run1()
	{
		System_String_o **ppSVar1;
		ushort uVar2;
		Il2CppType *pIVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		uint uVar7;
		Il2CppObject *__this_00;
		Wardraft_Dev_GrantPollSelfTest_FakeServer_o *__this_01;
		System_String_array *pSVar8;
		System_String_o *pSVar9;
		System_Action_o *__this_02;
		System_Collections_Generic_List_string__o *pSVar10;
		System_String_o *pSVar11;
		Wardraft_Arsenal_ArsenalCatalog_o *pWVar12;
		Wardraft_Arsenal_BundleDefinition_o *x;
		Wardraft_Arsenal_IEntitlements_o *pWVar13;
		VirtualInvokeData *pVVar14;
		System_Type_o *pSVar15;
		System_Reflection_FieldInfo_o *pSVar16;
		Il2CppObject *pIVar17;
		Wardraft_Backend_MetaEntitlements_o *__this_03;
		System_Collections_Generic_HashSet_object__o *__this_04;
		Wardraft_Dev_GrantPollSelfTest_FakeSink_o *__this_05;
		Wardraft_Backend_IReportSink_o **ppWVar18;
		System_Func_int__string__o **ppSVar19;
		System_Action_bool__o *__this_06;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar20;
		MethodInfo *in_x3;
		uint uVar21;
		Wardraft_Arsenal_IEntitlements_c *pWVar22;
		Wardraft_Backend_ReportRecord_o *pWVar23;
		uint uVar24;
		ulong uVar25;
		int *piVar26;
		System_Func_int__string__o *pSVar27;
		Wardraft_Arsenal_ArsenalItemDefinition_o *pWVar28;
		Wardraft_Dev_GrantPollSelfTest___c_o *pWVar29;
		byte bVar30;
		int iVar31;
		float fVar32;
		undefined1 auVar33 [16];
		Wardraft_Arsenal_EconomyAnswer_o WStack_130;
		Wardraft_Arsenal_EconomyAnswer_o WStack_d0;
		System_Nullable_bool__o aSStack_70 [2];
		float fStack_6c;
		undefined8 uStack_68;

		uStack_68 = 0;
		fStack_6c = 0.0;
		aSStack_70[0].hasValue = false;
		aSStack_70[0].value = false;
		__this_00 =  func_0x02600c80(Wardraft_Dev_GrantPollSelfTest_<>c__DisplayClass21_0_TypeInfo,method);
		System_Object.ctor(__this_00);
		auVar33 = func_0x02600c80(Wardraft_Dev_GrantPollSelfTest_FakeServer_TypeInfo);
		__this_01 = auVar33._0_8_;
		Wardraft_Dev_GrantPollSelfTest_FakeServer.ctor(__this_01,auVar33._8_8_);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy.PollEnabled = true;
		Wardraft_Arsenal_Economy.TestResetPoll();
		Wardraft_Arsenal_Entitlements.ClearServerSkus();
		UnityEngine_PlayerPrefs.SetString("wd_arsenal_equipped","");
		pMVar20 = 0x0;
		UnityEngine_PlayerPrefs.SetString("wd_arsenal_owned","");
		UnityEngine_PlayerPrefs.Save();
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.ReloadForTests();
		if (__this_01 == null) goto LAB_029689ac;
		Wardraft_Dev_GrantPollSelfTest_FakeServer.Inv(&WStack_d0,__this_01,true,pMVar20);
		func_0x05699ae0(&WStack_130,&WStack_d0,0x60);
		Wardraft_Arsenal_Economy.Use(__this_01,&WStack_130);
		bVar5 = Wardraft_Arsenal_Economy.get_Active();
		if (bVar5) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Arsenal_ArsenalStore.get_Credits();
			bVar5 = iVar6 == 1000;
		}
		else {
			bVar5 = false;
		}
		if (this == null) goto LAB_029689ac;
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,"fake server economy on (1000 DRAFTS)",in_x3);
		iVar6 = __this_01.refreshes;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy.Poll("test A");
		if (__this_01.polls == 1) {
			bVar5 = __this_01.refreshes == iVar6;
		}
		else {
			bVar5 = false;
		}
		pSVar8 = func_0x02600adc(string___TypeInfo,5);
		if (pSVar8 == null) goto LAB_029689ac;
		if ((int)pSVar8.Length == 0) goto LAB_029689b0;
		pSVar8[0] = "A: a poll with nothing waiting reads nothing (polls ";
		func_0x026009b8(pSVar8.m_Items);
		pSVar9 = System_Int32.ToString((int)&__this_01.polls);
		if ((uint)pSVar8.Length < 2) goto LAB_029689b0;
		pSVar8[1] = pSVar9;
		func_0x026009b8(pSVar8.m_Items + 1,pSVar9);
		if ((uint)pSVar8.Length < 3) goto LAB_029689b0;
		pSVar8[2] = ", reads ";
		func_0x026009b8(pSVar8.m_Items + 2);
		uStack_68 = CONCAT44(uStack_68._4_4_,__this_01.refreshes - iVar6);
		pSVar9 = System_Int32.ToString((int)&uStack_68);
		if ((uint)pSVar8.Length < 4) goto LAB_029689b0;
		pSVar8[3] = pSVar9;
		func_0x026009b8(pSVar8.m_Items + 3,pSVar9);
		if ((uint)pSVar8.Length < 5) goto LAB_029689b0;
		pSVar8[4] = ")";
		func_0x026009b8();
		pSVar9 = System_String.Concat(pSVar8);
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,pSVar9,in_x3);
		pSVar9 = "mask_bone";
		if (__this_00 == null) goto LAB_029689ac;
		pIVar17 = __this_00 + 1;
		*(undefined4 *)&pIVar17.klass = 0;
		__this_02 = func_0x02600c80(System_Action_TypeInfo);
		pMVar20 = 0x0;
		System_Action.ctor(__this_02,__this_00, (longlong)Method_Wardraft_Dev_GrantPollSelfTest_<>c__DisplayClass21_0_<Run1>b__0__);
		if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_ArsenalStore.add_Changed(__this_02);
		pMVar4 = Method_System_Collections_Generic_List<string>_Add__;
		pSVar10 = __this_01.waiting;
		if (pSVar10 == null) goto LAB_029689ac;
		pSVar8 = pSVar10._items;
		pSVar10._version = pSVar10._version + 1;
		if (pSVar8 == null) goto LAB_029689ac;
		uVar7 = pSVar10._size;
		if (uVar7 < (uint)pSVar8.Length) {
			pSVar10._size = uVar7 + 1;
			pSVar8[(int)uVar7] = pSVar9;
			func_0x026009b8(pSVar8.m_Items + (int)uVar7,pSVar9);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar10,pSVar9, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy.TestResetPoll();
		Wardraft_Arsenal_Economy.Poll("test B");
		Wardraft_Arsenal_ArsenalStore.remove_Changed(__this_02);
		if (__this_01.refreshes == iVar6 + 1) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar9);
			if (!bVar5) goto LAB_029677e8;
			if (*(int *)&pIVar17.klass < 1) {
				bVar5 = false;
			}
			else {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar6 = System_Array.IndexOf<object>( Wardraft_Arsenal_Economy. _LastArrivedItems_k__BackingField,pSVar9, Method_System_Array_IndexOf<string>__);
				bVar5 = (bool)((byte)~(byte)((uint)iVar6 >> 0x18) >> 7);
			}
		}
		else {
		LAB_029677e8:
			bVar5 = false;
		}
		pSVar8 = func_0x02600adc(string___TypeInfo,5);
		if (pSVar8 == null) goto LAB_029689ac;
		if ((int)pSVar8.Length == 0) goto LAB_029689b0;
		pSVar8[0] = "B: a waiting grant -> the poll reads at once -> '";
		func_0x026009b8(pSVar8.m_Items);
		if ((uint)pSVar8.Length < 2) goto LAB_029689b0;
		pSVar8[1] = pSVar9;
		func_0x026009b8(pSVar8.m_Items + 1,pSVar9);
		if ((uint)pSVar8.Length < 3) goto LAB_029689b0;
		pSVar8[2] = "' OWNED, store Changed fired (";
		func_0x026009b8(pSVar8.m_Items + 2);
		pSVar11 = System_Int32.ToString((int)pIVar17);
		if ((uint)pSVar8.Length < 4) goto LAB_029689b0;
		pSVar8[3] = pSVar11;
		func_0x026009b8(pSVar8.m_Items + 3,pSVar11);
		if ((uint)pSVar8.Length < 5) goto LAB_029689b0;
		pSVar8[4] = "), logged as arrived";
		func_0x026009b8();
		pSVar11 = System_String.Concat(pSVar8);
		if (this == null) goto LAB_029689ac;
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,pSVar11,pMVar20);
		pWVar12 = Wardraft_Arsenal_ArsenalCatalog.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar12,null);
		pWVar28 = 0x0;
		if (bVar5) {
			pWVar12 = Wardraft_Arsenal_ArsenalCatalog.Get();
			if (pWVar12 == null) goto LAB_029689ac;
			pWVar28 = Wardraft_Arsenal_ArsenalCatalog.Find(pWVar12,pSVar9);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar28,null);
		if (bVar5) {
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_Arsenal_ArsenalStore.SlotOf(pWVar28);
			iVar6 = Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar11,pSVar9);
			if (iVar6 != 0) goto LAB_029679b0;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_Arsenal_ArsenalStore.SlotOf(pWVar28);
			pSVar11 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar11);
			bVar5 = System_String.op_Equality(pSVar11,pSVar9);
		}
		else {
		LAB_029679b0:
			bVar5 = false;
		}
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,"B: usable in the LOCKER at once (equipped)",pMVar20);
		x = Wardraft_Arsenal_BundleDefinition.Load("OGPack");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,"OGPack bundle asset found",pMVar20);
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		pMVar20 = Method_System_Collections_Generic_List<string>_Add__;
		if (bVar5) {
			if ((x == null) || (pSVar10 = __this_01.waitingSkus, pSVar10 == null)) goto LAB_029689ac;
			pSVar9 = x.sku;
			pSVar8 = pSVar10._items;
			pSVar10._version = pSVar10._version + 1;
			if (pSVar8 == null) goto LAB_029689ac;
			uVar7 = pSVar10._size;
			if (uVar7 < (uint)pSVar8.Length) {
				pSVar10._size = uVar7 + 1;
				pSVar8[(int)uVar7] = pSVar9;
				func_0x026009b8(pSVar8.m_Items + (int)uVar7);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar10,pSVar9, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar20 + 0x20) + 0xc0) + 0x70));
			}
			if (__this_01.waiting == null) goto LAB_029689ac;
			System_Collections_Generic_List<object>.AddRange(__this_01.waiting, x.grantItems, Method_System_Collections_Generic_List<string>_AddRange__);
			bVar5 = Wardraft_Arsenal_Entitlements.Owns(x.sku);
			if (bVar5) {
				pWVar13 = Wardraft_Arsenal_Entitlements.get_Current();
				if (pWVar13 == null) goto LAB_029689ac;
				pWVar22 = pWVar13.klass;
				pSVar9 = x.sku;
				uVar2._0_1_ = (pWVar22._2).rank;
				uVar2._1_1_ = (pWVar22._2).minimumAlignment;
				uVar25 = (ulong)uVar2;
				if (uVar25 != 0) {
					piVar26 = &((pWVar22._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar26 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
							pVVar14 = pWVar22.vtable + *piVar26;
							goto LAB_02967b68;
						}
						uVar25 = uVar25 - 1;
						piVar26 = piVar26 + 4;
					} while (uVar25 != 0);
				}
				pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02967b68:
				uVar7 = (*pVVar14.methodPtr)(pWVar13,pSVar9,pVVar14.method);
				uVar7 = uVar7 & 1;
			}
			else {
				uVar7 = 0;
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_Economy.TestResetPoll();
			Wardraft_Arsenal_Economy.Poll("test C");
			pSVar8 = x.grantItems;
			uStack_68 = uStack_68 & 0xffffffff00000000;
			if (pSVar8 == null) goto LAB_029689ac;
			uVar24 = (uint)pSVar8.Length;
			if ((int)uVar24 < 1) {
				bVar30 = 1;
			}
			else {
				uVar21 = 0;
				bVar30 = 1;
				do {
					if (uVar24 <= uVar21) goto LAB_029689b0;
					pSVar9 = pSVar8[(int)uVar21];
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar9);
					bVar30 = bVar30 & bVar5;
					uVar21 = (int)uStack_68 + 1;
					uStack_68 = CONCAT44(uStack_68._4_4_,uVar21);
					uVar24 = (uint)pSVar8.Length;
				} while ((int)uVar21 < (int)uVar24);
			}
			bVar5 = Wardraft_Arsenal_Entitlements.Owns(x.sku);
			if (bVar5) {
				bVar5 = Wardraft_Arsenal_Entitlements.ServerOwns(x.sku);
			}
			else {
				bVar5 = false;
			}
			pSVar9 = System_String.Join(", ",x.grantItems);
			ppSVar1 = &"";
			if (uVar7 != 0) {
				ppSVar1 = &" [the local test store owned it already]";
			}
			pSVar11 = *ppSVar1;
			pSVar9 = System_String.Concat("C: dashboard OG PACK -> station OWNED (server SKU) + every item (",pSVar9,")",pSVar11);
			Wardraft_Dev_GrantPollSelfTest.Check(this,(bool)(bVar30 & bVar5),pSVar9,pSVar11);
			pSVar8 = x.onByDefault;
			if (pSVar8 == null) {
				pSVar8 = func_0x02600adc(string___TypeInfo,0);
				uStack_68 = uStack_68 & 0xffffffff00000000;
				if (pSVar8 == null) goto LAB_029689ac;
			}
			else {
				uStack_68 = uStack_68 & 0xffffffff00000000;
			}
			uVar7 = (uint)pSVar8.Length;
			if (0 < (int)uVar7) {
				uVar24 = 0;
				do {
					if (uVar7 <= uVar24) goto LAB_029689b0;
					pSVar9 = pSVar8[(int)uVar24];
					pWVar12 = Wardraft_Arsenal_ArsenalCatalog.Get();
					if (pWVar12 == null) goto LAB_029689ac;
					pWVar28 = Wardraft_Arsenal_ArsenalCatalog.Find(pWVar12,pSVar9);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar28,null);
					if (bVar5) {
						if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Arsenal_ArsenalStore.SlotOf(pWVar28);
						pSVar11 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar11);
						bVar5 = System_String.op_Equality(pSVar11,pSVar9);
					}
					else {
						bVar5 = false;
					}
					pMVar20 = 0x0;
					pSVar9 = System_String.Concat("C: '",pSVar9,"' (on by default) switched ON in its empty slot");
					Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,pSVar9,pMVar20);
					uVar24 = (int)uStack_68 + 1;
					uStack_68 = CONCAT44(uStack_68._4_4_,uVar24);
					uVar7 = (uint)pSVar8.Length;
				} while ((int)uVar24 < (int)uVar7);
			}
		}
		iVar6 = __this_01.refreshes;
		__this_01.rev = __this_01.rev + 3;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy.TestResetPoll();
		Wardraft_Arsenal_Economy.Poll("test D");
		if (__this_01.refreshes == iVar6 + 1) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Arsenal_Economy._AppliedRev_k__BackingField == __this_01.rev;
		}
		else {
			bVar5 = false;
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uStack_68 = CONCAT44(uStack_68._4_4_, Wardraft_Arsenal_Economy._AppliedRev_k__BackingField);
		pSVar9 = System_Int32.ToString((int)&uStack_68);
		pMVar20 = 0x0;
		pSVar9 = System_String.Concat("D: a newer server revision -> one read (rev ",pSVar9,")");
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,pSVar9,pMVar20);
		iVar6 = __this_01.refreshes;
		__this_01.noPoll = true;
		Wardraft_Arsenal_Economy.TestResetPoll();
		Wardraft_Arsenal_Economy.Poll("test E");
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy._PollUnsupported_k__BackingField == false) || (__this_01.refreshes != iVar6 + 1)) {
			bVar5 = false;
		}
		else {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar32 = Wardraft_Arsenal_Economy.get_PollInterval();
			bVar5 = 240.0 <= fVar32;
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fStack_6c = Wardraft_Arsenal_Economy.get_PollInterval();
		pSVar9 = System_Single.ToString(fStack_6c,&fStack_6c);
		pMVar20 = 0x0;
		pSVar9 = System_String.Concat("E: no wdGrantPoll on the live CloudScript -> one read, then timer reads only every ",pSVar9," s");
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,pSVar9,pMVar20);
		pIVar3 = Wardraft_Arsenal_Economy_var;
		iVar6 = __this_01.refreshes;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
		if (pSVar15 == null) goto LAB_029689ac;
		pSVar16 =  (*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,"lastPoll",0x28, (pSVar15.klass.vtable)._87_unknown.method);
		WStack_d0.ok = false;
		WStack_d0._1_3_ = 0xc479c0;
		pIVar17 = func_0x02600b74(float_TypeInfo,&WStack_d0);
		if (pSVar16 == null) goto LAB_029689ac;
		pMVar20 = 0x0;
		System_Reflection_FieldInfo.SetValue(pSVar16,0x0,pIVar17);
		Wardraft_Arsenal_Economy.Poll("timer");
		Wardraft_Dev_GrantPollSelfTest.Check(this,__this_01.refreshes == iVar6,"E: (review SF1) a timer tick right after a read does NOT read again without the cheap poll",pMVar20);
		bVar5 = Wardraft_Backend_PlayFabEconomy.IsMissingFunction("AccountNotFound User not found");
		if (bVar5) {
			bVar5 = false;
		}
		else {
			bVar5 = Wardraft_Backend_PlayFabEconomy.IsMissingFunction("CloudScriptNotFound No function named wdGrantPoll was found to execute");
		}
		Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,"E: (review NIT 1) only CloudScript's own function-not-found error counts as a missing wdGrantPoll",pMVar20);
		__this_01.noPoll = false;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy.TestResetPoll();
		iVar6 = __this_01.refreshes;
		Wardraft_Arsenal_Economy.RefreshSoon();
		Wardraft_Dev_GrantPollSelfTest.Check(this,__this_01.refreshes == iVar6 + 1,"F: the store / locker opening reads the inventory at once",pMVar20);
		Wardraft_Arsenal_Economy.TestResetPoll();
		iVar6 = __this_01.refreshes;
		__this_01.stuckPending = 1;
		fVar32 = Wardraft_Arsenal_Economy.get_PollInterval();
		iVar31 = 6;
		uStack_68 = CONCAT44(fVar32,(int)uStack_68);
		do {
			pIVar3 = Wardraft_Arsenal_Economy_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)pIVar3);
			if (pSVar15 == null) goto LAB_029689ac;
			pSVar16 =  (*(pSVar15.klass.vtable)._87_unknown.methodPtr) (pSVar15,"lastPoll",0x28, (pSVar15.klass.vtable)._87_unknown.method);
			WStack_d0.ok = false;
			WStack_d0._1_3_ = 0xc479c0;
			pIVar17 = func_0x02600b74(float_TypeInfo,&WStack_d0);
			if (pSVar16 == null) goto LAB_029689ac;
			pMVar20 = 0x0;
			System_Reflection_FieldInfo.SetValue(pSVar16,0x0,pIVar17);
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_Economy.Poll("timer");
			iVar31 = iVar31 + -1;
		} while (iVar31 != 0);
		if (__this_01.refreshes - iVar6 == 3) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Arsenal_Economy.stuckReported == false) goto LAB_029682c8;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar32 = Wardraft_Arsenal_Economy.get_PollInterval();
			bVar5 = uStack_68._4_4_ < fVar32;
		}
		else {
		LAB_029682c8:
			bVar5 = false;
		}
		pSVar8 = func_0x02600adc(string___TypeInfo,7);
		if (pSVar8 == null) goto LAB_029689ac;
		if ((int)pSVar8.Length != 0) {
			pSVar8[0] = "I: a grant the server keeps reporting but a read never clears: ";
			func_0x026009b8(pSVar8.m_Items);
			uStack_68 = CONCAT44(uStack_68._4_4_,__this_01.refreshes - iVar6);
			pSVar9 = System_Int32.ToString((int)&uStack_68);
			if (1 < (uint)pSVar8.Length) {
				pSVar8[1] = pSVar9;
				func_0x026009b8(pSVar8.m_Items + 1,pSVar9);
				if (2 < (uint)pSVar8.Length) {
					pSVar8[2] = " reads, then given up (interval ";
					fVar32 = (float)func_0x026009b8(pSVar8.m_Items + 2);
					pSVar9 = System_Single.ToString(fVar32,((long)&uStack_68 + 4));
					if (3 < (uint)pSVar8.Length) {
						pSVar8[3] = pSVar9;
						func_0x026009b8(pSVar8.m_Items + 3,pSVar9);
						if (4 < (uint)pSVar8.Length) {
							pSVar8[4] = " -> ";
							func_0x026009b8();
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fStack_6c = Wardraft_Arsenal_Economy.get_PollInterval();
							pSVar9 = System_Single.ToString(fStack_6c,&fStack_6c);
							if (5 < (uint)pSVar8.Length) {
								pSVar8[5] = pSVar9;
								func_0x026009b8(pSVar8.m_Items + 5,pSVar9);
								if (6 < (uint)pSVar8.Length) {
									pSVar8[6] = " s)";
									func_0x026009b8();
									pSVar9 = System_String.Concat(pSVar8);
									Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,pSVar9,pMVar20);
									__this_01.stuckPending = 0;
									Wardraft_Arsenal_Economy.TestResetPoll();
									UnityEngine_PlayerPrefs.SetString("wd_owned_skus","og_pack|christmas_bundle");
									UnityEngine_PlayerPrefs.Save();
									__this_03 =  func_0x02600c80(Wardraft_Backend_MetaEntitlements_TypeInfo);
									Wardraft_Backend_MetaEntitlements.ctor(__this_03);
									if (__this_03 != null) {
										bVar5 = Wardraft_Backend_MetaEntitlements.Owns(__this_03,"og_pack");
										__this_04 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
										System_Collections_Generic_HashSet<object>.ctor(__this_04,  Method_System_Collections_Generic_HashSet<string>__ctor__);
										if (__this_04 != null) {
											System_Collections_Generic_HashSet<object>.Add(__this_04,"christmas_bundle",  Method_System_Collections_Generic_HashSet<string>_Add__);
											pSVar10 = Wardraft_Backend_MetaEntitlements.DropNotListed(__this_03,  __this_04);
											if ((!bVar5) || (bVar5 = Wardraft_Backend_MetaEntitlements.Owns(__this_03,"og_pack"), bVar5)) {
												bVar5 = false;
											}
											else {
												bVar5 = Wardraft_Backend_MetaEntitlements.Owns(__this_03,"christmas_bundle");
												if (bVar5) {
													if (pSVar10 == null) goto LAB_029689ac;
													if (pSVar10._size == 1) {
														pSVar9 = UnityEngine_PlayerPrefs.GetString("wd_owned_skus","");
														if (pSVar9 == null) goto LAB_029689ac;
														bVar5 = System_String.Contains(pSVar9,"og_pack");
														bVar5 = (bool)(~bVar5 & 1);
													}
													else {
														bVar5 = false;
													}
												}
												else {
													bVar5 = false;
												}
											}
											if (this != null) {
												Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,"G: a SKU only the local cache claimed (og_pack) is dropped after a complete Meta restore; christmas_bundle (listed) kept",pMVar20);
												auVar33 = func_0x02600c80(Wardraft_Dev_GrantPollSelfTest_FakeSink_TypeInfo);
												__this_05 = auVar33._0_8_;
												Wardraft_Dev_GrantPollSelfTest_FakeSink.ctor(__this_05,auVar33._8_8_);
												ppWVar18 = &Wardraft_Backend_PlayerReports.Sink;
												*ppWVar18 = __this_05;
												func_0x026009b8(ppWVar18,__this_05);
												if ((Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar27 = Wardraft_Dev_GrantPollSelfTest_<>c. __9__21_1;
												if (pSVar27 == null) {
													if ((Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar29 = Wardraft_Dev_GrantPollSelfTest_<>c.__9;
													pSVar27 =  func_0x02600c80(System_Func<int,_string>_TypeInfo);
													System_Func<int,_object>.ctor(pSVar27,pWVar29, (longlong) Method_Wardraft_Dev_GrantPollSelfTest_<>c_<Run1>b__21_1__, 0x0);
													ppSVar19 = &Wardraft_Dev_GrantPollSelfTest_<>c. __9__21_1;
													*ppSVar19 = pSVar27;
													func_0x026009b8(ppSVar19,pSVar27);
												}
												Wardraft_Backend_PlayerReports.MetaIdOfActor = pSVar27;
												func_0x026009b8(Wardraft_Backend_PlayerReports_TypeInfo.static_fields,pSVar27);
												if ((Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar27 = Wardraft_Dev_GrantPollSelfTest_<>c. __9__21_2;
												if (pSVar27 == null) {
													if ((Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar29 = Wardraft_Dev_GrantPollSelfTest_<>c.__9;
													pSVar27 =  func_0x02600c80(System_Func<int,_string>_TypeInfo);
													System_Func<int,_object>.ctor(pSVar27,pWVar29, (longlong) Method_Wardraft_Dev_GrantPollSelfTest_<>c_<Run1>b__21_2__, 0x0);
													ppSVar19 = &Wardraft_Dev_GrantPollSelfTest_<>c. __9__21_2;
													*ppSVar19 = pSVar27;
													func_0x026009b8(ppSVar19,pSVar27);
												}
												ppSVar19 = &Wardraft_Backend_PlayerReports. PlayFabIdOfActor;
												*ppSVar19 = pSVar27;
												func_0x026009b8(ppSVar19,pSVar27);
												*(undefined2 *)((long)&__this_00[1].klass + 4) = 0;
												__this_06 =  func_0x02600c80(System_Action<bool>_TypeInfo);
												System_Action<bool>.ctor(__this_06,__this_00, (longlong) Method_Wardraft_Dev_GrantPollSelfTest_<>c__DisplayClass21_0_<Run1>b__3__,null);
												Wardraft_Backend_PlayerReports.Report(0x2a,__this_06,"test_k2");
												if (__this_05 != null) {
													if ((__this_05.resolving == 1) && (__this_05.writes == 0)) {
														pWVar23 = Wardraft_Backend_PlayerReports. _LastRecord_k__BackingField;
														if (pWVar23 == null) {
															bVar5 = false;
														}
														else {
															bVar5 = System_String.op_Equality(pWVar23.reportedMetaId,"777001");
															if (bVar5) {
																bVar5 = *(char *)((long)&__this_00[1].klass + 4) != '\0';
															}
															else {
																bVar5 = false;
															}
														}
													}
													else {
														bVar5 = false;
													}
													aSStack_70[0] = *((long)&__this_00[1].klass + 4);
													pSVar9 = System_Nullable<bool>.ToString(aSStack_70,  Method_System_Nullable<bool>_ToString__);
													pMVar20 = 0x0;
													pSVar9 = System_String.Concat("H: no networked Meta id -> the server's answer (777001) goes to Meta's report flow (launched: ",pSVar9,")");
													if (this != null) {
														Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,pSVar9,pMVar20);
														if ((Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo._2).cctor_finished == 0)
														{
															func_0x02600b6c();
														}
														pSVar27 = Wardraft_Dev_GrantPollSelfTest_<>c. __9__21_4;
														if (pSVar27 == null) {
															if ((Wardraft_Dev_GrantPollSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															pWVar29 = Wardraft_Dev_GrantPollSelfTest_<>c. __9;
															pSVar27 =  func_0x02600c80(System_Func<int,_string>_TypeInfo);
															System_Func<int,_object>.ctor(pSVar27,pWVar29, (longlong) Method_Wardraft_Dev_GrantPollSelfTest_<>c_<Run1>b__21_4__, 0x0);
															ppSVar19 = &Wardraft_Dev_GrantPollSelfTest_<>c. __9__21_4;
															*ppSVar19 = pSVar27;
															func_0x026009b8(ppSVar19,pSVar27);
														}
														Wardraft_Backend_PlayerReports.MetaIdOfActor = pSVar27;
														func_0x026009b8(Wardraft_Backend_PlayerReports_TypeInfo.static_fields, pSVar27);
														pMVar20 = 0x0;
														Wardraft_Backend_PlayerReports.Report(0x2b,0x0,"test_k2_old");
														if (__this_05.writes == 1) {
															pWVar23 = Wardraft_Backend_PlayerReports. _LastRecord_k__BackingField;
															if (pWVar23 == null) goto LAB_029689ac;
															bVar5 = System_String.op_Equality(pWVar23.reportedMetaId,"999");
														}
														else {
															bVar5 = false;
														}
														Wardraft_Dev_GrantPollSelfTest.Check(this,bVar5,"H: an old build's networked Meta id is used directly (no server round trip)",pMVar20);
														return;
													}
												}
											}
										}
									}
		LAB_029689ac:
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
		}
		LAB_029689b0:
		ThrowIndexOutOfRangeException();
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GrantPollSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_GrantPollSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_GrantPollSelfTest_TypeInfo.static_fields;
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
}

