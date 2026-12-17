// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class OspreyBoltSelfTest.<Cycle>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1342
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public OspreyBoltSelfTest <>4__this; // 0x20
	public float back; // 0x28
	public bool home; // 0x2C
	private Vector3 <f>5__2; // 0x30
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
		System_String_o *str1;
		byte bVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_GunSlide_o *__this_01;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		UnityEngine_Transform_o *pUVar5;
		System_Collections_IEnumerator_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *pMVar7;
		Wardraft_Weapons_Gun_o *__this_02;
		Wardraft_Dev_OspreyBoltSelfTest_o *__this_03;
		Wardraft_Interaction_HandGrabber_o *pWVar8;
		int iVar9;
		float fVar10;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o value_00;

		bVar2 = false;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		iVar9 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((__this_03 == null) || (__this_03.left == null)) goto code_r0x02a9407c;
			pUVar5 = UnityEngine_Component.get_transform(__this_03.left);
			__this_00 = Wardraft_Dev_OspreyBoltSelfTest.get_Knob(__this_03,method_00);
			if ((__this_00 == null) || (UVar11 = UnityEngine_Transform.get_position(__this_00), pUVar5 == null)) goto code_r0x02a9407c;
			UnityEngine_Transform.set_position(pUVar5,UVar11);
			pMVar7 = extraout_x1_00;
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_01;
			}
			pSVar6 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,pMVar7);
			this.__2__current = pSVar6;
			func_0x026009b8();
			iVar9 = 1;
			break;
		case 1:
			this.__1__state = -1;
			if (__this_03 == null) goto code_r0x02a9407c;
			pWVar8 = __this_03.left;
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar8,1.0,0.0,method);
			iVar9 = 2;
			pSVar6 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_01);
			this.__2__current = pSVar6;
			func_0x026009b8();
			break;
		case 2:
			this.__1__state = -1;
			pSVar4 = "the left hand at the knob grabbed ";
			if (((__this_03 == null) || (__this_03.left == null)) || (__this_02 = __this_03.gun, __this_02 == null)) goto code_r0x02a9407c;
			__this_01 = __this_03.left._Held_k__BackingField;
			if (__this_01 != __this_02.slide) {
				if (__this_01 == null) {
		code_r0x02a93e40:
					pSVar3 = 0x0;
				}
				else {
					bVar1 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
					if (((__this_01.klass._2).naturalAligment < bVar1) || ((__this_01.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Component_TypeInfo)) goto code_r0x02a93e40;
					pSVar3 = UnityEngine_Object.get_name(__this_01);
				}
				pMVar7 = 0x0;
				str1 = "nothing";
				if (pSVar3 != null) {
					str1 = pSVar3;
				}
				pSVar4 = System_String.Concat(pSVar4,str1," instead of the bolt");
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_03,false,pSVar4,pMVar7);
				__this_02 = __this_03.gun;
				if (__this_02 == null) goto code_r0x02a9407c;
			}
			pUVar5 = UnityEngine_Component.get_transform(__this_02);
			if (pUVar5 == null) goto code_r0x02a9407c;
			UVar11 = UnityEngine_Transform.get_forward(pUVar5);
			(this._f_5__2).x = UVar11.x;
			(this._f_5__2).y = UVar11.y;
			(this._f_5__2).z = UVar11.z;
			this._i_5__3 = 0;
			goto code_r0x02a93edc;
		case 3:
			this.__1__state = -1;
			iVar9 = this._i_5__3 + 1;
			this._i_5__3 = iVar9;
			if (9 < iVar9) {
				if (this.home == false) goto code_r0x02a94004;
				this._i_5__3 = 0;
				goto joined_r0x02a93f6c;
			}
			if (__this_03 == null) goto code_r0x02a9407c;
		code_r0x02a93edc:
			if ((__this_03.left == null) || (pUVar5 = UnityEngine_Component.get_transform(__this_03.left), pUVar5 == null)) {
		code_r0x02a9407c:
				ThrowNullReferenceException();
			}
			UVar11 = UnityEngine_Transform.get_position(pUVar5);
			fVar10 = this.back / 10.0;
			value.x = UVar11.x - (this._f_5__2).x * fVar10;
			value.y = UVar11.y - (this._f_5__2).y * fVar10;
			value.z = UVar11.z - (this._f_5__2).z * fVar10;
			UnityEngine_Transform.set_position(pUVar5,value);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			iVar9 = 3;
			goto code_r0x02a94054;
		case 4:
			this.__1__state = -1;
			iVar9 = this._i_5__3 + 1;
			this._i_5__3 = iVar9;
			if (9 < iVar9) {
		code_r0x02a94004:
				if (__this_03 == null) goto code_r0x02a9407c;
				pWVar8 = __this_03.left;
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_03;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar8,0.0,0.0,method);
				pSVar6 = Wardraft_Dev_OspreyBoltSelfTest.Frames(3,method_02);
				this.__2__current = pSVar6;
				func_0x026009b8();
				bVar2 = true;
				iVar9 = 5;
				goto code_r0x02a94054;
			}
		joined_r0x02a93f6c:
			if (((__this_03 == null) || (__this_03.left == null)) || (pUVar5 = UnityEngine_Component.get_transform(__this_03.left), pUVar5 == null)) goto code_r0x02a9407c;
			UVar11 = UnityEngine_Transform.get_position(pUVar5);
			fVar10 = (this.back + 0.02) / 10.0;
			value_00.x = UVar11.x + (this._f_5__2).x * fVar10;
			value_00.y = UVar11.y + (this._f_5__2).y * fVar10;
			value_00.z = UVar11.z + (this._f_5__2).z * fVar10;
			UnityEngine_Transform.set_position(pUVar5,value_00);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			iVar9 = 4;
		case 5:
			goto code_r0x02a94054;
		}
		bVar2 = true;
		code_r0x02a94054:
		this.__1__state = iVar9;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_OspreyBoltSelfTest_<Cycle>d__29_System_Collections_IEnumerator_Reset__);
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
private sealed class OspreyBoltSelfTest.<Frames>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1343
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_OspreyBoltSelfTest_<Frames>d__18_System_Collections_IEnumerator_Reset__);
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
private sealed class OspreyBoltSelfTest.<Pull>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1344
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public OspreyBoltSelfTest <>4__this; // 0x20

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
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		Wardraft_Dev_OspreyBoltSelfTest_o *pWVar3;
		int iVar4;
		Wardraft_Interaction_HandGrabber_o *pWVar5;

		iVar4 = this.__1__state;
		bVar1 = false;
		if (iVar4 == 2) {
			iVar4 = -1;
		}
		else {
			pWVar3 = this.__4__this;
			if (iVar4 == 1) {
				this.__1__state = -1;
				if (pWVar3 == null) goto LAB_02a94298;
				pWVar5 = pWVar3.right;
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar5,1.0,0.0,method);
				iVar4 = 2;
				pSVar2 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_01);
				this.__2__current = pSVar2;
			}
			else {
				if (iVar4 != 0) {
					return false;
				}
				this.__1__state = -1;
				if (pWVar3 == null) {
		LAB_02a94298:
					ThrowNullReferenceException();
				}
				pWVar5 = pWVar3.right;
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_00;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar5,1.0,1.0,method);
				pSVar2 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_00);
				this.__2__current = pSVar2;
				iVar4 = 1;
			}
			func_0x026009b8();
			bVar1 = true;
		}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_OspreyBoltSelfTest_<Pull>d__26_System_Collections_IEnumerator_Reset__);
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
private sealed class OspreyBoltSelfTest.<Test>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1345
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public OspreyBoltSelfTest <>4__this; // 0x20
	private NetworkDemoDriver <demo>5__2; // 0x28
	private ItemNetwork <net>5__3; // 0x30
	private Transform <root>5__4; // 0x38
	private Transform <oldHead>5__5; // 0x40
	private GameObject <floor>5__6; // 0x48
	private NetworkedGrabbable <mag>5__7; // 0x50
	private NetworkedGrabbable <item>5__8; // 0x58
	private Magazine <m>5__9; // 0x60
	private PhysicalCasingEjector <pce>5__10; // 0x68
	private GunSlide <slide>5__11; // 0x70
	private float <tShot1>5__12; // 0x78
	private int <ej0>5__13; // 0x7C
	private Vector3 <f>5__14; // 0x80
	private float <boltZ0>5__15; // 0x8C
	private Rigidbody <casing>5__16; // 0x90
	private float <tCase>5__17; // 0x98
	private int <sp>5__18; // 0x9C
	private float <off>5__19; // 0xA0
	private int <e1>5__20; // 0xA4
	private NetworkedGrabbable <mag2>5__21; // 0xA8
	private float <until>5__22; // 0xB0
	private Magazine <m2>5__23; // 0xB8
	private GunForegrip <fg>5__24; // 0xC0
	private Grabbable <magG>5__25; // 0xC8
	private Grabbable <gunG>5__26; // 0xD0
	private int <inReach>5__27; // 0xD8
	private int <wins>5__28; // 0xDC
	private int <others>5__29; // 0xE0
	private FieldInfo <radiusField>5__30; // 0xE8
	private float <oldRadius>5__31; // 0xF0
	private int <pw>5__32; // 0xF4
	private int <pn>5__33; // 0xF8
	private int <both>5__34; // 0xFC
	private GameObject <copy>5__35; // 0x100
	private Gun <cGun>5__36; // 0x108
	private GunSlide <cSlide>5__37; // 0x110
	private PhysicalCasingEjector <cPce>5__38; // 0x118
	private float <cOff>5__39; // 0x120
	private int <i>5__40; // 0x124
	private int <iy>5__41; // 0x128
	private int <iz>5__42; // 0x12C
	private Vector3 <o>5__43; // 0x130
	private Transform[] <>7__wrap43; // 0x140
	private Transform <target>5__45; // 0x148
	private float[] <>7__wrap45; // 0x150
	private float <t>5__47; // 0x158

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
		System_String_o *arg2;
		uint uVar1;
		UnityEngine_Behaviour_c UVar2;
		ushort uVar3;
		ushort uVar4;
		ushort uVar5;
		Il2CppType *handle;
		Wardraft_Interaction_HandGrabPoint_o *pWVar6;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		int iVar10;
		int iVar11;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar12;
		System_Action_ShotInfo__o *__this_00;
		System_Action_o *pSVar13;
		Wardraft_Weapons_GunSlide_o *__this_01;
		System_String_o *pSVar14;
		UnityEngine_Transform_o *pUVar15;
		Wardraft_Weapons_Gun_o *pWVar16;
		Wardraft_Interaction_HandGrabber_o *pWVar17;
		long *plVar18;
		long lVar19;
		System_Object_array *pSVar20;
		UnityEngine_Behaviour_o *__this_02;
		Il2CppObject *pIVar21;
		Il2CppObject *pIVar22;
		UnityEngine_GameObject_o *pUVar23;
		System_Collections_IEnumerator_o *pSVar24;
		UnityEngine_MeshFilter_o *pUVar25;
		UnityEngine_Mesh_o *__this_03;
		VirtualInvokeData *pVVar26;
		UnityEngine_Rigidbody_o *pUVar27;
		System_Array_o *array;
		Il2CppObject *arg2_00;
		System_Type_o *pSVar28;
		undefined8 uVar29;
		UnityEngine_Transform_o *pUVar30;
		System_String_o *pSVar31;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *method_07;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		Il2CppObject *extraout_x1_19;
		Il2CppObject *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		Il2CppObject *method_11;
		MethodInfo *method_12;
		MethodInfo *extraout_x1_23;
		MethodInfo *extraout_x1_24;
		MethodInfo *method_13;
		MethodInfo *extraout_x1_25;
		MethodInfo *method_14;
		Il2CppObject *extraout_x1_26;
		MethodInfo *method_15;
		MethodInfo *method_16;
		MethodInfo *method_17;
		MethodInfo *extraout_x1_27;
		MethodInfo *method_18;
		MethodInfo *extraout_x1_28;
		MethodInfo *method_19;
		MethodInfo *method_20;
		MethodInfo *method_21;
		MethodInfo *method_22;
		System_String_o *pSVar32;
		Il2CppObject *in_x3;
		MethodInfo *pMVar33;
		uint uVar34;
		Wardraft_Weapons_MagazineWell_o *pWVar35;
		Wardraft_Weapons_Magazine_o *pWVar36;
		ulong uVar37;
		UnityEngine_Behaviour_c *pUVar38;
		System_Collections_Generic_List_Rigidbody__c *pSVar39;
		System_Single_array *pSVar40;
		UnityEngine_Transform_array *pUVar41;
		int *piVar42;
		Wardraft_Dev_OspreyBoltSelfTest_o *__this_04;
		UnityEngine_GameObject_o **ppUVar43;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar44;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar45;
		Wardraft_Weapons_Gun_o **ppWVar46;
		Wardraft_Weapons_PhysicalCasingEjector_o **ppWVar47;
		Wardraft_Network_Items_ItemNetwork_o *pWVar48;
		System_Text_StringBuilder_o *pSVar49;
		UnityEngine_Object_o *pUVar50;
		System_Collections_Generic_List_Rigidbody__o *pSVar51;
		System_Reflection_FieldInfo_o *pSVar52;
		Wardraft_Interaction_HandPose_o *x;
		Wardraft_Interaction_HandGrabber_o **ppWVar53;
		Wardraft_Weapons_Magazine_o **ppWVar54;
		Wardraft_Weapons_PhysicalCasingEjector_o *pWVar55;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar56;
		Wardraft_Weapons_GunSlide_o **ppWVar57;
		UnityEngine_Transform_o **ppUVar58;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar59;
		ulong uVar60;
		Wardraft_Dev_OspreyBoltSelfTest_o *__this_05;
		Wardraft_Weapons_GunForegrip_o *pWVar61;
		byte bVar62;
		undefined4 uVar63;
		float fVar64;
		undefined4 uVar65;
		undefined8 in_d1;
		undefined4 uVar66;
		float fVar67;
		undefined8 uVar68;
		float fVar69;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o UVar70;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o UVar71;
		UnityEngine_Vector3_o UVar72;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Quaternion_o UVar73;
		int iStack_234;
		System_Nullable_int__o SStack_230;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_228;
		ulong uStack_220;
		bool bStack_218;
		undefined7 uStack_217;
		Wardraft_Interaction_HandGrabber_o *pWStack_210;
		int iStack_208;
		undefined4 uStack_204;
		float fStack_1fc;
		float fStack_1f8;
		float fStack_1f4;
		System_Nullable_int__o SStack_1f0;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_1e8;
		ulong uStack_1e0;
		bool bStack_1d8;
		undefined7 uStack_1d7;
		Wardraft_Interaction_HandGrabber_o *pWStack_1d0;
		int iStack_1c8;
		undefined4 uStack_1c4;
		System_Nullable_int__o SStack_1c0;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_1b8;
		ulong uStack_1b0;
		bool bStack_1a8;
		undefined7 uStack_1a7;
		Wardraft_Interaction_HandGrabber_o *pWStack_1a0;
		int iStack_198;
		undefined4 uStack_194;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_190;
		undefined1 auStack_160 [8];
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		Wardraft_Interaction_HandGrabber_o *pWStack_140;
		undefined8 uStack_138;
		float afStack_128 [6];
		System_Nullable_int__o SStack_110;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_108;
		ulong uStack_100;
		undefined8 uStack_f8;
		Wardraft_Interaction_HandGrabber_o *pWStack_f0;
		undefined8 uStack_e8;
		Wardraft_Interaction_HandHold_o WStack_e0;

		uVar66 = (undefined4)((ulong)in_d1 >> 0x20);
		WStack_e0.anchor = 0x0;
		afStack_128[2] = 0.0;
		afStack_128[3] = 0.0;
		afStack_128[4] = 0.0;
		afStack_128[5] = 0.0;
		afStack_128[0] = 0.0;
		afStack_128[1] = 0.0;
		WStack_e0.localPosition.z = 0.0;
		WStack_e0.localRotation.x = 0.0;
		WStack_e0.localPosition.x = 0.0;
		WStack_e0.localPosition.y = 0.0;
		WStack_e0.localRotation.w = 0.0;
		WStack_e0._44_4_ = 0;
		WStack_e0.localRotation.y = 0.0;
		WStack_e0.localRotation.z = 0.0;
		uStack_e8._0_4_ = 0;
		uStack_e8._4_4_ = 0;
		pWStack_f0 = 0x0;
		WStack_e0.reference = 0x0;
		WStack_e0.point = 0x0;
		pWStack_108 = 0x0;
		SStack_110.hasValue = false;
		SStack_110._1_3_ = 0;
		SStack_110.value = 0;
		uStack_f8._0_1_ = false;
		uStack_f8._1_7_ = 0;
		uStack_100 = 0;
		piVar42 = &this.__1__state;
		if (0x29 < (uint)*piVar42) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(*piVar42) {
		case 0:
			*piVar42 = -1;
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_OspreyBoltSelfTest._Running_k__BackingField = true;
			if (__this_04 == null) break;
			__this_04.failures = 0;
			pSVar49 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar49,"=== Osprey 50 bolt-action self-test ===\n");
			__this_04.report = pSVar49;
			func_0x026009b8(&__this_04.report,pSVar49);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar44 = &this._demo_5__2;
			*ppWVar44 = pWVar12;
			func_0x026009b8(ppWVar44,pWVar12);
			bVar8 = UnityEngine_Object.op_Inequality(*ppWVar44,null);
			if (bVar8) {
				if (*ppWVar44 == null) break;
				UnityEngine_Behaviour.set_enabled(*ppWVar44,false);
			}
			ppWVar45 = &this._net_5__3;
			*ppWVar45 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8(ppWVar45);
			if (*ppWVar45 != null) {
				pUVar23 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar23,"__OspreyBoltTest");
				if (pUVar23 != null) {
					pUVar15 = UnityEngine_GameObject.get_transform(pUVar23);
					ppUVar58 = &this._root_5__4;
					*ppUVar58 = pUVar15;
					func_0x026009b8(ppUVar58,pUVar15);
					if (*ppUVar58 != null) {
						UVar71.z = 7600.0;
						UVar71.x = 7600.0;
						UVar71.y = 300.0;
						UnityEngine_Transform.set_position(*ppUVar58,UVar71);
						pUVar23 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar23,"Head");
						if ((pUVar23 != null) && (pUVar15 = UnityEngine_GameObject.get_transform(pUVar23), pUVar15 != null)) {
							pMVar33 = 0x0;
							UnityEngine_Transform.SetParent(pUVar15,this._root_5__4,false);
							UnityEngine_Transform.set_localPosition(pUVar15,(UnityEngine_Vector3_o)(ZEXT812(0xbe4ccccd3fcccccd) << 0x20));
							this._oldHead_5__5 = Wardraft_Weapons_LocalPlayerHead.Override;
							func_0x026009b8();
							Wardraft_Weapons_LocalPlayerHead.Override = pUVar15;
							func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields,pUVar15);
							pUVar15 = this._root_5__4;
							if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							local.z = 0.25;
							local.x = 0.18;
							local.y = 1.35;
							pWVar17 = Wardraft_Dev_OspreyBoltSelfTest.MakeHand(pUVar15,5,local,pMVar33);
							ppWVar53 = &__this_04.right;
							*ppWVar53 = pWVar17;
							func_0x026009b8(ppWVar53,pWVar17);
							local_00.z = 0.3;
							local_00.x = -0.2;
							local_00.y = 1.2;
							pWVar17 = Wardraft_Dev_OspreyBoltSelfTest.MakeHand(this._root_5__4,4,local_00,pMVar33);
							__this_04.left = pWVar17;
							func_0x026009b8(&__this_04.left,pWVar17);
							pUVar23 = UnityEngine_GameObject.CreatePrimitive(3);
							ppUVar43 = &this._floor_5__6;
							*ppUVar43 = pUVar23;
							func_0x026009b8(ppUVar43,pUVar23);
							if (*ppUVar43 != null) {
								UnityEngine_Object.set_name(*ppUVar43,"__OspreyBoltFloor");
								if (*ppUVar43 != null) {
									UnityEngine_GameObject.set_layer(*ppUVar43,0);
									if (*ppUVar43 != null) {
										pUVar15 = UnityEngine_GameObject.get_transform(*ppUVar43);
										if (*ppUVar58 != null) {
											UVar71 = UnityEngine_Transform.get_position(*ppUVar58);
											if (pUVar15 != null) {
												value.z = UVar71.z + 0.0;
												value.x = UVar71.x + 0.0;
												value.y = UVar71.y + 0.2;
												UnityEngine_Transform.set_position(pUVar15,value);
												if ((*ppUVar43 != null) && (pUVar15 = UnityEngine_GameObject.get_transform(*ppUVar43), pUVar15 != null)) {
													value_00.z = 8.0;
													value_00.x = 8.0;
													value_00.y = 0.4;
													UnityEngine_Transform.set_localScale(pUVar15,value_00);
													if (*ppWVar53 != null) {
														pWVar48 = *ppWVar45;
														pUVar15 = UnityEngine_Component.get_transform(*ppWVar53);
														if (pUVar15 != null) {
															UVar71 = UnityEngine_Transform.get_position(pUVar15);
															pWStack_108 = 0x0;
															uStack_e8._0_4_ = 0;
															uStack_e8._4_4_ = 0;
															pWStack_f0 = 0x0;
															SStack_110.hasValue = true;
															SStack_110._1_3_ = 0;
															SStack_110.value = 0;
															uStack_f8._0_1_ = true;
															uStack_f8._1_7_ = 0;
															uStack_100 = 0x300000000;
															pWStack_158 = 0x0;
															auStack_160[0] = true;
															auStack_160._1_3_ = 0;
															auStack_160._4_4_ = 0;
															uStack_148._0_1_ = true;
															uStack_148._1_7_ = 0;
															uStack_150 = 0x300000000;
															uStack_138._0_4_ = 0;
															uStack_138._4_4_ = 0;
															pWStack_140 = 0x0;
															if (pWVar48 != null) {
																WStack_190.insertMag = 0x0;
																WStack_190.holdStill = true;
																WStack_190._1_3_ = 0;
																WStack_190.tag = 0;
																WStack_190.exactPose = true;
																WStack_190._25_7_ = 0;
																WStack_190.chambered = false;
																WStack_190._17_3_ = 0;
																WStack_190.rounds = 3;
																WStack_190.reserve = 0;
																WStack_190._44_4_ = 0;
																WStack_190.grabWith = 0x0;
																pWVar56 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar48,"Osprey50Mag",UVar71, UnityEngine_Quaternion. identityQuaternion,&WStack_190);
																ppWVar59 = &this._mag_5__7;
																*ppWVar59 = pWVar56;
																func_0x026009b8(ppWVar59,pWVar56);
																if (*ppWVar53 != null) {
																	pWVar48 = this._net_5__3;
																	pUVar15 = UnityEngine_Component.get_transform(*ppWVar53);
																	if (pUVar15 != null) {
																		UVar71 = UnityEngine_Transform.get_position(pUVar15);
																		UVar73 = UnityEngine_Quaternion. identityQuaternion;
																		uStack_100 = 0;
																		uStack_e8._0_4_ = 0;
																		uStack_e8._4_4_ = 0;
																		pWStack_f0 = 0x0;
																		SStack_110.hasValue = true;
																		SStack_110._1_3_ = 0;
																		SStack_110.value = 0;
																		uStack_f8._0_1_ = true;
																		uStack_f8._1_7_ = 0;
																		pWStack_108 = *ppWVar59;
																		func_0x026009b8((ulong)&SStack_110 | 8);
																		uStack_100 = uStack_100 & 0xffffffffffffff00;
																		pWStack_1b8 = pWStack_108;
																		SStack_1c0 = SStack_110;
																		bStack_1a8 = uStack_f8._0_1_;
																		uStack_1a7 = uStack_f8._1_7_;
																		uStack_1b0 = uStack_100;
																		iStack_198 = (int)uStack_e8;
																		uStack_194 = uStack_e8._4_4_;
																		pWStack_1a0 = pWStack_f0;
																		if (pWVar48 != null) {
																			pWStack_1e8 = pWStack_108;
																			SStack_1f0 = SStack_110;
																			bStack_1d8 = uStack_f8._0_1_;
																			uStack_1d7 = uStack_f8._1_7_;
																			uStack_1e0 = uStack_100;
																			iStack_1c8 = (int)uStack_e8;
																			uStack_1c4 = uStack_e8._4_4_;
																			pWStack_1d0 = pWStack_f0;
																			pWVar56 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar48,"Osprey50",UVar71,UVar73,&SStack_1f0);
																			this._item_5__8 = pWVar56;
																			func_0x026009b8();
																			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_00);
																			this.__2__current = pSVar24;
																			func_0x026009b8(&this.__2__current,pSVar24);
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
									}
								}
							}
						}
					}
				}
				break;
			}
			pSVar32 = "scene has an ItemNetwork";
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,false,"scene has an ItemNetwork",in_x3);
			pIVar21 = extraout_x1_26;
			goto code_r0x02a9732c;
		case 1:
			this.__1__state = -1;
			if ((this._item_5__8 != null) && (pWVar16 =  UnityEngine_Component.GetComponent<object>(this._item_5__8, Method_UnityEngine_Component_GetComponent<Gun>__), __this_04 != null)) {
				ppWVar46 = &__this_04.gun;
				*ppWVar46 = pWVar16;
				func_0x026009b8(ppWVar46,pWVar16);
				pWVar16 = *ppWVar46;
				__this_00 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
				System_Action<ShotInfo>.ctor(__this_00,__this_04, (longlong)Method_Wardraft_Dev_OspreyBoltSelfTest_<Test>b__30_0__, 0x0);
				if (pWVar16 != null) {
					Wardraft_Weapons_Gun.add_Fired(pWVar16,__this_00);
					pWVar16 = __this_04.gun;
					pSVar13 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar13,__this_04, (longlong)Method_Wardraft_Dev_OspreyBoltSelfTest_<Test>b__30_1__);
					if (pWVar16 != null) {
						Wardraft_Weapons_Gun.add_DryFired(pWVar16,pSVar13);
						pWVar16 = __this_04.gun;
						pSVar13 = func_0x02600c80(System_Action_TypeInfo);
						System_Action.ctor(pSVar13,__this_04, (longlong)Method_Wardraft_Dev_OspreyBoltSelfTest_<Test>b__30_2__);
						if (pWVar16 != null) {
							Wardraft_Weapons_Gun.add_SpentEjected(pWVar16,pSVar13);
							if ((this._item_5__8 != null) && (__this_04.right != null)) {
								Wardraft_Interaction_HandGrabber.ForceGrab(__this_04.right,  this._item_5__8._Grabbable_k__BackingField);
								pWVar17 = __this_04.right;
								pMVar33 = extraout_x1_00;
								if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar33 = extraout_x1_01;
								}
								Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,1.0,0.0,pMVar33);
								pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(6,method_01);
								this.__2__current = pSVar24;
								func_0x026009b8(&this.__2__current,pSVar24);
								iVar10 = 2;
								goto code_r0x02a98848;
							}
						}
					}
				}
			}
			break;
		case 2:
			*piVar42 = -1;
			if (((__this_04 == null) || (__this_04.gun == null)) || (pWVar35 = __this_04.gun.magazineWell, pWVar35 == null)) break;
			ppWVar54 = &this._m_5__9;
			*ppWVar54 = pWVar35._Current_k__BackingField;
			func_0x026009b8(ppWVar54);
			if (__this_04.gun == null) break;
			ppWVar47 = &this._pce_5__10;
			*ppWVar47 = __this_04.gun.physicalCasings;
			func_0x026009b8(ppWVar47);
			if (__this_04.report == null) break;
			System_Text_StringBuilder.AppendLine(__this_04.report,"1. Data + model");
			pWVar16 = __this_04.gun;
			if ((pWVar16 == null) || (pWVar16.data == null)) break;
			if ((pWVar16.data.actionType == 2) && (bVar8 = Wardraft_Weapons_Gun.get_IsBoltAction(pWVar16), bVar8)) {
				if (__this_04.gun == null) break;
				bVar8 = Wardraft_Weapons_Gun.get_IsManualAction(__this_04.gun);
			}
			else {
				bVar8 = false;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"GunData action type = BoltAction",in_x3);
			pWVar36 = *ppWVar54;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar8) {
				if (*ppWVar54 == null) break;
				if ((*ppWVar54)._Rounds_k__BackingField != 3) goto code_r0x02a96c68;
				if (__this_04.gun == null) break;
				bVar62 = __this_04.gun._HasRoundChambered_k__BackingField ^ 1;
			}
			else {
		code_r0x02a96c68:
				bVar62 = 0;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar62 != 0,"mag in (3 rounds), chamber empty",in_x3);
			if (__this_04.gun == null) break;
			ppWVar57 = &this._slide_5__11;
			*ppWVar57 = __this_04.gun.slide;
			func_0x026009b8(ppWVar57);
			if ((*ppWVar57 == null) || (pUVar25 =  UnityEngine_Component.GetComponent<object>(*ppWVar57,  Method_UnityEngine_Component_GetComponent<MeshFilter>__), pUVar25 == null)) break;
			pUVar50 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar25);
			if ((__this_04.gun == null) || ((pUVar15 = UnityEngine_Component.get_transform(__this_04.gun), pUVar15 == 0x0 || (pUVar15 = UnityEngine_Transform.Find(pUVar15,"BoltTrack"), pUVar50 == null)))) break;
			UnityEngine_Mesh.get_bounds(auStack_160,pUVar50);
			if ((*ppWVar57 == null) || (pUVar30 = UnityEngine_Component.get_transform(*ppWVar57), pUVar30 == null)) break;
			UVar71 = UnityEngine_Transform.get_localPosition(pUVar30);
			fVar64 = UVar71.z;
			if (*ppWVar57 == null) break;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar71.x,CONCAT44(uVar66,UVar71.y));
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar15,null);
			fVar67 = 0.0;
			fVar69 = 0.0;
			if (bVar8) {
				if (((pUVar15 == null) || (pUVar25 =  UnityEngine_Component.GetComponent<object>(pUVar15,  Method_UnityEngine_Component_GetComponent<MeshFilter>__), pUVar25 == null)) || (__this_03 = UnityEngine_MeshFilter.get_sharedMesh(pUVar25), __this_03 == null)) break;
				UnityEngine_Mesh.get_bounds(auStack_160,__this_03);
				fVar67 = pWStack_158._0_4_;
				fVar69 = uStack_150._4_4_;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar15,null);
			__this_05 = __this_04;
			if (!bVar8) {
				__this_05 = 0x0;
			}
			if (bVar8) {
				pSVar32 = UnityEngine_Object.get_name(pUVar50);
				if (pSVar32 == null) break;
				bVar8 = System_String.StartsWith(pSVar32,"Osprey50_Bolt");
				if (!bVar8) goto code_r0x02a96e30;
				pSVar32 = UnityEngine_Object.get_name(pUVar50);
				if (pSVar32 == null) break;
				bVar8 = System_String.Contains(pSVar32,"Track");
				if (bVar8) {
					bVar8 = false;
				}
				else {
					if (*ppWVar57 == null) break;
					if (fVar67 - fVar69 <= (fVar64 - (*ppWVar57).travel) + -0.06) {
						bVar8 = fVar64 + 0.06 <= fVar67 + fVar69;
					}
					else {
						bVar8 = false;
					}
				}
			}
			else {
		code_r0x02a96e30:
				bVar8 = false;
				__this_05 = __this_04;
			}
			pSVar20 = func_0x02600adc(object___TypeInfo,5);
			auStack_160._0_4_ = UnityEngine_Mesh.get_vertexCount(pUVar50);
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_160);
			if (pSVar20 == null) break;
			if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar19 == 0))
			{
		code_r0x02a980bc:
				uVar29 = func_0x02600cac();
				FUN_02600b5c(uVar29,0);
			}
			if ((int)pSVar20.Length == 0) {
		code_r0x02a98898:
				ThrowIndexOutOfRangeException();
			}
			pSVar20[0] = pIVar21;
			func_0x026009b8(pSVar20.m_Items,pIVar21);
			SStack_1c0._0_4_ = (fVar67 - fVar69) * 1000.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
			if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a980bc;
			if ((uint)pSVar20.Length < 2) goto code_r0x02a98898;
			pSVar20[1] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 1,pIVar21);
			fStack_1f4 = (fVar67 + fVar69) * 1000.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_1f4);
			if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a980bc;
			if ((uint)pSVar20.Length < 3) goto code_r0x02a98898;
			pSVar20[2] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 2,pIVar21);
			if (*ppWVar57 == null) break;
			fStack_1f8 = ((fVar64 + -0.07) - (*ppWVar57).travel) * 1000.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_1f8);
			if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a980bc;
			if ((uint)pSVar20.Length < 4) goto code_r0x02a98898;
			pSVar20[3] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 3,pIVar21);
			fStack_1fc = (fVar64 + 0.07) * 1000.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_1fc);
			if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a980bc;
			if ((uint)pSVar20.Length < 5) goto code_r0x02a98898;
			pSVar20[4] = pIVar21;
			func_0x026009b8(pSVar20.m_Items + 4,pIVar21);
			pSVar32 = System_String.Format("bolt = a mesh part ({0} verts) sliding along a fixed track that covers home .. rear stop (track z {1:F0}..{2:F0} mm, bolt body z {3:F0}..{4:F0} mm over the travel)",pSVar20);
			if (__this_05 == null) break;
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_05,bVar8,pSVar32,in_x3);
			pWVar55 = *ppWVar47;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar55,null);
			if (bVar8) {
				if (*ppWVar47 == null) break;
				pUVar15 = (*ppWVar47).ejectionPort;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar15,null);
			}
			else {
				bVar8 = false;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"physical casing ejector on the gun",in_x3);
			if (__this_04.report == null) break;
			System_Text_StringBuilder.AppendLine(__this_04.report,"2. Fire and cycle");
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_13);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 3;
			goto code_r0x02a98848;
		case 3:
			*piVar42 = -1;
			if (__this_04 != null) {
				if (__this_04.shots == 0) {
					bVar8 = __this_04.clicks == 1;
				}
				else {
					bVar8 = false;
				}
				pSVar32 = "fresh mag, nothing chambered: trigger = click, no shot";
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"fresh mag, nothing chambered: trigger = click, no shot",in_x3);
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Cycle(__this_04,0.115,true,pSVar32);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 4;
		code_r0x02a9730c:
				this.__1__state = iVar10;
				return true;
			}
			break;
		case 4:
			*piVar42 = -1;
			if ((__this_04 == null) || (__this_04.gun == null)) break;
			pWVar36 = this._m_5__9;
			if (__this_04.gun._HasRoundChambered_k__BackingField == false) {
				if (pWVar36 == null) break;
		code_r0x02a97340:
				bVar8 = false;
			}
			else {
				if (pWVar36 == null) break;
				if (pWVar36._Rounds_k__BackingField != 2) goto code_r0x02a97340;
				bVar8 = __this_04.spent == 0;
			}
			auStack_160._0_4_ = pWVar36._Rounds_k__BackingField;
			pIVar21 = func_0x02600b74(int_TypeInfo,auStack_160);
			pSVar32 = System_String.Format("bolt back + home with an empty chamber: round chambered, mag 2 ({0})",pIVar21);
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,in_x3);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_15);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 5;
			goto code_r0x02a98848;
		case 5:
			this.__1__state = -1;
			fVar64 = UnityEngine_Time.get_time();
			this._tShot1_5__12 = fVar64;
			if (__this_04 == null) break;
			if (__this_04.shots == 1) {
				pWVar16 = __this_04.gun;
				if (pWVar16 == null) break;
				if (pWVar16._HasRoundChambered_k__BackingField != false) goto code_r0x02a95014;
				bVar8 = pWVar16._HasSpentInChamber_k__BackingField != false;
			}
			else {
		code_r0x02a95014:
				bVar8 = false;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"fire: 1 shot, the spent case stays in the chamber",in_x3);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_02);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 6;
			goto code_r0x02a98848;
		case 6:
			*piVar42 = -1;
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(0x1e,method);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 7;
			goto code_r0x02a98848;
		case 7:
			*piVar42 = -1;
			if (__this_04 != null) {
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 8;
				goto code_r0x02a98848;
			}
			break;
		case 8:
			*piVar42 = -1;
			if (__this_04 != null) {
				if (__this_04.shots == 1) {
					bVar8 = __this_04.clicks == 3;
				}
				else {
					bVar8 = false;
				}
				auStack_160._0_4_ = __this_04.shots;
				pIVar21 = func_0x02600b74(int_TypeInfo,auStack_160);
				SStack_1c0._0_4_ = __this_04.clicks + -1;
				pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
				pMVar33 = 0x0;
				pSVar32 = System_String.Format("second / third trigger pull without cycling: NO shot ({0} shots, {1} clicks)",pIVar21,pIVar22);
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,pMVar33);
				if (this._pce_5__10 != null) {
					this._ej0_5__13 = this._pce_5__10._Ejected_k__BackingField;
					if (__this_04.left != null) {
						pUVar15 = UnityEngine_Component.get_transform(__this_04.left);
						pUVar30 = Wardraft_Dev_OspreyBoltSelfTest.get_Knob(__this_04,method_12);
						if ((pUVar30 != null) && (UVar71 = UnityEngine_Transform.get_position(pUVar30), pUVar15 != null)) {
							UnityEngine_Transform.set_position(pUVar15,UVar71);
							pMVar33 = extraout_x1_23;
							if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar33 = extraout_x1_24;
							}
							pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,pMVar33);
							this.__2__current = pSVar24;
							func_0x026009b8(&this.__2__current,pSVar24);
							iVar10 = 9;
							goto code_r0x02a98848;
						}
					}
				}
			}
			break;
		case 9:
			*piVar42 = -1;
			if (__this_04 != null) {
				pWVar17 = __this_04.left;
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_03;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,1.0,0.0,method);
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_03);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 10;
				goto code_r0x02a98848;
			}
			break;
		case 10:
			*piVar42 = -1;
			if (((__this_04 == null) || (__this_04.gun == null)) || (pUVar15 = UnityEngine_Component.get_transform(__this_04.gun), pUVar15 == null)) break;
			UVar71 = UnityEngine_Transform.get_forward(pUVar15);
			__this_01 = this._slide_5__11;
			(this._f_5__14).x = UVar71.x;
			(this._f_5__14).y = UVar71.y;
			(this._f_5__14).z = UVar71.z;
			if ((__this_01 == null) || (pUVar15 = UnityEngine_Component.get_transform(__this_01), pUVar15 == null)) break;
			UVar71 = UnityEngine_Transform.get_localPosition(pUVar15);
			this._boltZ0_5__15 = UVar71.z;
			this._i_5__40 = 0;
			goto code_r0x02a951b0;
		case 0xb:
			this.__1__state = -1;
			iVar10 = this._i_5__40 + 1;
			this._i_5__40 = iVar10;
			if (9 < iVar10) {
				if (this._slide_5__11 == null) break;
				fVar64 = this._boltZ0_5__15;
				pUVar15 = UnityEngine_Component.get_transform(this._slide_5__11);
				if (pUVar15 == null) break;
				UVar71 = UnityEngine_Transform.get_localPosition(pUVar15);
				if (__this_04 == null) break;
				pWVar55 = this._pce_5__10;
				if (__this_04.spent == 1) {
					if (pWVar55 == null) break;
					if (pWVar55._Ejected_k__BackingField != this._ej0_5__13 + 1) goto code_r0x02a975c0;
					if (__this_04.gun == null) break;
					bVar62 = __this_04.gun._HasSpentInChamber_k__BackingField ^ 1;
				}
				else {
					if (pWVar55 == null) break;
		code_r0x02a975c0:
					bVar62 = 0;
				}
				auStack_160._0_4_ = pWVar55._Ejected_k__BackingField;
				pIVar21 =  func_0x02600b74(UVar71.x,CONCAT44(uVar66,UVar71.y),int_TypeInfo,auStack_160);
				pSVar32 = System_String.Format("bolt pulled to the rear stop: the spent case ejects (physical casing #{0})",pIVar21);
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar62 != 0,pSVar32,in_x3);
				if (this._slide_5__11 == null) break;
				fVar67 = this._slide_5__11.travel;
				fVar64 = fVar64 - UVar71.z;
				SStack_1c0._0_4_ = fVar64 * 1000.0;
				pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
				if (this._slide_5__11 == null) break;
				fStack_1f4 = this._slide_5__11.travel * 1000.0;
				pIVar22 = func_0x02600b74(float_TypeInfo,&fStack_1f4);
				pMVar33 = 0x0;
				pSVar32 = System_String.Format("the bolt mesh slides back the full travel ({0:F0} mm of {1:F0})",pIVar21,pIVar22);
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,ABS(fVar64 - fVar67) < 0.003,pSVar32,pMVar33);
				if ((this._pce_5__10 == null) || (pSVar51 = this._pce_5__10.active, pSVar51 == null)) break;
				pSVar39 = pSVar51.klass;
				uVar3._0_1_ = (pSVar39._2).rank;
				uVar3._1_1_ = (pSVar39._2).minimumAlignment;
				uVar60 = (ulong)uVar3;
				if (uVar60 != 0) {
					piVar42 = &((pSVar39._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar42 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<Rigidbody>_TypeInfo) {
							pVVar26 = &(pSVar39.vtable)._0_Equals + *piVar42;
							goto code_r0x02a97738;
						}
						uVar60 = uVar60 - 1;
						piVar42 = piVar42 + 4;
					} while (uVar60 != 0);
				}
				pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar51, System_Collections_Generic_IReadOnlyCollection<Rigidbody>_TypeInfo,0);
		code_r0x02a97738:
				iVar10 = (*pVVar26.methodPtr)(pSVar51,pVVar26.method);
				if (iVar10 < 1) {
					pUVar27 = 0x0;
				}
				else {
					if ((this._pce_5__10 == null) || (pSVar51 = this._pce_5__10.active, pSVar51 == null)) break;
					pSVar39 = pSVar51.klass;
					uVar4._0_1_ = (pSVar39._2).rank;
					uVar4._1_1_ = (pSVar39._2).minimumAlignment;
					uVar60 = (ulong)uVar4;
					if (uVar60 != 0) {
						piVar42 = &((pSVar39._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar42 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<Rigidbody>_TypeInfo) {
								pVVar26 = &(pSVar39.vtable)._0_Equals + *piVar42;
								goto code_r0x02a977f8;
							}
							uVar60 = uVar60 - 1;
							piVar42 = piVar42 + 4;
						} while (uVar60 != 0);
					}
					pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar51, System_Collections_Generic_IReadOnlyCollection<Rigidbody>_TypeInfo,0);
		code_r0x02a977f8:
					iVar10 = (*pVVar26.methodPtr)(pSVar51,pVVar26.method);
					pSVar39 = pSVar51.klass;
					uVar5._0_1_ = (pSVar39._2).rank;
					uVar5._1_1_ = (pSVar39._2).minimumAlignment;
					uVar60 = (ulong)uVar5;
					if (uVar60 != 0) {
						piVar42 = &((pSVar39._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar42 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<Rigidbody>_TypeInfo) {
								pVVar26 = &(pSVar39.vtable)._0_Equals + *piVar42;
								goto code_r0x02a9785c;
							}
							uVar60 = uVar60 - 1;
							piVar42 = piVar42 + 4;
						} while (uVar60 != 0);
					}
					pVVar26 = (VirtualInvokeData *) func_0x025e35b8(pSVar51, System_Collections_Generic_IReadOnlyList<Rigidbody>_TypeInfo,0);
		code_r0x02a9785c:
					pUVar27 =  (*pVVar26.methodPtr)(pSVar51,iVar10 + -1,pVVar26.method);
				}
				if (this == null) break;
				this._casing_5__16 = pUVar27;
				func_0x026009b8(&this._casing_5__16);
				fVar64 = UnityEngine_Time.get_time();
				this._tCase_5__17 = fVar64;
				pUVar50 = this._casing_5__16;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pUVar50,null);
				if (bVar8) {
					if (this._casing_5__16 == null) break;
					bVar8 = UnityEngine_Rigidbody.get_isKinematic(this._casing_5__16);
					if (bVar8) goto code_r0x02a978d0;
					if ((this._casing_5__16 == null) || (pUVar23 = UnityEngine_Component.get_gameObject(this._casing_5__16), pUVar23 == null)) break;
					iVar10 = UnityEngine_GameObject.get_layer(pUVar23);
					iVar11 = UnityEngine_LayerMask.NameToLayer("Debris");
					if (iVar10 == iVar11) {
						if (this._casing_5__16 == null) break;
						UVar71 = UnityEngine_Rigidbody.get_velocity(this._casing_5__16);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = 1.0 < SQRT(UVar71.z * UVar71.z + UVar71.x * UVar71.x + UVar71.y * UVar71.y);
					}
					else {
						bVar8 = false;
					}
				}
				else {
		code_r0x02a978d0:
					bVar8 = false;
				}
				pUVar50 = this._casing_5__16;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar50,null);
				pSVar32 = "the case is a real physics body thrown out ({0:F2} m/s, layer {1})";
				fVar64 = 0.0;
				if (bVar9) {
					if (this._casing_5__16 == null) break;
					UVar71 = UnityEngine_Rigidbody.get_velocity(this._casing_5__16);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar64 = SQRT(UVar71.z * UVar71.z + UVar71.x * UVar71.x + UVar71.y * UVar71.y);
				}
				auStack_160._0_4_ = fVar64;
				pIVar21 = func_0x02600b74(float_TypeInfo,auStack_160);
				pUVar50 = this._casing_5__16;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar9 = UnityEngine_Object.op_Inequality(pUVar50,null);
				pSVar31 = "-";
				if (bVar9) {
					if ((this._casing_5__16 == null) || (pUVar23 = UnityEngine_Component.get_gameObject(this._casing_5__16), pUVar23 == null)) break;
					iVar10 = UnityEngine_GameObject.get_layer(pUVar23);
					pSVar31 = UnityEngine_LayerMask.LayerToName(iVar10);
				}
				pMVar33 = 0x0;
				pSVar32 = System_String.Format(pSVar32,pIVar21,pSVar31);
				if (__this_04 == null) break;
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,pMVar33);
				iVar10 = UnityEngine_LayerMask.NameToLayer("Debris");
				array = func_0x02600adc(int___TypeInfo,6);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_F4D8CEABBE75E3F578F3C131A50D2BFAFDE2BCB2F39FA414894FE2A239DC5E72);
				if (array == null) break;
				if ((int)*(ulong *)(array + 0x18) < 1) {
		code_r0x02a97acc:
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar8 = UnityEngine_Physics.GetIgnoreLayerCollision(iVar10,0);
					bVar8 = !bVar8;
				}
				else {
					uVar60 = 0;
					uVar37 = *(ulong *)(array + 0x18) & 0xffffffff;
					bVar62 = 1;
					do {
						if (uVar37 <= uVar60) goto code_r0x02a98898;
						iVar11 = *(int *)(array + uVar60 * 4 + 0x20);
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Physics.GetIgnoreLayerCollision(iVar10,iVar11);
						uVar37 = (ulong)*(uint *)(array + 0x18);
						uVar60 = uVar60 + 1;
						bVar62 = bVar62 & bVar8;
					} while ((long)uVar60 < (long)(int)*(uint *)(array + 0x18));
					if (bVar62 != 0) goto code_r0x02a97acc;
					bVar8 = false;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"casing layer collides with the world only (never hands 6/7, body 8, items 9, hitboxes 13, ragdolls 14)",pMVar33);
				this._i_5__40 = 0;
				if (__this_04 == null) break;
				pWVar17 = __this_04.left;
				goto code_r0x02a97b24;
			}
			if (__this_04 == null) break;
		code_r0x02a951b0:
			if ((__this_04.left != null) && (pUVar15 = UnityEngine_Component.get_transform(__this_04.left), pUVar15 != null)) {
				UVar71 = UnityEngine_Transform.get_position(pUVar15);
				value_01.x = UVar71.x - (this._f_5__14).x * 0.0115;
				value_01.y = UVar71.y - (this._f_5__14).y * 0.0115;
				value_01.z = UVar71.z - (this._f_5__14).z * 0.0115;
				UnityEngine_Transform.set_position(pUVar15,value_01);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar10 = 0xb;
		code_r0x02a98848:
				this.__1__state = iVar10;
				return true;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			iVar10 = this._i_5__40 + 1;
			this._i_5__40 = iVar10;
			if (__this_04 == null) break;
			pWVar17 = __this_04.left;
			if (9 < iVar10) {
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_04;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,0.0,0.0,method);
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(3,method_04);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 0xd;
				goto code_r0x02a98848;
			}
		code_r0x02a97b24:
			if ((pWVar17 == null) || (pUVar15 = UnityEngine_Component.get_transform(pWVar17), pUVar15 == null)) break;
			UVar71 = UnityEngine_Transform.get_position(pUVar15);
			value_03.x = UVar71.x + (this._f_5__14).x * 0.0125;
			value_03.y = UVar71.y + (this._f_5__14).y * 0.0125;
			value_03.z = UVar71.z + (this._f_5__14).z * 0.0125;
			UnityEngine_Transform.set_position(pUVar15,value_03);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar10 = 0xc;
			goto code_r0x02a98848;
		case 0xd:
			*piVar42 = -1;
			if ((__this_04 != null) && (__this_04.gun != null)) {
				pWVar36 = this._m_5__9;
				if (__this_04.gun._HasRoundChambered_k__BackingField == false) {
					if (pWVar36 == null) break;
					bVar8 = false;
				}
				else {
					if (pWVar36 == null) break;
					bVar8 = pWVar36._Rounds_k__BackingField == 1;
				}
				auStack_160._0_4_ = pWVar36._Rounds_k__BackingField;
				pIVar21 = func_0x02600b74(int_TypeInfo,auStack_160);
				pSVar32 = System_String.Format("bolt pushed home: next round chambered (mag {0})",pIVar21);
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,in_x3);
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_16);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 0xe;
				goto code_r0x02a98848;
			}
			break;
		case 0xe:
			this.__1__state = -1;
			fVar64 = UnityEngine_Time.get_time();
			if (__this_04 != null) {
				iVar10 = __this_04.shots;
				fVar64 = fVar64 - this._tShot1_5__12;
				auStack_160._0_4_ = fVar64;
				pIVar21 = func_0x02600b74(float_TypeInfo,auStack_160);
				pSVar32 = System_String.Format("cycle then fire = shot, no fire-rate cap (2nd shot {0:F2} s after the 1st; the old 60 rpm cap = 1 s)",pIVar21);
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,fVar64 < 0.95 && iVar10 == 2,pSVar32,in_x3);
				if (__this_04.report != null) {
					pMVar33 = 0x0;
					System_Text_StringBuilder.AppendLine(__this_04.report,"3. Released halfway");
					pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Cycle(__this_04,0.05,false,pMVar33);
					this.__2__current = pSVar24;
					func_0x026009b8(&this.__2__current,pSVar24);
					iVar10 = 0xf;
					goto code_r0x02a98848;
				}
			}
			break;
		case 0xf:
			*piVar42 = -1;
			if (__this_04 != null) {
				this._sp_5__18 = __this_04.spent;
				if (this._slide_5__11 != null) {
					fVar64 = Wardraft_Weapons_GunSlide.get_Offset01(this._slide_5__11);
					this._off_5__19 = fVar64;
					pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar21,0.4);
					this.__2__current = pIVar21;
					func_0x026009b8(&this.__2__current,pIVar21);
					iVar10 = 0x10;
					goto code_r0x02a98848;
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			if (this._slide_5__11 == null) break;
			fVar64 = Wardraft_Weapons_GunSlide.get_Offset01(this._slide_5__11);
			if (0.02 <= fVar64) {
		code_r0x02a96afc:
				bVar8 = false;
			}
			else {
				if (__this_04 == null) break;
				if (__this_04.spent != this._sp_5__18) goto code_r0x02a96afc;
				pWVar16 = __this_04.gun;
				if (pWVar16 == null) break;
				if (pWVar16._HasSpentInChamber_k__BackingField == false) {
					bVar8 = false;
				}
				else {
					bVar8 = pWVar16._HasRoundChambered_k__BackingField == false;
				}
			}
			auStack_160._0_4_ = this._off_5__19;
			pIVar21 = func_0x02600b74(float_TypeInfo,auStack_160);
			if (this._slide_5__11 == null) break;
			fVar64 = Wardraft_Weapons_GunSlide.get_Offset01(this._slide_5__11);
			SStack_1c0._0_4_ = fVar64;
			pIVar22 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
			pMVar33 = 0x0;
			pSVar32 = System_String.Format("let go halfway ({0:F2}): springs home ({1:F2}), no eject, nothing chambered",pIVar21,pIVar22);
			if ((__this_04 == null) || (Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,pMVar33), __this_04 == null)) break;
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_10);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x11;
			goto code_r0x02a98848;
		case 0x11:
			*piVar42 = -1;
			if (__this_04 != null) {
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,__this_04.shots == 2,"still the spent case in the chamber: no shot",in_x3);
				if (__this_04.report != null) {
					pMVar33 = 0x0;
					System_Text_StringBuilder.AppendLine(__this_04.report,"4. Empty mag, new mag");
					pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Cycle(__this_04,0.115,true,pMVar33);
					this.__2__current = pSVar24;
					func_0x026009b8(&this.__2__current,pSVar24);
					iVar10 = 0x12;
					goto code_r0x02a9730c;
				}
			}
			break;
		case 0x12:
			*piVar42 = -1;
			if ((__this_04 != null) && (__this_04.gun != null)) {
				if (__this_04.gun._HasRoundChambered_k__BackingField == false) {
					bVar8 = false;
				}
				else {
					if (this._m_5__9 == null) break;
					bVar8 = this._m_5__9._Rounds_k__BackingField == 0;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"last round chambered (mag 0)",in_x3);
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_17);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 0x13;
				goto code_r0x02a98848;
			}
			break;
		case 0x13:
			*piVar42 = -1;
			if (__this_04 != null) {
				pSVar32 = "fires the last round";
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,__this_04.shots == 3,"fires the last round",in_x3);
				if (this._pce_5__10 != null) {
					this._e1_5__20 = this._pce_5__10._Ejected_k__BackingField;
					pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Cycle(__this_04,0.115,true,pSVar32);
					this.__2__current = pSVar24;
					func_0x026009b8(&this.__2__current,pSVar24);
					iVar10 = 0x14;
					goto code_r0x02a9730c;
				}
			}
			break;
		case 0x14:
			this.__1__state = -1;
			if (this._pce_5__10 == null) break;
			if (this._pce_5__10._Ejected_k__BackingField == this._e1_5__20 + 1) {
				if ((__this_04 == null) || (pWVar16 = __this_04.gun, pWVar16 == null)) break;
				if (pWVar16._HasRoundChambered_k__BackingField != false) goto code_r0x02a95594;
				bVar8 = pWVar16._HasSpentInChamber_k__BackingField == false;
			}
			else {
		code_r0x02a95594:
				bVar8 = false;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"empty chamber + empty mag: the bolt cycles (case out) but nothing chambers",in_x3);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_05);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x15;
			goto code_r0x02a98848;
		case 0x15:
			*piVar42 = -1;
			if (__this_04 != null) {
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,__this_04.shots == 3,"trigger dead (nothing chambered)",in_x3);
				if (__this_04.gun != null) {
					pWVar35 = __this_04.gun.magazineWell;
					if (pWVar35 != null) {
						Wardraft_Weapons_MagazineWell.Eject(pWVar35,UnityEngine_Vector3.zeroVector);
						pMVar33 = extraout_x1_05;
						if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar33 = extraout_x1_06;
						}
						pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(10,pMVar33);
						this.__2__current = pSVar24;
						func_0x026009b8(&this.__2__current,pSVar24);
						iVar10 = 0x16;
						goto code_r0x02a98848;
					}
				}
			}
			break;
		case 0x16:
			this.__1__state = -1;
			if ((__this_04 != null) && (__this_04.left != null)) {
				pWVar48 = this._net_5__3;
				pUVar15 = UnityEngine_Component.get_transform(__this_04.left);
				if (pUVar15 != null) {
					UVar71 = UnityEngine_Transform.get_position(pUVar15);
					UVar73 = UnityEngine_Quaternion.identityQuaternion;
					pWStack_108 = 0x0;
					SStack_110.hasValue = false;
					SStack_110._1_3_ = 0;
					SStack_110.value = 0;
					uStack_e8._0_4_ = 0;
					uStack_e8._4_4_ = 0;
					uStack_f8._0_1_ = true;
					uStack_f8._1_7_ = 0;
					uStack_100 = 0xffffffff00000000;
					pWStack_f0 = __this_04.left;
					func_0x026009b8(&pWStack_f0);
					pWStack_158 = pWStack_108;
					auStack_160[0] = SStack_110.hasValue;
					auStack_160._1_3_ = SStack_110._1_3_;
					auStack_160._4_4_ = SStack_110.value;
					uStack_148._0_1_ = uStack_f8._0_1_;
					uStack_148._1_7_ = uStack_f8._1_7_;
					uStack_150 = uStack_100;
					uStack_138._0_4_ = (int)uStack_e8;
					uStack_138._4_4_ = uStack_e8._4_4_;
					pWStack_140 = pWStack_f0;
					if (pWVar48 != null) {
						pWStack_228 = pWStack_108;
						SStack_230 = SStack_110;
						bStack_218 = uStack_f8._0_1_;
						uStack_217 = uStack_f8._1_7_;
						uStack_220 = uStack_100;
						iStack_208 = (int)uStack_e8;
						uStack_204 = uStack_e8._4_4_;
						pWStack_210 = pWStack_f0;
						pWVar56 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar48,"Osprey50Mag",UVar71,UVar73, &SStack_230);
						this._mag2_5__21 = pWVar56;
						func_0x026009b8();
						pMVar33 = extraout_x1_07;
						if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar33 = extraout_x1_08;
						}
						pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,pMVar33);
						this.__2__current = pSVar24;
						func_0x026009b8(&this.__2__current,pSVar24);
						iVar10 = 0x17;
						goto code_r0x02a98848;
					}
				}
			}
			break;
		case 0x17:
			*piVar42 = -1;
			if ((__this_04 == null) || (pWVar17 = __this_04.left, pWVar17 == null)) break;
			if (pWVar17._Held_k__BackingField == null) {
				if (this._mag2_5__21 == null) break;
				Wardraft_Interaction_HandGrabber.ForceGrab(pWVar17, this._mag2_5__21._Grabbable_k__BackingField);
				pWVar17 = __this_04.left;
				method = extraout_x1_09;
			}
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_10;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,1.0,0.0,method);
			fVar64 = UnityEngine_Time.get_time();
			this._until_5__22 = fVar64 + 2.0;
			goto code_r0x02a9584c;
		case 0x18:
			*piVar42 = -1;
		code_r0x02a9584c:
			fVar64 = UnityEngine_Time.get_time();
			if (fVar64 < this._until_5__22) {
				if (((__this_04 == null) || (__this_04.gun == null)) || (pWVar35 = __this_04.gun.magazineWell, pWVar35 == null)) break;
				pWVar36 = pWVar35._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Equality(pWVar36,null);
				if (bVar8) {
					if ((__this_04.left == null) || (pUVar15 = UnityEngine_Component.get_transform(__this_04.left), pUVar15 == null)) break;
					UVar71 = UnityEngine_Transform.get_position(pUVar15);
					if ((__this_04.gun == null) || ((pWVar35 = __this_04.gun.magazineWell, pWVar35 == 0x0 || (pUVar30 = pWVar35.socket, pUVar30 == null)))) break;
					UVar72 = UnityEngine_Transform.get_position(pUVar30);
					if ((this._mag2_5__21 == null) || (pUVar30 = UnityEngine_Component.get_transform(this._mag2_5__21), pUVar30 == null)) break;
					UVar70 = UnityEngine_Transform.get_position(pUVar30);
					value_02.x = UVar71.x + (UVar72.x - UVar70.x);
					value_02.y = UVar71.y + (UVar72.y - UVar70.y);
					value_02.z = UVar71.z + (UVar72.z - UVar70.z);
					UnityEngine_Transform.set_position(pUVar15,value_02);
					if (this._mag2_5__21 == null) break;
					pUVar15 = UnityEngine_Component.get_transform(this._mag2_5__21);
					if ((((__this_04.gun == null) || (pWVar35 = __this_04.gun.magazineWell, pWVar35 == null)) || (pUVar30 = pWVar35.socket, pUVar30 == null)) || (UVar71 = UnityEngine_Transform.get_position(pUVar30), pUVar15 == null)) break;
					UnityEngine_Transform.set_position(pUVar15,UVar71);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar10 = 0x18;
					goto code_r0x02a98848;
				}
			}
			pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar21,0.3);
			this.__2__current = pIVar21;
			func_0x026009b8(&this.__2__current,pIVar21);
			iVar10 = 0x19;
			goto code_r0x02a98848;
		case 0x19:
			*piVar42 = -1;
			if (__this_04 != null) {
				pWVar17 = __this_04.left;
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_11;
				}
				Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,0.0,0.0,method);
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(3,method_06);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 0x1a;
				goto code_r0x02a98848;
			}
			break;
		case 0x1a:
			*piVar42 = -1;
			if (((__this_04 == null) || (__this_04.gun == null)) || (pWVar35 = __this_04.gun.magazineWell, pWVar35 == null)) break;
			ppWVar54 = &this._m2_5__23;
			*ppWVar54 = pWVar35._Current_k__BackingField;
			func_0x026009b8(ppWVar54);
			pWVar36 = *ppWVar54;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar36,null);
			if (bVar8) {
				if (*ppWVar54 == null) break;
				if ((*ppWVar54)._Rounds_k__BackingField != 8) goto code_r0x02a96ba0;
				if (__this_04.gun == null) break;
				bVar8 = __this_04.gun._HasRoundChambered_k__BackingField == false;
			}
			else {
		code_r0x02a96ba0:
				bVar8 = false;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"new mag (8 rounds) seated, chamber still empty",in_x3);
			pWVar36 = *ppWVar54;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar32 = 0x0;
			bVar8 = UnityEngine_Object.op_Equality(pWVar36,null);
			pIVar21 = method_11;
			if (bVar8) {
		code_r0x02a9732c:
				Wardraft_Dev_OspreyBoltSelfTest.Finish(__this_04,pIVar21,pSVar32,in_x3);
				return false;
			}
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Pull(__this_04,method_11);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x1b;
			goto code_r0x02a98848;
		case 0x1b:
			*piVar42 = -1;
			if (__this_04 != null) {
				pSVar32 = "new mag but no bolt cycle: no shot";
				Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,__this_04.shots == 3,"new mag but no bolt cycle: no shot",in_x3);
				pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Cycle(__this_04,0.115,true,pSVar32);
				this.__2__current = pSVar24;
				func_0x026009b8(&this.__2__current,pSVar24);
				iVar10 = 0x1c;
				goto code_r0x02a9730c;
			}
			break;
		case 0x1c:
			*piVar42 = -1;
			pSVar32 = "cycle: chambered from the new mag (mag {0}, want 7 of 8)";
			if ((__this_04 == null) || (__this_04.gun == null)) break;
			pWVar36 = this._m2_5__23;
			if (__this_04.gun._HasRoundChambered_k__BackingField == false) {
				bVar8 = false;
				auStack_160[0] = false;
				auStack_160._1_3_ = 0;
				auStack_160._4_4_ = 0;
				if (pWVar36 != null) goto code_r0x02a97468;
			}
			else {
				if (pWVar36 == null) break;
				bVar8 = pWVar36._Rounds_k__BackingField == 7;
		code_r0x02a97468:
				auStack_160[0] = false;
				auStack_160._1_3_ = 0;
				auStack_160._4_4_ = 0;
				System_Nullable<int>.ctor(auStack_160,pWVar36._Rounds_k__BackingField, Method_System_Nullable<int>__ctor__);
			}
			pIVar21 = func_0x02600b74(System_Nullable<int>_TypeInfo,auStack_160);
			pSVar32 = System_String.Format(pSVar32,pIVar21);
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,in_x3);
			if (__this_04.report == null) break;
			System_Text_StringBuilder.AppendLine(__this_04.report,"5. The bolt wins near the knob");
			pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar21,1.5);
			this.__2__current = pIVar21;
			func_0x026009b8(&this.__2__current,pIVar21);
			iVar10 = 0x1d;
			goto code_r0x02a98848;
		case 0x1d:
			*piVar42 = -1;
			if ((__this_04 != null) && (__this_04.gun != null)) {
				this._fg_5__24 = __this_04.gun.foregrip;
				func_0x026009b8(&this._fg_5__24);
				if (this._m2_5__23 != null) {
					this._magG_5__25 = this._m2_5__23._Grabbable_k__BackingField;
					func_0x026009b8(&this._magG_5__25);
					if (this._item_5__8 != null) {
						this._gunG_5__26 = this._item_5__8._Grabbable_k__BackingField;
						func_0x026009b8(&this._gunG_5__26);
						iVar10 = -3;
						this._inReach_5__27 = 0;
						this._wins_5__28 = 0;
						this._others_5__29 = 0;
						this._i_5__40 = -3;
						while (iVar10 < 4) {
							iVar10 = -3;
							while (this._iy_5__41 = iVar10, iVar10 < 4) {
								iVar10 = -3;
								while (this._iz_5__42 = iVar10, iVar10 < 4) {
									uVar29._0_4_ = this._i_5__40;
									uVar29._4_4_ = this._iy_5__41;
									uVar29 = NEON_scvtf(uVar29,4);
									fVar64 = (float)iVar10 * 0.03;
									fVar67 = (float)uVar29 * 0.03;
									fVar69 = (float)((ulong)uVar29 >> 0x20) * 0.03;
									uVar68 = CONCAT44(fVar69,fVar67);
									(this._o_5__43).z = fVar64;
									(this._o_5__43).x = fVar67;
									(this._o_5__43).y = fVar69;
									if (cRam0000000005e0912f == '\0') {
										func_0x02600a0c(&System_Math_TypeInfo);
										cRam0000000005e0912f = '\x01';
										uVar68._0_4_ = (this._o_5__43).x;
										uVar68._4_4_ = (this._o_5__43).y;
										fVar64 = (this._o_5__43).z;
									}
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar67 = (float)((ulong)uVar68 >> 0x20);
									if (SQRT((float)uVar68 * (float)uVar68 + fVar67 * fVar67 + fVar64 * fVar64) <= 0.1)
									{
										if ((__this_04 == null) || (__this_04.left == null)) goto code_r0x02a97ca4;
										pUVar15 = UnityEngine_Component.get_transform(__this_04.left);
										pUVar30 = Wardraft_Dev_OspreyBoltSelfTest.get_Knob(__this_04,method_20);
										if (pUVar30 == null) goto code_r0x02a97ca4;
										UVar71 = UnityEngine_Transform.get_position(pUVar30);
										if ((__this_04.gun == null) || (pUVar30 = UnityEngine_Component.get_transform(__this_04.gun), pUVar30 == null)) goto code_r0x02a97ca4;
										UVar73 = UnityEngine_Transform.get_rotation(pUVar30);
										UVar72 = UnityEngine_Quaternion.op_Multiply(UVar73,this._o_5__43);
										if (pUVar15 == null) goto code_r0x02a97ca4;
										UVar70.z = UVar71.z + UVar72.z;
										UVar70.y = UVar71.y + UVar72.y;
										UVar70.x = UVar71.x + UVar72.x;
										UnityEngine_Transform.set_position(pUVar15,UVar70);
										this.__2__current = 0x0;
										func_0x026009b8(&this.__2__current,0);
										iVar10 = 0x1e;
										goto code_r0x02a98848;
									}
		code_r0x02a97d50:
									iVar10 = this._iz_5__42 + 1;
								}
								iVar10 = this._iy_5__41 + 1;
							}
							iVar10 = this._i_5__40 + 1;
							this._i_5__40 = iVar10;
						}
						iVar10 = this._inReach_5__27;
						iVar11 = this._wins_5__28;
						auStack_160._0_4_ = iVar11;
						pIVar21 = func_0x02600b74(int_TypeInfo,auStack_160);
						SStack_1c0._0_4_ = this._inReach_5__27;
						pIVar22 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
						fStack_1f4 = (float)this._others_5__29;
						arg2_00 = func_0x02600b74(int_TypeInfo,&fStack_1f4);
						pSVar32 = System_String.Format("knob in reach = the bolt, every time: {0}/{1} grid positions (the foregrip / mag were in reach too at {2})",pIVar21,pIVar22,arg2_00);
						if (__this_04 != null) {
							Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,0x32 < iVar10 && iVar11 == iVar10,pSVar32,arg2_00);
							handle = Wardraft_Interaction_HandGrabber_var;
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar28 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
							if (pSVar28 != null) {
								pSVar52 =  (*(pSVar28.klass.vtable)._87_unknown.methodPtr) (pSVar28,"grabRadius",0x24, (pSVar28.klass.vtable)._87_unknown.method);
								this._radiusField_5__30 = pSVar52;
								func_0x026009b8();
								pWVar17 = __this_04.left;
								if (pWVar17 != null) {
									pSVar52 = this._radiusField_5__30;
									this._oldRadius_5__31 = pWVar17.grabRadius;
									fStack_1f8 = 0.3;
									pIVar21 = func_0x02600b74(float_TypeInfo,&fStack_1f8);
									if (pSVar52 != null) {
										System_Reflection_FieldInfo.SetValue(pSVar52,pWVar17,pIVar21);
										this._pn_5__33 = 0;
										this._both_5__34 = 0;
										this._pw_5__32 = 0;
										pUVar41 =  func_0x02600adc(UnityEngine_Transform___TypeInfo,3);
										pWVar61 = this._fg_5__24;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar8 = UnityEngine_Object.op_Inequality(pWVar61,null);
										if (bVar8) {
											if ((this._fg_5__24 == null) || (pUVar15 = UnityEngine_Component.get_transform(this._fg_5__24), pUVar41 == null)) break;
											if ((pUVar15 != null) && (lVar19 = func_0x02600b70(pUVar15,(((pUVar41.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a980bc;
										}
										else {
											if (pUVar41 == null) break;
											pUVar15 = 0x0;
										}
										if ((int)pUVar41.Length == 0) goto code_r0x02a98898;
										pUVar41[0] = pUVar15;
										func_0x026009b8(pUVar41.m_Items,pUVar15);
										if (this._m2_5__23 != null) {
											pUVar15 = UnityEngine_Component.get_transform(this._m2_5__23);
											if ((pUVar15 != null) && (lVar19 = func_0x02600b70(pUVar15,(((pUVar41.obj).klass)._1).element_class), lVar19 == 0)) goto code_r0x02a980bc;
											if ((uint)pUVar41.Length < 2) goto code_r0x02a98898;
											pUVar41[1] = pUVar15;
											func_0x026009b8(pUVar41.m_Items + 1,pUVar15);
											if (this._gunG_5__26 != null) {
												pUVar15 = this._gunG_5__26.snapPoint;
												if ((pUVar15 != null) && (lVar19 = func_0x02600b70(pUVar15,(((pUVar41.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
												if ((uint)pUVar41.Length < 3) goto code_r0x02a98898;
												pUVar41[2] = pUVar15;
												func_0x026009b8(pUVar41.m_Items + 2,pUVar15);
												this.__7__wrap43 = pUVar41;
												func_0x026009b8(&this.__7__wrap43,pUVar41);
												uVar34 = 0;
												this._i_5__40 = 0;
												while (pUVar41 = this.__7__wrap43, pUVar41 != null) {
													uVar1 = (uint)pUVar41.Length;
													if ((int)uVar1 <= (int)uVar34) {
														this.__7__wrap43 = 0x0;
														func_0x026009b8(&this.__7__wrap43,0);
														if (__this_04 == null) break;
														pSVar52 = this._radiusField_5__30;
														pWVar17 = __this_04.left;
														auStack_160._0_4_ = this._oldRadius_5__31;
														pIVar21 = func_0x02600b74(float_TypeInfo,auStack_160);
														if (pSVar52 == null) break;
														pMVar33 = 0x0;
														System_Reflection_FieldInfo.SetValue(pSVar52,pWVar17,pIVar21);
														iVar10 = this._pw_5__32;
														if (iVar10 == this._pn_5__33) {
															if (iVar10 < 0) {
																iVar10 = iVar10 + 1;
															}
															bVar8 = iVar10 >> 1 <= this._both_5__34;
														}
														else {
															bVar8 = false;
														}
														pSVar20 = func_0x02600adc(object___TypeInfo,7);
														if (this._slide_5__11 == null) break;
														auStack_160._0_4_ = this._slide_5__11.grabPriority;
														pIVar21 = func_0x02600b74(int_TypeInfo,auStack_160);
														if (pSVar20 == null) break;
														if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
														if ((int)pSVar20.Length == 0) goto code_r0x02a98898;
														pSVar20[0] = pIVar21;
														func_0x026009b8(pSVar20.m_Items,pIVar21);
														pWVar61 = this._fg_5__24;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar9 = UnityEngine_Object.op_Inequality(pWVar61, 0x0);
														pSVar32 = "priority: bolt {0} vs foregrip {1} / mag {2} / grip {3}: the bolt won {4}/{5} times with the others in reach too ({6} positions with both in reach)";
														if (bVar9) {
															if (this._fg_5__24 == null) break;
															iVar10 = this._fg_5__24.grabPriority;
														}
														else {
															iVar10 = 0;
														}
														auStack_160._0_4_ = iVar10;
														pIVar21 = func_0x02600b74(int_TypeInfo,auStack_160);
														if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
														if ((uint)pSVar20.Length < 2) goto code_r0x02a98898;
														pSVar20[1] = pIVar21;
														func_0x026009b8(pSVar20.m_Items + 1,pIVar21);
														if (this._magG_5__25 == null) break;
														SStack_1c0._0_4_ = this._magG_5__25.grabPriority;
														pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
														if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
														if ((uint)pSVar20.Length < 3) goto code_r0x02a98898;
														pSVar20[2] = pIVar21;
														func_0x026009b8(pSVar20.m_Items + 2,pIVar21);
														if (this._gunG_5__26 == null) break;
														fStack_1f4 = (float)this._gunG_5__26.grabPriority;
														pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_1f4);
														if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
														if ((uint)pSVar20.Length < 4) goto code_r0x02a98898;
														pSVar20[3] = pIVar21;
														func_0x026009b8(pSVar20.m_Items + 3,pIVar21);
														fStack_1f8 = (float)this._pw_5__32;
														pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_1f8);
														if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
														if ((uint)pSVar20.Length < 5) goto code_r0x02a98898;
														pSVar20[4] = pIVar21;
														func_0x026009b8(pSVar20.m_Items + 4,pIVar21);
														fStack_1fc = (float)this._pn_5__33;
														pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_1fc);
														if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
														if ((uint)pSVar20.Length < 6) goto code_r0x02a98898;
														pSVar20[5] = pIVar21;
														func_0x026009b8(pSVar20.m_Items + 5,pIVar21);
														iStack_234 = this._both_5__34;
														pIVar21 = func_0x02600b74(int_TypeInfo,&iStack_234);
														if ((pIVar21 != null) && (lVar19 = func_0x02600b70(pIVar21,(((pSVar20.obj).klass)._1). element_class), lVar19 == 0)) goto code_r0x02a980bc;
														if ((uint)pSVar20.Length < 7) goto code_r0x02a98898;
														pSVar20[6] = pIVar21;
														func_0x026009b8(pSVar20.m_Items + 6,pIVar21);
														pSVar32 = System_String.Format(pSVar32,pSVar20);
														Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,pMVar33);
														WStack_e0.anchor = 0x0;
														WStack_e0.localPosition.z = 0.0;
														WStack_e0.localRotation.x = 0.0;
														WStack_e0.localPosition.x = 0.0;
														WStack_e0.localPosition.y = 0.0;
														WStack_e0.localRotation.w = 0.0;
														WStack_e0._44_4_ = 0;
														WStack_e0.localRotation.y = 0.0;
														WStack_e0.localRotation.z = 0.0;
														WStack_e0.reference = 0x0;
														WStack_e0.point = 0x0;
														if (this._slide_5__11 == null) break;
														bVar8 = Wardraft_Weapons_GunSlide.TryGetHandHold(this._slide_5__11,__this_04.left,&WStack_e0);
														pWVar6 = WStack_e0.point;
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar9 = UnityEngine_Object.op_Inequality(pWVar6, 0x0);
														pWVar6 = WStack_e0.point;
														x = 0x0;
														if (bVar9) {
															if (WStack_e0.point == null) break;
															x = (WStack_e0.point).pose;
														}
														if (bVar8) {
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar8 = UnityEngine_Object.op_Inequality(pWVar6, 0x0);
															if (!bVar8) goto code_r0x02a98730;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar8 = UnityEngine_Object.op_Inequality(x,null);
															if (bVar8) {
																if ((x == null) || (pSVar32 = UnityEngine_Object.get_name(x), pSVar32 == null)) break;
																bVar8 = System_String.StartsWith(pSVar32,"Pinch_");
																if (bVar8) {
																	if ((WStack_e0.point == null) || (pUVar15 = UnityEngine_Component.get_transform( WStack_e0.point), pUVar15 == null)) break;
																	UVar71 = UnityEngine_Transform.get_position(pUVar15);
																	pUVar15 = Wardraft_Dev_OspreyBoltSelfTest.get_Knob(__this_04,method_22);
																	if (pUVar15 == null) break;
																	UVar72 = UnityEngine_Transform.get_position(pUVar15);
																	fVar69 = UVar71.x - UVar72.x;
																	fVar67 = UVar71.y - UVar72.y;
																	fVar64 = UVar71.z - UVar72.z;
																	if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	bVar8 = SQRT(fVar64 * fVar64 + fVar69 * fVar69 + fVar67 * fVar67) < 0.001;
																}
																else {
																	bVar8 = false;
																}
															}
															else {
																bVar8 = false;
															}
														}
														else {
		code_r0x02a98730:
															bVar8 = false;
														}
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar9 = UnityEngine_Object.op_Inequality(x,null);
														pSVar32 = "bolt hand = the existing pinch pose (";
														pSVar31 = "?";
														if (bVar9) {
															if (x == null) break;
															pSVar31 = UnityEngine_Object.get_name(x);
														}
														pMVar33 = 0x0;
														pSVar32 = System_String.Concat(pSVar32,pSVar31,") at the knob");
														if (__this_04 != null) {
															Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,pMVar33);
															if (__this_04.report != null) {
																System_Text_StringBuilder.AppendLine(__this_04.report,"6. Casing");
																fVar64 = UnityEngine_Time.get_time();
																fVar64 = (this._tCase_5__17 - fVar64) + 4.0;
																if (fVar64 <= 0.0) {
																	fVar64 = 0.0;
																}
																pIVar21 =  func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
																UnityEngine_WaitForSeconds.ctor(pIVar21,fVar64);
																this.__2__current = pIVar21;
																func_0x026009b8(&this.__2__current,pIVar21);
																iVar10 = 0x24;
																goto code_r0x02a98848;
															}
														}
														break;
													}
													if (uVar1 <= uVar34) goto code_r0x02a98898;
													this._target_5__45 = pUVar41[(int)uVar34];
													func_0x026009b8(&this._target_5__45);
													pUVar15 = this._target_5__45;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar8 = UnityEngine_Object.op_Equality(pUVar15, 0x0);
													if (!bVar8) {
														pSVar40 = func_0x02600adc(float___TypeInfo,5);
														System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar40, _Field_<PrivateImplementationDetails>_9D14164904FA3DDAC4667A19A97FE4CE96599741F0F8B9135000C9B5CC2E282B);
														this.__7__wrap45 = pSVar40;
														func_0x026009b8(&this.__7__wrap45,pSVar40);
														uVar34 = 0;
														this._iy_5__41 = 0;
		code_r0x02a9814c:
														pSVar40 = this.__7__wrap45;
														if (pSVar40 == null) break;
														uVar1 = (uint)pSVar40.Length;
														if ((int)uVar34 < (int)uVar1) {
															if (uVar1 <= uVar34) goto code_r0x02a98898;
															this._t_5__47 = pSVar40[(int)uVar34];
															if ((__this_04 != null) && (__this_04.left != null)) {
																pUVar15 = UnityEngine_Component.get_transform(__this_04.left);
																pUVar30 = Wardraft_Dev_OspreyBoltSelfTest.get_Knob(__this_04,method_21);
																if (pUVar30 != null) {
																	UVar71 = UnityEngine_Transform.get_position(pUVar30);
																	if (this._target_5__45 != null) {
																		UVar72 = UnityEngine_Transform.get_position(this._target_5__45);
																		fVar64 = this._t_5__47;
																		if (this._t_5__47 < 0.0) {
																			fVar64 = 0.0;
																		}
																		if (pUVar15 != null) {
																			value_04.z = UVar71.z + (UVar72.z - UVar71.z) * fVar64;
																			value_04.y = UVar71.y + (UVar72.y - UVar71.y) * fVar64;
																			value_04.x = UVar71.x + (UVar72.x - UVar71.x) * fVar64;
																			UnityEngine_Transform.set_position(pUVar15,value_04);
																			this.__2__current = 0x0;
																			func_0x026009b8(&this.__2__current,0);
																			iVar10 = 0x21;
																			goto code_r0x02a98848;
																		}
																	}
																}
															}
															break;
														}
														this.__7__wrap45 = 0x0;
														func_0x026009b8(&this.__7__wrap45,0);
														this._target_5__45 = 0x0;
														func_0x026009b8(&this._target_5__45,0);
													}
													uVar34 = this._i_5__40 + 1;
													this._i_5__40 = uVar34;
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
		case 0x1e:
			this.__1__state = -1;
			if ((__this_04 == null) || (this._slide_5__11 == null)) break;
			bVar8 = Wardraft_Weapons_GunSlide.TryGetGrabDistance(this._slide_5__11,__this_04.left,afStack_128 + 5);
			if (!bVar8) goto code_r0x02a97d50;
			if (__this_04.left == null) break;
			if (__this_04.left.grabRadius < afStack_128[5]) goto code_r0x02a97d50;
			pWVar61 = this._fg_5__24;
			this._inReach_5__27 = this._inReach_5__27 + 1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pWVar61,null);
			if (bVar8) {
				if (this._fg_5__24 == null) break;
				bVar8 = Wardraft_Weapons_GunForegrip.TryGetGrabDistance(this._fg_5__24,__this_04.left,afStack_128 + 4);
				if (!bVar8) goto code_r0x02a95c60;
				pWVar17 = __this_04.left;
				if (pWVar17 == null) break;
				pMVar33 = extraout_x1_12;
				if (pWVar17.grabRadius < afStack_128[4]) goto code_r0x02a95c60;
		code_r0x02a95c94:
				this._others_5__29 = this._others_5__29 + 1;
			}
			else {
		code_r0x02a95c60:
				if (this._magG_5__25 == null) break;
				bVar8 = Wardraft_Interaction_Grabbable.TryGetGrabDistance(this._magG_5__25,__this_04.left,afStack_128 + 3);
				pWVar17 = __this_04.left;
				pMVar33 = extraout_x1_13;
				if (bVar8) {
					if (pWVar17 == null) break;
					if (afStack_128[3] <= pWVar17.grabRadius) goto code_r0x02a95c94;
				}
			}
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar33 = extraout_x1_14;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,1.0,0.0,pMVar33);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_07);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x1f;
			goto code_r0x02a98848;
		case 0x1f:
			*piVar42 = -1;
			if ((__this_04 == null) || (pWVar17 = __this_04.left, pWVar17 == null)) break;
			if (pWVar17._Held_k__BackingField == this._slide_5__11) {
				this._wins_5__28 = this._wins_5__28 + 1;
			}
			else {
				pSVar49 = __this_04.report;
				uVar63 = (this._o_5__43).x;
				uVar65 = (this._o_5__43).y;
				auStack_160._0_4_ = (float)uVar63 * 100.0;
				auStack_160._4_4_ = (float)uVar65 * 100.0;
				pWStack_158 =  CONCAT44(pWStack_158._4_4_,(this._o_5__43).z * 100.0);
				pIVar21 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_160);
				pSVar32 = "        at {0} cm from the knob the hand took {1}";
				if (__this_04.left == null) break;
				pUVar50 = __this_04.left._Held_k__BackingField;
				if (pUVar50 == null) {
		code_r0x02a95d90:
					pSVar31 = 0x0;
				}
				else {
					bVar62 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
					if (((pUVar50.klass._2).naturalAligment < bVar62) || ((pUVar50.klass._2).typeHierarchy[(ulong)bVar62 - 1] != UnityEngine_Component_TypeInfo)) goto code_r0x02a95d90;
					pSVar31 = UnityEngine_Object.get_name(pUVar50);
				}
				pSVar14 = "nothing";
				if (pSVar31 != null) {
					pSVar14 = pSVar31;
				}
				pSVar32 = System_String.Format(pSVar32,pIVar21,pSVar14);
				if (pSVar49 == null) break;
				System_Text_StringBuilder.AppendLine(pSVar49,pSVar32);
				pWVar17 = __this_04.left;
				method = extraout_x1_15;
			}
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_27;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,0.0,0.0,method);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_18);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x20;
			goto code_r0x02a98848;
		case 0x20:
			*piVar42 = -1;
			if ((__this_04 != null) && (pWVar17 = __this_04.left, pWVar17 != null)) {
				if (pWVar17._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar17);
				}
				(this._o_5__43).z = 0.0;
				(this._o_5__43).x = 0.0;
				(this._o_5__43).y = 0.0;
				goto code_r0x02a97d50;
			}
			break;
		case 0x21:
			this.__1__state = -1;
			if ((__this_04 == null) || (this._slide_5__11 == null)) break;
			bVar9 = Wardraft_Weapons_GunSlide.TryGetGrabDistance(this._slide_5__11,__this_04.left,afStack_128 + 2);
			pWVar61 = this._fg_5__24;
			bVar8 = afStack_128[2] <= 0.3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pWVar61,null);
			if (bVar7) {
				if (this._fg_5__24 == null) break;
				bVar7 = Wardraft_Weapons_GunForegrip.TryGetGrabDistance(this._fg_5__24,__this_04.left,afStack_128 + 1);
				if ((!bVar7) || (0.3 < afStack_128[1])) goto code_r0x02a95eac;
				bVar7 = true;
				pMVar33 = extraout_x1_16;
			}
			else {
		code_r0x02a95eac:
				if (this._magG_5__25 == null) break;
				bVar7 = Wardraft_Interaction_Grabbable.TryGetGrabDistance(this._magG_5__25,__this_04.left,afStack_128);
				pMVar33 = extraout_x1_17;
				if (bVar7) {
					bVar7 = afStack_128[0] <= 0.3;
				}
				else {
					bVar7 = false;
				}
			}
			if ((bool)(bVar7 & (bVar9 && bVar8))) {
				this._both_5__34 = this._both_5__34 + 1;
			}
			pWVar17 = __this_04.left;
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar33 = extraout_x1_25;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,1.0,0.0,pMVar33);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_14);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x22;
			goto code_r0x02a98848;
		case 0x22:
			this.__1__state = -1;
			this._pn_5__33 = this._pn_5__33 + 1;
			if ((__this_04 == null) || (pWVar17 = __this_04.left, pWVar17 == null)) break;
			if (pWVar17._Held_k__BackingField == this._slide_5__11) {
				this._pw_5__32 = this._pw_5__32 + 1;
			}
			else {
				pSVar49 = __this_04.report;
				auStack_160._0_4_ = this._t_5__47;
				pIVar21 = func_0x02600b74(float_TypeInfo,auStack_160);
				if (this._target_5__45 == null) break;
				pSVar31 = UnityEngine_Object.get_name(this._target_5__45);
				pSVar32 = "        {0:P0} of the way to {1}: the hand took {2}";
				if (__this_04.left == null) break;
				pUVar50 = __this_04.left._Held_k__BackingField;
				if (pUVar50 == null) {
		code_r0x02a95f88:
					pSVar14 = 0x0;
				}
				else {
					bVar62 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
					if (((pUVar50.klass._2).naturalAligment < bVar62) || ((pUVar50.klass._2).typeHierarchy[(ulong)bVar62 - 1] != UnityEngine_Component_TypeInfo)) goto code_r0x02a95f88;
					pSVar14 = UnityEngine_Object.get_name(pUVar50);
				}
				arg2 = "nothing";
				if (pSVar14 != null) {
					arg2 = pSVar14;
				}
				pSVar32 = System_String.Format(pSVar32,pIVar21,pSVar31,arg2);
				if (pSVar49 == null) break;
				System_Text_StringBuilder.AppendLine(pSVar49,pSVar32);
				pWVar17 = __this_04.left;
				method = extraout_x1_18;
			}
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_28;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,0.0,0.0,method);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_19);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x23;
			goto code_r0x02a98848;
		case 0x23:
			*piVar42 = -1;
			if ((__this_04 != null) && (pWVar17 = __this_04.left, pWVar17 != null)) {
				if (pWVar17._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar17);
				}
				uVar34 = this._iy_5__41 + 1;
				this._iy_5__41 = uVar34;
				goto code_r0x02a9814c;
			}
			break;
		case 0x24:
			this.__1__state = -1;
			pUVar50 = this._casing_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Inequality(pUVar50,null);
			if (bVar8) {
				if ((this._casing_5__16 == null) || (pUVar23 = UnityEngine_Component.get_gameObject(this._casing_5__16), pUVar23 == null)) break;
				bVar8 = UnityEngine_GameObject.get_activeSelf(pUVar23);
				if (!bVar8) goto code_r0x02a96524;
				if (this._casing_5__16 == null) break;
				UVar71 = UnityEngine_Rigidbody.get_velocity(this._casing_5__16);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (0.3 <= SQRT(UVar71.z * UVar71.z + UVar71.x * UVar71.x + UVar71.y * UVar71.y)) goto code_r0x02a96524;
				if (this._casing_5__16 == null) break;
				UVar71 = UnityEngine_Rigidbody.get_position(this._casing_5__16);
				if ((this._floor_5__6 == null) || (pUVar15 = UnityEngine_GameObject.get_transform(this._floor_5__6), pUVar15 == null)) break;
				UVar72 = UnityEngine_Transform.get_position(pUVar15);
				if (UVar71.y <= UVar72.y + 0.2) goto code_r0x02a96524;
				if (this._casing_5__16 == null) break;
				UVar71 = UnityEngine_Rigidbody.get_position(this._casing_5__16);
				if ((this._floor_5__6 == null) || (pUVar15 = UnityEngine_GameObject.get_transform(this._floor_5__6), pUVar15 == null)) break;
				UVar72 = UnityEngine_Transform.get_position(pUVar15);
				bVar8 = UVar71.y < UVar72.y + 0.2 + 0.05;
			}
			else {
		code_r0x02a96524:
				bVar8 = false;
			}
			pUVar50 = this._casing_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = UnityEngine_Object.op_Inequality(pUVar50,null);
			pSVar32 = "the case fell and lies on the floor (y {0:F1} cm above it, {1:F2} m/s)";
			fVar64 = -1.0;
			if (bVar9) {
				if (this._casing_5__16 == null) break;
				UVar71 = UnityEngine_Rigidbody.get_position(this._casing_5__16);
				if ((this._floor_5__6 == null) || (pUVar15 = UnityEngine_GameObject.get_transform(this._floor_5__6), pUVar15 == null)) break;
				UVar72 = UnityEngine_Transform.get_position(pUVar15);
				fVar64 = UVar71.y - (UVar72.y + 0.2);
			}
			auStack_160._0_4_ = fVar64 * 100.0;
			pIVar21 = func_0x02600b74(float_TypeInfo,auStack_160);
			pUVar50 = this._casing_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar9 = UnityEngine_Object.op_Inequality(pUVar50,null);
			fVar64 = -1.0;
			if (bVar9) {
				if (this._casing_5__16 == null) break;
				UVar71 = UnityEngine_Rigidbody.get_velocity(this._casing_5__16);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar64 = SQRT(UVar71.z * UVar71.z + UVar71.x * UVar71.x + UVar71.y * UVar71.y);
			}
			auStack_160._0_4_ = fVar64;
			pIVar22 = func_0x02600b74(float_TypeInfo,auStack_160);
			pMVar33 = 0x0;
			pSVar32 = System_String.Format(pSVar32,pIVar21,pIVar22);
			if (__this_04 == null) break;
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,pMVar33);
			iVar10 = Wardraft_Weapons_PhysicalCasingEjector. _ClinksPlayed_k__BackingField;
			SStack_1c0._0_4_ = iVar10;
			pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_1c0);
			pSVar32 = System_String.Format("clinks on impact ({0} clinks from the thrown cases)",pIVar21);
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,0 < iVar10,pSVar32,pMVar33);
			if (__this_04.report == null) break;
			System_Text_StringBuilder.AppendLine(__this_04.report,"7. Network copy (another player's gun)");
			if (__this_04.gun == null) break;
			pUVar23 = UnityEngine_Component.get_gameObject(__this_04.gun);
			if (this._root_5__4 == null) break;
			UVar71 = UnityEngine_Transform.get_position(this._root_5__4);
			UVar73 = UnityEngine_Quaternion.identityQuaternion;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar72.y = UVar71.y + 1.2;
			UVar72.x = UVar71.x + 2.0;
			UVar72.z = UVar71.z + 0.0;
			pUVar23 =  UnityEngine_Object.Instantiate<object>(pUVar23,UVar72,UVar73, Method_UnityEngine_Object_Instantiate<GameObject>__);
			this._copy_5__35 = pUVar23;
			func_0x026009b8(&this._copy_5__35);
			if ((this._copy_5__35 == null) || (pSVar20 = UnityEngine_GameObject.GetComponents<object>(this._copy_5__35,  Method_UnityEngine_GameObject_GetComponents<MonoBehaviour>__), pSVar20 == null)) break;
			if (0 < (int)pSVar20.Length) {
				uVar60 = 0;
				uVar37 = pSVar20.Length & 0xffffffff;
				do {
					if (uVar37 <= uVar60) goto code_r0x02a98898;
					__this_02 = pSVar20[uVar60];
					if (__this_02 != null) {
						pUVar38 = __this_02.klass;
						UVar2 = (UnityEngine_Behaviour_c) (Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).naturalAligment;
						if ((((byte)UVar2 <= (byte)pUVar38[0x130]) && (*(Wardraft_Network_Items_NetworkedGrabbable_c **) (*(long *)(pUVar38 + 200) + (ulong)(byte)UVar2 * 8 + -8) == Wardraft_Network_Items_NetworkedGrabbable_TypeInfo)) || ((UVar2 = (UnityEngine_Behaviour_c) (Wardraft_Network_Items_NetworkedGun_TypeInfo._2).naturalAligment, (byte)UVar2 <= (byte)pUVar38[0x130] && (*(Wardraft_Network_Items_NetworkedGun_c **) (*(long *)(pUVar38 + 200) + (ulong)(byte)UVar2 * 8 + -8) == Wardraft_Network_Items_NetworkedGun_TypeInfo)))) {
							UnityEngine_Behaviour.set_enabled(__this_02,false);
						}
					}
					uVar34 = (uint)pSVar20.Length;
					uVar37 = (ulong)uVar34;
					uVar60 = uVar60 + 1;
				} while ((long)uVar60 < (long)(int)uVar34);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar10 = 0x25;
			goto code_r0x02a98848;
		case 0x25:
			this.__1__state = -1;
			if (this._copy_5__35 != null) {
				pWVar16 =  UnityEngine_GameObject.GetComponent<object>(this._copy_5__35, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				this._cGun_5__36 = pWVar16;
				func_0x026009b8(&this._cGun_5__36);
				pWVar16 = this._cGun_5__36;
				if (pWVar16 != null) {
					pWVar16._IsAuthority_k__BackingField = false;
					this._cSlide_5__37 = pWVar16.slide;
					func_0x026009b8(&this._cSlide_5__37);
					if (this._cGun_5__36 != null) {
						this._cPce_5__38 = this._cGun_5__36.physicalCasings;
						func_0x026009b8(&this._cPce_5__38);
						if (this._cSlide_5__37 != null) {
							Wardraft_Weapons_GunSlide.SetNetworkDrive(this._cSlide_5__37,true,1.0);
							pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar21,0.25);
							this.__2__current = pIVar21;
							func_0x026009b8(&this.__2__current,pIVar21);
							iVar10 = 0x26;
							goto code_r0x02a9730c;
						}
					}
				}
			}
			break;
		case 0x26:
			this.__1__state = -1;
			if (this._cSlide_5__37 != null) {
				fVar64 = Wardraft_Weapons_GunSlide.get_Offset01(this._cSlide_5__37);
				this._cOff_5__39 = fVar64;
				if (this._cGun_5__36 != null) {
					Wardraft_Weapons_Gun.PlayRemoteSpentEject(this._cGun_5__36);
					if (this._cSlide_5__37 != null) {
						Wardraft_Weapons_GunSlide.SetNetworkDrive(this._cSlide_5__37,false,0.0);
						pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar21,0.3);
						this.__2__current = pIVar21;
						func_0x026009b8(&this.__2__current,pIVar21);
						iVar10 = 0x27;
						goto code_r0x02a98848;
					}
				}
			}
			break;
		case 0x27:
			this.__1__state = -1;
			if (this._cOff_5__39 <= 0.95) {
		code_r0x02a968f0:
				bVar8 = false;
			}
			else {
				if (this._cSlide_5__37 == null) break;
				fVar64 = Wardraft_Weapons_GunSlide.get_Offset01(this._cSlide_5__37);
				if (0.02 <= fVar64) goto code_r0x02a968f0;
				pWVar55 = this._cPce_5__38;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(pWVar55,null);
				if (bVar8) {
					if (this._cPce_5__38 == null) break;
					bVar8 = this._cPce_5__38._Ejected_k__BackingField == 1;
				}
				else {
					bVar8 = false;
				}
			}
			auStack_160._0_4_ = this._cOff_5__39;
			pIVar21 = func_0x02600b74(float_TypeInfo,auStack_160);
			if (this._cSlide_5__37 == null) break;
			fVar64 = Wardraft_Weapons_GunSlide.get_Offset01(this._cSlide_5__37);
			SStack_1c0._0_4_ = fVar64;
			pIVar22 = func_0x02600b74(float_TypeInfo,&SStack_1c0);
			pSVar32 = "the networked bolt position moves the copy's bolt ({0:F2} -> {1:F2}) and its spent event throws a case ({2})";
			auStack_160[0] = false;
			auStack_160._1_3_ = 0;
			auStack_160._4_4_ = 0;
			if (this._cPce_5__38 != null) {
				auStack_160[0] = false;
				auStack_160._1_3_ = 0;
				auStack_160._4_4_ = 0;
				System_Nullable<int>.ctor(auStack_160,this._cPce_5__38._Ejected_k__BackingField,Method_System_Nullable<int>__ctor__);
			}
			in_x3 = func_0x02600b74(System_Nullable<int>_TypeInfo,auStack_160);
			pSVar32 = System_String.Format(pSVar32,pIVar21,pIVar22,in_x3);
			if (__this_04 == null) break;
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,pSVar32,in_x3);
			pUVar50 = this._copy_5__35;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar50);
			fVar64 = UnityEngine_Time.get_time();
			fVar64 = (this._tCase_5__17 - fVar64) + 10.4;
			if (0.0 < fVar64) {
				pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar21,fVar64);
				this.__2__current = pIVar21;
				func_0x026009b8(&this.__2__current,pIVar21);
				iVar10 = 0x28;
				goto code_r0x02a98848;
			}
			goto code_r0x02a96a34;
		case 0x28:
			*piVar42 = -1;
		code_r0x02a96a34:
			pUVar50 = this._casing_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar8 = UnityEngine_Object.op_Equality(pUVar50,null);
			if (bVar8) {
				bVar8 = true;
			}
			else {
				if ((this._casing_5__16 == null) || (pUVar23 = UnityEngine_Component.get_gameObject(this._casing_5__16), pUVar23 == null)) break;
				bVar8 = UnityEngine_GameObject.get_activeSelf(pUVar23);
				bVar8 = !bVar8;
			}
			if (__this_04 == null) break;
			Wardraft_Dev_OspreyBoltSelfTest.Check(__this_04,bVar8,"the case is gone ~10 s after it was thrown",in_x3);
			pWVar17 = __this_04.right;
			pMVar33 = extraout_x1_21;
			if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar33 = extraout_x1_22;
			}
			Wardraft_Dev_OspreyBoltSelfTest.Set(pWVar17,0.0,0.0,pMVar33);
			Wardraft_Dev_OspreyBoltSelfTest.Set(__this_04.left,0.0,0.0,method_08);
			pSVar24 = Wardraft_Dev_OspreyBoltSelfTest.Frames(2,method_09);
			this.__2__current = pSVar24;
			func_0x026009b8(&this.__2__current,pSVar24);
			iVar10 = 0x29;
			goto code_r0x02a98848;
		case 0x29:
			*piVar42 = -1;
			if ((__this_04 == null) || (pWVar17 = __this_04.right, pWVar17 == null)) break;
			if (pWVar17._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar17);
			}
			pWVar17 = __this_04.left;
			if (pWVar17 == null) break;
			if (pWVar17._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar17);
			}
			plVar18 = (long *)func_0x02600adc(Wardraft_Network_Items_NetworkedGrabbable___TypeInfo,3);
			if (plVar18 == (long *)0x0) break;
			pWVar56 = this._item_5__8;
			if ((pWVar56 != null) && (lVar19 = func_0x02600b70(pWVar56,*(undefined8 *)(*plVar18 + 0x40)), lVar19 == 0)) goto code_r0x02a980bc;
			if ((int)plVar18[3] != 0) {
				plVar18[4] = (long)pWVar56;
				func_0x026009b8(plVar18 + 4,pWVar56);
				pWVar56 = this._mag_5__7;
				if ((pWVar56 != null) && (lVar19 = func_0x02600b70(pWVar56,*(undefined8 *)(*plVar18 + 0x40)), lVar19 == 0)) goto code_r0x02a980bc;
				if (*(uint *)(plVar18 + 3) < 2) goto code_r0x02a98898;
				plVar18[5] = (long)pWVar56;
				func_0x026009b8(plVar18 + 5,pWVar56);
				pWVar56 = this._mag2_5__21;
				if ((pWVar56 != null) && (lVar19 = func_0x02600b70(pWVar56,*(undefined8 *)(*plVar18 + 0x40)), lVar19 == 0)) goto code_r0x02a980bc;
				if (*(uint *)(plVar18 + 3) < 3) goto code_r0x02a98898;
				plVar18[6] = (long)pWVar56;
				func_0x026009b8(plVar18 + 6,pWVar56);
				if (0 < (int)plVar18[3]) {
					uVar60 = 0;
					uVar37 = plVar18[3] & 0xffffffff;
					do {
						if (uVar37 <= uVar60) goto code_r0x02a98898;
						pWVar56 = plVar18[uVar60 + 4];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar8 = UnityEngine_Object.op_Inequality(pWVar56,null);
						if (bVar8) {
							if (this._net_5__3 == null) goto code_r0x02a97ca4;
							Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__3,pWVar56);
						}
						uVar37 = (ulong)*(uint *)(plVar18 + 3);
						uVar60 = uVar60 + 1;
					} while ((long)uVar60 < (long)(int)*(uint *)(plVar18 + 3));
				}
				pUVar50 = this._floor_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar50);
				if (this._root_5__4 == null) break;
				pUVar50 =  UnityEngine_Component.get_gameObject(this._root_5__4);
				UnityEngine_Object.Destroy(pUVar50);
				Wardraft_Weapons_LocalPlayerHead.Override = this._oldHead_5__5;
				func_0x026009b8(Wardraft_Weapons_LocalPlayerHead_TypeInfo.static_fields);
				pSVar32 = 0x0;
				bVar8 = UnityEngine_Object.op_Inequality(this._demo_5__2,null);
				pIVar21 = extraout_x1_19;
				if (bVar8) {
					if (this._demo_5__2 == null) break;
					pSVar32 = 0x0;
					UnityEngine_Behaviour.set_enabled(this._demo_5__2,true);
					pIVar21 = extraout_x1_20;
				}
				goto code_r0x02a9732c;
			}
			goto code_r0x02a98898;
		}
		code_r0x02a97ca4:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_OspreyBoltSelfTest_<Test>d__30_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class OspreyBoltSelfTest : MonoBehaviour // TypeDefIndex: 1346
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28
	private static readonly FieldInfo HandNodeField; // 0x10
	private HandGrabber left; // 0x30
	private HandGrabber right; // 0x38
	private Gun gun; // 0x40
	private int shots; // 0x48
	private int clicks; // 0x4C
	private int spent; // 0x50

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }
	private Transform Knob { get; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_OspreyBoltSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_OspreyBoltSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_OspreyBoltSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_OspreyBoltSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_OspreyBoltSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_OspreyBoltSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_OspreyBoltSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_OspreyBoltSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_OspreyBoltSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_OspreyBoltSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_OspreyBoltSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_OspreyBoltSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_OspreyBoltSelfTest.Test(this,method);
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
		Wardraft_Dev_OspreyBoltSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_OspreyBoltSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_OspreyBoltSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_OspreyBoltSelfTest_TypeInfo.static_fields;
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
					if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_OspreyBoltSelfTest_TypeInfo);
					}
					__this_00 = Wardraft_Dev_OspreyBoltSelfTest.HandNodeField;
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

	[IteratorStateMachine(typeof(OspreyBoltSelfTest.<Frames>d__18))]
	private static IEnumerator Frames(int n)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_OspreyBoltSelfTest_<Frames>d__18_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(int *)&this[1].monitor = n;
		return this;
	}

	private static void Set(HandGrabber h, float grip, float trigger)
	{
		System_Nullable_HandGrabber_SimulatedInput__o SStack_60;
		Wardraft_Interaction_HandGrabber_SimulatedInput_o WStack_48;

		SStack_60.hasValue = false;
		SStack_60._1_3_ = 0;
		SStack_60.value.grip = 0.0;
		SStack_60.value.trigger = 0.0;
		SStack_60.value.primary = false;
		SStack_60.value.secondary = false;
		SStack_60.value._10_2_ = 0;
		SStack_60.value.stick.x = 0.0;
		SStack_60.value.stick.y = 0.0;
		WStack_48.primary = false;
		WStack_48.secondary = false;
		WStack_48._10_2_ = 0;
		WStack_48.stick.x = 0.0;
		WStack_48.stick.y = 0.0;
		WStack_48.grip = grip;
		WStack_48.trigger = trigger;
		System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_60,&WStack_48, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
		if (h != null) {
			(h._Simulated_k__BackingField).value.stick = SStack_60.value.stick;
			(h._Simulated_k__BackingField).value.trigger = SStack_60.value.trigger;
			(h._Simulated_k__BackingField).value.primary = SStack_60.value.primary;
			(h._Simulated_k__BackingField).value.secondary = SStack_60.value.secondary;
			*(undefined2 *)&(h._Simulated_k__BackingField).value.field_0xa = SStack_60.value._10_2_;
			(h._Simulated_k__BackingField).hasValue = SStack_60.hasValue;
			*(undefined3 *)&(h._Simulated_k__BackingField).field_0x1 = SStack_60._1_3_;
			(h._Simulated_k__BackingField).value.grip = SStack_60.value.grip;
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(OspreyBoltSelfTest.<Pull>d__26))]
	private IEnumerator Pull()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_OspreyBoltSelfTest_<Pull>d__26_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private Transform get_Knob()
	{
		System_String_o *pSVar1;
		Wardraft_Weapons_GunSlide_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		if (((this.gun != null) && (__this_00 = this.gun.slide, __this_00 != null)) && (pUVar2 = UnityEngine_Component.get_transform(__this_00), pSVar1 = "HandleGrabPoint", pUVar2 != null)) {
			if ("HandleGrabPoint" != null) {
				if (pcRam0000000005e1b2f0 == (code *)0x0) {
					pcRam0000000005e1b2f0 = (code *)func_0x026009d0(&UNK_0115fc96 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				pUVar2 = (*pcRam0000000005e1b2f0)(pUVar2,pSVar1,0);
				return pUVar2;
			}
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Name cannot be null");
			FUN_04a9ebd0(uVar3,uVar4,0);
			uVar4 = func_0x02600a20(&Method_UnityEngine_Transform_Find__);
			FUN_02600b5c(uVar3,uVar4);
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(OspreyBoltSelfTest.<Cycle>d__29))]
	private IEnumerator Cycle(float back = 0.115, bool home = True)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_OspreyBoltSelfTest_<Cycle>d__29_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(float *)&__this_00[1].field_0x10 = back;
		__this_00[1].field_0x14 = home;
		return __this_00;
	}

	[IteratorStateMachine(typeof(OspreyBoltSelfTest.<Test>d__30))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_OspreyBoltSelfTest_<Test>d__30_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish(object a, object b)
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		Wardraft_Dev_OspreyBoltSelfTest_c *pWVar3;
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
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_OspreyBoltSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_OspreyBoltSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_OspreyBoltSelfTest_TypeInfo.static_fields,pSVar2);
				iVar1 = this.failures;
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Dev_OspreyBoltSelfTest_TypeInfo;
				Wardraft_Dev_OspreyBoltSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_Dev_OspreyBoltSelfTest_TypeInfo;
				}
				pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_OspreyBoltSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_OspreyBoltSelfTest._Running_k__BackingField = false;
				return;
			}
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

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_OspreyBoltSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_OspreyBoltSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_OspreyBoltSelfTest_TypeInfo.static_fields;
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
	private void <Test>b__30_0(ShotInfo _)
	{
		this.shots = this.shots + 1;
		return;
	}

	[CompilerGenerated]
	private void <Test>b__30_1()
	{
		this.clicks = this.clicks + 1;
		return;
	}

	[CompilerGenerated]
	private void <Test>b__30_2()
	{
		this.spent = this.spent + 1;
		return;
	}
}

