// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class CombatSelfTest.TestTarget : IHittable // TypeDefIndex: 837
{
	// Fields
	public int Health; // 0x10
	public int LastDamage; // 0x14
	public int Hits; // 0x18
	public HitZone LastZone; // 0x1C

	// Methods

	public void OnBulletHit(in BulletHit hit)
	{
		int iVar1;
		int iVar2;
		Wardraft_Combat_BulletHit_o WStack_70;

		WStack_70.graze = false;
		WStack_70.throughLimb = false;
		WStack_70._82_6_ = 0;
		WStack_70.gun = 0x0;
		WStack_70.origin.y = 0.0;
		WStack_70.origin.z = 0.0;
		WStack_70.shooterGun = 0x0;
		WStack_70.gunItemId = 0;
		WStack_70.sequence = 0;
		WStack_70._70_2_ = 0;
		WStack_70.normal.y = 0.0;
		WStack_70.normal.z = 0.0;
		WStack_70.point.z = 0.0;
		WStack_70.normal.x = 0.0;
		WStack_70.direction.z = 0.0;
		WStack_70.origin.x = 0.0;
		WStack_70.direction.x = 0.0;
		WStack_70.direction.y = 0.0;
		WStack_70.point.x = 0.0;
		WStack_70.point.y = 0.0;
		WStack_70.hitbox = 0x0;
		if (0 < this.Health) {
			this.Hits = this.Hits + 1;
			this.LastZone = hit.hitbox.zone;
			func_0x05699ae0(&WStack_70,hit,0x58);
			iVar2 = Wardraft_Combat_BulletHit.get_Damage(&WStack_70);
			iVar1 = this.Health;
			if (iVar1 <= iVar2) {
				iVar2 = iVar1;
			}
			this.Health = iVar1 - iVar2;
			this.LastDamage = iVar2;
		}
		return;
	}

	public void .ctor()
	{
		this.Health = 100;
		return;
	}

	private void Wardraft.Combat.IHittable.OnBulletHit(in BulletHit hit)
	{
		int iVar1;
		int iVar2;
		Wardraft_Combat_BulletHit_o WStack_70;

		WStack_70.graze = false;
		WStack_70.throughLimb = false;
		WStack_70._82_6_ = 0;
		WStack_70.gun = 0x0;
		WStack_70.origin.y = 0.0;
		WStack_70.origin.z = 0.0;
		WStack_70.shooterGun = 0x0;
		WStack_70.gunItemId = 0;
		WStack_70.sequence = 0;
		WStack_70._70_2_ = 0;
		WStack_70.normal.y = 0.0;
		WStack_70.normal.z = 0.0;
		WStack_70.point.z = 0.0;
		WStack_70.normal.x = 0.0;
		WStack_70.direction.z = 0.0;
		WStack_70.origin.x = 0.0;
		WStack_70.direction.x = 0.0;
		WStack_70.direction.y = 0.0;
		WStack_70.point.x = 0.0;
		WStack_70.point.y = 0.0;
		WStack_70.hitbox = 0x0;
		if (0 < this.Health) {
			this.Hits = this.Hits + 1;
			this.LastZone = hit.hitbox.zone;
			func_0x05699ae0(&WStack_70,hit,0x58);
			iVar2 = Wardraft_Combat_BulletHit.get_Damage(&WStack_70);
			iVar1 = this.Health;
			if (iVar1 <= iVar2) {
				iVar2 = iVar1;
			}
			this.Health = iVar1 - iVar2;
			this.LastDamage = iVar2;
		}
		return;
	}
}

// Namespace: 
private class CombatSelfTest.CWorld // TypeDefIndex: 838
{
	// Fields
	public string name; // 0x10
	public Vector3 origin; // 0x18
	public FakeCombatServer.Client client; // 0x28
	public CombatNetwork core; // 0x30
	public Transform root; // 0x38
	public readonly Dictionary<int, PlayerCombatState> models; // 0x40
	public int hits; // 0x48
	public int headHits; // 0x4C
	public int kills; // 0x50
	public int killHead; // 0x54
	public int died; // 0x58

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_PlayerCombatState>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>__ctor__);
		this.models = __this_00;
		func_0x026009b8(&this.models,__this_00);
		return;
	}
}

// Namespace: 
private class CombatSelfTest.IWorld // TypeDefIndex: 839
{
	// Fields
	public string name; // 0x10
	public Vector3 origin; // 0x18
	public FakeItemServer.Client client; // 0x28
	public ItemNetwork core; // 0x30
	public Transform root; // 0x38
	public HandGrabber right; // 0x40

