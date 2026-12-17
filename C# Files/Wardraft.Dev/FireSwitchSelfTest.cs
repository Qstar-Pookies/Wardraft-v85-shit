// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class FireSwitchSelfTest.<>c__DisplayClass19_0 // TypeDefIndex: 944
{
	// Fields
	public int shots; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(ShotInfo _)
	{
		this.shots = this.shots + 1;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FireSwitchSelfTest.<>c__DisplayClass19_1 // TypeDefIndex: 945
{
	// Fields
	public int shots; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__1(ShotInfo _)
	{
		this.shots = this.shots + 1;
		return;
	}
}

// Namespace: 
private sealed class FireSwitchSelfTest.<>c__DisplayClass19_2.<<Test>g__To|2>d : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 946
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FireSwitchSelfTest.<>c__DisplayClass19_2 <>4__this; // 0x20
	public float p; // 0x28
	private float <t0>5__2; // 0x2C
	private int <i>5__3; // 0x30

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
		Wardraft_Dev_FireSwitchSelfTest___c__DisplayClass19_2_o *pWVar2;
		float fVar3;

		pWVar2 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar1 = this._i_5__3 + 1;
			this._i_5__3 = iVar1;
			if (7 < iVar1) {
				if ((pWVar2 == null) || (pWVar2.slide == null)) goto LAB_02940e28;
				fVar3 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar2.slide);
				if (ABS(fVar3 - this.p) <= 0.002) {
					return false;
				}
				fVar3 = UnityEngine_Time.get_time();
				if (0.6 <= fVar3 - this._t0_5__2) {
					return false;
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((pWVar2 == null) || (pWVar2.slide == null)) {
		LAB_02940e28:
				ThrowNullReferenceException();
			}
			Wardraft_Weapons_GunSlide.SetNetworkDrive(pWVar2.slide,true,this.p);
			fVar3 = UnityEngine_Time.get_time();
			this._t0_5__2 = fVar3;
			this._i_5__3 = 0;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_2_<<Test>g__To_2>d_System_Collections_IEnumerator_Reset__);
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
private sealed class FireSwitchSelfTest.<>c__DisplayClass19_2 // TypeDefIndex: 947
{
	// Fields
	public GunSlide slide; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	[IteratorStateMachine(typeof(FireSwitchSelfTest.<>c__DisplayClass19_2.<<Test>g__To|2>d))]
	internal IEnumerator <Test>g__To|2(float p)
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_2_<<Test>g__To_2>d_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(float *)&__this_00[1].field_0x10 = p;
		return __this_00;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class FireSwitchSelfTest.<Flick>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 948
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
	public float trigger; // 0x28
	public int dir; // 0x2C
	private HandGrabber.SimulatedInput <sim>5__2; // 0x30
	private int <i>5__3; // 0x44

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
		MethodInfo *extraout_x1;
		System_Nullable_HandGrabber_SimulatedInput__o *pSVar1;
		Wardraft_Interaction_HandGrabber_o *pWVar2;
		float fVar3;
		int iVar4;
		UnityEngine_Vector2_o UVar5;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_78;
		undefined8 uStack_60;
		UnityEngine_Vector2_o UStack_58;
		undefined8 uStack_50;
		UnityEngine_Vector2_o UStack_48;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_40;

		switch(this.__1__state) {
		case 0:
			pWVar2 = this.h;
			this.__1__state = -1;
			if (pWVar2 == null) goto code_r0x02941160;
			pSVar1 = &pWVar2._Simulated_k__BackingField;
			UStack_48 = (pWVar2._Simulated_k__BackingField).value.stick;
			uStack_50._0_4_ = (pWVar2._Simulated_k__BackingField).value.trigger;
			uStack_50._4_1_ = (pWVar2._Simulated_k__BackingField).value.primary;
			uStack_50._5_1_ = (pWVar2._Simulated_k__BackingField).value.secondary;
			uStack_50._6_2_ = *(undefined2 *)&(pWVar2._Simulated_k__BackingField).value.field_0xa;
			fVar3 = (pWVar2._Simulated_k__BackingField).value.grip;
			uStack_60 = uStack_50;
			UStack_58 = UStack_48;
			if (pSVar1.hasValue == false) {
				uStack_60 = 0;
				UStack_58.x = 0.0;
				UStack_58.y = 0.0;
				fVar3 = 1.0;
			}
			(this._sim_5__2).grip = fVar3;
			fVar3 = this.trigger;
			(this._sim_5__2).stick = UStack_58;
			(this._sim_5__2).trigger = (float)(undefined4)uStack_60;
			(this._sim_5__2).primary = (bool)uStack_60._4_1_;
			(this._sim_5__2).secondary = (bool)uStack_60._5_1_;
			*(undefined2 *)&(this._sim_5__2).field_0xa = uStack_60._6_2_;
			(this._sim_5__2).trigger = fVar3;
			SStack_78.hasValue = false;
			SStack_78._1_3_ = 0;
			SStack_78.value.grip = 0.0;
			SStack_78.value.trigger = 0.0;
			SStack_78.value.primary = false;
			SStack_78.value.secondary = false;
			SStack_78.value._10_2_ = 0;
			SStack_78.value.stick.x = 0.0;
			SStack_78.value.stick.y = 0.0;
			WStack_40.stick.y = (this._sim_5__2).stick.y;
			WStack_40.primary = (this._sim_5__2).primary;
			WStack_40.secondary = (this._sim_5__2).secondary;
			WStack_40._10_2_ = *(undefined2 *)&(this._sim_5__2).field_0xa;
			WStack_40.stick.x = (this._sim_5__2).stick.x;
			WStack_40.grip = (this._sim_5__2).grip;
			WStack_40.trigger = (this._sim_5__2).trigger;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_78,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar2._Simulated_k__BackingField).value.trigger = SStack_78.value.trigger;
			(pWVar2._Simulated_k__BackingField).value.primary = SStack_78.value.primary;
			(pWVar2._Simulated_k__BackingField).value.secondary = SStack_78.value.secondary;
			*(undefined2 *)&(pWVar2._Simulated_k__BackingField).value.field_0xa = SStack_78.value._10_2_;
			pSVar1.hasValue = SStack_78.hasValue;
			*(undefined3 *)&pSVar1.field_0x1 = SStack_78._1_3_;
			(pSVar1.value).grip = SStack_78.value.grip;
			(pWVar2._Simulated_k__BackingField).value.stick = SStack_78.value.stick;
			if (0.0 < this.trigger) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x029410d8;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 2;
			break;
		case 2:
			this.__1__state = -1;
		code_r0x029410d8:
			iVar4 = this.dir;
			(this._sim_5__2).stick.x = 0.0;
			pWVar2 = this.h;
			(this._sim_5__2).stick.y = (float)iVar4;
			SStack_78.hasValue = false;
			SStack_78._1_3_ = 0;
			SStack_78.value.grip = 0.0;
			SStack_78.value.trigger = 0.0;
			SStack_78.value.primary = false;
			SStack_78.value.secondary = false;
			SStack_78.value._10_2_ = 0;
			SStack_78.value.stick.x = 0.0;
			SStack_78.value.stick.y = 0.0;
			WStack_40.stick.y = (this._sim_5__2).stick.y;
			WStack_40.primary = (this._sim_5__2).primary;
			WStack_40.secondary = (this._sim_5__2).secondary;
			WStack_40._10_2_ = *(undefined2 *)&(this._sim_5__2).field_0xa;
			WStack_40.stick.x = (this._sim_5__2).stick.x;
			WStack_40.grip = (this._sim_5__2).grip;
			WStack_40.trigger = (this._sim_5__2).trigger;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_78,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar2 == null) {
		code_r0x02941160:
				ThrowNullReferenceException();
			}
			(pWVar2._Simulated_k__BackingField).value.stick = SStack_78.value.stick;
			(pWVar2._Simulated_k__BackingField).value.trigger = SStack_78.value.trigger;
			(pWVar2._Simulated_k__BackingField).value.primary = SStack_78.value.primary;
			(pWVar2._Simulated_k__BackingField).value.secondary = SStack_78.value.secondary;
			*(undefined2 *)&(pWVar2._Simulated_k__BackingField).value.field_0xa = SStack_78.value._10_2_;
			(pWVar2._Simulated_k__BackingField).hasValue = SStack_78.hasValue;
			*(undefined3 *)&(pWVar2._Simulated_k__BackingField).field_0x1 = SStack_78._1_3_;
			(pWVar2._Simulated_k__BackingField).value.grip = SStack_78.value.grip;
			this._i_5__3 = 0;
		code_r0x02941134:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 3;
			break;
		case 3:
			this.__1__state = -1;
			iVar4 = this._i_5__3 + 1;
			this._i_5__3 = iVar4;
			if (2 < iVar4) {
				pWVar2 = this.h;
				UVar5 = UnityEngine_Vector2.zeroVector;
				(this._sim_5__2).trigger = 0.0;
				(this._sim_5__2).stick = UVar5;
				SStack_78.hasValue = false;
				SStack_78._1_3_ = 0;
				SStack_78.value.grip = 0.0;
				SStack_78.value.trigger = 0.0;
				SStack_78.value.primary = false;
				SStack_78.value.secondary = false;
				SStack_78.value._10_2_ = 0;
				SStack_78.value.stick.x = 0.0;
				SStack_78.value.stick.y = 0.0;
				WStack_40.primary = (this._sim_5__2).primary;
				WStack_40.secondary = (this._sim_5__2).secondary;
				WStack_40._10_2_ = *(undefined2 *)&(this._sim_5__2).field_0xa;
				WStack_40.stick.x = (this._sim_5__2).stick.x;
				WStack_40.grip = (this._sim_5__2).grip;
				WStack_40.trigger = (this._sim_5__2).trigger;
				WStack_40.stick.y = (this._sim_5__2).stick.y;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_78,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				if (pWVar2 == null) goto code_r0x02941160;
				(pWVar2._Simulated_k__BackingField).value.stick = SStack_78.value.stick;
				(pWVar2._Simulated_k__BackingField).value.trigger = SStack_78.value.trigger;
				(pWVar2._Simulated_k__BackingField).value.primary = SStack_78.value.primary;
				(pWVar2._Simulated_k__BackingField).value.secondary = SStack_78.value.secondary;
				*(undefined2 *)&(pWVar2._Simulated_k__BackingField).value.field_0xa = SStack_78.value._10_2_;
				(pWVar2._Simulated_k__BackingField).hasValue = SStack_78.hasValue;
				*(undefined3 *)&(pWVar2._Simulated_k__BackingField).field_0x1 = SStack_78._1_3_;
				(pWVar2._Simulated_k__BackingField).value.grip = SStack_78.value.grip;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 4;
				break;
			}
			goto code_r0x02941134;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 5;
			break;
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 6;
			break;
		case 6:
			this.__1__state = -1;
			return false;
		default:
			return false;
		}
		this.__1__state = iVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FireSwitchSelfTest_<Flick>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class FireSwitchSelfTest.<Pull>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 949
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
	public int frames; // 0x28
	private HandGrabber.SimulatedInput <sim>5__2; // 0x2C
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
		int iVar1;
		System_Nullable_HandGrabber_SimulatedInput__o *pSVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		float fVar4;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_78;
		undefined8 uStack_60;
		UnityEngine_Vector2_o UStack_58;
		undefined8 uStack_50;
		UnityEngine_Vector2_o UStack_48;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_40;

		switch(this.__1__state) {
		case 0:
			pWVar3 = this.h;
			this.__1__state = -1;
			if (pWVar3 == null) goto code_r0x029413a0;
			pSVar2 = &pWVar3._Simulated_k__BackingField;
			UStack_48 = (pWVar3._Simulated_k__BackingField).value.stick;
			uStack_50._0_4_ = (pWVar3._Simulated_k__BackingField).value.trigger;
			uStack_50._4_1_ = (pWVar3._Simulated_k__BackingField).value.primary;
			uStack_50._5_1_ = (pWVar3._Simulated_k__BackingField).value.secondary;
			uStack_50._6_2_ = *(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa;
			fVar4 = (pWVar3._Simulated_k__BackingField).value.grip;
			uStack_60 = uStack_50;
			UStack_58 = UStack_48;
			if (pSVar2.hasValue == false) {
				uStack_60 = 0;
				UStack_58.x = 0.0;
				UStack_58.y = 0.0;
				fVar4 = 1.0;
			}
			(this._sim_5__2).grip = fVar4;
			(this._sim_5__2).stick = UStack_58;
			(this._sim_5__2).trigger = (float)(undefined4)uStack_60;
			(this._sim_5__2).primary = (bool)uStack_60._4_1_;
			(this._sim_5__2).secondary = (bool)uStack_60._5_1_;
			*(undefined2 *)&(this._sim_5__2).field_0xa = uStack_60._6_2_;
			(this._sim_5__2).trigger = 1.0;
			SStack_78.hasValue = false;
			SStack_78._1_3_ = 0;
			SStack_78.value.grip = 0.0;
			SStack_78.value.trigger = 0.0;
			SStack_78.value.primary = false;
			SStack_78.value.secondary = false;
			SStack_78.value._10_2_ = 0;
			SStack_78.value.stick.x = 0.0;
			SStack_78.value.stick.y = 0.0;
			WStack_40.stick.y = (this._sim_5__2).stick.y;
			WStack_40.primary = (this._sim_5__2).primary;
			WStack_40.secondary = (this._sim_5__2).secondary;
			WStack_40._10_2_ = *(undefined2 *)&(this._sim_5__2).field_0xa;
			WStack_40.stick.x = (this._sim_5__2).stick.x;
			WStack_40.grip = (this._sim_5__2).grip;
			WStack_40.trigger = (this._sim_5__2).trigger;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_78,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			iVar1 = 0;
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_78.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_78.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_78.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_78.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_78.value._10_2_;
			pSVar2.hasValue = SStack_78.hasValue;
			*(undefined3 *)&pSVar2.field_0x1 = SStack_78._1_3_;
			(pSVar2.value).grip = SStack_78.value.grip;
			this._i_5__3 = 0;
			break;
		case 1:
			this.__1__state = -1;
			iVar1 = this._i_5__3 + 1;
			this._i_5__3 = iVar1;
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar1 = 3;
			goto code_r0x02941388;
		case 3:
			this.__1__state = -1;
			return false;
		default:
			return false;
		}
		if (iVar1 < this.frames) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
		}
		else {
			(this._sim_5__2).trigger = 0.0;
			pWVar3 = this.h;
			SStack_78.hasValue = false;
			SStack_78._1_3_ = 0;
			SStack_78.value.grip = 0.0;
			SStack_78.value.trigger = 0.0;
			SStack_78.value.primary = false;
			SStack_78.value.secondary = false;
			SStack_78.value._10_2_ = 0;
			SStack_78.value.stick.x = 0.0;
			SStack_78.value.stick.y = 0.0;
			WStack_40.stick.y = (this._sim_5__2).stick.y;
			WStack_40.primary = (this._sim_5__2).primary;
			WStack_40.secondary = (this._sim_5__2).secondary;
			WStack_40._10_2_ = *(undefined2 *)&(this._sim_5__2).field_0xa;
			WStack_40.stick.x = (this._sim_5__2).stick.x;
			WStack_40.grip = (this._sim_5__2).grip;
			WStack_40.trigger = (this._sim_5__2).trigger;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_78,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar3 == null) {
		code_r0x029413a0:
				ThrowNullReferenceException();
			}
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_78.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_78.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_78.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_78.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_78.value._10_2_;
			(pWVar3._Simulated_k__BackingField).hasValue = SStack_78.hasValue;
			*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_78._1_3_;
			(pWVar3._Simulated_k__BackingField).value.grip = SStack_78.value.grip;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar1 = 2;
		code_r0x02941388:
			this.__1__state = iVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FireSwitchSelfTest_<Pull>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class FireSwitchSelfTest.<PullFed>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 950
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandGrabber h; // 0x20
	public Gun gun; // 0x28
	public float seconds; // 0x30
	private HandGrabber.SimulatedInput <sim>5__2; // 0x34
	private float <t0>5__3; // 0x48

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
		Wardraft_Weapons_Gun_o *__this_00;
		int iVar1;
		System_Nullable_HandGrabber_SimulatedInput__o *pSVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		float fVar4;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_78;
		undefined8 uStack_60;
		UnityEngine_Vector2_o UStack_58;
		undefined8 uStack_50;
		UnityEngine_Vector2_o UStack_48;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_40;

		switch(this.__1__state) {
		case 0:
			pWVar3 = this.h;
			this.__1__state = -1;
			if (pWVar3 == null) goto code_r0x02941604;
			pSVar2 = &pWVar3._Simulated_k__BackingField;
			UStack_48 = (pWVar3._Simulated_k__BackingField).value.stick;
			uStack_50._0_4_ = (pWVar3._Simulated_k__BackingField).value.trigger;
			uStack_50._4_1_ = (pWVar3._Simulated_k__BackingField).value.primary;
			uStack_50._5_1_ = (pWVar3._Simulated_k__BackingField).value.secondary;
			uStack_50._6_2_ = *(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa;
			fVar4 = (pWVar3._Simulated_k__BackingField).value.grip;
			uStack_60 = uStack_50;
			UStack_58 = UStack_48;
			if (pSVar2.hasValue == false) {
				uStack_60 = 0;
				UStack_58.x = 0.0;
				UStack_58.y = 0.0;
				fVar4 = 1.0;
			}
			(this._sim_5__2).grip = fVar4;
			(this._sim_5__2).stick = UStack_58;
			(this._sim_5__2).trigger = (float)(undefined4)uStack_60;
			(this._sim_5__2).primary = (bool)uStack_60._4_1_;
			(this._sim_5__2).secondary = (bool)uStack_60._5_1_;
			*(undefined2 *)&(this._sim_5__2).field_0xa = uStack_60._6_2_;
			(this._sim_5__2).trigger = 1.0;
			SStack_78.hasValue = false;
			SStack_78._1_3_ = 0;
			SStack_78.value.grip = 0.0;
			SStack_78.value.trigger = 0.0;
			SStack_78.value.primary = false;
			SStack_78.value.secondary = false;
			SStack_78.value._10_2_ = 0;
			SStack_78.value.stick.x = 0.0;
			SStack_78.value.stick.y = 0.0;
			WStack_40.stick.y = (this._sim_5__2).stick.y;
			WStack_40.primary = (this._sim_5__2).primary;
			WStack_40.secondary = (this._sim_5__2).secondary;
			WStack_40._10_2_ = *(undefined2 *)&(this._sim_5__2).field_0xa;
			WStack_40.stick.x = (this._sim_5__2).stick.x;
			WStack_40.grip = (this._sim_5__2).grip;
			WStack_40.trigger = (this._sim_5__2).trigger;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_78,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_78.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_78.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_78.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_78.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_78.value._10_2_;
			pSVar2.hasValue = SStack_78.hasValue;
			*(undefined3 *)&pSVar2.field_0x1 = SStack_78._1_3_;
			(pSVar2.value).grip = SStack_78.value.grip;
			fVar4 = UnityEngine_Time.get_time();
			this._t0_5__3 = fVar4;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar1 = 3;
			goto code_r0x029415ec;
		case 3:
			this.__1__state = -1;
			return false;
		default:
			return false;
		}
		fVar4 = UnityEngine_Time.get_time();
		if (this.seconds <= fVar4 - this._t0_5__3) {
			(this._sim_5__2).trigger = 0.0;
			pWVar3 = this.h;
			SStack_78.hasValue = false;
			SStack_78._1_3_ = 0;
			SStack_78.value.grip = 0.0;
			SStack_78.value.trigger = 0.0;
			SStack_78.value.primary = false;
			SStack_78.value.secondary = false;
			SStack_78.value._10_2_ = 0;
			SStack_78.value.stick.x = 0.0;
			SStack_78.value.stick.y = 0.0;
			WStack_40.stick.y = (this._sim_5__2).stick.y;
			WStack_40.primary = (this._sim_5__2).primary;
			WStack_40.secondary = (this._sim_5__2).secondary;
			WStack_40._10_2_ = *(undefined2 *)&(this._sim_5__2).field_0xa;
			WStack_40.stick.x = (this._sim_5__2).stick.x;
			WStack_40.grip = (this._sim_5__2).grip;
			WStack_40.trigger = (this._sim_5__2).trigger;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_78,&WStack_40, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar3 == null) goto code_r0x02941604;
			(pWVar3._Simulated_k__BackingField).value.stick = SStack_78.value.stick;
			(pWVar3._Simulated_k__BackingField).value.trigger = SStack_78.value.trigger;
			(pWVar3._Simulated_k__BackingField).value.primary = SStack_78.value.primary;
			(pWVar3._Simulated_k__BackingField).value.secondary = SStack_78.value.secondary;
			*(undefined2 *)&(pWVar3._Simulated_k__BackingField).value.field_0xa = SStack_78.value._10_2_;
			(pWVar3._Simulated_k__BackingField).hasValue = SStack_78.hasValue;
			*(undefined3 *)&(pWVar3._Simulated_k__BackingField).field_0x1 = SStack_78._1_3_;
			(pWVar3._Simulated_k__BackingField).value.grip = SStack_78.value.grip;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar1 = 2;
		code_r0x029415ec:
			this.__1__state = iVar1;
		}
		else {
			__this_00 = this.gun;
			if (__this_00 == null) {
		code_r0x02941604:
				ThrowNullReferenceException();
			}
			if (__this_00._HasRoundChambered_k__BackingField == false) {
				Wardraft_Weapons_Gun.DebugSetChambered(__this_00,true);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FireSwitchSelfTest_<PullFed>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class FireSwitchSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 951
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FireSwitchSelfTest <>4__this; // 0x20
	private FireSwitchSelfTest.<>c__DisplayClass19_0 <>8__1; // 0x28
	private FireSwitchSelfTest.<>c__DisplayClass19_1 <>8__2; // 0x30
	private FireSwitchSelfTest.<>c__DisplayClass19_2 <>8__3; // 0x38
	private ItemPrefabLibrary <lib>5__2; // 0x40
	private HandGrabber <hand>5__3; // 0x48
	private NetworkDemoDriver <driver>5__4; // 0x50
	private Dictionary<string, int> <saved>5__5; // 0x58
	private Vector3 <handPos0>5__6; // 0x60
	private Quaternion <handRot0>5__7; // 0x6C
	private string[] <>7__wrap7; // 0x80
	private int <>7__wrap8; // 0x88
	private string <key>5__10; // 0x90
	private string <dataName>5__11; // 0x98
	private GameObject <go>5__12; // 0xA0
	private Gun <gun>5__13; // 0xA8
	private FireSelector <sel>5__14; // 0xB0
	private SelectorMode <spawn>5__15; // 0xB8
	private bool <spawnOk>5__16; // 0xB9
	private bool <safeEver>5__17; // 0xBA
	private bool <upSame>5__18; // 0xBB
	private bool <downSame>5__19; // 0xBC
	private bool <hookRefused>5__20; // 0xBD
	private bool <oldIndexOk>5__21; // 0xBE
	private int <k>5__22; // 0xC0
	private GunAttachments <att>5__23; // 0xC8
	private SelectorMode <m2>5__24; // 0xD0
	private SelectorMode <m3>5__25; // 0xD1
	private int <ign0>5__26; // 0xD4
	private SelectorMode <mHeld>5__27; // 0xD8
	private SelectorMode <mOff>5__28; // 0xD9
	private float <o10>5__29; // 0xDC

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
		char cVar2;
		bool bVar3;
		bool bVar4;
		byte bVar5;
		ushort uVar6;
		Wardraft_Weapons_Attachments_Loadout_o WVar7;
		int iVar8;
		Wardraft_Network_Items_ItemPrefabLibrary_o **ppWVar9;
		System_Collections_IEnumerator_o *pSVar10;
		Wardraft_Weapons_Gun_o *pWVar11;
		Wardraft_Interaction_IHandInteractable_o *pWVar12;
		UnityEngine_GameObject_o *pUVar13;
		Il2CppObject *pIVar14;
		System_String_o *pSVar15;
		Wardraft_Weapons_GunData_o *pWVar16;
		System_Action_ShotInfo__o *pSVar17;
		Wardraft_Weapons_GunSlide_o *pWVar18;
		Il2CppObject *arg2;
		System_Collections_Generic_Dictionary_string__int__o *pSVar19;
		System_Collections_Generic_List_object__o *__this_00;
		System_String_o *pSVar20;
		System_Array_o *pSVar21;
		Wardraft_Network_Items_NetWriter_o *__this_01;
		System_Byte_array *data;
		UnityEngine_Transform_o *pUVar22;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_02;
		Wardraft_Dev_FireSwitchSelfTest___c__DisplayClass19_0_o *pWVar23;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar24;
		Wardraft_Dev_FireSwitchSelfTest___c__DisplayClass19_1_o *pWVar25;
		Wardraft_Dev_FireSwitchSelfTest___c__DisplayClass19_2_o *__this_03;
		System_Object_array *pSVar26;
		long lVar27;
		Il2CppObject *pIVar28;
		undefined8 uVar29;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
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
		MethodInfo *in_x2;
		System_String_o *in_x3;
		MethodInfo *pMVar30;
		uint uVar31;
		System_Collections_Generic_List_HandGrabber__o *pSVar32;
		ulong uVar33;
		UnityEngine_Quaternion_StaticFields *pUVar34;
		System_String_o **ppSVar35;
		ulonglong uVar36;
		UnityEngine_Vector3_StaticFields *pUVar37;
		Wardraft_Weapons_Gun_o **ppWVar38;
		System_String_array *pSVar39;
		Wardraft_Weapons_GunData_o *pWVar40;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar41;
		System_String_array **ppSVar42;
		Wardraft_Weapons_FireSelector_o **ppWVar43;
		Wardraft_Interaction_HandGrabber_o *pWVar44;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar45;
		System_Text_StringBuilder_o *pSVar46;
		Wardraft_Weapons_Revolver_o *x_00;
		UnityEngine_Object_o *pUVar47;
		Wardraft_Weapons_FireSelector_o *pWVar48;
		Il2CppClass *baseData;
		System_String_o *pSVar49;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar50;
		System_Collections_Generic_Dictionary_string__int__o **ppSVar51;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar52;
		ulong uVar53;
		UnityEngine_Object_o *x_01;
		Wardraft_Interaction_HandGrabber_o **ppWVar54;
		Wardraft_Dev_FireSwitchSelfTest_o *__this_04;
		float fVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		float fVar59;
		float fVar60;
		float fVar61;
		float fVar62;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar63;
		UnityEngine_Quaternion_o UVar64;
		undefined1 auStack_1dc [4];
		byte abStack_1d8 [4];
		float fStack_1d4;
		byte abStack_1d0 [4];
		byte abStack_1cc [4];
		undefined1 auStack_1c8 [16];
		UnityEngine_Vector2_o UStack_1b8;
		float fStack_1b0;
		float fStack_1ac;
		float fStack_1a8;
		int iStack_1a4;
		ushort uStack_198;
		undefined6 uStack_196;
		System_String_array *pSStack_190;
		System_String_array *pSStack_188;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_180;
		Wardraft_Network_Items_GunNetState_o WStack_150;
		Wardraft_Network_Items_NetReader_o WStack_118;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_108 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_100 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_f8 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_b8;

		SStack_d0._list = 0x0;
		SStack_d0._8_8_ = 0;
		SStack_d0._current = 0x0;
		SStack_f0._list = 0x0;
		SStack_f0._8_8_ = 0;
		SStack_f0._current = 0x0;
		aWStack_f8[0].code = 0;
		aWStack_100[0].code = 0;
		aWStack_108[0].code = 0;
		WStack_118.data = 0x0;
		WStack_118.position = 0;
		WStack_118.failed = false;
		WStack_118._13_3_ = 0;
		WStack_150._48_4_ = 0;
		SStack_180._getEnumeratorRetType = 0;
		SStack_180._36_4_ = 0;
		WStack_150.foregripPoint.z = 0.0;
		WStack_150.spent = false;
		WStack_150.hasTube = false;
		WStack_150._30_2_ = 0;
		WStack_150.foregripPoint.x = 0.0;
		WStack_150.foregripPoint.y = 0.0;
		WStack_150.hasRevolver = false;
		WStack_150._41_1_ = 0;
		WStack_150.revolver = 0;
		WStack_150.reserve = 0;
		WStack_150.tubeRounds = 0;
		WStack_150.selector = 0;
		WStack_150.magId = 0;
		WStack_150.magRounds = 0;
		WStack_150.chambered = false;
		WStack_150.slideLocked = false;
		WStack_150.slideHeld = false;
		WStack_150.foregripHeld = false;
		WStack_150.hasMag = false;
		WStack_150._5_3_ = 0;
		SStack_180._8_8_ = 0;
		SStack_180._dictionary = 0x0;
		SStack_180._current.value = 0x0;
		SStack_180._current.key = 0x0;
		if (0x28 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_FireSwitchSelfTest._Running_k__BackingField = true;
			if (__this_04 == null) break;
			__this_04.fails = 0;
			pSVar46 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar46,"=== Fire switch / no safety self-test (v39 C1 C2 C5) ===\n");
			__this_04.r = pSVar46;
			func_0x026009b8(&__this_04.r,pSVar46);
			pWVar52 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			ppWVar9 = &this._lib_5__2;
			*ppWVar9 = pWVar52;
			func_0x026009b8();
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar32 = Wardraft_Interaction_HandGrabber.All;
			if (pSVar32 == null) break;
			if (pSVar32._size < 1) {
				pWVar44 = 0x0;
			}
			else {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar32 = Wardraft_Interaction_HandGrabber.All;
					if (pSVar32 == null) break;
				}
				pWVar44 =  System_Collections_Generic_List<object>.get_Item(pSVar32,0,  Method_System_Collections_Generic_List<HandGrabber>_get_Item__);
			}
			ppWVar54 = &this._hand_5__3;
			*ppWVar54 = pWVar44;
			func_0x026009b8(ppWVar54);
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar32 = Wardraft_Interaction_HandGrabber.All;
			if (pSVar32 == null) break;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_1c8, pSVar32,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_d0._index = auStack_1c8._8_4_;
			SStack_d0._version = auStack_1c8._12_4_;
			SStack_d0._list = auStack_1c8._0_8_;
			SStack_d0._current = UStack_1b8;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), pIVar14 = SStack_d0._current, bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pIVar14,null);
				if (bVar4) {
					if (*(int *)((long)pIVar14 + 0x20) == 5) {
						*ppWVar54 = pIVar14;
						func_0x026009b8(ppWVar54,pIVar14);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar45 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar50 = &this._driver_5__4;
			*ppWVar50 = pWVar45;
			func_0x026009b8(ppWVar50,pWVar45);
			bVar4 = UnityEngine_Object.op_Inequality(*ppWVar50,null);
			if (bVar4) {
				if (*ppWVar50 == null) break;
				UnityEngine_Behaviour.set_enabled(*ppWVar50,false);
			}
			pSVar19 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_int>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_int>.ctor(pSVar19,  Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
			ppSVar51 = &this._saved_5__5;
			*ppSVar51 = pSVar19;
			func_0x026009b8(ppSVar51,pSVar19);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
			if (__this_00 == null) break;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_1c8,__this_00, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
			SStack_f0._index = auStack_1c8._8_4_;
			SStack_f0._version = auStack_1c8._12_4_;
			SStack_f0._list = auStack_1c8._0_8_;
			SStack_f0._current = UStack_1b8;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), bVar4) {
				pSVar19 = *ppSVar51;
				pSVar15 = *(System_String_o **)((long)SStack_f0._current + 0x10);
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar8 = Wardraft_Weapons_Attachments_LoadoutStore.TestReadRaw(pSVar15);
				in_x3 =  Method_System_Collections_Generic_Dictionary<string,_int>_set_Item__;
				System_Collections_Generic_Dictionary<object,_int>.set_Item(pSVar19, pSVar15,iVar8,  Method_System_Collections_Generic_Dictionary<string,_int>_set_Item__);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
			pWVar44 = *ppWVar54;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar44,null);
			if (bVar4) {
				if ((*ppWVar54 == null) || (pUVar22 = UnityEngine_Component.get_transform(*ppWVar54), pUVar22 == null)) break;
				UVar63 = UnityEngine_Transform.get_position(pUVar22);
				fVar59 = UVar63.z;
				fVar58 = UVar63.y;
				fVar55 = UVar63.x;
			}
			else {
				pUVar37 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar55 = (pUVar37.zeroVector).x;
				fVar58 = (pUVar37.zeroVector).y;
				fVar59 = (pUVar37.zeroVector).z;
			}
			(this._handPos0_5__6).x = fVar55;
			(this._handPos0_5__6).y = fVar58;
			(this._handPos0_5__6).z = fVar59;
			pWVar44 = this._hand_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar44,null);
			if (bVar4) {
				if ((*ppWVar54 == null) || (pUVar22 = UnityEngine_Component.get_transform(*ppWVar54), pUVar22 == null)) break;
				UVar64 = UnityEngine_Transform.get_rotation(pUVar22);
				fVar60 = UVar64.w;
				fVar59 = UVar64.z;
				fVar58 = UVar64.y;
				fVar55 = UVar64.x;
			}
			else {
				pUVar34 = UnityEngine_Quaternion_TypeInfo.static_fields;
				fVar55 = (pUVar34.identityQuaternion).x;
				fVar58 = (pUVar34.identityQuaternion).y;
				fVar59 = (pUVar34.identityQuaternion).z;
				fVar60 = (pUVar34.identityQuaternion).w;
			}
			(this._handRot0_5__7).x = fVar55;
			(this._handRot0_5__7).y = fVar58;
			(this._handRot0_5__7).z = fVar59;
			(this._handRot0_5__7).w = fVar60;
			pSVar15 = "";
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar39 = Wardraft_Dev_FireSwitchSelfTest.Keys;
			if (pSVar39 == null) break;
			if ((int)pSVar39.Length < 1) {
				bVar4 = true;
			}
			else {
				uVar53 = 0;
				uVar33 = pSVar39.Length & 0xffffffff;
				bVar4 = true;
				do {
					if (uVar33 <= uVar53) goto code_r0x02945c9c;
					pSVar49 = pSVar39[uVar53];
					pWVar52 = *ppWVar9;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pWVar52,null);
					pUVar47 = 0x0;
					if (bVar3) {
						pWVar52 = *ppWVar9;
						if (pWVar52 == null) goto code_r0x02945c98;
						iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar52,pSVar49);
						pUVar47 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar52,iVar8);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar47,null);
					x_01 = 0x0;
					if (bVar3) {
						if (pUVar47 == null) goto code_r0x02945c98;
						x_01 =  UnityEngine_GameObject.GetComponent<object>(pUVar47, Method_UnityEngine_GameObject_GetComponent<Gun>__);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(x_01,null);
					if (bVar3) {
						ppSVar35 = &":missing";
		code_r0x02943be8:
						in_x3 = *ppSVar35;
						pSVar15 = System_String.Concat(pSVar15," ",pSVar49,in_x3);
		code_r0x02943c00:
						bVar4 = false;
					}
					else {
						if ((x_01 == null) || (x_01[1].monitor == null)) goto code_r0x02945c98;
						pSVar20 = UnityEngine_Object.get_name(x_01[1].monitor);
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo);
						}
						pWVar24 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar20);
						if (pUVar47 == null) goto code_r0x02945c98;
						pWVar48 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar47,true,  Method_UnityEngine_GameObject_GetComponentInChildren<FireSelector>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Inequality(pWVar48,null);
						if (!bVar3) {
							iVar8 = 0;
							if (pWVar24 != null) goto code_r0x02943b10;
		code_r0x02943b24:
							auStack_1c8._0_4_ = iVar8;
							pIVar14 = func_0x02600b74(int_TypeInfo,auStack_1c8);
							pSVar20 = " {0}: firing positions {1}, switch {2};";
							in_x3 = "no spec";
							if (pWVar24 != null) {
								if ((bool_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								in_x3 = System_Boolean.ToString((bool)((char)pWVar24 + 'A'));
							}
							pSVar20 = System_String.Format(pSVar20,pSVar49,pIVar14,in_x3);
							pSVar15 = System_String.Concat(pSVar15,pSVar20);
							if (pWVar24 != null) {
								cVar2 = pWVar24.fireSwitch;
								bVar4 = false;
								goto code_r0x02943bc0;
							}
							goto code_r0x02943c00;
						}
						pMVar30 = extraout_x1_00;
						if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar30 = extraout_x1_01;
						}
						iVar8 = Wardraft_Dev_FireSwitchSelfTest.FiringOf(pWVar48,pMVar30);
						if (pWVar24 == null) goto code_r0x02943b24;
		code_r0x02943b10:
						cVar2 = pWVar24.fireSwitch;
						if ((bool)cVar2 != 1 < iVar8) goto code_r0x02943b24;
		code_r0x02943bc0:
						if (cVar2 != '\0') {
							if (pWVar24.grips == null) goto code_r0x02945c98;
							if (pWVar24.grips.Length != 0) {
								ppSVar35 = &": takes a grip AND the switch (shared station panel spot);";
								goto code_r0x02943be8;
							}
						}
					}
					uVar31 = (uint)pSVar39.Length;
					uVar33 = (ulong)uVar31;
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)uVar31);
			}
			pSVar49 = "A. the FIRE SWITCH is offered exactly on the guns with a Semi / Auto lever (18C / PD7 / P60), none of them takes a grip";
			if (pSVar15 == null) break;
			pSVar20 = "";
			if (0 < pSVar15._stringLength) {
				pSVar20 = System_String.Concat(":",pSVar15);
			}
			pSVar15 = System_String.Concat(pSVar49,pSVar20);
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,in_x3);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aWStack_108[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			pMVar30 = 0x0;
			aWStack_f8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_108,4,0x12);
			if (aWStack_f8[0].code == 0x800) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_f8,0x12);
				if (!bVar4) goto code_r0x02943d70;
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = Wardraft_Weapons_Attachments_Loadout.SlotOf(0x12);
				if (bVar5 == 4) {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar30 = 0x0;
					aWStack_108[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_f8,4,0);
					bVar4 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_108,0x12);
					bVar4 = (bool)(~bVar4 & 1);
				}
				else {
					bVar4 = false;
				}
			}
			else {
		code_r0x02943d70:
				bVar4 = false;
			}
			auStack_1c8._0_2_ = aWStack_f8[0].code;
			pIVar14 = func_0x02600b74(ushort_TypeInfo,auStack_1c8);
			pSVar15 = System_String.Format("A. the switch = bit 11 ({0}), round-trips through its slot",pIVar14);
			if (__this_04 == null) break;
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,pMVar30);
			pSVar21 = func_0x02600adc(int___TypeInfo,4);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar21, _Field_<PrivateImplementationDetails>_90BCF45AAC435BE1825D1D706502CE6215B248F04A322CA17E95107E82285FE9);
			if (pSVar21 == null) break;
			if ((int)*(ulong *)(pSVar21 + 0x18) < 1) {
				bVar4 = true;
			}
			else {
				uVar53 = 0;
				uVar33 = *(ulong *)(pSVar21 + 0x18) & 0xffffffff;
				bVar4 = true;
				do {
					if (uVar33 <= uVar53) goto code_r0x02945c9c;
					auStack_1c8._0_8_ = auStack_1c8._0_8_ & 0xffffffffffff0000;
					Wardraft_Weapons_Attachments_Loadout.ctor(auStack_1c8, (ushort)*(undefined4 *)(pSVar21 + uVar53 * 4 + 0x20));
					aWStack_108[0].code = auStack_1c8._0_2_;
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_108,0x12);
					uVar33 = (ulong)*(uint *)(pSVar21 + 0x18);
					uVar53 = uVar53 + 1;
					bVar4 = (bool)(bVar4 & !bVar3);
				} while ((long)uVar53 < (long)(int)*(uint *)(pSVar21 + 0x18));
			}
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,"A. no old code (bits 0-10: every v2 / v3 save and network value) turns the switch on",pMVar30);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar6 = Wardraft_Weapons_Attachments_Loadout.Sanitize(0x805);
			if (uVar6 == 0x805) {
				auStack_1c8._0_8_ = auStack_1c8._0_8_ & 0xffffffffffff0000;
				Wardraft_Weapons_Attachments_Loadout.ctor(auStack_1c8,0x4800);
				bVar4 = auStack_1c8._0_2_ == 0x800;
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,"A. Sanitize keeps bit 11 (and drops the dressed bit 14 like before)",pMVar30);
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw("StoatA2Data",0x802);
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw("MartenC5Data",0x801);
			Wardraft_Weapons_Attachments_LoadoutStore.TestRemigrate(2);
			WVar7 = Wardraft_Weapons_Attachments_LoadoutStore.Get("StoatA2Data");
			if (WVar7.code == 0x802) {
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WVar7 = Wardraft_Weapons_Attachments_LoadoutStore.Get("MartenC5Data");
				bVar4 = WVar7.code == 1;
			}
			else {
				bVar4 = false;
			}
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar7 = Wardraft_Weapons_Attachments_LoadoutStore.Get("StoatA2Data");
			auStack_1c8._0_2_ = WVar7.code;
			pIVar14 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_1c8);
			WVar7 = Wardraft_Weapons_Attachments_LoadoutStore.Get("MartenC5Data");
			WStack_b8.grip._0_1_ = (byte)WVar7.code;
			WStack_b8.grip._1_1_ = (undefined1)(WVar7.code >> 8);
			pIVar28 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,&WStack_b8);
			pMVar30 = 0x0;
			pSVar15 = System_String.Format("A. saved: 18C keeps the switch ({0}), the C5 can't take it ({1})",pIVar14,pIVar28);
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,pMVar30);
			pWVar52 = *ppWVar9;
			if (pWVar52 == null) break;
			iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar52,"StoatA2");
			pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar52,iVar8);
			if ((pUVar13 == null) || (pIVar14 = UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar14 == null)) break;
			baseData = pIVar14[2].klass;
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aWStack_108[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			pMVar30 = 0x0;
			aWStack_100[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_108,1,4);
			WVar7.code = aWStack_f8[0].code;
			if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
			}
			pWVar16 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(baseData,WVar7);
			if (baseData == null) break;
			pWVar40 = Wardraft_Weapons_GunData.get_Root(baseData);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar16,pWVar40);
			if (bVar4) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar30 = 0x0;
				WVar7 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_100,4,0x12);
				if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
				}
				pWVar16 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(baseData,WVar7);
				pWVar40 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(baseData,aWStack_100[0]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar16,pWVar40);
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,"A. the switch changes NO number: no data copy, the hit name / damage / stats are the bare gun's (+ suppressor = the suppressor's copy)",pMVar30);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar24 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find("StoatA2Data");
			Wardraft_Weapons_Attachments_AttachmentCatalog.Mods(auStack_1c8,pWVar24,0x12);
			fVar58 = fStack_1ac;
			fVar55 = fStack_1b0;
			lVar27 = CONCAT62(uStack_196,uStack_198);
			pSVar15 = "";
			if (pSStack_188 == null) {
		code_r0x02944354:
				if (lVar27 == 0) break;
		code_r0x02944358:
				bVar4 = false;
			}
			else {
				pSVar15 = System_String.Join(" | ",pSStack_188);
				iVar8 = (int)pSStack_188.Length;
				if ((iVar8 < 3) || (4 < iVar8)) goto code_r0x02944354;
				if (pSVar15 == null) break;
				bVar4 = System_String.Contains(pSVar15,"UP = SEMI");
				if (((!bVar4) || (bVar4 = System_String.Contains(pSVar15,"DOWN = AUTO"), !bVar4)) || (bVar4 = System_String.Contains(pSVar15,"THUMBSTICK"), !bVar4)) goto code_r0x02944354;
				if (lVar27 == 0) break;
				if (*(long *)(lVar27 + 0x18) == 0) goto code_r0x02944358;
				if (pSStack_190 == null) break;
				if (pSStack_190.Length == 0) {
					bVar4 = false;
				}
				else if (fVar58 == 0.0) {
					if (fVar55 == 0.0) {
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar49 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(0x12);
						bVar4 = System_String.op_Equality(pSVar49,"FIRE SWITCH");
						if (!bVar4) goto code_r0x02944358;
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(0x12);
						bVar4 = (bool)(~bVar4 & 1);
					}
					else {
						bVar4 = false;
					}
				}
				else {
					bVar4 = false;
				}
			}
			auStack_1c8._0_4_ = (int)*(undefined8 *)(lVar27 + 0x18);
			pIVar14 = func_0x02600b74(int_TypeInfo,auStack_1c8);
			if (pSStack_190 == null) break;
			uVar36 = pSStack_190.Length;
			WStack_b8.grip._0_1_ = (byte)uVar36;
			WStack_b8.grip._1_1_ = (undefined1)(uVar36 >> 8);
			WStack_b8.grip._2_2_ = (undefined2)(uVar36 >> 0x10);
			pIVar28 = func_0x02600b74(int_TypeInfo,&WStack_b8);
			pSVar15 = System_String.Format("A. station text: \"{0}\" + {1} pro / {2} con, no weight, no model",pSVar15,pIVar14,pIVar28);
			if (__this_04 == null) break;
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,pIVar28);
			pSVar21 = func_0x02600adc(ushort___TypeInfo,3);
			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar21, _Field_<PrivateImplementationDetails>_22738F5D268D056F2CF384F5954239B004140D69662D294C7CC4C2A79056620E);
			if (pSVar21 == null) break;
			if (0 < (int)*(ulong *)(pSVar21 + 0x18)) {
				uVar53 = 0;
				uVar33 = *(ulong *)(pSVar21 + 0x18) & 0xffffffff;
				do {
					if (uVar33 <= uVar53) goto code_r0x02945c9c;
					uVar6 = *(ushort *)(pSVar21 + uVar53 * 2 + 0x20);
					__this_01 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
					Wardraft_Network_Items_NetWriter.ctor(__this_01);
					WStack_150.foregripPoint.z = 0.0;
					WStack_150.spent = false;
					WStack_150.hasTube = false;
					WStack_150._30_2_ = 0;
					WStack_150.foregripPoint.x = 0.0;
					WStack_150.foregripPoint.y = 0.0;
					WStack_150.hasRevolver = false;
					WStack_150._41_1_ = 0;
					WStack_150.revolver = 0;
					WStack_150.reserve = 0;
					WStack_150.magId = 0;
					WStack_150.magRounds = 0;
					WStack_150.chambered = true;
					WStack_150.slideLocked = false;
					WStack_150.slideHeld = false;
					WStack_150.foregripHeld = false;
					WStack_150.hasMag = false;
					WStack_150._5_3_ = 0;
					WStack_150._50_2_ = 0;
					WStack_150.loadout = uVar6;
					WStack_150.tubeRounds = 0;
					WStack_150.selector = 1;
					Wardraft_Network_Items_GunNetState.Write(&WStack_150,__this_01);
					if (__this_01 == null) goto code_r0x02945c98;
					data = Wardraft_Network_Items_NetWriter.ToArray(__this_01);
					Wardraft_Network_Items_NetReader.ctor(&WStack_118,data);
					Wardraft_Network_Items_GunNetState.Read(auStack_1c8,&WStack_118);
					iVar8 = iStack_1a4;
					bVar4 = uStack_198 == uVar6;
					auStack_1c8._0_2_ = uVar6;
					pIVar14 = func_0x02600b74(ushort_TypeInfo,auStack_1c8);
					pSVar15 = System_String.Format("A. the gun state carries loadout {0} + the lever position",pIVar14);
					Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,iVar8 == 1 && bVar4,pSVar15,pIVar28);
					uVar33 = (ulong)*(uint *)(pSVar21 + 0x18);
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)*(uint *)(pSVar21 + 0x18));
			}
			pWVar44 = *ppWVar54;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar44,null);
			if (!bVar4) {
				x = UnityEngine_Camera.get_main();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar4) {
					pWVar44 =  UnityEngine_Camera.get_main();
				}
				else {
					pWVar44 = *ppWVar54;
				}
				if ((pWVar44 == null) || (pUVar22 = UnityEngine_Component.get_transform(pWVar44), pUVar22 == null)) break;
				UVar63 = UnityEngine_Transform.get_forward(pUVar22);
				fVar59 = UVar63.z;
				fVar58 = UVar63.y;
				fVar55 = UVar63.x;
				pUVar37 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar62 = (pUVar37.upVector).x;
				fVar61 = (pUVar37.upVector).y;
				fVar60 = (pUVar37.upVector).z;
				fVar56 = fVar60 * fVar60 + fVar62 * fVar62 + fVar61 * fVar61;
				if (UnityEngine_Mathf.Epsilon <= fVar56) {
					fVar57 = fVar59 * fVar60 + fVar55 * fVar62 + fVar58 * fVar61;
					fVar55 = fVar55 - (fVar62 * fVar57) / fVar56;
					fVar58 = fVar58 - (fVar61 * fVar57) / fVar56;
					fVar59 = fVar59 - (fVar60 * fVar57) / fVar56;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar60 = SQRT(fVar59 * fVar59 + fVar55 * fVar55 + fVar58 * fVar58);
				if (fVar60 <= 1e-05) {
					pUVar37 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar55 = (pUVar37.zeroVector).x;
					fVar58 = (pUVar37.zeroVector).y;
					fVar59 = (pUVar37.zeroVector).z;
				}
				else {
					fVar55 = fVar55 / fVar60;
					fVar58 = fVar58 / fVar60;
					fVar59 = fVar59 / fVar60;
				}
				if (fVar55 * fVar55 + fVar58 * fVar58 + fVar59 * fVar59 < 0.5) {
					pUVar37 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar55 = (pUVar37.forwardVector).x;
					fVar58 = (pUVar37.forwardVector).y;
					fVar59 = (pUVar37.forwardVector).z;
				}
				if (*ppWVar54 == null) break;
				__this_02 = UnityEngine_Component.get_transform(*ppWVar54);
				UVar63 = UnityEngine_Transform.get_position(pUVar22);
				pUVar37 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar61 = (pUVar37.upVector).x;
				fVar62 = (pUVar37.upVector).y;
				fVar60 = (pUVar37.upVector).z;
				forward.y = fVar58;
				forward.x = fVar55;
				forward.z = fVar59;
				UVar64 = UnityEngine_Quaternion.LookRotation(forward,pUVar37.upVector);
				if (__this_02 == null) break;
				position.z = (fVar59 * 0.55 + UVar63.z) - fVar60 * 0.2;
				position.y = (fVar58 * 0.55 + UVar63.y) - fVar62 * 0.2;
				position.x = (fVar55 * 0.55 + UVar63.x) - fVar61 * 0.2;
				UnityEngine_Transform.SetPositionAndRotation(__this_02,position,UVar64);
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.__7__wrap7 = Wardraft_Dev_FireSwitchSelfTest.Keys;
				func_0x026009b8(&this.__7__wrap7);
				uVar31 = 0;
				this.__7__wrap8 = 0;
				goto code_r0x02944df4;
			}
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,false,"no local hand (play the core scene)",pIVar28);
			goto code_r0x02944564;
		case 1:
			this.__1__state = -1;
			if (this._go_5__12 != null) {
				pWVar11 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__12, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				ppWVar38 = &this._gun_5__13;
				*ppWVar38 = pWVar11;
				func_0x026009b8(ppWVar38,pWVar11);
				pWVar23 = this.__8__1;
				if (pWVar23 != null) {
					pWVar23.shots = 0;
					pWVar11 = *ppWVar38;
					pSVar17 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
					System_Action<ShotInfo>.ctor(pSVar17,pWVar23, (longlong) Method_Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_0_<Test>b__0__, 0x0);
					if (pWVar11 != null) {
						Wardraft_Weapons_Gun.add_Fired(pWVar11,pSVar17);
						pWVar44 = this._hand_5__3;
						auStack_1c8._0_8_ = 0x0;
						auStack_1c8._8_4_ = 0.0;
						auStack_1c8[0xc] = false;
						auStack_1c8[0xd] = false;
						auStack_1c8._14_2_ = 0;
						UStack_1b8.x = 0.0;
						UStack_1b8.y = 0.0;
						WStack_b8.grip._0_1_ = 0;
						WStack_b8.grip._1_1_ = 0;
						WStack_b8.grip._2_2_ = 0x3f80;
						WStack_b8.stick.x = 0.0;
						WStack_b8.stick.y = 0.0;
						WStack_b8.trigger = 0.0;
						WStack_b8.primary = false;
						WStack_b8.secondary = false;
						WStack_b8._10_2_ = 0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_1c8,&WStack_b8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar44 != null) {
							(pWVar44._Simulated_k__BackingField).value.stick = UStack_1b8;
							(pWVar44._Simulated_k__BackingField).value.trigger = (float)auStack_1c8._8_4_;
							(pWVar44._Simulated_k__BackingField).value.primary = (bool)auStack_1c8[0xc];
							(pWVar44._Simulated_k__BackingField).value.secondary = (bool)auStack_1c8[0xd];
							*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = auStack_1c8._14_2_;
							(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_1c8[0];
							*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_1c8._1_3_;
							(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_1c8._4_4_;
							if (this._go_5__12 != null) {
								pWVar44 = this._hand_5__3;
								pWVar12 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__12,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
								if (pWVar44 != null) {
									Wardraft_Interaction_HandGrabber.ForceGrab(pWVar44,pWVar12);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar8 = 2;
									goto code_r0x02945c1c;
								}
							}
						}
					}
				}
			}
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 3;
			goto code_r0x02945c1c;
		case 3:
			this.__1__state = -1;
			if (this._gun_5__13 == null) break;
			ppWVar43 = &this._sel_5__14;
			*ppWVar43 = this._gun_5__13.selector;
			func_0x026009b8(ppWVar43);
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar8 = System_Array.IndexOf<object>( Wardraft_Dev_FireSwitchSelfTest.SwitchGuns, this._dataName_5__11, Method_System_Array_IndexOf<string>__);
			pWVar48 = this._sel_5__14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar48,null);
			if (bVar4) {
				if (*ppWVar43 == null) break;
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(*ppWVar43);
			}
			else {
				bVar5 = 1;
			}
			this._spawn_5__15 = bVar5;
			pWVar48 = this._sel_5__14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar4 = UnityEngine_Object.op_Equality(pWVar48,null);
			if (bVar4) {
				bVar4 = true;
			}
			else {
				bVar4 = this._spawn_5__15 == 2;
				if (iVar8 < 0) {
					bVar4 = this._spawn_5__15 == 1;
				}
			}
			this._spawnOk_5__16 = bVar4;
			if (this._gun_5__13 == null) break;
			bVar4 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__13);
			this._safeEver_5__17 = bVar4;
			this._k_5__22 = 0;
			goto code_r0x02943194;
		case 4:
			this.__1__state = -1;
			if (this._gun_5__13 == null) break;
			bVar4 = this._safeEver_5__17;
			bVar3 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__13);
			this._safeEver_5__17 = (bool)(bVar4 | bVar3);
			iVar8 = this._k_5__22 + 1;
			this._k_5__22 = iVar8;
			if (2 < iVar8) {
				pWVar48 = this._sel_5__14;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x2 = 0x0;
				bVar4 = UnityEngine_Object.op_Equality(pWVar48,null);
				if (bVar4) {
					bVar4 = true;
				}
				else {
					if (this._sel_5__14 == null) break;
					bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
					bVar4 = this._spawn_5__15 == bVar5;
				}
				this._upSame_5__18 = bVar4;
				this._k_5__22 = 0;
		code_r0x02944970:
				pWVar44 = this._hand_5__3;
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,-1,0.0,in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar8 = 5;
				goto code_r0x02945c1c;
			}
		code_r0x02943194:
			pWVar44 = this._hand_5__3;
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,in_x2);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			iVar8 = 4;
			goto code_r0x02945a74;
		case 5:
			this.__1__state = -1;
			if (this._gun_5__13 == null) break;
			bVar4 = this._safeEver_5__17;
			bVar3 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__13);
			this._safeEver_5__17 = (bool)(bVar4 | bVar3);
			iVar8 = this._k_5__22 + 1;
			this._k_5__22 = iVar8;
			if (iVar8 < 3) goto code_r0x02944970;
			pWVar48 = this._sel_5__14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar48,null);
			if (bVar4) {
				bVar4 = true;
			}
			else {
				if (this._sel_5__14 == null) break;
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				bVar4 = this._spawn_5__15 == bVar5;
			}
			this._downSame_5__19 = bVar4;
			pWVar48 = this._sel_5__14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar48,null);
			if (bVar4) {
				bVar4 = true;
			}
			else {
				if (this._sel_5__14 == null) break;
				bVar4 = Wardraft_Weapons_FireSelector.TrySetMode(this._sel_5__14,0);
				bVar4 = (bool)(~bVar4 & 1);
			}
			this._hookRefused_5__20 = bVar4;
			pWVar48 = this._sel_5__14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar48,null);
			if (bVar4) {
				pWVar48 = this._sel_5__14;
				pMVar30 = extraout_x1_02;
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar30 = extraout_x1_03;
				}
				iVar8 = Wardraft_Dev_FireSwitchSelfTest.SafeIndexOf(pWVar48,pMVar30);
				if (-1 < iVar8) {
					if (this._sel_5__14 == null) break;
					Wardraft_Weapons_FireSelector.SetFromNetwork(this._sel_5__14,iVar8,false);
				}
			}
			pWVar48 = this._sel_5__14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar48,null);
			if (bVar4) {
				bVar4 = true;
			}
			else {
				if (this._sel_5__14 == null) break;
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				if (this._spawn_5__15 == bVar5) {
					if (this._gun_5__13 == null) break;
					bVar4 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__13);
					bVar4 = !bVar4;
				}
				else {
					bVar4 = false;
				}
			}
			this._oldIndexOk_5__21 = bVar4;
			if (this._gun_5__13 == null) break;
			x_00 = this._gun_5__13.revolver;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(x_00,null);
			if (bVar4) {
				if (this._gun_5__13 != null) {
					pMVar30 = 0x0;
					Wardraft_Weapons_Gun.DebugSetChambered(this._gun_5__13,true);
					if (this.__8__1 != null) {
						this._k_5__22 = this.__8__1.shots;
						pWVar44 = this._hand_5__3;
						if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Pull(pWVar44,2,pMVar30);
						this.__2__current = pSVar10;
						func_0x026009b8(&this.__2__current,pSVar10);
						iVar8 = 6;
						goto code_r0x02945c1c;
					}
				}
				break;
			}
			bVar4 = true;
			goto code_r0x0294286c;
		case 6:
			this.__1__state = -1;
			if (this.__8__1 == null) break;
			bVar4 = this.__8__1.shots == this._k_5__22 + 1;
		code_r0x0294286c:
			if ((this._spawnOk_5__16 & (this._safeEver_5__17 ^ 0xffU) & this._upSame_5__18 & this._downSame_5__19 & this._hookRefused_5__20 & this._oldIndexOk_5__21 & bVar4) == 0) {
				bVar5 = 0;
			}
			else {
				if (this._gun_5__13 == null) break;
				bVar5 = this._gun_5__13._FireSwitch_k__BackingField ^ 1;
			}
			pSVar26 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar26 == null) break;
			pSVar15 = this._key_5__10;
			if ((pSVar15 != null) && (lVar27 = func_0x02600b70(pSVar15,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0))
			{
		code_r0x02945cac:
				uVar29 = func_0x02600cac();
				FUN_02600b5c(uVar29,0);
			}
			if ((int)pSVar26.Length != 0) {
				pSVar26[0] = pSVar15;
				func_0x026009b8(pSVar26.m_Items,pSVar15);
				pWVar48 = this._sel_5__14;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar48,null);
				pSVar15 = "B. {0,-9}: never on safe; spawn mode {1}; no switch: 3 flicks up {2}, 3 down {3}; ";
				if (bVar3) {
					auStack_1c8._0_8_ = Wardraft_Weapons_SelectorMode_TypeInfo;
					UStack_1b8.x._0_1_ = this._spawn_5__15;
				}
				else {
					if ((this._gun_5__13 == null) || (pWVar16 = this._gun_5__13.data, pWVar16 == null)) break;
					auStack_1c8._0_8_ = Wardraft_Weapons_FireMode_TypeInfo;
					UStack_1b8.x = (float)pWVar16.fireMode;
				}
				auStack_1c8._8_4_ = -NAN;
				auStack_1c8[0xc] = true;
				auStack_1c8[0xd] = true;
				auStack_1c8._14_2_ = 0xffff;
				pSVar49 = System_Enum.ToString(auStack_1c8);
				if ((pSVar49 != null) && (lVar27 = func_0x02600b70(pSVar49,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
				if (1 < (uint)pSVar26.Length) {
					pSVar26[1] = pSVar49;
					func_0x026009b8(pSVar26.m_Items + 1,pSVar49);
					ppSVar35 = &"MOVED";
					if (this._upSame_5__18 != false) {
						ppSVar35 = &"nothing";
					}
					pSVar49 = *ppSVar35;
					if ((pSVar49 != null) && (lVar27 = func_0x02600b70(pSVar49,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
					if (2 < (uint)pSVar26.Length) {
						pSVar26[2] = pSVar49;
						func_0x026009b8(pSVar26.m_Items + 2,pSVar49);
						ppSVar35 = &"MOVED";
						if (this._downSame_5__19 != false) {
							ppSVar35 = &"nothing";
						}
						pSVar49 = *ppSVar35;
						if ((pSVar49 != null) && (lVar27 = func_0x02600b70(pSVar49,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
						if (3 < (uint)pSVar26.Length) {
							pSVar26[3] = pSVar49;
							func_0x026009b8(pSVar26.m_Items + 3,pSVar49);
							pSVar15 = System_String.Format(pSVar15,pSVar26);
							fStack_1d4 = (float)CONCAT31(fStack_1d4._1_3_,this._hookRefused_5__20);
							pIVar14 = func_0x02600b74(bool_TypeInfo,&fStack_1d4);
							abStack_1cc[0] = this._oldIndexOk_5__21;
							pIVar28 = func_0x02600b74(bool_TypeInfo,abStack_1cc);
							abStack_1d0[0] = bVar4;
							arg2 = func_0x02600b74(bool_TypeInfo,abStack_1d0);
							pSVar49 = System_String.Format("SAFE hook refused {0}; old Safe index -> spawn {1}; fires after {2}",pIVar14,pIVar28,arg2);
							pSVar15 = System_String.Concat(pSVar15,pSVar49);
							if (__this_04 != null) {
								Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar5 != 0,pSVar15,arg2);
								pWVar44 = this._hand_5__3;
								auStack_1c8._0_8_ = 0x0;
								auStack_1c8._8_4_ = 0.0;
								auStack_1c8[0xc] = false;
								auStack_1c8[0xd] = false;
								auStack_1c8._14_2_ = 0;
								UStack_1b8.x = 0.0;
								UStack_1b8.y = 0.0;
								WStack_b8.grip._0_1_ = 0;
								WStack_b8.grip._1_1_ = 0;
								WStack_b8.grip._2_2_ = 0;
								WStack_b8.trigger = 0.0;
								WStack_b8.primary = false;
								WStack_b8.secondary = false;
								WStack_b8._10_2_ = 0;
								WStack_b8.stick.x = 0.0;
								WStack_b8.stick.y = 0.0;
								System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_1c8,&WStack_b8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
								if (pWVar44 != null) {
									(pWVar44._Simulated_k__BackingField).value.stick = UStack_1b8;
									(pWVar44._Simulated_k__BackingField).value.trigger = (float)auStack_1c8._8_4_;
									(pWVar44._Simulated_k__BackingField).value.primary = (bool)auStack_1c8[0xc];
									(pWVar44._Simulated_k__BackingField).value.secondary = (bool)auStack_1c8[0xd];
									*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = auStack_1c8._14_2_;
									(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_1c8[0];
									*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_1c8._1_3_;
									(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_1c8._4_4_;
									if (this._hand_5__3 != null) {
										Wardraft_Interaction_HandGrabber.DropHeld(this._hand_5__3);
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										iVar8 = 7;
										goto code_r0x02945c1c;
									}
								}
							}
							break;
						}
					}
				}
			}
			goto code_r0x02945c9c;
		case 7:
			pUVar47 = this._go_5__12;
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar47);
			this.__8__1 = 0x0;
			func_0x026009b8(&this.__8__1,0);
			this._dataName_5__11 = 0x0;
			func_0x026009b8(&this._dataName_5__11,0);
			this._go_5__12 = 0x0;
			func_0x026009b8(&this._go_5__12,0);
			this._gun_5__13 = 0x0;
			func_0x026009b8(&this._gun_5__13,0);
			this._sel_5__14 = 0x0;
			func_0x026009b8(&this._sel_5__14,0);
			this._key_5__10 = 0x0;
			func_0x026009b8(&this._key_5__10,0);
			uVar31 = this.__7__wrap8 + 1;
			this.__7__wrap8 = uVar31;
		code_r0x02944df4:
			ppSVar42 = &this.__7__wrap7;
			pSVar39 = *ppSVar42;
			if (pSVar39 == null) break;
			uVar1 = (uint)pSVar39.Length;
			if ((int)uVar31 < (int)uVar1) {
				if (uVar1 <= uVar31) goto code_r0x02945c9c;
				ppSVar35 = &this._key_5__10;
				*ppSVar35 = pSVar39[(int)uVar31];
				func_0x026009b8(ppSVar35);
				pWVar23 =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_0_TypeInfo);
				System_Object.ctor(pWVar23);
				this.__8__1 = pWVar23;
				func_0x026009b8(&this.__8__1,pWVar23);
				pWVar52 = this._lib_5__2;
				if (pWVar52 != null) {
					iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar52,*ppSVar35);
					pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar52,iVar8);
					if (((pUVar13 != null) && (pIVar14 = UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar14 != null)) && (pIVar14[2].klass != null)) {
						pSVar15 = UnityEngine_Object.get_name(pIVar14[2].klass);
						ppSVar35 = &this._dataName_5__11;
						*ppSVar35 = pSVar15;
						func_0x026009b8(ppSVar35,pSVar15);
						pSVar15 = *ppSVar35;
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar24 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar15);
						if (pWVar24 != null) {
							pSVar15 = *ppSVar35;
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							WVar7.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
							}
							Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar15,WVar7);
						}
						if ((this._hand_5__3 != null) && (pUVar22 = UnityEngine_Component.get_transform(this._hand_5__3), pUVar22 != null)) {
							UVar63 = UnityEngine_Transform.get_position(pUVar22);
							if ((this._hand_5__3 != null) && (pUVar22 = UnityEngine_Component.get_transform(this._hand_5__3), pUVar22 != null)) {
								UVar64 = UnityEngine_Transform.get_rotation(pUVar22);
								pMVar30 = extraout_x1_04;
								if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar30 = extraout_x1_05;
								}
								pUVar13 = Wardraft_Dev_FireSwitchSelfTest.Spawn(pUVar13,UVar63,UVar64,pMVar30);
								this._go_5__12 = pUVar13;
								func_0x026009b8();
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								this.__1__state = 1;
								return true;
							}
						}
					}
				}
				break;
			}
			*ppSVar42 = 0x0;
			func_0x026009b8(ppSVar42,0);
			pSVar39 = func_0x02600adc(string___TypeInfo,3);
			if (pSVar39 == null) break;
			if ((int)pSVar39.Length == 0) goto code_r0x02945c9c;
			pSVar39[0] = "StoatA2";
			func_0x026009b8(pSVar39.m_Items);
			if ((uint)pSVar39.Length < 2) goto code_r0x02945c9c;
			pSVar39[1] = "WrenPDW";
			func_0x026009b8(pSVar39.m_Items + 1);
			if ((uint)pSVar39.Length < 3) goto code_r0x02945c9c;
			pSVar39[2] = "Hornet50";
			func_0x026009b8();
			this.__7__wrap7 = pSVar39;
			func_0x026009b8(ppSVar42,pSVar39);
			uVar31 = 0;
			this.__7__wrap8 = 0;
			goto code_r0x029450b0;
		case 8:
			this.__1__state = -1;
			if (this._go_5__12 != null) {
				pWVar11 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__12, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				ppWVar38 = &this._gun_5__13;
				*ppWVar38 = pWVar11;
				func_0x026009b8(ppWVar38,pWVar11);
				if (this._go_5__12 != null) {
					pWVar41 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__12,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
					this._att_5__23 = pWVar41;
					func_0x026009b8(&this._att_5__23,pWVar41);
					pWVar25 = this.__8__2;
					if (pWVar25 != null) {
						pWVar25.shots = 0;
						pWVar11 = *ppWVar38;
						pSVar17 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
						System_Action<ShotInfo>.ctor(pSVar17,pWVar25, (longlong) Method_Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_1_<Test>b__1__, 0x0);
						if (pWVar11 != null) {
							Wardraft_Weapons_Gun.add_Fired(pWVar11,pSVar17);
							pWVar44 = this._hand_5__3;
							auStack_1c8._0_8_ = 0x0;
							auStack_1c8._8_4_ = 0.0;
							auStack_1c8[0xc] = false;
							auStack_1c8[0xd] = false;
							auStack_1c8._14_2_ = 0;
							UStack_1b8.x = 0.0;
							UStack_1b8.y = 0.0;
							WStack_b8.grip._0_1_ = 0;
							WStack_b8.grip._1_1_ = 0;
							WStack_b8.grip._2_2_ = 0x3f80;
							WStack_b8.stick.x = 0.0;
							WStack_b8.stick.y = 0.0;
							WStack_b8.trigger = 0.0;
							WStack_b8.primary = false;
							WStack_b8.secondary = false;
							WStack_b8._10_2_ = 0;
							System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_1c8,&WStack_b8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
							if (pWVar44 != null) {
								(pWVar44._Simulated_k__BackingField).value.stick = UStack_1b8;
								(pWVar44._Simulated_k__BackingField).value.trigger = (float)auStack_1c8._8_4_;
								(pWVar44._Simulated_k__BackingField).value.primary = (bool)auStack_1c8[0xc];
								(pWVar44._Simulated_k__BackingField).value.secondary = (bool)auStack_1c8[0xd];
								*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = auStack_1c8._14_2_;
								(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_1c8[0];
								*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_1c8._1_3_;
								(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_1c8._4_4_;
								if (this._go_5__12 != null) {
									pWVar44 = this._hand_5__3;
									pWVar12 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__12,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
									if (pWVar44 != null) {
										Wardraft_Interaction_HandGrabber.ForceGrab(pWVar44,pWVar12);
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										iVar8 = 9;
										goto code_r0x02945c1c;
									}
								}
							}
						}
					}
				}
			}
			break;
		case 9:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 10;
			goto code_r0x02945c1c;
		case 10:
			this.__1__state = -1;
			if (this._gun_5__13 == null) break;
			ppWVar43 = &this._sel_5__14;
			*ppWVar43 = this._gun_5__13.selector;
			func_0x026009b8(ppWVar43);
			if (this._gun_5__13 == null) break;
			if (this._gun_5__13._FireSwitch_k__BackingField == false) {
		code_r0x02943118:
				bVar4 = false;
			}
			else {
				if (this._att_5__23 == null) break;
				aWStack_108[0].code = (this._att_5__23._Current_k__BackingField).code;
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_108,0x12);
				if (!bVar4) goto code_r0x02943118;
				pWVar11 = this._gun_5__13;
				if (pWVar11 == null) break;
				pWVar40 = pWVar11.data;
				pWVar16 = Wardraft_Weapons_Gun.get_BaseData(pWVar11);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar40,pWVar16);
				if (bVar4) {
					if (*ppWVar43 == null) break;
					bVar5 = Wardraft_Weapons_FireSelector.get_Mode(*ppWVar43);
					bVar4 = bVar5 == 2;
				}
				else {
					bVar4 = false;
				}
			}
			pSVar39 = func_0x02600adc(string___TypeInfo,5);
			if (pSVar39 == null) break;
			if ((int)pSVar39.Length != 0) {
				pSVar39[0] = "C. ";
				func_0x026009b8(pSVar39.m_Items);
				if (1 < (uint)pSVar39.Length) {
					pSVar39[1] = this._key_5__10;
					func_0x026009b8(pSVar39.m_Items + 1);
					if (2 < (uint)pSVar39.Length) {
						pSVar39[2] = ": grabbed with the saved FIRE SWITCH: on, no data copy (";
						func_0x026009b8();
						if ((this._gun_5__13 == null) || (pWVar16 = this._gun_5__13.data, pWVar16 == null)) break;
						pSVar15 = UnityEngine_Object.get_name(pWVar16);
						if (3 < (uint)pSVar39.Length) {
							pSVar39[3] = pSVar15;
							func_0x026009b8(pSVar39.m_Items + 3,pSVar15);
							if (4 < (uint)pSVar39.Length) {
								pSVar39[4] = "), starts on Auto";
								func_0x026009b8();
								pSVar15 = System_String.Concat(pSVar39);
								if (__this_04 != null) {
									Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,in_x3);
									pWVar44 = this._hand_5__3;
									if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,pSVar15);
									this.__2__current = pSVar10;
									func_0x026009b8(&this.__2__current,pSVar10);
									iVar8 = 0xb;
									goto code_r0x02945a74;
								}
								break;
							}
						}
					}
				}
			}
			goto code_r0x02945c9c;
		case 0xb:
			this.__1__state = -1;
			if (this._sel_5__14 != null) {
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				this._spawn_5__15 = bVar5;
				if (this.__8__2 != null) {
					this._k_5__22 = this.__8__2.shots;
					pWVar11 = this._gun_5__13;
					pWVar44 = this._hand_5__3;
					if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_Dev_FireSwitchSelfTest.PullFed(pWVar11,pWVar44,0.4,in_x2);
					this.__2__current = pSVar10;
					func_0x026009b8(&this.__2__current,pSVar10);
					iVar8 = 0xc;
					goto code_r0x02945c1c;
				}
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if (this.__8__2 != null) {
				this._oldIndexOk_5__21 = this.__8__2.shots == this._k_5__22 + 1;
				pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar14,0.35);
				this.__2__current = pIVar14;
				func_0x026009b8(&this.__2__current,pIVar14);
				iVar8 = 0xd;
				goto code_r0x02945c1c;
			}
			break;
		case 0xd:
			this.__1__state = -1;
			pWVar44 = this._hand_5__3;
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,-1,0.0,in_x2);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			iVar8 = 0xe;
			goto code_r0x02945c1c;
		case 0xe:
			this.__1__state = -1;
			if (this.__8__2 != null) {
				this._k_5__22 = this.__8__2.shots;
				pWVar11 = this._gun_5__13;
				pWVar44 = this._hand_5__3;
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_FireSwitchSelfTest.PullFed(pWVar11,pWVar44,0.4,in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar8 = 0xf;
				goto code_r0x02945c1c;
			}
			break;
		case 0xf:
			this.__1__state = -1;
			if (this.__8__2 != null) {
				this._hookRefused_5__20 = 2 < this.__8__2.shots - this._k_5__22;
				pWVar44 = this._hand_5__3;
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar8 = 0x10;
				goto code_r0x02945a74;
			}
			break;
		case 0x10:
			this.__1__state = -1;
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.35);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar8 = 0x11;
			goto code_r0x02942908;
		case 0x11:
			this.__1__state = -1;
			pWVar44 = this._hand_5__3;
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,in_x2);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			iVar8 = 0x12;
			goto code_r0x02945a74;
		case 0x12:
			this.__1__state = -1;
			this._oldIndexOk_5__21 = (bool)(this._hookRefused_5__20 & this._oldIndexOk_5__21);
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.35);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar8 = 0x13;
			goto code_r0x02942908;
		case 0x13:
			this.__1__state = -1;
			pWVar44 = this._hand_5__3;
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,in_x2);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			iVar8 = 0x14;
			goto code_r0x02945a74;
		case 0x14:
			this.__1__state = -1;
			if (this._sel_5__14 != null) {
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				this._m2_5__24 = bVar5;
				pWVar44 = this._hand_5__3;
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,-1,0.0,in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar8 = 0x15;
				goto code_r0x02945c1c;
			}
			break;
		case 0x15:
			this.__1__state = -1;
			if (this._sel_5__14 != null) {
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				this._m3_5__25 = bVar5;
				pWVar44 = this._hand_5__3;
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,-1,0.0,in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar8 = 0x16;
				goto code_r0x02945c1c;
			}
			break;
		case 0x16:
			this.__1__state = -1;
			if (this._sel_5__14 == null) break;
			bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
			if (((this._spawn_5__15 == 1 & this._oldIndexOk_5__21) == 0) || (this._m2_5__24 != 1))
			{
		code_r0x0294567c:
				bVar4 = false;
			}
			else {
				if (this._gun_5__13 == null) break;
				bVar4 = Wardraft_Weapons_Gun.get_IsSafe(this._gun_5__13);
				if (bVar4) {
					bVar4 = false;
				}
				else if (this._m3_5__25 == 2) {
					if (bVar5 != 2) goto code_r0x0294567c;
					if (this._gun_5__13 == null) break;
					iVar8 = Wardraft_Weapons_Gun.get_CurrentFireMode(this._gun_5__13);
					bVar4 = iVar8 == 1;
				}
				else {
					bVar4 = false;
				}
			}
			pSVar26 = func_0x02600adc(object___TypeInfo,6);
			if (pSVar26 == null) break;
			pSVar15 = this._key_5__10;
			if ((pSVar15 != null) && (lVar27 = func_0x02600b70(pSVar15,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
			if ((int)pSVar26.Length != 0) {
				pSVar26[0] = pSVar15;
				func_0x026009b8(pSVar26.m_Items,pSVar15);
				auStack_1c8[0] = this._spawn_5__15;
				pIVar14 = func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,auStack_1c8);
				if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
				if (1 < (uint)pSVar26.Length) {
					pSVar26[1] = pIVar14;
					func_0x026009b8(pSVar26.m_Items + 1,pIVar14);
					WStack_b8.grip._0_1_ = this._oldIndexOk_5__21;
					pIVar14 = func_0x02600b74(bool_TypeInfo,&WStack_b8);
					if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
					if (2 < (uint)pSVar26.Length) {
						pSVar26[2] = pIVar14;
						func_0x026009b8(pSVar26.m_Items + 2,pIVar14);
						fStack_1d4 = (float)CONCAT31(fStack_1d4._1_3_,this._m2_5__24);
						pIVar14 =  func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,&fStack_1d4);
						if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
						if (3 < (uint)pSVar26.Length) {
							pSVar26[3] = pIVar14;
							func_0x026009b8(pSVar26.m_Items + 3,pIVar14);
							abStack_1cc[0] = this._m3_5__25;
							pIVar14 =  func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,abStack_1cc);
							if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
							if (4 < (uint)pSVar26.Length) {
								pSVar26[4] = pIVar14;
								func_0x026009b8(pSVar26.m_Items + 4,pIVar14);
								abStack_1d0[0] = bVar5;
								pIVar14 =  func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,abStack_1d0);
								if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
								if (5 < (uint)pSVar26.Length) {
									pSVar26[5] = pIVar14;
									func_0x026009b8(pSVar26.m_Items + 5,pIVar14);
									pSVar15 = System_String.Format("C. {0}: up = {1} (one shot per held pull + down = Auto bursts: {2}), up again = {3} (no Safe), down = {4}, down again = {5}",pSVar26);
									if (__this_04 != null) {
										Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,in_x3);
										if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										this._ign0_5__26 = Wardraft_Weapons_Gun. _SelectorFlicksIgnored_k__BackingField;
										pWVar44 = this._hand_5__3;
										if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.9,pSVar15);
										this.__2__current = pSVar10;
										func_0x026009b8(&this.__2__current,pSVar10);
										iVar8 = 0x17;
										goto code_r0x02945a74;
									}
									break;
								}
							}
						}
					}
				}
			}
			goto code_r0x02945c9c;
		case 0x17:
			this.__1__state = -1;
			if (this._sel_5__14 != null) {
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				this._mHeld_5__27 = bVar5;
				if (this._gun_5__13 != null) {
					pMVar30 = 0x0;
					Wardraft_Weapons_Gun.DebugSetChambered(this._gun_5__13,true);
					pWVar44 = this._hand_5__3;
					if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Pull(pWVar44,2,pMVar30);
					this.__2__current = pSVar10;
					func_0x026009b8(&this.__2__current,pSVar10);
					iVar8 = 0x18;
					goto code_r0x02945c1c;
				}
			}
			break;
		case 0x18:
			this.__1__state = -1;
			pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar14,0.1);
			this.__2__current = pIVar14;
			func_0x026009b8(&this.__2__current,pIVar14);
			iVar8 = 0x19;
		code_r0x02942908:
			this.__1__state = iVar8;
			return true;
		case 0x19:
			this.__1__state = -1;
			pWVar44 = this._hand_5__3;
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,in_x2);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			iVar8 = 0x1a;
			goto code_r0x02945a74;
		case 0x1a:
			this.__1__state = -1;
			if (this._sel_5__14 != null) {
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				bVar4 = false;
				if ((this._mHeld_5__27 == 2) && (bVar5 == 2)) {
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = this._ign0_5__26 + 2 <= Wardraft_Weapons_Gun._SelectorFlicksIgnored_k__BackingField;
				}
				pSVar26 = func_0x02600adc(object___TypeInfo,4);
				if (pSVar26 != null) {
					pSVar15 = this._key_5__10;
					if ((pSVar15 == null) || (lVar27 = func_0x02600b70(pSVar15,(((pSVar26.obj).klass)._1).element_class), lVar27 != 0)) {
						if ((int)pSVar26.Length != 0) {
							pSVar26[0] = pSVar15;
							func_0x026009b8(pSVar26.m_Items,pSVar15);
							WStack_b8.grip._0_1_ = this._mHeld_5__27;
							pIVar14 =  func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,&WStack_b8);
							if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
							if (1 < (uint)pSVar26.Length) {
								pSVar26[1] = pIVar14;
								func_0x026009b8(pSVar26.m_Items + 1,pIVar14);
								fStack_1d4 = (float)CONCAT31(fStack_1d4._1_3_,bVar5);
								pIVar14 =  func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,&fStack_1d4);
								if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
								if (2 < (uint)pSVar26.Length) {
									pSVar26[2] = pIVar14;
									func_0x026009b8(pSVar26.m_Items + 2,pIVar14);
									if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Weapons_Gun_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									auStack_1c8._0_4_ = Wardraft_Weapons_Gun. _SelectorFlicksIgnored_k__BackingField - this._ign0_5__26;
									pIVar14 = func_0x02600b74(int_TypeInfo,auStack_1c8);
									if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
									if (3 < (uint)pSVar26.Length) {
										pSVar26[3] = pIVar14;
										func_0x026009b8(pSVar26.m_Items + 3,pIVar14);
										pSVar15 = System_String.Format("C. {0}: a flick with the trigger held ({1}) or 0.1 s after a shot ({2}) is ignored ({3} ignored)",pSVar26);
										if (__this_04 != null) {
											Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,in_x3);
											pIVar14 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
											UnityEngine_WaitForSeconds.ctor(pIVar14,0.4);
											this.__2__current = pIVar14;
											func_0x026009b8(&this.__2__current,pIVar14);
											iVar8 = 0x1b;
											goto code_r0x02945c1c;
										}
										break;
									}
								}
							}
						}
						goto code_r0x02945c9c;
					}
					goto code_r0x02945cac;
				}
			}
			break;
		case 0x1b:
			this.__1__state = -1;
			pWVar44 = this._hand_5__3;
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,in_x2);
			this.__2__current = pSVar10;
			func_0x026009b8(&this.__2__current,pSVar10);
			iVar8 = 0x1c;
		code_r0x02945a74:
			this.__1__state = iVar8;
			return true;
		case 0x1c:
			this.__1__state = -1;
			if (this._sel_5__14 != null) {
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				this._downSame_5__19 = bVar5 == 1;
				pWVar41 = this._att_5__23;
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pWVar41 != null) {
					Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar41,(Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare).code);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 0x1d;
					goto code_r0x02945c1c;
				}
			}
			break;
		case 0x1d:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 0x1e;
		code_r0x02945c1c:
			this.__1__state = iVar8;
			return true;
		case 0x1e:
			this.__1__state = -1;
			if (this._sel_5__14 != null) {
				bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				this._mOff_5__28 = bVar5;
				pWVar44 = this._hand_5__3;
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_FireSwitchSelfTest.Flick(pWVar44,1,0.0,in_x2);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar8 = 0x1f;
				goto code_r0x02945a74;
			}
			break;
		case 0x1f:
			this.__1__state = -1;
			if (this._downSame_5__19 == false) {
		code_r0x02942668:
				bVar4 = false;
			}
			else {
				if (this._gun_5__13 == null) break;
				if (this._gun_5__13._FireSwitch_k__BackingField != false) goto code_r0x02942668;
				if (this._mOff_5__28 == 2) {
					if (this._sel_5__14 == null) break;
					bVar5 = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
					bVar4 = bVar5 == 2;
				}
				else {
					bVar4 = false;
				}
			}
			pSVar15 = this._key_5__10;
			fStack_1d4 = (float)CONCAT31(fStack_1d4._1_3_,this._mOff_5__28);
			pIVar14 = func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,&fStack_1d4);
			if (this._sel_5__14 != null) {
				abStack_1cc[0] = Wardraft_Weapons_FireSelector.get_Mode(this._sel_5__14);
				pIVar28 = func_0x02600b74(Wardraft_Weapons_SelectorMode_TypeInfo,abStack_1cc);
				pSVar15 = System_String.Format("C. {0}: switch taken off while on Semi: back on {1} at once, a flick does nothing ({2})",pSVar15,pIVar14,pIVar28);
				if (__this_04 != null) {
					Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,pIVar28);
					pWVar44 = this._hand_5__3;
					auStack_1c8._0_8_ = 0x0;
					auStack_1c8._8_4_ = 0.0;
					auStack_1c8[0xc] = false;
					auStack_1c8[0xd] = false;
					auStack_1c8._14_2_ = 0;
					UStack_1b8.x = 0.0;
					UStack_1b8.y = 0.0;
					WStack_b8.grip._0_1_ = 0;
					WStack_b8.grip._1_1_ = 0;
					WStack_b8.grip._2_2_ = 0;
					WStack_b8.trigger = 0.0;
					WStack_b8.primary = false;
					WStack_b8.secondary = false;
					WStack_b8._10_2_ = 0;
					WStack_b8.stick.x = 0.0;
					WStack_b8.stick.y = 0.0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_1c8,&WStack_b8, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar44 != null) {
						(pWVar44._Simulated_k__BackingField).value.stick = UStack_1b8;
						(pWVar44._Simulated_k__BackingField).value.trigger = (float)auStack_1c8._8_4_;
						(pWVar44._Simulated_k__BackingField).value.primary = (bool)auStack_1c8[0xc];
						(pWVar44._Simulated_k__BackingField).value.secondary = (bool)auStack_1c8[0xd];
						*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = auStack_1c8._14_2_;
						(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_1c8[0];
						*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_1c8._1_3_;
						(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_1c8._4_4_;
						if (this._hand_5__3 != null) {
							Wardraft_Interaction_HandGrabber.DropHeld(this._hand_5__3);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar8 = 0x20;
							goto code_r0x02945c1c;
						}
					}
				}
			}
			break;
		case 0x20:
			pUVar47 = this._go_5__12;
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar47);
			this.__8__2 = 0x0;
			func_0x026009b8(&this.__8__2,0);
			this._go_5__12 = 0x0;
			func_0x026009b8(&this._go_5__12,0);
			this._gun_5__13 = 0x0;
			func_0x026009b8(&this._gun_5__13,0);
			this._att_5__23 = 0x0;
			func_0x026009b8(&this._att_5__23,0);
			this._sel_5__14 = 0x0;
			func_0x026009b8(&this._sel_5__14,0);
			this._key_5__10 = 0x0;
			func_0x026009b8(&this._key_5__10,0);
			uVar31 = this.__7__wrap8 + 1;
			this.__7__wrap8 = uVar31;
		code_r0x029450b0:
			pSVar39 = this.__7__wrap7;
			if (pSVar39 != null) {
				uVar1 = (uint)pSVar39.Length;
				if ((int)uVar31 < (int)uVar1) {
					if (uVar1 <= uVar31) {
		code_r0x02945c9c:
						ThrowIndexOutOfRangeException();
					}
					ppSVar35 = &this._key_5__10;
					*ppSVar35 = pSVar39[(int)uVar31];
					func_0x026009b8(ppSVar35);
					pWVar25 =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_1_TypeInfo);
					System_Object.ctor(pWVar25);
					this.__8__2 = pWVar25;
					func_0x026009b8(&this.__8__2,pWVar25);
					pWVar52 = this._lib_5__2;
					if (pWVar52 != null) {
						iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar52,*ppSVar35);
						pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar52,iVar8);
						if (((pUVar13 != null) && (pIVar14 = UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar14 != null)) && (pIVar14[2].klass != null)) {
							pSVar15 = UnityEngine_Object.get_name(pIVar14[2].klass);
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
							}
							aWStack_108[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
							WVar7 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_108,4,0x12);
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
							}
							Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar15,WVar7);
							if ((this._hand_5__3 != null) && (pUVar22 = UnityEngine_Component.get_transform(this._hand_5__3), pUVar22 != null)) {
								UVar63 = UnityEngine_Transform.get_position(pUVar22);
								if ((this._hand_5__3 != null) && (pUVar22 = UnityEngine_Component.get_transform(this._hand_5__3), pUVar22 != null)) {
									UVar64 = UnityEngine_Transform.get_rotation(pUVar22);
									pMVar30 = extraout_x1_06;
									if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar30 = extraout_x1_07;
									}
									pUVar13 = Wardraft_Dev_FireSwitchSelfTest.Spawn(pUVar13,UVar63,UVar64,pMVar30);
									this._go_5__12 = pUVar13;
									func_0x026009b8();
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar8 = 8;
									goto code_r0x02945c1c;
								}
							}
						}
					}
				}
				else {
					this.__7__wrap7 = 0x0;
					func_0x026009b8(&this.__7__wrap7,0);
					__this_03 =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_2_TypeInfo);
					System_Object.ctor(__this_03);
					this.__8__3 = __this_03;
					func_0x026009b8(&this.__8__3,__this_03);
					pWVar52 = this._lib_5__2;
					if (pWVar52 != null) {
						iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar52,"Harrow12");
						pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar52,iVar8);
						if ((this._hand_5__3 != null) && (pUVar22 = UnityEngine_Component.get_transform(this._hand_5__3), pUVar22 != null)) {
							UVar63 = UnityEngine_Transform.get_position(pUVar22);
							if ((this._hand_5__3 != null) && (pUVar22 = UnityEngine_Component.get_transform(this._hand_5__3), pUVar22 != null)) {
								UVar64 = UnityEngine_Transform.get_rotation(pUVar22);
								pMVar30 = extraout_x1_08;
								if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar30 = extraout_x1_09;
								}
								pUVar13 = Wardraft_Dev_FireSwitchSelfTest.Spawn(pUVar13,UVar63,UVar64,pMVar30);
								this._go_5__12 = pUVar13;
								func_0x026009b8();
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar8 = 0x21;
								goto code_r0x02945c1c;
							}
						}
					}
				}
			}
			break;
		case 0x21:
			this.__1__state = -1;
			if (this._go_5__12 != null) {
				pWVar11 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__12, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				ppWVar38 = &this._gun_5__13;
				*ppWVar38 = pWVar11;
				func_0x026009b8(ppWVar38,pWVar11);
				if ((*ppWVar38 != null) && (this.__8__3 != null)) {
					this.__8__3.slide = (*ppWVar38).slide;
					func_0x026009b8();
					pWVar44 = this._hand_5__3;
					auStack_1c8._0_8_ = 0x0;
					auStack_1c8._8_4_ = 0.0;
					auStack_1c8[0xc] = false;
					auStack_1c8[0xd] = false;
					auStack_1c8._14_2_ = 0;
					UStack_1b8.x = 0.0;
					UStack_1b8.y = 0.0;
					WStack_b8.grip._0_1_ = 0;
					WStack_b8.grip._1_1_ = 0;
					WStack_b8.grip._2_2_ = 0x3f80;
					WStack_b8.stick.x = 0.0;
					WStack_b8.stick.y = 0.0;
					WStack_b8.trigger = 0.0;
					WStack_b8.primary = false;
					WStack_b8.secondary = false;
					WStack_b8._10_2_ = 0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_1c8,&WStack_b8, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar44 != null) {
						(pWVar44._Simulated_k__BackingField).value.stick = UStack_1b8;
						(pWVar44._Simulated_k__BackingField).value.trigger = (float)auStack_1c8._8_4_;
						(pWVar44._Simulated_k__BackingField).value.primary = (bool)auStack_1c8[0xc];
						(pWVar44._Simulated_k__BackingField).value.secondary = (bool)auStack_1c8[0xd];
						*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = auStack_1c8._14_2_;
						(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_1c8[0];
						*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_1c8._1_3_;
						(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_1c8._4_4_;
						if (this._go_5__12 != null) {
							pWVar44 = this._hand_5__3;
							pWVar12 =  UnityEngine_GameObject.GetComponent<object>(this._go_5__12,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
							if (pWVar44 != null) {
								Wardraft_Interaction_HandGrabber.ForceGrab(pWVar44,pWVar12);
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar8 = 0x22;
								goto code_r0x02945c1c;
							}
						}
					}
				}
			}
			break;
		case 0x22:
			this.__1__state = -1;
			if (this.__8__3 != null) {
				pSVar10 = Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_2.<Test>g__To_2(this.__8__3,0.1,method);
				this.__2__current = pSVar10;
				func_0x026009b8(&this.__2__current,pSVar10);
				iVar8 = 0x23;
				goto code_r0x02945c1c;
			}
			break;
		case 0x23:
			this.__1__state = -1;
			if (this._gun_5__13 != null) {
				bVar4 = Wardraft_Weapons_Gun.get_ActionClosed(this._gun_5__13);
				this._downSame_5__19 = bVar4;
				if ((this.__8__3 != null) && (pWVar18 = this.__8__3.slide, pWVar18 != null)) {
					fVar55 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar18);
					this._o10_5__29 = fVar55;
					if (this.__8__3 != null) {
						pSVar10 = Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_2.<Test>g__To_2(this.__8__3,0.5,method_01);
						this.__2__current = pSVar10;
						func_0x026009b8(&this.__2__current,pSVar10);
						iVar8 = 0x24;
						goto code_r0x02945c1c;
					}
				}
			}
			break;
		case 0x24:
			this.__1__state = -1;
			if (this._gun_5__13 != null) {
				bVar4 = Wardraft_Weapons_Gun.get_ActionClosed(this._gun_5__13);
				this._hookRefused_5__20 = bVar4;
				if (this.__8__3 != null) {
					pSVar10 = Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_2.<Test>g__To_2(this.__8__3,0.1,method_02);
					this.__2__current = pSVar10;
					func_0x026009b8(&this.__2__current,pSVar10);
					iVar8 = 0x25;
					goto code_r0x02945c1c;
				}
			}
			break;
		case 0x25:
			this.__1__state = -1;
			if (this._gun_5__13 != null) {
				bVar4 = Wardraft_Weapons_Gun.get_ActionClosed(this._gun_5__13);
				this._oldIndexOk_5__21 = bVar4;
				if (this.__8__3 != null) {
					pSVar10 = Wardraft_Dev_FireSwitchSelfTest_<>c__DisplayClass19_2.<Test>g__To_2(this.__8__3,0.02,method_00);
					this.__2__current = pSVar10;
					func_0x026009b8(&this.__2__current,pSVar10);
					iVar8 = 0x26;
					goto code_r0x02945c1c;
				}
			}
			break;
		case 0x26:
			this.__1__state = -1;
			if (this._gun_5__13 != null) {
				bVar4 = Wardraft_Weapons_Gun.get_ActionClosed(this._gun_5__13);
				this._upSame_5__18 = bVar4;
				if ((this.__8__3 != null) && (pWVar18 = this.__8__3.slide, pWVar18 != null)) {
					Wardraft_Weapons_GunSlide.SetNetworkDrive(pWVar18,false,0.0);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 0x27;
					goto code_r0x02945c1c;
				}
			}
			break;
		case 0x27:
			this.__1__state = -1;
			if ((this._downSame_5__19 == false) || (this._hookRefused_5__20 != false)) {
				bVar5 = 0;
			}
			else {
				bVar5 = this._oldIndexOk_5__21 ^ 1;
			}
			bVar4 = this._upSame_5__18;
			pSVar26 = func_0x02600adc(object___TypeInfo,5);
			fStack_1d4 = this._o10_5__29 * 100.0;
			pIVar14 = func_0x02600b74(float_TypeInfo,&fStack_1d4);
			if (pSVar26 == null) break;
			if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
			if ((int)pSVar26.Length != 0) {
				pSVar26[0] = pIVar14;
				func_0x026009b8(pSVar26.m_Items,pIVar14);
				abStack_1cc[0] = this._downSame_5__19;
				pIVar14 = func_0x02600b74(bool_TypeInfo,abStack_1cc);
				if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
				if (1 < (uint)pSVar26.Length) {
					pSVar26[1] = pIVar14;
					func_0x026009b8(pSVar26.m_Items + 1,pIVar14);
					abStack_1d0[0] = this._hookRefused_5__20 ^ 1;
					pIVar14 = func_0x02600b74(bool_TypeInfo,abStack_1d0);
					if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
					if (2 < (uint)pSVar26.Length) {
						pSVar26[2] = pIVar14;
						func_0x026009b8(pSVar26.m_Items + 2,pIVar14);
						abStack_1d8[0] = this._oldIndexOk_5__21 ^ 1;
						pIVar14 = func_0x02600b74(bool_TypeInfo,abStack_1d8);
						if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
						if (3 < (uint)pSVar26.Length) {
							pSVar26[3] = pIVar14;
							func_0x026009b8(pSVar26.m_Items + 3,pIVar14);
							auStack_1dc[0] = this._upSame_5__18;
							pIVar14 = func_0x02600b74(bool_TypeInfo,auStack_1dc);
							if ((pIVar14 != null) && (lVar27 = func_0x02600b70(pIVar14,(((pSVar26.obj).klass)._1).element_class), lVar27 == 0)) goto code_r0x02945cac;
							if (4 < (uint)pSVar26.Length) {
								pSVar26[4] = pIVar14;
								func_0x026009b8(pSVar26.m_Items + 4,pIVar14);
								pSVar15 = System_String.Format("D. WREN 12 pump: {0:F0} % open (support-hand drift) = closed {1}; 50 % = open {2}; back to 10 % = still open {3}; 2 % = closed {4}",pSVar26);
								if (__this_04 != null) {
									Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,(bVar5 & bVar4) != 0,pSVar15,in_x3);
									pWVar44 = this._hand_5__3;
									auStack_1c8._0_8_ = 0x0;
									auStack_1c8._8_4_ = 0.0;
									auStack_1c8[0xc] = false;
									auStack_1c8[0xd] = false;
									auStack_1c8._14_2_ = 0;
									UStack_1b8.x = 0.0;
									UStack_1b8.y = 0.0;
									WStack_b8.grip._0_1_ = 0;
									WStack_b8.grip._1_1_ = 0;
									WStack_b8.grip._2_2_ = 0;
									WStack_b8.trigger = 0.0;
									WStack_b8.primary = false;
									WStack_b8.secondary = false;
									WStack_b8._10_2_ = 0;
									WStack_b8.stick.x = 0.0;
									WStack_b8.stick.y = 0.0;
									System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_1c8,&WStack_b8,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
									if (pWVar44 != null) {
										(pWVar44._Simulated_k__BackingField).value.stick = UStack_1b8;
										(pWVar44._Simulated_k__BackingField).value.trigger = (float)auStack_1c8._8_4_;
										(pWVar44._Simulated_k__BackingField).value.primary = (bool)auStack_1c8[0xc];
										(pWVar44._Simulated_k__BackingField).value.secondary = (bool)auStack_1c8[0xd];
										*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = auStack_1c8._14_2_;
										(pWVar44._Simulated_k__BackingField).hasValue = (bool)auStack_1c8[0];
										*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = auStack_1c8._1_3_;
										(pWVar44._Simulated_k__BackingField).value.grip = (float)auStack_1c8._4_4_;
										if (this._hand_5__3 != null) {
											Wardraft_Interaction_HandGrabber.DropHeld(this._hand_5__3);
											this.__2__current = 0x0;
											func_0x026009b8(&this.__2__current,0);
											iVar8 = 0x28;
											goto code_r0x02945c1c;
										}
									}
								}
								break;
							}
						}
					}
				}
			}
			goto code_r0x02945c9c;
		case 0x28:
			pUVar47 = this._go_5__12;
			this.__1__state = -1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar47);
			pSVar15 = "";
			if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar39 = Wardraft_Dev_FireSwitchSelfTest.Keys;
			if (pSVar39 == null) break;
			if ((int)pSVar39.Length < 1) {
				bVar4 = true;
			}
			else {
				uVar53 = 0;
				uVar33 = pSVar39.Length & 0xffffffff;
				bVar4 = true;
				do {
					if (uVar33 <= uVar53) goto code_r0x02945c9c;
					pWVar52 = this._lib_5__2;
					if (pWVar52 == null) goto code_r0x02945c98;
					pSVar49 = pSVar39[uVar53];
					iVar8 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar52,pSVar49);
					pUVar13 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar52,iVar8);
					if (((pUVar13 == null) || (pIVar14 = UnityEngine_GameObject.GetComponent<object>(pUVar13, Method_UnityEngine_GameObject_GetComponent<Gun>__), pIVar14 == null)) || (pIVar14[2].klass == null)) goto code_r0x02945c98;
					fVar55 = *(float *)((long)&((pIVar14[2].klass)._1).byval_arg.data + 4);
					if (0.3 < fVar55) {
						auStack_1c8._0_4_ = fVar55;
						pIVar14 = func_0x02600b74(float_TypeInfo,auStack_1c8);
						pSVar49 = System_String.Format(" {0} reset {1:F2};",pSVar49,pIVar14);
						pSVar15 = System_String.Concat(pSVar15,pSVar49);
						bVar4 = false;
					}
					uVar31 = (uint)pSVar39.Length;
					uVar33 = (ulong)uVar31;
					uVar53 = uVar53 + 1;
				} while ((long)uVar53 < (long)(int)uVar31);
			}
			if (bVar4) {
				fVar55 = UnityEngine_Mathf.Epsilon * 8.0;
				if (fVar55 <= 3e-07) {
					fVar55 = 3e-07;
				}
				bVar4 = 0.0 < fVar55;
			}
			else {
				bVar4 = false;
			}
			auStack_1c8._0_4_ = 0x3e99999a;
			pIVar14 = func_0x02600b74(float_TypeInfo,auStack_1c8);
			pMVar30 = 0x0;
			pSVar15 = System_String.Format("D. after a freeze the trigger re-arms below {0:F2} = every gun's reset level and the UI laser's release{1}",pIVar14,pSVar15);
			if (__this_04 == null) break;
			Wardraft_Dev_FireSwitchSelfTest.Check(__this_04,bVar4,pSVar15,pMVar30);
			this.__8__3 = 0x0;
			func_0x026009b8(&this.__8__3,0);
			this._go_5__12 = 0x0;
			func_0x026009b8(&this._go_5__12,0);
			this._gun_5__13 = 0x0;
			func_0x026009b8(&this._gun_5__13,0);
		code_r0x02944564:
			pWVar44 = this._hand_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pWVar44,null);
			if (bVar4) {
				pWVar44 = this._hand_5__3;
				auStack_1c8._0_8_ = 0x0;
				auStack_1c8._8_4_ = 0.0;
				auStack_1c8[0xc] = false;
				auStack_1c8[0xd] = false;
				auStack_1c8._14_2_ = 0;
				UStack_1b8.x = 0.0;
				UStack_1b8.y = 0.0;
				if (pWVar44 == null) break;
				(pWVar44._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar44._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar44._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar44._Simulated_k__BackingField).value.primary = false;
				(pWVar44._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar44._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar44._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar44._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar44._Simulated_k__BackingField).value.grip = 0.0;
				if ((this._hand_5__3 == null) || (pUVar22 = UnityEngine_Component.get_transform(this._hand_5__3), pUVar22 == null)) break;
				UnityEngine_Transform.SetPositionAndRotation(pUVar22,this._handPos0_5__6,this._handRot0_5__7);
			}
			if (this._saved_5__5 != null) {
				System_Collections_Generic_Dictionary<object,_int>.GetEnumerator(auStack_1c8, this._saved_5__5,  Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__);
				SStack_180._current.value = CONCAT44(fStack_1ac,fStack_1b0);
				SStack_180._36_4_ = iStack_1a4;
				SStack_180._getEnumeratorRetType = (int)fStack_1a8;
				SStack_180._version = auStack_1c8._8_4_;
				SStack_180._index = auStack_1c8._12_4_;
				SStack_180._dictionary = auStack_1c8._0_8_;
				SStack_180._current.key = UStack_1b8;
				while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_int>.MoveNext(&SStack_180,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__), pIVar14 = SStack_180._current.key, bVar4) {
					iVar8 = (int)SStack_180._current.value;
					if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw(pIVar14,iVar8);
				}
				System_Collections_Generic_Dictionary_Enumerator<object,_int>.Dispose(&SStack_180,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
				pWVar45 = this._driver_5__4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pWVar45,null);
				if (bVar4) {
					if (this._driver_5__4 == null) break;
					UnityEngine_Behaviour.set_enabled(this._driver_5__4,true);
				}
				if (__this_04 != null) {
					iVar8 = __this_04.fails;
					if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_FireSwitchSelfTest._Failures_k__BackingField = iVar8;
					pSVar46 = __this_04.r;
					pSVar15 = "ALL PASSED";
					if (__this_04.fails != 0) {
						pSVar15 = System_Int32.ToString((int)&__this_04.fails);
						pSVar15 = System_String.Concat(pSVar15," FAILED");
					}
					if (pSVar46 != null) {
						System_Text_StringBuilder.AppendLine(pSVar46,pSVar15);
						pSVar46 = __this_04.r;
						if (pSVar46 != null) {
							pSVar15 =  (*(pSVar46.klass.vtable)._3_ToString.methodPtr) (pSVar46,(pSVar46.klass.vtable)._3_ToString.method);
							if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_FireSwitchSelfTest_TypeInfo);
							}
							if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_FireSwitchSelfTest._LastReport_k__BackingField = pSVar15;
							func_0x026009b8(Wardraft_Dev_FireSwitchSelfTest_TypeInfo.static_fields,pSVar15);
							System_IO_Directory.CreateDirectory("Logs");
							if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_IO_File.WriteAllText("Logs/fire_switch.txt", Wardraft_Dev_FireSwitchSelfTest. _LastReport_k__BackingField);
							if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar15 = Wardraft_Dev_FireSwitchSelfTest. _LastReport_k__BackingField;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar15);
							if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Dev_FireSwitchSelfTest._Running_k__BackingField = false;
							return false;
						}
					}
				}
			}
		}
		code_r0x02945c98:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FireSwitchSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class FireSwitchSelfTest : MonoBehaviour // TypeDefIndex: 952
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28
	private static readonly string[] Keys; // 0x10
	private static readonly string[] SwitchGuns; // 0x18

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FireSwitchSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_FireSwitchSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FireSwitchSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FireSwitchSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_FireSwitchSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FireSwitchSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FireSwitchSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FireSwitchSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FireSwitchSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FireSwitchSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FireSwitchSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_FireSwitchSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_FireSwitchSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_FireSwitchSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_FireSwitchSelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_FireSwitchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_FireSwitchSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_FireSwitchSelfTest.Test(this,method);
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

	private static GameObject Spawn(GameObject prefab, Vector3 at, Quaternion rot)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *this;
		System_Object_array *pSVar3;
		System_Type_o *pSVar4;
		long lVar5;
		System_String_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *obj;
		UnityEngine_Rigidbody_o *__this_01;
		uint uVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		this =  UnityEngine_Object.Instantiate<object>(prefab,at,rot, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if ((this != null) && (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar6 = 0;
				do {
					if (uVar1 <= uVar6) goto LAB_02940414;
					obj = pSVar3[(int)uVar6];
					if ((obj == null) || (pSVar4 = System_Object.GetType(obj), pSVar4 == null)) goto LAB_02940410;
					lVar5 = (*(pSVar4.klass.vtable)._24_unknown.methodPtr) (pSVar4,(pSVar4.klass.vtable)._24_unknown.method);
					if (lVar5 != 0) {
						pSVar4 = System_Object.GetType(obj);
						if (pSVar4 == null) goto LAB_02940410;
						__this_00 =  (*(pSVar4.klass.vtable)._24_unknown.methodPtr) (pSVar4,(pSVar4.klass.vtable)._24_unknown.method);
						if (__this_00 == null) goto LAB_02940410;
						bVar2 = System_String.StartsWith(__this_00,"Wardraft.Network");
						if (bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(obj);
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar6 = uVar6 + 1;
				} while ((int)uVar6 < (int)uVar1);
			}
			pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
			if (pSVar3 != null) {
				uVar1 = (uint)pSVar3.Length;
				if (0 < (int)uVar1) {
					uVar6 = 0;
					do {
						if (uVar1 <= uVar6) {
		LAB_02940414:
							ThrowIndexOutOfRangeException();
						}
						__this_01 = pSVar3[(int)uVar6];
						if (__this_01 == null) goto LAB_02940410;
						UnityEngine_Rigidbody.set_isKinematic(__this_01,true);
						UnityEngine_Rigidbody.set_useGravity(__this_01,false);
						uVar1 = (uint)pSVar3.Length;
						uVar6 = uVar6 + 1;
					} while ((int)uVar6 < (int)uVar1);
				}
				return this;
			}
		}
		LAB_02940410:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(FireSwitchSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(FireSwitchSelfTest.<Flick>d__20))]
	private static IEnumerator Flick(HandGrabber h, int dir, float trigger = 0)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<Flick>d__20_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		*(int *)&this[1].field_0x14 = dir;
		*(float *)&this[1].field_0x10 = trigger;
		return this;
	}

	[IteratorStateMachine(typeof(FireSwitchSelfTest.<Pull>d__21))]
	private static IEnumerator Pull(HandGrabber h, int frames)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<Pull>d__21_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		*(int *)&this[1].field_0x10 = frames;
		return this;
	}

	[IteratorStateMachine(typeof(FireSwitchSelfTest.<PullFed>d__22))]
	private static IEnumerator PullFed(Gun gun, HandGrabber h, float seconds)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_FireSwitchSelfTest_<PullFed>d__22_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(Wardraft_Weapons_Gun_o **)&this[1].field_0x10 = gun;
		func_0x026009b8(&this[1].field_0x10,gun);
		this[1].monitor = h;
		func_0x026009b8(&this[1].monitor,h);
		*(float *)&this[2].klass = seconds;
		return this;
	}

	private static int SafeIndexOf(FireSelector sel)
	{
		uint uVar1;
		Il2CppType *handle;
		bool bVar2;
		uint uVar3;
		System_Type_o *pSVar4;
		System_Reflection_FieldInfo_o *left;
		undefined8 uVar5;
		long lVar6;
		MethodInfo *extraout_x1;
		char *pcVar7;

		handle = Wardraft_Weapons_FireSelector_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar4 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar4 == null) {
		LAB_02940794:
			ThrowNullReferenceException();
		}
		left =  (*(pSVar4.klass.vtable)._87_unknown.methodPtr) (pSVar4,"positions",0x24,(pSVar4.klass.vtable)._87_unknown.method);
		bVar2 = System_Reflection_FieldInfo.op_Inequality(left,null);
		if (bVar2) {
			if (left == null) goto LAB_02940794;
			uVar5 = (*(left.klass.vtable)._25_unknown.methodPtr) (left,sel,(left.klass.vtable)._25_unknown.method);
			lVar6 = func_0x02600b70(uVar5,Wardraft_Weapons_FireSelector_Position___TypeInfo);
			if ((lVar6 != 0) && (uVar1 = *(uint *)(lVar6 + 0x18), 0 < (int)uVar1)) {
				uVar3 = 0;
				pcVar7 = (char *)(lVar6 + 0x20);
				do {
					if (*pcVar7 == '\0') {
						return uVar3;
					}
					uVar3 = uVar3 + 1;
					pcVar7 = pcVar7 + 0x1c;
				} while ((int)uVar3 < (int)uVar1);
			}
		}
		return -1;
	}

	private static int FiringOf(FireSelector sel)
	{
		Il2CppType *handle;
		bool bVar1;
		int iVar2;
		System_Type_o *pSVar3;
		System_Reflection_FieldInfo_o *left;
		undefined8 uVar4;
		long lVar5;
		MethodInfo *extraout_x1;
		char *pcVar6;
		ulong uVar7;
		int iVar8;

		handle = Wardraft_Weapons_FireSelector_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Type_TypeInfo,method);
		}
		pSVar3 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		if (pSVar3 != null) {
			left =  (*(pSVar3.klass.vtable)._87_unknown.methodPtr) (pSVar3,"positions",0x24,(pSVar3.klass.vtable)._87_unknown.method);
			bVar1 = System_Reflection_FieldInfo.op_Inequality(left,null);
			if (bVar1) {
				if (left == null) goto LAB_029408e4;
				uVar4 = (*(left.klass.vtable)._25_unknown.methodPtr) (left,sel,(left.klass.vtable)._25_unknown.method);
				lVar5 = func_0x02600b70(uVar4,Wardraft_Weapons_FireSelector_Position___TypeInfo);
				if (lVar5 == 0) {
					return 0;
				}
				iVar8 = (int)*(ulong *)(lVar5 + 0x18);
				if (0 < iVar8) {
					uVar7 = 0;
					iVar2 = 0;
					pcVar6 = (char *)(lVar5 + 0x20);
					do {
						uVar7 = uVar7 + 1;
						if (*pcVar6 != '\0') {
							iVar2 = iVar2 + 1;
						}
						pcVar6 = pcVar6 + 0x1c;
					} while ((long)uVar7 < (long)iVar8);
					return iVar2;
				}
			}
			return 0;
		}
		LAB_029408e4:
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
		Wardraft_Dev_FireSwitchSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_FireSwitchSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_FireSwitchSelfTest_TypeInfo.static_fields;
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

