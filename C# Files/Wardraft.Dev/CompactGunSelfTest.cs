// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[DefaultMember("Item")]
private class CompactGunSelfTest.World // TypeDefIndex: 865
{
	// Fields
	public string name; // 0x10
	public FakeItemServer.Client client; // 0x18
	public ItemNetwork core; // 0x20
	public Vector3 origin; // 0x28
	public Transform root; // 0x38
	public HandGrabber right; // 0x40
	public HandGrabber left; // 0x48
	public readonly Dictionary<int, NetworkedGrabbable> items; // 0x50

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
private sealed class CompactGunSelfTest.<>c__DisplayClass34_0 // TypeDefIndex: 866
{
	// Fields
	public CompactGunSelfTest <>4__this; // 0x10
	public CompactGunSelfTest.World w; // 0x18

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
		Wardraft_Dev_CompactGunSelfTest_o *pWVar5;
		Wardraft_Dev_CompactGunSelfTest_World_o *item1;
		System_Collections_Generic_List_CompactGunSelfTest_World__o *__this_02;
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
		pIVar3 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass38_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_0291714c;
		*(int *)&pIVar3[1].klass = a;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,item1,a,left,  Method_System_ValueTuple<CompactGunSelfTest_World,_int,_bool>__ctor__);
		if (pWVar5.proxies == null) goto LAB_0291714c;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(pWVar5.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02917000;
		}
		else {
		LAB_02917000:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), item1 == null)) || (pUStack_48 == null)) goto LAB_0291714c;
			UnityEngine_Transform.SetParent(pUStack_48,item1.root,true);
			if (pWVar5.proxies == null) goto LAB_0291714c;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(pWVar5.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = pWVar5.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<CompactGunSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass38_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_0291714c:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<CompactGunSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_0291714c;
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
private sealed class CompactGunSelfTest.<>c__DisplayClass38_0 // TypeDefIndex: 867
{
	// Fields
	public int actor; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Proxy>b__0(CompactGunSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == this.actor;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CompactGunSelfTest.<>c__DisplayClass39_0 // TypeDefIndex: 868
{
	// Fields
	[TupleElementNames(new[] { "viewer", "actor", "left" })]
	public KeyValuePair<ValueTuple<CompactGunSelfTest.World, int, bool>, Transform> kv; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Update>b__0(CompactGunSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == (this.kv).key.Item2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private struct CompactGunSelfTest.<>c__DisplayClass51_0 // TypeDefIndex: 869
{
	// Fields
	public GunData d; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class CompactGunSelfTest.<>c__DisplayClass52_0 // TypeDefIndex: 870
{
	// Fields
	public int shots; // 0x10
	public int clicks; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Handling>b__0(ShotInfo _)
	{
		this.shots = this.shots + 1;
		return;
	}

	internal void <Handling>b__1()
	{
		this.clicks = this.clicks + 1;
		return;
	}
}

// Namespace: 
private sealed class CompactGunSelfTest.<>c__DisplayClass53_0.<<GlockCup>g__OneShot|0>d : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 871
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CompactGunSelfTest.<>c__DisplayClass53_0 <>4__this; // 0x20
	public Action<float> result; // 0x28
	private float <b>5__2; // 0x30
	private float <peak>5__3; // 0x34
	private float <t>5__4; // 0x38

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
		Il2CppObject *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		int iVar2;
		System_Action_float__o *pSVar3;
		Wardraft_Weapons_Gun_o *pWVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		Wardraft_Dev_CompactGunSelfTest___c__DisplayClass53_0_o *pWVar6;
		float fVar7;
		float fVar8;

		if ((uint)this.__1__state < 4) {
			pWVar6 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_00,1.0);
				this.__2__current = __this_00;
				func_0x026009b8(&this.__2__current,__this_00);
				this.__1__state = 1;
				return true;
			case 1:
				this.__1__state = -1;
				if ((pWVar6 == null) || (pWVar6.w == null)) goto code_r0x0291a460;
				pWVar4 = pWVar6.gun;
				pWVar5 = pWVar6.w.right;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
				}
				fVar8 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar4,pWVar5,in_x2);
				this._b_5__2 = fVar8;
				this._peak_5__3 = 0.0;
				if (pWVar6.w == null) goto code_r0x0291a460;
				Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar6.w.right,1.0,method_00);
				fVar8 = UnityEngine_Time.get_time();
				this._t_5__4 = fVar8;
				break;
			case 2:
				this.__1__state = -1;
				if ((pWVar6 == null) || (pWVar6.w == null)) goto code_r0x0291a460;
				fVar8 = this._peak_5__3;
				pWVar4 = pWVar6.gun;
				pWVar5 = pWVar6.w.right;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
				}
				fVar7 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar4,pWVar5,in_x2);
				fVar7 = fVar7 - this._b_5__2;
				if (fVar8 <= fVar7) {
					fVar8 = fVar7;
				}
				this._peak_5__3 = fVar8;
				break;
			case 3:
				pSVar3 = this.result;
				this.__1__state = -1;
				if (pSVar3 == null) goto code_r0x0291a460;
				(*(code *)pSVar3.invoke_impl)(this._peak_5__3,pSVar3.method_code,pSVar3.method);
				goto LAB_0291a3f8;
			}
			fVar8 = UnityEngine_Time.get_time();
			if (0.3 <= fVar8 - this._t_5__4) {
				if (pWVar6.w == null) {
		code_r0x0291a460:
					ThrowNullReferenceException();
				}
				pWVar5 = pWVar6.w.right;
				method_01 = extraout_x1_00;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_01;
				}
				Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar5,0.0,method_01);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar2 = 3;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar2 = 2;
			}
			this.__1__state = iVar2;
			bVar1 = true;
		}
		else {
		LAB_0291a3f8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0_<<GlockCup>g__OneShot_0>d_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<>c__DisplayClass53_0 // TypeDefIndex: 872
{
	// Fields
	public Gun gun; // 0x10
	public CompactGunSelfTest.World w; // 0x18
	public float one; // 0x20
	public float two; // 0x24

	// Methods

	public void .ctor()
	{
		return;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<>c__DisplayClass53_0.<<GlockCup>g__OneShot|0>d))]
	internal IEnumerator <GlockCup>g__OneShot|0(Action<float> result)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0_<<GlockCup>g__OneShot_0>d_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_Action_float__o **)&__this_00[1].field_0x10 = result;
		func_0x026009b8(&__this_00[1].field_0x10,result);
		return __this_00;
	}

	internal void <GlockCup>b__1(float v)
	{
		this.one = v;
		return;
	}

	internal void <GlockCup>b__2(float v)
	{
		this.two = v;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CompactGunSelfTest.<>c__DisplayClass54_0 // TypeDefIndex: 873
{
	// Fields
	public int aShots; // 0x10
	public int bShots; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Network>b__0(ShotInfo _)
	{
		this.aShots = this.aShots + 1;
		return;
	}

	internal void <Network>b__1()
	{
		this.bShots = this.bShots + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CompactGunSelfTest.<Flick>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 874
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public int dir; // 0x28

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
		Il2CppObject *pIVar3;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *pWVar4;
		System_Reflection_PropertyInfo_o *pSVar5;
		undefined4 uStack_28;
		int iStack_24;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			bVar2 = false;
			this.__1__state = -1;
		}
		else if (iVar1 == 1) {
			this.__1__state = -1;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
			}
			pWVar4 = this.hand;
			pSVar5 = Wardraft_Dev_CompactGunSelfTest.FlickProperty;
			uStack_28 = 0;
			pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_28);
			if (pSVar5 == null) {
		LAB_0291a650:
				ThrowNullReferenceException();
			}
			System_Reflection_PropertyInfo.SetValue(pSVar5,pWVar4,pIVar3);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
			bVar2 = true;
		}
		else if (iVar1 == 0) {
			this.__1__state = -1;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
			}
			pWVar4 = this.hand;
			iStack_24 = this.dir;
			pSVar5 = Wardraft_Dev_CompactGunSelfTest.FlickProperty;
			pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_24);
			if (pSVar5 == null) goto LAB_0291a650;
			System_Reflection_PropertyInfo.SetValue(pSVar5,pWVar4,pIVar3);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			this.__1__state = 1;
		}
		else {
			bVar2 = false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Flick>d__43_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<GlockCup>d__53 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 875
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CompactGunSelfTest.World w; // 0x20
	public CompactGunSelfTest <>4__this; // 0x28
	private CompactGunSelfTest.<>c__DisplayClass53_0 <>8__1; // 0x30
	private Magazine <mag>5__2; // 0x38
	private GunForegrip <fg>5__3; // 0x40
	private Quaternion <before>5__4; // 0x48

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
		Wardraft_Weapons_Magazine_o *pWVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Weapons_Gun_o *pWVar5;
		Wardraft_Weapons_GunRecoil_o *__this_00;
		System_Action_float__o *pSVar6;
		System_Collections_IEnumerator_o *pSVar7;
		Il2CppObject *arg1;
		System_String_o *pSVar8;
		Wardraft_Dev_CompactGunSelfTest_World_o *pWVar9;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar10;
		Il2CppObject *pIVar11;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar12;
		int iVar13;
		UnityEngine_Vector3_StaticFields *pUVar14;
		Wardraft_Dev_CompactGunSelfTest___c__DisplayClass53_0_o *pWVar15;
		Wardraft_Dev_CompactGunSelfTest_o *__this_01;
		Wardraft_Weapons_Magazine_o **ppWVar16;
		Wardraft_Weapons_GunForegrip_o *pWVar17;
		Wardraft_Interaction_Grabbable_o *__this_02;
		Wardraft_Dev_CompactGunSelfTest___c__DisplayClass53_0_o **ppWVar18;
		Wardraft_Weapons_GunForegrip_o **ppWVar19;
		Wardraft_Interaction_HandGrabber_o *pWVar20;
		Wardraft_Interaction_HandGrabber_o *y;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Quaternion_o UVar36;
		float fStack_74;
		float fStack_28;
		float fStack_24;

		fStack_24 = 0.0;
		if (9 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar15 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0_TypeInfo,method);
			System_Object.ctor(pWVar15);
			ppWVar18 = &this.__8__1;
			*ppWVar18 = pWVar15;
			func_0x026009b8(ppWVar18,pWVar15);
			if (*ppWVar18 != null) {
				(*ppWVar18).w = this.w;
				func_0x026009b8();
				if ((__this_01 != null) && (__this_01.report != null)) {
					pMVar12 = 0x0;
					System_Text_StringBuilder.AppendLine(__this_01.report,"2c. Glock two-handed cup grip");
					pWVar15 = *ppWVar18;
					if ((pWVar15 != null) && (pWVar15.w != null)) {
						pWVar5 = Wardraft_Dev_CompactGunSelfTest_World.Gun(pWVar15.w,0x25,pMVar12);
						pWVar15.gun = pWVar5;
						func_0x026009b8(&pWVar15.gun,pWVar5);
						if (*ppWVar18 != null) {
							pSVar7 = Wardraft_Dev_CompactGunSelfTest.GrabGun(__this_01,(*ppWVar18).w,0x25,in_x3);
							this.__2__current = pSVar7;
							func_0x026009b8(&this.__2__current,pSVar7);
							this.__1__state = 1;
							return true;
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar9 = this.__8__1.w, pWVar9 == null)) break;
			pWVar2 = Wardraft_Dev_CompactGunSelfTest_World.Mag(pWVar9,0x26,in_x2);
			ppWVar16 = &this._mag_5__2;
			*ppWVar16 = pWVar2;
			func_0x026009b8(ppWVar16,pWVar2);
			pWVar15 = this.__8__1;
			if ((pWVar15 == null) || (pWVar15.w == null)) break;
			pWVar20 = pWVar15.w.left;
			pWVar5 = pWVar15.gun;
			pWVar2 = *ppWVar16;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Dev_CompactGunSelfTest.Insert(pWVar20,pWVar5,pWVar2,0.35,in_x3);
			this.__2__current = pSVar7;
			func_0x026009b8(&this.__2__current,pSVar7);
			iVar13 = 2;
			goto code_r0x0291b350;
		case 2:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar9 = this.__8__1.w, pWVar9 != null)) && ((this._mag_5__2 != 0x0 && (pWVar20 = pWVar9.left, pWVar20 != null)))) {
				pMVar12 = 0x0;
				Wardraft_Interaction_HandGrabber.ClearHeld(pWVar20, this._mag_5__2._Grabbable_k__BackingField);
				pWVar15 = this.__8__1;
				if ((pWVar15 != null) && (pWVar15.w != null)) {
					pWVar20 = pWVar15.w.left;
					pWVar5 = pWVar15.gun;
					if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_Dev_CompactGunSelfTest.Stroke(pWVar20,pWVar5,0.035,pMVar12);
					this.__2__current = pSVar7;
					func_0x026009b8(&this.__2__current,pSVar7);
					iVar13 = 3;
					goto code_r0x0291b350;
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar5 = this.__8__1.gun, pWVar5 != null)) && (__this_01 != null)) {
				Wardraft_Dev_CompactGunSelfTest.Check(__this_01,pWVar5._HasRoundChambered_k__BackingField,"Glock: loaded + racked (the slide still grabs with the cup grip there)",in_x3);
				pWVar15 = this.__8__1;
				if (pWVar15 != null) {
					pWVar15.one = 0.0;
					pWVar15.two = 0.0;
					pSVar6 = func_0x02600c80(System_Action<float>_TypeInfo);
					pMVar12 = Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0_<GlockCup>b__1__;
					FUN_0443463c(pSVar6,pWVar15, Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0_<GlockCup>b__1__,0);
					pSVar7 = Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0.<GlockCup>g__OneShot_0(pWVar15,pSVar6,pMVar12);
					this.__2__current = pSVar7;
					func_0x026009b8(&this.__2__current,pSVar7);
					iVar13 = 4;
					goto code_r0x0291b350;
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this.__8__1 == null) || (pWVar5 = this.__8__1.gun, pWVar5 == null)) break;
			ppWVar19 = &this._fg_5__3;
			*ppWVar19 = pWVar5.foregrip;
			func_0x026009b8(ppWVar19);
			if ((this.__8__1 == null) || ((pWVar9 = this.__8__1.w, pWVar9 == 0x0 || (pWVar20 = pWVar9.left, pWVar20 == null)))) break;
			pUVar4 = UnityEngine_Component.get_transform(pWVar20);
			if ((*ppWVar19 == null) || (pUVar3 = UnityEngine_Component.get_transform(*ppWVar19), pUVar3 == null)) break;
			UVar35 = UnityEngine_Transform.get_position(pUVar3);
			if (((this.__8__1 == null) || (pWVar5 = this.__8__1.gun, pWVar5 == null)) || (pUVar3 = UnityEngine_Component.get_transform(pWVar5), pUVar3 == null)) break;
			UVar33 = UnityEngine_Transform.get_right(pUVar3);
			if (((this.__8__1 == null) || (pWVar5 = this.__8__1.gun, pWVar5 == null)) || (pUVar3 = UnityEngine_Component.get_transform(pWVar5), pUVar3 == null)) break;
			UVar34 = UnityEngine_Transform.get_up(pUVar3);
			if (((this.__8__1 == null) || (pWVar5 = this.__8__1.gun, pWVar5 == null)) || (pUVar3 = UnityEngine_Component.get_transform(pWVar5), pUVar3 == null)) break;
			UVar36 = UnityEngine_Transform.get_rotation(pUVar3);
			fVar26 = UVar36.w;
			fVar23 = UVar36.z;
			fVar31 = UVar36.y;
			fVar29 = UVar36.x;
			UVar36 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
			fVar27 = UVar36.w;
			fVar24 = UVar36.z;
			fVar32 = UVar36.y;
			fVar30 = UVar36.x;
			if (pUVar4 == null) break;
			UVar36.z = (fVar29 * fVar32 + fVar26 * fVar24 + fVar23 * fVar27) - fVar31 * fVar30;
			UVar36.y = (fVar23 * fVar30 + fVar26 * fVar32 + fVar31 * fVar27) - fVar29 * fVar24;
			UVar36.w = ((fVar26 * fVar27 - fVar29 * fVar30) - fVar31 * fVar32) - fVar23 * fVar24;
			position.x = (UVar35.x - UVar33.x * 0.03) - UVar34.x * 0.03;
			position.y = (UVar35.y - UVar33.y * 0.03) - UVar34.y * 0.03;
			position.z = (UVar35.z - UVar33.z * 0.03) - UVar34.z * 0.03;
			UVar36.x = (fVar31 * fVar24 + fVar26 * fVar30 + fVar29 * fVar27) - fVar23 * fVar32;
			UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,UVar36);
			pWVar17 = *ppWVar19;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar17,null);
			if (bVar1) {
				if (((this.__8__1 == null) || (pWVar9 = this.__8__1.w, pWVar9 == null)) || (this._fg_5__3 == null)) break;
				in_x3 = 0x0;
				bVar1 = Wardraft_Weapons_GunForegrip.TryGetGrabDistance(this._fg_5__3,pWVar9.left,&fStack_24);
				if (!bVar1) goto code_r0x0291b300;
				bVar1 = fStack_24 < 0.1;
			}
			else {
		code_r0x0291b300:
				bVar1 = false;
			}
			if (__this_01 != null) {
				Wardraft_Dev_CompactGunSelfTest.Check(__this_01,bVar1,"Glock: the free hand next to the grip can grab the cup grip",in_x3);
				pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar11,1.0);
				this.__2__current = pIVar11;
				func_0x026009b8(&this.__2__current,pIVar11);
				iVar13 = 5;
		code_r0x0291b350:
				this.__1__state = iVar13;
				return true;
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((((this.__8__1 != null) && (pWVar9 = this.__8__1.w, pWVar9 != null)) && (pWVar20 = pWVar9.right, pWVar20 != null)) && (pUVar4 = UnityEngine_Component.get_transform(pWVar20), pUVar4 != null)) {
				UVar36 = UnityEngine_Transform.get_rotation(pUVar4);
				UVar36 = UnityEngine_Quaternion.Inverse(UVar36);
				fVar32 = UVar36.w;
				fVar31 = UVar36.z;
				fVar30 = UVar36.y;
				fVar29 = UVar36.x;
				if (((this.__8__1 != null) && (pWVar5 = this.__8__1.gun, pWVar5 != null)) && (pUVar4 = UnityEngine_Component.get_transform(pWVar5), pUVar4 != null)) {
					UVar36 = UnityEngine_Transform.get_rotation(pUVar4);
					fVar27 = UVar36.w;
					fVar26 = UVar36.z;
					fVar24 = UVar36.y;
					fVar23 = UVar36.x;
					pWVar15 = this.__8__1;
					(this._before_5__4).x = (fVar30 * fVar26 + fVar32 * fVar23 + fVar29 * fVar27) - fVar31 * fVar24;
					(this._before_5__4).y = (fVar31 * fVar23 + fVar32 * fVar24 + fVar30 * fVar27) - fVar29 * fVar26;
					(this._before_5__4).z = (fVar29 * fVar24 + fVar32 * fVar26 + fVar31 * fVar27) - fVar30 * fVar23;
					(this._before_5__4).w = ((fVar32 * fVar27 - fVar29 * fVar23) - fVar30 * fVar24) - fVar31 * fVar26;
					if (((pWVar15 != null) && (pWVar9 = pWVar15.w, pWVar9 != null)) && (this._fg_5__3 != null)) {
						Wardraft_Weapons_GunForegrip.BeginInteract(this._fg_5__3,pWVar9.left);
						if ((((this.__8__1 != null) && (pWVar9 = this.__8__1.w, pWVar9 != null)) && (pWVar20 = pWVar9.left, pWVar20 != null)) && (pUVar4 = UnityEngine_Component.get_transform(pWVar20), pUVar4 != null)) {
							UVar35 = UnityEngine_Transform.get_position(pUVar4);
							pUVar14 = UnityEngine_Vector3_TypeInfo.static_fields;
							UVar33.x = UVar35.x + (pUVar14.upVector).x * 0.12;
							UVar33.y = UVar35.y + (pUVar14.upVector).y * 0.12;
							UVar33.z = UVar35.z + (pUVar14.upVector).z * 0.12;
							UnityEngine_Transform.set_position(pUVar4,UVar33);
							pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar11,0.4);
							this.__2__current = pIVar11;
							func_0x026009b8(&this.__2__current,pIVar11);
							iVar13 = 6;
							goto code_r0x0291b350;
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if (((this.__8__1 != null) && (pWVar9 = this.__8__1.w, pWVar9 != null)) && (pWVar20 = pWVar9.right, pWVar20 != null)) {
				fVar29 = (this._before_5__4).x;
				fVar30 = (this._before_5__4).y;
				fVar31 = (this._before_5__4).z;
				fVar32 = (this._before_5__4).w;
				pUVar4 = UnityEngine_Component.get_transform(pWVar20);
				if (pUVar4 != null) {
					UVar36 = UnityEngine_Transform.get_rotation(pUVar4);
					UVar36 = UnityEngine_Quaternion.Inverse(UVar36);
					fVar27 = UVar36.w;
					fVar26 = UVar36.z;
					fVar24 = UVar36.y;
					fVar23 = UVar36.x;
					if (((this.__8__1 != null) && (pWVar5 = this.__8__1.gun, pWVar5 != null)) && (pUVar4 = UnityEngine_Component.get_transform(pWVar5), pUVar4 != null)) {
						UVar36 = UnityEngine_Transform.get_rotation(pUVar4);
						fVar28 = UVar36.w;
						fVar25 = UVar36.z;
						fVar22 = UVar36.y;
						fVar21 = UVar36.x;
						fVar29 = (float)NEON_fminnm(ABS(fVar32 * (((fVar27 * fVar28 - fVar23 * fVar21) - fVar24 * fVar22) - fVar26 * fVar25) + fVar31 * ((fVar23 * fVar22 + fVar27 * fVar25 + fVar26 * fVar28) - fVar24 * fVar21) + fVar29 * ((fVar24 * fVar25 + fVar27 * fVar21 + fVar23 * fVar28) - fVar26 * fVar22) + fVar30 * ((fVar26 * fVar21 + fVar27 * fVar22 + fVar24 * fVar28) - fVar23 * fVar25)),0x3f800000);
						fVar30 = 0.0;
						if (fVar29 <= 0.999999) {
							fVar29 = (float)func_0x05699b20();
							fVar30 = (fVar29 + fVar29) * 57.29578;
						}
						if (((this.__8__1 != null) && (pWVar5 = this.__8__1.gun, pWVar5 != null)) && (__this_00 = pWVar5.recoil, __this_00 != null)) {
							bVar1 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(__this_00);
							fStack_28 = fVar30;
							pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_28);
							pSVar8 = System_String.Format("Glock: two-handed, gun not turned toward the support hand ({0:F2} deg)",pIVar11);
							if (__this_01 != null) {
								Wardraft_Dev_CompactGunSelfTest.Check(__this_01,fVar30 < 1.0 && bVar1,pSVar8,in_x3);
								pWVar15 = this.__8__1;
								pSVar6 = func_0x02600c80(System_Action<float>_TypeInfo);
								pMVar12 = Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0_<GlockCup>b__2__;
								FUN_0443463c(pSVar6,pWVar15, Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0_<GlockCup>b__2__,0);
								if (pWVar15 != null) {
									pSVar7 = Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass53_0.<GlockCup>g__OneShot_0(pWVar15,pSVar6,pMVar12);
									this.__2__current = pSVar7;
									func_0x026009b8(&this.__2__current,pSVar7);
									iVar13 = 7;
									goto code_r0x0291b350;
								}
							}
						}
					}
				}
			}
			break;
		case 7:
			pWVar15 = this.__8__1;
			this.__1__state = -1;
			if (pWVar15 != null) {
				fVar30 = pWVar15.one;
				fVar29 = pWVar15.two;
				fStack_28 = fVar29;
				pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_28);
				if (this.__8__1 != null) {
					fStack_74 = this.__8__1.one;
					arg1 = func_0x02600b74(float_TypeInfo,&fStack_74);
					pMVar12 = 0x0;
					pSVar8 = System_String.Format("Glock: two-handed shot flips less ({0:F1}° vs {1:F1}° one-handed)",pIVar11,arg1);
					if (__this_01 != null) {
						Wardraft_Dev_CompactGunSelfTest.Check(__this_01,fVar29 < fVar30 * 0.75,pSVar8,pMVar12);
						if ((this.__8__1 != null) && (pWVar9 = this.__8__1.w, pWVar9 != null))
						{
							pWVar17 = this._fg_5__3;
							pWVar20 = pWVar9.left;
							if (pWVar17 != null) {
								Wardraft_Weapons_GunForegrip.EndInteract(pWVar17,pWVar20,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar13 = 8;
								goto code_r0x0291b350;
							}
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (((((this.__8__1 != null) && (pWVar9 = this.__8__1.w, pWVar9 != null)) && (pWVar10 = Wardraft_Dev_CompactGunSelfTest_World.get_Item(pWVar9,0x25,in_x2), pWVar10 != null)) && ((pWVar10._Grabbable_k__BackingField != 0x0 && (this.__8__1 != null)))) && (pWVar9 = this.__8__1.w, pWVar9 != null)) {
				pWVar20 = pWVar10._Grabbable_k__BackingField._Holder_k__BackingField;
				y = pWVar9.right;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar20,y);
				if (__this_01 != null) {
					pSVar8 = "Glock: letting go with the support hand keeps the gun";
					Wardraft_Dev_CompactGunSelfTest.Check(__this_01,bVar1,"Glock: letting go with the support hand keeps the gun",in_x3);
					if (((this.__8__1 != null) && (pWVar9 = this.__8__1.w, pWVar9 != null)) && ((pWVar10 = Wardraft_Dev_CompactGunSelfTest_World.get_Item(pWVar9,0x25,pSVar8), pWVar10 != 0x0 && ((this.__8__1 != 0x0 && (pWVar9 = this.__8__1.w, pWVar9 != null)))))) {
						__this_02 = pWVar10._Grabbable_k__BackingField;
						pWVar20 = pWVar9.right;
						if (__this_02 != null) {
							Wardraft_Interaction_Grabbable.EndInteract(__this_02,pWVar20,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
							pIVar11 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar11,0.3);
							this.__2__current = pIVar11;
							func_0x026009b8(&this.__2__current,pIVar11);
							iVar13 = 9;
							goto code_r0x0291b350;
						}
					}
				}
			}
			break;
		case 9:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<GlockCup>d__53_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<Grab>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 876
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Grabbable g; // 0x28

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
		Wardraft_Interaction_Grabbable_o *__this_01;
		int iVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_o value;

		iVar2 = this.__1__state;
		bVar1 = false;
		if (iVar2 == 2) {
			iVar2 = -1;
		}
		else {
			if (iVar2 == 1) {
				this.__1__state = -1;
				if (this.g == null) goto LAB_0291b4f8;
				Wardraft_Interaction_Grabbable.BeginInteract(this.g,this.hand);
				iVar2 = 2;
			}
			else {
				if (iVar2 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (this.hand == null) {
		LAB_0291b4f8:
					ThrowNullReferenceException();
				}
				__this_00 = UnityEngine_Component.get_transform(this.hand);
				if (this.g == null) goto LAB_0291b4f8;
				pUVar3 = this.g.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				__this_01 = this.g;
				if (__this_01 == null) goto LAB_0291b4f8;
				if (bVar1) {
					pUVar3 = __this_01.snapPoint;
				}
				else {
					pUVar3 = UnityEngine_Component.get_transform(__this_01);
				}
				if ((pUVar3 == null) || (value = UnityEngine_Transform.get_position(pUVar3), __this_00 == null)) goto LAB_0291b4f8;
				UnityEngine_Transform.set_position(__this_00,value);
				iVar2 = 1;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar1 = true;
		}
		this.__1__state = iVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Grab>d__44_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<GrabGun>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 877
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CompactGunSelfTest.World w; // 0x20
	public int id; // 0x28
	public CompactGunSelfTest <>4__this; // 0x30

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
		Wardraft_Dev_CompactGunSelfTest_World_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar2;
		System_Collections_IEnumerator_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		UnityEngine_Transform_o *__this_02;
		int iVar6;
		Wardraft_Interaction_Grabbable_o *g;
		Wardraft_Dev_CompactGunSelfTest_o *pWVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o value;

		iVar6 = this.__1__state;
		bVar1 = false;
		if (iVar6 == 2) {
			iVar6 = -1;
		}
		else {
			if (iVar6 == 1) {
				pWVar7 = this.__4__this;
				this.__1__state = -1;
				if (((this.w == null) || (pWVar5 = this.w.right, pWVar5 == null)) || (pUVar3 = UnityEngine_Component.get_transform(pWVar5), pUVar3 == null)) goto LAB_0291b7d0;
				UVar8 = UnityEngine_Transform.get_position(pUVar3);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				value.x = UVar8.x + (pUVar4.upVector).x * 1.2;
				value.y = UVar8.y + (pUVar4.upVector).y * 1.2;
				value.z = UVar8.z + (pUVar4.upVector).z * 1.2;
				UnityEngine_Transform.set_position(pUVar3,value);
				if ((this.w == null) || (pWVar5 = this.w.right, pWVar5 == null)) goto LAB_0291b7d0;
				pUVar3 = UnityEngine_Component.get_transform(pWVar5);
				if (((pUVar3 == null) || (UnityEngine_Transform.set_rotation(pUVar3,UnityEngine_Quaternion.identityQuaternion), pWVar7 == null)) || ((this.w == 0x0 || (pWVar5 = this.w.right, pWVar5 == null)))) goto LAB_0291b7d0;
				__this_02 = pWVar7.head;
				pUVar3 = UnityEngine_Component.get_transform(pWVar5);
				if (__this_02 == null) goto LAB_0291b7d0;
				UnityEngine_Transform.SetParent(__this_02,pUVar3,false);
				if (pWVar7.head == null) goto LAB_0291b7d0;
				UVar8.z = -0.35;
				UVar8.x = -0.15;
				UVar8.y = 0.28;
				UnityEngine_Transform.set_localPosition(pWVar7.head,UVar8);
				__this_01 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_01,0.1);
				this.__2__current = __this_01;
				iVar6 = 2;
			}
			else {
				if (iVar6 != 0) {
					return false;
				}
				__this_00 = this.w;
				this.__1__state = -1;
				if (__this_00 == null) {
		LAB_0291b7d0:
					ThrowNullReferenceException();
				}
				pWVar5 = __this_00.right;
				pWVar2 = Wardraft_Dev_CompactGunSelfTest_World.get_Item(__this_00,this.id,in_x2);
				if (pWVar2 == null) goto LAB_0291b7d0;
				g = pWVar2._Grabbable_k__BackingField;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_CompactGunSelfTest.Grab(pWVar5,g,in_x2);
				this.__2__current = __this_01;
				iVar6 = 1;
			}
			func_0x026009b8(&this.__2__current,__this_01);
			bVar1 = true;
		}
		this.__1__state = iVar6;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<GrabGun>d__45_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<Handling>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 878
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CompactGunSelfTest.World w; // 0x20
	public int id; // 0x28
	public CompactGunSelfTest <>4__this; // 0x30
	public int mag1; // 0x38
	public float rack; // 0x3C
	public int cap; // 0x40
	private CompactGunSelfTest.<>c__DisplayClass52_0 <>8__1; // 0x48
	public float rpm; // 0x50
	public bool twoHanded; // 0x54
	public int mag2; // 0x58
	private Gun <gun>5__2; // 0x60
	private string <key>5__3; // 0x68
	private Magazine <mag>5__4; // 0x70
	private int <s0>5__5; // 0x78
	private float <t0>5__6; // 0x7C
	private float <base1>5__7; // 0x80
	private float <climb>5__8; // 0x84
	private float <climbAt5>5__9; // 0x88
	private float <dt>5__10; // 0x8C
	private float <until>5__11; // 0x90
	private Magazine <fresh>5__12; // 0x98
	private GunForegrip <fg>5__13; // 0xA0
	private Quaternion <before>5__14; // 0xA8
	private float <base2>5__15; // 0xB8
	private float <climb2>5__16; // 0xBC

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
		byte bVar3;
		int iVar4;
		Wardraft_Dev_CompactGunSelfTest___c__DisplayClass52_0_o *pWVar5;
		Wardraft_Weapons_GunData_o *__this_00;
		System_Action_ShotInfo__o *__this_01;
		System_Action_o *__this_02;
		System_Object_array *args;
		long lVar6;
		Wardraft_Weapons_GunRecoil_o *pWVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		Wardraft_Weapons_FireSelector_o *pWVar10;
		System_Collections_IEnumerator_o *pSVar11;
		Wardraft_Weapons_GunSlide_o *__this_03;
		Il2CppObject *pIVar12;
		Il2CppObject *pIVar13;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar14;
		undefined8 uVar15;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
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
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar16;
		Wardraft_Dev_CompactGunSelfTest_World_o *pWVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		Wardraft_Weapons_Magazine_o *pWVar19;
		Wardraft_Dev_CompactGunSelfTest_o *__this_04;
		Wardraft_Weapons_MagazineWell_o *pWVar20;
		Wardraft_Weapons_Gun_o *pWVar21;
		Wardraft_Interaction_Grabbable_o *__this_05;
		Wardraft_Dev_CompactGunSelfTest___c__DisplayClass52_0_o **ppWVar22;
		Wardraft_Weapons_GunForegrip_o **ppWVar23;
		Wardraft_Interaction_HandGrabber_o *pWVar24;
		System_Text_StringBuilder_o *pSVar25;
		Wardraft_Weapons_Gun_o **ppWVar26;
		Wardraft_Weapons_Magazine_o *y;
		Wardraft_Interaction_HandGrabber_o *y_00;
		Wardraft_Weapons_GunForegrip_o *pWVar27;
		System_String_o *pSVar28;
		System_String_o **ppSVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Quaternion_o UVar45;
		float fStack_94;
		int iStack_90;
		float fStack_8c;
		float fStack_88;
		float fStack_84;

		fStack_84 = 0.0;
		if (0x1c < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar5 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass52_0_TypeInfo);
			System_Object.ctor(pWVar5);
			ppWVar22 = &this.__8__1;
			*ppWVar22 = pWVar5;
			func_0x026009b8(ppWVar22,pWVar5);
			if (this.w != null) {
				pWVar21 = Wardraft_Dev_CompactGunSelfTest_World.Gun(this.w,this.id,in_x2);
				ppWVar26 = &this._gun_5__2;
				*ppWVar26 = pWVar21;
				func_0x026009b8(ppWVar26,pWVar21);
				if (((*ppWVar26 != null) && (__this_00 = (*ppWVar26).data, __this_00 != null)) && (pSVar28 = UnityEngine_Object.get_name(__this_00), pSVar28 != null)) {
					pSVar28 = System_String.Replace(pSVar28,"Data","");
					ppSVar29 = &this._key_5__3;
					*ppSVar29 = pSVar28;
					func_0x026009b8(ppSVar29,pSVar28);
					if (__this_04 != null) {
						pSVar25 = __this_04.report;
						pSVar28 = System_String.Concat("2. ",*ppSVar29," handling");
						if (pSVar25 != null) {
							System_Text_StringBuilder.AppendLine(pSVar25,pSVar28);
							pWVar5 = *ppWVar22;
							if (pWVar5 != null) {
								pWVar5.shots = 0;
								pWVar5.clicks = 0;
								pWVar21 = *ppWVar26;
								__this_01 =  func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
								System_Action<ShotInfo>.ctor(__this_01,pWVar5, (longlong) Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass52_0_<Handling>b__0__,null);
								if (pWVar21 != null) {
									Wardraft_Weapons_Gun.add_Fired(pWVar21,__this_01);
									pWVar21 = *ppWVar26;
									pWVar5 = *ppWVar22;
									__this_02 = func_0x02600c80(System_Action_TypeInfo);
									pMVar16 = 0x0;
									System_Action.ctor(__this_02,pWVar5, (longlong) Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass52_0_<Handling>b__1__);
									if (pWVar21 != null) {
										Wardraft_Weapons_Gun.add_DryFired(pWVar21,__this_02);
										pSVar11 = Wardraft_Dev_CompactGunSelfTest.GrabGun(__this_04,this.w,this.id,pMVar16);
										this.__2__current = pSVar11;
										func_0x026009b8(&this.__2__current,pSVar11);
										this.__1__state = 1;
										return true;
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
			if ((this._gun_5__2 != null) && (pWVar10 = this._gun_5__2.selector, pWVar10 != null)) {
				bVar3 = Wardraft_Weapons_FireSelector.get_Mode(pWVar10);
				if (bVar3 == 2) {
					if (this._gun_5__2 == null) break;
					iVar4 = Wardraft_Weapons_Gun.get_CurrentFireMode(this._gun_5__2);
					bVar2 = iVar4 == 1;
				}
				else {
					bVar2 = false;
				}
				pSVar28 = System_String.Concat(this._key_5__3,": selector starts on Auto");
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
					if (this.w != null) {
						pWVar19 = Wardraft_Dev_CompactGunSelfTest_World.Mag(this.w,this.mag1,pSVar28);
						this._mag_5__4 = pWVar19;
						func_0x026009b8(&this._mag_5__4,pWVar19);
						if (this.w != null) {
							pWVar24 = this.w.left;
							pWVar21 = this._gun_5__2;
							pWVar19 = this._mag_5__4;
							if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar11 = Wardraft_Dev_CompactGunSelfTest.Insert(pWVar24,pWVar21,pWVar19,0.35,in_x3);
							this.__2__current = pSVar11;
							func_0x026009b8(&this.__2__current,pSVar11);
							iVar4 = 2;
							goto code_r0x0291db94;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar20 = this._gun_5__2.magazineWell, pWVar20 != null)) {
				pWVar19 = pWVar20._Current_k__BackingField;
				y = this._mag_5__4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar19,y);
				pSVar28 = System_String.Concat(this._key_5__3,": mag inserted");
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
					if (((this.w != null) && (this._mag_5__4 != null)) && (pWVar24 = this.w.left, pWVar24 != null)) {
						pMVar16 = 0x0;
						Wardraft_Interaction_HandGrabber.ClearHeld(pWVar24, this._mag_5__4._Grabbable_k__BackingField);
						if (this.w != null) {
							pWVar24 = this.w.left;
							pWVar21 = this._gun_5__2;
							fVar32 = this.rack;
							if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar11 = Wardraft_Dev_CompactGunSelfTest.Stroke(pWVar24,pWVar21,fVar32,pMVar16);
							this.__2__current = pSVar11;
							func_0x026009b8(&this.__2__current,pSVar11);
							iVar4 = 3;
							goto code_r0x0291db94;
						}
					}
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if (this._gun_5__2 != null) {
				pWVar19 = this._mag_5__4;
				if (this._gun_5__2._HasRoundChambered_k__BackingField == false) {
					if (pWVar19 == null) break;
					bVar2 = false;
				}
				else {
					if (pWVar19 == null) break;
					bVar2 = pWVar19._Rounds_k__BackingField == this.cap + -1;
				}
				pSVar28 = this._key_5__3;
				fStack_88 = (float)pWVar19._Rounds_k__BackingField;
				pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_88);
				pMVar16 = 0x0;
				pSVar28 = System_String.Format("{0}: racked: chambered, {1} in the mag",pSVar28,pIVar13);
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,pMVar16);
					pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar13,1.0);
					this.__2__current = pIVar13;
					func_0x026009b8(&this.__2__current,pIVar13);
					iVar4 = 4;
					goto code_r0x0291db94;
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if (this.__8__1 == null) break;
			this._s0_5__5 = this.__8__1.shots;
			fVar32 = UnityEngine_Time.get_time();
			this._t0_5__6 = fVar32;
			if (this.w == null) break;
			pWVar21 = this._gun_5__2;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar32 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar21,pWVar24,in_x2);
			this._base1_5__7 = fVar32;
			this._climb_5__8 = 0.0;
			this._climbAt5_5__9 = 0.0;
			if (this.w == null) break;
			Wardraft_Dev_CompactGunSelfTest.Trigger(this.w.right,1.0,method_00);
			goto code_r0x0291be5c;
		case 5:
			this.__1__state = -1;
			if (this.w == null) break;
			fVar32 = this._climb_5__8;
			pWVar21 = this._gun_5__2;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar21,pWVar24,in_x2);
			fVar31 = fVar31 - this._base1_5__7;
			if (fVar32 <= fVar31) {
				fVar32 = fVar31;
			}
			this._climb_5__8 = fVar32;
			if (this.__8__1 == null) break;
			if (this.__8__1.shots - this._s0_5__5 < 6) {
				this._climbAt5_5__9 = fVar32;
			}
		code_r0x0291be5c:
			fVar32 = UnityEngine_Time.get_time();
			if (0.6 <= fVar32 - this._t0_5__6) {
				if (this.w == null) break;
				pWVar24 = this.w.right;
				pMVar16 = extraout_x1_00;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar16 = extraout_x1_15;
				}
				Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar24,0.0,pMVar16);
				fVar32 = UnityEngine_Time.get_time();
				this.__2__current = 0x0;
				this._dt_5__10 = fVar32 - this._t0_5__6;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 6;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 5;
			}
		code_r0x0291db94:
			this.__1__state = iVar4;
			return true;
		case 6:
			this.__1__state = -1;
			if (this.__8__1 == null) break;
			iVar4 = this.__8__1.shots;
			uVar1 = this._s0_5__5;
			fVar31 = this._dt_5__10;
			fVar32 = this.rpm;
			args = func_0x02600adc(object___TypeInfo,5);
			if (args == null) break;
			pSVar28 = this._key_5__3;
			if ((pSVar28 != null) && (lVar6 = func_0x02600b70(pSVar28,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		code_r0x0291dbe8:
				uVar15 = func_0x02600cac();
				FUN_02600b5c(uVar15,0);
			}
			if ((int)args.Length == 0) {
		code_r0x0291dbe4:
				ThrowIndexOutOfRangeException();
			}
			args[0] = pSVar28;
			func_0x026009b8(args.m_Items,pSVar28);
			fStack_88 = this.rpm;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_88);
			if ((pIVar13 != null) && (lVar6 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x0291dbe8;
			if ((uint)args.Length < 2) goto code_r0x0291dbe4;
			args[1] = pIVar13;
			fVar31 = ((float)(int)(iVar4 + ~uVar1) / fVar31) * 60.0;
			func_0x026009b8(args.m_Items + 1,pIVar13);
			fStack_8c = fVar31;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_8c);
			if ((pIVar13 != null) && (lVar6 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x0291dbe8;
			if ((uint)args.Length < 3) goto code_r0x0291dbe4;
			args[2] = pIVar13;
			func_0x026009b8(args.m_Items + 2,pIVar13);
			if (this.__8__1 == null) break;
			iStack_90 = this.__8__1.shots - this._s0_5__5;
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_90);
			if ((pIVar13 != null) && (lVar6 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x0291dbe8;
			if ((uint)args.Length < 4) goto code_r0x0291dbe4;
			args[3] = pIVar13;
			func_0x026009b8(args.m_Items + 3,pIVar13);
			fStack_94 = this._dt_5__10;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_94);
			if ((pIVar13 != null) && (lVar6 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x0291dbe8;
			if ((uint)args.Length < 5) goto code_r0x0291dbe4;
			args[4] = pIVar13;
			func_0x026009b8(args.m_Items + 4,pIVar13);
			pSVar28 = System_String.Format("{0}: full auto ~{1:F0} rpm (measured {2:F0}, {3} shots in {4:F2} s)",args);
			if (__this_04 == null) break;
			Wardraft_Dev_CompactGunSelfTest.Check(__this_04,ABS(fVar31 - fVar32) < fVar32 * 0.15,pSVar28,in_x3);
			fVar32 = this._climbAt5_5__9;
			fStack_88 = fVar32;
			if (this.twoHanded == false) {
				if (fVar32 <= 20.0) {
					bVar2 = false;
				}
				else {
					bVar2 = 30.0 < this._climb_5__8;
				}
				pSVar28 = this._key_5__3;
				pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_88);
				fStack_8c = this._climb_5__8;
				pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_8c);
				pSVar28 = System_String.Format("{0}: one-handed full auto is hard to control ({1:F0}° after 5 rounds, {2:F0}° max)",pSVar28,pIVar12,pIVar13);
			}
			else {
				pSVar28 = this._key_5__3;
				pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_88);
				fStack_8c = this._climb_5__8;
				pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_8c);
				pSVar28 = System_String.Format("{0}: one-handed full auto climbs moderately ({1:F0}° after 5 rounds, {2:F0}° max)",pSVar28,pIVar12,pIVar13);
				bVar2 = 6.0 < fVar32 && fVar32 < 30.0;
			}
			Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,pIVar13);
			fStack_88 = this._climbAt5_5__9;
			pSVar25 = __this_04.report;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_88);
			fStack_8c = this._climb_5__8;
			pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_8c);
			in_x3 = 0x0;
			pSVar28 = System_String.Format("     measured climb: {0:F1}° after 5 rounds, {1:F1}° max (one hand)",pIVar13,pIVar12);
			if (pSVar25 == null) break;
			System_Text_StringBuilder.AppendLine(pSVar25,pSVar28);
			if (this.twoHanded == false) {
				if (this._gun_5__2 != null) {
					ppWVar23 = &this._fg_5__13;
					*ppWVar23 = this._gun_5__2.foregrip;
					func_0x026009b8(ppWVar23);
					pWVar27 = *ppWVar23;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pWVar27,null);
					if (bVar2) {
						if (*ppWVar23 == null) break;
						bVar2 = (*ppWVar23).steersAim == false;
					}
					else {
						bVar2 = false;
					}
					pSVar28 = System_String.Concat(this._key_5__3,": has a two-handed cup grip");
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
					pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar13,1.2);
					this.__2__current = pIVar13;
					func_0x026009b8(&this.__2__current,pIVar13);
					iVar4 = 7;
					goto code_r0x0291db94;
				}
				break;
			}
		code_r0x0291da18:
			if (this._gun_5__2 == null) break;
			ppWVar23 = &this._fg_5__13;
			*ppWVar23 = this._gun_5__2.foregrip;
			func_0x026009b8(ppWVar23);
			pWVar27 = *ppWVar23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar27,null);
			pSVar28 = System_String.Concat(this._key_5__3,": has a support-hand vertical grip");
			Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,1.2);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar4 = 0xc;
			goto code_r0x0291db94;
		case 7:
			this.__1__state = -1;
			if ((this.w != null) && (pWVar24 = this.w.left, pWVar24 != null)) {
				pUVar8 = UnityEngine_Component.get_transform(pWVar24);
				if ((this._fg_5__13 != null) && (pUVar9 = UnityEngine_Component.get_transform(this._fg_5__13), pUVar9 != null)) {
					UVar43 = UnityEngine_Transform.get_position(pUVar9);
					if ((this._gun_5__2 != null) && (pUVar9 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar9 != null)) {
						UVar44 = UnityEngine_Transform.get_right(pUVar9);
						if ((this._gun_5__2 != null) && (pUVar9 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar9 != null)) {
							UVar42 = UnityEngine_Transform.get_up(pUVar9);
							if ((this._gun_5__2 != null) && (pUVar9 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar9 != null)) {
								UVar45 = UnityEngine_Transform.get_rotation(pUVar9);
								fVar37 = UVar45.w;
								fVar34 = UVar45.z;
								fVar40 = UVar45.y;
								fVar32 = UVar45.x;
								UVar45 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
								fVar38 = UVar45.w;
								fVar35 = UVar45.z;
								fVar41 = UVar45.y;
								fVar31 = UVar45.x;
								if (pUVar8 != null) {
									UVar45.z = (fVar32 * fVar41 + fVar37 * fVar35 + fVar34 * fVar38) - fVar40 * fVar31;
									UVar45.y = (fVar34 * fVar31 + fVar37 * fVar41 + fVar40 * fVar38) - fVar32 * fVar35;
									UVar45.w = ((fVar37 * fVar38 - fVar32 * fVar31) - fVar40 * fVar41) - fVar34 * fVar35;
									position.x = (UVar43.x - UVar44.x * 0.03) - UVar42.x * 0.03;
									position.y = (UVar43.y - UVar44.y * 0.03) - UVar42.y * 0.03;
									position.z = (UVar43.z - UVar44.z * 0.03) - UVar42.z * 0.03;
									UVar45.x = (fVar40 * fVar35 + fVar37 * fVar31 + fVar32 * fVar38) - fVar34 * fVar41;
									UnityEngine_Transform.SetPositionAndRotation(pUVar8,position,UVar45);
									if ((this.w != null) && (this._fg_5__13 != null)) {
										bVar2 = Wardraft_Weapons_GunForegrip.TryGetGrabDistance(this._fg_5__13,this.w.left,&fStack_84);
										fVar32 = fStack_84;
										pSVar28 = this._key_5__3;
										fStack_88 = fStack_84 * 100.0;
										pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_88);
										pMVar16 = 0x0;
										pSVar28 = System_String.Format("{0}: the free hand next to the grip can grab the cup grip ({1:F1} cm)",pSVar28,pIVar13);
										if (__this_04 != null) {
											Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2 && fVar32 < 0.1,pSVar28,pMVar16);
											if (((this.w != null) && (pWVar24 = this.w.right, pWVar24 != null)) && (pUVar8 = UnityEngine_Component.get_transform(pWVar24), pUVar8 != null)) {
												UVar45 = UnityEngine_Transform.get_rotation(pUVar8);
												UVar45 = UnityEngine_Quaternion.Inverse(UVar45);
												fVar41 = UVar45.w;
												fVar40 = UVar45.z;
												fVar31 = UVar45.y;
												fVar32 = UVar45.x;
												if ((this._gun_5__2 != null) && (pUVar8 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar8 != null)) {
													UVar45 = UnityEngine_Transform.get_rotation(pUVar8);
													fVar38 = UVar45.w;
													fVar37 = UVar45.z;
													fVar35 = UVar45.y;
													fVar34 = UVar45.x;
													pWVar17 = this.w;
													(this._before_5__14).x = (fVar31 * fVar37 + fVar41 * fVar34 + fVar32 * fVar38) - fVar40 * fVar35;
													(this._before_5__14).y = (fVar40 * fVar34 + fVar41 * fVar35 + fVar31 * fVar38) - fVar32 * fVar37;
													(this._before_5__14).z = (fVar32 * fVar35 + fVar41 * fVar37 + fVar40 * fVar38) - fVar31 * fVar34;
													(this._before_5__14).w = ((fVar41 * fVar38 - fVar32 * fVar34) - fVar31 * fVar35) - fVar40 * fVar37;
													if ((pWVar17 != null) && (this._fg_5__13 != null)) {
														Wardraft_Weapons_GunForegrip.BeginInteract(this._fg_5__13,pWVar17.left);
														pIVar13 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
														UnityEngine_WaitForSeconds.ctor(pIVar13,0.4);
														this.__2__current = pIVar13;
														func_0x026009b8(&this.__2__current,pIVar13);
														iVar4 = 8;
														goto code_r0x0291db94;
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
		case 8:
			this.__1__state = -1;
			if (((this.w != null) && (pWVar24 = this.w.left, pWVar24 != null)) && (pUVar8 = UnityEngine_Component.get_transform(pWVar24), pUVar8 != null)) {
				UVar43 = UnityEngine_Transform.get_position(pUVar8);
				if (((this.w != null) && (pWVar24 = this.w.right, pWVar24 != null)) && (pUVar9 = UnityEngine_Component.get_transform(pWVar24), pUVar9 != null)) {
					UVar44 = UnityEngine_Transform.get_right(pUVar9);
					pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
					value.x = UVar43.x + ((pUVar18.upVector).x * 0.1 - UVar44.x * 0.15);
					value.y = UVar43.y + ((pUVar18.upVector).y * 0.1 - UVar44.y * 0.15);
					value.z = UVar43.z + ((pUVar18.upVector).z * 0.1 - UVar44.z * 0.15);
					UnityEngine_Transform.set_position(pUVar8,value);
					pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar13,0.4);
					this.__2__current = pIVar13;
					func_0x026009b8(&this.__2__current,pIVar13);
					iVar4 = 9;
					goto code_r0x0291db94;
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			if ((this.w == null) || (pWVar24 = this.w.right, pWVar24 == null)) break;
			fVar32 = (this._before_5__14).x;
			fVar31 = (this._before_5__14).y;
			fVar40 = (this._before_5__14).z;
			fVar41 = (this._before_5__14).w;
			pUVar8 = UnityEngine_Component.get_transform(pWVar24);
			if (pUVar8 == null) break;
			UVar45 = UnityEngine_Transform.get_rotation(pUVar8);
			UVar45 = UnityEngine_Quaternion.Inverse(UVar45);
			fVar38 = UVar45.w;
			fVar37 = UVar45.z;
			fVar35 = UVar45.y;
			fVar34 = UVar45.x;
			if ((this._gun_5__2 == null) || (pUVar8 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar8 == null)) break;
			UVar45 = UnityEngine_Transform.get_rotation(pUVar8);
			fVar39 = UVar45.w;
			fVar36 = UVar45.z;
			fVar33 = UVar45.y;
			fVar30 = UVar45.x;
			fVar32 = (float)NEON_fminnm(ABS(fVar41 * (((fVar38 * fVar39 - fVar34 * fVar30) - fVar35 * fVar33) - fVar37 * fVar36) + fVar40 * ((fVar34 * fVar33 + fVar38 * fVar36 + fVar37 * fVar39) - fVar35 * fVar30) + fVar32 * ((fVar35 * fVar36 + fVar38 * fVar30 + fVar34 * fVar39) - fVar37 * fVar33) + fVar31 * ((fVar37 * fVar30 + fVar38 * fVar33 + fVar35 * fVar39) - fVar34 * fVar36)),0x3f800000);
			fVar31 = 0.0;
			if (fVar32 <= 0.999999) {
				fVar32 = (float)func_0x05699b20();
				fVar31 = (fVar32 + fVar32) * 57.29578;
			}
			if ((this._gun_5__2 == null) || (pWVar7 = this._gun_5__2.recoil, pWVar7 == null)) break;
			bVar2 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(pWVar7);
			pSVar28 = this._key_5__3;
			fStack_88 = fVar31;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_88);
			pMVar16 = 0x0;
			pSVar28 = System_String.Format("{0}: two-handed (recoil steadied) and the gun does NOT turn toward the support hand ({1:F2} deg)",pSVar28,pIVar13);
			if (__this_04 == null) break;
			Wardraft_Dev_CompactGunSelfTest.Check(__this_04,fVar31 < 1.0 && bVar2,pSVar28,pMVar16);
			if (this.w == null) break;
			pWVar21 = this._gun_5__2;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar32 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar21,pWVar24,pSVar28);
			this._base2_5__15 = fVar32;
			this._climb2_5__16 = 0.0;
			if (this.__8__1 == null) break;
			this._s0_5__5 = this.__8__1.shots;
			fVar32 = UnityEngine_Time.get_time();
			this._t0_5__6 = fVar32;
			if (this.w == null) break;
			Wardraft_Dev_CompactGunSelfTest.Trigger(this.w.right,1.0,method_01);
			pMVar16 = extraout_x1_01;
			goto code_r0x0291c820;
		case 10:
			this.__1__state = -1;
			if (this.w == null) break;
			fVar32 = this._climb2_5__16;
			pWVar21 = this._gun_5__2;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar21,pWVar24,in_x2);
			fVar31 = fVar31 - this._base2_5__15;
			if (fVar32 <= fVar31) {
				fVar32 = fVar31;
			}
			this._climb2_5__16 = fVar32;
			pMVar16 = extraout_x1_02;
		code_r0x0291c820:
			if (this.__8__1 == null) break;
			if ((4 < this.__8__1.shots - this._s0_5__5) || (fVar32 = UnityEngine_Time.get_time(), pMVar16 = extraout_x1_03, 1.0 <= fVar32 - this._t0_5__6)) {
				if (this.w != null) {
					pWVar24 = this.w.right;
					if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar16 = extraout_x1_04;
					}
					Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar24,0.0,pMVar16);
					fVar32 = this._climb2_5__16;
					fVar31 = this._climbAt5_5__9;
					pSVar28 = this._key_5__3;
					fStack_88 = fVar32;
					pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_88);
					fStack_8c = this._climbAt5_5__9;
					pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_8c);
					pSVar28 = System_String.Format("{0}: two-handed burst steadier ({1:F1}° vs {2:F0}° one-handed after 5 rounds)",pSVar28,pIVar13,pIVar12);
					if (__this_04 != null) {
						Wardraft_Dev_CompactGunSelfTest.Check(__this_04,fVar32 < fVar31 * 0.75,pSVar28,pIVar12);
						if (this.w != null) {
							pWVar27 = this._fg_5__13;
							pWVar24 = this.w.left;
							if (pWVar27 != null) {
								Wardraft_Weapons_GunForegrip.EndInteract(pWVar27,pWVar24,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar4 = 0xb;
								goto code_r0x0291db94;
							}
						}
					}
				}
				break;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 10;
			goto code_r0x0291db94;
		case 0xb:
			this.__1__state = -1;
			if ((((this.w == null) || (pWVar14 = Wardraft_Dev_CompactGunSelfTest_World.get_Item(this.w,this.id,in_x2), pWVar14 == null)) || (pWVar14._Grabbable_k__BackingField == null)) || (this.w == null)) break;
			pWVar24 = pWVar14._Grabbable_k__BackingField._Holder_k__BackingField;
			y_00 = this.w.right;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar24,y_00);
			if (bVar2) {
				if ((this._gun_5__2 == null) || (pWVar7 = this._gun_5__2.recoil, pWVar7 == null)) break;
				bVar2 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(pWVar7);
				bVar2 = !bVar2;
			}
			else {
				bVar2 = false;
			}
			pSVar28 = System_String.Concat(this._key_5__3,": letting go with the support hand keeps the gun in the shooting hand");
			if (__this_04 == null) break;
			Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
			this._fg_5__13 = 0x0;
			func_0x026009b8(&this._fg_5__13,0);
			bVar2 = this.twoHanded;
			(this._before_5__14).x = 0.0;
			(this._before_5__14).y = 0.0;
			(this._before_5__14).z = 0.0;
			(this._before_5__14).w = 0.0;
			if (bVar2 != false) goto code_r0x0291da18;
			goto code_r0x0291d74c;
		case 0xc:
			this.__1__state = -1;
			if ((this.w != null) && (pWVar24 = this.w.left, pWVar24 != null)) {
				pUVar8 = UnityEngine_Component.get_transform(pWVar24);
				if ((this._fg_5__13 != null) && (pUVar9 = UnityEngine_Component.get_transform(this._fg_5__13), pUVar9 != null)) {
					UVar43 = UnityEngine_Transform.get_position(pUVar9);
					if ((this._fg_5__13 != null) && (pUVar9 = UnityEngine_Component.get_transform(this._fg_5__13), pUVar9 != null)) {
						UVar44 = UnityEngine_Transform.get_forward(pUVar9);
						if (pUVar8 != null) {
							UVar42.z = UVar43.z + UVar44.z * 0.03;
							UVar42.y = UVar43.y + UVar44.y * 0.03;
							UVar42.x = UVar43.x + UVar44.x * 0.03;
							UnityEngine_Transform.set_position(pUVar8,UVar42);
							if ((this.w != null) && (this._fg_5__13 != null)) {
								Wardraft_Weapons_GunForegrip.BeginInteract(this._fg_5__13,this.w.left);
								pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar13,1.0);
								this.__2__current = pIVar13;
								func_0x026009b8(&this.__2__current,pIVar13);
								iVar4 = 0xd;
								goto code_r0x0291db94;
							}
						}
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (this.w == null) break;
			pWVar21 = this._gun_5__2;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar32 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar21,pWVar24,in_x2);
			this._climb2_5__16 = fVar32;
			this._base2_5__15 = 0.0;
			if (this.__8__1 == null) break;
			this._s0_5__5 = this.__8__1.shots;
			fVar32 = UnityEngine_Time.get_time();
			this._t0_5__6 = fVar32;
			if (this.w == null) break;
			Wardraft_Dev_CompactGunSelfTest.Trigger(this.w.right,1.0,method_02);
			pMVar16 = extraout_x1_05;
			goto code_r0x0291cbdc;
		case 0xe:
			this.__1__state = -1;
			if (this.w == null) break;
			fVar32 = this._base2_5__15;
			pWVar21 = this._gun_5__2;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = Wardraft_Dev_CompactGunSelfTest.MuzzleClimb(pWVar21,pWVar24,in_x2);
			fVar31 = fVar31 - this._climb2_5__16;
			if (fVar32 <= fVar31) {
				fVar32 = fVar31;
			}
			this._base2_5__15 = fVar32;
			pMVar16 = extraout_x1_06;
		code_r0x0291cbdc:
			if (this.__8__1 == null) break;
			if ((4 < this.__8__1.shots - this._s0_5__5) || (fVar32 = UnityEngine_Time.get_time(), pMVar16 = extraout_x1_07, 1.0 <= fVar32 - this._t0_5__6)) {
				if (this.w != null) {
					pWVar24 = this.w.right;
					if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar16 = extraout_x1_08;
					}
					Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar24,0.0,pMVar16);
					ppWVar23 = &this._fg_5__13;
					pWVar27 = *ppWVar23;
					if (this.w != null) {
						pWVar24 = this.w.left;
						if (pWVar27 != null) {
							Wardraft_Weapons_GunForegrip.EndInteract(pWVar27,pWVar24,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
							fStack_88 = this._base2_5__15;
							if (10.0 <= fStack_88) {
								bVar2 = false;
							}
							else {
								bVar2 = fStack_88 + fStack_88 < this._climbAt5_5__9;
							}
							pSVar28 = this._key_5__3;
							pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_88);
							fStack_8c = this._climbAt5_5__9;
							pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_8c);
							pSVar28 = System_String.Format("{0}: two-handed burst much steadier ({1:F1}° vs {2:F0}° one-handed after 5 rounds)",pSVar28,pIVar13,pIVar12);
							if (__this_04 != null) {
								Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,pIVar12);
								*ppWVar23 = 0x0;
								func_0x026009b8(ppWVar23,0);
		code_r0x0291d74c:
								pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar13,1.0);
								this.__2__current = pIVar13;
								func_0x026009b8(&this.__2__current,pIVar13);
								iVar4 = 0xf;
								goto code_r0x0291db94;
							}
						}
					}
				}
				break;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 0xe;
			goto code_r0x0291db94;
		case 0xf:
			this.__1__state = -1;
			if (this._gun_5__2 != null) {
				this._gun_5__2._FireSwitch_k__BackingField = false;
				if (this.w != null) {
					pWVar24 = this.w.right;
					if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar11 = Wardraft_Dev_CompactGunSelfTest.Flick(pWVar24,1,in_x2);
					this.__2__current = pSVar11;
					func_0x026009b8(&this.__2__current,pSVar11);
					iVar4 = 0x10;
		code_r0x0291d648:
					this.__1__state = iVar4;
					return true;
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar10 = this._gun_5__2.selector, pWVar10 != null)) {
				bVar3 = Wardraft_Weapons_FireSelector.get_Mode(pWVar10);
				if (bVar3 == 2) {
					if (this._gun_5__2 == null) break;
					iVar4 = Wardraft_Weapons_Gun.get_CurrentFireMode(this._gun_5__2);
					bVar2 = iVar4 == 1;
				}
				else {
					bVar2 = false;
				}
				pSVar28 = System_String.Concat(this._key_5__3,": no FIRE SWITCH: thumbstick up does nothing (still Auto)");
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
					if (this.w != null) {
						pWVar24 = this.w.right;
						if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Dev_CompactGunSelfTest.Flick(pWVar24,-1,pSVar28);
						this.__2__current = pSVar11;
						func_0x026009b8(&this.__2__current,pSVar11);
						iVar4 = 0x11;
						goto code_r0x0291db94;
					}
				}
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar10 = this._gun_5__2.selector, pWVar10 != null)) {
				bVar3 = Wardraft_Weapons_FireSelector.get_Mode(pWVar10);
				if (bVar3 == 2) {
					if (this._gun_5__2 == null) break;
					bVar2 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__2);
					bVar2 = !bVar2;
				}
				else {
					bVar2 = false;
				}
				pSVar28 = System_String.Concat(this._key_5__3,": no FIRE SWITCH: thumbstick down does nothing (still Auto, no safety)");
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
					if (this._gun_5__2 != null) {
						this._gun_5__2._FireSwitch_k__BackingField = true;
						if (this.w != null) {
							pWVar24 = this.w.right;
							if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar11 = Wardraft_Dev_CompactGunSelfTest.Flick(pWVar24,1,pSVar28);
							this.__2__current = pSVar11;
							func_0x026009b8(&this.__2__current,pSVar11);
							iVar4 = 0x12;
							goto code_r0x0291d648;
						}
					}
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar10 = this._gun_5__2.selector, pWVar10 != null)) {
				bVar3 = Wardraft_Weapons_FireSelector.get_Mode(pWVar10);
				if (bVar3 == 1) {
					if (this._gun_5__2 == null) break;
					iVar4 = Wardraft_Weapons_Gun.get_CurrentFireMode(this._gun_5__2);
					bVar2 = iVar4 == 0;
				}
				else {
					bVar2 = false;
				}
				pSVar28 = System_String.Concat(this._key_5__3,": FIRE SWITCH: thumbstick up: Semi");
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
					if (this.w != null) {
						pWVar24 = this.w.right;
						if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Dev_CompactGunSelfTest.Flick(pWVar24,1,pSVar28);
						this.__2__current = pSVar11;
						func_0x026009b8(&this.__2__current,pSVar11);
						iVar4 = 0x13;
						goto code_r0x0291d648;
					}
				}
			}
			break;
		case 0x13:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar10 = this._gun_5__2.selector, pWVar10 != null)) {
				bVar3 = Wardraft_Weapons_FireSelector.get_Mode(pWVar10);
				if (bVar3 == 1) {
					if (this._gun_5__2 == null) break;
					bVar2 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__2);
					bVar2 = !bVar2;
				}
				else {
					bVar2 = false;
				}
				pSVar28 = System_String.Concat(this._key_5__3,": FIRE SWITCH: a second flick up stays on Semi (no Safe position reachable)");
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,in_x3);
					if (this.__8__1 != null) {
						this._s0_5__5 = this.__8__1.shots;
						if (this.w != null) {
							pWVar24 = this.w.right;
							pMVar16 = extraout_x1_16;
							if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar16 = extraout_x1_17;
							}
							Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar24,1.0,pMVar16);
							pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar13,0.4);
							this.__2__current = pIVar13;
							func_0x026009b8(&this.__2__current,pIVar13);
							iVar4 = 0x14;
							goto code_r0x0291db94;
						}
					}
				}
			}
			break;
		case 0x14:
			this.__1__state = -1;
			if (this.w == null) break;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_09;
			}
			Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar24,0.0,method);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 0x15;
			goto code_r0x0291db94;
		case 0x15:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				pSVar28 = this._key_5__3;
				fVar32 = (float)(this.__8__1.shots - this._s0_5__5);
				fStack_88 = fVar32;
				pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_88);
				pMVar16 = 0x0;
				pSVar28 = System_String.Format("{0}: Semi: holding the trigger fires once ({1})",pSVar28,pIVar13);
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,fVar32 == 1.4013e-45,pSVar28,pMVar16);
					if (this.w != null) {
						pWVar24 = this.w.right;
						if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Dev_CompactGunSelfTest.Flick(pWVar24,-1,pSVar28);
						this.__2__current = pSVar11;
						func_0x026009b8(&this.__2__current,pSVar11);
						iVar4 = 0x16;
						goto code_r0x0291db94;
					}
				}
			}
			break;
		case 0x16:
			this.__1__state = -1;
			if ((this._gun_5__2 == null) || (pWVar10 = this._gun_5__2.selector, pWVar10 == null)) break;
			bVar3 = Wardraft_Weapons_FireSelector.get_Mode(pWVar10);
			pSVar28 = System_String.Concat(this._key_5__3,": thumbstick down: back to Auto");
			if (__this_04 == null) break;
			Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar3 == 2,pSVar28,in_x3);
			if (this._gun_5__2 == null) break;
			this._gun_5__2._FireSwitch_k__BackingField = false;
			if (this.w == null) break;
			pWVar24 = this.w.right;
			pMVar16 = extraout_x1_10;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar16 = extraout_x1_11;
			}
			Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar24,1.0,pMVar16);
			fVar32 = UnityEngine_Time.get_time();
			this._until_5__11 = fVar32 + 4.0;
			method = extraout_x1_12;
			goto code_r0x0291d024;
		case 0x17:
			this.__1__state = -1;
		code_r0x0291d024:
			if (this._mag_5__4 == null) break;
			if (this._mag_5__4._Rounds_k__BackingField < 1) {
				if (this._gun_5__2 == null) break;
				if (this._gun_5__2._HasRoundChambered_k__BackingField != false) goto code_r0x0291d048;
			}
			else {
		code_r0x0291d048:
				fVar32 = UnityEngine_Time.get_time();
				method = extraout_x1_13;
				if (fVar32 <= this._until_5__11) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar4 = 0x17;
					goto code_r0x0291db94;
				}
			}
			if (this.w == null) break;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_14;
			}
			Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar24,0.0,method);
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.2);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar4 = 0x18;
			goto code_r0x0291db94;
		case 0x18:
			pWVar19 = this._mag_5__4;
			this.__1__state = -1;
			if (pWVar19 == null) break;
			if (pWVar19._Rounds_k__BackingField == 0) {
				pWVar21 = this._gun_5__2;
				if (pWVar21 == null) break;
				if (pWVar21._HasRoundChambered_k__BackingField != false) goto code_r0x0291d0f0;
				bVar2 = Wardraft_Weapons_Gun.get_SlideLockedBack(pWVar21);
				pWVar19 = this._mag_5__4;
				if (pWVar19 == null) break;
			}
			else {
		code_r0x0291d0f0:
				bVar2 = false;
			}
			pSVar28 = this._key_5__3;
			fStack_88 = (float)pWVar19._Rounds_k__BackingField;
			pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_88);
			pMVar16 = 0x0;
			pSVar28 = System_String.Format("{0}: ran dry, slide / bolt locked back ({1} left)",pSVar28,pIVar13);
			if (__this_04 == null) break;
			Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,pMVar16);
			if (this._gun_5__2 == null) break;
			pWVar20 = this._gun_5__2.magazineWell;
			if (pWVar20 == null) break;
			Wardraft_Weapons_MagazineWell.Eject(pWVar20,UnityEngine_Vector3.zeroVector);
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.5);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar4 = 0x19;
			goto code_r0x0291db94;
		case 0x19:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar19 = Wardraft_Dev_CompactGunSelfTest_World.Mag(this.w,this.mag2,in_x2);
				this._fresh_5__12 = pWVar19;
				func_0x026009b8(&this._fresh_5__12,pWVar19);
				if (this.w != null) {
					pWVar24 = this.w.left;
					pWVar21 = this._gun_5__2;
					pWVar19 = this._fresh_5__12;
					if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar11 = Wardraft_Dev_CompactGunSelfTest.Insert(pWVar24,pWVar21,pWVar19,0.35,in_x3);
					this.__2__current = pSVar11;
					func_0x026009b8(&this.__2__current,pSVar11);
					iVar4 = 0x1a;
					goto code_r0x0291db94;
				}
			}
			break;
		case 0x1a:
			this.__1__state = -1;
			if (((this.w != null) && (this._fresh_5__12 != null)) && (pWVar24 = this.w.left, pWVar24 != null)) {
				Wardraft_Interaction_HandGrabber.ClearHeld(pWVar24, this._fresh_5__12._Grabbable_k__BackingField);
				if ((this._gun_5__2 != null) && (__this_03 = this._gun_5__2.slide, __this_03 != null)) {
					Wardraft_Weapons_GunSlide.ReleaseLock(__this_03);
					pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar13,0.3);
					this.__2__current = pIVar13;
					func_0x026009b8(&this.__2__current,pIVar13);
					iVar4 = 0x1b;
					goto code_r0x0291db94;
				}
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			if (this._gun_5__2 != null) {
				pWVar19 = this._fresh_5__12;
				if (this._gun_5__2._HasRoundChambered_k__BackingField == false) {
					if (pWVar19 == null) break;
					bVar2 = false;
				}
				else {
					if (pWVar19 == null) break;
					bVar2 = pWVar19._Rounds_k__BackingField == this.cap + -1;
				}
				pSVar28 = this._key_5__3;
				fStack_88 = (float)pWVar19._Rounds_k__BackingField;
				pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_88);
				pMVar16 = 0x0;
				pSVar28 = System_String.Format("{0}: new mag + slide release: chambered ({1} in the mag)",pSVar28,pIVar13);
				if (__this_04 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar2,pSVar28,pMVar16);
					if (((this.w != null) && (pWVar14 = Wardraft_Dev_CompactGunSelfTest_World.get_Item(this.w,this.id,pSVar28), pWVar14 != null)) && (this.w != null)) {
						__this_05 = pWVar14._Grabbable_k__BackingField;
						pWVar24 = this.w.right;
						if (__this_05 != null) {
							Wardraft_Interaction_Grabbable.EndInteract(__this_05,pWVar24,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
							pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar13,0.5);
							this.__2__current = pIVar13;
							func_0x026009b8(&this.__2__current,pIVar13);
							iVar4 = 0x1c;
							goto code_r0x0291db94;
						}
					}
				}
			}
			break;
		case 0x1c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Handling>d__52_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<Insert>d__47 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 879
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Magazine mag; // 0x28
	public Gun gun; // 0x30
	public float wait; // 0x38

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
		System_Collections_IEnumerator_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Wardraft_Weapons_MagazineWell_o *pWVar2;
		Wardraft_Interaction_HandGrabber_o *hand;
		int iVar3;
		Wardraft_Interaction_Grabbable_o *g;
		float seconds;
		UnityEngine_Vector3_o value;

		iVar3 = this.__1__state;
		bVar1 = false;
		if (iVar3 == 2) {
			iVar3 = -1;
		}
		else {
			if (iVar3 == 1) {
				this.__1__state = -1;
				if (this.mag == null) {
		LAB_0291dd8c:
					ThrowNullReferenceException();
				}
				__this_01 = UnityEngine_Component.get_transform(this.mag);
				if ((((this.gun == null) || (pWVar2 = this.gun.magazineWell, pWVar2 == null)) || (__this_02 = pWVar2.socket, __this_02 == null)) || (value = UnityEngine_Transform.get_position(__this_02), __this_01 == null)) goto LAB_0291dd8c;
				UnityEngine_Transform.set_position(__this_01,value);
				seconds = this.wait;
				__this_00 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_00,seconds);
				this.__2__current = __this_00;
				iVar3 = 2;
			}
			else {
				if (iVar3 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (this.mag == null) goto LAB_0291dd8c;
				hand = this.hand;
				g = this.mag._Grabbable_k__BackingField;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
				}
				__this_00 = Wardraft_Dev_CompactGunSelfTest.Grab(hand,g,in_x2);
				this.__2__current = __this_00;
				iVar3 = 1;
			}
			func_0x026009b8(&this.__2__current,__this_00);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Insert>d__47_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<Network>d__54 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 880
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CompactGunSelfTest <>4__this; // 0x20
	public CompactGunSelfTest.World A; // 0x28
	private CompactGunSelfTest.<>c__DisplayClass54_0 <>8__1; // 0x30
	private CompactGunSelfTest.World <B>5__2; // 0x38
	private CompactGunSelfTest.World <C>5__3; // 0x40
	private int[] <>7__wrap3; // 0x48
	private int <>7__wrap4; // 0x50
	private int <id>5__6; // 0x54
	private Gun <gA>5__7; // 0x58
	private Gun <gB>5__8; // 0x60
	private string <key>5__9; // 0x68
	private Action<ShotInfo> <onA>5__10; // 0x70
	private Action <onB>5__11; // 0x78
	private GunForegrip <fg>5__12; // 0x80
	private NetworkedGun <nB>5__13; // 0x88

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
		byte bVar4;
		byte bVar5;
		System_Action_ShotInfo__o *__this_00;
		System_Action_o *__this_01;
		Wardraft_Weapons_FireSelector_o *pWVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		Il2CppObject *pIVar9;
		System_Int32_array **ppSVar10;
		Wardraft_Dev_CompactGunSelfTest___c__DisplayClass54_0_o *pWVar11;
		Wardraft_Weapons_GunData_o *__this_02;
		long lVar12;
		Wardraft_Weapons_Gun_o *pWVar13;
		Wardraft_Weapons_Gun_o *pWVar14;
		System_String_o *pSVar15;
		System_String_o *arg0;
		Il2CppObject *pIVar16;
		Wardraft_Dev_CompactGunSelfTest_World_o *pWVar17;
		System_Collections_IEnumerator_o *pSVar18;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar19;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar20;
		uint uVar21;
		int iVar22;
		UnityEngine_Vector3_StaticFields *pUVar23;
		Wardraft_Network_Items_NetworkedGun_o *pWVar24;
		Wardraft_Weapons_MagazineWell_o *pWVar25;
		ulong uVar26;
		System_Nullable_int__o SVar27;
		System_Int32_array *pSVar28;
		Wardraft_Weapons_Magazine_o *pWVar29;
		Wardraft_Dev_CompactGunSelfTest_o *__this_03;
		Wardraft_Weapons_GunForegrip_o **ppWVar30;
		Wardraft_Weapons_GunForegrip_o *__this_04;
		Wardraft_Interaction_Grabbable_o *__this_05;
		Wardraft_Network_Items_NetworkedGun_o **ppWVar31;
		Wardraft_Weapons_Gun_o **ppWVar32;
		Wardraft_Interaction_HandGrabber_o *pWVar33;
		Wardraft_Weapons_Gun_o **ppWVar34;
		System_String_o **ppSVar35;
		Wardraft_Weapons_Magazine_o *pWVar36;
		ulong uVar37;
		float fVar38;
		float fVar39;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o UVar41;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar42;
		UnityEngine_Quaternion_o UVar43;
		System_Nullable_int__o SStack_a0;
		int iStack_94;

		if (0x12 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_03 != null) && (__this_03.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_03.report,"3. Networking (3 simulated players)");
				UVar41.z = 7000.0;
				UVar41.x = 7100.0;
				UVar41.y = 300.0;
				pWVar17 = Wardraft_Dev_CompactGunSelfTest.MakeWorld(__this_03,"B",2,UVar41,in_x3);
				this._B_5__2 = pWVar17;
				func_0x026009b8();
				pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar16,0.8);
				this.__2__current = pIVar16;
				func_0x026009b8(&this.__2__current,pIVar16);
				this.__1__state = 1;
				return true;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((__this_03 == null) || (this.A == null)) || (__this_03.server == null)) break;
			Wardraft_Dev_FakeItemServer.Join(__this_03.server,this.A.client);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.2);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar22 = 2;
			goto code_r0x0291f178;
		case 2:
			this.__1__state = -1;
			if (((__this_03 != null) && (this._B_5__2 != null)) && (__this_03.server != null)) {
				Wardraft_Dev_FakeItemServer.Join(__this_03.server,this._B_5__2.client);
				pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar16,0.8);
				this.__2__current = pIVar16;
				func_0x026009b8(&this.__2__current,pIVar16);
				iVar22 = 3;
				goto code_r0x0291f178;
			}
			break;
		case 3:
			this.__1__state = -1;
			pSVar28 = func_0x02600adc(int___TypeInfo,2);
			if (pSVar28 == null) break;
			iVar22 = (int)pSVar28.Length;
			if ((iVar22 == 0) || (pSVar28[0] = 0x22, iVar22 == 1)) goto code_r0x0291f1b4;
			pSVar28[1] = 0x1f;
			this.__7__wrap3 = pSVar28;
			func_0x026009b8(&this.__7__wrap3);
			uVar21 = 0;
			this.__7__wrap4 = 0;
			goto code_r0x0291ead0;
		case 4:
			pWVar13 = this._gA_5__7;
			this.__1__state = -1;
			if (pWVar13 != null) {
				pWVar13._FireSwitch_k__BackingField = true;
				if (pWVar13.selector != null) {
					Wardraft_Weapons_FireSelector.TrySetMode(pWVar13.selector,2);
					pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar16,0.6);
					this.__2__current = pIVar16;
					func_0x026009b8(&this.__2__current,pIVar16);
					iVar22 = 5;
					goto code_r0x0291f178;
				}
			}
			break;
		case 5:
			pWVar11 = this.__8__1;
			this.__1__state = -1;
			if (pWVar11 != null) {
				pWVar11.aShots = 0;
				pWVar11.bShots = 0;
				__this_00 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
				System_Action<ShotInfo>.ctor(__this_00,pWVar11, (longlong) Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass54_0_<Network>b__0__, 0x0);
				this._onA_5__10 = __this_00;
				func_0x026009b8(&this._onA_5__10,__this_00);
				pWVar11 = this.__8__1;
				__this_01 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_01,pWVar11, (longlong) Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass54_0_<Network>b__1__);
				this._onB_5__11 = __this_01;
				func_0x026009b8(&this._onB_5__11,__this_01);
				if (this._gA_5__7 != null) {
					Wardraft_Weapons_Gun.add_Fired(this._gA_5__7,this._onA_5__10);
					if (this._gB_5__8 != null) {
						Wardraft_Weapons_Gun.add_ShotPlayed(this._gB_5__8,this._onB_5__11);
						if (this.A != null) {
							pWVar33 = this.A.right;
							pMVar20 = extraout_x1_00;
							if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar20 = extraout_x1_01;
							}
							Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar33,1.0,pMVar20);
							pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
							this.__2__current = pIVar16;
							func_0x026009b8(&this.__2__current,pIVar16);
							iVar22 = 6;
							goto code_r0x0291f178;
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if (this.A != null) {
				pWVar33 = this.A.right;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_02;
				}
				Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar33,0.0,method);
				pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar16,0.6);
				this.__2__current = pIVar16;
				func_0x026009b8(&this.__2__current,pIVar16);
				iVar22 = 7;
				goto code_r0x0291f178;
			}
			break;
		case 7:
			this.__1__state = -1;
			if (this._gA_5__7 != null) {
				Wardraft_Weapons_Gun.remove_Fired(this._gA_5__7,this._onA_5__10);
				if (this._gB_5__8 != null) {
					Wardraft_Weapons_Gun.remove_ShotPlayed(this._gB_5__8,this._onB_5__11);
					pWVar11 = this.__8__1;
					if (pWVar11 != null) {
						iVar22 = pWVar11.aShots;
						iVar1 = pWVar11.bShots;
						pSVar15 = this._key_5__9;
						SStack_a0._0_4_ = iVar1;
						pIVar16 = func_0x02600b74(int_TypeInfo,&SStack_a0);
						if (this.__8__1 != null) {
							iStack_94 = this.__8__1.aShots;
							pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_94);
							pSVar15 = System_String.Format("{0}: full-auto burst: B replays every shot ({1} / {2})",pSVar15,pIVar16,pIVar9);
							if (__this_03 != null) {
								Wardraft_Dev_CompactGunSelfTest.Check(__this_03,3 < iVar22 && iVar1 == iVar22,pSVar15,pIVar9);
								if (this.A != null) {
									pWVar33 = this.A.right;
									if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar18 = Wardraft_Dev_CompactGunSelfTest.Flick(pWVar33,1,pSVar15);
									this.__2__current = pSVar18;
									func_0x026009b8(&this.__2__current,pSVar18);
									this.__1__state = 8;
									return true;
								}
							}
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar22 = 9;
			goto code_r0x0291e59c;
		case 9:
			this.__1__state = -1;
			if ((this._gB_5__8 != null) && (pWVar6 = this._gB_5__8.selector, pWVar6 != null)) {
				bVar4 = Wardraft_Weapons_FireSelector.get_Mode(pWVar6);
				pSVar15 = System_String.Concat(this._key_5__9,": B sees the selector on Semi");
				if (__this_03 != null) {
					Wardraft_Dev_CompactGunSelfTest.Check(__this_03,bVar4 == 1,pSVar15,in_x3);
					if (this.A != null) {
						pWVar33 = this.A.right;
						if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar18 = Wardraft_Dev_CompactGunSelfTest.Flick(pWVar33,-1,pSVar15);
						this.__2__current = pSVar18;
						func_0x026009b8(&this.__2__current,pSVar18);
						iVar22 = 10;
						goto code_r0x0291f178;
					}
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar22 = 0xb;
		code_r0x0291e59c:
			this.__1__state = iVar22;
			return true;
		case 0xb:
			this.__1__state = -1;
			if ((this._gB_5__8 == null) || (pWVar6 = this._gB_5__8.selector, pWVar6 == null)) break;
			bVar4 = Wardraft_Weapons_FireSelector.get_Mode(pWVar6);
			pSVar15 = System_String.Concat(this._key_5__9,": B sees the selector back on Auto");
			if (__this_03 == null) break;
			Wardraft_Dev_CompactGunSelfTest.Check(__this_03,bVar4 == 2,pSVar15,in_x3);
			if (this._id_5__6 == 0x1f) {
				if (this._gA_5__7 != null) {
					ppWVar30 = &this._fg_5__12;
					*ppWVar30 = this._gA_5__7.foregrip;
					func_0x026009b8(ppWVar30);
					if ((this.A != null) && (pWVar33 = this.A.left, pWVar33 != null)) {
						pUVar8 = UnityEngine_Component.get_transform(pWVar33);
						if ((*ppWVar30 != null) && (pUVar7 = UnityEngine_Component.get_transform(*ppWVar30), pUVar7 != null)) {
							UVar40 = UnityEngine_Transform.get_position(pUVar7);
							if ((this._gA_5__7 != null) && (pUVar7 = UnityEngine_Component.get_transform(this._gA_5__7), pUVar7 != null)) {
								UVar41 = UnityEngine_Transform.get_right(pUVar7);
								if (pUVar8 != null) {
									value.z = UVar40.z - UVar41.z * 0.04;
									value.y = UVar40.y - UVar41.y * 0.04;
									value.x = UVar40.x - UVar41.x * 0.04;
									UnityEngine_Transform.set_position(pUVar8,value);
									if ((this.A != null) && (this._fg_5__12 != null)) {
										Wardraft_Weapons_GunForegrip.BeginInteract(this._fg_5__12,this.A.left);
										pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar16,0.4);
										this.__2__current = pIVar16;
										func_0x026009b8(&this.__2__current,pIVar16);
										iVar22 = 0xc;
										goto code_r0x0291f178;
									}
								}
							}
						}
					}
				}
				break;
			}
			goto code_r0x0291f0b8;
		case 0xc:
			this.__1__state = -1;
			if (((this.A != null) && (pWVar33 = this.A.left, pWVar33 != null)) && (pUVar8 = UnityEngine_Component.get_transform(pWVar33), pUVar8 != null)) {
				UVar40 = UnityEngine_Transform.get_position(pUVar8);
				if (((this.A != null) && (pWVar33 = this.A.right, pWVar33 != null)) && (pUVar7 = UnityEngine_Component.get_transform(pWVar33), pUVar7 != null)) {
					UVar41 = UnityEngine_Transform.get_right(pUVar7);
					pUVar23 = UnityEngine_Vector3_TypeInfo.static_fields;
					value_00.x = UVar40.x + ((pUVar23.upVector).x * 0.1 - UVar41.x * 0.15);
					value_00.y = UVar40.y + ((pUVar23.upVector).y * 0.1 - UVar41.y * 0.15);
					value_00.z = UVar40.z + ((pUVar23.upVector).z * 0.1 - UVar41.z * 0.15);
					UnityEngine_Transform.set_position(pUVar8,value_00);
					pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar16,0.8);
					this.__2__current = pIVar16;
					func_0x026009b8(&this.__2__current,pIVar16);
					iVar22 = 0xd;
					goto code_r0x0291f178;
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if (this._gB_5__8 != null) {
				pWVar24 =  UnityEngine_Component.GetComponent<object>(this._gB_5__8,  Method_UnityEngine_Component_GetComponent<NetworkedGun>__);
				ppWVar31 = &this._nB_5__13;
				*ppWVar31 = pWVar24;
				func_0x026009b8(ppWVar31,pWVar24);
				if ((this._gA_5__7 != null) && (pUVar8 = UnityEngine_Component.get_transform(this._gA_5__7), pUVar8 != null)) {
					UVar42 = UnityEngine_Transform.get_rotation(pUVar8);
					if ((this._gB_5__8 != null) && (pUVar8 = UnityEngine_Component.get_transform(this._gB_5__8), pUVar8 != null)) {
						UVar43 = UnityEngine_Transform.get_rotation(pUVar8);
						fVar38 = (float)NEON_fminnm(ABS(UVar42.w * UVar43.w + UVar42.z * UVar43.z + UVar42.x * UVar43.x + UVar42.y * UVar43.y),0x3f800000);
						fVar39 = 0.0;
						if (fVar38 <= 0.999999) {
							fVar38 = (float)func_0x05699b20();
							fVar39 = (fVar38 + fVar38) * 57.29578;
						}
						if (*ppWVar31 != null) {
							bVar3 = (*ppWVar31)._RemoteForegripHeld_k__BackingField;
							pSVar15 = this._key_5__9;
							iStack_94 = CONCAT31(iStack_94._1_3_,bVar3);
							pIVar16 = func_0x02600b74(bool_TypeInfo,&iStack_94);
							SStack_a0._0_4_ = fVar39;
							pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_a0);
							pSVar15 = System_String.Format("{0}: B sees the cup grip (two-handed: {1}), gun not turned toward the support hand ({2:F1} deg vs A's gun)",pSVar15,pIVar16,pIVar9);
							if (__this_03 != null) {
								Wardraft_Dev_CompactGunSelfTest.Check(__this_03,fVar39 < 3.0 && bVar3 != false,pSVar15,pIVar9);
								if (this.A != null) {
									__this_04 = this._fg_5__12;
									pWVar33 = this.A.left;
									if (__this_04 != null) {
										Wardraft_Weapons_GunForegrip.EndInteract(__this_04,pWVar33, UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
										pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar16,0.4);
										this.__2__current = pIVar16;
										func_0x026009b8(&this.__2__current,pIVar16);
										iVar22 = 0xe;
										goto code_r0x0291f178;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xe:
			pWVar24 = this._nB_5__13;
			this.__1__state = -1;
			if (pWVar24 == null) break;
			if (pWVar24._RemoteForegripHeld_k__BackingField == false) {
				if (((this._B_5__2 == null) || (pWVar19 = Wardraft_Dev_CompactGunSelfTest_World.get_Item(this._B_5__2,this._id_5__6,in_x2), pWVar19 == null)) || (pWVar19._Grabbable_k__BackingField == null)) break;
				bVar3 = pWVar19._Grabbable_k__BackingField._HeldElsewhere_k__BackingField != false;
			}
			else {
				bVar3 = false;
			}
			pSVar15 = System_String.Concat(this._key_5__9,": support hand off: B still sees the gun held by A");
			if (__this_03 == null) break;
			Wardraft_Dev_CompactGunSelfTest.Check(__this_03,bVar3,pSVar15,in_x3);
			this._fg_5__12 = 0x0;
			func_0x026009b8(&this._fg_5__12,0);
			this._nB_5__13 = 0x0;
			func_0x026009b8(&this._nB_5__13,0);
		code_r0x0291f0b8:
			if (this._gA_5__7 == null) break;
			this._gA_5__7._FireSwitch_k__BackingField = false;
			if (((this.A == null) || (pWVar19 = Wardraft_Dev_CompactGunSelfTest_World.get_Item(this.A,this._id_5__6,pSVar15), pWVar19 == null)) || (this.A == null)) break;
			__this_05 = pWVar19._Grabbable_k__BackingField;
			pWVar33 = this.A.right;
			if (__this_05 == null) break;
			Wardraft_Interaction_Grabbable.EndInteract(__this_05,pWVar33,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar22 = 0xf;
			goto code_r0x0291f178;
		case 0xf:
			this.__1__state = -1;
			this.__8__1 = 0x0;
			func_0x026009b8(&this.__8__1,0);
			this._gA_5__7 = 0x0;
			func_0x026009b8(&this._gA_5__7,0);
			this._gB_5__8 = 0x0;
			func_0x026009b8(&this._gB_5__8,0);
			this._key_5__9 = 0x0;
			func_0x026009b8(&this._key_5__9,0);
			this._onA_5__10 = 0x0;
			func_0x026009b8(&this._onA_5__10,0);
			this._onB_5__11 = 0x0;
			func_0x026009b8(&this._onB_5__11,0);
			uVar21 = this.__7__wrap4 + 1;
			this.__7__wrap4 = uVar21;
		code_r0x0291ead0:
			ppSVar10 = &this.__7__wrap3;
			pSVar28 = *ppSVar10;
			if (pSVar28 != null) {
				uVar2 = (uint)pSVar28.Length;
				if ((int)uVar21 < (int)uVar2) {
					if (uVar2 <= uVar21) {
		code_r0x0291f1b4:
						ThrowIndexOutOfRangeException();
					}
					this._id_5__6 = pSVar28[(int)uVar21];
					pWVar11 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass54_0_TypeInfo);
					System_Object.ctor(pWVar11);
					this.__8__1 = pWVar11;
					func_0x026009b8(&this.__8__1,pWVar11);
					if (this.A != null) {
						pWVar13 = Wardraft_Dev_CompactGunSelfTest_World.Gun(this.A,this._id_5__6,in_x2);
						ppWVar32 = &this._gA_5__7;
						*ppWVar32 = pWVar13;
						func_0x026009b8(ppWVar32,pWVar13);
						if (this._B_5__2 != null) {
							pWVar13 = Wardraft_Dev_CompactGunSelfTest_World.Gun(this._B_5__2,this._id_5__6,in_x2);
							ppWVar34 = &this._gB_5__8;
							*ppWVar34 = pWVar13;
							func_0x026009b8(ppWVar34,pWVar13);
							if (((this._gA_5__7 != null) && (__this_02 = this._gA_5__7.data, __this_02 != null)) && (pSVar15 = UnityEngine_Object.get_name(__this_02), pSVar15 != null)) {
								pMVar20 = 0x0;
								pSVar15 = System_String.Replace(pSVar15,"Data","");
								ppSVar35 = &this._key_5__9;
								*ppSVar35 = pSVar15;
								func_0x026009b8(ppSVar35,pSVar15);
								if ((this._gB_5__8 != null) && (pWVar25 = this._gB_5__8.magazineWell, pWVar25 != null)) {
									pWVar36 = pWVar25._Current_k__BackingField;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
									if (bVar3) {
										if ((*ppWVar34 == null) || (*ppWVar32 == null)) break;
										bVar3 = ((*ppWVar34)._HasRoundChambered_k__BackingField == false) != ((*ppWVar32)._HasRoundChambered_k__BackingField != false);
									}
									else {
										bVar3 = false;
									}
									pSVar15 = System_String.Concat(*ppSVar35,": join: B sees the seated mag + chamber state");
									if (__this_03 != null) {
										Wardraft_Dev_CompactGunSelfTest.Check(__this_03,bVar3,pSVar15,pMVar20);
										pSVar18 = Wardraft_Dev_CompactGunSelfTest.GrabGun(__this_03,this.A,this._id_5__6,pMVar20);
										this.__2__current = pSVar18;
										func_0x026009b8(&this.__2__current,pSVar18);
										iVar22 = 4;
										goto code_r0x0291f178;
									}
								}
							}
						}
					}
				}
				else {
					*ppSVar10 = 0x0;
					func_0x026009b8(ppSVar10,0);
					if (__this_03 != null) {
						UVar40.z = 7000.0;
						UVar40.x = 7200.0;
						UVar40.y = 300.0;
						pWVar17 = Wardraft_Dev_CompactGunSelfTest.MakeWorld(__this_03,"C",3,UVar40,in_x3);
						this._C_5__3 = pWVar17;
						func_0x026009b8();
						pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
						this.__2__current = pIVar16;
						func_0x026009b8(&this.__2__current,pIVar16);
						iVar22 = 0x10;
		code_r0x0291f178:
						this.__1__state = iVar22;
						return true;
					}
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (((__this_03 != null) && (this._C_5__3 != null)) && (__this_03.server != null)) {
				Wardraft_Dev_FakeItemServer.Join(__this_03.server,this._C_5__3.client);
				pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar16,1.0);
				this.__2__current = pIVar16;
				func_0x026009b8(&this.__2__current,pIVar16);
				iVar22 = 0x11;
				goto code_r0x0291f178;
			}
			break;
		case 0x11:
			this.__1__state = -1;
			lVar12 = func_0x02600adc(int___TypeInfo,2);
			if (lVar12 != 0) {
				iVar22 = (int)*(ulong *)(lVar12 + 0x18);
				if ((iVar22 == 0) || (*(undefined4 *)(lVar12 + 0x20) = 0x1f, iVar22 == 1)) goto code_r0x0291f1b4;
				*(undefined4 *)(lVar12 + 0x24) = 0x22;
				if (0 < iVar22) {
					uVar37 = 0;
					uVar26 = *(ulong *)(lVar12 + 0x18) & 0xffffffff;
					do {
						if (uVar26 <= uVar37) goto code_r0x0291f1b4;
						if (this.A == null) goto code_r0x0291f1b0;
						iVar22 = *(int *)(lVar12 + 0x20 + uVar37 * 4);
						pWVar13 = Wardraft_Dev_CompactGunSelfTest_World.Gun(this.A,iVar22,in_x2);
						if (((this._C_5__3 == null) || (pWVar14 = Wardraft_Dev_CompactGunSelfTest_World.Gun(this._C_5__3,iVar22,in_x2), pWVar14 == null)) || (pWVar14.magazineWell == null)) goto code_r0x0291f1b0;
						pWVar36 = pWVar14.magazineWell._Current_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar36,null);
						if (bVar3) {
							if (((pWVar14.magazineWell == null) || (pWVar36 = pWVar14.magazineWell._Current_k__BackingField, pWVar36 == null)) || ((pWVar13 == 0x0 || ((pWVar13.magazineWell == 0x0 || (pWVar29 = pWVar13.magazineWell._Current_k__BackingField, pWVar29 == null)))))) goto code_r0x0291f1b0;
							if (pWVar36._Rounds_k__BackingField != pWVar29._Rounds_k__BackingField) goto code_r0x0291edc8;
							if ((pWVar14._HasRoundChambered_k__BackingField != false) == (pWVar13._HasRoundChambered_k__BackingField != false)) {
								if (pWVar14.selector == null) goto code_r0x0291f1b0;
								bVar4 = Wardraft_Weapons_FireSelector.get_Mode(pWVar14.selector);
								if (pWVar13.selector == null) goto code_r0x0291f1b0;
								bVar5 = Wardraft_Weapons_FireSelector.get_Mode(pWVar13.selector);
								bVar3 = bVar4 == bVar5;
							}
							else {
								bVar3 = false;
							}
						}
						else {
							if (pWVar13 == null) goto code_r0x0291f1b0;
		code_r0x0291edc8:
							bVar3 = false;
						}
						if ((pWVar13.data == null) || (pSVar15 = UnityEngine_Object.get_name(pWVar13.data), pSVar15 == null)) goto code_r0x0291f1b0;
						arg0 = System_String.Replace(pSVar15,"Data","");
						pSVar15 = "{0}: late joiner C gets the mag ({1} rounds), chamber + selector";
						if (pWVar14.magazineWell == null) goto code_r0x0291f1b0;
						pWVar36 = pWVar14.magazineWell._Current_k__BackingField;
						SVar27.hasValue = false;
						SVar27._1_3_ = 0;
						SVar27.value = 0;
						if (pWVar36 != null) {
							if (pWVar36 == null) goto code_r0x0291f1b0;
							SStack_a0.hasValue = false;
							SStack_a0._1_3_ = 0;
							SStack_a0.value = 0;
							System_Nullable<int>.ctor(&SStack_a0,pWVar36._Rounds_k__BackingField, Method_System_Nullable<int>__ctor__);
							SVar27 = SStack_a0;
						}
						SStack_a0 = SVar27;
						pIVar16 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_a0);
						pMVar20 = 0x0;
						in_x2 = System_String.Format(pSVar15,arg0,pIVar16);
						if (__this_03 == null) goto code_r0x0291f1b0;
						Wardraft_Dev_CompactGunSelfTest.Check(__this_03,bVar3,in_x2,pMVar20);
						uVar26 = (ulong)*(uint *)(lVar12 + 0x18);
						uVar37 = uVar37 + 1;
					} while ((long)uVar37 < (long)(int)*(uint *)(lVar12 + 0x18));
				}
				if (((__this_03 != null) && (this._C_5__3 != null)) && (__this_03.server != null)) {
					Wardraft_Dev_FakeItemServer.Leave(__this_03.server,this._C_5__3.client);
					if ((this._B_5__2 != null) && (__this_03.server != null)) {
						Wardraft_Dev_FakeItemServer.Leave(__this_03.server,this._B_5__2.client);
						if ((this.A != null) && (__this_03.server != null)) {
							Wardraft_Dev_FakeItemServer.Leave(__this_03.server,this.A.client);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar22 = 0x12;
							goto code_r0x0291f178;
						}
					}
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			return false;
		}
		code_r0x0291f1b0:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Network>d__54_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<Pull>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 881
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20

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
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;

		bVar1 = false;
		iVar2 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar3 = this.hand;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar3,1.0,method);
			iVar2 = 1;
			break;
		case 1:
			this.__1__state = -1;
			iVar2 = 2;
			break;
		case 2:
			this.__1__state = -1;
			pWVar3 = this.hand;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			Wardraft_Dev_CompactGunSelfTest.Trigger(pWVar3,0.0,method);
			iVar2 = 3;
			break;
		case 3:
			iVar2 = 4;
			this.__1__state = -1;
			break;
		case 4:
			goto code_r0x0291f2fc;
		default:
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		bVar1 = true;
		code_r0x0291f2fc:
		this.__1__state = iVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Pull>d__42_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<Stroke>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 882
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public HandGrabber hand; // 0x28
	public float back; // 0x30
	private GunSlide <slide>5__2; // 0x38
	private int <i>5__3; // 0x40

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
		Il2CppObject *pIVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		int iVar6;
		Wardraft_Weapons_GunSlide_o *pWVar7;
		Wardraft_Interaction_HandGrabber_o *y;
		Wardraft_Interaction_HandGrabber_o *pWVar8;
		float fVar9;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o value_00;

		bVar1 = false;
		iVar6 = -1;
		bVar2 = false;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.gun == null) goto code_r0x0291f778;
			this._slide_5__2 = this.gun.slide;
			func_0x026009b8();
			pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar3,0.35);
			this.__2__current = pIVar3;
			func_0x026009b8(&this.__2__current,pIVar3);
			iVar6 = 1;
			bVar2 = true;
			break;
		case 1:
			this.__1__state = -1;
			if (this._slide_5__2 == null) goto code_r0x0291f778;
			pWVar8 = this._slide_5__2.hand;
			y = this.hand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar8,y);
			if (bVar2) {
				pWVar7 = this._slide_5__2;
				pWVar8 = this.hand;
				if (pWVar7 == null) goto code_r0x0291f778;
				Wardraft_Weapons_GunSlide.EndInteract(pWVar7,pWVar8,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			}
			if (this.hand == null) goto code_r0x0291f778;
			pUVar4 = UnityEngine_Component.get_transform(this.hand);
			if (((this._slide_5__2 == null) || (pUVar5 = UnityEngine_Component.get_transform(this._slide_5__2), pUVar5 == null)) || (UVar10 = UnityEngine_Transform.get_position(pUVar5), pUVar4 == null)) goto code_r0x0291f778;
			UnityEngine_Transform.set_position(pUVar4,UVar10);
			if (this._slide_5__2 == null) goto code_r0x0291f778;
			Wardraft_Weapons_GunSlide.BeginInteract(this._slide_5__2,this.hand);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 2;
			bVar2 = true;
			break;
		case 2:
			this.__1__state = -1;
			this._i_5__3 = 0;
		code_r0x0291f56c:
			if ((this.hand == null) || (pUVar4 = UnityEngine_Component.get_transform(this.hand), pUVar4 == null)) {
		code_r0x0291f778:
				ThrowNullReferenceException();
			}
			UVar10 = UnityEngine_Transform.get_position(pUVar4);
			if ((this.gun == null) || (pUVar5 = UnityEngine_Component.get_transform(this.gun), pUVar5 == null)) goto code_r0x0291f778;
			UVar11 = UnityEngine_Transform.get_forward(pUVar5);
			fVar9 = this.back / 10.0;
			value.x = UVar10.x - UVar11.x * fVar9;
			value.y = UVar10.y - UVar11.y * fVar9;
			value.z = UVar10.z - UVar11.z * fVar9;
			UnityEngine_Transform.set_position(pUVar4,value);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 3;
			bVar2 = true;
			break;
		case 3:
			this.__1__state = -1;
			iVar6 = this._i_5__3 + 1;
			this._i_5__3 = iVar6;
			if (iVar6 < 10) goto code_r0x0291f56c;
			this._i_5__3 = 0;
		code_r0x0291f6c0:
			if ((this.hand == null) || (pUVar4 = UnityEngine_Component.get_transform(this.hand), pUVar4 == null)) goto code_r0x0291f778;
			UVar10 = UnityEngine_Transform.get_position(pUVar4);
			if ((this.gun == null) || (pUVar5 = UnityEngine_Component.get_transform(this.gun), pUVar5 == null)) goto code_r0x0291f778;
			UVar11 = UnityEngine_Transform.get_forward(pUVar5);
			fVar9 = (this.back + 0.03) / 10.0;
			value_00.x = UVar10.x + UVar11.x * fVar9;
			value_00.y = UVar10.y + UVar11.y * fVar9;
			value_00.z = UVar10.z + UVar11.z * fVar9;
			UnityEngine_Transform.set_position(pUVar4,value_00);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 4;
			bVar2 = true;
			break;
		case 4:
			this.__1__state = -1;
			iVar6 = this._i_5__3 + 1;
			this._i_5__3 = iVar6;
			if (iVar6 < 10) goto code_r0x0291f6c0;
			pWVar7 = this._slide_5__2;
			pWVar8 = this.hand;
			if (pWVar7 == null) goto code_r0x0291f778;
			Wardraft_Weapons_GunSlide.EndInteract(pWVar7,pWVar8,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar3,0.15);
			this.__2__current = pIVar3;
			func_0x026009b8(&this.__2__current,pIVar3);
			iVar6 = 5;
			bVar2 = true;
			break;
		case 5:
			break;
		default:
			goto LAB_0291f760;
		}
		bVar1 = bVar2;
		this.__1__state = iVar6;
		LAB_0291f760:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Stroke>d__46_System_Collections_IEnumerator_Reset__);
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
private sealed class CompactGunSelfTest.<Test>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 883
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CompactGunSelfTest <>4__this; // 0x20
	private CompactGunSelfTest.World <A>5__2; // 0x28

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
		System_Text_StringBuilder_o *__this_00;
		System_Collections_IEnumerator_o *pSVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		Wardraft_Dev_FakeItemServer_o *__this_02;
		UnityEngine_GameObject_o *__this_03;
		Wardraft_Dev_CompactGunSelfTest_World_o *pWVar3;
		Il2CppObject *pIVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *in_x7;
		int iVar5;
		System_Collections_Generic_List_CompactGunSelfTest_World__o *pSVar6;
		Wardraft_Dev_CompactGunSelfTest_o *__this_04;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *x;
		UnityEngine_Transform_o **ppUVar9;
		UnityEngine_Vector3_o origin;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_a8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_90;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		SStack_90._dictionary = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._currentValue = 0x0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_CompactGunSelfTest._Running_k__BackingField = true;
			if (__this_04 != null) {
				__this_04.failures = 0;
				__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_00,"=== Compact gun self-test (Stoat A2, Wren PDW) ===\n");
				__this_04.report = __this_00;
				func_0x026009b8(&__this_04.report,__this_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(0x0,null);
				if (!bVar1) {
					if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(0x0,null);
					if (!bVar1) {
						Wardraft_Dev_CompactGunSelfTest.DataChecks(__this_04,method_00);
						__this_02 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
						Wardraft_Dev_FakeItemServer.ctor(__this_02);
						__this_04.server = __this_02;
						func_0x026009b8(&__this_04.server,__this_02);
						__this_03 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(__this_03,"__CompactGunTestHead");
						if (__this_03 != null) {
							pUVar8 = UnityEngine_GameObject.get_transform(__this_03);
							ppUVar9 = &__this_04.head;
							*ppUVar9 = pUVar8;
							func_0x026009b8(ppUVar9,pUVar8);
							Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar9;
							func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
							origin.z = 7000.0;
							origin.x = 7000.0;
							origin.y = 300.0;
							pWVar3 = Wardraft_Dev_CompactGunSelfTest.MakeWorld(__this_04,"A",1,origin,in_x3);
							this._A_5__2 = pWVar3;
							func_0x026009b8();
							pIVar4 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar4,1.0);
							this.__2__current = pIVar4;
							func_0x026009b8(&this.__2__current,pIVar4);
							this.__1__state = 1;
							return true;
						}
						break;
					}
				}
				Wardraft_Dev_CompactGunSelfTest.Check(__this_04,false,"prefabs missing: run Tools > WARDRAFT > Guns > Build Compact Guns",in_x3);
				method_01 = extraout_x1_02;
		code_r0x0291feac:
				Wardraft_Dev_CompactGunSelfTest.Finish(__this_04,method_01);
				return false;
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_CompactGunSelfTest.Handling(__this_04,this._A_5__2,0x1f,0x20,0x21,0.04,1100.0,0x32,false,in_x7);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 2;
		code_r0x0291fb6c:
				this.__1__state = iVar5;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_CompactGunSelfTest.Handling(__this_04,this._A_5__2,0x22,0x23,0x24,0.06,900.0,0x3c,true,in_x7);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				this.__1__state = 3;
				return true;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_CompactGunSelfTest.GlockCup(__this_04,this._A_5__2,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 4;
				goto code_r0x0291fb6c;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_CompactGunSelfTest.Network(__this_04,this._A_5__2,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 5;
				goto code_r0x0291fb6c;
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((__this_04 != null) && (__this_04.worlds != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8, __this_04.worlds,  Method_System_Collections_Generic_List<CompactGunSelfTest_World>_GetEnumerator__);
				SStack_70._index = SStack_a8._index;
				SStack_70._version = SStack_a8._version;
				SStack_70._list = SStack_a8._dictionary;
				SStack_70._current = SStack_a8._currentValue;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<CompactGunSelfTest_World>_MoveNext__), pIVar4 = SStack_70._current, bVar1) {
					pUVar7 = (((long)SStack_70._current + 0x30)).monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if (bVar1) {
						pUVar7 =  UnityEngine_Component.get_gameObject((((long)pIVar4 + 0x30)).monitor);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar7);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<CompactGunSelfTest_World>_Dispose__);
				if (__this_04.worlds != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8, __this_04.worlds,  Method_System_Collections_Generic_List<CompactGunSelfTest_World>_GetEnumerator__);
					SStack_70._index = SStack_a8._index;
					SStack_70._version = SStack_a8._version;
					SStack_70._list = SStack_a8._dictionary;
					SStack_70._current = SStack_a8._currentValue;
					while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<CompactGunSelfTest_World>_MoveNext__), bVar1) {
						__this_01 = System_Collections_Generic_Dictionary<int,_object>.get_Values((((long)SStack_70._current + 0x48)). monitor, Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Values__);
						System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_a8,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedGrabbable>_GetEnumerator__);
						SStack_90._index = SStack_a8._index;
						SStack_90._version = SStack_a8._version;
						SStack_90._dictionary = SStack_a8._dictionary;
						SStack_90._currentValue = SStack_a8._currentValue;
						while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_MoveNext__), pIVar4 = SStack_90._currentValue, bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pIVar4,null);
							if (bVar1) {
								pUVar7 =  UnityEngine_Component.get_gameObject(pIVar4);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(pUVar7);
							}
						}
						System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_Dispose__);
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<CompactGunSelfTest_World>_Dispose__);
					pSVar6 = __this_04.worlds;
					if (pSVar6 != null) {
						iVar5 = pSVar6._size;
						pSVar6._size = 0;
						pSVar6._version = pSVar6._version + 1;
						if (0 < iVar5) {
							System_Array.Clear(pSVar6._items,0,iVar5);
						}
						__this_04.server = 0x0;
						func_0x026009b8(&__this_04.server,0);
						pUVar8 = __this_04.head;
						x = Wardraft_Weapons_LocalPlayerHead.Override;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(x,pUVar8);
						if (bVar1) {
							Wardraft_Weapons_LocalPlayerHead.Override = 0x0;
							func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,0);
						}
						pUVar8 = __this_04.head;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
						method_01 = extraout_x1_03;
						if (bVar1) {
							if (__this_04.head == null) break;
							pUVar7 =  UnityEngine_Component.get_gameObject(__this_04.head);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							UnityEngine_Object.Destroy(pUVar7);
							method_01 = extraout_x1_04;
						}
						goto code_r0x0291feac;
					}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CompactGunSelfTest_<Test>d__49_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class CompactGunSelfTest : MonoBehaviour // TypeDefIndex: 884
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly PropertyInfo TriggerProperty; // 0x10
	private static readonly PropertyInfo FlickProperty; // 0x18
	private static readonly FieldInfo HandNodeField; // 0x20
	private const string W = "Assets/Models/Weapons/";
	private const int StoatId = 31;
	private const int StoatMag1 = 32;
	private const int StoatMag2 = 33;
	private const int WrenId = 34;
	private const int WrenMag1 = 35;
	private const int WrenMag2 = 36;
	private const int GlockId = 37;
	private const int GlockMagId = 38;
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly List<CompactGunSelfTest.World> worlds; // 0x30
	[TupleElementNames(new[] { "viewer", "actor", "left" })]
	private readonly Dictionary<ValueTuple<CompactGunSelfTest.World, int, bool>, Transform> proxies; // 0x38
	private FakeItemServer server; // 0x40
	private Transform head; // 0x48

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CompactGunSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_CompactGunSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CompactGunSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_CompactGunSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CompactGunSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CompactGunSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CompactGunSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CompactGunSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_CompactGunSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_CompactGunSelfTest.Test(this,method);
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
		Wardraft_Dev_CompactGunSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_CompactGunSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_CompactGunSelfTest_TypeInfo.static_fields;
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

	private static GameObject Prefab(string path)
	{
		return 0x0;
	}

	private CompactGunSelfTest.World MakeWorld(string name, int actor, Vector3 origin)
	{
		uint uVar1;
		int iVar2;
		Il2CppObject *__this_00;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		System_Func_T1__T2__TResult__o *__this_02;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_03;
		System_Collections_Generic_List_CompactGunSelfTest_World__o *__this_04;
		System_String_o *path;
		System_String_o *path_00;
		System_String_o *path_01;
		System_String_o *path_02;
		System_String_o *path_03;
		System_String_o *path_04;
		MethodInfo *pMVar8;
		Wardraft_Dev_CompactGunSelfTest_World_array *pWVar9;
		void **ppvVar10;
		long lVar11;
		void *pvVar12;
		undefined8 *puVar13;
		Wardraft_Dev_CompactGunSelfTest_World_o *pWVar14;
		Wardraft_Network_Items_IItemTransport_o *transport;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		UnityEngine_Vector3_o local_02;
		UnityEngine_Vector3_o local_03;
		undefined1 auVar15 [16];

		__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass34_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			auVar15 = func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_World_TypeInfo);
			pWVar14 = auVar15._0_8_;
			Wardraft_Dev_CompactGunSelfTest_World.ctor(pWVar14,auVar15._8_8_);
			if (pWVar14 != null) {
				pWVar14.name = name;
				func_0x026009b8(&pWVar14.name,name);
				(pWVar14.origin).x = origin.x;
				(pWVar14.origin).y = origin.y;
				(pWVar14.origin).z = origin.z;
				ppvVar10 = &__this_00[1].monitor;
				*ppvVar10 = pWVar14;
				func_0x026009b8(ppvVar10,pWVar14);
				pvVar12 = *ppvVar10;
				pSVar3 = System_String.Concat("__CompactGunTest_",name);
				pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar4,pSVar3);
				if ((pUVar4 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(pUVar4), pvVar12 != (void *)0x0)) {
					puVar13 = (undefined8 *)((long)pvVar12 + 0x38);
					*puVar13 = pUVar5;
					func_0x026009b8(puVar13,pUVar5);
					if ((*ppvVar10 != (void *)0x0) && (pUVar5 = *(UnityEngine_Transform_o **)((long)*ppvVar10 + 0x38), pUVar5 != null)) {
						UnityEngine_Transform.set_position(pUVar5,origin);
						pUVar4 = UnityEngine_GameObject.CreatePrimitive(3);
						if (pUVar4 != null) {
							pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
							if ((*ppvVar10 != (void *)0x0) && (pUVar5 != null)) {
								pMVar8 = 0x0;
								UnityEngine_Transform.SetParent(pUVar5,*(UnityEngine_Transform_o **)((long)*ppvVar10 + 0x38),false);
								pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
								if (pUVar5 != null) {
									UnityEngine_Transform.set_localPosition(pUVar5,(UnityEngine_Vector3_o)ZEXT812(0xbf00000000000000));
									pUVar5 = UnityEngine_GameObject.get_transform(pUVar4);
									if (pUVar5 != null) {
										value.z = 20.0;
										value.x = 20.0;
										value.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar5,value);
										pWVar14 = *ppvVar10;
										if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar6 = Wardraft_Dev_CompactGunSelfTest.FakeHand(pWVar14,"RightHand",5, (UnityEngine_Vector3_o)ZEXT812(0x3f99999a3e99999a),pMVar8);
										if (pWVar14 != null) {
											pWVar14.right = pWVar6;
											func_0x026009b8(&pWVar14.right,pWVar6);
											pWVar14 = *ppvVar10;
											pWVar6 = Wardraft_Dev_CompactGunSelfTest.FakeHand(pWVar14,"LeftHand",4, (UnityEngine_Vector3_o)ZEXT812(0x3f99999abe99999a),pMVar8);
											if (pWVar14 != null) {
												pWVar14.left = pWVar6;
												func_0x026009b8(&pWVar14.left,pWVar6);
												if (this.server != null) {
													pvVar12 = *ppvVar10;
													pWVar7 = Wardraft_Dev_FakeItemServer.AddClient(this.server,actor);
													if (pvVar12 != (void *)0x0) {
														puVar13 = (undefined8 *)((long)pvVar12 + 0x18);
														*puVar13 = pWVar7;
														func_0x026009b8(puVar13,pWVar7);
														pvVar12 = *ppvVar10;
														if (pvVar12 != (void *)0x0) {
															transport = *(Wardraft_Network_Items_IItemTransport_o **) ((long)pvVar12 + 0x18);
															pSVar3 = System_String.Concat("CompactNet-",name);
															__this_01 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
															Wardraft_Network_Items_ItemNetwork.ctor(__this_01,transport,pSVar3);
															if (__this_01 != null) {
																(__this_01._WorldOrigin_k__BackingField).x = origin.x;
																(__this_01._WorldOrigin_k__BackingField).y = origin.y;
																(__this_01._WorldOrigin_k__BackingField).z = origin.z;
																*(undefined8 *)((long)pvVar12 + 0x20) = __this_01;
																func_0x026009b8((undefined8 *)((long)pvVar12 + 0x20),__this_01);
																pvVar12 = *ppvVar10;
																if ((pvVar12 != (void *)0x0) && (*(long *)((long)pvVar12 + 0x18) != 0)) {
																	*(undefined8 *)(*(long *)((long)pvVar12 + 0x18) + 0x20) = *(undefined8 *)((long)pvVar12 + 0x20);
																	func_0x026009b8();
																	if (*ppvVar10 != (void *)0x0) {
																		lVar11 = *(long *)((long)*ppvVar10 + 0x18);
																		__this_02 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
																		pMVar8 = 0x0;
																		System_Func<int,_bool,_object>.ctor(__this_02,__this_00, (longlong) Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass34_0_<MakeWorld>b__0__,null);
																		if (lVar11 != 0) {
																			puVar13 = (undefined8 *)(lVar11 + 0x30);
																			*puVar13 = __this_02;
																			func_0x026009b8(puVar13,__this_02);
																			Wardraft_Dev_CompactGunSelfTest.Spawn(*ppvVar10,path,0x1f, (UnityEngine_Vector3_o)(ZEXT412(0x3dcccccd) << 0x20), pMVar8);
																			local.z = 1.0;
																			local.x = 0.0;
																			local.y = 0.1;
																			Wardraft_Dev_CompactGunSelfTest.Spawn(*ppvVar10,path_00,0x20,local,pMVar8);
																			local_00.z = 1.0;
																			local_00.x = 0.3;
																			local_00.y = 0.1;
																			Wardraft_Dev_CompactGunSelfTest.Spawn(*ppvVar10,path_01,0x21,local_00,pMVar8);
																			Wardraft_Dev_CompactGunSelfTest.Spawn(*ppvVar10,path_02,0x22, (UnityEngine_Vector3_o)ZEXT812(0x3dcccccd3fc00000), pMVar8);
																			local_01.z = 1.0;
																			local_01.x = 1.5;
																			local_01.y = 0.1;
																			Wardraft_Dev_CompactGunSelfTest.Spawn(*ppvVar10,path_03,0x23,local_01,pMVar8);
																			local_02.z = 1.0;
																			local_02.x = 1.8;
																			local_02.y = 0.1;
																			Wardraft_Dev_CompactGunSelfTest.Spawn(*ppvVar10,path_04,0x24,local_02,pMVar8);
																			__this_03 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
																			if (__this_03 != null) {
																				pWVar14 = *ppvVar10;
																				iVar2 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_03,"Glock");
																				pUVar4 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_03,iVar2);
																				Wardraft_Dev_CompactGunSelfTest.SpawnPrefab(pWVar14,pUVar4,0x25, (UnityEngine_Vector3_o)ZEXT812(0x3dcccccd40400000), pMVar8);
																				pWVar14 = *ppvVar10;
																				iVar2 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_03,"GlockMag");
																				pUVar4 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_03,iVar2);
																				local_03.z = 1.0;
																				local_03.x = 3.0;
																				local_03.y = 0.1;
																				Wardraft_Dev_CompactGunSelfTest.SpawnPrefab(pWVar14,pUVar4,0x26,local_03,pMVar8);
																				pMVar8 = Method_System_Collections_Generic_List<CompactGunSelfTest_World>_Add__;
																				__this_04 = this.worlds;
																				if (__this_04 != null) {
																					pWVar14 = *ppvVar10;
																					pWVar9 = __this_04._items;
																					__this_04._version = __this_04._version + 1;
																					if (pWVar9 != null) {
																						uVar1 = __this_04._size;
																						if (uVar1 < (uint)pWVar9.Length) {
																							__this_04._size = uVar1 + 1;
																							pWVar9[(int)uVar1] = pWVar14;
																							func_0x026009b8(pWVar9.m_Items + (int)uVar1);
																						}
																						else {
																							System_Collections_Generic_List<object>.AddWithResize( __this_04,pWVar14, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar8 + 0x20) + 0xc0) + 0x70));
																						}
																						return *ppvVar10;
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

	private static HandGrabber FakeHand(CompactGunSelfTest.World w, string name, XRNode node, Vector3 local)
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
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_CompactGunSelfTest.HandNodeField;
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

	private static void Spawn(CompactGunSelfTest.World w, string path, int id, Vector3 local)
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Object_o *this;
		System_String_o *pSVar1;
		Il2CppObject *arg2;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_String_o *extraout_x1;
		System_String_o *arg0;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o position;
		int iStack_44;

		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,path);
		}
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
			this =  UnityEngine_Object.Instantiate<object>(0x0,position,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if (this != null) {
				arg0 = w.name;
				pSVar1 = UnityEngine_Object.get_name(this);
				if (pSVar1 != null) {
					pSVar1 = System_String.Replace(pSVar1,"(Clone)","");
					iStack_44 = id;
					arg2 = func_0x02600b74(int_TypeInfo,&iStack_44);
					pSVar1 = System_String.Format("{0}_{1}_{2}",arg0,pSVar1,arg2);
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

	private static void SpawnPrefab(CompactGunSelfTest.World w, GameObject prefab, int id, Vector3 local)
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
		int iStack_44;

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
			if (this != null) {
				arg0 = w.name;
				pSVar1 = UnityEngine_Object.get_name(this);
				if (pSVar1 != null) {
					pSVar1 = System_String.Replace(pSVar1,"(Clone)","");
					iStack_44 = id;
					arg2 = func_0x02600b74(int_TypeInfo,&iStack_44);
					pSVar1 = System_String.Format("{0}_{1}_{2}",arg0,pSVar1,arg2);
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

	private Transform Proxy(CompactGunSelfTest.World viewer, int actor, bool left)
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
		System_Collections_Generic_List_CompactGunSelfTest_World__o *__this_02;
		undefined4 uStack_64;
		System_ValueTuple_object__int__bool__o SStack_60;
		UnityEngine_Transform_o *pUStack_48;

		SStack_60.Item1 = 0x0;
		SStack_60.Item2 = 0;
		SStack_60.Item3 = false;
		SStack_60._13_3_ = 0;
		pUStack_48 = 0x0;
		pIVar3 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass38_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_0291714c;
		*(int *)&pIVar3[1].klass = actor;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,viewer,actor,left,  Method_System_ValueTuple<CompactGunSelfTest_World,_int,_bool>__ctor__);
		if (this.proxies == null) goto LAB_0291714c;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(this.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02917000;
		}
		else {
		LAB_02917000:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), viewer == null)) || (pUStack_48 == null)) goto LAB_0291714c;
			UnityEngine_Transform.SetParent(pUStack_48,viewer.root,true);
			if (this.proxies == null) goto LAB_0291714c;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(this.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = this.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<CompactGunSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass38_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_0291714c:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<CompactGunSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_0291714c;
			pUVar4 = 0x0;
			if (*(char *)((long)pIVar3[1].monitor + 0x28) != '\0') {
				pUVar4 = pUStack_48;
			}
		}
		return pUVar4;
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
		System_Collections_Generic_List_CompactGunSelfTest_World__o *__this_02;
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
		if (this.server != null) {
			Wardraft_Dev_FakeItemServer.Pump(this.server);
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.GetEnumerator(auStack_100, this.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_GetEnumerator__);
			uStack_c8 = auStack_100._8_8_;
			auStack_d0 = (undefined1  [8])auStack_100._0_8_;
			pIStack_b8 = pIStack_e8;
			pIStack_c0 = pIStack_f0;
			uStack_a8 = uStack_d8;
			pIStack_b0 = pIStack_e0;
			while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_MoveNext__), bVar2) {
				__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass39_0_TypeInfo);
				System_Object.ctor(__this_00);
				pIStack_f0 = pIStack_b0;
				auStack_100._8_8_ = pIStack_b8;
				auStack_100._0_8_ = pIStack_c0;
				__this_00[2].klass = pIStack_b0;
				__this_00[1].monitor = pIStack_b8;
				__this_00[1].klass = pIStack_c0;
				func_0x026009b8(__this_00 + 1,0);
				__this_02 = this.worlds;
				__this_01 =  func_0x02600c80(System_Predicate<CompactGunSelfTest_World>_TypeInfo);
				System_Predicate<object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_CompactGunSelfTest_<>c__DisplayClass39_0_<Update>b__0__, 0x0);
				pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<CompactGunSelfTest_World>_Find__);
				if (pIVar3 != null) {
					pIVar6 = __this_00[2].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pIVar6,null);
					if (!bVar2) {
						lVar1 = 0x40;
						if (((ulong)__this_00[1].monitor & 0x100000000) != 0) {
							lVar1 = 0x48;
						}
						__this_03 = *(UnityEngine_Component_o **)((long)&pIVar3.klass + lVar1);
						pIVar6 = __this_00[2].klass;
						pUVar4 = UnityEngine_Component.get_transform(__this_03);
						UVar13 = UnityEngine_Transform.get_position(pUVar4);
						pIVar5 = __this_00[1].klass;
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
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_Dispose__);
		}
		return;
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
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<CompactGunSelfTest_World>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CompactGunSelfTest_World>_MoveNext__);
				if (!bVar1) break;
				__this_00 = SStack_38._current[2].klass;
				deltaTime = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CompactGunSelfTest_World>_Dispose__);
		}
		return;
	}

	private static void Trigger(HandGrabber hand, float v)
	{
		Il2CppObject *value;
		MethodInfo *extraout_x1;
		System_Reflection_PropertyInfo_o *this;
		float fStack_24;

		if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo,method);
		}
		this = Wardraft_Dev_CompactGunSelfTest.TriggerProperty;
		fStack_24 = v;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (this != null) {
			System_Reflection_PropertyInfo.SetValue(this,hand,value);
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Pull>d__42))]
	private static IEnumerator Pull(HandGrabber hand)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Pull>d__42_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		return this;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Flick>d__43))]
	private static IEnumerator Flick(HandGrabber hand, int dir)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Flick>d__43_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(int *)&this[1].field_0x10 = dir;
		return this;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Grab>d__44))]
	private static IEnumerator Grab(HandGrabber hand, Grabbable g)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Grab>d__44_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(Wardraft_Interaction_Grabbable_o **)&this[1].field_0x10 = g;
		func_0x026009b8(&this[1].field_0x10,g);
		return this;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<GrabGun>d__45))]
	private IEnumerator GrabGun(CompactGunSelfTest.World w, int id)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<GrabGun>d__45_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(int *)&__this_00[1].field_0x10 = id;
		return __this_00;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Stroke>d__46))]
	private static IEnumerator Stroke(HandGrabber hand, Gun gun, float back)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Stroke>d__46_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Interaction_HandGrabber_o **)&this[1].field_0x10 = hand;
		func_0x026009b8(&this[1].field_0x10,hand);
		this[1].monitor = gun;
		func_0x026009b8(&this[1].monitor,gun);
		*(float *)&this[2].klass = back;
		return this;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Insert>d__47))]
	private static IEnumerator Insert(HandGrabber hand, Gun gun, Magazine mag, float wait = 0.35)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Insert>d__47_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		this[2].klass = gun;
		func_0x026009b8(this + 2,gun);
		*(Wardraft_Weapons_Magazine_o **)&this[1].field_0x10 = mag;
		func_0x026009b8(&this[1].field_0x10,mag);
		*(float *)&this[2].monitor = wait;
		return this;
	}

	private static float MuzzleClimb(Gun gun, HandGrabber hand)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		double dVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;

		if ((gun != null) && (pUVar1 = UnityEngine_Component.get_transform(gun), pUVar1 != null)) {
			UVar11 = UnityEngine_Transform.get_forward(pUVar1);
			fVar8 = UVar11.z;
			fVar10 = UVar11.y;
			fVar9 = UVar11.x;
			if ((hand != null) && (pUVar1 = UnityEngine_Component.get_transform(hand), pUVar1 != null)) {
				UVar11 = UnityEngine_Transform.get_right(pUVar1);
				fVar7 = UVar11.z;
				fVar5 = UVar11.y;
				fVar2 = UVar11.x;
				fVar3 = fVar7 * fVar7 + fVar2 * fVar2 + fVar5 * fVar5;
				if (UnityEngine_Mathf.Epsilon <= fVar3) {
					fVar6 = fVar8 * fVar7 + fVar9 * fVar2 + fVar10 * fVar5;
					fVar9 = fVar9 - (fVar2 * fVar6) / fVar3;
					fVar10 = fVar10 - (fVar5 * fVar6) / fVar3;
					fVar8 = fVar8 - (fVar7 * fVar6) / fVar3;
				}
				pUVar1 = UnityEngine_Component.get_transform(hand);
				if (pUVar1 != null) {
					UVar11 = UnityEngine_Transform.get_forward(pUVar1);
					fVar7 = UVar11.z;
					fVar5 = UVar11.y;
					fVar2 = UVar11.x;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar3 = SQRT((fVar8 * fVar8 + fVar9 * fVar9 + fVar10 * fVar10) * (fVar7 * fVar7 + fVar2 * fVar2 + fVar5 * fVar5));
					fVar6 = 0.0;
					if (1e-15 <= fVar3) {
						fVar3 = (fVar8 * fVar7 + fVar9 * fVar2 + fVar10 * fVar5) / fVar3;
						if (fVar3 < -1.0) {
							fVar3 = -1.0;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar4 = (double)FUN_05699c10((double)fVar3);
						fVar6 = (float)dVar4 * 57.29578;
					}
					return fVar6;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Test>d__49))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Test>d__49_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		Wardraft_Dev_CompactGunSelfTest_c *pWVar3;
		System_Text_StringBuilder_o *pSVar4;
		int iStack_24;

		pSVar4 = this.report;
		pSVar2 = "ALL PASSED";
		if (this.failures != 0) {
			iStack_24 = this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar4 != null) {
			System_Text_StringBuilder.AppendLine(pSVar4,pSVar2);
			pSVar4 = this.report;
			if (pSVar4 != null) {
				pSVar2 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CompactGunSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_CompactGunSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_CompactGunSelfTest_TypeInfo.static_fields,pSVar2);
				iVar1 = this.failures;
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Dev_CompactGunSelfTest_TypeInfo;
				Wardraft_Dev_CompactGunSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Dev_CompactGunSelfTest_TypeInfo;
				}
				pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_CompactGunSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void DataChecks()
	{
		System_Nullable_int__o *pSVar1;
		System_String_o **ppSVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		uint uVar6;
		float fVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		Wardraft_Combat_DeathScreenSettings_o *__this_01;
		System_Collections_Generic_HashSet_object__o *__this_02;
		System_String_o *pSVar11;
		Il2CppObject *pIVar12;
		UnityEngine_GameObject_o *pUVar13;
		Wardraft_Weapons_Gun_o *gun;
		System_Object_array *args;
		UnityEngine_Component_o *__this_03;
		System_String_o *b;
		System_String_o *pSVar14;
		Wardraft_Interaction_Grabbable_o *item;
		UnityEngine_Rigidbody_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		undefined8 uVar17;
		Il2CppObject *pIVar18;
		MethodInfo *pMVar19;
		ulong uVar20;
		long lVar21;
		ulong uVar22;
		System_Nullable_int__o SVar23;
		Il2CppClass *x;
		byte bVar24;
		UnityEngine_Object_o *pUVar25;
		long lVar26;
		Wardraft_Weapons_GunForegrip_o *pWVar27;
		Wardraft_Weapons_FireSelector_o *pWVar28;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar29;
		UnityEngine_Object_o *y;
		UnityEngine_AudioClip_array *pUVar30;
		uint uVar31;
		UnityEngine_AudioClip_o *pUVar32;
		Wardraft_Dev_CompactGunSelfTest_o *pWVar33;
		Wardraft_Dev_CompactGunSelfTest_o *pWVar34;
		Wardraft_Dev_CompactGunSelfTest_o *__this_04;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar35;
		ulong uVar36;
		System_String_o *key;
		float fVar37;
		float fVar38;
		double dVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		double dVar45;
		float fVar46;
		float fVar47;
		Wardraft_Dev_CompactGunSelfTest_o *pWStack_228;
		int iStack_1f8;
		int iStack_1f4;
		Il2CppObject *pIStack_1f0;
		Il2CppObject *pIStack_1e8;
		int iStack_1e0;
		float fStack_1dc;
		float fStack_1d8;
		int iStack_1d4;
		System_ValueTuple_float__object__bool__o SStack_1d0;
		undefined1 auStack_1b0 [8];
		Il2CppObject *pIStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		System_ValueTuple_float__object__bool__o SStack_190;
		System_ValueTuple_float__object__bool__o SStack_178;
		System_Nullable_int__o SStack_160;
		float fStack_158;
		int iStack_154;
		float fStack_150;
		float fStack_14c;
		undefined1 auStack_148 [16];
		Il2CppObject *pIStack_138;
		bool bStack_130;
		undefined7 uStack_12f;
		undefined1 auStack_120 [32];
		undefined1 auStack_100 [8];
		Il2CppObject *pIStack_f8;
		undefined8 uStack_f0;
		System_ValueTuple_float__object__bool__o SStack_e0;
		Wardraft_Weapons_GunData_o *pWStack_c8;
		System_ValueTuple_float__object__bool__o SStack_c0;

		pWStack_c8 = 0x0;
		if (this.report != null) {
			System_Text_StringBuilder.AppendLine(this.report,"1. Data");
			__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			__this_01 = Wardraft_Combat_DeathScreenSettings.Get();
			__this_02 =  func_0x02600c80(System_Collections_Generic_HashSet<AudioClip>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(__this_02, Method_System_Collections_Generic_HashSet<AudioClip>__ctor__);
			if ((__this_00 == null) || (pWVar29 = __this_00.items, pWVar29 == null)) goto LAB_02919a28;
			uVar6 = (uint)pWVar29.Length;
			if (0 < (int)uVar6) {
				uVar31 = 0;
				do {
					if (uVar6 <= uVar31) goto LAB_02919a2c;
					pWVar35 = pWVar29[(int)uVar31];
					if (pWVar35 == null) goto LAB_02919a28;
					pUVar25 = pWVar35.prefab;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar25,null);
					pUVar25 = 0x0;
					if (bVar3) {
						if (pWVar35.prefab == null) goto LAB_02919a28;
						pUVar25 =  UnityEngine_GameObject.GetComponent<object>(pWVar35.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar25,null);
					if (((bVar3) && (bVar3 = System_String.op_Inequality(pWVar35.key,"StoatA2"), bVar3)) && (bVar3 = System_String.op_Inequality(pWVar35.key,"WrenPDW"), bVar3)) {
						if ((pUVar25 == null) || (pUVar25[1].monitor == (void *)0x0)) goto LAB_02919a28;
						lVar26 = *(long *)((long)pUVar25[1].monitor + 0x98);
						if ((lVar26 != 0) && (0 < (int)*(ulong *)(lVar26 + 0x18))) {
							uVar36 = 0;
							uVar20 = *(ulong *)(lVar26 + 0x18) & 0xffffffff;
							do {
								if (uVar20 <= uVar36) goto LAB_02919a2c;
								if (__this_02 == null) goto LAB_02919a28;
								System_Collections_Generic_HashSet<object>.Add(__this_02,*(Il2CppObject **)(lVar26 + 0x20 + uVar36 * 8),  Method_System_Collections_Generic_HashSet<AudioClip>_Add__);
								uVar20 = (ulong)*(uint *)(lVar26 + 0x18);
								uVar36 = uVar36 + 1;
							} while ((long)uVar36 < (long)(int)*(uint *)(lVar26 + 0x18));
						}
					}
					uVar6 = (uint)pWVar29.Length;
					uVar31 = uVar31 + 1;
				} while ((int)uVar31 < (int)uVar6);
			}
			lVar26 = func_0x02600adc(System_ValueTuple<string,_float,_int,_int,_float,_float,_int,_ValueTuple<float,_string,_bool>>___TypeInfo,2);
			SStack_e0._0_8_ = 0x0;
			SStack_e0.Item2 = 0x0;
			SStack_e0._16_8_ = 0;
			System_ValueTuple<float,_object,_bool>.ctor(&SStack_e0,0.95,"18C",false, Method_System_ValueTuple<float,_string,_bool>__ctor__);
			uStack_f0._0_1_ = false;
			uStack_f0._1_7_ = 0;
			auStack_120._24_4_ = 0.0;
			auStack_120._28_4_ = 0.0;
			auStack_120._16_4_ = 0.0;
			auStack_120._20_4_ = 0.0;
			pIStack_f8 = 0x0;
			auStack_100 = (undefined1  [8])0x0;
			auStack_120._8_4_ = 0.0;
			auStack_120._12_4_ = 0;
			auStack_120[0] = false;
			auStack_120._1_3_ = 0;
			auStack_120._4_4_ = 0;
			pIStack_1a8 = SStack_e0.Item2;
			auStack_1b0 = (undefined1  [8])SStack_e0._0_8_;
			uStack_1a0 = SStack_e0._16_8_;
			System_ValueTuple<object,_float,_int,_int,_float,_float,_int,_ValueTuple<float,_object,_bool>>.ctor(auStack_120,"StoatA2",1100.0,0x21,0x13,17.0,28.0,0x32, auStack_1b0,  Method_System_ValueTuple<string,_float,_int,_int,_float,_float,_int,_ValueTuple<float,_string,_bool>>__ctor__);
			if (lVar26 == 0) goto LAB_02919a28;
			fStack_158 = (float)auStack_120._8_4_;
			iStack_154 = auStack_120._12_4_;
			SStack_160.hasValue = (bool)auStack_120[0];
			SStack_160._1_3_ = auStack_120._1_3_;
			SStack_160.value = auStack_120._4_4_;
			auStack_148._0_8_ = auStack_120._24_8_;
			fStack_150 = (float)auStack_120._16_4_;
			fStack_14c = (float)auStack_120._20_4_;
			pIStack_138 = pIStack_f8;
			auStack_148._8_8_ = auStack_100;
			bStack_130 = uStack_f0._0_1_;
			uStack_12f = uStack_f0._1_7_;
			if (*(int *)(lVar26 + 0x18) == 0) {
		LAB_02919a2c:
				ThrowIndexOutOfRangeException();
			}
			*(undefined8 *)(lVar26 + 0x50) = uStack_f0;
			*(undefined8 *)(lVar26 + 0x38) = auStack_120._24_8_;
			*(undefined8 *)(lVar26 + 0x30) = auStack_120._16_8_;
			*(Il2CppObject **)(lVar26 + 0x48) = pIStack_f8;
			*(undefined1 (*) [8])(lVar26 + 0x40) = auStack_100;
			pSVar1 = (lVar26 + 0x20);
			*(undefined8 *)(lVar26 + 0x28) = auStack_120._8_8_;
			pSVar1.hasValue = (bool)auStack_120[0];
			*(undefined3 *)&pSVar1.field_0x1 = auStack_120._1_3_;
			pSVar1.value = auStack_120._4_4_;
			func_0x026009b8(lVar26 + 0x20,0);
			SStack_178.Item1 = 0.0;
			SStack_178._4_4_ = 0;
			SStack_178.Item2 = 0x0;
			SStack_178.Item3 = false;
			SStack_178._17_7_ = 0;
			System_ValueTuple<float,_object,_bool>.ctor(&SStack_178,1.9,"PD7",true, Method_System_ValueTuple<float,_string,_bool>__ctor__);
			SStack_c0.Item3 = SStack_178.Item3;
			SStack_c0._17_7_ = SStack_178._17_7_;
			uStack_198._0_4_ = 0.0;
			uStack_198._4_4_ = 0;
			uStack_1a0._0_4_ = 0;
			uStack_1a0._4_4_ = 0.0;
			SStack_190.Item2 = 0x0;
			SStack_190.Item1 = 0.0;
			SStack_190._4_4_ = 0;
			pIStack_1a8 = 0x0;
			auStack_1b0 = (undefined1  [8])0x0;
			SStack_c0.Item2 = SStack_178.Item2;
			SStack_c0.Item1 = SStack_178.Item1;
			SStack_c0._4_4_ = SStack_178._4_4_;
			pIVar18 = 0x13;
			SStack_190.Item3 = false;
			SStack_190._17_7_ = 0;
			System_ValueTuple<object,_float,_int,_int,_float,_float,_int,_ValueTuple<float,_object,_bool>>.ctor(auStack_1b0,"WrenPDW",900.0,0x20,0x13,17.0,27.0,0x3c, &SStack_c0,  Method_System_ValueTuple<string,_float,_int,_int,_float,_float,_int,_ValueTuple<float,_string,_bool>>__ctor__);
			SStack_1d0.Item3 = SStack_190.Item3;
			SStack_1d0._17_7_ = SStack_190._17_7_;
			fStack_1d8 = (float)uStack_198;
			iStack_1d4 = uStack_198._4_4_;
			iStack_1e0 = (int)uStack_1a0;
			fStack_1dc = uStack_1a0._4_4_;
			SStack_1d0.Item2 = SStack_190.Item2;
			SStack_1d0.Item1 = SStack_190.Item1;
			SStack_1d0._4_4_ = SStack_190._4_4_;
			pIStack_1e8 = pIStack_1a8;
			pIStack_1f0 = auStack_1b0;
			if (*(uint *)(lVar26 + 0x18) < 2) goto LAB_02919a2c;
			*(undefined8 *)(lVar26 + 0x88) = SStack_190._16_8_;
			*(Il2CppObject **)(lVar26 + 0x80) = SStack_190.Item2;
			*(undefined8 *)(lVar26 + 0x78) = SStack_190._0_8_;
			*(undefined8 *)(lVar26 + 0x70) = uStack_198;
			*(undefined8 *)(lVar26 + 0x68) = uStack_1a0;
			*(Il2CppObject **)(lVar26 + 0x60) = pIStack_1a8;
			*(undefined1 (*) [8])(lVar26 + 0x58) = auStack_1b0;
			func_0x026009b8(lVar26 + 0x58,0);
			if (0 < (int)*(ulong *)(lVar26 + 0x18)) {
				uVar36 = 0;
				pWVar33 = 0x0;
				uVar20 = *(ulong *)(lVar26 + 0x18) & 0xffffffff;
				pWStack_228 = 0x0;
				do {
					if (uVar20 <= uVar36) goto LAB_02919a2c;
					lVar21 = lVar26 + uVar36 * 0x38;
					iVar10 = *(int *)(lVar21 + 0x2c);
					iVar9 = *(int *)(lVar21 + 0x30);
					key = *(System_String_o **)(lVar21 + 0x20);
					fVar43 = *(float *)(lVar21 + 0x28);
					fVar42 = *(float *)(lVar21 + 0x34);
					fVar46 = *(float *)(lVar21 + 0x38);
					fVar38 = *(float *)(lVar21 + 0x3c);
					fVar47 = *(float *)(lVar21 + 0x40);
					pSVar14 = *(System_String_o **)(lVar21 + 0x48);
					uVar17 = *(undefined8 *)(lVar21 + 0x50);
					uVar6 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,key);
					pSVar11 = System_String.Concat(key,"Mag");
					fVar7 = (float)Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,pSVar11);
					if (-1 < (int)uVar6) {
						pWVar33 = this;
					}
					if ((int)(uVar6 | (uint)fVar7) < 0) {
						bVar3 = false;
						pWVar34 = this;
					}
					else {
						pWVar34 = pWVar33;
						if (fVar7 == (float)(uVar6 + 1)) {
							iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,"Grenade");
							bVar3 = iVar8 <= (int)uVar6;
						}
						else {
							bVar3 = false;
						}
					}
					auStack_120._0_4_ = uVar6;
					pIVar12 = func_0x02600b74(int_TypeInfo,auStack_120);
					auStack_1b0._0_4_ = fVar7;
					pIVar18 = func_0x02600b74(int_TypeInfo,auStack_1b0);
					pSVar11 = System_String.Format("{0}: gun + mag in the item library, added at the END ({1}, {2})",key,pIVar12,pIVar18);
					if (pWVar34 == null) goto LAB_02919a28;
					Wardraft_Dev_CompactGunSelfTest.Check(pWVar34,bVar3,pSVar11,pIVar18);
					if (-1 < (int)uVar6) {
						pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,uVar6);
						if ((pUVar13 == null) || (gun =  UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<Gun>__), gun == null)) goto LAB_02919a28;
						pWStack_c8 = gun.data;
						func_0x026009b8(&pWStack_c8);
						if (pWStack_c8 == null) goto LAB_02919a28;
						if (pWStack_c8.fireMode == 1) {
							fVar44 = pWStack_c8.roundsPerMinute;
							fVar37 = ABS(fVar44);
							fVar40 = ABS(fVar43);
							if (fVar37 <= fVar40) {
								fVar37 = fVar40;
							}
							fVar41 = UnityEngine_Mathf.Epsilon * 8.0;
							fVar40 = fVar37 * 1e-06;
							if (fVar37 * 1e-06 <= fVar41) {
								fVar40 = fVar41;
							}
							bVar3 = ABS(fVar43 - fVar44) < fVar40;
							if (pWStack_c8 == null) goto LAB_02919a28;
						}
						else {
							bVar3 = false;
						}
						auStack_120._0_4_ = pWStack_c8.roundsPerMinute;
						pIVar18 = func_0x02600b74(float_TypeInfo,auStack_120);
						pMVar19 = 0x0;
						pSVar11 = System_String.Format("{0}: full auto, {1:F0} rpm",key,pIVar18);
						if (this == null) goto LAB_02919a28;
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar11,pMVar19);
						if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar43 = fVar42 + -1.0;
						iVar8 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,1,fVar43);
						fVar42 = fVar42 + fVar46;
						pWVar34 = this;
						if (iVar8 != iVar10) {
							pWVar34 = pWStack_228;
						}
						if (iVar8 != iVar10) {
		LAB_02918a60:
							bVar3 = false;
							__this_04 = this;
						}
						else {
							if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar8 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,1,fVar46 + 10.0);
							if (iVar8 != iVar9) goto LAB_02918a60;
							if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar44 = fVar42 * 0.5;
							iVar8 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,1,fVar44);
							bVar3 = false;
							__this_04 = pWVar34;
							if (iVar8 < iVar10) {
								if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar8 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,1,fVar44);
								if (iVar9 < iVar8) {
									if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar9 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,1,0,fVar46 + 30.0);
									if (iVar9 < 100) {
										bVar3 = false;
									}
									else {
										if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar9 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,7,5.0);
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										dVar45 = (double)((float)iVar10 * 0.75);
										dVar39 = (double)func_0x05699b50(dVar45,auStack_120);
										if (0.0 <= (float)iVar10 * 0.75) {
											if (dVar39 == 0.5) {
												dVar39 = 1.0;
												goto LAB_0291988c;
											}
											SVar23 = (System_Nullable_int__o)(long)(dVar45 + 0.5);
										}
										else if (dVar39 == -0.5) {
											dVar39 = -1.0;
		LAB_0291988c:
											SVar23 = (System_Nullable_int__o)auStack_120._0_8_;
											if (((long)(double)auStack_120._0_8_ & 1U) != 0) {
												SVar23 = (System_Nullable_int__o)((double)auStack_120._0_8_ + dVar39);
											}
										}
										else {
											SVar23 = (System_Nullable_int__o)(long)(dVar45 + -0.5);
										}
										iVar10 = -0x80000000;
										if ((double)SVar23 != INFINITY) {
											iVar10 = (int)(double)SVar23;
										}
										bVar3 = iVar9 == iVar10;
									}
								}
								else {
									bVar3 = false;
								}
							}
						}
						args = func_0x02600adc(object___TypeInfo,8);
						if (args == null) goto LAB_02919a28;
						if ((key != null) && (lVar21 = func_0x02600b70(key,(((args.obj).klass)._1).element_class), lVar21 == 0)) {
		LAB_02919a30:
							uVar17 = func_0x02600cac();
							FUN_02600b5c(uVar17,0);
						}
						if ((int)args.Length == 0) goto LAB_02919a2c;
						args[0] = key;
						func_0x026009b8(args.m_Items,key);
						if ((Wardraft_Dev_CompactGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar10 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,1,fVar43);
						auStack_120._0_4_ = iVar10;
						pIVar18 = func_0x02600b74(int_TypeInfo,auStack_120);
						if ((pIVar18 != null) && (lVar21 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar21 == 0)) goto LAB_02919a30;
						if ((uint)args.Length < 2) goto LAB_02919a2c;
						args[1] = pIVar18;
						func_0x026009b8(args.m_Items + 1,pIVar18);
						fVar42 = fVar42 * 0.5;
						fVar43 = (float)Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,1,fVar42);
						auStack_1b0._0_4_ = fVar43;
						pIVar18 = func_0x02600b74(int_TypeInfo,auStack_1b0);
						if ((pIVar18 != null) && (lVar21 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar21 == 0)) goto LAB_02919a30;
						if ((uint)args.Length < 3) goto LAB_02919a2c;
						args[2] = pIVar18;
						func_0x026009b8(args.m_Items + 2,pIVar18);
						SStack_c0.Item1 = fVar42;
						pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_c0);
						if ((pIVar18 != null) && (lVar21 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar21 == 0)) goto LAB_02919a30;
						if ((uint)args.Length < 4) goto LAB_02919a2c;
						args[3] = pIVar18;
						func_0x026009b8(args.m_Items + 3,pIVar18);
						fVar42 = (float)Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,1,fVar46 + 10.0);
						SStack_e0.Item1 = fVar42;
						pIVar18 = func_0x02600b74(int_TypeInfo,&SStack_e0);
						if ((pIVar18 != null) && (lVar21 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar21 == 0)) goto LAB_02919a30;
						if ((uint)args.Length < 5) goto LAB_02919a2c;
						args[4] = pIVar18;
						func_0x026009b8(args.m_Items + 4,pIVar18);
						SStack_178.Item1 = fVar46;
						pIVar18 = func_0x02600b74(float_TypeInfo,&SStack_178);
						if ((pIVar18 != null) && (lVar21 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar21 == 0)) goto LAB_02919a30;
						if ((uint)args.Length < 6) goto LAB_02919a2c;
						args[5] = pIVar18;
						func_0x026009b8(args.m_Items + 5,pIVar18);
						iStack_1f4 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,1,0,fVar46 + 30.0);
						pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_1f4);
						if ((pIVar18 != null) && (lVar21 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar21 == 0)) goto LAB_02919a30;
						if ((uint)args.Length < 7) goto LAB_02919a2c;
						args[6] = pIVar18;
						func_0x026009b8(args.m_Items + 6,pIVar18);
						pMVar19 = 0x0;
						iStack_1f8 = Wardraft_Combat_WeaponDamage.Compute(pWStack_c8,0,7,5.0);
						pIVar18 = func_0x02600b74(int_TypeInfo,&iStack_1f8);
						if ((pIVar18 != null) && (lVar21 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar21 == 0)) goto LAB_02919a30;
						if ((uint)args.Length < 8) goto LAB_02919a2c;
						args[7] = pIVar18;
						func_0x026009b8(args.m_Items + 7,pIVar18);
						pSVar11 = System_String.Format("{0}: Siege {1} -> {2} ({3:F0} m) -> {4} (>{5:F0} m); head {6}; hand {7}",args);
						if (__this_04 == null) goto LAB_02919a28;
						Wardraft_Dev_CompactGunSelfTest.Check(__this_04,bVar3,pSVar11,pMVar19);
						pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,(int)fVar7);
						if ((pUVar13 == null) || (__this_03 =  UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<Magazine>__), __this_03 == null)) goto LAB_02919a28;
						fVar7 = *(float *)&__this_03[1].m_CachedPtr;
						if (fVar7 == fVar38) {
							if (gun.magazineWell == null) goto LAB_02919a28;
							pUVar25 = __this_03[1].monitor;
							y = gun.magazineWell.acceptedType;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar25,y);
							fVar7 = *(float *)&__this_03[1].m_CachedPtr;
						}
						else {
							bVar3 = false;
						}
						auStack_1b0._0_4_ = fVar7;
						pIVar18 = func_0x02600b74(int_TypeInfo,auStack_1b0);
						pMVar19 = 0x0;
						pSVar11 = System_String.Format("{0}: {1}-round mag fits its well",key,pIVar18);
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar11,pMVar19);
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(gun);
						b = System_String.Concat(key,"Mag");
						bVar3 = System_String.op_Equality(pSVar11,b);
						pSVar11 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(gun);
						pMVar19 = 0x0;
						pSVar11 = System_String.Concat(key,": the ammo pouch hands out ",pSVar11);
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar11,pMVar19);
						if ((pWStack_c8 == null) || (pSVar11 = UnityEngine_Object.get_name(pWStack_c8), __this_01 == null)) goto LAB_02919a28;
						pSVar11 = Wardraft_Combat_DeathScreenSettings.GunDisplayName(__this_01,pSVar11);
						bVar3 = System_String.op_Equality(pSVar11,pSVar14);
						if (pWStack_c8 == null) goto LAB_02919a28;
						pSVar14 = UnityEngine_Object.get_name(pWStack_c8);
						pSVar11 = Wardraft_Combat_DeathScreenSettings.GunDisplayName(__this_01,pSVar14);
						pSVar14 = "'";
						pSVar11 = System_String.Concat(key,": kill / death text name '",pSVar11,"'");
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar11,pSVar14);
						item =  UnityEngine_Component.GetComponent<object>(gun,  Method_UnityEngine_Component_GetComponent<Grabbable>__);
						Wardraft_Holster_StowLayout.Measure(auStack_120,item);
						pSVar14 = "{0}: back slot style {1} ({2:F0} cm long)";
						uVar6 = (uint)pIStack_f8._0_1_;
						ppSVar2 = &"pistol, like the Glock";
						if (((ulong)pIStack_f8 & 1) != 0) {
							ppSVar2 = &"slung (rifle)";
						}
						pSVar11 = *ppSVar2;
						auStack_120._0_4_ = ((float)auStack_120._20_4_ + (float)auStack_120._20_4_) * 100.0;
						pIVar18 = func_0x02600b74(float_TypeInfo,auStack_120);
						pSVar14 = System_String.Format(pSVar14,key,pSVar11,pIVar18);
						Wardraft_Dev_CompactGunSelfTest.Check(this,((uint)uVar17 & 1 ^ uVar6 & 1) != 1,pSVar14,pIVar18);
						pUVar15 =  UnityEngine_Component.GetComponent<object>(gun,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
						if (pUVar15 == null) goto LAB_02919a28;
						fVar38 = UnityEngine_Rigidbody.get_mass(pUVar15);
						fVar42 = ABS(fVar47);
						fVar7 = ABS(fVar38);
						if (ABS(fVar38) <= fVar42) {
							fVar7 = fVar42;
						}
						fVar42 = UnityEngine_Mathf.Epsilon;
						pUVar15 =  UnityEngine_Component.GetComponent<object>(gun,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
						if (pUVar15 == null) goto LAB_02919a28;
						fVar42 = fVar42 * 8.0;
						fVar43 = fVar7 * 1e-06;
						if (fVar7 * 1e-06 <= fVar42) {
							fVar43 = fVar42;
						}
						fVar7 = UnityEngine_Rigidbody.get_mass(pUVar15);
						auStack_1b0._0_4_ = fVar7;
						pIVar18 = func_0x02600b74(float_TypeInfo,auStack_1b0);
						pMVar19 = 0x0;
						pSVar14 = System_String.Format("{0}: mass {1} kg (throw distance)",key,pIVar18);
						Wardraft_Dev_CompactGunSelfTest.Check(this,ABS(fVar47 - fVar38) < fVar43,pSVar14,pMVar19);
						if (pWStack_c8 == null) goto LAB_02919a28;
						if ((pWStack_c8.shotSounds == null) || ((int)pWStack_c8.shotSounds.Length < 3)) {
							bVar3 = false;
						}
						else {
							pUVar32 = pWStack_c8.tailSound;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar32,null);
							if (pWStack_c8 == null) goto LAB_02919a28;
						}
						pUVar30 = pWStack_c8.shotSounds;
						if (pUVar30 == null) goto LAB_02919a28;
						if (0 < (int)pUVar30.Length) {
							uVar20 = 0;
							uVar22 = pUVar30.Length & 0xffffffff;
							do {
								if (uVar22 <= uVar20) goto LAB_02919a2c;
								pUVar32 = pUVar30[uVar20];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Equality(pUVar32,null);
								if (bVar4) {
		LAB_029191f0:
									bVar3 = false;
								}
								else {
									if (__this_02 == null) goto LAB_02919a28;
									bVar4 = System_Collections_Generic_HashSet<object>.Contains(__this_02,pUVar32,  Method_System_Collections_Generic_HashSet<AudioClip>_Contains__);
									if (bVar4) goto LAB_029191f0;
								}
								uVar6 = (uint)pUVar30.Length;
								uVar22 = (ulong)uVar6;
								uVar20 = uVar20 + 1;
							} while ((long)uVar20 < (long)(int)uVar6);
						}
						if ((pWStack_c8 == null) || (pWStack_c8.shotSounds == null)) goto LAB_02919a28;
						auStack_120._0_4_ = (int)pWStack_c8.shotSounds.Length;
						pIVar18 = func_0x02600b74(int_TypeInfo,auStack_120);
						pMVar19 = 0x0;
						pSVar14 = System_String.Format("{0}: its own shot clips ({1} + tail), none shared with another gun",key,pIVar18);
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar14,pMVar19);
						pUVar25 =  UnityEngine_Component.GetComponentInChildren<object>(gun,true,  Method_UnityEngine_Component_GetComponentInChildren<OpticZero>__);
						pUVar16 = UnityEngine_Component.get_transform(gun);
						if (pUVar16 == null) goto LAB_02919a28;
						pUVar16 = UnityEngine_Transform.Find(pUVar16,"SightRear");
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar16,null);
						if (bVar3) {
							pUVar16 = UnityEngine_Component.get_transform(gun);
							if (pUVar16 == null) goto LAB_02919a28;
							pUVar16 = UnityEngine_Transform.Find(pUVar16,"SightFront");
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar16,null);
						}
						else {
							bVar3 = false;
						}
						bVar4 = System_String.op_Equality(key,"StoatA2");
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar5 = UnityEngine_Object.op_Equality(pUVar25,null);
						if (bVar4) {
							pSVar14 = System_String.Concat(key,": plain iron sights (SightRear / SightFront), no red dot");
							Wardraft_Dev_CompactGunSelfTest.Check(this,(bool)(bVar5 & bVar3),pSVar14,pMVar19);
							bVar3 = UnityEngine_Object.op_Inequality(gun.foregrip,null);
							if (bVar3) {
								if (gun.foregrip == null) goto LAB_02919a28;
								bVar24 = gun.foregrip.steersAim ^ 1;
							}
							else {
								bVar24 = 0;
							}
							pSVar14 = System_String.Concat(key,": two-handed cup grip (support hand steadies, doesn't steer)");
							bVar3 = bVar24 != 0;
						}
						else {
							if (bVar5) {
								pUVar16 = UnityEngine_Component.get_transform(gun);
								if (pUVar16 == null) goto LAB_02919a28;
								pUVar16 = UnityEngine_Transform.Find(pUVar16,"OpticLens");
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar4 = UnityEngine_Object.op_Equality(pUVar16,null);
							}
							else {
								bVar4 = false;
							}
							pSVar14 = System_String.Concat(key,": iron sights (SightRear / SightFront), no red dot");
							Wardraft_Dev_CompactGunSelfTest.Check(this,(bool)(bVar4 & bVar3),pSVar14,pMVar19);
							pWVar27 = gun.foregrip;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pWVar27,null);
							if (bVar3) {
								pWVar27 = gun.foregrip;
								if (pWVar27 == null) goto LAB_02919a28;
								if (pWVar27.steersAim == false) goto LAB_0291956c;
								pSVar14 = UnityEngine_Object.get_name(pWVar27);
								bVar3 = System_String.op_Equality(pSVar14,"Foregrip");
								if (bVar3) {
									if ((gun.foregrip == null) || (pUVar16 = UnityEngine_Component.get_transform(gun.foregrip), pUVar16 == null)) goto LAB_02919a28;
									pUVar16 = UnityEngine_Transform.Find(pUVar16,"VerticalGrip");
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Inequality(pUVar16,null);
								}
								else {
									bVar3 = false;
								}
							}
							else {
		LAB_0291956c:
								bVar3 = false;
							}
							pSVar14 = System_String.Concat(key,": vertical front grip (support hand, aims the gun)");
							if (this == null) goto LAB_02919a28;
						}
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar14,pMVar19);
						pWVar28 = gun.selector;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar28,null);
						if (bVar3) {
							if (gun.selector == null) goto LAB_02919a28;
							iVar10 = Wardraft_Weapons_FireSelector.get_Count(gun.selector);
							bVar3 = 1 < iVar10;
						}
						else {
							bVar3 = false;
						}
						pSVar14 = "{0}: has a fire selector ({1} positions; starts on Auto: checked in part 2)";
						pWVar28 = gun.selector;
						SVar23.hasValue = false;
						SVar23._1_3_ = 0;
						SVar23.value = 0;
						if (pWVar28 != null) {
							if (pWVar28 == null) goto LAB_02919a28;
							iVar10 = Wardraft_Weapons_FireSelector.get_Count(pWVar28);
							auStack_120[0] = false;
							auStack_120._1_3_ = 0;
							auStack_120._4_4_ = 0;
							System_Nullable<int>.ctor(auStack_120,iVar10, Method_System_Nullable<int>__ctor__);
							SVar23 = (System_Nullable_int__o)auStack_120._0_8_;
						}
						auStack_120._0_8_ = SVar23;
						pIVar12 = func_0x02600b74(System_Nullable<int>_TypeInfo,auStack_120);
						pIVar18 = 0x0;
						pSVar14 = System_String.Format(pSVar14,key,pIVar12);
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar14,pIVar18);
						pUVar25 =  UnityEngine_Component.GetComponent<object>(gun,  Method_UnityEngine_Component_GetComponent<NetworkedGun>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar25,null);
						if (bVar3) {
							pUVar25 =  UnityEngine_Component.GetComponent<object>(gun,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar25,null);
							if (!bVar3) goto LAB_0291976c;
							pUVar25 =  UnityEngine_Component.GetComponent<object>(__this_03,  Method_UnityEngine_Component_GetComponent<NetworkedMagazine>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar25,null);
						}
						else {
		LAB_0291976c:
							bVar3 = false;
						}
						pSVar14 = System_String.Concat(key,": networked gun + mag components");
						if (this == null) goto LAB_02919a28;
						Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,pSVar14,pIVar18);
						pWStack_228 = pWVar34;
					}
					uVar20 = (ulong)*(uint *)(lVar26 + 0x18);
					uVar36 = uVar36 + 1;
				} while ((long)uVar36 < (long)(int)*(uint *)(lVar26 + 0x18));
			}
			iVar10 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_00,"Glock");
			pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,iVar10);
			if ((pUVar13 == null) || (pIVar12 = UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar12 == null)) goto LAB_02919a28;
			x = pIVar12[5].klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				if (x == null) goto LAB_02919a28;
				if (*(char *)((long)&(x._1).this_arg.data + 4) == '\0') {
					pUVar25 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar25,null);
					if (bVar3) {
						pIVar12 = UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<HandGrabPoint>__);
						if (pIVar12 == null) goto LAB_02919a28;
						bVar3 = *(char *)((long)&pIVar12[4].klass + 4) != '\0';
					}
					else {
						bVar3 = false;
					}
					if (this == null) goto LAB_02919a28;
					goto LAB_02919970;
				}
			}
			bVar3 = false;
			if (this != null) {
		LAB_02919970:
				Wardraft_Dev_CompactGunSelfTest.Check(this,bVar3,"Glock: two-handed cup grip (own right + left support poses), steadies only",pIVar18);
				return;
			}
		}
		LAB_02919a28:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Handling>d__52))]
	private IEnumerator Handling(CompactGunSelfTest.World w, int id, int mag1, int mag2, float rack, float rpm, int cap, bool twoHanded)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Handling>d__52_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(int *)&__this_00[1].field_0x10 = id;
		*(int *)&__this_00[2].monitor = mag1;
		*(int *)&__this_00[3].field_0x10 = mag2;
		*(float *)((long)&__this_00[2].monitor + 4) = rack;
		*(float *)&__this_00[3].monitor = rpm;
		*(int *)&__this_00[2].field_0x10 = cap;
		*(bool *)((long)&__this_00[3].monitor + 4) = twoHanded;
		return __this_00;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<GlockCup>d__53))]
	private IEnumerator GlockCup(CompactGunSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<GlockCup>d__53_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_CompactGunSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		return __this_00;
	}

	[IteratorStateMachine(typeof(CompactGunSelfTest.<Network>d__54))]
	private IEnumerator Network(CompactGunSelfTest.World A)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CompactGunSelfTest_<Network>d__54_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_CompactGunSelfTest_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_CompactGunSelfTest_World__o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CompactGunSelfTest_World>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<CompactGunSelfTest_World>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>_TypeInfo);
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<ValueTuple<CompactGunSelfTest_World,_int,_bool>,_Transform>__ctor__);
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
		Wardraft_Dev_CompactGunSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_CompactGunSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_CompactGunSelfTest_TypeInfo.static_fields;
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
	internal static int <DataChecks>g__B|51_0(float m, int bone = 1, ref CompactGunSelfTest.<>c__DisplayClass51_0 )
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_GunData_o *gun;
		Wardraft_Combat_DamageProfile_o *this;
		Wardraft_Combat_DamageProfile_GunEntry_o *e;
		MethodInfo *method;
		MethodInfo *method_00;
		double dVar3;
		float fVar4;
		double dVar5;
		double dStack_48;

		gun = *param_3;
		method_00 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar1) {
			return 0;
		}
		this = Wardraft_Combat_DamageProfile.get_Active();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			if (this == null) goto LAB_02be6f20;
			e = Wardraft_Combat_DamageProfile.Find(this,gun,method);
			if (e == null) goto LAB_02be6dd0;
			iVar2 = 1;
			if (param_2 - 2U < 6) {
				iVar2 = 2;
			}
			iVar2 = Wardraft_Combat_DamageProfile.DamageOf(this,e,iVar2,param_1,method_00);
			if (gun == null) goto LAB_02be6f20;
		}
		else {
		LAB_02be6dd0:
			bVar1 = Wardraft_Combat_PlayerHitboxes.IsHand(param_2);
			if (gun == null) {
		LAB_02be6f20:
				ThrowNullReferenceException();
			}
			iVar2 = Wardraft_Weapons_GunData.DamageAt(gun,false,bVar1,param_1);
		}
		fVar4 = gun.damageMultiplier;
		if (fVar4 <= 0.0) {
			return iVar2;
		}
		if (ABS(fVar4 + -1.0) <= 0.0001) {
			return iVar2;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)(fVar4 * (float)iVar2);
		dVar3 = (double)func_0x05699b50(dVar5,&dStack_48);
		if (0.0 <= fVar4 * (float)iVar2) {
			if (dVar3 != 0.5) {
				dStack_48 = (double)(long)(dVar5 + 0.5);
				goto LAB_02be6ee8;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_48 = (double)(long)(dVar5 + -0.5);
				goto LAB_02be6ee8;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_48 & 1U) != 0) {
			dStack_48 = dStack_48 + dVar3;
		}
		LAB_02be6ee8:
		iVar2 = -0x80000000;
		if (dStack_48 != INFINITY) {
			iVar2 = (int)dStack_48;
		}
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		return iVar2;
	}

	[CompilerGenerated]
	internal static int <DataChecks>g__H|51_1(float m, ref CompactGunSelfTest.<>c__DisplayClass51_0 )
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_GunData_o *gun;
		Wardraft_Combat_DamageProfile_o *this;
		Wardraft_Combat_DamageProfile_GunEntry_o *e;
		MethodInfo *method;
		MethodInfo *method_00;
		double dVar3;
		float fVar4;
		double dVar5;
		double dStack_48;

		gun = *param_2;
		method_00 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar1) {
			return 0;
		}
		this = Wardraft_Combat_DamageProfile.get_Active();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar1) {
			if (this == null) goto LAB_02be6f20;
			e = Wardraft_Combat_DamageProfile.Find(this,gun,method);
			if (e == null) goto LAB_02be6dd0;
			iVar2 = Wardraft_Combat_DamageProfile.DamageOf(this,e,0,param_1,method_00);
			if (gun == null) goto LAB_02be6f20;
		}
		else {
		LAB_02be6dd0:
			bVar1 = Wardraft_Combat_PlayerHitboxes.IsHand(0);
			if (gun == null) {
		LAB_02be6f20:
				ThrowNullReferenceException();
			}
			iVar2 = Wardraft_Weapons_GunData.DamageAt(gun,true,bVar1,param_1);
		}
		fVar4 = gun.damageMultiplier;
		if (fVar4 <= 0.0) {
			return iVar2;
		}
		if (ABS(fVar4 + -1.0) <= 0.0001) {
			return iVar2;
		}
		if (99 < iVar2) {
			return iVar2;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)(fVar4 * (float)iVar2);
		dVar3 = (double)func_0x05699b50(dVar5,&dStack_48);
		if (0.0 <= fVar4 * (float)iVar2) {
			if (dVar3 != 0.5) {
				dStack_48 = (double)(long)(dVar5 + 0.5);
				goto LAB_02be6ee8;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_48 = (double)(long)(dVar5 + -0.5);
				goto LAB_02be6ee8;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_48 & 1U) != 0) {
			dStack_48 = dStack_48 + dVar3;
		}
		LAB_02be6ee8:
		iVar2 = -0x80000000;
		if (dStack_48 != INFINITY) {
			iVar2 = (int)dStack_48;
		}
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		return iVar2;
	}
}

