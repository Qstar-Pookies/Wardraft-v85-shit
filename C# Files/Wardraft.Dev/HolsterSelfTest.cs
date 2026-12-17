// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class HolsterSelfTest.Rig // TypeDefIndex: 1120
{
	// Fields
	public Transform root; // 0x10
	public Transform head; // 0x18
	public GameObject model; // 0x20
	public PlayerModelRig rig; // 0x28
	public GunSlots slots; // 0x30
	public AmmoPouch pouch; // 0x38
	public HandGrabber left; // 0x40
	public HandGrabber right; // 0x48

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private struct HolsterSelfTest.GunState // TypeDefIndex: 1121
{
	// Fields
	public Magazine mag; // 0x0
	public int rounds; // 0x8
	public bool chambered; // 0xC
	public bool locked; // 0xD
	public int selector; // 0x10
}

// Namespace: 
private sealed class HolsterSelfTest.World // TypeDefIndex: 1122
{
	// Fields
	public string name; // 0x10
	public Vector3 origin; // 0x18
	public FakeItemServer.Client client; // 0x28
	public ItemNetwork core; // 0x30
	public readonly Dictionary<int, HolsterSelfTest.Rig> players; // 0x38

	// Properties
	public HolsterSelfTest.Rig Me { get; }

	// Methods

	public HolsterSelfTest.Rig get_Me()
	{
		int iVar1;
		MethodInfo *pMVar2;
		uint uVar3;
		System_Collections_Generic_Dictionary_int__HolsterSelfTest_Rig__o *pSVar4;
		Wardraft_Dev_HolsterSelfTest_Rig_o *pWVar5;
		undefined8 uVar6;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar7;
		undefined1 auVar8 [16];
		int iStack_24;

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		pMVar2 = Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__;
		uVar6 = auVar8._0_8_;
		if ((this.client == null) || (pSVar4 = this.players, uVar6 = 0, pSVar4 == null)) {
			ThrowNullReferenceException(uVar6,auVar8._8_8_);
		}
		iVar1 = this.client.Actor;
		uVar3 = FUN_04258e20(pSVar4,iVar1, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__ + 0x20) + 0xc0) + 0xf8));
		if ((int)uVar3 < 0) {
			iStack_24 = iVar1;
			uVar6 = func_0x02600b74(*(undefined8 *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70), &iStack_24);
			FUN_04b71fa0(uVar6,0);
			pWVar5 = 0x0;
		}
		else {
			pSVar7 = pSVar4._entries;
			pWVar5 = pSVar7[uVar3].value;
		}
		return pWVar5;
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
		System_Collections_Generic_Dictionary_int__HolsterSelfTest_Rig__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>__ctor__);
		this.players = __this_00;
		func_0x026009b8(&this.players,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct HolsterSelfTest.<>c__DisplayClass21_0 // TypeDefIndex: 1123
{
	// Fields
	public HolsterSelfTest.Rig r; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct HolsterSelfTest.<>c__DisplayClass40_0 // TypeDefIndex: 1124
{
	// Fields
	public ItemNetwork net; // 0x0
}

// Namespace: 
private sealed class HolsterSelfTest.<>c__DisplayClass42_0.<<PartA2>g__Enter|0>d : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1125
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public HolsterSelfTest.<>c__DisplayClass42_0 <>4__this; // 0x28
	public Vector3 local; // 0x30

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
		UnityEngine_Transform_o *__this_00;
		Wardraft_Holster_GunSlots_o *pWVar2;
		System_Collections_IEnumerator_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		int iVar5;
		Wardraft_Interaction_HandGrabber_o *hand;
		Wardraft_Dev_HolsterSelfTest___c__DisplayClass42_0_o *pWVar6;
		UnityEngine_Vector3_o UVar7;

		iVar5 = this.__1__state;
		bVar1 = false;
		if (iVar5 == 2) {
			iVar5 = -1;
		}
		else {
			pWVar6 = this.__4__this;
			if (iVar5 == 1) {
				this.__1__state = -1;
				if (((pWVar6 == null) || (pWVar6.r == null)) || (pWVar2 = pWVar6.r.slots, pWVar2 == null)) goto LAB_029e96e0;
				hand = this.hand;
				UVar7 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar2,this.local);
				pMVar4 = extraout_x1_01;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_02;
				}
				pSVar3 = Wardraft_Dev_HolsterSelfTest.MoveHand(hand,UVar7,pMVar4);
				this.__2__current = pSVar3;
				iVar5 = 2;
			}
			else {
				if (iVar5 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (((this.hand == null) || (__this_00 = UnityEngine_Component.get_transform(this.hand), pWVar6 == null)) || ((pWVar6.r == 0x0 || ((pWVar2 = pWVar6.r.slots, pWVar2 == 0x0 || (UVar7 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar2,(UnityEngine_Vector3_o)(ZEXT812(0x3ecccccdbe99999a) << 0x20)), __this_00 == null))))))
				{
		LAB_029e96e0:
					ThrowNullReferenceException();
				}
				UnityEngine_Transform.set_position(__this_00,UVar7);
				pMVar4 = extraout_x1;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar4 = extraout_x1_00;
				}
				pSVar3 = Wardraft_Dev_HolsterSelfTest.Frames(3,pMVar4);
				this.__2__current = pSVar3;
				iVar5 = 1;
			}
			func_0x026009b8();
			bVar1 = true;
		}
		this.__1__state = iVar5;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0_<<PartA2>g__Enter_0>d_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<>c__DisplayClass42_0 // TypeDefIndex: 1126
{
	// Fields
	public HolsterSelfTest.Rig r; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<>c__DisplayClass42_0.<<PartA2>g__Enter|0>d))]
	internal IEnumerator <PartA2>g__Enter|0(HandGrabber hand, Vector3 local)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0_<<PartA2>g__Enter_0>d_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_HolsterSelfTest___c__DisplayClass42_0_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = hand;
		func_0x026009b8(&__this_00[1].monitor,hand);
		*(float *)&__this_00[2].klass = local.x;
		*(float *)((long)&__this_00[2].klass + 4) = local.y;
		*(float *)&__this_00[2].monitor = local.z;
		return __this_00;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HolsterSelfTest.<>c__DisplayClass49_0 // TypeDefIndex: 1127
{
	// Fields
	public KeyValuePair<int, HolsterSelfTest.Rig> kv; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <SyncRemoteHands>b__0(HolsterSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == (this.kv).key;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HolsterSelfTest.<>c__DisplayClass50_0 // TypeDefIndex: 1128
{
	// Fields
	public HolsterSelfTest.World w; // 0x10
	public HolsterSelfTest <>4__this; // 0x18
	public int actor; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Transform <MakeWorld>b__0(int a, bool left)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_int__HolsterSelfTest_Rig__o *__this_00;
		Wardraft_Dev_FakeItemServer_o *__this_01;
		Il2CppClass *__this_02;
		UnityEngine_Transform_o *pUVar2;
		void *pvVar3;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((this.w != null) && (__this_00 = this.w.players, __this_00 != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_00,a, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_TryGetValue__);
			if (!bVar1) {
				return 0x0;
			}
			if ((this.__4__this != null) && (__this_01 = this.__4__this.server, __this_01 != null)) {
				bVar1 = Wardraft_Dev_FakeItemServer.IsConnected(__this_01,a);
				if (!bVar1) {
					return 0x0;
				}
				if (pIStack_28 != null) {
					if (this.actor == a) {
						if (left) {
							__this_02 = pIStack_28[4].klass;
						}
						else {
							__this_02 = pIStack_28[4].monitor;
						}
						if (__this_02 != null) {
							pUVar2 = UnityEngine_Component.get_transform(__this_02);
							return pUVar2;
						}
					}
					else {
						pvVar3 = pIStack_28[2].monitor;
						if (pvVar3 != (void *)0x0) {
							if (left) {
								return *(UnityEngine_Transform_o **)((long)pvVar3 + 0x28);
							}
							return *(UnityEngine_Transform_o **)((long)pvVar3 + 0x30);
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal IStowRack <MakeWorld>b__1(int a)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_int__HolsterSelfTest_Rig__o *__this_00;
		Wardraft_Dev_FakeItemServer_o *__this_01;
		Il2CppClass *pIVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((this.w != null) && (__this_00 = this.w.players, __this_00 != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_00,a, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_TryGetValue__);
			if (bVar1) {
				if ((this.__4__this == null) || (__this_01 = this.__4__this.server, __this_01 == null)) goto LAB_029e9934;
				bVar1 = Wardraft_Dev_FakeItemServer.IsConnected(__this_01,a);
				pIVar2 = 0x0;
				if (bVar1) {
					if (pIStack_28 == null) goto LAB_029e9934;
					pIVar2 = pIStack_28[3].klass;
				}
			}
			else {
				pIVar2 = 0x0;
			}
			return pIVar2;
		}
		LAB_029e9934:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HolsterSelfTest.<Frames>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1129
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int n; // 0x20
	private int <i>5__2; // 0x24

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

		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar1 = this._i_5__2 + 1;
			this._i_5__2 = iVar1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			this._i_5__2 = 0;
			iVar1 = 0;
		}
		if (this.n <= iVar1) {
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<Frames>d__23_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<Grip>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1130
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public bool down; // 0x28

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
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_50;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_38;

		if (this.__1__state == 1) {
			bVar1 = false;
			this.__1__state = -1;
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			pWVar3 = this.hand;
			WStack_38.grip = 0.0;
			if (this.down != false) {
				WStack_38.grip = 1.0;
			}
			SStack_50.hasValue = false;
			SStack_50._1_3_ = 0;
			SStack_50.value.grip = 0.0;
			SStack_50.value.trigger = 0.0;
			SStack_50.value.primary = false;
			SStack_50.value.secondary = false;
			SStack_50.value._10_2_ = 0;
			SStack_50.value.stick.x = 0.0;
			SStack_50.value.stick.y = 0.0;
			WStack_38.stick.x = 0.0;
			WStack_38.stick.y = 0.0;
			WStack_38.trigger = 0.0;
			WStack_38.primary = false;
			WStack_38.secondary = false;
			WStack_38._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_50,&WStack_38, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_50.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_50.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_50.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_50.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_50.value._10_2_;
			(pWVar3._Simulated_k__BackingField).hasValue = SStack_50.hasValue;
			*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_50._1_3_;
			(pWVar3._Simulated_k__BackingField).value.grip = SStack_50.value.grip;
			method_00 = extraout_x1;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			pSVar2 = Wardraft_Dev_HolsterSelfTest.Frames(2,method_00);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			bVar1 = true;
			this.__1__state = 1;
		}
		else {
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<Grip>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<Hold>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1131
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Grabbable item; // 0x28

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
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o *hand;
		int iVar3;

		bVar1 = false;
		if (this.__1__state == 1) {
			iVar3 = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (this.hand == null) {
				ThrowNullReferenceException(0,method);
			}
			method_00 = 0x0;
			Wardraft_Interaction_HandGrabber.ForceGrab(this.hand,this.item);
			hand = this.hand;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = 1;
			pSVar2 = Wardraft_Dev_HolsterSelfTest.Grip(hand,true,method_00);
			this.__2__current = pSVar2;
			func_0x026009b8();
			bVar1 = true;
		}
		this.__1__state = iVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<Hold>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<HoldGun>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1132
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Grabbable g; // 0x20
	public HandGrabber hand; // 0x28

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
		UnityEngine_Rigidbody_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar3;
		int iVar4;
		Wardraft_Interaction_Grabbable_o *pWVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		UnityEngine_Vector3_o value;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_50;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_38;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.g == null) goto code_r0x029e9ff4;
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.g);
			if (bVar1) {
				if (this.g == null) goto code_r0x029e9ff4;
				pWVar6 = this.g._Holder_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
				if (bVar1) {
					if (this.g != null) {
						pWVar6 = this.g._Holder_k__BackingField;
						SStack_50.hasValue = false;
						SStack_50._1_3_ = 0;
						SStack_50.value.grip = 0.0;
						SStack_50.value.trigger = 0.0;
						SStack_50.value.primary = false;
						SStack_50.value.secondary = false;
						SStack_50.value._10_2_ = 0;
						SStack_50.value.stick.x = 0.0;
						SStack_50.value.stick.y = 0.0;
						WStack_38.grip = 0.0;
						WStack_38.trigger = 0.0;
						WStack_38.primary = false;
						WStack_38.secondary = false;
						WStack_38._10_2_ = 0;
						WStack_38.stick.x = 0.0;
						WStack_38.stick.y = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_50,&WStack_38,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar6 != null) {
							(pWVar6._Simulated_k__BackingField).value.stick = SStack_50.value.stick;
							(pWVar6._Simulated_k__BackingField).value.trigger = SStack_50.value.trigger;
							(pWVar6._Simulated_k__BackingField).value.primary = SStack_50.value.primary;
							(pWVar6._Simulated_k__BackingField).value.secondary = SStack_50.value.secondary;
							*(undefined2 *)&(pWVar6._Simulated_k__BackingField).value.field_0xa = SStack_50.value._10_2_;
							(pWVar6._Simulated_k__BackingField).hasValue = SStack_50.hasValue;
							*(undefined3 *)&(pWVar6._Simulated_k__BackingField).field_0x1 = SStack_50._1_3_;
							(pWVar6._Simulated_k__BackingField).value.grip = SStack_50.value.grip;
							Wardraft_Interaction_HandGrabber.DropHeld(pWVar6);
							pMVar3 = extraout_x1_00;
							if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar3 = extraout_x1_01;
							}
							pSVar2 = Wardraft_Dev_HolsterSelfTest.Frames(2,pMVar3);
							this.__2__current = pSVar2;
							func_0x026009b8(&this.__2__current,pSVar2);
							this.__1__state = 1;
							return true;
						}
					}
					goto code_r0x029e9ff4;
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			goto code_r0x029e9e60;
		case 3:
			this.__1__state = -1;
			goto code_r0x029e9ef8;
		case 4:
			this.__1__state = -1;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_06;
			}
			pSVar2 = Wardraft_Dev_HolsterSelfTest.Frames(8,method);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			iVar4 = 5;
			goto code_r0x029e9fcc;
		case 5:
			this.__1__state = -1;
			return false;
		default:
			return false;
		}
		if (this.g == null) goto code_r0x029e9ff4;
		bVar1 = Wardraft_Interaction_Grabbable.get_StowedLocally(this.g);
		if (bVar1) {
			pWVar5 = this.g;
			if (pWVar5 == null) goto code_r0x029e9ff4;
			Wardraft_Interaction_Grabbable.DropFromStow(pWVar5,UnityEngine_Vector3.zeroVector, 0x0);
			pMVar3 = extraout_x1_02;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_03;
			}
			pSVar2 = Wardraft_Dev_HolsterSelfTest.Frames(2,pMVar3);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			this.__1__state = 2;
		}
		else {
		code_r0x029e9e60:
			pWVar6 = this.hand;
			if (pWVar6 == null) goto code_r0x029e9ff4;
			if (pWVar6._Held_k__BackingField == null) {
		code_r0x029e9ef8:
				if ((this.g == null) || (__this_00 = this.g.body, __this_00 == null)) {
		code_r0x029e9ff4:
					ThrowNullReferenceException();
				}
				pMVar3 = 0x0;
				UnityEngine_Rigidbody.set_isKinematic(__this_00,true);
				if (this.hand == null) goto code_r0x029e9ff4;
				__this_01 = UnityEngine_Component.get_transform(this.hand);
				if (((this.g == null) || (__this_02 = this.g.snapPoint, __this_02 == null)) || (value = UnityEngine_Transform.get_position(__this_02), __this_01 == null)) goto code_r0x029e9ff4;
				UnityEngine_Transform.set_position(__this_01,value);
				pWVar5 = this.g;
				pWVar6 = this.hand;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar6,pWVar5,pMVar3);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar4 = 4;
			}
			else {
				SStack_50.hasValue = false;
				SStack_50._1_3_ = 0;
				SStack_50.value.grip = 0.0;
				SStack_50.value.trigger = 0.0;
				SStack_50.value.primary = false;
				SStack_50.value.secondary = false;
				SStack_50.value._10_2_ = 0;
				SStack_50.value.stick.x = 0.0;
				SStack_50.value.stick.y = 0.0;
				WStack_38.grip = 0.0;
				WStack_38.trigger = 0.0;
				WStack_38.primary = false;
				WStack_38.secondary = false;
				WStack_38._10_2_ = 0;
				WStack_38.stick.x = 0.0;
				WStack_38.stick.y = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_50,&WStack_38, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				(pWVar6._Simulated_k__BackingField).value.stick = SStack_50.value.stick;
				(pWVar6._Simulated_k__BackingField).value.trigger = SStack_50.value.trigger;
				(pWVar6._Simulated_k__BackingField).value.primary = SStack_50.value.primary;
				(pWVar6._Simulated_k__BackingField).value.secondary = SStack_50.value.secondary;
				*(undefined2 *)&(pWVar6._Simulated_k__BackingField).value.field_0xa = SStack_50.value._10_2_;
				(pWVar6._Simulated_k__BackingField).hasValue = SStack_50.hasValue;
				*(undefined3 *)&(pWVar6._Simulated_k__BackingField).field_0x1 = SStack_50._1_3_;
				(pWVar6._Simulated_k__BackingField).value.grip = SStack_50.value.grip;
				if (this.hand == null) goto code_r0x029e9ff4;
				Wardraft_Interaction_HandGrabber.DropHeld(this.hand);
				pMVar3 = extraout_x1_04;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_05;
				}
				pSVar2 = Wardraft_Dev_HolsterSelfTest.Frames(2,pMVar3);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar4 = 3;
			}
		code_r0x029e9fcc:
			this.__1__state = iVar4;
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<HoldGun>d__27_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<MoveHand>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1133
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Vector3 world; // 0x28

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
		UnityEngine_Transform_o *__this_00;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar3;

		bVar1 = false;
		if (this.__1__state == 1) {
			iVar3 = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			UnityEngine_Transform.set_position(__this_00,this.world);
			method_00 = extraout_x1;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			pSVar2 = Wardraft_Dev_HolsterSelfTest.Frames(8,method_00);
			this.__2__current = pSVar2;
			func_0x026009b8();
			iVar3 = 1;
			bVar1 = true;
		}
		this.__1__state = iVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<MoveHand>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<PartA2>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1134
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HolsterSelfTest <>4__this; // 0x20
	private HolsterSelfTest.<>c__DisplayClass42_0 <>8__1; // 0x28
	private HolsterSettings <s>5__2; // 0x30
	private ItemNetwork <net>5__3; // 0x38
	private NetworkedGrabbable <glock>5__4; // 0x40
	private NetworkedGrabbable <marten>5__5; // 0x48
	private NetworkedGrabbable <taiga>5__6; // 0x50
	private Grabbable <gG>5__7; // 0x58
	private Grabbable <gM>5__8; // 0x60
	private Grabbable <gT>5__9; // 0x68
	[TupleElementNames(new[] { "name", "p" })]
	private ValueTuple<string, Vector3>[] <reaches>5__10; // 0x70
	private int <ok>5__11; // 0x78
	private int <total>5__12; // 0x7C
	private List<string> <failed>5__13; // 0x80
	[TupleElementNames(new[] { "name", "p" })]
	private ValueTuple<string, Vector3>[] <never>5__14; // 0x88
	private int <neverOk>5__15; // 0x90
	private int <emptyOk>5__16; // 0x94
	private Vector3 <rightReach>5__17; // 0x98
	private Vector3 <leftReach>5__18; // 0xA4
	private int <tk>5__19; // 0xB0
	private float <c>5__20; // 0xB4
	private int <throws0>5__21; // 0xB8
	private Vector3 <home>5__22; // 0xBC
	[TupleElementNames(new[] { "name", "rot" })]
	private ValueTuple<string, Quaternion>[] <>7__wrap22; // 0xC8
	private int <>7__wrap23; // 0xD0
	[TupleElementNames(new[] { "name", "rot" })]
	private ValueTuple<string, Quaternion> <head>5__25; // 0xD8
	[TupleElementNames(new[] { "name", "p" })]
	private ValueTuple<string, Vector3>[] <>7__wrap25; // 0xF0
	private int <>7__wrap26; // 0xF8
	[TupleElementNames(new[] { "name", "p" })]
	private ValueTuple<string, Vector3> <reach>5__28; // 0x100
	private int <side>5__29; // 0x118
	private int <h>5__30; // 0x11C
	private HandGrabber <hand>5__31; // 0x120
	private Vector3 <local>5__32; // 0x128
	private bool <stowed>5__33; // 0x134
	private bool <stowed>5__34; // 0x135
	private Grabbable <held>5__35; // 0x138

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
		Wardraft_Interaction_Grabbable_o **ppWVar1;
		uint uVar2;
		Wardraft_Interaction_Grabbable_c *pWVar3;
		bool bVar4;
		Wardraft_Holster_HolsterSettings_o *pWVar5;
		System_Collections_Generic_List_HolsterSelfTest_Rig__o *__this_00;
		Wardraft_Dev_HolsterSelfTest_o *__this_01;
		Wardraft_Dev_HolsterSelfTest_o *__this_02;
		Wardraft_Interaction_Grabbable_o *pWVar6;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		Wardraft_Holster_GunSlots_o *pWVar8;
		Il2CppObject *pIVar9;
		UnityEngine_Rigidbody_o *pUVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		Wardraft_Dev_HolsterSelfTest_o *__this_03;
		System_Object_array *pSVar13;
		long lVar14;
		Wardraft_Dev_HolsterSelfTest_o *__this_04;
		UnityEngine_Transform_o *pUVar15;
		System_Collections_IEnumerator_o *pSVar16;
		Wardraft_Dev_HolsterSelfTest_c *pWVar17;
		undefined8 uVar18;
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
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *extraout_x1_28;
		MethodInfo *extraout_x1_29;
		MethodInfo *extraout_x1_30;
		MethodInfo *extraout_x1_31;
		MethodInfo *extraout_x1_32;
		MethodInfo *extraout_x1_33;
		MethodInfo *extraout_x1_34;
		MethodInfo *extraout_x1_35;
		MethodInfo *extraout_x1_36;
		MethodInfo *in_x2;
		Il2CppObject *in_x3;
		MethodInfo *pMVar19;
		MethodInfo *in_x5;
		int iVar20;
		Wardraft_Dev_HolsterSelfTest_Rig_array *pWVar21;
		UnityEngine_Vector3_StaticFields *pUVar22;
		System_String_o **ppSVar23;
		Wardraft_Dev_HolsterSelfTest___c__DisplayClass42_0_o *pWVar24;
		System_ValueTuple_string__Vector3__array *pSVar25;
		Wardraft_Dev_HolsterSelfTest_Rig_o *pWVar26;
		System_String_array *pSVar27;
		System_ValueTuple_string__Quaternion__array *pSVar28;
		uint uVar29;
		int iVar30;
		Wardraft_Dev_HolsterSelfTest_o *__this_05;
		Wardraft_Dev_HolsterSelfTest___c__DisplayClass42_0_o **ppWVar31;
		Wardraft_Network_Items_ItemNetwork_o *pWVar32;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar33;
		Wardraft_Interaction_Grabbable_o *pWVar34;
		System_Collections_Generic_List_string__o *pSVar35;
		System_ValueTuple_string__Vector3__array **ppSVar36;
		System_Text_StringBuilder_o *__this_06;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar37;
		Wardraft_Dev_HolsterSelfTest_Rig_o **ppWVar38;
		UnityEngine_Object_o *pUVar39;
		Wardraft_Holster_HolsterSettings_o **ppWVar40;
		System_String_o *pSVar41;
		byte bVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o at_00;
		UnityEngine_Vector3_o at_01;
		UnityEngine_Vector3_o at_02;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		UnityEngine_Vector3_o local_02;
		UnityEngine_Vector3_o local_03;
		UnityEngine_Vector3_o throughLocal;
		UnityEngine_Vector3_o throughLocal_00;
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o throughLocal_01;
		UnityEngine_Vector3_o local_04;
		UnityEngine_Vector3_o local_05;
		UnityEngine_Vector3_o local_06;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o UVar47;
		undefined1 auVar48 [16];
		System_ValueTuple_object__Quaternion__o SStack_218;
		System_String_o *pSStack_200;
		UnityEngine_Quaternion_o UStack_1f8;
		System_ValueTuple_object__Quaternion__o SStack_1e8;
		System_String_o *pSStack_1d0;
		UnityEngine_Quaternion_o UStack_1c8;
		System_ValueTuple_object__Quaternion__o SStack_1b8;
		System_String_o *pSStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		System_String_o *pSStack_188;
		undefined8 uStack_180;
		undefined8 uStack_178;
		System_String_o *pSStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		System_String_o *pSStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		System_String_o *pSStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		System_String_o *pSStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		System_String_o *pSStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		System_String_o *pSStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		System_String_o *pSStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		System_String_o *pSStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		System_String_o *pSStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		System_String_o *pSStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;

		auVar48._8_8_ = method;
		auVar48._0_8_ = this;
		uVar18 = auVar48._8_8_;
		if (0x42 < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar24 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0_TypeInfo);
			System_Object.ctor(pWVar24);
			ppWVar31 = &this.__8__1;
			*ppWVar31 = pWVar24;
			func_0x026009b8(ppWVar31,pWVar24);
			pWVar5 = Wardraft_Holster_HolsterSettings.Get();
			ppWVar40 = &this._s_5__2;
			*ppWVar40 = pWVar5;
			func_0x026009b8(ppWVar40,pWVar5);
			if ((__this_05 != null) && (*ppWVar40 != null)) {
				__this_06 = __this_05.report;
				pSStack_98 = CONCAT44(pSStack_98._4_4_,(*ppWVar40).slotZoneBehind);
				pIVar9 = func_0x02600b74(float_TypeInfo,&pSStack_98);
				if (*ppWVar40 != null) {
					pSStack_c8 = CONCAT44(pSStack_c8._4_4_,-(*ppWVar40).slotZoneBelow);
					pIVar11 = func_0x02600b74(float_TypeInfo,&pSStack_c8);
					pSVar12 = System_String.Format("A2. Intent zones (behind the head centre by {0:F2}+ m, above {1:F2} m, ",pIVar9,pIVar11);
					if (*ppWVar40 != null) {
						pSStack_f8 = CONCAT44(pSStack_f8._4_4_,(*ppWVar40).slotZoneSideMax);
						pIVar9 = func_0x02600b74(float_TypeInfo,&pSStack_f8);
						if (*ppWVar40 != null) {
							pSStack_128 =  CONCAT44(pSStack_128._4_4_,(*ppWVar40).slotZoneCenterBand);
							pIVar11 = func_0x02600b74(float_TypeInfo,&pSStack_128);
							if (*ppWVar40 != null) {
								pSStack_158 =  CONCAT44(pSStack_158._4_4_,(*ppWVar40).stowMaxReleaseSpeed);
								in_x3 = func_0x02600b74(float_TypeInfo,&pSStack_158);
								pSVar41 = System_String.Format("out to {0:F2} m, centre band {1:F2} m, throw > {2:F1} m/s)",pIVar9,pIVar11,in_x3);
								pSVar12 = System_String.Concat(pSVar12,pSVar41);
								if (__this_06 != null) {
									System_Text_StringBuilder.AppendLine(__this_06,pSVar12);
									ppWVar37 = &this._net_5__3;
									*ppWVar37 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
									func_0x026009b8(ppWVar37);
									if (*ppWVar37 == null) {
										ppSVar23 = &"scene has an ItemNetwork";
										goto code_r0x029ed5dc;
									}
									pWVar24 = *ppWVar31;
									if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									at.z = 7000.0;
									at.x = 7200.0;
									at.y = 300.0;
									pWVar26 = Wardraft_Dev_HolsterSelfTest.MakeRig("Zones",at,true,true,in_x3);
									if (pWVar24 != null) {
										ppWVar38 = &pWVar24.r;
										*ppWVar38 = pWVar26;
										func_0x026009b8(ppWVar38,pWVar26);
										pMVar19 = Method_System_Collections_Generic_List<HolsterSelfTest_Rig>_Add__;
										if ((*ppWVar31 != null) && (__this_00 = __this_05.rigs, __this_00 != null)) {
											pWVar26 = (*ppWVar31).r;
											pWVar21 = __this_00._items;
											__this_00._version = __this_00._version + 1;
											if (pWVar21 != null) {
												uVar29 = __this_00._size;
												if (uVar29 < (uint)pWVar21.Length) {
													__this_00._size = uVar29 + 1;
													pWVar21[(int)uVar29] = pWVar26;
													func_0x026009b8(pWVar21.m_Items + (int)uVar29);
													pMVar19 = extraout_x1;
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(__this_00, pWVar26, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
													pMVar19 = extraout_x1_32;
												}
												pSVar16 = Wardraft_Dev_HolsterSelfTest.Frames(3,pMVar19);
												this.__2__current = pSVar16;
												func_0x026009b8(&this.__2__current,pSVar16);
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
		case 1:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pUVar15 = pWVar26.root, pUVar15 != null)) {
				UVar46 = UnityEngine_Transform.get_position(pUVar15);
				if (__this_05 != null) {
					fVar43 = UVar46.x + 0.0;
					fVar44 = UVar46.y + 1.2;
					fVar45 = UVar46.z + 0.6;
					at_00.y = fVar44;
					at_00.x = fVar43;
					at_00.z = fVar45;
					pWVar33 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_05,this._net_5__3,"Glock","GlockMag",at_00,-1,in_x5);
					this._glock_5__4 = pWVar33;
					func_0x026009b8();
					pWVar32 = this._net_5__3;
					pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
					at_01.x = fVar43 + (pUVar22.rightVector).x * 0.4;
					at_01.y = fVar44 + (pUVar22.rightVector).y * 0.4;
					at_01.z = fVar45 + (pUVar22.rightVector).z * 0.4;
					pWVar33 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_05,pWVar32,"MartenC5","MartenC5Mag",at_01,-1, in_x5);
					this._marten_5__5 = pWVar33;
					func_0x026009b8(&this._marten_5__5);
					pWVar32 = this._net_5__3;
					pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
					at_02.x = fVar43 + (pUVar22.leftVector).x * 0.4;
					at_02.y = fVar44 + (pUVar22.leftVector).y * 0.4;
					at_02.z = fVar45 + (pUVar22.leftVector).z * 0.4;
					pWVar33 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_05,pWVar32,"Taiga39","Taiga39Mag",at_02,-1, in_x5);
					this._taiga_5__6 = pWVar33;
					func_0x026009b8();
					pMVar19 = extraout_x1_00;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_01;
					}
					iVar20 = 2;
					iVar30 = 2;
		code_r0x029ee334:
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Frames(iVar20,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					this.__1__state = iVar30;
					return true;
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			pWVar33 = this._glock_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar33,null);
			if (!bVar4) {
				pWVar33 = this._marten_5__5;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar33,null);
				if (!bVar4) {
					pWVar33 = this._taiga_5__6;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar33,null);
					if (!bVar4) {
						if (this._glock_5__4 != null) {
							this._gG_5__7 = this._glock_5__4._Grabbable_k__BackingField;
							func_0x026009b8(&this._gG_5__7);
							if (this._marten_5__5 != null) {
								this._gM_5__8 = this._marten_5__5._Grabbable_k__BackingField;
								func_0x026009b8(&this._gM_5__8);
								if (this._taiga_5__6 != null) {
									this._gT_5__9 = this._taiga_5__6._Grabbable_k__BackingField;
									func_0x026009b8();
									pSVar25 =  func_0x02600adc(System_ValueTuple<string,_Vector3>___TypeInfo,6);
									uStack_90 = 0;
									pSStack_98 = 0x0;
									uStack_88 = 0;
									FUN_03cb1698(0x3e23d70a,0xbd75c28f,0xbe19999a,&pSStack_98,"over the shoulder", Method_System_ValueTuple<string,_Vector3>__ctor__);
									if (pSVar25 != null) {
										uStack_a8 = uStack_90;
										pSStack_b0 = pSStack_98;
										uStack_a0 = uStack_88;
										if ((int)pSVar25.Length != 0) {
											*(undefined8 *)&pSVar25[0].Item2.z = uStack_88;
											pSVar25[0].Item2.x = (float)(undefined4)uStack_90;
											pSVar25[0].Item2.y = (float)uStack_90._4_4_;
											pSVar25[0].Item1 = pSStack_98;
											func_0x026009b8(pSVar25.m_Items,0);
											uStack_c0 = 0;
											pSStack_c8 = 0x0;
											uStack_b8 = 0;
											FUN_03cb1698(0x3d75c28f,0x3df5c28f,0xbdf5c28f,&pSStack_c8,"behind the head, high", Method_System_ValueTuple<string,_Vector3>__ctor__);
											uStack_d0 = uStack_b8;
											uStack_d8 = uStack_c0;
											pSStack_e0 = pSStack_c8;
											if (1 < (uint)pSVar25.Length) {
												*(undefined8 *)&pSVar25[1].Item2.z = uStack_b8;
												pSVar25[1].Item2.x = (float)(undefined4)uStack_c0;
												pSVar25[1].Item2.y = (float)uStack_c0._4_4_;
												pSVar25[1].Item1 = pSStack_c8;
												func_0x026009b8(pSVar25.m_Items + 1,0);
												uStack_f0 = 0;
												pSStack_f8 = 0x0;
												uStack_e8 = 0;
												FUN_03cb1698(0x3e051eb8,0,0xbd8f5c29,&pSStack_f8,"just behind the ear", Method_System_ValueTuple<string,_Vector3>__ctor__);
												uStack_100 = uStack_e8;
												uStack_108 = uStack_f0;
												pSStack_110 = pSStack_f8;
												if (2 < (uint)pSVar25.Length) {
													*(undefined8 *)&pSVar25[2].Item2.z = uStack_e8;
													pSVar25[2].Item2.x = (float)(undefined4)uStack_f0;
													pSVar25[2].Item2.y = (float)uStack_f0._4_4_;
													pSVar25[2].Item1 = pSStack_f8;
													func_0x026009b8(pSVar25.m_Items + 2,0);
													uStack_120 = 0;
													pSStack_128 = 0x0;
													uStack_118 = 0;
													FUN_03cb1698(0x3eb851ec,0xbe3851ec,0xbea3d70a,&pSStack_128, "far back + out", Method_System_ValueTuple<string,_Vector3>__ctor__);
													uStack_130 = uStack_118;
													uStack_138 = uStack_120;
													pSStack_140 = pSStack_128;
													if (3 < (uint)pSVar25.Length) {
														*(undefined8 *)&pSVar25[3].Item2.z = uStack_118;
														pSVar25[3].Item2.x = (float)(undefined4)uStack_120;
														pSVar25[3].Item2.y = (float)uStack_120._4_4_;
														pSVar25[3].Item1 = pSStack_128;
														func_0x026009b8(pSVar25.m_Items + 3,0);
														uStack_150 = 0;
														pSStack_158 = 0x0;
														uStack_148 = 0;
														FUN_03cb1698(0x3e4ccccd,0xbe8a3d71,0xbe3851ec,&pSStack_158, "shoulder blade, low", Method_System_ValueTuple<string,_Vector3>__ctor__);
														uStack_160 = uStack_148;
														uStack_168 = uStack_150;
														pSStack_170 = pSStack_158;
														if (4 < (uint)pSVar25.Length) {
															*(undefined8 *)&pSVar25[4].Item2.z = uStack_148;
															pSVar25[4].Item2.x = (float)(undefined4)uStack_150;
															pSVar25[4].Item2.y = (float)uStack_150._4_4_;
															pSVar25[4].Item1 = pSStack_158;
															func_0x026009b8(pSVar25.m_Items + 4,0);
															pSStack_188 = 0x0;
															uStack_180 = 0;
															uStack_178 = 0;
															FUN_03cb1698(0x3cf5c28f,0xbdcccccd,0xbdcccccd,&pSStack_188, "elbow up, hand behind the neck", Method_System_ValueTuple<string,_Vector3>__ctor__);
															uStack_190 = uStack_178;
															uStack_198 = uStack_180;
															pSStack_1a0 = pSStack_188;
															if (5 < (uint)pSVar25.Length) {
																*(undefined8 *)&pSVar25[5].Item2.z = uStack_178;
																pSVar25[5].Item2.x = (float)(undefined4)uStack_180;
																pSVar25[5].Item2.y = (float)uStack_180._4_4_;
																pSVar25[5].Item1 = pSStack_188;
																func_0x026009b8(pSVar25.m_Items + 5,0);
																this._reaches_5__10 = pSVar25;
																func_0x026009b8(&this._reaches_5__10,pSVar25);
																pSVar28 =  func_0x02600adc(System_ValueTuple<string,_Quaternion>___TypeInfo,3);
																SStack_1b8.Item1 = 0x0;
																SStack_1b8.Item2.x = 0.0;
																SStack_1b8.Item2.y = 0.0;
																SStack_1b8.Item2.z = 0.0;
																SStack_1b8.Item2.w = 0.0;
																System_ValueTuple<object,_Quaternion>.ctor(&SStack_1b8,"level", UnityEngine_Quaternion. identityQuaternion,  Method_System_ValueTuple<string,_Quaternion>__ctor__);
																if (pSVar28 == null) break;
																UStack_1c8.x = SStack_1b8.Item2.x;
																UStack_1c8.y = SStack_1b8.Item2.y;
																pSStack_1d0 = SStack_1b8.Item1;
																UStack_1c8.z = SStack_1b8.Item2.z;
																UStack_1c8.w = SStack_1b8.Item2.w;
																if ((int)pSVar28.Length != 0) {
																	pSVar28[0].Item2.z = SStack_1b8.Item2.z;
																	pSVar28[0].Item2.w = SStack_1b8.Item2.w;
																	pSVar28[0].Item2.x = SStack_1b8.Item2.x;
																	pSVar28[0].Item2.y = SStack_1b8.Item2.y;
																	pSVar28[0].Item1 = SStack_1b8.Item1;
																	func_0x026009b8(pSVar28.m_Items,0);
																	UVar47 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0x3f75be0b));
																	SStack_1e8.Item1 = 0x0;
																	SStack_1e8.Item2.x = 0.0;
																	SStack_1e8.Item2.y = 0.0;
																	SStack_1e8.Item2.z = 0.0;
																	SStack_1e8.Item2.w = 0.0;
																	System_ValueTuple<object,_Quaternion>.ctor(&SStack_1e8,"looking down 55°",UVar47,  Method_System_ValueTuple<string,_Quaternion>__ctor__);
																	UStack_1f8.z = SStack_1e8.Item2.z;
																	UStack_1f8.w = SStack_1e8.Item2.w;
																	UStack_1f8.x = SStack_1e8.Item2.x;
																	UStack_1f8.y = SStack_1e8.Item2.y;
																	pSStack_200 = SStack_1e8.Item1;
																	if (1 < (uint)pSVar28.Length) {
																		pSVar28[1].Item2.z = SStack_1e8.Item2.z;
																		pSVar28[1].Item2.w = SStack_1e8.Item2.w;
																		pSVar28[1].Item2.x = SStack_1e8.Item2.x;
																		pSVar28[1].Item2.y = SStack_1e8.Item2.y;
																		pSVar28[1].Item1 = SStack_1e8.Item1;
																		func_0x026009b8(pSVar28.m_Items + 1,0);
																		euler.z = 0.43633232;
																		euler.x = -0.6981317;
																		euler.y = 0.0;
																		UVar47 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
																		SStack_218.Item1 = 0x0;
																		SStack_218.Item2.x = 0.0;
																		SStack_218.Item2.y = 0.0;
																		SStack_218.Item2.z = 0.0;
																		SStack_218.Item2.w = 0.0;
																		System_ValueTuple<object,_Quaternion>.ctor(&SStack_218,"looking up 40° + head tilted 25°", UVar47,

																										Method_System_ValueTuple<string,_Quaternion>__ctor__);
																		if (2 < (uint)pSVar28.Length) {
																			pSVar28[2].Item2.z = SStack_218.Item2.z;
																			pSVar28[2].Item2.w = SStack_218.Item2.w;
																			pSVar28[2].Item2.x = SStack_218.Item2.x;
																			pSVar28[2].Item2.y = SStack_218.Item2.y;
																			pSVar28[2].Item1 = SStack_218.Item1;
																			func_0x026009b8(pSVar28.m_Items + 2,0);
																			this._ok_5__11 = 0;
																			this._total_5__12 = 0;
																			pSVar35 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
																			System_Collections_Generic_List<object>.ctor(pSVar35,  Method_System_Collections_Generic_List<string>__ctor__);
																			this._failed_5__13 = pSVar35;
																			func_0x026009b8(&this._failed_5__13,pSVar35);
																			this.__7__wrap22 = pSVar28;
																			func_0x026009b8(&this.__7__wrap22,pSVar28);
																			uVar29 = 0;
																			this.__7__wrap23 = 0;
		code_r0x029ee448:
																			pSVar28 = this.__7__wrap22;
																			if (pSVar28 != null) {
																				uVar2 = (uint)pSVar28.Length;
																				if ((int)uVar29 < (int)uVar2) {
																					if (uVar2 <= uVar29) goto code_r0x029eecb0;
																					fVar43 = pSVar28[(int)uVar29].Item2.w;
																					fVar44 = pSVar28[(int)uVar29].Item2.x;
																					fVar45 = pSVar28[(int)uVar29].Item2.y;
																					pSVar12 = pSVar28[(int)uVar29].Item1;
																					(this._head_5__25).Item2.z = pSVar28[(int)uVar29].Item2.z;
																					(this._head_5__25).Item2.w = fVar43;
																					(this._head_5__25).Item2.x = fVar44;
																					(this._head_5__25).Item2.y = fVar45;
																					(this._head_5__25).Item1 = pSVar12;
																					func_0x026009b8(&this._head_5__25,0);
																					if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pUVar15 = pWVar26.head, pUVar15 != null)) {
																						UnityEngine_Transform.set_localRotation(pUVar15,(this._head_5__25).Item2);
																						pMVar19 = extraout_x1_33;
																						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																							pMVar19 = extraout_x1_34;
																						}
																						iVar20 = 3;
																						iVar30 = 3;
																						goto code_r0x029ee334;
																					}
																				}
																				else {
																					this.__7__wrap22 = 0x0;
																					func_0x026009b8(&this.__7__wrap22,0);
																					if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
																						pUVar15 = pWVar26.head;
																						if (pUVar15 != null) {
																							UnityEngine_Transform.set_localRotation(pUVar15,UnityEngine_Quaternion_TypeInfo. static_fields.identityQuaternion);
																							iVar20 = this._ok_5__11;
																							iVar30 = this._total_5__12;
																							pSStack_98 =  CONCAT44(pSStack_98._4_4_,iVar20);
																							pIVar9 =  func_0x02600b74(int_TypeInfo,&pSStack_98);
																							pSStack_c8 =  CONCAT44(pSStack_c8._4_4_, this._total_5__12);
																							pIVar11 =  func_0x02600b74(int_TypeInfo,&pSStack_c8);
																							pMVar19 = 0x0;
																							pSVar12 = System_String.Format("natural reaches, both hands, both slots, head level / down / up+tilted: stow + draw {0}/{1}",pIVar9, pIVar11);
																							pSVar35 = this._failed_5__13;
																							if (pSVar35 != null) {
																								pSVar41 = "";
																								if (0 < pSVar35._size) {
																									pSVar41 = System_String.Join("\n        ", pSVar35);
																									pSVar41 = System_String.Concat("\n        ",pSVar41);
																								}
																								pSVar12 = System_String.Concat(pSVar12,pSVar41);
																								if (__this_05 != null) {
																									Wardraft_Dev_HolsterSelfTest.Check(__this_05,iVar20 == iVar30,pSVar12, pMVar19);
																									if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 !=  0x0)) {
																										pUVar15 = pWVar26.head;
																										UVar47 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o) (ZEXT412(0x40060a92) << 0x20));
																										if (pUVar15 != null) {
																											UnityEngine_Transform.set_rotation(pUVar15,UVar47);
																											pIVar9 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																										UnityEngine_WaitForSeconds.ctor(pIVar9, 1.2);
																										this.__2__current = pIVar9;
																										func_0x026009b8(&this.__2__current,pIVar9);
																										iVar20 = 8;
																										goto code_r0x029ee824;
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
										}
										goto code_r0x029eecb0;
									}
								}
							}
						}
						break;
					}
				}
			}
			if (__this_05 != null) {
				ppSVar23 = &"spawned the test guns";
		code_r0x029ed5dc:
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,false,*ppSVar23,in_x3);
				return false;
			}
			break;
		case 3:
			this.__7__wrap25 = this._reaches_5__10;
			this.__1__state = -1;
			func_0x026009b8(&this.__7__wrap25);
			uVar29 = 0;
			this.__7__wrap26 = 0;
			while( true ) {
				pSVar25 = this.__7__wrap25;
				if (pSVar25 == null) break;
				uVar2 = (uint)pSVar25.Length;
				if ((int)uVar2 <= (int)uVar29) {
					this.__7__wrap25 = 0x0;
					func_0x026009b8(&this.__7__wrap25,0);
					iVar20 = this.__7__wrap23;
					(this._head_5__25).Item1 = 0x0;
					(this._head_5__25).Item2.x = 0.0;
					(this._head_5__25).Item2.y = 0.0;
					(this._head_5__25).Item2.z = 0.0;
					(this._head_5__25).Item2.w = 0.0;
					uVar29 = iVar20 + 1;
					this.__7__wrap23 = uVar29;
					goto code_r0x029ee448;
				}
				if (uVar2 <= uVar29) goto code_r0x029eecb0;
				fVar43 = pSVar25[(int)uVar29].Item2.x;
				fVar44 = pSVar25[(int)uVar29].Item2.y;
				pSVar12 = pSVar25[(int)uVar29].Item1;
				*(undefined8 *)&(this._reach_5__28).Item2.z = *(undefined8 *)&pSVar25[(int)uVar29].Item2.z;
				(this._reach_5__28).Item2.x = fVar43;
				(this._reach_5__28).Item2.y = fVar44;
				(this._reach_5__28).Item1 = pSVar12;
				func_0x026009b8(&this._reach_5__28,0);
				iVar20 = 0;
				this._side_5__29 = 0;
		code_r0x029ee3f4:
				if (iVar20 < 2) {
					iVar20 = 0;
					this._h_5__30 = 0;
					goto code_r0x029ee56c;
				}
				iVar20 = this.__7__wrap26;
				(this._reach_5__28).Item1 = 0x0;
				(this._reach_5__28).Item2.x = 0.0;
				(this._reach_5__28).Item2.y = 0.0;
				*(undefined8 *)&(this._reach_5__28).Item2.z = 0;
				uVar29 = iVar20 + 1;
				this.__7__wrap26 = uVar29;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
				pWVar7 = this._hand_5__31;
				UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar8,this._local_5__32);
				pMVar19 = extraout_x1_02;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar19 = extraout_x1_03;
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 5;
				goto code_r0x029ee824;
			}
			break;
		case 5:
			this.__1__state = -1;
			pWVar7 = this._hand_5__31;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
			}
			pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
			this.__2__current = pSVar16;
			func_0x026009b8(&this.__2__current,pSVar16);
			iVar20 = 6;
			goto code_r0x029ee824;
		case 6:
			this.__1__state = -1;
			if (this._gG_5__7 == null) break;
			bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gG_5__7);
			if (bVar4) {
				if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
				pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,this._side_5__29);
				pWVar34 = this._gG_5__7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				in_x2 = 0x0;
				bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				if (!bVar4) goto code_r0x029ed028;
				if (this._hand_5__31 == null) break;
				bVar4 = this._hand_5__31._Held_k__BackingField == 0x0;
			}
			else {
		code_r0x029ed028:
				bVar4 = false;
			}
			this._stowed_5__33 = bVar4;
			pWVar7 = this._hand_5__31;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
			this.__2__current = pSVar16;
			func_0x026009b8(&this.__2__current,pSVar16);
			iVar20 = 7;
		code_r0x029ed1a8:
			this.__1__state = iVar20;
			return true;
		case 7:
			this.__1__state = -1;
			if (this._hand_5__31 == null) break;
			pUVar39 = this._hand_5__31._Held_k__BackingField;
			pWVar6 = this._gG_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			if (pUVar39 == null) {
		code_r0x029eac50:
				pUVar39 = 0x0;
			}
			else {
				bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar39.klass)._2).naturalAligment < bVar42) goto code_r0x029eac50;
				if (((pUVar39.klass)._2).typeHierarchy [(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar39 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar39,pWVar6);
			if (bVar4) {
				if (this._gG_5__7 == null) break;
				bVar42 = this._gG_5__7._IsStowed_k__BackingField ^ 1;
			}
			else {
				bVar42 = 0;
			}
			this._total_5__12 = this._total_5__12 + 1;
			if ((bVar42 & this._stowed_5__33) == 0) {
				pSVar35 = this._failed_5__13;
				pSVar13 = func_0x02600adc(object___TypeInfo,6);
				if (pSVar13 == null) break;
				pSVar12 = (this._head_5__25).Item1;
				if ((pSVar12 != null) && (lVar14 = func_0x02600b70(pSVar12,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((int)pSVar13.Length == 0) goto code_r0x029eecb0;
				pSVar13[0] = pSVar12;
				func_0x026009b8(pSVar13.m_Items,pSVar12);
				pSVar12 = (this._reach_5__28).Item1;
				if ((pSVar12 != null) && (lVar14 = func_0x02600b70(pSVar12,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 2) goto code_r0x029eecb0;
				pSVar13[1] = pSVar12;
				func_0x026009b8(pSVar13.m_Items + 1,pSVar12);
				pSVar12 = "{0} / {1} / {2} slot / {3} hand: stowed {4}, drawn {5}";
				ppSVar23 = &"left";
				if (this._side_5__29 != 0) {
					ppSVar23 = &"right";
				}
				pSVar41 = *ppSVar23;
				if ((pSVar41 != null) && (lVar14 = func_0x02600b70(pSVar41,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 3) goto code_r0x029eecb0;
				pSVar13[2] = pSVar41;
				func_0x026009b8(pSVar13.m_Items + 2,pSVar41);
				ppSVar23 = &"left";
				if (this._h_5__30 != 0) {
					ppSVar23 = &"right";
				}
				pSVar41 = *ppSVar23;
				if ((pSVar41 != null) && (lVar14 = func_0x02600b70(pSVar41,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 4) goto code_r0x029eecb0;
				pSVar13[3] = pSVar41;
				func_0x026009b8(pSVar13.m_Items + 3,pSVar41);
				pSStack_98 = CONCAT71(pSStack_98._1_7_,this._stowed_5__33);
				pIVar9 = func_0x02600b74(bool_TypeInfo,&pSStack_98);
				if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 5) goto code_r0x029eecb0;
				pSVar13[4] = pIVar9;
				func_0x026009b8(pSVar13.m_Items + 4,pIVar9);
				pSStack_c8 = CONCAT71(pSStack_c8._1_7_,bVar42);
				pIVar9 = func_0x02600b74(bool_TypeInfo,&pSStack_c8);
				if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 6) goto code_r0x029eecb0;
				pSVar13[5] = pIVar9;
				func_0x026009b8(pSVar13.m_Items + 5,pIVar9);
				pSVar12 = System_String.Format(pSVar12,pSVar13);
				pMVar19 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar35 == null) break;
				pSVar27 = pSVar35._items;
				pSVar35._version = pSVar35._version + 1;
				if (pSVar27 == null) break;
				uVar29 = pSVar35._size;
				if (uVar29 < (uint)pSVar27.Length) {
					pSVar35._size = uVar29 + 1;
					pSVar27[(int)uVar29] = pSVar12;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar35,pSVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
				}
			}
			else {
				this._ok_5__11 = this._ok_5__11 + 1;
			}
			this._hand_5__31 = 0x0;
			func_0x026009b8(&this._hand_5__31,0);
			iVar20 = this._h_5__30;
			(this._local_5__32).z = 0.0;
			(this._local_5__32).x = 0.0;
			(this._local_5__32).y = 0.0;
			iVar20 = iVar20 + 1;
			this._h_5__30 = iVar20;
			if (1 < iVar20) {
				iVar20 = this._side_5__29 + 1;
				this._side_5__29 = iVar20;
				goto code_r0x029ee3f4;
			}
		code_r0x029ee56c:
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				lVar14 = 0x40;
				if (iVar20 != 0) {
					lVar14 = 0x48;
				}
				this._hand_5__31 = *(Wardraft_Interaction_HandGrabber_o **)((long)&pWVar26.klass + lVar14);
				pWVar17 = func_0x026009b8(&this._hand_5__31);
				fVar45 = (this._reach_5__28).Item2.x;
				fVar43 = (this._reach_5__28).Item2.y;
				fVar44 = (this._reach_5__28).Item2.z;
				if (this._side_5__29 != 1) {
					pWVar17 = Wardraft_Dev_HolsterSelfTest_TypeInfo;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar17 = func_0x02600b6c();
					}
					fVar45 = -fVar45;
				}
				(this._local_5__32).x = fVar45;
				(this._local_5__32).y = fVar43;
				(this._local_5__32).z = fVar44;
				if (__this_05 != null) {
					pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(pWVar17,this._hand_5__31, this._gG_5__7,in_x3);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 4;
					goto code_r0x029ee824;
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (__this_05 != null)) {
				pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(auVar48._0_8_,pWVar26.right,this._gG_5__7,in_x3);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 9;
				goto code_r0x029ee824;
			}
			break;
		case 9:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pSVar25 = this._reaches_5__10, pSVar25 != null)) {
				if ((int)pSVar25.Length == 0) goto code_r0x029eecb0;
				if (pWVar26.slots != null) {
					pWVar7 = pWVar26.right;
					UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,pSVar25[0].Item2);
					pMVar19 = extraout_x1_04;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_05;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 10;
					goto code_r0x029ee824;
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0xb;
				goto code_r0x029ee824;
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (this._gG_5__7 != null) {
				bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gG_5__7);
				if (bVar4) {
					if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
					pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,1);
					pWVar34 = this._gG_5__7;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				}
				else {
					bVar4 = false;
				}
				if (__this_05 != null) {
					pSVar12 = "player turned 120°: the zones turn with the torso (stowed right)";
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"player turned 120°: the zones turn with the torso (stowed right)",in_x3);
					if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
						pWVar7 = pWVar26.right;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,pSVar12);
						this.__2__current = pSVar16;
						func_0x026009b8(&this.__2__current,pSVar16);
						iVar20 = 0xc;
						goto code_r0x029ed1a8;
					}
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pUVar15 = pWVar26.head;
				if (pUVar15 != null) {
					UnityEngine_Transform.set_rotation(pUVar15,UnityEngine_Quaternion.identityQuaternion);
					pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar9,1.2);
					this.__2__current = pIVar9;
					func_0x026009b8(&this.__2__current,pIVar9);
					iVar20 = 0xd;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			pSVar25 =  func_0x02600adc(System_ValueTuple<string,_Vector3>___TypeInfo,9);
			uStack_90 = 0;
			pSStack_98 = 0x0;
			uStack_88 = 0;
			FUN_03cb1698(0x3df5c28f,0xbd4ccccd,0x3e800000,&pSStack_98,"aiming in front of the face", Method_System_ValueTuple<string,_Vector3>__ctor__);
			if (pSVar25 == null) break;
			if ((int)pSVar25.Length != 0) {
				*(undefined8 *)&pSVar25[0].Item2.z = uStack_88;
				pSVar25[0].Item2.x = (float)(undefined4)uStack_90;
				pSVar25[0].Item2.y = (float)uStack_90._4_4_;
				pSVar25[0].Item1 = pSStack_98;
				func_0x026009b8(pSVar25.m_Items,0);
				uStack_c0 = 0;
				pSStack_c8 = 0x0;
				uStack_b8 = 0;
				FUN_03cb1698(0x3e23d70a,0xbdf5c28f,0x3ca3d70a,&pSStack_c8,"cheek weld, gun at the shoulder", Method_System_ValueTuple<string,_Vector3>__ctor__);
				if (1 < (uint)pSVar25.Length) {
					*(undefined8 *)&pSVar25[1].Item2.z = uStack_b8;
					pSVar25[1].Item2.x = (float)(undefined4)uStack_c0;
					pSVar25[1].Item2.y = (float)uStack_c0._4_4_;
					pSVar25[1].Item1 = pSStack_c8;
					func_0x026009b8(pSVar25.m_Items + 1,0);
					uStack_f0 = 0;
					pSStack_f8 = 0x0;
					uStack_e8 = 0;
					FUN_03cb1698(0,0xbe99999a,0x3e800000,&pSStack_f8,"in front of the chest", Method_System_ValueTuple<string,_Vector3>__ctor__);
					if (2 < (uint)pSVar25.Length) {
						*(undefined8 *)&pSVar25[2].Item2.z = uStack_e8;
						pSVar25[2].Item2.x = (float)(undefined4)uStack_f0;
						pSVar25[2].Item2.y = (float)uStack_f0._4_4_;
						pSVar25[2].Item1 = pSStack_f8;
						func_0x026009b8(pSVar25.m_Items + 2,0);
						uStack_120 = 0;
						pSStack_128 = 0x0;
						uStack_118 = 0;
						FUN_03cb1698(0x3ee66666,0xbe19999a,0xbca3d70a,&pSStack_128,"hand at the side (shoulder level)", Method_System_ValueTuple<string,_Vector3>__ctor__);
						if (3 < (uint)pSVar25.Length) {
							*(undefined8 *)&pSVar25[3].Item2.z = uStack_118;
							pSVar25[3].Item2.x = (float)(undefined4)uStack_120;
							pSVar25[3].Item2.y = (float)uStack_120._4_4_;
							pSVar25[3].Item1 = pSStack_128;
							func_0x026009b8(pSVar25.m_Items + 3,0);
							uStack_150 = 0;
							pSStack_158 = 0x0;
							uStack_148 = 0;
							FUN_03cb1698(0x3e800000,0xbf0ccccd,0xbe19999a,&pSStack_158,"arm hanging down behind", Method_System_ValueTuple<string,_Vector3>__ctor__);
							if (4 < (uint)pSVar25.Length) {
								*(undefined8 *)&pSVar25[4].Item2.z = uStack_148;
								pSVar25[4].Item2.x = (float)(undefined4)uStack_150;
								pSVar25[4].Item2.y = (float)uStack_150._4_4_;
								pSVar25[4].Item1 = pSStack_158;
								func_0x026009b8(pSVar25.m_Items + 4,0);
								pSStack_188 = 0x0;
								uStack_180 = 0;
								uStack_178 = 0;
								FUN_03cb1698(0x3e6147ae,0xbf400000,0,&pSStack_188,"hip", Method_System_ValueTuple<string,_Vector3>__ctor__);
								if (5 < (uint)pSVar25.Length) {
									*(undefined8 *)&pSVar25[5].Item2.z = uStack_178;
									pSVar25[5].Item2.x = (float)(undefined4)uStack_180;
									pSVar25[5].Item2.y = (float)uStack_180._4_4_;
									pSVar25[5].Item1 = pSStack_188;
									func_0x026009b8(pSVar25.m_Items + 5,0);
									SStack_1b8.Item1 = 0x0;
									SStack_1b8.Item2.x = 0.0;
									SStack_1b8.Item2.y = 0.0;
									SStack_1b8.Item2.z = 0.0;
									SStack_1b8.Item2.w = 0.0;
									FUN_03cb1698(0x3f1eb852,0xbdcccccd,0xbdf5c28f,&SStack_1b8,"arm straight out to the side", Method_System_ValueTuple<string,_Vector3>__ctor__);
									if (6 < (uint)pSVar25.Length) {
										*(undefined8 *)&pSVar25[6].Item2.z = SStack_1b8.Item2._8_8_;
										pSVar25[6].Item2.x = SStack_1b8.Item2.x;
										pSVar25[6].Item2.y = SStack_1b8.Item2.y;
										pSVar25[6].Item1 = SStack_1b8.Item1;
										func_0x026009b8(pSVar25.m_Items + 6,0);
										SStack_1e8.Item1 = 0x0;
										SStack_1e8.Item2.x = 0.0;
										SStack_1e8.Item2.y = 0.0;
										SStack_1e8.Item2.z = 0.0;
										SStack_1e8.Item2.w = 0.0;
										FUN_03cb1698(0x3d4ccccd,0x3eb33333,0x3dcccccd,&SStack_1e8,"above the head, in front", Method_System_ValueTuple<string,_Vector3>__ctor__);
										if (7 < (uint)pSVar25.Length) {
											*(undefined8 *)&pSVar25[7].Item2.z = SStack_1e8.Item2._8_8_;
											pSVar25[7].Item2.x = SStack_1e8.Item2.x;
											pSVar25[7].Item2.y = SStack_1e8.Item2.y;
											pSVar25[7].Item1 = SStack_1e8.Item1;
											func_0x026009b8(pSVar25.m_Items + 7,0);
											SStack_218.Item1 = 0x0;
											SStack_218.Item2.x = 0.0;
											SStack_218.Item2.y = 0.0;
											SStack_218.Item2.z = 0.0;
											SStack_218.Item2.w = 0.0;
											FUN_03cb1698(0x3dcccccd,0,0xbca3d70a,&SStack_218,"right next to the head centre", Method_System_ValueTuple<string,_Vector3>__ctor__);
											if (8 < (uint)pSVar25.Length) {
												*(undefined8 *)&pSVar25[8].Item2.z = SStack_218.Item2._8_8_;
												pSVar25[8].Item2.x = SStack_218.Item2.x;
												pSVar25[8].Item2.y = SStack_218.Item2.y;
												pSVar25[8].Item1 = SStack_218.Item1;
												func_0x026009b8(pSVar25.m_Items + 8,0);
												this._never_5__14 = pSVar25;
												func_0x026009b8(&this._never_5__14,pSVar25);
												pSVar35 = this._failed_5__13;
												this._neverOk_5__15 = 0;
												if (pSVar35 != null) {
													iVar20 = pSVar35._size;
													pSVar35._size = 0;
													pSVar35._version = pSVar35._version + 1;
													if (0 < iVar20) {
														in_x3 = 0x0;
														System_Array.Clear(pSVar35._items,0,iVar20);
													}
													this.__7__wrap25 = this._never_5__14;
													func_0x026009b8(&this.__7__wrap25);
													uVar29 = 0;
													this.__7__wrap23 = 0;
													while( true ) {
														ppSVar36 = &this.__7__wrap25;
														pSVar25 = *ppSVar36;
														if (pSVar25 == null) break;
														uVar2 = (uint)pSVar25.Length;
														if ((int)uVar2 <= (int)uVar29) {
															this.__7__wrap25 = 0x0;
															func_0x026009b8(ppSVar36,0);
															if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
																Wardraft_Holster_GunSlots.Stow(pWVar8,1,this._gG_5__7, 0x0);
																if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
																	in_x3 = 0x0;
																	Wardraft_Holster_GunSlots.Stow(pWVar8,0,this._gM_5__8, 0x0);
																	this._emptyOk_5__16 = 0;
																	this.__7__wrap25 = this._never_5__14;
																	func_0x026009b8(ppSVar36);
																	uVar29 = 0;
																	this.__7__wrap23 = 0;
																	goto code_r0x029ee8a4;
																}
															}
															break;
														}
														if (uVar2 <= uVar29) goto code_r0x029eecb0;
														fVar43 = pSVar25[(int)uVar29].Item2.x;
														fVar44 = pSVar25[(int)uVar29].Item2.y;
														pSVar12 = pSVar25[(int)uVar29].Item1;
														*(undefined8 *)&(this._reach_5__28).Item2.z = *(undefined8 *)&pSVar25[(int)uVar29].Item2.z;
														(this._reach_5__28).Item2.x = fVar43;
														(this._reach_5__28).Item2.y = fVar44;
														(this._reach_5__28).Item1 = pSVar12;
														func_0x026009b8(&this._reach_5__28,0);
														iVar20 = 0;
														this.__7__wrap26 = 0;
		code_r0x029ee6d4:
														if (iVar20 < 2) {
															iVar20 = 0;
															this._side_5__29 = 0;
															goto code_r0x029ee798;
														}
														iVar20 = this.__7__wrap23;
														(this._reach_5__28).Item1 = 0x0;
														(this._reach_5__28).Item2.x = 0.0;
														(this._reach_5__28).Item2.y = 0.0;
														*(undefined8 *)&(this._reach_5__28).Item2.z = 0;
														uVar29 = iVar20 + 1;
														this.__7__wrap23 = uVar29;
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
			}
			goto code_r0x029eecb0;
		case 0xe:
			this.__1__state = -1;
			if (this._hand_5__31 != null) {
				pUVar15 = UnityEngine_Component.get_transform(this._hand_5__31);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && ((pWVar8 = pWVar26.slots, pWVar8 != 0x0 && (UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar8,(UnityEngine_Vector3_o)(ZEXT812(0x3ecccccdbe99999a) << 0x20)), pUVar15 != null)))) {
					UnityEngine_Transform.set_position(pUVar15,UVar46);
					pMVar19 = extraout_x1_06;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_07;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Frames(8,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0xf;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
				pWVar7 = this._hand_5__31;
				this._h_5__30 = pWVar8._ZoneTicks_k__BackingField;
				UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar8,this._local_5__32);
				pMVar19 = extraout_x1_08;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar19 = extraout_x1_09;
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x10;
				goto code_r0x029ee824;
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
				this._stowed_5__33 = pWVar8._ZoneTicks_k__BackingField != this._h_5__30;
				pWVar7 = this._hand_5__31;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x11;
				goto code_r0x029ee824;
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if (this._gG_5__7 == null) break;
			bVar4 = this._gG_5__7._IsStowed_k__BackingField;
			this._stowed_5__34 = bVar4;
			if (bVar4 != false) {
				pWVar7 = this._hand_5__31;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x12;
				goto code_r0x029ed1a8;
			}
			iVar20 = this._neverOk_5__15;
		code_r0x029ed330:
			bVar4 = false;
			uVar29 = this._stowed_5__33 ^ 1;
			goto code_r0x029ed33c;
		case 0x12:
			this.__1__state = -1;
			pWVar7 = this._hand_5__31;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
			}
			pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
			this.__2__current = pSVar16;
			func_0x026009b8(&this.__2__current,pSVar16);
			iVar20 = 0x13;
			goto code_r0x029ee824;
		case 0x13:
			iVar20 = this._neverOk_5__15;
			this.__1__state = -1;
			if (this._stowed_5__34 == false) goto code_r0x029ed330;
			uVar29 = 0;
			bVar4 = true;
		code_r0x029ed33c:
			this._neverOk_5__15 = uVar29 + iVar20;
			if (this._stowed_5__33 != false || bVar4) {
				pSVar35 = this._failed_5__13;
				pSVar13 = func_0x02600adc(object___TypeInfo,5);
				if (pSVar13 == null) break;
				pSVar12 = (this._reach_5__28).Item1;
				if ((pSVar12 != null) && (lVar14 = func_0x02600b70(pSVar12,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) {
		code_r0x029eecb4:
					uVar18 = func_0x02600cac();
					FUN_02600b5c(uVar18,0);
				}
				if ((int)pSVar13.Length == 0) {
		code_r0x029eecb0:
					ThrowIndexOutOfRangeException();
				}
				pSVar13[0] = pSVar12;
				func_0x026009b8(pSVar13.m_Items,pSVar12);
				pSVar12 = "{0} ({1} side, {2} hand, gun): stowed {3}, buzz {4}";
				ppSVar23 = &"left";
				if (this.__7__wrap26 != 0) {
					ppSVar23 = &"right";
				}
				pSVar41 = *ppSVar23;
				if ((pSVar41 != null) && (lVar14 = func_0x02600b70(pSVar41,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 2) goto code_r0x029eecb0;
				pSVar13[1] = pSVar41;
				func_0x026009b8(pSVar13.m_Items + 1,pSVar41);
				ppSVar23 = &"left";
				if (this._side_5__29 != 0) {
					ppSVar23 = &"right";
				}
				pSVar41 = *ppSVar23;
				if ((pSVar41 != null) && (lVar14 = func_0x02600b70(pSVar41,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 3) goto code_r0x029eecb0;
				pSVar13[2] = pSVar41;
				func_0x026009b8(pSVar13.m_Items + 2,pSVar41);
				pSStack_98 = CONCAT71(pSStack_98._1_7_,this._stowed_5__34);
				pIVar9 = func_0x02600b74(bool_TypeInfo,&pSStack_98);
				if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 4) goto code_r0x029eecb0;
				pSVar13[3] = pIVar9;
				func_0x026009b8(pSVar13.m_Items + 3,pIVar9);
				pSStack_c8 = CONCAT71(pSStack_c8._1_7_,this._stowed_5__33);
				pIVar9 = func_0x02600b74(bool_TypeInfo,&pSStack_c8);
				if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 5) goto code_r0x029eecb0;
				pSVar13[4] = pIVar9;
				func_0x026009b8(pSVar13.m_Items + 4,pIVar9);
				pSVar12 = System_String.Format(pSVar12,pSVar13);
				pMVar19 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar35 == null) break;
				pSVar27 = pSVar35._items;
				pSVar35._version = pSVar35._version + 1;
				if (pSVar27 == null) break;
				uVar29 = pSVar35._size;
				if (uVar29 < (uint)pSVar27.Length) {
					pSVar35._size = uVar29 + 1;
					pSVar27[(int)uVar29] = pSVar12;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar35,pSVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
				}
			}
			this._hand_5__31 = 0x0;
			func_0x026009b8(&this._hand_5__31,0);
			iVar20 = this._side_5__29;
			(this._local_5__32).z = 0.0;
			(this._local_5__32).x = 0.0;
			(this._local_5__32).y = 0.0;
			iVar20 = iVar20 + 1;
			this._side_5__29 = iVar20;
			if (1 < iVar20) {
				iVar20 = this.__7__wrap26 + 1;
				this.__7__wrap26 = iVar20;
				goto code_r0x029ee6d4;
			}
		code_r0x029ee798:
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				lVar14 = 0x40;
				if (iVar20 != 0) {
					lVar14 = 0x48;
				}
				this._hand_5__31 = *(Wardraft_Interaction_HandGrabber_o **)((long)&pWVar26.klass + lVar14);
				pWVar17 = func_0x026009b8(&this._hand_5__31);
				fVar45 = (this._reach_5__28).Item2.x;
				fVar43 = (this._reach_5__28).Item2.y;
				fVar44 = (this._reach_5__28).Item2.z;
				if (this.__7__wrap26 != 1) {
					pWVar17 = Wardraft_Dev_HolsterSelfTest_TypeInfo;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar17 = func_0x02600b6c();
					}
					fVar45 = -fVar45;
				}
				(this._local_5__32).x = fVar45;
				(this._local_5__32).y = fVar43;
				(this._local_5__32).z = fVar44;
				if (__this_05 != null) {
					pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(pWVar17,this._hand_5__31, this._gG_5__7,in_x3);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0xe;
		code_r0x029ee824:
					this.__1__state = iVar20;
					return true;
				}
			}
			break;
		case 0x14:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
				pWVar7 = this._hand_5__31;
				this._h_5__30 = pWVar8._ZoneTicks_k__BackingField;
				UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar8,this._local_5__32);
				pMVar19 = extraout_x1_10;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar19 = extraout_x1_11;
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x15;
				goto code_r0x029ee824;
			}
			break;
		case 0x15:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
			this._stowed_5__34 = pWVar8._ZoneTicks_k__BackingField != this._h_5__30;
			pWVar7 = this._hand_5__31;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
			}
			pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
			this.__2__current = pSVar16;
			func_0x026009b8(&this.__2__current,pSVar16);
			iVar20 = 0x16;
			goto code_r0x029ed1a8;
		case 0x16:
			pWVar7 = this._hand_5__31;
			this.__1__state = -1;
			if (pWVar7 != null) {
				pWVar6 = pWVar7._Held_k__BackingField;
				this._stowed_5__33 = pWVar6 != 0x0;
				pWVar3 = Wardraft_Interaction_Grabbable_TypeInfo;
				if (pWVar6 == null) {
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x18;
				}
				else {
					bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
					if ((pWVar6.klass._2).naturalAligment < bVar42) {
						pWVar34 = 0x0;
					}
					else {
						pWVar34 = pWVar6;
						if ((pWVar6.klass._2).typeHierarchy[(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
							pWVar34 = 0x0;
						}
					}
					this._held_5__35 = pWVar34;
					if ((pWVar6.klass._2).naturalAligment < bVar42) {
						pWVar6 = 0x0;
					}
					else if ((pWVar6.klass._2).typeHierarchy[(ulong)bVar42 - 1] != pWVar3) {
						pWVar6 = 0x0;
					}
					func_0x026009b8(&this._held_5__35,pWVar6);
					pWVar7 = this._hand_5__31;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x17;
				}
				goto code_r0x029ee824;
			}
			break;
		case 0x17:
			this.__1__state = -1;
			pWVar6 = this._held_5__35;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			ppWVar1 = &this._held_5__35;
			bVar4 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar4) {
				pWVar6 = *ppWVar1;
				if (pWVar6 == null) break;
				if (pWVar6._IsStowed_k__BackingField == false) {
					if ((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) break;
					pWVar8 = pWVar26.slots;
					pWVar34 = this._gG_5__7;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
					if (pWVar8 == null) break;
					in_x3 = 0x0;
					Wardraft_Holster_GunSlots.Stow(pWVar8,(uint)bVar4,*ppWVar1,null);
				}
			}
			*ppWVar1 = 0x0;
			func_0x026009b8(ppWVar1,0);
			goto code_r0x029eb788;
		case 0x18:
			this.__1__state = -1;
		code_r0x029eb788:
			if (this._stowed_5__33 == false) {
				uVar29 = this._stowed_5__34 ^ 1;
			}
			else {
				uVar29 = 0;
			}
			this._emptyOk_5__16 = uVar29 + this._emptyOk_5__16;
			if (this._stowed_5__34 != false || this._stowed_5__33 != false) {
				pSVar35 = this._failed_5__13;
				pSVar13 = func_0x02600adc(object___TypeInfo,5);
				if (pSVar13 == null) break;
				pSVar12 = (this._reach_5__28).Item1;
				if ((pSVar12 != null) && (lVar14 = func_0x02600b70(pSVar12,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((int)pSVar13.Length == 0) goto code_r0x029eecb0;
				pSVar13[0] = pSVar12;
				func_0x026009b8(pSVar13.m_Items,pSVar12);
				pSVar12 = "{0} ({1} side, {2} hand, empty): drew {3}, buzz {4}";
				ppSVar23 = &"left";
				if (this.__7__wrap26 != 0) {
					ppSVar23 = &"right";
				}
				pSVar41 = *ppSVar23;
				if ((pSVar41 != null) && (lVar14 = func_0x02600b70(pSVar41,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 2) goto code_r0x029eecb0;
				pSVar13[1] = pSVar41;
				func_0x026009b8(pSVar13.m_Items + 1,pSVar41);
				ppSVar23 = &"left";
				if (this._side_5__29 != 0) {
					ppSVar23 = &"right";
				}
				pSVar41 = *ppSVar23;
				if ((pSVar41 != null) && (lVar14 = func_0x02600b70(pSVar41,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 3) goto code_r0x029eecb0;
				pSVar13[2] = pSVar41;
				func_0x026009b8(pSVar13.m_Items + 2,pSVar41);
				pSStack_98 = CONCAT71(pSStack_98._1_7_,this._stowed_5__33);
				pIVar9 = func_0x02600b74(bool_TypeInfo,&pSStack_98);
				if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 4) goto code_r0x029eecb0;
				pSVar13[3] = pIVar9;
				func_0x026009b8(pSVar13.m_Items + 3,pIVar9);
				pSStack_c8 = CONCAT71(pSStack_c8._1_7_,this._stowed_5__34);
				pIVar9 = func_0x02600b74(bool_TypeInfo,&pSStack_c8);
				if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
				if ((uint)pSVar13.Length < 5) goto code_r0x029eecb0;
				pSVar13[4] = pIVar9;
				func_0x026009b8(pSVar13.m_Items + 4,pIVar9);
				pSVar12 = System_String.Format(pSVar12,pSVar13);
				pMVar19 = Method_System_Collections_Generic_List<string>_Add__;
				if (pSVar35 == null) break;
				pSVar27 = pSVar35._items;
				pSVar35._version = pSVar35._version + 1;
				if (pSVar27 == null) break;
				uVar29 = pSVar35._size;
				if (uVar29 < (uint)pSVar27.Length) {
					pSVar35._size = uVar29 + 1;
					pSVar27[(int)uVar29] = pSVar12;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar35,pSVar12, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar19 + 0x20) + 0xc0) + 0x70));
				}
			}
			this._hand_5__31 = 0x0;
			func_0x026009b8(&this._hand_5__31,0);
			iVar20 = this._side_5__29;
			(this._local_5__32).z = 0.0;
			(this._local_5__32).x = 0.0;
			(this._local_5__32).y = 0.0;
			iVar20 = iVar20 + 1;
			this._side_5__29 = iVar20;
			if (1 < iVar20) {
				iVar20 = this.__7__wrap26 + 1;
				this.__7__wrap26 = iVar20;
				goto code_r0x029ee888;
			}
		code_r0x029ee8fc:
			if ((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) break;
			lVar14 = 0x40;
			if (iVar20 != 0) {
				lVar14 = 0x48;
			}
			this._hand_5__31 = *(Wardraft_Interaction_HandGrabber_o **)((long)&pWVar26.klass + lVar14);
			func_0x026009b8(&this._hand_5__31);
			fVar45 = (this._reach_5__28).Item2.x;
			fVar43 = (this._reach_5__28).Item2.y;
			fVar44 = (this._reach_5__28).Item2.z;
			if (this.__7__wrap26 != 1) {
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar45 = -fVar45;
			}
			(this._local_5__32).x = fVar45;
			(this._local_5__32).y = fVar43;
			(this._local_5__32).z = fVar44;
			if (this._hand_5__31 == null) break;
			pUVar15 = UnityEngine_Component.get_transform(this._hand_5__31);
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || ((pWVar8 = pWVar26.slots, pWVar8 == 0x0 || (UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar8,(UnityEngine_Vector3_o)(ZEXT812(0x3ecccccdbe99999a) << 0x20)), pUVar15 == null)))) break;
			UnityEngine_Transform.set_position(pUVar15,UVar46);
			pMVar19 = extraout_x1_35;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar19 = extraout_x1_36;
			}
			pSVar16 = Wardraft_Dev_HolsterSelfTest.Frames(3,pMVar19);
			this.__2__current = pSVar16;
			func_0x026009b8(&this.__2__current,pSVar16);
			iVar20 = 0x14;
			goto code_r0x029ee824;
		case 0x19:
			this.__1__state = -1;
			if ((((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) && (__this_05 != null)) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,pWVar8._ZoneTicks_k__BackingField == this._tk_5__19 + 1, "buzz: empty hand enters a slot zone with a gun in it",in_x3);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
					this._tk_5__19 = pWVar8._ZoneTicks_k__BackingField;
					pMVar19 = extraout_x1_12;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_13;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Frames(10,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x1a;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x1a:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && ((pWVar8 = pWVar26.slots, pWVar8 != 0x0 && (__this_05 != null)))) {
				pSVar12 = "only once per entry (no repeated buzzing while the hand stays there)";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,pWVar8._ZoneTicks_k__BackingField == this._tk_5__19, "only once per entry (no repeated buzzing while the hand stays there)",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pWVar7 = pWVar26.right;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x1b;
					goto code_r0x029ed1a8;
				}
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar7 = pWVar26.right, pWVar7 == null)) break;
			pUVar39 = pWVar7._Held_k__BackingField;
			pWVar6 = this._gG_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			if (pUVar39 == null) {
		code_r0x029eb940:
				pUVar39 = 0x0;
			}
			else {
				bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar39.klass)._2).naturalAligment < bVar42) goto code_r0x029eb940;
				if (((pUVar39.klass)._2).typeHierarchy [(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar39 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar39,pWVar6);
			if (__this_05 != null) {
				pSVar12 = "(drew the Glock)";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(drew the Glock)",in_x3);
				pWVar24 = this.__8__1;
				if (((pWVar24 != null) && (pWVar26 = pWVar24.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					this._tk_5__19 = pWVar26.slots._ZoneTicks_k__BackingField;
					pSVar16 = Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0.<PartA2>g__Enter_0(pWVar24,pWVar26.left,this._rightReach_5__17,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x1c;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && ((pWVar8 = pWVar26.slots, pWVar8 != 0x0 && (__this_05 != null)))) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,pWVar8._ZoneTicks_k__BackingField == this._tk_5__19, "no buzz: empty hand in an EMPTY slot zone",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(__this_01,pWVar26.left,this._gT_5__9,in_x3);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x1d;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x1d:
			pWVar24 = this.__8__1;
			this.__1__state = -1;
			if (((pWVar24 != null) && (pWVar26 = pWVar24.r, pWVar26 != null)) && (pWVar26.slots != null)) {
				this._tk_5__19 = pWVar26.slots._ZoneTicks_k__BackingField;
				pSVar16 = Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0.<PartA2>g__Enter_0(pWVar24,pWVar26.left,this._leftReach_5__18,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x1e;
				goto code_r0x029ee824;
			}
			break;
		case 0x1e:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && ((pWVar8 = pWVar26.slots, pWVar8 != 0x0 && (__this_05 != null)))) {
				pSVar12 = "no buzz: holding a gun in a FULL slot zone";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,pWVar8._ZoneTicks_k__BackingField == this._tk_5__19, "no buzz: holding a gun in a FULL slot zone",in_x3);
				pWVar24 = this.__8__1;
				if (((pWVar24 != null) && (pWVar26 = pWVar24.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					this._tk_5__19 = pWVar26.slots._ZoneTicks_k__BackingField;
					pSVar16 = Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0.<PartA2>g__Enter_0(pWVar24,pWVar26.left,this._rightReach_5__17,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x1f;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x1f:
			this.__1__state = -1;
			if ((((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) && (__this_05 != null)) {
				pSVar12 = "buzz: holding a gun, hand enters a FREE slot zone";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,pWVar8._ZoneTicks_k__BackingField == this._tk_5__19 + 1, "buzz: holding a gun, hand enters a FREE slot zone",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pWVar7 = pWVar26.left;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x20;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x20:
			this.__1__state = -1;
			if (this._gT_5__9 != null) {
				bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gT_5__9);
				if (bVar4) {
					if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
					pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,1);
					pWVar34 = this._gT_5__9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				}
				else {
					bVar4 = false;
				}
				if (__this_05 != null) {
					pSVar12 = "(Taiga stowed right)";
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(Taiga stowed right)",in_x3);
					if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
						pWVar7 = pWVar26.left;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,pSVar12);
						this.__2__current = pSVar16;
						func_0x026009b8(&this.__2__current,pSVar16);
						iVar20 = 0x21;
						goto code_r0x029ed1a8;
					}
				}
			}
			break;
		case 0x21:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar7 = pWVar26.left, pWVar7 == null)) break;
			pUVar39 = pWVar7._Held_k__BackingField;
			pWVar6 = this._gT_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			if (pUVar39 == null) {
		code_r0x029ebc1c:
				pUVar39 = 0x0;
			}
			else {
				bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar39.klass)._2).naturalAligment < bVar42) goto code_r0x029ebc1c;
				if (((pUVar39.klass)._2).typeHierarchy [(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar39 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar39,pWVar6);
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(drew the Taiga back)",in_x3);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					pWVar7 = pWVar26.left;
					UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,this._leftReach_5__18);
					pMVar19 = extraout_x1_24;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_25;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x22;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x22:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x23;
				goto code_r0x029ee824;
			}
			break;
		case 0x23:
			this.__1__state = -1;
			if ((this._gT_5__9 != null) && (__this_05 != null)) {
				pSVar12 = "(left slot full: the Taiga drops normally)";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,this._gT_5__9._IsStowed_k__BackingField == false, "(left slot full: the Taiga drops normally)",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pWVar7 = pWVar26.left;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x24;
					goto code_r0x029ed1a8;
				}
			}
			break;
		case 0x24:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar7 = pWVar26.left, pWVar7 == null)) break;
			pUVar39 = pWVar7._Held_k__BackingField;
			pWVar6 = this._gM_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			if (pUVar39 == null) {
		code_r0x029ebd68:
				pUVar39 = 0x0;
			}
			else {
				bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar39.klass)._2).naturalAligment < bVar42) goto code_r0x029ebd68;
				if (((pUVar39.klass)._2).typeHierarchy [(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar39 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar39,pWVar6);
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(drew the Marten: left slot empty, right slot empty)",in_x3);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					pWVar7 = pWVar26.left;
					UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,this._rightReach_5__17);
					pMVar19 = extraout_x1_26;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_27;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x25;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x25:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x26;
				goto code_r0x029ee824;
			}
			break;
		case 0x26:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
				pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,1);
				pWVar34 = this._gM_5__8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				if (__this_05 != null) {
					pSVar12 = "(Marten stowed right; left free)";
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(Marten stowed right; left free)",in_x3);
					if (this._s_5__2 != null) {
						pWVar24 = this.__8__1;
						local.x = this._s_5__2.slotZoneCenterBand * 0.5;
						this._c_5__20 = local.x;
						if (((pWVar24 != null) && (pWVar26 = pWVar24.r, pWVar26 != null)) && (pWVar26.slots != null)) {
							this._tk_5__19 = pWVar26.slots._ZoneTicks_k__BackingField;
							local.y = -0.05;
							local.z = -0.14;
							pSVar16 = Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0.<PartA2>g__Enter_0(pWVar24,pWVar26.right,local,pSVar12);
							this.__2__current = pSVar16;
							func_0x026009b8(&this.__2__current,pSVar16);
							iVar20 = 0x27;
							goto code_r0x029ee824;
						}
					}
				}
			}
			break;
		case 0x27:
			this.__1__state = -1;
			if ((((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) && (__this_05 != null)) {
				pSVar12 = "centre band: buzz holding a gun (own side full, other side free)";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,pWVar8._ZoneTicks_k__BackingField == this._tk_5__19 + 1, "centre band: buzz holding a gun (own side full, other side free)",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pWVar7 = pWVar26.right;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x28;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x28:
			this.__1__state = -1;
			if (this._gG_5__7 != null) {
				bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gG_5__7);
				if (bVar4) {
					if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
					pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,0);
					pWVar34 = this._gG_5__7;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				}
				else {
					bVar4 = false;
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"centre: right side full, hand just right of the centre line = Glock goes on the LEFT slot",in_x3);
					if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
						pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(__this_04,pWVar26.right,this._gT_5__9,in_x3);
						this.__2__current = pSVar16;
						func_0x026009b8(&this.__2__current,pSVar16);
						iVar20 = 0x29;
						goto code_r0x029ee824;
					}
				}
			}
			break;
		case 0x29:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
				pWVar7 = pWVar26.right;
				local_00.x = this._c_5__20;
				local_00.y = -0.05;
				local_00.z = -0.14;
				UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,local_00);
				pMVar19 = extraout_x1_14;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar19 = extraout_x1_15;
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x2a;
				goto code_r0x029ee824;
			}
			break;
		case 0x2a:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x2b;
				goto code_r0x029ee824;
			}
			break;
		case 0x2b:
			this.__1__state = -1;
			if ((this._gT_5__9 != null) && (__this_05 != null)) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,this._gT_5__9._IsStowed_k__BackingField == false, "centre: both full = normal drop",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(__this_02,pWVar26.left,this._gT_5__9,in_x3);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x2c;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x2c:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x2d;
				goto code_r0x029ee824;
			}
			break;
		case 0x2d:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar7 = pWVar26.right, pWVar7 != null)) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					pWVar7 = pWVar26.right;
					local_01.x = this._c_5__20;
					local_01.y = -0.05;
					local_01.z = -0.14;
					UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,local_01);
					pMVar19 = extraout_x1_16;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_17;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x2e;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x2e:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x2f;
				goto code_r0x029ed1a8;
			}
			break;
		case 0x2f:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar7 = pWVar26.right, pWVar7 == null)) break;
			pUVar39 = pWVar7._Held_k__BackingField;
			pWVar6 = this._gM_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			if (pUVar39 == null) {
		code_r0x029ec2d8:
				pUVar39 = 0x0;
			}
			else {
				bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar39.klass)._2).naturalAligment < bVar42) goto code_r0x029ec2d8;
				if (((pUVar39.klass)._2).typeHierarchy [(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar39 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar39,pWVar6);
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"centre draw: both full = the hand's own side (right: Marten)",in_x3);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					pWVar7 = pWVar26.left;
					local_05.x = -this._c_5__20;
					local_05.y = -0.05;
					local_05.z = -0.14;
					UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,local_05);
					pMVar19 = extraout_x1_28;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_29;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x30;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x30:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x31;
				goto code_r0x029ed1a8;
			}
			break;
		case 0x31:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar7 = pWVar26.left, pWVar7 == null)) break;
			pUVar39 = pWVar7._Held_k__BackingField;
			pWVar6 = this._gG_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			if (pUVar39 == null) {
		code_r0x029ec3a0:
				pUVar39 = 0x0;
			}
			else {
				bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar39.klass)._2).naturalAligment < bVar42) goto code_r0x029ec3a0;
				if (((pUVar39.klass)._2).typeHierarchy [(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar39 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar39,pWVar6);
			if (__this_05 != null) {
				pSVar12 = "(left hand, just left of the centre: own side = Glock)";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(left hand, just left of the centre: own side = Glock)",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pWVar7 = pWVar26.left;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x32;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x32:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
				pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,0);
				pWVar34 = this._gG_5__7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(Glock back on the left)",in_x3);
					if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
						pWVar7 = pWVar26.left;
						local_02.x = this._c_5__20;
						local_02.y = -0.05;
						local_02.z = -0.14;
						UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,local_02);
						pMVar19 = extraout_x1_18;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar19 = extraout_x1_19;
						}
						pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
						this.__2__current = pSVar16;
						func_0x026009b8(&this.__2__current,pSVar16);
						iVar20 = 0x33;
						goto code_r0x029ee824;
					}
				}
			}
			break;
		case 0x33:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x34;
				goto code_r0x029ed1a8;
			}
			break;
		case 0x34:
			this.__1__state = -1;
			if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar7 = pWVar26.left, pWVar7 == null)) break;
			pUVar39 = pWVar7._Held_k__BackingField;
			pWVar6 = this._gG_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,uVar18);
			}
			if (pUVar39 == null) {
		code_r0x029ec56c:
				pUVar39 = 0x0;
			}
			else {
				bVar42 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar39.klass)._2).naturalAligment < bVar42) goto code_r0x029ec56c;
				if (((pUVar39.klass)._2).typeHierarchy [(ulong)bVar42 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar39 = 0x0;
				}
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar39,pWVar6);
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"centre draw: own side (right) empty, only the left slot full = draws that one",in_x3);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					pWVar7 = pWVar26.left;
					local_06.z = -0.14;
					local_06.x = 0.22;
					local_06.y = -0.05;
					UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,local_06);
					pMVar19 = extraout_x1_30;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar19 = extraout_x1_31;
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x35;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x35:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x36;
				goto code_r0x029ee824;
			}
			break;
		case 0x36:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
				pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,1);
				pWVar34 = this._gG_5__7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(Glock on the right)",in_x3);
					if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
						pWVar7 = pWVar26.left;
						local_03.z = -0.14;
						local_03.x = -0.22;
						local_03.y = -0.05;
						UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar26.slots,local_03);
						pMVar19 = extraout_x1_20;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar19 = extraout_x1_21;
						}
						pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,pMVar19);
						this.__2__current = pSVar16;
						func_0x026009b8(&this.__2__current,pSVar16);
						iVar20 = 0x37;
						goto code_r0x029ee824;
					}
				}
			}
			break;
		case 0x37:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x38;
				goto code_r0x029ed1a8;
			}
			break;
		case 0x38:
			this.__1__state = -1;
			if ((((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar7 = pWVar26.left, pWVar7 != null)) && (__this_05 != null)) {
				pSVar12 = "outside the centre band: own side (left) empty = nothing drawn, even though the right slot is full";
				Wardraft_Dev_HolsterSelfTest.Check(__this_05, pWVar7._Held_k__BackingField == 0x0, "outside the centre band: own side (left) empty = nothing drawn, even though the right slot is full",in_x3);
				if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
					pWVar7 = pWVar26.left;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,false,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x39;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x39:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (__this_05 != null)) {
				pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(auVar48._0_8_,pWVar26.right,this._gM_5__8,in_x3);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x3a;
				goto code_r0x029ee824;
			}
			break;
		case 0x3a:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar26.slots != null)) {
				pSVar25 = this._reaches_5__10;
				this._throws0_5__21 = pWVar26.slots._HardThrows_k__BackingField;
				if (pSVar25 != null) {
					if ((int)pSVar25.Length == 0) goto code_r0x029eecb0;
					pWVar7 = pWVar26.right;
					fVar45 = pSVar25[0].Item2.x;
					fVar43 = pSVar25[0].Item2.y;
					fVar44 = pSVar25[0].Item2.z;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
					}
					throughLocal.y = fVar43;
					throughLocal.x = -fVar45;
					throughLocal.z = fVar44;
					pSVar16 = Wardraft_Dev_HolsterSelfTest.ReleaseMoving(pWVar26,pWVar7,throughLocal, (UnityEngine_Vector3_o)(ZEXT812(0xc04ccccd400ccccd) << 0x20), UnityEngine_Vector3.zeroVector,in_x2);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x3b;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x3b:
			pWVar6 = this._gM_5__8;
			this.__1__state = -1;
			if (pWVar6 == null) break;
			if (pWVar6._IsStowed_k__BackingField == false) {
				if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
				if (pWVar8._HardThrows_k__BackingField != this._throws0_5__21 + 1) goto code_r0x029eccd8;
				if (pWVar6.body == null) break;
				bVar4 = UnityEngine_Rigidbody.get_isKinematic(pWVar6.body);
				if (bVar4) {
					bVar4 = false;
				}
				else {
					if ((this._gM_5__8 == null) || (pUVar10 = this._gM_5__8.body, pUVar10 == null)) break;
					UVar46 = UnityEngine_Rigidbody.get_velocity(pUVar10);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = 1.5 < SQRT(UVar46.z * UVar46.z + UVar46.x * UVar46.x + UVar46.y * UVar46.y);
				}
			}
			else {
		code_r0x029eccd8:
				bVar4 = false;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSStack_98 = CONCAT44(pSStack_98._4_4_,0x407887f3);
			pIVar9 = func_0x02600b74(float_TypeInfo,&pSStack_98);
			if ((this._gM_5__8 != null) && (pUVar10 = this._gM_5__8.body, pUVar10 != null)) {
				UVar46 = UnityEngine_Rigidbody.get_velocity(pUVar10);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSStack_c8 =  CONCAT44(pSStack_c8._4_4_, SQRT(UVar46.z * UVar46.z + UVar46.x * UVar46.x + UVar46.y * UVar46.y));
				pIVar11 = func_0x02600b74(float_TypeInfo,&pSStack_c8);
				pMVar19 = 0x0;
				pSVar12 = System_String.Format("hard throw over the shoulder ({0:F1} m/s) through a FREE slot zone: thrown, not stowed (gun speed {1:F1} m/s)",pIVar9,pIVar11);
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,pSVar12,pMVar19);
					if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (__this_05 != null)) {
						pSVar16 = Wardraft_Dev_HolsterSelfTest.HoldGun(__this_03,pWVar26.right,this._gM_5__8,pMVar19);
						this.__2__current = pSVar16;
						func_0x026009b8(&this.__2__current,pSVar16);
						iVar20 = 0x3c;
						goto code_r0x029ee824;
					}
				}
			}
			break;
		case 0x3c:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pSVar25 = this._reaches_5__10, pSVar25 != null)) {
				if ((int)pSVar25.Length == 0) goto code_r0x029eecb0;
				pWVar7 = pWVar26.right;
				fVar45 = pSVar25[0].Item2.x;
				fVar43 = pSVar25[0].Item2.y;
				fVar44 = pSVar25[0].Item2.z;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				throughLocal_00.y = fVar43;
				throughLocal_00.x = -fVar45;
				throughLocal_00.z = fVar44;
				pSVar16 = Wardraft_Dev_HolsterSelfTest.ReleaseMoving(pWVar26,pWVar7,throughLocal_00, (UnityEngine_Vector3_o)(ZEXT812(0xbf4ccccd3e99999a) << 0x20), UnityEngine_Vector3.zeroVector,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x3d;
				goto code_r0x029ee824;
			}
			break;
		case 0x3d:
			this.__1__state = -1;
			if (this._gM_5__8 != null) {
				bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gM_5__8);
				if (bVar4) {
					if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
					pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,0);
					pWVar34 = this._gM_5__8;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				}
				else {
					bVar4 = false;
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"slow, deliberate reach (0.9 m/s): stowed",in_x3);
					if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pSVar25 = this._reaches_5__10, pSVar25 != null)) {
						if ((int)pSVar25.Length == 0) goto code_r0x029eecb0;
						pWVar7 = pWVar26.right;
						pWVar8 = pWVar26.slots;
						fVar45 = pSVar25[0].Item2.x;
						fVar43 = pSVar25[0].Item2.y;
						fVar44 = pSVar25[0].Item2.z;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pWVar8 != null) {
							local_04.x = -fVar45;
							local_04.y = fVar43;
							local_04.z = fVar44;
							UVar46 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar8,local_04);
							pSVar16 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar7,UVar46,method_00);
							this.__2__current = pSVar16;
							func_0x026009b8(&this.__2__current,pSVar16);
							iVar20 = 0x3e;
							goto code_r0x029ee824;
						}
					}
				}
			}
			break;
		case 0x3e:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) {
				pWVar7 = pWVar26.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,uVar18);
				}
				pSVar16 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar7,true,in_x2);
				this.__2__current = pSVar16;
				func_0x026009b8(&this.__2__current,pSVar16);
				iVar20 = 0x3f;
				goto code_r0x029ed1a8;
			}
			break;
		case 0x3f:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pUVar15 = pWVar26.root, pUVar15 != null)) {
				UVar46 = UnityEngine_Transform.get_position(pUVar15);
				pWVar24 = this.__8__1;
				(this._home_5__22).x = UVar46.x;
				(this._home_5__22).y = UVar46.y;
				(this._home_5__22).z = UVar46.z;
				if (((pWVar24 != null) && (pWVar26 = pWVar24.r, pWVar26 != null)) && (pSVar25 = this._reaches_5__10, pSVar25 != null)) {
					if ((int)pSVar25.Length == 0) goto code_r0x029eecb0;
					pWVar7 = pWVar26.right;
					fVar45 = pSVar25[0].Item2.x;
					fVar43 = pSVar25[0].Item2.y;
					fVar44 = pSVar25[0].Item2.z;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					throughLocal_01.x = -fVar45;
					UVar46.z = 3.0;
					UVar46.x = 6.0;
					UVar46.y = 1.5;
					throughLocal_01.y = fVar43;
					throughLocal_01.z = fVar44;
					pSVar16 = Wardraft_Dev_HolsterSelfTest.ReleaseMoving(pWVar26,pWVar7,throughLocal_01, (UnityEngine_Vector3_o)(ZEXT812(0xbf19999a3e4ccccd) << 0x20),UVar46, in_x2);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x40;
					goto code_r0x029ee824;
				}
			}
			break;
		case 0x40:
			this.__1__state = -1;
			if (this._gM_5__8 != null) {
				bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gM_5__8);
				if (bVar4) {
					if (((this.__8__1 == null) || (pWVar26 = this.__8__1.r, pWVar26 == null)) || (pWVar8 = pWVar26.slots, pWVar8 == null)) break;
					pWVar6 = Wardraft_Holster_GunSlots.Slot(pWVar8,0);
					pWVar34 = this._gM_5__8;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Equality(pWVar6,pWVar34);
				}
				else {
					bVar4 = false;
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"player flying at 7 m/s (gtag), hand slow relative to the head: still stowed",in_x3);
					if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pUVar15 = pWVar26.root, pUVar15 != null)) {
						UnityEngine_Transform.set_position(pUVar15,this._home_5__22);
						pMVar19 = extraout_x1_22;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar19 = extraout_x1_23;
						}
						pSVar16 = Wardraft_Dev_HolsterSelfTest.Frames(8,pMVar19);
						this.__2__current = pSVar16;
						func_0x026009b8(&this.__2__current,pSVar16);
						iVar20 = 0x41;
						goto code_r0x029ee824;
					}
				}
			}
			break;
		case 0x41:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar7 = pWVar26.left, pWVar7 != null)) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
				if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar7 = pWVar26.right, pWVar7 != null)) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
					if (((this.__8__1 != null) && (pWVar26 = this.__8__1.r, pWVar26 != null)) && (pWVar8 = pWVar26.slots, pWVar8 != null)) {
						Wardraft_Holster_GunSlots.DropAll(pWVar8);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar20 = 0x42;
						goto code_r0x029ee824;
					}
				}
			}
			break;
		case 0x42:
			this.__1__state = -1;
			return false;
		}
		code_r0x029eecac:
		ThrowNullReferenceException();
		code_r0x029ee8a4:
		pSVar25 = this.__7__wrap25;
		if (pSVar25 == null) goto code_r0x029eecac;
		uVar2 = (uint)pSVar25.Length;
		if ((int)uVar2 <= (int)uVar29) {
			this.__7__wrap25 = 0x0;
			func_0x026009b8(&this.__7__wrap25,0);
			if (this._never_5__14 == null) goto code_r0x029eecac;
			iVar20 = (int)this._never_5__14.Length;
			iVar30 = iVar20 * 4;
			if (this._neverOk_5__15 == iVar20 * 4) {
				bVar4 = this._emptyOk_5__16 == iVar30;
			}
			else {
				bVar4 = false;
			}
			pSVar13 = func_0x02600adc(object___TypeInfo,4);
			pSStack_98 = CONCAT44(pSStack_98._4_4_,this._neverOk_5__15);
			pIVar9 = func_0x02600b74(int_TypeInfo,&pSStack_98);
			if (pSVar13 == null) goto code_r0x029eecac;
			if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
			if ((int)pSVar13.Length == 0) goto code_r0x029eecb0;
			pSVar13[0] = pIVar9;
			func_0x026009b8(pSVar13.m_Items,pIVar9);
			pSStack_c8 = CONCAT44(pSStack_c8._4_4_,iVar30);
			pIVar9 = func_0x02600b74(int_TypeInfo,&pSStack_c8);
			if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
			if ((uint)pSVar13.Length < 2) goto code_r0x029eecb0;
			pSVar13[1] = pIVar9;
			func_0x026009b8(pSVar13.m_Items + 1,pIVar9);
			pSStack_f8 = CONCAT44(pSStack_f8._4_4_,this._emptyOk_5__16);
			pIVar9 = func_0x02600b74(int_TypeInfo,&pSStack_f8);
			if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
			if ((uint)pSVar13.Length < 3) goto code_r0x029eecb0;
			pSVar13[2] = pIVar9;
			func_0x026009b8(pSVar13.m_Items + 2,pIVar9);
			pSStack_128 = CONCAT44(pSStack_128._4_4_,iVar30);
			pIVar9 = func_0x02600b74(int_TypeInfo,&pSStack_128);
			if ((pIVar9 != null) && (lVar14 = func_0x02600b70(pIVar9,(((pSVar13.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x029eecb4;
			if ((uint)pSVar13.Length < 4) goto code_r0x029eecb0;
			pSVar13[3] = pIVar9;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar9);
			pSVar12 = System_String.Format("hands in front / at the sides / low never stow, draw or buzz: gun {0}/{1}, empty {2}/{3}",pSVar13);
			pSVar35 = this._failed_5__13;
			if (pSVar35 == null) goto code_r0x029eecac;
			pSVar41 = "";
			if (0 < pSVar35._size) {
				pSVar41 = System_String.Join("\n        ", pSVar35);
				pSVar41 = System_String.Concat("\n        ",pSVar41);
			}
			pSVar12 = System_String.Concat(pSVar12,pSVar41);
			if (__this_05 == null) goto code_r0x029eecac;
			Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,pSVar12,in_x3);
			if (this._gG_5__7 == null) goto code_r0x029eecac;
			bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gG_5__7);
			if (bVar4) {
				if (this._gM_5__8 == null) goto code_r0x029eecac;
				bVar4 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gM_5__8);
			}
			else {
				bVar4 = false;
			}
			pSVar12 = "(both guns still on the back)";
			Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar4,"(both guns still on the back)",in_x3);
			pSVar25 = this._reaches_5__10;
			if (pSVar25 != null) {
				if ((int)pSVar25.Length == 0) goto code_r0x029eecb0;
				fVar43 = pSVar25[0].Item2.x;
				fVar44 = pSVar25[0].Item2.y;
				(this._rightReach_5__17).z = pSVar25[0].Item2.z;
				(this._rightReach_5__17).x = fVar43;
				(this._rightReach_5__17).y = fVar44;
				if ((int)pSVar25.Length == 0) goto code_r0x029eecb0;
				fVar45 = pSVar25[0].Item2.x;
				fVar43 = pSVar25[0].Item2.y;
				fVar44 = pSVar25[0].Item2.z;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar24 = this.__8__1;
				(this._leftReach_5__18).x = -fVar45;
				(this._leftReach_5__18).y = fVar43;
				(this._leftReach_5__18).z = fVar44;
				if (((pWVar24 != null) && (pWVar26 = pWVar24.r, pWVar26 != null)) && (pWVar26.slots != null)) {
					this._tk_5__19 = pWVar26.slots._ZoneTicks_k__BackingField;
					pSVar16 = Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass42_0.<PartA2>g__Enter_0(pWVar24,pWVar26.right,this._rightReach_5__17,pSVar12);
					this.__2__current = pSVar16;
					func_0x026009b8(&this.__2__current,pSVar16);
					iVar20 = 0x19;
					goto code_r0x029ee824;
				}
			}
			goto code_r0x029eecac;
		}
		if (uVar2 <= uVar29) goto code_r0x029eecb0;
		fVar43 = pSVar25[(int)uVar29].Item2.x;
		fVar44 = pSVar25[(int)uVar29].Item2.y;
		pSVar12 = pSVar25[(int)uVar29].Item1;
		*(undefined8 *)&(this._reach_5__28).Item2.z = *(undefined8 *)&pSVar25[(int)uVar29].Item2.z;
		(this._reach_5__28).Item2.x = fVar43;
		(this._reach_5__28).Item2.y = fVar44;
		(this._reach_5__28).Item1 = pSVar12;
		func_0x026009b8(&this._reach_5__28,0);
		iVar20 = 0;
		this.__7__wrap26 = 0;
		code_r0x029ee888:
		if (iVar20 < 2) {
			iVar20 = 0;
			this._side_5__29 = 0;
			goto code_r0x029ee8fc;
		}
		iVar20 = this.__7__wrap23;
		(this._reach_5__28).Item1 = 0x0;
		(this._reach_5__28).Item2.x = 0.0;
		(this._reach_5__28).Item2.y = 0.0;
		*(undefined8 *)&(this._reach_5__28).Item2.z = 0;
		uVar29 = iVar20 + 1;
		this.__7__wrap23 = uVar29;
		goto code_r0x029ee8a4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<PartA2>d__42_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<PartA>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1135
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HolsterSelfTest <>4__this; // 0x20
	private HolsterSelfTest.<>c__DisplayClass40_0 <>8__1; // 0x28
	private HolsterSelfTest.Rig <r>5__2; // 0x30
	private NetworkedGrabbable <glock>5__3; // 0x38
	private NetworkedGrabbable <marten>5__4; // 0x40
	private NetworkedGrabbable <harrow>5__5; // 0x48
	private Grabbable <gG>5__6; // 0x50
	private Grabbable <gM>5__7; // 0x58
	private HolsterSelfTest.GunState <before>5__8; // 0x60
	private int <ticks0>5__9; // 0x78
	private int <sounds0>5__10; // 0x7C
	private int <hidden>5__11; // 0x80
	private Vector3 <rel0>5__12; // 0x84
	private Gun <mg>5__13; // 0x90
	private HolsterSelfTest.GunState <mBefore>5__14; // 0x98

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
		Il2CppType *handle;
		bool bVar2;
		bool bVar3;
		byte bVar4;
		uint uVar5;
		int iVar6;
		System_Collections_Generic_List_HolsterSelfTest_Rig__o *__this_00;
		System_Collections_IEnumerator_o *pSVar7;
		UnityEngine_Rigidbody_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		ulong uVar10;
		Wardraft_Network_Items_ItemNetwork_o *pWVar11;
		System_Object_array *args;
		long lVar12;
		Il2CppObject *pIVar13;
		Wardraft_Player_PlayerModelRig_o *pWVar14;
		UnityEngine_Transform_o *pUVar15;
		System_Type_o *__this_01;
		System_Reflection_MethodInfo_o *left;
		Il2CppObject *pIVar16;
		UnityEngine_Camera_o *__this_02;
		UnityEngine_Component_o *__this_03;
		UnityEngine_GameObject_o *__this_04;
		Wardraft_Weapons_Magazine_o *pWVar17;
		System_String_o *pSVar18;
		Wardraft_Holster_GunSlots_o *pWVar19;
		undefined8 uVar20;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *pMVar21;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *extraout_x1_28;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_29;
		MethodInfo *extraout_x1_30;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_31;
		MethodInfo *extraout_x1_32;
		MethodInfo *extraout_x1_33;
		MethodInfo *extraout_x1_34;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *extraout_x1_35;
		MethodInfo *in_x2;
		MethodInfo *pMVar22;
		MethodInfo *in_x3;
		MethodInfo *in_x5;
		Wardraft_Dev_HolsterSelfTest_Rig_array *pWVar23;
		UnityEngine_Vector3_StaticFields *pUVar24;
		Wardraft_Dev_HolsterSelfTest_Rig_o *pWVar25;
		Wardraft_Network_Items_NetworkedGun_o *pWVar26;
		Wardraft_Weapons_MagazineWell_o *pWVar27;
		System_String_o **ppSVar28;
		Wardraft_Dev_HolsterSelfTest_o *__this_05;
		Wardraft_Interaction_HandGrabber_o *pWVar29;
		Wardraft_Weapons_Gun_o **ppWVar30;
		Wardraft_Interaction_Grabbable_o **ppWVar31;
		Wardraft_Dev_HolsterSelfTest___c__DisplayClass40_0_o *pWVar32;
		Wardraft_Dev_HolsterSelfTest_Rig_o **ppWVar33;
		Wardraft_Interaction_Grabbable_o *pWVar34;
		Wardraft_Interaction_Grabbable_o *pWVar35;
		Wardraft_Combat_LocalPlayerLife_o *x;
		Wardraft_Weapons_FireSelector_o *pWVar36;
		Wardraft_Weapons_Gun_o *pWVar37;
		UnityEngine_Object_o *pUVar38;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o at_00;
		UnityEngine_Vector3_o at_01;
		UnityEngine_Vector3_o at_02;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Quaternion_o value;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_220;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_208;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_1f0;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_1d0;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_1b8;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_1a0;
		float fStack_184;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_180;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_168;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_150;
		float fStack_138;
		float fStack_134;
		Wardraft_Dev_HolsterSelfTest_GunState_o WStack_130;
		float fStack_114;
		Wardraft_Holster_StowLayout_Placement_o WStack_110;
		Wardraft_Holster_StowLayout_Placement_o WStack_d0;
		undefined8 uStack_48;

		uStack_48 = 0;
		WStack_d0.max.z = 0.0;
		WStack_110.max.z = 0.0;
		WStack_d0.rotation.w = 0.0;
		WStack_d0.min.x = 0.0;
		WStack_d0.rotation.y = 0.0;
		WStack_d0.rotation.z = 0.0;
		WStack_d0.max.x = 0.0;
		WStack_d0.max.y = 0.0;
		WStack_d0.min.y = 0.0;
		WStack_d0.min.z = 0.0;
		WStack_d0.position.z = 0.0;
		WStack_d0.rotation.x = 0.0;
		WStack_d0.position.x = 0.0;
		WStack_d0.position.y = 0.0;
		WStack_110.rotation.w = 0.0;
		WStack_110.min.x = 0.0;
		WStack_110.rotation.y = 0.0;
		WStack_110.rotation.z = 0.0;
		WStack_110.max.x = 0.0;
		WStack_110.max.y = 0.0;
		WStack_110.min.y = 0.0;
		WStack_110.min.z = 0.0;
		WStack_110.position.z = 0.0;
		WStack_110.rotation.x = 0.0;
		WStack_110.position.x = 0.0;
		WStack_110.position.y = 0.0;
		fStack_114 = 0.0;
		if (0x24 < (uint)this.__1__state) {
			return false;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_05 != null) && (__this_05.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_05.report,"A. Back slots: stow / draw (real hands, simulated grip)");
				pWVar32 = &this.__8__1;
				pWVar32.net = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
				func_0x026009b8(pWVar32);
				if (pWVar32.net == null) {
					ppSVar28 = &"scene has an ItemNetwork";
					goto code_r0x029f0e0c;
				}
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				at.z = 7000.0;
				at.x = 7000.0;
				at.y = 300.0;
				pWVar25 = Wardraft_Dev_HolsterSelfTest.MakeRig("Local",at,true,true,in_x3);
				ppWVar33 = &this._r_5__2;
				*ppWVar33 = pWVar25;
				func_0x026009b8(ppWVar33,pWVar25);
				pMVar22 = Method_System_Collections_Generic_List<HolsterSelfTest_Rig>_Add__;
				__this_00 = __this_05.rigs;
				if (__this_00 != null) {
					pWVar25 = *ppWVar33;
					pWVar23 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pWVar23 != null) {
						uVar5 = __this_00._size;
						if (uVar5 < (uint)pWVar23.Length) {
							__this_00._size = uVar5 + 1;
							pWVar23[(int)uVar5] = pWVar25;
							func_0x026009b8(pWVar23.m_Items + (int)uVar5);
							pMVar22 = extraout_x1_00;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_00, pWVar25, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70));
							pMVar22 = extraout_x1_35;
						}
						pSVar7 = Wardraft_Dev_HolsterSelfTest.Frames(3,pMVar22);
						this.__2__current = pSVar7;
						func_0x026009b8(&this.__2__current,pSVar7);
						this.__1__state = 1;
						return true;
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((this._r_5__2 != null) && (pUVar9 = this._r_5__2.root, pUVar9 != null)) {
				UVar48 = UnityEngine_Transform.get_position(pUVar9);
				if (__this_05 != null) {
					fVar42 = UVar48.x + 0.0;
					fVar43 = UVar48.y + 1.2;
					fVar45 = UVar48.z + 0.6;
					at_00.y = fVar43;
					at_00.x = fVar42;
					at_00.z = fVar45;
					pWVar39 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_05,(this.__8__1).net,"Glock", "GlockMag",at_00,-1,in_x5);
					this._glock_5__3 = pWVar39;
					func_0x026009b8();
					pWVar11 = (this.__8__1).net;
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					at_01.x = fVar42 + (pUVar24.rightVector).x * 0.4;
					at_01.y = fVar43 + (pUVar24.rightVector).y * 0.4;
					at_01.z = fVar45 + (pUVar24.rightVector).z * 0.4;
					pWVar39 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_05,pWVar11,"MartenC5","MartenC5Mag",at_01,-1, in_x5);
					this._marten_5__4 = pWVar39;
					func_0x026009b8(&this._marten_5__4);
					pWVar11 = (this.__8__1).net;
					pUVar24 = UnityEngine_Vector3_TypeInfo.static_fields;
					at_02.x = fVar42 + (pUVar24.leftVector).x * 0.4;
					at_02.y = fVar43 + (pUVar24.leftVector).y * 0.4;
					at_02.z = fVar45 + (pUVar24.leftVector).z * 0.4;
					pWVar39 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_05,pWVar11,"Harrow12",0x0,at_02,-1,in_x5);
					this._harrow_5__5 = pWVar39;
					func_0x026009b8();
					pMVar22 = extraout_x1_01;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar22 = extraout_x1_02;
					}
					pSVar7 = Wardraft_Dev_HolsterSelfTest.Frames(2,pMVar22);
					this.__2__current = pSVar7;
					func_0x026009b8(&this.__2__current,pSVar7);
					this.__1__state = 2;
					return true;
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			pWVar39 = this._glock_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar39,null);
			if (!bVar2) {
				pWVar39 = this._marten_5__4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar39,null);
				if (!bVar2) {
					pWVar39 = this._harrow_5__5;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar22 = 0x0;
					bVar2 = UnityEngine_Object.op_Equality(pWVar39,null);
					if (!bVar2) {
						if (this._glock_5__3 != null) {
							ppWVar31 = &this._gG_5__6;
							*ppWVar31 = this._glock_5__3._Grabbable_k__BackingField;
							func_0x026009b8(ppWVar31);
							if (this._marten_5__4 != null) {
								this._gM_5__7 = this._marten_5__4._Grabbable_k__BackingField;
								func_0x026009b8(&this._gM_5__7);
								if (this._r_5__2 != null) {
									pWVar29 = this._r_5__2.right;
									pWVar35 = *ppWVar31;
									if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar7 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar29,pWVar35,pMVar22);
									this.__2__current = pSVar7;
									func_0x026009b8(&this.__2__current,pSVar7);
									iVar6 = 3;
									goto code_r0x029f17d0;
								}
							}
						}
						break;
					}
				}
			}
			if (__this_05 != null) {
				ppSVar28 = &"spawned the test guns";
		code_r0x029f0e0c:
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,false,*ppSVar28,in_x3);
				return false;
			}
			break;
		case 3:
			this.__1__state = -1;
			if ((((this._glock_5__3 != null) && (pWVar26 = this._glock_5__3._Gun_k__BackingField, pWVar26 != null)) && (pWVar37 = pWVar26.gun, pWVar37 != null)) && ((pWVar27 = pWVar37.magazineWell, pWVar27 != 0x0 && (pWVar17 = pWVar27._Current_k__BackingField, pWVar17 != null)))) {
				Wardraft_Weapons_Magazine.SetRounds(pWVar17,7);
				if ((this._glock_5__3 != null) && (pWVar26 = this._glock_5__3._Gun_k__BackingField, pWVar26 != null)) {
					pWVar37 = pWVar26.gun;
					pMVar22 = extraout_x1_03;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar22 = extraout_x1_04;
					}
					Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_130,pWVar37,pMVar22);
					(this._before_5__8).selector = WStack_130.selector;
					*(undefined4 *)&(this._before_5__8).field_0x14 = WStack_130._20_4_;
					(this._before_5__8).rounds = WStack_130.rounds;
					(this._before_5__8).chambered = WStack_130.chambered;
					(this._before_5__8).locked = WStack_130.locked;
					*(undefined2 *)&(this._before_5__8).field_0xe = WStack_130._14_2_;
					(this._before_5__8).mag = WStack_130.mag;
					func_0x026009b8(&this._before_5__8,0);
					pWVar25 = this._r_5__2;
					if ((pWVar25 != null) && (pWVar19 = pWVar25.slots, pWVar19 != null)) {
						this._ticks0_5__9 = pWVar19._ZoneTicks_k__BackingField;
						pWVar29 = pWVar25.right;
						UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar19,1);
						pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,method_00);
						this.__2__current = pSVar7;
						func_0x026009b8(&this.__2__current,pSVar7);
						iVar6 = 4;
						goto code_r0x029eff1c;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this._r_5__2 != null) && (pWVar19 = this._r_5__2.slots, pWVar19 != null)) {
				iVar6 = pWVar19._ZoneTicks_k__BackingField;
				iVar1 = this._ticks0_5__9;
				WStack_130.mag = CONCAT44(WStack_130.mag._4_4_,iVar6 - iVar1);
				pIVar16 = func_0x02600b74(int_TypeInfo,&WStack_130);
				pSVar18 = System_String.Format("clear haptic buzz when the gun hand enters a free slot zone ({0})",pIVar16);
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,iVar1 < iVar6,pSVar18,in_x3);
					pWVar25 = this._r_5__2;
					if ((pWVar25 != null) && (pWVar25.slots != null)) {
						this._sounds0_5__10 = pWVar25.slots._SoundsPlayed_k__BackingField;
						pWVar29 = pWVar25.right;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,pSVar18);
						this.__2__current = pSVar7;
						func_0x026009b8(&this.__2__current,pSVar7);
						iVar6 = 5;
						goto code_r0x029f17d0;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((this._r_5__2 == null) || (pWVar29 = this._r_5__2.right, pWVar29 == null)) break;
			if (pWVar29._Held_k__BackingField == null) {
				if (this._gG_5__6 == null) break;
				bVar2 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gG_5__6);
				if (!bVar2) goto code_r0x029f01c4;
				if ((this._r_5__2 == null) || (pWVar19 = this._r_5__2.slots, pWVar19 == null)) break;
				pWVar35 = Wardraft_Holster_GunSlots.Slot(pWVar19,1);
				pWVar34 = this._gG_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar35,pWVar34);
			}
			else {
		code_r0x029f01c4:
				bVar2 = false;
			}
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"release over the right shoulder: Glock stowed on the right slot",in_x3);
				if ((this._r_5__2 != null) && (pWVar19 = this._r_5__2.slots, pWVar19 != null)) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,pWVar19._SoundsPlayed_k__BackingField == this._sounds0_5__10 + 1, "stow: holster sound played at the shoulder",in_x3);
					pWVar35 = this._gG_5__6;
					pMVar22 = extraout_x1_19;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar22 = extraout_x1_20;
					}
					bVar2 = Wardraft_Dev_HolsterSelfTest.AnyColliderOn(pWVar35,pMVar22);
					if (bVar2) {
						bVar2 = false;
					}
					else {
						if ((this._gG_5__6 == null) || (pUVar8 = this._gG_5__6.body, pUVar8 == null)) break;
						bVar2 = UnityEngine_Rigidbody.get_isKinematic(pUVar8);
					}
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"stowed: every collider off, kinematic (no physics)",in_x3);
					if ((this._r_5__2 != null) && (this._gG_5__6 != null)) {
						pMVar22 = 0x0;
						bVar2 = Wardraft_Interaction_Grabbable.TryGetGrabDistance(this._gG_5__6,this._r_5__2.left,&fStack_114);
						pSVar18 = "stowed: can't be grabbed like a loose item";
						Wardraft_Dev_HolsterSelfTest.Check(__this_05,(bool)(~bVar2 & 1),"stowed: can't be grabbed like a loose item",pMVar22);
						iVar6 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
						this._hidden_5__11 = iVar6;
						pWVar35 = this._gG_5__6;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = Wardraft_Dev_HolsterSelfTest.AllRenderersOnLayer(pWVar35,iVar6,pSVar18);
						Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"stowed: hidden from your own camera (FirstPersonHidden layer)",pMVar22);
						__this_02 = UnityEngine_Camera.get_main();
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(__this_02,null);
						if (bVar2) {
							bVar2 = true;
						}
						else {
							if (__this_02 == null) break;
							uVar5 = UnityEngine_Camera.get_cullingMask(__this_02);
							bVar2 = (uVar5 >> (ulong)(this._hidden_5__11 & 0x1f) & 1) == 0;
						}
						Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"the local camera doesn't render the FirstPersonHidden layer",pMVar22);
						pWVar25 = this._r_5__2;
						pWVar35 = this._gG_5__6;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar43 = Wardraft_Dev_HolsterSelfTest.MaxBodyZ(pWVar25,pWVar35,(float *)((long)&uStack_48 + 4),pMVar22);
						fVar42 = uStack_48._4_4_;
						fStack_134 = fVar43;
						pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_134);
						fStack_138 = fVar42;
						pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_138);
						pMVar22 = 0x0;
						pSVar18 = System_String.Format("slung fully behind the back: front-most point z {0:F3} (back surface -0.107), nearest to the torso axis {1:F3} m",pIVar16,pIVar13);
						Wardraft_Dev_HolsterSelfTest.Check(__this_05,fVar43 < -0.107 && 0.107 < fVar42,pSVar18,pMVar22);
						WStack_130.selector = (this._before_5__8).selector;
						WStack_130._20_4_ = *(undefined4 *)&(this._before_5__8).field_0x14;
						WStack_130.rounds = (this._before_5__8).rounds;
						WStack_130.chambered = (this._before_5__8).chambered;
						WStack_130.locked = (this._before_5__8).locked;
						WStack_130._14_2_ = *(undefined2 *)&(this._before_5__8).field_0xe;
						WStack_130.mag = (this._before_5__8).mag;
						if ((this._glock_5__3 != null) && (pWVar26 = this._glock_5__3._Gun_k__BackingField, pWVar26 != null)) {
							pWVar37 = pWVar26.gun;
							pMVar21 = extraout_x1_21;
							if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar21 = extraout_x1_22;
							}
							Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_168,pWVar37,pMVar21);
							WStack_150.rounds = WStack_130.rounds;
							WStack_150.chambered = WStack_130.chambered;
							WStack_150.locked = WStack_130.locked;
							WStack_150._14_2_ = WStack_130._14_2_;
							WStack_150.mag = WStack_130.mag;
							WStack_150.selector = WStack_130.selector;
							WStack_150._20_4_ = WStack_130._20_4_;
							bVar2 = Wardraft_Dev_HolsterSelfTest.Same(&WStack_150,&WStack_168,pSVar18);
							if ((this._glock_5__3 != null) && (pWVar26 = this._glock_5__3._Gun_k__BackingField, pWVar26 != null)) {
								Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_180,pWVar26.gun,method_01);
								pSVar18 = Wardraft_Dev_HolsterSelfTest.Str(&WStack_180,method_02);
								pSVar18 = System_String.Concat("state unchanged while stowed: ",pSVar18);
								Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,pSVar18,pMVar22);
								if ((this._r_5__2 != null) && (pWVar14 = this._r_5__2.rig, pWVar14 != null)) {
									pUVar9 = UnityEngine_Component.get_transform(pWVar14);
									if (((this._gG_5__6 != null) && (pUVar15 = UnityEngine_Component.get_transform(this._gG_5__6), pUVar15 != null)) && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)) {
										UVar48 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar48);
										pWVar25 = this._r_5__2;
										(this._rel0_5__12).x = UVar48.x;
										(this._rel0_5__12).y = UVar48.y;
										(this._rel0_5__12).z = UVar48.z;
										if ((pWVar25 != null) && (pUVar9 = pWVar25.head, pUVar9 != null)) {
											UVar48 = UnityEngine_Transform.get_position(pUVar9);
											UVar49.x = UVar48.x + 0.5;
											UVar49.y = UVar48.y + 0.2;
											UVar49.z = UVar48.z + -0.3;
											UnityEngine_Transform.set_position(pUVar9,UVar49);
											if (this._r_5__2 != null) {
												pUVar9 = this._r_5__2.head;
												value = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f9c61aa) << 0x20));
												if (pUVar9 != null) {
													UnityEngine_Transform.set_rotation(pUVar9,value);
													pIVar16 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar16,1.2);
													this.__2__current = pIVar16;
													func_0x026009b8(&this.__2__current,pIVar16);
													iVar6 = 6;
													goto code_r0x029f17d0;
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
		case 6:
			this.__1__state = -1;
			if ((this._r_5__2 != null) && (pWVar14 = this._r_5__2.rig, pWVar14 != null)) {
				pUVar9 = UnityEngine_Component.get_transform(pWVar14);
				if ((this._gG_5__6 != null) && ((pUVar15 = UnityEngine_Component.get_transform(this._gG_5__6), pUVar15 != 0x0 && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)))) {
					UVar48 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar48);
					fVar42 = (this._rel0_5__12).x;
					fVar43 = (this._rel0_5__12).y;
					fVar45 = (this._rel0_5__12).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						bVar2 = cRam0000000005e09132 == '\0';
					}
					else {
						bVar2 = false;
					}
					fVar46 = (this._rel0_5__12).x;
					fVar47 = (this._rel0_5__12).y;
					fVar44 = (this._rel0_5__12).z;
					if (bVar2) {
						func_0x02600a0c(&System_Math_TypeInfo);
						cRam0000000005e09132 = '\x01';
					}
					fVar46 = fVar46 - UVar48.x;
					fVar47 = fVar47 - UVar48.y;
					fVar44 = fVar44 - UVar48.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					WStack_130.mag =  CONCAT44(WStack_130.mag._4_4_, SQRT(fVar44 * fVar44 + fVar46 * fVar46 + fVar47 * fVar47) * 1000.0);
					pIVar16 = func_0x02600b74(float_TypeInfo,&WStack_130);
					pSVar18 = System_String.Format("follows the torso when the player moves / turns (drift {0:F2} mm)",pIVar16);
					if (__this_05 != null) {
						fVar42 = fVar42 - UVar48.x;
						fVar43 = fVar43 - UVar48.y;
						fVar45 = fVar45 - UVar48.z;
						Wardraft_Dev_HolsterSelfTest.Check(__this_05,SQRT(fVar45 * fVar45 + fVar42 * fVar42 + fVar43 * fVar43) < 0.001, pSVar18,in_x3);
						if ((this._r_5__2 != null) && (pUVar9 = this._r_5__2.head, pUVar9 != null)) {
							UnityEngine_Transform.set_localPosition(pUVar9,(UnityEngine_Vector3_o)(ZEXT412(0x3fcccccd) << 0x20));
							if (this._r_5__2 != null) {
								pUVar9 = this._r_5__2.head;
								if (pUVar9 != null) {
									UnityEngine_Transform.set_rotation(pUVar9,UnityEngine_Quaternion.identityQuaternion);
									pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar16,1.2);
									this.__2__current = pIVar16;
									func_0x026009b8(&this.__2__current,pIVar16);
									iVar6 = 7;
									goto code_r0x029f17d0;
								}
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if ((this._r_5__2 != null) && (pWVar29 = this._r_5__2.right, pWVar29 != null)) {
				pUVar9 = UnityEngine_Component.get_transform(pWVar29);
				if ((this._gM_5__7 != null) && ((pUVar15 = this._gM_5__7.snapPoint, pUVar15 != 0x0 && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)))) {
					UnityEngine_Transform.set_position(pUVar9,UVar48);
					if (this._r_5__2 != null) {
						pWVar29 = this._r_5__2.right;
						pWVar35 = this._gM_5__7;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar7 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar29,pWVar35,in_x2);
						this.__2__current = pSVar7;
						func_0x026009b8(&this.__2__current,pSVar7);
						iVar6 = 8;
						goto code_r0x029f17d0;
					}
				}
			}
			break;
		case 8:
			pWVar25 = this._r_5__2;
			this.__1__state = -1;
			if ((pWVar25 != null) && (pWVar25.slots != null)) {
				pWVar29 = pWVar25.right;
				UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,1);
				pMVar22 = extraout_x1_05;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_06;
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,pMVar22);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 9;
				goto code_r0x029f17d0;
			}
			break;
		case 9:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 10;
				goto code_r0x029f17d0;
			}
			break;
		case 10:
			pWVar35 = this._gM_5__7;
			this.__1__state = -1;
			if (pWVar35 != null) {
				if ((pWVar35._IsStowed_k__BackingField != false) || (bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar35), bVar2)) {
					bVar2 = false;
				}
				else {
					if ((this._r_5__2 == null) || (pWVar19 = this._r_5__2.slots, pWVar19 == null)) break;
					pWVar35 = Wardraft_Holster_GunSlots.Slot(pWVar19,1);
					pWVar34 = this._gG_5__6;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar35,pWVar34);
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"occupied right slot: the Marten drops normally (Glock stays)",in_x3);
					if ((this._gM_5__7 != null) && (pUVar8 = this._gM_5__7.body, pUVar8 != null)) {
						pMVar22 = 0x0;
						UnityEngine_Rigidbody.set_isKinematic(pUVar8,true);
						if ((this._r_5__2 != null) && (pWVar29 = this._r_5__2.right, pWVar29 != null)) {
							pUVar9 = UnityEngine_Component.get_transform(pWVar29);
							if (((this._gM_5__7 != null) && (pUVar15 = this._gM_5__7.snapPoint, pUVar15 != null)) && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)) {
								UnityEngine_Transform.set_position(pUVar9,UVar48);
								if (this._r_5__2 != null) {
									pWVar29 = this._r_5__2.right;
									pWVar35 = this._gM_5__7;
									if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar7 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar29,pWVar35,pMVar22);
									this.__2__current = pSVar7;
									func_0x026009b8(&this.__2__current,pSVar7);
									iVar6 = 0xb;
									goto code_r0x029f17d0;
								}
							}
						}
					}
				}
			}
			break;
		case 0xb:
			pWVar25 = this._r_5__2;
			this.__1__state = -1;
			if ((pWVar25 != null) && (pWVar25.slots != null)) {
				pWVar29 = pWVar25.right;
				UVar48.z = 0.03;
				UVar48.x = -0.17;
				UVar48.y = -0.08;
				UVar48 = Wardraft_Holster_GunSlots.ZoneWorld(pWVar25.slots,UVar48);
				pMVar22 = extraout_x1_07;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_08;
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,pMVar22);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0xc;
				goto code_r0x029f17d0;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0xd;
				goto code_r0x029f17d0;
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (this._gM_5__7 != null) {
				if (this._gM_5__7._IsStowed_k__BackingField == false) {
					if ((this._r_5__2 == null) || (pWVar19 = this._r_5__2.slots, pWVar19 == null)) break;
					pWVar35 = Wardraft_Holster_GunSlots.Slot(pWVar19,0);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar35,null);
				}
				else {
					bVar2 = false;
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"let go in front of the body (aiming) next to a free slot: no stow, normal drop",in_x3);
					if ((this._gM_5__7 != null) && (pUVar8 = this._gM_5__7.body, pUVar8 != null)) {
						pMVar22 = 0x0;
						UnityEngine_Rigidbody.set_isKinematic(pUVar8,true);
						if ((this._r_5__2 != null) && (pWVar29 = this._r_5__2.left, pWVar29 != null)) {
							pUVar9 = UnityEngine_Component.get_transform(pWVar29);
							if (((this._gM_5__7 != null) && (pUVar15 = this._gM_5__7.snapPoint, pUVar15 != null)) && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)) {
								UnityEngine_Transform.set_position(pUVar9,UVar48);
								if (this._r_5__2 != null) {
									pWVar29 = this._r_5__2.left;
									pWVar35 = this._gM_5__7;
									if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar7 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar29,pWVar35,pMVar22);
									this.__2__current = pSVar7;
									func_0x026009b8(&this.__2__current,pSVar7);
									iVar6 = 0xe;
									goto code_r0x029f17d0;
								}
							}
						}
					}
				}
			}
			break;
		case 0xe:
			pWVar25 = this._r_5__2;
			this.__1__state = -1;
			if ((pWVar25 != null) && (pWVar25.slots != null)) {
				pWVar29 = pWVar25.left;
				UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,0);
				pMVar22 = extraout_x1_09;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_10;
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,pMVar22);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0xf;
				goto code_r0x029f17d0;
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x10;
				goto code_r0x029f17d0;
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (this._gM_5__7 != null) {
				bVar2 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gM_5__7);
				if (bVar2) {
					if ((this._r_5__2 == null) || (pWVar19 = this._r_5__2.slots, pWVar19 == null)) break;
					pWVar35 = Wardraft_Holster_GunSlots.Slot(pWVar19,0);
					pWVar34 = this._gM_5__7;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar35,pWVar34);
				}
				else {
					bVar2 = false;
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"left hand over the left shoulder: Marten stowed on the left slot",in_x3);
					if ((this._r_5__2 != null) && (pWVar19 = this._r_5__2.slots, pWVar19 != null)) {
						Wardraft_Holster_GunSlots.TryGetPlacement(pWVar19,0,&WStack_d0);
						if ((this._r_5__2 != null) && (pWVar19 = this._r_5__2.slots, pWVar19 != null)) {
							pMVar22 = 0x0;
							Wardraft_Holster_GunSlots.TryGetPlacement(pWVar19,1,&WStack_110);
							bVar3 = Wardraft_Holster_StowLayout.OverlapXY(&WStack_d0,&WStack_110);
							uVar41 = 0;
							bVar2 = WStack_110.max.z <= WStack_d0.min.z + 0.0001;
							args = func_0x02600adc(object___TypeInfo,4);
							WStack_130.mag = CONCAT44(WStack_130.mag._4_4_,WStack_110.min.z);
							pIVar16 = func_0x02600b74(float_TypeInfo,&WStack_130);
							if (args != null) {
								if ((pIVar16 != null) && (lVar12 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		code_r0x029f19a0:
									uVar20 = func_0x02600cac();
									FUN_02600b5c(uVar20,0);
								}
								if ((int)args.Length != 0) {
									args[0] = pIVar16;
									func_0x026009b8(args.m_Items,pIVar16);
									fStack_134 = WStack_110.max.z;
									pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_134);
									if ((pIVar16 != null) && (lVar12 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x029f19a0;
									if (1 < (uint)args.Length) {
										args[1] = pIVar16;
										func_0x026009b8(args.m_Items + 1,pIVar16);
										fStack_138 = WStack_d0.min.z;
										pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_138);
										if ((pIVar16 != null) && (lVar12 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x029f19a0;
										if (2 < (uint)args.Length) {
											args[2] = pIVar16;
											func_0x026009b8(args.m_Items + 2,pIVar16);
											fStack_184 = WStack_d0.max.z;
											pIVar16 = func_0x02600b74(float_TypeInfo,&fStack_184);
											if ((pIVar16 != null) && (lVar12 = func_0x02600b70(pIVar16,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto code_r0x029f19a0;
											if (3 < (uint)args.Length) {
												args[3] = pIVar16;
												func_0x026009b8(args.m_Items + 3,pIVar16);
												pSVar18 = System_String.Format("two guns never go through each other (right gun z {0:F3}..{1:F3}, left {2:F3}..{3:F3})",args);
												Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2 || !bVar3,pSVar18,pMVar22);
												pWVar25 = this._r_5__2;
												pWVar35 = this._gM_5__7;
												if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar43 = Wardraft_Dev_HolsterSelfTest.MaxBodyZ(pWVar25,pWVar35,(float *)&uStack_48,pMVar22);
												fVar42 = (float)uStack_48;
												WStack_130.mag = CONCAT44(WStack_130.mag._4_4_,fVar43);
												pIVar16 = func_0x02600b74(float_TypeInfo,&WStack_130);
												fStack_134 = fVar42;
												pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_134);
												pMVar22 = 0x0;
												pSVar18 = System_String.Format("rifle slung fully behind the back (front-most z {0:F3}, nearest to the torso axis {1:F3})",pIVar16,pIVar13);
												uVar40 = 0;
												Wardraft_Dev_HolsterSelfTest.Check(__this_05,fVar43 < -0.107 && 0.107 < fVar42,pSVar18,pMVar22);
												if ((this._r_5__2 != null) && (pWVar14 = this._r_5__2.rig, pWVar14 != null)) {
													pUVar9 = UnityEngine_Component.get_transform(pWVar14);
													if ((this._marten_5__4 != null) && ((((pWVar26 = this._marten_5__4._Gun_k__BackingField, pWVar26 != 0x0 && (pWVar37 = pWVar26.gun, pWVar37 != null)) && (pUVar15 = pWVar37.muzzle, pUVar15 != null)) && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)))) {
														UVar48 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar48);
														fVar43 = UVar48.y;
														fVar42 = UVar48.x;
														WStack_130.mag = CONCAT44(WStack_130.mag._4_4_,fVar42);
														pIVar16 =  func_0x02600b74(fVar42,CONCAT44(uVar40,fVar43), CONCAT44(uVar41,UVar48.z),float_TypeInfo, &WStack_130);
														fStack_134 = fVar43;
														pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_134);
														pMVar22 = 0x0;
														pSVar18 = System_String.Format("rifle sling angle: muzzle up over the left shoulder ({0:F2}, {1:F2})",pIVar16,pIVar13);
														Wardraft_Dev_HolsterSelfTest.Check(__this_05,0.3 < fVar43 && fVar42 < -0.05,pSVar18,pMVar22);
														if ((this._r_5__2 != null) && (pWVar14 = this._r_5__2.rig, pWVar14 != null)) {
															pUVar9 = UnityEngine_Component.get_transform(pWVar14);
															if ((this._glock_5__3 != null) && (((pWVar26 = this._glock_5__3._Gun_k__BackingField, pWVar26 != 0x0 && (pWVar37 = pWVar26.gun, pWVar37 != null)) && ((pUVar15 = pWVar37.muzzle, pUVar15 != 0x0 && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)))))) {
																UVar48 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar48);
																if ((this._r_5__2 != null) && (pWVar14 = this._r_5__2.rig, pWVar14 != null)) {
																	pUVar9 = UnityEngine_Component.get_transform(pWVar14);
																	if ((this._gG_5__6 != null) && ((pUVar15 = UnityEngine_Component.get_transform( this._gG_5__6), pUVar15 != 0x0 && (UVar49 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)))) {
																		UVar49 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar49);
																		Wardraft_Dev_HolsterSelfTest.Check(__this_05,UVar48.y < UVar49.y + 0.02, "pistol hangs muzzle down (grip up behind the shoulder)",pMVar22);
																		if ((this._harrow_5__5 != null) && ((pWVar35 = this._harrow_5__5._Grabbable_k__BackingField, pWVar35 != 0x0 && (pUVar8 = pWVar35.body, pUVar8 != null)))) {
																			pMVar22 = 0x0;
																			UnityEngine_Rigidbody.set_isKinematic(pUVar8,true);
																			if ((this._r_5__2 != null) && (pWVar29 = this._r_5__2.right, pWVar29 != null)) {
																				pUVar9 = UnityEngine_Component.get_transform(pWVar29);
																				if ((((this._harrow_5__5 != null) && (pWVar35 = this._harrow_5__5. _Grabbable_k__BackingField, pWVar35 != null)) && (pUVar15 = pWVar35.snapPoint, pUVar15 != null)) && (UVar48 = UnityEngine_Transform.get_position(pUVar15), pUVar9 != null)) {
																					UnityEngine_Transform.set_position(pUVar9,UVar48);
																					if ((this._r_5__2 != null) && (this._harrow_5__5 != null)) {
																						pWVar29 = this._r_5__2.right;
																						pWVar35 = this._harrow_5__5._Grabbable_k__BackingField;
																						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						pSVar7 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar29,pWVar35,pMVar22);
																						this.__2__current = pSVar7;
																						func_0x026009b8(&this.__2__current,pSVar7);
																						iVar6 = 0x11;
																						goto code_r0x029f17d0;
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
											}
										}
									}
								}
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
			}
			break;
		case 0x11:
			pWVar25 = this._r_5__2;
			this.__1__state = -1;
			if ((pWVar25 != null) && (pWVar25.slots != null)) {
				pWVar29 = pWVar25.right;
				UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,1);
				pMVar22 = extraout_x1_11;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_12;
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,pMVar22);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x12;
				goto code_r0x029f17d0;
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x13;
				goto code_r0x029f17d0;
			}
			break;
		case 0x13:
			this.__1__state = -1;
			if ((this._harrow_5__5 != null) && (pWVar35 = this._harrow_5__5._Grabbable_k__BackingField, pWVar35 != null)) {
				if (pWVar35._IsStowed_k__BackingField == false) {
					bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar35);
					bVar2 = !bVar2;
				}
				else {
					bVar2 = false;
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"both slots full: a third gun just drops",in_x3);
					pWVar25 = this._r_5__2;
					if ((pWVar25 != null) && (pWVar25.slots != null)) {
						pWVar29 = pWVar25.right;
						UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,1);
						pMVar22 = extraout_x1_23;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar22 = extraout_x1_24;
						}
						pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,pMVar22);
						this.__2__current = pSVar7;
						func_0x026009b8(&this.__2__current,pSVar7);
						iVar6 = 0x14;
						goto code_r0x029f17d0;
					}
				}
			}
			break;
		case 0x14:
			this.__1__state = -1;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_13;
			}
			pSVar7 = Wardraft_Dev_HolsterSelfTest.Frames(5,method);
			this.__2__current = pSVar7;
			func_0x026009b8(&this.__2__current,pSVar7);
			iVar6 = 0x15;
			goto code_r0x029f17d0;
		case 0x15:
			this.__1__state = -1;
			if ((this._r_5__2 != null) && (pWVar29 = this._r_5__2.right, pWVar29 != null)) {
				if (pWVar29._Held_k__BackingField == null) {
					if (this._gG_5__6 == null) break;
					bVar2 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gG_5__6);
				}
				else {
					bVar2 = false;
				}
				if (__this_05 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"empty hand resting in the slot zone without pressing grip: nothing happens (climbing-safe)",in_x3);
					pWVar25 = this._r_5__2;
					if ((pWVar25 != null) && (pWVar25.slots != null)) {
						pWVar29 = pWVar25.left;
						UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,1);
						pMVar22 = extraout_x1_25;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar22 = extraout_x1_26;
						}
						pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,pMVar22);
						this.__2__current = pSVar7;
						func_0x026009b8(&this.__2__current,pSVar7);
						iVar6 = 0x16;
						goto code_r0x029f17d0;
					}
				}
			}
			break;
		case 0x16:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,true,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x17;
		code_r0x029eff1c:
				this.__1__state = iVar6;
				return true;
			}
			break;
		case 0x17:
			this.__1__state = -1;
			if ((this._r_5__2 == null) || (pWVar29 = this._r_5__2.left, pWVar29 == null)) break;
			pUVar38 = pWVar29._Held_k__BackingField;
			pWVar35 = this._gG_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar38 == null) {
		code_r0x029efd2c:
				pUVar38 = 0x0;
			}
			else {
				bVar4 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar38.klass)._2).naturalAligment < bVar4) goto code_r0x029efd2c;
				if (((pUVar38.klass)._2).typeHierarchy [(ulong)bVar4 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar38 = 0x0;
				}
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar38,pWVar35);
			if (bVar2) {
				pWVar35 = this._gG_5__6;
				if (pWVar35 == null) break;
				if (pWVar35._IsStowed_k__BackingField != false) goto code_r0x029f115c;
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar35);
			}
			else {
		code_r0x029f115c:
				bVar2 = false;
			}
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"left hand draws the Glock from the right slot",in_x3);
				if ((this._r_5__2 != null) && (pWVar19 = this._r_5__2.slots, pWVar19 != null)) {
					if (pWVar19._Draws_k__BackingField < 1) {
						bVar2 = false;
					}
					else {
						bVar2 = this._sounds0_5__10 + 1 < pWVar19._SoundsPlayed_k__BackingField;
					}
					Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"draw: holster sound played",in_x3);
					if ((this._r_5__2 != null) && (this._gG_5__6 != null)) {
						pUVar9 = Wardraft_Interaction_Grabbable.SnapPointFor(this._gG_5__6,this._r_5__2.left);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
						if (bVar2) {
							if (pUVar9 == null) break;
							UVar48 = UnityEngine_Transform.get_position(pUVar9);
							if (((this._r_5__2 == null) || (pWVar29 = this._r_5__2.left, pWVar29 == null)) || (pUVar9 = UnityEngine_Component.get_transform(pWVar29), pUVar9 == null)) break;
							UVar49 = UnityEngine_Transform.get_position(pUVar9);
							fVar45 = UVar48.x - UVar49.x;
							fVar43 = UVar48.y - UVar49.y;
							fVar42 = UVar48.z - UVar49.z;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = SQRT(fVar42 * fVar42 + fVar45 * fVar45 + fVar43 * fVar43) < 0.002;
						}
						else {
							bVar2 = false;
						}
						pSVar18 = "drawn straight into the normal grip (snap point on the hand)";
						Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"drawn straight into the normal grip (snap point on the hand)",in_x3);
						WStack_130.selector = (this._before_5__8).selector;
						WStack_130._20_4_ = *(undefined4 *)&(this._before_5__8).field_0x14;
						WStack_130.rounds = (this._before_5__8).rounds;
						WStack_130.chambered = (this._before_5__8).chambered;
						WStack_130.locked = (this._before_5__8).locked;
						WStack_130._14_2_ = *(undefined2 *)&(this._before_5__8).field_0xe;
						WStack_130.mag = (this._before_5__8).mag;
						if ((this._glock_5__3 != null) && (pWVar26 = this._glock_5__3._Gun_k__BackingField, pWVar26 != null)) {
							pWVar37 = pWVar26.gun;
							pMVar22 = extraout_x1_27;
							if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar22 = extraout_x1_28;
							}
							Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_1b8,pWVar37,pMVar22);
							WStack_1a0.rounds = WStack_130.rounds;
							WStack_1a0.chambered = WStack_130.chambered;
							WStack_1a0.locked = WStack_130.locked;
							WStack_1a0._14_2_ = WStack_130._14_2_;
							WStack_1a0.mag = WStack_130.mag;
							WStack_1a0.selector = WStack_130.selector;
							WStack_1a0._20_4_ = WStack_130._20_4_;
							bVar2 = Wardraft_Dev_HolsterSelfTest.Same(&WStack_1a0,&WStack_1b8,pSVar18);
							if ((this._glock_5__3 != null) && (pWVar26 = this._glock_5__3._Gun_k__BackingField, pWVar26 != null)) {
								Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_1d0,pWVar26.gun,method_03);
								pSVar18 = Wardraft_Dev_HolsterSelfTest.Str(&WStack_1d0,method_04);
								pSVar18 = System_String.Concat("state kept through stow + draw: ",pSVar18);
								Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,pSVar18,in_x3);
								if ((this._gG_5__6 != null) && ((__this_03 =  UnityEngine_Component.GetComponentInChildren<object>(this._gG_5__6,  Method_UnityEngine_Component_GetComponentInChildren<Renderer>__), __this_03 != 0x0 && (__this_04 = UnityEngine_Component.get_gameObject(__this_03), __this_04 != null)))) {
									iVar6 = UnityEngine_GameObject.get_layer(__this_04);
									Wardraft_Dev_HolsterSelfTest.Check(__this_05,iVar6 != this._hidden_5__11,"drawn: visible to your own camera again",in_x3);
									pWVar25 = this._r_5__2;
									if ((pWVar25 != null) && (pWVar25.slots != null)) {
										pWVar29 = pWVar25.right;
										UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,0);
										pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,method_05);
										this.__2__current = pSVar7;
										func_0x026009b8(&this.__2__current,pSVar7);
										iVar6 = 0x18;
										goto code_r0x029f17d0;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x19;
				goto code_r0x029f17d0;
			}
			break;
		case 0x19:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,true,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x1a;
				goto code_r0x029eff1c;
			}
			break;
		case 0x1a:
			this.__1__state = -1;
			if ((this._r_5__2 == null) || (pWVar29 = this._r_5__2.right, pWVar29 == null)) break;
			pUVar38 = pWVar29._Held_k__BackingField;
			pWVar35 = this._gM_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar38 == null) {
		code_r0x029efe34:
				pUVar38 = 0x0;
			}
			else {
				bVar4 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar38.klass)._2).naturalAligment < bVar4) goto code_r0x029efe34;
				if (((pUVar38.klass)._2).typeHierarchy [(ulong)bVar4 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar38 = 0x0;
				}
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar38,pWVar35);
			if (bVar2) {
				if (this._gM_5__7 == null) break;
				bVar2 = this._gM_5__7._IsStowed_k__BackingField == false;
			}
			else {
				bVar2 = false;
			}
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"right hand draws the Marten from the left slot",in_x3);
				if ((this._marten_5__4 != null) && (pWVar26 = this._marten_5__4._Gun_k__BackingField, pWVar26 != null)) {
					ppWVar30 = &this._mg_5__13;
					*ppWVar30 = pWVar26.gun;
					func_0x026009b8(ppWVar30);
					if (*ppWVar30 != null) {
						pWVar36 = (*ppWVar30).selector;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pWVar36,null);
						if (bVar2) {
							if ((*ppWVar30 == null) || (pWVar36 = (*ppWVar30).selector, pWVar36 == null)) break;
							Wardraft_Weapons_FireSelector.Step(pWVar36,1);
						}
						if (((*ppWVar30 != null) && (pWVar27 = (*ppWVar30).magazineWell, pWVar27 != null)) && (pWVar17 = pWVar27._Current_k__BackingField, pWVar17 != null)) {
							Wardraft_Weapons_Magazine.SetRounds(pWVar17,0);
							if (*ppWVar30 != null) {
								Wardraft_Weapons_Gun.ApplyNetworkState(*ppWVar30,false,true,false);
								pWVar37 = *ppWVar30;
								pMVar22 = extraout_x1_29;
								if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar22 = extraout_x1_30;
								}
								Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_130,pWVar37,pMVar22);
								(this._mBefore_5__14).selector = WStack_130.selector;
								*(undefined4 *)&(this._mBefore_5__14).field_0x14 = WStack_130._20_4_;
								(this._mBefore_5__14).rounds = WStack_130.rounds;
								(this._mBefore_5__14).chambered = WStack_130.chambered;
								(this._mBefore_5__14).locked = WStack_130.locked;
								*(undefined2 *)&(this._mBefore_5__14).field_0xe = WStack_130._14_2_;
								(this._mBefore_5__14).mag = WStack_130.mag;
								func_0x026009b8(&this._mBefore_5__14,0);
								pWVar25 = this._r_5__2;
								if ((pWVar25 != null) && (pWVar25.slots != null)) {
									pWVar29 = pWVar25.right;
									UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,0);
									pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,method_06);
									this.__2__current = pSVar7;
									func_0x026009b8(&this.__2__current,pSVar7);
									iVar6 = 0x1b;
									goto code_r0x029f17d0;
								}
							}
						}
					}
				}
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x1c;
				goto code_r0x029f17d0;
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_14;
			}
			pSVar7 = Wardraft_Dev_HolsterSelfTest.Frames(3,method);
			this.__2__current = pSVar7;
			func_0x026009b8(&this.__2__current,pSVar7);
			iVar6 = 0x1d;
			goto code_r0x029f17d0;
		case 0x1d:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,true,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x1e;
				goto code_r0x029eff1c;
			}
			break;
		case 0x1e:
			this.__1__state = -1;
			if ((this._r_5__2 == null) || (pWVar29 = this._r_5__2.right, pWVar29 == null)) break;
			pUVar38 = pWVar29._Held_k__BackingField;
			pWVar35 = this._gM_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar38 == null) {
		code_r0x029eff80:
				pUVar38 = 0x0;
			}
			else {
				bVar4 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar38.klass)._2).naturalAligment < bVar4) goto code_r0x029eff80;
				if (((pUVar38.klass)._2).typeHierarchy [(ulong)bVar4 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar38 = 0x0;
				}
			}
			pMVar22 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pUVar38,pWVar35);
			if (bVar2) {
				WStack_130.rounds = (this._mBefore_5__14).rounds;
				WStack_130.chambered = (this._mBefore_5__14).chambered;
				WStack_130.locked = (this._mBefore_5__14).locked;
				WStack_130._14_2_ = *(undefined2 *)&(this._mBefore_5__14).field_0xe;
				WStack_130.mag = (this._mBefore_5__14).mag;
				WStack_130.selector = (this._mBefore_5__14).selector;
				WStack_130._20_4_ = *(undefined4 *)&(this._mBefore_5__14).field_0x14;
				pWVar37 = this._mg_5__13;
				pMVar21 = extraout_x1_31;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_32;
				}
				Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_208,pWVar37,pMVar21);
				WStack_1f0.rounds = WStack_130.rounds;
				WStack_1f0.chambered = WStack_130.chambered;
				WStack_1f0.locked = WStack_130.locked;
				WStack_1f0._14_2_ = WStack_130._14_2_;
				WStack_1f0.mag = WStack_130.mag;
				WStack_1f0.selector = WStack_130.selector;
				WStack_1f0._20_4_ = WStack_130._20_4_;
				bVar2 = Wardraft_Dev_HolsterSelfTest.Same(&WStack_1f0,&WStack_208,pMVar22);
				pMVar22 = extraout_x1_33;
			}
			else {
				bVar2 = false;
				pMVar22 = extraout_x1_31;
			}
			pWVar37 = this._mg_5__13;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_34;
			}
			Wardraft_Dev_HolsterSelfTest.StateOf(&WStack_220,pWVar37,pMVar22);
			pSVar18 = Wardraft_Dev_HolsterSelfTest.Str(&WStack_220,method_07);
			pSVar18 = System_String.Concat("bolt locked back + selector + empty mag kept: ",pSVar18);
			if (__this_05 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,pSVar18,in_x3);
				pWVar25 = this._r_5__2;
				if ((pWVar25 != null) && (pWVar25.slots != null)) {
					pWVar29 = pWVar25.right;
					UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,0);
					pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,method_08);
					this.__2__current = pSVar7;
					func_0x026009b8(&this.__2__current,pSVar7);
					iVar6 = 0x1f;
					goto code_r0x029f17d0;
				}
			}
			break;
		case 0x1f:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x20;
				goto code_r0x029f17d0;
			}
			break;
		case 0x20:
			pWVar25 = this._r_5__2;
			this.__1__state = -1;
			if ((pWVar25 != null) && (pWVar25.slots != null)) {
				pWVar29 = pWVar25.left;
				UVar48 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar25.slots,1);
				pMVar22 = extraout_x1_15;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_16;
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar29,UVar48,pMVar22);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x21;
				goto code_r0x029f17d0;
			}
			break;
		case 0x21:
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				pWVar29 = this._r_5__2.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar29,false,in_x2);
				this.__2__current = pSVar7;
				func_0x026009b8(&this.__2__current,pSVar7);
				iVar6 = 0x22;
				goto code_r0x029f17d0;
			}
			break;
		case 0x22:
			this.__1__state = -1;
			if (this._gM_5__7 == null) break;
			bVar2 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gM_5__7);
			if (bVar2) {
				if (this._gG_5__6 == null) break;
				bVar2 = Wardraft_Interaction_Grabbable.get_StowedLocally(this._gG_5__6);
			}
			else {
				bVar2 = false;
			}
			if (__this_05 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"both stowed again",in_x3);
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			handle = Wardraft_Combat_LocalPlayerLife_var;
			x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (__this_01 == null) break;
			in_x3 = 0x0;
			left = System_Type.GetMethod(__this_01,"DropEverything",0x24);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if ((bVar2) && (bVar2 = System_Reflection_MethodInfo.op_Inequality(left,null), bVar2)) {
				if (left != null) {
					System_Reflection_MethodBase.Invoke(left,x, 0x0);
					pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
					this.__2__current = pIVar16;
					func_0x026009b8(&this.__2__current,pIVar16);
					iVar6 = 0x23;
					goto code_r0x029f17d0;
				}
				break;
			}
			ppSVar28 = &"LocalPlayerLife in the scene";
			bVar2 = false;
			goto code_r0x029f17ac;
		case 0x23:
			this.__1__state = -1;
			if (this._gG_5__6 == null) break;
			if (this._gG_5__6._IsStowed_k__BackingField == false) {
				if (this._gM_5__7 == null) break;
				if (this._gM_5__7._IsStowed_k__BackingField != false) goto code_r0x029f0100;
				if ((this._r_5__2 == null) || (pWVar19 = this._r_5__2.slots, pWVar19 == null)) break;
				pWVar35 = Wardraft_Holster_GunSlots.Slot(pWVar19,0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar35,null);
				if (bVar2) {
					if ((this._r_5__2 == null) || (pWVar19 = this._r_5__2.slots, pWVar19 == null)) break;
					pWVar35 = Wardraft_Holster_GunSlots.Slot(pWVar19,1);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar35,null);
				}
				else {
					bVar2 = false;
				}
			}
			else {
		code_r0x029f0100:
				bVar2 = false;
			}
			if (__this_05 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"death: both stowed guns came off the back",in_x3);
			if ((this._gG_5__6 == null) || (pUVar8 = this._gG_5__6.body, pUVar8 == null)) break;
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(pUVar8);
			if (bVar2) {
		code_r0x029f024c:
				bVar2 = false;
			}
			else {
				pWVar35 = this._gG_5__6;
				pMVar22 = extraout_x1_17;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_18;
				}
				bVar2 = Wardraft_Dev_HolsterSelfTest.AnyColliderOn(pWVar35,pMVar22);
				if (!bVar2) goto code_r0x029f024c;
				if ((this._gG_5__6 == null) || (pUVar9 = UnityEngine_Component.get_transform(this._gG_5__6), pUVar9 == null)) break;
				UVar48 = UnityEngine_Transform.get_position(pUVar9);
				if ((this._r_5__2 == null) || (pUVar9 = this._r_5__2.root, pUVar9 == null)) break;
				UVar49 = UnityEngine_Transform.get_position(pUVar9);
				bVar2 = UVar48.y < UVar49.y + 1.2;
			}
			if (__this_05 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,"dropped guns are physical again and fall",in_x3);
			pWVar32 = &this.__8__1;
			if (pWVar32.net == null) break;
			bVar2 = Wardraft_Network_Items_ItemNetwork.HasExpiry(pWVar32.net,this._glock_5__3);
			if (bVar2) {
		code_r0x029f02b0:
				pWVar11 = (this.__8__1).net;
				if (pWVar11 == null) break;
				bVar2 = Wardraft_Network_Items_ItemNetwork.HasExpiry(pWVar11,this._marten_5__4);
				if (bVar2) {
					bVar4 = 1;
				}
				else {
					pWVar39 = this._marten_5__4;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Dev_HolsterSelfTest.<PartA>g__dmRule_40_0(pWVar39,pWVar32);
				}
			}
			else {
				pWVar39 = this._glock_5__3;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar10 = Wardraft_Dev_HolsterSelfTest.<PartA>g__dmRule_40_0(pWVar39,pWVar32);
				if ((uVar10 & 1) != 0) goto code_r0x029f02b0;
				bVar4 = 0;
			}
			pSVar18 = "dropped stowed guns get a cleanup timer (60 s / the deathmatch gun rule)";
			Wardraft_Dev_HolsterSelfTest.Check(__this_05,(bool)(bVar4 & 1),"dropped stowed guns get a cleanup timer (60 s / the deathmatch gun rule)",in_x3);
			pWVar35 = this._gG_5__6;
			iVar6 = UnityEngine_LayerMask.NameToLayer("Default");
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo);
			}
			bVar2 = Wardraft_Dev_HolsterSelfTest.AllRenderersOnLayer(pWVar35,iVar6,pSVar18);
			if (bVar2) {
				bVar2 = true;
			}
			else {
				pWVar35 = this._gG_5__6;
				iVar6 = this._hidden_5__11;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Dev_HolsterSelfTest.AllRenderersOnLayer(pWVar35,iVar6,pSVar18);
				bVar2 = !bVar2;
			}
			ppSVar28 = &"dropped: visible again";
		code_r0x029f17ac:
			Wardraft_Dev_HolsterSelfTest.Check(__this_05,bVar2,*ppSVar28,in_x3);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 0x24;
		code_r0x029f17d0:
			this.__1__state = iVar6;
			return true;
		case 0x24:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<PartA>d__40_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<PartB>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1136
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HolsterSelfTest <>4__this; // 0x20
	private ItemNetwork <net>5__2; // 0x28
	private HolsterSelfTest.Rig <r>5__3; // 0x30
	private HolsterSettings <s>5__4; // 0x38
	private Vector3 <area>5__5; // 0x40
	private NetworkedGrabbable <glock>5__6; // 0x50
	private int <pulled0>5__7; // 0x58
	private float <oldLife>5__8; // 0x5C
	private int <got>5__9; // 0x60
	[TupleElementNames(new[] { "gun", "ammo", "capacity" })]
	private ValueTuple<string, string, int>[] <>7__wrap9; // 0x68
	private int <>7__wrap10; // 0x70
	[TupleElementNames(new[] { "gun", "ammo", "capacity" })]
	private ValueTuple<string, string, int> <e>5__12; // 0x78
	private NetworkedGrabbable <gun>5__13; // 0x90
	private int <ticks>5__14; // 0x98
	private int <pouchSnd>5__15; // 0x9C
	private NetworkedGrabbable <item>5__16; // 0xA0
	private int <putSnd>5__17; // 0xA8
	private int <pullSnd>5__18; // 0xAC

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
		byte bVar2;
		undefined4 uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		System_Collections_Generic_List_HolsterSelfTest_Rig__o *__this_00;
		Wardraft_Holster_HolsterSettings_o *pWVar7;
		Wardraft_Player_PlayerModelRig_o *pWVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Transform_o *pUVar10;
		System_ValueTuple_string__string__int__array **ppSVar11;
		System_Collections_IEnumerator_o *pSVar12;
		Il2CppObject *pIVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		System_String_o *pSVar16;
		System_Object_array *pSVar17;
		long lVar18;
		Wardraft_Holster_AmmoPouch_c *pWVar19;
		Il2CppObject *arg2;
		undefined8 uVar20;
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
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *extraout_x1_25;
		MethodInfo *extraout_x1_26;
		MethodInfo *extraout_x1_27;
		MethodInfo *extraout_x1_28;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar21;
		MethodInfo *in_x5;
		int iVar22;
		uint uVar23;
		Wardraft_Dev_HolsterSelfTest_Rig_array *pWVar24;
		UnityEngine_Vector3_StaticFields *pUVar25;
		Wardraft_Interaction_Grabbable_o *__this_01;
		Wardraft_Dev_HolsterSelfTest_Rig_o *pWVar26;
		Wardraft_Holster_AmmoPouch_StaticFields *pWVar27;
		System_ValueTuple_string__string__int__array *pSVar28;
		Wardraft_Holster_AmmoPouch_o *pWVar29;
		Wardraft_Dev_HolsterSelfTest_o *__this_02;
		Wardraft_Interaction_HandGrabber_o *pWVar30;
		Wardraft_Dev_HolsterSelfTest_Rig_o **ppWVar31;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar32;
		UnityEngine_Object_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		System_ValueTuple_object__object__int__o SStack_168;
		System_String_o *pSStack_150;
		System_String_o *pSStack_148;
		int iStack_140;
		undefined4 uStack_13c;
		System_ValueTuple_object__object__int__o SStack_138;
		System_String_o *pSStack_120;
		System_String_o *pSStack_118;
		int iStack_110;
		undefined4 uStack_10c;
		System_ValueTuple_object__object__int__o SStack_108;
		System_String_o *pSStack_f0;
		System_String_o *pSStack_e8;
		int iStack_e0;
		undefined4 uStack_dc;
		System_ValueTuple_object__object__int__o SStack_d8;
		System_Nullable_PouchMode__o SStack_c0;
		System_String_o *pSStack_b8;
		int iStack_b0;
		undefined4 uStack_ac;
		System_ValueTuple_object__object__int__o SStack_a8;

		if (0x1a < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_02 != null) && (__this_02.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_02.report,"B. Ammo pouch");
				this._net_5__2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
				func_0x026009b8();
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar37.z = 7000.0;
				UVar37.x = 7100.0;
				UVar37.y = 300.0;
				pWVar26 = Wardraft_Dev_HolsterSelfTest.MakeRig("Pouch",UVar37,true,true,in_x3);
				ppWVar31 = &this._r_5__3;
				*ppWVar31 = pWVar26;
				func_0x026009b8(ppWVar31,pWVar26);
				pMVar21 = Method_System_Collections_Generic_List<HolsterSelfTest_Rig>_Add__;
				__this_00 = __this_02.rigs;
				if (__this_00 != null) {
					pWVar26 = *ppWVar31;
					pWVar24 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					if (pWVar24 != null) {
						uVar23 = __this_00._size;
						if (uVar23 < (uint)pWVar24.Length) {
							__this_00._size = uVar23 + 1;
							pWVar24[(int)uVar23] = pWVar26;
							func_0x026009b8(pWVar24.m_Items + (int)uVar23);
							pMVar21 = extraout_x1_00;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_00, pWVar26, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70));
							pMVar21 = extraout_x1_19;
						}
						pSVar12 = Wardraft_Dev_HolsterSelfTest.Frames(3,pMVar21);
						this.__2__current = pSVar12;
						func_0x026009b8(&this.__2__current,pSVar12);
						this.__1__state = 1;
						return true;
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			pWVar7 = Wardraft_Holster_HolsterSettings.Get();
			this._s_5__4 = pWVar7;
			func_0x026009b8();
			SStack_a8.Item1 = 0x0;
			System_Nullable<Int32Enum>.ctor(&SStack_a8,0, Method_System_Nullable<PouchMode>__ctor__);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pIVar13 = SStack_a8.Item1;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Holster_AmmoPouch._ModeOverride_k__BackingField = (System_Nullable_PouchMode__o)pIVar13;
			if ((this._r_5__3 == null) || (pUVar10 = this._r_5__3.root, pUVar10 == null)) break;
			UVar37 = UnityEngine_Transform.get_position(pUVar10);
			pWVar26 = this._r_5__3;
			(this._area_5__5).x = UVar37.x + 0.0;
			(this._area_5__5).y = UVar37.y + 1.2;
			(this._area_5__5).z = UVar37.z + 0.6;
			if ((pWVar26 == null) || (pWVar29 = pWVar26.pouch, pWVar29 == null)) break;
			pUVar10 = pWVar29.visual;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar4) {
				if ((pUVar10 == null) || (pSVar17 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar10,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar17 == null)) break;
				if (pSVar17.Length == 0) goto code_r0x029f2ce4;
				pSVar17 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar10,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__);
				if (pSVar17 == null) break;
				bVar4 = (int)pSVar17.Length == 0;
			}
			else {
		code_r0x029f2ce4:
				bVar4 = false;
			}
			if (__this_02 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,"a small visible pouch on the model, no colliders",in_x3);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar4) {
					if ((((this._r_5__3 == null) || (pWVar8 = this._r_5__3.rig, pWVar8 == null)) || (pUVar9 = UnityEngine_Component.get_transform(pWVar8), pUVar10 == null)) || (UVar37 = UnityEngine_Transform.get_position(pUVar10), pUVar9 == null)) break;
					UVar37 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar37);
					bVar4 = UVar37.x < -0.05;
				}
				else {
					bVar4 = false;
				}
				Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,"pouch on the LEFT hip by default",in_x3);
				SStack_a8.Item1 = 0x0;
				System_Nullable<Int32Enum>.ctor(&SStack_a8,1, Method_System_Nullable<PouchSide>__ctor__);
				pMVar21 = extraout_x1_20;
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_21;
				}
				pIVar13 = SStack_a8.Item1;
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_23;
				}
				Wardraft_Holster_AmmoPouch._SideOverride_k__BackingField = (System_Nullable_PouchSide__o)pIVar13;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_24;
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Frames(2,pMVar21);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				this.__1__state = 2;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			pUVar10 = pWVar29.visual;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar4) {
				if ((((this._r_5__3 == null) || (pWVar8 = this._r_5__3.rig, pWVar8 == null)) || (pUVar9 = UnityEngine_Component.get_transform(pWVar8), pUVar10 == null)) || (UVar37 = UnityEngine_Transform.get_position(pUVar10), pUVar9 == null)) break;
				UVar37 = UnityEngine_Transform.InverseTransformPoint(pUVar9,UVar37);
				if (UVar37.x <= 0.05) goto code_r0x029f2c38;
				pWVar26 = this._r_5__3;
				if ((pWVar26 == null) || (pWVar26.rig == null)) break;
				pWVar29 = pWVar26.pouch;
				pUVar10 = UnityEngine_Component.get_transform(pWVar26.rig);
				if (this._s_5__4 == null) break;
				UVar37 = Wardraft_Holster_HolsterSettings.Mirror(this._s_5__4.pouchZoneCenter);
				if ((pUVar10 == null) || (UVar37 = UnityEngine_Transform.TransformPoint(pUVar10,UVar37.x,UVar37.y,UVar37.z), pWVar29 == null)) break;
				bVar4 = Wardraft_Holster_AmmoPouch.InZone(pWVar29,UVar37);
			}
			else {
		code_r0x029f2c38:
				bVar4 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,"side setting = Right: pouch + zone move to the right hip",in_x3);
			pMVar21 = extraout_x1_14;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_15;
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_17;
			}
			pWVar27 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
			(pWVar27._SideOverride_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar27._SideOverride_k__BackingField).field_0x1 = 0;
			(pWVar27._SideOverride_k__BackingField).value = 0;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_18;
			}
			pSVar12 = Wardraft_Dev_HolsterSelfTest.Frames(2,pMVar21);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar6 = 3;
			goto code_r0x029f3b80;
		case 3:
			pWVar26 = this._r_5__3;
			this.__1__state = -1;
			if ((pWVar26 != null) && (pWVar26.pouch != null)) {
				pWVar30 = pWVar26.left;
				UVar37 = Wardraft_Holster_AmmoPouch.get_ZoneCenterWorld(pWVar26.pouch);
				pMVar21 = extraout_x1_01;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_02;
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar30,UVar37,pMVar21);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 4;
				goto code_r0x029f3b80;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this._r_5__3 == null) break;
			pWVar30 = this._r_5__3.left;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,true,in_x2);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar6 = 5;
			goto code_r0x029f2b04;
		case 5:
			this.__1__state = -1;
			if (((this._r_5__3 != null) && (pWVar30 = this._r_5__3.left, pWVar30 != null)) && (__this_02 != null)) {
				pSVar15 = "empty other hand: nothing comes out of the pouch";
				Wardraft_Dev_HolsterSelfTest.Check(__this_02, pWVar30._Held_k__BackingField == 0x0, "empty other hand: nothing comes out of the pouch",in_x3);
				if (this._r_5__3 != null) {
					pWVar30 = this._r_5__3.left;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,false,pSVar15);
					this.__2__current = pSVar12;
					func_0x026009b8(&this.__2__current,pSVar12);
					iVar6 = 6;
					goto code_r0x029f3b80;
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			pSVar28 =  func_0x02600adc(System_ValueTuple<string,_string,_int>___TypeInfo,5);
			SStack_a8.Item1 = 0x0;
			SStack_a8.Item2 = 0x0;
			SStack_a8.Item3 = 0;
			SStack_a8._20_4_ = 0;
			System_ValueTuple<object,_object,_int>.ctor(&SStack_a8,"Glock", "GlockMag",0x1a, Method_System_ValueTuple<string,_string,_int>__ctor__);
			if (pSVar28 == null) break;
			pSStack_b8 = SStack_a8.Item2;
			SStack_c0 = (System_Nullable_PouchMode__o)SStack_a8.Item1;
			iStack_b0 = SStack_a8.Item3;
			uStack_ac = SStack_a8._20_4_;
			if ((int)pSVar28.Length == 0) goto code_r0x029f3c80;
			pSVar28[0].Item3 = SStack_a8.Item3;
			*(undefined4 *)&pSVar28[0].field_0x14 = SStack_a8._20_4_;
			pSVar28[0].Item2 = SStack_a8.Item2;
			pSVar28[0].Item1 = SStack_a8.Item1;
			func_0x026009b8(pSVar28.m_Items,0);
			SStack_d8.Item1 = 0x0;
			SStack_d8.Item2 = 0x0;
			SStack_d8.Item3 = 0;
			SStack_d8._20_4_ = 0;
			System_ValueTuple<object,_object,_int>.ctor(&SStack_d8,"TEC9", "TEC9Mag",0x30, Method_System_ValueTuple<string,_string,_int>__ctor__);
			iStack_e0 = SStack_d8.Item3;
			uStack_dc = SStack_d8._20_4_;
			pSStack_e8 = SStack_d8.Item2;
			pSStack_f0 = SStack_d8.Item1;
			if ((uint)pSVar28.Length < 2) goto code_r0x029f3c80;
			pSVar28[1].Item3 = SStack_d8.Item3;
			*(undefined4 *)&pSVar28[1].field_0x14 = SStack_d8._20_4_;
			pSVar28[1].Item2 = SStack_d8.Item2;
			pSVar28[1].Item1 = SStack_d8.Item1;
			func_0x026009b8(pSVar28.m_Items + 1,0);
			SStack_108.Item1 = 0x0;
			SStack_108.Item2 = 0x0;
			SStack_108.Item3 = 0;
			SStack_108._20_4_ = 0;
			System_ValueTuple<object,_object,_int>.ctor(&SStack_108,"Harrow12", "Harrow12Shell",1, Method_System_ValueTuple<string,_string,_int>__ctor__);
			iStack_110 = SStack_108.Item3;
			uStack_10c = SStack_108._20_4_;
			pSStack_118 = SStack_108.Item2;
			pSStack_120 = SStack_108.Item1;
			if ((uint)pSVar28.Length < 3) goto code_r0x029f3c80;
			pSVar28[2].Item3 = SStack_108.Item3;
			*(undefined4 *)&pSVar28[2].field_0x14 = SStack_108._20_4_;
			pSVar28[2].Item2 = SStack_108.Item2;
			pSVar28[2].Item1 = SStack_108.Item1;
			func_0x026009b8(pSVar28.m_Items + 2,0);
			SStack_138.Item1 = 0x0;
			SStack_138.Item2 = 0x0;
			SStack_138.Item3 = 0;
			SStack_138._20_4_ = 0;
			System_ValueTuple<object,_object,_int>.ctor(&SStack_138,"MartenC5", "MartenC5Mag",0x1e, Method_System_ValueTuple<string,_string,_int>__ctor__);
			iStack_140 = SStack_138.Item3;
			uStack_13c = SStack_138._20_4_;
			pSStack_148 = SStack_138.Item2;
			pSStack_150 = SStack_138.Item1;
			if ((uint)pSVar28.Length < 4) goto code_r0x029f3c80;
			pSVar28[3].Item3 = SStack_138.Item3;
			*(undefined4 *)&pSVar28[3].field_0x14 = SStack_138._20_4_;
			pSVar28[3].Item2 = SStack_138.Item2;
			pSVar28[3].Item1 = SStack_138.Item1;
			func_0x026009b8(pSVar28.m_Items + 3,0);
			SStack_168.Item1 = 0x0;
			SStack_168.Item2 = 0x0;
			SStack_168.Item3 = 0;
			SStack_168._20_4_ = 0;
			System_ValueTuple<object,_object,_int>.ctor(&SStack_168,"Taiga39", "Taiga39Mag",0x1e, Method_System_ValueTuple<string,_string,_int>__ctor__);
			if ((uint)pSVar28.Length < 5) goto code_r0x029f3c80;
			pSVar28[4].Item3 = SStack_168.Item3;
			*(undefined4 *)&pSVar28[4].field_0x14 = SStack_168._20_4_;
			pSVar28[4].Item2 = SStack_168.Item2;
			pSVar28[4].Item1 = SStack_168.Item1;
			func_0x026009b8(pSVar28.m_Items + 4,0);
			this.__7__wrap9 = pSVar28;
			func_0x026009b8(&this.__7__wrap9,pSVar28);
			uVar23 = 0;
			this.__7__wrap10 = 0;
			goto code_r0x029f2e08;
		case 7:
			this.__1__state = -1;
			if (((this._r_5__3 != null) && (this._gun_5__13 != null)) && (pWVar30 = this._r_5__3.right, pWVar30 != null)) {
				Wardraft_Interaction_HandGrabber.ForceGrab(pWVar30, this._gun_5__13._Grabbable_k__BackingField);
				if ((this._r_5__3 != null) && (pWVar29 = this._r_5__3.pouch, pWVar29 != null)) {
					this._ticks_5__14 = pWVar29._ZoneTicks_k__BackingField;
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar26 = this._r_5__3;
					this._pouchSnd_5__15 = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField;
					if ((pWVar26 != null) && (pWVar26.rig != null)) {
						pWVar30 = pWVar26.left;
						pUVar10 = UnityEngine_Component.get_transform(pWVar26.rig);
						if (pUVar10 != null) {
							UVar37 = UnityEngine_Transform.get_position(pUVar10);
							pMVar21 = extraout_x1_03;
							pUVar25 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar34 = (pUVar25.upVector).x;
							fVar35 = (pUVar25.upVector).y;
							fVar36 = (pUVar25.upVector).z;
							if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar21 = extraout_x1_05;
							}
							UVar38.y = UVar37.y + fVar35 + fVar35;
							UVar38.x = UVar37.x + fVar34 + fVar34;
							UVar38.z = UVar37.z + fVar36 + fVar36;
							pSVar12 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar30,UVar38,pMVar21);
							this.__2__current = pSVar12;
							func_0x026009b8(&this.__2__current,pSVar12);
							iVar6 = 8;
							goto code_r0x029f3b80;
						}
					}
				}
			}
			break;
		case 8:
			pWVar26 = this._r_5__3;
			this.__1__state = -1;
			if ((pWVar26 != null) && (pWVar26.pouch != null)) {
				pWVar30 = pWVar26.left;
				UVar37 = Wardraft_Holster_AmmoPouch.get_ZoneCenterWorld(pWVar26.pouch);
				pMVar21 = extraout_x1_06;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar21 = extraout_x1_07;
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar30,UVar37,pMVar21);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 9;
				goto code_r0x029f3b80;
			}
			break;
		case 9:
			this.__1__state = -1;
			if (this._r_5__3 != null) {
				pWVar30 = this._r_5__3.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,true,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 10;
				goto code_r0x029f2b04;
			}
			break;
		case 10:
			this.__1__state = -1;
			if ((this._r_5__3 == null) || (pWVar30 = this._r_5__3.left, pWVar30 == null)) break;
			__this_01 = pWVar30._Held_k__BackingField;
			if (__this_01 == null) {
		code_r0x029f261c:
				__this_01 = 0x0;
			}
			else {
				bVar2 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((__this_01.klass)._2).naturalAligment < bVar2) goto code_r0x029f261c;
				if (((__this_01.klass)._2).typeHierarchy [(ulong)bVar2 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					__this_01 = 0x0;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
			x = 0x0;
			if (bVar4) {
				if (__this_01 == null) break;
				x =  UnityEngine_Component.GetComponent<object>(__this_01, Method_UnityEngine_Component_GetComponent<Magazine>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
			pWVar32 = 0x0;
			if (bVar4) {
				if (__this_01 == null) break;
				pWVar32 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
			}
			ppWVar33 = &this._item_5__16;
			*ppWVar33 = pWVar32;
			func_0x026009b8(ppWVar33);
			pWVar32 = *ppWVar33;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar32,null);
			if (!bVar4) goto code_r0x029f34cc;
			if (*ppWVar33 == null) break;
			pSVar15 = UnityEngine_Object.get_name(*ppWVar33);
			pSVar16 = System_String.Concat((this._e_5__12).Item2,"_");
			if (pSVar15 == null) break;
			bVar4 = System_String.StartsWith(pSVar15,pSVar16);
			if (bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar4) goto code_r0x029f34cc;
				if (x == null) break;
				if (*(int *)&x[2].klass == (int)x[1].m_CachedPtr) {
					bVar4 = *(int *)&x[2].klass == (this._e_5__12).Item3;
				}
				else {
					bVar4 = false;
				}
			}
			else {
		code_r0x029f34cc:
				bVar4 = false;
			}
			pSVar17 = func_0x02600adc(object___TypeInfo,5);
			if (pSVar17 == null) break;
			pSVar15 = (this._e_5__12).Item1;
			if ((pSVar15 != null) && (lVar18 = func_0x02600b70(pSVar15,(((pSVar17.obj).klass)._1).element_class), lVar18 == 0))
			{
		code_r0x029f3c84:
				uVar20 = func_0x02600cac();
				FUN_02600b5c(uVar20,0);
			}
			if ((int)pSVar17.Length == 0) goto code_r0x029f3c80;
			pSVar17[0] = pSVar15;
			func_0x026009b8(pSVar17.m_Items,pSVar15);
			pWVar32 = *ppWVar33;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar32,null);
			pSVar15 = "{0} in the other hand: pouch gives {1} ({2}/{3}, want a full {4})";
			pSVar16 = "nothing";
			if (bVar5) {
				if (*ppWVar33 == null) break;
				pSVar16 = UnityEngine_Object.get_name(*ppWVar33);
			}
			if ((pSVar16 != null) && (lVar18 = func_0x02600b70(pSVar16,(((pSVar17.obj).klass)._1).element_class), lVar18 == 0)) goto code_r0x029f3c84;
			if ((uint)pSVar17.Length < 2) goto code_r0x029f3c80;
			pSVar17[1] = pSVar16;
			func_0x026009b8(pSVar17.m_Items + 1,pSVar16);
			if (x == null) {
				SStack_a8.Item1._0_1_ = false;
				SStack_a8.Item1._1_3_ = 0;
				SStack_a8.Item1._4_4_ = 0;
			}
			else {
				SStack_a8.Item1 = 0x0;
				System_Nullable<int>.ctor(&SStack_a8,*(int *)&x[2].klass, Method_System_Nullable<int>__ctor__);
			}
			pIVar13 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_a8);
			if ((pIVar13 != null) && (lVar18 = func_0x02600b70(pIVar13,(((pSVar17.obj).klass)._1).element_class), lVar18 == 0)) goto code_r0x029f3c84;
			if ((uint)pSVar17.Length < 3) goto code_r0x029f3c80;
			pSVar17[2] = pIVar13;
			func_0x026009b8(pSVar17.m_Items + 2,pIVar13);
			if (x == null) {
				SStack_a8.Item1._0_1_ = false;
				SStack_a8.Item1._1_3_ = 0;
				SStack_a8.Item1._4_4_ = 0;
			}
			else {
				SStack_a8.Item1 = 0x0;
				System_Nullable<int>.ctor(&SStack_a8,(int)x[1].m_CachedPtr, Method_System_Nullable<int>__ctor__);
			}
			pIVar13 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_a8);
			if ((pIVar13 != null) && (lVar18 = func_0x02600b70(pIVar13,(((pSVar17.obj).klass)._1).element_class), lVar18 == 0)) goto code_r0x029f3c84;
			if ((uint)pSVar17.Length < 4) goto code_r0x029f3c80;
			pSVar17[3] = pIVar13;
			func_0x026009b8(pSVar17.m_Items + 3,pIVar13);
			pSVar16 = (this._e_5__12).Item2;
			if ((pSVar16 != null) && (lVar18 = func_0x02600b70(pSVar16,(((pSVar17.obj).klass)._1).element_class), lVar18 == 0)) goto code_r0x029f3c84;
			if ((uint)pSVar17.Length < 5) goto code_r0x029f3c80;
			pSVar17[4] = pSVar16;
			func_0x026009b8(pSVar17.m_Items + 4,pSVar16);
			pSVar15 = System_String.Format(pSVar15,pSVar17);
			if (__this_02 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,in_x3);
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			iVar6 = pWVar29._ZoneTicks_k__BackingField;
			iVar22 = this._ticks_5__14;
			pSVar15 = System_String.Concat((this._e_5__12).Item1,": haptic tick entering the pouch zone");
			if (__this_02 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,iVar22 < iVar6,pSVar15,in_x3);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = this._pouchSnd_5__15;
			iVar22 = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField;
			pSVar15 = System_String.Concat((this._e_5__12).Item2,": pouch sound once");
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,iVar22 == iVar6 + 1,pSVar15,in_x3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
			pUVar10 = 0x0;
			if (bVar4) {
				if ((this._r_5__3 == null) || (__this_01 == null)) break;
				pUVar10 = Wardraft_Interaction_Grabbable.SnapPointFor(__this_01,this._r_5__3.left);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar4) {
				if (__this_01 == null) break;
				bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_01);
				if (!bVar4) goto code_r0x029f3880;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar10,null);
				if (bVar4) {
					bVar4 = true;
				}
				else {
					if (pUVar10 == null) break;
					UVar37 = UnityEngine_Transform.get_position(pUVar10);
					if (((this._r_5__3 == null) || (pWVar30 = this._r_5__3.left, pWVar30 == null)) || (pUVar10 = UnityEngine_Component.get_transform(pWVar30), pUVar10 == null)) break;
					UVar38 = UnityEngine_Transform.get_position(pUVar10);
					fVar36 = UVar37.x - UVar38.x;
					fVar35 = UVar37.y - UVar38.y;
					fVar34 = UVar37.z - UVar38.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = SQRT(fVar34 * fVar34 + fVar36 * fVar36 + fVar35 * fVar35) < 0.002;
				}
			}
			else {
		code_r0x029f3880:
				bVar4 = false;
			}
			pSVar15 = System_String.Concat((this._e_5__12).Item2,": in the normal mag / shell hold");
			if (__this_02 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,in_x3);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar19 = Wardraft_Holster_AmmoPouch_TypeInfo;
			this._putSnd_5__17 = Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField;
			if ((pWVar19._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar19 = Wardraft_Holster_AmmoPouch_TypeInfo;
			}
			this._pullSnd_5__18 = pWVar19.static_fields._PouchSoundsPlayed_k__BackingField;
			if (this._r_5__3 == null) break;
			pWVar30 = this._r_5__3.left;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,false,pSVar15);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar6 = 0xb;
			goto code_r0x029f3b80;
		case 0xb:
			this.__1__state = -1;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_08;
			}
			pSVar12 = Wardraft_Dev_HolsterSelfTest.Frames(2,method);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar6 = 0xc;
			goto code_r0x029f3b80;
		case 0xc:
			pWVar32 = this._item_5__16;
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar32,null);
			pSVar15 = System_String.Concat((this._e_5__12).Item2,": let go at the pouch = put away (removed)");
			if (__this_02 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,in_x3);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField == this._putSnd_5__17 + 1) {
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField == this._pullSnd_5__18;
			}
			else {
				bVar4 = false;
			}
			pSVar15 = System_String.Concat((this._e_5__12).Item2,": put-back sound once (its own sound, not the take-out one)");
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,in_x3);
			if ((this._r_5__3 == null) || (pWVar30 = this._r_5__3.right, pWVar30 == null)) break;
			Wardraft_Interaction_HandGrabber.DropHeld(pWVar30);
			if (this._net_5__2 == null) break;
			Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__2,this._gun_5__13);
			this._gun_5__13 = 0x0;
			func_0x026009b8(&this._gun_5__13,0);
			this._item_5__16 = 0x0;
			func_0x026009b8(&this._item_5__16,0);
			(this._e_5__12).Item1 = 0x0;
			(this._e_5__12).Item2 = 0x0;
			*(undefined8 *)&(this._e_5__12).Item3 = 0;
			uVar23 = this.__7__wrap10 + 1;
			this.__7__wrap10 = uVar23;
		code_r0x029f2e08:
			ppSVar11 = &this.__7__wrap9;
			pSVar28 = *ppSVar11;
			if (pSVar28 != null) {
				uVar1 = (uint)pSVar28.Length;
				if ((int)uVar23 < (int)uVar1) {
					if (uVar1 <= uVar23) {
		code_r0x029f3c80:
						ThrowIndexOutOfRangeException();
					}
					uVar3 = *(undefined4 *)&pSVar28[(int)uVar23].field_0x14;
					pSVar16 = pSVar28[(int)uVar23].Item2;
					pSVar15 = pSVar28[(int)uVar23].Item1;
					(this._e_5__12).Item3 = pSVar28[(int)uVar23].Item3;
					*(undefined4 *)&(this._e_5__12).field_0x14 = uVar3;
					(this._e_5__12).Item2 = pSVar16;
					(this._e_5__12).Item1 = pSVar15;
					func_0x026009b8(&this._e_5__12,0);
					if (__this_02 != null) {
						pWVar32 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_02,this._net_5__2,(this._e_5__12).Item1, 0x0,this._area_5__5,-1,in_x5);
						this._gun_5__13 = pWVar32;
						func_0x026009b8();
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar6 = 7;
						goto code_r0x029f3b80;
					}
				}
				else {
					*ppSVar11 = 0x0;
					func_0x026009b8(ppSVar11,0);
					if (__this_02 != null) {
						pWVar32 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_02,this._net_5__2,"Glock", 0x0,this._area_5__5,-1,in_x5);
						this._glock_5__6 = pWVar32;
						func_0x026009b8();
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar6 = 0xd;
		code_r0x029f3b80:
						this.__1__state = iVar6;
						return true;
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (((this._r_5__3 == null) || (this._glock_5__6 == null)) || (pWVar30 = this._r_5__3.right, pWVar30 == null)) break;
			in_x2 = 0x0;
			Wardraft_Interaction_HandGrabber.ForceGrab(pWVar30, this._glock_5__6._Grabbable_k__BackingField);
			pWVar26 = this._r_5__3;
			if ((pWVar26 == null) || (pWVar26.pouch == null)) break;
			iVar6 = pWVar26.pouch._Pulled_k__BackingField;
			this.__7__wrap10 = 0;
			this._pulled0_5__7 = iVar6;
			goto code_r0x029f284c;
		case 0xe:
			this.__1__state = -1;
			if (this._r_5__3 != null) {
				pWVar30 = this._r_5__3.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,false,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 0xf;
				goto code_r0x029f3b80;
			}
			break;
		case 0xf:
			pWVar26 = this._r_5__3;
			this.__1__state = -1;
			iVar6 = this.__7__wrap10 + 1;
			this.__7__wrap10 = iVar6;
			if (pWVar26 == null) break;
			if (0xb < iVar6) {
				pWVar29 = pWVar26.pouch;
				if (pWVar29 == null) break;
				if (pWVar29._Pulled_k__BackingField - this._pulled0_5__7 == 0xc) {
					iVar6 = Wardraft_Holster_AmmoPouch.get_TrackedCount(pWVar29);
					bVar4 = iVar6 == 0;
				}
				else {
					bVar4 = false;
				}
				if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
				SStack_a8.Item1 =  CONCAT44(SStack_a8.Item1._4_4_,pWVar29._Pulled_k__BackingField - this._pulled0_5__7);
				pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_a8);
				pSVar15 = System_String.Format("unlimited: 12 pulls in a row ({0}), all put back",pIVar13);
				if (__this_02 == null) break;
				Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,in_x3);
				if (this._s_5__4 == null) break;
				fVar34 = this._s_5__4.looseLifetime;
				this.__7__wrap10 = 0;
				this._oldLife_5__8 = fVar34;
				goto code_r0x029f3a00;
			}
		code_r0x029f284c:
			pWVar30 = pWVar26.left;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,true,in_x2);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar6 = 0xe;
		code_r0x029f2b04:
			this.__1__state = iVar6;
			return true;
		case 0x10:
			this.__1__state = -1;
			if (this._r_5__3 != null) {
				pWVar30 = this._r_5__3.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,true,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 0x11;
				goto code_r0x029f2b04;
			}
			break;
		case 0x11:
			pWVar26 = this._r_5__3;
			this.__1__state = -1;
			if ((pWVar26 != null) && (pWVar26.rig != null)) {
				pWVar30 = pWVar26.left;
				pUVar10 = UnityEngine_Component.get_transform(pWVar26.rig);
				if (pUVar10 != null) {
					UVar37 = UnityEngine_Transform.TransformPoint(pUVar10,-0.4,0.2,0.5);
					pMVar21 = extraout_x1_09;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar21 = extraout_x1_10;
					}
					pSVar12 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar30,UVar37,pMVar21);
					this.__2__current = pSVar12;
					func_0x026009b8(&this.__2__current,pSVar12);
					iVar6 = 0x12;
					goto code_r0x029f3b80;
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if (this._r_5__3 != null) {
				pWVar30 = this._r_5__3.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,false,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 0x13;
				goto code_r0x029f3b80;
			}
			break;
		case 0x13:
			this.__1__state = -1;
			iVar6 = this.__7__wrap10 + 1;
			this.__7__wrap10 = iVar6;
			if (7 < iVar6) {
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_11;
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Frames(3,method);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 0x14;
				goto code_r0x029f3b80;
			}
		code_r0x029f3a00:
			pWVar26 = this._r_5__3;
			if ((pWVar26 == null) || (pWVar26.pouch == null)) break;
			pWVar30 = pWVar26.left;
			UVar37 = Wardraft_Holster_AmmoPouch.get_ZoneCenterWorld(pWVar26.pouch);
			pMVar21 = extraout_x1_27;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_28;
			}
			pSVar12 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar30,UVar37,pMVar21);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar6 = 0x10;
			goto code_r0x029f3b80;
		case 0x14:
			this.__1__state = -1;
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			iVar6 = Wardraft_Holster_AmmoPouch.get_LooseCount(pWVar29);
			if (this._s_5__4 == null) break;
			iVar22 = this._s_5__4.maxLoose;
			if (iVar22 < iVar6) {
		code_r0x029f2a80:
				bVar4 = false;
			}
			else {
				if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
				iVar6 = Wardraft_Holster_AmmoPouch.get_LooseCount(pWVar29);
				if (this._s_5__4 == null) break;
				iVar22 = this._s_5__4.maxLoose;
				if (iVar6 < iVar22 + -1) goto code_r0x029f2a80;
				if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
				bVar4 = 8 - iVar22 <= pWVar29._Expired_k__BackingField;
			}
			SStack_a8.Item1 = CONCAT44(SStack_a8.Item1._4_4_,iVar22);
			pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_a8);
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			iVar6 = Wardraft_Holster_AmmoPouch.get_LooseCount(pWVar29);
			SStack_d8.Item1 = CONCAT44(SStack_d8.Item1._4_4_,iVar6);
			pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_d8);
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			SStack_108.Item1 = CONCAT44(SStack_108.Item1._4_4_,pWVar29._Expired_k__BackingField);
			arg2 = func_0x02600b74(int_TypeInfo,&SStack_108);
			pSVar15 = System_String.Format("anti-spam: at most {0} loose pouch mags ({1} loose, {2} removed, oldest first)",pIVar13,pIVar14,arg2);
			if (__this_02 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,arg2);
			if (this._s_5__4 == null) break;
			this._s_5__4.looseLifetime = 1.0;
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,1.3);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar6 = 0x15;
			goto code_r0x029f3b80;
		case 0x15:
			this.__1__state = -1;
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			iVar6 = Wardraft_Holster_AmmoPouch.get_LooseCount(pWVar29);
			if (iVar6 == 0) {
				if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
				iVar6 = Wardraft_Holster_AmmoPouch.get_TrackedCount(pWVar29);
				bVar4 = iVar6 == 0;
			}
			else {
				bVar4 = false;
			}
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			iVar6 = Wardraft_Holster_AmmoPouch.get_LooseCount(pWVar29);
			SStack_d8.Item1 = CONCAT44(SStack_d8.Item1._4_4_,iVar6);
			pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_d8);
			pSVar15 = System_String.Format("loose pouch mags vanish after the lifetime ({0} left)",pIVar13);
			if (__this_02 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,in_x3);
			if (this._s_5__4 == null) break;
			this._s_5__4.looseLifetime = this._oldLife_5__8;
			SStack_a8.Item1 = 0x0;
			System_Nullable<Int32Enum>.ctor(&SStack_a8,1, Method_System_Nullable<PouchMode>__ctor__);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pIVar13 = SStack_a8.Item1;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Holster_AmmoPouch._ModeOverride_k__BackingField = (System_Nullable_PouchMode__o)pIVar13;
			if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
			Wardraft_Holster_AmmoPouch.Refill(pWVar29);
			iVar6 = 0;
			this._got_5__9 = 0;
			this.__7__wrap10 = 0;
			goto code_r0x029f3144;
		case 0x16:
			this.__1__state = -1;
			if (this._r_5__3 != null) {
				pWVar30 = this._r_5__3.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,true,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 0x17;
				goto code_r0x029f2b04;
			}
			break;
		case 0x17:
			pWVar26 = this._r_5__3;
			this.__1__state = -1;
			if ((pWVar26 != null) && (pWVar30 = pWVar26.left, pWVar30 != null)) {
				if (pWVar30._Held_k__BackingField != null) {
					this._got_5__9 = this._got_5__9 + 1;
				}
				if ((pWVar26.rig != null) && (pUVar10 = UnityEngine_Component.get_transform(pWVar26.rig), pUVar10 != null)) {
					UVar37 = UnityEngine_Transform.TransformPoint(pUVar10,-0.4,0.2,0.5);
					pMVar21 = extraout_x1_12;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar21 = extraout_x1_13;
					}
					pSVar12 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar30,UVar37,pMVar21);
					this.__2__current = pSVar12;
					func_0x026009b8(&this.__2__current,pSVar12);
					iVar6 = 0x18;
					goto code_r0x029f3b80;
				}
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if (this._r_5__3 != null) {
				pWVar30 = this._r_5__3.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar30,false,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar6 = 0x19;
				goto code_r0x029f3b80;
			}
			break;
		case 0x19:
			this.__1__state = -1;
			iVar6 = this.__7__wrap10 + 1;
			this.__7__wrap10 = iVar6;
		code_r0x029f3144:
			if (this._s_5__4 == null) break;
			iVar22 = this._s_5__4.limitedCount;
			if (iVar22 + 2 <= iVar6) {
				if (this._got_5__9 == iVar22) {
					if ((this._r_5__3 == null) || (pWVar29 = this._r_5__3.pouch, pWVar29 == null)) break;
					bVar4 = pWVar29._Remaining_k__BackingField == 0;
				}
				else {
					bVar4 = false;
				}
				SStack_a8.Item1 = CONCAT44(SStack_a8.Item1._4_4_,iVar22);
				pIVar13 = func_0x02600b74(int_TypeInfo,&SStack_a8);
				SStack_d8.Item1 = CONCAT44(SStack_d8.Item1._4_4_,this._got_5__9);
				pIVar14 = func_0x02600b74(int_TypeInfo,&SStack_d8);
				pMVar21 = 0x0;
				pSVar15 = System_String.Format("limited mode: exactly {0} mags per life ({1})",pIVar13,pIVar14);
				if (__this_02 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar4,pSVar15,pMVar21);
					if ((this._r_5__3 != null) && (pWVar29 = this._r_5__3.pouch, pWVar29 != null)) {
						Wardraft_Holster_AmmoPouch.Refill(pWVar29);
						if ((this._r_5__3 != null) && ((pWVar29 = this._r_5__3.pouch, pWVar29 != 0x0 && (this._s_5__4 != null)))) {
							Wardraft_Dev_HolsterSelfTest.Check(__this_02, pWVar29._Remaining_k__BackingField == this._s_5__4.limitedCount, "limited mode: refilled on respawn",pMVar21);
							if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar27 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
							(pWVar27._ModeOverride_k__BackingField).hasValue = false;
							*(undefined3 *)&(pWVar27._ModeOverride_k__BackingField).field_0x1 = 0;
							(pWVar27._ModeOverride_k__BackingField).value = 0;
							iVar6 = Wardraft_Holster_AmmoPouch.get_Mode();
							Wardraft_Dev_HolsterSelfTest.Check(__this_02,iVar6 == 0,"default mode (this deathmatch) = unlimited",pMVar21);
							if ((this._r_5__3 != null) && (pWVar30 = this._r_5__3.right, pWVar30 != null)) {
								Wardraft_Interaction_HandGrabber.DropHeld(pWVar30);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar6 = 0x1a;
								goto code_r0x029f3b80;
							}
						}
					}
				}
				break;
			}
			pWVar26 = this._r_5__3;
			if ((pWVar26 == null) || (pWVar26.pouch == null)) break;
			pWVar30 = pWVar26.left;
			UVar37 = Wardraft_Holster_AmmoPouch.get_ZoneCenterWorld(pWVar26.pouch);
			pMVar21 = extraout_x1_25;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar21 = extraout_x1_26;
			}
			pSVar12 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar30,UVar37,pMVar21);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar6 = 0x16;
			goto code_r0x029f3b80;
		case 0x1a:
			this.__1__state = -1;
			return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<PartB>d__43_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<PartC>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1137
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HolsterSelfTest <>4__this; // 0x20
	private HolsterSelfTest.World <A>5__2; // 0x28
	private HolsterSelfTest.World <B>5__3; // 0x30
	private HolsterSelfTest.World <C>5__4; // 0x38
	private HolsterSelfTest.Rig <me>5__5; // 0x40
	private NetworkedGrabbable <mag>5__6; // 0x48
	private NetworkedGrabbable <gun>5__7; // 0x50
	private NetworkedGrabbable <bGun>5__8; // 0x58
	private int <bStows0>5__9; // 0x60
	private int <bDraws0>5__10; // 0x64
	private HolsterSelfTest.Rig <bA>5__11; // 0x68
	private Vector3 <relA>5__12; // 0x70
	private int <msgA>5__13; // 0x7C
	private int <msgB>5__14; // 0x80
	private NetworkedGrabbable <cGun>5__15; // 0x88
	private int <pouchSounds0>5__16; // 0x90
	private NetworkedGrabbable <bLeft>5__17; // 0x98
	private int <putBack0>5__18; // 0xA0
	private NetworkedGrabbable <dropped>5__19; // 0xA8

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
		ushort uVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_Dev_FakeItemServer_o *__this_00;
		System_Int32_array *everyone;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Rigidbody_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Network_Items_ItemNetwork_o *pWVar9;
		Wardraft_Weapons_Magazine_o *pWVar10;
		System_Collections_IEnumerator_o *pSVar11;
		Wardraft_Interaction_HandGrabber_o *pWVar12;
		Il2CppObject *pIVar13;
		Wardraft_Player_PlayerModelRig_o *pWVar14;
		VirtualInvokeData *pVVar15;
		System_String_o *pSVar16;
		UnityEngine_Transform_o *pUVar17;
		Wardraft_Holster_GunSlots_o *__this_01;
		Wardraft_Weapons_Magazine_o *y;
		System_Object_array *pSVar18;
		UnityEngine_GameObject_o *__this_02;
		System_Collections_Generic_Dictionary_int__HolsterSelfTest_Rig__o *pSVar19;
		Il2CppObject *pIVar20;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		char cVar21;
		Wardraft_Dev_HolsterSelfTest_Rig_o *pWVar22;
		Wardraft_Interaction_Grabbable_o *pWVar23;
		System_Collections_Generic_List_HolsterSelfTest_Rig__o *pSVar24;
		System_Collections_Generic_List_HolsterSelfTest_World__o *pSVar25;
		System_Collections_Generic_Dictionary_int__int__c *pSVar26;
		Wardraft_Network_Items_NetworkedGun_o *pWVar27;
		Wardraft_Weapons_Gun_o *pWVar28;
		Wardraft_Weapons_MagazineWell_o *pWVar29;
		ulong uVar30;
		int *piVar31;
		Wardraft_Dev_HolsterSelfTest_o *__this_03;
		Wardraft_Dev_HolsterSelfTest_Rig_o **ppWVar32;
		Wardraft_Dev_FakeItemServer_o **ppWVar33;
		Il2CppClass *x;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar34;
		Wardraft_Dev_HolsterSelfTest_World_o *pWVar35;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar36;
		System_Collections_Generic_Dictionary_int__int__o *pSVar37;
		Wardraft_Network_Items_NetworkedGrabbable_o *x_00;
		Wardraft_Interaction_Grabbable_o *y_00;
		byte bVar38;
		Wardraft_Dev_HolsterSelfTest_World_o **ppWVar39;
		Wardraft_Interaction_HandGrabber_o *y_01;
		uint uVar40;
		Wardraft_Dev_HolsterSelfTest_World_o **ppWVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		float fVar55;
		float fVar56;
		float fVar57;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o UVar58;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar59;
		UnityEngine_Quaternion_o UVar60;
		System_Collections_Generic_List_T__o *pSStack_200;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_1f8;
		Il2CppObject *pIStack_1f0;
		bool bStack_1e8;
		undefined7 uStack_1e7;
		Wardraft_Interaction_HandGrabber_o *pWStack_1e0;
		int iStack_1d8;
		undefined4 uStack_1d4;
		System_Collections_Generic_List_T__o *pSStack_1d0;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_1c8;
		Il2CppObject *pIStack_1c0;
		bool bStack_1b8;
		undefined7 uStack_1b7;
		Wardraft_Interaction_HandGrabber_o *pWStack_1b0;
		int iStack_1a8;
		undefined4 uStack_1a4;
		System_Collections_Generic_List_T__o *pSStack_1a0;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_198;
		Il2CppObject *pIStack_190;
		bool bStack_188;
		undefined7 uStack_187;
		Wardraft_Interaction_HandGrabber_o *pWStack_180;
		int iStack_178;
		undefined4 uStack_174;
		System_Collections_Generic_List_T__o *pSStack_170;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_168;
		Il2CppObject *pIStack_160;
		bool bStack_158;
		undefined7 uStack_157;
		Wardraft_Interaction_HandGrabber_o *pWStack_150;
		int iStack_148;
		undefined4 uStack_144;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_140;
		undefined1 auStack_110 [8];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_108;
		Il2CppObject *pIStack_100;
		undefined8 uStack_f8;
		Wardraft_Interaction_HandGrabber_o *pWStack_f0;
		undefined8 uStack_e8;
		undefined1 auStack_e0 [8];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_d8;
		Il2CppObject *pIStack_d0;
		undefined8 uStack_c0;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_b8;
		Il2CppObject *pIStack_b0;
		undefined8 uStack_a8;
		Wardraft_Interaction_HandGrabber_o *pWStack_a0;
		undefined8 uStack_98;
		float fStack_48;
		int iStack_44;

		_fStack_48 = 0;
		auStack_e0 = (undefined1  [8])0x0;
		pWStack_d8 = 0x0;
		uStack_a8._0_1_ = false;
		uStack_a8._1_7_ = 0;
		pIStack_b0 = 0x0;
		uStack_98._0_4_ = 0;
		uStack_98._4_4_ = 0;
		pWStack_a0 = 0x0;
		pWStack_b8 = 0x0;
		uStack_c0 = 0x0;
		pIStack_d0 = 0x0;
		if (0x1c < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_03 != null) && (__this_03.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_03.report,"C. Network (3 simulated players, 40 ms each way)");
				__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
				Wardraft_Dev_FakeItemServer.ctor(__this_00);
				ppWVar33 = &__this_03.server;
				*ppWVar33 = __this_00;
				func_0x026009b8(ppWVar33,__this_00);
				everyone = func_0x02600adc(int___TypeInfo,3);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(everyone, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
				origin.z = 8000.0;
				origin.x = 8000.0;
				origin.y = 300.0;
				pWVar35 = Wardraft_Dev_HolsterSelfTest.MakeWorld(__this_03,"A",1,origin,everyone);
				ppWVar41 = &this._A_5__2;
				*ppWVar41 = pWVar35;
				func_0x026009b8(ppWVar41,pWVar35);
				origin_00.z = 8000.0;
				origin_00.x = 8100.0;
				origin_00.y = 300.0;
				pWVar35 = Wardraft_Dev_HolsterSelfTest.MakeWorld(__this_03,"B",2,origin_00,everyone);
				ppWVar39 = &this._B_5__3;
				*ppWVar39 = pWVar35;
				func_0x026009b8(ppWVar39,pWVar35);
				origin_01.z = 8000.0;
				origin_01.x = 8200.0;
				origin_01.y = 300.0;
				pWVar35 = Wardraft_Dev_HolsterSelfTest.MakeWorld(__this_03,"C",3,origin_01,everyone);
				this._C_5__4 = pWVar35;
				func_0x026009b8();
				if ((*ppWVar41 != null) && (*ppWVar33 != null)) {
					Wardraft_Dev_FakeItemServer.Join(*ppWVar33,(*ppWVar41).client);
					if ((*ppWVar39 != null) && (*ppWVar33 != null)) {
						Wardraft_Dev_FakeItemServer.Join(*ppWVar33,(*ppWVar39).client);
						pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
						this.__2__current = pIVar20;
						func_0x026009b8(&this.__2__current,pIVar20);
						this.__1__state = 1;
						return true;
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (this._A_5__2 != null) {
				pWVar22 = Wardraft_Dev_HolsterSelfTest_World.get_Me(this._A_5__2);
				ppWVar32 = &this._me_5__5;
				*ppWVar32 = pWVar22;
				func_0x026009b8(ppWVar32,pWVar22);
				if ((*ppWVar32 != null) && (pUVar17 = (*ppWVar32).root, pUVar17 != null)) {
					UVar59 = UnityEngine_Transform.get_position(pUVar17);
					if (this._A_5__2 != null) {
						pWVar9 = this._A_5__2.core;
						pWStack_b8 = 0x0;
						uStack_c0 = 0x1;
						uStack_a8._0_1_ = true;
						uStack_a8._1_7_ = 0;
						uStack_98._0_4_ = 0;
						uStack_98._4_4_ = 0;
						pWStack_a0 = 0x0;
						pIStack_b0 = 0x900000000;
						pWStack_108 = 0x0;
						auStack_110 = (undefined1  [8])0x1;
						uStack_f8._0_1_ = true;
						uStack_f8._1_7_ = 0;
						pIStack_100 = 0x900000000;
						uStack_e8._0_4_ = 0;
						uStack_e8._4_4_ = 0;
						pWStack_f0 = 0x0;
						if (pWVar9 != null) {
							fVar42 = UVar59.x + 2.0;
							WStack_140.insertMag = 0x0;
							WStack_140.holdStill = true;
							WStack_140._1_3_ = 0;
							WStack_140.tag = 0;
							WStack_140.exactPose = true;
							WStack_140._25_7_ = 0;
							WStack_140.chambered = false;
							WStack_140._17_3_ = 0;
							WStack_140.rounds = 9;
							fVar45 = UVar59.y + 1.2;
							fVar48 = UVar59.z + 0.6;
							WStack_140.reserve = 0;
							WStack_140._44_4_ = 0;
							WStack_140.grabWith = 0x0;
							UVar59.y = fVar45;
							UVar59.x = fVar42;
							UVar59.z = fVar48;
							pWVar36 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"TEC9Mag",UVar59, UnityEngine_Quaternion.identityQuaternion, &WStack_140);
							ppWVar34 = &this._mag_5__6;
							*ppWVar34 = pWVar36;
							func_0x026009b8(ppWVar34,pWVar36);
							if (this._A_5__2 != null) {
								pWVar9 = this._A_5__2.core;
								UVar60 = UnityEngine_Quaternion.identityQuaternion;
								pIStack_b0 = 0x0;
								uStack_98._0_4_ = 0;
								uStack_98._4_4_ = 0;
								pWStack_a0 = 0x0;
								uStack_c0 = 0x1;
								uStack_a8._0_1_ = true;
								uStack_a8._1_7_ = 0;
								pWStack_b8 = *ppWVar34;
								func_0x026009b8((ulong)&uStack_c0 | 8);
								pIStack_b0 = CONCAT71(pIStack_b0._1_7_,1);
								pWStack_168 = pWStack_b8;
								pSStack_170 = uStack_c0;
								bStack_158 = uStack_a8._0_1_;
								uStack_157 = uStack_a8._1_7_;
								pIStack_160 = pIStack_b0;
								iStack_148 = (int)uStack_98;
								uStack_144 = uStack_98._4_4_;
								pWStack_150 = pWStack_a0;
								if (pWVar9 != null) {
									pWStack_198 = pWStack_b8;
									pSStack_1a0 = uStack_c0;
									bStack_188 = uStack_a8._0_1_;
									uStack_187 = uStack_a8._1_7_;
									pIStack_190 = pIStack_b0;
									iStack_178 = (int)uStack_98;
									uStack_174 = uStack_98._4_4_;
									pWStack_180 = pWStack_a0;
									position.y = fVar45;
									position.x = fVar42;
									position.z = fVar48;
									pWVar36 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"TEC9",position,UVar60,  &pSStack_1a0);
									this._gun_5__7 = pWVar36;
									func_0x026009b8();
									pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
									this.__2__current = pIVar20;
									func_0x026009b8(&this.__2__current,pIVar20);
									iVar4 = 2;
									goto code_r0x029f6900;
								}
							}
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((this._me_5__5 != null) && (pWVar12 = this._me_5__5.right, pWVar12 != null)) {
				pUVar17 = UnityEngine_Component.get_transform(pWVar12);
				if ((this._gun_5__7 != null) && (((pWVar23 = this._gun_5__7._Grabbable_k__BackingField, pWVar23 != 0x0 && (pUVar8 = pWVar23.snapPoint, pUVar8 != null)) && (UVar59 = UnityEngine_Transform.get_position(pUVar8), pUVar17 != null)))) {
					UnityEngine_Transform.set_position(pUVar17,UVar59);
					if ((this._me_5__5 != null) && (this._gun_5__7 != null)) {
						pWVar12 = this._me_5__5.right;
						pWVar23 = this._gun_5__7._Grabbable_k__BackingField;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar12,pWVar23);
						this.__2__current = pSVar11;
						func_0x026009b8(&this.__2__current,pSVar11);
						iVar4 = 3;
						goto code_r0x029f6900;
					}
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
			this.__2__current = pIVar20;
			func_0x026009b8(&this.__2__current,pIVar20);
			iVar4 = 4;
			goto code_r0x029f533c;
		case 4:
			this.__1__state = -1;
			pWVar35 = this._B_5__3;
			pWVar36 = this._gun_5__7;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
			}
			pWVar36 = Wardraft_Dev_HolsterSelfTest.Same(pWVar35,pWVar36);
			ppWVar34 = &this._bGun_5__8;
			*ppWVar34 = pWVar36;
			func_0x026009b8(ppWVar34,pWVar36);
			pWVar36 = *ppWVar34;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar3) {
				if ((*ppWVar34 == null) || (pWVar23 = (*ppWVar34)._Grabbable_k__BackingField, pWVar23 == null)) break;
				bVar3 = pWVar23._HeldElsewhere_k__BackingField != false;
			}
			else {
				bVar3 = false;
			}
			if (__this_03 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"B sees A holding the TEC-9");
				if ((((this._B_5__3 != null) && (pSVar19 = this._B_5__3.players, pSVar19 != null)) && (pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 != null)) && (pIVar20[3].klass != null)) {
					this._bStows0_5__9 = *(int *)((long)&((pIVar20[3].klass)._1).klass + 4);
					if (((this._B_5__3 != null) && (pSVar19 = this._B_5__3.players, pSVar19 != null)) && ((pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 != 0x0 && (pIVar20[3].klass != null)))) {
						pWVar22 = this._me_5__5;
						this._bDraws0_5__10 = *(int *)&((pIVar20[3].klass)._1).fields;
						if ((pWVar22 != null) && (pWVar22.slots != null)) {
							pWVar12 = pWVar22.right;
							UVar59 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar22.slots,1);
							if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar11 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar12,UVar59);
							this.__2__current = pSVar11;
							func_0x026009b8(&this.__2__current,pSVar11);
							iVar4 = 5;
							goto code_r0x029f6900;
						}
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if (this._me_5__5 == null) break;
			pWVar12 = this._me_5__5.right;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
			}
			pSVar11 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar12,false);
			this.__2__current = pSVar11;
			func_0x026009b8(&this.__2__current,pSVar11);
			iVar4 = 6;
			goto code_r0x029f6900;
		case 6:
			this.__1__state = -1;
			pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
			this.__2__current = pIVar20;
			func_0x026009b8(&this.__2__current,pIVar20);
			iVar4 = 7;
			goto code_r0x029f533c;
		case 7:
			this.__1__state = -1;
			if ((((this._B_5__3 == null) || (pSVar19 = this._B_5__3.players, pSVar19 == null)) || (pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == null)) || (pIVar20[3].klass == null)) break;
			if (*(int *)((long)&((pIVar20[3].klass)._1).klass + 4) == this._bStows0_5__9 + 1) {
				if (((this._B_5__3 == null) || (pSVar19 = this._B_5__3.players, pSVar19 == null)) || ((pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == 0x0 || (pIVar20[3].klass == null)))) break;
				bVar3 = *(int *)&((pIVar20[3].klass)._1).fields == this._bDraws0_5__10;
			}
			else {
				bVar3 = false;
			}
			if (((this._B_5__3 == null) || (pSVar19 = this._B_5__3.players, pSVar19 == null)) || ((pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == 0x0 || (pIVar20[3].klass == null)))) break;
			auStack_110._0_4_ = *(int *)((long)&((pIVar20[3].klass)._1).klass + 4) - this._bStows0_5__9;
			pIVar20 = func_0x02600b74(int_TypeInfo,auStack_110);
			pSVar16 = System_String.Format("B hears A's stow (holster sound once at A's shoulder, from the holder value only: {0})",pIVar20);
			if (__this_03 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,pSVar16);
			if (((__this_03.server == null) || (this._gun_5__7 == null)) || (pSVar37 = __this_03.server.properties, pSVar37 == null)) break;
			pSVar26 = pSVar37.klass;
			iVar4 = this._gun_5__7.itemId;
			uVar2._0_1_ = (pSVar26._2).rank;
			uVar2._1_1_ = (pSVar26._2).minimumAlignment;
			uVar30 = (ulong)uVar2;
			if (uVar30 != 0) {
				piVar31 = &((pSVar26._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar31 + -2)).interfaceType == System_Collections_Generic_IReadOnlyDictionary<int,_int>_TypeInfo) {
						pVVar15 = &(pSVar26.vtable)._0_Equals + *piVar31;
						goto code_r0x029f5d68;
					}
					uVar30 = uVar30 - 1;
					piVar31 = piVar31 + 4;
				} while (uVar30 != 0);
			}
			pVVar15 = (VirtualInvokeData *) func_0x025e35b8(pSVar37, System_Collections_Generic_IReadOnlyDictionary<int,_int>_TypeInfo,0);
		code_r0x029f5d68:
			(*pVVar15.methodPtr)(pSVar37,iVar4,&iStack_44,pVVar15.method);
			if ((this._gun_5__7 == null) || (pWVar23 = this._gun_5__7._Grabbable_k__BackingField, pWVar23 == null)) break;
			bVar3 = Wardraft_Interaction_Grabbable.get_StowedLocally(pWVar23);
			if (bVar3) {
				iVar4 = iStack_44;
				iVar5 = Wardraft_Network_Items_ItemNetwork.Encode(1,4);
				bVar3 = iVar4 == iVar5;
			}
			else {
				bVar3 = false;
			}
			auStack_110._0_4_ = iStack_44;
			pIVar20 = func_0x02600b74(int_TypeInfo,auStack_110);
			pSVar16 = System_String.Format("server: 'player 1 has it in the right slot' ({0})",pIVar20);
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,pSVar16);
			if ((this._bGun_5__8 == null) || (pWVar23 = this._bGun_5__8._Grabbable_k__BackingField, pWVar23 == null)) break;
			if ((pWVar23._IsStowed_k__BackingField == false) || (pWVar23._HeldElsewhere_k__BackingField == false)) {
				bVar3 = false;
			}
			else {
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Dev_HolsterSelfTest.AnyColliderOn(pWVar23);
				if (bVar3) {
					bVar3 = false;
				}
				else {
					if (((this._bGun_5__8 == null) || (pWVar23 = this._bGun_5__8._Grabbable_k__BackingField, pWVar23 == null)) || (pUVar7 = pWVar23.body, pUVar7 == null)) break;
					bVar3 = UnityEngine_Rigidbody.get_isKinematic(pUVar7);
				}
			}
			if (__this_03 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"B: on A's back, purely visual (no colliders, no physics)");
			if ((this._bGun_5__8 == null) || (this._B_5__3 == null)) break;
			pWVar23 = this._bGun_5__8._Grabbable_k__BackingField;
			pWVar22 = Wardraft_Dev_HolsterSelfTest_World.get_Me(this._B_5__3);
			if ((pWVar22 == null) || (pWVar23 == null)) break;
			bVar3 = Wardraft_Interaction_Grabbable.TryGetGrabDistance(pWVar23,pWVar22.right,&fStack_48);
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,(bool)(~bVar3 & 1),"B can't grab it off A's back");
			if ((this._B_5__3 == null) || (pSVar19 = this._B_5__3.players, pSVar19 == null)) break;
			pWVar22 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__);
			ppWVar32 = &this._bA_5__11;
			*ppWVar32 = pWVar22;
			func_0x026009b8(ppWVar32,pWVar22);
			if ((this._me_5__5 == null) || (pWVar14 = this._me_5__5.rig, pWVar14 == null)) break;
			pUVar17 = UnityEngine_Component.get_transform(pWVar14);
			if (((this._gun_5__7 == null) || (pUVar8 = UnityEngine_Component.get_transform(this._gun_5__7), pUVar8 == null)) || (UVar59 = UnityEngine_Transform.get_position(pUVar8), pUVar17 == null)) break;
			UVar59 = UnityEngine_Transform.InverseTransformPoint(pUVar17,UVar59);
			pWVar22 = this._bA_5__11;
			(this._relA_5__12).x = UVar59.x;
			(this._relA_5__12).y = UVar59.y;
			(this._relA_5__12).z = UVar59.z;
			if ((pWVar22 == null) || (pWVar14 = pWVar22.rig, pWVar14 == null)) break;
			pUVar17 = UnityEngine_Component.get_transform(pWVar14);
			if ((this._bGun_5__8 == null) || ((pUVar8 = UnityEngine_Component.get_transform(this._bGun_5__8), pUVar8 == 0x0 || (UVar59 = UnityEngine_Transform.get_position(pUVar8), pUVar17 == null)))) break;
			UVar59 = UnityEngine_Transform.InverseTransformPoint(pUVar17,UVar59);
			if ((this._me_5__5 == null) || ((pWVar14 = this._me_5__5.rig, pWVar14 == 0x0 || (pUVar17 = UnityEngine_Component.get_transform(pWVar14), pUVar17 == null)))) break;
			UVar60 = UnityEngine_Transform.get_rotation(pUVar17);
			UVar60 = UnityEngine_Quaternion.Inverse(UVar60);
			fVar55 = UVar60.w;
			fVar48 = UVar60.z;
			fVar45 = UVar60.y;
			fVar42 = UVar60.x;
			if ((this._gun_5__7 == null) || (pUVar17 = UnityEngine_Component.get_transform(this._gun_5__7), pUVar17 == null)) break;
			UVar60 = UnityEngine_Transform.get_rotation(pUVar17);
			fVar51 = UVar60.w;
			fVar56 = UVar60.z;
			fVar57 = UVar60.y;
			fVar54 = UVar60.x;
			if (((*ppWVar32 == null) || (pWVar14 = (*ppWVar32).rig, pWVar14 == null)) || (pUVar17 = UnityEngine_Component.get_transform(pWVar14), pUVar17 == null)) break;
			UVar60 = UnityEngine_Transform.get_rotation(pUVar17);
			UVar60 = UnityEngine_Quaternion.Inverse(UVar60);
			fVar52 = UVar60.w;
			fVar49 = UVar60.z;
			fVar46 = UVar60.y;
			fVar43 = UVar60.x;
			if ((this._bGun_5__8 == null) || (pUVar17 = UnityEngine_Component.get_transform(this._bGun_5__8), pUVar17 == null)) break;
			UVar60 = UnityEngine_Transform.get_rotation(pUVar17);
			fVar53 = UVar60.w;
			fVar50 = UVar60.z;
			fVar47 = UVar60.y;
			fVar44 = UVar60.x;
			fVar42 = (float)NEON_fminnm(ABS((((fVar55 * fVar51 - fVar42 * fVar54) - fVar45 * fVar57) - fVar48 * fVar56) * (((fVar52 * fVar53 - fVar43 * fVar44) - fVar46 * fVar47) - fVar49 * fVar50) + ((fVar42 * fVar57 + fVar55 * fVar56 + fVar48 * fVar51) - fVar45 * fVar54) * ((fVar43 * fVar47 + fVar52 * fVar50 + fVar49 * fVar53) - fVar46 * fVar44) + ((fVar45 * fVar56 + fVar55 * fVar54 + fVar42 * fVar51) - fVar48 * fVar57) * ((fVar46 * fVar50 + fVar52 * fVar44 + fVar43 * fVar53) - fVar49 * fVar47) + ((fVar48 * fVar54 + fVar55 * fVar57 + fVar45 * fVar51) - fVar42 * fVar56) * ((fVar49 * fVar44 + fVar52 * fVar47 + fVar46 * fVar53) - fVar43 * fVar50)),0x3f800000);
			fVar45 = 0.0;
			if (fVar42 <= 0.999999) {
				fVar42 = (float)func_0x05699b20();
				fVar45 = (fVar42 + fVar42) * 57.29578;
			}
			fVar42 = (this._relA_5__12).x;
			fVar55 = (this._relA_5__12).y;
			fVar48 = (this._relA_5__12).z;
			fVar42 = fVar42 - UVar59.x;
			fVar55 = fVar55 - UVar59.y;
			fVar48 = fVar48 - UVar59.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				cVar21 = cRam0000000005e09132;
			}
			else {
				cVar21 = '\x01';
			}
			fVar54 = (this._relA_5__12).x;
			fVar56 = (this._relA_5__12).y;
			fVar57 = (this._relA_5__12).z;
			if (cVar21 == '\0') {
				func_0x02600a0c(&System_Math_TypeInfo);
				cRam0000000005e09132 = '\x01';
			}
			fVar54 = fVar54 - UVar59.x;
			fVar56 = fVar56 - UVar59.y;
			fVar57 = fVar57 - UVar59.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_110._0_4_ = SQRT(fVar57 * fVar57 + fVar54 * fVar54 + fVar56 * fVar56) * 1000.0;
			pIVar20 = func_0x02600b74(float_TypeInfo,auStack_110);
			pSStack_170 = CONCAT44(pSStack_170._4_4_,fVar45);
			pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_170);
			pSVar16 = System_String.Format("B shows it slung on A's model at the same pose ({0:F2} mm, {1:F2} deg)",pIVar20,pIVar13);
			Wardraft_Dev_HolsterSelfTest.Check(__this_03, fVar45 < 0.5 && SQRT(fVar48 * fVar48 + fVar42 * fVar42 + fVar55 * fVar55) < 0.002, pSVar16);
			if (((this._bGun_5__8 == null) || (pWVar27 = this._bGun_5__8._Gun_k__BackingField, pWVar27 == null)) || ((pWVar28 = pWVar27.gun, pWVar28 == 0x0 || (pWVar29 = pWVar28.magazineWell, pWVar29 == null)))) break;
			pWVar10 = pWVar29._Current_k__BackingField;
			pWVar35 = this._B_5__3;
			pWVar36 = this._mag_5__6;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar36 = Wardraft_Dev_HolsterSelfTest.Same(pWVar35,pWVar36);
			if ((pWVar36 == null) || (pWVar36._Mag_k__BackingField == null)) break;
			y = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar36._Mag_k__BackingField);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar10,y);
			if (bVar3) {
				pWVar35 = this._B_5__3;
				pWVar36 = this._mag_5__6;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar36 = Wardraft_Dev_HolsterSelfTest.Same(pWVar35,pWVar36);
				if (((pWVar36 == null) || (pWVar36._Mag_k__BackingField == null)) || (pWVar10 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar36._Mag_k__BackingField), pWVar10 == null)) break;
				if (pWVar10._Rounds_k__BackingField != 9) goto code_r0x029f6744;
				if (((this._bGun_5__8 == null) || (pWVar27 = this._bGun_5__8._Gun_k__BackingField, pWVar27 == null)) || (pWVar28 = pWVar27.gun, pWVar28 == null)) break;
				bVar3 = pWVar28._HasRoundChambered_k__BackingField != false;
			}
			else {
		code_r0x029f6744:
				bVar3 = false;
			}
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"B: its state is there (mag in, 9 rounds, chambered)");
			if ((this._bGun_5__8 == null) || (pSVar18 = UnityEngine_Component.GetComponentsInChildren<object>(this._bGun_5__8,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar18 == null)) break;
			uVar1 = (uint)pSVar18.Length;
			if ((int)uVar1 < 1) {
				bVar3 = true;
			}
			else {
				uVar40 = 0;
				bVar38 = 0;
				do {
					if ((pSVar18[(int)uVar40] == null) || (__this_02 = UnityEngine_Component.get_gameObject(pSVar18[(int)uVar40]), __this_02 == null)) goto code_r0x029f6ae0;
					iVar4 = UnityEngine_GameObject.get_layer(__this_02);
					iVar5 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
					uVar1 = (uint)pSVar18.Length;
					uVar40 = uVar40 + 1;
					bVar38 = bVar38 | iVar4 == iVar5;
				} while ((int)uVar40 < (int)uVar1);
				bVar3 = (bool)(bVar38 ^ 1);
			}
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"B sees it (only the owner's own camera hides it)");
			if ((this._A_5__2 == null) || (pWVar9 = this._A_5__2.core, pWVar9 == null)) break;
			this._msgA_5__13 = pWVar9._MessagesSent_k__BackingField;
			if ((this._B_5__3 == null) || (pWVar9 = this._B_5__3.core, pWVar9 == null)) break;
			this._msgB_5__14 = pWVar9._MessagesSent_k__BackingField;
			if ((this._me_5__5 == null) || (pUVar17 = this._me_5__5.head, pUVar17 == null)) break;
			UVar59 = UnityEngine_Transform.get_position(pUVar17);
			UVar58.y = UVar59.y + 0.0;
			UVar58.x = UVar59.x + 0.4;
			UVar58.z = UVar59.z + 0.3;
			UnityEngine_Transform.set_position(pUVar17,UVar58);
			if (this._me_5__5 == null) break;
			pUVar17 = this._me_5__5.head;
			UVar60 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0xbf860a92) << 0x20));
			if (pUVar17 == null) break;
			UnityEngine_Transform.set_rotation(pUVar17,UVar60);
			pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar20,1.5);
			this.__2__current = pIVar20;
			func_0x026009b8(&this.__2__current,pIVar20);
			iVar4 = 8;
			goto code_r0x029f6900;
		case 8:
			this.__1__state = -1;
			if ((this._A_5__2 != null) && (pWVar9 = this._A_5__2.core, pWVar9 != null)) {
				iVar4 = pWVar9._MessagesSent_k__BackingField - this._msgA_5__13;
				if (iVar4 == 0) {
					if ((this._B_5__3 == null) || (pWVar9 = this._B_5__3.core, pWVar9 == null)) break;
					bVar3 = pWVar9._MessagesSent_k__BackingField == this._msgB_5__14;
				}
				else {
					bVar3 = false;
				}
				auStack_110._0_4_ = iVar4;
				pIVar20 = func_0x02600b74(int_TypeInfo,auStack_110);
				if ((this._B_5__3 != null) && (pWVar9 = this._B_5__3.core, pWVar9 != null)) {
					pSStack_170 =  CONCAT44(pSStack_170._4_4_, pWVar9._MessagesSent_k__BackingField - this._msgB_5__14);
					pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_170);
					pSVar16 = System_String.Format("while stowed: no item messages at all (A +{0}, B +{1}) even while A moves",pIVar20,pIVar13);
					if (__this_03 != null) {
						Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,pSVar16);
						if ((this._bA_5__11 != null) && (pWVar14 = this._bA_5__11.rig, pWVar14 != null))
						{
							pUVar17 = UnityEngine_Component.get_transform(pWVar14);
							if ((this._bGun_5__8 != null) && ((pUVar8 = UnityEngine_Component.get_transform(this._bGun_5__8), pUVar8 != 0x0 && (UVar59 = UnityEngine_Transform.get_position(pUVar8), pUVar17 != null)))) {
								UVar59 = UnityEngine_Transform.InverseTransformPoint(pUVar17,UVar59);
								fVar48 = (this._relA_5__12).x;
								fVar42 = (this._relA_5__12).y;
								fVar45 = (this._relA_5__12).z;
								fVar48 = fVar48 - UVar59.x;
								fVar42 = fVar42 - UVar59.y;
								fVar45 = fVar45 - UVar59.z;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Dev_HolsterSelfTest.Check(__this_03,SQRT(fVar45 * fVar45 + fVar48 * fVar48 + fVar42 * fVar42) < 0.002,"B: it moves / turns with A's torso");
								if ((this._C_5__4 != null) && (__this_03.server != null)) {
									Wardraft_Dev_FakeItemServer.Join(__this_03.server,this._C_5__4.client);
									pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar20,0.6);
									this.__2__current = pIVar20;
									func_0x026009b8(&this.__2__current,pIVar20);
									iVar4 = 9;
									goto code_r0x029f6900;
								}
							}
						}
					}
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			pWVar35 = this._C_5__4;
			pWVar36 = this._gun_5__7;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
			}
			pWVar36 = Wardraft_Dev_HolsterSelfTest.Same(pWVar35,pWVar36);
			ppWVar34 = &this._cGun_5__15;
			*ppWVar34 = pWVar36;
			func_0x026009b8(ppWVar34);
			pWVar36 = *ppWVar34;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar3) {
				pWVar36 = *ppWVar34;
				if ((pWVar36 == null) || (pWVar36._Grabbable_k__BackingField == null)) break;
				if (pWVar36._Grabbable_k__BackingField._IsStowed_k__BackingField == false) goto code_r0x029f5590;
				if (pWVar36.stowSlot == 1) {
					iVar4 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(pWVar36);
					if (iVar4 == 1) {
						if ((((*ppWVar34 == null) || (pWVar27 = (*ppWVar34)._Gun_k__BackingField, pWVar27 == null)) || (pWVar28 = pWVar27.gun, pWVar28 == null)) || (pWVar29 = pWVar28.magazineWell, pWVar29 == null)) break;
						pWVar10 = pWVar29._Current_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
						if (bVar3) {
							if (((*ppWVar34 == null) || (pWVar27 = (*ppWVar34)._Gun_k__BackingField, pWVar27 == null)) || ((pWVar28 = pWVar27.gun, pWVar28 == 0x0 || ((pWVar29 = pWVar28.magazineWell, pWVar29 == 0x0 || (pWVar10 = pWVar29._Current_k__BackingField, pWVar10 == null)))))) break;
							bVar3 = pWVar10._Rounds_k__BackingField == 9;
						}
						else {
							bVar3 = false;
						}
					}
					else {
						bVar3 = false;
					}
				}
				else {
					bVar3 = false;
				}
			}
			else {
		code_r0x029f5590:
				bVar3 = false;
			}
			if (__this_03 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"late joiner C sees it on A's right slot with its mag (9 rounds)");
			if ((((this._C_5__4 == null) || (pSVar19 = this._C_5__4.players, pSVar19 == null)) || (pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == null)) || ((pIVar20[3].klass == 0x0 || (__this_03 == null)))) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,*(int *)((long)&((pIVar20[3].klass)._1).klass + 4) == 0, "late joiner C: no stow sound for a gun that was already on the back");
			pWVar22 = this._me_5__5;
			if ((pWVar22 == null) || (pWVar22.slots == null)) break;
			pWVar12 = pWVar22.left;
			UVar59 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar22.slots,1);
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar12,UVar59);
			this.__2__current = pSVar11;
			func_0x026009b8(&this.__2__current,pSVar11);
			iVar4 = 10;
			goto code_r0x029f6900;
		case 10:
			this.__1__state = -1;
			if (this._me_5__5 != null) {
				pWVar12 = this._me_5__5.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
				}
				pSVar11 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar12,true);
				this.__2__current = pSVar11;
				func_0x026009b8(&this.__2__current,pSVar11);
				this.__1__state = 0xb;
				return true;
			}
			break;
		case 0xb:
			this.__1__state = -1;
			pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
			this.__2__current = pIVar20;
			func_0x026009b8(&this.__2__current,pIVar20);
			iVar4 = 0xc;
			goto code_r0x029f533c;
		case 0xc:
			this.__1__state = -1;
			if (((this._me_5__5 == null) || (pWVar12 = this._me_5__5.left, pWVar12 == null)) || (this._gun_5__7 == null)) break;
			pUVar6 = pWVar12._Held_k__BackingField;
			pWVar23 = this._gun_5__7._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			if (pUVar6 == null) {
		code_r0x029f4624:
				pUVar6 = 0x0;
			}
			else {
				bVar38 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((pUVar6.klass)._2).naturalAligment < bVar38) goto code_r0x029f4624;
				if (((pUVar6.klass)._2).typeHierarchy [(ulong)bVar38 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					pUVar6 = 0x0;
				}
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar6,pWVar23);
			if (bVar3) {
				pWVar36 = this._bGun_5__8;
				if ((pWVar36 == null) || (pWVar23 = pWVar36._Grabbable_k__BackingField, pWVar23 == null)) break;
				if (pWVar23._IsStowed_k__BackingField != false) goto code_r0x029f5eb0;
				if (pWVar23._HeldElsewhere_k__BackingField == false) {
					bVar3 = false;
				}
				else {
					iVar4 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(pWVar36);
					if (iVar4 == 1) {
						if ((this._cGun_5__15 == null) || (pWVar23 = this._cGun_5__15._Grabbable_k__BackingField, pWVar23 == null)) break;
						bVar3 = pWVar23._IsStowed_k__BackingField == false;
					}
					else {
						bVar3 = false;
					}
				}
			}
			else {
		code_r0x029f5eb0:
				bVar3 = false;
			}
			if (__this_03 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"A draws it: B and C see it in A's hand again");
				if ((((this._bGun_5__8 != null) && (pWVar27 = this._bGun_5__8._Gun_k__BackingField, pWVar27 != null)) && (pWVar28 = pWVar27.gun, pWVar28 != null)) && (pWVar29 = pWVar28.magazineWell, pWVar29 != null)) {
					pWVar10 = pWVar29._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
					if (bVar3) {
						if (((this._bGun_5__8 == null) || (pWVar27 = this._bGun_5__8._Gun_k__BackingField, pWVar27 == null)) || ((pWVar28 = pWVar27.gun, pWVar28 == 0x0 || ((pWVar29 = pWVar28.magazineWell, pWVar29 == 0x0 || (pWVar10 = pWVar29._Current_k__BackingField, pWVar10 == null)))))) break;
						bVar3 = pWVar10._Rounds_k__BackingField == 9;
					}
					else {
						bVar3 = false;
					}
					if (__this_03 != null) {
						Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"state still the same after the draw (B)");
						if ((((this._B_5__3 != null) && (pSVar19 = this._B_5__3.players, pSVar19 != null)) && (pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 != null)) && (pIVar20[3].klass != null)) {
							if (*(int *)&((pIVar20[3].klass)._1).fields == this._bDraws0_5__10 + 1) {
								if (((this._C_5__4 == null) || (pSVar19 = this._C_5__4.players, pSVar19 == null)) || ((pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == 0x0 || (pIVar20[3].klass == null)))) break;
								bVar3 = *(int *)&((pIVar20[3].klass)._1).fields == 1;
							}
							else {
								bVar3 = false;
							}
							Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"B and C hear A's draw (the draw sound, once)");
							pWVar22 = this._me_5__5;
							if ((pWVar22 != null) && (pWVar22.slots != null)) {
								pWVar12 = pWVar22.left;
								UVar59 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar22.slots,0);
								if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar11 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar12,UVar59);
								this.__2__current = pSVar11;
								func_0x026009b8(&this.__2__current,pSVar11);
								iVar4 = 0xd;
		code_r0x029f6900:
								this.__1__state = iVar4;
								return true;
							}
						}
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (this._me_5__5 != null) {
				pWVar12 = this._me_5__5.left;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
				}
				pSVar11 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar12,false);
				this.__2__current = pSVar11;
				func_0x026009b8(&this.__2__current,pSVar11);
				iVar4 = 0xe;
				goto code_r0x029f6900;
			}
			break;
		case 0xe:
			this.__1__state = -1;
			pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
			this.__2__current = pIVar20;
			func_0x026009b8(&this.__2__current,pIVar20);
			iVar4 = 0xf;
			goto code_r0x029f533c;
		case 0xf:
			pWVar36 = this._bGun_5__8;
			this.__1__state = -1;
			if ((pWVar36 != null) && (pWVar36._Grabbable_k__BackingField != null)) {
				if ((pWVar36._Grabbable_k__BackingField._IsStowed_k__BackingField == false) || (pWVar36.stowSlot != 0)) {
					bVar3 = false;
				}
				else {
					if ((((this._B_5__3 == null) || (pSVar19 = this._B_5__3.players, pSVar19 == null)) || (pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1, Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == null)) || (pIVar20[3].klass == null)) break;
					pWVar23 = Wardraft_Holster_GunSlots.Slot(pIVar20[3].klass,0);
					if (this._bGun_5__8 == null) break;
					y_00 = this._bGun_5__8._Grabbable_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar23,y_00);
				}
				if (__this_03 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"B: now on A's LEFT slot");
					if ((this._me_5__5 != null) && (__this_01 = this._me_5__5.slots, __this_01 != null)) {
						Wardraft_Holster_GunSlots.DropAll(__this_01);
						pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar20,0.8);
						this.__2__current = pIVar20;
						func_0x026009b8(&this.__2__current,pIVar20);
						iVar4 = 0x10;
						goto code_r0x029f6900;
					}
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if ((this._gun_5__7 == null) || (pWVar23 = this._gun_5__7._Grabbable_k__BackingField, pWVar23 == null)) break;
			if (pWVar23._IsStowed_k__BackingField == false) {
				if (pWVar23.body == null) break;
				bVar3 = UnityEngine_Rigidbody.get_isKinematic(pWVar23.body);
				if (bVar3) goto code_r0x029f42ac;
				if ((this._bGun_5__8 == null) || (pWVar23 = this._bGun_5__8._Grabbable_k__BackingField, pWVar23 == null)) break;
				if (pWVar23._IsStowed_k__BackingField == false) {
					if (pWVar23._HeldElsewhere_k__BackingField == false) {
						if ((((this._B_5__3 == null) || (pSVar19 = this._B_5__3.players, pSVar19 == null)) || (pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar19,1,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == null)) || (pIVar20[3].klass == null)) break;
						pWVar23 = Wardraft_Holster_GunSlots.Slot(pIVar20[3].klass,0);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(pWVar23,null);
					}
					else {
						bVar3 = false;
					}
				}
				else {
					bVar3 = false;
				}
			}
			else {
		code_r0x029f42ac:
				bVar3 = false;
			}
			if (__this_03 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"A's death drop: off the back for everybody, A simulates the fall");
			if (this._bGun_5__8 == null) break;
			pWVar35 = this._B_5__3;
			pUVar17 = UnityEngine_Component.get_transform(this._bGun_5__8);
			if ((pUVar17 == null) || (UVar59 = UnityEngine_Transform.get_position(pUVar17), pWVar35 == null)) break;
			UVar59 = Wardraft_Dev_HolsterSelfTest_World.Rel(pWVar35,UVar59);
			if (this._gun_5__7 == null) break;
			pWVar35 = this._A_5__2;
			pUVar17 = UnityEngine_Component.get_transform(this._gun_5__7);
			if ((pUVar17 == null) || (UVar58 = UnityEngine_Transform.get_position(pUVar17), pWVar35 == null)) break;
			UVar58 = Wardraft_Dev_HolsterSelfTest_World.Rel(pWVar35,UVar58);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (__this_03 == null) break;
			fVar42 = UVar59.x - UVar58.x;
			fVar45 = UVar59.y - UVar58.y;
			fVar48 = UVar59.z - UVar58.z;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,SQRT(fVar48 * fVar48 + fVar42 * fVar42 + fVar45 * fVar45) < 0.3, "B's copy follows A's falling gun");
			if (((this._gun_5__7 == null) || (pWVar23 = this._gun_5__7._Grabbable_k__BackingField, pWVar23 == null)) || (pUVar7 = pWVar23.body, pUVar7 == null)) break;
			UnityEngine_Rigidbody.set_isKinematic(pUVar7,true);
			if ((this._me_5__5 == null) || (pWVar12 = this._me_5__5.right, pWVar12 == null)) break;
			pUVar17 = UnityEngine_Component.get_transform(pWVar12);
			if (((this._gun_5__7 == null) || ((pWVar23 = this._gun_5__7._Grabbable_k__BackingField, pWVar23 == 0x0 || (pUVar8 = pWVar23.snapPoint, pUVar8 == null)))) || (UVar59 = UnityEngine_Transform.get_position(pUVar8), pUVar17 == null)) break;
			UnityEngine_Transform.set_position(pUVar17,UVar59);
			if ((this._me_5__5 == null) || (this._gun_5__7 == null)) break;
			pWVar12 = this._me_5__5.right;
			pWVar23 = this._gun_5__7._Grabbable_k__BackingField;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_Dev_HolsterSelfTest.Hold(pWVar12,pWVar23);
			this.__2__current = pSVar11;
			func_0x026009b8(&this.__2__current,pSVar11);
			iVar4 = 0x11;
			goto code_r0x029f6900;
		case 0x11:
			pWVar22 = this._me_5__5;
			this.__1__state = -1;
			if ((pWVar22 != null) && (pWVar22.slots != null)) {
				pWVar12 = pWVar22.right;
				UVar59 = Wardraft_Holster_GunSlots.ZoneCenterWorld(pWVar22.slots,1);
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar11 = Wardraft_Dev_HolsterSelfTest.MoveHand(pWVar12,UVar59);
				this.__2__current = pSVar11;
				func_0x026009b8(&this.__2__current,pSVar11);
				iVar4 = 0x12;
				goto code_r0x029f6900;
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if (this._me_5__5 != null) {
				pWVar12 = this._me_5__5.right;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
				}
				pSVar11 = Wardraft_Dev_HolsterSelfTest.Grip(pWVar12,false);
				this.__2__current = pSVar11;
				func_0x026009b8(&this.__2__current,pSVar11);
				iVar4 = 0x13;
				goto code_r0x029f6900;
			}
			break;
		case 0x13:
			this.__1__state = -1;
			pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
			this.__2__current = pIVar20;
			func_0x026009b8(&this.__2__current,pIVar20);
			iVar4 = 0x14;
		code_r0x029f533c:
			this.__1__state = iVar4;
			return true;
		case 0x14:
			this.__1__state = -1;
			if (((this._bGun_5__8 != null) && (pWVar23 = this._bGun_5__8._Grabbable_k__BackingField, pWVar23 != null)) && (__this_03 != null)) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_03,pWVar23._IsStowed_k__BackingField,"stowed again (B sees it)");
				pWVar35 = this._A_5__2;
				pWVar36 = this._gun_5__7;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HolsterSelfTest.Same(pWVar35,pWVar36);
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._pouchSounds0_5__16 = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField;
				if (((this._A_5__2 != null) && (this._me_5__5 != null)) && (pWVar12 = this._me_5__5.left, pWVar12 != null)) {
					pWVar9 = this._A_5__2.core;
					pUVar17 = UnityEngine_Component.get_transform(pWVar12);
					if (pUVar17 != null) {
						UVar59 = UnityEngine_Transform.get_position(pUVar17);
						if (((this._me_5__5 != null) && (pWVar12 = this._me_5__5.left, pWVar12 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar12), pUVar17 != null)) {
							UVar60 = UnityEngine_Transform.get_rotation(pUVar17);
							pWStack_b8 = 0x0;
							uStack_c0 = 0x0;
							uStack_98._0_4_ = 0;
							uStack_98._4_4_ = 0;
							pWStack_a0 = 0x0;
							uStack_a8._0_1_ = true;
							uStack_a8._1_7_ = 0;
							pIStack_b0 = 0xffffffff00000000;
							if (this._me_5__5 != null) {
								pWStack_a0 = this._me_5__5.left;
								func_0x026009b8(&pWStack_a0);
								uStack_c0 =  CONCAT44(900,(undefined4)uStack_c0);
								pWStack_108 = pWStack_b8;
								auStack_110 = (undefined1  [8])uStack_c0;
								uStack_f8._0_1_ = uStack_a8._0_1_;
								uStack_f8._1_7_ = uStack_a8._1_7_;
								pIStack_100 = pIStack_b0;
								uStack_e8._0_4_ = (int)uStack_98;
								uStack_e8._4_4_ = uStack_98._4_4_;
								pWStack_f0 = pWStack_a0;
								if (pWVar9 != null) {
									pWStack_1c8 = pWStack_b8;
									pSStack_1d0 = uStack_c0;
									bStack_1b8 = uStack_a8._0_1_;
									uStack_1b7 = uStack_a8._1_7_;
									pIStack_1c0 = pIStack_b0;
									iStack_1a8 = (int)uStack_98;
									uStack_1a4 = uStack_98._4_4_;
									pWStack_1b0 = pWStack_a0;
									pWVar36 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"TEC9Mag",UVar59,UVar60,  &pSStack_1d0);
									this._bLeft_5__17 = pWVar36;
									func_0x026009b8();
									pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
									this.__2__current = pIVar20;
									func_0x026009b8(&this.__2__current,pIVar20);
									iVar4 = 0x15;
									goto code_r0x029f6900;
								}
							}
						}
					}
				}
			}
			break;
		case 0x15:
			this.__1__state = -1;
			pWVar35 = this._B_5__3;
			pWVar36 = this._bLeft_5__17;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
			}
			pWVar36 = Wardraft_Dev_HolsterSelfTest.Same(pWVar35,pWVar36);
			x_00 = this._bLeft_5__17;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar3) {
				if (((this._bLeft_5__17 == null) || (pWVar23 = this._bLeft_5__17._Grabbable_k__BackingField, pWVar23 == null)) || (this._me_5__5 == null)) break;
				pWVar12 = pWVar23._Holder_k__BackingField;
				y_01 = this._me_5__5.left;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar12,y_01);
				if (!bVar3) goto code_r0x029f5520;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
				if (bVar3) {
					if ((pWVar36 == null) || (pWVar36._Grabbable_k__BackingField == null)) break;
					if (pWVar36._Grabbable_k__BackingField._HeldElsewhere_k__BackingField == false) {
						bVar3 = false;
					}
					else {
						iVar4 = Wardraft_Network_Items_NetworkedGrabbable.get_FollowActor(pWVar36);
						if (iVar4 == 1) {
							if ((pWVar36._Mag_k__BackingField == null) || (pWVar10 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar36._Mag_k__BackingField), pWVar10 == null)) break;
							bVar3 = pWVar10._Rounds_k__BackingField == 0x30;
						}
						else {
							bVar3 = false;
						}
					}
				}
				else {
					bVar3 = false;
				}
			}
			else {
		code_r0x029f5520:
				bVar3 = false;
			}
			if (__this_03 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"pouch mag spawned straight into A's hand: B sees it held by A, full");
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar3 = cRam0000000005e09d3e == '\0';
			}
			else {
				bVar3 = false;
			}
			iVar4 = this._pouchSounds0_5__16;
			iVar5 = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField;
			if (bVar3) {
				func_0x02600a0c(&Wardraft_Holster_AmmoPouch_TypeInfo);
				cRam0000000005e09d3e = '\x01';
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_110._0_4_ = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField - this._pouchSounds0_5__16;
			pIVar20 = func_0x02600b74(int_TypeInfo,auStack_110);
			pSVar16 = System_String.Format("B and C hear A's pouch pull (pouch sound once each: {0} of 2)",pIVar20);
			if (__this_03 == null) break;
			Wardraft_Dev_HolsterSelfTest.Check(__this_03,iVar5 == iVar4 + 2,pSVar16);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._putBack0_5__18 = Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField;
			if ((this._A_5__2 == null) || (pWVar9 = this._A_5__2.core, pWVar9 == null)) break;
			Wardraft_Network_Items_ItemNetwork.Despawn(pWVar9,this._bLeft_5__17);
			pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
			this.__2__current = pIVar20;
			func_0x026009b8(&this.__2__current,pIVar20);
			iVar4 = 0x16;
			goto code_r0x029f6900;
		case 0x16:
			this.__1__state = -1;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
				method = extraout_x1_04;
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
				bVar3 = cRam0000000005e09d40 == '\0';
			}
			else {
				bVar3 = false;
			}
			iVar4 = this._putBack0_5__18;
			iVar5 = Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField;
			if (bVar3) {
				func_0x02600a0c(&Wardraft_Holster_AmmoPouch_TypeInfo);
				cRam0000000005e09d40 = '\x01';
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSStack_170 =  CONCAT44(pSStack_170._4_4_, Wardraft_Holster_AmmoPouch. _PutBackSoundsPlayed_k__BackingField - this._putBack0_5__18);
			pIVar20 = func_0x02600b74(int_TypeInfo,&pSStack_170);
			pSVar16 = System_String.Format("B and C hear A's pouch put-back (once each: {0} of 2)",pIVar20);
			if (__this_03 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_03,iVar5 == iVar4 + 2,pSVar16);
				if (((this._A_5__2 != null) && (this._me_5__5 != null)) && (pWVar12 = this._me_5__5.left, pWVar12 != null)) {
					pWVar9 = this._A_5__2.core;
					pUVar17 = UnityEngine_Component.get_transform(pWVar12);
					if (pUVar17 != null) {
						UVar59 = UnityEngine_Transform.get_position(pUVar17);
						if (((this._me_5__5 != null) && (pWVar12 = this._me_5__5.left, pWVar12 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar12), pUVar17 != null)) {
							UVar60 = UnityEngine_Transform.get_rotation(pUVar17);
							pWStack_b8 = 0x0;
							uStack_c0 = 0x0;
							uStack_98._0_4_ = 0;
							uStack_98._4_4_ = 0;
							pWStack_a0 = 0x0;
							uStack_a8._0_1_ = true;
							uStack_a8._1_7_ = 0;
							pIStack_b0 = 0xffffffff00000000;
							if (this._me_5__5 != null) {
								pWStack_a0 = this._me_5__5.left;
								func_0x026009b8(&pWStack_a0);
								uStack_c0 =  CONCAT44(900,(undefined4)uStack_c0);
								pWStack_108 = pWStack_b8;
								auStack_110 = (undefined1  [8])uStack_c0;
								uStack_f8._0_1_ = uStack_a8._0_1_;
								uStack_f8._1_7_ = uStack_a8._1_7_;
								pIStack_100 = pIStack_b0;
								uStack_e8._0_4_ = (int)uStack_98;
								uStack_e8._4_4_ = uStack_98._4_4_;
								pWStack_f0 = pWStack_a0;
								if (pWVar9 != null) {
									pWStack_1f8 = pWStack_b8;
									pSStack_200 = uStack_c0;
									bStack_1e8 = uStack_a8._0_1_;
									uStack_1e7 = uStack_a8._1_7_;
									pIStack_1f0 = pIStack_b0;
									iStack_1d8 = (int)uStack_98;
									uStack_1d4 = uStack_98._4_4_;
									pWStack_1e0 = pWStack_a0;
									pWVar36 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar9,"TEC9Mag",UVar59,UVar60,  &pSStack_200);
									this._dropped_5__19 = pWVar36;
									func_0x026009b8();
									pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
									this.__2__current = pIVar20;
									func_0x026009b8(&this.__2__current,pIVar20);
									iVar4 = 0x17;
									goto code_r0x029f6900;
								}
							}
						}
					}
				}
			}
			break;
		case 0x17:
			this.__1__state = -1;
			if ((this._me_5__5 != null) && (pWVar12 = this._me_5__5.left, pWVar12 != null)) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar12);
				pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
				this.__2__current = pIVar20;
				func_0x026009b8(&this.__2__current,pIVar20);
				iVar4 = 0x18;
				goto code_r0x029f6900;
			}
			break;
		case 0x18:
			this.__1__state = -1;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
			}
			this._putBack0_5__18 = Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField;
			if ((this._A_5__2 != null) && (pWVar9 = this._A_5__2.core, pWVar9 != null)) {
				Wardraft_Network_Items_ItemNetwork.Despawn(pWVar9,this._dropped_5__19);
				pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar20,0.3);
				this.__2__current = pIVar20;
				func_0x026009b8(&this.__2__current,pIVar20);
				iVar4 = 0x19;
				goto code_r0x029f6900;
			}
			break;
		case 0x19:
			this.__1__state = -1;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
			}
			if (__this_03 != null) {
				Wardraft_Dev_HolsterSelfTest.Check(__this_03, Wardraft_Holster_AmmoPouch. _PutBackSoundsPlayed_k__BackingField == this._putBack0_5__18, "a dropped pouch mag vanishing (anti-spam): no put-back sound");
				if ((this._A_5__2 != null) && (__this_03.server != null)) {
					Wardraft_Dev_FakeItemServer.Leave(__this_03.server,this._A_5__2.client);
					pIVar20 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar20,0.4);
					this.__2__current = pIVar20;
					func_0x026009b8(&this.__2__current,pIVar20);
					iVar4 = 0x1a;
					goto code_r0x029f6900;
				}
			}
			break;
		case 0x1a:
			this.__1__state = -1;
			pWVar36 = this._bGun_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar3) {
				if ((this._bGun_5__8 == null) || (pWVar23 = this._bGun_5__8._Grabbable_k__BackingField, pWVar23 == null)) break;
				if (pWVar23._IsStowed_k__BackingField != false) goto code_r0x029f5410;
				if (pWVar23._HeldElsewhere_k__BackingField == false) {
					if ((((this._B_5__3 == null) || (pSVar19 = this._B_5__3.players, pSVar19 == null)) || (pIVar20 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar19,1, Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_get_Item__), pIVar20 == null)) || (pIVar20[3].klass == null)) break;
					pWVar23 = Wardraft_Holster_GunSlots.Slot(pIVar20[3].klass,1);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pWVar23,null);
				}
				else {
					bVar3 = false;
				}
			}
			else {
		code_r0x029f5410:
				bVar3 = false;
			}
			if (((__this_03 == null) || (Wardraft_Dev_HolsterSelfTest.Check(__this_03,bVar3,"A leaves while it's stowed: B drops it where it was (not destroyed, not stuck on a ghost)"), __this_03 == null)) || ((this._B_5__3 == 0x0 || (__this_03.server == null)))) break;
			Wardraft_Dev_FakeItemServer.Leave(__this_03.server,this._B_5__3.client);
			if ((this._C_5__4 == null) || (__this_03.server == null)) break;
			Wardraft_Dev_FakeItemServer.Leave(__this_03.server,this._C_5__4.client);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 0x1b;
			goto code_r0x029f6900;
		case 0x1b:
			this.__1__state = -1;
			if ((__this_03 != null) && (__this_03.rigs != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_110, __this_03.rigs,  Method_System_Collections_Generic_List<HolsterSelfTest_Rig>_GetEnumerator__);
				pWStack_d8 = pWStack_108;
				auStack_e0 = auStack_110;
				pIStack_d0 = pIStack_100;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_Rig>_MoveNext__), pIVar20 = pIStack_d0, bVar3) {
					x = pIStack_d0[1].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						pUVar6 =  UnityEngine_Component.get_gameObject(pIVar20[1].klass);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar6);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_Rig>_Dispose__);
				pSVar24 = __this_03.rigs;
				if (pSVar24 != null) {
					iVar4 = pSVar24._size;
					pSVar24._size = 0;
					pSVar24._version = pSVar24._version + 1;
					if (0 < iVar4) {
						System_Array.Clear(pSVar24._items,0,iVar4);
					}
					pSVar25 = __this_03.worlds;
					if (pSVar25 != null) {
						iVar4 = pSVar25._size;
						pSVar25._size = 0;
						pSVar25._version = pSVar25._version + 1;
						if (0 < iVar4) {
							System_Array.Clear(pSVar25._items,0,iVar4);
						}
						__this_03.server = 0x0;
						func_0x026009b8(&__this_03.server,0);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar4 = 0x1c;
						goto code_r0x029f6900;
					}
				}
			}
			break;
		case 0x1c:
			this.__1__state = -1;
			return false;
		}
		code_r0x029f6ae0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<PartC>d__52_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<PartD>d__53 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1138
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HolsterSelfTest <>4__this; // 0x20
	private ItemNetwork <net>5__2; // 0x28
	private Player <loco>5__3; // 0x30
	private GunSlots <slots>5__4; // 0x38
	private NetworkedGrabbable <g1>5__5; // 0x40
	private NetworkedGrabbable <g2>5__6; // 0x48
	private LocomotionSelfTest <test>5__7; // 0x50
	private float <wait>5__8; // 0x58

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
		bool bVar3;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_Object_o *x;
		long *plVar4;
		UnityEngine_Component_o *pUVar5;
		long lVar6;
		UnityEngine_Collider_array *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_GameObject_o *__this_01;
		System_Collections_IEnumerator_o *pSVar9;
		Il2CppObject *pIVar10;
		Wardraft_Interaction_Grabbable_o *pWVar11;
		UnityEngine_Transform_o *pUVar12;
		Wardraft_Player_PlayerModelRig_o *pWVar13;
		UnityEngine_Rigidbody_o *pUVar14;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar15;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		int iVar17;
		Wardraft_Dev_LocomotionSelfTest_o *pWVar18;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar19;
		UnityEngine_Vector3_StaticFields *pUVar20;
		Wardraft_Dev_HolsterSelfTest_o *__this_02;
		GorillaLocomotion_Player_o **ppGVar21;
		Wardraft_Network_Items_ItemNetwork_o *net;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar22;
		System_String_o *pSVar23;
		GorillaLocomotion_Player_o *x_00;
		Wardraft_Holster_GunSlots_o *x_01;
		Wardraft_Holster_GunSlots_o **ppWVar24;
		uint uVar25;
		uint uVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		System_Collections_Generic_List_Enumerator_T__o SStack_e8;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._current = 0x0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_02 != null) && (__this_02.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_02.report,"D. Real local player: two guns stowed, locomotion unaffected");
				ppWVar22 = &this._net_5__2;
				*ppWVar22 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
				func_0x026009b8(ppWVar22);
				ppGVar21 = &this._loco_5__3;
				*ppGVar21 = GorillaLocomotion_Player._instance;
				func_0x026009b8(ppGVar21);
				ppWVar24 = &this._slots_5__4;
				*ppWVar24 = 0x0;
				func_0x026009b8(ppWVar24,0);
				if ((Wardraft_Holster_GunSlots_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 =  Wardraft_Holster_GunSlots.Local;
				if (__this_00 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_e8,__this_00,  Method_System_Collections_Generic_List<GunSlots>_GetEnumerator__);
					SStack_b0._list =  CONCAT44(SStack_e8._list._4_4_,(int)SStack_e8._list);
					SStack_b0._index = SStack_e8._index;
					SStack_b0._version = SStack_e8._version;
					SStack_b0._current = SStack_e8._current;
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<GunSlots>_MoveNext__), pIVar10 = SStack_b0._current, bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pIVar10,null);
						if (bVar3) {
							pWVar13 = *(Wardraft_Player_PlayerModelRig_o **)((long)pIVar10 + 0x20);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pWVar13,null);
							if (bVar3) {
								pUVar12 = Wardraft_Player_PlayerModelRig.HandController(*(Wardraft_Player_PlayerModelRig_o **)((long)pIVar10 + 0x20), false);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar12,null);
								if (bVar3) {
									pUVar12 = Wardraft_Player_PlayerModelRig.HandController(*(Wardraft_Player_PlayerModelRig_o **)((long)pIVar10 + 0x20), false);
									x =  UnityEngine_Component.GetComponent<object>(pUVar12,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar3) {
										pSVar23 = UnityEngine_Object.get_name(pIVar10);
										bVar3 = System_String.Contains(pSVar23,"_PlayerModel");
										if (!bVar3) {
											*ppWVar24 = pIVar10;
											func_0x026009b8(ppWVar24,pIVar10);
										}
									}
								}
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<GunSlots>_Dispose__);
					if (*ppWVar22 != null) {
						x_00 = *ppGVar21;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(x_00,null);
						if (!bVar3) {
							x_01 = *ppWVar24;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(x_01,null);
							if (!bVar3) {
								if (((*ppGVar21 != null) && (pUVar5 = (*ppGVar21).headCollider, pUVar5 != null)) && (pUVar12 = UnityEngine_Component.get_transform(pUVar5), pUVar12 != null)) {
									UVar30 = UnityEngine_Transform.get_position(pUVar12);
									pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar28 = UVar30.x + (pUVar20.upVector).x * 3.0;
									fVar27 = UVar30.y + (pUVar20.upVector).y * 3.0;
									fVar29 = UVar30.z + (pUVar20.upVector).z * 3.0;
									UVar30.y = fVar27;
									UVar30.x = fVar28;
									UVar30.z = fVar29;
									pWVar15 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_02,this._net_5__2,"MartenC5", "MartenC5Mag",UVar30,-1);
									this._g1_5__5 = pWVar15;
									func_0x026009b8();
									net = this._net_5__2;
									pUVar20 = UnityEngine_Vector3_TypeInfo.static_fields;
									UVar31.x = fVar28 + (pUVar20.rightVector).x;
									UVar31.y = fVar27 + (pUVar20.rightVector).y;
									UVar31.z = fVar29 + (pUVar20.rightVector).z;
									pWVar15 = Wardraft_Dev_HolsterSelfTest.SpawnGun(__this_02,net,"Harrow12",0x0, UVar31,-1);
									this._g2_5__6 = pWVar15;
									func_0x026009b8();
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									this.__1__state = 1;
									return true;
								}
								goto code_r0x029f79d0;
							}
						}
					}
					Wardraft_Dev_HolsterSelfTest.Check(__this_02,false,"scene has the gtag rig + a local player with GunSlots");
					return false;
				}
			}
			goto code_r0x029f79d0;
		case 1:
			this.__1__state = -1;
			if ((this._g1_5__5 != null) && (this._slots_5__4 != null)) {
				bVar3 = Wardraft_Holster_GunSlots.Stow(this._slots_5__4,0,this._g1_5__5._Grabbable_k__BackingField, 0x0);
				bVar2 = false;
				if (bVar3) {
					if ((this._g2_5__6 == null) || (this._slots_5__4 == null)) goto code_r0x029f79d0;
					bVar2 = Wardraft_Holster_GunSlots.Stow(this._slots_5__4,1,this._g2_5__6._Grabbable_k__BackingField, 0x0);
				}
				if (__this_02 != null) {
					Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar2,"two long guns stowed on the real player");
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Dev_HolsterSelfTest.Frames(3);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar17 = 2;
					goto code_r0x029f74bc;
				}
			}
			goto code_r0x029f79d0;
		case 2:
			this.__1__state = -1;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
			}
			UnityEngine_Physics.SyncTransforms();
			plVar4 = (long *)func_0x02600adc(UnityEngine_Transform___TypeInfo,4);
			if (((this._loco_5__3 == null) || (pUVar5 = this._loco_5__3.headCollider, pUVar5 == null)) || (pUVar12 = UnityEngine_Component.get_transform(pUVar5), plVar4 == (long *)0x0)) goto code_r0x029f79d0;
			if ((pUVar12 != null) && (lVar6 = func_0x02600b70(pUVar12,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) {
		code_r0x029f79ec:
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			if ((int)plVar4[3] == 0) {
		code_r0x029f79d4:
				ThrowIndexOutOfRangeException();
			}
			plVar4[4] = (long)pUVar12;
			func_0x026009b8(plVar4 + 4,pUVar12);
			if ((this._loco_5__3 == null) || (pUVar5 = this._loco_5__3.bodyCollider, pUVar5 == null)) goto code_r0x029f79d0;
			pUVar12 = UnityEngine_Component.get_transform(pUVar5);
			if ((pUVar12 != null) && (lVar6 = func_0x02600b70(pUVar12,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) goto code_r0x029f79ec;
			if (*(uint *)(plVar4 + 3) < 2) goto code_r0x029f79d4;
			plVar4[5] = (long)pUVar12;
			func_0x026009b8(plVar4 + 5,pUVar12);
			if (this._loco_5__3 == null) goto code_r0x029f79d0;
			pUVar12 = this._loco_5__3.leftHandTransform;
			if ((pUVar12 != null) && (lVar6 = func_0x02600b70(pUVar12,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) goto code_r0x029f79ec;
			if (*(uint *)(plVar4 + 3) < 3) goto code_r0x029f79d4;
			plVar4[6] = (long)pUVar12;
			func_0x026009b8(plVar4 + 6,pUVar12);
			if (this._loco_5__3 == null) goto code_r0x029f79d0;
			pUVar12 = this._loco_5__3.rightHandTransform;
			if ((pUVar12 != null) && (lVar6 = func_0x02600b70(pUVar12,*(undefined8 *)(*plVar4 + 0x40)), lVar6 == 0)) goto code_r0x029f79ec;
			if (*(uint *)(plVar4 + 3) < 4) goto code_r0x029f79d4;
			plVar4[7] = (long)pUVar12;
			func_0x026009b8(plVar4 + 7,pUVar12);
			lVar6 = plVar4[3];
			if ((int)lVar6 < 1) {
		code_r0x029f72a8:
				if (this._g1_5__5 == null) goto code_r0x029f79d0;
				pWVar11 = this._g1_5__5._Grabbable_k__BackingField;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Dev_HolsterSelfTest.AnyColliderOn(pWVar11);
				if (bVar3) goto code_r0x029f7310;
				if (this._g2_5__6 == null) goto code_r0x029f79d0;
				pWVar11 = this._g2_5__6._Grabbable_k__BackingField;
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Dev_HolsterSelfTest.AnyColliderOn(pWVar11);
				if (bVar3) goto code_r0x029f7310;
				if (((this._g1_5__5 == null) || (pWVar11 = this._g1_5__5._Grabbable_k__BackingField, pWVar11 == null)) || (pUVar14 = pWVar11.body, pUVar14 == null)) goto code_r0x029f79d0;
				bVar3 = UnityEngine_Rigidbody.get_isKinematic(pUVar14);
				if (bVar3) {
					if (((this._g2_5__6 == null) || (pWVar11 = this._g2_5__6._Grabbable_k__BackingField, pWVar11 == null)) || (pUVar14 = pWVar11.body, pUVar14 == null)) goto code_r0x029f79d0;
					bVar3 = UnityEngine_Rigidbody.get_isKinematic(pUVar14);
				}
				else {
					bVar3 = false;
				}
			}
			else {
				bVar3 = false;
				uVar25 = 0;
				do {
					if ((uint)lVar6 <= uVar25) goto code_r0x029f79d4;
					if (plVar4[(long)(int)uVar25 + 4] == null) goto code_r0x029f79d0;
					UVar30 = UnityEngine_Transform.get_position(plVar4[(long)(int)uVar25 + 4]);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar7 = UnityEngine_Physics.OverlapSphere(UVar30,1.2,-1,2);
					if (pUVar7 == null) goto code_r0x029f79d0;
					uVar1 = (uint)pUVar7.Length;
					if (0 < (int)uVar1) {
						uVar26 = 0;
						do {
							if (uVar1 <= uVar26) goto code_r0x029f79d4;
							pUVar5 = pUVar7[(int)uVar26];
							if (pUVar5 == null) goto code_r0x029f79d0;
							pUVar12 = UnityEngine_Component.get_transform(pUVar5);
							if ((this._g1_5__5 == null) || (pUVar8 = UnityEngine_Component.get_transform(this._g1_5__5), pUVar12 == null)) goto code_r0x029f79d0;
							bVar2 = UnityEngine_Transform.IsChildOf(pUVar12,pUVar8);
							if (bVar2) {
		code_r0x029f7280:
								bVar3 = true;
							}
							else {
								pUVar12 = UnityEngine_Component.get_transform(pUVar5);
								if ((this._g2_5__6 == null) || (pUVar8 = UnityEngine_Component.get_transform(this._g2_5__6), pUVar12 == null)) goto code_r0x029f79d0;
								bVar2 = UnityEngine_Transform.IsChildOf(pUVar12,pUVar8);
								if (bVar2) goto code_r0x029f7280;
							}
							uVar1 = (uint)pUVar7.Length;
							uVar26 = uVar26 + 1;
						} while ((int)uVar26 < (int)uVar1);
					}
					lVar6 = plVar4[3];
					uVar25 = uVar25 + 1;
				} while ((int)uVar25 < (int)lVar6);
				if (!bVar3) goto code_r0x029f72a8;
		code_r0x029f7310:
				bVar3 = false;
			}
			if (((__this_02 == null) || (Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar3,"no stowed-gun collider / physics anywhere near the head, body or hands"), __this_02 == null)) || (__this_01 = UnityEngine_Component.get_gameObject(__this_02), __this_01 == null)) goto code_r0x029f79d0;
			pWVar18 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<LocomotionSelfTest>__);
			this._test_5__7 = pWVar18;
			func_0x026009b8();
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 3;
			goto code_r0x029f74bc;
		case 3:
			this.__1__state = -1;
			if (this._test_5__7 == null) goto code_r0x029f79d0;
			Wardraft_Dev_LocomotionSelfTest.RunTest(this._test_5__7);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 4;
			goto code_r0x029f74bc;
		case 4:
			this.__1__state = -1;
			this._wait_5__8 = 0.0;
			break;
		case 5:
			this.__1__state = -1;
		}
		pWVar18 = this._test_5__7;
		if (pWVar18 == null) goto code_r0x029f79d0;
		if ((pWVar18._Running_k__BackingField != false) && (fVar28 = this._wait_5__8, fVar28 < 120.0))
		{
			fVar27 = UnityEngine_Time.get_deltaTime();
			this.__2__current = 0x0;
			this._wait_5__8 = fVar28 + fVar27;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 5;
		code_r0x029f74bc:
			this.__1__state = iVar17;
			return true;
		}
		iVar17 = pWVar18._Failures_k__BackingField;
		SStack_e8._list._0_4_ = iVar17;
		pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_e8);
		if (this._test_5__7 == null) goto code_r0x029f79d0;
		pSVar23 = this._test_5__7._Result_k__BackingField;
		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar23 = Wardraft_Dev_HolsterSelfTest.Indent(pSVar23);
		pSVar23 = System_String.Format("LocomotionSelfTest with two guns on the back: {0} failures\n{1}",pIVar10,pSVar23);
		if (__this_02 == null) goto code_r0x029f79d0;
		Wardraft_Dev_HolsterSelfTest.Check(__this_02,iVar17 == 0,pSVar23);
		if ((this._g1_5__5 == null) || (pWVar11 = this._g1_5__5._Grabbable_k__BackingField, pWVar11 == null)) goto code_r0x029f79d0;
		bVar3 = Wardraft_Interaction_Grabbable.get_StowedLocally(pWVar11);
		if (bVar3) {
			if ((this._g2_5__6 == null) || (pWVar11 = this._g2_5__6._Grabbable_k__BackingField, pWVar11 == null)) goto code_r0x029f79d0;
			bVar3 = Wardraft_Interaction_Grabbable.get_StowedLocally(pWVar11);
			if (!bVar3) goto code_r0x029f7650;
			if ((this._g1_5__5 == null) || (pUVar12 = UnityEngine_Component.get_transform(this._g1_5__5), pUVar12 == null)) goto code_r0x029f79d0;
			UVar30 = UnityEngine_Transform.get_position(pUVar12);
			if ((this._slots_5__4 == null) || ((pWVar13 = this._slots_5__4.rig, pWVar13 == 0x0 || (pUVar12 = UnityEngine_Component.get_transform(pWVar13), pUVar12 == null)))) goto code_r0x029f79d0;
			UVar31 = UnityEngine_Transform.get_position(pUVar12);
			fVar29 = UVar30.x - UVar31.x;
			fVar27 = UVar30.y - UVar31.y;
			fVar28 = UVar30.z - UVar31.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = SQRT(fVar28 * fVar28 + fVar29 * fVar29 + fVar27 * fVar27) < 1.0;
		}
		else {
		code_r0x029f7650:
			bVar3 = false;
		}
		Wardraft_Dev_HolsterSelfTest.Check(__this_02,bVar3,"still stowed + on the body after all that movement");
		pWVar18 = this._test_5__7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(pWVar18);
		if (this._slots_5__4 != null) {
			Wardraft_Holster_GunSlots.DropAll(this._slots_5__4);
			if (__this_02.spawned != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_e8,__this_02.spawned,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_d0._list =  CONCAT44(SStack_e8._list._4_4_,(int)SStack_e8._list);
				SStack_d0._index = SStack_e8._index;
				SStack_d0._version = SStack_e8._version;
				SStack_d0._current = SStack_e8._current;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar10 = SStack_d0._current, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pIVar10,null);
					if (bVar3) {
						Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__2,pIVar10);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				pSVar19 = __this_02.spawned;
				if (pSVar19 != null) {
					iVar17 = pSVar19._size;
					pSVar19._size = 0;
					pSVar19._version = pSVar19._version + 1;
					if (0 < iVar17) {
						System_Array.Clear(pSVar19._items,0,iVar17);
					}
					return false;
				}
			}
		}
		code_r0x029f79d0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<PartD>d__53_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<ReleaseMoving>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1139
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public HolsterSelfTest.Rig r; // 0x28
	public Vector3 throughLocal; // 0x30
	public Vector3 relVelocity; // 0x3C
	public Vector3 playerVelocity; // 0x48
	private float <t>5__2; // 0x54
	private bool <released>5__3; // 0x58
	private int <i>5__4; // 0x5C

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
		Wardraft_Holster_GunSlots_o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		MethodInfo *extraout_x1;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		float fVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_50;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_38;

		bVar2 = false;
		iVar4 = -1;
		bVar1 = false;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.hand == null) goto code_r0x029f7e80;
			pUVar5 = UnityEngine_Component.get_transform(this.hand);
			if ((this.r == null) || (__this_00 = this.r.slots, __this_00 == null)) goto code_r0x029f7e80;
			UVar8 = Wardraft_Holster_GunSlots.ZoneWorld(__this_00,this.throughLocal);
			if (pUVar5 == null) goto code_r0x029f7e80;
			value.z = UVar8.z - (this.relVelocity).z * 0.15;
			value.y = UVar8.y - (this.relVelocity).y * 0.15;
			value.x = UVar8.x - (this.relVelocity).x * 0.15;
			UnityEngine_Transform.set_position(pUVar5,value);
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Dev_HolsterSelfTest.Frames(8);
			this.__2__current = pSVar3;
			func_0x026009b8();
			iVar4 = 1;
			bVar1 = true;
			break;
		case 1:
			this._t_5__2 = 0.0;
			this._released_5__3 = false;
			this.__1__state = -1;
			this._i_5__4 = 0;
		code_r0x029f7cd4:
			fVar7 = UnityEngine_Time.get_deltaTime();
			if ((this.r == null) || (pUVar5 = this.r.root, pUVar5 == null)) {
		code_r0x029f7e80:
				ThrowNullReferenceException();
			}
			UVar8 = UnityEngine_Transform.get_position(pUVar5);
			value_00.x = UVar8.x + fVar7 * (this.playerVelocity).x;
			value_00.y = UVar8.y + fVar7 * (this.playerVelocity).y;
			value_00.z = UVar8.z + fVar7 * (this.playerVelocity).z;
			UnityEngine_Transform.set_position(pUVar5,value_00);
			if ((this.hand == null) || (pUVar5 = UnityEngine_Component.get_transform(this.hand), pUVar5 == null)) goto code_r0x029f7e80;
			UVar8 = UnityEngine_Transform.get_position(pUVar5);
			value_01.x = UVar8.x + fVar7 * (this.relVelocity).x;
			value_01.y = UVar8.y + fVar7 * (this.relVelocity).y;
			value_01.z = UVar8.z + fVar7 * (this.relVelocity).z;
			UnityEngine_Transform.set_position(pUVar5,value_01);
			fVar7 = fVar7 + this._t_5__2;
			this._t_5__2 = fVar7;
			if ((0.15 <= fVar7) && (this._released_5__3 == false)) {
				pWVar6 = this.hand;
				SStack_50.hasValue = false;
				SStack_50._1_3_ = 0;
				SStack_50.value.grip = 0.0;
				SStack_50.value.trigger = 0.0;
				SStack_50.value.primary = false;
				SStack_50.value.secondary = false;
				SStack_50.value._10_2_ = 0;
				SStack_50.value.stick.x = 0.0;
				SStack_50.value.stick.y = 0.0;
				WStack_38.grip = 0.0;
				WStack_38.trigger = 0.0;
				WStack_38.primary = false;
				WStack_38.secondary = false;
				WStack_38._10_2_ = 0;
				WStack_38.stick.x = 0.0;
				WStack_38.stick.y = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_50,&WStack_38, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar6 == null) goto code_r0x029f7e80;
				(pWVar6._Simulated_k__BackingField).value.stick = SStack_50.value.stick;
				(pWVar6._Simulated_k__BackingField).value.trigger = SStack_50.value.trigger;
				(pWVar6._Simulated_k__BackingField).value.primary = SStack_50.value.primary;
				(pWVar6._Simulated_k__BackingField).value.secondary = SStack_50.value.secondary;
				*(undefined2 *)&(pWVar6._Simulated_k__BackingField).value.field_0xa = SStack_50.value._10_2_;
				(pWVar6._Simulated_k__BackingField).hasValue = SStack_50.hasValue;
				*(undefined3 *)&(pWVar6._Simulated_k__BackingField).field_0x1 = SStack_50._1_3_;
				(pWVar6._Simulated_k__BackingField).value.grip = SStack_50.value.grip;
				this._released_5__3 = true;
				this._i_5__4 = 0;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 2;
			bVar1 = true;
			break;
		case 2:
			this.__1__state = -1;
			iVar4 = this._i_5__4 + 1;
			this._i_5__4 = iVar4;
			if ((iVar4 < 400) && ((iVar4 < 4 || (this._released_5__3 == false)))) goto code_r0x029f7cd4;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
			}
			pSVar3 = Wardraft_Dev_HolsterSelfTest.Frames(2);
			this.__2__current = pSVar3;
			func_0x026009b8();
			iVar4 = 3;
			bVar1 = true;
			break;
		case 3:
			break;
		default:
			goto LAB_029f7e6c;
		}
		bVar2 = bVar1;
		this.__1__state = iVar4;
		LAB_029f7e6c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<ReleaseMoving>d__28_System_Collections_IEnumerator_Reset__);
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
private sealed class HolsterSelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1140
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HolsterSelfTest <>4__this; // 0x20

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
		UnityEngine_Object_o *x;
		System_Collections_IEnumerator_o *pSVar2;
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		Wardraft_Dev_HolsterSelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar5;
		System_Text_StringBuilder_o *pSVar6;
		Wardraft_Dev_HolsterSelfTest_o *__this_00;
		int iStack_24;

		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_HolsterSelfTest._Running_k__BackingField = true;
			if (__this_00 != null) {
				__this_00.failures = 0;
				pSVar6 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar6,"=== Holster / ammo pouch self-test ===\n");
				__this_00.report = pSVar6;
				func_0x026009b8(&__this_00.report,pSVar6);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (x == null) break;
					UnityEngine_Behaviour.set_enabled(x,false);
				}
				pSVar2 = Wardraft_Dev_HolsterSelfTest.PartA(__this_00);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_HolsterSelfTest.PartA2(__this_00);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 2;
		code_r0x029f81a0:
				this.__1__state = iVar5;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_HolsterSelfTest.PartB(__this_00);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 3;
				goto code_r0x029f81a0;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_HolsterSelfTest.CleanupLocal(__this_00);
				pSVar2 = Wardraft_Dev_HolsterSelfTest.PartC(__this_00);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 4;
				goto code_r0x029f81a0;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (__this_00 == null) break;
			if (__this_00.includeLocomotion != false) {
				pSVar2 = Wardraft_Dev_HolsterSelfTest.PartD(__this_00);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 5;
				goto code_r0x029f81a0;
			}
			goto code_r0x029f81b8;
		case 5:
			this.__1__state = -1;
			if (__this_00 == null) break;
		code_r0x029f81b8:
			pSVar6 = __this_00.report;
			pSVar3 = "ALL PASSED";
			if (__this_00.failures != 0) {
				iStack_24 = __this_00.failures;
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
				pSVar3 = System_String.Format("{0} FAILED",arg0);
			}
			if (pSVar6 != null) {
				System_Text_StringBuilder.AppendLine(pSVar6,pSVar3);
				pSVar6 = __this_00.report;
				if (pSVar6 != null) {
					pSVar3 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_HolsterSelfTest._LastReport_k__BackingField = pSVar3;
					func_0x026009b8(Wardraft_Dev_HolsterSelfTest_TypeInfo.static_fields,pSVar3);
					iVar5 = __this_00.failures;
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Dev_HolsterSelfTest_TypeInfo;
					Wardraft_Dev_HolsterSelfTest._Failures_k__BackingField = iVar5;
					if ((pWVar4._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Dev_HolsterSelfTest_TypeInfo;
					}
					pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo);
					}
					Wardraft_Dev_HolsterSelfTest._Running_k__BackingField = false;
					return false;
				}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HolsterSelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HolsterSelfTest : MonoBehaviour // TypeDefIndex: 1141
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	[Tooltip("Run part D (real local player + LocomotionSelfTest).")]
	public bool includeLocomotion; // 0x20
	private StringBuilder report; // 0x28
	private int failures; // 0x30
	private static readonly FieldInfo HandNodeField; // 0x10
	private readonly List<NetworkedGrabbable> spawned; // 0x38
	private readonly List<HolsterSelfTest.Rig> rigs; // 0x40
	private FakeItemServer server; // 0x48
	private readonly List<HolsterSelfTest.World> worlds; // 0x50

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HolsterSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HolsterSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HolsterSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HolsterSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HolsterSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HolsterSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HolsterSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HolsterSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HolsterSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HolsterSelfTest.Test(this,method);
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

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_HolsterSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HolsterSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_HolsterSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		Wardraft_Dev_HolsterSelfTest__Test_d__18_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<Test>d__18_TypeInfo,method);
		Wardraft_Dev_HolsterSelfTest_<Test>d__18.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static GameObject PlayerModelPrefab()
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;

		pUVar1 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if (((pUVar1 != null) && (pUVar2 = UnityEngine_GameObject.get_transform(pUVar1), pUVar2 != null)) && (pUVar2 = UnityEngine_Transform.Find(pUVar2,"PlayerModel"), pUVar2 != null)) {
			if (pcRam0000000005e1ad50 == (code *)0x0) {
				pcRam0000000005e1ad50 = (code *)func_0x026009d0(&UNK_0117b29f /* constant table: int[] {1953066581, 1735279993, 778399337, 1886220099} */);
			}
			pUVar1 = (*pcRam0000000005e1ad50)(pUVar2);
			return pUVar1;
		}
		ThrowNullReferenceException();
	}

	private static HolsterSelfTest.Rig MakeRig(string name, Vector3 at, bool local, bool withHands)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		Wardraft_Dev_HolsterSelfTest_Rig_o *pWVar3;
		System_String_o *pSVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Object_o *obj;
		Wardraft_Dev_HolsterSelfTest_c *method_00;
		System_Object_array *pSVar7;
		System_Type_o *pSVar8;
		Wardraft_Player_PlayerModelRig_o *pWVar9;
		System_Reflection_FieldInfo_o *this;
		Il2CppObject *obj_00;
		Il2CppObject *value;
		Wardraft_Holster_GunSlots_o *pWVar10;
		Wardraft_Holster_AmmoPouch_o *pWVar11;
		Wardraft_Interaction_HandGrabber_o *pWVar12;
		UnityEngine_Transform_o *right;
		MethodInfo *method_01;
		ulong uVar13;
		UnityEngine_Transform_o *head;
		UnityEngine_Transform_o **ppUVar14;
		UnityEngine_GameObject_o **ppUVar15;
		UnityEngine_Object_o *pUVar16;
		ulong uVar17;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		Wardraft_Dev_HolsterSelfTest_Rig_o *pWStack_78;

		pWVar3 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_Rig_TypeInfo);
		System_Object.ctor(pWVar3);
		pSVar4 = System_String.Concat("__HolsterTest_",name);
		pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar5,pSVar4);
		if ((pUVar5 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUVar5), pWVar3 != null)) {
			pWVar3.root = pUVar6;
			func_0x026009b8();
			pWStack_78 = pWVar3;
			func_0x026009b8(&pWStack_78,pWVar3);
			if ((pWStack_78 != null) && (pWStack_78.root != null)) {
				UnityEngine_Transform.set_position(pWStack_78.root,at);
				obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(obj,"holder");
				if (obj != null) {
					UnityEngine_GameObject.SetActive(obj,false);
					pUVar6 = UnityEngine_GameObject.get_transform(obj);
					if ((pWStack_78 != null) && (pUVar6 != null)) {
						UnityEngine_Transform.SetParent(pUVar6,pWStack_78.root,false);
						pWVar3 = pWStack_78;
						method_00 = Wardraft_Dev_HolsterSelfTest_TypeInfo;
						if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						pUVar5 = Wardraft_Dev_HolsterSelfTest.PlayerModelPrefab(method_00);
						pUVar6 = UnityEngine_GameObject.get_transform(obj);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pUVar5 =  UnityEngine_Object.Instantiate<object>(pUVar5,pUVar6,  Method_UnityEngine_Object_Instantiate<GameObject>__);
						if (pWVar3 != null) {
							ppUVar15 = &pWVar3.model;
							*ppUVar15 = pUVar5;
							func_0x026009b8(ppUVar15,pUVar5);
							if (pWStack_78 != null) {
								pUVar16 = pWStack_78.model;
								pSVar4 = System_String.Concat(name,"_PlayerModel");
								if ((((pUVar16 != null) && (UnityEngine_Object.set_name(pUVar16,pSVar4), pWStack_78 != null)) && (pWStack_78.model != null)) && (pSVar7 = UnityEngine_GameObject.GetComponents<object>(pWStack_78.model,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar7 != null)) {
									if (0 < (int)pSVar7.Length) {
										uVar17 = 0;
										uVar13 = pSVar7.Length & 0xffffffff;
										do {
											pUVar16 = pSVar7[uVar17];
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar2 = UnityEngine_Object.op_Inequality(pUVar16,null);
											if (bVar2) {
												if ((pUVar16 == null) || (pSVar8 = System_Object.GetType(pUVar16), pSVar8 == null)) goto LAB_029e61f8;
												pSVar4 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
												bVar2 = System_String.op_Equality(pSVar4,"PlayerModelNetwork");
												if (!bVar2) {
													pSVar8 = System_Object.GetType(pUVar16);
													if (pSVar8 == null) goto LAB_029e61f8;
													pSVar4 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
													bVar2 = System_String.op_Equality(pSVar4,"LocalHandInput");
													if (!bVar2) goto LAB_029e5dcc;
												}
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Object.DestroyImmediate(pUVar16);
											}
		LAB_029e5dcc:
											uVar1 = (uint)pSVar7.Length;
											uVar13 = (ulong)uVar1;
											uVar17 = uVar17 + 1;
										} while ((long)uVar17 < (long)(int)uVar1);
									}
									pWVar3 = pWStack_78;
									if ((pWStack_78 != null) && (pWStack_78.model != null)) {
										pWVar9 =  UnityEngine_GameObject.GetComponent<object>(pWStack_78.model,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
										pWVar3.rig = pWVar9;
										func_0x026009b8(&pWVar3.rig,pWVar9);
										pWVar3 = pWStack_78;
										pUVar5 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar5,"Head");
										if ((pUVar5 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUVar5), pWVar3 != null)) {
											ppUVar14 = &pWVar3.head;
											*ppUVar14 = pUVar6;
											func_0x026009b8(ppUVar14,pUVar6);
											if ((((pWStack_78 != null) && (pWStack_78.head != null)) && (UnityEngine_Transform.SetParent(pWStack_78.head,pWStack_78.root,false), pWStack_78 != null)) && (((pWStack_78.head != 0x0 && (UnityEngine_Transform.set_localPosition(pWStack_78.head, (UnityEngine_Vector3_o)(ZEXT412(0x3fcccccd) << 0x20)), pWStack_78 != null)) && (pWStack_78.rig != null)))) {
												pWStack_78.rig.headTarget = pWStack_78.head;
												func_0x026009b8();
												if (pWStack_78 != null) {
													pWVar9 = pWStack_78.rig;
													if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pUVar6 =  Wardraft_Dev_HolsterSelfTest.<MakeRig>g__T_21_0(0xbe99999a,0x3f99999a,0x3e99999a,"LTarget", &pWStack_78);
													if (pWVar9 != null) {
														ppUVar14 = &pWVar9.leftHandTarget;
														*ppUVar14 = pUVar6;
														func_0x026009b8(ppUVar14,pUVar6);
														if (pWStack_78 != null) {
															pWVar9 = pWStack_78.rig;
															pUVar6 =  Wardraft_Dev_HolsterSelfTest.<MakeRig>g__T_21_0(0x3e99999a,0x3f99999a,0x3e99999a, "RTarget",&pWStack_78);
															if (pWVar9 != null) {
																ppUVar14 = &pWVar9.rightHandTarget;
																*ppUVar14 = pUVar6;
																func_0x026009b8(ppUVar14,pUVar6);
																handle = Wardraft_Combat_PlayerCombatState_var;
																if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																pSVar8 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
																if (((pSVar8 != null) && (this =  (*(pSVar8.klass.vtable)._87_unknown.methodPtr) (pSVar8,"hideWhenDead",0x24, (pSVar8.klass.vtable)._87_unknown.method), pWStack_78 != null)) && (pWStack_78.model != null)) {
																	obj_00 = UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																	value =  func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
																	if ((((this != null) && (System_Reflection_FieldInfo.SetValue(this,obj_00,value), pWStack_78 != null)) && (pWStack_78.model != null)) && ((pUVar6 = UnityEngine_GameObject.get_transform(pWStack_78.model), pWStack_78 != 0x0 && (pUVar6 != null)))) {
																		method_01 = 0x1;
																		UnityEngine_Transform.SetParent(pUVar6,pWStack_78.root,true);
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		UnityEngine_Object.Destroy(obj);
																		pWVar3 = pWStack_78;
																		if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																			pWVar10 =  UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<GunSlots>__);
																			pWVar3.slots = pWVar10;
																			func_0x026009b8(&pWVar3.slots,pWVar10);
																			pWVar3 = pWStack_78;
																			if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																				pWVar11 =  UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<AmmoPouch>__);
																				pWVar3.pouch = pWVar11;
																				func_0x026009b8(&pWVar3.pouch,pWVar11);
																				pWVar3 = pWStack_78;
																				if (withHands) {
																					if (pWStack_78 == null) goto LAB_029e61f8;
																					pUVar6 = pWStack_78.root;
																					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2). cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					local_00.z = 0.3;
																					local_00.x = -0.3;
																					local_00.y = 1.2;
																					pWVar12 = Wardraft_Dev_HolsterSelfTest.MakeHand(pUVar6,4,local_00,method_01);
																					pWVar3.left = pWVar12;
																					func_0x026009b8(&pWVar3.left,pWVar12);
																					pWVar3 = pWStack_78;
																					if (pWStack_78 == null) goto LAB_029e61f8;
																					local_01.z = 0.3;
																					local_01.x = 0.3;
																					local_01.y = 1.2;
																					pWVar12 = Wardraft_Dev_HolsterSelfTest.MakeHand(pWStack_78.root,5,local_01,method_01);
																					pWVar3.right = pWVar12;
																					func_0x026009b8(&pWVar3.right,pWVar12);
																					if ((pWStack_78 == null) || (pWStack_78.left == null)) goto LAB_029e61f8;
																					pWVar9 = pWStack_78.rig;
																					head = pWStack_78.head;
																					pUVar6 = UnityEngine_Component.get_transform( pWStack_78.left);
																					if ((pWStack_78 == null) || ((pWStack_78.right == 0x0 || (right = UnityEngine_Component.get_transform( pWStack_78.right), pWVar9 == null)))) goto LAB_029e61f8;
																					Wardraft_Player_PlayerModelRig.SetLocalSources(pWVar9,head,pUVar6,right);
																				}
																				if (!local) {
																					return pWStack_78;
																				}
																				if ((((pWStack_78 != null) && (pWStack_78.slots != null)) && (Wardraft_Holster_GunSlots.SetLocal(pWStack_78.slots,pWStack_78.left, pWStack_78.right), pWStack_78 != null)) && (pWStack_78.pouch != null)) {
																					Wardraft_Holster_AmmoPouch.SetLocal(pWStack_78.pouch,pWStack_78.left, pWStack_78.right);
																					return pWStack_78;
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
		LAB_029e61f8:
		ThrowNullReferenceException();
	}

	private static HandGrabber MakeHand(Transform parent, XRNode node, Vector3 local)
	{
		System_String_o **ppSVar1;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_HandGrabber_o *obj;
		Il2CppObject *value;
		System_String_o *name;
		System_Reflection_FieldInfo_o *__this_00;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_88;
		int iStack_6c;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_68;

		ppSVar1 = &"LeftHand";
		if (node != 4) {
			ppSVar1 = &"RightHand";
		}
		name = *ppSVar1;
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if (this != null) {
			UnityEngine_GameObject.SetActive(this,false);
			pUVar2 = UnityEngine_GameObject.get_transform(this);
			if (pUVar2 != null) {
				UnityEngine_Transform.SetParent(pUVar2,parent,false);
				pUVar2 = UnityEngine_GameObject.get_transform(this);
				if (pUVar2 != null) {
					UnityEngine_Transform.set_localPosition(pUVar2,local);
					obj =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
					if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo);
					}
					__this_00 = Wardraft_Dev_HolsterSelfTest.HandNodeField;
					iStack_6c = node;
					value = func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&iStack_6c);
					if (__this_00 != null) {
						System_Reflection_FieldInfo.SetValue(__this_00,obj,value);
						SStack_88.hasValue = false;
						SStack_88._1_3_ = 0;
						SStack_88.value.grip = 0.0;
						SStack_88.value.trigger = 0.0;
						SStack_88.value.primary = false;
						SStack_88.value.secondary = false;
						SStack_88.value._10_2_ = 0;
						SStack_88.value.stick.x = 0.0;
						SStack_88.value.stick.y = 0.0;
						WStack_68.grip = 0.0;
						WStack_68.trigger = 0.0;
						WStack_68.primary = false;
						WStack_68.secondary = false;
						WStack_68._10_2_ = 0;
						WStack_68.stick.x = 0.0;
						WStack_68.stick.y = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_88,&WStack_68,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (obj != null) {
							(obj._Simulated_k__BackingField).value.stick = SStack_88.value.stick;
							(obj._Simulated_k__BackingField).value.trigger = SStack_88.value.trigger;
							(obj._Simulated_k__BackingField).value.primary = SStack_88.value.primary;
							(obj._Simulated_k__BackingField).value.secondary = SStack_88.value.secondary;
							*(undefined2 *)&(obj._Simulated_k__BackingField).value.field_0xa = SStack_88.value._10_2_;
							(obj._Simulated_k__BackingField).hasValue = SStack_88.hasValue;
							*(undefined3 *)&(obj._Simulated_k__BackingField).field_0x1 = SStack_88._1_3_;
							(obj._Simulated_k__BackingField).value.grip = SStack_88.value.grip;
							UnityEngine_GameObject.SetActive(this,true);
							return obj;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<Frames>d__23))]
	private static IEnumerator Frames(int n)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<Frames>d__23_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(int *)&this[1].monitor = n;
		return this;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<Hold>d__24))]
	private static IEnumerator Hold(HandGrabber hand, Grabbable item)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<Hold>d__24_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(Wardraft_Interaction_Grabbable_o **)&this[1].field_0x10 = item;
		func_0x026009b8(&this[1].field_0x10,item);
		return this;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<Grip>d__25))]
	private static IEnumerator Grip(HandGrabber hand, bool down)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<Grip>d__25_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		this[1].field_0x10 = down;
		return this;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<MoveHand>d__26))]
	private static IEnumerator MoveHand(HandGrabber hand, Vector3 world)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<MoveHand>d__26_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(float *)&this[1].field_0x10 = world.x;
		*(float *)&this[1].field_0x14 = world.y;
		*(float *)&this[2].klass = world.z;
		return this;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<HoldGun>d__27))]
	private IEnumerator HoldGun(HandGrabber hand, Grabbable g)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<HoldGun>d__27_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Interaction_HandGrabber_o **)&__this_00[1].field_0x10 = hand;
		func_0x026009b8(&__this_00[1].field_0x10,hand);
		__this_00[1].monitor = g;
		func_0x026009b8(&__this_00[1].monitor,g);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<ReleaseMoving>d__28))]
	private static IEnumerator ReleaseMoving(HolsterSelfTest.Rig r, HandGrabber hand, Vector3 throughLocal, Vector3 relVelocity, Vector3 playerVelocity)
	{
		Wardraft_Dev_HolsterSelfTest__ReleaseMoving_d__28_o *this;

		this =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<ReleaseMoving>d__28_TypeInfo);
		Wardraft_Dev_HolsterSelfTest_<ReleaseMoving>d__28.ctor(this,0);
		if (this != null) {
			this.r = r;
			func_0x026009b8(&this.r,r);
			this.hand = hand;
			func_0x026009b8(&this.hand,hand);
			(this.throughLocal).x = throughLocal.x;
			(this.throughLocal).y = throughLocal.y;
			(this.throughLocal).z = throughLocal.z;
			(this.relVelocity).x = relVelocity.x;
			(this.playerVelocity).x = playerVelocity.x;
			(this.playerVelocity).y = playerVelocity.y;
			(this.relVelocity).y = relVelocity.y;
			(this.relVelocity).z = relVelocity.z;
			(this.playerVelocity).z = playerVelocity.z;
			return this;
		}
		ThrowNullReferenceException();
	}

	private static bool AnyColliderOn(Grabbable g)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Collider_o *__this_00;
		bool bVar4;
		uint uVar5;

		if ((g != null) && (pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(g,true,  Method_UnityEngine_Component_GetComponentsInChildren<Collider>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			bVar4 = 0 < (int)uVar1;
			if (0 < (int)uVar1) {
				uVar5 = 0;
				do {
					__this_00 = pSVar3[(int)uVar5];
					if (__this_00 == null) goto LAB_029e69f0;
					bVar2 = UnityEngine_Collider.get_enabled(__this_00);
					if (bVar2) {
						this = UnityEngine_Component.get_gameObject(__this_00);
						if (this == null) goto LAB_029e69f0;
						bVar2 = UnityEngine_GameObject.get_activeInHierarchy(this);
						if (bVar2) {
							return bVar4;
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
					bVar4 = (int)uVar5 < (int)uVar1;
				} while ((int)uVar5 < (int)uVar1);
			}
			return bVar4;
		}
		LAB_029e69f0:
		ThrowNullReferenceException();
	}

	private static bool AllRenderersOnLayer(Grabbable g, int layer)
	{
		uint uVar1;
		int iVar2;
		System_Object_array *pSVar3;
		UnityEngine_GameObject_o *this;
		bool bVar4;
		uint uVar5;

		if ((g == null) || (pSVar3 = UnityEngine_Component.GetComponentsInChildren<object>(g,true,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar3 == null)) {
		LAB_029e6ac4:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pSVar3.Length;
		bVar4 = 0 < (int)uVar1;
		if (0 < (int)uVar1) {
			uVar5 = 0;
			do {
				if ((pSVar3[(int)uVar5] == null) || (this = UnityEngine_Component.get_gameObject(pSVar3[(int)uVar5]), this == null)) goto LAB_029e6ac4;
				iVar2 = UnityEngine_GameObject.get_layer(this);
				if (iVar2 != layer) break;
				uVar1 = (uint)pSVar3.Length;
				uVar5 = uVar5 + 1;
				bVar4 = (int)uVar5 < (int)uVar1;
			} while ((int)uVar5 < (int)uVar1);
		}
		return (bool)(~bVar4 & 1);
	}

	private static float MaxBodyZ(HolsterSelfTest.Rig r, Grabbable g, out float minDistToSpineCylinder)
	{
		uint uVar1;
		ulong uVar2;
		MethodInfo *pMVar3;
		undefined8 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		bool bVar8;
		UnityEngine_Transform_o *this;
		System_Object_array *pSVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_Mesh_o *pUVar12;
		System_Collections_Generic_List_Vector3__o *__this_00;
		UnityEngine_Vector3_array *pUVar13;
		float fVar14;
		UnityEngine_MeshFilter_o *__this_01;
		uint uVar15;
		UnityEngine_Object_o *x;
		uint uVar16;
		float fVar17;
		ulong uVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		undefined1 auStack_e0 [20];
		float fStack_cc;
		undefined8 uStack_c8;
		undefined1 auStack_c0 [16];
		float fStack_b0;
		float fStack_ac;
		undefined8 uStack_a8;

		auStack_c0._8_4_ = 0;
		auStack_c0._12_4_ = 0;
		auStack_c0._0_8_ = 0x0;
		uStack_a8 = 0;
		fStack_b0 = 0.0;
		fStack_ac = 0.0;
		*minDistToSpineCylinder = 3.4028235e+38;
		if ((((r != null) && (r.rig != null)) && (this = UnityEngine_Component.get_transform(r.rig), g != null)) && (pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(g,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__), pSVar9 != null)) {
			uVar15 = (uint)pSVar9.Length;
			if ((int)uVar15 < 1) {
				fVar14 = -3.4028235e+38;
			}
			else {
				fVar14 = -3.4028235e+38;
				uVar16 = 0;
				do {
					__this_01 = pSVar9[(int)uVar16];
					if (__this_01 == null) goto LAB_029e702c;
					pUVar10 =  UnityEngine_MeshFilter.get_sharedMesh(__this_01);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar8 = UnityEngine_Object.op_Equality(pUVar10,null);
					if (!bVar8) {
						pUVar10 =  UnityEngine_Component.GetComponent<object>(g,  Method_UnityEngine_Component_GetComponent<Gun>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar8 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar8) {
							if (pUVar10 == null) goto LAB_029e702c;
							x = pUVar10[1].m_CachedPtr;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar8 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar8) {
								pUVar11 = UnityEngine_Component.get_transform(__this_01);
								if (pUVar11 == null) goto LAB_029e702c;
								bVar8 = UnityEngine_Transform.IsChildOf(pUVar11,pUVar10[1].m_CachedPtr);
								if (bVar8) goto LAB_029e6f6c;
							}
						}
						pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(__this_01);
						if (pUVar12 == null) goto LAB_029e702c;
						UnityEngine_Mesh.get_bounds(auStack_e0,pUVar12);
						fVar17 = fStack_cc;
						uVar7 = auStack_e0._16_4_;
						uVar6 = auStack_e0._12_4_;
						uVar5 = auStack_e0._8_4_;
						uVar4 = auStack_e0._0_8_;
						uVar2 = CONCAT44(auStack_e0._16_4_,auStack_e0._12_4_);
						__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
						System_Collections_Generic_List<Vector3>.ctor(__this_00, Method_System_Collections_Generic_List<Vector3>__ctor__);
						pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(__this_01);
						if (pUVar12 == null) goto LAB_029e702c;
						bVar8 = UnityEngine_Mesh.get_isReadable(pUVar12);
						if (bVar8) {
							pUVar12 = UnityEngine_MeshFilter.get_sharedMesh(__this_01);
							if ((pUVar12 == null) || (pUVar13 = UnityEngine_Mesh.get_vertices(pUVar12), __this_00 == null)) goto LAB_029e702c;
							System_Collections_Generic_List<Vector3>.AddRange(__this_00,pUVar13,  Method_System_Collections_Generic_List<Vector3>_AddRange__);
						}
						else {
							if (__this_00 == null) goto LAB_029e702c;
							uVar15 = 0;
							do {
								pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
								pUVar13 = __this_00._items;
								fVar20 = -fVar17;
								if ((uVar15 & 4) != 0) {
									fVar20 = fVar17;
								}
								__this_00._version = __this_00._version + 1;
								if (pUVar13 == null) goto LAB_029e702c;
								uVar1 = __this_00._size;
								uVar18 = CONCAT44(uVar15,uVar15) & 0x200000001;
								uVar18 = uVar2 ^ (uVar2 ^ CONCAT44(-(float)uVar7,-(float)uVar6)) & CONCAT44(-(uint)((int)(uVar18 >> 0x20) == 0), -(uint)((int)uVar18 == 0));
								UVar21.x = (float)uVar4 + (float)uVar18;
								fVar19 = SUB84(uVar4,4) + (float)(uVar18 >> 0x20);
								UVar21.z = (float)uVar5 + fVar20;
								if (uVar1 < (uint)pUVar13.Length) {
									__this_00._size = uVar1 + 1;
									pUVar13[(int)uVar1].x = UVar21.x;
									pUVar13[(int)uVar1].y = fVar19;
									pUVar13[(int)uVar1].z = UVar21.z;
								}
								else {
									UVar21.y = fVar19;
									System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,UVar21, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
								}
								uVar15 = uVar15 + 1;
							} while (uVar15 != 8);
						}
						System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_e0,__this_00,  Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
						auStack_c0._12_4_ = auStack_e0._12_4_;
						auStack_c0._8_4_ = auStack_e0._8_4_;
						fStack_b0 = (float)auStack_e0._16_4_;
						fStack_ac = fStack_cc;
						auStack_c0._0_8_ = auStack_e0._0_8_;
						uStack_a8 = uStack_c8;
						while (bVar8 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), fVar20 = fStack_ac, fVar17 = fStack_b0, bVar8) {
							fVar19 = (float)uStack_a8;
							pUVar11 = UnityEngine_Component.get_transform(__this_01);
							UVar21 = UnityEngine_Transform.TransformPoint(pUVar11,fVar17,fVar20,fVar19);
							UVar21 = UnityEngine_Transform.InverseTransformPoint(this,UVar21);
							fVar17 = UVar21.z;
							if (fVar14 <= fVar17) {
								fVar14 = fVar17;
							}
							if ((-0.06 < UVar21.y) && (UVar21.y < 0.31)) {
								fVar20 = *minDistToSpineCylinder;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar17 = SQRT(UVar21.x * UVar21.x + fVar17 * fVar17);
								if (fVar17 <= fVar20) {
									fVar20 = fVar17;
								}
								*minDistToSpineCylinder = fVar20;
							}
						}
						System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
					}
		LAB_029e6f6c:
					uVar15 = (uint)pSVar9.Length;
					uVar16 = uVar16 + 1;
				} while ((int)uVar16 < (int)uVar15);
			}
			return fVar14;
		}
		LAB_029e702c:
		ThrowNullReferenceException();
	}

	private static HolsterSelfTest.GunState StateOf(Gun g)
	{
		undefined8 uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_Magazine_o *pWVar3;
		int iVar4;
		int *piVar5;
		Wardraft_Weapons_MagazineWell_o *pWVar6;
		Wardraft_Weapons_TubeMagazine_o *x;
		Wardraft_Weapons_FireSelector_o *x_00;
		Wardraft_Weapons_Magazine_o *pWStack_48;
		undefined8 uStack_40;
		undefined8 uStack_38;

		uStack_40 = 0;
		uStack_38 = 0;
		if (g == null) goto LAB_029e7244;
		pWVar6 = g.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		pWVar3 = 0x0;
		if (bVar2) {
			if (g.magazineWell == null) goto LAB_029e7244;
			pWVar3 = g.magazineWell._Current_k__BackingField;
		}
		pWStack_48 = pWVar3;
		func_0x026009b8(&pWStack_48);
		pWVar6 = g.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar2) {
			if (g.magazineWell == null) goto LAB_029e7244;
			pWVar3 = g.magazineWell._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (!bVar2) goto LAB_029e7174;
			if ((g.magazineWell == null) || (pWVar3 = g.magazineWell._Current_k__BackingField, pWVar3 == null)) goto LAB_029e7244;
			piVar5 = &pWVar3._Rounds_k__BackingField;
		LAB_029e71ac:
			iVar4 = *piVar5;
		}
		else {
		LAB_029e7174:
			x = g.tube;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (g.tube == null) goto LAB_029e7244;
				piVar5 = &g.tube._Rounds_k__BackingField;
				goto LAB_029e71ac;
			}
			iVar4 = -1;
		}
		uStack_40._0_4_ = iVar4;
		uVar1 = uStack_40;
		uStack_40._5_3_ = SUB83(uVar1,5);
		uStack_40._0_4_ = (int)uVar1;
		uStack_40._0_5_ = CONCAT14(g._HasRoundChambered_k__BackingField,(int)uStack_40);
		bVar2 = Wardraft_Weapons_Gun.get_SlideLockedBack(g);
		uStack_40._0_6_ = CONCAT15(bVar2,(undefined5)uStack_40);
		x_00 = g.selector;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			if (g.selector == null) {
		LAB_029e7244:
				ThrowNullReferenceException();
			}
			iVar4 = g.selector._Index_k__BackingField;
		}
		else {
			iVar4 = -1;
		}
		uStack_38 = CONCAT44(uStack_38._4_4_,iVar4);
		*(undefined8 *)&__return_storage_ptr__.selector = uStack_38;
		__return_storage_ptr__.rounds = (int)uStack_40;
		__return_storage_ptr__.chambered = (bool)uStack_40._4_1_;
		__return_storage_ptr__.locked = (bool)uStack_40._5_1_;
		*(undefined2 *)&__return_storage_ptr__.field_0xe = uStack_40._6_2_;
		__return_storage_ptr__.mag = pWStack_48;
		return;
	}

	private static bool Same(HolsterSelfTest.GunState a, HolsterSelfTest.GunState b)
	{
		bool bVar1;
		Wardraft_Weapons_Magazine_o *x;
		Wardraft_Weapons_Magazine_o *y;

		x = a.mag;
		y = b.mag;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,y);
		if ((((bVar1) && (a.rounds == b.rounds)) && (((b.chambered ^ a.chambered) & 1U) == 0)) && (((b.locked ^ a.locked) & 1U) == 0)) {
			bVar1 = a.selector == b.selector;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static string Str(HolsterSelfTest.GunState s)
	{
		bool bVar1;
		System_Object_array *args;
		System_String_o *pSVar2;
		long lVar3;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		undefined8 uVar6;
		Wardraft_Weapons_Magazine_o *x;
		int iStack_48;
		byte abStack_44 [4];
		byte abStack_38 [4];
		int iStack_34;

		args = func_0x02600adc(object___TypeInfo,5);
		x = s.mag;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pSVar5 = "mag {0} {1} rds, chambered {2}, locked {3}, selector {4}";
		pSVar2 = "none";
		if (bVar1) {
			if (s.mag == null) goto LAB_029e75ac;
			pSVar2 = UnityEngine_Object.get_name(s.mag);
		}
		if (args == null) {
		LAB_029e75ac:
			ThrowNullReferenceException();
		}
		if ((pSVar2 != null) && (lVar3 = func_0x02600b70(pSVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_029e75a0:
			uVar6 = func_0x02600cac();
			FUN_02600b5c(uVar6,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar2;
			func_0x026009b8(args.m_Items,pSVar2);
			iStack_34 = s.rounds;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_34);
			if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_029e75a0;
			if (1 < (uint)args.Length) {
				args[1] = pIVar4;
				func_0x026009b8(args.m_Items + 1,pIVar4);
				abStack_38[0] = s.chambered & 1;
				pIVar4 = func_0x02600b74(bool_TypeInfo,abStack_38);
				if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_029e75a0;
				if (2 < (uint)args.Length) {
					args[2] = pIVar4;
					func_0x026009b8(args.m_Items + 2,pIVar4);
					abStack_44[0] = s.locked & 1;
					pIVar4 = func_0x02600b74(bool_TypeInfo,abStack_44);
					if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_029e75a0;
					if (3 < (uint)args.Length) {
						args[3] = pIVar4;
						func_0x026009b8(args.m_Items + 3,pIVar4);
						iStack_48 = s.selector;
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_48);
						if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_029e75a0;
						if (4 < (uint)args.Length) {
							args[4] = pIVar4;
							func_0x026009b8(args.m_Items + 4,pIVar4);
							pSVar5 = System_String.Format(pSVar5,args);
							return pSVar5;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private NetworkedGrabbable SpawnGun(ItemNetwork net, string gunKey, string magKey, Vector3 at, int rounds = -1)
	{
		uint uVar1;
		UnityEngine_Quaternion_o rotation;
		MethodInfo *pMVar2;
		undefined8 uVar3;
		bool bVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar5;
		Wardraft_Network_Items_NetworkedGrabbable_array *pWVar6;
		Wardraft_Network_Items_NetworkedGrabbable_o *x_00;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_150;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_120;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_f0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_c0;

		WStack_c0.exactPose = false;
		WStack_c0._25_7_ = 0;
		WStack_c0.chambered = false;
		WStack_c0._17_3_ = 0;
		WStack_c0.rounds = 0;
		WStack_c0.reserve = 0;
		WStack_c0._44_4_ = 0;
		WStack_c0.grabWith = 0x0;
		WStack_c0.insertMag = 0x0;
		WStack_c0.holdStill = false;
		WStack_c0._1_3_ = 0;
		WStack_c0.tag = 0;
		bVar4 = System_String.IsNullOrEmpty(magKey);
		x_00 = 0x0;
		if (!bVar4) {
			WStack_c0.insertMag = 0x0;
			WStack_c0.reserve = 0;
			WStack_c0._44_4_ = 0;
			WStack_c0.grabWith = 0x0;
			WStack_c0.holdStill = true;
			WStack_c0._1_3_ = 0;
			WStack_c0.tag = 0;
			WStack_c0.exactPose = true;
			WStack_c0._25_7_ = 0;
			WStack_c0._16_8_ = (ulong)(uint)rounds << 0x20;
			WStack_f0.insertMag = 0x0;
			WStack_f0.holdStill = true;
			WStack_f0._1_3_ = 0;
			WStack_f0.tag = 0;
			WStack_f0.exactPose = true;
			WStack_f0._25_7_ = 0;
			WStack_f0.chambered = WStack_c0.chambered;
			WStack_f0._17_3_ = WStack_c0._17_3_;
			WStack_f0.rounds = WStack_c0.rounds;
			WStack_f0.reserve = 0;
			WStack_f0._44_4_ = 0;
			WStack_f0.grabWith = 0x0;
			if (net == null) goto LAB_029e78f0;
			WStack_120.insertMag = 0x0;
			WStack_120.holdStill = true;
			WStack_120._1_3_ = 0;
			WStack_120.tag = 0;
			WStack_120.exactPose = true;
			WStack_120._25_7_ = 0;
			WStack_120.chambered = WStack_c0.chambered;
			WStack_120._17_3_ = WStack_c0._17_3_;
			WStack_120.rounds = WStack_c0.rounds;
			WStack_120.reserve = 0;
			WStack_120._44_4_ = 0;
			WStack_120.grabWith = 0x0;
			x_00 = Wardraft_Network_Items_ItemNetwork.Spawn(net,magKey,at, UnityEngine_Quaternion.identityQuaternion,&WStack_120);
		}
		rotation = UnityEngine_Quaternion.identityQuaternion;
		WStack_c0.chambered = false;
		WStack_c0._17_3_ = 0;
		WStack_c0.rounds = 0;
		WStack_c0.reserve = 0;
		WStack_c0._44_4_ = 0;
		WStack_c0.grabWith = 0x0;
		WStack_c0.holdStill = true;
		WStack_c0._1_3_ = 0;
		WStack_c0.tag = 0;
		WStack_c0.exactPose = true;
		WStack_c0._25_7_ = 0;
		WStack_c0.insertMag = x_00;
		func_0x026009b8((ulong)&WStack_c0 | 8,x_00);
		WStack_c0.chambered = true;
		uVar3 = WStack_c0._16_8_;
		WStack_f0.insertMag = WStack_c0.insertMag;
		WStack_f0.holdStill = WStack_c0.holdStill;
		WStack_f0._1_3_ = WStack_c0._1_3_;
		WStack_f0.tag = WStack_c0.tag;
		WStack_f0.exactPose = WStack_c0.exactPose;
		WStack_f0._25_7_ = WStack_c0._25_7_;
		WStack_f0.chambered = true;
		WStack_f0._17_3_ = WStack_c0._17_3_;
		WStack_f0.rounds = WStack_c0.rounds;
		WStack_f0.reserve = WStack_c0.reserve;
		WStack_f0._44_4_ = WStack_c0._44_4_;
		WStack_f0.grabWith = WStack_c0.grabWith;
		WStack_c0._16_8_ = uVar3;
		if (net == null) goto LAB_029e78f0;
		WStack_150.insertMag = WStack_c0.insertMag;
		WStack_150.holdStill = WStack_c0.holdStill;
		WStack_150._1_3_ = WStack_c0._1_3_;
		WStack_150.tag = WStack_c0.tag;
		WStack_150.exactPose = WStack_c0.exactPose;
		WStack_150._25_7_ = WStack_c0._25_7_;
		WStack_150.chambered = true;
		WStack_150._17_3_ = WStack_c0._17_3_;
		WStack_150.rounds = WStack_c0.rounds;
		WStack_150.reserve = WStack_c0.reserve;
		WStack_150._44_4_ = WStack_c0._44_4_;
		WStack_150.grabWith = WStack_c0.grabWith;
		x = Wardraft_Network_Items_ItemNetwork.Spawn(net,gunKey,at,rotation,&WStack_150);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		pMVar2 = Method_System_Collections_Generic_List<NetworkedGrabbable>_Add__;
		if (bVar4) {
			pSVar5 = this.spawned;
			if (pSVar5 == null) goto LAB_029e78f0;
			pWVar6 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			if (pWVar6 == null) goto LAB_029e78f0;
			uVar1 = pSVar5._size;
			if (uVar1 < (uint)pWVar6.Length) {
				pSVar5._size = uVar1 + 1;
				pWVar6[(int)uVar1] = x;
				func_0x026009b8(pWVar6.m_Items + (int)uVar1,x);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar5,x, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
		pMVar2 = Method_System_Collections_Generic_List<NetworkedGrabbable>_Add__;
		if (!bVar4) {
			return x;
		}
		pSVar5 = this.spawned;
		if (pSVar5 != null) {
			pWVar6 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			if (pWVar6 != null) {
				uVar1 = pSVar5._size;
				if (uVar1 < (uint)pWVar6.Length) {
					pSVar5._size = uVar1 + 1;
					pWVar6[(int)uVar1] = x_00;
					func_0x026009b8(pWVar6.m_Items + (int)uVar1,x_00);
					return x;
				}
				System_Collections_Generic_List<object>.AddWithResize(pSVar5,x_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				return x;
			}
		}
		LAB_029e78f0:
		ThrowNullReferenceException();
	}

	private void CleanupLocal()
	{
		int iVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		System_Collections_Generic_List_NetworkedGrabbable__o *pSVar4;
		System_Collections_Generic_List_HolsterSelfTest_Rig__o *pSVar5;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		UnityEngine_Object_o *pUVar6;
		Wardraft_Network_Items_ItemNetwork_o *pWVar7;
		Wardraft_Interaction_ItemImpactSounds_o *x;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		if (this.rigs != null) {
			__this_01 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,this.rigs,  Method_System_Collections_Generic_List<HolsterSelfTest_Rig>_GetEnumerator__);
			SStack_80._index = SStack_b8._index;
			SStack_80._version = SStack_b8._version;
			SStack_80._list = SStack_b8._list;
			SStack_80._current = SStack_b8._current;
			while( true ) {
				bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_Rig>_MoveNext__);
				pIVar2 = SStack_80._current;
				if (!bVar3) break;
				pWVar7 = *(Wardraft_Network_Items_ItemNetwork_o **)((long)SStack_80._current + 0x40);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
				if (bVar3) {
					pWVar7 = *(Wardraft_Network_Items_ItemNetwork_o **)((long)pIVar2 + 0x40);
					if (*(Wardraft_Interaction_IHandInteractable_o **)&pWVar7._DriftReclaims_k__BackingField != null) {
						Wardraft_Interaction_HandGrabber.DropHeld(pWVar7);
					}
				}
				x = *(Wardraft_Interaction_ItemImpactSounds_o **)((long)pIVar2 + 0x48);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar3) {
					__this_00 = *(Wardraft_Interaction_HandGrabber_o **)((long)pIVar2 + 0x48);
					if (__this_00._Held_k__BackingField != null) {
						Wardraft_Interaction_HandGrabber.DropHeld(__this_00);
					}
				}
				x_00 = *(Wardraft_Network_Items_NetworkedGun_o **)((long)pIVar2 + 0x30);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar3) {
					Wardraft_Holster_GunSlots.DropAll( *(Wardraft_Network_Items_NetworkedGun_o **)((long)pIVar2 + 0x30));
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_Rig>_Dispose__);
			if (__this_01 != null) {
				if (this.spawned == null) goto LAB_029e7ce8;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,this.spawned,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_a0._index = SStack_b8._index;
				SStack_a0._version = SStack_b8._version;
				SStack_a0._list = SStack_b8._list;
				SStack_a0._current = SStack_b8._current;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar2 = SStack_a0._current, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pIVar2,null);
					if (bVar3) {
						Wardraft_Network_Items_ItemNetwork.Despawn(__this_01,pIVar2);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			}
			pSVar4 = this.spawned;
			if (pSVar4 != null) {
				iVar1 = pSVar4._size;
				pSVar4._size = 0;
				pSVar4._version = pSVar4._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar4._items,0,iVar1);
				}
				if (this.rigs != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,this.rigs,  Method_System_Collections_Generic_List<HolsterSelfTest_Rig>_GetEnumerator__);
					SStack_80._index = SStack_b8._index;
					SStack_80._version = SStack_b8._version;
					SStack_80._list = SStack_b8._list;
					SStack_80._current = SStack_b8._current;
					while( true ) {
						bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_Rig>_MoveNext__);
						pIVar2 = SStack_80._current;
						if (!bVar3) break;
						pUVar6 = *(UnityEngine_Object_o **)((long)SStack_80._current + 0x10);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
						if (bVar3) {
							pUVar6 =  UnityEngine_Component.get_gameObject(*(UnityEngine_Component_o **)((long)pIVar2 + 0x10));
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar6);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_Rig>_Dispose__);
					pSVar5 = this.rigs;
					if (pSVar5 != null) {
						iVar1 = pSVar5._size;
						pSVar5._size = 0;
						pSVar5._version = pSVar5._version + 1;
						if (0 < iVar1) {
							System_Array.Clear(pSVar5._items,0,iVar1);
						}
						return;
					}
				}
			}
		}
		LAB_029e7ce8:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<PartA>d__40))]
	private IEnumerator PartA()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<PartA>d__40_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static Vector3 MirrorX(Vector3 v)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.z = v.z;
		UVar1.y = v.y;
		UVar1.x = -v.x;
		return UVar1;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<PartA2>d__42))]
	private IEnumerator PartA2()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<PartA2>d__42_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<PartB>d__43))]
	private IEnumerator PartB()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<PartB>d__43_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Update()
	{
		System_Collections_Generic_List_ValueTuple_float__int__Action___o *__this_00;
		Wardraft_Dev_FakeItemServer_o *pWVar1;
		Il2CppObject *pIVar2;
		int index;
		int index_00;
		float fVar3;
		System_ValueTuple_float__int__object__o SVar4;
		System_ValueTuple_float__int__object__o SVar5;

		pWVar1 = this.server;
		if (pWVar1 == null) {
			return;
		}
		fVar3 = UnityEngine_Time.get_time();
		__this_00 = pWVar1.pending;
		if (__this_00 != null) {
			index_00 = 0;
			index = -1;
			do {
				while (__this_00._size <= index_00) {
					if (index < 0) {
						return;
					}
					SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
					pIVar2 = SVar4.Item3;
					if ((pWVar1.pending == null) || (System_Collections_Generic_List<ValueTuple<float,_int,_object>>.RemoveAt(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_RemoveAt__), pIVar2 == null)) goto LAB_0292ccec;
					(*pIVar2[1].monitor)(pIVar2[4].klass,pIVar2[2].monitor);
					__this_00 = pWVar1.pending;
					index_00 = 0;
					index = -1;
					if (__this_00 == null) goto LAB_0292ccec;
				}
				SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(__this_00,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
				if (SVar4.Item1 <= fVar3) {
					if (-1 < index) {
						if (pWVar1.pending == null) break;
						SVar4 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index_00,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (pWVar1.pending == null) break;
						SVar5 = System_Collections_Generic_List<ValueTuple<float,_int,_object>>.get_Item(pWVar1.pending,index,  Method_System_Collections_Generic_List<ValueTuple<float,_int,_Action>>_get_Item__);
						if (SVar5.Item2 <= SVar4.Item2) goto LAB_0292cc90;
					}
					index = index_00;
				}
		LAB_0292cc90:
				__this_00 = pWVar1.pending;
				index_00 = index_00 + 1;
			} while (__this_00 != null);
		}
		LAB_0292ccec:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Il2CppClass *__this_00;
		float deltaTime;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.worlds,  Method_System_Collections_Generic_List<HolsterSelfTest_World>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_World>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_World>_Dispose__);
					Wardraft_Dev_HolsterSelfTest.SyncRemoteHands(this,method_00);
					return;
				}
				if (SStack_48._current == null) break;
				__this_00 = SStack_48._current[3].klass;
				deltaTime = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	private void SyncRemoteHands()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_int__object__o *pSVar3;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Il2CppClass *pIVar4;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_HolsterSelfTest_World__o *__this_02;
		UnityEngine_Transform_o *pUVar5;
		Il2CppClass *x;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Object_o *x_00;
		void *pvVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_120;
		Il2CppObject *pIStack_f8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		SStack_f0._getEnumeratorRetType = 0;
		SStack_f0._36_4_ = 0;
		SStack_f0._version = 0;
		SStack_f0._index = 0;
		SStack_f0._dictionary = 0x0;
		SStack_f0._current.value = 0x0;
		SStack_f0._current.key = 0x0;
		pIStack_f8 = 0x0;
		if (this.worlds == null) {
			ThrowNullReferenceException(0,method);
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, this.worlds,  Method_System_Collections_Generic_List<HolsterSelfTest_World>_GetEnumerator__);
		SStack_c0._index = SStack_120._version;
		SStack_c0._version = SStack_120._index;
		SStack_c0._list = SStack_120._dictionary;
		SStack_c0._current = SStack_120._current.key;
		do {
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_World>_MoveNext__);
			pIVar1 = SStack_c0._current;
			if (!bVar2) {
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<HolsterSelfTest_World>_Dispose__);
				return;
			}
			pSVar3 = *(System_Collections_Generic_Dictionary_int__object__o **) &(((Il2CppClass_1 *)&(SStack_c0._current).klass).this_arg).bits;
			System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_120,pSVar3,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_GetEnumerator__);
			SStack_f0._version = SStack_120._version;
			SStack_f0._index = SStack_120._index;
			SStack_f0._dictionary = SStack_120._dictionary;
			SStack_f0._current.value = SStack_120._current.value;
			SStack_f0._current.key = SStack_120._current.key;
			SStack_f0._getEnumeratorRetType = SStack_120._getEnumeratorRetType;
			SStack_f0._36_4_ = SStack_120._36_4_;
			while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_HolsterSelfTest_Rig>_MoveNext__), bVar2) {
				__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass49_0_TypeInfo);
				System_Object.ctor(__this_00);
				__this_00[1].monitor = SStack_f0._current.value;
				__this_00[1].klass = SStack_f0._current.key;
				func_0x026009b8(&__this_00[1].monitor,0);
				__this_02 = this.worlds;
				__this_01 =  func_0x02600c80(System_Predicate<HolsterSelfTest_World>_TypeInfo);
				System_Predicate<object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass49_0_<SyncRemoteHands>b__0__, 0x0);
				pIVar4 =  System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<HolsterSelfTest_World>_Find__);
				if ((pIVar4 != null) && (pIVar1 != pIVar4)) {
					pSVar3 = *(System_Collections_Generic_Dictionary_int__object__o **) &(pIVar4._1).this_arg.bits;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar3,*(int *)&__this_00[1].klass,&pIStack_f8,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_TryGetValue__);
					if (bVar2) {
						pvVar7 = __this_00[1].monitor;
						pUVar5 = *(UnityEngine_Transform_o **)((long)pvVar7 + 0x18);
						UVar15 = UnityEngine_Transform.get_position(pIStack_f8[1].monitor);
						fVar9 = *(float *)&(pIVar4._1).namespaze;
						fVar10 = *(float *)((long)&(pIVar4._1).namespaze + 4);
						fVar11 = *(float *)&(pIVar4._1).byval_arg.data;
						fVar12 = *(float *)&((Il2CppClass_1 *)&pIVar1.klass).namespaze;
						fVar13 = *(float *)((long)&((Il2CppClass_1 *)&pIVar1.klass).namespaze + 4);
						fVar8 = *(float *)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data;
						UVar14 = UnityEngine_Transform.get_rotation(pIStack_f8[1].monitor);
						position.x = (UVar15.x - fVar9) + fVar12;
						position.y = (UVar15.y - fVar10) + fVar13;
						position.z = (UVar15.z - fVar11) + fVar8;
						UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,UVar14);
						x = pIStack_f8[4].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar2) {
							pUVar6 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar7 + 0x28) + 0x28);
							pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[4].klass);
							UVar15 = UnityEngine_Transform.get_position(pUVar5);
							fVar9 = *(float *)&(pIVar4._1).namespaze;
							fVar10 = *(float *)((long)&(pIVar4._1).namespaze + 4);
							fVar11 = *(float *)&(pIVar4._1).byval_arg.data;
							fVar12 = *(float *)&((Il2CppClass_1 *)&pIVar1.klass).namespaze;
							fVar13 = *(float *)((long)&((Il2CppClass_1 *)&pIVar1.klass).namespaze + 4);
							fVar8 = *(float *)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data;
							pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[4].klass);
							UVar14 = UnityEngine_Transform.get_rotation(pUVar5);
							position_00.x = (UVar15.x - fVar9) + fVar12;
							position_00.y = (UVar15.y - fVar10) + fVar13;
							position_00.z = (UVar15.z - fVar11) + fVar8;
							UnityEngine_Transform.SetPositionAndRotation(pUVar6,position_00,UVar14);
						}
						x_00 = pIStack_f8[4].monitor;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
						if (bVar2) {
							pUVar6 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar7 + 0x28) + 0x30);
							pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[4].monitor);
							UVar15 = UnityEngine_Transform.get_position(pUVar5);
							fVar9 = *(float *)&(pIVar4._1).namespaze;
							fVar10 = *(float *)((long)&(pIVar4._1).namespaze + 4);
							fVar11 = *(float *)&(pIVar4._1).byval_arg.data;
							fVar12 = *(float *)&((Il2CppClass_1 *)&pIVar1.klass).namespaze;
							fVar13 = *(float *)((long)&((Il2CppClass_1 *)&pIVar1.klass).namespaze + 4);
							fVar8 = *(float *)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data;
							pUVar5 = UnityEngine_Component.get_transform(pIStack_f8[4].monitor);
							UVar14 = UnityEngine_Transform.get_rotation(pUVar5);
							position_01.x = (UVar15.x - fVar9) + fVar12;
							position_01.y = (UVar15.y - fVar10) + fVar13;
							position_01.z = (UVar15.z - fVar11) + fVar8;
							UnityEngine_Transform.SetPositionAndRotation(pUVar6,position_01,UVar14);
						}
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_HolsterSelfTest_Rig>_Dispose__);
		} while( true );
	}

	private HolsterSelfTest.World MakeWorld(string name, int actor, Vector3 origin, int[] everyone)
	{
		int iVar1;
		int key;
		uint uVar2;
		bool local;
		Il2CppObject *__this_00;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar3;
		System_String_o *pSVar4;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		long lVar5;
		Il2CppObject *arg1;
		Wardraft_Dev_HolsterSelfTest_Rig_o *value;
		System_Collections_Generic_Dictionary_int__object__o *__this_02;
		System_Collections_Generic_List_HolsterSelfTest_Rig__o *__this_03;
		System_Func_T1__T2__TResult__o *__this_04;
		System_Func_T__TResult__o *__this_05;
		System_Collections_Generic_List_HolsterSelfTest_World__o *__this_06;
		MethodInfo *pMVar6;
		ulong uVar7;
		Wardraft_Dev_HolsterSelfTest_Rig_array *pWVar8;
		Wardraft_Dev_HolsterSelfTest_World_array *pWVar9;
		undefined8 *puVar10;
		Il2CppObject *pIVar11;
		Il2CppClass *pIVar12;
		uint *puVar13;
		Il2CppType *pIVar14;
		Wardraft_Network_Items_IItemTransport_o *transport;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o at;
		undefined1 auVar19 [16];
		int iStack_74;

		fVar18 = origin.z;
		fVar17 = origin.y;
		fVar16 = origin.x;
		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass50_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = this;
			func_0x026009b8(&__this_00[1].monitor,this);
			*(int *)&__this_00[2].klass = actor;
			auVar19 = func_0x02600c80(Wardraft_Dev_HolsterSelfTest_World_TypeInfo);
			pIVar12 = auVar19._0_8_;
			Wardraft_Dev_HolsterSelfTest_World.ctor(pIVar12,auVar19._8_8_);
			if (pIVar12 != null) {
				(pIVar12._1).name = (char *)name;
				func_0x026009b8();
				*(float *)&(pIVar12._1).namespaze = fVar16;
				*(float *)((long)&(pIVar12._1).namespaze + 4) = fVar17;
				*(float *)&(pIVar12._1).byval_arg.data = fVar18;
				pIVar11 = __this_00 + 1;
				pIVar11.klass = pIVar12;
				func_0x026009b8(pIVar11,pIVar12);
				if (this.server != null) {
					pIVar12 = pIVar11.klass;
					pWVar3 = Wardraft_Dev_FakeItemServer.AddClient(this.server,*(int *)&__this_00[2].klass);
					if (pIVar12 != null) {
						puVar13 = &(pIVar12._1).byval_arg.bits;
						*(Wardraft_Dev_FakeItemServer_Client_o **)puVar13 = pWVar3;
						func_0x026009b8(puVar13,pWVar3);
						pIVar12 = pIVar11.klass;
						if (pIVar12 != null) {
							transport = *(Wardraft_Network_Items_IItemTransport_o **)&(pIVar12._1).byval_arg.bits;
							pSVar4 = System_String.Concat("Holster-",name);
							__this_01 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
							Wardraft_Network_Items_ItemNetwork.ctor(__this_01,transport,pSVar4);
							if (__this_01 != null) {
								(__this_01._WorldOrigin_k__BackingField).x = fVar16;
								(__this_01._WorldOrigin_k__BackingField).y = fVar17;
								(__this_01._WorldOrigin_k__BackingField).z = fVar18;
								pIVar14 = &(pIVar12._1).this_arg;
								pIVar14.data = __this_01;
								func_0x026009b8(pIVar14,__this_01);
								pIVar12 = pIVar11.klass;
								if ((pIVar12 != null) && (lVar5 = *(long *)&(pIVar12._1).byval_arg.bits, lVar5 != 0)) {
									*(void **)(lVar5 + 0x20) = (pIVar12._1).this_arg.data;
									func_0x026009b8();
									if (everyone != null) {
										if (0 < (int)everyone.Length) {
											uVar15 = 0;
											uVar7 = everyone.Length & 0xffffffff;
											do {
												key = everyone[uVar15];
												iStack_74 = key;
												arg1 = func_0x02600b74(int_TypeInfo,&iStack_74);
												pMVar6 = 0x0;
												pSVar4 = System_String.Format("{0}_P{1}",name,arg1);
												iVar1 = *(int *)&__this_00[2].klass;
												if ((Wardraft_Dev_HolsterSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Dev_HolsterSelfTest_TypeInfo);
												}
												local = key == iVar1;
												at.x = fVar16 + (float)key + (float)key;
												at.y = fVar17 + 0.0;
												at.z = fVar18 + 0.0;
												value = Wardraft_Dev_HolsterSelfTest.MakeRig(pSVar4,at,local,local,pMVar6);
												if ((pIVar11.klass == null) || (__this_02 = *(System_Collections_Generic_Dictionary_int__object__o **) &(pIVar11.klass._1).this_arg.bits, __this_02 == null)) goto LAB_029e8e3c;
												System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_02,key,value,  Method_System_Collections_Generic_Dictionary<int,_HolsterSelfTest_Rig>_set_Item__);
												pMVar6 = Method_System_Collections_Generic_List<HolsterSelfTest_Rig>_Add__;
												__this_03 = this.rigs;
												if (__this_03 == null) goto LAB_029e8e3c;
												pWVar8 = __this_03._items;
												__this_03._version = __this_03._version + 1;
												if (pWVar8 == null) goto LAB_029e8e3c;
												uVar2 = __this_03._size;
												if (uVar2 < (uint)pWVar8.Length) {
													__this_03._size = uVar2 + 1;
													pWVar8[(int)uVar2] = value;
													func_0x026009b8(pWVar8.m_Items + (int)uVar2,value);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(__this_03, value, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
												}
												uVar2 = (uint)everyone.Length;
												uVar7 = (ulong)uVar2;
												uVar15 = uVar15 + 1;
											} while ((long)uVar15 < (long)(int)uVar2);
										}
										if (pIVar11.klass != null) {
											lVar5 = *(long *)&(pIVar11.klass._1).byval_arg.bits;
											__this_04 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
											System_Func<int,_bool,_object>.ctor(__this_04,__this_00, (longlong) Method_Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass50_0_<MakeWorld>b__0__,null);
											if (lVar5 != 0) {
												puVar10 = (undefined8 *)(lVar5 + 0x30);
												*puVar10 = __this_04;
												func_0x026009b8(puVar10,__this_04);
												if (pIVar11.klass != null) {
													lVar5 = *(long *)&(pIVar11.klass._1).byval_arg.bits;
													__this_05 =  func_0x02600c80(System_Func<int,_IStowRack>_TypeInfo);
													System_Func<int,_object>.ctor(__this_05,__this_00, (longlong) Method_Wardraft_Dev_HolsterSelfTest_<>c__DisplayClass50_0_<MakeWorld>b__1__,null);
													if (lVar5 != 0) {
														puVar10 = (undefined8 *)(lVar5 + 0x60);
														*puVar10 = __this_05;
														func_0x026009b8(puVar10,__this_05);
														pMVar6 = Method_System_Collections_Generic_List<HolsterSelfTest_World>_Add__;
														__this_06 = this.worlds;
														if (__this_06 != null) {
															pIVar12 = pIVar11.klass;
															pWVar9 = __this_06._items;
															__this_06._version = __this_06._version + 1;
															if (pWVar9 != null) {
																uVar2 = __this_06._size;
																if (uVar2 < (uint)pWVar9.Length) {
																	__this_06._size = uVar2 + 1;
																	pWVar9[(int)uVar2] = pIVar12;
																	func_0x026009b8(pWVar9.m_Items + (int)uVar2);
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(__this_06, pIVar12, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
																}
																return pIVar11.klass;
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
		LAB_029e8e3c:
		ThrowNullReferenceException();
	}

	private static NetworkedGrabbable Same(HolsterSelfTest.World w, NetworkedGrabbable other)
	{
		int key;
		bool bVar1;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *this;
		Wardraft_Network_Items_ItemNetwork_o *pWVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_28;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(other,null);
		if (!bVar1) {
			return 0x0;
		}
		key = other.itemId;
		pWStack_28 = 0x0;
		this = pWVar2.items;
		if (this != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this,key, (Il2CppObject **)&pWStack_28,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_TryGetValue__);
			if (!bVar1) {
				pWStack_28 = 0x0;
			}
			return pWStack_28;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<PartC>d__52))]
	private IEnumerator PartC()
	{
		Wardraft_Dev_HolsterSelfTest__PartC_d__52_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<PartC>d__52_TypeInfo,method);
		Wardraft_Dev_HolsterSelfTest_<PartC>d__52.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(HolsterSelfTest.<PartD>d__53))]
	private IEnumerator PartD()
	{
		Wardraft_Dev_HolsterSelfTest__PartD_d__53_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HolsterSelfTest_<PartD>d__53_TypeInfo,method);
		Wardraft_Dev_HolsterSelfTest_<PartD>d__53.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static string Indent(string s)
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;

		bVar3 = System_String.IsNullOrEmpty(s);
		if (!bVar3) {
			pSVar4 = System_String.Replace(s,"\n","\n        ");
			pSVar2 = "        ";
			if ((pSVar2 == null) || (pSVar2._stringLength == 0)) {
				bVar3 = true;
			}
			else {
				bVar3 = false;
			}
			if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
				pSVar4 = pSVar2;
				if (bVar3) {
					pSVar4 = string.Empty;
				}
			}
			else if (!bVar3) {
				iVar1 = pSVar2._stringLength;
				pSVar5 = func_0x026167fc(pSVar4._stringLength + iVar1);
				FUN_049b0c54(pSVar5,0,pSVar2);
				FUN_049b0c54(pSVar5,iVar1,pSVar4);
				pSVar4 = pSVar5;
			}
			return pSVar4;
		}
		return "";
	}

	public void .ctor()
	{
		System_Collections_Generic_List_NetworkedGrabbable__o *__this_00;
		System_Collections_Generic_List_HolsterSelfTest_Rig__o *__this_01;
		System_Collections_Generic_List_HolsterSelfTest_World__o *__this_02;
		MethodInfo *extraout_x1;

		this.includeLocomotion = true;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
		this.spawned = __this_00;
		func_0x026009b8(&this.spawned,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<HolsterSelfTest_Rig>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<HolsterSelfTest_Rig>__ctor__);
		this.rigs = __this_01;
		func_0x026009b8(&this.rigs,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<HolsterSelfTest_World>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,  Method_System_Collections_Generic_List<HolsterSelfTest_World>__ctor__);
		this.worlds = __this_02;
		func_0x026009b8(&this.worlds,__this_02);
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
		Wardraft_Dev_HolsterSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HolsterSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HolsterSelfTest_TypeInfo.static_fields;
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
	internal static Transform <MakeRig>g__T|21_0(string n, Vector3 p, ref HolsterSelfTest.<>c__DisplayClass21_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_5 != 0) && (__this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,*(UnityEngine_Transform_o **)(*param_5 + 0x10),false);
				value.y = (float)param_2;
				value.x = (float)param_1;
				value.z = param_3;
				UnityEngine_Transform.set_localPosition(__this_00,value);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static bool <PartA>g__dmRule|40_0(NetworkedGrabbable x, ref HolsterSelfTest.<>c__DisplayClass40_0 )
	{
		int tag;
		float fVar1;

		if (*param_2 != null) {
			tag = Wardraft_Network_Items_ItemNetwork.RuntimeTag(*param_2,param_1);
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DeathmatchItems_TypeInfo);
			}
			fVar1 = Wardraft_Match_DeathmatchItems.LooseLifetime(param_1,tag);
			return 0.0 < fVar1 && ABS(fVar1) != INFINITY;
		}
		ThrowNullReferenceException();
	}
}

