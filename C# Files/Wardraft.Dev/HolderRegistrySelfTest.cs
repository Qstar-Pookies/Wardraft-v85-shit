// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class HolderRegistrySelfTest.Net // TypeDefIndex: 1114
{
	// Fields
	public readonly List<HolderRegistrySelfTest.Peer> peers; // 0x10
	[TupleElementNames(new[] { "from", "to", "code", "data" })]
	public readonly Queue<ValueTuple<int, int, byte, byte[]>> queue; // 0x18
	public int master; // 0x20
	public int maxPayload; // 0x24

	// Methods

	public void Pump()
	{
		int sender;
		int iVar1;
		byte code;
		Il2CppObject *payload;
		bool bVar2;
		System_Collections_Generic_Queue_ValueTuple_int__int__byte__byte_____o *__this_00;
		int iVar3;
		System_ValueTuple_int__int__byte__object__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		__this_00 = this.queue;
		if (__this_00 != null) {
			iVar3 = 0;
			do {
				if ((__this_00._size < 1) || (iVar3 == 10000)) {
					return;
				}
				System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_object>>.Dequeue(&SStack_98,__this_00,  Method_System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_byte[]>>_Dequeue__);
				payload = SStack_98.Item4;
				code = SStack_98.Item3;
				iVar1 = SStack_98.Item2;
				sender = SStack_98.Item1;
				if (this.peers == null) break;
				iVar3 = iVar3 + 1;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_98, this.peers,  Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_GetEnumerator__);
				SStack_80._9_7_ = SStack_98._9_7_;
				SStack_80._index._0_1_ = SStack_98.Item3;
				SStack_80._list = CONCAT44(SStack_98.Item2,SStack_98.Item1);
				SStack_80._current = SStack_98.Item4;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HolderRegistrySelfTest_Peer>_MoveNext__), bVar2) {
					if ((((byte *)((long)SStack_80._current + 0x20))[8] != 0) && (((byte *)((long)SStack_80._current + 0x20))[9] == 0)) {
						if ((*(int *)((long)SStack_80._current + 0x10) != sender) && (iVar1 == 0 || iVar1 == *(int *)((long)SStack_80._current + 0x10))) {
							Wardraft_Network_HolderRegistry.OnMessage(*(Wardraft_Network_HolderRegistry_o **)((long)SStack_80._current + 0x20),code,sender,payload);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HolderRegistrySelfTest_Peer>_Dispose__);
				__this_00 = this.queue;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_HolderRegistrySelfTest_Peer__o *__this_00;
		System_Collections_Generic_Queue_ValueTuple_int__int__byte__byte_____o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>__ctor__);
		this.peers = __this_00;
		func_0x026009b8(&this.peers,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_byte[]>>_TypeInfo);
		System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_object>>.ctor(__this_01,  Method_System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_byte[]>>__ctor__);
		this.queue = __this_01;
		func_0x026009b8(&this.queue,__this_01);
		return;
	}
}

// Namespace: 
private sealed class HolderRegistrySelfTest.Peer : HolderRegistry.IOutput // TypeDefIndex: 1115
{
	// Fields
	public readonly int actor; // 0x10
	public readonly HolderRegistrySelfTest.Net net; // 0x18
	public readonly HolderRegistry reg; // 0x20
	public bool alive; // 0x28
	public bool frozen; // 0x29
	public readonly Dictionary<int, int> heard; // 0x30
	public int events; // 0x38

	// Properties
	public int LocalActor { get; }
	public int MasterActor { get; }

	// Methods

