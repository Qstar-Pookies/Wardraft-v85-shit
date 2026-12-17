// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.Client.<>c__DisplayClass25_0 // TypeDefIndex: 905
{
	// Fields
	public FakeItemServer.Client <>4__this; // 0x10
	public ItemMessage kind; // 0x18
	public byte[] payload; // 0x20
	public int targetActor; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Send>b__0()
	{
		int iVar1;
		int iVar2;
		byte bVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		Il2CppObject *__this_00;
		Il2CppObject *__this_01;
		System_Action_o *__this_02;
		MethodInfo *pMVar6;
		System_Byte_array *pSVar7;
		Wardraft_Dev_FakeItemServer_o *__this_03;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar8;
		void **ppvVar9;
		float fVar10;
		float fVar11;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;

		pWVar8 = this.__4__this;
		iVar1 = this.targetActor;
		pSVar7 = this.payload;
		iVar2 = pWVar8.Actor;
		bVar3 = this.kind;
		pMVar6 = (ulong)bVar3;
		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = pSVar7;
			*(byte *)&__this_00[1].klass = bVar3;
			*(int *)((long)&__this_00[1].klass + 4) = iVar2;
			func_0x026009b8(&__this_00[1].monitor,pSVar7);
			bVar5 = Wardraft_Dev_FakeItemServer.IsConnected(__this_03,*(int *)((long)&__this_00[1].klass + 4),pMVar6);
			if (bVar5) {
				if (__this_03.clients == null) goto LAB_0292c800;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_03.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
				SStack_90._index = SStack_a8._index;
				SStack_90._version = SStack_a8._version;
				SStack_90._list = SStack_a8._list;
				SStack_90._current = SStack_a8._current;
				while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__), pIVar4 = SStack_90._current, bVar5) {
					__this_01 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_1_TypeInfo);
					System_Object.ctor(__this_01);
					ppvVar9 = &__this_01[1].monitor;
					*ppvVar9 = __this_00;
					func_0x026009b8(ppvVar9,__this_00);
					if ((char)(((Il2CppClass_1 *)&pIVar4.klass).byval_arg).bits != '\0') {
						iVar2 = *(int *)&((Il2CppClass_1 *)&pIVar4.klass).namespaze;
						if ((iVar2 != *(int *)((long)*ppvVar9 + 0x14)) && (iVar1 == 0 || iVar2 == iVar1)) {
							__this_01[1].klass = pIVar4;
							func_0x026009b8(__this_01 + 1,pIVar4);
							fVar10 = UnityEngine_Time.get_time();
							fVar11 = __this_03.OneWayLatency;
							__this_02 = func_0x02600c80(System_Action_TypeInfo);
							pMVar6 = Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_1_<Broadcast>b__0__;
							System_Action.ctor(__this_02,__this_01, (longlong) Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_1_<Broadcast>b__0__);
							Wardraft_Dev_FakeItemServer.Enqueue(__this_03,fVar10 + fVar11,__this_02,pMVar6);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
			}
			return;
		}
		LAB_0292c800:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.Client.<>c__DisplayClass26_0 // TypeDefIndex: 906
{
	// Fields
	public FakeItemServer.Client <>4__this; // 0x10
	public int itemId; // 0x18
	public bool hasExpected; // 0x1C
	public int expected; // 0x20
	public int value; // 0x24

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <CompareAndSetHolder>b__0()
	{
		int iVar1;
		int iVar2;
		int key;
		Il2CppObject *pIVar3;
		bool bVar4;
		bool bVar5;
		Il2CppObject *__this_00;
		Il2CppObject *__this_01;
		System_Action_o *__this_02;
		MethodInfo *method_00;
		Wardraft_Dev_FakeItemServer_o *__this_03;
		float fVar6;
		float fVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_64;

		iVar1 = this.expected;
		iVar2 = this.value;
		bVar5 = this.hasExpected;
		key = this.itemId;
		iStack_64 = 0;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			*(int *)&__this_00[1].klass = key;
			*(int *)((long)&__this_00[1].klass + 4) = iVar2;
			if (__this_03.properties != null) {
				bVar4 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(__this_03.properties,key,&iStack_64,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
				if ((bVar5 & 1U) == 0) {
					if (bVar4) {
						return;
					}
				}
				else {
					if (iStack_64 != iVar1) {
						return;
					}
					if (!bVar4) {
						return;
					}
				}
				if (__this_03.properties != null) {
					System_Collections_Generic_Dictionary<int,_int>.set_Item(__this_03.properties,*(int *)&__this_00[1].klass, *(int *)((long)&__this_00[1].klass + 4),  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
					if (__this_03.clients != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_03.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
						SStack_80._index = SStack_98._index;
						SStack_80._version = SStack_98._version;
						SStack_80._list = SStack_98._list;
						SStack_80._current = SStack_98._current;
						while( true ) {
							bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
							pIVar3 = SStack_80._current;
							if (!bVar5) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
								return;
							}
							__this_01 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_TypeInfo);
							System_Object.ctor(__this_01);
							if (__this_01 == null) break;
							__this_01[1].monitor = __this_00;
							func_0x026009b8(&__this_01[1].monitor,__this_00);
							if ((char)(((Il2CppClass_1 *)&pIVar3.klass).byval_arg).bits != '\0') {
								__this_01[1].klass = pIVar3;
								func_0x026009b8(__this_01 + 1,pIVar3);
								fVar6 = UnityEngine_Time.get_time();
								fVar7 = __this_03.OneWayLatency;
								__this_02 = func_0x02600c80(System_Action_TypeInfo);
								method_00 = Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_<ApplyProperty>b__0__;
								System_Action.ctor(__this_02,__this_01, (longlong) Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_<ApplyProperty>b__0__);
								Wardraft_Dev_FakeItemServer.Enqueue(__this_03,fVar6 + fVar7,__this_02,method_00);
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.Client.<>c__DisplayClass27_0 // TypeDefIndex: 907
{
	// Fields
	public FakeItemServer.Client <>4__this; // 0x10
	public int itemId; // 0x18
	public int value; // 0x1C

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <SetHolder>b__0()
	{
		int iVar1;
		int iVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		Il2CppObject *__this_00;
		Il2CppObject *__this_01;
		System_Action_o *__this_02;
		MethodInfo *method_00;
		Wardraft_Dev_FakeItemServer_o *__this_03;
		float fVar5;
		float fVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		undefined4 uStack_64;

		if ((this.__4__this != null) && (__this_03 = this.__4__this.Server, __this_03 != null)) {
			iVar1 = this.itemId;
			iVar2 = this.value;
			uStack_64 = 0;
			SStack_80._list = 0x0;
			SStack_80._index = 0;
			SStack_80._version = 0;
			SStack_80._current = 0x0;
			__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_0_TypeInfo);
			System_Object.ctor(__this_00);
			if (__this_00 != null) {
				*(int *)&__this_00[1].klass = iVar1;
				*(int *)((long)&__this_00[1].klass + 4) = iVar2;
				if (__this_03.properties != null) {
					System_Collections_Generic_Dictionary<int,_int>.set_Item(__this_03.properties,*(int *)&__this_00[1].klass, *(int *)((long)&__this_00[1].klass + 4),  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
					if (__this_03.clients != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_03.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
						SStack_80._index = SStack_98._index;
						SStack_80._version = SStack_98._version;
						SStack_80._list = SStack_98._list;
						SStack_80._current = SStack_98._current;
						while( true ) {
							bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
							pIVar3 = SStack_80._current;
							if (!bVar4) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
								return;
							}
							__this_01 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_TypeInfo);
							System_Object.ctor(__this_01);
							if (__this_01 == null) break;
							__this_01[1].monitor = __this_00;
							func_0x026009b8(&__this_01[1].monitor,__this_00);
							if ((char)(((Il2CppClass_1 *)&pIVar3.klass).byval_arg).bits != '\0') {
								__this_01[1].klass = pIVar3;
								func_0x026009b8(__this_01 + 1,pIVar3);
								fVar5 = UnityEngine_Time.get_time();
								fVar6 = __this_03.OneWayLatency;
								__this_02 = func_0x02600c80(System_Action_TypeInfo);
								method_00 = Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_<ApplyProperty>b__0__;
								System_Action.ctor(__this_02,__this_01, (longlong) Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_<ApplyProperty>b__0__);
								Wardraft_Dev_FakeItemServer.Enqueue(__this_03,fVar5 + fVar6,__this_02,method_00);
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.Client.<>c__DisplayClass29_0 // TypeDefIndex: 908
{
	// Fields
	public List<KeyValuePair<int, int>> copy; // 0x10
	public FakeItemServer.Client <>4__this; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <SetHolders>b__0()
	{
		bool bVar1;
		Wardraft_Dev_FakeItemServer_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x6;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;
		System_Collections_Generic_List_Enumerator_T__o SStack_40;

		SStack_40._list = 0x0;
		SStack_40._index = 0;
		SStack_40._version = 0;
		SStack_40._current = 0x0;
		if (this.copy != null) {
			System_Collections_Generic_List<KeyValuePair<int,_int>>.GetEnumerator(&SStack_58,this.copy,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>_GetEnumerator__);
			SStack_40._index = SStack_58._index;
			SStack_40._version = SStack_58._version;
			SStack_40._list = SStack_58._list;
			SStack_40._current = SStack_58._current;
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<KeyValuePair<int,_int>>.MoveNext(&SStack_40,  Method_System_Collections_Generic_List_Enumerator<KeyValuePair<int,_int>>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<KeyValuePair<int,_int>>.Dispose(&SStack_40,  Method_System_Collections_Generic_List_Enumerator<KeyValuePair<int,_int>>_Dispose__);
					return;
				}
				if (this.__4__this == null) break;
				__this_00 = this.__4__this.Server;
				Wardraft_Dev_FakeItemServer.ApplyProperty(__this_00,(int)SStack_40._current,false,false,0,SStack_40._current._4_4_,in_x6);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}
}

// Namespace: 
public sealed class FakeItemServer.Client : IItemTransport // TypeDefIndex: 909
{
	// Fields
	public readonly FakeItemServer Server; // 0x10
	public readonly int Actor; // 0x18
	public ItemNetwork Core; // 0x20
	public bool Connected; // 0x28
	public Func<int, bool, Transform> HandLookup; // 0x30
	public float Rate; // 0x38
	public readonly Dictionary<ItemMessage, int> SentReliable; // 0x40
	public readonly Dictionary<ItemMessage, int> SentUnreliable; // 0x48
	public long SentBytes; // 0x50
	public int PropertyOps; // 0x58
	public Func<int, IStowRack> RackLookup; // 0x60

	// Properties
	public bool InRoom { get; }
	public bool Connecting { get; }
	public int LocalActor { get; }
	public int MasterActor { get; }
	public int ServerTimeMs { get; }
	public float SendRate { get; }

	// Methods

	public void .ctor(FakeItemServer server, int actor)
	{
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar1;

		this.Rate = 10.0;
		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<ItemMessage,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<ByteEnum,_int>.ctor(pSVar1, Method_System_Collections_Generic_Dictionary<ItemMessage,_int>__ctor__);
		this.SentReliable = pSVar1;
		func_0x026009b8(&this.SentReliable,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<ItemMessage,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<ByteEnum,_int>.ctor(pSVar1, Method_System_Collections_Generic_Dictionary<ItemMessage,_int>__ctor__);
		this.SentUnreliable = pSVar1;
		func_0x026009b8(&this.SentUnreliable,pSVar1);
		System_Object.ctor(this);
		this.Server = server;
		func_0x026009b8(&this.Server,server);
		this.Actor = actor;
		return;
	}

	public bool get_InRoom()
	{
		return this.Connected;
	}

	public bool get_Connecting()
	{
		return false;
	}

	public int get_LocalActor()
	{
		return this.Actor;
	}

	public int get_MasterActor()
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		System_Collections_Generic_List_FakeItemServer_Client__o *__this_00;
		Wardraft_Dev_FakeItemServer_o *pWVar4;
		MethodInfo *extraout_x1;
		int iVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		pWVar4 = this.Server;
		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		__this_00 = pWVar4.clients;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,__this_00,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
			iVar2 = 0;
			while( true ) {
				iVar5 = iVar2;
				bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
				if (!bVar3) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
					return iVar5;
				}
				if (SStack_38._current == null) break;
				iVar2 = iVar5;
				if (((*(char *)&SStack_38._current[2].monitor != '\0') && (iVar1 = *(int *)&SStack_38._current[1].monitor, iVar2 = iVar1, iVar5 != 0)) && (iVar2 = iVar5, iVar1 < iVar5)) {
					iVar2 = iVar1;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	public bool IsActorInRoom(int actor)
	{
		bool bVar1;
		System_Collections_Generic_List_FakeItemServer_Client__o *__this_00;
		Wardraft_Dev_FakeItemServer_o *pWVar2;
		int iVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		pWVar2 = this.Server;
		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		__this_00 = pWVar2.clients;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,__this_00,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
			if (!bVar1) {
				bVar1 = false;
				iVar3 = 5;
				goto LAB_0292c130;
			}
		} while (*(int *)&SStack_38._current[1].monitor != actor);
		iVar3 = 4;
		bVar1 = *(char *)&SStack_38._current[2].monitor != '\0';
		LAB_0292c130:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
		return (bool)(bVar1 & iVar3 == 4);
	}

	public int get_ServerTimeMs()
	{
		int iVar1;
		float fVar2;
		double dVar3;
		double dVar4;
		double dStack_28;

		fVar2 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar4 = (double)(fVar2 * 1000.0);
		dVar3 = (double)func_0x05699b50(dVar4,&dStack_28);
		if (0.0 <= fVar2 * 1000.0) {
			if (dVar3 != 0.5) {
				dStack_28 = (double)(long)(dVar4 + 0.5);
				goto LAB_0292cf54;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_28 = (double)(long)(dVar4 + -0.5);
				goto LAB_0292cf54;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar3;
		}
		LAB_0292cf54:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		return iVar1;
	}

	public float get_SendRate()
	{
		return this.Rate;
	}

	public int Sent(ItemMessage kind, bool reliable)
	{
		long lVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		int iStack_24;

		iStack_24 = 0;
		lVar1 = 0x40;
		if (!reliable) {
			lVar1 = 0x48;
		}
		__this_00 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) ((long)&this.klass + lVar1);
		if (__this_00 != null) {
			bVar2 = System_Collections_Generic_Dictionary<ByteEnum,_int>.TryGetValue(__this_00,kind,&iStack_24,  Method_System_Collections_Generic_Dictionary<ItemMessage,_int>_TryGetValue__);
			if (!bVar2) {
				iStack_24 = 0;
			}
			return iStack_24;
		}
		ThrowNullReferenceException();
	}

	public void ResetCounts()
	{
		if (this.SentReliable != null) {
			System_Collections_Generic_Dictionary<ByteEnum,_int>.Clear(this.SentReliable,  Method_System_Collections_Generic_Dictionary<ItemMessage,_int>_Clear__);
			if (this.SentUnreliable != null) {
				System_Collections_Generic_Dictionary<ByteEnum,_int>.Clear(this.SentUnreliable,  Method_System_Collections_Generic_Dictionary<ItemMessage,_int>_Clear__);
				this.SentBytes = 0;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void Send(ItemMessage kind, byte[] payload, bool reliable, int targetActor = 0)
	{
		byte key;
		bool bVar1;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		MethodInfo *method_00;
		int value;
		long lVar2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_02;
		Wardraft_Dev_FakeItemServer_o *__this_03;
		Il2CppObject *pIVar3;
		float fVar4;
		float fVar5;
		int iStack_54;

		iStack_54 = 0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass25_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			pIVar3 = __this_00 + 2;
			pIVar3.klass = payload;
			*(byte *)&__this_00[1].monitor = kind;
			func_0x026009b8(pIVar3,payload);
			*(int *)&__this_00[2].monitor = targetActor;
			lVar2 = 0x40;
			if (!reliable) {
				lVar2 = 0x48;
			}
			__this_02 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) ((long)&this.klass + lVar2);
			if (__this_02 != null) {
				key = *(byte *)&__this_00[1].monitor;
				bVar1 = System_Collections_Generic_Dictionary<ByteEnum,_int>.TryGetValue(__this_02,key,&iStack_54,  Method_System_Collections_Generic_Dictionary<ItemMessage,_int>_TryGetValue__);
				value = 1;
				if (bVar1) {
					value = iStack_54 + 1;
				}
				System_Collections_Generic_Dictionary<ByteEnum,_int>.set_Item(__this_02,key,value,  Method_System_Collections_Generic_Dictionary<ItemMessage,_int>_set_Item__);
				lVar2 = 0;
				if (pIVar3.klass != null) {
					lVar2 = (long)*(int *)&(pIVar3.klass._1).namespaze;
				}
				__this_03 = this.Server;
				this.SentBytes = lVar2 + this.SentBytes;
				fVar4 = UnityEngine_Time.get_time();
				if (this.Server != null) {
					fVar5 = this.Server.OneWayLatency;
					__this_01 = func_0x02600c80(System_Action_TypeInfo);
					method_00 = Method_Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass25_0_<Send>b__0__;
					System_Action.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass25_0_<Send>b__0__);
					if (__this_03 != null) {
						Wardraft_Dev_FakeItemServer.Enqueue(__this_03,fVar4 + fVar5,__this_01,method_00);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void CompareAndSetHolder(int itemId, bool hasExpected, int expected, int value)
	{
		int item2;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Action_o **ppSVar3;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		System_ValueTuple_float__int__Action__array *pSVar4;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_02;
		Wardraft_Dev_FakeItemServer_o *pWVar5;
		float fVar6;
		float fVar7;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass26_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			*(int *)&__this_00[1].monitor = itemId;
			*(bool *)((long)&__this_00[1].monitor + 4) = hasExpected;
			*(int *)&__this_00[2].klass = expected;
			*(int *)((long)&__this_00[2].klass + 4) = value;
			pWVar5 = this.Server;
			fVar6 = UnityEngine_Time.get_time();
			if (this.Server != null) {
				fVar7 = this.Server.OneWayLatency;
				__this_01 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass26_0_<CompareAndSetHolder>b__0__);
				if (pWVar5 != null) {
					item2 = pWVar5.order;
					__this_02 = pWVar5.pending;
					pWVar5.order = item2 + 1;
					System_ValueTuple<float,_int,_object>.ctor(&stack0xffffffffffffffc0,fVar6 + fVar7,item2,__this_01, Method_System_ValueTuple<float,_int,_Action>__ctor__);
					pMVar2 = Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_Add__;
					if (__this_02 != null) {
						pSVar4 = __this_02._items;
						__this_02._version = __this_02._version + 1;
						if (pSVar4 != null) {
							uVar1 = __this_02._size;
							if (uVar1 < (uint)pSVar4.Length) {
								__this_02._size = uVar1 + 1;
								ppSVar3 = &pSVar4[(int)uVar1].Item3;
								*ppSVar3 = 0x0;
								pSVar4[(int)uVar1].Item1 = 0.0;
								pSVar4[(int)uVar1].Item2 = 0;
								func_0x026009b8(ppSVar3,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<float,_int,_object>>.AddWithResize(__this_02, (System_ValueTuple_float__int__object__o)ZEXT816(0), *(MethodInfo_349996C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SetHolder(int itemId, int value)
	{
		int item2;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Action_o **ppSVar3;
		Il2CppObject *__this_00;
		System_Action_o *__this_01;
		System_ValueTuple_float__int__Action__array *pSVar4;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_02;
		Wardraft_Dev_FakeItemServer_o *pWVar5;
		float fVar6;
		float fVar7;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass27_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			*(int *)&__this_00[1].monitor = itemId;
			*(int *)((long)&__this_00[1].monitor + 4) = value;
			pWVar5 = this.Server;
			fVar6 = UnityEngine_Time.get_time();
			if (this.Server != null) {
				fVar7 = this.Server.OneWayLatency;
				__this_01 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass27_0_<SetHolder>b__0__);
				if (pWVar5 != null) {
					item2 = pWVar5.order;
					__this_02 = pWVar5.pending;
					pWVar5.order = item2 + 1;
					System_ValueTuple<float,_int,_object>.ctor(&stack0xffffffffffffffc0,fVar6 + fVar7,item2,__this_01, Method_System_ValueTuple<float,_int,_Action>__ctor__);
					pMVar2 = Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_Add__;
					if (__this_02 != null) {
						pSVar4 = __this_02._items;
						__this_02._version = __this_02._version + 1;
						if (pSVar4 != null) {
							uVar1 = __this_02._size;
							if (uVar1 < (uint)pSVar4.Length) {
								__this_02._size = uVar1 + 1;
								ppSVar3 = &pSVar4[(int)uVar1].Item3;
								*ppSVar3 = 0x0;
								pSVar4[(int)uVar1].Item1 = 0.0;
								pSVar4[(int)uVar1].Item2 = 0;
								func_0x026009b8(ppSVar3,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<float,_int,_object>>.AddWithResize(__this_02, (System_ValueTuple_float__int__object__o)ZEXT816(0), *(MethodInfo_349996C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SetHolders(IReadOnlyList<KeyValuePair<int, int>> values)
	{
		int item2;
		uint uVar1;
		MethodInfo *pMVar2;
		System_Action_o **ppSVar3;
		Il2CppObject *__this_00;
		Il2CppClass *__this_01;
		System_Action_o *__this_02;
		System_ValueTuple_float__int__Action__array *pSVar4;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_03;
		Wardraft_Dev_FakeItemServer_o *pWVar5;
		float fVar6;
		float fVar7;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass29_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = this;
			func_0x026009b8(&__this_00[1].monitor,this);
			this.PropertyOps = this.PropertyOps + 1;
			__this_01 =  func_0x02600c80(System_Collections_Generic_List<KeyValuePair<int,_int>>_TypeInfo);
			System_Collections_Generic_List<KeyValuePair<int,_int>>.ctor(__this_01, values,  Method_System_Collections_Generic_List<KeyValuePair<int,_int>>__ctor__);
			__this_00[1].klass = __this_01;
			func_0x026009b8(__this_00 + 1,__this_01);
			pWVar5 = this.Server;
			fVar6 = UnityEngine_Time.get_time();
			if (this.Server != null) {
				fVar7 = this.Server.OneWayLatency;
				__this_02 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_02,__this_00, (longlong) Method_Wardraft_Dev_FakeItemServer_Client_<>c__DisplayClass29_0_<SetHolders>b__0__);
				if (pWVar5 != null) {
					item2 = pWVar5.order;
					__this_03 = pWVar5.pending;
					pWVar5.order = item2 + 1;
					System_ValueTuple<float,_int,_object>.ctor(&stack0xffffffffffffffc0,fVar6 + fVar7,item2,__this_02, Method_System_ValueTuple<float,_int,_Action>__ctor__);
					pMVar2 = Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_Add__;
					if (__this_03 != null) {
						pSVar4 = __this_03._items;
						__this_03._version = __this_03._version + 1;
						if (pSVar4 != null) {
							uVar1 = __this_03._size;
							if (uVar1 < (uint)pSVar4.Length) {
								__this_03._size = uVar1 + 1;
								ppSVar3 = &pSVar4[(int)uVar1].Item3;
								*ppSVar3 = 0x0;
								pSVar4[(int)uVar1].Item1 = 0.0;
								pSVar4[(int)uVar1].Item2 = 0;
								func_0x026009b8(ppSVar3,0);
							}
							else {
								System_Collections_Generic_List<ValueTuple<float,_int,_object>>.AddWithResize(__this_03, (System_ValueTuple_float__int__object__o)ZEXT816(0), *(MethodInfo_349996C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void ReadAllHolderValues(Action<int, int> onValue)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_int__int__o *__this_00;
		undefined1 auStack_60 [32];
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_40;
		undefined8 uStack_38;
		Il2CppObject *pIStack_30;
		Il2CppObject *pIStack_28;

		uStack_38._0_4_ = 0;
		uStack_38._4_4_ = 0;
		pSStack_40 = 0x0;
		pIStack_28 = 0x0;
		pIStack_30 = 0x0;
		if ((this.Server != null) && (__this_00 = this.Server.properties, __this_00 != null)) {
			System_Collections_Generic_Dictionary<int,_int>.GetEnumerator(auStack_60, __this_00,  Method_System_Collections_Generic_Dictionary<int,_int>_GetEnumerator__);
			uStack_38._0_4_ = auStack_60._8_4_;
			uStack_38._4_4_ = auStack_60._12_4_;
			pSStack_40 = auStack_60._0_8_;
			pIStack_28 = auStack_60._24_8_;
			pIStack_30 = auStack_60._16_8_;
			while( true ) {
				bVar1 = System_Collections_Generic_Dictionary_Enumerator<int,_int>.MoveNext( &pSStack_40,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_Dictionary_Enumerator<int,_int>.Dispose(&pSStack_40,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_int>_Dispose__);
					return;
				}
				if (onValue == null) break;
				(*(code *)onValue.invoke_impl) (onValue.method_code,pIStack_30,(ulong)pIStack_30 >> 0x20,onValue.method);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public Transform GetPlayerHand(int actor, bool left)
	{
		UnityEngine_Transform_o *pUVar1;
		System_Func_int__bool__Transform__o *pSVar2;

		pSVar2 = this.HandLookup;
		if (pSVar2 != null) {
			pUVar1 =  (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,actor,left,pSVar2.method);
			return pUVar1;
		}
		return 0x0;
	}

	public IStowRack GetPlayerRack(int actor)
	{
		Wardraft_Interaction_IStowRack_o *pWVar1;
		System_Func_int__IStowRack__o *pSVar2;

		pSVar2 = this.RackLookup;
		if (pSVar2 != null) {
			pWVar1 =  (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,actor,pSVar2.method);
			return pWVar1;
		}
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.<>c__DisplayClass13_0 // TypeDefIndex: 910
{
	// Fields
	public FakeItemServer.Client c; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.<>c__DisplayClass13_1 // TypeDefIndex: 911
{
	// Fields
	public FakeItemServer.Client o; // 0x10
	public FakeItemServer.<>c__DisplayClass13_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Leave>b__0()
	{
		int actor;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		MethodInfo *method_00;
		System_Action_int__o *pSVar1;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar2;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar3;
		float fVar4;

		pWVar2 = this.o;
		if (pWVar2 != null) {
			if (pWVar2.Connected == false) {
				return;
			}
			if (((this.CS___8__locals1 != null) && (pWVar3 = this.CS___8__locals1.c, pWVar3 != null)) && (__this_00 = pWVar2.Core, __this_00 != null)) {
				actor = pWVar3.Actor;
				method_00 = 0x0;
				if (__this_00._Active_k__BackingField != false) {
					if ((__this_00.askedMaster == actor) && (fVar4 = UnityEngine_Time.get_realtimeSinceStartup(), fVar4 - __this_00.snapshotAskedAt < 20.0)) {
						__this_00.reaskLeaver = actor;
						fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
						__this_00.reaskSince = fVar4;
					}
					Wardraft_Network_Items_ItemNetwork.OnPlayerLeftItems(__this_00,actor,method_00);
					pSVar1 = __this_00.PlayerLeft;
					if (pSVar1 != null) {
						(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,actor,pSVar1.method);
					}
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.<>c__DisplayClass15_0 // TypeDefIndex: 912
{
	// Fields
	public ItemMessage kind; // 0x10
	public int sender; // 0x14
	public byte[] payload; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.<>c__DisplayClass15_1 // TypeDefIndex: 913
{
	// Fields
	public FakeItemServer.Client receiver; // 0x10
	public FakeItemServer.<>c__DisplayClass15_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Broadcast>b__0()
	{
		uint sender;
		byte bVar1;
		bool bVar2;
		uint uVar3;
		int id;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		System_Byte_array *method_03;
		System_Byte_array *data;
		MethodInfo *method_04;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar4;
		Wardraft_Dev_FakeItemServer___c__DisplayClass15_0_o *pWVar5;
		Wardraft_Network_Items_NetworkedGun_o *pWVar6;
		Wardraft_Network_Items_NetReader_o WStack_40;

		pWVar4 = this.receiver;
		if (pWVar4 == null) {
		LAB_0292da38:
			ThrowNullReferenceException();
		}
		if (pWVar4.Connected == false) {
			return;
		}
		pWVar5 = this.CS___8__locals1;
		if ((pWVar5 == null) || (__this_00 = pWVar4.Core, __this_00 == null)) goto LAB_0292da38;
		data = pWVar5.payload;
		sender = pWVar5.sender;
		method_02 = (ulong)sender;
		bVar1 = pWVar5.kind;
		method_01 = (ulong)bVar1;
		method_04 = 0x0;
		method_03 = data;
		WStack_40.data = 0x0;
		WStack_40.position = 0;
		WStack_40.failed = false;
		WStack_40._13_3_ = 0;
		if (__this_00._Active_k__BackingField == false) {
			return;
		}
		uVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_01);
		if (uVar3 == sender) {
			return;
		}
		Wardraft_Network_Items_NetReader.ctor(&WStack_40,data,method_02);
		switch(bVar1) {
		case 0x96:
			Wardraft_Network_Items_ItemNetwork.ReadImpacts(__this_00,&WStack_40,(int)method_02,method_03);
			break;
		case 0x97:
			bVar2 = false;
			goto code_r0x02796620;
		case 0x98:
			bVar2 = true;
		code_r0x02796620:
			Wardraft_Network_Items_ItemNetwork.ReadStream(__this_00,&WStack_40,sender,bVar2,method_04);
			break;
		case 0x99:
		case 0x9a:
			id = Wardraft_Network_Items_NetReader.ItemId(&WStack_40,method_00);
			x = Wardraft_Network_Items_ItemNetwork.Find(__this_00,id,method_02);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) {
		code_r0x027966b0:
					ThrowNullReferenceException();
				}
				pWVar6 = x._Gun_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
				if (bVar2) {
					pWVar6 = x._Gun_k__BackingField;
					if (pWVar6 == null) goto code_r0x027966b0;
					if (bVar1 == 0x99) {
						Wardraft_Network_Items_NetworkedGun.OnRemoteShots(pWVar6,&WStack_40,sender);
					}
					else {
						Wardraft_Network_Items_NetworkedGun.OnRemoteState(pWVar6,&WStack_40,sender);
					}
				}
			}
			break;
		case 0x9b:
			Wardraft_Network_Items_ItemNetwork.ReadHold(__this_00,&WStack_40,sender,method_03);
			break;
		case 0x9c:
			Wardraft_Network_Items_ItemNetwork.SendSpawnRecords(__this_00,sender,method_02);
			Wardraft_Network_Items_ItemNetwork.SendSnapshot(__this_00,sender,method_02);
			break;
		case 0x9d:
			Wardraft_Network_Items_ItemNetwork.ReadSnapshot(__this_00,&WStack_40,sender,method_03);
			break;
		case 0x9e:
			Wardraft_Network_Items_ItemNetwork.ReadSpawns(__this_00,&WStack_40,sender,method_03);
			break;
		case 0x9f:
			Wardraft_Network_Items_ItemNetwork.ReadDespawn(__this_00,&WStack_40,sender,method_03);
			break;
		case 0xa0:
			Wardraft_Network_Items_ItemNetwork.ReadExpire(__this_00,&WStack_40,method_02);
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.<>c__DisplayClass16_0 // TypeDefIndex: 914
{
	// Fields
	public int itemId; // 0x10
	public int value; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FakeItemServer.<>c__DisplayClass16_1 // TypeDefIndex: 915
{
	// Fields
	public FakeItemServer.Client receiver; // 0x10
	public FakeItemServer.<>c__DisplayClass16_0 CS$<>8__locals1; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <ApplyProperty>b__0()
	{
		int iVar1;
		uint value;
		uint value_00;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_Object_array *args;
		long lVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *pMVar8;
		MethodInfo *method_04;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar9;
		Wardraft_Dev_FakeItemServer___c__DisplayClass16_0_o *pWVar10;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_String_o *pSVar11;
		float now;
		int iStack_48;
		uint uStack_44;

		pWVar9 = this.receiver;
		if (pWVar9 == null) {
		LAB_0292da7c:
			ThrowNullReferenceException();
		}
		if (pWVar9.Connected == false) {
			return;
		}
		pWVar10 = this.CS___8__locals1;
		if ((pWVar10 == null) || (__this_00 = pWVar9.Core, __this_00 == null)) goto LAB_0292da7c;
		iVar1 = pWVar10.itemId;
		value = pWVar10.value;
		method_04 = (ulong)value;
		pMVar8 = 0x1;
		uStack_44 = 0;
		item = Wardraft_Network_Items_ItemNetwork.Find(__this_00,iVar1,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(item,null);
		if (bVar2) {
			return;
		}
		iVar1 = (int)value >> 3;
		if ((value & 7) == 0) {
		LAB_02793aec:
			if (item == null) goto LAB_02793de0;
		}
		else {
			iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_00);
			if (iVar4 != iVar1) {
		LAB_02793ae0:
				Wardraft_Network_Items_ItemNetwork.OnSomeoneGrabbed(__this_00,item,pMVar8);
				goto LAB_02793aec;
			}
			if ((item == null) || (item._Grabbable_k__BackingField == null)) goto LAB_02793de0;
			bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(item._Grabbable_k__BackingField);
			if (bVar2) goto LAB_02793ae0;
		}
		bVar2 = false;
		if (item.hasDesired != false) {
			if (item.desired == value) {
				bVar2 = (value & 7) != 0;
			}
			else {
				bVar2 = false;
			}
		}
		item.confirmed = value;
		item.casInFlight = false;
		item.hasConfirmed = true;
		item.releasedEarly = false;
		if (iVar1 != 0) {
			item.lastActor = iVar1;
		}
		now = UnityEngine_Time.get_time();
		Wardraft_Network_Items_ItemNetwork.Reconcile(__this_00,item,now,pMVar8);
		if (((item.hasDesired == false) && (__this_00._Active_k__BackingField != false)) && (iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_01), iVar1 == iVar4)) {
			pMVar8 = &uStack_44;
			bVar3 = Wardraft_Network_Items_ItemNetwork.LocalExpected(__this_00,item,(int *)pMVar8,method_04);
			value_00 = uStack_44;
			if ((uStack_44 != value) && (bVar3)) {
				__this_00._OwnValueFixes_k__BackingField = __this_00._OwnValueFixes_k__BackingField + 1;
				args = func_0x02600adc(object___TypeInfo,5);
				if (args == null) goto LAB_02793de0;
				pSVar11 = __this_00.Name;
				if ((pSVar11 != null) && (lVar5 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_02793de8:
					uVar7 = func_0x02600cac();
					FUN_02600b5c(uVar7,0);
				}
				if ((int)args.Length == 0) {
		LAB_02793de4:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pSVar11;
				func_0x026009b8(args.m_Items,pSVar11);
				pSVar11 = UnityEngine_Object.get_name(item);
				if ((pSVar11 != null) && (lVar5 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 2) goto LAB_02793de4;
				args[1] = pSVar11;
				func_0x026009b8(args.m_Items + 1,pSVar11);
				iStack_48 = item.itemId;
				pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_48);
				if ((pIVar6 != null) && (lVar5 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 3) goto LAB_02793de4;
				args[2] = pIVar6;
				func_0x026009b8(args.m_Items + 2,pIVar6);
				pSVar11 = Wardraft_Network_Items_ItemNetwork.Describe(value,method_02);
				if ((pSVar11 != null) && (lVar5 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 4) goto LAB_02793de4;
				args[3] = pSVar11;
				func_0x026009b8(args.m_Items + 3,pSVar11);
				pSVar11 = Wardraft_Network_Items_ItemNetwork.Describe(value_00,method_03);
				if ((pSVar11 != null) && (lVar5 = func_0x02600b70(pSVar11,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_02793de8;
				if ((uint)args.Length < 5) goto LAB_02793de4;
				args[4] = pSVar11;
				func_0x026009b8(args.m_Items + 4,pSVar11);
				pSVar11 = System_String.Format("[{0}] '{1}' (id {2}): our own older holder value {3} arrived while it is {4} here: claiming it again.",args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar11);
				pMVar8 = (ulong)value_00;
				Wardraft_Network_Items_ItemNetwork.Want(__this_00,item,value_00,method_04);
			}
		}
		Wardraft_Network_Items_ItemNetwork.ApplyAuthority(__this_00,item,pMVar8);
		if (bVar2) {
			x = item._Gun_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (item._Gun_k__BackingField == null) {
		LAB_02793de0:
					ThrowNullReferenceException();
				}
				Wardraft_Network_Items_NetworkedGun.ForceSendState(item._Gun_k__BackingField);
			}
		}
		return;
	}
}

// Namespace: Wardraft.Dev
public sealed class FakeItemServer // TypeDefIndex: 916
{
	// Fields
	public float OneWayLatency; // 0x10
	private readonly List<FakeItemServer.Client> clients; // 0x18
	private readonly Dictionary<int, int> properties; // 0x20
	[TupleElementNames(new[] { "at", "order", "action" })]
	private readonly List<ValueTuple<float, int, Action>> pending; // 0x28
	private int order; // 0x30

	// Properties
	public int Master { get; }
	public IReadOnlyDictionary<int, int> Properties { get; }

	// Methods

	public int get_Master()
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		int iVar4;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.clients != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
			iVar2 = 0;
			while( true ) {
				iVar4 = iVar2;
				bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
				if (!bVar3) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
					return iVar4;
				}
				if (SStack_38._current == null) break;
				iVar2 = iVar4;
				if (((*(char *)&SStack_38._current[2].monitor != '\0') && (iVar1 = *(int *)&SStack_38._current[1].monitor, iVar2 = iVar1, iVar4 != 0)) && (iVar2 = iVar4, iVar1 < iVar4)) {
					iVar2 = iVar1;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	public IReadOnlyDictionary<int, int> get_Properties()
	{
		return this.properties;
	}

	public FakeItemServer.Client AddClient(int actor)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_Dev_FakeItemServer_Client_o *__this_00;
		System_Collections_Generic_List_FakeItemServer_Client__o *__this_01;
		MethodInfo *in_x3;
		Wardraft_Dev_FakeItemServer_Client_array *pWVar3;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_Client_TypeInfo);
		Wardraft_Dev_FakeItemServer_Client.ctor(__this_00,this,actor,in_x3);
		pMVar2 = Method_System_Collections_Generic_List<FakeItemServer_Client>_Add__;
		__this_01 = this.clients;
		if (__this_01 != null) {
			pWVar3 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pWVar3 != null) {
				uVar1 = __this_01._size;
				if (uVar1 < (uint)pWVar3.Length) {
					__this_01._size = uVar1 + 1;
					pWVar3[(int)uVar1] = __this_00;
					func_0x026009b8(pWVar3.m_Items + (int)uVar1,__this_00);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_01,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	public bool IsConnected(int actor)
	{
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
			if (!bVar1) {
				bVar1 = false;
				iVar2 = 5;
				goto LAB_0292c130;
			}
		} while (*(int *)&SStack_38._current[1].monitor != actor);
		iVar2 = 4;
		bVar1 = *(char *)&SStack_38._current[2].monitor != '\0';
		LAB_0292c130:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
		return (bool)(bVar1 & iVar2 == 4);
	}

	public void Join(FakeItemServer.Client c)
	{
		if (c != null) {
			c.Connected = true;
			return;
		}
		ThrowNullReferenceException();
	}

	public void Leave(FakeItemServer.Client c)
	{
		bool bVar1;
		Il2CppObject *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		Il2CppObject *__this_02;
		System_Action_o *__this_03;
		MethodInfo *method_00;
		Il2CppClass *pIVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *pIVar4;
		float fVar5;
		float fVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;

		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass13_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			pIVar3 = __this_00 + 1;
			pIVar3.klass = c;
			func_0x026009b8(pIVar3,c);
			pIVar2 = pIVar3.klass;
			if (pIVar2 != null) {
				__this_01 = (pIVar2._1).byval_arg.data;
				*(undefined1 *)&(pIVar2._1).byval_arg.bits = 0;
				if (__this_01 != null) {
					Wardraft_Network_Items_ItemNetwork.Tick(__this_01,0.0);
					if (this.clients != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,this.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
						SStack_90._index = SStack_a8._index;
						SStack_90._version = SStack_a8._version;
						SStack_90._list = SStack_a8._list;
						SStack_90._current = SStack_a8._current;
						while( true ) {
							bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
							pIVar3 = SStack_90._current;
							if (!bVar1) {
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
								return;
							}
							__this_02 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass13_1_TypeInfo);
							System_Object.ctor(__this_02);
							if (__this_02 == null) break;
							__this_02[1].monitor = __this_00;
							func_0x026009b8(&__this_02[1].monitor,__this_00);
							pIVar4 = __this_02 + 1;
							pIVar4.klass = pIVar3;
							func_0x026009b8(pIVar4,pIVar3);
							if ((char)(pIVar4.klass._1).byval_arg.bits != '\0') {
								fVar5 = UnityEngine_Time.get_time();
								fVar6 = this.OneWayLatency;
								__this_03 = func_0x02600c80(System_Action_TypeInfo);
								method_00 = Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass13_1_<Leave>b__0__;
								System_Action.ctor(__this_03,__this_02, (longlong) Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass13_1_<Leave>b__0__);
								Wardraft_Dev_FakeItemServer.Enqueue(this,fVar5 + fVar6,__this_03,method_00);
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Enqueue(float at, Action action)
	{
		int item2;
		uint uVar1;
		System_ValueTuple_float__int__object__o item;
		MethodInfo *pMVar2;
		System_Action_o **ppSVar3;
		System_ValueTuple_float__int__Action__array *pSVar4;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		System_ValueTuple_float__int__object__o SStack_40;

		item2 = this.order;
		__this_00 = this.pending;
		this.order = item2 + 1;
		SStack_40.Item1 = 0.0;
		SStack_40.Item2 = 0;
		SStack_40.Item3 = 0x0;
		System_ValueTuple<float,_int,_object>.ctor(&SStack_40,at,item2,action, Method_System_ValueTuple<float,_int,_Action>__ctor__);
		pMVar2 = Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_Add__;
		if (__this_00 != null) {
			item.Item3 = SStack_40.Item3;
			item.Item1 = SStack_40.Item1;
			item.Item2 = SStack_40.Item2;
			pSVar4 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar4 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar4.Length) {
					__this_00._size = uVar1 + 1;
					ppSVar3 = &pSVar4[(int)uVar1].Item3;
					*ppSVar3 = SStack_40.Item3;
					pSVar4[(int)uVar1].Item1 = SStack_40.Item1;
					pSVar4[(int)uVar1].Item2 = SStack_40.Item2;
					func_0x026009b8(ppSVar3,0);
				}
				else {
					System_Collections_Generic_List<ValueTuple<float,_int,_object>>.AddWithResize(__this_00,item, *(MethodInfo_349996C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Broadcast(int sender, ItemMessage kind, byte[] payload, int target)
	{
		int iVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		Il2CppObject *__this_00;
		Il2CppObject *__this_01;
		System_Action_o *__this_02;
		MethodInfo *pMVar4;
		void **ppvVar5;
		float fVar6;
		float fVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;

		pMVar4 = (ulong)kind;
		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = payload;
			*(byte *)&__this_00[1].klass = kind;
			*(int *)((long)&__this_00[1].klass + 4) = sender;
			func_0x026009b8(&__this_00[1].monitor,payload);
			bVar3 = Wardraft_Dev_FakeItemServer.IsConnected(this,*(int *)((long)&__this_00[1].klass + 4),pMVar4);
			if (bVar3) {
				if (this.clients == null) goto LAB_0292c800;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,this.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
				SStack_90._index = SStack_a8._index;
				SStack_90._version = SStack_a8._version;
				SStack_90._list = SStack_a8._list;
				SStack_90._current = SStack_a8._current;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__), pIVar2 = SStack_90._current, bVar3) {
					__this_01 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_1_TypeInfo);
					System_Object.ctor(__this_01);
					ppvVar5 = &__this_01[1].monitor;
					*ppvVar5 = __this_00;
					func_0x026009b8(ppvVar5,__this_00);
					if ((char)(((Il2CppClass_1 *)&pIVar2.klass).byval_arg).bits != '\0') {
						iVar1 = *(int *)&((Il2CppClass_1 *)&pIVar2.klass).namespaze;
						if ((iVar1 != *(int *)((long)*ppvVar5 + 0x14)) && (target == 0 || iVar1 == target)) {
							__this_01[1].klass = pIVar2;
							func_0x026009b8(__this_01 + 1,pIVar2);
							fVar6 = UnityEngine_Time.get_time();
							fVar7 = this.OneWayLatency;
							__this_02 = func_0x02600c80(System_Action_TypeInfo);
							pMVar4 = Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_1_<Broadcast>b__0__;
							System_Action.ctor(__this_02,__this_01, (longlong) Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass15_1_<Broadcast>b__0__);
							Wardraft_Dev_FakeItemServer.Enqueue(this,fVar6 + fVar7,__this_02,pMVar4);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
			}
			return;
		}
		LAB_0292c800:
		ThrowNullReferenceException();
	}

	private void ApplyProperty(int itemId, bool compare, bool hasExpected, int expected, int value)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		Il2CppObject *__this_00;
		Il2CppObject *__this_01;
		System_Action_o *__this_02;
		MethodInfo *method_00;
		float fVar3;
		float fVar4;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_64;

		iStack_64 = 0;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			*(int *)&__this_00[1].klass = itemId;
			*(int *)((long)&__this_00[1].klass + 4) = value;
			if (compare) {
				if (this.properties == null) goto LAB_0292cb18;
				bVar2 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.properties,itemId,&iStack_64,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
				if (hasExpected) {
					if (iStack_64 != expected) {
						return;
					}
					if (!bVar2) {
						return;
					}
				}
				else if (bVar2) {
					return;
				}
			}
			if (this.properties != null) {
				System_Collections_Generic_Dictionary<int,_int>.set_Item(this.properties,*(int *)&__this_00[1].klass, *(int *)((long)&__this_00[1].klass + 4),  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
				if (this.clients != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.clients,  Method_System_Collections_Generic_List<FakeItemServer_Client>_GetEnumerator__);
					SStack_80._index = SStack_98._index;
					SStack_80._version = SStack_98._version;
					SStack_80._list = SStack_98._list;
					SStack_80._current = SStack_98._current;
					while( true ) {
						bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_MoveNext__);
						pIVar1 = SStack_80._current;
						if (!bVar2) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<FakeItemServer_Client>_Dispose__);
							return;
						}
						__this_01 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_TypeInfo);
						System_Object.ctor(__this_01);
						if (__this_01 == null) break;
						__this_01[1].monitor = __this_00;
						func_0x026009b8(&__this_01[1].monitor,__this_00);
						if ((char)(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).bits != '\0') {
							__this_01[1].klass = pIVar1;
							func_0x026009b8(__this_01 + 1,pIVar1);
							fVar3 = UnityEngine_Time.get_time();
							fVar4 = this.OneWayLatency;
							__this_02 = func_0x02600c80(System_Action_TypeInfo);
							method_00 = Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_<ApplyProperty>b__0__;
							System_Action.ctor(__this_02,__this_01, (longlong) Method_Wardraft_Dev_FakeItemServer_<>c__DisplayClass16_1_<ApplyProperty>b__0__);
							Wardraft_Dev_FakeItemServer.Enqueue(this,fVar3 + fVar4,__this_02,method_00);
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0292cb18:
		ThrowNullReferenceException();
	}

	public void Pump()
	{
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		Il2CppObject *pIVar1;
		int index;
		int index_00;
		float fVar2;
		System_ValueTuple_float__int__object__o SVar3;
		System_ValueTuple_float__int__object__o SVar4;

		fVar2 = UnityEngine_Time.get_time();
		__this_00 = this.pending;
		if (__this_00 != null) {
			index_00 = 0;
			index = -1;
			do {
				while (__this_00._size <= index_00) {
					if (index < 0) {
						return;
					}
					SVar3 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
					pIVar1 = SVar3.Item3;
					if ((this.pending == null) || (System_Collections_Generic_List<ValueTuple<float,_int,_object>>.RemoveAt(this.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_RemoveAt__), pIVar1 == null)) goto LAB_0292ccec;
					(*pIVar1[1].monitor)(pIVar1[4].klass,pIVar1[2].monitor);
					__this_00 = this.pending;
					index_00 = 0;
					index = -1;
					if (__this_00 == null) goto LAB_0292ccec;
				}
				SVar3 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
				if (SVar3.Item1 <= fVar2) {
					if (-1 < index) {
						if (this.pending == null) break;
						SVar3 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(this.pending,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (this.pending == null) break;
						SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(this.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (SVar4.Item2 <= SVar3.Item2) goto LAB_0292cc90;
					}
					index = index_00;
				}
		LAB_0292cc90:
				__this_00 = this.pending;
				index_00 = index_00 + 1;
			} while (__this_00 != null);
		}
		LAB_0292ccec:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_FakeItemServer_Client__o *__this_00;
		System_Collections_Generic_Dictionary_int__int__o *__this_01;
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_02;
		MethodInfo *extraout_x1;

		this.OneWayLatency = 0.04;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<FakeItemServer_Client>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<FakeItemServer_Client>__ctor__);
		this.clients = __this_00;
		func_0x026009b8(&this.clients,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_int>.ctor(__this_01, Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
		this.properties = __this_01;
		func_0x026009b8(&this.properties,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<float,_int,_object>>.ctor(__this_02,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>__ctor__);
		this.pending = __this_02;
		func_0x026009b8(&this.pending,__this_02);
		return;
	}
}

