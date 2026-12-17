// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class V67PlayFabSelfTest.FakeServer : IEconomyServer, IGrantPoll // TypeDefIndex: 1508
{
	// Fields
	public int polls; // 0x10
	public int refreshes; // 0x14

	// Methods

	public EconomyAnswer Inv(bool ok = True)
	{
		System_String_o **ppSVar1;
		ulong uStack_a0;
		System_String_o *pSStack_98;
		undefined4 uStack_90;
		undefined4 uStack_8c;
		undefined4 uStack_88;
		undefined4 uStack_84;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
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
		uStack_80 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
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
		uStack_8c = 1000;
		uStack_88 = 1;
		uStack_80 = func_0x02600adc(string___TypeInfo,0);
		func_0x026009b8(&uStack_80,uStack_80);
		uStack_78 = func_0x02600adc(string___TypeInfo,0);
		func_0x026009b8(&uStack_78);
		uStack_70 = func_0x02600adc(string___TypeInfo,0);
		func_0x026009b8(&uStack_70,uStack_70);
		func_0x05699ae0(__return_storage_ptr__,&uStack_a0,0x60);
		return;
	}

	public void Buy(string itemId, Action<EconomyAnswer> done)
	{
		longlong lVar1;
		code *pcVar2;
		Wardraft_Arsenal_EconomyAnswer_o WStack_e0;
		undefined1 auStack_80 [96];

		Wardraft_Dev_V67PlayFabSelfTest_FakeServer.Inv(&WStack_e0,this,false,done);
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

		Wardraft_Dev_V67PlayFabSelfTest_FakeServer.Inv(&WStack_e0,this,false,done);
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

		Wardraft_Dev_V67PlayFabSelfTest_FakeServer.Inv(&WStack_e0,this,false,purchaseId);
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
		longlong lVar1;
		code *pcVar2;
		Wardraft_Arsenal_EconomyAnswer_o WStack_e0;
		undefined1 auStack_80 [96];

		this.refreshes = this.refreshes + 1;
		Wardraft_Dev_V67PlayFabSelfTest_FakeServer.Inv(&WStack_e0,this,true,method);
		if (done != null) {
			pcVar2 = (code *)done.invoke_impl;
			lVar1 = done.method_code;
			func_0x05699ae0(auStack_80,&WStack_e0,0x60);
			(*pcVar2)(lVar1,auStack_80,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Poll(Action<GrantPollAnswer> done)
	{
		System_String_o *pSStack_60;
		undefined8 uStack_58;
		undefined8 uStack_50;
		System_String_o *pSStack_48;
		undefined8 uStack_40;

		this.polls = this.polls + 1;
		pSStack_60 = "Ok";
		uStack_58 = 0;
		func_0x026009b8(&pSStack_60);
		uStack_58 = 1;
		if (done != null) {
			pSStack_48 = pSStack_60;
			uStack_50 = 0x101;
			uStack_40 = 1;
			(*(code *)done.invoke_impl)(done.method_code,&uStack_50,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private sealed class V67PlayFabSelfTest.FakeSave : ISaveService // TypeDefIndex: 1509
{
	// Fields
	public string Stored; // 0x10
	public int loads; // 0x18
	public int saves; // 0x1C

	// Methods

	public void Load(Action<SaveLoadOutcome, string> done)
	{
		this.loads = this.loads + 1;
		if (done != null) {
			(*(code *)done.invoke_impl) (done.method_code,this.Stored == 0x0,this.Stored, done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Save(string json, Action<bool> done)
	{
		this.Stored = json;
		this.saves = this.saves + 1;
		func_0x026009b8();
		if (done != null) {
			(*(code *)done.invoke_impl)(done.method_code,1,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class V67PlayFabSelfTest.<>c__DisplayClass23_0 // TypeDefIndex: 1510
{
	// Fields
	public bool done; // 0x10
	public SaveSync sync; // 0x18
	public V67PlayFabSelfTest.FakeSave svc; // 0x20
	public int s1; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <PartB>b__0(bool _)
	{
		this.done = true;
		return;
	}

	internal bool <PartB>b__1()
	{
		int iVar1;

		if (this.sync != null) {
			iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_save_dirty",0);
			return iVar1 == 1;
		}
		ThrowNullReferenceException();
	}

	internal void <PartB>b__2(bool _)
	{
		this.done = true;
		return;
	}

	internal bool <PartB>b__3()
	{
		int iVar1;

		if (this.sync != null) {
			iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_save_dirty",0);
			return iVar1 == 1;
		}
		ThrowNullReferenceException();
	}

	internal bool <PartB>b__4()
	{
		if (this.svc != null) {
			return this.s1 < this.svc.saves;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class V67PlayFabSelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 1511
{
	// Fields
	public LoginOutcome outc; // 0x10
	public bool done; // 0x14
	public string rep; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <PartC>b__0(LoginOutcome o, string id, string e)
	{
		this.outc = o;
		this.done = true;
		return;
	}

	internal void <PartC>b__1(string x)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this.rep;
		*ppSVar4 = x;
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
}

// Namespace: 
[CompilerGenerated]
private sealed class V67PlayFabSelfTest.<PartA>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1512
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V67PlayFabSelfTest <>4__this; // 0x20
	private V67PlayFabSelfTest.FakeServer <f>5__2; // 0x28
	private int <p>5__3; // 0x30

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
		uint uVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		Wardraft_Dev_V67PlayFabSelfTest_FakeServer_o *__this_00;
		undefined8 uVar6;
		Wardraft_Dev_V67PlayFabSelfTest_c *pWVar7;
		System_Collections_IEnumerator_o *pSVar8;
		Wardraft_Arsenal_EconomyPoller_c *pWVar9;
		System_String_o *pSVar10;
		Il2CppObject *pIVar11;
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
		MethodInfo *in_x3;
		MethodInfo *pMVar12;
		int iVar13;
		Wardraft_Dev_V67PlayFabSelfTest_FakeServer_o *pWVar14;
		Wardraft_Arsenal_EconomyPoller_StaticFields *pWVar15;
		Wardraft_Dev_V67PlayFabSelfTest_o *__this_01;
		Wardraft_Arsenal_EconomyPoller_o *pWVar16;
		Wardraft_Dev_V67PlayFabSelfTest_FakeServer_o **ppWVar17;
		undefined1 auStack_a4 [4];
		Wardraft_Arsenal_EconomyAnswer_o WStack_a0;
		System_Nullable_bool__o aSStack_38 [2];
		undefined4 uStack_34;

		if ((uint)this.__1__state < 8) {
			__this_01 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if ((__this_01 != null) && (__this_01.r != null)) {
					System_Text_StringBuilder.AppendLine(__this_01.r,"-- A grant poll gating");
					pWVar14 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_FakeServer_TypeInfo);
					System_Object.ctor(pWVar14);
					ppWVar17 = &this._f_5__2;
					*ppWVar17 = pWVar14;
					func_0x026009b8(ppWVar17,pWVar14);
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_Economy.PollEnabled = true;
					Wardraft_Arsenal_Economy.TestResetPoll();
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_EconomyPoller.TestReset();
					Wardraft_Arsenal_EconomyPoller.TestInterval = 5.5;
					uStack_34 = (uint)uStack_34._2_2_ << 0x10;
					pMVar12 = Method_System_Nullable<bool>__ctor__;
					System_Nullable<bool>.ctor(&uStack_34,false, Method_System_Nullable<bool>__ctor__);
					Wardraft_Arsenal_EconomyPoller.TestInLobby = uStack_34._0_2_;
					pWVar14 = *ppWVar17;
					if (pWVar14 != null) {
						Wardraft_Dev_V67PlayFabSelfTest_FakeServer.Inv(&WStack_a0,__this_00,true,pMVar12);
						Wardraft_Arsenal_Economy.Use(pWVar14,&WStack_a0);
						if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar16 = Wardraft_Arsenal_EconomyPoller. _Instance_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar16,null);
						if (bVar3) {
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = Wardraft_Arsenal_Economy.get_Active();
						}
						else {
							bVar3 = false;
						}
						Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,bVar3,"fake economy on, poller present",in_x3);
						pWVar7 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
						if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
							pWVar7 = func_0x02600b6c();
						}
						pSVar8 = Wardraft_Dev_V67PlayFabSelfTest.Wait(13.0,pWVar7);
						this.__2__current = pSVar8;
						func_0x026009b8(&this.__2__current,pSVar8);
						this.__1__state = 1;
						return true;
					}
				}
				goto code_r0x02b530f8;
			case 1:
				pWVar14 = this._f_5__2;
				this.__1__state = -1;
				if (pWVar14 == null) goto code_r0x02b530f8;
				if (pWVar14.polls == 0) {
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
						method = extraout_x1_08;
					}
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
					}
					pWVar14 = this._f_5__2;
					bVar3 = Wardraft_Arsenal_EconomyPoller._TimerPolls_k__BackingField == 0;
					if (pWVar14 == null) goto code_r0x02b530f8;
				}
				else {
					bVar3 = false;
				}
				uStack_34 = pWVar14.polls;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_34);
				pSVar10 = System_String.Format("A1 not in the lobby for 13 s (interval 5.5 s): no timer poll (polls {0})",pIVar11);
				if (__this_01 == null) goto code_r0x02b530f8;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,bVar3,pSVar10,in_x3);
				aSStack_38[0].hasValue = false;
				aSStack_38[0].value = false;
				System_Nullable<bool>.ctor(aSStack_38,true,Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Arsenal_EconomyPoller.TestInLobby = aSStack_38[0];
				pWVar7 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_V67PlayFabSelfTest.Wait(0.3,pWVar7);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar13 = 2;
				break;
			case 2:
				this.__1__state = -1;
				if (this._f_5__2 == null) goto code_r0x02b530f8;
				if (this._f_5__2.polls == 1) {
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
						method = extraout_x1_00;
					}
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
					}
					bVar3 = System_String.op_Equality(Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField,"arrive");
					if (!bVar3) goto code_r0x02b52a48;
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = Wardraft_Arsenal_EconomyPoller._ArrivePolls_k__BackingField == 1;
				}
				else {
		code_r0x02b52a48:
					bVar3 = false;
				}
				if (this._f_5__2 == null) {
		code_r0x02b530f8:
					ThrowNullReferenceException();
				}
				uStack_34 = this._f_5__2.polls;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_34);
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo);
				}
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar12 = 0x0;
				pSVar10 = System_String.Format("A2 arriving in the plane: one poll at once (polls {0}, why '{1}')",pIVar11,  Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField);
				if (__this_01 == null) goto code_r0x02b530f8;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,bVar3,pSVar10,pMVar12);
				pWVar7 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_V67PlayFabSelfTest.Wait(6.2,pWVar7);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar13 = 3;
				break;
			case 3:
				this.__1__state = -1;
				if (this._f_5__2 == null) goto code_r0x02b530f8;
				if (this._f_5__2.polls == 2) {
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
						method = extraout_x1_02;
					}
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
					}
					bVar3 = System_String.op_Equality(Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField,"timer");
					if (!bVar3) goto code_r0x02b52b34;
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = Wardraft_Arsenal_EconomyPoller._TimerPolls_k__BackingField == 1;
				}
				else {
		code_r0x02b52b34:
					bVar3 = false;
				}
				if (this._f_5__2 == null) goto code_r0x02b530f8;
				uStack_34 = this._f_5__2.polls;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_34);
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo);
				}
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar12 = 0x0;
				pSVar10 = System_String.Format("A3 in the lobby: the timer polls at its cadence (polls {0}, why '{1}')",pIVar11,  Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField);
				if (__this_01 == null) goto code_r0x02b530f8;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,bVar3,pSVar10,pMVar12);
				aSStack_38[0].hasValue = false;
				aSStack_38[0].value = false;
				System_Nullable<bool>.ctor(aSStack_38,false,Method_System_Nullable<bool>__ctor__);
				pWVar9 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
				Wardraft_Arsenal_EconomyPoller.TestInLobby = aSStack_38[0];
				if (this._f_5__2 == null) goto code_r0x02b530f8;
				this._p_5__3 = this._f_5__2.polls;
				if ((pWVar9._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar9 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
				}
				pWVar16 = pWVar9.static_fields._Instance_k__BackingField;
				auStack_a4[0] = 1;
				uVar6 = func_0x02600b74(bool_TypeInfo,auStack_a4);
				if (pWVar16 == null) goto code_r0x02b530f8;
				FUN_054613e8(pWVar16,"OnApplicationFocus",uVar6,0);
				pWVar7 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_V67PlayFabSelfTest.Wait(6.2,pWVar7);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar13 = 4;
				break;
			case 4:
				this.__1__state = -1;
				if (this._f_5__2 == null) goto code_r0x02b530f8;
				iVar13 = this._f_5__2.polls;
				iVar1 = this._p_5__3;
				uStack_34 = iVar13 - iVar1;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_34);
				pSVar10 = System_String.Format("A4 mid-match: a focus return (Meta menu) and the timer poll nothing (polls {0})",pIVar11);
				if (__this_01 == null) goto code_r0x02b530f8;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,iVar13 == iVar1,pSVar10,in_x3);
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Arsenal_EconomyPoller._Instance_k__BackingField;
				aSStack_38[0] = (System_Nullable_bool__o)((ushort)aSStack_38[0].value << 8);
				uVar6 = func_0x02600b74(bool_TypeInfo,aSStack_38);
				if (pWVar16 == null) goto code_r0x02b530f8;
				FUN_054613e8(pWVar16,"OnApplicationPause",uVar6,0);
				pWVar7 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_V67PlayFabSelfTest.Wait(2.6,pWVar7);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar13 = 5;
				break;
			case 5:
				pWVar14 = this._f_5__2;
				this.__1__state = -1;
				if (pWVar14 == null) goto code_r0x02b530f8;
				if (pWVar14.polls == this._p_5__3 + 1) {
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
						method = extraout_x1_04;
					}
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
					}
					bVar3 = System_String.op_Equality(Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField,"resume");
					pWVar14 = this._f_5__2;
					if (pWVar14 == null) goto code_r0x02b530f8;
				}
				else {
					bVar3 = false;
				}
				uStack_34 = pWVar14.polls - this._p_5__3;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_34);
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo);
				}
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar12 = 0x0;
				pSVar10 = System_String.Format("A5 resume from pause: one poll (polls {0}, why '{1}')",pIVar11,  Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField);
				if (__this_01 == null) goto code_r0x02b530f8;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,bVar3,pSVar10,pMVar12);
				pWVar7 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_V67PlayFabSelfTest.Wait(6.2,pWVar7);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar13 = 6;
				break;
			case 6:
				this.__1__state = -1;
				if (this._f_5__2 == null) goto code_r0x02b530f8;
				iVar13 = this._f_5__2.polls;
				uVar2 = this._p_5__3;
				uStack_34 = iVar13 + ~uVar2;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_34);
				pSVar10 = System_String.Format("A6 still mid-match after the resume poll: no timer poll (polls {0})",pIVar11);
				if (__this_01 == null) goto code_r0x02b530f8;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,iVar13 == uVar2 + 1,pSVar10,in_x3);
				aSStack_38[0].hasValue = false;
				aSStack_38[0].value = false;
				System_Nullable<bool>.ctor(aSStack_38,true,Method_System_Nullable<bool>__ctor__);
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Arsenal_EconomyPoller.TestInLobby = aSStack_38[0];
				pWVar7 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				pSVar8 = Wardraft_Dev_V67PlayFabSelfTest.Wait(0.3,pWVar7);
				this.__2__current = pSVar8;
				func_0x026009b8(&this.__2__current,pSVar8);
				iVar13 = 7;
				break;
			case 7:
				this.__1__state = -1;
				if (this._f_5__2 == null) goto code_r0x02b530f8;
				if (this._f_5__2.polls == this._p_5__3 + 2) {
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
						method = extraout_x1_06;
					}
					if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Arsenal_EconomyPoller_TypeInfo,method);
					}
					bVar3 = System_String.op_Equality(Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField,"arrive");
				}
				else {
					bVar3 = false;
				}
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar12 = 0x0;
				pSVar10 = System_String.Concat("A7 back in the plane after the match: one arrival poll (why '", Wardraft_Arsenal_EconomyPoller. _LastWhy_k__BackingField,"')");
				if (__this_01 == null) goto code_r0x02b530f8;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,bVar3,pSVar10,pMVar12);
				pWVar15 = Wardraft_Arsenal_EconomyPoller_TypeInfo.static_fields;
				(pWVar15.TestInLobby).hasValue = false;
				(pWVar15.TestInLobby).value = false;
				bVar3 = Wardraft_Arsenal_EconomyPoller.get_InLobby();
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				}
				bVar4 = Wardraft_CargoPlane_Destinations.get_InPlane();
				if (bVar4) {
					bVar3 = bVar3 && bVar4;
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
					if (bVar4) goto code_r0x02b52f08;
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Loading_LoadingScreen.get_Active();
					bVar4 = (bool)(~bVar4 & 1);
				}
				else {
		code_r0x02b52f08:
					bVar4 = false;
				}
				if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = Wardraft_Arsenal_EconomyPoller.get_InLobby();
				uStack_34 = CONCAT31(uStack_34._1_3_,bVar5);
				pIVar11 = func_0x02600b74(bool_TypeInfo,&uStack_34);
				pSVar10 = System_String.Format("A8 the real lobby rule = in plane && no trip / jump && no loading (now {0})",pIVar11);
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_01,bVar4 == bVar3,pSVar10,pMVar12);
				goto LAB_02b530dc;
			}
			this.__1__state = iVar13;
			bVar3 = true;
		}
		else {
		LAB_02b530dc:
			bVar3 = false;
		}
		return bVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V67PlayFabSelfTest_<PartA>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class V67PlayFabSelfTest.<PartB>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1513
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V67PlayFabSelfTest <>4__this; // 0x20
	private V67PlayFabSelfTest.<>c__DisplayClass23_0 <>8__1; // 0x28
	private int <k>5__2; // 0x30
	private int <s0>5__3; // 0x34
	private int <r0>5__4; // 0x38
	private int <w0>5__5; // 0x3C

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
		bool bVar2;
		int iVar3;
		System_Func_bool__o *pSVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *arg2;
		System_Action_bool__o *pSVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		Wardraft_Backend_SaveSync_o *pWVar9;
		System_Collections_IEnumerator_o *pSVar10;
		Wardraft_Backend_CloudSave_o *pWVar11;
		System_String_o *b;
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
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *in_x3;
		MethodInfo *pMVar12;
		Wardraft_Backend_SaveSync_StaticFields *pWVar13;
		Wardraft_Dev_V67PlayFabSelfTest___c__DisplayClass23_0_o *pWVar14;
		Wardraft_Dev_V67PlayFabSelfTest_FakeSave_o *pWVar15;
		Wardraft_Dev_V67PlayFabSelfTest_o *__this_00;
		Wardraft_Dev_V67PlayFabSelfTest___c__DisplayClass23_0_o **ppWVar16;
		Wardraft_Dev_V67PlayFabSelfTest_FakeSave_o **ppWVar17;
		undefined1 auStack_44 [4];
		int iStack_38;
		int iStack_34;

		if ((uint)this.__1__state < 10) {
			__this_00 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				pWVar14 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_TypeInfo);
				System_Object.ctor(pWVar14);
				ppWVar16 = &this.__8__1;
				*ppWVar16 = pWVar14;
				func_0x026009b8(ppWVar16,pWVar14);
				if ((__this_00 == null) || (__this_00.r == null)) goto code_r0x02b54000;
				System_Text_StringBuilder.AppendLine(__this_00.r,"-- B save writes");
				if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Backend_SaveSync.ResetLocalSyncState();
				Wardraft_Backend_SaveSync.AccountKey = "";
				func_0x026009b8(Wardraft_Backend_SaveSync_TypeInfo.static_fields,"");
				pWVar14 = *ppWVar16;
				pWVar15 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_FakeSave_TypeInfo);
				System_Object.ctor(pWVar15);
				if (pWVar14 == null) goto code_r0x02b54000;
				ppWVar17 = &pWVar14.svc;
				*ppWVar17 = pWVar15;
				func_0x026009b8(ppWVar17,pWVar15);
				pWVar14 = *ppWVar16;
				if (pWVar14 == null) goto code_r0x02b54000;
				pWVar15 = pWVar14.svc;
				pWVar9 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
				Wardraft_Backend_SaveSync.ctor(pWVar9,pWVar15);
				pWVar14.sync = pWVar9;
				func_0x026009b8(&pWVar14.sync,pWVar9);
				pWVar14 = *ppWVar16;
				if (pWVar14 == null) goto code_r0x02b54000;
				pWVar14.done = false;
				pWVar9 = pWVar14.sync;
				pSVar6 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(pSVar6,pWVar14, (longlong) Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__0__, 0x0);
				if (pWVar9 == null) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.SyncNow(pWVar9,pSVar6);
				pWVar14 = *ppWVar16;
				if (pWVar14 == null) goto code_r0x02b54000;
				if (pWVar14.done == false) {
		code_r0x02b53898:
					bVar1 = false;
				}
				else {
					pWVar15 = pWVar14.svc;
					if (pWVar15 == null) goto code_r0x02b54000;
					if (pWVar15.loads != 1) goto code_r0x02b53898;
					if (pWVar15.saves == 1) {
						if (pWVar14.sync == null) goto code_r0x02b54000;
						bVar1 = Wardraft_Backend_SaveSync.get_Dirty(pWVar14.sync);
						pWVar14 = *ppWVar16;
						if (pWVar14 == null) goto code_r0x02b54000;
						bVar1 = !bVar1;
					}
					else {
						bVar1 = false;
					}
				}
				if (pWVar14.svc != null) {
					iStack_34 = pWVar14.svc.loads;
					pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_34);
					if ((*ppWVar16 != null) && (pWVar15 = (*ppWVar16).svc, pWVar15 != null)) {
						iStack_38 = pWVar15.saves;
						pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_38);
						pMVar12 = 0x0;
						pSVar8 = System_String.Format("B0 first sync = the one-time upload (loads {0}, saves {1})",pIVar7,pIVar5);
						if (__this_00 != null) {
							Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,bVar1,pSVar8,pMVar12);
							if (*ppWVar16 != null) {
								pWVar9 = (*ppWVar16).sync;
								pMVar12 = extraout_x1_11;
								if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar12 = extraout_x1_12;
								}
								pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickFor(pWVar9,2.5,pMVar12);
								this.__2__current = pSVar10;
								func_0x026009b8(&this.__2__current,pSVar10);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
				goto code_r0x02b54000;
			case 1:
				this.__1__state = -1;
				iVar3 = UnityEngine_PlayerPrefs.GetInt("wd_stat_kills",0);
				this._k_5__2 = iVar3;
				UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",iVar3 + 1);
				pWVar14 = this.__8__1;
				if (pWVar14 == null) goto code_r0x02b54000;
				pWVar9 = pWVar14.sync;
				pSVar4 = func_0x02600c80(System_Func<bool>_TypeInfo);
				pMVar12 = Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__1__;
				System_Func<bool>.ctor(pSVar4,pWVar14, (longlong) Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__1__, 0x0);
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickUntil(pWVar9,pSVar4,6.0,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 2;
				break;
			case 2:
				this.__1__state = -1;
				UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",this._k_5__2);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.TestForgetLastSync(pWVar9);
				if (this.__8__1 == null) goto code_r0x02b54000;
				pWVar9 = this.__8__1.sync;
				pMVar12 = extraout_x1_00;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_01;
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickFor(pWVar9,9.5,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 3;
				break;
			case 3:
				pWVar14 = this.__8__1;
				this.__1__state = -1;
				if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
				if (pWVar14.svc.saves == 1) {
					if (pWVar14.sync == null) goto code_r0x02b54000;
					bVar1 = Wardraft_Backend_SaveSync.get_Dirty(pWVar14.sync);
					pWVar14 = this.__8__1;
					if (bVar1) {
						if (pWVar14 == null) goto code_r0x02b54000;
						goto code_r0x02b535e8;
					}
					if ((pWVar14 == null) || (pWVar14.sync == null)) goto code_r0x02b54000;
					bVar1 = 0 < pWVar14.sync._SkippedIdentical_k__BackingField;
				}
				else {
		code_r0x02b535e8:
					bVar1 = false;
				}
				if (pWVar14.svc == null) {
		code_r0x02b54000:
					ThrowNullReferenceException();
				}
				iStack_34 = pWVar14.svc.saves + -1;
				pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_34);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				iStack_38 = pWVar9._SkippedIdentical_k__BackingField;
				pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_38);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				auStack_44[0] = Wardraft_Backend_SaveSync.get_Dirty(pWVar9);
				arg2 = func_0x02600b74(bool_TypeInfo,auStack_44);
				pSVar8 = System_String.Format("B1 a change changed back: no write (saves {0}, skipped {1}, dirty {2})",pIVar7,pIVar5,arg2);
				if (__this_00 == null) goto code_r0x02b54000;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,bVar1,pSVar8,arg2);
				pWVar14 = this.__8__1;
				if (pWVar14 == null) goto code_r0x02b54000;
				pWVar14.done = false;
				pWVar9 = pWVar14.sync;
				pSVar6 = func_0x02600c80(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(pSVar6,pWVar14, (longlong) Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__2__, 0x0);
				if (pWVar9 == null) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.SyncNow(pWVar9,pSVar6);
				if ((this.__8__1 == null) || (pWVar15 = this.__8__1.svc, pWVar15 == null)) goto code_r0x02b54000;
				this._s0_5__3 = pWVar15.saves;
				UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",this._k_5__2 + 2);
				if (this.__8__1 == null) goto code_r0x02b54000;
				pWVar9 = this.__8__1.sync;
				pMVar12 = extraout_x1_05;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_06;
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickFor(pWVar9,10.0,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 4;
				break;
			case 4:
				this.__1__state = -1;
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				bVar1 = Wardraft_Backend_SaveSync.get_Dirty(pWVar9);
				pWVar14 = this.__8__1;
				if (bVar1) {
					if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
					bVar1 = pWVar14.svc.saves == this._s0_5__3;
				}
				else {
					if (pWVar14 == null) goto code_r0x02b54000;
					bVar1 = false;
				}
				if (pWVar14.svc == null) goto code_r0x02b54000;
				iStack_34 = pWVar14.svc.saves - this._s0_5__3;
				pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_34);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				bVar2 = Wardraft_Backend_SaveSync.get_Dirty(pWVar9);
				iStack_38 = CONCAT31(iStack_38._1_3_,bVar2);
				pIVar5 = func_0x02600b74(bool_TypeInfo,&iStack_38);
				pMVar12 = 0x0;
				pSVar8 = System_String.Format("B2 a change 10 s after a sync (past the 6 s debounce): no write yet, 60 s limit (saves {0}, dirty {1})",pIVar7,pIVar5);
				if (__this_00 == null) goto code_r0x02b54000;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,bVar1,pSVar8,pMVar12);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.Flush(pWVar9);
				pWVar14 = this.__8__1;
				if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
				if (pWVar14.svc.saves == this._s0_5__3 + 1) {
					if (pWVar14.sync == null) goto code_r0x02b54000;
					bVar1 = Wardraft_Backend_SaveSync.get_Dirty(pWVar14.sync);
					if (bVar1) goto code_r0x02b53998;
					if ((this.__8__1 == null) || (pWVar15 = this.__8__1.svc, pWVar15 == null)) goto code_r0x02b54000;
					pSVar8 = pWVar15.Stored;
					if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_Backend_CloudSave.FromJson(pSVar8);
					if (pWVar11 == null) {
						bVar1 = false;
					}
					else {
						if ((this.__8__1 == null) || (pWVar15 = this.__8__1.svc, pWVar15 == null)) goto code_r0x02b54000;
						pSVar8 = pWVar15.Stored;
						if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar11 = Wardraft_Backend_CloudSave.FromJson(pSVar8);
						if (pWVar11 == null) goto code_r0x02b54000;
						pSVar8 = Wardraft_Backend_CloudSave.ContentJson(pWVar11);
						pWVar11 = Wardraft_Backend_CloudSave.Capture();
						if (pWVar11 == null) goto code_r0x02b54000;
						b = Wardraft_Backend_CloudSave.ContentJson(pWVar11);
						bVar1 = System_String.op_Equality(pSVar8,b);
					}
				}
				else {
		code_r0x02b53998:
					bVar1 = false;
				}
				if ((this.__8__1 == null) || (pWVar15 = this.__8__1.svc, pWVar15 == null)) goto code_r0x02b54000;
				iStack_34 = pWVar15.saves - this._s0_5__3;
				pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_34);
				pSVar8 = System_String.Format("B3 pause / focus loss flush: written at once, cloud = local (saves {0})",pIVar7);
				if (__this_00 == null) goto code_r0x02b54000;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,bVar1,pSVar8,pMVar12);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.Flush(pWVar9);
				if ((this.__8__1 == null) || (pWVar15 = this.__8__1.svc, pWVar15 == null)) goto code_r0x02b54000;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,pWVar15.saves == this._s0_5__3 + 1,"B4 a flush with nothing new: no write",pMVar12);
				UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",this._k_5__2 + 5);
				pWVar14 = this.__8__1;
				if (pWVar14 == null) goto code_r0x02b54000;
				pWVar9 = pWVar14.sync;
				pSVar4 = func_0x02600c80(System_Func<bool>_TypeInfo);
				pMVar12 = Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__3__;
				System_Func<bool>.ctor(pSVar4,pWVar14, (longlong) Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__3__, 0x0);
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickUntil(pWVar9,pSVar4,6.0,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 5;
				break;
			case 5:
				this.__1__state = -1;
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.TestForgetLastSync(pWVar9);
				pMVar12 = extraout_x1_02;
				if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_03;
				}
				pWVar13 = Wardraft_Backend_SaveSync_TypeInfo.static_fields;
				pWVar13.TestDeferred = true;
				pWVar14 = this.__8__1;
				this._r0_5__4 = pWVar13.BaseReads;
				if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
				this._w0_5__5 = pWVar14.svc.saves;
				pWVar9 = pWVar14.sync;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_04;
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickFor(pWVar9,9.0,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 6;
				break;
			case 6:
				this.__1__state = -1;
				if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Backend_SaveSync_TypeInfo,method);
				}
				pWVar13 = Wardraft_Backend_SaveSync_TypeInfo.static_fields;
				iVar3 = this._r0_5__4;
				bVar1 = false;
				pWVar13.TestDeferred = false;
				iVar3 = pWVar13.BaseReads - iVar3;
				if (iVar3 < 2) {
					pWVar14 = this.__8__1;
					if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
					if (pWVar14.svc.saves == this._w0_5__5) {
						if (pWVar14.sync == null) goto code_r0x02b54000;
						bVar1 = Wardraft_Backend_SaveSync.get_Dirty(pWVar14.sync);
					}
					else {
						bVar1 = false;
					}
				}
				iStack_34 = iVar3;
				pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_34);
				pSVar8 = System_String.Format("B5 (v72) deferred dirty save over ~9 s of frames: base read {0} times (<= 1; v71 = every frame), no write, still dirty",pIVar7);
				if (__this_00 == null) goto code_r0x02b54000;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,bVar1,pSVar8,in_x3);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.Flush(pWVar9);
				UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",this._k_5__2 + 3);
				if (this.__8__1 == null) goto code_r0x02b54000;
				pWVar9 = this.__8__1.sync;
				pMVar12 = extraout_x1_07;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_08;
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickFor(pWVar9,2.5,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 7;
				break;
			case 7:
				pWVar14 = this.__8__1;
				this.__1__state = -1;
				if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
				pWVar14.s1 = pWVar14.svc.saves;
				if (pWVar14.sync == null) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.RequestFlush(pWVar14.sync);
				pWVar14 = this.__8__1;
				if (pWVar14 == null) goto code_r0x02b54000;
				pWVar9 = pWVar14.sync;
				pSVar4 = func_0x02600c80(System_Func<bool>_TypeInfo);
				pMVar12 = Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__4__;
				System_Func<bool>.ctor(pSVar4,pWVar14, (longlong) Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass23_0_<PartB>b__4__, 0x0);
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickUntil(pWVar9,pSVar4,3.0,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 8;
				break;
			case 8:
				pWVar14 = this.__8__1;
				this.__1__state = -1;
				if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
				if (pWVar14.svc.saves == pWVar14.s1 + 1) {
					if (pWVar14.sync == null) goto code_r0x02b54000;
					bVar1 = Wardraft_Backend_SaveSync.get_Dirty(pWVar14.sync);
					pWVar14 = this.__8__1;
					if (bVar1) {
						if (pWVar14 == null) goto code_r0x02b54000;
						goto code_r0x02b5384c;
					}
					if ((pWVar14 == null) || (pWVar14.sync == null)) goto code_r0x02b54000;
					bVar1 = pWVar14.sync.flushPending == false;
				}
				else {
		code_r0x02b5384c:
					bVar1 = false;
				}
				if (pWVar14.svc == null) goto code_r0x02b54000;
				iStack_34 = pWVar14.svc.saves - pWVar14.s1;
				pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_34);
				pSVar8 = System_String.Format("B5 match end / jump flush: written at once past the 60 s limit (saves {0})",pIVar7);
				if (__this_00 == null) goto code_r0x02b54000;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,bVar1,pSVar8,in_x3);
				if ((this.__8__1 == null) || (pWVar9 = this.__8__1.sync, pWVar9 == null)) goto code_r0x02b54000;
				Wardraft_Backend_SaveSync.RequestFlush(pWVar9);
				if (this.__8__1 == null) goto code_r0x02b54000;
				pWVar9 = this.__8__1.sync;
				pMVar12 = extraout_x1_09;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar12 = extraout_x1_10;
				}
				pSVar10 = Wardraft_Dev_V67PlayFabSelfTest.TickFor(pWVar9,3.0,pMVar12);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar3 = 9;
				break;
			case 9:
				pWVar14 = this.__8__1;
				this.__1__state = -1;
				if ((pWVar14 == null) || (pWVar14.svc == null)) goto code_r0x02b54000;
				if (pWVar14.svc.saves == pWVar14.s1 + 1) {
					if (pWVar14.sync == null) goto code_r0x02b54000;
					bVar1 = pWVar14.sync.flushPending == false;
				}
				else {
					bVar1 = false;
				}
				if (__this_00 == null) goto code_r0x02b54000;
				Wardraft_Dev_V67PlayFabSelfTest.Check(__this_00,bVar1,"B6 a requested flush with nothing new: no write",in_x3);
				UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",this._k_5__2);
				goto LAB_02b53b14;
			}
			this.__1__state = iVar3;
			bVar1 = true;
		}
		else {
		LAB_02b53b14:
			bVar1 = false;
		}
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V67PlayFabSelfTest_<PartB>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class V67PlayFabSelfTest.<PartC>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1514
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V67PlayFabSelfTest <>4__this; // 0x20
	private V67PlayFabSelfTest.<>c__DisplayClass26_0 <>8__1; // 0x28
	private float <until>5__2; // 0x30
	private int <before>5__3; // 0x34
	private int <loginReads>5__4; // 0x38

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
		bool ok;
		Wardraft_Dev_V67PlayFabSelfTest___c__DisplayClass26_0_o *pWVar2;
		Wardraft_Backend_PlayFabAccount_o *__this_00;
		System_String_o *pSVar3;
		System_Action_T1__T2__T3__o *__this_01;
		System_String_array *values;
		Wardraft_Backend_BackendBoot_c *pWVar4;
		System_Action_string__o *report;
		System_Collections_IEnumerator_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x3;
		Wardraft_Backend_BackendBoot_StaticFields *pWVar6;
		System_Text_StringBuilder_o *__this_02;
		Wardraft_Dev_V67PlayFabSelfTest_o *__this_03;
		Wardraft_Dev_V67PlayFabSelfTest___c__DisplayClass26_0_o **ppWVar7;
		float fVar8;
		Wardraft_Backend_LoginOutcome_c *pWStack_58;
		undefined8 uStack_50;
		int iStack_48;
		undefined4 uStack_34;

		uStack_34 = 0;
		iVar1 = this.__1__state;
		__this_03 = this.__4__this;
		if (iVar1 != 2) {
			if (iVar1 == 1) {
				this.__1__state = -1;
			}
			else {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				pWVar2 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass26_0_TypeInfo);
				System_Object.ctor(pWVar2);
				ppWVar7 = &this.__8__1;
				*ppWVar7 = pWVar2;
				func_0x026009b8(ppWVar7,pWVar2);
				if ((__this_03 == null) || (__this_03.r == null)) goto LAB_02b546a4;
				System_Text_StringBuilder.AppendLine(__this_03.r,"-- C one GetTitleData at login");
				__this_00 =  func_0x02600c80(Wardraft_Backend_PlayFabAccount_TypeInfo);
				Wardraft_Backend_PlayFabAccount.ctor(__this_00);
				pWVar2 = *ppWVar7;
				if (pWVar2 == null) goto LAB_02b546a4;
				pWVar2.done = false;
				pWVar2.outc = 3;
				pSVar3 = UnityEngine_SystemInfo.get_deviceUniqueIdentifier();
				if (pSVar3 == null) goto LAB_02b546a4;
				uStack_34 = (*(pSVar3.klass.vtable)._2_GetHashCode.methodPtr) (pSVar3,(pSVar3.klass.vtable)._2_GetHashCode.method);
				pSVar3 = System_Int32.ToString((int)&uStack_34,"x");
				pSVar3 = System_String.Concat("wd_bst_",pSVar3);
				pWVar2 = *ppWVar7;
				__this_01 =  func_0x02600c80(System_Action<LoginOutcome,_string,_string>_TypeInfo);
				System_Action<Int32Enum,_object,_object>.ctor(__this_01,pWVar2, (longlong) Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass26_0_<PartC>b__0__, 0x0);
				if (__this_00 == null) goto LAB_02b546a4;
				Wardraft_Backend_PlayFabAccount.Login(__this_00,pSVar3,__this_01);
				fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__2 = fVar8 + 20.0;
			}
			pWVar2 = this.__8__1;
			if (pWVar2 != null) {
				if (pWVar2.done == false) {
					fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
					if (fVar8 < this._until_5__2) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						this.__1__state = 1;
						return true;
					}
					pWVar2 = this.__8__1;
					if (pWVar2 == null) goto LAB_02b546a4;
				}
				if (pWVar2.outc == 0) {
					pWVar2.rep = 0x0;
					func_0x026009b8(&pWVar2.rep,0);
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Backend_BackendBoot_TypeInfo;
					this._before_5__3 = Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField;
					if ((pWVar4._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Backend_BackendBoot_TypeInfo;
					}
					pWVar2 = this.__8__1;
					this._loginReads_5__4 = pWVar4.static_fields._LoginTitleReads_k__BackingField;
					report = func_0x02600c80(System_Action<string>_TypeInfo);
					System_Action<object>.ctor(report,pWVar2, (longlong) Method_Wardraft_Dev_V67PlayFabSelfTest_<>c__DisplayClass26_0_<PartC>b__1__, 0x0);
					pSVar5 = Wardraft_Backend_BackendBoot.TestLoginTitleReads(report);
					this.__2__current = pSVar5;
					func_0x026009b8(&this.__2__current,pSVar5);
					this.__1__state = 2;
					return true;
				}
				if (__this_03 != null) {
					__this_02 = __this_03.r;
					pWStack_58 = Wardraft_Backend_LoginOutcome_TypeInfo;
					uStack_50 = 0xffffffffffffffff;
					iStack_48 = pWVar2.outc;
					pSVar3 = System_Enum.ToString(&pWStack_58);
					pSVar3 = System_String.Concat("  SKIP  PlayFab login not reachable (",pSVar3,"): title-data count not measured");
					if (__this_02 != null) {
						System_Text_StringBuilder.AppendLine(__this_02,pSVar3);
						return false;
					}
				}
			}
			goto LAB_02b546a4;
		}
		this.__1__state = -1;
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_Backend_BackendBoot._TitleDataCalls_k__BackingField - this._before_5__3 == 1) {
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_BackendBoot_TypeInfo,method);
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
			if (pWVar6._LoginTitleReads_k__BackingField - this._loginReads_5__4 != 1) goto LAB_02b543f0;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Backend_BackendBoot_TypeInfo.static_fields;
			}
			if (pWVar6.LoginTitleKeys == null) goto LAB_02b546a4;
			ok = (int)pWVar6.LoginTitleKeys.Length == 4;
		}
		else {
		LAB_02b543f0:
			ok = false;
		}
		values = func_0x02600adc(string___TypeInfo,5);
		if (values == null) {
		LAB_02b546a4:
			ThrowNullReferenceException();
		}
		if ((int)values.Length != 0) {
			values[0] = "C1 login read path (read + min version + auth switches / OG): ";
			func_0x026009b8();
			if (this.__8__1 == null) goto LAB_02b546a4;
			if (1 < (uint)values.Length) {
				values[1] = this.__8__1.rep;
				func_0x026009b8(values.m_Items + 1);
				if (2 < (uint)values.Length) {
					values[2] = " (keys ";
					func_0x026009b8();
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = System_String.Join(",", Wardraft_Backend_BackendBoot. LoginTitleKeys);
					if (3 < (uint)values.Length) {
						values[3] = pSVar3;
						func_0x026009b8(values.m_Items + 3,pSVar3);
						if (4 < (uint)values.Length) {
							values[4] = ")";
							func_0x026009b8();
							pSVar3 = System_String.Concat(values);
							if (__this_03 != null) {
								Wardraft_Dev_V67PlayFabSelfTest.Check(__this_03,ok,pSVar3,in_x3);
								return false;
							}
							goto LAB_02b546a4;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V67PlayFabSelfTest_<PartC>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class V67PlayFabSelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1515
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public V67PlayFabSelfTest <>4__this; // 0x20
	private Dictionary<string, string> <saved>5__2; // 0x28
	private bool <hadKills>5__3; // 0x30
	private int <kills0>5__4; // 0x34
	private List<string> <savedSkus>5__5; // 0x38
	private string <savedAccount>5__6; // 0x40
	private bool <savedPollEnabled>5__7; // 0x48
	private bool <fusionAuth>5__8; // 0x49
	private bool <voiceAuth>5__9; // 0x4A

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
		Wardraft_Arsenal_EconomyPoller_c *pWVar2;
		Il2CppObject *key;
		Il2CppObject *__this_00;
		bool bVar3;
		int iVar4;
		System_Text_StringBuilder_o *__this_01;
		System_Collections_IEnumerator_o *pSVar5;
		System_Collections_Generic_Dictionary_string__string__o *pSVar6;
		System_Collections_Generic_Dictionary_string__string__o **ppSVar7;
		System_String_o *pSVar8;
		System_Collections_Generic_IEnumerable_string__o *collection;
		System_Collections_Generic_List_string__o *__this_02;
		System_String_array *pSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_04;
		Wardraft_Backend_PhotonTickets_StaticFields *pWVar11;
		Wardraft_Arsenal_EconomyPoller_StaticFields *pWVar12;
		ulong uVar13;
		System_String_o **ppSVar14;
		System_String_o *pSVar15;
		Wardraft_Dev_V67PlayFabSelfTest_o *__this_03;
		ulong uVar16;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_b8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_90;
		int iStack_64;

		iStack_64 = 0;
		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_V67PlayFabSelfTest._Running_k__BackingField = true;
			if (__this_03 != null) {
				__this_03.fails = 0;
				__this_01 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_01,"=== v67 PlayFab call cuts self-test ===\n");
				__this_03.r = __this_01;
				func_0x026009b8(&__this_03.r,__this_01);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Arsenal_Economy.get_Active();
			if (bVar3) {
				if ((__this_03 != null) && (__this_03.r != null)) {
					System_Text_StringBuilder.AppendLine(__this_03.r,"  SKIP  a real server economy is running here: not touched");
					pMVar10 = extraout_x1_00;
		code_r0x02b550e8:
					Wardraft_Dev_V67PlayFabSelfTest.Finish(__this_03,pMVar10);
					return false;
				}
			}
			else {
				pSVar6 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
				System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar6,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
				ppSVar7 = &this._saved_5__2;
				*ppSVar7 = pSVar6;
				func_0x026009b8(ppSVar7,pSVar6);
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = Wardraft_Dev_V67PlayFabSelfTest.EconKeys;
				if (pSVar9 != null) {
					if (0 < (int)pSVar9.Length) {
						uVar16 = 0;
						uVar13 = pSVar9.Length & 0xffffffff;
						do {
							if (uVar13 <= uVar16) goto code_r0x02b5511c;
							pSVar15 = pSVar9[uVar16];
							pSVar6 = *ppSVar7;
							bVar3 = UnityEngine_PlayerPrefs.HasKey(pSVar15);
							if (bVar3) {
								bVar3 = System_String.op_Equality(pSVar15,"wd_econ_server");
								if (((bVar3) || (bVar3 = System_String.op_Equality(pSVar15,"wd_arsenal_credits"), bVar3)) || (bVar3 = System_String.op_Equality(pSVar15,"wd_arsenal_init"), bVar3)) {
									iStack_64 = UnityEngine_PlayerPrefs.GetInt(pSVar15);
									pSVar8 = System_Int32.ToString((int)&iStack_64);
									ppSVar14 = &"i:";
								}
								else {
									pSVar8 = UnityEngine_PlayerPrefs.GetString(pSVar15);
									ppSVar14 = &"s:";
								}
								pSVar8 = System_String.Concat(*ppSVar14,pSVar8);
							}
							else {
								pSVar8 = 0x0;
							}
							if (pSVar6 == null) goto code_r0x02b55118;
							System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar6, pSVar15,pSVar8,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
							uVar1 = (uint)pSVar9.Length;
							uVar13 = (ulong)uVar1;
							uVar16 = uVar16 + 1;
						} while ((long)uVar16 < (long)(int)uVar1);
					}
					if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Dev_V67PlayFabSelfTest.SyncKeys;
					if (pSVar9 != null) {
						if (0 < (int)pSVar9.Length) {
							uVar16 = 0;
							uVar13 = pSVar9.Length & 0xffffffff;
							do {
								if (uVar13 <= uVar16) {
		code_r0x02b5511c:
									ThrowIndexOutOfRangeException();
								}
								pSVar15 = pSVar9[uVar16];
								pSVar6 = *ppSVar7;
								bVar3 = UnityEngine_PlayerPrefs.HasKey(pSVar15);
								if (bVar3) {
									bVar3 = System_String.op_Equality(pSVar15,"wd_save_dirty");
									if ((bVar3) || (bVar3 = System_String.op_Equality(pSVar15,"wd_save_migrated"), bVar3)) {
										iStack_64 = UnityEngine_PlayerPrefs.GetInt(pSVar15);
										pSVar8 = System_Int32.ToString((int)&iStack_64);
										ppSVar14 = &"i:";
									}
									else {
										pSVar8 = UnityEngine_PlayerPrefs.GetString(pSVar15);
										ppSVar14 = &"s:";
									}
									pSVar8 = System_String.Concat(*ppSVar14,pSVar8);
								}
								else {
									pSVar8 = 0x0;
								}
								if (pSVar6 == null) goto code_r0x02b55118;
								System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar6, pSVar15,pSVar8,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
								uVar1 = (uint)pSVar9.Length;
								uVar13 = (ulong)uVar1;
								uVar16 = uVar16 + 1;
							} while ((long)uVar16 < (long)(int)uVar1);
						}
						bVar3 = UnityEngine_PlayerPrefs.HasKey("wd_stat_kills");
						this._hadKills_5__3 = bVar3;
						iVar4 = UnityEngine_PlayerPrefs.GetInt("wd_stat_kills",0);
						this._kills0_5__4 = iVar4;
						collection = Wardraft_Arsenal_Entitlements.get_ServerSkus();
						__this_02 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
						System_Collections_Generic_List<object>.ctor(__this_02, collection, Method_System_Collections_Generic_List<string>__ctor__);
						this._savedSkus_5__5 = __this_02;
						func_0x026009b8(&this._savedSkus_5__5,__this_02);
						if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this._savedAccount_5__6 = Wardraft_Backend_SaveSync.AccountKey;
						func_0x026009b8();
						pMVar10 = extraout_x1_01;
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar10 = extraout_x1_02;
						}
						this._savedPollEnabled_5__7 = Wardraft_Arsenal_Economy.PollEnabled;
						if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar10 = extraout_x1_03;
						}
						pWVar11 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
						this._fusionAuth_5__8 = pWVar11.FusionAuthOn;
						this._voiceAuth_5__9 = pWVar11.VoiceAuthOn;
						if (__this_03 != null) {
							pSVar5 = Wardraft_Dev_V67PlayFabSelfTest.PartA(__this_03,pMVar10);
							this.__2__current = pSVar5;
							func_0x026009b8(&this.__2__current,pSVar5);
							this.__1__state = 2;
							return true;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_Economy.Stop();
			Wardraft_Arsenal_Economy.TestResetPoll();
			Wardraft_Arsenal_Economy.PollEnabled = this._savedPollEnabled_5__7;
			if ((Wardraft_Arsenal_EconomyPoller_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Arsenal_EconomyPoller_TypeInfo;
			pWVar12 = Wardraft_Arsenal_EconomyPoller_TypeInfo.static_fields;
			(pWVar12.TestInLobby).hasValue = false;
			(pWVar12.TestInLobby).value = false;
			pWVar2.static_fields.TestInterval = -1.0;
			Wardraft_Arsenal_EconomyPoller.TestReset();
			if (__this_03 != null) {
				pSVar5 = Wardraft_Dev_V67PlayFabSelfTest.PartB(__this_03,method_00);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar4 = 3;
		code_r0x02b54ad0:
				this.__1__state = iVar4;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_03 != null) {
				pSVar5 = Wardraft_Dev_V67PlayFabSelfTest.PartC(__this_03,method);
				this.__2__current = pSVar5;
				func_0x026009b8(&this.__2__current,pSVar5);
				iVar4 = 4;
				goto code_r0x02b54ad0;
			}
			break;
		case 4:
			this.__1__state = -1;
			bVar3 = this._fusionAuth_5__8;
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
			pWVar11.FusionAuthOn = bVar3;
			pWVar11.VoiceAuthOn = this._voiceAuth_5__9;
			pSVar15 = this._savedAccount_5__6;
			if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_SaveSync.AccountKey = pSVar15;
			func_0x026009b8(Wardraft_Backend_SaveSync_TypeInfo.static_fields,pSVar15);
			if (this._hadKills_5__3 == false) {
				UnityEngine_PlayerPrefs.DeleteKey("wd_stat_kills");
			}
			else {
				UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",this._kills0_5__4);
			}
			if (this._saved_5__2 != null) {
				System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_b8, this._saved_5__2,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
				SStack_90._version = SStack_b8._version;
				SStack_90._index = SStack_b8._index;
				SStack_90._dictionary = SStack_b8._dictionary;
				SStack_90._current.value = SStack_b8._current.value;
				SStack_90._current.key = SStack_b8._current.key;
				SStack_90._getEnumeratorRetType = SStack_b8._getEnumeratorRetType;
				SStack_90._36_4_ = SStack_b8._36_4_;
				while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), __this_00 = SStack_90._current.value, key = SStack_90._current.key, bVar3) {
					if (SStack_90._current.value == null) {
						UnityEngine_PlayerPrefs.DeleteKey(SStack_90._current.key);
					}
					else {
						bVar3 = System_String.StartsWith(SStack_90._current.value,"i:");
						if (bVar3) {
							pSVar15 = System_String.Substring(__this_00,2);
							iVar4 = System_Int32.Parse(pSVar15);
							UnityEngine_PlayerPrefs.SetInt(key,iVar4);
						}
						else {
							pSVar15 = System_String.Substring(__this_00,2);
							UnityEngine_PlayerPrefs.SetString(key,pSVar15);
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
				UnityEngine_PlayerPrefs.Save();
				Wardraft_Arsenal_Entitlements.ClearServerSkus();
				if (this._savedSkus_5__5 != null) {
					pSVar9 =  System_Collections_Generic_List<object>.ToArray(this._savedSkus_5__5,  Method_System_Collections_Generic_List<string>_ToArray__);
					Wardraft_Arsenal_Entitlements.SetServerSkus(pSVar9);
					if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Arsenal_ArsenalStore.ReloadForTests();
					pMVar10 = extraout_x1_04;
					if (__this_03 != null) goto code_r0x02b550e8;
				}
			}
		}
		code_r0x02b55118:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V67PlayFabSelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class V67PlayFabSelfTest.<TickFor>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1516
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float sec; // 0x20
	public SaveSync s; // 0x28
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
		float fVar1;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__2 = fVar1 + this.sec;
		}
		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this._u_5__2 <= fVar1) {
			return false;
		}
		Wardraft_Backend_SaveSync.Tick(this.s,true);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V67PlayFabSelfTest_<TickFor>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class V67PlayFabSelfTest.<TickUntil>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1517
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float sec; // 0x20
	public SaveSync s; // 0x28
	public Func<bool> cond; // 0x30
	private float <u>5__2; // 0x38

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
		ulong uVar1;
		System_Func_bool__o *pSVar2;
		float fVar3;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__2 = fVar3 + this.sec;
		}
		fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this._u_5__2 <= fVar3) {
			return false;
		}
		pSVar2 = this.cond;
		if (pSVar2 != null) {
			uVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			if ((uVar1 & 1) != 0) {
				return false;
			}
			if (this.s != null) {
				Wardraft_Backend_SaveSync.Tick(this.s,true);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V67PlayFabSelfTest_<TickUntil>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class V67PlayFabSelfTest.<Wait>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1518
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float s; // 0x20
	private float <u>5__2; // 0x24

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
		float fVar1;

		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__2 = fVar1 + this.s;
		}
		fVar1 = UnityEngine_Time.get_realtimeSinceStartup();
		if (this._u_5__2 <= fVar1) {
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_V67PlayFabSelfTest_<Wait>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class V67PlayFabSelfTest : MonoBehaviour // TypeDefIndex: 1519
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
	private static readonly string[] EconKeys; // 0x10
	private static readonly string[] SyncKeys; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V67PlayFabSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_V67PlayFabSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V67PlayFabSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V67PlayFabSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V67PlayFabSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V67PlayFabSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V67PlayFabSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_V67PlayFabSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_V67PlayFabSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_V67PlayFabSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_V67PlayFabSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_V67PlayFabSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(V67PlayFabSelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(V67PlayFabSelfTest.<Wait>d__21))]
	private static IEnumerator Wait(float s)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<Wait>d__21_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(float *)&this[1].monitor = s;
		return this;
	}

	[IteratorStateMachine(typeof(V67PlayFabSelfTest.<PartA>d__22))]
	private IEnumerator PartA()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<PartA>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(V67PlayFabSelfTest.<PartB>d__23))]
	private IEnumerator PartB()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<PartB>d__23_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(V67PlayFabSelfTest.<TickFor>d__24))]
	private static IEnumerator TickFor(SaveSync s, float sec)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<TickFor>d__24_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Backend_SaveSync_o **)&this[1].field_0x10 = s;
		func_0x026009b8(&this[1].field_0x10,s);
		*(float *)&this[1].monitor = sec;
		return this;
	}

	[IteratorStateMachine(typeof(V67PlayFabSelfTest.<TickUntil>d__25))]
	private static IEnumerator TickUntil(SaveSync s, Func<bool> cond, float sec)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<TickUntil>d__25_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Backend_SaveSync_o **)&this[1].field_0x10 = s;
		func_0x026009b8(&this[1].field_0x10,s);
		this[2].klass = cond;
		func_0x026009b8(this + 2,cond);
		*(float *)&this[1].monitor = sec;
		return this;
	}

	[IteratorStateMachine(typeof(V67PlayFabSelfTest.<PartC>d__26))]
	private IEnumerator PartC()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_V67PlayFabSelfTest_<PartC>d__26_TypeInfo,method);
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
		Wardraft_Dev_V67PlayFabSelfTest_c *pWVar4;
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
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_V67PlayFabSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_V67PlayFabSelfTest._LastReport_k__BackingField = pSVar3;
				func_0x026009b8(Wardraft_Dev_V67PlayFabSelfTest_TypeInfo.static_fields,pSVar3);
				iVar1 = *piVar9;
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
				Wardraft_Dev_V67PlayFabSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo;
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
				pSVar3 = System_IO_Path.Combine(pSVar3,"Logs/v67_playfab_selftest.txt");
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText(pSVar3,Wardraft_Dev_V67PlayFabSelfTest. _LastReport_k__BackingField);
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_V67PlayFabSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Dev_V67PlayFabSelfTest._LastReport_k__BackingField;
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
		Wardraft_Dev_V67PlayFabSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_V67PlayFabSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_V67PlayFabSelfTest_TypeInfo.static_fields;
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

