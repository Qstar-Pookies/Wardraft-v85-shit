// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.FakeMeta.<>c__DisplayClass5_0 // TypeDefIndex: 1425
{
	// Fields
	public Action<bool, bool, string> done; // 0x10
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public ValueTuple<bool, bool, string, float> a; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Answer>b__0()
	{
		System_Action_bool__bool__string__o *pSVar1;

		pSVar1 = this.done;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl) (pSVar1.method_code,(this.a).Item1,(this.a).Item2,(this.a).Item3, pSVar1.method);
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.FakeMeta.<Later>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1426
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float s; // 0x20
	public Action a; // 0x28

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
		System_Action_o *pSVar1;
		float time;
		undefined1 auVar2 [16];

		auVar2._8_8_ = method;
		auVar2._0_8_ = this;
		if (this.__1__state == 1) {
			pSVar1 = this.a;
			this.__1__state = -1;
			if (pSVar1 == null) {
				ThrowNullReferenceException(auVar2._0_8_,auVar2._8_8_);
			}
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			time = this.s;
			__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(__this_00,time);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SecuritySelfTest_FakeMeta_<Later>d__6_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
private sealed class SecuritySelfTest.FakeMeta : IEntitlementSource // TypeDefIndex: 1427
{
	// Fields
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public Func<int, ValueTuple<bool, bool, string, float>> answer; // 0x10
	public int calls; // 0x18
	public MonoBehaviour host; // 0x20

	// Methods

	public void Check(Action<bool, bool, string> done)
	{
		int iVar1;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *method_00;
		System_Func_int__ValueTuple_bool__bool__string__float___o *pSVar2;
		UnityEngine_MonoBehaviour_o *__this_02;
		float s;
		void *pvStack_48;
		Il2CppClass *pIStack_40;
		void *pvStack_38;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_<>c__DisplayClass5_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = done;
			func_0x026009b8(__this_00 + 1,done);
			iVar1 = this.calls;
			pSVar2 = this.answer;
			this.calls = iVar1 + 1;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(&pvStack_48,pSVar2.method_code,iVar1,pSVar2.method);
				__this_00[2].monitor = pvStack_38;
				__this_00[2].klass = pIStack_40;
				__this_00[1].monitor = pvStack_48;
				func_0x026009b8(__this_00 + 2,0);
				s = *(float *)&__this_00[2].monitor;
				if (0.0 <= s) {
					__this_02 = this.host;
					__this_01 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_SecuritySelfTest_FakeMeta_<>c__DisplayClass5_0_<Answer>b__0__);
					routine = Wardraft_Dev_SecuritySelfTest_FakeMeta.Later(s,__this_01,method_00);
					if (__this_02 == null) goto LAB_02af7584;
					UnityEngine_MonoBehaviour.StartCoroutine(__this_02,routine);
				}
				return;
			}
		}
		LAB_02af7584:
		ThrowNullReferenceException();
	}

	public void Recheck(Action<bool, bool, string> done)
	{
		int iVar1;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *method_00;
		System_Func_int__ValueTuple_bool__bool__string__float___o *pSVar2;
		UnityEngine_MonoBehaviour_o *__this_02;
		float s;
		void *pvStack_48;
		Il2CppClass *pIStack_40;
		void *pvStack_38;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_<>c__DisplayClass5_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = done;
			func_0x026009b8(__this_00 + 1,done);
			iVar1 = this.calls;
			pSVar2 = this.answer;
			this.calls = iVar1 + 1;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(&pvStack_48,pSVar2.method_code,iVar1,pSVar2.method);
				__this_00[2].monitor = pvStack_38;
				__this_00[2].klass = pIStack_40;
				__this_00[1].monitor = pvStack_48;
				func_0x026009b8(__this_00 + 2,0);
				s = *(float *)&__this_00[2].monitor;
				if (0.0 <= s) {
					__this_02 = this.host;
					__this_01 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_SecuritySelfTest_FakeMeta_<>c__DisplayClass5_0_<Answer>b__0__);
					routine = Wardraft_Dev_SecuritySelfTest_FakeMeta.Later(s,__this_01,method_00);
					if (__this_02 == null) goto LAB_02af7584;
					UnityEngine_MonoBehaviour.StartCoroutine(__this_02,routine);
				}
				return;
			}
		}
		LAB_02af7584:
		ThrowNullReferenceException();
	}

	private void Answer(Action<bool, bool, string> done)
	{
		int iVar1;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *method_00;
		System_Func_int__ValueTuple_bool__bool__string__float___o *pSVar2;
		UnityEngine_MonoBehaviour_o *__this_02;
		float s;
		void *pvStack_48;
		Il2CppClass *pIStack_40;
		void *pvStack_38;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_<>c__DisplayClass5_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = done;
			func_0x026009b8(__this_00 + 1,done);
			iVar1 = this.calls;
			pSVar2 = this.answer;
			this.calls = iVar1 + 1;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(&pvStack_48,pSVar2.method_code,iVar1,pSVar2.method);
				__this_00[2].monitor = pvStack_38;
				__this_00[2].klass = pIStack_40;
				__this_00[1].monitor = pvStack_48;
				func_0x026009b8(__this_00 + 2,0);
				s = *(float *)&__this_00[2].monitor;
				if (0.0 <= s) {
					__this_02 = this.host;
					__this_01 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_SecuritySelfTest_FakeMeta_<>c__DisplayClass5_0_<Answer>b__0__);
					routine = Wardraft_Dev_SecuritySelfTest_FakeMeta.Later(s,__this_01,method_00);
					if (__this_02 == null) goto LAB_02af7584;
					UnityEngine_MonoBehaviour.StartCoroutine(__this_02,routine);
				}
				return;
			}
		}
		LAB_02af7584:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SecuritySelfTest.FakeMeta.<Later>d__6))]
	private static IEnumerator Later(float s, Action a)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_<Later>d__6_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(float *)&this[1].monitor = s;
		*(System_Action_o **)&this[1].field_0x10 = a;
		func_0x026009b8(&this[1].field_0x10,a);
		return this;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class SecuritySelfTest.FakeProbe.<>c // TypeDefIndex: 1428
{
	// Fields
	public static readonly SecuritySelfTest.FakeProbe.<>c <>9; // 0x0
	public static Func<bool> <>9__2_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SecuritySelfTest_FakeProbe___c_o *this;
		Wardraft_Dev_SecuritySelfTest_FakeProbe___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c_TypeInfo.static_fields;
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

	internal bool <.ctor>b__2_0()
	{
		return true;
	}
}

// Namespace: 
private sealed class SecuritySelfTest.FakeProbe : IInternetProbe // TypeDefIndex: 1429
{
	// Fields
	public Func<bool> works; // 0x10

	// Methods

