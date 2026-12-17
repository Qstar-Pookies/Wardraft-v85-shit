// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[DefaultMember("Item")]
private class LongGunSelfTest.World // TypeDefIndex: 1232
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
private sealed class LongGunSelfTest.Torso : IHittable // TypeDefIndex: 1233
{
	// Fields
	public int Damage; // 0x10

	// Methods

	public void OnBulletHit(in BulletHit hit)
	{
		int iVar1;
		int iVar2;
		Wardraft_Combat_BulletHit_o WStack_78;

		iVar1 = this.Damage;
		func_0x05699ae0(&WStack_78,hit,0x58);
		iVar2 = Wardraft_Combat_BulletHit.get_Damage(&WStack_78);
		this.Damage = iVar2 + iVar1;
		return;
	}

	public void .ctor()
	{
		return;
	}

	private void Wardraft.Combat.IHittable.OnBulletHit(in BulletHit hit)
	{
		int iVar1;
		int iVar2;
		Wardraft_Combat_BulletHit_o WStack_78;

		iVar1 = this.Damage;
		func_0x05699ae0(&WStack_78,hit,0x58);
		iVar2 = Wardraft_Combat_BulletHit.get_Damage(&WStack_78);
		this.Damage = iVar2 + iVar1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LongGunSelfTest.<>c__DisplayClass32_0 // TypeDefIndex: 1234
{
	// Fields
	public LongGunSelfTest <>4__this; // 0x10
	public LongGunSelfTest.World w; // 0x18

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
		Wardraft_Dev_LongGunSelfTest_o *pWVar5;
		Wardraft_Dev_LongGunSelfTest_World_o *item1;
		System_Collections_Generic_List_LongGunSelfTest_World__o *__this_02;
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
		pIVar3 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass35_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_02a4c0b0;
		*(int *)&pIVar3[1].klass = a;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,item1,a,left,  Method_System_ValueTuple<LongGunSelfTest_World,_int,_bool>__ctor__);
		if (pWVar5.proxies == null) goto LAB_02a4c0b0;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(pWVar5.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02a4bf64;
		}
		else {
		LAB_02a4bf64:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), item1 == null)) || (pUStack_48 == null)) goto LAB_02a4c0b0;
			UnityEngine_Transform.SetParent(pUStack_48,item1.root,true);
			if (pWVar5.proxies == null) goto LAB_02a4c0b0;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(pWVar5.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = pWVar5.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<LongGunSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass35_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_02a4c0b0:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<LongGunSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_02a4c0b0;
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
private sealed class LongGunSelfTest.<>c__DisplayClass35_0 // TypeDefIndex: 1235
{
	// Fields
	public int actor; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Proxy>b__0(LongGunSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == this.actor;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LongGunSelfTest.<>c__DisplayClass36_0 // TypeDefIndex: 1236
{
	// Fields
	[TupleElementNames(new[] { "viewer", "actor", "left" })]
	public KeyValuePair<ValueTuple<LongGunSelfTest.World, int, bool>, Transform> kv; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Update>b__0(LongGunSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == (this.kv).key.Item2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LongGunSelfTest.<>c__DisplayClass54_0 // TypeDefIndex: 1237
{
	// Fields
	public int clicks; // 0x10
	public int shots; // 0x14
	public int spent; // 0x18
	public int live; // 0x1C
	public GunData d; // 0x20
	public int close; // 0x28
	public int far; // 0x2C

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Harrow>b__0()
	{
		this.clicks = this.clicks + 1;
		return;
	}

	internal void <Harrow>b__1(ShotInfo s)
	{
		this.shots = this.shots + 1;
		return;
	}

	internal void <Harrow>b__2()
	{
		this.spent = this.spent + 1;
		return;
	}

	internal void <Harrow>b__3()
	{
		this.live = this.live + 1;
		return;
	}

	internal int <Harrow>g__P|4(float m, bool head = False)
	{
		int part;
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_GunData_o *gun;
		Wardraft_Combat_DamageProfile_o *__this_00;
		Wardraft_Combat_DamageProfile_GunEntry_o *e;
		uint uVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		double dVar4;
		float fVar5;
		double dVar6;
		double dStack_48;

		gun = this.d;
		uVar3 = (uint)head;
		method_01 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar1) {
			return 0;
		}
		__this_00 = Wardraft_Combat_DamageProfile.get_Active();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02be6f20;
			e = Wardraft_Combat_DamageProfile.Find(__this_00,gun,method_00);
			if (e == null) goto LAB_02be6dd0;
			iVar2 = 1;
			if ((~uVar3 & 1) - 2 < 6) {
				iVar2 = 2;
			}
			part = 0;
			if (uVar3 != 1) {
				part = iVar2;
			}
			iVar2 = Wardraft_Combat_DamageProfile.DamageOf(__this_00,e,part,m,method_01);
			if (gun == null) goto LAB_02be6f20;
		}
		else {
		LAB_02be6dd0:
			bVar1 = Wardraft_Combat_PlayerHitboxes.IsHand(~uVar3 & 1);
			if (gun == null) {
		LAB_02be6f20:
				ThrowNullReferenceException();
			}
			iVar2 = Wardraft_Weapons_GunData.DamageAt(gun,uVar3 == 1,bVar1,m);
		}
		fVar5 = gun.damageMultiplier;
		if (fVar5 <= 0.0) {
			return iVar2;
		}
		if (ABS(fVar5 + -1.0) <= 0.0001) {
			return iVar2;
		}
		if ((uVar3 == 1) && (99 < iVar2)) {
			return iVar2;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar6 = (double)(fVar5 * (float)iVar2);
		dVar4 = (double)func_0x05699b50(dVar6,&dStack_48);
		if (0.0 <= fVar5 * (float)iVar2) {
			if (dVar4 != 0.5) {
				dStack_48 = (double)(long)(dVar6 + 0.5);
				goto LAB_02be6ee8;
			}
			dVar4 = 1.0;
		}
		else {
			if (dVar4 != -0.5) {
				dStack_48 = (double)(long)(dVar6 + -0.5);
				goto LAB_02be6ee8;
			}
			dVar4 = -1.0;
		}
		if (((long)dStack_48 & 1U) != 0) {
			dStack_48 = dStack_48 + dVar4;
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

	internal void <Harrow>b__5(int dmg)
	{
		this.close = dmg;
		return;
	}

	internal void <Harrow>b__6(int dmg)
	{
		this._far_ = dmg;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LongGunSelfTest.<>c__DisplayClass55_0 // TypeDefIndex: 1238
{
	// Fields
	public int shots; // 0x10
	public int clicks; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Marten>b__0(ShotInfo s)
	{
		this.shots = this.shots + 1;
		return;
	}

	internal void <Marten>b__1()
	{
		this.clicks = this.clicks + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LongGunSelfTest.<>c__DisplayClass56_0 // TypeDefIndex: 1239
{
	// Fields
	public int shots; // 0x10
	public int seated; // 0x14

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Taiga>b__0(ShotInfo s)
	{
		this.shots = this.shots + 1;
		return;
	}

	internal void <Taiga>b__1(Magazine m)
	{
		this.seated = this.seated + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class LongGunSelfTest.<Flick>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1240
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
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
			}
			pWVar4 = this.hand;
			pSVar5 = Wardraft_Dev_LongGunSelfTest.FlickProperty;
			uStack_28 = 0;
			pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_28);
			if (pSVar5 == null) {
		LAB_02a4dc08:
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
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
			}
			pWVar4 = this.hand;
			iStack_24 = this.dir;
			pSVar5 = Wardraft_Dev_LongGunSelfTest.FlickProperty;
			pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_24);
			if (pSVar5 == null) goto LAB_02a4dc08;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Flick>d__40_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<FlickInput>d__57 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1241
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest <>4__this; // 0x20
	private GameObject <go>5__2; // 0x28
	private HandGrabber <hand>5__3; // 0x30
	private List<int> <seen>5__4; // 0x38
	private Vector2[] <>7__wrap4; // 0x40
	private int <>7__wrap5; // 0x48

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
		bool ok;
		int iVar2;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		System_Collections_Generic_List_int__o *pSVar4;
		UnityEngine_Vector2_array *pUVar5;
		System_String_o *pSVar6;
		MethodInfo *pMVar7;
		uint uVar8;
		System_Int32_array *pSVar9;
		Wardraft_Dev_LongGunSelfTest_o *__this_01;
		UnityEngine_Object_o *obj;
		UnityEngine_GameObject_o **ppUVar10;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_70;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_58;

		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
			if ((this._hand_5__3 == null) || (pSVar4 = this._seen_5__4, pSVar4 == null)) goto LAB_02a4e15c;
			iVar2 = this._hand_5__3._StickFlickThisFrame_k__BackingField;
			pSVar9 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pSVar9 == null) goto LAB_02a4e15c;
			uVar8 = pSVar4._size;
			if (uVar8 < (uint)pSVar9.Length) {
				pSVar4._size = uVar8 + 1;
				pSVar9[(int)uVar8] = iVar2;
			}
			else {
				System_Collections_Generic_List<int>.AddWithResize(pSVar4,iVar2, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
			uVar8 = this.__7__wrap5 + 1;
			this.__7__wrap5 = uVar8;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((__this_01 == null) || (__this_01.report == null)) goto LAB_02a4e15c;
			System_Text_StringBuilder.AppendLine(__this_01.report,"4. Thumbstick flick (selector input)");
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"__FlickHand");
			ppUVar10 = &this._go_5__2;
			*ppUVar10 = __this_00;
			func_0x026009b8(ppUVar10,__this_00);
			if (*ppUVar10 == null) goto LAB_02a4e15c;
			pWVar3 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar10,  Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
			this._hand_5__3 = pWVar3;
			func_0x026009b8();
			pSVar4 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
			System_Collections_Generic_List<int>.ctor(pSVar4,Method_System_Collections_Generic_List<int>__ctor__);
			this._seen_5__4 = pSVar4;
			func_0x026009b8(&this._seen_5__4,pSVar4);
			pUVar5 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,7);
			if (pUVar5 == null) goto LAB_02a4e15c;
			uVar8 = (uint)pUVar5.Length;
			if (((uVar8 == 0) || (pUVar5[0].x = 0.0, pUVar5[0].y = -1.0, uVar8 == 1)) || (pUVar5[1].x = 0.0, pUVar5[1].y = -1.0, uVar8 < 3)) goto LAB_02a4e160;
			pUVar5[2].x = 0.0;
			pUVar5[2].y = -1.0;
			if (cRam0000000005e092cf == '\0') {
				func_0x02600a0c(&UnityEngine_Vector2_TypeInfo);
				cRam0000000005e092cf = '\x01';
				uVar8 = (uint)pUVar5.Length;
			}
			if (((uVar8 < 4) || (pUVar5[3] = UnityEngine_Vector2.zeroVector, uVar8 == 4)) || ((pUVar5[4].x = 0.0, pUVar5[4].y = 1.0, uVar8 < 6 || (pUVar5[5] = UnityEngine_Vector2.zeroVector, uVar8 == 6)))) goto LAB_02a4e160;
			pUVar5[6].x = 0.9;
			pUVar5[6].y = 0.1;
			this.__7__wrap4 = pUVar5;
			func_0x026009b8(&this.__7__wrap4,pUVar5);
			uVar8 = 0;
			this.__7__wrap5 = 0;
		}
		pUVar5 = this.__7__wrap4;
		if (pUVar5 == null) goto LAB_02a4e15c;
		uVar1 = (uint)pUVar5.Length;
		if ((int)uVar8 < (int)uVar1) {
			if (uVar1 <= uVar8) {
		LAB_02a4e160:
				ThrowIndexOutOfRangeException();
			}
			pWVar3 = this._hand_5__3;
			WStack_58.stick = pUVar5[(int)uVar8];
			SStack_70.hasValue = false;
			SStack_70._1_3_ = 0;
			SStack_70.value.grip = 0.0;
			SStack_70.value.trigger = 0.0;
			SStack_70.value.primary = false;
			SStack_70.value.secondary = false;
			SStack_70.value._10_2_ = 0;
			SStack_70.value.stick.x = 0.0;
			SStack_70.value.stick.y = 0.0;
			WStack_58.primary = false;
			WStack_58.secondary = false;
			WStack_58._10_2_ = 0;
			WStack_58.grip = 0.0;
			WStack_58.trigger = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_70,&WStack_58, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar3 != null) {
				(pWVar3._Simulated_k__BackingField).value.stick = SStack_70.value.stick;
				(pWVar3._Simulated_k__BackingField).value.trigger = SStack_70.value.trigger;
				(pWVar3._Simulated_k__BackingField).value.primary = SStack_70.value.primary;
				(pWVar3._Simulated_k__BackingField).value.secondary = SStack_70.value.secondary;
				*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_70.value._10_2_;
				(pWVar3._Simulated_k__BackingField).hasValue = SStack_70.hasValue;
				*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_70._1_3_;
				(pWVar3._Simulated_k__BackingField).value.grip = SStack_70.value.grip;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			goto LAB_02a4e15c;
		}
		this.__7__wrap4 = 0x0;
		func_0x026009b8(&this.__7__wrap4,0);
		obj = this._go_5__2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(obj);
		if (this._seen_5__4 == null) goto LAB_02a4e15c;
		iVar2 = System_Collections_Generic_List<int>.get_Item(this._seen_5__4,0, Method_System_Collections_Generic_List<int>_get_Item__);
		if (iVar2 == -1) {
			if (this._seen_5__4 == null) goto LAB_02a4e15c;
			iVar2 = System_Collections_Generic_List<int>.get_Item(this._seen_5__4,1, Method_System_Collections_Generic_List<int>_get_Item__);
			if (iVar2 != 0) goto LAB_02a4e074;
			if (this._seen_5__4 == null) goto LAB_02a4e15c;
			iVar2 = System_Collections_Generic_List<int>.get_Item(this._seen_5__4,2, Method_System_Collections_Generic_List<int>_get_Item__);
			if (iVar2 == 0) {
				if (this._seen_5__4 == null) goto LAB_02a4e15c;
				iVar2 = System_Collections_Generic_List<int>.get_Item(this._seen_5__4,4,  Method_System_Collections_Generic_List<int>_get_Item__);
				if (iVar2 == 1) {
					if (this._seen_5__4 == null) goto LAB_02a4e15c;
					iVar2 = System_Collections_Generic_List<int>.get_Item(this._seen_5__4,6,  Method_System_Collections_Generic_List<int>_get_Item__);
					ok = iVar2 == 0;
				}
				else {
					ok = false;
				}
			}
			else {
				ok = false;
			}
		}
		else {
		LAB_02a4e074:
			ok = false;
		}
		pSVar6 = System_String.Join<int>(",", this._seen_5__4, Method_System_String_Join<int>__);
		pMVar7 = 0x0;
		pSVar6 = System_String.Concat("one step per flick, needs the stick back in the middle, sideways ignored (",pSVar6,")");
		if (__this_01 != null) {
			Wardraft_Dev_LongGunSelfTest.Check(__this_01,ok,pSVar6,pMVar7);
			return false;
		}
		LAB_02a4e15c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<FlickInput>d__57_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Grab>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1242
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
				if (this.g == null) goto LAB_02a4e2dc;
				Wardraft_Interaction_Grabbable.BeginInteract(this.g,this.hand);
				iVar2 = 2;
			}
			else {
				if (iVar2 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (this.hand == null) {
		LAB_02a4e2dc:
					ThrowNullReferenceException();
				}
				__this_00 = UnityEngine_Component.get_transform(this.hand);
				if (this.g == null) goto LAB_02a4e2dc;
				pUVar3 = this.g.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				__this_01 = this.g;
				if (__this_01 == null) goto LAB_02a4e2dc;
				if (bVar1) {
					pUVar3 = __this_01.snapPoint;
				}
				else {
					pUVar3 = UnityEngine_Component.get_transform(__this_01);
				}
				if ((pUVar3 == null) || (value = UnityEngine_Transform.get_position(pUVar3), __this_00 == null)) goto LAB_02a4e2dc;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Grab>d__41_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<GrabGun>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1243
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest.World w; // 0x20
	public int id; // 0x28
	public LongGunSelfTest <>4__this; // 0x30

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
		Wardraft_Dev_LongGunSelfTest_World_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar2;
		System_Collections_IEnumerator_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		UnityEngine_Transform_o *__this_02;
		int iVar6;
		Wardraft_Interaction_Grabbable_o *g;
		Wardraft_Dev_LongGunSelfTest_o *pWVar7;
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
				if (((this.w == null) || (pWVar5 = this.w.right, pWVar5 == null)) || (pUVar3 = UnityEngine_Component.get_transform(pWVar5), pUVar3 == null)) goto LAB_02a4e5b4;
				UVar8 = UnityEngine_Transform.get_position(pUVar3);
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				value.x = UVar8.x + (pUVar4.upVector).x * 1.2;
				value.y = UVar8.y + (pUVar4.upVector).y * 1.2;
				value.z = UVar8.z + (pUVar4.upVector).z * 1.2;
				UnityEngine_Transform.set_position(pUVar3,value);
				if ((this.w == null) || (pWVar5 = this.w.right, pWVar5 == null)) goto LAB_02a4e5b4;
				pUVar3 = UnityEngine_Component.get_transform(pWVar5);
				if (((pUVar3 == null) || (UnityEngine_Transform.set_rotation(pUVar3,UnityEngine_Quaternion.identityQuaternion), pWVar7 == null)) || ((this.w == 0x0 || (pWVar5 = this.w.right, pWVar5 == null)))) goto LAB_02a4e5b4;
				__this_02 = pWVar7.head;
				pUVar3 = UnityEngine_Component.get_transform(pWVar5);
				if (__this_02 == null) goto LAB_02a4e5b4;
				UnityEngine_Transform.SetParent(__this_02,pUVar3,false);
				if (pWVar7.head == null) goto LAB_02a4e5b4;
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
		LAB_02a4e5b4:
					ThrowNullReferenceException();
				}
				pWVar5 = __this_00.right;
				pWVar2 = Wardraft_Dev_LongGunSelfTest_World.get_Item(__this_00,this.id,in_x2);
				if (pWVar2 == null) goto LAB_02a4e5b4;
				g = pWVar2._Grabbable_k__BackingField;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_LongGunSelfTest.Grab(pWVar5,g,in_x2);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<GrabGun>d__42_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Harrow>d__54 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1244
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest <>4__this; // 0x20
	public LongGunSelfTest.World w; // 0x28
	private LongGunSelfTest.<>c__DisplayClass54_0 <>8__1; // 0x30
	private Gun <gun>5__2; // 0x38
	private TubeMagazine <tube>5__3; // 0x40
	private List<Magazine> <shells>5__4; // 0x48
	private int <tubeCap>5__5; // 0x50
	private int <s0>5__6; // 0x54
	private int <before>5__7; // 0x58
	private int <pellets>5__8; // 0x5C
	private float <climb0>5__9; // 0x60
	private float <climb1>5__10; // 0x64
	private float <oneBase>5__11; // 0x68
	private float <oneFlip>5__12; // 0x6C
	private int <i>5__13; // 0x70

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
		long lVar3;
		bool bVar4;
		bool bVar5;
		byte bVar6;
		int iVar7;
		int iVar8;
		Wardraft_Dev_LongGunSelfTest_o *__this_00;
		System_Action_o *pSVar9;
		System_Action_ShotInfo__o *__this_01;
		Wardraft_Dev_LongGunSelfTest_c *pWVar10;
		Wardraft_Weapons_GunData_o *pWVar11;
		System_Action_int__o *pSVar12;
		Il2CppObject *pIVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		Wardraft_Interaction_HandGrabber_o *pWVar16;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar17;
		UnityEngine_Object_o *pUVar18;
		UnityEngine_Component_o *pUVar19;
		System_Collections_Generic_List_Magazine__o *pSVar20;
		Wardraft_Weapons_Magazine_o *item;
		UnityEngine_Transform_o *pUVar21;
		UnityEngine_Transform_o *pUVar22;
		Wardraft_Weapons_FireSelector_o *pWVar23;
		Wardraft_Dev_LongGunSelfTest_o *__this_02;
		Il2CppObject *arg2;
		System_Collections_IEnumerator_o *pSVar24;
		Wardraft_Weapons_GunRecoil_o *__this_03;
		System_Object_array *pSVar25;
		long lVar26;
		undefined8 uVar27;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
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
		MethodInfo *pMVar28;
		MethodInfo *in_x4;
		Wardraft_Weapons_TubeMagazine_o *pWVar29;
		Wardraft_Dev_LongGunSelfTest_World_o *pWVar30;
		Wardraft_Weapons_Magazine_array *pWVar31;
		UnityEngine_Vector3_StaticFields *pUVar32;
		Wardraft_Dev_LongGunSelfTest___c__DisplayClass54_0_o *pWVar33;
		byte bVar34;
		Wardraft_Weapons_GunSlide_o *pWVar35;
		Wardraft_Interaction_Grabbable_o *pWVar36;
		System_Collections_Generic_List_Magazine__o **ppSVar37;
		Wardraft_Dev_LongGunSelfTest___c__DisplayClass54_0_o **ppWVar38;
		Wardraft_Weapons_Gun_o **ppWVar39;
		Wardraft_Network_Items_ItemNetwork_o *__this_04;
		Wardraft_Weapons_Gun_o *pWVar40;
		Wardraft_Interaction_HandGrabber_o *y;
		Wardraft_Dev_LongGunSelfTest_o *__this_05;
		float fVar41;
		float fVar42;
		float fVar43;
		double dVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		float fVar49;
		float fVar50;
		float fVar51;
		float fVar52;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar54;
		undefined1 auVar55 [16];
		int iStack_130;
		int iStack_12c;
		int iStack_128;
		int iStack_124;
		int iStack_120;
		int iStack_11c;
		float fStack_118;
		float fStack_114;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		uint auStack_e0 [2];
		undefined8 uStack_d8;
		undefined7 uStack_d0;
		undefined1 uStack_c9;
		undefined7 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined4 uStack_b0;
		long lStack_a8;

		auVar55._8_8_ = method;
		auVar55._0_8_ = this;
		lVar3 = tpidr_el0;
		lStack_a8 = *(long *)(lVar3 + 0x28);
		pMVar28 = auVar55._8_8_;
		__this_00 = auVar55._0_8_;
		auStack_e0[0] = 0;
		auStack_e0[1] = 0;
		if (0x23 < (uint)this.__1__state) {
			bVar5 = false;
			goto LAB_02a51160;
		}
		__this_05 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar33 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass54_0_TypeInfo);
			System_Object.ctor(pWVar33);
			ppWVar38 = &this.__8__1;
			*ppWVar38 = pWVar33;
			func_0x026009b8(ppWVar38,pWVar33);
			if ((__this_05 != null) && (__this_05.report != null)) {
				pMVar28 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_05.report,"1. Harrow 12 (pump 12 ga, offline)");
				if (this.w != null) {
					pWVar40 = Wardraft_Dev_LongGunSelfTest_World.Gun(this.w,0xb,pMVar28);
					ppWVar39 = &this._gun_5__2;
					*ppWVar39 = pWVar40;
					func_0x026009b8(ppWVar39,pWVar40);
					if (*ppWVar39 != null) {
						this._tube_5__3 = (*ppWVar39).tube;
						func_0x026009b8(&this._tube_5__3);
						pWVar33 = this.__8__1;
						if (pWVar33 != null) {
							pWVar33.clicks = 0;
							pWVar33.shots = 0;
							pWVar33.spent = 0;
							pWVar33.live = 0;
							pWVar40 = *ppWVar39;
							pSVar9 = func_0x02600c80(System_Action_TypeInfo);
							System_Action.ctor(pSVar9,pWVar33, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass54_0_<Harrow>b__0__);
							if (pWVar40 != null) {
								Wardraft_Weapons_Gun.add_DryFired(pWVar40,pSVar9);
								pWVar40 = *ppWVar39;
								pWVar33 = *ppWVar38;
								__this_01 =  func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
								System_Action<ShotInfo>.ctor(__this_01,pWVar33, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass54_0_<Harrow>b__1__, 0x0);
								if (pWVar40 != null) {
									Wardraft_Weapons_Gun.add_Fired(pWVar40,__this_01);
									pWVar40 = *ppWVar39;
									pWVar33 = *ppWVar38;
									pSVar9 = func_0x02600c80(System_Action_TypeInfo);
									System_Action.ctor(pSVar9,pWVar33, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass54_0_<Harrow>b__2__);
									if (pWVar40 != null) {
										Wardraft_Weapons_Gun.add_SpentEjected(pWVar40,pSVar9);
										pWVar40 = *ppWVar39;
										pWVar33 = *ppWVar38;
										pSVar9 = func_0x02600c80(System_Action_TypeInfo);
										pMVar28 = 0x0;
										System_Action.ctor(pSVar9,pWVar33, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass54_0_<Harrow>b__3__);
										if (pWVar40 != null) {
											Wardraft_Weapons_Gun.add_LiveRoundEjected(pWVar40,pSVar9);
											pSVar24 = Wardraft_Dev_LongGunSelfTest.GrabGun(__this_05,this.w,0xb,pMVar28);
											this.__2__current = pSVar24;
											func_0x026009b8(&this.__2__current,pSVar24);
											bVar5 = true;
											this.__1__state = 1;
											goto LAB_02a51160;
										}
									}
								}
							}
						}
					}
				}
			}
			goto code_r0x02a511b0;
		case 1:
			this.__1__state = -1;
			if (this._gun_5__2 == null) goto code_r0x02a511b0;
			bVar5 = Wardraft_Weapons_Gun.get_IsPump(this._gun_5__2);
			if (bVar5) {
				pWVar29 = this._tube_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pWVar29,null);
				if (!bVar5) goto code_r0x02a4f900;
				pWVar29 = this._tube_5__3;
				if (pWVar29 == null) goto code_r0x02a511b0;
				if (pWVar29.capacity == 0xb) {
					if (pWVar29._Rounds_k__BackingField == 0) {
						if (this._gun_5__2 == null) goto code_r0x02a511b0;
						bVar5 = this._gun_5__2._HasRoundChambered_k__BackingField == false;
					}
					else {
						bVar5 = false;
					}
				}
				else {
					bVar5 = false;
				}
			}
			else {
		code_r0x02a4f900:
				bVar5 = false;
			}
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"Pump action, tube holds 11 (+50% 2026-11-09), spawns empty",in_x3);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pMVar28 = extraout_x1_07;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_08;
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Pull(pWVar16,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 2;
			break;
		case 2:
			this.__1__state = -1;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_02;
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Pull(pWVar16,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 3;
			break;
		case 3:
			pWVar33 = this.__8__1;
			this.__1__state = -1;
			if (pWVar33 == null) goto code_r0x02a511b0;
			if (pWVar33.clicks == 2) {
				bVar5 = pWVar33.shots == 0;
			}
			else {
				bVar5 = false;
			}
			uStack_d8 = CONCAT44(uStack_d8._4_4_,pWVar33.clicks);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			pSVar15 = System_String.Format("empty: every trigger pull is a dry hammer click, no shot (2 pulls, {0} clicks)",pIVar13);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,in_x3);
			pSVar20 =  func_0x02600c80(System_Collections_Generic_List<Magazine>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar20, Method_System_Collections_Generic_List<Magazine>__ctor__);
			ppSVar37 = &this._shells_5__4;
			*ppSVar37 = pSVar20;
			func_0x026009b8(ppSVar37,pSVar20);
			if (this._tube_5__3 == null) goto code_r0x02a511b0;
			iVar7 = this._tube_5__3.capacity;
			this._tubeCap_5__5 = iVar7;
			if (-1 < iVar7) {
				iVar7 = 0;
				do {
					pWVar30 = this.w;
					if (pWVar30 == null) goto code_r0x02a511b0;
					__this_04 = pWVar30.core;
					fVar41 = (pWVar30.origin).x;
					fVar50 = (pWVar30.origin).y;
					fVar51 = (pWVar30.origin).z;
					uStack_c0 = 0;
					uStack_b8 = 0;
					uStack_b0 = 0;
					uStack_d8 = 0;
					uStack_d0 = 0;
					uStack_c9 = 0;
					uStack_c8 = 0;
					if (__this_04 == null) goto code_r0x02a511b0;
					WStack_110.insertMag = 0x0;
					WStack_110.holdStill = false;
					WStack_110._1_3_ = 0;
					WStack_110.tag = 0;
					UVar54.y = fVar50 + 0.05;
					UVar54.z = fVar51 + 2.0;
					UVar54.x = (float)iVar7 * 0.1 + -1.0 + fVar41;
					WStack_110.exactPose = true;
					WStack_110.chambered = false;
					WStack_110._17_3_ = 0;
					WStack_110.rounds = -1;
					WStack_110._41_7_ = 0;
					WStack_110.grabWith._1_7_ = 0;
					WStack_110.reserve._0_1_ = 0;
					WStack_110._25_8_ = 0;
					pWVar17 = Wardraft_Network_Items_ItemNetwork.Spawn(__this_04,"Harrow12Shell",UVar54, UnityEngine_Quaternion.identityQuaternion, &WStack_110);
					if ((pWVar17 == null) || (pWVar17._Mag_k__BackingField == null)) goto code_r0x02a511b0;
					pSVar20 = *ppSVar37;
					item = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar17._Mag_k__BackingField);
					pMVar28 = Method_System_Collections_Generic_List<Magazine>_Add__;
					if (pSVar20 == null) goto code_r0x02a511b0;
					pWVar31 = pSVar20._items;
					pSVar20._version = pSVar20._version + 1;
					if (pWVar31 == null) goto code_r0x02a511b0;
					uVar2 = pSVar20._size;
					if (uVar2 < (uint)pWVar31.Length) {
						pSVar20._size = uVar2 + 1;
						pWVar31[(int)uVar2] = item;
						func_0x026009b8();
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar20,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar28 + 0x20) + 0xc0) + 0x70));
					}
					iVar7 = iVar7 + 1;
				} while (iVar7 <= this._tubeCap_5__5);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 4;
			break;
		case 4:
			this.__1__state = -1;
			if ((this._shells_5__4 == null) || (pIVar13 = System_Collections_Generic_List<object>.get_Item(this._shells_5__4,0,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pIVar13 == null)) goto code_r0x02a511b0;
			if (*(int *)&pIVar13[2].monitor == 1) {
				if ((this._shells_5__4 == null) || (pIVar13 = System_Collections_Generic_List<object>.get_Item(this._shells_5__4,0,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pIVar13 == null)) goto code_r0x02a511b0;
				if (*(int *)&pIVar13[3].klass != 1) goto code_r0x02a4f960;
				if (((this._shells_5__4 == null) || (pUVar19 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4,0,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pUVar19 == null)) || (pIVar13 = UnityEngine_Component.GetComponent<object>(pUVar19, Method_UnityEngine_Component_GetComponent<Grabbable>__), pIVar13 == null)) goto code_r0x02a511b0;
				bVar5 = *(int *)&pIVar13[4].monitor == 2;
			}
			else {
		code_r0x02a4f960:
				bVar5 = false;
			}
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"a 12 ga shell is a 1-round ammo item (full when spawned, magazine impact sounds)",in_x3);
			iVar7 = 0;
			this._i_5__13 = 0;
			goto code_r0x02a507ec;
		case 5:
			this.__1__state = -1;
			if ((this._shells_5__4 == null) || (pUVar19 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._i_5__13,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pUVar19 == null)) goto code_r0x02a511b0;
			pUVar21 = UnityEngine_Component.get_transform(pUVar19);
			if ((this._tube_5__3 == null) || ((pUVar22 = this._tube_5__3.loadingPort, pUVar22 == 0x0 || (UVar54 = UnityEngine_Transform.get_position(pUVar22), pUVar21 == null)))) goto code_r0x02a511b0;
			UnityEngine_Transform.set_position(pUVar21,UVar54);
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.45);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar7 = 6;
			break;
		case 6:
			this.__1__state = -1;
			if (this._i_5__13 == 0) {
				pWVar29 = this._tube_5__3;
				if (pWVar29 == null) goto code_r0x02a511b0;
				if (pWVar29._Rounds_k__BackingField == 1) {
					if (this._shells_5__4 == null) goto code_r0x02a511b0;
					pUVar18 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4,0,  Method_System_Collections_Generic_List<Magazine>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Equality(pUVar18,null);
					pWVar29 = this._tube_5__3;
					if (pWVar29 == null) goto code_r0x02a511b0;
				}
				else {
					bVar5 = false;
				}
				uStack_d8 = CONCAT44(uStack_d8._4_4_,pWVar29._Rounds_k__BackingField);
				pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
				pSVar15 = System_String.Format("shell pushed into the loading port: tube 1, shell item used up ({0})",pIVar13);
				if (__this_05 == null) goto code_r0x02a511b0;
				Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,in_x3);
			}
			if (this._shells_5__4 == null) goto code_r0x02a511b0;
			pUVar18 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._i_5__13,  Method_System_Collections_Generic_List<Magazine>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar18,null);
			if (bVar5) {
				if (((this._shells_5__4 == null) || (pIVar13 = System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._i_5__13,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pIVar13 == null)) || (pIVar13[3].monitor == null)) goto code_r0x02a511b0;
				bVar5 = Wardraft_Interaction_Grabbable.get_IsHeld(pIVar13[3].monitor);
				if (bVar5) {
					if ((this.w == null) || (this._shells_5__4 == null)) goto code_r0x02a511b0;
					pWVar16 = this.w.left;
					pIVar13 = System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._i_5__13,  Method_System_Collections_Generic_List<Magazine>_get_Item__);
					if ((pIVar13 == null) || (pWVar16 == null)) goto code_r0x02a511b0;
					Wardraft_Interaction_HandGrabber.ClearHeld(pWVar16,pIVar13[3].monitor);
				}
			}
			if (this._shells_5__4 == null) goto code_r0x02a511b0;
			pUVar18 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._i_5__13,  Method_System_Collections_Generic_List<Magazine>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar18,null);
			if (bVar5) {
				if (((this._shells_5__4 == null) || (pIVar13 = System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._i_5__13,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pIVar13 == null)) || (this.w == null)) goto code_r0x02a511b0;
				pWVar36 = pIVar13[3].monitor;
				pWVar16 = this.w.left;
				if (pWVar36 == null) goto code_r0x02a511b0;
				Wardraft_Interaction_Grabbable.EndInteract(pWVar36,pWVar16,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			}
			iVar7 = this._i_5__13 + 1;
			this._i_5__13 = iVar7;
		code_r0x02a507ec:
			iVar8 = this._tubeCap_5__5;
			if (iVar8 < iVar7) {
				if (this._tube_5__3 == null) goto code_r0x02a511b0;
				iVar7 = this._tube_5__3._Rounds_k__BackingField;
				uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar8);
				pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
				if (this._tube_5__3 == null) goto code_r0x02a511b0;
				uStack_c0 = CONCAT44(uStack_c0._4_4_,this._tube_5__3._Rounds_k__BackingField);
				pIVar14 = func_0x02600b74(int_TypeInfo,&uStack_c0);
				pMVar28 = 0x0;
				pSVar15 = System_String.Format("{0} shells loaded one at a time ({1})",pIVar13,pIVar14);
				if (__this_05 == null) goto code_r0x02a511b0;
				Wardraft_Dev_LongGunSelfTest.Check(__this_05,iVar7 == iVar8,pSVar15,pMVar28);
				if (this._shells_5__4 == null) goto code_r0x02a511b0;
				pUVar18 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._tubeCap_5__5,  Method_System_Collections_Generic_List<Magazine>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar18,null);
				if (bVar5) {
					if ((this._shells_5__4 == null) || (pIVar13 = System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._tubeCap_5__5,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pIVar13 == null)) goto code_r0x02a511b0;
					bVar5 = *(int *)&pIVar13[3].klass == 1;
				}
				else {
					bVar5 = false;
				}
				uStack_d8 = CONCAT44(uStack_d8._4_4_,this._tubeCap_5__5 + 1);
				pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
				pSVar15 = System_String.Format("shell {0} refused: the tube is full",pIVar13);
				Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,pMVar28);
				if (this.w == null) goto code_r0x02a511b0;
				pWVar16 = this.w.left;
				pWVar40 = this._gun_5__2;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar16,pWVar40,0.045,true,true,in_x4);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar7 = 7;
				goto code_r0x02a5115c;
			}
			if ((this.w == null) || (this._shells_5__4 == null)) {
		code_r0x02a511b0:
				ThrowNullReferenceException();
			}
			pWVar16 = this.w.left;
			pMVar28 = Method_System_Collections_Generic_List<Magazine>_get_Item__;
			pIVar13 = System_Collections_Generic_List<object>.get_Item(this._shells_5__4,iVar7,  Method_System_Collections_Generic_List<Magazine>_get_Item__);
			if (pIVar13 == null) goto code_r0x02a511b0;
			pWVar36 = pIVar13[3].monitor;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo);
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Grab(pWVar16,pWVar36,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 5;
			break;
		case 7:
			this.__1__state = -1;
			if (this._gun_5__2 == null) goto code_r0x02a511b0;
			if (this._gun_5__2._HasRoundChambered_k__BackingField == false) {
				if (this._tube_5__3 == null) goto code_r0x02a511b0;
				bVar5 = this._tube_5__3._Rounds_k__BackingField == this._tubeCap_5__5;
			}
			else {
				bVar5 = false;
			}
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"short-stroked pump: nothing chambered",in_x3);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.left;
			pWVar40 = this._gun_5__2;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar16,pWVar40,0.11,false,true,in_x4);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 8;
			goto code_r0x02a5115c;
		case 8:
			this.__1__state = -1;
			if (this._gun_5__2 == null) goto code_r0x02a511b0;
			if (this._gun_5__2._HasRoundChambered_k__BackingField == false) {
				bVar5 = false;
				iVar7 = this._tubeCap_5__5 + -1;
			}
			else {
				if (this._tube_5__3 == null) goto code_r0x02a511b0;
				iVar7 = this._tubeCap_5__5 + -1;
				bVar5 = this._tube_5__3._Rounds_k__BackingField == iVar7;
			}
			uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar7);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			if (this._tube_5__3 == null) goto code_r0x02a511b0;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,this._tube_5__3._Rounds_k__BackingField);
			pIVar14 = func_0x02600b74(int_TypeInfo,&uStack_c0);
			pMVar28 = 0x0;
			pSVar15 = System_String.Format("full pump: shell chambered, tube {0} ({1})",pIVar13,pIVar14);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,pMVar28);
			if (this._gun_5__2 == null) goto code_r0x02a511b0;
			pWVar16 = Wardraft_Weapons_Gun.get_SupportHand(this._gun_5__2);
			if (this.w == null) goto code_r0x02a511b0;
			y = this.w.left;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pWVar16,y);
			if (bVar5) {
				if ((this._gun_5__2 == null) || (__this_03 = this._gun_5__2.recoil, __this_03 == null)) goto code_r0x02a511b0;
				bVar5 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(__this_03);
			}
			else {
				bVar5 = false;
			}
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"the pump hand is the support hand (two-handed)",pMVar28);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.left;
			pWVar40 = this._gun_5__2;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar16,pWVar40,0.05,false,false,in_x4);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 9;
			break;
		case 9:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x02a511b0;
			this._s0_5__6 = this.__8__1.shots;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_01;
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Pull(pWVar16,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 10;
			break;
		case 10:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x02a511b0;
			if (this.__8__1.shots == this._s0_5__6) {
				if (this._gun_5__2 == null) goto code_r0x02a511b0;
				bVar5 = this._gun_5__2._HasRoundChambered_k__BackingField != false;
			}
			else {
				bVar5 = false;
			}
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"pump not closed: the trigger does nothing",in_x3);
			this._i_5__13 = 0;
		code_r0x02a5010c:
			if (((this.w == null) || (pWVar16 = this.w.left, pWVar16 == null)) || (pUVar21 = UnityEngine_Component.get_transform(pWVar16), pUVar21 == null)) goto code_r0x02a511b0;
			UVar54 = UnityEngine_Transform.get_position(pUVar21);
			if ((this._gun_5__2 == null) || (pUVar22 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar22 == null)) goto code_r0x02a511b0;
			UVar53 = UnityEngine_Transform.get_forward(pUVar22);
			value.x = UVar54.x + UVar53.x * 0.005;
			value.y = UVar54.y + UVar53.y * 0.005;
			value.z = UVar54.z + UVar53.z * 0.005;
			UnityEngine_Transform.set_position(pUVar21,value);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0xb;
			break;
		case 0xb:
			this.__1__state = -1;
			iVar7 = this._i_5__13 + 1;
			this._i_5__13 = iVar7;
			if (iVar7 < 10) goto code_r0x02a5010c;
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.1);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar7 = 0xc;
			break;
		case 0xc:
			this.__1__state = -1;
			pWVar10 = Wardraft_Dev_LongGunSelfTest_TypeInfo;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar10 = func_0x02600b6c();
			}
			iVar7 = Wardraft_Dev_LongGunSelfTest.ActiveBullets(pWVar10);
			this._before_5__7 = iVar7;
			if (this.w == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Trigger(this.w.right,1.0,method_00);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0xd;
			break;
		case 0xd:
			this.__1__state = -1;
			pWVar10 = Wardraft_Dev_LongGunSelfTest_TypeInfo;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar10 = func_0x02600b6c();
			}
			iVar7 = Wardraft_Dev_LongGunSelfTest.ActiveBullets(pWVar10);
			this._pellets_5__8 = iVar7 - this._before_5__7;
			if (this.w == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Trigger(this.w.right,0.0,method_01);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0xe;
			break;
		case 0xe:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0xf;
			break;
		case 0xf:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x02a511b0;
			iVar7 = this._pellets_5__8;
			bVar5 = false;
			if ((this.__8__1.shots == this._s0_5__6 + 1) && (iVar7 == 8)) {
				if ((this._gun_5__2 == null) || (pWVar11 = this._gun_5__2.data, pWVar11 == null)) goto code_r0x02a511b0;
				bVar5 = pWVar11.pelletsPerShot == 8;
				iVar7 = 8;
			}
			uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar7);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			pSVar15 = System_String.Format("one shot = 8 pellets of buckshot ({0})",pIVar13);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,in_x3);
			pWVar40 = this._gun_5__2;
			if (pWVar40 == null) goto code_r0x02a511b0;
			if (pWVar40._HasRoundChambered_k__BackingField == false) {
				bVar5 = pWVar40._HasSpentInChamber_k__BackingField != false;
			}
			else {
				bVar5 = false;
			}
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"after the shot the fired hull stays in the chamber",in_x3);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pMVar28 = extraout_x1_11;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_12;
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Pull(pWVar16,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x10;
			break;
		case 0x10:
			pWVar33 = this.__8__1;
			this.__1__state = -1;
			if (pWVar33 == null) goto code_r0x02a511b0;
			iVar7 = pWVar33.clicks;
			iVar8 = pWVar33.shots;
			iVar1 = this._s0_5__6;
			uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar7 + -2);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			pSVar15 = System_String.Format("pulling again without pumping: dry click, no shot ({0} click)",pIVar13);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,iVar8 == iVar1 + 1 && iVar7 == 3,pSVar15,in_x3);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.left;
			pWVar40 = this._gun_5__2;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar16,pWVar40,0.11,false,true,in_x4);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x11;
			goto code_r0x02a5115c;
		case 0x11:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x02a511b0;
			if (this.__8__1.spent == 1) {
				if (this._gun_5__2 == null) goto code_r0x02a511b0;
				if (this._gun_5__2._HasRoundChambered_k__BackingField == false) goto code_r0x02a4f988;
				if (this._tube_5__3 == null) goto code_r0x02a511b0;
				bVar5 = this._tube_5__3._Rounds_k__BackingField == this._tubeCap_5__5 + -2;
			}
			else {
		code_r0x02a4f988:
				bVar5 = false;
			}
			pSVar25 = func_0x02600adc(object___TypeInfo,5);
			if (this._tube_5__3 == null) goto code_r0x02a511b0;
			uStack_d8 = CONCAT44(uStack_d8._4_4_,this._tube_5__3._Rounds_k__BackingField);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			if (pSVar25 == null) goto code_r0x02a511b0;
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((int)pSVar25.Length == 0) goto code_r0x02a511b4;
			pSVar25[0] = pIVar13;
			func_0x026009b8(pSVar25.m_Items,pIVar13);
			if (this.__8__1 == null) goto code_r0x02a511b0;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,this.__8__1.spent);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_c0);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0))
			{
		code_r0x02a511b8:
				uVar27 = func_0x02600cac();
				FUN_02600b5c(uVar27,0);
			}
			if ((uint)pSVar25.Length < 2) {
		code_r0x02a511b4:
				ThrowIndexOutOfRangeException();
			}
			pSVar25[1] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 1,pIVar13);
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_114 = Wardraft_Dev_LongGunSelfTest.LastStrokeMax;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_114);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 3) goto code_r0x02a511b4;
			pSVar25[2] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 2,pIVar13);
			if ((this._gun_5__2 == null) || (pWVar35 = this._gun_5__2.slide, pWVar35 == null)) goto code_r0x02a511b0;
			fStack_118 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar35);
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_118);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 4) goto code_r0x02a511b4;
			pSVar25[3] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 3,pIVar13);
			if ((this._gun_5__2 == null) || (pWVar35 = this._gun_5__2.slide, pWVar35 == null)) goto code_r0x02a511b0;
			pWVar16 = pWVar35.hand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar16,null);
			iStack_11c = CONCAT31(iStack_11c._1_3_,bVar4);
			pIVar13 = func_0x02600b74(bool_TypeInfo,&iStack_11c);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 5) goto code_r0x02a511b4;
			pSVar25[4] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 4,pIVar13);
			pSVar15 = System_String.Format("pump: hull thrown out, next shell chambered (tube {0}, spent {1}, pump reached {2:F2}, now {3:F2}, hand {4})",pSVar25);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,in_x3);
			if (this.w == null) goto code_r0x02a511b0;
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(this.w.left,this._gun_5__2,0.11,false,true,in_x4);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x12;
			goto code_r0x02a5115c;
		case 0x12:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x02a511b0;
			if (this.__8__1.live == 1) {
				if (this._gun_5__2 == null) goto code_r0x02a511b0;
				if (this._gun_5__2._HasRoundChambered_k__BackingField == false) goto code_r0x02a4fc28;
				if (this._tube_5__3 == null) goto code_r0x02a511b0;
				bVar5 = this._tube_5__3._Rounds_k__BackingField == this._tubeCap_5__5 + -3;
			}
			else {
		code_r0x02a4fc28:
				bVar5 = false;
			}
			if (__this_05 == null) goto code_r0x02a511b0;
			pSVar15 = "pumping a loaded gun ejects the live shell";
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"pumping a loaded gun ejects the live shell",in_x3);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Flick(pWVar16,1,pSVar15);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x13;
			goto code_r0x02a5115c;
		case 0x13:
			this.__1__state = -1;
			if (this._gun_5__2 == null) goto code_r0x02a511b0;
			bVar5 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__2);
			if (bVar5) {
				bVar5 = false;
			}
			else {
				if ((this._gun_5__2 == null) || (pWVar23 = this._gun_5__2.selector, pWVar23 == null)) goto code_r0x02a511b0;
				bVar6 = Wardraft_Weapons_FireSelector.get_Mode(pWVar23);
				bVar5 = bVar6 == 1;
			}
			if (__this_05 == null) goto code_r0x02a511b0;
			pSVar15 = "(v39 C1) thumbstick up: NO safety (still FIRE)";
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"(v39 C1) thumbstick up: NO safety (still FIRE)",in_x3);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Flick(pWVar16,-1,pSVar15);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x14;
			break;
		case 0x14:
			this.__1__state = -1;
			if (this._gun_5__2 == null) goto code_r0x02a511b0;
			bVar5 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__2);
			if (bVar5) {
				bVar5 = false;
			}
			else {
				if ((this._gun_5__2 == null) || (pWVar23 = this._gun_5__2.selector, pWVar23 == null)) goto code_r0x02a511b0;
				bVar6 = Wardraft_Weapons_FireSelector.get_Mode(pWVar23);
				bVar5 = bVar6 == 1;
			}
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,"(v39 C1) thumbstick down: still FIRE",in_x3);
			if (this.__8__1 == null) goto code_r0x02a511b0;
			this._s0_5__6 = this.__8__1.shots;
			if (this.w == null) goto code_r0x02a511b0;
			fVar41 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_02,this._gun_5__2,this.w.right,in_x3);
			this._climb0_5__9 = fVar41;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pMVar28 = extraout_x1_09;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_10;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar16,1.0,pMVar28);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x15;
			break;
		case 0x15:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x16;
			break;
		case 0x16:
			this.__1__state = -1;
			if ((this.w == null) || (__this_05 == null)) goto code_r0x02a511b0;
			fVar41 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_00,this._gun_5__2,this.w.right,in_x3);
			this._climb1_5__10 = fVar41 - this._climb0_5__9;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pMVar28 = extraout_x1_05;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_06;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar16,0.0,pMVar28);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x17;
			break;
		case 0x17:
			ppWVar38 = &this.__8__1;
			this.__1__state = -1;
			if ((*ppWVar38 == null) || (__this_05 == null)) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,(*ppWVar38).shots == this._s0_5__6 + 1,"fires right after the flicks (no safety to switch off)",in_x3);
			fVar41 = this._climb1_5__10;
			uStack_d8 = CONCAT44(uStack_d8._4_4_,fVar41);
			pIVar13 = func_0x02600b74(float_TypeInfo,&uStack_d8);
			pSVar15 = System_String.Format("12 ga recoil: muzzle flips {0:F1}° even two-handed (rifles: a few degrees)",pIVar13);
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,15.0 < fVar41,pSVar15,in_x3);
			if ((this._gun_5__2 == null) || (this.__8__1 == null)) goto code_r0x02a511b0;
			this.__8__1.d = this._gun_5__2.data;
			func_0x026009b8();
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,3.0);
			bVar5 = false;
			if (iVar7 == 0x30) {
				if (*ppWVar38 == null) goto code_r0x02a511b0;
				iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,5.0);
				bVar5 = false;
				if (iVar7 == 0x2e) {
					if (*ppWVar38 == null) goto code_r0x02a511b0;
					iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,8.0);
					if (iVar7 == 0x24) {
						if (*ppWVar38 == null) goto code_r0x02a511b0;
						iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,10.0);
						if (iVar7 == 0x22) {
							if (*ppWVar38 == null) goto code_r0x02a511b0;
							iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,11.0);
							if (iVar7 == 0x1e) {
								if (*ppWVar38 == null) goto code_r0x02a511b0;
								iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,12.0);
								if (iVar7 != 0x19) goto code_r0x02a50a08;
								if (*ppWVar38 == null) goto code_r0x02a511b0;
								iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,15.0);
								if (iVar7 != 0x15) goto code_r0x02a50a20;
								if (*ppWVar38 == null) goto code_r0x02a511b0;
								iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,30.0);
								if (iVar7 == 0x15) {
									if (*ppWVar38 == null) goto code_r0x02a511b0;
									iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,1,0,30.0);
									if (iVar7 != 0x20) goto code_r0x02a50a48;
									if ((*ppWVar38 == null) || (pWVar11 = (*ppWVar38).d, pWVar11 == null)) goto code_r0x02a511b0;
									iVar7 = pWVar11.pelletsPerShot;
									iVar8 = Wardraft_Combat_WeaponDamage.Compute(pWVar11,0,1,3.0);
									bVar5 = 99 < iVar8 * iVar7;
								}
								else {
									bVar5 = false;
								}
							}
							else {
		code_r0x02a50a48:
								bVar5 = false;
							}
						}
						else {
		code_r0x02a50a20:
							bVar5 = false;
						}
					}
					else {
		code_r0x02a50a08:
						bVar5 = false;
					}
				}
			}
			pSVar25 = func_0x02600adc(object___TypeInfo,10);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			iVar7 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,3.0);
			uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar7);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			if (pSVar25 == null) goto code_r0x02a511b0;
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((int)pSVar25.Length == 0) goto code_r0x02a511b4;
			pSVar25[0] = pIVar13;
			func_0x026009b8(pSVar25.m_Items,pIVar13);
			if ((*ppWVar38 == null) || (pWVar11 = (*ppWVar38).d, pWVar11 == null)) goto code_r0x02a511b0;
			iVar7 = pWVar11.pelletsPerShot;
			iVar8 = Wardraft_Combat_WeaponDamage.Compute(pWVar11,0,1,3.0);
			uStack_c0 = CONCAT44(uStack_c0._4_4_,iVar8 * iVar7);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_c0);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 2) goto code_r0x02a511b4;
			pSVar25[1] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 1,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			fStack_114 = (float)Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,5.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_114);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 3) goto code_r0x02a511b4;
			pSVar25[2] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 2,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			fStack_118 = (float)Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,8.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_118);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 4) goto code_r0x02a511b4;
			pSVar25[3] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 3,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			iStack_11c = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,10.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_11c);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 5) goto code_r0x02a511b4;
			pSVar25[4] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 4,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			iStack_120 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,11.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_120);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 6) goto code_r0x02a511b4;
			pSVar25[5] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 5,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			iStack_124 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,12.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_124);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 7) goto code_r0x02a511b4;
			pSVar25[6] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 6,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			iStack_128 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,15.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_128);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 8) goto code_r0x02a511b4;
			pSVar25[7] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 7,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			iStack_12c = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,0,1,30.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_12c);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 9) goto code_r0x02a511b4;
			pSVar25[8] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 8,pIVar13);
			if (*ppWVar38 == null) goto code_r0x02a511b0;
			pMVar28 = 0x0;
			iStack_130 = Wardraft_Combat_WeaponDamage.Compute((*ppWVar38).d,1,0,30.0);
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_130);
			if ((pIVar13 != null) && (lVar26 = func_0x02600b70(pIVar13,(((pSVar25.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02a511b8;
			if ((uint)pSVar25.Length < 10) goto code_r0x02a511b4;
			pSVar25[9] = pIVar13;
			func_0x026009b8(pSVar25.m_Items + 9,pIVar13);
			pSVar15 = System_String.Format("Siege pellet damage: 3 m {0} (8 x = {1}), 5 m {2}, 8 m {3}, 10 m {4}, 11 m {5}, 12 m {6}, 15 m {7}, 30 m {8}, head 30 m {9}",pSVar25);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,pMVar28);
			auStack_e0[0] = 0x9e377d6b;
			auStack_e0[1] = 0x9e377d6b;
			pWVar33 = *ppWVar38;
			iVar7 = 8;
			bVar6 = 1;
			bVar34 = 1;
			do {
				if ((pWVar33 == null) || (pWVar33.d == null)) goto code_r0x02a511b0;
				fVar41 = pWVar33.d.pelletSpread;
				if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar54 = Wardraft_Weapons_Gun.PelletDirection(auStack_e0 + 1,fVar41);
				fVar51 = UVar54.z;
				fVar50 = UVar54.y;
				fVar41 = UVar54.x;
				if ((*ppWVar38 == null) || (pWVar11 = (*ppWVar38).d, pWVar11 == null)) goto code_r0x02a511b0;
				UVar54 = Wardraft_Weapons_Gun.PelletDirection(auStack_e0,pWVar11.pelletSpread);
				fVar42 = fVar41 - UVar54.x;
				fVar45 = fVar50 - UVar54.y;
				fVar47 = fVar51 - UVar54.z;
				pUVar32 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar49 = (pUVar32.forwardVector).x;
				fVar52 = (pUVar32.forwardVector).y;
				fVar48 = (pUVar32.forwardVector).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar46 = SQRT((fVar51 * fVar51 + fVar41 * fVar41 + fVar50 * fVar50) * (fVar48 * fVar48 + fVar49 * fVar49 + fVar52 * fVar52));
				fVar43 = 0.0;
				if (1e-15 <= fVar46) {
					fVar46 = (fVar51 * fVar48 + fVar41 * fVar49 + fVar50 * fVar52) / fVar46;
					if (fVar46 < -1.0) {
						fVar46 = -1.0;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar44 = (double)FUN_05699c10((double)fVar46);
					fVar43 = (float)dVar44 * 57.29578;
				}
				pWVar33 = *ppWVar38;
				if ((pWVar33 == null) || (pWVar33.d == null)) goto code_r0x02a511b0;
				bVar6 = bVar6 & fVar47 * fVar47 + fVar42 * fVar42 + fVar45 * fVar45 < 9.9999994e-11;
				iVar7 = iVar7 + -1;
				bVar34 = bVar34 & fVar43 <= pWVar33.d.pelletSpread + 0.01;
			} while (iVar7 != 0);
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,(bool)(bVar34 & bVar6),"same seed = same pellet pattern, all pellets inside the cone",pMVar28);
			pWVar33 = *ppWVar38;
			if (pWVar33 == null) goto code_r0x02a511b0;
			pWVar33.close = 0;
			pWVar33._far_ = 0;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.left;
			pWVar40 = this._gun_5__2;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar16,pWVar40,0.11,true,true,in_x4);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x18;
			goto code_r0x02a5115c;
		case 0x18:
			this.__1__state = -1;
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,1.5);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar7 = 0x19;
			goto code_r0x02a4f4a8;
		case 0x19:
			this.__1__state = -1;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pWVar33 = this.__8__1;
			pWVar40 = this._gun_5__2;
			pSVar12 = func_0x02600c80(System_Action<int>_TypeInfo);
			pMVar28 = 0x0;
			System_Action<int>.ctor(pSVar12,pWVar33, (longlong)Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass54_0_<Harrow>b__5__, 0x0);
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.ShootTarget(pWVar40,pWVar16,5.0,pSVar12,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x1a;
			break;
		case 0x1a:
			this.__1__state = -1;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.left;
			pWVar40 = this._gun_5__2;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar16,pWVar40,0.11,true,true,in_x4);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x1b;
			goto code_r0x02a5115c;
		case 0x1b:
			this.__1__state = -1;
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,1.5);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar7 = 0x1c;
			goto code_r0x02a4f4a8;
		case 0x1c:
			this.__1__state = -1;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pWVar33 = this.__8__1;
			pWVar40 = this._gun_5__2;
			pSVar12 = func_0x02600c80(System_Action<int>_TypeInfo);
			pMVar28 = 0x0;
			System_Action<int>.ctor(pSVar12,pWVar33, (longlong)Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass54_0_<Harrow>b__6__, 0x0);
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.ShootTarget(pWVar40,pWVar16,30.0,pSVar12,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x1d;
			break;
		case 0x1d:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x02a511b0;
			iVar7 = this.__8__1.close;
			uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar7);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			pSVar15 = System_String.Format("one body shot at 5 m kills (pellet damage {0})",pIVar13);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,99 < iVar7,pSVar15,in_x3);
			pWVar33 = this.__8__1;
			if (pWVar33 == null) goto code_r0x02a511b0;
			iVar7 = pWVar33.close;
			iVar8 = pWVar33._far_;
			uStack_d8 = CONCAT44(uStack_d8._4_4_,iVar8);
			pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_d8);
			if (this.__8__1 == null) goto code_r0x02a511b0;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,this.__8__1._far_ / 0x15);
			pIVar14 = func_0x02600b74(int_TypeInfo,&uStack_c0);
			if (this.__8__1 == null) goto code_r0x02a511b0;
			fStack_114 = (float)this.__8__1.close;
			arg2 = func_0x02600b74(int_TypeInfo,&fStack_114);
			pMVar28 = 0x0;
			pSVar15 = System_String.Format("at 30 m: 21 per pellet that lands ({0} = {1} pellets on the torso; 5 m: {2})",pIVar13,pIVar14,arg2);
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,iVar8 < iVar7 && iVar8 * 0x3cf3cf3d + 0x6186186U < 0xc30c30d,pSVar15, arg2);
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.left;
			pWVar40 = this._gun_5__2;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar24 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar16,pWVar40,0.11,true,true,pMVar28);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar7 = 0x1e;
		code_r0x02a5115c:
			bVar5 = true;
			this.__1__state = iVar7;
			goto LAB_02a51160;
		case 0x1e:
			this.__1__state = -1;
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,2.5);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar7 = 0x1f;
		code_r0x02a4f4a8:
			this.__1__state = iVar7;
			goto code_r0x02a50958;
		case 0x1f:
			this.__1__state = -1;
			if ((this.w == null) || (__this_05 == null)) goto code_r0x02a511b0;
			fVar41 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_00,this._gun_5__2,this.w.right,in_x3);
			this._oneBase_5__11 = fVar41;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pMVar28 = extraout_x1_03;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_04;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar16,1.0,pMVar28);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x20;
			break;
		case 0x20:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x21;
			break;
		case 0x21:
			this.__1__state = -1;
			if ((this.w == null) || (__this_05 == null)) goto code_r0x02a511b0;
			fVar41 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_00,this._gun_5__2,this.w.right,in_x3);
			this._oneFlip_5__12 = fVar41 - this._oneBase_5__11;
			if (this.w == null) goto code_r0x02a511b0;
			pWVar16 = this.w.right;
			pMVar28 = extraout_x1;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar28 = extraout_x1_00;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar16,0.0,pMVar28);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 0x22;
			break;
		case 0x22:
			fVar41 = this._oneFlip_5__12;
			this.__1__state = -1;
			if (fVar41 <= 35.0) {
				bVar5 = false;
			}
			else {
				bVar5 = this._climb1_5__10 * 1.6 < fVar41;
			}
			uStack_d8 = CONCAT44(uStack_d8._4_4_,fVar41);
			pIVar13 = func_0x02600b74(float_TypeInfo,&uStack_d8);
			uStack_c0 = CONCAT44(uStack_c0._4_4_,this._climb1_5__10);
			pIVar14 = func_0x02600b74(float_TypeInfo,&uStack_c0);
			pMVar28 = 0x0;
			pSVar15 = System_String.Format("one-handed it flips up {0:F0}° (two-handed {1:F0}°)",pIVar13,pIVar14);
			if (__this_05 == null) goto code_r0x02a511b0;
			Wardraft_Dev_LongGunSelfTest.Check(__this_05,bVar5,pSVar15,pMVar28);
			if (((this.w == null) || (this._gun_5__2 == null)) || (pWVar16 = this.w.left, pWVar16 == null)) goto code_r0x02a511b0;
			Wardraft_Interaction_HandGrabber.ClearHeld(pWVar16,this._gun_5__2.slide);
			if ((this._gun_5__2 == null) || (this.w == null)) goto code_r0x02a511b0;
			pWVar35 = this._gun_5__2.slide;
			pWVar16 = this.w.left;
			if (pWVar35 == null) goto code_r0x02a511b0;
			pMVar28 = 0x0;
			Wardraft_Weapons_GunSlide.EndInteract(pWVar35,pWVar16,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			if (((this.w == null) || (pWVar17 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this.w,0xb,pMVar28), pWVar17 == null)) || (this.w == null)) goto code_r0x02a511b0;
			pWVar36 = pWVar17._Grabbable_k__BackingField;
			pWVar16 = this.w.right;
			if (pWVar36 == null) goto code_r0x02a511b0;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar36,pWVar16,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			if (this._shells_5__4 == null) goto code_r0x02a511b0;
			pUVar18 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._tubeCap_5__5,  Method_System_Collections_Generic_List<Magazine>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar18,null);
			if (bVar5) {
				if ((this._shells_5__4 == null) || (pUVar19 =  System_Collections_Generic_List<object>.get_Item(this._shells_5__4, this._tubeCap_5__5,  Method_System_Collections_Generic_List<Magazine>_get_Item__), pUVar19 == null)) goto code_r0x02a511b0;
				pUVar18 =  UnityEngine_Component.get_gameObject(pUVar19);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.Destroy(pUVar18);
			}
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.3);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar7 = 0x23;
			break;
		case 0x23:
			bVar5 = false;
			this.__1__state = -1;
			goto LAB_02a51160;
		}
		this.__1__state = iVar7;
		code_r0x02a50958:
		bVar5 = true;
		LAB_02a51160:
		if (*(long *)(lVar3 + 0x28) != lStack_a8) {
			FUN_05699c00();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Harrow>d__54_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Insert>d__46 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1245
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
		LAB_02a51360:
					ThrowNullReferenceException();
				}
				__this_01 = UnityEngine_Component.get_transform(this.mag);
				if ((((this.gun == null) || (pWVar2 = this.gun.magazineWell, pWVar2 == null)) || (__this_02 = pWVar2.socket, __this_02 == null)) || (value = UnityEngine_Transform.get_position(__this_02), __this_01 == null)) goto LAB_02a51360;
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
				if (this.mag == null) goto LAB_02a51360;
				hand = this.hand;
				g = this.mag._Grabbable_k__BackingField;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
				}
				__this_00 = Wardraft_Dev_LongGunSelfTest.Grab(hand,g,in_x2);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Insert>d__46_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<IronSights>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1246
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest <>4__this; // 0x20
	public LongGunSelfTest.World w; // 0x28
	private int[] <>7__wrap1; // 0x30
	private int <>7__wrap2; // 0x38
	private int <id>5__4; // 0x3C
	private Gun <gun>5__5; // 0x40
	private Transform <rear>5__6; // 0x48
	private Transform <front>5__7; // 0x50
	private Vector3 <r>5__8; // 0x58
	private Vector3 <dir>5__9; // 0x64
	private Bullet <bullet>5__10; // 0x70
	private Vector3 <prev>5__11; // 0x78
	private float <miss>5__12; // 0x84
	private float <until>5__13; // 0x88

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
		UnityEngine_Transform_o *pUVar3;
		System_Int32_array **ppSVar4;
		Wardraft_Weapons_Gun_o *pWVar5;
		System_Collections_IEnumerator_o *pSVar6;
		System_Object_array *pSVar7;
		System_Collections_Generic_HashSet_object__o *__this_00;
		System_String_o *pSVar8;
		System_String_array *pSVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *arg2;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar11;
		MethodInfo *extraout_x1;
		System_String_o *in_x2;
		MethodInfo *in_x3;
		uint uVar12;
		int iVar13;
		ulong uVar14;
		UnityEngine_Vector3_StaticFields *pUVar15;
		System_Int32_array *pSVar16;
		Wardraft_Dev_LongGunSelfTest_o *__this_01;
		Wardraft_Interaction_Grabbable_o *__this_02;
		UnityEngine_Transform_o **ppUVar17;
		Wardraft_Weapons_Bullet_o *pWVar18;
		Wardraft_Interaction_HandGrabber_o *hand;
		UnityEngine_Transform_o **ppUVar19;
		Wardraft_Weapons_GunData_o *data;
		Wardraft_Weapons_Bullet_o **ppWVar20;
		ulong uVar21;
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
		float fVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		float fStack_58;
		float fStack_54;

		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_01 == null) || (__this_01.report == null)) goto code_r0x02a51eb4;
			System_Text_StringBuilder.AppendLine(__this_01.report,"6. Iron sights (zeroed at 25 m)");
			pSVar16 = func_0x02600adc(int___TypeInfo,3);
			in_x2 = 0x0;
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar16, _Field_<PrivateImplementationDetails>_5B10CE92F0BB26735E806ACCA27751E9CF0A7859C9D0FCDBD4011C0C5E60C8C9);
			this.__7__wrap1 = pSVar16;
			func_0x026009b8(&this.__7__wrap1,pSVar16);
			uVar12 = 0;
			this.__7__wrap2 = 0;
			break;
		case 1:
			this.__1__state = -1;
			pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar10,1.5);
			this.__2__current = pIVar10;
			func_0x026009b8(&this.__2__current,pIVar10);
			this.__1__state = 2;
			return true;
		case 2:
			this.__1__state = -1;
			if ((this._gun_5__5 == null) || (pUVar3 = UnityEngine_Component.get_transform(this._gun_5__5), pUVar3 == null)) goto code_r0x02a51eb4;
			pUVar3 = UnityEngine_Transform.Find(pUVar3,"SightRear");
			ppUVar17 = &this._rear_5__6;
			*ppUVar17 = pUVar3;
			func_0x026009b8(ppUVar17,pUVar3);
			if ((this._gun_5__5 == null) || (pUVar3 = UnityEngine_Component.get_transform(this._gun_5__5), pUVar3 == null)) goto code_r0x02a51eb4;
			pUVar3 = UnityEngine_Transform.Find(pUVar3,"SightFront");
			ppUVar19 = &this._front_5__7;
			*ppUVar19 = pUVar3;
			func_0x026009b8(ppUVar19,pUVar3);
			pUVar3 = this._rear_5__6;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (bVar2) {
		code_r0x02a51658:
				if (this._gun_5__5 == null) goto code_r0x02a51eb4;
				pSVar8 = UnityEngine_Object.get_name(this._gun_5__5);
				in_x2 = System_String.Concat(pSVar8,": SightRear / SightFront missing");
				if (__this_01 == null) goto code_r0x02a51eb4;
				Wardraft_Dev_LongGunSelfTest.Check(__this_01,false,in_x2,in_x3);
				goto code_r0x02a5184c;
			}
			pUVar3 = *ppUVar19;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (bVar2) goto code_r0x02a51658;
			if (*ppUVar17 == null) goto code_r0x02a51eb4;
			UVar36 = UnityEngine_Transform.get_position(*ppUVar17);
			pUVar3 = this._front_5__7;
			(this._r_5__8).x = UVar36.x;
			(this._r_5__8).y = UVar36.y;
			(this._r_5__8).z = UVar36.z;
			if (pUVar3 == null) goto code_r0x02a51eb4;
			UVar36 = UnityEngine_Transform.get_position(pUVar3);
			if (*ppUVar17 == null) goto code_r0x02a51eb4;
			UVar37 = UnityEngine_Transform.get_position(*ppUVar17);
			fVar28 = UVar36.x - UVar37.x;
			fVar29 = UVar36.y - UVar37.y;
			fVar22 = UVar36.z - UVar37.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar23 = SQRT(fVar22 * fVar22 + fVar28 * fVar28 + fVar29 * fVar29);
			if (fVar23 <= 1e-05) {
				pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar28 = (pUVar15.zeroVector).x;
				fVar29 = (pUVar15.zeroVector).y;
				fVar22 = (pUVar15.zeroVector).z;
			}
			else {
				fVar28 = fVar28 / fVar23;
				fVar29 = fVar29 / fVar23;
				fVar22 = fVar22 / fVar23;
			}
			(this._dir_5__9).x = fVar28;
			(this._dir_5__9).y = fVar29;
			(this._dir_5__9).z = fVar22;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(__this_00,pSVar7, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
			pWVar5 = this._gun_5__5;
			if ((pWVar5 == null) || (pWVar5.muzzle == null)) goto code_r0x02a51eb4;
			data = pWVar5.data;
			UVar36 = UnityEngine_Transform.get_position(pWVar5.muzzle);
			if ((this._gun_5__5 == null) || (pUVar3 = this._gun_5__5.muzzle, pUVar3 == null)) goto code_r0x02a51eb4;
			UVar37 = UnityEngine_Transform.get_forward(pUVar3);
			if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Gun.FireTestBullet(data,UVar36,UVar37,0);
			ppWVar20 = &this._bullet_5__10;
			*ppWVar20 = 0x0;
			func_0x026009b8(ppWVar20,0);
			pSVar7 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			if (pSVar7 == null) goto code_r0x02a51eb4;
			if (0 < (int)pSVar7.Length) {
				uVar21 = 0;
				uVar14 = pSVar7.Length & 0xffffffff;
				do {
					if (uVar14 <= uVar21) goto code_r0x02a51eb8;
					if (__this_00 == null) goto code_r0x02a51eb4;
					pWVar18 = pSVar7[uVar21];
					bVar2 = System_Collections_Generic_HashSet<object>.Contains(__this_00,pWVar18,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
					if (!bVar2) {
						*ppWVar20 = pWVar18;
						func_0x026009b8(ppWVar20,pWVar18);
					}
					uVar12 = (uint)pSVar7.Length;
					uVar14 = (ulong)uVar12;
					uVar21 = uVar21 + 1;
				} while ((long)uVar21 < (long)(int)uVar12);
			}
			pWVar18 = *ppWVar20;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (bVar2) {
				if ((*ppWVar20 == null) || (pUVar3 = UnityEngine_Component.get_transform(*ppWVar20), pUVar3 == null)) goto code_r0x02a51eb4;
				UVar36 = UnityEngine_Transform.get_position(pUVar3);
				fVar22 = UVar36.z;
				fVar29 = UVar36.y;
				fVar28 = UVar36.x;
			}
			else {
				pUVar15 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar28 = (pUVar15.zeroVector).x;
				fVar29 = (pUVar15.zeroVector).y;
				fVar22 = (pUVar15.zeroVector).z;
			}
			(this._prev_5__11).x = fVar28;
			(this._prev_5__11).y = fVar29;
			(this._prev_5__11).z = fVar22;
			this._miss_5__12 = -1.0;
			fVar28 = UnityEngine_Time.get_time();
			this._until_5__13 = fVar28 + 1.0;
		code_r0x02a51c00:
			pWVar18 = this._bullet_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (bVar2) {
				if (this._bullet_5__10 == null) goto code_r0x02a51eb4;
				bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(this._bullet_5__10);
				if ((bVar2) && (fVar28 = UnityEngine_Time.get_time(), fVar28 < this._until_5__13)) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar13 = 3;
					goto code_r0x02a51e84;
				}
			}
			goto code_r0x02a51c70;
		case 3:
			this.__1__state = -1;
			if ((this._bullet_5__10 == null) || (pUVar3 = UnityEngine_Component.get_transform(this._bullet_5__10), pUVar3 == null)) goto code_r0x02a51eb4;
			UVar36 = UnityEngine_Transform.get_position(pUVar3);
			fVar22 = UVar36.z;
			fVar29 = UVar36.y;
			fVar28 = UVar36.x;
			fVar25 = (this._r_5__8).x;
			fVar24 = (this._r_5__8).y;
			fVar23 = (this._r_5__8).z;
			fVar26 = (this._dir_5__9).x;
			fVar27 = (this._dir_5__9).y;
			fVar30 = (this._dir_5__9).z;
			fVar34 = (fVar22 - fVar23) * fVar30 + (fVar28 - fVar25) * fVar26 + (fVar29 - fVar24) * fVar27;
			if (fVar34 < 25.0) {
		code_r0x02a518e0:
				(this._prev_5__11).x = fVar28;
				(this._prev_5__11).y = fVar29;
				(this._prev_5__11).z = fVar22;
				goto code_r0x02a51c00;
			}
			fVar31 = (this._prev_5__11).x;
			fVar32 = (this._prev_5__11).y;
			fVar33 = (this._prev_5__11).z;
			fVar35 = (fVar33 - fVar23) * fVar30 + (fVar31 - fVar25) * fVar26 + (fVar32 - fVar24) * fVar27;
			if (25.0 <= fVar35) goto code_r0x02a518e0;
			fVar35 = (25.0 - fVar35) / (fVar34 - fVar35);
			fVar34 = fVar35;
			if (1.0 < fVar35) {
				fVar34 = 1.0;
			}
			if (fVar35 < 0.0) {
				fVar34 = 0.0;
			}
			fVar25 = (fVar31 + (fVar28 - fVar31) * fVar34) - (fVar25 + fVar26 * 25.0);
			fVar29 = (fVar32 + (fVar29 - fVar32) * fVar34) - (fVar24 + fVar27 * 25.0);
			fVar28 = (fVar33 + (fVar22 - fVar33) * fVar34) - (fVar23 + fVar30 * 25.0);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._miss_5__12 = SQRT(fVar28 * fVar28 + fVar25 * fVar25 + fVar29 * fVar29);
		code_r0x02a51c70:
			if (this._rear_5__6 != null) {
				UVar36 = UnityEngine_Transform.get_position(this._rear_5__6);
				if (this._front_5__7 == null) goto code_r0x02a51eb4;
				UVar37 = UnityEngine_Transform.get_position(this._front_5__7);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar28 = this._miss_5__12;
				if (((this._gun_5__5 == null) || (pSVar8 = UnityEngine_Object.get_name(this._gun_5__5), pSVar8 == null)) || (pSVar9 = System_String.Split(pSVar8,0x5f,0), pSVar9 == null)) goto code_r0x02a51eb4;
				if (1 < (uint)pSVar9.Length) {
					pSVar8 = pSVar9[1];
					fVar29 = UVar36.x - UVar37.x;
					fVar22 = UVar36.y - UVar37.y;
					fVar23 = UVar36.z - UVar37.z;
					fStack_54 = this._miss_5__12 * 100.0;
					pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_54);
					fStack_58 = SQRT(fVar23 * fVar23 + fVar29 * fVar29 + fVar22 * fVar22) * 100.0;
					arg2 = func_0x02600b74(float_TypeInfo,&fStack_58);
					pSVar8 = System_String.Format("{0}: aiming with the sights hits the point of aim at 25 m (off by {1:F1} cm, sight radius {2:F0} cm)",pSVar8,pIVar10,arg2);
					if (__this_01 != null) {
						Wardraft_Dev_LongGunSelfTest.Check(__this_01,0.0 <= fVar28 && fVar28 < 0.025,pSVar8,arg2);
						if (((this.w != null) && (pWVar11 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this.w,this._id_5__4,pSVar8), pWVar11 != null)) && (this.w != null)) {
							__this_02 = pWVar11._Grabbable_k__BackingField;
							hand = this.w.right;
							if (__this_02 != null) {
								Wardraft_Interaction_Grabbable.EndInteract(__this_02,hand,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
								pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar10,0.2);
								this.__2__current = pIVar10;
								func_0x026009b8(&this.__2__current,pIVar10);
								iVar13 = 4;
		code_r0x02a51e84:
								this.__1__state = iVar13;
								return true;
							}
						}
					}
					goto code_r0x02a51eb4;
				}
				goto code_r0x02a51eb8;
			}
			goto code_r0x02a51eb4;
		case 4:
			this.__1__state = -1;
			this._gun_5__5 = 0x0;
			func_0x026009b8(&this._gun_5__5,0);
			this._rear_5__6 = 0x0;
			func_0x026009b8(&this._rear_5__6,0);
			this._front_5__7 = 0x0;
			func_0x026009b8(&this._front_5__7,0);
			this._bullet_5__10 = 0x0;
			(this._dir_5__9).y = 0.0;
			(this._dir_5__9).z = 0.0;
			*(undefined8 *)&(this._r_5__8).z = 0;
			(this._r_5__8).x = 0.0;
			(this._r_5__8).y = 0.0;
			func_0x026009b8(&this._bullet_5__10,0);
			(this._prev_5__11).z = 0.0;
			(this._prev_5__11).x = 0.0;
			(this._prev_5__11).y = 0.0;
		code_r0x02a5184c:
			uVar12 = this.__7__wrap2 + 1;
			this.__7__wrap2 = uVar12;
		}
		ppSVar4 = &this.__7__wrap1;
		pSVar16 = *ppSVar4;
		if (pSVar16 != null) {
			uVar1 = (uint)pSVar16.Length;
			if ((int)uVar1 <= (int)uVar12) {
				*ppSVar4 = 0x0;
				func_0x026009b8(ppSVar4,0);
				return false;
			}
			if (uVar1 <= uVar12) {
		code_r0x02a51eb8:
				ThrowIndexOutOfRangeException();
			}
			iVar13 = pSVar16[(int)uVar12];
			this._id_5__4 = iVar13;
			if (this.w != null) {
				pWVar5 = Wardraft_Dev_LongGunSelfTest_World.Gun(this.w,iVar13,in_x2);
				this._gun_5__5 = pWVar5;
				func_0x026009b8();
				if (__this_01 != null) {
					pSVar6 = Wardraft_Dev_LongGunSelfTest.GrabGun(__this_01,this.w,this._id_5__4,in_x3);
					this.__2__current = pSVar6;
					func_0x026009b8(&this.__2__current,pSVar6);
					this.__1__state = 1;
					return true;
				}
			}
		}
		code_r0x02a51eb4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<IronSights>d__50_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Marten>d__55 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1247
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest <>4__this; // 0x20
	public LongGunSelfTest.World w; // 0x28
	private LongGunSelfTest.<>c__DisplayClass55_0 <>8__1; // 0x30
	private Gun <gun>5__2; // 0x38
	private Magazine <mag>5__3; // 0x40
	private Transform <follower>5__4; // 0x48
	private float <followerRest>5__5; // 0x50
	private Transform <r1>5__6; // 0x58
	private Transform <r2>5__7; // 0x60
	private int <s0>5__8; // 0x68
	private int <c0>5__9; // 0x6C
	private float <base1>5__10; // 0x70
	private float <climbOne3>5__11; // 0x74
	private float <tFirst>5__12; // 0x78
	private float <tLast>5__13; // 0x7C
	private float <stop>5__14; // 0x80
	private GunForegrip <fg>5__15; // 0x88
	private float <base2>5__16; // 0x90
	private float <climbTwo3>5__17; // 0x94
	private int <c1>5__18; // 0x98
	private int <before>5__19; // 0x9C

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
		bool bVar3;
		bool bVar4;
		int iVar5;
		System_Action_ShotInfo__o *__this_00;
		System_Action_o *__this_01;
		Wardraft_Weapons_FireSelector_o *pWVar6;
		Wardraft_Dev_LongGunSelfTest_o *extraout_x0;
		Wardraft_Dev_LongGunSelfTest_o *__this_02;
		Wardraft_Dev_LongGunSelfTest_World_o *pWVar7;
		Wardraft_Weapons_GunSlide_o *pWVar8;
		UnityEngine_Object_o *x;
		System_Collections_IEnumerator_o *pSVar9;
		Wardraft_Weapons_Magazine_o *pWVar10;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar11;
		Il2CppObject *pIVar12;
		Il2CppObject *pIVar13;
		System_String_o *pSVar14;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_Transform_o *pUVar16;
		UnityEngine_GameObject_o *pUVar17;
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
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		MethodInfo *in_x4;
		Wardraft_Dev_LongGunSelfTest___c__DisplayClass55_0_o *pWVar19;
		Wardraft_Weapons_GunData_o *pWVar20;
		Wardraft_Dev_LongGunSelfTest_o *__this_03;
		Wardraft_Weapons_MagazineWell_o *pWVar21;
		Wardraft_Interaction_Grabbable_o *__this_04;
		Wardraft_Dev_LongGunSelfTest___c__DisplayClass55_0_o **ppWVar22;
		Wardraft_Weapons_GunForegrip_o *__this_05;
		Wardraft_Weapons_Gun_o *pWVar23;
		Wardraft_Interaction_HandGrabber_o *pWVar24;
		Wardraft_Weapons_GunForegrip_o **ppWVar25;
		Wardraft_Weapons_Gun_o **ppWVar26;
		Wardraft_Weapons_Magazine_o *y;
		float fVar27;
		float fVar28;
		undefined8 in_d1;
		undefined4 uVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar31;
		undefined1 auVar32 [16];
		float fStack_58;
		float fStack_54;

		auVar32._8_8_ = method;
		auVar32._0_8_ = this;
		uVar29 = (undefined4)((ulong)in_d1 >> 0x20);
		pMVar18 = auVar32._8_8_;
		__this_02 = auVar32._0_8_;
		if (0x16 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar19 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass55_0_TypeInfo);
			System_Object.ctor(pWVar19);
			ppWVar22 = &this.__8__1;
			*ppWVar22 = pWVar19;
			func_0x026009b8(ppWVar22,pWVar19);
			if ((__this_03 != null) && (__this_03.report != null)) {
				pMVar18 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_03.report,"2. Marten C5 (5.56 carbine, offline)");
				if (this.w != null) {
					pWVar23 = Wardraft_Dev_LongGunSelfTest_World.Gun(this.w,0xc,pMVar18);
					ppWVar26 = &this._gun_5__2;
					*ppWVar26 = pWVar23;
					func_0x026009b8(ppWVar26,pWVar23);
					if (this.w != null) {
						pWVar10 = Wardraft_Dev_LongGunSelfTest_World.Mag(this.w,0xe,pMVar18);
						this._mag_5__3 = pWVar10;
						func_0x026009b8(&this._mag_5__3,pWVar10);
						pWVar19 = this.__8__1;
						if (pWVar19 != null) {
							pWVar19.shots = 0;
							pWVar19.clicks = 0;
							pWVar23 = *ppWVar26;
							__this_00 =  func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
							System_Action<ShotInfo>.ctor(__this_00,pWVar19, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass55_0_<Marten>b__0__, 0x0);
							if (pWVar23 != null) {
								Wardraft_Weapons_Gun.add_Fired(pWVar23,__this_00);
								pWVar23 = *ppWVar26;
								pWVar19 = *ppWVar22;
								__this_01 = func_0x02600c80(System_Action_TypeInfo);
								pMVar18 = 0x0;
								System_Action.ctor(__this_01,pWVar19, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass55_0_<Marten>b__1__);
								if (pWVar23 != null) {
									Wardraft_Weapons_Gun.add_DryFired(pWVar23,__this_01);
									pSVar9 = Wardraft_Dev_LongGunSelfTest.GrabGun(__this_03,this.w,0xc,pMVar18);
									this.__2__current = pSVar9;
									func_0x026009b8(&this.__2__current,pSVar9);
									this.__1__state = 1;
									return true;
								}
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (this._gun_5__2 != null) {
				pMVar18 = 0x0;
				fVar28 = (float)Wardraft_Combat_WeaponDamage.Compute(this._gun_5__2.data,0,1,5.0);
				pWVar10 = this._mag_5__3;
				if (pWVar10 != null) {
					if ((pWVar10.capacity == 0x1e) && (pWVar10._Rounds_k__BackingField == 0x1e)) {
						if (fVar28 == 8.26766e-44) {
							if ((this._gun_5__2 == null) || (pWVar20 = this._gun_5__2.data, pWVar20 == null)) break;
							if (pWVar20.roundsPerMinute == 444.0) {
								bVar3 = pWVar20.fireMode == 0;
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
					fStack_54 = fVar28;
					pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_54);
					pSVar14 = System_String.Format("30-rd mag (real-life capacity), {0} dmg at 5 m (2 body hits), semi, max 444 rpm",pIVar12);
					if (__this_03 != null) {
						Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,pSVar14,pMVar18);
						if ((this._mag_5__3 != null) && (pUVar16 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar16 != null)) {
							pUVar16 = UnityEngine_Transform.Find(pUVar16,"Follower");
							this._follower_5__4 = pUVar16;
							func_0x026009b8(&this._follower_5__4,pUVar16);
							if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar21 = this._gun_5__2.magazineWell, pWVar21 != null)) {
				pWVar10 = pWVar21._Current_k__BackingField;
				y = this._mag_5__3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pWVar10,y);
				if (__this_03 != null) {
					Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,"mag inserted",in_x3);
					if (((this.w != null) && (this._mag_5__3 != null)) && (pWVar24 = this.w.left, pWVar24 != null)) {
						Wardraft_Interaction_HandGrabber.ClearHeld(pWVar24, this._mag_5__3._Grabbable_k__BackingField);
						if (this.w != null) {
							pWVar24 = this.w.left;
							pWVar23 = this._gun_5__2;
							if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar9 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar24,pWVar23,0.09,true,true,in_x4);
							this.__2__current = pSVar9;
							func_0x026009b8(&this.__2__current,pSVar9);
							iVar5 = 3;
							goto code_r0x02a52f24;
						}
					}
				}
			}
			break;
		case 3:
			this.__1__state = -1;
			if (this._gun_5__2 == null) break;
			pWVar10 = this._mag_5__3;
			if (this._gun_5__2._HasRoundChambered_k__BackingField == false) {
				if (pWVar10 == null) break;
				bVar3 = false;
			}
			else {
				if (pWVar10 == null) break;
				bVar3 = pWVar10._Rounds_k__BackingField == 0x1d;
			}
			fStack_54 = (float)pWVar10._Rounds_k__BackingField;
			pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_54);
			pSVar14 = System_String.Format("charging handle: chambered, 29 in the mag ({0})",pIVar12);
			if (__this_03 == null) break;
			Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,pSVar14,in_x3);
			if (this._gun_5__2 == null) break;
			pWVar6 = this._gun_5__2.selector;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
			if (bVar3) {
				if ((this._gun_5__2 == null) || (pWVar6 = this._gun_5__2.selector, pWVar6 == null)) break;
				bVar2 = Wardraft_Weapons_FireSelector.get_Mode(pWVar6);
				if (bVar2 != 1) goto code_r0x02a53348;
				if (this._gun_5__2 == null) break;
				iVar5 = Wardraft_Weapons_Gun.get_CurrentFireMode(this._gun_5__2);
				bVar3 = iVar5 == 0;
			}
			else {
		code_r0x02a53348:
				bVar3 = false;
			}
			Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,"selector starts on Semi (Safe / Semi only)",in_x3);
			if (this.w == null) break;
			pWVar24 = this.w.right;
			pMVar18 = extraout_x1_08;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_09;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar24,1.0,pMVar18);
			pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar12,0.5);
			this.__2__current = pIVar12;
			func_0x026009b8(&this.__2__current,pIVar12);
			iVar5 = 4;
			goto code_r0x02a534ac;
		case 4:
			this.__1__state = -1;
			if (this.w == null) break;
			pWVar24 = this.w.right;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_00;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar24,0.0,pMVar18);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 5;
			goto code_r0x02a534ac;
		case 5:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				fVar28 = (float)this.__8__1.shots;
				fStack_54 = fVar28;
				pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_54);
				pSVar14 = System_String.Format("Semi: holding the trigger fires once ({0})",pIVar12);
				if (__this_03 != null) {
					Wardraft_Dev_LongGunSelfTest.Check(__this_03,fVar28 == 1.4013e-45,pSVar14,in_x3);
					if (this.w != null) {
						pWVar24 = this.w.right;
						if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Dev_LongGunSelfTest.Flick(pWVar24,1,pSVar14);
						this.__2__current = pSVar9;
						func_0x026009b8(&this.__2__current,pSVar9);
						iVar5 = 6;
		code_r0x02a52f24:
						this.__1__state = iVar5;
						return true;
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar6 = this._gun_5__2.selector, pWVar6 != null)) {
				bVar2 = Wardraft_Weapons_FireSelector.get_Mode(pWVar6);
				if (bVar2 == 1) {
					if (this._gun_5__2 == null) break;
					bVar3 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__2);
					bVar3 = !bVar3;
				}
				else {
					bVar3 = false;
				}
				if (__this_03 != null) {
					pSVar14 = "(v39 C1) thumbstick up: still Semi (no Safe)";
					Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,"(v39 C1) thumbstick up: still Semi (no Safe)",in_x3);
					pWVar19 = this.__8__1;
					if (pWVar19 != null) {
						iVar5 = pWVar19.clicks;
						this._s0_5__8 = pWVar19.shots;
						this._c0_5__9 = iVar5;
						if (this._gun_5__2 != null) {
							this._gun_5__2._FireSwitch_k__BackingField = true;
							if (this.w != null) {
								pWVar24 = this.w.right;
								if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar9 = Wardraft_Dev_LongGunSelfTest.Flick(pWVar24,1,pSVar14);
								this.__2__current = pSVar9;
								func_0x026009b8(&this.__2__current,pSVar9);
								iVar5 = 7;
								goto code_r0x02a52f24;
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if ((this._gun_5__2 != null) && (pWVar6 = this._gun_5__2.selector, pWVar6 != null)) {
				bVar2 = Wardraft_Weapons_FireSelector.get_Mode(pWVar6);
				if (bVar2 == 1) {
					if (this._gun_5__2 == null) break;
					bVar3 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__2);
					bVar3 = !bVar3;
				}
				else {
					bVar3 = false;
				}
				if (__this_03 != null) {
					pSVar14 = "(v39 C1) even a flick with the switch never reaches the old Safe position";
					Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,"(v39 C1) even a flick with the switch never reaches the old Safe position",in_x3);
					if (this._gun_5__2 != null) {
						this._gun_5__2._FireSwitch_k__BackingField = false;
						if (this.w != null) {
							pWVar24 = this.w.right;
							if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar9 = Wardraft_Dev_LongGunSelfTest.Flick(pWVar24,-1,pSVar14);
							this.__2__current = pSVar9;
							func_0x026009b8(&this.__2__current,pSVar9);
							iVar5 = 8;
							goto code_r0x02a534ac;
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if ((this._gun_5__2 == null) || (pWVar6 = this._gun_5__2.selector, pWVar6 == null)) break;
			bVar2 = Wardraft_Weapons_FireSelector.get_Mode(pWVar6);
			if (bVar2 == 1) {
				pWVar19 = this.__8__1;
				if (pWVar19 == null) break;
				if (pWVar19.shots != this._s0_5__8) goto code_r0x02a52c60;
				bVar3 = pWVar19.clicks == this._c0_5__9;
			}
			else {
		code_r0x02a52c60:
				bVar3 = false;
			}
			if (__this_03 == null) break;
			Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,"thumbstick down: Semi (semi only)",in_x3);
			pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar12,1.0);
			this.__2__current = pIVar12;
			func_0x026009b8(&this.__2__current,pIVar12);
			iVar5 = 9;
			goto code_r0x02a534ac;
		case 9:
			this.__1__state = -1;
			if ((this.w == null) || (__this_03 == null)) break;
			fVar28 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_02,this._gun_5__2,this.w.right,in_x3);
			this._base1_5__10 = fVar28;
			this._climbOne3_5__11 = 0.0;
			this._tFirst_5__12 = -1.0;
			this._tLast_5__13 = -1.0;
			if (this.__8__1 == null) break;
			this._s0_5__8 = this.__8__1.shots;
			fVar28 = UnityEngine_Time.get_time();
			this._stop_5__14 = fVar28 + 3.0;
			goto code_r0x02a527f0;
		case 10:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar24 = this.w.right;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_01;
				}
				Wardraft_Dev_LongGunSelfTest.Trigger(pWVar24,0.0,pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 0xb;
				goto code_r0x02a534ac;
			}
			break;
		case 0xb:
			pWVar19 = this.__8__1;
			this.__1__state = -1;
			if (pWVar19 == null) break;
			if (this._before_5__19 < pWVar19.shots) {
				if (this._tFirst_5__12 < 0.0) {
					fVar28 = UnityEngine_Time.get_time();
					this._tFirst_5__12 = fVar28;
				}
				fVar28 = UnityEngine_Time.get_time();
				pWVar19 = this.__8__1;
				this._tLast_5__13 = fVar28;
				__this_02 = extraout_x0;
				if (pWVar19 == null) break;
			}
			if (pWVar19.shots - this._s0_5__8 < 4) {
				if ((this.w == null) || (__this_03 == null)) break;
				fVar28 = this._climbOne3_5__11;
				fVar27 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_02,this._gun_5__2,this.w.right,in_x3);
				fVar27 = fVar27 - this._base1_5__10;
				if (fVar28 <= fVar27) {
					fVar28 = fVar27;
				}
				this._climbOne3_5__11 = fVar28;
			}
		code_r0x02a527f0:
			pWVar19 = this.__8__1;
			if (pWVar19 == null) break;
			if (pWVar19.shots - this._s0_5__8 < 5) {
				fVar28 = UnityEngine_Time.get_time();
				pWVar19 = this.__8__1;
				if (fVar28 < this._stop_5__14) {
					if (pWVar19 == null) break;
					this._before_5__19 = pWVar19.shots;
					if (this.w == null) break;
					pWVar24 = this.w.right;
					pMVar18 = extraout_x1_02;
					if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar18 = extraout_x1_03;
					}
					Wardraft_Dev_LongGunSelfTest.Trigger(pWVar24,1.0,pMVar18);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar5 = 10;
					goto code_r0x02a534ac;
				}
				if (pWVar19 == null) break;
			}
			iVar5 = pWVar19.shots;
			iVar1 = this._s0_5__8;
			fVar28 = this._tLast_5__13 - this._tFirst_5__12;
			fStack_54 = fVar28;
			pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_54);
			fStack_58 = 0.5405405;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_58);
			pMVar18 = 0x0;
			pSVar14 = System_String.Format("semi spam: 5 shots in {0:F2} s (444 rpm cap = at least {1:F2} s)",pIVar12,pIVar13);
			if (__this_03 != null) {
				Wardraft_Dev_LongGunSelfTest.Check(__this_03,(iVar5 - iVar1 == 5 && 0.5135135 <= fVar28) && fVar28 <= 0.8405405, pSVar14,pMVar18);
				if (this._gun_5__2 != null) {
					ppWVar25 = &this._fg_5__15;
					*ppWVar25 = this._gun_5__2.foregrip;
					func_0x026009b8(ppWVar25);
					if ((this.w != null) && (pWVar24 = this.w.left, pWVar24 != null)) {
						pUVar16 = UnityEngine_Component.get_transform(pWVar24);
						if ((*ppWVar25 != null) && (pUVar15 = UnityEngine_Component.get_transform(*ppWVar25), pUVar15 != null)) {
							UVar31 = UnityEngine_Transform.get_position(pUVar15);
							if ((*ppWVar25 != null) && (pUVar15 = UnityEngine_Component.get_transform(*ppWVar25), pUVar15 != null)) {
								UVar30 = UnityEngine_Transform.get_forward(pUVar15);
								if (pUVar16 != null) {
									value.z = UVar31.z + UVar30.z * 0.06;
									value.y = UVar31.y + UVar30.y * 0.06;
									value.x = UVar31.x + UVar30.x * 0.06;
									UnityEngine_Transform.set_position(pUVar16,value);
									if ((this.w != null) && (this._fg_5__15 != null)) {
										Wardraft_Weapons_GunForegrip.BeginInteract(this._fg_5__15,this.w.left);
										pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar12,1.2);
										this.__2__current = pIVar12;
										func_0x026009b8(&this.__2__current,pIVar12);
										iVar5 = 0xc;
		code_r0x02a534ac:
										this.__1__state = iVar5;
										return true;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((this.w == null) || (__this_03 == null)) break;
			fVar28 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_02,this._gun_5__2,this.w.right,in_x3);
			this._base2_5__16 = fVar28;
			this._climbTwo3_5__17 = 0.0;
			if (this.__8__1 == null) break;
			this._s0_5__8 = this.__8__1.shots;
			fVar28 = UnityEngine_Time.get_time();
			this._stop_5__14 = fVar28 + 3.0;
			goto code_r0x02a528c4;
		case 0xd:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar24 = this.w.right;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1;
				}
				Wardraft_Dev_LongGunSelfTest.Trigger(pWVar24,0.0,pMVar18);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 0xe;
				goto code_r0x02a534ac;
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if ((this.w == null) || (__this_03 == null)) break;
			fVar28 = this._climbTwo3_5__17;
			fVar27 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_02,this._gun_5__2,this.w.right,in_x3);
			fVar27 = fVar27 - this._base2_5__16;
			if (fVar28 <= fVar27) {
				fVar28 = fVar27;
			}
			this._climbTwo3_5__17 = fVar28;
		code_r0x02a528c4:
			if (this.__8__1 == null) break;
			if ((2 < this.__8__1.shots - this._s0_5__8) || (fVar28 = UnityEngine_Time.get_time(), this._stop_5__14 <= fVar28)) {
				if (this.w != null) {
					__this_05 = this._fg_5__15;
					pWVar24 = this.w.left;
					if (__this_05 != null) {
						Wardraft_Weapons_GunForegrip.EndInteract(__this_05,pWVar24,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
						if (this.__8__1 != null) {
							fStack_54 = this._climbTwo3_5__17;
							if (this.__8__1.shots - this._s0_5__8 == 3) {
								bVar3 = fStack_54 < this._climbOne3_5__11;
							}
							else {
								bVar3 = false;
							}
							pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_54);
							fStack_58 = this._climbOne3_5__11;
							pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_58);
							pMVar18 = 0x0;
							pSVar14 = System_String.Format("two-handed string steadier ({0:F1} deg vs {1:F1} deg one-handed over 3 shots)",pIVar12,pIVar13);
							Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,pSVar14,pMVar18);
							pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar12,1.2);
							this.__2__current = pIVar12;
							func_0x026009b8(&this.__2__current,pIVar12);
							iVar5 = 0xf;
							goto code_r0x02a534ac;
						}
					}
				}
				break;
			}
			if (this.w == null) break;
			pWVar24 = this.w.right;
			pMVar18 = extraout_x1_04;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_05;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar24,1.0,pMVar18);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 0xd;
			goto code_r0x02a534ac;
		case 0xf:
			this.__1__state = -1;
			fVar28 = UnityEngine_Time.get_time();
			this._stop_5__14 = fVar28 + 8.0;
			goto code_r0x02a529f0;
		case 0x10:
			this.__1__state = -1;
		code_r0x02a529f0:
			fVar28 = UnityEngine_Time.get_time();
			if (this._stop_5__14 <= fVar28) {
		code_r0x02a52a6c:
				pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar12,0.2);
				this.__2__current = pIVar12;
				func_0x026009b8(&this.__2__current,pIVar12);
				iVar5 = 0x11;
			}
			else {
				if (this._gun_5__2 == null) break;
				if (this._gun_5__2._HasRoundChambered_k__BackingField == false) {
					if (this._mag_5__3 == null) break;
					if (this._mag_5__3._Rounds_k__BackingField < 1) goto code_r0x02a52a6c;
				}
				if (this.w == null) break;
				pWVar24 = this.w.right;
				pMVar18 = extraout_x1_06;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_07;
				}
				pSVar9 = Wardraft_Dev_LongGunSelfTest.Pull(pWVar24,pMVar18);
				this.__2__current = pSVar9;
				func_0x026009b8(&this.__2__current,pSVar9);
				iVar5 = 0x10;
			}
			goto code_r0x02a534ac;
		case 0x11:
			this.__1__state = -1;
			if (this._gun_5__2 != null) {
				x =  UnityEngine_Component.GetComponentInChildren<object>(this._gun_5__2,  Method_UnityEngine_Component_GetComponentInChildren<GunBoltVisual>__);
				if (this._gun_5__2 != null) {
					bVar3 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gun_5__2);
					if (bVar3) {
						if ((this._gun_5__2 == null) || (pWVar8 = this._gun_5__2.slide, pWVar8 == null)) break;
						fVar28 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar8);
						uVar29 = 0;
						bVar3 = fVar28 < 0.05;
					}
					else {
						bVar3 = false;
					}
					if (this.__8__1 != null) {
						fStack_54 = (float)this.__8__1.shots;
						pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_54);
						if ((this._gun_5__2 != null) && (pWVar8 = this._gun_5__2.slide, pWVar8 != null)) {
							fStack_58 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar8);
							pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_58);
							pMVar18 = 0x0;
							pSVar14 = System_String.Format("empty after 30 rounds ({0}): bolt locked back, charging handle stays forward ({1:F2})",pIVar12,pIVar13);
							if (__this_03 != null) {
								Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,pSVar14,pMVar18);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(x,null);
								if (bVar3) {
									bVar3 = true;
								}
								else {
									if ((x == null) || (pUVar16 = UnityEngine_Component.get_transform(x), pUVar16 == null)) break;
									UVar31 = UnityEngine_Transform.get_localPosition(pUVar16);
									bVar3 = UVar31.z < -0.121999994;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Equality(x,null);
								pSVar14 = "no visible bolt in this model (closed dust cover): lock-back shown by the charging handle / sound only";
								if (!bVar4) {
									if ((x == null) || (pUVar16 = UnityEngine_Component.get_transform(x), pUVar16 == null)) break;
									UVar31 = UnityEngine_Transform.get_localPosition(pUVar16);
									fStack_54 = UVar31.z;
									pIVar12 =  func_0x02600b74(UVar31.x,CONCAT44(uVar29,UVar31.y),float_TypeInfo, &fStack_54);
									pSVar14 = System_String.Format("the bolt carrier is held back in the port (z {0:F3})",pIVar12);
								}
								Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,pSVar14,pMVar18);
								if (this._mag_5__3 != null) {
									if (this._mag_5__3._Rounds_k__BackingField == 0) {
										if ((this._r1_5__6 == null) || (pUVar17 = UnityEngine_Component.get_gameObject(this._r1_5__6), pUVar17 == null)) break;
										bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar17);
										if (bVar3) {
											bVar3 = false;
										}
										else {
											if ((this._r2_5__7 == null) || (pUVar17 = UnityEngine_Component.get_gameObject(this._r2_5__7), pUVar17 == null)) break;
											bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar17);
											if (bVar3) {
												bVar3 = false;
											}
											else {
												if (this._follower_5__4 == null) break;
												UVar31 = UnityEngine_Transform.get_localPosition(this._follower_5__4);
												bVar3 = ABS(UVar31.y - this._followerRest_5__5) < 0.0005;
											}
										}
										if (__this_03 == null) break;
									}
									else {
										bVar3 = false;
									}
									Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,"empty mag: no rounds shown, the follower is up at the lips",pMVar18);
									if (this.__8__1 != null) {
										this._c1_5__18 = this.__8__1.clicks;
										if (this.w != null) {
											pWVar24 = this.w.right;
											pMVar18 = extraout_x1_10;
											if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar18 = extraout_x1_11;
											}
											pSVar9 = Wardraft_Dev_LongGunSelfTest.Pull(pWVar24,pMVar18);
											this.__2__current = pSVar9;
											func_0x026009b8(&this.__2__current,pSVar9);
											iVar5 = 0x12;
											goto code_r0x02a534ac;
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (__this_03 != null)) {
				Wardraft_Dev_LongGunSelfTest.Check(__this_03,this.__8__1.clicks == this._c1_5__18,"locked open: no click",in_x3);
				if (this._gun_5__2 != null) {
					pWVar21 = this._gun_5__2.magazineWell;
					if (pWVar21 != null) {
						Wardraft_Weapons_MagazineWell.Eject(pWVar21,UnityEngine_Vector3.zeroVector);
						pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar12,0.5);
						this.__2__current = pIVar12;
						func_0x026009b8(&this.__2__current,pIVar12);
						iVar5 = 0x13;
						goto code_r0x02a534ac;
					}
				}
			}
			break;
		case 0x13:
			pWVar7 = this.w;
			this.__1__state = -1;
			if (pWVar7 != null) {
				pWVar24 = pWVar7.left;
				pWVar23 = this._gun_5__2;
				pWVar10 = Wardraft_Dev_LongGunSelfTest_World.Mag(pWVar7,0xf,in_x2);
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo);
				}
				pSVar9 = Wardraft_Dev_LongGunSelfTest.Insert(pWVar24,pWVar23,pWVar10,0.35,in_x3);
				this.__2__current = pSVar9;
				func_0x026009b8(&this.__2__current,pSVar9);
				iVar5 = 0x14;
				goto code_r0x02a534ac;
			}
			break;
		case 0x14:
			pWVar7 = this.w;
			this.__1__state = -1;
			if (pWVar7 != null) {
				pWVar24 = pWVar7.left;
				pWVar10 = Wardraft_Dev_LongGunSelfTest_World.Mag(pWVar7,0xf,in_x2);
				if ((pWVar10 != null) && (pWVar24 != null)) {
					Wardraft_Interaction_HandGrabber.ClearHeld(pWVar24, pWVar10._Grabbable_k__BackingField);
					if ((this._gun_5__2 != null) && (pWVar8 = this._gun_5__2.slide, pWVar8 != null)) {
						Wardraft_Weapons_GunSlide.ReleaseLock(pWVar8);
						pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar12,0.3);
						this.__2__current = pIVar12;
						func_0x026009b8(&this.__2__current,pIVar12);
						iVar5 = 0x15;
						goto code_r0x02a534ac;
					}
				}
			}
			break;
		case 0x15:
			this.__1__state = -1;
			if (this._gun_5__2 == null) break;
			bVar3 = Wardraft_Weapons_Gun.get_SlideLockedBack(this._gun_5__2);
			if (bVar3) {
		code_r0x02a52d54:
				bVar3 = false;
			}
			else {
				if (this._gun_5__2 == null) break;
				if (this._gun_5__2._HasRoundChambered_k__BackingField == false) goto code_r0x02a52d54;
				if ((this.w == null) || (pWVar10 = Wardraft_Dev_LongGunSelfTest_World.Mag(this.w,0xf,in_x2), pWVar10 == null)) break;
				bVar3 = pWVar10._Rounds_k__BackingField == 0x1d;
			}
			if (__this_03 == null) break;
			pSVar14 = "new mag + bolt release: chambered";
			Wardraft_Dev_LongGunSelfTest.Check(__this_03,bVar3,"new mag + bolt release: chambered",in_x3);
			if (((this.w == null) || (pWVar11 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this.w,0xc,pSVar14), pWVar11 == null)) || (this.w == null)) break;
			__this_04 = pWVar11._Grabbable_k__BackingField;
			pWVar24 = this.w.right;
			if (__this_04 == null) break;
			Wardraft_Interaction_Grabbable.EndInteract(__this_04,pWVar24,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar12,0.3);
			this.__2__current = pIVar12;
			func_0x026009b8(&this.__2__current,pIVar12);
			iVar5 = 0x16;
			goto code_r0x02a534ac;
		case 0x16:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Marten>d__55_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Network>d__58 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1248
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest <>4__this; // 0x20
	public LongGunSelfTest.World A; // 0x28
	private LongGunSelfTest.World <B>5__2; // 0x30
	private Gun <gA>5__3; // 0x38
	private Gun <gB>5__4; // 0x40
	private NetworkedGrabbable <s1>5__5; // 0x48
	private NetworkedGrabbable <s2>5__6; // 0x50
	private int <id1>5__7; // 0x58
	private int <id2>5__8; // 0x5C
	private int <tube0>5__9; // 0x60
	private float <maxB>5__10; // 0x64
	private List<Quaternion> <aBullets>5__11; // 0x68
	private List<Quaternion> <bBullets>5__12; // 0x70
	private HashSet<Bullet> <beforeB>5__13; // 0x78
	private HashSet<Bullet> <seen>5__14; // 0x80
	private float <until>5__15; // 0x88
	private int <dryB>5__16; // 0x8C
	private Gun <mA>5__17; // 0x90
	private Gun <tA>5__18; // 0x98
	private LongGunSelfTest.World <C>5__19; // 0xA0
	private NetworkedGrabbable[] <>7__wrap19; // 0xA8
	private int <>7__wrap20; // 0xB0
	private NetworkedGrabbable <s>5__22; // 0xB8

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
		long lVar3;
		bool bVar4;
		byte bVar5;
		bool bVar6;
		Wardraft_Weapons_FireSelector_o *pWVar7;
		System_Collections_Generic_HashSet_object__o *pSVar8;
		System_Object_array *pSVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		System_Collections_IEnumerator_o *pSVar12;
		Wardraft_Weapons_Gun_o *pWVar13;
		long lVar14;
		Wardraft_Dev_LongGunSelfTest_World_o *pWVar15;
		Il2CppObject *pIVar16;
		System_String_o *pSVar17;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		Wardraft_Weapons_Magazine_o *pWVar18;
		Wardraft_Network_Items_ItemNetwork_o *pWVar19;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar20;
		undefined8 uVar21;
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
		System_String_o *in_x2;
		MethodInfo *pMVar22;
		MethodInfo *in_x3;
		MethodInfo *method_00;
		int iVar23;
		uint uVar24;
		ulong uVar25;
		Wardraft_Weapons_MagazineWell_o *pWVar26;
		Wardraft_Weapons_Gun_o *pWVar27;
		UnityEngine_Quaternion_array *pUVar28;
		Wardraft_Weapons_TubeMagazine_o *pWVar29;
		Wardraft_Weapons_TubeMagazine_o *pWVar30;
		Wardraft_Network_Items_NetworkedGrabbable_array *pWVar31;
		Wardraft_Dev_LongGunSelfTest_o *__this_00;
		Wardraft_Weapons_GunSlide_o *pWVar32;
		Wardraft_Interaction_HandGrabber_o *pWVar33;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar34;
		Wardraft_Weapons_Gun_o **ppWVar35;
		UnityEngine_Component_o *pUVar36;
		Wardraft_Network_Items_NetworkedGun_o *pWVar37;
		Wardraft_Interaction_Grabbable_o *pWVar38;
		Wardraft_Weapons_Magazine_o *pWVar39;
		Wardraft_Weapons_Gun_o **ppWVar40;
		System_Collections_Generic_List_Quaternion__o *pSVar41;
		ulong uVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar48;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1a0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_170;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		undefined8 uStack_128;
		System_Collections_Generic_List_Enumerator_T__o SStack_120;
		undefined8 uStack_108;
		System_Collections_Generic_List_T__o *pSStack_100;
		undefined7 uStack_f8;
		undefined1 uStack_f1;
		undefined7 uStack_f0;
		undefined1 uStack_e9;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined7 uStack_d8;
		undefined1 uStack_d1;
		undefined7 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined4 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined4 uStack_a0;
		long lStack_98;

		lVar3 = tpidr_el0;
		lStack_98 = *(long *)(lVar3 + 0x28);
		SStack_120._index = 0;
		SStack_120._version = 0;
		SStack_120._list = 0x0;
		uStack_108 = 0;
		SStack_120._current = 0x0;
		SStack_140._index = 0;
		SStack_140._version = 0;
		SStack_140._list = 0x0;
		uStack_128 = 0;
		SStack_140._current = 0x0;
		if (0x1d < (uint)this.__1__state) {
			bVar6 = false;
			goto LAB_02a55920;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_00 == null) || (__this_00.report == null)) goto LAB_02a55960;
			System_Text_StringBuilder.AppendLine(__this_00.report,"5. Networking (3 simulated players, 40 ms)");
			origin.z = 6000.0;
			origin.x = 6100.0;
			origin.y = 300.0;
			pWVar15 = Wardraft_Dev_LongGunSelfTest.MakeWorld(__this_00,"B",2,origin,in_x3);
			this._B_5__2 = pWVar15;
			func_0x026009b8();
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.8);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			bVar6 = true;
			this.__1__state = 1;
			goto LAB_02a55920;
		case 1:
			this.__1__state = -1;
			if (((__this_00 == null) || (this.A == null)) || (__this_00.server == null)) goto LAB_02a55960;
			Wardraft_Dev_FakeItemServer.Join(__this_00.server,this.A.client);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.2);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 2;
			break;
		case 2:
			this.__1__state = -1;
			if (((__this_00 == null) || (this._B_5__2 == null)) || (__this_00.server == null)) goto LAB_02a55960;
			Wardraft_Dev_FakeItemServer.Join(__this_00.server,this._B_5__2.client);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.8);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 3;
			break;
		case 3:
			this.__1__state = -1;
			if (this.A == null) goto LAB_02a55960;
			pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this.A,0xb,in_x2);
			ppWVar40 = &this._gA_5__3;
			*ppWVar40 = pWVar13;
			func_0x026009b8(ppWVar40,pWVar13);
			if (this._B_5__2 == null) goto LAB_02a55960;
			pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._B_5__2,0xb,in_x2);
			ppWVar35 = &this._gB_5__4;
			*ppWVar35 = pWVar13;
			func_0x026009b8(ppWVar35,pWVar13);
			pWVar13 = *ppWVar35;
			if ((((pWVar13 == null) || (pWVar13.tube == null)) || (pWVar27 = *ppWVar40, pWVar27 == null)) || (pWVar27.tube == null)) goto LAB_02a55960;
			iVar23 = pWVar13.tube._Rounds_k__BackingField;
			if (iVar23 == pWVar27.tube._Rounds_k__BackingField) {
				bVar6 = (pWVar13._HasRoundChambered_k__BackingField == false) != (pWVar27._HasRoundChambered_k__BackingField != false);
			}
			else {
				bVar6 = false;
			}
			pSStack_100 = CONCAT44(pSStack_100._4_4_,iVar23);
			pIVar16 = func_0x02600b74(int_TypeInfo,&pSStack_100);
			if ((*ppWVar40 == null) || (pWVar29 = (*ppWVar40).tube, pWVar29 == null)) goto LAB_02a55960;
			uStack_e0 = CONCAT44(uStack_e0._4_4_,pWVar29._Rounds_k__BackingField);
			arg1 = func_0x02600b74(int_TypeInfo,&uStack_e0);
			if (*ppWVar35 == null) goto LAB_02a55960;
			uStack_b0 = CONCAT71(uStack_b0._1_7_,(*ppWVar35)._HasRoundChambered_k__BackingField);
			arg2 = func_0x02600b74(bool_TypeInfo,&uStack_b0);
			pSVar17 = System_String.Format("join: B gets A's shotgun state (tube {0}/{1}, chamber {2})",pIVar16,arg1,arg2);
			if (__this_00 == null) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,pSVar17,arg2);
			pSVar12 = Wardraft_Dev_LongGunSelfTest.GrabGun(__this_00,this.A,0xb,arg2);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar23 = 4;
			break;
		case 4:
			pWVar15 = this.A;
			this.__1__state = -1;
			if (pWVar15 == null) goto LAB_02a55960;
			pWVar19 = pWVar15.core;
			fVar43 = (pWVar15.origin).x;
			fVar44 = (pWVar15.origin).y;
			fVar45 = (pWVar15.origin).z;
			uStack_b0 = 0;
			uStack_a8 = 0;
			uStack_a0 = 0;
			pSStack_100 = 0x0;
			uStack_f8 = 0;
			uStack_f1 = 0;
			uStack_f0 = 0;
			if (pWVar19 == null) goto LAB_02a55960;
			UVar47.x = fVar43 + -1.0;
			UVar47.z = fVar45 + 3.0;
			WStack_170.exactPose = true;
			WStack_170.grabWith._1_7_ = 0;
			WStack_170._25_8_ = 0;
			UVar47.y = fVar44 + 0.05;
			WStack_170.chambered = false;
			WStack_170._17_3_ = 0;
			WStack_170.rounds = -1;
			WStack_170.insertMag = 0x0;
			WStack_170.holdStill = false;
			WStack_170._1_3_ = 0;
			WStack_170.tag = 0;
			WStack_170.reserve._0_1_ = 0;
			WStack_170._41_7_ = 0;
			pWVar20 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar19,"Harrow12Shell",UVar47, UnityEngine_Quaternion.identityQuaternion, &WStack_170);
			this._s1_5__5 = pWVar20;
			func_0x026009b8(&this._s1_5__5,pWVar20);
			pWVar15 = this.A;
			if (pWVar15 == null) goto LAB_02a55960;
			pWVar19 = pWVar15.core;
			fVar43 = (pWVar15.origin).x;
			fVar45 = (pWVar15.origin).y;
			fVar44 = (pWVar15.origin).z;
			uStack_c8 = 0;
			uStack_c0 = 0;
			uStack_b8 = 0;
			uStack_e0 = 0;
			uStack_d8 = 0;
			uStack_d1 = 0;
			uStack_d0 = 0;
			if (pWVar19 == null) goto LAB_02a55960;
			position.z = fVar44 + 3.0;
			position.y = fVar45 + 0.05;
			WStack_1a0.exactPose = true;
			WStack_1a0.grabWith._1_7_ = 0;
			WStack_1a0._25_8_ = 0;
			position.x = fVar43 + -1.2;
			WStack_1a0.insertMag = 0x0;
			WStack_1a0.holdStill = false;
			WStack_1a0._1_3_ = 0;
			WStack_1a0.tag = 0;
			WStack_1a0.chambered = false;
			WStack_1a0._17_3_ = 0;
			WStack_1a0.rounds = -1;
			WStack_1a0.reserve._0_1_ = 0;
			WStack_1a0._41_7_ = 0;
			pWVar20 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar19,"Harrow12Shell",position, UnityEngine_Quaternion.identityQuaternion, &WStack_1a0);
			this._s2_5__6 = pWVar20;
			func_0x026009b8(&this._s2_5__6,pWVar20);
			if (this._s1_5__5 == null) goto LAB_02a55960;
			this._id1_5__7 = this._s1_5__5.itemId;
			if (this._s2_5__6 == null) goto LAB_02a55960;
			this._id2_5__8 = this._s2_5__6.itemId;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 5;
			break;
		case 5:
			this.__1__state = -1;
			if ((this._B_5__2 == null) || (pWVar19 = this._B_5__2.core, pWVar19 == null)) goto LAB_02a55960;
			pWVar20 = Wardraft_Network_Items_ItemNetwork.Find(pWVar19,this._id1_5__7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(pWVar20,null);
			if (bVar6) {
				if ((this._B_5__2 == null) || (pWVar19 = this._B_5__2.core, pWVar19 == null)) goto LAB_02a55960;
				pWVar20 = Wardraft_Network_Items_ItemNetwork.Find(pWVar19,this._id2_5__8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Inequality(pWVar20,null);
			}
			else {
				bVar6 = false;
			}
			if (__this_00 == null) goto LAB_02a55960;
			in_x2 = "B sees A's two spawned shells";
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"B sees A's two spawned shells",in_x3);
			if ((this._gA_5__3 == null) || (pWVar29 = this._gA_5__3.tube, pWVar29 == null)) goto LAB_02a55960;
			this._tube0_5__9 = pWVar29._Rounds_k__BackingField;
			pWVar31 =  func_0x02600adc(Wardraft_Network_Items_NetworkedGrabbable___TypeInfo,2);
			if (pWVar31 == null) goto LAB_02a55960;
			pWVar20 = this._s1_5__5;
			if ((pWVar20 != null) && (lVar14 = func_0x02600b70(pWVar20,(((pWVar31.obj).klass)._1).element_class), lVar14 == 0))
			{
		code_r0x02a55990:
				uVar21 = func_0x02600cac();
				FUN_02600b5c(uVar21,0);
			}
			if ((int)pWVar31.Length == 0) goto code_r0x02a55964;
			pWVar31[0] = pWVar20;
			func_0x026009b8(pWVar31.m_Items,pWVar20);
			pWVar20 = this._s2_5__6;
			if ((pWVar20 != null) && (lVar14 = func_0x02600b70(pWVar20,(((pWVar31.obj).klass)._1).element_class), lVar14 == 0)) goto code_r0x02a55990;
			if ((uint)pWVar31.Length < 2) goto code_r0x02a55964;
			pWVar31[1] = pWVar20;
			func_0x026009b8(pWVar31.m_Items + 1,pWVar20);
			this.__7__wrap19 = pWVar31;
			func_0x026009b8(&this.__7__wrap19,pWVar31);
			uVar24 = 0;
			this.__7__wrap20 = 0;
			goto code_r0x02a55310;
		case 6:
			this.__1__state = -1;
			if (this._s_5__22 == null) goto LAB_02a55960;
			pUVar10 = UnityEngine_Component.get_transform(this._s_5__22);
			if ((((this._gA_5__3 == null) || (pWVar29 = this._gA_5__3.tube, pWVar29 == null)) || (pUVar11 = pWVar29.loadingPort, pUVar11 == null)) || (UVar46 = UnityEngine_Transform.get_position(pUVar11), pUVar10 == null)) goto LAB_02a55960;
			UnityEngine_Transform.set_position(pUVar10,UVar46);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.45);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 7;
			break;
		case 7:
			this._s_5__22 = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this._s_5__22,0);
			uVar24 = this.__7__wrap20 + 1;
			this.__7__wrap20 = uVar24;
		code_r0x02a55310:
			pWVar31 = this.__7__wrap19;
			if (pWVar31 == null) {
		LAB_02a55960:
				ThrowNullReferenceException();
			}
			uVar2 = (uint)pWVar31.Length;
			if ((int)uVar24 < (int)uVar2) {
				if (uVar2 <= uVar24) {
		code_r0x02a55964:
					ThrowIndexOutOfRangeException();
				}
				ppWVar34 = &this._s_5__22;
				*ppWVar34 = pWVar31[(int)uVar24];
				func_0x026009b8(ppWVar34);
				if ((this.A == null) || (*ppWVar34 == null)) goto LAB_02a55960;
				pWVar33 = this.A.left;
				pWVar38 = (*ppWVar34)._Grabbable_k__BackingField;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar12 = Wardraft_Dev_LongGunSelfTest.Grab(pWVar33,pWVar38,in_x2);
				this.__2__current = pSVar12;
				func_0x026009b8(&this.__2__current,pSVar12);
				iVar23 = 6;
			}
			else {
				this.__7__wrap19 = 0x0;
				func_0x026009b8(&this.__7__wrap19,0);
				pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
				this.__2__current = pIVar16;
				func_0x026009b8(&this.__2__current,pIVar16);
				iVar23 = 8;
			}
			break;
		case 8:
			this.__1__state = -1;
			if ((this._gA_5__3 == null) || (pWVar29 = this._gA_5__3.tube, pWVar29 == null)) goto LAB_02a55960;
			iVar23 = pWVar29._Rounds_k__BackingField;
			iVar1 = this._tube0_5__9;
			pSStack_100 = CONCAT44(pSStack_100._4_4_,iVar23);
			pIVar16 = func_0x02600b74(int_TypeInfo,&pSStack_100);
			pSVar17 = System_String.Format("A loaded 2 shells ({0})",pIVar16);
			if (__this_00 == null) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,iVar23 == iVar1 + 2,pSVar17,in_x3);
			if ((this.A == null) || (pWVar19 = this.A.core, pWVar19 == null)) goto LAB_02a55960;
			pWVar20 = Wardraft_Network_Items_ItemNetwork.Find(pWVar19,this._id1_5__7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar20,null);
			if (bVar6) {
				if ((this._B_5__2 == null) || (pWVar19 = this._B_5__2.core, pWVar19 == null)) goto LAB_02a55960;
				pWVar20 = Wardraft_Network_Items_ItemNetwork.Find(pWVar19,this._id1_5__7);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(pWVar20,null);
				if (!bVar6) goto code_r0x02a54ef0;
				if ((this._B_5__2 == null) || (pWVar19 = this._B_5__2.core, pWVar19 == null)) goto LAB_02a55960;
				pWVar20 = Wardraft_Network_Items_ItemNetwork.Find(pWVar19,this._id2_5__8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(pWVar20,null);
			}
			else {
		code_r0x02a54ef0:
				bVar6 = false;
			}
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"loaded shells are used up for everybody",in_x3);
			if ((((this._gB_5__4 == null) || (pWVar29 = this._gB_5__4.tube, pWVar29 == null)) || (this._gA_5__3 == null)) || (pWVar30 = this._gA_5__3.tube, pWVar30 == null)) goto LAB_02a55960;
			iVar23 = pWVar29._Rounds_k__BackingField;
			iVar1 = pWVar30._Rounds_k__BackingField;
			pSStack_100 = CONCAT44(pSStack_100._4_4_,iVar23);
			pIVar16 = func_0x02600b74(int_TypeInfo,&pSStack_100);
			pSVar17 = System_String.Format("B sees the tube count ({0})",pIVar16);
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,iVar23 == iVar1,pSVar17,in_x3);
			if ((this.A == null) || (pWVar33 = this.A.left, pWVar33 == null)) goto LAB_02a55960;
			pUVar10 = UnityEngine_Component.get_transform(pWVar33);
			if (((this._gA_5__3 == null) || ((pWVar32 = this._gA_5__3.slide, pWVar32 == 0x0 || (pUVar11 = UnityEngine_Component.get_transform(pWVar32), pUVar11 == null)))) || (UVar46 = UnityEngine_Transform.get_position(pUVar11), pUVar10 == null)) goto LAB_02a55960;
			UnityEngine_Transform.set_position(pUVar10,UVar46);
			if (((this._gA_5__3 == null) || (this.A == null)) || (pWVar32 = this._gA_5__3.slide, pWVar32 == null)) goto LAB_02a55960;
			Wardraft_Weapons_GunSlide.BeginInteract(pWVar32,this.A.left);
			this._maxB_5__10 = 0.0;
			this.__7__wrap20 = 0;
		code_r0x02a54ff0:
			if (((this.A == null) || (pWVar33 = this.A.left, pWVar33 == null)) || (pUVar10 = UnityEngine_Component.get_transform(pWVar33), pUVar10 == null)) goto LAB_02a55960;
			UVar46 = UnityEngine_Transform.get_position(pUVar10);
			if ((this._gA_5__3 == null) || (pUVar11 = UnityEngine_Component.get_transform(this._gA_5__3), pUVar11 == null)) goto LAB_02a55960;
			UVar47 = UnityEngine_Transform.get_forward(pUVar11);
			value_00.x = UVar46.x - UVar47.x * 0.011;
			value_00.y = UVar46.y - UVar47.y * 0.011;
			value_00.z = UVar46.z - UVar47.z * 0.011;
			UnityEngine_Transform.set_position(pUVar10,value_00);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar23 = 9;
			break;
		case 9:
			this.__1__state = -1;
			if ((this._gB_5__4 == null) || (pWVar32 = this._gB_5__4.slide, pWVar32 == null)) goto LAB_02a55960;
			fVar43 = this._maxB_5__10;
			fVar44 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar32);
			if (fVar43 <= fVar44) {
				fVar43 = fVar44;
			}
			this._maxB_5__10 = fVar43;
			iVar23 = this.__7__wrap20 + 1;
			this.__7__wrap20 = iVar23;
			if (iVar23 < 10) goto code_r0x02a54ff0;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.15);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 10;
			break;
		case 10:
			this.__1__state = -1;
			if ((this._gB_5__4 == null) || (pWVar32 = this._gB_5__4.slide, pWVar32 == null)) goto LAB_02a55960;
			fVar43 = this._maxB_5__10;
			fVar44 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar32);
			if (fVar43 <= fVar44) {
				fVar43 = fVar44;
			}
			this._maxB_5__10 = fVar43;
			if ((this._B_5__2 == null) || (pWVar20 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this._B_5__2,0xb,in_x2), pWVar20 == null)) goto LAB_02a55960;
			pWVar37 = pWVar20._Gun_k__BackingField;
			fVar43 = this._maxB_5__10;
			pSStack_100 = CONCAT44(pSStack_100._4_4_,fVar43);
			pIVar16 = func_0x02600b74(float_TypeInfo,&pSStack_100);
			pSVar17 = System_String.Format("B sees A's pump go back ({0:F2})",pIVar16);
			if ((__this_00 == null) || (Wardraft_Dev_LongGunSelfTest.Check(__this_00,0.6 < fVar43,pSVar17,in_x3), pWVar37 == null)) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,pWVar37._RemoteForegripHeld_k__BackingField,"B: A's pump hand counts as the support hand (two-handed aim)",in_x3);
			this.__7__wrap20 = 0;
		code_r0x02a548dc:
			if (((this.A == null) || (pWVar33 = this.A.left, pWVar33 == null)) || (pUVar10 = UnityEngine_Component.get_transform(pWVar33), pUVar10 == null)) goto LAB_02a55960;
			UVar46 = UnityEngine_Transform.get_position(pUVar10);
			if ((this._gA_5__3 == null) || (pUVar11 = UnityEngine_Component.get_transform(this._gA_5__3), pUVar11 == null)) goto LAB_02a55960;
			UVar47 = UnityEngine_Transform.get_forward(pUVar11);
			value.x = UVar46.x + UVar47.x * 0.011;
			value.y = UVar46.y + UVar47.y * 0.011;
			value.z = UVar46.z + UVar47.z * 0.011;
			UnityEngine_Transform.set_position(pUVar10,value);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar23 = 0xb;
			break;
		case 0xb:
			this.__1__state = -1;
			iVar23 = this.__7__wrap20 + 1;
			this.__7__wrap20 = iVar23;
			if (iVar23 < 10) goto code_r0x02a548dc;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0xc;
			break;
		case 0xc:
			pWVar13 = this._gA_5__3;
			this.__1__state = -1;
			if (pWVar13 == null) goto LAB_02a55960;
			if (pWVar13._HasRoundChambered_k__BackingField == false) {
		code_r0x02a55084:
				bVar6 = false;
			}
			else {
				pWVar27 = this._gB_5__4;
				if (pWVar27 == null) goto LAB_02a55960;
				if (pWVar27._HasRoundChambered_k__BackingField == false) goto code_r0x02a55084;
				if ((pWVar27.tube == null) || (pWVar13.tube == null)) goto LAB_02a55960;
				bVar6 = pWVar27.tube._Rounds_k__BackingField == pWVar13.tube._Rounds_k__BackingField;
			}
			if (__this_00 == null) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"chamber + tube in sync after the pump",in_x3);
			pSVar41 =  func_0x02600c80(System_Collections_Generic_List<Quaternion>_TypeInfo);
			System_Collections_Generic_List<Quaternion>.ctor(pSVar41, Method_System_Collections_Generic_List<Quaternion>__ctor__);
			this._aBullets_5__11 = pSVar41;
			func_0x026009b8(&this._aBullets_5__11,pSVar41);
			pSVar41 =  func_0x02600c80(System_Collections_Generic_List<Quaternion>_TypeInfo);
			System_Collections_Generic_List<Quaternion>.ctor(pSVar41, Method_System_Collections_Generic_List<Quaternion>__ctor__);
			this._bBullets_5__12 = pSVar41;
			func_0x026009b8(&this._bBullets_5__12,pSVar41);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar9 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			pSVar8 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(pSVar8,pSVar9, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
			this._beforeB_5__13 = pSVar8;
			func_0x026009b8(&this._beforeB_5__13,pSVar8);
			if (this.A == null) goto LAB_02a55960;
			pWVar33 = this.A.right;
			pMVar22 = extraout_x1_06;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_07;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar33,1.0,pMVar22);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar23 = 0xd;
			break;
		case 0xd:
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar9 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			if (pSVar9 == null) goto LAB_02a55960;
			pMVar22 = extraout_x1_00;
			if (0 < (int)pSVar9.Length) {
				uVar42 = 0;
				uVar25 = pSVar9.Length & 0xffffffff;
				do {
					if (uVar25 <= uVar42) goto code_r0x02a55964;
					if (this._beforeB_5__13 == null) goto LAB_02a55960;
					pUVar36 = pSVar9[uVar42];
					bVar6 = System_Collections_Generic_HashSet<object>.Contains(this._beforeB_5__13, pUVar36,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
					pMVar22 = extraout_x1_01;
					if (!bVar6) {
						if ((pUVar36 == null) || (pUVar10 = UnityEngine_Component.get_transform(pUVar36), pUVar10 == null)) goto LAB_02a55960;
						UVar46 = UnityEngine_Transform.get_position(pUVar10);
						pWVar15 = this.A;
						if (pWVar15 == null) goto LAB_02a55960;
						fVar43 = UVar46.x - (pWVar15.origin).x;
						fVar44 = UVar46.y - (pWVar15.origin).y;
						fVar45 = UVar46.z - (pWVar15.origin).z;
						pMVar22 = extraout_x1_02;
						if (fVar43 * fVar43 + fVar44 * fVar44 + fVar45 * fVar45 < 2500.0) {
							pSVar41 = this._aBullets_5__11;
							pUVar10 = UnityEngine_Component.get_transform(pUVar36);
							if (pUVar10 == null) goto LAB_02a55960;
							UVar48 = UnityEngine_Transform.get_rotation(pUVar10);
							pMVar22 = Method_System_Collections_Generic_List<Quaternion>_Add__;
							if (pSVar41 == null) goto LAB_02a55960;
							pUVar28 = pSVar41._items;
							pSVar41._version = pSVar41._version + 1;
							if (pUVar28 == null) goto LAB_02a55960;
							uVar24 = pSVar41._size;
							if (uVar24 < (uint)pUVar28.Length) {
								pSVar41._size = uVar24 + 1;
								pUVar28[(int)uVar24].x = UVar48.x;
								pUVar28[(int)uVar24].y = UVar48.y;
								pUVar28[(int)uVar24].z = UVar48.z;
								pUVar28[(int)uVar24].w = UVar48.w;
								pMVar22 = extraout_x1_03;
							}
							else {
								System_Collections_Generic_List<Quaternion>.AddWithResize(pSVar41,UVar48, *(MethodInfo_356E0C0 **) (*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70));
								pMVar22 = extraout_x1_04;
							}
						}
					}
					uVar24 = (uint)pSVar9.Length;
					uVar25 = (ulong)uVar24;
					uVar42 = uVar42 + 1;
				} while ((long)uVar42 < (long)(int)uVar24);
			}
			if (this.A == null) goto LAB_02a55960;
			pWVar33 = this.A.right;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_05;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar33,0.0,pMVar22);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar9 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
			pSVar8 =  func_0x02600c80(System_Collections_Generic_HashSet<Bullet>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(pSVar8,pSVar9, Method_System_Collections_Generic_HashSet<Bullet>__ctor__);
			this._seen_5__14 = pSVar8;
			func_0x026009b8(&this._seen_5__14,pSVar8);
			fVar43 = UnityEngine_Time.get_time();
			this._until_5__15 = fVar43 + 0.6;
			goto code_r0x02a54438;
		case 0xe:
			this.__1__state = -1;
		code_r0x02a54438:
			fVar43 = UnityEngine_Time.get_time();
			if (fVar43 < this._until_5__15) {
				if (this._bBullets_5__12 == null) goto LAB_02a55960;
				if (this._bBullets_5__12._size < 8) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
					if (pSVar9 == null) goto LAB_02a55960;
					if (0 < (int)pSVar9.Length) {
						uVar42 = 0;
						uVar25 = pSVar9.Length & 0xffffffff;
						do {
							if (uVar25 <= uVar42) goto code_r0x02a55964;
							if (this._seen_5__14 == null) goto LAB_02a55960;
							pUVar36 = pSVar9[uVar42];
							bVar6 = System_Collections_Generic_HashSet<object>.Contains(this._seen_5__14, pUVar36,  Method_System_Collections_Generic_HashSet<Bullet>_Contains__);
							if (!bVar6) {
								if ((pUVar36 == null) || (pUVar10 = UnityEngine_Component.get_transform(pUVar36), pUVar10 == null)) goto LAB_02a55960;
								UVar46 = UnityEngine_Transform.get_position(pUVar10);
								pWVar15 = this._B_5__2;
								if (pWVar15 == null) goto LAB_02a55960;
								fVar43 = UVar46.x - (pWVar15.origin).x;
								fVar44 = UVar46.y - (pWVar15.origin).y;
								fVar45 = UVar46.z - (pWVar15.origin).z;
								if (fVar43 * fVar43 + fVar44 * fVar44 + fVar45 * fVar45 < 2500.0) {
									pSVar41 = this._bBullets_5__12;
									pUVar10 = UnityEngine_Component.get_transform(pUVar36);
									if (pUVar10 == null) goto LAB_02a55960;
									UVar48 = UnityEngine_Transform.get_rotation(pUVar10);
									pMVar22 = Method_System_Collections_Generic_List<Quaternion>_Add__;
									if (pSVar41 == null) goto LAB_02a55960;
									pUVar28 = pSVar41._items;
									pSVar41._version = pSVar41._version + 1;
									if (pUVar28 == null) goto LAB_02a55960;
									uVar24 = pSVar41._size;
									if (uVar24 < (uint)pUVar28.Length) {
										pSVar41._size = uVar24 + 1;
										pUVar28[(int)uVar24].x = UVar48.x;
										pUVar28[(int)uVar24].y = UVar48.y;
										pUVar28[(int)uVar24].z = UVar48.z;
										pUVar28[(int)uVar24].w = UVar48.w;
									}
									else {
										System_Collections_Generic_List<Quaternion>.AddWithResize(pSVar41,UVar48, *(MethodInfo_356E0C0 **) (*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70));
									}
									if (this._seen_5__14 == null) goto LAB_02a55960;
									System_Collections_Generic_HashSet<object>.Add(this._seen_5__14, pUVar36,  Method_System_Collections_Generic_HashSet<Bullet>_Add__);
								}
							}
							uVar24 = (uint)pSVar9.Length;
							uVar25 = (ulong)uVar24;
							uVar42 = uVar42 + 1;
						} while ((long)uVar42 < (long)(int)uVar24);
					}
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar23 = 0xe;
					break;
				}
			}
			if (this._aBullets_5__11 == null) goto LAB_02a55960;
			FUN_0366ec38(&pSStack_100,this._aBullets_5__11, Method_System_Collections_Generic_List<Quaternion>_GetEnumerator__);
			SStack_120._version._3_1_ = uStack_f1;
			SStack_120._8_7_ = uStack_f8;
			SStack_120._current = CONCAT17(uStack_e9,uStack_f0);
			SStack_120._list = pSStack_100;
			uStack_108 = uStack_e8;
			iVar23 = 0;
			while (uVar42 = FUN_0445fa1c(&SStack_120, Method_System_Collections_Generic_List_Enumerator<Quaternion>_MoveNext__), uVar21 = uStack_108, pIVar16 = SStack_120._current, (uVar42 & 1) != 0) {
				FUN_0366ec38(&pSStack_100,this._bBullets_5__12, Method_System_Collections_Generic_List<Quaternion>_GetEnumerator__);
				SStack_140._version._3_1_ = uStack_f1;
				SStack_140._8_7_ = uStack_f8;
				SStack_140._current = CONCAT17(uStack_e9,uStack_f0);
				SStack_140._list = pSStack_100;
				uStack_128 = uStack_e8;
				do {
					uVar42 = FUN_0445fa1c(&SStack_140, Method_System_Collections_Generic_List_Enumerator<Quaternion>_MoveNext__);
					if ((uVar42 & 1) == 0) goto code_r0x02a546d0;
					fVar43 = (float)NEON_fminnm(ABS((float)((ulong)uVar21 >> 0x20) * (float)((ulong)uStack_128 >> 0x20) + (float)uVar21 * (float)uStack_128 + SUB84(pIVar16,0) * SUB84(SStack_140._current,0) + (float)((ulong)pIVar16 >> 0x20) * (float)((ulong)SStack_140._current >> 0x20)),0x3f800000);
				} while ((fVar43 <= 0.999999) && (fVar43 = (float)func_0x05699b20(), 1.0 <= (fVar43 + fVar43) * 57.29578));
				iVar23 = iVar23 + 1;
		code_r0x02a546d0:
				System_Collections_Generic_List_Enumerator<Quaternion>.Dispose(&SStack_140,  Method_System_Collections_Generic_List_Enumerator<Quaternion>_Dispose__);
			}
			System_Collections_Generic_List_Enumerator<Quaternion>.Dispose(&SStack_120,  Method_System_Collections_Generic_List_Enumerator<Quaternion>_Dispose__);
			if (this._aBullets_5__11 == null) goto LAB_02a55960;
			if (this._aBullets_5__11._size == 8) {
				if (this._bBullets_5__12 == null) goto LAB_02a55960;
				bVar6 = iVar23 == 8 && this._bBullets_5__12._size == 8;
			}
			else {
				bVar6 = false;
			}
			pSStack_100 = CONCAT44(pSStack_100._4_4_,iVar23);
			pIVar16 = func_0x02600b74(int_TypeInfo,&pSStack_100);
			pSVar17 = System_String.Format("B replays the same 8 pellets ({0}/8 match within 1 deg)",pIVar16);
			if (__this_00 == null) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,pSVar17,in_x3);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0xf;
			break;
		case 0xf:
			pWVar13 = this._gB_5__4;
			this.__1__state = -1;
			if (pWVar13 == null) goto LAB_02a55960;
			if (pWVar13._HasSpentInChamber_k__BackingField == false) {
				bVar6 = false;
			}
			else {
				bVar6 = pWVar13._HasRoundChambered_k__BackingField == false;
			}
			if (__this_00 == null) goto LAB_02a55960;
			pSVar17 = "B: fired hull in the chamber";
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"B: fired hull in the chamber",in_x3);
			if (((this._B_5__2 == null) || (pWVar20 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this._B_5__2,0xb,pSVar17), pWVar20 == null)) || (pWVar20._Gun_k__BackingField == null)) goto LAB_02a55960;
			this._dryB_5__16 = pWVar20._Gun_k__BackingField._RemoteDryFiresPlayed_k__BackingField;
			if (this.A == null) goto LAB_02a55960;
			pWVar33 = this.A.right;
			pMVar22 = extraout_x1_08;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_09;
			}
			pSVar12 = Wardraft_Dev_LongGunSelfTest.Pull(pWVar33,pMVar22);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar23 = 0x10;
			break;
		case 0x10:
			this.__1__state = -1;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x11;
			goto code_r0x02a54120;
		case 0x11:
			this.__1__state = -1;
			if ((((this._B_5__2 == null) || (pWVar20 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this._B_5__2,0xb,in_x2), pWVar20 == null)) || (pWVar20._Gun_k__BackingField == null)) || (__this_00 == null)) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00, pWVar20._Gun_k__BackingField._RemoteDryFiresPlayed_k__BackingField == this._dryB_5__16 + 1,"A pulls the trigger on the fired hull: B hears the dry click too",in_x3);
			if ((this._gA_5__3 == null) || (this.A == null)) goto LAB_02a55960;
			pWVar32 = this._gA_5__3.slide;
			pWVar33 = this.A.left;
			if (pWVar32 == null) goto LAB_02a55960;
			pMVar22 = 0x0;
			Wardraft_Weapons_GunSlide.EndInteract(pWVar32,pWVar33,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			if (((this.A == null) || (pWVar20 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this.A,0xb,pMVar22), pWVar20 == null)) || (this.A == null)) goto LAB_02a55960;
			pWVar38 = pWVar20._Grabbable_k__BackingField;
			pWVar33 = this.A.right;
			if (pWVar38 == null) goto LAB_02a55960;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar38,pWVar33,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x12;
			break;
		case 0x12:
			this.__1__state = -1;
			if (__this_00 == null) goto LAB_02a55960;
			pSVar12 = Wardraft_Dev_LongGunSelfTest.GrabGun(__this_00,this.A,0xc,in_x3);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar23 = 0x13;
			break;
		case 0x13:
			this.__1__state = -1;
			if (this.A != null) {
				pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this.A,0xc,in_x2);
				ppWVar40 = &this._mA_5__17;
				*ppWVar40 = pWVar13;
				func_0x026009b8(ppWVar40,pWVar13);
				if ((*ppWVar40 != null) && (pWVar7 = (*ppWVar40).selector, pWVar7 != null)) {
					Wardraft_Weapons_FireSelector.TrySetMode(pWVar7,1);
					if ((*ppWVar40 != null) && (pWVar7 = (*ppWVar40).selector, pWVar7 != null)) {
						bVar4 = Wardraft_Weapons_FireSelector.TrySetMode(pWVar7,0);
						bVar6 = false;
						if (!bVar4) {
							if ((*ppWVar40 == null) || (pWVar7 = (*ppWVar40).selector, pWVar7 == null)) goto LAB_02a55960;
							bVar5 = Wardraft_Weapons_FireSelector.get_Mode(pWVar7);
							bVar6 = bVar5 == 1;
						}
						if (__this_00 != null) {
							pSVar17 = "(v39 C1) the Safe test hook is refused";
							Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"(v39 C1) the Safe test hook is refused",in_x3);
							if (this.A != null) {
								pWVar33 = this.A.right;
								if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = true;
								pSVar12 = Wardraft_Dev_LongGunSelfTest.Flick(pWVar33,1,pSVar17);
								this.__2__current = pSVar12;
								func_0x026009b8(&this.__2__current,pSVar12);
								this.__1__state = 0x14;
								goto LAB_02a55920;
							}
						}
					}
				}
			}
			goto LAB_02a55960;
		case 0x14:
			this.__1__state = -1;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x15;
			goto code_r0x02a54120;
		case 0x15:
			this.__1__state = -1;
			if ((this._mA_5__17 == null) || (pWVar7 = this._mA_5__17.selector, pWVar7 == null)) goto LAB_02a55960;
			bVar5 = Wardraft_Weapons_FireSelector.get_Mode(pWVar7);
			if (bVar5 == 1) {
				if (((this._B_5__2 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._B_5__2,0xc,in_x2), pWVar13 == null)) || (pWVar13.selector == null)) goto LAB_02a55960;
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(pWVar13.selector);
				bVar6 = bVar5 == 1;
			}
			else {
				bVar6 = false;
			}
			if (__this_00 == null) goto LAB_02a55960;
			pSVar17 = "(v39 C1) A flicks up: A and B both stay on Semi (no Safe)";
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"(v39 C1) A flicks up: A and B both stay on Semi (no Safe)",in_x3);
			if (((this._B_5__2 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._B_5__2,0xc,pSVar17), pWVar13 == null)) || (pWVar13.selector == null)) goto LAB_02a55960;
			pMVar22 = 0x1;
			method_00 = 0x0;
			Wardraft_Weapons_FireSelector.SetFromNetwork(pWVar13.selector,0,true);
			if (((this._B_5__2 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._B_5__2,0xc,pMVar22), pWVar13 == null)) || (pWVar13.selector == null)) goto LAB_02a55960;
			bVar5 = Wardraft_Weapons_FireSelector.get_Mode(pWVar13.selector);
			if (bVar5 == 1) {
				if ((this._B_5__2 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._B_5__2,0xc,pMVar22), pWVar13 == null)) goto LAB_02a55960;
				bVar6 = Wardraft_Weapons_Gun.get_IsSafe(pWVar13);
				bVar6 = !bVar6;
			}
			else {
				bVar6 = false;
			}
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"(v39 C1) an old client's Safe index decodes to the spawn position (Semi)",method_00);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x16;
			break;
		case 0x16:
			this.__1__state = -1;
			if (((this.A == null) || (pWVar20 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this.A,0xc,in_x2), pWVar20 == null)) || (this.A == null)) goto LAB_02a55960;
			pWVar38 = pWVar20._Grabbable_k__BackingField;
			pWVar33 = this.A.right;
			if ((pWVar38 == null) || (Wardraft_Interaction_Grabbable.EndInteract(pWVar38,pWVar33,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector), __this_00 == null)) goto LAB_02a55960;
			pSVar12 = Wardraft_Dev_LongGunSelfTest.GrabGun(__this_00,this.A,0xd,in_x3);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar23 = 0x17;
			break;
		case 0x17:
			this.__1__state = -1;
			if (this.A == null) goto LAB_02a55960;
			pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this.A,0xd,in_x2);
			ppWVar40 = &this._tA_5__18;
			*ppWVar40 = pWVar13;
			func_0x026009b8(ppWVar40,pWVar13);
			if ((*ppWVar40 == null) || (pWVar26 = (*ppWVar40).magazineWell, pWVar26 == null)) goto LAB_02a55960;
			pWVar18 = pWVar26._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar6 = UnityEngine_Object.op_Inequality(pWVar18,null);
			if (!bVar6) goto code_r0x02a54d68;
			if (*ppWVar40 == null) goto LAB_02a55960;
			pWVar26 = (*ppWVar40).magazineWell;
			if (pWVar26 == null) goto LAB_02a55960;
			Wardraft_Weapons_MagazineWell.Eject(pWVar26,UnityEngine_Vector3.zeroVector);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.5);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x18;
			break;
		case 0x18:
			this.__1__state = -1;
		code_r0x02a54d68:
			pWVar15 = this.A;
			if (pWVar15 == null) goto LAB_02a55960;
			pWVar33 = pWVar15.left;
			pWVar13 = this._tA_5__18;
			pWVar18 = Wardraft_Dev_LongGunSelfTest_World.Mag(pWVar15,0x11,in_x2);
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo);
			}
			pSVar12 = Wardraft_Dev_LongGunSelfTest.Insert(pWVar33,pWVar13,pWVar18,0.6,in_x3);
			this.__2__current = pSVar12;
			func_0x026009b8(&this.__2__current,pSVar12);
			iVar23 = 0x19;
			break;
		case 0x19:
			this.__1__state = -1;
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.4);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x1a;
		code_r0x02a54120:
			this.__1__state = iVar23;
			goto code_r0x02a5591c;
		case 0x1a:
			this.__1__state = -1;
			if (((this._B_5__2 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._B_5__2,0xd,in_x2), pWVar13 == null)) || ((pWVar13.magazineWell == 0x0 || (this._B_5__2 == null)))) goto LAB_02a55960;
			pWVar39 = pWVar13.magazineWell._Current_k__BackingField;
			pWVar18 = Wardraft_Dev_LongGunSelfTest_World.Mag(this._B_5__2,0x11,in_x2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar39,pWVar18);
			if (bVar6) {
				if (pWVar13.magazineWell == null) goto LAB_02a55960;
				fVar43 = Wardraft_Weapons_MagazineWell.get_SeatProgress(pWVar13.magazineWell);
				bVar6 = 1.0 <= fVar43;
			}
			else {
				bVar6 = false;
			}
			if (__this_00 == null) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"B: the AK mag rocked in and seated",in_x3);
			UVar46.z = 6000.0;
			UVar46.x = 6200.0;
			UVar46.y = 300.0;
			pWVar15 = Wardraft_Dev_LongGunSelfTest.MakeWorld(__this_00,"C",3,UVar46,in_x3);
			this._C_5__19 = pWVar15;
			func_0x026009b8();
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x1b;
			break;
		case 0x1b:
			this.__1__state = -1;
			if (((__this_00 == null) || (this._C_5__19 == null)) || (__this_00.server == null)) goto LAB_02a55960;
			Wardraft_Dev_FakeItemServer.Join(__this_00.server,this._C_5__19.client);
			pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar16,1.0);
			this.__2__current = pIVar16;
			func_0x026009b8(&this.__2__current,pIVar16);
			iVar23 = 0x1c;
			break;
		case 0x1c:
			this.__1__state = -1;
			if ((((this._C_5__19 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._C_5__19,0xb,in_x2), pWVar13 == null)) || (pWVar13.tube == null)) || ((this._gA_5__3 == 0x0 || (pWVar29 = this._gA_5__3.tube, pWVar29 == null)))) goto LAB_02a55960;
			if (pWVar13.tube._Rounds_k__BackingField == pWVar29._Rounds_k__BackingField) {
				if (((this._C_5__19 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._C_5__19,0xb,in_x2), pWVar13 == null)) || (this._gA_5__3 == null)) goto LAB_02a55960;
				bVar6 = (pWVar13._HasSpentInChamber_k__BackingField == false) != (this._gA_5__3._HasSpentInChamber_k__BackingField != false);
			}
			else {
				bVar6 = false;
			}
			if (((this._C_5__19 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._C_5__19,0xb,in_x2), pWVar13 == null)) || (pWVar13.tube == null)) goto LAB_02a55960;
			pSStack_100 =  CONCAT44(pSStack_100._4_4_,pWVar13.tube._Rounds_k__BackingField);
			pIVar16 = func_0x02600b74(int_TypeInfo,&pSStack_100);
			pSVar17 = System_String.Format("late joiner C: shotgun tube {0} + spent hull state match",pIVar16);
			if (__this_00 == null) goto LAB_02a55960;
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,pSVar17,in_x3);
			if (((this._C_5__19 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._C_5__19,0xc,pSVar17), pWVar13 == null)) || (pWVar13.selector == null)) goto LAB_02a55960;
			bVar5 = Wardraft_Weapons_FireSelector.get_Mode(pWVar13.selector);
			if (bVar5 == 1) {
				if ((this._C_5__19 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._C_5__19,0xc,pSVar17), pWVar13 == null)) goto LAB_02a55960;
				bVar6 = Wardraft_Weapons_Gun.get_IsSafe(pWVar13);
				bVar6 = !bVar6;
			}
			else {
				bVar6 = false;
			}
			pSVar17 = "(v39 C1) late joiner C: Marten selector on Semi (never Safe)";
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"(v39 C1) late joiner C: Marten selector on Semi (never Safe)",in_x3);
			if ((((this._C_5__19 == null) || (pWVar13 = Wardraft_Dev_LongGunSelfTest_World.Gun(this._C_5__19,0xd,pSVar17), pWVar13 == null)) || (pWVar13.magazineWell == null)) || (this._C_5__19 == null)) goto LAB_02a55960;
			pWVar39 = pWVar13.magazineWell._Current_k__BackingField;
			pWVar18 = Wardraft_Dev_LongGunSelfTest_World.Mag(this._C_5__19,0x11,pSVar17);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Equality(pWVar39,pWVar18);
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"late joiner C: Taiga mag seated",in_x3);
			if ((this._C_5__19 == null) || (pWVar19 = this._C_5__19.core, pWVar19 == null)) goto LAB_02a55960;
			pWVar20 = Wardraft_Network_Items_ItemNetwork.Find(pWVar19,this._id1_5__7);
			bVar6 = UnityEngine_Object.op_Equality(pWVar20,null);
			if (bVar6) {
				if ((this._C_5__19 == null) || (pWVar19 = this._C_5__19.core, pWVar19 == null)) goto LAB_02a55960;
				pWVar20 = Wardraft_Network_Items_ItemNetwork.Find(pWVar19,this._id2_5__8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(pWVar20,null);
			}
			else {
				bVar6 = false;
			}
			Wardraft_Dev_LongGunSelfTest.Check(__this_00,bVar6,"late joiner C never sees the used shells",in_x3);
			if ((this._C_5__19 == null) || (__this_00.server == null)) goto LAB_02a55960;
			Wardraft_Dev_FakeItemServer.Leave(__this_00.server,this._C_5__19.client);
			if ((this._B_5__2 == null) || (__this_00.server == null)) goto LAB_02a55960;
			Wardraft_Dev_FakeItemServer.Leave(__this_00.server,this._B_5__2.client);
			if ((this.A == null) || (__this_00.server == null)) goto LAB_02a55960;
			Wardraft_Dev_FakeItemServer.Leave(__this_00.server,this.A.client);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar23 = 0x1d;
			break;
		case 0x1d:
			bVar6 = false;
			this.__1__state = -1;
			goto LAB_02a55920;
		}
		this.__1__state = iVar23;
		code_r0x02a5591c:
		bVar6 = true;
		LAB_02a55920:
		if (*(long *)(lVar3 + 0x28) != lStack_98) {
			FUN_05699c00();
		}
		return bVar6;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Network>d__58_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Pull>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1249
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
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar3,1.0,method);
			iVar2 = 1;
			break;
		case 1:
			this.__1__state = -1;
			iVar2 = 2;
			break;
		case 2:
			this.__1__state = -1;
			pWVar3 = this.hand;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar3,0.0,method);
			iVar2 = 3;
			break;
		case 3:
			iVar2 = 4;
			this.__1__state = -1;
			break;
		case 4:
			goto code_r0x02a55b68;
		default:
			return false;
		}
		this.__2__current = 0x0;
		func_0x026009b8(&this.__2__current,0);
		bVar1 = true;
		code_r0x02a55b68:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Pull>d__39_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<ShootTarget>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1250
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public float distance; // 0x28
	public HandGrabber hand; // 0x30
	public Action<int> result; // 0x38
	private LongGunSelfTest.Torso <torso>5__2; // 0x40
	private GameObject <go>5__3; // 0x48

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
		Wardraft_Dev_LongGunSelfTest_Torso_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_BoxCollider_o *__this_03;
		Wardraft_Combat_Hitbox_o *__this_04;
		Il2CppObject *__this_05;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Weapons_GunData_o *pWVar3;
		System_Action_int__o *pSVar4;
		Wardraft_Dev_LongGunSelfTest_Torso_o **ppWVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		UnityEngine_Object_o *obj;
		UnityEngine_GameObject_o **ppUVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;

		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_Torso_TypeInfo);
			System_Object.ctor(__this_00);
			ppWVar5 = &this._torso_5__2;
			*ppWVar5 = __this_00;
			func_0x026009b8(ppWVar5,__this_00);
			__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_01,"__TestTorso");
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Combat_Hitbox.get_Layer();
			if (__this_01 != null) {
				UnityEngine_GameObject.set_layer(__this_01,iVar1);
				ppUVar7 = &this._go_5__3;
				*ppUVar7 = __this_01;
				func_0x026009b8(ppUVar7,__this_01);
				if (*ppUVar7 != null) {
					__this_02 = UnityEngine_GameObject.get_transform(*ppUVar7);
					if ((this.gun != null) && (pUVar2 = this.gun.muzzle, pUVar2 != null)) {
						UVar10 = UnityEngine_Transform.get_position(pUVar2);
						if ((this.gun != null) && (pUVar2 = this.gun.muzzle, pUVar2 != null)) {
							UVar11 = UnityEngine_Transform.get_forward(pUVar2);
							if ((this.gun != null) && (pUVar2 = this.gun.muzzle, pUVar2 != null)) {
								fVar8 = this.distance;
								UVar12 = UnityEngine_Transform.get_forward(pUVar2);
								forward.x = -UVar12.x;
								forward.y = -UVar12.y;
								forward.z = -UVar12.z;
								rotation = UnityEngine_Quaternion.LookRotation(forward);
								if (__this_02 != null) {
									UVar12.x = UVar10.x + UVar11.x * fVar8;
									UVar12.y = UVar10.y + UVar11.y * fVar8;
									UVar12.z = UVar10.z + UVar11.z * fVar8;
									UnityEngine_Transform.SetPositionAndRotation(__this_02,UVar12,rotation);
									if ((*ppUVar7 != null) && (__this_03 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar7,

																										Method_UnityEngine_GameObject_AddComponent<BoxCollider>__), __this_03 != null)) {
										UVar10.z = 0.25;
										UVar10.x = 0.36;
										UVar10.y = 0.5;
										UnityEngine_BoxCollider.set_size(__this_03,UVar10);
										if ((*ppUVar7 != null) && (__this_04 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar7,

																										Method_UnityEngine_GameObject_AddComponent<Hitbox>__), __this_04 != null)) {
											Wardraft_Combat_Hitbox.Setup(__this_04,*ppWVar5,0,1);
											if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Physics.SyncTransforms();
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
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
			break;
		case 1:
			this.__1__state = -1;
			pWVar6 = this.hand;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar6,1.0,method);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar1 = 2;
			goto code_r0x02a55fa4;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar1 = 3;
		code_r0x02a55fa4:
			this.__1__state = iVar1;
			return true;
		case 3:
			this.__1__state = -1;
			pWVar6 = this.hand;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			Wardraft_Dev_LongGunSelfTest.Trigger(pWVar6,0.0,method);
			if ((this.gun != null) && (pWVar3 = this.gun.data, pWVar3 != null)) {
				fVar8 = pWVar3.bulletSpeed;
				fVar9 = this.distance;
				if (fVar8 <= 1.0) {
					fVar8 = 1.0;
				}
				__this_05 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_05,fVar9 / fVar8 + 0.25);
				this.__2__current = __this_05;
				func_0x026009b8(&this.__2__current,__this_05);
				iVar1 = 4;
				goto code_r0x02a55fa4;
			}
			break;
		case 4:
			this.__1__state = -1;
			obj = this._go_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(obj);
			if ((this._torso_5__2 != null) && (pSVar4 = this.result, pSVar4 != null)) {
				(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,this._torso_5__2.Damage,pSVar4.method);
				return false;
			}
			break;
		default:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<ShootTarget>d__49_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Stroke>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1251
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public HandGrabber hand; // 0x28
	public float back; // 0x30
	public bool returnForward; // 0x34
	public bool release; // 0x35
	private GunSlide <slide>5__2; // 0x38
	private int <steps>5__3; // 0x40
	private int <i>5__4; // 0x44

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
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Il2CppObject *pIVar5;
		MethodInfo *extraout_x1;
		int iVar6;
		int iVar7;
		Wardraft_Weapons_GunSlide_o *pWVar8;
		Wardraft_Interaction_HandGrabber_o *y;
		Wardraft_Interaction_HandGrabber_o *pWVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o value_00;

		bVar1 = false;
		iVar7 = -1;
		bVar2 = false;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if (this.gun == null) goto code_r0x02a56548;
			this._slide_5__2 = this.gun.slide;
			func_0x026009b8();
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.35);
			this.__2__current = pIVar5;
			func_0x026009b8(&this.__2__current,pIVar5);
			iVar7 = 1;
			bVar2 = true;
			break;
		case 1:
			this.__1__state = -1;
			if (this._slide_5__2 == null) goto code_r0x02a56548;
			pWVar9 = this._slide_5__2.hand;
			y = this.hand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar9,y);
			if (bVar2) {
				pWVar8 = this._slide_5__2;
				pWVar9 = this.hand;
				if (pWVar8 == null) goto code_r0x02a56548;
				Wardraft_Weapons_GunSlide.EndInteract(pWVar8,pWVar9,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			}
			if (this.hand == null) goto code_r0x02a56548;
			pUVar3 = UnityEngine_Component.get_transform(this.hand);
			if (((this._slide_5__2 == null) || (pUVar4 = UnityEngine_Component.get_transform(this._slide_5__2), pUVar4 == null)) || (UVar12 = UnityEngine_Transform.get_position(pUVar4), pUVar3 == null)) goto code_r0x02a56548;
			UnityEngine_Transform.set_position(pUVar3,UVar12);
			if (this._slide_5__2 == null) goto code_r0x02a56548;
			Wardraft_Weapons_GunSlide.BeginInteract(this._slide_5__2,this.hand);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar7 = 2;
			bVar2 = true;
			break;
		case 2:
			this.__1__state = -1;
			this._steps_5__3 = 10;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
			}
			iVar7 = 0;
			Wardraft_Dev_LongGunSelfTest.LastStrokeMax = 0.0;
			this._i_5__4 = 0;
			goto code_r0x02a56310;
		case 3:
			this.__1__state = -1;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
			}
			if (this._slide_5__2 == null) goto code_r0x02a56548;
			fVar11 = Wardraft_Dev_LongGunSelfTest.LastStrokeMax;
			fVar10 = Wardraft_Weapons_GunSlide.get_Offset01(this._slide_5__2);
			if (fVar11 <= fVar10) {
				fVar11 = fVar10;
			}
			Wardraft_Dev_LongGunSelfTest.LastStrokeMax = fVar11;
			iVar7 = this._i_5__4 + 1;
			this._i_5__4 = iVar7;
		code_r0x02a56310:
			iVar6 = this._steps_5__3;
			if (iVar7 < iVar6) {
				if ((this.hand == null) || (pUVar3 = UnityEngine_Component.get_transform(this.hand), pUVar3 == null)) goto code_r0x02a56548;
				UVar12 = UnityEngine_Transform.get_position(pUVar3);
				if ((this.gun == null) || (pUVar4 = UnityEngine_Component.get_transform(this.gun), pUVar4 == null)) goto code_r0x02a56548;
				UVar13 = UnityEngine_Transform.get_forward(pUVar4);
				fVar11 = this.back / (float)this._steps_5__3;
				value.x = UVar12.x - UVar13.x * fVar11;
				value.y = UVar12.y - UVar13.y * fVar11;
				value.z = UVar12.z - UVar13.z * fVar11;
				UnityEngine_Transform.set_position(pUVar3,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar7 = 3;
				bVar2 = true;
			}
			else {
				if (this.returnForward != false) {
					iVar7 = 0;
					this._i_5__4 = 0;
		code_r0x02a563dc:
					if (iVar7 < iVar6) {
						if ((this.hand == null) || (pUVar3 = UnityEngine_Component.get_transform(this.hand), pUVar3 == null)) goto code_r0x02a56548;
						UVar12 = UnityEngine_Transform.get_position(pUVar3);
						if ((this.gun == null) || (pUVar4 = UnityEngine_Component.get_transform(this.gun), pUVar4 == null)) goto code_r0x02a56548;
						UVar13 = UnityEngine_Transform.get_forward(pUVar4);
						fVar11 = (this.back + 0.03) / (float)this._steps_5__3;
						value_00.x = UVar12.x + UVar13.x * fVar11;
						value_00.y = UVar12.y + UVar13.y * fVar11;
						value_00.z = UVar12.z + UVar13.z * fVar11;
						UnityEngine_Transform.set_position(pUVar3,value_00);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar7 = 4;
						bVar2 = true;
						break;
					}
				}
				if (this.release != false) {
					pWVar8 = this._slide_5__2;
					pWVar9 = this.hand;
					if (pWVar8 == null) {
		code_r0x02a56548:
						ThrowNullReferenceException();
					}
					Wardraft_Weapons_GunSlide.EndInteract(pWVar8,pWVar9,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
				}
				pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar5,0.15);
				this.__2__current = pIVar5;
				func_0x026009b8(&this.__2__current,pIVar5);
				iVar7 = 5;
				bVar2 = true;
			}
			break;
		case 4:
			iVar6 = this._steps_5__3;
			this.__1__state = -1;
			iVar7 = this._i_5__4 + 1;
			this._i_5__4 = iVar7;
			goto code_r0x02a563dc;
		case 5:
			break;
		default:
			goto LAB_02a56530;
		}
		bVar1 = bVar2;
		this.__1__state = iVar7;
		LAB_02a56530:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Stroke>d__44_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Taiga>d__56 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1252
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest <>4__this; // 0x20
	public LongGunSelfTest.World w; // 0x28
	private LongGunSelfTest.<>c__DisplayClass56_0 <>8__1; // 0x30
	private Gun <gun>5__2; // 0x38
	private Magazine <mag>5__3; // 0x40
	private float <tilt>5__4; // 0x48
	private float <base1>5__5; // 0x4C
	private float <one>5__6; // 0x50
	private GunForegrip <fg>5__7; // 0x58
	private float <base2>5__8; // 0x60
	private float <twoHand>5__9; // 0x64
	private int <i>5__10; // 0x68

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
		bool bVar2;
		bool bVar3;
		Wardraft_Dev_LongGunSelfTest_o *__this_00;
		Wardraft_Dev_LongGunSelfTest___c__DisplayClass56_0_o *pWVar4;
		System_Action_ShotInfo__o *__this_01;
		System_Action_Magazine__o *value;
		Wardraft_Weapons_FireSelector_o *__this_02;
		Wardraft_Dev_LongGunSelfTest_o *__this_03;
		UnityEngine_Transform_o *pUVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *arg1;
		System_String_o *pSVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar9;
		System_Collections_IEnumerator_o *pSVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *in_x3;
		MethodInfo *pMVar11;
		MethodInfo *in_x4;
		int iVar12;
		UnityEngine_Quaternion_StaticFields *pUVar13;
		Wardraft_Dev_LongGunSelfTest_o *__this_04;
		Wardraft_Interaction_Grabbable_o *pWVar14;
		Wardraft_Dev_LongGunSelfTest___c__DisplayClass56_0_o **ppWVar15;
		Wardraft_Weapons_GunForegrip_o **ppWVar16;
		Wardraft_Weapons_GunForegrip_o *__this_05;
		Wardraft_Weapons_MagazineWell_o *pWVar17;
		Wardraft_Weapons_Magazine_o *pWVar18;
		Wardraft_Weapons_Gun_o **ppWVar19;
		Wardraft_Interaction_HandGrabber_o *pWVar20;
		Wardraft_Weapons_Gun_o *pWVar21;
		Wardraft_Weapons_Magazine_o *y;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o UVar26;
		UnityEngine_Quaternion_o UVar27;
		undefined1 auVar28 [16];
		float fStack_68;
		float fStack_64;

		auVar28._8_8_ = method;
		auVar28._0_8_ = this;
		pMVar11 = auVar28._8_8_;
		__this_00 = auVar28._0_8_;
		if (0x11 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar4 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass56_0_TypeInfo);
			System_Object.ctor(pWVar4);
			ppWVar15 = &this.__8__1;
			*ppWVar15 = pWVar4;
			func_0x026009b8(ppWVar15,pWVar4);
			if ((__this_04 != null) && (__this_04.report != null)) {
				pMVar11 = 0x0;
				System_Text_StringBuilder.AppendLine(__this_04.report,"3. Taiga 39 (7.62x39 AK pistol, offline)");
				if (this.w != null) {
					pWVar21 = Wardraft_Dev_LongGunSelfTest_World.Gun(this.w,0xd,pMVar11);
					ppWVar19 = &this._gun_5__2;
					*ppWVar19 = pWVar21;
					func_0x026009b8(ppWVar19,pWVar21);
					if (this.w != null) {
						pWVar18 = Wardraft_Dev_LongGunSelfTest_World.Mag(this.w,0x10,pMVar11);
						this._mag_5__3 = pWVar18;
						func_0x026009b8(&this._mag_5__3,pWVar18);
						pWVar4 = this.__8__1;
						if (pWVar4 != null) {
							pWVar4.shots = 0;
							pWVar4.seated = 0;
							pWVar21 = *ppWVar19;
							__this_01 =  func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
							System_Action<ShotInfo>.ctor(__this_01,pWVar4, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass56_0_<Taiga>b__0__, 0x0);
							if (pWVar21 != null) {
								Wardraft_Weapons_Gun.add_Fired(pWVar21,__this_01);
								if (*ppWVar19 != null) {
									pWVar17 = (*ppWVar19).magazineWell;
									pWVar4 = *ppWVar15;
									value =  func_0x02600c80(System_Action<Magazine>_TypeInfo);
									pMVar11 = 0x0;
									System_Action<object>.ctor(value,pWVar4, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass56_0_<Taiga>b__1__, 0x0);
									if (pWVar17 != null) {
										Wardraft_Weapons_MagazineWell.add_Seated(pWVar17,value);
										pSVar10 = Wardraft_Dev_LongGunSelfTest.GrabGun(__this_04,this.w,0xd,pMVar11);
										this.__2__current = pSVar10;
										func_0x026009b8(&this.__2__current,pSVar10);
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
			if (this._gun_5__2 == null) break;
			pMVar11 = 0x0;
			fVar22 = (float)Wardraft_Combat_WeaponDamage.Compute(this._gun_5__2.data,0,1,5.0);
			pWVar21 = this._gun_5__2;
			if ((pWVar21 == null) || (pWVar21.magazineWell == null)) break;
			if (pWVar21.magazineWell.rockIn == false) {
		code_r0x02a56fec:
				bVar3 = false;
			}
			else {
				if (this._mag_5__3 == null) break;
				if (this._mag_5__3.capacity != 0x1e) goto code_r0x02a56fec;
				if (fVar22 == 6.16571e-44) {
					if (pWVar21.data == null) break;
					bVar3 = pWVar21.data.fireMode == 0;
				}
				else {
					bVar3 = false;
				}
			}
			fStack_64 = fVar22;
			pIVar6 = func_0x02600b74(int_TypeInfo,&fStack_64);
			pSVar7 = System_String.Format("rock-in well, 30-rd mag (set back from 45 on 2026-11-16), {0} dmg at 5 m (3 body hits), semi",pIVar6);
			if (__this_04 != null) {
				Wardraft_Dev_LongGunSelfTest.Check(__this_04,bVar3,pSVar7,pMVar11);
				if ((this.w != null) && (this._mag_5__3 != null)) {
					pWVar20 = this.w.left;
					pWVar14 = this._mag_5__3._Grabbable_k__BackingField;
					if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_Dev_LongGunSelfTest.Grab(pWVar20,pWVar14,pSVar7);
					this.__2__current = pSVar10;
					func_0x026009b8(&this.__2__current,pSVar10);
					iVar12 = 2;
					goto code_r0x02a5750c;
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (this._mag_5__3 != null) {
				pUVar8 = UnityEngine_Component.get_transform(this._mag_5__3);
				if ((((this._gun_5__2 != null) && (pWVar17 = this._gun_5__2.magazineWell, pWVar17 != null)) && (pUVar5 = pWVar17.socket, pUVar5 != null)) && (UVar24 = UnityEngine_Transform.get_position(pUVar5), pUVar8 != null)) {
					UnityEngine_Transform.set_position(pUVar8,UVar24);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 3;
					goto code_r0x02a5750c;
				}
			}
			break;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 4;
			goto code_r0x02a5750c;
		case 4:
			this._tilt_5__4 = 0.0;
			this.__1__state = -1;
			this._i_5__10 = 0;
			goto code_r0x02a5697c;
		case 5:
			this.__1__state = -1;
			iVar12 = this._i_5__10 + 1;
			this._i_5__10 = iVar12;
			if (5 < iVar12) {
				if ((this._gun_5__2 != null) && (pWVar17 = this._gun_5__2.magazineWell, pWVar17 != null)) {
					pWVar18 = pWVar17._Current_k__BackingField;
					y = this._mag_5__3;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar18,y);
					bVar3 = false;
					if ((bVar2) && (12.0 < this._tilt_5__4)) {
						if (this.__8__1 == null) break;
						bVar3 = this.__8__1.seated == 0;
					}
					fStack_64 = this._tilt_5__4;
					pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_64);
					pSVar7 = System_String.Format("rock-in: the mag hooks in tilted forward ({0:F0}°), not clicked yet",pIVar6);
					if (__this_04 != null) {
						Wardraft_Dev_LongGunSelfTest.Check(__this_04,bVar3,pSVar7,in_x3);
						pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar6,0.35);
						this.__2__current = pIVar6;
						func_0x026009b8(&this.__2__current,pIVar6);
						iVar12 = 6;
						goto code_r0x02a5750c;
					}
				}
				break;
			}
		code_r0x02a5697c:
			if ((this._gun_5__2 != null) && (pWVar17 = this._gun_5__2.magazineWell, pWVar17 != null)) {
				fVar23 = pWVar17._CurrentRockAngle_k__BackingField;
				this.__2__current = 0x0;
				fVar22 = this._tilt_5__4;
				if (this._tilt_5__4 <= fVar23) {
					fVar22 = fVar23;
				}
				this._tilt_5__4 = fVar22;
				func_0x026009b8(&this.__2__current,0);
				iVar12 = 5;
				goto code_r0x02a5750c;
			}
			break;
		case 6:
			this.__1__state = -1;
			if (this.__8__1 == null) break;
			if (this.__8__1.seated == 1) {
				if ((this._mag_5__3 == null) || (pUVar8 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar8 == null)) break;
				UVar26 = UnityEngine_Transform.get_localRotation(pUVar8);
				pUVar13 = UnityEngine_Quaternion_TypeInfo.static_fields;
				fVar22 = (float)NEON_fminnm(ABS(UVar26.w * (pUVar13.identityQuaternion).w + UVar26.z * (pUVar13.identityQuaternion).z + UVar26.x * (pUVar13.identityQuaternion).x + UVar26.y * (pUVar13.identityQuaternion).y),0x3f800000);
				if ((fVar22 <= 0.999999) && (fVar22 = (float)func_0x05699b20(), 0.5 <= (fVar22 + fVar22) * 57.29578)) goto code_r0x02a56ff4;
				if ((this._mag_5__3 == null) || (pUVar8 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar8 == null)) break;
				UVar24 = UnityEngine_Transform.get_localPosition(pUVar8);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = SQRT(UVar24.z * UVar24.z + UVar24.x * UVar24.x + UVar24.y * UVar24.y) < 0.001;
			}
			else {
		code_r0x02a56ff4:
				bVar3 = false;
			}
			if (__this_04 != null) {
				Wardraft_Dev_LongGunSelfTest.Check(__this_04,bVar3,"...then rocks back into the catch and clicks",in_x3);
				if (((this.w != null) && (this._mag_5__3 != null)) && (pWVar20 = this.w.left, pWVar20 != null)) {
					Wardraft_Interaction_HandGrabber.ClearHeld(pWVar20, this._mag_5__3._Grabbable_k__BackingField);
					if (this.w != null) {
						pWVar20 = this.w.left;
						pWVar21 = this._gun_5__2;
						if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_Dev_LongGunSelfTest.Stroke(pWVar20,pWVar21,0.12,true,true,in_x4);
						this.__2__current = pSVar10;
						func_0x026009b8(&this.__2__current,pSVar10);
						this.__1__state = 7;
						return true;
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (this._gun_5__2 != null) {
				if (this._gun_5__2._HasRoundChambered_k__BackingField == false) {
					bVar3 = false;
				}
				else {
					if (this._mag_5__3 == null) break;
					bVar3 = this._mag_5__3._Rounds_k__BackingField == 0x1d;
				}
				if (__this_04 != null) {
					pSVar7 = "charging handle (right side): chambered";
					Wardraft_Dev_LongGunSelfTest.Check(__this_04,bVar3,"charging handle (right side): chambered",in_x3);
					if (this.w != null) {
						pWVar20 = this.w.right;
						if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_Dev_LongGunSelfTest.Flick(pWVar20,-1,pSVar7);
						this.__2__current = pSVar10;
						func_0x026009b8(&this.__2__current,pSVar10);
						iVar12 = 8;
						goto code_r0x02a5750c;
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if (((this._gun_5__2 != null) && (__this_02 = this._gun_5__2.selector, __this_02 != null)) && (bVar1 = Wardraft_Weapons_FireSelector.get_Mode(__this_02), __this_04 != null)) {
				Wardraft_Dev_LongGunSelfTest.Check(__this_04,bVar1 == 1,"no Auto position (semi only, like the real one)",in_x3);
				if (this.w != null) {
					fVar22 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_03,this._gun_5__2,this.w.right,in_x3);
					this._base1_5__5 = fVar22;
					if (this.w != null) {
						pWVar20 = this.w.right;
						pMVar11 = extraout_x1;
						if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar11 = extraout_x1_00;
						}
						Wardraft_Dev_LongGunSelfTest.Trigger(pWVar20,1.0,pMVar11);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar12 = 9;
						goto code_r0x02a5750c;
					}
				}
			}
			break;
		case 9:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 10;
			goto code_r0x02a5750c;
		case 10:
			this.__1__state = -1;
			if ((this.w != null) && (__this_04 != null)) {
				fVar22 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_00,this._gun_5__2,this.w.right,in_x3);
				this._one_5__6 = fVar22 - this._base1_5__5;
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,0.4);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				iVar12 = 0xb;
				goto code_r0x02a5750c;
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (this.w != null) {
				pWVar20 = this.w.right;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar11 = extraout_x1_01;
				}
				Wardraft_Dev_LongGunSelfTest.Trigger(pWVar20,0.0,pMVar11);
				pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar6,0.8);
				this.__2__current = pIVar6;
				func_0x026009b8(&this.__2__current,pIVar6);
				iVar12 = 0xc;
				goto code_r0x02a5750c;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (__this_04 != null)) {
				Wardraft_Dev_LongGunSelfTest.Check(__this_04,this.__8__1.shots == 1,"holding the trigger fires once",in_x3);
				if (this._gun_5__2 != null) {
					ppWVar16 = &this._fg_5__7;
					*ppWVar16 = this._gun_5__2.foregrip;
					func_0x026009b8(ppWVar16);
					if ((this.w != null) && (pWVar20 = this.w.left, pWVar20 != null)) {
						pUVar8 = UnityEngine_Component.get_transform(pWVar20);
						if ((*ppWVar16 != null) && (pUVar5 = UnityEngine_Component.get_transform(*ppWVar16), pUVar5 != null)) {
							UVar24 = UnityEngine_Transform.get_position(pUVar5);
							if ((*ppWVar16 != null) && (pUVar5 = UnityEngine_Component.get_transform(*ppWVar16), pUVar5 != null)) {
								UVar25 = UnityEngine_Transform.get_forward(pUVar5);
								if (pUVar8 != null) {
									value_00.z = UVar24.z + UVar25.z * 0.05;
									value_00.y = UVar24.y + UVar25.y * 0.05;
									value_00.x = UVar24.x + UVar25.x * 0.05;
									UnityEngine_Transform.set_position(pUVar8,value_00);
									if ((this.w != null) && (this._fg_5__7 != null)) {
										Wardraft_Weapons_GunForegrip.BeginInteract(this._fg_5__7,this.w.left);
										pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar6,0.5);
										this.__2__current = pIVar6;
										func_0x026009b8(&this.__2__current,pIVar6);
										iVar12 = 0xd;
										goto code_r0x02a5750c;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if ((this.w != null) && (__this_04 != null)) {
				fVar22 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_00,this._gun_5__2,this.w.right,in_x3);
				this._base2_5__8 = fVar22;
				if (this.w != null) {
					pWVar20 = this.w.right;
					pMVar11 = extraout_x1_02;
					if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar11 = extraout_x1_03;
					}
					Wardraft_Dev_LongGunSelfTest.Trigger(pWVar20,1.0,pMVar11);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar12 = 0xe;
					goto code_r0x02a5750c;
				}
			}
			break;
		case 0xe:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar12 = 0xf;
		code_r0x02a5750c:
			this.__1__state = iVar12;
			return true;
		case 0xf:
			this.__1__state = -1;
			if ((this.w != null) && (__this_04 != null)) {
				fVar22 = Wardraft_Dev_LongGunSelfTest.MuzzleClimb(__this_00,this._gun_5__2,this.w.right,in_x3);
				this._twoHand_5__9 = fVar22 - this._base2_5__8;
				if (this.w != null) {
					pWVar20 = this.w.right;
					pMVar11 = extraout_x1_04;
					if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar11 = extraout_x1_05;
					}
					Wardraft_Dev_LongGunSelfTest.Trigger(pWVar20,0.0,pMVar11);
					pIVar6 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar6,0.5);
					this.__2__current = pIVar6;
					func_0x026009b8(&this.__2__current,pIVar6);
					iVar12 = 0x10;
					goto code_r0x02a5750c;
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (this.w != null) {
				__this_05 = this._fg_5__7;
				pWVar20 = this.w.left;
				if (__this_05 != null) {
					Wardraft_Weapons_GunForegrip.EndInteract(__this_05,pWVar20,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
					fStack_64 = this._one_5__6;
					if (fStack_64 <= 4.0) {
						bVar3 = false;
					}
					else {
						bVar3 = this._twoHand_5__9 * 1.5 < fStack_64;
					}
					pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_64);
					fStack_68 = this._twoHand_5__9;
					arg1 = func_0x02600b74(float_TypeInfo,&fStack_68);
					pMVar11 = 0x0;
					pSVar7 = System_String.Format("snappy recoil, much harsher one-handed ({0:F1}°) than two-handed ({1:F1}°)",pIVar6,arg1);
					if (__this_04 != null) {
						Wardraft_Dev_LongGunSelfTest.Check(__this_04,bVar3,pSVar7,pMVar11);
						if (this._gun_5__2 != null) {
							pWVar17 = this._gun_5__2.magazineWell;
							if (pWVar17 != null) {
								Wardraft_Weapons_MagazineWell.Eject(pWVar17,UnityEngine_Vector3.zeroVector);
								if ((this._mag_5__3 != null) && (pUVar8 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar8 != null)) {
									UVar26 = UnityEngine_Transform.get_rotation(pUVar8);
									if ((this._gun_5__2 != null) && (pUVar8 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar8 != null)) {
										UVar27 = UnityEngine_Transform.get_rotation(pUVar8);
										fVar22 = (float)NEON_fminnm(ABS(UVar26.w * UVar27.w + UVar26.z * UVar27.z + UVar26.x * UVar27.x + UVar26.y * UVar27.y), 0x3f800000);
										fVar23 = 0.0;
										if (fVar22 <= 0.999999) {
											fVar22 = (float)func_0x05699b20();
											fVar23 = (fVar22 + fVar22) * 57.29578;
										}
										if ((this._gun_5__2 != null) && (pWVar17 = this._gun_5__2.magazineWell, pWVar17 != null)) {
											pWVar18 = pWVar17._Current_k__BackingField;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = UnityEngine_Object.op_Equality(pWVar18,null);
											fStack_64 = fVar23;
											pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_64);
											pSVar7 = System_String.Format("mag release: the mag rocks forward out ({0:F0}°)",pIVar6);
											Wardraft_Dev_LongGunSelfTest.Check(__this_04,15.0 < fVar23 && bVar3,pSVar7,pMVar11);
											if (((this.w != null) && (pWVar9 = Wardraft_Dev_LongGunSelfTest_World.get_Item(this.w,0xd,pSVar7), pWVar9 != null)) && (this.w != null)) {
												pWVar14 = pWVar9._Grabbable_k__BackingField;
												pWVar20 = this.w.right;
												if (pWVar14 != null) {
													Wardraft_Interaction_Grabbable.EndInteract(pWVar14,pWVar20, UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
													pIVar6 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
													UnityEngine_WaitForSeconds.ctor(pIVar6,0.3);
													this.__2__current = pIVar6;
													func_0x026009b8(&this.__2__current,pIVar6);
													iVar12 = 0x11;
													goto code_r0x02a5750c;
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
		case 0x11:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Taiga>d__56_System_Collections_IEnumerator_Reset__);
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
private sealed class LongGunSelfTest.<Test>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1253
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public LongGunSelfTest <>4__this; // 0x20
	private LongGunSelfTest.World <A>5__2; // 0x28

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
		Wardraft_Dev_LongGunSelfTest_World_o *pWVar3;
		Il2CppObject *pIVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		int iVar5;
		System_Collections_Generic_List_LongGunSelfTest_World__o *pSVar6;
		Wardraft_Dev_LongGunSelfTest_o *__this_04;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		System_Text_StringBuilder_o **ppSVar9;
		UnityEngine_Transform_o *x;
		UnityEngine_Transform_o **ppUVar10;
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
		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_LongGunSelfTest._Running_k__BackingField = true;
			if (__this_04 != null) {
				__this_04.failures = 0;
				__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_00,"=== Long gun self-test (Harrow 12, Marten C5, Taiga 39) ===\n");
				ppSVar9 = &__this_04.report;
				*ppSVar9 = __this_00;
				func_0x026009b8(ppSVar9,__this_00);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(0x0,null);
				if (bVar1) {
					if (*ppSVar9 != null) {
						System_Text_StringBuilder.AppendLine(*ppSVar9,"  FAIL  prefabs missing: run Tools > WARDRAFT > Guns > Build Long Guns");
						__this_04.failures = __this_04.failures + 1;
						method_00 = extraout_x1_00;
						goto code_r0x02a57c4c;
					}
				}
				else {
					__this_02 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
					Wardraft_Dev_FakeItemServer.ctor(__this_02);
					__this_04.server = __this_02;
					func_0x026009b8(&__this_04.server,__this_02);
					__this_03 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_03,"__LongGunTestHead");
					if (__this_03 != null) {
						pUVar8 = UnityEngine_GameObject.get_transform(__this_03);
						ppUVar10 = &__this_04.head;
						*ppUVar10 = pUVar8;
						func_0x026009b8(ppUVar10,pUVar8);
						Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar10;
						func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
						origin.z = 6000.0;
						origin.x = 6000.0;
						origin.y = 300.0;
						pWVar3 = Wardraft_Dev_LongGunSelfTest.MakeWorld(__this_04,"A",1,origin,in_x3);
						this._A_5__2 = pWVar3;
						func_0x026009b8();
						pIVar4 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar4,1.0);
						this.__2__current = pIVar4;
						func_0x026009b8(&this.__2__current,pIVar4);
						this.__1__state = 1;
						return true;
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_LongGunSelfTest.Harrow(__this_04,this._A_5__2,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 2;
		code_r0x02a579c8:
				this.__1__state = iVar5;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_LongGunSelfTest.Marten(__this_04,this._A_5__2,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 3;
				goto code_r0x02a579c8;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_LongGunSelfTest.Taiga(__this_04,this._A_5__2,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 4;
				goto code_r0x02a579c8;
			}
			break;
		case 4:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_LongGunSelfTest.IronSights(__this_04,this._A_5__2,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 5;
				goto code_r0x02a579c8;
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_LongGunSelfTest.FlickInput(__this_04,method);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 6;
				goto code_r0x02a579c8;
			}
			break;
		case 6:
			this.__1__state = -1;
			if (__this_04 != null) {
				pSVar2 = Wardraft_Dev_LongGunSelfTest.Network(__this_04,this._A_5__2,in_x2);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 7;
				goto code_r0x02a579c8;
			}
			break;
		case 7:
			this.__1__state = -1;
			if ((__this_04 != null) && (__this_04.worlds != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8, __this_04.worlds,  Method_System_Collections_Generic_List<LongGunSelfTest_World>_GetEnumerator__);
				SStack_70._index = SStack_a8._index;
				SStack_70._version = SStack_a8._version;
				SStack_70._list = SStack_a8._dictionary;
				SStack_70._current = SStack_a8._currentValue;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<LongGunSelfTest_World>_MoveNext__), pIVar4 = SStack_70._current, bVar1) {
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
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<LongGunSelfTest_World>_Dispose__);
				if (__this_04.worlds != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8, __this_04.worlds,  Method_System_Collections_Generic_List<LongGunSelfTest_World>_GetEnumerator__);
					SStack_70._index = SStack_a8._index;
					SStack_70._version = SStack_a8._version;
					SStack_70._list = SStack_a8._dictionary;
					SStack_70._current = SStack_a8._currentValue;
					while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<LongGunSelfTest_World>_MoveNext__), bVar1) {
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
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<LongGunSelfTest_World>_Dispose__);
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
						method_00 = extraout_x1_01;
						if (bVar1) {
							if (__this_04.head == null) break;
							pUVar7 =  UnityEngine_Component.get_gameObject(__this_04.head);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							UnityEngine_Object.Destroy(pUVar7);
							method_00 = extraout_x1_02;
						}
		code_r0x02a57c4c:
						Wardraft_Dev_LongGunSelfTest.Finish(__this_04,method_00);
						return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_LongGunSelfTest_<Test>d__52_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class LongGunSelfTest : MonoBehaviour // TypeDefIndex: 1254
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
	private const int HarrowId = 11;
	private const int MartenId = 12;
	private const int TaigaId = 13;
	private const int MartenMag1 = 14;
	private const int MartenMag2 = 15;
	private const int TaigaMag1 = 16;
	private const int TaigaMag2 = 17;
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly List<LongGunSelfTest.World> worlds; // 0x30
	[TupleElementNames(new[] { "viewer", "actor", "left" })]
	private readonly Dictionary<ValueTuple<LongGunSelfTest.World, int, bool>, Transform> proxies; // 0x38
	private FakeItemServer server; // 0x40
	private Transform head; // 0x48
	private static float LastStrokeMax; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LongGunSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_LongGunSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LongGunSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_LongGunSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LongGunSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LongGunSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_LongGunSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_LongGunSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_LongGunSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_LongGunSelfTest.Test(this,method);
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
		Wardraft_Dev_LongGunSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_LongGunSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_LongGunSelfTest_TypeInfo.static_fields;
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

	private LongGunSelfTest.World MakeWorld(string name, int actor, Vector3 origin)
	{
		uint uVar1;
		Il2CppObject *__this_00;
		System_String_o *pSVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar6;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		System_Func_T1__T2__TResult__o *__this_02;
		System_Collections_Generic_List_LongGunSelfTest_World__o *__this_03;
		System_String_o *path;
		System_String_o *path_00;
		System_String_o *path_01;
		System_String_o *path_02;
		System_String_o *path_03;
		System_String_o *path_04;
		System_String_o *path_05;
		MethodInfo *pMVar7;
		Wardraft_Dev_LongGunSelfTest_World_array *pWVar8;
		void **ppvVar9;
		long lVar10;
		void *pvVar11;
		undefined8 *puVar12;
		Wardraft_Dev_LongGunSelfTest_World_o *pWVar13;
		Wardraft_Network_Items_IItemTransport_o *transport;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		UnityEngine_Vector3_o local_02;
		undefined1 auVar14 [16];

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass32_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			auVar14 = func_0x02600c80(Wardraft_Dev_LongGunSelfTest_World_TypeInfo);
			pWVar13 = auVar14._0_8_;
			Wardraft_Dev_LongGunSelfTest_World.ctor(pWVar13,auVar14._8_8_);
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
				pSVar2 = System_String.Concat("__LongGunTest_",name);
				pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar3,pSVar2);
				if ((pUVar3 != null) && (pUVar4 = UnityEngine_GameObject.get_transform(pUVar3), pvVar11 != (void *)0x0)) {
					puVar12 = (undefined8 *)((long)pvVar11 + 0x38);
					*puVar12 = pUVar4;
					func_0x026009b8(puVar12,pUVar4);
					if ((*ppvVar9 != (void *)0x0) && (pUVar4 = *(UnityEngine_Transform_o **)((long)*ppvVar9 + 0x38), pUVar4 != null)) {
						UnityEngine_Transform.set_position(pUVar4,origin);
						pUVar3 = UnityEngine_GameObject.CreatePrimitive(3);
						if (pUVar3 != null) {
							pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
							if ((*ppvVar9 != (void *)0x0) && (pUVar4 != null)) {
								pMVar7 = 0x0;
								UnityEngine_Transform.SetParent(pUVar4,*(UnityEngine_Transform_o **)((long)*ppvVar9 + 0x38),false);
								pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
								if (pUVar4 != null) {
									UnityEngine_Transform.set_localPosition(pUVar4,(UnityEngine_Vector3_o)ZEXT812(0xbf00000000000000));
									pUVar4 = UnityEngine_GameObject.get_transform(pUVar3);
									if (pUVar4 != null) {
										value.z = 20.0;
										value.x = 20.0;
										value.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar4,value);
										pWVar13 = *ppvVar9;
										if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar5 = Wardraft_Dev_LongGunSelfTest.FakeHand(pWVar13,"RightHand",5, (UnityEngine_Vector3_o)ZEXT812(0x3f99999a3e99999a),pMVar7);
										if (pWVar13 != null) {
											pWVar13.right = pWVar5;
											func_0x026009b8(&pWVar13.right,pWVar5);
											pWVar13 = *ppvVar9;
											pWVar5 = Wardraft_Dev_LongGunSelfTest.FakeHand(pWVar13,"LeftHand",4, (UnityEngine_Vector3_o)ZEXT812(0x3f99999abe99999a),pMVar7);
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
															pSVar2 = System_String.Concat("LongNet-",name);
															__this_01 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
															Wardraft_Network_Items_ItemNetwork.ctor(__this_01,transport,pSVar2);
															if (__this_01 != null) {
																(__this_01._WorldOrigin_k__BackingField).x = origin.x;
																(__this_01._WorldOrigin_k__BackingField).y = origin.y;
																(__this_01._WorldOrigin_k__BackingField).z = origin.z;
																*(undefined8 *)((long)pvVar11 + 0x20) = __this_01;
																func_0x026009b8((undefined8 *)((long)pvVar11 + 0x20),__this_01);
																pvVar11 = *ppvVar9;
																if ((pvVar11 != (void *)0x0) && (*(long *)((long)pvVar11 + 0x18) != 0)) {
																	*(undefined8 *)(*(long *)((long)pvVar11 + 0x18) + 0x20) = *(undefined8 *)((long)pvVar11 + 0x20);
																	func_0x026009b8();
																	if (*ppvVar9 != (void *)0x0) {
																		lVar10 = *(long *)((long)*ppvVar9 + 0x18);
																		__this_02 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
																		pMVar7 = 0x0;
																		System_Func<int,_bool,_object>.ctor(__this_02,__this_00, (longlong) Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass32_0_<MakeWorld>b__0__,null);
																		if (lVar10 != 0) {
																			puVar12 = (undefined8 *)(lVar10 + 0x30);
																			*puVar12 = __this_02;
																			func_0x026009b8(puVar12,__this_02);
																			Wardraft_Dev_LongGunSelfTest.Spawn(*ppvVar9,path,0xb, (UnityEngine_Vector3_o)(ZEXT412(0x3dcccccd) << 0x20), pMVar7);
																			Wardraft_Dev_LongGunSelfTest.Spawn(*ppvVar9,path_00,0xc, (UnityEngine_Vector3_o)ZEXT812(0x3dcccccd3fc00000), pMVar7);
																			Wardraft_Dev_LongGunSelfTest.Spawn(*ppvVar9,path_01,0xd, (UnityEngine_Vector3_o)ZEXT812(0x3dcccccd40400000), pMVar7);
																			local.z = 1.0;
																			local.x = 1.5;
																			local.y = 0.1;
																			Wardraft_Dev_LongGunSelfTest.Spawn(*ppvVar9,path_02,0xe,local,pMVar7);
																			local_00.z = 1.0;
																			local_00.x = 1.8;
																			local_00.y = 0.1;
																			Wardraft_Dev_LongGunSelfTest.Spawn(*ppvVar9,path_03,0xf,local_00,pMVar7);
																			local_01.z = 1.0;
																			local_01.x = 3.0;
																			local_01.y = 0.1;
																			Wardraft_Dev_LongGunSelfTest.Spawn(*ppvVar9,path_04,0x10,local_01,pMVar7);
																			local_02.z = 1.0;
																			local_02.x = 3.3;
																			local_02.y = 0.1;
																			Wardraft_Dev_LongGunSelfTest.Spawn(*ppvVar9,path_05,0x11,local_02,pMVar7);
																			pMVar7 = Method_System_Collections_Generic_List<LongGunSelfTest_World>_Add__;
																			__this_03 = this.worlds;
																			if (__this_03 !=  0x0) {
																				pWVar13 = *ppvVar9;
																				pWVar8 = __this_03._items;
																				__this_03._version = __this_03._version + 1;
																				if (pWVar8 != null)
																				{
																					uVar1 = __this_03._size;
																					if (uVar1 < (uint)pWVar8.Length) {
																						__this_03._size = uVar1 + 1;
																						pWVar8[(int)uVar1] = pWVar13;
																						func_0x026009b8(pWVar8.m_Items + (int)uVar1);
																					}
																					else {
																						System_Collections_Generic_List<object>.AddWithResize( __this_03,pWVar13, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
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
		ThrowNullReferenceException();
	}

	private static HandGrabber FakeHand(LongGunSelfTest.World w, string name, XRNode node, Vector3 local)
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
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_LongGunSelfTest.HandNodeField;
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

	private static void Spawn(LongGunSelfTest.World w, string path, int id, Vector3 local)
	{
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Object_o *this;
		System_String_o *pSVar1;
		Il2CppObject *arg2;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		System_String_o *extraout_x1_01;
		System_String_o *arg0;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o position;
		int iStack_44;

		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,path);
			path = extraout_x1_00;
		}
		if (w != null) {
			fVar3 = (w.origin).x;
			fVar2 = (w.origin).y;
			fVar4 = (w.origin).z;
			rotation = UnityEngine_Quaternion.identityQuaternion;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,path);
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

	private Transform Proxy(LongGunSelfTest.World viewer, int actor, bool left)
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
		System_Collections_Generic_List_LongGunSelfTest_World__o *__this_02;
		undefined4 uStack_64;
		System_ValueTuple_object__int__bool__o SStack_60;
		UnityEngine_Transform_o *pUStack_48;

		SStack_60.Item1 = 0x0;
		SStack_60.Item2 = 0;
		SStack_60.Item3 = false;
		SStack_60._13_3_ = 0;
		pUStack_48 = 0x0;
		pIVar3 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass35_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_02a4c0b0;
		*(int *)&pIVar3[1].klass = actor;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,viewer,actor,left,  Method_System_ValueTuple<LongGunSelfTest_World,_int,_bool>__ctor__);
		if (this.proxies == null) goto LAB_02a4c0b0;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(this.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02a4bf64;
		}
		else {
		LAB_02a4bf64:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), viewer == null)) || (pUStack_48 == null)) goto LAB_02a4c0b0;
			UnityEngine_Transform.SetParent(pUStack_48,viewer.root,true);
			if (this.proxies == null) goto LAB_02a4c0b0;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(this.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = this.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<LongGunSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass35_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_02a4c0b0:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<LongGunSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_02a4c0b0;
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
		System_Collections_Generic_List_LongGunSelfTest_World__o *__this_02;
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
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.GetEnumerator(auStack_100, this.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_GetEnumerator__);
			uStack_c8 = auStack_100._8_8_;
			auStack_d0 = (undefined1  [8])auStack_100._0_8_;
			pIStack_b8 = pIStack_e8;
			pIStack_c0 = pIStack_f0;
			uStack_a8 = uStack_d8;
			pIStack_b0 = pIStack_e0;
			while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_MoveNext__), bVar2) {
				__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass36_0_TypeInfo);
				System_Object.ctor(__this_00);
				pIStack_f0 = pIStack_b0;
				auStack_100._8_8_ = pIStack_b8;
				auStack_100._0_8_ = pIStack_c0;
				__this_00[2].klass = pIStack_b0;
				__this_00[1].monitor = pIStack_b8;
				__this_00[1].klass = pIStack_c0;
				func_0x026009b8(__this_00 + 1,0);
				__this_02 = this.worlds;
				__this_01 =  func_0x02600c80(System_Predicate<LongGunSelfTest_World>_TypeInfo);
				System_Predicate<object>.ctor(__this_01,__this_00, (longlong)Method_Wardraft_Dev_LongGunSelfTest_<>c__DisplayClass36_0_<Update>b__0__, 0x0);
				pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<LongGunSelfTest_World>_Find__);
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
			System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_Dispose__);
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
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<LongGunSelfTest_World>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<LongGunSelfTest_World>_MoveNext__);
				if (!bVar1) break;
				__this_00 = SStack_38._current[2].klass;
				deltaTime = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<LongGunSelfTest_World>_Dispose__);
		}
		return;
	}

	private static void Trigger(HandGrabber hand, float v)
	{
		Il2CppObject *value;
		MethodInfo *extraout_x1;
		System_Reflection_PropertyInfo_o *this;
		float fStack_24;

		if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo,method);
		}
		this = Wardraft_Dev_LongGunSelfTest.TriggerProperty;
		fStack_24 = v;
		value = func_0x02600b74(float_TypeInfo,&fStack_24);
		if (this != null) {
			System_Reflection_PropertyInfo.SetValue(this,hand,value);
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Pull>d__39))]
	private static IEnumerator Pull(HandGrabber hand)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Pull>d__39_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		return this;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Flick>d__40))]
	private static IEnumerator Flick(HandGrabber hand, int dir)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Flick>d__40_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(int *)&this[1].field_0x10 = dir;
		return this;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Grab>d__41))]
	private static IEnumerator Grab(HandGrabber hand, Grabbable g)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Grab>d__41_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(Wardraft_Interaction_Grabbable_o **)&this[1].field_0x10 = g;
		func_0x026009b8(&this[1].field_0x10,g);
		return this;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<GrabGun>d__42))]
	private IEnumerator GrabGun(LongGunSelfTest.World w, int id)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<GrabGun>d__42_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(int *)&__this_00[1].field_0x10 = id;
		return __this_00;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Stroke>d__44))]
	private static IEnumerator Stroke(HandGrabber hand, Gun gun, float back, bool release = True, bool returnForward = True)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Stroke>d__44_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Interaction_HandGrabber_o **)&this[1].field_0x10 = hand;
		func_0x026009b8(&this[1].field_0x10,hand);
		this[1].monitor = gun;
		func_0x026009b8(&this[1].monitor,gun);
		*(float *)&this[2].klass = back;
		*(bool *)((long)&this[2].klass + 5) = release;
		*(bool *)((long)&this[2].klass + 4) = returnForward;
		return this;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Insert>d__46))]
	private static IEnumerator Insert(HandGrabber hand, Gun gun, Magazine mag, float wait = 0.35)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Insert>d__46_TypeInfo);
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

	private static int ActiveBullets()
	{
		System_Object_array *pSVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Bullet>__);
		if (pSVar1 != null) {
			return (int)pSVar1.Length;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<ShootTarget>d__49))]
	private static IEnumerator ShootTarget(Gun gun, HandGrabber hand, float distance, Action<int> result)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<ShootTarget>d__49_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = gun;
		func_0x026009b8(&this[1].monitor,gun);
		this[2].klass = hand;
		func_0x026009b8(this + 2,hand);
		*(float *)&this[1].field_0x10 = distance;
		this[2].monitor = result;
		func_0x026009b8(&this[2].monitor,result);
		return this;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<IronSights>d__50))]
	private IEnumerator IronSights(LongGunSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<IronSights>d__50_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_LongGunSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		return __this_00;
	}

	private float MuzzleClimb(Gun gun, HandGrabber hand)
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

	[IteratorStateMachine(typeof(LongGunSelfTest.<Test>d__52))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Test>d__52_TypeInfo,method);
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
		Wardraft_Dev_LongGunSelfTest_c *pWVar3;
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
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_LongGunSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_LongGunSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_LongGunSelfTest_TypeInfo.static_fields,pSVar2);
				iVar1 = this.failures;
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Dev_LongGunSelfTest_TypeInfo;
				Wardraft_Dev_LongGunSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Dev_LongGunSelfTest_TypeInfo;
				}
				pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_LongGunSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_LongGunSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Harrow>d__54))]
	private IEnumerator Harrow(LongGunSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Harrow>d__54_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_LongGunSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Marten>d__55))]
	private IEnumerator Marten(LongGunSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Marten>d__55_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_LongGunSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Taiga>d__56))]
	private IEnumerator Taiga(LongGunSelfTest.World w)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Taiga>d__56_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_LongGunSelfTest_World_o **)&__this_00[1].field_0x10 = w;
		func_0x026009b8(&__this_00[1].field_0x10,w);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<FlickInput>d__57))]
	private IEnumerator FlickInput()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<FlickInput>d__57_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(LongGunSelfTest.<Network>d__58))]
	private IEnumerator Network(LongGunSelfTest.World A)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_LongGunSelfTest_<Network>d__58_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(Wardraft_Dev_LongGunSelfTest_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_LongGunSelfTest_World__o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<LongGunSelfTest_World>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<LongGunSelfTest_World>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>_TypeInfo);
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<ValueTuple<LongGunSelfTest_World,_int,_bool>,_Transform>__ctor__);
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
		Wardraft_Dev_LongGunSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_LongGunSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_LongGunSelfTest_TypeInfo.static_fields;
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

