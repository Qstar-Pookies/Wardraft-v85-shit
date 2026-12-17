// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class KillLatencySelfTest.W // TypeDefIndex: 1171
{
	// Fields
	public string name; // 0x10
	public Vector3 origin; // 0x18
	public FakeCombatServer.Client client; // 0x28
	public CombatNetwork core; // 0x30
	public Transform root; // 0x38
	public readonly Dictionary<int, PlayerCombatState> models; // 0x40
	public int kills; // 0x48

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
[CompilerGenerated]
[Serializable]
private sealed class KillLatencySelfTest.<>c // TypeDefIndex: 1172
{
	// Fields
	public static readonly KillLatencySelfTest.<>c <>9; // 0x0
	public static Func<int, GunData> <>9__26_2; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KillLatencySelfTest___c_o *this;
		Wardraft_Dev_KillLatencySelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_KillLatencySelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_KillLatencySelfTest_<>c_TypeInfo.static_fields;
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

	internal GunData <MakeWorld>b__26_2(int _)
	{
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KillLatencySelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 1173
{
	// Fields
	public KillLatencySelfTest.W w; // 0x10
	public GameObject go; // 0x18
	public KillLatencySelfTest <>4__this; // 0x20
	public string key; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Transform <MakeModel>g__Target|0(string n, Vector3 local)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o value;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,n);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			if ((this.w != null) && (__this_01 != null)) {
				UnityEngine_Transform.SetParent(__this_01,this.w.root,false);
				if ((this.go != null) && (__this_02 = UnityEngine_GameObject.get_transform(this.go), __this_02 != null)) {
					UVar1 = UnityEngine_Transform.get_position(__this_02);
					value.x = local.x + UVar1.x;
					value.y = local.y + UVar1.y;
					value.z = local.z + UVar1.z;
					UnityEngine_Transform.set_position(__this_01,value);
					return __this_01;
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal void <MakeModel>b__1(PlayerCombatState p, bool alive)
	{
		bool bVar1;
		int item1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar2;
		System_String_o *key;
		float item2;
		System_ValueTuple_int__float__o SStack_28;

		if (alive) {
			return;
		}
		if ((this.__4__this != null) && (pSVar2 = this.__4__this.deadSeen, pSVar2 != null)) {
			bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<int,_float>>.ContainsKey(pSVar2,this.key,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_ContainsKey__);
			if (bVar1) {
				return;
			}
			if (this.__4__this != null) {
				pSVar2 = this.__4__this.deadSeen;
				key = this.key;
				item1 = UnityEngine_Time.get_frameCount();
				item2 = UnityEngine_Time.get_time();
				SStack_28.Item1 = 0;
				SStack_28.Item2 = 0.0;
				System_ValueTuple<int,_float>.ctor(&SStack_28,item1,item2, Method_System_ValueTuple<int,_float>__ctor__);
				if (pSVar2 != null) {
					System_Collections_Generic_Dictionary<object,_ValueTuple<int,_float>>.set_Item(pSVar2,key,SStack_28,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_set_Item__);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KillLatencySelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 1174
{
	// Fields
	public KillLatencySelfTest.W w; // 0x10
	public KillLatencySelfTest <>4__this; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <MakeWorld>b__0(int v, bool h)
	{
		Wardraft_Dev_KillLatencySelfTest_W_o *pWVar1;

		pWVar1 = this.w;
		if (pWVar1 != null) {
			pWVar1.kills = pWVar1.kills + 1;
			return;
		}
		ThrowNullReferenceException(this,v,h);
	}

	internal void <MakeWorld>b__1(HitZone z, Gun g)
	{
		int iVar1;
		Wardraft_Dev_KillLatencySelfTest_o *pWVar2;
		float fVar3;

		pWVar2 = this.__4__this;
		if (pWVar2 != null) {
			if (pWVar2.hitFrame < 0) {
				iVar1 = UnityEngine_Time.get_frameCount();
				pWVar2.hitFrame = iVar1;
				pWVar2 = this.__4__this;
				fVar3 = UnityEngine_Time.get_time();
				if (pWVar2 == null) goto LAB_02a1ad94;
				pWVar2.hitTime = fVar3;
			}
			return;
		}
		LAB_02a1ad94:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KillLatencySelfTest.<>c__DisplayClass34_0 // TypeDefIndex: 1175
{
	// Fields
	public int secondFrame; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(HitZone z, Gun g)
	{
		int iVar1;

		iVar1 = UnityEngine_Time.get_frameCount();
		this.secondFrame = iVar1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KillLatencySelfTest.<Respawn>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1176
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KillLatencySelfTest.W b; // 0x20
	public KillLatencySelfTest <>4__this; // 0x28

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
		Wardraft_Dev_KillLatencySelfTest_o *pWVar1;
		bool bVar2;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Il2CppObject *__this_01;
		int iVar3;
		float fVar4;

		bVar2 = false;
		if (this.__1__state == 1) {
			iVar3 = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			pWVar1 = this.__4__this;
			this.__1__state = -1;
			fVar4 = pWVar1.OneWay;
			__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(__this_01,fVar4 + fVar4 + 0.2);
			this.__2__current = __this_01;
			func_0x026009b8(&this.__2__current,__this_01);
			iVar3 = 1;
			bVar2 = true;
		}
		this.__1__state = iVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KillLatencySelfTest_<Respawn>d__33_System_Collections_IEnumerator_Reset__);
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
private sealed class KillLatencySelfTest.<Test>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1177
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KillLatencySelfTest <>4__this; // 0x20
	private KillLatencySelfTest.<>c__DisplayClass34_0 <>8__1; // 0x28
	private bool <predictWas>5__2; // 0x30
	private bool <effectsWas>5__3; // 0x31
	private GunData <glock>5__4; // 0x38
	private KillLatencySelfTest.W <A>5__5; // 0x40
	private KillLatencySelfTest.W <B>5__6; // 0x48
	private KillLatencySelfTest.W <C>5__7; // 0x50
	private PlayerCombatState <bOnA>5__8; // 0x58
	private PlayerCombatState <bOnC>5__9; // 0x60
	private float <beforeA>5__10; // 0x68
	private float <beforeC>5__11; // 0x6C
	private int <killsA>5__12; // 0x70
	private int <confC0>5__13; // 0x74
	private float <confWait>5__14; // 0x78
	private float <afterC>5__15; // 0x7C
	private float <corpseAge0>5__16; // 0x80
	private Action<HitZone, Gun> <grab>5__17; // 0x88
	private int <cancelA>5__18; // 0x90
	private int <cancelC>5__19; // 0x94
	private int <refA0>5__20; // 0x98
	private float[] <grenadeA>5__21; // 0xA0
	private float[] <grenadeC>5__22; // 0xA8
	private int <pd6>5__23; // 0xB0
	private int <ref6>5__24; // 0xB4
	private int <roll6>5__25; // 0xB8
	private int <pass>5__26; // 0xBC
	private float <t0>5__27; // 0xC0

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
		System_String_o **ppSVar1;
		int iVar2;
		uint uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Dev_FakeCombatServer_o *__this_00;
		System_Int32_array *everyone;
		System_Action_T1__T2__o *__this_01;
		Wardraft_Dev_KillLatencySelfTest_o *__this_02;
		Wardraft_Dev_KillLatencySelfTest_o *__this_03;
		Wardraft_Dev_KillLatencySelfTest_o *__this_04;
		Wardraft_Dev_KillLatencySelfTest_o *extraout_x0;
		Wardraft_Dev_KillLatencySelfTest_o *__this_05;
		Il2CppObject *pIVar7;
		Wardraft_Dev_KillLatencySelfTest_o *__this_06;
		Wardraft_Dev_KillLatencySelfTest_o *__this_07;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *pSVar8;
		UnityEngine_Component_o *__this_08;
		UnityEngine_Transform_o *__this_09;
		System_Collections_IEnumerator_o *pSVar9;
		System_String_o *pSVar10;
		Il2CppObject *pIVar11;
		Il2CppObject *arg2;
		System_Object_array *pSVar12;
		long lVar13;
		System_String_o *pSVar14;
		Wardraft_Dev_KillLatencySelfTest_c *pWVar15;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		Wardraft_Dev_KillLatencySelfTest_W_o *pWVar17;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		System_String_o *in_x2;
		MethodInfo *in_x3;
		MethodInfo *pMVar18;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		Wardraft_Dev_KillLatencySelfTest_StaticFields *pWVar19;
		Wardraft_Combat_ExplosionSystem_StaticFields *pWVar20;
		Wardraft_Combat_PlayerHitboxes_o *pWVar21;
		UnityEngine_Vector3_StaticFields *pUVar22;
		Wardraft_Combat_PlayerCombatState_o *pWVar23;
		System_Single_array *pSVar24;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar25;
		System_Collections_Generic_List_KillLatencySelfTest_W__o *pSVar26;
		Wardraft_Combat_CombatNetwork_o *pWVar27;
		Il2CppClass *core;
		UnityEngine_Object_o *pUVar28;
		Wardraft_Dev_KillLatencySelfTest_o *__this_10;
		byte bVar29;
		Wardraft_Dev_KillLatencySelfTest___c__DisplayClass34_0_o *pWVar30;
		System_Action_HitZone__Gun__o **ppSVar31;
		Wardraft_Combat_CorpseView_o *pWVar32;
		System_Text_StringBuilder_o *pSVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o position;
		undefined1 auVar39 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		float fStack_c8;
		float fStack_c4;
		float fStack_c0;
		float fStack_bc;
		float fStack_b8;
		float fStack_b4;
		float fStack_b0;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;

		auVar39._8_8_ = method;
		auVar39._0_8_ = this;
		pMVar18 = auVar39._8_8_;
		__this_05 = auVar39._0_8_;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		if (0x19 < (uint)this.__1__state) {
			return false;
		}
		__this_10 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar30 =  func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass34_0_TypeInfo);
			System_Object.ctor(pWVar30);
			this.__8__1 = pWVar30;
			func_0x026009b8(&this.__8__1,pWVar30);
			if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar19 = Wardraft_Dev_KillLatencySelfTest_TypeInfo.static_fields;
			pWVar19._Running_k__BackingField = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar19 = Wardraft_Dev_KillLatencySelfTest_TypeInfo.static_fields;
			}
			pWVar25 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			pWVar19.keepSanity = pWVar25.HitSanityChecks;
			pWVar25.HitSanityChecks = false;
			if (__this_10 != null) {
				__this_10.failures = 0;
				this._predictWas_5__2 = pWVar25.PredictKills;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar20 = Wardraft_Combat_ExplosionSystem_TypeInfo.static_fields;
				this._effectsWas_5__3 = pWVar20.Effects;
				pWVar20.Effects = false;
				SStack_e0._list._0_4_ = __this_10.OneWay * 1000.0;
				pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_e0);
				fStack_a4 = __this_10.OneWay * 2000.0;
				pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_a4);
				pSVar10 = System_String.Format("=== Kill latency self-test ({0:F0} ms per leg = {1:F0} ms per message) ===\n",pIVar7,pIVar11);
				pSVar33 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar33,pSVar10);
				__this_10.report = pSVar33;
				func_0x026009b8(&__this_10.report,pSVar33);
				this._glock_5__4 = 0x0;
				func_0x026009b8(&this._glock_5__4,0);
				__this_00 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
				Wardraft_Dev_FakeCombatServer.ctor(__this_00);
				if (__this_00 != null) {
					__this_00.OneWayLatency = __this_10.OneWay;
					__this_10.server = __this_00;
					func_0x026009b8(&__this_10.server,__this_00);
					everyone = func_0x02600adc(int___TypeInfo,3);
					System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(everyone, _Field_<PrivateImplementationDetails>_4636993D3E1DA4E9D6B8F87B79E8F7C6D018580D52661950EABC3845C5897A4D);
					UVar38.z = 5000.0;
					UVar38.x = 5000.0;
					UVar38.y = 300.0;
					pWVar17 = Wardraft_Dev_KillLatencySelfTest.MakeWorld(__this_10,"A",1,UVar38,everyone,in_x4);
					this._A_5__5 = pWVar17;
					func_0x026009b8();
					origin.z = 5000.0;
					origin.x = 5100.0;
					origin.y = 300.0;
					pWVar17 = Wardraft_Dev_KillLatencySelfTest.MakeWorld(__this_10,"B",2,origin,everyone,in_x4);
					this._B_5__6 = pWVar17;
					func_0x026009b8();
					origin_00.z = 5000.0;
					origin_00.x = 5200.0;
					origin_00.y = 300.0;
					pWVar17 = Wardraft_Dev_KillLatencySelfTest.MakeWorld(__this_10,"C",3,origin_00,everyone,in_x4);
					this._C_5__7 = pWVar17;
					func_0x026009b8();
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,0.5);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					this.__1__state = 1;
					return true;
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((this._A_5__5 != null) && (pSVar8 = this._A_5__5.models, pSVar8 != null)) {
				pWVar23 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar8,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
				this._bOnA_5__8 = pWVar23;
				func_0x026009b8(&this._bOnA_5__8,pWVar23);
				if ((this._C_5__7 != null) && (pSVar8 = this._C_5__7.models, pSVar8 != null)) {
					pWVar23 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar8,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
					this._bOnC_5__9 = pWVar23;
					func_0x026009b8();
					if ((__this_10 != null) && (__this_10.report != null)) {
						System_Text_StringBuilder.AppendLine(__this_10.report,"1. BEFORE (prediction off, the old behaviour): headshot");
						pMVar18 = extraout_x1_03;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar18 = extraout_x1_04;
						}
						Wardraft_Combat_CombatNetwork.PredictKills = false;
						Wardraft_Dev_KillLatencySelfTest.Reset(__this_10,pMVar18);
						pMVar18 = 0x2;
						Wardraft_Dev_KillLatencySelfTest.Fire(__this_07,this._A_5__5,2,0,this._glock_5__4,in_x5);
						pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"A2",3.0,pMVar18);
						this.__2__current = pSVar9;
						func_0x026009b8(&this.__2__current,pSVar9);
						this.__1__state = 2;
						return true;
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if (__this_10 != null) {
				pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"C2",1.0,in_x2);
				this.__2__current = pSVar9;
				func_0x026009b8(&this.__2__current,pSVar9);
				iVar6 = 3;
				goto code_r0x02a1d91c;
			}
			break;
		case 3:
			this.__1__state = -1;
			if (__this_10 == null) break;
			fVar34 = Wardraft_Dev_KillLatencySelfTest.Ms(__this_10,"A2",__this_10.hitTime,in_x2);
			this._beforeA_5__10 = fVar34;
			fVar34 = Wardraft_Dev_KillLatencySelfTest.Ms(__this_10,"C2",__this_10.hitTime,in_x2);
			this._beforeC_5__11 = fVar34;
			fVar34 = (float)Wardraft_Dev_KillLatencySelfTest.Frames(__this_10,"A2",in_x2);
			if ((this._B_5__6 == null) || (pWVar27 = this._B_5__6.core, pWVar27 == null)) break;
			if (pWVar27._LocalDead_k__BackingField == false) {
		code_r0x02a1c6e0:
				bVar5 = false;
			}
			else {
				if (this._bOnA_5__8 == null) break;
				if (this._bOnA_5__8._IsDead_k__BackingField == false) goto code_r0x02a1c6e0;
				if (this._bOnC_5__9 == null) break;
				bVar5 = this._bOnC_5__9._IsDead_k__BackingField != false;
			}
			SStack_e0._list._0_4_ = (float)pWVar27._LocalHealth_k__BackingField;
			pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			pSVar10 = System_String.Format("B dies (victim's own machine decides), HP {0}",pIVar7);
			Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,in_x3);
			fVar35 = this._beforeA_5__10;
			fVar36 = __this_10.OneWay;
			fStack_a4 = fVar35;
			pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_a4);
			fStack_a8 = fVar34;
			pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			pMVar18 = 0x0;
			pSVar10 = System_String.Format("shooter saw the death {0:F0} ms / {1} frames after the hit (2 messages: hit + victim's answer)",pIVar7,pIVar11);
			Wardraft_Dev_KillLatencySelfTest.Check(__this_10,fVar36 * 4000.0 * 0.9 <= fVar35,pSVar10,pMVar18);
			fStack_ac = this._beforeC_5__11;
			pSVar33 = __this_10.report;
			pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_ac);
			pSVar10 = System_String.Format("  (third player saw it {0:F0} ms after the hit)",pIVar7);
			if (pSVar33 != null) {
				pMVar18 = 0x0;
				System_Text_StringBuilder.AppendLine(pSVar33,pSVar10);
				pSVar9 = Wardraft_Dev_KillLatencySelfTest.Respawn(__this_10,this._B_5__6,pMVar18);
				this.__2__current = pSVar9;
				func_0x026009b8(&this.__2__current,pSVar9);
				iVar6 = 4;
				goto code_r0x02a1d91c;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((__this_10 != null) && (__this_10.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_10.report,"2. AFTER (prediction on): headshot");
				pMVar18 = extraout_x1;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_00;
				}
				Wardraft_Combat_CombatNetwork.PredictKills = true;
				Wardraft_Dev_KillLatencySelfTest.Reset(__this_10,pMVar18);
				pWVar17 = this._A_5__5;
				if (pWVar17 != null) {
					this._killsA_5__12 = pWVar17.kills;
					if (this._bOnC_5__9 != null) {
						pMVar18 = 0x2;
						this._confC0_5__13 = this._bOnC_5__9._PredictionsConfirmed_k__BackingField;
						Wardraft_Dev_KillLatencySelfTest.Fire(__this_03,pWVar17,2,0,this._glock_5__4,in_x5);
						pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"A2",1.0,pMVar18);
						this.__2__current = pSVar9;
						func_0x026009b8(&this.__2__current,pSVar9);
						iVar6 = 5;
						goto code_r0x02a1d91c;
					}
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if (__this_10 == null) break;
			iVar6 = Wardraft_Dev_KillLatencySelfTest.Frames(__this_10,"A2",in_x2);
			if (iVar6 == 0) {
				pWVar23 = this._bOnA_5__8;
				if (pWVar23 == null) break;
				if (pWVar23._IsDead_k__BackingField == false) goto code_r0x02a1bf58;
				pWVar32 = pWVar23.corpse;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x2 = 0x0;
				bVar5 = UnityEngine_Object.op_Inequality(pWVar32,null);
				if (bVar5) {
					if ((this._bOnA_5__8 == null) || (pWVar32 = this._bOnA_5__8.corpse, pWVar32 == null)) break;
					bVar5 = pWVar32.active != false;
				}
				else {
					bVar5 = false;
				}
			}
			else {
		code_r0x02a1bf58:
				bVar5 = false;
			}
			SStack_e0._list._0_4_ = (float)Wardraft_Dev_KillLatencySelfTest.Frames(__this_10,"A2",in_x2);
			pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			fStack_a4 = Wardraft_Dev_KillLatencySelfTest.Ms(__this_10,"A2",__this_10.hitTime,in_x2);
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_a4);
			pMVar18 = 0x0;
			pSVar10 = System_String.Format("shooter: death shows on the SAME frame as the killing hit ({0} frames, {1:F0} ms; corpse showing, model hidden)",pIVar7,pIVar11);
			if (__this_10 == null) break;
			Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,pMVar18);
			if ((this._bOnA_5__8 == null) || (pWVar21 = this._bOnA_5__8.hitboxes, pWVar21 == null)) break;
			Wardraft_Dev_KillLatencySelfTest.Check(__this_10,pWVar21._Enabled_k__BackingField == false,"shooter: B's hitboxes off at once",pMVar18);
			if (this._A_5__5 == null) break;
			fStack_a8 = (float)(this._A_5__5.kills - this._killsA_5__12);
			bVar5 = fStack_a8 == 0.0;
			pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			in_x2 = System_String.Format("no kill sound / card before the victim confirms ({0})",pIVar7);
			Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,in_x2,pMVar18);
			fVar34 = UnityEngine_Time.get_time();
			this._confWait_5__14 = fVar34 + 1.5;
			goto code_r0x02a1c0ec;
		case 6:
			this.__1__state = -1;
		code_r0x02a1c0ec:
			pWVar17 = this._A_5__5;
			if (pWVar17 == null) break;
			if (pWVar17.kills == this._killsA_5__12) {
				fVar34 = UnityEngine_Time.get_time();
				if (fVar34 < this._confWait_5__14) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar6 = 6;
					goto code_r0x02a1d91c;
				}
				pWVar17 = this._A_5__5;
				if (pWVar17 == null) break;
			}
			iVar6 = pWVar17.kills;
			iVar2 = this._killsA_5__12;
			SStack_e0._list._0_4_ = (float)(iVar6 - iVar2);
			pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
			if (__this_10 != null) {
				fStack_a4 = Wardraft_Dev_KillLatencySelfTest.Ms(__this_10,"A2",__this_10.hitTime,in_x2);
				pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_a4);
				pMVar18 = 0x0;
				pSVar10 = System_String.Format("kill sound / card on the victim's confirmation ({0}, {1:F0} ms after the hit)",pIVar7,pIVar11);
				Wardraft_Dev_KillLatencySelfTest.Check(__this_10,iVar6 == iVar2 + 1,pSVar10,pMVar18);
				if ((this._B_5__6 != null) && (pWVar27 = this._B_5__6.core, pWVar27 != null)) {
					if (pWVar27._LocalDead_k__BackingField == false) {
						bVar5 = true;
					}
					else {
						bVar5 = pWVar27._LocalHealth_k__BackingField == 0;
					}
					pSVar10 = "victim untouched by the prediction itself";
					Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"victim untouched by the prediction itself",pMVar18);
					pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"C2",2.0,pSVar10);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar6 = 7;
		code_r0x02a1d91c:
					this.__1__state = iVar6;
					return true;
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (__this_10 != null) {
				fVar34 = Wardraft_Dev_KillLatencySelfTest.Ms(__this_10,"C2",__this_10.hitTime,in_x2);
				this._afterC_5__15 = fVar34;
				if ((fVar34 <= 0.0) || (fVar34 < this._beforeC_5__11 + __this_10.OneWay * -1000.0)) {
					bVar5 = false;
				}
				else {
					if (this._bOnC_5__9 == null) break;
					bVar5 = this._bOnC_5__9._PredictionsConfirmed_k__BackingField == this._confC0_5__13;
				}
				SStack_e0._list._0_4_ = fVar34;
				pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_e0);
				fStack_a4 = this._beforeC_5__11;
				pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_a4);
				pMVar18 = 0x0;
				pSVar10 = System_String.Format("third player: {0:F0} ms after the hit (was {1:F0}): from the victim's answer only, never a guess (hotfix76)",pIVar7,pIVar11);
				Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,pMVar18);
				if (this._bOnA_5__8 != null) {
					pWVar32 = this._bOnA_5__8.corpse;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pWVar32,null);
					fVar34 = 0.0;
					if (bVar5) {
						if ((this._bOnA_5__8 == null) || (pWVar32 = this._bOnA_5__8.corpse, pWVar32 == null)) break;
						fVar34 = Wardraft_Combat_CorpseView.get_Age(pWVar32);
					}
					this._corpseAge0_5__16 = fVar34;
					fVar34 = __this_10.OneWay;
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,fVar34 * 4.0 + 0.3);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					iVar6 = 8;
					goto code_r0x02a1d91c;
				}
			}
			break;
		case 8:
			this.__1__state = -1;
			if ((this._B_5__6 != null) && (pWVar27 = this._B_5__6.core, pWVar27 != null)) {
				bVar5 = pWVar27._LocalDead_k__BackingField;
				fVar34 = (float)pWVar27._LocalHealth_k__BackingField;
				SStack_e0._list._0_4_ = fVar34;
				pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
				pSVar10 = System_String.Format("authoritative death: B dead, HP {0} (same damage as before)",pIVar7);
				if (__this_10 != null) {
					Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5 != false && fVar34 == 0.0,pSVar10,in_x3);
					pWVar23 = this._bOnA_5__8;
					if (pWVar23 != null) {
						if ((pWVar23._PredictedDead_k__BackingField == false) && (pWVar23._IsDead_k__BackingField != false)) {
							if (pWVar23._PredictionsConfirmed_k__BackingField < 1) {
								bVar5 = false;
							}
							else {
								pWVar32 = pWVar23.corpse;
								if (pWVar32 == null) break;
								if (pWVar32.active == false) {
									bVar5 = false;
								}
								else {
									fVar34 = Wardraft_Combat_CorpseView.get_Age(pWVar32);
									pWVar23 = this._bOnA_5__8;
									bVar5 = this._corpseAge0_5__16 < fVar34;
									if (pWVar23 == null) break;
								}
							}
						}
						else {
							bVar5 = false;
						}
						if (pWVar23.corpse != null) {
							SStack_e0._list._0_4_ = Wardraft_Combat_CorpseView.get_Age(pWVar23.corpse);
							pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_e0);
							if (this._bOnA_5__8 != null) {
								fStack_a4 = (float)this._bOnA_5__8._PredictionsConfirmed_k__BackingField;
								pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_a4);
								pMVar18 = 0x0;
								pSVar10 = System_String.Format("confirmed: still the same corpse (age {0:F2} s, never restarted), confirmations {1}",pIVar7,pIVar11);
								if (__this_10 != null) {
									Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,pMVar18);
									if (this._A_5__5 != null) {
										iVar6 = this._A_5__5.kills;
										iVar2 = this._killsA_5__12;
										fStack_a8 = (float)(iVar6 - iVar2);
										pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_a8);
										pSVar10 = System_String.Format("ONE kill sound / notice in total ({0})",pIVar7);
										Wardraft_Dev_KillLatencySelfTest.Check(__this_10,iVar6 == iVar2 + 1,pSVar10,pMVar18);
										if ((this._A_5__5 != null) && (pWVar27 = this._A_5__5.core, pWVar27 != null)) {
											if (pWVar27.Stats == null) {
												bVar5 = false;
											}
											else {
												bVar5 = (pWVar27._LastConfirmedKill_k__BackingField).victim == 2;
											}
											pSVar10 = "kill recorded from the victim's message (stats / weapon)";
											Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"kill recorded from the victim's message (stats / weapon)",pMVar18);
											pSVar9 = Wardraft_Dev_KillLatencySelfTest.Respawn(__this_10,this._B_5__6,pSVar10);
											this.__2__current = pSVar9;
											func_0x026009b8(&this.__2__current,pSVar9);
											iVar6 = 9;
											goto code_r0x02a1d91c;
										}
									}
								}
							}
						}
					}
				}
			}
			break;
		case 9:
			this.__1__state = -1;
			if ((__this_10 == null) || (__this_10.report == null)) break;
			System_Text_StringBuilder.AppendLine(__this_10.report,"3. Two body shots (50 + 50) in quick succession");
			Wardraft_Dev_KillLatencySelfTest.Reset(__this_10,method_00);
			Wardraft_Dev_KillLatencySelfTest.Fire(__this_04,this._A_5__5,2,1,this._glock_5__4,in_x5);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 10;
			goto code_r0x02a1c2ec;
		case 10:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 0xb;
			goto code_r0x02a1d91c;
		case 0xb:
			pWVar30 = this.__8__1;
			this.__1__state = -1;
			if (pWVar30 != null) {
				pWVar30.secondFrame = -1;
				__this_01 = func_0x02600c80(System_Action<HitZone,_Gun>_TypeInfo);
				System_Action<ByteEnum,_object>.ctor(__this_01,pWVar30, (longlong) Method_Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass34_0_<Test>b__0__, 0x0);
				ppSVar31 = &this._grab_5__17;
				*ppSVar31 = __this_01;
				func_0x026009b8(ppSVar31,__this_01);
				if (((this._A_5__5 != null) && (pWVar27 = this._A_5__5.core, pWVar27 != null)) && (Wardraft_Combat_CombatNetwork.add_HitLanded(pWVar27,*ppSVar31), __this_10 != null)) {
					pMVar18 = 0x2;
					Wardraft_Dev_KillLatencySelfTest.Fire(__this_02,this._A_5__5,2,1,this._glock_5__4,in_x5);
					pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"A2",1.0,pMVar18);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar6 = 0xc;
					goto code_r0x02a1c2ec;
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((((this._A_5__5 != null) && (pWVar27 = this._A_5__5.core, pWVar27 != null)) && (Wardraft_Combat_CombatNetwork.remove_HitLanded(pWVar27,this._grab_5__17), __this_10 != null)) && (__this_10.deadSeen != null)) {
				bVar5 = System_Collections_Generic_Dictionary<object,_ValueTuple<int,_float>>.ContainsKey( __this_10.deadSeen,"A2",  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_ContainsKey__);
				if (bVar5) {
					if (__this_10.deadSeen == null) break;
					iVar6 = FUN_042be920(__this_10.deadSeen,"A2", Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_get_Item__);
					if (this.__8__1 == null) break;
					bVar5 = this.__8__1.secondFrame == iVar6;
				}
				else {
					bVar5 = false;
				}
				if (this._bOnA_5__8 != null) {
					SStack_e0._list._0_4_ = (float)this._bOnA_5__8._Health_k__BackingField;
					pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
					pSVar10 = System_String.Format("dies on the second hit's frame (our first hit still in flight counted; B's HP known {0})",pIVar7);
					Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,in_x3);
					fVar34 = __this_10.OneWay;
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,fVar34 * 4.0 + 0.3);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					iVar6 = 0xd;
					goto code_r0x02a1d91c;
				}
			}
			break;
		case 0xd:
			this.__1__state = -1;
			if ((this._B_5__6 == null) || (pWVar27 = this._B_5__6.core, pWVar27 == null)) break;
			if (pWVar27._LocalDead_k__BackingField == false) {
		code_r0x02a1c6a0:
				bVar5 = false;
			}
			else {
				pWVar23 = this._bOnA_5__8;
				if (pWVar23 == null) break;
				if (pWVar23._IsDead_k__BackingField == false) goto code_r0x02a1c6a0;
				bVar5 = pWVar23._PredictedDead_k__BackingField == false;
			}
			if (__this_10 != null) {
				pSVar10 = "confirmed by B";
				Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"confirmed by B",in_x3);
				pSVar9 = Wardraft_Dev_KillLatencySelfTest.Respawn(__this_10,this._B_5__6,pSVar10);
				this.__2__current = pSVar9;
				func_0x026009b8(&this.__2__current,pSVar9);
				iVar6 = 0xe;
				goto code_r0x02a1d91c;
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if ((__this_10 != null) && (__this_10.report != null)) {
				System_Text_StringBuilder.AppendLine(__this_10.report,"4. Wrong prediction (B spawn protected, A + C don't know)");
				if ((this._B_5__6 != null) && (pWVar27 = this._B_5__6.core, pWVar27 != null)) {
					Wardraft_Combat_CombatNetwork.LocalRespawn(pWVar27,30.0,(UnityEngine_Vector3_o)ZEXT412(0));
					fVar34 = __this_10.OneWay;
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,fVar34 + fVar34 + 0.2);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					iVar6 = 0xf;
					goto code_r0x02a1d91c;
				}
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (this._bOnA_5__8 != null) {
				Wardraft_Combat_PlayerCombatState.EndProtection(this._bOnA_5__8);
				if ((this._bOnC_5__9 != null) && (Wardraft_Combat_PlayerCombatState.EndProtection(this._bOnC_5__9), __this_10 != null)) {
					Wardraft_Dev_KillLatencySelfTest.Reset(__this_10,method_01);
					if (this._bOnA_5__8 != null) {
						this._cancelA_5__18 = this._bOnA_5__8._PredictionsCancelled_k__BackingField;
						if (this._bOnC_5__9 != null) {
							pWVar17 = this._A_5__5;
							this._cancelC_5__19 = this._bOnC_5__9._PredictionsCancelled_k__BackingField;
							if ((pWVar17 != null) && (pWVar17.core != null)) {
								pMVar18 = 0x2;
								this._refA0_5__20 = pWVar17.core._RefusalsReceived_k__BackingField;
								Wardraft_Dev_KillLatencySelfTest.Fire(__this_06,pWVar17,2,0,this._glock_5__4,in_x5);
								pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"A2",1.0,pMVar18);
								this.__2__current = pSVar9;
								func_0x026009b8(&this.__2__current,pSVar9);
								iVar6 = 0x10;
								goto code_r0x02a1d91c;
							}
						}
					}
				}
			}
			break;
		case 0x10:
			pWVar23 = this._bOnA_5__8;
			this.__1__state = -1;
			if (pWVar23 != null) {
				if (pWVar23._IsDead_k__BackingField == false) {
					bVar5 = false;
				}
				else {
					bVar5 = pWVar23._PredictedDead_k__BackingField != false;
				}
				if (__this_10 != null) {
					Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"shown dead at once on A",in_x3);
					fVar34 = __this_10.OneWay;
					pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar7,fVar34 * 4.0 + 0.3);
					this.__2__current = pIVar7;
					func_0x026009b8(&this.__2__current,pIVar7);
					iVar6 = 0x11;
					goto code_r0x02a1d91c;
				}
			}
			break;
		case 0x11:
			this.__1__state = -1;
			if ((this._B_5__6 != null) && (pWVar27 = this._B_5__6.core, pWVar27 != null)) {
				if (pWVar27._LocalDead_k__BackingField == false) {
					bVar5 = pWVar27._LocalHealth_k__BackingField == 100;
				}
				else {
					bVar5 = false;
				}
				if (__this_10 != null) {
					Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"B really alive (protected)",in_x3);
					if ((this._A_5__5 != null) && (pWVar27 = this._A_5__5.core, pWVar27 != null)) {
						iVar6 = pWVar27._RefusalsReceived_k__BackingField;
						iVar2 = this._refA0_5__20;
						SStack_e0._list._0_4_ = (float)(iVar6 - iVar2);
						pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
						pSVar10 = System_String.Format("B answered the refused hit ({0})",pIVar7);
						Wardraft_Dev_KillLatencySelfTest.Check(__this_10,iVar6 == iVar2 + 1,pSVar10,in_x3);
						pWVar23 = this._bOnA_5__8;
						if (pWVar23 != null) {
							if (pWVar23._IsDead_k__BackingField == false) {
								if (pWVar23._PredictionsCancelled_k__BackingField == this._cancelA_5__18 + 1) {
									if (pWVar23.corpse == null) break;
									if (pWVar23.corpse.active == false) {
										if (pWVar23.hitboxes == null) break;
										bVar5 = pWVar23.hitboxes._Enabled_k__BackingField != false;
									}
									else {
										bVar5 = false;
									}
								}
								else {
									bVar5 = false;
								}
								if (__this_10 == null) break;
							}
							else {
								bVar5 = false;
							}
							Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"A: restored cleanly (alive, corpse gone, hitboxes back)",in_x3);
							pWVar23 = this._bOnC_5__9;
							if (pWVar23 != null) {
								if (pWVar23._IsDead_k__BackingField == false) {
									bVar5 = pWVar23._PredictionsCancelled_k__BackingField == this._cancelC_5__19;
								}
								else {
									bVar5 = false;
								}
								Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"C: never hid B (no guess from A's prediction)",in_x3);
								if (this._bOnA_5__8 != null) {
									fVar34 = (float)this._bOnA_5__8._Health_k__BackingField;
									if (fVar34 == 1.4013e-43) {
										if (this._bOnC_5__9 == null) break;
										bVar5 = this._bOnC_5__9._Health_k__BackingField == 100;
									}
									else {
										bVar5 = false;
									}
									SStack_e0._list._0_4_ = fVar34;
									pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
									if (this._bOnC_5__9 != null) {
										fStack_a4 = (float)this._bOnC_5__9._Health_k__BackingField;
										pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_a4);
										pMVar18 = 0x0;
										pSVar10 = System_String.Format("known health restored (A sees {0}, C sees {1})",pIVar7,pIVar11);
										Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,pMVar18);
										if ((this._bOnA_5__8 != null) && (pSVar12 = UnityEngine_Component.GetComponentsInChildren<object>(this._bOnA_5__8,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar12 != null)) {
											bVar5 = false;
											if (pSVar12.Length != 0) {
												if ((int)pSVar12.Length == 0) goto code_r0x02a1d964;
												if (pSVar12[0] == null) break;
												bVar5 = UnityEngine_Renderer.get_forceRenderingOff(pSVar12[0]);
												bVar5 = !bVar5;
											}
											Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"A: B's model visible again",pMVar18);
											if ((this._B_5__6 != null) && (pWVar27 = this._B_5__6.core, pWVar27 != null)) {
												Wardraft_Combat_CombatNetwork.EndLocalProtection(pWVar27);
												fVar34 = __this_10.OneWay;
												pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
												UnityEngine_WaitForSeconds.ctor(pIVar7,fVar34 + fVar34 + 0.2);
												this.__2__current = pIVar7;
												func_0x026009b8(&this.__2__current,pIVar7);
												iVar6 = 0x12;
												goto code_r0x02a1d91c;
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
		case 0x12:
			this.__1__state = -1;
			if ((__this_10 == null) || (__this_10.report == null)) break;
			System_Text_StringBuilder.AppendLine(__this_10.report,"5. Grenade at B's feet (thrown by A)");
			pSVar24 = func_0x02600adc(float___TypeInfo,2);
			this._grenadeA_5__21 = pSVar24;
			func_0x026009b8();
			pSVar24 = func_0x02600adc(float___TypeInfo,2);
			this._grenadeC_5__22 = pSVar24;
			func_0x026009b8(&this._grenadeC_5__22,pSVar24);
			iVar6 = 0;
			this._pass_5__26 = 0;
			pMVar18 = extraout_x1_05;
			goto code_r0x02a1c1a4;
		case 0x13:
			this.__1__state = -1;
			if (__this_10 != null) {
				pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"C2",1.0,in_x2);
				this.__2__current = pSVar9;
				func_0x026009b8(&this.__2__current,pSVar9);
				iVar6 = 0x14;
				goto code_r0x02a1d91c;
			}
			break;
		case 0x14:
			this.__1__state = -1;
			if (__this_10 == null) break;
			pSVar24 = this._grenadeA_5__21;
			uVar3 = this._pass_5__26;
			fVar34 = Wardraft_Dev_KillLatencySelfTest.Ms(__this_10,"A2",this._t0_5__27,in_x2);
			if (pSVar24 == null) break;
			if ((uint)pSVar24.Length <= uVar3) goto code_r0x02a1d964;
			pSVar24[(int)uVar3] = fVar34;
			pSVar24 = this._grenadeC_5__22;
			uVar3 = this._pass_5__26;
			fVar34 = Wardraft_Dev_KillLatencySelfTest.Ms(__this_10,"C2",this._t0_5__27,in_x2);
			if (pSVar24 == null) break;
			if ((uint)pSVar24.Length <= uVar3) goto code_r0x02a1d964;
			pSVar24[(int)uVar3] = fVar34;
			pSVar10 = "  ({0}: thrower saw the body go {1:F0} ms / {2} frames after the blast, ";
			uVar3 = this._pass_5__26;
			pSVar24 = this._grenadeA_5__21;
			ppSVar1 = &"before";
			if (uVar3 != 0) {
				ppSVar1 = &"after";
			}
			if (pSVar24 == null) break;
			if ((uint)pSVar24.Length <= uVar3) goto code_r0x02a1d964;
			pSVar33 = __this_10.report;
			pSVar14 = *ppSVar1;
			SStack_e0._list._0_4_ = pSVar24[(int)uVar3];
			pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			fStack_a4 = (float)Wardraft_Dev_KillLatencySelfTest.Frames(__this_10,"A2",in_x2);
			pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_a4);
			pSVar10 = System_String.Format(pSVar10,pSVar14,pIVar7,pIVar11);
			pSVar24 = this._grenadeC_5__22;
			if (pSVar24 == null) break;
			if ((uint)pSVar24.Length <= (uint)this._pass_5__26) goto code_r0x02a1d964;
			fStack_a8 = pSVar24[this._pass_5__26];
			pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_a8);
			pSVar14 = System_String.Format("third player {0:F0} ms)",pIVar7);
			pSVar10 = System_String.Concat(pSVar10,pSVar14);
			if (pSVar33 == null) break;
			pMVar18 = 0x0;
			System_Text_StringBuilder.AppendLine(pSVar33,pSVar10);
			if (this._pass_5__26 == 1) {
				iVar6 = Wardraft_Dev_KillLatencySelfTest.Frames(__this_10,"A2",pMVar18);
				Wardraft_Dev_KillLatencySelfTest.Check(__this_10,iVar6 == 0,"thrower: body flung on the blast frame",pIVar11);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar6 = 0x15;
				goto code_r0x02a1d91c;
			}
			goto code_r0x02a1cba0;
		case 0x15:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar6 = 0x16;
			goto code_r0x02a1d91c;
		case 0x16:
			this.__1__state = -1;
			if (this._bOnA_5__8 == null) break;
			pWVar32 = this._bOnA_5__8.corpse;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pWVar32,null);
			pUVar28 = 0x0;
			if (bVar5) {
				if ((this._bOnA_5__8 == null) || (pWVar32 = this._bOnA_5__8.corpse, pWVar32 == null)) break;
				pUVar28 =  Wardraft_Combat_CorpseView.get_TorsoBody(pWVar32);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar28,null);
			if (bVar5) {
				if (pUVar28 == null) break;
				UVar38 = UnityEngine_Rigidbody.get_velocity(pUVar28);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = 3.0 < SQRT(UVar38.z * UVar38.z + UVar38.x * UVar38.x + UVar38.y * UVar38.y);
			}
			else {
				bVar5 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar28,null);
			pSVar10 = "thrower: the corpse flies at once ({0:F1} m/s)";
			fVar34 = 0.0;
			if (bVar4) {
				if (pUVar28 == null) break;
				UVar38 = UnityEngine_Rigidbody.get_velocity(pUVar28);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar34 = SQRT(UVar38.z * UVar38.z + UVar38.x * UVar38.x + UVar38.y * UVar38.y);
			}
			SStack_e0._list._0_4_ = fVar34;
			pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			pSVar10 = System_String.Format(pSVar10,pIVar7);
			if (__this_10 == null) break;
			Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,in_x3);
			pSVar24 = this._grenadeC_5__22;
			if (pSVar24 == null) break;
			if ((uint)pSVar24.Length < 2) {
		code_r0x02a1d964:
				ThrowIndexOutOfRangeException();
			}
			SStack_e0._list._0_4_ = pSVar24[1];
			if (SStack_e0._list._0_4_ <= 0.0) {
				bVar5 = false;
			}
			else {
				bVar5 = pSVar24[0] + __this_10.OneWay * -1000.0 <= SStack_e0._list._0_4_;
			}
			pIVar7 = func_0x02600b74(float_TypeInfo,&SStack_e0);
			pSVar24 = this._grenadeC_5__22;
			if (pSVar24 == null) break;
			if ((int)pSVar24.Length == 0) goto code_r0x02a1d964;
			fStack_a4 = pSVar24[0];
			pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_a4);
			pMVar18 = 0x0;
			pSVar10 = System_String.Format("third player: {0:F0} ms (was {1:F0}): the victim's answer only, never a guess (hotfix76)",pIVar7,pIVar11);
			Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,pMVar18);
		code_r0x02a1cba0:
			fVar34 = __this_10.OneWay;
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,fVar34 * 4.0 + 0.4);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar6 = 0x17;
			goto code_r0x02a1d91c;
		case 0x17:
			this.__1__state = -1;
			pSVar10 = "{0}: B dead by the victim's own rules (HP {1})";
			if ((this._B_5__6 != null) && (pWVar27 = this._B_5__6.core, pWVar27 != null)) {
				bVar5 = pWVar27._LocalDead_k__BackingField;
				SStack_e0._list._0_4_ = (float)pWVar27._LocalHealth_k__BackingField;
				ppSVar1 = &"before";
				if (this._pass_5__26 != 0) {
					ppSVar1 = &"after";
				}
				pSVar14 = *ppSVar1;
				pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
				pMVar18 = 0x0;
				pSVar10 = System_String.Format(pSVar10,pSVar14,pIVar7);
				if (__this_10 != null) {
					Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5 != false,pSVar10,pMVar18);
					if (this._pass_5__26 == 1) {
						pWVar23 = this._bOnA_5__8;
						if (pWVar23 == null) break;
						if (pWVar23._PredictedDead_k__BackingField == false) {
							bVar5 = pWVar23._IsDead_k__BackingField != false;
						}
						else {
							bVar5 = false;
						}
						pSVar10 = "grenade death confirmed by B";
						Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,"grenade death confirmed by B",pMVar18);
					}
					pSVar9 = Wardraft_Dev_KillLatencySelfTest.Respawn(__this_10,this._B_5__6,pSVar10);
					this.__2__current = pSVar9;
					func_0x026009b8(&this.__2__current,pSVar9);
					iVar6 = 0x18;
					goto code_r0x02a1d91c;
				}
			}
			break;
		case 0x18:
			this.__1__state = -1;
			iVar6 = this._pass_5__26 + 1;
			this._pass_5__26 = iVar6;
			if (1 < iVar6) {
				if ((__this_10 == null) || (__this_10.report == null)) break;
				System_Text_StringBuilder.AppendLine(__this_10.report,"6. Refused hits (B refuses every bullet, like a failed sanity check): 3 body shots, each answered");
				pMVar18 = extraout_x1_01;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar18 = extraout_x1_02;
				}
				Wardraft_Combat_CombatNetwork.PredictKills = true;
				Wardraft_Dev_KillLatencySelfTest.Reset(__this_10,pMVar18);
				if ((this._A_5__5 == null) || (pWVar27 = this._A_5__5.core, pWVar27 == null)) break;
				uVar16._0_4_ = pWVar27._RefusalsReceived_k__BackingField;
				uVar16._4_4_ = pWVar27._PredictedDeaths_k__BackingField;
				uVar16 = NEON_rev64(uVar16,4);
				this._pd6_5__23 = (int)uVar16;
				this._ref6_5__24 = (int)((ulong)uVar16 >> 0x20);
				if (this._bOnA_5__8 == null) break;
				this._roll6_5__25 = this._bOnA_5__8._PreviewWoundsRolledBack_k__BackingField;
				Wardraft_Combat_CombatNetwork.TestRejectHits = true;
				this._pass_5__26 = 0;
				__this_05 = extraout_x0;
				goto code_r0x02a1b9f0;
			}
		code_r0x02a1c1a4:
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar18 = extraout_x1_06;
			}
			Wardraft_Combat_CombatNetwork.PredictKills = iVar6 == 1;
			if (__this_10 != null) {
				Wardraft_Dev_KillLatencySelfTest.Reset(__this_10,pMVar18);
				if ((((this._A_5__5 != null) && (pSVar8 = this._A_5__5.models, pSVar8 != null)) && (__this_08 =  System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar8,2,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__), __this_08 != null)) && (__this_09 = UnityEngine_Component.get_transform(__this_08), __this_09 != null)) {
					UVar38 = UnityEngine_Transform.get_position(__this_09);
					pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar35 = (pUVar22.downVector).x;
					fVar36 = (pUVar22.downVector).y;
					fVar37 = (pUVar22.downVector).z;
					fVar34 = UnityEngine_Time.get_time();
					this._t0_5__27 = fVar34;
					iVar6 = UnityEngine_Time.get_frameCount();
					__this_10.hitFrame = iVar6;
					__this_10.hitTime = this._t0_5__27;
					if ((this._A_5__5 != null) && (pWVar27 = this._A_5__5.core, pWVar27 != null)) {
						pMVar18 = 0x0;
						position.x = UVar38.x + fVar35 * 0.3;
						position.y = UVar38.y + fVar36 * 0.3;
						position.z = UVar38.z + fVar37 * 0.3;
						Wardraft_Combat_CombatNetwork.Explode(pWVar27,position,1,0);
						pSVar9 = Wardraft_Dev_KillLatencySelfTest.WaitDead(__this_10,"A2",3.0,pMVar18);
						this.__2__current = pSVar9;
						func_0x026009b8(&this.__2__current,pSVar9);
						iVar6 = 0x13;
		code_r0x02a1c2ec:
						this.__1__state = iVar6;
						return true;
					}
				}
			}
			break;
		case 0x19:
			this.__1__state = -1;
			iVar6 = this._pass_5__26 + 1;
			this._pass_5__26 = iVar6;
			if (2 < iVar6) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_CombatNetwork.TestRejectHits = false;
				if ((this._B_5__6 != null) && (pWVar27 = this._B_5__6.core, pWVar27 != null)) {
					SStack_e0._list._0_4_ = (float)pWVar27._LocalHealth_k__BackingField;
					if (SStack_e0._list._0_4_ == 1.4013e-43) {
						bVar29 = pWVar27._LocalDead_k__BackingField ^ 1;
					}
					else {
						bVar29 = 0;
					}
					pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
					pSVar10 = System_String.Format("B took nothing (HP {0})",pIVar7);
					if (__this_10 != null) {
						Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar29 != 0,pSVar10,in_x3);
						if ((this._A_5__5 != null) && (pWVar27 = this._A_5__5.core, pWVar27 != null)) {
							iVar6 = pWVar27._RefusalsReceived_k__BackingField;
							iVar2 = this._ref6_5__24;
							fStack_a4 = (float)(iVar6 - iVar2);
							pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_a4);
							pSVar10 = System_String.Format("A got one refusal per hit ({0} of 3)",pIVar7);
							Wardraft_Dev_KillLatencySelfTest.Check(__this_10,iVar6 == iVar2 + 3,pSVar10,in_x3);
							if ((this._A_5__5 != null) && (pWVar27 = this._A_5__5.core, pWVar27 != null))
							{
								fVar34 = (float)(pWVar27._PredictedDeaths_k__BackingField - this._pd6_5__23);
								if (fVar34 == 0.0) {
									if (this._bOnA_5__8 == null) break;
									bVar29 = this._bOnA_5__8._IsDead_k__BackingField ^ 1;
								}
								else {
									bVar29 = 0;
								}
								SStack_e0._list._0_4_ = fVar34;
								pIVar7 = func_0x02600b74(int_TypeInfo,&SStack_e0);
								pSVar10 = System_String.Format("no predicted death from refused hits ({0}; v75 showed one on the 2nd hit)",pIVar7);
								Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar29 != 0,pSVar10,in_x3);
								if (this._bOnA_5__8 != null) {
									iVar6 = Wardraft_Combat_PlayerCombatState.get_PendingCountNow(this._bOnA_5__8);
									if (iVar6 == 0) {
										if (this._bOnA_5__8 == null) break;
										iVar6 = Wardraft_Combat_PlayerCombatState.get_PredictedHealth(this._bOnA_5__8);
										bVar5 = iVar6 == 100;
									}
									else {
										bVar5 = false;
									}
									if (this._bOnA_5__8 != null) {
										fStack_a4 = (float)Wardraft_Combat_PlayerCombatState.get_PendingCountNow(this._bOnA_5__8);
										pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_a4);
										if (this._bOnA_5__8 != null) {
											fStack_a8 = (float)Wardraft_Combat_PlayerCombatState.get_PredictedHealth(this._bOnA_5__8);
											pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_a8);
											pMVar18 = 0x0;
											pSVar10 = System_String.Format("nothing left in flight (count {0}, predicted HP {1})",pIVar7,pIVar11);
											Wardraft_Dev_KillLatencySelfTest.Check(__this_10,bVar5,pSVar10,pMVar18);
											if (this._bOnA_5__8 != null) {
												fVar34 = (float)(this._bOnA_5__8._PreviewWoundsRolledBack_k__BackingField - this._roll6_5__25);
												fStack_ac = fVar34;
												pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_ac);
												pSVar10 = System_String.Format("refused hits' instant wounds taken back before the 2 s expiry ({0})",pIVar7);
												Wardraft_Dev_KillLatencySelfTest.Check(__this_10,1 < (int)fVar34,pSVar10,pMVar18);
												pSVar33 = __this_10.report;
												fStack_b0 = this._beforeA_5__10;
												pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_b0);
												fStack_b4 = this._beforeC_5__11;
												pIVar11 = func_0x02600b74(float_TypeInfo,&fStack_b4);
												fStack_b8 = this._afterC_5__15;
												arg2 = func_0x02600b74(float_TypeInfo,&fStack_b8);
												pSVar10 = System_String.Format("MEASURED: shooter before {0:F0} ms -> after 0 ms (same frame); third player {1:F0} -> {2:F0} ms; ",pIVar7,pIVar11,arg2);
												pSVar12 = func_0x02600adc(object___TypeInfo,4);
												pSVar24 = this._grenadeA_5__21;
												if (pSVar24 != null) {
													if ((int)pSVar24.Length != 0) {
														fStack_bc = pSVar24[0];
														pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_bc);
														if (pSVar12 == null) break;
														if ((pIVar7 != null) && (lVar13 = func_0x02600b70(pIVar7,(((pSVar12.obj).klass)._1). element_class), lVar13 == 0)) {
		code_r0x02a1d96c:
															uVar16 = func_0x02600cac();
															FUN_02600b5c(uVar16,0);
														}
														if ((int)pSVar12.Length != 0) {
															pSVar12[0] = pIVar7;
															func_0x026009b8(pSVar12.m_Items,pIVar7);
															pSVar24 = this._grenadeA_5__21;
															if (pSVar24 == null) break;
															if (1 < (uint)pSVar24.Length) {
																fStack_c0 = pSVar24[1];
																pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_c0);
																if ((pIVar7 != null) && (lVar13 = func_0x02600b70(pIVar7,(((pSVar12.obj).klass)._1). element_class), lVar13 == 0)) goto code_r0x02a1d96c;
																if (1 < (uint)pSVar12.Length) {
																	pSVar12[1] = pIVar7;
																	func_0x026009b8(pSVar12.m_Items + 1,pIVar7);
																	pSVar24 = this._grenadeC_5__22;
																	if (pSVar24 == null) break;
																	if ((int)pSVar24.Length != 0) {
																		fStack_c4 = pSVar24[0];
																		pIVar7 =  func_0x02600b74(float_TypeInfo,&fStack_c4);
																		if ((pIVar7 != null) && (lVar13 = func_0x02600b70(pIVar7,(((pSVar12.obj).klass)._1). element_class), lVar13 == 0)) goto code_r0x02a1d96c;
																		if (2 < (uint)pSVar12.Length) {
																			pSVar12[2] = pIVar7;
																			func_0x026009b8(pSVar12.m_Items + 2,pIVar7);
																			pSVar24 = this._grenadeC_5__22;
																			if (pSVar24 == null) break;
																			if (1 < (uint)pSVar24.Length) {
																				fStack_c8 = pSVar24[1];
																				pIVar7 =  func_0x02600b74(float_TypeInfo,&fStack_c8);
																				if ((pIVar7 != null) && (lVar13 = func_0x02600b70(pIVar7,(((pSVar12.obj).klass). _1).element_class), lVar13 == 0)) goto code_r0x02a1d96c;
																				if (3 < (uint)pSVar12.Length) {
																					pSVar12[3] = pIVar7;
																					func_0x026009b8(pSVar12.m_Items + 3,pIVar7);
																					pSVar14 = System_String.Format("grenade thrower {0:F0} -> {1:F0} ms, third {2:F0} -> {3:F0} ms",pSVar12);
																					pSVar10 = System_String.Concat(pSVar10,pSVar14);
																					if (pSVar33 != null) {
																						System_Text_StringBuilder.AppendLine(pSVar33,pSVar10);
																						bVar5 = this._predictWas_5__2;
																						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						pWVar25 = Wardraft_Combat_CombatNetwork_TypeInfo. static_fields;
																						pWVar25.PredictKills = bVar5;
																						pWVar25.TestRejectHits = false;
																						bVar5 = this._effectsWas_5__3;
																						if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2). cctor_finished == 0) {
																							func_0x02600b6c();
																						}
																						Wardraft_Combat_ExplosionSystem. Effects = bVar5;
																						if (__this_10.worlds != null) {
																							System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,  __this_10.worlds, 

																										Method_System_Collections_Generic_List<KillLatencySelfTest_W>_GetEnumerator__);
																							SStack_a0._list =  CONCAT44(SStack_e0._list._4_4_, SStack_e0._list._0_4_);
																							SStack_a0._index = SStack_e0._index;
																							SStack_a0._version = SStack_e0._version;
																							SStack_a0._current = SStack_e0._current;
																							while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0, 

																										Method_System_Collections_Generic_List_Enumerator<KillLatencySelfTest_W>_MoveNext__), pIVar7 = SStack_a0._current, bVar5) {
																								core = SStack_a0._current[3].klass;
																								if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2). cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								Wardraft_Combat_ExplosionSystem.Detach(core);
																								*(undefined1 *)((long)pIVar7[2].monitor + 0x28) = 0;
																								pUVar28 = pIVar7[3].monitor;
																								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								bVar5 = UnityEngine_Object.op_Inequality(pUVar28,null);
																								if (bVar5) {
																									pUVar28 =  UnityEngine_Component.get_gameObject(pIVar7[3].monitor);
																									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																										func_0x02600b6c();
																									}
																									UnityEngine_Object.Destroy(pUVar28);
																								}
																							}
																							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0, 

																										Method_System_Collections_Generic_List_Enumerator<KillLatencySelfTest_W>_Dispose__);
																							pSVar26 = __this_10.worlds;
																							if (pSVar26 != null) {
																								iVar6 = pSVar26._size;
																								pSVar26._size = 0;
																								pSVar26._version = pSVar26._version + 1;
																								if (0 < iVar6) {
																									System_Array.Clear( pSVar26._items,0,iVar6);
																								}
																								__this_10.server = 0x0;
																								func_0x026009b8(&__this_10.server,0);
																								pSVar33 = __this_10.report;
																								pSVar10 = "ALL PASSED";
																								if ((float)__this_10.failures != 0.0) {
																									SStack_e0._list._0_4_ = (float)__this_10.failures;
																									pIVar7 =  func_0x02600b74(int_TypeInfo,&SStack_e0);
																									pSVar10 = System_String.Format("{0} FAILED",pIVar7);
																								}
																								if (pSVar33 != null) {
																									System_Text_StringBuilder.AppendLine(pSVar33,pSVar10);
																									pSVar33 = __this_10.report;
																									if (pSVar33 != null) {
																										pSVar10 =  (*(pSVar33.klass.vtable)._3_ToString. methodPtr)(pSVar33,(pSVar33.klass. vtable)._3_ToString .method);
																										if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c(Wardraft_Dev_KillLatencySelfTest_TypeInfo);
																										}
																										if (cRam0000000005e0a632 == '\0') {
																											func_0x02600a0c(& Wardraft_Dev_KillLatencySelfTest_TypeInfo);
																										cRam0000000005e0a632 = '\x01';
																										}
																										if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Dev_KillLatencySelfTest_TypeInfo. static_fields._LastReport_k__BackingField = pSVar10;
																										func_0x026009b8(Wardraft_Dev_KillLatencySelfTest_TypeInfo. static_fields,pSVar10);
																										iVar6 = __this_10.failures;
																										if (cRam0000000005e0a634 == '\0') {
																											func_0x02600a0c(& Wardraft_Dev_KillLatencySelfTest_TypeInfo);
																										cRam0000000005e0a634 = '\x01';
																										}
																										if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										pWVar15 = Wardraft_Dev_KillLatencySelfTest_TypeInfo;
																										Wardraft_Dev_KillLatencySelfTest_TypeInfo. static_fields._Failures_k__BackingField = iVar6;
																										if (cRam0000000005e0a635 == '\0') {
																											func_0x02600a0c(& Wardraft_Dev_KillLatencySelfTest_TypeInfo);
																										cRam0000000005e0a635 = '\x01';
																										pWVar15 = Wardraft_Dev_KillLatencySelfTest_TypeInfo;
																										}
																										if ((pWVar15._2).cctor_finished == 0) {
																											func_0x02600b6c();
																											pWVar15 = Wardraft_Dev_KillLatencySelfTest_TypeInfo;
																										}
																										pSVar10 = pWVar15.static_fields. _LastReport_k__BackingField;
																										if ((UnityEngine_Debug_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																										}
																										UnityEngine_Debug.Log(pSVar10);
																										bVar5 = Wardraft_Dev_KillLatencySelfTest_TypeInfo .static_fields.keepSanity;
																										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Combat_CombatNetwork_TypeInfo. static_fields.HitSanityChecks = bVar5;
																										if (cRam0000000005e0a633 == '\0') {
																											func_0x02600a0c(& Wardraft_Dev_KillLatencySelfTest_TypeInfo);
																										cRam0000000005e0a633 = '\x01';
																										}
																										if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Dev_KillLatencySelfTest_TypeInfo. static_fields._Running_k__BackingField = false;
																										return false;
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
													goto code_r0x02a1d964;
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
			if (__this_10 == null) break;
		code_r0x02a1b9f0:
			Wardraft_Dev_KillLatencySelfTest.Fire(__this_05,this._A_5__5,2,1,this._glock_5__4,in_x5);
			fVar34 = __this_10.OneWay;
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,fVar34 * 4.0 + 0.15);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar6 = 0x19;
			goto code_r0x02a1c2ec;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KillLatencySelfTest_<Test>d__34_System_Collections_IEnumerator_Reset__);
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
private sealed class KillLatencySelfTest.<WaitDead>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1178
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float max; // 0x20
	public KillLatencySelfTest <>4__this; // 0x28
	public string key; // 0x30
	private float <end>5__2; // 0x38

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
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		Wardraft_Dev_KillLatencySelfTest_o *pWVar2;
		float fVar3;

		pWVar2 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar3 = UnityEngine_Time.get_time();
			this._end_5__2 = fVar3 + this.max;
		}
		if ((pWVar2 != null) && (__this_00 = pWVar2.deadSeen, __this_00 != null)) {
			bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<int,_float>>.ContainsKey(__this_00,this.key,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_ContainsKey__);
			if ((!bVar1) && (fVar3 = UnityEngine_Time.get_time(), fVar3 < this._end_5__2)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KillLatencySelfTest_<WaitDead>d__30_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class KillLatencySelfTest : MonoBehaviour // TypeDefIndex: 1179
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static bool keepSanity; // 0x9
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public float OneWay; // 0x20
	private StringBuilder report; // 0x28
	private int failures; // 0x30
	private FakeCombatServer server; // 0x38
	private readonly List<KillLatencySelfTest.W> worlds; // 0x40
	private int hitFrame; // 0x48
	private float hitTime; // 0x4C
	[TupleElementNames(new[] { "frame", "time" })]
	private readonly Dictionary<string, ValueTuple<int, float>> deadSeen; // 0x50

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillLatencySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KillLatencySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillLatencySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillLatencySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_KillLatencySelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillLatencySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillLatencySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillLatencySelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillLatencySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillLatencySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillLatencySelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_KillLatencySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_KillLatencySelfTest.Test(this,method);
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
		Wardraft_Dev_KillLatencySelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KillLatencySelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_KillLatencySelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_KillLatencySelfTest_TypeInfo.static_fields;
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

	private void Update()
	{
		bool bVar1;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if (this.server != null) {
			Wardraft_Dev_FakeCombatServer.Pump(this.server);
		}
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<KillLatencySelfTest_W>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<KillLatencySelfTest_W>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<KillLatencySelfTest_W>_Dispose__);
					return;
				}
				if (SStack_38._current == null) break;
				Wardraft_Combat_CombatNetwork.Tick(SStack_38._current[3].klass);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private PlayerCombatState MakeModel(KillLatencySelfTest.W w, int actor, bool local)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		Wardraft_Dev_KillLatencySelfTest___c__DisplayClass25_0_o *__this_00;
		UnityEngine_GameObject_o *pUVar3;
		Il2CppObject *pIVar4;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar5;
		System_Object_array *pSVar6;
		System_Type_o *pSVar7;
		Il2CppClass *pIVar8;
		System_Reflection_FieldInfo_o *__this_01;
		Il2CppObject *value;
		Wardraft_Combat_PlayerCombatState_o *__this_02;
		System_Collections_Generic_Dictionary_int__PlayerCombatState__o *__this_03;
		System_Action_T1__T2__o *__this_04;
		MethodInfo *pMVar9;
		ulong uVar10;
		Wardraft_Dev_KillLatencySelfTest_W_o *pWVar11;
		System_String_o *str0;
		Wardraft_Dev_KillLatencySelfTest_W_o **ppWVar12;
		UnityEngine_GameObject_o **ppUVar13;
		System_String_o *pSVar14;
		UnityEngine_Object_o *pUVar15;
		ulong uVar16;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		int iStack_74;
		int iStack_68;
		int iStack_64;

		iStack_64 = actor;
		__this_00 =  func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass25_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			ppWVar12 = &__this_00.w;
			*ppWVar12 = w;
			func_0x026009b8(ppWVar12,w);
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			pUVar3 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
			if (*ppWVar12 != null) {
				pSVar14 = (*ppWVar12).name;
				iStack_68 = actor;
				pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_68);
				pSVar14 = System_String.Format("{0}_holder{1}",pSVar14,pIVar4);
				obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(obj,pSVar14);
				if (obj != null) {
					UnityEngine_GameObject.SetActive(obj,false);
					pUVar5 = UnityEngine_GameObject.get_transform(obj);
					if ((((*ppWVar12 != null) && (pUVar5 != null)) && (UnityEngine_Transform.SetParent(pUVar5,(*ppWVar12).root,false), pUVar3 != null)) && ((pUVar5 = UnityEngine_GameObject.get_transform(pUVar3), pUVar5 != 0x0 && (pUVar5 = UnityEngine_Transform.Find(pUVar5,"PlayerModel"), pUVar5 != null)))) {
						pUVar3 = UnityEngine_Component.get_gameObject(pUVar5);
						pUVar5 = UnityEngine_GameObject.get_transform(obj);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						pUVar3 =  UnityEngine_Object.Instantiate<object>(pUVar3,pUVar5,  Method_UnityEngine_Object_Instantiate<GameObject>__);
						ppUVar13 = &__this_00.go;
						*ppUVar13 = pUVar3;
						func_0x026009b8(ppUVar13,pUVar3);
						if (__this_00.w != null) {
							pSVar14 = __this_00.w.name;
							pUVar15 = *ppUVar13;
							iStack_74 = iStack_64;
							pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_74);
							pSVar14 = System_String.Format("{0}_Player{1}",pSVar14,pIVar4);
							if (pUVar15 != null) {
								UnityEngine_Object.set_name(pUVar15,pSVar14);
								if (*ppUVar13 != null) {
									pSVar6 = UnityEngine_GameObject.GetComponents<object>(*ppUVar13,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__);
									if (pSVar6 != null) {
										if (0 < (int)pSVar6.Length) {
											uVar16 = 0;
											uVar10 = pSVar6.Length & 0xffffffff;
											do {
												pUVar15 = pSVar6[uVar16];
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
												if (bVar2) {
													if ((pUVar15 == null) || (pSVar7 = System_Object.GetType(pUVar15), pSVar7 == null)) goto LAB_02a19e4c;
													pSVar14 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
													bVar2 = System_String.op_Equality(pSVar14,"PlayerModelNetwork");
													if (!bVar2) {
														pSVar7 = System_Object.GetType(pUVar15);
														if (pSVar7 == null) goto LAB_02a19e4c;
														pSVar14 =  (*(pSVar7.klass.vtable)._7_unknown.methodPtr) (pSVar7,(pSVar7.klass.vtable)._7_unknown.method);
														bVar2 = System_String.op_Equality(pSVar14,"LocalHandInput");
														if (!bVar2) goto LAB_02a19acc;
													}
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Object.DestroyImmediate(pUVar15);
												}
		LAB_02a19acc:
												uVar1 = (uint)pSVar6.Length;
												uVar10 = (ulong)uVar1;
												uVar16 = uVar16 + 1;
											} while ((long)uVar16 < (long)(int)uVar1);
										}
										if (*ppUVar13 != null) {
											pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar13);
											pWVar11 = *ppWVar12;
											if ((pWVar11 != null) && (pUVar5 != null)) {
												value_00.z = (pWVar11.origin).z + 0.0;
												value_00.y = (pWVar11.origin).y + 0.0;
												value_00.x = (pWVar11.origin).x + (float)iStack_64 * 15.0;
												UnityEngine_Transform.set_position(pUVar5,value_00);
												if (*ppUVar13 != null) {
													pUVar5 = UnityEngine_GameObject.get_transform(*ppUVar13);
													if ((*ppWVar12 != null) && (pUVar5 != null)) {
														UnityEngine_Transform.SetParent(pUVar5,(*ppWVar12).root,true);
														if (*ppUVar13 != null) {
															pIVar4 = UnityEngine_GameObject.GetComponent<object>(*ppUVar13,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
															pSVar14 = System_Int32.ToString((int)&iStack_64);
															pMVar9 = 0x0;
															pSVar14 = System_String.Concat("Head",pSVar14);
															pIVar8 =  Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass25_0.<MakeModel>g__Target_0(__this_00,pSVar14, (UnityEngine_Vector3_o)(ZEXT412(0x3ee66666) << 0x20),pMVar9);
															if (pIVar4 != null) {
																pIVar4[2].klass = pIVar8;
																func_0x026009b8();
																pSVar14 = System_Int32.ToString((int)&iStack_64);
																pMVar9 = 0x0;
																pSVar14 = System_String.Concat("LHand",pSVar14);
																local_00.z = 0.25;
																local_00.x = -0.3;
																local_00.y = -0.05;
																pUVar5 = Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass25_0.<MakeModel>g__Target_0(__this_00,pSVar14,local_00,pMVar9);
																pIVar4[2].monitor = pUVar5;
																func_0x026009b8();
																pSVar14 = System_Int32.ToString((int)&iStack_64);
																pMVar9 = 0x0;
																pSVar14 = System_String.Concat("RHand",pSVar14);
																local_01.z = 0.25;
																local_01.x = 0.3;
																local_01.y = -0.05;
																pIVar8 =  Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass25_0.<MakeModel>g__Target_0(__this_00,pSVar14,local_01,pMVar9);
																pIVar4[3].klass = pIVar8;
																func_0x026009b8(pIVar4 + 3,pIVar8);
																handle = Wardraft_Combat_PlayerCombatState_var;
																if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																pSVar7 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
																if (pSVar7 != null) {
																	__this_01 =  (*(pSVar7.klass.vtable)._87_unknown.methodPtr) (pSVar7,"hideWhenDead",0x24, (pSVar7.klass.vtable)._87_unknown.method);
																	if (*ppUVar13 != null) {
																		pIVar4 = UnityEngine_GameObject.GetComponent<object>(*ppUVar13, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																		value =  func_0x02600adc(UnityEngine_GameObject___TypeInfo,0);
																		if (__this_01 != null) {
																			System_Reflection_FieldInfo.SetValue(__this_01,pIVar4,value);
																			UnityEngine_GameObject.SetActive(obj,true);
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			UnityEngine_Object.Destroy(obj);
																			if (*ppUVar13 != null) {
																				__this_02 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar13, 

																										Method_UnityEngine_GameObject_GetComponent<PlayerCombatState>__);
																				if ((*ppWVar12 != null) && (__this_02 != null)) {
																					Wardraft_Combat_PlayerCombatState.Init(__this_02,(*ppWVar12).core,iStack_64,local);
																					if ((*ppWVar12 != null) && (__this_03 = (*ppWVar12).models, __this_03 != null)) {
																						System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_03,iStack_64,__this_02,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
																						if (*ppWVar12 != null) {
																							str0 = (*ppWVar12).name;
																							pSVar14 = System_Int32.ToString((int)&iStack_64);
																							pSVar14 = System_String.Concat(str0,pSVar14);
																							__this_00.key = pSVar14;
																							func_0x026009b8();
																							__this_04 =  func_0x02600c80(System_Action<PlayerCombatState,_bool>_TypeInfo);
																							System_Action<object,_bool>.ctor(__this_04,__this_00, (longlong)

																										Method_Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass25_0_<MakeModel>b__1__,null);
																							Wardraft_Combat_PlayerCombatState.add_AliveChanged(__this_02,  __this_04);
																							return __this_02;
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
		LAB_02a19e4c:
		ThrowNullReferenceException();
	}

	private KillLatencySelfTest.W MakeWorld(string name, int actor, Vector3 origin, int[] everyone)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		char **ppcVar3;
		System_String_o *pSVar4;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Dev_FakeCombatServer_Client_o *pWVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		System_Func_int__GunData__o **ppSVar8;
		long lVar9;
		System_Action_int__bool__o *__this_02;
		System_Action_T1__T2__o *__this_03;
		System_Collections_Generic_List_KillLatencySelfTest_W__o *__this_04;
		ulong uVar10;
		Wardraft_Dev_KillLatencySelfTest_W_array *pWVar11;
		Il2CppObject *pIVar12;
		ulong uVar13;
		Il2CppClass *pIVar14;
		uint *puVar15;
		Il2CppType *pIVar16;
		Wardraft_Combat_ICombatTransport_o *transport;
		System_Func_int__GunData__o *__this_05;
		Wardraft_Dev_KillLatencySelfTest___c_o *object;
		undefined1 auVar17 [16];

		__this_00 =  func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass26_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].monitor = this;
			func_0x026009b8(&__this_00[1].monitor,this);
			auVar17 = func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_W_TypeInfo);
			pIVar14 = auVar17._0_8_;
			Wardraft_Dev_KillLatencySelfTest_W.ctor(pIVar14,auVar17._8_8_);
			if (pIVar14 != null) {
				ppcVar3 = &(pIVar14._1).name;
				*ppcVar3 = (char *)name;
				func_0x026009b8(ppcVar3,name);
				*(float *)&(pIVar14._1).namespaze = origin.x;
				*(float *)((long)&(pIVar14._1).namespaze + 4) = origin.y;
				*(float *)&(pIVar14._1).byval_arg.data = origin.z;
				pIVar12 = __this_00 + 1;
				pIVar12.klass = pIVar14;
				func_0x026009b8(pIVar12,pIVar14);
				pIVar14 = pIVar12.klass;
				pSVar4 = System_String.Concat("__KillLatency_",name);
				__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(__this_01,pSVar4);
				if ((__this_01 != null) && (pUVar5 = UnityEngine_GameObject.get_transform(__this_01), pIVar14 != null)) {
					puVar15 = &(pIVar14._1).this_arg.bits;
					*(UnityEngine_Transform_o **)puVar15 = pUVar5;
					func_0x026009b8(puVar15,pUVar5);
					if (this.server != null) {
						pIVar14 = pIVar12.klass;
						pWVar6 = Wardraft_Dev_FakeCombatServer.AddClient(this.server,actor);
						if (pIVar14 != null) {
							puVar15 = &(pIVar14._1).byval_arg.bits;
							*(Wardraft_Dev_FakeCombatServer_Client_o **)puVar15 = pWVar6;
							func_0x026009b8(puVar15,pWVar6);
							pIVar14 = pIVar12.klass;
							if (pIVar14 != null) {
								transport = *(Wardraft_Combat_ICombatTransport_o **)&(pIVar14._1).byval_arg.bits;
								pSVar4 = System_String.Concat("Combat-",name);
								pWVar7 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
								Wardraft_Combat_CombatNetwork.ctor(pWVar7,transport,pSVar4);
								if (pWVar7 != null) {
									(pWVar7._WorldOrigin_k__BackingField).x = origin.x;
									(pWVar7._WorldOrigin_k__BackingField).y = origin.y;
									(pWVar7._WorldOrigin_k__BackingField).z = origin.z;
									if ((Wardraft_Dev_KillLatencySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_05 = Wardraft_Dev_KillLatencySelfTest_<>c.__9__26_2;
									if (__this_05 == null) {
										if ((Wardraft_Dev_KillLatencySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										object = Wardraft_Dev_KillLatencySelfTest_<>c.__9;
										__this_05 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
										System_Func<int,_object>.ctor(__this_05,object, (longlong) Method_Wardraft_Dev_KillLatencySelfTest_<>c_<MakeWorld>b__26_2__, 0x0);
										ppSVar8 = &Wardraft_Dev_KillLatencySelfTest_<>c.__9__26_2;
										*ppSVar8 = __this_05;
										func_0x026009b8(ppSVar8,__this_05);
									}
									pWVar7.GunLookup = __this_05;
									func_0x026009b8(&pWVar7.GunLookup,__this_05);
									pIVar16 = &(pIVar14._1).this_arg;
									pIVar16.data = pWVar7;
									func_0x026009b8(pIVar16,pWVar7);
									pIVar14 = pIVar12.klass;
									if ((pIVar14 != null) && (lVar9 = *(long *)&(pIVar14._1).byval_arg.bits, lVar9 != 0)) {
										*(void **)(lVar9 + 0x20) = (pIVar14._1).this_arg.data;
										func_0x026009b8();
										if (pIVar12.klass != null) {
											pWVar7 = (pIVar12.klass._1).this_arg.data;
											__this_02 =  func_0x02600c80(System_Action<int,_bool>_TypeInfo);
											System_Action<int,_bool>.ctor(__this_02,__this_00, (longlong) Method_Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass26_0_<MakeWorld>b__0__,null);
											if (pWVar7 != null) {
												Wardraft_Combat_CombatNetwork.add_KillConfirmed(pWVar7,__this_02);
												if (actor == 1) {
													if (pIVar12.klass == null) goto LAB_02a1a438;
													pWVar7 = (pIVar12.klass._1).this_arg.data;
													__this_03 =  func_0x02600c80(System_Action<HitZone,_Gun>_TypeInfo);
													System_Action<ByteEnum,_object>.ctor(__this_03,__this_00, (longlong) Method_Wardraft_Dev_KillLatencySelfTest_<>c__DisplayClass26_0_<MakeWorld>b__1__,null);
													if (pWVar7 == null) goto LAB_02a1a438;
													Wardraft_Combat_CombatNetwork.add_HitLanded(pWVar7,__this_03);
												}
												if (everyone != null) {
													if (0 < (int)everyone.Length) {
														uVar13 = 0;
														uVar10 = everyone.Length & 0xffffffff;
														do {
															Wardraft_Dev_KillLatencySelfTest.MakeModel(this,pIVar12.klass,everyone[uVar13],everyone[uVar13] == actor,method);
															uVar1 = (uint)everyone.Length;
															uVar10 = (ulong)uVar1;
															uVar13 = uVar13 + 1;
														} while ((long)uVar13 < (long)(int)uVar1);
													}
													if (pIVar12.klass != null) {
														pWVar7 = (pIVar12.klass._1).this_arg.data;
														if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														Wardraft_Combat_ExplosionSystem.Attach(pWVar7);
														pMVar2 = Method_System_Collections_Generic_List<KillLatencySelfTest_W>_Add__;
														__this_04 = this.worlds;
														if (__this_04 != null) {
															pIVar14 = pIVar12.klass;
															pWVar11 = __this_04._items;
															__this_04._version = __this_04._version + 1;
															if (pWVar11 != null) {
																uVar1 = __this_04._size;
																if (uVar1 < (uint)pWVar11.Length) {
																	__this_04._size = uVar1 + 1;
																	pWVar11[(int)uVar1] = pIVar14;
																	func_0x026009b8(pWVar11.m_Items + (int)uVar1);
																}
																else {
																	System_Collections_Generic_List<object>.AddWithResize(__this_04, pIVar14, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
																}
																pIVar14 = pIVar12.klass;
																if ((pIVar14 != null) && (lVar9 = *(long *)&(pIVar14._1).byval_arg.bits, lVar9 != 0)) {
																	*(undefined1 *)(lVar9 + 0x28) = 1;
																	return pIVar14;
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
		LAB_02a1a438:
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
						if ((pUVar2 == null) || (this =  UnityEngine_Component.GetComponent<object>(pUVar2,  Method_UnityEngine_Component_GetComponent<Collider>__), this == null)) goto LAB_02a1a60c;
						UnityEngine_Collider.get_bounds(&UStack_40,this);
					}
					else {
						pUVar2 = UnityEngine_Component.get_transform(p);
						if (pUVar2 == null) goto LAB_02a1a60c;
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
		LAB_02a1a60c:
		ThrowNullReferenceException();
	}

	private void Fire(KillLatencySelfTest.W w, int target, int hitbox, GunData gun)
	{
		UnityEngine_LayerMask_o mask;
		bool bVar1;
		Wardraft_Combat_PlayerCombatState_o *p;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Weapons_Bullet_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float lifetime;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o initialVelocity;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Weapons_ShotContext_o WStack_a0;

		method_01 = (ulong)(uint)hitbox;
		if (w != null) {
			this = 0x0;
			if (w.models != null) {
				method_00 = Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__;
				p =  System_Collections_Generic_Dictionary<int,_object>.get_Item(w.models,target,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_get_Item__);
				if ((Wardraft_Dev_KillLatencySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KillLatencySelfTest_TypeInfo);
				}
				UVar11 = Wardraft_Dev_KillLatencySelfTest.HitboxCenter(p,hitbox,method_00);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar8 = UVar11.x + 0.0;
				fVar9 = UVar11.y + 0.05;
				fVar10 = UVar11.z + -2.5;
				UnityEngine_Physics.SyncTransforms();
				if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = UVar11.z - fVar10;
				fVar6 = UVar11.y - fVar9;
				fVar5 = UVar11.x - fVar8;
				WStack_a0.canDamage = false;
				WStack_a0._33_7_ = 0;
				WStack_a0.gun = 0x0;
				WStack_a0.data = 0x0;
				WStack_a0.origin.y = 0.0;
				WStack_a0.origin.z = 0.0;
				WStack_a0.sequence = 0;
				WStack_a0._18_2_ = 0;
				WStack_a0.origin.x = 0.0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(gun,null);
				if (!bVar1) {
					if (gun == null) {
		LAB_026d6500:
						ThrowNullReferenceException();
					}
					pWVar3 = gun.bulletPrefab;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
					if (!bVar1) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar4 = SQRT(fVar7 * fVar7 + fVar5 * fVar5 + fVar6 * fVar6);
						UVar11.y = fVar9;
						UVar11.x = fVar8;
						if (fVar4 <= 1e-05) {
							pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar5 = (pUVar2.zeroVector).x;
							fVar6 = (pUVar2.zeroVector).y;
							fVar7 = (pUVar2.zeroVector).z;
						}
						else {
							fVar5 = fVar5 / fVar4;
							fVar6 = fVar6 / fVar4;
							fVar7 = fVar7 / fVar4;
						}
						pWVar3 = gun.bulletPrefab;
						forward.y = fVar6;
						forward.x = fVar5;
						forward.z = fVar7;
						rotation = UnityEngine_Quaternion.LookRotation(forward);
						if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar11.z = fVar10;
						pWVar3 =  Wardraft_Effects_PrefabPool.Spawn<object>(pWVar3,UVar11,rotation,0x60,  Method_Wardraft_Effects_PrefabPool_Spawn<Bullet>__);
						fVar4 = gun.bulletSpeed;
						lifetime = gun.bulletLifetime;
						mask.m_Mask = (gun.bulletHitMask).m_Mask;
						WStack_a0.sequence = 0;
						WStack_a0._18_2_ = 0;
						WStack_a0.origin.x = 0.0;
						WStack_a0.gun = 0x0;
						WStack_a0.canDamage = false;
						WStack_a0._33_7_ = 0;
						WStack_a0.origin.y = 0.0;
						WStack_a0.origin.z = 0.0;
						WStack_a0.data = gun;
						func_0x026009b8(&WStack_a0,gun);
						WStack_a0._16_8_ = CONCAT44(fVar8,WStack_a0._16_4_) & 0xffffffffffff0000;
						WStack_a0.origin.z = fVar10;
						WStack_a0.origin.y = fVar9;
						WStack_a0.canDamage = true;
						if (pWVar3 == null) goto LAB_026d6500;
						initialVelocity.z = fVar7 * fVar4;
						initialVelocity.y = fVar6 * fVar4;
						initialVelocity.x = fVar5 * fVar4;
						Wardraft_Weapons_Bullet.Launch(pWVar3,initialVelocity,lifetime,mask,&WStack_a0,method_01);
					}
				}
				return;
			}
		}
		ThrowNullReferenceException(this);
	}

	private void Reset()
	{
		int length;
		System_Collections_Generic_Dictionary_string__ValueTuple_int__float___o *pSVar1;
		System_Int32_array *array;
		MethodInfo *extraout_x1;

		pSVar1 = this.deadSeen;
		this.hitFrame = -1;
		if (pSVar1 != null) {
			length = pSVar1._count;
			if (0 < length) {
				array = pSVar1._buckets;
				if (array == null) {
					ThrowNullReferenceException(0, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_Clear__);
				}
				System_Array.Clear(array,0,(int)array.Length);
				pSVar1._count = 0;
				pSVar1._freeList = -1;
				pSVar1._freeCount = 0;
				System_Array.Clear(pSVar1._entries,0,length);
			}
			pSVar1._version = pSVar1._version + 1;
			return;
		}
		ThrowNullReferenceException(0,method);
	}

	[IteratorStateMachine(typeof(KillLatencySelfTest.<WaitDead>d__30))]
	private IEnumerator WaitDead(string key, float max)
	{
		Wardraft_Dev_KillLatencySelfTest__WaitDead_d__30_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_<WaitDead>d__30_TypeInfo);
		Wardraft_Dev_KillLatencySelfTest_<WaitDead>d__30.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.key = key;
			func_0x026009b8(&__this_00.key,key);
			__this_00.max = max;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private float Ms(string key, float from)
	{
		bool bVar1;
		float fVar2;
		System_ValueTuple_int__float__o SStack_28;

		SStack_28.Item1 = 0;
		SStack_28.Item2 = 0.0;
		if (this.deadSeen != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<int,_float>>.TryGetValue(this.deadSeen, key,&SStack_28,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_TryGetValue__);
			fVar2 = (SStack_28.Item2 - from) * 1000.0;
			if (!bVar1) {
				fVar2 = -1.0;
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	private int Frames(string key)
	{
		bool bVar1;
		System_ValueTuple_int__float__o SStack_28;

		SStack_28.Item1 = 0;
		SStack_28.Item2 = 0.0;
		if (this.deadSeen != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<int,_float>>.TryGetValue(this.deadSeen, key,&SStack_28,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_TryGetValue__);
			if ((bVar1) && (-1 < this.hitFrame)) {
				SStack_28.Item1 = SStack_28.Item1 - this.hitFrame;
			}
			else {
				SStack_28.Item1 = -999;
			}
			return SStack_28.Item1;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(KillLatencySelfTest.<Respawn>d__33))]
	private IEnumerator Respawn(KillLatencySelfTest.W b)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_<Respawn>d__33_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_KillLatencySelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = b;
		func_0x026009b8(&__this_00[1].monitor,b);
		return __this_00;
	}

	[IteratorStateMachine(typeof(KillLatencySelfTest.<Test>d__34))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KillLatencySelfTest_<Test>d__34_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_KillLatencySelfTest_W__o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		MethodInfo *extraout_x1;

		this.OneWay = 0.12;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<KillLatencySelfTest_W>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<KillLatencySelfTest_W>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
		this.hitFrame = -1;
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_ValueTuple<int,_float>>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<int,_float>>__ctor__);
		this.deadSeen = __this_01;
		func_0x026009b8(&this.deadSeen,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_KillLatencySelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_KillLatencySelfTest_TypeInfo.static_fields,"");
		Wardraft_Dev_KillLatencySelfTest.keepSanity = true;
		return;
	}
}