	public void .ctor(HolderRegistrySelfTest.Net n, int a)
	{
		System_Action_int__bool__int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__bool__int__o *pSVar5;
		System_Collections_Generic_Dictionary_int__int__o *__this_00;
		Wardraft_Network_HolderRegistry_o *pWVar6;
		System_Action_int__bool__int__o *__this_01;
		System_Action_int__bool__int__o **ppSVar7;
		System_Action_int__bool__int__o *a_00;
		Wardraft_Network_HolderRegistry_o **ppWVar8;

		this.alive = true;
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_int>.ctor(__this_00, Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
		this.heard = __this_00;
		func_0x026009b8(&this.heard,__this_00);
		System_Object.ctor(this);
		this.net = n;
		func_0x026009b8(&this.net,n);
		this.actor = a;
		pWVar6 =  func_0x02600c80(Wardraft_Network_HolderRegistry_TypeInfo);
		Wardraft_Network_HolderRegistry.ctor(pWVar6,this);
		ppWVar8 = &this.reg;
		*ppWVar8 = pWVar6;
		func_0x026009b8(ppWVar8,pWVar6);
		pWVar6 = *ppWVar8;
		__this_01 =  func_0x02600c80(System_Action<int,_bool,_int>_TypeInfo);
		System_Action<int,_bool,_int>.ctor(__this_01,this, (longlong)Method_Wardraft_Dev_HolderRegistrySelfTest_Peer_<_ctor>b__7_0__, 0x0);
		if (pWVar6 != null) {
			ppSVar7 = &pWVar6.ValueChanged;
			a_00 = *ppSVar7;
			do {
				pSVar3 = System_Delegate.Combine(a_00,__this_01);
				pSVar1 = System_Action<int,_bool,_int>_TypeInfo;
				if (pSVar3 == null) {
					lVar4 = 0;
				}
				else {
					lVar4 = func_0x02600b70(pSVar3,System_Action<int,_bool,_int>_TypeInfo);
					if (lVar4 == 0) {
						ThrowInvalidCastException(pSVar3,pSVar1);
					}
				}
				pSVar5 = func_0x025c3720(ppSVar7,lVar4,a_00);
				bVar2 = a_00 != pSVar5;
				a_00 = pSVar5;
			} while (bVar2);
			return;
		}
		ThrowNullReferenceException();
	}

	public int get_LocalActor()
	{
		return this.actor;
	}

	public int get_MasterActor()
	{
		if (this.net != null) {
			return this.net.master;
		}
		ThrowNullReferenceException();
	}

	public void Send(byte code, byte[] payload, int target)
	{
		int iVar1;
		Wardraft_Dev_HolderRegistrySelfTest_Net_o *pWVar2;
		System_Collections_Generic_Queue_ValueTuple_int__int__byte__byte_____o *__this_00;
		System_ValueTuple_int__int__byte__object__o SStack_68;
		System_ValueTuple_int__int__byte__object__o SStack_50;

		if (this.alive == false) {
			return;
		}
		if ((payload != null) && (pWVar2 = this.net, pWVar2 != null)) {
			iVar1 = (int)payload.Length;
			if (pWVar2.maxPayload < iVar1) {
				pWVar2.maxPayload = iVar1;
			}
			__this_00 = pWVar2.queue;
			SStack_68.Item1 = 0;
			SStack_68.Item2 = 0;
			SStack_68.Item3 = 0;
			SStack_68._9_7_ = 0;
			SStack_68.Item4 = 0x0;
			System_ValueTuple<int,_int,_byte,_object>.ctor(&SStack_68,this.actor,target,code,&payload.obj, Method_System_ValueTuple<int,_int,_byte,_byte[]>__ctor__);
			if (__this_00 != null)
			{
				SStack_50.Item3 = SStack_68.Item3;
				SStack_50._9_7_ = SStack_68._9_7_;
				SStack_50.Item1 = SStack_68.Item1;
				SStack_50.Item2 = SStack_68.Item2;
				SStack_50.Item4 = SStack_68.Item4;
				System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_object>>.Enqueue(__this_00,&SStack_50,  Method_System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_byte[]>>_Enqueue__);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private void <.ctor>b__7_0(int id, bool has, int v)
	{
		if (this.heard != null) {
			System_Collections_Generic_Dictionary<int,_int>.set_Item(this.heard,id,v,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
			this.events = this.events + 1;
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HolderRegistrySelfTest.<>c // TypeDefIndex: 1116
{
	// Fields
	public static readonly HolderRegistrySelfTest.<>c <>9; // 0x0
	public static Func<int, bool> <>9__18_1; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HolderRegistrySelfTest___c_o *this;
		Wardraft_Dev_HolderRegistrySelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HolderRegistrySelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HolderRegistrySelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__18_1(int id)
	{
		return id != 0x9000;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HolderRegistrySelfTest.<>c__DisplayClass18_0 // TypeDefIndex: 1117
{
	// Fields
	public int count; // 0x10
	public int countD; // 0x14
	public int countE; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(int id, int val)
	{
		this.count = this.count + 1;
		return;
	}

	internal void <Test>b__2(int id, int val)
	{
		this.countD = this.countD + 1;
		return;
	}

	internal void <Test>b__3(int id, int val)
	{
		this.countE = this.countE + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HolderRegistrySelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1118
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HolderRegistrySelfTest <>4__this; // 0x20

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
		char cVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		Il2CppObject *pIVar8;
		System_Text_StringBuilder_o *pSVar9;
		Wardraft_Dev_HolderRegistrySelfTest_Net_o *__this_00;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_o *pWVar10;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_o *__this_01;
		System_Collections_Generic_List_HolderRegistrySelfTest_Peer__o *pSVar11;
		Il2CppObject *pIVar12;
		System_String_o *pSVar13;
		System_Collections_Generic_List_KeyValuePair_int__int___o *pSVar14;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_o *__this_02;
		System_Action_int__int__o *pSVar15;
		System_Func_int__bool__o **ppSVar16;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_o *__this_03;
		Il2CppObject *arg1;
		Wardraft_Dev_HolderRegistrySelfTest_c *pWVar17;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *method_11;
		MethodInfo *method_12;
		MethodInfo *method_13;
		MethodInfo *method_14;
		MethodInfo *method_15;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		Wardraft_Dev_HolderRegistrySelfTest_o *__this_04;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_array *pWVar19;
		System_Collections_Generic_KeyValuePair_int__int__array *pSVar20;
		Wardraft_Network_HolderRegistry_o **ppWVar21;
		System_Text_StringBuilder_o **ppSVar22;
		Wardraft_Network_HolderRegistry_o *pWVar23;
		System_Func_int__bool__o *__this_05;
		Wardraft_Dev_HolderRegistrySelfTest___c_o *object;
		float fVar24;
		undefined1 auVar25 [16];
		System_Collections_Generic_KeyValuePair_int__int__o SStack_a0;
		System_Collections_Generic_KeyValuePair_int__int__o SStack_98;
		System_Collections_Generic_KeyValuePair_int__int__o SStack_90;
		int iStack_84;
		undefined8 uStack_80;
		int iStack_78;
		float fStack_74;

		iStack_78 = 0;
		uStack_80 = 0;
		if (this.__1__state != 0) {
			return false;
		}
		__this_04 = this.__4__this;
		this.__1__state = -1;
		pIVar8 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_<>c__DisplayClass18_0_TypeInfo,method);
		System_Object.ctor(pIVar8);
		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_HolderRegistrySelfTest._Running_k__BackingField = true;
		if (__this_04 == null) goto LAB_029e5448;
		__this_04.failures = 0;
		pSVar9 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar9,"=== Holder registry self-test (Fusion: master-client compare-and-swap) ===\n");
		ppSVar22 = &__this_04.report;
		*ppSVar22 = pSVar9;
		func_0x026009b8(ppSVar22,pSVar9);
		fStack_74 = 0.0;
		auVar25 = func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Net_TypeInfo);
		__this_00 = auVar25._0_8_;
		Wardraft_Dev_HolderRegistrySelfTest_Net.ctor(__this_00,auVar25._8_8_);
		if (__this_00 == null) goto LAB_029e5448;
		__this_00.master = 1;
		pWVar10 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(pWVar10,__this_00,1,in_x3);
		__this_01 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(__this_01,__this_00,2,in_x3);
		pMVar18 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar11 = __this_00.peers;
		if (pSVar11 == null) goto LAB_029e5448;
		pWVar19 = pSVar11._items;
		pSVar11._version = pSVar11._version + 1;
		if (pWVar19 == null) goto LAB_029e5448;
		uVar2 = pSVar11._size;
		if (uVar2 < (uint)pWVar19.Length) {
			pSVar11._size = uVar2 + 1;
			pWVar19[(int)uVar2] = pWVar10;
			func_0x026009b8(pWVar19.m_Items + (int)uVar2,pWVar10);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar11,pWVar10, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
		}
		pMVar18 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar11 = __this_00.peers;
		if (pSVar11 == null) goto LAB_029e5448;
		pWVar19 = pSVar11._items;
		pSVar11._version = pSVar11._version + 1;
		if (pWVar19 == null) goto LAB_029e5448;
		uVar2 = pSVar11._size;
		if (uVar2 < (uint)pWVar19.Length) {
			pSVar11._size = uVar2 + 1;
			pWVar19[(int)uVar2] = __this_01;
			func_0x026009b8(pWVar19.m_Items + (int)uVar2,__this_01);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar11,__this_01, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
		}
		if (pWVar10 == null) goto LAB_029e5448;
		ppWVar21 = &pWVar10.reg;
		if (((*ppWVar21 == null) || (Wardraft_Network_HolderRegistry.Tick(*ppWVar21,0.0), __this_01 == null)) || (__this_01.reg == null)) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Tick(__this_01.reg,0.0);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_00);
		if (*ppWVar21 == null) goto LAB_029e5448;
		cVar1 = '\0';
		if ((*ppWVar21)._Ready_k__BackingField != false) {
			if (__this_01.reg == null) goto LAB_029e5448;
			cVar1 = __this_01.reg._Ready_k__BackingField;
		}
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,cVar1 != '\0',"master ready at once, B ready after the table",in_x3);
		if (__this_01.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.CompareAndSet(__this_01.reg,10,false,0,0x11);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_01);
		if (pWVar10.heard == null) goto LAB_029e5448;
		pMVar18 = Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__;
		bVar4 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(pWVar10.heard,10,&iStack_78,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
		if (bVar4) {
			if (iStack_78 == 0x11) {
				if (__this_01.heard == null) goto LAB_029e5448;
				pMVar18 = Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__;
				bVar4 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(__this_01.heard,10,&iStack_78,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
				if (bVar4) {
					bVar4 = iStack_78 == 0x11;
				}
				else {
					bVar4 = false;
				}
			}
			else {
				bVar4 = false;
			}
			if (__this_04 == null) goto LAB_029e5448;
		}
		else {
			bVar4 = false;
		}
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,"CAS 'never set' from a client: applied, everybody incl. the requester hears it",pMVar18);
		if (pWVar10.reg == null) goto LAB_029e5448;
		iVar6 = __this_01.events;
		iVar7 = pWVar10.events;
		pMVar18 = 0x0;
		Wardraft_Network_HolderRegistry.CompareAndSet(pWVar10.reg,10,false,0,9);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_02);
		bVar4 = false;
		if (pWVar10.events == iVar7) {
			if (__this_01.events == iVar6) {
				if (*ppWVar21 == null) goto LAB_029e5448;
				pMVar18 = 0x0;
				bVar4 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar21,10,&iStack_78);
				if (bVar4) {
					bVar4 = iStack_78 == 0x11;
				}
				else {
					bVar4 = false;
				}
			}
			else {
				bVar4 = false;
			}
			if (__this_04 == null) goto LAB_029e5448;
		}
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,"CAS 'never set' on a set value fails: nothing changes, nobody hears anything",pMVar18);
		if (*ppWVar21 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.CompareAndSet(*ppWVar21,10,true,99,8);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_03);
		if (*ppWVar21 == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		bVar4 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar21,10,&iStack_78);
		if (bVar4) {
			if (iStack_78 == 0x11) {
				if (__this_01.reg == null) goto LAB_029e5448;
				pMVar18 = 0x0;
				bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_01.reg,10,&iStack_78);
				if (bVar4) {
					bVar4 = iStack_78 == 0x11;
				}
				else {
					bVar4 = false;
				}
			}
			else {
				bVar4 = false;
			}
			if (__this_04 == null) goto LAB_029e5448;
		}
		else {
			bVar4 = false;
		}
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,"CAS with the wrong expected value fails",pMVar18);
		if (*ppWVar21 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.CompareAndSet(*ppWVar21,10,true,0x11,8);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_04);
		if (*ppWVar21 == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		bVar4 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar21,10,&iStack_78);
		if (bVar4) {
			if (iStack_78 == 8) {
				if (__this_01.reg == null) goto LAB_029e5448;
				pMVar18 = 0x0;
				bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_01.reg,10,&iStack_78);
				if ((bVar4) && (iStack_78 == 8)) {
					if (__this_01.heard == null) goto LAB_029e5448;
					iVar6 = System_Collections_Generic_Dictionary<int,_int>.get_Item(__this_01.heard,10,  Method_System_Collections_Generic_Dictionary<int,_int>_get_Item__);
					bVar4 = iVar6 == 8;
				}
				else {
					bVar4 = false;
				}
			}
			else {
				bVar4 = false;
			}
			if (__this_04 == null) goto LAB_029e5448;
		}
		else {
			bVar4 = false;
		}
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,"CAS with the right expected value: applied everywhere",pMVar18);
		if (*ppWVar21 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Set(*ppWVar21,0x14,0);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_05);
		if (*ppWVar21 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.CompareAndSet(*ppWVar21,0x14,true,0,10);
		if (__this_01.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.CompareAndSet(__this_01.reg,0x14,true,0,0x11);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_06);
		if (*ppWVar21 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.TryGet(*ppWVar21,0x14,(int *)((long)&uStack_80 + 4));
		if (__this_01.reg == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		Wardraft_Network_HolderRegistry.TryGet(__this_01.reg,0x14,(int *)&uStack_80);
		if (uStack_80._4_4_ == (int)uStack_80) {
			if (uStack_80._4_4_ == 10) {
				bVar4 = true;
			}
			else {
				bVar4 = uStack_80._4_4_ == 0x11;
			}
		}
		else {
			bVar4 = false;
		}
		iStack_84 = uStack_80._4_4_;
		pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_84);
		pSVar13 = System_String.Format("two grabs at the same moment: exactly one wins, both agree (value {0})",pIVar12);
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,pSVar13,pMVar18);
		pSVar14 =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
		System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(pSVar14, Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
		SStack_90.key = 0;
		SStack_90.value = 0;
		System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_90,0x1e,8, Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
		pMVar18 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
		if (pSVar14 == null) goto LAB_029e5448;
		pSVar20 = pSVar14._items;
		pSVar14._version = pSVar14._version + 1;
		if (pSVar20 == null) goto LAB_029e5448;
		uVar2 = pSVar14._size;
		if (uVar2 < (uint)pSVar20.Length) {
			pSVar14._size = uVar2 + 1;
			pSVar20[(int)uVar2] = SStack_90;
		}
		else {
			System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(pSVar14,SStack_90, *(MethodInfo_33B59CC **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
		}
		SStack_98.key = 0;
		SStack_98.value = 0;
		System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_98,0x1f,0x10, Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
		pMVar18 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
		pSVar20 = pSVar14._items;
		pSVar14._version = pSVar14._version + 1;
		if (pSVar20 == null) goto LAB_029e5448;
		uVar2 = pSVar14._size;
		if (uVar2 < (uint)pSVar20.Length) {
			pSVar14._size = uVar2 + 1;
			pSVar20[(int)uVar2] = SStack_98;
		}
		else {
			System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(pSVar14,SStack_98, *(MethodInfo_33B59CC **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
		}
		SStack_a0.key = 0;
		SStack_a0.value = 0;
		System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_a0,0x20,0, Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
		pMVar18 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
		pSVar20 = pSVar14._items;
		pSVar14._version = pSVar14._version + 1;
		if (pSVar20 == null) goto LAB_029e5448;
		uVar2 = pSVar14._size;
		if (uVar2 < (uint)pSVar20.Length) {
			pSVar14._size = uVar2 + 1;
			pSVar20[(int)uVar2] = SStack_a0;
		}
		else {
			System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(pSVar14,SStack_a0, *(MethodInfo_33B59CC **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
		}
		if (__this_01.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.SetMany(__this_01.reg, pSVar14);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_07);
		if (*ppWVar21 == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		bVar4 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar21,0x1f,&iStack_78);
		if (bVar4) {
			if (iStack_78 == 0x10) {
				if (*ppWVar21 == null) goto LAB_029e5448;
				pMVar18 = 0x0;
				bVar4 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar21,0x20,&iStack_78);
				if (bVar4) {
					if (iStack_78 != 0) goto LAB_029e4684;
					if (__this_01.heard == null) goto LAB_029e5448;
					bVar4 = System_Collections_Generic_Dictionary<int,_int>.ContainsKey(__this_01.heard,0x1e,  Method_System_Collections_Generic_Dictionary<int,_int>_ContainsKey__);
				}
				else {
					bVar4 = false;
				}
			}
			else {
		LAB_029e4684:
				bVar4 = false;
			}
			if (__this_04 == null) goto LAB_029e5448;
		}
		else {
			bVar4 = false;
		}
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,"batched unconditional set (spawns): one message, all values everywhere",pMVar18);
		pSVar14 =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
		System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(pSVar14, Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
		iVar6 = 1000;
		do {
			SStack_90.key = 0;
			SStack_90.value = 0;
			System_Collections_Generic_KeyValuePair<int,_int>.ctor(&SStack_90,iVar6,0x13,  Method_System_Collections_Generic_KeyValuePair<int,_int>__ctor__);
			pMVar18 = Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_Add__;
			if (pSVar14 == null) goto LAB_029e5448;
			pSVar20 = pSVar14._items;
			pSVar14._version = pSVar14._version + 1;
			if (pSVar20 == null) goto LAB_029e5448;
			uVar2 = pSVar14._size;
			if (uVar2 < (uint)pSVar20.Length) {
				pSVar14._size = uVar2 + 1;
				pSVar20[(int)uVar2] = SStack_90;
			}
			else {
				System_Collections_Generic_List<KeyValuePair<int,_int>>.AddWithResize(pSVar14,SStack_90, *(MethodInfo_33B59CC **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
			}
			iVar6 = iVar6 + 1;
		} while (iVar6 != 0x46a);
		__this_00.maxPayload = 0;
		if (__this_01.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.SetMany(__this_01.reg, pSVar14);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_08);
		if (*ppWVar21 == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		bVar4 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar21,0x469,&iStack_78);
		if ((bVar4) && (iStack_78 == 0x13)) {
			if (__this_01.reg == null) goto LAB_029e5448;
			pMVar18 = 0x0;
			bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_01.reg,1000,&iStack_78);
			if (bVar4) {
				if (iStack_78 == 0x13) {
					bVar4 = __this_00.maxPayload < 0x191;
				}
				else {
					bVar4 = false;
				}
			}
			else {
				bVar4 = false;
			}
		}
		else {
			bVar4 = false;
		}
		SStack_90.key = __this_00.maxPayload;
		pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_90);
		pSVar13 = System_String.Format("130-value batch: applied everywhere, biggest holder message {0} B (must be <= 400)",pIVar12);
		if (__this_04 == null) goto LAB_029e5448;
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,pSVar13,pMVar18);
		__this_02 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(__this_02,__this_00,3,pMVar18);
		pMVar3 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar11 = __this_00.peers;
		if (pSVar11 == null) goto LAB_029e5448;
		pWVar19 = pSVar11._items;
		pSVar11._version = pSVar11._version + 1;
		if (pWVar19 == null) goto LAB_029e5448;
		uVar2 = pSVar11._size;
		if (uVar2 < (uint)pWVar19.Length) {
			pSVar11._size = uVar2 + 1;
			pWVar19[(int)uVar2] = __this_02;
			func_0x026009b8(pWVar19.m_Items + (int)uVar2,__this_02);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar11,__this_02, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
		}
		if ((__this_02 == null) || (__this_02.reg == null)) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Tick(__this_02.reg,0.0);
		if (__this_02.reg == null) goto LAB_029e5448;
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,__this_02.reg._Ready_k__BackingField == false,"a late joiner is not Ready before the table arrives (its item network stays off)",pMVar18);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_09);
		if (pIVar8 == null) goto LAB_029e5448;
		*(undefined4 *)&pIVar8[1].klass = 0;
		pWVar23 = __this_02.reg;
		pSVar15 = func_0x02600c80(System_Action<int,_int>_TypeInfo);
		pMVar18 = 0x0;
		System_Action<int,_int>.ctor(pSVar15,pIVar8, (longlong)Method_Wardraft_Dev_HolderRegistrySelfTest_<>c__DisplayClass18_0_<Test>b__0__,null);
		if (pWVar23 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.ReadAll(pWVar23,pSVar15);
		if (__this_02.reg == null) goto LAB_029e5448;
		if (__this_02.reg._Ready_k__BackingField == false) {
		LAB_029e49b8:
			bVar4 = false;
		}
		else {
			if (*ppWVar21 == null) goto LAB_029e5448;
			iVar6 = *(int *)&pIVar8[1].klass;
			iVar7 = Wardraft_Network_HolderRegistry.get_Count(*ppWVar21);
			if (iVar6 != iVar7) goto LAB_029e49b8;
			if (__this_02.reg == null) goto LAB_029e5448;
			pMVar18 = 0x0;
			bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_02.reg,10,&iStack_78);
			if (bVar4) {
				bVar4 = iStack_78 == 8;
			}
			else {
				bVar4 = false;
			}
		}
		SStack_90.key = *(int *)&pIVar8[1].klass;
		pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_90);
		pSVar13 = System_String.Format("late joiner got the whole table ({0} values)",pIVar12);
		if (__this_04 == null) goto LAB_029e5448;
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,pSVar13,pMVar18);
		if (__this_00.maxPayload < 0x191) {
			if (__this_02.reg == null) goto LAB_029e5448;
			pMVar18 = 0x0;
			bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_02.reg,0x469,&iStack_78);
			if (!bVar4) goto LAB_029e4a3c;
			bVar4 = iStack_78 == 0x13;
		}
		else {
		LAB_029e4a3c:
			bVar4 = false;
		}
		SStack_90.key = __this_00.maxPayload;
		pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_90);
		pSVar13 = System_String.Format("(hotfix76 B) the table came in small messages (biggest {0} B) and complete",pIVar12);
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,pSVar13,pMVar18);
		if (*ppWVar21 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Set(*ppWVar21,0x9000,0);
		if (*ppWVar21 == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		Wardraft_Network_HolderRegistry.Set(*ppWVar21,0x9001,0);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_10);
		pWVar23 = *ppWVar21;
		if ((Wardraft_Dev_HolderRegistrySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_05 = Wardraft_Dev_HolderRegistrySelfTest_<>c.__9__18_1;
		if (__this_05 == null) {
			if ((Wardraft_Dev_HolderRegistrySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Dev_HolderRegistrySelfTest_<>c.__9;
			__this_05 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			pMVar18 = 0x0;
			System_Func<int,_bool>.ctor(__this_05,object, (longlong)Method_Wardraft_Dev_HolderRegistrySelfTest_<>c_<Test>b__18_1__, 0x0);
			ppSVar16 = &Wardraft_Dev_HolderRegistrySelfTest_<>c.__9__18_1;
			*ppSVar16 = __this_05;
			func_0x026009b8(ppSVar16,__this_05);
		}
		if (pWVar23 == null) goto LAB_029e5448;
		ppSVar16 = &pWVar23.KeepZeroEntry;
		*ppSVar16 = __this_05;
		func_0x026009b8(ppSVar16,__this_05);
		__this_03 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(__this_03,__this_00,4,pMVar18);
		pMVar18 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar11 = __this_00.peers;
		if (pSVar11 == null) goto LAB_029e5448;
		pWVar19 = pSVar11._items;
		pSVar11._version = pSVar11._version + 1;
		if (pWVar19 == null) goto LAB_029e5448;
		uVar2 = pSVar11._size;
		if (uVar2 < (uint)pWVar19.Length) {
			pSVar11._size = uVar2 + 1;
			pWVar19[(int)uVar2] = __this_03;
			func_0x026009b8(pWVar19.m_Items + (int)uVar2,__this_03);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar11,__this_03, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
		}
		if ((__this_03 == null) || (__this_03.reg == null)) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Tick(__this_03.reg,0.0);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_11);
		*(undefined4 *)((long)&pIVar8[1].klass + 4) = 0;
		pWVar23 = __this_03.reg;
		pSVar15 = func_0x02600c80(System_Action<int,_int>_TypeInfo);
		System_Action<int,_int>.ctor(pSVar15,pIVar8, (longlong)Method_Wardraft_Dev_HolderRegistrySelfTest_<>c__DisplayClass18_0_<Test>b__2__,null);
		if (pWVar23 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.ReadAll(pWVar23,pSVar15);
		pWVar23 = __this_03.reg;
		if (pWVar23 == null) goto LAB_029e5448;
		if ((pWVar23._Ready_k__BackingField == false) || (bVar4 = Wardraft_Network_HolderRegistry.TryGet(pWVar23,0x9000,&iStack_78), bVar4)) {
			bVar4 = false;
		}
		else {
			if (__this_03.reg == null) goto LAB_029e5448;
			bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_03.reg,0x9001,&iStack_78);
			if (bVar4) {
				if (iStack_78 == 0) {
					if (*ppWVar21 == null) goto LAB_029e5448;
					iVar6 = *(int *)((long)&pIVar8[1].klass + 4);
					iVar7 = Wardraft_Network_HolderRegistry.get_Count(*ppWVar21);
					bVar4 = iVar6 == iVar7 + -1;
				}
				else {
					bVar4 = false;
				}
			}
			else {
				bVar4 = false;
			}
		}
		SStack_90.key = *(int *)((long)&pIVar8[1].klass + 4);
		pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_90);
		if (*ppWVar21 == null) goto LAB_029e5448;
		iVar6 = Wardraft_Network_HolderRegistry.get_Count(*ppWVar21);
		SStack_98.key = iVar6;
		arg1 = func_0x02600b74(int_TypeInfo,&SStack_98);
		pMVar18 = 0x0;
		pSVar13 = System_String.Format("(hotfix76 B) pruned table: gone id left out, kept id sent ({0} of {1})",pIVar12,arg1);
		if (__this_04 == null) goto LAB_029e5448;
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,pSVar13,pMVar18);
		if (*ppWVar21 == null) goto LAB_029e5448;
		ppSVar16 = &(*ppWVar21).KeepZeroEntry;
		*ppSVar16 = 0x0;
		func_0x026009b8(ppSVar16,0);
		if (__this_01.reg == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		Wardraft_Network_HolderRegistry.Set(__this_01.reg,0x28,0x11);
		pWVar10.alive = false;
		if (__this_00.queue == null) goto LAB_029e5448;
		System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_object>>.Clear(__this_00.queue,  Method_System_Collections_Generic_Queue<ValueTuple<int,_int,_byte,_byte[]>>_Clear__);
		__this_00.master = 2;
		fStack_74 = 0.1;
		if (__this_01.reg == null) goto LAB_029e5448;
		fVar24 = 0.1;
		Wardraft_Network_HolderRegistry.Tick(__this_01.reg,0.1);
		if (__this_02.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Tick(__this_02.reg,0.1);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_12);
		pWVar23 = __this_01.reg;
		if (pWVar23 == null) goto LAB_029e5448;
		if (pWVar23._Ready_k__BackingField == false) {
		LAB_029e4e04:
			bVar4 = false;
		}
		else {
			pMVar18 = 0x0;
			bVar4 = Wardraft_Network_HolderRegistry.TryGet(pWVar23,0x28,&iStack_78);
			if (!bVar4) goto LAB_029e4e04;
			if (iStack_78 == 0x11) {
				if (__this_02.reg == null) goto LAB_029e5448;
				pMVar18 = 0x0;
				bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_02.reg,0x28,&iStack_78);
				if (bVar4) {
					bVar4 = iStack_78 == 0x11;
				}
				else {
					bVar4 = false;
				}
			}
			else {
				bVar4 = false;
			}
		}
		if (__this_04 == null) goto LAB_029e5448;
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,"master left: B is the new master, the lost set was re-sent and applied, C has it",pMVar18);
		if (__this_02.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.CompareAndSet(__this_02.reg,10,true,8,0x1a);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_13);
		if (__this_01.reg == null) goto LAB_029e5448;
		pMVar18 = 0x0;
		bVar4 = Wardraft_Network_HolderRegistry.TryGet(__this_01.reg,10,&iStack_78);
		bVar5 = false;
		if ((bVar4) && (iStack_78 == 0x1a)) {
			if (__this_02.reg == null) goto LAB_029e5448;
			pMVar18 = 0x0;
			bVar5 = Wardraft_Network_HolderRegistry.TryGet(__this_02.reg,10,&iStack_78);
			bVar5 = bVar5 && iStack_78 == 0x1a;
		}
		if (__this_04 == null) goto LAB_029e5448;
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar5,"the new master runs compare-and-swap for everybody",pMVar18);
		__this_01.frozen = true;
		pWVar10 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(pWVar10,__this_00,5,pMVar18);
		pMVar3 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar11 = __this_00.peers;
		if (pSVar11 == null) goto LAB_029e5448;
		pWVar19 = pSVar11._items;
		pSVar11._version = pSVar11._version + 1;
		if (pWVar19 == null) goto LAB_029e5448;
		uVar2 = pSVar11._size;
		if (uVar2 < (uint)pWVar19.Length) {
			pSVar11._size = uVar2 + 1;
			pWVar19[(int)uVar2] = pWVar10;
			func_0x026009b8(pWVar19.m_Items + (int)uVar2,pWVar10);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar11,pWVar10, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
		}
		if (pWVar10 == null) goto LAB_029e5448;
		pWVar23 = pWVar10.reg;
		iVar6 = 3;
		do {
			if (pWVar23 == null) goto LAB_029e5448;
			Wardraft_Network_HolderRegistry.Tick(pWVar23,fVar24);
			Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_14);
			pWVar23 = pWVar10.reg;
			iVar6 = iVar6 + -1;
			fVar24 = fVar24 + 2.0;
		} while (iVar6 != 0);
		if (pWVar23 == null) goto LAB_029e5448;
		if (pWVar23._Ready_k__BackingField == false) {
			iVar6 = Wardraft_Network_HolderRegistry.get_Count(pWVar23);
			pWVar23 = pWVar10.reg;
			if (iVar6 != 0) {
				if (pWVar23 == null) goto LAB_029e5448;
				goto LAB_029e4ff4;
			}
			if (pWVar23 == null) goto LAB_029e5448;
			bVar4 = pWVar23._TableRequests_k__BackingField == 3;
		}
		else {
		LAB_029e4ff4:
			bVar4 = false;
		}
		SStack_90.key = pWVar23._TableRequests_k__BackingField;
		pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_90);
		pSVar13 = System_String.Format("(S1) frozen master: the joiner keeps asking every 2 s ({0} requests), not Ready, no table invented",pIVar12);
		Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,pSVar13,pMVar18);
		fVar24 = fVar24 + -1.5;
		__this_00.master = 3;
		fStack_74 = fVar24;
		if (__this_02.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Tick(__this_02.reg,fVar24);
		if (pWVar10.reg == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.Tick(pWVar10.reg,fVar24);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_15);
		*(undefined4 *)&pIVar8[1].monitor = 0;
		pWVar23 = pWVar10.reg;
		pSVar15 = func_0x02600c80(System_Action<int,_int>_TypeInfo);
		System_Action<int,_int>.ctor(pSVar15,pIVar8, (longlong)Method_Wardraft_Dev_HolderRegistrySelfTest_<>c__DisplayClass18_0_<Test>b__3__,null);
		if (pWVar23 == null) goto LAB_029e5448;
		Wardraft_Network_HolderRegistry.ReadAll(pWVar23,pSVar15);
		if (pWVar10.reg == null) goto LAB_029e5448;
		if (pWVar10.reg._Ready_k__BackingField == false) {
		LAB_029e5154:
			bVar4 = false;
		}
		else {
			if (__this_02.reg == null) goto LAB_029e5448;
			iVar6 = *(int *)&pIVar8[1].monitor;
			iVar7 = Wardraft_Network_HolderRegistry.get_Count(__this_02.reg);
			if (iVar6 != iVar7) goto LAB_029e5154;
			if (pWVar10.reg == null) goto LAB_029e5448;
			bVar4 = Wardraft_Network_HolderRegistry.TryGet(pWVar10.reg,10,&iStack_78);
			if ((bVar4) && (iStack_78 == 0x1a)) {
				if (pWVar10.reg == null) goto LAB_029e5448;
				bVar4 = pWVar10.reg._TableRequests_k__BackingField == 4;
			}
			else {
				bVar4 = false;
			}
		}
		if (pWVar10.reg != null) {
			SStack_90.key = pWVar10.reg._TableRequests_k__BackingField;
			pIVar12 = func_0x02600b74(int_TypeInfo,&SStack_90);
			SStack_98.key = *(int *)&pIVar8[1].monitor;
			pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_98);
			pMVar18 = 0x0;
			pSVar13 = System_String.Format("(S1) master replaced: the joiner asked the new master at once (request {0}) and has the whole table ({1} values)",pIVar12,pIVar8);
			if (__this_04 != null) {
				Wardraft_Dev_HolderRegistrySelfTest.Check(__this_04,bVar4,pSVar13,pMVar18);
				__this_01.frozen = false;
				Wardraft_Dev_HolderRegistrySelfTest.PendingRows(__this_04,&fStack_74,pSVar13);
				pSVar9 = __this_04.report;
				pSVar13 = "ALL PASSED";
				if (__this_04.failures != 0) {
					SStack_90.key = __this_04.failures;
					pIVar8 = func_0x02600b74(int_TypeInfo,&SStack_90);
					pSVar13 = System_String.Format("{0} FAILED",pIVar8);
				}
				if (pSVar9 != null) {
					System_Text_StringBuilder.AppendLine(pSVar9,pSVar13);
					pSVar9 = *ppSVar22;
					if (pSVar9 != null) {
						pSVar13 =  (*(pSVar9.klass.vtable)._3_ToString.methodPtr) (pSVar9,(pSVar9.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HolderRegistrySelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HolderRegistrySelfTest._LastReport_k__BackingField = pSVar13;
						func_0x026009b8(Wardraft_Dev_HolderRegistrySelfTest_TypeInfo.static_fields,pSVar13);
						iVar6 = __this_04.failures;
						if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar17 = Wardraft_Dev_HolderRegistrySelfTest_TypeInfo;
						Wardraft_Dev_HolderRegistrySelfTest._Failures_k__BackingField = iVar6;
						if ((pWVar17._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar17 = Wardraft_Dev_HolderRegistrySelfTest_TypeInfo;
						}
						pSVar13 = pWVar17.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar13);
						if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HolderRegistrySelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
		}
		LAB_029e5448:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolderRegistrySelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HolderRegistrySelfTest : MonoBehaviour // TypeDefIndex: 1119
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HolderRegistrySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HolderRegistrySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HolderRegistrySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HolderRegistrySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HolderRegistrySelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HolderRegistrySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HolderRegistrySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HolderRegistrySelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HolderRegistrySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HolderRegistrySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HolderRegistrySelfTest._Failures_k__BackingField = value;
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
		__this_00 = this.report;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	[ContextMenu("Run Test")]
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

		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HolderRegistrySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HolderRegistrySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HolderRegistrySelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(HolderRegistrySelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_<Test>d__18_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void PendingRows(ref float now)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_Dev_HolderRegistrySelfTest_Net_o *__this_00;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_o *__this_01;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_o *__this_02;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_o *__this_03;
		System_Collections_Generic_List_HolderRegistrySelfTest_Peer__o *pSVar6;
		Wardraft_Network_HolderRegistry_o *pWVar7;
		Il2CppObject *pIVar8;
		System_String_o *pSVar9;
		Il2CppObject *arg1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *method_11;
		MethodInfo *method_12;
		MethodInfo *in_x3;
		MethodInfo *pMVar10;
		Wardraft_Dev_HolderRegistrySelfTest_Peer_array *pWVar11;
		Wardraft_Network_HolderRegistry_o **ppWVar12;
		float fVar13;
		undefined1 auVar14 [16];
		int iStack_74;
		int iStack_68;
		int iStack_64;

		iStack_64 = 0;
		auVar14 = func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Net_TypeInfo);
		__this_00 = auVar14._0_8_;
		Wardraft_Dev_HolderRegistrySelfTest_Net.ctor(__this_00,auVar14._8_8_);
		if (__this_00 == null) goto LAB_029e3460;
		__this_00.master = 1;
		__this_01 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(__this_01,__this_00,1,in_x3);
		__this_02 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(__this_02,__this_00,2,in_x3);
		__this_03 =  func_0x02600c80(Wardraft_Dev_HolderRegistrySelfTest_Peer_TypeInfo);
		Wardraft_Dev_HolderRegistrySelfTest_Peer.ctor(__this_03,__this_00,3,in_x3);
		pMVar10 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar6 = __this_00.peers;
		if (pSVar6 == null) goto LAB_029e3460;
		pWVar11 = pSVar6._items;
		pSVar6._version = pSVar6._version + 1;
		if (pWVar11 == null) goto LAB_029e3460;
		uVar1 = pSVar6._size;
		if (uVar1 < (uint)pWVar11.Length) {
			pSVar6._size = uVar1 + 1;
			pWVar11[(int)uVar1] = __this_01;
			func_0x026009b8(pWVar11.m_Items + (int)uVar1,__this_01);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar6,__this_01, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
		}
		pMVar10 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar6 = __this_00.peers;
		if (pSVar6 == null) goto LAB_029e3460;
		pWVar11 = pSVar6._items;
		pSVar6._version = pSVar6._version + 1;
		if (pWVar11 == null) goto LAB_029e3460;
		uVar1 = pSVar6._size;
		if (uVar1 < (uint)pWVar11.Length) {
			pSVar6._size = uVar1 + 1;
			pWVar11[(int)uVar1] = __this_02;
			func_0x026009b8(pWVar11.m_Items + (int)uVar1,__this_02);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar6,__this_02, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
		}
		pMVar10 = Method_System_Collections_Generic_List<HolderRegistrySelfTest_Peer>_Add__;
		pSVar6 = __this_00.peers;
		if (pSVar6 == null) goto LAB_029e3460;
		pWVar11 = pSVar6._items;
		pSVar6._version = pSVar6._version + 1;
		if (pWVar11 == null) goto LAB_029e3460;
		uVar1 = pSVar6._size;
		if (uVar1 < (uint)pWVar11.Length) {
			pSVar6._size = uVar1 + 1;
			pWVar11[(int)uVar1] = __this_03;
			func_0x026009b8(pWVar11.m_Items + (int)uVar1,__this_03);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar6,__this_03, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
		}
		if (((__this_01 == null) || (__this_01.reg == null)) || (Wardraft_Network_HolderRegistry.Tick(__this_01.reg,*now), __this_02 == null)) goto LAB_029e3460;
		ppWVar12 = &__this_02.reg;
		if (((*ppWVar12 == null) || (Wardraft_Network_HolderRegistry.Tick(*ppWVar12,*now), __this_03 == null)) || (__this_03.reg == null)) goto LAB_029e3460;
		Wardraft_Network_HolderRegistry.Tick(__this_03.reg,*now);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_00);
		if (*ppWVar12 == null) goto LAB_029e3460;
		Wardraft_Network_HolderRegistry.Set(*ppWVar12,0x32,0x15);
		if (*ppWVar12 == null) goto LAB_029e3460;
		Wardraft_Network_HolderRegistry.Set(*ppWVar12,0x48,0x11);
		if (*ppWVar12 == null) goto LAB_029e3460;
		pMVar10 = 0x0;
		Wardraft_Network_HolderRegistry.CompareAndSet(*ppWVar12,0x50,false,0,0x11);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_01);
		if (*ppWVar12 == null) goto LAB_029e3460;
		iVar4 = Wardraft_Network_HolderRegistry.get_PendingCount(*ppWVar12);
		Wardraft_Dev_HolderRegistrySelfTest.Check(this,iVar4 == 0,"(S4b) echoed set / CAS: nothing left pending",pMVar10);
		if (*ppWVar12 == null) goto LAB_029e3460;
		pMVar10 = 0x19;
		Wardraft_Network_HolderRegistry.CompareAndSet(*ppWVar12,0x50,true,0x19,0x12);
		Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_02);
		if (*ppWVar12 == null) goto LAB_029e3460;
		iVar4 = Wardraft_Network_HolderRegistry.get_PendingCount(*ppWVar12);
		if (iVar4 == 0) {
			if (*ppWVar12 == null) goto LAB_029e3460;
			pMVar10 = 0x0;
			bVar2 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar12,0x50,&iStack_64);
			if (!bVar2) goto LAB_029e2d38;
			bVar2 = iStack_64 == 0x11;
		}
		else {
		LAB_029e2d38:
			bVar2 = false;
		}
		if (this != null) {
			Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar2,"(S4b) refused CAS: answered by the master's real value, not pending",pMVar10);
			if (__this_03.reg != null) {
				Wardraft_Network_HolderRegistry.CompareAndSet(__this_03.reg,0x48,true,0x11,0x19);
				Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_03);
				__this_01.alive = false;
				if (*ppWVar12 != null) {
					Wardraft_Network_HolderRegistry.Set(*ppWVar12,0x32,0);
					if (*ppWVar12 != null) {
						Wardraft_Network_HolderRegistry.CompareAndSet(*ppWVar12,0x5a,false,0,0x11);
						if (*ppWVar12 != null) {
							Wardraft_Network_HolderRegistry.Set(*ppWVar12,0x46,0x11);
							if (*ppWVar12 != null) {
								Wardraft_Network_HolderRegistry.Set(*ppWVar12,0x46,0x13);
								if (*ppWVar12 != null) {
									pMVar10 = 0x0;
									Wardraft_Network_HolderRegistry.Set(*ppWVar12,0x49,0x11);
									Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_04);
									pWVar7 = *ppWVar12;
									if (pWVar7 != null) {
										iVar4 = pWVar7._Resent_k__BackingField;
										iVar5 = 0x12;
										do {
											fVar13 = *now;
											*now = fVar13 + 0.5;
											if (pWVar7 == null) goto LAB_029e3460;
											Wardraft_Network_HolderRegistry.Tick(pWVar7,fVar13 + 0.5);
											if (__this_03.reg == null) goto LAB_029e3460;
											Wardraft_Network_HolderRegistry.Tick(__this_03.reg,*now);
											Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_05);
											pWVar7 = *ppWVar12;
											iVar5 = iVar5 + -1;
										} while (iVar5 != 0);
										if (pWVar7 != null) {
											iVar5 = Wardraft_Network_HolderRegistry.get_PendingCount(pWVar7);
											pWVar7 = *ppWVar12;
											if (iVar5 == 4) {
												if (pWVar7 == null) goto LAB_029e3460;
												bVar2 = pWVar7._Resent_k__BackingField == iVar4;
											}
											else {
												if (pWVar7 == null) goto LAB_029e3460;
												bVar2 = false;
											}
											iStack_68 = Wardraft_Network_HolderRegistry.get_PendingCount(pWVar7);
											pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_68);
											pSVar9 = System_String.Format("(S4b) 9 s of a silent listed master: 4 requests still pending ({0}), none dropped by age",pIVar8);
											Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar2,pSVar9,pMVar10);
											__this_00.master = 3;
											if (__this_03.reg != null) {
												Wardraft_Network_HolderRegistry.Tick(__this_03.reg,*now);
												if (__this_03.reg != null) {
													pMVar10 = 0x0;
													Wardraft_Network_HolderRegistry.Set(__this_03.reg,0x49,0x1a);
													Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_06);
													if (*ppWVar12 != null) {
														Wardraft_Network_HolderRegistry.Tick(*ppWVar12,*now);
														Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_07);
														iVar5 = 6;
														do {
															fVar13 = *now;
															*now = fVar13 + 0.5;
															if (*ppWVar12 == null) goto LAB_029e3460;
															Wardraft_Network_HolderRegistry.Tick(*ppWVar12,fVar13 + 0.5);
															if (__this_03.reg == null) goto LAB_029e3460;
															Wardraft_Network_HolderRegistry.Tick(__this_03.reg,*now);
															Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_08);
															iVar5 = iVar5 + -1;
														} while (iVar5 != 0);
														if (*ppWVar12 != null) {
															iVar4 = (*ppWVar12)._Resent_k__BackingField - iVar4;
															iStack_68 = iVar4;
															pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_68);
															pSVar9 = System_String.Format("(S4b) master changed: the knife set, the CAS and the newest set of item 70 re-sent exactly once ({0}), item 73 not",pIVar8);
															Wardraft_Dev_HolderRegistrySelfTest.Check(this,iVar4 == 3,pSVar9,pMVar10);
															if (__this_03.reg != null) {
																pMVar10 = 0x0;
																bVar2 = Wardraft_Network_HolderRegistry.TryGet(__this_03.reg,0x32,&iStack_64);
																bVar3 = false;
																if ((bVar2) && (iStack_64 == 0)) {
																	if (*ppWVar12 == null) goto LAB_029e3460;
																	pMVar10 = 0x0;
																	bVar3 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar12,0x32,&iStack_64);
																	bVar3 = bVar3 && iStack_64 == 0;
																}
																if (this != null) {
																	Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar3,"(S4b) set into the 9 s gap: applied by the new master, both tables have it (no ghost holder)",pMVar10);
																	if (__this_03.reg != null) {
																		pMVar10 = 0x0;
																		bVar2 = Wardraft_Network_HolderRegistry.TryGet(__this_03.reg,0x5a,&iStack_64);
																		bVar3 = false;
																		if ((bVar2) && (iStack_64 == 0x11)) {
																			if (*ppWVar12 == null) goto LAB_029e3460;
																			pMVar10 = 0x0;
																			bVar3 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar12,0x5a,&iStack_64);
																			bVar3 = bVar3 && iStack_64 == 0x11;
																		}
																		if (this != null) {
																			Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar3,"(S4b) CAS into the 9 s gap: applied by the new master",pMVar10);
																			if (__this_03.reg != null)
																			{
																				pMVar10 = 0x0;
																				bVar2 = Wardraft_Network_HolderRegistry.TryGet(__this_03.reg,0x46,&iStack_64);
																				bVar3 = false;
																				if ((bVar2) && (iStack_64 == 0x13)) {
																					if (*ppWVar12 == null) goto LAB_029e3460;
																					pMVar10 = 0x0;
																					bVar3 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar12,0x46,&iStack_64);
																					bVar3 = bVar3 && iStack_64 == 0x13;
																				}
																				if (this != null) {
																					Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar3,"(S4b) two requests for one item: only the newer one applied",pMVar10);
																					if (__this_03.reg != null) {
																						pMVar10 = 0x0;
																						bVar2 = Wardraft_Network_HolderRegistry.TryGet(__this_03.reg,0x49,&iStack_64);
																						bVar3 = false;
																						if ((bVar2) && (iStack_64 == 0x1a)) {
																							if (*ppWVar12 == null) goto LAB_029e3460;
																							pMVar10 = 0x0;
																							bVar3 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar12,0x49,&iStack_64);
																							bVar3 = bVar3 && iStack_64 == 0x1a;
																						}
																						if (this != null) {
																							Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar3,"(S4b) newer value wins: the new master's own value of item 73 is not overwritten by our lost set",pMVar10);
																							if (__this_03.reg != null) {
																								pMVar10 = 0x0;
																								bVar2 = Wardraft_Network_HolderRegistry.TryGet(__this_03.reg,0x48,&iStack_64);
																								bVar3 = false;
																								if ((bVar2) && (iStack_64 == 0x19)) {
																									if (*ppWVar12 == null) goto LAB_029e3460;
																									pMVar10 = 0x0;
																									bVar3 = Wardraft_Network_HolderRegistry.TryGet(*ppWVar12,0x48,&iStack_64);
																									bVar3 = bVar3 && iStack_64 == 0x19;
																								}
																								if (this != null) {
																									Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar3,"(S4b) an echoed set is never replayed over a newer grab (item 72 stays P3's)", pMVar10);
																									if (*ppWVar12 != null) {
																										iVar4 = Wardraft_Network_HolderRegistry.get_PendingCount(*ppWVar12);
																										pWVar7 = *ppWVar12;
																										if (iVar4 == 0) {
																											if (pWVar7 == null) goto LAB_029e3460;
																											bVar2 = pWVar7._PendingDropped_k__BackingField == 0;
																										}
																										else {
																											if (pWVar7 == null) goto LAB_029e3460;
																											bVar2 = false;
																										}
																										iStack_68 = Wardraft_Network_HolderRegistry.get_PendingCount(pWVar7);
																										pIVar8 =  func_0x02600b74(int_TypeInfo,&iStack_68);
																										if (*ppWVar12 != null) {
																											iStack_74 = (*ppWVar12). _PendingDropped_k__BackingField;
																											arg1 =  func_0x02600b74(int_TypeInfo,&iStack_74);
																											pMVar10 = 0x0;
																											pSVar9 = System_String.Format("(S4b) everything answered after the change ({0} pending, {1} dropped by the bound)",pIVar8,arg1);
																											Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar2,pSVar9,pMVar10);
																											__this_00.master = 2;
																											if (__this_03.reg != null) {
																												Wardraft_Network_HolderRegistry.Tick(__this_03.reg,*now);
																												if (*ppWVar12 != null)
																												{
																													Wardraft_Network_HolderRegistry.Tick(*ppWVar12,*now);

																										Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_09);
																										if (__this_03.reg != null) {
																											Wardraft_Network_HolderRegistry.Set(__this_03.reg,0x5f,0x19);
																											Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_10);
																											__this_02.alive = false;
																											if (__this_03.reg != null) {
																												pMVar10 = 0x9;
																												Wardraft_Network_HolderRegistry.CompareAndSet(__this_03.reg,0x5f,true,9,0x1a);
																												Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_11);
																												pWVar7 = __this_03.reg;
																												if (pWVar7 != null) {
																											iVar4 = pWVar7._Resent_k__BackingField;
																											iVar5 = pWVar7._ResendSkipped_k__BackingField;
																											__this_00.master = 3;
																											Wardraft_Network_HolderRegistry.Tick(pWVar7,*now);
																											Wardraft_Dev_HolderRegistrySelfTest_Net.Pump(__this_00,method_12);
																											pWVar7 = __this_03.reg;
																											if (pWVar7 != null) {
																												if ((pWVar7._Resent_k__BackingField == iVar4) && (pWVar7._ResendSkipped_k__BackingField == iVar5 + 1)) {
																													pMVar10 = 0x0;
																													bVar2 = Wardraft_Network_HolderRegistry.TryGet(pWVar7,0x5f,&iStack_64);
																										bVar2 = bVar2 && iStack_64 == 0x19;
																										}
																										else {
																											bVar2 = false;
																										}
																										if (this != null) {
																											Wardraft_Dev_HolderRegistrySelfTest.Check(this,bVar2,"(S4b) a CAS whose expected value our table does not hold is not re-sent as a different swap (value unchanged)", pMVar10);
																											return;
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029e3460:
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
		Wardraft_Dev_HolderRegistrySelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HolderRegistrySelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HolderRegistrySelfTest_TypeInfo.static_fields;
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

