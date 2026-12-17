// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[DefaultMember("Item")]
private class ItemNetworkSelfTest.World // TypeDefIndex: 1159
{
	// Fields
	public string name; // 0x10
	public FakeItemServer.Client client; // 0x18
	public ItemNetwork core; // 0x20
	public Vector3 origin; // 0x28
	public Transform root; // 0x38
	public Transform head; // 0x40
	public HandGrabber right; // 0x48
	public HandGrabber left; // 0x50
	public readonly Dictionary<int, NetworkedGrabbable> items; // 0x58

	// Properties
	public NetworkedGrabbable Item { get; }

	// Methods

	public NetworkedGrabbable get_Item(int id)
	{
		MethodInfo *pMVar1;
		uint uVar2;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *pSVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar4;
		undefined8 uVar5;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar6;
		int iStack_24;

		pMVar1 = Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__;
		pSVar3 = this.items;
		uVar2 = FUN_04258e20(pSVar3,id, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__ + 0x20) + 0xc0) + 0xf8));
		if ((int)uVar2 < 0) {
			iStack_24 = id;
			uVar5 = func_0x02600b74(*(undefined8 *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0x70), &iStack_24);
			FUN_04b71fa0(uVar5,0);
			pWVar4 = 0x0;
		}
		else {
			pSVar6 = pSVar3._entries;
			pWVar4 = pSVar6[uVar2].value;
		}
		return pWVar4;
	}

	public Gun Gun(int id)
	{
		MethodInfo *pMVar1;
		Il2CppObject *pIVar2;
		System_Type_o *pSVar3;
		long lVar4;
		System_RuntimeTypeHandle_o handle;
		undefined8 uStack_28;

		if ((this.items != null) && (pIVar2 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.items,id,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pMVar1 = Method_UnityEngine_Component_GetComponent<Gun>__, pIVar2 != null)) {
			lVar4 = *(long *)(Method_UnityEngine_Component_GetComponent<Gun>__ + 0x38);
			if (lVar4 == 0) {
				func_0x02600a0c(&System_Type_TypeInfo);
				lVar4 = *(long *)(pMVar1 + 0x38);
				if (lVar4 == 0) {
					func_0x025e3510(pMVar1);
					lVar4 = *(long *)(pMVar1 + 0x38);
				}
			}
			uStack_28 = 0;
			handle.value = *(longlong *)(lVar4 + 8);
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = System_Type.GetTypeFromHandle(handle);
			FUN_05460f28(pIVar2,pSVar3,&uStack_28,0);
			return 0x0;
		}
		ThrowNullReferenceException();
	}

	public Magazine Mag(int id)
	{
		MethodInfo *pMVar1;
		Il2CppObject *pIVar2;
		System_Type_o *pSVar3;
		long lVar4;
		System_RuntimeTypeHandle_o handle;
		undefined8 uStack_28;

		if ((this.items != null) && (pIVar2 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.items,id,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pMVar1 = Method_UnityEngine_Component_GetComponent<Magazine>__, pIVar2 != null)) {
			lVar4 = *(long *)(Method_UnityEngine_Component_GetComponent<Magazine>__ + 0x38);
			if (lVar4 == 0) {
				func_0x02600a0c(&System_Type_TypeInfo);
				lVar4 = *(long *)(pMVar1 + 0x38);
				if (lVar4 == 0) {
					func_0x025e3510(pMVar1);
					lVar4 = *(long *)(pMVar1 + 0x38);
				}
			}
			uStack_28 = 0;
			handle.value = *(longlong *)(lVar4 + 8);
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = System_Type.GetTypeFromHandle(handle);
			FUN_05460f28(pIVar2,pSVar3,&uStack_28,0);
			return 0x0;
		}
		ThrowNullReferenceException();
	}

	public Vector3 Rel(Vector3 p)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = p.x - (this.origin).x;
		UVar1.y = p.y - (this.origin).y;
		UVar1.z = p.z - (this.origin).z;
		return UVar1;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>__ctor__);
		this.items = __this_00;
		func_0x026009b8(&this.items,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ItemNetworkSelfTest.<>c__DisplayClass28_0 // TypeDefIndex: 1160
{
	// Fields
	public ItemNetworkSelfTest <>4__this; // 0x10
	public ItemNetworkSelfTest.World w; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Transform <MakeWorld>b__0(int a, bool left)
	{
		System_String_o **ppSVar1;
		System_ValueTuple_object__int__bool__o key;
		System_ValueTuple_object__int__bool__o key_00;
		bool bVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *arg0;
		System_String_o *name;
		UnityEngine_GameObject_o *__this_00;
		System_Predicate_object__o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Dev_ItemNetworkSelfTest_o *pWVar5;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *item1;
		System_Collections_Generic_List_ItemNetworkSelfTest_World__o *__this_02;
		undefined4 uStack_64;
		System_ValueTuple_object__int__bool__o SStack_60;
		UnityEngine_Transform_o *pUStack_48;

		pWVar5 = this.__4__this;
		item1 = this.w;
		SStack_60.Item1 = 0x0;
		SStack_60.Item2 = 0;
		SStack_60.Item3 = false;
		SStack_60._13_3_ = 0;
		pUStack_48 = 0x0;
		pIVar3 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass31_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_02a0b910;
		*(int *)&pIVar3[1].klass = a;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,item1,a,left,  Method_System_ValueTuple<ItemNetworkSelfTest_World,_int,_bool>__ctor__);
		if (pWVar5.proxies == null) goto LAB_02a0b910;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(pWVar5.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02a0b7c4;
		}
		else {
		LAB_02a0b7c4:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), item1 == null)) || (pUStack_48 == null)) goto LAB_02a0b910;
			UnityEngine_Transform.SetParent(pUStack_48,item1.root,true);
			if (pWVar5.proxies == null) goto LAB_02a0b910;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(pWVar5.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = pWVar5.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<ItemNetworkSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass31_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_02a0b910:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_02a0b910;
			pUVar4 = 0x0;
			if (*(char *)((long)pIVar3[1].monitor + 0x28) != '\0') {
				pUVar4 = pUStack_48;
			}
		}
		return pUVar4;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ItemNetworkSelfTest.<>c__DisplayClass31_0 // TypeDefIndex: 1161
{
	// Fields
	public int actor; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Proxy>b__0(ItemNetworkSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == this.actor;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ItemNetworkSelfTest.<>c__DisplayClass32_0 // TypeDefIndex: 1162
{
	// Fields
	[TupleElementNames(new[] { "viewer", "actor", "left" })]
	public KeyValuePair<ValueTuple<ItemNetworkSelfTest.World, int, bool>, Transform> kv; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <UpdateProxies>b__0(ItemNetworkSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == (this.kv).key.Item2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ItemNetworkSelfTest.<Grab>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1163
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ItemNetworkSelfTest.World w; // 0x20
	public int id; // 0x28
	public HandGrabber hand; // 0x30
	private Grabbable <g>5__2; // 0x38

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
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *in_x2;
		Wardraft_Interaction_Grabbable_o *__this_01;
		Wardraft_Interaction_Grabbable_o **ppWVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Vector3_o value;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (this._g_5__2 == null) goto LAB_02a0d48c;
			Wardraft_Interaction_Grabbable.BeginInteract(this._g_5__2,this.hand);
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			if ((this.w != null) && (pWVar2 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this.w,this.id,in_x2), pWVar2 != null)) {
				ppWVar3 = &this._g_5__2;
				*ppWVar3 = pWVar2._Grabbable_k__BackingField;
				func_0x026009b8(ppWVar3);
				if (this.hand != null) {
					__this_00 = UnityEngine_Component.get_transform(this.hand);
					if (*ppWVar3 != null) {
						pUVar4 = (*ppWVar3).snapPoint;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						__this_01 = *ppWVar3;
						if (__this_01 != null) {
							if (bVar1) {
								pUVar4 = __this_01.snapPoint;
							}
							else {
								pUVar4 = UnityEngine_Component.get_transform(__this_01);
							}
							if ((pUVar4 != null) && (value = UnityEngine_Transform.get_position(pUVar4), __this_00 != null)) {
								UnityEngine_Transform.set_position(__this_00,value);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
			}
		LAB_02a0d48c:
			ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemNetworkSelfTest_<Grab>d__39_System_Collections_IEnumerator_Reset__);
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
private sealed class ItemNetworkSelfTest.<Insert>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1164
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ItemNetworkSelfTest <>4__this; // 0x20
	public ItemNetworkSelfTest.World w; // 0x28
	public HandGrabber hand; // 0x30
	public int magId; // 0x38
	public int gunId; // 0x3C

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
		System_Collections_IEnumerator_o *pSVar3;
		Wardraft_Weapons_Gun_o *pWVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Il2CppObject *__this_02;
		MethodInfo *in_x2;
		MethodInfo *in_x4;
		int iVar5;
		UnityEngine_Transform_o *__this_03;
		UnityEngine_Vector3_o value;

		bVar2 = false;
		iVar5 = -1;
		bVar1 = false;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.__4__this == null) goto code_r0x02a0d644;
			pSVar3 = Wardraft_Dev_ItemNetworkSelfTest.Grab(0x0,this.w,this.hand, this.magId,in_x4);
			this.__2__current = pSVar3;
			func_0x026009b8();
			iVar5 = 1;
			bVar1 = true;
			break;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 2;
			bVar1 = true;
			break;
		case 2:
			this.__1__state = -1;
			if ((((this.w == null) || (pWVar4 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this.w,this.gunId,in_x2), pWVar4 == null)) || (pWVar4.magazineWell == null)) || (this.w == null)) {
		code_r0x02a0d644:
				ThrowNullReferenceException();
			}
			__this_03 = pWVar4.magazineWell.socket;
			__this_00 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this.w,this.magId,in_x2);
			if (((__this_00 == null) || (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_03 == null)) || (value = UnityEngine_Transform.get_position(__this_03), __this_01 == null)) goto code_r0x02a0d644;
			UnityEngine_Transform.set_position(__this_01,value);
			__this_02 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_02,0.3);
			this.__2__current = __this_02;
			func_0x026009b8(&this.__2__current,__this_02);
			iVar5 = 3;
			bVar1 = true;
			break;
		case 3:
			break;
		default:
			goto LAB_02a0d638;
		}
		bVar2 = bVar1;
		this.__1__state = iVar5;
		LAB_02a0d638:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemNetworkSelfTest_<Insert>d__41_System_Collections_IEnumerator_Reset__);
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
private sealed class ItemNetworkSelfTest.<Rack>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1165
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public HandGrabber hand; // 0x28
	private GunSlide <slide>5__2; // 0x30
	private int <i>5__3; // 0x38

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
		Wardraft_Interaction_HandGrabber_o *releasingHand;
		Wardraft_Weapons_GunSlide_o *__this_00;
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Il2CppObject *__this_01;
		MethodInfo *extraout_x1;
		int iVar4;
		Wardraft_Weapons_GunSlide_o **ppWVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;

		iVar4 = this.__1__state;
		bVar1 = false;
		if (iVar4 != 2) {
			if (iVar4 == 1) {
				this.__1__state = -1;
				iVar4 = this._i_5__3 + 1;
				this._i_5__3 = iVar4;
				if (0xd < iVar4) {
					releasingHand = this.hand;
					__this_00 = this._slide_5__2;
					if (__this_00 == null) goto LAB_02a0d8d4;
					Wardraft_Weapons_GunSlide.EndInteract(__this_00,releasingHand,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
					__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(__this_01,0.3);
					this.__2__current = __this_01;
					func_0x026009b8(&this.__2__current,__this_01);
					bVar1 = true;
					iVar4 = 2;
					goto LAB_02a0d8b8;
				}
			}
			else {
				if (iVar4 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (this.gun == null) goto LAB_02a0d8d4;
				ppWVar5 = &this._slide_5__2;
				*ppWVar5 = this.gun.slide;
				func_0x026009b8(ppWVar5);
				if (this.hand == null) goto LAB_02a0d8d4;
				pUVar2 = UnityEngine_Component.get_transform(this.hand);
				if (((*ppWVar5 == null) || (pUVar3 = UnityEngine_Component.get_transform(*ppWVar5), pUVar3 == null)) || (UVar6 = UnityEngine_Transform.get_position(pUVar3), pUVar2 == null)) goto LAB_02a0d8d4;
				UnityEngine_Transform.set_position(pUVar2,UVar6);
				if (*ppWVar5 == null) goto LAB_02a0d8d4;
				Wardraft_Weapons_GunSlide.BeginInteract(*ppWVar5,this.hand);
				this._i_5__3 = 0;
			}
			if ((this.hand != null) && (pUVar2 = UnityEngine_Component.get_transform(this.hand), pUVar2 != null)) {
				UVar6 = UnityEngine_Transform.get_position(pUVar2);
				if ((this.gun != null) && (pUVar3 = UnityEngine_Component.get_transform(this.gun), pUVar3 != null)) {
					UVar7 = UnityEngine_Transform.get_forward(pUVar3);
					value.x = UVar6.x - UVar7.x * 0.008;
					value.y = UVar6.y - UVar7.y * 0.008;
					value.z = UVar6.z - UVar7.z * 0.008;
					UnityEngine_Transform.set_position(pUVar2,value);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar4 = 1;
					bVar1 = true;
					goto LAB_02a0d8b8;
				}
			}
		LAB_02a0d8d4:
			ThrowNullReferenceException();
		}
		iVar4 = -1;
		LAB_02a0d8b8:
		this.__1__state = iVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemNetworkSelfTest_<Rack>d__40_System_Collections_IEnumerator_Reset__);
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
private sealed class ItemNetworkSelfTest.<Test>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1166
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ItemNetworkSelfTest <>4__this; // 0x20
	private ItemNetworkSelfTest.World <A>5__2; // 0x28
	private ItemNetworkSelfTest.World <B>5__3; // 0x30
	private ItemNetworkSelfTest.World <C>5__4; // 0x38
	private int <before>5__5; // 0x40
	private bool <aHas>5__6; // 0x44
	private ItemNetworkSelfTest.World <win>5__7; // 0x48
	private ItemNetworkSelfTest.World <lose>5__8; // 0x50
	private Gun <gunA>5__9; // 0x58
	private Gun <gunB>5__10; // 0x60
	private int <remoteBefore>5__11; // 0x68
	private int <guard>5__12; // 0x6C
	private Gun <tecB>5__13; // 0x70
	private Gun <tecA>5__14; // 0x78
	private GunForegrip <fore>5__15; // 0x80
	private int <msgs>5__16; // 0x88
	private int <shotsBefore>5__17; // 0x8C
	private int <ammo>5__18; // 0x90
	private float <t0>5__19; // 0x94
	private float <dump>5__20; // 0x98
	private int <idleStart>5__21; // 0x9C
	private float <heldY>5__22; // 0xA0
	private int <i>5__23; // 0xA4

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
		ushort uVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		uint uVar8;
		Wardraft_Dev_ItemNetworkSelfTest_o *__this_00;
		System_Text_StringBuilder_o *__this_01;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *pWVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *pIVar11;
		VirtualInvokeData *pVVar12;
		System_Array_o *array;
		Wardraft_Weapons_Gun_o *pWVar13;
		Wardraft_Weapons_Magazine_o *pWVar14;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar15;
		Wardraft_Weapons_GunSlide_o *__this_02;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_03;
		UnityEngine_Object_o *pUVar16;
		UnityEngine_Transform_o *pUVar17;
		Il2CppObject *pIVar18;
		System_String_o *pSVar19;
		Wardraft_Dev_ItemNetworkSelfTest_o *__this_04;
		System_Collections_IEnumerator_o *pSVar20;
		UnityEngine_Transform_o *pUVar21;
		Wardraft_Dev_ItemNetworkSelfTest_o *__this_05;
		Wardraft_Interaction_HandGrabber_o *pWVar22;
		Wardraft_Dev_FakeItemServer_o *__this_06;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1_04;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1_05;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1_06;
		MethodInfo *method_03;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1_07;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1_10;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1_11;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *w;
		MethodInfo *method_04;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *in_x2;
		MethodInfo *pMVar23;
		MethodInfo *in_x3;
		System_String_o *in_x4;
		MethodInfo *in_x5;
		byte bVar24;
		Wardraft_Weapons_MagazineWell_o *pWVar25;
		System_Collections_Generic_Dictionary_int__int__c *pSVar26;
		ulong uVar27;
		long lVar28;
		UnityEngine_Vector3_StaticFields *pUVar29;
		int *piVar30;
		Wardraft_Dev_ItemNetworkSelfTest_o *__this_07;
		Wardraft_Interaction_Grabbable_o *__this_08;
		System_Text_StringBuilder_o **ppSVar31;
		Wardraft_Network_Items_ItemNetwork_o *pWVar32;
		System_Collections_Generic_Dictionary_int__int__o *pSVar33;
		Wardraft_Weapons_Magazine_o *pWVar34;
		Wardraft_Weapons_GunForegrip_o **ppWVar35;
		Wardraft_Weapons_GunForegrip_o *__this_09;
		Wardraft_Dev_ItemNetworkSelfTest_World_o **ppWVar36;
		ulong uVar37;
		undefined8 in_d1;
		undefined4 uVar39;
		undefined8 in_d2;
		undefined4 uVar41;
		float fVar42;
		float fVar43;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Quaternion_o value_02;
		undefined1 auVar48 [16];
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_120;
		float fStack_104;
		int iStack_100;
		int iStack_fc;
		float fStack_f8;
		float fStack_f4;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		float fStack_ac;
		undefined8 uStack_a8;
		undefined8 uVar38;
		undefined8 uVar40;

		auVar48._8_8_ = method;
		auVar48._0_8_ = this;
		uVar41 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar39 = (undefined4)((ulong)in_d1 >> 0x20);
		pWVar9 = auVar48._8_8_;
		__this_00 = auVar48._0_8_;
		uStack_a8 = 0;
		fStack_ac = 0.0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._current = 0x0;
		SStack_f0._dictionary = 0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		SStack_f0._currentValue = 0x0;
		if (0x2e < (uint)this.__1__state) {
			return false;
		}
		__this_07 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_ItemNetworkSelfTest._Running_k__BackingField = true;
			if (__this_07 != null) {
				__this_07.failures = 0;
				__this_01 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_01,"=== Item network self-test (3 simulated players, 40 ms each way) ===\n");
				ppSVar31 = &__this_07.report;
				*ppSVar31 = __this_01;
				func_0x026009b8(ppSVar31,__this_01);
				pUVar16 = __this_07.glockPrefab;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pUVar16,null);
				if (!bVar3) {
					if (__this_07.glockPrefab == null) break;
					pUVar16 =  UnityEngine_GameObject.GetComponent<object>(__this_07.glockPrefab,  Method_UnityEngine_GameObject_GetComponent<NetworkedGrabbable>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar16,null);
					if (!bVar3) {
						if (__this_07.glockPrefab == null) break;
						pUVar16 =  UnityEngine_GameObject.GetComponent<object>(__this_07.glockPrefab,  Method_UnityEngine_GameObject_GetComponent<NetworkedGun>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar16,null);
						if (!bVar3) {
							__this_06 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
							Wardraft_Dev_FakeItemServer.ctor(__this_06);
							__this_07.server = __this_06;
							func_0x026009b8(&__this_07.server,__this_06);
							origin.z = 3000.0;
							origin.x = 3000.0;
							origin.y = 300.0;
							pWVar9 = Wardraft_Dev_ItemNetworkSelfTest.MakeWorld(__this_07,"A",1,origin,in_x3);
							this._A_5__2 = pWVar9;
							func_0x026009b8();
							origin_00.z = 3000.0;
							origin_00.x = 3100.0;
							origin_00.y = 300.0;
							pWVar9 = Wardraft_Dev_ItemNetworkSelfTest.MakeWorld(__this_07,"B",2,origin_00,in_x3);
							this._B_5__3 = pWVar9;
							func_0x026009b8();
							origin_01.z = 3000.0;
							origin_01.x = 3200.0;
							origin_01.y = 300.0;
							pWVar9 = Wardraft_Dev_ItemNetworkSelfTest.MakeWorld(__this_07,"C",3,origin_01,in_x3);
							this._C_5__4 = pWVar9;
							func_0x026009b8();
							pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar11,1.5);
							this.__2__current = pIVar11;
							func_0x026009b8(&this.__2__current,pIVar11);
							this.__1__state = 1;
							return true;
						}
					}
				}
				if (*ppSVar31 != null) {
					System_Text_StringBuilder.AppendLine(*ppSVar31,"Prefabs missing network components: run Tools > WARDRAFT > Network > Setup Networked Items first.");
					pMVar23 = extraout_x1;
					goto code_r0x02a0ff00;
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((__this_07 != null) && (this._A_5__2 != null)) && (__this_07.server != null)) {
				Wardraft_Dev_FakeItemServer.Join(__this_07.server,this._A_5__2.client);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.2);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 2;
				goto code_r0x02a1109c;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (((__this_07 != null) && (this._B_5__3 != null)) && (__this_07.server != null)) {
				Wardraft_Dev_FakeItemServer.Join(__this_07.server,this._B_5__3.client);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.6);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 3;
				goto code_r0x02a1109c;
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((__this_07 != null) && (__this_07.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_07.report,"Join: A (master), then B");
				array = func_0x02600adc(int___TypeInfo,3);
				pWVar9 = 0x0;
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
				if (array != null) {
					if (0 < (int)*(ulong *)(array + 0x18)) {
						uVar37 = 0;
						uVar27 = *(ulong *)(array + 0x18) & 0xffffffff;
						do {
							if (uVar27 <= uVar37) goto code_r0x02a11100;
							in_x3 = (ulong)*(uint *)(array + uVar37 * 4 + 0x20);
							pWVar9 = this._B_5__3;
							in_x4 = "join snapshot";
							Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._A_5__2,pWVar9,*(uint *)(array + uVar37 * 4 + 0x20), "join snapshot",0.01,1.0,in_x5);
							uVar27 = (ulong)*(uint *)(array + 0x18);
							uVar37 = uVar37 + 1;
						} while ((long)uVar37 < (long)(int)*(uint *)(array + 0x18));
					}
					if (((this._B_5__3 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,pWVar9), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
						if (pWVar15._Grabbable_k__BackingField._SimulatePhysics_k__BackingField == false) {
							if (((this._A_5__2 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,1,pWVar9), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
							bVar3 = pWVar15._Grabbable_k__BackingField._SimulatePhysics_k__BackingField != false;
						}
						else {
							bVar3 = false;
						}
						Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"untouched scene items are simulated by the master only (B's copy is kinematic)",in_x3);
						if (__this_07.report != null) {
							System_Text_StringBuilder.AppendLine(__this_07.report,"1. Ownership on grab");
							uVar8 = Wardraft_Dev_ItemNetworkSelfTest.TotalMessages(__this_07,method_04);
							pWVar9 = this._A_5__2;
							this._before_5__5 = uVar8;
							if (pWVar9 != null) {
								pSVar20 = Wardraft_Dev_ItemNetworkSelfTest.Grab((ulong)uVar8,pWVar9, pWVar9.right,1,in_x4);
								this.__2__current = pSVar20;
								func_0x026009b8(&this.__2__current,pSVar20);
								iVar7 = 4;
								goto code_r0x02a10940;
							}
						}
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this._A_5__2 != null) && (pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._A_5__2,1,in_x2), pWVar13 != null)) {
				if (pWVar13._IsAuthority_k__BackingField == false) {
					bVar3 = false;
				}
				else {
					pWVar9 = this._A_5__2;
					if (pWVar9 == null) break;
					pWVar32 = pWVar9.core;
					pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(pWVar9,1,in_x2);
					if (pWVar32 == null) break;
					bVar3 = Wardraft_Network_Items_ItemNetwork.IsMine(pWVar32,pWVar15);
				}
				if (__this_07 != null) {
					Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"grab is instant: A controls the Glock the same frame",in_x3);
					pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar11,0.3);
					this.__2__current = pIVar11;
					func_0x026009b8(&this.__2__current,pIVar11);
					iVar7 = 5;
					goto code_r0x02a1109c;
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if (((__this_07 != null) && (__this_07.server != null)) && (pSVar33 = __this_07.server.properties, pSVar33 != null)) {
				pSVar26 = pSVar33.klass;
				uVar2._0_1_ = (pSVar26._2).rank;
				uVar2._1_1_ = (pSVar26._2).minimumAlignment;
				uVar37 = (ulong)uVar2;
				if (uVar37 != 0) {
					piVar30 = &((pSVar26._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar30 + -2)).interfaceType == System_Collections_Generic_IReadOnlyDictionary<int,_int>_TypeInfo) {
							pVVar12 = &(pSVar26.vtable)._0_Equals + *piVar30;
							goto code_r0x02a10af0;
						}
						uVar37 = uVar37 - 1;
						piVar30 = piVar30 + 4;
					} while (uVar37 != 0);
				}
				pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pSVar33, System_Collections_Generic_IReadOnlyDictionary<int,_int>_TypeInfo,0);
		code_r0x02a10af0:
				pMVar23 = pVVar12.method;
				(*pVVar12.methodPtr)(pSVar33,1,(long)&uStack_a8 + 4);
				iVar7 = uStack_a8._4_4_;
				iVar5 = Wardraft_Network_Items_ItemNetwork.Encode(1,2);
				pSVar19 = "server holder value = A, right hand";
				Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,iVar7 == iVar5,"server holder value = A, right hand",pMVar23);
				if (((this._B_5__3 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,pSVar19), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
					if (pWVar15._Grabbable_k__BackingField._HeldElsewhere_k__BackingField == false) {
						bVar3 = false;
					}
					else {
						if ((this._B_5__3 == null) || (pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._B_5__3,1,pSVar19), pWVar13 == null)) break;
						bVar3 = pWVar13._IsAuthority_k__BackingField == false;
					}
					pSVar19 = "B's copy: held elsewhere, not authority";
					Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"B's copy: held elsewhere, not authority",pMVar23);
					if ((((this._B_5__3 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,pSVar19), pWVar15 != null)) && (this._B_5__3 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
						pMVar23 = 0x0;
						bVar3 = Wardraft_Interaction_Grabbable.TryGetGrabDistance(pWVar15._Grabbable_k__BackingField,this._B_5__3.right,&fStack_ac);
						Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,(bool)(~bVar3 & 1),"B can't grab the Glock out of A's hand",pMVar23);
						if (((this._A_5__2 != null) && (pWVar22 = this._A_5__2.right, pWVar22 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar22), pUVar17 != null)) {
							UVar44 = UnityEngine_Transform.get_position(pUVar17);
							value_01.x = UVar44.x + 0.3;
							value_01.y = UVar44.y + 0.2;
							value_01.z = UVar44.z + 0.1;
							UnityEngine_Transform.set_position(pUVar17,value_01);
							if ((this._A_5__2 != null) && (pWVar22 = this._A_5__2.right, pWVar22 != null)) {
								pUVar17 = UnityEngine_Component.get_transform(pWVar22);
								value_02 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT812(0x3f060a923e32b8c2));
								if (pUVar17 != null) {
									UnityEngine_Transform.set_rotation(pUVar17,value_02);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar7 = 6;
									goto code_r0x02a1109c;
								}
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 7;
			goto code_r0x02a1109c;
		case 7:
			this.__1__state = -1;
			if (__this_07 != null) {
				pMVar23 = 0x1;
				Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._A_5__2,this._B_5__3,1,"held gun glued to A's networked hand",0.01,1.0,in_x5);
				iVar5 = Wardraft_Dev_ItemNetworkSelfTest.TotalMessages(__this_07,method_01);
				iVar7 = this._before_5__5;
				iVar6 = Wardraft_Dev_ItemNetworkSelfTest.TotalMessages(__this_07,method_02);
				SStack_120._dictionary._0_4_ = (float)(iVar6 - this._before_5__5);
				pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
				pSVar19 = System_String.Format("a grab costs ≤3 messages ({0})",pIVar11);
				Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,iVar5 - iVar7 < 4,pSVar19,pMVar23);
				if (__this_07.report != null) {
					pMVar23 = 0x0;
					System_Text_StringBuilder.AppendLine(__this_07.report,"2. Simultaneous grab (A left hand + B right hand, same frame)");
					if ((this._A_5__2 != null) && (pWVar22 = this._A_5__2.left, pWVar22 != null))
					{
						pUVar17 = UnityEngine_Component.get_transform(pWVar22);
						if (((this._A_5__2 != null) && (((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,pMVar23), pWVar15 != 0x0 && (pWVar15._Grabbable_k__BackingField != null)) && (pUVar21 = pWVar15._Grabbable_k__BackingField.snapPoint, pUVar21 != null)))) && (UVar44 = UnityEngine_Transform.get_position(pUVar21), pUVar17 != null)) {
							UnityEngine_Transform.set_position(pUVar17,UVar44);
							if ((this._B_5__3 != null) && (pWVar22 = this._B_5__3.right, pWVar22 != null)) {
								pUVar17 = UnityEngine_Component.get_transform(pWVar22);
								if (((this._B_5__3 != null) && ((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,pMVar23), pWVar15 != 0x0 && (pWVar15._Grabbable_k__BackingField != null)))) && ((pUVar21 = pWVar15._Grabbable_k__BackingField.snapPoint, pUVar21 != 0x0 && (UVar44 = UnityEngine_Transform.get_position(pUVar21), pUVar17 != null)))) {
									UnityEngine_Transform.set_position(pUVar17,UVar44);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar7 = 8;
									goto code_r0x02a1109c;
								}
							}
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,in_x2), pWVar15 != null)) && ((this._A_5__2 != 0x0 && (pWVar15._Grabbable_k__BackingField != null)))) {
				pMVar23 = 0x0;
				Wardraft_Interaction_Grabbable.BeginInteract(pWVar15._Grabbable_k__BackingField,this._A_5__2.left);
				if ((((this._B_5__3 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,pMVar23), pWVar15 != null)) && (this._B_5__3 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
					pMVar23 = 0x0;
					Wardraft_Interaction_Grabbable.BeginInteract(pWVar15._Grabbable_k__BackingField,this._B_5__3.right);
					if (((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,pMVar23), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
						bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar15._Grabbable_k__BackingField);
						if (bVar3) {
							if (((this._B_5__3 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,pMVar23), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
							bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar15._Grabbable_k__BackingField);
						}
						else {
							bVar3 = false;
						}
						if (__this_07 != null) {
							Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"both feel it instantly in hand",in_x3);
							pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar11,0.4);
							this.__2__current = pIVar11;
							func_0x026009b8(&this.__2__current,pIVar11);
							iVar7 = 9;
							goto code_r0x02a1109c;
						}
					}
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			if (((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,in_x2), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
				bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar15._Grabbable_k__BackingField);
				this._aHas_5__6 = bVar3;
				if (((this._B_5__3 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,in_x2), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
					bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar15._Grabbable_k__BackingField);
					bVar3 = this._aHas_5__6;
					SStack_120._dictionary._0_4_ = (float)CONCAT31(SStack_120._dictionary._1_3_,bVar3);
					pIVar11 = func_0x02600b74(bool_TypeInfo,&SStack_120);
					fStack_f4 = (float)CONCAT31(fStack_f4._1_3_,bVar4);
					pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_f4);
					pMVar23 = 0x0;
					pSVar19 = System_String.Format("exactly one keeps it (A={0}, B={1})",pIVar11,pIVar18);
					if (__this_07 != null) {
						Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3 != bVar4,pSVar19,pMVar23);
						if ((__this_07.server != null) && (pSVar33 = __this_07.server.properties, pSVar33 != null)) {
							pSVar26 = pSVar33.klass;
							uVar1._0_1_ = (pSVar26._2).rank;
							uVar1._1_1_ = (pSVar26._2).minimumAlignment;
							uVar37 = (ulong)uVar1;
							if (uVar37 != 0) {
								piVar30 = &((pSVar26._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar30 + -2)).interfaceType == System_Collections_Generic_IReadOnlyDictionary<int,_int>_TypeInfo) {
										pVVar12 = &(pSVar26.vtable)._0_Equals + *piVar30;
										goto code_r0x02a10ca8;
									}
									uVar37 = uVar37 - 1;
									piVar30 = piVar30 + 4;
								} while (uVar37 != 0);
							}
							pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pSVar33, System_Collections_Generic_IReadOnlyDictionary<int,_int>_TypeInfo,0);
		code_r0x02a10ca8:
							pMVar23 = pVVar12.method;
							(*pVVar12.methodPtr)(pSVar33,2,&uStack_a8);
							SStack_120._dictionary._0_4_ = (float)Wardraft_Network_Items_ItemNetwork.ActorOf((int)uStack_a8);
							if ((this._aHas_5__6 == false) || (SStack_120._dictionary._0_4_ != 1.4013e-45)) {
								bVar4 = bVar4 && SStack_120._dictionary._0_4_ == 2.8026e-45;
							}
							else {
								bVar4 = true;
							}
							pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
							pSVar19 = System_String.Format("server says the winner holds it (actor {0})",pIVar11);
							Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar4,pSVar19,pMVar23);
							lVar28 = 0x30;
							if (this._aHas_5__6 != false) {
								lVar28 = 0x28;
							}
							this._win_5__7 = *(Wardraft_Dev_ItemNetworkSelfTest_World_o **)((long)&this.klass + lVar28);
							func_0x026009b8();
							lVar28 = 0x28;
							if (this._aHas_5__6 != false) {
								lVar28 = 0x30;
							}
							ppWVar36 = &this._lose_5__8;
							*ppWVar36 = *(Wardraft_Dev_ItemNetworkSelfTest_World_o **) ((long)&this.klass + lVar28);
							func_0x026009b8(ppWVar36);
							if (((*ppWVar36 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(*ppWVar36,2,pSVar19), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
								bVar3 = false;
								if (pWVar15._Grabbable_k__BackingField._HeldElsewhere_k__BackingField != false) {
									if (((*ppWVar36 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(*ppWVar36,2,pSVar19), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
									bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar15._Grabbable_k__BackingField);
									bVar3 = !bVar3;
								}
								Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"loser's hand let go, its copy follows the winner",pMVar23);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar7 = 10;
								goto code_r0x02a1109c;
							}
						}
					}
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if (__this_07 == null) break;
			pWVar9 = this._lose_5__8;
			Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._win_5__7,pWVar9,2,"no duplicate / teleport: loser sees it in the winner's hand",0.01,1.0,in_x5);
			if (this._aHas_5__6 != false) {
				if (((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,pWVar9), pWVar15 != null)) && (this._A_5__2 != null)) {
					__this_08 = pWVar15._Grabbable_k__BackingField;
					pWVar22 = this._A_5__2.left;
					if (__this_08 != null) {
						Wardraft_Interaction_Grabbable.EndInteract(__this_08,pWVar22,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
						pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar11,1.2);
						this.__2__current = pIVar11;
						func_0x026009b8(&this.__2__current,pIVar11);
						iVar7 = 0xb;
						goto code_r0x02a1109c;
					}
				}
				break;
			}
			goto code_r0x02a10564;
		case 0xb:
			pWVar9 = this._B_5__3;
			this.__1__state = -1;
			if ((pWVar9 != null) && (__this_07 != null)) {
				pSVar20 = Wardraft_Dev_ItemNetworkSelfTest.Grab(__this_00,pWVar9,pWVar9.right,2,in_x4);
				this.__2__current = pSVar20;
				func_0x026009b8(&this.__2__current,pSVar20);
				iVar7 = 0xc;
				goto code_r0x02a1109c;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,0.3);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar7 = 0xd;
			goto code_r0x02a0ea50;
		case 0xd:
			this.__1__state = -1;
			if (((this._B_5__3 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,in_x2), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
			bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar15._Grabbable_k__BackingField);
			if (bVar3) {
				if (((this._A_5__2 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,in_x2), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
				bVar3 = pWVar15._Grabbable_k__BackingField._HeldElsewhere_k__BackingField != false;
			}
			else {
				bVar3 = false;
			}
			if (__this_07 == null) break;
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"B grabbed the TEC-9 A had dropped",in_x3);
		code_r0x02a10564:
			if (__this_07.report != null) {
				pMVar23 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_07.report,"3. Glock: mag in, rack, shots, slide lock, tactical reload, slide release");
				if (this._A_5__2 != null) {
					Wardraft_Weapons_LocalPlayerHead.Override = this._A_5__2.head;
					func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
					if (this._A_5__2 != null) {
						pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._A_5__2,1,pMVar23);
						this._gunA_5__9 = pWVar13;
						func_0x026009b8(&this._gunA_5__9,pWVar13);
						if (this._B_5__3 != null) {
							pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._B_5__3,1,pMVar23);
							this._gunB_5__10 = pWVar13;
							func_0x026009b8(&this._gunB_5__10,pWVar13);
							pWVar9 = this._A_5__2;
							if (pWVar9 != null) {
								pSVar20 = Wardraft_Dev_ItemNetworkSelfTest.Insert(__this_07,pWVar9,pWVar9.left,1,3,in_x5);
								this.__2__current = pSVar20;
								func_0x026009b8(&this.__2__current,pSVar20);
								iVar7 = 0xe;
		code_r0x02a10940:
								this.__1__state = iVar7;
								return true;
							}
						}
					}
				}
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if (((this._gunA_5__9 != null) && (pWVar25 = this._gunA_5__9.magazineWell, pWVar25 != null)) && (this._A_5__2 != null)) {
				pWVar34 = pWVar25._Current_k__BackingField;
				pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,3,in_x2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar23 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(pWVar34,pWVar14);
				if (bVar3) {
					if (((this._gunB_5__10 == null) || (pWVar25 = this._gunB_5__10.magazineWell, pWVar25 == null)) || (this._B_5__3 == null)) break;
					pWVar34 = pWVar25._Current_k__BackingField;
					pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,3,pMVar23);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar34,pWVar14);
				}
				else {
					bVar3 = false;
				}
				if (__this_07 != null) {
					Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"mag seated on both",in_x3);
					if (this._A_5__2 != null) {
						pSVar20 = Wardraft_Dev_ItemNetworkSelfTest.Rack(__this_05,w,this._A_5__2.left,this._gunA_5__9, in_x4);
						this.__2__current = pSVar20;
						func_0x026009b8(&this.__2__current,pSVar20);
						iVar7 = 0xf;
						goto code_r0x02a1109c;
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,0.2);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar7 = 0x10;
			goto code_r0x02a0ea50;
		case 0x10:
			this.__1__state = -1;
			if (this._gunA_5__9 == null) break;
			if (this._gunA_5__9._HasRoundChambered_k__BackingField == false) {
		code_r0x02a0ff10:
				bVar3 = false;
			}
			else {
				if (this._gunB_5__10 == null) break;
				if (this._gunB_5__10._HasRoundChambered_k__BackingField == false) goto code_r0x02a0ff10;
				if (((this._B_5__3 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,3,in_x2), pWVar14 == null)) || (this._A_5__2 == null)) break;
				iVar7 = pWVar14._Rounds_k__BackingField;
				pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,3,in_x2);
				if (pWVar14 == null) break;
				bVar3 = iVar7 == pWVar14._Rounds_k__BackingField;
			}
			if ((this._A_5__2 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,3,in_x2), pWVar14 == null)) break;
			SStack_120._dictionary._0_4_ = (float)pWVar14._Rounds_k__BackingField;
			pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
			if ((this._B_5__3 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,3,in_x2), pWVar14 == null)) break;
			fStack_f4 = (float)pWVar14._Rounds_k__BackingField;
			pIVar18 = func_0x02600b74(int_TypeInfo,&fStack_f4);
			pMVar23 = 0x0;
			pSVar19 = System_String.Format("racked: chambered on both, mag {0} = {1}",pIVar11,pIVar18);
			if (__this_07 == null) break;
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,pSVar19,pMVar23);
			if (((this._B_5__3 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,pSVar19), pWVar15 == null)) || (pWVar15._Gun_k__BackingField == null)) break;
			iVar7 = pWVar15._Gun_k__BackingField._RemoteShotsPlayed_k__BackingField;
			this._i_5__23 = 0;
			this._remoteBefore_5__11 = iVar7;
			pWVar9 = extraout_x1_10;
			goto code_r0x02a0ffd0;
		case 0x11:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x12;
			goto code_r0x02a1109c;
		case 0x12:
			this.__1__state = -1;
			if (this._A_5__2 != null) {
				pWVar22 = this._A_5__2.right;
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar9 = extraout_x1_05;
				}
				Wardraft_Dev_ItemNetworkSelfTest.SetTrigger(pWVar22,0.0,pWVar9);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.12);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 0x13;
				goto code_r0x02a1109c;
			}
			break;
		case 0x13:
			this.__1__state = -1;
			iVar7 = this._i_5__23 + 1;
			this._i_5__23 = iVar7;
			if (2 < iVar7) {
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.3);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 0x14;
				goto code_r0x02a1109c;
			}
		code_r0x02a0ffd0:
			if (this._A_5__2 != null) {
				pWVar22 = this._A_5__2.right;
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar9 = extraout_x1_11;
				}
				Wardraft_Dev_ItemNetworkSelfTest.SetTrigger(pWVar22,1.0,pWVar9);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 0x11;
				goto code_r0x02a1109c;
			}
			break;
		case 0x14:
			this.__1__state = -1;
			if (((this._B_5__3 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,in_x2), pWVar15 == null)) || ((pWVar15._Gun_k__BackingField == 0x0 || (this._B_5__3 == null)))) break;
			iVar7 = pWVar15._Gun_k__BackingField._RemoteShotsPlayed_k__BackingField;
			iVar5 = this._remoteBefore_5__11;
			pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,in_x2);
			if ((pWVar15 == null) || (pWVar15._Gun_k__BackingField == null)) break;
			SStack_120._dictionary._0_4_ = (float)(pWVar15._Gun_k__BackingField._RemoteShotsPlayed_k__BackingField - this._remoteBefore_5__11);
			pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
			pSVar19 = System_String.Format("3 shots fired, B replayed {0}",pIVar11);
			if (__this_07 == null) break;
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,iVar7 - iVar5 == 3,pSVar19,in_x3);
			if (((this._B_5__3 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,3,pSVar19), pWVar14 == null)) || (this._A_5__2 == null)) break;
			iVar7 = pWVar14._Rounds_k__BackingField;
			pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,3,pSVar19);
			if ((pWVar14 == null) || (this._A_5__2 == null)) break;
			iVar5 = pWVar14._Rounds_k__BackingField;
			pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,3,pSVar19);
			if (pWVar14 == null) break;
			fStack_f4 = (float)pWVar14._Rounds_k__BackingField;
			pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_f4);
			in_x2 =  System_String.Format("rounds match ({0})",pIVar11);
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,iVar7 == iVar5,in_x2,in_x3);
			this._guard_5__12 = 0;
			pWVar9 = extraout_x1_04;
			goto code_r0x02a0f750;
		case 0x15:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x16;
			goto code_r0x02a1109c;
		case 0x16:
			this.__1__state = -1;
			if (this._A_5__2 != null) {
				pWVar22 = this._A_5__2.right;
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar9 = extraout_x1_06;
				}
				Wardraft_Dev_ItemNetworkSelfTest.SetTrigger(pWVar22,0.0,pWVar9);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.1);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 0x17;
				goto code_r0x02a1109c;
			}
			break;
		case 0x17:
			this.__1__state = -1;
		code_r0x02a0f750:
			if (this._gunA_5__9 == null) break;
			if (this._gunA_5__9._HasRoundChambered_k__BackingField == false) {
				if ((this._A_5__2 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,3,in_x2), pWVar14 == null)) break;
				pWVar9 = extraout_x1_07;
				if (0 < pWVar14._Rounds_k__BackingField) goto code_r0x02a0f780;
			}
			else {
		code_r0x02a0f780:
				iVar7 = this._guard_5__12;
				this._guard_5__12 = iVar7 + 1;
				if (iVar7 < 0x28) {
					if (this._A_5__2 != null) {
						pWVar22 = this._A_5__2.right;
						if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar9 = extraout_x1_08;
						}
						Wardraft_Dev_ItemNetworkSelfTest.SetTrigger(pWVar22,1.0,pWVar9);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar7 = 0x15;
						goto code_r0x02a1109c;
					}
					break;
				}
			}
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,0.4);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar7 = 0x18;
		code_r0x02a1109c:
			this.__1__state = iVar7;
			return true;
		case 0x18:
			this.__1__state = -1;
			if (this._gunA_5__9 != null) {
				bVar3 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gunA_5__9);
				if (this._gunB_5__10 != null) {
					bVar4 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gunB_5__10);
					if (bVar3 == bVar4) {
						if ((this._B_5__3 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,3,in_x2), pWVar14 == null)) break;
						bVar3 = pWVar14._Rounds_k__BackingField == 0;
					}
					else {
						bVar3 = false;
					}
					if (this._gunA_5__9 != null) {
						bVar4 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gunA_5__9);
						fStack_f4 = (float)CONCAT31(fStack_f4._1_3_,bVar4);
						pIVar11 = func_0x02600b74(bool_TypeInfo,&fStack_f4);
						if (this._gunB_5__10 != null) {
							bVar4 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gunB_5__10);
							fStack_f8 = (float)CONCAT31(fStack_f8._1_3_,bVar4);
							pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_f8);
							pMVar23 = 0x0;
							pSVar19 = System_String.Format("emptied: slide locked on A={0} / B={1}, B mag 0",pIVar11,pIVar18);
							if (__this_07 != null) {
								Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,pSVar19,pMVar23);
								if ((((this._B_5__3 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,pSVar19), pWVar15 != null)) && (pWVar15._Gun_k__BackingField != null)) && (this._A_5__2 != null)) {
									iVar7 = pWVar15._Gun_k__BackingField._RemoteShotsPlayed_k__BackingField;
									iVar5 = this._remoteBefore_5__11;
									pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,3,pSVar19);
									if ((pWVar14 != null) && (this._B_5__3 != null)) {
										iVar6 = pWVar14.capacity;
										pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,1,pSVar19);
										if ((pWVar15 != null) && (pWVar15._Gun_k__BackingField != null)) {
											SStack_120._dictionary._0_4_ = (float)(pWVar15._Gun_k__BackingField._RemoteShotsPlayed_k__BackingField - this._remoteBefore_5__11);
											pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
											pSVar19 = System_String.Format("every round replayed on B ({0})",pIVar11);
											Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,iVar7 - iVar5 == iVar6,pSVar19,pMVar23);
											if ((this._A_5__2 != null) && (pWVar22 = this._A_5__2.left, pWVar22 != null)) {
												pUVar17 = UnityEngine_Component.get_transform(pWVar22);
												if ((this._A_5__2 != null) && ((((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,4,pSVar19), pWVar15 != 0x0 && (pWVar15._Grabbable_k__BackingField != null)) && (pUVar21 = pWVar15._Grabbable_k__BackingField.snapPoint, pUVar21 != null)) && (UVar44 = UnityEngine_Transform.get_position(pUVar21), pUVar17 != null)))) {
													UnityEngine_Transform.set_position(pUVar17,UVar44);
													this.__2__current = 0x0;
													func_0x026009b8(&this.__2__current,0);
													iVar7 = 0x19;
													goto code_r0x02a1109c;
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
			break;
		case 0x19:
			this.__1__state = -1;
			if (((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,4,in_x2), pWVar15 != null)) && ((this._A_5__2 != 0x0 && (pWVar15._Grabbable_k__BackingField != null)))) {
				Wardraft_Interaction_Grabbable.BeginInteract(pWVar15._Grabbable_k__BackingField,this._A_5__2.left);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 0x1a;
				goto code_r0x02a1109c;
			}
			break;
		case 0x1a:
			this.__1__state = -1;
			if ((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,4,in_x2), pWVar15 != null)) {
				pUVar17 = UnityEngine_Component.get_transform(pWVar15);
				if ((this._A_5__2 != null) && (((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,3,in_x2), pWVar15 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar15), pUVar21 != null)) && (UVar44 = UnityEngine_Transform.get_position(pUVar21), pUVar17 != null)))) {
					UnityEngine_Transform.set_position(pUVar17,UVar44);
					pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar11,0.05);
					this.__2__current = pIVar11;
					func_0x026009b8(&this.__2__current,pIVar11);
					iVar7 = 0x1b;
					goto code_r0x02a1109c;
				}
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			if ((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,4,in_x2), pWVar15 != null)) {
				pUVar17 = UnityEngine_Component.get_transform(pWVar15);
				if ((this._A_5__2 != null) && ((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,4,in_x2), pWVar15 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar15), pUVar21 != null)))) {
					UVar44 = UnityEngine_Transform.get_position(pUVar21);
					if (pUVar17 != null) {
						pUVar29 = UnityEngine_Vector3_TypeInfo.static_fields;
						value.z = UVar44.z + (pUVar29.leftVector).z * 0.3;
						value.y = UVar44.y + (pUVar29.leftVector).y * 0.3;
						value.x = UVar44.x + (pUVar29.leftVector).x * 0.3;
						UnityEngine_Transform.set_position(pUVar17,value);
						pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar11,0.5);
						this.__2__current = pIVar11;
						func_0x026009b8(&this.__2__current,pIVar11);
						iVar7 = 0x1c;
						goto code_r0x02a1109c;
					}
				}
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			if ((this._gunA_5__9 != null) && (pWVar25 = this._gunA_5__9.magazineWell, pWVar25 != null)) {
				pWVar14 = pWVar25._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar14,null);
				if (bVar3) {
					if ((this._gunB_5__10 == null) || (pWVar25 = this._gunB_5__10.magazineWell, pWVar25 == null)) break;
					pWVar14 = pWVar25._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar14,null);
				}
				else {
					bVar3 = false;
				}
				if (__this_07 != null) {
					pSVar19 = "tactical swap knocked the old mag out on both";
					Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"tactical swap knocked the old mag out on both",in_x3);
					if ((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,4,pSVar19), pWVar15 != null)) {
						pUVar17 = UnityEngine_Component.get_transform(pWVar15);
						if ((this._gunA_5__9 != null) && (((pWVar25 = this._gunA_5__9.magazineWell, pWVar25 != 0x0 && (pUVar21 = pWVar25.socket, pUVar21 != null)) && (UVar44 = UnityEngine_Transform.get_position(pUVar21), pUVar17 != null)))) {
							UnityEngine_Transform.set_position(pUVar17,UVar44);
							pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar11,0.4);
							this.__2__current = pIVar11;
							func_0x026009b8(&this.__2__current,pIVar11);
							iVar7 = 0x1d;
							goto code_r0x02a1109c;
						}
					}
				}
			}
			break;
		case 0x1d:
			this.__1__state = -1;
			if ((this._gunA_5__9 != null) && (__this_02 = this._gunA_5__9.slide, __this_02 != null)) {
				Wardraft_Weapons_GunSlide.ReleaseLock(__this_02);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.5);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 0x1e;
				goto code_r0x02a1109c;
			}
			break;
		case 0x1e:
			this.__1__state = -1;
			if (((this._gunB_5__10 == null) || (pWVar25 = this._gunB_5__10.magazineWell, pWVar25 == null)) || (this._B_5__3 == null)) break;
			pWVar34 = pWVar25._Current_k__BackingField;
			pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,4,in_x2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pMVar23 = 0x0;
			bVar3 = UnityEngine_Object.op_Equality(pWVar34,pWVar14);
			if (bVar3) {
				if (this._gunB_5__10 == null) break;
				bVar3 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gunB_5__10);
				if (bVar3) goto code_r0x02a0f4cc;
				if (this._gunB_5__10 == null) break;
				if (this._gunB_5__10._HasRoundChambered_k__BackingField == false) {
					bVar3 = false;
				}
				else {
					if (((this._B_5__3 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,4,pMVar23), pWVar14 == null)) || (this._A_5__2 == null)) break;
					iVar7 = pWVar14._Rounds_k__BackingField;
					pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,4,pMVar23);
					if (pWVar14 == null) break;
					bVar3 = iVar7 == pWVar14._Rounds_k__BackingField;
				}
			}
			else {
		code_r0x02a0f4cc:
				bVar3 = false;
			}
			if (this._gunB_5__10 != null) {
				bVar4 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gunB_5__10);
				fStack_f4 = (float)CONCAT31(fStack_f4._1_3_,bVar4);
				pIVar11 = func_0x02600b74(bool_TypeInfo,&fStack_f4);
				if (this._gunB_5__10 != null) {
					fStack_f8 = (float)CONCAT31(fStack_f8._1_3_, this._gunB_5__10._HasRoundChambered_k__BackingField);
					pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_f8);
					if ((this._B_5__3 != null) && (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,4,pMVar23), pWVar14 != null)) {
						SStack_120._dictionary._0_4_ = (float)pWVar14._Rounds_k__BackingField;
						pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_120);
						pSVar19 = System_String.Format("new mag + slide release on B: locked={0}, chambered={1}, mag {2}",pIVar11,pIVar18,pIVar10);
						if (__this_07 != null) {
							Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,pSVar19,pIVar10);
							pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar11,1.5);
							this.__2__current = pIVar11;
							func_0x026009b8(&this.__2__current,pIVar11);
							iVar7 = 0x1f;
							goto code_r0x02a1109c;
						}
					}
				}
			}
			break;
		case 0x1f:
			this.__1__state = -1;
			if (__this_07 != null) {
				pWVar9 = this._B_5__3;
				pMVar23 = 0x3;
				Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._A_5__2,pWVar9,3,"ejected empty mag lands in the same place",0.01,2.0,in_x5);
				if ((this._B_5__3 != null) && (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,3,pWVar9), pWVar14 != null)) {
					Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,pWVar14._Rounds_k__BackingField == 0,"ejected mag stays empty on B",pMVar23);
					if (__this_07.report != null) {
						pMVar23 = 0x0;
						System_Text_StringBuilder.AppendLine(__this_07.report,"4. TEC-9: charging handle, two-handed foregrip, full-auto batching");
						if (this._B_5__3 != null) {
							Wardraft_Weapons_LocalPlayerHead.Override = this._B_5__3.head;
							func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
							if (this._B_5__3 != null) {
								pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._B_5__3,2,pMVar23);
								this._tecB_5__13 = pWVar13;
								func_0x026009b8(&this._tecB_5__13,pWVar13);
								if (this._A_5__2 != null) {
									pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._A_5__2,2,pMVar23);
									this._tecA_5__14 = pWVar13;
									func_0x026009b8(&this._tecA_5__14,pWVar13);
									pWVar9 = this._B_5__3;
									if (pWVar9 != null) {
										pSVar20 = Wardraft_Dev_ItemNetworkSelfTest.Insert(__this_07,pWVar9,pWVar9.left,2,5,in_x5);
										this.__2__current = pSVar20;
										func_0x026009b8(&this.__2__current,pSVar20);
										iVar7 = 0x20;
										goto code_r0x02a1109c;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x20:
			this.__1__state = -1;
			if ((this._B_5__3 != null) && (__this_07 != null)) {
				pSVar20 = Wardraft_Dev_ItemNetworkSelfTest.Rack(__this_00,pWVar9,this._B_5__3.left,this._tecB_5__13, in_x4);
				this.__2__current = pSVar20;
				func_0x026009b8(&this.__2__current,pSVar20);
				iVar7 = 0x21;
				goto code_r0x02a1109c;
			}
			break;
		case 0x21:
			this.__1__state = -1;
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,0.2);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar7 = 0x22;
			goto code_r0x02a0ea50;
		case 0x22:
			this.__1__state = -1;
			if (((this._tecA_5__14 != null) && (pWVar25 = this._tecA_5__14.magazineWell, pWVar25 != null)) && (this._A_5__2 != null)) {
				pWVar34 = pWVar25._Current_k__BackingField;
				pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,5,in_x2);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar34,pWVar14);
				if (bVar3) {
					if (this._tecA_5__14 == null) break;
					bVar3 = this._tecA_5__14._HasRoundChambered_k__BackingField != false;
				}
				else {
					bVar3 = false;
				}
				if (__this_07 != null) {
					pSVar19 = "A sees the mag in + chambered";
					Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"A sees the mag in + chambered",in_x3);
					if (this._tecB_5__13 != null) {
						ppWVar35 = &this._fore_5__15;
						*ppWVar35 = this._tecB_5__13.foregrip;
						func_0x026009b8(ppWVar35);
						if ((this._B_5__3 != null) && (pWVar22 = this._B_5__3.left, pWVar22 != null)) {
							pUVar17 = UnityEngine_Component.get_transform(pWVar22);
							if ((*ppWVar35 != null) && (pUVar21 = UnityEngine_Component.get_transform(*ppWVar35), pUVar21 != null)) {
								UVar44 = UnityEngine_Transform.get_position(pUVar21);
								if ((*ppWVar35 != null) && (pUVar21 = UnityEngine_Component.get_transform(*ppWVar35), pUVar21 != null)) {
									UVar45 = UnityEngine_Transform.get_forward(pUVar21);
									if ((this._B_5__3 != null) && ((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,pSVar19), pWVar15 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar15), pUVar21 != null)))) {
										UVar46 = UnityEngine_Transform.get_up(pUVar21);
										if ((this._B_5__3 != null) && ((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,pSVar19), pWVar15 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar15), pUVar21 != null)))) {
											UVar47 = UnityEngine_Transform.get_right(pUVar21);
											if (pUVar17 != null) {
												value_00.z = UVar44.z + UVar45.z * 0.05 + UVar46.z * 0.04 + UVar47.z * 0.03;
												value_00.y = UVar44.y + UVar45.y * 0.05 + UVar46.y * 0.04 + UVar47.y * 0.03;
												value_00.x = UVar44.x + UVar45.x * 0.05 + UVar46.x * 0.04 + UVar47.x * 0.03;
												UnityEngine_Transform.set_position(pUVar17,value_00);
												if ((this._B_5__3 != null) && (this._fore_5__15 != null)) {
													pMVar23 = 0x0;
													Wardraft_Weapons_GunForegrip.BeginInteract(this._fore_5__15,this._B_5__3.left);
													if ((this._B_5__3 != null) && ((pWVar22 = this._B_5__3.left, pWVar22 != 0x0 && (pUVar17 = UnityEngine_Component.get_transform(pWVar22), pUVar17 != null)))) {
														UVar44 = UnityEngine_Transform.get_position(pUVar17);
														if ((this._B_5__3 != null) && ((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._B_5__3,2,pMVar23), pWVar15 != 0x0 && (pUVar21 = UnityEngine_Component.get_transform(pWVar15), pUVar21 != null)))) {
															UVar45 = UnityEngine_Transform.get_right(pUVar21);
															UVar47.x = UVar44.x + UVar45.x * 0.05;
															UVar47.y = UVar44.y + UVar45.y * 0.05;
															UVar47.z = UVar44.z + UVar45.z * 0.05;
															UnityEngine_Transform.set_position(pUVar17,UVar47);
															pIVar11 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
															UnityEngine_WaitForSeconds.ctor(pIVar11,0.6);
															this.__2__current = pIVar11;
															func_0x026009b8(&this.__2__current,pIVar11);
															iVar7 = 0x23;
															goto code_r0x02a1109c;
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
			break;
		case 0x23:
			this.__1__state = -1;
			if (__this_07 == null) break;
			in_x2 = this._A_5__2;
			Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._B_5__3,in_x2,2,"two-handed aim matches (A aims B's copy at B's support hand)",0.01,2.0,in_x5);
			if ((this._B_5__3 == null) || (pWVar32 = this._B_5__3.core, pWVar32 == null)) break;
			this._msgs_5__16 = pWVar32._MessagesSent_k__BackingField;
			if ((this._A_5__2 == null) || ((pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,in_x2), pWVar15 == 0x0 || (pWVar15._Gun_k__BackingField == null)))) break;
			this._shotsBefore_5__17 = pWVar15._Gun_k__BackingField._RemoteShotsPlayed_k__BackingField;
			if ((this._B_5__3 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,5,in_x2), pWVar14 == null)) break;
			this._ammo_5__18 = pWVar14._Rounds_k__BackingField + 1;
			fVar42 = UnityEngine_Time.get_time();
			this._t0_5__19 = fVar42;
			if (this._B_5__3 == null) break;
			pWVar22 = this._B_5__3.right;
			pMVar23 = extraout_x1_00;
			if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar23 = extraout_x1_01;
			}
			Wardraft_Dev_ItemNetworkSelfTest.SetTrigger(pWVar22,1.0,pMVar23);
			goto code_r0x02a0e244;
		case 0x24:
			this.__1__state = -1;
		code_r0x02a0e244:
			if (this._tecB_5__13 == null) break;
			if (this._tecB_5__13._HasRoundChambered_k__BackingField == false) {
				if ((this._B_5__3 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._B_5__3,5,in_x2), pWVar14 == null)) break;
				if (0 < pWVar14._Rounds_k__BackingField) goto code_r0x02a0e274;
			}
			else {
		code_r0x02a0e274:
				fVar42 = UnityEngine_Time.get_time();
				if (fVar42 - this._t0_5__19 < 5.0) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar7 = 0x24;
					goto code_r0x02a1109c;
				}
			}
			fVar42 = UnityEngine_Time.get_time();
			this._dump_5__20 = fVar42 - this._t0_5__19;
			if (this._B_5__3 != null) {
				pWVar22 = this._B_5__3.right;
				pMVar23 = extraout_x1_02;
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar23 = extraout_x1_03;
				}
				Wardraft_Dev_ItemNetworkSelfTest.SetTrigger(pWVar22,0.0,pMVar23);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,0.6);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 0x25;
				goto code_r0x02a1109c;
			}
			break;
		case 0x25:
			this.__1__state = -1;
			if (((this._B_5__3 != null) && (pWVar32 = this._B_5__3.core, pWVar32 != null)) && (this._A_5__2 != null)) {
				iVar7 = pWVar32._MessagesSent_k__BackingField;
				iVar5 = this._msgs_5__16;
				pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,in_x2);
				if ((pWVar15 != null) && (pWVar15._Gun_k__BackingField != null)) {
					fVar42 = (float)this._ammo_5__18;
					fVar43 = (float)(pWVar15._Gun_k__BackingField._RemoteShotsPlayed_k__BackingField - this._shotsBefore_5__17);
					SStack_120._dictionary._0_4_ = fVar42;
					pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
					fStack_f4 = this._dump_5__20;
					pIVar18 = func_0x02600b74(float_TypeInfo,&fStack_f4);
					fStack_f8 = fVar43;
					pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_f8);
					pSVar19 = System_String.Format("full-auto: {0} rounds in {1:F2}s, A replayed {2}",pIVar11,pIVar18,pIVar10);
					if (__this_07 != null) {
						iVar7 = iVar7 - iVar5;
						Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,fVar43 == fVar42,pSVar19,pIVar10);
						iVar5 = this._ammo_5__18;
						fVar42 = this._dump_5__20;
						fVar42 = fVar42 / 0.03;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar6 = -0x80000000;
						if ((float)(int)fVar42 != INFINITY) {
							iVar6 = (int)fVar42;
						}
						if (iVar6 <= iVar5) {
							iVar5 = iVar6;
						}
						iStack_fc = iVar7;
						pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_fc);
						iStack_100 = this._ammo_5__18;
						pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_100);
						fStack_104 = this._dump_5__20;
						if (this._dump_5__20 <= 0.01) {
							fStack_104 = 0.01;
						}
						fStack_104 = (float)iVar7 / fStack_104;
						pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_104);
						pSVar19 = System_String.Format("batched: {0} messages for {1} rounds (~{2:F0}/s; 30 ms window)",pIVar11,pIVar18,pIVar10);
						Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,iVar7 <= iVar5 + 3,pSVar19,pIVar10);
						if ((this._A_5__2 != null) && (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,5,pSVar19), pWVar14 != null)) {
							if (pWVar14._Rounds_k__BackingField == 0) {
								if ((this._tecA_5__14 == null) || (this._tecB_5__13 == null)) break;
								bVar3 = (this._tecA_5__14._HasRoundChambered_k__BackingField == false) != (this._tecB_5__13._HasRoundChambered_k__BackingField != false);
							}
							else {
								bVar3 = false;
							}
							Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"A's copy: empty mag, same chamber",pIVar10);
							if (this._B_5__3 != null) {
								__this_09 = this._fore_5__15;
								pWVar22 = this._B_5__3.left;
								if (__this_09 != null) {
									Wardraft_Weapons_GunForegrip.EndInteract(__this_09,pWVar22,UnityEngine_Vector3.zeroVector,UnityEngine_Vector3.zeroVector);
									if (__this_07.report != null) {
										pMVar23 = 0x0;
										System_Text_StringBuilder.AppendLine(__this_07.report,"5. Throw → same resting place, then idle = 0 messages");
										if ((((this._A_5__2 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,1,pMVar23), pWVar15 != null)) && (this._A_5__2 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
											UVar44.z = 1.0;
											UVar44.x = 1.5;
											UVar44.y = 2.5;
											UVar46.z = 5.0;
											UVar46.x = 3.0;
											UVar46.y = 1.0;
											Wardraft_Interaction_Grabbable.EndInteract(pWVar15._Grabbable_k__BackingField,this._A_5__2.right,UVar44, UVar46);
											pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar11,0.25);
											this.__2__current = pIVar11;
											func_0x026009b8(&this.__2__current,pIVar11);
											iVar7 = 0x26;
											goto code_r0x02a1109c;
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x26:
			this.__1__state = -1;
			if (__this_07 == null) break;
			pMVar23 = 0x1;
			fVar42 = Wardraft_Dev_ItemNetworkSelfTest.PoseError(__this_00,this._A_5__2,this._B_5__3,1,&fStack_ac,in_x5);
			SStack_120._dictionary._0_4_ = fVar42 * 100.0;
			pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_120);
			pSVar19 = System_String.Format("mid-flight: B's copy is close behind (interpolation delay, {0:F0} cm)",pIVar11);
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,fVar42 < 1.2,pSVar19,pMVar23);
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,3.5);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar7 = 0x27;
			goto code_r0x02a10940;
		case 0x27:
			this.__1__state = -1;
			if (__this_07 != null) {
				Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._A_5__2,this._B_5__3,1,"thrown Glock rests in the same spot",0.01,1.0,in_x5);
				iVar7 = Wardraft_Dev_ItemNetworkSelfTest.TotalMessages(__this_07,method_03);
				this._idleStart_5__21 = iVar7;
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,1.5);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar7 = 0x28;
				goto code_r0x02a10940;
			}
			break;
		case 0x28:
			this.__1__state = -1;
			if (__this_07 != null) {
				iVar5 = Wardraft_Dev_ItemNetworkSelfTest.TotalMessages(__this_07,pWVar9);
				iVar7 = this._idleStart_5__21;
				iVar6 = Wardraft_Dev_ItemNetworkSelfTest.TotalMessages(__this_07,method_00);
				SStack_120._dictionary._0_4_ = (float)(iVar6 - this._idleStart_5__21);
				pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
				pSVar19 = System_String.Format("idle (B still holding a gun): {0} messages in 1.5 s",pIVar11);
				Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,iVar5 == iVar7,pSVar19,in_x3);
				if (__this_07.report != null) {
					System_Text_StringBuilder.AppendLine(__this_07.report,"6. Late join (C)");
					if ((this._C_5__4 != null) && (__this_07.server != null)) {
						Wardraft_Dev_FakeItemServer.Join(__this_07.server,this._C_5__4.client);
						pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar11,0.8);
						this.__2__current = pIVar11;
						func_0x026009b8(&this.__2__current,pIVar11);
						iVar7 = 0x29;
						goto code_r0x02a1109c;
					}
				}
			}
			break;
		case 0x29:
			this.__1__state = -1;
			lVar28 = func_0x02600adc(int___TypeInfo,2);
			if (lVar28 == 0) break;
			iVar7 = (int)*(ulong *)(lVar28 + 0x18);
			if ((iVar7 == 0) || (*(undefined4 *)(lVar28 + 0x20) = 1, iVar7 == 1)) {
		code_r0x02a11100:
				ThrowIndexOutOfRangeException();
			}
			*(undefined4 *)(lVar28 + 0x24) = 3;
			if (0 < iVar7) {
				uVar37 = 0;
				uVar27 = *(ulong *)(lVar28 + 0x18) & 0xffffffff;
				do {
					if (uVar27 <= uVar37) goto code_r0x02a11100;
					if (__this_07 == null) goto code_r0x02a110d8;
					in_x2 = this._C_5__4;
					Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._A_5__2,in_x2,*(int *)(lVar28 + 0x20 + uVar37 * 4), "late joiner sees the loose item",0.01,1.0,in_x5);
					uVar27 = (ulong)*(uint *)(lVar28 + 0x18);
					uVar37 = uVar37 + 1;
				} while ((long)uVar37 < (long)(int)*(uint *)(lVar28 + 0x18));
			}
			if (((this._C_5__4 == null) || (pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._C_5__4,1,in_x2), pWVar13 == null)) || ((pWVar13.magazineWell == 0x0 || (this._C_5__4 == null)))) break;
			pWVar34 = pWVar13.magazineWell._Current_k__BackingField;
			pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,4,in_x2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pMVar23 = 0x0;
			bVar3 = UnityEngine_Object.op_Equality(pWVar34,pWVar14);
			if (bVar3) {
				if (((this._C_5__4 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,4,pMVar23), pWVar14 == null)) || (this._A_5__2 == null)) break;
				iVar7 = pWVar14._Rounds_k__BackingField;
				pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._A_5__2,4,pMVar23);
				if (pWVar14 == null) break;
				if (iVar7 != pWVar14._Rounds_k__BackingField) goto code_r0x02a0fdb4;
				if (((this._C_5__4 == null) || (pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._C_5__4,1,pMVar23), pWVar13 == null)) || (this._gunA_5__9 == null)) break;
				bVar3 = (pWVar13._HasRoundChambered_k__BackingField == false) != (this._gunA_5__9._HasRoundChambered_k__BackingField != false);
			}
			else {
		code_r0x02a0fdb4:
				bVar3 = false;
			}
			if ((this._C_5__4 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,4,pMVar23), pWVar14 == null)) break;
			SStack_120._dictionary._0_4_ = (float)pWVar14._Rounds_k__BackingField;
			pIVar11 = func_0x02600b74(int_TypeInfo,&SStack_120);
			if ((this._C_5__4 == null) || (pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._C_5__4,1,pMVar23), pWVar13 == null)) break;
			fStack_f4 = (float)CONCAT31(fStack_f4._1_3_,pWVar13._HasRoundChambered_k__BackingField);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_f4);
			pMVar23 = 0x0;
			pSVar19 = System_String.Format("late joiner: Glock has mag 2 with {0} rounds, chambered={1}",pIVar11,pIVar18);
			if (__this_07 == null) break;
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,pSVar19,pMVar23);
			if (((this._C_5__4 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._C_5__4,2,pSVar19), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
			if (pWVar15._Grabbable_k__BackingField._HeldElsewhere_k__BackingField == false) {
				bVar3 = false;
			}
			else {
				if (((this._C_5__4 == null) || (pWVar13 = Wardraft_Dev_ItemNetworkSelfTest_World.Gun(this._C_5__4,2,pSVar19), pWVar13 == null)) || ((pWVar13.magazineWell == 0x0 || (this._C_5__4 == null)))) break;
				pWVar34 = pWVar13.magazineWell._Current_k__BackingField;
				pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,5,pSVar19);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar34,pWVar14);
			}
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"late joiner: TEC-9 in B's hand with its mag",pMVar23);
			pWVar9 = this._C_5__4;
			pMVar23 = 0x2;
			Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._B_5__3,pWVar9,2,"late joiner: TEC-9 in B's hand",0.01,1.0,in_x5);
			if ((this._C_5__4 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,5,pWVar9), pWVar14 == null)) break;
			if (pWVar14._Rounds_k__BackingField == 0) {
				if ((this._C_5__4 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,3,pWVar9), pWVar14 == null)) break;
				if (pWVar14._Rounds_k__BackingField != 0) goto code_r0x02a109c4;
				if (((this._C_5__4 == null) || (pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,6,pWVar9), pWVar14 == null)) || (this._C_5__4 == null)) break;
				iVar7 = pWVar14._Rounds_k__BackingField;
				pWVar14 = Wardraft_Dev_ItemNetworkSelfTest_World.Mag(this._C_5__4,6,pWVar9);
				if (pWVar14 == null) break;
				bVar3 = iVar7 == pWVar14.capacity;
			}
			else {
		code_r0x02a109c4:
				bVar3 = false;
			}
			Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"late joiner: round counts",pMVar23);
			if (__this_07.report != null) {
				System_Text_StringBuilder.AppendLine(__this_07.report,"7. B disconnects while holding the TEC-9 in the air");
				if (((this._B_5__3 != null) && (pWVar22 = this._B_5__3.right, pWVar22 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar22), pUVar17 != null)) {
					UVar44 = UnityEngine_Transform.get_position(pUVar17);
					pUVar29 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar45.x = UVar44.x + (pUVar29.upVector).x * 0.6;
					UVar45.y = UVar44.y + (pUVar29.upVector).y * 0.6;
					UVar45.z = UVar44.z + (pUVar29.upVector).z * 0.6;
					UnityEngine_Transform.set_position(pUVar17,UVar45);
					pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar11,0.2);
					this.__2__current = pIVar11;
					func_0x026009b8(&this.__2__current,pIVar11);
					iVar7 = 0x2a;
					goto code_r0x02a1109c;
				}
			}
			break;
		case 0x2a:
			pWVar9 = this._A_5__2;
			this.__1__state = -1;
			if (((pWVar9 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(pWVar9,2,in_x2), pWVar15 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar15), pUVar17 != null)) {
				UVar44 = UnityEngine_Transform.get_position(pUVar17);
				this._heldY_5__22 = UVar44.y - (pWVar9.origin).y;
				if (((__this_07 != null) && (this._B_5__3 != null)) && (__this_07.server != null)) {
					Wardraft_Dev_FakeItemServer.Leave(__this_07.server,this._B_5__3.client);
					pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar11,3.0);
					this.__2__current = pIVar11;
					func_0x026009b8(&this.__2__current,pIVar11);
					iVar7 = 0x2b;
					goto code_r0x02a1109c;
				}
			}
			break;
		case 0x2b:
			this.__1__state = -1;
			if (((this._A_5__2 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,in_x2), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
			if (pWVar15._Grabbable_k__BackingField._HeldElsewhere_k__BackingField == false) {
				pWVar9 = this._A_5__2;
				if (pWVar9 == null) break;
				pWVar32 = pWVar9.core;
				pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(pWVar9,2,in_x2);
				if (pWVar32 == null) break;
				pMVar23 = 0x0;
				bVar3 = Wardraft_Network_Items_ItemNetwork.IsMine(pWVar32,pWVar15);
				if (!bVar3) goto code_r0x02a0fc28;
				if (((this._A_5__2 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,pMVar23), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
				bVar3 = pWVar15._Grabbable_k__BackingField._SimulatePhysics_k__BackingField != false;
			}
			else {
		code_r0x02a0fc28:
				bVar3 = false;
			}
			if (__this_07 != null) {
				pSVar19 = "master (A) took over the dropped TEC-9";
				Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"master (A) took over the dropped TEC-9",in_x3);
				pWVar9 = this._A_5__2;
				if (((pWVar9 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(pWVar9,2,pSVar19), pWVar15 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar15), pUVar17 != null)) {
					UVar44 = UnityEngine_Transform.get_position(pUVar17);
					uVar40 = CONCAT44(uVar41,UVar44.z);
					uVar38 = CONCAT44(uVar39,UVar44.y);
					fVar43 = (pWVar9.origin).y;
					fVar42 = this._heldY_5__22;
					SStack_120._dictionary._0_4_ = fVar42;
					pIVar11 = func_0x02600b74(UVar44.x,uVar38,uVar40,float_TypeInfo,&SStack_120);
					uVar41 = (undefined4)((ulong)uVar40 >> 0x20);
					uVar39 = (undefined4)((ulong)uVar38 >> 0x20);
					pWVar9 = this._A_5__2;
					if (((pWVar9 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(pWVar9,2,pSVar19), pWVar15 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar15), pUVar17 != null)) {
						UVar45 = UnityEngine_Transform.get_position(pUVar17);
						fStack_f4 = UVar45.y - (pWVar9.origin).y;
						pIVar18 =  func_0x02600b74(fStack_f4,CONCAT44(uVar39,UVar45.y),CONCAT44(uVar41,UVar45.z), float_TypeInfo,&fStack_f4);
						pMVar23 = 0x0;
						pSVar19 = System_String.Format("it fell from where B held it ({0:F2} m → {1:F2} m)",pIVar11,pIVar18);
						Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,UVar44.y - fVar43 < fVar42 + -0.3,pSVar19,pMVar23);
						pWVar9 = this._C_5__4;
						pMVar23 = 0x2;
						pSVar19 = "C sees it land where A has it";
						Wardraft_Dev_ItemNetworkSelfTest.CheckSamePose(__this_07,this._A_5__2,pWVar9,2,"C sees it land where A has it",0.01,1.0,in_x5);
						if (((this._C_5__4 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._C_5__4,2,pWVar9), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
							Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07, pWVar15._Grabbable_k__BackingField._HeldElsewhere_k__BackingField == false, "nobody holds it any more (grabbable by everyone)",pMVar23);
							pWVar9 = this._C_5__4;
							if (pWVar9 != null) {
								pSVar20 = Wardraft_Dev_ItemNetworkSelfTest.Grab(__this_04,pWVar9,pWVar9.right,2,pSVar19);
								this.__2__current = pSVar20;
								func_0x026009b8(&this.__2__current,pSVar20);
								iVar7 = 0x2c;
								goto code_r0x02a1109c;
							}
						}
					}
				}
			}
			break;
		case 0x2c:
			this.__1__state = -1;
			pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar11,0.3);
			this.__2__current = pIVar11;
			func_0x026009b8(&this.__2__current,pIVar11);
			iVar7 = 0x2d;
		code_r0x02a0ea50:
			this.__1__state = iVar7;
			return true;
		case 0x2d:
			this.__1__state = -1;
			if (((this._C_5__4 != null) && (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._C_5__4,2,in_x2), pWVar15 != null)) && (pWVar15._Grabbable_k__BackingField != null)) {
				bVar3 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar15._Grabbable_k__BackingField);
				if (bVar3) {
					if (((this._A_5__2 == null) || (pWVar15 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(this._A_5__2,2,in_x2), pWVar15 == null)) || (pWVar15._Grabbable_k__BackingField == null)) break;
					bVar3 = pWVar15._Grabbable_k__BackingField._HeldElsewhere_k__BackingField != false;
				}
				else {
					bVar3 = false;
				}
				if (__this_07 != null) {
					Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"C picked it up, A sees it in C's hand",in_x3);
					if (__this_07.report != null) {
						System_Text_StringBuilder.AppendLine(__this_07.report,"8. Leaving the room → everything local again");
						if ((this._C_5__4 != null) && (__this_07.server != null)) {
							Wardraft_Dev_FakeItemServer.Leave(__this_07.server,this._C_5__4.client);
							if ((this._A_5__2 != null) && (__this_07.server != null)) {
								Wardraft_Dev_FakeItemServer.Leave(__this_07.server,this._A_5__2.client);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar7 = 0x2e;
								goto code_r0x02a1109c;
							}
						}
					}
				}
			}
			break;
		case 0x2e:
			this.__1__state = -1;
			if ((__this_07 != null) && (__this_07.worlds != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, __this_07.worlds,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_GetEnumerator__);
				SStack_d0._list =  CONCAT44(SStack_120._dictionary._4_4_,SStack_120._dictionary._0_4_);
				bVar3 = true;
				SStack_d0._index = SStack_120._index;
				SStack_d0._version = SStack_120._version;
				SStack_d0._current = SStack_120._currentValue;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_MoveNext__), bVar4) {
					__this_03 = System_Collections_Generic_Dictionary<int,_object>.get_Values( (((long)SStack_d0._current + 0x48)). m_CachedPtr,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Values__);
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_120,__this_03,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedGrabbable>_GetEnumerator__);
					SStack_f0._dictionary =  CONCAT44(SStack_120._dictionary._4_4_,SStack_120._dictionary._0_4_);
					SStack_f0._index = SStack_120._index;
					SStack_f0._version = SStack_120._version;
					SStack_f0._currentValue = SStack_120._currentValue;
					while (bVar4 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_MoveNext__), bVar4) {
						if (SStack_f0._currentValue == null)
						{
							ThrowNullReferenceException();
						}
						lVar28 = (((long)SStack_f0._currentValue + 0x18)).m_CachedPtr;
						if ((*(char *)(lVar28 + 0x6a) == '\0') || (*(char *)(lVar28 + 0x69) != '\0')) {
							bVar24 = 0;
						}
						else {
							pUVar16 =  UnityEngine_Component.GetComponent<object>(SStack_f0._currentValue,  Method_UnityEngine_Component_GetComponent<Gun>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Equality(pUVar16,null);
							if (bVar4) {
								bVar24 = 1;
							}
							else {
								bVar24 = *(byte *)((long)&pUVar16[5].monitor + 4);
							}
						}
						bVar3 = (bool)(bVar3 & bVar24);
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_Dispose__);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_Dispose__);
				Wardraft_Dev_ItemNetworkSelfTest.Check(__this_07,bVar3,"offline: every item simulates locally, nothing blocked",in_x3);
				pMVar23 = extraout_x1_09;
		code_r0x02a0ff00:
				Wardraft_Dev_ItemNetworkSelfTest.Finish(__this_07,pMVar23);
				return false;
			}
		}
		code_r0x02a110d8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ItemNetworkSelfTest_<Test>d__43_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ItemNetworkSelfTest : MonoBehaviour // TypeDefIndex: 1167
{
	// Fields
	public GameObject glockPrefab; // 0x20
	public GameObject glockMagPrefab; // 0x28
	public GameObject tec9Prefab; // 0x30
	public GameObject tec9MagPrefab; // 0x38
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static readonly PropertyInfo TriggerProperty; // 0x10
	private static readonly FieldInfo HandNodeField; // 0x18
	private const int GlockId = 1;
	private const int Tec9Id = 2;
	private const int GlockMag1 = 3;
	private const int GlockMag2 = 4;
	private const int Tec9Mag1 = 5;
	private const int Tec9Mag2 = 6;
	private readonly List<ItemNetworkSelfTest.World> worlds; // 0x40
	[TupleElementNames(new[] { "viewer", "actor", "left" })]
	private readonly Dictionary<ValueTuple<ItemNetworkSelfTest.World, int, bool>, Transform> proxies; // 0x48
	private FakeItemServer server; // 0x50
	private StringBuilder report; // 0x58
	private int failures; // 0x60

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemNetworkSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ItemNetworkSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemNetworkSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemNetworkSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_ItemNetworkSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ItemNetworkSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemNetworkSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ItemNetworkSelfTest._Running_k__BackingField = value;
		return;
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

		if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ItemNetworkSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_ItemNetworkSelfTest.Test(this,method);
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

	private void ResolvePrefabs()
	{
		return;
	}

	private ItemNetworkSelfTest.World MakeWorld(string name, int actor, Vector3 origin)
	{
		uint uVar1;
		Il2CppObject *__this_00;
		System_String_o *pSVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Object_o *__this_01;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar6;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		System_Func_T1__T2__TResult__o *__this_03;
		System_Collections_Generic_List_ItemNetworkSelfTest_World__o *__this_04;
		MethodInfo *pMVar7;
		Wardraft_Dev_ItemNetworkSelfTest_World_array *pWVar8;
		void **ppvVar9;
		long lVar10;
		void *pvVar11;
		undefined8 *puVar12;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *pWVar13;
		Wardraft_Network_Items_IItemTransport_o *transport;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		undefined1 auVar14 [16];

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass28_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			auVar14 = func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_World_TypeInfo);
			pWVar13 = auVar14._0_8_;
			Wardraft_Dev_ItemNetworkSelfTest_World.ctor(pWVar13,auVar14._8_8_);
			if (pWVar13 != null) {
				pWVar13.name = name;
				func_0x026009b8(&pWVar13.name,name);
				(pWVar13.origin).x = origin.x;
				(pWVar13.origin).y = origin.y;
				(pWVar13.origin).z = origin.z;
				ppvVar9 = &__this_00[1].monitor;
				*ppvVar9 = pWVar13;
				func_0x026009b8(ppvVar9,pWVar13);
				pvVar11 = *ppvVar9;
				pSVar2 = System_String.Concat("__NetTest_",name);
				pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar3,pSVar2);
				if ((pUVar3 != null) && (pUVar4 = UnityEngine_GameObject.get_transform(pUVar3), pvVar11 != (void *)0x0)) {
					puVar12 = (undefined8 *)((long)pvVar11 + 0x38);
					*puVar12 = pUVar4;
					func_0x026009b8(puVar12,pUVar4);
					if ((*ppvVar9 != (void *)0x0) && (pUVar4 = *(UnityEngine_Transform_o **)((long)*ppvVar9 + 0x38), pUVar4 != null)) {
						UnityEngine_Transform.set_position(pUVar4,origin);
						__this_01 =  UnityEngine_GameObject.CreatePrimitive(3);
						if (__this_01 != null) {
							UnityEngine_Object.set_name(__this_01,"Floor");
							pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
							if ((*ppvVar9 != (void *)0x0) && (pUVar4 != null)) {
								UnityEngine_Transform.SetParent(pUVar4,*(UnityEngine_Transform_o **)((long)*ppvVar9 + 0x38),false);
								pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
								if (pUVar4 != null) {
									UnityEngine_Transform.set_localPosition(pUVar4,(UnityEngine_Vector3_o)ZEXT812(0xbf00000000000000));
									pUVar4 = UnityEngine_GameObject.get_transform(__this_01);
									if (pUVar4 != null) {
										value.z = 20.0;
										value.x = 20.0;
										value.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar4,value);
										pvVar11 = *ppvVar9;
										pUVar3 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar3,"Head");
										if ((pUVar3 != null) && (pUVar4 = UnityEngine_GameObject.get_transform(pUVar3), pvVar11 != (void *)0x0)) {
											puVar12 = (undefined8 *)((long)pvVar11 + 0x40);
											*puVar12 = pUVar4;
											func_0x026009b8(puVar12,pUVar4);
											pvVar11 = *ppvVar9;
											if ((pvVar11 != (void *)0x0) && (*(UnityEngine_Transform_o **)((long)pvVar11 + 0x40) != null)) {
												pMVar7 = 0x0;
												UnityEngine_Transform.SetParent(*(UnityEngine_Transform_o **)((long)pvVar11 + 0x40), *(UnityEngine_Transform_o **)((long)pvVar11 + 0x38),false);
												if ((*ppvVar9 != (void *)0x0) && (pUVar4 = *(UnityEngine_Transform_o **)((long)*ppvVar9 + 0x40), pUVar4 != null)) {
													value_00.z = -0.4;
													value_00.x = 0.2;
													value_00.y = 1.6;
													UnityEngine_Transform.set_localPosition(pUVar4,value_00);
													pWVar13 = *ppvVar9;
													if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar5 = Wardraft_Dev_ItemNetworkSelfTest.FakeHand(pWVar13,"RightHand",5, (UnityEngine_Vector3_o)ZEXT812(0x3f99999a3e99999a), pMVar7);
													if (pWVar13 != null) {
														pWVar13.right = pWVar5;
														func_0x026009b8(&pWVar13.right,pWVar5);
														pWVar13 = *ppvVar9;
														pWVar5 = Wardraft_Dev_ItemNetworkSelfTest.FakeHand(pWVar13,"LeftHand",4, (UnityEngine_Vector3_o)ZEXT812(0x3f99999abe99999a), pMVar7);
														if (pWVar13 != null) {
															pWVar13.left = pWVar5;
															func_0x026009b8(&pWVar13.left,pWVar5);
															if (this.server != null) {
																pvVar11 = *ppvVar9;
																pWVar6 = Wardraft_Dev_FakeItemServer.AddClient(this.server,actor);
																if (pvVar11 != (void *)0x0) {
																	puVar12 = (undefined8 *)((long)pvVar11 + 0x18);
																	*puVar12 = pWVar6;
																	func_0x026009b8(puVar12,pWVar6);
																	pvVar11 = *ppvVar9;
																	if (pvVar11 != (void *)0x0) {
																		transport = *(Wardraft_Network_Items_IItemTransport_o **) ((long)pvVar11 + 0x18);
																		pSVar2 = System_String.Concat("Net-",name);
																		__this_02 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
																		Wardraft_Network_Items_ItemNetwork.ctor(__this_02,transport,pSVar2);
																		if (__this_02 != null) {
																			(__this_02._WorldOrigin_k__BackingField).x = origin.x;
																			(__this_02._WorldOrigin_k__BackingField).y = origin.y;
																			(__this_02._WorldOrigin_k__BackingField).z = origin.z;
																			*(undefined8 *)((long)pvVar11 + 0x20) = __this_02;
																			func_0x026009b8((undefined8 *)((long)pvVar11 + 0x20),__this_02);
																			pvVar11 = *ppvVar9;
																			if ((pvVar11 != (void *)0x0) && (*(long *)((long)pvVar11 + 0x18) != 0)) {
																				*(undefined8 *)(*(long *)((long)pvVar11 + 0x18) + 0x20) = *(undefined8 *)((long)pvVar11 + 0x20);
																				func_0x026009b8();
																				if (*ppvVar9 != (void *)0x0) {
																					lVar10 = *(long *)((long)*ppvVar9 + 0x18);
																					__this_03 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
																					pMVar7 = 0x0;
																					System_Func<int,_bool,_object>.ctor(__this_03,__this_00, (longlong)

																										Method_Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass28_0_<MakeWorld>b__0__,null);
																					if (lVar10 != 0) {
																						puVar12 = (undefined8 *)(lVar10 + 0x30);
																						*puVar12 = __this_03;
																						func_0x026009b8(puVar12,__this_03);
																						Wardraft_Dev_ItemNetworkSelfTest.Spawn(*ppvVar9,this.glockPrefab,1, (UnityEngine_Vector3_o) (ZEXT412(0x3d4ccccd) << 0x20),pMVar7);
																						Wardraft_Dev_ItemNetworkSelfTest.Spawn(*ppvVar9,this.tec9Prefab,2, (UnityEngine_Vector3_o) ZEXT812(0x3d4ccccd3f19999a),pMVar7);
																						Wardraft_Dev_ItemNetworkSelfTest.Spawn(*ppvVar9,this.glockMagPrefab,3, (UnityEngine_Vector3_o) ZEXT812(0x3d4ccccdbecccccd),pMVar7);
																						Wardraft_Dev_ItemNetworkSelfTest.Spawn(*ppvVar9,this.glockMagPrefab,4, (UnityEngine_Vector3_o) ZEXT812(0x3d4ccccdbf19999a),pMVar7);
																						Wardraft_Dev_ItemNetworkSelfTest.Spawn(*ppvVar9,this.tec9MagPrefab,5, (UnityEngine_Vector3_o) ZEXT812(0x3d4ccccd3f99999a),pMVar7);
																						Wardraft_Dev_ItemNetworkSelfTest.Spawn(*ppvVar9,this.tec9MagPrefab,6, (UnityEngine_Vector3_o) ZEXT812(0x3d4ccccd3fb33333),pMVar7);
																						pMVar7 = Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_Add__;
																						__this_04 = this.worlds;
																						if (__this_04 != null) {
																							pWVar13 = *ppvVar9;
																							pWVar8 = __this_04._items;
																							__this_04._version = __this_04._version + 1;
																							if (pWVar8 != null) {
																								uVar1 = __this_04._size;
																								if (uVar1 < (uint)pWVar8.Length) {
																									__this_04._size = uVar1 + 1;
																									pWVar8[(int)uVar1] = pWVar13;
																									func_0x026009b8(pWVar8.m_Items + (int)uVar1);
																								}
																								else {
																									System_Collections_Generic_List<object>.AddWithResize( __this_04,pWVar13, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
																								}
																								return *ppvVar9;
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
		ThrowNullReferenceException();
	}

	private static HandGrabber FakeHand(ItemNetworkSelfTest.World w, string name, XRNode node, Vector3 local)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar1;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		Il2CppObject *value;
		System_Reflection_FieldInfo_o *__this_01;
		int iStack_44;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if (((this != null) && (pUVar1 = UnityEngine_GameObject.get_transform(this), w != null)) && (pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,w.root,false);
			pUVar1 = UnityEngine_GameObject.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,local);
				__this_00 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ItemNetworkSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_ItemNetworkSelfTest.HandNodeField;
				iStack_44 = node;
				value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&iStack_44);
				if ((__this_01 != null) && (System_Reflection_FieldInfo.SetValue(__this_01,__this_00,value), __this_00 != null)) {
					UnityEngine_Behaviour.set_enabled(__this_00,false);
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Spawn(ItemNetworkSelfTest.World w, GameObject prefab, int id, Vector3 local)
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Object_o *this;
		System_String_o *pSVar1;
		Il2CppObject *arg2;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_String_o *arg0;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o position;
		int iStack_84;

		if (w != null) {
			fVar3 = (w.origin).x;
			fVar2 = (w.origin).y;
			fVar4 = (w.origin).z;
			rotation = UnityEngine_Quaternion.identityQuaternion;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			position.y = local.y + fVar2;
			position.x = local.x + fVar3;
			position.z = local.z + fVar4;
			this =  UnityEngine_Object.Instantiate<object>(prefab,position,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if (prefab != null) {
				arg0 = w.name;
				pSVar1 = UnityEngine_Object.get_name(prefab);
				iStack_84 = id;
				arg2 = func_0x02600b74(int_TypeInfo,&iStack_84);
				pSVar1 = System_String.Format("{0}_{1}_{2}",arg0,pSVar1,arg2);
				if (this != null) {
					UnityEngine_Object.set_name(this,pSVar1);
					item =  UnityEngine_GameObject.GetComponent<object>(this,  Method_UnityEngine_GameObject_GetComponent<NetworkedGrabbable>__);
					if (item != null) {
						item.itemId = id;
						if (w.core != null) {
							Wardraft_Network_Items_ItemNetwork.Register(w.core,item);
							if (w.items != null)
							{
								System_Collections_Generic_Dictionary<int,_object>.set_Item(w.items,id, item,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_set_Item__);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Transform Proxy(ItemNetworkSelfTest.World viewer, int actor, bool left)
	{
		System_String_o **ppSVar1;
		System_ValueTuple_object__int__bool__o key;
		System_ValueTuple_object__int__bool__o key_00;
		bool bVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *arg0;
		System_String_o *name;
		UnityEngine_GameObject_o *__this_00;
		System_Predicate_object__o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		System_Collections_Generic_List_ItemNetworkSelfTest_World__o *__this_02;
		undefined4 uStack_64;
		System_ValueTuple_object__int__bool__o SStack_60;
		UnityEngine_Transform_o *pUStack_48;

		SStack_60.Item1 = 0x0;
		SStack_60.Item2 = 0;
		SStack_60.Item3 = false;
		SStack_60._13_3_ = 0;
		pUStack_48 = 0x0;
		pIVar3 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass31_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_02a0b910;
		*(int *)&pIVar3[1].klass = actor;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,viewer,actor,left,  Method_System_ValueTuple<ItemNetworkSelfTest_World,_int,_bool>__ctor__);
		if (this.proxies == null) goto LAB_02a0b910;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(this.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02a0b7c4;
		}
		else {
		LAB_02a0b7c4:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), viewer == null)) || (pUStack_48 == null)) goto LAB_02a0b910;
			UnityEngine_Transform.SetParent(pUStack_48,viewer.root,true);
			if (this.proxies == null) goto LAB_02a0b910;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(this.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = this.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<ItemNetworkSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass31_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_02a0b910:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_02a0b910;
			pUVar4 = 0x0;
			if (*(char *)((long)pIVar3[1].monitor + 0x28) != '\0') {
				pUVar4 = pUStack_48;
			}
		}
		return pUVar4;
	}

	private void UpdateProxies()
	{
		long lVar1;
		bool bVar2;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Il2CppObject *pIVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar5;
		System_Collections_Generic_List_ItemNetworkSelfTest_World__o *__this_02;
		Il2CppClass *pIVar6;
		UnityEngine_Component_o *__this_03;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		undefined1 auStack_100 [16];
		Il2CppClass *pIStack_f0;
		Il2CppObject *pIStack_e8;
		Il2CppClass *pIStack_e0;
		undefined8 uStack_d8;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Il2CppClass *pIStack_c0;
		Il2CppObject *pIStack_b8;
		Il2CppClass *pIStack_b0;
		undefined8 uStack_a8;

		pIStack_b8 = 0x0;
		pIStack_c0 = 0x0;
		uStack_a8 = 0;
		pIStack_b0 = 0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		auStack_d0 = (undefined1  [8])0x0;
		if (this.proxies == null) {
			ThrowNullReferenceException(0,method);
		}
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.GetEnumerator(auStack_100, this.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_GetEnumerator__);
		uStack_c8 = auStack_100._8_8_;
		auStack_d0 = (undefined1  [8])auStack_100._0_8_;
		pIStack_b8 = pIStack_e8;
		pIStack_c0 = pIStack_f0;
		uStack_a8 = uStack_d8;
		pIStack_b0 = pIStack_e0;
		while( true ) {
			do {
				do {
					bVar2 = System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_MoveNext__);
					if (!bVar2) {
						System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_Dispose__);
						return;
					}
					__this_00 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass32_0_TypeInfo);
					System_Object.ctor(__this_00);
					pIStack_f0 = pIStack_b0;
					auStack_100._8_8_ = pIStack_b8;
					auStack_100._0_8_ = pIStack_c0;
					__this_00[2].klass = pIStack_b0;
					__this_00[1].monitor = pIStack_b8;
					__this_00[1].klass = pIStack_c0;
					func_0x026009b8(__this_00 + 1,0);
					__this_02 = this.worlds;
					__this_01 =  func_0x02600c80(System_Predicate<ItemNetworkSelfTest_World>_TypeInfo);
					System_Predicate<object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass32_0_<UpdateProxies>b__0__,null);
					pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_Find__);
				} while (pIVar3 == null);
				pIVar6 = __this_00[2].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pIVar6,null);
			} while (bVar2);
			lVar1 = 0x48;
			if (((ulong)__this_00[1].monitor & 0x100000000) != 0) {
				lVar1 = 0x50;
			}
			__this_03 = *(UnityEngine_Component_o **)((long)&pIVar3.klass + lVar1);
			pIVar6 = __this_00[2].klass;
			pUVar4 = UnityEngine_Component.get_transform(__this_03);
			UVar13 = UnityEngine_Transform.get_position(pUVar4);
			pIVar5 = __this_00[1].klass;
			if (pIVar5 == null) break;
			fVar9 = *(float *)((long)&pIVar3[2].monitor + 4);
			fVar8 = *(float *)&pIVar3[3].klass;
			fVar10 = *(float *)&pIVar3[2].monitor;
			fVar11 = (float)(pIVar5._1).byval_arg.bits;
			fVar12 = *(float *)&(pIVar5._1).byval_arg.field_0xc;
			fVar7 = *(float *)&(pIVar5._1).this_arg.data;
			pUVar4 = UnityEngine_Component.get_transform(__this_03);
			rotation = UnityEngine_Transform.get_rotation(pUVar4);
			position.x = (UVar13.x - fVar10) + fVar11;
			position.y = (UVar13.y - fVar9) + fVar12;
			position.z = (UVar13.z - fVar8) + fVar7;
			UnityEngine_Transform.SetPositionAndRotation(pIVar6,position,rotation);
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		long lVar1;
		bool bVar2;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Il2CppObject *pIVar3;
		UnityEngine_Transform_o *pUVar4;
		Il2CppClass *pIVar5;
		System_Collections_Generic_List_ItemNetworkSelfTest_World__o *__this_02;
		Il2CppClass *pIVar6;
		UnityEngine_Component_o *__this_03;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		undefined1 auStack_100 [16];
		Il2CppClass *pIStack_f0;
		Il2CppObject *pIStack_e8;
		Il2CppClass *pIStack_e0;
		undefined8 uStack_d8;
		undefined1 auStack_d0 [8];
		undefined8 uStack_c8;
		Il2CppClass *pIStack_c0;
		Il2CppObject *pIStack_b8;
		Il2CppClass *pIStack_b0;
		undefined8 uStack_a8;

		if (this.server == null) {
			return;
		}
		Wardraft_Dev_FakeItemServer.Pump(this.server);
		pIStack_b8 = 0x0;
		pIStack_c0 = 0x0;
		uStack_a8 = 0;
		pIStack_b0 = 0x0;
		uStack_c8._0_4_ = 0;
		uStack_c8._4_4_ = 0;
		auStack_d0 = (undefined1  [8])0x0;
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.GetEnumerator(auStack_100, this.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_GetEnumerator__);
		uStack_c8 = auStack_100._8_8_;
		auStack_d0 = (undefined1  [8])auStack_100._0_8_;
		pIStack_b8 = pIStack_e8;
		pIStack_c0 = pIStack_f0;
		uStack_a8 = uStack_d8;
		pIStack_b0 = pIStack_e0;
		while( true ) {
			do {
				do {
					bVar2 = System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_MoveNext__);
					if (!bVar2) {
						System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_Dispose__);
						return;
					}
					__this_00 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass32_0_TypeInfo);
					System_Object.ctor(__this_00);
					pIStack_f0 = pIStack_b0;
					auStack_100._8_8_ = pIStack_b8;
					auStack_100._0_8_ = pIStack_c0;
					__this_00[2].klass = pIStack_b0;
					__this_00[1].monitor = pIStack_b8;
					__this_00[1].klass = pIStack_c0;
					func_0x026009b8(__this_00 + 1,0);
					__this_02 = this.worlds;
					__this_01 =  func_0x02600c80(System_Predicate<ItemNetworkSelfTest_World>_TypeInfo);
					System_Predicate<object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_ItemNetworkSelfTest_<>c__DisplayClass32_0_<UpdateProxies>b__0__,null);
					pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_Find__);
				} while (pIVar3 == null);
				pIVar6 = __this_00[2].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pIVar6,null);
			} while (bVar2);
			lVar1 = 0x48;
			if (((ulong)__this_00[1].monitor & 0x100000000) != 0) {
				lVar1 = 0x50;
			}
			__this_03 = *(UnityEngine_Component_o **)((long)&pIVar3.klass + lVar1);
			pIVar6 = __this_00[2].klass;
			pUVar4 = UnityEngine_Component.get_transform(__this_03);
			UVar13 = UnityEngine_Transform.get_position(pUVar4);
			pIVar5 = __this_00[1].klass;
			if (pIVar5 == null) break;
			fVar9 = *(float *)((long)&pIVar3[2].monitor + 4);
			fVar8 = *(float *)&pIVar3[3].klass;
			fVar10 = *(float *)&pIVar3[2].monitor;
			fVar11 = (float)(pIVar5._1).byval_arg.bits;
			fVar12 = *(float *)&(pIVar5._1).byval_arg.field_0xc;
			fVar7 = *(float *)&(pIVar5._1).this_arg.data;
			pUVar4 = UnityEngine_Component.get_transform(__this_03);
			rotation = UnityEngine_Transform.get_rotation(pUVar4);
			position.x = (UVar13.x - fVar10) + fVar11;
			position.y = (UVar13.y - fVar9) + fVar12;
			position.z = (UVar13.z - fVar8) + fVar7;
			UnityEngine_Transform.SetPositionAndRotation(pIVar6,position,rotation);
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Il2CppClass *__this_00;
		float deltaTime;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.server != null) {
			if (this.worlds == null) {
				ThrowNullReferenceException(0,method);
			}
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_MoveNext__);
				if (!bVar1) break;
				__this_00 = SStack_38._current[2].klass;
				deltaTime = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_Dispose__);
		}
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

	private static void SetTrigger(HandGrabber hand, float v)
	{
		Il2CppObject *value;
		MethodInfo *extraout_x1;
		System_Reflection_PropertyInfo_o *this;
		float fStack_24;

		if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ItemNetworkSelfTest_TypeInfo,method);
		}
		this = Wardraft_Dev_ItemNetworkSelfTest.TriggerProperty;
		fStack_24 = v;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (this != null) {
			System_Reflection_PropertyInfo.SetValue(this,hand,value);
			return;
		}
		ThrowNullReferenceException();
	}

	private float PoseError(ItemNetworkSelfTest.World a, ItemNetworkSelfTest.World b, int id, out float angle)
	{
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *method_00;
		float fVar2;
		float fVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Quaternion_o UVar11;
		UnityEngine_Quaternion_o UVar12;

		if ((((a != null) && (method_00 = b, pWVar1 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(a,id,b), pWVar1 != null)) && (__this_00 = UnityEngine_Component.get_transform(pWVar1), b != null)) && ((pWVar1 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(b,id,method_00), pWVar1 != 0x0 && (__this_01 = UnityEngine_Component.get_transform(pWVar1), __this_00 != null)))) {
			UVar11 = UnityEngine_Transform.get_rotation(__this_00);
			if (__this_01 != null) {
				UVar12 = UnityEngine_Transform.get_rotation(__this_01);
				fVar2 = (float)NEON_fminnm(ABS(UVar11.w * UVar12.w + UVar11.z * UVar12.z + UVar11.x * UVar12.x + UVar11.y * UVar12.y),0x3f800000);
				fVar3 = 0.0;
				if (fVar2 <= 0.999999) {
					fVar2 = (float)func_0x05699b20();
					fVar3 = (fVar2 + fVar2) * 57.29578;
				}
				*angle = fVar3;
				UVar9 = UnityEngine_Transform.get_position(__this_00);
				fVar2 = (a.origin).x;
				uVar4 = (a.origin).y;
				uVar6 = (a.origin).z;
				UVar10 = UnityEngine_Transform.get_position(__this_01);
				fVar3 = (b.origin).x;
				uVar5 = (b.origin).y;
				uVar7 = (b.origin).z;
				fVar8 = (UVar9.x - fVar2) - (UVar10.x - fVar3);
				fVar2 = (UVar9.y - (float)uVar4) - (UVar10.y - (float)uVar5);
				fVar3 = (UVar9.z - (float)uVar6) - (UVar10.z - (float)uVar7);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return SQRT(fVar3 * fVar3 + fVar8 * fVar8 + fVar2 * fVar2);
			}
		}
		ThrowNullReferenceException();
	}

	private void CheckSamePose(ItemNetworkSelfTest.World a, ItemNetworkSelfTest.World b, int id, string what, float maxDist = 0.01, float maxAngle = 1)
	{
		float fVar1;
		Wardraft_Dev_ItemNetworkSelfTest_o *__this_00;
		System_Object_array *args;
		long lVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *__this_01;
		System_String_array *pSVar3;
		Il2CppObject *pIVar4;
		undefined8 uVar5;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *method_00;
		MethodInfo *method_01;
		System_String_o *pSVar6;
		float fVar7;
		float fStack_6c;
		float fStack_68;
		float fStack_64;

		__this_00 = this;
		fStack_64 = 0.0;
		method_00 = b;
		fVar7 = Wardraft_Dev_ItemNetworkSelfTest.PoseError(__this_00,a,b,id,&fStack_64,method);
		fVar1 = fStack_64;
		args = func_0x02600adc(object___TypeInfo,6);
		if (args == null) goto LAB_02a0c4c8;
		if ((what != null) && (lVar2 = func_0x02600b70(what,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02a0c4cc;
		if ((int)args.Length == 0) goto LAB_02a0c4c4;
		args[0] = what;
		func_0x026009b8(args.m_Items,what);
		if (b == null) goto LAB_02a0c4c8;
		pSVar6 = b.name;
		if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02a0c4cc;
		if ((uint)args.Length < 2) goto LAB_02a0c4c4;
		args[1] = pSVar6;
		func_0x026009b8(args.m_Items + 1,pSVar6);
		if (((a != null) && (__this_01 = Wardraft_Dev_ItemNetworkSelfTest_World.get_Item(a,id,method_00), __this_01 != null)) && (pSVar6 = UnityEngine_Object.get_name(__this_01), pSVar6 != null)) {
			method_01 = 0x0;
			pSVar3 = System_String.Split(pSVar6,0x5f,0);
			if (pSVar3 != null) {
				if (1 < (uint)pSVar3.Length) {
					pSVar6 = pSVar3[1];
					if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02a0c4cc:
						uVar5 = func_0x02600cac();
						FUN_02600b5c(uVar5,0);
					}
					if (2 < (uint)args.Length) {
						args[2] = pSVar6;
						func_0x026009b8(args.m_Items + 2,pSVar6);
						pSVar6 = a.name;
						if ((pSVar6 != null) && (lVar2 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02a0c4cc;
						if (3 < (uint)args.Length) {
							args[3] = pSVar6;
							func_0x026009b8(args.m_Items + 3,pSVar6);
							fStack_68 = fVar7 * 100.0;
							pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_68);
							if ((pIVar4 != null) && (lVar2 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02a0c4cc;
							if (4 < (uint)args.Length) {
								args[4] = pIVar4;
								func_0x026009b8(args.m_Items + 4,pIVar4);
								fStack_6c = fVar1;
								pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_6c);
								if ((pIVar4 != null) && (lVar2 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02a0c4cc;
								if (5 < (uint)args.Length) {
									args[5] = pIVar4;
									func_0x026009b8(args.m_Items + 5,pIVar4);
									pSVar6 = System_String.Format("{0}: {1} sees {2} where {3} has it ({4:F1} cm, {5:F1}°)",args);
									if (this != null) {
										Wardraft_Dev_ItemNetworkSelfTest.Check(this,fVar7 <= maxDist && fVar1 <= maxAngle,pSVar6,method_01);
										return;
									}
									goto LAB_02a0c4c8;
								}
							}
						}
					}
				}
		LAB_02a0c4c4:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02a0c4c8:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ItemNetworkSelfTest.<Grab>d__39))]
	private IEnumerator Grab(ItemNetworkSelfTest.World w, HandGrabber hand, int id)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<Grab>d__39_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		__this_00[2].klass = hand;
		func_0x026009b8(__this_00 + 2,hand);
		*(int *)&__this_00[1].field_0x10 = id;
		return __this_00;
	}

	[IteratorStateMachine(typeof(ItemNetworkSelfTest.<Rack>d__40))]
	private IEnumerator Rack(ItemNetworkSelfTest.World w, HandGrabber hand, Gun gun)
	{
		System_Collections_IEnumerator_o *__this_00;
		Wardraft_Dev_ItemNetworkSelfTest_World_o *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<Rack>d__40_TypeInfo,w);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Interaction_HandGrabber_o **)&__this_00[1].field_0x10 = hand;
		func_0x026009b8(&__this_00[1].field_0x10,hand);
		__this_00[1].monitor = gun;
		func_0x026009b8(&__this_00[1].monitor,gun);
		return __this_00;
	}

	[IteratorStateMachine(typeof(ItemNetworkSelfTest.<Insert>d__41))]
	private IEnumerator Insert(ItemNetworkSelfTest.World w, HandGrabber hand, int gunId, int magId)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<Insert>d__41_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_ItemNetworkSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		__this_00[2].klass = hand;
		func_0x026009b8(__this_00 + 2,hand);
		*(int *)&__this_00[2].monitor = magId;
		*(int *)((long)&__this_00[2].monitor + 4) = gunId;
		return __this_00;
	}

	private int TotalMessages()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		int iVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_GetEnumerator__);
			iVar2 = 0;
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_Dispose__);
					return iVar2;
				}
				if (SStack_38._current == null) break;
				iVar2 = *(int *)&((SStack_38._current[2].klass)._1).this_arg.data + iVar2;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	[IteratorStateMachine(typeof(ItemNetworkSelfTest.<Test>d__43))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ItemNetworkSelfTest_<Test>d__43_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		int length;
		bool bVar1;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_Collections_Generic_List_ItemNetworkSelfTest_World__o *pSVar4;
		System_Text_StringBuilder_o *pSVar5;
		UnityEngine_Object_o *pUVar6;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_b8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_a0._dictionary = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._currentValue = 0x0;
		pSVar5 = this.report;
		pSVar3 = "ALL PASSED";
		if (this.failures != 0) {
			SStack_b8._dictionary._0_4_ = this.failures;
			pIVar2 = func_0x02600b74(int_TypeInfo,&SStack_b8);
			pSVar3 = System_String.Format("{0} FAILED",pIVar2);
		}
		if (pSVar5 != null) {
			System_Text_StringBuilder.AppendLine(pSVar5,pSVar3);
			pSVar5 = this.report;
			if (pSVar5 != null) {
				pSVar3 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ItemNetworkSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ItemNetworkSelfTest._LastReport_k__BackingField = pSVar3;
				func_0x026009b8(Wardraft_Dev_ItemNetworkSelfTest_TypeInfo.static_fields,pSVar3);
				if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Dev_ItemNetworkSelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
				Wardraft_Weapons_LocalPlayerHead.Override = 0x0;
				func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,0);
				if (this.worlds != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8, this.worlds,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_GetEnumerator__);
					SStack_80._list =  CONCAT44(SStack_b8._dictionary._4_4_,(int)SStack_b8._dictionary);
					SStack_80._index = SStack_b8._index;
					SStack_80._version = SStack_b8._version;
					SStack_80._current = SStack_b8._currentValue;
					while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_MoveNext__), pIVar2 = SStack_80._current, bVar1) {
						pUVar6 = (((long)SStack_80._current + 0x30)).monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (bVar1) {
							pUVar6 =  UnityEngine_Component.get_gameObject((((long)pIVar2 + 0x30)).monitor);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar6);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_Dispose__);
					if (this.worlds != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8, this.worlds,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>_GetEnumerator__);
						SStack_80._list =  CONCAT44(SStack_b8._dictionary._4_4_,(int)SStack_b8._dictionary);
						SStack_80._index = SStack_b8._index;
						SStack_80._version = SStack_b8._version;
						SStack_80._current = SStack_b8._currentValue;
						while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_MoveNext__), bVar1) {
							__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( (((long)SStack_80._current + 0x48)). m_CachedPtr,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Values__);
							System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_b8,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedGrabbable>_GetEnumerator__);
							SStack_a0._dictionary =  CONCAT44(SStack_b8._dictionary._4_4_,(int)SStack_b8._dictionary);
							SStack_a0._index = SStack_b8._index;
							SStack_a0._version = SStack_b8._version;
							SStack_a0._currentValue = SStack_b8._currentValue;
							while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_MoveNext__), pIVar2 = SStack_a0._currentValue, bVar1) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
								if (bVar1) {
									pUVar6 =  UnityEngine_Component.get_gameObject(pIVar2);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.Destroy(pUVar6);
								}
							}
							System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_Dispose__);
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ItemNetworkSelfTest_World>_Dispose__);
						pSVar4 = this.worlds;
						if (pSVar4 != null) {
							length = pSVar4._size;
							pSVar4._size = 0;
							pSVar4._version = pSVar4._version + 1;
							if (0 < length) {
								System_Array.Clear(pSVar4._items,0,length);
							}
							if (this.proxies != null) {
								System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.Clear(this.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_Clear__);
								this.server = 0x0;
								func_0x026009b8(&this.server,0);
								if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Dev_ItemNetworkSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_ItemNetworkSelfTest._Running_k__BackingField = false;
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_ItemNetworkSelfTest_World__o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<ItemNetworkSelfTest_World>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<ItemNetworkSelfTest_World>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>_TypeInfo);
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<ValueTuple<ItemNetworkSelfTest_World,_int,_bool>,_Transform>__ctor__);
		this.proxies = __this_01;
		func_0x026009b8(&this.proxies,__this_01);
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
		Wardraft_Dev_ItemNetworkSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_ItemNetworkSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_ItemNetworkSelfTest_TypeInfo.static_fields;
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

