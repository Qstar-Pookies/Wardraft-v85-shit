// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class PumpNetSelfTest.World // TypeDefIndex: 1377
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

	// Methods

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
private enum PumpNetSelfTest.Support // TypeDefIndex: 1378
{
	// Fields
	public int value__; // 0x0
	public const PumpNetSelfTest.Support Foregrip = 0;
	public const PumpNetSelfTest.Support SlidePartWay = 1;
	public const PumpNetSelfTest.Support PumpFront = 2;
	public const PumpNetSelfTest.Support PumpPartWay = 3;
}

// Namespace: 
private struct PumpNetSelfTest.StrokeStats // TypeDefIndex: 1379
{
	// Fields
	public int moveFrames; // 0x0
	public int stallFrames; // 0x4
	public float statesPerSec; // 0x8
	public float maxStep; // 0xC
	public float aimErrMean; // 0x10
	public float aimErrMax; // 0x14
	public float aimJerkRms; // 0x18
	public float pulledDelay; // 0x1C
	public float forwardDelay; // 0x20
	public bool twoHanded; // 0x24
}

// Namespace: 
[CompilerGenerated]
private sealed class PumpNetSelfTest.<>c__DisplayClass24_0 // TypeDefIndex: 1380
{
	// Fields
	public PumpNetSelfTest <>4__this; // 0x10
	public PumpNetSelfTest.World w; // 0x18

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
		Wardraft_Dev_PumpNetSelfTest_o *pWVar5;
		Wardraft_Dev_PumpNetSelfTest_World_o *item1;
		System_Collections_Generic_List_PumpNetSelfTest_World__o *__this_02;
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
		pIVar3 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass26_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_02ad47a8;
		*(int *)&pIVar3[1].klass = a;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,item1,a,left,  Method_System_ValueTuple<PumpNetSelfTest_World,_int,_bool>__ctor__);
		if (pWVar5.proxies == null) goto LAB_02ad47a8;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(pWVar5.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02ad465c;
		}
		else {
		LAB_02ad465c:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), item1 == null)) || (pUStack_48 == null)) goto LAB_02ad47a8;
			UnityEngine_Transform.SetParent(pUStack_48,item1.root,true);
			if (pWVar5.proxies == null) goto LAB_02ad47a8;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(pWVar5.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = pWVar5.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<PumpNetSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass26_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_02ad47a8:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<PumpNetSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_02ad47a8;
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
private sealed class PumpNetSelfTest.<>c__DisplayClass26_0 // TypeDefIndex: 1381
{
	// Fields
	public int actor; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Proxy>b__0(PumpNetSelfTest.World x)
	{
		if ((x != null) && (x.client != null)) {
			return x.client.Actor == this.actor;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PumpNetSelfTest.<>c__DisplayClass43_0 // TypeDefIndex: 1382
{
	// Fields
	public float tPullA; // 0x10
	public float tPullB; // 0x14
	public float tFwdA; // 0x18
	public float tFwdB; // 0x1C

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Stroke>b__0()
	{
		float fVar1;

		if (this.tPullA < 0.0) {
			fVar1 = UnityEngine_Time.get_time();
			this.tPullA = fVar1;
		}
		return;
	}

	internal void <Stroke>b__1()
	{
		float fVar1;

		if (this.tPullB < 0.0) {
			fVar1 = UnityEngine_Time.get_time();
			this.tPullB = fVar1;
		}
		return;
	}

	internal void <Stroke>b__2()
	{
		float fVar1;

		if ((0.0 <= this.tPullA) && (this.tFwdA < 0.0)) {
			fVar1 = UnityEngine_Time.get_time();
			this.tFwdA = fVar1;
		}
		return;
	}

	internal void <Stroke>b__3()
	{
		float fVar1;

		if ((0.0 <= this.tPullB) && (this.tFwdB < 0.0)) {
			fVar1 = UnityEngine_Time.get_time();
			this.tFwdB = fVar1;
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PumpNetSelfTest.<>c__DisplayClass43_1 // TypeDefIndex: 1383
{
	// Fields
	public float tb; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Stroke>b__4(ValueTuple<float, Vector3> x)
	{
		return x.Item1 <= this.tb;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PumpNetSelfTest.<>c__DisplayClass44_0 // TypeDefIndex: 1384
{
	// Fields
	public PumpNetSelfTest.World A; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__0(ValueTuple<int, string, string> x)
	{
		bool bVar1;
		Wardraft_Weapons_Gun_o *pWVar2;
		MethodInfo *method_00;
		Wardraft_Weapons_GunSlide_o *x_00;

		if ((this.A != null) && (pWVar2 = Wardraft_Dev_PumpNetSelfTest_World.Gun(this.A,x.Item1,method), pWVar2 != null)) {
			x_00 = pWVar2.slide;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (((this.A == null) || (pWVar2 = Wardraft_Dev_PumpNetSelfTest_World.Gun(this.A,x.Item1,method_00), pWVar2 == null)) || (pWVar2.slide == null)) goto LAB_02ad5aec;
				bVar1 = pWVar2.slide.actsAsForegrip != false;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02ad5aec:
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PumpNetSelfTest.<>c__DisplayClass44_1 // TypeDefIndex: 1385
{
	// Fields
	public float before; // 0x10
	public float beforeB; // 0x14
	public string how; // 0x18
	public float after; // 0x20
	public float afterB; // 0x24

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__1(float m, float b, string h)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this.how;
		*ppSVar4 = h;
		this.before = m;
		this.beforeB = b;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	internal void <Test>b__2(float m, float b, string h)
	{
		this.after = m;
		this.afterB = b;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PumpNetSelfTest.<>c__DisplayClass44_2 // TypeDefIndex: 1386
{
	// Fields
	public PumpNetSelfTest.StrokeStats sb; // 0x10
	public PumpNetSelfTest.StrokeStats sa; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__3(PumpNetSelfTest.StrokeStats s)
	{
		bool bVar1;
		undefined3 uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		int iVar9;
		int iVar10;

		bVar1 = s.twoHanded;
		uVar2 = *(undefined3 *)&s.field_0x25;
		fVar7 = s.statesPerSec;
		fVar8 = s.maxStep;
		iVar9 = s.moveFrames;
		iVar10 = s.stallFrames;
		fVar3 = s.aimJerkRms;
		fVar4 = s.pulledDelay;
		fVar5 = s.aimErrMean;
		fVar6 = s.aimErrMax;
		(this.sb).forwardDelay = s.forwardDelay;
		(this.sb).twoHanded = bVar1;
		*(undefined3 *)&(this.sb).field_0x25 = uVar2;
		(this.sb).statesPerSec = fVar7;
		(this.sb).maxStep = fVar8;
		(this.sb).moveFrames = iVar9;
		(this.sb).stallFrames = iVar10;
		(this.sb).aimJerkRms = fVar3;
		(this.sb).pulledDelay = fVar4;
		(this.sb).aimErrMean = fVar5;
		(this.sb).aimErrMax = fVar6;
		return;
	}

	internal void <Test>b__4(PumpNetSelfTest.StrokeStats s)
	{
		bool bVar1;
		undefined3 uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		int iVar9;
		int iVar10;

		bVar1 = s.twoHanded;
		uVar2 = *(undefined3 *)&s.field_0x25;
		fVar7 = s.statesPerSec;
		fVar8 = s.maxStep;
		iVar9 = s.moveFrames;
		iVar10 = s.stallFrames;
		fVar3 = s.aimJerkRms;
		fVar4 = s.pulledDelay;
		fVar5 = s.aimErrMean;
		fVar6 = s.aimErrMax;
		(this.sa).forwardDelay = s.forwardDelay;
		(this.sa).twoHanded = bVar1;
		*(undefined3 *)&(this.sa).field_0x25 = uVar2;
		(this.sa).aimJerkRms = fVar3;
		(this.sa).pulledDelay = fVar4;
		(this.sa).aimErrMean = fVar5;
		(this.sa).aimErrMax = fVar6;
		(this.sa).statesPerSec = fVar7;
		(this.sa).maxStep = fVar8;
		(this.sa).moveFrames = iVar9;
		(this.sa).stallFrames = iVar10;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PumpNetSelfTest.<Grab>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1387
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
				if (this.g == null) goto LAB_02ad5c70;
				Wardraft_Interaction_Grabbable.BeginInteract(this.g,this.hand);
				iVar2 = 2;
			}
			else {
				if (iVar2 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (this.hand == null) {
		LAB_02ad5c70:
					ThrowNullReferenceException();
				}
				__this_00 = UnityEngine_Component.get_transform(this.hand);
				if (this.g == null) goto LAB_02ad5c70;
				pUVar3 = this.g.snapPoint;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
				__this_01 = this.g;
				if (__this_01 == null) goto LAB_02ad5c70;
				if (bVar1) {
					pUVar3 = __this_01.snapPoint;
				}
				else {
					pUVar3 = UnityEngine_Component.get_transform(__this_01);
				}
				if ((pUVar3 == null) || (value = UnityEngine_Transform.get_position(pUVar3), __this_00 == null)) goto LAB_02ad5c70;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PumpNetSelfTest_<Grab>d__30_System_Collections_IEnumerator_Reset__);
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
private sealed class PumpNetSelfTest.<GrabGun>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1388
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PumpNetSelfTest.World w; // 0x20
	public int id; // 0x28
	public PumpNetSelfTest <>4__this; // 0x30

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
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *__this_00;
		Il2CppObject *pIVar2;
		System_Collections_IEnumerator_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *method_00;
		Wardraft_Dev_PumpNetSelfTest_World_o *pWVar4;
		Wardraft_Interaction_Grabbable_o *g;
		UnityEngine_Transform_o *__this_02;
		int iVar5;
		Wardraft_Interaction_HandGrabber_o *pWVar6;
		Wardraft_Dev_PumpNetSelfTest_o *pWVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;

		iVar5 = this.__1__state;
		bVar1 = false;
		if (iVar5 == 2) {
			iVar5 = -1;
		}
		else {
			if (iVar5 == 1) {
				pWVar7 = this.__4__this;
				this.__1__state = -1;
				if ((this.w == null) || (pWVar6 = this.w.right, pWVar6 == null)) {
		LAB_02ad5f10:
					ThrowNullReferenceException();
				}
				pUVar3 = UnityEngine_Component.get_transform(pWVar6);
				pWVar4 = this.w;
				if ((pWVar4 == null) || (pUVar3 == null)) goto LAB_02ad5f10;
				value.z = (pWVar4.origin).z + 0.0;
				value.y = (pWVar4.origin).y + 1.4;
				value.x = (pWVar4.origin).x + 0.0;
				UnityEngine_Transform.set_position(pUVar3,value);
				if ((this.w == null) || (pWVar6 = this.w.right, pWVar6 == null)) goto LAB_02ad5f10;
				pUVar3 = UnityEngine_Component.get_transform(pWVar6);
				if ((((pUVar3 == null) || (UnityEngine_Transform.set_rotation(pUVar3,UnityEngine_Quaternion.identityQuaternion), pWVar7 == null)) || (this.w == null)) || (pWVar6 = this.w.right, pWVar6 == null)) goto LAB_02ad5f10;
				__this_02 = pWVar7.head;
				pUVar3 = UnityEngine_Component.get_transform(pWVar6);
				if (__this_02 == null) goto LAB_02ad5f10;
				UnityEngine_Transform.SetParent(__this_02,pUVar3,false);
				if (pWVar7.head == null) goto LAB_02ad5f10;
				value_00.z = -0.35;
				value_00.x = -0.15;
				value_00.y = 0.28;
				UnityEngine_Transform.set_localPosition(pWVar7.head,value_00);
				__this_01 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(__this_01,0.25);
				this.__2__current = __this_01;
				iVar5 = 2;
			}
			else {
				if (iVar5 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (((this.w == null) || (__this_00 = this.w.items, __this_00 == null)) || ((method_00 = Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__, pIVar2 = System_Collections_Generic_Dictionary<int,_object>.get_Item(__this_00, this.id,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pIVar2 == 0x0 || (this.w == null)))) goto LAB_02ad5f10;
				g = pIVar2[2].monitor;
				pWVar6 = this.w.right;
				if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_PumpNetSelfTest.Grab(pWVar6,g,method_00);
				this.__2__current = __this_01;
				iVar5 = 1;
			}
			func_0x026009b8(&this.__2__current,__this_01);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PumpNetSelfTest_<GrabGun>d__31_System_Collections_IEnumerator_Reset__);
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
private sealed class PumpNetSelfTest.<SendRate>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1389
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool legacy; // 0x20
	public PumpNetSelfTest.World A; // 0x28
	[TupleElementNames(new[] { "id", "key", "display" })]
	public ValueTuple<int, string, string> g; // 0x30
	public PumpNetSelfTest <>4__this; // 0x48
	public PumpNetSelfTest.Support kind; // 0x50
	public Action<float, float, string> result; // 0x58
	private Gun <gun>5__2; // 0x60
	private IHandInteractable <part>5__3; // 0x68
	private Vector3 <rBase>5__4; // 0x70
	private Vector3 <lBase>5__5; // 0x7C
	private int <r0>5__6; // 0x88
	private long <b0>5__7; // 0x90
	private int <s0>5__8; // 0x98
	private Random <rng>5__9; // 0xA0
	private float <t0>5__10; // 0xA8
	private float <dur>5__11; // 0xAC
	private float <secs>5__12; // 0xB0
	private float <perSec>5__13; // 0xB4
	private float <bytesPerSec>5__14; // 0xB8
	private int <streams>5__15; // 0xBC
	private float <back>5__16; // 0xC0
	private int <i>5__17; // 0xC4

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
		undefined1 uVar2;
		ushort uVar3;
		ushort uVar4;
		Il2CppType *handle;
		UnityEngine_Vector3_c *pUVar5;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		bool bVar10;
		int iVar11;
		System_Collections_IEnumerator_o *pSVar12;
		Wardraft_Network_Items_NetWriter_o *pWVar13;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *pSVar14;
		System_Byte_array *pSVar15;
		Wardraft_Interaction_HandGrabber_o *pWVar16;
		UnityEngine_Transform_o *pUVar17;
		UnityEngine_Transform_o *__this_00;
		Il2CppObject *pIVar18;
		System_String_o *pSVar19;
		Il2CppObject *pIVar20;
		Il2CppObject *arg2;
		System_Type_o *pSVar21;
		long *plVar22;
		undefined1 *puVar23;
		Wardraft_Weapons_GunForegrip_o *__this_01;
		System_Text_StringBuilder_o *__this_02;
		System_Collections_Generic_Dictionary_ItemMessage__int__o *pSVar24;
		ulong uVar25;
		System_String_o *value;
		System_Object_array *args;
		long lVar26;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		VirtualInvokeData *pVVar27;
		undefined8 uVar28;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		undefined4 uVar29;
		Wardraft_Weapons_Gun_o *pWVar30;
		UnityEngine_Vector3_StaticFields *pUVar31;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar32;
		Wardraft_Dev_PumpNetSelfTest_World_o *pWVar33;
		Wardraft_Interaction_IHandInteractable_c *pWVar34;
		int *piVar35;
		Wardraft_Dev_PumpNetSelfTest_o *__this_03;
		System_Action_float__float__string__o *pSVar36;
		Wardraft_Interaction_IHandInteractable_o *pWVar37;
		Wardraft_Interaction_Grabbable_o *__this_04;
		Wardraft_Weapons_GunSlide_o *pWVar38;
		System_Random_o *pSVar39;
		Wardraft_Network_Items_ItemNetwork_o *pWVar40;
		Il2CppClass *__this_05;
		UnityEngine_Object_o *x;
		Wardraft_Interaction_HandGrabber_o *y;
		float fVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		undefined4 uVar46;
		undefined4 uVar47;
		float fVar48;
		undefined4 uVar49;
		undefined4 uVar50;
		float fVar51;
		float fVar52;
		undefined4 uVar53;
		float fVar54;
		undefined4 uVar55;
		float fVar56;
		UnityEngine_Vector3_o UVar57;
		UnityEngine_Vector3_o UVar58;
		UnityEngine_Vector3_o value_00;
		undefined1 auStack_128 [4];
		byte abStack_124 [4];
		byte abStack_120 [4];
		undefined1 auStack_11c [4];
		Wardraft_Network_Items_GunNetState_o WStack_118;
		ulong uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		Wardraft_Network_Items_NetReader_o WStack_c0;
		Wardraft_Network_Items_NetReader_o WStack_b0;
		float fStack_98;
		float fStack_94;

		WStack_b0.data = 0x0;
		WStack_b0.position = 0;
		WStack_b0.failed = false;
		WStack_b0._13_3_ = 0;
		WStack_c0.data = 0x0;
		WStack_c0.position = 0;
		WStack_c0.failed = false;
		WStack_c0._13_3_ = 0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		uStack_c8 = 0;
		uStack_d0 = 0;
		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			bVar8 = this.legacy;
			Wardraft_Network_Items_NetworkedGun.LegacyPumpPoint = bVar8;
			Wardraft_Weapons_GunSlide.LegacyNetworkDrive = bVar8;
			if (this.A != null) {
				pWVar30 = Wardraft_Dev_PumpNetSelfTest_World.Gun(this.A,(this.g).Item1,in_x2);
				this._gun_5__2 = pWVar30;
				func_0x026009b8();
				if (__this_03 != null) {
					pSVar12 = Wardraft_Dev_PumpNetSelfTest.GrabGun(__this_03,this.A,(this.g).Item1,in_x3);
					this.__2__current = pSVar12;
					func_0x026009b8(&this.__2__current,pSVar12);
					this.__1__state = 1;
					return true;
				}
			}
			goto code_r0x02ad7290;
		case 1:
			pWVar30 = this._gun_5__2;
			this.__1__state = -1;
			if (pWVar30 == null) goto code_r0x02ad7290;
			if (this.kind == 0) {
				pWVar38 = pWVar30.foregrip;
			}
			else {
				pWVar38 = pWVar30.slide;
			}
			this._part_5__3 = pWVar38;
			func_0x026009b8(&this._part_5__3);
			pWVar30 = this._gun_5__2;
			if (pWVar30 == null) goto code_r0x02ad7290;
			if (this.kind == 0) {
				if ((pWVar30.foregrip == null) || (pUVar17 = UnityEngine_Component.get_transform(pWVar30.foregrip), pUVar17 == null)) goto code_r0x02ad7290;
				UVar57 = UnityEngine_Transform.get_position(pUVar17);
				if ((this._gun_5__2 == null) || ((__this_01 = this._gun_5__2.foregrip, __this_01 == 0x0 || (pUVar17 = UnityEngine_Component.get_transform(__this_01), pUVar17 == null)))) goto code_r0x02ad7290;
				UVar58 = UnityEngine_Transform.get_forward(pUVar17);
				fVar54 = UVar57.x + UVar58.x * 0.03;
				fVar56 = UVar57.y + UVar58.y * 0.03;
				fVar51 = UVar57.z + UVar58.z * 0.03;
			}
			else {
				if ((pWVar30.slide == null) || (pUVar17 = UnityEngine_Component.get_transform(pWVar30.slide), pUVar17 == null)) goto code_r0x02ad7290;
				UVar57 = UnityEngine_Transform.get_position(pUVar17);
				fVar51 = UVar57.z;
				fVar56 = UVar57.y;
				fVar54 = UVar57.x;
			}
			if (((this.A == null) || (pWVar16 = this.A.left, pWVar16 == null)) || (pUVar17 = UnityEngine_Component.get_transform(pWVar16), pUVar17 == null)) goto code_r0x02ad7290;
			UVar57.y = fVar56;
			UVar57.x = fVar54;
			UVar57.z = fVar51;
			UnityEngine_Transform.set_position(pUVar17,UVar57);
			if ((this.A == null) || (pWVar37 = this._part_5__3, pWVar37 == null)) goto code_r0x02ad7290;
			pWVar34 = pWVar37.klass;
			pWVar16 = this.A.left;
			uVar3._0_1_ = (pWVar34._2).rank;
			uVar3._1_1_ = (pWVar34._2).minimumAlignment;
			uVar25 = (ulong)uVar3;
			if (uVar25 != 0) {
				piVar35 = &((pWVar34._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar35 + -2)).interfaceType == Wardraft_Interaction_IHandInteractable_TypeInfo) {
						pVVar27 = pWVar34.vtable + (*piVar35 + 2);
						goto code_r0x02ad7144;
					}
					uVar25 = uVar25 - 1;
					piVar35 = piVar35 + 4;
				} while (uVar25 != 0);
			}
			pVVar27 = (VirtualInvokeData *) func_0x025e35b8(pWVar37,Wardraft_Interaction_IHandInteractable_TypeInfo,2);
		code_r0x02ad7144:
			(*pVVar27.methodPtr)(pWVar37,pWVar16,pVVar27.method);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar11 = 2;
			goto code_r0x02ad7258;
		case 2:
			this.__1__state = -1;
			if (((this.A == null) || (pWVar16 = this.A.right, pWVar16 == null)) || (pUVar17 = UnityEngine_Component.get_transform(pWVar16), pUVar17 == null)) goto code_r0x02ad7290;
			UVar57 = UnityEngine_Transform.get_position(pUVar17);
			pWVar33 = this.A;
			(this._rBase_5__4).x = UVar57.x;
			(this._rBase_5__4).y = UVar57.y;
			(this._rBase_5__4).z = UVar57.z;
			if (((pWVar33 == null) || (pWVar16 = pWVar33.left, pWVar16 == null)) || (pUVar17 = UnityEngine_Component.get_transform(pWVar16), pUVar17 == null)) goto code_r0x02ad7290;
			UVar57 = UnityEngine_Transform.get_position(pUVar17);
			uVar1 = this.kind;
			(this._lBase_5__5).x = UVar57.x;
			(this._lBase_5__5).y = UVar57.y;
			(this._lBase_5__5).z = UVar57.z;
			if ((uVar1 | 2) != 3) goto code_r0x02ad69c0;
			if ((this._gun_5__2 == null) || (pWVar38 = this._gun_5__2.slide, pWVar38 == null)) goto code_r0x02ad7290;
			fVar54 = pWVar38.travel;
			this._i_5__17 = 0;
			this._back_5__16 = fVar54 * 0.35;
			break;
		case 3:
			this.__1__state = -1;
			iVar11 = this._i_5__17 + 1;
			this._i_5__17 = iVar11;
			if (5 < iVar11) {
		code_r0x02ad69c0:
				pIVar18 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar18,0.3);
				this.__2__current = pIVar18;
				func_0x026009b8(&this.__2__current,pIVar18);
				iVar11 = 4;
				goto code_r0x02ad7258;
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this.A == null) || (pWVar32 = this.A.client, pWVar32 == null)) goto code_r0x02ad7290;
			iVar11 = Wardraft_Dev_FakeItemServer_Client.Sent(pWVar32,0x9a,true);
			this._r0_5__6 = iVar11;
			if ((this.A == null) || (pWVar32 = this.A.client, pWVar32 == null)) goto code_r0x02ad7290;
			this._b0_5__7 = pWVar32.SentBytes;
			iVar11 = Wardraft_Dev_FakeItemServer_Client.Sent(pWVar32,0x97,false);
			this._s0_5__8 = iVar11;
			pSVar39 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(pSVar39,0x41);
			this._rng_5__9 = pSVar39;
			func_0x026009b8(&this._rng_5__9,pSVar39);
			fVar54 = UnityEngine_Time.get_time();
			this._t0_5__10 = fVar54;
			this._dur_5__11 = 2.5;
			goto code_r0x02ad6540;
		case 5:
			this.__1__state = -1;
			pWVar13 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo,method);
			Wardraft_Network_Items_NetWriter.ctor(pWVar13);
			if ((((this.A == null) || (pSVar14 = this.A.items, pSVar14 == null)) || (pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar14, (this.g).Item1,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pIVar18 == null)) || ((pIVar18[3].klass == 0x0 || (Wardraft_Network_Items_NetworkedGun.WriteState(pIVar18[3].klass,pWVar13), pWVar13 == null)))) goto code_r0x02ad7290;
			pSVar15 = Wardraft_Network_Items_NetWriter.ToArray(pWVar13);
			Wardraft_Network_Items_NetReader.ctor(&WStack_c0,pSVar15);
			Wardraft_Network_Items_GunNetState.Read(&WStack_118,&WStack_c0);
			if ((WStack_118._0_8_ & 0x1000000) != 0) {
				if (__this_03 == null) goto code_r0x02ad7290;
				fVar54 = (__this_03.pMin).x;
				fVar56 = (__this_03.pMin).y;
				fVar51 = (__this_03.pMin).z;
				fVar52 = (__this_03.pMax).x;
				if (WStack_118.foregripPoint.x <= fVar54) {
					fVar54 = WStack_118.foregripPoint.x;
				}
				if (WStack_118.foregripPoint.y <= fVar56) {
					fVar56 = WStack_118.foregripPoint.y;
				}
				(__this_03.pMin).x = fVar54;
				(__this_03.pMin).y = fVar56;
				fVar54 = (__this_03.pMax).y;
				fVar56 = (__this_03.pMax).z;
				if (WStack_118.foregripPoint.z <= fVar51) {
					fVar51 = WStack_118.foregripPoint.z;
				}
				if (fVar52 <= WStack_118.foregripPoint.x) {
					fVar52 = WStack_118.foregripPoint.x;
				}
				if (fVar54 <= WStack_118.foregripPoint.y) {
					fVar54 = WStack_118.foregripPoint.y;
				}
				(__this_03.pMin).z = fVar51;
				(__this_03.pMax).x = fVar52;
				if (fVar56 <= WStack_118.foregripPoint.z) {
					fVar56 = WStack_118.foregripPoint.z;
				}
				(__this_03.pMax).y = fVar54;
				(__this_03.pMax).z = fVar56;
			}
			if (this._gun_5__2 == null) goto code_r0x02ad7290;
			pWVar38 = this._gun_5__2.slide;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar38,null);
			if (bVar8) {
				if (((__this_03 == null) || (this._gun_5__2 == null)) || (pWVar38 = this._gun_5__2.slide, pWVar38 == null)) goto code_r0x02ad7290;
				fVar54 = __this_03.oMin;
				fVar56 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar38);
				if (fVar56 <= fVar54) {
					fVar54 = fVar56;
				}
				__this_03.oMin = fVar54;
				if ((this._gun_5__2 == null) || (pWVar38 = this._gun_5__2.slide, pWVar38 == null)) goto code_r0x02ad7290;
				fVar54 = __this_03.oMax;
				fVar56 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar38);
				if (fVar54 <= fVar56) {
					fVar54 = fVar56;
				}
				__this_03.oMax = fVar54;
			}
		code_r0x02ad6540:
			fVar54 = UnityEngine_Time.get_time();
			if (fVar54 - this._t0_5__10 < this._dur_5__11) {
				fVar54 = UnityEngine_Time.get_time();
				fVar54 = (fVar54 - this._t0_5__10) * 3.1415927;
				fVar54 = (float)func_0x05699af0((fVar54 + fVar54) * 4.0);
				if ((this.A == null) || (pWVar16 = this.A.right, pWVar16 == null)) goto code_r0x02ad7290;
				pUVar17 = UnityEngine_Component.get_transform(pWVar16);
				fVar56 = (this._rBase_5__4).x;
				fVar51 = (this._rBase_5__4).y;
				fVar52 = (this._rBase_5__4).z;
				pSVar39 = this._rng_5__9;
				method_00 = extraout_x1_00;
				if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo);
					method_00 = extraout_x1_01;
				}
				UVar57 = Wardraft_Dev_PumpNetSelfTest.Noise(pSVar39,0.0015,method_00);
				if (pUVar17 == null) goto code_r0x02ad7290;
				UVar58.z = fVar52 + UVar57.z;
				UVar58.y = fVar51 + UVar57.y;
				UVar58.x = fVar56 + UVar57.x;
				UnityEngine_Transform.set_position(pUVar17,UVar58);
				if ((this.A == null) || (pWVar16 = this.A.left, pWVar16 == null)) goto code_r0x02ad7290;
				pUVar17 = UnityEngine_Component.get_transform(pWVar16);
				fVar56 = (this._lBase_5__5).x;
				fVar51 = (this._lBase_5__5).y;
				fVar52 = (this._lBase_5__5).z;
				UVar57 = Wardraft_Dev_PumpNetSelfTest.Noise(this._rng_5__9,0.0015,method_01);
				if (this.kind == 0) {
					pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar41 = (pUVar31.zeroVector).x;
					fVar48 = (pUVar31.zeroVector).y;
					fVar54 = (pUVar31.zeroVector).z;
				}
				else {
					if ((this._gun_5__2 == null) || (__this_00 = UnityEngine_Component.get_transform(this._gun_5__2), __this_00 == null)) goto code_r0x02ad7290;
					fVar54 = fVar54 * 0.002;
					UVar58 = UnityEngine_Transform.get_forward(__this_00);
					fVar41 = fVar54 * -UVar58.x;
					fVar48 = fVar54 * -UVar58.y;
					fVar54 = fVar54 * -UVar58.z;
				}
				if (pUVar17 == null) goto code_r0x02ad7290;
				value_00.z = fVar52 + UVar57.z + fVar54;
				value_00.y = fVar51 + UVar57.y + fVar48;
				value_00.x = fVar56 + UVar57.x + fVar41;
				UnityEngine_Transform.set_position(pUVar17,value_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar11 = 5;
				goto code_r0x02ad7258;
			}
			if (__this_03 != null) {
				uVar42 = (__this_03.pMax).x;
				uVar45 = (__this_03.pMax).y;
				uVar49 = (__this_03.pMin).x;
				uVar50 = (__this_03.pMin).y;
				WStack_118._0_8_ = CONCAT44(((float)uVar45 - (float)uVar50) * 1000.0, ((float)uVar42 - (float)uVar49) * 1000.0);
				WStack_118.magId = (int)(((__this_03.pMax).z - (__this_03.pMin).z) * 1000.0);
				pIVar18 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&WStack_118);
				fStack_94 = __this_03.oMin;
				pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_94);
				fStack_98 = __this_03.oMax;
				arg2 = func_0x02600b74(float_TypeInfo,&fStack_98);
				pSVar19 = System_String.Format("support point range {0:F2} mm (as sent, SmallVector), slide {1:F3}-{2:F3}",pIVar18,pIVar20,arg2);
				pUVar5 = UnityEngine_Vector3_TypeInfo;
				pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar43 = (pUVar31.oneVector).x;
				uVar46 = (pUVar31.oneVector).y;
				fVar54 = (pUVar31.oneVector).z;
				(__this_03.pMin).x = (float)uVar43 * 99.0;
				(__this_03.pMin).y = (float)uVar46 * 99.0;
				(__this_03.pMin).z = fVar54 * 99.0;
				pUVar31 = pUVar5.static_fields;
				uVar44 = (pUVar31.oneVector).x;
				uVar47 = (pUVar31.oneVector).y;
				fVar54 = (pUVar31.oneVector).z;
				(__this_03.pMax).x = (float)uVar44 * -99.0;
				(__this_03.pMax).y = (float)uVar47 * -99.0;
				(__this_03.pMax).z = fVar54 * -99.0;
				__this_03.oMin = 9.0;
				__this_03.oMax = -9.0;
				fVar54 = UnityEngine_Time.get_time();
				this._secs_5__12 = fVar54 - this._t0_5__10;
				if (((this.A != null) && (pSVar14 = this.A.items, pSVar14 != null)) && (pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar14, (this.g).Item1,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), handle = Wardraft_Network_Items_NetworkedGun_var, pIVar18 != null)) {
					__this_05 = pIVar18[3].klass;
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(System_Type_TypeInfo);
					}
					pSVar21 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
					if (((pSVar21 != null) && (plVar22 = (long *)(*(pSVar21.klass.vtable)._87_unknown.methodPtr) (pSVar21,"isAuthority",0x24, (pSVar21.klass.vtable)._87_unknown.method), plVar22 != (long *)0x0)) && (plVar22 = (long *)(**(code **)(*plVar22 + 0x2c8)) (plVar22,__this_05,*(undefined8 *)(*plVar22 + 0x2d0)), plVar22 != (long *)0x0)) {
						if (*(Il2CppClass **)(*plVar22 + 0x40) != (bool_TypeInfo._1).element_class) {
							ThrowInvalidCastException();
						}
						puVar23 = (undefined1 *)func_0x02600b78();
						if ((this.A != null) && (pSVar14 = this.A.items, pSVar14 != null)) {
							uVar2 = *puVar23;
							pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar14, (this.g).Item1,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__);
							if ((pIVar18 != null) && ((pIVar18[2].monitor != (void *)0x0 && (this.A != null)))) {
								x = *(UnityEngine_Object_o **)((long)pIVar18[2].monitor + 0x50);
								pWVar16 = this.A.right;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar8 = UnityEngine_Object.op_Equality(x,pWVar16);
								pWVar30 = this._gun_5__2;
								if (pWVar30 != null) {
									if (this.kind == 0) {
										if (pWVar30.foregrip == null) goto code_r0x02ad7290;
										bVar9 = Wardraft_Weapons_GunForegrip.get_IsHeld(pWVar30.foregrip);
									}
									else {
										if ((pWVar30.slide == null) || (this.A == null)) goto code_r0x02ad7290;
										pWVar16 = pWVar30.slide.hand;
										y = this.A.left;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar9 = UnityEngine_Object.op_Equality(pWVar16,y);
									}
									pWVar13 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
									Wardraft_Network_Items_NetWriter.ctor(pWVar13);
									if ((__this_05 != null) && (Wardraft_Network_Items_NetworkedGun.WriteState(__this_05,pWVar13), pWVar13 != null)) {
										pSVar15 = Wardraft_Network_Items_NetWriter.ToArray(pWVar13);
										Wardraft_Network_Items_NetReader.ctor(&WStack_b0,pSVar15);
										Wardraft_Network_Items_GunNetState.Read(&WStack_118,&WStack_b0);
										bVar6 = WStack_118.slideHeld;
										bVar7 = WStack_118.foregripHeld;
										__this_02 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
										System_Text_StringBuilder.ctor(__this_02);
										if ((this.A != null) && ((pWVar32 = this.A.client, pWVar32 != 0x0 && (pSVar24 = pWVar32.SentReliable, pSVar24 != null)))) {
											FUN_041f93a0(&WStack_118,pSVar24, Method_System_Collections_Generic_Dictionary<ItemMessage,_int>_GetEnumerator__);
											uStack_d8 = CONCAT44(WStack_118.magRounds,WStack_118.magId);
											uStack_c8 = CONCAT44(WStack_118._28_4_,WStack_118.foregripPoint.z);
											uStack_d0 = CONCAT44(WStack_118.foregripPoint.y,WStack_118.foregripPoint.x);
											uStack_e0._0_1_ = WStack_118.chambered;
											uStack_e0._1_1_ = WStack_118.slideLocked;
											uStack_e0._2_1_ = WStack_118.slideHeld;
											uStack_e0._3_1_ = WStack_118.foregripHeld;
											uStack_e0._4_1_ = WStack_118.hasMag;
											uStack_e0._5_3_ = WStack_118._5_3_;
											while (uVar25 = FUN_04483210(&uStack_e0, Method_System_Collections_Generic_Dictionary_Enumerator<ItemMessage,_int>_MoveNext__), uVar28 = uStack_d0, (uVar25 & 1) != 0) {
												fStack_94 = (float)CONCAT31(fStack_94._1_3_,(char)uStack_d0);
												pIVar18 =  func_0x02600b74(Wardraft_Network_Items_ItemMessage_TypeInfo, &fStack_94);
												uVar29 = (undefined4)((ulong)uVar28 >> 0x20);
												WStack_118.chambered = (bool)(char)uVar29;
												WStack_118.slideLocked = (bool)(char)((uint)uVar29 >> 8);
												WStack_118.slideHeld = (bool)(char)((uint)uVar29 >> 0x10);
												WStack_118.foregripHeld = (bool)(char)((uint)uVar29 >> 0x18);
												pIVar20 = func_0x02600b74(int_TypeInfo,&WStack_118);
												value = System_String.Format("{0}:{1} ",pIVar18,pIVar20);
												System_Text_StringBuilder.Append(__this_02,value);
											}
											FUN_04483314(&uStack_e0, Method_System_Collections_Generic_Dictionary_Enumerator<ItemMessage,_int>_Dispose__);
											args = func_0x02600adc(object___TypeInfo,8);
											if (args != null) {
												if ((pSVar19 != null) && (lVar26 = func_0x02600b70(pSVar19,(((args.obj).klass)._1).element_class), lVar26 == 0)) {
		code_r0x02ad729c:
													uVar28 = func_0x02600cac();
													FUN_02600b5c(uVar28,0);
												}
												if ((int)args.Length == 0) {
		code_r0x02ad7298:
													ThrowIndexOutOfRangeException();
												}
												args[0] = pSVar19;
												func_0x026009b8(args.m_Items,pSVar19);
												WStack_118.chambered = (bool)uVar2;
												pIVar18 = func_0x02600b74(bool_TypeInfo,&WStack_118);
												if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((args.obj).klass)._1).element_class), lVar26 == 0)) goto code_r0x02ad729c;
												if ((uint)args.Length < 2) goto code_r0x02ad7298;
												args[1] = pIVar18;
												func_0x026009b8(args.m_Items + 1,pIVar18);
												pWVar33 = this.A;
												if ((pWVar33 != null) && (pWVar33.items != null))
												{
													pWVar40 = pWVar33.core;
													item =  System_Collections_Generic_Dictionary<int,_object>.get_Item( pWVar33.items,(this.g).Item1,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__);
													if (pWVar40 != null) {
														bVar10 = Wardraft_Network_Items_ItemNetwork.IsMine(pWVar40,item);
														fStack_94 = (float)CONCAT31(fStack_94._1_3_,bVar10);
														pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_94);
														if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((args.obj).klass)._1). element_class), lVar26 == 0)) goto code_r0x02ad729c;
														if ((uint)args.Length < 3) goto code_r0x02ad7298;
														args[2] = pIVar18;
														func_0x026009b8(args.m_Items + 2,pIVar18);
														fStack_98 = (float)CONCAT31(fStack_98._1_3_,bVar8);
														pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_98);
														if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((args.obj).klass)._1). element_class), lVar26 == 0)) goto code_r0x02ad729c;
														if ((uint)args.Length < 4) goto code_r0x02ad7298;
														args[3] = pIVar18;
														func_0x026009b8(args.m_Items + 3,pIVar18);
														auStack_11c[0] = bVar9;
														pIVar18 = func_0x02600b74(bool_TypeInfo,auStack_11c);
														if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((args.obj).klass)._1). element_class), lVar26 == 0)) goto code_r0x02ad729c;
														if ((uint)args.Length < 5) goto code_r0x02ad7298;
														args[4] = pIVar18;
														func_0x026009b8(args.m_Items + 4,pIVar18);
														abStack_120[0] = bVar7 & 1;
														pIVar18 = func_0x02600b74(bool_TypeInfo,abStack_120);
														if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((args.obj).klass)._1). element_class), lVar26 == 0)) goto code_r0x02ad729c;
														if ((uint)args.Length < 6) goto code_r0x02ad7298;
														args[5] = pIVar18;
														func_0x026009b8(args.m_Items + 5,pIVar18);
														abStack_124[0] = bVar6 & 1;
														pIVar18 = func_0x02600b74(bool_TypeInfo,abStack_124);
														if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((args.obj).klass)._1). element_class), lVar26 == 0)) goto code_r0x02ad729c;
														if ((uint)args.Length < 7) goto code_r0x02ad7298;
														args[6] = pIVar18;
														func_0x026009b8(args.m_Items + 6,pIVar18);
														if ((this.A == null) || (pWVar40 = this.A.core, pWVar40 == null)) goto code_r0x02ad7290;
														auStack_128[0] = pWVar40._Active_k__BackingField;
														pIVar18 = func_0x02600b74(bool_TypeInfo,auStack_128);
														if ((pIVar18 != null) && (lVar26 = func_0x02600b70(pIVar18,(((args.obj).klass)._1). element_class), lVar26 == 0)) goto code_r0x02ad729c;
														if ((uint)args.Length < 8) goto code_r0x02ad7298;
														args[7] = pIVar18;
														func_0x026009b8(args.m_Items + 7,pIVar18);
														pSVar19 = System_String.Format("{0}; auth {1}, mine {2}, held {3}, support held {4}, state foregripHeld {5} slideHeld {6}, active {7}",args);
														__this_03.lastDiag = pSVar19;
														func_0x026009b8(&__this_03.lastDiag,pSVar19);
														if ((this.A != null) && (pWVar32 = this.A.client, pWVar32 != null)) {
															iVar11 = Wardraft_Dev_FakeItemServer_Client.Sent(pWVar32,0x9a,true);
															this._perSec_5__13 = (float)(iVar11 - this._r0_5__6) / this._secs_5__12;
															if ((this.A != null) && (pWVar32 = this.A.client, pWVar32 != null)) {
																this._bytesPerSec_5__14 = (float)(pWVar32.SentBytes - this._b0_5__7) / this._secs_5__12;
																iVar11 = Wardraft_Dev_FakeItemServer_Client.Sent(pWVar32,0x97,false);
																this._streams_5__15 = iVar11 - this._s0_5__8;
																if (this.A != null) {
																	pWVar37 = this._part_5__3;
																	pWVar16 = this.A.left;
																	if (pWVar37 != null) {
																		pWVar34 = pWVar37.klass;
																		pUVar31 = UnityEngine_Vector3_TypeInfo.static_fields;
																		uVar4._0_1_ = (pWVar34._2).rank;
																		uVar4._1_1_ = (pWVar34._2).minimumAlignment;
																		uVar25 = (ulong)uVar4;
																		fVar56 = (pUVar31.zeroVector).y;
																		fVar54 = (pUVar31.zeroVector).z;
																		fVar51 = (pUVar31.zeroVector).x;
																		if (uVar25 != 0) {
																			piVar35 = &((pWVar34._1).interfaceOffsets).offset;
																			do {
																				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar35 + -2)). interfaceType ==  Wardraft_Interaction_IHandInteractable_TypeInfo) {
																					pVVar27 = pWVar34.vtable + (*piVar35 + 3);
																					goto code_r0x02ad717c;
																				}
																				uVar25 = uVar25 - 1;
																				piVar35 = piVar35 + 4;
																			} while (uVar25 != 0);
																		}
																		pVVar27 = (VirtualInvokeData *) func_0x025e35b8(pWVar37, Wardraft_Interaction_IHandInteractable_TypeInfo,3);
		code_r0x02ad717c:
																		(*pVVar27.methodPtr) (fVar51,fVar56,fVar54,fVar51,fVar56,fVar54,pWVar37, pWVar16,pVVar27.method);
																		if ((((this.A != null) && (pSVar14 = this.A.items, pSVar14 != null)) && (pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar14,(this.g).Item1,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pIVar18 != null)) && (this.A != null)) {
																			__this_04 = pIVar18[2].monitor;
																			pWVar16 = this.A.right;
																			if (__this_04 != null) {
																				Wardraft_Interaction_Grabbable.EndInteract(__this_04,pWVar16, UnityEngine_Vector3. zeroVector, UnityEngine_Vector3. zeroVector);
																				pIVar18 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																				UnityEngine_WaitForSeconds.ctor(pIVar18,0.4);
																				this.__2__current = pIVar18;
																				func_0x026009b8(&this.__2__current,pIVar18);
																				iVar11 = 6;
																				goto code_r0x02ad7258;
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
			goto code_r0x02ad7290;
		case 6:
			this.__1__state = -1;
			pSVar36 = this.result;
			fVar54 = this._bytesPerSec_5__14;
			fVar56 = this._perSec_5__13;
			WStack_118._0_4_ = (float)this._streams_5__15 / this._secs_5__12;
			pIVar18 = func_0x02600b74(float_TypeInfo,&WStack_118);
			pSVar19 = System_String.Format("{0:F0} unreliable stream packets/s",pIVar18);
			if (pSVar36 != null) {
				(*(code *)pSVar36.invoke_impl)(fVar56,fVar54,pSVar36.method_code,pSVar19,pSVar36.method);
				return false;
			}
			goto code_r0x02ad7290;
		}
		if (this._gun_5__2 != null) {
			uVar53 = (this._lBase_5__5).x;
			uVar55 = (this._lBase_5__5).y;
			fVar54 = (this._lBase_5__5).z;
			pUVar17 = UnityEngine_Component.get_transform(this._gun_5__2);
			if (pUVar17 != null) {
				UVar57 = UnityEngine_Transform.get_forward(pUVar17);
				pWVar33 = this.A;
				fVar56 = this._back_5__16 / 6.0;
				(this._lBase_5__5).x = (float)uVar53 - UVar57.x * fVar56;
				(this._lBase_5__5).y = (float)uVar55 - UVar57.y * fVar56;
				(this._lBase_5__5).z = fVar54 - UVar57.z * fVar56;
				if (((pWVar33 != null) && (pWVar16 = pWVar33.left, pWVar16 != null)) && (pUVar17 = UnityEngine_Component.get_transform(pWVar16), pUVar17 != null)) {
					UnityEngine_Transform.set_position(pUVar17,this._lBase_5__5);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar11 = 3;
		code_r0x02ad7258:
					this.__1__state = iVar11;
					return true;
				}
			}
		}
		code_r0x02ad7290:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PumpNetSelfTest_<SendRate>d__40_System_Collections_IEnumerator_Reset__);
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
private sealed class PumpNetSelfTest.<Stroke>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1390
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PumpNetSelfTest <>4__this; // 0x20
	public bool legacy; // 0x28
	public PumpNetSelfTest.World A; // 0x30
	public int id; // 0x38
	public PumpNetSelfTest.World B; // 0x40
	private PumpNetSelfTest.<>c__DisplayClass43_0 <>8__1; // 0x48
	public Action<PumpNetSelfTest.StrokeStats> result; // 0x50
	private Gun <gA>5__2; // 0x58
	private Gun <gB>5__3; // 0x60
	private Action <pa>5__4; // 0x68
	private Action <pb>5__5; // 0x70
	private Action <fa>5__6; // 0x78
	private Action <fb>5__7; // 0x80
	private PumpNetSelfTest.StrokeStats <st>5__8; // 0x88
	private Vector3 <lBase>5__9; // 0xB0
	private Vector3 <rBase>5__10; // 0xBC
	private Vector3 <fwd>5__11; // 0xC8
	private float <travel>5__12; // 0xD4
	private float <t0>5__13; // 0xD8
	private float <half>5__14; // 0xDC
	private float <total>5__15; // 0xE0
	private float <prevB>5__16; // 0xE4
	[TupleElementNames(new[] { "t", "f" })]
	private List<ValueTuple<float, Vector3>> <aimA>5__17; // 0xE8
	[TupleElementNames(new[] { "t", "f" })]
	private List<ValueTuple<float, Vector3>> <aimB>5__18; // 0xF0
	private int <gs0>5__19; // 0xF8
	private bool <movingB>5__20; // 0xFC
	private int <i>5__21; // 0x100
	private float <t>5__22; // 0x104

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
		Wardraft_Dev_PumpNetSelfTest_StrokeStats_o *pWVar1;
		uint uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		MethodInfo *pMVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		int iVar10;
		System_Collections_IEnumerator_o *pSVar11;
		UnityEngine_Transform_o *pUVar12;
		System_Action_o *pSVar13;
		Wardraft_Weapons_GunSlide_o *pWVar14;
		Il2CppObject *pIVar15;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *value;
		UnityEngine_Transform_o *pUVar16;
		System_Collections_Generic_Dictionary_int__NetworkedGrabbable__o *pSVar17;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar18;
		undefined8 uVar19;
		Wardraft_Interaction_HandGrabber_o *pWVar20;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		Wardraft_Dev_PumpNetSelfTest_World_o *pWVar21;
		System_Action_PumpNetSelfTest_StrokeStats__o *pSVar22;
		System_ValueTuple_float__Vector3__array *pSVar23;
		Wardraft_Weapons_Gun_o *pWVar24;
		Wardraft_Dev_PumpNetSelfTest___c__DisplayClass43_0_o *pWVar25;
		Wardraft_Dev_PumpNetSelfTest_o *__this_00;
		Wardraft_Interaction_Grabbable_o *__this_01;
		System_Text_StringBuilder_o *__this_02;
		System_Collections_Generic_List_ValueTuple_float__Vector3___o *pSVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		double dVar32;
		undefined1 auVar33 [16];
		undefined1 auVar34 [16];
		undefined1 auVar35 [16];
		undefined1 extraout_q0_00 [16];
		undefined1 auVar36 [16];
		undefined1 auVar37 [16];
		undefined1 auVar38 [16];
		undefined4 uVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		float fVar46;
		undefined4 uVar48;
		undefined8 uVar47;
		float fVar49;
		undefined8 in_d3;
		undefined4 uVar50;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		float fVar55;
		System_ValueTuple_float__Vector3__o SVar56;
		System_ValueTuple_float__Vector3__o SVar57;
		System_ValueTuple_float__Vector3__o SVar58;
		System_ValueTuple_float__Vector3__o SVar59;
		System_ValueTuple_float__Vector3__o SVar60;
		UnityEngine_Vector3_o UVar61;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar62;
		float fStack_14c;
		System_ValueTuple_float__Vector3__o SStack_100;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		float fStack_d4;
		System_ValueTuple_float__Vector3__o SStack_d0;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined1 extraout_q0 [16];
		undefined1 extraout_q0_01 [16];

		if (8 < (uint)this.__1__state) {
			return false;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar25 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass43_0_TypeInfo,method);
			System_Object.ctor(pWVar25);
			this.__8__1 = pWVar25;
			func_0x026009b8(&this.__8__1,pWVar25);
			if ((__this_00 != null) && (__this_00.trace != null)) {
				System_Text_StringBuilder.Clear(__this_00.trace);
				bVar7 = this.legacy;
				Wardraft_Network_Items_NetworkedGun.LegacyPumpPoint = bVar7;
				Wardraft_Weapons_GunSlide.LegacyNetworkDrive = bVar7;
				if (this.A != null) {
					pWVar24 = Wardraft_Dev_PumpNetSelfTest_World.Gun(this.A,this.id,in_x2);
					this._gA_5__2 = pWVar24;
					func_0x026009b8(&this._gA_5__2,pWVar24);
					if (this.B != null) {
						pWVar24 = Wardraft_Dev_PumpNetSelfTest_World.Gun(this.B,this.id,in_x2);
						this._gB_5__3 = pWVar24;
						func_0x026009b8();
						pSVar11 = Wardraft_Dev_PumpNetSelfTest.GrabGun(__this_00,this.A,this.id,in_x3);
						this.__2__current = pSVar11;
						func_0x026009b8(&this.__2__current,pSVar11);
						this.__1__state = 1;
						return true;
					}
				}
			}
			break;
		case 1:
			this.__1__state = -1;
			if ((this.A != null) && (pWVar20 = this.A.left, pWVar20 != null)) {
				pUVar16 = UnityEngine_Component.get_transform(pWVar20);
				if ((this._gA_5__2 != null) && (((pWVar14 = this._gA_5__2.slide, pWVar14 != 0x0 && (pUVar12 = UnityEngine_Component.get_transform(pWVar14), pUVar12 != null)) && (UVar62 = UnityEngine_Transform.get_position(pUVar12), pUVar16 != null)))) {
					UnityEngine_Transform.set_position(pUVar16,UVar62);
					if (((this._gA_5__2 != null) && (this.A != null)) && (pWVar14 = this._gA_5__2.slide, pWVar14 != null)) {
						Wardraft_Weapons_GunSlide.BeginInteract(pWVar14,this.A.left);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar8 = 2;
						goto code_r0x02ad885c;
					}
				}
			}
			break;
		case 2:
			this.__1__state = -1;
			this._i_5__21 = 0;
			goto code_r0x02ad7698;
		case 3:
			this.__1__state = -1;
			iVar8 = this._i_5__21 + 1;
			this._i_5__21 = iVar8;
			if (9 < iVar8) {
				pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo,method);
				UnityEngine_WaitForSeconds.ctor(pIVar15,0.3);
				this.__2__current = pIVar15;
				func_0x026009b8(&this.__2__current,pIVar15);
				iVar8 = 4;
				goto code_r0x02ad885c;
			}
		code_r0x02ad7698:
			if (((this.A != null) && (pWVar20 = this.A.left, pWVar20 != null)) && (pUVar16 = UnityEngine_Component.get_transform(pWVar20), pUVar16 != null)) {
				UVar62 = UnityEngine_Transform.get_position(pUVar16);
				if ((this._gA_5__2 != null) && (pUVar12 = UnityEngine_Component.get_transform(this._gA_5__2), pUVar12 != null)) {
					UVar61 = UnityEngine_Transform.get_forward(pUVar12);
					if ((this._gA_5__2 != null) && (pWVar14 = this._gA_5__2.slide, pWVar14 != null)) {
						fVar27 = (pWVar14.travel + 0.03) / 10.0;
						value_00.x = UVar62.x + UVar61.x * fVar27;
						value_00.y = UVar62.y + UVar61.y * fVar27;
						value_00.z = UVar62.z + UVar61.z * fVar27;
						UnityEngine_Transform.set_position(pUVar16,value_00);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar8 = 3;
		code_r0x02ad885c:
						this.__1__state = iVar8;
						return true;
					}
				}
			}
			break;
		case 4:
			this.__1__state = -1;
			if ((this._gA_5__2 != null) && (this.A != null)) {
				pWVar14 = this._gA_5__2.slide;
				pWVar20 = this.A.left;
				if (pWVar14 != null) {
					Wardraft_Weapons_GunSlide.EndInteract(pWVar14,pWVar20,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 5;
					goto code_r0x02ad885c;
				}
			}
			break;
		case 5:
			this.__1__state = -1;
			if ((this.A != null) && (pWVar20 = this.A.left, pWVar20 != null)) {
				pUVar16 = UnityEngine_Component.get_transform(pWVar20);
				if ((this._gA_5__2 != null) && (((pWVar14 = this._gA_5__2.slide, pWVar14 != 0x0 && (pUVar12 = UnityEngine_Component.get_transform(pWVar14), pUVar12 != null)) && (UVar62 = UnityEngine_Transform.get_position(pUVar12), pUVar16 != null)))) {
					UnityEngine_Transform.set_position(pUVar16,UVar62);
					if (((this._gA_5__2 != null) && (this.A != null)) && (pWVar14 = this._gA_5__2.slide, pWVar14 != null)) {
						Wardraft_Weapons_GunSlide.BeginInteract(pWVar14,this.A.left);
						pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar15,0.5);
						this.__2__current = pIVar15;
						func_0x026009b8(&this.__2__current,pIVar15);
						iVar8 = 6;
						goto code_r0x02ad885c;
					}
				}
			}
			break;
		case 6:
			pWVar25 = this.__8__1;
			this.__1__state = -1;
			if (pWVar25 == null) break;
			auVar33 = NEON_fmov(0xbf800000,4);
			pWVar25.tFwdA = (float)(int)auVar33._8_8_;
			pWVar25.tFwdB = (float)(int)((ulong)auVar33._8_8_ >> 0x20);
			pWVar25.tPullA = (float)(int)auVar33._0_8_;
			pWVar25.tPullB = (float)(int)((ulong)auVar33._0_8_ >> 0x20);
			pSVar13 = func_0x02600c80(System_Action_TypeInfo,method);
			System_Action.ctor(pSVar13,pWVar25, (longlong)Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass43_0_<Stroke>b__0__);
			this._pa_5__4 = pSVar13;
			func_0x026009b8(&this._pa_5__4,pSVar13);
			pWVar25 = this.__8__1;
			pSVar13 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar13,pWVar25, (longlong)Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass43_0_<Stroke>b__1__);
			this._pb_5__5 = pSVar13;
			func_0x026009b8(&this._pb_5__5,pSVar13);
			pWVar25 = this.__8__1;
			pSVar13 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar13,pWVar25, (longlong)Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass43_0_<Stroke>b__2__);
			this._fa_5__6 = pSVar13;
			func_0x026009b8(&this._fa_5__6,pSVar13);
			pWVar25 = this.__8__1;
			pSVar13 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar13,pWVar25, (longlong)Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass43_0_<Stroke>b__3__);
			this._fb_5__7 = pSVar13;
			func_0x026009b8(&this._fb_5__7,pSVar13);
			if ((this._gA_5__2 == null) || (pWVar14 = this._gA_5__2.slide, pWVar14 == null)) break;
			Wardraft_Weapons_GunSlide.add_PulledBack(pWVar14,this._pa_5__4);
			if ((this._gB_5__3 == null) || (pWVar14 = this._gB_5__3.slide, pWVar14 == null)) break;
			Wardraft_Weapons_GunSlide.add_PulledBack(pWVar14,this._pb_5__5);
			if ((this._gA_5__2 == null) || (pWVar14 = this._gA_5__2.slide, pWVar14 == null)) break;
			Wardraft_Weapons_GunSlide.add_ReturnedForward(pWVar14,this._fa_5__6);
			if ((this._gB_5__3 == null) || (pWVar14 = this._gB_5__3.slide, pWVar14 == null)) break;
			Wardraft_Weapons_GunSlide.add_ReturnedForward(pWVar14,this._fb_5__7);
			pWVar21 = this.A;
			(this._st_5__8).forwardDelay = 0.0;
			(this._st_5__8).twoHanded = false;
			*(undefined3 *)&(this._st_5__8).field_0x25 = 0;
			(this._st_5__8).aimJerkRms = 0.0;
			(this._st_5__8).pulledDelay = 0.0;
			(this._st_5__8).aimErrMean = 0.0;
			(this._st_5__8).aimErrMax = 0.0;
			(this._st_5__8).statesPerSec = 0.0;
			(this._st_5__8).maxStep = 0.0;
			(this._st_5__8).moveFrames = 0;
			(this._st_5__8).stallFrames = 0;
			if (((pWVar21 == null) || (pWVar20 = pWVar21.left, pWVar20 == null)) || (pUVar16 = UnityEngine_Component.get_transform(pWVar20), pUVar16 == null)) break;
			UVar62 = UnityEngine_Transform.get_position(pUVar16);
			pWVar21 = this.A;
			(this._lBase_5__9).x = UVar62.x;
			(this._lBase_5__9).y = UVar62.y;
			(this._lBase_5__9).z = UVar62.z;
			if (((pWVar21 == null) || (pWVar20 = pWVar21.right, pWVar20 == null)) || (pUVar16 = UnityEngine_Component.get_transform(pWVar20), pUVar16 == null)) break;
			UVar62 = UnityEngine_Transform.get_position(pUVar16);
			pWVar24 = this._gA_5__2;
			(this._rBase_5__10).x = UVar62.x;
			(this._rBase_5__10).y = UVar62.y;
			(this._rBase_5__10).z = UVar62.z;
			if ((pWVar24 == null) || (pUVar16 = UnityEngine_Component.get_transform(pWVar24), pUVar16 == null)) break;
			UVar62 = UnityEngine_Transform.get_forward(pUVar16);
			pWVar24 = this._gA_5__2;
			(this._fwd_5__11).x = UVar62.x;
			(this._fwd_5__11).y = UVar62.y;
			(this._fwd_5__11).z = UVar62.z;
			if ((pWVar24 == null) || (pWVar14 = pWVar24.slide, pWVar14 == null)) break;
			this._travel_5__12 = pWVar14.travel + 0.02;
			fVar27 = UnityEngine_Time.get_time();
			this._t0_5__13 = fVar27;
			this._half_5__14 = 0.8;
			this._total_5__15 = 2.2;
			if ((this._gB_5__3 == null) || (pWVar14 = this._gB_5__3.slide, pWVar14 == null)) break;
			fVar27 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar14);
			this._prevB_5__16 = fVar27;
			pSVar26 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<float,_Vector3>>_TypeInfo);
			System_Collections_Generic_List<ValueTuple<float,_Vector3>>.ctor(pSVar26, Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>__ctor__);
			this._aimA_5__17 = pSVar26;
			func_0x026009b8(&this._aimA_5__17,pSVar26);
			pSVar26 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<float,_Vector3>>_TypeInfo);
			System_Collections_Generic_List<ValueTuple<float,_Vector3>>.ctor(pSVar26, Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>__ctor__);
			this._aimB_5__18 = pSVar26;
			func_0x026009b8(&this._aimB_5__18,pSVar26);
			if ((this.A == null) || (pWVar18 = this.A.client, pWVar18 == null)) break;
			iVar8 = Wardraft_Dev_FakeItemServer_Client.Sent(pWVar18,0x9a,true);
			this._gs0_5__19 = iVar8;
			this._movingB_5__20 = false;
			goto code_r0x02ad7f2c;
		case 7:
			this.__1__state = -1;
			if ((this._gB_5__3 == null) || (pWVar14 = this._gB_5__3.slide, pWVar14 == null)) break;
			fVar27 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar14);
			if (this._t_5__22 <= 0.1) {
				bVar7 = false;
			}
			else {
				bVar7 = this._t_5__22 < this._half_5__14 + this._half_5__14;
			}
			if ((__this_00 == null) || (__this_00.trace == null)) break;
			iVar8 = System_Text_StringBuilder.get_Length(__this_00.trace);
			if (iVar8 < 0x5dc) {
				__this_02 = __this_00.trace;
				SStack_d0.Item1 = this._t_5__22;
				pIVar15 = func_0x02600b74(float_TypeInfo,&SStack_d0);
				if ((this._gA_5__2 == null) || (pWVar14 = this._gA_5__2.slide, pWVar14 == null)) break;
				SStack_100.Item1 = Wardraft_Weapons_GunSlide.get_Offset01(pWVar14);
				arg1 = func_0x02600b74(float_TypeInfo,&SStack_100);
				fStack_d4 = fVar27;
				arg2 = func_0x02600b74(float_TypeInfo,&fStack_d4);
				value = System_String.Format("{0:F2}:{1:F2}/{2:F3} ",pIVar15,arg1,arg2);
				if (__this_02 == null) break;
				System_Text_StringBuilder.Append(__this_02,value);
			}
			if (((fVar27 < 0.98) && (0.02 < fVar27)) && (bVar7)) {
				fVar28 = ABS(fVar27 - this._prevB_5__16);
				(this._st_5__8).moveFrames = (this._st_5__8).moveFrames + 1;
				if (fVar28 < 0.0001) {
					(this._st_5__8).stallFrames = (this._st_5__8).stallFrames + 1;
				}
				fVar40 = (this._st_5__8).maxStep;
				this._movingB_5__20 = true;
				if (fVar40 <= fVar28) {
					fVar40 = fVar28;
				}
				(this._st_5__8).maxStep = fVar40;
			}
			pSVar26 = this._aimA_5__17;
			this._prevB_5__16 = fVar27;
			fVar27 = UnityEngine_Time.get_time();
			if ((this._gA_5__2 == null) || (pUVar16 = UnityEngine_Component.get_transform(this._gA_5__2), pUVar16 == null)) break;
			UVar62 = UnityEngine_Transform.get_forward(pUVar16);
			SStack_d0.Item1 = 0.0;
			SStack_d0.Item2.x = 0.0;
			SStack_d0.Item2.y = 0.0;
			SStack_d0.Item2.z = 0.0;
			System_ValueTuple<float,_Vector3>.ctor(&SStack_d0,fVar27,UVar62, Method_System_ValueTuple<float,_Vector3>__ctor__);
			pMVar6 = Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_Add__;
			if (pSVar26 == null) break;
			SVar56.Item2.x = SStack_d0.Item2.x;
			SVar56.Item1 = SStack_d0.Item1;
			SVar56.Item2.y = SStack_d0.Item2.y;
			SVar56.Item2.z = SStack_d0.Item2.z;
			pSVar23 = pSVar26._items;
			pSVar26._version = pSVar26._version + 1;
			if (pSVar23 == null) break;
			uVar2 = pSVar26._size;
			if (uVar2 < (uint)pSVar23.Length) {
				pSVar26._size = uVar2 + 1;
				pSVar23[(int)uVar2].Item1 = SStack_d0.Item1;
				pSVar23[(int)uVar2].Item2.x = SStack_d0.Item2.x;
				pSVar23[(int)uVar2].Item2.y = SStack_d0.Item2.y;
				pSVar23[(int)uVar2].Item2.z = SStack_d0.Item2.z;
			}
			else {
				System_Collections_Generic_List<ValueTuple<float,_Vector3>>.AddWithResize(pSVar26,SVar56, *(MethodInfo_346FD5C **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
			}
			pSVar26 = this._aimB_5__18;
			fVar27 = UnityEngine_Time.get_time();
			if ((this._gB_5__3 == null) || (pUVar16 = UnityEngine_Component.get_transform(this._gB_5__3), pUVar16 == null)) break;
			UVar62 = UnityEngine_Transform.get_forward(pUVar16);
			SStack_100.Item1 = 0.0;
			SStack_100.Item2.x = 0.0;
			SStack_100.Item2.y = 0.0;
			SStack_100.Item2.z = 0.0;
			System_ValueTuple<float,_Vector3>.ctor(&SStack_100,fVar27,UVar62, Method_System_ValueTuple<float,_Vector3>__ctor__);
			pMVar6 = Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_Add__;
			if (pSVar26 == null) break;
			SVar57.Item2.x = SStack_100.Item2.x;
			SVar57.Item1 = SStack_100.Item1;
			SVar57.Item2.y = SStack_100.Item2.y;
			SVar57.Item2.z = SStack_100.Item2.z;
			in_d3 = 0;
			pSVar23 = pSVar26._items;
			pSVar26._version = pSVar26._version + 1;
			if (pSVar23 == null) break;
			uVar2 = pSVar26._size;
			if (uVar2 < (uint)pSVar23.Length) {
				pSVar26._size = uVar2 + 1;
				pSVar23[(int)uVar2].Item1 = SStack_100.Item1;
				pSVar23[(int)uVar2].Item2.x = SStack_100.Item2.x;
				pSVar23[(int)uVar2].Item2.y = SStack_100.Item2.y;
				pSVar23[(int)uVar2].Item2.z = SStack_100.Item2.z;
			}
			else {
				in_d3 = 0;
				System_Collections_Generic_List<ValueTuple<float,_Vector3>>.AddWithResize(pSVar26,SVar57, *(MethodInfo_346FD5C **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
			}
			if ((this.B == null) || (pSVar17 = this.B.items, pSVar17 == null)) break;
			bVar7 = (this._st_5__8).twoHanded;
			pIVar15 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17,this.id,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__);
			if ((pIVar15 == null) || (pIVar15[3].klass == null)) break;
			(this._st_5__8).twoHanded = (bool)(*(byte *)((long)&((pIVar15[3].klass)._1).nestedTypes + 1) | bVar7);
		code_r0x02ad7f2c:
			fVar27 = UnityEngine_Time.get_time();
			if (this._total_5__15 <= fVar27 - this._t0_5__13) {
				if ((this.A != null) && (pWVar18 = this.A.client, pWVar18 != null)) {
					iVar9 = Wardraft_Dev_FakeItemServer_Client.Sent(pWVar18,0x9a,true);
					iVar8 = this._gs0_5__19;
					fVar27 = UnityEngine_Time.get_time();
					uVar47 = 0;
					pWVar24 = this._gA_5__2;
					fVar27 = fVar27 - this._t0_5__13;
					if (fVar27 <= 0.1) {
						fVar27 = 0.1;
					}
					(this._st_5__8).statesPerSec = (float)(iVar9 - iVar8) / fVar27;
					if ((pWVar24 != null) && (pWVar14 = pWVar24.slide, pWVar14 != null)) {
						Wardraft_Weapons_GunSlide.remove_PulledBack(pWVar14,this._pa_5__4);
						if ((this._gB_5__3 != null) && (pWVar14 = this._gB_5__3.slide, pWVar14 != null)) {
							Wardraft_Weapons_GunSlide.remove_PulledBack(pWVar14,this._pb_5__5);
							if ((this._gA_5__2 != null) && (pWVar14 = this._gA_5__2.slide, pWVar14 != null)) {
								Wardraft_Weapons_GunSlide.remove_ReturnedForward(pWVar14,this._fa_5__6);
								if ((this._gB_5__3 != null) && ((((pWVar14 = this._gB_5__3.slide, pWVar14 != 0x0 && (Wardraft_Weapons_GunSlide.remove_ReturnedForward(pWVar14,this._fb_5__7), __this_00 != null)) && (__this_00.server != null)) && (pSVar26 = this._aimB_5__18, pSVar26 != null)))) {
									fVar40 = __this_00.server.OneWayLatency;
									iVar8 = 0;
									iVar9 = 0;
									fVar28 = 0.0;
									fVar27 = 0.0;
									do {
										uVar50 = (undefined4)((ulong)in_d3 >> 0x20);
										uVar48 = (undefined4)((ulong)uVar47 >> 0x20);
										iVar10 = pSVar26._size;
										if (iVar10 <= iVar9) {
											if (iVar8 < 1) {
												fVar28 = 99.0;
											}
											else {
												fVar28 = fVar28 / (float)iVar8;
											}
											(this._st_5__8).aimErrMean = fVar28;
											(this._st_5__8).aimErrMax = fVar27;
											if (iVar10 < 3) {
												iVar9 = 0;
												fVar27 = 0.0;
												goto code_r0x02ad86bc;
											}
											fVar27 = 0.0;
											fStack_14c = 0.0001;
											iVar8 = 2;
											goto code_r0x02ad83f4;
										}
										pIVar15 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass43_1_TypeInfo);
										System_Object.ctor(pIVar15);
										if (this._aimB_5__18 == null) break;
										SVar56 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
										if (pIVar15 == null) break;
										*(float *)&pIVar15[1].klass = SVar56.Item1 - fVar40;
										if (this._aimB_5__18 == null) break;
										SVar56 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
										in_d3 = CONCAT44(uVar50,SVar56.Item2.z);
										uVar47 = CONCAT44(uVar48,SVar56.Item2.y);
										fVar29 = SVar56.Item1 - this._t0_5__13;
										if (0.25 <= fVar29) {
											pSVar26 = this._aimA_5__17;
											uVar19 = func_0x02600c80(fVar29,this._t0_5__13,uVar47,in_d3, System_Predicate<ValueTuple<float,_Vector3>>_TypeInfo);
											FUN_0391f234(uVar19,pIVar15, Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass43_1_<Stroke>b__4__,0);
											if (pSVar26 == null) break;
											iVar10 = FUN_03570708(pSVar26,uVar19, Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_FindLastIndex__);
											if (-1 < iVar10) {
												if (this._aimA_5__17 == null) break;
												SVar56 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimA_5__17,iVar10,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
												fVar49 = SVar56.Item2.z;
												fVar46 = SVar56.Item2.y;
												fVar29 = SVar56.Item2.x;
												if (this._aimB_5__18 == null) break;
												SVar56 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
												fVar55 = SVar56.Item2.z;
												fVar31 = SVar56.Item2.y;
												fVar41 = SVar56.Item2.x;
												auVar34._4_12_ = extraout_q0._4_12_;
												auVar34._0_4_ = SVar56.Item1;
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												in_d3 = 0;
												uVar47 = 0;
												fVar30 = SQRT((fVar49 * fVar49 + fVar29 * fVar29 + fVar46 * fVar46) * (fVar55 * fVar55 + fVar41 * fVar41 + fVar31 * fVar31));
												fVar42 = 0.0;
												if (1e-15 <= fVar30) {
													fVar30 = (fVar49 * fVar55 + fVar29 * fVar41 + fVar46 * fVar31) / fVar30;
													uVar47 = 0;
													if (fVar30 < -1.0) {
														fVar30 = -1.0;
													}
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													auVar35._0_8_ = (double)fVar30;
													auVar35._8_8_ = 0;
													dVar32 = (double)FUN_05699c10(auVar35);
													fVar42 = (float)dVar32 * 57.29578;
												}
												fVar28 = fVar28 + fVar42;
												iVar8 = iVar8 + 1;
												if (fVar27 <= fVar42) {
													fVar27 = fVar42;
												}
											}
										}
										pSVar26 = this._aimB_5__18;
										iVar9 = iVar9 + 1;
									} while (pSVar26 != null);
								}
							}
						}
					}
				}
				break;
			}
			fVar27 = UnityEngine_Time.get_time();
			fVar28 = this._half_5__14;
			fVar27 = fVar27 - this._t0_5__13;
			this._t_5__22 = fVar27;
			if (fVar28 <= fVar27) {
				fVar40 = 0.0;
				if (fVar27 < fVar28 + fVar28) {
					fVar40 = this._travel_5__12;
					fVar27 = 1.0 - (fVar27 - fVar28) / fVar28;
					goto code_r0x02ad82a4;
				}
			}
			else {
				fVar40 = this._travel_5__12;
				fVar27 = fVar27 / fVar28;
		code_r0x02ad82a4:
				fVar40 = fVar27 * fVar40;
			}
			if ((this._gA_5__2 == null) || (pUVar16 = UnityEngine_Component.get_transform(this._gA_5__2), pUVar16 == null)) break;
			UVar62 = UnityEngine_Transform.get_right(pUVar16);
			fVar27 = this._t_5__22 * 3.1415927;
			fVar27 = (float)func_0x05699af0((fVar27 + fVar27) * 0.6,0x40490fdb,0x3f19999a);
			if ((this.A == null) || ((pWVar20 = this.A.left, pWVar20 == 0x0 || (pUVar16 = UnityEngine_Component.get_transform(pWVar20), pUVar16 == null)))) break;
			uVar51 = (this._fwd_5__11).x;
			uVar52 = (this._fwd_5__11).y;
			uVar53 = (this._lBase_5__9).x;
			uVar54 = (this._lBase_5__9).y;
			UVar61.z = UVar62.z * fVar27 * 0.03 + ((this._lBase_5__9).z - fVar40 * (this._fwd_5__11).z);
			UVar61.x = UVar62.x * fVar27 * 0.03 + ((float)uVar53 - (float)uVar51 * fVar40);
			UVar61.y = UVar62.y * fVar27 * 0.03 + ((float)uVar54 - (float)uVar52 * fVar40);
			UnityEngine_Transform.set_position(pUVar16,UVar61);
			if ((this.A == null) || ((pWVar20 = this.A.right, pWVar20 == 0x0 || (pUVar16 = UnityEngine_Component.get_transform(pWVar20), pUVar16 == null)))) break;
			UnityEngine_Transform.set_position(pUVar16,this._rBase_5__10);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 7;
			goto code_r0x02ad885c;
		case 8:
			pSVar22 = this.result;
			uStack_e0._0_4_ = (this._st_5__8).forwardDelay;
			uStack_e0._4_1_ = (this._st_5__8).twoHanded;
			uStack_e0._5_3_ = *(undefined3 *)&(this._st_5__8).field_0x25;
			uStack_f0._0_4_ = (this._st_5__8).aimErrMean;
			uStack_f0._4_4_ = (this._st_5__8).aimErrMax;
			uStack_e8._0_4_ = (this._st_5__8).aimJerkRms;
			uStack_e8._4_4_ = (this._st_5__8).pulledDelay;
			pWVar1 = &this._st_5__8;
			uVar44 = (this._st_5__8).statesPerSec;
			uVar45 = (this._st_5__8).maxStep;
			uVar39 = pWVar1.moveFrames;
			uVar43 = pWVar1.stallFrames;
			uVar3 = pWVar1.moveFrames;
			uVar4 = pWVar1.stallFrames;
			uVar5 = pWVar1.statesPerSec;
			this.__1__state = -1;
			SStack_100.Item1 = (float)uVar39;
			SStack_100.Item2.x = (float)uVar43;
			SStack_100.Item2.y = (float)uVar44;
			SStack_100.Item2.z = (float)uVar45;
			if (pSVar22 != null) {
				SStack_d0.Item2.z = (float)uVar45;
				SStack_d0.Item1 = (float)uVar3;
				SStack_d0.Item2.x = (float)uVar4;
				SStack_d0.Item2.y = (float)uVar5;
				uStack_c0 = uStack_f0;
				uStack_b8 = uStack_e8;
				uStack_b0 = uStack_e0;
				(*(code *)pSVar22.invoke_impl)(pSVar22.method_code,&SStack_d0,pSVar22.method);
				return false;
			}
		}
		code_r0x02ad8894:
		ThrowNullReferenceException();
		while( true ) {
			SVar57 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9 + -1,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			if (this._aimB_5__18 == null) goto code_r0x02ad8894;
			SVar58 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9 + -1,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			if (this._aimB_5__18 == null) goto code_r0x02ad8894;
			SVar59 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9 + -2,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			if (this._aimB_5__18 == null) goto code_r0x02ad8894;
			SVar60 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9 + -1,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			fVar29 = SVar60.Item2.z;
			fVar40 = SVar60.Item2.y;
			fVar28 = SVar60.Item2.x;
			if (this._aimB_5__18 == null) goto code_r0x02ad8894;
			SVar60 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			fVar41 = SVar60.Item2.z;
			fVar49 = SVar60.Item2.y;
			fVar46 = SVar60.Item2.x;
			auVar33._4_12_ = extraout_q0_00._4_12_;
			auVar33._0_4_ = SVar60.Item1;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = SQRT((fVar29 * fVar29 + fVar28 * fVar28 + fVar40 * fVar40) * (fVar41 * fVar41 + fVar46 * fVar46 + fVar49 * fVar49));
			fVar55 = 0.0;
			if (1e-15 <= fVar31) {
				fVar31 = (fVar29 * fVar41 + fVar28 * fVar46 + fVar40 * fVar49) / fVar31;
				if (fVar31 < -1.0) {
					fVar31 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auVar36._0_8_ = (double)fVar31;
				auVar36._8_8_ = 0;
				dVar32 = (double)FUN_05699c10(auVar36);
				fVar55 = (float)dVar32 * 57.29578;
			}
			if (this._aimB_5__18 == null) goto code_r0x02ad8894;
			SVar60 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9 + -2,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			fVar29 = SVar60.Item2.z;
			fVar40 = SVar60.Item2.y;
			fVar28 = SVar60.Item2.x;
			if (this._aimB_5__18 == null) goto code_r0x02ad8894;
			SVar60 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(this._aimB_5__18,iVar9 + -1,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			fVar41 = SVar60.Item2.z;
			fVar49 = SVar60.Item2.y;
			fVar46 = SVar60.Item2.x;
			auVar37._4_12_ = extraout_q0_01._4_12_;
			auVar37._0_4_ = SVar60.Item1;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = SQRT((fVar29 * fVar29 + fVar28 * fVar28 + fVar40 * fVar40) * (fVar41 * fVar41 + fVar46 * fVar46 + fVar49 * fVar49));
			fVar30 = 0.0;
			if (1e-15 <= fVar31) {
				fVar31 = (fVar29 * fVar41 + fVar28 * fVar46 + fVar40 * fVar49) / fVar31;
				if (fVar31 < -1.0) {
					fVar31 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auVar38._0_8_ = (double)fVar31;
				auVar38._8_8_ = 0;
				dVar32 = (double)FUN_05699c10(auVar38);
				fVar30 = (float)dVar32 * 57.29578;
			}
			pSVar26 = this._aimB_5__18;
			if (pSVar26 == null) goto code_r0x02ad8894;
			fVar40 = SVar56.Item1 - SVar57.Item1;
			fVar28 = SVar58.Item1 - SVar59.Item1;
			if (fVar40 <= 0.0001) {
				fVar40 = fStack_14c;
			}
			if (fVar28 <= 0.0001) {
				fVar28 = fStack_14c;
			}
			fVar28 = fVar55 / fVar40 - fVar30 / fVar28;
			fVar27 = fVar27 + fVar28 * fVar28;
			iVar8 = iVar9 + 1;
			if (pSVar26._size <= iVar9 + 1) break;
		code_r0x02ad83f4:
			iVar9 = iVar8;
			SVar56 = System_Collections_Generic_List<ValueTuple<float,_Vector3>>.get_Item(pSVar26,iVar9,  Method_System_Collections_Generic_List<ValueTuple<float,_Vector3>>_get_Item__);
			if (this._aimB_5__18 == null) goto code_r0x02ad8894;
		}
		iVar9 = iVar9 + -1;
		code_r0x02ad86bc:
		fVar28 = 0.0;
		if (iVar9 != 0) {
			fVar28 = SQRT(fVar27 / (float)iVar9);
		}
		pWVar25 = this.__8__1;
		(this._st_5__8).aimJerkRms = fVar28;
		if (pWVar25 != null) {
			fVar27 = -1.0;
			fVar28 = -1.0;
			if (0.0 <= pWVar25.tPullA) {
				fVar28 = -1.0;
				if (0.0 <= pWVar25.tPullB) {
					fVar28 = pWVar25.tPullB - pWVar25.tPullA;
				}
			}
			(this._st_5__8).pulledDelay = fVar28;
			if ((0.0 <= pWVar25.tFwdA) && (0.0 <= pWVar25.tFwdB)) {
				fVar27 = pWVar25.tFwdB - pWVar25.tFwdA;
			}
			bVar7 = this._movingB_5__20;
			(this._st_5__8).forwardDelay = fVar27;
			if (bVar7 == false) {
				(this._st_5__8).moveFrames = 0;
			}
			if ((this._gA_5__2 != null) && (this.A != null)) {
				pWVar14 = this._gA_5__2.slide;
				pWVar20 = this.A.left;
				if (pWVar14 != null) {
					Wardraft_Weapons_GunSlide.EndInteract(pWVar14,pWVar20,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
					if ((((this.A != null) && (pSVar17 = this.A.items, pSVar17 != null)) && (pIVar15 = System_Collections_Generic_Dictionary<int,_object>.get_Item(pSVar17, this.id,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Item__), pIVar15 != null)) && (this.A != null)) {
						__this_01 = pIVar15[2].monitor;
						pWVar20 = this.A.right;
						if (__this_01 != null) {
							Wardraft_Interaction_Grabbable.EndInteract(__this_01,pWVar20,UnityEngine_Vector3.zeroVector, UnityEngine_Vector3.zeroVector);
							pIVar15 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar15,0.4);
							this.__2__current = pIVar15;
							func_0x026009b8(&this.__2__current,pIVar15);
							iVar8 = 8;
							goto code_r0x02ad885c;
						}
					}
				}
			}
		}
		goto code_r0x02ad8894;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PumpNetSelfTest_<Stroke>d__43_System_Collections_IEnumerator_Reset__);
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
private sealed class PumpNetSelfTest.<Test>d__44 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1391
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PumpNetSelfTest <>4__this; // 0x20
	private PumpNetSelfTest.<>c__DisplayClass44_0 <>8__1; // 0x28
	private PumpNetSelfTest.<>c__DisplayClass44_1 <>8__2; // 0x30
	private PumpNetSelfTest.<>c__DisplayClass44_2 <>8__3; // 0x38
	private bool <oldPump>5__2; // 0x40
	private bool <oldDrive>5__3; // 0x41
	private Dictionary<string, ushort> <oldOverride>5__4; // 0x48
	private Transform <prevHead>5__5; // 0x50
	private PumpNetSelfTest.World <B>5__6; // 0x58
	[TupleElementNames(new[] { "id", "key", "display" })]
	private List.Enumerator<ValueTuple<int, string, string>> <>7__wrap6; // 0x60
	[TupleElementNames(new[] { "id", "key", "display" })]
	private ValueTuple<int, string, string> <g>5__8; // 0x88
	private List.Enumerator<PumpNetSelfTest.Support> <>7__wrap8; // 0xA0
	private PumpNetSelfTest.Support <kind>5__10; // 0xB8
	private string <diagBefore>5__11; // 0xC0
	private int <id>5__12; // 0xC8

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
		int iVar1;

		iVar1 = this.__1__state;
		if (1 < iVar1 - 4U) {
			if (iVar1 == -3) goto LAB_02ad8914;
			if (iVar1 != -4) {
				return;
			}
		}
		Wardraft_Dev_PumpNetSelfTest_<Test>d__44.<>m__Finally2(this,method);
		LAB_02ad8914:
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		undefined4 uVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_Dictionary_string__ushort__o **ppSVar5;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_00;
		System_Collections_Generic_HashSet_object__o *__this_01;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *pUVar6;
		Wardraft_Combat_DeathScreenSettings_o *__this_02;
		System_Text_StringBuilder_o *pSVar7;
		System_String_o *pSVar8;
		System_Action_PumpNetSelfTest_StrokeStats__o *pSVar9;
		System_Collections_IEnumerator_o *pSVar10;
		Wardraft_Dev_FakeItemServer_o *__this_03;
		UnityEngine_GameObject_o *__this_04;
		System_String_o *pSVar11;
		System_Object_array *pSVar12;
		Il2CppObject *pIVar13;
		long lVar14;
		Il2CppObject *pIVar15;
		undefined8 uVar16;
		Wardraft_Weapons_Gun_o *pWVar17;
		System_Collections_Generic_List_T__o *__this_05;
		Wardraft_Dev_PumpNetSelfTest___c__DisplayClass44_1_o *pWVar18;
		System_Action_float__float__string__o *pSVar19;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_06;
		Wardraft_Dev_PumpNetSelfTest_c *pWVar20;
		undefined8 uVar21;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar22;
		System_String_o *in_x3;
		MethodInfo *in_x6;
		System_ValueTuple_int__string__string__array *pSVar23;
		Wardraft_Dev_PumpNetSelfTest___c__DisplayClass44_2_o *pWVar24;
		System_Collections_Generic_List_PumpNetSelfTest_World__o *pSVar25;
		Wardraft_Dev_PumpNetSelfTest_o *__this_07;
		UnityEngine_Transform_o **ppUVar26;
		Wardraft_Dev_PumpNetSelfTest_World_o **ppWVar27;
		System_Collections_Generic_List_ValueTuple_int__string__string___o *pSVar28;
		System_Collections_Generic_Dictionary_string__ushort__o *pSVar29;
		UnityEngine_Object_o *pUVar30;
		UnityEngine_Transform_o *pUVar31;
		Wardraft_Dev_PumpNetSelfTest_World_o *pWVar32;
		UnityEngine_Transform_o *x_00;
		int index;
		Wardraft_Dev_PumpNetSelfTest_World_o *pWVar33;
		Wardraft_Weapons_GunSlide_o *pWVar34;
		Wardraft_Weapons_GunForegrip_o *x_01;
		Wardraft_Dev_PumpNetSelfTest___c__DisplayClass44_0_o *pWVar35;
		char cVar36;
		float fVar37;
		float fVar38;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o origin_00;
		undefined1 auVar39 [16];
		float fStack_1ac;
		float fStack_1a8;
		float fStack_1a4;
		float fStack_1a0;
		float fStack_19c;
		float fStack_198;
		int iStack_194;
		int iStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		float fStack_180;
		float fStack_17c;
		float fStack_178;
		float fStack_174;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_170;
		System_String_o *pSStack_168;
		System_String_o *pSStack_160;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_150;
		System_String_o *pSStack_148;
		System_String_o *pSStack_140;
		undefined1 auStack_130 [16];
		System_String_o *pSStack_120;
		System_String_o *pSStack_118;
		System_String_o *pSStack_110;
		undefined1 auStack_100 [16];
		System_String_o *pSStack_f0;
		System_String_o *pSStack_e8;
		System_String_o *pSStack_e0;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_d8;
		System_String_o *pSStack_d0;
		System_String_o *pSStack_c8;
		undefined8 uStack_c0;
		Wardraft_Dev_PumpNetSelfTest__Test_d__44_o **ppWStack_b8;
		undefined1 auStack_b0 [8];
		System_String_o *pSStack_a8;
		System_String_o *pSStack_a0;
		undefined1 auStack_90 [8];
		undefined8 uStack_88;
		System_String_o *pSStack_80;
		Wardraft_Dev_PumpNetSelfTest__Test_d__44_o *pWStack_78;

		auVar39._8_8_ = method;
		auVar39._0_8_ = this;
		pWStack_78 = this;
		uVar21 = auVar39._8_8_;
		uVar16 = auVar39._0_8_;
		ppWStack_b8 = &pWStack_78;
		auStack_90 = (undefined1  [8])0x0;
		uStack_88._0_4_ = 0;
		uStack_88._4_4_ = 0;
		pSStack_80 = 0x0;
		auStack_b0 = (undefined1  [8])0x0;
		pSStack_a8 = 0x0;
		pSStack_a0 = 0x0;
		uStack_c0 = 0;
		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_07 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar35 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_0_TypeInfo);
			System_Object.ctor(pWVar35);
			pWStack_78.__8__1 = pWVar35;
			func_0x026009b8(&pWStack_78.__8__1,pWVar35);
			if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_PumpNetSelfTest._Running_k__BackingField = true;
			__this_07.failures = 0;
			pSVar7 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar7,"=== Pump networking self-test (v65: WREN 12 pump, every gun with a slide / pump / foregrip) ===\n");
			__this_07.report = pSVar7;
			func_0x026009b8(&__this_07.report,pSVar7);
			pWStack_78._oldPump_5__2 = Wardraft_Network_Items_NetworkedGun.LegacyPumpPoint;
			pWStack_78._oldDrive_5__3 = Wardraft_Weapons_GunSlide.LegacyNetworkDrive;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
			}
			pWStack_78._oldOverride_5__4 = Wardraft_Weapons_Attachments_LoadoutStore.ProcessOverride;
			func_0x026009b8();
			pSVar29 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_ushort>_TypeInfo);
			FUN_04345c74(pSVar29,Method_System_Collections_Generic_Dictionary<string,_ushort>__ctor__);
			ppSVar5 = &Wardraft_Weapons_Attachments_LoadoutStore.ProcessOverride;
			*ppSVar5 = pSVar29;
			func_0x026009b8(ppSVar5,pSVar29);
			__this_00 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			__this_01 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(__this_01, Method_System_Collections_Generic_HashSet<string>__ctor__);
			index = 0;
			iVar4 = 100;
			do {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (!bVar3) {
		code_r0x02ad9a38:
					iVar4 = __this_07.guns._size;
					auStack_100._0_4_ = iVar4;
					pIVar13 = func_0x02600b74(int_TypeInfo,auStack_100);
					pSVar11 = System_String.Format("{0} guns with a slide / charging handle / pump / foregrip found in the item library",pIVar13);
					Wardraft_Dev_PumpNetSelfTest.Check(__this_07,7 < iVar4,pSVar11,in_x3);
					__this_03 =  func_0x02600c80(Wardraft_Dev_FakeItemServer_TypeInfo);
					Wardraft_Dev_FakeItemServer.ctor(__this_03);
					__this_07.server = __this_03;
					func_0x026009b8(&__this_07.server,__this_03);
					__this_04 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(__this_04,"__PumpNetTestHead");
					if (__this_04 != null) {
						pUVar31 = UnityEngine_GameObject.get_transform(__this_04);
						ppUVar26 = &__this_07.head;
						*ppUVar26 = pUVar31;
						func_0x026009b8(ppUVar26);
						pWStack_78._prevHead_5__5 = Wardraft_Weapons_LocalPlayerHead.Override;
						func_0x026009b8();
						Wardraft_Weapons_LocalPlayerHead.Override = *ppUVar26;
						func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
						pWVar35 = pWStack_78.__8__1;
						origin.z = 6000.0;
						origin.x = -6000.0;
						origin.y = 300.0;
						pWVar32 = Wardraft_Dev_PumpNetSelfTest.MakeWorld(__this_07,"A",1,origin,in_x3);
						if (pWVar35 != null) {
							ppWVar27 = &pWVar35.A;
							*ppWVar27 = pWVar32;
							func_0x026009b8(ppWVar27);
							origin_00.z = 6000.0;
							origin_00.x = -6100.0;
							origin_00.y = 300.0;
							pWVar32 = Wardraft_Dev_PumpNetSelfTest.MakeWorld(__this_07,"B",2,origin_00,in_x3);
							pWStack_78._B_5__6 = pWVar32;
							func_0x026009b8();
							pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar13,0.8);
							pWStack_78.__2__current = pIVar13;
							func_0x026009b8(&pWStack_78.__2__current,pIVar13);
							pWStack_78.__1__state = 1;
							return true;
						}
						ThrowNullReferenceException();
					}
					ThrowNullReferenceException();
				}
				if ((__this_00.items == null) || ((int)__this_00.items.Length <= index)) goto code_r0x02ad9a38;
				pUVar30 =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_00,index);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar30,null);
				if (bVar3) {
					x =  UnityEngine_GameObject.GetComponent<object>(pUVar30, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				}
				else {
					x = 0x0;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					pUVar6 =  UnityEngine_GameObject.GetComponent<object>(pUVar30,  Method_UnityEngine_GameObject_GetComponent<NetworkedGrabbable>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
					if (!bVar3) {
						pUVar6 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar30,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunSlide>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
						if (bVar3) {
							pUVar6 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar30,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunForegrip>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
							if (bVar3) goto code_r0x02ad9324;
						}
						pSVar11 = UnityEngine_Object.get_name(pUVar30);
						bVar3 = System_Collections_Generic_HashSet<object>.Add(__this_01,pSVar11,  Method_System_Collections_Generic_HashSet<string>_Add__);
						if (bVar3) {
							pUVar6 = x[1].monitor;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
							if (bVar3) {
								__this_02 = Wardraft_Combat_DeathScreenSettings.Get();
								pSVar11 = UnityEngine_Object.get_name(x[1].monitor);
								in_x3 = Wardraft_Combat_DeathScreenSettings.GunDisplayName(__this_02,pSVar11);
							}
							else {
								in_x3 = UnityEngine_Object.get_name(pUVar30);
							}
							pUVar30 = x[1].monitor;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar30,null);
							if (bVar3) {
								if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar29 = Wardraft_Weapons_Attachments_LoadoutStore. ProcessOverride;
								pSVar11 = UnityEngine_Object.get_name(x[1].monitor);
								if (pSVar29 == null) {
									ThrowNullReferenceException(pSVar11,pSVar11);
								}
								FUN_04346550(pSVar29,pSVar11,0, Method_System_Collections_Generic_Dictionary<string,_ushort>_set_Item__);
							}
							pSVar28 = __this_07.guns;
							pSVar11 = Wardraft_Network_Items_ItemPrefabLibrary.Key(__this_00,index);
							pSStack_d8 = 0x0;
							pSStack_d0 = 0x0;
							pSStack_c8 = 0x0;
							FUN_03ccb4a4(&pSStack_d8,iVar4,pSVar11,in_x3, Method_System_ValueTuple<int,_string,_string>__ctor__);
							pMVar22 = Method_System_Collections_Generic_List<ValueTuple<int,_string,_string>>_Add__;
							auStack_130._8_8_ = pSStack_d0;
							auStack_130._0_8_ = pSStack_d8;
							pSStack_120 = pSStack_c8;
							pSVar23 = pSVar28._items;
							pSVar28._version = pSVar28._version + 1;
							uVar1 = pSVar28._size;
							if (uVar1 < (uint)pSVar23.Length) {
								pSVar28._size = uVar1 + 1;
								pSVar23[(int)uVar1].Item3 = pSStack_c8;
								pSVar23[(int)uVar1].Item2 = pSStack_d0;
								*(System_Collections_Generic_Dictionary_TKey__TValue__o **) (pSVar23.m_Items + (int)uVar1) = pSStack_d8;
								func_0x026009b8(&pSVar23[(int)uVar1].Item2,0);
							}
							else {
								auStack_100._8_8_ = pSStack_d0;
								auStack_100._0_8_ = pSStack_d8;
								pSStack_f0 = pSStack_c8;
								FUN_0357d6e0(pSVar28,auStack_100, *(undefined8 *)(*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70));
							}
							iVar4 = iVar4 + 1;
						}
					}
				}
		code_r0x02ad9324:
				index = index + 1;
			} while( true );
		case 1:
			this.__1__state = -1;
			if (__this_07 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			if (this.__8__1 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			pWVar32 = this.__8__1.A;
			if (pWVar32 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			if (__this_07.server == null) {
				ThrowNullReferenceException(0,uVar21);
			}
			Wardraft_Dev_FakeItemServer.Join(__this_07.server,pWVar32.client);
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,0.2);
			pWStack_78.__2__current = pIVar13;
			func_0x026009b8(&pWStack_78.__2__current,pIVar13);
			iVar4 = 2;
			break;
		case 2:
			this.__1__state = -1;
			if (__this_07 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			if (this._B_5__6 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			if (__this_07.server == null) {
				ThrowNullReferenceException(0,uVar21);
			}
			Wardraft_Dev_FakeItemServer.Join(__this_07.server,this._B_5__6.client);
			pIVar13 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar13,1.0);
			pWStack_78.__2__current = pIVar13;
			func_0x026009b8(&pWStack_78.__2__current,pIVar13);
			iVar4 = 3;
			break;
		case 3:
			this.__1__state = -1;
			if (__this_07 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			if (__this_07.report == null) {
				ThrowNullReferenceException(0,uVar21);
			}
			System_Text_StringBuilder.AppendLine(__this_07.report,"1. Reliable GunState messages per second while A holds the gun with both hands (hand tremor ~1.5 mm, 2 mm pump play)");
			pSVar11 = 0x0;
			System_Text_StringBuilder.AppendLine(__this_07.report,"   gun | how it is held | BEFORE (v64) GunState msgs/s, all bytes/s | AFTER (v65) GunState msgs/s, all bytes/s");
			System_Collections_Generic_List<ValueTuple<int,_object,_object>>.GetEnumerator(auStack_130, __this_07.guns,  Method_System_Collections_Generic_List<ValueTuple<int,_string,_string>>_GetEnumerator__);
			auStack_100._8_8_ = auStack_130._8_8_;
			auStack_100._0_8_ = auStack_130._0_8_;
			pSStack_e8 = pSStack_118;
			pSStack_f0 = pSStack_120;
			pSStack_e0 = pSStack_110;
			(pWStack_78.__7__wrap6)._current.Item3 = pSStack_110;
			(pWStack_78.__7__wrap6)._index = auStack_130._8_4_;
			(pWStack_78.__7__wrap6)._version = auStack_130._12_4_;
			(pWStack_78.__7__wrap6)._list = auStack_130._0_8_;
			(pWStack_78.__7__wrap6)._current.Item2 = pSStack_118;
			*(System_String_o **)&(pWStack_78.__7__wrap6)._current = pSStack_120;
			func_0x026009b8(&pWStack_78.__7__wrap6,0);
			pWStack_78.__1__state = -3;
			while (bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<int,_object,_object>>.MoveNext( &pWStack_78.__7__wrap6,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_string,_string>>_MoveNext__), bVar3) {
				iVar4 = (pWStack_78.__7__wrap6)._current.Item1;
				uVar2 = *(undefined4 *)&(pWStack_78.__7__wrap6)._current.field_0x4;
				pSVar8 = (pWStack_78.__7__wrap6)._current.Item3;
				(pWStack_78._g_5__8).Item2 = (pWStack_78.__7__wrap6)._current.Item2;
				(pWStack_78._g_5__8).Item1 = iVar4;
				*(undefined4 *)&(pWStack_78._g_5__8).field_0x4 = uVar2;
				(pWStack_78._g_5__8).Item3 = pSVar8;
				func_0x026009b8(&(pWStack_78._g_5__8).Item2,0);
				pWVar32 = pWStack_78.__8__1.A;
				pWVar17 = Wardraft_Dev_PumpNetSelfTest_World.Gun(pWVar32,(pWStack_78._g_5__8).Item1,pSVar11);
				__this_05 =  func_0x02600c80(System_Collections_Generic_List<PumpNetSelfTest_Support>_TypeInfo);
				System_Collections_Generic_List<Int32Enum>.ctor(__this_05,  Method_System_Collections_Generic_List<PumpNetSelfTest_Support>__ctor__);
				pWVar34 = pWVar17.slide;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar34,null);
				if (bVar3) {
					cVar36 = pWVar17.slide.actsAsForegrip;
				}
				else {
					cVar36 = '\0';
				}
				x_01 = pWVar17.foregrip;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
				pMVar22 = Method_System_Collections_Generic_List<PumpNetSelfTest_Support>_Add__;
				if (bVar3) {
					pSVar12 = __this_05._items;
					__this_05._version = __this_05._version + 1;
					uVar1 = __this_05._size;
					if (uVar1 < (uint)pSVar12.Length) {
						__this_05._size = uVar1 + 1;
						*(undefined4 *)((long)pSVar12.m_Items + (long)(int)uVar1 * 4) = 0;
					}
					else {
						System_Collections_Generic_List<Int32Enum>.AddWithResize(__this_05,0, *(MethodInfo_34F5B30 **)(*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70));
					}
				}
				pWVar34 = pWVar17.slide;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar11 = 0x0;
				bVar3 = UnityEngine_Object.op_Inequality(pWVar34,null);
				pMVar22 = Method_System_Collections_Generic_List<PumpNetSelfTest_Support>_Add__;
				if (cVar36 == '\0' && bVar3) {
					pSVar12 = __this_05._items;
					__this_05._version = __this_05._version + 1;
					uVar1 = __this_05._size;
					if (uVar1 < (uint)pSVar12.Length) {
						__this_05._size = uVar1 + 1;
						*(undefined4 *)((long)pSVar12.m_Items + (long)(int)uVar1 * 4) = 1;
					}
					else {
						pSVar11 = *(System_String_o **)(*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<Int32Enum>.AddWithResize(__this_05,1,pSVar11);
					}
				}
				pMVar22 = Method_System_Collections_Generic_List<PumpNetSelfTest_Support>_Add__;
				if (cVar36 == '\0') {
				}
				else {
					pSVar12 = __this_05._items;
					__this_05._version = __this_05._version + 1;
					uVar1 = __this_05._size;
					if (uVar1 < (uint)pSVar12.Length) {
						__this_05._size = uVar1 + 1;
						*(undefined4 *)((long)pSVar12.m_Items + (long)(int)uVar1 * 4) = 2;
						__this_05._version = __this_05._version + 1;
					}
					else {
						pSVar11 = *(System_String_o **)(*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<Int32Enum>.AddWithResize(__this_05,2,pSVar11);
						pMVar22 = Method_System_Collections_Generic_List<PumpNetSelfTest_Support>_Add__;
						pSVar12 = __this_05._items;
						__this_05._version = __this_05._version + 1;
					}
					uVar1 = __this_05._size;
					if (uVar1 < (uint)pSVar12.Length) {
						__this_05._size = uVar1 + 1;
						*(undefined4 *)((long)pSVar12.m_Items + (long)(int)uVar1 * 4) = 3;
					}
					else {
						pSVar11 = *(System_String_o **)(*(long *)(*(long *)(pMVar22 + 0x20) + 0xc0) + 0x70);
						System_Collections_Generic_List<Int32Enum>.AddWithResize(__this_05,3,pSVar11);
					}
				}
				System_Collections_Generic_List<Int32Enum>.GetEnumerator(auStack_130,__this_05,  Method_System_Collections_Generic_List<PumpNetSelfTest_Support>_GetEnumerator__);
				auStack_100._8_8_ = auStack_130._8_8_;
				auStack_100._0_8_ = auStack_130._0_8_;
				pSStack_f0 = pSStack_120;
				*(System_String_o **)&(pWStack_78.__7__wrap8)._current = pSStack_120;
				(pWStack_78.__7__wrap8)._index = auStack_130._8_4_;
				(pWStack_78.__7__wrap8)._version = auStack_130._12_4_;
				(pWStack_78.__7__wrap8)._list = auStack_130._0_8_;
				func_0x026009b8(&pWStack_78.__7__wrap8,0);
				pWStack_78.__1__state = -4;
		code_r0x02adb334:
				bVar3 = System_Collections_Generic_List_Enumerator<Int32Enum>.MoveNext(&pWStack_78.__7__wrap8,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_Support>_MoveNext__);
				if (bVar3) {
					pWStack_78._kind_5__10 = (pWStack_78.__7__wrap8)._current;
					pWVar18 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_1_TypeInfo);
					System_Object.ctor(pWVar18);
					pWStack_78.__8__2 = pWVar18;
					func_0x026009b8(&pWStack_78.__8__2,pWVar18);
					pWVar18 = pWStack_78.__8__2;
					pWVar18.before = 0.0;
					pWVar18.beforeB = 0.0;
					pWVar18.after = 0.0;
					pWVar18.afterB = 0.0;
					pWVar18.how = "";
					func_0x026009b8();
					pSStack_f0 = (pWStack_78._g_5__8).Item3;
					auStack_100._8_8_ = (pWStack_78._g_5__8).Item2;
					auStack_100._0_8_ = *(undefined8 *)&pWStack_78._g_5__8;
					pWVar32 = pWStack_78.__8__1.A;
					iVar4 = pWStack_78._kind_5__10;
					pWVar18 = pWStack_78.__8__2;
					pSVar19 =  func_0x02600c80(System_Action<float,_float,_string>_TypeInfo);
					FUN_044402a4(pSVar19,pWVar18, Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_1_<Test>b__1__,0);
					pSStack_148 = auStack_100._8_8_;
					pSStack_150 = auStack_100._0_8_;
					pSStack_140 = pSStack_f0;
					pSVar10 = Wardraft_Dev_PumpNetSelfTest.SendRate(__this_07,pWVar32, &pSStack_150,iVar4,true, pSVar19,in_x6);
					pWStack_78.__2__current = pSVar10;
					func_0x026009b8();
					iVar4 = 4;
					goto code_r0x02adb630;
				}
				Wardraft_Dev_PumpNetSelfTest_<Test>d__44.<>m__Finally2(pWStack_78,method_02);
				*(undefined8 *)&(pWStack_78.__7__wrap8)._current = 0;
				(pWStack_78.__7__wrap8)._index = 0;
				(pWStack_78.__7__wrap8)._version = 0;
				(pWStack_78.__7__wrap8)._list = 0x0;
				(pWStack_78._g_5__8).Item3 = 0x0;
				(pWStack_78._g_5__8).Item2 = 0x0;
				*(undefined8 *)&pWStack_78._g_5__8 = 0;
			}
			Wardraft_Dev_PumpNetSelfTest_<Test>d__44.<>m__Finally1(pWStack_78,method_01);
			(pWStack_78.__7__wrap6)._current.Item3 = 0x0;
			(pWStack_78.__7__wrap6)._index = 0;
			(pWStack_78.__7__wrap6)._version = 0;
			(pWStack_78.__7__wrap6)._list = 0x0;
			(pWStack_78.__7__wrap6)._current.Item2 = 0x0;
			*(undefined8 *)&(pWStack_78.__7__wrap6)._current = 0;
			pWVar35 = pWStack_78.__8__1;
			pSVar28 = __this_07.guns;
			uVar16 = func_0x02600c80(System_Predicate<ValueTuple<int,_string,_string>>_TypeInfo);
			pMVar22 = 0x0;
			FUN_0391f618(uVar16,pWVar35, Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_0_<Test>b__0__);
			iVar4 = FUN_0357e150(pSVar28,uVar16, Method_System_Collections_Generic_List<ValueTuple<int,_string,_string>>_FindIndex__);
			if (-1 < iVar4) {
				pWVar24 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_2_TypeInfo);
				System_Object.ctor(pWVar24);
				pWStack_78.__8__3 = pWVar24;
				func_0x026009b8(&pWStack_78.__8__3,pWVar24);
				FUN_0357d324(auStack_100,__this_07.guns,iVar4, Method_System_Collections_Generic_List<ValueTuple<int,_string,_string>>_get_Item__);
				pWStack_78._id_5__12 = auStack_100._0_4_;
				FUN_0357d324(auStack_100,__this_07.guns,iVar4, Method_System_Collections_Generic_List<ValueTuple<int,_string,_string>>_get_Item__);
				pSVar7 = __this_07.report;
				pSVar11 = System_String.Concat("2. ",pSStack_f0,": slow pump stroke (0.8 s back, 0.8 s forward) + support hand sweeping sideways, watched by B (40 ms)");
				System_Text_StringBuilder.AppendLine(pSVar7,pSVar11);
				pWVar24 = pWStack_78.__8__3;
				(pWVar24.sb).forwardDelay = 0.0;
				(pWVar24.sb).twoHanded = false;
				*(undefined3 *)&(pWVar24.sb).field_0x25 = 0;
				(pWVar24.sb).statesPerSec = 0.0;
				(pWVar24.sb).maxStep = 0.0;
				(pWVar24.sb).moveFrames = 0;
				(pWVar24.sb).stallFrames = 0;
				(pWVar24.sb).aimJerkRms = 0.0;
				(pWVar24.sb).pulledDelay = 0.0;
				(pWVar24.sb).aimErrMean = 0.0;
				(pWVar24.sb).aimErrMax = 0.0;
				pWVar24 = pWStack_78.__8__3;
				(pWVar24.sa).forwardDelay = 0.0;
				(pWVar24.sa).twoHanded = false;
				*(undefined3 *)&(pWVar24.sa).field_0x25 = 0;
				(pWVar24.sa).aimJerkRms = 0.0;
				(pWVar24.sa).pulledDelay = 0.0;
				(pWVar24.sa).aimErrMean = 0.0;
				(pWVar24.sa).aimErrMax = 0.0;
				(pWVar24.sa).statesPerSec = 0.0;
				(pWVar24.sa).maxStep = 0.0;
				(pWVar24.sa).moveFrames = 0;
				(pWVar24.sa).stallFrames = 0;
				pWVar33 = pWStack_78._B_5__6;
				iVar4 = pWStack_78._id_5__12;
				pWVar24 = pWStack_78.__8__3;
				pWVar32 = pWStack_78.__8__1.A;
				pSVar9 =  func_0x02600c80(System_Action<PumpNetSelfTest_StrokeStats>_TypeInfo);
				FUN_0443802c(pSVar9,pWVar24, Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_2_<Test>b__3__,0);
				pSVar10 = Wardraft_Dev_PumpNetSelfTest.Stroke(__this_07,pWVar32,pWVar33,iVar4,true,pSVar9,in_x6);
				pWStack_78.__2__current = pSVar10;
				func_0x026009b8();
				iVar4 = 6;
				break;
			}
			Wardraft_Dev_PumpNetSelfTest.Check(__this_07,false,"no pump gun (WREN 12) found",pMVar22);
			goto code_r0x02adb654;
		case 4:
			this.__1__state = -4;
			if (__this_07 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			this._diagBefore_5__11 = __this_07.lastDiag;
			func_0x026009b8(&this._diagBefore_5__11);
			pSStack_f0 = (pWStack_78._g_5__8).Item3;
			auStack_100._8_8_ = (pWStack_78._g_5__8).Item2;
			auStack_100._0_8_ = *(undefined8 *)&pWStack_78._g_5__8;
			pWVar32 = pWStack_78.__8__1.A;
			iVar4 = pWStack_78._kind_5__10;
			pWVar18 = pWStack_78.__8__2;
			pSVar19 =  func_0x02600c80(System_Action<float,_float,_string>_TypeInfo);
			FUN_044402a4(pSVar19,pWVar18, Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_1_<Test>b__2__,0);
			pSStack_168 = auStack_100._8_8_;
			pSStack_170 = auStack_100._0_8_;
			pSStack_160 = pSStack_f0;
			pSVar10 = Wardraft_Dev_PumpNetSelfTest.SendRate(__this_07,pWVar32,&pSStack_170, iVar4,false,pSVar19,in_x6);
			pWStack_78.__2__current = pSVar10;
			func_0x026009b8();
			iVar4 = 5;
			break;
		case 5:
			this.__1__state = -4;
			if (__this_07 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			pSVar7 = __this_07.report;
			pSVar12 = func_0x02600adc(object___TypeInfo,6);
			pSVar11 = (pWStack_78._g_5__8).Item3;
			if ((pSVar11 != null) && (lVar14 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[0] = pSVar11;
			func_0x026009b8(pSVar12.m_Items,pSVar11);
			iVar4 = pWStack_78._kind_5__10;
			pMVar22 = extraout_x1;
			if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_00;
			}
			pSVar11 = Wardraft_Dev_PumpNetSelfTest.Label(iVar4,pMVar22);
			if ((pSVar11 != null) && (lVar14 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[1] = pSVar11;
			func_0x026009b8(pSVar12.m_Items + 1,pSVar11);
			auStack_100._0_4_ = pWStack_78.__8__2.before;
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_100);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[2] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 2,pIVar13);
			auStack_130._0_4_ = pWStack_78.__8__2.beforeB;
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_130);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[3] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 3,pIVar13);
			pSStack_d8 =  CONCAT44(pSStack_d8._4_4_,pWStack_78.__8__2.after);
			pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_d8);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[4] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 4,pIVar13);
			fStack_174 = pWStack_78.__8__2.afterB;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_174);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[5] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 5,pIVar13);
			pSVar11 = System_String.Format("   {0} | {1} | {2:F1}, {3:F0} | {4:F1}, {5:F0}",pSVar12);
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar11);
			pMVar22 = 0x0;
			pSVar11 = System_String.Concat("v64: ",pWStack_78._diagBefore_5__11);
			Wardraft_Dev_PumpNetSelfTest.Note(__this_07,pSVar11,pMVar22);
			fVar37 = pWStack_78.__8__2.after;
			pSVar12 = func_0x02600adc(object___TypeInfo,4);
			pSVar11 = (pWStack_78._g_5__8).Item3;
			if ((pSVar11 != null) && (lVar14 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[0] = pSVar11;
			func_0x026009b8(pSVar12.m_Items,pSVar11);
			pSVar11 = Wardraft_Dev_PumpNetSelfTest.Label(pWStack_78._kind_5__10,method_00);
			if ((pSVar11 != null) && (lVar14 = func_0x02600b70(pSVar11,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[1] = pSVar11;
			func_0x026009b8(pSVar12.m_Items + 1,pSVar11);
			fStack_178 = pWStack_78.__8__2.after;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_178);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[2] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 2,pIVar13);
			if (pWStack_78.__8__2 != null) {
				fStack_17c = pWStack_78.__8__2.before;
				pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_17c);
				if (3 < (uint)pSVar12.Length) {
					pSVar12[3] = pIVar13;
					func_0x026009b8(pSVar12.m_Items + 3,pIVar13);
					pSVar11 = System_String.Format("{0}, {1} with a hand tremor: {2:F1} reliable GunState / s (<= 1; v64: {3:F1})",pSVar12);
					Wardraft_Dev_PumpNetSelfTest.Check(__this_07,fVar37 <= 1.0,pSVar11,in_x3);
					pWStack_78.__8__2 = 0x0;
					func_0x026009b8(&pWStack_78.__8__2,0);
					pWStack_78._diagBefore_5__11 = 0x0;
					func_0x026009b8(&pWStack_78._diagBefore_5__11,0);
					goto code_r0x02adb334;
				}
				ThrowIndexOutOfRangeException();
			}
			ThrowNullReferenceException();
		case 6:
			this.__1__state = -1;
			if (this.__8__1 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			pWVar32 = this.__8__1.A;
			pWVar33 = this._B_5__6;
			iVar4 = this._id_5__12;
			pWVar24 = this.__8__3;
			pSVar9 =  func_0x02600c80(System_Action<PumpNetSelfTest_StrokeStats>_TypeInfo);
			FUN_0443802c(pSVar9,pWVar24, Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass44_2_<Test>b__4__,0);
			pSVar10 = Wardraft_Dev_PumpNetSelfTest.Stroke(__this_07,pWVar32,pWVar33,iVar4,false,pSVar9,in_x6);
			pWStack_78.__2__current = pSVar10;
			func_0x026009b8();
			iVar4 = 7;
			break;
		case 7:
			this.__1__state = -1;
			pSVar11 = "trace (t: A/B): ";
			if (__this_07 == null) {
				ThrowNullReferenceException(uVar16,uVar21);
			}
			pSVar7 = __this_07.trace;
			if (pSVar7 == null) {
				pSVar8 = 0x0;
			}
			else {
				pSVar8 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
			}
			pMVar22 = 0x0;
			pSVar11 = System_String.Concat(pSVar11,pSVar8);
			Wardraft_Dev_PumpNetSelfTest.Note(__this_07,pSVar11,pMVar22);
			pSVar7 = __this_07.report;
			pSVar12 = func_0x02600adc(object___TypeInfo,9);
			auStack_100._0_4_ = (pWStack_78.__8__3.sb).statesPerSec;
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_100);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[0] = pIVar13;
			func_0x026009b8(pSVar12.m_Items,pIVar13);
			auStack_130._0_4_ = (pWStack_78.__8__3.sb).stallFrames;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_130);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[1] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 1,pIVar13);
			pSStack_d8 =  CONCAT44(pSStack_d8._4_4_,(pWStack_78.__8__3.sb).moveFrames);
			pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_d8);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[2] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 2,pIVar13);
			fStack_174 = (pWStack_78.__8__3.sb).maxStep * 100.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_174);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[3] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 3,pIVar13);
			fStack_178 = (pWStack_78.__8__3.sb).aimErrMean;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_178);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[4] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 4,pIVar13);
			fStack_17c = (pWStack_78.__8__3.sb).aimErrMax;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_17c);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[5] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 5,pIVar13);
			fStack_180 = (pWStack_78.__8__3.sb).aimJerkRms;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_180);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[6] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 6,pIVar13);
			fStack_184 = (pWStack_78.__8__3.sb).pulledDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_184);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[7] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 7,pIVar13);
			fStack_188 = (pWStack_78.__8__3.sb).forwardDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_188);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[8] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 8,pIVar13);
			pSVar11 = System_String.Format("   BEFORE: A sends {0:F1} GunState/s; B's pump still on {1}/{2} moving frames, biggest step {3:F1}% of travel; aim vs A {4:F2} deg mean / {5:F2} max, aim jerk {6:F0}; pump sounds on B +{7:F0} / +{8:F0} ms",pSVar12);
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar11);
			pSVar7 = __this_07.report;
			pSVar12 = func_0x02600adc(object___TypeInfo,9);
			fStack_18c = (pWStack_78.__8__3.sa).statesPerSec;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_18c);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[0] = pIVar13;
			func_0x026009b8(pSVar12.m_Items,pIVar13);
			iStack_190 = (pWStack_78.__8__3.sa).stallFrames;
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_190);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[1] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 1,pIVar13);
			iStack_194 = (pWStack_78.__8__3.sa).moveFrames;
			pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_194);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[2] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 2,pIVar13);
			fStack_198 = (pWStack_78.__8__3.sa).maxStep * 100.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_198);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[3] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 3,pIVar13);
			fStack_19c = (pWStack_78.__8__3.sa).aimErrMean;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_19c);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[4] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 4,pIVar13);
			fStack_1a0 = (pWStack_78.__8__3.sa).aimErrMax;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_1a0);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[5] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 5,pIVar13);
			fStack_1a4 = (pWStack_78.__8__3.sa).aimJerkRms;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_1a4);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[6] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 6,pIVar13);
			fStack_1a8 = (pWStack_78.__8__3.sa).pulledDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_1a8);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[7] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 7,pIVar13);
			fStack_1ac = (pWStack_78.__8__3.sa).forwardDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_1ac);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[8] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 8,pIVar13);
			pSVar11 = System_String.Format("   AFTER:  A sends {0:F1} GunState/s; B's pump still on {1}/{2} moving frames, biggest step {3:F1}% of travel; aim vs A {4:F2} deg mean / {5:F2} max, aim jerk {6:F0}; pump sounds on B +{7:F0} / +{8:F0} ms",pSVar12);
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar11);
			Wardraft_Dev_PumpNetSelfTest.Check(__this_07,(pWStack_78.__8__3.sa).twoHanded,"B: A's pump hand counts as the support hand (two-handed aim)", in_x3);
			pWVar24 = pWStack_78.__8__3;
			fVar37 = (pWVar24.sa).statesPerSec;
			if (fVar37 <= 4.0) {
				bVar3 = fVar37 < (pWVar24.sb).statesPerSec * 0.25;
			}
			else {
				bVar3 = false;
			}
			auStack_100._0_4_ = fVar37;
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_100);
			auStack_130._0_4_ = (pWStack_78.__8__3.sb).statesPerSec;
			pIVar15 = func_0x02600b74(float_TypeInfo,auStack_130);
			pMVar22 = 0x0;
			pSVar11 = System_String.Format("pumping sends {0:F1} reliable GunState / s (only the real changes: shell out / in, chamber; v64: {1:F1})",pIVar13,pIVar15);
			Wardraft_Dev_PumpNetSelfTest.Check(__this_07,bVar3,pSVar11,pMVar22);
			pWVar24 = pWStack_78.__8__3;
			uVar1 = (pWVar24.sa).moveFrames;
			if ((int)uVar1 < 0xb) {
				bVar3 = false;
			}
			else {
				bVar3 = (pWVar24.sa).stallFrames <= (int)(uVar1 / 10);
			}
			pSVar12 = func_0x02600adc(object___TypeInfo,4);
			auStack_100._0_4_ = (pWStack_78.__8__3.sa).stallFrames;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_100);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[0] = pIVar13;
			func_0x026009b8(pSVar12.m_Items,pIVar13);
			auStack_130._0_4_ = (pWStack_78.__8__3.sa).moveFrames;
			pIVar13 = func_0x02600b74(int_TypeInfo,auStack_130);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[1] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 1,pIVar13);
			pSStack_d8 =  CONCAT44(pSStack_d8._4_4_,(pWStack_78.__8__3.sb).stallFrames);
			pIVar13 = func_0x02600b74(int_TypeInfo,&pSStack_d8);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[2] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 2,pIVar13);
			fStack_174 = (float)(pWStack_78.__8__3.sb).moveFrames;
			pIVar13 = func_0x02600b74(int_TypeInfo,&fStack_174);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[3] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 3,pIVar13);
			pSVar11 = System_String.Format("B's pump moves smoothly: still on {0} of {1} frames while A pumps (v64: {2} of {3})",pSVar12);
			Wardraft_Dev_PumpNetSelfTest.Check(__this_07,bVar3,pSVar11,pMVar22);
			pWVar24 = pWStack_78.__8__3;
			fVar37 = (pWVar24.sa).aimErrMean;
			if (1.0 <= fVar37) {
				bVar3 = false;
			}
			else {
				bVar3 = fVar37 <= (pWVar24.sb).aimErrMean + 0.1;
			}
			auStack_100._0_4_ = fVar37;
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_100);
			auStack_130._0_4_ = (pWStack_78.__8__3.sb).aimErrMean;
			pIVar15 = func_0x02600b74(float_TypeInfo,auStack_130);
			pMVar22 = 0x0;
			pSVar11 = System_String.Format("B's two-handed aim follows A's: {0:F2} deg mean (v64 {1:F2})",pIVar13,pIVar15);
			Wardraft_Dev_PumpNetSelfTest.Check(__this_07,bVar3,pSVar11,pMVar22);
			pWVar24 = pWStack_78.__8__3;
			fVar37 = (pWVar24.sa).aimJerkRms;
			fVar38 = (pWVar24.sb).aimJerkRms;
			pSStack_d8 =  CONCAT44(pSStack_d8._4_4_,fVar37);
			pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_d8);
			fStack_174 = (pWStack_78.__8__3.sb).aimJerkRms;
			pIVar15 = func_0x02600b74(float_TypeInfo,&fStack_174);
			pMVar22 = 0x0;
			pSVar11 = System_String.Format("B's aim is not jerkier than v64 ({0:F0} vs {1:F0})",pIVar13,pIVar15);
			Wardraft_Dev_PumpNetSelfTest.Check(__this_07,fVar37 <= fVar38 * 1.1 + 5.0,pSVar11,pMVar22);
			pWVar24 = pWStack_78.__8__3;
			fVar37 = (pWVar24.sa).pulledDelay;
			if (0.0 <= fVar37) {
				fVar38 = __this_07.server.OneWayLatency + 0.12;
				if (fVar38 <= fVar37) goto code_r0x02ada740;
				fVar37 = (pWVar24.sa).forwardDelay;
				if (0.0 <= fVar37) {
					bVar3 = fVar37 < fVar38;
				}
				else {
					bVar3 = false;
				}
			}
			else {
		code_r0x02ada740:
				bVar3 = false;
			}
			pSVar12 = func_0x02600adc(object___TypeInfo,5);
			auStack_100._0_4_ = (pWStack_78.__8__3.sa).pulledDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_100);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[0] = pIVar13;
			func_0x026009b8(pSVar12.m_Items,pIVar13);
			auStack_130._0_4_ = (pWStack_78.__8__3.sa).forwardDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,auStack_130);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[1] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 1,pIVar13);
			pSStack_d8 =  CONCAT44(pSStack_d8._4_4_,__this_07.server.OneWayLatency * 1000.0);
			pIVar13 = func_0x02600b74(float_TypeInfo,&pSStack_d8);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[2] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 2,pIVar13);
			fStack_174 = (pWStack_78.__8__3.sb).pulledDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_174);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[3] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 3,pIVar13);
			fStack_178 = (pWStack_78.__8__3.sb).forwardDelay * 1000.0;
			pIVar13 = func_0x02600b74(float_TypeInfo,&fStack_178);
			if ((pIVar13 != null) && (lVar14 = func_0x02600b70(pIVar13,(((pSVar12.obj).klass)._1).element_class), lVar14 == 0))
			{
				uVar16 = func_0x02600cac();
				FUN_02600b5c(uVar16,0);
			}
			pSVar12[4] = pIVar13;
			func_0x026009b8(pSVar12.m_Items + 4,pIVar13);
			pSVar11 = System_String.Format("pump sounds on B on time: back +{0:F0} ms, forward +{1:F0} ms (latency {2:F0} ms; v64 +{3:F0} / +{4:F0})",pSVar12);
			Wardraft_Dev_PumpNetSelfTest.Check(__this_07,bVar3,pSVar11,pMVar22);
			pWStack_78.__8__3 = 0x0;
			func_0x026009b8(&pWStack_78.__8__3,0);
		code_r0x02adb654:
			Wardraft_Network_Items_NetworkedGun.LegacyPumpPoint = pWStack_78._oldPump_5__2;
			Wardraft_Weapons_GunSlide.LegacyNetworkDrive = pWStack_78._oldDrive_5__3;
			pSVar29 = pWStack_78._oldOverride_5__4;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar5 = &Wardraft_Weapons_Attachments_LoadoutStore.ProcessOverride;
			*ppSVar5 = pSVar29;
			func_0x026009b8(ppSVar5,pSVar29);
			System_Collections_Generic_List<object>.GetEnumerator(auStack_100, __this_07.worlds,  Method_System_Collections_Generic_List<PumpNetSelfTest_World>_GetEnumerator__);
			uStack_88 = auStack_100._8_8_;
			auStack_90 = (undefined1  [8])auStack_100._0_8_;
			pSStack_80 = pSStack_f0;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_MoveNext__), pSVar11 = pSStack_80, bVar3) {
				pUVar30 = pSStack_80[2].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar30,null);
				if (bVar3) {
					pUVar30 =  UnityEngine_Component.get_gameObject(pSVar11[2].monitor);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar30);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_Dispose__);
			System_Collections_Generic_List<object>.GetEnumerator(auStack_100, __this_07.worlds,  Method_System_Collections_Generic_List<PumpNetSelfTest_World>_GetEnumerator__);
			uStack_88 = auStack_100._8_8_;
			auStack_90 = (undefined1  [8])auStack_100._0_8_;
			pSStack_80 = pSStack_f0;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_MoveNext__), bVar3) {
				__this_06 = System_Collections_Generic_Dictionary<int,_object>.get_Values(pSStack_80[3].monitor,  Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_get_Values__);
				if (__this_06 == null)
				{
					ThrowNullReferenceException();
				}
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(auStack_100,__this_06,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedGrabbable>_GetEnumerator__);
				pSStack_a8 = auStack_100._8_8_;
				auStack_b0 = (undefined1  [8])auStack_100._0_8_;
				pSStack_a0 = pSStack_f0;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(auStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_MoveNext__), pSVar11 = pSStack_a0, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pSVar11,null);
					if (bVar3) {
						pUVar30 =  UnityEngine_Component.get_gameObject(pSVar11);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pUVar30);
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(auStack_b0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedGrabbable>_Dispose__);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_Dispose__);
			pSVar25 = __this_07.worlds;
			iVar4 = pSVar25._size;
			pSVar25._size = 0;
			pSVar25._version = pSVar25._version + 1;
			if (0 < iVar4) {
				System_Array.Clear(pSVar25._items,0,iVar4);
			}
			__this_07.server = 0x0;
			func_0x026009b8(&__this_07.server,0);
			pUVar31 = __this_07.head;
			x_00 = Wardraft_Weapons_LocalPlayerHead.Override;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x_00,pUVar31);
			if (bVar3) {
				Wardraft_Weapons_LocalPlayerHead.Override = pWStack_78._prevHead_5__5;
				func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
			}
			pUVar31 = __this_07.head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar31,null);
			if (bVar3) {
				pUVar30 =  UnityEngine_Component.get_gameObject(__this_07.head);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar30);
			}
			pSVar7 = __this_07.report;
			pSVar11 = "ALL PASSED";
			if (__this_07.failures != 0) {
				auStack_100._0_4_ = __this_07.failures;
				pIVar13 = func_0x02600b74(int_TypeInfo,auStack_100);
				pSVar11 = System_String.Format("{0} FAILED",pIVar13);
			}
			if (pSVar7 != null) {
				System_Text_StringBuilder.AppendLine(pSVar7,pSVar11);
				pSVar7 = __this_07.report;
				if (pSVar7 != null) {
					pSVar11 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_PumpNetSelfTest._LastReport_k__BackingField = pSVar11;
					func_0x026009b8(Wardraft_Dev_PumpNetSelfTest_TypeInfo.static_fields,pSVar11);
					iVar4 = __this_07.failures;
					if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar20 = Wardraft_Dev_PumpNetSelfTest_TypeInfo;
					Wardraft_Dev_PumpNetSelfTest._Failures_k__BackingField = iVar4;
					if ((pWVar20._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar20 = Wardraft_Dev_PumpNetSelfTest_TypeInfo;
					}
					pSVar11 = pWVar20.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar11);
					if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo);
					}
					Wardraft_Dev_PumpNetSelfTest._Running_k__BackingField = false;
					return false;
				}
				ThrowNullReferenceException();
			}
			ThrowNullReferenceException();
		}
		code_r0x02adb630:
		pWStack_78.__1__state = iVar4;
		return true;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
	}

	private void <>m__Finally2()
	{
		this.__1__state = -3;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PumpNetSelfTest_<Test>d__44_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class PumpNetSelfTest : MonoBehaviour // TypeDefIndex: 1392
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private static readonly FieldInfo HandNodeField; // 0x10
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private readonly List<PumpNetSelfTest.World> worlds; // 0x30
	[TupleElementNames(new[] { "viewer", "actor", "left" })]
	private readonly Dictionary<ValueTuple<PumpNetSelfTest.World, int, bool>, Transform> proxies; // 0x38
	private FakeItemServer server; // 0x40
	private Transform head; // 0x48
	[TupleElementNames(new[] { "id", "key", "display" })]
	private readonly List<ValueTuple<int, string, string>> guns; // 0x50
	[TupleElementNames(new[] { "at", "actor", "r", "rq", "l", "lq" })]
	private readonly Queue<ValueTuple<float, int, Vector3, Quaternion, Vector3, Quaternion>> handTrail; // 0x58
	private string lastDiag; // 0x60
	private Vector3 pMin; // 0x68
	private Vector3 pMax; // 0x74
	private float oMin; // 0x80
	private float oMax; // 0x84
	private readonly StringBuilder trace; // 0x88

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PumpNetSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_PumpNetSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PumpNetSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_PumpNetSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PumpNetSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PumpNetSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PumpNetSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PumpNetSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_PumpNetSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_PumpNetSelfTest.Test(this,method);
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
		Wardraft_Dev_PumpNetSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PumpNetSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_PumpNetSelfTest_TypeInfo.static_fields;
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

	private void Note(string what)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_PumpNetSelfTest_StaticFields *pWVar5;
		System_Text_StringBuilder_o *pSVar6;

		pSVar6 = this.report;
		pSVar4 = System_String.Concat("        ",what);
		if (pSVar6 != null) {
			System_Text_StringBuilder.AppendLine(pSVar6,pSVar4);
			pSVar6 = this.report;
			if (pSVar6 != null) {
				pSVar4 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PumpNetSelfTest._LastReport_k__BackingField = pSVar4;
				pWVar5 = Wardraft_Dev_PumpNetSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private PumpNetSelfTest.World MakeWorld(string name, int actor, Vector3 origin)
	{
		uint uVar1;
		UnityEngine_Quaternion_o rotation;
		int key;
		bool bVar2;
		int index;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		Wardraft_Dev_FakeItemServer_Client_o *pWVar8;
		Wardraft_Network_Items_ItemNetwork_o *pWVar9;
		System_Func_T1__T2__TResult__o *__this_00;
		Wardraft_Network_Items_ItemPrefabLibrary_o *__this_01;
		UnityEngine_Object_o *__this_02;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		System_Collections_Generic_Dictionary_int__object__o *__this_03;
		System_Collections_Generic_List_PumpNetSelfTest_World__o *__this_04;
		MethodInfo *pMVar10;
		Wardraft_Dev_PumpNetSelfTest_World_array *pWVar11;
		void **ppvVar12;
		long lVar13;
		void *pvVar14;
		undefined8 *puVar15;
		Wardraft_Dev_PumpNetSelfTest_World_o *pWVar16;
		Wardraft_Network_Items_IItemTransport_o *transport;
		Il2CppObject *arg0;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o position;
		undefined1 auVar20 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_f8;
		System_String_o *pSStack_e0;
		undefined8 uStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		System_String_o *pSStack_b8;
		undefined8 uStack_b0;

		uStack_b0 = 0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._list = 0x0;
		pSStack_b8 = 0x0;
		SStack_d0._current = 0x0;
		pIVar3 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass24_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 != null) {
			pIVar3[1].klass = this;
			func_0x026009b8(pIVar3 + 1,this);
			auVar20 = func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_World_TypeInfo);
			pWVar16 = auVar20._0_8_;
			Wardraft_Dev_PumpNetSelfTest_World.ctor(pWVar16,auVar20._8_8_);
			if (pWVar16 != null) {
				pWVar16.name = name;
				func_0x026009b8(&pWVar16.name,name);
				(pWVar16.origin).x = origin.x;
				(pWVar16.origin).y = origin.y;
				(pWVar16.origin).z = origin.z;
				ppvVar12 = &pIVar3[1].monitor;
				*ppvVar12 = pWVar16;
				func_0x026009b8(ppvVar12,pWVar16);
				pvVar14 = *ppvVar12;
				pSVar4 = System_String.Concat("__PumpNetTest_",name);
				pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar5,pSVar4);
				if ((pUVar5 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUVar5), pvVar14 != (void *)0x0)) {
					puVar15 = (undefined8 *)((long)pvVar14 + 0x38);
					*puVar15 = pUVar6;
					func_0x026009b8(puVar15,pUVar6);
					if ((*ppvVar12 != (void *)0x0) && (pUVar6 = *(UnityEngine_Transform_o **)((long)*ppvVar12 + 0x38), pUVar6 != null)) {
						UnityEngine_Transform.set_position(pUVar6,origin);
						pUVar5 = UnityEngine_GameObject.CreatePrimitive(3);
						if (pUVar5 != null) {
							pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
							if ((*ppvVar12 != (void *)0x0) && (pUVar6 != null)) {
								pMVar10 = 0x0;
								UnityEngine_Transform.SetParent(pUVar6,*(UnityEngine_Transform_o **)((long)*ppvVar12 + 0x38),false);
								pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
								if (pUVar6 != null) {
									UnityEngine_Transform.set_localPosition(pUVar6,(UnityEngine_Vector3_o)ZEXT812(0xbf00000000000000));
									pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
									if (pUVar6 != null) {
										value.z = 20.0;
										value.x = 40.0;
										value.y = 1.0;
										UnityEngine_Transform.set_localScale(pUVar6,value);
										pWVar16 = *ppvVar12;
										if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar7 = Wardraft_Dev_PumpNetSelfTest.FakeHand(pWVar16,"RightHand",5, (UnityEngine_Vector3_o)ZEXT812(0x3f99999a3e99999a),pMVar10);
										if (pWVar16 != null) {
											pWVar16.right = pWVar7;
											func_0x026009b8(&pWVar16.right,pWVar7);
											pWVar16 = *ppvVar12;
											pWVar7 = Wardraft_Dev_PumpNetSelfTest.FakeHand(pWVar16,"LeftHand",4, (UnityEngine_Vector3_o)ZEXT812(0x3f99999abe99999a),pMVar10);
											if (pWVar16 != null) {
												pWVar16.left = pWVar7;
												func_0x026009b8(&pWVar16.left,pWVar7);
												if (this.server != null) {
													pvVar14 = *ppvVar12;
													pWVar8 = Wardraft_Dev_FakeItemServer.AddClient(this.server,actor);
													if (pvVar14 != (void *)0x0) {
														puVar15 = (undefined8 *)((long)pvVar14 + 0x18);
														*puVar15 = pWVar8;
														func_0x026009b8(puVar15,pWVar8);
														pvVar14 = *ppvVar12;
														if ((pvVar14 != (void *)0x0) && (transport = *(Wardraft_Network_Items_IItemTransport_o **) ((long)pvVar14 + 0x18), transport != null)) {
															*(undefined4 *)&transport[2].monitor = 0x41a00000;
															pSVar4 = System_String.Concat("PumpNet-",name);
															pWVar9 =  func_0x02600c80(Wardraft_Network_Items_ItemNetwork_TypeInfo);
															Wardraft_Network_Items_ItemNetwork.ctor(pWVar9,transport,pSVar4);
															if (pWVar9 != null) {
																(pWVar9._WorldOrigin_k__BackingField).x = origin.x;
																(pWVar9._WorldOrigin_k__BackingField).y = origin.y;
																(pWVar9._WorldOrigin_k__BackingField).z = origin.z;
																*(undefined8 *)((long)pvVar14 + 0x20) = pWVar9;
																func_0x026009b8((undefined8 *)((long)pvVar14 + 0x20),pWVar9);
																pvVar14 = *ppvVar12;
																if ((pvVar14 != (void *)0x0) && (*(long *)((long)pvVar14 + 0x18) != 0)) {
																	*(undefined8 *)(*(long *)((long)pvVar14 + 0x18) + 0x20) = *(undefined8 *)((long)pvVar14 + 0x20);
																	func_0x026009b8();
																	if (*ppvVar12 != (void *)0x0) {
																		lVar13 = *(long *)((long)*ppvVar12 + 0x18);
																		__this_00 =  func_0x02600c80(System_Func<int,_bool,_Transform>_TypeInfo);
																		System_Func<int,_bool,_object>.ctor(__this_00,pIVar3, (longlong) Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass24_0_<MakeWorld>b__0__,null);
																		if (lVar13 != 0) {
																			puVar15 = (undefined8 *)(lVar13 + 0x30);
																			*puVar15 = __this_00;
																			func_0x026009b8(puVar15,__this_00);
																			__this_01 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
																			if (this.guns != null) {
																				System_Collections_Generic_List<ValueTuple<int,_object,_object>>.GetEnumerator(&SStack_f8,  this.guns,  Method_System_Collections_Generic_List<ValueTuple<int,_string,_string>>_GetEnumerator__);
																				SStack_d0._list =  CONCAT44(SStack_f8._list._4_4_,(int)SStack_f8._list);
																				SStack_d0._index = SStack_f8._index;
																				SStack_d0._version = SStack_f8._version;
																				pSStack_b8 = pSStack_e0;
																				SStack_d0._current = SStack_f8._current;
																				uStack_b0 = uStack_d8;
																				while( true ) {
																					bVar2 = System_Collections_Generic_List_Enumerator<ValueTuple<int,_object,_object>>.MoveNext(&SStack_d0, 

																										Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_string,_string>>_MoveNext__);
																					pSVar4 = pSStack_b8;
																					if (!bVar2) break;
																					key = (int)SStack_d0._current;
																					index = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(__this_01,pSStack_b8);
																					pUVar5 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(__this_01,index);
																					pvVar14 = *ppvVar12;
																					fVar19 = *(float *)((long)pvVar14 + 0x28);
																					fVar18 = *(float *)((long)pvVar14 + 0x2c);
																					fVar17 = *(float *)((long)pvVar14 + 0x30);
																					rotation = UnityEngine_Quaternion. identityQuaternion;
																					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																						func_0x02600b6c();
																					}
																					position.y = fVar18 + 0.1;
																					position.x = (float)(key + -100) + (float)(key + -100) + -12.0 + fVar19;
																					position.z = fVar17 + 2.0;
																					__this_02 =  UnityEngine_Object.Instantiate<object>(pUVar5,position, rotation,

																										Method_UnityEngine_Object_Instantiate<GameObject>__);
																					arg0 = *(Il2CppObject **)((long)*ppvVar12 + 0x10);
																					SStack_f8._list._0_4_ = key;
																					pIVar3 =  func_0x02600b74(int_TypeInfo,&SStack_f8);
																					pSVar4 = System_String.Format("{0}_{1}_{2}",arg0, pSVar4,pIVar3);
																					UnityEngine_Object.set_name(__this_02,pSVar4);
																					item =  UnityEngine_GameObject.GetComponent<object>(__this_02, 

																										Method_UnityEngine_GameObject_GetComponent<NetworkedGrabbable>__);
																					item.itemId = key;
																					pWVar9 = *(Wardraft_Network_Items_ItemNetwork_o **) ((long)*ppvVar12 + 0x20);
																					Wardraft_Network_Items_ItemNetwork.Register(pWVar9,item);
																					__this_03 = *(System_Collections_Generic_Dictionary_int__object__o **)((long)*ppvVar12 + 0x50);
																					System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_03,key,item, 

																										Method_System_Collections_Generic_Dictionary<int,_NetworkedGrabbable>_set_Item__);
																				}
																				System_Collections_Generic_List_Enumerator<ValueTuple<int,_object,_object>>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<int,_string,_string>>_Dispose__);
																				pMVar10 = Method_System_Collections_Generic_List<PumpNetSelfTest_World>_Add__;
																				__this_04 = this.worlds;
																				if (__this_04 != null) {
																					pWVar16 = *ppvVar12;
																					pWVar11 = __this_04._items;
																					__this_04._version = __this_04._version + 1;
																					if (pWVar11 != null) {
																						uVar1 = __this_04._size;
																						if (uVar1 < (uint)pWVar11.Length) {
																							__this_04._size = uVar1 + 1;
																							pWVar11[(int)uVar1] = pWVar16;
																							func_0x026009b8(pWVar11.m_Items + (int)uVar1);
																						}
																						else {
																							System_Collections_Generic_List<object>.AddWithResize( __this_04,pWVar16, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
																						}
																						return *ppvVar12;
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

	private static HandGrabber FakeHand(PumpNetSelfTest.World w, string name, XRNode node, Vector3 local)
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
				if ((Wardraft_Dev_PumpNetSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PumpNetSelfTest_TypeInfo);
				}
				__this_01 = Wardraft_Dev_PumpNetSelfTest.HandNodeField;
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

	private Transform Proxy(PumpNetSelfTest.World viewer, int actor, bool left)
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
		System_Collections_Generic_List_PumpNetSelfTest_World__o *__this_02;
		undefined4 uStack_64;
		System_ValueTuple_object__int__bool__o SStack_60;
		UnityEngine_Transform_o *pUStack_48;

		SStack_60.Item1 = 0x0;
		SStack_60.Item2 = 0;
		SStack_60.Item3 = false;
		SStack_60._13_3_ = 0;
		pUStack_48 = 0x0;
		pIVar3 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass26_0_TypeInfo);
		System_Object.ctor(pIVar3);
		if (pIVar3 == null) goto LAB_02ad47a8;
		*(int *)&pIVar3[1].klass = actor;
		System_ValueTuple<object,_int,_bool>.ctor(&SStack_60,viewer,actor,left,  Method_System_ValueTuple<PumpNetSelfTest_World,_int,_bool>__ctor__);
		if (this.proxies == null) goto LAB_02ad47a8;
		key.Item2 = SStack_60.Item2;
		key.Item3 = SStack_60.Item3;
		key._13_3_ = SStack_60._13_3_;
		key.Item1 = SStack_60.Item1;
		bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.TryGetValue(this.proxies,key, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_TryGetValue__);
		pUVar4 = pUStack_48;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) goto LAB_02ad465c;
		}
		else {
		LAB_02ad465c:
			uStack_64 = *(undefined4 *)&pIVar3[1].klass;
			arg0 = func_0x02600b74(int_TypeInfo,&uStack_64);
			ppSVar1 = &"L";
			if (!left) {
				ppSVar1 = &"R";
			}
			name = System_String.Format("Proxy_{0}_{1}",arg0,*ppSVar1);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,name);
			if (((__this_00 == null) || (pUStack_48 = UnityEngine_GameObject.get_transform(__this_00), viewer == null)) || (pUStack_48 == null)) goto LAB_02ad47a8;
			UnityEngine_Transform.SetParent(pUStack_48,viewer.root,true);
			if (this.proxies == null) goto LAB_02ad47a8;
			key_00.Item2 = SStack_60.Item2;
			key_00.Item3 = SStack_60.Item3;
			key_00._13_3_ = SStack_60._13_3_;
			key_00.Item1 = SStack_60.Item1;
			System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.set_Item(this.proxies,key_00, pUStack_48,  Method_System_Collections_Generic_Dictionary<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_set_Item__);
		}
		__this_02 = this.worlds;
		__this_01 =  func_0x02600c80(System_Predicate<PumpNetSelfTest_World>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,pIVar3, (longlong)Method_Wardraft_Dev_PumpNetSelfTest_<>c__DisplayClass26_0_<Proxy>b__0__, 0x0);
		if (__this_02 == null) {
		LAB_02ad47a8:
			ThrowNullReferenceException();
		}
		pIVar3 = System_Collections_Generic_List<object>.Find(__this_02, __this_01,  Method_System_Collections_Generic_List<PumpNetSelfTest_World>_Find__);
		pUVar4 = 0x0;
		if (pIVar3 != null) {
			if (pIVar3[1].monitor == (void *)0x0) goto LAB_02ad47a8;
			pUVar4 = 0x0;
			if (*(char *)((long)pIVar3[1].monitor + 0x28) != '\0') {
				pUVar4 = pUStack_48;
			}
		}
		return pUVar4;
	}

	private void Update()
	{
		int item2;
		UnityEngine_Vector3_o item5;
		UnityEngine_Vector3_o item3;
		UnityEngine_Quaternion_o item4;
		UnityEngine_Vector3_o item1;
		UnityEngine_Quaternion_o item2_00;
		undefined4 uVar1;
		Il2CppObject *pIVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		UnityEngine_Transform_o *pUVar5;
		System_Collections_Generic_Dictionary_int__ValueTuple_Vector3__Quaternion__Vector3__Quaternion___o *__this_00;
		System_Collections_Generic_Queue_ValueTuple_float__int__Vector3__Quaternion__Vector3__Quaternion___o *pSVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Quaternion_o UVar15;
		UnityEngine_Quaternion_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o position;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_1f0;
		undefined1 auStack_1e8 [16];
		Il2CppObject *pIStack_1d8;
		undefined8 uStack_1d0;
		UnityEngine_Quaternion_o UStack_1c8;
		undefined1 auStack_1b0 [24];
		Il2CppObject *pIStack_198;
		float fStack_190;
		float fStack_18c;
		float fStack_188;
		float fStack_184;
		float fStack_180;
		float fStack_17c;
		float fStack_178;
		float fStack_174;
		System_ValueTuple_Vector3__Quaternion__Vector3__Quaternion__o SStack_170;
		undefined1 auStack_130 [16];
		Il2CppObject *pIStack_120;
		Il2CppObject *pIStack_118;
		UnityEngine_Transform_o *pUStack_110;
		undefined8 uStack_108;
		undefined1 auStack_100 [16];
		Il2CppObject *pIStack_f0;
		undefined1 auStack_e0 [24];
		Il2CppObject *pIStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		UnityEngine_Quaternion_o UStack_b0;

		auStack_100._0_8_ = 0x0;
		auStack_100._8_4_ = 0.0;
		auStack_100._12_4_ = 0.0;
		pIStack_f0 = 0x0;
		SStack_170.Item4.z = 0.0;
		SStack_170.Item4.w = 0.0;
		pIStack_118 = 0x0;
		pIStack_120 = 0x0;
		uStack_108 = 0;
		pUStack_110 = 0x0;
		auStack_130._8_4_ = 0;
		auStack_130._12_4_ = 0;
		auStack_130._0_8_ = 0x0;
		SStack_170.Item2.w = 0.0;
		SStack_170.Item3.x = 0.0;
		SStack_170.Item2.y = 0.0;
		SStack_170.Item2.z = 0.0;
		SStack_170.Item4.x = 0.0;
		SStack_170.Item4.y = 0.0;
		SStack_170.Item3.y = 0.0;
		SStack_170.Item3.z = 0.0;
		SStack_170.Item1.z = 0.0;
		SStack_170.Item2.x = 0.0;
		SStack_170.Item1.x = 0.0;
		SStack_170.Item1.y = 0.0;
		if (this.server == null) {
			return;
		}
		Wardraft_Dev_FakeItemServer.Pump(this.server);
		if (this.worlds != null) {
			System_Collections_Generic_List<object>.GetEnumerator(auStack_e0, this.worlds,  Method_System_Collections_Generic_List<PumpNetSelfTest_World>_GetEnumerator__);
			auStack_100._8_8_ = auStack_e0._8_8_;
			auStack_100._0_8_ = auStack_e0._0_8_;
			pIStack_f0 = auStack_e0._16_8_;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_100,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_MoveNext__), pIVar2 = pIStack_f0, bVar4) {
				pSVar6 = this.handTrail;
				fVar7 = UnityEngine_Time.get_time();
				fVar8 = this.server.OneWayLatency;
				item2 = *(int *)((long)pIVar2[1].monitor + 0x18);
				pUVar5 = UnityEngine_Component.get_transform(pIVar2[4].klass);
				UVar17 = UnityEngine_Transform.get_position(pUVar5);
				fVar9 = *(float *)&pIVar2[2].monitor;
				fVar11 = *(float *)((long)&pIVar2[2].monitor + 4);
				fVar12 = *(float *)&pIVar2[3].klass;
				pUVar5 = UnityEngine_Component.get_transform(pIVar2[4].klass);
				UVar15 = UnityEngine_Transform.get_rotation(pUVar5);
				pUVar5 = UnityEngine_Component.get_transform(pIVar2[4].monitor);
				UVar18 = UnityEngine_Transform.get_position(pUVar5);
				fVar13 = *(float *)&pIVar2[2].monitor;
				fVar14 = *(float *)((long)&pIVar2[2].monitor + 4);
				fVar10 = *(float *)&pIVar2[3].klass;
				pUVar5 = UnityEngine_Component.get_transform(pIVar2[4].monitor);
				UVar16 = UnityEngine_Transform.get_rotation(pUVar5);
				fStack_188 = 0.0;
				fStack_184 = 0.0;
				fStack_190 = 0.0;
				fStack_18c = 0.0;
				fStack_178 = 0.0;
				fStack_174 = 0.0;
				fStack_180 = 0.0;
				fStack_17c = 0.0;
				auStack_1b0._8_4_ = 0.0;
				auStack_1b0._12_4_ = 0.0;
				auStack_1b0._0_8_ = 0x0;
				pIStack_198 = 0x0;
				auStack_1b0._16_4_ = 0.0;
				auStack_1b0._20_4_ = 0.0;
				item5.y = UVar18.y - fVar14;
				item5.x = UVar18.x - fVar13;
				item5.z = UVar18.z - fVar10;
				UVar18.y = UVar17.y - fVar11;
				UVar18.x = UVar17.x - fVar9;
				UVar18.z = UVar17.z - fVar12;
				System_ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>.ctor( auStack_1b0,fVar7 + fVar8,item2,UVar18,UVar15,item5,UVar16,  Method_System_ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>__ctor__);
				auStack_e0._16_8_ = CONCAT44(auStack_1b0._20_4_,auStack_1b0._16_4_);
				uStack_b8._4_4_ = fStack_184;
				uStack_b8._0_4_ = fStack_188;
				uStack_c0._4_4_ = fStack_18c;
				uStack_c0._0_4_ = fStack_190;
				UStack_b0.w = fStack_174;
				UStack_b0.z = fStack_178;
				UStack_b0.y = fStack_17c;
				UStack_b0.x = fStack_180;
				auStack_e0._8_8_ = auStack_1b0._8_8_;
				auStack_e0._0_8_ = auStack_1b0._0_8_;
				pIStack_c8 = pIStack_198;
				System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>.Enqueue(pSVar6,auStack_e0,  Method_System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>_Enqueue__);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_100,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_Dispose__);
			__this_00 = func_0x02600c80(System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>>_TypeInfo);
			System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>>__ctor__);
			pSVar6 = this.handTrail;
			while (pSVar6 != null) {
				if (pSVar6._size < 1) {
		LAB_02ad4c2c:
					if (this.proxies != null) {
						System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.GetEnumerator(auStack_1b0,this.proxies,  Method_System_Collections_Generic_Dictionary<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_GetEnumerator__);
						pIStack_120 = CONCAT44(auStack_1b0._20_4_,auStack_1b0._16_4_);
						uStack_108 = CONCAT44(fStack_184,fStack_188);
						pUStack_110 = CONCAT44(fStack_18c,fStack_190);
						auStack_130._8_8_ = auStack_1b0._8_8_;
						auStack_130._0_8_ = auStack_1b0._0_8_;
						pIStack_118 = pIStack_198;
						while( true ) {
							while( true ) {
								do {
									do {
										bVar4 = System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.MoveNext(auStack_130,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_MoveNext__);
										pUVar5 = pUStack_110;
										pIVar3 = pIStack_118;
										pIVar2 = pIStack_120;
										if (!bVar4) {
											System_Collections_Generic_Dictionary_Enumerator<ValueTuple<object,_int,_bool>,_object>.Dispose( auStack_130,  Method_System_Collections_Generic_Dictionary_Enumerator<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_Dispose__);
											return;
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar4 = UnityEngine_Object.op_Equality(pUVar5,null);
									} while (bVar4);
									bVar4 = System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>>.TryGetValue(__this_00,(int)pIVar3,&SStack_170,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>>_TryGetValue__);
								} while (!bVar4);
								if (((ulong)pIVar3 >> 0x20 & 1) == 0) break;
								UVar15.z = SStack_170.Item4.z;
								UVar15.w = SStack_170.Item4.w;
								UVar15.x = SStack_170.Item4.x;
								UVar15.y = SStack_170.Item4.y;
								UVar17.z = SStack_170.Item3.z + *(float *)&pIVar2[3].klass;
								UVar17.x = SStack_170.Item3.x + SUB84(pIVar2[2].monitor,0);
								UVar17.y = SStack_170.Item3.y + (float)((ulong)pIVar2[2].monitor >> 0x20);
								UnityEngine_Transform.SetPositionAndRotation(pUVar5,UVar17,UVar15);
							}
							if (pUVar5 == null) break;
							UVar16.y = SStack_170.Item2.y;
							UVar16.z = SStack_170.Item2.z;
							UVar16.x = SStack_170.Item2.x;
							UVar16.w = SStack_170.Item2.w;
							position.z = SStack_170.Item1.z + *(float *)&pIVar2[3].klass;
							position.x = SStack_170.Item1.x + SUB84(pIVar2[2].monitor,0);
							position.y = SStack_170.Item1.y + (float)((ulong)pIVar2[2].monitor >> 0x20);
							UnityEngine_Transform.SetPositionAndRotation(pUVar5,position,UVar16);
						}
						ThrowNullReferenceException();
					}
					break;
				}
				System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>.Peek( auStack_1b0,pSVar6,  Method_System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>_Peek__);
				uVar1 = auStack_1b0._0_4_;
				fVar7 = UnityEngine_Time.get_time();
				if (fVar7 < (float)uVar1) goto LAB_02ad4c2c;
				if (this.handTrail == null) break;
				System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>.Dequeue( auStack_1b0,this.handTrail,  Method_System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>_Dequeue__);
				item1.z = (float)auStack_1b0._16_4_;
				item1.x = (float)auStack_1b0._8_4_;
				item1.y = (float)auStack_1b0._12_4_;
				item2_00._4_8_ = pIStack_198;
				item2_00.x = (float)auStack_1b0._20_4_;
				item2_00.w = fStack_190;
				uVar1 = auStack_1b0._4_4_;
				UStack_1c8.z = 0.0;
				UStack_1c8.w = 0.0;
				pIStack_1d8 = 0x0;
				auStack_1e8._8_4_ = 0.0;
				auStack_1e8._12_4_ = 0.0;
				UStack_1c8.x = 0.0;
				UStack_1c8.y = 0.0;
				uStack_1d0._0_4_ = 0.0;
				uStack_1d0._4_4_ = 0.0;
				auStack_1e8._0_4_ = 0.0;
				auStack_1e8._4_4_ = 0.0;
				pSStack_1f0 = 0x0;
				item3.y = fStack_188;
				item3.x = fStack_18c;
				item3.z = fStack_184;
				item4.y = fStack_17c;
				item4.x = fStack_180;
				item4.z = fStack_178;
				item4.w = fStack_174;
				System_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>.ctor(&pSStack_1f0,item1,item2_00,item3,item4,  Method_System_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>__ctor__);
				if (__this_00 == null) break;
				auStack_1b0._8_8_ = auStack_1e8._0_8_;
				auStack_1b0._0_8_ = pSStack_1f0;
				pIStack_198 = pIStack_1d8;
				auStack_1b0._16_4_ = (undefined4)auStack_1e8._8_8_;
				auStack_1b0._20_4_ = SUB84(auStack_1e8._8_8_,4);
				fStack_188 = UStack_1c8.x;
				fStack_184 = UStack_1c8.y;
				fStack_190 = (float)uStack_1d0;
				fStack_18c = SUB84(uStack_1d0,4);
				fStack_180 = UStack_1c8.z;
				fStack_17c = UStack_1c8.w;
				System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>>.set_Item(__this_00,uVar1, auStack_1b0,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<Vector3,_Quaternion,_Vector3,_Quaternion>>_set_Item__);
				pSVar6 = this.handTrail;
			}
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
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this.worlds,  Method_System_Collections_Generic_List<PumpNetSelfTest_World>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_MoveNext__);
				if (!bVar1) break;
				__this_00 = SStack_38._current[2].klass;
				deltaTime = UnityEngine_Time.get_deltaTime();
				Wardraft_Network_Items_ItemNetwork.Tick(__this_00,deltaTime);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<PumpNetSelfTest_World>_Dispose__);
		}
		return;
	}

	[IteratorStateMachine(typeof(PumpNetSelfTest.<Grab>d__30))]
	private static IEnumerator Grab(HandGrabber hand, Grabbable g)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<Grab>d__30_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = hand;
		func_0x026009b8(&this[1].monitor,hand);
		*(Wardraft_Interaction_Grabbable_o **)&this[1].field_0x10 = g;
		func_0x026009b8(&this[1].field_0x10,g);
		return this;
	}

	[IteratorStateMachine(typeof(PumpNetSelfTest.<GrabGun>d__31))]
	private IEnumerator GrabGun(PumpNetSelfTest.World w, int id)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<GrabGun>d__31_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[2].klass = this;
		func_0x026009b8(__this_00 + 2,this);
		__this_00[1].monitor = w;
		func_0x026009b8(&__this_00[1].monitor,w);
		*(int *)&__this_00[1].field_0x10 = id;
		return __this_00;
	}

	private static Vector3 Noise(Random rng, float amp)
	{
		double dVar1;
		double dVar2;
		double dVar3;
		UnityEngine_Vector3_o UVar4;

		if (rng != null) {
			dVar1 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
			dVar2 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
			dVar3 = (double)(*(rng.klass.vtable)._8_NextDouble.methodPtr) (rng,(rng.klass.vtable)._8_NextDouble.method);
			UVar4.x = (float)(dVar1 + dVar1 + -1.0) * amp;
			UVar4.y = (float)(dVar2 + dVar2 + -1.0) * amp;
			UVar4.z = (float)(dVar3 + dVar3 + -1.0) * amp;
			return UVar4;
		}
		ThrowNullReferenceException();
	}

	private static string Label(PumpNetSelfTest.Support s)
	{
		System_String_o **ppSVar1;

		if ((uint)s < 3) {
			ppSVar1 = *(System_String_o ***)(&UNK_0569ff70 + (long)s * 8);
		}
		else {
			ppSVar1 = &"pump held 35 % open";
		}
		return *ppSVar1;
	}

	[IteratorStateMachine(typeof(PumpNetSelfTest.<SendRate>d__40))]
	private IEnumerator SendRate(PumpNetSelfTest.World A, ValueTuple<int, string, string> g, PumpNetSelfTest.Support kind, bool legacy, Action<float, float, string> result)
	{
		System_Collections_IEnumerator_o *__this_00;
		Il2CppClass *pIVar1;
		System_String_o *pSVar2;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<SendRate>d__40_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[3].klass = this;
		func_0x026009b8(__this_00 + 3,this);
		*(Wardraft_Dev_PumpNetSelfTest_World_o **)&__this_00[1].field_0x10 = A;
		func_0x026009b8(&__this_00[1].field_0x10,A);
		pSVar2 = g.Item2;
		pIVar1 = *(Il2CppClass **)g;
		*(System_String_o **)&__this_00[2].field_0x10 = g.Item3;
		__this_00[2].monitor = pSVar2;
		__this_00[2].klass = pIVar1;
		func_0x026009b8(&__this_00[2].monitor,0);
		*(int *)&__this_00[3].monitor = kind;
		*(bool *)&__this_00[1].monitor = legacy;
		*(System_Action_float__float__string__o **)&__this_00[3].field_0x10 = result;
		func_0x026009b8(&__this_00[3].field_0x10,result);
		return __this_00;
	}

	[IteratorStateMachine(typeof(PumpNetSelfTest.<Stroke>d__43))]
	private IEnumerator Stroke(PumpNetSelfTest.World A, PumpNetSelfTest.World B, int id, bool legacy, Action<PumpNetSelfTest.StrokeStats> result)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<Stroke>d__43_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[2].klass = A;
		func_0x026009b8(__this_00 + 2,A);
		*(Wardraft_Dev_PumpNetSelfTest_World_o **)&__this_00[2].field_0x10 = B;
		func_0x026009b8(&__this_00[2].field_0x10,B);
		*(int *)&__this_00[2].monitor = id;
		__this_00[1].field_0x10 = legacy;
		__this_00[3].monitor = result;
		func_0x026009b8(&__this_00[3].monitor,result);
		return __this_00;
	}

	[IteratorStateMachine(typeof(PumpNetSelfTest.<Test>d__44))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PumpNetSelfTest_<Test>d__44_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		UnityEngine_Vector3_c *pUVar1;
		System_Collections_Generic_List_PumpNetSelfTest_World__o *__this_00;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_01;
		System_Collections_Generic_List_ValueTuple_int__string__string___o *__this_02;
		System_Collections_Generic_Queue_ValueTuple_float__int__Vector3__Quaternion__Vector3__Quaternion___o *__this_03;
		System_Text_StringBuilder_o *__this_04;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PumpNetSelfTest_World>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<PumpNetSelfTest_World>__ctor__);
		this.worlds = __this_00;
		func_0x026009b8(&this.worlds,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>_TypeInfo);
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_bool>,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<ValueTuple<PumpNetSelfTest_World,_int,_bool>,_Transform>__ctor__);
		this.proxies = __this_01;
		func_0x026009b8(&this.proxies,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<int,_string,_string>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<int,_object,_object>>.ctor(__this_02,  Method_System_Collections_Generic_List<ValueTuple<int,_string,_string>>__ctor__);
		this.guns = __this_02;
		func_0x026009b8(&this.guns,__this_02);
		__this_03 = func_0x02600c80(System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>_TypeInfo);
		System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>.ctor(__this_03,  Method_System_Collections_Generic_Queue<ValueTuple<float,_int,_Vector3,_Quaternion,_Vector3,_Quaternion>>__ctor__);
		this.handTrail = __this_03;
		func_0x026009b8(&this.handTrail,__this_03);
		this.lastDiag = "";
		func_0x026009b8();
		pUVar1 = UnityEngine_Vector3_TypeInfo;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar3 = (pUVar2.oneVector).x;
		uVar5 = (pUVar2.oneVector).y;
		fVar7 = (pUVar2.oneVector).z;
		(this.pMin).x = (float)uVar3 * 99.0;
		(this.pMin).y = (float)uVar5 * 99.0;
		(this.pMin).z = fVar7 * 99.0;
		pUVar2 = pUVar1.static_fields;
		uVar4 = (pUVar2.oneVector).x;
		uVar6 = (pUVar2.oneVector).y;
		fVar7 = (pUVar2.oneVector).z;
		(this.pMax).x = (float)uVar4 * -99.0;
		(this.pMax).y = (float)uVar6 * -99.0;
		(this.pMax).z = fVar7 * -99.0;
		this.oMin = 9.0;
		this.oMax = -9.0;
		__this_04 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_04);
		this.trace = __this_04;
		func_0x026009b8(&this.trace,__this_04);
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
		Wardraft_Dev_PumpNetSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_PumpNetSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_PumpNetSelfTest_TypeInfo.static_fields;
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

