// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class NetworkDemoDriver.<>c // TypeDefIndex: 1306
{
	// Fields
	public static readonly NetworkDemoDriver.<>c <>9; // 0x0
	public static Func<Gun, bool> <>9__28_0; // 0x8
	public static Func<Gun, bool> <>9__29_0; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_NetworkDemoDriver___c_o *this;
		Wardraft_Dev_NetworkDemoDriver___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_NetworkDemoDriver_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo.static_fields;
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

	internal bool <GlockDemo>b__28_0(Gun g)
	{
		if ((g != null) && (g.data != null)) {
			return g.data.fireMode == 0;
		}
		ThrowNullReferenceException();
	}

	internal bool <Tec9Demo>b__29_0(Gun g)
	{
		if ((g != null) && (g.data != null)) {
			return g.data.fireMode == 1;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NetworkDemoDriver.<>c__DisplayClass24_0 // TypeDefIndex: 1307
{
	// Fields
	public MagazineType type; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <LoadMag>b__0(Magazine m)
	{
		bool bVar1;
		Wardraft_Interaction_Grabbable_o *__this_00;
		UnityEngine_Object_o *y;
		Wardraft_Weapons_MagazineWell_o *x;
		UnityEngine_Object_o *x_00;

		x_00 = m.type;
		y = this.type;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,y);
		if (bVar1) {
			x = m._InsertedInto_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				return false;
			}
			if (m._Rounds_k__BackingField < 1) {
				return false;
			}
			__this_00 = m._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar1) {
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
				if ((!bVar1) && (__this_00._HeldElsewhere_k__BackingField == false)) {
					return __this_00._CanBeGrabbed_k__BackingField != false;
				}
			}
			return false;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NetworkDemoDriver.<>c__DisplayClass27_0 // TypeDefIndex: 1308
{
	// Fields
	public Func<Gun, bool> kind; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <GunDemo>b__0(Gun g)
	{
		bool bVar1;
		ulong uVar2;
		Wardraft_Interaction_Grabbable_o *__this_00;
		System_Func_Gun__bool__o *pSVar3;

		pSVar3 = this.kind;
		if (pSVar3 != null) {
			uVar2 = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,g,pSVar3.method);
			if ((uVar2 & 1) == 0) {
				return false;
			}
			if (g != null) {
				__this_00 =  UnityEngine_Component.GetComponent<object>(g,  Method_UnityEngine_Component_GetComponent<Grabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
					if ((!bVar1) && (__this_00._HeldElsewhere_k__BackingField == false)) {
						return __this_00._CanBeGrabbed_k__BackingField != false;
					}
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NetworkDemoDriver.<>c__DisplayClass30_0 // TypeDefIndex: 1309
{
	// Fields
	public MagazineType type; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <TacticalReload>b__0(Magazine m)
	{
		bool bVar1;
		Wardraft_Interaction_Grabbable_o *__this_00;
		UnityEngine_Object_o *y;
		Wardraft_Weapons_MagazineWell_o *x;
		UnityEngine_Object_o *x_00;

		x_00 = m.type;
		y = this.type;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,y);
		if (bVar1) {
			x = m._InsertedInto_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				return false;
			}
			if (m._Rounds_k__BackingField < 1) {
				return false;
			}
			__this_00 = m._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar1) {
				bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
				if ((!bVar1) && (__this_00._HeldElsewhere_k__BackingField == false)) {
					return __this_00._CanBeGrabbed_k__BackingField != false;
				}
			}
			return false;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NetworkDemoDriver.<ClearSimulationNextFrame>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1310
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDemoDriver <>4__this; // 0x20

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
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Object_o *x_00;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar4;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			pWVar4 = this.__4__this;
			this.__1__state = -1;
			if (pWVar4 == null) {
		LAB_02a88220:
				ThrowNullReferenceException();
			}
			pWVar3 = pWVar4.right;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar2) {
				pWVar3 = pWVar4.right;
				if (pWVar3 == null) goto LAB_02a88220;
				(pWVar3._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar3._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar3._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar3._Simulated_k__BackingField).value.primary = false;
				(pWVar3._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar3._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar3._Simulated_k__BackingField).value.grip = 0.0;
			}
			pWVar3 = pWVar4.left;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar2) {
				pWVar3 = pWVar4.left;
				if (pWVar3 == null) goto LAB_02a88220;
				(pWVar3._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar3._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar3._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar3._Simulated_k__BackingField).value.primary = false;
				(pWVar3._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar3._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar3._Simulated_k__BackingField).value.grip = 0.0;
			}
			if (pWVar4.paused != false) {
				x = pWVar4.locomotion;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					x_00 = pWVar4.body;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
					if (bVar2) {
						if (pWVar4.body == null) goto LAB_02a88220;
						UnityEngine_Rigidbody.set_isKinematic(pWVar4.body,false);
					}
					if (pWVar4.locomotion == null) goto LAB_02a88220;
					UnityEngine_Behaviour.set_enabled(pWVar4.locomotion,true);
				}
			}
			bVar2 = false;
			pWVar4.paused = false;
		}
		else if (iVar1 == 1) {
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
			bVar2 = true;
		}
		else if (iVar1 == 0) {
			this.__2__current = 0x0;
			this.__1__state = -1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<ClearSimulationNextFrame>d__16_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<Fire>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1311
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float holdSeconds; // 0x20
	public NetworkDemoDriver <>4__this; // 0x28
	public int shots; // 0x30
	private int <i>5__2; // 0x34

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
		Il2CppObject *pIVar1;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar2;
		int iVar3;
		float seconds;
		undefined1 auVar4 [16];

		auVar4._8_8_ = method;
		auVar4._0_8_ = this;
		if ((uint)this.__1__state < 4) {
			pWVar2 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if (0.0 < this.holdSeconds) {
					if (pWVar2 != null) {
						Wardraft_Dev_NetworkDemoDriver.Set(pWVar2.right,1.0,1.0,false,false);
						seconds = this.holdSeconds;
						pIVar1 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar1,seconds);
						this.__2__current = pIVar1;
						func_0x026009b8(&this.__2__current,pIVar1);
						this.__1__state = 1;
						return true;
					}
					goto code_r0x02a88498;
				}
				iVar3 = 0;
				this._i_5__2 = 0;
				break;
			case 1:
				this.__1__state = -1;
				if (pWVar2 != null) {
					Wardraft_Dev_NetworkDemoDriver.Set(pWVar2.right,1.0,0.0,false,false);
					return false;
				}
				goto code_r0x02a88498;
			case 2:
				this.__1__state = -1;
				if (pWVar2 == null) goto code_r0x02a88498;
				Wardraft_Dev_NetworkDemoDriver.Set(pWVar2.right,1.0,0.0,false,false);
				pIVar1 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar1,0.3);
				this.__2__current = pIVar1;
				func_0x026009b8(&this.__2__current,pIVar1);
				iVar3 = 3;
				goto code_r0x02a88478;
			case 3:
				this.__1__state = -1;
				iVar3 = this._i_5__2 + 1;
				this._i_5__2 = iVar3;
			}
			if (iVar3 < this.shots) {
				if (pWVar2 == null) {
		code_r0x02a88498:
					ThrowNullReferenceException(auVar4._0_8_,auVar4._8_8_);
				}
				Wardraft_Dev_NetworkDemoDriver.Set(pWVar2.right,1.0,1.0,false,false);
				pIVar1 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar1,0.06);
				this.__2__current = pIVar1;
				func_0x026009b8(&this.__2__current,pIVar1);
				iVar3 = 2;
		code_r0x02a88478:
				this.__1__state = iVar3;
				return true;
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<Fire>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<GrabWith>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1312
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public NetworkDemoDriver <>4__this; // 0x28
	public Grabbable item; // 0x30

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
		Wardraft_Dev_NetworkDemoDriver_o *__this_00;
		bool bVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_IEnumerator_o *pSVar4;
		int iVar5;
		Wardraft_Interaction_Grabbable_o *__this_01;
		UnityEngine_Vector3_o to;
		UnityEngine_Quaternion_o value;

		bVar1 = false;
		iVar5 = -1;
		bVar2 = false;
		switch(this.__1__state) {
		case 0:
			__this_00 = this.__4__this;
			this.__1__state = -1;
			Wardraft_Dev_NetworkDemoDriver.Set(this.hand,0.0,0.0,false,false);
			if (((this.hand == null) || (pUVar3 = UnityEngine_Component.get_transform(this.hand), __this_00 == null)) || (value = Wardraft_Dev_NetworkDemoDriver.Facing(__this_00), pUVar3 == null)) {
		code_r0x02a886e4:
				ThrowNullReferenceException();
			}
			UnityEngine_Transform.set_rotation(pUVar3,value);
			if (this.item == null) goto code_r0x02a886e4;
			pUVar3 = this.item.snapPoint;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			__this_01 = this.item;
			if (__this_01 == null) goto code_r0x02a886e4;
			if (bVar2) {
				pUVar3 = __this_01.snapPoint;
			}
			else {
				pUVar3 = UnityEngine_Component.get_transform(__this_01);
			}
			if (pUVar3 == null) goto code_r0x02a886e4;
			to = UnityEngine_Transform.get_position(pUVar3);
			pSVar4 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_00,this.hand,to,0.25);
			this.__2__current = pSVar4;
			func_0x026009b8();
			iVar5 = 1;
			bVar2 = true;
			break;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 2;
			bVar2 = true;
			break;
		case 2:
			this.__1__state = -1;
			Wardraft_Dev_NetworkDemoDriver.Set(this.hand,1.0,0.0,false,false);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 3;
			bVar2 = true;
			break;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 4;
			bVar2 = true;
			break;
		case 4:
			break;
		default:
			goto LAB_02a886c8;
		}
		bVar1 = bVar2;
		this.__1__state = iVar5;
		LAB_02a886c8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<GrabWith>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<GunDemo>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1313
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Func<Gun, bool> kind; // 0x20
	public NetworkDemoDriver <>4__this; // 0x28
	public bool twoHanded; // 0x30
	public int shots; // 0x34
	public float holdSeconds; // 0x38
	private Gun <gun>5__2; // 0x40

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
		Wardraft_Dev_NetworkDemoDriver___c__DisplayClass27_0_o *__this_00;
		ulong uVar2;
		Wardraft_Interaction_Grabbable_o *item;
		Wardraft_Weapons_Gun_o *pWVar3;
		System_String_o *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		Il2CppObject *__this_01;
		System_Collections_IEnumerator_o *pSVar6;
		System_Func_T__bool__o *ok;
		Wardraft_Weapons_Gun_o *extraout_x1;
		int iVar7;
		System_Func_Gun__bool__o *pSVar8;
		Wardraft_Dev_NetworkDemoDriver_o *__this_02;
		Wardraft_Weapons_Gun_o **ppWVar9;
		Wardraft_Weapons_Gun_o *y;
		Wardraft_Weapons_GunForegrip_o *pWVar10;
		Wardraft_Interaction_HandGrabber_o *pWVar11;
		System_Func_Gun__bool__o **ppSVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o to;
		UnityEngine_Vector3_o to_00;
		UnityEngine_Quaternion_o UVar15;

		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass27_0_TypeInfo);
			Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass27_0.ctor(__this_00);
			if (__this_00 == null) goto code_r0x02a88e18;
			ppSVar12 = &__this_00.kind;
			*ppSVar12 = this.kind;
			func_0x026009b8(ppSVar12);
			if (__this_02 == null) goto code_r0x02a88e18;
			pWVar3 = Wardraft_Dev_NetworkDemoDriver.HeldGun(__this_02);
			ppWVar9 = &this._gun_5__2;
			*ppWVar9 = pWVar3;
			func_0x026009b8(ppWVar9,pWVar3);
			pWVar3 = *ppWVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar1) {
				pSVar8 = *ppSVar12;
				if (pSVar8 == null) goto code_r0x02a88e18;
				uVar2 = (*(code *)pSVar8.invoke_impl)(pSVar8.method_code,*ppWVar9,pSVar8.method);
				if ((uVar2 & 1) != 0) goto code_r0x02a88a20;
			}
			Wardraft_Dev_NetworkDemoDriver.StopHands(__this_02);
			pUVar5 = __this_02.head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (bVar1) {
				pUVar5 = __this_02.head;
			}
			else {
				pUVar5 = UnityEngine_Component.get_transform(__this_02);
			}
			if (pUVar5 != null) {
				UVar13 = UnityEngine_Transform.get_position(pUVar5);
				ok = func_0x02600c80(System_Func<Gun,_bool>_TypeInfo);
				System_Func<object,_bool>.ctor(ok,__this_00, (longlong) Method_Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass27_0_<GunDemo>b__0__, 0x0);
				pWVar3 =  Wardraft_Dev_NetworkDemoDriver.Nearest<object>(UVar13,ok, Method_Wardraft_Dev_NetworkDemoDriver_Nearest<Gun>__);
				*ppWVar9 = pWVar3;
				func_0x026009b8(ppWVar9,pWVar3);
				pWVar3 = *ppWVar9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
				if (bVar1) {
					pSVar4 = "[Demo] No free gun of that kind.";
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar4 = "[Demo] No free gun of that kind.";
					}
		code_r0x02a88dac:
					UnityEngine_Debug.Log(pSVar4);
					return false;
				}
				if ((*ppWVar9 != null) && (pUVar5 = UnityEngine_Component.get_transform(*ppWVar9), pUVar5 != null)) {
					UVar13 = UnityEngine_Transform.get_position(pUVar5);
					Wardraft_Dev_NetworkDemoDriver.ParkNear(__this_02,UVar13);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			goto code_r0x02a88e18;
		case 1:
			this.__1__state = -1;
			if ((__this_02 == null) || (this._gun_5__2 == null)) goto code_r0x02a88e18;
			pWVar11 = __this_02.right;
			item =  UnityEngine_Component.GetComponent<object>(this._gun_5__2, Method_UnityEngine_Component_GetComponent<Grabbable>__);
			pSVar6 = Wardraft_Dev_NetworkDemoDriver.GrabWith(__this_02,pWVar11,item);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar7 = 2;
			goto code_r0x02a88c10;
		case 2:
			this.__1__state = -1;
			if (__this_02 == null) goto code_r0x02a88e18;
			pWVar3 = Wardraft_Dev_NetworkDemoDriver.HeldGun(__this_02);
			y = this._gun_5__2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,y);
			if (!bVar1) {
				if (__this_02.right != null) {
					pUVar5 = UnityEngine_Component.get_transform(__this_02.right);
					UVar15 = Wardraft_Dev_NetworkDemoDriver.Facing(__this_02);
					if (pUVar5 != null) {
						UnityEngine_Transform.set_rotation(pUVar5,UVar15);
						if (__this_02.head != null) {
							pWVar11 = __this_02.right;
							UVar13 = UnityEngine_Transform.get_position(__this_02.head);
							UVar15 = Wardraft_Dev_NetworkDemoDriver.Facing(__this_02);
							UVar14.z = 0.4;
							UVar14.x = 0.15;
							UVar14.y = -0.25;
							UVar14 = UnityEngine_Quaternion.op_Multiply(UVar15,UVar14);
							to_00.x = UVar13.x + UVar14.x;
							to_00.y = UVar13.y + UVar14.y;
							to_00.z = UVar13.z + UVar14.z;
							pSVar6 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_02,pWVar11,to_00,0.3);
							this.__2__current = pSVar6;
							func_0x026009b8(&this.__2__current,pSVar6);
							iVar7 = 3;
							goto code_r0x02a88c10;
						}
					}
				}
				goto code_r0x02a88e18;
			}
			if (this._gun_5__2 == null) goto code_r0x02a88e18;
			pSVar4 = UnityEngine_Object.get_name(this._gun_5__2);
			pSVar4 = System_String.Concat("[Demo] Couldn't grab ",pSVar4);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			goto code_r0x02a88dac;
		case 3:
			this.__1__state = -1;
			if (__this_02 == null) goto code_r0x02a88e18;
		code_r0x02a88a20:
			pSVar6 = Wardraft_Dev_NetworkDemoDriver.LoadMag(__this_02,this._gun_5__2);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar7 = 4;
			goto code_r0x02a88c10;
		case 4:
			method = this._gun_5__2;
			this.__1__state = -1;
			if (method == null) goto code_r0x02a88e18;
			if ((method)._HasRoundChambered_k__BackingField == false) {
				if (__this_02 != null) {
					pSVar6 = Wardraft_Dev_NetworkDemoDriver.RackSlide(__this_02,method);
					this.__2__current = pSVar6;
					func_0x026009b8(&this.__2__current,pSVar6);
					iVar7 = 5;
					goto code_r0x02a88c10;
				}
				goto code_r0x02a88e18;
			}
			break;
		case 5:
			this.__1__state = -1;
			break;
		case 6:
			this.__1__state = -1;
			if (__this_02 != null) {
				Wardraft_Dev_NetworkDemoDriver.Set(__this_02.left,1.0,0.0,false,false);
				__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_01,0.3);
				this.__2__current = __this_01;
				func_0x026009b8(&this.__2__current,__this_01);
				iVar7 = 7;
				goto code_r0x02a88c10;
			}
			goto code_r0x02a88e18;
		case 7:
			this.__1__state = -1;
			goto code_r0x02a88be4;
		case 8:
			this.__1__state = -1;
			return false;
		}
		if (this.twoHanded != false) {
			if (this._gun_5__2 == null) goto code_r0x02a88e18;
			pWVar10 = this._gun_5__2.foregrip;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar1) {
				if (((this._gun_5__2 != null) && (pWVar10 = this._gun_5__2.foregrip, pWVar10 != null)) && (pUVar5 = UnityEngine_Component.get_transform(pWVar10), pUVar5 != null)) {
					UVar13 = UnityEngine_Transform.get_position(pUVar5);
					if (((this._gun_5__2 == null) || (pWVar10 = this._gun_5__2.foregrip, pWVar10 == null)) || (pUVar5 = UnityEngine_Component.get_transform(pWVar10), pUVar5 == null)) goto code_r0x02a88e18;
					UVar14 = UnityEngine_Transform.get_forward(pUVar5);
					if (__this_02 == null) goto code_r0x02a88e18;
					to.z = UVar13.z + UVar14.z * 0.05;
					to.y = UVar13.y + UVar14.y * 0.05;
					to.x = UVar13.x + UVar14.x * 0.05;
					pSVar6 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_02,__this_02.left,to,0.2);
					this.__2__current = pSVar6;
					func_0x026009b8(&this.__2__current,pSVar6);
					iVar7 = 6;
					goto code_r0x02a88c10;
				}
				goto code_r0x02a88e18;
			}
		}
		code_r0x02a88be4:
		if (__this_02 != null) {
			pSVar6 = Wardraft_Dev_NetworkDemoDriver.Fire(__this_02,this.shots,this.holdSeconds);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			iVar7 = 8;
		code_r0x02a88c10:
			this.__1__state = iVar7;
			return true;
		}
		code_r0x02a88e18:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<GunDemo>d__27_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<LoadMag>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1314
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public NetworkDemoDriver <>4__this; // 0x28
	private Magazine <mag>5__2; // 0x30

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
		Wardraft_Dev_NetworkDemoDriver___c__DisplayClass24_0_o *__this_00;
		System_Func_T__bool__o *ok;
		System_String_o *pSVar2;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_IEnumerator_o *pSVar4;
		Il2CppObject *__this_01;
		MethodInfo *extraout_x1;
		int iVar5;
		Wardraft_Weapons_MagazineWell_o *pWVar6;
		Wardraft_Dev_NetworkDemoDriver_o *__this_02;
		Wardraft_Weapons_Magazine_o **ppWVar7;
		Wardraft_Interaction_HandGrabber_o *hand;
		Wardraft_Weapons_Magazine_o *pWVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o to;

		if (4 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass24_0_TypeInfo,method);
			Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass24_0.ctor(__this_00);
			if (this.gun != null) {
				pWVar6 = this.gun.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
				if (bVar1) {
					return false;
				}
				if ((this.gun != null) && (pWVar6 = this.gun.magazineWell, pWVar6 != null)) {
					pWVar8 = pWVar6._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
					if (bVar1) {
						return false;
					}
					if (((this.gun != null) && (pWVar6 = this.gun.magazineWell, pWVar6 != null)) && (__this_00 != null)) {
						__this_00.type = pWVar6.acceptedType;
						func_0x026009b8();
						if ((this.gun != null) && (pUVar3 = UnityEngine_Component.get_transform(this.gun), pUVar3 != null)) {
							UVar9 = UnityEngine_Transform.get_position(pUVar3);
							ok = func_0x02600c80(System_Func<Magazine,_bool>_TypeInfo);
							System_Func<object,_bool>.ctor(ok,__this_00, (longlong) Method_Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass24_0_<LoadMag>b__0__, 0x0);
							pWVar8 =  Wardraft_Dev_NetworkDemoDriver.Nearest<object>(UVar9,ok, Method_Wardraft_Dev_NetworkDemoDriver_Nearest<Magazine>__);
							ppWVar7 = &this._mag_5__2;
							*ppWVar7 = pWVar8;
							func_0x026009b8(ppWVar7);
							pWVar8 = *ppWVar7;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
							if (bVar1) {
								if (this.gun != null) {
									pSVar2 = UnityEngine_Object.get_name(this.gun);
									pSVar2 = System_String.Concat("[Demo] No free mag for ",pSVar2);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar2);
									return false;
								}
							}
							else if ((__this_02 != null) && (*ppWVar7 != null)) {
								pSVar4 = Wardraft_Dev_NetworkDemoDriver.GrabWith(__this_02,__this_02.left,(*ppWVar7)._Grabbable_k__BackingField);
								this.__2__current = pSVar4;
								func_0x026009b8(&this.__2__current,pSVar4);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((__this_02 != null) && (__this_02.left != null)) {
				if (__this_02.left._Held_k__BackingField == null)
				{
					return false;
				}
				if (((this.gun != null) && (pWVar6 = this.gun.magazineWell, pWVar6 != null)) && (pUVar3 = pWVar6.socket, pUVar3 != null)) {
					UVar9 = UnityEngine_Transform.get_position(pUVar3);
					if ((this._mag_5__2 != null) && (pUVar3 = UnityEngine_Component.get_transform(this._mag_5__2), pUVar3 != null)) {
						UVar10 = UnityEngine_Transform.get_position(pUVar3);
						hand = __this_02.left;
						if ((hand != null) && (pUVar3 = UnityEngine_Component.get_transform(hand), pUVar3 != null)) {
							UVar11 = UnityEngine_Transform.get_position(pUVar3);
							to.x = (UVar9.x - UVar10.x) + UVar11.x;
							to.y = (UVar9.y - UVar10.y) + UVar11.y;
							to.z = (UVar9.z - UVar10.z) + UVar11.z;
							pSVar4 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_02,hand,to,0.3);
							this.__2__current = pSVar4;
							func_0x026009b8(&this.__2__current,pSVar4);
							iVar5 = 2;
							goto code_r0x02a89270;
						}
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			__this_01 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(__this_01,0.2);
			this.__2__current = __this_01;
			func_0x026009b8(&this.__2__current,__this_01);
			this.__1__state = 3;
			return true;
		case 3:
			this.__1__state = -1;
			if (__this_02 != null) {
				Wardraft_Dev_NetworkDemoDriver.Set(__this_02.left,0.0,0.0,false,false);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 4;
		code_r0x02a89270:
				this.__1__state = iVar5;
				return true;
			}
			break;
		case 4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<LoadMag>d__24_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<MoveHand>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1315
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public Vector3 to; // 0x28
	public float seconds; // 0x34
	private Vector3 <from>5__2; // 0x38
	private float <t>5__3; // 0x44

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
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		if (this.__1__state == 1) {
			fVar2 = this._t_5__3;
			this.__1__state = -1;
			fVar7 = UnityEngine_Time.get_deltaTime();
			fVar2 = fVar2 + fVar7;
			this._t_5__3 = fVar2;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((this.hand == null) || (pUVar1 = UnityEngine_Component.get_transform(this.hand), pUVar1 == null)) goto LAB_02a8947c;
			UVar8 = UnityEngine_Transform.get_position(pUVar1);
			(this._from_5__2).x = UVar8.x;
			(this._from_5__2).y = UVar8.y;
			(this._from_5__2).z = UVar8.z;
			this._t_5__3 = 0.0;
			fVar2 = 0.0;
		}
		if (this.hand != null) {
			fVar7 = this.seconds;
			pUVar1 = UnityEngine_Component.get_transform(this.hand);
			if (fVar2 < fVar7) {
				fVar2 = this._t_5__3 / this.seconds;
				fVar7 = fVar2;
				if (1.0 < fVar2) {
					fVar7 = 1.0;
				}
				if (fVar2 < 0.0) {
					fVar7 = 0.0;
				}
				if (pUVar1 != null) {
					uVar3 = (this._from_5__2).x;
					uVar4 = (this._from_5__2).y;
					fVar2 = (this._from_5__2).z;
					uVar5 = (this.to).x;
					uVar6 = (this.to).y;
					UVar8.x = (float)uVar3 + ((float)uVar5 - (float)uVar3) * fVar7;
					UVar8.z = fVar2 + fVar7 * ((this.to).z - fVar2);
					UVar8.y = (float)uVar4 + ((float)uVar6 - (float)uVar4) * fVar7;
					UnityEngine_Transform.set_position(pUVar1,UVar8);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			else if (pUVar1 != null) {
				UnityEngine_Transform.set_position(pUVar1,this.to);
				return false;
			}
		}
		LAB_02a8947c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<MoveHand>d__19_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<Press>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1316
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber hand; // 0x20
	public bool primary; // 0x28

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
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		float fVar3;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			pWVar2 = this.hand;
			this.__1__state = -1;
			if (pWVar2 == null) goto LAB_02a895d8;
			fVar3 = 0.0;
			if (pWVar2._Held_k__BackingField != null) {
				fVar3 = 1.0;
			}
			Wardraft_Dev_NetworkDemoDriver.Set(pWVar2,fVar3,0.0,false,false);
		}
		else {
			if (iVar1 == 1) {
				this.__2__current = 0x0;
				this.__1__state = -1;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
			}
			if (iVar1 == 0) {
				pWVar2 = this.hand;
				this.__1__state = -1;
				if (pWVar2 != null) {
					fVar3 = 0.0;
					if (pWVar2._Held_k__BackingField != null) {
						fVar3 = 1.0;
					}
					Wardraft_Dev_NetworkDemoDriver.Set(pWVar2,fVar3,0.0,this.primary,this.primary == false);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
		LAB_02a895d8:
				ThrowNullReferenceException();
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<Press>d__32_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<RackSlide>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1317
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Gun gun; // 0x20
	public NetworkDemoDriver <>4__this; // 0x28
	private Vector3 <back>5__2; // 0x30
	private int <i>5__3; // 0x3C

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
		UnityEngine_Transform_o *pUVar2;
		Il2CppObject *pIVar3;
		System_Collections_IEnumerator_o *pSVar4;
		MethodInfo *extraout_x1;
		int iVar5;
		Wardraft_Dev_NetworkDemoDriver_o *__this_00;
		Wardraft_Weapons_GunSlide_o *pWVar6;
		Wardraft_Interaction_HandGrabber_o *hand;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;

		if ((uint)this.__1__state < 7) {
			__this_00 = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -1;
				if (this.gun == null) goto code_r0x02a89998;
				pWVar6 = this.gun.slide;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
				if (!bVar1) {
					if ((this.gun != null) && (__this_00 != null)) {
						pWVar6 = this.gun.slide;
						Wardraft_Dev_NetworkDemoDriver.Set(__this_00.left,0.0,0.0,false,false);
						if (__this_00.left != null) {
							pUVar2 = UnityEngine_Component.get_transform(__this_00.left);
							value_00 = Wardraft_Dev_NetworkDemoDriver.Facing(__this_00);
							if ((pUVar2 != null) && (UnityEngine_Transform.set_rotation(pUVar2,value_00), pWVar6 != null)) {
								hand = __this_00.left;
								pUVar2 = UnityEngine_Component.get_transform(pWVar6);
								if (pUVar2 != null) {
									UVar7 = UnityEngine_Transform.get_position(pUVar2);
									pSVar4 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_00,hand,UVar7,0.2);
									this.__2__current = pSVar4;
									func_0x026009b8(&this.__2__current,pSVar4);
									this.__1__state = 1;
									return true;
								}
							}
						}
					}
					goto code_r0x02a89998;
				}
				goto LAB_02a896f4;
			case 1:
				this.__1__state = -1;
				if (__this_00 == null) goto code_r0x02a89998;
				Wardraft_Dev_NetworkDemoDriver.Set(__this_00.left,1.0,0.0,false,false);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 2;
				break;
			case 2:
				this.__2__current = 0x0;
				this.__1__state = -1;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 3;
				break;
			case 3:
				this.__1__state = -1;
				if ((this.gun == null) || (pUVar2 = UnityEngine_Component.get_transform(this.gun), pUVar2 == null)) goto code_r0x02a89998;
				UVar7 = UnityEngine_Transform.get_forward(pUVar2);
				(this._back_5__2).x = -UVar7.x;
				(this._back_5__2).y = -UVar7.y;
				(this._back_5__2).z = -UVar7.z;
				this._i_5__3 = 0;
		code_r0x02a897b8:
				if (((__this_00 == null) || (__this_00.left == null)) || (pUVar2 = UnityEngine_Component.get_transform(__this_00.left), pUVar2 == null)) {
		code_r0x02a89998:
					ThrowNullReferenceException();
				}
				UVar7 = UnityEngine_Transform.get_position(pUVar2);
				value.x = UVar7.x + (this._back_5__2).x * 0.008;
				value.y = UVar7.y + (this._back_5__2).y * 0.008;
				value.z = UVar7.z + (this._back_5__2).z * 0.008;
				UnityEngine_Transform.set_position(pUVar2,value);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 4;
				break;
			case 4:
				this.__1__state = -1;
				iVar5 = this._i_5__3 + 1;
				this._i_5__3 = iVar5;
				if (iVar5 < 0xc) goto code_r0x02a897b8;
				pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
				UnityEngine_WaitForSeconds.ctor(pIVar3,0.1);
				this.__2__current = pIVar3;
				func_0x026009b8(&this.__2__current,pIVar3);
				iVar5 = 5;
				break;
			case 5:
				this.__1__state = -1;
				if (__this_00 == null) goto code_r0x02a89998;
				Wardraft_Dev_NetworkDemoDriver.Set(__this_00.left,0.0,0.0,false,false);
				pIVar3 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar3,0.25);
				this.__2__current = pIVar3;
				func_0x026009b8(&this.__2__current,pIVar3);
				iVar5 = 6;
				break;
			case 6:
				this.__1__state = -1;
				return false;
			}
			this.__1__state = iVar5;
			bVar1 = true;
		}
		else {
		LAB_02a896f4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<RackSlide>d__25_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<TacticalReload>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1318
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDemoDriver <>4__this; // 0x20
	private NetworkDemoDriver.<>c__DisplayClass30_0 <>8__1; // 0x28
	private Gun <gun>5__2; // 0x30
	private Magazine <mag>5__3; // 0x38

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
		Wardraft_Weapons_Gun_o *pWVar2;
		System_Func_T__bool__o *ok;
		UnityEngine_Transform_o *pUVar3;
		System_Collections_IEnumerator_o *pSVar4;
		Il2CppObject *pIVar5;
		MethodInfo *extraout_x1;
		int iVar6;
		Wardraft_Weapons_MagazineWell_o *pWVar7;
		Wardraft_Dev_NetworkDemoDriver_o *__this_00;
		Wardraft_Weapons_Gun_o **ppWVar8;
		Wardraft_Dev_NetworkDemoDriver___c__DisplayClass30_0_o *pWVar9;
		Wardraft_Weapons_Magazine_o **ppWVar10;
		Wardraft_Weapons_Magazine_o *pWVar11;
		Wardraft_Interaction_HandGrabber_o *pWVar12;
		UnityEngine_Vector3_o to;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o to_00;

		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar9 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass30_0_TypeInfo,method);
			Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass30_0.ctor(pWVar9);
			this.__8__1 = pWVar9;
			func_0x026009b8(&this.__8__1,pWVar9);
			if (__this_00 != null) {
				pWVar2 = Wardraft_Dev_NetworkDemoDriver.HeldGun(__this_00);
				ppWVar8 = &this._gun_5__2;
				*ppWVar8 = pWVar2;
				func_0x026009b8(ppWVar8,pWVar2);
				pWVar2 = *ppWVar8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
				if (bVar1) {
					return false;
				}
				if (*ppWVar8 != null) {
					pWVar7 = (*ppWVar8).magazineWell;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar7,null);
					if (bVar1) {
						return false;
					}
					Wardraft_Dev_NetworkDemoDriver.Set(__this_00.left,0.0,0.0,false,false);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if (((this._gun_5__2 != null) && (pWVar7 = this._gun_5__2.magazineWell, pWVar7 != null)) && (this.__8__1 != null)) {
				this.__8__1.type = pWVar7.acceptedType;
				func_0x026009b8();
				if ((this._gun_5__2 != null) && (pUVar3 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar3 != null)) {
					UVar13 = UnityEngine_Transform.get_position(pUVar3);
					pWVar9 = this.__8__1;
					ok = func_0x02600c80(System_Func<Magazine,_bool>_TypeInfo);
					System_Func<object,_bool>.ctor(ok,pWVar9, (longlong) Method_Wardraft_Dev_NetworkDemoDriver_<>c__DisplayClass30_0_<TacticalReload>b__0__,null);
					pWVar11 =  Wardraft_Dev_NetworkDemoDriver.Nearest<object>(UVar13,ok,  Method_Wardraft_Dev_NetworkDemoDriver_Nearest<Magazine>__);
					ppWVar10 = &this._mag_5__3;
					*ppWVar10 = pWVar11;
					func_0x026009b8(ppWVar10);
					pWVar11 = *ppWVar10;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar11,null);
					if (bVar1) {
						return false;
					}
					if ((__this_00 != null) && (*ppWVar10 != null)) {
						pSVar4 = Wardraft_Dev_NetworkDemoDriver.GrabWith(__this_00,__this_00.left,(*ppWVar10)._Grabbable_k__BackingField);
						this.__2__current = pSVar4;
						func_0x026009b8(&this.__2__current,pSVar4);
						iVar6 = 2;
						goto code_r0x02a89fbc;
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((this._gun_5__2 == null) || (pWVar7 = this._gun_5__2.magazineWell, pWVar7 == null)) break;
			pWVar11 = pWVar7._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar11,null);
			if (bVar1) {
				if ((((this._gun_5__2 != null) && (pWVar7 = this._gun_5__2.magazineWell, pWVar7 != null)) && (pWVar11 = pWVar7._Current_k__BackingField, pWVar11 != null)) && (pUVar3 = UnityEngine_Component.get_transform(pWVar11), pUVar3 != null)) {
					UVar13 = UnityEngine_Transform.get_position(pUVar3);
					if ((this._mag_5__3 != null) && (pUVar3 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar3 != null)) {
						UVar14 = UnityEngine_Transform.get_position(pUVar3);
						if ((__this_00 != null) && ((pWVar12 = __this_00.left, pWVar12 != 0x0 && (pUVar3 = UnityEngine_Component.get_transform(pWVar12), pUVar3 != null)))) {
							UVar15 = UnityEngine_Transform.get_position(pUVar3);
							to.x = (UVar13.x - UVar14.x) + UVar15.x;
							to.y = (UVar13.y - UVar14.y) + UVar15.y;
							to.z = (UVar13.z - UVar14.z) + UVar15.z;
							pSVar4 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_00,pWVar12,to,0.25);
							this.__2__current = pSVar4;
							func_0x026009b8(&this.__2__current,pSVar4);
							iVar6 = 3;
							goto code_r0x02a89fbc;
						}
					}
				}
				break;
			}
			goto code_r0x02a89f04;
		case 3:
			this.__1__state = -1;
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.1);
			this.__2__current = pIVar5;
			func_0x026009b8(&this.__2__current,pIVar5);
			iVar6 = 4;
			goto code_r0x02a8a004;
		case 4:
			this.__1__state = -1;
			if (((__this_00 == null) || (pWVar12 = __this_00.left, pWVar12 == null)) || (pUVar3 = UnityEngine_Component.get_transform(pWVar12), pUVar3 == null)) break;
			UVar13 = UnityEngine_Transform.get_position(pUVar3);
			if ((this._gun_5__2 == null) || (pUVar3 = UnityEngine_Component.get_transform(this._gun_5__2), pUVar3 == null)) break;
			UVar14 = UnityEngine_Transform.get_up(pUVar3);
			UVar15.x = UVar13.x - UVar14.x * 0.15;
			UVar15.y = UVar13.y - UVar14.y * 0.15;
			UVar15.z = UVar13.z - UVar14.z * 0.15;
			pSVar4 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_00,pWVar12,UVar15,0.2);
			this.__2__current = pSVar4;
			func_0x026009b8(&this.__2__current,pSVar4);
			iVar6 = 5;
			goto code_r0x02a89fbc;
		case 5:
			this.__1__state = -1;
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.45);
			this.__2__current = pIVar5;
			func_0x026009b8(&this.__2__current,pIVar5);
			iVar6 = 6;
			goto code_r0x02a8a004;
		case 6:
			this.__1__state = -1;
		code_r0x02a89f04:
			if (((this._gun_5__2 != null) && (pWVar7 = this._gun_5__2.magazineWell, pWVar7 != null)) && (pUVar3 = pWVar7.socket, pUVar3 != null)) {
				UVar13 = UnityEngine_Transform.get_position(pUVar3);
				if ((this._mag_5__3 != null) && (pUVar3 = UnityEngine_Component.get_transform(this._mag_5__3), pUVar3 != null)) {
					UVar14 = UnityEngine_Transform.get_position(pUVar3);
					if ((__this_00 != null) && ((pWVar12 = __this_00.left, pWVar12 != 0x0 && (pUVar3 = UnityEngine_Component.get_transform(pWVar12), pUVar3 != null)))) {
						UVar15 = UnityEngine_Transform.get_position(pUVar3);
						to_00.x = (UVar13.x - UVar14.x) + UVar15.x;
						to_00.y = (UVar13.y - UVar14.y) + UVar15.y;
						to_00.z = (UVar13.z - UVar14.z) + UVar15.z;
						pSVar4 = Wardraft_Dev_NetworkDemoDriver.MoveHand(__this_00,pWVar12,to_00,0.25);
						this.__2__current = pSVar4;
						func_0x026009b8(&this.__2__current,pSVar4);
						iVar6 = 7;
		code_r0x02a89fbc:
						this.__1__state = iVar6;
						return true;
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.2);
			this.__2__current = pIVar5;
			func_0x026009b8(&this.__2__current,pIVar5);
			iVar6 = 8;
		code_r0x02a8a004:
			this.__1__state = iVar6;
			return true;
		case 8:
			this.__1__state = -1;
			if (__this_00 != null) {
				Wardraft_Dev_NetworkDemoDriver.Set(__this_00.left,0.0,0.0,false,false);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<TacticalReload>d__30_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<Throw>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1319
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDemoDriver <>4__this; // 0x20
	private Vector3 <dir>5__2; // 0x28
	private int <i>5__3; // 0x34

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
		Wardraft_Interaction_HandGrabber_o *hand;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Dev_NetworkDemoDriver_o *__this_01;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o rotation;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
			return false;
		}
		__this_01 = this.__4__this;
		if (iVar1 == 1) {
			this.__1__state = -1;
			iVar1 = this._i_5__3 + 1;
			this._i_5__3 = iVar1;
			if (__this_01 == null) goto LAB_02a8a268;
			hand = __this_01.right;
			if (7 < iVar1) {
				Wardraft_Dev_NetworkDemoDriver.Set(hand,0.0,0.0,false,false);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				return true;
			}
		LAB_02a8a19c:
			if ((hand == null) || (__this_00 = UnityEngine_Component.get_transform(hand), __this_00 == null)) {
		LAB_02a8a268:
				ThrowNullReferenceException();
			}
			UVar7 = UnityEngine_Transform.get_position(__this_00);
			fVar4 = (this._dir_5__2).x;
			fVar5 = (this._dir_5__2).y;
			fVar6 = (this._dir_5__2).z;
			fVar3 = UnityEngine_Time.get_deltaTime();
			fVar3 = fVar3 * 3.5;
			value.x = UVar7.x + fVar4 * fVar3;
			value.y = UVar7.y + fVar5 * fVar3;
			value.z = UVar7.z + fVar6 * fVar3;
			UnityEngine_Transform.set_position(__this_00,value);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			this.__1__state = 1;
		}
		else {
			if (iVar1 == 0) {
				this.__1__state = -1;
				if ((__this_01 == null) || (__this_01.right == null)) goto LAB_02a8a268;
				if (__this_01.right._Held_k__BackingField != null) {
					Wardraft_Dev_NetworkDemoDriver.Pause(__this_01);
					rotation = Wardraft_Dev_NetworkDemoDriver.Facing(__this_01);
					UVar7.z = 1.0;
					UVar7.x = 0.0;
					UVar7.y = 0.5;
					UVar7 = UnityEngine_Quaternion.op_Multiply(rotation,UVar7);
					(this._dir_5__2).x = UVar7.x;
					(this._dir_5__2).y = UVar7.y;
					(this._dir_5__2).z = UVar7.z;
					this._i_5__3 = 0;
					hand = __this_01.right;
					goto LAB_02a8a19c;
				}
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<Throw>d__31_System_Collections_IEnumerator_Reset__);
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
private sealed class NetworkDemoDriver.<Wrap>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1320
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public IEnumerator routine; // 0x20
	public NetworkDemoDriver <>4__this; // 0x28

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
		UnityEngine_Coroutine_o **ppUVar1;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			ppUVar1 = &this.__4__this.running;
			*ppUVar1 = 0x0;
			func_0x026009b8(ppUVar1,0);
		}
		else if (this.__1__state == 0) {
			this.__2__current = this.routine;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_NetworkDemoDriver_<Wrap>d__12_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class NetworkDemoDriver : MonoBehaviour // TypeDefIndex: 1321
{
	// Fields
	private HandGrabber right; // 0x20
	private HandGrabber left; // 0x28
	private Player locomotion; // 0x30
	private Rigidbody body; // 0x38
	private Transform rig; // 0x40
	private Transform head; // 0x48
	private bool paused; // 0x50
	private Coroutine running; // 0x58

	// Methods

	private void Start()
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isEditor();
		if (!bVar1) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Debug.get_isDebugBuild();
			if (!bVar1) {
				if (pcRam0000000005e1ad28 == (code *)0x0) {
					pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam0000000005e1ad28)(this,0);
				return;
			}
		}
		return;
	}

	private bool Resolve()
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Rigidbody_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Interaction_HandGrabber_o **ppWVar7;
		Wardraft_Network_FusionSession_o *x;
		GorillaLocomotion_Player_o **ppGVar8;
		GorillaLocomotion_Player_o *pGVar9;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			ppWVar4 = &this.right;
			pWVar5 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
			if (bVar1) {
				if (x == null) goto LAB_02a86b40;
				pUVar6 = x.RightHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar1) {
					if (x.RightHand == null) goto LAB_02a86b40;
					pWVar5 =  UnityEngine_Component.GetComponent<object>(x.RightHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
					*ppWVar4 = pWVar5;
					func_0x026009b8(ppWVar4,pWVar5);
				}
			}
			ppWVar7 = &this.left;
			pWVar5 = *ppWVar7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
			if (bVar1) {
				if (x == null) goto LAB_02a86b40;
				pUVar6 = x.LeftHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
				if (bVar1) {
					if (x.LeftHand == null) goto LAB_02a86b40;
					pWVar5 =  UnityEngine_Component.GetComponent<object>(x.LeftHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
					*ppWVar7 = pWVar5;
					func_0x026009b8(ppWVar7,pWVar5);
				}
			}
			else if (x == null) goto LAB_02a86b40;
			this.head = x.Head;
			func_0x026009b8();
			ppGVar8 = &this.locomotion;
			pGVar9 = *ppGVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pGVar9,null);
			if (bVar1) {
				pGVar9 = GorillaLocomotion_Player._instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pGVar9,null);
				if (bVar1) {
					pGVar9 = GorillaLocomotion_Player._instance;
				}
				else {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pGVar9 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<Player>__);
				}
				*ppGVar8 = pGVar9;
				func_0x026009b8(ppGVar8);
			}
			pGVar9 = *ppGVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pGVar9,null);
			if (bVar1) {
				if (*ppGVar8 == null) {
		LAB_02a86b40:
					ThrowNullReferenceException();
				}
				pUVar3 =  UnityEngine_Component.GetComponent<object>(*ppGVar8,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
				this.body = pUVar3;
				func_0x026009b8(&this.body,pUVar3);
				if ((this.locomotion == null) || (pUVar6 = UnityEngine_Component.get_transform(this.locomotion), pUVar6 == null)) goto LAB_02a86b40;
				pUVar6 = UnityEngine_Transform.get_root(pUVar6);
				this.rig = pUVar6;
				func_0x026009b8(&this.rig,pUVar6);
			}
			pWVar5 = *ppWVar4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar1) {
				pWVar5 = *ppWVar7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pWVar5,0);
				return (bool)(~bVar2 & 1);
			}
		}
		return false;
	}

	private void Update()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_70;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_58;

		bVar1 = UnityEngine_XR_XRSettings.get_isDeviceActive();
		if ((!bVar1) && (bVar1 = Wardraft_Dev_NetworkDemoDriver.Resolve(this,method_00), bVar1)) {
			bVar1 = UnityEngine_Input.GetKeyDown(0x31);
			if (bVar1) {
				pSVar2 = Wardraft_Dev_NetworkDemoDriver.GlockDemo(this,method_01);
				Wardraft_Dev_NetworkDemoDriver.Run(this,pSVar2,in_x2);
			}
			bVar1 = UnityEngine_Input.GetKeyDown(0x32);
			if (bVar1) {
				pSVar2 = Wardraft_Dev_NetworkDemoDriver.Tec9Demo(this,method_02);
				Wardraft_Dev_NetworkDemoDriver.Run(this,pSVar2,in_x2);
			}
			bVar1 = UnityEngine_Input.GetKeyDown(0x33);
			if (bVar1) {
				pSVar2 = Wardraft_Dev_NetworkDemoDriver.Throw(this,method_03);
				Wardraft_Dev_NetworkDemoDriver.Run(this,pSVar2,in_x2);
			}
			bVar1 = UnityEngine_Input.GetKeyDown(0x34);
			if (bVar1) {
				in_x2 = 0x1;
				pSVar2 = Wardraft_Dev_NetworkDemoDriver.Press(0x1,this.right,true,in_x3);
				Wardraft_Dev_NetworkDemoDriver.Run(this,pSVar2,in_x2);
			}
			bVar1 = UnityEngine_Input.GetKeyDown(0x35);
			if (bVar1) {
				in_x2 = 0x0;
				pSVar2 = Wardraft_Dev_NetworkDemoDriver.Press(0x1,this.right,false,in_x3);
				Wardraft_Dev_NetworkDemoDriver.Run(this,pSVar2,in_x2);
			}
			bVar1 = UnityEngine_Input.GetKeyDown(0x37);
			if (bVar1) {
				pSVar2 = Wardraft_Dev_NetworkDemoDriver.TacticalReload(this,method_04);
				Wardraft_Dev_NetworkDemoDriver.Run(this,pSVar2,in_x2);
			}
			bVar1 = UnityEngine_Input.GetKeyDown(0x30);
			if (bVar1) {
				Wardraft_Dev_NetworkDemoDriver.StopAll(this,method_05);
			}
			if (this.running == null) {
				pWVar3 = this.right;
				if (((pWVar3._Simulated_k__BackingField).hasValue != false) && (pWVar3._Held_k__BackingField != null)) {
					bVar1 = UnityEngine_Input.GetKey(0x36);
					WStack_58.trigger = 1.0;
					if (!bVar1) {
						WStack_58.trigger = 0.0;
					}
					SStack_70.hasValue = false;
					SStack_70._1_3_ = 0;
					SStack_70.value.grip = 0.0;
					SStack_70.value.trigger = 0.0;
					SStack_70.value.primary = false;
					SStack_70.value.secondary = false;
					SStack_70.value._10_2_ = 0;
					SStack_70.value.stick.x = 0.0;
					SStack_70.value.stick.y = 0.0;
					WStack_58.grip = 1.0;
					WStack_58.primary = false;
					WStack_58.secondary = false;
					WStack_58._10_8_ = 0;
					WStack_58.stick.y._2_2_ = 0;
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
						return;
					}
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void Run(IEnumerator routine)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_IEnumerator_o *routine_00;
		UnityEngine_Coroutine_o *pUVar4;
		UnityEngine_Coroutine_o **ppUVar5;

		ppUVar5 = &this.running;
		if (*ppUVar5 != null) {
			method = 0x0;
			UnityEngine_MonoBehaviour.StopCoroutine(this,*ppUVar5);
		}
		routine_00 = Wardraft_Dev_NetworkDemoDriver.Wrap(this,routine,method);
		pUVar4 = UnityEngine_MonoBehaviour.StartCoroutine(this,routine_00);
		this.running = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<Wrap>d__12))]
	private IEnumerator Wrap(IEnumerator routine)
	{
		Wardraft_Dev_NetworkDemoDriver__Wrap_d__12_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<Wrap>d__12_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<Wrap>d__12.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.routine = routine;
			func_0x026009b8(&__this_00.routine,routine);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static void Set(HandGrabber hand, float grip, float trigger = 0, bool primary = False, bool secondary = False)
	{
		System_Nullable_HandGrabber_SimulatedInput__o SStack_70;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_58;

		SStack_70.hasValue = false;
		SStack_70._1_3_ = 0;
		SStack_70.value.grip = 0.0;
		SStack_70.value.trigger = 0.0;
		SStack_70.value.primary = false;
		SStack_70.value.secondary = false;
		SStack_70.value._10_2_ = 0;
		SStack_70.value.stick.x = 0.0;
		SStack_70.value.stick.y = 0.0;
		WStack_58._10_8_ = 0;
		WStack_58.stick.y._2_2_ = 0;
		WStack_58.grip = grip;
		WStack_58.trigger = trigger;
		WStack_58.primary = primary;
		WStack_58.secondary = secondary;
		System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_70,&WStack_58, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
		if (hand != null) {
			(hand._Simulated_k__BackingField).value.stick = SStack_70.value.stick;
			(hand._Simulated_k__BackingField).value.trigger = SStack_70.value.trigger;
			(hand._Simulated_k__BackingField).value.primary = SStack_70.value.primary;
			(hand._Simulated_k__BackingField).value.secondary = SStack_70.value.secondary;
			*(undefined2 *)&(hand._Simulated_k__BackingField).value.field_0xa = SStack_70.value._10_2_;
			(hand._Simulated_k__BackingField).hasValue = SStack_70.hasValue;
			*(undefined3 *)&(hand._Simulated_k__BackingField).field_0x1 = SStack_70._1_3_;
			(hand._Simulated_k__BackingField).value.grip = SStack_70.value.grip;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Pause()
	{
		bool bVar1;
		UnityEngine_Rigidbody_o *pUVar2;
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *x;
		UnityEngine_Object_o *x_00;

		if (this.paused == false) {
			x = this.locomotion;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				this.paused = true;
				if (this.locomotion != null) {
					UnityEngine_Behaviour.set_enabled(this.locomotion,false);
					x_00 = this.body;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
					if (!bVar1) {
						return;
					}
					pUVar2 = this.body;
					if (pUVar2 != null) {
						if (pcRam0000000005e1c4b8 == (code *)0x0) {
							pcRam0000000005e1c4b8 = (code *)func_0x026009d0(&UNK_01168149 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768384850} */);
						}
						(*pcRam0000000005e1c4b8)(pUVar2,1);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void StopAll()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		UnityEngine_Coroutine_o *routine;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Interaction_HandGrabber_o *pWVar6;

		routine = this.running;
		if (routine != null) {
			UnityEngine_MonoBehaviour.StopCoroutine(this,routine);
		}
		this.running = 0x0;
		func_0x026009b8(&this.running,0);
		pWVar6 = this.right;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar1) {
			Wardraft_Dev_NetworkDemoDriver.Set(this.right,0.0,0.0,false,false,in_x3);
		}
		pWVar6 = this.left;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar6,null);
		method_00 = extraout_x1;
		if (bVar1) {
			Wardraft_Dev_NetworkDemoDriver.Set(this.left,0.0,0.0,false,false,in_x3);
			method_00 = extraout_x1_00;
		}
		pSVar2 = Wardraft_Dev_NetworkDemoDriver.ClearSimulationNextFrame(this,method_00);
		if (pSVar2 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar4,uVar5,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar3 = (*pcRam0000000005e1aed0)(this);
			if ((uVar3 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar2);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar4,uVar5,0);
		}
		uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar4,uVar5);
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<ClearSimulationNextFrame>d__16))]
	private IEnumerator ClearSimulationNextFrame()
	{
		Wardraft_Dev_NetworkDemoDriver__ClearSimulationNextFrame_d__16_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<ClearSimulationNextFrame>d__16_TypeInfo,method);
		Wardraft_Dev_NetworkDemoDriver_<ClearSimulationNextFrame>d__16.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void ParkNear(Vector3 target)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		Wardraft_Dev_NetworkDemoDriver.Pause(this,method);
		pUVar2 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (!bVar1) {
			pUVar2 = this.head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if (this.head != null) {
					UVar6 = UnityEngine_Transform.get_position(this.head);
					fVar4 = target.x - UVar6.x;
					fVar5 = target.z - UVar6.z;
					fVar3 = 0.0;
					if (fVar5 * fVar5 + fVar4 * fVar4 + 0.0 < 0.01) {
						if (this.head == null) goto LAB_02a876ec;
						UVar6 = UnityEngine_Transform.get_forward(this.head);
						fVar5 = UVar6.z;
						fVar3 = UVar6.y;
						fVar4 = UVar6.x;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((SQRT(fVar5 * fVar5 + fVar4 * fVar4 + fVar3 * fVar3) <= 1e-05) && (cRam0000000005e09062 == '\0')) {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09062 = '\x01';
					}
					pUVar2 = this.rig;
					if (pUVar2 != null) {
						UnityEngine_Transform.get_position(pUVar2);
						if (this.head != null) {
							UnityEngine_Transform.get_position(this.head);
							if (pcRam0000000005e1b328 == (code *)0x0) {
								pcRam0000000005e1b328 = (code *)func_0x026009d0(&UNK_011700ad /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b328)(pUVar2,&stack0xffffffffffffffd0);
							return;
						}
					}
				}
		LAB_02a876ec:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private Quaternion Facing()
	{
		UnityEngine_Quaternion_o UVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		undefined8 uStack_40;
		undefined8 uStack_38;

		x = this.head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			UVar5 = UnityEngine_Transform.get_forward(this.head);
			fVar4 = UVar5.z;
			fVar3 = UVar5.x;
		}
		else {
			fVar3 = (UnityEngine_Vector3.forwardVector).x;
			fVar4 = (UnityEngine_Vector3.forwardVector).z;
		}
		if ((fVar4 * fVar4 + fVar3 * fVar3 + 0.0 <= 0.01) && (cRam0000000005e09133 == '\0')) {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09133 = '\x01';
		}
		uStack_40 = 0;
		uStack_38 = 0;
		if (pcRam0000000005e1ab28 == (code *)0x0) {
			pcRam0000000005e1ab28 = (code *)func_0x026009d0(&UNK_01181c8d /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab28)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0,&uStack_40);
		UVar1.z = (float)(undefined4)uStack_38;
		UVar1.w = (float)uStack_38._4_4_;
		UVar1.x = (float)(undefined4)uStack_40;
		UVar1.y = (float)uStack_40._4_4_;
		return UVar1;
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<MoveHand>d__19))]
	private IEnumerator MoveHand(HandGrabber hand, Vector3 to, float seconds = 0.25)
	{
		Wardraft_Dev_NetworkDemoDriver__MoveHand_d__19_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<MoveHand>d__19_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<MoveHand>d__19.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.hand = hand;
			func_0x026009b8(&__this_00.hand,hand);
			(__this_00.to).x = to.x;
			(__this_00.to).y = to.y;
			(__this_00.to).z = to.z;
			__this_00.seconds = seconds;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<GrabWith>d__20))]
	private IEnumerator GrabWith(HandGrabber hand, Grabbable item)
	{
		Wardraft_Dev_NetworkDemoDriver__GrabWith_d__20_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<GrabWith>d__20_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<GrabWith>d__20.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.hand = hand;
			func_0x026009b8(&__this_00.hand,hand);
			__this_00.item = item;
			func_0x026009b8(&__this_00.item,item);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private static T Nearest<T>(Vector3 from, Func<T, bool> ok)
	{
		// compiled for NetworkDemoDriver.Nearest<object>
		uint uVar1;
		System_Object_array *pSVar2;
		UnityEngine_Transform_o *this;
		ulong uVar3;
		float fVar4;
		UnityEngine_Component_o *pUVar5;
		UnityEngine_Component_o *__this_00;
		ulong uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;

		if ((*(long *)(method + 0x38) == 0) && (func_0x02600a0c(&UnityEngine_Object_TypeInfo), *(long *)(method + 0x38) == 0)) {
			func_0x025e3510(method);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = UnityEngine_Object.FindObjectsOfType<object>(*(MethodInfo_31359CC **)(*(long *)(method + 0x38) + 8));
		if (pSVar2 != null) {
			if ((int)pSVar2.Length < 1) {
				pUVar5 = 0x0;
			}
			else {
				pUVar5 = 0x0;
				uVar6 = 0;
				uVar3 = pSVar2.Length & 0xffffffff;
				fVar4 = 3.4028235e+38;
				do {
					if (ok == null) goto LAB_03232384;
					__this_00 = pSVar2[uVar6];
					uVar3 = (*(code *)ok.invoke_impl)(ok.method_code,__this_00,ok.method);
					if ((uVar3 & 1) != 0) {
						if ((__this_00 == null) || (this = UnityEngine_Component.get_transform(__this_00), this == null)) goto LAB_03232384;
						UVar10 = UnityEngine_Transform.get_position(this);
						fVar7 = UVar10.x - from.x;
						fVar8 = UVar10.y - from.y;
						fVar9 = UVar10.z - from.z;
						fVar7 = fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8;
						if (fVar7 < fVar4) {
							pUVar5 = __this_00;
							fVar4 = fVar7;
						}
					}
					uVar1 = (uint)pSVar2.Length;
					uVar3 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
			return pUVar5;
		}
		LAB_03232384:
		ThrowNullReferenceException();
	}

	private static bool Free(Grabbable g)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(g,null);
		if (bVar1) {
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(g);
			if ((!bVar1) && (g._HeldElsewhere_k__BackingField == false)) {
				return g._CanBeGrabbed_k__BackingField != false;
			}
		}
		return false;
	}

	private Gun HeldGun()
	{
		byte bVar1;
		MethodInfo *pMVar2;
		undefined8 uVar3;
		System_Type_o *pSVar4;
		Wardraft_Interaction_IHandInteractable_o *pWVar5;
		long lVar6;
		System_RuntimeTypeHandle_o handle;
		undefined1 auVar7 [16];
		undefined8 uStack_28;

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		pMVar2 = Method_UnityEngine_Component_GetComponent<Gun>__;
		uVar3 = auVar7._0_8_;
		if (this.right == null) {
		LAB_02a87a8c:
			ThrowNullReferenceException(uVar3,auVar7._8_8_);
		}
		pWVar5 = this.right._Held_k__BackingField;
		if (pWVar5 != null) {
			bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
			if ((bVar1 <= (pWVar5.klass._2).naturalAligment) && ((pWVar5.klass._2).typeHierarchy[(ulong)bVar1 - 1] == Wardraft_Interaction_Grabbable_TypeInfo)) {
				uVar3 = 0;
				if (pWVar5 != null) {
					lVar6 = *(long *)(Method_UnityEngine_Component_GetComponent<Gun>__ + 0x38);
					if (lVar6 == 0) {
						func_0x02600a0c(&System_Type_TypeInfo);
						lVar6 = *(long *)(pMVar2 + 0x38);
						if (lVar6 == 0) {
							func_0x025e3510(pMVar2);
							lVar6 = *(long *)(pMVar2 + 0x38);
						}
					}
					uStack_28 = 0;
					handle.value = *(longlong *)(lVar6 + 8);
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = System_Type.GetTypeFromHandle(handle);
					FUN_05460f28(pWVar5,pSVar4,&uStack_28,0);
					return 0x0;
				}
				goto LAB_02a87a8c;
			}
		}
		return 0x0;
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<LoadMag>d__24))]
	private IEnumerator LoadMag(Gun gun)
	{
		Wardraft_Dev_NetworkDemoDriver__LoadMag_d__24_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<LoadMag>d__24_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<LoadMag>d__24.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.gun = gun;
			func_0x026009b8(&__this_00.gun,gun);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<RackSlide>d__25))]
	private IEnumerator RackSlide(Gun gun)
	{
		Wardraft_Dev_NetworkDemoDriver__RackSlide_d__25_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<RackSlide>d__25_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<RackSlide>d__25.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.gun = gun;
			func_0x026009b8(&__this_00.gun,gun);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<Fire>d__26))]
	private IEnumerator Fire(int shots, float holdSeconds)
	{
		Wardraft_Dev_NetworkDemoDriver__Fire_d__26_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<Fire>d__26_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<Fire>d__26.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.shots = shots;
			__this_00.holdSeconds = holdSeconds;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<GunDemo>d__27))]
	private IEnumerator GunDemo(Func<Gun, bool> kind, bool twoHanded, int shots, float holdSeconds)
	{
		Wardraft_Dev_NetworkDemoDriver__GunDemo_d__27_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<GunDemo>d__27_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<GunDemo>d__27.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			__this_00.kind = kind;
			func_0x026009b8(&__this_00.kind,kind);
			__this_00.twoHanded = twoHanded;
			__this_00.shots = shots;
			__this_00.holdSeconds = holdSeconds;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private IEnumerator GlockDemo()
	{
		System_Func_Gun__bool__o **ppSVar1;
		Wardraft_Dev_NetworkDemoDriver__GunDemo_d__27_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_Gun__bool__o *__this_01;
		Wardraft_Dev_NetworkDemoDriver___c_o *object;

		if ((Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo,method);
			method = extraout_x1_00;
		}
		__this_01 = Wardraft_Dev_NetworkDemoDriver_<>c.__9__28_0;
		if (__this_01 == null) {
			if ((Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo,method);
			}
			object = Wardraft_Dev_NetworkDemoDriver_<>c.__9;
			__this_01 = func_0x02600c80(System_Func<Gun,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_01,object, (longlong)Method_Wardraft_Dev_NetworkDemoDriver_<>c_<GlockDemo>b__28_0__, 0x0);
			ppSVar1 = &Wardraft_Dev_NetworkDemoDriver_<>c.__9__28_0;
			*ppSVar1 = __this_01;
			func_0x026009b8(ppSVar1,__this_01);
		}
		if (this != null) {
			__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<GunDemo>d__27_TypeInfo);
			Wardraft_Dev_NetworkDemoDriver_<GunDemo>d__27.ctor(__this_00,0);
			if (__this_00 != null) {
				__this_00.__4__this = this;
				func_0x026009b8(&__this_00.__4__this,this);
				__this_00.kind = __this_01;
				func_0x026009b8(&__this_00.kind,__this_01);
				__this_00.twoHanded = false;
				__this_00.shots = 3;
				__this_00.holdSeconds = 0.0;
				return __this_00;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private IEnumerator Tec9Demo()
	{
		System_Func_Gun__bool__o **ppSVar1;
		Wardraft_Dev_NetworkDemoDriver__GunDemo_d__27_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_Gun__bool__o *__this_01;
		Wardraft_Dev_NetworkDemoDriver___c_o *object;

		if ((Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo,method);
			method = extraout_x1_00;
		}
		__this_01 = Wardraft_Dev_NetworkDemoDriver_<>c.__9__29_0;
		if (__this_01 == null) {
			if ((Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_NetworkDemoDriver_<>c_TypeInfo,method);
			}
			object = Wardraft_Dev_NetworkDemoDriver_<>c.__9;
			__this_01 = func_0x02600c80(System_Func<Gun,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(__this_01,object, (longlong)Method_Wardraft_Dev_NetworkDemoDriver_<>c_<Tec9Demo>b__29_0__, 0x0);
			ppSVar1 = &Wardraft_Dev_NetworkDemoDriver_<>c.__9__29_0;
			*ppSVar1 = __this_01;
			func_0x026009b8(ppSVar1,__this_01);
		}
		if (this != null) {
			__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<GunDemo>d__27_TypeInfo);
			Wardraft_Dev_NetworkDemoDriver_<GunDemo>d__27.ctor(__this_00,0);
			if (__this_00 != null) {
				__this_00.__4__this = this;
				func_0x026009b8(&__this_00.__4__this,this);
				__this_00.kind = __this_01;
				func_0x026009b8(&__this_00.kind,__this_01);
				__this_00.twoHanded = true;
				__this_00.shots = 0;
				__this_00.holdSeconds = 1.5;
				return __this_00;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<TacticalReload>d__30))]
	private IEnumerator TacticalReload()
	{
		Wardraft_Dev_NetworkDemoDriver__TacticalReload_d__30_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<TacticalReload>d__30_TypeInfo,method);
		Wardraft_Dev_NetworkDemoDriver_<TacticalReload>d__30.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<Throw>d__31))]
	private IEnumerator Throw()
	{
		Wardraft_Dev_NetworkDemoDriver__Throw_d__31_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<Throw>d__31_TypeInfo,method);
		Wardraft_Dev_NetworkDemoDriver_<Throw>d__31.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(NetworkDemoDriver.<Press>d__32))]
	private IEnumerator Press(HandGrabber hand, bool primary)
	{
		Wardraft_Dev_NetworkDemoDriver__Press_d__32_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_NetworkDemoDriver_<Press>d__32_TypeInfo);
		Wardraft_Dev_NetworkDemoDriver_<Press>d__32.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.hand = hand;
			func_0x026009b8(&__this_00.hand,hand);
			__this_00.primary = primary;
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void StopHands()
	{
		Wardraft_Interaction_HandGrabber_o *pWVar1;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_70;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_58;

		pWVar1 = this.left;
		SStack_70.hasValue = false;
		SStack_70._1_3_ = 0;
		SStack_70.value.grip = 0.0;
		SStack_70.value.trigger = 0.0;
		SStack_70.value.primary = false;
		SStack_70.value.secondary = false;
		SStack_70.value._10_2_ = 0;
		SStack_70.value.stick.x = 0.0;
		SStack_70.value.stick.y = 0.0;
		WStack_58.grip = 0.0;
		WStack_58.trigger = 0.0;
		WStack_58.primary = false;
		WStack_58.secondary = false;
		WStack_58._10_8_ = 0;
		WStack_58.stick.y._2_2_ = 0;
		System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_70,&WStack_58, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
		if (pWVar1 != null) {
			(pWVar1._Simulated_k__BackingField).value.stick = SStack_70.value.stick;
			(pWVar1._Simulated_k__BackingField).value.trigger = SStack_70.value.trigger;
			(pWVar1._Simulated_k__BackingField).value.primary = SStack_70.value.primary;
			(pWVar1._Simulated_k__BackingField).value.secondary = SStack_70.value.secondary;
			*(undefined2 *)&(pWVar1._Simulated_k__BackingField).value.field_0xa = SStack_70.value._10_2_;
			(pWVar1._Simulated_k__BackingField).hasValue = SStack_70.hasValue;
			*(undefined3 *)&(pWVar1._Simulated_k__BackingField).field_0x1 = SStack_70._1_3_;
			(pWVar1._Simulated_k__BackingField).value.grip = SStack_70.value.grip;
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