	public void Probe(Action<bool> done)
	{
		uint uVar1;
		System_Func_bool__o *pSVar2;

		pSVar2 = this.works;
		if ((pSVar2 != null) && (uVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method), done != null)) {
			(*(code *)done.invoke_impl)(done.method_code,uVar1 & 1,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Func_bool__o **ppSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_bool__o *__this_00;
		Wardraft_Dev_SecuritySelfTest_FakeProbe___c_o *object;

		if ((Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c_TypeInfo,method);
			method = extraout_x1_00;
		}
		__this_00 = Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c.__9__2_0;
		if (__this_00 == null) {
			if ((Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c_TypeInfo,method);
			}
			object = Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c.__9;
			__this_00 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(__this_00,object, (longlong)Method_Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c_<_ctor>b__2_0__, 0x0);
			ppSVar1 = &Wardraft_Dev_SecuritySelfTest_FakeProbe_<>c.__9__2_0;
			*ppSVar1 = __this_00;
			func_0x026009b8(ppSVar1,__this_00);
		}
		if (this != null) {
			this.works = __this_00;
			func_0x026009b8(&this.works,__this_00);
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
private sealed class SecuritySelfTest.FakePF : IBrokerTransport // TypeDefIndex: 1430
{
	// Fields
	public readonly Dictionary<string, string> accounts; // 0x10
	public string session; // 0x18
	public Func<string, Dictionary<string, object>, string> server; // 0x20
	public string switchValue; // 0x28
	public bool offline; // 0x30
	public string adopted; // 0x38
	public int unlinks; // 0x40
	private int next; // 0x44

	// Methods

	public void Login(string customId, bool create, Action<LoginOutcome, string, string> done)
	{
		bool bVar1;
		longlong lVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		longlong lVar5;
		code *pcVar6;
		int iStack_3c;
		System_String_o *pSStack_38;

		pSStack_38 = 0x0;
		iStack_3c = 0;
		if (this.offline == false) {
			if (this.accounts == null) goto LAB_02af7ae0;
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.accounts, customId,(Il2CppObject **)&pSStack_38,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			if (!bVar1) {
				if (!create) {
					if (done == null) goto LAB_02af7ae0;
					pcVar6 = (code *)done.invoke_impl;
					lVar2 = done.method_code;
					lVar5 = done.method;
					uVar4 = 3;
					pSVar3 = "AccountNotFound";
					goto LAB_02af79e8;
				}
				iStack_3c = this.next;
				this.next = iStack_3c + 1;
				pSVar3 = System_Int32.ToString((int)&iStack_3c);
				pSStack_38 = System_String.Concat("PF",pSVar3);
				if (this.accounts == null) goto LAB_02af7ae0;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(this.accounts, customId,pSStack_38,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
			}
			this.session = pSStack_38;
			func_0x026009b8(&this.session);
			if (done == null) {
		LAB_02af7ae0:
				ThrowNullReferenceException();
			}
			(*(code *)done.invoke_impl)(done.method_code,0,pSStack_38,"",done.method);
		}
		else {
			if (done == null) goto LAB_02af7ae0;
			pcVar6 = (code *)done.invoke_impl;
			lVar2 = done.method_code;
			lVar5 = done.method;
			uVar4 = 2;
			pSVar3 = "ConnectionError";
		LAB_02af79e8:
			(*pcVar6)(lVar2,uVar4,"",pSVar3,lVar5);
		}
		return;
	}

	public void Call(string fn, Dictionary<string, object> args, Action<bool, string> done)
	{
		System_Func_string__Dictionary_string__object___string__o *pSVar1;
		undefined1 auVar2 [16];

		auVar2._8_8_ = fn;
		auVar2._0_8_ = this;
		pSVar1 = this.server;
		if ((pSVar1 != null) && (auVar2 = (*(code *)pSVar1.invoke_impl)(pSVar1.method_code,fn,args,pSVar1.method), done != null)) {
			(*(code *)done.invoke_impl)(done.method_code,auVar2._0_8_ != 0,auVar2._0_8_,done.method);
			return;
		}
		ThrowNullReferenceException(auVar2._0_8_,auVar2._8_8_);
	}

	public void TitleValue(string key, Action<string> done)
	{
		System_String_o **ppSVar1;
		bool bVar2;

		bVar2 = System_String.op_Equality(key,"wd_broker_on");
		if (done != null) {
			ppSVar1 = &this.switchValue;
			if (!bVar2) {
				ppSVar1 = &"";
			}
			(*(code *)done.invoke_impl)(done.method_code,*ppSVar1,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Adopt(string playFabId, string t, string e, string ei, string et)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this.adopted;
		*ppSVar4 = playFabId;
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

	public void UnlinkLegacy(string customId, Action<bool> done)
	{
		bool bVar1;

		this.unlinks = this.unlinks + 1;
		bVar1 = false;
		if (this.accounts != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.Remove(this.accounts, customId,  Method_System_Collections_Generic_Dictionary<string,_string>_Remove__);
			if (done != null) {
				(*(code *)done.invoke_impl)(done.method_code,1,done.method);
				return;
			}
		}
		ThrowNullReferenceException(bVar1);
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_string__string__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo,method);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
		this.accounts = __this_00;
		func_0x026009b8(&this.accounts,__this_00);
		this.session = "";
		func_0x026009b8();
		this.switchValue = "1";
		func_0x026009b8();
		this.adopted = "";
		func_0x026009b8();
		this.next = 100;
		return;
	}
}

// Namespace: 
private sealed class SecuritySelfTest.NetFailOnLegacy : IBrokerTransport // TypeDefIndex: 1431
{
	// Fields
	private readonly SecuritySelfTest.FakePF inner; // 0x10

	// Methods

	public void .ctor(SecuritySelfTest.FakePF inner)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SecuritySelfTest_FakePF_o **ppWVar4;

		System_Object.ctor(this);
		ppWVar4 = &this.inner;
		*ppWVar4 = inner;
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

	public void Login(string customId, bool create, Action<LoginOutcome, string, string> done)
	{
		bool bVar1;
		longlong lVar2;
		System_String_o *pSVar3;
		Wardraft_Dev_SecuritySelfTest_FakePF_o *pWVar4;
		undefined8 uVar5;
		longlong lVar6;
		code *pcVar7;
		int iStack_3c;
		System_String_o *pSStack_38;

		if (customId == null) {
		LAB_02af7e70:
			ThrowNullReferenceException();
		}
		bVar1 = System_String.StartsWith(customId,"meta_");
		if (bVar1) {
			if (done != null) {
				(*(code *)done.invoke_impl) (done.method_code,2,"","ConnectionError",done.method);
				return;
			}
			goto LAB_02af7e70;
		}
		pWVar4 = this.inner;
		if (pWVar4 == null) goto LAB_02af7e70;
		pSStack_38 = 0x0;
		iStack_3c = 0;
		if (pWVar4.offline == false) {
			if (pWVar4.accounts == null) goto LAB_02af7ae0;
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pWVar4.accounts, customId,(Il2CppObject **)&pSStack_38,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
			if (!bVar1) {
				if (!create) {
					if (done == null) goto LAB_02af7ae0;
					pcVar7 = (code *)done.invoke_impl;
					lVar2 = done.method_code;
					lVar6 = done.method;
					uVar5 = 3;
					pSVar3 = "AccountNotFound";
					goto LAB_02af79e8;
				}
				iStack_3c = pWVar4.next;
				pWVar4.next = iStack_3c + 1;
				pSVar3 = System_Int32.ToString((int)&iStack_3c);
				pSStack_38 = System_String.Concat("PF",pSVar3);
				if (pWVar4.accounts == null) goto LAB_02af7ae0;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pWVar4.accounts, customId,pSStack_38,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
			}
			pWVar4.session = pSStack_38;
			func_0x026009b8(&pWVar4.session);
			if (done == null) {
		LAB_02af7ae0:
				ThrowNullReferenceException();
			}
			(*(code *)done.invoke_impl)(done.method_code,0,pSStack_38,"",done.method);
		}
		else {
			if (done == null) goto LAB_02af7ae0;
			pcVar7 = (code *)done.invoke_impl;
			lVar2 = done.method_code;
			lVar6 = done.method;
			uVar5 = 2;
			pSVar3 = "ConnectionError";
		LAB_02af79e8:
			(*pcVar7)(lVar2,uVar5,"",pSVar3,lVar6);
		}
		return;
	}

	public void Call(string fn, Dictionary<string, object> args, Action<bool, string> done)
	{
		Wardraft_Dev_SecuritySelfTest_FakePF_o *pWVar1;
		System_Func_string__Dictionary_string__object___string__o *pSVar2;
		undefined1 auVar3 [16];

		pWVar1 = this.inner;
		pSVar2 = pWVar1.server;
		if ((pSVar2 != null) && (auVar3 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,fn,args,pSVar2.method), fn = auVar3._8_8_, pWVar1 = auVar3._0_8_, done != null)) {
			(*(code *)done.invoke_impl) (done.method_code,pWVar1 != 0x0,pWVar1, done.method);
			return;
		}
		ThrowNullReferenceException(pWVar1,fn);
	}

	public void TitleValue(string key, Action<string> done)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Wardraft_Dev_SecuritySelfTest_FakePF_o *pWVar3;

		pWVar3 = this.inner;
		bVar2 = System_String.op_Equality(key,"wd_broker_on");
		if (done != null) {
			ppSVar1 = &pWVar3.switchValue;
			if (!bVar2) {
				ppSVar1 = &"";
			}
			(*(code *)done.invoke_impl)(done.method_code,*ppSVar1,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Adopt(string a, string b, string c, string d, string e)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		if (this.inner != null) {
			ppSVar4 = &this.inner.adopted;
			*ppSVar4 = a;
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
		ThrowNullReferenceException();
	}

	public void UnlinkLegacy(string c, Action<bool> done)
	{
		bool bVar1;
		Wardraft_Dev_SecuritySelfTest_FakePF_o *pWVar2;

		pWVar2 = this.inner;
		pWVar2.unlinks = pWVar2.unlinks + 1;
		bVar1 = false;
		if (pWVar2.accounts != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.Remove(pWVar2.accounts, c,  Method_System_Collections_Generic_Dictionary<string,_string>_Remove__);
			if (done != null) {
				(*(code *)done.invoke_impl)(done.method_code,1,done.method);
				return;
			}
		}
		ThrowNullReferenceException(bVar1);
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class SecuritySelfTest.<>c // TypeDefIndex: 1432
{
	// Fields
	public static readonly SecuritySelfTest.<>c <>9; // 0x0
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_3; // 0x8
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_4; // 0x10
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_5; // 0x18
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_6; // 0x20
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_7; // 0x28
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_8; // 0x30
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_9; // 0x38
	public static Func<bool> <>9__19_10; // 0x40
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_11; // 0x48
	public static Func<bool> <>9__19_1; // 0x50
	[TupleElementNames(new[] { "init", "ent", "err", "delay" })]
	public static Func<int, ValueTuple<bool, bool, string, float>> <>9__19_13; // 0x58
	public static Action<Action<string>> <>9__21_0; // 0x60
	public static Func<string, Dictionary<string, object>, string> <>9__25_12; // 0x68
	public static Func<string, Dictionary<string, object>, string> <>9__25_13; // 0x70
	public static Func<string, Dictionary<string, object>, string> <>9__25_14; // 0x78
	public static Func<string, Dictionary<string, object>, string> <>9__25_4; // 0x80
	public static Func<string, Dictionary<string, object>, string> <>9__25_6; // 0x88
	public static Action<Action<string>> <>9__25_7; // 0x90
	public static Func<string, Dictionary<string, object>, string> <>9__25_15; // 0x98
	public static Func<string, Dictionary<string, object>, string> <>9__25_16; // 0xA0
	public static Func<string, Dictionary<string, object>, string> <>9__25_8; // 0xA8
	public static Func<string, Dictionary<string, object>, string> <>9__25_17; // 0xB0
	public static Func<string, Dictionary<string, object>, string> <>9__25_10; // 0xB8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SecuritySelfTest___c_o *this;
		Wardraft_Dev_SecuritySelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_SecuritySelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo.static_fields;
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

	internal ValueTuple<bool, bool, string, float> <Test>b__19_3(int n)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;

		pSVar2 = "";
		pMVar1 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		__return_storage_ptr__.Item1 = true;
		__return_storage_ptr__.Item2 = true;
		__return_storage_ptr__.Item3 = pSVar2;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar2,1,pSVar2,pMVar1);
		__return_storage_ptr__.Item4 = 0.05;
		return;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_4(int n)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;

		pSVar2 = "The user is not entitled";
		pMVar1 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		__return_storage_ptr__.Item1 = true;
		__return_storage_ptr__.Item2 = false;
		__return_storage_ptr__.Item3 = pSVar2;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar2,0,pSVar2,pMVar1);
		__return_storage_ptr__.Item4 = 0.05;
		return;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_5(int n)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;

		pSVar2 = "code 2 http 500: Internal error";
		pMVar1 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		__return_storage_ptr__.Item1 = true;
		__return_storage_ptr__.Item2 = false;
		__return_storage_ptr__.Item3 = pSVar2;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar2,0,pSVar2,pMVar1);
		__return_storage_ptr__.Item4 = 0.05;
		return;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_6(int n)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;

		pSVar2 = "";
		pMVar1 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		__return_storage_ptr__.Item3 = pSVar2;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar2,0,pSVar2,pMVar1);
		__return_storage_ptr__.Item4 = -1.0;
		return;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_7(int n)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;

		pSVar2 = "code 1 http 0: init failed";
		pMVar1 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		__return_storage_ptr__.Item3 = pSVar2;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar2,0,pSVar2,pMVar1);
		__return_storage_ptr__.Item4 = 0.05;
		return;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_8(int n)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;

		pSVar2 = "code 3 http 503: Service Unavailable";
		pMVar1 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		__return_storage_ptr__.Item1 = true;
		__return_storage_ptr__.Item2 = false;
		__return_storage_ptr__.Item3 = pSVar2;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar2,0,pSVar2,pMVar1);
		__return_storage_ptr__.Item4 = 0.05;
		return;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_9(int n)
	{
		bool bVar1;
		MethodInfo *pMVar2;
		System_String_o *pSVar3;
		float fVar4;

		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		pMVar2 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		bVar1 = n == 0;
		if (bVar1) {
			fVar4 = 1.2;
			pSVar3 = "";
		}
		else {
			fVar4 = 0.05;
			pSVar3 = "code 2 http 500: error";
		}
		__return_storage_ptr__.Item1 = true;
		__return_storage_ptr__.Item2 = bVar1;
		__return_storage_ptr__.Item3 = pSVar3;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar3,bVar1,pSVar3,pMVar2);
		__return_storage_ptr__.Item4 = fVar4;
		return;
	}

	internal bool <Test>b__19_10()
	{
		return false;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_11(int n)
	{
		MethodInfo *pMVar1;
		System_String_o *pSVar2;

		pSVar2 = "network unreachable";
		pMVar1 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		__return_storage_ptr__.Item3 = pSVar2;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar2,0,pSVar2,pMVar1);
		__return_storage_ptr__.Item4 = 0.05;
		return;
	}

	internal bool <Test>b__19_1()
	{
		undefined4 uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_HashSet_OnlineGate_Reason__o *pSVar6;
		undefined8 *puVar7;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		MethodInfo *extraout_x1;
		long lVar8;
		long lVar9;
		undefined8 uVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		long *plVar14;
		int iVar15;
		uint uVar16;

		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_OnlineGate_TypeInfo,method);
		}
		bVar4 = Wardraft_Backend_OnlineGate.get_Allowed();
		if (bVar4) {
			return false;
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar3 = Method_System_Collections_Generic_HashSet<OnlineGate_Reason>_Contains__;
		pSVar6 = Wardraft_Backend_OnlineGate.closed;
		if (*(long *)(pSVar6 + 0x10) != 0) {
			iVar5 = FUN_04688880(pSVar6,0,*(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<OnlineGate_Reason>_Contains__ + 0x20) + 0xc0) + 0xb0));
			lVar9 = *(long *)(pSVar6 + 0x10);
			if (lVar9 == 0) {
		LAB_04684158:
				ThrowNullReferenceException();
			}
			uVar16 = *(uint *)(lVar9 + 0x18);
			iVar15 = 0;
			if (uVar16 != 0) {
				iVar15 = iVar5 / (int)uVar16;
			}
			uVar2 = iVar5 - iVar15 * uVar16;
			if (uVar16 <= uVar2) {
		LAB_04684118:
				ThrowIndexOutOfRangeException();
			}
			uVar16 = *(int *)(lVar9 + (long)(int)uVar2 * 4 + 0x20) - 1;
			if (-1 < (int)uVar16) {
				lVar9 = *(long *)(pSVar6 + 0x18);
				if (lVar9 == 0) goto LAB_04684158;
				uVar10 = *(undefined8 *)(lVar9 + 0x18);
				iVar15 = 0;
				do {
					if ((uint)uVar10 <= uVar16) goto LAB_04684118;
					if (*(int *)(lVar9 + (ulong)uVar16 * 0xc + 0x20) == iVar5) {
						plVar14 = *(long **)(pSVar6 + 0x30);
						if (plVar14 == (long *)0x0) goto LAB_04684158;
						lVar8 = *(long *)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
						uVar1 = *(undefined4 *)(lVar9 + (ulong)uVar16 * 0xc + 0x28);
						if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
							lVar8 = func_0x025e34b4(lVar8);
						}
						lVar11 = *plVar14;
						uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
						if (uVar12 != 0) {
							piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
							do {
								if (*(long *)(piVar13 + -2) == lVar8) {
									puVar7 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
									goto LAB_046840b4;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						puVar7 = (undefined8 *)func_0x025e35b8(plVar14,lVar8,0);
		LAB_046840b4:
						uVar12 = (*(code *)*puVar7)(plVar14,uVar1,0,puVar7[1]);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = *(undefined8 *)(lVar9 + 0x18);
					}
					if ((int)(uint)uVar10 <= iVar15) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						__this_00 = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(__this_00,message);
						FUN_02600b5c(__this_00,pMVar3);
					}
					if ((uint)uVar10 <= uVar16) goto LAB_04684118;
					uVar16 = *(uint *)(lVar9 + (ulong)uVar16 * 0xc + 0x24);
					iVar15 = iVar15 + 1;
				} while (-1 < (int)uVar16);
			}
		}
		return false;
	}

	internal ValueTuple<bool, bool, string, float> <Test>b__19_13(int n)
	{
		bool bVar1;
		MethodInfo *pMVar2;
		System_String_o *pSVar3;

		__return_storage_ptr__.Item1 = false;
		__return_storage_ptr__.Item2 = false;
		*(undefined6 *)&__return_storage_ptr__.field_0x2 = 0;
		__return_storage_ptr__.Item3 = 0x0;
		*(undefined8 *)&__return_storage_ptr__.Item4 = 0;
		pMVar2 = Method_System_ValueTuple<bool,_bool,_string,_float>__ctor__;
		bVar1 = n != 0;
		pSVar3 = "network";
		if (bVar1) {
			pSVar3 = "";
		}
		__return_storage_ptr__.Item1 = bVar1;
		__return_storage_ptr__.Item2 = bVar1;
		__return_storage_ptr__.Item3 = pSVar3;
		func_0x026009b8(&__return_storage_ptr__.Item3,pSVar3,bVar1,pSVar3,pMVar2);
		__return_storage_ptr__.Item4 = 0.05;
		return;
	}

	internal void <Broker>b__21_0(Action<string> cb)
	{
		if (cb != null) {
			(*(code *)cb.invoke_impl)(cb.method_code,"nonce",cb.method);
			return;
		}
		ThrowNullReferenceException(this);
	}

	internal string <BrokerCases>b__25_12(string fn, Dictionary<string, object> a)
	{
		System_String_o *pSVar1;
		bool bVar2;

		bVar2 = System_String.op_Equality(fn,"wdStatus");
		pSVar1 = "{\"ok\":true,\"version\":2,\"ready\":true}";
		if (!bVar2) {
			pSVar1 = 0x0;
		}
		return pSVar1;
	}

	internal string <BrokerCases>b__25_13(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		bool bVar3;
		System_Array_o *__this_00;
		System_String_o *pSVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		long lVar8;
		ulong uVar9;
		System_Array_o *pSVar10;
		int iVar11;
		ulong uVar12;
		int iVar13;

		bVar3 = System_String.op_Equality(fn,"wdStatus");
		if (bVar3) {
			return "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		}
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = "X";
		__this_00 = func_0x02600adc(string___TypeInfo,7);
		if (*(int *)(__this_00 + 0x18) != 0) {
			*(System_String_o **)(__this_00 + 0x20) = "{\"ok\":true,\"code\":\"Ok\",\"playFabId\":\"";
			func_0x026009b8(__this_00 + 0x20);
			if (1 < *(uint *)(__this_00 + 0x18)) {
				*(System_String_o **)(__this_00 + 0x28) = pSVar4;
				func_0x026009b8(__this_00 + 0x28,pSVar4);
				if (2 < *(uint *)(__this_00 + 0x18)) {
					*(System_String_o **)(__this_00 + 0x30) = "\",\"sessionTicket\":\"T\",\"newlyCreated\":";
					func_0x026009b8(__this_00 + 0x30);
					if (3 < *(uint *)(__this_00 + 0x18)) {
						*(System_String_o **)(__this_00 + 0x38) = "false";
						func_0x026009b8(__this_00 + 0x38);
						if (4 < *(uint *)(__this_00 + 0x18)) {
							*(System_String_o **)(__this_00 + 0x40) = ",\"unlinkLegacy\":";
							func_0x026009b8(__this_00 + 0x40);
							if (5 < *(uint *)(__this_00 + 0x18)) {
								*(System_String_o **)(__this_00 + 0x48) = "false";
								func_0x026009b8(__this_00 + 0x48);
								if (6 < *(uint *)(__this_00 + 0x18)) {
									*(System_String_o **)(__this_00 + 0x50) = "}";
									func_0x026009b8();
									do {
										if (__this_00 == null) {
											func_0x02600a20(&System_ArgumentNullException_TypeInfo);
											uVar6 = func_0x02600c80();
											uVar7 = func_0x02600a20(&"values");
											FUN_04a9ebd0(uVar6,uVar7,0);
		LAB_049b1194:
											uVar7 = func_0x02600a20(&Method_System_String_Concat__);
											FUN_02600b5c(uVar6,uVar7);
										}
										uVar9 = *(ulong *)(__this_00 + 0x18);
										if ((int)uVar9 < 2) {
											if (uVar9 != 0) {
												if ((int)uVar9 == 0) {
		LAB_049b1140:
													ThrowIndexOutOfRangeException();
												}
												if (*(System_String_o **)(__this_00 + 0x20) != null) {
													return *(System_String_o **)(__this_00 + 0x20);
												}
											}
		LAB_049b1114:
											return string.Empty;
										}
										uVar12 = 0;
										uVar9 = uVar9 & 0xffffffff;
										pSVar10 = __this_00 + 0x20;
										do {
											if (*(long *)pSVar10 != 0) {
												uVar12 = uVar12 + (long)*(int *)(*(long *)pSVar10 + 0x10);
											}
											uVar9 = uVar9 - 1;
											pSVar10 = pSVar10 + 8;
										} while (uVar9 != 0);
										if (0x7fffffff < (long)uVar12) {
											func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
											uVar6 = func_0x02600c80();
											FUN_04b72e8c(uVar6,0);
											goto LAB_049b1194;
										}
										iVar11 = (int)uVar12;
										if (iVar11 == 0) goto LAB_049b1114;
										pSVar4 = func_0x026167fc(uVar12 & 0xffffffff);
										if ((int)*(ulong *)(__this_00 + 0x18) < 1) {
											iVar13 = 0;
										}
										else {
											uVar9 = 0;
											iVar13 = 0;
											uVar12 = *(ulong *)(__this_00 + 0x18) & 0xffffffff;
											do {
												if (uVar12 <= uVar9) goto LAB_049b1140;
												lVar8 = *(long *)(__this_00 + 0x20 + uVar9 * 8);
												if ((lVar8 != 0) && (iVar1 = *(int *)(lVar8 + 0x10), iVar1 != 0)) {
													if (iVar11 - iVar13 < iVar1) {
														iVar13 = -1;
														break;
													}
													FUN_049b0c54(pSVar4,iVar13);
													uVar12 = (ulong)*(uint *)(__this_00 + 0x18);
													iVar13 = iVar1 + iVar13;
												}
												uVar9 = uVar9 + 1;
											} while ((long)uVar9 < (long)(int)uVar12);
										}
										if (iVar13 == iVar11) {
											return pSVar4;
										}
										pIVar5 = System_Array.Clone(__this_00);
										pIVar2 = string___TypeInfo;
										if (pIVar5 == null) {
											__this_00 = 0x0;
										}
										else {
											__this_00 = func_0x02600b70(pIVar5,string___TypeInfo);
											if (__this_00 == null) {
												ThrowInvalidCastException(pIVar5,pIVar2);
											}
										}
									} while( true );
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	internal string <BrokerCases>b__25_14(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		bool bVar3;
		System_Array_o *__this_00;
		System_String_o *pSVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		long lVar8;
		ulong uVar9;
		System_Array_o *pSVar10;
		int iVar11;
		ulong uVar12;
		int iVar13;

		bVar3 = System_String.op_Equality(fn,"wdStatus");
		pSVar4 = "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		if (!bVar3) {
			bVar3 = System_String.op_Equality(fn,"wdBrokerLogin");
			pSVar4 = 0x0;
			if (bVar3) {
				if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = "PF_REAL";
				__this_00 = func_0x02600adc(string___TypeInfo,7);
				if (*(int *)(__this_00 + 0x18) != 0) {
					*(System_String_o **)(__this_00 + 0x20) = "{\"ok\":true,\"code\":\"Ok\",\"playFabId\":\"";
					func_0x026009b8(__this_00 + 0x20);
					if (1 < *(uint *)(__this_00 + 0x18)) {
						*(System_String_o **)(__this_00 + 0x28) = pSVar4;
						func_0x026009b8(__this_00 + 0x28,pSVar4);
						if (2 < *(uint *)(__this_00 + 0x18)) {
							*(System_String_o **)(__this_00 + 0x30) = "\",\"sessionTicket\":\"T\",\"newlyCreated\":";
							func_0x026009b8(__this_00 + 0x30);
							if (3 < *(uint *)(__this_00 + 0x18)) {
								*(System_String_o **)(__this_00 + 0x38) = "false";
								func_0x026009b8(__this_00 + 0x38);
								if (4 < *(uint *)(__this_00 + 0x18)) {
									*(System_String_o **)(__this_00 + 0x40) = ",\"unlinkLegacy\":";
									func_0x026009b8(__this_00 + 0x40);
									if (5 < *(uint *)(__this_00 + 0x18)) {
										*(System_String_o **)(__this_00 + 0x48) = "false";
										func_0x026009b8(__this_00 + 0x48);
										if (6 < *(uint *)(__this_00 + 0x18)) {
											*(System_String_o **)(__this_00 + 0x50) = "}";
											func_0x026009b8();
											do {
												if (__this_00 == null) {
													func_0x02600a20(&System_ArgumentNullException_TypeInfo);
													uVar6 = func_0x02600c80();
													uVar7 = func_0x02600a20(&"values");
													FUN_04a9ebd0(uVar6,uVar7,0);
		LAB_049b1194:
													uVar7 = func_0x02600a20(&Method_System_String_Concat__);
													FUN_02600b5c(uVar6,uVar7);
												}
												uVar9 = *(ulong *)(__this_00 + 0x18);
												if ((int)uVar9 < 2) {
													if (uVar9 != 0) {
														if ((int)uVar9 == 0) {
		LAB_049b1140:
															ThrowIndexOutOfRangeException();
														}
														if (*(System_String_o **)(__this_00 + 0x20) != null) {
															return *(System_String_o **)(__this_00 + 0x20);
														}
													}
		LAB_049b1114:
													return string.Empty;
												}
												uVar12 = 0;
												uVar9 = uVar9 & 0xffffffff;
												pSVar10 = __this_00 + 0x20;
												do {
													if (*(long *)pSVar10 != 0) {
														uVar12 = uVar12 + (long)*(int *)(*(long *)pSVar10 + 0x10);
													}
													uVar9 = uVar9 - 1;
													pSVar10 = pSVar10 + 8;
												} while (uVar9 != 0);
												if (0x7fffffff < (long)uVar12) {
													func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
													uVar6 = func_0x02600c80();
													FUN_04b72e8c(uVar6,0);
													goto LAB_049b1194;
												}
												iVar11 = (int)uVar12;
												if (iVar11 == 0) goto LAB_049b1114;
												pSVar4 = func_0x026167fc(uVar12 & 0xffffffff);
												if ((int)*(ulong *)(__this_00 + 0x18) < 1) {
													iVar13 = 0;
												}
												else {
													uVar9 = 0;
													iVar13 = 0;
													uVar12 = *(ulong *)(__this_00 + 0x18) & 0xffffffff;
													do {
														if (uVar12 <= uVar9) goto LAB_049b1140;
														lVar8 = *(long *)(__this_00 + 0x20 + uVar9 * 8);
														if ((lVar8 != 0) && (iVar1 = *(int *)(lVar8 + 0x10), iVar1 != 0)) {
															if (iVar11 - iVar13 < iVar1) {
																iVar13 = -1;
																break;
															}
															FUN_049b0c54(pSVar4,iVar13);
															uVar12 = (ulong)*(uint *)(__this_00 + 0x18);
															iVar13 = iVar1 + iVar13;
														}
														uVar9 = uVar9 + 1;
													} while ((long)uVar9 < (long)(int)uVar12);
												}
												if (iVar13 == iVar11) {
													return pSVar4;
												}
												pIVar5 = System_Array.Clone(__this_00);
												pIVar2 = string___TypeInfo;
												if (pIVar5 == null) {
													__this_00 = 0x0;
												}
												else {
													__this_00 = func_0x02600b70(pIVar5,string___TypeInfo);
													if (__this_00 == null) {
														ThrowInvalidCastException(pIVar5,pIVar2);
													}
												}
											} while( true );
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return pSVar4;
	}

	internal string <BrokerCases>b__25_4(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		bool bVar5;
		System_Array_o *__this_00;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		Il2CppObject *pIVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		long lVar12;
		ulong uVar13;
		System_Array_o *pSVar14;
		int iVar15;
		ulong uVar16;
		int iVar17;

		bVar5 = System_String.op_Equality(fn,"wdStatus");
		pSVar8 = "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		if (!bVar5) {
			bVar5 = System_String.op_Equality(fn,"wdBrokerLogin");
			pSVar8 = 0x0;
			if (bVar5) {
				bVar5 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(a, "create",  Method_System_Collections_Generic_Dictionary<string,_object>_ContainsKey__);
				if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_TypeInfo);
				}
				pSVar3 = "PF_NEW";
				pSVar8 = "NeedLegacyCheck";
				if (!bVar5) {
					pSVar4 = "{\"ok\":false,\"code\":\"";
					pSVar3 = "\"}";
					pSVar7 = pSVar8;
					pSVar6 = "\"}";
					if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar7 = "{\"ok\":false,\"code\":\"", pSVar8 != null)) && ((pSVar8._stringLength != 0 && (pSVar6 = pSVar8, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
						pSVar6 =  func_0x026167fc(pSVar8._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
						FUN_049b0c54(pSVar6,0,pSVar4);
						FUN_049b0c54(pSVar6,pSVar4._stringLength,pSVar8);
						FUN_049b0c54(pSVar6,pSVar8._stringLength + pSVar4._stringLength,pSVar3);
						return pSVar6;
					}
					if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
						bVar5 = true;
					}
					else {
						bVar5 = false;
					}
					if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
						pSVar6 = pSVar7;
						if (bVar5) {
							pSVar6 = string.Empty;
						}
					}
					else if (!bVar5) {
						iVar15 = pSVar7._stringLength;
						pSVar8 = func_0x026167fc(pSVar6._stringLength + iVar15);
						FUN_049b0c54(pSVar8,0,pSVar7);
						FUN_049b0c54(pSVar8,iVar15,pSVar6);
						pSVar6 = pSVar8;
					}
					return pSVar6;
				}
				__this_00 = func_0x02600adc(string___TypeInfo,7);
				if (*(int *)(__this_00 + 0x18) != 0) {
					*(System_String_o **)(__this_00 + 0x20) = "{\"ok\":true,\"code\":\"Ok\",\"playFabId\":\"";
					func_0x026009b8(__this_00 + 0x20);
					if (1 < *(uint *)(__this_00 + 0x18)) {
						*(System_String_o **)(__this_00 + 0x28) = pSVar3;
						func_0x026009b8(__this_00 + 0x28,pSVar3);
						if (2 < *(uint *)(__this_00 + 0x18)) {
							*(System_String_o **)(__this_00 + 0x30) = "\",\"sessionTicket\":\"T\",\"newlyCreated\":";
							func_0x026009b8(__this_00 + 0x30);
							if (3 < *(uint *)(__this_00 + 0x18)) {
								*(System_String_o **)(__this_00 + 0x38) = "true";
								func_0x026009b8(__this_00 + 0x38);
								if (4 < *(uint *)(__this_00 + 0x18)) {
									*(System_String_o **)(__this_00 + 0x40) = ",\"unlinkLegacy\":";
									func_0x026009b8(__this_00 + 0x40);
									if (5 < *(uint *)(__this_00 + 0x18)) {
										*(System_String_o **)(__this_00 + 0x48) = "false";
										func_0x026009b8(__this_00 + 0x48);
										if (6 < *(uint *)(__this_00 + 0x18)) {
											*(System_String_o **)(__this_00 + 0x50) = "}";
											func_0x026009b8();
											do {
												if (__this_00 == null) {
													func_0x02600a20(&System_ArgumentNullException_TypeInfo);
													uVar10 = func_0x02600c80();
													uVar11 = func_0x02600a20(&"values");
													FUN_04a9ebd0(uVar10,uVar11,0);
		LAB_049b1194:
													uVar11 = func_0x02600a20(&Method_System_String_Concat__);
													FUN_02600b5c(uVar10,uVar11);
												}
												uVar13 = *(ulong *)(__this_00 + 0x18);
												if ((int)uVar13 < 2) {
													if (uVar13 != 0) {
														if ((int)uVar13 == 0) {
		LAB_049b1140:
															ThrowIndexOutOfRangeException();
														}
														if (*(System_String_o **)(__this_00 + 0x20) != null) {
															return *(System_String_o **)(__this_00 + 0x20);
														}
													}
		LAB_049b1114:
													return string.Empty;
												}
												uVar16 = 0;
												uVar13 = uVar13 & 0xffffffff;
												pSVar14 = __this_00 + 0x20;
												do {
													if (*(long *)pSVar14 != 0) {
														uVar16 = uVar16 + (long)*(int *)(*(long *)pSVar14 + 0x10);
													}
													uVar13 = uVar13 - 1;
													pSVar14 = pSVar14 + 8;
												} while (uVar13 != 0);
												if (0x7fffffff < (long)uVar16) {
													func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
													uVar10 = func_0x02600c80();
													FUN_04b72e8c(uVar10,0);
													goto LAB_049b1194;
												}
												iVar15 = (int)uVar16;
												if (iVar15 == 0) goto LAB_049b1114;
												pSVar8 = func_0x026167fc(uVar16 & 0xffffffff);
												if ((int)*(ulong *)(__this_00 + 0x18) < 1) {
													iVar17 = 0;
												}
												else {
													uVar13 = 0;
													iVar17 = 0;
													uVar16 = *(ulong *)(__this_00 + 0x18) & 0xffffffff;
													do {
														if (uVar16 <= uVar13) goto LAB_049b1140;
														lVar12 = *(long *)(__this_00 + 0x20 + uVar13 * 8);
														if ((lVar12 != 0) && (iVar1 = *(int *)(lVar12 + 0x10), iVar1 != 0)) {
															if (iVar15 - iVar17 < iVar1) {
																iVar17 = -1;
																break;
															}
															FUN_049b0c54(pSVar8,iVar17);
															uVar16 = (ulong)*(uint *)(__this_00 + 0x18);
															iVar17 = iVar1 + iVar17;
														}
														uVar13 = uVar13 + 1;
													} while ((long)uVar13 < (long)(int)uVar16);
												}
												if (iVar17 == iVar15) {
													return pSVar8;
												}
												pIVar9 = System_Array.Clone(__this_00);
												pIVar2 = string___TypeInfo;
												if (pIVar9 == null) {
													__this_00 = 0x0;
												}
												else {
													__this_00 = func_0x02600b70(pIVar9,string___TypeInfo);
													if (__this_00 == null) {
														ThrowInvalidCastException(pIVar9,pIVar2);
													}
												}
											} while( true );
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return pSVar8;
	}

	internal string <BrokerCases>b__25_6(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		bool bVar5;
		System_Array_o *__this_00;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		Il2CppObject *pIVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		long lVar12;
		ulong uVar13;
		System_Array_o *pSVar14;
		int iVar15;
		ulong uVar16;
		int iVar17;

		bVar5 = System_String.op_Equality(fn,"wdStatus");
		pSVar8 = "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		if (!bVar5) {
			bVar5 = System_String.op_Equality(fn,"wdBrokerLogin");
			pSVar8 = 0x0;
			if (bVar5) {
				bVar5 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(a, "create",  Method_System_Collections_Generic_Dictionary<string,_object>_ContainsKey__);
				if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_TypeInfo);
				}
				pSVar3 = "PF_WRONG";
				pSVar8 = "NeedLegacyCheck";
				if (!bVar5) {
					pSVar4 = "{\"ok\":false,\"code\":\"";
					pSVar3 = "\"}";
					pSVar7 = pSVar8;
					pSVar6 = "\"}";
					if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar7 = "{\"ok\":false,\"code\":\"", pSVar8 != null)) && ((pSVar8._stringLength != 0 && (pSVar6 = pSVar8, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
						pSVar6 =  func_0x026167fc(pSVar8._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
						FUN_049b0c54(pSVar6,0,pSVar4);
						FUN_049b0c54(pSVar6,pSVar4._stringLength,pSVar8);
						FUN_049b0c54(pSVar6,pSVar8._stringLength + pSVar4._stringLength,pSVar3);
						return pSVar6;
					}
					if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
						bVar5 = true;
					}
					else {
						bVar5 = false;
					}
					if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
						pSVar6 = pSVar7;
						if (bVar5) {
							pSVar6 = string.Empty;
						}
					}
					else if (!bVar5) {
						iVar15 = pSVar7._stringLength;
						pSVar8 = func_0x026167fc(pSVar6._stringLength + iVar15);
						FUN_049b0c54(pSVar8,0,pSVar7);
						FUN_049b0c54(pSVar8,iVar15,pSVar6);
						pSVar6 = pSVar8;
					}
					return pSVar6;
				}
				__this_00 = func_0x02600adc(string___TypeInfo,7);
				if (*(int *)(__this_00 + 0x18) != 0) {
					*(System_String_o **)(__this_00 + 0x20) = "{\"ok\":true,\"code\":\"Ok\",\"playFabId\":\"";
					func_0x026009b8(__this_00 + 0x20);
					if (1 < *(uint *)(__this_00 + 0x18)) {
						*(System_String_o **)(__this_00 + 0x28) = pSVar3;
						func_0x026009b8(__this_00 + 0x28,pSVar3);
						if (2 < *(uint *)(__this_00 + 0x18)) {
							*(System_String_o **)(__this_00 + 0x30) = "\",\"sessionTicket\":\"T\",\"newlyCreated\":";
							func_0x026009b8(__this_00 + 0x30);
							if (3 < *(uint *)(__this_00 + 0x18)) {
								*(System_String_o **)(__this_00 + 0x38) = "true";
								func_0x026009b8(__this_00 + 0x38);
								if (4 < *(uint *)(__this_00 + 0x18)) {
									*(System_String_o **)(__this_00 + 0x40) = ",\"unlinkLegacy\":";
									func_0x026009b8(__this_00 + 0x40);
									if (5 < *(uint *)(__this_00 + 0x18)) {
										*(System_String_o **)(__this_00 + 0x48) = "false";
										func_0x026009b8(__this_00 + 0x48);
										if (6 < *(uint *)(__this_00 + 0x18)) {
											*(System_String_o **)(__this_00 + 0x50) = "}";
											func_0x026009b8();
											do {
												if (__this_00 == null) {
													func_0x02600a20(&System_ArgumentNullException_TypeInfo);
													uVar10 = func_0x02600c80();
													uVar11 = func_0x02600a20(&"values");
													FUN_04a9ebd0(uVar10,uVar11,0);
		LAB_049b1194:
													uVar11 = func_0x02600a20(&Method_System_String_Concat__);
													FUN_02600b5c(uVar10,uVar11);
												}
												uVar13 = *(ulong *)(__this_00 + 0x18);
												if ((int)uVar13 < 2) {
													if (uVar13 != 0) {
														if ((int)uVar13 == 0) {
		LAB_049b1140:
															ThrowIndexOutOfRangeException();
														}
														if (*(System_String_o **)(__this_00 + 0x20) != null) {
															return *(System_String_o **)(__this_00 + 0x20);
														}
													}
		LAB_049b1114:
													return string.Empty;
												}
												uVar16 = 0;
												uVar13 = uVar13 & 0xffffffff;
												pSVar14 = __this_00 + 0x20;
												do {
													if (*(long *)pSVar14 != 0) {
														uVar16 = uVar16 + (long)*(int *)(*(long *)pSVar14 + 0x10);
													}
													uVar13 = uVar13 - 1;
													pSVar14 = pSVar14 + 8;
												} while (uVar13 != 0);
												if (0x7fffffff < (long)uVar16) {
													func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
													uVar10 = func_0x02600c80();
													FUN_04b72e8c(uVar10,0);
													goto LAB_049b1194;
												}
												iVar15 = (int)uVar16;
												if (iVar15 == 0) goto LAB_049b1114;
												pSVar8 = func_0x026167fc(uVar16 & 0xffffffff);
												if ((int)*(ulong *)(__this_00 + 0x18) < 1) {
													iVar17 = 0;
												}
												else {
													uVar13 = 0;
													iVar17 = 0;
													uVar16 = *(ulong *)(__this_00 + 0x18) & 0xffffffff;
													do {
														if (uVar16 <= uVar13) goto LAB_049b1140;
														lVar12 = *(long *)(__this_00 + 0x20 + uVar13 * 8);
														if ((lVar12 != 0) && (iVar1 = *(int *)(lVar12 + 0x10), iVar1 != 0)) {
															if (iVar15 - iVar17 < iVar1) {
																iVar17 = -1;
																break;
															}
															FUN_049b0c54(pSVar8,iVar17);
															uVar16 = (ulong)*(uint *)(__this_00 + 0x18);
															iVar17 = iVar1 + iVar17;
														}
														uVar13 = uVar13 + 1;
													} while ((long)uVar13 < (long)(int)uVar16);
												}
												if (iVar17 == iVar15) {
													return pSVar8;
												}
												pIVar9 = System_Array.Clone(__this_00);
												pIVar2 = string___TypeInfo;
												if (pIVar9 == null) {
													__this_00 = 0x0;
												}
												else {
													__this_00 = func_0x02600b70(pIVar9,string___TypeInfo);
													if (__this_00 == null) {
														ThrowInvalidCastException(pIVar9,pIVar2);
													}
												}
											} while( true );
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return pSVar8;
	}

	internal void <BrokerCases>b__25_7(Action<string> cb)
	{
		if (cb != null) {
			(*(code *)cb.invoke_impl)(cb.method_code,"nonce",cb.method);
			return;
		}
		ThrowNullReferenceException(this);
	}

	internal string <BrokerCases>b__25_15(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;

		bVar4 = System_String.op_Equality(fn,"wdStatus");
		if (bVar4) {
			return "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		}
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = "Banned";
		pSVar3 = "{\"ok\":false,\"code\":\"";
		pSVar2 = "\"}";
		pSVar7 = pSVar5;
		pSVar6 = "\"}";
		if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar7 = "{\"ok\":false,\"code\":\"", pSVar5 != null)) && ((pSVar5._stringLength != 0 && (pSVar6 = pSVar5, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
			pSVar6 =  func_0x026167fc(pSVar5._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
			FUN_049b0c54(pSVar6,0,pSVar3);
			FUN_049b0c54(pSVar6,pSVar3._stringLength,pSVar5);
			FUN_049b0c54(pSVar6,pSVar5._stringLength + pSVar3._stringLength,pSVar2);
			return pSVar6;
		}
		if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
			bVar4 = true;
		}
		else {
			bVar4 = false;
		}
		if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
			pSVar6 = pSVar7;
			if (bVar4) {
				pSVar6 = string.Empty;
			}
		}
		else if (!bVar4) {
			iVar1 = pSVar7._stringLength;
			pSVar5 = func_0x026167fc(pSVar6._stringLength + iVar1);
			FUN_049b0c54(pSVar5,0,pSVar7);
			FUN_049b0c54(pSVar5,iVar1,pSVar6);
			pSVar6 = pSVar5;
		}
		return pSVar6;
	}

	internal string <BrokerCases>b__25_16(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;

		bVar4 = System_String.op_Equality(fn,"wdStatus");
		if (bVar4) {
			return "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		}
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = "UpdateRequired";
		pSVar3 = "{\"ok\":false,\"code\":\"";
		pSVar2 = "\"}";
		pSVar7 = pSVar5;
		pSVar6 = "\"}";
		if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar7 = "{\"ok\":false,\"code\":\"", pSVar5 != null)) && ((pSVar5._stringLength != 0 && (pSVar6 = pSVar5, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
			pSVar6 =  func_0x026167fc(pSVar5._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
			FUN_049b0c54(pSVar6,0,pSVar3);
			FUN_049b0c54(pSVar6,pSVar3._stringLength,pSVar5);
			FUN_049b0c54(pSVar6,pSVar5._stringLength + pSVar3._stringLength,pSVar2);
			return pSVar6;
		}
		if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
			bVar4 = true;
		}
		else {
			bVar4 = false;
		}
		if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
			pSVar6 = pSVar7;
			if (bVar4) {
				pSVar6 = string.Empty;
			}
		}
		else if (!bVar4) {
			iVar1 = pSVar7._stringLength;
			pSVar5 = func_0x026167fc(pSVar6._stringLength + iVar1);
			FUN_049b0c54(pSVar5,0,pSVar7);
			FUN_049b0c54(pSVar5,iVar1,pSVar6);
			pSVar6 = pSVar5;
		}
		return pSVar6;
	}

	internal string <BrokerCases>b__25_8(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;

		bVar4 = System_String.op_Equality(fn,"wdStatus");
		if (bVar4) {
			return "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		}
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = "MetaError";
		pSVar3 = "{\"ok\":false,\"code\":\"";
		pSVar2 = "\"}";
		pSVar7 = pSVar5;
		pSVar6 = "\"}";
		if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar7 = "{\"ok\":false,\"code\":\"", pSVar5 != null)) && ((pSVar5._stringLength != 0 && (pSVar6 = pSVar5, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
			pSVar6 =  func_0x026167fc(pSVar5._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
			FUN_049b0c54(pSVar6,0,pSVar3);
			FUN_049b0c54(pSVar6,pSVar3._stringLength,pSVar5);
			FUN_049b0c54(pSVar6,pSVar5._stringLength + pSVar3._stringLength,pSVar2);
			return pSVar6;
		}
		if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
			bVar4 = true;
		}
		else {
			bVar4 = false;
		}
		if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
			pSVar6 = pSVar7;
			if (bVar4) {
				pSVar6 = string.Empty;
			}
		}
		else if (!bVar4) {
			iVar1 = pSVar7._stringLength;
			pSVar5 = func_0x026167fc(pSVar6._stringLength + iVar1);
			FUN_049b0c54(pSVar5,0,pSVar7);
			FUN_049b0c54(pSVar5,iVar1,pSVar6);
			pSVar6 = pSVar5;
		}
		return pSVar6;
	}

	internal string <BrokerCases>b__25_17(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;

		bVar4 = System_String.op_Equality(fn,"wdStatus");
		if (bVar4) {
			return "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		}
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = "BadProof";
		pSVar3 = "{\"ok\":false,\"code\":\"";
		pSVar2 = "\"}";
		pSVar7 = pSVar5;
		pSVar6 = "\"}";
		if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar7 = "{\"ok\":false,\"code\":\"", pSVar5 != null)) && ((pSVar5._stringLength != 0 && (pSVar6 = pSVar5, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
			pSVar6 =  func_0x026167fc(pSVar5._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
			FUN_049b0c54(pSVar6,0,pSVar3);
			FUN_049b0c54(pSVar6,pSVar3._stringLength,pSVar5);
			FUN_049b0c54(pSVar6,pSVar5._stringLength + pSVar3._stringLength,pSVar2);
			return pSVar6;
		}
		if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
			bVar4 = true;
		}
		else {
			bVar4 = false;
		}
		if ((pSVar6 == null) || (pSVar6._stringLength == 0)) {
			pSVar6 = pSVar7;
			if (bVar4) {
				pSVar6 = string.Empty;
			}
		}
		else if (!bVar4) {
			iVar1 = pSVar7._stringLength;
			pSVar5 = func_0x026167fc(pSVar6._stringLength + iVar1);
			FUN_049b0c54(pSVar5,0,pSVar7);
			FUN_049b0c54(pSVar5,iVar1,pSVar6);
			pSVar6 = pSVar5;
		}
		return pSVar6;
	}

	internal string <BrokerCases>b__25_10(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		bool bVar3;
		System_Array_o *__this_00;
		System_String_o *pSVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		long lVar8;
		ulong uVar9;
		System_Array_o *pSVar10;
		int iVar11;
		ulong uVar12;
		int iVar13;

		bVar3 = System_String.op_Equality(fn,"wdStatus");
		pSVar4 = "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		if (!bVar3) {
			bVar3 = System_String.op_Equality(fn,"wdBrokerLogin");
			pSVar4 = 0x0;
			if (bVar3) {
				if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = "PF_OLD";
				__this_00 = func_0x02600adc(string___TypeInfo,7);
				if (*(int *)(__this_00 + 0x18) != 0) {
					*(System_String_o **)(__this_00 + 0x20) = "{\"ok\":true,\"code\":\"Ok\",\"playFabId\":\"";
					func_0x026009b8(__this_00 + 0x20);
					if (1 < *(uint *)(__this_00 + 0x18)) {
						*(System_String_o **)(__this_00 + 0x28) = pSVar4;
						func_0x026009b8(__this_00 + 0x28,pSVar4);
						if (2 < *(uint *)(__this_00 + 0x18)) {
							*(System_String_o **)(__this_00 + 0x30) = "\",\"sessionTicket\":\"T\",\"newlyCreated\":";
							func_0x026009b8(__this_00 + 0x30);
							if (3 < *(uint *)(__this_00 + 0x18)) {
								*(System_String_o **)(__this_00 + 0x38) = "false";
								func_0x026009b8(__this_00 + 0x38);
								if (4 < *(uint *)(__this_00 + 0x18)) {
									*(System_String_o **)(__this_00 + 0x40) = ",\"unlinkLegacy\":";
									func_0x026009b8(__this_00 + 0x40);
									if (5 < *(uint *)(__this_00 + 0x18)) {
										*(System_String_o **)(__this_00 + 0x48) = "true";
										func_0x026009b8(__this_00 + 0x48);
										if (6 < *(uint *)(__this_00 + 0x18)) {
											*(System_String_o **)(__this_00 + 0x50) = "}";
											func_0x026009b8();
											do {
												if (__this_00 == null) {
													func_0x02600a20(&System_ArgumentNullException_TypeInfo);
													uVar6 = func_0x02600c80();
													uVar7 = func_0x02600a20(&"values");
													FUN_04a9ebd0(uVar6,uVar7,0);
		LAB_049b1194:
													uVar7 = func_0x02600a20(&Method_System_String_Concat__);
													FUN_02600b5c(uVar6,uVar7);
												}
												uVar9 = *(ulong *)(__this_00 + 0x18);
												if ((int)uVar9 < 2) {
													if (uVar9 != 0) {
														if ((int)uVar9 == 0) {
		LAB_049b1140:
															ThrowIndexOutOfRangeException();
														}
														if (*(System_String_o **)(__this_00 + 0x20) != null) {
															return *(System_String_o **)(__this_00 + 0x20);
														}
													}
		LAB_049b1114:
													return string.Empty;
												}
												uVar12 = 0;
												uVar9 = uVar9 & 0xffffffff;
												pSVar10 = __this_00 + 0x20;
												do {
													if (*(long *)pSVar10 != 0) {
														uVar12 = uVar12 + (long)*(int *)(*(long *)pSVar10 + 0x10);
													}
													uVar9 = uVar9 - 1;
													pSVar10 = pSVar10 + 8;
												} while (uVar9 != 0);
												if (0x7fffffff < (long)uVar12) {
													func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
													uVar6 = func_0x02600c80();
													FUN_04b72e8c(uVar6,0);
													goto LAB_049b1194;
												}
												iVar11 = (int)uVar12;
												if (iVar11 == 0) goto LAB_049b1114;
												pSVar4 = func_0x026167fc(uVar12 & 0xffffffff);
												if ((int)*(ulong *)(__this_00 + 0x18) < 1) {
													iVar13 = 0;
												}
												else {
													uVar9 = 0;
													iVar13 = 0;
													uVar12 = *(ulong *)(__this_00 + 0x18) & 0xffffffff;
													do {
														if (uVar12 <= uVar9) goto LAB_049b1140;
														lVar8 = *(long *)(__this_00 + 0x20 + uVar9 * 8);
														if ((lVar8 != 0) && (iVar1 = *(int *)(lVar8 + 0x10), iVar1 != 0)) {
															if (iVar11 - iVar13 < iVar1) {
																iVar13 = -1;
																break;
															}
															FUN_049b0c54(pSVar4,iVar13);
															uVar12 = (ulong)*(uint *)(__this_00 + 0x18);
															iVar13 = iVar1 + iVar13;
														}
														uVar9 = uVar9 + 1;
													} while ((long)uVar9 < (long)(int)uVar12);
												}
												if (iVar13 == iVar11) {
													return pSVar4;
												}
												pIVar5 = System_Array.Clone(__this_00);
												pIVar2 = string___TypeInfo;
												if (pIVar5 == null) {
													__this_00 = 0x0;
												}
												else {
													__this_00 = func_0x02600b70(pIVar5,string___TypeInfo);
													if (__this_00 == null) {
														ThrowInvalidCastException(pIVar5,pIVar2);
													}
												}
											} while( true );
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return pSVar4;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.<>c__DisplayClass18_0 // TypeDefIndex: 1433
{
	// Fields
	public bool quit; // 0x10
	public EntitlementPolicy.Verdict last; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <RunPolicy>b__0()
	{
		this.quit = true;
		return;
	}

	internal void <RunPolicy>b__1(EntitlementPolicy.Verdict v)
	{
		this.last = v;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.<>c__DisplayClass19_0 // TypeDefIndex: 1434
{
	// Fields
	public SecuritySelfTest.FakeMeta tm; // 0x10
	public bool net; // 0x18
	public EntitlementPolicy.Verdict lastV; // 0x1C

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__0()
	{
		if (this.tm != null) {
			return 3 < this.tm.calls;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__12()
	{
		return this.net;
	}

	internal void <Test>b__2(EntitlementPolicy.Verdict v)
	{
		this.lastV = v;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.<>c__DisplayClass19_1 // TypeDefIndex: 1435
{
	// Fields
	public bool d; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__14(bool ok)
	{
		this.d = true;
		return;
	}

	internal void <Test>b__15(bool ok)
	{
		this.d = true;
		return;
	}

	internal void <Test>b__16(bool ok)
	{
		this.d = true;
		return;
	}

	internal void <Test>b__17(bool ok)
	{
		this.d = true;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.<>c__DisplayClass19_2 // TypeDefIndex: 1436
{
	// Fields
	public HashSet<string> known; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__18(string id)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		int iVar4;
		System_Collections_Generic_HashSet_string__o *pSVar5;
		VirtualInvokeData *pVVar6;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		Il2CppClass *pIVar7;
		System_Int32_array *pSVar8;
		ulonglong uVar9;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar10;
		ulong uVar11;
		int *piVar12;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar13;
		Il2CppObject *pIVar14;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar15;
		uint uVar16;
		int iVar17;

		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		pSVar5 = this.known;
		if (pSVar5._buckets != null) {
			iVar4 = FUN_0469ccb8(pSVar5,id, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x20) + 0xc0) + 0xb0));
			pSVar8 = pSVar5._buckets;
			if (pSVar8 == null) {
		LAB_04698560:
				ThrowNullReferenceException();
			}
			uVar16 = (uint)pSVar8.Length;
			iVar17 = 0;
			if (uVar16 != 0) {
				iVar17 = iVar4 / (int)uVar16;
			}
			uVar2 = iVar4 - iVar17 * uVar16;
			if (uVar16 <= uVar2) {
		LAB_04698520:
				ThrowIndexOutOfRangeException();
			}
			uVar16 = pSVar8[(int)uVar2] - 1;
			if (-1 < (int)uVar16) {
				pSVar15 = pSVar5._slots;
				if (pSVar15 == null) goto LAB_04698560;
				uVar9 = pSVar15.Length;
				iVar17 = 0;
				do {
					if ((uint)uVar9 <= uVar16) goto LAB_04698520;
					if (pSVar15[uVar16].hashCode == iVar4) {
						pSVar13 = pSVar5._comparer;
						if (pSVar13 == null) goto LAB_04698560;
						pIVar7 = *(Il2CppClass **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x20);
						pIVar14 = pSVar15[uVar16].value;
						if (((pIVar7._2).field_0x6d & 1) == 0) {
							pIVar7 = func_0x025e34b4(pIVar7);
						}
						pSVar10 = pSVar13.klass;
						uVar1._0_1_ = (pSVar10._2).rank;
						uVar1._1_1_ = (pSVar10._2).minimumAlignment;
						uVar11 = (ulong)uVar1;
						if (uVar11 != 0) {
							piVar12 = &((pSVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == pIVar7) {
									pVVar6 = pSVar10.vtable + *piVar12;
									goto LAB_046984bc;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar13,pIVar7,0);
		LAB_046984bc:
						uVar11 = (*pVVar6.methodPtr)(pSVar13,pIVar14,id,pVVar6.method);
						if ((uVar11 & 1) != 0) {
							return true;
						}
						uVar9 = pSVar15.Length;
					}
					if ((int)(uint)uVar9 <= iVar17) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						__this_00 = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(__this_00,message);
						FUN_02600b5c(__this_00,pMVar3);
					}
					if ((uint)uVar9 <= uVar16) goto LAB_04698520;
					uVar16 = pSVar15[uVar16].next;
					iVar17 = iVar17 + 1;
				} while (-1 < (int)uVar16);
			}
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 1437
{
	// Fields
	public SecuritySelfTest.FakePF pf; // 0x10
	public SecuritySelfTest.FakePF pf1; // 0x18
	public bool linked; // 0x20
	public SecuritySelfTest.FakePF pf2; // 0x28
	public SecuritySelfTest.FakePF pf4; // 0x30
	public SecuritySelfTest.FakePF pf5; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <BrokerCases>b__0(BrokerLogin b)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;
		undefined1 auVar10 [16];

		auVar10._8_8_ = b;
		auVar10._0_8_ = this;
		if (this.pf == null) {
			ThrowNullReferenceException(auVar10._0_8_,auVar10._8_8_);
		}
		pSVar4 = this.pf.adopted;
		if (pSVar4 == "") {
			return true;
		}
		if (pSVar4 != null) {
			if ("" == null) {
				return false;
			}
			if (pSVar4._stringLength != ""._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &""._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <BrokerCases>b__1(BrokerLogin b)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (this.pf != null) {
			bVar3 = System_String.op_Equality(this.pf.adopted,"PF_REAL");
			if (!bVar3) {
				return false;
			}
			if (b != null) {
				pSVar4 = b._PlayFabId_k__BackingField;
				if (pSVar4 == "PF_REAL") {
					return true;
				}
				if (pSVar4 == null) {
					return false;
				}
				if ("PF_REAL" == null) {
					return false;
				}
				if (pSVar4._stringLength == "PF_REAL"._stringLength) {
					puVar1 = &pSVar4._firstChar;
					puVar2 = &"PF_REAL"._firstChar;
					lVar9 = (long)pSVar4._stringLength << 1;
					if (puVar1 != puVar2) {
						lVar5 = FUN_04b9ca54(0,0,lVar9,0);
						uVar6 = FUN_04b9ca60(lVar9,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						if (7 < uVar7) {
							lVar9 = FUN_04b9ca80(uVar6,8,0);
							while( true ) {
								uVar7 = FUN_04b9ca6c(lVar9,0);
								uVar8 = FUN_04b9ca6c(lVar5,0);
								if (uVar7 <= uVar8) {
									return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
								}
								uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
								if ((uVar7 & 1) != 0) break;
								lVar5 = FUN_04b9ca78(lVar5,8,0);
							}
							return false;
						}
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar8 < uVar7) {
							do {
								bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
								if (!bVar3) {
									return bVar3;
								}
								lVar5 = FUN_04b9ca78(lVar5,1,0);
								uVar7 = FUN_04b9ca6c(uVar6,0);
								uVar8 = FUN_04b9ca6c(lVar5,0);
							} while (uVar8 < uVar7);
							return bVar3;
						}
					}
					return true;
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	internal string <BrokerCases>b__2(string fn, Dictionary<string, object> a)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		bool bVar5;
		System_Array_o *__this_00;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		Il2CppObject *pIVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		long lVar12;
		System_String_o **ppSVar13;
		ulong uVar14;
		System_Array_o *pSVar15;
		int iVar16;
		ulong uVar17;
		int iVar18;

		bVar5 = System_String.op_Equality(fn,"wdStatus");
		if (bVar5) {
			ppSVar13 = &"{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";
		LAB_02af90f0:
			return *ppSVar13;
		}
		bVar5 = System_String.op_Equality(fn,"wdLinkServerId");
		if (bVar5) {
			bVar5 = System_String.op_Equality(this.pf1.session,"PF_OLD");
			if (bVar5) {
				this.linked = true;
				ppSVar13 = &"{\"ok\":true,\"code\":\"Linked\"}";
				goto LAB_02af90f0;
			}
			if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar13 = &"NoMetaAccount";
		}
		else {
			bVar5 = System_String.op_Equality(fn,"wdBrokerLogin");
			if (!bVar5) {
				return 0x0;
			}
			bVar5 = this.linked;
			if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = "PF_OLD";
			if (bVar5 != false) {
				__this_00 = func_0x02600adc(string___TypeInfo,7);
				if (*(int *)(__this_00 + 0x18) != 0) {
					*(System_String_o **)(__this_00 + 0x20) = "{\"ok\":true,\"code\":\"Ok\",\"playFabId\":\"";
					func_0x026009b8(__this_00 + 0x20);
					if (1 < *(uint *)(__this_00 + 0x18)) {
						*(System_String_o **)(__this_00 + 0x28) = pSVar6;
						func_0x026009b8(__this_00 + 0x28,pSVar6);
						if (2 < *(uint *)(__this_00 + 0x18)) {
							*(System_String_o **)(__this_00 + 0x30) = "\",\"sessionTicket\":\"T\",\"newlyCreated\":";
							func_0x026009b8(__this_00 + 0x30);
							if (3 < *(uint *)(__this_00 + 0x18)) {
								*(System_String_o **)(__this_00 + 0x38) = "false";
								func_0x026009b8(__this_00 + 0x38);
								if (4 < *(uint *)(__this_00 + 0x18)) {
									*(System_String_o **)(__this_00 + 0x40) = ",\"unlinkLegacy\":";
									func_0x026009b8(__this_00 + 0x40);
									if (5 < *(uint *)(__this_00 + 0x18)) {
										*(System_String_o **)(__this_00 + 0x48) = "false";
										func_0x026009b8(__this_00 + 0x48);
										if (6 < *(uint *)(__this_00 + 0x18)) {
											*(System_String_o **)(__this_00 + 0x50) = "}";
											func_0x026009b8();
											do {
												if (__this_00 == null) {
													func_0x02600a20(&System_ArgumentNullException_TypeInfo);
													uVar10 = func_0x02600c80();
													uVar11 = func_0x02600a20(&"values");
													FUN_04a9ebd0(uVar10,uVar11,0);
		LAB_049b1194:
													uVar11 = func_0x02600a20(&Method_System_String_Concat__);
													FUN_02600b5c(uVar10,uVar11);
												}
												uVar14 = *(ulong *)(__this_00 + 0x18);
												if ((int)uVar14 < 2) {
													if (uVar14 != 0) {
														if ((int)uVar14 == 0) {
		LAB_049b1140:
															ThrowIndexOutOfRangeException();
														}
														if (*(System_String_o **)(__this_00 + 0x20) != null) {
															return *(System_String_o **)(__this_00 + 0x20);
														}
													}
		LAB_049b1114:
													return string.Empty;
												}
												uVar17 = 0;
												uVar14 = uVar14 & 0xffffffff;
												pSVar15 = __this_00 + 0x20;
												do {
													if (*(long *)pSVar15 != 0) {
														uVar17 = uVar17 + (long)*(int *)(*(long *)pSVar15 + 0x10);
													}
													uVar14 = uVar14 - 1;
													pSVar15 = pSVar15 + 8;
												} while (uVar14 != 0);
												if (0x7fffffff < (long)uVar17) {
													func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
													uVar10 = func_0x02600c80();
													FUN_04b72e8c(uVar10,0);
													goto LAB_049b1194;
												}
												iVar16 = (int)uVar17;
												if (iVar16 == 0) goto LAB_049b1114;
												pSVar6 = func_0x026167fc(uVar17 & 0xffffffff);
												if ((int)*(ulong *)(__this_00 + 0x18) < 1) {
													iVar18 = 0;
												}
												else {
													uVar14 = 0;
													iVar18 = 0;
													uVar17 = *(ulong *)(__this_00 + 0x18) & 0xffffffff;
													do {
														if (uVar17 <= uVar14) goto LAB_049b1140;
														lVar12 = *(long *)(__this_00 + 0x20 + uVar14 * 8);
														if ((lVar12 != 0) && (iVar1 = *(int *)(lVar12 + 0x10), iVar1 != 0)) {
															if (iVar16 - iVar18 < iVar1) {
																iVar18 = -1;
																break;
															}
															FUN_049b0c54(pSVar6,iVar18);
															uVar17 = (ulong)*(uint *)(__this_00 + 0x18);
															iVar18 = iVar1 + iVar18;
														}
														uVar14 = uVar14 + 1;
													} while ((long)uVar14 < (long)(int)uVar17);
												}
												if (iVar18 == iVar16) {
													return pSVar6;
												}
												pIVar9 = System_Array.Clone(__this_00);
												pIVar2 = string___TypeInfo;
												if (pIVar9 == null) {
													__this_00 = 0x0;
												}
												else {
													__this_00 = func_0x02600b70(pIVar9,string___TypeInfo);
													if (__this_00 == null) {
														ThrowInvalidCastException(pIVar9,pIVar2);
													}
												}
											} while( true );
										}
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
			ppSVar13 = &"NeedLegacyCheck";
		}
		pSVar6 = *ppSVar13;
		pSVar4 = "{\"ok\":false,\"code\":\"";
		pSVar3 = "\"}";
		pSVar8 = pSVar6;
		pSVar7 = "\"}";
		if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar8 = "{\"ok\":false,\"code\":\"", pSVar6 != null)) && ((pSVar6._stringLength != 0 && (pSVar7 = pSVar6, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
			pSVar7 =  func_0x026167fc(pSVar6._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
			FUN_049b0c54(pSVar7,0,pSVar4);
			FUN_049b0c54(pSVar7,pSVar4._stringLength,pSVar6);
			FUN_049b0c54(pSVar7,pSVar6._stringLength + pSVar4._stringLength,pSVar3);
			return pSVar7;
		}
		if ((pSVar8 == null) || (pSVar8._stringLength == 0)) {
			bVar5 = true;
		}
		else {
			bVar5 = false;
		}
		if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
			pSVar7 = pSVar8;
			if (bVar5) {
				pSVar7 = string.Empty;
			}
		}
		else if (!bVar5) {
			iVar16 = pSVar8._stringLength;
			pSVar6 = func_0x026167fc(pSVar7._stringLength + iVar16);
			FUN_049b0c54(pSVar6,0,pSVar8);
			FUN_049b0c54(pSVar6,iVar16,pSVar7);
			pSVar7 = pSVar6;
		}
		return pSVar7;
	}

	internal bool <BrokerCases>b__3(BrokerLogin b)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_string__string__o *__this_00;

		if (this.pf1 != null) {
			bVar1 = System_String.op_Equality(this.pf1.adopted,"PF_OLD");
			if (bVar1) {
				if ((this.pf1 == null) || (__this_00 = this.pf1.accounts, __this_00 == null)) goto LAB_02af92b4;
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(__this_00, "meta_777_new",  Method_System_Collections_Generic_Dictionary<string,_string>_ContainsKey__);
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02af92b4:
		ThrowNullReferenceException();
	}

	internal bool <BrokerCases>b__5(BrokerLogin b)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_string__string__o *__this_00;

		if (this.pf2 != null) {
			bVar1 = System_String.op_Equality(this.pf2.adopted,"PF_NEW");
			if (bVar1) {
				if (b == null) goto LAB_02af9378;
				bVar1 = false;
				if (b._NewlyCreated_k__BackingField != false) {
					if ((this.pf2 == null) || (__this_00 = this.pf2.accounts, __this_00 == null)) goto LAB_02af9378;
					bVar1 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(__this_00, "meta_777",  Method_System_Collections_Generic_Dictionary<string,_string>_ContainsKey__);
					bVar1 = !bVar1;
				}
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02af9378:
		ThrowNullReferenceException();
	}

	internal bool <BrokerCases>b__9(BrokerLogin b)
	{
		bool bVar1;
		int iVar2;
		System_Collections_Generic_Dictionary_string__string__o *__this_00;

		if (b != null) {
			bVar1 = System_String.op_Equality(b._PlayFabId_k__BackingField,"PF_OLD");
			if (bVar1) {
				if ((this.pf4 == null) || (__this_00 = this.pf4.accounts, __this_00 == null)) goto LAB_02af9414;
				iVar2 = System_Collections_Generic_Dictionary<object,_object>.get_Count(__this_00,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Count__);
				bVar1 = iVar2 == 2;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02af9414:
		ThrowNullReferenceException();
	}

	internal bool <BrokerCases>b__11(BrokerLogin b)
	{
		if (this.pf5 != null) {
			return this.pf5.unlinks == 1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class SecuritySelfTest.<Broker>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1438
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SecuritySelfTest.FakePF pf; // 0x20
	public SecuritySelfTest <>4__this; // 0x28
	public BrokerLogin.Result expect; // 0x30
	public Func<BrokerLogin, bool> extra; // 0x38
	public string name; // 0x40
	private BrokerLogin <bl>5__2; // 0x48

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
		byte bVar1;
		System_Action_Action_string___o **ppSVar2;
		Wardraft_Backend_BrokerLogin_o *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x3;
		System_Func_BrokerLogin__bool__o *pSVar8;
		Wardraft_Dev_SecuritySelfTest_FakePF_o *t;
		Wardraft_Backend_BrokerLogin_o **ppWVar9;
		Wardraft_Dev_SecuritySelfTest_o *__this_00;
		System_Action_Action_string___o *getProof;
		Wardraft_Dev_SecuritySelfTest___c_o *object;
		System_String_o *pSVar10;
		int iStack_38;
		int iStack_34;

		if (this.__1__state == 1) {
			pWVar3 = this._bl_5__2;
			__this_00 = this.__4__this;
			this.__1__state = -1;
			if (pWVar3 != null) {
				if (pWVar3._Outcome_k__BackingField == this.expect) {
					pSVar8 = this.extra;
					if (pSVar8 == null) {
						bVar1 = 1;
					}
					else {
						bVar1 = (*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pWVar3,pSVar8.method);
					}
				}
				else {
					bVar1 = 0;
				}
				args = func_0x02600adc(object___TypeInfo,4);
				if (args != null) {
					pSVar10 = this.name;
					if ((pSVar10 != null) && (lVar5 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02af97ac;
					if ((int)args.Length == 0) goto LAB_02af97a8;
					args[0] = pSVar10;
					func_0x026009b8(args.m_Items,pSVar10);
					if (this._bl_5__2 == null) goto LAB_02af97a4;
					iStack_34 = this._bl_5__2._Outcome_k__BackingField;
					pIVar6 =  func_0x02600b74(Wardraft_Backend_BrokerLogin_Result_TypeInfo,&iStack_34);
					if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02af97ac:
						uVar7 = func_0x02600cac();
						FUN_02600b5c(uVar7,0);
					}
					if (1 < (uint)args.Length) {
						args[1] = pIVar6;
						func_0x026009b8(args.m_Items + 1,pIVar6);
						iStack_38 = this.expect;
						pIVar6 =  func_0x02600b74(Wardraft_Backend_BrokerLogin_Result_TypeInfo,&iStack_38);
						if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02af97ac;
						if (2 < (uint)args.Length) {
							args[2] = pIVar6;
							func_0x026009b8(args.m_Items + 2,pIVar6);
							if (this._bl_5__2 != null) {
								pSVar10 = this._bl_5__2._Trace_k__BackingField;
								if ((pSVar10 != null) && (lVar5 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02af97ac;
								if ((uint)args.Length < 4) goto LAB_02af97a8;
								args[3] = pSVar10;
								func_0x026009b8(args.m_Items + 3,pSVar10);
								pSVar10 = System_String.Format("broker {0}: {1} (want {2}) [{3}]",args);
								if (__this_00 != null) {
									Wardraft_Dev_SecuritySelfTest.Check(__this_00,(bool)(bVar1 & 1),pSVar10,in_x3);
									return false;
								}
							}
							goto LAB_02af97a4;
						}
					}
		LAB_02af97a8:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			t = this.pf;
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo,method);
				method = extraout_x1_00;
			}
			getProof = Wardraft_Dev_SecuritySelfTest_<>c.__9__21_0;
			if (getProof == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo,method);
				}
				object = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				getProof =  func_0x02600c80(System_Action<Action<string>>_TypeInfo);
				System_Action<object>.ctor(getProof,object, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<Broker>b__21_0__, 0x0);
				ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__21_0;
				*ppSVar2 = getProof;
				func_0x026009b8(ppSVar2,getProof);
			}
			pWVar3 =  func_0x02600c80(Wardraft_Backend_BrokerLogin_TypeInfo);
			Wardraft_Backend_BrokerLogin.ctor(pWVar3,t,getProof,"777",0x25);
			ppWVar9 = &this._bl_5__2;
			*ppWVar9 = pWVar3;
			func_0x026009b8(ppWVar9,pWVar3);
			if (*ppWVar9 != null) {
				pSVar4 = Wardraft_Backend_BrokerLogin.Run(*ppWVar9);
				this.__2__current = pSVar4;
				func_0x026009b8(&this.__2__current,pSVar4);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_02af97a4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SecuritySelfTest_<Broker>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class SecuritySelfTest.<BrokerCases>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1439
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SecuritySelfTest <>4__this; // 0x20
	private SecuritySelfTest.<>c__DisplayClass25_0 <>8__1; // 0x28
	private SecuritySelfTest.FakePF <pf3>5__2; // 0x30
	private BrokerLogin <bl>5__3; // 0x38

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
		System_Func_string__Dictionary_string__object___string__o **ppSVar2;
		Wardraft_Backend_IBrokerTransport_o *t;
		System_Action_Action_string___o **ppSVar3;
		System_Collections_Generic_Dictionary_string__string__o *pSVar4;
		System_Func_BrokerLogin__bool__o *pSVar5;
		System_Collections_IEnumerator_o *pSVar6;
		Il2CppObject *arg0;
		System_String_o *what;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		int iVar7;
		Wardraft_Backend_BrokerLogin_o *pWVar8;
		Wardraft_Dev_SecuritySelfTest_FakePF_o *pWVar9;
		Wardraft_Dev_SecuritySelfTest_o *__this_00;
		Wardraft_Backend_BrokerLogin_o **ppWVar10;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass25_0_o **ppWVar11;
		System_Action_Action_string___o *getProof;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass25_0_o *pWVar12;
		Wardraft_Dev_SecuritySelfTest_FakePF_o **ppWVar13;
		System_Func_string__Dictionary_string__object___string__o *pSVar14;
		Wardraft_Dev_SecuritySelfTest___c_o *pWVar15;
		undefined1 auVar16 [16];
		int iStack_44;

		bVar1 = false;
		if ((uint)this.__1__state < 0xd) {
			__this_00 = this.__4__this;
			iVar7 = -1;
			bVar1 = false;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				pWVar12 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_TypeInfo,method);
				System_Object.ctor(pWVar12);
				ppWVar11 = &this.__8__1;
				*ppWVar11 = pWVar12;
				func_0x026009b8(ppWVar11,pWVar12);
				UnityEngine_PlayerPrefs.DeleteKey("wd_inst_id");
				pWVar12 = *ppWVar11;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_12;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_12__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_12;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) {
		code_r0x02afab00:
					ThrowNullReferenceException();
				}
				pWVar9.server = pSVar14;
				func_0x026009b8(&pWVar9.server,pSVar14);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if ((*ppWVar11 == null) || (__this_00 == null)) goto code_r0x02afab00;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"old server (v2, not uploaded)",(*ppWVar11).pf,0, 0x0,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				iVar7 = 1;
				bVar1 = true;
				break;
			case 1:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if (pWVar9 == null) goto code_r0x02afab00;
				pWVar9.switchValue = "";
				func_0x026009b8();
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_13;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_13__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_13;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				pWVar9.server = pSVar14;
				func_0x026009b8(&pWVar9.server,pSVar14);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar9 = pWVar12.pf;
				pSVar5 =  func_0x02600c80(System_Func<BrokerLogin,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar5,pWVar12, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_<BrokerCases>b__0__, 0x0);
				if (__this_00 == null) goto code_r0x02afab00;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"v3 server, switch OFF",pWVar9,0,pSVar5,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar1 = true;
				iVar7 = 2;
				break;
			case 2:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_14;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_14__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_14;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				pWVar9.server = pSVar14;
				func_0x026009b8(&pWVar9.server,pSVar14);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar9 = pWVar12.pf;
				pSVar5 =  func_0x02600c80(System_Func<BrokerLogin,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar5,pWVar12, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_<BrokerCases>b__1__, 0x0);
				if (__this_00 == null) goto code_r0x02afab00;
				bVar1 = true;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"returning player",pWVar9,1,pSVar5,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				iVar7 = 3;
				break;
			case 3:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if (((this.__8__1 == null) || (pWVar9 = this.__8__1.pf, pWVar9 == null)) || (pSVar4 = pWVar9.accounts, pSVar4 == null)) goto code_r0x02afab00;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar4, "meta_777","PF_OLD",  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar12.pf1 = pWVar12.pf;
				pWVar12.linked = false;
				func_0x026009b8();
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar9 = pWVar12.pf;
				pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
				System_Func<object,_object,_object>.ctor(pSVar14,pWVar12, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_<BrokerCases>b__2__, 0x0);
				if (pWVar9 == null) goto code_r0x02afab00;
				ppSVar2 = &pWVar9.server;
				*ppSVar2 = pSVar14;
				func_0x026009b8(ppSVar2,pSVar14);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar9 = pWVar12.pf;
				pSVar5 =  func_0x02600c80(System_Func<BrokerLogin,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar5,pWVar12, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_<BrokerCases>b__3__, 0x0);
				if (__this_00 == null) goto code_r0x02afab00;
				bVar1 = true;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"existing meta_ player (first v37 boot = link, same account)",pWVar9,1,pSVar5,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				iVar7 = 4;
				break;
			case 4:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar12.pf2 = pWVar12.pf;
				func_0x026009b8();
				if (this.__8__1 == null) goto code_r0x02afab00;
				pWVar9 = this.__8__1.pf;
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_4;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_4__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_4;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				ppSVar2 = &pWVar9.server;
				*ppSVar2 = pSVar14;
				func_0x026009b8(ppSVar2,pSVar14);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar9 = pWVar12.pf;
				pSVar5 =  func_0x02600c80(System_Func<BrokerLogin,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar5,pWVar12, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_<BrokerCases>b__5__, 0x0);
				if (__this_00 == null) goto code_r0x02afab00;
				bVar1 = true;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"new player (no legacy account)",pWVar9,1,pSVar5,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				iVar7 = 5;
				break;
			case 5:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if (this.__8__1 == null) goto code_r0x02afab00;
				ppWVar13 = &this._pf3_5__2;
				*ppWVar13 = this.__8__1.pf;
				func_0x026009b8(ppWVar13);
				if (this.__8__1 == null) goto code_r0x02afab00;
				pWVar9 = this.__8__1.pf;
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_6;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_6__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_6;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				ppSVar2 = &pWVar9.server;
				*ppSVar2 = pSVar14;
				func_0x026009b8(ppSVar2,pSVar14);
				pWVar9 = *ppWVar13;
				t =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_NetFailOnLegacy_TypeInfo);
				System_Object.ctor(t);
				*(Wardraft_Dev_SecuritySelfTest_FakePF_o **)&t.field_0x10 = pWVar9;
				func_0x026009b8(&t.field_0x10,pWVar9);
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				getProof = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_7;
				if (getProof == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					getProof =  func_0x02600c80(System_Action<Action<string>>_TypeInfo);
					System_Action<object>.ctor(getProof,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_7__, 0x0);
					ppSVar3 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_7;
					*ppSVar3 = getProof;
					func_0x026009b8(ppSVar3,getProof);
				}
				pWVar8 =  func_0x02600c80(Wardraft_Backend_BrokerLogin_TypeInfo);
				Wardraft_Backend_BrokerLogin.ctor(pWVar8,t,getProof,"777",0x25);
				ppWVar10 = &this._bl_5__3;
				*ppWVar10 = pWVar8;
				func_0x026009b8(ppWVar10,pWVar8);
				if (*ppWVar10 == null) goto code_r0x02afab00;
				pSVar6 = Wardraft_Backend_BrokerLogin.Run(*ppWVar10);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar1 = true;
				iVar7 = 6;
				break;
			case 6:
				pWVar8 = this._bl_5__3;
				this.__1__state = -1;
				if (pWVar8 == null) goto code_r0x02afab00;
				if (pWVar8._Outcome_k__BackingField == 3) {
					if (this._pf3_5__2 == null) goto code_r0x02afab00;
					bVar1 = System_String.op_Equality(this._pf3_5__2.adopted,"");
					pWVar8 = this._bl_5__3;
					if (pWVar8 == null) goto code_r0x02afab00;
				}
				else {
					bVar1 = false;
				}
				iStack_44 = pWVar8._Outcome_k__BackingField;
				arg0 =  func_0x02600b74(Wardraft_Backend_BrokerLogin_Result_TypeInfo,&iStack_44);
				if (this._bl_5__3 == null) goto code_r0x02afab00;
				method_00 = 0x0;
				what = System_String.Format("broker legacy check with a network error: Offline, no second account ({0}) [{1}]",arg0, this._bl_5__3._Trace_k__BackingField);
				if (__this_00 == null) goto code_r0x02afab00;
				Wardraft_Dev_SecuritySelfTest.Check(__this_00,bVar1,what,method_00);
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_15;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_15__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_15;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				pWVar9.server = pSVar14;
				func_0x026009b8(&pWVar9.server,pSVar14);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if (this.__8__1 == null) goto code_r0x02afab00;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"banned Meta id",this.__8__1.pf,4, 0x0,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar1 = true;
				iVar7 = 7;
				break;
			case 7:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_16;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_16__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_16;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				pWVar9.server = pSVar14;
				func_0x026009b8(&pWVar9.server,pSVar14);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if ((this.__8__1 == null) || (__this_00 == null)) goto code_r0x02afab00;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"update required",this.__8__1.pf,5, 0x0,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar1 = true;
				iVar7 = 8;
				break;
			case 8:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if (((this.__8__1 == null) || (pWVar9 = this.__8__1.pf, pWVar9 == null)) || (pSVar4 = pWVar9.accounts, pSVar4 == null)) goto code_r0x02afab00;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar4, "meta_777","PF_OLD",  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
				if (this.__8__1 == null) goto code_r0x02afab00;
				pWVar9 = this.__8__1.pf;
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_8;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_8__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_8;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				ppSVar2 = &pWVar9.server;
				*ppSVar2 = pSVar14;
				func_0x026009b8(ppSVar2,pSVar14);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar12.pf4 = pWVar12.pf;
				func_0x026009b8();
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar9 = pWVar12.pf;
				pSVar5 =  func_0x02600c80(System_Func<BrokerLogin,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar5,pWVar12, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_<BrokerCases>b__9__, 0x0);
				if (__this_00 == null) goto code_r0x02afab00;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"Meta down (phase 1): the legacy session, never a new account",pWVar9,2,pSVar5,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar1 = true;
				iVar7 = 9;
				break;
			case 9:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_17;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_17__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_17;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				pWVar9.server = pSVar14;
				func_0x026009b8(&pWVar9.server,pSVar14);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if ((this.__8__1 == null) || (__this_00 == null)) goto code_r0x02afab00;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"bad proof: no account this boot",this.__8__1.pf,3, 0x0,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar1 = true;
				iVar7 = 10;
				break;
			case 10:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if (pWVar12 == null) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if (((this.__8__1 == null) || (pWVar9 = this.__8__1.pf, pWVar9 == null)) || (pSVar4 = pWVar9.accounts, pSVar4 == null)) goto code_r0x02afab00;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar4, "meta_777","PF_OLD",  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar12.pf5 = pWVar12.pf;
				func_0x026009b8();
				if (this.__8__1 == null) goto code_r0x02afab00;
				pWVar9 = this.__8__1.pf;
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar14 = Wardraft_Dev_SecuritySelfTest_<>c.__9__25_10;
				if (pSVar14 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar15 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar14 =  func_0x02600c80(System_Func<string,_Dictionary<string,_object>,_string>_TypeInfo);
					System_Func<object,_object,_object>.ctor(pSVar14,pWVar15, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<BrokerCases>b__25_10__, 0x0);
					ppSVar2 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__25_10;
					*ppSVar2 = pSVar14;
					func_0x026009b8(ppSVar2,pSVar14);
				}
				if (pWVar9 == null) goto code_r0x02afab00;
				ppSVar2 = &pWVar9.server;
				*ppSVar2 = pSVar14;
				func_0x026009b8(ppSVar2,pSVar14);
				pWVar12 = this.__8__1;
				if (pWVar12 == null) goto code_r0x02afab00;
				pWVar9 = pWVar12.pf;
				pSVar5 =  func_0x02600c80(System_Func<BrokerLogin,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(pSVar5,pWVar12, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass25_0_<BrokerCases>b__11__, 0x0);
				if (__this_00 == null) goto code_r0x02afab00;
				bVar1 = true;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"phase 2: the legacy client id unlinked once",pWVar9,1,pSVar5,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				iVar7 = 0xb;
				break;
			case 0xb:
				this.__1__state = -1;
				pWVar12 = this.__8__1;
				auVar16 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakePF_TypeInfo,method);
				pWVar9 = auVar16._0_8_;
				Wardraft_Dev_SecuritySelfTest_FakePF.ctor(pWVar9,auVar16._8_8_);
				if ((pWVar9 == null) || (pWVar9.offline = true, pWVar12 == null)) goto code_r0x02afab00;
				ppWVar13 = &pWVar12.pf;
				*ppWVar13 = pWVar9;
				func_0x026009b8(ppWVar13,pWVar9);
				if ((this.__8__1 == null) || (__this_00 == null)) goto code_r0x02afab00;
				pSVar6 = Wardraft_Dev_SecuritySelfTest.Broker(__this_00,"no internet",this.__8__1.pf,3, 0x0,in_x5);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar1 = true;
				iVar7 = 0xc;
			}
			this.__1__state = iVar7;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SecuritySelfTest_<BrokerCases>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class SecuritySelfTest.<RunPolicy>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1440
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SecuritySelfTest.FakeMeta meta; // 0x20
	public SecuritySelfTest <>4__this; // 0x28
	public SecuritySelfTest.FakeProbe probe; // 0x30
	public float maxSeconds; // 0x38
	private SecuritySelfTest.<>c__DisplayClass18_0 <>8__1; // 0x40
	public EntitlementPolicy.Verdict expect; // 0x48
	public Func<bool> extra; // 0x50
	public string name; // 0x58
	private Coroutine <co>5__2; // 0x60
	private float <until>5__3; // 0x68
	private float <q>5__4; // 0x6C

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
		byte bVar2;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass18_0_o *pWVar3;
		UnityEngine_MonoBehaviour_o **ppUVar4;
		System_Action_o *__this_00;
		System_Action_o **ppSVar5;
		System_Collections_IEnumerator_o *routine;
		UnityEngine_Coroutine_o *pUVar6;
		System_Object_array *args;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		System_Action_T__o *in_x3;
		System_Func_bool__o *pSVar10;
		Wardraft_Dev_SecuritySelfTest_o *__this_01;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass18_0_o **ppWVar11;
		Wardraft_Dev_SecuritySelfTest_FakeMeta_o *src;
		Wardraft_Dev_SecuritySelfTest_FakeProbe_o *probe;
		Wardraft_Backend_BackendBoot_o *__this_02;
		System_String_o *pSVar12;
		float fVar13;
		undefined1 auStack_58 [4];
		int iStack_54;
		int iStack_48;
		int iStack_44;

		iVar1 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
		LAB_02afae44:
			if (this.__8__1 == null) goto LAB_02afb118;
			if ((this.__8__1.quit == false) && (fVar13 = UnityEngine_Time.get_realtimeSinceStartup(), fVar13 < this._q_5__4)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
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
				pWVar3 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass18_0_TypeInfo,method);
				System_Object.ctor(pWVar3);
				ppWVar11 = &this.__8__1;
				*ppWVar11 = pWVar3;
				func_0x026009b8(ppWVar11,pWVar3);
				if (this.meta == null) goto LAB_02afb118;
				ppUVar4 = &this.meta.host;
				*ppUVar4 = __this_01;
				func_0x026009b8(ppUVar4,__this_01);
				pWVar3 = *ppWVar11;
				if (pWVar3 == null) goto LAB_02afb118;
				pWVar3.quit = false;
				__this_00 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_00,pWVar3, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass18_0_<RunPolicy>b__0__);
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar5 = &Wardraft_Backend_BackendBoot.TestQuitHook;
				*ppSVar5 = __this_00;
				func_0x026009b8(ppSVar5,__this_00);
				if (*ppWVar11 == null) goto LAB_02afb118;
				(*ppWVar11).last = 0;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				src = this.meta;
				probe = this.probe;
				pWVar3 = this.__8__1;
				__this_02 = Wardraft_Backend_BackendBoot._Instance_k__BackingField;
				in_x3 =  func_0x02600c80(System_Action<EntitlementPolicy_Verdict>_TypeInfo);
				System_Action<Int32Enum>.ctor(in_x3,pWVar3, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass18_0_<RunPolicy>b__1__, 0x0);
				if ((__this_02 == null) || (routine = Wardraft_Backend_BackendBoot.RunEntitlement(__this_02,src, probe, in_x3), __this_01 == null)) goto LAB_02afb118;
				pUVar6 = UnityEngine_MonoBehaviour.StartCoroutine(__this_01,routine);
				this._co_5__2 = pUVar6;
				func_0x026009b8(&this._co_5__2,pUVar6);
				fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__3 = fVar13 + this.maxSeconds;
			}
			fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
			pWVar3 = this.__8__1;
			if (this._until_5__3 <= fVar13) {
				if (pWVar3 == null) goto LAB_02afb118;
			}
			else {
				if (pWVar3 == null) goto LAB_02afb118;
				iVar1 = pWVar3.last;
				if (((iVar1 != 1) && (iVar1 != 4)) && ((iVar1 != 2 || (this.expect != 2)))) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			if (pWVar3.last == 4) {
				fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
				this._q_5__4 = fVar13 + 1.0;
				goto LAB_02afae44;
			}
		}
		if (__this_01 != null) {
			UnityEngine_MonoBehaviour.StopCoroutine(__this_01,this._co_5__2);
			pWVar3 = this.__8__1;
			if (pWVar3 != null) {
				if ((pWVar3.last == this.expect) && (pWVar3.quit != false || pWVar3.last != 4)) {
					pSVar10 = this.extra;
					if (pSVar10 == null) {
						bVar2 = 1;
					}
					else {
						bVar2 = (*(code *)pSVar10.invoke_impl)(pSVar10.method_code,pSVar10.method);
					}
				}
				else {
					bVar2 = 0;
				}
				args = func_0x02600adc(object___TypeInfo,5);
				if (args != null) {
					pSVar12 = this.name;
					if ((pSVar12 != null) && (lVar7 = func_0x02600b70(pSVar12,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02afb120;
					if ((int)args.Length == 0) goto LAB_02afb11c;
					args[0] = pSVar12;
					func_0x026009b8(args.m_Items,pSVar12);
					if (this.__8__1 == null) goto LAB_02afb118;
					iStack_44 = this.__8__1.last;
					pIVar8 =  func_0x02600b74(Wardraft_Backend_EntitlementPolicy_Verdict_TypeInfo,&iStack_44);
					if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02afb120:
						uVar9 = func_0x02600cac();
						FUN_02600b5c(uVar9,0);
					}
					if (1 < (uint)args.Length) {
						args[1] = pIVar8;
						func_0x026009b8(args.m_Items + 1,pIVar8);
						iStack_48 = this.expect;
						pIVar8 =  func_0x02600b74(Wardraft_Backend_EntitlementPolicy_Verdict_TypeInfo,&iStack_48);
						if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02afb120;
						if (2 < (uint)args.Length) {
							args[2] = pIVar8;
							func_0x026009b8(args.m_Items + 2,pIVar8);
							if (this.meta == null) goto LAB_02afb118;
							iStack_54 = this.meta.calls;
							pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_54);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02afb120;
							if (3 < (uint)args.Length) {
								args[3] = pIVar8;
								func_0x026009b8(args.m_Items + 3,pIVar8);
								if (this.__8__1 == null) goto LAB_02afb118;
								auStack_58[0] = this.__8__1.quit;
								pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_58);
								if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02afb120;
								if (4 < (uint)args.Length) {
									args[4] = pIVar8;
									func_0x026009b8(args.m_Items + 4,pIVar8);
									pSVar12 = System_String.Format("S1 {0}: {1} (expected {2}), Meta asked {3}x, quit={4}",args);
									Wardraft_Dev_SecuritySelfTest.Check(__this_01,(bool)(bVar2 & 1),pSVar12,in_x3);
									Wardraft_Backend_BackendNotice.Hide();
									if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									ppSVar5 = &Wardraft_Backend_BackendBoot.TestQuitHook;
									*ppSVar5 = 0x0;
									func_0x026009b8(ppSVar5,0);
									return false;
								}
							}
						}
					}
		LAB_02afb11c:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_02afb118:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SecuritySelfTest_<RunPolicy>d__18_System_Collections_IEnumerator_Reset__);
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
private sealed class SecuritySelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1441
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SecuritySelfTest <>4__this; // 0x20
	private SecuritySelfTest.<>c__DisplayClass19_0 <>8__1; // 0x28
	private SecuritySelfTest.<>c__DisplayClass19_1 <>8__2; // 0x30
	private string[] <sKeys>5__2; // 0x38
	private string[] <iKeys>5__3; // 0x40
	private Dictionary<string, string> <saved>5__4; // 0x48
	private Dictionary<string, int> <savedInt>5__5; // 0x50
	private float <scaleWas>5__6; // 0x58
	private Nullable<bool> <entitledWas>5__7; // 0x5C
	private CloudSave <snapSave>5__8; // 0x60
	private SecuritySelfTest.FakeProbe <probe>5__9; // 0x68
	private Coroutine <co>5__10; // 0x70
	private float <u>5__11; // 0x78
	private bool <wasOffline>5__12; // 0x7C
	private LocalSaveService <svcC>5__13; // 0x80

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
		System_Nullable_bool__o entitled;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		System_Collections_Generic_Dictionary_string__string__o *pSVar8;
		System_Collections_Generic_Dictionary_string__int__o *pSVar9;
		Wardraft_Backend_BackendBoot_c *pWVar10;
		Wardraft_Backend_EntitlementPolicy_o *pWVar11;
		System_Func_int__ValueTuple_bool__bool__string__float___o **ppSVar12;
		System_String_o *pSVar13;
		Il2CppObject *pIVar14;
		System_Func_bool__o **ppSVar15;
		Wardraft_Dev_SecuritySelfTest_FakeMeta_o *pWVar16;
		System_Func_bool__o *pSVar17;
		Wardraft_Backend_IEntitlementSource_o *src;
		System_Action_T__o *__this_00;
		UnityEngine_Coroutine_o *pUVar18;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		Wardraft_Backend_SaveSync_o *pWVar19;
		System_Action_bool__o *pSVar20;
		Wardraft_Backend_CloudSave_o *pWVar21;
		Photon_Realtime_AuthenticationValues_o *pPVar22;
		Photon_Realtime_AuthenticationValues_o *pPVar23;
		Il2CppClass *__this_01;
		System_Func_string__bool__o *__this_02;
		System_Func_string__bool__o **ppSVar24;
		Wardraft_Cosmetics_CosmeticCode_o *pWVar25;
		System_Collections_IEnumerator_o *pSVar26;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *pMVar27;
		MethodInfo *in_x6;
		ulong uVar28;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass19_0_o *pWVar29;
		Wardraft_Backend_PhotonTickets_StaticFields *pWVar30;
		Wardraft_Dev_SecuritySelfTest_o *__this_03;
		System_String_o **ppSVar31;
		System_Text_StringBuilder_o *pSVar32;
		System_Text_StringBuilder_o **ppSVar33;
		System_Collections_Generic_Dictionary_string__int__o **ppSVar34;
		System_String_o *pSVar35;
		Wardraft_Dev_SecuritySelfTest_FakeMeta_o **ppWVar36;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass19_0_o **ppWVar37;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass19_1_o **ppWVar38;
		System_String_array *pSVar39;
		System_Func_string__bool__o *pSVar40;
		Wardraft_Dev_SecuritySelfTest_FakeProbe_o *pWVar41;
		Wardraft_Backend_LocalSaveService_o *pWVar42;
		Wardraft_Backend_LocalSaveService_o **ppWVar43;
		System_String_array **ppSVar44;
		System_String_array *pSVar45;
		System_Func_int__ValueTuple_bool__bool__string__float___o *pSVar46;
		Wardraft_Backend_BackendBoot_o *__this_04;
		Wardraft_Dev_SecuritySelfTest___c__DisplayClass19_1_o *pWVar47;
		System_Collections_Generic_Dictionary_string__string__o **ppSVar48;
		ulong uVar49;
		Wardraft_Dev_SecuritySelfTest___c_o *pWVar50;
		float fVar51;
		undefined1 auVar52 [16];
		undefined1 auStack_74 [4];
		int iStack_68;
		undefined1 auStack_64 [4];

		if (0xf < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			Wardraft_Dev_SecuritySelfTest._Running_k__BackingField = true;
			if (__this_03 == null) break;
			__this_03.fails = 0;
			pSVar32 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
			System_Text_StringBuilder.ctor(pSVar32,"=== Security self-test (security_1128) ===\n");
			ppSVar33 = &__this_03.r;
			*ppSVar33 = pSVar32;
			func_0x026009b8(ppSVar33,pSVar32);
			pSVar45 = func_0x02600adc(string___TypeInfo,4);
			if (pSVar45 == null) break;
			if ((int)pSVar45.Length != 0) {
				pSVar45[0] = "wd_save_base";
				func_0x026009b8(pSVar45.m_Items);
				if (1 < (uint)pSVar45.Length) {
					pSVar45[1] = "wd_save_owner";
					func_0x026009b8(pSVar45.m_Items + 1);
					if (2 < (uint)pSVar45.Length) {
						pSVar45[2] = "Username";
						func_0x026009b8(pSVar45.m_Items + 2);
						if (3 < (uint)pSVar45.Length) {
							pSVar45[3] = "wd_inst_id";
							func_0x026009b8();
							this._sKeys_5__2 = pSVar45;
							func_0x026009b8(&this._sKeys_5__2,pSVar45);
							pSVar45 = func_0x02600adc(string___TypeInfo,4);
							if (pSVar45 == null) break;
							if ((int)pSVar45.Length != 0) {
								pSVar45[0] = "wd_save_dirty";
								func_0x026009b8(pSVar45.m_Items);
								if (1 < (uint)pSVar45.Length) {
									pSVar45[1] = "wd_save_migrated";
									func_0x026009b8(pSVar45.m_Items + 1);
									if (2 < (uint)pSVar45.Length) {
										pSVar45[2] = "wd_stat_kills";
										func_0x026009b8(pSVar45.m_Items + 2);
										if (3 < (uint)pSVar45.Length) {
											pSVar45[3] = "wd_broker_seen";
											func_0x026009b8();
											ppSVar44 = &this._iKeys_5__3;
											*ppSVar44 = pSVar45;
											func_0x026009b8(ppSVar44,pSVar45);
											pSVar8 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
											System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar8,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
											ppSVar48 = &this._saved_5__4;
											*ppSVar48 = pSVar8;
											func_0x026009b8(ppSVar48,pSVar8);
											pSVar9 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_int>_TypeInfo);
											System_Collections_Generic_Dictionary<object,_int>.ctor(pSVar9,  Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
											ppSVar34 = &this._savedInt_5__5;
											*ppSVar34 = pSVar9;
											func_0x026009b8(ppSVar34,pSVar9);
											pSVar45 = this._sKeys_5__2;
											if (pSVar45 != null) {
												if (0 < (int)pSVar45.Length) {
													uVar49 = 0;
													uVar28 = pSVar45.Length & 0xffffffff;
													do {
														if (uVar28 <= uVar49) goto code_r0x02afec2c;
														pSVar35 = pSVar45[uVar49];
														bVar2 = UnityEngine_PlayerPrefs.HasKey(pSVar35);
														if (bVar2) {
															pSVar8 = *ppSVar48;
															pSVar13 = UnityEngine_PlayerPrefs.GetString(pSVar35,"");
															if (pSVar8 == null) goto code_r0x02afec28;
															System_Collections_Generic_Dictionary<object,_object>.set_Item( pSVar8,pSVar35,pSVar13,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
														}
														uVar1 = (uint)pSVar45.Length;
														uVar28 = (ulong)uVar1;
														uVar49 = uVar49 + 1;
													} while ((long)uVar49 < (long)(int)uVar1);
												}
												pSVar45 = *ppSVar44;
												if (pSVar45 != null) {
													if (0 < (int)pSVar45.Length) {
														uVar49 = 0;
														uVar28 = pSVar45.Length & 0xffffffff;
														do {
															if (uVar28 <= uVar49) goto code_r0x02afec2c;
															pSVar35 = pSVar45[uVar49];
															bVar2 = UnityEngine_PlayerPrefs.HasKey(pSVar35);
															if (bVar2) {
																pSVar9 = *ppSVar34;
																iVar7 = UnityEngine_PlayerPrefs.GetInt(pSVar35,0);
																if (pSVar9 ==  0x0) goto code_r0x02afec28;
																System_Collections_Generic_Dictionary<object,_int>.set_Item( pSVar9,pSVar35,iVar7,  Method_System_Collections_Generic_Dictionary<string,_int>_set_Item__);
															}
															uVar1 = (uint)pSVar45.Length;
															uVar28 = (ulong)uVar1;
															uVar49 = uVar49 + 1;
														} while ((long)uVar49 < (long)(int)uVar1);
													}
													if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar10 = Wardraft_Backend_BackendBoot_TypeInfo;
													this._scaleWas_5__6 = Wardraft_Backend_BackendBoot. EntitlementTimeScale;
													if ((pWVar10._2).cctor_finished == 0) {
														func_0x02600b6c();
														pWVar10 = Wardraft_Backend_BackendBoot_TypeInfo;
													}
													this._entitledWas_5__7 = pWVar10.static_fields._Entitled_k__BackingField;
													if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar21 = Wardraft_Backend_CloudSave.Capture();
													this._snapSave_5__8 = pWVar21;
													func_0x026009b8();
													if (*ppSVar33 != null) {
														System_Text_StringBuilder.AppendLine(*ppSVar33,"-- A. S1 entitlement (one rule for every device build)");
														pWVar29 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_0_TypeInfo);
														System_Object.ctor(pWVar29);
														this.__8__1 = pWVar29;
														func_0x026009b8(&this.__8__1,pWVar29);
														pWVar11 =  func_0x02600c80(Wardraft_Backend_EntitlementPolicy_TypeInfo);
														Wardraft_Backend_EntitlementPolicy.ctor(pWVar11);
														if (pWVar11 != null) {
															pSVar35 = "";
															iVar7 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,0,true,0.0,"");
															bVar2 = false;
															if (iVar7 == 1) {
																bVar2 = Wardraft_Backend_EntitlementPolicy.get_OnlineAllowed(pWVar11);
															}
															Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"policy: entitled = play, online allowed",pSVar35);
															pWVar11 =  func_0x02600c80(Wardraft_Backend_EntitlementPolicy_TypeInfo);
															Wardraft_Backend_EntitlementPolicy.ctor(pWVar11);
															if (pWVar11 != null) {
																pSVar35 = "";
																iVar7 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,2,false,0.0,"");
																bVar2 = false;
																if (iVar7 == 2) {
																	bVar2 = Wardraft_Backend_EntitlementPolicy.get_OnlineAllowed(pWVar11);
																	bVar2 = !bVar2;
																}
																Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"policy: no internet = OFFLINE only (never quits, no online)",pSVar35);
																pWVar11 =  func_0x02600c80(Wardraft_Backend_EntitlementPolicy_TypeInfo);
																Wardraft_Backend_EntitlementPolicy.ctor(pWVar11);
																if (pWVar11 != null) {
																	Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,2,true,0.0,"");
																	iVar7 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,2,true,10.0,"");
																	iVar5 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,2,true,20.0,"");
																	pSVar35 = "";
																	iVar6 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,2,true,30.0,"");
																	Wardraft_Dev_SecuritySelfTest.Check(__this_03,iVar7 == 3 && (iVar5 == 3 && iVar6 == 4), "policy: error + internet = 3 re-checks, then quit",pSVar35);
																	pWVar11 =  func_0x02600c80(Wardraft_Backend_EntitlementPolicy_TypeInfo);
																	Wardraft_Backend_EntitlementPolicy.ctor(pWVar11);
																	if (pWVar11 != null) {
																		Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,2,true,0.0,"");
																		Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,2,true,10.0,"");
																		pSVar35 = "";
																		iVar7 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,0,true,12.0,"");
																		Wardraft_Dev_SecuritySelfTest.Check(__this_03,iVar7 == 1,"policy: a pass during the re-checks wins", pSVar35);
																		pWVar11 =  func_0x02600c80(Wardraft_Backend_EntitlementPolicy_TypeInfo);
																		Wardraft_Backend_EntitlementPolicy.ctor(pWVar11);
																		if (pWVar11 != null) {
																			Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,1,true,0.0,"");
																			pSVar35 = "";
																			iVar7 = Wardraft_Backend_EntitlementPolicy.OnAnswer(pWVar11,1,true,3.0,"");
																			Wardraft_Dev_SecuritySelfTest.Check(__this_03,iVar7 == 4,"policy: Meta's explicit 'not entitled' = fast path (1 re-check, then quit)", pSVar35);
																			pSVar35 = "Network error (timeout)";
																			iVar7 = Wardraft_Backend_EntitlementPolicy.Classify(true,true,false,"Network error (timeout)");
																			bVar2 = false;
																			if (iVar7 == 2) {
																				pSVar35 = "user is not entitled to this application";
																				iVar7 = Wardraft_Backend_EntitlementPolicy.Classify(true,true,false,"user is not entitled to this application");
																				bVar2 = false;
																				if (iVar7 == 1) {
																					pSVar35 = "init failed";
																					iVar7 = Wardraft_Backend_EntitlementPolicy.Classify(true,false,false,"init failed");
																					if (iVar7 == 4) {
																						pSVar35 = "";
																						iVar7 = Wardraft_Backend_EntitlementPolicy.Classify(false,false,false,"");
																						bVar2 = iVar7 == 3;
																					}
																					else {
																						bVar2 = false;
																					}
																				}
																				if (__this_03 == null) break;
																			}
																			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"classify: error / explicit / init fail / timeout", pSVar35);
																			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			Wardraft_Backend_BackendBoot. EntitlementTimeScale = 0.05;
																			auVar52 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeProbe_TypeInfo);
																			pWVar41 = auVar52._0_8_;
																			Wardraft_Dev_SecuritySelfTest_FakeProbe.ctor(pWVar41,auVar52._8_8_);
																			this._probe_5__9 = pWVar41;
																			func_0x026009b8(&this._probe_5__9,pWVar41);
																			pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo);
																			System_Object.ctor(pWVar16);
																			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2). cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			pSVar35 = "entitled";
																			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo. static_fields.__9__19_3;
																			if (pSVar46 == null) {
																				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2). cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo. static_fields.__9;
																				pSVar46 = func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
																				FUN_046098ac(pSVar46,pWVar50,

																										Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_3__,0);
																				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo. static_fields.__9__19_3;
																				*ppSVar12 = pSVar46;
																				func_0x026009b8(ppSVar12,pSVar46);
																			}
																			if (pWVar16 != null)
																			{
																				pWVar16.answer = pSVar46;
																				func_0x026009b8(&pWVar16.answer,pSVar46);
																				pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,pSVar35,pWVar16, this._probe_5__9,1,5.0, 0x0,in_x6);
																				this.__2__current = pSVar26;
																				func_0x026009b8(&this.__2__current,pSVar26);
																				this.__1__state = 1;
																				return true;
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
											break;
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x02afec2c;
		case 1:
			this.__1__state = -1;
			pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo,method);
			System_Object.ctor(pWVar16);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = "explicit 'not entitled' + internet";
			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_4;
			if (pSVar46 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
				FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_4__,0);
				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_4;
				*ppSVar12 = pSVar46;
				func_0x026009b8(ppSVar12,pSVar46);
			}
			if (pWVar16 == null) break;
			pWVar16.answer = pSVar46;
			func_0x026009b8(&pWVar16.answer,pSVar46);
			if (__this_03 == null) break;
			pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,pSVar35,pWVar16,this._probe_5__9,4,8.0, 0x0,in_x6);
			this.__2__current = pSVar26;
			func_0x026009b8(&this.__2__current,pSVar26);
			iVar7 = 2;
			goto code_r0x02afea68;
		case 2:
			this.__1__state = -1;
			pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo,method);
			System_Object.ctor(pWVar16);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = "generic error + internet";
			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_5;
			if (pSVar46 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
				FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_5__,0);
				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_5;
				*ppSVar12 = pSVar46;
				func_0x026009b8(ppSVar12,pSVar46);
			}
			if (pWVar16 != null) {
				pWVar16.answer = pSVar46;
				func_0x026009b8(&pWVar16.answer,pSVar46);
				if (__this_03 != null) {
					pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,pSVar35,pWVar16,this._probe_5__9,4,8.0, 0x0,in_x6);
					this.__2__current = pSVar26;
					func_0x026009b8(&this.__2__current,pSVar26);
					iVar7 = 3;
					goto code_r0x02afea68;
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			pWVar29 = this.__8__1;
			pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo,method);
			System_Object.ctor(pWVar16);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_6;
			if (pSVar46 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
				FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_6__,0);
				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_6;
				*ppSVar12 = pSVar46;
				func_0x026009b8(ppSVar12,pSVar46);
			}
			if (pWVar16 != null) {
				pWVar16.answer = pSVar46;
				func_0x026009b8(&pWVar16.answer,pSVar46);
				if (pWVar29 != null) {
					ppWVar36 = &pWVar29.tm;
					*ppWVar36 = pWVar16;
					func_0x026009b8(ppWVar36,pWVar16);
					pWVar29 = this.__8__1;
					if (pWVar29 != null) {
						pWVar16 = pWVar29.tm;
						pWVar41 = this._probe_5__9;
						pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
						System_Func<bool>.ctor(pSVar17,pWVar29, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_0_<Test>b__0__, 0x0);
						if (__this_03 != null) {
							pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,"timeout + internet (Meta never answers)",pWVar16,pWVar41,4,12.0,pSVar17, in_x6);
							this.__2__current = pSVar26;
							func_0x026009b8(&this.__2__current,pSVar26);
							this.__1__state = 4;
							return true;
						}
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo,method);
			System_Object.ctor(pWVar16);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = "init fail + internet (sideloaded / not owned)";
			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_7;
			if (pSVar46 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
				FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_7__,0);
				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_7;
				*ppSVar12 = pSVar46;
				func_0x026009b8(ppSVar12,pSVar46);
			}
			if (pWVar16 != null) {
				pWVar16.answer = pSVar46;
				func_0x026009b8(&pWVar16.answer,pSVar46);
				if (__this_03 != null) {
					pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,pSVar35,pWVar16,this._probe_5__9,4,8.0, 0x0,in_x6);
					this.__2__current = pSVar26;
					func_0x026009b8(&this.__2__current,pSVar26);
					iVar7 = 5;
					goto code_r0x02afea68;
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo,method);
			System_Object.ctor(pWVar16);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = "Meta outage style 503 + internet (re-checks, then quit: see REPORT)";
			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_8;
			if (pSVar46 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
				FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_8__,0);
				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_8;
				*ppSVar12 = pSVar46;
				func_0x026009b8(ppSVar12,pSVar46);
			}
			if (pWVar16 != null) {
				pWVar16.answer = pSVar46;
				func_0x026009b8(&pWVar16.answer,pSVar46);
				if (__this_03 != null) {
					pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,pSVar35,pWVar16,this._probe_5__9,4,8.0, 0x0,in_x6);
					this.__2__current = pSVar26;
					func_0x026009b8(&this.__2__current,pSVar26);
					iVar7 = 6;
					goto code_r0x02afea68;
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo,method);
			System_Object.ctor(pWVar16);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_9;
			if (pSVar46 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
				FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_9__,0);
				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_9;
				*ppSVar12 = pSVar46;
				func_0x026009b8(ppSVar12,pSVar46);
			}
			if (pWVar16 != null) {
				pWVar16.answer = pSVar46;
				func_0x026009b8(&pWVar16.answer,pSVar46);
				if (__this_03 != null) {
					pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,"slow first answer (after the 0.75 s scaled timeout) that says entitled",pWVar16,this._probe_5__9,1,6.0, 0x0,in_x6);
					this.__2__current = pSVar26;
					func_0x026009b8(&this.__2__current,pSVar26);
					this.__1__state = 7;
					return true;
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			auVar52 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeProbe_TypeInfo,method);
			pWVar41 = auVar52._0_8_;
			Wardraft_Dev_SecuritySelfTest_FakeProbe.ctor(pWVar41,auVar52._8_8_);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar17 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_10;
			if (pSVar17 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(pSVar17,pWVar50, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_10__, 0x0);
				ppSVar15 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_10;
				*ppSVar15 = pSVar17;
				func_0x026009b8(ppSVar15,pSVar17);
			}
			if (pWVar41 != null) {
				pWVar41.works = pSVar17;
				func_0x026009b8(&pWVar41.works,pSVar17);
				pWVar16 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo);
				System_Object.ctor(pWVar16);
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar35 = "no internet at all";
				pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_11;
				if (pSVar46 == null) {
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
					pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
					FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_11__,0);
					ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_11;
					*ppSVar12 = pSVar46;
					func_0x026009b8(ppSVar12,pSVar46);
				}
				if (pWVar16 != null) {
					pWVar16.answer = pSVar46;
					func_0x026009b8(&pWVar16.answer,pSVar46);
					if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar17 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_1;
					if (pSVar17 == null) {
						if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
						pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
						System_Func<bool>.ctor(pSVar17,pWVar50, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_1__, 0x0);
						ppSVar15 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_1;
						*ppSVar15 = pSVar17;
						func_0x026009b8(ppSVar15,pSVar17);
					}
					if (__this_03 != null) {
						pSVar26 = Wardraft_Dev_SecuritySelfTest.RunPolicy(__this_03,pSVar35,pWVar16,pWVar41,2,5.0,pSVar17,in_x6);
						this.__2__current = pSVar26;
						func_0x026009b8(&this.__2__current,pSVar26);
						iVar7 = 8;
						goto code_r0x02afea68;
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (this.__8__1 == null) break;
			this.__8__1.net = false;
			auVar52 = func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeProbe_TypeInfo,method);
			pWVar41 = auVar52._0_8_;
			Wardraft_Dev_SecuritySelfTest_FakeProbe.ctor(pWVar41,auVar52._8_8_);
			pWVar29 = this.__8__1;
			pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar17,pWVar29, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_0_<Test>b__12__, 0x0);
			if (pWVar41 == null) break;
			pWVar41.works = pSVar17;
			func_0x026009b8(&pWVar41.works,pSVar17);
			src =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_FakeMeta_TypeInfo);
			System_Object.ctor(src);
			if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar46 = Wardraft_Dev_SecuritySelfTest_<>c.__9__19_13;
			if (pSVar46 == null) {
				if ((Wardraft_Dev_SecuritySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar50 = Wardraft_Dev_SecuritySelfTest_<>c.__9;
				pSVar46 =  func_0x02600c80(System_Func<int,_ValueTuple<bool,_bool,_string,_float>>_TypeInfo);
				FUN_046098ac(pSVar46,pWVar50,Method_Wardraft_Dev_SecuritySelfTest_<>c_<Test>b__19_13__,0);
				ppSVar12 = &Wardraft_Dev_SecuritySelfTest_<>c.__9__19_13;
				*ppSVar12 = pSVar46;
				func_0x026009b8(ppSVar12,pSVar46);
			}
			if (src == null) break;
			*(System_Func_int__ValueTuple_bool__bool__string__float___o **)&src.field_0x10 = pSVar46;
			func_0x026009b8(&src.field_0x10,pSVar46);
			src[1].monitor = __this_03;
			func_0x026009b8();
			if (this.__8__1 == null) break;
			this.__8__1.lastV = 0;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar29 = this.__8__1;
			__this_04 = Wardraft_Backend_BackendBoot._Instance_k__BackingField;
			__this_00 =  func_0x02600c80(System_Action<EntitlementPolicy_Verdict>_TypeInfo);
			System_Action<Int32Enum>.ctor(__this_00,pWVar29, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_0_<Test>b__2__, 0x0);
			if ((__this_04 == null) || (pSVar26 = Wardraft_Backend_BackendBoot.RunEntitlement(__this_04,src,pWVar41, __this_00), __this_03 == null)) break;
			pUVar18 = UnityEngine_MonoBehaviour.StartCoroutine(__this_03,pSVar26);
			this._co_5__10 = pUVar18;
			func_0x026009b8(&this._co_5__10,pUVar18);
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__11 = fVar51 + 3.0;
			goto code_r0x02afcfb4;
		case 9:
			this.__1__state = -1;
		code_r0x02afcfb4:
			pWVar29 = this.__8__1;
			if (pWVar29 == null) break;
			if (pWVar29.lastV != 2) {
				fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
				if (fVar51 < this._u_5__11) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 9;
					goto code_r0x02afea68;
				}
				pWVar29 = this.__8__1;
				if (pWVar29 == null) break;
			}
			if (pWVar29.lastV == 2) {
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed();
				bVar2 = (bool)(~bVar2 & 1);
			}
			else {
				bVar2 = false;
			}
			this._wasOffline_5__12 = bVar2;
			if (this.__8__1 == null) break;
			this.__8__1.net = true;
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__11 = fVar51 + 4.0;
		code_r0x02afd068:
			ppWVar37 = &this.__8__1;
			if (*ppWVar37 == null) break;
			if (((*ppWVar37).lastV != 1) && (fVar51 = UnityEngine_Time.get_realtimeSinceStartup(), fVar51 < this._u_5__11)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 10;
				goto code_r0x02afea68;
			}
			if (__this_03 == null) break;
			UnityEngine_MonoBehaviour.StopCoroutine(__this_03,this._co_5__10);
			if (this._wasOffline_5__12 == false) {
				bVar2 = false;
				auStack_64[0] = 0;
			}
			else {
				if (*ppWVar37 == null) break;
				if ((*ppWVar37).lastV == 1) {
					if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Backend_OnlineGate.get_Allowed();
					auStack_64[0] = this._wasOffline_5__12;
				}
				else {
					bVar2 = false;
					auStack_64[0] = 1;
				}
			}
			pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_64);
			if (*ppWVar37 == null) break;
			iStack_68 = (*ppWVar37).lastV;
			arg1 =  func_0x02600b74(Wardraft_Backend_EntitlementPolicy_Verdict_TypeInfo,&iStack_68);
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Backend_OnlineGate_TypeInfo);
			}
			auStack_74[0] = Wardraft_Backend_OnlineGate.get_Allowed();
			arg2 = func_0x02600b74(bool_TypeInfo,auStack_74);
			pSVar35 = System_String.Format("S1 no internet -> offline only, internet back + pass -> online (offline={0}, then {1}, gate {2})",pIVar14,arg1,arg2);
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,pSVar35,arg2);
			fVar51 = this._scaleWas_5__6;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.EntitlementTimeScale = fVar51;
			Wardraft_Backend_OnlineGate.Open(0);
			this.__8__1 = 0x0;
			func_0x026009b8(ppWVar37,0);
			this._probe_5__9 = 0x0;
			func_0x026009b8(&this._probe_5__9,0);
			this._co_5__10 = 0x0;
			func_0x026009b8(&this._co_5__10,0);
			if (__this_03.r == null) break;
			System_Text_StringBuilder.AppendLine(__this_03.r,"-- B. S2 no shared accounts");
			pSVar35 = Wardraft_Backend_BackendBoot.AccountIdFor(true,"");
			if (pSVar35 == null) {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar35 = Wardraft_Backend_BackendBoot.AccountIdFor(true,null);
				bVar2 = pSVar35 == 0x0;
			}
			else {
				bVar2 = false;
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"a DEVICE without a Meta user id gets NO PlayFab id (no 'dev_' + device id)",arg2);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = Wardraft_Backend_BackendBoot.AccountIdFor(true,"123456");
			bVar2 = System_String.op_Equality(pSVar35,"meta_123456");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"a device with a Meta user id = 'meta_' + id (unchanged for existing players)",arg2);
			pSVar35 = Wardraft_Backend_BackendBoot.AccountIdFor(false,"");
			if (pSVar35 == null) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar35 = Wardraft_Backend_BackendBoot.AccountIdFor(false,"");
				if (pSVar35 == null) break;
				bVar2 = System_String.StartsWith(pSVar35,"dev_");
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"editor / Windows keep their test id",arg2);
			if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar27 = 0x0;
			iVar7 = Wardraft_Backend_SaveSync.OwnerDecision("","aa",true);
			if (iVar7 == 1) {
				if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar27 = 0x0;
				iVar7 = Wardraft_Backend_SaveSync.OwnerDecision("aa","aa",true);
				if (iVar7 == 0) {
					if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar27 = 0x0;
					iVar7 = Wardraft_Backend_SaveSync.OwnerDecision("aa","bb",true);
					if (iVar7 != 2) goto code_r0x02afd618;
					if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar27 = 0x0;
					iVar7 = Wardraft_Backend_SaveSync.OwnerDecision("aa","",true);
					bVar2 = iVar7 == 1;
				}
				else {
		code_r0x02afd618:
					bVar2 = false;
				}
				if (__this_03 == null) break;
			}
			else {
				bVar2 = false;
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"save owner rule: same / unknown (old save) / another account",pMVar27);
			pWVar47 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_1_TypeInfo);
			System_Object.ctor(pWVar47);
			ppWVar38 = &this.__8__2;
			*ppWVar38 = pWVar47;
			func_0x026009b8(ppWVar38,pWVar47);
			if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_SaveSync.ResetLocalSyncState();
			UnityEngine_PlayerPrefs.SetString("Username","ALPHA");
			UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",0x32);
			UnityEngine_PlayerPrefs.Save();
			pWVar42 =  func_0x02600c80(Wardraft_Backend_LocalSaveService_TypeInfo);
			Wardraft_Backend_LocalSaveService.ctor(pWVar42);
			pSVar35 = Wardraft_Backend_SaveSync.KeyOf("ACCOUNT_A");
			Wardraft_Backend_SaveSync.AccountKey = pSVar35;
			func_0x026009b8(Wardraft_Backend_SaveSync_TypeInfo.static_fields,pSVar35);
			if (*ppWVar38 == null) break;
			(*ppWVar38).d = false;
			pWVar19 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
			Wardraft_Backend_SaveSync.ctor(pWVar19,pWVar42);
			pWVar47 = *ppWVar38;
			pSVar20 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(pSVar20,pWVar47, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_1_<Test>b__14__, 0x0);
			if (pWVar19 == null) break;
			Wardraft_Backend_SaveSync.SyncNow(pWVar19,pSVar20);
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__11 = fVar51 + 3.0;
		code_r0x02afd784:
			if (this.__8__2 == null) break;
			if ((this.__8__2.d == false) && (fVar51 = UnityEngine_Time.get_realtimeSinceStartup(), fVar51 < this._u_5__11)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 0xb;
				goto code_r0x02afea68;
			}
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar21 = Wardraft_Backend_CloudSave.Capture();
			if (pWVar21 == null) break;
			pWVar21.name = "BRAVO";
			func_0x026009b8();
			pWVar21.kills = 3;
			pWVar21.rev = 9;
			pWVar42 =  func_0x02600c80(Wardraft_Backend_LocalSaveService_TypeInfo);
			Wardraft_Backend_LocalSaveService.ctor(pWVar42);
			pSVar35 = Wardraft_Backend_CloudSave.ToJson(pWVar21);
			if (pWVar42 == null) break;
			pWVar42.Stored = pSVar35;
			func_0x026009b8();
			if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = Wardraft_Backend_SaveSync.KeyOf("ACCOUNT_B");
			Wardraft_Backend_SaveSync.AccountKey = pSVar35;
			func_0x026009b8(Wardraft_Backend_SaveSync_TypeInfo.static_fields,pSVar35);
			if (this.__8__2 == null) break;
			this.__8__2.d = false;
			pWVar19 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
			Wardraft_Backend_SaveSync.ctor(pWVar19,pWVar42);
			pWVar47 = this.__8__2;
			pSVar20 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(pSVar20,pWVar47, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_1_<Test>b__15__, 0x0);
			if (pWVar19 == null) break;
			Wardraft_Backend_SaveSync.SyncNow(pWVar19,pSVar20);
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__11 = fVar51 + 3.0;
		code_r0x02afd90c:
			if (this.__8__2 == null) break;
			if ((this.__8__2.d == false) && (fVar51 = UnityEngine_Time.get_realtimeSinceStartup(), fVar51 < this._u_5__11)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 0xc;
				goto code_r0x02afea68;
			}
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar21 = Wardraft_Backend_CloudSave.Capture();
			if (pWVar21 == null) break;
			bVar2 = System_String.op_Equality(pWVar21.name,"BRAVO");
			iVar7 = pWVar21.kills;
			pSVar35 = pWVar21.name;
			iStack_68 = iVar7;
			pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_68);
			pMVar27 = 0x0;
			pSVar35 = System_String.Format("another account's local data is NOT merged: name '{0}' kills {1} (want BRAVO / 3)",pSVar35,pIVar14);
			if (__this_03 == null) break;
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2 && iVar7 == 3,pSVar35,pMVar27);
			pWVar42 =  func_0x02600c80(Wardraft_Backend_LocalSaveService_TypeInfo);
			Wardraft_Backend_LocalSaveService.ctor(pWVar42);
			this._svcC_5__13 = pWVar42;
			func_0x026009b8(&this._svcC_5__13,pWVar42);
			if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar35 = Wardraft_Backend_SaveSync.KeyOf("ACCOUNT_C");
			Wardraft_Backend_SaveSync.AccountKey = pSVar35;
			func_0x026009b8(Wardraft_Backend_SaveSync_TypeInfo.static_fields,pSVar35);
			if (this.__8__2 == null) break;
			this.__8__2.d = false;
			pWVar42 = this._svcC_5__13;
			pWVar19 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
			Wardraft_Backend_SaveSync.ctor(pWVar19,pWVar42);
			pWVar47 = this.__8__2;
			pSVar20 = func_0x02600c80(System_Action<bool>_TypeInfo);
			System_Action<bool>.ctor(pSVar20,pWVar47, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_1_<Test>b__16__, 0x0);
			if (pWVar19 == null) break;
			Wardraft_Backend_SaveSync.SyncNow(pWVar19,pSVar20);
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__11 = fVar51 + 3.0;
		code_r0x02afdadc:
			if (this.__8__2 == null) break;
			if ((this.__8__2.d == false) && (fVar51 = UnityEngine_Time.get_realtimeSinceStartup(), fVar51 < this._u_5__11)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 0xd;
				goto code_r0x02afea68;
			}
			if (this._svcC_5__13 == null) break;
			pSVar35 = this._svcC_5__13.Stored;
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar21 = Wardraft_Backend_CloudSave.FromJson(pSVar35);
			if (pWVar21 == null) {
				ppSVar31 = &"?";
				bVar2 = false;
				iStack_68 = -1;
			}
			else {
				bVar2 = System_String.op_Inequality(pWVar21.name,"BRAVO");
				if (bVar2) {
					bVar2 = pWVar21.kills == 0;
				}
				else {
					bVar2 = false;
				}
				iStack_68 = pWVar21.kills;
				ppSVar31 = &pWVar21.name;
			}
			pSVar35 = "a NEW account never starts with the previous account's name / stats (name '{0}', kills {1})";
			pSVar13 = *ppSVar31;
			pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_68);
			pMVar27 = 0x0;
			pSVar35 = System_String.Format(pSVar35,pSVar13,pIVar14);
			if (__this_03 == null) break;
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,pSVar35,pMVar27);
			if (pWVar21 == null) {
				iVar7 = 2;
			}
			else {
				iVar7 = pWVar21.kills + 2;
			}
			UnityEngine_PlayerPrefs.SetInt("wd_stat_kills",iVar7);
			UnityEngine_PlayerPrefs.Save();
			if (this.__8__2 == null) break;
			this.__8__2.d = false;
			pWVar42 = this._svcC_5__13;
			pWVar19 = func_0x02600c80(Wardraft_Backend_SaveSync_TypeInfo);
			Wardraft_Backend_SaveSync.ctor(pWVar19,pWVar42);
			pWVar47 = this.__8__2;
			pSVar20 = func_0x02600c80(System_Action<bool>_TypeInfo);
			in_x3 = 0x0;
			System_Action<bool>.ctor(pSVar20,pWVar47, (longlong)Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_1_<Test>b__17__, 0x0);
			if (pWVar19 == null) break;
			Wardraft_Backend_SaveSync.SyncNow(pWVar19,pSVar20);
			fVar51 = UnityEngine_Time.get_realtimeSinceStartup();
			this._u_5__11 = fVar51 + 3.0;
		code_r0x02afdca4:
			ppWVar38 = &this.__8__2;
			if (*ppWVar38 == null) break;
			if (((*ppWVar38).d == false) && (fVar51 = UnityEngine_Time.get_realtimeSinceStartup(), fVar51 < this._u_5__11)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 0xe;
				goto code_r0x02afea68;
			}
			ppWVar43 = &this._svcC_5__13;
			if (*ppWVar43 == null) break;
			pSVar35 = (*ppWVar43).Stored;
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar21 = Wardraft_Backend_CloudSave.FromJson(pSVar35);
			if ((pWVar21 == null) || (__this_03 == null)) break;
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,pWVar21.kills == 2,"the same account = the normal merge (local progress uploaded)",in_x3);
			if ((Wardraft_Backend_SaveSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_SaveSync.AccountKey = "";
			func_0x026009b8(Wardraft_Backend_SaveSync_TypeInfo.static_fields,"");
			*ppWVar38 = 0x0;
			func_0x026009b8(ppWVar38,0);
			*ppWVar43 = 0x0;
			func_0x026009b8(ppWVar43,0);
			if (__this_03.r == null) break;
			System_Text_StringBuilder.AppendLine(__this_03.r,"-- C. S3 UPDATE REQUIRED");
			if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,null);
			if (bVar2) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"");
				bVar2 = (bool)(~bVar2 & 1);
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"key missing = allowed",in_x3);
			if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"38");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"this build lower than the minimum = UPDATE REQUIRED",in_x3);
			bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"37");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,(bool)(~bVar2 & 1),"equal = allowed",in_x3);
			bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"36");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,(bool)(~bVar2 & 1),"higher = allowed",in_x3);
			bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"abc");
			if (bVar2) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"-5");
				if (bVar2) {
		code_r0x02afdf70:
					bVar2 = false;
				}
				else {
					if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"3 7");
					if (bVar2) goto code_r0x02afdf70;
					if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Backend_MinVersion.Blocks(0x25,"38.0");
					bVar2 = (bool)(~bVar2 & 1);
				}
				if (__this_03 == null) break;
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"garbage = allowed (never a lockout by accident)",in_x3);
			if ((Wardraft_Backend_MinVersion_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Backend_MinVersion.Blocks(0,"99");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,(bool)(~bVar2 & 1),"own versionCode unknown (editor / bots) = allowed",in_x3);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Backend_BackendBoot.ApplyMinVersion(0x25,null);
			if (bVar2) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Backend_OnlineGate.get_Allowed();
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"unreachable PlayFab (no value) = allowed, gate open",in_x3);
			if (__this_03.r == null) break;
			System_Text_StringBuilder.AppendLine(__this_03.r,"-- D. S3b Photon auth values");
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar30 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
			pSVar39 = pWVar30.AppIds;
			bVar2 = pWVar30.FusionAuthOn;
			bVar4 = pWVar30.VoiceAuthOn;
			Wardraft_Backend_PhotonTickets.Clear();
			pSVar45 = func_0x02600adc(string___TypeInfo,2);
			if (pSVar45 == null) break;
			if ((int)pSVar45.Length == 0) {
		code_r0x02afec2c:
				ThrowIndexOutOfRangeException();
			}
			pSVar45[0] = "APPF";
			func_0x026009b8(pSVar45.m_Items);
			if ((uint)pSVar45.Length < 2) goto code_r0x02afec2c;
			pSVar45[1] = "APPV";
			func_0x026009b8();
			ppSVar44 = &Wardraft_Backend_PhotonTickets.AppIds;
			*ppSVar44 = pSVar45;
			func_0x026009b8(ppSVar44,pSVar45);
			pMVar27 = 0x0;
			pWVar30 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
			pWVar30.FusionAuthOn = false;
			pWVar30.VoiceAuthOn = false;
			Wardraft_Backend_PhotonTickets.Set("PFID123","APPF","TOKEN_F");
			if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pPVar22 = Wardraft_Network_PhotonAuth.For("APPF","FUSION_AUTH test");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,pPVar22 == 0x0, "switch OFF (Title Data wd_photon_auth missing) = anonymous even WITH a token (an unconfigured Photon app refuses custom auth)",pMVar27);
			pWVar30 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
			pWVar30.FusionAuthOn = true;
			pWVar30.VoiceAuthOn = true;
			Wardraft_Backend_PhotonTickets.Clear();
			pPVar22 = Wardraft_Network_PhotonAuth.For("APPF","FUSION_AUTH test");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,pPVar22 == 0x0, "no token = no auth values = today's anonymous connect",pMVar27);
			pMVar27 = 0x0;
			Wardraft_Backend_PhotonTickets.Set("PFID123","APPF","TOKEN_F");
			pPVar22 = Wardraft_Network_PhotonAuth.For("APPF","FUSION_AUTH test");
			if (pPVar22 == null) {
				bVar3 = false;
			}
			else {
				if (pPVar22.authType == 0) {
					if (pPVar22._AuthGetParameters_k__BackingField == null) {
						bVar3 = false;
					}
					else {
						bVar3 = System_String.Contains(pPVar22._AuthGetParameters_k__BackingField,"username=PFID123");
						if (bVar3) {
							if (pPVar22._AuthGetParameters_k__BackingField == null) break;
							bVar3 = System_String.Contains(pPVar22._AuthGetParameters_k__BackingField,"token=TOKEN_F");
							if (!bVar3) goto code_r0x02afe250;
							bVar3 = System_String.IsNullOrEmpty(pPVar22._UserId_k__BackingField);
						}
						else {
							bVar3 = false;
						}
					}
				}
				else {
		code_r0x02afe250:
					bVar3 = false;
				}
				if (__this_03 == null) break;
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar3,"token = AuthType Custom, username = PlayFab id, token = PlayFab's token, UserId unset (never logged)",pMVar27);
			if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pPVar23 = Wardraft_Network_PhotonAuth.For("APPV","VOICE_AUTH test");
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,pPVar23 == 0x0, "voice without its OWN token = anonymous (a Fusion token never authenticates the Voice app)",pMVar27);
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar27 = 0x0;
			Wardraft_Backend_PhotonTickets.Set("PFID123","APPV","TOKEN_V");
			pPVar23 = Wardraft_Network_PhotonAuth.For("APPV","VOICE_AUTH test");
			if (pPVar23 == null) {
				bVar3 = false;
			}
			else {
				if (pPVar23._AuthGetParameters_k__BackingField == null) break;
				bVar3 = System_String.Contains(pPVar23._AuthGetParameters_k__BackingField,"token=TOKEN_V");
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar3,"voice with its own token: the Voice app's token (separate from Fusion)",pMVar27);
			if ((pPVar22 == null) || (pSVar35 =  (*(pPVar22.klass.vtable)._3_ToString.methodPtr) (pPVar22,(pPVar22.klass.vtable)._3_ToString.method), pSVar35 == null)) break;
			pMVar27 = 0x0;
			iVar7 = System_String.IndexOf(pSVar35,"TOKEN",4);
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,SUB41((uint)iVar7 >> 0x1f,0),"the auth values' log text never shows the token",pMVar27);
			if ((Wardraft_Backend_PhotonTickets_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_PhotonTickets.Clear();
			ppSVar44 = &Wardraft_Backend_PhotonTickets.AppIds;
			*ppSVar44 = pSVar39;
			func_0x026009b8(ppSVar44,pSVar39);
			pWVar30 = Wardraft_Backend_PhotonTickets_TypeInfo.static_fields;
			pWVar30.FusionAuthOn = bVar2;
			pWVar30.VoiceAuthOn = bVar4;
			if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Network_PhotonAuth.IsAuthRefusal("CustomAuthenticationFailed");
			if (bVar2) {
				if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Network_PhotonAuth.IsAuthRefusal("InvalidAuthentication");
				if (!bVar2) goto code_r0x02afe43c;
				if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Network_PhotonAuth.IsAuthRefusal("MaxCcuReached");
				bVar2 = (bool)(~bVar2 & 1);
			}
			else {
		code_r0x02afe43c:
				bVar2 = false;
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"auth refusals recognised (not capacity)",pMVar27);
			pMVar27 = 0x0;
			pSVar35 = Wardraft_Loading_NetMessages.ForFailure("CustomAuthenticationFailed",true,false,false);
			bVar2 = System_String.op_Equality(pSVar35,"COULDN'T CONNECT - SIGN-IN FAILED, TRY AGAIN IN A MINUTE");
			bVar4 = false;
			if (bVar2) {
				pMVar27 = 0x0;
				pSVar35 = Wardraft_Loading_NetMessages.ForFailure("MaxCcuReached",true,false,false);
				bVar4 = System_String.op_Equality(pSVar35,"SERVERS ARE FULL, TRY AGAIN IN A MINUTE");
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar4,"refused auth = a clear sign-in message; full = SERVERS ARE FULL",pMVar27);
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_OnlineGate.TestReset();
			Wardraft_Backend_OnlineGate.Close(1);
			bVar2 = Wardraft_Backend_OnlineGate.get_Allowed();
			if (bVar2) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar35 = Wardraft_Backend_OnlineGate.get_Message();
				if (pSVar35 == null) break;
				bVar2 = System_String.StartsWith(pSVar35,"UPDATE REQUIRED");
			}
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"gate closed by UPDATE REQUIRED (message)",pMVar27);
			if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_OnlineGate.Open(1);
			bVar2 = Wardraft_Backend_OnlineGate.get_Allowed();
			Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"gate open again",pMVar27);
			if (__this_03.r != null) {
				System_Text_StringBuilder.AppendLine(__this_03.r,"-- E. S8.10 remote cosmetic strings");
				pIVar14 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_2_TypeInfo);
				System_Object.ctor(pIVar14);
				__this_01 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(__this_01, Method_System_Collections_Generic_HashSet<string>__ctor__);
				if (__this_01 != null) {
					System_Collections_Generic_HashSet<object>.Add(__this_01, "santa_hat", Method_System_Collections_Generic_HashSet<string>_Add__);
					System_Collections_Generic_HashSet<object>.Add(__this_01, "og_badge", Method_System_Collections_Generic_HashSet<string>_Add__);
					System_Collections_Generic_HashSet<object>.Add(__this_01, "xmas_knife", Method_System_Collections_Generic_HashSet<string>_Add__);
					System_Collections_Generic_HashSet<object>.Add(__this_01, "xmas_pistol", Method_System_Collections_Generic_HashSet<string>_Add__);
					System_Collections_Generic_HashSet<object>.Add(__this_01, "soundboard", Method_System_Collections_Generic_HashSet<string>_Add__);
					if (pIVar14 != null) {
						pIVar14[1].klass = __this_01;
						func_0x026009b8(pIVar14 + 1,__this_01);
						if ((Wardraft_Cosmetics_CosmeticCode_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar40 = Wardraft_Cosmetics_CosmeticCode.KnownItem;
						__this_02 =  func_0x02600c80(System_Func<string,_bool>_TypeInfo);
						pMVar27 = 0x0;
						System_Func<object,_bool>.ctor(__this_02,pIVar14, (longlong) Method_Wardraft_Dev_SecuritySelfTest_<>c__DisplayClass19_2_<Test>b__18__, 0x0);
						ppSVar24 = &Wardraft_Cosmetics_CosmeticCode.KnownItem;
						*ppSVar24 = __this_02;
						func_0x026009b8(ppSVar24,__this_02);
						pWVar25 = Wardraft_Cosmetics_CosmeticCode.Parse("h=santa_hat;b=og_badge;k=xmas_knife");
						if (pWVar25 != null) {
							bVar2 = System_String.op_Equality(pWVar25.helmet,"santa_hat");
							if ((bVar2) && (bVar2 = System_String.op_Equality(pWVar25.badge,"og_badge"), bVar2))
							{
								bVar2 = System_String.op_Equality(pWVar25.knife,"xmas_knife");
							}
							else {
								bVar2 = false;
							}
							Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"known ids parse as before",pMVar27);
							if ((Wardraft_Cosmetics_CosmeticCode_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar25 = Wardraft_Cosmetics_CosmeticCode.Parse("h=../../Resources/x;b=<script>;k=UNKNOWN_KNIFE;s=http://x");
							if (pWVar25 != null) {
								if (pWVar25.helmet == null) {
									if ((pWVar25.badge == null) && (pWVar25.knife == null)) {
										bVar2 = pWVar25.soundboard == 0x0;
									}
									else {
										bVar2 = false;
									}
									if (__this_03 == null) break;
								}
								else {
									bVar2 = false;
								}
								Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"unknown ids / paths / URLs = the default (nothing worn)",pMVar27);
								pMVar27 = 0x0;
								pSVar35 = FUN_049b8628(0,0x78,5000);
								if ((Wardraft_Cosmetics_CosmeticCode_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Cosmetics_CosmeticCode_TypeInfo);
								}
								pWVar25 = Wardraft_Cosmetics_CosmeticCode.Parse(pSVar35);
								if (pWVar25 != null) {
									if (pWVar25.helmet == null) {
										if (pWVar25.gunSkins == null) break;
										iVar7 = System_Collections_Generic_Dictionary<object,_object>.get_Count( pWVar25.gunSkins,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Count__);
										bVar2 = iVar7 == 0;
									}
									else {
										bVar2 = false;
									}
									Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"a 5,000-character string = the default",pMVar27);
									pMVar27 = 0x0;
									pSVar35 = FUN_049b8628(0,0x79,0x3c);
									pSVar35 = System_String.Concat("m=999;o=-3;g=PistolData:xmas_pistol,BAD:evil,A:",pSVar35);
									if ((Wardraft_Cosmetics_CosmeticCode_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Cosmetics_CosmeticCode_TypeInfo);
									}
									pWVar25 = Wardraft_Cosmetics_CosmeticCode.Parse(pSVar35);
									if (pWVar25 != null) {
										pSVar35 = Wardraft_Cosmetics_CosmeticCode.SkinFor(pWVar25,"PistolData");
										bVar2 = System_String.op_Equality(pSVar35,"xmas_pistol");
										if (bVar2) {
											if (pWVar25.gunSkins == null) break;
											iVar7 = System_Collections_Generic_Dictionary<object,_object>.get_Count( pWVar25.gunSkins,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Count__);
											bVar2 = iVar7 == 1;
										}
										else {
											bVar2 = false;
										}
										if (pWVar25.gunSkins != null) {
											iStack_68 = System_Collections_Generic_Dictionary<object,_object>.get_Count(pWVar25.gunSkins,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Count__);
											pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_68);
											pSVar35 = System_String.Format("gun skins: only known skin ids (count {0})",pIVar14);
											Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,pSVar35,pMVar27);
											iVar7 = Wardraft_Cosmetics_CosmeticCode.get_MaskIndex(pWVar25);
											if (iVar7 == 0) {
												iVar7 = Wardraft_Cosmetics_CosmeticCode.get_OutfitIndex(pWVar25);
												bVar2 = iVar7 == 0;
											}
											else {
												bVar2 = false;
											}
											Wardraft_Dev_SecuritySelfTest.Check(__this_03,bVar2,"out-of-range colours = BLACK",pMVar27);
											if ((Wardraft_Cosmetics_CosmeticCode_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											ppSVar24 = &Wardraft_Cosmetics_CosmeticCode.KnownItem;
											*ppSVar24 = pSVar40;
											func_0x026009b8(ppSVar24,pSVar40);
											if (__this_03.r != null) {
												System_Text_StringBuilder.AppendLine(__this_03.r,"-- F. S8 P0 broker login (client side, fake PlayFab; the real server is unproven until the staging probe)");
												pSVar26 = Wardraft_Dev_SecuritySelfTest.BrokerCases(__this_03,method_00);
												this.__2__current = pSVar26;
												func_0x026009b8(&this.__2__current,pSVar26);
												iVar7 = 0xf;
		code_r0x02afea68:
												this.__1__state = iVar7;
												return true;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			goto code_r0x02afd068;
		case 0xb:
			this.__1__state = -1;
			goto code_r0x02afd784;
		case 0xc:
			this.__1__state = -1;
			goto code_r0x02afd90c;
		case 0xd:
			this.__1__state = -1;
			goto code_r0x02afdadc;
		case 0xe:
			this.__1__state = -1;
			goto code_r0x02afdca4;
		case 0xf:
			this.__1__state = -1;
			if ((__this_03 != null) && (__this_03.r != null)) {
				System_Text_StringBuilder.AppendLine(__this_03.r,"-- G. S4d hub verdicts (HubVerdicts + the WardraftHub contract; the network side is proven by the bot rows X1-X7)");
				if (this._snapSave_5__8 != null) {
					Wardraft_Backend_CloudSave.ApplyToLocal(this._snapSave_5__8);
					entitled = this._entitledWas_5__7;
					if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Backend_BackendBoot.TestResetEntitlement(entitled);
					pSVar45 = this._sKeys_5__2;
					if (pSVar45 != null) {
						if (0 < (int)pSVar45.Length) {
							uVar49 = 0;
							uVar28 = pSVar45.Length & 0xffffffff;
							do {
								if (uVar28 <= uVar49) goto code_r0x02afec2c;
								if (this._saved_5__4 == null) goto code_r0x02afec28;
								pSVar35 = pSVar45[uVar49];
								bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( this._saved_5__4,pSVar35,  Method_System_Collections_Generic_Dictionary<string,_string>_ContainsKey__);
								if (bVar2) {
									if (this._saved_5__4 == null) goto code_r0x02afec28;
									pSVar13 =  System_Collections_Generic_Dictionary<object,_object>.get_Item( this._saved_5__4,pSVar35,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Item__);
									UnityEngine_PlayerPrefs.SetString(pSVar35,pSVar13);
								}
								else {
									UnityEngine_PlayerPrefs.DeleteKey(pSVar35);
								}
								uVar1 = (uint)pSVar45.Length;
								uVar28 = (ulong)uVar1;
								uVar49 = uVar49 + 1;
							} while ((long)uVar49 < (long)(int)uVar1);
						}
						pSVar45 = this._iKeys_5__3;
						if (pSVar45 != null) {
							if (0 < (int)pSVar45.Length) {
								uVar49 = 0;
								uVar28 = pSVar45.Length & 0xffffffff;
								do {
									if (uVar28 <= uVar49) goto code_r0x02afec2c;
									if (this._savedInt_5__5 == null) goto code_r0x02afec28;
									pSVar35 = pSVar45[uVar49];
									bVar2 = System_Collections_Generic_Dictionary<object,_int>.ContainsKey( this._savedInt_5__5,pSVar35,  Method_System_Collections_Generic_Dictionary<string,_int>_ContainsKey__);
									if (bVar2) {
										if (this._savedInt_5__5 == null) goto code_r0x02afec28;
										iVar7 = FUN_042f8230(this._savedInt_5__5,pSVar35, Method_System_Collections_Generic_Dictionary<string,_int>_get_Item__);
										UnityEngine_PlayerPrefs.SetInt(pSVar35,iVar7);
									}
									else {
										UnityEngine_PlayerPrefs.DeleteKey(pSVar35);
									}
									uVar1 = (uint)pSVar45.Length;
									uVar28 = (ulong)uVar1;
									uVar49 = uVar49 + 1;
								} while ((long)uVar49 < (long)(int)uVar1);
							}
							if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Player_PlayerProfile.ReloadFromPrefs();
							UnityEngine_PlayerPrefs.Save();
							fVar51 = this._scaleWas_5__6;
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Backend_BackendBoot.EntitlementTimeScale = fVar51;
							if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Backend_OnlineGate.TestReset();
							iVar7 = __this_03.fails;
							if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_SecuritySelfTest._Failures_k__BackingField = iVar7;
							pSVar35 = "RESULT: {0} ({1} failures)";
							iStack_68 = __this_03.fails;
							pSVar32 = __this_03.r;
							ppSVar31 = &"PASS";
							if (iStack_68 != 0) {
								ppSVar31 = &"FAIL";
							}
							pSVar13 = *ppSVar31;
							pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_68);
							pSVar35 = System_String.Format(pSVar35,pSVar13,pIVar14);
							if (pSVar32 != null) {
								System_Text_StringBuilder.AppendLine(pSVar32,pSVar35);
								pSVar32 = __this_03.r;
								if (pSVar32 != null) {
									pSVar35 =  (*(pSVar32.klass.vtable)._3_ToString.methodPtr) (pSVar32,(pSVar32.klass.vtable)._3_ToString.method);
									if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_TypeInfo);
									}
									if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_SecuritySelfTest._LastReport_k__BackingField = pSVar35;
									func_0x026009b8(Wardraft_Dev_SecuritySelfTest_TypeInfo.static_fields,pSVar35);
									if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar35 = UnityEngine_Application.get_dataPath();
									if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar35 = System_IO_Path.Combine(pSVar35,"../Logs/security_selftest.txt");
									if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									System_IO_File.WriteAllText(pSVar35,Wardraft_Dev_SecuritySelfTest. _LastReport_k__BackingField);
									if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar35 = Wardraft_Dev_SecuritySelfTest. _LastReport_k__BackingField;
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar35);
									if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_SecuritySelfTest._Running_k__BackingField = false;
									return false;
								}
							}
						}
					}
				}
			}
		}
		code_r0x02afec28:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SecuritySelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SecuritySelfTest : MonoBehaviour // TypeDefIndex: 1442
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
	private const string V3 = "{\"ok\":true,\"version\":3,\"ready\":true,\"broker\":true}";

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SecuritySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SecuritySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SecuritySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_SecuritySelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SecuritySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SecuritySelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SecuritySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SecuritySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SecuritySelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SecuritySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SecuritySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_SecuritySelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(SecuritySelfTest.<RunPolicy>d__18))]
	private IEnumerator RunPolicy(string name, SecuritySelfTest.FakeMeta meta, SecuritySelfTest.FakeProbe probe, EntitlementPolicy.Verdict expect, float maxSeconds, Func<bool> extra)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<RunPolicy>d__18_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_SecuritySelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		*(System_String_o **)&__this_00[3].field_0x10 = name;
		func_0x026009b8(&__this_00[3].field_0x10,name);
		__this_00[1].monitor = meta;
		func_0x026009b8(&__this_00[1].monitor,meta);
		__this_00[2].klass = probe;
		func_0x026009b8(__this_00 + 2,probe);
		*(int *)&__this_00[3].klass = expect;
		*(float *)&__this_00[2].monitor = maxSeconds;
		__this_00[3].monitor = extra;
		func_0x026009b8(&__this_00[3].monitor,extra);
		return __this_00;
	}

	[IteratorStateMachine(typeof(SecuritySelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(SecuritySelfTest.<Broker>d__21))]
	private IEnumerator Broker(string name, SecuritySelfTest.FakePF pf, BrokerLogin.Result expect, Func<BrokerLogin, bool> extra)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<Broker>d__21_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_SecuritySelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		*(System_String_o **)&__this_00[2].field_0x10 = name;
		func_0x026009b8(&__this_00[2].field_0x10,name);
		__this_00[1].monitor = pf;
		func_0x026009b8(&__this_00[1].monitor,pf);
		*(int *)&__this_00[2].klass = expect;
		__this_00[2].monitor = extra;
		func_0x026009b8(&__this_00[2].monitor,extra);
		return __this_00;
	}

	private static string Ok(string id, bool fresh = False, bool unlink = False)
	{
		System_String_o **ppSVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		System_Array_o *this;
		System_String_o *pSVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		long lVar8;
		ulong uVar9;
		System_Array_o *pSVar10;
		int iVar11;
		ulong uVar12;
		int iVar13;

		this = func_0x02600adc(string___TypeInfo,7);
		if (*(int *)(this + 0x18) != 0) {
			*(System_String_o **)(this + 0x20) = "{\"ok\":true,\"code\":\"Ok\",\"playFabId\":\"";
			func_0x026009b8(this + 0x20);
			if (1 < *(uint *)(this + 0x18)) {
				*(System_String_o **)(this + 0x28) = id;
				func_0x026009b8(this + 0x28,id);
				if (2 < *(uint *)(this + 0x18)) {
					*(System_String_o **)(this + 0x30) = "\",\"sessionTicket\":\"T\",\"newlyCreated\":";
					func_0x026009b8(this + 0x30);
					ppSVar1 = &"true";
					if (!fresh) {
						ppSVar1 = &"false";
					}
					if (3 < *(uint *)(this + 0x18)) {
						*(System_String_o **)(this + 0x38) = *ppSVar1;
						func_0x026009b8(this + 0x38);
						if (4 < *(uint *)(this + 0x18)) {
							*(System_String_o **)(this + 0x40) = ",\"unlinkLegacy\":";
							func_0x026009b8(this + 0x40);
							ppSVar1 = &"true";
							if (!unlink) {
								ppSVar1 = &"false";
							}
							if (5 < *(uint *)(this + 0x18)) {
								*(System_String_o **)(this + 0x48) = *ppSVar1;
								func_0x026009b8(this + 0x48);
								if (6 < *(uint *)(this + 0x18)) {
									*(System_String_o **)(this + 0x50) = "}";
									func_0x026009b8();
									do {
										if (this == null) {
											func_0x02600a20(&System_ArgumentNullException_TypeInfo);
											uVar6 = func_0x02600c80();
											uVar7 = func_0x02600a20(&"values");
											FUN_04a9ebd0(uVar6,uVar7,0);
		LAB_049b1194:
											uVar7 = func_0x02600a20(&Method_System_String_Concat__);
											FUN_02600b5c(uVar6,uVar7);
										}
										uVar9 = *(ulong *)(this + 0x18);
										if ((int)uVar9 < 2) {
											if (uVar9 != 0) {
												if ((int)uVar9 == 0) {
		LAB_049b1140:
													ThrowIndexOutOfRangeException();
												}
												if (*(System_String_o **)(this + 0x20) != null) {
													return *(System_String_o **)(this + 0x20);
												}
											}
		LAB_049b1114:
											return string.Empty;
										}
										uVar12 = 0;
										uVar9 = uVar9 & 0xffffffff;
										pSVar10 = this + 0x20;
										do {
											if (*(long *)pSVar10 != 0) {
												uVar12 = uVar12 + (long)*(int *)(*(long *)pSVar10 + 0x10);
											}
											uVar9 = uVar9 - 1;
											pSVar10 = pSVar10 + 8;
										} while (uVar9 != 0);
										if (0x7fffffff < (long)uVar12) {
											func_0x02600a20(&System_OutOfMemoryException_TypeInfo);
											uVar6 = func_0x02600c80();
											FUN_04b72e8c(uVar6,0);
											goto LAB_049b1194;
										}
										iVar11 = (int)uVar12;
										if (iVar11 == 0) goto LAB_049b1114;
										pSVar4 = func_0x026167fc(uVar12 & 0xffffffff);
										if ((int)*(ulong *)(this + 0x18) < 1) {
											iVar13 = 0;
										}
										else {
											uVar9 = 0;
											iVar13 = 0;
											uVar12 = *(ulong *)(this + 0x18) & 0xffffffff;
											do {
												if (uVar12 <= uVar9) goto LAB_049b1140;
												lVar8 = *(long *)(this + 0x20 + uVar9 * 8);
												if ((lVar8 != 0) && (iVar2 = *(int *)(lVar8 + 0x10), iVar2 != 0)) {
													if (iVar11 - iVar13 < iVar2) {
														iVar13 = -1;
														break;
													}
													FUN_049b0c54(pSVar4,iVar13);
													uVar12 = (ulong)*(uint *)(this + 0x18);
													iVar13 = iVar2 + iVar13;
												}
												uVar9 = uVar9 + 1;
											} while ((long)uVar9 < (long)(int)uVar12);
										}
										if (iVar13 == iVar11) {
											return pSVar4;
										}
										pIVar5 = System_Array.Clone(this);
										pIVar3 = string___TypeInfo;
										if (pIVar5 == null) {
											this = 0x0;
										}
										else {
											this = func_0x02600b70(pIVar5,string___TypeInfo);
											if (this == null) {
												ThrowInvalidCastException(pIVar5,pIVar3);
											}
										}
									} while( true );
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static string Code(string c)
	{
		int iVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		bool bVar6;

		pSVar2 = "{\"ok\":false,\"code\":\"";
		pSVar3 = "\"}";
		pSVar5 = c;
		pSVar4 = "\"}";
		if ((((("{\"ok\":false,\"code\":\"" != null) && ("{\"ok\":false,\"code\":\""._stringLength != 0)) && (pSVar5 = "{\"ok\":false,\"code\":\"", c != null)) && ((c._stringLength != 0 && (pSVar4 = c, "\"}" != null)))) && ("\"}"._stringLength != 0)) {
			pSVar4 =  func_0x026167fc(c._stringLength + "{\"ok\":false,\"code\":\""._stringLength + "\"}"._stringLength);
			FUN_049b0c54(pSVar4,0,pSVar2);
			FUN_049b0c54(pSVar4,pSVar2._stringLength,c);
			FUN_049b0c54(pSVar4,c._stringLength + pSVar2._stringLength,pSVar3);
			return pSVar4;
		}
		if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
			bVar6 = true;
		}
		else {
			bVar6 = false;
		}
		if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
			pSVar4 = pSVar5;
			if (bVar6) {
				pSVar4 = string.Empty;
			}
		}
		else if (!bVar6) {
			iVar1 = pSVar5._stringLength;
			pSVar3 = func_0x026167fc(pSVar4._stringLength + iVar1);
			FUN_049b0c54(pSVar3,0,pSVar5);
			FUN_049b0c54(pSVar3,iVar1,pSVar4);
			pSVar4 = pSVar3;
		}
		return pSVar4;
	}

	[IteratorStateMachine(typeof(SecuritySelfTest.<BrokerCases>d__25))]
	private IEnumerator BrokerCases()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SecuritySelfTest_<BrokerCases>d__25_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SecuritySelfTest_StaticFields *pWVar4;

		Wardraft_Dev_SecuritySelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_SecuritySelfTest_TypeInfo.static_fields;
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

