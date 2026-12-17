// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class ArmsTestKit.Rig // TypeDefIndex: 749
{
	// Fields
	public int actor; // 0x10
	public Transform root; // 0x18
	public Transform head; // 0x20
	public GameObject model; // 0x28
	public PlayerModelRig rig; // 0x30
	public PlayerCombatState state; // 0x38
	public KnifeHolster knife; // 0x40
	public GrenadeBelt belt; // 0x48
	public GunSlots slots; // 0x50
	public HandGrabber left; // 0x58
	public HandGrabber right; // 0x60

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
public sealed class ArmsTestKit.World // TypeDefIndex: 750
{
	// Fields
	public string name; // 0x10
	public int actor; // 0x18
	public Vector3 origin; // 0x1C
	public FakeItemServer.Client itemClient; // 0x28
	public FakeCombatServer.Client combatClient; // 0x30
	public ItemNetwork items; // 0x38
	public CombatNetwork combat; // 0x40
	public readonly Dictionary<int, ArmsTestKit.Rig> players; // 0x48

	// Properties
	public ArmsTestKit.Rig Me { get; }

	// Methods

	public ArmsTestKit.Rig get_Me()
	{
		int iVar1;
		MethodInfo *pMVar2;
		uint uVar3;
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *pSVar4;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar7;
		int iStack_24;

		pMVar2 = Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__;
		pSVar4 = this.players;
		if (pSVar4 == null) {
			ThrowNullReferenceException(0,method);
		}
		iVar1 = this.actor;
		uVar3 = FUN_04258e20(pSVar4,iVar1, *(undefined8 *) (*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Item__ + 0x20) + 0xc0) + 0xf8));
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

	public Vector3 W(Vector3 rel)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.x = rel.x + (this.origin).x;
		UVar1.y = rel.y + (this.origin).y;
		UVar1.z = rel.z + (this.origin).z;
		return UVar1;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_TypeInfo, method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>__ctor__);
		this.players = __this_00;
		func_0x026009b8(&this.players,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class ArmsTestKit.<>c // TypeDefIndex: 751
{
	// Fields
	public static readonly ArmsTestKit.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__9_4; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ArmsTestKit___c_o *this;
		Wardraft_Dev_ArmsTestKit___c_StaticFields *pWVar4;

		this = func_0x02600c80(Wardraft_Dev_ArmsTestKit_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_ArmsTestKit_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_ArmsTestKit_<>c_TypeInfo.static_fields;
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

	internal GunData <Make>b__9_4(int _)
	{
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private struct ArmsTestKit.<>c__DisplayClass10_0 // TypeDefIndex: 752
{
	// Fields
	public ArmsTestKit.Rig r; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class ArmsTestKit.<>c__DisplayClass15_0 // TypeDefIndex: 753
{
	// Fields
	public KeyValuePair<int, ArmsTestKit.Rig> kv; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Late>b__0(ArmsTestKit.World x)
	{
		if (x != null) {
			return x.actor == (this.kv).key;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ArmsTestKit.<>c__DisplayClass9_0 // TypeDefIndex: 754
{
	// Fields
	public ArmsTestKit.World w; // 0x10
	public ArmsTestKit <>4__this; // 0x18
	public int actor; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Transform <Make>b__0(int a, bool left)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *__this_00;
		Wardraft_Dev_FakeItemServer_o *__this_01;
		Il2CppClass *pIVar2;
		UnityEngine_Transform_o *pUVar3;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((this.w != null) && (__this_00 = this.w.players, __this_00 != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_00,a, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_TryGetValue__);
			if (!bVar1) {
				return 0x0;
			}
			if ((this.__4__this != null) && (__this_01 = this.__4__this.itemServer, __this_01 != null)) {
				bVar1 = Wardraft_Dev_FakeItemServer.IsConnected(__this_01,a);
				if (!bVar1) {
					return 0x0;
				}
				if (pIStack_28 != null) {
					if (this.actor == a) {
						if (left) {
							pIVar2 = pIStack_28[5].monitor;
						}
						else {
							pIVar2 = pIStack_28[6].klass;
						}
						if (pIVar2 != null) {
							pUVar3 = UnityEngine_Component.get_transform(pIVar2);
							return pUVar3;
						}
					}
					else {
						pIVar2 = pIStack_28[3].klass;
						if (pIVar2 != null) {
							if (left) {
								return *(UnityEngine_Transform_o **)&(pIVar2._1).byval_arg.bits;
							}
							return (pIVar2._1).this_arg.data;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal IStowRack <Make>b__1(int a)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_int__ArmsTestKit_Rig__o *__this_00;
		Wardraft_Dev_FakeItemServer_o *__this_01;
		Il2CppClass *pIVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((this.w != null) && (__this_00 = this.w.players, __this_00 != null)) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_00,a, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_TryGetValue__);
			if (bVar1) {
				if ((this.__4__this == null) || (__this_01 = this.__4__this.itemServer, __this_01 == null)) goto LAB_028ab454;
				bVar1 = Wardraft_Dev_FakeItemServer.IsConnected(__this_01,a);
				pIVar2 = 0x0;
				if (bVar1) {
					if (pIStack_28 == null) goto LAB_028ab454;
					pIVar2 = pIStack_28[5].klass;
				}
			}
			else {
				pIVar2 = 0x0;
			}
			return pIVar2;
		}
		LAB_028ab454:
		ThrowNullReferenceException();
	}

	internal void <Make>b__2(NetworkedGrabbable it)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *x;
		longlong *plVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(it,null);
		x = 0x0;
		if (bVar3) {
			if (it == null) goto LAB_028ab540;
			x =  UnityEngine_Component.GetComponent<object>(it, Method_UnityEngine_Component_GetComponent<Grenade>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			return;
		}
		if ((this.w != null) && (x != null))
		{
			plVar4 = &x[3].m_CachedPtr;
			*plVar4 = (longlong)this.w.combat;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)plVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)plVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		LAB_028ab540:
		ThrowNullReferenceException();
	}

	internal Transform <Make>b__3(HandGrabber h)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_HandGrabber__Transform__o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		System_Func_HandGrabber__Transform__o *pSVar3;
		UnityEngine_Transform_o *pUStack_28;

		pUStack_28 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(h,null);
		if (bVar1) {
			if ((this.__4__this == null) || (__this_00 = this.__4__this.headOf, __this_00 == null)) goto LAB_028ab61c;
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00, h,(Il2CppObject **)&pUStack_28,  Method_System_Collections_Generic_Dictionary<HandGrabber,_Transform>_TryGetValue__);
			if (bVar1) {
				return pUStack_28;
			}
		}
		if ((this.__4__this != null) && (pSVar3 = this.__4__this.oldHead, pSVar3 != null))
		{
			pUVar2 =  (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,h,pSVar3.method);
			return pUVar2;
		}
		LAB_028ab61c:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ArmsTestKit.<Frames>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 755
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ArmsTestKit_<Frames>d__19_System_Collections_IEnumerator_Reset__);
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
private sealed class ArmsTestKit.<Grip>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 756
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
	public bool down; // 0x28
	public float trigger; // 0x2C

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
			pWVar3 = this.h;
			WStack_38.grip = 0.0;
			if (this.down != false) {
				WStack_38.grip = 1.0;
			}
			WStack_38.trigger = this.trigger;
			SStack_50.hasValue = false;
			SStack_50._1_3_ = 0;
			SStack_50.value.grip = 0.0;
			SStack_50.value.trigger = 0.0;
			SStack_50.value.primary = false;
			SStack_50.value.secondary = false;
			SStack_50.value._10_2_ = 0;
			SStack_50.value.stick.x = 0.0;
			SStack_50.value.stick.y = 0.0;
			WStack_38.primary = false;
			WStack_38.secondary = false;
			WStack_38._10_2_ = 0;
			WStack_38.stick.x = 0.0;
			WStack_38.stick.y = 0.0;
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
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			pSVar2 = Wardraft_Dev_ArmsTestKit.Frames(2,method_00);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ArmsTestKit_<Grip>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class ArmsTestKit.<MoveHand>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 757
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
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
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			pSVar2 = Wardraft_Dev_ArmsTestKit.Frames(8,method_00);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ArmsTestKit_<MoveHand>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class ArmsTestKit.<PressSecondary>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 758
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
	private HandGrabber.SimulatedInput <s>5__2; // 0x28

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
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Vector2_o UVar4;
		bool bVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		undefined8 uVar7;
		undefined4 uVar8;
		undefined1 uVar9;
		undefined1 uVar11;
		undefined2 uVar13;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_80;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_60;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_40;
		undefined4 uVar10;
		undefined3 uVar12;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			bVar5 = false;
			this.__1__state = -1;
		}
		else if (iVar1 == 1) {
			(this._s_5__2).secondary = false;
			pWVar6 = this.h;
			this.__1__state = -1;
			SStack_60.hasValue = false;
			SStack_60._1_3_ = 0;
			SStack_60.value.grip = 0.0;
			SStack_60.value.trigger = 0.0;
			SStack_60.value.primary = false;
			SStack_60.value.secondary = false;
			SStack_60.value._10_2_ = 0;
			SStack_60.value.stick.x = 0.0;
			SStack_60.value.stick.y = 0.0;
			SStack_80.value._4_8_ = *(undefined8 *)&(this._s_5__2).primary;
			SStack_80._0_8_ = *(undefined8 *)&this._s_5__2;
			SStack_80.value.stick.x = (this._s_5__2).stick.y;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_60,&SStack_80, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar6 == null) {
		LAB_028abb18:
				ThrowNullReferenceException();
			}
			UVar4.y = SStack_60.value.stick.y;
			UVar4.x = SStack_60.value.stick.x;
			(pWVar6._Simulated_k__BackingField).value.stick = UVar4;
			(pWVar6._Simulated_k__BackingField).value.trigger = SStack_60.value.trigger;
			(pWVar6._Simulated_k__BackingField).value.primary = (bool)SStack_60.value.primary;
			(pWVar6._Simulated_k__BackingField).value.secondary = (bool)SStack_60.value.secondary;
			*(short *)&(pWVar6._Simulated_k__BackingField).value.field_0xa = SStack_60.value._10_2_;
			(pWVar6._Simulated_k__BackingField).hasValue = (bool)SStack_60.hasValue;
			*(int3 *)&(pWVar6._Simulated_k__BackingField).field_0x1 = SStack_60._1_3_;
			(pWVar6._Simulated_k__BackingField).value.grip = SStack_60.value.grip;
			pMVar3 = extraout_x1_01;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_02;
			}
			pSVar2 = Wardraft_Dev_ArmsTestKit.Frames(2,pMVar3);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			this.__1__state = 2;
			bVar5 = true;
		}
		else if (iVar1 == 0) {
			pWVar6 = this.h;
			this.__1__state = -1;
			if (pWVar6 == null) goto LAB_028abb18;
			UVar4 = (pWVar6._Simulated_k__BackingField).value.stick;
			uVar8 = (pWVar6._Simulated_k__BackingField).value.trigger;
			uVar9 = (pWVar6._Simulated_k__BackingField).value.primary;
			uVar11 = (pWVar6._Simulated_k__BackingField).value.secondary;
			uVar13 = *(undefined2 *)&(pWVar6._Simulated_k__BackingField).value.field_0xa;
			uVar12 = CONCAT21(uVar13,uVar11);
			uVar10 = CONCAT31(uVar12,uVar9);
			uVar7._0_1_ = (pWVar6._Simulated_k__BackingField).hasValue;
			uVar7._1_3_ = *(undefined3 *)&(pWVar6._Simulated_k__BackingField).field_0x1;
			uVar7._4_4_ = (pWVar6._Simulated_k__BackingField).value.grip;
			bVar5 = true;
			SStack_60.value.stick.x = UVar4.x;
			SStack_60.value.stick.y = UVar4.y;
			SStack_60._0_4_ = SUB84(uVar7,0);
			(this._s_5__2).stick.y = SStack_60.value.stick.y;
			(this._s_5__2).primary = (bool)uVar9;
			(this._s_5__2).secondary = (bool)uVar11;
			*(undefined2 *)&(this._s_5__2).field_0xa = uVar13;
			(this._s_5__2).stick.x = SStack_60.value.stick.x;
			(this._s_5__2).grip = (float)uVar7._4_4_;
			(this._s_5__2).trigger = (float)uVar8;
			(this._s_5__2).secondary = true;
			SStack_80.hasValue = false;
			SStack_80._1_3_ = 0;
			SStack_80.value.grip = 0.0;
			SStack_80.value.trigger = 0.0;
			SStack_80.value.primary = false;
			SStack_80.value.secondary = false;
			SStack_80.value._10_2_ = 0;
			SStack_80.value.stick.x = 0.0;
			SStack_80.value.stick.y = 0.0;
			WStack_40.primary = (this._s_5__2).primary;
			WStack_40.secondary = (this._s_5__2).secondary;
			WStack_40._10_2_ = *(undefined2 *)&(this._s_5__2).field_0xa;
			WStack_40.stick.x = (this._s_5__2).stick.x;
			WStack_40.grip = (this._s_5__2).grip;
			WStack_40.trigger = (this._s_5__2).trigger;
			WStack_40.stick.y = SStack_60.value.stick.y;
			SStack_60.value.grip = (float)uVar7._4_4_;
			SStack_60.value.trigger = (float)uVar8;
			SStack_60.value._8_4_ = uVar10;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_80,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar6._Simulated_k__BackingField).value.stick = SStack_80.value.stick;
			(pWVar6._Simulated_k__BackingField).value.trigger = SStack_80.value.trigger;
			(pWVar6._Simulated_k__BackingField).value.primary = SStack_80.value.primary;
			(pWVar6._Simulated_k__BackingField).value.secondary = SStack_80.value.secondary;
			*(undefined2 *)&(pWVar6._Simulated_k__BackingField).value.field_0xa = SStack_80.value._10_2_;
			(pWVar6._Simulated_k__BackingField).hasValue = SStack_80.hasValue;
			*(undefined3 *)&(pWVar6._Simulated_k__BackingField).field_0x1 = SStack_80._1_3_;
			(pWVar6._Simulated_k__BackingField).value.grip = SStack_80.value.grip;
			pMVar3 = extraout_x1;
			if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_00;
			}
			pSVar2 = Wardraft_Dev_ArmsTestKit.Frames(2,pMVar3);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			this.__1__state = 1;
		}
		else {
			bVar5 = false;
		}
		return bVar5;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ArmsTestKit_<PressSecondary>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public sealed class ArmsTestKit // TypeDefIndex: 759
{
	// Fields
	public readonly FakeItemServer itemServer; // 0x10
	public readonly FakeCombatServer combatServer; // 0x18
	public readonly List<ArmsTestKit.World> worlds; // 0x20
	private readonly Dictionary<HandGrabber, Transform> headOf; // 0x28
	private readonly List<GameObject> extra; // 0x30
	private static readonly FieldInfo HandNodeField; // 0x0
	private Func<HandGrabber, Transform> oldHead; // 0x38

	// Methods

	public ArmsTestKit.World Make(string name, int actor, Vector3 origin, int[] everyone)
	{
		undefined4 uVar1;
		int actor_00;
		uint uVar2;
		MethodInfo *pMVar3;
		Il2CppObject *__this_00;
		char **ppcVar4;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar5;
		System_String_o *pSVar6;
		Wardraft_Network_Items_ItemNetwork_o *pWVar7;
		long lVar8;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar9;
		Il2CppClass *pIVar10;
		System_Func_int__GunData__o **ppSVar11;
		void **ppvVar12;
		void *pvVar13;
		Wardraft_Dev_ArmsTestKit_Rig_o *value;
		System_Func_T1__T2__TResult__o *__this_01;
		System_Func_T__TResult__o *__this_02;
		System_Action_NetworkedGrabbable__o *value_00;
		System_Collections_Generic_List_ArmsTestKit_World__o *__this_03;
		System_Func_HandGrabber__Transform__o *__this_04;
		ulong uVar14;
		Wardraft_Dev_ArmsTestKit_World_array *pWVar15;
		System_Func_HandGrabber__Transform__o **ppSVar16;
		Il2CppObject *pIVar17;
		undefined8 *puVar18;
		Il2CppClass *pIVar19;
		uint *puVar20;
		Il2CppType *pIVar21;
		Il2CppClass **ppIVar22;
		Wardraft_Combat_ICombatTransport_o *transport;
		System_Func_int__GunData__o *__this_05;
		ulong uVar23;
		Wardraft_Network_Items_IItemTransport_o *transport_00;
		Wardraft_Dev_ArmsTestKit___c_o *object;
		float fVar24;
		float fVar25;
		float fVar26;
		undefined1 auVar27 [16];

		fVar26 = origin.z;
		fVar25 = origin.y;
		fVar24 = origin.x;
		__this_00 =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<>c__DisplayClass9_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = this;
			func_0x026009b8(&__this_00[1].monitor,this);
			*(int *)&__this_00[2].klass = actor;
			auVar27 = func_0x02600c80(Wardraft_Dev_ArmsTestKit_World_TypeInfo);
			pIVar19 = auVar27._0_8_;
			Wardraft_Dev_ArmsTestKit_World.ctor(pIVar19,auVar27._8_8_);
			if (pIVar19 != null) {
				ppcVar4 = &(pIVar19._1).name;
				*ppcVar4 = (char *)name;
				func_0x026009b8(ppcVar4,name);
				uVar1 = *(undefined4 *)&__this_00[2].klass;
				*(float *)((long)&(pIVar19._1).namespaze + 4) = fVar24;
				*(float *)&(pIVar19._1).byval_arg.data = fVar25;
				*(float *)((long)&(pIVar19._1).byval_arg.data + 4) = fVar26;
				*(undefined4 *)&(pIVar19._1).namespaze = uVar1;
				pIVar17 = __this_00 + 1;
				pIVar17.klass = pIVar19;
				func_0x026009b8(pIVar17,pIVar19);
				if (this.itemServer != null) {
					pIVar19 = pIVar17.klass;
					pWVar5 = Wardraft_Dev_FakeItemServer.AddClient(this.itemServer,*(int *)&__this_00[2].klass);
					if (pIVar19 != null) {
						puVar20 = &(pIVar19._1).byval_arg.bits;
						*(Wardraft_Dev_FakeItemServer_Client_o **)puVar20 = pWVar5;
						func_0x026009b8(puVar20,pWVar5);
						pIVar19 = pIVar17.klass;
						if (pIVar19 != null) {
							transport_00 = *(Wardraft_Network_Items_IItemTransport_o **) &(pIVar19._1).byval_arg.bits;
							pSVar6 = System_String.Concat("Arms-",name);
							pWVar7 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
							Wardraft_Network_Items_ItemNetwork.ctor(pWVar7,transport_00,pSVar6);
							if (pWVar7 != null) {
								(pWVar7._WorldOrigin_k__BackingField).x = fVar24;
								(pWVar7._WorldOrigin_k__BackingField).y = fVar25;
								(pWVar7._WorldOrigin_k__BackingField).z = fVar26;
								puVar20 = &(pIVar19._1).this_arg.bits;
								*(Wardraft_Network_Items_ItemNetwork_o **)puVar20 = pWVar7;
								func_0x026009b8(puVar20,pWVar7);
								pIVar19 = pIVar17.klass;
								if ((pIVar19 != null) && (lVar8 = *(long *)&(pIVar19._1).byval_arg.bits, lVar8 != 0)) {
									*(undefined8 *)(lVar8 + 0x20) = *(undefined8 *)&(pIVar19._1).this_arg.bits;
									func_0x026009b8();
									if (this.combatServer != null) {
										pIVar19 = pIVar17.klass;
										pWVar9 = Wardraft_Dev_FakeCombatServer.AddClient(this.combatServer,*(int *)&__this_00[2].klass);
										if (pIVar19 != null) {
											pIVar21 = &(pIVar19._1).this_arg;
											pIVar21.data = pWVar9;
											func_0x026009b8(pIVar21,pWVar9);
											pIVar19 = pIVar17.klass;
											if (pIVar19 != null) {
												transport = (pIVar19._1).this_arg.data;
												pSVar6 = System_String.Concat("ArmsCombat-",name);
												pIVar10 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
												Wardraft_Combat_CombatNetwork.ctor(pIVar10,transport,pSVar6);
												if (pIVar10 != null) {
													*(float *)&(pIVar10._1).interopData = fVar24;
													*(float *)((long)&(pIVar10._1).interopData + 4) = fVar25;
													*(float *)&(pIVar10._1).klass = fVar26;
													if ((Wardraft_Dev_ArmsTestKit_<>c_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													__this_05 = Wardraft_Dev_ArmsTestKit_<>c.__9__9_4;
													if (__this_05 == null) {
														if ((Wardraft_Dev_ArmsTestKit_<>c_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														object = Wardraft_Dev_ArmsTestKit_<>c.__9;
														__this_05 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
														System_Func<int,_object>.ctor(__this_05,object, (longlong)Method_Wardraft_Dev_ArmsTestKit_<>c_<Make>b__9_4__, 0x0);
														ppSVar11 = &Wardraft_Dev_ArmsTestKit_<>c.__9__9_4;
														*ppSVar11 = __this_05;
														func_0x026009b8(ppSVar11,__this_05);
													}
													ppvVar12 = &(pIVar10._1).fields;
													*ppvVar12 = __this_05;
													func_0x026009b8(ppvVar12,__this_05);
													if (pIVar17.klass != null) {
														(pIVar10._1).events = *(void **)&(pIVar17.klass._1).this_arg.bits;
														func_0x026009b8();
														ppIVar22 = &(pIVar19._1).element_class;
														*ppIVar22 = pIVar10;
														func_0x026009b8(ppIVar22,pIVar10);
														pIVar19 = pIVar17.klass;
														if ((pIVar19 != null) && (pvVar13 = (pIVar19._1).this_arg.data, pvVar13 != (void *)0x0)) {
															*(Il2CppClass **)((long)pvVar13 + 0x20) = (pIVar19._1).element_class;
															func_0x026009b8();
															if (pIVar17.klass != null) {
																pIVar19 = (pIVar17.klass._1).element_class;
																if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Combat_ExplosionSystem.Attach(pIVar19);
																if (everyone != null) {
																	if (0 < (int)everyone.Length) {
																		uVar23 = 0;
																		uVar14 = everyone.Length & 0xffffffff;
																		do {
																			pIVar19 = pIVar17.klass;
																			if (pIVar19 == null) goto LAB_028a8160;
																			actor_00 = everyone[uVar23];
																			pIVar10 = (pIVar19._1).castClass;
																			value = Wardraft_Dev_ArmsTestKit.MakeRig(this, pIVar19,actor_00, actor_00 == *(int *)&__this_00[2].klass, method);
																			if (pIVar10 == null) goto LAB_028a8160;
																			System_Collections_Generic_Dictionary<int,_object>.set_Item(pIVar10,actor_00,value,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_set_Item__);
																			uVar2 = (uint)everyone.Length;
																			uVar14 = (ulong)uVar2;
																			uVar23 = uVar23 + 1;
																		} while ((long)uVar23 < (long)(int)uVar2);
																	}
																	if (pIVar17.klass != null) {
																		lVar8 = *(long *)&(pIVar17.klass._1).byval_arg.bits;
																		__this_01 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
																		System_Func<int,_bool,_object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_ArmsTestKit_<>c__DisplayClass9_0_<Make>b__0__,null);
																		if (lVar8 != 0) {
																			puVar18 = (undefined8 *)(lVar8 + 0x30);
																			*puVar18 = __this_01;
																			func_0x026009b8(puVar18,__this_01);
																			if (pIVar17.klass != null) {
																				lVar8 = *(long *)&(pIVar17.klass._1).byval_arg.bits;
																				__this_02 =  func_0x02600c80(System_Func<int,_IStowRack>_TypeInfo);
																				System_Func<int,_object>.ctor(__this_02,__this_00, (longlong) Method_Wardraft_Dev_ArmsTestKit_<>c__DisplayClass9_0_<Make>b__1__,null);
																				if (lVar8 != 0) {
																					puVar18 = (undefined8 *)(lVar8 + 0x60);
																					*puVar18 = __this_02;
																					func_0x026009b8(puVar18,__this_02);
																					if (pIVar17.klass != null) {
																						pWVar7 = *(Wardraft_Network_Items_ItemNetwork_o **) &(pIVar17.klass._1).this_arg.bits;
																						value_00 =  func_0x02600c80(System_Action<NetworkedGrabbable>_TypeInfo);
																						System_Action<object>.ctor(value_00,__this_00, (longlong)

																										Method_Wardraft_Dev_ArmsTestKit_<>c__DisplayClass9_0_<Make>b__2__,null);
																						if (pWVar7 != null)
																						{
																							Wardraft_Network_Items_ItemNetwork.add_RuntimeItemSpawned(pWVar7,value_00);
																							pMVar3 = Method_System_Collections_Generic_List<ArmsTestKit_World>_Add__;
																							__this_03 = this.worlds;
																							if (__this_03 != null) {
																								pIVar19 = pIVar17.klass;
																								pWVar15 = __this_03._items;
																								__this_03._version = __this_03._version + 1;
																								if (pWVar15 != null) {
																									uVar2 = __this_03._size;
																									if (uVar2 < (uint)pWVar15.Length) {
																										__this_03._size = uVar2 + 1;
																										pWVar15[(int)uVar2] = pIVar19;
																										func_0x026009b8(pWVar15.m_Items + (int)uVar2);
																									}
																									else {
																										System_Collections_Generic_List<object>.AddWithResize( __this_03,pIVar19, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
																									}
																									ppSVar16 = &this.oldHead;
																									if (*ppSVar16 == null) {
																										if ((Wardraft_Weapons_Knife_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										*ppSVar16 = Wardraft_Weapons_Knife_TypeInfo. static_fields.HeadOf;
																										func_0x026009b8(ppSVar16);
																										__this_04 = func_0x02600c80(System_Func<HandGrabber,_Transform>_TypeInfo);
																										System_Func<object,_object>.ctor( __this_04,__this_00, (longlong)

																										Method_Wardraft_Dev_ArmsTestKit_<>c__DisplayClass9_0_<Make>b__3__,null);
																										Wardraft_Weapons_Knife. HeadOf = __this_04;
																										func_0x026009b8(Wardraft_Weapons_Knife_TypeInfo. static_fields,__this_04);
																									}
																									return  pIVar17.klass;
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
		LAB_028a8160:
		ThrowNullReferenceException();
	}

	private ArmsTestKit.Rig MakeRig(ArmsTestKit.World w, int actor, bool local)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar4;
		Il2CppObject *pIVar5;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Object_o *obj;
		System_Object_array *pSVar7;
		System_Type_o *pSVar8;
		Wardraft_Player_PlayerModelRig_o *pWVar9;
		System_Reflection_FieldInfo_o *__this_01;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *pWVar10;
		Wardraft_Holster_KnifeHolster_o *pWVar11;
		Wardraft_Weapons_GrenadeBelt_o *pWVar12;
		Wardraft_Holster_GunSlots_o *pWVar13;
		Wardraft_Interaction_HandGrabber_o *pWVar14;
		UnityEngine_Transform_o *right;
		MethodInfo *method_00;
		ulong uVar15;
		UnityEngine_Object_o *pUVar16;
		UnityEngine_Transform_o **ppUVar17;
		UnityEngine_Transform_o *head;
		System_String_o *pSVar18;
		UnityEngine_GameObject_o **ppUVar19;
		ulong uVar20;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		int iStack_88;
		int iStack_84;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWStack_78;

		pWStack_78 = 0x0;
		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		pWVar4 = func_0x02600c80(Wardraft_Dev_ArmsTestKit_Rig_TypeInfo);
		System_Object.ctor(pWVar4);
		if ((pWVar4 != null) && (pWVar4.actor = actor, w != null)) {
			pSVar18 = w.name;
			iStack_84 = actor;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_84);
			pSVar18 = System_String.Format("__ArmsTest_{0}_P{1}",pSVar18,pIVar5);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,pSVar18);
			if (__this_00 != null) {
				pUVar6 = UnityEngine_GameObject.get_transform(__this_00);
				pWVar4.root = pUVar6;
				func_0x026009b8();
				pWStack_78 = pWVar4;
				func_0x026009b8(&pWStack_78,pWVar4);
				if ((pWStack_78 != null) && (pWStack_78.root != null)) {
					value_00.z = (w.origin).z + 0.0;
					value_00.y = (w.origin).y + 0.0;
					value_00.x = (float)actor * 3.0 + (w.origin).x;
					UnityEngine_Transform.set_position(pWStack_78.root,value_00);
					obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(obj,"holder");
					if (obj != null) {
						UnityEngine_GameObject.SetActive(obj,false);
						pUVar6 = UnityEngine_GameObject.get_transform(obj);
						if (((pWStack_78 != null) && (pUVar6 != null)) && (UnityEngine_Transform.SetParent(pUVar6,pWStack_78.root,false), pWVar4 = pWStack_78, pUVar3 != null)) {
							pUVar6 = UnityEngine_GameObject.get_transform(pUVar3);
							if ((pUVar6 != null) && (pUVar6 = UnityEngine_Transform.Find(pUVar6,"PlayerModel"), pUVar6 != null)) {
								pUVar3 = UnityEngine_Component.get_gameObject(pUVar6);
								pUVar6 = UnityEngine_GameObject.get_transform(obj);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pUVar3 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar6,  Method_UnityEngine_Object_Instantiate<GameObject>__);
								if (pWVar4 != null) {
									ppUVar19 = &pWVar4.model;
									*ppUVar19 = pUVar3;
									func_0x026009b8(ppUVar19,pUVar3);
									if (pWStack_78 != null) {
										pUVar16 = pWStack_78.model;
										pSVar18 = w.name;
										iStack_88 = actor;
										pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_88);
										pSVar18 = System_String.Format("{0}_P{1}_Model",pSVar18,pIVar5);
										if (pUVar16 != null) {
											UnityEngine_Object.set_name(pUVar16,pSVar18);
											if (((pWStack_78 != null) && (pWStack_78.model != null)) && (pSVar7 = UnityEngine_GameObject.GetComponents<object>(pWStack_78.model,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar7 != null)) {
												if (0 < (int)pSVar7.Length) {
													uVar20 = 0;
													uVar15 = pSVar7.Length & 0xffffffff;
													do {
														pUVar16 = pSVar7[uVar20];
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar2 = UnityEngine_Object.op_Inequality(pUVar16,null);
														if (bVar2) {
															if ((pUVar16 == null) || (pSVar8 = System_Object.GetType(pUVar16), pSVar8 == null)) goto LAB_028a8be0;
															pSVar18 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
															bVar2 = System_String.op_Equality(pSVar18,"PlayerModelNetwork");
															if (!bVar2) {
																pSVar8 = System_Object.GetType(pUVar16);
																if (pSVar8 == null) goto LAB_028a8be0;
																pSVar18 =  (*(pSVar8.klass.vtable)._7_unknown.methodPtr) (pSVar8,(pSVar8.klass.vtable)._7_unknown.method);
																bVar2 = System_String.op_Equality(pSVar18,"LocalHandInput");
																if (!bVar2) goto LAB_028a86ec;
															}
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															UnityEngine_Object.DestroyImmediate(pUVar16);
														}
		LAB_028a86ec:
														uVar1 = (uint)pSVar7.Length;
														uVar15 = (ulong)uVar1;
														uVar20 = uVar20 + 1;
													} while ((long)uVar20 < (long)(int)uVar1);
												}
												pWVar4 = pWStack_78;
												if ((pWStack_78 != null) && (pWStack_78.model != null)) {
													pWVar9 =  UnityEngine_GameObject.GetComponent<object>(pWStack_78.model,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
													pWVar4.rig = pWVar9;
													func_0x026009b8(&pWVar4.rig,pWVar9);
													pWVar4 = pWStack_78;
													if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pUVar6 =  Wardraft_Dev_ArmsTestKit.<MakeRig>g__T_10_0(0,0x3fcccccd,0,"Head",&pWStack_78);
													if (pWVar4 != null) {
														ppUVar17 = &pWVar4.head;
														*ppUVar17 = pUVar6;
														func_0x026009b8(ppUVar17,pUVar6);
														if ((pWStack_78 != null) && (pWStack_78.rig != null)) {
															pWStack_78.rig.headTarget = pWStack_78.head;
															func_0x026009b8();
															if (pWStack_78 != null) {
																pWVar9 = pWStack_78.rig;
																pUVar6 =  Wardraft_Dev_ArmsTestKit.<MakeRig>g__T_10_0(0xbe99999a,0x3f99999a,0x3e99999a, "LTarget",&pWStack_78);
																if (pWVar9 != null) {
																	ppUVar17 = &pWVar9.leftHandTarget;
																	*ppUVar17 = pUVar6;
																	func_0x026009b8(ppUVar17,pUVar6);
																	if (pWStack_78 != null) {
																		pWVar9 = pWStack_78.rig;
																		pUVar6 =  Wardraft_Dev_ArmsTestKit.<MakeRig>g__T_10_0(0x3e99999a,0x3f99999a,0x3e99999a, "RTarget",&pWStack_78);
																		if (pWVar9 != null) {
																			ppUVar17 = &pWVar9.rightHandTarget;
																			*ppUVar17 = pUVar6;
																			func_0x026009b8(ppUVar17,pUVar6);
																			handle = Wardraft_Combat_PlayerCombatState_var;
																			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			pSVar8 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
																			if (pSVar8 != null) {
																				__this_01 =  (*(pSVar8.klass.vtable)._87_unknown.methodPtr) (pSVar8,"hideWhenDead",0x24, (pSVar8.klass.vtable)._87_unknown. method);
																				if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																					pIVar5 = UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																					value =  func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
																					if (__this_01 != null) {
																						System_Reflection_FieldInfo.SetValue(__this_01,pIVar5,value);
																						if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																							pUVar6 = UnityEngine_GameObject.get_transform(pWStack_78.model);
																							if ((pWStack_78 != null) && (pUVar6 != null)) {
																								method_00 = 0x1;
																								UnityEngine_Transform.SetParent(pUVar6,pWStack_78.root,true);
																								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								UnityEngine_Object.Destroy(obj);
																								pWVar4 = pWStack_78;
																								if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																									pWVar10 = 

																										UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																									pWVar4.state = pWVar10;
																									func_0x026009b8(&pWVar4.state,pWVar10);
																									pWVar4 = pWStack_78;
																									if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																										pWVar11 = 

																										UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<KnifeHolster>__);
																										pWVar4.knife = pWVar11;
																										func_0x026009b8(&pWVar4.knife,pWVar11);
																										pWVar4 = pWStack_78;
																										if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																											pWVar12 = 

																										UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<GrenadeBelt>__);
																										pWVar4.belt = pWVar12;
																										func_0x026009b8(&pWVar4.belt,pWVar12);
																										pWVar4 = pWStack_78;
																										if ((pWStack_78 != null) && (pWStack_78.model != null)) {
																											pWVar13 = 

																										UnityEngine_GameObject.GetComponent<object>(pWStack_78.model, 

																										Method_UnityEngine_GameObject_GetComponent<GunSlots>__);
																										pWVar4.slots = pWVar13;
																										func_0x026009b8(&pWVar4.slots,pWVar13);
																										if ((pWStack_78 != null) && (pWStack_78.knife != null)) {
																											pWStack_78.knife.combat = w.combat;
																											func_0x026009b8();
																											if ((pWStack_78 != null) && (pWStack_78.knife != null)) {
																												pWStack_78.knife.items = w.items;
																												func_0x026009b8();
																												if ((pWStack_78 != null) && (pWStack_78.belt != null)) {
																													pWStack_78.belt.combat = w.combat;
																													func_0x026009b8();
																													if ((pWStack_78 != null) && (pWStack_78.belt != null)) {
																														pWStack_78.belt.items = w.items;
																														func_0x026009b8();
																														pWVar4 = pWStack_78;
																														if (local) {
																															if (pWStack_78 ==  0x0) goto LAB_028a8be0;
																															pUVar6 = pWStack_78.root;
																															if ((Wardraft_Dev_ArmsTestKit_TypeInfo. _2).cctor_finished == 0) {
																																func_0x02600b6c();
																															}
																															local_00.z = 0.3;
																															local_00.x = -0.3;
																															local_00.y = 1.2;
																															pWVar14 = Wardraft_Dev_ArmsTestKit.MakeHand(pUVar6,4,local_00,method_00);
																										pWVar4.left = pWVar14;
																										func_0x026009b8(&pWVar4.left,pWVar14);
																										pWVar4 = pWStack_78;
																										if (pWStack_78 == null) goto LAB_028a8be0;
																										local_01.z = 0.3;
																										local_01.x = 0.3;
																										local_01.y = 1.2;
																										pWVar14 = Wardraft_Dev_ArmsTestKit.MakeHand(pWStack_78.root,5,local_01, method_00);
																										pWVar4.right = pWVar14;
																										func_0x026009b8(&pWVar4.right,pWVar14);
																										if ((pWStack_78 == null) || (pWStack_78.left == null)) goto LAB_028a8be0;
																										pWVar9 = pWStack_78.rig;
																										head = pWStack_78.head;
																										pUVar6 = UnityEngine_Component.get_transform( pWStack_78.left);
																										if ((pWStack_78 == null) || ((pWStack_78.right == 0x0 || (right = UnityEngine_Component.get_transform(pWStack_78.right), pWVar9 ==  0x0)))) goto LAB_028a8be0;
																										Wardraft_Player_PlayerModelRig.SetLocalSources(pWVar9,head,pUVar6,right);
																										if (pWStack_78 == null) goto LAB_028a8be0;
																										if (pWStack_78.slots == null) goto LAB_028a8be0;
																										Wardraft_Holster_GunSlots.SetLocal(pWStack_78.slots,pWStack_78.left, pWStack_78.right);
																										if ((pWStack_78 == null) || (this.headOf == null)) goto LAB_028a8be0;
																										System_Collections_Generic_Dictionary<object,_object>.set_Item(this.headOf,pWStack_78.left, pWStack_78.head,  Method_System_Collections_Generic_Dictionary<HandGrabber,_Transform>_set_Item__);
																										if ((pWStack_78 == null) || (this.headOf == null)) goto LAB_028a8be0;
																										System_Collections_Generic_Dictionary<object,_object>.set_Item(this.headOf,pWStack_78.right,pWStack_78.head,  Method_System_Collections_Generic_Dictionary<HandGrabber,_Transform>_set_Item__);
																										}
																										if ((pWStack_78 != null) && (pWStack_78.state != null)) {
																											Wardraft_Combat_PlayerCombatState.Init(pWStack_78.state,w.combat,actor, local);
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
		LAB_028a8be0:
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
					if ((Wardraft_Dev_ArmsTestKit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_ArmsTestKit_TypeInfo);
					}
					__this_00 = Wardraft_Dev_ArmsTestKit.HandNodeField;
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

	public void ConnectAll()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.worlds == null) {
			ThrowNullReferenceException(0,method);
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
		while( true ) {
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
			pIVar1 = SStack_48._current;
			if (!bVar2) {
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
				return;
			}
			Wardraft_Dev_FakeItemServer.Join(this.itemServer,SStack_48._current[2].monitor);
			if (pIVar1[3].klass == null) break;
			*(undefined1 *)&((pIVar1[3].klass)._1).byval_arg.bits = 1;
		}
		ThrowNullReferenceException();
	}

	public void ArmLocals()
	{
		Il2CppObject *__this_00;
		bool bVar1;
		Wardraft_Dev_ArmsTestKit_Rig_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_Holster_KnifeHolster_o *__this_01;
		Wardraft_Weapons_GrenadeBelt_o *__this_02;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		if (this.worlds == null) {
			ThrowNullReferenceException(0,method);
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,this.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
		SStack_50._index = SStack_68._index;
		SStack_50._version = SStack_68._version;
		SStack_50._list = SStack_68._list;
		SStack_50._current = SStack_68._current;
		while( true ) {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
			__this_00 = SStack_50._current;
			if (!bVar1) {
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
				return;
			}
			pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(SStack_50._current,method_00);
			__this_01 = pWVar2.knife;
			pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(__this_00,method_01);
			pWVar3 = pWVar2.left;
			pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(__this_00,method_02);
			Wardraft_Holster_KnifeHolster.SetLocal(__this_01,pWVar3,pWVar2.right);
			pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(__this_00,method_03);
			__this_02 = pWVar2.belt;
			pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(__this_00,method_04);
			if (pWVar2 == null) break;
			pWVar3 = pWVar2.left;
			pWVar2 = Wardraft_Dev_ArmsTestKit_World.get_Me(__this_00,method_05);
			Wardraft_Weapons_GrenadeBelt.SetLocal(__this_02,pWVar3,pWVar2.right);
		}
		ThrowNullReferenceException();
	}

	public void Pump()
	{
		bool bVar1;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.itemServer != null) {
			Wardraft_Dev_FakeItemServer.Pump(this.itemServer);
			if (this.combatServer != null) {
				Wardraft_Dev_FakeCombatServer.Pump(this.combatServer);
				if (this.worlds != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
					while( true ) {
						bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
						if (!bVar1) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
							return;
						}
						if (SStack_38._current == null) break;
						Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[4].klass);
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Late()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Il2CppClass *__this_02;
		Wardraft_Network_Items_ItemNetwork_o *__this_03;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar5;
		void *pvVar6;
		System_Collections_Generic_List_ArmsTestKit_World__o *__this_04;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o position_02;
		UnityEngine_Quaternion_o UVar14;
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
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, this.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
			SStack_c0._index = SStack_120._version;
			SStack_c0._version = SStack_120._index;
			SStack_c0._list = SStack_120._dictionary;
			SStack_c0._current = SStack_120._current.key;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__), bVar2) {
				__this_03 = *(Wardraft_Network_Items_ItemNetwork_o **) &(((Il2CppClass_1 *)&(SStack_c0._current).klass).this_arg).bits;
				fVar7 = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_03,fVar7);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
			if (this.worlds != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, this.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
				SStack_c0._index = SStack_120._version;
				SStack_c0._version = SStack_120._index;
				SStack_c0._list = SStack_120._dictionary;
				SStack_c0._current = SStack_120._current.key;
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
					pIVar1 = SStack_c0._current;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
						return;
					}
					pIVar3 = ((Il2CppClass_1 *)&(SStack_c0._current).klass).castClass;
					System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_120,pIVar3,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_GetEnumerator__);
					SStack_f0._version = SStack_120._version;
					SStack_f0._index = SStack_120._index;
					SStack_f0._dictionary = SStack_120._dictionary;
					SStack_f0._current.value = SStack_120._current.value;
					SStack_f0._current.key = SStack_120._current.key;
					SStack_f0._getEnumeratorRetType = SStack_120._getEnumeratorRetType;
					SStack_f0._36_4_ = SStack_120._36_4_;
					while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ArmsTestKit_Rig>_MoveNext__), bVar2) {
						__this_00 =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<>c__DisplayClass15_0_TypeInfo);
						System_Object.ctor(__this_00);
						__this_00[1].monitor = SStack_f0._current.value;
						__this_00[1].klass = SStack_f0._current.key;
						func_0x026009b8(&__this_00[1].monitor,0);
						__this_04 = this.worlds;
						__this_01 =  func_0x02600c80(System_Predicate<ArmsTestKit_World>_TypeInfo);
						System_Predicate<object>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_ArmsTestKit_<>c__DisplayClass15_0_<Late>b__0__, 0x0);
						pIVar3 =  System_Collections_Generic_List<object>.Find(__this_04, __this_01,  Method_System_Collections_Generic_List<ArmsTestKit_World>_Find__);
						if ((pIVar3 != null) && (pIVar1 != pIVar3)) {
							__this_02 = (pIVar3._1).castClass;
							bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_02, *(int *)&__this_00[1].klass,&pIStack_f8,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_TryGetValue__);
							if (bVar2) {
								pvVar6 = __this_00[1].monitor;
								fVar7 = *(float *)((long)&((Il2CppClass_1 *)&pIVar1.klass).namespaze + 4);
								fVar9 = *(float *)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data;
								fVar10 = *(float *)((long)&(((Il2CppClass_1 *)&pIVar1.klass).byval_arg).data + 4);
								fVar11 = *(float *)((long)&(pIVar3._1).namespaze + 4);
								fVar12 = *(float *)&(pIVar3._1).byval_arg.data;
								fVar8 = *(float *)((long)&(pIVar3._1).byval_arg.data + 4);
								pUVar4 = *(UnityEngine_Transform_o **)((long)pvVar6 + 0x18);
								UVar13 = UnityEngine_Transform.get_position(pIStack_f8[1].monitor);
								UVar14 = UnityEngine_Transform.get_rotation(pIStack_f8[1].monitor);
								fVar9 = fVar9 - fVar12;
								fVar10 = fVar10 - fVar8;
								fVar7 = fVar7 - fVar11;
								position.x = fVar7 + UVar13.x;
								position.y = fVar9 + UVar13.y;
								position.z = fVar10 + UVar13.z;
								UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,UVar14);
								pUVar4 = *(UnityEngine_Transform_o **)((long)pvVar6 + 0x20);
								UVar13 = UnityEngine_Transform.get_position(pIStack_f8[2].klass);
								UVar14 = UnityEngine_Transform.get_rotation(pIStack_f8[2].klass);
								position_00.x = fVar7 + UVar13.x;
								position_00.y = fVar9 + UVar13.y;
								position_00.z = fVar10 + UVar13.z;
								UnityEngine_Transform.SetPositionAndRotation(pUVar4,position_00,UVar14);
								x = pIStack_f8[5].monitor;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar2) {
									pUVar5 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar6 + 0x30) + 0x28);
									pUVar4 = UnityEngine_Component.get_transform(pIStack_f8[5].monitor);
									UVar13 = UnityEngine_Transform.get_position(pUVar4);
									pUVar4 = UnityEngine_Component.get_transform(pIStack_f8[5].monitor);
									UVar14 = UnityEngine_Transform.get_rotation(pUVar4);
									position_01.x = fVar7 + UVar13.x;
									position_01.y = fVar9 + UVar13.y;
									position_01.z = fVar10 + UVar13.z;
									UnityEngine_Transform.SetPositionAndRotation(pUVar5,position_01,UVar14);
								}
								pIVar3 = pIStack_f8[6].klass;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
								if (bVar2) {
									pUVar5 = *(UnityEngine_Transform_o **)(*(long *)((long)pvVar6 + 0x30) + 0x30);
									pUVar4 = UnityEngine_Component.get_transform(pIStack_f8[6].klass);
									UVar13 = UnityEngine_Transform.get_position(pUVar4);
									pUVar4 = UnityEngine_Component.get_transform(pIStack_f8[6].klass);
									UVar14 = UnityEngine_Transform.get_rotation(pUVar4);
									position_02.x = fVar7 + UVar13.x;
									position_02.y = fVar9 + UVar13.y;
									position_02.z = fVar10 + UVar13.z;
									UnityEngine_Transform.SetPositionAndRotation(pUVar5,position_02,UVar14);
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_ArmsTestKit_Rig>_Dispose__);
				} while( true );
			}
		}
		ThrowNullReferenceException();
	}

	public void Block(string name, Vector3 rel, Vector3 size, SurfaceType surface)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Object_o *__this_00;
		System_String_o *value;
		UnityEngine_Transform_o *pUVar4;
		Il2CppObject *pIVar5;
		System_Collections_Generic_List_GameObject__o *__this_01;
		UnityEngine_GameObject_array *pUVar6;
		UnityEngine_Vector3_o value_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,this.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
		SStack_b0._index = SStack_c8._index;
		SStack_b0._version = SStack_c8._version;
		SStack_b0._list = SStack_c8._list;
		SStack_b0._current = SStack_c8._current;
		while( true ) {
			bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__);
			pIVar5 = SStack_b0._current;
			if (!bVar3) {
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
				return;
			}
			__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
			value = System_String.Concat("__ArmsTest_",name,"_", pIVar5[1].klass);
			UnityEngine_Object.set_name(__this_00,value);
			UnityEngine_GameObject.set_layer(__this_00,0);
			pUVar4 = UnityEngine_GameObject.get_transform(__this_00);
			value_00.z = rel.z + *(float *)((long)&pIVar5[2].klass + 4);
			value_00.y = rel.y + *(float *)&pIVar5[2].klass;
			value_00.x = rel.x + *(float *)((long)&pIVar5[1].monitor + 4);
			UnityEngine_Transform.set_position(pUVar4,value_00);
			pUVar4 = UnityEngine_GameObject.get_transform(__this_00);
			UnityEngine_Transform.set_localScale(pUVar4,size);
			pIVar5 = UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ImpactSurface>__);
			*(int *)&pIVar5[2].klass = surface;
			pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
			__this_01 = this.extra;
			pUVar6 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pUVar6 == null) break;
			uVar1 = __this_01._size;
			if (uVar1 < (uint)pUVar6.Length) {
				__this_01._size = uVar1 + 1;
				pUVar6[(int)uVar1] = __this_00;
				func_0x026009b8(pUVar6.m_Items + (int)uVar1,__this_00);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_01,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
		}
		ThrowNullReferenceException();
	}

	public void Unblock(string name)
	{
		bool bVar1;
		System_Collections_Generic_List_GameObject__o *__this_00;
		UnityEngine_Object_o *x;
		System_String_o *__this_01;
		System_String_o *value;
		int index;

		__this_00 = this.extra;
		if (__this_00 != null) {
			index = __this_00._size + -1;
			if (index < 0) {
				return;
			}
			do {
				x =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<GameObject>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if (x == null) break;
					__this_01 = UnityEngine_Object.get_name(x);
					value = System_String.Concat("__ArmsTest_",name,"_");
					if (__this_01 == null) break;
					bVar1 = System_String.StartsWith(__this_01,value);
					if (bVar1) {
						UnityEngine_GameObject.SetActive(x,false);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(x);
						if (this.extra == null) break;
						System_Collections_Generic_List<object>.RemoveAt(this.extra,index,  Method_System_Collections_Generic_List<GameObject>_RemoveAt__);
					}
				}
				index = index + -1;
				if (index < 0) {
					return;
				}
				__this_00 = this.extra;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void Cleanup()
	{
		int length;
		Il2CppObject *pIVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSVar4;
		System_Collections_Generic_List_NetworkedGrabbable__o *result;
		System_Collections_Generic_List_ArmsTestKit_World__o *pSVar5;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Object_c *pUVar7;
		Wardraft_Combat_CombatNetwork_o *core;
		System_Func_HandGrabber__Transform__o *pSVar8;
		System_Func_HandGrabber__Transform__o **ppSVar9;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_f8;
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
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
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		SStack_e0._list = 0x0;
		SStack_e0._index = 0;
		SStack_e0._version = 0;
		SStack_e0._current = 0x0;
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_f8, this.worlds,  Method_System_Collections_Generic_List<ArmsTestKit_World>_GetEnumerator__);
			SStack_80._index = SStack_f8._index;
			SStack_80._version = SStack_f8._version;
			SStack_80._list = SStack_f8._dictionary;
			SStack_80._current = SStack_f8._currentValue;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_MoveNext__), pIVar1 = SStack_80._current, bVar3) {
				pSVar4 = System_Collections_Generic_Dictionary<int,_object>.get_Values( (((long)SStack_80._current + 0x48)).klass,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Values__);
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_f8,pSVar4,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_ArmsTestKit_Rig>_GetEnumerator__);
				SStack_a0._index = SStack_f8._index;
				SStack_a0._version = SStack_f8._version;
				SStack_a0._dictionary = SStack_f8._dictionary;
				SStack_a0._currentValue = SStack_f8._currentValue;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ArmsTestKit_Rig>_MoveNext__), pIVar2 = SStack_a0._currentValue, bVar3) {
					pUVar6 =  (((long)SStack_a0._currentValue + 0x48)).m_CachedPtr;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
					if (bVar3) {
						Wardraft_Interaction_HandGrabber.DropHeld( (((long)pIVar2 + 0x48)).m_CachedPtr);
					}
					pUVar7 = (((long)pIVar2 + 0x60)).klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if (bVar3) {
						if ((((long)pIVar2 + 0x60)).klass == null)
						{
							ThrowNullReferenceException();
						}
						Wardraft_Interaction_HandGrabber.DropHeld( (((long)pIVar2 + 0x60)).klass);
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ArmsTestKit_Rig>_Dispose__);
				result =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(result,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
				Wardraft_Network_Items_ItemNetwork.GetRuntimeItems((((long)pIVar1 + 0x30)).monitor,result);
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_f8, result,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_c0._index = SStack_f8._index;
				SStack_c0._version = SStack_f8._version;
				SStack_c0._list = SStack_f8._dictionary;
				SStack_c0._current = SStack_f8._currentValue;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), pIVar2 = SStack_c0._current, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pIVar2,null);
					if (bVar3) {
						pUVar6 =  UnityEngine_Component.get_gameObject(pIVar2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar6);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
				core =  (((long)pIVar1 + 0x30)).m_CachedPtr;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_ExplosionSystem.Detach(core);
				pSVar4 = System_Collections_Generic_Dictionary<int,_object>.get_Values( (((long)pIVar1 + 0x48)).klass,  Method_System_Collections_Generic_Dictionary<int,_ArmsTestKit_Rig>_get_Values__);
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_f8,pSVar4,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_ArmsTestKit_Rig>_GetEnumerator__);
				SStack_a0._index = SStack_f8._index;
				SStack_a0._version = SStack_f8._version;
				SStack_a0._dictionary = SStack_f8._dictionary;
				SStack_a0._currentValue = SStack_f8._currentValue;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ArmsTestKit_Rig>_MoveNext__), pIVar1 = SStack_a0._currentValue, bVar3) {
					pUVar7 = (((long)SStack_a0._currentValue + 0x18)).klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if (bVar3) {
						if ((((long)pIVar1 + 0x18)).klass == null)
						{
							ThrowNullReferenceException();
						}
						pUVar6 =  UnityEngine_Component.get_gameObject( (((long)pIVar1 + 0x18)).klass);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar6);
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_ArmsTestKit_Rig>_Dispose__);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<ArmsTestKit_World>_Dispose__);
			if (this.extra != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_f8, this.extra,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
				SStack_e0._index = SStack_f8._index;
				SStack_e0._version = SStack_f8._version;
				SStack_e0._list = SStack_f8._dictionary;
				SStack_e0._current = SStack_f8._currentValue;
				while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar1 = SStack_e0._current, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pIVar1,null);
					if (bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pIVar1);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
				pSVar5 = this.worlds;
				if (pSVar5 != null) {
					length = pSVar5._size;
					pSVar5._size = 0;
					pSVar5._version = pSVar5._version + 1;
					if (0 < length) {
						System_Array.Clear(pSVar5._items,0,length);
					}
					ppSVar9 = &this.oldHead;
					pSVar8 = *ppSVar9;
					if (pSVar8 != null) {
						if ((Wardraft_Weapons_Knife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Knife.HeadOf = pSVar8;
						func_0x026009b8(Wardraft_Weapons_Knife_TypeInfo.static_fields,pSVar8);
					}
					*ppSVar9 = 0x0;
					func_0x026009b8(ppSVar9,0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ArmsTestKit.<Frames>d__19))]
	public static IEnumerator Frames(int n)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<Frames>d__19_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(int *)&this[1].monitor = n;
		return this;
	}

	[IteratorStateMachine(typeof(ArmsTestKit.<Grip>d__20))]
	public static IEnumerator Grip(HandGrabber h, bool down, float trigger = 0)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<Grip>d__20_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		this[1].field_0x10 = down;
		*(float *)&this[1].field_0x14 = trigger;
		return this;
	}

	[IteratorStateMachine(typeof(ArmsTestKit.<PressSecondary>d__21))]
	public static IEnumerator PressSecondary(HandGrabber h)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<PressSecondary>d__21_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		return this;
	}

	[IteratorStateMachine(typeof(ArmsTestKit.<MoveHand>d__22))]
	public static IEnumerator MoveHand(HandGrabber h, Vector3 world)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_ArmsTestKit_<MoveHand>d__22_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		*(float *)&this[1].field_0x10 = world.x;
		*(float *)&this[1].field_0x14 = world.y;
		*(float *)&this[2].klass = world.z;
		return this;
	}

	public static Vector3 Part(ArmsTestKit.Rig r, int i)
	{
		Wardraft_Combat_PlayerHitboxes_o *this;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UStack_30;
		UnityEngine_Vector3_o UStack_20;
		float fStack_4;

		UStack_20.z = 0.0;
		UStack_20.x = 0.0;
		UStack_20.y = 0.0;
		UStack_30.z = 0.0;
		UStack_30.x = 0.0;
		UStack_30.y = 0.0;
		fStack_4 = 0.0;
		if (((r != null) && (r.state != null)) && (this = r.state.hitboxes, this != null)) {
			Wardraft_Combat_PlayerHitboxes.GetPart(this,i,&UStack_20,&UStack_30,&fStack_4);
			UVar1.x = (UStack_20.x + UStack_30.x) * 0.5;
			UVar1.z = (UStack_20.z + UStack_30.z) * 0.5;
			UVar1.y = (UStack_20.y + UStack_30.y) * 0.5;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	public static NetworkedGrabbable Same(ArmsTestKit.World w, NetworkedGrabbable other)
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

	public void .ctor()
	{
		Wardraft_Dev_FakeItemServer_o *__this_00;
		Wardraft_Dev_FakeCombatServer_o *__this_01;
		System_Collections_Generic_List_ArmsTestKit_World__o *__this_02;
		System_Collections_Generic_Dictionary_HandGrabber__Transform__o *__this_03;
		System_Collections_Generic_List_GameObject__o *__this_04;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo,method);
		Wardraft_Dev_FakeItemServer.ctor(__this_00);
		this.itemServer = __this_00;
		func_0x026009b8(&this.itemServer,__this_00);
		__this_01 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
		Wardraft_Dev_FakeCombatServer.ctor(__this_01);
		this.combatServer = __this_01;
		func_0x026009b8(&this.combatServer,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<ArmsTestKit_World>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02, Method_System_Collections_Generic_List<ArmsTestKit_World>__ctor__);
		this.worlds = __this_02;
		func_0x026009b8(&this.worlds,__this_02);
		__this_03 =  func_0x02600c80(System_Collections_Generic_Dictionary<HandGrabber,_Transform>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_03,  Method_System_Collections_Generic_Dictionary<HandGrabber,_Transform>__ctor__);
		this.headOf = __this_03;
		func_0x026009b8(&this.headOf,__this_03);
		__this_04 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_04, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.extra = __this_04;
		func_0x026009b8(&this.extra,__this_04);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Il2CppType *handle;
		System_Type_o *pSVar4;
		System_Reflection_FieldInfo_o *pSVar5;
		Wardraft_Dev_ArmsTestKit_StaticFields *pWVar6;

		handle = Wardraft_Interaction_HandGrabber_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar4 != null) {
			pSVar5 =  (*(pSVar4.klass.vtable)._87_unknown.methodPtr) (pSVar4,"handNode",0x24,(pSVar4.klass.vtable)._87_unknown.method);
			Wardraft_Dev_ArmsTestKit.HandNodeField = pSVar5;
			pWVar6 = Wardraft_Dev_ArmsTestKit_TypeInfo.static_fields;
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
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Transform <MakeRig>g__T|10_0(string n, Vector3 p, ref ArmsTestKit.<>c__DisplayClass10_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_5 != 0) && (__this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,*(UnityEngine_Transform_o **)(*param_5 + 0x18),false);
				value.y = (float)param_2;
				value.x = (float)param_1;
				value.z = param_3;
				UnityEngine_Transform.set_localPosition(__this_00,value);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}
}