	// Methods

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
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class CombatSelfTest.<>c // TypeDefIndex: 840
{
	// Fields
	public static readonly CombatSelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__25_3; // 0x8
	public static Predicate<HandGrabber> <>9__39_0; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_CombatSelfTest___c_o *this;
		Wardraft_Dev_CombatSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_CombatSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_CombatSelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <MakeCWorld>b__25_3(int _)
	{
		return 0x0;
	}

	internal bool <PartC>b__39_0(HandGrabber h)
	{
		if (h != null) {
			return h.handNode == 5;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private struct CombatSelfTest.<>c__DisplayClass24_0 // TypeDefIndex: 841
{
	// Fields
	public CombatSelfTest.CWorld w; // 0x0
	public GameObject go; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 842
{
	// Fields
	public CombatSelfTest.CWorld w; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <MakeCWorld>b__0(HitZone z, Gun g)
	{
		Wardraft_Dev_CombatSelfTest_CWorld_o *pWVar1;

		pWVar1 = this.w;
		if (pWVar1 != null) {
			pWVar1.hits = pWVar1.hits + 1;
			if (z == 1) {
				pWVar1.headHits = pWVar1.headHits + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <MakeCWorld>b__1(int v, bool head)
	{
		Wardraft_Dev_CombatSelfTest_CWorld_o *pWVar1;

		pWVar1 = this.w;
		if (pWVar1 != null) {
			pWVar1.kills = pWVar1.kills + 1;
			if (head) {
				pWVar1.killHead = pWVar1.killHead + 1;
			}
			return;
		}
		ThrowNullReferenceException(this,v);
	}

	internal void <MakeCWorld>b__2(int k)
	{
		Wardraft_Dev_CombatSelfTest_CWorld_o *pWVar1;

		pWVar1 = this.w;
		if (pWVar1 != null) {
			pWVar1.died = pWVar1.died + 1;
			return;
		}
		ThrowNullReferenceException(this,k);
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSelfTest.<>c__DisplayClass34_0 // TypeDefIndex: 843
{
	// Fields
	public CombatSelfTest <>4__this; // 0x10
	public CombatSelfTest.IWorld w; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Transform <MakeIWorld>b__0(int a, bool left)
	{
		System_ValueTuple_object__int__bool__o key;
		System_ValueTuple_object__int__bool__o key_00;
		bool bVar1;
		Il2CppObject *pIVar2;
		Il2CppObject *arg0;
		System_String_o *name;
		UnityEngine_GameObject_o *__this_00;
		System_Predicate_object__o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Dev_CombatSelfTest_o *pWVar4;
		Wardraft_Dev_CombatSelfTest_IWorld_o *item1;
		System_Collections_Generic_List_CombatSelfTest_IWorld__o *__this_02;
		undefined4 uStack_54;
		System_ValueTuple_object__int__bool__o SStack_50;
		UnityEngine_Transform_o *pUStack_38;

		pWVar4 = this.__4__this;
		item1 = this.w;
		SStack_50.Item1 = 0x0;
		SStack_50.Item2 = 0;
		SStack_50.Item3 = false;
		SStack_50._13_3_ = 0;
		pUStack_38 = 0x0;
		pIVar2 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c__DisplayClass35_0_TypeInfo);
		System_Object.ctor(pIVar2);
		if (pIVar2 == null) goto LAB_029069d8;
		*(int *)&pIVar2[1].klass = a;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_50,item1,a,left,  Method_System_ValueTuple<CombatSelfTest_IWorld,_int,_bool>__ctor__);
		if (pWVar4.proxies == null) goto LAB_029069d8;
		key.Item2 = SStack_50.Item2;
		key.Item3 = SStack_50.Item3;
		key._13_3_ = SStack_50._13_3_;
		key.Item1 = SStack_50.Item1;
		bVar1 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(pWVar4.proxies,key, (Il2CppObject **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_TryGetValue__);
		pUVar3 = pUStack_38;
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (bVar1) goto LAB_029068ac;
		}
		else {
		LAB_029068ac:
			uStack_54 = *(undefined4 *)&pIVar2[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_54);
			name = System_String.Format("Proxy_{0}",arg0);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_38 = UnityEngine_GameObject.get_transform(__this_00), item1 == null)) || (pUStack_38 == null)) goto LAB_029069d8;
			UnityEngine_Transform.SetParent(pUStack_38,item1.root,true);
			if (pWVar4.proxies == null) goto LAB_029069d8;
			key_00.Item2 = SStack_50.Item2;
			key_00.Item3 = SStack_50.Item3;
			key_00._13_3_ = SStack_50._13_3_;
			key_00.Item1 = SStack_50.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(pWVar4.proxies,key_00, pUStack_38,  Method_System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = pWVar4.iworlds;
		__this_01 =  func_0x02600c80(System_Predicate<CombatSelfTest_IWorld>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar2, (longlong)Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass35_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_029069d8:
			ThrowNullReferenceException();
		}
		pIVar2 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<CombatSelfTest_IWorld>_Find__);
		pUVar3 = 0x0;
		if (pIVar2 != null) {
			if (pIVar2[2].monitor == (void *)0x0) goto LAB_029069d8;
			pUVar3 = 0x0;
			if (*(char *)((long)pIVar2[2].monitor + 0x28) != '\0') {
				pUVar3 = pUStack_38;
			}
		}
		return pUVar3;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSelfTest.<>c__DisplayClass35_0 // TypeDefIndex: 844
{
	// Fields
	public int actor; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Proxy>b__0(CombatSelfTest.IWorld x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == this.actor;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSelfTest.<>c__DisplayClass36_0 // TypeDefIndex: 845
{
	// Fields
	public KeyValuePair<ValueTuple<CombatSelfTest.IWorld, int, bool>, Transform> kv; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <UpdateProxies>b__0(CombatSelfTest.IWorld x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == (this.kv).key.Item2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSelfTest.<>c__DisplayClass38_0 // TypeDefIndex: 846
{
	// Fields
	public CombatSelfTest.IWorld B; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <PartB>b__0(NetworkedGrabbable x)
	{
		int iVar1;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;

		if ((this.B != null) && (__this_00 = this.B.core, __this_00 != null)) {
			iVar1 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(__this_00,x);
			return 999 < iVar1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSelfTest.<>c__DisplayClass39_0 // TypeDefIndex: 847
{
	// Fields
	public CombatNetwork core; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal string <PartC>b__1(int a)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Combat_PlayerNames_c *pWVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_Dictionary_int__object__o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_PlayerNames_StaticFields *pWVar6;
		System_Func_int__string__o *pSVar7;
		System_String_o *pSStack_40;
		System_String_o *apSStack_38 [2];
		int iStack_24;

		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		iStack_24 = a;
		pSStack_40 = 0x0;
		apSStack_38[0] = 0x0;
		if (a < 1) {
			return "PLAYER";
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		bVar2 = Wardraft_Combat_PlayerNames.IsLocal(a,method_00);
		if (bVar2) {
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
			if (pSVar4 != null) {
				pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				pSVar4 = Wardraft_Combat_PlayerNames.get_LocalSaved(pWVar3);
				return pSVar4;
			}
		}
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Combat_PlayerNames.cacheVersion;
		if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
		pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		if (iVar1 != pWVar6._Version_k__BackingField) {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_PlayerNames_TypeInfo.static_fields;
			}
			if (pWVar6.cache == null) goto LAB_02c1b568;
			System_Collections_Generic_Dictionary<int,_object>.Clear(pWVar6.cache,  Method_System_Collections_Generic_Dictionary<int,_string>_Clear__);
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
			Wardraft_Combat_PlayerNames.cacheVersion = Wardraft_Combat_PlayerNames._Version_k__BackingField;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Combat_PlayerNames_TypeInfo;
		}
		pSVar5 = pWVar3.static_fields.cache;
		if (pSVar5 != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,a,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
			if (bVar2) {
				return apSStack_38[0];
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Combat_PlayerNames.Custom;
			if (pSVar7 == null) {
				pSVar4 = 0x0;
			}
			else {
				pSVar4 =  (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,iStack_24,pSVar7.method);
			}
			apSStack_38[0] = Wardraft_Player_NameRules.Display(pSVar4);
			if (apSStack_38[0] == null) {
				if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  Wardraft_Combat_PlayerNames.departed;
				if (pSVar5 == null) goto LAB_02c1b568;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)&pSStack_40,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
				if (bVar2) {
					apSStack_38[0] = Wardraft_Player_NameRules.Display(pSStack_40);
				}
				if (apSStack_38[0] == null) {
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
					if (pSVar5 == null) goto LAB_02c1b568;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar5,iStack_24,(Il2CppObject **)apSStack_38,  Method_System_Collections_Generic_Dictionary<int,_string>_TryGetValue__);
					if (!bVar2) {
						pSVar4 = System_Int32.ToString((int)&iStack_24);
						apSStack_38[0] = System_String.Concat("PLAYER ",pSVar4);
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_PlayerNames_TypeInfo);
						}
						pSVar5 =  Wardraft_Combat_PlayerNames.fallback;
						if (pSVar5 == null) goto LAB_02c1b568;
						System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
					}
				}
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Combat_PlayerNames.cache;
			if (pSVar5 != null) {
				System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar5,iStack_24,apSStack_38[0],  Method_System_Collections_Generic_Dictionary<int,_string>_set_Item__);
				return apSStack_38[0];
			}
		}
		LAB_02c1b568:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private struct CombatSelfTest.<>c__DisplayClass39_1 // TypeDefIndex: 848
{
	// Fields
	public GameObject root; // 0x0
	public CombatSelfTest.TestTarget target; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class CombatSelfTest.<PartA>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 849
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatSelfTest <>4__this; // 0x20
	private GunData <glock>5__2; // 0x28
	private GunData <tec>5__3; // 0x30
	private CombatSelfTest.CWorld <A>5__4; // 0x38
	private CombatSelfTest.CWorld <B>5__5; // 0x40
	private CombatSelfTest.CWorld <C>5__6; // 0x48
	private int <hitsBefore>5__7; // 0x50
	private CombatSelfTest.CWorld <D>5__8; // 0x58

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
		bool ok;
		float fVar2;
		float fVar3;
		float fVar4;
		int iVar5;
		uint uVar6;
		uint uVar7;
		Wardraft_Dev_FakeCombatServer_o *__this_00;
		long *plVar8;
		long lVar9;
		Wardraft_Combat_PlayerCombatState_o *pWVar10;
		System_Object_array *pSVar11;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *pSVar12;
		Il2CppObject *pIVar13;
		System_Collections_IEnumerator_o *pSVar14;
		Il2CppObject *arg2;
		UnityEngine_Transform_o *pUVar15;
		System_Int32_array *pSVar16;
		Il2CppObject *pIVar17;
		System_String_o *pSVar18;
		UnityEngine_Component_o *pUVar19;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_String_o *str1;
		undefined8 uVar20;
		MethodInfo *in_x3;
		MethodInfo *pMVar21;
		Wardraft_Dev_CombatSelfTest_o *method_00;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		byte bVar22;
		char cVar23;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar24;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar25;
		ulong uVar26;
		Wardraft_Combat_CombatNetwork_o *pWVar27;
		System_Collections_Generic_List_CombatSelfTest_CWorld__o *pSVar28;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar29;
		Wardraft_Dev_CombatSelfTest_o *__this_02;
		Wardraft_Dev_CombatSelfTest_CWorld_o **ppWVar30;
		Wardraft_Dev_CombatSelfTest_CWorld_o **ppWVar31;
		UnityEngine_Object_o *pUVar32;
		GorillaLocomotion_Player_o *x;
		Wardraft_Weapons_GunData_o *x_00;
		System_Text_StringBuilder_o *__this_03;
		Wardraft_Dev_CombatSelfTest_CWorld_o *pWVar33;
		ulong uVar34;
		Il2CppClass *pIVar35;
		Wardraft_Dev_CombatSelfTest_CWorld_o **ppWVar36;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o UVar38;
		undefined1 auStack_f8 [8];
		float fStack_f0;
		int iStack_ec;
		UnityEngine_Object_o *pUStack_e8;
		float fStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d0;
		float fStack_cc;
		float fStack_c8;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_90;

		SStack_90._list = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._current = 0x0;
		SStack_b0._dictionary = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._currentValue = 0x0;
		if (0xd < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			this._glock_5__2 = 0x0;
			func_0x026009b8(&this._glock_5__2,0);
			this._tec_5__3 = 0x0;
			func_0x026009b8(&this._tec_5__3,0);
			if ((__this_02 != null) && (__this_02.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_02.report,"A. Combat (3 simulated players, 40 ms each way)");
				__this_00 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
				Wardraft_Dev_FakeCombatServer.ctor(__this_00);
				__this_02.cserver = __this_00;
				func_0x026009b8(&__this_02.cserver,__this_00);
				pSVar16 = func_0x02600adc(int___TypeInfo,3);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar16, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
				UVar38.z = 4000.0;
				UVar38.x = 4000.0;
				UVar38.y = 300.0;
				pWVar33 = Wardraft_Dev_CombatSelfTest.MakeCWorld(__this_02,"A",1,UVar38,pSVar16,in_x4);
				ppWVar36 = &this._A_5__4;
				*ppWVar36 = pWVar33;
				func_0x026009b8(ppWVar36,pWVar33);
				origin.z = 4000.0;
				origin.x = 4100.0;
				origin.y = 300.0;
				pWVar33 = Wardraft_Dev_CombatSelfTest.MakeCWorld(__this_02,"B",2,origin,pSVar16,in_x4);
				ppWVar31 = &this._B_5__5;
				*ppWVar31 = pWVar33;
				func_0x026009b8(ppWVar31);
				origin_00.z = 4000.0;
				origin_00.x = 4200.0;
				origin_00.y = 300.0;
				pWVar33 = Wardraft_Dev_CombatSelfTest.MakeCWorld(__this_02,"C",3,origin_00,pSVar16,in_x4);
				ppWVar30 = &this._C_5__6;
				*ppWVar30 = pWVar33;
				func_0x026009b8(ppWVar30,pWVar33);
				if ((*ppWVar36 != null) && (((*ppWVar31 != 0x0 && (*ppWVar30 != null)) && (pWVar25 = (*ppWVar30).client, pWVar25 != null)))) {
					pWVar29 = (*ppWVar31).client;
					pWVar24 = (*ppWVar36).client;
					pWVar25.Connected = true;
					if ((pWVar29 != null) && (pWVar29.Connected = true, pWVar24 != null)) {
						pWVar24.Connected = true;
						pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar13,0.3);
						this.__2__current = pIVar13;
						func_0x026009b8(&this.__2__current,pIVar13);
						this.__1__state = 1;
						return true;
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			fVar2 = (float)Wardraft_Combat_WeaponDamage.Compute(this._glock_5__2,0,1,2.5);
			fVar3 = (float)Wardraft_Combat_WeaponDamage.Compute(this._glock_5__2,1,0,2.5);
			fVar4 = (float)Wardraft_Combat_WeaponDamage.Compute(this._tec_5__3,0,3,2.5);
			auStack_f8._0_4_ = fVar2;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
			fStack_c0 = fVar3;
			pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_c0);
			fStack_d0 = fVar4;
			arg2 = func_0x02600b74(int_TypeInfo,&fStack_d0);
			pSVar18 = System_String.Format("Siege damage at 2.5 m: Pistol body {0} / head {1}, TEC-9 forearm {2} (75% of 32)",pIVar13,pIVar17,arg2);
			if (__this_02 != null) {
				Wardraft_Dev_CombatSelfTest.Check(__this_02,(fVar2 == 7.00649e-44 && 99 < (int)fVar3) && fVar4 == 3.36312e-44,pSVar18,arg2);
				if (((this._A_5__4 != null) && (pSVar12 = this._A_5__4.models, pSVar12 != null)) && ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 != 0x0 && (pIVar13[2].monitor != (void *)0x0)))) {
					if (*(char *)((long)pIVar13[2].monitor + 0x89) == '\0') {
						if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12, 2, Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[2].monitor == (void *)0x0)))) break;
						bVar1 = *(char *)((long)pIVar13[2].monitor + 0x89) != '\0';
					}
					else {
						bVar1 = false;
					}
					Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"own model's hitboxes are off, other players' are on",arg2);
					if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar5 = Wardraft_Combat_Hitbox.get_Layer();
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					bVar1 = UnityEngine_Physics.GetIgnoreLayerCollision(iVar5,0);
					ok = false;
					if (bVar1) {
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar5 = Wardraft_Combat_Hitbox.get_Layer();
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Physics_TypeInfo);
						}
						bVar1 = UnityEngine_Physics.GetIgnoreLayerCollision(iVar5,6);
						if (bVar1) {
							if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar5 = Wardraft_Combat_Hitbox.get_Layer();
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Physics_TypeInfo);
							}
							bVar1 = UnityEngine_Physics.GetIgnoreLayerCollision(iVar5,8);
							if (bVar1) {
								if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar5 = Wardraft_Combat_Hitbox.get_Layer();
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Physics_TypeInfo);
								}
								ok = UnityEngine_Physics.GetIgnoreLayerCollision(iVar5,9);
							}
							else {
								ok = false;
							}
						}
						else {
							ok = false;
						}
						if (__this_02 == null) break;
					}
					method_00 = __this_02;
					Wardraft_Dev_CombatSelfTest.Check(__this_02,ok,"Hitbox layer collides with nothing (world, hands, body, grabbables)",__this_02);
					x = GorillaLocomotion_Player._instance;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (bVar1) {
						bVar1 = true;
					}
					else {
						if (x == null) break;
						uVar6 = UnityEngine_LayerMask.get_value(&x.locomotionEnabledLayers);
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo);
						}
						uVar7 = Wardraft_Combat_Hitbox.get_Layer();
						bVar1 = (uVar6 >> (ulong)(uVar7 & 0x1f) & 1) == 0;
					}
					Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"locomotion never touches hitboxes",method_00);
					x_00 = this._glock_5__2;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar1) {
						if (this._glock_5__2 == null) break;
						uVar6 = UnityEngine_LayerMask.get_value(&this._glock_5__2.bulletHitMask);
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo);
						}
						uVar7 = Wardraft_Combat_Hitbox.get_Layer();
						bVar1 = (bool)((byte)(uVar6 >> (ulong)(uVar7 & 0x1f)) & 1);
					}
					else {
						bVar1 = false;
					}
					Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"bullets can hit the Hitbox layer",method_00);
					if ((this._A_5__4 != null) && (pSVar12 = this._A_5__4.models, pSVar12 != null)) {
						__this_03 = __this_02.report;
						pUVar19 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
						if ((pUVar19 != null) && (pUVar15 = UnityEngine_Component.get_transform(pUVar19), pUVar15 != null)) {
							UVar37 = UnityEngine_Transform.get_position(pUVar15);
							fStack_f0 = UVar37.z;
							auStack_f8._4_4_ = UVar37.y;
							auStack_f8._0_4_ = UVar37.x;
							pIVar13 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_f8);
							if ((this._A_5__4 != null) && (pSVar12 = this._A_5__4.models, pSVar12 != null)) {
								pMVar21 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
								pWVar10 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2, Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
								if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo);
								}
								UVar37 = Wardraft_Dev_CombatSelfTest.HitboxCenter(pWVar10,1,pMVar21);
								fStack_b8 = UVar37.z;
								fStack_bc = UVar37.y;
								fStack_c0 = UVar37.x;
								pIVar17 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_c0);
								pSVar18 = System_String.Format("  (A's B model at {0}, torso hitbox {1}; ",pIVar13,pIVar17);
								if ((((this._C_5__6 != null) && (pSVar12 = this._C_5__6.models, pSVar12 != null)) && (pUVar19 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pUVar19 != null)) && (pUVar15 = UnityEngine_Component.get_transform(pUVar19), pUVar15 != null)) {
									UVar37 = UnityEngine_Transform.get_position(pUVar15);
									fStack_c8 = UVar37.z;
									fStack_cc = UVar37.y;
									fStack_d0 = UVar37.x;
									pIVar13 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_d0);
									if ((this._C_5__6 != null) && (pSVar12 = this._C_5__6.models, pSVar12 != null)) {
										pMVar21 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
										pWVar10 =  System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
										UVar37 = Wardraft_Dev_CombatSelfTest.HitboxCenter(pWVar10,1,pMVar21);
										fStack_d8 = UVar37.z;
										fStack_dc = UVar37.y;
										fStack_e0 = UVar37.x;
										pIVar17 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_e0);
										str1 = System_String.Format("C's B model at {0}, torso {1})",pIVar13,pIVar17);
										pSVar18 = System_String.Concat(pSVar18,str1);
										if (__this_03 != null) {
											System_Text_StringBuilder.AppendLine(__this_03,pSVar18);
											pSVar14 = Wardraft_Dev_CombatSelfTest.Shoot(__this_02,this._A_5__4,2,1,this._glock_5__2,in_x5);
											this.__2__current = pSVar14;
											func_0x026009b8(&this.__2__current,pSVar14);
											this.__1__state = 2;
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
		case 2:
			this.__1__state = -1;
			if ((this._B_5__5 == null) || (pWVar27 = this._B_5__5.core, pWVar27 == null)) break;
			fVar2 = (float)pWVar27._LocalHealth_k__BackingField;
			auStack_f8._0_4_ = fVar2;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
			pSVar18 = System_String.Format("Pistol body shot: B has {0} HP (100 - 50)",pIVar13);
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,fVar2 == 7.00649e-44,pSVar18,in_x3);
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
			if (*(int *)&pIVar13[5].monitor == 0x32) {
				if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
				bVar1 = *(int *)&pIVar13[5].monitor == 0x32;
			}
			else {
				bVar1 = false;
			}
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
			auStack_f8._0_4_ = *(undefined4 *)&pIVar13[5].monitor;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
			if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.models, pSVar12 == null)) || (pIVar17 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar17 == null)) break;
			fStack_c0 = *(float *)&pIVar17[5].monitor;
			pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_c0);
			pMVar21 = 0x0;
			pSVar18 = System_String.Format("everyone sees B at 50 (A {0}, C {1})",pIVar13,pIVar17);
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,pSVar18,pMVar21);
			pWVar33 = this._A_5__4;
			if (pWVar33 == null) break;
			auStack_f8._0_4_ = pWVar33.hits;
			if ((float)auStack_f8._0_4_ == 1.4013e-45) {
				bVar1 = pWVar33.headHits == 0;
			}
			else {
				bVar1 = false;
			}
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
			if (this._A_5__4 == null) break;
			fStack_c0 = (float)this._A_5__4.headHits;
			pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_c0);
			pMVar21 = 0x0;
			pSVar18 = System_String.Format("shooter got a body hitmarker (hits {0}, head {1})",pIVar13,pIVar17);
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,pSVar18,pMVar21);
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[3].klass == null)))) break;
			if (*(int *)((long)&((pIVar13[3].klass)._1).interfaceOffsets + 4) == 1) {
				if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[3].klass == null)))) break;
				if (*(int *)((long)&((pIVar13[3].klass)._1).interfaceOffsets + 4) == 1) {
					if ((((this._B_5__5 == null) || (pSVar12 = this._B_5__5.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) || (pIVar13[3].klass == null)) break;
					bVar1 = *(int *)((long)&((pIVar13[3].klass)._1).interfaceOffsets + 4) == 1;
					goto code_r0x02909474;
				}
			}
			bVar1 = false;
		code_r0x02909474:
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"wound mark visible on B for everybody (A, B, C)",pMVar21);
			pSVar14 = Wardraft_Dev_CombatSelfTest.Shoot(__this_02,this._A_5__4,2,3,this._tec_5__3,in_x5);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			this.__1__state = 3;
			return true;
		case 3:
			this.__1__state = -1;
			if ((this._B_5__5 == null) || (pWVar27 = this._B_5__5.core, pWVar27 == null)) break;
			fVar2 = (float)pWVar27._LocalHealth_k__BackingField;
			auStack_f8._0_4_ = fVar2;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
			pSVar18 = System_String.Format("TEC-9 forearm shot = limb (75%): B has {0} (50 - 24)",pIVar13);
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,fVar2 == 3.64338e-44,pSVar18,in_x3);
			pSVar14 = Wardraft_Dev_CombatSelfTest.Shoot(__this_02,this._C_5__6,2,0,this._glock_5__2,in_x5);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar5 = 4;
			goto code_r0x02909aa8;
		case 4:
			pWVar33 = this._B_5__5;
			this.__1__state = -1;
			if ((pWVar33 == null) || (pWVar27 = pWVar33.core, pWVar27 == null)) break;
			if ((pWVar27._LocalDead_k__BackingField == false) || (pWVar27._LocalHealth_k__BackingField != 0)) {
				bVar1 = false;
			}
			else if (pWVar27._LocalKilledBy_k__BackingField == 3) {
				bVar1 = pWVar33.died == 1;
			}
			else {
				bVar1 = false;
			}
			pSVar11 = func_0x02600adc(object___TypeInfo,4);
			if ((this._B_5__5 == null) || (pWVar27 = this._B_5__5.core, pWVar27 == null)) break;
			auStack_f8._0_4_ = pWVar27._LocalHealth_k__BackingField;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
			if (pSVar11 == null) break;
			if ((pIVar13 != null) && (lVar9 = func_0x02600b70(pIVar13,(((pSVar11.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x02909f48;
			if ((int)pSVar11.Length == 0) goto code_r0x02909f40;
			pSVar11[0] = pIVar13;
			func_0x026009b8(pSVar11.m_Items,pIVar13);
			if ((this._B_5__5 == null) || (pWVar27 = this._B_5__5.core, pWVar27 == null)) break;
			fStack_c0 = (float)pWVar27._LocalKilledBy_k__BackingField;
			pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_c0);
			if ((pIVar13 != null) && (lVar9 = func_0x02600b70(pIVar13,(((pSVar11.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x02909f48;
			if ((uint)pSVar11.Length < 2) goto code_r0x02909f40;
			pSVar11[1] = pIVar13;
			func_0x026009b8(pSVar11.m_Items + 1,pIVar13);
			if (this._C_5__6 == null) break;
			fStack_d0 = (float)this._C_5__6.hits;
			pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_d0);
			if ((pIVar13 != null) && (lVar9 = func_0x02600b70(pIVar13,(((pSVar11.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x02909f48;
			if ((uint)pSVar11.Length < 3) goto code_r0x02909f40;
			pSVar11[2] = pIVar13;
			func_0x026009b8(pSVar11.m_Items + 2,pIVar13);
			if (this._C_5__6 == null) break;
			fStack_e0 = (float)this._C_5__6.headHits;
			pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_e0);
			if ((pIVar13 != null) && (lVar9 = func_0x02600b70(pIVar13,(((pSVar11.obj).klass)._1).element_class), lVar9 == 0)) goto code_r0x02909f48;
			if ((uint)pSVar11.Length < 4) goto code_r0x02909f40;
			pSVar11[3] = pIVar13;
			func_0x026009b8(pSVar11.m_Items + 3,pIVar13);
			pSVar18 = System_String.Format("headshot = instant kill (B HP {0}, killed by {1}, C hits {2}/head {3})",pSVar11);
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,pSVar18,in_x3);
			pWVar33 = this._C_5__6;
			if (pWVar33 == null) break;
			if ((pWVar33.headHits == 1) && (pWVar33.kills == 1)) {
				bVar1 = pWVar33.killHead == 1;
			}
			else {
				bVar1 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"killer: head hit event + kill confirm",in_x3);
			if (this._A_5__4 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,this._A_5__4.kills == 0,"no kill confirm for a player who didn't kill",in_x3);
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
			if (*(char *)((long)&pIVar13[5].monitor + 4) == '\0') {
				bVar22 = 0;
			}
			else {
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
				pIVar35 = pIVar13[0xb].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pIVar35,null);
				if (bVar1) {
					if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[0xb].klass == null)))) break;
					bVar22 = 0;
					if (*(char *)((long)&((pIVar13[0xb].klass)._1).klass + 4) != '\0') {
						if ((((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item( pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) || (pIVar13[2].monitor == (void *)0x0)) break;
						bVar22 = *(byte *)((long)pIVar13[2].monitor + 0x89) ^ 1;
					}
				}
				else {
					bVar22 = 0;
				}
				if (__this_02 == null) break;
			}
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar22 != 0,"A sees B's body fall (corpse showing, hitboxes off)",in_x3);
			if (((this._B_5__5 == null) || (pSVar12 = this._B_5__5.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
			pIVar35 = pIVar13[0xb].klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar35,null);
			if (bVar1) {
				if (((this._B_5__5 == null) || (pSVar12 = this._B_5__5.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[0xb].klass == null)))) break;
				cVar23 = *(char *)((long)&((pIVar13[0xb].klass)._1).klass + 4);
			}
			else {
				cVar23 = '\0';
			}
			Wardraft_Dev_CombatSelfTest.Check(__this_02,cVar23 != '\0',"B sees their own body too",in_x3);
			if ((((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pUVar19 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pUVar19 == null)) || (pSVar11 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar19,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar11 == null)) break;
			if (pSVar11.Length == 0) {
				bVar1 = false;
			}
			else {
				if ((int)pSVar11.Length == 0) goto code_r0x02909f40;
				if (pSVar11[0] == null) break;
				bVar1 = UnityEngine_Renderer.get_forceRenderingOff(pSVar11[0]);
			}
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"B's live model is hidden while dead",in_x3);
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
			pIVar35 = pIVar13[0xb].klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pIVar35,null);
			if (!bVar1) {
				pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar13,1.2);
				this.__2__current = pIVar13;
				func_0x026009b8(&this.__2__current,pIVar13);
				iVar5 = 5;
				goto code_r0x02909aa8;
			}
			if (__this_02.report == null) break;
			System_Text_StringBuilder.AppendLine(__this_02.report,"  (no corpse: skipping the rest of part A)");
			goto code_r0x029097e4;
		case 5:
			this.__1__state = -1;
			if ((((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) || (pIVar13[0xb].klass == null)) break;
			pUVar32 =  Wardraft_Combat_CorpseView.get_TorsoBody(pIVar13[0xb].klass);
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[0xb].klass == null)))) break;
			iVar5 = Wardraft_Combat_CorpseView.get_BodyCount(pIVar13[0xb].klass);
			if (iVar5 == 8) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar32,null);
				if (!bVar1) goto code_r0x02908f50;
				if (pUVar32 == null) break;
				UVar37 = UnityEngine_Rigidbody.get_position(pUVar32);
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || ((pIVar13[2].monitor == 0x0 || (pUVar15 = Wardraft_Combat_PlayerHitboxes.Bone(pIVar13[2].monitor,1), pUVar15 == null)))))) break;
				UVar38 = UnityEngine_Transform.get_position(pUVar15);
				bVar1 = UVar37.y < UVar38.y + -0.3;
			}
			else {
		code_r0x02908f50:
				bVar1 = false;
			}
			if ((((this._A_5__4 != null) && (pSVar12 = this._A_5__4.models, pSVar12 != null)) && (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 != null)) && (pIVar13[0xb].klass != null)) {
				auStack_f8._0_4_ = Wardraft_Combat_CorpseView.get_BodyCount(pIVar13[0xb].klass);
				pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
				pSVar18 = System_String.Format("ragdoll body collapsed ({0} bodies)",pIVar13);
				if (__this_02 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,pSVar18,in_x3);
					if (((this._A_5__4 != null) && (pSVar12 = this._A_5__4.models, pSVar12 != null)) && ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 != 0x0 && (pIVar13[0xb].klass != null)))) {
						Wardraft_Dev_CombatSelfTest.Check(__this_02,*(bool *)((long)&((pIVar13[0xb].klass)._1).klass + 4), "body still lying there after 1.2 s",in_x3);
						pWVar33 = this._A_5__4;
						if (pWVar33 != null) {
							this._hitsBefore_5__7 = pWVar33.hits;
							pSVar14 = Wardraft_Dev_CombatSelfTest.Shoot(__this_02,pWVar33,2,1,this._glock_5__2,in_x5);
							this.__2__current = pSVar14;
							func_0x026009b8(&this.__2__current,pSVar14);
							iVar5 = 6;
		code_r0x0290904c:
							this.__1__state = iVar5;
							return true;
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if (this._A_5__4 == null) break;
			if (this._A_5__4.hits == this._hitsBefore_5__7) {
				pWVar33 = this._B_5__5;
				if ((pWVar33 == null) || (pWVar33.core == null)) break;
				if (pWVar33.core._LocalHealth_k__BackingField != 0) goto code_r0x02908d98;
				bVar1 = pWVar33.died == 1;
			}
			else {
		code_r0x02908d98:
				bVar1 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"shooting a dead player does nothing",in_x3);
			if ((this._B_5__5 == null) || (pWVar27 = this._B_5__5.core, pWVar27 == null)) break;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar27,2.0,(UnityEngine_Vector3_o)ZEXT412(0));
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.2);
			this.__2__current = pIVar13;
			func_0x026009b8(&this.__2__current,pIVar13);
			iVar5 = 7;
			goto code_r0x02909aa8;
		case 7:
			this.__1__state = -1;
			if ((this._B_5__5 == null) || (pWVar27 = this._B_5__5.core, pWVar27 == null)) break;
			if (pWVar27._LocalHealth_k__BackingField == 100) {
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
				if (*(char *)((long)&pIVar13[5].monitor + 4) != '\0') goto code_r0x029089e0;
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
				if (*(int *)&pIVar13[5].monitor == 100) {
					if (((this._C_5__6 == null) || (pSVar12 = this._C_5__6.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
					bVar1 = *(int *)&pIVar13[5].monitor == 100;
				}
				else {
					bVar1 = false;
				}
			}
			else {
		code_r0x029089e0:
				bVar1 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"respawn: full HP everywhere",in_x3);
			if ((((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) || (pIVar13[3].klass == null)) break;
			if (*(int *)((long)&((pIVar13[3].klass)._1).interfaceOffsets + 4) == 0) {
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[0xb].klass == null)))) break;
				if (*(char *)((long)&((pIVar13[0xb].klass)._1).klass + 4) != '\0') goto code_r0x02908a68;
				if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || ((pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == 0x0 || (pIVar13[2].monitor == (void *)0x0)))) break;
				bVar1 = *(char *)((long)pIVar13[2].monitor + 0x89) != '\0';
			}
			else {
		code_r0x02908a68:
				bVar1 = false;
			}
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"respawn: wounds cleared, body gone, hitboxes on",in_x3);
			if (((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pWVar10 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pWVar10 == null)) break;
			bVar1 = Wardraft_Combat_PlayerCombatState.get_IsProtected(pWVar10);
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"spawn protection known to the shooter",in_x3);
			pWVar33 = this._A_5__4;
			if (pWVar33 == null) break;
			this._hitsBefore_5__7 = pWVar33.hits;
			pSVar14 = Wardraft_Dev_CombatSelfTest.Shoot(__this_02,pWVar33,2,1,this._glock_5__2,in_x5);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar5 = 8;
			goto code_r0x0290904c;
		case 8:
			this.__1__state = -1;
			if ((this._B_5__5 != null) && (pWVar27 = this._B_5__5.core, pWVar27 != null)) {
				if (pWVar27._LocalHealth_k__BackingField == 100) {
					if (this._A_5__4 == null) break;
					bVar1 = this._A_5__4.hits == this._hitsBefore_5__7;
				}
				else {
					bVar1 = false;
				}
				if (__this_02 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,"spawn protected: no damage, no hitmarker",in_x3);
					if ((this._B_5__5 != null) && (pWVar27 = this._B_5__5.core, pWVar27 != null)) {
						Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar27);
						pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar13,0.15);
						this.__2__current = pIVar13;
						func_0x026009b8(&this.__2__current,pIVar13);
						iVar5 = 9;
						goto code_r0x02909aa8;
					}
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			if ((((this._A_5__4 == null) || (pSVar12 = this._A_5__4.models, pSVar12 == null)) || (pWVar10 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pWVar10 == null)) || (bVar1 = Wardraft_Combat_PlayerCombatState.get_IsProtected(pWVar10), __this_02 == null)) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,(bool)(~bVar1 & 1),"protection ended early (B fired) for everybody",in_x3);
			pSVar14 = Wardraft_Dev_CombatSelfTest.Shoot(__this_02,this._A_5__4,2,1,this._glock_5__2,in_x5);
			this.__2__current = pSVar14;
			func_0x026009b8(&this.__2__current,pSVar14);
			iVar5 = 10;
			goto code_r0x0290904c;
		case 10:
			this.__1__state = -1;
			if ((this._B_5__5 != null) && (pWVar27 = this._B_5__5.core, pWVar27 != null)) {
				fVar2 = (float)pWVar27._LocalHealth_k__BackingField;
				auStack_f8._0_4_ = fVar2;
				pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
				pSVar18 = System_String.Format("after protection: hit counts ({0})",pIVar13);
				if (__this_02 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_02,fVar2 == 7.00649e-44,pSVar18,in_x3);
					pSVar16 = func_0x02600adc(int___TypeInfo,4);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar16, _Field_<PrivateImplementationDetails>_CF97ADEEDB59E05BFD73A2B4C2A8885708C4F4F70C84C64B27120E72AB733B72);
					UVar37.z = 4000.0;
					UVar37.x = 4300.0;
					UVar37.y = 300.0;
					pWVar33 = Wardraft_Dev_CombatSelfTest.MakeCWorld(__this_02,"D",4,UVar37,pSVar16,in_x4);
					this._D_5__8 = pWVar33;
					func_0x026009b8();
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar5 = 0xb;
					goto code_r0x02909aa8;
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if ((this._D_5__8 != null) && (pWVar25 = this._D_5__8.client, pWVar25 != null)) {
				pWVar25.Connected = true;
				plVar8 = (long *)func_0x02600adc(Wardraft_Dev_CombatSelfTest_CWorld___TypeInfo,3);
				if (plVar8 != (long *)0x0) {
					pWVar33 = this._A_5__4;
					if ((pWVar33 != null) && (lVar9 = func_0x02600b70(pWVar33,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) {
		code_r0x02909f48:
						uVar20 = func_0x02600cac();
						FUN_02600b5c(uVar20,0);
					}
					if ((int)plVar8[3] != 0) {
						plVar8[4] = (long)pWVar33;
						func_0x026009b8(plVar8 + 4,pWVar33);
						pWVar33 = this._B_5__5;
						if ((pWVar33 != null) && (lVar9 = func_0x02600b70(pWVar33,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) goto code_r0x02909f48;
						if (1 < *(uint *)(plVar8 + 3)) {
							plVar8[5] = (long)pWVar33;
							func_0x026009b8(plVar8 + 5,pWVar33);
							pWVar33 = this._C_5__6;
							if ((pWVar33 != null) && (lVar9 = func_0x02600b70(pWVar33,*(undefined8 *)(*plVar8 + 0x40)), lVar9 == 0)) goto code_r0x02909f48;
							if (2 < *(uint *)(plVar8 + 3)) {
								plVar8[6] = (long)pWVar33;
								pWVar10 = func_0x026009b8(plVar8 + 6,pWVar33);
								if (0 < (int)plVar8[3]) {
									uVar34 = 0;
									uVar26 = plVar8[3] & 0xffffffff;
									do {
										if (uVar26 <= uVar34) goto code_r0x02909f40;
										if (__this_02 == null) goto code_r0x02909f08;
										pWVar10 = Wardraft_Dev_CombatSelfTest.MakeModel(pWVar10, plVar8[uVar34 + 4],4, false,in_x4);
										uVar26 = (ulong)*(uint *)(plVar8 + 3);
										uVar34 = uVar34 + 1;
									} while ((long)uVar34 < (long)(int)*(uint *)(plVar8 + 3));
								}
								pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar13,0.3);
								this.__2__current = pIVar13;
								func_0x026009b8(&this.__2__current,pIVar13);
								iVar5 = 0xc;
								goto code_r0x02909aa8;
							}
						}
					}
		code_r0x02909f40:
					ThrowIndexOutOfRangeException();
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if (((this._D_5__8 == null) || (pSVar12 = this._D_5__8.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
			if (*(int *)&pIVar13[5].monitor == 0x32) {
				if (((this._D_5__8 == null) || (pSVar12 = this._D_5__8.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
				bVar1 = *(int *)&pIVar13[5].monitor == 100;
			}
			else {
				bVar1 = false;
			}
			if (((this._D_5__8 == null) || (pSVar12 = this._D_5__8.models, pSVar12 == null)) || (pIVar13 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar13 == null)) break;
			auStack_f8._0_4_ = *(undefined4 *)&pIVar13[5].monitor;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_f8);
			if (((this._D_5__8 == null) || (pSVar12 = this._D_5__8.models, pSVar12 == null)) || (pIVar17 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar12,1,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), pIVar17 == null)) break;
			fStack_c0 = *(float *)&pIVar17[5].monitor;
			pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_c0);
			pMVar21 = 0x0;
			pSVar18 = System_String.Format("late joiner sees B at {0}, A at {1}",pIVar13,pIVar17);
			if (__this_02 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_02,bVar1,pSVar18,pMVar21);
		code_r0x029097e4:
			if (__this_02.cworlds != null) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_f8, __this_02.cworlds,  Method_System_Collections_Generic_List<CombatSelfTest_CWorld>_GetEnumerator__);
				SStack_90._version = iStack_ec;
				SStack_90._index = (int)fStack_f0;
				SStack_90._list = CONCAT44(auStack_f8._4_4_,auStack_f8._0_4_);
				SStack_90._current = pUStack_e8;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_CWorld>_MoveNext__), pIVar13 = SStack_90._current, bVar1) {
					pUVar32 = (((long)SStack_90._current + 0x30)).monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar32,null);
					if (bVar1) {
						pUVar32 =  UnityEngine_Component.get_gameObject((((long)pIVar13 + 0x30)).monitor);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar32);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_CWorld>_Dispose__);
				if (__this_02.cworlds != null) {
					System_Collections_Generic_List<object>.GetEnumerator(auStack_f8, __this_02.cworlds,  Method_System_Collections_Generic_List<CombatSelfTest_CWorld>_GetEnumerator__);
					SStack_90._version = iStack_ec;
					SStack_90._index = (int)fStack_f0;
					SStack_90._list = CONCAT44(auStack_f8._4_4_,auStack_f8._0_4_);
					SStack_90._current = pUStack_e8;
					while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_CWorld>_MoveNext__), bVar1) {
						__this_01 = System_Collections_Generic_Dictionary<int,_object>.get_Values( (((long)SStack_90._current + 0x30)). m_CachedPtr,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Values__);
						System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(auStack_f8,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
						SStack_b0._version = iStack_ec;
						SStack_b0._index = (int)fStack_f0;
						SStack_b0._dictionary =  CONCAT44(auStack_f8._4_4_,auStack_f8._0_4_);
						SStack_b0._currentValue = pUStack_e8;
						while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), pIVar13 = SStack_b0._currentValue, bVar1) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pIVar13,null);
							if (bVar1) {
								pUVar32 =  UnityEngine_Component.get_gameObject(pIVar13);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Object.Destroy(pUVar32);
							}
						}
						System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_90,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_CWorld>_Dispose__);
					pSVar28 = __this_02.cworlds;
					if (pSVar28 != null) {
						iVar5 = pSVar28._size;
						pSVar28._size = 0;
						pSVar28._version = pSVar28._version + 1;
						if (0 < iVar5) {
							System_Array.Clear(pSVar28._items,0,iVar5);
						}
						__this_02.cserver = 0x0;
						func_0x026009b8(&__this_02.cserver,0);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar5 = 0xd;
		code_r0x02909aa8:
						this.__1__state = iVar5;
						return true;
					}
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			return false;
		}
		code_r0x02909f08:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CombatSelfTest_<PartA>d__28_System_Collections_IEnumerator_Reset__);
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
private sealed class CombatSelfTest.<PartB>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 850
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatSelfTest <>4__this; // 0x20
	private CombatSelfTest.<>c__DisplayClass38_0 <>8__1; // 0x28
	private CombatSelfTest.IWorld <A>5__2; // 0x30
	private CombatSelfTest.IWorld <C>5__3; // 0x38
	private List<GameObject> <floors>5__4; // 0x40
	private NetworkedGrabbable <mag>5__5; // 0x48
	private NetworkedGrabbable <gun>5__6; // 0x50
	private NetworkedGrabbable <bGun>5__7; // 0x58
	private Vector3 <before>5__8; // 0x60
	private NetworkedGrabbable <cGun>5__9; // 0x70
	private NetworkedGrabbable <bSpawn>5__10; // 0x78
	private NetworkedGrabbable <m1>5__11; // 0x80
	private NetworkedGrabbable <m2>5__12; // 0x88
	private NetworkedGrabbable <cm2>5__13; // 0x90
	private int <id1>5__14; // 0x98
	private int <id2>5__15; // 0x9C
	private int <gid>5__16; // 0xA0
	private int <mid>5__17; // 0xA4
	private LootDirector <director>5__18; // 0xA8
	private int <spots>5__19; // 0xB0
	private int <beforeCount>5__20; // 0xB4
	private NetworkedGrabbable <loot>5__21; // 0xB8
	private int <afterTake>5__22; // 0xC0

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
		int iVar3;
		int iVar4;
		Wardraft_Dev_FakeItemServer_o *__this_00;
		System_Collections_Generic_List_GameObject__o *pSVar5;
		long *plVar6;
		long lVar7;
		UnityEngine_Renderer_o *__this_01;
		Wardraft_Network_Items_ItemNetwork_o *pWVar8;
		Il2CppObject *pIVar9;
		Wardraft_Weapons_Magazine_o *pWVar10;
		Wardraft_Weapons_Magazine_o *pWVar11;
		Il2CppObject *pIVar12;
		System_String_o *pSVar13;
		System_Collections_Generic_List_NetworkedGrabbable__o *result;
		System_Predicate_object__o *__this_02;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar14;
		UnityEngine_Transform_o *pUVar15;
		UnityEngine_GameObject_o *__this_03;
		Wardraft_Combat_LootDirector_o *pWVar16;
		undefined8 uVar17;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		UnityEngine_GameObject_array *pUVar19;
		Wardraft_Dev_CombatSelfTest_IWorld_o *pWVar20;
		Wardraft_Network_Items_NetworkedGun_o *pWVar21;
		Wardraft_Weapons_Gun_o *pWVar22;
		Wardraft_Weapons_MagazineWell_o *pWVar23;
		System_Collections_Generic_List_CombatSelfTest_IWorld__o *pSVar24;
		System_Collections_Generic_List_LootSpawnPoint__o *pSVar25;
		Wardraft_Dev_CombatSelfTest_o *__this_04;
		System_Collections_Generic_List_GameObject__o **ppSVar26;
		Wardraft_Combat_LootDirector_o **ppWVar27;
		Wardraft_Dev_CombatSelfTest___c__DisplayClass38_0_o **ppWVar28;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar29;
		UnityEngine_Object_o *pUVar30;
		Wardraft_Interaction_Grabbable_o *pWVar31;
		Wardraft_Dev_FakeItemServer_o **ppWVar32;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar33;
		UnityEngine_Transform_o *pUVar34;
		Wardraft_Interaction_HandGrabber_o *pWVar35;
		Wardraft_Dev_CombatSelfTest_IWorld_o **ppWVar36;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar37;
		Wardraft_Dev_CombatSelfTest___c__DisplayClass38_0_o *pWVar38;
		Wardraft_Dev_CombatSelfTest_IWorld_o **ppWVar39;
		long lVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		float fVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		float fVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		float fVar51;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o origin_01;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o position_00;
		UnityEngine_Vector3_o UVar52;
		UnityEngine_Vector3_o position_01;
		UnityEngine_Vector3_o UVar53;
		UnityEngine_Quaternion_o UVar54;
		UnityEngine_Quaternion_o UVar55;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_260;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_230;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_200;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1d0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1a0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_170;
		System_Collections_Generic_List_Enumerator_T__o SStack_140;
		undefined8 uStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_d0;

		SStack_f0._list = 0x0;
		SStack_f0._index = 0;
		SStack_f0._version = 0;
		SStack_f0._current = 0x0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		WStack_d0.exactPose = false;
		WStack_d0._25_7_ = 0;
		WStack_d0.chambered = false;
		WStack_d0._17_3_ = 0;
		WStack_d0.rounds = 0;
		WStack_d0.reserve = 0;
		WStack_d0._44_4_ = 0;
		WStack_d0.grabWith = 0x0;
		WStack_d0.insertMag = 0x0;
		WStack_d0.holdStill = false;
		WStack_d0._1_3_ = 0;
		WStack_d0.tag = 0;
		SStack_110._current = 0x0;
		if (0x12 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar38 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c__DisplayClass38_0_TypeInfo);
			System_Object.ctor(pWVar38);
			ppWVar28 = &this.__8__1;
			*ppWVar28 = pWVar38;
			func_0x026009b8(ppWVar28,pWVar38);
			if ((__this_04 != null) && (__this_04.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_04.report,"B. Runtime item spawning (3 simulated players)");
				__this_00 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
				Wardraft_Dev_FakeItemServer.ctor(__this_00);
				ppWVar32 = &__this_04.iserver;
				*ppWVar32 = __this_00;
				func_0x026009b8(ppWVar32,__this_00);
				origin.z = 5000.0;
				origin.x = 5000.0;
				origin.y = 300.0;
				pWVar20 = Wardraft_Dev_CombatSelfTest.MakeIWorld(__this_04,"A",1,origin,in_x3);
				ppWVar36 = &this._A_5__2;
				*ppWVar36 = pWVar20;
				func_0x026009b8(ppWVar36);
				pWVar38 = this.__8__1;
				origin_00.z = 5000.0;
				origin_00.x = 5100.0;
				origin_00.y = 300.0;
				pWVar20 = Wardraft_Dev_CombatSelfTest.MakeIWorld(__this_04,"B",2,origin_00,in_x3);
				if (pWVar38 != null) {
					ppWVar39 = &pWVar38.B;
					*ppWVar39 = pWVar20;
					func_0x026009b8(ppWVar39,pWVar20);
					origin_01.z = 5000.0;
					origin_01.x = 5200.0;
					origin_01.y = 300.0;
					pWVar20 = Wardraft_Dev_CombatSelfTest.MakeIWorld(__this_04,"C",3,origin_01,in_x3);
					ppWVar39 = &this._C_5__3;
					*ppWVar39 = pWVar20;
					func_0x026009b8(ppWVar39,pWVar20);
					pSVar5 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar5, Method_System_Collections_Generic_List<GameObject>__ctor__);
					ppSVar26 = &this._floors_5__4;
					*ppSVar26 = pSVar5;
					func_0x026009b8(ppSVar26,pSVar5);
					plVar6 = (long *)func_0x02600adc(Wardraft_Dev_CombatSelfTest_IWorld___TypeInfo,3);
					if (plVar6 != (long *)0x0) {
						pWVar20 = this._A_5__2;
						if ((pWVar20 != null) && (lVar7 = func_0x02600b70(pWVar20,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto code_r0x0290cb8c;
						if ((int)plVar6[3] == 0) goto code_r0x0290cb84;
						plVar6[4] = (long)pWVar20;
						func_0x026009b8(plVar6 + 4,pWVar20);
						if (*ppWVar28 == null) break;
						pWVar20 = (*ppWVar28).B;
						if ((pWVar20 != null) && (lVar7 = func_0x02600b70(pWVar20,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) {
		code_r0x0290cb8c:
							uVar17 = func_0x02600cac();
							FUN_02600b5c(uVar17,0);
						}
						if (1 < *(uint *)(plVar6 + 3)) {
							plVar6[5] = (long)pWVar20;
							func_0x026009b8(plVar6 + 5,pWVar20);
							pWVar20 = *ppWVar39;
							if ((pWVar20 != null) && (lVar7 = func_0x02600b70(pWVar20,*(undefined8 *)(*plVar6 + 0x40)), lVar7 == 0)) goto code_r0x0290cb8c;
							if (2 < *(uint *)(plVar6 + 3)) {
								plVar6[6] = (long)pWVar20;
								func_0x026009b8(plVar6 + 6,pWVar20);
								lVar7 = plVar6[3];
								if (0 < (int)lVar7) {
									lVar40 = 0;
									do {
										if ((uint)lVar7 <= (uint)lVar40) goto code_r0x0290cb84;
										lVar7 = plVar6[lVar40 + 4];
										pUVar30 =  UnityEngine_GameObject.CreatePrimitive(3);
										if (pUVar30 == null) goto code_r0x0290cb60;
										UnityEngine_Object.set_name(pUVar30,"[CombatTestFloor]");
										__this_01 =  UnityEngine_GameObject.GetComponent<object>(pUVar30,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
										if (__this_01 == null) goto code_r0x0290cb60;
										UnityEngine_Renderer.set_enabled(__this_01,false);
										pUVar15 = UnityEngine_GameObject.get_transform(pUVar30);
										if ((lVar7 == 0) || (pUVar15 == null)) goto code_r0x0290cb60;
										value.z = *(float *)(lVar7 + 0x20) + 1.0;
										value.y = *(float *)(lVar7 + 0x1c) + 0.4;
										value.x = *(float *)(lVar7 + 0x18) + 0.0;
										UnityEngine_Transform.set_position(pUVar15,value);
										pUVar15 = UnityEngine_GameObject.get_transform(pUVar30);
										if (pUVar15 == null) goto code_r0x0290cb60;
										value_00.z = 4.0;
										value_00.x = 4.0;
										value_00.y = 0.2;
										UnityEngine_Transform.set_localScale(pUVar15,value_00);
										pMVar18 = Method_System_Collections_Generic_List<GameObject>_Add__;
										pSVar5 = *ppSVar26;
										if (pSVar5 == null) goto code_r0x0290cb60;
										pUVar19 = pSVar5._items;
										pSVar5._version = pSVar5._version + 1;
										if (pUVar19 == null) goto code_r0x0290cb60;
										uVar1 = pSVar5._size;
										if (uVar1 < (uint)pUVar19.Length) {
											pSVar5._size = uVar1 + 1;
											pUVar19[(int)uVar1] = pUVar30;
											func_0x026009b8(pUVar19.m_Items + (int)uVar1,pUVar30);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar5, pUVar30, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar18 + 0x20) + 0xc0) + 0x70));
										}
										lVar7 = plVar6[3];
										lVar40 = lVar40 + 1;
									} while ((int)lVar40 < (int)lVar7);
								}
								if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Physics.SyncTransforms();
								if ((*ppWVar36 != null) && (*ppWVar32 != null)) {
									Wardraft_Dev_FakeItemServer.Join(*ppWVar32,(*ppWVar36).client);
									if ((*ppWVar28 != null) && ((pWVar20 = (*ppWVar28).B, pWVar20 != 0x0 && (*ppWVar32 != null)))) {
										Wardraft_Dev_FakeItemServer.Join(*ppWVar32,pWVar20.client);
										pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar9,0.3);
										this.__2__current = pIVar9;
										func_0x026009b8(&this.__2__current,pIVar9);
										this.__1__state = 1;
										return true;
									}
								}
								break;
							}
						}
		code_r0x0290cb84:
						ThrowIndexOutOfRangeException();
					}
				}
			}
			break;
		case 1:
			pWVar20 = this._A_5__2;
			this.__1__state = -1;
			if (pWVar20 == null) break;
			fVar45 = (pWVar20.origin).x;
			fVar48 = (pWVar20.origin).y;
			fVar51 = (pWVar20.origin).z;
			pWVar8 = pWVar20.core;
			WStack_d0.insertMag = 0x0;
			WStack_d0.exactPose = false;
			WStack_d0._25_7_ = 0;
			WStack_d0.holdStill = true;
			WStack_d0._1_3_ = 0;
			WStack_d0.tag = 0;
			WStack_d0.reserve = 0;
			WStack_d0._44_4_ = 0;
			WStack_d0.grabWith = 0x0;
			WStack_d0.chambered = false;
			WStack_d0._17_3_ = 0;
			WStack_d0.rounds = -1;
			SStack_140._index = 0;
			SStack_140._version = 0;
			SStack_140._list = 0x1;
			uStack_128 = 0;
			SStack_140._current = 0xffffffff00000000;
			uStack_118 = 0;
			uStack_120 = 0;
			if (pWVar8 == null) break;
			fVar45 = fVar45 + 0.0;
			fVar48 = fVar48 + 1.0;
			fVar51 = fVar51 + 1.0;
			WStack_170.insertMag = 0x0;
			WStack_170.holdStill = true;
			WStack_170._1_3_ = 0;
			WStack_170.tag = 0;
			WStack_170.exactPose = false;
			WStack_170._25_7_ = 0;
			WStack_170.chambered = false;
			WStack_170._17_3_ = 0;
			WStack_170.rounds = -1;
			WStack_170.reserve = 0;
			WStack_170._44_4_ = 0;
			WStack_170.grabWith = 0x0;
			position.y = fVar48;
			position.x = fVar45;
			position.z = fVar51;
			pWVar14 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar8,"GlockMag",position, UnityEngine_Quaternion.identityQuaternion, &WStack_170);
			ppWVar29 = &this._mag_5__5;
			*ppWVar29 = pWVar14;
			func_0x026009b8(ppWVar29,pWVar14);
			if (this._A_5__2 == null) break;
			pWVar8 = this._A_5__2.core;
			UVar54 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3f060a92) << 0x20));
			WStack_d0.exactPose = false;
			WStack_d0._25_7_ = 0;
			WStack_d0.chambered = false;
			WStack_d0._17_3_ = 0;
			WStack_d0.rounds = 0;
			WStack_d0.reserve = 0;
			WStack_d0._44_4_ = 0;
			WStack_d0.grabWith = 0x0;
			WStack_d0.holdStill = true;
			WStack_d0._1_3_ = 0;
			WStack_d0.tag = 0;
			WStack_d0.insertMag = *ppWVar29;
			func_0x026009b8((ulong)&WStack_d0 | 8);
			WStack_d0.chambered = true;
			uVar17 = WStack_d0._16_8_;
			WStack_1a0.insertMag = WStack_d0.insertMag;
			WStack_1a0.holdStill = WStack_d0.holdStill;
			WStack_1a0._1_3_ = WStack_d0._1_3_;
			WStack_1a0.tag = WStack_d0.tag;
			WStack_1a0.exactPose = WStack_d0.exactPose;
			WStack_1a0._25_7_ = WStack_d0._25_7_;
			WStack_1a0.chambered = true;
			WStack_1a0._17_3_ = WStack_d0._17_3_;
			WStack_1a0.rounds = WStack_d0.rounds;
			WStack_1a0.reserve = WStack_d0.reserve;
			WStack_1a0._44_4_ = WStack_d0._44_4_;
			WStack_1a0.grabWith = WStack_d0.grabWith;
			WStack_d0._16_8_ = uVar17;
			if (pWVar8 == null) break;
			WStack_1d0.insertMag = WStack_d0.insertMag;
			WStack_1d0.holdStill = WStack_d0.holdStill;
			WStack_1d0._1_3_ = WStack_d0._1_3_;
			WStack_1d0.tag = WStack_d0.tag;
			WStack_1d0.exactPose = WStack_d0.exactPose;
			WStack_1d0._25_7_ = WStack_d0._25_7_;
			WStack_1d0.chambered = true;
			WStack_1d0._17_3_ = WStack_d0._17_3_;
			WStack_1d0.rounds = WStack_d0.rounds;
			WStack_1d0.reserve = WStack_d0.reserve;
			WStack_1d0._44_4_ = WStack_d0._44_4_;
			WStack_1d0.grabWith = WStack_d0.grabWith;
			position_00.y = fVar48;
			position_00.x = fVar45;
			position_00.z = fVar51;
			pWVar14 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar8,"Glock",position_00,UVar54,&WStack_1d0);
			ppWVar33 = &this._gun_5__6;
			*ppWVar33 = pWVar14;
			func_0x026009b8(ppWVar33,pWVar14);
			pWVar14 = *ppWVar33;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				pWVar14 = *ppWVar29;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
				if (!bVar2) goto code_r0x0290bd90;
				if (*ppWVar33 == null) break;
				bVar2 = Wardraft_Network_Items_ItemNetwork.IsRuntimeId((*ppWVar33).itemId);
				if (bVar2) {
					if ((*ppWVar33 == null) || (*ppWVar29 == null)) break;
					bVar2 = (*ppWVar33).itemId != (*ppWVar29).itemId;
				}
				else {
					bVar2 = false;
				}
			}
			else {
		code_r0x0290bd90:
				bVar2 = false;
			}
			pSVar13 = "spawned with runtime ids {0} / {1}";
			SStack_140._list = 0x0;
			if (*ppWVar33 != null) {
				SStack_140._list = 0x0;
				System_Nullable<int>.ctor(&SStack_140,(*ppWVar33).itemId, Method_System_Nullable<int>__ctor__);
			}
			pIVar9 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_140);
			SStack_140._list = 0x0;
			if (*ppWVar29 != null) {
				SStack_140._list = 0x0;
				System_Nullable<int>.ctor(&SStack_140,(*ppWVar29).itemId, Method_System_Nullable<int>__ctor__);
			}
			pIVar12 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_140);
			pMVar18 = 0x0;
			pSVar13 = System_String.Format(pSVar13,pIVar9,pIVar12);
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,pSVar13,pMVar18);
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.4);
			this.__2__current = pIVar9;
			func_0x026009b8(&this.__2__current,pIVar9);
			iVar3 = 2;
			goto code_r0x0290cb1c;
		case 2:
			this.__1__state = -1;
			if (this.__8__1 == null) break;
			pWVar20 = this.__8__1.B;
			pWVar14 = this._gun_5__6;
			if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo,method);
			}
			pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,in_x2);
			ppWVar29 = &this._bGun_5__7;
			*ppWVar29 = pWVar14;
			func_0x026009b8(ppWVar29,pWVar14);
			if (this.__8__1 == null) break;
			pWVar14 = Wardraft_Dev_CombatSelfTest.Same(this.__8__1.B,this._mag_5__5,in_x2);
			pWVar37 = this._bGun_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar37,null);
			if (bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			}
			else {
				bVar2 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"B has the same gun + mag (same ids)",in_x3);
			pWVar37 = *ppWVar29;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar37,null);
			if (bVar2) {
				if ((this.__8__1 == null) || (*ppWVar29 == null)) break;
				pWVar20 = this.__8__1.B;
				pUVar15 = UnityEngine_Component.get_transform(*ppWVar29);
				if (pUVar15 == null) break;
				UVar53 = UnityEngine_Transform.get_position(pUVar15);
				if ((pWVar20 == null) || (this._gun_5__6 == null)) break;
				fVar45 = (pWVar20.origin).x;
				uVar47 = (pWVar20.origin).y;
				uVar50 = (pWVar20.origin).z;
				pWVar20 = this._A_5__2;
				pUVar15 = UnityEngine_Component.get_transform(this._gun_5__6);
				if (pUVar15 == null) break;
				UVar52 = UnityEngine_Transform.get_position(pUVar15);
				if (pWVar20 == null) break;
				uVar42 = (pWVar20.origin).y;
				uVar44 = (pWVar20.origin).z;
				fVar48 = (pWVar20.origin).x;
				fVar51 = (UVar53.x - fVar45) - (UVar52.x - fVar48);
				fVar45 = (UVar53.y - (float)uVar47) - (UVar52.y - (float)uVar42);
				fVar48 = (UVar53.z - (float)uVar50) - (UVar52.z - (float)uVar44);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (0.01 <= SQRT(fVar48 * fVar48 + fVar51 * fVar51 + fVar45 * fVar45)) {
					bVar2 = false;
				}
				else {
					if ((*ppWVar29 == null) || (pUVar15 = UnityEngine_Component.get_transform(*ppWVar29), pUVar15 == null)) break;
					UVar54 = UnityEngine_Transform.get_rotation(pUVar15);
					if ((this._gun_5__6 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._gun_5__6), pUVar15 == null)) break;
					UVar55 = UnityEngine_Transform.get_rotation(pUVar15);
					fVar45 = (float)NEON_fminnm(ABS(UVar54.w * UVar55.w + UVar54.z * UVar55.z + UVar54.x * UVar55.x + UVar54.y * UVar55.y),0x3f800000);
					fVar48 = 0.0;
					if (fVar45 <= 0.999999) {
						fVar45 = (float)func_0x05699b20();
						fVar48 = (fVar45 + fVar45) * 57.29578;
					}
					bVar2 = fVar48 < 1.0;
				}
				Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"same pose on B",in_x3);
				if ((((*ppWVar29 == null) || (pWVar21 = (*ppWVar29)._Gun_k__BackingField, pWVar21 == null)) || (pWVar22 = pWVar21.gun, pWVar22 == null)) || (((pWVar22.magazineWell == 0x0 || (pWVar14 == null)) || (pWVar14._Mag_k__BackingField == null)))) break;
				pWVar10 = pWVar22.magazineWell._Current_k__BackingField;
				pWVar11 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar14._Mag_k__BackingField);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar10,pWVar11);
				if ((bVar2) && (pWVar22._HasRoundChambered_k__BackingField != false)) {
					if (((pWVar14._Mag_k__BackingField == null) || (pWVar11 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar14._Mag_k__BackingField), pWVar11 == null)) || (pWVar14._Mag_k__BackingField == null)) break;
					iVar3 = pWVar11._Rounds_k__BackingField;
					pWVar11 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar14._Mag_k__BackingField);
					if (pWVar11 == null) break;
					bVar2 = iVar3 == pWVar11.capacity;
				}
				else {
					bVar2 = false;
				}
				if ((pWVar14._Mag_k__BackingField == null) || (pWVar11 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar14._Mag_k__BackingField), pWVar11 == null)) break;
				SStack_140._list =  CONCAT44(SStack_140._list._4_4_,pWVar11._Rounds_k__BackingField);
				pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_140);
				if ((pWVar14._Mag_k__BackingField == null) || (pWVar11 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar14._Mag_k__BackingField), pWVar11 == null)) break;
				WStack_1a0._0_4_ = pWVar11.capacity;
				pIVar12 = func_0x02600b74(int_TypeInfo,&WStack_1a0);
				pMVar18 = 0x0;
				pSVar13 = System_String.Format("B: mag seated, chambered, mag full ({0}/{1})",pIVar9,pIVar12);
				Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,pSVar13,pMVar18);
				if ((*ppWVar29 == null) || (pWVar31 = (*ppWVar29)._Grabbable_k__BackingField, pWVar31 == null)) break;
				if (pWVar31.holdStill == false) {
		code_r0x0290c87c:
					bVar2 = false;
				}
				else {
					if ((this._gun_5__6 == null) || (pWVar31 = this._gun_5__6._Grabbable_k__BackingField, pWVar31 == null)) break;
					if (pWVar31.holdStill == false) goto code_r0x0290c87c;
					if (pWVar31.body == null) break;
					bVar2 = UnityEngine_Rigidbody.get_isKinematic(pWVar31.body);
				}
				Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"held still (no gravity) until grabbed",pMVar18);
			}
			if ((this._gun_5__6 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._gun_5__6), pUVar15 == null)) break;
			UVar53 = UnityEngine_Transform.get_position(pUVar15);
			(this._before_5__8).x = UVar53.x;
			(this._before_5__8).y = UVar53.y;
			(this._before_5__8).z = UVar53.z;
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.5);
			this.__2__current = pIVar9;
			func_0x026009b8(&this.__2__current,pIVar9);
			iVar3 = 3;
			goto code_r0x0290cb1c;
		case 3:
			this.__1__state = -1;
			if (this._gun_5__6 != null) {
				fVar45 = (this._before_5__8).x;
				fVar48 = (this._before_5__8).y;
				fVar51 = (this._before_5__8).z;
				pUVar15 = UnityEngine_Component.get_transform(this._gun_5__6);
				if (pUVar15 != null) {
					UVar53 = UnityEngine_Transform.get_position(pUVar15);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (__this_04 != null) {
						fVar45 = fVar45 - UVar53.x;
						fVar48 = fVar48 - UVar53.y;
						fVar51 = fVar51 - UVar53.z;
						Wardraft_Dev_CombatSelfTest.Check(__this_04,SQRT(fVar51 * fVar51 + fVar45 * fVar45 + fVar48 * fVar48) < 0.001, "it really floats (didn't fall)",in_x3);
						if ((this._C_5__3 != null) && (__this_04.iserver != null)) {
							Wardraft_Dev_FakeItemServer.Join(__this_04.iserver,this._C_5__3.client);
							pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar9,0.6);
							this.__2__current = pIVar9;
							func_0x026009b8(&this.__2__current,pIVar9);
							iVar3 = 4;
							goto code_r0x0290cb1c;
						}
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			pWVar20 = this._C_5__3;
			pWVar14 = this._gun_5__6;
			if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo,method);
			}
			pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,in_x2);
			ppWVar29 = &this._cGun_5__9;
			*ppWVar29 = pWVar14;
			func_0x026009b8(ppWVar29,pWVar14);
			pWVar14 = *ppWVar29;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar18 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				pWVar20 = this._C_5__3;
				pWVar14 = this._mag_5__5;
				if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,pMVar18);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pMVar18 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
				if (!bVar2) goto joined_r0x0290b85c;
				if ((((*ppWVar29 == null) || (pWVar21 = (*ppWVar29)._Gun_k__BackingField, pWVar21 == null)) || (pWVar22 = pWVar21.gun, pWVar22 == null)) || (pWVar23 = pWVar22.magazineWell, pWVar23 == null)) break;
				pWVar11 = pWVar23._Current_k__BackingField;
				pWVar20 = this._C_5__3;
				pWVar14 = this._mag_5__5;
				if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,pMVar18);
				if ((pWVar14 == null) || (pWVar14._Mag_k__BackingField == null)) break;
				pWVar10 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar14._Mag_k__BackingField);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar11,pWVar10);
				if (!bVar2) goto joined_r0x0290b85c;
				if (((*ppWVar29 == null) || (pWVar21 = (*ppWVar29)._Gun_k__BackingField, pWVar21 == null)) || (pWVar22 = pWVar21.gun, pWVar22 == null)) break;
				bVar2 = pWVar22._HasRoundChambered_k__BackingField != false;
			}
			else {
		joined_r0x0290b85c:
				bVar2 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"late joiner C gets the gun with its mag, chambered",in_x3);
			pWVar14 = *ppWVar29;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				if (this._cGun_5__9 == null) break;
				pWVar20 = this._C_5__3;
				pUVar15 = UnityEngine_Component.get_transform(this._cGun_5__9);
				if (pUVar15 == null) break;
				UVar53 = UnityEngine_Transform.get_position(pUVar15);
				if ((pWVar20 == null) || (this._gun_5__6 == null)) break;
				fVar45 = (pWVar20.origin).x;
				uVar46 = (pWVar20.origin).y;
				uVar49 = (pWVar20.origin).z;
				pWVar20 = this._A_5__2;
				pUVar15 = UnityEngine_Component.get_transform(this._gun_5__6);
				if (pUVar15 == null) break;
				UVar52 = UnityEngine_Transform.get_position(pUVar15);
				if (pWVar20 == null) break;
				uVar41 = (pWVar20.origin).y;
				uVar43 = (pWVar20.origin).z;
				fVar48 = (pWVar20.origin).x;
				fVar51 = (UVar53.x - fVar45) - (UVar52.x - fVar48);
				fVar45 = (UVar53.y - (float)uVar46) - (UVar52.y - (float)uVar41);
				fVar48 = (UVar53.z - (float)uVar49) - (UVar52.z - (float)uVar43);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (0.01 <= SQRT(fVar48 * fVar48 + fVar51 * fVar51 + fVar45 * fVar45)) goto code_r0x0290bd98;
				if ((*ppWVar29 == null) || (pWVar31 = (*ppWVar29)._Grabbable_k__BackingField, pWVar31 == null)) break;
				bVar2 = pWVar31.holdStill != false;
			}
			else {
		code_r0x0290bd98:
				bVar2 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"late joiner: same spot, still floating",in_x3);
			if ((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) break;
			pWVar8 = pWVar20.core;
			fVar45 = (pWVar20.origin).x;
			fVar48 = (pWVar20.origin).y;
			fVar51 = (pWVar20.origin).z;
			WStack_d0.insertMag = 0x0;
			WStack_d0.exactPose = false;
			WStack_d0._25_7_ = 0;
			WStack_d0.holdStill = true;
			WStack_d0._1_3_ = 0;
			WStack_d0.tag = 0;
			WStack_d0.reserve = 0;
			WStack_d0._44_4_ = 0;
			WStack_d0.grabWith = 0x0;
			WStack_d0.chambered = false;
			WStack_d0._17_3_ = 0;
			WStack_d0.rounds = 10;
			SStack_140._index = 0;
			SStack_140._version = 0;
			SStack_140._list = 0x1;
			uStack_128 = 0;
			SStack_140._current = 0xa00000000;
			uStack_118 = 0;
			uStack_120 = 0;
			if (pWVar8 == null) break;
			position_01.x = fVar45 + 1.0;
			position_01.y = fVar48 + 1.0;
			position_01.z = fVar51 + 1.0;
			WStack_200.insertMag = 0x0;
			WStack_200.holdStill = true;
			WStack_200._1_3_ = 0;
			WStack_200.tag = 0;
			WStack_200.exactPose = false;
			WStack_200._25_7_ = 0;
			WStack_200.chambered = false;
			WStack_200._17_3_ = 0;
			WStack_200.rounds = 10;
			WStack_200.reserve = 0;
			WStack_200._44_4_ = 0;
			WStack_200.grabWith = 0x0;
			pWVar14 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar8,"TEC9Mag",position_01, UnityEngine_Quaternion.identityQuaternion, &WStack_200);
			this._bSpawn_5__10 = pWVar14;
			func_0x026009b8();
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.3);
			this.__2__current = pIVar9;
			func_0x026009b8(&this.__2__current,pIVar9);
			iVar3 = 5;
			goto code_r0x0290cb1c;
		case 5:
			this.__1__state = -1;
			pWVar14 = this._bSpawn_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			pMVar18 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				pWVar14 = this._bSpawn_5__10;
				if ((pWVar14 == null) || (this._gun_5__6 == null)) break;
				if (pWVar14.itemId == this._gun_5__6.itemId) goto code_r0x0290b458;
				if (this._mag_5__5 == null) break;
				if (pWVar14.itemId == this._mag_5__5.itemId) {
					bVar2 = false;
				}
				else {
					pWVar20 = this._A_5__2;
					if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,pMVar18);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pMVar18 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
					if (bVar2) {
						pWVar20 = this._C_5__3;
						pWVar14 = this._bSpawn_5__10;
						if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,pMVar18);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
					}
					else {
						bVar2 = false;
					}
				}
			}
			else {
		code_r0x0290b458:
				bVar2 = false;
			}
			pSVar13 = "B's spawn gets its own id ({0}) and reaches A and C";
			SStack_140._list = 0x0;
			if (this._bSpawn_5__10 != null) {
				SStack_140._list = 0x0;
				System_Nullable<int>.ctor(&SStack_140,this._bSpawn_5__10.itemId, Method_System_Nullable<int>__ctor__);
			}
			pIVar9 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_140);
			pSVar13 = System_String.Format(pSVar13,pIVar9);
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,pSVar13,in_x3);
			pWVar20 = this._A_5__2;
			pWVar14 = this._bSpawn_5__10;
			if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,pSVar13);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pMVar18 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				pWVar20 = this._A_5__2;
				pWVar14 = this._bSpawn_5__10;
				if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,pMVar18);
				if (((pWVar14 == null) || (pWVar14._Mag_k__BackingField == null)) || (pWVar11 = Wardraft_Network_Items_NetworkedMagazine.get_Magazine(pWVar14._Mag_k__BackingField), pWVar11 == null)) break;
				bVar2 = pWVar11._Rounds_k__BackingField == 10;
			}
			else {
				bVar2 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"round count travels with the spawn",in_x3);
			pWVar14 = this._bGun_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar35 = pWVar20.right, pWVar35 == null)) break;
				pUVar15 = UnityEngine_Component.get_transform(pWVar35);
				if (((this._bGun_5__7 == null) || (pWVar31 = this._bGun_5__7._Grabbable_k__BackingField, pWVar31 == null)) || ((pUVar34 = pWVar31.snapPoint, pUVar34 == 0x0 || (UVar53 = UnityEngine_Transform.get_position(pUVar34), pUVar15 == null)))) break;
				UnityEngine_Transform.set_position(pUVar15,UVar53);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar3 = 6;
				goto code_r0x0290cb1c;
			}
			goto code_r0x0290c2dc;
		case 6:
			this.__1__state = -1;
			if (((this._bGun_5__7 == null) || (this.__8__1 == null)) || ((pWVar20 = this.__8__1.B, pWVar20 == 0x0 || (pWVar31 = this._bGun_5__7._Grabbable_k__BackingField, pWVar31 == null)))) break;
			Wardraft_Interaction_Grabbable.BeginInteract(pWVar31,pWVar20.right);
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.3);
			this.__2__current = pIVar9;
			func_0x026009b8(&this.__2__current,pIVar9);
			iVar3 = 7;
			goto code_r0x0290cb1c;
		case 7:
			this.__1__state = -1;
			if ((this._gun_5__6 != null) && (pWVar31 = this._gun_5__6._Grabbable_k__BackingField, pWVar31 != null)) {
				if ((pWVar31.holdStill == false) && (pWVar31._HeldElsewhere_k__BackingField != false)) {
					if ((this._cGun_5__9 == null) || (pWVar31 = this._cGun_5__9._Grabbable_k__BackingField, pWVar31 == null)) break;
					bVar2 = pWVar31.holdStill == false;
				}
				else {
					bVar2 = false;
				}
				if (__this_04 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"grabbed by B: no longer floating, A and C see it held",in_x3);
					if (((this._bGun_5__7 != null) && (this.__8__1 != null)) && (pWVar20 = this.__8__1.B, pWVar20 != null)) {
						pWVar31 = this._bGun_5__7._Grabbable_k__BackingField;
						pWVar35 = pWVar20.right;
						if (pWVar31 != null) {
							Wardraft_Interaction_Grabbable.EndInteract(pWVar31,pWVar35,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
							pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar9,0.2);
							this.__2__current = pIVar9;
							func_0x026009b8(&this.__2__current,pIVar9);
							iVar3 = 8;
							goto code_r0x0290cb1c;
						}
					}
				}
			}
			break;
		case 8:
			this.__1__state = -1;
		code_r0x0290c2dc:
			pWVar20 = this._A_5__2;
			if (pWVar20 != null) {
				pWVar8 = pWVar20.core;
				fVar45 = (pWVar20.origin).x;
				fVar48 = (pWVar20.origin).y;
				fVar51 = (pWVar20.origin).z;
				WStack_d0.exactPose = false;
				WStack_d0._25_7_ = 0;
				WStack_d0.chambered = false;
				WStack_d0._17_3_ = 0;
				WStack_d0.rounds = 0;
				WStack_d0.reserve = 0;
				WStack_d0._44_4_ = 0;
				WStack_d0.grabWith = 0x0;
				WStack_d0.insertMag = 0x0;
				WStack_d0.holdStill = true;
				WStack_d0._1_3_ = 0;
				WStack_d0.tag = 0;
				SStack_140._index = 0;
				SStack_140._version = 0;
				SStack_140._list = 0x1;
				uStack_128 = 0;
				SStack_140._current = 0x0;
				uStack_118 = 0;
				uStack_120 = 0;
				if (pWVar8 != null) {
					UVar53.x = fVar45 + 2.0;
					UVar53.y = fVar48 + 1.0;
					UVar53.z = fVar51 + 0.0;
					WStack_230.insertMag = 0x0;
					WStack_230.holdStill = true;
					WStack_230._1_3_ = 0;
					WStack_230.tag = 0;
					WStack_230.exactPose = false;
					WStack_230._25_7_ = 0;
					WStack_230.chambered = false;
					WStack_230._17_3_ = 0;
					WStack_230.rounds = 0;
					WStack_230.reserve = 0;
					WStack_230._44_4_ = 0;
					WStack_230.grabWith = 0x0;
					pWVar14 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar8,"GlockMag",UVar53, UnityEngine_Quaternion.identityQuaternion, &WStack_230);
					this._m1_5__11 = pWVar14;
					func_0x026009b8(&this._m1_5__11,pWVar14);
					pWVar20 = this._A_5__2;
					if (pWVar20 != null) {
						pWVar8 = pWVar20.core;
						fVar45 = (pWVar20.origin).x;
						fVar48 = (pWVar20.origin).y;
						fVar51 = (pWVar20.origin).z;
						WStack_d0.exactPose = false;
						WStack_d0._25_7_ = 0;
						WStack_d0.chambered = false;
						WStack_d0._17_3_ = 0;
						WStack_d0.rounds = 0;
						WStack_d0.reserve = 0;
						WStack_d0._44_4_ = 0;
						WStack_d0.grabWith = 0x0;
						WStack_d0.insertMag = 0x0;
						WStack_d0.holdStill = true;
						WStack_d0._1_3_ = 0;
						WStack_d0.tag = 0;
						WStack_1a0.insertMag = 0x0;
						WStack_1a0.holdStill = true;
						WStack_1a0._1_3_ = 0;
						WStack_1a0.tag = 0;
						WStack_1a0.exactPose = false;
						WStack_1a0._25_7_ = 0;
						WStack_1a0.chambered = false;
						WStack_1a0._17_3_ = 0;
						WStack_1a0.rounds = 0;
						WStack_1a0.reserve = 0;
						WStack_1a0._44_4_ = 0;
						WStack_1a0.grabWith = 0x0;
						if (pWVar8 != null) {
							UVar52.x = fVar45 + 2.5;
							UVar52.y = fVar48 + 1.0;
							UVar52.z = fVar51 + 0.0;
							WStack_260.insertMag = 0x0;
							WStack_260.holdStill = true;
							WStack_260._1_3_ = 0;
							WStack_260.tag = 0;
							WStack_260.exactPose = false;
							WStack_260._25_7_ = 0;
							WStack_260.chambered = false;
							WStack_260._17_3_ = 0;
							WStack_260.rounds = 0;
							WStack_260.reserve = 0;
							WStack_260._44_4_ = 0;
							WStack_260.grabWith = 0x0;
							pWVar14 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar8,"GlockMag",UVar52, UnityEngine_Quaternion.identityQuaternion, &WStack_260);
							this._m2_5__12 = pWVar14;
							func_0x026009b8();
							pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar9,0.2);
							this.__2__current = pIVar9;
							func_0x026009b8(&this.__2__current,pIVar9);
							iVar3 = 9;
		code_r0x0290cb1c:
							this.__1__state = iVar3;
							return true;
						}
					}
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			if ((this._A_5__2 != null) && (pWVar8 = this._A_5__2.core, pWVar8 != null)) {
				Wardraft_Network_Items_ItemNetwork.SetExpiry(pWVar8,this._m1_5__11,1.0);
				if ((this._A_5__2 != null) && (pWVar8 = this._A_5__2.core, pWVar8 != null)) {
					Wardraft_Network_Items_ItemNetwork.SetExpiry(pWVar8,this._m2_5__12,1.0);
					pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar9,0.15);
					this.__2__current = pIVar9;
					func_0x026009b8(&this.__2__current,pIVar9);
					iVar3 = 10;
					goto code_r0x0290cb1c;
				}
			}
			break;
		case 10:
			this.__1__state = -1;
			pWVar20 = this._C_5__3;
			pWVar14 = this._m2_5__12;
			if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo,method);
			}
			pWVar14 = Wardraft_Dev_CombatSelfTest.Same(pWVar20,pWVar14,in_x2);
			ppWVar29 = &this._cm2_5__13;
			*ppWVar29 = pWVar14;
			func_0x026009b8(ppWVar29,pWVar14);
			if ((this._C_5__3 != null) && (pWVar35 = this._C_5__3.right, pWVar35 != null)) {
				pUVar15 = UnityEngine_Component.get_transform(pWVar35);
				if ((*ppWVar29 != null) && (pWVar31 = (*ppWVar29)._Grabbable_k__BackingField, pWVar31 != null)) {
					pUVar34 = pWVar31.snapPoint;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar34,null);
					pWVar14 = *ppWVar29;
					if (pWVar14 != null) {
						if (bVar2) {
							if (pWVar14._Grabbable_k__BackingField == null) break;
							pUVar34 = pWVar14._Grabbable_k__BackingField.snapPoint;
						}
						else {
							pUVar34 = UnityEngine_Component.get_transform(pWVar14);
						}
						if ((pUVar34 != null) && (UVar53 = UnityEngine_Transform.get_position(pUVar34), pUVar15 != null)) {
							UnityEngine_Transform.set_position(pUVar15,UVar53);
							if ((*ppWVar29 != null) && ((this._C_5__3 != 0x0 && (pWVar31 = (*ppWVar29)._Grabbable_k__BackingField, pWVar31 != null)))) {
								Wardraft_Interaction_Grabbable.BeginInteract(pWVar31,this._C_5__3.right);
								if (this._m1_5__11 != null) {
									this._id1_5__14 = this._m1_5__11.itemId;
									if (this._m2_5__12 != null) {
										this._id2_5__15 = this._m2_5__12.itemId;
										pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar9,1.6);
										this.__2__current = pIVar9;
										func_0x026009b8(&this.__2__current,pIVar9);
										iVar3 = 0xb;
										goto code_r0x0290cb1c;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
			pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._id1_5__14);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
			if (bVar2) {
				if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar8 = pWVar20.core, pWVar8 == null)) break;
				pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._id1_5__14);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
				if (!bVar2) goto code_r0x0290bb78;
				if ((this._C_5__3 == null) || (pWVar8 = this._C_5__3.core, pWVar8 == null)) break;
				pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._id1_5__14);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
			}
			else {
		code_r0x0290bb78:
				bVar2 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"dropped item vanished for everybody when its timer ran out",in_x3);
			if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
			pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._id2_5__15);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				if ((this._C_5__3 == null) || (pWVar8 = this._C_5__3.core, pWVar8 == null)) break;
				pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._id2_5__15);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
				if (!bVar2) goto code_r0x0290bec0;
				if ((((this._C_5__3 == null) || (pWVar8 = this._C_5__3.core, pWVar8 == null)) || (pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._id2_5__15), pWVar14 == null)) || (pWVar14._Grabbable_k__BackingField == null)) break;
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar14._Grabbable_k__BackingField);
			}
			else {
		code_r0x0290bec0:
				bVar2 = false;
			}
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"picked up before the timer: it stays",in_x3);
			if ((this._cm2_5__13 == null) || (this._C_5__3 == null)) break;
			pWVar31 = this._cm2_5__13._Grabbable_k__BackingField;
			pWVar35 = this._C_5__3.right;
			if (pWVar31 == null) break;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar31,pWVar35,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
			pWVar14 = this._gun_5__6;
			if (pWVar14 == null) break;
			this._gid_5__16 = pWVar14.itemId;
			if (this._mag_5__5 == null) break;
			this._mid_5__17 = this._mag_5__5.itemId;
			if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
			Wardraft_Network_Items_ItemNetwork.Despawn(pWVar8,pWVar14);
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.3);
			this.__2__current = pIVar9;
			func_0x026009b8(&this.__2__current,pIVar9);
			iVar3 = 0xc;
			goto code_r0x0290cb1c;
		case 0xc:
			this.__1__state = -1;
			if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
			pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._gid_5__16);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
			if (bVar2) {
				if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar8 = pWVar20.core, pWVar8 == null)) break;
				pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._gid_5__16);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
				if (!bVar2) goto code_r0x0290bc5c;
				if ((this._C_5__3 == null) || (pWVar8 = this._C_5__3.core, pWVar8 == null)) break;
				pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._gid_5__16);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
				if (bVar2) {
					if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar8 = pWVar20.core, pWVar8 == null)) break;
					pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._mid_5__17);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
					if (bVar2) {
						if ((this._C_5__3 == null) || (pWVar8 = this._C_5__3.core, pWVar8 == null)) break;
						pWVar14 = Wardraft_Network_Items_ItemNetwork.Find(pWVar8,this._mid_5__17);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
					}
					else {
						bVar2 = false;
					}
				}
				else {
					bVar2 = false;
				}
			}
			else {
		code_r0x0290bc5c:
				bVar2 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"despawn removes gun + its mag everywhere",in_x3);
			__this_03 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_03,"__LootTest");
			if (__this_03 == null) break;
			pWVar16 =  UnityEngine_GameObject.AddComponent<object>(__this_03,  Method_UnityEngine_GameObject_AddComponent<LootDirector>__);
			ppWVar27 = &this._director_5__18;
			*ppWVar27 = pWVar16;
			func_0x026009b8(ppWVar27,pWVar16);
			if (*ppWVar27 == null) break;
			UnityEngine_Behaviour.set_enabled(*ppWVar27,false);
			if ((Wardraft_Combat_LootSpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar25 = Wardraft_Combat_LootSpawnPoint.All;
			if (pSVar25 == null) break;
			this._spots_5__19 = pSVar25._size;
			if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
			iVar3 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
			this._beforeCount_5__20 = iVar3;
			if ((this._A_5__2 == null) || (this._director_5__18 == null)) break;
			Wardraft_Combat_LootDirector.Tick(this._director_5__18,this._A_5__2.core,false);
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.4);
			this.__2__current = pIVar9;
			func_0x026009b8(&this.__2__current,pIVar9);
			iVar3 = 0xd;
			goto code_r0x0290cb1c;
		case 0xd:
			iVar3 = this._spots_5__19;
			this.__1__state = -1;
			if (iVar3 < 0xf) {
		code_r0x0290b9a0:
				bVar2 = false;
			}
			else {
				if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
				iVar4 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
				iVar3 = this._spots_5__19;
				if (iVar4 - this._beforeCount_5__20 != iVar3) goto code_r0x0290b9a0;
				if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar8 = pWVar20.core, pWVar8 == null)) break;
				iVar4 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
				iVar3 = this._spots_5__19;
				bVar2 = iVar3 <= iVar4;
			}
			SStack_140._list = CONCAT44(SStack_140._list._4_4_,iVar3);
			pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_140);
			if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar8 = pWVar20.core, pWVar8 == null)) break;
			iVar3 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
			WStack_1a0._0_4_ = iVar3;
			pIVar12 = func_0x02600b74(int_TypeInfo,&WStack_1a0);
			pMVar18 = 0x0;
			pSVar13 = System_String.Format("loot: {0} spots stocked, B sees them ({1} runtime items)",pIVar9,pIVar12);
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,pSVar13,pMVar18);
			result =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(result,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
			if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar8 = pWVar20.core, pWVar8 == null)) break;
			Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(pWVar8,result);
			pWVar38 = this.__8__1;
			__this_02 =  func_0x02600c80(System_Predicate<NetworkedGrabbable>_TypeInfo);
			pMVar18 = 0x0;
			System_Predicate<object>.ctor(__this_02,pWVar38, (longlong)Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass38_0_<PartB>b__0__, 0x0);
			if (result == null) break;
			pWVar14 =  System_Collections_Generic_List<object>.Find(result, __this_02,  Method_System_Collections_Generic_List<NetworkedGrabbable>_Find__);
			ppWVar29 = &this._loot_5__21;
			*ppWVar29 = pWVar14;
			func_0x026009b8(ppWVar29,pWVar14);
			pWVar14 = *ppWVar29;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
			if (bVar2) {
				if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar35 = pWVar20.right, pWVar35 == null)) break;
				pUVar15 = UnityEngine_Component.get_transform(pWVar35);
				if ((*ppWVar29 == null) || (pWVar31 = (*ppWVar29)._Grabbable_k__BackingField, pWVar31 == null)) break;
				pUVar34 = pWVar31.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar34,null);
				pWVar14 = *ppWVar29;
				if (pWVar14 == null) break;
				if (bVar2) {
					if (pWVar14._Grabbable_k__BackingField == null) break;
					pUVar34 = pWVar14._Grabbable_k__BackingField.snapPoint;
				}
				else {
					pUVar34 = UnityEngine_Component.get_transform(pWVar14);
				}
				if ((pUVar34 == null) || (UVar53 = UnityEngine_Transform.get_position(pUVar34), pUVar15 == null)) break;
				UnityEngine_Transform.set_position(pUVar15,UVar53);
				if ((*ppWVar29 == null) || (((this.__8__1 == 0x0 || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar31 = (*ppWVar29)._Grabbable_k__BackingField, pWVar31 == null)))) break;
				Wardraft_Interaction_Grabbable.BeginInteract(pWVar31,pWVar20.right);
				pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar9,0.3);
				this.__2__current = pIVar9;
				func_0x026009b8(&this.__2__current,pIVar9);
				iVar3 = 0xe;
				goto code_r0x0290cb1c;
			}
			Wardraft_Dev_CombatSelfTest.Check(__this_04,false,"no loot item found on B",pMVar18);
			goto code_r0x0290c558;
		case 0xe:
			this.__1__state = -1;
			if ((this._A_5__2 != null) && (this._director_5__18 != null)) {
				pMVar18 = 0x0;
				Wardraft_Combat_LootDirector.Tick(this._director_5__18,this._A_5__2.core,false);
				if ((this._A_5__2 != null) && (pWVar8 = this._A_5__2.core, pWVar8 != null)) {
					iVar3 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
					this._afterTake_5__22 = iVar3;
					if (__this_04 != null) {
						Wardraft_Dev_CombatSelfTest.Check(__this_04,iVar3 == this._beforeCount_5__20 + this._spots_5__19, "taken loot doesn't respawn right away",pMVar18);
						if ((this._A_5__2 != null) && (this._director_5__18 != null)) {
							Wardraft_Combat_LootDirector.Tick(this._director_5__18,this._A_5__2.core,true);
							pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar9,0.3);
							this.__2__current = pIVar9;
							func_0x026009b8(&this.__2__current,pIVar9);
							this.__1__state = 0xf;
							return true;
						}
					}
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
			iVar3 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
			if (iVar3 == this._afterTake_5__22 + 1) {
				if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (pWVar8 = pWVar20.core, pWVar8 == null)) break;
				iVar3 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
				if ((this._A_5__2 == null) || (pWVar8 = this._A_5__2.core, pWVar8 == null)) break;
				iVar4 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8);
				bVar2 = iVar3 == iVar4;
			}
			else {
				bVar2 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_04,bVar2,"taken loot respawns at its spot (for everybody)",in_x3);
			if (((this._loot_5__21 == null) || (this.__8__1 == null)) || (pWVar20 = this.__8__1.B, pWVar20 == null)) break;
			pWVar31 = this._loot_5__21._Grabbable_k__BackingField;
			pWVar35 = pWVar20.right;
			if (pWVar31 == null) break;
			Wardraft_Interaction_Grabbable.EndInteract(pWVar31,pWVar35,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
		code_r0x0290c558:
			if (this._director_5__18 == null) break;
			pUVar30 =  UnityEngine_Component.get_gameObject(this._director_5__18);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar30);
			if (((this.__8__1 == null) || (pWVar20 = this.__8__1.B, pWVar20 == null)) || (__this_04.iserver == null)) break;
			Wardraft_Dev_FakeItemServer.Leave(__this_04.iserver,pWVar20.client);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar3 = 0x10;
			goto code_r0x0290cb1c;
		case 0x10:
			this.__1__state = -1;
			if ((((this.__8__1 != null) && (pWVar20 = this.__8__1.B, pWVar20 != null)) && (pWVar8 = pWVar20.core, pWVar8 != null)) && (iVar3 = Wardraft_Network_Items_ItemNetwork.get_RuntimeCount(pWVar8), __this_04 != null)) {
				Wardraft_Dev_CombatSelfTest.Check(__this_04,iVar3 == 0,"leaving the room removes that room's runtime items",in_x3);
				if ((this._A_5__2 != null) && (__this_04.iserver != null)) {
					Wardraft_Dev_FakeItemServer.Leave(__this_04.iserver,this._A_5__2.client);
					if ((this._C_5__3 != null) && (__this_04.iserver != null)) {
						Wardraft_Dev_FakeItemServer.Leave(__this_04.iserver,this._C_5__3.client);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar3 = 0x11;
						goto code_r0x0290cb1c;
					}
				}
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if ((__this_04 != null) && (__this_04.iworlds != null)) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_140,__this_04.iworlds,  Method_System_Collections_Generic_List<CombatSelfTest_IWorld>_GetEnumerator__);
				SStack_f0._index = SStack_140._index;
				SStack_f0._version = SStack_140._version;
				SStack_f0._list = SStack_140._list;
				SStack_f0._current = SStack_140._current;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_IWorld>_MoveNext__), pIVar9 = SStack_f0._current, bVar2) {
					pUVar30 = (((long)SStack_f0._current + 0x30)).monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar30,null);
					if (bVar2) {
						pUVar30 =  UnityEngine_Component.get_gameObject((((long)pIVar9 + 0x30)).monitor);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar30);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_IWorld>_Dispose__);
				if (this._floors_5__4 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_140,this._floors_5__4,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
					SStack_110._index = SStack_140._index;
					SStack_110._version = SStack_140._version;
					SStack_110._list = SStack_140._list;
					SStack_110._current = SStack_140._current;
					while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar9 = SStack_110._current, bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar9,null);
						if (bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pIVar9);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
					pSVar24 = __this_04.iworlds;
					if (pSVar24 != null) {
						iVar3 = pSVar24._size;
						pSVar24._size = 0;
						pSVar24._version = pSVar24._version + 1;
						if (0 < iVar3) {
							System_Array.Clear(pSVar24._items,0,iVar3);
						}
						if (__this_04.proxies != null) {
							System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.Clear(__this_04.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_Clear__);
							__this_04.iserver = 0x0;
							func_0x026009b8(&__this_04.iserver,0);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar3 = 0x12;
							goto code_r0x0290cb1c;
						}
					}
				}
			}
			break;
		case 0x12:
			this.__1__state = -1;
			return false;
		}
		code_r0x0290cb60:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CombatSelfTest_<PartB>d__38_System_Collections_IEnumerator_Reset__);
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
private sealed class CombatSelfTest.<PartC>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 851
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatSelfTest <>4__this; // 0x20
	private CombatSelfTest.<>c__DisplayClass39_1 <>8__1; // 0x28
	private CombatSelfTest.<>c__DisplayClass39_0 <>8__2; // 0x38
	private LocalPlayerLife <life>5__2; // 0x40
	private Player <loco>5__3; // 0x48
	private NetworkDemoDriver <demo>5__4; // 0x50
	private float <wait>5__5; // 0x58
	private GunData <glock>5__6; // 0x60
	private HandGrabber <hand>5__7; // 0x68
	private NetworkedGrabbable <gun>5__8; // 0x70
	private NetworkedGrabbable <oldGun>5__9; // 0x78
	private int <hpBefore>5__10; // 0x80
	private HealthWatch <watch>5__11; // 0x88
	private float <worst>5__12; // 0x90
	private float <t0>5__13; // 0x94
	private Collider <headCol>5__14; // 0x98
	private Vector3 <back>5__15; // 0xA0
	private float <t1>5__16; // 0xAC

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
		Wardraft_Dev_CombatSelfTest_TestTarget_o **ppWVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Collider_o *__this_01;
		UnityEngine_Collider_o *pUVar3;
		Wardraft_Combat_LocalPlayerLife_o *pWVar4;
		UnityEngine_Component_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Combat_DeathCam_o *pWVar7;
		Wardraft_Combat_CombatNetwork_o *pWVar8;
		System_Predicate_HandGrabber__o **ppSVar9;
		Wardraft_Interaction_Grabbable_o *pWVar10;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		System_Func_int__string__o *nameOf;
		System_String_o *pSVar11;
		System_String_array *values;
		Wardraft_Combat_DeathScreenSettings_o *pWVar12;
		Il2CppObject *pIVar13;
		System_String_o *pSVar14;
		Wardraft_Combat_CombatSettings_o *pWVar15;
		Il2CppObject *pIVar16;
		UnityEngine_Transform_o *pUVar17;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		int iVar19;
		Wardraft_Dev_CombatSelfTest_TestTarget_o *pWVar20;
		UnityEngine_Vector3_StaticFields *pUVar21;
		Wardraft_Interaction_HandGrabber_o *pWVar22;
		Wardraft_Dev_CombatSelfTest_o *__this_03;
		Wardraft_Dev_CombatSelfTest___c__DisplayClass39_1_o *pWVar23;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar24;
		Wardraft_Weapons_GunData_o *pWVar25;
		Wardraft_Dev_CombatSelfTest___c__DisplayClass39_0_o **ppWVar26;
		GorillaLocomotion_Player_o *x;
		Wardraft_Combat_HealthWatch_o *pWVar27;
		UnityEngine_Object_o *obj;
		System_Collections_Generic_List_HandGrabber__o *__this_04;
		Wardraft_Interaction_HandGrabber_o **ppWVar28;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar29;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar30;
		Wardraft_Combat_CombatNetwork_o **ppWVar31;
		GorillaLocomotion_Player_o **ppGVar32;
		System_Predicate_object__o *__this_05;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar33;
		Wardraft_Network_Items_NetworkedGrabbable_o *y;
		Wardraft_Dev_CombatSelfTest___c__DisplayClass39_0_o *pWVar34;
		Wardraft_Dev_CombatSelfTest___c_o *object;
		undefined4 uVar35;
		float fVar36;
		float fVar37;
		undefined4 uVar39;
		undefined8 uVar38;
		float fVar40;
		undefined8 in_d1;
		undefined4 uVar41;
		undefined8 in_d2;
		undefined4 uVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		float fVar47;
		float fVar48;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o direction_00;
		Wardraft_Combat_KillInfo_o WStack_e0;
		undefined1 auStack_c0 [8];
		undefined8 uStack_b8;
		UnityEngine_Vector2_o UStack_b0;
		bool bStack_a8;
		undefined7 uStack_a7;
		float fStack_a0;
		int iStack_9c;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_98;

		uVar42 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar41 = (undefined4)((ulong)in_d1 >> 0x20);
		iStack_9c = 0;
		if (0xf < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar34 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c__DisplayClass39_0_TypeInfo);
			System_Object.ctor(pWVar34);
			ppWVar26 = &this.__8__2;
			*ppWVar26 = pWVar34;
			func_0x026009b8(ppWVar26,pWVar34);
			if ((__this_03 == null) || (__this_03.report == null)) break;
			System_Text_StringBuilder.AppendLine(__this_03.report,"C. Local player in this scene (death / respawn / spawn gun / test target)");
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._life_5__2 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
			func_0x026009b8(&this._life_5__2);
			pWVar34 = this.__8__2;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar34 == null) break;
			ppWVar31 = &pWVar34.core;
			*ppWVar31 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar31);
			ppGVar32 = &this._loco_5__3;
			*ppGVar32 = GorillaLocomotion_Player._instance;
			func_0x026009b8(ppGVar32);
			pWVar4 = this._life_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar4,null);
			if (bVar1) goto code_r0x0290d190;
			if (*ppWVar26 == null) break;
			if ((*ppWVar26).core == null) {
		code_r0x0290d190:
				Wardraft_Dev_CombatSelfTest.Check(__this_03,false,"scene needs LocalPlayerLife + the gtag rig",in_x3);
				return false;
			}
			x = *ppGVar32;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) goto code_r0x0290d190;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar24 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar30 = &this._demo_5__4;
			*ppWVar30 = pWVar24;
			func_0x026009b8(ppWVar30,pWVar24);
			bVar1 = UnityEngine_Object.op_Inequality(*ppWVar30,null);
			if (bVar1) {
				if (*ppWVar30 == null) break;
				UnityEngine_Behaviour.set_enabled(*ppWVar30,false);
			}
			this._wait_5__5 = 0.0;
			goto code_r0x0290d1b4;
		case 1:
			this.__1__state = -1;
		code_r0x0290d1b4:
			if (this._life_5__2 != null) {
				iVar19 = this._life_5__2._Respawns_k__BackingField;
				if ((iVar19 == 0) && (fVar37 = this._wait_5__5, fVar37 < 20.0)) {
					fVar47 = UnityEngine_Time.get_deltaTime();
					this.__2__current = 0x0;
					this._wait_5__5 = fVar37 + fVar47;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
				if (__this_03 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_03,0 < iVar19,"session spawn happened",in_x3);
					pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar16,0.3);
					this.__2__current = pIVar16;
					func_0x026009b8(&this.__2__current,pIVar16);
					iVar19 = 2;
		code_r0x0290e84c:
					this.__1__state = iVar19;
					return true;
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_03 != null) {
				Wardraft_Dev_CombatSelfTest.CheckAtSpawn(__this_03,this._loco_5__3,"spawned on a spawn point",in_x3);
				Wardraft_Dev_CombatSelfTest.CheckSpawnGun(__this_03,this._life_5__2,this._loco_5__3,in_x3);
				this._glock_5__6 = 0x0;
				func_0x026009b8(&this._glock_5__6,0);
				pWVar20 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_TestTarget_TypeInfo);
				pWVar20.Health = 100;
				System_Object.ctor(pWVar20);
				ppWVar2 = &(this.__8__1).target;
				*ppWVar2 = pWVar20;
				func_0x026009b8(ppWVar2,pWVar20);
				__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_00,"CombatSelfTest_Target");
				pWVar23 = &this.__8__1;
				pWVar23.root = __this_00;
				func_0x026009b8(pWVar23,__this_00);
				if (pWVar23.root != null) {
					pUVar6 = UnityEngine_GameObject.get_transform(pWVar23.root);
					if ((this._loco_5__3 != null) && (pUVar17 = UnityEngine_Component.get_transform(this._loco_5__3), pUVar17 != null)) {
						UVar49 = UnityEngine_Transform.get_position(pUVar17);
						if (pUVar6 != null) {
							pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
							value.z = UVar49.z + (pUVar21.upVector).z * 40.0;
							value.y = UVar49.y + (pUVar21.upVector).y * 40.0;
							value.x = UVar49.x + (pUVar21.upVector).x * 40.0;
							UnityEngine_Transform.set_position(pUVar6,value);
							if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_01 =  Wardraft_Dev_CombatSelfTest.<PartC>g__MakePart_39_2(0,0x3f933333,0,0x3ecccccd,1,"Body",0,1,pWVar23);
							pUVar3 =  Wardraft_Dev_CombatSelfTest.<PartC>g__MakePart_39_2(0,0x3fcf5c29,0,0x3e75c28f,0,"Head",1,0,pWVar23);
							this._headCol_5__14 = pUVar3;
							func_0x026009b8();
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Physics.SyncTransforms();
							uVar38 = NEON_fmov(0x40400000,4);
							pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar35 = (pUVar21.forwardVector).x;
							uVar39 = (pUVar21.forwardVector).y;
							fVar37 = (pUVar21.forwardVector).z;
							(this._back_5__15).x = (float)uVar35 * (float)uVar38;
							(this._back_5__15).y = (float)uVar39 * (float)((ulong)uVar38 >> 0x20);
							(this._back_5__15).z = fVar37 * 3.0;
							if (__this_01 != null) {
								pWVar25 = this._glock_5__6;
								UnityEngine_Collider.get_bounds(auStack_c0,__this_01);
								fVar37 = (this._back_5__15).x;
								fVar47 = (this._back_5__15).y;
								fVar45 = (this._back_5__15).z;
								if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								origin.y = (float)auStack_c0._4_4_ + fVar47;
								origin.x = (float)auStack_c0._0_4_ + fVar37;
								origin.z = (float)uStack_b8 + fVar45;
								direction.y = -fVar47;
								direction.x = -fVar37;
								direction.z = -fVar45;
								Wardraft_Weapons_Gun.FireTestBullet(pWVar25,origin,direction,0);
								pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar16,0.15);
								this.__2__current = pIVar16;
								func_0x026009b8(&this.__2__current,pIVar16);
								iVar19 = 3;
								goto code_r0x0290e84c;
							}
						}
					}
				}
			}
			break;
		case 3:
			pWVar20 = (this.__8__1).target;
			this.__1__state = -1;
			if (pWVar20 != null) {
				WStack_98.grip = (float)pWVar20.Health;
				if ((WStack_98.grip == 7.00649e-44) && (pWVar20.LastDamage == 0x32)) {
					bVar1 = pWVar20.LastZone == 0;
				}
				else {
					bVar1 = false;
				}
				pIVar16 = func_0x02600b74(int_TypeInfo,&WStack_98);
				pSVar14 = System_String.Format("test target: Pistol body hit = 50 (Siege) ({0} left)",pIVar16);
				if (__this_03 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,pSVar14,in_x3);
					if (this._headCol_5__14 != null) {
						pWVar25 = this._glock_5__6;
						UnityEngine_Collider.get_bounds(auStack_c0,this._headCol_5__14);
						fVar37 = (this._back_5__15).x;
						fVar47 = (this._back_5__15).y;
						fVar45 = (this._back_5__15).z;
						if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar49.y = (float)auStack_c0._4_4_ + fVar47;
						UVar49.x = (float)auStack_c0._0_4_ + fVar37;
						UVar49.z = (float)uStack_b8 + fVar45;
						direction_00.y = -fVar47;
						direction_00.x = -fVar37;
						direction_00.z = -fVar45;
						Wardraft_Weapons_Gun.FireTestBullet(pWVar25,UVar49,direction_00,0);
						pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar16,0.15);
						this.__2__current = pIVar16;
						func_0x026009b8(&this.__2__current,pIVar16);
						iVar19 = 4;
						goto code_r0x0290e84c;
					}
				}
			}
			break;
		case 4:
			pWVar20 = (this.__8__1).target;
			this.__1__state = -1;
			if (pWVar20 == null) break;
			if ((pWVar20.Health == 0) && (pWVar20.LastZone == 1)) {
				bVar1 = pWVar20.Hits == 2;
			}
			else {
				bVar1 = false;
			}
			if (__this_03 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"test target: headshot = kill",in_x3);
			obj = (this.__8__1).root;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(obj);
			(this.__8__1).root = 0x0;
			(this.__8__1).target = 0x0;
			this._headCol_5__14 = 0x0;
			func_0x026009b8(&this._headCol_5__14,0);
			(this._back_5__15).z = 0.0;
			(this._back_5__15).x = 0.0;
			(this._back_5__15).y = 0.0;
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo);
			}
			__this_04 = Wardraft_Interaction_HandGrabber.All;
			if ((Wardraft_Dev_CombatSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_05 =  Wardraft_Dev_CombatSelfTest_<>c.__9__39_0;
			if (__this_05 == null) {
				if ((Wardraft_Dev_CombatSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Dev_CombatSelfTest_<>c.__9;
				__this_05 =  func_0x02600c80(System_Predicate<HandGrabber>_TypeInfo);
				in_x3 = 0x0;
				System_Predicate<object>.ctor(__this_05,object, (longlong)Method_Wardraft_Dev_CombatSelfTest_<>c_<PartC>b__39_0__, 0x0);
				ppSVar9 = &Wardraft_Dev_CombatSelfTest_<>c.__9__39_0;
				*ppSVar9 = __this_05;
				func_0x026009b8(ppSVar9,__this_05);
			}
			if (__this_04 == null) break;
			pWVar22 =  System_Collections_Generic_List<object>.Find(__this_04, __this_05,  Method_System_Collections_Generic_List<HandGrabber>_Find__);
			ppWVar28 = &this._hand_5__7;
			*ppWVar28 = pWVar22;
			func_0x026009b8(ppWVar28,pWVar22);
			if (this._life_5__2 == null) break;
			ppWVar33 = &this._gun_5__8;
			*ppWVar33 = this._life_5__2._LastSpawnGun_k__BackingField;
			func_0x026009b8(ppWVar33);
			if ((this.__8__2 == null) || (pWVar8 = this.__8__2.core, pWVar8 == null)) break;
			uVar42 = 0;
			uVar41 = 0;
			Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar8,2.0,(UnityEngine_Vector3_o)ZEXT812(0));
			pWVar22 = *ppWVar28;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar22,null);
			if (bVar1) {
				pWVar29 = *ppWVar33;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar29,null);
				if (bVar1) {
					pWVar22 = *ppWVar28;
					auStack_c0._0_4_ = 0;
					auStack_c0._4_4_ = 0;
					uStack_b8._0_4_ = 0.0;
					uStack_b8._4_1_ = false;
					uStack_b8._5_1_ = false;
					uStack_b8._6_2_ = 0;
					UStack_b0.x = 0.0;
					UStack_b0.y = 0.0;
					WStack_98.stick.x = 0.0;
					WStack_98.stick.y = 0.0;
					WStack_98.grip = 1.0;
					WStack_98.trigger = 0.0;
					WStack_98.primary = false;
					WStack_98.secondary = false;
					WStack_98._10_2_ = 0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_c0,&WStack_98, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar22 != null) {
						(pWVar22._Simulated_k__BackingField).value.stick = UStack_b0;
						(pWVar22._Simulated_k__BackingField).value.trigger = (float)uStack_b8;
						(pWVar22._Simulated_k__BackingField).value.primary = uStack_b8._4_1_;
						(pWVar22._Simulated_k__BackingField).value.secondary = uStack_b8._5_1_;
						*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = uStack_b8._6_2_;
						(pWVar22._Simulated_k__BackingField).hasValue = (bool)auStack_c0[0];
						*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = auStack_c0._1_3_;
						(pWVar22._Simulated_k__BackingField).value.grip = (float)auStack_c0._4_4_;
						if (((this._loco_5__3 != null) && (pUVar5 = this._loco_5__3.headCollider, pUVar5 != null)) && (pUVar6 = UnityEngine_Component.get_transform(pUVar5), pUVar6 != null)) {
							UVar49 = UnityEngine_Transform.get_forward(pUVar6);
							fVar45 = UVar49.z;
							fVar47 = UVar49.y;
							fVar37 = UVar49.x;
							pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar46 = (pUVar21.upVector).x;
							fVar44 = (pUVar21.upVector).y;
							fVar43 = (pUVar21.upVector).z;
							fVar36 = fVar43 * fVar43 + fVar46 * fVar46 + fVar44 * fVar44;
							if (UnityEngine_Mathf.Epsilon <= fVar36) {
								fVar40 = fVar45 * fVar43 + fVar37 * fVar46 + fVar47 * fVar44;
								fVar37 = fVar37 - (fVar46 * fVar40) / fVar36;
								fVar47 = fVar47 - (fVar44 * fVar40) / fVar36;
								fVar45 = fVar45 - (fVar43 * fVar40) / fVar36;
							}
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar43 = SQRT(fVar45 * fVar45 + fVar37 * fVar37 + fVar47 * fVar47);
							if (fVar43 <= 1e-05) {
								pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar37 = (pUVar21.zeroVector).x;
								fVar47 = (pUVar21.zeroVector).y;
								fVar45 = (pUVar21.zeroVector).z;
							}
							else {
								fVar37 = fVar37 / fVar43;
								fVar47 = fVar47 / fVar43;
								fVar45 = fVar45 / fVar43;
							}
							if (fVar37 * fVar37 + fVar47 * fVar47 + fVar45 * fVar45 < 0.5) {
								pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar37 = (pUVar21.forwardVector).x;
								fVar47 = (pUVar21.forwardVector).y;
								fVar45 = (pUVar21.forwardVector).z;
							}
							if (*ppWVar28 != null) {
								pUVar17 = UnityEngine_Component.get_transform(*ppWVar28);
								UVar49 = UnityEngine_Transform.get_position(pUVar6);
								pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar44 = (pUVar21.rightVector).x;
								fVar46 = (pUVar21.rightVector).y;
								fVar43 = (pUVar21.rightVector).z;
								if (cRam0000000005e09137 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09137 = '\x01';
									pUVar21 = UnityEngine_Vector3_TypeInfo.static_fields;
								}
								fVar40 = (pUVar21.upVector).x;
								fVar48 = (pUVar21.upVector).y;
								fVar36 = (pUVar21.upVector).z;
								forward.y = fVar47;
								forward.x = fVar37;
								forward.z = fVar45;
								rotation = UnityEngine_Quaternion.LookRotation(forward,pUVar21.upVector);
								if (pUVar17 != null) {
									position.z = (fVar45 * 0.45 + UVar49.z + fVar43 * 0.05) - fVar36 * 0.15;
									position.y = (fVar47 * 0.45 + UVar49.y + fVar46 * 0.05) - fVar48 * 0.15;
									position.x = (fVar37 * 0.45 + UVar49.x + fVar44 * 0.05) - fVar40 * 0.15;
									UnityEngine_Transform.SetPositionAndRotation(pUVar17,position,rotation);
									if ((*ppWVar33 != null) && (pWVar10 = (*ppWVar33)._Grabbable_k__BackingField, pWVar10 != null)) {
										pMVar18 = 0x0;
										Wardraft_Interaction_Grabbable.BeginInteract(pWVar10,*ppWVar28);
										if (*ppWVar33 != null) {
											pWVar22 = *ppWVar28;
											pWVar10 = (*ppWVar33)._Grabbable_k__BackingField;
											if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											Wardraft_Dev_CombatSelfTest.SetHeld(pWVar22,pWVar10,pMVar18);
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											iVar19 = 5;
											goto code_r0x0290e84c;
										}
									}
								}
							}
						}
					}
					break;
				}
			}
			bVar1 = false;
			pSVar14 = "no right hand / spawn gun to fire";
			goto code_r0x0290e00c;
		case 5:
			this.__1__state = -1;
			if (((this.__8__2 != null) && (pWVar8 = this.__8__2.core, pWVar8 != null)) && (bVar1 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar8), __this_03 != null)) {
				Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"spawn protected right after spawning",in_x3);
				pWVar22 = this._hand_5__7;
				auStack_c0._0_4_ = 0;
				auStack_c0._4_4_ = 0;
				uStack_b8._0_4_ = 0.0;
				uStack_b8._4_1_ = false;
				uStack_b8._5_1_ = false;
				uStack_b8._6_2_ = 0;
				UStack_b0.x = 0.0;
				UStack_b0.y = 0.0;
				uVar38 = NEON_fmov(0x3f800000,4);
				WStack_98.grip = (float)uVar38;
				WStack_98.trigger = (float)((ulong)uVar38 >> 0x20);
				WStack_98.primary = false;
				WStack_98.secondary = false;
				WStack_98._10_2_ = 0;
				WStack_98.stick.x = 0.0;
				WStack_98.stick.y = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_c0,&WStack_98, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar22 != null) {
					(pWVar22._Simulated_k__BackingField).value.stick = UStack_b0;
					(pWVar22._Simulated_k__BackingField).value.trigger = (float)uStack_b8;
					(pWVar22._Simulated_k__BackingField).value.primary = uStack_b8._4_1_;
					(pWVar22._Simulated_k__BackingField).value.secondary = uStack_b8._5_1_;
					*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = uStack_b8._6_2_;
					(pWVar22._Simulated_k__BackingField).hasValue = (bool)auStack_c0[0];
					*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = auStack_c0._1_3_;
					(pWVar22._Simulated_k__BackingField).value.grip = (float)auStack_c0._4_4_;
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar19 = 6;
					goto code_r0x0290e84c;
				}
			}
			break;
		case 6:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar19 = 7;
			goto code_r0x0290e84c;
		case 7:
			pWVar22 = this._hand_5__7;
			this.__1__state = -1;
			auStack_c0._0_4_ = 0;
			auStack_c0._4_4_ = 0;
			uStack_b8._0_4_ = 0.0;
			uStack_b8._4_1_ = false;
			uStack_b8._5_1_ = false;
			uStack_b8._6_2_ = 0;
			UStack_b0.x = 0.0;
			UStack_b0.y = 0.0;
			WStack_98.grip = 1.0;
			WStack_98.stick.x = 0.0;
			WStack_98.stick.y = 0.0;
			WStack_98.trigger = 0.0;
			WStack_98.primary = false;
			WStack_98.secondary = false;
			WStack_98._10_2_ = 0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_c0,&WStack_98, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar22 == null) break;
			(pWVar22._Simulated_k__BackingField).value.stick = UStack_b0;
			(pWVar22._Simulated_k__BackingField).value.trigger = (float)uStack_b8;
			(pWVar22._Simulated_k__BackingField).value.primary = uStack_b8._4_1_;
			(pWVar22._Simulated_k__BackingField).value.secondary = uStack_b8._5_1_;
			*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = uStack_b8._6_2_;
			(pWVar22._Simulated_k__BackingField).hasValue = (bool)auStack_c0[0];
			*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = auStack_c0._1_3_;
			(pWVar22._Simulated_k__BackingField).value.grip = (float)auStack_c0._4_4_;
			if (((this.__8__2 == null) || (pWVar8 = this.__8__2.core, pWVar8 == null)) || (bVar1 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar8), __this_03 == null)) break;
			bVar1 = (bool)(~bVar1 & 1);
			pSVar14 = "firing ends spawn protection early";
		code_r0x0290e00c:
			Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,pSVar14,in_x3);
			if (((this._loco_5__3 == null) || (pUVar5 = this._loco_5__3.headCollider, pUVar5 == null)) || (pUVar6 = UnityEngine_Component.get_transform(pUVar5), pUVar6 == null)) break;
			UVar49 = UnityEngine_Transform.get_position(pUVar6);
			this._oldGun_5__9 = this._gun_5__8;
			func_0x026009b8(UVar49.x,CONCAT44(uVar41,UVar49.y),CONCAT44(uVar42,UVar49.z), &this._oldGun_5__9);
			if ((this.__8__2 == null) || (pWVar8 = this.__8__2.core, pWVar8 == null)) break;
			this._hpBefore_5__10 = pWVar8._LocalHealth_k__BackingField;
			Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar8,0x28);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar19 = 8;
			goto code_r0x0290e84c;
		case 8:
			this.__1__state = -1;
			if ((this.__8__2 != null) && (pWVar8 = this.__8__2.core, pWVar8 != null)) {
				fVar37 = (float)this._hpBefore_5__10;
				if (pWVar8._LocalHealth_k__BackingField == ((int)fVar37 - 0x28U & ((int)((int)fVar37 - 0x28U) >> 0x1f ^ 0xffffffffU))) {
					if ((int)fVar37 < 0x29) {
						bVar1 = true;
					}
					else {
						bVar1 = pWVar8._LocalDead_k__BackingField == false;
					}
				}
				else {
					bVar1 = false;
				}
				auStack_c0._0_4_ = fVar37;
				pIVar16 = func_0x02600b74(int_TypeInfo,auStack_c0);
				if ((this.__8__2 != null) && (pWVar8 = this.__8__2.core, pWVar8 != null)) {
					WStack_98.grip = (float)pWVar8._LocalHealth_k__BackingField;
					pIVar13 = func_0x02600b74(int_TypeInfo,&WStack_98);
					pMVar18 = 0x0;
					pSVar14 = System_String.Format("local damage applied ({0} -> {1} HP)",pIVar16,pIVar13);
					if (__this_03 != null) {
						Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,pSVar14,pMVar18);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar27 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<HealthWatch>__);
						this._watch_5__11 = pWVar27;
						func_0x026009b8();
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar19 = 9;
						goto code_r0x0290e84c;
					}
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			pWVar27 = this._watch_5__11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar27,null);
			if (bVar1) {
				if (this._watch_5__11 == null) break;
				pSVar14 = Wardraft_Combat_HealthWatch.get_ShownText(this._watch_5__11);
				if ((this.__8__2 == null) || (pWVar8 = this.__8__2.core, pWVar8 == null)) break;
				iStack_9c = pWVar8._LocalHealth_k__BackingField;
				pSVar11 = System_Int32.ToString((int)&iStack_9c);
				bVar1 = System_String.op_Equality(pSVar14,pSVar11);
			}
			else {
				bVar1 = false;
			}
			pSVar14 = "watch shows the health ({0} = {1})";
			if (this._watch_5__11 == null) {
				pSVar11 = 0x0;
			}
			else {
				pSVar11 = Wardraft_Combat_HealthWatch.get_ShownText(this._watch_5__11);
			}
			if ((this.__8__2 != null) && (pWVar8 = this.__8__2.core, pWVar8 != null)) {
				auStack_c0._0_4_ = pWVar8._LocalHealth_k__BackingField;
				pIVar16 = func_0x02600b74(int_TypeInfo,auStack_c0);
				pMVar18 = 0x0;
				pSVar14 = System_String.Format(pSVar14,pSVar11,pIVar16);
				if (__this_03 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,pSVar14,pMVar18);
					if ((this.__8__2 != null) && (pWVar8 = this.__8__2.core, pWVar8 != null)) {
						Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar8,100);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar19 = 10;
						goto code_r0x0290e84c;
					}
				}
			}
			break;
		case 10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar19 = 0xb;
			goto code_r0x0290e84c;
		case 0xb:
			this.__1__state = -1;
			if ((this.__8__2 != null) && (pWVar8 = this.__8__2.core, pWVar8 != null)) {
				if (pWVar8._LocalDead_k__BackingField == false) {
					bVar1 = false;
				}
				else {
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
						method = extraout_x1_00;
					}
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
					}
					bVar1 = Wardraft_Interaction_HandGrabber. _InputBlocked_k__BackingField != false;
				}
				if (__this_03 != null) {
					Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"dead: input blocked",in_x3);
					pWVar29 = this._oldGun_5__9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar29,null);
					if (bVar1) {
						if ((this._oldGun_5__9 == null) || (pWVar10 = this._oldGun_5__9._Grabbable_k__BackingField, pWVar10 == null)) break;
						bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(pWVar10);
						bVar1 = !bVar1;
					}
					else {
						bVar1 = false;
					}
					Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"dead: the held gun dropped",in_x3);
					pWVar29 = this._oldGun_5__9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar29,null);
					if (bVar1) {
						__this_02 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
						bVar1 = false;
						if (__this_02 != null) {
							bVar1 = Wardraft_Network_Items_ItemNetwork.HasExpiry(__this_02,this._oldGun_5__9);
						}
					}
					else {
						bVar1 = false;
					}
					Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"dropped gun vanishes in 60 s unless picked up",in_x3);
					pWVar15 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar15 != null) {
						fVar37 = pWVar15.fadeTime;
						pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar16,fVar37 + 0.3);
						this.__2__current = pIVar16;
						func_0x026009b8(&this.__2__current,pIVar16);
						iVar19 = 0xc;
						goto code_r0x0290e84c;
					}
				}
			}
			break;
		case 0xc:
			pWVar4 = this._life_5__2;
			this.__1__state = -1;
			if (pWVar4 == null) break;
			if (pWVar4._Spectating_k__BackingField == false) {
				bVar1 = false;
			}
			else {
				pWVar7 = Wardraft_Combat_LocalPlayerLife.get_DeathCamView(pWVar4);
				if (pWVar7 == null) break;
				bVar1 = pWVar7._Active_k__BackingField != false;
			}
			if (__this_03 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"spectating own body (death cam)",in_x3);
			if (((this._loco_5__3 == null) || (pUVar5 = this._loco_5__3.headCollider, pUVar5 == null)) || (pUVar6 = UnityEngine_Component.get_transform(pUVar5), pUVar6 == null)) break;
			UVar49 = UnityEngine_Transform.get_position(pUVar6);
			if ((this._life_5__2 == null) || (pWVar7 = Wardraft_Combat_LocalPlayerLife.get_DeathCamView(this._life_5__2), pWVar7 == null)) break;
			fVar37 = (pWVar7._CorpseCenter_k__BackingField).x;
			fVar47 = (pWVar7._CorpseCenter_k__BackingField).y;
			fVar45 = (pWVar7._CorpseCenter_k__BackingField).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar12 == null) break;
			fVar37 = UVar49.x - fVar37;
			fVar43 = pWVar12.maxDistance;
			fVar47 = UVar49.y - fVar47;
			fVar45 = UVar49.z - fVar45;
			fVar37 = SQRT(fVar45 * fVar45 + fVar37 * fVar37 + fVar47 * fVar47);
			WStack_98.grip = fVar37;
			pIVar16 = func_0x02600b74(float_TypeInfo,&WStack_98);
			pWVar12 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar12 == null) break;
			fStack_a0 = pWVar12.maxDistance;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_a0);
			pMVar18 = 0x0;
			pSVar14 = System_String.Format("death cam {0:F2} m from the body (max {1})",pIVar16,pIVar13);
			Wardraft_Dev_CombatSelfTest.Check(__this_03,fVar37 <= fVar43 + 0.05,pSVar14,pMVar18);
			if (this._loco_5__3 == null) break;
			bVar1 = UnityEngine_Behaviour.get_enabled(this._loco_5__3);
			Wardraft_Dev_CombatSelfTest.Check(__this_03,(bool)(~bVar1 & 1),"can't move while dead (locomotion frozen)",pMVar18);
			pWVar34 = this.__8__2;
			if ((pWVar34 == null) || (pWVar8 = pWVar34.core, pWVar8 == null)) break;
			uStack_b8 = *(undefined8 *)&(pWVar8._LocalLastDeath_k__BackingField).cause;
			auStack_c0._0_4_ = (pWVar8._LocalLastDeath_k__BackingField).victim;
			auStack_c0._4_4_ = (pWVar8._LocalLastDeath_k__BackingField).killer;
			bStack_a8 = (pWVar8._LocalLastDeath_k__BackingField).thrown;
			uStack_a7 = *(undefined7 *)&(pWVar8._LocalLastDeath_k__BackingField).field_0x19;
			UStack_b0 = (UnityEngine_Vector2_o)(pWVar8._LocalLastDeath_k__BackingField).weapon;
			nameOf = func_0x02600c80(System_Func<int,_string>_TypeInfo);
			System_Func<int,_object>.ctor(nameOf,pWVar34, (longlong)Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass39_0_<PartC>b__1__, 0x0);
			pWVar12 = Wardraft_Combat_DeathScreenSettings.Get();
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
			}
			pMVar18 = 0x0;
			WStack_e0._8_8_ = uStack_b8;
			WStack_e0.victim = auStack_c0._0_4_;
			WStack_e0.killer = auStack_c0._4_4_;
			WStack_e0.thrown = bStack_a8;
			WStack_e0._25_7_ = uStack_a7;
			WStack_e0.weapon = UStack_b0;
			pSVar14 = Wardraft_Combat_DeathMessages.ForVictim(&WStack_e0,nameOf,pWVar12);
			if ((this._life_5__2 == null) || (pSVar11 = Wardraft_Combat_LocalPlayerLife.get_DeathUiText(this._life_5__2), pSVar11 == null)) break;
			bVar1 = System_String.Contains(pSVar11,":");
			if (bVar1) {
				if ((this._life_5__2 == null) || (pSVar11 = Wardraft_Combat_LocalPlayerLife.get_DeathUiText(this._life_5__2), pSVar11 == null)) break;
				bVar1 = System_String.Contains(pSVar11,pSVar14);
			}
			else {
				bVar1 = false;
			}
			values = func_0x02600adc(string___TypeInfo,5);
			if (values == null) break;
			if ((int)values.Length == 0) goto code_r0x0290eb10;
			values[0] = "countdown + cause shown: '";
			func_0x026009b8();
			if (this._life_5__2 == null) break;
			pSVar11 = Wardraft_Combat_LocalPlayerLife.get_DeathUiText(this._life_5__2);
			if ((uint)values.Length < 2) {
		code_r0x0290eb10:
				ThrowIndexOutOfRangeException();
			}
			values[1] = pSVar11;
			func_0x026009b8(values.m_Items + 1,pSVar11);
			if ((uint)values.Length < 3) goto code_r0x0290eb10;
			values[2] = "' (cause '";
			func_0x026009b8(values.m_Items + 2);
			if ((uint)values.Length < 4) goto code_r0x0290eb10;
			values[3] = pSVar14;
			func_0x026009b8(values.m_Items + 3,pSVar14);
			if ((uint)values.Length < 5) goto code_r0x0290eb10;
			values[4] = "')";
			func_0x026009b8();
			pSVar14 = System_String.Concat(values);
			Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,pSVar14,pMVar18);
			this._worst_5__12 = 0.0;
			fVar37 = UnityEngine_Time.get_time();
			this._t1_5__16 = fVar37 + 1.0;
			goto code_r0x0290e588;
		case 0xd:
			this.__1__state = -1;
			if ((this._loco_5__3 == null) || (pUVar5 = this._loco_5__3.headCollider, pUVar5 == null)) break;
			fVar37 = this._worst_5__12;
			pUVar6 = UnityEngine_Component.get_transform(pUVar5);
			if (pUVar6 == null) break;
			UVar49 = UnityEngine_Transform.get_position(pUVar6);
			if ((this._life_5__2 == null) || (pWVar7 = Wardraft_Combat_LocalPlayerLife.get_DeathCamView(this._life_5__2), pWVar7 == null)) break;
			fVar43 = (pWVar7._CorpseCenter_k__BackingField).x;
			fVar45 = (pWVar7._CorpseCenter_k__BackingField).y;
			fVar47 = (pWVar7._CorpseCenter_k__BackingField).z;
			fVar43 = UVar49.x - fVar43;
			fVar45 = UVar49.y - fVar45;
			fVar47 = UVar49.z - fVar47;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar47 = SQRT(fVar47 * fVar47 + fVar43 * fVar43 + fVar45 * fVar45);
			if (fVar37 <= fVar47) {
				fVar37 = fVar47;
			}
			this._worst_5__12 = fVar37;
		code_r0x0290e588:
			fVar37 = UnityEngine_Time.get_time();
			if (fVar37 < this._t1_5__16) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar19 = 0xd;
				goto code_r0x0290e84c;
			}
			fVar37 = this._worst_5__12;
			pWVar12 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar12 == null) break;
			fVar47 = pWVar12.maxDistance;
			pWVar12 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar12 == null) break;
			auStack_c0._0_4_ = pWVar12.maxDistance;
			pIVar16 = func_0x02600b74(float_TypeInfo,auStack_c0);
			WStack_98.grip = this._worst_5__12;
			pIVar13 = func_0x02600b74(float_TypeInfo,&WStack_98);
			pMVar18 = 0x0;
			pSVar14 = System_String.Format("camera stays within {0} m of the body (worst {1:F2} m)",pIVar16,pIVar13);
			if (__this_03 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_03,fVar37 <= fVar47 + 0.05,pSVar14,pMVar18);
			fVar37 = UnityEngine_Time.get_time();
			this._t0_5__13 = fVar37;
		code_r0x0290e658:
			if ((this.__8__2 == null) || (pWVar8 = this.__8__2.core, pWVar8 == null)) break;
			if ((pWVar8._LocalDead_k__BackingField == false) || (fVar37 = UnityEngine_Time.get_time(), 8.0 <= fVar37 - this._t0_5__13))
			{
				pWVar15 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar15 == null) break;
				fVar37 = pWVar15.fadeTime;
				pIVar16 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar16,fVar37 + 0.2);
				this.__2__current = pIVar16;
				func_0x026009b8(&this.__2__current,pIVar16);
				iVar19 = 0xf;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar19 = 0xe;
			}
			goto code_r0x0290e84c;
		case 0xe:
			this.__1__state = -1;
			goto code_r0x0290e658;
		case 0xf:
			this.__1__state = -1;
			if ((this.__8__2 == null) || (pWVar8 = this.__8__2.core, pWVar8 == null)) break;
			if ((pWVar8._LocalDead_k__BackingField == false) && (pWVar8._LocalHealth_k__BackingField == 100)) {
				bVar1 = Wardraft_Combat_CombatNetwork.get_LocalProtected(pWVar8);
			}
			else {
				bVar1 = false;
			}
			if (__this_03 == null) break;
			Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"respawned: full HP, spawn protected",in_x3);
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField == false) {
				if (this._loco_5__3 == null) break;
				bVar1 = UnityEngine_Behaviour.get_enabled(this._loco_5__3);
				if (!bVar1) goto code_r0x0290ddec;
				if (this._life_5__2 == null) break;
				bVar1 = this._life_5__2._Spectating_k__BackingField == false;
			}
			else {
		code_r0x0290ddec:
				bVar1 = false;
			}
			Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"respawned: can move / grab again",in_x3);
			Wardraft_Dev_CombatSelfTest.CheckAtSpawn(__this_03,this._loco_5__3,"respawned on a spawn point",in_x3);
			Wardraft_Dev_CombatSelfTest.CheckSpawnGun(__this_03,this._life_5__2,this._loco_5__3,in_x3);
			if (this._life_5__2 != null) {
				pWVar29 = this._life_5__2._LastSpawnGun_k__BackingField;
				y = this._oldGun_5__9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar29,y);
				Wardraft_Dev_CombatSelfTest.Check(__this_03,bVar1,"a NEW spawn gun",in_x3);
				bVar1 = UnityEngine_Object.op_Inequality(this._hand_5__7,null);
				if (bVar1) {
					pWVar22 = this._hand_5__7;
					auStack_c0._0_4_ = 0;
					auStack_c0._4_4_ = 0;
					uStack_b8._0_4_ = 0.0;
					uStack_b8._4_1_ = false;
					uStack_b8._5_1_ = false;
					uStack_b8._6_2_ = 0;
					UStack_b0.x = 0.0;
					UStack_b0.y = 0.0;
					if (pWVar22 == null) break;
					(pWVar22._Simulated_k__BackingField).value.stick.x = 0.0;
					(pWVar22._Simulated_k__BackingField).value.stick.y = 0.0;
					(pWVar22._Simulated_k__BackingField).value.trigger = 0.0;
					(pWVar22._Simulated_k__BackingField).value.primary = false;
					(pWVar22._Simulated_k__BackingField).value.secondary = false;
					*(undefined2 *)&(pWVar22._Simulated_k__BackingField).value.field_0xa = 0;
					(pWVar22._Simulated_k__BackingField).hasValue = false;
					*(undefined3 *)&(pWVar22._Simulated_k__BackingField).field_0x1 = 0;
					(pWVar22._Simulated_k__BackingField).value.grip = 0.0;
				}
				pWVar24 = this._demo_5__4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar24,null);
				if (bVar1) {
					if (this._demo_5__4 == null) break;
					UnityEngine_Behaviour.set_enabled(this._demo_5__4,true);
				}
				return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CombatSelfTest_<PartC>d__39_System_Collections_IEnumerator_Reset__);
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
private sealed class CombatSelfTest.<Shoot>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 852
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatSelfTest.CWorld w; // 0x20
	public int targetActor; // 0x28
	public int hitbox; // 0x2C
	public GunData gun; // 0x30
	public CombatSelfTest <>4__this; // 0x38
	private float <until>5__2; // 0x40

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
		int iVar2;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *p;
		Il2CppObject *__this_01;
		Wardraft_Dev_FakeCombatServer_o *__this_02;
		MethodInfo *method_00;
		Wardraft_Dev_CombatSelfTest_o *pWVar3;
		Wardraft_Weapons_GunData_o *data;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o direction;

		bVar1 = false;
		if (3 < (uint)this.__1__state) {
			return false;
		}
		pWVar3 = this.__4__this;
		iVar2 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((this.w != null) && (__this_00 = this.w.models, __this_00 != null)) {
				method_00 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
				p =  System_Collections_Generic_Dictionary<int,_object>.get_Item(__this_00, this.targetActor,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
				iVar2 = this.hitbox;
				if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo);
				}
				UVar7 = Wardraft_Dev_CombatSelfTest.HitboxCenter(p,iVar2,method_00);
				fVar6 = UVar7.x + 0.0;
				fVar4 = UVar7.y + 0.05;
				fVar5 = UVar7.z + -2.5;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				data = this.gun;
				if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				origin.y = fVar4;
				origin.x = fVar6;
				origin.z = fVar5;
				direction.y = UVar7.y - fVar4;
				direction.x = UVar7.x - fVar6;
				direction.z = UVar7.z - fVar5;
				Wardraft_Weapons_Gun.FireTestBullet(data,origin,direction,0);
				__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_01,0.25);
				this.__2__current = __this_01;
				func_0x026009b8(&this.__2__current,__this_01);
				iVar2 = 1;
				bVar1 = true;
				goto code_r0x0290edb8;
			}
			goto code_r0x0290edd8;
		case 1:
			this.__1__state = -1;
			fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
			this._until_5__2 = fVar4 + 2.0;
			break;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			goto code_r0x0290edb8;
		}
		if (pWVar3 == null) {
		code_r0x0290edd8:
			ThrowNullReferenceException();
		}
		__this_02 = pWVar3.cserver;
		if (((__this_02 == null) || (iVar2 = Wardraft_Dev_FakeCombatServer.get_Pending(__this_02), iVar2 < 1)) || (fVar4 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__2 <= fVar4)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar1 = true;
			iVar2 = 3;
		}
		else {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar1 = true;
			iVar2 = 2;
		}
		code_r0x0290edb8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CombatSelfTest_<Shoot>d__27_System_Collections_IEnumerator_Reset__);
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
private sealed class CombatSelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 853
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CombatSelfTest <>4__this; // 0x20
	private float <w0>5__2; // 0x28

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
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		Wardraft_Dev_CombatSelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		int iVar5;
		Wardraft_Dev_CombatSelfTest_StaticFields *pWVar6;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar7;
		Wardraft_Dev_CombatSelfTest_o *__this_00;
		System_Text_StringBuilder_o *pSVar8;
		float fVar9;
		int iStack_24;

		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Dev_CombatSelfTest_TypeInfo.static_fields;
			pWVar6._Running_k__BackingField = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Dev_CombatSelfTest_TypeInfo.static_fields;
			}
			pWVar7 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			pWVar6.keepSanity = pWVar7.HitSanityChecks;
			pWVar7.HitSanityChecks = false;
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			this._w0_5__2 = fVar9;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__1__state = -1;
			if (__this_00 == null) goto code_r0x0290f2c8;
			pSVar2 = Wardraft_Dev_CombatSelfTest.PartB(__this_00,method);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			iVar5 = 3;
			goto code_r0x0290f0a4;
		case 3:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar2 = Wardraft_Dev_CombatSelfTest.PartC(__this_00,method);
				this.__2__current = pSVar2;
				func_0x026009b8(&this.__2__current,pSVar2);
				iVar5 = 4;
				goto code_r0x0290f0a4;
			}
			goto code_r0x0290f2c8;
		case 4:
			this.__1__state = -1;
			if (__this_00 != null) {
				pSVar8 = __this_00.report;
				pSVar3 = "ALL PASSED";
				if (__this_00.failures != 0) {
					iStack_24 = __this_00.failures;
					arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
					pSVar3 = System_String.Format("{0} FAILED",arg0);
				}
				if (pSVar8 != null) {
					System_Text_StringBuilder.AppendLine(pSVar8,pSVar3);
					pSVar8 = __this_00.report;
					if (pSVar8 != null) {
						pSVar3 =  (*(pSVar8.klass.vtable)._3_ToString.methodPtr) (pSVar8,(pSVar8.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_CombatSelfTest._LastReport_k__BackingField = pSVar3;
						func_0x026009b8(Wardraft_Dev_CombatSelfTest_TypeInfo.static_fields,pSVar3);
						iVar5 = __this_00.failures;
						if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Dev_CombatSelfTest_TypeInfo;
						Wardraft_Dev_CombatSelfTest._Failures_k__BackingField = iVar5;
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_Dev_CombatSelfTest_TypeInfo;
						}
						pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						bVar1 = Wardraft_Dev_CombatSelfTest.keepSanity;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar1;
						if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo);
						}
						Wardraft_Dev_CombatSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
			goto code_r0x0290f2c8;
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Loading_PlayerReady.get_Frozen();
		if ((bVar1) && (fVar9 = UnityEngine_Time.get_realtimeSinceStartup(), fVar9 - this._w0_5__2 < 30.0)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		if (__this_00 != null) {
			__this_00.failures = 0;
			pSVar8 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar8,"=== Combat self-test ===\n");
			__this_00.report = pSVar8;
			func_0x026009b8(&__this_00.report,pSVar8);
			pSVar2 = Wardraft_Dev_CombatSelfTest.PartA(__this_00,method_00);
			this.__2__current = pSVar2;
			func_0x026009b8(&this.__2__current,pSVar2);
			iVar5 = 2;
		code_r0x0290f0a4:
			this.__1__state = iVar5;
			return true;
		}
		code_r0x0290f2c8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_CombatSelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class CombatSelfTest : MonoBehaviour // TypeDefIndex: 854
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static bool keepSanity; // 0x9
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private FakeCombatServer cserver; // 0x30
	private readonly List<CombatSelfTest.CWorld> cworlds; // 0x38
	private FakeItemServer iserver; // 0x40
	private readonly List<CombatSelfTest.IWorld> iworlds; // 0x48
	private readonly Dictionary<ValueTuple<CombatSelfTest.IWorld, int, bool>, Transform> proxies; // 0x50
	private static readonly FieldInfo HandNodeField; // 0x10
	private static readonly PropertyInfo HeldProp; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CombatSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_CombatSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CombatSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_CombatSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CombatSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CombatSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_CombatSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_CombatSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_CombatSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_CombatSelfTest.Test(this,method);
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
		Wardraft_Dev_CombatSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_CombatSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_CombatSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(CombatSelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<Test>d__18_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Update()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.cserver != null) {
			Wardraft_Dev_FakeCombatServer.Pump(this.cserver);
		}
		if (this.cworlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.cworlds,  Method_System_Collections_Generic_List<CombatSelfTest_CWorld>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_CWorld>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_CWorld>_Dispose__);
					method_00 = extraout_x1;
					if (this.iserver != null) {
						Wardraft_Dev_FakeItemServer.Pump(this.iserver);
						method_00 = extraout_x1_00;
					}
					Wardraft_Dev_CombatSelfTest.UpdateProxies(this,method_00);
					return;
				}
				if (SStack_38._current == null) break;
				Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[3].klass);
			}
			ThrowNullReferenceException();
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
		if (this.iworlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.iworlds,  Method_System_Collections_Generic_List<CombatSelfTest_IWorld>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_IWorld>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<CombatSelfTest_IWorld>_Dispose__);
					return;
				}
				if (SStack_38._current == null) break;
				__this_00 = SStack_38._current[3].klass;
				deltaTime = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(0,method);
	}

	private PlayerCombatState MakeModel(CombatSelfTest.CWorld w, int actor, bool local)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		Il2CppObject *pIVar4;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar5;
		System_Object_array *pSVar6;
		System_Type_o *pSVar7;
		Il2CppClass *pIVar8;
		void *pvVar9;
		System_Reflection_FieldInfo_o *__this_00;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		ulong uVar10;
		System_String_o *pSVar11;
		UnityEngine_Object_o *pUVar12;
		ulong uVar13;
		UnityEngine_Vector3_o value_00;
		int iStack_74;
		Wardraft_Dev_CombatSelfTest_CWorld_o *pWStack_70;
		UnityEngine_Object_o *pUStack_68;
		int iStack_58;
		int iStack_54;

		iStack_54 = actor;
		pUStack_68 = 0x0;
		pWStack_70 = w;
		func_0x026009b8(&pWStack_70,w);
		pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if (pWStack_70 != null) {
			pSVar11 = pWStack_70.name;
			iStack_58 = actor;
			pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_58);
			pSVar11 = System_String.Format("{0}_holder{1}",pSVar11,pIVar4);
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,pSVar11);
			if (obj != null) {
				UnityEngine_GameObject.SetActive(obj,false);
				pUVar5 = UnityEngine_GameObject.get_transform(obj);
				if ((((pWStack_70 != null) && (pUVar5 != null)) && (UnityEngine_Transform.SetParent(pUVar5,pWStack_70.root,false), pUVar3 != null)) && ((pUVar5 = UnityEngine_GameObject.get_transform(pUVar3), pUVar5 != 0x0 && (pUVar5 = UnityEngine_Transform.Find(pUVar5,"PlayerModel"), pUVar5 != null)))) {
					pUVar3 = UnityEngine_Component.get_gameObject(pUVar5);
					pUVar5 = UnityEngine_GameObject.get_transform(obj);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pUStack_68 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar5,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					func_0x026009b8(&pUStack_68,pUStack_68);
					pUVar12 = pUStack_68;
					if (pWStack_70 != null) {
						pSVar11 = pWStack_70.name;
						iStack_74 = iStack_54;
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_74);
						pSVar11 = System_String.Format("{0}_Player{1}",pSVar11,pIVar4);
						if (pUVar12 != null) {
							UnityEngine_Object.set_name(pUVar12,pSVar11);
							if ((pUStack_68 != null) && (pSVar6 = UnityEngine_GameObject.GetComponents<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar6 != null)) {
								if (0 < (int)pSVar6.Length) {
									uVar13 = 0;
									uVar10 = pSVar6.Length & 0xffffffff;
									do {
										pUVar12 = pSVar6[uVar13];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
										if (bVar2) {
											if ((pUVar12 == null) || (pSVar7 = System_Object.GetType(pUVar12), pSVar7 == null)) goto LAB_0290597c;
											pSVar11 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
											bVar2 = System_String.op_Equality(pSVar11,"PlayerModelNetwork");
											if (!bVar2) {
												pSVar7 = System_Object.GetType(pUVar12);
												if (pSVar7 == null) goto LAB_0290597c;
												pSVar11 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
												bVar2 = System_String.op_Equality(pSVar11,"LocalHandInput");
												if (!bVar2) goto LAB_02905660;
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Object.DestroyImmediate(pUVar12);
										}
		LAB_02905660:
										uVar1 = (uint)pSVar6.Length;
										uVar10 = (ulong)uVar1;
										uVar13 = uVar13 + 1;
									} while ((long)uVar13 < (long)(int)uVar1);
								}
								if (pUStack_68 != null) {
									pUVar5 = UnityEngine_GameObject.get_transform(pUStack_68);
									if ((pWStack_70 != null) && (pUVar5 != null)) {
										value_00.z = (pWStack_70.origin).z + 0.0;
										value_00.y = (pWStack_70.origin).y + 0.0;
										value_00.x = (pWStack_70.origin).x + (float)iStack_54 * 3.0;
										UnityEngine_Transform.set_position(pUVar5,value_00);
										if (pUStack_68 != null) {
											pUVar5 = UnityEngine_GameObject.get_transform(pUStack_68);
											if ((pWStack_70 != null) && (pUVar5 != null)) {
												UnityEngine_Transform.SetParent(pUVar5,pWStack_70.root,true);
												if (pUStack_68 != null) {
													pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
													pSVar11 = System_Int32.ToString((int)&iStack_54);
													pSVar11 = System_String.Concat("Head",pSVar11);
													if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(Wardraft_Dev_CombatSelfTest_TypeInfo);
													}
													pIVar8 =  Wardraft_Dev_CombatSelfTest.<MakeModel>g__Target_24_0(0,0x3ee66666,0,pSVar11,&pWStack_70);
													if (pIVar4 != null) {
														pIVar4[2].klass = pIVar8;
														func_0x026009b8();
														pSVar11 = System_Int32.ToString((int)&iStack_54);
														pSVar11 = System_String.Concat("LHand",pSVar11);
														pvVar9 = (void *)Wardraft_Dev_CombatSelfTest.<MakeModel>g__Target_24_0(0xbe99999a,0xbd4ccccd,0x3e800000,pSVar11, &pWStack_70);
														pIVar4[2].monitor = pvVar9;
														func_0x026009b8();
														pSVar11 = System_Int32.ToString((int)&iStack_54);
														pSVar11 = System_String.Concat("RHand",pSVar11);
														pIVar8 =  Wardraft_Dev_CombatSelfTest.<MakeModel>g__Target_24_0(0x3e99999a,0xbd4ccccd,0x3e800000,pSVar11,&pWStack_70);
														pIVar4[3].klass = pIVar8;
														func_0x026009b8(pIVar4 + 3,pIVar8);
														handle = Wardraft_Combat_PlayerCombatState_var;
														if ((System_Type_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														pSVar7 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
														if (pSVar7 != null) {
															__this_00 =  (*(pSVar7.klass.vtable)._87_unknown.methodPtr) (pSVar7,"hideWhenDead",0x24, (pSVar7.klass.vtable)._87_unknown.method);
															if (pUStack_68 != null) {
																pIVar4 = UnityEngine_GameObject.GetComponent<object>(pUStack_68,  Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																value =  func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
																if (__this_00 != null) {
																	System_Reflection_FieldInfo.SetValue(__this_00,pIVar4,value);
																	UnityEngine_GameObject.SetActive(obj,true);
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	UnityEngine_Object.Destroy(obj);
																	if (pUStack_68 != null) {
																		__this_01 =  UnityEngine_GameObject.GetComponent<object>(pUStack_68, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																		if ((pWStack_70 != null) && (__this_01 != null)) {
																			Wardraft_Combat_PlayerCombatState.Init(__this_01,pWStack_70.core,iStack_54,local);
																			if ((pWStack_70 != null) && (pWStack_70.models != null)) {
																				System_Collections_Generic_Dictionary<int,_object>.set_Item(pWStack_70.models,iStack_54, __this_01,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
																				return __this_01;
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
		LAB_0290597c:
		ThrowNullReferenceException();
	}

	private CombatSelfTest.CWorld MakeCWorld(string name, int actor, Vector3 origin, int[] everyone)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		System_String_o *pSVar3;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		System_Func_int__GunData__o **ppSVar7;
		long lVar8;
		System_Action_T1__T2__o *__this_02;
		System_Action_int__bool__o *__this_03;
		System_Action_int__o *__this_04;
		Wardraft_Combat_PlayerCombatState_o *extraout_x0;
		Wardraft_Combat_PlayerCombatState_o *__this_05;
		System_Collections_Generic_List_CombatSelfTest_CWorld__o *__this_06;
		ulong uVar9;
		Wardraft_Dev_CombatSelfTest_CWorld_array *pWVar10;
		char **ppcVar11;
		Il2CppObject *pIVar12;
		ulong uVar13;
		Il2CppClass *pIVar14;
		uint *puVar15;
		Il2CppType *pIVar16;
		Wardraft_Combat_ICombatTransport_o *transport;
		System_Func_int__GunData__o *__this_07;
		Wardraft_Dev_CombatSelfTest___c_o *object;
		undefined1 auVar17 [16];

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c__DisplayClass25_0_TypeInfo);
		System_Object.ctor(__this_00);
		auVar17 = func_0x02600c80(Wardraft_Dev_CombatSelfTest_CWorld_TypeInfo);
		pIVar14 = auVar17._0_8_;
		Wardraft_Dev_CombatSelfTest_CWorld.ctor(pIVar14,auVar17._8_8_);
		if (pIVar14 != null) {
			ppcVar11 = &(pIVar14._1).name;
			*ppcVar11 = (char *)name;
			func_0x026009b8(ppcVar11,name);
			*(float *)&(pIVar14._1).namespaze = origin.x;
			*(float *)((long)&(pIVar14._1).namespaze + 4) = origin.y;
			*(float *)&(pIVar14._1).byval_arg.data = origin.z;
			if (__this_00 != null) {
				pIVar12 = __this_00 + 1;
				pIVar12.klass = pIVar14;
				func_0x026009b8(pIVar12,pIVar14);
				pIVar14 = pIVar12.klass;
				pSVar3 = System_String.Concat("__CombatTest_",name);
				__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_01,pSVar3);
				if ((__this_01 != null) && (pUVar4 = UnityEngine_GameObject.get_transform(__this_01), pIVar14 != null)) {
					puVar15 = &(pIVar14._1).this_arg.bits;
					*(UnityEngine_Transform_o **)puVar15 = pUVar4;
					func_0x026009b8(puVar15,pUVar4);
					if (this.cserver != null) {
						pIVar14 = pIVar12.klass;
						pWVar5 = Wardraft_Dev_FakeCombatServer.AddClient(this.cserver,actor);
						if (pIVar14 != null) {
							puVar15 = &(pIVar14._1).byval_arg.bits;
							*(Wardraft_Dev_FakeCombatServer_Client_o **)puVar15 = pWVar5;
							func_0x026009b8(puVar15,pWVar5);
							pIVar14 = pIVar12.klass;
							if (pIVar14 != null) {
								transport = *(Wardraft_Combat_ICombatTransport_o **)&(pIVar14._1).byval_arg.bits;
								pSVar3 = System_String.Concat("Combat-",name);
								pWVar6 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
								Wardraft_Combat_CombatNetwork.ctor(pWVar6,transport,pSVar3);
								if (pWVar6 != null) {
									(pWVar6._WorldOrigin_k__BackingField).x = origin.x;
									(pWVar6._WorldOrigin_k__BackingField).y = origin.y;
									(pWVar6._WorldOrigin_k__BackingField).z = origin.z;
									if ((Wardraft_Dev_CombatSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_07 = Wardraft_Dev_CombatSelfTest_<>c.__9__25_3;
									if (__this_07 == null) {
										if ((Wardraft_Dev_CombatSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										object = Wardraft_Dev_CombatSelfTest_<>c.__9;
										__this_07 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
										System_Func<int,_object>.ctor(__this_07,object, (longlong)Method_Wardraft_Dev_CombatSelfTest_<>c_<MakeCWorld>b__25_3__, 0x0);
										ppSVar7 = &Wardraft_Dev_CombatSelfTest_<>c.__9__25_3;
										*ppSVar7 = __this_07;
										func_0x026009b8(ppSVar7,__this_07);
									}
									pWVar6.GunLookup = __this_07;
									func_0x026009b8(&pWVar6.GunLookup,__this_07);
									pIVar16 = &(pIVar14._1).this_arg;
									pIVar16.data = pWVar6;
									func_0x026009b8(pIVar16,pWVar6);
									pIVar14 = pIVar12.klass;
									if ((pIVar14 != null) && (lVar8 = *(long *)&(pIVar14._1).byval_arg.bits, lVar8 != 0)) {
										*(void **)(lVar8 + 0x20) = (pIVar14._1).this_arg.data;
										func_0x026009b8();
										if (pIVar12.klass != null) {
											pWVar6 = (pIVar12.klass._1).this_arg.data;
											__this_02 =  func_0x02600c80(System_Action<HitZone,_Gun>_TypeInfo);
											System_Action<ByteEnum,_object>.ctor(__this_02,__this_00, (longlong) Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass25_0_<MakeCWorld>b__0__,null);
											if (pWVar6 != null) {
												Wardraft_Combat_CombatNetwork.add_HitLanded(pWVar6,__this_02);
												if (pIVar12.klass != null) {
													pWVar6 = (pIVar12.klass._1).this_arg.data;
													__this_03 =  func_0x02600c80(System_Action<int,_bool>_TypeInfo);
													System_Action<int,_bool>.ctor(__this_03,__this_00, (longlong) Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass25_0_<MakeCWorld>b__1__,null);
													if (pWVar6 != null) {
														Wardraft_Combat_CombatNetwork.add_KillConfirmed(pWVar6,__this_03);
														if (pIVar12.klass != null) {
															pWVar6 = (pIVar12.klass._1).this_arg.data;
															__this_04 =  func_0x02600c80(System_Action<int>_TypeInfo);
															System_Action<int>.ctor(__this_04,__this_00, (longlong) Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass25_0_<MakeCWorld>b__2__,null);
															if ((pWVar6 != null) && (Wardraft_Combat_CombatNetwork.add_LocalDied(pWVar6,__this_04), everyone != null)) {
																if (0 < (int)everyone.Length) {
																	uVar13 = 0;
																	uVar9 = everyone.Length & 0xffffffff;
																	__this_05 = extraout_x0;
																	do {
																		__this_05 = Wardraft_Dev_CombatSelfTest.MakeModel(__this_05,  pIVar12.klass,everyone[uVar13], everyone[uVar13] == actor,method);
																		uVar1 = (uint)everyone.Length;
																		uVar9 = (ulong)uVar1;
																		uVar13 = uVar13 + 1;
																	} while ((long)uVar13 < (long)(int)uVar1);
																}
																pMVar2 = Method_System_Collections_Generic_List<CombatSelfTest_CWorld>_Add__;
																__this_06 = this.cworlds;
																if (__this_06 != null) {
																	pIVar14 = pIVar12.klass;
																	pWVar10 = __this_06._items;
																	__this_06._version = __this_06._version + 1;
																	if (pWVar10 != null) {
																		uVar1 = __this_06._size;
																		if (uVar1 < (uint)pWVar10.Length) {
																			__this_06._size = uVar1 + 1;
																			pWVar10[(int)uVar1] = pIVar14;
																			func_0x026009b8(pWVar10.m_Items + (int)uVar1);
																		}
																		else {
																			System_Collections_Generic_List<object>.AddWithResize( __this_06,pIVar14, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																		}
																		return pIVar12.klass;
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

	private static Vector3 HitboxCenter(PlayerCombatState p, int index)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		System_String_o *pSVar3;
		UnityEngine_Collider_o *this;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Bounds_o UStack_40;
		int iStack_24;

		iStack_24 = index;
		if ((p != null) && (p.hitboxes != null)) {
			Wardraft_Combat_PlayerHitboxes.Sync(p.hitboxes);
			if (p.hitboxes != null) {
				pUVar2 = UnityEngine_Component.get_transform(p.hitboxes);
				pSVar3 = System_Int32.ToString((int)&iStack_24);
				pSVar3 = System_String.Concat("Hitboxes/HB_",pSVar3);
				if (pUVar2 != null) {
					pUVar2 = UnityEngine_Transform.Find(pUVar2,pSVar3);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
					if (bVar1) {
						if ((pUVar2 == null) || (this =  UnityEngine_Component.GetComponent<object>(pUVar2,  Method_UnityEngine_Component_GetComponent<Collider>__), this == null)) goto LAB_02906130;
						UnityEngine_Collider.get_bounds(&UStack_40,this);
					}
					else {
						pUVar2 = UnityEngine_Component.get_transform(p);
						if (pUVar2 == null) goto LAB_02906130;
						UVar4 = UnityEngine_Transform.get_position(pUVar2);
						UStack_40.m_Center.z = UVar4.z;
						UStack_40.m_Center.y = UVar4.y;
						UStack_40.m_Center.x = UVar4.x;
					}
					UVar4.y = UStack_40.m_Center.y;
					UVar4.x = UStack_40.m_Center.x;
					UVar4.z = UStack_40.m_Center.z;
					return UVar4;
				}
			}
		}
		LAB_02906130:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CombatSelfTest.<Shoot>d__27))]
	private IEnumerator Shoot(CombatSelfTest.CWorld w, int targetActor, int hitbox, GunData gun)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<Shoot>d__27_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].monitor = this;
		func_0x026009b8(&__this_00[2].monitor,this);
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(int *)&__this_00[1].field_0x10 = targetActor;
		*(int *)&__this_00[1].field_0x14 = hitbox;
		__this_00[2].klass = gun;
		func_0x026009b8(__this_00 + 2,gun);
		return __this_00;
	}

	[IteratorStateMachine(typeof(CombatSelfTest.<PartA>d__28))]
	private IEnumerator PartA()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<PartA>d__28_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private CombatSelfTest.IWorld MakeIWorld(string name, int actor, Vector3 origin)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Behaviour_o *__this_01;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		System_Func_T1__T2__TResult__o *__this_03;
		System_Collections_Generic_List_CombatSelfTest_IWorld__o *__this_04;
		Wardraft_Dev_CombatSelfTest_IWorld_o *item;
		Wardraft_Dev_CombatSelfTest_IWorld_array *pWVar8;
		long lVar9;
		void **ppvVar10;
		void *pvVar11;
		undefined8 *puVar12;
		Il2CppObject *obj;
		Wardraft_Network_Items_IItemTransport_o *transport;
		System_Reflection_FieldInfo_o *__this_05;
		undefined4 uStack_64;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c__DisplayClass34_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = this;
			func_0x026009b8(__this_00 + 1,this);
			pIVar3 = func_0x02600c80(Wardraft_Dev_CombatSelfTest_IWorld_TypeInfo);
			System_Object.ctor(pIVar3);
			if (pIVar3 != null) {
				pIVar3[1].klass = name;
				func_0x026009b8(pIVar3 + 1,name);
				*(float *)&pIVar3[1].monitor = origin.x;
				*(float *)((long)&pIVar3[1].monitor + 4) = origin.y;
				*(float *)&pIVar3[2].klass = origin.z;
				ppvVar10 = &__this_00[1].monitor;
				*ppvVar10 = pIVar3;
				func_0x026009b8(ppvVar10,pIVar3);
				pvVar11 = *ppvVar10;
				pSVar4 = System_String.Concat("__SpawnTest_",name);
				pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar5,pSVar4);
				if ((pUVar5 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUVar5), pvVar11 != (void *)0x0)) {
					puVar12 = (undefined8 *)((long)pvVar11 + 0x38);
					*puVar12 = pUVar6;
					func_0x026009b8(puVar12,pUVar6);
					if ((*ppvVar10 != (void *)0x0) && (pUVar6 = *(UnityEngine_Transform_o **)((long)*ppvVar10 + 0x38), pUVar6 != null)) {
						UnityEngine_Transform.set_position(pUVar6,origin);
						pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar5,"RightHand");
						if (pUVar5 != null) {
							pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
							if ((*ppvVar10 != (void *)0x0) && (pUVar6 != null)) {
								UnityEngine_Transform.SetParent(pUVar6,*(UnityEngine_Transform_o **)((long)*ppvVar10 + 0x38),false);
								pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
								if (pUVar6 != null) {
									UnityEngine_Transform.set_localPosition(pUVar6,(UnityEngine_Vector3_o)ZEXT812(0x3f99999a3e99999a));
									pvVar11 = *ppvVar10;
									pIVar3 = UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<HandGrabber>__);
									if (pvVar11 != (void *)0x0) {
										puVar12 = (undefined8 *)((long)pvVar11 + 0x40);
										*puVar12 = pIVar3;
										func_0x026009b8(puVar12,pIVar3);
										if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (*ppvVar10 != (void *)0x0) {
											obj = *(Il2CppObject **)((long)*ppvVar10 + 0x40);
											__this_05 = Wardraft_Dev_CombatSelfTest.HandNodeField;
											uStack_64 = 5;
											pIVar3 =  func_0x02600b74(UnityEngine_XR_XRNode_TypeInfo,&uStack_64);
											if (__this_05 != null) {
												System_Reflection_FieldInfo.SetValue(__this_05,obj,pIVar3);
												if ((*ppvVar10 != (void *)0x0) && (__this_01 = *(UnityEngine_Behaviour_o **)((long)*ppvVar10 + 0x40), __this_01 != null)) {
													UnityEngine_Behaviour.set_enabled(__this_01,false);
													if (this.iserver != null) {
														pvVar11 = *ppvVar10;
														pWVar7 = Wardraft_Dev_FakeItemServer.AddClient(this.iserver,actor);
														if (pvVar11 != (void *)0x0) {
															puVar12 = (undefined8 *)((long)pvVar11 + 0x28);
															*puVar12 = pWVar7;
															func_0x026009b8(puVar12,pWVar7);
															pvVar11 = *ppvVar10;
															if (pvVar11 != (void *)0x0) {
																transport = *(Wardraft_Network_Items_IItemTransport_o **) ((long)pvVar11 + 0x28);
																pSVar4 = System_String.Concat("Spawn-",name);
																__this_02 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
																Wardraft_Network_Items_ItemNetwork.ctor(__this_02,transport,pSVar4);
																if (__this_02 != null) {
																	(__this_02._WorldOrigin_k__BackingField).x = origin.x;
																	(__this_02._WorldOrigin_k__BackingField).y = origin.y;
																	(__this_02._WorldOrigin_k__BackingField).z = origin.z;
																	*(undefined8 *)((long)pvVar11 + 0x30) = __this_02;
																	func_0x026009b8((undefined8 *)((long)pvVar11 + 0x30),__this_02);
																	pvVar11 = *ppvVar10;
																	if ((pvVar11 != (void *)0x0) && (*(long *)((long)pvVar11 + 0x28) != 0)) {
																		*(undefined8 *)(*(long *)((long)pvVar11 + 0x28) + 0x20) = *(undefined8 *)((long)pvVar11 + 0x30);
																		func_0x026009b8();
																		if (*ppvVar10 != (void *)0x0) {
																			lVar9 = *(long *)((long)*ppvVar10 + 0x28);
																			__this_03 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
																			System_Func<int,_bool,_object>.ctor(__this_03,__this_00, (longlong) Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass34_0_<MakeIWorld>b__0__,null);
																			if (lVar9 != 0) {
																				puVar12 = (undefined8 *)(lVar9 + 0x30);
																				*puVar12 = __this_03;
																				func_0x026009b8(puVar12,__this_03);
																				pMVar2 = Method_System_Collections_Generic_List<CombatSelfTest_IWorld>_Add__;
																				__this_04 = this.iworlds;
																				if (__this_04 != null) {
																					item = *ppvVar10;
																					pWVar8 = __this_04._items;
																					__this_04._version = __this_04._version + 1;
																					if (pWVar8 !=  0x0) {
																						uVar1 = __this_04._size;
																						if (uVar1 < (uint)pWVar8.Length) {
																							__this_04._size = uVar1 + 1;
																							pWVar8[(int)uVar1] = item;
																							func_0x026009b8(pWVar8.m_Items + (int)uVar1);
																						}
																						else {
																							System_Collections_Generic_List<object>.AddWithResize( __this_04,item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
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

	private Transform Proxy(CombatSelfTest.IWorld viewer, int actor, bool left)
	{
		System_ValueTuple_object__int__bool__o key;
		System_ValueTuple_object__int__bool__o key_00;
		bool bVar1;
		Il2CppObject *pIVar2;
		Il2CppObject *arg0;
		System_String_o *name;
		UnityEngine_GameObject_o *__this_00;
		System_Predicate_object__o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_Generic_List_CombatSelfTest_IWorld__o *__this_02;
		undefined4 uStack_54;
		System_ValueTuple_object__int__bool__o SStack_50;
		UnityEngine_Transform_o *pUStack_38;

		SStack_50.Item1 = 0x0;
		SStack_50.Item2 = 0;
		SStack_50.Item3 = false;
		SStack_50._13_3_ = 0;
		pUStack_38 = 0x0;
		pIVar2 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c__DisplayClass35_0_TypeInfo);
		System_Object.ctor(pIVar2);
		if (pIVar2 == null) goto LAB_029069d8;
		*(int *)&pIVar2[1].klass = actor;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_50,viewer,actor,left,  Method_System_ValueTuple<CombatSelfTest_IWorld,_int,_bool>__ctor__);
		if (this.proxies == null) goto LAB_029069d8;
		key.Item2 = SStack_50.Item2;
		key.Item3 = SStack_50.Item3;
		key._13_3_ = SStack_50._13_3_;
		key.Item1 = SStack_50.Item1;
		bVar1 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(this.proxies,key, (Il2CppObject **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_TryGetValue__);
		pUVar3 = pUStack_38;
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (bVar1) goto LAB_029068ac;
		}
		else {
		LAB_029068ac:
			uStack_54 = *(undefined4 *)&pIVar2[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_54);
			name = System_String.Format("Proxy_{0}",arg0);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_38 = UnityEngine_GameObject.get_transform(__this_00), viewer == null)) || (pUStack_38 == null)) goto LAB_029069d8;
			UnityEngine_Transform.SetParent(pUStack_38,viewer.root,true);
			if (this.proxies == null) goto LAB_029069d8;
			key_00.Item2 = SStack_50.Item2;
			key_00.Item3 = SStack_50.Item3;
			key_00._13_3_ = SStack_50._13_3_;
			key_00.Item1 = SStack_50.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(this.proxies,key_00, pUStack_38,  Method_System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = this.iworlds;
		__this_01 =  func_0x02600c80(System_Predicate<CombatSelfTest_IWorld>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar2, (longlong)Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass35_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_029069d8:
			ThrowNullReferenceException();
		}
		pIVar2 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<CombatSelfTest_IWorld>_Find__);
		pUVar3 = 0x0;
		if (pIVar2 != null) {
			if (pIVar2[2].monitor == (void *)0x0) goto LAB_029069d8;
			pUVar3 = 0x0;
			if (*(char *)((long)pIVar2[2].monitor + 0x28) != '\0') {
				pUVar3 = pUStack_38;
			}
		}
		return pUVar3;
	}

	private void UpdateProxies()
	{
		bool bVar1;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Il2CppObject *pIVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar4;
		System_Collections_Generic_List_CombatSelfTest_IWorld__o *__this_02;
		Il2CppClass *pIVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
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
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.GetEnumerator(auStack_100, this.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_GetEnumerator__);
		uStack_c8 = auStack_100._8_8_;
		auStack_d0 = (undefined1  [8])auStack_100._0_8_;
		pIStack_b8 = pIStack_e8;
		pIStack_c0 = pIStack_f0;
		uStack_a8 = uStack_d8;
		pIStack_b0 = pIStack_e0;
		while( true ) {
			do {
				do {
					bVar1 = System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.MoveNext( auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_MoveNext__);
					if (!bVar1) {
						System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.Dispose(auStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_Dispose__);
						return;
					}
					__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<>c__DisplayClass36_0_TypeInfo);
					System_Object.ctor(__this_00);
					pIStack_f0 = pIStack_b0;
					auStack_100._8_8_ = pIStack_b8;
					auStack_100._0_8_ = pIStack_c0;
					__this_00[2].klass = pIStack_b0;
					__this_00[1].monitor = pIStack_b8;
					__this_00[1].klass = pIStack_c0;
					func_0x026009b8(__this_00 + 1,0);
					__this_02 = this.iworlds;
					__this_01 =  func_0x02600c80(System_Predicate<CombatSelfTest_IWorld>_TypeInfo);
					System_Predicate<object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_CombatSelfTest_<>c__DisplayClass36_0_<UpdateProxies>b__0__, 0x0);
					pIVar2 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<CombatSelfTest_IWorld>_Find__);
				} while (pIVar2 == null);
				pIVar5 = __this_00[2].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pIVar5,null);
			} while (bVar1);
			pIVar5 = __this_00[2].klass;
			pUVar3 = UnityEngine_Component.get_transform(pIVar2[4].klass);
			UVar12 = UnityEngine_Transform.get_position(pUVar3);
			pIVar4 = __this_00[1].klass;
			fVar8 = *(float *)((long)&pIVar2[1].monitor + 4);
			fVar7 = *(float *)&pIVar2[2].klass;
			fVar9 = *(float *)&pIVar2[1].monitor;
			fVar10 = *(float *)&(pIVar4._1).namespaze;
			fVar11 = *(float *)((long)&(pIVar4._1).namespaze + 4);
			fVar6 = *(float *)&(pIVar4._1).byval_arg.data;
			pUVar3 = UnityEngine_Component.get_transform(pIVar2[4].klass);
			rotation = UnityEngine_Transform.get_rotation(pUVar3);
			if (pIVar5 == null) break;
			position.x = (UVar12.x - fVar9) + fVar10;
			position.y = (UVar12.y - fVar8) + fVar11;
			position.z = (UVar12.z - fVar7) + fVar6;
			UnityEngine_Transform.SetPositionAndRotation(pIVar5,position,rotation);
		}
		ThrowNullReferenceException();
	}

	private static NetworkedGrabbable Same(CombatSelfTest.IWorld w, NetworkedGrabbable other)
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

	[IteratorStateMachine(typeof(CombatSelfTest.<PartB>d__38))]
	private IEnumerator PartB()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<PartB>d__38_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(CombatSelfTest.<PartC>d__39))]
	private IEnumerator PartC()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_CombatSelfTest_<PartC>d__39_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static void SetHeld(HandGrabber hand, IHandInteractable item)
	{
		System_Reflection_PropertyInfo_o *pSVar1;

		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Dev_CombatSelfTest.HeldProp;
		if (pSVar1 != null) {
			(*(pSVar1.klass.vtable)._28_SetValue.methodPtr) (pSVar1,hand,item,0,(pSVar1.klass.vtable)._28_SetValue.method);
			return;
		}
		ThrowNullReferenceException();
	}

	private static Vector3 Flat(Vector3 v)
	{
		UnityEngine_Vector3_o UVar1;

		UVar1.z = v.z;
		UVar1.x = v.x;
		UVar1.y = 0.0;
		return UVar1;
	}

	private void CheckAtSpawn(Player loco, string what)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		System_Collections_Generic_List_SpawnPoint__o *__this_00;
		Il2CppObject *pIVar3;
		System_String_o *what_00;
		MethodInfo *method_00;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		if (((loco != null) && (loco.headCollider != null)) && (pUVar2 = UnityEngine_Component.get_transform(loco.headCollider), pUVar2 != null)) {
			UVar7 = UnityEngine_Transform.get_position(pUVar2);
			if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar7.x,UVar7.y);
			}
			__this_00 = Wardraft_Combat_SpawnPoint.All;
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_c8,__this_00,  Method_System_Collections_Generic_List<SpawnPoint>_GetEnumerator__);
				SStack_b0._index = SStack_c8._index;
				SStack_b0._version = SStack_c8._version;
				SStack_b0._current = SStack_c8._current;
				fVar6 = 3.4028235e+38;
				while( true ) {
					bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_MoveNext__);
					pIVar3 = SStack_b0._current;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<SpawnPoint>_Dispose__);
						SStack_c8._list._0_4_ = fVar6;
						pIVar3 = func_0x02600b74(float_TypeInfo,&SStack_c8);
						method_00 = 0x0;
						what_00 = System_String.Format("{0} ({1:F2} m)",what,pIVar3);
						Wardraft_Dev_CombatSelfTest.Check(this,fVar6 < 0.6,what_00,method_00);
						return;
					}
					if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pIVar3 == null) break;
					pUVar2 = UnityEngine_Component.get_transform(pIVar3);
					UVar8 = UnityEngine_Transform.get_position(pUVar2);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar4 = UVar7.x - UVar8.x;
					fVar5 = UVar7.z - UVar8.z;
					fVar4 = SQRT(fVar5 * fVar5 + fVar4 * fVar4 + 0.0);
					if (fVar4 <= fVar6) {
						fVar6 = fVar4;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void CheckSpawnGun(LocalPlayerLife life, Player loco)
	{
		Wardraft_Dev_CombatSelfTest_o *pWVar1;
		bool bVar2;
		int layerMask;
		Il2CppObject *pIVar3;
		Il2CppObject *arg1;
		System_String_o *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *__this_00;
		System_Object_array *args;
		long lVar6;
		undefined8 uVar7;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar8;
		Wardraft_Interaction_Grabbable_o *pWVar9;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Weapons_Magazine_o *x_00;
		Wardraft_Weapons_Gun_o *pWVar10;
		char cVar11;
		float fVar12;
		undefined8 in_d1;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar20;
		float fStack_104;
		float fStack_100;
		float fStack_dc;
		float fStack_d8;
		undefined1 auStack_d4 [4];
		UnityEngine_RaycastHit_o UStack_d0;
		System_Nullable_int__o SStack_58;

		uVar13 = (undefined4)((ulong)in_d1 >> 0x20);
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		if (life == null) goto LAB_029076bc;
		x = life._LastSpawnGun_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			bVar2 = false;
			pSVar4 = "spawn gun exists";
			goto LAB_02907688;
		}
		if ((((x == null) || (x._Gun_k__BackingField == null)) || (pWVar10 = x._Gun_k__BackingField.gun, pWVar10 == null)) || (pWVar10.magazineWell == null)) goto LAB_029076bc;
		x_00 = pWVar10.magazineWell._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		pSVar4 = "spawn gun: one full mag inserted ({0}/{1}) + chambered";
		if (bVar2) {
			if (x_00 == null) goto LAB_029076bc;
			if (x_00._Rounds_k__BackingField == x_00.capacity) {
				cVar11 = pWVar10._HasRoundChambered_k__BackingField;
			}
			else {
				cVar11 = '\0';
			}
		LAB_029070fc:
			SStack_58.hasValue = false;
			SStack_58._1_3_ = 0;
			SStack_58.value = 0;
			System_Nullable<int>.ctor(&SStack_58,x_00._Rounds_k__BackingField, Method_System_Nullable<int>__ctor__);
			bVar2 = false;
		}
		else {
			cVar11 = '\0';
			if (x_00 != null) goto LAB_029070fc;
			SStack_58.hasValue = false;
			SStack_58._1_3_ = 0;
			SStack_58.value = 0;
			bVar2 = true;
		}
		pIVar3 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_58);
		if (bVar2) {
			SStack_58.hasValue = false;
			SStack_58._1_3_ = 0;
			SStack_58.value = 0;
		}
		else {
			SStack_58.hasValue = false;
			SStack_58._1_3_ = 0;
			SStack_58.value = 0;
			System_Nullable<int>.ctor(&SStack_58,x_00.capacity,Method_System_Nullable<int>__ctor__);
		}
		arg1 = func_0x02600b74(System_Nullable<int>_TypeInfo,&SStack_58);
		method_00 = 0x0;
		pSVar4 = System_String.Format(pSVar4,pIVar3,arg1);
		if (((this == null) || (Wardraft_Dev_CombatSelfTest.Check(this,cVar11 != '\0',pSVar4,method_00), loco == null)) || (loco.headCollider == null)) goto LAB_029076bc;
		pUVar5 = UnityEngine_Component.get_transform(loco.headCollider);
		__this_00 = UnityEngine_Component.get_transform(x);
		if (__this_00 == null) goto LAB_029076bc;
		UVar17 = UnityEngine_Transform.get_position(__this_00);
		if (pUVar5 == null) goto LAB_029076bc;
		UVar18 = UnityEngine_Transform.get_position(pUVar5);
		if ((Wardraft_Dev_CombatSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar19 = UnityEngine_Transform.get_forward(pUVar5);
		fVar14 = UVar19.z;
		fStack_100 = UVar19.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar12 = SQRT(fVar14 * fVar14 + fStack_100 * fStack_100 + 0.0);
		if (fVar12 <= 1e-05) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_100 = (pUVar8.zeroVector).x;
			fStack_104 = (pUVar8.zeroVector).y;
			fVar14 = (pUVar8.zeroVector).z;
		}
		else {
			fStack_100 = fStack_100 / fVar12;
			fStack_104 = 0.0 / fVar12;
			fVar14 = fVar14 / fVar12;
		}
		pUVar5 = UnityEngine_Component.get_transform(x);
		if (pUVar5 == null) goto LAB_029076bc;
		UVar19 = UnityEngine_Transform.get_position(pUVar5);
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar16 = (pUVar8.upVector).x;
		fVar15 = (pUVar8.upVector).y;
		fVar12 = (pUVar8.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar20 = pUVar8.downVector;
		if ((Wardraft_Interaction_ItemPlacement_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		layerMask = Wardraft_Interaction_ItemPlacement.get_WorldMask();
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		method = 0x0;
		origin.y = UVar19.y + fVar15 * 0.1;
		origin.x = UVar19.x + fVar16 * 0.1;
		origin.z = UVar19.z + fVar12 * 0.1;
		bVar2 = UnityEngine_Physics.Raycast(origin,UVar20,&UStack_d0,3.0,layerMask,1);
		if (bVar2) {
			pUVar5 = UnityEngine_Component.get_transform(x);
			if (pUVar5 == null) goto LAB_029076bc;
			UVar19 = UnityEngine_Transform.get_position(pUVar5);
			UVar20 = UnityEngine_RaycastHit.get_point(&UStack_d0);
			fVar12 = UVar19.y - UVar20.y;
			if (fVar12 <= 0.0) {
				fVar12 = 0.0;
			}
		}
		else {
			fVar12 = 99.0;
		}
		pWVar9 = x._Grabbable_k__BackingField;
		if (pWVar9 == null) goto LAB_029076bc;
		fVar15 = UVar17.y - UVar18.y;
		pWVar1 = this;
		if (pWVar9._IsStowed_k__BackingField != false) {
			pWVar1 = 0x0;
		}
		fVar14 = (UVar17.z - UVar18.z) * fVar14 + (UVar17.x - UVar18.x) * fStack_100 + fStack_104 * 0.0;
		if (pWVar9._IsStowed_k__BackingField == false) {
			if (pWVar9.holdStill == false) {
		LAB_029074e0:
				bVar2 = false;
			}
			else {
				this = pWVar1;
				if (-0.2 <= fVar15) {
					bVar2 = false;
				}
				else if (fVar14 <= 0.15) {
					bVar2 = false;
				}
				else {
					if (1.0 <= fVar14) goto LAB_029074e0;
					bVar2 = fVar12 < 0.05;
				}
			}
		}
		else {
			bVar2 = true;
		}
		args = func_0x02600adc(object___TypeInfo,4);
		if (x._Grabbable_k__BackingField != null) {
			auStack_d4[0] = x._Grabbable_k__BackingField._IsStowed_k__BackingField;
			pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_d4);
			if (args != null) {
				if ((pIVar3 != null) && (lVar6 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_029076c4:
					uVar7 = func_0x02600cac();
					FUN_02600b5c(uVar7,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar3;
					func_0x026009b8(args.m_Items,pIVar3);
					SStack_58._0_4_ = fVar14;
					pIVar3 = func_0x02600b74(float_TypeInfo,&SStack_58);
					if ((pIVar3 != null) && (lVar6 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029076c4;
					if (1 < (uint)args.Length) {
						args[1] = pIVar3;
						func_0x026009b8(args.m_Items + 1,pIVar3);
						fStack_d8 = -fVar15;
						pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_d8);
						if ((pIVar3 != null) && (lVar6 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029076c4;
						if (2 < (uint)args.Length) {
							args[2] = pIVar3;
							func_0x026009b8(args.m_Items + 2,pIVar3);
							fStack_dc = fVar12 * 100.0;
							pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_dc);
							if ((pIVar3 != null) && (lVar6 = func_0x02600b70(pIVar3,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_029076c4;
							if (3 < (uint)args.Length) {
								args[3] = pIVar3;
								func_0x026009b8(args.m_Items + 3,pIVar3);
								pSVar4 = System_String.Format("spawn gun on the back slot ({0}) or on the ground in front ({1:F2} m ahead, {2:F2} m below eyes, {3:F1} cm above the surface)",args);
								if (this != null) {
		LAB_02907688:
									Wardraft_Dev_CombatSelfTest.Check(this,bVar2,pSVar4,method);
									return;
								}
								goto LAB_029076bc;
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_029076bc:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_CombatSelfTest_CWorld__o *__this_00;
		System_Collections_Generic_List_CombatSelfTest_IWorld__o *__this_01;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_02;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<CombatSelfTest_CWorld>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<CombatSelfTest_CWorld>__ctor__);
		this.cworlds = __this_00;
		func_0x026009b8(&this.cworlds,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<CombatSelfTest_IWorld>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<CombatSelfTest_IWorld>__ctor__);
		this.iworlds = __this_01;
		func_0x026009b8(&this.iworlds,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>_TypeInfo);
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<ValueTuple<CombatSelfTest_IWorld,_int,_bool>,_Transform>__ctor__);
		this.proxies = __this_02;
		func_0x026009b8(&this.proxies,__this_02);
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
		Wardraft_Dev_CombatSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_CombatSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_CombatSelfTest_TypeInfo.static_fields;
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
	internal static Transform <MakeModel>g__Target|24_0(string n, Vector3 local, ref CombatSelfTest.<>c__DisplayClass24_0 )
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o value;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,param_4);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_5 != 0) && (__this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,*(UnityEngine_Transform_o **)(*param_5 + 0x38),false);
				if ((param_5[1] != null) && (__this_01 = UnityEngine_GameObject.get_transform(param_5[1]), __this_01 != null)) {
					UVar1 = UnityEngine_Transform.get_position(__this_01);
					value.x = param_1 + UVar1.x;
					value.y = param_2 + UVar1.y;
					value.z = param_3 + UVar1.z;
					UnityEngine_Transform.set_position(__this_00,value);
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static Collider <PartC>g__MakePart|39_2(PrimitiveType type, string partName, Vector3 local, float size, HitZone zone, int bone, ref CombatSelfTest.<>c__DisplayClass39_1 )
	{
		MethodInfo *pMVar1;
		int value;
		UnityEngine_Object_o *this;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *parent;
		UnityEngine_Object_o *obj;
		Wardraft_Combat_Hitbox_o *__this_00;
		System_Type_o *pSVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		long lVar5;
		System_RuntimeTypeHandle_o handle;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;

		this =  UnityEngine_GameObject.CreatePrimitive(param_5);
		if (this != null) {
			UnityEngine_Object.set_name(this,param_6);
			pUVar2 = UnityEngine_GameObject.get_transform(this);
			if ((*param_9 != null) && (parent = UnityEngine_GameObject.get_transform(*param_9), pUVar2 != null)) {
				UnityEngine_Transform.SetParent(pUVar2,parent,false);
				pUVar2 = UnityEngine_GameObject.get_transform(this);
				if (pUVar2 != null) {
					value_00.y = (float)param_2;
					value_00.x = (float)param_1;
					value_00.z = param_3;
					UnityEngine_Transform.set_localPosition(pUVar2,value_00);
					pUVar2 = UnityEngine_GameObject.get_transform(this);
					if (pUVar2 != null) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						value_01.z = (pUVar4.oneVector).z * param_4;
						value_01.y = (pUVar4.oneVector).y * param_4;
						value_01.x = (pUVar4.oneVector).x * param_4;
						UnityEngine_Transform.set_localScale(pUVar2,value_01);
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						value = Wardraft_Combat_Hitbox.get_Layer();
						UnityEngine_GameObject.set_layer(this,value);
						obj =  UnityEngine_GameObject.GetComponent<object>(this,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						UnityEngine_Object.Destroy(obj);
						__this_00 =  UnityEngine_GameObject.AddComponent<object>(this,  Method_UnityEngine_GameObject_AddComponent<Hitbox>__);
						if (__this_00 != null) {
							Wardraft_Combat_Hitbox.Setup(__this_00,param_9[1],param_7,param_8);
							pMVar1 = Method_UnityEngine_GameObject_GetComponent<Collider>__;
							lVar5 = *(long *)(Method_UnityEngine_GameObject_GetComponent<Collider>__ + 0x38);
							if (lVar5 == 0) {
								func_0x02600a0c(&System_Type_TypeInfo);
								lVar5 = *(long *)(pMVar1 + 0x38);
								if (lVar5 == 0) {
									func_0x025e3510(pMVar1);
									lVar5 = *(long *)(pMVar1 + 0x38);
								}
							}
							handle.value = *(longlong *)(lVar5 + 8);
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar3 = System_Type.GetTypeFromHandle(handle);
							FUN_0546355c(this,pSVar3,&stack0xffffffffffffffd8,0);
							return 0;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

